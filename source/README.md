# VHO 1.0 Beta · Build 1133

[Release and downloads](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v1.0-beta.1133) · [Archive SHA-256 values](release-manifest.json) · [Installation guide](../docs/README.md)

## Installer source

[Light](build1133/Light.cs) includes the installer and an empty `audio` folder. [Full Suite](build1133/Full.cs) includes the car tools, 145 world files, 95 additional scenery resources, 340 GEN5 map tiles and the same audio folder. Neither installer bundles a third-party plug-in.

The optional GEN5 Map archive is for Light. Extract it in the folder containing `VHO.exe` so that `maps/GEN5` sits under that folder. It contains only the map files already present in Full Suite. Both the pause map and the minimap use the same set of tiles.

The display version has restarted at 1.0 Beta. Compare builds by the cumulative build number. The historical counters include early development work and are approximate.

## Build

1. On 64-bit Windows with .NET Framework 4.8, download both signed archives and compare their SHA-256 values with the manifest. Extract both folders under one directory. Keep their original names.
2. Open [build1133](build1133/). Extract [Microsoft.Net.Compilers.Toolset 4.8.0](https://www.nuget.org/packages/Microsoft.Net.Compilers.Toolset/4.8.0) under `compiler` and copy the net40 DLL from [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6) next to [build-candidates.ps1](build1133/build-candidates.ps1).
3. Run the command below using a fresh output directory. Replace the two paths with your own.

```powershell
.\build-candidates.ps1 -ResourceRoot C:\VHO\reference -CandidateDir C:\VHO\rebuilt
```

The [input manifest](build1133/build-inputs.json) identifies the compiler, library, signed reference installers and companion files. The released pair already contains the preview images. A rebuild using the earlier signed Build 82 pair requires an additional `-PreviewRoot` pointing to the exact JPEGs listed in the input manifest. The [resource utility](build1133/AttachResources.cs) selects and verifies 462 resources for Light and 527 for Full Suite from the corresponding signed installer. The build also creates a separate GEN5-Map folder from Full Suite. The build number is replaced explicitly. The build produces unsigned copies. Module identifiers and compiler timestamps can vary between runs.

## Executable checksums

Both released executables have timestamped signatures from vibecheck, LLC. The signed code was checked against the reviewed unsigned candidate, excluding the Authenticode record and its related PE fields.

| Edition | Signed VHO.exe SHA-256 | Reviewed unsigned SHA-256 |
| --- | --- | --- |
| Light | c309da1bf8a23551687b24d9016e8c070101397808318ce141e8fbab2abfc9b0 | 0a60e0c2d927ab2b1e6eb0cc9a52677918295893df26d444dbd6e6e45664b692 |
| Full Suite | 1f6eb5672627a8c35a8d5eb5189d20b0d937638d3745275ebdb90bbc3a11e82e | e78d8b3dc88542884a5e6a93278cc3750a2abbd32b7a7af2b11706f8bd2069bf |

## Earlier code

[Build 82](build82/) · [5.4.8 review](archive/README-5.4.8.md) · [Earlier source listings](review/)

Gameplay and appearance still require in-game verification. See the [release notes](../docs/CHANGELOG.md) for known limitations.
