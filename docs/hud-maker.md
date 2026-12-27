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

## HD map

The [optional Gen4 HD map](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4-beta/HD-Map.zip) adds 340 tiles across four seasons to the minimap and pause map. Standard terrain works with the main VHO download alone.

1. Close FH6. Remove any old standalone HD map with its original rollback tool.
2. Extract **VHO-5.4.zip** once. Keep `VHO.exe` and `Custom/World.zip` together.
3. Extract **HD-Map.zip** once into the folder containing `VHO.exe`. This adds only `Custom/HD Map.zip`. Leave both inner ZIP files closed.
4. Open `VHO.exe`. In **HUD**, pick **VHO (suggested)** or a saved layout with terrain. Select **HD map · All four seasons** so VHO detects the pack, then press **APPLY**.

To go back to standard terrain, clear the HD map checkbox and apply again. **VHO, no terrain** uses the original minimap style and disables the HD option.

### Gen4 terrain detail

Each season has 85 tiles. At the closest zoom, 57 tiles per season use 2048 × 2048 artwork. The bridges on the coastal route are easiest to see on the right.

![Coastal road map render showing the island bridges in VHO 5.2 on the left and Gen4 on the right](images/set/gen4-coast.jpg)

[See the four seasons and docks](README.md#gen4)

## Night effects

**Car card – Night FX test** is off by default. Turn it on to try headlight glow and a red rear edge on supported car cards when the lights are on. The effect is confined to the card.

The HUD's night color tables have 15% higher RGB values. How bright a scene looks depends on the game.

For Wet Look tire shine, wheel blur removal and 50–200 backfire, use [CUSTOM → Enhanced cars](custom.md#custom).

## Good to know

- **Map colors:** you're violet, friends are teal, the rest of your convoy is mint, everyone else is off-white.
- **Convoy list:** 12 names. The join line and FORZALINK messages have their own room under it, right over the map.
- **Skill feed:** choose **Below car** to put it under the car card.
- **HUD opacity:** the slider in the HUD tab fades the whole driving HUD. Pop-ups and menus stay visible.
- **Undo a layout:** VHO saves the old one when you edit an installed HUD. **Restore HUD**, next to **Customize HUD**, brings it back.
