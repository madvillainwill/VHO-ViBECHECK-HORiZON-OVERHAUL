"""Car card layout.   item_card80.py <src> <res>"""
import random,re,sys
from pathlib import Path
import xml.dom.minidom as X
sys.path.insert(0,str(Path(__file__).resolve().parent))
from item_pausefx79 import end,keys,G
import item_smoke80 as S
MARK='VHO_Card80'; F=S.F; DOWN=7; TILT=-16; DROP=(12,4); INK={"make":"#FFFFFFFF","year":"#FFC9A6FF","model":"#FFF0EAFF"}
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:110]); return t.replace(a,b)
def lower(t,key):
    m=re.search(r'<local:MappingConverter x:Key="(?:VHO_Shared59_)?%s" Default="[^"]*">.*?</local:MappingConverter>'%key,t,re.S); assert m,key
    f=lambda q:q[1]+'%s,%g,'%(q[2],round(float(q[3])+DOWN,1))
    s,n=re.subn(r'((?:Default|Value)=")(-?[\d.]+),(-?[\d.]+),',f,m[0]); assert n>100; return t[:m.start()]+s+t[m.end():]
Z=14.0; U,V=.60,.55                         # enlargement, and the spot on the (mirrored) picture: the door
def paint(r,x,y,dx,dy,size,life,begin,peak):
    s=size; b=(keys(G+'[1].(TranslateTransform.X)',[(0,0),(life*.2,dx*.4),(life*.45,dx*.7),(life,dx)])+keys(G+'[1].(TranslateTransform.Y)',[(0,0),(life*.2,dy*.3),(life*.45,dy*.6),(life,dy)])
      +keys(G+'[0].(ScaleTransform.ScaleX)',[(0,.35),(life*.3,.85),(life,1.7)])+keys(G+'[0].(ScaleTransform.ScaleY)',[(0,.35),(life*.3,.7),(life,1.2)])+keys('Opacity',[(0,0),(life*.12,peak),(life*.5,peak*.75),(life,0)]))
    u=U+r.uniform(-.012,.012); w,h=440*Z,247.5*Z
    st=''.join('<GradientStop Offset="%g" Color="#%02XFFFFFF"/>'%(o,round(a*255)) for o,a in((0,1),(.3,.85),(.55,.5),(.8,.15),(1,0)))
    pic=('<local:FZMaterial Width="%g" Height="%g" Margin="%g,%g,-7000,-7000" RenderTransformOrigin="0.5,0.5" HorizontalAlignment="Left" VerticalAlignment="Top" ImageSource="{Binding CarThumbnail}" Color="#FFFFFFFF" Stretch="Uniform" GreedyMeasure="True"><local:FZMaterial.RenderTransform><ScaleTransform ScaleX="-1" ScaleY="1"/></local:FZMaterial.RenderTransform></local:FZMaterial>'%(w,h,round(s/2-u*w,1),round(s/2-V*h,1)))
    return ('<Grid Canvas.Left="%g" Canvas.Top="%g" Width="%g" Height="%g" Opacity="0" RenderTransformOrigin="0.5,0.5" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup><ScaleTransform/><TranslateTransform/></TransformGroup></Grid.RenderTransform>'%(round(x-s/2,1),round(y-s/2,1),s,s)
      +S.run(b,life,begin)+'<Grid><Grid.OpacityMask><RadialGradientBrush Center="0.5,0.5" GradientOrigin="0.5,0.5" RadiusX="0.5" RadiusY="0.5">%s</RadialGradientBrush></Grid.OpacityMask><Grid ClipToBounds="True">%s</Grid></Grid></Grid>'%(st,pic))
def clouds(k):
    r=random.Random(870+k); _,life,sz,al,up,_p=S.SMOKE[k-1]; o=''; n=(3,4,4,5,5)[k-1]
    for i in range(n): o+=paint(r,r.uniform(6,14),r.uniform(-12,-4),r.uniform(*al)*r.uniform(.8,1.15),r.uniform(*up)*r.uniform(.7,1.1),round(sz[1]*r.uniform(.6,1.0)),life*r.uniform(.95,1.05),round(life*i/n,2),(.72,.76,.8,.85,.9)[k-1])
    return '<Grid IsHitTestVisible="False">%s%s</Grid>'%(S.gate(k),S.TYRE%o)
