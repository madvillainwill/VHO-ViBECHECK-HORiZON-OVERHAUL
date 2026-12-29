"""Telemetry box follows the minimap's place and size.   item_tele80.py <src> <res>"""
import sys
from pathlib import Path
F='mod_telemetry_mediapc_UI_Scenes_Anthem_A_Telemetry.xaml'; BASE='work/b74/hudmap/res/'+F; GLASS='61'
CS='''	// VHO_Tele80: the telemetry box takes the place and size of the minimap
	private static byte[] TelemetryPlace80(byte[] data)
	{
		if (LiteLayoutSelected60(RenderLayout)) return data;
		Mods.First((Mod m) => m.Id == "huda").Src.TryGetValue("mediapc/UI/Controls/HUDAnnaControl.xaml", out var map);
		if (map == "map_none" || map == "map_mini") return data;
		Place[] all = Decode(RenderLayout);
		FitAll(all);
		Place p = Positioned(all, 0, mini: false);
		if (!p.Visible || (p.X == 0 && p.Y == 0 && p.Size == 100)) return data;
		string t = Encoding.UTF8.GetString(data);
		Regex shift = new Regex("<Grid\\\\.RenderTransform><TranslateTransform X=\\"(-?[\\\\d.]+)\\" Y=\\"(-?[\\\\d.]+)\\"/></Grid\\\\.RenderTransform> <!-- vibeLiNK telemetry: shift");
		string host = "Margin=\\"-82.86,0,0,-104.78\\" IsHitTestVisible=\\"False\\">";
		if (shift.Matches(t).Count != 1 || t.Split(new string[1] { host }, StringSplitOptions.None).Length != 2) throw new InvalidDataException("Telemetry box changed.");
		t = shift.Replace(t, (Match m) => "<Grid.RenderTransform>" + Group(ScaleXY((double)p.Size / 100.0) + MoveXY(double.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) + p.X * 1.0227272727272727, double.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) + p.Y * 1.0227272727272727)) + "</Grid.RenderTransform> <!-- vibeLiNK telemetry: shift");
		t = t.Replace(host, host.Substring(0, host.Length - 1) + " RenderTransformOrigin=\\"0,1\\">");
		return Encoding.UTF8.GetBytes(t);
	}

'''
def one(s,a,b): assert s.count(a)==1,(s.count(a),a[:90]); return s.replace(a,b)
def main(src,res):
    p=Path(res)/F; t=(p if p.exists() else Path(BASE)).read_bytes(); a=b'GradientColorA="#F2050508" GradientColorB="#F2050508"/>'
    if t.count(a)==1: t=t.replace(a,a.replace(b'#F2',b'#'+GLASS.encode()))
    else: assert t.count(b'#'+GLASS.encode()+b'050508')==2
    assert b'TranslateTransform X="-984.5" Y="296.6"' in t; p.write_bytes(t)
    for e in('Light','Full'):
        q=Path(src)/(e+'.6.0.cs'); raw=q.read_bytes(); bom=raw.startswith(b'\xef\xbb\xbf'); s=raw.decode('utf-8-sig'); nl='\r\n' if '\r\n' in s[:4000] else '\n'
        if 'TelemetryPlace80' in s: continue
        f='\tprivate static byte[] EditHud(string part, string rel, byte[] data)'
        i=s.index(f); s=s[:i]+CS.replace('\n',nl)+s[i:]; i=s.index(f)
        a='\t\tbool flag = part == "hud" && rel.EndsWith("/A_Hud.xaml");'; j=s.index(a,i); assert j-i<400; s=s[:j]+'\t\tif (part == "telemetry" && rel.EndsWith("/A_Telemetry.xaml")) return TelemetryPlace80(data);'+nl+s[j:]
        s=one(s,'string[] layouts = !IsLayoutFile(rel) ? ','string[] layouts = (!IsLayoutFile(rel) && !rel.EndsWith("/A_Telemetry.xaml")) ? ')
        q.write_bytes((b'\xef\xbb\xbf' if bom else b'')+s.encode('utf-8'))
    print('tele80: ok')
if __name__=='__main__': main(sys.argv[1],sys.argv[2])
