# HUD Maker

[← Back to VHO](README.md) · [Try it in your browser ↗](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize)

Start with **VHO+**. Choose **HUD → HUD Maker → Quick start** for offline help or press **F1** in the editor. Save a layout before you start moving things.

Still to check in the game: arrows around the Estate, rear warning timing, the car card effects and night brightness.

**Minimalist** is in Full and Lite. Set the FH6 proximity radar to bottom right. You get one see-through map below the compass and the rear warning.

Under the preset list, use **Customize HUD** to edit your layout. **Restore HUD** appears when VHO has a backup. Choose a saved `HUD-*.zip`, review the layout and press **APPLY** to restore it. Under **In-game photos**, select **190E** or **Supra · HUD** to enlarge an earlier game capture.

| Preset | What you get |
| --- | --- |
| **VHO+** | Terrain minimap, GPS, gauges, convoy and seasonal car card |
| **VHO+ Mono** | VHO+ in black, white and grey. The map keeps its colors |
| **VHO (no terrain)** | The same HUD with the original minimap style |
| **VHO Compact** | A compact classic minimap with VHO driving features |
| **Minimalist** | Compass, see-through map and rear warning |
| **Vanilla** | The original driving HUD with VHO markers |

![HUD Maker showing the selected minimap, layer controls and Save layout](images/1137/maker.png)

| Do this | To |
| --- | --- |
| Drag a piece, or use the arrow keys | Move it |
| Scroll over it | Resize it |
| Uncheck **Visible** | Hide it |
| **Reset item** | Put one piece back |
| **Reset this side** | Put everything back |
| **Save as...** | Keep the layout as a preset. Up to 10, and they show up in the HUD tab. |

Then **Save layout** and **APPLY** with the game closed. The preview is close, not exact.

## Driving HUD

<img src="images/shots/soarer-drift-hud.jpg" width="100%" alt="Soarer in a drift with a close-up of the radar, tachometer, gear and speed">

The tachometer sits below the circular radar. If you resize one in HUD Maker, check the gap between them.

- The GPS and Live Stats panels share the same edge fade. Menu and driving car cards match in size and tilt.
- Enable the frame counter in FH6 to show it inside the minimap at the lower left. It is small and see-through. The number stays white through 30 FPS, then gradually turns violet. It stays violet from 120 FPS up. In some languages it may be violet the whole time.
- The white rear warning sits closer to your car. It can appear earlier for friends and rivals when FH6 supplies a position. The game’s detection range stays the same.

## HD map

**GEN6** sharpens roads and terrain on the minimap and the full map in the pause menu across all four seasons. Full includes it. Lite starts with GEN2.

<a name="gen5-in-light"></a>

In Full, choose **VHO+** or **VHO+ Mono**, then check **GEN6 Map**. To return to GEN2, clear it. Changing to a different type of HUD also clears it. Press **APPLY** with FH6 closed.

If an older map tool redirects a folder, use that tool to restore the original location first. Keep its backups.

<a name="check-the-map-in-fh6"></a>

### How the map moves

The overhead minimap turns with your car. It zooms out as you speed up in free roam and stays closer in races. If an arrow goes missing, look for the same driver at the edge of the minimap, on the compass and on the pause map. The Estate is the usual trouble spot.

<a name="gen5-terrain-detail"></a>

### GEN6 terrain detail

There are 340 map tiles, 85 per season. GEN6 reserves the 24 highest-detail tiles for busy areas and drift zones. The other 61 use a lower resolution to keep the download smaller.

[Explore HD scenery](menus-and-boot.md#gen5-hd-textures)

## Pause screen

Choose **VHO Dark Tree Menus** for a larger **PAUSED** label at the top. A faint violet trail behind the parked car replaces the moving lines. It’s separate from driving smoke.

## Car-card effects

Full includes additional cosmetic effects. Tire smoke comes off the rear tires on the car card and builds with speed. When the car speeds up further, sparks and a trail follow it. The card shows cherry petals in spring and summer, leaves in autumn, and snow with dry leaves in winter. Speed streaks start behind the front tire.

## Night effects

With a VHO HUD in HD, **Night FX** adds lighting to the driving card. On supported cars you get a headlight glow and a red rear edge when the lights are on. It only changes the card, not the world around you. The headlight glow is a warm cream color. [Research notes](notes/car-card-and-menu-research.md).

HUD colors are also 15% brighter at night.

## Good to know

- The name on the driving card tilts with the car. The drift score sits closer to the skill feed.
- VHO hides the English “Festival Playlist Drift Zone Complete” pop-up.
- **Your arrow** points where the car is facing, even when you look around.
- **The right side of the minimap** fades out while you drive, like it does on the pause screen.
- **Map colors:** you're violet, friends are teal, the rest of your convoy is mint, everyone else is light grey. You, friends and convoy share one size. In free roam, strangers are 25% smaller and half see-through.
- **See-ahead map:** a second, small see-through map at the top left. It's zoomed out to show the road further ahead. It’s in the HUD tab up to Full 488. 489 hides it for now and keeps your saved choice.
- **Convoy list:** 12 names. FORZALINK messages now come down from the top left, which leaves room for a taller minimap.
- **Skill feed:** it sits under the car card and moves with it. Use **Reset this side** to put the layout back.
- **HUD opacity:** the slider in the HUD tab fades the whole driving HUD, down to 5%. 100% is the game's own setting, and the VHO+ HUDs are designed around it. Pop-ups and menus stay visible.
