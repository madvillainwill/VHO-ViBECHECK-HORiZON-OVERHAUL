"""Paint and design screens in the L layout: everything at the bottom left, one strip of big dark tiles.
Builds complete left4 (Tree menu) copies from the shipped versions, whatever is in <res> now. Safe to run last and to run twice.
Usage: item_lpaint79.py <src> <res>"""
import re,sys
from pathlib import Path
import xml.dom.minidom as X
HERE=Path(__file__).resolve().parent; B79=HERE.parents[2]; SHIP=B79/'ship'; OWN=HERE/'lpaint79'
MARK='<!-- VHO_L79 -->'
REL='mediapc/UI/Scenes/Anthem/%s.xaml'
def load(p): return p.read_bytes().decode('utf-8-sig').replace('\r\n','\n')
def mono(n): return load(SHIP/('mod__mono__mediapc_UI_Scenes_Anthem_%s.xaml'%n))
def rep(t,a,b,n=1):
    assert t.count(a)==n,(t.count(a),a[:120]); return t.replace(a,b)
def sub(t,pat,b,n=1):
    t,c=re.subn(pat,lambda m:b,t,flags=re.S); assert c==n,(c,pat[:120]); return t
def end(t):
    i=t.rindex('</Page>'); return t[:i]+MARK+'</Page>\n'
# the whole screen instead of the 1920 x 1080 box in its middle: the same five settings as VML_GarageFrame in the shipped Upgrades menu
FULL='Width="Auto" Height="Auto" HorizontalAlignment="Stretch" VerticalAlignment="Stretch"'
LINE='''<Rectangle Height="3" VerticalAlignment="Bottom" IsHitTestVisible="False"><Rectangle.Fill><LinearGradientBrush StartPoint="0,0.5" EndPoint="1,0.5"><GradientStop Color="#FFA970FF" Offset="0"/><GradientStop Color="#FF26E0C4" Offset="1"/></LinearGradientBrush></Rectangle.Fill></Rectangle>'''
def title(text):
    return '''<Grid Height="52"><local:FZMaterial Color="#FF0A0C10"/>
<local:FZTextBlock Style="{StaticResource A_Style_FZTextBlock_HorizonA}" Text="%s" Color="#FFFCFCFF" CapHeight="20" Margin="20,0" VerticalAlignment="Center" HorizontalAlignment="Left" Focusable="False"/>
%s</Grid>'''%(text,LINE)
# dark ground for a stock tile: the same DynamicData switch the stock Paint Body and Select Vinyl screens use, only the colour is ours
def tileground(key,color):
    one='<DynamicDataItem Name="%s" DataType="Style"><DynamicDataItem.Value><Style TargetType="FZMaterial"><Setter Property="Color" Value="%s"/><Setter Property="Preset" Value="{Roundtangle CornerRadius=2}"/></Style></DynamicDataItem.Value></DynamicDataItem>'
    return '<Style x:Key="%s" TargetType="ContentControl" BasedOn="{StaticResource H_Style_ContentControl_ContainerBackground}"><Setter Property="DynamicData.Data"><Setter.Value><DynamicDataSource>%s%s</DynamicDataSource></Setter.Value></Setter></Style>'%(key,one%('ItemBackgroundStyle',color),one%('DarkItemBackgroundStyle',color))
SELECTED='{Binding (Selector.IsSelected), RelativeSource={RelativeSource AncestorType=ListBoxItem}}'
def scale(v,frames):
    return ''.join('<DoubleAnimationUsingKeyFrames Storyboard.TargetProperty="(FrameworkElement.RenderTransform).(ScaleTransform.Scale%s)">%s</DoubleAnimationUsingKeyFrames>'%(a,frames%v) for a in 'XY')
# the picked tile grows from 168 to 188: the stock scale style of A_EventAdditionalInfo with another number
GROW='''<DynamicDataItem Name="ScaledContainerStyle" DataType="Style"><DynamicDataItem.Value><Style TargetType="FrameworkElement"><Setter Property="RenderTransform"><Setter.Value><ScaleTransform/></Setter.Value></Setter><Setter Property="ZPanel.DisableClipping" Value="%s"/><Style.Triggers><DataTrigger Binding="%s" Value="True"><DataTrigger.EnterActions><BeginStoryboard HandoffBehavior="SnapshotAndReplace"><Storyboard>%s</Storyboard></BeginStoryboard></DataTrigger.EnterActions><DataTrigger.ExitActions><BeginStoryboard HandoffBehavior="SnapshotAndReplace"><Storyboard>%s</Storyboard></BeginStoryboard></DataTrigger.ExitActions></DataTrigger></Style.Triggers></Style></DynamicDataItem.Value></DynamicDataItem>'''%(SELECTED,SELECTED,scale('1.119','<DiscreteDoubleKeyFrame KeyTime="0:0:0.0" Value="%s"/>'),scale('1.0','<EasingDoubleKeyFrame KeyTime="0:0:0.1" Value="%s" EasingFunction="{CircleEasing}"/>'))
def ring(width):   # solid border on the picked tile, switched by the same trigger as the stock tile's own "UpgradedPartInfo"
    return '<local:FZMaterial x:Name="VHO_Picked" Visibility="Collapsed" IsHitTestVisible="False" Color="#FFA970FF"><FZMaterial.Preset><FZMaterialPresetRoundtangleStroke CornerRadius="2" Thickness="%s"/></FZMaterial.Preset></local:FZMaterial>'%width
RINGON='<DataTemplate.Triggers><DataTrigger Binding="%s" Value="True"><Setter TargetName="VHO_Picked" Property="Visibility" Value="Visible"/></DataTrigger></DataTemplate.Triggers>'%SELECTED
def bar(of):
    return '''<ScrollBar Style="{StaticResource A_Style_ScrollBar_Default}" Orientation="Horizontal" VerticalAlignment="Bottom"%s
Minimum="{Binding ScrollWindowMin, ElementName=%s}" Maximum="{Binding ScrollWindowMax, ElementName=%s}" Value="{Binding ScrollWindowValue, ElementName=%s, Mode=TwoWay}" ViewportSize="{Binding ScrollWindowSize, ElementName=%s}"><DynamicData.Data><DynamicDataItem Name="ScrollBarHideWhenNotNeeded" DataType="Boolean" Value="True"/></DynamicData.Data></ScrollBar>'''%(('%s',)+(of,)*4)

def mode():   # Designs and Paints: a text list, moved to the left edge where the Upgrades menu is
    t=load(OWN/'stock_A_LiveryModeSelect.xaml')
    t=rep(t,'''x:Name="PART_LayoutRoot" 
              Style="{StaticResource A_Style_FrameworkElement_LayoutRoot}">''','''x:Name="PART_LayoutRoot" 
              Style="{StaticResource A_Style_FrameworkElement_LayoutRoot}" %s>'''%FULL)
    t=rep(t,'Style="{StaticResource A_Style_ContentControl_ScreenTitleBlock_Tile_TextMenu}"/>','Style="{StaticResource A_Style_ContentControl_ScreenTitleBlock_Tile_TextMenu}" Width="456" Margin="12,202,0,0"/>')
    # the stock file names this style twice on one element
    return sub(t,r'<Grid Style="\{StaticResource A_Style_Grid_Tiled_TextMenu\}"\s*x:Name="PART_SCOPE_Home" Style="\{StaticResource A_Style_Grid_Tiled_TextMenu\}">','<Grid x:Name="PART_SCOPE_Home" Style="{StaticResource A_Style_Grid_Tiled_TextMenu}" Width="456" HorizontalAlignment="Left" VerticalAlignment="Top" Margin="12,263,0,0">')

