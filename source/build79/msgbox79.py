"""Confirmation boxes: the prompt sits under the box, rows that are not picked have no line when there are one or two, and Exit Photo Mode opens at the top left."""
import re,sys
from pathlib import Path
import xml.dom.minidom
res=Path(sys.argv[2]); ship=Path('ship')
for o in('left4','mono'):
    name='mod_%s_mediapc_UI_Scenes_Anthem_A_MessageBox.xaml'%o; p=res/name
    raw=(p if p.exists() else ship/('mod__%s__mediapc_UI_Scenes_Anthem_A_MessageBox.xaml'%o)).read_bytes(); bom=raw[:3]==b'\xef\xbb\xbf'
    s=raw.decode('utf-8-sig'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
    if 'VHO_Box79' in s: print('already patched:',o); continue
    def rep(a,b):
        global s
        assert s.count(a)==1,(o,s.count(a),a[:90]); s=s.replace(a,b)
    # quiet line on rows that are not picked: only from three choices up
    m=re.findall(r'<Grid Visibility="\{Binding Visibility, ElementName=BackgroundMaterial\}" Opacity="0\.45" IsHitTestVisible="False">',s); assert len(m)==1,(o,len(m))
    rep(m[0],'<Grid Visibility="{Binding Visibility, ElementName=BackgroundMaterial}" IsHitTestVisible="False"><Grid.Style><Style TargetType="Grid"><Setter Property="Opacity" Value="0.45"/><Style.Triggers>'
        +''.join('<DataTrigger Binding="{Binding Items.Count, RelativeSource={RelativeSource AncestorType={x:Type Selector}}}" Value="%d"><Setter Property="Opacity" Value="0"/></DataTrigger>'%n for n in(1,2))+'</Style.Triggers></Style></Grid.Style>')
    # the prompt moves from its far-off bar to right under the box
    m=re.search(r'\n *<ContentControl\s+x:Name="BottomBar"\s+Style="\{StaticResource A_Style_ButtonBar\}">\s*(<ControllerButtonPanel\s+x:Name="PART_HelpPanel".*?/>)\s*</ContentControl>',s,re.S); assert m,o
    panel=re.sub(r'\s+',' ',m.group(1)); s=s[:m.start()]+s[m.end():]
    bar='<ContentControl x:Name="BottomBar" DockPanel.Dock="Bottom" Focusable="False" HorizontalAlignment="Left" Margin="0,8,0,0"><ContentControl.Template><ControlTemplate TargetType="ContentControl"><ContentPresenter HorizontalAlignment="Left" VerticalAlignment="Center"/></ControlTemplate></ContentControl.Template>'+panel+'</ContentControl>'
    a='<CommonListBox x:Name="PART_Menu"'; rep(a,bar+'\n                '+a)
    # Exit Photo Mode at the top left, every other box stays in the middle
    m=re.search(r'<Grid\s+Style="\{StaticResource A_Style_FrameworkElement_LayoutRoot\}">\s*<DockPanel\s+x:Name="MainContent"\s+HorizontalAlignment="Center"\s+VerticalAlignment="Center"\s+Style="\{StaticResource A_Style_FrameworkElement_DefaultTransition_0\}"\s+Width="\{StaticResource H_Width_PopUp\}">',s); assert m,o
    s=s[:m.start()]+'''<!-- VHO_Box79 --><Grid Style="{StaticResource A_Style_FrameworkElement_LayoutRoot}" Width="Auto" Height="Auto" HorizontalAlignment="Stretch" VerticalAlignment="Stretch" Margin="0">
            <DockPanel x:Name="MainContent" Width="{StaticResource H_Width_PopUp}">
                <DockPanel.Style><Style TargetType="{x:Type FrameworkElement}" BasedOn="{StaticResource A_Style_FrameworkElement_DefaultTransition_0}"><Setter Property="HorizontalAlignment" Value="Center"/><Setter Property="VerticalAlignment" Value="Center"/><Style.Triggers><DataTrigger Binding="{Binding Title, Converter={StaticResource A_StringToUpper}}" Value="EXIT PHOTO MODE"><Setter Property="HorizontalAlignment" Value="Left"/><Setter Property="VerticalAlignment" Value="Top"/><Setter Property="Margin" Value="12,60,0,0"/></DataTrigger></Style.Triggers></Style></DockPanel.Style>'''+s[m.end():]
    xml.dom.minidom.parseString(s.encode('utf-8')); p.write_bytes((b'\xef\xbb\xbf' if bom else b'')+(s.replace('\n','\r\n') if crlf else s).encode('utf-8')); print('patched:',o)
