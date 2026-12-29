"""Tire smoke and an after-image on the driving car card.   item_smoke80.py <src> <res>"""
import random,re,sys
from pathlib import Path
import xml.dom.minidom as X
sys.path.insert(0,str(Path(__file__).resolve().parent))
from item_pausefx79 import spark,end,keys,G,tint
MARK='VHO_Smoke80'; F='mod_hud_mediapc_UI_Scenes_Anthem_A_Hud.xaml'
STEPS=((20,30),(50,80),(90,150),(130,210),(170,270))      # mph, km/h
N=[0]
def cond(what,v): return '<Condition Binding="{Binding DataContext.%s, ElementName=VCCC_Speedo, FallbackValue=0, Converter={local:CompareConverter Value=%d}}" Value="{x:Static local:CompareResult.GreaterThan}"/>'%(what,v)
def gate(k):
    """a Grid style: shown from step k on"""
    o=''
    for mph,T in zip(('True','False'),STEPS[k-1]):
        h,t=T//100,T%100//10; unit='<Condition Binding="{Binding DataContext.IsUsingMPH, ElementName=VCCC_Speedo, FallbackValue=True}" Value="%s"/>'%mph
        for c in ([cond('SpeedDigitHundred',h)],([cond('SpeedDigitHundred',h-1)] if h else [])+[cond('SpeedDigitTen',t-1)]):
            o+='<MultiDataTrigger><MultiDataTrigger.Conditions>%s%s</MultiDataTrigger.Conditions><Setter Property="Opacity" Value="1"/></MultiDataTrigger>'%(unit,''.join(c))
    return '<Grid.Style><Style TargetType="Grid"><Setter Property="Opacity" Value="0"/><Style.Triggers>%s</Style.Triggers></Style></Grid.Style>'%o
def run(body,cycle,begin=0):
    return '<FrameworkElement.Triggers><EventTrigger RoutedEvent="FrameworkElement.Loaded"><local:BeginUIStoryboard><local:UIStoryboard BeginTime="0:0:%.2f" Duration="0:0:%.2f" RepeatBehavior="Forever">%s</local:UIStoryboard></local:BeginUIStoryboard></EventTrigger></FrameworkElement.Triggers>'%(begin,cycle,body)
def moving(s):
    """run only while the car moves: the same trigger the other pieces of this card use"""
    def f(m):
        N[0]+=1; n='VHO_Smk80_%d'%N[0]
        return ('<Grid.Style><Style TargetType="Grid"><Style.Triggers><DataTrigger Binding="{Binding DataContext.SpeedLessOrEqualOne, ElementName=VCCC_Speedo, FallbackValue=True}" Value="False"><DataTrigger.EnterActions><local:BeginUIStoryboard x:Name="%s">%s</local:BeginUIStoryboard></DataTrigger.EnterActions><DataTrigger.ExitActions><StopStoryboard BeginStoryboardName="%s"/></DataTrigger.ExitActions></DataTrigger></Style.Triggers></Style></Grid.Style>'%(n,m[1],n))
    return re.sub(r'<FrameworkElement\.Triggers><EventTrigger RoutedEvent="FrameworkElement\.Loaded"><local:BeginUIStoryboard>(.*?)</local:BeginUIStoryboard></EventTrigger></FrameworkElement\.Triggers>',f,s,flags=re.S)
def lump(x,y,d,c,a):
    st=''.join('<GradientStop Offset="%g" Color="#%02X%s"/>'%(o,round(a*k*255),c) for o,k in((0,1),(.2,.93),(.4,.72),(.6,.42),(.8,.14),(1,0)))
    return '<Border Width="%g" Height="%g" Margin="%g,%g,0,0" HorizontalAlignment="Left" VerticalAlignment="Top"><Border.Background><RadialGradientBrush Center="0.5,0.5" GradientOrigin="0.5,0.5" RadiusX="0.5" RadiusY="0.5">%s</RadialGradientBrush></Border.Background></Border>'%(d,d,x,y,st)
