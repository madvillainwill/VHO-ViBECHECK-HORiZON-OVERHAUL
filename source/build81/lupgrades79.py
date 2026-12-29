"""Upgrades in the FH4 L layout.
One row of big square tiles along the bottom, one 360 wide panel at the left, nothing in front of the car.
Writes complete files built from lupgrades79/ (shipped 78 and stock copies), so it can run last and run twice.
Usage: item_lupgrades79.py <src> <res>"""
import re,sys
from pathlib import Path
import xml.dom.minidom as X
P=Path(__file__).resolve().parent/'lupgrades79'
MARK='VHO_L79'
SC='mediapc/UI/Scenes/Anthem/'
def load(n): return (P/n).read_bytes().decode('utf-8-sig').replace('\r\n','\n')
def rep(t,a,b,n=1):
    assert t.count(a)==n,(t.count(a),n,a[:110]); return t.replace(a,b)
def cut(t,a,b,new,start=0):
    """replace from a up to and including b"""
    assert t.count(a)>=1,a[:110]; i=t.index(a,start); j=t.index(b,i)+len(b); return t[:i]+new+t[j:]
def element(t,i):
    """the whole element whose tag starts at i"""
    tag=re.match(r'<([\w:.]+)',t[i:]).group(1); d=0
    for m in re.finditer(r'<(/?)%s(?=[\s/>])((?:"[^"]*"|[^>"])*?)(/?)>'%re.escape(tag),t[i:]):
        d+= -1 if m.group(1) else (0 if m.group(3) else 1)
        if d==0: return t[i:i+m.end()]
    raise ValueError(tag)
def named(t,name):
    i=t.index('x:Name="%s"'%name); return element(t,t.rindex('<',0,i))

PANEL='#F00A0C10'; BAR='#F0141020'; HEAD='#F0000000'; EDGE='#FFA970FF'; TEAL='#FF26E0C4'
# ---------------------------------------------------------------- shared pieces
def tile(key,ground,icon_attrs,icon_margin,label=''):
    """the game's own tile (it draws, see Paint Body) with a dark ground, a frame and 10 units of growth when picked"""
    t=load('tile_TileMenu.xaml')
    t=rep(t,'x:Key="H_DataTemplate_ListItem_TileMenu"','x:Key="%s"'%key)
    i=t.index('<Grid'); j=t.index('>',i)+1
    t=t[:i]+('<Grid x:Name="VHO_Tile">\n<FZMaterial x:Name="VHO_Edge79" Color="#FF343A4C" Preset="{StaticResource H_Roundtangle_Outer_2px}"/>\n'
             '<FZMaterial x:Name="VHO_Ground79" Margin="1" Color="%s" Preset="{StaticResource H_Roundtangle_Outer_1px}"/>'%ground)+t[j:]
    m=re.search(r'<FZMaterial\s+x:Name="Icon".*?/>',t,re.S)
    t=t[:m.start()]+'<FZMaterial x:Name="Icon" %s Margin="%s" ImageSource="{Binding IconPath}" Stretch="Uniform"/>'%(icon_attrs,icon_margin)+label+t[m.end():]
    m=re.search(r'(<DataTrigger\s+Binding="\{Binding \(Selector\.IsSelected\), RelativeSource=\{RelativeSource TemplatedParent\}\}"\s+Value="True">)',t)
    return t[:m.end()]+PICKED+t[m.end():]
PICKED=('\n<Setter TargetName="VHO_Tile" Property="Margin" Value="-10"/><Setter TargetName="VHO_Edge79" Property="Color" Value="%s"/>'
        '<Setter TargetName="VHO_Ground79" Property="Margin" Value="4"/>\n')%EDGE
