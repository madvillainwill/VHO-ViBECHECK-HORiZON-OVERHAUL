"""Car options: one lights switch, light surrounds and bulbs, grilles, handles, wider chrome blackout, badge colors, exhaust finishes, car search.   item_cars81.py <src> <res>"""
import sys,re,json
from pathlib import Path
H=Path(__file__).resolve().parent.parent; X=json.load(open(H/'badge75'/'cars80.json')); MARK='VHO_Cars81'
n=lambda *k:sum(any(x[2].get(q) for q in k) for x in X)
NG,NH,NC,NL=n('grille'),n('handle'),n('chrome','cromo'),n('lamp')
FIELDS='''		internal string Car81; // VHO_Cars81: badge files know their car, it can have its own look
		private Look80 Badge81()
		{
			int style = PendingBadge80;
			int colour = PendingColour81;
			if (Car81 != null && CarLook81.TryGetValue(Car81, out var own))
			{
				style = own % 4;
				colour = own / 4;
			}
			else if (PendingGold80 && Looks80.TryGetValue((style == 2) ? 5 : (style + 4), out var gold))
			{
				return gold;
			}
			if (colour > 0 && style < 2 && Looks80.TryGetValue(40 + 2 * colour + style, out var look))
			{
				return look;
			}
			Looks80.TryGetValue(style, out look);
			return look;
		}
'''
CODE='''	// VHO_Cars81
	private static readonly string[] ColourNames81 = new string[4] { "black", "white", "silver", "gold" };
	private static readonly string[] FinishNames81 = new string[4] { "stock", "flat", "gloss", "titanium" };
	private static readonly string[] LampNames81 = new string[3] { "both", "surrounds", "brighter" };
	private static readonly string[] SizeNames81 = new string[3] { "big", "huge", "stock" };
	private static int PendingColour81, SavedColour81, UndoColour81;
	private static int PendingFinish81, SavedFinish81, UndoFinish81;
	private static int PendingLamp81, SavedLamp81, UndoLamp81;
	private static Dictionary<string, int> CarLook81 = new Dictionary<string, int>(); // car: style + 4 * colour
	private static Dictionary<string, int> SavedCarLook81 = new Dictionary<string, int>();
	private static Dictionary<string, int> UndoCarLook81 = new Dictionary<string, int>();
	private static readonly RadioButton[] ColourChoices81 = new RadioButton[4];
	private static readonly RadioButton[] FinishChoices81 = new RadioButton[4];
	private static readonly RadioButton[] LampChoices81 = new RadioButton[3];
	private static Action<string, bool> SampleCar81; // for pictures of the page
	private static int Saved81(string key, string[] names)
	{
		return State.TryGetValue(key, out var value) ? Math.Max(0, Array.IndexOf(names, value)) : 0;
	}
	private static void Keep81(string key, string[] names, int choice)
	{
		if (choice == 0) State.Remove(key); else State[key] = names[choice];
	}
	private static void ReadCars81()
	{
		PendingColour81 = SavedColour81 = Saved81("cfg|badgeColour81", ColourNames81);
		PendingFinish81 = SavedFinish81 = Saved81("cfg|pipeFinish81", FinishNames81);
		PendingLamp81 = SavedLamp81 = Saved81("cfg|lamp81", LampNames81);
		SavedCarLook81 = new Dictionary<string, int>();
		foreach (KeyValuePair<string, string> item in State.Where((KeyValuePair<string, string> k) => k.Key.StartsWith("cfg|look81|", StringComparison.Ordinal)))
		{
			if (int.TryParse(item.Value, out var look) && look >= 0 && look < 16) SavedCarLook81[item.Key.Substring(11)] = look;
		}
		CarLook81 = new Dictionary<string, int>(SavedCarLook81);
	}
	private static void SaveCars81()
	{
		Keep81("cfg|badgeColour81", ColourNames81, PendingColour81);
		Keep81("cfg|pipeFinish81", FinishNames81, PendingFinish81);
		Keep81("cfg|lamp81", LampNames81, PendingLamp81);
		foreach (string key in State.Keys.Where((string k) => k.StartsWith("cfg|look81|", StringComparison.Ordinal)).ToList()) State.Remove(key);
		foreach (KeyValuePair<string, int> item in CarLook81) State["cfg|look81|" + item.Key] = item.Value.ToString(CultureInfo.InvariantCulture);
		SavedColour81 = PendingColour81;
		SavedFinish81 = PendingFinish81;
		SavedLamp81 = PendingLamp81;
		SavedCarLook81 = new Dictionary<string, int>(CarLook81);
	}
	private static bool PipesStock81()
	{
		return PendingPipe80 == 2 && PendingFinish81 == 0;
	}
	private static void PipesPicked81()
	{
		// stock size in the stock finish is the game's own exhaust: that is the switch being off
		bool any = CarsIn("pipes").Any((Vehicle v) => Checks[v.Id].IsChecked == true);
		if (PipesStock81())
		{
			if (any) PickCars("pipes", on: false);
		}
		else if (!any)
		{
			PickCars("pipes", on: true);
		}
	}
	private static Border ChoiceRow81(string head, string name, string[] names, string[] notes, RadioButton[] buttons, Func<int> now, Action<int> pick)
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
		TextBlock title = Words2(head, 16.0, "#F4F1FF");
		title.FontWeight = FontWeights.SemiBold;
		title.Margin = new Thickness(0.0, 0.0, 0.0, 7.0);
		stack.Children.Add(title);
		WrapPanel flow = new WrapPanel();
		stack.Children.Add(flow);
		for (int i = 0; i < names.Length; i++)
		{
			int which = i;
			RadioButton choice = Choice(name, names[i], notes[i], translate: true);
			buttons[i] = choice;
			TextBlock[] lines = ((StackPanel)choice.Content).Children.OfType<TextBlock>().ToArray();
			UiText(delegate
			{
				lines[0].Text = T(names[which]);
				lines[1].Text = T(notes[which]);
				lines[1].Visibility = (notes[which] == "") ? Visibility.Collapsed : Visibility.Visible;
				AutomationProperties.SetName(choice, (notes[which] == "") ? lines[0].Text : lines[0].Text + ". " + lines[1].Text);
			});
			choice.Checked += delegate
			{
				if (Selecting || now() == which)
				{
					return;
				}
				pick(which);
			};
			choice.Margin = new Thickness(0.0, 0.0, 6.0, 5.0);
			flow.Children.Add(choice);
		}
		buttons[now()].IsChecked = true;
		return row;
	}
	private static readonly List<KeyValuePair<string, Border>> Looks81 = new List<KeyValuePair<string, Border>>();
	private static Border When81(string group, Border row)
	{
		row.Tag = "QOL";
		Looks81.Add(new KeyValuePair<string, Border>(group, row));
		return row;
	}
	private static readonly List<Border> Left81 = new List<Border>(); // badges and exhausts share the column with the other options
	private static Border Left(Border row)
	{
		Left81.Add(row);
		return row;
	}
	private static readonly List<Action> Sync81 = new List<Action>(); // the boxes of the one car follow the page
	private static void ShowLooks81()
	{
		foreach (Action sync in Sync81.ToArray()) sync();
		foreach (KeyValuePair<string, Border> item in Looks81)
		{
			Visibility now = CarsIn(item.Key).Any((Vehicle v) => Checks[v.Id].IsChecked == true) ? Visibility.Visible : Visibility.Collapsed;
			if (item.Value.Visibility != now) item.Value.Visibility = now;
		}
	}
	private static void Picked81(string group)
	{
		if (Applying || Loading72)
		{
			return;
		}
		if (group == "pipes")
		{
			PipesPicked81();
		}
		else if (CarsIn(group).All((Vehicle v) => Checks[v.Id].IsChecked != true))
		{
			PickCars(group, on: true); // picking a look means wanting it
		}
		RefreshLook80();
	}
	private static Border ColourRow81()
	{
		return ChoiceRow81("Badge color", "colour81", new string[4] { "Black", "White", "Silver", "Gold" }, new string[4] { "", "", "", "" }, ColourChoices81, () => PendingColour81, delegate(int k) { PendingColour81 = k; Picked81("badges"); });
	}
	private static Border FinishRow81()
	{
		return ChoiceRow81("Exhaust finish", "finish81", new string[4] { "Stock finish", "Flat black", "Gloss black", "Burnt titanium" }, new string[4] { "", "", "", "" }, FinishChoices81, () => PendingFinish81, delegate(int k) { PendingFinish81 = k; Picked81("pipes"); });
	}
	private static Border LampRow81()
	{
		return ChoiceRow81("Black surrounds or brighter bulbs", "lamp81", new string[3] { "Both", "Black surrounds only", "Brighter bulbs only" }, new string[3] { "", "", "" }, LampChoices81, () => PendingLamp81, delegate(int k) { PendingLamp81 = k; Picked81("lamps"); });
	}
	@MAKES@
	private static string CarName81(string car)
	{
		string[] parts = car.Split('_');
		string make = car.StartsWith("CHR_Cuda", StringComparison.OrdinalIgnoreCase) ? "PLY" : parts[0].ToUpperInvariant();
		int from = (parts.Length > 3 && parts[1].All(char.IsDigit)) ? 2 : 1; // the entry number of a race car is not part of its name
		string name = string.Join(" ", parts.Skip(from).Take(Math.Max(1, parts.Length - 1 - from)));
		name = System.Text.RegularExpressions.Regex.Replace(name, "(?<=[a-z])(?=[A-Z0-9])|(?<=[0-9])(?=[A-Z][a-z])", " ");
		return "'" + parts[parts.Length - 1] + " " + (MakeNames81.TryGetValue(make, out var full) ? full : make) + " " + name;
	}
	private static string Plain81(string text)
	{
		return new string(text.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
	}
	private static string Find81(string car)
	{
		return Plain81(CarName81(car)) + " " + Plain81(car) + (car.StartsWith("NIS_FairladyZvS", StringComparison.Ordinal) ? " 300zx" : "");
	}
	private static readonly string[] CarGroups81 = new string[11] { "badges", "gold", "smoked", "lamps", "chrome", "grilles", "handles", "pipes", "interiors", "dashboards", "plates" };
	private static Border SearchRow81()
	{
		Border row = new Border();
		row.Tag = "QOL";
		StackPanel stack = new StackPanel();
		row.Child = new Border { Child = stack, Background = Brush("#B0000000"), BorderBrush = Brush("#000000"), BorderThickness = new Thickness(1), Padding = new Thickness(12.0, 10.0, 12.0, 10.0) };
		TextBlock title = Words2("Set up one car", 16.0, "#F4F1FF");
		title.FontWeight = FontWeights.SemiBold;
		stack.Children.Add(title);
		stack.Children.Add(Words2("Type a make, model or year.", 13.5, "#E1E1EC"));
		TextBox input = new TextBox { FontSize = 15.0, MaxLength = 40, Foreground = Brush("#FFFFFF"), Background = Brush("#231A38"), BorderBrush = Brush("#9165D4"), CaretBrush = Brush("#FFFFFF"), Padding = new Thickness(9.0, 6.0, 9.0, 6.0), Margin = new Thickness(0.0, 8.0, 0.0, 0.0) };
		UiText(delegate { AutomationProperties.SetName(input, T("Set up one car")); });
		stack.Children.Add(input);
		StackPanel found = new StackPanel { Margin = new Thickness(0.0, 6.0, 0.0, 0.0) };
		stack.Children.Add(found);
		string[] cars = null;
		string open = null;
		Action list = null;
		Action show = delegate
		{
			found.Children.Clear();
			Sync81.Clear();
			string car = open;
			TextBlock name = new TextBlock { Text = CarName81(car), FontSize = 15.5, FontWeight = FontWeights.SemiBold, Foreground = Brush("#79E8D6"), TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0.0, 2.0, 0.0, 6.0) };
			found.Children.Add(name);
			foreach (string g in CarGroups81)
			{
				string group = g;
				Vehicle[] mine = (group == "badges") ? Vehicles.Values.Where((Vehicle v) => v.Car == car && BadgeId61(v.Id)).ToArray() : (group == "gold") ? new Vehicle[0] : CarsIn(group).Where((Vehicle v) => v.Car == car).ToArray();
				if (mine.Length == 0) continue;
				string label = Label81(group);
				CheckBox box = new CheckBox { Style = (Style)W.FindResource("Check"), VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0.0, 0.0, 10.0, 0.0), IsChecked = mine.All((Vehicle v) => Checks[v.Id].IsChecked == true) };
				RoutedEventHandler flip = delegate
				{
					if (Applying || Loading72) return;
					bool selecting = Selecting;
					Selecting = true;
					try { foreach (Vehicle v in mine) Checks[v.Id].IsChecked = box.IsChecked == true; }
					finally { Selecting = selecting; }
					RefreshLook80();
				};
				box.Click += flip;
				AutomationProperties.SetName(box, T(label));
				StackPanel line = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0.0, 0.0, 0.0, 7.0), Background = Brush("#00000000"), Cursor = Cursors.Hand };
				line.Children.Add(box);
				line.Children.Add(new TextBlock { Text = T(label), Foreground = Brush("#F4F1FF"), FontSize = 14.0, VerticalAlignment = VerticalAlignment.Center });
				line.MouseLeftButtonUp += delegate(object o, MouseButtonEventArgs e) { if (!box.IsMouseOver) { box.IsChecked = box.IsChecked != true; flip(box, null); e.Handled = true; } };
				found.Children.Add(line);
				Sync81.Add(delegate { box.IsChecked = mine.All((Vehicle v) => Checks[v.Id].IsChecked == true); });
				if (group != "badges") continue;
				ComboBox pick = new ComboBox { FontSize = 13.5, MaxWidth = 330.0, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(34.0, 0.0, 0.0, 8.0), Foreground = Brush("#111111") };
				int[] looks = new int[11] { -1, 0, 4, 8, 12, 1, 5, 9, 13, 2, 3 };
				string[] colours = new string[4] { "Black", "White", "Silver", "Gold" };
				foreach (int look in looks) pick.Items.Add(new ComboBoxItem { Foreground = Brush("#111111"), Content = (look < 0) ? T("Same as every car") : (look == 2) ? T("Maker's logo only, factory look") : (look == 3) ? T("No badges") : (look % 4 == 1) ? T("Maker's logo only") + ": " + T(colours[look / 4]) : T(colours[look / 4]) });
				pick.SelectedIndex = CarLook81.TryGetValue(car, out var had) ? Math.Max(0, Array.IndexOf(looks, had)) : 0;
				UiText(delegate { AutomationProperties.SetName(pick, T("Badge style")); });
				pick.SelectionChanged += delegate
				{
					if (Applying || Loading72 || pick.SelectedIndex < 0) return;
					int look = looks[pick.SelectedIndex];
					if (look < 0) CarLook81.Remove(car); else CarLook81[car] = look;
					if (look >= 0 && box.IsChecked != true)
					{
						box.IsChecked = true;
						flip(box, null);
					}
					RefreshLook80();
				};
				found.Children.Add(pick);
			}
			Button back = Button81(T("Back to the list"), delegate { open = null; list(); });
			back.HorizontalAlignment = HorizontalAlignment.Left;
			found.Children.Add(back);
		};
		list = delegate
		{
			found.Children.Clear();
			Sync81.Clear();
			string[] words = input.Text.Split(' ').Select(Plain81).Where((string w) => w.Length > 0).ToArray();
			if (words.Length == 0) return;
			cars = cars ?? Vehicles.Values.Select((Vehicle v) => v.Car).Distinct().OrderBy((string c) => CarName81(c).Substring(4), StringComparer.OrdinalIgnoreCase).ToArray();
			string[] hits = cars.Where((string c) => { string all = Find81(c); return words.All((string w) => all.Contains(w)); }).ToArray();
			foreach (string c in hits.Take(12))
			{
				string car = c;
				Button b = Button81(CarName81(car), delegate { open = car; show(); });
				b.HorizontalAlignment = HorizontalAlignment.Stretch;
				b.HorizontalContentAlignment = HorizontalAlignment.Left;
				b.Margin = new Thickness(0.0, 0.0, 0.0, 4.0);
				AutomationProperties.SetName(b, CarName81(car));
				found.Children.Add(b);
			}
			if (hits.Length == 0) found.Children.Add(Note81(T("No car found.")));
			if (hits.Length > 12) found.Children.Add(Note81(FormatUI("{0} more. Keep typing.", hits.Length - 12)));
		};
		input.TextChanged += delegate { open = null; list(); };
		SampleCar81 = delegate(string text, bool first) { input.Text = text; if (first && found.Children.Count > 0 && found.Children[0] is Button hit) hit.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent)); };
		return row;
	}
	private static Button Button81(string text, Action act)
	{
		Button b = new Button { Content = text, FontSize = 14.0, Foreground = Brush("#F4F1FF"), Background = Brush("#231A38"), BorderBrush = Brush("#4B3A6B"), BorderThickness = new Thickness(1.0), Padding = new Thickness(10.0, 6.0, 10.0, 6.0), Cursor = Cursors.Hand };
		if (W.TryFindResource(typeof(Button)) is Style style) b.Style = style;
		AutomationProperties.SetName(b, text);
		b.Click += delegate { act(); };
		return b;
	}
	private static TextBlock Note81(string text)
	{
		return new TextBlock { Text = text, FontSize = 13.0, Foreground = Brush("#C5BED6"), TextWrapping = TextWrapping.Wrap };
	}
	private static string Label81(string key)
	{
		switch (key)
		{
		case "badges": return "Badges";
		case "gold": return "Gold badges on the '87 Skyline GTS-R";
		case "smoked": return "Smoked lights";
		case "lamps": return "Light surrounds and bulbs";
		case "chrome": return "Chrome blackout";
		case "grilles": return "Black grilles";
		case "handles": return "Black door handles and tow hooks";
		case "pipes": return "Exhaust pipes";
		case "interiors": return "Dark interiors";
		case "dashboards": return "Reworked dashboards";
		default: return "Painted panel instead of the plate holder";
		}
	}
'''
def words(k,v): assert len(v)==6; return '			{ "%s", new string[6] { %s } }, // VHO_CarWords81\n'%(k,', '.join('"%s"'%x for x in v))
def cars(k,pre): return ['%s %d %s.'%(p,k,u) if p else '%d %s.'%(k,u) for p,u in zip(pre,('autos','carros','voitures','Autos'))]+['%s%d台。'%(pre[4],k),'%s%d款。'%(pre[5],k)]
W=[("Smoked lights",["Luces ahumadas","Luzes fumê","Feux fumés","Getönte Lichter","スモークライト","熏黑车灯"]),
("Tails, front lights, lenses and side markers.",["Luces traseras y delanteras, lentes y luces laterales.","Lanternas, faróis, lentes e luzes laterais.","Feux arrière et avant, optiques et feux latéraux.","Rück- und Frontlichter, Gläser und Seitenleuchten.","テール、フロント、レンズ、サイドマーカー。","尾灯、前灯、灯罩和侧灯。"]),
("Light surrounds and bulbs",["Contornos de luces y bombillas","Contornos das luzes e lâmpadas","Contours de feux et ampoules","Lichtrahmen und Lampen","ライト枠とバルブ","灯框与灯泡"]),
("Black surrounds and reflectors, bulbs 15%% brighter. %d cars."%NL,cars(NL,["Contornos y reflectores negros, bombillas 15% más brillantes.","Contornos e refletores pretos, lâmpadas 15% mais fortes.","Contours et réflecteurs noirs, ampoules 15% plus vives.","Rahmen und Reflektoren schwarz, Lampen 15% heller.","枠と反射板をブラック、バルブを15%明るく。","灯框和反光板黑色，灯泡亮度提高15%。"])),
("Black surrounds or brighter bulbs",["Contornos negros o bombillas más brillantes","Contornos pretos ou lâmpadas mais fortes","Contours noirs ou ampoules plus vives","Schwarze Rahmen oder hellere Lampen","ブラック枠または明るいバルブ","黑色灯框或更亮灯泡"]),
("Black surrounds only",["Solo contornos negros","Só contornos pretos","Contours noirs seulement","Nur schwarze Rahmen","ブラック枠のみ","仅黑色灯框"]),
("Brighter bulbs only",["Solo bombillas más brillantes","Só lâmpadas mais fortes","Ampoules plus vives seulement","Nur hellere Lampen","明るいバルブのみ","仅更亮灯泡"]),
("Both",["Ambos","Ambos","Les deux","Beides","両方","两者"]),
("Bumpers, doors, hood and window trim. %d cars."%NC,cars(NC,["Parachoques, puertas, capó y molduras.","Para-choques, portas, capô e frisos.","Pare-chocs, portes, capot et entourages.","Stoßstangen, Türen, Haube und Fensterleisten.","バンパー、ドア、ボンネット、窓枠。","保险杠、车门、引擎盖和窗框。"])),
("Black grilles",["Parrillas negras","Grades pretas","Calandres noires","Schwarze Grills","ブラックグリル","黑色格栅"]),
("Black door handles and tow hooks",["Manijas y ganchos de remolque negros","Maçanetas e ganchos de reboque pretos","Poignées et crochets de remorquage noirs","Schwarze Türgriffe und Abschlepphaken","ブラックのドアハンドルと牽引フック","黑色门把手和拖车钩"]),
("%d cars."%NG,cars(NG,['']*6)),("%d cars."%NH,cars(NH,['']*6)),
("Exhaust pipes",["Escapes","Escapamentos","Sorties d’échappement","Endrohre","マフラー","排气管"]),
("Stock size",["Tamaño de serie","Tamanho original","Taille d’origine","Seriengröße","純正サイズ","原厂尺寸"]),
("Only the finish changes.",["Solo cambia el acabado.","Só o acabamento muda.","Seule la finition change.","Nur die Oberfläche ändert sich.","仕上げだけを変更します。","仅更改表面处理。"]),
("Exhaust finish",["Acabado del escape","Acabamento do escapamento","Finition des sorties","Oberfläche der Endrohre","マフラーの仕上げ","排气管表面"]),
("Stock finish",["Acabado de serie","Acabamento original","Finition d’origine","Serienoberfläche","純正仕上げ","原厂表面"]),
("Flat black",["Negro mate","Preto fosco","Noir mat","Mattschwarz","マットブラック","哑光黑"]),("Gloss black",["Negro brillante","Preto brilhante","Noir brillant","Glanzschwarz","グロスブラック","亮光黑"]),
("Burnt titanium",["Titanio quemado","Titânio queimado","Titane bleui","Gebranntes Titan","焼きチタン","烧钛色"]),
("Badge color",["Color de los emblemas","Cor dos emblemas","Couleur des logos","Farbe der Embleme","エンブレムの色","车标颜色"]),
("Black",["Negro","Preto","Noir","Schwarz","ブラック","黑色"]),("White",["Blanco","Branco","Blanc","Weiß","ホワイト","白色"]),("Silver",["Plata","Prata","Argent","Silber","シルバー","银色"]),("Gold",["Dorado","Dourado","Or","Gold","ゴールド","金色"]),
("All badges",["Todos los emblemas","Todos os emblemas","Tous les logos","Alle Embleme","すべてのエンブレム","全部车标"]),("Maker's logo only",["Solo el logo de la marca","Só o logo da marca","Logo du constructeur seul","Nur Herstellerlogo","メーカーロゴのみ","仅保留品牌标志"]),
("Set up one car",["Configurar un auto","Configurar um carro","Régler une voiture","Ein Auto einstellen","1台だけ設定","设置单辆车"]),
("Type a make, model or year.",["Escribe marca, modelo o año.","Digite marca, modelo ou ano.","Tapez une marque, un modèle ou une année.","Marke, Modell oder Jahr eingeben.","メーカー、車種、年式を入力。","输入品牌、车型或年份。"]),
("Same as every car",["Igual que los demás autos","Igual aos outros carros","Comme les autres voitures","Wie alle Autos","全車共通の設定","与所有车辆相同"]),
("No car found.",["No se encontró ningún auto.","Nenhum carro encontrado.","Aucune voiture trouvée.","Kein Auto gefunden.","車が見つかりません。","未找到车辆。"]),
("{0} more. Keep typing.",["{0} más. Sigue escribiendo.","Mais {0}. Continue digitando.","Encore {0}. Continuez à taper.","Noch {0}. Weiter tippen.","他{0}台。続けて入力してください。","还有{0}辆。请继续输入。"]),
("Back to the list",["Volver a la lista","Voltar à lista","Retour à la liste","Zurück zur Liste","一覧に戻る","返回列表"]),
("White, OLED-style dials on 55 cars. Corvette ZR-1 (1995): white LCD.",["Relojes blancos estilo OLED en 55 autos. Corvette ZR-1 (1995): LCD blanco.","Mostradores brancos estilo OLED em 55 carros. Corvette ZR-1 (1995): LCD branco.","Cadrans blancs façon OLED sur 55 voitures. Corvette ZR-1 (1995) : LCD blanc.","Weiße Anzeigen im OLED-Stil bei 55 Autos. Corvette ZR-1 (1995): weißes LCD.","55台のメーターをOLED風ホワイトに。コルベットZR-1（1995）：白い液晶。","55款车采用OLED风格白色仪表。Corvette ZR-1（1995）：白色液晶。"])]
for e in('Light','Full'):
    p=Path(sys.argv[1])/(e+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw[:4000] else '\n'; s=raw.replace('\r\n','\n'); assert MARK not in s and 'VHO_Look80' in s
    def rep(a,b,k=1):
        global s; assert s.count(a)==k,(e,s.count(a),a[:120]); s=s.replace(a,b)
    # file class
    rep('		internal Dictionary<int, Look80> Looks80;',FIELDS+'		internal Dictionary<int, Look80> Looks80;')
    rep('					return (PendingPipe80 == 1) ? Looks80[17] : null;','					return (PendingFinish81 == 0 && PendingPipe80 == 0) ? null : (PendingFinish81 == 0 && PendingPipe80 == 1) ? Looks80[17] : Looks80[16 + PendingPipe80 + 3 * PendingFinish81];')
    i=s.index('				if ((PendingGold80 && Looks80.TryGetValue(')
    j=s.index('				return look;\n			}\n		}\n',i); s=s[:i]+'				if (Looks80.ContainsKey(33)) // a light: black surrounds, brighter bulbs or both\n				{\n					return (PendingLamp81 == 0 || !Looks80.TryGetValue(32 + PendingLamp81, out look)) ? null : look;\n				}\n				return Badge81();\n			}\n		}\n'+s[j+len('				return look;\n			}\n		}\n'):]
    rep('			int size = (PendingPipe80 == 1) ? 1 : 0;\n','			if (PendingPipe80 == 2)\n			{\n				return file; // stock size, another finish\n			}\n			int size = (PendingPipe80 == 1) ? 1 : 0;\n')
    rep('			f.Looks80 = looks;\n','			f.Looks80 = looks;\n			f.Car81 = v.Car;\n')
    # settings
    rep('		PendingNoir80 = NoirSaved80();\n		ShowLook80();\n	}\n','		PendingNoir80 = NoirSaved80();\n		ReadCars81();\n		ShowLook80();\n	}\n')
    rep('(State.TryGetValue("cfg|pipe80", out value) && value == "huge") ? 1 : 0;','Saved81("cfg|pipe80", SizeNames81);')
    rep('		if (PendingPipe80 == 1) State["cfg|pipe80"] = "huge"; else State.Remove("cfg|pipe80");\n','		Keep81("cfg|pipe80", SizeNames81, PendingPipe80);\n		SaveCars81();\n')
    rep('			PendingPipe80 = SavedPipe80;\n','			PendingPipe80 = SavedPipe80;\n			PendingColour81 = SavedColour81;\n			PendingFinish81 = SavedFinish81;\n			PendingLamp81 = SavedLamp81;\n			CarLook81 = new Dictionary<string, int>(SavedCarLook81);\n')
    rep('				PendingPipe80 = UndoPipe80;\n','				PendingPipe80 = UndoPipe80;\n				PendingColour81 = UndoColour81;\n				PendingFinish81 = UndoFinish81;\n				PendingLamp81 = UndoLamp81;\n				CarLook81 = new Dictionary<string, int>(UndoCarLook81);\n')
    rep('		int pipe80 = SavedPipe80;\n','		int pipe80 = SavedPipe80;\n		int colour81 = SavedColour81;\n		int finish81 = SavedFinish81;\n		int lamp81 = SavedLamp81;\n		Dictionary<string, int> carLook81 = SavedCarLook81;\n')
    rep('							UndoPipe80 = pipe80;\n','							UndoPipe80 = pipe80;\n							UndoColour81 = colour81;\n							UndoFinish81 = finish81;\n							UndoLamp81 = lamp81;\n							UndoCarLook81 = carLook81;\n')
    rep('			PipeChoices80[PendingPipe80].IsChecked = true;\n		}\n		finally','			PipeChoices80[PendingPipe80].IsChecked = true;\n			if (LampChoices81[0] != null && ColourChoices81[0] != null && FinishChoices81[0] != null)\n			{\n				ColourChoices81[PendingColour81].IsChecked = true;\n				FinishChoices81[PendingFinish81].IsChecked = true;\n				LampChoices81[PendingLamp81].IsChecked = true;\n			}\n		}\n		finally')
    rep('PipeChoices80 = new RadioButton[2];','PipeChoices80 = new RadioButton[3];')
    a=s.index('		string[] names = new string[2] { "Big", "Huge" };'); b=s.index('		PipeChoices80[PendingPipe80].IsChecked = true;\n		return row;',a); q=s[a:b]
    q=q.replace('new string[2] { "Big", "Huge" }','new string[3] { "Big", "Huge", "Stock size" }').replace('"Half as wide again as stock." }','"Half as wide again as stock.", "Only the finish changes." }').replace('new string[2]','new string[3]').replace('i < 2;','i < 3;')
    k=q.index('				if (!Applying && !Loading72)'); m=q.index('			};\n			stack.Children.Add(choice);',k); q=q[:k]+'				Picked81("pipes");\n'+q[m:]; s=s[:a]+q+s[b:]
    # every badge in the chosen colour
    rep('new string[4] { "All badges in black", "Maker\'s logo only, in black",','new string[4] { "All badges", "Maker\'s logo only",')
    # groups
    rep('		if (v.Id.StartsWith("head74", StringComparison.Ordinal)) return group == "lights";\n','''		if (group == "smoked") return InGroup(v, "tails") || InGroup(v, "lights"); // VHO_Cars81: one switch for every light
		if (v.Id.StartsWith("lamp81", StringComparison.Ordinal)) return group == "lamps";
		if (v.Id.StartsWith("gril81", StringComparison.Ordinal)) return group == "grilles";
		if (v.Id.StartsWith("hand81", StringComparison.Ordinal)) return group == "handles";
		if (v.Id.StartsWith("crom81", StringComparison.Ordinal)) return group == "chrome";
		if (v.Id.StartsWith("head74", StringComparison.Ordinal)) return group == "lights";
''')
    rep('"plates", "gold", "noir", "pipes" }','"plates", "gold", "noir", "pipes", "smoked", "lamps", "grilles", "handles" }'); rep('choice != "pipes" &&','choice != "pipes" && choice != "smoked" && choice != "lamps" && choice != "grilles" && choice != "handles" &&')
    rep('		Selecting = true;\n		try\n		{\n			\n			Vehicle[] array = CarsIn(group);\n','		if (group == "pipes" && on && PipesStock81())\n		{\n			PendingPipe80 = 0; // stock size and stock finish is off\n			ShowLook80();\n		}\n		Selecting = true;\n		try\n		{\n			\n			Vehicle[] array = CarsIn(group);\n')
    # rows
    for k_ in('badges','gold','plates','pipes'): rep('		AddRow(EnhancedRow56("%s"));\n'%k_,'		AddRow(Left(EnhancedRow56("%s")));\n'%k_)
    rep('			qol[m != null ? 0 : 1].Children.Add(row);\n		}\n','			if (Left81.Contains(row)) continue;\n			qol[m != null ? 0 : 1].Children.Add(row);\n		}\n		foreach (Border row in Left81) qol[0].Children.Add(row);\n')
    rep('			item2.Visibility = ((mod != null && !HasRow(mod)) ? Visibility.Collapsed : Visibility.Visible);\n		}\n','			item2.Visibility = ((mod != null && !HasRow(mod)) ? Visibility.Collapsed : Visibility.Visible);\n		}\n		ShowLooks81();\n')
    rep('			PendingNoir80 = noir80;\n			MarkLook80();\n		}\n','			PendingNoir80 = noir80;\n			MarkLook80();\n		}\n		ShowLooks81();\n')
    rep('		AddRow(EnhancedRow56("tails"));\n		AddRow(EnhancedRow56("lights"));\n','		AddRow(Left(SearchRow81()));\n		AddRow(EnhancedRow56("smoked"));\n'); rep('		AddRow(TintRow74());\n','		AddRow(When81("smoked", TintRow74()));\n		AddRow(EnhancedRow56("lamps"));\n		AddRow(When81("lamps", LampRow81()));\n')
    rep('		AddRow(EnhancedRow56("chrome"));\n','		AddRow(EnhancedRow56("chrome"));\n		AddRow(EnhancedRow56("grilles"));\n		AddRow(EnhancedRow56("handles"));\n'); rep('		AddRow(LookRow80());\n','		AddRow(Left(When81("badges", LookRow80())));\n		AddRow(Left(When81("badges", ColourRow81())));\n'); rep('		AddRow(PipeRow80());\n','		AddRow(Left(When81("pipes", PipeRow80())));\n		AddRow(Left(When81("pipes", FinishRow81())));\n')
    rep('key == "pipes" ? "Bigger exhaust pipes" :','key == "pipes" || key == "smoked" || key == "lamps" || key == "grilles" || key == "handles" ? Label81(key) :')
    t=re.search(r'Words2\(key == "noir" \? "',s); s=s[:t.start()]+'Words2(key == "smoked" ? "Tails, front lights, lenses and side markers." : key == "lamps" ? "Black surrounds and reflectors, bulbs 15%% brighter. %d cars." : key == "grilles" ? "%d cars." : key == "handles" ? "%d cars." : key == "noir" ? "'%(NL,NG,NH)+s[t.end():]
    rep('"Fairlady Z 432 (1969), Skyline 2000GT-R (1971)." : "Corvette ZR-1 (1995): white LCD. Supra 2.0GT (1992): white dials, clock on the radio."','"Bumpers, doors, hood and window trim. %d cars." : "White, OLED-style dials on 55 cars. Corvette ZR-1 (1995): white LCD."'%NC)
    a=s.index('		if (key != "tails") return border2;'); b=s.index('		return border2;\n',a+40); q=s[a:b]; assert q.count('CarsIn("tails")')==1; q=q.replace('key != "tails"','key != "smoked"').replace('CarsIn("tails")','CarsIn("smoked")').replace('make.Select(v => v.Car).Distinct().OrderBy(c => c).ToArray()','make.Select(v => CarName81(v.Car)).Distinct().OrderBy(c => c).ToArray()')
    m=re.search(r'		var makeNames = (new Dictionary<string,string> \{.*\});\n',q); assert m; q=q[:m.start()]+'		var makeNames = MakeNames81;\n'+q[m.end():]; s=s[:a]+q+s[b:]
    code=CODE.replace('@MAKES@','private static readonly Dictionary<string, string> MakeNames81 = %s;'%m[1])
    i=s.index('	// VHO_Look80: how the badges look.'); s=s[:i]+code+s[i:]
    # test switches
    rep('			if (Arg(args, "--sample") == "admin")\n','			if (Arg(args, "--find-car") != null)\n			{\n				SampleCar81(Arg(args, "--find-car"), Arg(args, "--sample") == "car");\n				foreach (string on81 in (Arg(args, "--turn-on") ?? "").Split(new[] { \',\' }, StringSplitOptions.RemoveEmptyEntries)) PickCars(on81, on: true);\n			}\n			if (Arg(args, "--sample") == "admin")\n')
    rep('			if (pipe80 != "big" && pipe80 != "huge") throw new InvalidDataException("Use --pipes big or huge.");\n			PendingPipe80 = (pipe80 == "huge") ? 1 : 0;\n		}\n','''			if (Array.IndexOf(SizeNames81, pipe80) < 0) throw new InvalidDataException("Use --pipes big, huge or stock.");
			PendingPipe80 = Array.IndexOf(SizeNames81, pipe80);
		}
		PendingColour81 = Arg81(args, "--badge-color", ColourNames81, PendingColour81);
		PendingFinish81 = Arg81(args, "--pipe-finish", FinishNames81, PendingFinish81);
		PendingLamp81 = Arg81(args, "--lamps", LampNames81, PendingLamp81);
		string car81 = Arg(args, "--car-badges"); // folder=style:color, for example NIS_FairladyZvSTwinTurbo_94=black:gold
		if (car81 != null)
		{
			string[] part = car81.Split('=', ':');
			int style = (part.Length == 3) ? Array.IndexOf(BadgeNames80, part[1]) : -1;
			int colour = (part.Length == 3) ? Array.IndexOf(ColourNames81, part[2]) : -1;
			if (style < 0 || colour < 0 || !Vehicles.Values.Any((Vehicle v) => v.Car == part[0])) throw new InvalidDataException("Use --car-badges folder=style:color.");
			CarLook81[part[0]] = style + 4 * colour;
		}
		if (PipesStock81()) throw new InvalidDataException("Stock exhausts: leave pipes out.");
''')
    rep('	private static void TestPicks(string[] args)\n	{\n','	private static int Arg81(string[] args, string name, string[] names, int now)\n	{\n		string value = Arg(args, name);\n		if (value == null) return now;\n		if (Array.IndexOf(names, value) < 0) throw new InvalidDataException("Use " + name + " " + string.Join(", ", names) + ".");\n		return Array.IndexOf(names, value);\n	}\n\n	private static void TestPicks(string[] args)\n	{\n')
    k=s.index('			{ "Tint strength", new string[6]'); have=set(re.findall(r'\{ "([^"\n]+)", new string\[6\]',s)); done=set(); add=''
    for a_,b_ in W:
        if a_ in have or a_ in done: continue
        done.add(a_); add+=words(a_,b_)
    s=s[:k]+add+s[k:]; print(e,'words already there:',[w for w,_ in W if w in have])
    p.write_bytes(s.replace('\n',nl).encode('utf-8'))
print('cars81: grilles',NG,'handles',NH,'chrome',NC,'lights',NL)