def paint():   # Paint Body
    t=mono('A_LiveryPaintSelect')
    i=t.index('<DataTemplate x:Key="A_DataTemplate_LiveryPaintItemData">'); j=t.index('</DataTemplate>',i); b=t[i:j]
    # the pictures are black: AlphaOnly + white is how the shipped Upgrade Shop turns the same kind of picture white
    b=rep(b,'''ImageSource="{Binding IconPath}"
                                  Margin="10" />''','''ImageSource="{Binding IconPath}"
                                  Preset="{StaticResource A_FZMaterialPreset_AlphaOnly}" Color="#FFFFFFFF" Stretch="Uniform"
                                  Margin="14" />''')
    b=rep(b,'Color="{StaticResource H_Color_Primary_Black}"','Color="#FFFFFFFF"')
    k=b.rindex('</Grid>'); b=b[:k]+ring('4')+'\n            </Grid>\n            '+RINGON+'\n        '
    t=t[:i]+b+t[j:]
    t=sub(t,r'<System:Double x:Key="PaintIconSize">156</System:Double> <!--.*?-->',tileground('VHO_TileGround79','#FF14181F')+'''
        <Style x:Key="VHO_StripItem79" TargetType="ContentControl" BasedOn="{StaticResource H_Style_ContentControl_UpgradeGrid_ContainerStyle}"><Setter Property="Margin" Value="11,10,-5,10"/><Setter Property="DynamicData.Data"><Setter.Value><DynamicDataSource><DynamicDataItem Name="MouseRolloverCornerRadius" DataType="CornerRadius" Value="2"/><DynamicDataItem Name="ItemBackgroundContainerControlStyle" DataType="Style" Value="{StaticResource VHO_TileGround79}"/>'''+GROW+'''</DynamicDataSource></Setter.Value></Setter><Style.Triggers><Trigger Property="Selector.IsSelected" Value="True"><Setter Property="local:ZPanel.ZIndex" Value="1"/></Trigger></Style.Triggers></Style>
        <Style x:Key="VHO_StripEmpty79" TargetType="Control" BasedOn="{StaticResource H_Style_Control_UpgradeGrid_EmptyItemStyle}"><Setter Property="Margin" Value="11,10,-5,10"/></Style>''')
    i=t.index('<Border x:Name="PART_LayoutRoot"'); j=t.index('</Border>',i)+len('</Border>'); old=t[i:j]
    cmds=old[old.index('<local:RoutedEventCommand x:Name="ButtonBarDisable'):old.index('<local:FZMaterial Style="{StaticResource H_Style_Container_ScreenTitle}"')]
    new='''<Border x:Name="PART_LayoutRoot"
                Style="{StaticResource A_Style_Border_ScenePadding_TiledScene}" %s Padding="48,0,48,58">
            <Grid VerticalAlignment="Bottom" Style="{StaticResource A_Style_FrameworkElement_DefaultTransition_0}">
                <Grid.ColumnDefinitions><ColumnDefinition Width="360"/><ColumnDefinition Width="12"/><ColumnDefinition Width="*"/></Grid.ColumnDefinitions>
                <Grid.RowDefinitions><RowDefinition Height="Auto"/><RowDefinition Height="2"/><RowDefinition Height="188"/><RowDefinition Height="14"/></Grid.RowDefinitions>
                %s
                <StackPanel VerticalAlignment="Bottom">
%s
<Grid><local:FZMaterial Color="#EB0A0C10"/><local:FZTextBlock Style="{StaticResource A_Style_FZTextBlock_HorizonD}" Text="{local:Loc Livery.IDS_TileText_PaintCar}" Color="#FFFCFCFF" CapHeight="14" TextWrapping="Wrap" Margin="20,18" Focusable="False"/></Grid>
                </StackPanel>
                <local:FZMaterial x:Name="MenuHeader" Grid.Column="2" Height="52" VerticalAlignment="Bottom" Color="#EB0A0C10">
<local:FZTextBlock Style="{StaticResource A_Style_FZTextBlock_HorizonA}" Text="{Binding SelectedItem.ItemName, ElementName=PART_ItemsSelector_PaintMenu}" Color="#FFFCFCFF" CapHeight="18" Margin="20,0" VerticalAlignment="Center" HorizontalAlignment="Left" Focusable="False"/></local:FZMaterial>
                <local:WrapListBox x:Name="PART_ItemsSelector_PaintMenu" Grid.Row="2" Grid.ColumnSpan="3"
                                       Style="{StaticResource H_Style_UpgradeGrid_Square_3x3}"
                                       ItemContainerStyle="{StaticResource VHO_StripItem79}"
                                       EmptyItemStyle="{StaticResource VHO_StripEmpty79}"
                                       ItemTemplate="{StaticResource A_DataTemplate_LiveryPaintItemData}"
                                       ItemsSource="{Binding PaintMenuCollection}"
                                       Width="Auto" Height="188" ItemWidth="174" ItemHeight="188" Margin="-11,0,0,0"
                                       SelectionLimitTop="348" PageSize="1"
                                       ScrollOrientation="Horizontal"
                                       HorizontalAlignment="Stretch"
                                       SelectedIndex="0"
                                       local:RoutedEventCommand.Action="{Binding ElementName=ButtonBarDisableMouseCursorMovement}"
                                       local:RoutedEventCommand.Action2="{Binding ElementName=ButtonBarEnableMouseCursorMovement}"/>
                %s
            </Grid>
        </Border>'''%(FULL,cmds.strip(),title('{local:Loc Livery.IDS_TileTitle_PaintCar}'),bar('PART_ItemsSelector_PaintMenu')%' Grid.Row="3" Grid.ColumnSpan="3"')
    return t[:i]+new+t[j:]

