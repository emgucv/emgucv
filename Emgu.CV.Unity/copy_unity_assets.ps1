# Runs the copy_unity_assets shell script in WSL.
Push-Location $PSScriptRoot
try {
    wsl dos2unix copy_unity_assets
    wsl ./copy_unity_assets
    if ($LASTEXITCODE -ne 0) { throw "copy_unity_assets failed with exit code $LASTEXITCODE" }
}
finally { Pop-Location }
