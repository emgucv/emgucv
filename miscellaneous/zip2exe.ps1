# Converts an archive to a self-extracting <Archive>.selfextract.exe next to the original.
param([Parameter(Mandatory)][string]$Archive)
$ErrorActionPreference = 'Stop'
$zip = 'C:\Program Files\7-Zip\7z.exe'
$source = (Resolve-Path $Archive).Path
$target = "$source.selfextract.exe"
$tmp = Join-Path ([IO.Path]::GetTempPath()) "zip2exe_$([Guid]::NewGuid())"
Remove-Item $target -ErrorAction SilentlyContinue
try {
    & $zip x $source "-o$tmp" -y
    if ($LASTEXITCODE -ne 0) { throw "Could not extract $source" }
    Push-Location $tmp
    try { & $zip a -sfx7z.sfx $target * -mx=9 -m0=LZMA2 -mmt=off -md=512m } finally { Pop-Location }
    if ($LASTEXITCODE -ne 0) { throw "Could not create $target" }
}
finally { Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue }
