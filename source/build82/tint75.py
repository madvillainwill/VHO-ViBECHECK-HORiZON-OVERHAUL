"""Tint strength slider (Will, 28 Dec: "create a slider and test it works to control how dark the tint is ... dial it back about 15% to start").
One slider for smoked tails and smoked front lights: 40, 55, 70, 85 (new default) or 100 (the look of build 73).
The lighter files come from badge-work/levels75.json (made by badge-work/levels.py); each has its own recorded hash, so every stop is
verified like any other car file. A file installed at another stop reads UPDATE READY and Apply rewrites it.
Run after cars.py. Running it again replaces the list and changes nothing else.   tint.py [folder with the two .cs files]"""
import json,re,base64,gzip,struct,io,sys,os
from pathlib import Path
H=Path(__file__).resolve().parent; SRC=Path(sys.argv[1]) if len(sys.argv)>1 else H.parent/'src'; B=Path(os.environ.get('VHO_BADGE') or H/'badge75')
J=json.load(open(B/'levels75.json')); LV=J['levels']; assert LV==[40,55,70,85] and J['default']==85; F=J['files']; N=len(F)
o=io.BytesIO(); I=lambda n:o.write(struct.pack('<i',n))
def T(s):
    b=s.encode('utf-8'); n=len(b)
    while n>127: o.write(bytes([n&127|128])); n>>=7
    o.write(bytes([n])+b)
I(N)
for f in F:
    T(f['id']); T(f['member']); o.write(bytes.fromhex(f['full'])); I(len(f['at'])); tot=0
    for at,k in f['at']: I(at); o.write(bytes([k])); tot+=k
    for p in LV:
        h,x=f['lv'][str(p)]; x=bytes.fromhex(x); assert len(x)==tot; o.write(bytes.fromhex(h)+x)
blob=base64.b64encode(gzip.compress(o.getvalue(),9,mtime=0)).decode()
def one(s,a,b,n=1):
    assert s.count(a)==n,(s.count(a),a[:100]); return s.replace(a,b)
