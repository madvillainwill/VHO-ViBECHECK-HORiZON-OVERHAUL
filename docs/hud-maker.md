# HUD Maker

[← Back to VHO](README.md) · [Try it in your browser ↗](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize)

Open **HUD → Customize HUD**. **VHO Lite** is a HUD preset in both editions. **Light** is the smaller installer.

| Preset | What you get |
| --- | --- |
| **VHO+** | Terrain minimap, GPS, gauges, convoy and seasonal car card |
| **VHO+ Mono** | VHO+ in black, white and grey. The map keeps its colors |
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
- Enable the frame counter in FH6 to show it inside the minimap at the lower left. It is small and see-through. The number stays white through 30 FPS, then gradually turns violet. It stays violet from 120 FPS up. Some localized readings may use violet throughout.
- The white rear warning sits closer to your car. It can appear earlier for friends and rivals when FH6 supplies a position. The game’s detection range stays the same.

Check counter placement, colors and warning timing in FH6 with your usual HUD scale.

## HD map

Gen2 terrain comes with the Light installer. GEN5 sharpens the minimap and pause map with 340 terrain tiles across four seasons. The overhead minimap rotates with your car. In free roam, friends and convoy members should show on the minimap, at its edge and on the compass. I still need to check in the game that their arrows don’t pop in and out. In free roam the map zooms out as you speed up. In races it keeps the closer zoom.

**Checking a missing arrow?** Compare the same convoy partner on the minimap and the pause map. Stop, then drive slowly in free roam. Repeat at the Estate and after leaving it.

1. Close FH6. Remove any legacy standalone HD map with its original rollback tool.
2. Extract [Light or Full](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v6.0-beta). Keep the installer files together.
3. Select **VHO+** or a saved HUD with terrain, then press **APPLY**.
4. Light installs Gen2. Full installs the bundled GEN5 terrain. Choose **VHO (no terrain)** for the original minimap style.

![Light installer](images/600/hud-light.png)
![Full installer](images/600/hud-full.png)

### GEN5 terrain detail

Each season has 85 tiles. The compact GEN5 edition prioritizes busy areas and drift zones with 24 highest-detail tiles per season. Quieter tiles use selectively reduced detail. The bridges on the coastal route are easiest to see on the right.

![Coastal road map render showing the island bridges in VHO 5.2 on the left and GEN5 on the right](images/set/gen4-coast.jpg)

[See every GEN5 texture group](menus-and-boot.md#gen5-hd-textures)

## Car-card effects

Tire smoke comes off the rear tires on the car card and builds with speed. When the car speeds up further, sparks and a trail follow it. The card shows cherry petals in spring and summer, leaves in autumn, and snow with dry leaves in winter. Speed streaks start behind the front tire. I haven’t checked 6.0 in the game yet, so expect bugs.

## Night effects

**Night FX** comes with every VHO HUD preset. It adds headlight glow and a red rear edge on supported car cards when the lights are on. It only changes the card, not the world around you. The headlight glow is a warm cream color. [Research notes](notes/car-card-and-menu-research.md).

HUD colors are also 15% brighter at night. How bright a scene looks depends on the game.

Wet Look tires, no wheel blur and the retimed backfires come with the VHO+, VHO+ Mono, VHO (no terrain) and VHO Lite presets.

## Good to know

- The name on the driving card tilts with the car. The drift score sits closer to the skill feed.
- VHO hides the English “Festival Playlist Drift Zone Complete” pop-up.
- **Your arrow** points where the car is facing, even when you look around. Friends and convoy arrows are the same size, and other drivers are a little smaller.
- **The right side of the minimap** fades out while you drive, like it does on the pause screen.
- **Map colors:** you're violet, friends are teal, the rest of your convoy is mint, everyone else is light grey. You, friends and convoy share one size. In free roam, strangers are 25% smaller and half see-through.
- **See-ahead map:** a second, small see-through map at the top left. It's zoomed out to show the road further ahead. Turn it on in the HUD tab; it starts off.
- **Convoy list:** 12 names. FORZALINK messages now come down from the top left, which leaves room for a taller minimap.
- **Skill feed:** it sits under the car card and moves with it. **VHO layout** puts every piece back.
- **HUD opacity:** the slider in the HUD tab fades the whole driving HUD, down to 5%. 100% is the game's own setting, and the VHO+ HUDs are designed around it. Pop-ups and menus stay visible.
- **Undo a layout:** VHO saves the old one when you edit an installed HUD. **Restore HUD**, next to **Customize HUD**, brings it back.
