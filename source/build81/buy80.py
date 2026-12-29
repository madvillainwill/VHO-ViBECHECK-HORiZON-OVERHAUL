"""The tab for new and used cars is called Buy Cars.   item_buy80.py <src> <res>"""
import sys
from pathlib import Path
import xml.dom.minidom as X
A=b'Heading="{Loc PauseMenu.IDS_TileTitle_BuyCar}"'; B=b'Heading="Buy Cars"'
def main(src,res):
    for m in('left4','mono','pause4'):
        p=Path(res)/('mod_%s_mediapc_UI_Scenes_Anthem_A_PauseMenu.xaml'%m); d=p.read_bytes()
        if B in d: continue
        assert d.count(A)==1,m; d=d.replace(A,B); X.parseString(d); p.write_bytes(d)
    assert A in (Path(res)/'mod_vanillamenu60_mediapc_UI_Scenes_Anthem_A_PauseMenu.xaml').read_bytes()
    print('buy80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
