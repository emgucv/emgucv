# Runs "git clean -d -f -x" in every submodule and then in the repository root, deleting every
# untracked file: build trees, native binaries, generated sources and NuGet packages.
param(
    # Keep the native binaries in libs/
    [switch]$KeepBinary
)
$root = Split-Path $PSScriptRoot -Parent

$submodules = @(
    'eigen', 'vtk', 'hdf5', 'opencv', 'opencv_contrib', 'opencv_extra',
    'Emgu.CV.Extern/tesseract/libtesseract/tesseract-ocr.git',
    'Emgu.CV.Extern/tesseract/libtesseract/leptonica/leptonica.git',
    'Emgu.CV.Extern/depthai-core'
)
foreach ($submodule in $submodules) {
    $path = Join-Path $root $submodule
    # A submodule that isn't checked out has no .git, and git would clean the parent repository instead
    if (Test-Path (Join-Path $path '.git')) {
        git -C $path clean -d -f -x
    }
}

$exclude = @('-e', '.mcp.json', '-e', '.claude', '-e', '.codex')
if ($KeepBinary) { $exclude += @('-e', '/libs/') }
git -C $root clean -d -f -x @exclude
