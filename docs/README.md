# ViBECHECK HORiZON OVERHAUL

<p align="center"><b>English</b> · <a href="i18n/README.es.md">Español</a> · <a href="i18n/README.pt-BR.md">Português</a> · <a href="i18n/README.fr.md">Français</a> · <a href="i18n/README.de.md">Deutsch</a> · <a href="i18n/README.it.md">Italiano</a> · <a href="i18n/README.ja.md">日本語</a> · <a href="i18n/README.ko.md">한국어</a> · <a href="i18n/README.zh-CN.md">简体中文</a></p>

<img src="images/600/top-picture.jpg" width="100%" alt="Smoked tail lights, black badges, Wet Look tires, HD cherry trees and the VHO driving screen, each one labelled">

**Give Forza Horizon 6 a new look.** A cleaner driving screen, darker menus, blacked-out cars and sharper scenery.

**Close FH6. Extract the whole folder. Open VHO.exe and press APPLY.** You can undo it from the same window.

<img src="images/600/hud-full.png" width="60%" alt="The VHO installer window with its four tabs and the APPLY button">

## Download

**[Get Light, 125 MB](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v6.0-beta/VHO-6.0-Light.7z)** · every feature and car option

**[Get Full, 704 MB](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v6.0-beta/VHO-6.0-Full.7z)** · everything in Light, plus sharper trees, roads, signs and maps

For Windows 10 and 11, Xbox app or PC Game Pass. Close the game before you install. This is a beta, and I haven't checked this version in the game yet, new menus included, so expect bugs.

## A driving screen you can read at a glance

<img src="images/shots/hud-labelled.jpg" width="100%" alt="Driving a red Toyota Supra with each part of the VHO screen labelled: compass, convoy list, terrain minimap, car card, skill feed, drift radar and gauges">

The minimap shows real roads and buildings. Your own car, in its own paint, sits in the corner. Move, resize or hide any part with the HUD Maker.

<sub>The skill feed box is from a second screenshot. Other drivers' names are changed.</sub>

## Blacked-out cars

Darken the lights, badges, chrome and cabins of hundreds of cars. A slider sets how dark the lights get. You can also change the badge color, take the badges off, or fit bigger exhaust pipes.

<details open>
<summary><b>Smoked tail lights</b></summary>
<p>
<img src="images/shots/groups/tails-9.jpg" width="32%" alt="Black Supra from behind with smoked tail lights and black badges">
<img src="images/shots/groups/tails-8.jpg" width="32%" alt="Black WRX from behind with smoked tail lights">
<img src="images/shots/groups/tails-1.jpg" width="32%" alt="Smoked tail lights on a red car, seen from behind">
<img src="images/shots/groups/tails-2.jpg" width="32%" alt="Smoked tail light bar on a white car">
<img src="images/shots/groups/tails-11.jpg" width="32%" alt="Close-up of smoked round tail lights on a black Skyline">
<img src="images/shots/groups/tails-6.jpg" width="32%" alt="White 240SX with smoked tail lights">
</p>
</details>

<details>
<summary><b>Black badges</b></summary>
<p>
<img src="images/shots/groups/badges-7.jpg" width="32%" alt="Black Toyota and Supra badges on a black Supra">
<img src="images/shots/groups/badges-1.jpg" width="32%" alt="Black front emblem on a white hatchback">
<img src="images/shots/groups/badges-2.jpg" width="32%" alt="Black model badge on a white tailgate">
<img src="images/shots/groups/badges-3.jpg" width="32%" alt="Black model badge on a red car, under the tail light">
<img src="images/shots/groups/badges-4.jpg" width="32%" alt="Front of a white hatchback with a black emblem">
</p>
</details>

<details>
<summary><b>Glossy black tires</b></summary>
<p>
<img src="images/shots/groups/tires-1.jpg" width="32%" alt="Glossy black tire sidewall on a black wheel">
</p>
</details>

## Sharper scenery in Full

<p><img src="images/shots/cherry-tree.jpg" width="49.5%" alt="Cherry tree in bloom beside a road in the game"> <img src="images/shots/cherry-canopy.jpg" width="49.5%" alt="Looking up through cherry blossom branches in the game"></p>

I rebuilt the game's own cherry trees, leaves, roads and signs with more detail, and redrew the map for all four seasons.

## Make it yours

Use your own startup picture, loading screens and menu video. Pick darker menus, or keep the originals. A character pops up when you finish a skill chain, and you can swap the loading icon for one you made.

<details>
<summary><b>Good to know</b></summary>

- **For the best fit,** set the game's UI scale to 66% and both safe-zone sliders all the way left.
- **Nights are darker** and fog is thicker with the VHO driving screen. Glare and lens flare are off.
- **Backfires** start blue, turn orange and are timed to feel more like a real car's. Wheels stay sharp at speed instead of blurring.
- **Traffic is off by default.** Some street races may lose their traffic too. You can turn it back on in VHO.
- **Photo Mode weather** can stay on while you drive, but some sessions reset it. Switching back to Default can crash the game.
- **Sharper scenery can use more video memory.** Pick Light if your card is short on it.

</details>

## Installer fixes

- If a Fast Startup update fails, VHO keeps track of the installed file so you can retry or remove it. Browse and install now asks you to confirm the destination.
- If the install record goes missing, VHO checks for sound edits even when you installed only crowd or horn changes. It asks before restoring verified originals and lists files that still need attention.
- Apply reuses verified texture data and car file checksums to reduce repeated work. Windows now identifies the Full installer correctly.

## If something goes wrong

Close FH6. In **TOOLS**, choose **Remove installed mods**. VHO can move edited screens to **Set aside**. Check the location in the results. If the install record is missing, review the file list before approving the move.

Keep your VHO backups. If a game file still needs repair, back up your other mods before using **Verify and repair** in the Xbox app. Check the menu music, crowd and horns before reinstalling.

As a last resort, close FH6 and back up the entire mediapc folder outside the game. Check that the backup opens before deleting mediapc. Deleting it removes every mod in that folder. It cannot restore audio files in media or remove separate DLLs.

Some car titles can overlap the character on the car card. On the 1974 Mazda 808 wagon, the grille and trim above the plate follow the Badges setting.

## How it works

VHO changes game screens, textures and XML files. Improved audio and Fast Startup are separate, optional downloads. Each installs a DLL in the game folder. Modding still carries account risk.

Signed by vibecheck, LLC. Also on [Nexus Mods](https://www.nexusmods.com/forzahorizon6/mods/2318). [Send feedback](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/issues)

<sub>Guides: [HUD Maker](hud-maker.md) · [Menus](menus-and-boot.md) · [Cars and media](custom.md) · [What changed](CHANGELOG.md) · [Source](../source/README.md) · [Research](notes/README.md) · [Try it in your browser](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/)</sub>
