"""Build 78, package "fix78". Usage: python item_fix78.py <src folder> <res folder>
VHO_Splash78  ViBunny swings her legs in the start window, on that window's own thread
VHO_Held78    an installed file that was read before and has the same size and dates is not read again at start-up or when the window refreshes (checked.txt beside cars.txt).
              Apply forgets it all first and reads everything, as before
VHO_Pick78    picking the game folder checks it in the background, behind the loading card
VHO_Tint78    the tint and opacity sliders do no work while they are being dragged, and the tint never needs the disk
VHO_Fade78    HUD opacity stops at 5%; the notes say 100% is stock
VHO_Audio78   the audio pack may be a .zip, .rar or .7z, by Browse or in the audio folder; the folder is watched, so there is no Rescan
VHO_Undo78    after Apply: Save and close / Save and return / Cancel changes and return / Cancel and close"""
import sys,re
from pathlib import Path
NEED=('Browse to the 2.0.1 pack ZIP, or put its folder in audio and select Rescan.','Browse to the 2.0.1 pack (.zip, .rar or .7z), or put it in the audio folder.',
 ['Pulsa Examinar y elige el paquete 2.0.1 (.zip, .rar o .7z), o guárdalo en la carpeta audio.','Clique em Procurar e escolha o pacote 2.0.1 (.zip, .rar ou .7z), ou coloque-o na pasta audio.','Cliquez sur Parcourir et choisissez le pack 2.0.1 (.zip, .rar ou .7z), ou placez-le dans le dossier audio.','Mit Durchsuchen das Paket 2.0.1 (.zip, .rar oder .7z) wählen oder in den Ordner audio legen.','「参照」で 2.0.1 パック（.zip、.rar、.7z）を選ぶか、audio フォルダーに入れてください。','点击“浏览”选择 2.0.1 音频包（.zip、.rar 或 .7z），或将其放入 audio 文件夹。'])
BAD=('Incompatible or incomplete audio pack. Use the complete 2.0.1 ZIP or folder.',"That isn't the complete 2.0.1 audio pack. Other versions won't work.",
 ['Ese no es el paquete de audio 2.0.1 completo. Otras versiones no funcionan.','Esse não é o pacote de áudio 2.0.1 completo. Outras versões não funcionam.','Ce n’est pas le pack audio 2.0.1 complet. Les autres versions ne fonctionnent pas.','Das ist nicht das vollständige Audiopaket 2.0.1. Andere Versionen funktionieren nicht.','完全な 2.0.1 オーディオパックではありません。他のバージョンは使用できません。','这不是完整的 2.0.1 音频包。其他版本无法使用。'])
MANY=('Keep one audio ZIP or extracted pack in the audio folder.','Keep only one audio pack in the audio folder.',
 ['Deja un solo paquete de audio en la carpeta audio.','Deixe só um pacote de áudio na pasta audio.','Gardez un seul pack audio dans le dossier audio.','Nur ein Audiopaket im Ordner audio lassen.','audio フォルダーにはオーディオパックを 1 つだけ入れてください。','请在 audio 文件夹中只保留一个音频包。'])
