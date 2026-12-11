param([Parameter(Mandatory=$true)][string]$GameDir,[Parameter(Mandatory=$true)][string]$BepInExDir)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
dotnet build "$root\src\BongoAutoClaim.csproj" -c Release "-p:GameDir=$GameDir" "-p:BepInExDir=$BepInExDir"
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
dotnet run --project "$root\tests\Checks.csproj" -c Release
if ($LASTEXITCODE -ne 0) { throw 'Simulation checks failed.' }
$release = Join-Path $root 'release\BongoAutoClaim-1.1.2'
if (Test-Path -LiteralPath $release) { throw 'Release directory already exists. Review it first.' }
New-Item -ItemType Directory -Force "$release\docs" | Out-Null
Copy-Item -LiteralPath "$root\src\bin\Release\netstandard2.0\BongoAutoClaim.dll" -Destination $release
foreach ($name in @('README.md','README.ko.md','LICENSE','THIRD-PARTY-NOTICES.md','Install.ps1','Install.cmd','Uninstall.ps1','Set-AutoClaim.ps1','corlibs-manifest.json')) {
    Copy-Item -LiteralPath (Join-Path $root $name) -Destination $release
}
Copy-Item "$root\docs\*.md" "$release\docs"
$sums = @(Get-ChildItem -LiteralPath $release -Recurse -File | ForEach-Object {
    $rel = $_.FullName.Substring($release.Length+1).Replace('\','/')
    "{0}  {1}" -f (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant(),$rel
})
$sums | Set-Content "$release\SHA256SUMS.txt" -Encoding ascii
$zip = "$release.zip"
Compress-Archive -Path "$release\*" -DestinationPath $zip
Write-Host "Release ready: $zip"
