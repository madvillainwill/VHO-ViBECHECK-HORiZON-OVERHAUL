"""Darker Wheelspin, a Photo Mode warning, left-side Forza Link pickers, and the title and loading screens.   item_calm81.py <src> <res>"""
import re,sys,os
from pathlib import Path
import xml.dom.minidom as X
GIRLS=os.environ.get('VHO_GIRLS81')=='1'
MARK='VHO_Calm81'; SHIP=Path('work/b79/ship'); STOCK=Path('work/b74/payload/game-ui'); ART=Path(__file__).resolve().parent/'loading79'
ICON='mediapc/UI/Textures/%sdata_bound/Horizon_Map/icons/MapIcons/%s.swatchbin'
def one(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:110]); return t.replace(a,b)
def dim(h,k,floor):
    c=[int(h[-6:][i:i+2],16) for i in(0,2,4)]; return '#FF'+''.join('%02X'%min(255,round(floor+v*k)) for v in c)
def theme(t):
    n=0
    def f(m):
        nonlocal n; n+=1; key,v=m[1],m[2]
        if key.endswith('_Default'): v='#FF131118' if 'A_Default' in key else '#FF0A0A0D'
        else: v=dim(v,.34 if 'Prize' in key else (.17 if 'GradientA' in key else .08),8)
        return '<Color x:Key="%s">%s</Color>'%(key,v)
    t=re.sub(r'<Color\s+x:Key="(A_Color_Tombola(?:Prize)?BackgroundGradient[AB]_\w+)">\s*([^<\s]+)\s*</Color>',f,t); assert n==24,n; return t
def photo(t):
    m=re.search(r'<!-- Time Of Day -->\s*<Control\s+Style="\{StaticResource A_Style_Control_EffectsSpinner\}"\s+Tag="\{local:Loc InGame\.IDS_Label_TimeOfDay\}"\s+DataContext="\{Binding CurrentSettings\.TimeOfDay\}"\s+Visibility="(\{Binding VisTimeOfDay[^"]*)"\s*/>',t); assert m
    i=t.index('<Style x:Key="A_Style_Control_EffectsSpinner"'); j=t.index('<Style x:Key="A_Style_ContentControl_EffectsSpinnerPreset"',i); s=t[i:j]
    s=one(s,'x:Key="A_Style_Control_EffectsSpinner"','x:Key="VHO_Photo81_Spinner"'); s=one(s,'<Setter Property="Color" Value="{StaticResource A_Color_Text_Telemetry}"/>','<Setter Property="Color" Value="#FFFF4A4A"/>',2)
    vis='Visibility="%s"'%m[1]
    row='''<Grid %s><Control Style="{StaticResource VHO_Photo81_Spinner}" Tag="{local:Loc InGame.IDS_Label_TimeOfDay}" DataContext="{Binding CurrentSettings.TimeOfDay}"/><local:FZTextBlock Text="*" FontFamily="Horizon_A" CapHeight="15" Color="#FFFF4A4A" HorizontalAlignment="Left" VerticalAlignment="Center" Margin="7,0,0,0" IsHitTestVisible="False"/></Grid>
<local:FZTextBlock %s Text="* DO NOT SET BACK TO DEFAULT. THE GAME CAN CRASH." FontFamily="Horizon_A" CapHeight="10" Color="#FFFF4A4A" HorizontalAlignment="Left" Margin="20,2,0,8" IsHitTestVisible="False"/>'''%(vis,vis)
    return t[:j]+s+t[j:m.start()]+'<!-- %s: Time Of Day -->'%MARK+row+t[m.end():]
