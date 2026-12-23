# Setting up your driving HUD

[Explore the numbered HUD preview](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/) · [Back to VHO](../README.md)

Current reference for the VHO beta, Build 38. The browser tour illustrates the earlier Build 17 layout.

## Car filters

**VIBECHECK HUD** gives the car filter dark section headings with light text. If you use just the garage menus, the filter keeps its usual colors.

## Compass

You’re violet on the map. Friends are teal, other convoy members are mint and everyone else is off-white. The compass bars use the same colors. The proximity radar groups friendly drivers together in teal. They dim to 44% opacity outside name-tag range. FH6 reports whether a driver is in range, so the change happens in one step.

## Moving the HUD

Open **HUD → HUD Maker**. Pick a label from the list or grab it on the preview. Drag to move it, use the arrow keys for a smaller adjustment, or scroll over the item to resize it. **Visible** hides or shows the selected item. **Reset item** clears just that adjustment. **Reset this side** restores the selected layout.

Choose **Save layout** and return to the installer. Close FH6 before pressing **APPLY**. Check the result in the car, since the editor only approximates the in-game position.

The [browser demo](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize) uses six sample labels. It can’t write to your game or save a VML preset.

## Car and score

The car in the top right uses your own livery. In **Customize HUD**, choose **Below car** for the skill name, points, multiplier and total under the car.

Make and model have a dedicated text area on the driving car card. Longer names scale within that area, with a scrolling fallback for unusually long model names. The live feed and banked score share the space beneath the thumbnail. Check the fit of long names and six-digit scores in your own layout.

Drift Attack, Drift Zone and Drift Run use the same compact readout. With **Below car** selected, the drift points follow the skill feed. Your best appears below the score when FH6 provides one. Use **Drift score** to adjust the offset or hide the readout.

## Gauges and convoy

I made both dials 15% larger and kept the gap between them. The minimap is easier to see and still fades out on the right. Convoy rows are the same width, with a separate column for splits when the game sends them.

## Keep a drift and a race layout

Open **Customize HUD**. Use **Save as…** to name a preset and **Load** to bring it back. Choose **Save layout**, then **Apply** with FH6 closed.

Layer order and text options are available in the editor.

When you edit an installed HUD, the loader saves a snapshot. Use **Restore HUD** to pick one from `HUD Backups`. Check the preview before applying.

## Minimap

The HUD offers enhanced terrain, clear, miniature and hidden map modes. The miniature map fits beneath the compass. On 16:9 screens the compass strip is shorter so the distance and pin fit between it and the car card; wider screens keep the full strip. The convoy list has room for 12 names and grows upward from the map, with one free row under it for join and leave notes. The VIBELINKGPS and FORZALINK rows sit with the map. Online status, timer and disconnect placements are under gameplay review.

In the HUD tab, choose the standard **Cell-shade redraw, desaturated** style for revised Industrial road outlines and terrain opacity. **Industrial HD (4K area detail)** adds a 4096 BC1 top level to five surveyed tiles across four seasons. Its previous 2048 and 1024 levels remain intact. The new top levels add up to 40 MiB if all five tiles in a season are resident. Use either Industrial style with the regular or miniature map, or switch back to the standard style to restore its earlier texture size. Mixed keeps the high-contrast map. Actual in-game HD loading, LOD transitions and performance still need testing.

Load **VHO HUD** for the illustrated docks and airfield. The preview shows the Daikoku interchange and tanks. I drew the terrain under the route so you can still follow the GPS through the docks.

I’m testing larger arrows for other drivers when the map pulls back. Your violet arrow stays the same size.
