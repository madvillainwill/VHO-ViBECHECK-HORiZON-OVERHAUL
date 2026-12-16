<p align="center"><img src="images/header.webp" width="100%" alt="ViBECHECK night cruise"></p>

<h1 align="center">ViBECHECK MOD LOADER LiTE <sup>2.1 alpha</sup></h1>

<p align="center"><b>A complete custom HUD, cleaner menus and realistic lighting for Forza Horizon 6. One small installer, one click.</b></p>

<p align="center">
  <a href="https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v2.1-alpha/VML-Lite-2.1-alpha-b183.zip"><img src="https://img.shields.io/badge/DOWNLOAD-VML%20LITE%202.1%20ALPHA-A970FF?style=for-the-badge&logo=windows&logoColor=white" alt="Download"></a>
</p>
<p align="center"><sub>Xbox app / Game Pass PC · Windows 10/11 · any resolution or aspect ratio · no install, no DLLs</sub></p>

---

## What you get

| | |
|---|---|
| **HUD** | A sharp minimap with chevron cars, compass, navi rows, convoy list, drift radar, a clean thin speedo, skill feed with the XP and drift score beside it, clean name tags and a readable telemetry page. Also comes in hot pink (GIRLFROMEUROPE), with the minimap further out. |
| **Look** | Clean, OLED inspired menus with a 4-row car select, realistic lighting, realistic nights, no vignette, no motion blur, quick animations. |
| **Game** | Photo mode weather that sticks, empty roads, a quiet boot, no festival clips, quick wheelspins. |
| **Videos** | Club start screen, loading video with tips, spinning loading logo. |

Every piece is its own switch. Tick what you want, press **APPLY**, untick to put the game back. A small <b>*</b> next to a name means it has not been tried in game yet.

## Screenshots

<p align="center"><a href="images/hud.png"><img src="images/hud.png" width="100%" alt="HUD tab"></a></p>
<p align="center"><sub><b>HUD</b> · the whole on-screen overhaul in one switch</sub></p>

<p align="center"><a href="images/look.png"><img src="images/look.png" width="100%" alt="Look tab"></a></p>
<p align="center"><sub><b>LOOK</b> · menus, lighting, nights and motion blur</sub></p>

<p align="center"><a href="images/game.png"><img src="images/game.png" width="100%" alt="Game tab"></a></p>
<p align="center"><sub><b>GAME</b> · weather, traffic, start-up and wheelspins</sub></p>

<p align="center"><a href="images/videos.png"><img src="images/videos.png" width="100%" alt="Videos tab"></a></p>
<p align="center"><sub><b>VIDEOS</b> · start screen, loading screen and logo</sub></p>

<p align="center"><sub>Click any picture to see it full size.</sub></p>

## How it works

- **Works inside the game's own files.** Every mod edits the game's existing UI and configuration files and reuses its own assets. No DLLs, nothing injected, no memory access.
- **Nothing is lost.** Every file it replaces is backed up first. Untick a mod, or press *Remove everything*, and the game is exactly as it was.
- **Any resolution, any screen shape.** The HUD is built in the game's own UI units and anchored to the screen corners, so it scales with your resolution, 1080p to 4K and up. The telemetry page, car select and compass are fitted to your monitor's exact shape when you install: 16:9, 16:10, 21:9, 32:9 and anything in between.
- **Light on your PC.** The animated header is a hardware-decoded video, so it stays smooth on modest PCs.

## Make it yours

Every colour, size, position and timing in the pack is a plain value, kept apart from the code that makes it work. Coming updates bring those values into the loader as settings, so you can tune the HUD and menus yourself without touching a file.

## Install

1. Close Forza Horizon 6.
2. Download **[VML-Lite-2.1-alpha-b183.zip](https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v2.1-alpha/VML-Lite-2.1-alpha-b183.zip)**, unzip, run `VML-Lite-2.1-alpha-b183.exe`. If Windows warns you: *More info → Run anyway*.
3. Tick what you want, press **APPLY**.
4. In the game's settings: **HUD scale 66%**, safe zone **all the way out**.

## Under the hood

Every change the pack makes, file by file, stock value next to new value:

| | |
|---|---|
| [Map and navigation](docs/map-and-navigation.md) | minimap, chevrons, roads, compass, convoy list, drift radar · 255 changes |
| [Gauges and feeds](docs/gauges-and-feeds.md) | speedo, tacho, telemetry, skill feed, name tags · 165 changes |
| [Menus and boot](docs/menus-and-boot.md) | menus, car select, splash, start-up, weather, videos · 185 changes |

The tools I built along the way, and what I learned about how the game stores its UI:

| | |
|---|---|
| [tools/](tools/) | game-zip repacker, BC7/BC1 texture codec, FMOD bank builder, a validator run against every stock file, HUD grid |
| [notes/](notes/) | how the game packs, scales and draws its HUD, map and menus, mapped file by file |

---

<p align="center"><sub><b>Alpha:</b> it runs on my setup every day, but expect rough edges. Bugs or ideas: <a href="mailto:will@vibecheckcarclub.net">will@vibecheckcarclub.net</a><br>
Unofficial fan project, not affiliated with Playground Games, Xbox Game Studios or Microsoft. Use at your own risk.<br>
<a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a></sub></p>
