import pathlib,sys,zipfile,json,hashlib,collections
R=pathlib.Path('work/side-space');B=pathlib.Path('work/compression');sys.path[:0]=[str(pathlib.Path('work/next-build/deps').resolve()),'D:/Modding/FH6/tools'];import numpy as np;import bc1
from fh6check.textures import parse_swatchbin,check_swatchbin
sha=lambda d:hashlib.sha256(d).hexdigest().upper();m=json.loads((R/'map-meta.json').read_text());t=json.loads((R/'final-texture-meta.json').read_text());count=0;protected=0;maxerr=0
with zipfile.ZipFile(B/'focus-native.zip') as native,zipfile.ZipFile(B/'adaptive/Custom/HD Map.zip') as old,zipfile.ZipFile(R/'candidate/Custom/HD Map.zip') as new:
 for row in m['rows']:
  prev=native.read(row['path']);p=parse_swatchbin(prev);assert sha(prev)==row['base_hash']; packed=new.read(row['member'])
  if row['profile']=='unchanged':assert packed==old.read(row['base_member']);protected+=row['hot'];continue
  assert row['member']==row['path'] and not row['hot'] and row['width']==1024 and len(packed)==len(prev) and sha(packed)==row['hash'];assert packed[:p['header_size']]==prev[:p['header_size']];assert not [e for e in check_swatchbin(packed,prev) if e[0]=='fail']
  a=bc1.decode_bc1(prev[p['header_size']:],1024,1024);b=bc1.decode_bc1(packed[p['header_size']:],1024,1024);maxerr=max(maxerr,int(np.max(np.abs(a.astype(np.int16)-b.astype(np.int16)))));assert maxerr<=12
  for x,y in ((a[:16],b[:16]),(a[-16:],b[-16:]),(a[:,:16],b[:,:16]),(a[:,-16:],b[:,-16:])):assert np.array_equal(x,y)
  count+=1
 assert len(new.namelist())==340 and protected==96 and count==145 and new.testzip() is None
with zipfile.ZipFile(B/'adaptive/Custom/Textures.zip') as old,zipfile.ZipFile(R/'candidate/Custom/Textures.zip') as new:
 assert new.testzip() is None and len(new.namelist())==95 and old.namelist()==new.namelist();protected_tex=[]
 for row in t['quality']:
  a=old.read(row['member']);b=new.read(row['member']);assert sha(a)==row['base_hash'] and sha(b)==row['sha256'] and len(b)==row['bytes'];assert not [e for e in check_swatchbin(b,a) if e[0]=='fail'];pa,pb=parse_swatchbin(a),parse_swatchbin(b);assert pa['guid']==pb['guid'] and pa['format']==pb['format']
  if row['id'] in ('cherry62','bark62') or row['member']=='036.pb':assert a==b;protected_tex.append(row['member'])
result={'map_records':340,'hot_native_tiles_exact':protected,'remote_tiles_changed':count,'remote_max_rgb_difference':maxerr,'all_16px_border_bands_exact':True,'seam_checks_inherited':448,'texture_records':95,'protected_cherry_texture_members':protected_tex,'texture_changes':t['new_changes'],'status':'PASS'};(R/'verification.json').write_text(json.dumps(result,indent=2));print(json.dumps(result,indent=2),flush=True)
