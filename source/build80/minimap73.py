"""Estate fix: back to the earlier minimap method, with the new chevron.
1 stock camera distance and zoom cap (a close camera makes the game drop other players inside estates)
2 one steady icon per player instead of three that swap by distance (those blinked)
3 the HUD draws your own arrow (the map's one is world-sized, so it shrank and blinked when estates zoom out)
The Vanilla HUD keeps the map-drawn arrow, because the game's own HUD draws none.
The overhead angle and the centred car stay. Usage: minimap.py <patched-resources>"""
import re,sys,math
from pathlib import Path
import xml.dom.minidom as X
sys.path.insert(0,str(Path(__file__).resolve().parents[2]/'menu69'))
from chevron68 import sd,SHADE,BODY
from chevron69 import CX,CY,ROUND,ZOOM
MARK='<!-- VHO_Estate73 -->'
VEH='mod_mapicons_mediapc_UI_MapProfiles_MapIncludes_MapIncludeHudVehicles.xml'
SIZE=22; SMALL=16.5            # strangers stay 25% smaller
def ring(d):
    """The outline grown by d: arcs round the outer corners, a sharp inner notch."""
    P=[]; n=len(BODY)
    nor=lambda a,b:((b[1]-a[1])/math.dist(a,b),(a[0]-b[0])/math.dist(a,b))
    for i,b in enumerate(BODY):
        a,c=BODY[i-1],BODY[(i+1)%n]; u,v=nor(a,b),nor(b,c); cr=(b[0]-a[0])*(c[1]-b[1])-(b[1]-a[1])*(c[0]-b[0])
        if cr>0:
            t0=math.atan2(u[1],u[0]); w=(math.atan2(v[1],v[0])-t0)%(2*math.pi); k=max(2,math.ceil(w/.3))
            P+=[(b[0]+d*math.cos(t0+w*q/k),b[1]+d*math.sin(t0+w*q/k)) for q in range(k+1)]
        else:
            m=d/(1+u[0]*v[0]+u[1]*v[1]); P.append((b[0]+m*(u[0]+v[0]),b[1]+m*(u[1]+v[1])))
    assert all(abs(sd(*q)-d)<.02 for q in P),[round(sd(*q)-d,3) for q in P]
    return P
def clip(p,side):
    o=[]
    for a,b in zip(p,p[1:]+p[:1]):
        ia,ib=(a[0]-18)*side>=0,(b[0]-18)*side>=0
        if ia: o.append(a)
        if ia!=ib: o.append((18,a[1]+(18-a[0])/(b[0]-a[0])*(b[1]-a[1])))
    return o
def data(p): return 'M'+' L'.join('%.2f,%.2f'%(x-CX+22,y-CY+22) for x,y in p)+' Z'
def art():
    o=ring(ROUND); mul=lambda k:'#FF'+''.join('%02X'%round(c*k) for c in(171,60,248))
    return [(data(ring(ROUND+1.7)),'#50000000'),(data(ring(ROUND+.9)),'#B0000000'),(data(clip(o,-1)),mul(1)),(data(clip(o,1)),mul(SHADE))]
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),a[:90]); return t.replace(a,b)
def vehicles(t,hudarrow=True):
    t=rep(t,'<Resource Key="vccc_chev_size_me" value="11" />','<Resource Key="vccc_chev_size_me" value="%s" /> %s'%(SIZE,MARK))
    t=rep(t,'<Resource Key="vccc_chev_size_other" value="8.25" />','<Resource Key="vccc_chev_size_other" value="%s" />'%SMALL)
    t,n=re.subn(r'<Resource Key="vho_chev_far_me"[^>]*/><Resource Key="vho_chev_far_other"[^>]*/><Resource key="vho_chev_far">.*?</Resource>','',t,flags=re.S); assert n==1
    t=rep(t,'<TransformScale order="100" value="8.25" />','<TransformScale order="100" value="%s" />'%SMALL)   # AI traffic
    t=rep(t,'<TransformScale order="100" value="11" /> <!-- VML: AI keeps its size -->','<TransformScale order="100" value="%s" />'%SIZE)   # showcase dots, the stock size
    for g in('vehicle_player_remote_plain','vho_nearby_free_roam'):
        i=t.index('<Group name="%s">'%g); j=t.index('</Group>',i); b=t[i:j]
        S=re.findall(r'[ \t]*<Symbolizer\b.*?</Symbolizer>\r?\n',b,re.S); L=[s for s in S if 'VisibleRange' in s]; assert len(L)==3,g
        assert 'min_distance="0" min_fade_distance="0"' in L[0]
        k,n=re.subn(r'[ \t]*<VisibleRange[^>]*/>\r?\n','',L[0]); assert n==1
        b=b.replace(L[0],k).replace(L[1],'').replace(L[2],''); t=t[:i]+b+t[j:]
    if not hudarrow: return t
    i=t.index('<Group name="vehicle_player_local_plain">'); j=t.index('</Group>',i); b=t[i:j]
    b=rep(b,'<TransformScale order="100" resource_key="vccc_chev_size_me" /> <!-- the map draws my arrow, so it turns with the car -->','<TransformScale order="100" value="0.01" /> <!-- the HUD draws my arrow -->')
    for c in('ColourPrimary','ColourSecondary'): b=rep(b,'<%s r="171" g="60" b="248" a="255" />'%c,'<%s resource_key="vccc_hidden" />'%c)
    return t[:i]+b+t[j:]
