"""Map tiles: add (or strip) a chain of smaller copies, so a zoomed-out map doesn't shimmer.

The game's map tiles ship as one 1024 x 1024 picture each, nothing smaller. When the minimap zooms out (estates
do it by themselves) or tilts away toward the horizon, several texels land on one screen pixel and the picture
sparkles as you move. The texture format has room for a chain of half-size copies; this writes the full chain
(512, 256 ... 1) after the main picture. The main picture's bytes are not touched.

The map renderer does sample them (trilinear): a --tint tile shows the colours of levels 1 and 2 as the world
map zooms out, so this is worth running on any custom tile set.

python -I tools/map_mipmaker.py <folder> [--only 4-*.swatchbin] [--strip] [--check] [--tint]

--tint washes each smaller level in its own colour (red, green, blue, yellow): the proof tile. Strip first to redo one.
"""
import fnmatch
import os
import sys
import time

import numpy as np

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), 'checks'))
import bc1  # noqa: E402
import textures as T  # noqa: E402

BC1 = 0


TINTS = [(255, 40, 40), (40, 255, 40), (60, 90, 255), (255, 230, 0)]    # level 1 red, 2 green, 3 blue, 4+ yellow


def chain(top, tint=False):
    """Top picture (HxWx3 uint8) -> list of BC1 payloads for every smaller level down to 1 x 1.

    tint: wash each smaller level in its own colour. A tile built that way turns red, then green, then blue as
    the map zooms out if (and only if) the game really samples the smaller levels."""
    out = []
    img = top.astype(np.float32)
    while img.shape[0] > 1 or img.shape[1] > 1:
        h, w = max(1, img.shape[0] // 2), max(1, img.shape[1] // 2)
        img = img[:h * 2, :w * 2].reshape(h, 2, w, 2, 3).mean(axis=(1, 3))
        shown = img
        if tint:
            shown = 0.35 * img + 0.65 * np.array(TINTS[min(len(out), len(TINTS) - 1)], dtype=np.float32)
        small = np.clip(shown + 0.5, 0, 255).astype(np.uint8)
        if h < 4 or w < 4:                       # a block is 4 x 4: fill it by repeating the few pixels there are
            small = np.repeat(np.repeat(small, -(-4 // h), axis=0), -(-4 // w), axis=1)[:4, :4]
        out.append(bytes(bc1.encode_bc1(small)))
    return out


def with_mips(data, tint=False):
    p = T.parse_swatchbin(data)
    if p['format'] != BC1 or p['slices'] != 1 or p['depth'] != 1:
        raise ValueError('not a plain BC1 tile')
    hdr = p['header_size']
    top_bytes = T.mip_bytes(p['width'], p['height'], 0, BC1)
    top = data[hdr:hdr + top_bytes]
    levels = chain(bc1.decode_bc1(top, p['width'], p['height']), tint)
    mips = 1 + len(levels)
    new_hdr = T.build_header(p['width'], p['height'], 1, 1, mips, p['kind'], p['flag'], BC1, p['guid'])
    _, sizes, total = T.expected_sizes(p['width'], p['height'], 1, 1, mips, BC1)
    if [len(b) for b in levels] != sizes[1:]:
        raise ValueError('mip sizes do not match the format')
    out = new_hdr + top + b''.join(levels)
    if len(out) != len(new_hdr) + total:
        raise ValueError('size mismatch')
    return out


def without_mips(data):
    p = T.parse_swatchbin(data)
    hdr = p['header_size']
    top = data[hdr:hdr + T.mip_bytes(p['width'], p['height'], 0, p['format'])]
    return T.build_header(p['width'], p['height'], p['depth'], p['slices'], 1, p['kind'], p['flag'], p['format'], p['guid']) + top


def main():
    args = [a for a in sys.argv[1:] if not a.startswith('--')]
    if not args:
        raise SystemExit(__doc__)
    folder = args[0]
    only = sys.argv[sys.argv.index('--only') + 1] if '--only' in sys.argv else '*.swatchbin'
    if '--only' in sys.argv:
        args = [a for a in args if a != only]
    strip, check = '--strip' in sys.argv, '--check' in sys.argv
    names = sorted(n for n in os.listdir(folder) if fnmatch.fnmatch(n, only) and n.lower().endswith('.swatchbin'))
    done = skipped = 0
    t0 = time.time()
    for i, n in enumerate(names):
        path = os.path.join(folder, n)
        data = open(path, 'rb').read()
        mips = T.parse_swatchbin(data)['mips']
        if (mips == 1) == strip:
            skipped += 1
            continue
        new = without_mips(data) if strip else with_mips(data, '--tint' in sys.argv)
        if not check:
            tmp = path + '.tmp'
            with open(tmp, 'wb') as f:
                f.write(new)
            os.replace(tmp, path)
        done += 1
        if done % 32 == 0:
            print(f'  {i + 1}/{len(names)}  {time.time() - t0:.0f} s', flush=True)
    print(f'{"stripped" if strip else "mipped"} {done} tile(s), {skipped} already there, {time.time() - t0:.0f} s'
          + (' (check only)' if check else ''))


if __name__ == '__main__':
    main()
