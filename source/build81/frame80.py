"""Loading videos and own loading pictures at 80% in a black frame.   item_frame80.py <src> <res>"""
import sys
from pathlib import Path
V='<Viewbox Stretch=\\"UniformToFill\\" HorizontalAlignment=\\"Center\\" VerticalAlignment=\\"Center\\"><Grid Width=\\"1920\\" Height=\\"1080\\">'
A='<Grid><Grid.RowDefinitions><RowDefinition Height=\\"10*\\"/><RowDefinition Height=\\"80*\\"/><RowDefinition Height=\\"10*\\"/></Grid.RowDefinitions><Grid.ColumnDefinitions><ColumnDefinition Width=\\"10*\\"/><ColumnDefinition Width=\\"80*\\"/><ColumnDefinition Width=\\"10*\\"/></Grid.ColumnDefinitions><local:FZMaterial Grid.RowSpan=\\"3\\" Grid.ColumnSpan=\\"3\\" Color=\\"#FF000000\\"/><Decorator Grid.Row=\\"1\\" Grid.Column=\\"1\\" ClipToBounds=\\"True\\">'
W=[('<RowDefinition Height=\\"80*\\"/><RowDefinition Height=\\"20*\\"/></Grid.RowDefinitions>\\n<local:FZMaterial Grid.RowSpan=\\"2\\" Color=\\"#FF0B0C14\\"/>\\n<Viewbox Grid.Row=\\"0\\"','<RowDefinition Height=\\"7*\\"/><RowDefinition Height=\\"74*\\"/><RowDefinition Height=\\"19*\\"/></Grid.RowDefinitions>\\n<local:FZMaterial Grid.RowSpan=\\"3\\" Color=\\"#FF000000\\"/>\\n<Grid Grid.Row=\\"1\\"><Grid.ColumnDefinitions><ColumnDefinition Width=\\"5*\\"/><ColumnDefinition Width=\\"90*\\"/><ColumnDefinition Width=\\"5*\\"/></Grid.ColumnDefinitions><Viewbox Grid.Column=\\"1\\"'),
 ('<Canvas Width=\\"3840\\" Height=\\"1600\\" ClipToBounds=\\"True\\">','<Canvas Width=\\"3360\\" Height=\\"1400\\" ClipToBounds=\\"True\\">'),
 ('VHO-legend.png\\" Canvas.Left=\\"0\\" Canvas.Top=\\"0\\"','VHO-legend.png\\" Canvas.Left=\\"0\\" Canvas.Top=\\"-70\\"'),
 ('</Canvas></Viewbox>\\n<Grid Grid.Row=\\"1\\">','</Canvas></Viewbox></Grid>\\n<Grid Grid.Row=\\"2\\">'),
 ('<RowDefinition Height=\\"24*\\"/><RowDefinition Height=\\"132*\\"/><RowDefinition Height=\\"60*\\"/>','<RowDefinition Height=\\"24*\\"/><RowDefinition Height=\\"140*\\"/><RowDefinition Height=\\"52*\\"/>')]
def main(src,res):
    for e in('Light','Full'):
        q=Path(src)/(e+'.6.0.cs'); s=q.read_bytes().decode('utf-8')
        if 'VHO_Frame80' in s: continue
        a='return Encoding.UTF8.GetBytes(SwapOne(text, "<!-- VHO own pictures -->", stringBuilder.ToString()));'; assert s.count(a)==1
        s=s.replace(a,'return Encoding.UTF8.GetBytes(SwapOne(text, "%s<!-- VHO own pictures --></Grid></Viewbox>", "<!-- VHO_Frame80 -->%s%s" + stringBuilder.ToString() + "</Grid></Viewbox></Decorator></Grid>"));'%(V,A,V))
        i=s.index('private static byte[] Guide59(string page)'); j=s.index('\n\t}',i); g=s[i:j]
        for x,y in W: assert g.count(x)==1,(e,g.count(x),x[:90]); g=g.replace(x,y)
        s=s[:i]+g+s[j:]; q.write_bytes(s.encode('utf-8'))
    print('frame80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
