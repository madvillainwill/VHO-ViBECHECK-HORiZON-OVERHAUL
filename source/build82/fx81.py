"""Tire smoke, sparks and after-images on the car card, and sparks on the pause menu.   item_fx81.py <src> <res>"""
import random,re,sys
from pathlib import Path
import xml.dom.minidom as X
sys.path.insert(0,str(Path(__file__).resolve().parent))
from item_pausefx79 import spark,end,keys,G,tint
import item_smoke80 as S, item_pause80 as P8
MARK='VHO_Fx81'; HUD=S.F
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:110]); return t.replace(a,b)
def box_table(t):
    """VHO_TireBox81: the rear tyre's foot is the middle (300,300) of a 600 box; right after VHO_FloorAt, where the game reads the car's own table"""
    m=re.search(r'<local:MappingConverter x:Key="VHO_TireAt" Default="[^"]*">.*?</local:MappingConverter>',t,re.S); f=lambda q:'%s="%g,%g,-600,-600"'%(q[1],round(float(q[2])-300,1),round(float(q[3])-300,1))
    s,n=re.subn(r'(Default|Value)="(-?[\d.]+),(-?[\d.]+),0,0"',f,m[0].replace('VHO_TireAt','VHO_TireBox81')); assert n>100,n
    k=re.search(r'<local:MappingConverter x:Key="(?:VHO_Shared59_)?VHO_FloorAt" Default="[^"]*">.*?</local:MappingConverter>',t,re.S); return t[:k.end()]+s+t[k.end():]
BOX='<Grid Width="600" Height="600" Margin="{Binding CarId, Converter={StaticResource VHO_TireBox81}}" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False">%s</Grid>'
def ball(x,y,d,c,a):
    st=''.join('<GradientStop Offset="%g" Color="#%02XFFFFFF"/>'%(o,round(a*k*255)) for o,k in((0,1),(.35,.8),(.65,.34),(1,0)))
    return '<Grid Width="%g" Height="%g" Margin="%g,%g,0,0" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False"><Grid.OpacityMask><RadialGradientBrush Center="0.5,0.5" GradientOrigin="0.5,0.5" RadiusX="0.5" RadiusY="0.5">%s</RadialGradientBrush></Grid.OpacityMask><local:FZMaterial Color="#FF%s"/></Grid>'%(d,d,x,y,st,c)
def puff(r,x,y,dx,dy,size,life,begin,peak,flat=1.0):
    o=''
    for c,a,n,lo,hi,ya,yb in(('5B5470',.75,2,.62,.8,.22,.36),('B4ADC4',.8,2,.52,.68,.1,.34),('F1EDF8',.7,1,.42,.5,.06,.2)):
        for q in range(n): d=size*r.uniform(lo,hi); o+=ball(round((q+.5)/n*size-d/2+r.uniform(-.1,.1)*size,1),round(r.uniform(ya,yb)*size,1),round(d,1),c,a)
    E=((0,0),(.2,.4),(.45,.7),(.72,.89),(1,1))
    b=(keys(G+'[1].(TranslateTransform.X)',[(life*a,dx*q) for a,q in E])+keys(G+'[1].(TranslateTransform.Y)',[(life*a,dy*(q*.55+a*.45)) for a,q in E])
      +keys(G+'[0].(ScaleTransform.ScaleX)',[(0,.4),(life*.3,.9),(life,1.7)])+keys(G+'[0].(ScaleTransform.ScaleY)',[(0,.35*flat),(life*.3,.7*flat),(life,1.25*flat)])
      +keys('Opacity',[(0,0),(life*.1,peak),(life*.5,peak*.75),(life,0)]))
    return ('<Grid Width="%g" Height="%g" Margin="%g,%g,0,0" HorizontalAlignment="Left" VerticalAlignment="Top" Opacity="0" RenderTransformOrigin="0.5,0.5" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup><ScaleTransform/><TranslateTransform/></TransformGroup></Grid.RenderTransform>'
        %(size,size,round(300+x-size/2,1),round(300+y-size/2,1))+S.run(b,life,begin)+o+'</Grid>')
