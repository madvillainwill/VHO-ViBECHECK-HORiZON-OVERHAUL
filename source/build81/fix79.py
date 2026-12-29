"""Names on the two video Browse buttons, so the window tests can press them. A video that was just picked is always read again. Usage: item_fix79.py <src> <res>"""
import sys
from pathlib import Path
for ed in('Light','Full'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8')
    if 'VideoBrowse79' in s: print('already patched:',ed); continue
    i=s.index('private static Border VideoPanel(string id)'); j=s.index('Action action = delegate',i); assert s.count('private static Border VideoPanel(string id)')==1
    g='&& !Encoding.UTF8.GetString(b).Contains("VML_UpgradeColumn"))'; assert s.count(g)==1,s.count(g)   # the L menus of 79 already fit every screen: nothing to resize
    s=s.replace(g,'&& !Encoding.UTF8.GetString(b).Contains("VML_UpgradeColumn") && !Encoding.UTF8.GetString(b).Contains("VHO_L79"))'); j=s.index('Action action = delegate',s.index('private static Border VideoPanel(string id)'))
    s=s[:j]+'choose.Name = "VideoBrowse79" + id; '+s[j:];
    nl='\r\n' if '\r\n' in s else '\n'; c='CopyVideo(file, to);'+nl; assert s.count(c)==1,s.count(c); s=s.replace(c,'CopyVideo(file, to); Reread79(to);'+nl)
    h='\tprivate static void CopyVideo(string file, string to)'; assert s.count(h)==1
    s=s.replace(h,('\t// forget what VHO remembers about a file it has just replaced\n\tprivate static void Reread79(string path)\n\t{\n\t\tDictionary<string, Tuple<string, string>> reads = Reads75;\n\t\tif (reads == null) return;\n\t\tlock (reads)\n\t\t{\n\t\t\tforeach (string key in reads.Keys.Where((string x) => string.Equals(x, path, StringComparison.OrdinalIgnoreCase)).ToList()) reads.Remove(key);\n\t\t}\n\t}\n\n').replace('\n',nl)+h)
    p.write_bytes(s.encode('utf-8')); print('patched:',ed)
