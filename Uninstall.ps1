param([string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\BongoCat')
$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath($GameDir).TrimEnd('\')
$manifestPath = Join-Path $root 'bongo-autoclaim-install.json'
$manifest = Get-Content -LiteralPath $manifestPath -Raw | ConvertFrom-Json
if ([IO.Path]::GetFullPath($manifest.GameDir).TrimEnd('\') -ne $root) { throw 'Manifest path mismatch.' }
if (Get-Process BongoCat -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq (Join-Path $root 'BongoCat.exe') }) { throw 'Close this BongoCat installation normally before uninstalling.' }
foreach ($entry in $manifest.Files) {
    $file = [IO.Path]::GetFullPath((Join-Path $root $entry.Path))
    if (!$file.StartsWith($root + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'Invalid manifest path.' }
    if (Test-Path -LiteralPath $file -PathType Leaf) {
        if ((Get-FileHash -LiteralPath $file).Hash -eq $entry.SHA256) { Remove-Item -LiteralPath $file }
        else { Write-Warning "Preserved modified file: $file" }
    }
}
Remove-Item -LiteralPath $manifestPath
Write-Host 'Removed unchanged installed files. Logs, modified configs, and empty folders are preserved.'
