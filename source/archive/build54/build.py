"""Builds the VHO installer from source: Program.cs + the packed files of the build before it + changed pages.
Usage: python -I build.py <Program.cs> <unpacked folder> <build number> <out.exe> [folder with changed pages: <package>/mediapc/...]
The unpacked folder comes from unpack.py. Page labels and version numbers are moved to the new build number."""
import sys,os,re,struct,subprocess,shutil
src,pack,num,out=sys.argv[1:5]; pages=sys.argv[5] if len(sys.argv)>5 else None; old=str(int(num)-1) if len(sys.argv)<=6 else sys.argv[6]
W=os.path.dirname(os.path.abspath(out)); T=os.path.join(W,'pack-'+num); shutil.rmtree(T,ignore_errors=True); os.makedirs(T)
new={}
if pages:
    for d,_,fs in os.walk(pages):
        for f in fs: q=os.path.join(d,f); k,r=os.path.relpath(q,pages).replace('\\','/').split('/',1); pg=open(q,'rb').read(); new['mod:'+k+':'+r]=re.sub(rb'(v1\.0 \(beta\) build|VHO BUILD )4\d\b',lambda m:m[1]+old.encode(),pg) if f.endswith('.xaml') else pg   # the source pages carry the label of the build they came from
items=[]; used=set(); dropped=[]; labels=0; splash=0
for l in open(pack+'/list.tsv',encoding='utf-8'):
    i,fl,ln,h,name=l.rstrip('\n').split('\t'); d=open(f'{pack}/{i}.bin','rb').read()
    if not d and not name.startswith('mod:'): dropped.append(name); continue        # empty leftovers of the old patching
    if name in new: used.add(name); d=new[name]
    if name=='ver': assert d.count(old.encode())==1 or num==old,d; d=d.replace(old.encode(),num.encode())
    if name.startswith('mod:') and name.endswith('.xaml'):
        a='v1.0 (beta) build'; labels+=d.count((a+old).encode()); d=d.replace((a+old).encode(),(a+num).encode())
        splash+=d.count(('VHO BUILD '+old).encode()); d=d.replace(('VHO BUILD '+old).encode(),('VHO BUILD '+num).encode())
        assert set(re.findall(rb'(?:build|BUILD )(4\d|5\d)\b',d))<={num.encode()},(name,re.findall(rb'(?:build|BUILD )(4\d|5\d)\b',d))
    if name.startswith('mod:') and name.endswith('.xaml'): d=d.replace(('v1.0 (beta) build'+num).encode(),b'v5.3 (beta)').replace(('VHO BUILD '+num).encode(),b'VHO 5.3 BETA'); assert b'(beta) build' not in d and b'VHO BUILD' not in d,name   # public name
    items.append((name,d))
for n in sorted(set(new)-used): items.append((n,new[n])); print('added',n)
assert len({n for n,_ in items})==len(items)
rsp=[]; esc=lambda s:'"'+s+'"'
for i,(n,d) in enumerate(items):
    p=os.path.join(T,'%03d.bin'%i); open(p,'wb').write(d); assert ',' not in n and '"' not in n,n; rsp.append('/resource:%s,%s'%(esc(p.replace('\\','/')),esc(n)))
code=open(src,encoding='utf-8-sig').read(); n0=code.count('build'+old)+code.count('1.0.%s.0'%old); code=code.replace('build'+old,'build'+num).replace('1.0.%s.0'%old,'1.0.%s.0'%num); assert n0==9,n0
code=code.replace('v1.0 (beta) build'+num,'v5.3 (beta)').replace('1.0.%s.0'%num,'5.3.%s.0'%num); assert 'build'+num not in code
cs=os.path.join(T,'Program.cs'); open(cs,'w',encoding='utf-8-sig',newline='\n').write(code)
# icon and manifest exactly as before
g=open(pack+'/w32-14-32512-0.bin','rb').read(); cnt=struct.unpack_from('<H',g,4)[0]; hd=bytearray(g[:6]); body=b''; pos=6+16*cnt
for i in range(cnt):
    e=g[6+14*i:20+14*i]; idn=struct.unpack_from('<H',e,12)[0]; im=open(f'{pack}/w32-3-{idn}-0.bin','rb').read(); hd+=e[:12]+struct.pack('<I',pos+len(body)); body+=im
open(T+'/vho.ico','wb').write(bytes(hd)+body); shutil.copy(pack+'/w32-24-1-0.bin',T+'/app.manifest')
F='C:/Windows/Microsoft.NET/Framework64/v4.0.30319/'; refs=['WPF/PresentationFramework','WPF/PresentationCore','WPF/WindowsBase','WPF/UIAutomationTypes','WPF/UIAutomationProvider','System','System.Core','System.Xml','System.Xaml','System.IO.Compression','System.IO.Compression.FileSystem','System.Web.Extensions']
exe=os.path.join(T,'VHO-v5.3-beta.exe')
opt=['/nologo','/target:winexe','/optimize+','/platform:anycpu','/warn:0','/codepage:65001','/win32icon:'+esc(T+'/vho.ico'),'/win32manifest:'+esc(T+'/app.manifest'),'/out:'+esc(exe)]+['/r:'+esc(F+r+'.dll') for r in refs]+rsp
open(T+'/a.rsp','w',encoding='utf-8-sig').write('\n'.join(opt).replace('\\','/')+'\n'+esc(cs.replace('/','\\')))
r=subprocess.run([F+'csc.exe','/noconfig','@'+T+'/a.rsp'],capture_output=True,text=True); print(r.stdout[-3000:]+r.stderr[-500:])
if r.returncode: raise SystemExit('compile failed')
shutil.copy(exe,out); print('items',len(items),'| dropped leftovers',len(dropped),'| pages swapped',len(used),'| labels',labels,'| first-screen label',splash,'| code labels',n0,'| size',os.path.getsize(out))
