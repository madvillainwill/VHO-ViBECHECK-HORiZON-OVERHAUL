"""Two sound options.
VHO edits the player's own sound file. No game data is packed: only a list of positions and 4-byte volumes, with the checksums before and after.
Usage: item_quiet79.py <src> <res>"""
import sys
from pathlib import Path
import xml.dom.minidom
src,res=Path(sys.argv[1]),Path(sys.argv[2]); HERE=Path(__file__).resolve().parent/'quiet79'
B='media/audio/fmodbanks/'; RADIO='"media/audio/fmodbanks/GLB_RadioPressStart.assets.bank"'
def rep(s,a,b,n=1): assert s.count(a)==n,(s.count(a),a[:110]); return s.replace(a,b)
MODS='''		new Mod
		{
			Id = "crowd79",
			Group = "GAME",
			Title = "No crowd noise",
			Untested = true,
			Parts = new string[1] { "crowd79" },
			Blurb = "Silences the crowds. Some festival background sound may go quiet too."
		},
		new Mod
		{
			Id = "horns79",
			Group = "GAME",
			Title = "Quieter horns",
			Untested = true,
			Parts = new string[1] { "horns79" },
			Blurb = "Your horn and other players' horns at half volume."
		},
'''
CODE='''
	// VHO_Quiet79: sound files VHO edits in place, always with a backup of the player's own file
	private static readonly string[] Quiet79 = new string[2] { "media/audio/fmodbanks/GLB_Crowd.bank", "media/audio/fmodbanks/GLB_Horns.bank" };

	private static byte[] QuietList79(string part, string rel)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("mod:" + part + ":" + rel);
		byte[] list = new byte[stream.Length];
		ReadFull(stream, list, 0, list.Length);
		if (list.Length < 80 || (list.Length - 68) % 12 != 0) throw new InvalidDataException("Bad sound list: " + rel);
		return list;
	}

	private static string QuietHash79(byte[] list, bool edited) => BitConverter.ToString(list, edited ? 36 : 4, 32).Replace("-", "");

	// the player's own untouched file: the backup once VHO has changed the file, otherwise the game's
	private static byte[] QuietStock79(string part, string rel)
	{
		byte[] list = QuietList79(part, rel);
		foreach (string path in new[] { BackupPath(rel), Target(rel) })
		{
			if (!File.Exists(path) || new FileInfo(path).Length != BitConverter.ToInt32(list, 0)) continue;
			byte[] data = File.ReadAllBytes(path);
			if (Sha(data) == QuietHash79(list, false)) return data;
		}
		return null;
	}

	private static byte[] QuietBytes79(string part, string rel)
	{
		byte[] list = QuietList79(part, rel), data = QuietStock79(part, rel);
		if (data == null) throw new IOException(T("This sound file isn't the version VHO knows, so it was left alone.") + " " + rel);
		for (int i = 68; i < list.Length; i += 12)
		{
			int at = BitConverter.ToInt32(list, i);
			for (int k = 0; k < 4; k++)
			{
				if (data[at + k] != list[i + 4 + k]) throw new InvalidDataException("Sound list does not fit: " + rel);
				data[at + k] = list[i + 8 + k];
			}
		}
		if (Sha(data) != QuietHash79(list, true)) throw new InvalidDataException("Sound edit failed verification: " + rel);
		return data;
	}

	// asked before anything is written, so a game update can't stop an Apply halfway
	private static void CheckQuiet79(List<string> want)
	{
		foreach (Mod m in Mods.Where((Mod x) => want.Contains(x.Id) && (x.Id == "crowd79" || x.Id == "horns79")))
		{
			foreach (string rel in m.Files)
			{
				string now = FpFile(Target(rel));
				if (now != QuietHash79(QuietList79(m.Id, rel), true) && QuietStock79(m.Id, rel) == null)
				{
					throw new IOException(FormatUI("{0} doesn't fit this version of the game. Uncheck it, then try again.", T(m.Title)));
				}
			}
		}
	}

'''
for ed in('Light','Full'):
    p=src/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
    if 'VHO_Quiet79' in s: print('already patched:',ed); continue
    a='		new Mod\n		{\n			Id = "drivatars",\n'; s=rep(s,a,MODS+a)
    s=rep(s,'file == '+RADIO+' || Splash.Contains(file)','file == '+RADIO+' || Quiet79.Contains(file) || Splash.Contains(file)')
    s=rep(s,'if (!OwnPath(text) && !(text == '+RADIO+'))','if (!OwnPath(text) && !(text == '+RADIO+') && !Quiet79.Contains(text))')
    s=rep(s,'(text == '+RADIO+' || Splash.Contains(text)) && FpFile','(text == '+RADIO+' || Quiet79.Contains(text) || Splash.Contains(text)) && FpFile')
    a='			if (HelpTexture(rel))\n			{\n				return FpCache[key] = Sha(PartBytes(part, rel));'
    s=rep(s,a,'			if (part == "crowd79" || part == "horns79")\n			{\n				return FpCache[key] = QuietHash79(QuietList79(part, rel), true);\n			}\n'+a)
    a='	private static byte[] PartBytes(string part, string rel)\n	{\n'; s=rep(s,a,CODE.lstrip('\n')+a+'		if (part == "crowd79" || part == "horns79") return QuietBytes79(part, rel);\n')
    s=rep(s,'		CheckSplashes(want2);\n','		CheckSplashes(want2);\n		CheckQuiet79(want2);\n')
    s=rep(s,'RowOrder = new string[9] { "huda", "left4", "splash", "logo", "loadvideo", "startvideo", "audio58", "weather", "drivatars" };','RowOrder = new string[11] { "huda", "left4", "splash", "logo", "loadvideo", "startvideo", "audio58", "weather", "drivatars", "crowd79", "horns79" };')
    p.write_bytes((s.replace('\n','\r\n') if crlf else s).encode('utf-8')); print('patched:',ed)
t=res/'new-resources.tsv'; rows=t.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in rows else '\n'
if not rows.endswith(nl): rows+=nl
for part,f in(('crowd79','GLB_Crowd.bank'),('horns79','GLB_Horns.bank')):
    n='mod_%s_%s.bin'%(part,f); (res/n).write_bytes((HERE/(part+'.bin')).read_bytes()); line='%s\tmod:%s:%s%s'%(n,part,B,f)
    if line not in rows: rows+=line+nl
t.write_bytes(rows.encode('utf-8')); print('sound lists added')
