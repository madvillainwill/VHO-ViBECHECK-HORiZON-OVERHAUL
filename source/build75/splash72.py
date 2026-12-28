# Start menu: correct row size, no empty row while loading, first stage stacked like Continue / Settings / Exit
import pathlib, xml.dom.minidom
here=pathlib.Path(__file__).parent; name='mod_startlist_mediapc_UI_Scenes_Anthem_A_Splash.xaml'
raw=(here.parent/'menu71/patched-resources'/name).read_bytes(); bom=raw.startswith(b'\xef\xbb\xbf'); s=raw.decode('utf-8-sig'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
def one(a,b):
    global s; assert s.count(a)==1,(s.count(a),a[:80]); s=s.replace(a,b)
one('<local:CommonListBox.ItemContainerStyle AlternationCount="10000">','<local:CommonListBox.ItemContainerStyle>')
one('''      <Setter Property="Margin" Value="28,3,0,3"/>
    </Style>''','''      <Setter Property="Margin" Value="28,3,0,3"/>
      <!-- a row without text stays invisible, and keeps the focus -->
      <Style.Triggers><DataTrigger Binding="{Binding Text}" Value="{x:Null}"><Setter Property="Opacity" Value="0"/></DataTrigger><DataTrigger Binding="{Binding Text}" Value=""><Setter Property="Opacity" Value="0"/></DataTrigger></Style.Triggers>
    </Style>''')
one('''Margin="68,79,0,0" RenderTransformOrigin="0,0">
                <Grid.RenderTransform><ScaleTransform ScaleX="0.85" ScaleY="0.85"/></Grid.RenderTransform>
''','''Margin="68,79,0,0">
''')
one('<StackPanel Orientation="Horizontal" Margin="0">\n                                    <!-- press A to start-->','<StackPanel Margin="0">\n                                    <!-- press A to start-->')
old='" Background="#E9000000" BorderThickness="1.35" CornerRadius="4" Padding="11,10"><Border.BorderBrush><LinearGradientBrush StartPoint="0.5,0" EndPoint="0.5,1"><GradientStop Color="#FFB17BFF" Offset="0"/><GradientStop Color="#FF76EDD5" Offset="1"/></LinearGradientBrush></Border.BorderBrush><StackPanel Orientation="Horizontal" HorizontalAlignment="Center">'
for n,color,margin in(('VHO_StartAction161','#FFA970FF','0'),('VHO_StartAction261','#FF26E0C4','0,6,0,0')):
    one('x:Name="'+n+old,f'x:Name="{n}" Width="200" Height="36" Margin="{margin}" Background="#B0000000" BorderBrush="{color}" BorderThickness="1.35"><Viewbox Margin="12,1" HorizontalAlignment="Center" VerticalAlignment="Center" Stretch="Uniform" StretchDirection="DownOnly"><StackPanel Orientation="Horizontal">')
one('                                    <Decorator Width="9"/>\n','')
i=s.index('x:Name="VHO_StartAction161"'); j=s.index('</local:FZMaterial>',i); part=s[i:j]
assert part.count('</StackPanel></Border>')==2 and part.count('Margin="5,0,0,0" />')==2
part=part.replace('</StackPanel></Border>','</StackPanel></Viewbox></Border>').replace('Margin="5,0,0,0" />','CapHeight="15" Margin="5,0,0,0" />'); s=s[:i]+part+s[j:]
xml.dom.minidom.parseString(s.encode())
out=here/'patched-resources'/name; out.write_bytes((b'\xef\xbb\xbf' if bom else b'')+(s.replace('\n','\r\n') if crlf else s).encode())
print(out.name,len(raw),'->',out.stat().st_size)
