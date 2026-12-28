# VHO 5.4.8 Build 64 — source and build review

These are the available development sources, review code listings and reproducibility steps for the two VHO 5.4.8 Windows installers. Both public installers contain a timestamped Authenticode-signed executable published by vibecheck, LLC.

[Current release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4.8-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest-5.4.8.json)

## Source files

- [Build 64 patch and packaging source](../build64/) — C# patchers, original seasonal card generator, payload verification metadata and rebuild script.
- [Historical development source](.) — recovered original Build 54 C# source and packer, original Build 62 and 63 patchers.
- [Light installer code listing](../review/Light.decompiled.cs) and [Full installer code listing](../review/Full.decompiled.cs) — complete C# listings decompiled directly from the exact signed public executables using ILSpy 9.1.0.7988. These listings support inspection of compiled methods. Compilation of the decompiled listings as fresh projects has not been verified.

Canonical original C# source for all intermediate changes in Builds 55–61 is unavailable in the current source archive. The maintained Build 64 process is an incremental build from a verified signed Build 63 executable. The released binaries were reproduced from that input and matched byte-for-byte after normalization of Authenticode certificate data and the PE checksum. Game asset payload archives and signing credentials are omitted from this source directory.

## Rebuild the two unsigned installers (Windows)

Requirements

- PowerShell, .NET Framework 4.x 64-bit C# compiler in C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe.
- Python 3.13 with Pillow 13.0.0 installed (python -m pip install Pillow==13.0.0).
- [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6) net40 DLL. The tested DLL SHA-256 is listed below.
- The exact prior signed Build 63 executable retained in the project archive, compact texture and map ZIPs from the current Full release, and the installed game's OfflineThumbnails.zip. The old executable is retained in the project archive and can be supplied to reviewers on request. It is an input to the incremental build, and the current public release remains 5.4.8.

From the repository root, run the following in PowerShell. Replace the example input paths with the matching local files. Choose a new output directory.

    ./source/build64/rebuild.ps1 -PreviousExe 'C:/Inputs/Build63/VHO.exe' -TextureZip 'C:/Inputs/VHO 5.4.8 Full/Custom/Textures.zip' -MapZip 'C:/Inputs/VHO 5.4.8 Full/maps/Gen4.zip' -ThumbnailZip 'C:/FH6/Content/media/UI/Textures/OfflineThumbnails.zip' -MonoCecil 'C:/Inputs/Mono.Cecil.dll' -OutputDir 'C:/Review/VHO-Build64' -Python 'python'

The script compiles the C# patchers, builds the unsigned intermediate, updates the native version, extracts the HUD asset, applies the seasonal card edits from the local thumbnail mapping and writes the Light and Full executables. The expected intermediate and final HUD resource hashes are verified by the script. It does not install anything in the game or contact a signing service.

| Input | SHA-256 |
|---|---|
| Previous signed Build 63 VHO.exe | B5E6FE5F1CA2137E3C72A2FCE5DE14511871B031902BA9880429900803469B80 |
| Full Custom/Textures.zip | ADCD37771D44DC4B5A3C897ABC9CE3BDBB37EF1B48AFC3296C85C957536A06E9 |
| Full maps/Gen4.zip | 0BCB181483FB6A5BD632E3A415B92146C0C7159F2AFC5AFD8A898B18EF661E5A |
| Game OfflineThumbnails.zip | C8D8C1EABE6D2A62455DAE8BD79EC852B320EAEFBAEF33A125A9679243DEF15D |
| Mono.Cecil.dll | C41BDB9FFD3C5F6E17D2382C1012D73703E035E3F1100245FDD4E08C8DC6EB5B |

## Compare to the signed release

Extract the public archive and compare the reconstructed executable before signing.

    python ./source/build64/verify-rebuild.py 'C:/Inputs/VHO 5.4.8 Light/VHO.exe' 'C:/Review/VHO-Build64/Light/VHO.exe'
    python ./source/build64/verify-rebuild.py 'C:/Inputs/VHO 5.4.8 Full/VHO.exe' 'C:/Review/VHO-Build64/Full/VHO.exe'
    Get-AuthenticodeSignature 'C:/Inputs/VHO 5.4.8 Light/VHO.exe'
    Get-AuthenticodeSignature 'C:/Inputs/VHO 5.4.8 Full/VHO.exe'

The comparison removes only the PE Authenticode certificate table and zeros its directory entry and the PE checksum. The remaining PE bytes must match exactly.

| Edition | Signed executable SHA-256 | Rebuilt unsigned executable SHA-256 |
|---|---|---|
| Light | B924812D805F70BF98F9724B7BF4B76865409811061D3934A25DB20A273D252B | 1D70348123F6406284C4B820191881EE72FF437E1F57B78999FCE9390B855AA4 |
| Full | B06B4BD1B2DE5A742A4350C8BB8A2910AD4B22596147AA719E54A7679A6AF03E | 0B463A6F11F614B82EB6FB6B144086B1D1C4C5DD820B7CFF12D3DF61868FFAEC |

Both comparisons passed on December 27, 2026. The unsigned results match the published signed PE bodies exactly. Signing uses the publisher's Azure Artifact Signing identity and an Authenticode SHA-256 RFC 3161 timestamp. Build the files unsigned for review and use the existing signed public downloads for distribution.

## Installer layout and purpose

Light includes the executable, Custom/World.zip, and lightweight HUD and car features. Full also includes the compact Custom/Textures.zip and maps/Gen4.zip. The installer is a managed Windows UI application that checks desired selections, stages file overrides, records backups and supports restoration. It uses nested ZIPs because it needs verified payloads for the selected game-file changes.

The texture and map processing scripts and metadata are retained in [build64](../build64/). The source directory contains code and text metadata. Textures and tiered map data are shipped with the authorized release assets.

Exact package integrity, publisher signatures, isolated Light and Full installation, edition switching, per-tile matching, seasonal HUD output, Night FX toggling and exact restoration were tested. Live gameplay and menu navigation remain experimental.
