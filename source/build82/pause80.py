"""Pause menu: one hot line under the car, short sparks, icons next to their buttons.   item_pause80.py <src> <res>"""
import math,random,re,sys
from pathlib import Path
import xml.dom.minidom as X
sys.path.insert(0,str(Path(__file__).resolve().parent))
from item_pausefx79 import spark,end,keys,G,tint,PAUSE
MARK='VHO_Pause80'; HUD='mod_hud_mediapc_UI_Scenes_Anthem_A_Hud.xaml'
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:110]); return t.replace(a,b)
CYC=6.4; T0=.5
def track():
    """points from the rear tyre's foot (0,0): x to the right, y down. Front wheel is about 124 left and 26 lower on a middling car, the sill lies between them."""
    p=[]; el=lambda cx,cy,rx,ry,a,b,n:[(cx+rx*math.sin(math.radians(a+(b-a)*i/n)),cy+ry*math.cos(math.radians(a+(b-a)*i/n))) for i in range(n+1)]
    p+=el(-124,3,29,25,-80,48,8); p+=[(-92,17),(-60,11),(-28,5)]; p+=el(1,-17,18,20,-40,100,9); return p
def runner():
    P=track(); D=[0]
    for a,b in zip(P,P[1:]): D.append(D[-1]+math.dist(a,b))
    L=D[-1]; V=330.0; o=''
    def at(d):
        d=max(0,min(L,d))
        for i in range(len(P)-1):
            if d<=D[i+1]: q=(d-D[i])/(D[i+1]-D[i]); a,b=P[i],P[i+1]; return a[0]+(b[0]-a[0])*q,a[1]+(b[1]-a[1])*q,math.degrees(math.atan2(b[1]-a[1],b[0]-a[0]))
        return P[-1]+(0,)
    # 9 short pieces follow each other round the bends: a white head, then violet and teal thinning out
    n=9; step=9.0
    for i in range(n):
        lag=i*step; w,h=19.0,round(3.4-.3*i,1); c=('FFFFFFFF','FFFFFFFF','FFE3D2FF','FFC9A6FF','F0A970FF','D89680F7','B071A0E6','804CC0D5','5026E0C4')[i]
        ds=[k*L/16 for k in range(17)]; X_,Y_,A_=[],[],[]; prev=None
        for d in ds:
            x,y,a=at(d)
            if prev is not None:
                while a-prev>180: a-=360
                while a-prev<-180: a+=360
            prev=a; t=T0+(d+lag)/V; X_.append((t,x)); Y_.append((t,y)); A_.append((t,a))
        t0,t1=X_[0][0],X_[-1][0]; b=(keys(G+'[1].(TranslateTransform.X)',X_)+keys(G+'[1].(TranslateTransform.Y)',Y_)+keys(G+'[0].(RotateTransform.Angle)',A_)
          +keys('Opacity',[(0,0),(t0,0),(t0+.07,1),(t1-.05,1),(t1+.03,0),(CYC-.05,0)]))
        o+=('<Grid Canvas.Left="%g" Canvas.Top="%g" Width="%g" Height="%g" Opacity="0" RenderTransformOrigin="0.5,0.5" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup><RotateTransform/><TranslateTransform/></TransformGroup></Grid.RenderTransform>'%(-w/2,-h/2,w,h)
           +'<FrameworkElement.Triggers><EventTrigger RoutedEvent="FrameworkElement.Loaded"><local:BeginUIStoryboard><local:UIStoryboard Duration="0:0:%.2f" RepeatBehavior="Forever">%s</local:UIStoryboard></local:BeginUIStoryboard></EventTrigger></FrameworkElement.Triggers>'%(CYC,b)
           +'<Path Data="M 0,%g L %g,0 L %g,%g L %g,%g Z" Fill="#%s" Stretch="None" IsHitTestVisible="False"/></Grid>'%(h/2,w*.7,w,h/2,w*.7,h,c))
    r=random.Random(82); hit=T0+L/V-.16; s=''
    for i in range(5): s+=spark(r,150+r.uniform(4,18),150+r.uniform(-22,-4),34+i*13+r.uniform(-4,4),r.uniform(52,92),r.uniform(15,25),tint(r),[round(hit+i*.035,2)],r.uniform(.26,.4),CYC,hot=i%2==0)
    q=T0+(at(0) and D[8]*.5)/V                                # two tiny ones where the line leaves the front wheel
    for i in range(2): s+=spark(r,40+i*6,176,58+i*16,r.uniform(24,36),r.uniform(10,14),tint(r),[round(q+.1+i*.05,2)],.24,CYC,hot=i==0)
    return o+'<Grid Canvas.Left="-150" Canvas.Top="-150" Width="300" Height="300" IsHitTestVisible="False">%s</Grid>'%s
