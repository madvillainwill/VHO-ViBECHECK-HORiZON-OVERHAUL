# VHO release notes

## Experimental Full Suite

[Build 1136](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v1.0-beta.1136-experimental.1) is an optional Full Suite prerelease. [Build 1134](README.md#download) remains the regular download.

- **Minimalist HUD** places a translucent map below the compass. Set FH6’s proximity radar to bottom right and check the rear warning at maximum third-person field of view.
- **VHO Dark Tree Menus** targets four or five rows in the vinyl catalog and editor. Check thumbnail edges, labels, controller focus and resharing. The upgrade picker keeps its horizontal strip. Check focus as you move between parts.
- **CARS → Custom car → Browse** accepts one compatible car ZIP at a time. Check the model in game with an external ZIP. Uncheck **Custom car** and press **APPLY** to restore it before trying another.
- **TOOLS → Local experiments** starts with both tests off. Keep `Experiments.zip` packed beside `VHO.exe`. Close FH6 before using **Apply tests**. To remove both tests, use **Restore tests** before switching builds. Regular removal leaves them installed.
  - **Daikoku** — Try **World → Marker → Cones**, then **Scene** on the same route. Check which markers appear before comparing **Detail**.
  - **Tire smoke** — Compare **Native 2K** and **Upscale 4K** on the same drift. Check smoke, mist and frame time. File verification cannot confirm that FH6 displays either experiment.
- **Photo Mode** — With **Weather fix** enabled, check that the warning appears even with the HUD and menus off. **Default** and **Reset** can crash FH6 for both weather and time of day. Avoid both actions. The warning does not block them.

## Build 1134

- **Full Suite** writes new vehicle files in small groups. It skips a second preparation pass for unchanged cars and keeps a verified copy for rollback when replacing or removing files.
- **Both editions** save progress in groups of up to 64 verified loose removals. Restoring an original still gets its own check. The installer stops if a linked folder would redirect the operation.
- **Backups** use the install record to identify the files VHO owns. If another program blocks a destination, keep its files intact, close the program and retry. A failed rollback now reports which files need attention.
- **Upgrading** from 1133 requires only the [new installer](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v1.0-beta.1134). Keep the existing backups. The optional GEN5 files are unchanged.

## Build 1133

VHO 1.0 Beta follows 6.0 Beta Build 82. The version starts over at 1.0. Both editions now share one cumulative build number.

### Which edition should I use?

- **VHO Light** focuses on the driving HUD, HUD Maker, GEN2 map, dark menus and core settings. For the sharper minimap and pause map, add the optional [GEN5 Map for Light](hud-maker.md#gen5-in-light).
- **VHO Full Suite** includes the map and adds vehicle customization, cosmetic effects, HD scenery, signage and custom media. Map, scenery and vehicle options start on and can be changed independently.
- If you used car cosmetics in the former Light edition, choose Full Suite to keep using them. Both editions support backups, recovery, and the separate Fast Startup and Improved audio downloads.

### Installer changes

- In **HUD**, choose **VHO+** or **VHO+ Mono** for terrain before enabling **GEN5 Map**. **VHO Compact** replaces the preset name **VHO Lite**. HUD Maker sits below the presets with two photo previews, **Customize HUD** and a restore option when a backup exists.
- **QOL** now holds both optional downloads. With **Weather fix** on, avoid **Default** and **Reset** for time and weather in Photo Mode. FH6 can still crash.
- In Full Suite, **Vehicle customization** reveals **CARS** for single-car search, tint and group options. **MEDIA** controls pictures and video. Turn on **HD scenery** to use **TOOLS → Drive Lab**.
- The installer reuses searchable car names as you type and avoids repeatedly scanning large selections to count changes. Features that share a car archive can now use the same reader during preparation.
- Recovery now checks for an unfinished change from a clear minimap to terrain, even if the previous layout no longer lists the terrain profile.

Total installation time varies with your selection and storage. In-game visuals and menu navigation still need testing.

[Downloads and setup](README.md#download) · [Recovery](README.md#if-something-goes-wrong)

---

## VHO 6.0 Beta history

### Build 82

December 29, 2026

- If a Fast Startup update fails, VHO keeps track of the installed file so you can retry or remove it. The **Browse and install** button asks you to confirm the destination.
- If the install record goes missing, VHO checks for sound edits even when you installed only crowd or horn changes. It asks before restoring verified originals and lists files that still need attention.
- Apply reuses verified texture data and car file checksums to reduce repeated work. Windows now identifies the Full installer correctly.

### Cars

- Find any car by typing its make, model or year, then set it up on its own.
- Smoked lights is now one switch for tail lights, front lights, lenses and side markers. A new option blacks out the light surrounds and makes the bulbs 15% brighter.
- Black out more of the car: chrome trim on 490 cars, grilles on 230, door handles and tow hooks on 384, and a full black interior on 687.
- Pick a badge color: black, white, silver or gold. Show every badge, only the maker's logo, or none.
- Exhaust pipes come in two bigger sizes, with a flat black, gloss black or burnt titanium finish.
- White, OLED-style dials on 55 cars.
- VHO shows which car it’s working on.

### HUD and menus

- VHO+ Mono is a new driving screen in black, white and grey. The map keeps its colors.
- The car card has a bigger tilted title on up to two lines, no heavy black shadow, and tire smoke and sparks as you go faster.
- The minimap is taller and zooms out as you speed up in free roam. Your arrow points where the car is facing. See-ahead map adds a small second map of the road ahead.
- With VHO Dark Tree Menus, upgrades and paint show details on the left and big tiles along the bottom, and your favorite cars get a red border. The basket and the saved tune and design lists keep their old look for now.
- Wheelspins are dark instead of bright, and the title and loading screens have new artwork.

### Effects, sound and startup

- Backfires start blue, turn orange and throw a few tiny sparks. Exhaust vapor is easier to see.
- No crowd noise and Quieter horns are two sound options. Both start off.
- Fast Startup by TigerHix can go in from VHO. It's a separate mod that you download from its own page, and it includes a DLL.

## Known issues

Some car titles can overlap the character on the car card. On the 1974 Mazda 808 wagon, the grille and trim above the plate follow the Badges setting.

[Older versions](notes/release-history-through-5.4.8.md)
