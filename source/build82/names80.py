"""The second line of a long car name keeps its full distance.   item_names80.py <src> <res>"""
import re,sys
from pathlib import Path
import xml.dom.minidom as X
n=0; cars=set()
for p in sorted(Path(sys.argv[2]).glob('*.xaml')):
    raw=p.read_bytes(); t=raw.decode('utf-8')
    def block(m):
        def f(q):
            global n
            if float(q[3])>=29.5: return q[0]
            n+=1; cars.add(q[1]); return 'Key="%s" Value="%s,29.5,'%(q[1],q[2])
        return re.sub(r'Key="(\d+)" Value="(-?[\d.]+),(-?[\d.]+),',f,m[0])
    s=re.sub(r'<local:MappingConverter x:Key="(?:VHO_Shared59_)?VHO_NameAtB[012]".*?</local:MappingConverter>',block,t,flags=re.S)
    if s!=t: X.parseString(s.encode('utf-8')); p.write_bytes(s.encode('utf-8'))
print('names80: ok',n,'places,',len(cars),'cars')
