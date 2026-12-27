# HUD Maker

[← Back to VHO](README.md) · [Try it in your browser ↗](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize)

Open **HUD → Customize HUD**.

![HUD Maker with the minimap selected](images/app/maker.png)

| Do this | To |
| --- | --- |
| Drag a piece, or use the arrow keys | Move it |
| Scroll over it | Resize it |
| Uncheck **Visible** | Hide it |
| **Reset item** | Put one piece back |
| **Reset this side** | Put everything back |
| **Save as...** | Keep the layout as a preset. Up to 10, and they show up in the HUD tab. |

Then **Save layout** and **APPLY** with the game closed. The preview is close, not exact, so have a look in the car.

## Driving HUD

- The GPS and Live Stats panels share the same edge fade. Menu and driving car cards match in size and tilt.
- Enable the frame counter in FH6 to show it inside the minimap at the lower left. The number stays white through 30 FPS, then gradually turns violet. It stays violet from 120 FPS up. Some localized readings may use violet throughout.
- The white rear warning sits closer to your car. It can appear earlier for friends and rivals when FH6 supplies a position. The game’s detection range stays the same.

Check counter placement, colors and warning timing in FH6 with your usual HUD scale.

## HD map

Gen2 terrain comes with both editions. Gen4 sharpens the minimap and pause map with 340 terrain tiles across four seasons. The overhead minimap rotates with your car. In free roam the shared vehicle profile now covers additional friend and convoy states across the HUD variants, with corresponding edge and compass handling. Arrow pop-in still needs a live driving check. Both editions keep the free-roam map closer at speed and make the map 15% less transparent.

**Checking a missing arrow?** Compare the same convoy partner on the minimap and the pause map. Stop, then drive slowly in free roam. Repeat at the Estate and after leaving it.

1. Close FH6. Remove the old standalone HD map with its original rollback tool if you used that tool to install it.
2. Extract [Full](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.6-beta/VHO-5.4.6-Full.zip) or [Light](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.6-beta/VHO-5.4.6-Light.zip) once. Open `VHO 5.4.6 Full` or `VHO 5.4.6 Light`. Keep `VHO.exe`, `Custom`, `maps` and `audio` together.
3. Open **HUD** and select **VHO (suggested)** or your saved HUD with terrain.
4. **Full** finds `maps/Gen4.zip` automatically. A fresh install starts with Gen4 selected. If you already use Gen2, check **HD Maps (Gen4)** to switch.
5. **Light** starts with Gen2. For Gen4, use **Browse…** to select [HD-Map.zip](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.6-beta/HD-Map.zip), or put it in `maps` and press **Rescan**. Leave the ZIP intact and check **HD Maps (Gen4)**.
6. Press **APPLY**. **Full · Included** means the pack is present. **Selected · Apply to install** means the change is pending. **Installed · 340/340** means VHO verified all the installed tiles.

![Full with its bundled Gen4 map selected](images/546/hud-full.png)
![Light with the optional pack browser](images/546/hud-light.png)

**Browse…** appears when VHO needs a usable pack. The earlier `Custom/HD Map.zip` and the previous HD-Map.zip still work for terrain. A single unencrypted RAR with a recognized map ZIP or all 340 verified tiles also works when Windows `tar` can read it. Keep your selected archive available.

The current pack also supplies [Gen4 foliage and surfaces](menus-and-boot.md#gen4-foliage-and-surfaces). Five new independently selectable scenery trials are available too; use the latest HD-Map.zip to try them on Light. Clear **HD Maps (Gen4)** and apply for Gen2, or choose **VHO, no terrain** for the original minimap style.

### Gen4 terrain detail

Each season has 85 tiles. At the closest zoom, 57 tiles per season use 2048 × 2048 artwork. The bridges on the coastal route are easiest to see on the right.

![Coastal road map render showing the island bridges in VHO 5.2 on the left and Gen4 on the right](images/set/gen4-coast.jpg)

[See the four seasons and docks](README.md#gen4)

## Night effects

**Car card – Night FX test** is off by default. Turn it on to try headlight glow and a red rear edge on supported car cards when the lights are on. The effect is confined to the card.

The HUD's night color tables have 15% higher RGB values. How bright a scene looks depends on the game.

For Wet Look tire shine, wheel blur removal and 50–200 backfire, use [CUSTOM → Enhanced cars](custom.md#custom).

## Good to know

- The name on the driving card tilts with the car. The drift score sits closer to the skill feed.
- VHO hides the English “Festival Playlist Drift Zone Complete” pop-up.
- **Map colors:** you're violet, friends are teal, the rest of your convoy is mint, everyone else is off-white.
- **Convoy list:** 12 names. The join line and FORZALINK messages have their own room under it, right over the map.
- **Skill feed:** choose **Below car** to put it under the car card.
- **HUD opacity:** the slider in the HUD tab fades the whole driving HUD. Pop-ups and menus stay visible.
- **Undo a layout:** VHO saves the old one when you edit an installed HUD. **Restore HUD**, next to **Customize HUD**, brings it back.