def context(t):
    t=one(t,'HorizontalAlignment="Center"\n','HorizontalAlignment="Left"\n') if 'HorizontalAlignment="Center"\n' in t else re.sub(r'(<StackPanel\s+x:Name="MainContent"\s+)HorizontalAlignment="Center"',r'\1HorizontalAlignment="Left"',t)
    t,n=re.subn(r'<ScrollBar\s+Style="\{StaticResource A_Style_ScrollBar_Default\}".*?</ScrollBar>','<!-- %s: left, tall, no scroll bar -->'%MARK,t,flags=re.S); assert n==1,n
    t,n=re.subn(r'Height="648"(\s+Width="668")',r'Height="810"\1',t); assert n==1,n; return t
def phrase(t):
    a=t.index('<Style x:Key="A_Style_ListBox_QuickChatMenu"'); i=t.index('<Setter Property="EmptyItemStyle">',a); j=t.index('</Setter>',t.index('</Style>',i))+9; t=t[:i]+'<Setter Property="EmptyItemStyle" Value="{x:Null}"/>'+t[j:]
    b=t.index('</Style>',a); s=t[a:b]; s,n=re.subn(r'(Property="Width"\s+Value=)"1560"',r'\1"936"',s); assert n==1,n; s,n=re.subn(r'(Property="MaxHeight"\s+Value=)"672"',r'\1"748"',s); assert n==1,n; t=t[:a]+s+t[b:]
    t,n=re.subn(r'(<Grid\s+x:Name="MainContent"\s+)HorizontalAlignment="Center"',r'\1HorizontalAlignment="Left"',t); assert n==1,n
    t,n=re.subn(r'(x:Name="PART_ItemsSelector_Category"\s+Width=)"1560"',r'\1"1560" HorizontalAlignment="Left"',t); assert n==1,n
    t,n=re.subn(r'(<ScrollBar\s+)(Grid\.Row="2"\s+Grid\.Column="1")',r'\1Visibility="Collapsed" \2',t); assert n==1,n
    return t.replace('<Page.Resources>','<!-- %s: left, three columns, no empty boxes --><Page.Resources>'%MARK,1)
def fps(t):
    i=t.index('x:Key="VHO_FPSTint61"'); j=t.index('</local:MappingConverter>',i); b=t[i:j]; E=re.findall(r'Key="(\d+)" Value="(#\w+)"',b); top=max(int(k) for k,_ in E); D=dict((int(k),v) for k,v in E); assert D[0]=='#FFFFFFFF' and top==119,(D[0],top)
    b=re.sub(r'Key="(\d+)" Value="#\w+"',lambda m:'Key="%s" Value="%s"'%(m[1],D[top-int(m[1])]),b); b=one(b,'Default="#FFB16DFF"','Default="#FFFFFFFF"'); return t[:i]+b+t[j:].replace('</local:MappingConverter>','</local:MappingConverter><!-- %s: violet low, white high -->'%MARK,1)
def line(t):
    i=t.index('<ControlTemplate x:Key="VHO_MessageLine"'); j=t.index('</ControlTemplate>',i)+18
    T=lambda c,x,m:'<local:FZTextBlock Text="{Binding %s}" FontFamily="Horizon_C" CapHeight="8.5" TrackingAdjust="0.28" Color="%s" VerticalAlignment="Center" Margin="%s,0,0,0"%s/>'%(x[0],c,m,x[1])
    t=t[:i]+'<ControlTemplate x:Key="VHO_MessageLine" TargetType="{x:Type Control}"><StackPanel Orientation="Horizontal"><Border Width="3" Height="12" Background="#FFA970FF" VerticalAlignment="Center"/>'+T('#FFFFFFFF',('InstallationMessage',''),8)+T('#FFA970FF',('InstallationProgress, ConverterParameter=fracpercentage, Converter={StaticResource A_NumUnitConverter_ShowUnit_0dp}',' Visibility="{Binding InstallationProgress, Converter={StaticResource A_FZBooleanToVisibilityConverter}}"'),10)+T('#B3FFFFFF',('CustomSubtitle',' Visibility="{Binding CustomSubtitle, Converter={StaticResource A_StringVisConverter}}"'),10)+'</StackPanel></ControlTemplate>'+t[j:]
    m=re.search(r'<Viewbox Grid\.Column="3" Grid\.Row="2" Stretch="Uniform" HorizontalAlignment="Left" VerticalAlignment="Center" Opacity="1"><Grid MinWidth="1" MinHeight="36">(<Control x:Name="A_InstallProgress".*?/>)</Grid></Viewbox>',t,re.S); assert m
    c=one(one(m[1],'HorizontalAlignment="Right"','HorizontalAlignment="Left"'),'Margin="0"','Margin="0"'); t=t[:m.start()]+t[m.end():]
    a='Width="15.5" Height="33" IsHitTestVisible="False"/>'; assert t.count(a)==1
    # beside the FPS number, which keeps the first 118 units of that row
    return t.replace(a,a+'<!-- %s --><Grid Grid.Column="1" Grid.ColumnSpan="2" Grid.Row="4" Style="{StaticResource A_Style_FrameworkElement_LayoutRoot}" Width="Auto" Height="33" HorizontalAlignment="Left" Margin="118,0,0,0" IsHitTestVisible="False">%s</Grid>'%(MARK,c))
