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

Gen2 terrain comes with both installers. Gen4 adds 340 HD terrain tiles across all four seasons to the minimap and pause map.

1. Close FH6. Remove any old standalone HD map with its original rollback tool.
2. Extract [Light](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Light.zip) (85 MB) or [Full](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Full.zip) (557 MB) once. Keep `VHO.exe` with the `Custom` folder. Leave the ZIP files inside it zipped.
3. Open `VHO.exe`. In **HUD**, pick **VHO (suggested)** or a saved layout with terrain.
4. For **Full**, check **HD map · All four seasons**. VHO finds the bundled Gen4 archive automatically.
   For **Light**, download [HD-Map.zip](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/HD-Map.zip) (471 MB) and choose it with **Browse…**. Leave it zipped.
5. Confirm **HD map** is on, then press **APPLY**.

![The HD map control and Browse button on the VHO 5.4.1 Beta HUD tab](images/set/hud-setup.png)

Already have `Custom/HD Map.zip` from 5.4? Leave it in place and turn on **HD map**. You can reuse that ZIP. If you previously selected a different file, VHO remembers it. Use **Browse…** to change it or to point to `Custom/HD Map.zip` inside Full.

**Using a RAR?** If Windows `tar` supports RAR on your PC, **Browse…** also accepts a single, unencrypted `.rar` with the verified map ZIP or all 340 verified tiles. For a password-protected or split archive, use the official ZIP instead.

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