def clear(s):
    """violet and teal -> white, same strength; greys stay"""
    def f(m):
        c=m[1][-6:]; r,g,b=(int(c[i:i+2],16) for i in(0,2,4)); return m[0] if max(r,g,b)-min(r,g,b)<30 else '"#'+m[1][:-6]+'FFFFFF"'
    return re.sub(r'"#([0-9A-Fa-f]{6}(?:[0-9A-Fa-f]{2})?)"',f,s)
def patch(t,live=True):
    f=S.moving if live else (lambda s:s); S.N[0]=9000
    for k in('VHO_FloorAt','VHO_TireAt','VHO_FrontFoot80'): t=lower(t,k)
    # after-image in the car's own paint, clear white sparks, coloured clouds on top of the grey ones
    i=t.rindex('<Grid',0,t.index('x:Name="VML_RearWake"')+1); e=end(t,i,'Grid'); s=clear(t[i:e]); assert s.count('ImageSource="{Binding CarThumbnail}" Color="#FFFFFFFF"')==6
    at=s.rindex('</Grid>'); t=t[:i]+s[:at]+'<!-- %s -->'%MARK+f(''.join(clouds(k) for k in range(1,6)))+s[at:]+t[e:]
    i=t.rindex('<Grid',0,t.index('x:Name="VHO_Live80"')+1); e=end(t,i,'Grid'); t=t[:i]+clear(t[i:e])+t[e:]
    # the model name leaves the group behind the car and joins the one in front of it
    i=t.rindex('<Grid',0,t.index('x:Name="VML_ModelFront"')+1); e=end(t,i,'Grid'); name=t[i:e]; t=t[:i]+t[e:]; k=t.index('<Grid.Resources>',t.index('x:Name="VML_DrivingCar"'))+len('<Grid.Resources>'); t=t[:k]+'<DropShadowEffect x:Key="VHO_HoodInk80" ShadowDepth="2" BlurRadius="3" Color="#FF000000"/>'+t[k:]
    j=[m.start() for m in re.finditer(r'<Grid ZPanel\.ZIndex="3" Width="640" Height="80" Margin="\{Binding CarId, Converter=\{StaticResource (?:VHO_Shared59_)?VHO_NameAt\}\}"',t)]; assert len(j)==1,len(j); j=j[0]
    tr=t.index('</Grid.RenderTransform>',j)+len('</Grid.RenderTransform>'); head=t[j:tr]
    head=rep(head,'Angle="-8"','Angle="%g"'%TILT); head,n=re.subn(r'<TranslateTransform X="-12"\s*/>','<TranslateTransform X="%g" Y="%g"/>'%(-12+DROP[0],DROP[1]),head); assert n==1
    e=end(t,j,'Grid'); body=name+t[tr:e]; ink='Effect="{StaticResource A_DropShadowEffect_DefaultHud}"'; assert body.count(ink)==9,body.count(ink)
    dark='Effect="{StaticResource VHO_HoodInk80}"'; white='Color="#FFFFFFFF" '+dark; body=body.replace(ink,dark); assert body.count(white)==9,body.count(white)
    t=t[:j]+head+body.replace(white,'Color="%s" %s'%(INK['model'],dark))+t[e:]
    # the make: same angle, same ink, the year in light violet
    i=t.rindex('<Grid',0,t.index('x:Name="VHO_CarName"')+1); e=end(t,i,'Grid'); c=rep(t[i:e],'Angle="-8"','Angle="%g"'%TILT); assert c.count(ink)==2; c=c.replace(ink,dark)
    k=c.index('VML_BuildYear'); c=c[:k]+c[k:].replace('Color="#FFFFFFFF"','Color="%s"'%INK['year'],1); return t[:i]+c+t[e:]
def main(res):
    p=Path(res)/F; raw=p.read_bytes(); crlf=b'\r\n' in raw; t=raw.decode('utf-8').replace('\r\n','\n')
    if MARK in t: print('already done'); return
    t=patch(t); X.parseString(t.encode('utf-8')); n=re.findall(r'x:Name="(VHO_Smk80_\d+)"',t); assert len(n)==len(set(n))
    p.write_bytes((t.replace('\n','\r\n') if crlf else t).encode('utf-8')); print('card80: ok')
if __name__=='__main__': main(sys.argv[2])
