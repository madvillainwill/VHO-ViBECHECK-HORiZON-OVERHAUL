<h2 align="center">ViBECHECK HORiZON OVERHAUL</h2>

<p align="center">I built this for Forza Horizon 6 on PC. Move the gauges, change the pause menu or try my hand-drawn maps.<br>It uses file overrides and in-game assets. No code injection.</p>

<p align="center">
  <a href="https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta-build40/VHO-v1.0-beta-build40.zip"><img src="https://img.shields.io/badge/DOWNLOAD-VHO%201.0%20BETA-A970FF?style=for-the-badge&logo=windows&logoColor=white" alt="Download"></a><br>
  <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize"><b>Try the drag-and-drop HUD demo ↗</b></a><br>
  <sub>Windows 10/11 &nbsp; · &nbsp; Xbox app / PC Game Pass &nbsp; · &nbsp; <a href="https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/latest">v1.0 (beta) build40 · Release notes</a></sub>
</p>

<p align="center">
  <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/"><img src="images/hud/hud-b40.jpg" width="100%" alt="Driving HUD over a game screenshot: convoy list and minimap on the left, compass at the top, car card and skill feed at the top right, radar and speedometer at the bottom right"></a><br>
  <sub><a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/">Explore the HUD callouts ↗</a> · Build 40 preview of the recommended VHO setup, drawn over a real game screenshot</sub>
</p>

