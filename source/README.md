# VHO 6.0 Build 72 — source and build review

This is the C# source that the two VHO 6.0 Beta installers were compiled from. Both public installers are Authenticode-signed by vibecheck, LLC and timestamped.

[Release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest.json)

## Files

- [Light.6.0.cs](build72/Light.6.0.cs) and [Full.6.0.cs](build72/Full.6.0.cs) — the complete installer code for each edition. It continues from the [5.4.8 code listings](review/), which were decompiled from the signed 5.4.8 installers.
- [build-candidates.ps1](build72/build-candidates.ps1) — compiles both editions and attaches the resources.
- [AttachResources.cs](build72/AttachResources.cs) — copies embedded resources from a 5.4.8 installer, then adds or replaces the 6.0 ones.
- [patch67.py](build72/patch67.py), [patch68.py](build72/patch68.py), [sheet68.py](build72/sheet68.py), [girls68.py](build72/girls68.py), [patch69.py](build72/patch69.py), [sheet69.py](build72/sheet69.py), [girls71.py](build72/girls71.py), [patch71.py](build72/patch71.py), [patch72.py](build72/patch72.py) and [splash72.py](build72/splash72.py) — the changes since the [build 66 source](archive/build66/): map and scenery files in normal folders, the new car chevrons and minimap layers, the skill feed pop-ins, the installer start and Apply fixes, and the start menu buttons.
- [Older sources and the 5.4.8 build review](archive/README-5.4.8.md)

## Build

1. Compile with Roslyn 4.8.0 (`microsoft.net.compilers.toolset`, net472) against .NET Framework 4.x.
2. Run AttachResources with [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6). It takes the 5.4.8 installer, the compiled 6.0 program and the changed 6.0 resources.

The changed resources are edited game menu pages, so they aren't in this folder. The public installers contain them, and I can send them to reviewers. Compiler output isn't byte-identical between runs, so compare the code and resources instead of a fresh build's hash.

## Checksums

| Edition | Signed VHO.exe SHA-256 | Unsigned build SHA-256 |
|---|---|---|
| Light | 5794B9D248BA26E5FF60C843E9F0D47133625DE0B401367A4DD01ECA3ABA335E | 4E128DD3F78D94EA55BBE60D304D1256C1DC0485B3E96D1CB5BD373306C91976 |
| Full | 6FEE19940AD63C0AF08EC447E8B56967E9047244CB91CC3CCB071936FD2D7188 | F39369FAE7D00CB901B48F4A92B4BD039A7182E41FF5573500916636AA41BE89 |

Apart from the certificate and checksum fields, each signed file matches the unsigned build that was tested.

## What the installer does

It's a Windows app that puts edited files next to the game's own, keeps backups and can remove everything it added. There are no archives inside the download. The map and scenery files are in normal folders, and the installer checks every file name, size and SHA-256 before using them. Light has `Custom/World` (145 files). Full adds `Custom/Textures` (95 files) and `maps/GEN5` (340 files).

Install, upgrade from 5.4.8 and earlier 6.0 files, switching editions, saved configs and exact removal were tested on copies of the game files. It hasn't been checked in the game yet.
