import pathlib,sys,zipfile,hashlib,json,lzma,collections,concurrent.futures
ROOT=pathlib.Path('work/side-space').resolve(); BASE=pathlib.Path('work/compression').resolve()
sys.path[:0]=[str(BASE/'deps'),str(pathlib.Path('work/next-build/deps').resolve()),'D:/Modding/FH6/tools']
import numpy as np
from PIL import Image
import bc1
from fh6check.textures import parse_swatchbin,check_swatchbin

def sha(d):return hashlib.sha256(d).hexdigest().upper()
def lz(d):return len(lzma.compress(d,preset=4))
def expand(payload):
 # Replicate the decoded 512px BC1 picture at 1024px, preserving its exact endpoint pairs.
 u=np.frombuffer(payload,dtype='<u4').reshape(128,128,2); e=u[:,:,0]; idx=((u[:,:,1,None]>>(2*np.arange(16,dtype=np.uint32)))&3).reshape(128,128,4,4)
 p=np.repeat(np.repeat(idx,2,axis=2),2,axis=3).reshape(128,128,2,4,2,4).transpose(0,2,1,4,3,5).reshape(256,256,16)
 out=np.empty((256,256,2),dtype='<u4');out[:,:,0]=np.repeat(np.repeat(e,2,0),2,1);out[:,:,1]=(p<<(2*np.arange(16,dtype=np.uint32))).sum(2).astype(np.uint32);return out

def process(row):
 path=row['path']; member=row['member'];result=dict(row);result['base_member']=member;result['base_hash']=row['hash'];result['profile']='unchanged'
 with zipfile.ZipFile(BASE/'adaptive/Custom/HD Map.zip') as pack:old_member=pack.read(member)
 if row['hot'] or row['width']!=1024 or not pathlib.PurePosixPath(path).stem.startswith('3-'):
  return result,old_member
 with zipfile.ZipFile(BASE/'focus-native.zip') as z:d=z.read(path)
 p=parse_swatchbin(d); assert p['width']==p['height']==1024 and p['mips']==1 and p['format']==0 and sha(d)==row['hash'];hdr=p['header_size'];old=np.frombuffer(d[hdr:],dtype='<u4').reshape(256,256,2);src=bc1.decode_bc1(d[hdr:],1024,1024)
 low=np.asarray(Image.fromarray(src).resize((512,512),Image.Resampling.BOX));new=expand(bc1.encode_bc1(low));dec=bc1.decode_bc1(new.tobytes(),1024,1024)
 error=np.abs(src.astype(np.int16)-dec.astype(np.int16)); block=error.reshape(128,8,128,8,3).transpose(0,2,1,3,4); mx=block.max((2,3,4)); rms=np.sqrt(np.mean(block.astype(np.float32)**2,(2,3,4)))
 # Keep roads, small landmarks, high-frequency edges and a 16px seam guard at the original detail.
 use=(mx<=12)&(rms<=4.0);use[:2,:]=False;use[-2:,:]=False;use[:,:2]=False;use[:,-2:]=False
 mask=np.repeat(np.repeat(use,2,0),2,1);arr=np.where(mask[:,:,None],new,old).astype('<u4');cand=d[:hdr]+arr.tobytes();assert len(cand)==len(d) and not [x for x in check_swatchbin(cand,d) if x[0]=='fail']
 actual=bc1.decode_bc1(cand[hdr:],1024,1024);diff=np.abs(src.astype(np.int16)-actual.astype(np.int16));assert diff.max()<=12
 for a,b in ((src[:16],actual[:16]),(src[-16:],actual[-16:]),(src[:,:16],actual[:,:16]),(src[:,-16:],actual[:,-16:])):assert np.array_equal(a,b)
 before=lz(old_member);after=lz(cand);saved=before-after
 result.update(candidate_blocks=int(use.sum()),rgb_rmse=float(np.sqrt(np.mean(diff.astype(np.float32)**2))),max_rgb=int(diff.max()),trial_before_lzma=before,trial_after_lzma=after,saving=saved)
 if saved>=20000 and after<=.93*before:
  result.update(profile='adaptive 512 detail within native 1024',member=path,hash=sha(cand));return result,cand
 return result,old_member

if __name__=='__main__':
 m=json.loads((BASE/'focus-map-meta.json').read_text());rows=m['rows']; target=ROOT/'candidate/Custom';target.mkdir(parents=True,exist_ok=True);records=[]
 with concurrent.futures.ProcessPoolExecutor(max_workers=3) as pool,zipfile.ZipFile(target/'HD Map.zip','w',zipfile.ZIP_STORED) as out:
  for r,d in pool.map(process,rows):
   records.append(r);out.writestr(zipfile.ZipInfo(r['member'],(2026,12,27,0,0,0)),d)
   if r['profile']!='unchanged':print(r['path'].split('/')[-2:],round(r['saving']/1e3),'KB',round(r['candidate_blocks']/16384*100,1),'% reduced',flush=True)
 with zipfile.ZipFile(target/'HD Map.zip') as z:assert z.testzip() is None and len(z.namelist())==340
 chosen=[r for r in records if r['profile']!='unchanged'];meta={'sha256':hashlib.file_digest((target/'HD Map.zip').open('rb'),'sha256').hexdigest().upper(),'bytes':(target/'HD Map.zip').stat().st_size,'rows':records,'accepted':len(chosen),'estimated_saving_bytes':sum(r['saving'] for r in chosen)};(ROOT/'map-meta.json').write_text(json.dumps(meta,indent=2));print('MAP RESULT',meta['accepted'],meta['estimated_saving_bytes'],meta['bytes'],meta['sha256'],flush=True)
