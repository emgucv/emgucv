# Every Authenticode signing call in the Windows build goes through this wrapper: each signed
# .NET project's PostProcessBinary target (cmake/SignBinary.Targets.in) and FindCodeSign.cmake's
# EMGU_SIGN_BINARY (cvextern.dll, Emgu.CV.DebuggerVisualizers.dll, the MAUI demo .msixbundle).
# Ported from Emgu LiteRT (emgucv/emgu_litert cmake/scripts/sign-with-lock.ps1).
#
# The hardware-backed signing token can't service concurrent SignerSign() calls and fails with
# "An unexpected internal error has occurred" (0x8010006e / 0x8010001f) on whichever caller loses
# the race. dotnet build's per-TargetFramework parallelism, a MAUI project's per-TargetFramework
# MSBuild nodes, and two CMake custom targets built concurrently by MSBuild/devenv can each cause
# that collision. A session-wide named Mutex serializes every signing call, whichever process
# makes it. The mutex name is the same as Emgu LiteRT's on purpose: both repos sign with the same
# token, so an Emgu CV build and an Emgu LiteRT build running at the same time wait for each other.
#
# Serializing alone isn't enough: C:\CodeSignTool\code_sign_yubikey_pin_v2.ahk only polls for the
# token's "Windows Security" PIN prompt every 5 seconds, so a sign call can lose the race against
# that automation even with no concurrent caller. EmguSign.bat also never checks signtool's exit
# code, so it always exits 0; MSBuild notices a failure by matching signtool's "SignTool error"
# text in the output. A naive retry would leak a failed attempt's error text into the log and
# still fail the build, so each attempt's output is captured and only replayed once we know
# whether it was the last attempt, and success is verified from the file's own Authenticode
# signature instead of EmguSign.bat's exit code.
#
# -SkipIfSigned (FindCodeSign.cmake's EMGU_SIGN_BINARY): leave a file that already has a valid
# Authenticode signature alone. A rebuild that replaces the file writes an unsigned one, which is
# then signed again.
param(
    [Parameter(Mandatory = $true)][string]$SignExecutable,
    [Parameter(Mandatory = $true)][string]$InputFile,
    [Parameter(Mandatory = $true)][string]$OutputDir,
    [Parameter(Mandatory = $true)][string]$SignToolExecutable,
    [switch]$SkipIfSigned
)

if ($SkipIfSigned -and (Get-AuthenticodeSignature -LiteralPath $InputFile).Status -eq [System.Management.Automation.SignatureStatus]::Valid) {
    Write-Output "Already signed: $InputFile"
    exit 0
}

$mutex = New-Object System.Threading.Mutex($false, "EmguLiteRTSignBinaryLock")
try {
    [void]$mutex.WaitOne()
}
catch [System.Threading.AbandonedMutexException] {
    # A previous holder was killed mid-sign (e.g. a cancelled build). We own the mutex now.
}
try {
    $maxAttempts = 4
    for ($attempt = 1; $attempt -le $maxAttempts; $attempt++) {
        $output = & $SignExecutable $InputFile $OutputDir $SignToolExecutable 2>&1 | Out-String
        $signature = Get-AuthenticodeSignature -LiteralPath $InputFile
        $succeeded = $signature.Status -eq [System.Management.Automation.SignatureStatus]::Valid

        if ($succeeded -or $attempt -eq $maxAttempts) {
            Write-Output $output
            if ($succeeded) { exit 0 }
            exit 1
        }

        # Longer than the PIN-prompt watcher's 5-second poll interval, so a retry's dialog isn't
        # missed the same way. This attempt's output is dropped on purpose.
        Start-Sleep -Seconds 7
    }
}
finally {
    $mutex.ReleaseMutex() | Out-Null
}
