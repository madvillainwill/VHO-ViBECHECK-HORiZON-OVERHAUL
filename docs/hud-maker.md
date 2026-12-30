# HUD Maker

[← Back to VHO](README.md) · [Try it in your browser ↗](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize)

Choose a layout under **HUD → VHO presets**. Both editions of Build 1134 include the five presets below. **VHO Compact** is the new name for **VHO Lite**.

Experimental Full Suite 1136 adds **Minimalist**. Set the FH6 proximity radar to bottom right. Look for one translucent map under the compass and check the white rear warning at maximum third-person field of view.

Under the preset list, use **Customize HUD** to edit your layout. **Restore HUD** appears when VHO has a backup. Choose a saved `HUD-*.zip`, review the layout and press **APPLY** to restore it. Under **In-game photos**, select **190E** or **Supra · HUD** to enlarge an earlier game capture.

| Preset | What you get |
| --- | --- |
| **VHO+** | Terrain minimap, GPS, gauges, convoy and seasonal car card |
| **VHO+ Mono** | VHO+ in black, white and grey. The map keeps its colors |
| **VHO (no terrain)** | The same HUD with the original minimap style |
| **VHO Compact** | A compact classic minimap with VHO driving features |
| **Vanilla** | The original driving HUD with VHO markers |

![Build 1134 HUD Maker showing the selected minimap, layer controls and Save layout](images/1134/maker.png)

| Do this | To |
| --- | --- |
| Drag a piece, or use the arrow keys | Move it |
| Scroll over it | Resize it |
| Uncheck **Visible** | Hide it |
| **Reset item** | Put one piece back |
| **Reset this side** | Put everything back |
| **Save as...** | Keep the layout as a preset. Up to 10, and they show up in the HUD tab. |

Then **Save layout** and **APPLY** with the game closed. The layout preview is approximate. Check the result in your car.

## Driving HUD

<img src="images/shots/09-gauges.jpg" width="100%" alt="The round rev counter below the radar on a street run past the fuel station">

The tachometer sits below the circular radar. In HUD Maker, check the gap between them after changing the size of either one.

- The GPS and Live Stats panels share the same edge fade. Menu and driving car cards match in size and tilt.
- Enable the frame counter in FH6 to show it inside the minimap at the lower left. It is small and see-through. The number stays white through 30 FPS, then gradually turns violet. It stays violet from 120 FPS up. Some localized readings may use violet throughout.
- The white rear warning sits closer to your car. It can appear earlier for friends and rivals when FH6 supplies a position. The game’s detection range stays the same.

Check counter placement, colors and warning timing in FH6 with your usual HUD scale.

## HD map

**GEN2** is the default map in Light. **Gen 5 Redraw (Gen 5)** sharpens roads and terrain on the minimap and the full map in the pause menu across all four seasons. Full Suite includes Gen 5 and starts with it on. You can turn it off independently of HD scenery and vehicle customization.

<a name="gen5-in-light"></a>

### Gen 5 in Light

If a separate map tool redirects a seasonal map folder or the profile folder, switch it back in that tool before applying or removing VHO. Keep its files intact.

1. Close FH6 and VHO. If you installed a legacy standalone HD map, use its original rollback tool first.
2. Extract [Light](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta.1134/VHO-1.0-Beta-Build-1134-Light.7z) to a new folder. Open the folder containing `VHO.exe`.
3. Extract the [Gen 5 map files](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v1.0-beta.1134/VHO-1.0-Beta-Build-1134-GEN5-Map.7z) **into that folder**. Merge the `maps` directory. Keep the files out of the game’s Content folder.

```text
VHO 1.0 Beta Build 1134 Light/
├── VHO.exe
└── maps/
    └── GEN5/
        └── mediapc/
            └── UI/
                └── Textures/
                    └── Data_Bound/
                        ├── Map_Brio_Spring/
                        ├── Map_Brio_Summer/
                        ├── Map_Brio_Autumn/
                        └── Map_Brio_Winter/
```

Reopen VHO and select a terrain preset such as **VHO+** or **VHO+ Mono**. Under **HUD**, check **GEN5 Map**, then press **APPLY**. The same terrain requirement applies in Full Suite. Choosing a non-terrain layout clears the Gen 5 selection.

If the checkbox stays grey, check the preset and look for an extra folder such as `maps/maps/GEN5`. The image below shows Light after detecting the files. GEN2 stays selected until you check the box.

![GEN5 Map available in VHO Light with VHO+ selected and the optional map files present](images/1134/hud-addon.png)

To return to GEN2, keep a terrain preset, clear **GEN5 Map** and apply again.

To keep the original minimap style instead of a terrain preset, choose **VHO (no terrain)**.

### Check the map in FH6

The overhead minimap turns with your car. It zooms out as you speed up in free roam and stays closer in races. To check a missing arrow, compare the same convoy partner on the minimap, at its edge, on the compass and on the pause map. Stop and drive slowly. Repeat at the Estate and after leaving it. Arrow visibility still needs in-game confirmation.

<a name="gen5-terrain-detail"></a>

### Gen 5 terrain detail

There are 340 map tiles, 85 per season. Gen 5 reserves the 24 highest-detail tiles for busy areas and drift zones. The other 61 use a lower resolution to keep the download smaller.

[Explore Full Suite scenery](menus-and-boot.md#gen5-hd-textures)

## Car-card effects

Full Suite includes additional cosmetic effects. Tire smoke comes off the rear tires on the car card and builds with speed. When the car speeds up further, sparks and a trail follow it. The card shows cherry petals in spring and summer, leaves in autumn, and snow with dry leaves in winter. Speed streaks start behind the front tire. These effects still need an in-game check in Build 1134.

## Night effects

With a VHO HUD in Full Suite, **Night FX** adds lighting to the driving card. Look for headlight glow and a red rear edge on supported car cards when the lights are on. It only changes the card, not the world around you. The headlight glow is a warm cream color. [Research notes](notes/car-card-and-menu-research.md).

HUD colors are also 15% brighter at night. Actual brightness still needs a check in FH6.

## Good to know

- The name on the driving card tilts with the car. The drift score sits closer to the skill feed.
- VHO hides the English “Festival Playlist Drift Zone Complete” pop-up.
- **Your arrow** points where the car is facing, even when you look around.
- **The right side of the minimap** fades out while you drive, like it does on the pause screen.
- **Map colors:** you're violet, friends are teal, the rest of your convoy is mint, everyone else is light grey. You, friends and convoy share one size. In free roam, strangers are 25% smaller and half see-through.
- **See-ahead map:** a second, small see-through map at the top left. It's zoomed out to show the road further ahead. Turn it on in the HUD tab. It starts off.
- **Convoy list:** 12 names. FORZALINK messages now come down from the top left, which leaves room for a taller minimap.
- **Skill feed:** it sits under the car card and moves with it. Use **Reset this side** to put the layout back.
- **HUD opacity:** the slider in the HUD tab fades the whole driving HUD, down to 5%. 100% is the game's own setting, and the VHO+ HUDs are designed around it. Pop-ups and menus stay visible.
