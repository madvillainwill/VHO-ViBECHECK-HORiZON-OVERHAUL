"""Build 72: the window no longer freezes while VHO starts. The first check, and the one after Apply, run in the background behind the progress card, which now has a moving ring. Files are read several at a time, and car archives that already matched are not read again until they change. "APPLY 3 CHANGES" no longer stays after everything is installed. Starts from build 71."""
from pathlib import Path
here=Path(__file__).resolve().parent; src=here.parent/'menu71'
def one(s,a,b,n=1):
    assert s.count(a)==n,(s.count(a),a[:120]); return s.replace(a,b)
NEW='''	private static volatile bool Loading72;

	private static Dictionary<string, string> Ahead72;

	private static Dictionary<string, string> SeenAhead72;

	private static Action Later72;

	private static string ReadPrint72(string p)
	{
		string value;
		if (BadgeModel61(p))
		{
			value = ReviewHash(p);
		}
		else if (HelpTexture(p) || p.EndsWith(".pb", StringComparison.OrdinalIgnoreCase) || RegisteredParticle58(p) || AtlasFile59(p))
		{
			value = ShaFile(p);
		}
		else
		{
			using FileStream input = File.OpenRead(p);
			value = FingerprintMap56(p, input);
		}
		return VerifyLargeFile(p, value);
	}

	private static HashSet<string> CarsMatched72;

	private static string CarsFile72 => System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "cars.txt");

	// A car archive is read again when its size or dates change, or when this build expects a different one.
	private static string CarKey72(Vehicle car)
	{
		FileInfo file = new FileInfo(car.Archive);
		return car.Archive.ToLowerInvariant() + "|" + file.Length + "|" + file.LastWriteTimeUtc.Ticks + "|" + file.CreationTimeUtc.Ticks + "|" + car.Stock;
	}

	private static void LoadCars72()
	{
		if (CarsMatched72 != null)
		{
			return;
		}
		CarsMatched72 = new HashSet<string>(StringComparer.Ordinal);
		if (TestMode || Headless)
		{
			return;
		}
		try
		{
			if (File.Exists(CarsFile72))
			{
				CarsMatched72.UnionWith(File.ReadAllLines(CarsFile72));
			}
		}
		catch (Exception e)
		{
			if (!Busy(e))
			{
				throw;
			}
		}
	}

	private static void SaveCars72(string[] matched)
	{
		if (TestMode || Headless)
		{
			return;
		}
		try
		{
			Directory.CreateDirectory(System.IO.Path.GetDirectoryName(CarsFile72));
			string temp = CarsFile72 + ".tmp";
			File.WriteAllLines(temp, matched);
			File.Delete(CarsFile72);
			File.Move(temp, CarsFile72);
		}
		catch (Exception e)
		{
			if (!Busy(e))
			{
				throw;
			}
		}
	}

	// Reads the files VHO installed, and the archives of the cars it changed, several at a time. Anything it can't read is left for the normal check to report.
	private static void ReadInstalled72(Dictionary<string, string> seen, Action<int> percent)
	{
		if (Root == null)
		{
			return;
		}
		List<Tuple<string, string, long, Vehicle>> work = new List<Tuple<string, string, long, Vehicle>>();
		foreach (string key in State.Keys)
		{
			if (key.IndexOfAny(new char[2] { '|', '\\t' }) >= 0 || !InPlace(key))
			{
				continue;
			}
			string path = Target(key);
			FileInfo file = new FileInfo(path);
			if (path.StartsWith(Root, StringComparison.OrdinalIgnoreCase) && file.Exists)
			{
				work.Add(Tuple.Create(path, path, file.Length, (Vehicle)null));
			}
		}
		foreach (Vehicle car in Vehicles.Values.Where((Vehicle v) => v.Owned))
		{
			FileInfo file2 = new FileInfo(car.Archive);
			if (file2.Exists)
			{
				work.Add(Tuple.Create("vehicle-stock|" + car.Archive + "|" + ZipStamp(car.Archive), car.Archive, file2.Length, car));
			}
		}
		LoadCars72();
		HashSet<string> known = CarsMatched72;
		HashSet<string> matched = new HashSet<string>(StringComparer.Ordinal);
		long total = work.Sum((Tuple<string, string, long, Vehicle> w) => w.Item3 + 65536);
		long done = 0L;
		Parallel.ForEach(work, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Math.Min(4, Environment.ProcessorCount)) }, delegate(Tuple<string, string, long, Vehicle> w)
		{
			try
			{
				string value;
				string stamp = null;
				if (w.Item4 != null)
				{
					stamp = CarKey72(w.Item4);
					value = (((known.Contains(stamp) && PlainVehiclePath(w.Item2)) || w.Item4.Supported()) ? "1" : "0");
				}
				else
				{
					value = ReadPrint72(w.Item2);
				}
				lock (seen)
				{
					seen[w.Item1] = value;
					if (stamp != null && value == "1")
					{
						matched.Add(stamp);
					}
				}
			}
			catch (Exception e)
			{
				if (!Busy(e))
				{
					throw;
				}
			}
			long now = Interlocked.Add(ref done, w.Item3 + 65536);
			if (percent != null)
			{
				percent((int)(now * 100 / total));
			}
		});
		if (matched.Any((string k) => !known.Contains(k)))
		{
			CarsMatched72 = matched;
			SaveCars72(matched.ToArray());
		}
	}

	// Works out every status away from the window's thread. Null means the normal check has to do it, and report the problem.
	private static Tuple<Dictionary<string, string>, Dictionary<string, string>> LookAhead72(Action<int> percent)
	{
		if (Root == null)
		{
			return null;
		}
		try
		{
			Dictionary<string, string> states = new Dictionary<string, string>();
			Dictionary<string, string> seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			object gate = new object();
			int shown = 0;
			ReadInstalled72(seen, delegate(int p)
			{
				lock (gate)
				{
					shown = Math.Max(shown, p * 80 / 100);
					percent(shown);
				}
			});
			Seen = seen;
			Mod[] mods = Mods.ToArray();
			for (int i = 0; i < mods.Length; i++)
			{
				states[mods[i].Id] = Status(mods[i]);
				percent(80 + 19 * (i + 1) / mods.Length);
			}
			return Tuple.Create(states, seen);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private static void UseAhead72(Tuple<Dictionary<string, string>, Dictionary<string, string>> ahead, Action finish)
	{
		Loading72 = false;
		Ahead72 = ahead?.Item1;
		SeenAhead72 = ahead?.Item2;
		try
		{
			finish();
		}
		finally
		{
			Ahead72 = null;
			SeenAhead72 = null;
		}
		Action later = Later72;
		Later72 = null;
		if (later != null)
		{
			later();
		}
	}

	private static void ShowLoading72()
	{
		StartWork58(restore: false);
		Find<TextBlock>("WorkTitle58").Text = M58("Getting VHO ready", "Preparando VHO", "Preparando o VHO", "Préparation de VHO", "VHO wird vorbereitet", "VHO を準備中", "正在准备 VHO");
		Find<TextBlock>("WorkIntro58").Text = M58("VHO is checking your game and installed mods. The first start takes the longest.", "VHO está comprobando el juego y los mods instalados. El primer inicio es el más lento.", "O VHO está verificando o jogo e os mods instalados. A primeira abertura é a mais demorada.", "VHO vérifie le jeu et les mods installés. Le premier démarrage est le plus long.", "VHO prüft das Spiel und die installierten Mods. Der erste Start dauert am längsten.", "ゲームとインストール済みの MOD を確認しています。初回の起動には最も時間がかかります。", "VHO 正在检查游戏和已安装的模组。首次启动耗时最长。");
		Find<TextBlock>("WorkUndo58").Text = M58("This check doesn't change your game files.", "Esta comprobación no modifica los archivos del juego.", "Esta verificação não altera os arquivos do jogo.", "Cette vérification ne modifie pas les fichiers du jeu.", "Diese Prüfung ändert keine Spieldateien.", "この確認でゲームファイルが変更されることはありません。", "此检查不会更改游戏文件。");
		Find<TextBlock>("WorkRestore58").Visibility = Visibility.Collapsed;
	}

	private static void LoadFirst72(Action finish)
	{
		if (Root == null)
		{
			finish();
			return;
		}
		Loading72 = true;
		ShowLoading72();
		Task.Run(delegate
		{
			Tuple<Dictionary<string, string>, Dictionary<string, string>> ahead = LookAhead72(delegate(int p)
			{
				WorkValue58 = new int[4] { 6, 0, 0, p };
			});
			W.Dispatcher.BeginInvoke((Action)delegate
			{
				UseAhead72(ahead, delegate
				{
					try
					{
						finish();
					}
					finally
					{
						StopWork58();
					}
				});
			}, DispatcherPriority.Background);
		});
	}

'''
for ed in('Light','Full'):
    s=(src/f'{ed}.6.0.cs').read_bytes().decode('utf-8-sig'); nl='\r\n' if '\r\n' in s else '\n'; s=s.replace('\r\n','\n')
    s=one(s,'	private static void FirstLook()\n',NEW+'	private static void FirstLook()\n')
    # the start: same steps, after the background check
    a='''			W.Dispatcher.BeginInvoke((Action)delegate
			{
				FirstLook();
				Find<Grid>("Stage").IsEnabled = true;
				if (HeadMedia != null)
				{
					HeadMedia();
				}
			}, DispatcherPriority.Background);
'''
    b='''			W.Dispatcher.BeginInvoke((Action)delegate
			{
				LoadFirst72(delegate
				{
					FirstLook();
					Find<Grid>("Stage").IsEnabled = true;
					if (HeadMedia != null)
					{
						HeadMedia();
					}
				});
			}, DispatcherPriority.Background);
'''
    s=one(s,a,b)
    # use what the background check found
    s=one(s,'''	private static string Status(Mod m)
	{
		try
''','''	private static string Status(Mod m)
	{
		if (Ahead72 != null && Ahead72.TryGetValue(m.Id, out var ready))
		{
			return ready;
		}
		try
''')
    s=one(s,'''	private static void Refresh(bool resetChecks)
	{
		Seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		try
		{
''','''	private static void Refresh(bool resetChecks)
	{
		Seen = SeenAhead72 ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (SeenAhead72 == null)
			{
				ReadInstalled72(Seen, null);
			}
''')
    # after Apply: the card stays up, with its ring moving, until the results are in
    s=one(s,'''			catch (Exception ex)
			{
				err = ex.Message;
			}
			W.Dispatcher.BeginInvoke((Action)delegate
			{
				EndWork59(err == null, delegate
				{
					StopWork58();
					Progress = null;
''','''			catch (Exception ex)
			{
				err = ex.Message;
			}
			Loading72 = true;
			WorkValue58 = new int[4] { 6, 0, 0, 99 };
			Tuple<Dictionary<string, string>, Dictionary<string, string>> ahead = LookAhead72(delegate
			{
			});
			W.Dispatcher.BeginInvoke((Action)delegate
			{
				EndWork59(err == null, () => UseAhead72((err != null && ahead != null) ? Tuple.Create((Dictionary<string, string>)null, ahead.Item2) : ahead, delegate
				{
					StopWork58();
					Progress = null;
''')
    a='''						if (ChangedFiles)
						{
							OfferTest(msg);
						}
					}
				});
			});
		});
'''
    s=one(s,a,a.replace('''					}
				});
			});
''','''					}
				}));
			});
'''))
    # the moving ring and the light that runs along the bar
    s=one(s,"<StackPanel><DockPanel LastChildFill='True'><Border DockPanel.Dock='Right' Background='#251126' CornerRadius='5' Padding='10,3' VerticalAlignment='Center' Margin='12,0,0,0'><TextBlock x:Name='WorkTime58'","<StackPanel><DockPanel LastChildFill='True'><Grid x:Name='WorkRing72' DockPanel.Dock='Left' Width='28' Height='28' Margin='0,0,13,0' VerticalAlignment='Center' RenderTransformOrigin='0.5,0.5'><Ellipse Stroke='#3C334E' StrokeThickness='3.5'/><Path Stroke='#68E7D9' StrokeThickness='3.5' StrokeStartLineCap='Round' StrokeEndLineCap='Round' Data='M14,1.75 A12.25,12.25 0 0 1 24.6,20.1'/></Grid><Border DockPanel.Dock='Right' Background='#251126' CornerRadius='5' Padding='10,3' VerticalAlignment='Center' Margin='12,0,0,0'><TextBlock x:Name='WorkTime58'")
    s=one(s,"<Border.RenderTransform><MatrixTransform/></Border.RenderTransform></Border></Grid>","<Border.RenderTransform><MatrixTransform/></Border.RenderTransform></Border><Border x:Name='WorkGlint72' Width='120' HorizontalAlignment='Left' Opacity='0.75'><Border.Background><LinearGradientBrush StartPoint='0,0' EndPoint='1,0'><GradientStop Color='#00FFFFFF' Offset='0'/><GradientStop Color='#FFFFFFFF' Offset='0.5'/><GradientStop Color='#00FFFFFF' Offset='1'/></LinearGradientBrush></Border.Background></Border></Grid>")
    s=one(s,'''		DrawWork58();
		WorkClock58.Start();
''','''		DrawWork58();
		WorkClock58.Start();
		RotateTransform ring = new RotateTransform();
		Find<Grid>("WorkRing72").RenderTransform = ring;
		ring.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(0.0, 360.0, TimeSpan.FromSeconds(1.0)) { RepeatBehavior = RepeatBehavior.Forever });
		TranslateTransform glint = new TranslateTransform();
		Find<Border>("WorkGlint72").RenderTransform = glint;
		glint.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(-120.0, 442.0, TimeSpan.FromSeconds(1.5)) { RepeatBehavior = RepeatBehavior.Forever });
''')
    s=one(s,'''			WorkClock58.Stop();
		}
		Find<Grid>("Working58").Visibility = Visibility.Collapsed;
''','''			WorkClock58.Stop();
		}
		Find<Grid>("WorkRing72").RenderTransform = Transform.Identity;
		Find<Border>("WorkGlint72").RenderTransform = Transform.Identity;
		Find<Grid>("Working58").Visibility = Visibility.Collapsed;
''')
    # "APPLY 3 CHANGES" after everything is in: VHO menus own the pause and tuning pages, not dark menus
    s=one(s,'''(m.Id == "huda" && text2 != ""))''','''(m.Id == "huda" && text2 != "") || (m.Id == "dark60" && PackageOwner(text2) == "left4" && PackageOwner(ActivePause()) == "left4") || (m.Id == "loadingpics60" && text2 == "loadvideo"))''')
    # loading pictures share their files with the VHO HUD: they are not a HUD waiting to be removed
    a='&& State.ContainsKey(f) && !f.StartsWith("mediapc/UI/Textures/Data_Bound/Map_Brio_") && FpFile(Target(f)) == State[f]);'
    s=one(s,a,'&& !(selected.Contains("loadingpics60") && Mods.First((Mod n) => n.Id == "loadingpics60").Files.Contains(f)) '+a)
    # saved picks can change what counts as installed, so the early statuses end here
    s=one(s,"""	private static void LoadConfig(string text)
	{
""","""	private static void LoadConfig(string text)
	{
		Ahead72 = null;
""")
    # and the two helper options only count when nothing else accounts for their files
    s=one(s,'''			if (selected.Contains(m.Id))
			{
				return text != "INSTALLED";
			}
			return (!(m.Excl == "pause"))''','''			if (selected.Contains(m.Id))
			{
				return text != "INSTALLED";
			}
			if (m.Id == "vanillamenu60" || m.Id == "loadingpics60")
			{
				return m.Files.Any((string f) => State.ContainsKey(f) && !Mods.Any((Mod n) => n != m && n.Files.Contains(f) && (selected.Contains(n.Id) || (StateKeys.TryGetValue(n.Id, out var other) && other != "OFF"))));
			}
			return (!(m.Excl == "pause"))''')
    # one copy of the file reading rules
    i=s.index('	private static string FpFile(string p)\n'); j=s.index('\n	}\n',i); f=s[i:j]
    k=f.index('		else if (BadgeModel61(p))'); m=f.index('		if (dictionary != null)\n',k)
    f=f[:k]+'		else\n		{\n			value = ReadPrint72(p);\n		}\n'+f[m:]; s=s[:i]+f+s[j:]
    # the map check finishes on its own; its result waits for the first check
    a='''				dispatcher.BeginInvoke((Action)delegate
				{
					if (generation == ScanGeneration58)
					{
						AcceptMap58(found, chosen);
						UpdateButton();
						if (chosen != null && !string.Equals(Detected58, chosen, StringComparison.OrdinalIgnoreCase))
						{
							SetStatus(MapPackError56());
						}
					}
				});
'''
    b='''				dispatcher.BeginInvoke((Action)delegate
				{
					Action accept = delegate
					{
						if (generation == ScanGeneration58)
						{
							AcceptMap58(found, chosen);
							UpdateButton();
							if (chosen != null && !string.Equals(Detected58, chosen, StringComparison.OrdinalIgnoreCase))
							{
								SetStatus(MapPackError56());
							}
						}
					};
					if (Loading72)
					{
						Later72 = accept;
					}
					else
					{
						accept();
					}
				});
'''
    s=one(s,a,b)
    for v in('AssemblyFileVersion','AssemblyVersion'): s=one(s,f'{v}("6.0.0.71")',f'{v}("6.0.0.72")')
    (here/f'{ed}.6.0.cs').write_bytes(b'\xef\xbb\xbf'+s.replace('\n',nl).encode()); print(ed,'source written')
