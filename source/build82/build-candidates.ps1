param([Parameter(Mandatory)][string]$ResourceRoot, [string]$Compiler = "$PSScriptRoot\compiler\tasks\net472\csc.exe", [string]$CandidateDir = "$PSScriptRoot\candidate")
$ErrorActionPreference = 'Stop'
$dir = $PSScriptRoot
if(Test-Path -LiteralPath $CandidateDir){throw 'Choose a new output directory.'}
$empty=Join-Path $CandidateDir 'no-changes'
New-Item -Path $empty -ItemType Directory -Force | Out-Null
$fx = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$refs = @('System.dll','System.Core.dll','System.Xml.dll','System.Xml.Linq.dll','System.Xaml.dll','System.Web.Extensions.dll','System.IO.Compression.dll','System.IO.Compression.FileSystem.dll','System.Drawing.dll','System.Windows.Forms.dll','WPF\PresentationCore.dll','WPF\PresentationFramework.dll','WPF\WindowsBase.dll','WPF\UIAutomationTypes.dll','WPF\UIAutomationClient.dll')
$refArgs = $refs | ForEach-Object { '/r:' + (Join-Path $fx $_) }
& "$fx\csc.exe" /nologo "/r:$dir\Mono.Cecil.dll" "/out:$dir\AttachResources.exe" "$dir\AttachResources.cs"
if ($LASTEXITCODE -ne 0) { throw 'Resource packer compilation failed.' }
foreach ($edition in 'Light','Full') {
    & $Compiler /nologo /target:winexe /platform:x64 /langversion:latest /optimize+ /nowarn:0162,0168,0169,0414,0649 "/win32manifest:$dir\baseline.manifest" "/win32icon:$dir\baseline.ico" "/out:$dir\$edition.6.0-core.exe" @refArgs "$dir\$edition.6.0.cs" *> "$dir\$edition.6.0-compile.log"
    if ($LASTEXITCODE -ne 0) {
        Get-Content -LiteralPath "$dir\$edition.6.0-compile.log" -TotalCount 60
        throw "$edition compilation failed."
    }
    $folder = "VHO 6.0 $edition"
    $destination = Join-Path $CandidateDir $folder
    New-Item -ItemType Directory -Path $destination | Out-Null
    $baseline = (Resolve-Path -LiteralPath "$ResourceRoot\$folder\VHO.exe").Path
    $signature = Get-AuthenticodeSignature -LiteralPath $baseline
    $version = (Get-Item -LiteralPath $baseline).VersionInfo.FileVersion
    if ($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notmatch '^CN="vibecheck, LLC",' -or $version -notin @('6.0.0.81','6.0.0.82')) {
        throw 'Use a signed VHO 6.0 build 81 or 82 reference installer.'
    }
    & "$dir\AttachResources.exe" $baseline "$dir\$edition.6.0-core.exe" $empty "$destination\VHO.exe"
    if ($LASTEXITCODE -ne 0) { throw "$edition resource packing failed." }
    foreach ($name in 'audio','Custom','maps') {
        $from = Join-Path "$ResourceRoot\$folder" $name
        if (Test-Path -LiteralPath $from -PathType Container) {Copy-Item -LiteralPath $from -Destination $destination -Recurse}
    }
    $file = Get-Item -LiteralPath "$destination\VHO.exe"
    Write-Output "$edition $($file.VersionInfo.FileVersion) $($file.Length) bytes"
}
