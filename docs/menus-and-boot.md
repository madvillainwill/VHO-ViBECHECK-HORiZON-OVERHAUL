# Game settings

[← Back to VHO](README.md)

![Current menu design, offline reconstruction using earlier game captures](images/548/menu-preview.png)

*Menu layout preview. In-game controller navigation and spacing are still being tested.*

**GAME → Pause list** opens the pause menu and the garage as lists on the left. **Stock menus** keeps the original layout. The VHO HUD still gives it a dark look.

Title controls sit at the top left. The game and VHO versions stay at the bottom left.

In Pause and its submenus, the shared button prompts sit beside your profile at the top left. Each thin outline fades from violet at the top to teal at the bottom. A 25% black overlay darkens the Pause backdrop.

Welcome uses flat rows with a thin gradient around the current choice. Arrows mark rows that open another list.

![The pause menu closed, with Cars open and with Creative Hub open](images/set/pause-tree.jpg)

- Only the main rows show at first. Enter or Right opens a row's list beside it, Left or Esc folds it.
- The map stays at the bottom left. The driving minimap uses the same overhead angle as the pause map and rotates with your car. [Friend and convoy arrows](hud-maker.md#hd-map) still need a check in free roam and at the Estate.
- Each garage submenu starts level with its category, including **Cars → My Cars** and **Buy & Sell → Autoshow**. Right targets the first available item. Left targets its parent category.
- The upgrade list fits up to six rows. A larger part preview sits on the right, with the stats below. The selected row gets a thin violet-to-teal outline. The list stays on the left when you switch to the performance graph. Look for **Engine Swaps and Bodykits** in English.
- In **Tune**, branches connect each category to its settings, including **Brake**. Driving physics stay unchanged.
- **Convoy** gives the driver and car columns more room. The roster keeps the car class. The floating class badge is hidden.
- The menu and driving car cards share the same size and tilt. The player strip keeps the CREDITS label.

We still need to check keyboard and controller prompts, Tune spacing and Convoy navigation in FH6.

![The garage with Cars open and with Buy & Sell open](images/set/garage-tree.jpg)

<sub>Drawings made from the menus' own files.</sub>

**Menu opacity** fades the panels down to 30%. Words and pop-ups stay solid.

Having trouble with a menu? Close FH6, choose **Stock menus** and press **APPLY**. If the supercharger screen crashes, please [report the car, input device and last action](mailto:will@vibecheckcarclub.net). The cause is still open.

## Drive Lab

![GAME tab with Gen4 scenery tests and Drive Lab](images/547/game.png)

VHO includes **GAME → Drive Lab**. All tests are off by default. Close FH6, pick a setting and select **Keep choices**. Press **APPLY** on the main screen. To undo a test, switch it off, keep your choices and apply again.

- **Distant trees → Detail only**. VHO builds the extra tree detail from the matching original FH6 archive. The patch is included in both downloads. If your game files differ, leave tree detail off. Keep your original VHO folder for its backup.
- **Fades only** lets tree animation and shading fade farther out. **Detail + fades** combines both changes. Neither setting moves the tree models.
- **Grass → Longer fade** extends visibility. **Dense · higher cost** keeps the longer range and adds layers. Pick one.

Start with one scenery option on a familiar road. If you have little free video memory, skip distant tree detail and dense grass. We still need in-game comparisons of memory use and how abruptly scenery appears.

## Weather fix and No Traffic

- **Weather fix** tries to keep Photo Mode weather in free roam. Some sessions reset it. **Switching back to Default can crash FH6.**
- **No Traffic** removes traffic and Drivatars in free roam. Street races may lose traffic too.

## Overhauled signage

Check **GAME → Overhauled signage** and press **APPLY** to install all 145 files. Clear the checkbox and apply again to remove them together. Full includes the Gen4 terrain map under **HUD**.

The set covers signs, festival flags and screens, club icons, spring blossoms, flower clusters, a tunnel sign and a workshop crate.

Leave `Custom/World.zip` zipped. Streamed world textures are experimental, so FH6 may still show the original artwork.

## Gen4 foliage and surfaces

The scenery pack is bundled in [Full](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/latest). The corresponding switches are unavailable in Light. Choose the scenery changes you want under **GAME**.

- **Gen4 foliage** adds a 4K spring cherry texture and 22 leaf and petal textures.
- **Gen4 surfaces** changes 14 road and ground textures, including concrete, mud and moss.

- **Gen4 cherry seasons** adds three other seasonal cherry canopies.
- **Gen4 cherry bark** adds three cherry trunk and bark textures.
- **Gen4 tree detail** adds 47 other tree atlas and bark textures.
- **Gen4 groundcover** adds four groundcover textures.
- **Gen4 festival grass** adds a higher-detail festival grass surface.

The five new switches start off. Turn on one or more under **GAME** and press **APPLY**. Start with cherry seasons, then compare the other options in the same location. The selective lower-resolution texture tier reduces the additional allocation compared with the earlier all-4K expansion. Actual performance depends on the game’s streaming. If Overhauled signage is on, Gen4 foliage takes priority for the shared blossom texture. Clearing foliage brings back the signage version. Visibility can vary as the game streams scenery. Clear individual choices and apply to restore them independently.
