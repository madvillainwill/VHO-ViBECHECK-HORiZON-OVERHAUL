# Car card and menu research

These measurements describe the driving card in VHO 5.4.8 Build 64. Compare the [current driving effects](../hud-maker.md#car-card-effects) with the [pause screen](../hud-maker.md#pause-screen). The purple haze in Pause and the [smoke behind a drifting car](../menus-and-boot.md#roadside-textures-and-tire-smoke) come from different effects.

## Driving card

The card renders the native livery-aware CarThumbnail as an FZMaterial. The available HUD bindings expose speed digits, stopped/moving state, gear, RPM-related state, headlights and season. No verified HUD binding has been identified for individual wheel rotation, vehicle slip or live smoke intensity. An experimental segmented-wheel animation could approximate rotation from speed. Stationary burnout behavior requires additional evidence.

The current seasonal particle groups use native CurrentSeason and speed-related triggers. Spring and summer emit pink and pale cherry petals; autumn emits leaves; winter emits snow and dry leaves. The rear tire is the particle origin. Speedlines use a separate per-car clip at the rear edge of the front tire.

The existing mapping covers 131 vehicles, including 130 derived from native thumbnail contours and one fallback. The driving thumbnail and effects have been offset 60 UI units left. ChainScorePanel's scale changes from 1.9 × 1.72 to 1.52 × 1.376.

## Headlights

The standard card uses small cool-white radial glows and white sparkles at mapped headlamp positions. **Car card – Night FX test** is optional and off by default. It adds broader warm cream/amber halos and a mapped soft red rear-edge glow.

Both variants use VCCC_Speedo.DataContext.AreHeadlightsOn. Test with customized liveries, the headlights on and off, and multiple HUD scales.

## Menus

Pause and garage use a left-side tree list. The submenu opens beside its parent. The selected dark row has a thin violet-to-teal outline. Pause applies a 25% dark overlay. Profile and prompts appear at the upper left, with the version at the lower left.

Upgrades use compact left-side choices with part details on the right. Tuning uses branching categories. Convoy retains driver, car and class columns. Live testing is needed for controller traversal, exact spacing, modal overlays and submenu transitions.

[Visual FX & Dev Notes (PDF)](visual-fx-and-dev-notes.pdf) · [HUD controls](hud-controls.md) · [Menu guide](../menus-and-boot.md)
