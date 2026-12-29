"""Minimap zooms out with speed in free roam.   item_zoom80.py <src> <res>"""
import sys,re
from pathlib import Path
sys.path.insert(0,str(Path(__file__).parent)); from item_tall80 import rep,save,num,K
MARK='VHO_Zoom80'; FAR,FAST=1250,75; RACE=500+200*(FAST-2)/48      # same zoom as before at every speed up to 50
TAG='{Binding Tag, RelativeSource={RelativeSource FindAncestor, AncestorType={x:Type local:HUDAnnaControl}}}'
def main(src,res):
    for v in('sharp','map_clear'):
        p=Path(res)/('mod_%s_mediapc_UI_Controls_HUDAnnaControl.xaml'%v); raw=p.read_bytes(); t=raw.decode('utf-8-sig')
        if MARK in t: continue
        t,n=re.subn(r'(x:Key="A_Double_MiniMap_MaxSpeed">)50(?:\.0)?<',lambda m:m[1]+str(FAST)+'<',t); assert n==1
        for name,cls in(('MiniMapView','MapViewControllerTrackingMiniMap'),('MiniMapAnchoredItemsView','MapViewControllerTrackingMiniMapAnchoring')):
            m=re.findall(r'<local:%s x:Name="%s".*?/>'%(cls,name),t,re.S); assert len(m)==1,(name,len(m)); r=m[0]; q=lambda b:'<Setter Property="MaxDistance" Value="%s"/>'%num(b)
            r,n=re.subn(r'\s+MaxDistance="\{StaticResource A_Double_MiniMap_MaxDistance\}"','',r); assert n==1
            key='VHO_Zoom80_'+name; r=re.sub(r'\s*/>$',' Style="{StaticResource %s}"/>'%key,r)+'<!-- VHO_Zoom80 -->'; t=rep(t,m[0],r)
            t=rep(t,'<UserControl.Resources>','<UserControl.Resources><Style x:Key="%s" TargetType="{x:Type local:%s}">%s<Style.Triggers><DataTrigger Binding="%s" Value="Race">%s</DataTrigger></Style.Triggers></Style>'%(key,cls,q(FAR*K),TAG,q(RACE*K)))
        save(p,raw,t)
    print('zoom80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
