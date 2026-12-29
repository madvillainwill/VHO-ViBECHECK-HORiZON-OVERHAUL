"""Takes the black floor shadow off the car card.   item_shadow81.py <src> <res>"""
import re,sys
from pathlib import Path
import xml.dom.minidom as X
MARK='VHO_Shadow81'; LR,LF,OFF,LEN=.185,.165,2.,9.
def brush(nx):
    q=1+nx*nx; P=lambda f:'%.5f,%.5f'%((300+nx*f/q)/600,(300+f/q)/600)
    return '<Grid.OpacityMask><LinearGradientBrush StartPoint="%s" EndPoint="%s"><GradientStop Offset="0" Color="#FFFFFFFF"/><GradientStop Offset="1" Color="#00FFFFFF"/></LinearGradientBrush></Grid.OpacityMask><local:FZMaterial Color="#00000000"/>'%(P(OFF),P(OFF+LEN))
A='<!-- %s --><Grid Width="600" Height="600" IsHitTestVisible="False">'%MARK+brush(LR)+'<Grid Width="600" Height="600">'+brush(-LF); B='</Grid></Grid>'
def main(res):
    n=0
    for p in sorted(Path(res).glob('*.xaml')):
        raw=p.read_bytes(); t=raw.decode('utf-8')
        if MARK in t or 'x:Name="VHO_CarFloor"' not in t: continue
        o=[];k=0
        for m in re.finditer(r'<(?:local:)?FZMaterial x:Name="VML_(?:Driving|Pause)Thumbnail".*?</(?:local:)?FZMaterial>',t,re.S):
            f=t.rfind('x:Name="VHO_CarFloor"',0,m.start()); assert 0<m.start()-f<900,(p.name,m.start()-f); b=m[0]
            c,q=re.subn(r'<(local:)?FZMaterial\.OpacityMask>.*?</(local:)?FZMaterial\.OpacityMask>','',b,flags=re.S); assert q==1,(p.name,q)
            o+=[t[k:m.start()],A,c,B]; k=m.end()
        assert o,p.name; t=''.join(o)+t[k:]; X.parseString(t.lstrip('\ufeff').encode('utf-8')); p.write_bytes(t.encode('utf-8')); n+=1
    print('shadow81: ok',n,'screens')
if __name__=='__main__': main(sys.argv[2])