def gloss():   # Vinyl material: one slider, as the left panel of the L
    t=mono('A_LiveryMaterialReflectivity')
    t=sub(t,r'Style="\{StaticResource A_Style_Border_ScenePadding\}"\s*Margin="0,-55,0,0">\s*<StackPanel VerticalAlignment="Top"\s*HorizontalAlignment="Left"\s*Width="336">','Style="{StaticResource A_Style_Border_ScenePadding}" %s Padding="48,0,48,72">\n            <StackPanel VerticalAlignment="Bottom" HorizontalAlignment="Left" Width="360">'%FULL)
    return t

def vinyl():   # Select vinyl: hundreds of shapes, so two rows of full size tiles; the shapes are drawn twice as big
    t=mono('A_LiveryVinylSelect')
    t=rep(t,'<Setter Property="Width" Value="70"/>\n                <Setter Property="Height" Value="70"/>','<Setter Property="Width" Value="140"/>\n                <Setter Property="Height" Value="140"/>')
    t=rep(t,'<Setter Property="Width" Value="100"/>\n                        <Setter Property="Height" Value="100"/>','<Setter Property="Width" Value="150"/>\n                        <Setter Property="Height" Value="150"/>')
    # letters are two halves pushed apart by XTranslate, so the push doubles with the size
    t=rep(t,'<local:LinearTransformConverter x:Key="A_LinearTransformConverter_FontVinylXTranslate" Scale="-1"/>','<local:LinearTransformConverter x:Key="A_LinearTransformConverter_FontVinylXTranslate" Scale="-2"/>\n            <local:LinearTransformConverter x:Key="VHO_FontVinylXTranslate2" Scale="2"/>')
    t=rep(t,'<TranslateTransform X="{Binding XTranslate}"/>','<TranslateTransform X="{Binding XTranslate, Converter={StaticResource VHO_FontVinylXTranslate2}}"/>')
    t=rep(t,'Width="154" Height="154"','Width="160" Height="160"')
    i=t.index('<DataTemplate x:Key="A_DataTemplate_LiveryVinylItem">'); j=t.index('</DataTemplate>',i); k=t.rindex('</Grid>',i,j)
    t=t[:k]+ring('4')+'\n                </Grid>\n                '+RINGON+'\n            '+t[j:]
    for a in('Width','Height'): t=rep(t,'<Setter Property="%s" Value="160"/>'%a,'<Setter Property="%s" Value="168"/>'%a)
    t=rep(t,'''<DynamicDataItem 
                                Name="DarkItemBackgroundStyle"
                                DataType="Style">
                                <DynamicDataItem.Value>
                                    <Style TargetType="FZMaterial" BasedOn="{StaticResource H_Style_Container_GlassHighBlur_Description}">
                                        <Setter Property="Preset" Value="{StaticResource H_GlassRoundtangle_8px}" />
                                    </Style>
                                </DynamicDataItem.Value>
                            </DynamicDataItem>''',''.join('<DynamicDataItem Name="%s" DataType="Style"><DynamicDataItem.Value><Style TargetType="FZMaterial"><Setter Property="Color" Value="#FF333A45"/><Setter Property="Preset" Value="{Roundtangle CornerRadius=2}"/></Style></DynamicDataItem.Value></DynamicDataItem>'%n for n in('ItemBackgroundStyle','DarkItemBackgroundStyle')))
    t=rep(t,'<Setter Property="Width" Value="168"/>\n                <Setter Property="Height" Value="168"/> \n','<Setter Property="Width" Value="168"/>\n                <Setter Property="Height" Value="168"/> \n                <Setter Property="Margin" Value="0,0,6,6"/>\n')
    t=rep(t,'<System:Double x:Key="A_Double_VinylItemWidth">164<','<System:Double x:Key="A_Double_VinylItemWidth">174<')
    t=rep(t,'<System:Double x:Key="A_Double_VinylItemHeight">164<','<System:Double x:Key="A_Double_VinylItemHeight">174<')
    t=rep(t,'KeyTime="0" Value="1602"/>','KeyTime="0" Value="9999"/>')   # the state with the side panel narrowed the list
    t=rep(t,'KeyTime="0" Value="8,20,8,0"/>','KeyTime="0" Value="48,0,48,58"/>')
    t=rep(t,'<Border Style="{StaticResource A_Style_Border_ScenePadding}" >\n            <Grid x:Name="MainContainer"  Margin="10,0,8,-21"> ','<Border Style="{StaticResource A_Style_Border_ScenePadding}" %s Padding="0">\n            <Grid x:Name="MainContainer"  Margin="48,0,48,58"> '%FULL)
    t=rep(t,'MaxWidth="1638"','MaxWidth="9999"')
    t=rep(t,'Width="1600" />','MaxWidth="1600" />')
    # the info panel (own and shared groups only) stands at the left; tabs and strip fill the rest
    i=t.index('                    <Decorator Style="{StaticResource A_Style_FrameworkElement_CategoryContainer}"'); j=t.index('                    <DockPanel Style="{StaticResource A_Style_FrameworkElement_DefaultTransition_1}">',i)
    tabs=t[i:j]; t=t[:i]+t[j:]
    t=rep(t,'''DataContext="{Binding SelectedItem, ElementName=PART_ItemList}"
                                        VerticalAlignment="Top"
                                        Margin="0,0,9,0">''','''DataContext="{Binding SelectedItem, ElementName=PART_ItemList}"
                                        VerticalAlignment="Bottom" DockPanel.Dock="Left"
                                        Margin="0,0,12,14">''')
    t=rep(t,'''                        <Grid x:Name="ItemContainer"''','''                        <StackPanel VerticalAlignment="Bottom">
'''+tabs.rstrip()+'''
                        <Grid x:Name="ItemContainer"''')
    t=rep(t,'''DockPanel.Dock="Left"
                              VerticalAlignment="Top"
                              Height="780">''','''VerticalAlignment="Bottom"
                              Height="362">''')
    t=rep(t,'''HorizontalAlignment="Left"
                                               PageSize="0"
                                               Height="696"''','''HorizontalAlignment="Stretch" ScrollOrientation="Horizontal"
                                               PageSize="0"
                                               Height="348"''')
    # AllowMouseWheelScrolling="False" stays: the stock list pairs it with PageSize="0", and no other list in the game uses the wheel with a page of 0
    i=t.index('<ScrollBar Style="{StaticResource A_Style_ScrollBar_Default}"'); j=t.index('/>',i)+2
    t=t[:i]+bar('PART_ItemList')%''+t[j:]
    return sub(t,r'</Grid>\s*</DockPanel>','</Grid>\n                        </StackPanel>\n                    </DockPanel>')