def switch(prop,shown,trig,to,fall):
    return '<Grid.Style><Style TargetType="Grid"><Setter Property="Opacity" Value="%d"/><Style.Triggers><DataTrigger Binding="{Binding DataContext.%s, ElementName=VCCC_Speedo, FallbackValue=%s}" Value="%s"><Setter Property="Opacity" Value="%d"/></DataTrigger></Style.Triggers></Style></Grid.Style>'%(shown,prop,fall,trig,to)
ROLL=switch('SpeedLessOrEqualOne',1,'True',0,'False'); FAST=switch('SpeedLessHundred',0,'False',1,'True')
def sheet(sw,z,body): return '<Grid ZPanel.ZIndex="%d" Width="640" Height="172" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False">%s%s</Grid>'%(z,sw,body)
def needles(r,n,cyc,far,size):
    o=''
    for i in range(n): L=r.uniform(.3,.46); o+=spark(r,300+r.uniform(-6,10),300+r.uniform(-8,2),r.uniform(48,86),r.uniform(*far),r.uniform(*size),tint(r),[round(r.uniform(.02,cyc-L-.04),2)],L,cyc,hot=i%3==1)
    return o
def ghost(i,n,life,far,peak):
    b=keys(G+'[0].(TranslateTransform.X)',[(0,3),(life,far)])+keys(G+'[0].(TranslateTransform.Y)',[(0,-.6),(life,-far*.2)])+keys('Opacity',[(0,0),(life*.12,peak),(life*.5,peak*.55),(life,0)])
    return '<Grid Opacity="0" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup><TranslateTransform/></TransformGroup></Grid.RenderTransform>%s%s</Grid>'%(S.run(b,life,round(life*i/n,2)),S.GHOST%('#FFA970FF','#FFC9A6FF')[i%2])
def back():
    r=random.Random(8101); life=1.15; n=6
    slow=''.join(puff(r,r.uniform(4,14),r.uniform(-12,-5),r.uniform(44,72),r.uniform(-58,-20),round(r.uniform(50,62)),round(life*r.uniform(.94,1.06),2),round(life*i/n,2),.95) for i in range(n))+needles(r,2,1.3,(60,100),(20,28))
    life=.62; n=6
    fast=''.join(puff(r,r.uniform(4,14),r.uniform(-14,-5),r.uniform(66,108),r.uniform(-110,-46),round(r.uniform(68,88)),round(life*r.uniform(.94,1.06),2),round(life*i/n,2),1.0) for i in range(n))+needles(r,6,.8,(90,150),(28,46))
    return '<!-- %s -->'%MARK+sheet(ROLL,0,BOX%slow)+sheet(FAST,0,ghost(0,2,.62,56,.7)+ghost(1,2,.62,56,.7)+BOX%fast)
def front():
    r=random.Random(8102); f=lambda n,life,d,pk:''.join(puff(r,r.uniform(2,10),r.uniform(-4,0),r.uniform(44,80),r.uniform(-18,-9),round(r.uniform(*d)),life,round(life*i/n,2),pk,flat=.6) for i in range(n))
    return '<!-- %s: low, in front of the tyre -->'%MARK+sheet(ROLL,3,BOX%f(2,.9,(26,32),.6))+sheet(FAST,3,BOX%(f(2,.5,(40,50),.8)+needles(r,2,.9,(70,110),(20,30))))
