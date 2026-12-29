"""Pause menu car card, its particles, and the top-left profile card.
12: the car picture on every VHO menu card is turned like the driving card again (hood under the name). The two position tables go back to
    the driving card's own, because those were measured on the turned picture. The name is a separate element and is not turned.
17: the round embers become hard-edged needle sparks and shards that shoot out from behind the car in bursts.
18: the profile card is plain black with a square edge, the picture's faded edge is gone, and the same sparks fly behind the picture and name.
Usage: item_pausefx79.py <src> <res>"""
import hashlib,math,random,re,sys
from pathlib import Path
import xml.dom.minidom as X
SHIP=Path(__file__).resolve().parents[3]/'ship'
MARK='VHO_PauseFx79'
PAUSE=['left4_mediapc_UI_Scenes_Anthem_A_PauseMenu','mono_mediapc_UI_Scenes_Anthem_A_PauseMenu','pause4_mediapc_UI_Scenes_Anthem_A_PauseMenu']
OTHER=['left4_mediapc_UI_Scenes_Anthem_A_DestinationMenu','left4_mediapc_UI_Scenes_Anthem_A_Upgrades','mono_mediapc_UI_Scenes_Anthem_A_CarSelect',
       'mono_mediapc_UI_Scenes_Anthem_A_Map','mono_mediapc_UI_Scenes_Anthem_A_OnlinePlayerList','mono_mediapc_UI_Resources_Anthem_Shared_Bars']
SHA={'CarAt':'a663b2c38c0699ae6809870352e8884ff6c6b34054cb4062b7c15017be6390d8','NameAt':'12774d4f95df04e4035aa2fbff0eb4ed8003eae06f2309f8e0d2c87614e06abf'}

def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:90]); return t.replace(a,b)
def end(t,i,tag):
    """Position just after the element of type <tag> that starts at i."""
    d=0
    for m in re.finditer(r'<!--.*?-->|<(/?)%s(?=[\s>/])(?:[^<>"]|"[^"]*")*?(/?)>'%tag,t[i:],re.S):
        if m[0].startswith('<!--'): continue
        d+=-1 if m[1] else (0 if m[2] else 1)
        if d==0: return i+m.end()
    raise AssertionError('no end for '+tag)

# ---- sparks -------------------------------------------------------------------------------------------------------------------
P,T=(0xA9,0x70,0xFF),(0x26,0xE0,0xC4)
def mix(a,b,k): return tuple(round(x+(y-x)*k) for x,y in zip(a,b))
def hx(c,a=255): return '#%02X%02X%02X%02X'%((a,)+c)
def keys(prop,fr): return '<DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="%s">'%prop+''.join('<LinearDoubleKeyFrame KeyTime="0:0:%.2f" Value="%g"/>'%(a,round(b,2)) for a,b in fr)+'</DoubleAnimationUsingKeyFrames>'
G='(UIElement.RenderTransform).(TransformGroup.Children)'
EASE=((0,0),(.18,.42),(.42,.74),(.7,.92),(1,1))          # off fast, then slowing down

