"""Frame counter: smaller and one pixel higher.   item_fps80.py <src> <res>"""
import sys
from pathlib import Path
p=Path(sys.argv[2])/'mod_hud_mediapc_UI_Scenes_Anthem_A_NotificationLayer.xaml'; t=p.read_bytes().decode('utf-8'); i=t.index('x:Name="VHO_FrameRate61"'); j=t.index('</Viewbox>',i); v=t[i:j]
A='<ScaleTransform ScaleX="0.75" ScaleY="0.75"/>'; B='<ScaleTransform ScaleX="0.56" ScaleY="0.56"/>'
if B not in v: assert v.count(A)==1; p.write_bytes((t[:i]+v.replace(A,B)+t[j:]).encode('utf-8'))
X='			double num45 = Math.Min(1.0, num42 / 0.875);'
for e in('Light','Full'):
    q=Path(sys.argv[1])/(e+'.6.0.cs'); s=q.read_bytes().decode('utf-8'); Y='			num44 += 1.1;'
    if Y not in s: assert s.count(X)==1,s.count(X); nl='\r\n' if X+'\r\n' in s else '\n'; q.write_bytes(s.replace(X,Y+nl+X).encode('utf-8'))
print('fps80: ok')