CLASS='''		internal readonly string Full74; // VHO_Tint74: the file at full strength

		internal string[] Level74; // the file's hash at each lighter strength; null when the file has no tint

		internal int[] LevelAt74;

		internal int[] LevelLen74;

		internal byte[][] LevelData74;

		internal string Output => (Level74 == null || PendingTint74 >= Level74.Length) ? Full74 : Level74[PendingTint74];
'''
TINTED='''		private byte[] Tinted74(byte[] full)
		{
			if (Level74 == null || PendingTint74 >= Level74.Length)
			{
				return full;
			}
			byte[] data = LevelData74[PendingTint74];
			int p = 0;
			for (int i = 0; i < LevelAt74.Length; i++)
			{
				if (LevelAt74[i] < 0 || LevelAt74[i] > full.Length - LevelLen74[i])
				{
					throw new InvalidDataException("Invalid tint edit. " + Member);
				}
				Buffer.BlockCopy(data, p, full, LevelAt74[i], LevelLen74[i]);
				p += LevelLen74[i];
			}
			return full;
		}

'''
CODE='''	// VHO_Tint74: how dark the smoked tails and front lights are. Stops in TintStops74; 3 (85%) is the default, 4 (100%) is the list as it is.
	private static readonly int[] TintStops74 = new int[5] { 40, 55, 70, 85, 100 };

	private static int PendingTint74 = 3;

	private static int SavedTint74 = 3;

	private static Slider TintSlider74;

	private static System.Windows.Threading.DispatcherTimer TintTimer74;

	private static void LoadTint74()
	{
		using MemoryStream stream = new MemoryStream(Convert.FromBase64String("@BLOB@"));
		using GZipStream gz = new GZipStream(stream, CompressionMode.Decompress);
		using BinaryReader r = new BinaryReader(gz, Encoding.UTF8);
		int n = r.ReadInt32();
		if (n != @N@)
		{
			throw new InvalidDataException("Tint list length mismatch.");
		}
		while (n-- > 0)
		{
			string id = r.ReadString();
			string member = r.ReadString();
			string full = BitConverter.ToString(r.ReadBytes(32)).Replace("-", "");
			Vehicle v = Vehicles[id];
			VehicleFile f = v.Files["mediapc/cars/" + v.Car + "/" + member];
			if (f.Full74 != full || f.Level74 != null)
			{
				throw new InvalidDataException("Tint list mismatch. " + id);
			}
			int k = r.ReadInt32();
			int total = 0;
			f.LevelAt74 = new int[k];
			f.LevelLen74 = new int[k];
			for (int i = 0; i < k; i++)
			{
				f.LevelAt74[i] = r.ReadInt32();
				total += (f.LevelLen74[i] = r.ReadByte());
			}
			string[] hash = new string[4];
			f.LevelData74 = new byte[4][];
			for (int j = 0; j < 4; j++)
			{
				hash[j] = BitConverter.ToString(r.ReadBytes(32)).Replace("-", "");
				f.LevelData74[j] = r.ReadBytes(total);
				if (f.LevelData74[j].Length != total)
				{
					throw new InvalidDataException("Tint list cut short.");
				}
			}
			f.Level74 = hash;
		}
		if (gz.ReadByte() != -1)
		{
			throw new InvalidDataException("Unexpected tint data.");
		}
	}

	private static void ReadTint74()
	{
		SavedTint74 = 3;
		if (State.TryGetValue("cfg|tint74", out var value) && int.TryParse(value, out var pct) && Array.IndexOf(TintStops74, pct) >= 0)
		{
			SavedTint74 = Array.IndexOf(TintStops74, pct);
		}
		PendingTint74 = SavedTint74;
		ShowTint74();
	}

	private static void ShowTint74()
	{
		if (TintSlider74 == null || (int)Math.Round(TintSlider74.Value) == PendingTint74)
		{
			return;
		}
		bool selecting = Selecting;
		Selecting = true;
		try
		{
			TintSlider74.Value = PendingTint74;
		}
		finally
		{
			Selecting = selecting;
		}
	}

	private static void RefreshTint74()
	{
		foreach (Mod m in Mods.Where((Mod x) => x.IsVehicle && Vehicles[x.Id].Files.Values.Any((VehicleFile f) => f.Level74 != null)))
		{
			string text = Status(m);
			StateKeys[m.Id] = text;
			ShowStateWord(m, text);
		}
		ReadCars();
		UpdateButton();
	}

	private static Border TintRow74()
	{
		Border row = new Border();
		row.Tag = "QOL";
		StackPanel stack = new StackPanel();
		Border card = new Border();
		card.Child = stack;
		card.Background = Brush("#B0000000");
		card.BorderBrush = Brush("#000000");
		card.BorderThickness = new Thickness(1);
		card.Padding = new Thickness(12.0, 10.0, 12.0, 10.0);
		row.Child = card;
		DockPanel head = new DockPanel();
		TextBlock number = new TextBlock
		{
			FontSize = 15.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = Brush("#68EFDE"),
			TextAlignment = TextAlignment.Right,
			Width = 60.0
		};
		DockPanel.SetDock(number, Dock.Right);
		head.Children.Add(number);
		TextBlock title = Words2("Tint strength", 16.0, "#F4F1FF");
		title.FontWeight = FontWeights.SemiBold;
		head.Children.Add(title);
		stack.Children.Add(head);
		TextBlock note = Words2("How dark the smoked tails and front lights are. Lower is lighter.", 13.5, "#BEB3DB");
		note.Margin = new Thickness(0.0, 2.0, 0.0, 5.0);
		stack.Children.Add(note);
		Slider slider = new Slider
		{
			Style = (Style)W.FindResource("Fader"),
			Minimum = 0.0,
			Maximum = 4.0,
			SmallChange = 1.0,
			LargeChange = 1.0,
			TickFrequency = 1.0,
			IsSnapToTickEnabled = true,
			IsMoveToPointEnabled = true,
			Value = PendingTint74
		};
		UiText(delegate
		{
			AutomationProperties.SetName(slider, T("Tint strength"));
		});
		number.Text = TintStops74[PendingTint74] + "%";
		TintTimer74 = new System.Windows.Threading.DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(250.0)
		};
		TintTimer74.Tick += delegate
		{
			TintTimer74.Stop();
			RefreshTint74();
		};
		slider.ValueChanged += delegate
		{
			int v = Math.Max(0, Math.Min(4, (int)Math.Round(slider.Value)));
			number.Text = TintStops74[v] + "%";
			if (!Selecting && v != PendingTint74)
			{
				PendingTint74 = v;
				TintTimer74.Stop();
				TintTimer74.Start();
			}
		};
		TintSlider74 = slider;
		stack.Children.Add(slider);
		return row;
	}

'''
TR=[('Tint strength',['Intensidad del tinte','Intensidade do fumê','Intensité de la teinte','Tönungsstärke','スモークの濃さ','熏黑程度']),
    ('How dark the smoked tails and front lights are. Lower is lighter.',['Qué tan oscuros se ven los pilotos y faros ahumados. Más bajo es más claro.','O quanto as lanternas e os faróis fumê escurecem. Menor é mais claro.','Règle l’assombrissement des feux et phares fumés. Plus bas, c’est plus clair.','Wie dunkel getönte Rückleuchten und Scheinwerfer sind. Niedriger ist heller.','スモークテールとヘッドライトの暗さ。低いほど明るくなります。','熏黑尾灯和前灯的深浅。数值越低越浅。'])]
