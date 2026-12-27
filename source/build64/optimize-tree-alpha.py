import pathlib,sys,json,hashlib,zipfile,subprocess,lzma,concurrent.futures
ROOT=pathlib.Path('work/side-space').resolve();BASE=pathlib.Path('work/compression').resolve();sys.path[:0]=[str(BASE/'deps'),str(pathlib.Path('work/next-build/deps').resolve()),'D:/Modding/FH6/tools'];import numpy as np;from PIL import Image
from fh6check.textures import parse_swatchbin,build_header,check_swatchbin
exec('def ssim'+(BASE/'composite-score.py').read_text(encoding='utf-8-sig').split('def ssim',1)[1].split('for folder in sorted',1)[0])
tex=pathlib.Path('D:/Modding/FH6/work/review/minimap-sampling-study/texconv.exe');
def sha(d):return hashlib.sha256(d).hexdigest().upper()
def cover(a):return float((np.asarray(a)[:,:,3]>=128).mean())
def adjust(original,img):
 a=np.asarray(img).copy();al=a[:,:,3].astype(np.float32);weight=al*(255-al)/(127.5**2);target=cover(original.resize(img.size,Image.Resampling.LANCZOS));lo,hi=-28.,28.;
 for _ in range(15):
  mid=(lo+hi)/2;cur=float((np.clip(al+mid*weight,0,255)>=127.5).mean());
  if cur<target:lo=mid
  else:hi=mid
 v=round((lo+hi)/2,3);a[:,:,3]=np.rint(np.clip(al+v*weight,0,255)).astype(np.uint8);return Image.fromarray(a),v,target

def process(row):
 n=row['member'];sub=ROOT/'tree-resample'/n.replace('.','-');sub.mkdir(parents=True,exist_ok=True);original=Image.open(BASE/'adaptive'/n.replace('.','-')/'original.dds').convert('RGBA');w,h=original.size;nw,nh=w//2,h//2;with_base=dict(row);with_base['base_hash']=row['sha256'];with_base['base_bytes']=row['bytes'];with_base['side_profile']='unchanged';
 with zipfile.ZipFile(BASE/'adaptive/Custom/Textures.zip') as z:d=z.read(n)
 p=parse_swatchbin(d);assert p['format']==9 and p['mips']==1;dst=sub/'candidate';dst.mkdir(exist_ok=True);trials=[];oldsize=len(lzma.compress(d,preset=4));accepted=[]
 for flt in (Image.Resampling.LANCZOS,Image.Resampling.BICUBIC):
  img,v,target=adjust(original,original.resize((nw,nh),flt));source=sub/(flt.name.lower()+'.png');img.save(source);cmd=[str(tex),'-nologo','-y','-m','1','-f','BC7_UNORM','-dx10','-aw','2.0','-o',str(dst),str(source)];proc=subprocess.run(cmd,capture_output=True,text=True,timeout=180);assert proc.returncode==0,proc.stdout+proc.stderr
  dds=dst/(source.stem+'.dds');raw=dds.read_bytes();assert raw[:4]==b'DDS ' and raw[84:88]==b'DX10' and len(raw)==148+nw*nh;reenc=Image.open(dds).convert('RGBA');close=score(original,reenc,2048);normal=score(original,reenc,1024)
  trial={'filter':flt.name,'coverage_bias':v,'coverage_target':target,'close':close,'normal':normal};trials.append(trial)
  if close['ssim']>=.965 and normal['ssim']>=.985 and max(close['coverage_delta'],normal['coverage_delta'])<=.01 and normal['alpha_ssim']>=.95:
   candidate=build_header(nw,nh,p['depth'],p['slices'],p['mips'],p['kind'],p['flag'],p['format'],p['guid'])+raw[148:];assert not [e for e in check_swatchbin(candidate,d) if e[0]=='fail'];ls=len(lzma.compress(candidate,preset=4));trial['lzma_bytes']=ls;accepted.append((ls,candidate,trial))
  print(n,flt.name,'SSIM',round(close['ssim'],4),round(normal['ssim'],4),'coverage',round(close['coverage_delta'],4),round(normal['coverage_delta'],4),'alpha',round(normal['alpha_ssim'],4),flush=True)
 with_base['tree_trials']=trials
 if accepted:
  ls,cand,trial=min(accepted,key=lambda x:x[0]);with_base.update(side_profile='alpha-coverage-corrected adaptive BC7',sha256=sha(cand),bytes=len(cand),size=[nw,nh],close=trial['close'],normal=trial['normal'],lzma_before=oldsize,lzma_after=ls,lzma_saving=oldsize-ls);(sub/'accepted.pb').write_bytes(cand)
 return with_base

if __name__=='__main__':
 m=json.loads((BASE/'adaptive/adaptive-meta.json').read_text());rows=[r for r in m['quality'] if r['profile']=='original' and r['id']=='trees62'];out=[]
 with concurrent.futures.ProcessPoolExecutor(max_workers=2) as pool:
  for q in pool.map(process,rows):out.append(q);print(q['member'],q['side_profile'],round(q.get('lzma_saving',0)/1e6,2),'MB',flush=True)
 (ROOT/'tree-resample-meta.json').write_text(json.dumps(out,indent=2));print('TREE RESULT',sum(r['side_profile']!='unchanged' for r in out),sum(r.get('lzma_saving',0) for r in out),flush=True)
