# HUD Maker

[← Back to VHO](README.md) · [Try it in your browser ↗](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize)

Open **HUD → Customize HUD**.

| Preset | What you get |
| --- | --- |
| **VHO+** | Terrain minimap, GPS, gauges, convoy and seasonal car card |
| **VHO (no terrain)** | The same HUD with the original minimap style |
| **VHO Lite** | A compact classic minimap with VHO driving features |
| **Vanilla** | The original driving HUD with VHO markers |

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

Gen2 terrain comes with the Light installer. GEN5 sharpens the minimap and pause map with 340 terrain tiles across four seasons. The overhead minimap rotates with your car. In free roam the shared vehicle profile now covers additional friend and convoy states across the HUD variants, with corresponding edge and compass handling. Arrow pop-in still needs a live driving check. VHO keeps the free-roam map closer at speed and make the map 15% less transparent.

**Checking a missing arrow?** Compare the same convoy partner on the minimap and the pause map. Stop, then drive slowly in free roam. Repeat at the Estate and after leaving it.

1. Close FH6. Remove any legacy standalone HD map with its original rollback tool.
2. Extract [Light or Full](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/latest). Keep the installer files together.
3. Select **VHO+** or a saved HUD with terrain, then press **APPLY**.
4. Light installs Gen2; Full installs the bundled GEN5 terrain. Choose **VHO (no terrain)** for the original minimap style.

![Light installer](images/600/hud-light.png)
![Full installer](images/600/hud-full.png)

### GEN5 terrain detail

Each season has 85 tiles. The compact GEN5 edition prioritizes busy areas and drift zones with 24 highest-detail tiles per season. Quieter tiles use selectively reduced detail. The bridges on the coastal route are easiest to see on the right.

![Coastal road map render showing the island bridges in VHO 5.2 on the left and GEN5 on the right](images/set/gen4-coast.jpg)

[Map priority and release overview](README.md)

## Car-card effects

The driving car card now uses cherry petals in spring and summer, leaves in autumn, and snow with dry leaves in winter. Streaks are clipped behind the front tire and the chain score is 20% smaller. Live gameplay validation remains open.

## Night effects

**Night FX** comes with every VHO HUD preset. It adds headlight glow and a red rear edge on supported car cards when the lights are on. The effect is confined to the card. The standard card uses a small cool-white glow and sparkle. Night FX adds warm cream/amber headlamp halos and a mapped red rear-edge glow. [Research notes](notes/car-card-and-menu-research.md).

The HUD's night color tables have 15% higher RGB values. How bright a scene looks depends on the game.

Wet Look tire shine, wheel blur removal and 50–200 backfire come with the VHO+, VHO (no terrain) and VHO Lite presets.

## Good to know

- The name on the driving card tilts with the car. The drift score sits closer to the skill feed.
- VHO hides the English “Festival Playlist Drift Zone Complete” pop-up.
- **Map colors:** you're violet, friends are teal, the rest of your convoy is mint, everyone else is off-white.
- **Convoy list:** 12 names. The join line and FORZALINK messages have their own room under it, right over the map.
- **Skill feed:** choose **Below car** to put it under the car card.
- **HUD opacity:** the slider in the HUD tab fades the whole driving HUD. Pop-ups and menus stay visible.
- **Undo a layout:** VHO saves the old one when you edit an installed HUD. **Restore HUD**, next to **Customize HUD**, brings it back.
