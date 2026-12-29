"""Build 67: applied to the published build 66 source from menu66.

The packages carry normal folders instead of ZIPs inside the download:
  Custom/World, Custom/Textures (Full), maps/GEN5 (Full).
Each folder must match one fixed digest over every file name, size and SHA-256, the same strength
as the whole-ZIP hash used before. The old ZIP layout still works when the folder is absent.
The recorded map source name stays maps\\Gen4.zip so existing records stay valid.
"""
from pathlib import Path
import hashlib
here=Path(__file__).resolve().parent; src=here.parent/'menu66'
def once(s,a,b,n=1):
    assert s.count(a)==n,(s.count(a),a); return s.replace(a,b)
def digest(folder):
    rows=[]
    for p in folder.rglob('*'):
        if p.is_file():
            d=p.read_bytes(); rows.append(f"{p.relative_to(folder).as_posix()}|{len(d)}|{hashlib.sha256(d).hexdigest().upper()}\n")
    return len(rows),hashlib.sha256(''.join(sorted(rows)).encode()).hexdigest().upper()
full=here/'candidate/Full'
W,X,M=digest(full/'Custom/World'),digest(full/'Custom/Textures'),digest(full/'maps/GEN5')
assert W==digest(here/'candidate/Light/Custom/World') and (W[0],X[0],M[0])==(145,95,340); print(W,X,M)
HELPERS='''	private static string MapFolder67;

	private static bool PlainMap67()
	{
		return Full58 && Directory.Exists(System.IO.Path.Combine(FolderMaps58, "GEN5"));
	}

	private static string FolderFile67(string folder, string rel)
	{
		if (rel.Length > 512 || rel.IndexOf(':') >= 0 || rel.Split('/').Any((string p) => p.Length == 0 || p == "." || p == ".."))
		{
			throw new InvalidDataException();
		}
		return System.IO.Path.Combine(folder, rel.Replace('/', '\\\\'));
	}

	// Every file name, size and SHA-256 in the folder must match the released set exactly.
	// Windows Explorer can add Thumbs.db and desktop.ini, so those two names are skipped and never read.
	private static void CheckFolder67(string folder, int count, string digest)
	{
		string text = System.IO.Path.GetFullPath(folder);
		if ((File.GetAttributes(text) & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException();
		}
		List<string> list = new List<string>();
		Stack<string> stack = new Stack<string>();
		stack.Push(text);
		while (stack.Count != 0)
		{
			foreach (FileSystemInfo item in new DirectoryInfo(stack.Pop()).EnumerateFileSystemInfos())
			{
				if ((item.Attributes & FileAttributes.ReparsePoint) != 0)
				{
					throw new InvalidDataException();
				}
				if ((item.Attributes & FileAttributes.Directory) != 0)
				{
					stack.Push(item.FullName);
					continue;
				}
				if (item.Name.Equals("Thumbs.db", StringComparison.OrdinalIgnoreCase) || item.Name.Equals("desktop.ini", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (list.Count == count)
				{
					throw new InvalidDataException();
				}
				using FileStream fileStream = File.OpenRead(item.FullName);
				list.Add(item.FullName.Substring(text.Length + 1).Replace('\\\\', '/') + "|" + fileStream.Length.ToString(CultureInfo.InvariantCulture) + "|" + StreamHashMap56(fileStream) + "\\n");
			}
		}
		list.Sort(StringComparer.Ordinal);
		if (list.Count != count || Sha(Encoding.UTF8.GetBytes(string.Concat(list))) != digest)
		{
			throw new InvalidDataException();
		}
	}

	private static string CheckMap67()
	{
		string text = System.IO.Path.Combine(FolderMaps58, "GEN5");
		CheckFolder67(text, 340, "@MAP@");
		return text;
	}

	private static byte[] ReadTile67(string rel, long length, string expected)
	{
		string path = FolderFile67(MapFolder67, rel);
		if (!File.Exists(path))
		{
			return Gen4.DecodeTile(File.ReadAllBytes(path + ".mc"), rel, length, expected);
		}
		byte[] array = File.ReadAllBytes(path);
		if (length != 524428 || array.Length != length || Sha(array) != expected)
		{
			throw new InvalidDataException();
		}
		return array;
	}

	private static bool LoadWorldFolder67(List<KeyValuePair<string, WorldFile56>> needed, bool extra, string message)
	{
		string text = System.IO.Path.Combine(ExeDir, "Custom", extra ? "Textures" : "World");
		if ((extra && !Full58) || !Directory.Exists(text))
		{
			return false;
		}
		try
		{
			CheckFolder67(text, extra ? 95 : 145, extra ? "@TEX@" : "@WORLD@");
			int num = 0;
			foreach (KeyValuePair<string, WorldFile56> item in needed)
			{
				ReportWork58(10, ++num, needed.Count);
				byte[] array = File.ReadAllBytes(FolderFile67(text, item.Value.Member));
				if (!TextureAllocation63(array.Length, item.Value) || UnapprovedTextureHash63(Sha(array), item.Value.Hash))
				{
					throw new InvalidDataException(message);
				}
				WorldPending56.Add(item.Key, array);
			}
			return true;
		}
		catch (Exception ex) when (ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException || ex is NotSupportedException || ex is ArgumentException)
		{
			throw new IOException(message, ex);
		}
	}

'''.replace('@MAP@',M[1]).replace('@TEX@',X[1]).replace('@WORLD@',W[1])
for ed in('Light','Full'):
    s=(src/f'{ed}.6.0.cs').read_bytes().decode('utf-8-sig'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
    s=once(s,'	private static void LoadWorldGroup58(List<',HELPERS+'	private static void LoadWorldGroup58(List<')
    s=once(s,'T("World.zip is missing or changed. Extract the full VHO download again.")','T("The Custom\\\\World folder is missing or changed. Extract the full VHO download again.")')
    s=once(s,'		using Stream stream = OpenWorldGroup58(extra, message);\n','		if (LoadWorldFolder67(needed, extra, message))\n		{\n			return;\n		}\n		using Stream stream = OpenWorldGroup58(extra, message);\n')
    s=once(s,'			if (!File.Exists(text))\n			{\n				continue;\n			}\n			try\n			{\n				mapCheck.HadFile = true;\n				int num = ReadCore58(SelectedArchive58(text), 0, probe: true);',
             '			if (!File.Exists(text) && !PlainMap67())\n			{\n				continue;\n			}\n			try\n			{\n				mapCheck.HadFile = true;\n				int num = ((PlainMap67() && CheckMap67() != null) ? 1 : ReadCore58(SelectedArchive58(text), 0, probe: true));')
    s=once(s,'			ReportWork58(8);\n			fileStream = SelectedArchive58(FindSource57());','			ReportWork58(8);\n			if (PlainMap67())\n			{\n				MapFolder67 = CheckMap67();\n				FocusMap63 = 2;\n				CompactMap58 = true;\n				return;\n			}\n			fileStream = SelectedArchive58(FindSource57());')
    s=once(s,'		FocusMap63 = 0;\n		CompactMap58 = false;\n','		FocusMap63 = 0;\n		MapFolder67 = null;\n		CompactMap58 = false;\n')
    s=once(s,'		if (MapPackage56 == null)\n','		if (MapPackage56 == null && MapFolder67 == null)\n')
    s=once(s,'File.WriteAllBytes(temp, ReadFocusedMapTile63(MapPackage56, rel, expected.Item1, expected.Item2));','File.WriteAllBytes(temp, (MapFolder67 != null) ? ReadTile67(rel, expected.Item1, expected.Item2) : ReadFocusedMapTile63(MapPackage56, rel, expected.Item1, expected.Item2));')
    s=once(s,'		if (MapPackage56 != null)\n		{\n			return SelectedMapTile63','		if (MapPackage56 != null || MapFolder67 != null)\n		{\n			return SelectedMapTile63')
    # shared decoder for a tile that is already in memory
    s=once(s,'		byte[] array2 = new MapCodec().Work(new byte[(int)length], array);\n','		return DecodeTile(array, name, length, expected);\n	}\n\n	public static byte[] DecodeTile(byte[] array, string name, long length, string expected)\n	{\n		if ((length != 524428 && length != 2621592) || array.Length < 144 || array.Length > 4000000)\n		{\n			throw new InvalidDataException(name);\n		}\n		byte[] array2 = new MapCodec().Work(new byte[(int)length], array);\n')
    s=once(s,'6.0.0.66','6.0.0.67',s.count('6.0.0.66'))
    # GEN5 everywhere. Only the old package/record file name Gen4.zip and the 5.4.8 resource key stay.
    s=once(s,'((Detected58 == null) ? "" : ("\\n" + Detected58))','((Detected58 == null) ? "" : ("\\n" + (PlainMap67() ? System.IO.Path.Combine(FolderMaps58, "GEN5") : Detected58)))')
    s=s.replace('Gen4.ReadTile','GEN5.ReadTile').replace('Gen4.DecodeTile','GEN5.DecodeTile').replace('BundledGen4','BundledGEN5').replace('lastGen4','lastGEN5')
    s=once(s,'public static class Gen4\n','public static class GEN5\n')
    (here/f'{ed}.6.0.cs').write_bytes(b'\xef\xbb\xbf'+(s.replace('\n','\r\n') if crlf else s).encode())
