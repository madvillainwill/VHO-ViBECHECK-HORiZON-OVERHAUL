"""Pack the new chevron into the two map icon sheets. Only the arrow cell changes."""
import os,math,subprocess
from multiprocessing import Pool
os.chdir(os.path.dirname(os.path.abspath(__file__)))
import chevron69 as c, test68 as t
W=1.4;W2,W4=t.W2,t.W4
def bits(fs):
    v=p=0
    for x,n in fs:v|=x<<p;p+=n
    assert p==128;return v.to_bytes(16,'little')
mix=lambda a,b,w:((64-w)*a+w*b+32)>>6
def err(q,r):return sum(3*(a[0]-b[0])**2*(a[1]/255)**2+2*(a[1]-b[1])**2 for a,b in zip(q,r))
def mode6(q):
    n=16;m=[sum(p[k] for p in q)/n for k in(0,1)]
    sxx=sum((p[0]-m[0])**2 for p in q);syy=sum((p[1]-m[1])**2 for p in q);sxy=sum((p[0]-m[0])*(p[1]-m[1]) for p in q)
    th=.5*math.atan2(2*sxy,sxx-syy);d=(math.cos(th),math.sin(th))
    s=[(p[0]-m[0])*d[0]+(p[1]-m[1])*d[1] for p in q]
    E=[[m[k]+min(s)*d[k] for k in(0,1)],[m[k]+max(s)*d[k] for k in(0,1)]];best=None
    for it in range(4):
        idx=None
        for P in((0,0),(0,1),(1,0),(1,1)):
            e=[[min(127,max(0,round((E[j][k]-P[j])/2))) for k in(0,1)] for j in(0,1)]
            f=[[e[j][k]*2+P[j] for k in(0,1)] for j in(0,1)]
            pal=[(mix(f[0][0],f[1][0],w),mix(f[0][1],f[1][1],w)) for w in W4]
            ix=[min(range(16),key=lambda i:err([p],[pal[i]])) for p in q];r=err(q,[pal[i] for i in ix])
            if best is None or r<best[0]:best=(r,e,P,ix)
            if idx is None or r<idx[0]:idx=(r,ix)
        ws=[W4[i]/64 for i in idx[1]];a=sum((1-w)**2 for w in ws);b=sum(w*(1-w) for w in ws);d2=sum(w*w for w in ws);D=a*d2-b*b
        if D<1e-6:break
        for k in(0,1):
            x=sum((1-w)*p[k] for w,p in zip(ws,q));y=sum(w*p[k] for w,p in zip(ws,q))
            E[0][k]=(d2*x-b*y)/D;E[1][k]=(a*y-b*x)/D
    r,e,P,ix=best
    if ix[0]>7:e=e[::-1];P=P[::-1];ix=[15-i for i in ix]
    return r,bits([(64,7)]+[(e[j][0],7) for _ in range(3) for j in(0,1)]+[(e[j][1],7) for j in(0,1)]+[(P[0],1),(P[1],1)]+[(i,3 if n==0 else 4) for n,i in enumerate(ix)])
def mode5(q):
    ls=[p[0] for p in q if p[1]>8] or [0];lo,hi=min(ls),max(ls);al,ah=min(p[1] for p in q),max(p[1] for p in q)
    e=[round(lo*127/255),round(hi*127/255)];f=[x<<1|x>>6 for x in e];A=[al,ah]
    pl=[mix(*f,w) for w in W2];pa=[mix(*A,w) for w in W2]
    ci=[min(range(4),key=lambda i:abs(pl[i]-p[0])) for p in q];ai=[min(range(4),key=lambda i:abs(pa[i]-p[1])) for p in q]
    r=err(q,[(pl[i],pa[j]) for i,j in zip(ci,ai)])
    if ci[0]>1:e=e[::-1];ci=[3-i for i in ci]
    if ai[0]>1:A=A[::-1];ai=[3-i for i in ai]
    return r,bits([(32,6),(0,2)]+[(x,7) for _ in range(3) for x in e]+[(x,8) for x in A]+[(i,1 if n==0 else 2) for n,i in enumerate(ci)]+[(i,1 if n==0 else 2) for n,i in enumerate(ai)])
def enc(q):
    return min(mode6(q),mode5(q),key=lambda z:z[0])[1]
if __name__=='__main__':
    with Pool(4) as pool:
        for hi,SW,n in(('',1024,128),('hires_',2048,256)):
            src=t.I%hi;d=bytearray(open(src,'rb').read());o=bytes(d);px=c.draw(n,W)
            s=[[(round(255*l/a) if a>.002 else 0,round(255*a)) for l,a in r] for r in px]
            keys=[(bx,by) for by in range(n//4) for bx in range(n//4)]
            out=pool.map(enc,[[s[by*4+i//4][bx*4+i%4] for i in range(16)] for bx,by in keys],chunksize=64);touched=set()
            for (bx,by),b in zip(keys,out):
                a=140+(by*(SW//4)+bx+n*5//4)*16;d[a:a+16]=b;touched.update(range(a,a+16))
            assert len(d)==len(o) and all(x==y for i,(x,y) in enumerate(zip(o,d)) if i not in touched)
            dst='patched-resources/'+os.path.basename(src);open(dst,'wb').write(d)
            got=t.cell(dst,SW,n*5,n);e=[abs(got[j][i][k]-px[j][i][k])*255 for j in range(n) for i in range(n) for k in(0,1)]
            print(os.path.basename(dst)[-40:],'pack error mean %.2f max %.0f of 255'%(sum(e)/len(e),max(e)))
    # preview: top = current picture at its current size, bottom = new picture at the new size
    old=t.cell('../menu68/patched-resources/'+os.path.basename(t.I%'hires_'),2048,1280,256);new=t.cell('patched-resources/'+os.path.basename(t.I%'hires_'),2048,1280,256)
    cols=[((171,60,248),1,1),((0,184,172),1,1),((132,248,215),1,1),((222,226,232),.5,.75)]
    H=[(.0,0),(.7,.3),(1.75,.6)];Wd,Ht=12*62,2*62;im=[[(70,88,64)]*Wd for _ in range(Ht)]
    for row,(tex,sz) in enumerate(((old,32),(new,32))):
        for ci,(col,al,k) in enumerate(cols):
            pass
            for hi,(ang,sub) in enumerate(H):
                z=round(sz*k);r=t.render(lambda u,v:t.samp(tex,u,v),z,ang,sub);N=z+4;x0=(ci*3+hi)*62+31-N//2;y0=row*62+31-N//2
                for j in range(N):
                    for i in range(N):
                        l,a=r[j*N+i]
                        if 0<=y0+j<Ht and 0<=x0+i<Wd:b=im[y0+j][x0+i];im[y0+j][x0+i]=tuple(min(255,round(b[q]*(1-a*al)+col[q]*l*al)) for q in range(3))
    subprocess.run(['ffmpeg','-v','error','-y','-f','rawvideo','-pix_fmt','rgb24','-s',f'{Wd}x{Ht}','-i','-','-vf','scale=iw*2:-1:flags=neighbor','preview/before_after.png'],input=bytes(v for r in im for p in r for v in p),check=True)
