"""Build 75, package "records": files VHO did not record. Usage: python item_records.py <folder with Light.6.0.cs and Full.6.0.cs> [<resource folder>, not used]
1 lost record on Light: the map tiles this edition installs are listed and moved aside again
2 an unrecorded file equal to the game's own file is the player's, for every option
3 unrecorded VHO files of a partly present option can be turned off
4 unrecorded VHO files at another opacity or layout are recognised, and are never stored as the player's original
5 one stray car file identical to VHO's no longer blocks that car option
Every text is matched exactly once. Running it again changes nothing."""
import sys
from pathlib import Path
MARK='// VHO_Records75'
def one(s,a,b):
    assert s.count(a)==1,(s.count(a),a[:140]); return s.replace(a,b)
HELPERS=r'''	// VHO_Records75: files the record does not know. The game's own content is the player's; VHO's own output in any opacity or layout is VHO's.
	private static readonly Dictionary<string, HashSet<string>> StockCopies75 = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

	private static readonly Dictionary<string, bool> Variants75 = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

	private static readonly HashSet<string> Aside75 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static string LastFade75 = "100,100";

	private static bool Packed75(string part, string rel)
	{
		return Assembly.GetExecutingAssembly().GetManifestResourceInfo("mod:" + part + ":" + rel) != null;
	}

	// the Vanilla options carry the game's own screens
	private static bool StockCopy75(string rel, string have)
	{
		HashSet<string> own;
		lock (StockCopies75)
		{
			if (!StockCopies75.TryGetValue(rel, out own))
			{
				own = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (string part in new string[3] { "vanilla60", "vanillamenu60", "shade" })
				{
					if (Packed75(part, rel))
					{
						using MemoryStream s = new MemoryStream(StockPart(part, rel));
						own.Add(Fp(s));
					}
				}
				StockCopies75[rel] = own;
			}
		}
		return own.Contains(have);
	}

	// true when VHO makes exactly this screen at some opacity or known layout
	private static bool Variant75(string rel, string have)
	{
		if (have == null || have.Length != 64 || !rel.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase) || !InOverrides(rel))
		{
			return false;
		}
		string key = rel + "|" + have + "|" + SavedLayout + "|" + PendingLayout;
		lock (Variants75)
		{
			if (Variants75.TryGetValue(key, out var known))
			{
				return known;
			}
			bool found = false;
			string fade = RenderFade;
			string layout = RenderLayout;
			bool fx = RenderFx56;
			bool shade = ShadeOn;
			try
			{
				byte[] file = File.ReadAllBytes(Target(rel));
				bool hud = rel.EndsWith("/A_Hud.xaml", StringComparison.OrdinalIgnoreCase);
				bool backdrop = rel.EndsWith("/A_PauseMenu.xaml", StringComparison.OrdinalIgnoreCase) || rel.EndsWith("/A_Splash.xaml", StringComparison.OrdinalIgnoreCase); // these two depend on the dark backdrop being on
				List<string> fades = new List<string> { "100,100", LastFade75, SavedFade ?? "100,100" };
				if (hud)
				{
					Match m = Regex.Match(Encoding.UTF8.GetString(file), "x:Name=\"AdjustableSafeFrame\" Opacity=\"([0-9.]{1,4})\"");
					if (m.Success && double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) && d >= 0.0 && d <= 1.0)
					{
						fades.Insert(0, (int)Math.Round(d * 100.0) + ",100");
					}
				}
				else
				{
					fades.AddRange(Enumerable.Range(0, 15).Select((int i) => "100," + (30 + 5 * i)));
				}
				string[] layouts = !IsLayoutFile(rel) ? new string[1] { layout } : new string[6] { layout, "behind:0,0,100,1,1", "", LiteLayout60(), SavedLayout, PendingLayout }.Concat(State.Where((KeyValuePair<string, string> kv) => kv.Key.StartsWith("cfg|hudPreset1|", StringComparison.Ordinal)).Select((KeyValuePair<string, string> kv) => kv.Value)).Where((string v) => v != null).Distinct().ToArray();
				IEnumerable<string> parts = Mods.Where((Mod n) => !n.RestoreOnly && !n.IsVehicle && n.Files.Contains(rel)).Select((Mod n) => SourcePart(n, rel));
				if (rel == "mediapc/UI/Controls/HUDAnnaControl.xaml")
				{
					parts = parts.Concat(new string[4] { "sharp", "map_clear", "map_mini", "map_none" });
				}
				if (rel.EndsWith("/A_Splash.xaml", StringComparison.OrdinalIgnoreCase))
				{
					parts = parts.Concat(new string[2] { "startlist", "vanillamenu60" });
				}
				foreach (string part in parts.Distinct().Where((string p) => Packed75(p, rel)).ToArray())
				{
					foreach (string l in layouts)
					{
						foreach (bool on in ((hud || backdrop) ? new bool[2] { true, false } : new bool[1] { shade }))
						{
							foreach (string f in fades.Distinct().ToArray())
							{
								try
								{
									RenderFade = f;
									RenderLayout = l;
									RenderFx56 = hud ? on : fx;
									ShadeOn = hud ? shade : on;
									byte[] made = PartBytes(part, rel);
									if (made.Length == file.Length && Sha(made) == have)
									{
										LastFade75 = f;
										found = true;
									}
									else if (!hud && made.Length != file.Length)
									{
										break; // menu opacity never changes the length
									}
								}
								catch (InvalidDataException)
								{
									break;
								}
								if (found)
								{
									break;
								}
							}
							if (found) break;
						}
						if (found) break;
					}
					if (found) break;
				}
			}
			finally
			{
				RenderFade = fade;
				RenderLayout = layout;
				RenderFx56 = fx;
				ShadeOn = shade;
			}
			Variants75[key] = found;
			return found;
		}
	}

	// exactly VHO's own output, and not also the game's
	private static bool Proven75(string rel, string have)
	{
		if (have == null || !InOverrides(rel) || StockCopy75(rel, have) || EditedTiles.Contains(rel) || EditedMapDetail(rel, have))
		{
			return false;
		}
		return Mods.Any((Mod n) => !n.RestoreOnly && !n.IsVehicle && !World56(n.Id) && n.Id != "gen5map60" && n.Files.Contains(rel) && (MatchesPayload(n, rel, have) || n.AlsoOk.Any((string a) => PartMatches(a, rel, have, Target(rel))))) || Variant75(rel, have);
	}

	// a screen that carries VHO's own names: VHO made it, or somebody edited VHO's
	private static bool Marked75(string rel)
	{
		string path = Target(rel);
		if (!InOverrides(rel) || !rel.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase) || !File.Exists(path) || new FileInfo(path).Length > 8388608)
		{
			return false;
		}
		string key = "mark|" + path + "|" + new FileInfo(path).Length + "|" + File.GetLastWriteTimeUtc(path).Ticks;
		lock (Variants75)
		{
			if (!Variants75.TryGetValue(key, out var marked))
			{
				marked = (Variants75[key] = EditedScreen(rel, path) || File.ReadAllText(path).Contains("VHO_"));
			}
			return marked;
		}
	}

	private static bool OwnTile75(string rel)
	{
		if (!StandaloneTiles.ContainsKey(rel))
		{
			return false;
		}
		string sum = ReviewHash(Target(rel));
		if (ApprovedTextureHash63(sum, StandaloneTiles[rel].Item2) || PriorMapTiles.Contains(rel + "|" + sum))
		{
			return true;
		}
		try
		{
			return LandmarkHashes.ContainsKey(rel) ? KnownMapTile(rel, FpFile(Target(rel))) : sum == Sha(GenTile(rel));
		}
		catch (Exception e)
		{
			if (!(e is InvalidDataException) && !(e is IOException))
			{
				throw;
			}
			return false;
		}
	}

	private static void NoteAside75(string rel)
	{
		MoveAside(Target(rel), rel);
		string note = "Files from the missing install moved to: " + AsideDir;
		if (!Notes.Contains(note))
		{
			Notes.Add(note);
		}
	}

	// asked and confirmed before: VHO's own old output is kept in Set aside, never stored as the player's original
	private static bool KeepAside75(string rel, Dictionary<string, string> reviewed)
	{
		if (State.ContainsKey(rel) || !InOverrides(rel) || !reviewed.TryGetValue(rel, out var sum) || (!Marked75(rel) && !OwnTile75(rel)))
		{
			return false;
		}
		if (ReviewHash(Target(rel)) != sum)
		{
			throw new IOException("Unrecognized override. Review " + rel);
		}
		NoteAside75(rel);
		return true;
	}

	// some of a car's files are in the game, all of them VHO's own, and nothing says another mod put them there
	private static bool Stray75(Vehicle v)
	{
		if (v.Owned)
		{
			return false;
		}
		string[] there = v.Files.Keys.Where((string rel) => File.Exists(Target(rel))).ToArray();
		return there.Length > 0 && there.Length < v.Files.Count && !PlainVehiclePath(v.OtherArchive) && !PlainVehiclePath(v.CompanionReceipt) && !VehicleBackupPresent(v) && there.All((string rel) => PlainVehiclePath(Target(rel)) && v.Files[rel].RecognizesOutput(ReviewHash(Target(rel))));
	}

'''
UNREC=r'''	// VHO_Owned74: VHO files the record does not know. Never the game's own content, never one with a saved original.
	private static List<string> Unrecorded74(Mod m, Func<Mod, string> state)
	{
		if (Root == null || m.IsVehicle || m.RestoreOnly || World56(m.Id) || m.Id == "audio58" || m.Id == "carextras" || m.Id == "splash" || m.Id == "shade" || m.Id == "gen5map60")
		{
			return new List<string>();
		}
		string owner = PackageOwner(m.Id);
		Mod o = Mods.FirstOrDefault((Mod n) => n.Id == owner) ?? m;
		bool common = owner == "huda" && m.Id != "huda"; // other mods ship the same small files
		if (common && ((state(o) != "INSTALLED" && !Owns74(o)) || state(m) != "INSTALLED"))
		{
			return new List<string>();
		}
		string now = state(o);
		bool shown = now != "OFF" && now != "GAME NOT FOUND";
		List<string> loose = m.Files.Where((string f) => InOverrides(f) && !State.ContainsKey(f) && !State.ContainsKey(f + "|backup") && File.Exists(Target(f)) && !File.Exists(BackupPath(f))).ToList();
		List<string> own = loose.Where(delegate(string f)
		{
			if (StandaloneTiles.ContainsKey(f) && !shown)
			{
				return false;
			}
			string have = FpFile(Target(f));
			return have != null && !StockCopy75(f, have) && !EditedMapDetail(f, have) && (MatchesPayload(m, f, have) || m.AlsoOk.Any((string a) => PartMatches(a, f, have, Target(f))) || (!common && Variant75(f, have)));
		}).ToList();
		if (!common && (shown || own.Count > 0))
		{
			own.AddRange(loose.Where((string f) => !own.Contains(f) && !SharedLabPath59(f) && Marked75(f)));
		}
		return own;
	}

'''
CLAIM=r'''	private static void ClaimUnrecorded74(List<string> want)
	{
		int lab = RenderLab59;
		SelectLab59(SavedLab59); // compare with the settings that are installed, not the ones about to be applied
		Aside75.Clear();
		HashSet<string> wanted = new HashSet<string>(Mods.Where((Mod n) => !n.RestoreOnly && (want.Contains(n.Id) || (n.Id == "dark60" && want.Contains("left4")) || (n.Id == "shade" && UsesPausePage(want)))).SelectMany((Mod n) => n.Files));
		try
		{
			foreach (Mod m in Mods)
			{
				foreach (string f in Unrecorded74(m, Status))
				{
					string have = FpFile(Target(f));
					if (!Proven75(f, have))
					{
						if (!wanted.Contains(f)) // one that gets replaced is asked about first, see KeepAside75
						{
							State[f] = FpMine(m, f) ?? "";
							Aside75.Add(f);
						}
						continue;
					}
					State[f] = have;
					if (LargeMedia(f, have)) State["cfg|full|" + f] = have + "|" + ReviewHash(Target(f));
					if (!StandaloneTiles.ContainsKey(f)) Aside75.Add(f);
				}
			}
			// an install without a record: its tire and wheel files belong to it, a copy is kept in Set aside when they are taken out
			foreach (string f in CarExtras.Where((string x) => Aside75.Count > 0 && !State.ContainsKey(x) && !File.Exists(BackupPath(x)) && PlainVehiclePath(Target(x))))
			{
				string have = FpFile(Target(f));
				if (MadeByVho(f, have)) State[f] = have;
			}
		}
		finally
		{
			SelectLab59(lab);
		}
	}

'''
def patch(s):
    # 2 3 4: which files count, and what happens to them
    i=s.index('	// VHO_Owned74: exact VHO copies the record does not know.'); j=s.index("	// an option waiting for an update is still VHO's when the record has a file only it uses\n",i)
    s=s[:i]+HELPERS+UNREC+s[j:]
    i=s.index('	private static void ClaimUnrecorded74()\n'); j=s.index('	private static string ApplyValidated(List<string> want)\n',i); s=s[:i]+CLAIM+s[j:]
    s=one(s,'		ClaimUnrecorded74();\n','		ClaimUnrecorded74(want2);\n')
    s=one(s,'				if (text8 != null && (!State.ContainsKey(item10) || text8 != State[item10]) && !KnownCarMenuUpdate(item10, text8))\n				{\n					string text10 =','				if (text8 != null && (!State.ContainsKey(item10) || text8 != State[item10]) && !KnownCarMenuUpdate(item10, text8) && !KeepAside75(item10, dictionary2)) // VHO_Records75\n				{\n					string text10 =')
    s=one(s,'			if (!EditedScreen(rel, text))\n			{\n				if (File.Exists(text3))\n','			if (!EditedScreen(rel, text) && !Aside75.Contains(rel) && !Proven75(rel, text2)) // VHO_Records75\n			{\n				if (File.Exists(text3))\n')
    s=one(s,'			RestoreOriginal(text3, text);\n		}\n		else if (File.Exists(text))\n		{\n			Unlock(text);\n			File.Delete(text);\n		}\n		Forget(rel);\n		NotifyActivity("Undo  "','			RestoreOriginal(text3, text);\n		}\n		else if (File.Exists(text) && Aside75.Contains(rel)) // VHO_Records75\n		{\n			NoteAside75(rel);\n		}\n		else if (File.Exists(text))\n		{\n			Unlock(text);\n			File.Delete(text);\n		}\n		Forget(rel);\n		NotifyActivity("Undo  "')
    s=one(s,'		if (m.IsVehicle || m.Id == "splash" || m.Excl == "pause" || m.Id == "afterhours")\n		{\n			return T("Partly installed");\n','		if (m.IsVehicle || m.Id == "splash" || m.Excl == "pause" || m.Id == "afterhours" || m.Id == "drivatars" || m.Id == "weather") // VHO_Records75: these parts have no names to show\n		{\n			return T("Partly installed");\n')
    # 1
    s=one(s,' && (!StandaloneTiles.ContainsKey(rel) || (File.Exists(Target(rel)) && ApprovedTextureHash63(ReviewHash(Target(rel)), StandaloneTiles[rel].Item2))) && !other.Contains(rel)',' && !other.Contains(rel)')
    s=one(s,'	private static string[] LostFiles()\n','	// VHO_Records75: every map tile path is one an option of this edition installs, so all of them are listed, asked about and moved aside\n	private static string[] LostFiles()\n')
    # 5
    s=one(s,'					if (!flag2)\n					{\n						return v.Owned ? "CHECK CAR FILES" : "OTHER CAR MOD";\n','					if (!flag2)\n					{\n						if (Stray75(v)) return "PARTLY INSTALLED"; // VHO_Records75\n						return v.Owned ? "CHECK CAR FILES" : "OTHER CAR MOD";\n')
    s=one(s,'				if (!flag)\n				{\n					return T("Restore the other car mod first.") + " " + v.Car;\n','				if (!flag)\n				{\n					if (Stray75(v)) return null; // VHO_Records75: taken over below\n					return T("Restore the other car mod first.") + " " + v.Car;\n')
    s=one(s,'Where((Vehicle v) => selected61.Contains(v.Id) || v.Owned).ToArray();\n		int num = 0;\n','Where((Vehicle v) => selected61.Contains(v.Id) || v.Owned || (want.Count == 0 && Stray75(v))).ToArray();\n		int num = 0;\n')
    s=one(s,'			if (!selected61.Contains(vehicle.Id))\n			{\n				ReleaseVehicle(vehicle, vehiclePlan, ref left);\n','			if (!selected61.Contains(vehicle.Id))\n			{\n				if (Stray75(vehicle)) // VHO_Records75\n				{\n					foreach (string rel in vehicle.Files.Keys.Where((string r) => File.Exists(Target(r))).ToArray())\n					{\n						NoteAside75(rel);\n						PruneEmpty(System.IO.Path.GetDirectoryName(Target(rel)));\n					}\n					continue;\n				}\n				ReleaseVehicle(vehicle, vehiclePlan, ref left);\n')
    s=one(s,'				Notes.Add(text2);\n				continue;\n			}\n			HashSet<string> hashSet = new HashSet<string>();\n','				Notes.Add(text2);\n				continue;\n			}\n			if (Stray75(vehicle)) // VHO_Records75\n			{\n				foreach (string rel in vehicle.Files.Keys.Where((string r) => File.Exists(Target(r))).ToArray())\n				{\n					State[rel] = ReviewHash(Target(rel));\n				}\n			}\n			HashSet<string> hashSet = new HashSet<string>();\n')
    s=one(s,'Vehicles.Values.Any((Vehicle v) => v.Owned) || Mods.Any((Mod m) => Unrecorded74(m,','Vehicles.Values.Any((Vehicle v) => v.Owned || (StateKeys.TryGetValue(v.Id, out var part) && part == "PARTLY INSTALLED")) || Mods.Any((Mod m) => Unrecorded74(m,')
    return s
d=Path(sys.argv[1])
out={}
for ed in('Light','Full'):
    p=d/(ed+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); s=raw.replace('\r\n','\n')
    if MARK in s: print('already patched:',ed); continue
    t=patch(s); out[p]=(t.replace('\n','\r\n') if '\r\n' in raw else t).encode('utf-8')
for p,b in out.items(): p.write_bytes(b); print('patched:',p.name)
