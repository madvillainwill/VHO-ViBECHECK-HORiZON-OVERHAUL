"""Build 76, package "flames": redrawn backfire flames, installed with the VHO driving screen next to the wheel blur and backfire timing change.
Four pictures that only the game's car backfire materials use. Usage: python item_flames.py <src folder> <res folder>"""
import sys
from pathlib import Path
NEW=Path(__file__).parent/'flames'; REL='mediapc/Particles/Textures/fire/Swatches/'
src,res=Path(sys.argv[1]),Path(sys.argv[2])
A='"atmosphere", "novignette", "darknights", "nomb", "fastmenus" };'; B='"atmosphere", "novignette", "darknights", "nomb", "fastmenus", "flames76" };'
for ed in('Light','Full'):
    p=src/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8')
    if 'flames76' in s: print('already patched:',ed); continue
    assert s.count('LookParts = new string[5] { '+A)==1; s=s.replace('LookParts = new string[5] { '+A,'LookParts = new string[6] { '+B)
    p.write_bytes(s.encode('utf-8')); print('patched:',p.name)
t=res/'new-resources.tsv'; rows=t.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in rows else '\n'; files=sorted(NEW.glob('*.swatchbin')); assert len(files)==4
if rows and not rows.endswith(nl): rows+=nl
for f in files:
    n='mod_flames76_'+f.name; (res/n).write_bytes(f.read_bytes()); line=n+'\tmod:flames76:'+REL+f.name
    if line not in rows: rows+=line+nl
t.write_bytes(rows.encode('utf-8')); print('pictures added:',len(files))
