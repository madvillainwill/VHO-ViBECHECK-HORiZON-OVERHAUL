"""Pause map: same size and fade as the minimap, picked when the menu opens.   item_pausemap80.py <src> <res>"""
import sys,re
from pathlib import Path
import xml.dom.minidom as X
F='mod_left4_mediapc_UI_Scenes_Anthem_A_PauseMenu.xaml'; HUD='mod_sharp_mediapc_UI_Controls_HUDAnnaControl.xaml'; MARK='VHO_MapTile80'
def rep(t,a,b): assert t.count(a)==1,(t.count(a),a[:110]); return t.replace(a,b)
FOC='<MultiDataTrigger><MultiDataTrigger.Conditions><Condition Binding="{Binding (AttachedTileMenu.TileMenuNavigationManager).SelectedTile.(TileMenuNavigationManager.GridX), RelativeSource={RelativeSource AncestorType=Page}, FallbackValue={x:Static CompareResult.LessThan}, Converter={CompareConverter Value=0}}" Value="{x:Static CompareResult.GreaterThan}"/><Condition Binding="{Binding IsMouseOver, RelativeSource={RelativeSource Self}}" Value="False"/></MultiDataTrigger.Conditions><Setter Property="Focusable" Value="False"/></MultiDataTrigger>'
TILE='''
<FZButton x:Name="VHO_MapTile80" PropertySetter.Property="{x:Null}" Grid.Column="0" Grid.Row="9" Grid.ColumnSpan="1" Grid.RowSpan="1" TileMenuNavigationManager.GridX="0" TileMenuNavigationManager.GridY="119" TileMenuNavigationManager.GridHeight="1" TileMenuNavigationManager.GridWidth="7" TileMenuNavigationManager.InitialSelection="True" Margin="30,0,44,0" HorizontalAlignment="Stretch" VerticalAlignment="Stretch">
                            <FZButton.Style><Style TargetType="FZButton" BasedOn="{StaticResource H_Style_WorldMapTile_Default}"><Setter Property="CommandParameter" Value="{Binding ElementName=PART_Button_Campaign_Map}"/><Style.Triggers>'''+FOC+'''</Style.Triggers></Style></FZButton.Style>
                            <FZButton.Template><ControlTemplate TargetType="FZButton"><Grid/></ControlTemplate></FZButton.Template>
                            <FZButton.DataContext>
                                <TileMenuDataItem
                                    Heading="{Loc PauseMenu.IDS_TileTitle_Map}"
                                    Description="{Binding WorldMapTileDescription, RelativeSource={RelativeSource AncestorType=Page}}"/>
                            </FZButton.DataContext>
                        </FZButton>'''