# whole tiles only, as many as fit the row. The width is taken from the row's own grid (same as the tab bar in A_TuningOptions), because
# the page itself is measured before the UI scale: at 4K 100% it would ask for more tiles than fit and the last ones would sit off screen.
# If the test never fires the row is 10 tiles wide, which fits everywhere.
WIDE=''.join('<DataTrigger Binding="{Binding ActualWidth, RelativeSource={RelativeSource AncestorType=Grid}, Converter={CompareConverter Value=%d}}" Value="{x:Static CompareResult.GreaterThan}"><Setter Property="Width" Value="%d"/></DataTrigger>\n'%(n*174-7,n*174) for n in range(11,34))
STYLES='''
<!-- %s: the strip. Same template and tile box as the game's own grids, one row, sideways like the prop list -->
<Style x:Key="VHO_L79_Box" TargetType="ContentControl" BasedOn="{StaticResource H_Style_ContentControl_UpgradeGrid_ContainerStyle}"><Setter Property="Margin" Value="3,10,3,10"/></Style>
<Style x:Key="VHO_L79_Empty" TargetType="Control" BasedOn="{StaticResource H_Style_Control_UpgradeGrid_EmptyItemStyle}"><Setter Property="Margin" Value="3,10,3,10"/></Style>
<Style x:Key="VHO_L79_Strip" TargetType="WrapListBox" BasedOn="{StaticResource H_Style_Carousel_Square_10Items}">
<Setter Property="ItemContainerStyle" Value="{StaticResource VHO_L79_Box}"/><Setter Property="EmptyItemStyle" Value="{StaticResource VHO_L79_Empty}"/>
<Setter Property="Height" Value="188"/><Setter Property="ItemWidth" Value="174"/><Setter Property="ItemHeight" Value="188"/>
<Setter Property="Margin" Value="-3,0,-3,0"/><Setter Property="SelectionLimitTop" Value="348"/><Setter Property="Width" Value="1740"/>
<Style.Triggers>
%s</Style.Triggers>
</Style>
'''%(MARK,WIDE)
def strip(tag,name,template,extra):
    return '''<Grid Grid.Row="2" Height="188">
<FZMaterial Color="#0000" IsHitTestVisible="True"%s>
<%s x:Name="%s" Style="{StaticResource VHO_L79_Strip}" HorizontalAlignment="Left" ScrollOrientation="Horizontal" ItemTemplate="{StaticResource %s}"
 ItemsSource="{Binding Collection}" SelectedItem="{Binding SelectedItem, Mode=TwoWay}"%s/>
</FZMaterial>
<ScrollBar Style="{StaticResource H_Style_ScrollBar}" Orientation="Horizontal" VerticalAlignment="Bottom" Margin="0,0,0,-14" Height="6"
 Minimum="{Binding ScrollWindowMin, ElementName=%s}" Maximum="{Binding ScrollWindowMax, ElementName=%s}"
 Value="{Binding ScrollWindowValue, ElementName=%s, Mode=TwoWay}" ViewportSize="{Binding ScrollWindowSize, ElementName=%s}">
<DynamicData.Data><DynamicDataItem Name="ScrollBarHideWhenNotNeeded" DataType="Boolean" Value="True"/></DynamicData.Data>
</ScrollBar>
</Grid>'''%((CAMERA if name=='PART_ItemList' else ''),tag,name,template,extra,name,name,name,name)
CAMERA=(' RoutedEventCommand.Action="{Binding ElementName=ButtonBarDisableMouseCursorMovement}"'
        ' RoutedEventCommand.Action2="{Binding ElementName=ButtonBarEnableMouseCursorMovement}"')
FOCUS=' FocusOnPageFocusGained.SelectorSelectedItem="True"'
OPEN='''<Grid Style="{StaticResource A_Style_FrameworkElement_DefaultTransition_0}" x:Name="%s" HorizontalAlignment="Stretch" VerticalAlignment="Bottom" Margin="48,0,48,72">
<Grid.RowDefinitions><RowDefinition Height="Auto"/><RowDefinition Height="12"/><RowDefinition Height="188"/></Grid.RowDefinitions>
'''
LINE='<StackPanel Orientation="Horizontal" VerticalAlignment="%s" IsHitTestVisible="False"><FZMaterial Color="'+EDGE+'" Width="180" Height="2"/><FZMaterial Color="'+TEAL+'" Width="180" Height="2"/></StackPanel>'
def bar(inside,basket):
    return ('<Grid Grid.Row="0" VerticalAlignment="Bottom" Height="52" Margin="372,0,0,0">\n<FZMaterial Color="%s" Preset="{StaticResource H_Roundtangle_Outer_2px}"/>\n'
            '<DockPanel>\n%s%s\n</DockPanel></Grid>\n')%(PANEL,basket,inside)
