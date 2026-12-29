# VHO 6.0 Build 81 — source and build review

This is the C# source that the two VHO 6.0 Beta installers were compiled from. Both public installers are Authenticode-signed by vibecheck, LLC and timestamped.

[Release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest.json)

## Files

- [Light.6.0.cs](build81/Light.6.0.cs) and [Full.6.0.cs](build81/Full.6.0.cs) — the complete installer code for each edition. It continues from the [5.4.8 code listings](review/), which were decompiled from the signed 5.4.8 installers.
- [build-candidates.ps1](build81/build-candidates.ps1) — compiles both editions and attaches the resources.
- [AttachResources.cs](build81/AttachResources.cs) — copies embedded resources from a 5.4.8 installer, then adds or replaces the 6.0 ones.
- [patch67.py](build81/patch67.py), [patch68.py](build81/patch68.py), [sheet68.py](build81/sheet68.py), [girls68.py](build81/girls68.py), [patch69.py](build81/patch69.py), [sheet69.py](build81/sheet69.py), [girls71.py](build81/girls71.py), [patch71.py](build81/patch71.py), [patch72.py](build81/patch72.py), [splash72.py](build81/splash72.py), [minimap73.py](build81/minimap73.py), [controls73.py](build81/controls73.py), [cars75.py](build81/cars75.py), [tint75.py](build81/tint75.py), [edges75.py](build81/edges75.py), [start75.py](build81/start75.py), [speed76.py](build81/speed76.py), [records76.py](build81/records76.py), [hdmap76.py](build81/hdmap76.py), [flames76.py](build81/flames76.py), [bigfire77.py](build81/bigfire77.py), [audiobrowse77.py](build81/audiobrowse77.py), [text77.py](build81/text77.py), [flamesize77.py](build81/flamesize77.py), [fix78.py](build81/fix78.py), [fix79.py](build81/fix79.py), [quiet79.py](build81/quiet79.py), [chevron79.py](build81/chevron79.py), [tree79.py](build81/tree79.py), [pausemap79.py](build81/pausemap79.py), [pausefx79.py](build81/pausefx79.py), [settings79.py](build81/settings79.py), [cardname79.py](build81/cardname79.py), [msgbox79.py](build81/msgbox79.py), [lupgrades79.py](build81/lupgrades79.py), [lpaint79.py](build81/lpaint79.py), [ahead80.py](build81/ahead80.py), [audiokeep81.py](build81/audiokeep81.py), [buy80.py](build81/buy80.py), [calm81.py](build81/calm81.py), [card80.py](build81/card80.py), [cars81.py](build81/cars81.py), [dash80.py](build81/dash80.py), [data80.py](build81/data80.py), [fast81.py](build81/fast81.py), [fav81.py](build81/fav81.py), [fire80.py](build81/fire80.py), [fps80.py](build81/fps80.py), [frame80.py](build81/frame80.py), [fx81.py](build81/fx81.py), [keep80.py](build81/keep80.py), [live80.py](build81/live80.py), [look80.py](build81/look80.py), [mono81.py](build81/mono81.py), [names80.py](build81/names80.py), [pause80.py](build81/pause80.py), [pausemap80.py](build81/pausemap80.py), [pops81.py](build81/pops81.py), [reuse81.py](build81/reuse81.py), [select80.py](build81/select80.py), [shadow81.py](build81/shadow81.py), [smoke80.py](build81/smoke80.py), [speed81.py](build81/speed81.py), [tall80.py](build81/tall80.py), [tele80.py](build81/tele80.py), [tele81.py](build81/tele81.py), [title81.py](build81/title81.py), [vapour81.py](build81/vapour81.py) and [zoom80.py](build81/zoom80.py) — the changes since the [build 66 source](archive/build66/): map and scenery files in normal folders, the new car chevrons and minimap layers, the skill feed pop-ins, the installer start and Apply fixes, the start menu buttons, the estate minimap, the pause menu controls, the wider car lists, the tint strength slider, the please-wait window at start, faster installs, cleaning up when VHO's own records are gone, new backfire flame pictures, bigger backfires, a Browse button for the audio pack, faster sliders, the two sound options, the minimap arrow that follows the car, the tree menus, the pause screen, the new upgrade and paint menus, the taller minimap, the car card and its effects, the car options with their colors and finishes, the car search, faster Apply, the Mono driving screen, the Fast Startup row and the darker Wheelspin. The car lists that cars75.py and tint75.py read are packed inside the two .cs files.
- [Older sources and the 5.4.8 build review](archive/README-5.4.8.md)

## Build

1. Compile with Roslyn 4.8.0 (`microsoft.net.compilers.toolset`, net472) against .NET Framework 4.x.
2. Run AttachResources with [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6). It takes the 5.4.8 installer, the compiled 6.0 program and the changed 6.0 resources.

The changed resources are edited game menu pages, so they aren't in this folder, and some of the scripts need them to run. The public installers contain them, and I can send them to reviewers. Compiler output isn't byte-identical between runs, so compare the code and resources instead of a fresh build's hash.

## Checksums

| Edition | Signed VHO.exe SHA-256 | Unsigned build SHA-256 |
|---|---|---|
| Light | E40467A1D1E4DF238CC92407FD00B5E8A32CA5DB1C94BD7935045EAB5BC0D112 | B2F305FE0A99EEB3C856E901BADE3D75D992A2084C4B00BBCECF18CC48DC88ED |
| Full | 903CC24D3A97B3BB7FA6F8A02087757FF3E3CBC62C938E63E93A07208B52605E | 0B3B4778F27B077B71A83DDA0C86FBC67AEFBD6F70778C3DAD206B1C5445061A |

Apart from the certificate and checksum fields, each signed file matches the unsigned build that was tested.

## What the installer does

It's a Windows app that puts edited files next to the game's own, keeps backups and can remove everything it added. There are no archives inside the download. The map and scenery files are in normal folders, and the installer checks every file name, size and SHA-256 before using them. Light has `Custom/World` (145 files). Full adds `Custom/Textures` (95 files) and `maps/GEN5` (340 files).

Install, upgrade from 5.4.8 and earlier 6.0 files, switching editions, saved configs and exact removal were tested on copies of the game files. It hasn't been checked in the game yet.
