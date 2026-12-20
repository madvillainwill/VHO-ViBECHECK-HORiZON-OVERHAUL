<h2 align="center">ViBECHECK MOD LOADER LiTE</h2>

<p align="center">A complete Forza Horizon 6 UI overhaul through the eyes of a car enthusiast.</p>

<p align="center">
  <a href="https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v3.0-alpha-b303/VML-Lite-3.0-alpha-b303.zip"><img src="https://img.shields.io/badge/DOWNLOAD-VML%20LITE%203.0%20ALPHA-A970FF?style=for-the-badge&logo=windows&logoColor=white" alt="Download"></a><br>
  <sub>Windows 10/11 &nbsp; · &nbsp; Xbox app / PC Game Pass &nbsp; · &nbsp; <a href="https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/tag/v3.0-alpha-b303">b303 · Release notes</a></sub>
</p>

<p align="center">
  <a href="https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/"><img src="images/hud/hud-gen1.png" width="100%" alt="HUD preview with the Toyota Soarer and drift score at the top right and the Daikoku dockyard on the minimap"></a><br>
  <sub><a href="https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/">Explore the HUD preview ↗</a> · Gen 1 map textures · New textures coming soon</sub>
</p>

When I’m sideways at Daikoku, I want to see the next turn, where the other cars are and how close I am to the limiter. That’s why I moved the gauges and navigation out to the edges.

## Features

- **Driving HUD** — A compass across the top, convoy names above the map, drift radar and a combined speedometer and tachometer. The menus use a dark gradient.
- **Car card** — Your own livery sits in the top right. Long model names wrap along the hood. Turn on **Skill Feed Behind Car** to bring the score, multiplier and XP over to that corner.
- **Enhanced minimap (experimental)** — I’ve redrawn the Daikoku docks, the neighboring north quay and Ito Airfield for all four seasons. The rest of the map keeps its existing terrain. Choose **Miniature** for a smaller map under the compass or **No minimap** to hide it.
- **Cars** — A black interior for the 1997 Toyota Soarer 2.5 GT-T and Deep Smoke taillights for the 1999 Toyota Altezza. Both are optional and off by default.

## What I’m working on

The preview shows the new score style I’m testing under the car. I’m also working on the next set of map textures, starting with the pavement at Ito in winter. [See the roadmap](ROADMAP.md).

## A closer look at the docks

I had four warehouses on the map where the silos should be. On the right you can see the fix in b303, right down to the pipes between the tanks.

![North quay map detail, with four rectangular roofs on the left and four round silos connected by pipes on the right](images/hud/north-quay-b303.png)

## Quick start

1. Close FH6 and extract the [ZIP](https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v3.0-alpha-b303/VML-Lite-3.0-alpha-b303.zip) into its own folder. If you’re updating, put the EXE beside your existing state file and backups. Keep `mediapc` intact.
2. Run the EXE. In the **HUD** tab, tick **VIBECHECK HUD** and choose **Enhanced minimap** for the illustrated terrain. Review your selections across all tabs. Click **APPLY** once.
3. Close VML and start FH6. Set **HUD scale to 66%** and move **both safe zones fully out**.

Missing gauges or radar? Enable Speedometer and Drift Radar in FH6.

> [!WARNING]
> With **Weather Fix** enabled, switching photo mode weather back to **Default** can crash FH6.

> [!CAUTION]
> **No guarantees.** Modding can get an account or PC banned. I received a hardware ban during testing. Use at your own risk.

<details>
<summary><b>Mods, updates and removal</b></summary>

An asterisk marks options that still need in-game testing. Videos require local packs.

VML backs up the files it replaces. Keep `VML-Lite.state.txt`, `VML-Lite backups` and `mods` beside the EXE when updating. Stop if a backup warning appears.

Untick a mod and press **APPLY** to restore it, or choose **Remove everything**.

</details>

## How I built it

I drew the landmarks into the terrain so the game can still draw the route over them. For the file formats, coordinates and HUD layout, see my [map notes](docs/map-and-navigation.md), [UI reference](notes/README.md) and [Python tools](tools/README.md).

<details>
<summary><b>Credits</b></summary>

These FH6 mods inspired my first changes to the game. Thanks to their creators for sharing them.

| Inspired by | By |
|---|---|
| [Dark UI Overhaul - Dark Mode](https://www.nexusmods.com/forzahorizon6/mods/1202) | HUUSTL3R |
| [Enhanced Minimap HUD more FullScreen Loading](https://www.nexusmods.com/forzahorizon6/mods/1192) | Extressado |
| [Atmosphere Max](https://www.nexusmods.com/forzahorizon6/mods/432) | MikeSaito |
| [No Vignette](https://www.nexusmods.com/forzahorizon6/mods/1572) | Bigdaddy2I42 |
| [Rosy Sunsets And Sunrises](https://www.nexusmods.com/forzahorizon6/mods/1682) | TheBlackHand666 |
| [Fast Startup](https://www.nexusmods.com/forzahorizon6/mods/522) | TigerHix |
| [Silent Startup](https://www.nexusmods.com/forzahorizon6/mods/255) | MadMERCY |
| [True No Traffic](https://www.nexusmods.com/forzahorizon6/mods/541) | ItsReaperGirl |
| [No Transmission Whine](https://www.nexusmods.com/forzahorizon6/mods/97) | TheCordisDie |
| [Quick Wheelspins](https://www.nexusmods.com/forzahorizon6/mods/793) | Nelethor |

</details>

---

<p align="center"><sub><b>English</b> · <a href="i18n/README.es.md">Español</a> · <a href="i18n/README.pt-BR.md">Português</a> · <a href="i18n/README.fr.md">Français</a> · <a href="i18n/README.de.md">Deutsch</a> · <a href="i18n/README.it.md">Italiano</a> · <a href="i18n/README.ja.md">日本語</a> · <a href="i18n/README.ko.md">한국어</a> · <a href="i18n/README.zh-CN.md">简体中文</a></sub></p>

<p align="center"><sub><a href="ROADMAP.md">Roadmap</a> &nbsp; · &nbsp; <a href="mailto:will@vibecheckcarclub.net">Report a bug</a> &nbsp; · &nbsp; <a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a><br>Unofficial fan project. No affiliation with Playground Games, Xbox Game Studios or Microsoft. Use at your own risk.</sub></p>
