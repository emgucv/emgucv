# Builds the emgu/rhel_demo image.
$ErrorActionPreference = 'Stop'
Copy-Item "$PSScriptRoot/../Program.cs" "$PSScriptRoot/Program.cs" -Force
docker build -t emgu/rhel_demo $PSScriptRoot
if ($LASTEXITCODE -ne 0) { throw "docker build failed with exit code $LASTEXITCODE" }