def spark(r,x,y,angle,dist,size,k,fires,life,cycle,peak=1.0,shard=False,hot=False,right=None):
    """x,y = where it starts (centre). angle = degrees from straight up, right is plus. It flies along its own point."""
    col=mix(P,T,k)
    if shard:                                            # a sliver of glass in two facets, turning while it flies
        h=round(size,1); w=round(size*r.uniform(.24,.34),1); a,b,c=round(w*r.uniform(.55,.95),1),round(h*r.uniform(.5,.75),1),round(w*r.uniform(.3,.55),1)
        inner=('M %g,0 L %g,%g L 0,%g Z'%(a,w,b,h),hx(mix(col,(12,6,24),.3) if not hot else (214,196,255)),
               'M %g,0 L %g,%g L 0,%g Z'%(a,c,b,h),hx(mix(col,(255,255,255),.6 if not hot else 1)))
    else:                                                # a needle: hard point in front, long tail that thins out to nothing
        h=round(size,1); w=round(min(4.6,2.6+size*.018),1); m=round(w/2,2); s=round(6+h*.05,1)
        inner=('M %g,0 L %g,%g L %g,%g L 0,%g Z'%(m,w,s,m,h,s),hx(col if not hot else (206,184,255)),
               'M %g,0 L %g,%g L %g,%g L %g,%g Z'%(m,round(w*.9,2),s,m,round(min(24,h*.36),1),round(w*.1,2),s),hx(mix(col,(255,255,255),.85 if not hot else 1)))
    ty,op,sc,ro=[(0,0)],[(0,0)],[(0,.35)],[(0,0)]; turn=r.choice((-1,1))*r.uniform(150,330)
    for f in fires:
        assert f>ty[-1][0] and f+life<cycle
        ty+=[(f+life*a,-dist*b) for a,b in EASE]; op+=[(f,0),(f+.03,peak),(f+life*.62,peak*.9),(f+life,0)]
        sc+=[(f,.35),(f+life*.18,1),(f+life*.6,.8),(f+life,.3)]; ro+=[(f,0),(f+life,turn)]
    if shard: tf='<ScaleTransform/><RotateTransform/><TranslateTransform/>'; an=keys(G+'[1].(RotateTransform.Angle)',ro)+keys(G+'[2].(TranslateTransform.Y)',ty)
    else: tf='<ScaleTransform/><TranslateTransform/>'; an=keys(G+'[0].(ScaleTransform.ScaleY)',sc)+keys(G+'[1].(TranslateTransform.Y)',ty)
    top=round(y-h/2,1)
    at='Margin="%g,%g,0,0" HorizontalAlignment="Left"'%(round(x-w/2,1),top) if right is None else 'Margin="0,%g,%g,0" HorizontalAlignment="Right"'%(top,round(right-w/2,1))
    return ('<Grid Width="%g" Height="%g" %s VerticalAlignment="Top" RenderTransformOrigin="0.5,0.5" IsHitTestVisible="False"><Grid.RenderTransform><RotateTransform Angle="%g"/></Grid.RenderTransform>'%(w,h,at,round(angle,1))
      +'<Grid Width="%g" Height="%g" RenderTransformOrigin="0.5,0.5" Opacity="0" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup>%s</TransformGroup></Grid.RenderTransform>'%(w,h,tf)
      +'<FrameworkElement.Triggers><EventTrigger RoutedEvent="FrameworkElement.Loaded"><local:BeginUIStoryboard><local:UIStoryboard Duration="0:0:%.2f" RepeatBehavior="Forever">'%cycle
      +an+keys('Opacity',op)+'</local:UIStoryboard></local:BeginUIStoryboard></EventTrigger></FrameworkElement.Triggers>'
      +'<Path Data="%s" Fill="%s" Stretch="None" IsHitTestVisible="False"/><Path Data="%s" Fill="%s" Stretch="None" IsHitTestVisible="False"/></Grid></Grid>'%inner)

