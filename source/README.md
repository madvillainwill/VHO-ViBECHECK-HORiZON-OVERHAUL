# VHO 6.0 Build 82 — source and build review

This is the C# source that the two VHO 6.0 Beta installers were compiled from. Both public installers are Authenticode-signed by vibecheck, LLC and timestamped.

[Release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest.json)

## Files

- [Light.6.0.cs](build82/Light.6.0.cs) and [Full.6.0.cs](build82/Full.6.0.cs) — the complete installer code for each edition. It continues from the [5.4.8 code listings](review/), which were decompiled from the signed 5.4.8 installers.
- [build-candidates.ps1](build82/build-candidates.ps1) — compiles both editions and attaches the resources.
- [AttachResources.cs](build82/AttachResources.cs) — copies all 529 embedded resources from the matching signed 6.0 installer. The resource set is unchanged since Build 81.
- [patch67.py](build82/patch67.py), [patch68.py](build82/patch68.py), [sheet68.py](build82/sheet68.py), [girls68.py](build82/girls68.py), [patch69.py](build82/patch69.py), [sheet69.py](build82/sheet69.py), [girls71.py](build82/girls71.py), [patch71.py](build82/patch71.py), [patch72.py](build82/patch72.py), [splash72.py](build82/splash72.py), [minimap73.py](build82/minimap73.py), [controls73.py](build82/controls73.py), [cars75.py](build82/cars75.py), [tint75.py](build82/tint75.py), [edges75.py](build82/edges75.py), [start75.py](build82/start75.py), [speed76.py](build82/speed76.py), [records76.py](build82/records76.py), [hdmap76.py](build82/hdmap76.py), [flames76.py](build82/flames76.py), [bigfire77.py](build82/bigfire77.py), [audiobrowse77.py](build82/audiobrowse77.py), [text77.py](build82/text77.py), [flamesize77.py](build82/flamesize77.py), [fix78.py](build82/fix78.py), [fix79.py](build82/fix79.py), [quiet79.py](build82/quiet79.py), [chevron79.py](build82/chevron79.py), [tree79.py](build82/tree79.py), [pausemap79.py](build82/pausemap79.py), [pausefx79.py](build82/pausefx79.py), [settings79.py](build82/settings79.py), [cardname79.py](build82/cardname79.py), [msgbox79.py](build82/msgbox79.py), [lupgrades79.py](build82/lupgrades79.py), [lpaint79.py](build82/lpaint79.py), [ahead80.py](build82/ahead80.py), [audiokeep81.py](build82/audiokeep81.py), [buy80.py](build82/buy80.py), [calm81.py](build82/calm81.py), [card80.py](build82/card80.py), [cars81.py](build82/cars81.py), [dash80.py](build82/dash80.py), [data80.py](build82/data80.py), [fast81.py](build82/fast81.py), [fav81.py](build82/fav81.py), [fire80.py](build82/fire80.py), [fps80.py](build82/fps80.py), [frame80.py](build82/frame80.py), [fx81.py](build82/fx81.py), [keep80.py](build82/keep80.py), [live80.py](build82/live80.py), [look80.py](build82/look80.py), [mono81.py](build82/mono81.py), [names80.py](build82/names80.py), [pause80.py](build82/pause80.py), [pausemap80.py](build82/pausemap80.py), [pops81.py](build82/pops81.py), [reuse81.py](build82/reuse81.py), [select80.py](build82/select80.py), [shadow81.py](build82/shadow81.py), [smoke80.py](build82/smoke80.py), [speed81.py](build82/speed81.py), [tall80.py](build82/tall80.py), [tele80.py](build82/tele80.py), [tele81.py](build82/tele81.py), [title81.py](build82/title81.py), [vapour81.py](build82/vapour81.py) and [zoom80.py](build82/zoom80.py) — the changes since the [build 66 source](archive/build66/): map and scenery files in normal folders, the new car chevrons and minimap layers, the skill feed pop-ins, the installer start and Apply fixes, the start menu buttons, the estate minimap, the pause menu controls, the wider car lists, the tint strength slider, the please-wait window at start, faster installs, cleaning up when VHO's own records are gone, new backfire flame pictures, bigger backfires, a Browse button for the audio pack, faster sliders, the two sound options, the minimap arrow that follows the car, the tree menus, the pause screen, the new upgrade and paint menus, the taller minimap, the car card and its effects, the car options with their colors and finishes, the car search, faster Apply, the Mono driving screen, the Fast Startup row and the darker Wheelspin. The car lists that cars75.py and tint75.py read are packed inside the two .cs files.
- [Older sources and the 5.4.8 build review](archive/README-5.4.8.md)

## Build

The two C# files include the recovery and performance fixes. The historical scripts above describe earlier edits. You can build the current source directly on 64-bit Windows with .NET Framework 4.8.

1. Download the signed Light and Full packages and check the archive hashes against [the release manifest](release-manifest.json). Extract both edition folders under one directory, for example `C:\VHO\reference`.
2. In `build82`, extract Microsoft.Net.Compilers.Toolset 4.8.0 under `compiler` and place the net40 DLL from [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6) next to `build-candidates.ps1`.
3. Run `.\build-candidates.ps1 -ResourceRoot C:\VHO\reference` from that directory. Use `-CandidateDir` to select a fresh output folder for each run. The script reads the signed installers as resource containers. It leaves the rebuilt copies unsigned.

The embedded resources include edited game menus. They are distributed inside the installer. Compiler output can differ between builds, so compare the code and embedded resources separately.

## Checksums

| Edition | Signed VHO.exe SHA-256 | Unsigned build SHA-256 |
|---|---|---|
| Light | FE9361643AD3E05E4E8FCD7C11BDEB335E3D6F0531B65776BA718741EFA6D4A1 | CB86AF315E2E546FE96EE65C8575A243E7BC166938098987AE308E38777D8D0E |
| Full | CEC42602DD957A41036AEE6393F2AE528B0DC817501192FE30FB6876E9FC4C22 | F2644C7A6113A5262793B0EAEDF85D13934CF4B495BA86A27C7D687A0A5BAAAA |

Apart from the certificate and checksum fields, each signed file matches the unsigned build that was tested.

## What the installer does

It's a Windows app that puts edited files next to the game's own, keeps backups and can restore tracked changes. There are no archives inside the download. The map and scenery files are in normal folders, and the installer checks every file name, size and SHA-256 before using them. Light has `Custom/World` (145 files). Full adds `Custom/Textures` (95 files) and `maps/GEN5` (340 files).

Tests used copies of game files. Both editions matched Build 81’s output for the tested preset. Switching between editions, interrupted Apply recovery, locked Fast Startup updates, missing records, damaged backups and rejection of an altered texture were checked separately. When a backup cannot be verified, VHO lists the file for repair instead of replacing it. Gameplay and the appearance of HUD elements still need an in-game check.
