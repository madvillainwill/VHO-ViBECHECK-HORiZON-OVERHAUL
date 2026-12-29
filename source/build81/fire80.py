"""Backfires: blue start, smaller flame, tiny sparks, closer together.   item_fire80.py <src> <res>"""
import sys
from pathlib import Path
src,res=Path(sys.argv[1]),Path(sys.argv[2]); L=sorted(Path('work/b81/fire/new').iterdir()); assert len(L)==5
t=(res/'new-resources.tsv').read_text(encoding='utf-8')
for f in L:
    p=res/('mod_flames76_'+f.name); assert p.exists() and p.name in t and p.stat().st_size==f.stat().st_size,p.name; p.write_bytes(f.read_bytes())
A='BackfireMinRandTime=\\"50.000000\\" BackfireMaxRandTime=\\"200.000000\\"'; B='BackfireMinRandTime=\\"20.000000\\" BackfireMaxRandTime=\\"60.000000\\"'
for e in('Light','Full'):
    p=src/(e+'.6.0.cs'); s=p.read_bytes().decode('utf-8')
    if B not in s: assert s.count(A)==1,s.count(A); p.write_bytes(s.replace(A,B).encode('utf-8'))
print('fire80: ok')
