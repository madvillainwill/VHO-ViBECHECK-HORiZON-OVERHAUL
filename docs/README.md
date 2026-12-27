<h2 align="center">ViBECHECK HORiZON OVERHAUL</h2>

<p align="center"><b>A new HUD, hand-drawn maps and a cleaner pause menu for Forza Horizon 6 on PC.</b><br>Pick car details, loading screens and club art in one place. No injection or DLLs. Nothing runs while you play.</p>

<p align="center"><sub>The app is in 7 languages. This page is in 9:<br><b>English</b> · <a href="i18n/README.es.md">Español</a> · <a href="i18n/README.pt-BR.md">Português</a> · <a href="i18n/README.fr.md">Français</a> · <a href="i18n/README.de.md">Deutsch</a> · <a href="i18n/README.it.md">Italiano</a> · <a href="i18n/README.ja.md">日本語</a> · <a href="i18n/README.ko.md">한국어</a> · <a href="i18n/README.zh-CN.md">简体中文</a></sub></p>

Choose **Light** or **Full**. Both include the same signed installer, all car options and 145 signage and scenery files.

| Download · VHO 5.4.1 Beta | Size | What's included |
| --- | ---: | --- |
| [**Light**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Light.zip) | 85 MB | Gen2 terrain minimap. Add Gen4 whenever you like. |
| [**Full**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/VHO-5.4.1-Full.zip) | 557 MB | Gen4 HD terrain for all four seasons. Check **HUD → HD map** to use it. |
| [**Gen4 map only**](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/HD-Map.zip) | 471 MB | Already have Light? Leave this ZIP closed and select it with **Browse…**. |

<p align="center">
  <sub>Windows 10/11 &nbsp;·&nbsp; Xbox app / PC Game Pass</sub><br>
  <sub>Digitally signed by vibecheck, LLC. To check, right-click the EXE → Properties → Digital Signatures.</sub>
</p>

<p align="center"><a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/"><img src="images/set/hud.jpg" width="100%" alt="A Toyota Soarer drifting with the VHO HUD: compass at the top, convoy list at the left, car card and score at the top right, minimap at the bottom left, drift radar and gauges at the bottom right"></a><br><sub>In-game screenshot, VHO 5.2. The other names are changed. <a href="https://madvillainwill.github.io/VHO-ViBECHECK-HORiZON-OVERHAUL/">Click through the HUD ↗</a></sub></p>

<a id="quick-start"></a>

1. Close FH6. If you use the old standalone HD map, remove it first with its original rollback tool.
2. Extract **Light** or **Full** once. Keep `VHO.exe` and the `Custom` folder together. Leave the ZIP files inside `Custom` zipped.
3. Open `VHO.exe` and choose **HUD → VHO (suggested)**. Leave **HD map** off for Gen2. For Gen4 with Full, check **HD map**. With Light, use **Browse…** to select the separate `HD-Map.zip`.
4. Check your other choices, press **APPLY** and start FH6.

**Updating?** Follow the same steps. Keep the old VHO folder for your backups.

<sub>In FH6, set User Interface Scale to 66% and both safe zone sliders all the way left.</sub>

**Heads-up:** modding can get an account or PC banned. It happened to me during testing, so use this at your own risk.

**Want it gone?** **TOOLS → Remove installed mods** restores available backups. Files changed since installation stay in place.

---

<details>
<summary><b>What's new in VHO 5.4.1 Beta</b></summary>

- **HUD → Browse…** opens the map ZIP directly. An existing `Custom/HD Map.zip` still works.
  VHO also accepts a single, unencrypted RAR containing the verified ZIP or all 340 verified tiles when Windows `tar` supports RAR.
- Try **Car card – Night FX test** for headlight glow and a red edge at the rear of the HUD car. It's off by default.
- **CUSTOM → Enhanced cars** covers six changes with one checkbox. You get smoked tails for 26 cars, dark interiors for six and the 1995 Corvette ZR-1 White LCD.
  The same switch adds Wet Look tire shine, removes wheel blur and enables 50–200 backfire.
