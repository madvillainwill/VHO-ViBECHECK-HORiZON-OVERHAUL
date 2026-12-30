# VHO release notes

## Build 1137

[Download HD or Lite](README.md#download) · [Signed file checksums](../source/build1137-checksums.json)

**Lite and HD** replace Light and Full Suite. Both include HUD Maker. HD adds cars, scenery, media and the Gen 5 Redraw (Gen 5) for the minimap and pause map. Keep your old folder and backups when switching. Applying Lite removes installed HD extras.

- **Help and updates.** Quick start opens offline help. GitHub guide opens illustrated instructions. The installer asks before downloading an update, checks the signed files and opens a fresh copy. You can disable startup checks in TOOLS. The signed ZIPs passed staging tests. Restarting into a future build still needs a full test.
- **Defaults.** Installer music starts off. Press F8 to mute during Apply. No Traffic starts unchecked. Check the audio fade and the installation status for HD Pack and Revolusound Audio on your PC.
- **Photo Mode.** Weather fix adds a red warning for time and weather even if the HUD and menu changes are off. Verify the warning visually. **Default** and **Reset** can still crash FH6. Avoid both.
- **Pause and driving HUD.** Check the top-center pause label and the softer purple haze behind the car. For Minimalist, set the proximity radar to bottom right. Check that only one map appears below the compass and try the rear warning at maximum field of view.
- **Garage.** Check four or five vinyl rows for cropped thumbnails and labels. Try resharing a group and changing parts on the horizontal upgrade strip with a controller.
- **Cars in HD.** Try a compatible single-car ZIP under CARS. Check the model in-game, then uncheck Custom car and press APPLY with FH6 closed. External archives still need real-world testing.
- **Roads and smoke in HD.** Roadside textures uses regular APPLY and removal. Watch cones, barriers and fences at Daikoku. Separately, try stock smoke, Native 2K and Upscale 4K on the same corner. Use TOOLS → Local experiments → Restore tests for smoke and custom markers. Restore any separate tester with its own controls first.

Install, conflict and recovery tests used isolated folders. The visual checks above still need a drive.

## Build 1136

The experimental Full Suite introduced the single-car picker, roadside markers and tire smoke trials. Build 1137 carries those tests forward in HD.

## Build 1134

- **Full Suite** writes new vehicle files in small groups. It skips a second preparation pass for unchanged cars and keeps a verified copy for rollback when replacing or removing files.
- **Both editions** save progress in groups of up to 64 verified loose removals. Restoring an original still gets its own check. The installer stops if a linked folder would redirect the operation.
- **Backups** use the install record to identify the files VHO owns. If another program blocks a destination, keep its files intact, close the program and retry. A failed rollback now reports which files need attention.
- **Upgrading** from 1133 requires only the 1134 installer. Keep the existing backups. The optional GEN5 files are unchanged.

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
