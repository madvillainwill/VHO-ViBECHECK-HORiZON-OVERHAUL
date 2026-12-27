"""Every packed item of a VHO exe to numbered files plus list.tsv (number, name). Also icon and manifest. Usage: python -I unpack.py <exe> <out>"""
import struct,sys,os,hashlib
p,out=sys.argv[1:3]; b=open(p,'rb').read(); os.makedirs(out,exist_ok=True)
u16=lambda o:struct.unpack_from('<H',b,o)[0]; u32=lambda o:struct.unpack_from('<I',b,o)[0]
src=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','tools2','resdump.py'),encoding='utf-8').read()
a=src.index("pe=u32(0x3c)"); z=src.index("rows=p+sum"); g=dict(globals()); exec(src[a:z],g)
pe,off,p2,R,W,S,heap,res,cli=(g[k] for k in('pe','off','p','R','W','S','heap','res','cli'))
rows=p2+sum(W[i]*R[i] for i in range(40) if i in R); so=heap['#Strings'][0]; L=[]
for k in range(R[40]):
    q=rows+k*W[40]; o=u32(q); ni=u32(q+8) if S==4 else u16(q+8); fl=u32(q+4); e=b.index(0,so+ni); name=b[so+ni:e].decode(); ln=u32(res+o); L.append((name,fl,b[res+o+4:res+o+4+ln]))
with open(out+'/list.tsv','w',encoding='utf-8',newline='\n') as f:
    for i,(n,fl,d) in enumerate(L): open(f'{out}/{i:03d}.bin','wb').write(d); f.write(f'{i:03d}\t{fl}\t{len(d)}\t{hashlib.sha256(d).hexdigest()[:16]}\t{n}\n')
print(len(L),'items; flags',{x[1] for x in L},'; machine',hex(u16(pe+4)),'magic',hex(u16(pe+24)),'subsystem',u16(pe+24+68),'dllchar',hex(u16(pe+24+70)),'corflags',u32(cli+16),'filealign',u32(pe+24+36))
rr=off(u32(pe+24+96+16)); 
def walk(o,path):
    n=u16(rr+o+12)+u16(rr+o+14)
    for i in range(n):
        idn,ofs=u32(rr+o+16+8*i),u32(rr+o+20+8*i)
        if ofs>>31: walk(ofs&0x7fffffff,path+[idn])
        else:
            rv,sz=u32(rr+ofs),u32(rr+ofs+4); d=b[off(rv):off(rv)+sz]; print('win32',path+[idn],sz); open(out+'/w32-%s.bin'%'-'.join(map(str,path+[idn])),'wb').write(d)
walk(0,[])