BASKET='<Control x:Name="Basket" Style="{StaticResource H_Style_TemplatedElement_Basket}" DockPanel.Dock="Right" HorizontalAlignment="Right" Width="464" Height="52" Margin="0"/>\n'
BODY='<FZTextBlock Style="{StaticResource H_Style_Text_Description_Body_12px_Scrolling}" CapHeight="14" Color="#FFFFFFFF" TextAlignment="Left" Text="{Binding Description}" Margin="0,4"/>'
def textpanel(title,selected):
    """title bar and the description of the picked tile"""
    return '''<Grid Grid.Row="0" HorizontalAlignment="Left" VerticalAlignment="Bottom" Width="360">
<Grid.RowDefinitions><RowDefinition Height="52"/><RowDefinition Height="300"/></Grid.RowDefinitions>
%s
%s
<Grid Grid.Row="1" DataContext="{Binding SelectedItem, ElementName=%s}">
<FZMaterial Color="%s"/>
<Decorator ClipToBounds="True" Margin="22,18,22,18">%s</Decorator>
</Grid>
</Grid>
'''%(title,LINE%'Bottom',selected,PANEL,BODY)
NAME='<FZTextBlock FontFamily="Horizon_A" CapHeight="18" Color="#FFFFFFFF" VerticalAlignment="Center" Margin="20,0,16,0" DockPanel.Dock="Left"%s'
def finish(t,stock,extra=()):
    X.parseString(t.encode('utf-8'))
    names=lambda s:set(re.findall(r'x:Name="((?:PART_|TopBar|BottomBar)[^"]*)"',s))
    miss=names(stock)-names(t); assert not miss,miss
    kind=lambda s:{n:re.sub('^local:','',re.search(r'<([\w:.]+)[^<>]*?x:Name="%s"'%re.escape(n),s).group(1)) for n in names(stock)}
    assert kind(t)==kind(stock),(kind(t),kind(stock))
    for k in('VHO_RowBox','VHO_RowList','VHO_RowGround','VCCC_ShopCard','VHO_RowEdge'): assert k not in t,k
    for n in extra: assert t.count('x:Name="%s"'%n)==1,n
    # every key this file asks for under a VHO name must be in this file
    for k in set(re.findall(r'Resource (VHO_\w+|VCCC_\w+)\}',t)): assert 'x:Key="%s"'%k in t,k
    return t.replace('</Page>','<!-- %s --></Page>'%MARK) if MARK+' --></Page>' not in t else t
def drop_rows(t):
    """the old row list and its styles go"""
    i=t.index('<!-- VHO one size -->'); j=t.index('<!-- VHO59Upgrade --><Style x:Key="VHO_Title"'); t=t[:i]+t[j:]
    k=t.index('x:Key="VCCC_ShopCard"'); i=t.rindex('<DataTemplate',0,k); card=element(t,i); return t[:i]+'<!--TILE-->'+t[i+len(card):],card
def title(t):
    t=rep(t,'<FZMaterial x:Name="TextBacking" Style="{DynamicResource H_Style_Container_ScreenTitle}"','<FZMaterial x:Name="TextBacking" Color="%s"'%HEAD)
    return rep(t,'FontFamily="Horizon_A" CapHeight="25" Margin="0" Text="{TemplateBinding Content}"','FontFamily="Horizon_A" CapHeight="22" Color="#FFFFFFFF" Margin="0" Text="{TemplateBinding Content}"')
