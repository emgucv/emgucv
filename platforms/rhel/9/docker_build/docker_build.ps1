# Builds the RHEL NuGet packages for the current commit in Docker and copies them to platforms/nuget.
# The commit must already be pushed, because the container fetches it from GitHub.
$ErrorActionPreference = 'Stop'
$packageDir = Join-Path $PSScriptRoot 'package'
Remove-Item (Join-Path $packageDir '*.nupkg') -ErrorAction SilentlyContinue

docker build -t emgu/emgucv-ubi-build-nuget $PSScriptRoot
if ($LASTEXITCODE -ne 0) { throw "docker build failed with exit code $LASTEXITCODE" }

$commit = git -C $PSScriptRoot rev-parse HEAD
Write-Host "Building commit $commit"

$steps = @(
    'cd emgucv', 'git fetch', "git checkout $commit", 'git submodule update --init --recursive',
    'cd platforms/rhel/9', './cmake_configure', 'cd build', 'make',
    'cp /emgucv/platforms/nuget/*.nupkg /package/'
) -join ' && '
docker run --mount "type=bind,source=$packageDir,target=/package" emgu/emgucv-ubi-build-nuget:latest bash -c $steps
if ($LASTEXITCODE -ne 0) { throw "The build failed with exit code $LASTEXITCODE" }

Copy-Item (Join-Path $packageDir '*.nupkg') "$PSScriptRoot/../../../nuget/"
