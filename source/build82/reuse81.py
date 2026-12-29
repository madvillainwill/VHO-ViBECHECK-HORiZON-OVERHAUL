"""Uses a leftover backup again when it is byte for byte the game's own file.   item_reuse81.py <src> <res>"""
import sys
from pathlib import Path
E=[('''!State.ContainsKey(key2 + "|backup")))
				{
					throw new IOException("Original backup protected. Review the changed file before APPLY: " + key2);''','''!State.ContainsKey(key2 + "|backup")) && !SameBackup81(key2, path))
				{
					throw new IOException("Original backup protected. Review the changed file before APPLY: " + key2);'''),
('''					if (File.Exists(text10))
					{
						throw new IOException("Original backup protected.''','''					if (File.Exists(text10) && !SameBackup81(item10, text10))
					{
						throw new IOException("Original backup protected.'''),
('''					Swap(text10, delegate(string temp)
					{
						File.Copy(path2, temp, overwrite: false);
					});
					Unlock(text10);
					if (ReviewHash(text10) != value4''','''					if (!File.Exists(text10))
					{
						Swap(text10, delegate(string temp)
						{
							File.Copy(path2, temp, overwrite: false);
						});
						Unlock(text10);
					}
					if (ReviewHash(text10) != value4''')]
H='''	// VHO_Reuse81: a leftover backup without an owner that equals the game's file byte for byte
	private static bool SameBackup81(string rel, string backup)
	{
		string live = Target(rel);
		if (State.ContainsKey(rel) || State.ContainsKey(rel + "|backup") || !File.Exists(backup) || !File.Exists(live) || Blank(live) || Blank(backup))
		{
			return false;
		}
		if (((File.GetAttributes(backup) | File.GetAttributes(live)) & FileAttributes.ReparsePoint) != 0)
		{
			return false;
		}
		return new FileInfo(backup).Length == new FileInfo(live).Length && ReviewHash(backup) == ReviewHash(live);
	}

'''
for ed in('Light','Full'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); crlf='\r\n' in raw; s=raw.replace('\r\n','\n')
    if 'VHO_Reuse81' in s: print('already',ed); continue
    for a,b in E: assert s.count(a)==1,(ed,s.count(a),a[:90]); s=s.replace(a,b)
    a='	private static string AudioScan58('; assert s.count(a)==1; s=s.replace(a,H+a); p.write_bytes((s.replace('\n','\r\n') if crlf else s).encode('utf-8')); print('reuse81:',ed)
