# Recompresses a .nupkg with LZMA. Writes <Package>.zip next to the original.
param([Parameter(Mandatory)][string]$Package)
$ErrorActionPreference = 'Stop'
$zip = 'C:\Program Files\7-Zip\7z.exe'
$source = (Resolve-Path $Package).Path
$target = "$source.zip"
$tmp = Join-Path ([IO.Path]::GetTempPath()) "nuget_repack_$([Guid]::NewGuid())"
Remove-Item $target -ErrorAction SilentlyContinue
try {
    & $zip x $source "-o$tmp" -y
    if ($LASTEXITCODE -ne 0) { throw "Could not extract $source" }
    Push-Location $tmp
    try { & $zip a $target * -tzip -mx9 -mm=lzma } finally { Pop-Location }
    if ($LASTEXITCODE -ne 0) { throw "Could not create $target" }
    & $zip l $target
}
finally { Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue }
