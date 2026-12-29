"""Badge styles, gold badges, the painted panel and exhaust pipe sizes.   item_look80.py <src> <res>"""
import sys,json,gzip,io,struct,base64
from pathlib import Path
H=Path(__file__).resolve().parent.parent; res=Path(sys.argv[2]); X=json.load(open(H/'badge75'/'badges80s.json')); import re
slug=lambda c:re.sub('[^a-z0-9]','',c.lower()); old={v['car']:v['id'] for v in json.load(open(H/'badge75'/'catalog73.json'))}
o=io.BytesIO(); I=lambda n:o.write(struct.pack('<i',n))
def T(s): b=s.encode(); assert len(b)<128*128; o.write(bytes([len(b)&127|128,len(b)>>7]) if len(b)>127 else bytes([len(b)])); o.write(b)
F=[(old.get(c) or 'badge61'+slug(c),f) for c,L in X for f in L]
F+=[('trim80'+slug(c),dict(member=f['member'],full=f['trim'],st=0,model=[],all=[],look={8:[f['out'],f['len'],0,f['edits']]})) for c,f in json.load(open(H/'badge75'/'noir80.json'))]
F+=[('pipe80'+slug(c),dict(member=f['member'],full=f['h'][0],st=0,model=[],all=[],look={17:[f['h'][1],f['len'],0,0],**{int(k):v for k,v in f['fin'].items()}},pipe=f)) for c,L in json.load(open(H/'badge75'/'pipes80.json')) for f in L]   # 16+size+3*finish, see cars81.py
F+=[('lamp81'+slug(x[0]),dict(member=f['member'],full=f['out'],st=0,model=[],all=[],look=f['looks'])) for x in json.load(open(H/'badge75'/'cars80.json')) for f in x[2]['lamp']]
XC=json.load(open(H/'badge75'/'cars80.json')); NN,NP=[sum(bool(x[2].get(k)) for x in XC) for k in('noir','pipe')]; I(len(F))
for i,f in F:
    T(i); T(f['member']); o.write(bytes.fromhex(f['full'])+bytes([f['st']]))
    for k in('model','all'):
        I(len(f[k]))
        for a,n in f[k]: I(a); I(n)
    o.write(bytes([len(f['look'])]))
    for k,(h,n,run,E) in f['look'].items():
        o.write(bytes([int(k)])+bytes.fromhex(h)); I(n); o.write(bytes([run,2 if isinstance(E,list) else E]))
        if isinstance(E,list):
            I(len(E))
            for a,c,w in E: w=base64.b64decode(w); I(a); I(c); I(len(w)); o.write(w)
    q=f.get('pipe'); o.write(bytes([1 if q else 0]))
    if q:
        I(q['at']); I(q['np']); I(len(q['groups']))
        for cx,cy,s,R in q['groups']:
            I(cx); I(cy); I(s); I(len(R))
            for a,n in R: I(a); I(n)
        for z in(0,1):
            I(q['shrink'][z][0]); I(q['shrink'][z][1]); I(len(q['scale'][z]))
            for a,w in q['scale'][z]: I(a); o.write(bytes.fromhex(w))
