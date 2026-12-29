"""Build 77, package "audiobrowse": a Browse button for the audio pack ZIP. The picked ZIP goes through the same full check and is read where it is; nothing is copied.
A bad pick is forgotten, so Rescan looks in the audio folder again. Usage: python item_audiobrowse.py <src folder> <res folder>"""
import sys
from pathlib import Path
E=[('	private static string AudioSourceStatus58;','	private static string AudioSourceStatus58;\n\n	private static string AudioPick58;'),
('''		try
		{
			string audioFolder = AudioFolder58;
''','''		try
		{
			string picked = AudioPick58;
			if (picked != null && AudioNatural58(picked, folder: false))
			{
				AudioZip58(picked, result);
				return "Audio pack 2.0.1 verified.";
			}
			string audioFolder = AudioFolder58;
'''),
('''				AudioScanning58 = false;
				AudioSourceStatus58 = outcome;
''','''				AudioScanning58 = false;
				AudioSourceStatus58 = outcome;
				if (outcome != "Audio pack 2.0.1 verified.")
				{
					AudioPick58 = null;
				}
'''),
('''		Button rescan = PictureButton("Rescan", StartAudioScan58);
''','''		Button rescan = PictureButton("Rescan", StartAudioScan58);
		Button pick = PictureButton("Browse…", delegate
		{
			if (!AudioScanning58 && !Applying && !Selecting && !Checking58)
			{
				string file = PickFile("ZIP 2.0.1", "ZIP (*.zip)|*.zip");
				if (file != null)
				{
					AudioPick58 = file;
					StartAudioScan58();
				}
			}
		});
		pick.Name = "AudioBrowse77";
		CompactButton56(pick);
		pick.Margin = new Thickness(0.0, 0.0, 5.0, 0.0);
'''),
('''		wrapPanel.Children.Add(button);
		wrapPanel.Children.Add(rescan);
		stackPanel.Children.Add(hint);
''','''		wrapPanel.Children.Add(pick);
		wrapPanel.Children.Add(button);
		wrapPanel.Children.Add(rescan);
		stackPanel.Children.Add(hint);
'''),
('			rescan.IsEnabled = !AudioScanning58;\n','			rescan.IsEnabled = !AudioScanning58;\n			pick.IsEnabled = !AudioScanning58;\n			AutomationProperties.SetName(pick, T("Browse…") + " · ZIP 2.0.1");\n')]
for ed in('Light','Full'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8'); crlf='\r\n' in s; s=s.replace('\r\n','\n')
    if 'AudioPick58' in s: print('already patched:',ed); continue
    for a,b in E: assert s.count(a)==1,(ed,s.count(a),a[:90]); s=s.replace(a,b)
    p.write_bytes((s.replace('\n','\r\n') if crlf else s).encode('utf-8')); print('patched:',ed)