TITLE='<ContentControl x:Name="Screen_Title" Style="{StaticResource VHO_Title}" HorizontalAlignment="Left" Width="360" Height="52" Margin="0"/>'
# ---------------------------------------------------------------- categories
def area():
    t,card=drop_rows(load('base_Area.xaml')); t=title(t)
    english=[m for m in re.findall(r'<DataTrigger Binding="\{Binding Name\}" Value="[^"]*"><Setter TargetName="VHO59AreaLabel".*?</DataTrigger>',card,re.S)]; assert english
    label=('<Viewbox VerticalAlignment="Bottom" HorizontalAlignment="Center" Margin="8,0,8,10" Stretch="Uniform" StretchDirection="DownOnly">'
           '<FZTextBlock x:Name="VHO_Label79" Text="{Binding Name}" FontFamily="Horizon_A" CapHeight="13" Color="#FFFFFFFF" MaxWidth="190" TextWrapping="Wrap" TextAlignment="Center"/></Viewbox>')
    c=tile('VHO_L79_Tile','#F0141822','Preset="{StaticResource A_FZMaterialPreset_AlphaOnly}" Color="#FFFFFFFF"','30,16,30,54',label)
    c=rep(c,'<Decorator\n','<Decorator\n',c.count('<Decorator\n'))
    c=c.replace('</DataTemplate.Triggers>','\n'.join(english).replace('VHO59AreaLabel','VHO_Label79')+'\n</DataTemplate.Triggers>')
    t=rep(t,'<!--TILE-->',STYLES+c)
    old=named(t,'VML_UpgradeColumn')
    i=old.index('x:Name="Description"'); head=element(old,old.index('<FZTextBlock',i)); assert 'Engine Swaps and Bodykits' in head
    head=rep(head,'<FZTextBlock FontFamily="Horizon_A">','<FZTextBlock FontFamily="Horizon_A" Color="#FFFFFFFF" VerticalAlignment="Center" Margin="20,0,16,0">')
    name='<ContentControl x:Name="Description" Focusable="False" DataContext="{Binding SelectedItem, ElementName=PART_ItemList}">'+head+'</ContentControl>'
    new=(OPEN%'VHO_L79'+textpanel(TITLE,'PART_ItemList')+bar(name,BASKET)+strip('WrapListBox','PART_ItemList','VHO_L79_Tile',CAMERA+FOCUS)+'</Grid>')
    t=rep(t,old,new)
    return finish(t,load('stock_Area.xaml'),('Screen_Title','Description','Basket','VHO_L79'))
# ---------------------------------------------------------------- parts
PARTPANEL='''<ControlTemplate x:Key="VHO_L79_PartPanel" TargetType="ContentControl">
<DockPanel>
<Grid DockPanel.Dock="Top" Height="44"><FZMaterial Color="%s"/><Decorator ClipToBounds="True" Margin="6,0,6,0">
<FZTextBlock Style="{StaticResource H_Style_Text_DescriptionTitle}" Color="#FFFFFFFF" Text="{TemplateBinding local:BindingProxy.A}" FontFamily="Horizon_A" Stretch="None" AutoScroll="{StaticResource H_AutoScrollSettings_Horizontal_Title}" AutoScroll.AllowScrolling="True"/>
</Decorator></Grid>
<FZMaterial Color="%s"><ContentPresenter/></FZMaterial>
</DockPanel>
</ControlTemplate>
'''%(BAR,PANEL)
def status(value,text):
    return '<DataTrigger Binding="{Binding SelectedItem.Status, ElementName=PART_ItemList}" Value="%s"><Setter Property="Text" Value="%s"/></DataTrigger>'%(value,text)