PIC='/ForzaUI;component/Textures/Data_Bound/Horizon_Map/icons/MapIcons/%s.png'
def turn(k):
    """opacity of girl k: five seconds each, one after the other"""
    K=''.join('<DiscreteDoubleKeyFrame KeyTime="0:0:%d" Value="%d"/>'%(5*q,q==k) for q in range(3))
    return '<Grid.Style><Style TargetType="Grid"><Setter Property="Opacity" Value="%d"/><Style.Triggers><EventTrigger RoutedEvent="FrameworkElement.Loaded"><local:BeginUIStoryboard><local:UIStoryboard RepeatBehavior="Forever" Duration="0:0:15"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="Opacity">%s</DoubleAnimationUsingKeyFrames></local:UIStoryboard></local:BeginUIStoryboard></EventTrigger></Style.Triggers></Style></Grid.Style>'%(k==0,K)
def girls(t):
    pat=re.compile(r'(<Grid Width="([\d.]+)" Height="([\d.]+)" Margin="([\d.]+),0,0,0" HorizontalAlignment="Left" VerticalAlignment="Top" Opacity="1"><FZMaterial ImageSource="[^"]*VHOg5\.png"[^>]*/></Grid>.*?)(<Canvas>)',re.S)
    def f(m):
        w,h,x=float(m[2]),float(m[3]),float(m[4]); s=h*144/392; still=lambda k,p:'<Grid>%s<Grid Width="%.2f" Height="%s" Margin="%.2f,0,0,0" HorizontalAlignment="Left" VerticalAlignment="Top"><FZMaterial ImageSource="%s" ShouldWaitForImageSource="False" Visibility="{Binding Downloaded, RelativeSource={RelativeSource Self}, Converter={StaticResource A_FZBooleanToVisibilityConverter}}"/></Grid></Grid>'%(turn(k),s,m[3],x+w-s,PIC%p)
        return '<!-- %s girls --><Grid>%s%s</Grid>%s%s'%(MARK,turn(0),m[1],still(1,'VHOm1')+still(2,'VHOm2'),m[5])
    t,n=pat.subn(f,t); assert n==1,n; return t
def loading(t):
    t=line(t); t=one(t,'<RowDefinition Height="900*"/><RowDefinition Height="63*"/>','<RowDefinition Height="872*"/><RowDefinition Height="91*"/>'); return girls(t) if GIRLS else t
def splash(t):
    a='<RowDefinition Height="864*"/><RowDefinition Height="158*"/><RowDefinition Height="58*"/>'; i=t.index('x:Name="LoadingControl"'); assert t[i:].count(a)==1
    t=t[:i]+t[i:].replace(a,'<!-- %s: bigger, sitting on the version line --><RowDefinition Height="848*"/><RowDefinition Height="188*"/><RowDefinition Height="44*"/>'%MARK); return girls(t) if GIRLS else t