def puff(r,x,y,dx,dy,size,life,begin,peak,k0=.22,flat=1.0):
    """one ball of smoke: dark underside, pale lit top, never round; it grows, turns, slows down and thins out"""
    s=size; o=''
    # big soft masses that overlap, so no single ball can be seen: three of shadow, four of body, two of light on top
    for c,a,n,lo,hi,yy in(('3B3648',.5,3,.62,.8,(.2,.38)),('8C8799',.5,4,.5,.7,(.08,.4)),('D9D6E2',.42,3,.4,.56,(.03,.3))):
        for q in range(n):
            d=s*r.uniform(lo,hi); x=(q+.5)/n*s-d/2+r.uniform(-.12,.12)*s
            o+=lump(round(x,1),round(r.uniform(*yy)*s,1),round(d,1),c,a)
    E=((0,0),(.2,.4),(.45,.7),(.72,.89),(1,1)); t=r.choice((-1,1))*r.uniform(8,24)
    b=(keys(G+'[2].(TranslateTransform.X)',[(life*a,dx*q) for a,q in E])+keys(G+'[2].(TranslateTransform.Y)',[(life*a,dy*(q*.55+a*.45)) for a,q in E])
      +keys(G+'[0].(ScaleTransform.ScaleX)',[(0,k0),(life*.3,.8),(life,1.65)])+keys(G+'[0].(ScaleTransform.ScaleY)',[(0,k0*flat),(life*.3,.56*flat),(life,1.05*flat)])
      +keys(G+'[1].(RotateTransform.Angle)',[(0,-34 if flat==1 else -8),(life,-34+t if flat==1 else -8)])+keys('Opacity',[(0,0),(life*.1,peak),(life*.45,peak*.8),(life,0)]))
    return ('<Grid Canvas.Left="%g" Canvas.Top="%g" Width="%g" Height="%g" Opacity="0" RenderTransformOrigin="0.5,0.5" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup><ScaleTransform/><RotateTransform/><TranslateTransform/></TransformGroup></Grid.RenderTransform>'%(round(x-s/2,1),round(y-s/2,1),s,s)+run(b,life,begin)+o+'</Grid>')
TYRE='<Canvas Width="0" Height="0" Margin="{Binding CarId, Converter={StaticResource VHO_TireAt}}" HorizontalAlignment="Left" VerticalAlignment="Top">%s</Canvas>'
#        pieces, life, size,     along,     up,        strength
SMOKE=((7,1.60,(46,56),(34,54),(-14,-40),.95),(7,1.20,(54,66),(46,72),(-30,-68),1.0),(6,.95,(56,70),(54,86),(-52,-96),1.0),(6,.75,(66,82),(64,98),(-62,-118),1.0),(7,.58,(76,94),(72,112),(-66,-130),1.0))
def behind(k):
    r=random.Random(800+k); n,life,sz,al,up,peak=SMOKE[k-1]; o=''
    for i in range(n):
        back=0 if i<n-(k>2)-(k>3) else 1                      # one or two start further under the car and come up over the tail
        o+=puff(r,r.uniform(3,14) if not back else r.uniform(-70,-34),r.uniform(-12,-4),r.uniform(*al)*(.8 if back else 1),r.uniform(*up)*(1.25 if back else 1),round(r.uniform(*sz)),life*r.uniform(.92,1.08),round(life*i/n,2),peak,k0=.42 if k<3 else .3)
    return '<Grid IsHitTestVisible="False">%s%s</Grid>'%(gate(k),TYRE%o)
def front(k):
    """in front of the car, low: what the tyres throw along the ground"""
    r=random.Random(830+k); o=''; life=SMOKE[k-1][1]*.8
    for i in range(1 if k<4 else 2): o+=puff(r,r.uniform(2,10),r.uniform(-3,1),r.uniform(44,78),r.uniform(-16,-8),24+k*5,life,round(life*i*.5,2),.5+k*.08,flat=.55)
    return '<Grid IsHitTestVisible="False">%s%s</Grid>'%(gate(k),TYRE%o)
def sparks(k):
    r=random.Random(850+k); C=(1.5,1.1,.8)[k-3]; o=''
    for i in range((4,5,6)[k-3]):
        life=min(C*.8,r.uniform(.3,.46)); o+=spark(r,150+r.uniform(-6,10),150+r.uniform(-8,2),r.uniform(48,86),r.uniform(80,150),r.uniform(22,30+k*6),tint(r),[round(r.uniform(.02,C-life-.03),2)],life,C,hot=i%3==1)
    return '<Grid IsHitTestVisible="False">%s%s</Grid>'%(gate(k),TYRE%('<Grid Canvas.Left="-150" Canvas.Top="-150" Width="300" Height="300" IsHitTestVisible="False">%s</Grid>'%o))
