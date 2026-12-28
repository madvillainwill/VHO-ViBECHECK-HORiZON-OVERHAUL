# VHO 6.0 Build 73 — source and build review

This is the C# source that the two VHO 6.0 Beta installers were compiled from. Both public installers are Authenticode-signed by vibecheck, LLC and timestamped.

[Release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest.json)

## Files

- [Light.6.0.cs](build73/Light.6.0.cs) and [Full.6.0.cs](build73/Full.6.0.cs) — the complete installer code for each edition. It continues from the [5.4.8 code listings](review/), which were decompiled from the signed 5.4.8 installers.
- [build-candidates.ps1](build73/build-candidates.ps1) — compiles both editions and attaches the resources.
- [AttachResources.cs](build73/AttachResources.cs) — copies embedded resources from a 5.4.8 installer, then adds or replaces the 6.0 ones.
- [patch67.py](build73/patch67.py), [patch68.py](build73/patch68.py), [sheet68.py](build73/sheet68.py), [girls68.py](build73/girls68.py), [patch69.py](build73/patch69.py), [sheet69.py](build73/sheet69.py), [girls71.py](build73/girls71.py), [patch71.py](build73/patch71.py), [patch72.py](build73/patch72.py), [splash72.py](build73/splash72.py), [minimap73.py](build73/minimap73.py) and [controls73.py](build73/controls73.py) — the changes since the [build 66 source](archive/build66/): map and scenery files in normal folders, the new car chevrons and minimap layers, the skill feed pop-ins, the installer start and Apply fixes, the start menu buttons, the estate minimap and the pause menu controls.
- [Older sources and the 5.4.8 build review](archive/README-5.4.8.md)

## Build

1. Compile with Roslyn 4.8.0 (`microsoft.net.compilers.toolset`, net472) against .NET Framework 4.x.
2. Run AttachResources with [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6). It takes the 5.4.8 installer, the compiled 6.0 program and the changed 6.0 resources.

The changed resources are edited game menu pages, so they aren't in this folder. The public installers contain them, and I can send them to reviewers. Compiler output isn't byte-identical between runs, so compare the code and resources instead of a fresh build's hash.

## Checksums

| Edition | Signed VHO.exe SHA-256 | Unsigned build SHA-256 |
|---|---|---|
| Light | 6A26E49EF1C2B54117AC980242E21636CCB50BFBF3205B57F98554D81B468981 | 70F6AF7B5EEFB1AE6A396CC9EAECEF1425FAFDB01B286768CB227B961AED108D |
| Full | 0AA0F287B019096059389AA83D7A5BBEF1504DBD4012A7C135CA0583DAB5766A | 08968A23970A25C227D41908DA299C20C0D824BDB197CFF003F8FAE1BEE9EB42 |

Apart from the certificate and checksum fields, each signed file matches the unsigned build that was tested.

## What the installer does

It's a Windows app that puts edited files next to the game's own, keeps backups and can remove everything it added. There are no archives inside the download. The map and scenery files are in normal folders, and the installer checks every file name, size and SHA-256 before using them. Light has `Custom/World` (145 files). Full adds `Custom/Textures` (95 files) and `maps/GEN5` (340 files).

Install, upgrade from 5.4.8 and earlier 6.0 files, switching editions, saved configs and exact removal were tested on copies of the game files. It hasn't been checked in the game yet.
