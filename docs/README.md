# ViBECHECK HORiZON OVERHAUL

<p align="center"><b>English</b> · <a href="i18n/README.es.md">Español</a> · <a href="i18n/README.pt-BR.md">Português</a> · <a href="i18n/README.fr.md">Français</a> · <a href="i18n/README.de.md">Deutsch</a> · <a href="i18n/README.it.md">Italiano</a> · <a href="i18n/README.ja.md">日本語</a> · <a href="i18n/README.ko.md">한국어</a> · <a href="i18n/README.zh-CN.md">简体中文</a></p>

<p align="center"><img src="images/shots/01-purple-on-black.jpg" width="49%" alt="Black wagon with purple accents and black wheels"> <img src="images/shots/02-corvette-smoked-lights.jpg" width="49%" alt="Red and black Corvette with smoked taillights and black lettering"></p>
<p align="center"><a href="images/shots/README.md">View all nine photos</a></p>

**[VHO 1.0 Beta · Build 1134](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v1.0-beta.1134)** speeds up large car installations and checks for redirected folders before removal. Choose one installer for Forza Horizon 6 on Windows 10 or 11 with the Xbox app or PC Game Pass.

## Download

| Installer | What you get |
| --- | --- |
| **[VHO Light](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta.1134/VHO-1.0-Beta-Build-1134-Light.7z)** | The VHO driving HUD, HUD Maker, GEN2 terrain map, GPS, gauges, convoy list, dark menus and everyday settings. |
| **[VHO Full Suite](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta.1134/VHO-1.0-Beta-Build-1134-Full-Suite.7z)** | Everything in Light plus vehicle customization, cosmetic effects, the GEN5 map, HD scenery and signs, loading screens and custom media. |

**[Optional GEN5 Map for Light](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta.1134/VHO-1.0-Beta-Build-1134-GEN5-Map.7z)** sharpens the minimap and pause map. Full Suite already includes it. The add-on contains map files only.

Try the minimalist HUD and extra vinyl editor rows with [VHO 1.0 Beta · Build 1136 (Experimental)](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v1.0-beta.1136-experimental.1). Optional, Full Suite only.

**Upgrading from 6.0?** Choose Full Suite if you used car cosmetics, custom media or Drive Lab. The former VHO Lite HUD preset is now **VHO Compact** in both installers.

### Install

1. Close FH6. Extract one installer into a new folder. Keep your previous VHO folder and backups.
2. If you want GEN5 in Light, extract the add-on into the folder containing `VHO.exe`. Merge the `maps` folder so `maps/GEN5` sits inside the installer folder. [Check the folder layout](hud-maker.md#gen5-in-light).
3. Open `VHO.exe` and review your choices. Light starts with GEN2. For GEN5 in either edition, select a terrain preset such as **VHO+** or **VHO+ Mono** under **HUD** and check **GEN5 Map**. Full Suite starts with **GEN5 Map**, **HD scenery** and **Vehicle customization** on. You can change each independently.
4. Press **APPLY** with FH6 closed. VHO removes previously installed options you leave unchecked, including Full Suite features when switching to Light. Both editions support [backups and recovery](#if-something-goes-wrong).

<img src="images/1134/hud-light.png" width="48%" alt="VHO Light with its HUD presets and map control"> <img src="images/1134/hud-full.png" width="48%" alt="VHO Full Suite with independent map, scenery and vehicle options">

**Beta status.** This build still needs in-game testing, including the new menus. For the best fit, use 66% interface scale and move both safe-zone sliders all the way left.

## A driving screen you can read at a glance

<img src="images/shots/03-corvette-cockpit.jpg" width="100%" alt="Corvette cockpit with the minimap at lower left, car card at upper right and drift radar below">

The minimap shows real roads and buildings. Your own car, in its own paint, sits in the corner. Move, resize or hide any part with the HUD Maker.

## Vehicle customization in Full Suite

Turn on **HUD → Vehicle customization** to reveal the **CARS** tab. [Pick one car or a group](custom.md#car-options) to change the lights, badges, chrome and interiors of supported cars. A slider sets how dark the lights get. You can also change the badge color, take the badges off, or fit bigger exhaust pipes.

<p align="center"><img src="images/shots/04-fairlady-black-trim.jpg" width="49%" alt="Green Fairlady Z 432 with black trim around the rear lights and bumper"> <img src="images/shots/09-fairlady-chrome-trim.jpg" width="49%" alt="The same Fairlady Z 432 with chrome around the rear lights and bumper"></p>
<p align="center"><em>Fairlady Z 432 · After (black trim) / Before (chrome trim)</em></p>

## Scenery in Full Suite

Turn on **HD scenery** for sharper [cherry trees and foliage](menus-and-boot.md#gen5-hd-textures), roads and signs. You can keep GEN2 with the new scenery or use the GEN5 map with the original scenery. With HD scenery on, open [TOOLS → Drive Lab](menus-and-boot.md#drive-lab) for tree and grass settings.

## Custom media and optional downloads

In Full Suite, open **MEDIA** to choose your own startup picture, loading screens, loading icon and menu video. [See media formats and sizes](custom.md#media).

In both editions, **QOL** includes [Improved audio](custom.md#improved-audio) and [Fast Startup](menus-and-boot.md#fast-startup). Download them separately if you want them. Each installs a DLL in the game folder.

<details>
<summary><b>Good to know</b></summary>

- **HD scenery** in Full Suite also changes the atmosphere with a VHO HUD. Nights are darker and fog is thicker.
- **Full Suite** offers cosmetic effects such as retimed backfires and sharper wheels at speed.
- **Traffic is off by default.** Some street races may lose their traffic too. You can turn it back on in VHO.
- With **Weather fix** enabled, avoid **Default** and **Reset** for both time and weather in Photo Mode. **FH6 can crash.**
- **Sharper scenery can use more video memory.** Keep HD scenery off if your card is short on it.

</details>

## If something goes wrong

If VHO reports a linked file or folder, close the game and check whether a theme or mod manager redirected that folder. Restore its original location in that manager and retry. Leave the other folder and your backups intact. If a file is locked, close the app using it before trying again.

Close FH6. To restore just the HUD, choose **HUD Maker → Restore HUD** if a backup is available. Review it and press **APPLY**.

For Build 1136 experiments, use **TOOLS → Restore tests** before switching versions or uninstalling. The regular removal button leaves those tests in place.

To uninstall, open **TOOLS** and choose **Remove installed mods**. VHO can move edited screens to **Set aside**. Check the location in the results. If the install record is missing, review the file list before approving the move.

Keep your VHO backups. If a game file still needs repair, back up your other mods before using **Verify and repair** in the Xbox app. Check the menu music, crowd and horns before reinstalling.

As a last resort, close FH6 and back up the entire mediapc folder outside the game. Check that the backup opens before deleting mediapc. Deleting it removes every mod in that folder. It cannot restore audio files in media or remove separate DLLs.

Some car titles can overlap the character on the car card. On the 1974 Mazda 808 wagon, the grille and trim above the plate follow the Badges setting.

## How it works

VHO changes game screens, textures and XML files. Modding still carries account risk.

Signed by vibecheck, LLC. Also on [Nexus Mods](https://www.nexusmods.com/forzahorizon6/mods/2318). [Send feedback](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/issues)

<sub>[HUD Maker](hud-maker.md) · [Menus](menus-and-boot.md) · [Cars and media](custom.md) · [Release notes](CHANGELOG.md) · [Roadmap](ROADMAP.md) · [Source](../source/README.md) · [Research](notes/README.md) · [Try it in your browser](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/)</sub>
