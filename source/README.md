# VHO 6.0 Build 76 — source and build review

This is the C# source that the two VHO 6.0 Beta installers were compiled from. Both public installers are Authenticode-signed by vibecheck, LLC and timestamped.

[Release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest.json)

## Files

- [Light.6.0.cs](build76/Light.6.0.cs) and [Full.6.0.cs](build76/Full.6.0.cs) — the complete installer code for each edition. It continues from the [5.4.8 code listings](review/), which were decompiled from the signed 5.4.8 installers.
- [build-candidates.ps1](build76/build-candidates.ps1) — compiles both editions and attaches the resources.
- [AttachResources.cs](build76/AttachResources.cs) — copies embedded resources from a 5.4.8 installer, then adds or replaces the 6.0 ones.
- [patch67.py](build76/patch67.py), [patch68.py](build76/patch68.py), [sheet68.py](build76/sheet68.py), [girls68.py](build76/girls68.py), [patch69.py](build76/patch69.py), [sheet69.py](build76/sheet69.py), [girls71.py](build76/girls71.py), [patch71.py](build76/patch71.py), [patch72.py](build76/patch72.py), [splash72.py](build76/splash72.py), [minimap73.py](build76/minimap73.py), [controls73.py](build76/controls73.py), [cars75.py](build76/cars75.py), [tint75.py](build76/tint75.py), [edges75.py](build76/edges75.py), [start75.py](build76/start75.py), [speed76.py](build76/speed76.py), [records76.py](build76/records76.py), [hdmap76.py](build76/hdmap76.py) and [flames76.py](build76/flames76.py) — the changes since the [build 66 source](archive/build66/): map and scenery files in normal folders, the new car chevrons and minimap layers, the skill feed pop-ins, the installer start and Apply fixes, the start menu buttons, the estate minimap, the pause menu controls, the wider car lists, the tint strength slider, the please-wait window at start, faster installs, cleaning up when VHO's own records are gone, and new backfire flame pictures. The car lists that cars75.py and tint75.py read are packed inside the two .cs files.
- [Older sources and the 5.4.8 build review](archive/README-5.4.8.md)

## Build

1. Compile with Roslyn 4.8.0 (`microsoft.net.compilers.toolset`, net472) against .NET Framework 4.x.
2. Run AttachResources with [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6). It takes the 5.4.8 installer, the compiled 6.0 program and the changed 6.0 resources.

The changed resources are edited game menu pages, so they aren't in this folder. The public installers contain them, and I can send them to reviewers. Compiler output isn't byte-identical between runs, so compare the code and resources instead of a fresh build's hash.

## Checksums

| Edition | Signed VHO.exe SHA-256 | Unsigned build SHA-256 |
|---|---|---|
| Light | 9C664F6465219D170DADDF413F8BF00B846430AF23E151A9117A820D1AF7B6A3 | A4C605E97C85E99053CEA6BD4EA40096298D0C5DD5CC2161E310F42924ED2C2C |
| Full | 48701DE17175D2D1D88DAC8C7A2E2ED38F5B756FAA1535C2404A3722A56EDB49 | 1DCC540A230955872598AC778FDA81B9720468942CA90A111E5126F1E7D0A930 |

Apart from the certificate and checksum fields, each signed file matches the unsigned build that was tested.

## What the installer does

It's a Windows app that puts edited files next to the game's own, keeps backups and can remove everything it added. There are no archives inside the download. The map and scenery files are in normal folders, and the installer checks every file name, size and SHA-256 before using them. Light has `Custom/World` (145 files). Full adds `Custom/Textures` (95 files) and `maps/GEN5` (340 files).

Install, upgrade from 5.4.8 and earlier 6.0 files, switching editions, saved configs and exact removal were tested on copies of the game files. It hasn't been checked in the game yet.
