"""Pause menu: map corner, icons and dimming.
 9  Settings and Exit Game get a line gear and a power sign, on the left where the other rows have their arrow.
10+15  GAME PAUSED, the region and the time of day are one small block directly above the world map.
11  A thin violet to teal border round the world map with ONE comet running round it; brighter under the mouse and while the Map row is picked.
13  The game behind the pause menu is darker. The layer sits under every menu, the map and the car card.
Usage: item_pausemap79.py <src> <res>"""
import sys
from math import sin,cos,pi,radians
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_PauseMap79'
F='mod_%s_mediapc_UI_Scenes_Anthem_A_PauseMenu.xaml'
DIM='#73000000'                    # 45% black on top of the vignette the installer adds
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:110]); return t.replace(a,b)
def cut(t,a,b,new):                # replaces from a up to and including b
    assert t.count(a)==1,(t.count(a),a[:110]); i=t.index(a); j=t.index(b,i)+len(b); return t[:i]+new+t[j:]

# ---- icons: only M, L and Z, filled even-odd, like the gear that ships today. 32 x 32 box, lines as heavy as the arrows (3.4)
def poly(p): return 'M'+' L'.join('%.2f,%.2f'%q for q in p)+' Z'
def at(r,deg,c=16.0): return (c+r*sin(radians(deg)),c-r*cos(radians(deg)))
def circle(r,n=32): return poly([at(r,i*360.0/n) for i in range(n)])
def gear():
    out=[]; inn=[]; n=8
    for k in range(n):
        m=k*360.0/n
        for r,d in((11.6,-13.5),(15.8,-9.2),(15.8,9.2),(11.6,13.5)): out.append(at(r,m+d))
    return poly(out)+' '+circle(7.4)
def power():
    a=[-140+i*280.0/40 for i in range(41)]                       # open at the top
    r0,r1=10.6,14.0; c=17.4
    ring=[at(r1,180+d,16) for d in a]+[at(r0,180+d,16) for d in reversed(a)]
    ring=[(x,y+c-16) for x,y in ring]
    return poly(ring)+' '+poly([(14.3,1.2),(17.7,1.2),(17.7,16.4),(14.3,16.4)])
GEAR,POWER=gear(),power()
def icon(d): return '<Path Data="%s" Fill="#FFFFFFFF" Width="32" Height="32" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="6.5,0,0,0" IsHitTestVisible="False"/><!-- %s -->'%(d,MARK)

# ---- the comet: one needle, four edges, one lap, then a short rest
W,H=541.2,723.25; L,TH=190.0,5.0; V=575.0; REST='0:0:6'
def comet():
    def t(s): return '0:0:%.3f'%s
    lap=[]; at0=0.0
    # edge, size, needle (head is the thick end, flat side on the border), gradient, axis, start, end
    for name,n,box,data,grad,ax,a,b in(
     ('Top',W,'Width="%g" Height="%g" HorizontalAlignment="Left" VerticalAlignment="Top"'%(L,TH),'M0,0 L%g,0 L%g,%g Z'%(L,L,TH),'0,0.5|1,0.5','X',-L,W),
     ('Right',H,'Width="%g" Height="%g" HorizontalAlignment="Right" VerticalAlignment="Top"'%(TH,L),'M%g,0 L%g,%g L0,%g Z'%(TH,TH,L,L),'0.5,0|0.5,1','Y',-L,H),
     ('Bottom',W,'Width="%g" Height="%g" HorizontalAlignment="Left" VerticalAlignment="Bottom"'%(L,TH),'M%g,%g L0,%g L0,0 Z'%(L,TH,TH),'1,0.5|0,0.5','X',W,-L),
     ('Left',H,'Width="%g" Height="%g" HorizontalAlignment="Left" VerticalAlignment="Top"'%(TH,L),'M0,%g L0,0 L%g,0 Z'%(L,TH),'0.5,1|0.5,0','Y',H,-L)):
        s,e=grad.split('|'); end=at0+(n+L)/V
        first='' if at0==0 else '<DiscreteDoubleKeyFrame KeyTime="%s" Value="%g"/>'%(t(at0),a)
        lap.append(f'''<Grid x:Name="VHO_MapComet79{name}" {box}>
    <Grid.RenderTransform><TranslateTransform {ax}="{a:g}"/></Grid.RenderTransform>
    <FrameworkElement.Triggers><EventTrigger RoutedEvent="FrameworkElement.Loaded"><local:BeginUIStoryboard>
        <local:UIStoryboard RepeatBehavior="Forever" Duration="{REST}"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="(UIElement.RenderTransform).(TranslateTransform.{ax})">
            <DiscreteDoubleKeyFrame KeyTime="0:0:0" Value="{a:g}"/>{first}<LinearDoubleKeyFrame KeyTime="{t(end)}" Value="{b:g}"/>
        </DoubleAnimationUsingKeyFrames></local:UIStoryboard>
    </local:BeginUIStoryboard></EventTrigger></FrameworkElement.Triggers>
    <Path Data="{data}" IsHitTestVisible="False"><Path.Fill><LinearGradientBrush StartPoint="{s}" EndPoint="{e}"><GradientStop Offset="0" Color="#00A970FF"/><GradientStop Offset="0.28" Color="#FFA970FF"/><GradientStop Offset="0.86" Color="#FF26E0C4"/><GradientStop Offset="0.94" Color="#FFFFFFFF"/><GradientStop Offset="1" Color="#FFFFFFFF"/></LinearGradientBrush></Path.Fill></Path>
</Grid>''')
        at0+=n/V
    return '\n'.join(lap)
