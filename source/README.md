# Installer files and checksums

[Full and Lite downloads](../docs/README.md#download) · [VHO 2.0 checksums](vho-2.0-checksums.json) · [Build 1137 checksums](build1137-checksums.json)

To check your download in PowerShell, run `Get-FileHash .\VHO-2.0-Build-484-Full-Update.zip` from the folder containing the ZIP. Substitute the Lite filename if needed. Compare the result with the matching archive entry. The separate VHO.exe entry is for the signed installer after extraction.

## Build 1134 source archive

The source and instructions below apply to [Build 1134](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/blob/fa063647a729df2d43a1840aa71fba86e30dea90/docs/CHANGELOG.md#build-1134) only. This snapshot predates VHO 2.0.

[Archive SHA-256 values](release-manifest.json)

[Light](build1134/Light.cs) includes the installer and an empty `audio` folder. [Full Suite](build1134/Full.cs) includes the car tools, 145 world files, 95 additional scenery resources, 340 GEN5 map tiles and the same audio folder. Neither installer bundles a third-party plug-in.

The optional map archive for Light contained the same tiles as Full Suite. Current releases include the redraw in HD.

The display version has restarted at 1.0 Beta. Compare builds by the cumulative build number. The historical counters include early development work and are approximate.

## Build

1. On 64-bit Windows with .NET Framework 4.8, download both signed archives and compare their SHA-256 values with the manifest. Extract both folders under one directory. Keep their original names.
2. Open [build1134](build1134/). Extract [Microsoft.Net.Compilers.Toolset 4.8.0](https://www.nuget.org/packages/Microsoft.Net.Compilers.Toolset/4.8.0) under `compiler` and copy the net40 DLL from [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6) next to [build-candidates.ps1](build1134/build-candidates.ps1).
3. Run the command below using a fresh output directory. Replace the two paths with your own.

```powershell
.\build-candidates.ps1 -ResourceRoot C:\VHO\reference -CandidateDir C:\VHO\rebuilt
```

The [input manifest](build1134/build-inputs.json) identifies the compiler, library, signed reference installers and companion files. The released pair already contains the preview images. A rebuild using the earlier signed Build 82 pair requires an additional `-PreviewRoot` pointing to the exact JPEGs listed in the input manifest. The [resource utility](build1134/AttachResources.cs) selects and verifies 462 resources for Light and 527 for Full Suite from the corresponding signed installer. The build also creates a separate GEN5-Map folder from Full Suite. The build number is replaced explicitly. The build produces unsigned copies. Module identifiers and compiler timestamps can vary between runs.

## Executable checksums

Both released executables have timestamped signatures from vibecheck, LLC. The signed code was checked against the reviewed unsigned candidate, excluding the Authenticode record and its related PE fields.

| Edition | Signed VHO.exe SHA-256 | Reviewed unsigned SHA-256 |
| --- | --- | --- |
| Light | e610de06b42c3964adddd26fb272e551efe914ad7055b4fa0d9b49b707ddfebf | 791740824b51db39820b032671e8004150bdd0296e9795bd1bd1c208c2e60563 |
| Full Suite | ff1ce5b5bb8bf0a54c3b8dcb005d5de8baaf099968e1178abfec344dfeeab11a | 6f6e9e529faaad7ab97a2177453c6e0b944ea93d7b7502ba732f8ed6dc8c1479 |

## Earlier code

[Build 82](build82/) · [5.4.8 review](archive/README-5.4.8.md) · [Earlier source listings](review/)

Gameplay and appearance still require in-game verification. See the [release notes](../docs/CHANGELOG.md) for known limitations.
