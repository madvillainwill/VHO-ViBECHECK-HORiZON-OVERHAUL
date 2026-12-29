# Cars, loading screens and videos

[← Back to VHO](README.md) · [Car options](#car-options) · [Media](#media) · [Make a Bink 2 video](#make-a-bink-2-video)

Close FH6, make your picks and press **APPLY**. I haven’t checked 6.0 in the game yet, so expect bugs.

## Car options

Each car option under **QOL** has its own switch. Pick any mix.

![The QOL tab, with No Traffic, the sound options and the car options](images/600/qol.png)

| Option | What it changes |
| --- | --- |
| **Set up one car** | Type a make, model or year and set the options for that car only |
| **Smoked lights** | Darker tail lights, front lights, lenses and side markers |
| **Tint strength** | A slider from 40% to 100% for how dark the smoked lights are. It starts at 85% |
| **Light surrounds and bulbs** | Black surrounds and reflectors, bulbs 15% brighter, or both, on 666 cars |
| **Dark interiors** | Silver trim in matte black on 640 cars |
| **Full black interior** | Black seats, doors, dash, carpet and steering wheel on 687 cars |
| **Reworked dashboards** | White, OLED-style dials on 55 cars, and a white LCD for the 1995 Corvette ZR-1 |
| **Chrome blackout** | Black bumper, door, hood and window trim on 490 cars |
| **Black grilles** | 230 cars |
| **Black door handles and tow hooks** | 384 cars |
| **Badges** | Black, white, silver or gold on 638 cars. Show all of them, only the maker's logo, or none |
| **Gold badges on the '87 Skyline GTS-R** | Gold in place of black, on this car only |
| **Painted panel instead of the plate holder** | The rear of the 1987 Skyline GTS-R, so vinyls reach across it |
| **Exhaust pipes** | 389 cars. Stock size, a quarter wider or half as wide again, in the stock finish, flat black, gloss black or burnt titanium |

The numbers include traffic versions. Open **Supported cars** under an option to see its list. Wet Look tires, no wheel blur and the retimed backfires come with the VHO+, VHO+ Mono, VHO (no terrain) and VHO Lite presets.

**Updating?** VHO keeps the cars you already picked. If an option says **Earlier selection kept**, check it to include every supported car, then press **APPLY**.

On the 1974 Mazda 808 wagon, **Badges** controls the grille and the trim above the plate. To darken both, select black badges. On the Mercedes-Benz 190E the grille also follows **Badges**. BMW and Subaru logos are darkened less, so you can still read them. I haven’t checked the brightness in the game yet. Compare your lights in daylight and at dusk.

## Media

![Media tab with splash images, loader icon, pictures and videos](images/600/media.png)

### Improved audio

This optional switch uses your own compatible 2.0.1 pack. VHO doesn’t include the pack.

**This pack includes a loader DLL (`wevtapi.dll`), and VHO copies it into the game folder.** Leave it off if you don’t want one.

1. Open **MEDIA → Improved audio**, press **Browse…** and pick the pack (.zip, .rar or .7z). It can be in any folder.
   You can also press **Open folder** and drop the pack there. VHO notices it by itself.
2. VHO checks the supported audio files and required loader components. It skips unrelated splash and interface files.
3. Close FH6, check **Improved audio** and press **APPLY**. To remove the files VHO installed, clear the box and apply again.

VHO remembers where the pack is, so you only pick it once.

If VHO detects a conflicting audio install, it leaves the existing files alone. Other VHO options work without an audio pack.

### Splash screen

Choose club artwork or browse for your own PNG, JPG or BMP up to 24 MB. Select a thumbnail to check the crop.

| Picture | Best size |
| --- | --- |
| Large Splash | 1920 × 1080 |
| Medium Splash | 620 × 300 |

**Use club image** resets that picture.

### Loader icon

Turn the icon on for the club character. Uncheck it for the original FH6 animation.

For your own icon, use a transparent [Bink 2 loop](#make-a-bink-2-video) up to 24 MB. Mine is 624 × 624, two seconds at 30 frames a second.

### Loading pictures

Choose up to three pictures. They install with any HUD preset. They rotate every 12 seconds. PNG, JPG or BMP up to 24 MB each. 3840 × 2160 works well.

A loading video takes priority. Turn it off to see the pictures again.

With the VHO HUD on, leave loading pictures and video off to see [the ViBunny ’71 Skyline guide](images/545/guide.png). Set interface scale to 66% and move both safe zone sliders all the way left. The loading icon stays in the bottom left. Title screen prompts sit at the top left. The game and VHO versions stay at the bottom left.

### Menu video

Choose a local 16:9 [Bink 2 video](#make-a-bink-2-video) for the start menu. It loops, so try to match the first and last frames.

### Loading video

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
