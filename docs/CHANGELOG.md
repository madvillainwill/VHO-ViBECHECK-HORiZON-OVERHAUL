# VHO 2.0 release notes

[Downloads and installation](README.md#download) · [SHA-256 checksums](../source/vho-2.0-checksums.json)

## Full 498 · Signed public test

[Download the signed pre-release and complete checksum manifest](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/tag/v2.0.498). The 498 candidate includes Favorites navigation improvements, duplicate matchmaking banner removal, menu car-card alignment, paint and upgrade category layout, improved vinyl layer selection, RPM label positioning and white idle vapor. Package and isolated installer verification passed; gameplay, actual controller navigation and the startup transition remain pending. Extract to a fresh folder and keep the previous installer and backups.

## Full 493 · Installer and recovery

[Download manually](README.md#download) and extract the complete package into a new folder. Keep your previous installation and backups. Build 489 expects the older scenery layout.

- The new `Scenery` folder holds individual files. Keep it next to `VHO.exe`.
- A saved game path that is locked or missing no longer silently sends you to another installation.
- An installer window with an outdated preset or install record asks you to reload before overwriting newer changes.
- Refresh compares the contents of menu and HUD files even when their size and modification time match.
- The installer can open without finding the game. Tools and the completion screen fit smaller windows.
- Separate car and vinyl row settings only affect their respective screens.

**Recovery.** If the game location or backup record is uncertain, leave both folders untouched and [check the recovery steps](guide.md#if-something-goes-wrong). When backups differ, **Set aside** may contain an extra copy of the original. Compare both copies before restoring either one.

**Photo Mode.** With Weather fix enabled, select explicit time and weather values. Default and Reset can crash FH6.

The installer was tested in isolated folders. In-game validation is still pending.

**Full 489** improved menu navigation, car cards and vinyl layer visibility.

<details>
<summary>Earlier release notes</summary>

## Full 488 · GEN6 preview

- Exhaust options now cover 423 cars, up from 389, including three more Supras.
- Tips that drifted out of place when you made them bigger are fixed, including all three on the Lexus LFA. Tight bumper cutouts now limit the size.
- Added or completed burnt titanium color on 125 exhaust parts.
- **CARS** is split into sections that show what you picked.
- Adjusted menu mouse selection, start menu button sizes, FPS text, loading character placement and vinyl editor icons.

## Full 487 · GEN6 preview

- **Smoked taillights** and **Smoked clear lenses** are now separate checkboxes. Each car uses one style at a time.
- Smoke strength runs from 1 to 10 and is shared with the front lights, which have their own checkbox.
- Presets saved at 55% or 85% in 486 open at strength 5 or 8.

## Full 486 · GEN6 preview

- Filter each car option by make, model or year.
- Adjust rear lens tint independently of the front lights on 388 vehicles.
- Choose an exhaust finish and adjust the tip diameter on 389 cars. The revised burnt titanium finish has a cobalt rim. Check bumper clearance before increasing the size.
- The car card has brighter wheel edges, tapered speed lines and softer lights at night.

</details>