def hud(t):
    t=box_table(t); card=t.rindex('<Grid',0,t.index('x:Name="VML_DrivingCar"')); a=t.index('>',card)+1; stop=end(t,card,'Grid'); K=[]
    while True:                                          # the card's own layers, in order
        m=re.compile(r'\s*(?:<!--.*?-->\s*)*<([\w:.]+)',re.S).match(t,a)
        if not m or m.end()>=stop: break
        k=m.end()-len(m[1])-1; z=end(t,k,re.escape(m[1])); K.append((k,z)); a=z
    OLD=('VML_Wind','VML_RearWake','VHO_SideAir','VHO_DustVeil','VHO_SideSmoke','VHO_Live80'); gone=[(k,z) for k,z in K if any('x:Name="%s"'%n in t[k:z] for n in OLD)]; assert len(gone)==4,len(gone)
    for k,z in gone: assert not any('x:Name="%s"'%n in t[k:z] for n in('VHO_CarFloor','VML_Headlights','VHO_CarName')),t[k:k+200]
    lamp=next(z for k,z in K if 'x:Name="VML_Headlights"' in t[k:t.index('>',k)]); cut=[(k,z,back() if (k,z)==gone[0] else '') for k,z in gone]+[(lamp,lamp,front())]
    for k,z,n in sorted(cut,reverse=True): t=t[:k]+n+t[z:]
    i=t.rindex('<Grid',0,t.index('x:Name="VHO_CarFloor"')+1); j=t.index('>',i)+1; q=t.index('<local:FZMaterial x:Name="VML_DrivingThumbnail"',j); assert 'VHO_Hum80' in t[j:q] and '<local:FZMaterial' not in t[j:q]; t=t[:j]+t[q:]   # the bounce
    names=set(re.findall(r'x:Name="([^"]+)"',t)); lost={n for n in re.findall(r'ElementName=(\w+)',t) if n not in names}; return rep(t,'Margin="0,215.606250,20.454545,0"','Margin="0,189.606250,20.454545,0"'),lost
def pause_sparks(tyre):
    r=random.Random(8103); C=4.8; B=(.15,1.75,3.3); W=((0,2),(0,1),(1,2),(0,)); far=''
    def one(n,xs,ys,an,ds,sz,**k):
        L=r.uniform(.6,.9)*(1.25 if k.get('shard') else 1); return spark(r,r.uniform(*xs),r.uniform(*ys),r.uniform(*an),r.uniform(*ds),r.uniform(*sz),tint(r),[round(B[q]+r.triangular(0,.45,.08),2) for q in W[n%4]],L,C,**k)
    for i in range(6): far+=one(i,(500,560),(56,96),(34+i*10,42+i*10),(84+i*6,104+i*7),(38+i*4,52+i*5),hot=i==3)     # over the tail and off the rear wheel
    for i in range(5): far+=one(i+1,(330,385),(66,100),(-84+i*9,-76+i*9),(160-i*11,184-i*11),(84-i*7,98-i*7))        # over the hood
    for i in range(3): far+=one(i+2,(420,500),(46,56),(-26+i*20,-14+i*20),(46,62),(30,44),hot=i==1)                    # off the roof
    for i in range(3): far+=one(i*2,(510,560),(70,100),(36+i*16,44+i*16),(90,130),(20,30),shard=True,hot=i==1)
    return '<!-- %s --><Grid x:Name="VHO_Sparks81" Width="640" Height="172" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False">%s</Grid>'%(MARK,far)
def runner():
    """the line round the wheels, in the box instead of a canvas, a little thicker"""
    s=P8.runner(); s=re.sub(r'Canvas\.Left="(-?[\d.]+)" Canvas\.Top="(-?[\d.]+)"',lambda m:'Margin="%g,%g,0,0" HorizontalAlignment="Left" VerticalAlignment="Top"'%(300+float(m[1]),300+float(m[2])),s); assert 'Canvas' not in s; return BOX%s
def pause(t):
    t=box_table(t); i=t.index('<!-- %s: one line round the wheels -->'%P8.MARK); g=t.index('<Grid',i); e=end(t,g,'Grid')
    t=t[:i]+'<!-- %s: one line round the wheels --><Grid x:Name="VHO_Sparks79" ZPanel.ZIndex="3" Width="640" Height="172" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False">%s</Grid>'%(P8.MARK,runner())+t[e:]
    j=t.rindex('<Grid Width="640" Height="172" UseLayoutRounding="True"',0,i); return t[:j]+pause_sparks('')+t[j:]      # before the card = behind the name and the car, like the 79 sparks
