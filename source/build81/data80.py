"""Car lists packed as compressed resources.   item_data80.py <src> <res>"""
import sys,re,base64
from pathlib import Path
res=Path(sys.argv[2]); tsv=res/'new-resources.tsv'; W=[('Vehicle[] Definitions61()','cars80.bin','vho:cars80'),('void LoadTint74()','tint80.bin','vho:tint80')]; seen={}
READ='''	private static byte[] Data80(string name)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
		if (stream == null) throw new InvalidDataException("Missing data: " + name);
		using MemoryStream copy = new MemoryStream();
		stream.CopyTo(copy);
		return copy.ToArray();
	}

'''
for e in('Light','Full'):
    p=Path(sys.argv[1])/(e+'.6.0.cs'); s=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in s[:4000] else '\n'
    for f,n,r in W:
        i=s.index(f); m=re.compile(r'Convert\.FromBase64String\("([A-Za-z0-9+/=]+)"\)').search(s,i); assert m and m.start()-i<400 and len(m[1])>100000; b=base64.b64decode(m[1]); assert seen.setdefault(n,b)==b,'editions differ'
        (res/n).write_bytes(b); s=s[:m.start()]+'Data80("%s")'%r+s[m.end():]
    a='\tprivate static Vehicle[] Definitions61()'; assert s.count(a)==1; s=s.replace(a,READ.replace('\n',nl)+a); p.write_bytes(s.encode('utf-8'))
t=tsv.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in t else '\n'; t=t.rstrip('\r\n')+nl+''.join('%s\t%s%s'%(n,r,nl) for _,n,r in W); tsv.write_bytes(t.encode('utf-8')); print('data80:',{k:len(v)>>10 for k,v in seen.items()},'KB')
