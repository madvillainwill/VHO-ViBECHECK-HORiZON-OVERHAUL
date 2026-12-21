# Setting up your driving HUD

[Explore the numbered HUD preview](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/) · [Back to VML Lite](../README.md)

## Car filters

**VIBECHECK HUD** gives the car filter dark section headings with light text. It works with every minimap option. If you use just the garage menus, the filter keeps its usual colors.

## Compass

You’re violet on the map. Friends are teal, other convoy members are amber and everyone else is off-white. The compass bars use the same colors. The proximity radar groups friendly drivers together in teal. They dim to 44% opacity outside name-tag range. FH6 reports whether a driver is in range, so the change happens in one step.

## Moving the HUD

Open **HUD → Customize HUD**. Pick a label from the list or grab it on the preview. Drag to move it, use the arrow keys for a smaller adjustment, or scroll over the item to resize it. **Visible** hides or shows the selected item. **Reset item** clears just that adjustment. **Reset this side** restores the selected layout.

Choose **Save layout** and return to the installer. Close FH6 before pressing **APPLY**. Check the result in the car, since the editor only approximates the in-game position.

The [browser demo](https://madvillainwill.github.io/ViBECHECK-MOD-LOADER-VML/#customize) uses six sample labels. It can’t write to your game or save a VML preset.

## Car and score

The car in the top right uses your own livery. In **Customize HUD**, choose **Behind car** for the skill name, points, multiplier and total under the car, or **Left feed** for the other side.

The car card uses the same thumbnail and lettering on the road and in the custom pause menus. Long names scroll behind the windshield. The name sits closer to the hood and a short trail follows the rear tire while you drive. The live score is silver. When you bank the chain, the total moves up over the fender and flashes purple and teal.

Drift Attack, Drift Zone and Drift Run use the same compact readout. With **Behind car** selected, the drift points follow the skill feed. Your best appears below the score when FH6 provides one. Use **Drift score** to adjust the offset or hide the readout.

## Gauges and convoy

I made both dials 15% larger and kept the gap between them. The minimap is easier to see and still fades out on the right. Convoy rows are the same width, with a separate column for splits when the game sends them.

## Keep a drift and a race layout

Open **Customize HUD**. Use **Save as…** to name a preset and **Load** to bring it back. Choose **Save layout**, then **Apply** with FH6 closed.

For layer order and text options, enable **HUD Lab** under **Experimental**.

When you edit an installed HUD, the loader saves a snapshot. Use **Restore HUD** to pick one from `HUD Backups`. Check the preview before applying.

## Minimap

Quick chat stacks up from the top edge of the map. The convoy list sits on the left with room for 12 names. Join, matchmaking and disconnect notices sit below that space. The online session reminder sits above the minimap. The small build number beside GPS appears after the connection animation.

Choose **Enhanced minimap** for the illustrated docks and airfield. The preview shows the Daikoku interchange and tanks. I drew the terrain under the route so you can still follow the GPS through the docks.

I’m testing larger arrows for other drivers when the map pulls back. Your violet arrow stays the same size.

**Miniature** puts a smaller map under the compass. **No minimap** hides the map and keeps the compass.