FOOT='''<Grid Grid.Row="2"><FZMaterial Color="%s"/>%s
<StackPanel Orientation="Horizontal" HorizontalAlignment="Center" VerticalAlignment="Center">
<StackPanel Orientation="Horizontal" Visibility="{Binding SeamlessUpgradesAreFree, Converter={StaticResource A_FZBooleanToVisibilityConverter_Inverse}, FallbackValue=Visible}">
<StackPanel Orientation="Horizontal" Visibility="{Binding (local:BindingProxy.B), ElementName=Description, Converter={StaticResource A_StringVisConverter}}">
<Control Style="{StaticResource H_Style_Control_CreditsIcon}" Margin="0,8,8,8"/>
<FZTextBlock FontFamily="Horizon_A" CapHeight="20" Color="#FFFFFFFF" VerticalAlignment="Center" Text="{Binding (local:BindingProxy.B), ElementName=Description}"/>
</StackPanel>
<StackPanel Orientation="Horizontal" Margin="14,0,0,0" Visibility="{Binding (local:BindingProxy.C), ElementName=Description, Converter={StaticResource A_StringVisConverter}}">
<FZTextBlock FontFamily="Horizon_A" CapHeight="20" Color="#FFFFFFFF" VerticalAlignment="Center" Text="{Binding (local:BindingProxy.C), ElementName=Description}"/>
</StackPanel>
</StackPanel>
<FZTextBlock FontFamily="Horizon_A" CapHeight="20" Color="#FFFFFFFF" VerticalAlignment="Center" Text="{local:Loc InGameMarketplace.IDS_Free}" Visibility="{Binding SeamlessUpgradesAreFree, Converter={StaticResource A_FZBooleanToVisibilityConverter}, FallbackValue=Collapsed}"/>
<FZTextBlock FontFamily="Horizon_A" CapHeight="18" Color="#FF26E0C4" VerticalAlignment="Center" Margin="12,0,0,0"><FZTextBlock.Style><Style TargetType="FZTextBlock"><Style.Triggers>
%s
<DataTrigger Binding="{Binding SelectedItem.InBasket, ElementName=PART_ItemList}" Value="1"><Setter Property="Text" Value="In basket"/></DataTrigger>
</Style.Triggers></Style></FZTextBlock.Style></FZTextBlock>
</StackPanel></Grid>
'''%(BAR,LINE%'Top',status('1','{local:Loc Upgrades_flow.IDS_Installed}')+status('2','{local:Loc Upgrades_flow.IDS_Owned}'))
RATINGS=['Speed','Handling','Acceleration','Launch','Braking','Offroad']
def ratings(t):
    """a thin bar under each of the six ratings; the width is the 0 to 10 rating times 31.6"""
    g=named(t,'Grid_PerformanceRatings'); n=g
    for r in range(5): n=re.sub(r'<local:FZMaterial\s+Style="\{StaticResource A_Style_FZMaterial_SelectUpgradePart_HorizontalDivider\}"\s+Grid\.Row="%d"\s*/>'%(2*r+1),'',n)
    assert 'HorizontalDivider' not in n
    bars=''.join('<Grid Grid.Row="%d" Height="4"><FZMaterial Color="#33FFFFFF"/><Grid HorizontalAlignment="Left" ClipToBounds="True" Width="{Binding Upgraded.%sRating, Converter={StaticResource VHO_L79_BarWidth}, FallbackValue=0}"><FZMaterial Color="%s" Width="316" HorizontalAlignment="Left"/></Grid></Grid>\n'%(2*i+1,k,EDGE) for i,k in enumerate(RATINGS))
    n=n[:n.rindex('</Grid>')]+bars+'</Grid>'
    return rep(t,g,n)
