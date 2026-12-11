param(
    [string]$GameDir,
    [string]$CorlibDir,
    [string]$BepInExZip,
    [switch]$CheckOnly
)
$ErrorActionPreference = 'Stop'
$expectedGame = '9050F3D5BE155AC99996B1F4509A090BFBB019555416BF074B409ADDD2CC4BBD'
$expectedLoader = '6C57A714A892EFB4E9E1FEF63D608A3391F30EC984031C465404E4EE381A0755'
$loaderUrl = 'https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip'
if (!$GameDir) { $GameDir = Read-Host 'BongoCat folder (Steam > Manage > Browse local files)' }
if (!$CorlibDir) { $CorlibDir = Read-Host 'Compatible Windows corlib folder (see docs/DEPENDENCIES.md)' }
$GameDir = [IO.Path]::GetFullPath($GameDir.Trim('"')).TrimEnd('\')
$CorlibDir = [IO.Path]::GetFullPath($CorlibDir.Trim('"')).TrimEnd('\')
if (Get-Process BongoCat -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq (Join-Path $GameDir 'BongoCat.exe') }) { throw 'Close this BongoCat installation normally before installation.' }
$assembly = Join-Path $GameDir 'BongoCat_Data\Managed\Assembly-CSharp.dll'
if ((Get-FileHash -LiteralPath $assembly -Algorithm SHA256).Hash -ne $expectedGame) { throw 'Unsupported game version. No game files changed. See README.md.' }
$plugin = Join-Path $PSScriptRoot 'BongoAutoClaim.dll'
if (!(Test-Path -LiteralPath $plugin -PathType Leaf)) { throw 'Use the Release ZIP, or build it with scripts/Build-Release.ps1 first.' }
foreach ($name in @('BepInEx','winhttp.dll','doorstop_config.ini','.doorstop_version','bongo-autoclaim-install.json')) {
    if (Test-Path -LiteralPath (Join-Path $GameDir $name)) { throw "Existing loader/install found: $name. No files changed. Do not overwrite another mod installation." }
}
# Accept only the Windows corlibs used for the verified build. No arbitrary code execution.
$required = @{
    'mscorlib.dll' = '7E4DDC538F96B04C2038A395BEBC2F2D290E5525DA4539DC7347DA776F748D5E'
    'System.dll' = 'A59FDB1AAAB3109C9E7BE333DF4AD7D10ED9FEA5109EDE051FCB65FCB016B70F'
    'System.Core.dll' = 'C1C214B0694D77C64ED911581D8172EDBB17B8C03ACDA59D1EE2E6281DAE4DFF'
}
foreach ($name in $required.Keys) {
    $file = Join-Path $CorlibDir $name
    if ((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $required[$name]) { throw "Incompatible corlib: $name. No game files changed." }
}
$frameworkManifest = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'corlibs-manifest.json') -Raw | ConvertFrom-Json
foreach ($entry in $frameworkManifest) {
    if ($entry.Name -notmatch '^(mscorlib|netstandard|Mono\.Security|System(?:\.[A-Za-z0-9]+)*)\.dll$') { throw 'Invalid corlib manifest filename.' }
    $file = Join-Path $CorlibDir $entry.Name
    if ((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $entry.SHA256) { throw "Corlib mismatch: $($entry.Name)" }
}
if ($BepInExZip -and (Get-FileHash -LiteralPath $BepInExZip -Algorithm SHA256).Hash -ne $expectedLoader) { throw 'Unexpected BepInEx archive hash.' }
if ($CheckOnly) { Write-Host 'Checks passed. Game folder unchanged; nothing downloaded or installed.'; return }
$stage = Join-Path ([IO.Path]::GetTempPath()) ('BongoAutoClaim-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $stage | Out-Null
try {
    if (!$BepInExZip) {
        $BepInExZip = Join-Path $stage 'BepInEx.zip'
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        Invoke-WebRequest -Uri $loaderUrl -OutFile $BepInExZip -UseBasicParsing
    }
    if ((Get-FileHash -LiteralPath $BepInExZip -Algorithm SHA256).Hash -ne $expectedLoader) { throw 'BepInEx archive hash mismatch.' }
    $payload = Join-Path $stage 'payload'
    Expand-Archive -LiteralPath $BepInExZip -DestinationPath $payload
    # Copy only the exact framework DLLs listed in the validated manifest.
    New-Item -ItemType Directory -Force "$payload\BepInEx\plugins","$payload\BepInEx\config","$payload\BepInEx\unstripped_corlib_windows" | Out-Null
    foreach ($entry in $frameworkManifest) {
        $source = Join-Path $CorlibDir $entry.Name
        if ((Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash -ne $entry.SHA256) { throw "Corlib mismatch: $($entry.Name)" }
        Copy-Item -LiteralPath $source -Destination "$payload\BepInEx\unstripped_corlib_windows"
    }
    Copy-Item -LiteralPath $plugin -Destination "$payload\BepInEx\plugins"
    $doorstop = [IO.File]::ReadAllText("$payload\doorstop_config.ini")
    $doorstop = [regex]::Replace($doorstop, '(?m)^dll_search_path_override\s*=.*$', 'dll_search_path_override = BepInEx\unstripped_corlib_windows')
    $doorstop = [regex]::Replace($doorstop, '(?m)^debug_enabled\s*=.*$', 'debug_enabled = false')
    [IO.File]::WriteAllText("$payload\doorstop_config.ini", $doorstop)
    "[Logging]`r`nUnityLogListening = false`r`n[Logging.Disk]`r`nEnabled = true`r`nWriteUnityLog = false`r`n" | Set-Content "$payload\BepInEx\config\BepInEx.cfg" -Encoding utf8
    "[General]`r`nEnabled = true`r`nClaimEmoteChest = true`r`n" | Set-Content "$payload\BepInEx\config\local.bongocat.autoclaim.cfg" -Encoding utf8
    $files = @(Get-ChildItem -LiteralPath $payload -Recurse -File)
    $manifest = @()
    foreach ($file in $files) {
        $rel = $file.FullName.Substring($payload.Length+1)
        if (Test-Path -LiteralPath (Join-Path $GameDir $rel)) { throw "Destination already exists: $rel" }
        $manifest += [pscustomobject]@{Path=$rel;SHA256=(Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash}
    }
    $written = @()
    try {
        foreach ($file in $files) {
            $dest = Join-Path $GameDir $file.FullName.Substring($payload.Length+1)
            New-Item -ItemType Directory -Force -Path (Split-Path $dest) | Out-Null
            Copy-Item -LiteralPath $file.FullName -Destination $dest
            $written += $dest
        }
        [pscustomobject]@{GameDir=$GameDir;Files=$manifest;PluginVersion='1.1.2'} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $GameDir 'bongo-autoclaim-install.json') -Encoding utf8
    } catch {
        foreach ($file in $written) { Remove-Item -LiteralPath $file }
        throw
    }
    Write-Host 'Installed. Launch BongoCat from Steam. Both 1,000-count buttons are enabled.'
} finally {
    # Keep temporary files for diagnostics; no recursive deletion of computed paths.
    Write-Host "Temporary installer files: $stage"
}
