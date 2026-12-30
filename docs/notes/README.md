# VHO visual research

**[The FH6 Modding Handbook](../VHO-Handbook.pdf)** · 14 pages · PDF

Start with the developer comments on page 2. Compare four fonts on page 6, follow a petal to its particle effect on page 8, or see the original and modified textures side by side on page 11.

**[Methods to Retire](../VHO-Methods-to-Retire.pdf)** · 8 pages · PDF

Why did the chevrons vanish at the Estate? Why did changing the sky have no effect? These are the dead ends I wish I’d known about, with the tests I’d use instead.

[Earlier visual effects studies](visual-fx-and-dev-notes.pdf) · Illustrations from the 5.4.8 research archive.

[Car card and menu research](car-card-and-menu-research.md) · [5.4.8 and earlier](release-history-through-5.4.8.md) · [Current changes](../CHANGELOG.md)

## Detailed reference

My reference notes for modding the game's UI and visuals without guessing. Each one was built by reading the stock
files in full (not samples) and then re-checked; each ends with a "Verification" section that says what it was
checked against. Paths are relative to the game's `Content` folder (`media/...`) or to the root of the UI archive
`media/UI.zip` (`Controls/...`, `Scenes/...`, `MapProfiles/...`). "(guess)" marks anything not proven by a stock file
or an in-game test.

| Note | What it is |
|---|---|
| [packaging.md](packaging.md) | How the game stores its 16,000+ files and how to write one it accepts: the 4096-byte zip alignment rule, encrypted archives, text conventions of stock XAML, and a checklist for writing your own. |
| [layout.md](layout.md) | The placement maths: one scale factor for everything, the 1920 x 1080 page box versus the stretched HUD, and a recipe for turning a screenshot into margins. |
| [grid.md](grid.md) | A 12-unit grid counted from the screen corners, so HUD layouts can be described and checked the same way on any screen. |
| [hud-controls.md](hud-controls.md) | All 46 HUD controls and every piece of data each one binds, plus the data the game sends that no stock control shows. |
| [hud-scenes.md](hud-scenes.md) | The scenes that host the HUD and overlays: what sits where on screen, which file draws it, and the HUD priority table. |
| [map-roads.md](map-roads.md) | Map rendering part 1: profiles, road classes and sizes, the tile pyramid, fog of war, routes and the minimap camera. |
| [map-icons.md](map-icons.md) | Map rendering part 2: players, vehicles and icons, the filter grammar and tag vocabulary, and why map icons pop in and out. |
| [xaml-toolkit.md](xaml-toolkit.md) | What the game's XAML dialect actually supports: materials, masks, text, effects, storyboards, converters, limits found in game, and a cookbook. |
| [global-knobs.md](global-knobs.md) | All 11,614 shared resources and how far each one reaches, so one value can restyle many screens. |
| [cut-content-ui.md](cut-content-ui.md) | Cut, hidden and debug content left in the stock UI, ranked by what is worth turning back on. |
| [cut-content-data.md](cut-content-data.md) | Cut and tunable visual data outside the UI (time of day, weather, lens flares, colour grades), and which of those files the game really opens. |
| [changes-map.md](changes-map.md), [changes-gauges.md](changes-gauges.md), [changes-menus.md](changes-menus.md) | What I changed in version 2.1, file by file and line by line. Older than the current build, but still a good map of where things live. |

The tools these notes refer to are in [the tools folder](../../tools).
