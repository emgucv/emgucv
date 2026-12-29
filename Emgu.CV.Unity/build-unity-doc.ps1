# Runs the build-unity-doc shell script in WSL.
Push-Location $PSScriptRoot
try {
    wsl dos2unix build-unity-doc
    wsl ./build-unity-doc
    if ($LASTEXITCODE -ne 0) { throw "build-unity-doc failed with exit code $LASTEXITCODE" }
}
finally { Pop-Location }
