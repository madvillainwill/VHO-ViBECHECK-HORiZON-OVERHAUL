"""A window from the first moment of start-up. Usage: start75.py <folder with the two .cs>
VHO_Splash75  a small "please wait" window with a moving bar, on its own thread, shown before anything is loaded; it closes when the main
              window has drawn itself or a message box is about to show. Windows' "(Not Responding)" ghost window is switched off for VHO.
VHO_Start75   (found by the speed helper) the loading card is up before the main window shows, and the map scan's answer waits for the
              background check instead of checking every file on the window's own thread (Light froze for that long)."""
import sys
from pathlib import Path
CLASS='''internal static class Splash75 // VHO_Splash75: a window with a moving bar from the first moment, on its own thread, so a slow start never looks frozen
{
	[DllImport("user32.dll")]
	private static extern void DisableProcessWindowsGhosting();

	private static volatile bool Done;

	internal static void Begin(string[] args)
	{
		if (Array.IndexOf(args, "--test") >= 0 || Array.IndexOf(args, "--png") >= 0)
		{
			Done = true;
			return;
		}
		try
		{
			DisableProcessWindowsGhosting();
		}
		catch (Exception)
		{
		}
		Thread thread = new Thread((ThreadStart)delegate
		{
			try
			{
				Run();
			}
			catch (Exception)
			{
			}
		});
		thread.SetApartmentState(ApartmentState.STA);
		thread.IsBackground = true;
		thread.Start();
	}

	internal static void End()
	{
		Done = true;
	}

	private static void Run()
	{
		string two = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
		string wait = (two == "es") ? "Iniciando VHO. Espera…" : (two == "pt") ? "Iniciando o VHO. Aguarde…" : (two == "fr") ? "Démarrage de VHO. Veuillez patienter…" : (two == "de") ? "VHO wird gestartet. Bitte warten…" : (two == "ja") ? "VHO を起動中です。お待ちください…" : (two == "zh") ? "正在启动 VHO，请稍候…" : "Starting VHO. Please wait…";
		Window w = new Window
		{
			Title = "VHO",
			Width = 440.0,
			Height = 128.0,
			WindowStyle = WindowStyle.None,
			ResizeMode = ResizeMode.NoResize,
			WindowStartupLocation = WindowStartupLocation.CenterScreen,
			Background = new SolidColorBrush(Color.FromRgb(16, 14, 24))
		};
		StackPanel stack = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		stack.Children.Add(new TextBlock
		{
			Text = "ViBECHECK HORiZON OVERHAUL",
			Foreground = new SolidColorBrush(Color.FromRgb(190, 179, 219)),
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold
		});
		stack.Children.Add(new TextBlock
		{
			Text = wait,
			Foreground = new SolidColorBrush(Color.FromRgb(244, 241, 255)),
			FontSize = 17.0,
			Margin = new Thickness(0.0, 6.0, 0.0, 14.0)
		});
		stack.Children.Add(new ProgressBar
		{
			IsIndeterminate = true,
			Height = 6.0,
			Foreground = new SolidColorBrush(Color.FromRgb(124, 92, 255)),
			Background = new SolidColorBrush(Color.FromRgb(38, 34, 56)),
			BorderThickness = new Thickness(0.0)
		});
		w.Content = new Border
		{
			BorderBrush = new SolidColorBrush(Color.FromRgb(124, 92, 255)),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(22.0, 16.0, 22.0, 16.0),
			Child = stack
		};
		DateTime start = DateTime.UtcNow;
		DispatcherTimer timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(100.0)
		};
		timer.Tick += delegate
		{
			if (Done || (DateTime.UtcNow - start).TotalSeconds > 120.0)
			{
				timer.Stop();
				w.Close();
				Dispatcher.CurrentDispatcher.BeginInvokeShutdown(DispatcherPriority.Background);
			}
		};
		timer.Start();
		w.Show();
		Dispatcher.Run();
	}
}
'''
def patch(s,ed):
    def one(a,b):
        nonlocal s
        assert s.count(a)==1,(ed,s.count(a),a[:70]); s=s.replace(a,b)
    if '// VHO_Splash75' not in s:
        one('		return Program.Start58(args);\n','		Splash75.Begin(args);\n		try\n		{\n			return Program.Start58(args);\n		}\n		finally\n		{\n			Splash75.End();\n		}\n')
        one('internal static class Program\n{\n',CLASS+'internal static class Program\n{\n')
        one('		else\n		{\n			MessageBox.Show(msg, "VHO");\n		}\n		return 1;\n','		else\n		{\n			Splash75.End();\n			MessageBox.Show(msg, "VHO");\n		}\n		return 1;\n')
        one('		shown = delegate\n		{\n			W.ContentRendered -= shown;\n','		shown = delegate\n		{\n			W.ContentRendered -= shown;\n			Splash75.End();\n')
    if '// VHO_Start75' not in s:
        one('	private static Window BuildWindow()\n	{\n','''	private static Window BuildWindow()
	{
		// VHO_Start75: LoadFirst72 checks the installed files off this thread. Until it is done the map scan's answer has to wait, or it checks them all here.
		Loading72 = Root != null && !Headless && !TestMode;
''')
        one('		SetStatus("Checking game and backups");\n		EventHandler shown = null;\n','		SetStatus("Checking game and backups");\n		if (Loading72)\n		{\n			ShowLoading72();\n		}\n		EventHandler shown = null;\n')
    return s
for ed in('Full','Light'):
    p=Path(sys.argv[1])/(ed+'.6.0.cs'); s=p.read_bytes().decode('utf-8'); t=patch(s,ed)
    if t!=s: p.write_bytes(t.encode('utf-8'))
    print(ed,'start-up window','added' if t!=s else 'already there')
