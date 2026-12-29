"""Build 77, package "bigfire": bigger backfires. Adds one changed effect file to the flames76 part, so it goes in and out with the VHO driving screen. Run after flames.
Usage: python item_bigfire.py <src folder> <res folder>"""
import sys
from pathlib import Path
f=Path(__file__).parent/'car_exhaust_fire.pkfx'; res=Path(sys.argv[2]); n='mod_flames76_car_exhaust_fire.pkfx'
t=res/'new-resources.tsv'; rows=t.read_bytes().decode('utf-8'); assert 'mod:flames76:' in rows,'run flames first'; nl='\r\n' if '\r\n' in rows else '\n'
if not rows.endswith(nl): rows+=nl
line=n+'\tmod:flames76:mediapc/PopcornFX/particles/car/car_exhaust_fire.pkfx'
if line not in rows: rows+=line+nl
A='if (AllowedVehicle(mod, file) || '; B=A+'(mod.Id == "huda" && mod.Src[file] == "flames76" && file == "mediapc/PopcornFX/particles/car/car_exhaust_fire.pkfx") || '
for ed in('Light','Full'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); c=p.read_bytes().decode('utf-8')
    if B not in c: assert c.count(A)==1,(ed,c.count(A)); p.write_bytes(c.replace(A,B).encode('utf-8')); print('allowed this one file:',ed)
(res/n).write_bytes(f.read_bytes()); t.write_bytes(rows.encode('utf-8')); print('effect file added:',f.stat().st_size)
