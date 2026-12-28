# VHO 6.0 Build 75 — source and build review

This is the C# source that the two VHO 6.0 Beta installers were compiled from. Both public installers are Authenticode-signed by vibecheck, LLC and timestamped.

[Release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest.json)

## Files

- [Light.6.0.cs](build75/Light.6.0.cs) and [Full.6.0.cs](build75/Full.6.0.cs) — the complete installer code for each edition. It continues from the [5.4.8 code listings](review/), which were decompiled from the signed 5.4.8 installers.
- [build-candidates.ps1](build75/build-candidates.ps1) — compiles both editions and attaches the resources.
- [AttachResources.cs](build75/AttachResources.cs) — copies embedded resources from a 5.4.8 installer, then adds or replaces the 6.0 ones.
- [patch67.py](build75/patch67.py), [patch68.py](build75/patch68.py), [sheet68.py](build75/sheet68.py), [girls68.py](build75/girls68.py), [patch69.py](build75/patch69.py), [sheet69.py](build75/sheet69.py), [girls71.py](build75/girls71.py), [patch71.py](build75/patch71.py), [patch72.py](build75/patch72.py), [splash72.py](build75/splash72.py), [minimap73.py](build75/minimap73.py), [controls73.py](build75/controls73.py), [cars75.py](build75/cars75.py), [tint75.py](build75/tint75.py), [edges75.py](build75/edges75.py) and [start75.py](build75/start75.py) — the changes since the [build 66 source](archive/build66/): map and scenery files in normal folders, the new car chevrons and minimap layers, the skill feed pop-ins, the installer start and Apply fixes, the start menu buttons, the estate minimap, the pause menu controls, the wider car lists, the tint strength slider and the please-wait window at start. The car lists that cars75.py and tint75.py read are packed inside the two .cs files.
- [Older sources and the 5.4.8 build review](archive/README-5.4.8.md)

## Build

1. Compile with Roslyn 4.8.0 (`microsoft.net.compilers.toolset`, net472) against .NET Framework 4.x.
2. Run AttachResources with [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6). It takes the 5.4.8 installer, the compiled 6.0 program and the changed 6.0 resources.

The changed resources are edited game menu pages, so they aren't in this folder. The public installers contain them, and I can send them to reviewers. Compiler output isn't byte-identical between runs, so compare the code and resources instead of a fresh build's hash.

## Checksums

| Edition | Signed VHO.exe SHA-256 | Unsigned build SHA-256 |
|---|---|---|
| Light | 96839BC48610ACC06B2D48D159D8466C7934499B28C7D6D818C234C62AE52E45 | 1AD38EE54D7AF9BE56BE4193101E35842BACED8030F86920D48E1F39A74FA590 |
| Full | C610E01DD1F883BD7B3F6565E8743D57BC1661C810661A8551183E2F83679E14 | 88231ED14F2E0BE2D794D91FB62494F914ACD038A2211CBEF69FBEAFA878AB8A |

Apart from the certificate and checksum fields, each signed file matches the unsigned build that was tested.

## What the installer does

It's a Windows app that puts edited files next to the game's own, keeps backups and can remove everything it added. There are no archives inside the download. The map and scenery files are in normal folders, and the installer checks every file name, size and SHA-256 before using them. Light has `Custom/World` (145 files). Full adds `Custom/Textures` (95 files) and `maps/GEN5` (340 files).

Install, upgrade from 5.4.8 and earlier 6.0 files, switching editions, saved configs and exact removal were tested on copies of the game files. It hasn't been checked in the game yet.
