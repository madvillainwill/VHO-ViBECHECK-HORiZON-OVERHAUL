# Changelog

The big changes, with pictures. For every change in a build, read its [release notes](https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases).

## Traffic is your call · Build 40

![Game tab with Weather Fix, No Traffic and ViBunny Kisses, each with its own checkbox](images/hud/game-b40.png)

No Traffic has its own switch under **Game** now. **Load VHO HUD** still turns it on. Uncheck it and the game's own traffic files are used again.

## Closer map · Build 39

![The minimap in Build 38 and, 25% closer, in Build 39](images/changelog/map-closer.jpg)

*Preview drawn over a real game screenshot.*

The driving map is 25% closer, and the car arrows should grow with it. Other drivers stay arrows with a heading until they are almost off the map, instead of turning into small edge pointers well inside it.

## Bigger HUD · Build 38

![Driving HUD over a game screenshot: convoy list and minimap on the left, compass at the top, car card and skill feed at the top right, radar and speedometer at the bottom right](images/hud/hud-b40.jpg)

*Preview: current sizes drawn over a real game screenshot.*

The car card, skill feed, convoy list and the GPS and FORZALINK rows are about a third bigger. The convoy list sits right on top of the map, with a free row for join notes. The map fades out softly toward the top right, and the car arrows are bigger too.

![The car card at speed with wind streaks, and at night with the headlights on](images/changelog/car-card.jpg)

*Rendered from the mod files.* Wind streaks run past your car as you speed up, and the card gets a night look with your headlights on.

## New Tree menu · Build 38

Options stay closed until you pick a category, and picking it again closes them. Left and right move between the two columns, names stay on one line, and Settings and the Creative Hub pages open on the left with the same frame. The pause map is now the same size as the driving map.

## Redrawn minimap · Builds 35 and 36

![Hakone and the roads around it before and after the redraw, in spring and winter](images/changelog/map-hakone.jpg)

The roads around 18 drift zones are redrawn for all four seasons: clean dark asphalt, red corners, bridges and dirt tracks, so the hairpins stay readable while you’re sideways.

![Six more drift zones before and after the redraw](images/changelog/map-drift-zones.jpg)

*Map art straight from the mod files.*

Tokyo North Quay, Daikoku, Ito Airfield and the Main Festival have their own hand-drawn landmarks.

![Ito Airfield runway and hangars with the four seasonal variants](images/hud/ito-airfield.png)

## Smoked tails and dark interiors

![Smoked tail lights on the 1999 Toyota Altezza](images/changelog/smoked-tails.jpg)

*In-game screenshot.* Smoked tail lights for eight cars, from the Altezza to the RX-8 R3.

![Dark dashboard in the 1997 Toyota Soarer](images/changelog/dark-interior.jpg)

*In-game screenshot, slightly brightened.* Dark interiors for six cars, including the 1997 Soarer. Factory wood trim stays.

## Start and loading screens · Build 37

The start menu is a small tree under your welcome line. Loading screens show ViBunny in the corner and calmer guide pictures, with no tips.

## Safer installs · Builds 33 to 39

- A game repair or update no longer blocks **Apply**.
- VHO keeps a second copy of your install record and original files. Build 39 checks every backup before it puts it back, so a damaged one never goes into the game.
- If a game update redraws part of the map, only those areas go back to the game’s own art. The rest of the HUD keeps working.
- Removing mods works even when another tool changed a file, and it cleans up empty folders.