def part():
    t,card=drop_rows(load('base_Part.xaml')); t=title(t)
    c=tile('VHO_L79_Tile','#FF4A505E','Preset="{StaticResource H_Roundtangle_Outer_3px}"','6,14,6,6')
    t=rep(t,'<!--TILE-->',STYLES+'<LinearTransformConverter x:Key="VHO_L79_BarWidth" Scale="31.6"/>\n'+c+'\n'+PARTPANEL)
    s=element(t,t.rindex('<Style',0,t.index('x:Key="A_Style_SidePanel_SelectUpgradePart_HideCostIfOwned"')))
    n=rep(s,'{StaticResource A_ControlTemplate_SidePanel_UpgradeCost}','{StaticResource VHO_L79_PartPanel}'); n=rep(n,'Value="456"','Value="360"'); t=rep(t,s,n)
    t=ratings(t)
    old=named(t,'VML_UpgradeColumn')
    outline=re.compile(r'<Border [^>]*VHO_StatOutline59\}"[^>]*/>')
    stats=outline.sub('',named(old,'Description')); stats=rep(stats,' Height="448"',' Grid.Row="1" Height="400"'); stats=rep(stats,' Background="#EB000000"','')
    graph=outline.sub('',named(old,'Performance_Graph'))
    m=re.match(r'<Decorator.*?(Visibility="\{Binding IsPerformanceGraphVisible[^"]*")>',graph,re.S)
    graph='<Decorator x:Name="Performance_Graph" Grid.Row="0" HorizontalAlignment="Right" VerticalAlignment="Bottom" Margin="0,0,0,64" Height="360" %s>'%m.group(1)+graph[m.end():]
    graph=rep(graph,'Width="520"','Width="480"')
    logo=named(old,'Grid_AftermarketLogo'); i=logo.index('>')+1
    logo='<Grid x:Name="Grid_AftermarketLogo" Grid.Row="0" HorizontalAlignment="Left" VerticalAlignment="Bottom" Margin="372,0,0,64" Width="120" Height="120" Visibility="Collapsed">'+logo[i:]
    panel=('<Grid Grid.Row="0" HorizontalAlignment="Left" VerticalAlignment="Bottom" Width="360">\n<Grid.RowDefinitions><RowDefinition Height="52"/><RowDefinition Height="400"/><RowDefinition Height="56"/></Grid.RowDefinitions>\n'
           +TITLE+LINE%'Bottom'+'\n'+stats+'\n'+FOOT+'</Grid>\n')
    name=(NAME%' Text="{Binding (local:BindingProxy.A), ElementName=Description}"/>\n'
          +'<Decorator ClipToBounds="True" Margin="0,0,12,0"><FZTextBlock FontFamily="Horizon_C" CapHeight="15" Color="#FFD8D2EA" VerticalAlignment="Center" HorizontalAlignment="Left" Text="{Binding TuningInformation}" Stretch="None" AutoScroll="{StaticResource H_AutoScrollSettings_Horizontal_Title}" AutoScroll.AllowScrolling="True"/></Decorator>')
    new=OPEN%'VHO_L79'+graph+logo+panel+bar(name,BASKET)+strip('WrapListBox','PART_ItemList','VHO_L79_Tile',CAMERA)+'</Grid>'
    t=rep(t,old,new)
    st=load('stock_Part.xaml'); keep=set(re.findall(r'x:Name="([^"]+)"',st[st.index('</Page.Resources>'):]))
    miss=keep-set(re.findall(r'x:Name="([^"]+)"',t)); assert not miss,miss
    return finish(t,st,('Screen_Title','Description','Basket','VHO_L79','Performance_Graph'))
