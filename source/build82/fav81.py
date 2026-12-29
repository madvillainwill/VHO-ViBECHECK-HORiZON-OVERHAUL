"""Red border on favorite cars in the dark menus.   item_fav81.py <src> <res>"""
import sys
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_Fav81'; NAME='mod_mono_mediapc_UI_Resources_Anthem_Shared_CarSelect.xaml'; KEY='mod:mono:mediapc/UI/Resources/Anthem/Shared_CarSelect.xaml'
SHIP=Path('work/b79/ship/mod__mono__mediapc_UI_Resources_Anthem_Shared_CarSelect.xaml')
W,H,L,T,PER=308,170,70,3,5.0
def leg(horizontal,far,back,a,b):
    """one side of the photo: a 70 long streak from outside the corner to outside the next one, between seconds a and b"""
    size='Width="%d" Height="%d"'%((L,T) if horizontal else (T,L)); al=('HorizontalAlignment="Left" VerticalAlignment="%s"'%('Bottom' if back else 'Top')) if horizontal else ('HorizontalAlignment="%s" VerticalAlignment="Top"'%('Left' if back else 'Right'))
    p,q=(far,-L) if back else (-L,far); s0,s1=((1,0) if back else (0,1)); ax='X' if horizontal else 'Y'
    pt=(lambda v:'%d,0.5'%v) if horizontal else (lambda v:'0.5,%d'%v); k=lambda t,v:'<LinearDoubleKeyFrame KeyTime="0:0:%.2f" Value="%g"/>'%(t,v)
    return ('<Grid %s %s><Grid.RenderTransform><TranslateTransform %s="%g"/></Grid.RenderTransform><Grid.OpacityMask><LinearGradientBrush StartPoint="%s" EndPoint="%s"><GradientStop Offset="0" Color="#00FFFFFF"/><GradientStop Offset="0.7" Color="#99FFFFFF"/><GradientStop Offset="1" Color="#FFFFFFFF"/></LinearGradientBrush></Grid.OpacityMask>'
     '<FrameworkElement.Triggers><EventTrigger RoutedEvent="FrameworkElement.Loaded"><local:BeginUIStoryboard><local:UIStoryboard Duration="0:0:%.2f" RepeatBehavior="Forever"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="(UIElement.RenderTransform).(TranslateTransform.%s)">%s</DoubleAnimationUsingKeyFrames></local:UIStoryboard></local:BeginUIStoryboard></EventTrigger></FrameworkElement.Triggers><local:FZMaterial Color="#FFFFD9DC"/></Grid>'
     %(size,al,ax,p,pt(s0),pt(s1),PER,ax,(k(0,p) if a else '')+k(a,p)+k(b,q)+(k(PER,q) if b<PER else '')))
def block():
    t=2.*(W+H); a=PER*W/t; b=PER*(W+H)/t; c=PER*(2*W+H)/t
    return ('<!-- %s --><Grid IsHitTestVisible="False" ClipToBounds="True" Visibility="{Binding IsFavorite, Converter={StaticResource A_FZBooleanToVisibilityConverter}, FallbackValue=Collapsed}"><local:FZMaterial Preset="{RoundtangleStroke CornerRadius=0, Thickness=%d}" Color="#FFD3122E"/>'%(MARK,T)
      +leg(True,W,False,0,a)+leg(False,H,False,a,b)+leg(True,W,True,b,c)+leg(False,H,True,c,PER)+'</Grid>')
res=Path(sys.argv[2]); p=res/NAME; raw=(p if p.exists() else SHIP).read_bytes(); t=raw.decode('utf-8')
if MARK not in t:
    a='<local:FZMaterial Preset="{RoundtangleStroke CornerRadius=0, Thickness=2}" Color="#FF000000" IsHitTestVisible="False"/></Grid>'; i=t.index('x:Key="A_DataTemplate_CarSelectCarouselItem"'); i=t.index(a,i); assert t.count(a)==1
    t=t[:i+len(a)-7]+block()+t[i+len(a)-7:]; X.parseString(t.lstrip('\ufeff').encode('utf-8'))
p.write_bytes(t.encode('utf-8')); q=res/'new-resources.tsv'; r=q.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in r else '\n'
if KEY not in r: q.write_bytes((r+('' if r.endswith('\n') or not r else nl)+NAME+'\t'+KEY+nl).encode('utf-8'))
print('fav81: ok')
