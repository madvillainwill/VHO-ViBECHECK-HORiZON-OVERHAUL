# VHO guide

[← Back to VHO](README.md)

## Before you apply changes

Close FH6 and VHO. [Download Full 493](README.md#download) manually and extract the entire ZIP into an empty folder. Keep the previous folder and its backups. Leave `Scenery`, `Custom`, `maps` and `audio` beside `VHO.exe`.

Open the extracted installer and check the version at the bottom. If the game was not found, use **Tools** to confirm the installation folder before making changes.

<img src="images/493/hud.png" width="790" alt="Full 493 installer with HUD presets and a missing game folder prompt">

If two copies of VHO are open, close one. Reload any settings that another window has changed before you try to save again.

<details>
<summary><b>What comes with Full?</b></summary>

**GEN6** sharpens roads and terrain on the minimap and the full map in the pause menu across all four seasons. The map, **HD scenery** and **Vehicle customization** each have their own switch. Build 493 is a Full release.

In Full, choose **VHO Dark Tree Menus** in Menu Layout. Drag headings or use the arrows, choose whether to hide Shop and set menu transparency. Save the layout before Apply.

<img src="images/484/layout.png" width="480" alt="Pause menu controls for heading order, Hide Shop and menu transparency">

</details>

<p align="center"><a href="images/shots/bmw-upgrades.jpg"><img src="images/shots/bmw-upgrades.jpg" width="49%" alt="BMW 850CSi · Dark upgrade menu and front lenses"></a> <a href="images/shots/skyline-trim.jpg"><img src="images/shots/skyline-trim.jpg" width="49%" alt="Skyline GT-R · Black badge, bumper and twin exhaust tips"></a></p>
<p align="center"><a href="images/shots/README.md">In-game gallery</a></p>

## Driving HUD

Start with **VHO+**. If you want less on screen, try **Minimalist** with the FH6 proximity radar set to bottom right.

Open **HUD Maker** to move, resize or hide any gauge. The car card shows your car in its current paint on the pause map.

<p align="center"><a href="images/shots/soarer-drift-hud.jpg"><img src="images/shots/soarer-drift-hud.jpg" width="49%" alt="Soarer · Proximity radar and tachometer in a drift"></a> <a href="images/shots/silvia-pause-map.jpg"><img src="images/shots/silvia-pause-map.jpg" width="49%" alt="Silvia K’s · Pause map, player marker and car card"></a></p>

## Vehicle customization in Full

Turn on **HUD → Vehicle customization** to reveal the **CARS** tab. [Pick one car or a group](custom.md#car-options) to change the lights, badges, chrome and interiors of supported cars. You can filter by make, model or year. Smoke the stock taillights or switch 388 variants to smoked clear lenses. Exhaust size and finish are separate, so you can change one and leave the other. **0%** is stock and **+100%** asks for double. Bumpers vary, so check the fit on yours.

<img src="images/shots/07-fairlady.jpg" width="100%" alt="Fairlady Z 432 bumper in black on the left and the earlier chrome finish on the right">

## Scenery in Full

Turn on **HD scenery** for sharper [cherry trees and foliage](menus-and-boot.md#gen5-hd-textures), roads and signs. You can keep GEN2 with the new scenery or use GEN6 with the original scenery. With HD scenery on, open [TOOLS → Drive Lab](menus-and-boot.md#drive-lab) for tree and grass settings.

## Custom media and optional downloads

In Full, open **MEDIA** to choose your own startup picture, loading screens, loading icon and menu video. [See media formats and sizes](custom.md#media).

In both editions, **QOL** includes [Revolusound Audio](custom.md#improved-audio) and [Fast Startup](menus-and-boot.md#fast-startup). Download them separately if you want them. Each installs a DLL in the game folder.

<details>
<summary><b>Good to know</b></summary>

- **HD scenery** in Full also changes the atmosphere with a VHO HUD. Nights are darker and fog is thicker.
- **Full** offers cosmetic effects such as retimed backfires and sharper wheels at speed.
- **HUD fit.** Try 66% interface scale and both safe-zone sliders all the way left.
- **No Traffic** starts unchecked. Turning it on can remove traffic from street races too.
- With **Weather fix** enabled, avoid **Default** and **Reset** for both time and weather in Photo Mode. **FH6 can crash.**
- **Sharper scenery can use more video memory.** If your card is short on it, leave HD scenery off.

</details>

## Updates and controls

**Quick start** works offline, and **GitHub guide** opens the one with pictures. **F1** opens help in HUD Maker. Music starts off, and **F8** mutes it during Apply.

Build 489 expects the older scenery layout. Use the [manual download](README.md#download) for 493. VHO asks before downloading compatible future updates. If you’d rather check yourself, clear **TOOLS → Check on launch**.

## If something goes wrong

**Check the installation first.** If the saved path is unavailable or the backup record belongs to a different location, leave both folders intact. Restore access to the original location. Confirm the correct game folder and its backups before you select a folder, apply changes or remove anything.

**Check the result.** Closing the completion window with Esc leaves the changes in place. If VHO reports files kept, check the original path and the dated **Set aside** folder. When two backups differ, that folder may contain another copy of an unchanged original. Compare the files before replacing anything.

Close FH6. For regular VHO changes, use **TOOLS → Remove installed mods**. To remove Fast Startup, go to **QOL → Fast Startup → Remove**.

Regular removal also clears the basic **Roadside textures** option. For tire smoke and custom Daikoku tests, open **TOOLS → Local experiments**. Use **Recover tests** if one got interrupted and **Restore tests** before you switch builds. If you used a separate tester, restore it from that tester.

<details>
<summary><b>Restore a HUD, check a conflict or repair game files</b></summary>

- **HUD only.** In **HUD Maker → Restore HUD**, choose an available backup. Review it and press **APPLY** with FH6 closed.
- **Locked or redirected path.** Close the app using the file. If another mod manager redirected a folder, restore its original location in that manager before retrying.
- **Missing install record.** Open VHO with its original folder and backups. Review the file list before approving any move. Check the results for edited screens saved under **Set aside**.
- **Shared files.** Leave `mediapc` in place. For example, `C:\XboxGames\Forza Horizon 6\Content\mediapc` can hold other mods and the file that tells VHO where to find your backups. Moving it won’t restore audio or remove separate DLLs.
- **Original files still missing.** Back up your other mods, then use **Verify and repair** in the Xbox app. Check the menu music, crowd and horns before reinstalling VHO.

</details>

Some car titles can overlap the character on the car card. On the 1974 Mazda 808 wagon, the grille and trim above the plate follow the Badges setting.

## How it works

[The FH6 Modding Handbook](VHO-Handbook.pdf) · 14 pages · PDF

In-game fonts, particle effects and texture comparisons. The first few pages are comments the developers left in the menus.

[Methods to Retire](VHO-Methods-to-Retire.pdf) · 8 pages · PDF

What failed, what worked instead and what wasn’t worth the extra size.

VHO changes game screens, textures and XML files. Modding still carries account risk.
