param(
    [Parameter(Mandatory)][string]$PreviousExe,
    [Parameter(Mandatory)][string]$TextureZip,
    [Parameter(Mandatory)][string]$MapZip,
    [Parameter(Mandatory)][string]$ThumbnailZip,
    [Parameter(Mandatory)][string]$MonoCecil,
    [Parameter(Mandatory)][string]$OutputDir,
    [string]$Python = 'python'
)
$ErrorActionPreference = 'Stop'
function Assert-Hash([string]$Path, [string]$Expected) {
    if ((Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $Expected) {
        throw "Input checksum differs: $Path"
    }
}
$previous = (Resolve-Path -LiteralPath $PreviousExe).Path
$texture = (Resolve-Path -LiteralPath $TextureZip).Path
$map = (Resolve-Path -LiteralPath $MapZip).Path
$thumbs = (Resolve-Path -LiteralPath $ThumbnailZip).Path
$cecil = (Resolve-Path -LiteralPath $MonoCecil).Path
Assert-Hash $previous 'B5E6FE5F1CA2137E3C72A2FCE5DE14511871B031902BA9880429900803469B80'
Assert-Hash $texture 'ADCD37771D44DC4B5A3C897ABC9CE3BDBB37EF1B48AFC3296C85C957536A06E9'
Assert-Hash $map '0BCB181483FB6A5BD632E3A415B92146C0C7159F2AFC5AFD8A898B18EF661E5A'
Assert-Hash $thumbs 'C8D8C1EABE6D2A62455DAE8BD79EC852B320EAEFBAEF33A125A9679243DEF15D'
Assert-Hash $cecil 'C41BDB9FFD3C5F6E17D2382C1012D73703E035E3F1100245FDD4E08C8DC6EB5B'
if (Test-Path -LiteralPath $OutputDir) { throw 'Choose a new output directory.' }
New-Item -ItemType Directory -Path $OutputDir | Out-Null
$out = (Resolve-Path -LiteralPath $OutputDir).Path
Copy-Item -LiteralPath $cecil -Destination "$out\Mono.Cecil.dll"
foreach ($name in 'PatchVho64.cs','ExtractCard.cs','PackEditions64.cs','car-effects.py','update-native-version.py') {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $out
}
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
foreach ($name in 'PatchVho64','ExtractCard','PackEditions64') {
    & $csc /nologo "/r:$out\Mono.Cecil.dll" "/out:$out\$name.exe" "$out\$name.cs"
    if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $name" }
}
$base = "$out\VHO-build64-unsigned.exe"
& "$out\PatchVho64.exe" $previous $base ((Get-Item -LiteralPath $texture).Length) ((Get-FileHash -LiteralPath $texture -Algorithm SHA256).Hash) ((Get-Item -LiteralPath $map).Length) ((Get-FileHash -LiteralPath $map -Algorithm SHA256).Hash) "$PSScriptRoot\texture-aliases.tsv" "$PSScriptRoot\focus-map-aliases.tsv" "$PSScriptRoot\map-target-aliases.tsv"
if ($LASTEXITCODE -ne 0) { throw 'Build 64 patch failed.' }
& $Python "$out\update-native-version.py" $base
if ($LASTEXITCODE -ne 0) { throw 'Version resource update failed.' }
Assert-Hash $base '16B45382B979FA81DA96594BE117ED8178733816CE96D4AC6DBC14F73406E7A2'
New-Item -ItemType Directory -Path "$out\source-resources","$out\Light","$out\Full" | Out-Null
& "$out\ExtractCard.exe" $base "$out\source-resources"
if ($LASTEXITCODE -ne 0) { throw 'Source resource extraction failed.' }
$oldThumbs = $env:FH6_THUMBNAILS
try {
    $env:FH6_THUMBNAILS = $thumbs
    & $Python "$out\car-effects.py"
    if ($LASTEXITCODE -ne 0) { throw 'Car card resource update failed.' }
} finally {
    $env:FH6_THUMBNAILS = $oldThumbs
}
Assert-Hash "$out\card-resources\A_Hud.xaml" '89BDA2D5B3624790971DD3F902E584323365975E86C5237948480023D04578BD'
foreach ($edition in 'Light','Full') {
    & "$out\PackEditions64.exe" $base "$out\$edition\VHO.exe" $edition.ToLowerInvariant() "$out\card-resources"
    if ($LASTEXITCODE -ne 0) { throw "Edition build failed: $edition" }
}
Write-Output "Unsigned Light and Full installers were built in $out."