NEW={'100% is the stock setting. The VHO+ HUDs are designed around it.':['100% es el ajuste original. Los HUD de VHO+ están diseñados para ese valor.','100% é o ajuste original. Os HUDs do VHO+ foram feitos para esse valor.','100 % est le réglage d’origine. Les HUD VHO+ sont conçus pour cette valeur.','100 % ist die Originaleinstellung. Die VHO+-HUDs sind darauf ausgelegt.','100% がゲーム標準の設定です。VHO+ の HUD はこの値に合わせて作られています。','100% 为游戏原版设置，VHO+ HUD 均按此设计。'],
'Save and return':['Guardar y volver','Salvar e voltar','Enregistrer et revenir','Speichern und zurück','保存して戻る','保存并返回'],
'Cancel changes and return':['Cancelar cambios y volver','Cancelar alterações e voltar','Annuler les modifications et revenir','Änderungen abbrechen und zurück','変更を取り消して戻る','取消更改并返回'],
'Cancel and close':['Cancelar y cerrar','Cancelar e fechar','Annuler et fermer','Abbrechen und schließen','取り消して閉じる','取消并关闭'],
'Cancel puts back the setup you had before this Apply.':['Cancelar recupera la configuración que tenías antes de aplicar estos cambios.','Cancelar recupera a configuração que você tinha antes desta aplicação.','Annuler rétablit la configuration que vous aviez avant cette application.','Abbrechen stellt die Einrichtung vor diesem Anwenden wieder her.','キャンセルすると、今回の適用前の設定に戻ります。','取消会恢复本次应用之前的设置。'],
"Cancel isn't available this time. VHO can't put your earlier setup back exactly.":['Esta vez no se puede cancelar. VHO no puede recuperar con exactitud la configuración anterior.','Desta vez não dá para cancelar. O VHO não consegue recuperar exatamente a configuração anterior.','Annulation impossible cette fois. VHO ne peut pas rétablir exactement la configuration précédente.','Abbrechen ist diesmal nicht möglich. VHO kann die vorherige Einrichtung nicht genau wiederherstellen.','今回は取り消せません。以前の設定を正確に戻すことができません。','此次无法取消。VHO 无法完全恢复之前的设置。'],
"Windows couldn't unpack this file. Use a .zip, or extract the pack into the audio folder.":['Windows no pudo descomprimir este archivo. Usa un .zip o extrae el paquete en la carpeta audio.','O Windows não conseguiu descompactar este arquivo. Use um .zip ou extraia o pacote na pasta audio.','Windows n’a pas pu décompresser ce fichier. Utilisez un .zip ou extrayez le pack dans le dossier audio.','Windows konnte diese Datei nicht entpacken. Nimm eine .zip oder entpacke das Paket in den Ordner audio.','Windows でこのファイルを展開できませんでした。.zip を使うか、パックを audio フォルダーに展開してください。','Windows 无法解压此文件。请使用 .zip，或将音频包解压到 audio 文件夹。'],
'Changes canceled. Your earlier setup is back.':['Cambios cancelados. Se recuperó tu configuración anterior.','Alterações canceladas. Sua configuração anterior voltou.','Modifications annulées. Votre configuration précédente est rétablie.','Änderungen abgebrochen. Deine vorherige Einrichtung ist wieder da.','変更を取り消しました。以前の設定に戻りました。','已取消更改。之前的设置已恢复。']}
cs=lambda a:'new string[6] { '+', '.join('"%s"'%x for x in a)+' }'
SPLASH=('''		w.Content = new Border
		{
			BorderBrush = new SolidColorBrush(Color.FromRgb(124, 92, 255)),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(22.0, 16.0, 22.0, 16.0),
			Child = stack
		};
''','''		// VHO_Splash78: the bar moves at once; ViBunny joins as soon as her frames are read
		System.Windows.Controls.Image bunny = new System.Windows.Controls.Image
		{
			Width = 104.0,
			Height = 154.0,
			Stretch = Stretch.Uniform,
			Margin = new Thickness(0.0, 0.0, 16.0, 0.0)
		};
		DockPanel both = new DockPanel();
		DockPanel.SetDock(bunny, Dock.Left);
		both.Children.Add(bunny);
		both.Children.Add(stack);
		w.Content = new Border
		{
			BorderBrush = new SolidColorBrush(Color.FromRgb(124, 92, 255)),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(18.0, 8.0, 22.0, 8.0),
			Child = both
		};
		List<BitmapSource> poses = new List<BitmapSource>();
		DispatcherTimer swing = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(70.0)
		};
		DateTime began = DateTime.UtcNow;
		swing.Tick += delegate
		{
			double t = (DateTime.UtcNow - began).TotalSeconds;
			bunny.Source = poses[(int)Math.Round((0.5 - 0.5 * Math.Cos(t * Math.PI / 0.9)) * (poses.Count - 1))];
		};
		w.Dispatcher.BeginInvoke((Action)delegate
		{
			try
			{
				Assembly asm = Assembly.GetExecutingAssembly();
				foreach (string name in asm.GetManifestResourceNames().Where((string n) => n.StartsWith("bny:shelf_art:", StringComparison.Ordinal)).OrderBy((string n) => n, StringComparer.Ordinal))
				{
					using Stream data = asm.GetManifestResourceStream(name);
					BitmapImage pose = new BitmapImage();
					pose.BeginInit();
					pose.CacheOption = BitmapCacheOption.OnLoad;
					pose.StreamSource = data;
					pose.EndInit();
					pose.Freeze();
					poses.Add(pose);
				}
				if (poses.Count > 1)
				{
					bunny.Source = poses[0];
					swing.Start();
				}
			}
			catch (Exception)
			{
			}
		}, DispatcherPriority.Background);
''')
E=[('			Width = 440.0,\n			Height = 128.0,\n			WindowStyle','			Width = 500.0,\n			Height = 174.0,\n			WindowStyle'),SPLASH,
# --- session memory of what was read
('	private static void ReadInstalled72(','''	// VHO_Held78: size and dates of each installed file when it was last read, with what was found. Apply clears it and reads everything.
	private static readonly Dictionary<string, Tuple<string, string>> Held78 = new Dictionary<string, Tuple<string, string>>(StringComparer.OrdinalIgnoreCase);

	private static bool HeldLoaded78;

	private static string HeldFile78 => System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "checked.txt");

	private static void LoadHeld78()
	{
		if (HeldLoaded78)
		{
			return;
		}
		HeldLoaded78 = true;
		if (TestMode || Headless)
		{
			return;
		}
		try
		{
			string[] lines = File.Exists(HeldFile78) ? File.ReadAllLines(HeldFile78) : new string[0];
			if (lines.Length < 2 || lines[0] != "VHO checked files 1" || lines[lines.Length - 1] != "end " + (lines.Length - 2))
			{
				return;
			}
			lock (Held78)
			{
				foreach (string line in lines.Skip(1).Take(lines.Length - 2))
				{
					string[] part = line.Split('\t');
					if (part.Length == 3)
					{
						Held78[part[0]] = Tuple.Create(part[1], part[2]);
					}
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
	}

	private static void SaveHeld78()
	{
		if (TestMode || Headless)
		{
			return;
		}
		try
		{
			string[] lines;
			lock (Held78)
			{
				lines = (from h in Held78
					where h.Value.Item2 != null && !h.Key.StartsWith("vehicle-stock|", StringComparison.Ordinal)
					select h.Key + "\t" + h.Value.Item1 + "\t" + h.Value.Item2).ToArray();
			}
			Directory.CreateDirectory(System.IO.Path.GetDirectoryName(HeldFile78));
			string temp = HeldFile78 + ".tmp";
			File.WriteAllLines(temp, new string[1] { "VHO checked files 1" }.Concat(lines).Concat(new string[1] { "end " + lines.Length }));
			File.Delete(HeldFile78);
			File.Move(temp, HeldFile78);
		}
		catch (Exception e)
		{
			if (!Busy(e))
			{
				throw;
			}
		}
	}

	private static string HeldStamp78(string path)
	{
		FileInfo file = new FileInfo(path);
		return file.Exists ? (file.Length + ":" + file.LastWriteTimeUtc.Ticks + ":" + file.CreationTimeUtc.Ticks) : null;
	}

	private static void ReadInstalled72('''),
('''				string value;
				string stamp = null;
				if (w.Item4 != null)
''','''				string value;
				string stamp = null;
				string held = HeldStamp78(w.Item2);
				Tuple<string, string> last;
				lock (Held78)
				{
					Held78.TryGetValue(w.Item1, out last);
				}
				if (last != null && held != null && last.Item1 == held)
				{
					lock (seen)
					{
						seen[w.Item1] = last.Item2;
						if (w.Item4 != null && last.Item2 == "1")
						{
							matched.Add(CarKey72(w.Item4));
						}
					}
					Interlocked.Add(ref done, w.Item3 + 65536);
					return;
				}
				Interlocked.Increment(ref fresh);
				if (w.Item4 != null)
'''),
('''					value = ReadPrint72(w.Item2);
				}
				lock (seen)
''','''					value = ReadPrint72(w.Item2);
				}
				if (held != null)
				{
					lock (Held78)
					{
						Held78[w.Item1] = Tuple.Create(held, value);
					}
				}
				lock (seen)
'''),
('		LoadCars72();\n		HashSet<string> known = CarsMatched72;\n','		LoadCars72();\n		LoadHeld78();\n		int fresh = 0;\n		HashSet<string> known = CarsMatched72;\n'),
('		if (matched.Any((string k) => !known.Contains(k)))\n','		if (fresh > 0)\n		{\n			SaveHeld78();\n		}\n		if (matched.Any((string k) => !known.Contains(k)))\n'),
('	private static string Apply(List<string> want)\n	{\n		Seen = null;\n','	private static string Apply(List<string> want)\n	{\n		Seen = null;\n		lock (Held78)\n		{\n			Held78.Clear();\n		}\n'),
# --- the activity line says so when the first check is done
('		TraceActivity(T("Close FH6 before applying changes."));\n		if (Headless || TestMode)\n		{\n','		if (Headless || TestMode)\n		{\n			TraceActivity(T("Close FH6 before applying changes."));\n'),
('	private static void FirstLook()\n	{\n		Refresh(resetChecks: true);\n','	private static void FirstLook()\n	{\n		Refresh(resetChecks: true);\n		if (!Headless && !TestMode && LastMessage == "Close FH6 before applying changes.")\n		{\n			TraceActivity(T("Close FH6 before applying changes."));\n		}\n'),
# --- picking the game folder
('''			UpdateSpare();
			Refresh(resetChecks: true);
			Suggest();
			SetStatus("Game found: " + text);
''','''			UpdateSpare();
			// VHO_Pick78: the files are checked off this thread, behind the loading card
			Find<Grid>("Stage").IsEnabled = false;
			LoadFirst72(delegate
			{
				Refresh(resetChecks: true);
				Suggest();
				Find<Grid>("Stage").IsEnabled = true;
				SetStatus("Game found: " + text);
			});
'''),
# --- sliders
('''		foreach (Mod m in Mods.Where((Mod x) => x.IsVehicle && Vehicles[x.Id].Files.Values.Any((VehicleFile f) => f.Level74 != null)))
		{
			string text = Status(m);
''','''		// VHO_Tint78: the strength only decides whether an installed car is up to date, and the record knows that
		foreach (Mod m in Mods.Where((Mod x) => x.IsVehicle && Vehicles[x.Id].Files.Values.Any((VehicleFile f) => f.Level74 != null)))
		{
			if (!StateKeys.TryGetValue(m.Id, out var known) || (known != "INSTALLED" && known != "UPDATE READY"))
			{
				continue;
			}
			string text = Vehicles[m.Id].Files.Any((KeyValuePair<string, VehicleFile> f) => State.TryGetValue(f.Key, out var had) && had != f.Value.Output) ? "UPDATE READY" : "INSTALLED";
			if (text == known)
			{
				continue;
			}
'''),
('''			TintTimer74.Stop();
			RefreshTint74();
''','''			if (slider.IsMouseCaptureWithin)
			{
				return;
			}
			TintTimer74.Stop();
			if (!Applying && !Loading72)
			{
				RefreshTint74();
			}
'''),
('''				PendingFade = (int)Math.Round(HudSlider.Value) + "," + (int)Math.Round(MenuSlider.Value);
				UpdateButton();
''','''				PendingFade = (int)Math.Round(HudSlider.Value) + "," + (int)Math.Round(MenuSlider.Value);
				settle.Stop();
				settle.Start();
'''),
('''			Value = 100.0
		};
		UiText(delegate
		{
			AutomationProperties.SetName(slider, T(menu ? "Menu opacity" : "HUD opacity"));
		});
''','''			Value = 100.0
		};
		DispatcherTimer settle = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(150.0)
		};
		settle.Tick += delegate
		{
			if (!slider.IsMouseCaptureWithin)
			{
				settle.Stop();
				if (!Applying && !Loading72)
				{
					UpdateButton();
				}
			}
		};
		UiText(delegate
		{
			AutomationProperties.SetName(slider, T(menu ? "Menu opacity" : "HUD opacity"));
		});
'''),
# --- opacity
('			Minimum = (menu ? 30 : 0),','			Minimum = (menu ? 30 : 5),'),
('Words2(menu ? "Experimental · All presets. % scales existing transparency values." : "Experimental · All presets. % scales existing transparency values.", 13.0,','Words2("100% is the stock setting. The VHO+ HUDs are designed around it.", 13.0,'),
('''		return new int[2] { result, result2 };
''','''		return new int[2] { Math.Max(5, result), result2 }; // VHO_Fade78: a HUD saved at 0% comes back at 5%
'''),
# --- audio pack
('''		using ZipArchive zipArchive = new ZipArchive(fileStream, ZipArchiveMode.Read);
		if (zipArchive.Entries.Count < AudioFiles58.Length''','''		// VHO_Audio78: a .rar or .7z is unpacked by Windows into a temporary file first; the same full check follows
		bool zip = fileStream.ReadByte() == 80 && fileStream.ReadByte() == 75;
		fileStream.Position = 0L;
		using FileStream unpacked = zip ? null : ReadRar57(fileStream);
		using ZipArchive zipArchive = new ZipArchive(unpacked ?? fileStream, ZipArchiveMode.Read);
		if (zipArchive.Entries.Count < AudioFiles58.Length'''),
('				if (text == ".zip")\n				{\n					hashSet.Add(item);','				if (text == ".zip" || text == ".rar" || text == ".7z")\n				{\n					hashSet.Add(item);'),
('PickFile("ZIP 2.0.1", "ZIP (*.zip)|*.zip")','PickFile("2.0.1 · ZIP / RAR / 7Z", "ZIP / RAR / 7Z (*.zip, *.rar, *.7z)|*.zip;*.rar;*.7z")'),
('T("Browse…") + " · ZIP 2.0.1"','T("Browse…") + " · 2.0.1"'),
('		Button rescan = PictureButton("Rescan", StartAudioScan58);\n		Button pick','		Button pick'),
('		CompactButton56(rescan);\n		button.Margin = new Thickness(0.0, 0.0, 5.0, 0.0);\n		rescan.Margin = new Thickness(0.0);\n','		button.Margin = new Thickness(0.0);\n'),
('		wrapPanel.Children.Add(button);\n		wrapPanel.Children.Add(rescan);\n','		wrapPanel.Children.Add(button);\n'),
('			rescan.IsEnabled = !AudioScanning58;\n			pick','			pick'),
('''		if (!Headless)
		{
			StartAudioScan58();
		}
		else
		{
			AudioSourceStatus58 = AudioScan58(null);
''','''		if (!Headless)
		{
			StartAudioScan58();
			WatchAudio78();
		}
		else
		{
			AudioSourceStatus58 = AudioScan58(null);
'''),
('''		AudioScanning58 = true;
		AudioSourceStatus58 = "Checking audio pack…";
''','''		AudioScanning58 = true;
		AudioSourceStatus58 = "Checking audio pack…";
'''),
('''			string outcome;
			try
			{
				outcome = AudioScan58(null);
''','''			string outcome;
			try
			{
				if (AudioPick58 == null)
				{
					AudioSeen78 = AudioStamp78();
				}
				outcome = AudioScan58(null);
'''),
('''				if (outcome != "Audio pack 2.0.1 verified.")
				{
					AudioPick58 = null;
				}
''','''				if (AudioPick58 == null)
				{
					AudioFolderGood78 = outcome == "Audio pack 2.0.1 verified.";
				}
				if (outcome != "Audio pack 2.0.1 verified.")
				{
					if (AudioPick58 != null && AudioFolderGood78)
					{
						AudioSeen78 = null; // the pack in the audio folder was fine: go back to it in a moment
					}
					AudioPick58 = null;
				}
'''),
('	private static Border AudioPanel58(CheckBox check)\n','''	private static volatile string AudioSeen78; // the audio folder as it was at the last check

	private static bool AudioFolderGood78;

	private static string AudioStamp78()
	{
		DirectoryInfo folder = new DirectoryInfo(AudioFolder58);
		if (!folder.Exists)
		{
			return "";
		}
		StringBuilder all = new StringBuilder();
		foreach (FileSystemInfo item in folder.EnumerateFileSystemInfos().Take(200))
		{
			long size = 0L;
			long mark = 0L;
			int count = 0;
			if (item is DirectoryInfo inner)
			{
				if ((item.Attributes & FileAttributes.ReparsePoint) == 0)
				{
					try
					{
						foreach (FileInfo file in inner.EnumerateFiles("*", SearchOption.AllDirectories).Take(12000))
						{
							size += file.Length;
							mark = unchecked(mark + ((file.FullName.GetHashCode() * 31L) ^ file.Length ^ file.LastWriteTimeUtc.Ticks));
							count++;
						}
					}
					catch (Exception)
					{
						size = 0L;
						mark = 0L;
						count = -1; // a folder that can't be listed must not hide the good pack beside it
					}
				}
			}
			else
			{
				size = ((FileInfo)item).Length;
			}
			all.Append(item.Name).Append('|').Append(size).Append('|').Append(count).Append('|').Append((count > 0) ? mark : item.LastWriteTimeUtc.Ticks).Append('\\n');
		}
		return all.ToString();
	}

	// VHO_Audio78: while MEDIA is open, a pack dropped into the audio folder is noticed once it has stopped growing
	private static void WatchAudio78()
	{
		bool looking = false;
		string before = null;
		DispatcherTimer watch = new DispatcherTimer(DispatcherPriority.Background)
		{
			Interval = TimeSpan.FromSeconds(2.0)
		};
		watch.Tick += delegate
		{
			if (looking || Tab != "MEDIA" || AudioScanning58 || Applying || Loading72 || AudioPick58 != null || W.WindowState == WindowState.Minimized)
			{
				return;
			}
			looking = true;
			Task.Run(delegate
			{
				string now = null;
				try
				{
					now = AudioStamp78();
				}
				catch (Exception)
				{
				}
				W.Dispatcher.BeginInvoke((Action)delegate
				{
					looking = false;
					bool settled = now != null && now == before;
					before = now;
					if (settled && now != AudioSeen78 && AudioPick58 == null)
					{
						StartAudioScan58();
					}
				});
			});
		};
		watch.Start();
	}

	private static Border AudioPanel58(CheckBox check)
'''),
("				throw;\n			}\n			return \"Incompatible or incomplete audio pack. Use the complete 2.0.1 ZIP or folder.\";\n","				throw;\n			}\n			if (ex is IOException && ex.Message == RarError57())\n			{\n				return \"Windows couldn't unpack this file. Use a .zip, or extract the pack into the audio folder.\";\n			}\n			return \"Incompatible or incomplete audio pack. Use the complete 2.0.1 ZIP or folder.\";\n"),
('hint.Foreground = Brush((flag3 || ','hint.Foreground = Brush((flag3 || text == "Windows couldn\'t unpack this file. Use a .zip, or extract the pack into the audio folder." || '),
('			if (!check.IsEnabled && check.IsChecked == true)\n			{\n				check.IsChecked = false;\n			}\n			AutomationProperties.SetHelpText(check, hint.Text);','			if (!check.IsEnabled && !AudioScanning58 && check.IsChecked == true)\n			{\n				check.IsChecked = false;\n			}\n			AutomationProperties.SetHelpText(check, hint.Text);'),
('			Seen = seen;\n			Folders75 = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);\n			Mod[] mods = Mods.ToArray();\n','			Seen = seen;\n			AudioStatusCache58 = null;\n			Folders75 = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);\n			Mod[] mods = Mods.ToArray();\n'),
# --- your own menu and loading videos: the one from before is kept until the next Apply is answered
('				string path = VideoFile(m.Disk);\n				if (File.Exists(path))\n				{\n					File.Delete(path);\n				}\n				ScanPacks(data: true);\n','				string path = VideoFile(m.Disk);\n				HoldVideo78(path);\n				if (File.Exists(path))\n				{\n					File.Delete(path);\n				}\n				ScanPacks(data: true);\n'),
('			try\n			{\n				CopyVideo(file, to);\n			}\n			catch (Exception ex)\n','			try\n			{\n				HoldVideo78(to);\n				CopyVideo(file, to);\n			}\n			catch (Exception ex)\n'),
('		if (list.Count == 0 && PendingLab59 == 0)\n		{\n			return;\n		}\n		string text = PackConfig(list);\n','		if (list.Count == 0 && PendingLab59 == 0)\n		{\n			// VHO_Undo78: nothing is installed any more; the old setup stays in the list as the one before it\n			if (State.TryGetValue("cfg|configNow", out var gone))\n			{\n				State["cfg|configBefore"] = gone;\n				State.Remove("cfg|configNow");\n			}\n			return;\n		}\n		string text = PackConfig(list);\n'),
('		Find<Button>("SaveClose").Click += delegate\n		{\n			if (!Applying && Find<Grid>("TestPrompt").Visibility == Visibility.Visible)\n			{\n','		Find<Button>("SaveClose").Click += delegate\n		{\n			if (!Applying && Find<Grid>("TestPrompt").Visibility == Visibility.Visible)\n			{\n				DropVideos78();\n'),
# --- after Apply
('	private static void OfferTest(string summary)\n	{\n','''	// VHO_Undo78: the setup as it was before the last Apply. "" = nothing was installed; null = not known, so Cancel is not offered
	private static string Undo78;

	private static bool Undoing78;

	private static bool CloseAfter78;

	private static IEnumerable<string> OwnVideos78()
	{
		return new string[2] { VideoFile("VCCC-StartScreenVideo"), VideoFile("") };
	}

	// first change since the last Apply: keep the old file beside it (an empty file means there was none)
	private static void HoldVideo78(string path)
	{
		string kept = path + ".before";
		if (File.Exists(kept))
		{
			return;
		}
		Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
		if (!File.Exists(path))
		{
			File.WriteAllBytes(kept, new byte[0]);
		}
		else if (!CreateHardLink(kept, path, IntPtr.Zero))
		{
			File.Copy(path, kept);
		}
	}

	private static void DropVideos78()
	{
		foreach (string path in OwnVideos78())
		{
			try
			{
				File.Delete(path + ".undo");
			}
			catch (Exception e)
			{
				if (!Busy(e) && !(e is DirectoryNotFoundException))
				{
					throw;
				}
			}
		}
	}

	private static void ApplyVideos78()
	{
		DropVideos78();
		foreach (string path in OwnVideos78())
		{
			if (File.Exists(path + ".before"))
			{
				File.Move(path + ".before", path + ".undo");
			}
		}
	}

	private static void ReturnVideos78()
	{
		bool any = false;
		foreach (string path in OwnVideos78())
		{
			string kept = path + ".undo";
			if (File.Exists(kept))
			{
				File.Delete(path);
				if (new FileInfo(kept).Length == 0)
				{
					File.Delete(kept);
				}
				else
				{
					File.Move(kept, path);
				}
				any = true;
			}
		}
		if (any)
		{
			ScanPacks(data: true);
			FpCache.Clear();
		}
	}

	private static string SetupNow78(List<string> want)
	{
		if (Lost)
		{
			return null;
		}
		if (!State.Keys.Any(InPlace) && SavedLab59 == 0)
		{
			return "";
		}
		if (!State.TryGetValue("cfg|configNow", out var line))
		{
			return null;
		}
		string setup = line.Substring(line.IndexOf('|') + 1);
		string[] parts = setup.Split('|');
		if (parts.Length < 2 || parts[1].Split(',').Contains("gen5map60") != Full58)
		{
			return null; // installed by the other edition
		}
		foreach (Mod m in Mods.Where((Mod x) => (x.Id == "startvideo" || x.Id == "loadvideo") && x.RestoreOnly && Listed(x) && !want.Contains(x.Id)))
		{
			FileInfo kept = new FileInfo(VideoFile(m.Disk) + ".before");
			if (!kept.Exists || kept.Length == 0)
			{
				return null; // the video it was installed from is gone
			}
		}
		return setup;
	}

	private static List<string> Wanted78()
	{
		return (from mod in Mods
			where VisibleOption(mod) && Checks[mod.Id].IsChecked == true
			select mod.Id).Concat((ActivePicks59() != 0) ? new string[1] { "drive59" } : new string[0]).ToList();
	}

	private static void CancelApply78(bool close)
	{
		if (Applying || Undo78 == null || Find<Grid>("TestPrompt").Visibility != Visibility.Visible)
		{
			return;
		}
		if (GameRunning())
		{
			Find<TextBlock>("PromptSummary").Text = StatusText("Close Forza Horizon 6 first.");
			return;
		}
		string line = Undo78;
		List<string> want = new List<string>();
		DismissTest();
		bool whole = true;
		try
		{
			ReturnVideos78();
			if (line != "")
			{
				LoadConfig(line);
				PendingTint74 = UndoTint78;
				ShowTint74();
				want = Wanted78();
				List<string> all = Packages(want);
				EditionSelection64(all);
				whole = ReadConfig(line)[1].Split(',').All((string id) => !Mods.Any((Mod m) => m.Id == id) || PackageOwner(id) != id || all.Contains(id));
			}
		}
		catch (Exception ex)
		{
			if (!Busy(ex) && !(ex is ArgumentException))
			{
				throw;
			}
			SetStatus(ex.Message);
			return;
		}
		if (!whole)
		{
			SetStatus("Cancel isn't available this time. VHO can't put your earlier setup back exactly.");
			return;
		}
		Undoing78 = true;
		CloseAfter78 = close;
		Run(want);
		if (!Applying)
		{
			Undoing78 = false;
			CloseAfter78 = false;
		}
	}

	private static int UndoTint78 = 3;

	private static void OfferTest(string summary)
	{
		if (Undo78 != null && Undo78.Contains("|") && Undo78.Split('|')[1].Split(',').Contains("audio58") && !AudioManaged58() && AudioSourceStatus58 != "Audio pack 2.0.1 verified.")
		{
			Undo78 = null; // the audio pack was taken out and its file isn't here to put it back
		}
		Find<Button>("CancelReturn").IsEnabled = Undo78 != null;
		Find<Button>("CancelClose").IsEnabled = Undo78 != null;
		Find<TextBlock>("PromptUndo").Text = T((Undo78 != null) ? "Cancel puts back the setup you had before this Apply." : "Cancel isn't available this time. VHO can't put your earlier setup back exactly.");
'''),
('''		Applying = true;
		Find<Grid>("Stage").IsEnabled = false;
		SetStatus("Working...");
		StartWork58(want.Count == 0);
''','''		string setup78 = SetupNow78(want);
		int tint78 = SavedTint74;
		Applying = true;
		Find<Grid>("Stage").IsEnabled = false;
		SetStatus("Working...");
		StartWork58(want.Count == 0);
'''),
('''					Find<Grid>("Stage").IsEnabled = true;
					if (err != null)
					{
''','''					Find<Grid>("Stage").IsEnabled = true;
					bool undone = Undoing78;
					bool leave = CloseAfter78;
					Undoing78 = false;
					CloseAfter78 = false;
					if (err != null)
					{
'''),
('''						if (ChangedFiles)
						{
							OfferTest(msg);
						}
''','''						if (undone)
						{
							Undo78 = null;
							SetStatus("Changes canceled. Your earlier setup is back.");
							if (leave)
							{
								LaunchRequested = false;
								W.Close();
							}
						}
						else if (ChangedFiles)
						{
							try
							{
								ApplyVideos78();
							}
							catch (Exception ex)
							{
								if (!Busy(ex))
								{
									throw;
								}
								setup78 = null;
							}
							Undo78 = setup78;
							UndoTint78 = tint78;
							OfferTest(msg);
						}
'''),
('''		Find<Button>("KeepWorking").Click += delegate
		{
			DismissTest();
		};
''','''		Find<Button>("KeepWorking").Click += delegate
		{
			DropVideos78();
			DismissTest();
		};
		Find<Button>("CancelReturn").Click += delegate
		{
			CancelApply78(close: false);
		};
		Find<Button>("CancelClose").Click += delegate
		{
			CancelApply78(close: true);
		};
'''),
('new string[3] { "LogTitle", "PromptTitle", "ApplyHint" }','new string[4] { "LogTitle", "PromptTitle", "ApplyHint", "PromptUndo" }'),
('new string[3] { "SaveClose", "KeepWorking", "LaunchGame" }','new string[5] { "SaveClose", "KeepWorking", "CancelReturn", "CancelClose", "LaunchGame" }')]
X=[("<Button x:Name='SaveClose' Content='Save and close' Margin='0,0,0,8' Padding='10,11'/>","<Button x:Name='SaveClose' Content='Save and close' Style='{StaticResource Primary}' Margin='0,0,0,8' Padding='10,11'/>"),
("<Button x:Name='KeepWorking' Content='Save and keep working' Margin='0,0,0,8' Padding='10,11'/>","<Button x:Name='KeepWorking' Content='Save and return' Margin='0,0,0,8' Padding='10,11'/>\\r\\n          <Button x:Name='CancelReturn' Content='Cancel changes and return' Margin='0,0,0,8' Padding='10,11' ToolTipService.ShowOnDisabled='True'/>\\r\\n          <Button x:Name='CancelClose' Content='Cancel and close' Margin='0,0,0,8' Padding='10,11'/>\\r\\n          <TextBlock x:Name='PromptUndo' Text='Cancel puts back the setup you had before this Apply.' FontSize='13' Foreground='#BEB3DB' TextWrapping='Wrap' Margin='0,2,0,0'/>"),
("<Button x:Name='LaunchGame' Content='Save and launch FH6 (as normal user)' Style='{StaticResource Primary}' Margin='0' Padding='10,11'/>","<Button x:Name='LaunchGame' Content='Save and launch FH6 (as normal user)' Visibility='Collapsed'/>")]
for ed in('Light','Full'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
    if 'VHO_Undo78' in s: print('already patched:',ed); continue
    for a,b in E:
        assert s.count(a)==1,(ed,s.count(a),a[:110]); s=s.replace(a,b)
    for a,b in X:
        assert s.count(a)==2,(ed,s.count(a),a[:80]); s=s.replace(a,b)
    for old,new,tr in(NEED,BAD,MANY):
        assert old in s and new not in s,(ed,old); s=s.replace(old,new)
        s,k=re.subn(r'(\t\t\t\t"%s",\n\t\t\t\t)new string\[6\] \{[^\n]*\}'%re.escape(new),lambda m:m[1]+cs(tr),s); assert k==1,(ed,k,new)
    a='			{ "How dark the smoked tails and front lights are.'; assert s.count(a)==1
    for k in NEW: assert '\t\t\t{ "%s",'%k not in s and '\t\t\t\t"%s",\n'%k not in s,(ed,k)
    s=s.replace(a,''.join('			{ "%s", %s },\n'%(k,cs(v)) for k,v in NEW.items())+a)
    p.write_bytes((s.replace('\n','\r\n') if crlf else s).encode('utf-8')); print('patched:',ed,len(E),'edits')
