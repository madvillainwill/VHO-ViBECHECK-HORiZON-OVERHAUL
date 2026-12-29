"""Bigger backfires: changes five numbers in the game's own car_exhaust_fire.pkfx. File size and everything else stay the same.
Usage: python bigfire.py <PopcornFX.zip> <out file>"""
import sys,struct,zipfile,hashlib
d=bytearray(zipfile.ZipFile(sys.argv[1]).read('particles/car/car_exhaust_fire.pkfx')); a=bytes(d)
assert len(d)==41726,'different game version'
EDIT=[(0x1dac+32*0,0.15,0.30,'reach, normal exhaust (m)'),(0x1dac+32*1,0.05,0.03,'seconds between puffs, normal'),
      (0x285c+32*0,0.40,0.60,'reach, bonnet exit (m)'),(0x285c+32*1,0.075,0.05,'seconds between puffs, bonnet'),
      (0x7e59+32*4,0.085,0.17,'flame size (m)')]
for o,old,new,what in EDIT:
    assert d[o:o+32]==struct.pack('<f',old)*8,(what,struct.unpack_from('<8f',d,o))
    d[o:o+32]=struct.pack('<f',new)*8; print('%-32s %g -> %g'%(what,old,new))
assert len(d)==len(a); print('bytes changed',sum(x!=y for x,y in zip(a,d)),'stock sha',hashlib.sha256(a).hexdigest()[:16],'new',hashlib.sha256(d).hexdigest()[:16])
open(sys.argv[2],'wb').write(d)