def tint(r): return r.choice((r.uniform(0,.16),r.uniform(0,.16),r.uniform(.84,1),r.uniform(.84,1),r.uniform(.3,.7)))   # mostly clear violet or clear teal
def car_sparks():
    """26 pieces. Starts are inside the body of nearly every car picture (x 330 to 560, y 46 to 88 of the card; a few very small ones like the Peel P50 are narrower), so the car hides them until they clear it."""
    r=random.Random(112); C=7.6; out=[]
    B=(.12,2.05,3.75,5.7)                                # four bursts in 7.6 s, each a different mix of pieces, quiet in between
    W=((0,2),(0,3),(0,2),(1,2),(0,3),(2,3),(0,1),(0,2))
    def one(n,xs,ys,an,ds,sz,**k):
        life=r.uniform(.6,.95)*(1.3 if k.get('shard') else 1); f=[round(B[q]+r.triangular(0,.55,.08),2) for q in W[n%8]]
        out.append(spark(r,r.uniform(*xs),r.uniform(*ys),r.uniform(*an),r.uniform(*ds),r.uniform(*sz),tint(r),f,life,C,**k))
    for i in range(8): one(i,(500,560),(48,74),(26+i*6.5,33+i*6.5),(70+i*7,88+i*8),(38+i*4,54+i*5),hot=i==4)       # over the tail
    for i in range(8): one(i+3,(330,385),(62,84),(-76+i*6,-70+i*6),(172-i*11,192-i*11),(100-i*7,112-i*7))           # over the hood, behind the name
    for i in range(4): one(i+1,(420,500),(46,54),(-30+i*16,-18+i*16),(44,60),(28,44),hot=i==2)                      # straight off the roof
    for i in range(3): one(i*2,(515,560),(60,84),(28+i*18,36+i*18),(90,128),(20,30),shard=True,hot=i==1)
    for i in range(3): one(i*2+1,(335,400),(66,88),(-70+i*14,-62+i*14),(125,165),(20,32),shard=True)
    return '<!-- %s --><Grid x:Name="VHO_Sparks79" Width="640" Height="172" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False">'%MARK+''.join(out)+'</Grid>'

