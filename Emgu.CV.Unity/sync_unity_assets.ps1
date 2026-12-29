# Runs the sync_unity_assets shell script in WSL.
Push-Location $PSScriptRoot
try {
    wsl dos2unix sync_unity_assets
    wsl ./sync_unity_assets
    if ($LASTEXITCODE -ne 0) { throw "sync_unity_assets failed with exit code $LASTEXITCODE" }
}
finally { Pop-Location }
