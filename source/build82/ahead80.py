"""See-ahead map: a second, zoomed-out map at the top left, as one more entry of the HUD layout.   item_ahead80.py <src> <res>"""
import sys,re
from pathlib import Path
MARK='VHO_Ahead80'
def rep(t,a,b,n=1): assert t.count(a)==n,(t.count(a),n,a[:120]); return t.replace(a,b)
CS=r'''	// VHO_Ahead80: a second, zoomed-out map at the top left, on when the layout has an "ahead" entry
	private const string AheadOn80 = "ahead:0,0,100,1,1";

	private static bool HasAhead80(string layout)
	{
		return layout != null && layout.Split(';').Contains(AheadOn80);
	}

	private static string WithAhead80(string layout, bool on)
	{
		List<string> list = (layout ?? "").Split(';').Where((string x) => x != "" && !x.StartsWith("ahead:", StringComparison.Ordinal)).ToList();
		if (on)
		{
			int at = list.FindIndex((string x) => x.StartsWith("z:", StringComparison.Ordinal) || x.StartsWith("text:", StringComparison.Ordinal));
			list.Insert((at < 0) ? list.Count : at, AheadOn80);
		}
		return string.Join(";", list.ToArray());
	}

	private static string AheadMap80(string t)
	{
		string anchor = "<!-- vibeLiNK compass (experimental): top-centre";
		int at = Anchor(t, anchor);
		Match m = new Regex("<TranslateTransform X=\"[-0-9.]+\" Y=\"([-0-9.]+)\"/><TranslateTransform X=\"[-0-9.]+\" Y=\"([-0-9.]+)\"/>").Match(t, at);
		if (!m.Success || m.Index - at > 1600)
		{
			throw new InvalidDataException("Compass changed.");
		}
		double y = double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) + double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) + 2.0 * 0.743801652892562;
		Func<double, double, string> fade = (double a, double b) => string.Concat(new double[7] { 0.0, a * 0.5, a, 0.5, 1.0 - b, 1.0 - b * 0.5, 1.0 }.Select((double o, int i) => "<GradientStop Offset=\"" + Num(o) + "\" Color=\"" + new string[7] { "#00FFFFFF", "#70FFFFFF", "#FFFFFFFF", "#FFFFFFFF", "#FFFFFFFF", "#70FFFFFF", "#00FFFFFF" }[i] + "\"/>").ToArray());
		string s = "<!-- VHO_Ahead80 --><Grid Style=\"{StaticResource VCCC_Style_HideInCopter}\" Grid.Column=\"0\" Grid.Row=\"1\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Top\" Width=\"282\" Height=\"165\" Margin=\"0,0,-282,0\" IsHitTestVisible=\"False\" ZPanel.ZIndex=\"19\" Opacity=\"0.62\"><Grid.RenderTransform><TranslateTransform X=\"0\" Y=\"" + Num(y) + "\"/></Grid.RenderTransform>"
			+ "<Grid Width=\"758\" Height=\"444\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Top\"><Grid.LayoutTransform><ScaleTransform ScaleX=\"0.372\" ScaleY=\"0.372\"/></Grid.LayoutTransform><local:FZMaterial CaptureSubgraph=\"True\"><Grid><local:FZMaterial Color=\"#00000000\">"
			+ "<Grid><Grid.OpacityMask><LinearGradientBrush StartPoint=\"0,0.5\" EndPoint=\"1,0.5\">" + fade(0.12, 0.12) + "</LinearGradientBrush></Grid.OpacityMask><Grid ClipToBounds=\"True\"><Grid.OpacityMask><LinearGradientBrush StartPoint=\"0.5,0\" EndPoint=\"0.5,1\">" + fade(0.22, 0.1) + "</LinearGradientBrush></Grid.OpacityMask>"
			+ "<local:MapViewControllerTrackingMiniMap x:Name=\"VHO_AheadView80\" IsRotatedToCarHeading=\"true\" MinSpeed=\"2\" MaxSpeed=\"50\" MinDistance=\"1100\" MaxDistance=\"1500\" MinFOV=\"55\" MaxFOV=\"55\" MinElevation=\"0\" MaxElevation=\"0\" PositionInViewportY=\"-0.34\" PositionInViewportX=\"0\" MaxiumProjectionSize=\"3600\" ElementToTrack=\"{Binding ElementToTrack, RelativeSource={RelativeSource FindAncestor, AncestorType={x:Type local:HUDAnnaControl}}}\" ViewContextDataSource=\"{Binding MapViewContextDataSource}\"/>"
			+ "<local:MapCustomRenderElement Alpha=\"1.0\" MapProfile=\"hud\" MapId=\"default\" MapView=\"{Binding ElementName=VHO_AheadView80}\" CanHoldRenderForResources=\"true\"/></Grid></Grid></local:FZMaterial></Grid></local:FZMaterial></Grid></Grid> ";
		return t.Insert(at, s);
	}

	private static string AheadRace80(string t)
	{
		int at = Anchor(t, "<!--Race Controls-->");
		int i = t.IndexOf("<StackPanel ", at, StringComparison.Ordinal);
		if (i < at || i - at > 80)
		{
			throw new InvalidDataException("Race readout changed.");
		}
		return t.Insert(i + 12, "Margin=\"" + Num(386.0 * 67.5 / (double)UiScale()) + ",0,0,0\" ");
	}

	private static CheckBox Ahead80;

	private static Border AheadRow80()
	{
		DockPanel panel = new DockPanel { Background = Brushes.Transparent, Cursor = Cursors.Hand };
		CheckBox box = Ahead80 = new CheckBox { Style = (Style)W.FindResource("Check"), Name = "SeeAhead80" };
		DockPanel.SetDock(box, Dock.Left);
		panel.Children.Add(box);
		StackPanel words = new StackPanel { Margin = new Thickness(10.0, 0.0, 0.0, 0.0) };
		TextBlock name = Words2("See-ahead map", 15.0, "#F4F1FF");
		name.FontWeight = FontWeights.SemiBold;
		words.Children.Add(name);
		words.Children.Add(Words2("A second, small see-through map at the top left. Zoomed out to show the road further ahead.", 12.5, "#BEB3DB"));
		panel.Children.Add(words);
		UiText(delegate
		{
			AutomationProperties.SetName(box, name.Text);
		});
		RoutedEventHandler changed = delegate
		{
			if (!Selecting && (box.IsChecked == true) != HasAhead80(PendingLayout))
			{
				PendingLayout = WithAhead80(PendingLayout, box.IsChecked == true);
				UpdateButton();
			}
		};
		box.Checked += changed;
		box.Unchecked += changed;
		panel.MouseLeftButtonUp += delegate
		{
			if (box.IsEnabled && !box.IsMouseOver)
			{
				box.IsChecked = box.IsChecked != true;
			}
		};
		Border border = new Border { Child = panel };
		PanelStyle56(border);
		return border;
	}

	private static void ShowAhead80()
	{
		if (Ahead80 == null)
		{
			return;
		}
		bool was = Selecting;
		Selecting = true;
		try
		{
			Ahead80.IsEnabled = Checks["huda"].IsChecked == true;
			Ahead80.IsChecked = Ahead80.IsEnabled && HasAhead80(PendingLayout);
			((DockPanel)Ahead80.Parent).Opacity = (Ahead80.IsEnabled ? 1.0 : 0.55);
		}
		finally
		{
			Selecting = was;
		}
	}

'''
def cs(t):
    t=rep(t,'	private static readonly int BehindSlot;\n','	private static readonly int BehindSlot;\n\n	private static readonly int AheadSlot80;\n')
    t=rep(t,'Slots = Keys.Concat(new string[2] { "mini", "behind" }).ToArray();','Slots = Keys.Concat(new string[3] { "mini", "behind", "ahead" }).ToArray();')
    t=rep(t,'		BehindSlot = Keys.Length + 1;\n','		BehindSlot = Keys.Length + 1;\n		AheadSlot80 = Keys.Length + 2;\n')
    t=rep(t,'array5[4] > ((num2 == 6 || num2 == BehindSlot) ? 1 : 0) || (num2 == BehindSlot && array5[4] != 1)','(num2 == AheadSlot80 && array4[1] != "0,0,100,1,1") || array5[4] > ((num2 == 6 || num2 == BehindSlot || num2 == AheadSlot80) ? 1 : 0) || (num2 == BehindSlot && array5[4] != 1)')
    t=rep(t,'		FitAll(array);\n		string text = Encoding.UTF8.GetString(data);\n','		FitAll(array);\n		string text = Encoding.UTF8.GetString(data);\n		string before80 = text;\n		if (array[AheadSlot80].Changed)\n		{\n			if (flag2) text = AheadMap80(text);\n			if (flag && array[5].X == 0 && array[5].Y == 0) text = AheadRace80(text);\n		}\n')
    t=rep(t,'		if (text2 == text)\n		{\n			return data;\n		}\n		XmlDocument xmlDocument = new XmlDocument();','		if (before80 == text)\n		{\n			return data;\n		}\n		XmlDocument xmlDocument = new XmlDocument();')
    t=rep(t,'		string text2 = text;\n		if (flag)\n		{\n			Mods.First((Mod m) => m.Id == "huda")','		if (flag)\n		{\n			Mods.First((Mod m) => m.Id == "huda")')
    t=rep(t,'draft = Decode(behind ? "behind:0,0,100,1,1" : "");','draft = Decode(WithAhead80(behind ? "behind:0,0,100,1,1" : "", draft[AheadSlot80].Changed));')
    t=rep(t,'hudPick.Layout == PendingLayout && hudPick.Map == PendingMap','WithAhead80(hudPick.Layout, false) == WithAhead80(PendingLayout, false) && hudPick.Map == PendingMap')
    t=rep(t,'(HudPick p) => p.Layout == PendingLayout && p.Map == PendingMap','(HudPick p) => WithAhead80(p.Layout, false) == WithAhead80(PendingLayout, false) && p.Map == PendingMap')
    t=rep(t,'				PendingLayout = p.Layout;\n','				PendingLayout = WithAhead80(p.Layout, HasAhead80(p.Layout) || HasAhead80(PendingLayout));\n')
    t=rep(t,'	private static void UpdateButton()\n	{\n','	private static void UpdateButton()\n	{\n		ShowAhead80();\n')
    t=rep(t,'	private static byte[] EditHud(string part, string rel, byte[] data)\n',CS+'	private static byte[] EditHud(string part, string rel, byte[] data)\n')
    a='		ToolsPage56();\n		Find<StackPanel>("Tools").Children.Add(LabRow59());'; t=rep(t,a,'		hud[1].Children.Insert(0, AheadRow80());\n'+a)
    assert t.count('AheadRow80()')==2; return t
def main(src,res):
    for p in sorted(Path(src).glob('*.6.0.cs')):
        raw=p.read_bytes().decode('utf-8-sig'); crlf='\r\n' in raw; bom=p.read_bytes()[:3]==b'\xef\xbb\xbf'; t=raw.replace('\r\n','\n')
        if MARK in t: print('already done'); continue
        t=cs(t); p.write_bytes((b'\xef\xbb\xbf' if bom else b'')+(t.replace('\n','\r\n') if crlf else t).encode('utf-8'))
    print('ahead80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
