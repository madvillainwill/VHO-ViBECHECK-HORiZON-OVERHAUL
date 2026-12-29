# VHO 6.0 Build 79 — source and build review

This is the C# source that the two VHO 6.0 Beta installers were compiled from. Both public installers are Authenticode-signed by vibecheck, LLC and timestamped.

[Release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest.json)

## Files

- [Light.6.0.cs](build79/Light.6.0.cs) and [Full.6.0.cs](build79/Full.6.0.cs) — the complete installer code for each edition. It continues from the [5.4.8 code listings](review/), which were decompiled from the signed 5.4.8 installers.
- [build-candidates.ps1](build79/build-candidates.ps1) — compiles both editions and attaches the resources.
- [AttachResources.cs](build79/AttachResources.cs) — copies embedded resources from a 5.4.8 installer, then adds or replaces the 6.0 ones.
- [patch67.py](build79/patch67.py), [patch68.py](build79/patch68.py), [sheet68.py](build79/sheet68.py), [girls68.py](build79/girls68.py), [patch69.py](build79/patch69.py), [sheet69.py](build79/sheet69.py), [girls71.py](build79/girls71.py), [patch71.py](build79/patch71.py), [patch72.py](build79/patch72.py), [splash72.py](build79/splash72.py), [minimap73.py](build79/minimap73.py), [controls73.py](build79/controls73.py), [cars75.py](build79/cars75.py), [tint75.py](build79/tint75.py), [edges75.py](build79/edges75.py), [start75.py](build79/start75.py), [speed76.py](build79/speed76.py), [records76.py](build79/records76.py), [hdmap76.py](build79/hdmap76.py), [flames76.py](build79/flames76.py), [bigfire77.py](build79/bigfire77.py), [audiobrowse77.py](build79/audiobrowse77.py), [text77.py](build79/text77.py), [flamesize77.py](build79/flamesize77.py), [fix78.py](build79/fix78.py), [fix79.py](build79/fix79.py), [quiet79.py](build79/quiet79.py), [chevron79.py](build79/chevron79.py), [tree79.py](build79/tree79.py), [pausemap79.py](build79/pausemap79.py), [pausefx79.py](build79/pausefx79.py), [settings79.py](build79/settings79.py), [cardname79.py](build79/cardname79.py), [msgbox79.py](build79/msgbox79.py), [lupgrades79.py](build79/lupgrades79.py) and [lpaint79.py](build79/lpaint79.py) — the changes since the [build 66 source](archive/build66/): map and scenery files in normal folders, the new car chevrons and minimap layers, the skill feed pop-ins, the installer start and Apply fixes, the start menu buttons, the estate minimap, the pause menu controls, the wider car lists, the tint strength slider, the please-wait window at start, faster installs, cleaning up when VHO's own records are gone, new backfire flame pictures, bigger backfires, a Browse button for the audio pack, faster sliders, the two sound options, the minimap arrow that follows the car, the tree menus, the pause screen and the new upgrade and paint menus. The car lists that cars75.py and tint75.py read are packed inside the two .cs files.
- [Older sources and the 5.4.8 build review](archive/README-5.4.8.md)

## Build

1. Compile with Roslyn 4.8.0 (`microsoft.net.compilers.toolset`, net472) against .NET Framework 4.x.
2. Run AttachResources with [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6). It takes the 5.4.8 installer, the compiled 6.0 program and the changed 6.0 resources.

The changed resources are edited game menu pages, so they aren't in this folder, and some of the scripts need them to run. The public installers contain them, and I can send them to reviewers. Compiler output isn't byte-identical between runs, so compare the code and resources instead of a fresh build's hash.

## Checksums

| Edition | Signed VHO.exe SHA-256 | Unsigned build SHA-256 |
|---|---|---|
| Light | DE731730569281716289432238F723610BA527CB2BAE1901152274A9125BCE33 | AF13C4441B22279033C700841DF03ABD62D13B9EF9A0FF771EBAD95F90889015 |
| Full | E8AD58670220098034CBB9D3013155D15CABCFAD7EC1033D29385FF801ADDA53 | 6773B922FBBE308C4E1937E86E1632E0BA8D4EB376BF7494DDEA194A5663B18D |

Apart from the certificate and checksum fields, each signed file matches the unsigned build that was tested.

## What the installer does

It's a Windows app that puts edited files next to the game's own, keeps backups and can remove everything it added. There are no archives inside the download. The map and scenery files are in normal folders, and the installer checks every file name, size and SHA-256 before using them. Light has `Custom/World` (145 files). Full adds `Custom/Textures` (95 files) and `maps/GEN5` (340 files).

Install, upgrade from 5.4.8 and earlier 6.0 files, switching editions, saved configs and exact removal were tested on copies of the game files. It hasn't been checked in the game yet.
