[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$ResourceRoot,
    [Parameter(Mandatory)][string]$CandidateDir,
    [string]$PreviewRoot,
    [switch]$Harness,
    [string]$Compiler = "$PSScriptRoot\compiler\tasks\net472\csc.exe",
    [string]$Cecil = "$PSScriptRoot\Mono.Cecil.dll"
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$plan = Get-Content -LiteralPath "$PSScriptRoot\build-inputs.json" -Raw -Encoding UTF8 | ConvertFrom-Json
$ResourceRoot = (Resolve-Path -LiteralPath $ResourceRoot).Path
$CandidateDir = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($CandidateDir)
$multi = 'VHO 1.0 Beta Build ' + $plan.build
$version = "1.0.0.$($plan.build)"
$assemblyTag = "1.0 Beta $([char]183) Build $($plan.build)"
function Confirm-InputFile([string]$Path, [string]$Expected) {
    $file = Get-Item -LiteralPath $Path -Force
    if (($file.Attributes -band [IO.FileAttributes]::ReparsePoint) -or $file.PSIsContainer -or (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $Expected) {
        throw "Input differs from the published manifest. Check $Path"
    }
}
if ((Test-Path -LiteralPath $CandidateDir) -and !$Harness) { throw 'Choose a new output directory.' }
Confirm-InputFile $Compiler $plan.compiler
Confirm-InputFile $Cecil $plan.cecil
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$refs = @('System.dll','System.Core.dll','System.Xml.dll','System.Xml.Linq.dll','System.Xaml.dll','System.Web.Extensions.dll','System.IO.Compression.dll','System.IO.Compression.FileSystem.dll','System.Drawing.dll','System.Windows.Forms.dll','WPF\PresentationCore.dll','WPF\PresentationFramework.dll','WPF\WindowsBase.dll','WPF\UIAutomationTypes.dll','WPF\UIAutomationClient.dll')
$refArgs = $refs | ForEach-Object { '/r:' + (Join-Path $fx $_) }
$work = Join-Path $CandidateDir 'compiler-output'
$pins = @{}
$overrides = Join-Path $work 'resources'
[IO.Directory]::CreateDirectory($overrides) | Out-Null
[IO.File]::WriteAllText((Join-Path $overrides 'ver'), [string]$plan.build, [Text.Encoding]::ASCII)
Copy-Item -LiteralPath $Cecil -Destination "$work\Mono.Cecil.dll"
& "$fx\csc.exe" /nologo "/r:$work\Mono.Cecil.dll" "/out:$work\AttachResources.exe" "$PSScriptRoot\AttachResources.cs"
if ($LASTEXITCODE -ne 0) { throw 'Resource utility compilation failed.' }
foreach ($edition in 'Light','Full') {
    $spec = $plan.editions.$edition
    $matchesFound = @($spec.references | Where-Object { Test-Path -LiteralPath "$ResourceRoot\$($_.folder)\VHO.exe" -PathType Leaf })
    if ($matchesFound.Count -ne 1) { throw "Supply one reference folder for $edition. See source/README.md." }
    $ref = $matchesFound[0]
    $from = Join-Path $ResourceRoot $ref.folder
    $editionResources = Join-Path $work "$edition-resources"
    [IO.Directory]::CreateDirectory($editionResources) | Out-Null
    [IO.File]::Copy((Join-Path $overrides 'ver'), (Join-Path $editionResources 'ver'), $false)
    $lines = @()
    foreach ($entry in $spec.resources) {
        $saveAs = '-'
        if ($entry.name -ceq 'ver') { $saveAs = 'ver' }
        if ($ref.folder -ceq "VHO 6.0 $edition") {
            foreach ($image in $plan.previews) {
                if ($image.name -cne $entry.name) { continue }
                if (!$PreviewRoot) { throw 'Set -PreviewRoot to rebuild the new previews using Build 82.' }
                if ($image.file -notmatch '^[A-Za-z0-9_-][A-Za-z0-9._-]{0,100}\.jpe?g$' -or $image.file.Contains('..')) { throw 'Invalid preview filename.' }
                $saveAs = $image.file
                $source = Join-Path $PreviewRoot $saveAs
                Confirm-InputFile $source $entry.sha256
                [IO.File]::Copy($source,(Join-Path $editionResources $saveAs),$false)
            }
        }
        $lines += $entry.name + [char]9 + $entry.sha256 + [char]9 + $saveAs
    }
    [IO.File]::WriteAllLines((Join-Path $editionResources 'expected.tsv'), [string[]]$lines, [Text.Encoding]::UTF8)
    $baseline = Join-Path $from 'VHO.exe'
    Confirm-InputFile $baseline $ref.sha256
    $signature = Get-AuthenticodeSignature -LiteralPath $baseline
    if ($signature.Status -ne 'Valid' -or !$signature.TimeStamperCertificate -or
        $signature.SignerCertificate.GetNameInfo([Security.Cryptography.X509Certificates.X509NameType]::SimpleName, $false) -ne 'vibecheck, LLC') {
        throw "The $edition reference installer needs a valid timestamped signature from vibecheck, LLC."
    }
    $core = "$work\$edition.core.exe"
    & $Compiler /nologo /target:winexe /platform:x64 /langversion:latest /optimize+ /nowarn:0162,0168,0169,0414,0649 "/win32manifest:$PSScriptRoot\baseline.manifest" "/win32icon:$PSScriptRoot\baseline.ico" "/out:$core" @refArgs "$PSScriptRoot\$edition.cs" *> "$work\$edition-compile.log"
    if ($LASTEXITCODE -ne 0) {
        Get-Content -LiteralPath "$work\$edition-compile.log" -TotalCount 60
        throw "$edition compilation failed."
    }
    $label = $spec.label
    $folder = if ($Harness) { "VHO 6.0 $edition" } else { "$multi $label" }
    $destination = Join-Path $CandidateDir $folder
    [IO.Directory]::CreateDirectory("$destination\audio") | Out-Null
    & "$work\AttachResources.exe" $baseline $core $editionResources "$destination\VHO.exe"
    if ($LASTEXITCODE -ne 0) { throw "$edition resource attachment failed." }
    foreach ($entry in $spec.files) {
        $rel = [string]$entry.path
        if ($rel -cnotmatch '^(Custom/(World|Textures)/|maps/GEN5/mediapc/UI/Textures/Data_Bound/Map_Brio_(Spring|Summer|Autumn|Winter)/)[-0-9a-zA-Z_]+(\.swatchbin(\.mc)?|\.pb)$') {
            throw "Invalid companion path $rel"
        }
        $source = Join-Path $from $rel
        $target = Join-Path $destination $rel
        Confirm-InputFile $source $entry.sha256
        [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target)) | Out-Null
        [IO.File]::Copy($source, $target, $false)
        Confirm-InputFile $target $entry.sha256
        if ($rel.StartsWith('maps/GEN5/')) {
            $mapFile = Join-Path "$CandidateDir\GEN5-Map" $rel
            [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($mapFile)) | Out-Null
            [IO.File]::Copy($target,$mapFile,$false)
            Confirm-InputFile $mapFile $entry.sha256
        }
    }
    $file = Get-Item -LiteralPath "$destination\VHO.exe"
    if ($file.VersionInfo.FileVersion -ne $version -or $file.VersionInfo.FileDescription -cne "VHO $assemblyTag $label") {
        throw "Unexpected $edition version information."
    }
    $pins[$edition] = (Get-FileHash -LiteralPath $file.FullName).Hash
    Write-Output "$label $version unsigned $($pins[$edition])"
}

$pins | ConvertTo-Json | Set-Content -LiteralPath "$CandidateDir\pins.json" -Encoding UTF8