[Quick start](#quick-start) · [Changelog](CHANGELOG.md) · [Files to keep when updating](#files)

<details>
<summary><b>HUD key · 9 controls</b></summary>

| On screen | What it does |
| --- | --- |
| [**1 · Compass**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-1) | Check your heading without opening the map. |
| [**2 · Convoy**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-2) | Read the time splits to the right of each driver. |
| [**3 · VIBELINKGPS & FORZALINK**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-3) | Find the GPS status and chat shortcut. |
| [**4 · Enhanced minimap**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-4) | Follow the route past the tanks and ramps at Daikoku. |
| [**5 · Drift radar**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-5) | See cars beside you when you’re running tandems. |
| [**6 · Gauges**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-6) | Read speed, gear and revs in one dial. |
| [**7 · Car panel & skill feed**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-7) | See your livery, skill chain, drift points and personal best. |
| **Name tags** | Pick out the driver you’re chasing. |
| **Rear proximity arc** | Watch the gap to the car on your bumper. |

</details>

## HUD Maker

Open **HUD → HUD Maker → Customize HUD**. Drag an item to move it and scroll to resize. Choose **Save layout**, then **Apply** with FH6 closed. [Try the browser demo](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize) · [Presets and backups](docs/hud-layouts.md)

![HUD Maker with the minimap selected](images/hud/maker-b40.png)

## Mods you can combine

| Tab | What you can change |
| --- | --- |
| **HUD** | The recommended VHO setup includes the enhanced minimap, gauges, radar, convoy list, car card, skill feed, Quiet Boot, Skip Festival Clips and Quick Wheelspins. It’s the base I test first, and the other options build on it. HUD Maker sits below it. |
| **Cars** | Smoked tails (8 cars), Dark interiors (6 cars), Both (14 cars), optional Tire Shine and the optional white center LCD for the 1995 Corvette ZR-1\*. |
| **Game** | Weather Fix, No Traffic\*, and ViBunny Kisses on the loading screens. |
| **Experimental** | Tree menu for pause, garage, upgrades and tuning. Splash screens are separate. |
| **Videos** | Menu video, loading videos and loading logo. This tab only appears if you already have the matching video packs. They aren’t part of the download. |

**What it looks like**

![Minimap with no terrain, with gen 1 terrain and with the current terrain around the Tokyo City silos. The no-terrain shot is a different spot](images/changelog/map-industrial.jpg)

<sub>No terrain → gen 1 → current. The first shot is a different spot.</sub>

The roads around 18 drift zones, from Red Road and Hakone to Mt. Haruna and Thunderbird, are redrawn in all four seasons (Builds 35 and 36).

![Smoked tail lights on the 1999 Toyota Altezza](images/changelog/smoked-tails.jpg)

See the [changelog](CHANGELOG.md) for the highlights with pictures, and the [release notes](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/latest) for every change in the current build. I’ve driven Build 37. Builds 38 to 40 have only passed the checks outside the game. If a menu misbehaves, turn **Tree menu** off under **Experimental** and select **Apply**.

In this beta, Tree-menu labels stay on one line, the compass is shorter on 16:9 screens, online event and results layouts have been revised, and the car name fits a dedicated area with scrolling for exceptionally long text. Installer checks passed. The new appearance changes, race countdown, matchmaking and disconnect placement, controller navigation and sporadic menu crash still need in-game testing.

**No Traffic** removes traffic and Drivatars in free roam and can affect street races. **Load VHO HUD** turns it on. Since Build 40 it has its own switch under **Game**, so uncheck it there and select **Apply** if you want traffic. The pause vignette applies automatically with any mod.

<details>
<summary>See the installer and car lists</summary>

![HUD tab with the three enhanced minimap styles and HUD Maker](images/hud/preset-b40.png)

![Game tab with Weather Fix, No Traffic and ViBunny Kisses](images/hud/game-b40.png)

Selecting one car group restores the other managed group on Apply. Choose **Restore cars** to remove both groups. Tire Shine and the Corvette LCD have independent controls. Choose Satin, Gloss or Wet Look for sidewalls and uncheck the option to restore the original finish. The optional LCD preserves the existing needle colors. Check brake, indicator and reverse lights while parked. The Corvette LCD is marked with an asterisk because its appearance still needs in-game testing.

![Cars tab showing Tire Shine, the white Corvette LCD option and the three vehicle presets](images/hud/cars-b40.png)

</details>

### Tree menu

Select **Experimental → Tree menu** for categories on the left and choices beside them. The upgrade parts picker uses a vertical list. The World Map remains available from the pause menu. Leave Tree menu off to keep the usual tile layout.

### Ito Airfield

The enhanced minimap includes Tokyo North Quay, Daikoku, Ito Airfield, Main Festival and the roads around 18 drift zones across all four seasons. Select **Cell-shade redraw, desaturated** (the standard Industrial map) with clearer class-specific road outlines and improved terrain opacity. **Industrial HD (4K area detail)** adds optional higher-resolution runway and dockyard details. It keeps the original two lower mip levels and is experimental pending live texture-loading and performance checks. The high-contrast map style remains available.

![Ito Airfield runway and hangars with the four seasonal variants below](images/hud/ito-airfield.png)

## Quick start

1. Close FH6 and extract the Windows ZIP. If you’re updating, put the new EXE beside the old one. Keep your [install record and backups](#files) together.
2. Choose **Load VHO HUD** or select individual options from other tabs. Check every tab before you hit **Apply**. Unchecking a mod removes it.
3. Start FH6. Set **User Interface Scale to 66%** and move **both safe zone sliders all the way left**. VHO closes by itself when the game starts.

<details>
<summary>What’s in the recommended setup?</summary>

**Load VHO HUD** selects the enhanced minimap with Quick Wheelspins, Quiet Boot and Skip Festival Clips, and turns on No Traffic under **Game**. Choose Weather Fix, car presets, Tree menu and splash screens separately.

</details>

Missing gauges or radar? Enable Speedometer and Drift Radar in FH6.

> [!WARNING]
> With **Weather Fix** enabled, switching photo mode weather back to **Default** can crash FH6.

> [!CAUTION]
> **No guarantees.** Modding can get an account or PC banned. I received a hardware ban during testing. Use at your own risk.

## Files

For a fresh install, extract the ZIP to a writable folder on this PC. The current ZIP contains the standalone `VHO-v1.0-beta-build40.exe`. If you’re updating, put it in the folder that already has `VML-Lite.state.txt`.

**Matching files (external)** means the vehicle files already match VHO’s and this install does not own them. Apply and Remove leave those files in place.

If a file is read-only, check its permissions before trying again. Keep your original backups until you have removed the mods.

If other mods already use the same files, VHO lists them first. **Continue** saves and verifies a copy of each one before replacing it, and removing VHO puts those copies back. **Cancel** changes nothing. Keep backups on the PC that made them.

**Deleted the VHO folder?** Build 33 and later keep a second copy of the record and original files in `%LOCALAPPDATA%\VML-Lite\records`, and VHO uses it by itself. If an earlier build made the install and its folder is gone, choose **Tools → Remove installed mods**. VHO moves its old files to a `Set aside` folder beside the app. Then use **Verify and repair** in the Xbox app to get the original menu audio and splash screens back.

| Keep beside the app | Why |
| --- | --- |
| `VML-Lite.state.txt` | Tracks your installed mods. |
| `VML-Lite backups/` | Holds original files for removal and repair. |
| `HUD Backups/` | Saves your previous HUD when you edit an installed layout. |
| `Splash Images/` | Keeps imported launch images. Use 1920 × 1080 for the large image and 620 × 300 for the small one. |
| `mods/` | Holds optional local video packs. |
| `Set aside/` | Holds files VHO moved out of the way instead of deleting. Safe to delete once you’ve checked it. |

Leave `mediapc` in the game folder. If you see a backup warning, stop before applying changes. To go back to stock, choose **Tools → Remove installed mods**.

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
