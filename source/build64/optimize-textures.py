import pathlib,sys,json,hashlib,zipfile,lzma,concurrent.futures
ROOT=pathlib.Path('work/side-space').resolve();BASE=pathlib.Path('work/compression').resolve();sys.path[:0]=[str(BASE/'deps'),str(pathlib.Path('work/next-build/deps').resolve()),'D:/Modding/FH6/tools'];import numpy as np
import bc7
from fh6check.textures import parse_swatchbin,check_swatchbin
W={2:np.array([0,21,43,64],dtype=np.int16),3:np.array([0,9,18,27,37,46,55,64],dtype=np.int16),4:np.array([0,4,9,13,17,21,26,30,34,38,43,47,51,55,60,64],dtype=np.int16)}

def sha(d):return hashlib.sha256(d).hexdigest().upper()
def get(v,pos,n):
 j,k=divmod(pos,64); x=v[:,j]>>k
 if k+n>64:x|=v[:,j+1]<<(64-k)
 return (x&((1<<n)-1)).astype(np.int16)
def put(v,pos,n,x):
 j,k=divmod(pos,64);n0=min(n,64-k);mask=np.uint64(((1<<n0)-1)<<k);x=np.asarray(x,dtype=np.uint64);v[:,j]=(v[:,j]&~mask)|((x&((1<<n0)-1))<<k)
 if n0<n:
  mask=np.uint64((1<<(n-n0))-1);v[:,j+1]=(v[:,j+1]&~mask)|((x>>n0)&mask)
def read_idx(v,p,n):return np.stack([get(v,p,n-1)]+[get(v,p+n-1+(i-1)*n,n) for i in range(1,16)],1)
def write_idx(v,p,n,vv):
 put(v,p,n-1,vv[:,0]);
 for i in range(1,16):put(v,p+n-1+(i-1)*n,n,vv[:,i])
