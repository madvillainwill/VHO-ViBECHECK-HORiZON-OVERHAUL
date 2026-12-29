# Changelog

[5.4.7 release notes](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4.7-beta) · [Install or update](README.md#quick-start)

## VHO 5.4.7 Beta

- Separate [Light](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.7-beta/VHO-5.4.7-Light.7z) and [HD pack](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.7-beta/HD-Map.7z) downloads. The HD pack is now 668 MB.
- The HD redraws keep 24 high-detail tiles (2048) per season, including all 21 mapped drift-zone locations. The 40 quieter level-3 tiles use the existing 1024 detail. All 448 tile joins passed the seam screen. The pack retains all 95 texture records. 42 tree and ground textures use a selectively reduced BC7 resolution, with composited structural similarity at least 0.965 at a 2048-pixel view. The spring and seasonal cherry textures, cherry bark and previously shipped foliage and surfaces are byte-identical.
- Compatible older ZIP and RAR packs remain supported.

## VHO 5.4.6 Beta

I feel VHO is about 95% there. I'm still ironing out the menus, and bugs will pop up during beta testing. All feedback is welcome. [Report a bug or suggestion](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/issues).

- The common minimap vehicle profile now covers the additional nearby friend and convoy states across the HUD variants. The edge indicators and compass follow the same related-driver rules. Road tests are still needed.
- **GAME** has five extra, independently selectable Gen4 texture trials covering 58 new textures: seasonal cherry canopies (3), cherry bark (3), other trees (47), groundcover (4), and festival grass (1). The existing spring blossom, leaf/petal and signage choices are preserved.
- Both Gen2 and Gen4 terrain passed the 340-tile structure checks. Gen4 also passed all 448 tile-border comparisons; in-game seams and arrow visibility remain part of testing.
- The earlier HD pack remains compatible with the existing foliage, surfaces and terrain. The expanded pack is required for the five new options.
- The independent installer checks covered the upgrade, repeat Apply, individual group removal, and complete rollback on copied game folders.

## VHO 5.4.5 Beta

- **CUSTOM → Enhanced cars** deepens the tint on [107 rear-light variants](../custom.md#custom), including 48 Nissan and 47 Toyota variants with traffic models. Highlights include the ’97 Soarer GT-T, ’97 Chaser Tourer V and ’91 Chaser GT Twin Turbo.
- **Enhanced cars** also darkens both rear bumper variants, lamp dividers and surrounds on the ’69 Fairlady Z 432. The ’71 Skyline 2000GT-R gets darker rear bumper chrome, side marker trim and center rear lamp trim. The light emitters stay unchanged.
- **CUSTOM → Blacked-out badges** has its own checkbox for 577 supported variants. It starts off.
- The [ViBunny Skyline loading guide](../custom.md#loading-pictures) replaces the Soarer when you leave loading pictures and video off with the VHO HUD.
- Title controls stay at the top left. Pause and submenu prompts sit beside the profile with thin outlines that fade from violet to teal vertically. A 25% black overlay darkens the Pause backdrop.
- **Tune** connects categories including **Brake** to their settings. Driving physics stay unchanged.
- **Convoy** gives names more room and keeps the car class in the roster. The floating class badge is hidden. Menu and driving car cards match in size and tilt.
- GPS and Live Stats share an edge fade. The FH6 counter moves to the lower left inside the minimap. It stays white through 30 FPS and reaches violet at 120 FPS and above.
- The white rear warning sits closer to your car and can appear earlier when FH6 supplies a position.
- In-game checks remain open for vehicle finishes, menus, FPS colors, warning timing and arrow pop-in in free roam and at the Estate.

## VHO 5.4.4 Beta

- Title screen prompts now sit at the top left. The game and VHO versions stay at the bottom left.
- The name on the driving card tilts with the car. The drift score sits closer to the skill feed.
- VHO hides the English “Festival Playlist Drift Zone Complete” pop-up.
- The overhead minimap rotates with your car. In free roam it tries two more marker states from the pause map for friends and convoy members. We still need to check in game whether their arrows blink out while driving.

## VHO 5.4.3 Beta

- Each installer unpacks into its own versioned folder. Apply and removal show an overall progress percentage and the file count for the current step.

- The driving minimap uses the same overhead angle as the pause map and rotates with your car. Nearby player arrows can still blink out while driving.
- Each garage submenu starts level with its category, including **Cars → My Cars** and **Buy & Sell → Autoshow**. Left now targets the parent category. Check the return path with your controller.
- Upgrade rows now have consistent spacing and type size. The list fits up to six rows with a larger part preview on the right and stats below. The selected row gets a thin violet-to-teal outline.
- Adjusted the Garage and Convoy car card to fit the thumbnail, model and class badge. Increased the size of the driving card’s leaves and grit.
- Both Light and Full added **GAME → Drive Lab**. The Gen4 download for Light stayed the same.
- Try extra tree detail, later tree fades or one of two grass settings. All start off. [Scenery setup](../menus-and-boot.md#drive-lab)
- Welcome uses flat rows with a thin gradient outline. Loading screens show a Soarer setup guide when you haven't picked pictures or video. The loading icon stays in the bottom left. The title screen shows the game and VHO versions beneath it.

## VHO 5.4.2 Beta

- Light included the Gen2 minimap. Full added four-season Gen4 terrain, foliage and surface packs. The optional pack added the same files to Light.
- Full finds its map automatically. The HUD tab distinguishes a pending selection from all 340 installed and verified tiles. Both map and audio folders can be rescanned.
- Improved audio accepts your own compatible 2.0.1 ZIP or folder. VHO checks the audio files and required loader components before applying.
- A live progress panel shows the current task, elapsed time and file counts. The version wave is back in the footer. Open **TOOLS → Credits** to see the creators who inspired VHO.
- The minimap is less transparent and stays closer at speed. The XP display moves with the skill feed. Car cards, profile panels and convoy icons have updated spacing and colors.
- Pause list puts upgrade choices down the left and details below. The installer also handles longer file paths.

## VHO 5.4.1 Beta

- Light and Full made the terrain download optional.
- Added a file picker for the Gen4 map pack.
- VHO still recognizes `Custom/HD Map.zip`. Where Windows `tar` supports RAR, you can also select a single, unencrypted RAR containing the verified ZIP or all 340 verified tiles. [Map setup](../hud-maker.md#hd-map)

## VHO 5.4 Beta

- **VHO-5.4.zip** contained `VHO.exe` and `Custom/World.zip` with all 145 signage files. The optional Gen4 HD map added 340 terrain tiles across four seasons.
- **CUSTOM → Enhanced cars** combines smoked tails for 26 cars, dark interiors for six, the 1995 Corvette ZR-1 White LCD, Wet Look tire shine, wheel blur removal and 50–200 backfire. Partial 5.2 selections stay in place until you toggle the checkbox.
- MEDIA has larger previews, two splash sizes, Bulma and your own pictures and videos.
- **GAME → Overhauled signage** puts all 145 files on one switch. FH6 may still show original world textures.
- Night color tables use 15% higher RGB values. The optional Night FX test adds glow to the HUD car card only.
- VHO checks backups, handles interrupted changes and keeps your menu choice separate from the HUD.

## VHO 5.2 Beta

![The minimap, car card and score, convoy list, name tags and gauges up close](../images/set/hud-close-up.jpg)

Fixes the 5.1 crash while the game loads, and the "Unrecognized start screen" error when updating with a menu video. The race timer has no boxes, Bulma can pop in when a skill chain ends, and she's at the bottom left on loading screens.

## VHO 5.1 Beta

Car names stand still: long ones take two lines and short ones sit up on the hood. The skill feed has two lines, and scores have no box and stay between the tires. The drift zone score matches. The left side is 20% smaller, with the map the same size, and Bulma is at the top left on loading screens.

## VHO 5.0 Beta

The car card and skill feed are one piece and 20% smaller, with white speed lines, softer tire smoke and a small glint on the lamps. The distance sits inside the compass bar, and the Store picture no longer floats on screen while its list is closed.

## Before 5.0

<details>
<summary><b>Build 51</b></summary>

The pause menu folds like a tree, one list at a time, and the row you're on is solid violet. The car card lost its headlight glow and got smoke at the back tire and air lines along the side. The matchmaking box sits on the left, above the GPS box.

</details>

<details>
<summary><b>Build 50</b></summary>

A sharper car card, a skill feed that follows the angle of the car, a smaller convoy list, and a smaller Bulma facing the other way. Build 50 also introduced Wet Look tires, the wheel blur fix and more frequent backfire.

</details>

<details>
<summary><b>Build 49</b></summary>

The pause list works with keys and controller, and it's bigger. The garage is a list on the left again, and the Upgrade Shop has its earlier VHO look back. Bulma lost her box and shows up on fast travel too. The skill feed sits closer to the car, with violet and cyan streaks behind the score. The compass is centered and wider, and a notice tells you when you enter a new region. The pause map's terrain is still missing.

</details>

<details>
<summary><b>Build 48</b></summary>

Your car sits closer to the right edge with a bigger name, and the headlight glow stays inside the lamps. Air and dust move in waves behind it and get thicker with speed. The Daily Wheelspin pop-up and rival scores are hidden while you drive.

**Menus**

Only the pause menu is still a list on the left, now called **Pause list** in the **GAME** tab. Its map sits where it does when you drive, but the arrow is still too big and the terrain is missing. The garage, upgrades, settings and pop-ups are the game's own again, because the garage tree could crash.

**Loading screens**

Bulma and her hearts, bigger. She still has a box around her in this build. The release notes said it was gone, and that was my mistake.

</details>

<details>
<summary><b>Build 42</b></summary>

**Tree menus**

Turn them on under **GAME → Tree menus**. Pick something and the next level folds out beside it, with a line that shows where you are. Start screen, settings, pause, garage, upgrades, tuning, the auction house and pop-up lists all work the same way now.

**Your own screens**

Bring your own splash screen, loader icon, loading pictures, loading video and menu video. [How to](../custom.md)

Without them, loading is just the small loader on black.

**A tidier HUD**

From the top down: how many are in your convoy, their names, who just joined, messages, then the map. The place you drive into shows up inside the map.

At night the car card gets a soft glow instead of the long beams.

**A new VHO window**

Four tabs: HUD, CUSTOM, GAME and TOOLS. Sliders fade the HUD or the menus, and you can save the whole build under a name. It opens faster, and the download is smaller.

**Readable dark menus**

Leaderboards, the marketplace, the garage and more had dark words on dark panels. They're light now.

</details>

<details>
<summary><b>Traffic is your call · Build 40</b></summary>

No Traffic has its own switch under **Game** now. The suggested setup still turns it on. Uncheck it and the game's own traffic files are used again.

</details>

<details>
<summary><b>Closer map · Build 39</b></summary>

The driving map is 25% closer, and the car arrows should grow with it. Other drivers stay arrows with a heading until they are almost off the map, instead of turning into small edge pointers well inside it.

</details>

<details>
<summary><b>Bigger HUD · Build 38</b></summary>

The car card, skill feed, convoy list and the GPS and FORZALINK rows are about a third bigger. The convoy list sits right on top of the map, with a free row for join notes. The map fades out softly toward the top right, and the car arrows are bigger too.

Wind streaks run past your car as you speed up, and the card gets a night look with your headlights on.

</details>

<details>
<summary><b>New Tree menu · Build 38</b></summary>

Options stay closed until you pick a category, and picking it again closes them. Left and right move between the two columns, names stay on one line, and Settings and the Creative Hub pages open on the left with the same frame. The pause map is now the same size as the driving map.

</details>

<details>
<summary><b>Redrawn minimap · Builds 35 and 36</b></summary>

![Hakone and the roads around it before and after the redraw, in spring and winter](../images/changelog/map-hakone.jpg)

The roads around 18 drift zones are redrawn for all four seasons: clean dark asphalt, red corners, bridges and dirt tracks, so the hairpins stay readable while you’re sideways.

![Six more drift zones before and after the redraw](../images/changelog/map-drift-zones.jpg)

*Map art straight from the mod files.*

Tokyo North Quay, Daikoku, Ito Airfield and the Main Festival have their own hand-drawn landmarks.

</details>

<details>
<summary><b>Smoked tails and dark interiors</b></summary>

![Smoked tail lights on the 1999 Toyota Altezza](../images/changelog/smoked-tails.jpg)

*In-game screenshot.* Smoked tail lights for eight cars, from the Altezza to the RX-8 R3.

Dark interiors for six cars, including the 1997 Soarer. Factory wood trim stays.

</details>

<details>
<summary><b>Start and loading screens · Build 37</b></summary>

The start menu is a small tree under your welcome line. Loading screens show Bulma in the corner and calmer guide pictures, with no tips.

</details>

<details>
<summary><b>Safer installs · Builds 33 to 39</b></summary>

- A game repair or update no longer blocks **APPLY**.
- VHO keeps a second copy of your install record and original files. Build 39 checks every backup before it puts it back, so a damaged one never goes into the game.
- If a game update redraws part of the map, only those areas go back to the game’s own art. The rest of the HUD keeps working.
- Removing mods works even when another tool changed a file, and it cleans up empty folders.

</details>