def words(t):
    a='RelativeSource={RelativeSource AncestorType=FZMaterial}, Converter={StaticResource A_StringToUpper}}"/>'; assert t.count('{Binding Tag.Skill, '+a)==3
    t=t.replace('{Binding Tag.Skill, '+a,'{Binding Tag.Skill, '+a.replace('A_StringToUpper','VHO_SkillWords81')); i=t.rindex('<Style ',0,t.index('VHO_SkillWords81'))
    return t[:i]+'<!-- %s --><local:StringSubstitutionConverter x:Key="VHO_SkillHomies81"><local:StringSubstitution Find="LINK DRIFT" Replace="HOMIES SLIDING"/></local:StringSubstitutionConverter><MultiConverter x:Key="VHO_SkillWords81"><MultiConverterEntry Converter="{StaticResource A_StringToUpper}" TargetType="{Type String}"/><MultiConverterEntry Converter="{StaticResource VHO_SkillHomies81}" TargetType="{Type String}"/></MultiConverter>'%MARK+t[i:]
def main(src,res):
    res=Path(res); out=[]; rows=(res/'new-resources.tsv').read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in rows else '\n'; add=[]
    def do(name,f,frm=None,new=None):
        p=res/name; raw=(p if p.exists() else (frm or SHIP/name.replace('mod_','mod__',1).replace('_mediapc','__mediapc',1))).read_bytes(); bom=raw[:3]==b'\xef\xbb\xbf'; crlf=b'\r\n' in raw; t=raw.decode('utf-8-sig').replace('\r\n','\n')
        if MARK in t: return
        t=f(t); t=t if MARK in t else re.sub(r'(<ResourceDictionary[^>]*>)',r'\1<!-- %s -->'%MARK,t,count=1); assert MARK in t,name; X.parseString(t.encode('utf-8')); out.append((p,(b'\xef\xbb\xbf' if bom else b'')+(t.replace('\n','\r\n') if crlf else t).encode('utf-8')))
        if new: add.append(name+'\t'+new)
    for c in('Default','Deuteranopia','HighContrast','Protanopia','Tritanopia'): do('mod_mono_mediapc_UI_Resources_Anthem_Global_Theme_%s.xaml'%c,theme)
    for n,f in(('A_PhotoMode',photo),('A_QuickChatContextSelect',context)): do('mod_mono_mediapc_UI_Scenes_Anthem_%s.xaml'%n,f,STOCK/('Scenes/Anthem/%s.xaml'%n),'mod:mono:mediapc/UI/Scenes/Anthem/%s.xaml'%n)
    for o in('mono','left4'): do('mod_%s_mediapc_UI_Scenes_Anthem_A_QuickChatPhraseSelectPopup.xaml'%o,phrase)
    do('mod_hud_mediapc_UI_Scenes_Anthem_A_NotificationLayer.xaml',fps); do('mod_hud_mediapc_UI_Scenes_Anthem_Loading.xaml',loading); do('mod_startlist_mediapc_UI_Scenes_Anthem_A_Splash.xaml',splash)
    do('mod_skillhud_mediapc_UI_Controls_HUDSkillControl.xaml',words)
    if GIRLS:
        for n,pic in(('VHOm1','softgoth'),('VHOm2','egirl')):
            for big in('','hires/'):
                rel=ICON%(big,n); f='mod_hud_'+rel.replace('/','_'); out.append((res/f,(ART/(pic+'.swatchbin')).read_bytes())); add.append(f+'\tmod:hud:'+rel)
    for p,b in out: p.write_bytes(b)
    have=rows.replace('\r\n','\n').split('\n'); rows=rows if rows.endswith('\n') or not rows else rows+nl; rows+=''.join(a+nl for a in add if a not in have); (res/'new-resources.tsv').write_bytes(rows.encode('utf-8'))
    print('calm81: ok',len(out),'files',('with' if GIRLS else 'without'),'the two extra girls')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