def unpack(v,m):
 if m==6:
  bits=[7]*4;offsets=[7+7*i for i in range(8)];pbits=np.stack([get(v,63,1),get(v,64,1)],1);rot=np.zeros(len(v),dtype=np.int16);sel=np.zeros(len(v),dtype=np.int16);seq=[(65,4)]
 else:
  rot=get(v,m+1,2);sel=get(v,7,1) if m==4 else np.zeros(len(v),dtype=np.int16);bits=[5,5,5,6] if m==4 else [7,7,7,8];offsets=[];p=8
  for n in bits:
   offsets+=[p,p+n];p+=2*n
  seq=[(p,2),(p+31,3 if m==4 else 2)];pbits=None
 e=np.stack([get(v,o,bits[i//2]) for i,o in enumerate(offsets)],1).reshape(-1,4,2)
 return e,bits,offsets,[read_idx(v,p,n) for p,n in seq],seq,pbits,rot,sel

def decode(e,bits,idx,seq,pbits,rot,sel):
 if pbits is not None:ec=e*2+pbits[:,None,:]
 else:
  ec=np.empty_like(e)
  for j,n in enumerate(bits):ec[:,j]=((e[:,j]<<(8-n))|(e[:,j]>>(2*n-8))) if n<8 else e[:,j]
 w=[W[n][i] for i,(_,n) in zip(idx,seq)]
 if len(w)==1:wc=wa=w[0]
 else:wc=np.where(sel[:,None]==1,w[1],w[0]);wa=np.where(sel[:,None]==1,w[0],w[1])
 weight=np.stack([wc,wc,wc,wa],1);x=((ec[:,:,0,None]*(64-weight)+ec[:,:,1,None]*weight+32)>>6)
 for r in (1,2,3):
  mask=rot==r; c=x[mask,r-1].copy();x[mask,r-1]=x[mask,3];x[mask,3]=c
 return x

def simpler(idx,n,strength):
 if strength==0:return idx.copy()
 if strength>=2**n:return np.zeros_like(idx)
 choices=np.array([*range(0,2**n,strength),2**n-1],dtype=np.int16); ret=choices[np.abs(choices[None,:]-idx[:,:,None]).argmin(2)];anchor=choices[choices<2**(n-1)];ret[:,0]=anchor[np.abs(anchor[None,:]-idx[:,0,None]).argmin(1)];return ret

def optimize(data,cap):
 h=int.from_bytes(data[8:12],'little');a=np.frombuffer(data[h:],dtype='<u8').reshape(-1,2).copy();stats={'changed':0,'rgb_sse':0,'pixels':len(a)*16,'max_rgb':0,'mode_counts':{}}
 for m in (4,5,6):
  ids=np.flatnonzero((a[:,0]&((1<<(m+1))-1))==(1<<m));stats['mode_counts'][str(m)]=len(ids)
  for start in range(0,len(ids),40000):
   pick=ids[start:start+40000];v=a[pick];e,bits,offsets,idx,seq,pbits,rot,sel=unpack(v,m);original=decode(e,bits,idx,seq,pbits,rot,sel);apa=np.where(rot==0,3,rot-1);q=e.copy();
   # Coarser endpoint values preserve the actual alpha endpoint even in rotated blocks.
   for j,n in enumerate(bits):
    step=4 if n>=7 else 2;qt=np.minimum(((e[:,j]+step//2)//step)*step,(2**n-1)//step*step);mask=apa!=j;q[mask,j]=qt[mask]
   output_e=e.copy();output_idx=[x.copy() for x in idx];chosen=np.zeros(len(pick),dtype=bool)
   is_variable=e[np.arange(len(e)),apa,0]!=e[np.arange(len(e)),apa,1]
   alpha_stream=np.where(apa==3,1-sel,sel) if len(idx)==2 else np.zeros(len(e),dtype=np.int16)
   # Test coarse indices and gradually relax. Retain exact alpha and use only bounded re-encodings.
   for use_q,strength in [(True,16),(True,8),(True,4),(True,2),(True,0),(False,16),(False,8),(False,4),(False,2)]:
    todo=np.flatnonzero(~chosen)
    if len(todo)==0:break
    en=(q if use_q else e)[todo];ix=[]
    for k,((_,n),source) in enumerate(zip(seq,idx)):
     x=simpler(source[todo],n,strength);guard=(alpha_stream[todo]==k)&is_variable[todo];x[guard]=source[todo][guard];ix.append(x)
    dec=decode(en,bits,ix,seq,None if pbits is None else pbits[todo],rot[todo],sel[todo]);delta=dec-original[todo];okay=(np.max(np.abs(delta[:,:3]),axis=(1,2))<=cap)&np.all(delta[:,3]==0,axis=1);good=todo[okay];chosen[good]=True;output_e[good]=en[okay]
    for k in range(len(ix)):output_idx[k][good]=ix[k][okay]
   out=decode(output_e,bits,output_idx,seq,pbits,rot,sel);diff=out-original;assert np.all(diff[:,3]==0) and np.max(np.abs(diff[:,:3]))<=cap;stats['rgb_sse']+=int(np.square(diff[:,:3].astype(np.int32)).sum());stats['max_rgb']=max(stats['max_rgb'],int(np.max(np.abs(diff[:,:3]))))
   result=v.copy();
   for j,o in enumerate(offsets):put(result,o,bits[j//2],output_e.reshape(-1,8)[:,j])
   for (p,n),out_i in zip(seq,output_idx):write_idx(result,p,n,out_i)
   # Independent reference decoder tests a deterministic sample of all changed modes per batch.
   changes=np.flatnonzero(np.any(result!=v,axis=1));stats['changed']+=len(changes)
   for i in changes[::max(1,len(changes)//8)][:8]:
    x=bc7.decode_block(v[i].tobytes());y=bc7.decode_block(result[i].tobytes());dif=np.abs(x.astype(np.int16)-y.astype(np.int16));assert np.all(dif[:,:,3]==0) and dif[:,:,:3].max()<=cap
   a[pick]=result
 stats['rgb_rmse']=(stats['rgb_sse']/(stats['pixels']*3))**.5;return data[:h]+a.tobytes(),stats

def process(row):
 n=row['member'];with_base=dict(row);with_base['base_hash']=row['sha256'];with_base['base_bytes']=row['bytes'];with_base['side_profile']='unchanged'
 with zipfile.ZipFile(BASE/'adaptive/Custom/Textures.zip') as z:d=z.read(n)
 assert sha(d)==row['sha256']
 # Approved blossoms, bark, particles, and already-selected adaptive assets stay byte-identical.
 road=n.endswith('.pb') and 22<=int(n.split('.')[0])<=35 and row['id']=='existing';tree=row['id'] in ('trees62','grass62') and row['profile']=='original';
 if not (road or tree):return with_base,d
 cap=10 if road else 8;candidate,stats=optimize(d,cap);old=len(lzma.compress(d,preset=4));new=len(lzma.compress(candidate,preset=4));saving=old-new;with_base.update(rdo=stats,lzma_before=old,lzma_after=new,lzma_saving=saving)
 if saving>=500000 and new<=.92*old and stats['rgb_rmse']<=3.2:
  assert len(candidate)==len(d) and candidate[:int.from_bytes(d[8:12],'little')]==d[:int.from_bytes(d[8:12],'little')];assert not [x for x in check_swatchbin(candidate,d) if x[0]=='fail'];with_base.update(side_profile='bounded BC7 recompression',sha256=sha(candidate));d=candidate
 return with_base,d

if __name__=='__main__':
 m=json.loads((BASE/'adaptive/adaptive-meta.json').read_text());target=ROOT/'candidate/Custom';target.mkdir(parents=True,exist_ok=True);scratch=ROOT/'texture-members';scratch.mkdir(exist_ok=True);records=[]
 with concurrent.futures.ProcessPoolExecutor(max_workers=4) as pool:
  fs={pool.submit(process,r):r for r in m['quality']}; result={}
  for f in concurrent.futures.as_completed(fs):
   r,d=f.result();result[r['member']]=r;(scratch/r['member']).write_bytes(d)
   if 'rdo' in r: print(r['member'],r['side_profile'],'LZMA savings',round(r['lzma_saving']/1e6,2),'MB, RMSE',round(r['rdo']['rgb_rmse'],3),'max',r['rdo']['max_rgb'],flush=True)
 records=[result[r['member']] for r in m['quality']];
 with zipfile.ZipFile(target/'Textures.zip','w',zipfile.ZIP_STORED) as out:
  for r in records:out.writestr(zipfile.ZipInfo(r['member'],(2026,12,27,0,0,0)),(scratch/r['member']).read_bytes())
 with zipfile.ZipFile(target/'Textures.zip') as z:assert z.testzip() is None and len(z.namelist())==95
 chosen=[r for r in records if r['side_profile']!='unchanged'];q={'quality':records,'sha256':hashlib.file_digest((target/'Textures.zip').open('rb'),'sha256').hexdigest().upper(),'bytes':(target/'Textures.zip').stat().st_size,'accepted':len(chosen),'estimated_saving_bytes':sum(r['lzma_saving'] for r in chosen)};(ROOT/'texture-meta-rdo.json').write_text(json.dumps(q,indent=2));print('TEXTURE RDO RESULT',q['accepted'],q['estimated_saving_bytes'],q['sha256'],flush=True)
