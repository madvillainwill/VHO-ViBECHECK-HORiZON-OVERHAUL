"""Build 66: applied to the finished build 65 source from menu65 (after installer60.py).

1. Saved configs: 6.0 writes "v2". A "v1" config comes from 5.4.8 or older, where dark menus
   were part of huda/left4 and the rear chrome delete was part of two smoked-tail options.
2. Visible "Gen4" wording for the current map and scenery becomes "GEN5". File names stay.
"""
from pathlib import Path
import re
here=Path(__file__).resolve().parent; src=here.parent/'menu65'
def once(s,a,b,n=1):
    assert s.count(a)==n,(s.count(a),a); return s.replace(a,b)
for ed in('Light','Full'):
    s=(src/f'{ed}.6.0.cs').read_bytes().decode('utf-8-sig'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
    s=once(s,'return string.Join("|", "v1", string.Join(",", ids.Concat','return string.Join("|", "v2", string.Join(",", ids.Concat')
    s=once(s,'''		if ((array.Length != 9 && array.Length != 10) || array[0] != "v1" || (''','''		if (array.Length > 1 && array[0] == "v1")
		{
			array[0] = "v2";
			array[1] = OldChoices66(array[1]);
		}
		if ((array.Length != 9 && array.Length != 10) || array[0] != "v2" || (''')
    s=once(s,'''	private static string[] ReadConfig(string text)
''','''	private static string OldChoices66(string ids)
	{
		HashSet<string> hashSet = new HashSet<string>(ids.Split(','));
		if (hashSet.Contains("huda") || hashSet.Contains("left4"))
		{
			hashSet.Add("dark60");
		}
		if (hashSet.Contains("smokenisfairlady432z69"))
		{
			hashSet.Add("chrome60fairlady");
		}
		if (hashSet.Contains("smokenisskyline2000gtr71"))
		{
			hashSet.Add("chrome60skyline");
		}
		return string.Join(",", hashSet.OrderBy((string x) => x, StringComparer.Ordinal).ToArray());
	}

	private static string[] ReadConfig(string text)
''')
    s=once(s,'StringComparison.Ordinal))) || array[1] != "v1")','StringComparison.Ordinal))) || (array[1] != "v1" && array[1] != "v2"))')
    s,n=re.subn(r'(?<![A-Za-z])Gen4(?!\.zip|\.ReadTile|\s*\n)','GEN5',s); print(ed,'wording',n)
    s=once(s,'6.0.0.65','6.0.0.66',s.count('6.0.0.65'))
    left=[l.strip()[:120] for l in s.split('\n') if 'Gen4' in l]; print(*left,sep='\n')
    (here/f'{ed}.6.0.cs').write_bytes(b'\xef\xbb\xbf'+(s.replace('\n','\r\n') if crlf else s).encode())
