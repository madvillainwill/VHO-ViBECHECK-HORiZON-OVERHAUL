"""Build 76, package "hdmap": Full with no record and no folder note took its own map tiles for a separate HD map and refused Apply and Remove.
Now it is treated as the lost install it is: VHO asks, then moves all its files to Set aside. Only when one of VHO's own HD tiles AND one of VHO's own
screens are in the game and no record knows them, so somebody's separate HD map is still refused and left alone. Needs "records" first.
Usage: python item_hdmap.py <folder with Light.6.0.cs and Full.6.0.cs>"""
import sys
from pathlib import Path
MARK='// VHO_HdMap76'
def one(s,a,b):
    assert s.count(a)==1,(s.count(a),a[:140]); return s.replace(a,b)
HELP='''	// VHO_HdMap76: an install whose record and folder note are both gone. Needs one of VHO's HD tiles and one of VHO's own screens.
	private static bool Orphan76()
	{
		if (Root == null || State.Keys.Any(InPlace))
		{
			return false;
		}
		try
		{
			string tile = StandaloneTiles.Keys.FirstOrDefault((string t) => File.Exists(Target(t)));
			return tile != null && ApprovedTextureHash63(ReviewHash(Target(tile)), StandaloneTiles[tile].Item2) && Mods.Where((Mod m) => !m.RestoreOnly && !m.IsVehicle).SelectMany((Mod m) => m.Files).Distinct().Any((string f) => f.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase) && InOverrides(f) && File.Exists(Target(f)) && Marked75(f));
		}
		catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
		{
			return false;
		}
	}

'''
def patch(s):
    assert '// VHO_Records75' in s,'run records first'
    s=one(s,'	private static void CheckStandaloneMap(bool useIntegrated)\n',HELP+'	private static void CheckStandaloneMap(bool useIntegrated)\n')
    s=one(s,'Lost = PointerFile != null && File.Exists(PointerFile) && LostFiles().Length > 0;','Lost = PointerFile != null && (File.Exists(PointerFile) || Orphan76()) && LostFiles().Length > 0;')
    s=one(s,'Lost = PointerFile != null && File.Exists(PointerFile) && !State.Keys.Any(InPlace) && LostFiles().Length > 0;','Lost = PointerFile != null && !State.Keys.Any(InPlace) && (File.Exists(PointerFile) || Orphan76()) && LostFiles().Length > 0;')
    return s
d=Path(sys.argv[1]); out={}
for ed in('Light','Full'):
    p=d/(ed+'.6.0.cs'); raw=p.read_bytes().decode('utf-8'); s=raw.replace('\r\n','\n')
    if MARK in s: print('already patched:',ed); continue
    t=patch(s); out[p]=(t.replace('\n','\r\n') if '\r\n' in raw else t).encode('utf-8')
for p,b in out.items(): p.write_bytes(b); print('patched:',p.name)
