"""Build 71: the damaged-map message no longer asks for a ZIP. Both editions now give the "extract again" text that was already translated. Starts from build 69. The new Lenore pictures come from girls71.py."""
from pathlib import Path
import re
here=Path(__file__).resolve().parent; src=here.parent/'menu69'; NEW='T("GEN5 textures unavailable. Extract the complete Full package again.")'
for ed in('Light','Full'):
    s=(src/f'{ed}.6.0.cs').read_bytes().decode('utf-8-sig'); nl='\r\n' if '\r\n' in s else '\n'; s=s.replace('\r\n','\n')
    i=s.index('	private static string MapPackError56()\n'); j=s.index('\n	}\n',i); s=s[:i]+'	private static string MapPackError56()\n	{\n		return '+NEW+';'+s[j:]
    s,n=re.subn(r'\(Full58 \? '+re.escape(NEW)+r' : FormatUI\("GEN5 textures unavailable\. Under HUD → \{0\} select the latest HD-Map\.7z\.", T\("Browse…"\)\)\)',lambda m:NEW,s); assert n==1,n
    for v in('AssemblyFileVersion','AssemblyVersion'):
        z=f'{v}("6.0.0.69")'; assert s.count(z)==1; s=s.replace(z,z.replace('.69','.71'))
    (here/f'{ed}.6.0.cs').write_bytes(b'\xef\xbb\xbf'+s.replace('\n',nl).encode()); print(ed,'source written')
