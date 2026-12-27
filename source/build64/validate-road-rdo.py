import pathlib,sys,zipfile,hashlib,json,lzma,concurrent.futures,io,importlib.util
ROOT=pathlib.Path('work/side-space').resolve();BASE=pathlib.Path('work/compression').resolve();sys.path[:0]=[str(BASE/'deps'),str(pathlib.Path('work/next-build/deps').resolve()),'D:/Modding/FH6/tools'];import numpy as np;from PIL import Image
from fh6check.textures import parse_swatchbin,check_swatchbin
from swatchbin import dds_header
exec('def ssim'+(BASE/'composite-score.py').read_text(encoding='utf-8-sig').split('def ssim',1)[1].split('for folder in sorted',1)[0])
spec=importlib.util.spec_from_file_location('bc7rdo',ROOT/'optimize-textures.py');mod=importlib.util.module_from_spec(spec);spec.loader.exec_module(mod)
def sha(x):return hashlib.sha256(x).hexdigest().upper()
def process(r):
 n=r['member'];with_base=dict(r);with_base['base_hash']=r['sha256'];with_base['base_bytes']=r['bytes'];with_base['side_profile']='unchanged';sub=ROOT/'road-candidates';sub.mkdir(exist_ok=True)
 with zipfile.ZipFile(BASE/'adaptive/Custom/Textures.zip') as z:d=z.read(n)
 p=parse_swatchbin(d);header=dds_header(p['width'],p['height'],b'DX10',98);original=Image.open(io.BytesIO(header+d[p['header_size']:])).convert('RGBA');old=len(lzma.compress(d,preset=4));trials=[]
 for cap in (10,8,5):
  candidate,stats=mod.optimize(d,cap);new=len(lzma.compress(candidate,preset=4));savings=old-new;trial={'cap':cap,'rdo':stats,'before':old,'after':new,'saving':savings};trials.append(trial)
  if new>.92*old or savings<500000: continue
  im=Image.open(io.BytesIO(header+candidate[p['header_size']:])).convert('RGBA');native=score(original,im,max(original.size));close=score(original,im,2048);normal=score(original,im,1024);trial.update(native=native,close=close,normal=normal)
  print(n,'cap',cap,'native',round(native['ssim'],4),'close',round(close['ssim'],4),'normal',round(normal['ssim'],4),'saving',round(savings/1e6,2),'MB',flush=True)
  if native['ssim']>=.95 and close['ssim']>=.97 and normal['ssim']>=.985 and stats['rgb_rmse']<=5.2:
   assert len(candidate)==len(d) and not [x for x in check_swatchbin(candidate,d) if x[0]=='fail'];with_base.update(side_profile='bounded BC7 recompression, full-size road',sha256=sha(candidate),rdo=stats,lzma_before=old,lzma_after=new,lzma_saving=savings,native=native,close=close,normal=normal);(sub/n).write_bytes(candidate);break
 with_base['road_trials']=trials;return with_base
if __name__=='__main__':
 m=json.loads((BASE/'adaptive/adaptive-meta.json').read_text());rows=[r for r in m['quality'] if r['member'].endswith('.pb') and 22<=int(r['member'].split('.')[0])<=35];out=[]
 with concurrent.futures.ProcessPoolExecutor(max_workers=3) as pool:
  for r in pool.map(process,rows):out.append(r);print(r['member'],r['side_profile'],round(r.get('lzma_saving',0)/1e6,2),'MB',flush=True)
 (ROOT/'road-meta.json').write_text(json.dumps(out,indent=2));print('ROAD RESULT',sum(r['side_profile']!='unchanged' for r in out),sum(r.get('lzma_saving',0) for r in out),flush=True)
