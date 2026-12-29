"""Car select: empty slots draw nothing.   item_select80.py <src> <res>"""
import sys
from pathlib import Path
A='BasedOn=\\"{StaticResource H_Style_FullScreenCarousel_EmptyItemStyle}\\"><Setter Property=\\"Margin\\" Value=\\"" + text11 + "\\"/></Style>'
def main(src,res):
    t=(Path(res)/'mod_mono_mediapc_UI_Scenes_Anthem_A_CarSelect.xaml').read_text(encoding='utf-8-sig'); assert 'EmptyItemStyle' not in t and t.count('<local:WrapListBox.ItemTemplate>')==1
    for e in('Light','Full'):
        q=Path(src)/(e+'.6.0.cs'); s=q.read_bytes().decode('utf-8')
        if 'VHO_NoEmpty80' in s: continue
        assert s.count(A)==1,(e,s.count(A)); s=s.replace(A,A.replace('/></Style>','/><Setter Property=\\"Template\\"><Setter.Value><ControlTemplate TargetType=\\"Control\\"><!-- VHO_NoEmpty80 --></ControlTemplate></Setter.Value></Setter></Style>')); q.write_bytes(s.encode('utf-8'))
    print('select80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
