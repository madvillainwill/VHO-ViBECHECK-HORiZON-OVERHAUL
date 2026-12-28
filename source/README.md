# VHO 6.0 Build 66 — source and build review

This is the C# source that the two VHO 6.0 Beta installers were compiled from. Both public installers are Authenticode-signed by vibecheck, LLC and timestamped.

[Release](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta) · [Mod page](https://www.nexusmods.com/forzahorizon6/mods/2318) · [Release SHA-256 manifest](release-manifest.json)

## Files

- [Light.6.0.cs](build66/Light.6.0.cs) and [Full.6.0.cs](build66/Full.6.0.cs) — the complete installer code for each edition. It continues from the [5.4.8 code listings](review/), which were decompiled from the signed 5.4.8 installers.
- [build-candidates.ps1](build66/build-candidates.ps1) — compiles both editions and attaches the resources.
- [AttachResources.cs](build66/AttachResources.cs) — copies embedded resources from a 5.4.8 installer, then adds or replaces the 6.0 ones.
- [patch66.py](build66/patch66.py) — the last source change: saved configs from 5.4.8 and the GEN5 wording.
- [Older sources and the 5.4.8 build review](archive/README-5.4.8.md)

## Build

1. Compile with Roslyn 4.8.0 (`microsoft.net.compilers.toolset`, net472) against .NET Framework 4.x.
2. Run AttachResources with [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6). It takes the 5.4.8 installer, the compiled 6.0 program and the changed 6.0 resources.

The changed resources are edited game menu pages, so they aren't in this folder. The public installers contain them, and I can send them to reviewers. Compiler output isn't byte-identical between runs, so compare the code and resources instead of a fresh build's hash.

## Checksums

| Edition | Signed VHO.exe SHA-256 | Unsigned build SHA-256 |
|---|---|---|
| Light | 41B5B53E87AAD6DB227B5EFA69F6137B53BD699A761B28660B23292E8E6EB7CB | C45B49260982CA7A1B95F57BC7BF8C561F23DFD2CC75509AB8192842E93F2013 |
| Full | A4A4B2223DE10290A54046D205209AAD0A71746054ED2034F96531BC888BA3F1 | D31E7C13F8FB6A41201A2D33F7F1A35BC26E7010B1ADF35DC7D9321A3F0151BD |

Apart from the certificate and checksum fields, each signed file matches the unsigned build that was tested.

## What the installer does

It's a Windows app that puts edited files next to the game's own, keeps backups and can remove everything it added. The nested ZIPs hold map and scenery files, checked by hash before use. Light has `Custom/World.zip`. Full adds `Custom/Textures.zip` and `maps/Gen4.zip`.

Install, upgrade from 5.4.8, switching editions, saved configs and exact removal were tested on copies of the game files. It hasn't been checked in the game yet.