GHOST=('<Grid Width="600" Height="600" Margin="{Binding CarId, Converter={StaticResource VHO_FloorAt}}" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False"><local:FZMaterial Width="{Binding CarId, Converter={StaticResource VHO_CarWide}}" Height="{Binding CarId, Converter={StaticResource VHO_CarTall}}" '
 'Margin="{Binding CarId, Converter={StaticResource VHO_CarAt}}" RenderTransformOrigin="0.5,0.5" HorizontalAlignment="Left" VerticalAlignment="Top" ImageSource="{Binding CarThumbnail}" Color="%s" Stretch="Uniform" GreedyMeasure="True"><local:FZMaterial.RenderTransform><ScaleTransform ScaleX="-1" ScaleY="1"/></local:FZMaterial.RenderTransform></local:FZMaterial></Grid>')
def ghosts(k):
    """after-image: the car itself, in violet and teal, left behind along the way it came"""
    o=''; life,far,peak,n=((.95,34,.5,1),(.7,48,.62,2),(.5,64,.75,3))[k-3]
    for i in range(n):
        b=keys(G+'[0].(TranslateTransform.X)',[(0,3),(life,far)])+keys(G+'[0].(TranslateTransform.Y)',[(0,-.6),(life,-far*.2)])+keys('Opacity',[(0,0),(life*.12,peak),(life*.5,peak*.55),(life,0)])
        o+='<Grid Opacity="0" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup><TranslateTransform/></TransformGroup></Grid.RenderTransform>%s%s</Grid>'%(run(b,life,round(life*i/n,2)),GHOST%('#FFA970FF','#FF26E0C4','#FFD9C2FF')[(i+k)%3])
    return '<Grid IsHitTestVisible="False">%s%s</Grid>'%(gate(k),o)
def back(): return '<!-- %s -->'%MARK+''.join(behind(k) for k in(5,4,3,2,1))+''.join(ghosts(k) for k in(3,4,5))+''.join(sparks(k) for k in(3,4,5))
def fore(): return '<!-- %s -->'%MARK+''.join(front(k) for k in range(1,6))
def inner(t,name,keep):
    """(start, end) of what is inside the named grid, after the <keep> small switch grids at its start"""
    i=t.rindex('<Grid',0,t.index('x:Name="%s"'%name)+1); e=end(t,i,'Grid'); a=t.index('>',i)+1
    for _ in range(keep): assert t.startswith('<Grid x:Name="VHO_CardGate58_',a),t[a:a+80]; a=end(t,a,'Grid')
    return a,e-len('</Grid>')
def patch(t,live=True):
    f=moving if live else (lambda s:s); N[0]=0
    a,e=inner(t,'VML_RearWake',3); assert t[a:e].count('VHO_PetalP')>=4; t=t[:a]+f(back())+t[e:]
    # a full-size, invisible sheet: keeps the layer's edge fade the same width whatever is drawn in it
    i=t.rindex('</Grid.OpacityMask>',0,t.index('x:Name="VML_RearWake"'))+len('</Grid.OpacityMask>'); assert '<!--edge-->' in t[i:i+130] and t.index('x:Name="VML_Wind"')<t.index('x:Name="VML_RearWake"'); t=t[:i]+'<Border Background="#01000000" IsHitTestVisible="False"/>'+t[i:]
    a,e=inner(t,'VHO_SideSmoke',0); assert t[a:e].count('VHO_PetalP')>=4; t=t[:a]+f(fore())+t[e:]
    return t
def main(res):
    p=Path(res)/F; raw=p.read_bytes(); crlf=b'\r\n' in raw; t=raw.decode('utf-8').replace('\r\n','\n')
    if MARK in t: print('already done'); return
    t=patch(t); X.parseString(t.encode('utf-8')); names=re.findall(r'x:Name="(VHO_Smk80_\d+)"',t); assert len(names)==len(set(names))
    p.write_bytes((t.replace('\n','\r\n') if crlf else t).encode('utf-8')); print('smoke80: ok,',len(names),'moving pieces')
if __name__=='__main__': main(sys.argv[2])
