"""Where the game lives, for every tool that reads stock files.

Set FH6_GAME_PATH to the folder that holds forzahorizon6.exe (the install's Content folder) or to the
install folder above it. Without it I look in the usual places on every drive: the Xbox app library a
drive's .GamingRoot file points at, one or two folders deep for a "...6\\Content" folder, and Steam's
steamapps\\common. If nothing turns up, the tool stops and says how to set the variable.

    import game_finder
    game_finder.content()              # ...\\Forza Horizon 6\\Content
    game_finder.media('UI.zip')        # ...\\Content\\media\\UI.zip
"""
import functools
import glob
import os
import string
import sys

ENV = 'FH6_GAME_PATH'
EXE = 'forzahorizon6.exe'


def _has_exe(p):
    return bool(p) and os.path.isfile(os.path.join(p, EXE))


def _from_env():
    for var in (ENV, 'FH6_GAME'):
        val = os.environ.get(var)
        if not val:
            continue
        for p in (val, os.path.join(val, 'Content')):
            if _has_exe(p):
                return os.path.abspath(p)
        sys.exit(f'{var} is set to {val!r}, but there is no {EXE} in it (or in its Content folder).')
    return None


def _auto_find():
    """Xbox app libraries and Steam folders on every drive (Windows only; elsewhere this finds nothing)."""
    if os.name != 'nt':
        return []
    pats = []
    for letter in string.ascii_uppercase:
        root = letter + ':' + os.sep
        if not os.path.isdir(root):
            continue
        try:
            with open(os.path.join(root, '.GamingRoot'), 'rb') as f:
                rel = f.read()[8:].decode('utf-16-le', 'ignore').strip('\0').strip()
            if rel:
                pats.append(os.path.join(root, rel, '*6', 'Content'))
        except OSError:
            pass
        pats += [os.path.join(root, '*', '*6', 'Content'), os.path.join(root, '*', '*', '*6', 'Content'),
                 os.path.join(root, '*', 'steamapps', 'common', '*6'),
                 os.path.join(root, 'Program Files*', 'Steam', 'steamapps', 'common', '*6')]
    found = set()
    for p in pats:
        for hit in glob.glob(p):
            if 'windowsapps' not in hit.lower() and _has_exe(hit):
                found.add(os.path.normpath(hit))
    return sorted(found)


@functools.lru_cache(None)
def content():
    p = _from_env()
    if p:
        return p
    found = _auto_find()
    if not found:
        sys.exit(f'Could not find Forza Horizon 6. Set {ENV} to the folder that holds {EXE}.')
    if len(found) > 1:
        print('Found more than one install, using the first:', *found, sep='\n  ', file=sys.stderr)
    return found[0]


def media(*parts):
    return os.path.join(content(), 'media', *parts)