CS='''	// VHO_PauseMap80: the map in the pause menu has the size of the minimap
	private static byte[] PauseMap80(byte[] data)
	{
		string t = Encoding.UTF8.GetString(data);
		string mark = "<!-- VHO_MapSize80 -->";
		if (!t.Contains(mark)) return data;
		Place[] all = Decode(RenderLayout);
		FitAll(all);
		Place p = Positioned(all, 0, mini: false);
		if (!p.Visible || p.Size == 100) return data;
		double size = (double)p.Size / 100.0;
		double ui = (double)UiScale() / 100.0;
		double hold = 0.66 / ui;
		double room = (1080.0 + 2.0 * VBand(ScreenAspect(), ui) - (188.0 + (14.25 + 723.25 * size) * hold)) / 812.0;
		string line = "Margin=\\"4,0,0,739.25\\"";
		Regex menu = new Regex("<ScaleTransform ScaleX=\\"([\\\\d.]+)\\" ScaleY=\\"[\\\\d.]+\\"/><ScaleTransform ScaleX=\\"0\\\\.704\\" ScaleY=\\"0\\\\.704\\"/>");
		if (t.Split(new string[1] { mark }, StringSplitOptions.None).Length != 2 || t.Split(new string[1] { line }, StringSplitOptions.None).Length != 2 || menu.Matches(t).Count != 2) throw new InvalidDataException("Pause map changed.");
		t = t.Replace(mark, "<Grid.LayoutTransform>" + ScaleXY(size) + "</Grid.LayoutTransform>").Replace(line, "Margin=\\"4,0,0," + Num(16.0 + 723.25 * size) + "\\"");
		t = menu.Replace(t, (Match m) => ScaleXY(Math.Min(double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), room)) + "<ScaleTransform ScaleX=\\"0.704\\" ScaleY=\\"0.704\\"/>");
		return Encoding.UTF8.GetBytes(t);
	}

'''
def brush(t,k): m=re.findall(r'<LinearGradientBrush x:Key="%s".*?</LinearGradientBrush>'%k,t,re.S); assert len(m)==1,k; return re.sub(r'\s+',' ',m[0])
def main(src,res):
    p=Path(res)/F; raw=p.read_bytes(); crlf=b'\r\n' in raw; bom=raw.startswith(b'\xef\xbb\xbf'); t=raw.decode('utf-8-sig')
    if MARK not in t:
        h=(Path(res)/HUD).read_text(encoding='utf-8-sig')
        for k in('VML_Brush_MapCorner','VML_Brush_MapLowerEdge','VCCC_Brush_RectangularMapAlpha','VML_Brush_MapFrameFade'): assert brush(t,k)==brush(h,k),'fade differs '+k
        m=re.search(r'<Grid x:Name="VML_MapFrame" Width="541\.2" Height="723\.25"[^>]*>',t); t=t[:m.end()]+'<!-- VHO_MapSize80 -->'+t[m.end():]
        a='<DataTrigger Binding="{Binding IsKeyboardFocusWithin, ElementName=PART_Button_Campaign_Map}" Value="True"><Setter Property="Visibility" Value="Visible"/></DataTrigger></Style.Triggers></Style></Grid.Style>'
        t=rep(t,a,a.replace('</Style.Triggers>',a[:a.index('</Style.Triggers>')].replace('PART_Button_Campaign_Map',MARK)+'</Style.Triggers>',1))
        i=t.index('x:Name="PART_Button_Campaign_SyncAndExit"'); j=t.index('</FZButton>',i)+len('</FZButton>'); t=t[:j]+(TILE.replace('\n','\r\n') if crlf else TILE)+t[j:]
        i=t.index('x:Name="VHO_Tree"'); j=t.index('</Grid.RowDefinitions>',i); assert t[i:j].count('<RowDefinition ')==119; t=t[:j]+'<RowDefinition Height="4"/>'+t[j:]
        t=rep(t,' TileMenuNavigationManager.InitialSelection="True" TileMenuNavigationManager.GridX="0" TileMenuNavigationManager.GridY="0"',' TileMenuNavigationManager.GridX="0" TileMenuNavigationManager.GridY="0"') if t.count(' TileMenuNavigationManager.InitialSelection="True" TileMenuNavigationManager.GridX="0" TileMenuNavigationManager.GridY="0"')==1 else re.sub(r'\s+TileMenuNavigationManager\.InitialSelection="True"(?=\s+TileMenuNavigationManager\.GridX="0"\s+TileMenuNavigationManager\.GridY="0")','',t,count=1)
        assert t.count('InitialSelection="True"')==1 and t.index('InitialSelection="True"')>t.index('x:Name="VHO_MapTile80"')
        SHOW='<Grid.Style><Style TargetType="Grid"><Setter Property="Visibility" Value="Collapsed"/><Style.Triggers>'+''.join('<DataTrigger Binding="{Binding %s}" Value="True"><Setter Property="Visibility" Value="Visible"/></DataTrigger>'%b for b in('IsKeyboardFocusWithin, ElementName=PART_Button_Campaign_Map','IsKeyboardFocusWithin, ElementName='+MARK,'IsMouseOver, ElementName=VHO_MapClick80'))+'</Style.Triggers></Style></Grid.Style>'
        i=t.index('<Grid x:Name="VHO_MapComet79" '); c=re.compile(r'<FZButton Focusable="False" Command="\{Binding MapCommand, RelativeSource=\{RelativeSource AncestorType=Page\}\}"').search(t,i); j=c.start()
        TAG='<Grid IsHitTestVisible="False" HorizontalAlignment="Left" VerticalAlignment="Top" Margin="16,16,0,0">'+SHOW+'<Border Background="#FFA970FF"><FZTextBlock Text="{Loc PauseMenu.IDS_TileTitle_Map}" FontFamily="Horizon_A" CapHeight="17" Color="#FF0B0713" TextWrapping="NoWrap" Margin="14,11,14,11" HorizontalAlignment="Left" VerticalAlignment="Center"/></Border></Grid>'
        t=t[:i]+'<!-- VHO_MapPick80 --><Grid IsHitTestVisible="False">'+SHOW+t[i:j].rstrip()+'</Grid>'+TAG+c[0].replace('<FZButton ','<FZButton x:Name="VHO_MapClick80" ')+t[c.end():]
        k=t.index('ElementName=VHO_MapTile80}"'); m=t.index('<Border BorderThickness="3"',k); assert m-k<400; t=t[:m]+t[m:].replace('BorderThickness="3"','BorderThickness="6"',1)
        X.parseString(t.encode('utf-8')); p.write_bytes((b'\xef\xbb\xbf' if bom else b'')+t.encode('utf-8'))
    for e in('Light','Full'):
        q=Path(src)/(e+'.6.0.cs'); raw=q.read_bytes(); s=raw.decode('utf-8'); nl='\r\n' if '\r\n' in s[:4000] else '\n'
        if 'PauseMap80' in s: continue
        f='\tprivate static byte[] EditHud(string part, string rel, byte[] data)'; s=rep(s,f,CS.replace('\n',nl)+f)
        a='\t\tif (part == "telemetry" && rel.EndsWith("/A_Telemetry.xaml")) return TelemetryPlace80(data);'+nl
        s=rep(s,a,a+'\t\tif (part == "left4" && rel == "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml") return PauseMap80(data);'+nl)
        s=rep(s,'&& !rel.EndsWith("/A_Telemetry.xaml")) ? new string[1]','&& !rel.EndsWith("/A_Telemetry.xaml") && !rel.EndsWith("/A_PauseMenu.xaml")) ? new string[1]'); q.write_bytes(s.encode('utf-8'))
    print('pausemap80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
