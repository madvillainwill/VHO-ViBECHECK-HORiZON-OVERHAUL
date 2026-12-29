"""A faster, calmer installer (key speed). Nothing here changes what is installed.
 VHO_Hash75      SHA-256 through CNG: the old class opens a new key container for every file
 VHO_Start75     the window waits for the background check before it works out the APPLY button (Light froze for that long)
 VHO_Save75      the install record is renamed over the old one instead of ReplaceFile, and forced to the disk at the end of a run
 VHO_Folders75   one status pass looks at each folder above the car files once
 VHO_Reads75     one Apply reads an installed file once while its size and dates stay the same, and always again before it replaces or deletes it
 VHO_Tiles75     a map tile that is already right is not drawn again; only the game's own tile is checked
 VHO_Packs75     a car pack is read once per size and dates, several packs at a time
 VHO_Ahead75     Full's HD map tiles are unpacked four at a time
Usage: item_speed.py <folder with Light.6.0.cs and Full.6.0.cs> [resources, not used]     A second run changes nothing."""
import sys
from pathlib import Path
def patch(s,ed):
    def one(a,b,n=1):
        nonlocal s
        assert s.count(a)==n,(ed,s.count(a),a[:160]); s=s.replace(a,b)
    if '// VHO_Hash75' not in s:
        for f in('Sha(byte[] b)','StreamHashMap56(Stream input)'):
            one('	private static string %s\n	{\n		using SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();\n'%f,
                '	private static string %s\n	{\n		using SHA256Cng sHA256CryptoServiceProvider = new SHA256Cng(); // VHO_Hash75\n'%f)
        one('		using FileStream inputStream = File.OpenRead(path);\n		using SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider();\n',
            '		using FileStream inputStream = File.OpenRead(path);\n		using SHA256Cng sHA256CryptoServiceProvider = new SHA256Cng(); // VHO_Hash75\n')
    if '// VHO_Start75' not in s:
        one('	private static Window BuildWindow()\n	{\n','''	private static Window BuildWindow()
	{
		// VHO_Start75: LoadFirst72 checks the installed files off this thread. Until it is done the map scan's answer has to wait, or it checks them all here.
		Loading72 = Root != null && !Headless && !TestMode;
''')
        one('		SetStatus("Checking game and backups");\n		EventHandler shown = null;\n','		SetStatus("Checking game and backups");\n		if (Loading72)\n		{\n			ShowLoading72();\n		}\n		EventHandler shown = null;\n')
    if '// VHO_Save75' not in s:
        one('						File.Replace(text2, text, null);\n','						Put75(text2, text);\n')
        one('	private static void SaveState()\n	{\n','''	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool MoveFileEx(string from, string to, int flags);

	// VHO_Save75: the new record takes the old one's name in one step, as with ReplaceFile and much faster. The last save of a run is also forced
	// to the disk first; the many saves during a run are not (ReplaceFile did not do that either, and it costs up to 14 ms a time).
	private static void Put75(string fresh, string record)
	{
		if (!State.ContainsKey("cfg|writing"))
		{
			using FileStream file = new FileStream(fresh, FileMode.Open, FileAccess.Write, FileShare.None);
			file.Flush(flushToDisk: true);
		}
		if (!MoveFileEx(fresh, record, 1))
		{
			File.Replace(fresh, record, null);
		}
	}

	private static void SaveState()
	{
''')
    if '// VHO_Reads75' not in s:
        one('''	private static string ReadPrint72(string p)
	{
		string value;
''','''	// VHO_Reads75: what this Apply has read, by path. A null entry means the file is being changed: read it every time from then on.
	private static Dictionary<string, Tuple<string, string>> Reads75;

	private static void StartReads75(bool warm)
	{
		Reads75 = new Dictionary<string, Tuple<string, string>>(StringComparer.OrdinalIgnoreCase);
		if (!warm)
		{
			return;
		}
		try
		{
			ReadInstalled72(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase), null);
		}
		catch (AggregateException)
		{
			// the check that needs the file reads it again and reports it
		}
	}

	private static void Changing75(string p)
	{
		Dictionary<string, Tuple<string, string>> reads = Reads75;
		if (reads != null)
		{
			lock (reads)
			{
				reads[p] = null;
			}
		}
	}

	private static string Stamp75(string p)
	{
		FileInfo file = new FileInfo(p);
		string full = null;
		if (Root != null && p.Length > Root.Length)
		{
			State.TryGetValue("cfg|full|" + p.Substring(Root.Length).TrimStart('\\\\').Replace('\\\\', '/'), out full);
		}
		return file.Length + "|" + file.LastWriteTimeUtc.Ticks + "|" + file.CreationTimeUtc.Ticks + "|" + (int)file.Attributes + "|" + full;
	}

	private static string ReadPrint72(string p)
	{
		Dictionary<string, Tuple<string, string>> reads = Reads75;
		if (reads == null)
		{
			return ReadNow75(p);
		}
		Tuple<string, string> known;
		bool any;
		lock (reads)
		{
			any = reads.TryGetValue(p, out known);
		}
		if (any && known == null)
		{
			return ReadNow75(p);
		}
		string stamp = Stamp75(p);
		if (any && known.Item1 == stamp)
		{
			return known.Item2;
		}
		string value = ReadNow75(p);
		if (Stamp75(p) == stamp)
		{
			lock (reads)
			{
				if (!reads.TryGetValue(p, out known) || known != null)
				{
					reads[p] = Tuple.Create(stamp, value);
				}
			}
		}
		return value;
	}

	private static string ReadNow75(string p)
	{
		string value;
''')
        one('		CheckRecord();\n		RecoverAudio58();\n','''		CheckRecord();
		Reads75 = null;
		if (!Lost && !State.ContainsKey("cfg|writing"))
		{
			StartReads75(want.Count > 0);
		}
		RecoverAudio58();
''')
        one('		SettleRecord();\n		ClaimUnrecorded74();\n','''		string settled75 = recordStamp;
		SettleRecord();
		if (Reads75 == null || recordStamp != settled75)
		{
			StartReads75(want.Count > 0);
		}
		ClaimUnrecorded74();
''')
        one('''					throw new IOException("File changed during review. Check " + item10);
				}
				Begin();
''','''					throw new IOException("File changed during review. Check " + item10);
				}
				Changing75(path2);
				if (text8 != null && FpFile(path2) != text8)
				{
					throw new IOException("File changed during review. Check " + item10);
				}
				Begin();
''')
        one('		string text = Target(rel);\n		string text2 = FpFile(text);\n		string text3 = BackupPath(rel);\n		bool flag = State.ContainsKey(rel + "|backup");\n',
            '		string text = Target(rel);\n		Changing75(text);\n		string text2 = FpFile(text);\n		string text3 = BackupPath(rel);\n		bool flag = State.ContainsKey(rel + "|backup");\n')
        one('		private static void RemoveOwned(string path, string expected)\n		{\n','		private static void RemoveOwned(string path, string expected)\n		{\n			Changing75(path);\n')
        one('			if (PlainVehiclePath(path))\n			{\n				throw new IOException("Vehicle file already exists. "','			Changing75(path);\n			if (PlainVehiclePath(path))\n			{\n				throw new IOException("Vehicle file already exists. "')
        one('	private static void Swap(string path, Action<string> fill)\n	{\n','	private static void Swap(string path, Action<string> fill)\n	{\n		Changing75(path);\n')
        one('''		catch (Exception)
		{
			return null;
		}
	}

	private static void UseAhead72(''','''		catch (Exception)
		{
			return null;
		}
		finally
		{
			Reads75 = null;
		}
	}

	private static void UseAhead72(''')
    if '// VHO_Tiles75' not in s:
        one('UnapprovedTextureHash63(text2 = ReviewHash(text), standaloneTile.Value.Item2)','UnapprovedTextureHash63(text2 = Whole75(text), standaloneTile.Value.Item2)')
        one('	private static void CheckStandaloneMap(bool useIntegrated)\n	{\n','''	// a 64 character print is the SHA-256 of the whole file
	private static string Whole75(string path)
	{
		string print = ((Reads75 != null) ? ReadPrint72(path) : null);
		return (print != null && print.Length == 64) ? print : ReviewHash(path);
	}

	// VHO_Tiles75: SHA-256 of the game's own map tiles, "Spring/name" to hash. A season that can't be read is left out, and its tiles take the long way.
	private static Dictionary<string, string> GameTiles75()
	{
		Dictionary<string, string> tiles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Parallel.ForEach(Seasons, delegate(string season)
		{
			try
			{
				using ZipArchive zip = ZipFile.OpenRead(SeasonZip(season));
				foreach (ZipArchiveEntry entry in zip.Entries)
				{
					using Stream input = entry.Open();
					string hash = StreamHashMap56(input);
					lock (tiles)
					{
						tiles[season + "/" + entry.FullName] = hash;
					}
				}
			}
			catch (Exception e) when (Busy(e) || e is InvalidDataException)
			{
			}
		});
		return tiles;
	}

	// true when Landmark(rel) would start from the tile it was made for
	private static bool SameSource75(string rel, Dictionary<string, string> game)
	{
		if (ActiveStyle != "industrial" || !game.TryGetValue(SeasonOf(rel) + "/" + System.IO.Path.GetFileName(rel), out var have))
		{
			return false;
		}
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("landmark:" + SeasonOf(rel) + "-" + System.IO.Path.GetFileNameWithoutExtension(rel));
		if (stream == null || stream.Length <= 64)
		{
			return false;
		}
		byte[] head = new byte[32];
		ReadFull(stream, head, 0, 32);
		return BitConverter.ToString(head).Replace("-", "") == have;
	}

	private static void CheckStandaloneMap(bool useIntegrated)
	{
''')
        one('		Redrawn.Clear();\n		foreach (string key in LandmarkHashes.Keys)\n','		Redrawn.Clear();\n		Dictionary<string, string> game75 = null;\n		foreach (string key in LandmarkHashes.Keys)\n')
        one('			try\n			{\n				Landmark(key);\n			}\n','''			if (text != null && text == LandmarkHashes[key] && !EditedTiles.Contains(key) && SameSource75(key, game75 ?? (game75 = GameTiles75())))
			{
				continue;
			}
			try
			{
				Landmark(key);
			}
''')
        one('			int num3 = Scale565(num);\n			int num4 = Scale565(num2);\n','			int num3 = scaled[num];\n			int num4 = scaled[num2];\n')
        one('		byte[] array = (byte[])raw.Clone();\n		for (int i = H; i < array.Length; i += 8)\n','		byte[] array = (byte[])raw.Clone();\n		ushort[] scaled = Scaled75.Value;\n		for (int i = H; i < array.Length; i += 8)\n')
        one('	private static int Scale565(int c)\n','	private static readonly Lazy<ushort[]> Scaled75 = new Lazy<ushort[]>(() => Enumerable.Range(0, 65536).Select((int c) => (ushort)Scale565(c)).ToArray());\n\n	private static int Scale565(int c)\n')
    if '// VHO_Packs75' not in s:
        one('			return string.Equals(ReviewHash(Archive), Stock, StringComparison.OrdinalIgnoreCase);\n','			return string.Equals(PackHash75(Archive), Stock, StringComparison.OrdinalIgnoreCase);\n')
        one('(PlainVehiclePath(vehicle.Archive) ? ReviewHash(vehicle.Archive) : "")','(PlainVehiclePath(vehicle.Archive) ? (KnownPack75(vehicle) ? vehicle.Stock : PackHash75(vehicle.Archive)) : "")')
        one('		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);\n		Vehicle[] array2 = array;\n','		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);\n		ReadPacks75(array.Where((Vehicle v) => selected61.Contains(v.Id)));\n		Vehicle[] array2 = array;\n')
        one('	private static VehiclePlan PrepareVehicles(','''	// VHO_Packs75: a car pack is up to 100 MB and up to six options look at the same one. VHO never writes to them.
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, Lazy<string>> Packs75 = new System.Collections.Concurrent.ConcurrentDictionary<string, Lazy<string>>(StringComparer.Ordinal);

	private static string PackHash75(string path)
	{
		FileInfo file = new FileInfo(path);
		string key = path.ToLowerInvariant() + "|" + file.Length + "|" + file.LastWriteTimeUtc.Ticks + "|" + file.CreationTimeUtc.Ticks;
		try
		{
			return Packs75.GetOrAdd(key, (string k) => new Lazy<string>(() => ReviewHash(path))).Value;
		}
		catch
		{
			Packs75.TryRemove(key, out _); // a pack that was locked is read again next time
			throw;
		}
	}

	// the window's own list of packs it has read before, by size and dates (cars.txt)
	private static bool KnownPack75(Vehicle v)
	{
		return CarsMatched72 != null && CarsMatched72.Contains(CarKey72(v));
	}

	private static void ReadPacks75(IEnumerable<Vehicle> cars)
	{
		Vehicle[] work = cars.Where((Vehicle v) => File.Exists(v.Archive) && !KnownPack75(v)).GroupBy((Vehicle v) => v.Archive, StringComparer.OrdinalIgnoreCase).Select((IGrouping<string, Vehicle> g) => g.First()).ToArray();
		int done = 0;
		Parallel.ForEach(work, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Math.Min(4, Environment.ProcessorCount)) }, delegate(Vehicle v)
		{
			try
			{
				PackHash75(v.Archive);
			}
			catch (Exception e) when (Busy(e))
			{
				// the check of that car reads it again and reports it
			}
			ReportWork58(12, Interlocked.Increment(ref done), work.Length);
		});
	}

	private static VehiclePlan PrepareVehicles(''')
    if '// VHO_Folders75' not in s:
        one('	private static bool PlainVehiclePath(string path)\n	{\n		bool result = false;\n		path = System.IO.Path.GetFullPath(path);\n','''	// VHO_Folders75: set only while one thread works out the statuses, which changes no file. Folder to "is there"; every folder above it was checked for links.
	[ThreadStatic]
	private static Dictionary<string, bool> Folders75;

	private static bool PlainVehiclePath(string path)
	{
		Dictionary<string, bool> folders = Folders75;
		if (folders == null)
		{
			return PlainPath75(path);
		}
		path = System.IO.Path.GetFullPath(path);
		string folder = System.IO.Path.GetDirectoryName(path);
		if (!folders.TryGetValue(folder, out var there))
		{
			bool found = PlainPath75(path);
			folders[folder] = Directory.Exists(folder);
			return found;
		}
		if (!there)
		{
			return false;
		}
		FileAttributes attributes = new FileInfo(path).Attributes;
		if ((int)attributes == -1)
		{
			return false;
		}
		return (attributes & (FileAttributes.ReparsePoint | FileAttributes.Directory)) == 0 || PlainPath75(path);
	}

	private static bool PlainPath75(string path)
	{
		bool result = false;
		path = System.IO.Path.GetFullPath(path);
''')
        one('			Seen = seen;\n			Mod[] mods = Mods.ToArray();\n','			Seen = seen;\n			Folders75 = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);\n			Mod[] mods = Mods.ToArray();\n')
        one('		finally\n		{\n			Reads75 = null;\n		}\n','		finally\n		{\n			Reads75 = null;\n			Folders75 = null;\n		}\n')
        one('				CheckLabStatus59();\n				stringBuilder2.AppendLine("drive59: "','				CheckLabStatus59();\n				Folders75 = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);\n				stringBuilder2.AppendLine("drive59: "')
    if '// VHO_Ahead75' not in s:
        one('			return GEN5.DecodeTile(File.ReadAllBytes(path + ".mc"), rel, length, expected);\n','			return Unpack75(rel, path + ".mc", length, expected);\n')
        one('	private static byte[] ReadTile67(','''	private static readonly Dictionary<string, Task<byte[]>> Tiles75 = new Dictionary<string, Task<byte[]>>(StringComparer.OrdinalIgnoreCase);

	// VHO_Ahead75: this tile, and a start on the next three that are missing. Each one is checked by DecodeTile and again after it is written.
	private static byte[] Unpack75(string rel, string packed, long length, string expected)
	{
		string folder = MapFolder67;
		foreach (string next in StandaloneTiles.Keys.SkipWhile((string k) => k != rel).Skip(1).Where((string k) => !Tiles75.ContainsKey(k) && !File.Exists(Target(k))).Take(Math.Max(0, Math.Min(4, Environment.ProcessorCount) - 1 - Tiles75.Count)).ToList())
		{
			string file = FolderFile67(folder, next) + ".mc";
			Tuple<long, string> want = SelectedMapTile63(StandaloneTiles[next]);
			if (File.Exists(file))
			{
				Tiles75[next] = Task.Run(() => GEN5.DecodeTile(File.ReadAllBytes(file), next, want.Item1, want.Item2));
			}
		}
		if (Tiles75.TryGetValue(rel, out var early))
		{
			Tiles75.Remove(rel);
			return early.GetAwaiter().GetResult();
		}
		return GEN5.DecodeTile(File.ReadAllBytes(packed), rel, length, expected);
	}

	private static byte[] ReadTile67(''')
        one('		FocusMap63 = 0;\n		MapFolder67 = null;\n','		FocusMap63 = 0;\n		MapFolder67 = null;\n		Tiles75.Clear();\n')
    return s
if __name__=='__main__':
    for ed in('Light','Full'):
        p=Path(sys.argv[1])/(ed+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw else '\n'; s=raw.replace('\r\n','\n'); t=patch(s,ed)
        if t!=s: p.write_bytes(t.replace('\n',nl).encode('utf-8'))
        print(ed,'patched' if t!=s else 'nothing to change')
