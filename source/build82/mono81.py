"""The VHO+ Mono driving screen: every color as a grey of the same brightness.   item_mono81.py <src> <res>"""
import sys,re
from pathlib import Path
CODE='''	// VHO_Mono81
	private const string MonoOn81 = "mono:0,0,100,1,1";
	private static readonly Regex MonoColour81 = new Regex("(?<=[\\">])#([0-9A-Fa-f]{8}|[0-9A-Fa-f]{6})(?=[\\"<])");

	private static bool HasMono81(string layout)
	{
		return layout != null && layout.Split(';').Contains(MonoOn81);
	}

	private static byte[] EditHud(string part, string rel, byte[] data)
	{
		data = EditHudPlaces81(part, rel, data);
		if (!HasMono81(RenderLayout) || !((part == "hud" && rel.EndsWith("/A_Hud.xaml")) || (part == "hud" && rel.EndsWith("/HUDRivalsEverywhereControl.xaml")) || (part == "hud" && rel.EndsWith("/A_NotificationLayer.xaml")) || (part == "skillhud" && rel.EndsWith("/HUDSkillControl.xaml")) || (part == "telemetry" && rel.EndsWith("/A_Telemetry.xaml")) || rel == "mediapc/UI/Controls/HUDAnnaControl.xaml")) return data;
		return Encoding.UTF8.GetBytes(MonoColour81.Replace(Encoding.UTF8.GetString(data), (Match m) => "#" + Grey81(m.Groups[1].Value)));
	}

	private static string Grey81(string hex)
	{
		int alpha = (hex.Length == 8) ? Convert.ToInt32(hex.Substring(0, 2), 16) : 255;
		int at = hex.Length - 6;
		int r = Convert.ToInt32(hex.Substring(at, 2), 16);
		int g = Convert.ToInt32(hex.Substring(at + 2, 2), 16);
		int b = Convert.ToInt32(hex.Substring(at + 4, 2), 16);
		int high = Math.Max(r, Math.Max(g, b));
		int low = Math.Min(r, Math.Min(g, b));
		int grey = (high + (299 * r + 587 * g + 114 * b) / 1000 + 1) / 2; // half brightness, half brightest part: red stays readable
		if (high - low > 14) alpha = alpha * 88 / 100; // was a colour
		else if (high < 64 && alpha > 48) alpha = alpha * 72 / 100; // a dark panel
		string v = grey.ToString("X2");
		return ((hex.Length == 8 || alpha != 255) ? alpha.ToString("X2") : "") + v + v + v;
	}

'''
W=[("VHO+ in black, white and gray, and more see-through. The map keeps its colors.",["VHO+ en blanco, negro y gris, y más transparente. El mapa conserva sus colores.","VHO+ em preto, branco e cinza, e mais transparente. O mapa mantém as cores.","VHO+ en noir, blanc et gris, plus transparent. La carte garde ses couleurs.","VHO+ in Schwarz, Weiß und Grau, durchsichtiger. Die Karte behält ihre Farben.","VHO+を白黒とグレーで表示し、より透明に。地図の色はそのままです。","黑白灰版 VHO+，更加通透。地图保留原色。"])]
for e in('Light','Full'):
    p=Path(sys.argv[1])/(e+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); nl='\r\n' if '\r\n' in raw[:4000] else '\n'; s=raw.replace('\r\n','\n'); assert 'VHO_Mono81' not in s
    def rep(a,b,k=1):
        global s; assert s.count(a)==k,(e,s.count(a),a[:120]); s=s.replace(a,b)
    rep('	private static byte[] EditHud(string part, string rel, byte[] data)\n',CODE+'	private static byte[] EditHudPlaces81(string part, string rel, byte[] data)\n')
    rep('new string[3] { "mini", "behind", "ahead" }','new string[4] { "mini", "behind", "ahead", "mono" }')
    rep('(num2 == AheadSlot80 && array4[1] != "0,0,100,1,1") || array5[4] > ((num2 == 6 || num2 == BehindSlot || num2 == AheadSlot80) ? 1 : 0)','(num2 >= AheadSlot80 && array4[1] != "0,0,100,1,1") || array5[4] > ((num2 == 6 || num2 == BehindSlot || num2 >= AheadSlot80) ? 1 : 0)')
    rep('			int at = list.FindIndex((string x) => x.StartsWith("z:", StringComparison.Ordinal) ||','			int at = list.FindIndex((string x) => x == MonoOn81 || x.StartsWith("z:", StringComparison.Ordinal) ||')
    a='		list.Add(new HudPick { Id = "lite",'; rep(a,'		list.Add(new HudPick { Id = "mono81", Title = "VHO+ Mono", Caption = "%s", Layout = "behind:0,0,100,1,1;" + MonoOn81, Map = "terrain", Translate = true });\n'%W[0][0]+a)
    m=re.search(r'string\[\] layouts = [^\n]*?new string\[6\] \{ layout, "behind:0,0,100,1,1",',s); assert m; s=s[:m.start()]+m[0].replace('new string[6]','new string[7]').replace('"behind:0,0,100,1,1",','"behind:0,0,100,1,1", "behind:0,0,100,1,1;" + MonoOn81,')+s[m.end():]
    k=s.index('			{ "Tint strength", new string[6]')
    for a_,v in W: s=s[:k]+'			{ "%s", new string[6] { %s } }, // VHO_MonoWords81\n'%(a_,', '.join('"%s"'%x for x in v))+s[k:]
    p.write_bytes(s.replace('\n',nl).encode('utf-8'))
print('mono81: ok')
