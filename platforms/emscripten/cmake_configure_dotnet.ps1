# Runs cmake_configure_dotnet.sh in WSL. Arguments are passed on, e.g. .\cmake_configure_dotnet.ps1 mini
Push-Location $PSScriptRoot
try {
    wsl dos2unix cmake_configure_dotnet.sh
    wsl ./cmake_configure_dotnet.sh @args
    if ($LASTEXITCODE -ne 0) { throw "cmake_configure_dotnet.sh failed with exit code $LASTEXITCODE" }
}
finally { Pop-Location }
