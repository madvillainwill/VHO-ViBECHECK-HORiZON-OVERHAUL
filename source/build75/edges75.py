"""Edge arrows appear exactly where the zoomed minimap picture ends (28 Dec review, payload finding 1).
Build 74 divided the game's own distances by the zoom (0.85 -> 0.6538, 0.93 -> 0.7154), so a marker got its edge arrow while its icon was
still inside the picture, and the distance sat far below the ring the arrow is drawn on. Now every group uses 1/1.3 = 0.7692:
the arrow starts when the icon leaves the picture. The Vanilla HUD keeps the game's numbers (its own copy, unchanged).
Usage: edges75.py <resource folder>"""
import re,sys
from pathlib import Path
import xml.dom.minidom as X
ZOOM=1.3; FN='mod_mapicons_mediapc_UI_MapProfiles_MapIncludes_MapIncludeHUDAnchoredItems.xml'
def main(folder):
    p=Path(folder)/FN; t=p.read_bytes().decode('utf-8')
    n,k=re.subn(r'(<TransformViewClip\s+radius=")([0-9.]+)(")',lambda m:m[1]+'%.4f'%(1/ZOOM)+m[3],t); assert k==8,k
    assert re.findall('ViewClamp[^>]*>',n)==re.findall('ViewClamp[^>]*>',t); X.parseString(n.encode('utf-8')); p.write_bytes(n.encode('utf-8'))
    print('ok',k,'clip radii',sorted(set(re.findall(r'ViewClip\s+radius="([0-9.]+)"',n))),'rings',sorted(set(re.findall(r'ViewClamp\s+radius="([0-9.]+)"',n))))
if __name__=='__main__': main(sys.argv[1])
