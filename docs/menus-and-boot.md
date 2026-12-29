# Menus and game settings

[← Back to VHO](README.md)

![Menu layout from 5.4.8, offline reconstruction using earlier game captures](images/548/menu-preview.png)

*Layout preview from 5.4.8. 6.0 adds darker panels and sharper outlines. Navigation and spacing haven’t been checked in the game yet.*

Pick one under **HUD → Menu layout**. Your HUD preset doesn't change it.

| Choice | What you get |
| --- | --- |
| **Stock Menus + Dark Mode** | The original layout with VHO's dark look |
| **VHO Dark Tree Menus** | Pause and garage as lists on the left, with nested trees |
| **Vanilla Menus** | The original menus |

Title controls sit at the top left. The game and VHO versions stay at the bottom left.

In Pause and its submenus, the shared button prompts sit beside your profile at the top left. Each prompt has a plain light grey outline. The Pause backdrop is darker, and GAME PAUSED shows above the map, in English only.

The start menu buttons are one size, each with a thin single-color outline. Arrows mark rows that open another list.

![The pause menu closed, with Cars open and with Creative Hub open](images/set/pause-tree.jpg)

- A main row shows its list beside it when you land on it. In the garage, that takes a quarter of a second, so holding the key doesn't race through the rows. Enter or Right goes in, Left or Esc comes back. The column you aren't in fades.
- The map stays at the bottom left. The driving minimap uses the same overhead angle as the pause map and rotates with your car. [Friend and convoy arrows](hud-maker.md#hd-map) still need a check in free roam and at the Estate.
- Each garage submenu starts level with its category, including **Cars → My Cars** and **Buy & Sell → Autoshow**. Right targets the first available item. Left targets its parent category.
- With **VHO Dark Tree Menus**, upgrade and paint menus show details on the left and a row of big tiles along the bottom, with the car in clear view. Look for **Engine Swaps and Bodykits** in English. The basket and the saved tune and design lists keep their old look for now.
- In **Tune**, branches connect each category to its settings, including **Brake**. Driving physics stay unchanged.
- With **VHO Dark Tree Menus**, the world map is already picked when you pause, so one press opens it. Down from **Exit Game** gets you there too.
- The tab for new and used cars is now just **Buy Cars**.
- **Convoy** gives the driver and car columns more room. The roster keeps the car class. The floating class badge is hidden.
- The menu and driving car cards share the same size and tilt. The player strip keeps the CREDITS label.

I still need to check the new upgrade and paint menus, keyboard and controller prompts, Tune spacing and Convoy navigation in FH6.

![The garage with Cars open and with Buy & Sell open](images/set/garage-tree.jpg)

<sub>Drawings made from the menus' own files.</sub>

**Menu opacity** in the HUD tab fades the panels down to 30%. Words and pop-ups stay solid.

Having trouble with a menu? Close FH6, choose **Vanilla Menus** and press **APPLY**. If the supercharger screen crashes, please [report the car, input device and last action](mailto:will@vibecheckcarclub.net). The cause is still open.

## Drive Lab

VHO includes **TOOLS → Drive Lab**. All tests are off by default. Close FH6, pick a setting and select **Keep choices**. Press **APPLY** on the main screen. To undo a test, switch it off, keep your choices and apply again.

- **Distant trees → Detail only**. VHO builds the extra tree detail from the matching original FH6 archive. The patch is included in both downloads. If your game files differ, leave tree detail off. Keep your original VHO folder for its backup.
- **Fades only** lets tree animation and shading fade farther out. **Detail + fades** combines both changes. Neither setting moves the tree models.
- **Grass → Longer fade** extends visibility. **Dense · higher cost** keeps the longer range and adds layers. Pick one.

Start with one scenery option on a familiar road. If you have little free video memory, skip distant tree detail and dense grass. I still need in-game comparisons of memory use and how abruptly scenery appears.

## Weather fix and No Traffic

Both are under **QOL**. No Traffic is on in the suggested setup.

- **Weather fix** tries to keep Photo Mode weather in free roam. Some sessions reset it. **Switching back to Default can crash FH6.**
- **No Traffic** removes traffic and Drivatars in free roam. Street races may lose traffic too.

## Crowd and horns

Two switches under **QOL** change the game's own sounds. Both start off.

- **No crowd noise** silences the crowds. Some festival background sound may go quiet too.
- **Quieter horns** lowers car horns to about half as loud.

They only work with the game version they were made for. If your sound file is different, VHO leaves it alone. I haven't heard either one in the game yet.

If VHO loses its install record, open **TOOLS → Remove installed mods**. Review the list before confirming. VHO can restore verified crowd and horn backups. If a file still needs repair, [follow the recovery steps](README.md#if-something-goes-wrong).

## Fast Startup

[Fast Startup by TigerHix](https://www.nexusmods.com/forzahorizon6/mods/522) is a separate mod that shortens the game's start. VHO doesn't include it.

**It includes a DLL (`version.dll`), and VHO copies it into the game folder.** Leave it out if you don't want one.

1. Under **QOL**, press **Open its Nexus page** and download it.
2. Close FH6. Choose **Browse and install** and select the download from TigerHix. Check the file before confirming. VHO copies it immediately when you confirm, without waiting for **APPLY**.
3. Use **Remove** in the same row to uninstall VHO’s copy. If the file has changed, check the message before taking any further action.

If another mod already put a `version.dll` there, VHO leaves it alone.

## Overhauled signage

Overhauled signage is part of [Full](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta). It installs 144 files with the rest of GEN5 HD Textures.

The set covers signs, festival flags and screens, club icons, flower clusters, a tunnel sign and a workshop crate.

Extract the whole download and keep the `Custom` and `maps` folders next to `VHO.exe`. Streamed world textures are experimental, so FH6 may still show the original artwork.

## GEN5 HD Textures

Full installs the whole pack when you press **APPLY**. There are no separate scenery switches. Light doesn't include it. GEN5 is the new name for the current HD map and scenery. The artwork carries over from 5.4.8.

- **HD map:** 340 terrain tiles across four seasons.
- **Cherry trees:** a 4K spring texture, three other seasonal canopies and three bark textures.
- **Foliage and trees:** 22 leaf and petal textures, plus 47 tree atlas and bark textures.
- **Ground:** 14 road and ground textures, four groundcover textures and a higher-detail festival grass.

Actual performance depends on the game’s streaming. To go back to the original scenery, use Light or **TOOLS → Remove installed mods**.