- **MEDIA** puts both splash images, Bulma, up to three loading pictures and your own menu and loading videos together.
- **GAME → Overhauled signage** installs or removes 145 files together, from signs and festival art to scenery and club icons. The HD map stays separate. FH6 may still show the original scenery.
- **TOOLS** keeps setup, saved configurations, the activity log and removal together.

![VHO 5.4.1 Beta HUD tab with the HD map Browse button](images/set/hud-setup.png)

[5.4.1 release notes ↗](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v5.4.1-beta) · [Changelog](CHANGELOG.md)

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

**VHO (suggested)** includes the Gen2 terrain minimap. For sharper detail on the minimap and pause map, turn on **HD map · All four seasons** in Full. If you have Light, download the [Gen4 HD map](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/download/v5.4.1-beta/HD-Map.zip) and select it using **Browse…**. [Map setup](hud-maker.md#hd-map)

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

Open **CUSTOM** for cars and **MEDIA** for pictures and videos. Select a thumbnail for a larger view. [Car list and media guide](custom.md)

![VHO 5.4.1 Beta Media tab](images/set/media.png)

<blockquote>

<details>
<summary><b>Cars</b></summary>

The 18 new smoked tail variants include the 240SX, RX-7, Silvia and Supra. Select a thumbnail to enlarge it. **Custom dashboards** lists the display included in **Enhanced cars**.

If you picked only some car changes in 5.2, VHO keeps those picks until you toggle **Enhanced cars**. Check it to add the whole set or clear it to remove the set, then press **APPLY**.

![Black interior in the 1997 Toyota Soarer](images/set/cabin.jpg)

<sub>In-game screenshot, VHO 5.2. The other names are changed.</sub>

![Smoked tail lights on the 1999 Toyota Altezza](images/changelog/smoked-tails.jpg)

<sub>Earlier Altezza tint in FH6. The current tint is darker.</sub>

</details>

</blockquote>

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
- **Missing files?** Extract **Light** or **Full** again for `Custom/World.zip`. For the optional map, select the downloaded **HD-Map.zip** under **HUD → HD map → Browse…**.

<blockquote>

<details>
<summary><b>Files to keep</b></summary>

Keep the extracted folder together when you move VHO. Leave the old folder in place when you update.

| Next to the app | Why |
| --- | --- |
| `Custom/` | Both installers include `World.zip` for Overhauled signage. Full also includes `HD Map.zip` for Gen4. |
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

These FH6 mods inspired my first changes to the game. Thanks to their creators for sharing them.

| Inspired by | By |
|---|---|
| [Dark UI Overhaul - Dark Mode](https://www.nexusmods.com/forzahorizon6/mods/1202) | HUUSTL3R |
| [Enhanced Minimap HUD more FullScreen Loading](https://www.nexusmods.com/forzahorizon6/mods/1192) | Extressado |
| [Atmosphere Max](https://www.nexusmods.com/forzahorizon6/mods/432) | MikeSaito |
| [No Vignette](https://www.nexusmods.com/forzahorizon6/mods/1572) | Bigdaddy2I42 |
| [Rosy Sunsets And Sunrises](https://www.nexusmods.com/forzahorizon6/mods/1682) | TheBlackHand666 |
| [Fast Startup](https://www.nexusmods.com/forzahorizon6/mods/522) | TigerHix |
| [Silent Startup](https://www.nexusmods.com/forzahorizon6/mods/255) | MadMERCY |
| [True No Traffic](https://www.nexusmods.com/forzahorizon6/mods/541) | ItsReaperGirl |
| [No Transmission Whine](https://www.nexusmods.com/forzahorizon6/mods/97) | TheCordisDie |
| [Quick Wheelspins](https://www.nexusmods.com/forzahorizon6/mods/793) | Nelethor |

How I built it: [map notes and UI reference](notes/README.md) · [colors, effects and animations (PDF)](notes/interface-reference.pdf) · [Python tools](../tools/README.md)

</details>

---


<p align="center"><sub><a href="ROADMAP.md">Roadmap</a> &nbsp;·&nbsp; <a href="mailto:will@vibecheckcarclub.net">Report a bug</a> &nbsp;·&nbsp; <a href="https://www.vibecheckcarclub.net">vibecheckcarclub.net</a><br>Unofficial fan project. No affiliation with Playground Games, Xbox Game Studios or Microsoft.</sub></p>