def tag_sparks():
    """19 pieces, all behind the picture and the text and cut off at the edge of the black card. Card is 150 high, picture at 12..142."""
    r=random.Random(1817); C=6.6; out=[]
    B=(.2,2.3,4.3); W=((0,1),(0,2),(1,2),(0,))
    def one(n,xs,ys,an,ds,sz,right=False,**k):
        life=r.uniform(.5,.9)*(1.3 if k.get('shard') else 1); f=[round(B[q]+r.uniform(0,.6),2) for q in W[n%4]]; x=r.uniform(*xs)
        out.append(spark(r,x,r.uniform(*ys),r.uniform(*an),r.uniform(*ds),r.uniform(*sz),tint(r),f,life,C,right=x if right else None,**k))
    for i in range(4): one(i,(4,8),(100,118),(-2,2),(110,160),(36,66),hot=i==1)                       # up the left side of the picture
    for i in range(4): one(i+1,(146,151),(98,116),(-1,3),(105,150),(32,60))                           # up its right side
    for i in range(3): one(i+2,(100,122),(44+i*30,52+i*30),(58,76),(110,180),(44,72),peak=.6)         # out from behind it, under the text
    for i in range(5): one(i+i//2,(14+i*20,26+i*20),(102,116),(-24,12),(80,130),(34,64),right=True,hot=i==2)   # up the right-hand end
    for i in range(3): one(i+1,(20+i*28,34+i*28),(120,134),(-26,8),(85,125),(17,26),right=True,shard=True)
    return '<!-- %s --><Grid Margin="-12,-10,-12,-10" ClipToBounds="True" IsHitTestVisible="False">'%MARK+''.join(out)+'</Grid>'

# ---- the three jobs -----------------------------------------------------------------------------------------------------------
FLIP='<local:FZMaterial.RenderTransform><ScaleTransform ScaleX="-1" ScaleY="1"/></local:FZMaterial.RenderTransform>'
def tables(t,key):
    m=list(re.finditer(r'<local:MappingConverter x:Key="(VHO_Shared59_)?VHO_%s" Default="[^"]*">.*?</local:MappingConverter>'%key,t,re.S)); assert len(m)==1,(key,len(m)); return m[0]
def car(t,hud,cards):
    for k in SHA:
        good=tables(hud,k)[0]; assert hashlib.sha256(good.encode()).hexdigest()==SHA[k],k+': not the driving card table this was measured with'
        m=tables(t,k); t=t[:m.start()]+good.replace('x:Key="','x:Key="'+(m[1] or ''),1)+t[m.end():]
    assert FLIP not in t and t.count('<!-- VHO_CarFacing73 --><Grid x:Name="VHO_CarFloor" ')==cards
    i=0
    for _ in range(cards):
        i=t.index('x:Name="VML_PauseThumbnail"',i); j=t.index('>',i)+1; assert t.startswith('<local:FZMaterial.OpacityMask>',j); t=t[:j]+FLIP+t[j:]; i=j
    return t.replace('<!-- VHO_CarFacing73 -->','<!-- VHO_CarFacing79: faces the same way as the driving card -->')
def embers(t):
    i=t.index('<!-- VHO_Embers73 -->'); g=i+len('<!-- VHO_Embers73 -->'); assert t.startswith('<Grid x:Name="VHO_Embers" ',g); t=t[:i]+t[end(t,g,'Grid'):]
    clip='<Grid Width="640" Height="172" UseLayoutRounding="True" HorizontalAlignment="Left" VerticalAlignment="Top" Clip="M -140,0 L 640,0 L 640,188 L -140,188 Z">'
    return rep(t,clip,car_sparks()+clip)                 # in front of the clipped card in the file = drawn first = behind the name and the car, and free to fly past the card edge
DOT=re.compile(r'\s*<Grid Width="(2\.7|2\.1|1\.5)" Height="\1" HorizontalAlignment="Right" VerticalAlignment="Bottom" Opacity="0" IsHitTestVisible="False">')
def profile(t):
    bg='<local:FZMaterial Color="#D00C101B" Preset="{Roundtangle CornerRadius=8}" IsHitTestVisible="False"/>'
    i=t.index(bg); t=rep(t,bg,'<local:FZMaterial Color="#FF000000" IsHitTestVisible="False"/>')
    s=t.index('<StackPanel Orientation="Horizontal">',i); e=end(t,s,'StackPanel'); assert re.match(r'\s*</Viewbox>',t[e:]); b=t[s:e]
    p=b.index('<Grid Width="130" Height="130" Margin="0,0,16,0" VerticalAlignment="Center">'); q=end(b,p,'Grid'); old=b[p:q]
    assert old.count('<Grid.OpacityMask>')==4 and old.count('<local:FZMaterial')==1
    b=b[:p]+'<Grid Width="130" Height="130" Margin="0,0,16,0" VerticalAlignment="Center">'+re.search(r'<local:FZMaterial .*?/>',old,re.S)[0]+'</Grid>'+b[q:]
    b=rep(b,'Xbox draws black into it, so its edge fades out all round.','Full picture, hard edge, on solid black.')
    n=0
    while True:
        m=DOT.search(b)
        if not m: break
        b=b[:m.start()]+b[end(b,b.index('<Grid',m.start()),'Grid'):]; n+=1
    assert n==6,n
    return t[:s]+'<Grid>'+tag_sparks()+b+'</Grid>'+t[e:]

def main(res):
    res=Path(res); hud=(SHIP/'mod__hud__mediapc_UI_Scenes_Anthem_A_Hud.xaml').read_bytes().decode('utf-8').replace('\r\n','\n'); new=[]
    for n in PAUSE+OTHER:
        p=res/('mod_%s.xaml'%n); src=p if p.exists() else SHIP/('mod__%s.xaml'%n.replace('_mediapc','__mediapc'))
        raw=src.read_bytes(); crlf=b'\r\n' in raw; t=raw.decode('utf-8').replace('\r\n','\n')
        if MARK in t: print('already done',p.name); continue
        t=car(t,hud,2 if n.endswith('Shared_Bars') else 1)
        if n in PAUSE: t=embers(t)
        t=profile(t); X.parseString(t.encode('utf-8')); new.append((p,t.replace('\n','\r\n') if crlf else t))
    for p,t in new: p.write_bytes(t.encode('utf-8'))
    print('pausefx79:',len(new),'files')
if __name__=='__main__': main(sys.argv[2])
