<h2 align="center">ViBECHECK MOD LOADER LiTE</h2>

<p align="center">I built this for Forza Horizon 6 on PC. Move the gauges, change the pause menu or try my hand-drawn maps.<br>It uses file overrides and in-game assets. No code injection.</p>

<p align="center">
  <a href="https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/download/v3.1-alpha-b16/VML-Lite-3.1-alpha-b16.zip"><img src="https://img.shields.io/badge/DOWNLOAD-VML%20LITE%203.1%20ALPHA-A970FF?style=for-the-badge&logo=windows&logoColor=white" alt="Download"></a><br>
  <a href="https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#customize"><b>Try the drag-and-drop HUD demo ↗</b></a><br>
  <sub>Windows 10/11 &nbsp; · &nbsp; Xbox app / PC Game Pass &nbsp; · &nbsp; <a href="https://github.com/madvillainwill/ViBECHECK-MOD-LOADER-VML/releases/tag/v3.1-alpha-b16">3.1 Alpha, Build 16 · Release notes</a></sub>
</p>

<p align="center">
  <a href="https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/"><img src="images/hud/hud-gen1.png" width="100%" alt="HUD preview with a Toyota Soarer alongside a GReddy Nissan 240SX, the car panel and drift score at the top right and the Daikoku dockyard on the minimap"></a><br>
  <sub><a href="https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/">Explore the nine HUD callouts ↗</a> · Gen 1 preview · The current layout puts the convoy at the top left</sub>
</p>

[Quick start](#quick-start) · [Files to keep when updating](#files)

<details>
<summary><b>HUD key · 9 controls</b></summary>

| On screen | What it does |
| --- | --- |
| [**1 · Compass**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-1) | Check your heading without opening the map. |
| [**2 · Convoy**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-2) | Read the time splits to the right of each driver. |
| [**3 · VIBELINKGPS & FORZALINK**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-3) | Find the GPS status and chat shortcut. |
| [**4 · Gen 1 minimap**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-4) | Follow the route past the tanks and ramps at Daikoku. |
| [**5 · Drift radar**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-5) | See cars beside you when you’re running tandems. |
| [**6 · Gauges**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-6) | Read speed, gear and revs in one dial. |
| [**7 · Name tags**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-7) | Pick out the driver you’re chasing. |
| [**8 · Car panel & skill feed**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-8) | See your livery, skill chain, drift points and personal best. |
| [**9 · Rear proximity arc**](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#hud-9) | Watch the gap to the car on your bumper. |

</details>

## Customize HUD

I keep my skill chain below the car. When I bank it, the score flashes purple and teal over the car. You can put yours wherever you like.

[![Browser demo of Customize HUD with the skill feed selected, a size slider and a visibility toggle](images/hud/layout-demo.png)](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#customize)

The [browser demo](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#customize) uses sample labels. In the loader, go to **HUD Customizer**. Drag to move, scroll to resize, then choose **Save layout**. [Presets and backups](docs/hud-layouts.md)

## Mods you can combine

| Tab | What you can change |
| --- | --- |
| **HUD** | Driving gauges, drift radar, convoy list, car card, skill feed, vinyl editor and dark car filters. Pick **Enhanced minimap**, **Miniature** or **No minimap**. |
| **Cars** | Black interior for the 1997 Toyota Soarer 2.5 GT-T and smoked taillights for the 1999 Toyota Altezza. Each is optional. |
| **HUD Customizer** | Arrange, resize or hide HUD elements and save your layout. |
| **Game** | Weather Fix and Quick Wheelspins. |
| **Experimental** | Three pause layouts, compact upgrade tabs and tuning, splash screens, traffic and startup options. |
| **Videos** | Menu video, loading videos and loading logo. This tab appears when you have the matching local files. |

I drew both dockyards, the roads between them and Ito Airfield for all four seasons. The art carries through every zoom level. [What I’m testing next](ROADMAP.md)

<details>
<summary>Which pause layout should I pick?</summary>

- **Tree menu** keeps the World Map at the bottom left across pause tabs. Compact category buttons sit beside the map. The garage uses the same left-hand layout and the camera stays unchanged.
- **Compact tabs** puts short labels under your profile and keeps the standard camera.
- **Tree menu + Flyby** uses the tree layout and tries a slow side sweep in supported scenes. Camera movement is experimental.

Choose one under **Experimental**. Leave all three off for the usual tile layout. The pause vignette applies automatically with any mod. **L / Preview tabs & tuning** gives parts a larger preview and keeps the car visible while tuning.

</details>

## A closer look at the docks

I had four warehouses on the map where the silos should be. On the right you can see the fix in b303, right down to the pipes between the tanks.

![North quay map detail, with four rectangular roofs on the left and four round silos connected by pipes on the right](images/hud/north-quay-b303.png)

## Quick start

1. Close FH6 and extract the Windows ZIP. If you’re updating, put the new EXE beside the old one. Keep your [install record and backups](#files) together.
2. Click **Use Will’s setup** or pick your own mods. Check every tab before you hit **Apply**. Unchecking a mod removes it.
3. Start FH6. Set **HUD scale to 66%** and move **both safe zone sliders all the way left**.

<details>
<summary>What’s in my setup?</summary>

My HUD, enhanced minimap, Weather Fix, No Traffic, Quick Wheelspins, Quiet Boot, Skip Festival Clips and Splash Screens. Pick the Toyota mods and garage menus separately.

</details>

Missing gauges or radar? Enable Speedometer and Drift Radar in FH6.

> [!WARNING]
> With **Weather Fix** enabled, switching photo mode weather back to **Default** can crash FH6.

> [!CAUTION]
> **No guarantees.** Modding can get an account or PC banned. I received a hardware ban during testing. Use at your own risk.

## Files

For a fresh install, extract the ZIP to a writable folder on this PC. The only file you need is `VML-Lite-3.1-alpha-b16.exe`. If you’re updating, put it in the folder that already has `VML-Lite.state.txt`.

**Matching files (external)** means the Toyota files already match VML and this install does not own them. Apply and Remove leave those files in place.

If a file is read-only, check its permissions before trying again. Keep your original backups until you have removed the mods.

If VML finds overrides for bundled files such as map icons without a matching record, choose **No** to stop and look for this PC’s original folder. If the record is gone, **Yes** saves and verifies a copy of each listed file before replacing it. Removing the mod restores those copies, which may include older mods. Keep backups on the PC that made them.

| Keep beside the app | Why |
| --- | --- |
| `VML-Lite.state.txt` | Tracks your installed mods. |
| `VML-Lite backups/` | Holds original files for removal and repair. |
| `HUD Backups/` | Saves your previous HUD when you edit an installed layout. |
| `Splash Images/` | Keeps imported launch images. Use 1920 × 1080 for the large image and 620 × 300 for the small one. |
| `mods/` | Holds optional local video packs. |

Leave `mediapc` in the game folder. If you see a backup warning, stop before applying changes. To go back to stock, choose **Remove everything**.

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