def rim(thick,a,b): return f'<Border BorderThickness="{thick}" CornerRadius="0" IsHitTestVisible="False"><Border.BorderBrush><LinearGradientBrush StartPoint="0,0" EndPoint="1,1"><GradientStop Offset="0" Color="{a}"/><GradientStop Offset="1" Color="{b}"/></LinearGradientBrush></Border.BorderBrush></Border>'
def border():
    return f'''<!-- {MARK}: the border says "click me" -->
                    {rim('1.6','#99A970FF','#9926E0C4')}
                    <Grid IsHitTestVisible="False"><Grid.Style><Style TargetType="Grid"><Setter Property="Visibility" Value="Collapsed"/><Style.Triggers><DataTrigger Binding="{{Binding IsKeyboardFocusWithin, ElementName=PART_Button_Campaign_Map}}" Value="True"><Setter Property="Visibility" Value="Visible"/></DataTrigger></Style.Triggers></Style></Grid.Style>{rim('3','#FFC9A6FF','#FF6FF2DE')}</Grid>
                    <Grid x:Name="VHO_MapComet79" ClipToBounds="True" IsHitTestVisible="False">
{comet()}
                    </Grid>'''

# ---- above the map
SH='<FZTextBlock.Effect><DropShadowEffect ShadowDepth="0" BlurRadius="3" Color="#FF000000"/></FZTextBlock.Effect>'
def where():
    page='RelativeSource={RelativeSource AncestorType=Page}'
    pic=lambda b:'<FZMaterial Height="22" Width="22" Margin="0,0,8,0" VerticalAlignment="Center" ImageSource="{Binding %s}"><FZMaterial.Preset><FZMaterialPresetRoundtangle Saturation="0"/></FZMaterial.Preset></FZMaterial>'%b
    fit='<Viewbox MaxWidth="240" Stretch="Uniform" StretchDirection="DownOnly" HorizontalAlignment="Left"%s>'
    return f'''<!-- {MARK}: one block above the map -->
                    <Grid x:Name="VML_WhereLine" HorizontalAlignment="Left" VerticalAlignment="Bottom" Margin="4,0,0,739.25" IsHitTestVisible="False"><StackPanel Orientation="Vertical" HorizontalAlignment="Left">
                     <StackPanel Orientation="Horizontal" HorizontalAlignment="Left"><Border Width="3" Height="13" Background="#FFA970FF" VerticalAlignment="Center"/><Border Width="3" Height="13" Margin="4,0,10,0" Background="#FF26E0C4" VerticalAlignment="Center"/><FZTextBlock Text="GAME PAUSED" FontFamily="Horizon_A" CapHeight="13" TrackingAdjust="0.12" Color="#FFD9C2FF" TextWrapping="NoWrap" VerticalAlignment="Center">{SH}</FZTextBlock></StackPanel>
                     {fit%' Margin="0,11,0,0"'}<FZTextBlock Name="LocationText" Text="{{Binding WorldMapTileDescription, {page}, Converter={{StringToUpper}}}}" FontFamily="Horizon_C" CapHeight="18" Color="#FFFFFFFF" TextWrapping="NoWrap" VerticalAlignment="Center" Margin="0">{SH}</FZTextBlock></Viewbox>
                     {fit%' Margin="0,9,0,0"'}<StackPanel Orientation="Horizontal">{pic('VisualSeason, '+page+', Converter={StaticResource A_Converter_Season_To_FooterIcon}')}{pic('CurrentWeather, '+page+', Converter={StaticResource A_Converter_UIWeatherType_To_Icon}')}<FZTextBlock Name="TimeOfDayText" Text="{{Binding CurrentTimeOfDay, {page}, Converter={{StaticResource A_Converter_TimeOfDay_To_String}}}}" FontFamily="Horizon_C" CapHeight="14" Color="#FFE5E7EC" TextWrapping="NoWrap" VerticalAlignment="Center" Margin="2,0,0,0">{SH}</FZTextBlock></StackPanel></Viewbox>
                    </StackPanel></Grid>'''

