"""The installer accepts file names with two dots and remembers the audio pack.   item_keep80.py <src> <res>"""
import sys
from pathlib import Path
E=[('InOverrides(rel) && !rel.Contains("..") && rel.IndexOfAny','InOverrides(rel) && !rel.Split(\'/\', \'\\\\\').Contains("..") && rel.IndexOfAny'),
('	private static string AudioPick58;\n','''	private static string AudioPick58;

	private static bool AudioRecalled80;

	private static bool AudioFromKept80;

	private static string AudioPickFile80 => System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "audio-pack.txt");

	// VHO_AudioKeep80: the pack picked last time is looked at first
	private static void RecallAudio80()
	{
		if (AudioRecalled80 || AudioPick58 != null)
		{
			return;
		}
		AudioRecalled80 = true;
		try
		{
			string kept = File.Exists(AudioPickFile80) ? File.ReadAllText(AudioPickFile80).Trim() : "";
			if (kept.Length > 3 && System.IO.Path.IsPathRooted(kept) && File.Exists(kept))
			{
				AudioPick58 = kept;
				AudioFromKept80 = true;
			}
		}
		catch (Exception)
		{
		}
	}

	private static void KeepAudio80(string file)
	{
		try
		{
			Directory.CreateDirectory(System.IO.Path.GetDirectoryName(AudioPickFile80));
			File.WriteAllText(AudioPickFile80, file);
		}
		catch (Exception)
		{
		}
	}
'''),
('''				if (AudioPick58 == null)
				{
					AudioSeen78 = AudioStamp78();
				}
''','''				RecallAudio80();
				if (AudioPick58 == null)
				{
					AudioSeen78 = AudioStamp78();
				}
'''),
('''				if (outcome != "Audio pack 2.0.1 verified.")
				{
					if (AudioPick58 != null && AudioFolderGood78)
''','''				if (outcome == "Audio pack 2.0.1 verified." && AudioPick58 != null)
				{
					KeepAudio80(AudioPick58);
					AudioFromKept80 = false;
				}
				if (outcome != "Audio pack 2.0.1 verified.")
				{
					if (AudioPick58 != null && !AudioFolderGood78 && AudioFromKept80)
					{
						AudioSeen78 = null; // look in the audio folder next
					}
					AudioFromKept80 = false;
					if (AudioPick58 != null && AudioFolderGood78)
'''),
('	private static void LoadState()\n	{\n		ReadTextureState58();\n','''	// VHO_TwoDots80: older versions forgot that they had installed a file with two dots in its name. If it is VHO's own file, it is written down again.
	private static void Adopt80()
	{
		if (Root == null || Vehicles == null)
		{
			return;
		}
		foreach (Vehicle v in Vehicles.Values.Where((Vehicle x) => x.Files.Keys.Any((string k) => k.Contains("..")) && x.Owned))
		{
			try
			{
				if (VehicleBackupPresent(v) || PlainVehiclePath(v.OtherArchive) || PlainVehiclePath(v.CompanionReceipt))
				{
					continue;
				}
				foreach (string key in v.Files.Keys.Where((string k) => k.Contains("..") && !State.ContainsKey(k)).ToArray())
				{
					string have = PlainVehiclePath(Target(key)) ? FpFile(Target(key)) : null;
					if (have != null && v.Files[key].RecognizesOutput(have))
					{
						State[key] = have;
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private static void LoadState()
	{
		ReadTextureState58();
		Adopt80();
''')]
for ed in('Light','Full'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
    if 'AudioKeep80' in s: print('already patched:',ed); continue
    for a,b in E: assert s.count(a)==1,(ed,s.count(a),a[:90]); s=s.replace(a,b)
    p.write_bytes((s.replace('\n','\r\n') if crlf else s).encode('utf-8')); print('patched:',ed)
