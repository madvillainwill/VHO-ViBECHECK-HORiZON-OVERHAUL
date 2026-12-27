# Cars, loading screens and videos

[← Back to VHO](README.md) · [Jump to MEDIA](#media)

Close FH6, make your picks and press **APPLY**.

## CUSTOM

Check **CUSTOM → Enhanced cars** to install all six changes together. Select a thumbnail to enlarge it.

- Smoked tails for 26 cars
- Dark interiors for six cars
- 1995 Corvette ZR-1 White LCD
- Wet Look tire shine
- Wheel blur removal
- 50–200 backfire

**Updating from 5.2?** If you picked only some of those changes, VHO keeps them until you toggle **Enhanced cars**. Check it for the full set or clear it to remove the set, then press **APPLY**. Your HUD, HD map and Overhauled signage choices stay separate.

![VHO 5.4.4 Beta installer](images/set/installer.png)

### Smoked tails

The rear lenses are darker on 26 cars. Check the brake, turn and reverse lights while parked.

| Model | Versions |
| --- | --- |
| Nissan 240SX | 1994 and 1997 #777 |
| Mazda RX-7 | 1985, 1990, 1992 and the 1986 and 1993 drift cars |
| Nissan Silvia | 1989, 1994, 1998, 2000 #36 and 2002 Spec-R |
| Toyota Supra | 1992, 1995 #00 and #34, 1998 RZ, 2020 GR and 2020 #151 |
| Toyota Altezza and Honda S2000 | 1999 Altezza and 2003 S2000 |
| Mitsubishi Lancer Evolution | 2004 VIII MR and 2006 IX MR |
| Subaru WRX STI | 2004, 2005 and 2008 |
| Mazda RX-8 R3 | 2011 |

### Dark interiors

Black cabins for the Starion '88, Chaser GT '91, Gloria '95, Soarer 2.5 GT-T '97, Impreza 22B '98 and LFA '10. Factory wood trim stays.

### Custom dashboards

This list shows the dashboards included in **Enhanced cars**. The checkbox above controls the whole list.

- **1995 Corvette ZR-1 White LCD** changes the center display.

## MEDIA

![Media tab with splash images, loader icon, pictures and videos](images/set/media.png)

## Improved audio

This optional switch uses your own compatible 2.0.1 pack. Both editions ship with an empty `audio` folder.

1. Open **MEDIA → Improved audio → Open folder**. Add your original ZIP or extracted pack. Keep the pack's internal folders intact.
2. Press **Rescan**. VHO checks the supported audio files and required loader components. It skips unrelated splash and interface files.
3. Close FH6, check **Improved audio** and press **APPLY**. To remove the files VHO installed, clear the box and apply again.

If VHO detects a conflicting audio install, it leaves the existing files alone. Other VHO options work without an audio pack.

## Splash screen

Choose club artwork or browse for your own PNG, JPG or BMP up to 24 MB. Select a thumbnail to check the crop.

| Picture | Best size |
| --- | --- |
| Large Splash | 1920 × 1080 |
| Medium Splash | 620 × 300 |

**Use club image** resets that picture.

## Loader icon

Turn the icon on for Bulma. Uncheck it for the original FH6 animation.

For your own icon, use a transparent [Bink 2 loop](#make-a-bink-2-video) up to 24 MB. Mine is 624 × 624, two seconds at 30 frames a second.

## Loading pictures

Pick a VHO HUD and choose up to three pictures. They rotate every 12 seconds. PNG, JPG or BMP up to 24 MB each. 3840 × 2160 works well.

A loading video takes priority. Turn it off to see the pictures again.

With the VHO HUD on, leave loading pictures and video off to see the Soarer guide. It shows the full driving HUD, the recommended 66% interface scale and the GitHub address for release notes. The loading icon stays in the bottom left. Title screen prompts now sit at the top left. The game and VHO versions stay at the bottom left.

## Menu video

Choose a local 16:9 [Bink 2 video](#make-a-bink-2-video) for the start menu. It loops, so try to match the first and last frames.

## Loading video

Choose a separate `.bk2` for loading screens. Large files can slow down loading.

VHO can also offer recognized HD and 4K video pairs if both files are already on your PC. The download includes no music or video pack.

## Make a Bink 2 video

The game only plays Bink 2 files (`.bk2`).

1. Get RAD Video Tools from [radgametools.com](https://www.radgametools.com/bnkdown.htm).
2. Open it, select your video and choose **Bink it!**
3. For a loader icon with a see-through background, include the alpha plane.
4. Press **Bink**. You get a `.bk2` file next to your video.
5. In VHO, choose **Browse…** and pick it.

If VHO says the file isn't a finished Bink 2 video, it was still being written or it's the older `.bik` type.
