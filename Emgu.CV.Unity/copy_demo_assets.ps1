# Runs the copy_demo_assets shell script in WSL.
Push-Location $PSScriptRoot
try {
    wsl dos2unix copy_demo_assets
    wsl ./copy_demo_assets
    if ($LASTEXITCODE -ne 0) { throw "copy_demo_assets failed with exit code $LASTEXITCODE" }
}
finally { Pop-Location }