for ed in('Full','Light'):
    p=SRC/(ed+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw else '\n'; s=raw.replace('\r\n','\n')
    code=CODE.replace('@BLOB@',blob).replace('@N@',str(N))
    if 'VHO_Tint74' in s:
        a=s.index('	// VHO_Tint74: how dark'); b=s.index('	private static Border TintRow74()',a); b=s.index('\n	}\n\n',b)+5; s=s[:a]+code+s[b:]
    else:
        s=one(s,'		internal readonly string Output;\n',CLASS)
        s=one(s,'			Input = input;\n			Output = output;\n','			Input = input;\n			Full74 = output;\n')
        s=one(s,'		internal bool RecognizesOutput(string hash)\n		{\n','		internal bool RecognizesOutput(string hash)\n		{\n			if (string.Equals(hash, Full74, StringComparison.OrdinalIgnoreCase) || (Level74 != null && Level74.Any((string v) => string.Equals(hash, v, StringComparison.OrdinalIgnoreCase))))\n			{\n				return true;\n			}\n')
        s=one(s,'			return VerifyOutput(memoryStream.ToArray());\n','			return VerifyOutput(Tinted74(memoryStream.ToArray()));\n')
        s=one(s,'		private byte[] VerifyOutput(byte[] output)\n',TINTED+'		private byte[] VerifyOutput(byte[] output)\n')
        s=one(s,'	private static void ReadFade()\n',code+'	private static void ReadFade()\n')
        s=one(s,'		PendingFade = SavedFade;\n		SelectFade(SavedFade);\n','		PendingFade = SavedFade;\n		ReadTint74();\n		SelectFade(SavedFade);\n')
        s=one(s,'	private static void ReadStates(bool resetChecks)\n	{\n','	private static void ReadStates(bool resetChecks)\n	{\n		if (resetChecks)\n		{\n			PendingTint74 = SavedTint74; // before the car states are read\n			ShowTint74();\n		}\n')
        s=one(s,'		SavedFade = PendingFade;\n		if (flag2)\n','		SavedFade = PendingFade;\n		if (PendingTint74 == 3)\n		{\n			State.Remove("cfg|tint74");\n		}\n		else\n		{\n			State["cfg|tint74"] = TintStops74[PendingTint74].ToString();\n		}\n		SavedTint74 = PendingTint74;\n		if (flag2)\n')
        s=one(s,'	private static void TestPicks(string[] args)\n	{\n','	private static void TestPicks(string[] args)\n	{\n		string tint74 = Arg(args, "--tint");\n		if (tint74 != null)\n		{\n			int stop74;\n			if (!int.TryParse(tint74, out stop74) || Array.IndexOf(TintStops74, stop74) < 0)\n			{\n				throw new InvalidDataException("Use --tint 40, 55, 70, 85 or 100.");\n			}\n			PendingTint74 = Array.IndexOf(TintStops74, stop74);\n		}\n')
        s=one(s,'		Vehicles = Definitions61().ToDictionary((Vehicle v) => v.Id);\n','		Vehicles = Definitions61().ToDictionary((Vehicle v) => v.Id);\n		LoadTint74();\n')
        s=one(s,'		AddRow(EnhancedRow56("lights"));\n','		AddRow(EnhancedRow56("lights"));\n		AddRow(TintRow74());\n')
    Bq=''.join('			{ "%s", new string[6] { %s } }, // VHO_TintWords74\n'%(k,', '.join('"%s"'%q for q in v)) for k,v in TR)
    s=''.join(q for q in s.splitlines(True) if not q.endswith('// VHO_TintWords74\n')); a='			{\n				"Smoked front lights",\n'; s=one(s,a,Bq+a)
    p.write_bytes(s.replace('\n',nl).encode('utf-8')); print(ed,'tint files',N,'list',len(blob)>>10,'KB')