raw=o.getvalue(); (res/'badges80.bin').write_bytes(gzip.compress(raw,9,mtime=0)); N=len(F)
tsv=res/'new-resources.tsv'; t=tsv.read_bytes().decode('utf-8'); q='\r\n' if '\r\n' in t else '\n'
if 'vho:badges80' not in t: tsv.write_bytes((t.rstrip('\r\n')+q+'badges80.bin\tvho:badges80'+q).encode('utf-8'))
FIELDS='''		internal sealed class Look80 // VHO_Look80: one other look of a badge file
		{
			internal string Hash;

			internal int Length;

			internal int Runs; // triangles taken out first: 0 none, 1 the model's name, 2 every badge

			internal MaterialEdit[] Own; // null: the usual edits; empty: none
		}

		internal Dictionary<int, Look80> Looks80; // by look (1 to 3), plus 4 in gold; null when the file has no badges

		internal int[][] Runs80; // offset and number of indices, in pairs

		internal int IndexSize80;

		internal Look80 Now80
		{
			get
			{
				Look80 look = null;
				if (Looks80 == null)
				{
					return null;
				}
				if (Pipes80 != null)
				{
					return (PendingPipe80 == 1) ? Looks80[17] : null;
				}
				if (Looks80.TryGetValue(8, out look)) // a trim file: this is its full black look
				{
					return PendingNoir80 ? look : null;
				}
				if ((PendingGold80 && Looks80.TryGetValue((PendingBadge80 == 2) ? 5 : (PendingBadge80 + 4), out look)))
				{
					return look;
				}
				Looks80.TryGetValue(PendingBadge80, out look);
				return look;
			}
		}

		internal int[] Pipes80; // exhaust: where the points start and how many there are

		internal int[][] Tips80; // centre x and y, share of the growth in tenths, then runs of points

		internal int[][] Shrink80; // for each size: thousandths left of x and y

		internal KeyValuePair<int, byte[]>[][] Scale80;

		private byte[] Grow80(byte[] file)
		{
			int size = (PendingPipe80 == 1) ? 1 : 0;
			int grow = PipeSizes80[size] - 1000;
			int at = Pipes80[0];
			int count = Pipes80[1];
			if (at < 0 || count < 1 || (long)at + 8L * count > file.Length)
			{
				throw new InvalidDataException("Invalid exhaust edit. " + Member);
			}
			int[] points = new int[2 * count];
			for (int i = 0; i < count; i++)
			{
				points[2 * i] = BitConverter.ToInt16(file, at + 8 * i);
				points[2 * i + 1] = BitConverter.ToInt16(file, at + 8 * i + 2);
			}
			foreach (int[] tip in Tips80)
			{
				int k = 1000 + grow * tip[2] / 10;
				for (int r = 3; r < tip.Length; r += 2)
				{
					for (int i = tip[r]; i < tip[r] + tip[r + 1]; i++)
					{
						for (int j = 0; j < 2; j++)
						{
							points[2 * i + j] = tip[j] + (points[2 * i + j] - tip[j]) * k / 1000;
						}
					}
				}
			}
			for (int i = 0; i < 2 * count; i++)
			{
				Buffer.BlockCopy(BitConverter.GetBytes(checked((short)(points[i] * Shrink80[size][i & 1] / 1000))), 0, file, at + 8 * (i >> 1) + 2 * (i & 1), 2);
			}
			foreach (KeyValuePair<int, byte[]> edit in Scale80[size])
			{
				Buffer.BlockCopy(edit.Value, 0, file, edit.Key, 4);
			}
			return file;
		}

		private byte[] Without80(byte[] stock, int which)
		{
			if (which == 0)
			{
				return stock;
			}
			int[] runs = Runs80[which - 1];
			for (int i = 0; i < runs.Length; i += 2)
			{
				int at = runs[i];
				int count = runs[i + 1];
				if (at < 0 || count < 3 || (long)at + (long)count * IndexSize80 > stock.Length)
				{
					throw new InvalidDataException("Invalid badge edit. " + Member);
				}
				for (int j = 1; j < count; j++)
				{
					Buffer.BlockCopy(stock, at, stock, at + j * IndexSize80, IndexSize80);
				}
			}
			return stock;
		}

'''
CODE='''	// VHO_Look80: how the badges look. 0 black (default), 1 black and only the maker's logo, 2 factory look and only the maker's logo, 3 no badges.
	private static readonly string[] BadgeNames80 = new string[4] { "black", "maker", "factory", "none" };

	private const string GoldCar80 = "badge61nisskylinegtsr87";

	private static int PendingBadge80;

	private static int SavedBadge80;

	private static int UndoBadge80;

	private static bool PendingGold80;

	private static bool SavedGold80;

	private static bool UndoGold80;

	private static readonly RadioButton[] BadgeChoices80 = new RadioButton[4];

	private static bool PendingNoir80; // full black interior: on when its cars are ticked, see ReadCars and ApplyValidated

	private static readonly int[] PipeSizes80 = new int[2] { 1250, 1500 };

	private static int PendingPipe80; // 0 big (default), 1 huge

	private static int SavedPipe80;

	private static int UndoPipe80;

	private static readonly RadioButton[] PipeChoices80 = new RadioButton[2];

	private static bool Noir80(string id)
	{
		return id.StartsWith("noir80", StringComparison.Ordinal);
	}

	private static bool NoirSaved80()
	{
		return Vehicles.Values.Any((Vehicle v) => Noir80(v.Id) && v.Owned);
	}

	private static void LoadLook80()
	{
		using MemoryStream stream = new MemoryStream(Data80("vho:badges80"));
		using GZipStream gz = new GZipStream(stream, CompressionMode.Decompress);
		using BinaryReader r = new BinaryReader(gz, Encoding.UTF8);
		int n = r.ReadInt32();
		if (n != @N@)
		{
			throw new InvalidDataException("Badge list length mismatch.");
		}
		while (n-- > 0)
		{
			string id = r.ReadString();
			string member = r.ReadString();
			string full = BitConverter.ToString(r.ReadBytes(32)).Replace("-", "");
			Vehicle v = Vehicles[id];
			VehicleFile f = v.Files["mediapc/cars/" + v.Car + "/" + member];
			if (f.Full74 != full || f.Looks80 != null || f.Level74 != null)
			{
				throw new InvalidDataException("Badge list mismatch. " + id);
			}
			f.IndexSize80 = r.ReadByte();
			f.Runs80 = new int[2][];
			for (int i = 0; i < 2; i++)
			{
				f.Runs80[i] = new int[2 * r.ReadInt32()];
				for (int j = 0; j < f.Runs80[i].Length; j++)
				{
					f.Runs80[i][j] = r.ReadInt32();
				}
			}
			Dictionary<int, VehicleFile.Look80> looks = new Dictionary<int, VehicleFile.Look80>();
			for (int k = r.ReadByte(); k > 0; k--)
			{
				int key = r.ReadByte();
				VehicleFile.Look80 look = new VehicleFile.Look80();
				look.Hash = BitConverter.ToString(r.ReadBytes(32)).Replace("-", "");
				look.Length = r.ReadInt32();
				look.Runs = r.ReadByte();
				int edits = r.ReadByte();
				if (edits > 2)
				{
					throw new InvalidDataException("Unexpected badge data.");
				}
				if (edits != 1)
				{
					look.Own = new MaterialEdit[(edits == 2) ? r.ReadInt32() : 0];
					for (int i = 0; i < look.Own.Length; i++)
					{
						int at = r.ReadInt32();
						int remove = r.ReadInt32();
						look.Own[i] = new MaterialEdit(at, remove, r.ReadBytes(r.ReadInt32()));
					}
				}
				looks.Add(key, look);
			}
			f.Looks80 = looks;
			if (r.ReadByte() == 0)
			{
				continue;
			}
			f.Pipes80 = new int[2] { r.ReadInt32(), r.ReadInt32() };
			f.Tips80 = new int[r.ReadInt32()][];
			for (int i = 0; i < f.Tips80.Length; i++)
			{
				int x = r.ReadInt32();
				int y = r.ReadInt32();
				int share = r.ReadInt32();
				int[] tip = new int[3 + 2 * r.ReadInt32()];
				tip[0] = x;
				tip[1] = y;
				tip[2] = share;
				for (int j = 3; j < tip.Length; j++)
				{
					tip[j] = r.ReadInt32();
				}
				f.Tips80[i] = tip;
			}
			f.Shrink80 = new int[2][];
			f.Scale80 = new KeyValuePair<int, byte[]>[2][];
			for (int i = 0; i < 2; i++)
			{
				f.Shrink80[i] = new int[2] { r.ReadInt32(), r.ReadInt32() };
				f.Scale80[i] = new KeyValuePair<int, byte[]>[r.ReadInt32()];
				for (int j = 0; j < f.Scale80[i].Length; j++)
				{
					int at = r.ReadInt32();
					f.Scale80[i][j] = new KeyValuePair<int, byte[]>(at, r.ReadBytes(4));
				}
			}
		}
		if (gz.ReadByte() != -1)
		{
			throw new InvalidDataException("Unexpected badge data.");
		}
	}

	private static void ReadLook80()
	{
		SavedBadge80 = State.TryGetValue("cfg|badge80", out var value) ? Math.Max(0, Array.IndexOf(BadgeNames80, value)) : 0;
		SavedGold80 = State.TryGetValue("cfg|gold80", out value) && value == "1";
		PendingBadge80 = SavedBadge80;
		PendingGold80 = SavedGold80;
		SavedPipe80 = (State.TryGetValue("cfg|pipe80", out value) && value == "huge") ? 1 : 0;
		PendingPipe80 = SavedPipe80;
		PendingNoir80 = NoirSaved80();
		ShowLook80();
	}

	private static void SaveLook80()
	{
		if (PendingBadge80 == 0) State.Remove("cfg|badge80"); else State["cfg|badge80"] = BadgeNames80[PendingBadge80];
		if (PendingGold80) State["cfg|gold80"] = "1"; else State.Remove("cfg|gold80");
		if (PendingPipe80 == 1) State["cfg|pipe80"] = "huge"; else State.Remove("cfg|pipe80");
		SavedBadge80 = PendingBadge80;
		SavedGold80 = PendingGold80;
		SavedPipe80 = PendingPipe80;
	}

	private static void ShowLook80()
	{
		if (BadgeChoices80[0] == null || PipeChoices80[0] == null)
		{
			return;
		}
		bool selecting = Selecting;
		Selecting = true;
		try
		{
			BadgeChoices80[PendingBadge80].IsChecked = true;
			PipeChoices80[PendingPipe80].IsChecked = true;
		}
		finally
		{
			Selecting = selecting;
		}
	}

	private static void RefreshLook80()
	{
		MarkLook80();
		ReadCars();
		UpdateButton();
	}

	private static void MarkLook80()
	{
		// the look only decides whether an installed car is up to date, and the record knows that
		foreach (Mod m in Mods.Where((Mod x) => x.IsVehicle && Vehicles[x.Id].Files.Values.Any((VehicleFile f) => f.Looks80 != null)))
		{
			if (!StateKeys.TryGetValue(m.Id, out var known) || (known != "INSTALLED" && known != "UPDATE READY"))
			{
				continue;
			}
			string text = Vehicles[m.Id].Files.Any((KeyValuePair<string, VehicleFile> f) => !State.TryGetValue(f.Key, out var had) || had != f.Value.Output) ? "UPDATE READY" : "INSTALLED";
			if (text == known)
			{
				continue;
			}
			StateKeys[m.Id] = text;
			ShowStateWord(m, text);
		}
	}

	private static void PickGold80(bool on)
	{
		if (Selecting)
		{
			return;
		}
		Selecting = true;
		try
		{
			PendingGold80 = false;
			bool rest = CarsIn("badges").Where((Vehicle v) => v.Id != GoldCar80).All((Vehicle v) => Checks[v.Id].IsChecked == true); // with the others: black again
			PendingGold80 = on;
			Checks[GoldCar80].IsChecked = on || rest;
		}
		finally
		{
			Selecting = false;
		}
		RefreshLook80();
	}

	private static Border LookRow80()
	{
		Border row = new Border();
		row.Tag = "QOL";
		StackPanel stack = new StackPanel();
		Border card = new Border();
		card.Child = stack;
		card.Background = Brush("#B0000000");
		card.BorderBrush = Brush("#000000");
		card.BorderThickness = new Thickness(1);
		card.Padding = new Thickness(12.0, 10.0, 12.0, 6.0);
		row.Child = card;
		TextBlock title = Words2("Badge style", 16.0, "#F4F1FF");
		title.FontWeight = FontWeights.SemiBold;
		title.Margin = new Thickness(0.0, 0.0, 0.0, 7.0);
		stack.Children.Add(title);
		string[] names = new string[4] { "All badges in black", "Maker's logo only, in black", "Maker's logo only, factory look", "No badges" };
		string[] notes = new string[4] { "Every badge stays on the car.", "Model names and trim badges come off.", "Model names and trim badges come off.", "Every badge comes off, front and back." };
		for (int i = 0; i < 4; i++)
		{
			int look = i;
			RadioButton choice = Choice("badge80", names[i], notes[i], translate: true);
			BadgeChoices80[i] = choice;
			TextBlock[] lines = ((StackPanel)choice.Content).Children.OfType<TextBlock>().ToArray();
			UiText(delegate
			{
				lines[0].Text = T(names[look]);
				lines[1].Text = T(notes[look]);
				AutomationProperties.SetName(choice, lines[0].Text + ". " + lines[1].Text);
			});
			choice.Checked += delegate
			{
				if (Selecting || PendingBadge80 == look)
				{
					return;
				}
				PendingBadge80 = look;
				if (!Applying && !Loading72)
				{
					if (CarsIn("badges").All((Vehicle v) => Checks[v.Id].IsChecked != true))
					{
						PickCars("badges", on: true); // picking a style means wanting it
					}
					RefreshLook80();
				}
			};
			stack.Children.Add(choice);
		}
		BadgeChoices80[PendingBadge80].IsChecked = true;
		return row;
	}

	private static Border PipeRow80()
	{
		Border row = new Border();
		row.Tag = "QOL";
		StackPanel stack = new StackPanel();
		Border card = new Border();
		card.Child = stack;
		card.Background = Brush("#B0000000");
		card.BorderBrush = Brush("#000000");
		card.BorderThickness = new Thickness(1);
		card.Padding = new Thickness(12.0, 10.0, 12.0, 6.0);
		row.Child = card;
		TextBlock title = Words2("Exhaust pipe size", 16.0, "#F4F1FF");
		title.FontWeight = FontWeights.SemiBold;
		title.Margin = new Thickness(0.0, 0.0, 0.0, 7.0);
		stack.Children.Add(title);
		string[] names = new string[2] { "Big", "Huge" };
		string[] notes = new string[2] { "A quarter wider than stock.", "Half as wide again as stock." };
		for (int i = 0; i < 2; i++)
		{
			int size = i;
			RadioButton choice = Choice("pipe80", names[i], notes[i], translate: true);
			PipeChoices80[i] = choice;
			TextBlock[] lines = ((StackPanel)choice.Content).Children.OfType<TextBlock>().ToArray();
			UiText(delegate
			{
				lines[0].Text = T(names[size]);
				lines[1].Text = T(notes[size]);
				AutomationProperties.SetName(choice, lines[0].Text + ". " + lines[1].Text);
			});
			choice.Checked += delegate
			{
				if (Selecting || PendingPipe80 == size)
				{
					return;
				}
				PendingPipe80 = size;
				if (!Applying && !Loading72)
				{
					if (CarsIn("pipes").All((Vehicle v) => Checks[v.Id].IsChecked != true))
					{
						PickCars("pipes", on: true);
					}
					RefreshLook80();
				}
			};
			stack.Children.Add(choice);
		}
		PipeChoices80[PendingPipe80].IsChecked = true;
		return row;
	}

'''.replace('@N@',str(N))
def words(k,v): return '			{ "%s", new string[6] { %s } }, // VHO_LookWords80\n'%(k,', '.join('"%s"'%x for x in v))
W=[("Badges",["Emblemas","Emblemas","Logos","Embleme","エンブレム","车标"]),
("Full black interior",["Interior todo negro","Interior todo preto","Intérieur tout noir","Komplett schwarzer Innenraum","フルブラックインテリア","全黑内饰"]),
("Seats, doors, dash, carpet and steering wheel. %d cars."%NN,["Asientos, puertas, tablero, alfombra y volante. %d autos."%NN,"Bancos, portas, painel, carpete e volante. %d carros."%NN,"Sièges, portes, tableau de bord, moquette et volant. %d voitures."%NN,"Sitze, Türen, Armaturen, Teppich und Lenkrad. %d Autos."%NN,"シート、ドア、ダッシュ、カーペット、ステアリング。%d台。"%NN,"座椅、车门、仪表台、地毯和方向盘。%d款。"%NN]),
("Bigger exhaust pipes",["Escapes más grandes","Escapamentos maiores","Sorties d’échappement élargies","Größere Endrohre","大きいマフラー","加大排气管"]),
("%d cars."%NP,["%d autos."%NP,"%d carros."%NP,"%d voitures."%NP,"%d Autos."%NP,"%d台。"%NP,"%d款。"%NP]),
("Exhaust pipe size",["Tamaño del escape","Tamanho do escapamento","Taille des sorties","Größe der Endrohre","マフラーのサイズ","排气管尺寸"]),
("Big",["Grandes","Grandes","Grandes","Groß","大","大"]),("Huge",["Enormes","Enormes","Énormes","Riesig","特大","特大"]),
("A quarter wider than stock.",["Un cuarto más anchos que los de serie.","Um quarto mais largos que os originais.","Un quart plus larges que l’origine.","Ein Viertel breiter als Serie.","純正より25%太い。","比原厂宽四分之一。"]),
("Half as wide again as stock.",["La mitad más anchos que los de serie.","Metade mais largos que os originais.","Moitié plus larges que l’origine.","Um die Hälfte breiter als Serie.","純正より50%太い。","比原厂宽一半。"]),
("Badge style",["Estilo de emblemas","Estilo dos emblemas","Style des logos","Stil der Embleme","エンブレムのスタイル","车标样式"]),
("All badges in black",["Todos los emblemas en negro","Todos os emblemas em preto","Tous les logos en noir","Alle Embleme in Schwarz","すべてブラック","全部黑色"]),
("Maker's logo only, in black",["Solo el logo de la marca, en negro","Só o logo da marca, em preto","Logo du constructeur seul, en noir","Nur Herstellerlogo, in Schwarz","メーカーロゴのみ、ブラック","仅保留品牌标志，黑色"]),
("Maker's logo only, factory look",["Solo el logo de la marca, original","Só o logo da marca, original","Logo du constructeur seul, d’origine","Nur Herstellerlogo, original","メーカーロゴのみ、純正色","仅保留品牌标志，原厂外观"]),
("No badges",["Sin emblemas","Sem emblemas","Aucun logo","Keine Embleme","エンブレムなし","无车标"]),
("Every badge stays on the car.",["Todos los emblemas se quedan en el auto.","Todos os emblemas ficam no carro.","Tous les logos restent sur la voiture.","Alle Embleme bleiben am Auto.","すべてのエンブレムを残します。","保留所有车标。"]),
("Model names and trim badges come off.",["Se quitan los nombres de modelo y versión.","Os nomes de modelo e versão são removidos.","Les noms de modèle et de finition sont retirés.","Modell- und Ausstattungsschriftzüge entfallen.","車種名とグレードのエンブレムを外します。","去除车型和配置标识。"]),
("Every badge comes off, front and back.",["Se quitan todos los emblemas, delante y detrás.","Todos os emblemas são removidos, na frente e atrás.","Tous les logos sont retirés, à l’avant et à l’arrière.","Alle Embleme entfallen, vorn und hinten.","前後すべてのエンブレムを外します。","去除前后所有车标。"]),
("Gold badges on the '87 Skyline GTS-R",["Emblemas dorados en el Skyline GTS-R de 1987","Emblemas dourados no Skyline GTS-R 1987","Logos dorés sur la Skyline GTS-R de 1987","Goldene Embleme am Skyline GTS-R von 1987","1987年式スカイラインGTS-Rのゴールドエンブレム","1987款 Skyline GTS-R 金色车标"]),
("Gold in place of black, on this car only.",["Dorado en lugar de negro, solo en este auto.","Dourado no lugar do preto, só neste carro.","Doré au lieu du noir, sur cette voiture seulement.","Gold statt Schwarz, nur an diesem Auto.","この車だけブラックの代わりにゴールド。","仅此车以金色代替黑色。"]),
("Painted panel instead of the plate holder",["Panel pintado en lugar del portaplacas","Painel pintado no lugar do suporte da placa","Panneau peint à la place du support de plaque","Lackierte Fläche statt Kennzeichenhalter","プレート台座をボディ色パネルに変更","以车身同色面板取代车牌座"]),
("Skyline GTS-R (1987). Vinyls reach across it.",["Skyline GTS-R (1987). Los vinilos lo cubren.","Skyline GTS-R (1987). Os vinis o cobrem.","Skyline GTS-R (1987). Les vinyles le recouvrent.","Skyline GTS-R (1987). Vinyls gehen darüber.","スカイラインGTS-R（1987）。バイナルが上に貼れます。","Skyline GTS-R（1987）。贴纸可覆盖。"])]
for e in('Light','Full'):
    p=Path(sys.argv[1])/(e+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw[:4000] else '\n'; s=raw.replace('\r\n','\n'); assert 'VHO_Look80' not in s
    def rep(a,b,n=1):
        global s; assert s.count(a)==n,(e,s.count(a),a[:110]); s=s.replace(a,b)
    # file class
    rep('			Data = Convert.FromBase64String(value);\n		}\n','			Data = Convert.FromBase64String(value);\n		}\n\n		internal MaterialEdit(int at, int remove, byte[] value)\n		{\n			At = at;\n			Remove = remove;\n			Data = value;\n		}\n')
    a='		internal string Output => (Level74 == null || PendingTint74 >= Level74.Length) ? Full74 : Level74[PendingTint74];\n'; rep(a,FIELDS+a.replace('=> (Level74','=> (Now80 != null) ? Now80.Hash : (Level74'))
    rep('string.Equals(hash, v, StringComparison.OrdinalIgnoreCase))))\n			{\n				return true;','string.Equals(hash, v, StringComparison.OrdinalIgnoreCase))) || (Looks80 != null && Looks80.Values.Any((Look80 v) => string.Equals(hash, v.Hash, StringComparison.OrdinalIgnoreCase))))\n			{\n				return true;')
    rep('			using MemoryStream memoryStream = new MemoryStream(Length);\n			int num = 0;\n			MaterialEdit[] edits = Edits;\n','			Look80 look80 = Now80;\n			if (look80 != null)\n			{\n				array = Without80(array, look80.Runs);\n			}\n			if (Pipes80 != null)\n			{\n				array = Grow80(array);\n			}\n			using MemoryStream memoryStream = new MemoryStream(Length);\n			int num = 0;\n			MaterialEdit[] edits = (look80 != null && look80.Own != null) ? look80.Own : Edits;\n')
    rep('			if (output.Length != Length || Sha(output) != Output)','			if (output.Length != ((Now80 != null) ? Now80.Length : Length) || Sha(output) != Output)')
    # settings
    rep('		SavedTint74 = PendingTint74;\n		if (flag2)','		SavedTint74 = PendingTint74;\n		SaveLook80();\n		if (flag2)')
    rep('			PendingTint74 = SavedTint74; // before the car states are read\n			ShowTint74();\n','			PendingTint74 = SavedTint74; // before the car states are read\n			ShowTint74();\n			PendingBadge80 = SavedBadge80;\n			PendingGold80 = SavedGold80;\n			PendingPipe80 = SavedPipe80;\n			PendingNoir80 = NoirSaved80();\n			ShowLook80();\n')
    rep('				PendingTint74 = UndoTint78;\n				ShowTint74();\n','				PendingTint74 = UndoTint78;\n				ShowTint74();\n				PendingBadge80 = UndoBadge80;\n				PendingGold80 = UndoGold80;\n				PendingPipe80 = UndoPipe80;\n				ShowLook80();\n')
    rep('		int tint78 = SavedTint74;\n','		int tint78 = SavedTint74;\n		int badge80 = SavedBadge80;\n		bool gold80 = SavedGold80;\n		int pipe80 = SavedPipe80;\n')
    rep('							UndoTint78 = tint78;\n','							UndoTint78 = tint78;\n							UndoBadge80 = badge80;\n							UndoGold80 = gold80;\n							UndoPipe80 = pipe80;\n')
    rep('		PendingFade = SavedFade;\n		ReadTint74();\n','		PendingFade = SavedFade;\n		ReadTint74();\n		ReadLook80();\n'); rep('		LoadTint74();\n		TireKeys','		LoadTint74();\n		LoadLook80();\n		TireKeys')
    i=s.index('	private static void ReadFade()\n'); s=s[:i]+CODE+s[i:]
    # groups
    rep('		if (v.Id.StartsWith("head74", StringComparison.Ordinal)) return group == "lights";\n','		if (v.Id.StartsWith("head74", StringComparison.Ordinal)) return group == "lights";\n		if (v.Id.StartsWith("plate80", StringComparison.Ordinal)) return group == "plates";\n		if (Noir80(v.Id)) return group == "noir";\n		if (v.Id.StartsWith("pipe80", StringComparison.Ordinal)) return group == "pipes";\n		if (v.Id == GoldCar80 && (group == "gold" || PendingGold80)) return group == "gold"; // its own box\n')
    rep('new[] { "both", "tails", "lights", "interiors", "dashboards", "chrome" }','new[] { "both", "tails", "lights", "interiors", "dashboards", "chrome", "plates", "gold", "noir", "pipes" }'); rep('choice != "lights" && choice != "interiors"','choice != "lights" && choice != "plates" && choice != "gold" && choice != "noir" && choice != "pipes" && choice != "interiors"')
    rep('		AddRow(EnhancedRow56("badges"));\n','		AddRow(EnhancedRow56("badges"));\n		AddRow(LookRow80());\n		AddRow(EnhancedRow56("gold"));\n		AddRow(EnhancedRow56("plates"));\n')
    rep('flag ? "Black badges" : key == "tails" ? "Smoked tails"','flag ? "Badges" : key == "gold" ? "Gold badges on the \'87 Skyline GTS-R" : key == "plates" ? "Painted panel instead of the plate holder" : key == "tails" ? "Smoked tails"')
    rep('Words2(flag ? "','Words2(key == "gold" ? "Gold in place of black, on this car only." : key == "plates" ? "Skyline GTS-R (1987). Vinyls reach across it." : flag ? "')
    rep('	private static void PickCars(string group, bool on)\n	{\n		if (Selecting)\n		{\n			return;\n		}\n','	private static void PickCars(string group, bool on)\n	{\n		if (Selecting)\n		{\n			return;\n		}\n		if (group == "gold")\n		{\n			PickGold80(on);\n			return;\n		}\n')
    rep('				Vehicle[] array = CarsIn(item);\n				bool flag = false;\n','				if (item == "gold" && !PendingGold80 && !SavedGold80) // the car can have black badges without this\n				{\n					CarBoxes[item].IsChecked = false;\n					CarStates[item].Text = T("Not installed");\n					CarStates[item].Foreground = Brush("#8E86A8");\n					CarNotes[item].Visibility = Visibility.Collapsed;\n					continue;\n				}\n				Vehicle[] array = CarsIn(item);\n				bool flag = false;\n')
    rep('				CarBoxes[item].IsChecked = ((num == 0) ?','				CarBoxes[item].IsChecked = ((num == 0 || (item == "gold" && !PendingGold80)) ?')
    # test switches
    rep('		string text = Arg(args, "--night-fx");\n','		string look80 = Arg(args, "--badges");\n		if (look80 != null)\n		{\n			if (Array.IndexOf(BadgeNames80, look80) < 0) throw new InvalidDataException("Use --badges black, maker, factory or none.");\n			PendingBadge80 = Array.IndexOf(BadgeNames80, look80);\n		}\n		string gold80 = Arg(args, "--gold");\n		if (gold80 != null)\n		{\n			if (gold80 != "on" && gold80 != "off") throw new InvalidDataException("Use --gold on or off.");\n			PendingGold80 = gold80 == "on";\n		}\n		string pipe80 = Arg(args, "--pipes");\n		if (pipe80 != null)\n		{\n			if (pipe80 != "big" && pipe80 != "huge") throw new InvalidDataException("Use --pipes big or huge.");\n			PendingPipe80 = (pipe80 == "huge") ? 1 : 0;\n		}\n		string text = Arg(args, "--night-fx");\n')
    rep('		AddRow(EnhancedRow56("interiors"));\n','		AddRow(EnhancedRow56("interiors"));\n		AddRow(EnhancedRow56("noir"));\n')
    rep('		AddRow(EnhancedRow56("plates"));\n','		AddRow(EnhancedRow56("plates"));\n		AddRow(EnhancedRow56("pipes"));\n		AddRow(PipeRow80());\n')
    rep('key == "gold" ? "Gold badges on','key == "noir" ? "Full black interior" : key == "pipes" ? "Bigger exhaust pipes" : key == "gold" ? "Gold badges on')
    rep('Words2(key == "gold" ?','Words2(key == "noir" ? "Seats, doors, dash, carpet and steering wheel. %d cars." : key == "pipes" ? "%d cars." : key == "gold" ?'%(NN,NP))
    rep('				Checks[vehicle.Id].IsChecked = on;\n			}\n','				Checks[vehicle.Id].IsChecked = on;\n			}\n			if ((group == "noir" && on) || (group == "interiors" && !on)) // the full black look needs the dark trim under it\n			{\n				foreach (Vehicle vehicle in CarsIn(on ? "interiors" : "noir"))\n				{\n					Checks[vehicle.Id].IsChecked = on;\n				}\n			}\n')
    rep('	private static void ReadCars()\n	{\n','	private static void ReadCars()\n	{\n		bool noir80 = CarsIn("noir").Any((Vehicle v) => Checks[v.Id].IsChecked == true);\n		if (noir80 != PendingNoir80)\n		{\n			PendingNoir80 = noir80;\n			MarkLook80();\n		}\n')
    rep('	private static string ApplyValidated(List<string> want)\n	{\n','	private static string ApplyValidated(List<string> want)\n	{\n		PendingNoir80 = want.Any(Noir80);\n')
    k=s.index('			{ "Tint strength", new string[6]'); s=s[:k]+''.join(words(a,b) for a,b in W)+s[k:]
    p.write_bytes(s.replace('\n',nl).encode('utf-8'))
print('look80:',N,'files',len(raw)>>10,'->',(res/'badges80.bin').stat().st_size>>10,'KB')
