"""Denser exhaust vapor.   item_vapour81.py <src> <res>"""
import sys
from pathlib import Path
f=next(Path('work/b81/pops/vap/new').glob('*.swatchbin')); res=Path(sys.argv[2]); n='mod_flames76_'+f.name; (res/n).write_bytes(f.read_bytes())
t=res/'new-resources.tsv'; r=t.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in r else '\n'; line=n+'\tmod:flames76:mediapc/Particles/Textures/smoke/Swatches/'+f.name
if line not in r: t.write_bytes((r+('' if r.endswith('\n') else nl)+line+nl).encode('utf-8'))
print('vapour81: ok')
