"""The shared car card (every menu without its own copy) showed no make: it reads VML_UpperMake, VML_BuildYear and VML_UpperModel,
which only the pages with their own card define. Put those three lists in Shared_Bars itself.
Usage: item_cardname79.py <src> <res>"""
import re,sys
from pathlib import Path
import xml.dom.minidom
res=Path(sys.argv[2]); KEYS=('VML_UpperMake','VML_BuildYear','VML_UpperModel')
frm=(res/'mod_left4_mediapc_UI_Scenes_Anthem_A_Upgrades.xaml')
ship=Path('ship/mod__left4__mediapc_UI_Scenes_Anthem_A_Upgrades.xaml')
page=(frm if frm.exists() else ship).read_bytes().decode('utf-8-sig').replace('\r\n','\n')
name='mod_mono_mediapc_UI_Resources_Anthem_Shared_Bars.xaml'; p=res/name
raw=(p if p.exists() else ship.with_name('mod__mono__mediapc_UI_Resources_Anthem_Shared_Bars.xaml')).read_bytes()
bom=raw[:3]==b'\xef\xbb\xbf'; s=raw.decode('utf-8-sig'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
if 'VHO_Shared79_' in s: print('already patched'); sys.exit()
def block(k,tag):
    m=re.search(r'<((?:local:)?%s)\b[^>]*?x:Key="%s"[^>]*?>.*?</\1>'%(tag,k),page,re.S); assert m,k
    return m.group().replace('x:Key="%s"'%k,'x:Key="VHO_Shared79_%s"'%k)
years=block('VML_ModelYears','MappingConverter'); n=years.count('MappingConverterEntry '); assert n>5,n; print('years',n)
blocks=[years]
for k in KEYS:
    b=block(k,'MultiConverter').replace('{StaticResource VML_ModelYears}','{StaticResource VHO_Shared79_VML_ModelYears}'); b=re.sub(r'\s*\n\s*','',b)
    assert re.findall(r'StaticResource (\w+)',b) in([],['VHO_Shared79_VML_ModelYears']),k; blocks.append(b)
    u='{StaticResource %s}'%k; assert s.count(u)==2,(k,s.count(u)); s=s.replace(u,'{StaticResource VHO_Shared79_%s}'%k)
a='<local:MappingConverter x:Key="VHO_Shared59_VHO_FloorAt"'; assert s.count(a)==1 and s.index(a)<s.index('VHO_Shared79_')
s=s.replace(a,''.join(blocks)+a); xml.dom.minidom.parseString(s.encode('utf-8'))
p.write_bytes((b'\xef\xbb\xbf' if bom else b'')+(s.replace('\n','\r\n') if crlf else s).encode('utf-8')); print('patched',name)
