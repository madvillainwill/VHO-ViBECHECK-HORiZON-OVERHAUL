"""Remembers the audio pack wherever it was found.   item_audiokeep81.py <src> <res>"""
import sys
from pathlib import Path
M="That isn't the complete 2.0.1 audio pack. Other versions won't work."; B='Browse to the 2.0.1 pack (.zip, .rar or .7z), or put it in the audio folder.'; V='Audio pack 2.0.1 verified.'
E=[('''			if (!AudioNatural58(audioFolder, folder: true))
			{
				return "%s";
			}
			HashSet'''%B,'''			if (!AudioNatural58(audioFolder, folder: true))
			{
				return AudioKept81(result);
			}
			HashSet'''),
('''				return flag ? "%s" : "%s";
			}
			string text3'''%(M,B),'''				return flag ? "%s" : AudioKept81(result);
			}
			string text3'''%M),
('''				AudioZip58(text3, result);
			}
			return "%s";'''%V,'''				AudioZip58(text3, result);
			}
			KeepAudio80(text3);
			return "%s";'''%V),
('	private static string AudioScan58(Dictionary<string, byte[]> result)\n','''	// VHO_AudioKeep81: nothing in this VHO folder, so use the pack that was good last time, if it is still where it was
	private static string AudioKept81(Dictionary<string, byte[]> result)
	{
		Dictionary<string, byte[]> found = (result == null) ? null : new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
		try
		{
			string kept = File.Exists(AudioPickFile80) ? File.ReadAllText(AudioPickFile80).Trim() : "";
			if (kept.Length > 3 && System.IO.Path.IsPathRooted(kept) && (File.Exists(kept) || Directory.Exists(kept)))
			{
				if (Directory.Exists(kept))
				{
					AudioLoose58(kept, found);
				}
				else
				{
					AudioZip58(kept, found);
				}
				if (found != null)
				{
					foreach (KeyValuePair<string, byte[]> item in found)
					{
						result.Add(item.Key, item.Value);
					}
				}
				return "%s";
			}
		}
		catch (Exception)
		{
		}
		return "%s";
	}

	private static string AudioScan58(Dictionary<string, byte[]> result)
'''%(V,B))]
for ed in('Light','Full'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
    if 'AudioKept81' in s: print('already patched:',ed); continue
    for a,b in E: assert s.count(a)==1,(ed,s.count(a),a[:120]); s=s.replace(a,b)
    p.write_bytes((s.replace('\n','\r\n') if crlf else s).encode('utf-8')); print('audiokeep81:',ed)