def sparks(tyre):
    return ('<!-- %s: one line round the wheels --><Grid x:Name="VHO_Sparks79" ZPanel.ZIndex="3" Width="640" Height="172" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False"><Grid.Resources>%s</Grid.Resources>'%(MARK,tyre)
      +'<Canvas Width="0" Height="0" Margin="{Binding CarId, Converter={StaticResource VHO_TireAt}}" HorizontalAlignment="Left" VerticalAlignment="Top">%s</Canvas></Grid>'%runner())
def card(t,tyre):
    i=t.index('<!-- VHO_PauseFx79 --><Grid x:Name="VHO_Sparks79"'); g=t.index('<Grid',i); e=end(t,g,'Grid'); t=t[:i]+t[e:]
    j=t.index('<Grid Width="640" Height="172" UseLayoutRounding="True"',i-5); e=end(t,j,'Grid')
    return t[:e]+sparks(tyre)+t[e:]                           # after the card grid = in front of the car
def icons(t):
    a='Width="32" Height="32" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="6.5,0,0,0" IsHitTestVisible="False"/><!-- VHO_PauseMap79 -->'
    return rep(t,a,a.replace('6.5,0,0,0','ICON'),2)
FADE='OpacityMask="{StaticResource VML_Brush_MapFrameFade}"'
LINE='<Grid %s IsHitTestVisible="False"><FZMaterial Preset="{RoundtangleStroke CornerRadius=0, Thickness=1.023}" Color="#BF000000"/></Grid>'%FADE
def border(t):
    i=t.index('<!-- VHO_PauseMap79: the border says "click me" -->'); a=t.index('<Border BorderThickness="1.6"',i); t=t[:a]+LINE+t[end(t,a,'Border'):]
    t=rep(t,'<Grid IsHitTestVisible="False"><Grid.Style><Style TargetType="Grid"><Setter Property="Visibility" Value="Collapsed"/><Style.Triggers><DataTrigger Binding="{Binding IsKeyboardFocusWithin, ElementName=PART_Button_Campaign_Map}"','<Grid %s IsHitTestVisible="False"><Grid.Style><Style TargetType="Grid"><Setter Property="Visibility" Value="Collapsed"/><Style.Triggers><DataTrigger Binding="{Binding IsKeyboardFocusWithin, ElementName=PART_Button_Campaign_Map}"'%FADE)
    return rep(t,'<Grid x:Name="VML_MapHover" IsHitTestVisible="False"','<Grid x:Name="VML_MapHover" %s IsHitTestVisible="False"'%FADE)
def main(res):
    res=Path(res); hud=(res/HUD).read_bytes().decode('utf-8').replace('\r\n','\n'); new=[]
    tyre=re.search(r'<local:MappingConverter x:Key="VHO_TireAt".*?</local:MappingConverter>',hud,re.S)[0]
    for n in PAUSE:
        p=res/('mod_%s.xaml'%n); raw=p.read_bytes(); crlf=b'\r\n' in raw; t=raw.decode('utf-8').replace('\r\n','\n')
        if MARK in t: print('already done',p.name); continue
        t=card(t,tyre)
        if n.startswith('left4'): t=border(icons(t)).replace('Margin="ICON"','Margin="%s"'%ICON)
        X.parseString(t.encode('utf-8')); new.append((p,t.replace('\n','\r\n') if crlf else t))
    for p,t in new: p.write_bytes(t.encode('utf-8'))
    print('pause80:',len(new),'files')
ICON='34,0,0,0'
if __name__=='__main__': main(sys.argv[2])
