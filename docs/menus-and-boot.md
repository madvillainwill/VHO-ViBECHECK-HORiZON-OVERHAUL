# Menus and game settings

[← Back to VHO](README.md)

In either edition, try **VHO Dark Tree Menus** for the garage. Both dark layouts target four rows in the vinyl catalog and editor picker, or five when space allows. Check a wide design and a tall one for clipping before resharing. The upgrade strip stays horizontal. Try its last part, open the basket and go back to check that focus returns to the same part.

If another theme redirects a menu folder, switch back to the original folder in the theme manager before you apply or remove VHO. The installer checks that folder even when both themes use an identical page.

Pick one under **HUD → Menu layout**. Your HUD preset doesn't change it.

| Choice | What you get |
| --- | --- |
| **Stock Menus + Dark Mode** | The original layout with VHO's dark look |
| **VHO Dark Tree Menus** | Pause and garage as lists on the left, with nested trees |
| **Vanilla Menus** | The original menus |

<img src="images/shots/06-vinyl-editor.jpg" width="100%" alt="Dark layer list beside the side view of a black and red livery in the vinyl editor">

This view shows the dark layer list in the livery editor. The extra rows in the experimental vinyl picker still need an in-game check.

Title controls sit at the top left. The game and VHO versions stay at the bottom left.

In Pause and its submenus, the shared button prompts sit beside your profile at the top left. Each prompt has a plain light grey outline. With VHO Dark Tree Menus, look for **PAUSED** at the top center and a subtle purple haze behind the car. Check that your name stays readable on the darker backdrop.

The start menu buttons are one size, each with a thin single-color outline. Arrows mark rows that open another list.

**VHO Dark Tree Menus**

- A main row shows its list beside it when you land on it. In the garage, that takes a quarter of a second, so holding the key doesn't race through the rows. Enter or Right goes in, Left or Esc comes back. The column you aren't in fades.
- The map stays at the bottom left. The driving minimap uses the same overhead angle as the pause map and rotates with your car. [Friend and convoy arrows](hud-maker.md#hd-map) still need a check in free roam and at the Estate.
- Each garage submenu starts level with its category, including **Cars → My Cars** and **Buy & Sell → Autoshow**. Right targets the first available item. Left targets its parent category.
- With **VHO Dark Tree Menus**, upgrade and paint menus show details on the left and a row of big tiles along the bottom, with the car in clear view. Look for **Engine Swaps and Bodykits** in English. The basket and the saved tune and design lists keep their old look for now.
- In **Tune**, branches connect each category to its settings, including **Brake**. Driving physics stay unchanged.
- With **VHO Dark Tree Menus**, the world map is already picked when you pause, so one press opens it. Down from **Exit Game** gets you there too.
- The tab for new and used cars is now just **Buy Cars**.
- **Convoy** gives the driver and car columns more room. The roster keeps the car class. The floating class badge is hidden.
- The menu and driving car cards share the same size and tilt. The player strip keeps the CREDITS label.

Upgrade and paint menus, keyboard and controller prompts, Tune spacing and Convoy navigation still need in-game checks.

**Menu opacity** in the HUD tab fades the panels down to 30%. Words and pop-ups stay solid.

Having trouble with a menu? Close FH6, choose **Vanilla Menus** and press **APPLY**. If the supercharger screen crashes, please [report the car, input device and last action](mailto:will@vibecheckcarclub.net). The cause is still open.

## Roadside textures and tire smoke

Keep both off for the original scenery. These options in HD need a driving check.

- **HUD → Roadside textures** applies Detail to cones, barriers and fences. Uncheck it and press **APPLY** to undo. Restore a separate Daikoku tester first.
- **TOOLS → Local experiments** lets you test one source at a time. Marker adds bright pink and cyan checks on purpose. Choose Detail to see the finish.
- **Tire smoke** starts with Native 2K. Try Upscale 4K separately and compare mist and frame times. Use **Apply tests** and **Restore tests** with FH6 closed. Keep `Experiments.zip` packed beside `VHO.exe`.

## Drive Lab

In HD, turn on **HUD → HD scenery** to unlock **TOOLS → Drive Lab**. All tests are off by default. Close FH6, pick a setting and select **Keep choices**. Press **APPLY** on the main screen. To undo a test, switch it off, keep your choices and apply again.

- **Distant trees → Detail only**. VHO builds the extra tree detail from the matching original FH6 archive. If your game files differ, leave tree detail off. Keep your original VHO folder for its backup.
- **Fades only** lets tree animation and shading fade farther out. **Detail + fades** combines both changes. Neither setting moves the tree models.
- **Grass → Longer fade** extends visibility. **Dense · higher cost** keeps the longer range and adds layers. Pick one.

Start with one scenery option on a familiar road. If you have little free video memory, skip distant tree detail and dense grass. I still need in-game comparisons of memory use and how abruptly scenery appears.

## Weather fix and No Traffic

Both installers put the following options under **QOL**. No Traffic and Weather fix start unchecked.

![Lite QOL showing the weather warning, traffic, sound options and the two separate downloads](images/1137/qol.png)

- **Weather fix** tries to keep Photo Mode weather in free roam. Some sessions reset it. While it is on, avoid **Default** and **Reset** for both time and weather. **FH6 can crash even with the warning visible.**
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

1. Open **QOL → Fast Startup by TigerHix**, press **Open its Nexus page** and download it.
2. Close FH6. Choose **Browse and install** and select the download from TigerHix. Check the file before confirming. VHO copies it immediately when you confirm, without waiting for **APPLY**.
3. Use **Remove** in the same row to uninstall VHO’s copy. If the file has changed, check the message before taking any further action.

If another mod already put a `version.dll` there, VHO leaves it alone.

## Overhauled signage

Enable **HD scenery** in HD to include the new signage.

The set covers signs, festival flags and screens, club icons, flower clusters, a tunnel sign and a workshop crate.

Extract the whole download and keep the `Custom` and `maps` folders next to `VHO.exe`. Streamed world textures are experimental, so FH6 may still show the original artwork.

<a name="gen5-hd-textures"></a>

## HD scenery and maps

In HD, choose **HD scenery** for the detailed world textures below. **Gen 5 Redraw (Gen 5)** sharpens roads and terrain on the minimap and the full map in the pause menu across all four seasons. The **GEN5 Map** checkbox works independently of scenery.

- **Cherry trees:** a 4K spring texture, three other seasonal canopies and three bark textures.
- **Foliage and trees:** 22 leaf and petal textures, plus 47 tree atlas and bark textures.
- **Ground:** 14 road and ground textures, four groundcover textures and a higher-detail festival grass.

Actual performance depends on the game’s streaming. To go back to the original scenery, clear **HD scenery** and press **APPLY**. You can leave **GEN5 Map** on.
