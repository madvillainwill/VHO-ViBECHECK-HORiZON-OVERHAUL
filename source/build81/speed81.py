"""Writes car files faster, names the car being worked on, keeps the last messages, fades the launcher music in.   item_speed81.py <src> <res>"""
import sys
from pathlib import Path
JOURNAL='''	// VHO_Speed81: one line per car file while they go in. The record itself is written once, at the end.
	private static StreamWriter Journal81;
	private static bool JournalRead81;
	private static string JournalFile81 => StateFile + ".cars";
	private static volatile string WorkCar81;

	private static void OpenJournal81()
	{
		if (File.Exists(JournalFile81)) File.Delete(JournalFile81);
		Journal81 = new StreamWriter(new FileStream(JournalFile81, FileMode.CreateNew, FileAccess.Write, FileShare.Read));
		Journal81.AutoFlush = true;
	}

	private static void CloseJournal81()
	{
		if (Journal81 == null) return;
		Journal81.Dispose();
		Journal81 = null;
		if (File.Exists(JournalFile81)) File.Delete(JournalFile81);
	}

	// VHO closed or the PC stopped while car files went in: the files that made it are VHO's, the rest never arrived
	private static void ReadJournal81()
	{
		JournalRead81 = false;
		if (Root == null || Journal81 != null || !File.Exists(JournalFile81)) return;
		foreach (string line in File.ReadAllLines(JournalFile81))
		{
			string[] part = line.Split('\\t');
			if (part.Length != 3 || part[2] != "." || !IsHash(part[1]) || !part[0].StartsWith("mediapc/cars/", StringComparison.OrdinalIgnoreCase) || part[0].Contains("..")) continue;
			string path = Target(part[0]);
			if (File.Exists(path) && string.Equals(ShaFile(path), part[1], StringComparison.OrdinalIgnoreCase)) State[part[0]] = part[1];
		}
		JournalRead81 = true;
	}

	private static void StageCars81(List<KeyValuePair<Vehicle, HashSet<string>>> work, VehiclePlan plan)
	{
		int done = 0;
		object gate = new object();
		try
		{
			Parallel.ForEach(work, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Math.Min(4, Environment.ProcessorCount - 1)) }, delegate(KeyValuePair<Vehicle, HashSet<string>> item)
			{
				List<KeyValuePair<string, byte[]>> made = item.Key.Make81(item.Value);
				lock (gate)
				{
					foreach (KeyValuePair<string, byte[]> file in made) plan.Add.Add(file.Key, file.Value);
					WorkCar81 = CarName81(item.Key.Car);
					ReportWork58(12, ++done, work.Count);
				}
			});
		}
		catch (AggregateException ex)
		{
			System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex.Flatten().InnerExceptions[0]).Throw();
		}
	}

	// the messages of the last Apply, beside VHO.exe, for when the window was closed too soon
	private static void KeepMessages81(string text, bool failed)
	{
		try
		{
			File.WriteAllText(System.IO.Path.Combine(HomeDir, "VHO-last-apply.txt"), "VHO " + BuildNumber + "  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + "\\r\\n" + (failed ? "NOT FINISHED: " : "") + (text ?? "").Replace("\\r\\n", "\\n").Replace("\\n", "\\r\\n") + "\\r\\n", new UTF8Encoding(true));
		}
		catch (Exception ex) when (Busy(ex))
		{
		}
	}

	private static string MusicVolumeFile81 => System.IO.Path.Combine(System.IO.Path.GetDirectoryName(MusicOffFile), "music-volume.txt");
	private static double MusicVolume81 = 0.11;
	private static DispatcherTimer MusicFade81;

	private static void FadeMusic81()
	{
		if (Music == null) return;
		if (MusicFade81 == null)
		{
			MusicFade81 = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50.0) };
			MusicFade81.Tick += delegate
			{
				if (Music == null || Gone) { MusicFade81.Stop(); return; }
				double next = Music.Volume + MusicVolume81 / 200.0; // ten seconds from silence
				Music.Volume = Math.Min(MusicVolume81, next);
				if (next >= MusicVolume81) MusicFade81.Stop();
			};
		}
		Music.Volume = 0.0;
		MusicFade81.Start();
	}

	private static void MusicSlider81(Button button)
	{
		try
		{
			if (File.Exists(MusicVolumeFile81) && double.TryParse(File.ReadAllText(MusicVolumeFile81), NumberStyles.Float, CultureInfo.InvariantCulture, out var had) && had >= 0.0 && had <= 0.5) MusicVolume81 = had;
		}
		catch (Exception ex) when (Busy(ex))
		{
		}
		if (!(button.Parent is Panel panel)) return;
		Slider slider = new Slider { Minimum = 0.0, Maximum = 100.0, Value = MusicVolume81 * 200.0, Width = 84.0, SmallChange = 5.0, LargeChange = 10.0, IsMoveToPointEnabled = true, VerticalAlignment = VerticalAlignment.Center };
		Border box = new Border { Background = Brush("#D4070410"), BorderBrush = Brush("#4B3A6B"), BorderThickness = new Thickness(1.0), CornerRadius = new CornerRadius(5.0), Padding = new Thickness(8.0, 3.0, 8.0, 3.0), Margin = new Thickness(6.0, 0.0, 0.0, 0.0), Child = slider };
		UiText(delegate { AutomationProperties.SetName(slider, T("Music volume")); slider.ToolTip = T("Music volume"); });
		panel.Children.Insert(panel.Children.IndexOf(button) + 1, box);
		slider.ValueChanged += delegate
		{
			MusicVolume81 = slider.Value / 200.0;
			if (MusicFade81 != null) MusicFade81.Stop();
			if (Music != null) Music.Volume = MusicVolume81;
		};
		W.Closed += delegate
		{
			try
			{
				Directory.CreateDirectory(System.IO.Path.GetDirectoryName(MusicVolumeFile81));
				File.WriteAllText(MusicVolumeFile81, MusicVolume81.ToString("0.###", CultureInfo.InvariantCulture));
			}
			catch (Exception ex) when (Busy(ex))
			{
			}
		};
	}

'''
MAKE='''		internal List<KeyValuePair<string, byte[]>> Make81(HashSet<string> missing)
		{
			List<KeyValuePair<string, byte[]>> made = new List<KeyValuePair<string, byte[]>>();
			using ZipArchive stock = ZipFile.OpenRead(Archive);
			foreach (string item in missing)
			{
				made.Add(new KeyValuePair<string, byte[]>(item, Files[item].Generate(stock)));
			}
			return made;
		}

'''
W=[("Music volume",["Volumen de la música","Volume da música","Volume de la musique","Musiklautstärke","音楽の音量","音乐音量"])]
for e in('Light','Full'):
    p=Path(sys.argv[1])/(e+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw[:4000] else '\n'; s=raw.replace('\r\n','\n'); assert 'VHO_Speed81' not in s
    def rep(a,b,k=1):
        global s; assert s.count(a)==k,(e,s.count(a),a[:120]); s=s.replace(a,b)
    i=s.index('	private static void BeginCurrentWrite(string rel, string fingerprint)\n'); s=s[:i]+JOURNAL+s[i:]
    rep('		internal void Stage(HashSet<string> missing, VehiclePlan plan)\n',MAKE+'		internal void Stage(HashSet<string> missing, VehiclePlan plan)\n')
    # staging: four cars at a time, after all checks
    rep('			vehicle.Stage(hashSet, vehiclePlan);\n		}\n','			if (hashSet.Count > 0) stage81.Add(new KeyValuePair<Vehicle, HashSet<string>>(vehicle, hashSet));\n		}\n		StageCars81(stage81, vehiclePlan);\n')
    rep('		VehiclePlan vehiclePlan = new VehiclePlan(tempCars61);\n','		VehiclePlan vehiclePlan = new VehiclePlan(tempCars61);\n		List<KeyValuePair<Vehicle, HashSet<string>>> stage81 = new List<KeyValuePair<Vehicle, HashSet<string>>>();\n')
    # one journal line per file in place of the whole record
    rep('''				foreach (KeyValuePair<string, byte[]> item in Add.ReadAll())
				{
					ReportWork58(20, ++num, count);
					BeginCurrentWrite(item.Key, Sha(item.Value));
''','''				if (Add.Count > 0)
				{
					SaveState();
					OpenJournal81();
				}
				foreach (KeyValuePair<string, byte[]> item in Add.ReadAll())
				{
					string[] part81 = item.Key.Split('/');
					WorkCar81 = (part81.Length > 3 && part81[1] == "cars" && part81[2] != "_library") ? CarName81(part81[2]) : null;
					ReportWork58(20, ++num, count);
					Journal81.WriteLine(item.Key + "\\t" + Sha(item.Value) + "\\t.");
''')
    a=s.index('				if (Add.Count > 0)\n				{\n					SaveState();\n					OpenJournal81();'); b=s.index('			put += list.Count;\n			took += list2.Count;\n',a); q=s[a:b]
    old='				SaveState();\n				throw;\n			}\n'; assert q.count(old)==1; q=q.replace(old,old+'			finally\n			{\n				WorkCar81 = null;\n				CloseJournal81();\n			}\n'); s=s[:a]+q+s[b:]
    # after a crash: read it back, and it goes once the record holds it
    a=s.index('				State[text2.Substring(0, num)] = text2.Substring(num + 1);\n			}\n		}\n'); k='				State[text2.Substring(0, num)] = text2.Substring(num + 1);\n			}\n		}\n'; s=s[:a]+k+'		ReadJournal81();\n'+s[a+len(k):]
    a=s.index('	private static void SaveState()\n'); b=s.index('\n	}\n',a); q=s[a:b]; s=s[:a]+q.replace('	private static void SaveState()\n','	private static void SaveState()\n	{\n		SaveRecord81();\n		if (JournalRead81 && Journal81 == null)\n		{\n			JournalRead81 = false;\n			if (File.Exists(JournalFile81)) File.Delete(JournalFile81);\n		}\n	}\n\n	private static void SaveRecord81()\n')+s[b:]
    # the car on screen
    rep('			string text = ((num3 > 0) ? (num2.ToString(CultureInfo.InvariantCulture) + " / " + num3.ToString(CultureInfo.InvariantCulture)) : "");\n','			string text = ((num3 > 0) ? (num2.ToString(CultureInfo.InvariantCulture) + " / " + num3.ToString(CultureInfo.InvariantCulture)) : "");\n			if (num == 12 || num == 20)\n			{\n				string car81 = WorkCar81;\n				if (car81 != null) text = car81 + "   " + text;\n			}\n')
    # messages
    rep('				msg = Apply(want);\n			}\n			catch (Exception ex)\n			{\n				err = ex.Message;\n			}\n','				msg = Apply(want);\n			}\n			catch (Exception ex)\n			{\n				err = ex.Message;\n			}\n			KeepMessages81(err ?? msg, err != null);\n')
    # music
    rep('		mediaPlayer.Volume = 0.11;\n','		mediaPlayer.Volume = 0.0;\n'); rep('		if (MusicOn)\n		{\n			Music.Play();\n		}\n	}\n','		if (MusicOn)\n		{\n			Music.Play();\n			FadeMusic81();\n		}\n	}\n'); rep('					Music.Play();\n				}\n				else\n','					Music.Play();\n					FadeMusic81();\n				}\n				else\n')
    rep('		Button btn = Find<Button>("MusicBtn");\n','		Button btn = Find<Button>("MusicBtn");\n		MusicSlider81(btn);\n')
    k=s.index('			{ "Tint strength", new string[6]')
    for a_,v in W: s=s[:k]+'			{ "%s", new string[6] { %s } }, // VHO_SpeedWords81\n'%(a_,', '.join('"%s"'%x for x in v))+s[k:]
    p.write_bytes(s.replace('\n',nl).encode('utf-8'))
print('speed81: ok')
