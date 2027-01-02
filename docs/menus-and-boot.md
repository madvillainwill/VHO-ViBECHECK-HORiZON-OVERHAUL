# Menus and game settings

[← Back to VHO](README.md)

In Full 493, **Choose a car** supports Auto or three to five rows. **My vinyl groups** supports Auto or three to six rows. Each setting affects only its own screen. The upgrade strip stays horizontal.

Still to check in the game: the extra vinyl rows, upgrade and paint menus, button prompts, Tune spacing and Convoy.

Using another theme that redirects a menu folder? Switch back to the original folder in that theme manager before you apply or remove VHO.

Pick one under **HUD → Menu layout**. Your HUD preset doesn't change it.

| Choice | What you get |
| --- | --- |
| **Stock Menus + Dark Mode** | The original layout with VHO's dark look |
| **VHO Dark Tree Menus** | Pause and garage as lists on the left, with nested trees |
| **Vanilla Menus** | The original menus |

<img src="images/shots/06-vinyl-editor.jpg" width="100%" alt="Dark layer list beside the side view of a black and red livery in the vinyl editor">

The dark layer list in the livery editor.

Title controls sit at the top left. The game and VHO versions stay at the bottom left.

In Pause and its submenus, the shared button prompts sit beside your profile at the top left. Each prompt has a plain light grey outline. With VHO Dark Tree Menus, you also get **PAUSED** at the top center and a faint purple haze behind the car.

The start menu buttons are one size, each with a thin single-color outline. Arrows mark rows that open another list.

**VHO Dark Tree Menus**

- A main row shows its list beside it when you land on it. In the garage, that takes a quarter of a second, so holding the key doesn't race through the rows. Enter or Right goes in, Left or Esc comes back. The column you aren't in fades.
- The map stays at the bottom left. The driving minimap uses the same overhead angle as the pause map and rotates with your car. [More on the map](hud-maker.md#hd-map).
- Each garage submenu starts level with its category, including **Cars → My Cars** and **Buy & Sell → Autoshow**. Right targets the first available item. Left targets its parent category.
- With **VHO Dark Tree Menus**, upgrade and paint menus show details on the left and a row of big tiles along the bottom, with the car in clear view. The basket and the saved tune and design lists keep their old look for now.
- In **Tune**, branches connect each category to its settings, including **Brake**. Driving physics stay unchanged.
- With **VHO Dark Tree Menus**, the world map is already picked when you pause, so one press opens it. Down from **Exit Game** gets you there too.
- The tab for new and used cars is now just **Buy Cars**.
- **Convoy** gives the driver and car columns more room. The roster keeps the car class. The floating class badge is hidden.
- The menu and driving car cards share the same size and tilt. The player strip keeps the CREDITS label.

**Menu opacity** in the HUD tab fades the panels down to 30%. Words and pop-ups stay solid.

Having trouble with a menu? Close FH6, choose **Vanilla Menus** and press **APPLY**. If the supercharger screen crashes, [send me a bug report](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/issues/new?template=bug-report.yml) with the car, the controller or keyboard you used and the last thing you pressed. I haven’t found the cause yet.

## Roadside textures and tire smoke

Leave both off for the original look. I still need to drive with these in HD.

- **HUD → Roadside textures** applies Detail to cones, barriers and fences. Uncheck it and press **APPLY** to undo. Restore a separate Daikoku tester first.
- **TOOLS → Local experiments** changes one thing at a time. Marker is bright pink and cyan on purpose. Detail is the real finish.
- **Tire smoke** starts with Native 2K. Upscale 4K is a separate option. Use **Apply tests** and **Restore tests** with FH6 closed. Keep `Experiments.zip` packed beside `VHO.exe`.

## Drive Lab

In Full, turn on **HUD → HD scenery** to unlock **TOOLS → Drive Lab**. All tests are off by default. Close FH6, pick a setting and select **Keep choices**. Press **APPLY** on the main screen. To undo a test, switch it off, keep your choices and apply again.

- **Distant trees → Detail only**. VHO builds the extra tree detail from the matching original FH6 archive. If your game files differ, leave tree detail off. Keep your original VHO folder for its backup.
- **Fades only** lets tree animation and shading fade farther out. **Detail + fades** combines both changes. Neither setting moves the tree models.
- **Grass → Longer fade** extends visibility. **Dense · higher cost** keeps the longer range and adds layers. Pick one.

Turn on one at a time and drive a road you know. If you’re short on video memory, skip distant tree detail and dense grass. I haven’t measured memory use in the game yet.

## Weather fix and No Traffic

These are under **QOL** in Full and Lite. Both start unchecked.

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

Enable **HD scenery** in Full to include the new signage.

The set covers signs, festival flags and screens, club icons, flower clusters, a tunnel sign and a workshop crate.

Extract the whole download and keep the `Custom`, `Scenery`, `audio` and `maps` folders next to `VHO.exe`. Streamed world textures are experimental, so FH6 may still show the original artwork.

<a name="gen5-hd-textures"></a>

## HD scenery and maps

In Full, choose **HD scenery** for the detailed world textures below. **GEN6** sharpens roads and terrain on the minimap and the full map in the pause menu across all four seasons. The **GEN6 Map** checkbox works independently of scenery.

- **Cherry trees:** a 4K spring texture, three other seasonal canopies and three bark textures.
- **Foliage and trees:** 22 leaf and petal textures, plus 47 tree atlas and bark textures.
- **Ground:** 14 road and ground textures, four groundcover textures and a higher-detail festival grass.

How it runs depends on how FH6 streams textures. To go back to the original scenery, clear **HD scenery** and press **APPLY**. You can leave **GEN6 Map** on.
