<h2 align="center">ViBECHECK HORiZON OVERHAUL</h2>

<p align="center"><b>A new HUD, hand-drawn maps and a cleaner pause menu for Forza Horizon 6 on PC.</b><br>Pick car details, loading screens and club art in one place.</p>

<p align="center"><sub>The app is in 7 languages. Read this page in 9 languages.<br><b>English</b> · <a href="i18n/README.es.md">Español</a> · <a href="i18n/README.pt-BR.md">Português</a> · <a href="i18n/README.fr.md">Français</a> · <a href="i18n/README.de.md">Deutsch</a> · <a href="i18n/README.it.md">Italiano</a> · <a href="i18n/README.ja.md">日本語</a> · <a href="i18n/README.ko.md">한국어</a> · <a href="i18n/README.zh-CN.md">简体中文</a></sub></p>

**I feel VHO is about 95% there. I'm still ironing out the menus, and bugs will pop up during beta testing. All feedback is welcome.** [Report a bug or suggestion](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/issues).

**Download Light** for the compact Gen2 terrain minimap with higher detail in popular areas. Add the separate HD pack for Gen4 map redraws, enhanced foliage and road surfaces. VHO includes Enhanced cars, optional blacked-out badges, Overhauled signage and [Drive Lab](menus-and-boot.md#drive-lab).

| Download · VHO 5.4.7 Beta | Size | What's included |
| --- | ---: | --- |
| [**Light**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.7-beta/VHO-5.4.7-Light.7z) | 117 MB | Signed installer with the Gen2 terrain minimap |
| [**HD-Map.7z**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.7-beta/HD-Map.7z) | 668 MB | Optional Gen4 map redraws, foliage and surfaces. Select this archive directly. |

<p align="center">
  <sub>Windows 10/11 &nbsp;·&nbsp; Xbox app / PC Game Pass</sub><br>
  <sub>Digitally signed by vibecheck, LLC. To check, right-click the EXE → Properties → Digital Signatures.</sub>
</p>

<p align="center"><a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/"><img src="images/set/hud.jpg" width="100%" alt="A Toyota Soarer drifting with the VHO HUD: compass at the top, convoy list at the left, car card and score at the top right, minimap at the bottom left, drift radar and gauges at the bottom right"></a><br><sub>In-game screenshot, VHO 5.2. The other names are changed. <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/">Click through the HUD ↗</a></sub></p>

<a id="quick-start"></a>

1. Close FH6. If you use the old standalone HD map, remove it first with its original rollback tool.
2. Extract the Light 7Z archive. Open `VHO 5.4.7 Light`. Keep `VHO.exe`, `Custom`, `maps` and `audio` together. Leave the optional HD pack compressed.
3. Open `VHO.exe` and choose **HUD → VHO (suggested)**. Fresh installs start with Gen2. For Gen4, select [HD-Map.7z](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.7-beta/HD-Map.7z) with **Browse…**, then check **HD Maps (Gen4)**.
4. Review the checked options and press **APPLY**. Wait for completion before starting FH6. **Installed · 340/340** confirms the HD tiles are in place.

**While VHO works**, the Apply window shows overall progress as a percentage, along with the current task and its file count. VHO checks your selections, backs up originals as needed and verifies the result. To undo one change, uncheck it and apply again.

<details>
<summary>How to read Apply progress</summary>

The percentage estimates progress across the whole job. The bar follows the same value. File counts restart when VHO switches tasks.

![Apply at 66% overall while installing HD map tile 214 of 340](images/544/apply.png)

<sub>Apply progress in the previous installer.</sub>

</details>

**Updating?** Keep your original folder for backups. Existing terrain choices carry over. If you want the focused Gen4 map, select the new HD pack and apply.

<sub>In FH6, set User Interface Scale to 66% and both safe zone sliders all the way left.</sub>

**Heads-up:** modding can get an account or PC banned. It happened to me during testing, so use this at your own risk.

**Want it gone?** **TOOLS → Remove installed mods** restores available backups. Files changed since installation stay in place.

---

<details>
<summary><b>What's new in VHO 5.4.7 Beta</b></summary>

- Smaller separate HD pack. The HD redraws keep 24 high-detail tiles (2048) per season, including all 21 mapped drift-zone locations. The 40 quieter level-3 tiles use the existing 1024 detail. All 448 tile joins passed the seam screen. The pack retains all 95 texture records. 42 tree and ground textures use a selectively reduced BC7 resolution, with composited structural similarity at least 0.965 at a 2048-pixel view. The spring and seasonal cherry textures, cherry bark and previously shipped foliage and surfaces are byte-identical.
- The 7Z archive can be selected directly in VHO. Existing compatible ZIP and RAR packs remain supported.

- The common minimap vehicle profile now covers the additional nearby friend and convoy states across the HUD variants. The edge indicators and compass follow the same related-driver rules. Road tests are still needed.
- **GAME** has five extra, independently selectable Gen4 texture trials covering 58 new textures: seasonal cherry canopies (3), cherry bark (3), other trees (47), groundcover (4), and festival grass (1). The existing spring blossom, leaf/petal and signage choices are preserved.
- Both Gen2 and Gen4 terrain passed the 340-tile structure checks. Gen4 also passed all 448 tile-border comparisons; in-game seams and arrow visibility remain part of testing.
- The earlier HD pack remains compatible with the existing foliage, surfaces and terrain. The expanded pack is required for the five new options.

**Recent car and HUD improvements carried forward**

- **CUSTOM → Enhanced cars** gives 107 vehicle variants a deeper rear tint, including 48 Nissan and 47 Toyota variants. Those counts include traffic models. The ’97 Soarer GT-T, ’97 Chaser Tourer V and ’91 Chaser GT Twin Turbo are in the [car list](custom.md#smoked-tails).
- The same switch darkens the ’69 Fairlady Z 432’s two rear bumper variants, lamp dividers and surrounds. On the ’71 Skyline 2000GT-R it darkens the rear bumper chrome, side marker trim and center rear lamp trim. Light sources stay unchanged.
- **CUSTOM → Blacked-out badges** darkens exterior logos on 577 supported variants. This separate checkbox starts off.

![CUSTOM with separate Enhanced cars and Blacked-out badges checkboxes](images/547/custom.png)

With the VHO HUD on, leave [loading pictures and video](custom.md#loading-pictures) off to see the ViBunny ’71 Skyline setup guide. The loading icon stays in the bottom left.

![ViBunny’s 1971 Skyline on the HUD setup guide](images/545/guide.png)

*Offline preview of the loading screen.*

**[Menus](menus-and-boot.md) and [driving HUD](hud-maker.md#driving-hud)**

- Title controls sit at the top left, with the version numbers at the bottom left. In Pause and its submenus, prompts sit beside your profile. Each thin outline fades from violet at the top to teal at the bottom. A 25% black overlay darkens the Pause backdrop.
- **Tune** connects categories such as **Brake** to their settings with the same branches as the garage. Driving physics stay unchanged.
- **Convoy** gives drivers and car names more room. The class stays in the roster. The floating class badge is hidden. Menu and driving car cards share the same size and tilt.
- The GPS and Live Stats panels share the same edge fade. Enable the FH6 frame counter to see it inside the minimap at the lower left. It stays white through 30 FPS, then gradually turns violet. It stays violet from 120 FPS up.
- The white rear warning sits closer to your car and can appear earlier when FH6 supplies a position.

**Still checking in FH6** — Lens brightness and trim, menu controls, counter colors and rear warning timing need a drive. The related-driver marker coverage has been revised. Compare the minimap with the pause map in free roam and at the Estate on this build.

The overhead minimap rotates with your car. The drift score sits closer to the skill feed. VHO hides the English “Festival Playlist Drift Zone Complete” pop-up.

Each garage submenu starts level with its category, including **Cars → My Cars** and **Buy & Sell → Autoshow**. The upgrade list shows up to six rows with a larger part preview on the right and stats underneath.

The **Garage** and **Convoy** cards use cleaner lettering, and the shadow fades out below the bumper. Leaves and grit are easier to see on the driving card.

**Welcome** has flat, dark rows with a thin violet-to-teal outline around the current choice. Arrows mark rows that open another list.

[**GAME → Drive Lab**](menus-and-boot.md#drive-lab) lets you try more detail on distant trees, later fades and two grass settings. These scenery tests are off by default. Pick one change, select **Keep choices** and press **APPLY**. Compare the same road in the same season. Extra tree detail requires a matching original FH6 archive.

![GAME with five independent Gen4 landscape tests and Drive Lab](images/547/game.png)

<sub>GAME tab in VHO 5.4.7.</sub>

<details>
<summary>Night drive and pause menu</summary>

*Both gameplay shots are from VHO 5.4.2.*

![Abarth 124 Spider on the road to Yashiki House](images/543/night-hud.jpg)

![Online selected in the pause list with Convoy beside it](images/543/pause.jpg)

</details>

[Skyline gallery](#skyline-gallery) · [5.4.7 release notes ↗](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4.7-beta) · [Changelog](CHANGELOG.md)

</details>

<details>
<summary><b>What's in both editions</b></summary>

- **HUD** distinguishes an included map, a selection waiting for Apply and 340 verified installed tiles. The minimap is easier to see and stays closer at speed.
- **GAME → Pause list** stacks upgrade choices on the left with details below. Menu cards share a thin border, the profile fits its text and convoy icons are violet.
- Skill XP moves up when the feed clears. **Car card – Night FX test** remains optional.
- **CUSTOM → Enhanced cars** combines deeper smoked tails, the Fairlady and Skyline rear trim, six dark interiors and the 1995 Corvette ZR-1 White LCD.
  The same switch adds Wet Look tire shine, removes wheel blur and enables 50–200 backfire.
- **Blacked-out badges** has its own switch under **CUSTOM**.
- **MEDIA → Improved audio** recognizes your own compatible 2.0.1 ZIP or folder. [Audio setup](custom.md#improved-audio)
- **GAME** has separate switches for Gen4 foliage, surfaces, and the five new scenery trials. **Overhauled signage** still controls all 145 signage and scenery files. [See the options](menus-and-boot.md#gen4-foliage-and-surfaces)
- **TOOLS** keeps setup, saved configurations, the activity log and removal together.

![Light installer and optional HD map selection](images/547/hud-light.png)

</details>

<details>
<summary><b>HUD and map</b></summary>

<blockquote>

<details>
<summary><b>HUD Maker</b></summary>

**HUD → Customize HUD.** Drag a piece to move it, scroll to resize it. **Save layout**, then **APPLY**. [More](hud-maker.md) · [Try it in your browser ↗](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#customize)

![HUD Maker with the minimap selected](images/app/maker.png)

</details>

</blockquote>

<blockquote>

<details>
<summary><b>Terrain minimap and Gen4 HD map</b></summary>

<a name="gen4"></a>

Light owners can select [HD-Map.7z](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.7-beta/HD-Map.7z) with **Browse…** or put it in `maps` and press **Rescan**. The focused Gen4 map retains higher detail across populated and activity areas. [Map setup and older packs](hud-maker.md#hd-map)

![Map priority tiles over the summer terrain](images/547/map-priority.png)

![Gen4 map render of the same Tokyo junction in spring, summer, autumn and winter](images/set/gen4-seasons.jpg)

We redrew the docks, Ito Airfield, the festival grounds and the roads around 18 drift zones. Look for the bridge and the access roads around the storage tanks.

![Docks map render comparing VHO 5.2 on the left with Gen4 on the right](images/set/gen4-docks.jpg)

<sub>Renders from the map artwork. In-game brightness varies.</sub>

</details>

</blockquote>

<blockquote>

<details>
<summary><b>What's on screen</b></summary>

![The HUD with its seven parts numbered](images/set/hud-parts.jpg)

<sub>In-game, VHO 5.2. The other names are changed.</sub>

| On screen | What it does |
| --- | --- |
| [**1 · Compass**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-1) | Check your heading without opening the map. |
| [**2 · Convoy**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-2) | Who's with you, how many spots are filled, and time splits when the game sends them. |
| [**3 · Messages**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-3) | FORZALINK messages show up over the map and fade out upward. |
| [**4 · Minimap**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-4) | The route, your friends as arrows, and the place you just drove into. |
| [**5 · Drift radar**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-5) | Cars beside you while you're running tandems. |
| [**6 · Gauges**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-6) | Speed, gear and revs in one dial. |
| [**7 · Car card and skill feed**](https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/#hud-7) | Your livery, latest skill, multiplier and score. |

</details>

</blockquote>

</details>

<details>
<summary><b>Menus</b></summary>

**GAME → Pause list** opens the pause menu and the garage as lists on the left. Settings and pop-ups are the game's own. **Stock menus** keeps the original layout. The VHO HUD still gives it a dark look. [More](menus-and-boot.md)

![The pause menu as a list on the left](images/set/pause-menu.jpg)

![The pause menu closed, with Cars open and with Creative Hub open](images/set/pause-tree.jpg)

<sub>In-game, then a drawing made from the menu's own files.</sub>

</details>

<details>
<summary><b>Custom cars, loading screens and videos</b></summary>

Open **CUSTOM** for cars and **MEDIA** for pictures, videos and optional audio. Select a thumbnail for a larger view. [Car list and media guide](custom.md)

![MEDIA tab with custom loading pictures, videos and optional audio](images/set/media.png)

<blockquote>

<details>
<summary><b>Cars</b></summary>

Open the [car guide](custom.md#custom) to compare the two switches. Select a thumbnail to enlarge it. **Custom dashboards** lists the display included in **Enhanced cars**.

If you picked only some car changes in 5.2, VHO keeps those picks until you toggle **Enhanced cars**. Check it to add the whole set or clear it to remove the set, then press **APPLY**.

![Black interior in the 1997 Toyota Soarer](images/set/cabin.jpg)

<sub>In-game screenshot, VHO 5.2. The other names are changed.</sub>

![Smoked tail lights on the 1999 Toyota Altezza](images/changelog/smoked-tails.jpg)

<sub>Earlier Altezza tint in FH6. The current tint is darker.</sub>

</details>

</blockquote>

</details>

<a id="skyline-gallery"></a>

<details>
<summary><b>1971 Skyline gallery</b></summary>

*Earlier VHO build. These captures show the Skyline and its HUD card. The 5.4.5 tint, trim and badges still need an in-game check.*

![1971 Nissan Skyline 2000GT-R in FH6](images/545/skyline.jpg)

![Close-up of the Skyline car card in the driving HUD](images/545/car-card.png)

[Skyline clip · 8 seconds · silent MP4](images/545/skyline.mp4)

</details>

<details>
<summary><b>More screenshots</b></summary>

![A parked Toyota Soarer with the whole HUD on](images/set/hud-parked.jpg)

![A white RX-7, a black and red Supra and a red Silvia parked at the docks](images/set/docks-cars.jpg)

![The same three cars from behind, with drift smoke in the background](images/set/docks-smoke.jpg)

<sub>In-game, VHO 5.2. The other names are changed.</sub>

</details>

<details>
<summary><b>Remove it, or something broke</b></summary>

<a id="files"></a>

- **Remove it:** Tools → Remove installed mods. Or uncheck one thing and press **APPLY**.
- **Windows warns about the EXE:** it's signed by vibecheck, LLC, but the warning can still show up while the build is new.
- **VHO asks for admin:** Windows doesn't let it write to your game folder. Pick **Save, close, run as admin** and your picks come along.
- **Gauges or radar missing:** turn on Speedometer and Drift Radar in FH6.
- **A menu acts up:** GAME → Stock menus, then **APPLY**.
- **No traffic in free roam:** that's the No Traffic switch under GAME.
- **Photo Mode warning.** Switching the weather back to **Default** with **Weather fix** on can crash FH6.
- **A file conflict?** Back up the named file and use the mod that installed it to restore it. Leave the rest of `mediapc` alone.
- **Missing files?** Extract the installer 7Z archive again. To add Gen4 to Light, use **HUD → Browse…** or put `HD-Map.7z` in `maps` and press **Rescan**.

<blockquote>

<details>
<summary><b>Files to keep</b></summary>

Keep the extracted folder together when you move VHO. Leave the old folder in place when you update.

| Next to the app | Why |
| --- | --- |
| `Custom/` | Includes `World.zip` for Overhauled signage. |
| `maps/` | Optional `HD-Map.7z` is detected here. |
| `audio/` | Optional compatible 2.0.1 ZIP or folder supplied by you. |
| `VML-Lite.state.txt` | Remembers what's installed. |
| `VML-Lite backups/` | Your original files. |
| `HUD Backups/` | Your earlier HUD layouts. |
| `Set aside/` | Files VHO moved instead of deleting. |

Lost the folder? VHO keeps a second copy in `%LOCALAPPDATA%\VML-Lite\records` and finds it by itself.

</details>

</blockquote>

</details>

<details>
<summary><b>Credits</b></summary>

These FH6 mods inspired my first changes to the game. You can also find these credits under **TOOLS → Credits**. Thanks to their creators for sharing them.

| Inspired by | By |
|---|---|
| [Dark UI Overhaul - Dark Mode](https://www.nexusmods.com/forzahorizon6/mods/1202) | HUUSTL3R |
| [Enhanced Minimap HUD more FullScreen Loading](https://www.nexusmods.com/forzahorizon6/mods/1192) | Extressado |
| [Atmosphere Max](https://www.nexusmods.com/forzahorizon6/mods/432) | MikeSaito |
| [No Vignette](https://www.nexusmods.com/forzahorizon6/mods/1572) | Bigdaddy2I42 |
| [Rosy Sunsets And Sunrises](https://www.nexusmods.com/forzahorizon6/mods/1682) | TheBlackHand666 |
| [Silent Startup](https://www.nexusmods.com/forzahorizon6/mods/255) | MadMERCY |
| [True No Traffic](https://www.nexusmods.com/forzahorizon6/mods/541) | ItsReaperGirl |
| [No Transmission Whine](https://www.nexusmods.com/forzahorizon6/mods/97) | TheCordisDie |
| [Quick Wheelspins](https://www.nexusmods.com/forzahorizon6/mods/793) | Nelethor |

[Map notes and UI reference](notes/README.md) · [colors, effects and animations (PDF)](notes/interface-reference.pdf) · [Python tools](../tools/README.md)

</details>

---


<p align="center"><sub><a href="ROADMAP.md">Roadmap</a> &nbsp;·&nbsp; <a href="mailto:will@vibecheckcarclub.net">Report a bug</a> &nbsp;·&nbsp; <a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a><br>Unofficial fan project. No affiliation with Playground Games, Xbox Game Studios or Microsoft.</sub></p>
