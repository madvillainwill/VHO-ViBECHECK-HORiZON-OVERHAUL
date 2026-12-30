# Cars, loading screens and videos

[← Back to VHO](README.md) · [Car options](#car-options) · [Media](#media) · [Make a Bink 2 video](#make-a-bink-2-video) · [Improved audio](#improved-audio)

Close FH6 before applying changes. To make a large selection, set the car groups and finishes first, then press **APPLY** once. Full Suite can write up to four new car files at a time. It checks replacements individually and keeps temporary data for undo. Leave free space for that copy until the operation finishes.

If Windows blocks a file, close the app using it. Check the result for a **Vehicle restore** folder before trying again. VHO keeps earlier car files there when another file occupies their destination. The examples below still need in-game checks.

<a name="custom"></a>

## Car options

**Testing a ZIP in experimental Full Suite 1136** requires one compatible car. Turn on **HUD → Vehicle customization**, then select **CARS → Custom car → Browse**. Check the detected car and file count before pressing **APPLY**. To switch cars, uncheck **Custom car** and press **APPLY** first. A matching archive structure cannot guarantee that a third-party model will display correctly.

In Full Suite, turn on **HUD → Vehicle customization** to show the **CARS** tab. Open **CARS → Set up one car** and type a make, model or year. Choose a result to see its options. Use **Back to the list** to pick another car. For a group, choose a feature from the main list. Review the supported cars, then press **APPLY**. Turning off Vehicle customization hides **CARS** and removes those changes on the next Apply.

![Full Suite CARS tab with the search box and group options for lights, grilles, badges and more](images/1134/cars.png)

| Option | What it changes |
| --- | --- |
| **Smoked lights** | Darker tail lights, front lights, lenses and side markers |
| **Tint strength** | A slider from 40% to 100% for how dark the smoked lights are. It starts at 85% |
| **Light surrounds and bulbs** | Black surrounds and reflectors, bulbs 15% brighter, or both, on 666 cars |
| **Dark interiors** | Silver trim in matte black on 640 cars |
| **Full black interior** | Black seats, doors, dash, carpet and steering wheel on 687 cars |
| **Reworked dashboards** | White, OLED-style dials on 55 cars, and a white LCD for the 1995 Corvette ZR-1 |
| **Chrome blackout** | Black bumper, door, hood and window trim on 490 cars |
| **Black grilles** | 230 cars |
| **Black door handles and tow hooks** | 384 cars |
| **Badges** | Black, white, silver or gold on 638 variants. Show all of them, only the maker's logo, or none |
| **Gold badges on the '87 Skyline GTS-R** | Gold in place of black, on this car only |
| **Painted panel instead of the plate holder** | The rear of the 1987 Skyline GTS-R, so vinyls reach across it |
| **Exhaust pipes** | 389 cars. Stock size, 25% wider or 50% wider, in the stock finish, flat black, gloss black or burnt titanium |

The numbers include traffic versions. Open **Supported cars** under an option to see its list. Full Suite also offers Wet Look tires, sharper wheels at speed and retimed backfires.

**Updating from 6.0?** Use Full Suite and check **Vehicle customization** before you apply. If an option says **Earlier selection kept**, check it to include every supported car, then press **APPLY**.

On the 1974 Mazda 808 wagon, **Badges** controls the grille and the trim above the plate. To darken both, select black badges. On the Mercedes-Benz 190E the grille also follows **Badges**. BMW and Subaru logos are darkened less, so you can still read them. Brightness still needs an in-game check. Compare your lights in daylight and at dusk.

### Fairlady Z 432

Look at the bumper and the trim around the tail lights. The two photos show the same car from different angles.

<p align="center"><img src="images/shots/04-fairlady-black-trim.jpg" width="49%" alt="Green Fairlady Z 432 with black trim around the rear lights and bumper"> <img src="images/shots/09-fairlady-chrome-trim.jpg" width="49%" alt="The same Fairlady Z 432 with chrome around the rear lights and bumper"></p>
<p align="center"><em>After · Black trim / Before · Chrome trim</em></p>

## Media

Open **MEDIA** in Full Suite for pictures and videos. For sound, use **QOL** in either installer.

![Media tab with splash images, loader icon, pictures and videos](images/1134/media.png)

### Splash screen

Under **Startup Splash**, choose club artwork or browse for your own PNG, JPG or BMP up to 24 MB. Select a thumbnail to check the crop.

| Picture | Best size |
| --- | --- |
| Large Splash | 1920 × 1080 |
| Medium Splash | 620 × 300 |

**Use club image** resets that picture.

### Loader icon

Turn on **Loading Icon** for the club character. Uncheck it for the original FH6 animation.

For your own icon, use a transparent [Bink 2 loop](#make-a-bink-2-video) up to 24 MB. Mine is 624 × 624, two seconds at 30 frames a second.

### Loading pictures

Choose up to three pictures. They install with any HUD preset. They rotate every 12 seconds. PNG, JPG or BMP up to 24 MB each. 3840 × 2160 works well.

A loading video takes priority. Turn it off to see the pictures again.

With the VHO HUD on, leave loading pictures and video off to see the ViBunny ’71 Skyline guide. Set interface scale to 66% and move both safe zone sliders all the way left. The loading icon stays in the bottom left. Title screen prompts sit at the top left. The game and VHO versions stay at the bottom left.

### Menu video

Under **Main Menu Video**, choose a local 16:9 [Bink 2 video](#make-a-bink-2-video) for the start menu. It loops, so try to match the first and last frames.

### Loading video

Under **Loading Menu**, choose a separate `.bk2` for loading screens. Large files can slow down loading.

VHO can also offer recognized HD and 4K video pairs if both files are already on your PC. The download includes no music or video pack.

## Make a Bink 2 video

The game only plays Bink 2 files (`.bk2`).

1. Get RAD Video Tools from [radgametools.com](https://www.radgametools.com/bnkdown.htm).
2. Open it, select your video and choose **Bink it!**
3. For a loader icon with a see-through background, include the alpha plane.
4. Press **Bink**. You get a `.bk2` file next to your video.
5. In VHO, choose **Browse…** and pick it.

If VHO says the file isn't a finished Bink 2 video, it was still being written or it's the older `.bik` type.

## Improved audio

Both editions use your own compatible 2.0.1 pack. Download it separately.

**This pack includes a loader DLL (`wevtapi.dll`), and VHO copies it into the game folder.** Leave it off if you don’t want one.

1. Open **QOL → Improved audio**, press **Browse…** and pick the pack (.zip, .rar or .7z). It can be in any folder.
   You can also press **Open folder** and drop the pack there. VHO notices it by itself.
2. VHO checks the supported audio files and required loader components. It skips unrelated splash and interface files.
3. Close FH6, check **Improved audio** and press **APPLY**. To remove the files VHO installed, clear the box and apply again.

VHO remembers where the pack is, so you only pick it once.

If VHO detects a conflicting audio install, it leaves the existing files alone. Other VHO options work without an audio pack.
