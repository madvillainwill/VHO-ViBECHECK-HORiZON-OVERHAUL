"""Map coordinates in one place: world metres <-> map texels <-> tile names, and the drift-zone route table.

The game's own numbers (MapIncludeSharedResources.xml): background_size 22035 m, background_offset x -12548, z -11281.
North is up: x grows to the right, z grows to the top. For a level with N x N tiles of 1024 texels
(level 3: N = 8, 2.69 m/texel; level 4: N = 16, 1.345 m/texel):

    texel_x = (x + 12548) / 22035 * N * 1024          col = texel_x // 1024
    texel_y = (10754 - z) / 22035 * N * 1024          row = texel_y // 1024
    file    = <level>-<row>-<col>.swatchbin

Checked two ways: route 11009 (the Shimanoyama pit circuit) falls wholly inside tile 4-6-7 only with north up, and the
public map pins land on the tiles their art was registered to (festival 4-8-7, docks rows 11-12).

python -I tools/map_coords.py world <x> <z> [level]        -> texel and tile
python -I tools/map_coords.py tile <level-row-col>         -> the tile's world box
python -I tools/map_coords.py drift <world-pins.json> [out.json]   -> route IDs near each named drift pin
"""
import json
import math
import os
import sys

SIZE, OX, TOP_Z = 22035.0, -12548.0, 10754.0
ROUTES = r'media\stripped\gs\brio\routeassettransforms.txt'      # x,y,z:routeID per line, under the game's Content folder


def tiles(level):
    return 8 * 2 ** (level - 3)


def to_texel(x, z, level=4):
    n = tiles(level) * 1024
    return (x - OX) / SIZE * n, (TOP_Z - z) / SIZE * n


def to_world(tx, ty, level=4):
    n = tiles(level) * 1024
    return OX + tx / n * SIZE, TOP_Z - ty / n * SIZE


def tile_of(x, z, level=4):
    tx, ty = to_texel(x, z, level)
    return f'{level}-{int(ty // 1024)}-{int(tx // 1024)}'


def tile_box(name):
    level, row, col = (int(v) for v in name.split('-'))
    x0, z1 = to_world(col * 1024, row * 1024, level)
    x1, z0 = to_world((col + 1) * 1024, (row + 1) * 1024, level)
    return x0, x1, z0, z1


def game_root():
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    import game_finder   # FH6_GAME_PATH, else it looks for the install itself
    return game_finder.content()


def load_routes():
    routes = {}
    with open(os.path.join(game_root(), ROUTES), encoding='utf-8', errors='replace') as f:
        for line in f:
            try:
                xyz, rid = line.rsplit(':', 1)
                x, _, z = (float(v) for v in xyz.split(','))
            except ValueError:
                continue
            if abs(x) > 20000 or abs(z) > 20000:      # parked far outside the map
                continue
            routes.setdefault(rid.strip(), []).append((x, z))
    return routes


def drift(pins_path, out=None):
    pins = [p for p in json.load(open(pins_path, encoding='utf-8'))['pins'] if 'drift' in (p.get('cat', '') + p.get('name', '')).lower()]
    routes = load_routes()
    rows = []
    for p in pins:
        best = []
        for rid, pts in routes.items():
            d, i = min((math.hypot(x - p['x'], z - p['z']), k) for k, (x, z) in enumerate(pts))
            if d <= 150:
                xs, zs = [a for a, _ in pts], [b for _, b in pts]
                best.append({'route': rid, 'nearest_m': round(d, 1), 'points': len(pts),
                             'bbox_world': [round(min(xs)), round(max(xs)), round(min(zs)), round(max(zs))],
                             'span_m': round(math.hypot(max(xs) - min(xs), max(zs) - min(zs))),
                             'tiles_l4': sorted({tile_of(x, z) for x, z in pts[::25]})})
        best.sort(key=lambda r: (r['span_m'] > 4000, r['nearest_m']))
        rows.append({'name': p['name'], 'cat': p.get('cat'), 'x': p['x'], 'z': p['z'], 'tile_l4': tile_of(p['x'], p['z']), 'routes': best[:4]})
        top = best[0] if best else None
        print(f"{p['name'][:34]:34} {tile_of(p['x'], p['z']):8} " + (f"route {top['route']:12} {top['nearest_m']:6} m  span {top['span_m']:5} m  tiles {','.join(top['tiles_l4'])}" if top else 'no route within 150 m'))
    if out:
        json.dump(rows, open(out, 'w', encoding='utf-8'), indent=1)
        print('written', out)


def main():
    a = sys.argv[1:]
    if not a:
        raise SystemExit(__doc__)
    if a[0] == 'world':
        level = int(a[3]) if len(a) > 3 else 4
        tx, ty = to_texel(float(a[1]), float(a[2]), level)
        print(f'texel {tx:.1f}, {ty:.1f}  tile {tile_of(float(a[1]), float(a[2]), level)}  in-tile {tx % 1024:.1f}, {ty % 1024:.1f}')
    elif a[0] == 'tile':
        x0, x1, z0, z1 = tile_box(a[1])
        print(f'{a[1]}: x {x0:.1f}..{x1:.1f}  z {z0:.1f}..{z1:.1f}')
    elif a[0] == 'drift':
        drift(a[1], a[2] if len(a) > 2 else None)
    else:
        raise SystemExit(__doc__)


if __name__ == '__main__':
    main()
