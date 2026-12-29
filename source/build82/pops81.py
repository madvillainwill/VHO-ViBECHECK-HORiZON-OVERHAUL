"""Pop-in characters on the skill feed and the car card, and a darker card at night.   item_pops81.py <src> <res>"""
import re,sys
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_Pops81'; IC='/ForzaUI;component/Textures/Data_Bound/Horizon_Map/icons/MapIcons/%s.png'
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:120]); return t.replace(a,b)
VIS='ShouldWaitForImageSource="False" Visibility="{Binding Downloaded, RelativeSource={RelativeSource Self}, Converter={StaticResource A_FZBooleanToVisibilityConverter}}"'
def pop(pic,x,y,h,angle,period,at,flip=0,stay=4.2):
    k=lambda s,v:'<LinearDoubleKeyFrame KeyTime="0:%d:%05.2f" Value="%g"/>'%(s//60,s%60,v)
    down=h*.55
    rise=[(0,down),(at,down),(at+.26,-5),(at+.4,0),(at+stay,0),(at+stay+.3,down),(period,down)]; fade=[(0,0),(at,0),(at+.08,1),(at+stay+.2,1),(at+stay+.3,0),(period,0)]
    tr='<DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="%s">%s</DoubleAnimationUsingKeyFrames>'
    return ('<Grid Width="%.1f" Height="%g" Margin="%g,%g,0,0" HorizontalAlignment="Left" VerticalAlignment="Top" Opacity="0" RenderTransformOrigin="0.5,1" IsHitTestVisible="False"><Grid.RenderTransform><TransformGroup><ScaleTransform ScaleX="%d" ScaleY="1"/><RotateTransform Angle="%g"/><TranslateTransform/></TransformGroup></Grid.RenderTransform>'
     '<FrameworkElement.Triggers><EventTrigger RoutedEvent="FrameworkElement.Loaded"><local:BeginUIStoryboard><local:UIStoryboard Duration="0:%d:%05.2f" RepeatBehavior="Forever">'%(h*240/392,h,x-h*120/392,y-h,-1 if flip else 1,angle,period//60,period%60)
     +tr%('Opacity',''.join(k(*q) for q in fade))+tr%('(UIElement.RenderTransform).(TransformGroup.Children)[2].(TranslateTransform.Y)',''.join(k(*q) for q in rise))
     +'</local:UIStoryboard></local:BeginUIStoryboard></EventTrigger></FrameworkElement.Triggers><local:FZMaterial ImageSource="%s" %s/></Grid>'%(IC%pic,VIS))
BOX='<!-- %s --><Grid ZPanel.ZIndex="%%d" Width="600" Height="600" Margin="{Binding CarId, Converter={StaticResource VHO_FloorAt}}" HorizontalAlignment="Left" VerticalAlignment="Top" IsHitTestVisible="False" Visibility="{Binding Visibility, ElementName=VML_DrivingThumbnail, FallbackValue=Collapsed}">%%s</Grid>'%MARK
# the front tyre stands on 300,300 of this box; the roof is about 100 above it, the car runs to about 450
BACK=[pop('VHOm1',352,254,132,3,71,9),pop('VHOg1',414,260,136,8,97,38),pop('VHOm2',388,254,130,-4,113,76,1)]
FRONT=[pop('VHOg4',192,268,104,-9,139,120)]   # she sits on the model name, the letters across her lap
NIGHT='<Style TargetType="Grid"><Setter Property="Opacity" Value="0"/><Style.Triggers><DataTrigger Binding="{Binding DataContext.AreHeadlightsOn, ElementName=VCCC_Speedo, FallbackValue=False}" Value="True"><Setter Property="Opacity" Value="%s"/></DataTrigger></Style.Triggers></Style>'
def streak(w,h):
    return ('<Grid Width="%g" Height="%g" Canvas.Left="%g" Canvas.Top="%g" IsHitTestVisible="False"><Grid.OpacityMask><RadialGradientBrush Center="0.5,0.5" GradientOrigin="0.5,0.5" RadiusX="0.5" RadiusY="0.5"><GradientStop Offset="0" Color="#E6FFFFFF"/><GradientStop Offset="0.25" Color="#66FFFFFF"/><GradientStop Offset="1" Color="#00FFFFFF"/></RadialGradientBrush></Grid.OpacityMask><local:FZMaterial Color="#FFF4F8FF"/></Grid>'%(w,h,-w/2,-h/2))
def hud(t):
    if MARK in t: return t
    a='<Grid x:Name="VHO_CarName"'; t=rep(t,a,BOX%(1,''.join(BACK))+a)
    # night: the car's own picture once more, in black, half see-through, inside the same soft floor cut
    i=t.index('x:Name="VHO_CarFloor"'); m=re.compile(r'<(?:local:)?FZMaterial x:Name="VML_DrivingThumbnail".*?</(?:local:)?FZMaterial>',re.S).search(t,i); assert m and m.start()-i<1300
    c=rep(m[0],' x:Name="VML_DrivingThumbnail"',' Color="#FF000000"'); t=t[:m.end()]+'<Grid IsHitTestVisible="False"><Grid.Style>'+NIGHT%'0.5'+'</Grid.Style>'+c+'</Grid>'+t[m.end():]
    i=t.index('<Grid x:Name="VML_Headlights"'); j=t.index('</Grid><!-- VHO_Fx81',i); s=t[i:j]
    # the installer swaps the lamp block word for word (lighting option), so the streaks stand beside it, on the same points
    tag=re.match(r'<Grid x:Name="VML_Headlights"[^>]*>',s)[0]; g=re.findall(r'<Grid Width="\{Binding CarId, Converter=\{StaticResource VHO_Lamp(?:Far)?Wide\}\}"[^>]*><Canvas Width="0"[^>]*>',s); assert len(g)==2,len(g)
    z=tag.replace('VML_Headlights','VHO_Streak81')+'<Grid.Style>'+NIGHT%'1'+'</Grid.Style>'+g[0]+streak(64,2.2)+'</Canvas></Grid>'+g[1]+streak(120,3.2)+'</Canvas></Grid></Grid>'; j+=len('</Grid>'); t=t[:j]+z+t[j:]
    i=t.index('<Grid x:Name="VML_Headlights"'); return t[:i]+BOX%(2,FRONT[0])+t[i:]
def skill(t):
    if MARK in t: return t
    i=t.index('<Canvas x:Name="VHO_Pop"'); j=t.index('x:Name="VHO_PopJ4"',i); j=t.index('</Canvas>',j); s=t[i:j]
    def swap(name,pic,n=1):
        nonlocal s
        a=s.index('x:Name="%s"'%name); b=s.index('.png"',a); c=s.rindex('/',a,b); s=s[:c+1]+pic+s[b:]
    for k in range(1,5): swap('VHO_PopL%d'%k,'VHOm1'); swap('VHO_PopJ%d'%k,'VHOm2')
    swap('VHO_PopLenore','VHOm1'); assert 'VHOn' not in s
    s=rep(s,'x:Name="VHO_PopLenore" Canvas.Left="-94" Canvas.Top="-104" Width="100" Height="128"','x:Name="VHO_PopLenore" Canvas.Left="-82" Canvas.Top="-100" Width="76" Height="124.13"')
    S=1.2; spot={'VHO_PopPeace':0,'VHO_PopLenore':-64,'VHO_PopSit':-24,'VHO_PopJump':-96}
    def big(m):
        n,l,tp,w,h=m[1],float(m[2]),float(m[3]),float(m[4]),float(m[5]); return 'x:Name="%s" Canvas.Left="%g" Canvas.Top="%g" Width="%g" Height="%g"'%(n,round(l-w*(S-1)/2+spot.get(n,0),2),round(tp-h*(S-1),2),round(w*S,2),round(h*S,2))
    s,n=re.subn(r'x:Name="(VHO_Pop(?:Kiss|Peace|Lenore|Sit|Jump))" Canvas\.Left="(-?[\d.]+)" Canvas\.Top="(-?[\d.]+)" Width="([\d.]+)" Height="([\d.]+)"',big,s); assert n==5,n
    t=t[:i]+'<!-- %s -->'%MARK+s+t[j:]
    # no ten empty seconds between two turns
    for a,b,k in(('0:0:20.00','0:0:29.70','1'),('0:0:20.30','0:0:30.00','1'),('0:0:50.00','0:0:59.70','2'),('0:0:50.30','0:1:00.00','2'),('0:1:20.00','0:1:29.70','3'),('0:1:20.30','0:1:30.00','3'),('0:1:50.00','0:1:59.70','4')):
        x=t.index('<Style x:Key="VHO_Style_Turn%s"'%k); y=t.index('</Style>',x); z=t[x:y]; t=t[:x]+rep(z,'KeyTime="%s"'%a,'KeyTime="%s"'%b)+t[y:]
    x=t.index('<Style x:Key="VHO_Style_Turn4"'); y=t.index('</Style>',x); z=rep(t[x:y],'<LinearDoubleKeyFrame KeyTime="0:1:50.30" Value="0"/>',''); return t[:x]+z+t[y:]
def main(res):
    for f,g in(('mod_hud_mediapc_UI_Scenes_Anthem_A_Hud.xaml',hud),('mod_skillhud_mediapc_UI_Controls_HUDSkillControl.xaml',skill)):
        p=Path(res)/f; raw=p.read_bytes(); crlf=b'\r\n' in raw; t=g(raw.decode('utf-8-sig').replace('\r\n','\n')); X.parseString(t.encode('utf-8'))
        p.write_bytes((b'\xef\xbb\xbf' if raw[:3]==b'\xef\xbb\xbf' else b'')+(t.replace('\n','\r\n') if crlf else t).encode('utf-8'))
    print('pops81: ok')
if __name__=='__main__': main(sys.argv[2])
