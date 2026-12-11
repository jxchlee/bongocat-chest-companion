param(
    [ValidateSet('On','Off')][string]$State = 'Off',
    [string]$GameDir = 'C:\Program Files (x86)\Steam\steamapps\common\BongoCat'
)
$ErrorActionPreference = 'Stop'
$path = Join-Path $GameDir 'BepInEx\config\local.bongocat.autoclaim.cfg'
if (!(Test-Path -LiteralPath $path)) { throw 'Auto claim config not found. Install first.' }
$text = [IO.File]::ReadAllText($path)
if ($text -notmatch '(?m)^Enabled\s*=') { throw 'Enabled setting not found; file unchanged.' }
$value = if ($State -eq 'On') {'true'} else {'false'}
$text = [regex]::Replace($text, '(?m)^Enabled\s*=.*$', "Enabled = $value")
# Atomic replacement avoids a half-written config during the periodic reload.
$temporary = "$path.$([guid]::NewGuid().ToString('N')).tmp"
[IO.File]::WriteAllText($temporary, $text, [Text.UTF8Encoding]::new($false))
[IO.File]::Replace($temporary, $path, "$temporary.bak")
Remove-Item -LiteralPath "$temporary.bak"
Write-Host "Auto claim: $State (applies within 5 seconds; an existing purchase may finish)."