# ---------------------------------------------------------------- presets and auto upgrade: stock files
def plain_title(text,name): return '<Grid><FZMaterial Color="%s"/><ContentControl x:Name="%s" Focusable="False"><Viewbox Margin="22,0" HorizontalAlignment="Left" VerticalAlignment="Center" Stretch="Uniform" StretchDirection="DownOnly"><FZTextBlock FontFamily="Horizon_A" CapHeight="22" Color="#FFFFFFFF" Text="%s"/></Viewbox></ContentControl></Grid>'%(HEAD,name,text)
def framed(t):
    k='A_DataTemplate_Carousel_QuickUpgradeSelectContent'; i=t.rindex('<DataTemplate',0,t.index('x:Key="%s"'%k)); d=element(t,i); n=d
    a=n.index('<Grid'); g=element(n,a)
    n=rep(n,g,'<Grid x:Name="VHO_Tile">\n<FZMaterial x:Name="VHO_Edge79" Color="#FF343A4C" Preset="{StaticResource H_Roundtangle_Outer_2px}"/>\n<FZMaterial x:Name="VHO_Ground79" Margin="1" Color="#FF4A505E" Preset="{StaticResource H_Roundtangle_Outer_1px}"/>\n<Decorator Margin="6">'+g+'</Decorator>\n</Grid>')
    trig='<DataTrigger Binding="{Binding (Selector.IsSelected), RelativeSource={RelativeSource TemplatedParent}}" Value="True">'+PICKED+'</DataTrigger>\n'
    if '</DataTemplate.Triggers>' in n: n=rep(n,'</DataTemplate.Triggers>',trig+'</DataTemplate.Triggers>')
    else: n=rep(n,'</DataTemplate>','<DataTemplate.Triggers>'+trig+'</DataTemplate.Triggers></DataTemplate>')
    n=n.replace('Value="224"','Value="156"').replace('Value="126"','Value="88"')
    return rep(t,d,STYLES+n)
def root(t,style):
    return rep(t,'<Border x:Name="PART_LayoutRoot" Style="{StaticResource %s}">'%style,'<Border x:Name="PART_LayoutRoot" Style="{StaticResource %s}" Width="Auto" Height="Auto" HorizontalAlignment="Stretch" VerticalAlignment="Stretch" Margin="0" Padding="0">'%style)
def simple(base,style,heading,bound,extra):
    s=load(base); t=root(framed(s),style); old=named(t,'MainContent')
    name='<ContentControl x:Name="Description" Focusable="False" DataContext="{Binding SelectedItem, ElementName=PART_UpgradesList}">'+NAME%(' Text="%s"/>'%bound)+'</ContentControl>'
    new=OPEN%'MainContent'+textpanel(plain_title(heading,'ContentControl_SceneTitle'),'PART_UpgradesList')+bar(name,'')+strip(extra[0],'PART_UpgradesList','A_DataTemplate_Carousel_QuickUpgradeSelectContent',extra[1])+'</Grid>'
    return finish(rep(t,old,new),s,('MainContent','Description','ContentControl_SceneTitle'))
def presets(): return simple('base_Presets.xaml','A_Style_FrameworkElement_LayoutRoot','{local:Loc ScreenTitles.IDS_UpgradePresets}','{Binding Title}',('local:WrapListBox',' AlternationCount="10000"'+CAMERA+FOCUS))
def quick(): return simple('base_Quick.xaml','A_Style_Border_ScenePadding_Opus','{local:Loc MainMenu.IDS_Easy_Upgrade}','{Binding ClassID, Converter={StaticResource A_CarClassConverter}, ConverterParameter=longname}',('WrapListBox',''))

FILES={'A_SelectUpgradeArea.xaml':area,'A_SelectUpgradePart.xaml':part,'A_UpgradePresets.xaml':presets,'A_QuickUpgradeSelect.xaml':quick}
NEW=('A_UpgradePresets.xaml','A_QuickUpgradeSelect.xaml')
def main(res):
    res=Path(res); made={n:f() for n,f in FILES.items()}
    r=lambda n:'mod_afterhours_'+(SC+n).replace('/','_')
    tsv=res/'new-resources.tsv'; rows=tsv.read_bytes().decode('utf-8') if tsv.exists() else ''; nl='\r\n' if '\r\n' in rows else '\n'
    for n in NEW:
        line=r(n)+'\tmod:afterhours:'+SC+n
        if line not in rows.replace('\r\n','\n').split('\n'): rows+=('' if not rows or rows.endswith('\n') else nl)+line+nl
    for n,t in made.items(): (res/r(n)).write_bytes(t.replace('\n','\r\n').encode('utf-8'))
    tsv.write_bytes(rows.encode('utf-8')); print('lupgrades79:',len(made),'files')
if __name__=='__main__': main(sys.argv[2])