def layers():   # Layers: "cant see the vinyls at all. need to b emuch bigger"
    t=mono('A_LiveryLayerSelect')
    t=rep(t,'''<Grid Visibility="{Binding IsCreateNew, Converter={StaticResource A_FZBooleanToVisibilityConverter_Inverse}}">
                            <local:FZMaterial x:Name="Checkerboard"''','''<local:FZMaterial Color="#FF858B94"/>
                        <Grid Visibility="{Binding IsCreateNew, Converter={StaticResource A_FZBooleanToVisibilityConverter_Inverse}}">
                            <local:FZMaterial x:Name="Checkerboard"''')
    t=rep(t,'x:Name="FzMaterial_LiveryShape" Margin="9">','x:Name="FzMaterial_LiveryShape" Margin="12">')
    i=t.index('<local:FZTextBlock Margin="3,3,0,0"'); j=t.index('</local:FZTextBlock>',i)+len('</local:FZTextBlock>'); n=t[i:j]
    n=rep(n,'Margin="3,3,0,0"','Margin="8,6,8,6"'); n=rep(n,'CapHeight="13"','CapHeight="15"')
    t=t[:i]+'<Grid HorizontalAlignment="Left" VerticalAlignment="Top"><local:FZMaterial Color="#E60A0C10"/>'+n+'</Grid>'+t[j:]
    t=sub(t,r'Color="#ff000000"(\s*)Margin="10,10,10,10"','Color="#FFFFFFFF" Margin="40"')
    i=t.index('<DataTemplate x:Key="A_DataTemplate_Layer">'); j=t.index('</DataTemplate>',i); k=t.rindex('</Grid>',i,j)
    t=t[:k]+ring('5')+'\n                </Grid>\n                '+RINGON+'\n            '+t[j:]
    # frame: whole screen, column at the left edge, as many layers as the height holds
    t=rep(t,'<Border x:Name="PART_LayoutRoot" Style="{StaticResource A_Style_Border_ScenePadding_Opus}" Padding="72,48">','<Border x:Name="PART_LayoutRoot" Style="{StaticResource A_Style_Border_ScenePadding_Opus}" %s Padding="48,72,48,72">'%FULL)
    t=sub(t,r'<StackPanel Orientation="Vertical"\s*DockPanel.Dock="Left"\s*x:Name="LiveryStack">','<Grid x:Name="LiveryStack">\n                <Grid.RowDefinitions><RowDefinition Height="Auto"/><RowDefinition Height="*"/><RowDefinition Height="Auto"/></Grid.RowDefinitions>')
    t=sub(t,r'''</Grid>\s*</StackPanel>\s*</Border>(?=\s*<Border Style="\{StaticResource A_Style_Border_ScenePadding_Opus\}"\s*Padding="72,48">)''','</Grid>\n                </Grid>\n        </Border>')
    t=sub(t,r'<Grid Style="\{StaticResource A_Style_FrameworkElement_DefaultTransition_2\}"(?=\s*KeyboardNavigation)','<Grid Grid.Row="1" Style="{StaticResource A_Style_FrameworkElement_DefaultTransition_2}"')
    t=rep(t,'Width="{StaticResource A_Double_Carousel_Vertical_Item_Tile_Width}"','Width="212"')
    t=rep(t,'''Style="{StaticResource A_Style_Carousel_Square_Vertical_Item}"
''','''Style="{StaticResource A_Style_Carousel_Square_Vertical_Item}"
                               Width="212" Height="Auto" ItemWidth="204" ItemHeight="196" VerticalAlignment="Stretch"
''')
    t=rep(t,'<StackPanel Orientation="Horizontal" Margin="0,10,1356,0"','<StackPanel Grid.Row="2" HorizontalAlignment="Left" Orientation="Horizontal" Margin="0,10,0,0"')
    t=sub(t,r'x:Name="Grid_Clipboard"\s*Margin="0,-168,-6,0"','x:Name="Grid_Clipboard" Grid.RowSpan="3" VerticalAlignment="Bottom"')
    return t