def hud(t):
    for k,a,b in(('MinDistance','400.0','500.0'),('MaxDistance','400.0','700.0'),('MaxiumProjectionSize','300','2400')):
        t=rep(t,'<System:Double x:Key="A_Double_MiniMap_%s">%s</System:Double>'%(k,a),'<System:Double x:Key="A_Double_MiniMap_%s">%s</System:Double>'%(k,b))
    t=rep(t,' Visibility="Collapsed"> <!-- the map draws my arrow -->',' Style="{StaticResource VCCC_Style_HideInCopter}"> %s'%MARK)   # the drone has its own icon
    assert t.index('x:Key="VCCC_Style_HideInCopter" TargetType="{x:Type Grid}"')<t.index(MARK)
    r=re.compile(r'<Grid Width="36" Height="29\.5" HorizontalAlignment="Center" VerticalAlignment="Center">(\s*)<Path .*?(\s*)</Grid>',re.S); assert len(r.findall(t))==1
    t=r.sub(lambda m:'<Grid Width="44" Height="44" HorizontalAlignment="Center" VerticalAlignment="Center">'+''.join('%s<Path Data="%s" Fill="%s"/>'%(m[1],d,c) for d,c in art())+m[2]+'</Grid>',t)
    m=re.search(r'<Grid\.LayoutTransform><ScaleTransform ScaleX="(0\.5556|0\.8398)" ScaleY="\1"/></Grid\.LayoutTransform>(?=\s*<Grid Width="44")',t); s='%.4f'%(float(m[1])/ZOOM)
    return t[:m.start()]+m[0].replace(m[1],s)+t[m.end():]
VAN=VEH.replace('mod_mapicons_','mod_vanilla60_')
def main(folder):
    F=Path(folder); base=(F/VEH).read_bytes().decode('utf-8')
    if MARK not in base:
        v=vehicles(base,False); X.parseString(v.encode('utf-8')); m=F/'new-resources.tsv'; q=m.read_bytes().decode('utf-8'); assert VAN not in q
        nl='\r\n' if '\r\n' in q else '\n'; q=q if q.endswith(nl) else q+nl
        (F/VAN).write_bytes(v.encode('utf-8')); m.write_bytes((q+VAN+'\tmod:vanilla60:mediapc/UI/MapProfiles/MapIncludes/MapIncludeHudVehicles.xml'+nl).encode('utf-8')); print('ok',VAN)
    todo=[(VEH,vehicles)]+[('mod_%s_mediapc_UI_Controls_HUDAnnaControl.xaml'%v,hud) for v in('sharp','map_clear','map_mini','map_none')]; new=[]
    for n,f in todo:
        p=Path(folder)/n; raw=p.read_bytes(); t=raw.decode('utf-8')
        if MARK in t: print('already done',n); continue
        u=f(t); X.parseString(u.encode('utf-8')); new.append((p,u))
    for p,u in new: p.write_bytes(u.encode('utf-8')); print('ok',p.name)
if __name__=='__main__': main(sys.argv[1])
