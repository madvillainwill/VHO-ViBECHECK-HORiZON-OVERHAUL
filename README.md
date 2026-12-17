<p align="center"><img src="images/header.webp" width="100%" alt="ViBECHECK night cruise"></p>

<h1 align="center">ViBECHECK MOD LOADER LiTE <sup>2.1 alpha</sup></h1>

<p align="center"><b>A complete custom HUD, cleaner menus and realistic lighting for Forza Horizon 6. One small installer, one click.</b></p>

<p align="center">
  <a href="https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v2.1-alpha/VML-Lite-2.1-alpha-b204.zip"><img src="https://img.shields.io/badge/DOWNLOAD-VML%20LITE%202.1%20ALPHA-A970FF?style=for-the-badge&logo=windows&logoColor=white" alt="Download"></a>
</p>
<p align="center"><sub>Xbox app / Game Pass PC · Windows 10/11 · any resolution or aspect ratio · no install, no DLLs</sub></p>

<p align="center"><b>English</b> · <a href="i18n/README.es.md">Español</a> · <a href="i18n/README.pt-BR.md">Português</a> · <a href="i18n/README.fr.md">Français</a> · <a href="i18n/README.de.md">Deutsch</a> · <a href="i18n/README.it.md">Italiano</a> · <a href="i18n/README.ja.md">日本語</a> · <a href="i18n/README.ko.md">한국어</a> · <a href="i18n/README.zh-CN.md">简体中文</a></p>

---

## Features

| | |
|---|---|
| **HUD** | A sharp minimap with chevron cars, compass, navi rows, convoy list, drift radar, a clean thin speedo, skill feed with the XP and drift score beside it, clean name tags and a readable telemetry page. Also comes in hot pink (GIRLFROMEUROPE), with the minimap further out. |
| **Look** | Clean, OLED inspired menus with a 3-row car select, realistic lighting, realistic nights, no vignette, no motion blur, quick animations. |
| **Game** | Photo mode weather that sticks, empty roads, a quiet boot, no festival clips, quick wheelspins. |
| **Videos** | Club start screen, loading video with tips, spinning loading logo. |

Every piece is its own switch. Tick what you want, press **APPLY**, untick to put the game back. A small <b>*</b> next to a name means it has not been tried in game yet.

## Screenshots

All taken in game with the HUD installed. Other players' gamertags are blurred.

<p align="center"><a href="images/hud/full-hud.jpg"><img src="images/hud/full-hud.jpg" width="100%" alt="The full HUD in game"></a></p>
<p align="center"><sub><b>The full HUD</b> · compass, convoy list, VIBELINK navi rows, minimap, drift radar and speedo</sub></p>

<table>
<tr>
<td width="50%" align="center"><a href="images/hud/minimap.jpg"><img src="images/hud/minimap.jpg" alt="Custom minimap"></a><br><sub><b>Custom minimap</b> · tilted camera, chevron cars, cleaner roads, sharp icons</sub></td>
<td width="50%" align="center"><a href="images/hud/name-tags.jpg"><img src="images/hud/name-tags.jpg" alt="Name tags"></a><br><sub><b>Name tags</b> · small, see-through tags, teal pointers for friends and convoy</sub></td>
</tr>
<tr>
<td align="center"><a href="images/hud/gauges.jpg"><img src="images/hud/gauges.jpg" alt="Speedo and drift radar"></a><br><sub><b>Speedo and drift radar</b> · thin dial, RPM x 1000 beside the gear, radar above</sub></td>
<td align="center"><a href="images/hud/telemetry.jpg"><img src="images/hud/telemetry.jpg" alt="Telemetry page"></a><br><sub><b>Telemetry page</b> · wheel, gear gate and nine live readouts in one panel</sub></td>
</tr>
</table>

<p align="center"><a href="images/hud/skill-feed-night.jpg"><img src="images/hud/skill-feed-night.jpg" width="100%" alt="Skill feed and realistic nights"></a></p>
<p align="center"><sub><b>Skill feed and realistic nights</b> · headlights doing the work, score top left</sub></p>

## How it works

- **Works inside the game's own files.** Every mod edits the game's existing UI and configuration files and reuses its own assets. No DLLs, nothing injected, no memory access.
- **Nothing is lost.** Every file it replaces is backed up first. Untick a mod, or press *Remove everything*, and the game is exactly as it was.
- **Any resolution, any screen shape.** The HUD is built in the game's own UI units and anchored to the screen corners, so it scales with your resolution, 1080p to 4K and up. The telemetry page, car select and compass are fitted to your monitor's exact shape when you install: 16:9, 16:10, 21:9, 32:9 and anything in between.
- **Light on your PC.** The loader's animated header is a hardware-decoded video, so it stays smooth on modest PCs.

## Coming in future builds

Every colour, size, position and timing in the pack is a plain value, kept apart from the code that makes it work. Future builds bring those values into the loader as settings you choose yourself:

- **Static minimap zoom.** A slider to keep the minimap permanently closer in or further out. The most requested change so far.
- **More user options,** built from the same values: colours, sizes and positions of the HUD pieces and menus, no file editing.

## Install

1. Close Forza Horizon 6.
2. Download **[VML-Lite-2.1-alpha-b204.zip](https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v2.1-alpha/VML-Lite-2.1-alpha-b204.zip)**, unzip, run `VML-Lite-2.1-alpha-b204.exe`. If Windows warns you: *More info → Run anyway*.
3. Tick what you want, press **APPLY**.
4. In the game's settings: **HUD scale 66%**, safe zone **all the way out**.

> [!WARNING]
> **Photo mode weather:** never move the weather control left to **Default**, the game crashes. Pick any other weather and leave it there.

## Documentation

Every change the pack makes, file by file, stock value next to new value:

| | |
|---|---|
| [Map and navigation](docs/map-and-navigation.md) | minimap, chevrons, roads, compass, convoy list, drift radar · 255 changes |
| [Gauges and feeds](docs/gauges-and-feeds.md) | speedo, tacho, telemetry, skill feed, name tags · 165 changes |
| [Menus and boot](docs/menus-and-boot.md) | menus, car select, splash, start-up, weather, videos · 185 changes |

The tools I built along the way, and what I learned about how the game stores its UI:

| | |
|---|---|
| [tools/](tools/) | game-zip repacker, BC7/BC1 texture codec, FMOD bank tools, a validator run against every stock file, HUD grid |
| [notes/](notes/) | how the game packs, scales and draws its HUD, map and menus, mapped file by file |

---

<p align="center"><sub><b>Alpha:</b> it runs on my setup every day, but expect rough edges. Bugs or ideas: <a href="mailto:will@vibecheckcarclub.net">will@vibecheckcarclub.net</a><br>
Unofficial fan project, not affiliated with Playground Games, Xbox Game Studios or Microsoft. Use at your own risk.<br>
<a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a></sub></p>