def colours():   # Colour lists: Up from the first row is the only way to the "current colour" item, so the list keeps its up and down order; it only moves to the left edge
    t=load(OWN/'stock_A_ColorSelect.xaml')
    t=sub(t,r'x:Name="PART_LayoutRoot"\s*Style="\{StaticResource A_Style_Border_ScenePadding\}"\s*Padding="72,49">','x:Name="PART_LayoutRoot" Style="{StaticResource A_Style_Border_ScenePadding}" %s Padding="48,49,48,72">'%FULL)
    return sub(t,r'(?<=<StackPanel Name="MainContentsContainer")\s*VerticalAlignment="Top"',' VerticalAlignment="Bottom"')

SCREENS=[('A_LiveryModeSelect',mode),('A_LiveryPaintSelect',paint),('A_LiveryMaterialReflectivity',gloss),('A_LiveryVinylSelect',vinyl),('A_LiveryLayerSelect',layers),('A_ColorSelect',colours)]
# files that both the Tree menu and the dark menus bring must be in the installer's TreeScenes list, or it does not know whose copy is in the game
SHARED=['A_LiveryPaintSelect','A_LiveryMaterialReflectivity','A_LiveryVinylSelect','A_LiveryLayerSelect']
def scenes(src):
    for p in sorted(Path(src).glob('*.cs')):
        raw=p.read_bytes(); t=raw.decode('utf-8'); m=re.search(r'TreeScenes = new string\[(\d+)\](\s*\{)(.*?)\}\.Select',t,re.S)
        if not m: continue
        add=[n for n in SHARED if 'Scenes/Anthem/%s.xaml'%n not in m.group(3)]
        if not add: continue
        body=m.group(3).rstrip(); assert body.endswith('"')
        body+=', '+', '.join('"Scenes/Anthem/%s.xaml"'%n for n in add)
        t=t[:m.start(1)]+str(int(m.group(1))+len(add))+t[m.end(1):m.start(3)]+body+m.group(3)[len(m.group(3).rstrip()):]+t[m.end(3):]
        p.write_bytes(t.encode('utf-8')); print('TreeScenes +%d in'%len(add),p.name)
def main(src,res):
    res=Path(res); out=[]
    for n,f in SCREENS:
        t=end(f()); X.parseString(t.encode('utf-8')); out.append((n,t))
    tsv=res/'new-resources.tsv'; rows=tsv.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in rows else '\n'
    if not rows.endswith('\n'): rows+=nl
    for n,t in out:
        rel=REL%n; name='mod_left4_'+rel.replace('/','_')
        (res/name).write_bytes(t.replace('\n','\r\n').encode('utf-8'))
        line='%s\tmod:left4:%s'%(name,rel)
        if line not in rows.splitlines(): rows+=line+nl
    tsv.write_bytes(rows.encode('utf-8')); scenes(src)
    print('lpaint79:',len(out),'screens')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
