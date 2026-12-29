param([string]$Compiler = "$PSScriptRoot\compiler\tasks\net472\csc.exe", [string]$CandidateDir = "$PSScriptRoot\candidate")
$ErrorActionPreference = 'Stop'
$dir = $PSScriptRoot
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
    $destination = Join-Path $CandidateDir $edition
    New-Item -ItemType Directory -Path $destination -Force | Out-Null
    $baseline = (Resolve-Path -LiteralPath "$dir\..\edition64\review-rebuild\$edition\VHO.exe").Path
    & "$dir\AttachResources.exe" $baseline "$dir\$edition.6.0-core.exe" "$dir\patched-resources" "$destination\VHO.exe"
    if ($LASTEXITCODE -ne 0) { throw "$edition resource packing failed." }
    $file = Get-Item -LiteralPath "$destination\VHO.exe"
    Write-Output "$edition $($file.VersionInfo.FileVersion) $($file.Length) bytes"
}