def edit(p,f):
    raw=p.read_bytes(); bom=raw.startswith(b'\xef\xbb\xbf'); crlf=b'\r\n' in raw; t=raw.decode('utf-8-sig'); mixed=t.count('\n')!=t.count('\r\n') and crlf
    if not mixed: t=t.replace('\r\n','\n')
    t=f(t); X.parseString(t.encode('utf-8')); p.write_bytes((b'\xef\xbb\xbf' if bom else b'')+(t.replace('\n','\r\n') if crlf and not mixed else t).encode('utf-8'))
def speedo(t): return rep(t,'<TranslateTransform X="47.1472" Y="107.619"/>','<TranslateTransform X="50.6472" Y="110.119"/>')
def score(t):
    for n in(0,2):
        i=t.index('Style="{StaticResource VML_Style_ScoreEcho%d}"'%n); j=t.index('Color="#FEB9B9C4"',i); assert j-i<700; t=t[:j]+'Color="#FEA970FF"'+t[j+len('Color="#FEB9B9C4"'):]
    return t
def carselect(t):
    t=rep(t,'<local:FZMaterial Color="#FF2B2F34" Preset="{Roundtangle CornerRadius=8}" IsHitTestVisible="False"/> <ContentControl Width="324"' if '"/> <ContentControl Width="324"' in t else '<local:FZMaterial Color="#FF2B2F34" Preset="{Roundtangle CornerRadius=8}" IsHitTestVisible="False"/>','<!-- VHO_Fx81: no bar at the sides of the tile -->'+(' <ContentControl Width="324"' if '"/> <ContentControl Width="324"' in t else ''))
    m=re.search(r'<DynamicDataItem\s+Name="ItemBackgroundStyle"\s+DataType="\{Type Style\}"\s+Value="\{StaticResource H_Style_Container_Carousel_Tile_Dark\}"\s*/>',t); assert m
    return t[:m.start()]+'<DynamicDataItem Name="ItemBackgroundStyle" DataType="{Type Style}"><DynamicDataItem.Value><Style TargetType="{Type FZMaterial}"><Setter Property="Color" Value="#00000000"/></Style></DynamicDataItem.Value></DynamicDataItem>'+t[m.end():]
def main(src,res):
    for e in('Light','Full'):                             # the installer places the drift score itself
        q=Path(src)/(e+'.6.0.cs'); c=q.read_bytes().decode('utf-8')
        if 'VHO_Drift81' in c: continue
        for a,b in(('return StatusTop + 14.0;','return StatusTop + 14.0 - 26.0 /* VHO_Drift81 */;'),('(AutoDrift60(a) ? 62.0 : 106.6) * DriftRatio(a);','((AutoDrift60(a) ? 62.0 : 106.6) - 26.0) * DriftRatio(a);')): c=rep(c,a,b)
        q.write_bytes(c.encode('utf-8'))
    res=Path(res); lost=[]
    if MARK in (res/HUD).read_text(encoding='utf-8'): print('already done'); return
    def h(t): t,l=hud(t); lost.append(l); return t
    edit(res/HUD,h); print('names no longer there:',lost[0])
    for n in P8.PAUSE: edit(res/('mod_%s.xaml'%n),pause)
    edit(res/'mod_mono_mediapc_UI_Scenes_Anthem_A_CarSelect.xaml',carselect); q=res/'mod_speedo_mediapc_UI_Controls_HUDSpeedometerControl.xaml'
    if not q.exists(): q.write_bytes(Path('work/b74/hudmap/res',q.name).read_bytes())   # rev80 is out: the gauge is the one from before it
    edit(q,speedo); edit(res/'mod_skillhud_mediapc_UI_Controls_HUDSkillControl.xaml',score); print('fx81: ok',(res/HUD).stat().st_size>>10,'KB')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