def dim(t): return rep(t,'<FZMaterial Color="#00000000" IsHitTestVisible="False"/>\n        <FZMaterialGlassCapture/>','<FZMaterial Color="%s" IsHitTestVisible="False"/><!-- %s: the game behind the menu -->\n        <FZMaterialGlassCapture/>'%(DIM,MARK))
def left4(t):
    t=dim(t)
    for d,p in(('M10,0 L14,0 L15,3',GEAR),('M1,1 L14,1 L14,7',POWER)):
        t=cut(t,'<Viewbox Width="28" Height="28" HorizontalAlignment="Right" VerticalAlignment="Center" Margin="0,0,20,0" IsHitTestVisible="False"><Path Fill="#D9FFFFFF" Data="'+d,'</Viewbox>',icon(p))
    t=cut(t,'<Grid x:Name="VML_WhereLine"','</StackPanel></Viewbox></Grid>\n','')
    t=rep(t,'<Grid OpacityMask="{StaticResource VML_Brush_MapFrameFade}" IsHitTestVisible="False"><FZMaterial Preset="{RoundtangleStroke CornerRadius=0, Thickness=1.023}" Color="#BF000000"/></Grid>',border())
    t=rep(t,'<Grid x:Name="VML_MapHover" OpacityMask="{StaticResource VML_Brush_MapFrameFade}" IsHitTestVisible="False" Visibility="Collapsed"><FZMaterial Preset="{RoundtangleStroke CornerRadius=0, Thickness=1.35}" Color="#FF76EDD5"/></Grid>','<Grid x:Name="VML_MapHover" IsHitTestVisible="False" Visibility="Collapsed">%s</Grid>'%rim('3','#FFC9A6FF','#FF6FF2DE'))
    i=t.index('x:Name="VML_StickyMap"'); a='</ControlTemplate></FZButton.Template></FZButton>\n                    </Grid>\n'
    j=t.index(a,i)+len(a); assert t[j:].lstrip().startswith('</Grid>')
    return t[:j]+'                    '+where()+'\n'+t[j:]
def pause4(t):
    t=dim(t)
    for d,p in(('M10,0 L14,0 L15,3',GEAR),('M1,1 H14 V7',POWER)):
        t=cut(t,'<Path Fill="White" Data="'+d,'/>','<Path Fill="White" Width="32" Height="32" Data="%s"/><!-- %s -->'%(p,MARK))
    return t
def mono(t):
    a='<Control Style="{StaticResource A_Style_Control_ScreenBackground}" />'
    return rep(t,a,a+'\n        <FZMaterial Color="%s" IsHitTestVisible="False"/><!-- %s: the game behind the menu -->'%(DIM,MARK))
def main(res):
    new=[]
    for n,f in(('left4',left4),('pause4',pause4),('mono',mono)):
        p=Path(res)/(F%n); raw=p.read_bytes(); crlf=b'\r\n' in raw; t=raw.decode('utf-8').replace('\r\n','\n')
        if MARK in t: print('already done',p.name); continue
        t=f(t); X.parseString(t.encode('utf-8')); new.append((p,t.replace('\n','\r\n') if crlf else t))
    for p,t in new: p.write_bytes(t.encode('utf-8'))
    print('pausemap79:',len(new),'files')
if __name__=='__main__': main(sys.argv[2])
