"""Puts in or takes out the Fast Startup mod the user downloaded. The file is never included.   item_fast81.py <src> <res>"""
import sys
from pathlib import Path
CODE='''	// VHO_Fast81
	private const string FastKey81 = "cfg|fast81";
	private const string FastPage81 = "https://www.nexusmods.com/forzahorizon6/mods/522";
	private static string FastFile81 => Target("version.dll");

	private static string FastStatus81()
	{
		bool there = Root != null && File.Exists(FastFile81);
		if (State.TryGetValue(FastKey81, out var hash)) return !there ? "Not installed" : string.Equals(ShaFile(FastFile81), hash, StringComparison.OrdinalIgnoreCase) ? "Installed" : "Changed outside VHO";
		return there ? "Another version.dll is in the game folder" : "Not installed";
	}

	private static byte[] ReadFast81(string source)
	{
		byte[] dll = null;
		if (source.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
		{
			if (new FileInfo(source).Length <= 20971520L) dll = File.ReadAllBytes(source);
		}
		else
		{
			using FileStream file = File.OpenRead(source);
			if (file.Length > 104857600L) throw new InvalidDataException("That isn't the Fast Startup file from Nexus.");
			bool plain = file.ReadByte() == 80 && file.ReadByte() == 75;
			file.Position = 0L;
			using FileStream unpacked = plain ? null : ReadRar57(file); // .rar and .7z, unpacked by Windows
			using ZipArchive zip = new ZipArchive(unpacked ?? file, ZipArchiveMode.Read);
			ZipArchiveEntry[] found = zip.Entries.Where((ZipArchiveEntry x) => x.Name.Equals("version.dll", StringComparison.OrdinalIgnoreCase)).ToArray();
			if (found.Length == 1 && found[0].Length > 0 && found[0].Length <= 20971520L)
			{
				dll = new byte[(int)found[0].Length];
				using Stream stream = found[0].Open();
				ReadFull(stream, dll, 0, dll.Length);
			}
		}
		int pe = (dll != null && dll.Length > 1024 && dll[0] == 77 && dll[1] == 90) ? BitConverter.ToInt32(dll, 60) : -1;
		if (pe < 0 || pe > dll.Length - 6 || BitConverter.ToInt32(dll, pe) != 17744 || BitConverter.ToUInt16(dll, pe + 4) != 34404) throw new InvalidDataException("That isn't the Fast Startup file from Nexus.");
		return dll;
	}

	private static void InstallFast81(string source)
	{
		if (Root == null) throw new IOException("Choose the game folder first.");
		if (GameRunning()) throw new IOException("Close FH6 before applying changes.");
		byte[] dll;
		try
		{
			dll = ReadFast81(source);
		}
		catch (InvalidDataException)
		{
			throw new InvalidDataException("That isn't the Fast Startup file from Nexus.");
		}
		bool mine = State.TryGetValue(FastKey81, out var had);
		if (File.Exists(FastFile81) && (!mine || !string.Equals(ShaFile(FastFile81), had, StringComparison.OrdinalIgnoreCase))) throw new IOException("Another mod already uses version.dll. VHO left it alone.");
		string hash = Sha(dll);
		string temp = FastFile81 + "." + Guid.NewGuid().ToString("N").Substring(0, 8) + ".tmp";
		try
		{
			File.WriteAllBytes(temp, dll);
			if (ShaFile(temp) != hash) throw new IOException("Fast Startup didn't copy correctly. Try again.");
			State[FastKey81] = hash; // recorded first: a crash can never leave a file VHO doesn't know
			SaveState();
			if (File.Exists(FastFile81)) File.Delete(FastFile81);
			File.Move(temp, FastFile81);
		}
		finally
		{
			if (File.Exists(temp)) File.Delete(temp);
		}
	}

	private static void RemoveFast81()
	{
		if (Root == null || !State.TryGetValue(FastKey81, out var hash)) return;
		if (GameRunning()) throw new IOException("Close FH6 before applying changes.");
		if (File.Exists(FastFile81))
		{
			if (string.Equals(ShaFile(FastFile81), hash, StringComparison.OrdinalIgnoreCase)) File.Delete(FastFile81);
			else Notes.Add("version.dll was changed outside VHO and stays in the game folder.");
		}
		State.Remove(FastKey81);
		SaveState();
	}

	private static Border FastRow81()
	{
		Border row = new Border();
		row.Tag = "QOL";
		StackPanel stack = new StackPanel();
		row.Child = new Border { Child = stack, Background = Brush("#B0000000"), BorderBrush = Brush("#000000"), BorderThickness = new Thickness(1), Padding = new Thickness(12.0, 10.0, 12.0, 10.0) };
		TextBlock title = Words2("Fast Startup by TigerHix", 16.0, "#F4F1FF");
		title.FontWeight = FontWeights.SemiBold;
		stack.Children.Add(title);
		stack.Children.Add(Words2("A separate mod. Download it from its Nexus page, then browse to the file.", 13.5, "#E1E1EC"));
		stack.Children.Add(Words2("It loads a DLL into the game. Skip it if you don't want one.", 12.5, "#FFCA65"));
		TextBlock status = new TextBlock { FontSize = 13.0, Foreground = Brush("#8E86A8"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0.0, 6.0, 0.0, 6.0) };
		stack.Children.Add(status);
		WrapPanel buttons = new WrapPanel();
		stack.Children.Add(buttons);
		Action show = null;
		Action<Action> run = delegate(Action act)
		{
			if (Applying || Loading72) return;
			try
			{
				act();
			}
			catch (Exception ex)
			{
				if (!Busy(ex) && !(ex is InvalidDataException)) throw;
				SetStatus(ex.Message);
			}
			show();
		};
		Button page = Button81("", delegate { Process.Start(new ProcessStartInfo(FastPage81) { UseShellExecute = true }); });
		Button browse = Button81("", delegate
		{
			OpenFileDialog pick = new OpenFileDialog { Filter = "Fast Startup (*.zip, *.rar, *.7z, version.dll)|*.zip;*.rar;*.7z;version.dll" };
			if (pick.ShowDialog(W) == true) run(delegate { InstallFast81(pick.FileName); SetStatus("Fast Startup is in."); });
		});
		Button remove = Button81("", delegate { run(delegate { RemoveFast81(); SetStatus("Fast Startup is out."); }); });
		foreach (Button b in new Button[3] { page, browse, remove })
		{
			b.Margin = new Thickness(0.0, 0.0, 6.0, 0.0);
			buttons.Children.Add(b);
		}
		show = delegate
		{
			string now = FastStatus81();
			status.Text = T(now);
			status.Foreground = Brush((now == "Installed") ? "#00D1C1" : (now == "Not installed") ? "#8E86A8" : "#FFD23F");
			remove.Visibility = State.ContainsKey(FastKey81) ? Visibility.Visible : Visibility.Collapsed;
		};
		UiText(delegate
		{
			page.Content = T("Open its Nexus page");
			browse.Content = T("Browse");
			remove.Content = T("Remove");
			foreach (Button b in new Button[3] { page, browse, remove }) AutomationProperties.SetName(b, "Fast Startup: " + b.Content);
			show();
		});
		ShowFast81 = show;
		return row;
	}
	private static Action ShowFast81;

'''
W=[("Fast Startup by TigerHix",["Fast Startup de TigerHix","Fast Startup por TigerHix","Fast Startup par TigerHix","Fast Startup von TigerHix","Fast Startup（TigerHix作）","Fast Startup（作者 TigerHix）"]),
("A separate mod. Download it from its Nexus page, then browse to the file.",["Un mod aparte. Descárgalo de su página de Nexus y busca el archivo.","Um mod separado. Baixe na página do Nexus e selecione o arquivo.","Un mod à part. Téléchargez-le sur sa page Nexus, puis choisissez le fichier.","Eine eigene Mod. Von der Nexus-Seite laden, dann die Datei auswählen.","別のMODです。Nexusのページからダウンロードし、ファイルを選んでください。","独立的模组。请从其 Nexus 页面下载，然后选择文件。"]),
("It loads a DLL into the game. Skip it if you don't want one.",["Carga una DLL en el juego. Omítelo si no la quieres.","Carrega uma DLL no jogo. Deixe de lado se não quiser.","Il charge une DLL dans le jeu. Passez-le si vous n'en voulez pas.","Sie lädt eine DLL ins Spiel. Lass sie weg, wenn du keine willst.","ゲームにDLLを読み込みます。不要なら使わないでください。","它会向游戏加载 DLL。不需要就不要安装。"]),
("Open its Nexus page",["Abrir su página de Nexus","Abrir a página no Nexus","Ouvrir sa page Nexus","Nexus-Seite öffnen","Nexusのページを開く","打开其 Nexus 页面"]),
("Browse",["Buscar","Procurar","Parcourir","Durchsuchen","参照","浏览"]),("Remove",["Quitar","Remover","Retirer","Entfernen","削除","移除"]),
("Changed outside VHO",["Cambiado fuera de VHO","Alterado fora do VHO","Modifié hors de VHO","Außerhalb von VHO geändert","VHOの外で変更されています","已在 VHO 之外更改"]),
("Another version.dll is in the game folder",["Hay otro version.dll en la carpeta del juego","Há outro version.dll na pasta do jogo","Un autre version.dll est dans le dossier du jeu","Eine andere version.dll liegt im Spielordner","ゲームフォルダーに別のversion.dllがあります","游戏文件夹中已有其他 version.dll"]),
("That isn't the Fast Startup file from Nexus.",["Ese no es el archivo de Fast Startup de Nexus.","Esse não é o arquivo do Fast Startup do Nexus.","Ce n’est pas le fichier Fast Startup de Nexus.","Das ist nicht die Fast-Startup-Datei von Nexus.","NexusのFast Startupのファイルではありません。","这不是来自 Nexus 的 Fast Startup 文件。"]),
("Another mod already uses version.dll. VHO left it alone.",["Otro mod ya usa version.dll. VHO no lo tocó.","Outro mod já usa version.dll. O VHO não mexeu nele.","Un autre mod utilise déjà version.dll. VHO n’y a pas touché.","Eine andere Mod nutzt bereits version.dll. VHO hat sie nicht angerührt.","別のMODがversion.dllを使用しています。VHOは変更していません。","其他模组已在使用 version.dll。VHO 未作更改。"]),
("Fast Startup is in.",["Fast Startup está instalado.","Fast Startup instalado.","Fast Startup est installé.","Fast Startup ist installiert.","Fast Startupを入れました。","Fast Startup 已安装。"]),
("Fast Startup is out.",["Fast Startup se quitó.","Fast Startup removido.","Fast Startup est retiré.","Fast Startup ist entfernt.","Fast Startupを外しました。","Fast Startup 已移除。"])]
import re
for e in('Light','Full'):
    p=Path(sys.argv[1])/(e+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw[:4000] else '\n'; s=raw.replace('\r\n','\n'); assert 'VHO_Fast81' not in s
    def rep(a,b,k=1):
        global s; assert s.count(a)==k,(e,s.count(a),a[:120]); s=s.replace(a,b)
    i=s.index('	private static void BeginCurrentWrite(string rel, string fingerprint)\n'); s=s[:i]+CODE+s[i:]
    rep('			string text = ApplyValidated(Packages(want));\n','			if (want.Count == 0) RemoveFast81();\n			string text = ApplyValidated(Packages(want));\n')
    rep('		AddRow(Left(SearchRow81()));\n','		AddRow(Left(FastRow81()));\n		AddRow(Left(SearchRow81()));\n')
    rep('		foreach (Action sync in Sync81.ToArray()) sync();\n','		foreach (Action sync in Sync81.ToArray()) sync();\n		ShowFast81?.Invoke();\n')
    rep('		string tint74 = Arg(args, "--tint");\n','		string fast81 = Arg(args, "--fast-startup"); // a file, or off\n		if (fast81 == "off") RemoveFast81(); else if (fast81 != null) InstallFast81(fast81);\n		string tint74 = Arg(args, "--tint");\n')
    k=s.index('			{ "Tint strength", new string[6]'); have=set(re.findall(r'\{ "([^"\n]+)", new string\[6\]',s)); print(e,'already there',[a for a,_ in W if a in have])
    for a_,v in W:
        if a_ not in have: s=s[:k]+'			{ "%s", new string[6] { %s } }, // VHO_FastWords81\n'%(a_,', '.join('"%s"'%x for x in v))+s[k:]
    p.write_bytes(s.replace('\n',nl).encode('utf-8'))
print('fast81: ok')
