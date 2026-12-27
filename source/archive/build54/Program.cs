using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Xml;
using Microsoft.Win32;

[assembly: AssemblyFileVersion("1.0.49.0")]
[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: AssemblyInformationalVersion("v1.0 (beta) build49")]
[assembly: AssemblyProduct("ViBECHECK HORiZON OVERHAUL")]
[assembly: AssemblyTitle("VHO v1.0 (beta) build49")]
[assembly: AssemblyDescription("VHO v1.0 (beta) build49 installer and HUD layout editor for Forza Horizon 6")]
[assembly: AssemblyCompany("ViBECHECK Car Club")]
[assembly: AssemblyVersion("1.0.49.0")]
internal static class Program
{
	private class Mod
	{
		public string Id;

		public string Group;

		public string Title;

		public string Blurb;

		public string Warn;

		public string Excl;

		public string Disk;

		public bool Tiles;

		public bool Untested;

		public bool RestoreOnly;

		public string[] DiskFiles = new string[0];

		public string[] Parts = new string[0];

		public string[] AlsoOk = new string[0];

		public List<string> Files = new List<string>();

		public Dictionary<string, string> Src = new Dictionary<string, string>();

		public bool IsVehicle
		{
			get
			{
				return Vehicles.ContainsKey(Id);
			}
		}

		public bool InVehiclePreset
		{
			get
			{
				if (IsVehicle)
				{
					return Id != "corvettelcd";
				}
				return false;
			}
		}
	}

	private class Place
	{
		public int X;

		public int Y;

		public int Size = 100;

		public int Font;

		public TextSettings Typography;

		public string Layers;

		public bool Visible = true;

		public bool Changed
		{
			get
			{
				if (X == 0 && Y == 0 && Size == 100 && Visible)
				{
					return Font != 0;
				}
				return true;
			}
		}

		public string Pack()
		{
			return string.Join(",", new int[5]
			{
				X,
				Y,
				Size,
				Visible ? 1 : 0,
				Font
			}.Select((int q) => q.ToString(CultureInfo.InvariantCulture)).ToArray());
		}
	}

	private class HudEditor
	{
		public Window Win;

		private string draftMap = PendingMap;

		private Place[] draft = Decode(PendingLayout);

		private readonly Canvas field = new Canvas
		{
			Background = Brush("#0D0B17"),
			ClipToBounds = true,
			Focusable = true
		};

		private readonly Border frame = new Border
		{
			BorderThickness = new Thickness(1.0),
			BorderBrush = Brush("#52466D"),
			IsHitTestVisible = false
		};

		private readonly Button[] buttons = new Button[Keys.Length];

		private readonly Border[] blocks = new Border[Keys.Length];

		private readonly TextBlock[] names = new TextBlock[Keys.Length];

		private readonly TextBlock notice = Text("", 13, "#C5BED6");

		private readonly TextBlock label = Text("", 18, "#F5F1FF");

		private readonly CheckBox show = new CheckBox
		{
			Content = T("Visible"),
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly CheckBox snap = new CheckBox
		{
			Content = T("Snap"),
			IsChecked = true,
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly ComboBox font = new ComboBox
		{
			Width = 118.0,
			VerticalAlignment = VerticalAlignment.Center
		};

		private readonly TextBlock[] numbers = new TextBlock[3]
		{
			Text("", 14, "#68EFDE"),
			Text("", 14, "#68EFDE"),
			Text("", 14, "#68EFDE")
		};

		private readonly Stack<string> back = new Stack<string>();

		private readonly Stack<string> forward = new Stack<string>();

		private readonly Border vertical = Guide();

		private readonly Border horizontal = Guide();

		private readonly TextBlock dragReadout = Text("", 12, "#061822");

		private readonly Border floating = new Border
		{
			Background = Brush("#84F7DF"),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(8.0, 4.0, 8.0, 4.0),
			IsHitTestVisible = false
		};

		private readonly Dictionary<string, SolidColorBrush> colors = new Dictionary<string, SolidColorBrush>();

		private readonly Border status = new Border
		{
			BorderBrush = Brush("#F6BD72"),
			BorderThickness = new Thickness(1.0),
			IsHitTestVisible = false,
			Background = Brush("#44372818")
		};

		private readonly double fullWidth = LayoutWidth;

		private Button undo;

		private Button redo;

		private bool syncing;

		private bool drag;

		private bool fromList;

		private bool moved;

		private bool inside;

		private int current;

		private int baseX;

		private int baseY;

		private string initial;

		private Point down;

		private Point lastPointer;

		private double dragX;

		private double dragY;

		private double pixel;

		private double ox;

		private double oy;

		private double gx = -1.0;

		private double gy = -1.0;

		private readonly Dictionary<string, string> presetMaps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private readonly SortedDictionary<string, string> presets = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		private readonly TextBlock active = Text("", 14, "#83FFDC");

		private readonly TextBlock savedHint = Text("", 13, "#B4ADCD");

		private readonly ComboBox library = Picker(189.0);

		private Button left;

		private Button right;

		private Button loadPreset;

		private Button deletePreset;

		private bool bankDirty;

		private static readonly string[] stats = new string[9] { "Power", "Torque", "Tires", "Weight", "Power / weight", "Front weight", "Displacement", "Drivetrain", "PI" };

		private static readonly string[] dragNotes = new string[10] { "Map surface and its markers. GPS / FORZALINK and the compass have separate controls.", "GPS, connection status and FORZALINK controls. Message popups stay separate.", "Compass strip, heading markers and distance chip.", "Member count and names together. The same panel hosts other leaderboards. Join alerts stay separate.", "Skill panel, tokens and skill song. Separate HUD notifications stay in place.", "Race progress only. The timer and instructions share its layer order.", "Car image, make and model together. The skill feed has its own control.", "Drift Run, Drift Zone and Drift Attack scores. Network alerts stay in place.", "Radar and blind spots. Bottom arrows and the rear arc stay separate.", "Speedometer only. The convertible indicator and spinner share its layer order." };

		private readonly TextBlock dragInfo = Text("", 12, "#82E5DA");

		private readonly ComboBox scope = Picker(154.0);

		private readonly TextBlock groupInfo = Text("", 12, "#BDB2D6");

		private readonly Button[] moves = new Button[4];

		private Button resetLayers;

		private int scopeItem = -1;

		private int[] scopes;

		private static readonly string[] scopeTitles = new string[4] { "HUD groups", "Map vs. speed", "Map items", "Event items" };

		private static readonly string[] groupLabels = new string[10] { "Navigation", "Navigation", "Navigation", "Events", "Skill feed", "Events", "Car card", "Status", "Events", "Navigation" };

		private bool Mini
		{
			get
			{
				return draftMap == "mini";
			}
		}

		private SolidColorBrush Ink(string code)
		{
			SolidColorBrush value;
			if (!colors.TryGetValue(code, out value))
			{
				value = Brush(code);
				value.Freeze();
				colors.Add(code, value);
			}
			return value;
		}

		private static Border Guide()
		{
			Border border = new Border();
			border.Visibility = Visibility.Collapsed;
			border.Background = Brush("#71F9DB");
			border.IsHitTestVisible = false;
			return border;
		}

		private static TextBlock Text(string value, int size, string color)
		{
			TextBlock textBlock = new TextBlock();
			textBlock.Text = value;
			textBlock.FontSize = size;
			textBlock.Foreground = Brush(color);
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			return textBlock;
		}

		private static Button Cmd(string s, Action job)
		{
			Button button = new Button();
			button.Style = (Style)W.FindResource(typeof(Button));
			button.Content = s;
			button.Padding = new Thickness(11.0, 7.0, 11.0, 7.0);
			button.Margin = new Thickness(0.0, 0.0, 5.0, 0.0);
			button.MinHeight = 32.0;
			Button button2 = button;
			button2.Click += delegate
			{
				job();
			};
			return button2;
		}

		private static StackPanel Row()
		{
			StackPanel stackPanel = new StackPanel();
			stackPanel.Orientation = Orientation.Horizontal;
			stackPanel.VerticalAlignment = VerticalAlignment.Center;
			return stackPanel;
		}

		private static void Docked(DockPanel p, FrameworkElement e, Dock side)
		{
			DockPanel.SetDock(e, side);
			p.Children.Add(e);
		}

		private static int Bound(int x, int low, int high)
		{
			return Math.Max(low, Math.Min(high, x));
		}

		private static Brush Backdrop()
		{
			DrawingGroup drawingGroup = new DrawingGroup();
			using (DrawingContext drawingContext = drawingGroup.Open())
			{
				drawingContext.DrawRectangle(new LinearGradientBrush(Color.FromRgb(21, 24, 47), Color.FromRgb(9, 22, 34), 68.0), null, new Rect(0.0, 0.0, 1000.0, 500.0));
				Pen pen = new Pen(Brush("#224F6689"), 0.9);
				for (int i = 1; i < 20; i++)
				{
					drawingContext.DrawLine(pen, new Point(50 * i, 0.0), new Point(50 * i, 500.0));
				}
				for (int j = 1; j < 10; j++)
				{
					drawingContext.DrawLine(pen, new Point(0.0, 50 * j), new Point(1000.0, 50 * j));
				}
				Pen pen2 = new Pen(Brush("#7074B8C9"), 1.3);
				drawingContext.DrawLine(pen2, new Point(490.0, 250.0), new Point(510.0, 250.0));
				drawingContext.DrawLine(pen2, new Point(500.0, 240.0), new Point(500.0, 260.0));
			}
			DrawingBrush drawingBrush = new DrawingBrush(drawingGroup);
			drawingBrush.Freeze();
			return drawingBrush;
		}

		public HudEditor()
		{
			FitAll(draft);
			DockPanel dockPanel = new DockPanel
			{
				Margin = new Thickness(20.0, 14.0, 20.0, 18.0)
			};
			Border page = new Border
			{
				Width = 1040.0,
				Height = 647.0,
				Child = dockPanel
			};
			Viewbox element = new Viewbox
			{
				Stretch = Stretch.Uniform,
				Child = page
			};
			Grid host = new Grid();
			host.Children.Add(element);
			host.SizeChanged += delegate
			{
				if (host.ActualWidth > 0.0)
				{
					page.Height = Math.Max(520.0, Math.Min(647.0, 1040.0 * host.ActualHeight / host.ActualWidth));
				}
			};
			Win = new Window
			{
				Title = T("Customize HUD") + "  ·  VHO v1.0 (beta) build49",
				Width = 1300.0,
				Height = 852.0,
				MinWidth = 630.0,
				MinHeight = 455.0,
				FontFamily = new FontFamily("Segoe UI"),
				Background = Brush("#0D0B17"),
				Foreground = Brush("#F8F6FF"),
				WindowStartupLocation = WindowStartupLocation.CenterOwner,
				Content = host,
				UseLayoutRounding = true,
				ShowInTaskbar = false,
				Language = W.Language
			};
			Win.Resources.MergedDictionaries.Add(W.Resources);
			Rect workArea = SystemParameters.WorkArea;
			Win.Width = Math.Min(workArea.Width, Win.Width);
			Win.Height = Math.Min(workArea.Height, Win.Height);
			DockPanel dockPanel2 = new DockPanel
			{
				Margin = new Thickness(0.0, 0.0, 0.0, 12.0)
			};
			StackPanel stackPanel = Row();
			stackPanel.Children.Add(Text("ViBE", 24, "#F4F2FF"));
			stackPanel.Children.Add(Text("CHECK    /    ", 24, "#B38AFD"));
			stackPanel.Children.Add(Text(T("Customize HUD"), 23, "#F4F2FF"));
			StackPanel stackPanel2 = Row();
			string s = T("Undo");
			Action job = delegate
			{
				History(false);
			};
			undo = Cmd(s, job);
			undo.ToolTip = "Ctrl + Z";
			redo = Cmd(T("Redo"), delegate
			{
				History(true);
			});
			redo.ToolTip = "Ctrl + Y";
			snap.Style = (Style)W.FindResource("Check");
			snap.ToolTip = T("Align to edges and centers");
			TextBlock textBlock = Text("  " + T("Snap") + "      ", 14, "#E0D9F5");
			textBlock.MouseLeftButtonDown += delegate
			{
				snap.IsChecked = snap.IsChecked != true;
			};
			stackPanel2.Children.Add(snap);
			stackPanel2.Children.Add(textBlock);
			stackPanel2.Children.Add(undo);
			stackPanel2.Children.Add(redo);
			Docked(dockPanel2, stackPanel2, Dock.Right);
			dockPanel2.Children.Add(stackPanel);
			Docked(dockPanel, dockPanel2, Dock.Top);
			AddPresets(dockPanel);
			DockPanel dockPanel3 = new DockPanel
			{
				Margin = new Thickness(0.0, 11.0, 0.0, 0.0)
			};
			Button button = Cmd(T("Save layout"), Save);
			button.ToolTip = T("Save layout and select the HUD for Apply.");
			button.Style = (Style)W.FindResource("Primary");
			button.IsDefault = true;
			Button button2 = Cmd(T("Cancel"), delegate
			{
				Win.Close();
			});
			button2.IsCancel = true;
			Docked(dockPanel3, button, Dock.Right);
			Docked(dockPanel3, button2, Dock.Right);
			StackPanel stackPanel3 = Row();
			stackPanel3.Children.Add(Cmd(T("Show all"), delegate
			{
				Change(delegate
				{
					Place[] array2 = draft;
					foreach (Place place in array2)
					{
						place.Visible = true;
					}
				});
			}));
			if (LabEnabled)
			{
				stackPanel3.Children.Add(Cmd("Reset this side", delegate
				{
					Defaults(Behind(draft));
				}));
				stackPanel3.Children.Add(Cmd("Text & stats", OpenStyle));
				stackPanel3.Children.Add(savedHint);
			}
			else
			{
				stackPanel3.Children.Add(savedHint);
			}
			dockPanel3.Children.Add(stackPanel3);
			Docked(dockPanel, dockPanel3, Dock.Bottom);
			UniformGrid uniformGrid = new UniformGrid
			{
				Columns = 1,
				Rows = Keys.Length,
				Width = 196.0,
				Margin = new Thickness(0.0, 0.0, 14.0, 0.0)
			};
			Docked(dockPanel, uniformGrid, Dock.Left);
			for (int num = 0; num < Keys.Length; num++)
			{
				int id = num;
				Button button3 = (buttons[id] = Cmd(T(Captions[num]), delegate
				{
					Select(id);
				}));
				button3.Padding = new Thickness(4.0, 3.0, 4.0, 3.0);
				button3.FontSize = 14.0;
				button3.Margin = new Thickness(0.0, 0.0, 0.0, 6.0);
				button3.ToolTip = dragNotes[id];
				button3.PreviewMouseLeftButtonDown += delegate(object o, MouseButtonEventArgs e)
				{
					Start(id, true, e);
				};
				button3.MouseWheel += delegate(object o, MouseWheelEventArgs e)
				{
					Wheel(id, e);
				};
				uniformGrid.Children.Add(button3);
			}
			DockPanel dockPanel4 = new DockPanel();
			dockPanel.Children.Add(dockPanel4);
			DockPanel dockPanel5 = new DockPanel
			{
				Margin = new Thickness(0.0, 0.0, 0.0, 9.0)
			};
			Docked(dockPanel5, Text(LabEnabled ? "Approximate preview   ·   10 is frontmost" : T("Preview only. Positions are approximate."), 13, "#B3A8CB"), Dock.Right);
			label.Foreground = Ink("#80F8E4");
			label.FontWeight = FontWeights.SemiBold;
			dockPanel5.Children.Add(label);
			Docked(dockPanel4, dockPanel5, Dock.Top);
			StackPanel stackPanel4 = new StackPanel();
			Docked(dockPanel4, stackPanel4, Dock.Bottom);
			StackPanel stackPanel5 = Row();
			stackPanel5.Margin = new Thickness(0.0, 11.0, 0.0, 9.0);
			stackPanel5.Children.Add(show);
			show.Style = (Style)W.FindResource("Check");
			TextBlock textBlock2 = Text("  " + T("Visible"), 14, "#E6E1FA");
			textBlock2.MouseLeftButtonDown += delegate
			{
				if (show.IsEnabled)
				{
					show.IsChecked = show.IsChecked != true;
				}
			};
			stackPanel5.Children.Add(textBlock2);
			show.Checked += delegate
			{
				Toggle(true);
			};
			show.Unchecked += delegate
			{
				Toggle(false);
			};
			for (int num2 = 0; num2 < 3; num2++)
			{
				int n = num2;
				object value;
				switch (num2)
				{
				default:
					value = T("Size");
					break;
				case 1:
					value = "Y";
					break;
				case 0:
					value = "X";
					break;
				}
				TextBlock textBlock3 = Text((string)value, 14, "#CDB8FF");
				textBlock3.Margin = new Thickness(14.0, 0.0, 5.0, 0.0);
				stackPanel5.Children.Add(textBlock3);
				Button button4 = Cmd("−", delegate
				{
					Step(n, (n == 2) ? (-5) : (-8));
				});
				Button button5 = Cmd("+", delegate
				{
					Step(n, (n == 2) ? 5 : 8);
				});
				Thickness padding = (button5.Padding = new Thickness(9.0, 5.0, 9.0, 5.0));
				button4.Padding = padding;
				AutomationProperties.SetName(button4, textBlock3.Text + " −");
				AutomationProperties.SetName(button5, textBlock3.Text + " +");
				numbers[n].Width = 48.0;
				numbers[n].TextAlignment = TextAlignment.Center;
				numbers[n].ToolTip = T("Arrow keys move by 1. Shift moves by 8.");
				stackPanel5.Children.Add(button4);
				stackPanel5.Children.Add(numbers[n]);
				stackPanel5.Children.Add(button5);
			}
			stackPanel5.Children.Add(Cmd(T("Reset item"), delegate
			{
				Change(delegate
				{
					if (Position(current) == MiniSlot)
					{
						draft[MiniSlot] = new Place();
						draft[0].Size = 100;
						draft[0].Visible = true;
					}
					else if (Position(current) == BehindSlot)
					{
						draft[BehindSlot] = new Place
						{
							Font = 1
						};
					}
					else
					{
						draft[current] = new Place();
					}
				});
			}));
			stackPanel4.Children.Add(stackPanel5);
			if (LabEnabled)
			{
				AddLayerTools(stackPanel4);
			}
			DockPanel dockPanel6 = new DockPanel
			{
				Height = 33.0
			};
			font.Items.Add("Horizon C");
			font.Items.Add("Horizon A");
			font.SelectionChanged += delegate
			{
				if (!syncing && current == 6 && font.SelectedIndex >= 0)
				{
					Change(delegate
					{
						draft[6].Font = font.SelectedIndex;
					});
				}
			};
			Docked(dockPanel6, font, Dock.Right);
			dockPanel6.Children.Add(notice);
			stackPanel4.Children.Add(dockPanel6);
			dockPanel4.Children.Add(field);
			field.SizeChanged += delegate
			{
				Render();
			};
			frame.Background = Backdrop();
			field.Children.Add(frame);
			status.Child = new Viewbox
			{
				StretchDirection = StretchDirection.DownOnly,
				Child = Text(T("Online status"), 11, "#FFCA8D")
			};
			field.Children.Add(status);
			for (int num3 = 0; num3 < Keys.Length; num3++)
			{
				int id2 = num3;
				TextBlock textBlock4 = (names[num3] = Text("", 12, "#FAFCFF"));
				textBlock4.FontWeight = FontWeights.SemiBold;
				Border border = new Border
				{
					BorderThickness = new Thickness(1.0),
					Child = new Viewbox
					{
						StretchDirection = StretchDirection.DownOnly,
						Child = textBlock4
					},
					Cursor = Cursors.SizeAll,
					Padding = new Thickness(2.0, 0.0, 2.0, 0.0)
				};
				ToolTipService.SetInitialShowDelay(border, 250);
				border.ToolTip = T(Captions[num3]) + "  ·  " + T("Arrow keys move by 1. Shift moves by 8.");
				blocks[num3] = border;
				field.Children.Add(border);
				border.MouseLeftButtonDown += delegate(object o, MouseButtonEventArgs e)
				{
					Start(id2, false, e);
				};
				border.MouseWheel += delegate(object o, MouseWheelEventArgs e)
				{
					Wheel(id2, e);
				};
			}
			field.MouseLeftButtonDown += delegate(object o, MouseButtonEventArgs e)
			{
				if (e.OriginalSource == field && !drag)
				{
					int num5 = Nearby(e.GetPosition(field));
					if (num5 >= 0)
					{
						Start(num5, false, e);
					}
				}
			};
			field.MouseWheel += delegate(object o, MouseWheelEventArgs e)
			{
				if (e.OriginalSource == field)
				{
					Wheel(Nearby(e.GetPosition(field)), e);
				}
			};
			field.QueryCursor += delegate(object o, QueryCursorEventArgs e)
			{
				if (!drag && e.OriginalSource == field && Nearby(e.GetPosition(field)) >= 0)
				{
					e.Cursor = Cursors.SizeAll;
					e.Handled = true;
				}
			};
			Panel.SetZIndex(frame, -3);
			Border[] array = new Border[2] { horizontal, vertical };
			foreach (Border element2 in array)
			{
				field.Children.Add(element2);
				Panel.SetZIndex(element2, -1);
			}
			floating.Child = dragReadout;
			dragReadout.FontWeight = FontWeights.SemiBold;
			field.Children.Add(floating);
			Panel.SetZIndex(floating, 40);
			field.MouseMove += delegate(object o, MouseEventArgs e)
			{
				if (drag)
				{
					if (e.LeftButton != MouseButtonState.Pressed)
					{
						End(false);
					}
					else
					{
						Move(e.GetPosition(field), ControlDown());
					}
				}
			};
			field.MouseLeftButtonUp += delegate(object o, MouseButtonEventArgs e)
			{
				if (drag)
				{
					Move(e.GetPosition(field), ControlDown());
					End(true);
					e.Handled = true;
				}
			};
			field.LostMouseCapture += delegate
			{
				if (drag)
				{
					End(false);
				}
			};
			Win.Deactivated += delegate
			{
				if (drag)
				{
					End(false);
				}
			};
			Win.SizeChanged += delegate
			{
				if (drag)
				{
					End(false);
				}
			};
			Win.PreviewKeyUp += delegate(object o, KeyEventArgs e)
			{
				if (drag)
				{
					RefreshSnap(e);
				}
			};
			Win.PreviewKeyDown += delegate(object o, KeyEventArgs e)
			{
				if (e.Key == Key.Escape && e.IsRepeat)
				{
					e.Handled = true;
				}
				else if (drag)
				{
					if (e.Key == Key.Escape)
					{
						End(false);
					}
					else if (!e.IsRepeat)
					{
						RefreshSnap(e);
					}
					e.Handled = true;
				}
				else
				{
					bool flag = (Keyboard.Modifiers & ModifierKeys.Shift) != 0;
					if (!library.IsKeyboardFocusWithin && !scope.IsKeyboardFocusWithin)
					{
						if (ControlDown() && (e.Key == Key.Z || e.Key == Key.Y))
						{
							History(flag || e.Key == Key.Y);
							e.Handled = true;
						}
						else if (!font.IsKeyboardFocusWithin && !library.IsKeyboardFocusWithin)
						{
							int num5 = ((!flag) ? 1 : 8);
							switch (e.Key)
							{
							default:
								return;
							case Key.Left:
								Step(0, -num5);
								break;
							case Key.Right:
								Step(0, num5);
								break;
							case Key.Up:
								Step(1, -num5);
								break;
							case Key.Down:
								Step(1, num5);
								break;
							}
							e.Handled = true;
						}
					}
				}
			};
			Select(0);
		}

		private bool ControlDown()
		{
			return (Keyboard.Modifiers & ModifierKeys.Control) != 0;
		}

		private void RefreshSnap(KeyEventArgs e)
		{
			if (moved && (e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl))
			{
				Move(lastPointer, ControlDown());
			}
		}

		private double ViewScale()
		{
			if (!Win.IsAncestorOf(field))
			{
				return 1.0;
			}
			return Math.Max(0.01, field.TransformToAncestor(Win).TransformBounds(new Rect(0.0, 0.0, 1.0, 1.0)).Width);
		}

		private int Nearby(Point p)
		{
			if (pixel <= 0.0)
			{
				return -1;
			}
			double val = 13.0 / ViewScale();
			double num = double.PositiveInfinity;
			int result = -1;
			for (int i = 0; i < blocks.Length; i++)
			{
				Border border = blocks[i];
				if (border.Visibility != Visibility.Visible)
				{
					continue;
				}
				double num2 = border.Width * 0.5;
				double num3 = border.Height * 0.5;
				double num4 = Math.Abs(p.X - Canvas.GetLeft(border) - num2);
				double num5 = Math.Abs(p.Y - Canvas.GetTop(border) - num3);
				if (!(num4 > Math.Max(val, num2)) && !(num5 > Math.Max(val, num3)))
				{
					num4 = Math.Max(0.0, num4 - num2);
					num5 = Math.Max(0.0, num5 - num3);
					double num6 = num4 * num4 + num5 * num5;
					if (num6 < num)
					{
						result = i;
						num = num6;
					}
				}
			}
			return result;
		}

		private void Wheel(int id, MouseWheelEventArgs e)
		{
			if (!drag && id >= 0 && !Off(id) && e.Delta != 0)
			{
				Select(id);
				Step(2, (e.Delta > 0) ? 5 : (-5));
				e.Handled = true;
			}
		}

		private bool Off(int i)
		{
			if (i == 0)
			{
				return draftMap == "none";
			}
			return false;
		}

		private int Position(int i)
		{
			if (i != 0 || !Mini)
			{
				return Slot(draft, i);
			}
			return MiniSlot;
		}

		private void Select(int id)
		{
			current = id;
			field.Focus();
			Render();
		}

		private void Toggle(bool yes)
		{
			if (!syncing && !Off(current))
			{
				Change(delegate
				{
					draft[Slot(draft, current)].Visible = yes;
				});
			}
		}

		private void Record(string before)
		{
			if (!before.Contains("|"))
			{
				before = draftMap + "|" + before;
			}
			if (!(EditState() == before))
			{
				back.Push(before);
				forward.Clear();
			}
		}

		private string EditState()
		{
			return draftMap + "|" + Encode(draft);
		}

		private void Change(Action job)
		{
			if (!drag && !syncing)
			{
				string before = EditState();
				job();
				FitAll(draft);
				Record(before);
				Render();
			}
		}

		private void History(bool next)
		{
			Stack<string> stack = (next ? forward : back);
			Stack<string> stack2 = (next ? back : forward);
			if (!drag && stack.Count != 0)
			{
				stack2.Push(EditState());
				string[] array = stack.Pop().Split('|');
				draftMap = array[0];
				draft = Decode(array[1]);
				Render();
			}
		}

		private void DragTo(int x, int y)
		{
			Place place = draft[Position(current)];
			place.X = x;
			place.Y = y;
			Fit(draft, current, Mini, fullWidth);
			FollowCar(draft);
		}

		private int Mover(int i)
		{
			return (i == 4 && Behind(draft)) ? 6 : i;
		}

		private void Step(int k, int amount)
		{
			if (Off(current))
			{
				return;
			}
			current = Mover(current);
			Change(delegate
			{
				Place place = draft[Position(current)];
				if (k == 2)
				{
					draft[Slot(draft, current)].Size = Bound(draft[Slot(draft, current)].Size + amount, 70, 115);
				}
				else
				{
					DragTo(place.X + ((k == 0) ? amount : 0), place.Y + ((k == 1) ? amount : 0));
				}
			});
		}

		private Rect Spot(int id)
		{
			Rect result = BaseBox(id, draft[Slot(draft, id)].Size, Mini, fullWidth, draft);
			Place place = draft[Position(id)];
			result.Offset(place.X, place.Y);
			return result;
		}

		private void Start(int id, bool list, MouseButtonEventArgs e)
		{
			if (drag)
			{
				return;
			}
			if (Off(id) || pixel <= 0.0)
			{
				Select(id);
				return;
			}
			Point position = e.GetPosition(field);
			if (field.CaptureMouse())
			{
				Begin(id, list, position);
				e.Handled = true;
			}
		}

		private void Begin(int id, bool list, Point p)
		{
			Select(id);
			initial = Encode(draft);
			fromList = list;
			drag = true;
			down = p;
			moved = false;
			inside = false;
			double num = ViewScale();
			dragX = SystemParameters.MinimumHorizontalDragDistance / num;
			dragY = SystemParameters.MinimumVerticalDragDistance / num;
			Place place = draft[Position(Mover(id))];
			baseX = place.X;
			baseY = place.Y;
			field.Cursor = Cursors.SizeAll;
		}

		private void Move(Point p, bool free)
		{
			if (!drag || pixel <= 0.0)
			{
				return;
			}
			lastPointer = p;
			if (!moved && Math.Abs(p.X - down.X) < dragX && Math.Abs(p.Y - down.Y) < dragY)
			{
				return;
			}
			moved = true;
			gx = (gy = -1.0);
			double num = (p.X - ox) / pixel;
			double num2 = (p.Y - oy) / pixel;
			inside = !fromList || (num >= 0.0 && num <= fullWidth && num2 >= 0.0 && num2 <= 1600.0);
			if (!inside)
			{
				draft = Decode(initial);
				Render();
				return;
			}
			draft[Slot(draft, current)].Visible = true;
			current = Mover(current);
			Rect rect = BaseBox(current, draft[Slot(draft, current)].Size, Mini, fullWidth, draft);
			double num3 = (fromList ? (num - rect.Left - rect.Width * 0.5) : ((double)baseX + (p.X - down.X) / pixel));
			double num4 = (fromList ? (num2 - rect.Top - rect.Height * 0.5) : ((double)baseY + (p.Y - down.Y) / pixel));
			int num5 = (int)Math.Round(num3);
			int num6 = (int)Math.Round(num4);
			if (!free && snap.IsChecked == true)
			{
				num5 = SnapAxis(num3, rect.Left, rect.Width, true, out gx);
				num6 = SnapAxis(num4, rect.Top, rect.Height, false, out gy);
			}
			DragTo(num5, num6);
			Place place = draft[Position(current)];
			if (place.X != num5)
			{
				gx = -1.0;
			}
			if (place.Y != num6)
			{
				gy = -1.0;
			}
			Render();
		}

		private int SnapAxis(double desired, double origin, double length, bool across, out double guide)
		{
			double span = (across ? fullWidth : 1600.0);
			double best = Math.Min(24.0, 4.5 / pixel);
			double mark = -1.0;
			int answer = (int)Math.Round(desired);
			Action<double, double> action = delegate(double candidate, double line)
			{
				double num4 = Math.Abs(candidate - desired);
				if (!(num4 >= best))
				{
					int num5 = (int)Math.Round(candidate);
					if (SafeOffset(num5, origin, span - origin - length) == num5)
					{
						best = num4;
						answer = num5;
						mark = line;
					}
				}
			};
			action(0.0, origin);
			action((span - length) * 0.5 - origin, span * 0.5);
			action(8.0 - origin, 8.0);
			action(span - 8.0 - origin - length, span - 8.0);
			for (int num = 0; num < Keys.Length; num++)
			{
				if (num != current && draft[Slot(draft, num)].Visible && !Off(num))
				{
					Rect rect = Spot(num);
					double num2 = (across ? rect.Left : rect.Top);
					double num3 = (across ? rect.Right : rect.Bottom);
					action(num2 - origin, num2);
					action(num3 - origin - length, num3);
					action((num2 + num3 - length) * 0.5 - origin, (num2 + num3) * 0.5);
					action(num2 - 8.0 - origin - length, num2 - 8.0);
					action(num3 + 8.0 - origin, num3 + 8.0);
				}
			}
			guide = mark;
			return answer;
		}

		private void End(bool accept)
		{
			if (drag)
			{
				drag = false;
				gx = (gy = -1.0);
				if (accept && moved && inside)
				{
					Record(initial);
				}
				else
				{
					draft = Decode(initial);
				}
				if (field.IsMouseCaptured)
				{
					field.ReleaseMouseCapture();
				}
				field.Cursor = null;
				Render();
			}
		}

		private static void PositionBox(Border b, double x, double y, double w, double h)
		{
			b.Width = Math.Max(0.0, w);
			b.Height = Math.Max(0.0, h);
			Canvas.SetLeft(b, x);
			Canvas.SetTop(b, y);
		}

		private static bool Hit(Rect a, Rect b)
		{
			if (a.Left < b.Right && b.Left < a.Right && a.Top < b.Bottom)
			{
				return b.Top < a.Bottom;
			}
			return false;
		}

		private void Render()
		{
			syncing = true;
			Place place = Positioned(draft, current, Mini);
			show.IsChecked = place.Visible;
			show.IsEnabled = !Off(current);
			undo.IsEnabled = back.Count > 0;
			redo.IsEnabled = forward.Count > 0;
			font.Visibility = ((current != 6) ? Visibility.Collapsed : Visibility.Visible);
			UpdateProfile();
			if (LabEnabled)
			{
				UpdateLayers();
			}
			font.SelectedIndex = place.Font;
			label.Text = T(Captions[current]) + ((current == 0 && Mini) ? (" / " + T("Miniature")) : "") + (LabEnabled ? ("    ·    Layer " + Layer(draft, current) + " / 10") : "");
			numbers[0].Text = place.X.ToString();
			numbers[1].Text = place.Y.ToString();
			numbers[2].Text = place.Size + "%";
			pixel = Math.Max(0.0, Math.Min((field.ActualWidth - 4.0) / fullWidth, (field.ActualHeight - 4.0) / 1600.0));
			ox = (field.ActualWidth - pixel * fullWidth) / 2.0;
			oy = (field.ActualHeight - pixel * 1600.0) / 2.0;
			PositionBox(frame, ox, oy, fullWidth * pixel, 1600.0 * pixel);
			vertical.Visibility = ((!(gx >= 0.0)) ? Visibility.Collapsed : Visibility.Visible);
			horizontal.Visibility = ((!(gy >= 0.0)) ? Visibility.Collapsed : Visibility.Visible);
			PositionBox(vertical, ox + gx * pixel, oy, 1.0, 1600.0 * pixel);
			PositionBox(horizontal, ox, oy + gy * pixel, fullWidth * pixel, 1.0);
			Rect rect = Spot(current);
			List<string> list = new List<string>();
			Rect a = new Rect(fullWidth - 398.0, StatusTop + FeedRoom(draft) + 64.944 + 8.0, 390.0, 150.0);
			bool flag = current == 7 && place.Visible && Hit(a, rect);
			status.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			PositionBox(status, ox + a.X * pixel, oy + a.Y * pixel, a.Width * pixel, a.Height * pixel);
			if (flag)
			{
				list.Add(T("Online status"));
			}
			for (int i = 0; i < Keys.Length; i++)
			{
				Place place2 = Positioned(draft, i, Mini);
				Border border = blocks[i];
				Rect b = Spot(i);
				Button button = buttons[i];
				bool flag2 = place2.Visible && !Off(i);
				bool flag3 = i == current;
				button.Content = ((!flag2) ? "○  " : (flag3 ? "●  " : "")) + T(Captions[i]) + (place2.Changed ? "  *" : "");
				button.Foreground = Ink((!flag2) ? "#A6A1BD" : (flag3 ? "#80F8E4" : "#F7F1FF"));
				button.BorderBrush = Ink(flag3 ? "#37D8C5" : "#453167");
				button.Background = Ink(flag3 ? "#0B383E" : "#201A34");
				border.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
				Panel.SetZIndex(border, LabEnabled ? Layer(draft, i) : ((i != 0) ? (flag3 ? 20 : i) : 0));
				if (flag2 && !(pixel <= 0.0))
				{
					bool flag4 = !flag3 && place.Visible && !Off(current) && Hit(rect, b);
					if (flag4 && i + current == 1)
					{
						Rect rect2 = Spot(0);
						flag4 = Hit(Spot(1), new Rect(rect2.X + rect2.Width / 2.0 - 16.0, rect2.Y + rect2.Height / 2.0 - 16.0, 32.0, 32.0));
					}
					if (flag4)
					{
						list.Add(((!LabEnabled) ? "" : ((Layer(draft, current) > Layer(draft, i)) ? "In front of " : "Behind ")) + T(Captions[i]));
					}
					PositionBox(border, ox + b.X * pixel, oy + b.Y * pixel, b.Width * pixel, b.Height * pixel);
					border.CornerRadius = new CornerRadius((i >= 8) ? 80 : 3);
					names[i].Text = ((i == 0 && Mini) ? "▲" : ((i == 2) ? "•    |    •    |    •      N      •    |    •    |    •" : T(Captions[i])));
					border.BorderBrush = Ink(flag4 ? "#FFC585" : (flag3 ? "#63F7DB" : "#B699FF"));
					border.Background = Ink(flag3 ? "#C3115459" : (flag4 ? "#BD6B432C" : ((i == 0) ? "#9F244459" : "#E130274B")));
				}
			}
			bool flag5 = drag && moved && !inside;
			floating.Visibility = ((!drag || !moved || !inside) ? Visibility.Collapsed : Visibility.Visible);
			if (floating.Visibility == Visibility.Visible)
			{
				dragReadout.Text = T(Captions[current]) + "     X " + place.X + "    Y " + place.Y + "    /    " + place.Size + "%";
				floating.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double width = floating.DesiredSize.Width;
				double height = floating.DesiredSize.Height;
				double val = ox + (rect.Left + rect.Width * 0.5) * pixel - width * 0.5;
				double num = oy + rect.Top * pixel - height - 6.0;
				if (num < oy)
				{
					num = oy + rect.Bottom * pixel + 6.0;
				}
				Canvas.SetLeft(floating, Math.Max(ox, Math.Min(val, field.ActualWidth - ox - width)));
				Canvas.SetTop(floating, Math.Max(oy, Math.Min(num, field.ActualHeight - oy - height)));
			}
			notice.Foreground = Ink((list.Count > 0 || flag5) ? "#FFCC92" : "#C8C2DA");
			notice.Text = (Off(current) ? T("Return to the HUD tab to enable the map.") : (flag5 ? T("Drop inside the preview.") : ((!place.Visible) ? (T("Hidden") + "  ·  " + T("Drag back onto the preview to show.")) : ((list.Count > 0) ? ((LabEnabled ? "" : (T("May overlap") + " · ")) + string.Join("  ·  ", list.ToArray())) : ((drag && snap.IsChecked == true) ? T("Hold Ctrl to ignore snapping. Esc cancels.") : (drag ? T("Release to place. Esc cancels.") : T("Drag from the list or preview. Scroll to resize.")))))));
			notice.TextTrimming = TextTrimming.CharacterEllipsis;
			notice.ToolTip = notice.Text;
			syncing = false;
		}

		public void Save()
		{
			if (drag)
			{
				return;
			}
			try
			{
				StoreLayout();
				if (!TestMode)
				{
					Checks["huda"].IsChecked = true;
					UpdateButton();
					SetStatus(Find<Button>("ApplyBtn").IsEnabled ? "Layout saved. Press APPLY to use it." : "Layout saved.");
				}
				Win.Close();
			}
			catch (Exception ex)
			{
				if (TestMode)
				{
					throw;
				}
				notice.Text = StatusText(ex.Message);
			}
		}

		public void Exercise()
		{
			string pendingLayout = PendingLayout;
			Select(6);
			DragTo(-80, 32);
			Step(2, -5);
			Toggle(false);
			Select(0);
			Select(6);
			if (draft[6].Visible || draft[6].X != -80 || draft[6].Size != 95 || draft[6].Y != 32)
			{
				throw new Exception("Restore failed.");
			}
			Toggle(true);
			font.SelectedIndex = 1;
			if (draft[6].Font != 1)
			{
				throw new Exception("Font failed.");
			}
			for (int i = 0; i < Keys.Length; i++)
			{
				Select(i);
				Toggle(false);
				if (!Off(i) && blocks[i].Visibility != Visibility.Collapsed)
				{
					throw new Exception("Hide failed.");
				}
				Toggle(true);
			}
			if (PendingLayout != pendingLayout)
			{
				throw new Exception("Draft leaked.");
			}
			Select(0);
		}

		private static ComboBox Picker(double width)
		{
			ComboBox b = new ComboBox
			{
				Width = width,
				Height = 30.0,
				FontSize = 13.0,
				Foreground = Brush("#F6F3FF"),
				VerticalAlignment = VerticalAlignment.Center
			};
			ComboBox comboBox = Find<ComboBox>("VML_Language");
			b.Template = comboBox.Template;
			b.ItemContainerStyle = comboBox.ItemContainerStyle;
			b.ApplyTemplate();
			Action hideGlobe = delegate
			{
				Grid grid = ((VisualTreeHelper.GetChildrenCount(b) > 0) ? (VisualTreeHelper.GetChild(b, 0) as Grid) : null);
				if (grid == null)
				{
					return;
				}
				foreach (Grid item in from x in grid.Children.OfType<Grid>()
					where x.ColumnDefinitions.Count == 3
					select x)
				{
					item.ColumnDefinitions[0].Width = new GridLength(0.0);
					foreach (Grid item2 in item.Children.OfType<Grid>())
					{
						item2.Visibility = Visibility.Collapsed;
					}
				}
			};
			b.Loaded += delegate
			{
				hideGlobe();
			};
			hideGlobe();
			return b;
		}

		private void Defaults(bool behind)
		{
			Change(delegate
			{
				draft = Decode(behind ? "behind:0,0,100,1,1" : "");
			});
		}

		private void AddPresets(DockPanel body)
		{
			foreach (KeyValuePair<string, string> item in State.Where((KeyValuePair<string, string> x) => x.Key.StartsWith("cfg|hudPreset1|", StringComparison.Ordinal)))
			{
				string text = item.Key.Substring("cfg|hudPreset1|".Length);
				if (!ValidName(text))
				{
					continue;
				}
				try
				{
					Decode(item.Value);
					presets[text] = item.Value;
					string value;
					if (State.TryGetValue("cfg|hudMapPreset1|" + text, out value) && (value == "clear" || value == "terrain"))
					{
						presetMaps[text] = value;
					}
				}
				catch (InvalidDataException)
				{
				}
				catch (FormatException)
				{
				}
				catch (OverflowException)
				{
				}
			}
			DockPanel dockPanel = new DockPanel();
			StackPanel stackPanel = Row();
			left = Cmd(T("Left feed"), delegate
			{
				Defaults(false);
			});
			right = Cmd(T("VHO layout"), delegate
			{
				Defaults(true);
			});
			left.Visibility = Visibility.Collapsed;
			left.ToolTip = "Reset everything to the left skill feed. Undo is available.";
			right.ToolTip = T("Put every piece back where VHO has it. Undo works.");
			active.FontWeight = FontWeights.SemiBold;
			active.Margin = new Thickness(10.0, 0.0, 0.0, 0.0);
			active.TextTrimming = TextTrimming.CharacterEllipsis;
			stackPanel.Children.Add(right);
			stackPanel.Children.Add(left);
			Docked(dockPanel, stackPanel, Dock.Left);
			StackPanel stackPanel2 = Row();
			library.Margin = new Thickness(8.0, 0.0, 7.0, 0.0);
			library.ToolTip = "Choose a saved preset and click Load.";
			stackPanel2.Children.Add(Text("Presets", 13, "#CEC3E7"));
			stackPanel2.Children.Add(library);
			loadPreset = Cmd("Load", delegate
			{
				LoadPreset();
			});
			stackPanel2.Children.Add(loadPreset);
			stackPanel2.Children.Add(Cmd("Save as…", NamePreset));
			deletePreset = Cmd("Delete", delegate
			{
				string text2 = library.SelectedItem as string;
				if (text2 != null && presets.ContainsKey(text2) && MessageBox.Show(Win, "Remove “" + text2 + "” from your presets?", "Delete preset", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes)
				{
					presets.Remove(text2);
					presetMaps.Remove(text2);
					bankDirty = true;
					RefreshLibrary(null);
					Render();
				}
			});
			stackPanel2.Children.Add(deletePreset);
			Docked(dockPanel, stackPanel2, Dock.Right);
			dockPanel.Children.Add(active);
			Border border = new Border();
			border.Child = dockPanel;
			border.Background = Ink("#181228");
			border.BorderBrush = Ink("#42355F");
			border.BorderThickness = new Thickness(1.0);
			border.CornerRadius = new CornerRadius(6.0);
			border.Padding = new Thickness(8.0, 7.0, 3.0, 7.0);
			border.Margin = new Thickness(0.0, 0.0, 0.0, 12.0);
			Border e = border;
			Docked(body, e, Dock.Top);
			savedHint.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
			RefreshLibrary(null);
		}

		private static bool ValidName(string k)
		{
			if (!string.IsNullOrWhiteSpace(k) && k.Length <= 24 && k == k.Trim() && !k.Any(char.IsControl) && !k.Contains("|"))
			{
				return !new string[5] { "Default Left", "Default Right", "Custom Left", "Custom Right", "No presets yet" }.Contains(k, StringComparer.OrdinalIgnoreCase);
			}
			return false;
		}

		private void RefreshLibrary(string select)
		{
			library.Items.Clear();
			foreach (string key in presets.Keys)
			{
				library.Items.Add(key);
			}
			bool flag = presets.Count > 0;
			if (!flag)
			{
				library.Items.Add("No presets yet");
			}
			ComboBox comboBox = library;
			Button button = loadPreset;
			bool flag2 = (deletePreset.IsEnabled = flag);
			bool isEnabled = (button.IsEnabled = flag2);
			comboBox.IsEnabled = isEnabled;
			library.SelectedIndex = ((select != null && library.Items.Contains(select)) ? library.Items.IndexOf(select) : 0);
		}

		private void StagePreset(string k)
		{
			if (!ValidName(k))
			{
				throw new InvalidDataException("Choose a new preset name.");
			}
			if (!presets.ContainsKey(k) && presets.Count >= 10)
			{
				throw new InvalidDataException(FormatUI("You can keep up to {0}. Delete one first.", 10));
			}
			string text = Encode(draft);
			Decode(text);
			presets[k] = text;
			presetMaps[k] = draftMap;
			bankDirty = true;
			RefreshLibrary(presets.Keys.First((string x) => string.Equals(x, k, StringComparison.OrdinalIgnoreCase)));
			Render();
		}

		private void LoadPreset()
		{
			string k = library.SelectedItem as string;
			string v;
			if (k != null && presets.TryGetValue(k, out v))
			{
				Change(delegate
				{
					draft = Decode(v);
					draftMap = (presetMaps.ContainsKey(k) ? presetMaps[k] : "terrain");
				});
			}
		}

		private void NamePreset()
		{
			Window d = new Window
			{
				Title = "Save preset",
				Owner = Win,
				WindowStartupLocation = WindowStartupLocation.CenterOwner,
				SizeToContent = SizeToContent.WidthAndHeight,
				ResizeMode = ResizeMode.NoResize,
				Background = Brush("#110C1E"),
				ShowInTaskbar = false
			};
			StackPanel stackPanel = new StackPanel();
			stackPanel.Width = 340.0;
			stackPanel.Margin = new Thickness(20.0);
			StackPanel stackPanel2 = stackPanel;
			stackPanel2.Children.Add(Text("Name this layout", 18, "#FFFFFF"));
			TextBox input = new TextBox
			{
				FontSize = 15.0,
				MaxLength = 24,
				Foreground = Brush("#FFFFFF"),
				Background = Brush("#231A38"),
				BorderBrush = Brush("#9165D4"),
				Padding = new Thickness(9.0, 6.0, 9.0, 6.0),
				Margin = new Thickness(0.0, 12.0, 0.0, 8.0)
			};
			stackPanel2.Children.Add(input);
			TextBlock help = Text("Try Drift, Race or Testing.", 13, "#C5BED6");
			help.TextWrapping = TextWrapping.Wrap;
			stackPanel2.Children.Add(help);
			StackPanel stackPanel3 = Row();
			stackPanel3.Margin = new Thickness(0.0, 15.0, 0.0, 0.0);
			Button ok = Cmd("Add preset", delegate
			{
				StagePreset(input.Text.Trim());
				d.DialogResult = true;
			});
			ok.IsEnabled = false;
			ok.IsDefault = true;
			ok.Style = (Style)W.FindResource("Primary");
			input.TextChanged += delegate
			{
				string text = input.Text.Trim();
				ok.IsEnabled = ValidName(text);
				ok.Content = (presets.ContainsKey(text) ? "Replace preset" : "Add preset");
				help.Text = (presets.ContainsKey(text) ? "This replaces the named preset when you save." : (ok.IsEnabled ? "Save layout to keep your presets." : "Use a unique name of up to 24 characters."));
			};
			stackPanel3.Children.Add(ok);
			Button button = Cmd("Cancel", delegate
			{
				d.Close();
			});
			button.IsCancel = true;
			stackPanel3.Children.Add(button);
			stackPanel2.Children.Add(stackPanel3);
			d.Content = stackPanel2;
			d.Loaded += delegate
			{
				input.Focus();
			};
			d.ShowDialog();
		}

		private void UpdateProfile()
		{
			string value = Encode(draft);
			string key = presets.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == value && (!presetMaps.ContainsKey(x.Key) || presetMaps[x.Key] == draftMap)).Key;
			active.Text = LayoutName(value) + ((key == null) ? "" : ("  ·  " + key));
			active.ToolTip = active.Text;
			left.Background = Ink((value == "") ? "#114343" : "#211A36");
			right.Background = Ink((value == "behind:0,0,100,1,1") ? "#114343" : "#211A36");
			savedHint.Text = (bankDirty ? T("Save layout to keep your presets.") : ((value != PendingLayout || draftMap != PendingMap) ? T("Unsaved changes") : ((Checks["huda"].IsChecked != true) ? T("Save layout and select the HUD for Apply.") : T("Save layout, then Apply."))));
		}

		private void StoreLayout()
		{
			CheckRecordOrReload();
			Dictionary<string, string> state = State;
			try
			{
				if (bankDirty)
				{
					State = new Dictionary<string, string>(state, state.Comparer);
					foreach (string item in state.Keys.Where((string k) => k.StartsWith("cfg|hudPreset1|", StringComparison.Ordinal) || k.StartsWith("cfg|hudMapPreset1|", StringComparison.Ordinal)))
					{
						State.Remove(item);
					}
					foreach (KeyValuePair<string, string> preset in presets)
					{
						State["cfg|hudPreset1|" + preset.Key] = preset.Value;
						if (presetMaps.ContainsKey(preset.Key))
						{
							State["cfg|hudMapPreset1|" + preset.Key] = presetMaps[preset.Key];
						}
					}
				}
				StageLayout(Encode(draft), draftMap, bankDirty);
				bankDirty = false;
			}
			catch
			{
				State = state;
				throw;
			}
		}

		private static Border Card(UIElement child)
		{
			Border border = new Border();
			border.Background = Brush("#171328");
			border.BorderBrush = Brush("#443559");
			border.BorderThickness = new Thickness(1.0);
			border.CornerRadius = new CornerRadius(8.0);
			border.Padding = new Thickness(17.0, 13.0, 17.0, 13.0);
			border.Child = child;
			return border;
		}

		private static TextBlock Heading(string title)
		{
			TextBlock textBlock = Text(title, 15, "#6AF1DB");
			textBlock.FontWeight = FontWeights.Bold;
			textBlock.Margin = new Thickness(0.0, 3.0, 0.0, 9.0);
			return textBlock;
		}

		private static string SwapRow(string order, int i, int id)
		{
			char[] array = order.ToCharArray();
			int num = order.ToUpperInvariant().IndexOf((char)(65 + id));
			char c = array[i];
			array[i] = array[num];
			array[num] = c;
			return new string(array);
		}

		private static string ToggleRow(string order, int i)
		{
			char[] array = order.ToCharArray();
			char c = array[i];
			if (char.IsUpper(c) && order.Count(char.IsUpper) == 1)
			{
				return order;
			}
			array[i] = (char.IsUpper(c) ? char.ToLowerInvariant(c) : char.ToUpperInvariant(c));
			return new string(array);
		}

		private void OpenStyle()
		{
			Window window = new Window();
			window.Title = "HUD Customizer  ·  Text & stats";
			window.Owner = Win;
			window.ShowInTaskbar = false;
			window.Width = Math.Min(1050.0, SystemParameters.WorkArea.Width);
			window.Height = Math.Min(728.0, SystemParameters.WorkArea.Height);
			window.MinWidth = 530.0;
			window.MinHeight = 410.0;
			window.Background = Brush("#0D0B17");
			window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
			window.FontFamily = Win.FontFamily;
			Window window2 = window;
			window2.Resources.MergedDictionaries.Add(W.Resources);
			window2.Content = StylePage(window2);
			window2.ShowDialog();
		}

		private Viewbox StylePage(Window dialog)
		{
			Place[] temp = Decode(Encode(draft));
			TextSettings setting = Look(temp);
			DockPanel dockPanel = new DockPanel();
			dockPanel.Width = 948.0;
			dockPanel.Height = 631.0;
			dockPanel.Margin = new Thickness(19.0);
			DockPanel dockPanel2 = dockPanel;
			DockPanel dockPanel3 = new DockPanel();
			dockPanel3.Margin = new Thickness(0.0, 0.0, 0.0, 14.0);
			DockPanel dockPanel4 = dockPanel3;
			Docked(dockPanel4, Text("FH6 fonts & live values only", 14, "#BAB2CF"), Dock.Right);
			dockPanel4.Children.Add(Text("Text & stats", 23, "#F6F4FF"));
			Docked(dockPanel2, dockPanel4, Dock.Top);
			DockPanel dockPanel5 = new DockPanel();
			dockPanel5.Margin = new Thickness(0.0, 14.0, 0.0, 0.0);
			DockPanel dockPanel6 = dockPanel5;
			Docked(dockPanel2, dockPanel6, Dock.Bottom);
			Button button = Cmd("Keep changes", delegate
			{
				Change(delegate
				{
					draft = temp;
				});
				dialog.DialogResult = true;
			});
			button.Style = (Style)W.FindResource("Primary");
			Docked(dockPanel6, button, Dock.Right);
			Button button2 = Cmd("Cancel", delegate
			{
				dialog.Close();
			});
			button2.IsCancel = true;
			Docked(dockPanel6, button2, Dock.Right);
			StackPanel stackPanel = new StackPanel();
			Border border = Card(stackPanel);
			border.Width = 443.0;
			border.Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
			Docked(dockPanel2, border, Dock.Left);
			StackPanel stackPanel2 = new StackPanel();
			dockPanel2.Children.Add(Card(stackPanel2));
			bool refresh = false;
			Dictionary<int, ComboBox> picks = new Dictionary<int, ComboBox>();
			Action<StackPanel, string, int, string[]> action = delegate(StackPanel host, string title, int id, string[] choices)
			{
				DockPanel dockPanel7 = new DockPanel
				{
					Height = 38.0
				};
				ComboBox box = Picker(208.0);
				foreach (string newItem2 in choices)
				{
					box.Items.Add(newItem2);
				}
				Docked(dockPanel7, box, Dock.Right);
				dockPanel7.Children.Add(Text(title, 14, "#DFDAF0"));
				host.Children.Add(dockPanel7);
				box.SelectionChanged += delegate
				{
					if (!refresh && box.SelectedIndex >= 0)
					{
						if (id == 9)
						{
							temp[6].Font = box.SelectedIndex;
						}
						else
						{
							setting.Values[id] = box.SelectedIndex;
						}
					}
				};
				picks.Add(id, box);
			};
			string[] arg = new string[3] { "Game default", "Soft shadow", "No shadow" };
			stackPanel.Children.Add(Heading("CAR CARD"));
			action(stackPanel, "Make font", 0, new string[2] { "Horizon C", "Horizon A" });
			action(stackPanel, "Second line", 1, new string[3] { "Model name", "Model year", "Performance index" });
			action(stackPanel, "Second line font", 9, new string[2] { "Horizon C", "Horizon A" });
			action(stackPanel, "Text effect  ·  test", 5, arg);
			TextBlock textBlock = Heading("SKILL FEED");
			textBlock.Margin = new Thickness(0.0, 17.0, 0.0, 8.0);
			stackPanel.Children.Add(textBlock);
			action(stackPanel, "Skill details", 4, new string[3] { "Name and points", "Name only", "Points only" });
			action(stackPanel, "Skill name font", 2, new string[3] { "Horizon C", "Horizon A", "Moire" });
			action(stackPanel, "Score font", 3, new string[3] { "Moire", "Horizon A", "Horizon C" });
			action(stackPanel, "Text effect  ·  test", 6, arg);
			TextBlock textBlock2 = Text("Shadows affect the letters only. The car image, outlines and existing score animations stay in place.", 13, "#BEB4D2");
			textBlock2.TextWrapping = TextWrapping.Wrap;
			textBlock2.Margin = new Thickness(0.0, 18.0, 0.0, 0.0);
			stackPanel.Children.Add(textBlock2);
			stackPanel2.Children.Add(Heading("MY CARS   /   STAT ROWS"));
			TextBlock textBlock3 = Text("Pick a stat to swap rows. Click Shown to hide a row.", 13, "#C5BADA");
			textBlock3.Margin = new Thickness(0.0, 0.0, 0.0, 10.0);
			stackPanel2.Children.Add(textBlock3);
			ComboBox[] rows = new ComboBox[9];
			Button[] hide = new Button[9];
			Action sync = delegate
			{
				refresh = true;
				foreach (KeyValuePair<int, ComboBox> item in picks)
				{
					item.Value.SelectedIndex = ((item.Key == 9) ? temp[6].Font : setting.Values[item.Key]);
				}
				for (int i = 0; i < 9; i++)
				{
					char c = setting.Order[i];
					bool flag = char.IsUpper(c);
					rows[i].SelectedIndex = char.ToUpperInvariant(c) - 65;
					rows[i].Opacity = (flag ? 1.0 : 0.6);
					hide[i].Content = (flag ? "Shown" : "Hidden");
					hide[i].Foreground = Ink(flag ? "#7EF9E6" : "#BDADCE");
					hide[i].IsEnabled = !flag || setting.Order.Count(char.IsUpper) > 1;
				}
				refresh = false;
			};
			for (int num = 0; num < 9; num++)
			{
				int slot = num;
				StackPanel stackPanel3 = Row();
				stackPanel3.Height = 37.0;
				TextBlock textBlock4 = Text((num + 1).ToString("00"), 13, "#AA98CF");
				textBlock4.Width = 37.0;
				stackPanel3.Children.Add(textBlock4);
				ComboBox choice = (rows[num] = Picker(253.0));
				string[] array = stats;
				foreach (string newItem in array)
				{
					choice.Items.Add(newItem);
				}
				choice.SelectionChanged += delegate
				{
					if (!refresh && choice.SelectedIndex >= 0)
					{
						setting.Order = SwapRow(setting.Order, slot, choice.SelectedIndex);
						sync();
					}
				};
				stackPanel3.Children.Add(choice);
				Button button3 = (hide[num] = Cmd("Shown", delegate
				{
					setting.Order = ToggleRow(setting.Order, slot);
					sync();
				}));
				button3.Width = 113.0;
				button3.Margin = new Thickness(12.0, 0.0, 0.0, 0.0);
				button3.Padding = new Thickness(5.0, 3.0, 5.0, 3.0);
				stackPanel3.Children.Add(button3);
				stackPanel2.Children.Add(stackPanel3);
			}
			action(stackPanel2, "Stat font", 7, new string[2] { "Horizon A", "Horizon C" });
			action(stackPanel2, "Text effect  ·  test", 8, arg);
			Button e = Cmd("Reset text & stats", delegate
			{
				temp[6].Font = 0;
				setting = (temp[Slots.Length].Typography = new TextSettings());
				sync();
			});
			Docked(dockPanel6, e, Dock.Left);
			dockPanel6.Children.Add(Text("   Keep changes, then save the layout.", 13, "#BDB6D3"));
			sync();
			Viewbox viewbox = new Viewbox();
			viewbox.Stretch = Stretch.Uniform;
			viewbox.Child = dockPanel2;
			return viewbox;
		}

		private void AddLayerTools(StackPanel controls)
		{
			StackPanel stackPanel = Row();
			scope.Margin = new Thickness(0.0, 0.0, 8.0, 0.0);
			scope.SelectionChanged += delegate
			{
				if (!syncing && scope.SelectedIndex >= 0)
				{
					UpdateLayers();
				}
			};
			stackPanel.Children.Add(scope);
			string[] array = new string[4] { "Bring to front", "Move forward", "Move backward", "Send to back" };
			for (int num = 0; num < 4; num++)
			{
				int action = num;
				Button button = (moves[num] = Cmd(array[num], delegate
				{
					MoveLayer(action);
				}));
				button.Padding = new Thickness(8.0, 4.0, 8.0, 4.0);
				button.FontSize = 13.0;
				stackPanel.Children.Add(button);
			}
			resetLayers = Cmd("Reset layers", delegate
			{
				Change(delegate
				{
					draft[Slots.Length].Layers = null;
				});
			});
			resetLayers.ToolTip = "Restore the original draw order for this side. Keep positions, sizes and text.";
			resetLayers.Padding = new Thickness(8.0, 4.0, 8.0, 4.0);
			resetLayers.FontSize = 13.0;
			stackPanel.Children.Add(resetLayers);
			controls.Children.Add(stackPanel);
			groupInfo.Margin = new Thickness(1.0, 4.0, 0.0, 0.0);
			controls.Children.Add(groupInfo);
			dragInfo.Margin = new Thickness(1.0, 1.0, 0.0, 0.0);
			controls.Children.Add(dragInfo);
		}

		private char SelectedCode(int level)
		{
			switch (level)
			{
			case 0:
				return "NNNESECDEN"[current];
			case 1:
				if (current != 9)
				{
					return 'A';
				}
				return 'M';
			default:
				return (char)(48 + current);
			}
		}

		private void UpdateLayers()
		{
			if (resetLayers == null)
			{
				return;
			}
			dragInfo.Text = "Drag & resize    ·    " + dragNotes[current];
			if (scopeItem != current)
			{
				scopeItem = current;
				object obj;
				if (current > 2)
				{
					if (current != 9)
					{
						if (!"853".Contains((char)(48 + current)))
						{
							int[] array = new int[1];
							obj = array;
						}
						else
						{
							obj = new int[2] { 3, 0 };
						}
					}
					else
					{
						obj = new int[2] { 1, 0 };
					}
				}
				else
				{
					obj = new int[3] { 2, 1, 0 };
				}
				scopes = (int[])obj;
				scope.Items.Clear();
				int[] array2 = scopes;
				foreach (int num in array2)
				{
					scope.Items.Add(scopeTitles[num]);
				}
				scope.SelectedIndex = 0;
			}
			if (scope.SelectedIndex >= 0)
			{
				int num2 = scopes[scope.SelectedIndex];
				string text = Band(OrderOf(draft), num2);
				char c = SelectedCode(num2);
				int num3 = text.IndexOf(c);
				scope.IsEnabled = scopes.Length > 1 && !Off(current);
				Button obj2 = moves[0];
				bool isEnabled = (moves[1].IsEnabled = num3 < text.Length - 1 && !Off(current));
				obj2.IsEnabled = isEnabled;
				Button obj3 = moves[2];
				bool isEnabled2 = (moves[3].IsEnabled = num3 > 0 && !Off(current));
				obj3.IsEnabled = isEnabled2;
				resetLayers.IsEnabled = OrderOf(draft) != NativeOrder(draft);
				object obj4;
				switch (num2)
				{
				default:
					obj4 = ((c == 'N') ? "Moves the map, GPS / FORZALINK, compass, speedometer, spinner and convertible indicator." : ((c == 'E') ? "Moves radar, rear arc, leaderboard, race HUD, warnings and other event displays." : ((c == 'D') ? "Moves the entire status panel, including network alerts, events, radio and rewards." : ((c == 'S' && !Behind(draft)) ? "Moves the skill panel, skill song and tokens together." : ("Moves the " + groupLabels[current].ToLowerInvariant() + " relative to the other HUD groups.")))));
					break;
				case 1:
					obj4 = "Minimap, GPS / FORZALINK and compass move together relative to the speedometer.";
					break;
				case 3:
					obj4 = "Radar, race panel and leaderboard move within the event group.";
					break;
				case 2:
					obj4 = "Minimap, GPS / FORZALINK and compass move independently here.";
					break;
				}
				string text2 = (string)obj4;
				groupInfo.Text = ((num2 == 0) ? groupLabels[current] : scopeTitles[num2]) + "   " + (num3 + 1) + " / " + text.Length + "    ·    " + text2;
			}
		}

		private void MoveLayer(int action)
		{
			if (!drag && scope.SelectedIndex >= 0 && moves[action].IsEnabled)
			{
				int num = scopes[scope.SelectedIndex];
				string text = OrderOf(draft);
				string text2 = Band(text, num);
				char value = SelectedCode(num);
				int num2 = text2.IndexOf(value);
				int num3;
				switch (action)
				{
				default:
					num3 = 0;
					break;
				case 2:
					num3 = num2 - 1;
					break;
				case 1:
					num3 = num2 + 1;
					break;
				case 0:
					num3 = text2.Length - 1;
					break;
				}
				int num4 = num3;
				string next = text.Remove(Starts[num] + num2, 1).Insert(Starts[num] + num4, value.ToString());
				Change(delegate
				{
					draft[Slots.Length].Layers = ((next == NativeOrder(draft)) ? null : next);
				});
			}
		}
	}

	[ComImport]
	[Guid("2e941141-7f97-4756-ba1d-9decde894a3d")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface IApplicationActivationManager
	{
		[PreserveSig]
		int ActivateApplication([MarshalAs(UnmanagedType.LPWStr)] string id, [MarshalAs(UnmanagedType.LPWStr)] string args, uint flags, out uint pid);
	}

	private sealed class TextSettings
	{
		public int[] Values = new int[9];

		public string Order = "ABCDEFGHI";

		public static TextSettings Parse(string input)
		{
			TextSettings textSettings = new TextSettings();
			int[] array = new int[9] { 1, 2, 2, 2, 2, 2, 2, 1, 2 };
			if (input.Length != 18)
			{
				throw new InvalidDataException("Invalid text options.");
			}
			for (int i = 0; i < 9; i++)
			{
				int num = input[i] - 48;
				if (num < 0 || num > array[i])
				{
					throw new InvalidDataException("Unknown text option.");
				}
				textSettings.Values[i] = num;
			}
			textSettings.Order = input.Substring(9);
			if (textSettings.Order.Any((char c) => "ABCDEFGHIabcdefghi".IndexOf(c) < 0) || new string((from c in textSettings.Order.ToUpperInvariant()
				orderby c
				select c).ToArray()) != "ABCDEFGHI" || !textSettings.Order.Any(char.IsUpper))
			{
				throw new InvalidDataException("Invalid stat selection.");
			}
			return textSettings;
		}

		public string Pack()
		{
			return new string(Values.Select((int n) => (char)(48 + n)).ToArray()) + Order;
		}
	}

	private sealed class NativeNode
	{
		public NativeNode Parent;

		public string Name;

		public string Kind;

		public int At;

		public int Rank = -1;

		public NativeNode Under(NativeNode host)
		{
			NativeNode nativeNode = this;
			while (nativeNode != null && nativeNode.Parent != host)
			{
				nativeNode = nativeNode.Parent;
			}
			if (nativeNode == null || host == null)
			{
				throw new InvalidDataException("HUD layer host changed.");
			}
			return nativeNode;
		}
	}

	private sealed class MaterialEdit
	{
		internal readonly int At;

		internal readonly int Remove;

		internal readonly byte[] Data;

		internal MaterialEdit(int at, int remove, string value)
		{
			At = at;
			Remove = remove;
			Data = Convert.FromBase64String(value);
		}
	}

	private sealed class VehicleFile
	{
		internal readonly string Member;

		internal readonly string Input;

		internal readonly string Output;

		internal readonly string PreviousOutput;

		internal readonly int Length;

		internal readonly MaterialEdit[] Edits;

		internal readonly Func<byte[], byte[]> Transform;

		internal VehicleFile(string member, string input, string output, int length, params MaterialEdit[] edits)
			: this(member, input, output, null, length, edits)
		{
		}

		internal VehicleFile(string member, string input, string output, string previousOutput, int length, params MaterialEdit[] edits)
		{
			Member = member;
			Input = input;
			Output = output;
			PreviousOutput = previousOutput;
			Length = length;
			Edits = edits;
		}

		internal VehicleFile(string member, string input, string output, int length, Func<byte[], byte[]> transform)
			: this(member, input, output, length)
		{
			Transform = transform;
		}

		internal bool RecognizesOutput(string hash)
		{
			if (!string.Equals(hash, Output, StringComparison.OrdinalIgnoreCase))
			{
				if (PreviousOutput != null)
				{
					return string.Equals(hash, PreviousOutput, StringComparison.OrdinalIgnoreCase);
				}
				return false;
			}
			return true;
		}

		internal byte[] Generate(ZipArchive stock)
		{
			ZipArchiveEntry entry = stock.GetEntry(Member);
			if (entry == null || entry.Length <= 0 || entry.Length > 8388608)
			{
				throw new InvalidDataException("Missing original model. " + Member);
			}
			byte[] array = new byte[(int)entry.Length];
			using (Stream stream = entry.Open())
			{
				ReadFull(stream, array, 0, array.Length);
				if (stream.ReadByte() != -1)
				{
					throw new InvalidDataException("Unexpected model length.");
				}
			}
			if (Sha(array) != Input)
			{
				throw new InvalidDataException("Original model changed. " + Member);
			}
			if (Transform != null)
			{
				return VerifyOutput(Transform(array));
			}
			using (MemoryStream memoryStream = new MemoryStream(Length))
			{
				int num = 0;
				MaterialEdit[] edits = Edits;
				foreach (MaterialEdit materialEdit in edits)
				{
					if (materialEdit.At < num || materialEdit.Remove < 0 || materialEdit.At > array.Length - materialEdit.Remove)
					{
						throw new InvalidDataException("Invalid material edit.");
					}
					memoryStream.Write(array, num, materialEdit.At - num);
					memoryStream.Write(materialEdit.Data, 0, materialEdit.Data.Length);
					num = materialEdit.At + materialEdit.Remove;
				}
				memoryStream.Write(array, num, array.Length - num);
				return VerifyOutput(memoryStream.ToArray());
			}
		}

		private byte[] VerifyOutput(byte[] output)
		{
			if (output.Length != Length || Sha(output) != Output)
			{
				throw new InvalidDataException("Vehicle verification failed. " + Member);
			}
			return output;
		}
	}

	private sealed class Vehicle
	{
		internal readonly string Id;

		internal readonly string Car;

		internal readonly string ExternalId;

		internal readonly string Stock;

		internal readonly Dictionary<string, VehicleFile> Files = new Dictionary<string, VehicleFile>();

		internal bool Owned
		{
			get
			{
				return Files.Keys.Any(State.ContainsKey);
			}
		}

		internal string OtherArchive
		{
			get
			{
				return Target("mediapc/cars/" + Car + ".zip");
			}
		}

		internal string CompanionReceipt
		{
			get
			{
				string text = Sha(Encoding.UTF8.GetBytes(Root.TrimEnd('\\', '/').ToLowerInvariant())).Substring(0, 20);
				string text2 = (TestMode ? System.IO.Path.Combine(HomeDir, "companion") : System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ViBECHECK", "VehicleAppearance"));
				return System.IO.Path.Combine(text2, text, "backups", "installed", ExternalId + ".json");
			}
		}

		internal string Archive
		{
			get
			{
				return Target("media/cars/" + Car + ".zip");
			}
		}

		internal Vehicle(string id, string car, string externalId, string stock, params VehicleFile[] files)
		{
			Id = id;
			Car = car;
			ExternalId = externalId;
			Stock = stock;
			foreach (VehicleFile vehicleFile in files)
			{
				Files.Add("mediapc/cars/" + car + "/" + vehicleFile.Member, vehicleFile);
			}
		}

		internal bool Supported()
		{
			if (!PlainVehiclePath(Archive))
			{
				return false;
			}
			return string.Equals(ReviewHash(Archive), Stock, StringComparison.OrdinalIgnoreCase);
		}

		internal void Stage(HashSet<string> missing, VehiclePlan plan)
		{
			if (missing.Count == 0)
			{
				return;
			}
			using (ZipArchive stock = ZipFile.OpenRead(Archive))
			{
				foreach (string item in missing)
				{
					plan.Add.Add(item, Files[item].Generate(stock));
				}
			}
		}
	}

	private sealed class VehiclePlan
	{
		internal readonly Dictionary<string, byte[]> Add = new Dictionary<string, byte[]>();

		internal readonly Dictionary<string, byte[]> Remove = new Dictionary<string, byte[]>();

		internal readonly List<string> Forget = new List<string>();

		private static void CreateNew(string path, byte[] data)
		{
			if (PlainVehiclePath(path))
			{
				throw new IOException("Vehicle file already exists. " + System.IO.Path.GetFileName(path));
			}
			string directoryName = System.IO.Path.GetDirectoryName(path);
			Directory.CreateDirectory(directoryName);
			string text = path + "." + Guid.NewGuid().ToString("N").Substring(0, 8) + ".tmp";
			try
			{
				using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None))
				{
					fileStream.Write(data, 0, data.Length);
				}
				if (ShaFile(text) != Sha(data))
				{
					throw new IOException("Car file failed verification.");
				}
				File.Move(text, path);
			}
			finally
			{
				if (File.Exists(text))
				{
					File.Delete(text);
				}
			}
		}

		private static void RemoveOwned(string path, string expected)
		{
			if (!PlainVehiclePath(path) || FpFile(path) != expected)
			{
				throw new IOException("Vehicle file changed during APPLY. " + System.IO.Path.GetFileName(path));
			}
			File.Delete(path);
		}

		internal void Commit(ref int put, ref int took)
		{
			if (Add.Count == 0 && Forget.Count == 0)
			{
				return;
			}
			Dictionary<string, string> state = new Dictionary<string, string>(State);
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			try
			{
				foreach (KeyValuePair<string, byte[]> item in Add)
				{
					byte[] value;
					if (Remove.TryGetValue(item.Key, out value))
					{
						if (Sha(value) != State[item.Key])
						{
							throw new IOException("Material record changed.");
						}
						RemoveOwned(Target(item.Key), State[item.Key]);
						list2.Add(item.Key);
					}
					CreateNew(Target(item.Key), item.Value);
					list.Add(item.Key);
					State[item.Key] = Sha(item.Value);
				}
				foreach (string item2 in Remove.Keys.Where((string key) => !Add.ContainsKey(key)))
				{
					if (Sha(Remove[item2]) != State[item2])
					{
						throw new IOException("Vehicle backup verification failed.");
					}
					RemoveOwned(Target(item2), State[item2]);
					list2.Add(item2);
				}
				foreach (string item3 in Forget)
				{
					State.Remove(item3);
				}
				foreach (string extra in CarExtras.Where(Add.ContainsKey))
				{
					if (FpFile(Target(extra)) != State[extra])
					{
						throw new IOException("Car file failed verification. " + System.IO.Path.GetFileName(extra));
					}
				}
				foreach (Vehicle value2 in Vehicles.Values)
				{
					if (value2.Owned && VehicleStatus(value2) != "INSTALLED")
					{
						throw new IOException("Vehicle verification failed. " + value2.Car);
					}
				}
				SaveState();
			}
			catch
			{
				State = state;
				foreach (string item4 in list)
				{
					RemoveOwned(Target(item4), Sha(Add[item4]));
				}
				foreach (string item5 in list2)
				{
					CreateNew(Target(item5), Remove[item5]);
				}
				foreach (string key in Add.Keys)
				{
					PruneEmpty(System.IO.Path.GetDirectoryName(Target(key)));
				}
				SaveState();
				throw;
			}
			put += list.Count;
			took += list2.Count;
			foreach (string item6 in Forget)
			{
				PruneEmpty(System.IO.Path.GetDirectoryName(Target(item6)));
			}
		}
	}

	private sealed class ReceiptFile
	{
		public string Action { get; set; }

		public string RelPath { get; set; }

		public string DeployedSHA256 { get; set; }
	}

	private sealed class ReceiptData
	{
		public string ModName { get; set; }

		public ReceiptFile[] Files { get; set; }
	}

	private sealed class HudPick
	{
		public string Id;

		public string Title;

		public string Caption;

		public string Layout;

		public string Map;

		public bool Translate;
	}

	private const string MenuBank = "media/audio/fmodbanks/GLB_RadioPressStart.assets.bank";

	private const string Release = "v1.0 (beta) build49";

	private const string LayoutKey = "cfg|specialLayout1";

	private const string DraftKey = "cfg|specialDraft1";

	private const double CardFull = 1.35;

	private const int BehindRight = 10;

	private const double RosterFoot = 725.1225;

	private const double NoteRow = 42.695;

	private const string EnteringHome = "HorizontalAlignment=\"Left\" VerticalAlignment=\"Bottom\" Margin=\"24,0,0,24\"";

	private const string DraftMap = "cfg|draftMap1";

	private const string LegacyStartSceneHash = "0BE85DFF5B1C5F09D3B0547C1517293ACD34E1A83C6AC45A1F64BA71983FA87D";

	private const string CarId = "carextras";

	private const string CarSettings = "mediapc/cars/_library/GlobalCarAttributes.xml";

	private const string CarSettingsStock = "media/cars/_library/GlobalCarAttributes.xml";

	private const string ExtrasStuck = "Windows wouldn't let VHO change some car files, so they stay as they are for now. Close the game and press APPLY again.";

	private const string OldCarSettings = "54C56A337EEFCD878F752BCB5ECE927F182A1735229130DCC4ECAC1284CF6E80";

	private const int WetLook = 2;

	private static readonly string[,] CarEdits = new string[2, 2]
	{
		{ "<BlurRim GeomBlendStart=\"0.500000\" GeomBlendEnd=\"0.500000\" MaxRPM=\"350.000000\"/>", "<BlurRim GeomBlendStart=\"0.500000\" GeomBlendEnd=\"0.500000\" MaxRPM=\"100000.000000\"/>" },
		{ "<Effect BackfireMinRandTime=\"150.000000\" BackfireMaxRandTime=\"200.000000\"/>", "<Effect BackfireMinRandTime=\"50.000000\" BackfireMaxRandTime=\"200.000000\"/>" }
	};

	private static string CarSettingsKey;

	private static byte[] CarSettingsData;

	private static string TiresKey;

	private static bool TiresKnown;

	private const string TileDir = "mediapc/UI/Textures/Data_Bound/Map_Brio_";

	private const double DimFactor = 0.6;

	private const string MapStyleKey = "cfg|mapStyle";

	internal const string IndustrialLabel = "Cell-shade Gen2";

	private const string NoTile = "no-game-tiles";

	private const double HudSize = 1.0;

	private const string CarMenuPath = "mediapc/UI/Resources/Anthem/Shared_CarSelect.xaml";

	private const string PauseScene = "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml";

	private const string ShadeKey = "cfg|pauseVignette";

	private const string LoadingScene = "mediapc/UI/Scenes/Anthem/Loading.xaml";

	private const string PauseSetting = "cfg|pauseStyle";

	private const string TuningScene = "mediapc/UI/Scenes/Anthem/A_TuningOptions.xaml";

	private const string StartScene = "mediapc/UI/Scenes/Anthem/A_Splash.xaml";

	private const string VariantRoad = "mediapc/UI/MapProfiles/MapIncludes/MapIncludeHudRoads.xml";

	private const string MainRoad = "mediapc/UI/MapProfiles/MapIncludes/MapIncludeMainRoads.xml";

	private const string MapProfile = "mediapc/UI/MapProfiles/MapProfileBrioHud.xml";

	private const string NetworkUI = "mediapc/UI/Controls/HUDNetworkStatusControl.xaml";

	private const string AnnaFile = "mediapc/UI/Controls/HUDAnnaControl.xaml";

	private const string Xaml = "\r\n<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'\r\n        Title='VHO' Width='1000' Height='962' MinWidth='790' MinHeight='520' WindowStartupLocation='CenterScreen'\r\n        Background='#07040F' Foreground='#F4F1FF' FontFamily='Bahnschrift, Segoe UI' FontSize='15' UseLayoutRounding='True'\r\n        TextOptions.TextFormattingMode='Display'>\r\n  <Window.Resources>\r\n    <Style x:Key='RailPage' TargetType='RepeatButton'>\r\n      <Setter Property='Focusable' Value='False'/>\r\n      <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></Setter.Value></Setter>\r\n    </Style>\r\n    <Style TargetType='ScrollBar'>\r\n      <Setter Property='Background' Value='#000000'/>\r\n      <Setter Property='Width' Value='15'/>\r\n      <Setter Property='Template'><Setter.Value>\r\n        <ControlTemplate TargetType='ScrollBar'>\r\n          <Border Background='{TemplateBinding Background}'>\r\n            <Track x:Name='PART_Track' Orientation='{TemplateBinding Orientation}' IsDirectionReversed='True'>\r\n              <Track.DecreaseRepeatButton><RepeatButton x:Name='Less' Style='{StaticResource RailPage}' Command='ScrollBar.PageUpCommand'/></Track.DecreaseRepeatButton>\r\n              <Track.Thumb>\r\n                <Thumb Focusable='False'>\r\n                  <Thumb.Template>\r\n                    <ControlTemplate TargetType='Thumb'>\r\n                      <Border Background='Transparent' Padding='3'><Border x:Name='Grip' Background='#63567E' CornerRadius='4'/></Border>\r\n                      <ControlTemplate.Triggers>\r\n                        <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Grip' Property='Background' Value='#AD91E6'/></Trigger>\r\n                        <Trigger Property='IsDragging' Value='True'><Setter TargetName='Grip' Property='Background' Value='#67F7DF'/></Trigger>\r\n                      </ControlTemplate.Triggers>\r\n                    </ControlTemplate>\r\n                  </Thumb.Template>\r\n                </Thumb>\r\n              </Track.Thumb>\r\n              <Track.IncreaseRepeatButton><RepeatButton x:Name='More' Style='{StaticResource RailPage}' Command='ScrollBar.PageDownCommand'/></Track.IncreaseRepeatButton>\r\n            </Track>\r\n          </Border>\r\n          <ControlTemplate.Triggers>\r\n            <Trigger Property='Orientation' Value='Horizontal'>\r\n              <Setter TargetName='PART_Track' Property='IsDirectionReversed' Value='False'/>\r\n              <Setter TargetName='Less' Property='Command' Value='ScrollBar.PageLeftCommand'/>\r\n              <Setter TargetName='More' Property='Command' Value='ScrollBar.PageRightCommand'/>\r\n            </Trigger>\r\n          </ControlTemplate.Triggers>\r\n        </ControlTemplate>\r\n      </Setter.Value></Setter>\r\n      <Style.Triggers>\r\n        <Trigger Property='Orientation' Value='Horizontal'>\r\n          <Setter Property='Width' Value='Auto'/><Setter Property='Height' Value='15'/>\r\n        </Trigger>\r\n      </Style.Triggers>\r\n    </Style>\r\n    <LinearGradientBrush x:Key='Hot' StartPoint='0,0' EndPoint='1,0'><GradientStop Color='#FF2BD6' Offset='0'/><GradientStop Color='#FF8A5B' Offset='1'/></LinearGradientBrush>\r\n    <LinearGradientBrush x:Key='RowSel' StartPoint='0,0' EndPoint='1,0'><GradientStop Color='#55FF2BD6' Offset='0'/><GradientStop Color='#22FF8A5B' Offset='0.6'/><GradientStop Color='#00FF8A5B' Offset='1'/></LinearGradientBrush>\r\n    <Style TargetType='Button'>\r\n      <Setter Property='Foreground' Value='#E6E1FA'/><Setter Property='Background' Value='#1C1533'/><Setter Property='BorderBrush' Value='#43357A'/>\r\n      <Setter Property='FontWeight' Value='SemiBold'/><Setter Property='FontSize' Value='14'/><Setter Property='Padding' Value='16,8'/>\r\n      <Setter Property='Margin' Value='0,0,6,0'/><Setter Property='Cursor' Value='Hand'/>\r\n      <Setter Property='Template'><Setter.Value>\r\n        <ControlTemplate TargetType='Button'>\r\n          <Border x:Name='b' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1.5' Padding='{TemplateBinding Padding}' CornerRadius='4'>\r\n            <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>\r\n          </Border>\r\n          <ControlTemplate.Triggers>\r\n            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='BorderBrush' Value='#FF2BD6'/></Trigger>\r\n            <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.35'/></Trigger>\r\n          </ControlTemplate.Triggers>\r\n        </ControlTemplate>\r\n      </Setter.Value></Setter>\r\n    </Style>\r\n    <Style x:Key='Primary' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>\r\n      <Setter Property='Background' Value='{StaticResource Hot}'/><Setter Property='BorderBrush' Value='#FFC2F1'/>\r\n      <Setter Property='Foreground' Value='#12061F'/><Setter Property='FontWeight' Value='Bold'/><Setter Property='FontSize' Value='15'/><Setter Property='Padding' Value='24,9'/>\r\n    </Style>\r\n    <Style x:Key='TabOn' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>\r\n      <Setter Property='Background' Value='{StaticResource Hot}'/><Setter Property='BorderBrush' Value='#FFC2F1'/><Setter Property='Foreground' Value='#12061F'/><Setter Property='FontWeight' Value='Bold'/>\r\n    </Style>\r\n    <Style x:Key='MapChoice' TargetType='RadioButton'>\r\n      <Setter Property='Foreground' Value='#DED9EF'/>\r\n      <Setter Property='Cursor' Value='Hand'/>\r\n      <Setter Property='HorizontalContentAlignment' Value='Stretch'/>\r\n      <Setter Property='Margin' Value='0'/>\r\n      <Setter Property='Template'><Setter.Value>\r\n        <ControlTemplate TargetType='RadioButton'>\r\n          <Border x:Name='card' CornerRadius='5' Padding='10,6,10,6' Background='#1C1531' BorderThickness='1' BorderBrush='#3A3150'>\r\n            <Grid>\r\n              <Grid.ColumnDefinitions><ColumnDefinition Width='26'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>\r\n              <Grid Width='14' Height='14' HorizontalAlignment='Left' VerticalAlignment='Center'>\r\n                <Ellipse x:Name='ring' Stroke='#8A7FAC' StrokeThickness='1.5'/>\r\n                <Ellipse x:Name='dot' Margin='3' Fill='#36E2D0' Visibility='Collapsed'/>\r\n              </Grid>\r\n              <ContentPresenter Grid.Column='1' VerticalAlignment='Center'/>\r\n            </Grid>\r\n          </Border>\r\n          <ControlTemplate.Triggers>\r\n            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='card' Property='Background' Value='#251B40'/></Trigger>\r\n            <Trigger Property='IsChecked' Value='True'>\r\n              <Setter TargetName='ring' Property='Stroke' Value='#36E2D0'/>\r\n              <Setter TargetName='dot' Property='Visibility' Value='Visible'/>\r\n              <Setter TargetName='card' Property='Background' Value='#281E45'/>\r\n              <Setter TargetName='card' Property='BorderBrush' Value='#41CCBC'/>\r\n              <Setter Property='Foreground' Value='#FFFFFF'/>\r\n            </Trigger>\r\n            <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='card' Property='BorderBrush' Value='#36E2D0'/></Trigger>\r\n          </ControlTemplate.Triggers>\r\n        </ControlTemplate>\r\n      </Setter.Value></Setter>\r\n    </Style>\r\n    <Style x:Key='Fader' TargetType='Slider'>\r\n      <Setter Property='Height' Value='26'/><Setter Property='Cursor' Value='Hand'/>\r\n      <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'>\r\n        <Grid Background='Transparent'>\r\n          <Border Height='4' CornerRadius='2' Background='#33284F' VerticalAlignment='Center' Margin='8,0'/>\r\n          <Track x:Name='PART_Track'>\r\n            <Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Grid Background='Transparent'><Border Height='4' CornerRadius='2' Background='#46E5D4' VerticalAlignment='Center' Margin='8,0,0,0'/></Grid></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton>\r\n            <Track.Thumb><Thumb Width='16' Height='16'><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse x:Name='dot' Fill='#F4F1FF' Stroke='#46E5D4' StrokeThickness='3'/><ControlTemplate.Triggers><Trigger Property='IsDragging' Value='True'><Setter TargetName='dot' Property='Stroke' Value='#A970FF'/></Trigger><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='dot' Property='Fill' Value='#FFFFFF'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>\r\n            <Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.IncreaseRepeatButton>\r\n          </Track>\r\n          <Border x:Name='ring' BorderBrush='Transparent' BorderThickness='1.5' CornerRadius='6'/>\r\n        </Grid>\r\n        <ControlTemplate.Triggers><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='ring' Property='BorderBrush' Value='#6B5FA0'/></Trigger></ControlTemplate.Triggers>\r\n      </ControlTemplate></Setter.Value></Setter>\r\n    </Style>\r\n    <Style x:Key='Check' TargetType='CheckBox'>\r\n      <Setter Property='Cursor' Value='Hand'/><Setter Property='VerticalAlignment' Value='Center'/>\r\n      <Setter Property='Template'><Setter.Value>\r\n        <ControlTemplate TargetType='CheckBox'>\r\n          <Grid Width='24' Height='24' Background='Transparent'>\r\n            <Border x:Name='box' Background='#120C24' BorderBrush='#6B5FA0' BorderThickness='2' CornerRadius='3'/>\r\n            <Path x:Name='tick' Data='M5,12 L10,17 L19,7' Stroke='#12061F' StrokeThickness='3' StrokeStartLineCap='Round' StrokeEndLineCap='Round' Visibility='Collapsed'/>\r\n          </Grid>\r\n          <ControlTemplate.Triggers>\r\n            <Trigger Property='IsChecked' Value='True'>\r\n              <Setter TargetName='box' Property='Background' Value='{StaticResource Hot}'/><Setter TargetName='box' Property='BorderBrush' Value='#FFC2F1'/>\r\n              <Setter TargetName='tick' Property='Visibility' Value='Visible'/>\r\n            </Trigger>\r\n            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='#FF2BD6'/></Trigger>\r\n          </ControlTemplate.Triggers>\r\n        </ControlTemplate>\r\n      </Setter.Value></Setter>\r\n    </Style>\r\n  </Window.Resources>\r\n  <Grid Background='#07040F'>\r\n    <Grid x:Name='Stage' Background='#07040F'>\r\n      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='*'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>\r\n      <!-- the ViBECiTY night cruise across the top: a looping video (a still if the PC can't play it), music on top -->\r\n      <Grid x:Name='Head' Height='300' ClipToBounds='True' Background='#07040F'>\r\n        <!-- Keep all layers in design coordinates. The title and text stay sharp at desktop DPI. -->\r\n        <Viewbox x:Name='VML_TitleMedia' Stretch='Uniform' HorizontalAlignment='Center' VerticalAlignment='Center' IsHitTestVisible='False'>\r\n          <Grid Width='984' Height='300' ClipToBounds='True' UseLayoutRounding='False' TextOptions.TextFormattingMode='Ideal'>\r\n            <Image x:Name='HeadStill' Stretch='Fill' RenderOptions.BitmapScalingMode='HighQuality'/>\r\n            <MediaElement x:Name='HeadVideo' Stretch='Fill' LoadedBehavior='Manual' UnloadedBehavior='Stop' IsMuted='True' ScrubbingEnabled='False' RenderOptions.BitmapScalingMode='HighQuality'/>\r\n            <Rectangle HorizontalAlignment='Right' Width='595' Height='147' VerticalAlignment='Top'>\r\n              <Rectangle.Fill>\r\n                <RadialGradientBrush Center='0.54,0.24' GradientOrigin='0.54,0.24' RadiusX='0.56' RadiusY='0.72'>\r\n                  <GradientStop Color='#CF0A071C' Offset='0'/><GradientStop Color='#8A0A071C' Offset='0.63'/>\r\n                  <GradientStop Color='#000A071C' Offset='1'/>\r\n                </RadialGradientBrush>\r\n              </Rectangle.Fill>\r\n            </Rectangle>\r\n            <!-- A single right-aligned design surface keeps the V, seat and underline registered. -->\r\n            <Viewbox Width='318' Stretch='Uniform' HorizontalAlignment='Right' VerticalAlignment='Top' Margin='0,7,37,0'>\r\n              <Grid x:Name='ReleaseGroup' Width='360' Height='128'>\r\n                <TextBlock HorizontalAlignment='Center' VerticalAlignment='Top' Margin='0,1,0,0' Text='madvillainwill presents' FontFamily='Segoe UI' FontStyle='Italic' FontWeight='SemiBold' FontSize='13' Foreground='#FFCCE6'/>\r\n                <Border HorizontalAlignment='Right' VerticalAlignment='Top' Margin='0,1,6,0' BorderBrush='#FF66B5' BorderThickness='1.25' CornerRadius='3' Padding='5,1' Background='#D7160926' RenderTransformOrigin='0.5,0.5'>\r\n                  <Border.RenderTransform><RotateTransform Angle='-6'/></Border.RenderTransform>\r\n                  <TextBlock FontFamily='Consolas' FontWeight='Bold' FontSize='10.5' Foreground='#FFD2EA' Text='SiNCE &apos;22'/>\r\n                </Border>\r\n                <Grid x:Name='ShelfAnchor' Width='350' Height='19' HorizontalAlignment='Left' VerticalAlignment='Top' Margin='3,75,0,0'>\r\n                  <Border CornerRadius='2' Background='#AEE035B4'>\r\n                    <Border.Effect><DropShadowEffect Color='#E02DBB' BlurRadius='11' ShadowDepth='1' Direction='270' Opacity='.55'/></Border.Effect>\r\n                  </Border>\r\n                  <Border x:Name='ReleaseShelf' CornerRadius='2' BorderThickness='0,1,0,0' BorderBrush='#A9FFD3F7' SnapsToDevicePixels='True'>\r\n                    <Border.Background>\r\n                      <LinearGradientBrush StartPoint='0,0' EndPoint='1,0'>\r\n                        <GradientStop Color='#FF40AC' Offset='0'/><GradientStop Color='#CC1989' Offset='.36'/>\r\n                        <GradientStop Color='#A02BCB' Offset='.68'/><GradientStop Color='#7042D8' Offset='1'/>\r\n                      </LinearGradientBrush>\r\n                    </Border.Background>\r\n                    <StackPanel Orientation='Horizontal' Margin='59,0,1,1' VerticalAlignment='Center' HorizontalAlignment='Center'>\r\n                      <TextBlock x:Name='HeaderRelease' VerticalAlignment='Center' Foreground='White' FontFamily='Consolas' FontWeight='Bold' FontSize='14'/>\r\n                      <Border Width='1' Height='12' Margin='10,0' VerticalAlignment='Center' Background='#AFFFFFFF'/>\r\n                      <TextBlock VerticalAlignment='Center' Foreground='#FFF8FF' FontFamily='Yu Gothic UI, Meiryo UI, MS Gothic' FontWeight='Bold' FontSize='12.5' Text='ドリフト・ラボ'/>\r\n                    </StackPanel>\r\n                  </Border>\r\n                </Grid>\r\n                <Canvas x:Name='LogoCanvas'/>\r\n              </Grid>\r\n            </Viewbox>\r\n            <Canvas x:Name='RoadOverlay' Width='984' Height='300'/>\r\n          </Grid>\r\n        </Viewbox>\r\n        <Border HorizontalAlignment='Left' VerticalAlignment='Bottom' Margin='14,0,0,10' Background='#B3070410' CornerRadius='3' Padding='8,3' IsHitTestVisible='False'>\r\n          <TextBlock x:Name='VerTag' FontSize='12' FontWeight='SemiBold' Foreground='#E6E1FA'/>\r\n        </Border>\r\n        <StackPanel Orientation='Horizontal' HorizontalAlignment='Right' VerticalAlignment='Bottom' Margin='0,0,10,8'>\r\n          <ComboBox x:Name='VML_Language' Width='155' MinHeight='27' FontFamily='Segoe UI, Yu Gothic UI, Microsoft YaHei UI' FontSize='12.5'\r\n                    Foreground='#F5F1FF' Background='#E5110920' Cursor='Hand' Margin='0,0,7,0' VerticalContentAlignment='Center'>\r\n            <ComboBox.ItemContainerStyle>\r\n              <Style TargetType='ComboBoxItem'>\r\n                <Setter Property='Padding' Value='11,5'/>\r\n                <Setter Property='Foreground' Value='#E4DDF9'/>\r\n                <Setter Property='Template'><Setter.Value>\r\n                  <ControlTemplate TargetType='ComboBoxItem'>\r\n                    <Border x:Name='itemFrame' Background='Transparent' Padding='{TemplateBinding Padding}'>\r\n                      <ContentPresenter/>\r\n                    </Border>\r\n                    <ControlTemplate.Triggers>\r\n                      <Trigger Property='IsSelected' Value='True'>\r\n                        <Setter Property='Foreground' Value='#70FFED'/>\r\n                        <Setter TargetName='itemFrame' Property='Background' Value='#27203A'/>\r\n                      </Trigger>\r\n                      <Trigger Property='IsHighlighted' Value='True'>\r\n                        <Setter TargetName='itemFrame' Property='Background' Value='#553A87'/>\r\n                      </Trigger>\r\n                    </ControlTemplate.Triggers>\r\n                  </ControlTemplate>\r\n                </Setter.Value></Setter>\r\n              </Style>\r\n            </ComboBox.ItemContainerStyle>\r\n            <ComboBox.Template>\r\n              <ControlTemplate TargetType='ComboBox'>\r\n                <Grid>\r\n                  <ToggleButton Focusable='False' ClickMode='Press' IsChecked='{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}'>\r\n                    <ToggleButton.Template><ControlTemplate TargetType='ToggleButton'>\r\n                      <Border x:Name='langFrame' Background='#E5110920' BorderBrush='#75629C' BorderThickness='1.5' CornerRadius='4'/>\r\n                      <ControlTemplate.Triggers>\r\n                        <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='langFrame' Property='BorderBrush' Value='#BC8BFF'/></Trigger>\r\n                        <Trigger Property='IsChecked' Value='True'><Setter TargetName='langFrame' Property='BorderBrush' Value='#54E8DC'/></Trigger>\r\n                      </ControlTemplate.Triggers>\r\n                    </ControlTemplate></ToggleButton.Template>\r\n                  </ToggleButton>\r\n                  <Grid IsHitTestVisible='False' Margin='10,3,10,3'>\r\n                    <Grid.ColumnDefinitions><ColumnDefinition Width='24'/><ColumnDefinition Width='*'/><ColumnDefinition Width='12'/></Grid.ColumnDefinitions>\r\n                    <Grid Width='14' Height='14' HorizontalAlignment='Left'>\r\n                      <Ellipse Stroke='#56E3D4' StrokeThickness='1.2'/>\r\n                      <Ellipse Width='6' Stroke='#56E3D4' StrokeThickness='1'/>\r\n                      <Path Stroke='#56E3D4' Data='M1,7 L13,7'/>\r\n                    </Grid>\r\n                    <ContentPresenter Grid.Column='1' VerticalAlignment='Center' Content='{TemplateBinding SelectionBoxItem}'/>\r\n                    <Path Grid.Column='2' HorizontalAlignment='Right' VerticalAlignment='Center' Data='M0,0 L4,4 L8,0' Stroke='#C4A2FF' StrokeThickness='1.6'/>\r\n                  </Grid>\r\n                  <Border x:Name='kbd' IsHitTestVisible='False' CornerRadius='4' BorderThickness='1.5' BorderBrush='Transparent'/>\r\n                  <Popup x:Name='PART_Popup' Placement='Bottom' AllowsTransparency='True' Focusable='False'\r\n                         IsOpen='{TemplateBinding IsDropDownOpen}' PopupAnimation='None'>\r\n                    <Border MinWidth='{TemplateBinding ActualWidth}' Background='#130D24' BorderBrush='#7657B5' BorderThickness='1' CornerRadius='4' Padding='2'>\r\n                      <ScrollViewer MaxHeight='245' VerticalScrollBarVisibility='Auto'>\r\n                        <ItemsPresenter KeyboardNavigation.DirectionalNavigation='Contained'/>\r\n                      </ScrollViewer>\r\n                    </Border>\r\n                  </Popup>\r\n                </Grid>\r\n                <ControlTemplate.Triggers>\r\n                  <Trigger Property='IsKeyboardFocusWithin' Value='True'><Setter TargetName='kbd' Property='BorderBrush' Value='#54E8DC'/></Trigger>\r\n                </ControlTemplate.Triggers>\r\n              </ControlTemplate>\r\n            </ComboBox.Template>\r\n          </ComboBox>\r\n          <Button x:Name='MusicBtn' Style='{StaticResource {x:Type Button}}' Padding='10,4' Margin='0' FontSize='12' Background='#D4070410'/>\r\n        </StackPanel>\r\n      </Grid>\r\n      <Border Grid.Row='1' Margin='18,7,18,0' Background='#091B26' BorderBrush='#227D83' BorderThickness='1' CornerRadius='5' Padding='11,6'>\r\n      <Grid>\r\n        <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>\r\n        <StackPanel VerticalAlignment='Center'>\r\n          <TextBlock x:Name='QuickGuide' FontSize='13.5' FontWeight='SemiBold' Foreground='#A7F7EC' TextWrapping='Wrap' Text='All resolutions   ·   User Interface Scale 66%   ·   Both safe zone sliders all the way left'/>\r\n          <TextBlock x:Name='Status' FontSize='13.5' Margin='0,2,0,0' Foreground='#FFF1CB' TextWrapping='Wrap' MaxHeight='64' Visibility='Collapsed'/>\r\n        </StackPanel>\r\n        <TextBlock Grid.Column='1' Margin='12,0,0,0' VerticalAlignment='Center' FontSize='14' FontWeight='SemiBold'>\r\n          <Hyperlink x:Name='GuideLink' NavigateUri='https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL' Foreground='#73EEE1'><Run x:Name='GuideLabel'/></Hyperlink><Run Text='     '/>\r\n          <Hyperlink x:Name='NotesLink' Foreground='#C7A7FF' NavigateUri='https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/latest'><Run x:Name='NotesLabel'/> ↗</Hyperlink>\r\n        </TextBlock>\r\n      </Grid></Border>\r\n      <Border VerticalAlignment='Top' Grid.Row='2' Margin='18,7,18,0' Background='#F20C0818' BorderBrush='#3A2C63' BorderThickness='1.5' CornerRadius='4'>\r\n        <Grid>\r\n          <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='*'/></Grid.RowDefinitions>\r\n          <Border Background='#55000000' BorderBrush='#2E2550' BorderThickness='0,0,0,1.5' CornerRadius='3,3,0,0' Padding='9,8'>\r\n            <WrapPanel x:Name='Tabs'/>\r\n          </Border>\r\n          <ScrollViewer x:Name='ListScroll' Grid.Row='1' VerticalScrollBarVisibility='Auto'><StackPanel x:Name='List' Margin='6,2,6,0'/></ScrollViewer>\r\n          <ScrollViewer x:Name='ToolsScroll' Grid.Row='1' Visibility='Collapsed' VerticalScrollBarVisibility='Auto'><StackPanel x:Name='Tools' Margin='18,14,18,12'>\r\n      <Border Margin='0,0,0,14' Background='#140F24' BorderBrush='#403258' BorderThickness='1' CornerRadius='6' Padding='16,10,10,10'>\r\n        <Grid>\r\n          <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>\r\n          <StackPanel VerticalAlignment='Center'>\r\n            <TextBlock x:Name='VML_Directions' Text='HUD SETUP' FontSize='15' FontWeight='Bold' Foreground='#5FF6FF'/>\r\n            <TextBlock x:Name='VML_One' FontSize='14.5' Foreground='#F4F1FF' Margin='0,6,0,0' TextWrapping='Wrap'><Run Text='1.' Foreground='#C9A6FF' FontWeight='Bold'/> Set User Interface Scale to <Run Text='66%' FontWeight='Bold'/>.</TextBlock>\r\n            <TextBlock x:Name='VML_Two' FontSize='14.5' Foreground='#F4F1FF' Margin='0,3,0,0' TextWrapping='Wrap'><Run Text='2.' Foreground='#C9A6FF' FontWeight='Bold'/> Move both safe zone sliders <Run Text='all the way left' FontWeight='Bold'/>.</TextBlock>\r\n            <TextBlock x:Name='VML_Three' FontSize='14.5' Foreground='#F4F1FF' Margin='0,3,0,0' TextWrapping='Wrap'><Run Text='3.' Foreground='#C9A6FF' FontWeight='Bold'/> Turn on <Run Text='Drift Radar' FontWeight='Bold'/> and <Run Text='Speedometer' FontWeight='Bold'/> to see them.</TextBlock>\r\n            <TextBlock FontSize='12.5' Foreground='#9A92BA' Margin='0,8,0,0' TextWrapping='Wrap'><Run x:Name='VML_Contact' Text='Feedback  '/><Hyperlink x:Name='Mail' NavigateUri='mailto:will@vibecheckcarclub.net' Foreground='#5FF6FF'>will@vibecheckcarclub.net</Hyperlink></TextBlock>\r\n          </StackPanel>\r\n          <!-- VIBUNNY lying on the card's bottom edge, blowing hearts -->\r\n          <Grid x:Name='VML_Art' Grid.Column='1' Width='231' Height='113' VerticalAlignment='Bottom' Margin='12,0,0,-13' IsHitTestVisible='False'>\r\n            <Canvas x:Name='Hearts' ClipToBounds='False'/>\r\n            <Image x:Name='BunnyLie' Stretch='Uniform' RenderOptions.BitmapScalingMode='HighQuality'/>\r\n          </Grid>\r\n        </Grid>\r\n      </Border>\r\n            <TextBlock Text='GAME FOLDER' FontSize='12' FontWeight='Bold' Foreground='#8E86A8'/>\r\n            <TextBlock x:Name='GamePath' FontSize='13' Foreground='#E6E1FA' Margin='0,4,0,8' TextWrapping='Wrap'/>\r\n            <Button x:Name='PickGame' Style='{StaticResource {x:Type Button}}' HorizontalAlignment='Left' Content='Pick the game folder...'/>\r\n            <TextBlock Text='Select forzahorizon6.exe or gamelaunchhelper.exe in the Content folder.' FontSize='12' Foreground='#8E86A8' Margin='2,6,0,22' TextWrapping='Wrap'/>\r\n            <TextBlock x:Name='InstalledCheck' FontSize='13' Foreground='#82E8DA' Margin='0,0,0,16' TextWrapping='Wrap'/>\r\n            <TextBlock Text='SCREEN SHAPE' FontSize='12' FontWeight='Bold' Foreground='#8E86A8'/>\r\n            <TextBlock x:Name='ScreenName' FontSize='13' Foreground='#E6E1FA' Margin='0,4,0,0' TextWrapping='Wrap'/>\r\n            <TextBlock FontSize='12' Foreground='#8E86A8' Margin='2,6,0,22' TextWrapping='Wrap'\r\n                       Text='The compass, telemetry and My Cars header fit your main display.'/>\r\n            <Button x:Name='RemoveAll' Style='{StaticResource {x:Type Button}}' HorizontalAlignment='Left' Content='Remove installed mods' Foreground='#F29AC8'/>\r\n            <TextBlock Text='Restores available backups and keeps files changed since installation.' FontSize='12' Foreground='#8E86A8' Margin='2,6,0,22' TextWrapping='Wrap'/>\r\n            <TextBlock Text='USING OTHER MODS?' FontSize='12' FontWeight='Bold' Foreground='#8E86A8'/>\r\n            <TextBlock FontSize='13' Foreground='#C9C2E6' Margin='0,4,0,18' TextWrapping='Wrap' Text='Keep your MediaPC folder intact. If VHO flags a conflict, back up the named file and restore it with the mod that installed it. Leave unrelated files alone.'/>\r\n            <TextBlock Text='HUD EXTRAS' FontSize='12' FontWeight='Bold' Foreground='#8E86A8'/>\r\n            <TextBlock FontSize='12.5' Foreground='#C9C2E6' Margin='0,4,0,0' TextWrapping='Wrap'\r\n                       Text='The HUD also changes menus, night lighting and start music. Keep the installer with its backups and install record.'/>\r\n          </StackPanel></ScrollViewer>\r\n        </Grid>\r\n      </Border>\r\n      <Grid Grid.Row='3' Margin='18,9,18,12'>\r\n        <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>\r\n        <Border Background='#060B15' BorderThickness='1' BorderBrush='#27354A' CornerRadius='5' Padding='11,7,4,6'>\r\n          <DockPanel>\r\n            <StackPanel DockPanel.Dock='Top' Orientation='Horizontal' Margin='1,0,0,4'>\r\n              <TextBlock Text='&gt;_' FontFamily='Consolas' Foreground='#40EADA' FontSize='14' FontWeight='Bold'/>\r\n              <TextBlock x:Name='LogTitle' Text='ACTIVITY' Foreground='#B8C9E5' FontWeight='Bold' FontSize='12' Margin='8,2,0,0'/>\r\n              <TextBlock x:Name='Info' Foreground='#9BA9C7' Margin='16,1,0,0' FontSize='13'/>\r\n            </StackPanel>\r\n            <ListBox x:Name='Activity' Height='58' Background='Transparent' BorderThickness='0' Foreground='#ADECD9' FontFamily='Consolas, Segoe UI' FontSize='13'\r\n                     ScrollViewer.HorizontalScrollBarVisibility='Disabled' ScrollViewer.VerticalScrollBarVisibility='Auto' ScrollViewer.CanContentScroll='True' HorizontalContentAlignment='Stretch'>\r\n              <ListBox.Template>\r\n                <ControlTemplate TargetType='ListBox'>\r\n                  <Border Background='#060B15'>\r\n                    <ScrollViewer HorizontalScrollBarVisibility='Disabled' VerticalScrollBarVisibility='Auto' CanContentScroll='True' Background='#060B15' Focusable='False'>\r\n                      <ItemsPresenter/>\r\n                    </ScrollViewer>\r\n                  </Border>\r\n                </ControlTemplate>\r\n              </ListBox.Template>\r\n              <ListBox.ItemContainerStyle>\r\n                <Style TargetType='ListBoxItem'>\r\n                  <Setter Property='Padding' Value='0'/><Setter Property='Focusable' Value='False'/>\r\n                  <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'>\r\n                    <ContentPresenter/>\r\n                  </ControlTemplate></Setter.Value></Setter>\r\n                </Style>\r\n              </ListBox.ItemContainerStyle>\r\n            </ListBox>\r\n          </DockPanel>\r\n        </Border>\r\n        <StackPanel Grid.Column='1' Margin='15,0,0,0' VerticalAlignment='Center'>\r\n          <Button x:Name='ApplyBtn' Style='{StaticResource Primary}' Margin='0' Padding='18,10' MinWidth='196'/>\r\n          <TextBlock x:Name='ApplyHint' Margin='0,7,0,0' FontSize='12.5' TextAlignment='Center' Foreground='#BEB6D8' Text='Unchecked mods are removed.'/>\r\n        </StackPanel>\r\n      </Grid>\r\n    </Grid>\r\n    <Grid x:Name='BackupReview' Visibility='Collapsed' Background='#C8030210' KeyboardNavigation.TabNavigation='Cycle'>\r\n      <Border Background='#100B20' BorderBrush='#7755AE' BorderThickness='1.5' CornerRadius='10' Padding='24,21' Width='554' MaxHeight='560' HorizontalAlignment='Center' VerticalAlignment='Center'>\r\n       <ScrollViewer VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled' Focusable='False'>\r\n        <StackPanel>\r\n          <TextBlock x:Name='BackupTitle' FontSize='24' Foreground='White' FontWeight='Bold' TextWrapping='Wrap'/>\r\n          <TextBlock x:Name='BackupCopy' FontSize='16' Foreground='#67F7DF' TextWrapping='Wrap' Margin='0,12,0,8'/>\r\n          <TextBlock x:Name='BackupRestore' FontSize='14' Foreground='#DDD8EF' TextWrapping='Wrap'/>\r\n          <Expander x:Name='BackupDetails' Foreground='#D2C5FF' Margin='0,12,0,18'>\r\n            <ScrollViewer MaxHeight='150' VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled'>\r\n              <TextBlock x:Name='BackupFiles' FontSize='13' Foreground='#DDD8EF' TextWrapping='Wrap' Margin='5,6'/>\r\n            </ScrollViewer>\r\n          </Expander>\r\n          <WrapPanel HorizontalAlignment='Right'>\r\n            <Button x:Name='BackupCancel' Style='{StaticResource {x:Type Button}}' Padding='20,10' Margin='0,0,12,0'/>\r\n            <Button x:Name='BackupContinue' Style='{StaticResource Primary}' Padding='20,10' Margin='0'/>\r\n          </WrapPanel>\r\n        </StackPanel>\r\n       </ScrollViewer>\r\n      </Border>\r\n    </Grid>\r\n    <Grid x:Name='AdminPrompt' Visibility='Collapsed' Background='#C8030210' KeyboardNavigation.TabNavigation='Cycle'>\r\n      <Border Background='#100B20' BorderBrush='#7755AE' BorderThickness='1.5' CornerRadius='10' Padding='24,21' Width='516' HorizontalAlignment='Center' VerticalAlignment='Center'>\r\n        <StackPanel>\r\n          <TextBlock x:Name='AdminTitle' Text='Windows blocks the game folder' FontSize='24' Foreground='White' FontWeight='Bold' TextWrapping='Wrap'/>\r\n          <TextBlock x:Name='AdminCopy' FontSize='15' Foreground='#DDD8EF' TextWrapping='Wrap' Margin='0,8,0,18'/>\r\n          <Button x:Name='AdminCancel' Content='Cancel and return' Margin='0,0,0,8' Padding='10,11'/>\r\n          <Button x:Name='AdminSave' Content='Save and close' Margin='0,0,0,8' Padding='10,11'/>\r\n          <Button x:Name='AdminRun' Content='Save, close, run as admin' Style='{StaticResource Primary}' Margin='0' Padding='10,11'/>\r\n        </StackPanel>\r\n      </Border>\r\n    </Grid>\r\n    <Grid x:Name='TestPrompt' Visibility='Collapsed' Background='#C8030210' KeyboardNavigation.TabNavigation='Cycle'>\r\n      <Border Background='#100B20' BorderBrush='#7755AE' BorderThickness='1.5' CornerRadius='10' Padding='24,21' Width='516' HorizontalAlignment='Center' VerticalAlignment='Center'>\r\n        <StackPanel>\r\n          <TextBlock x:Name='PromptTitle' Text='Changes applied' FontSize='26' Foreground='White' FontWeight='Bold' TextWrapping='Wrap'/>\r\n          <TextBlock x:Name='PromptSummary' FontSize='15' Foreground='#67F7DF' TextWrapping='Wrap' Margin='0,6,0,18'/>\r\n          <Button x:Name='SaveClose' Content='Save and close' Margin='0,0,0,8' Padding='10,11'/>\r\n          <Button x:Name='KeepWorking' Content='Save and keep working' Margin='0,0,0,8' Padding='10,11'/>\r\n          <Button x:Name='LaunchGame' Content='Save and launch FH6 (as normal user)' Style='{StaticResource Primary}' Margin='0' Padding='10,11'/>\r\n        </StackPanel>\r\n      </Border>\r\n    </Grid>\r\n  </Grid>\r\n</Window>";

	private const int KissFrame = 24;

	private const string StockType = "000000000ABCDEFGHI";

	private const string RightDefault = "behind:0,0,100,1,1";

	private const string PresetMapKey = "cfg|hudMapPreset1|";

	private const string PresetKey = "cfg|hudPreset1|";

	private const string SoftShadow = "<DropShadowEffect x:Key=\"VML_LabTextShadow\" Color=\"#CF000000\" ShadowDepth=\"2\" BlurRadius=\"3\" Direction=\"285\"/>";

	private const string Flag = "|backup";

	private const string ChangedOutside = "Changed outside VHO. Remove installed mods, then APPLY again: ";

	private const string OriginalMissing = "Original file missing. Use Verify and repair in the Xbox app, then try again: ";

	private const string PathTooLong = "Folder path too long. Move the VHO folder to a shorter path, such as C:\\VHO.";

	private const string GamePathTooLong = "The game folder's path is too long. Move the game to a shorter path in the Xbox app.";

	private const string MapRedrawn = "The game's map changed in an update. These areas keep the game's own art until the next VHO build: ";

	private const string RedrawnKey = "cfg|redrawn";

	private const string RecordHead = "# VHO install record 2";

	private const string InstallKey = "cfg|install";

	private const string RootPathKey = "cfg|root";

	private const string Writing = "cfg|writing";

	private const string TireLib = "cars/_library/";

	private const string TireDir = "mediapc/cars/_library/Materials/";

	private const string TireShader = "shaders/car_tires_pg";

	private const string TireShaderMember = "car_tires_pg.shaderbin";

	private const string TireShaderHash = "0B4530398A6CD3409819A3A9289532BF3C52D18689224121DCAD986DD6870270";

	private const int DefaultFinish = 1;

	private const string CorvetteLcdId = "corvettelcd";

	private const string Docs = "https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/blob/main/docs/";

	private const int PresetLimit = 10;

	private const string FadeKey = "cfg|opacity1";

	private const string FadeStock = "100,100";

	private const int MenuFloor = 30;

	private const string SpinnerKey = "cfg|spinner";

	private const string SpinnerNameKey = "cfg|spinnerName";

	private const long SpinnerLimit = 25165824L;

	private const string PictureKey = "cfg|loadpic|";

	private const string PictureDir = "UI/Textures/{0}data_bound/Anthem/LoadingScreensIE/VHO-";

	private const string ConfigNow = "cfg|configNow";

	private const string ConfigBefore = "cfg|configBefore";

	private const string ConfigKey = "cfg|config1|";

	private const string RosterKey = "cfg|roster2";

	private static readonly string[] Allowed = new string[6] { ".xml", ".xaml", ".bk2", ".swatchbin", ".lut", ".ppr" };

	private static readonly string[] Splash = new string[2] { "SplashScreen.png", "AppWindowSplash.bmp" };

	private static string ExeDir = AppDomain.CurrentDomain.BaseDirectory;

	private static string resolvedDir;

	private static bool TestMode;

	private static readonly string[] HudParts = new string[11]
	{
		"hud", "mapicons", "convoylist", "radar", "joincard", "speedo", "skillhud", "nametags", "telemetry", "silentmenu",
		"mappic"
	};

	private static readonly string[] LookParts = new string[7] { "mono", "startlist", "atmosphere", "novignette", "darknights", "nomb", "fastmenus" };

	private static readonly List<Mod> Mods = new List<Mod>
	{
		new Mod
		{
			Id = "huda",
			Group = "HUD",
			Title = "VHO HUD",
			Tiles = true,
			Excl = "hud",
			Parts = HudParts.Concat(new string[1] { "sharp" }).Concat(LookParts).ToArray(),
			Blurb = "Enhanced minimap, gauges, drift radar and skill feed. Includes Quiet Boot, Skip Festival Clips, Quick Wheelspins, Wet Look tires, sharp wheels and 50-200 backfire."
		},
		new Mod
		{
			Id = "weather",
			Group = "GAME",
			Title = "Weather fix",
			Parts = new string[1] { "weatheronly" },
			AlsoOk = new string[1] { "weather" },
			Blurb = "Keep Photo Mode weather in free roam. Some sessions reset it.",
			Warn = "Switching back to Default can crash FH6."
		},
		new Mod
		{
			Id = "wheelspin",
			Group = "GAME",
			Title = "QUICK WHEELSPINS",
			Parts = new string[1] { "wheelspin" },
			Blurb = "Skip the spin and see your prize right away."
		},
		new Mod
		{
			Id = CarId,
			Group = "HUD",
			Title = "Car extras",
			Blurb = ""
		},
		new Mod
		{
			Id = "corvettelcd",
			Group = "CARS",
			Title = "1995 Corvette ZR-1 White LCD",
			Blurb = "White center display for the ZR-1. Preserves existing needle colors.",
			Untested = true
		},
		new Mod
		{
			Id = "altezza",
			Group = "CARS",
			Title = "TOY_Altezza_99",
			Blurb = ""
		},
		new Mod
		{
			Id = "wrx04smoke",
			Group = "CARS",
			Title = "SUB_WRXSTi_04",
			Blurb = ""
		},
		new Mod
		{
			Id = "wrx05smoke",
			Group = "CARS",
			Title = "SUB_WRXSTi_05",
			Blurb = ""
		},
		new Mod
		{
			Id = "evo8smoke",
			Group = "CARS",
			Title = "MIT_LancerEvoVIIIMR_04",
			Blurb = ""
		},
		new Mod
		{
			Id = "evo9smoke",
			Group = "CARS",
			Title = "MIT_LancerEvoIXMR_06",
			Blurb = ""
		},
		new Mod
		{
			Id = "rx8smoke",
			Group = "CARS",
			Title = "MAZ_RX8R3_11",
			Blurb = ""
		},
		new Mod
		{
			Id = "wrx08smoke",
			Group = "CARS",
			Title = "SUB_WRXSTi_08",
			Blurb = ""
		},
		new Mod
		{
			Id = "s2000smoke",
			Group = "CARS",
			Title = "HON_S2000_03",
			Blurb = ""
		},
		new Mod
		{
			Id = "soarer",
			Group = "CARS",
			Title = "TOY_Soarer_97",
			Blurb = ""
		},
		new Mod
		{
			Id = "gloriablack",
			Group = "CARS",
			Title = "NIS_Gloria_95",
			Blurb = ""
		},
		new Mod
		{
			Id = "chaser91black",
			Group = "CARS",
			Title = "TOY_ChaserGT_91",
			Blurb = ""
		},
		new Mod
		{
			Id = "starionblack",
			Group = "CARS",
			Title = "MIT_Starion_88",
			Blurb = ""
		},
		new Mod
		{
			Id = "impreza22bblack",
			Group = "CARS",
			Title = "SUB_Impreza22b_98",
			Blurb = ""
		},
		new Mod
		{
			Id = "lfablack",
			Group = "CARS",
			Title = "LEX_LFA_10",
			Blurb = ""
		},
		new Mod
		{
			Id = "pause4",
			Group = "EXPERIMENTAL",
			Title = "Compact tabs",
			Untested = true,
			Excl = "pause",
			Parts = new string[1] { "pause4" },
			Blurb = "Short labels under your profile with the standard camera."
		},
		new Mod
		{
			Id = "left4",
			Group = "EXPERIMENTAL",
			Title = "Tree menu",
			Untested = true,
			Excl = "pause",
			Parts = new string[1] { "left4" },
			Blurb = "Pause, garage, tuning and Car Mastery open on the left. Your perks keep their original grid."
		},
		new Mod
		{
			Id = "fly4",
			Group = "EXPERIMENTAL",
			Title = "Tree menu + Flyby",
			Untested = true,
			Excl = "pause",
			Parts = new string[2] { "left4", "flycam" },
			Blurb = "Experimental camera tracks. Some pauses keep the standard view."
		},
		new Mod
		{
			Id = "shade",
			Group = "EXPERIMENTAL",
			Title = "Pause vignette",
			Untested = true,
			Parts = new string[1] { "shade" },
			Blurb = "Darken the edges behind the pause menu."
		},
		new Mod
		{
			Id = "afterhours",
			Group = "EXPERIMENTAL",
			Title = "Upgrades & tuning",
			Untested = true,
			Parts = new string[1] { "afterhours" },
			Blurb = "Stack upgrade categories on the left and keep the car in view while tuning."
		},
		new Mod
		{
			Id = "drivatars",
			Group = "GAME",
			Title = "No Traffic",
			Untested = true,
			Parts = new string[2] { "drivatarsonly", "notraffic" },
			AlsoOk = new string[1] { "weather" },
			Blurb = "Clear traffic and Drivatars from free roam. Street races may also lose traffic."
		},
		new Mod
		{
			Id = "quietboot",
			Untested = true,
			Group = "EXPERIMENTAL",
			Title = "QUIET BOOT",
			Parts = new string[1] { "quietboot" },
			Blurb = "Installs a silent 0.1-second intro. Some game versions still play the original video."
		},
		new Mod
		{
			Id = "skipclips",
			Untested = true,
			Group = "EXPERIMENTAL",
			Title = "SKIP FESTIVAL CLIPS",
			Parts = new string[1] { "skipclips" },
			Blurb = "Replaces the festival and discovery clips with short silent videos."
		},
		new Mod
		{
			Id = "splash",
			Group = "EXPERIMENTAL",
			Title = "Splash screen",
			Parts = new string[1] { "splash" },
			Untested = true,
			Blurb = "The picture Windows shows while FH6 starts. Club art, or your own."
		},
		new Mod
		{
			Id = "startvideo",
			Group = "VIDEOS",
			Title = "Menu video",
			Disk = "VCCC-StartScreenVideo",
			DiskFiles = new string[3] { "mediapc/UI/Scenes/Anthem/A_Splash.xaml", "mediapc/UI/videos/pgc3556_start_screen_01.bk2", "mediapc/UI/videos/hires/pgc3556_start_screen_01.bk2" },
			Blurb = "Your own video behind the start screen."
		},
		new Mod
		{
			Id = "loadvideo",
			Group = "VIDEOS",
			Title = "Loading video",
			Disk = "VCCC-LoadingScreens",
			DiskFiles = new string[3] { "mediapc/UI/Scenes/Anthem/Loading.xaml", "mediapc/UI/videos/{slot}.bk2", "mediapc/UI/videos/hires/{slot}.bk2" },
			Blurb = "Your own video on every loading screen, instead of pictures."
		},
		new Mod
		{
			Id = "logo",
			Group = "GAME",
			Title = "Custom loader icon",
			Parts = new string[1] { "vibunny" },
			Blurb = "The little animation while the game loads. Comes with ViBunny Kisses. Uncheck for the game's own."
		}
	};

	private static readonly Mod Both = new Mod
	{
		Id = "weather+drivatars",
		Parts = new string[1] { "weather" }
	};

	private static Action<string> Progress;

	private static string Root;

	private static Dictionary<string, string> State = new Dictionary<string, string>();

	private static string SavedLayout = "";

	private static string PendingLayout = "";

	private static string RenderLayout = "";

	private static Button LayoutButton;

	private static readonly string[] Keys = new string[10] { "map", "links", "compass", "convoy", "skill", "race", "car", "drift", "radar", "speed" };

	private static readonly string[] Slots = Keys.Concat(new string[2] { "mini", "behind" }).ToArray();

	private static readonly int MiniSlot = Keys.Length;

	private static readonly int BehindSlot = Keys.Length + 1;

	private static readonly bool LabEnabled = true;

	private static readonly string[] Captions = new string[10] { "Minimap", "GPS / FORZALINK", "Compass", "Convoy list", "Skill feed", "Race progress", "Car card", "Drift score", "Radar", "Speedometer" };

	private static Button BackupLink;

	private static Dictionary<string, string> Seen;

	private static readonly Dictionary<string, string> FpCache = new Dictionary<string, string>();

	private static readonly string[] LoadSlots = new string[6] { "pgc3600_loading_1", "pgc3601_loading_2", "pgc3602_loading_3", "pgc3604_loading_5", "pgc3605_loading_6", "pgc3606_loading_7" };

	private static readonly Dictionary<string, string> DiskAlias = new Dictionary<string, string>();

	private static readonly string[] Seasons = new string[4] { "Autumn", "Spring", "Summer", "Winter" };

	private static readonly Dictionary<string, string> industrialLandmarks = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-1-4.swatchbin", "L2621592:4052F5D02BFA949B6B5F01D410A782461329DABE6E9C42B708ADC2F7F2D27B07" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-1-5.swatchbin", "L2621592:247240A0444970C9279B45B80DE3EEFCDE0093D40B74E6B4C590494EEF71F6C7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-2-5.swatchbin", "L2621592:6106A3DD6A8D2DEBA67A487A263364D77A9E7D895DC920662582CF93B2A35CEB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-2-6.swatchbin", "L2621592:AECDE8F2E0C641ABAB5410FF7B3656BB4567910AB34ECE64E585713A507FBDDB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-3.swatchbin", "L2621592:BA114E6625D06DA84CB6D8860DC1CD34361E7D5E316344FF7E7D9DAED2AE0002" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-4.swatchbin", "L2621592:79A7A2960366C89AC9D4E9ADE3386E74B76C4D9830EE1157CAC9FEEB4E1E03E8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-5.swatchbin", "L2621592:4203F25F76AB6862F0A391C3AC1F9D9EA753770AC500A0084F6D5B8A2E384FE1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-6.swatchbin", "L2621592:1E30A061CA27705CBD71B934559A7640935EDE24F67F7018D0B7315E6AF22DB8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-4.swatchbin", "L2621592:C0E4D8F3F8AFD0320ADA8315DE42467237023483A52CDFF71A4DC1D92EAA008F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-6.swatchbin", "L2621592:CAC77965EE66EC484B32398BF53AF93760D86247FA427CBC5AF851C1694A0920" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-3.swatchbin", "L2621592:4C5652A848BEA3259149039DE79B73E2EB896943A0FC95929BE9B15400E72134" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-6.swatchbin", "L2621592:4A1B7AAFC7C07294AC946622E6DE719EF6F73BA410BB689A0D9F0B46A089DF32" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-2.swatchbin", "L2621592:00347C14D0003A539BB428794D73E71724DCE719058B5DBD4D487A0E8CD3AC9B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-1-4.swatchbin", "L2621592:E63A5413D4ABD1977A7DD59AE23D46E8648D4E158FFB7461F4AF7B3F0144DE18" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-1-5.swatchbin", "L2621592:574ED5AFB24DF70ECB17AD4B6E53C3CA1CE764CC7D67E048F79EF18AF27864DD" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-2-5.swatchbin", "L2621592:AB3A1743001048AB1930490CC139FAC307EA92716F366D58A3CA86C757C3538D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-2-6.swatchbin", "L2621592:8C1C089EAA9A489D388CD2117EF30FA58C836B1F765F06A334A846220530493C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-3.swatchbin", "L2621592:2CA8902C0FEA26AB0B1B86075C3585D64FDA931C20DF60BE355F7301A74B0947" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-4.swatchbin", "L2621592:AF78CC529F513B1E1D8828825B5E243E77947811D7BB47F8E4011692C0EEE166" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-5.swatchbin", "L2621592:DCFCDD98DB494DEB2795D71F37BF43D783AB1EC9E4E6C73F6997AE07F6FA5D3F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-6.swatchbin", "L2621592:CF73FACF83E9B421B78CF92DC4F8E8DBA5C1ED7448EBA2A24DA9D558C7545BC2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-4.swatchbin", "L2621592:45F2430C741E5A9BA03566BB3388F53AC6FDBB78F9ECAACFCAAC788DF8B4D0D6" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-6.swatchbin", "L2621592:48703678A7D5825DD94DB6F6D2BC4BC7CB63CDB71320CCF2CA90D265464A5BD9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-3.swatchbin", "L2621592:5EED0804EBFB552779E2724033AAFB0277E998575657B5F424AEC12E604E7C41" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-6.swatchbin", "L2621592:F9FBFE5CF9667C770FD1113C5BF67C2E5D94C37FAB4A4ACB2BBB3F825689A572" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-2.swatchbin", "L2621592:221803047B5EA5F69FF2E419C00DBF9554E5DC121B2E5DB2C37DF8CF7517CB61" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-1-4.swatchbin", "L2621592:6D6B8B51FD8B18C8972EE190AA97414E643BC131ACDB2E4D83A57F7F0266ED30" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-1-5.swatchbin", "L2621592:CA814AA0AA6FF40194A6B4101C354B82E4D211D256B5C0491792F7331E7E46DE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-2-5.swatchbin", "L2621592:A1BA8D52E860CA713C6E56CE0A70D53ED403BD0CC9E854A2657F35F89FDA33FD" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-2-6.swatchbin", "L2621592:7F9F7D9441E0D30848DF81DF0CE8F42F20481FC9F7E29CDDE15A786F58664620" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-3.swatchbin", "L2621592:9B36F54B7333E8C8174CBF743878755737EF90B8B793A55C96FBA7262D7B563D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-4.swatchbin", "L2621592:81066ABDBB46E6AD2B9ED68015B8E70CFFF27891B39F58C4C98ED182B3BFC630" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-5.swatchbin", "L2621592:680B0198B9ADB6461F2FED260E9EB188A705F60A1F16BDF0FEE1078FE35C82F2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-6.swatchbin", "L2621592:5319FFAB9F5F2DDC2E4BC738485F1796EF6C476019F23726C24CEF3DC3EBD465" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-4.swatchbin", "L2621592:742D0FEC826F98DB485DFDE5B09643594C9DFDE55C06823C8EF0F693298C2475" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-6.swatchbin", "L2621592:79D9529BAD639706DFB30862B685E3C4F79ECC0276D11EE307F7E9DB82113705" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-3.swatchbin", "L2621592:B9087EC3CEED1EC11F5FF3B062394631F543961D14376B577825ED702DBC22A6" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-6.swatchbin", "L2621592:4B673EBF746C7D7C9E45376113336FBC1BA5656292360B62E3A9EDBE6B110513" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-2.swatchbin", "L2621592:DE0386526ADAABB617E9180EC7010124A69F2D8E10400AEFBD3CEA65D7F5E9CE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-1-4.swatchbin", "L2621592:7D16AC9B020B093453BD27718C3C85EADB05C740550671621DAE45BB0EA62B40" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-1-5.swatchbin", "L2621592:C0D73C152103B04553738637326CE740A97DDF71445CB4A03BE2CB66B4C532C0" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-2-5.swatchbin", "L2621592:68CDB72A21F34BF82913221DBD032F3D6EC51F10FAB1A0AB134DA5919B615B02" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-2-6.swatchbin", "L2621592:C518E1B8E41FBEE054AE88C1566D79B38D9AF95BD87837FA2FF4B98FD37CA7A9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-3.swatchbin", "L2621592:2258708F6C9F9F9080948E5BC4846872A88F8A485A28F56ADE426351B3281C2A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-4.swatchbin", "L2621592:394C9BD56A49D7DF5C86745602A8B0FB29CB55CA4644FDEA31F39E6BFBA5BC32" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-5.swatchbin", "L2621592:EEE3B97813FAFCEA1B8B11161E10A9DD41B6C6B4687D48B5391FF30129B03EA3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-6.swatchbin", "L2621592:7FED2C2C63C6823B45435ADDB7F49472681957920CFBFD5B09982E3AB459855F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-4.swatchbin", "L2621592:4A02F7ECA249047F11D7B2F270CA66F63234499B8589E5FF7CA90A4F86CA00D2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-6.swatchbin", "L2621592:3733D394C779308B3722280B3F9643B752F55B2BA969E9CA4F278B205B5DE85E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-3.swatchbin", "L2621592:0AF598A1CC4731F89E111C32770541D1B1007F35EF88572659FCD1A00DABFA5E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-6.swatchbin", "L2621592:61D62C865B96D68661E30CC3112A800BA873F9F7E0C39360AD86D4BA0707596A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-2.swatchbin", "L2621592:1CEAA48D1699F1BABBB85B163E6C5B4A5C023389CE5A45F841BDB68AECAE7109" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-1.swatchbin", "L2621592:096686D30ED03B02532885A036E2425C8D47D6B24D742F99DB8A1E45D3BC5661" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-2.swatchbin", "L2621592:394D305D7FAA5F78A8B0D046241D4C7AA365682DFC1B355DE1B19B102A0AE01E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-1.swatchbin", "L2621592:22B98EEBE74B0FD01010E42D9808F77C13BDF335BD662145FC9669B081B9CFAA" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-2.swatchbin", "L2621592:59D18B32B9FE9DBB9E2D445EFD8FF9C46E63D19506FFEF28D5AF166E6795E1FC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-3.swatchbin", "L2621592:B2FCD20ADE63BE608460097CBE47C65CF4820F5E2C25ABBA09D323B4CC760CFB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-1.swatchbin", "L2621592:42F3566A05C6DAF8F3F370A47358C42ACBDDA79DB4225D42FF7115AA6381EBFB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-2.swatchbin", "L2621592:EFFA77AB44B372F75AFD75709FA7D553C872CA182AFF68457974BB48FC95E982" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-1.swatchbin", "L2621592:7A2AFD5B907708C2D515BA21C1715A80CBDFDF4B3AA648B4C1EFD32C55309F88" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-2.swatchbin", "L2621592:48C0458AD9068846E50D577FA7E7B08E5DAD273E5B3B32E1106B5E135710473D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-3.swatchbin", "L2621592:632CF28C4746A2AA522299C6B8352FDF112CD83612F0A34F5A0244A98C52281D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-1.swatchbin", "L2621592:C9F57812A1308D5F65D6070D1318DB18BF3A002CCDC8A2073D22B8B86A28C53C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-2.swatchbin", "L2621592:7629D56712B87F8811AE96371CC2E43632F9811268E61DF93C71D9DBDCDCB0B4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-1.swatchbin", "L2621592:A26CF44F2F8F9646C61E6D024171DB8429B6057522EF3C7E91B58CBC147FA35C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-2.swatchbin", "L2621592:FCF2ED22D03C087495B18D15F226D1BA0687AC4E3CC960CFCF2422BCD2DC0377" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-3.swatchbin", "L2621592:DD3AA5A87DBD1C3C2FF570AE48547465C138743F2D8ED2E298628218F889E85A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-1.swatchbin", "L2621592:62F14A96E2D8477A4AB00BAA838B4AF7CBDBEC0F77782A74177F5B59CDA90501" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-2.swatchbin", "L2621592:8DD5C765DBBAA3461B44B947EE0658C33B78D94DCB8B994535767FA55765144C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-1.swatchbin", "L2621592:543A43EA596B7DE41AE5600DB00C6E5CBBD418452B6969756D3694DD71E1411B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-2.swatchbin", "L2621592:ACA3228029BFE4622B51F6DA49DB1177E1CAF5482CA6454828DE513A35951355" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-3.swatchbin", "L2621592:F1164E404D88535232441377563B71268C4D89291BC4F724B6796F5B3B21A271" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/0-0-0.swatchbin", "C78A82CFC41A4FED60FAB5EBB7A283E3340228D1D29342AC4F80058E98DAE260" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/1-1-0.swatchbin", "FA2045F2FFFFF0C4097BE4673BAF32E4C098A61BC9E7CC6C86EBF329710D652C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/1-1-1.swatchbin", "1D8B3FA0C12810EB300744255D6B09FA85271D6587CA08FDF64709489BA4E7AF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/2-2-1.swatchbin", "3E897A90CFC1220569384614FDF435EF4BB429FB0B8CE39A05E3267B35C8CD1C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/2-2-2.swatchbin", "FD896714F90CF707AD83BA89BF3D3C5A8DE8235097212C3D827DF91E7FD55BB2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/2-3-2.swatchbin", "65AA7B9F4BFC6F3C1490F7B266888E02366AB9D32B2A6A91FAFE37E5D64B02E2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/0-0-0.swatchbin", "97B1E1F1BDF0620B6AAB25083D72C631515C5BBDC0F03CEB84B7DD257389E932" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/1-1-0.swatchbin", "02C8A2A797EF25EDDC172F46B7C2088EB86556501774EC0F7FBEE609BF959B72" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/1-1-1.swatchbin", "5D647D30BD74C790DEDEECA0F78B1531AACF08D26135556D0381AD3549F69462" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/2-2-1.swatchbin", "97A64DDB9610D891EB2CD4B1554E118020C83378E1C8D1CAF6E1863D8D7C69E9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/2-2-2.swatchbin", "46EC6B0E4CC16A52CBF084B70292DE3B5F6865406C4532B337CE73BEE051D31C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/2-3-2.swatchbin", "15BBFD13708075821937668DCE8571FB18FBBA0485893E1EA630E570E3F7AB0A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/0-0-0.swatchbin", "59997C3B89D8F6BC7A063CDA36E51C353785D841BC3CADD9D11F7C82B46DADA1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/1-1-0.swatchbin", "D2AEDAFD8AAAB678E8A2A8D331CC12AAD1AF6EEDD31D31FB0B51698A3535273D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/1-1-1.swatchbin", "1F6A8D87818F25B573BF8A36710D867490F76B754C11DDED7D95AC2C94510A98" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/2-2-1.swatchbin", "0EE1ED8DD7DE3D208E557E91A369107A36721E5D6BDEB5BA0BEA24095510EBA1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/2-2-2.swatchbin", "80803B074B08F9F6E3AA3DA85C07EAF46200F06747545CF43FC648DD3B666F12" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/2-3-2.swatchbin", "178C7C763F58323FF26EAF3529121CC10E598C2057FA4BC02291448843F1F3D8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/0-0-0.swatchbin", "3322AC8D086F023A56E48FE02779093C4013F4AC83AF3535B4AC7607FCA1B60C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/1-1-0.swatchbin", "1671FE8AB478AFAD9CBB1995444D8BD2CEBFB0FFD5864DDCDE5A5A6D01731D5B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/1-1-1.swatchbin", "6EA4353B3E83E972454BA3D7DD6989E2A7CF339330DAB8300437B6A2A53FCD64" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/2-2-1.swatchbin", "0397E0734F94B2D3D882FAF4709A4A4220DA2DFCBE44A952ABE43F1DC2808B83" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/2-2-2.swatchbin", "C5384A52D2D888DB3DCD2325C8CB435E06E3BE1441C91D7D3126B5180907FE9B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/2-3-2.swatchbin", "42A4E8FE7C198D4A301A468B1146D54003FE274584EF6E53FB2B6A3C4B5CF0AE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-3.swatchbin", "L2621592:2B24A2F48E23D02F82E298F7644356D765C2D285D788E53BC922B13C383B2C46" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin", "L2621592:FC3EEE8DE8BCD7771316F2C1A47F98A8D76FA65D931B1912BB507A6BAFF31294" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin", "L2621592:A93367B348D24CE637A478EFD8388C2A70BE1B242F10B059DFBF24B36E848F4B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin", "L2621592:6E635E0E77D451F10404F80E9BF28C5160CF233C0C438420A791B230F41BEBE5" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin", "L2621592:8E183E04D2D0759837609126202574CF0A88763F46E8B3E7D3BA50B6511A19A0" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-5.swatchbin", "L2621592:47FA044F5D046F7A6C214E66632C40B0BA405B6E557B7A89551BE9B64FC092F7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-3.swatchbin", "L2621592:4D7EF1A5D3062A2C2E8FB25078B7CFF67608C17DB1F779F19C68D2540E111EC3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin", "L2621592:6923F7303ADB2CB7A78AD61DA6B9CD0A6074E527E1D0E1BD9AB57679ED11E0E5" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin", "L2621592:866D1969878812B62BC646A2CB16900F092EB1CE0586A6C487E8E1536B6E0B94" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin", "L2621592:D36A46A175D5874ABB4E1053E1E2EFBCFEFCDA8B83513538664E32FB875C1021" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin", "L2621592:BD306E96C95B3E1FC2872909345B44060DA642F81D2CECA356C67EC8F889AC51" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-5.swatchbin", "L2621592:C035A22A405CF4E0ED7D03F07C47E7FDB3B1B4430B5B161DDC11F9FA4195F3F1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-3.swatchbin", "L2621592:46C81436C8D17633FA6A3ED29711D2BE077BF5DFABB42CCFC28C578A3C6462B0" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin", "L2621592:F16878065C6773BC2DB0B4818ED5255D491004570D44D908F0301C3010374A9B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin", "L2621592:6FBC741E9A8982C865465DEBE5D2FFBB802C259AEEAA1DC69C604BAB8F0D3CBA" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin", "L2621592:A1B1F4439BEB872CFF54E2A4DF534E4CCC3B489AB2135077879F21F1FCFB029A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin", "L2621592:E7A73AE09A4626EBC5192F2D988182C55A91AD2E3371681892497D084D2C77D6" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-5.swatchbin", "L2621592:C1FB0ABF2F1C0F3FEDA8B10A29851322AA1D0AD205049279067CABB0838C9297" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-3.swatchbin", "L2621592:B842D7F86A7BD92D688B7DDAE303645BD7A1068CE10BC7ABFDD1FF135F17B617" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin", "L2621592:3DC6D1C6958BD4F05DF3342EAD9C433409EFDA354EF54D00B1C5C216934E8043" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin", "L2621592:68B0EB71DE3C9DB20CD79EFD2FC94AC7697D63B3D47D424022C28DE4D2A9A01D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin", "L2621592:B473FCD58BC9EC10892C1FEDFA02C6B0CD5962D0AA9194A5B79E53117FC27702" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin", "L2621592:A2DFF4B1DBACD2706004C0891048C04921495975CD733F77AD01F2BCC962D338" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-5.swatchbin", "L2621592:9A8E80D9D3DD738B08A68B93BA3B01B40D4C166504DF433BA3CFD164D6427C64" }
	};

	private static readonly Dictionary<string, byte[]> Prepared = new Dictionary<string, byte[]>();

	private static readonly Dictionary<string, string> industrialDetails = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-1-4.swatchbin", "7ED466323D5815E4DE6F0FB810A09B6FB7BAF8F9C592A8CAA037A4DCCBEB1AAF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-1-5.swatchbin", "F99801EDAAE3A1820204B4681A57DAB498F3465912B58A7BE7FC51508F7A8B6A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-2-5.swatchbin", "5AFF8DB6D5E4528312D5D8F5EB54BB06BB7EBFA28F89D528F8D8C2B5DFE2EC42" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-2-6.swatchbin", "E2B7591B0F5E50D46196B3D5D4543A3FF9039C53FC18DB580F3342EF34224AC4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-3.swatchbin", "CAF463F9E25F2AA62885BA50DAF15E802C1C2F2D8AD1713DC2B40EF1A88C46D7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-4.swatchbin", "86B044A3DD244EE83B554D1B4EAF8658AABD87BA6F69B2A291682E9FC0B54178" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-5.swatchbin", "1F486BEE8CA9301606A6E6E5463E7AFE8348F2B29533E162E431727AB1D4CB6F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-6.swatchbin", "E8E4F1803B0ADDDD83839B827B6CC565DA9EB9AC4621134C236141327C9BBB0F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-4.swatchbin", "C5159D7DE7DCC804136825A68FF48A34D217E25BD8C85367DB6C7A1E5A047FE9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-6.swatchbin", "F4B8510DA1CD2A36AFABF407205259895CE63475E6A3C0D62218F9A8867BB239" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-3.swatchbin", "03D6E7D8D90A97E476A66D5D03D4F692CDA102EDA0F547AE7350C81E949B3A68" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-6.swatchbin", "6D5B36A3196E4238AE5884EB6CEC7B0EFA245CFD86AF23F0F059E68898E08017" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-2.swatchbin", "FBAC842E451C67BB7162D49B5B3F925FC978FB31D9E0EF741D86D7A4135CDDB4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-1-4.swatchbin", "6435AB6600FC84990B82F7B14DA6B2DD9029BB3C7B2FE246F84E71EAD08226EF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-1-5.swatchbin", "E20B13ED6A901688B1F9A1C0FDD0436997D991892993D918ABA7E332D9A9D315" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-2-5.swatchbin", "3DB5F5CF9CA32025793FDDCA3F23481902EB7FF668EC74B30E1C2E83B05F4CAC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-2-6.swatchbin", "45F902D1DF08F798FC9DDB057448D52DCF1C2D63058171E7C564CBBB86784421" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-3.swatchbin", "5AD46EBDEB42EE02D06E1833509824A18B3C1E7112F28D1D0CE44E18D90FD2F3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-4.swatchbin", "FC2024EAA7D0854EED21DA8D78C1105D8815ABDA7BDED72A0B76AA7633CDE55A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-5.swatchbin", "4540F7246ACAF76127F471B35B11227509C0A6D4F613EECB2A0DE40B6857CE63" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-6.swatchbin", "95C3C37CC4778158C29950463F37AB064282C10D1AD515FB9864000D7FAA163F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-4.swatchbin", "76B8CA13F63D60B068FD2F73220DAAE046F47DBF054736F974C2C9B8EB0D50DF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-6.swatchbin", "8A5584DEC95C25D3B17F6761F5120A76B5490A2B0104DE5EFE94D819F4E2FFA7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-3.swatchbin", "76720AC6E966B68BBDBEB8475EA55A8FD85461267F6C405DBE842826FC48BD50" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-6.swatchbin", "24DB8F61DEB3F358B4BD1621F1169FC3EB8C758AF0CA86A4DB1C7F5223588680" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-2.swatchbin", "45A996B3C681D4B1CD4BC581A2758E865EC54676CBD1DFDD552082A3F83E3389" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-1-4.swatchbin", "24C4686499898205A03313E872F2AD9D85772832F3E7B4C3CE88538B34409D2C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-1-5.swatchbin", "4677432C2C96DEDD8A70BF816C225CF52FC8CDBF12F5480FA040E0B345DE05DE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-2-5.swatchbin", "569EB5087F9507C81E2B99EED6387908A93653CA9F28CC696C7D6FA859F0F62A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-2-6.swatchbin", "C3EF72715D834D36A6C69F361E5144AB7AD01FEA0CBD11B58B1E889EDB5B9B2D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-3.swatchbin", "7E180BA75A161E884D23E6491A684E2B7EFF11AB0F5A8D02EB6ECB4EAF42EC48" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-4.swatchbin", "C8F674433A47E4694CEF30CEA89B9F4466088C4083817A247228B25E739EFB0C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-5.swatchbin", "E21DBDDFB1FB6A6024AB07DB14C2E749544F136F7251AED282C8C4760F8453B1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-6.swatchbin", "5254F5A9118A083A93E9CAF77D4A333F12D420B4A824605FCE73493A83C62001" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-4.swatchbin", "8AC241BDE672D47B5A4D6FB726642027FA6ADCE77B02C15D886186DB201A6BBF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-6.swatchbin", "F2DBC284CE915BEBBED083F654B7836502F4BBBE409AD207677244118CEB9575" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-3.swatchbin", "6DF88C9F2D1F3F23646537E3051614DE758D34400F7956DFAD2F798AA2D13A9C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-6.swatchbin", "542A2F30D15EFD7F7E3F1FEC92311B6D9C77736E05487A09C649F2E1FE1B77A2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-2.swatchbin", "88B49859C292150FEC659836C6644E1BE6E52520AB20F4633DACC4191494BE49" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-1-4.swatchbin", "A6B616CF5D7DB61FFDF3D66D569379C689DF9DF530669E671D8050FB5AAF4A67" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-1-5.swatchbin", "486E7DFEA6CA7501C7C38D353B2A328F047F0D685EFBB1F185318DBFF5A96B88" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-2-5.swatchbin", "AD2D171421C3B56F14D2A23470C01027FB2C993143788FAD5650907952663EB6" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-2-6.swatchbin", "7D501F3A60BC0B892F11F6135D680D68345CAAF9C94045C4255675137D463931" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-3.swatchbin", "E8CB6343E8C8277AE49CA33FEB0B347833CABACDCEF4A2DF1D69C52DEB5D8015" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-4.swatchbin", "D57436E6FE4A9B144405A00D8C6BDF31128F623B0C62F51A615A28448F135742" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-5.swatchbin", "D9E2570712AB3F214C588FC7BE6F89307068ACC4D63EEF01826DA3F82FBB3528" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-6.swatchbin", "0AEBCA6B062D2E6E9F7E1F6BB45C4814B907C693A69B1D4C2D5C0F43D40C9619" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-4.swatchbin", "F903D8F6E5821B93132D05D1AF6442B600EB84C3396BA8964337EB2AC8148C1C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-6.swatchbin", "86DB5B0B37AEB89F85A4F4D8B97A9DB28350E95CCF08C93ADF3AB55BE9365682" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-3.swatchbin", "811F7190D2B964030402E7A5DA5EBCA48218352408FFF0470EBA3F133D6B9B91" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-6.swatchbin", "C11E0CC7BEF0BCD8D9E5B6F5755A452A4DB0A3B453A363501A918400E8C9636B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-2.swatchbin", "BEBF00DCA0A2BE89B1861B272412DE323FDB0FAF0885F6EABC93E717DAB186CE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-1.swatchbin", "57782EEEF877F9D1595BC2601C68F3D778795AAC47BD20A4D0BB9798A03B70EC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-2.swatchbin", "B6B9F667890773D2D2CD66980543A7FA6453976CAB7B0AF55FA858B959779BF4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-1.swatchbin", "7C6BE594EB654382D5AE2702191FE723E8282BE66FCAE345A63ED247AF3B1CDF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-2.swatchbin", "542564A9F23CAB91FF4CD042AA612EE2A08704507758E50C63E70ACDEBF91304" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-3.swatchbin", "BE027AF7092E7B6D9D9AD8889AC8602875C471D046757E66CD726324BFA9C050" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-1.swatchbin", "D310608A7EB4A2E1A8089F8DEC9F498D96EFB429A29BA50DDA3131776D901B73" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-2.swatchbin", "8D171F16A713BA178E65151077DFF3C60938376A86A2302B2439E55175938EB3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-1.swatchbin", "99F2AAB5BD625062AF9C6DEF6B40DD1556DCC86457EE6630310C1B082F4FDDB2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-2.swatchbin", "B629503BE92FCFA2A83776AB10BD43DEF7E3A6EBBFC8D78EF7CB8822B3A59738" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-3.swatchbin", "25FCA935A2F8E9EC191DD53EFEC2F248E3F60199AF0F022054755B792E216452" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-1.swatchbin", "8A09DADC3C4E81CD9A71ADA97F6E295882FF5BAE727FCE3AE3FF53C65660A2EB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-2.swatchbin", "FA72F82C78A3EF8F39373F605A65D86233D5035520F926B5813326989D90424C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-1.swatchbin", "3135D4D833CA8EE2336957458B393F8F59EE9E936F08FBF7B2E43978841C0F6D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-2.swatchbin", "05B090508B6731A6C7713C52336B3CAF5DD4B25A3F0EE5882F97B6C3A4550B2F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-3.swatchbin", "6B5409F89A5BB77988AF038DF780B3C43004816F6208F0BF6EFD003C56885487" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-1.swatchbin", "439E342101FD469F8356EC5D98A2C8B78AA38BB99BE6C00C8C662BE15C22D695" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-2.swatchbin", "229FAF1D4FBEE53146B5C236BEC7F379B4DBC161E7E8E64BD7641A3BD5369551" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-1.swatchbin", "77572653E0887C78102E6C89FBFCBD53C94D5DCEC60E8538A72965FFB554EC53" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-2.swatchbin", "3FFB28D9B7EEF6027D91BA9E7594D2AAB9BE0EC45E24864DA3D2D1BA35CE32C3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-3.swatchbin", "71B8E2343E6F49B807EA8A5E66BE5055F5D38945348B1C4C7358DFC011A49E2B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-3.swatchbin", "2AA5DD204830B637534FE5E14D763DEB8475CEC28CE817B681E0E89242607CDA" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-3.swatchbin", "E390C5527623A43E41A4E5A7C87D6BB092F6F3CB69BBD84C2A0862596217796E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-3.swatchbin", "FAD16DD8FF969F158F63078A27E7B1255F180064324200C280E07BFD64E78B2C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-3.swatchbin", "9BD6F294EEA540D8323E12FEB44A060D2B9F5C8F82F6DA60CCA09BAFB633A327" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin", "21C369A4B2DF8A7B6019DBFC1D1C4069D5EB5E187FA5A1C06D2D135984DAEE2E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin", "DB917E7665E9F5CD628D234052F6E81B8FFD416DB879173EC5041E51529F8AE1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin", "60524FC510134C6AF5CC568F6A0F70154312A59F509FA9E4EAE6D7AED6E9B1A3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin", "B213AA9F32F1DAB351D2F5D6DDBAD87B76ABEF41C74DBDE00C6C576CF5ED4D6A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-5.swatchbin", "A3DAD6B55069930ED06067AC53F34549DF366598787C6BA284DB9E2C01BA36E3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin", "DCE26FFC145F6A464F3FCA11290E1598A0D88BD9AAA9FDBED91E22F5EC7EF143" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin", "328175AB736EC006611384D6CD2947D7F63CDCFBBD3E05217EE037D6B7AC1BAC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin", "17EC653B3F3B2AFE5A3A8FB50D7E3B0A779F04FBE85D43494DE805BE7A298377" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin", "AAEEDDB49A6B1ED34341D9DCCCA5C8CD7C14457EAAD4C7605907DF3E6837A756" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-5.swatchbin", "56E7BC8A12A46E61E3413D1AE4D72EB5A21AE9C99B06DF2BE5BE12260B41BDBA" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin", "B0DFF363EA09AF8DA61590CD378F298CF401017C6AB46D2F9EFD93F78C7B77DE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin", "2BFB276705D0DC38BEF2E743A625292134697CC5B1CCC20892B8A5621AC2D579" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin", "19C6D3831EBA142934EE1A8A81DCF1B72197E54B4653C67297ACA7ADC2E9E623" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin", "14C3E5DC101C633F78FA9B3CFFB00B2C016F0FBFCD2D8BB703432F0D562FABE8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-5.swatchbin", "537DCF5CEDD8484C6C7C2BB11E085A83C9E6BEB36D4ECA857F56F79230A46915" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin", "8173441A603BEB5443E9A67B59A4F8FCD77286E4D8DF3F5CABA1B5D7C4366A95" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin", "CC2374630A73E54E574BD8D6D0DA0C4FFB0086EE7EF4265B30134349632059DA" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin", "44790DFA5498F1A63DE2232A4B05969BC2558D078A49BFB31EE336F82E608989" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin", "D7A6FF63BC9BE714719F344DE3821CB27ADC476F13A5BEC4255DC88E8AFA20F2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-5.swatchbin", "1FD7AEBBC0AC1E5BCB9D3837A1D574D1FDE94964A122C2634418A5FB9BF87DE9" }
	};

	private static readonly Dictionary<string, string> mixedLandmarks = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-1-4.swatchbin", "L2621592:4052F5D02BFA949B6B5F01D410A782461329DABE6E9C42B708ADC2F7F2D27B07" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-1-5.swatchbin", "L2621592:247240A0444970C9279B45B80DE3EEFCDE0093D40B74E6B4C590494EEF71F6C7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-2-5.swatchbin", "L2621592:6106A3DD6A8D2DEBA67A487A263364D77A9E7D895DC920662582CF93B2A35CEB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-2-6.swatchbin", "L2621592:AECDE8F2E0C641ABAB5410FF7B3656BB4567910AB34ECE64E585713A507FBDDB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-3.swatchbin", "L2621592:BA114E6625D06DA84CB6D8860DC1CD34361E7D5E316344FF7E7D9DAED2AE0002" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-4.swatchbin", "L2621592:79A7A2960366C89AC9D4E9ADE3386E74B76C4D9830EE1157CAC9FEEB4E1E03E8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-5.swatchbin", "L2621592:4203F25F76AB6862F0A391C3AC1F9D9EA753770AC500A0084F6D5B8A2E384FE1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-6.swatchbin", "L2621592:1E30A061CA27705CBD71B934559A7640935EDE24F67F7018D0B7315E6AF22DB8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-4.swatchbin", "L2621592:C0E4D8F3F8AFD0320ADA8315DE42467237023483A52CDFF71A4DC1D92EAA008F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-6.swatchbin", "L2621592:CAC77965EE66EC484B32398BF53AF93760D86247FA427CBC5AF851C1694A0920" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-3.swatchbin", "L2621592:4C5652A848BEA3259149039DE79B73E2EB896943A0FC95929BE9B15400E72134" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-6.swatchbin", "L2621592:4A1B7AAFC7C07294AC946622E6DE719EF6F73BA410BB689A0D9F0B46A089DF32" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-2.swatchbin", "L2621592:00347C14D0003A539BB428794D73E71724DCE719058B5DBD4D487A0E8CD3AC9B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-1-4.swatchbin", "L2621592:E63A5413D4ABD1977A7DD59AE23D46E8648D4E158FFB7461F4AF7B3F0144DE18" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-1-5.swatchbin", "L2621592:574ED5AFB24DF70ECB17AD4B6E53C3CA1CE764CC7D67E048F79EF18AF27864DD" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-2-5.swatchbin", "L2621592:AB3A1743001048AB1930490CC139FAC307EA92716F366D58A3CA86C757C3538D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-2-6.swatchbin", "L2621592:8C1C089EAA9A489D388CD2117EF30FA58C836B1F765F06A334A846220530493C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-3.swatchbin", "L2621592:2CA8902C0FEA26AB0B1B86075C3585D64FDA931C20DF60BE355F7301A74B0947" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-4.swatchbin", "L2621592:AF78CC529F513B1E1D8828825B5E243E77947811D7BB47F8E4011692C0EEE166" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-5.swatchbin", "L2621592:DCFCDD98DB494DEB2795D71F37BF43D783AB1EC9E4E6C73F6997AE07F6FA5D3F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-6.swatchbin", "L2621592:CF73FACF83E9B421B78CF92DC4F8E8DBA5C1ED7448EBA2A24DA9D558C7545BC2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-4.swatchbin", "L2621592:45F2430C741E5A9BA03566BB3388F53AC6FDBB78F9ECAACFCAAC788DF8B4D0D6" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-6.swatchbin", "L2621592:48703678A7D5825DD94DB6F6D2BC4BC7CB63CDB71320CCF2CA90D265464A5BD9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-3.swatchbin", "L2621592:5EED0804EBFB552779E2724033AAFB0277E998575657B5F424AEC12E604E7C41" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-6.swatchbin", "L2621592:F9FBFE5CF9667C770FD1113C5BF67C2E5D94C37FAB4A4ACB2BBB3F825689A572" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-2.swatchbin", "L2621592:221803047B5EA5F69FF2E419C00DBF9554E5DC121B2E5DB2C37DF8CF7517CB61" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-1-4.swatchbin", "L2621592:6D6B8B51FD8B18C8972EE190AA97414E643BC131ACDB2E4D83A57F7F0266ED30" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-1-5.swatchbin", "L2621592:CA814AA0AA6FF40194A6B4101C354B82E4D211D256B5C0491792F7331E7E46DE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-2-5.swatchbin", "L2621592:A1BA8D52E860CA713C6E56CE0A70D53ED403BD0CC9E854A2657F35F89FDA33FD" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-2-6.swatchbin", "L2621592:7F9F7D9441E0D30848DF81DF0CE8F42F20481FC9F7E29CDDE15A786F58664620" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-3.swatchbin", "L2621592:9B36F54B7333E8C8174CBF743878755737EF90B8B793A55C96FBA7262D7B563D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-4.swatchbin", "L2621592:81066ABDBB46E6AD2B9ED68015B8E70CFFF27891B39F58C4C98ED182B3BFC630" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-5.swatchbin", "L2621592:680B0198B9ADB6461F2FED260E9EB188A705F60A1F16BDF0FEE1078FE35C82F2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-6.swatchbin", "L2621592:5319FFAB9F5F2DDC2E4BC738485F1796EF6C476019F23726C24CEF3DC3EBD465" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-4.swatchbin", "L2621592:742D0FEC826F98DB485DFDE5B09643594C9DFDE55C06823C8EF0F693298C2475" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-6.swatchbin", "L2621592:79D9529BAD639706DFB30862B685E3C4F79ECC0276D11EE307F7E9DB82113705" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-3.swatchbin", "L2621592:B9087EC3CEED1EC11F5FF3B062394631F543961D14376B577825ED702DBC22A6" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-6.swatchbin", "L2621592:4B673EBF746C7D7C9E45376113336FBC1BA5656292360B62E3A9EDBE6B110513" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-2.swatchbin", "L2621592:DE0386526ADAABB617E9180EC7010124A69F2D8E10400AEFBD3CEA65D7F5E9CE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-1-4.swatchbin", "L2621592:7D16AC9B020B093453BD27718C3C85EADB05C740550671621DAE45BB0EA62B40" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-1-5.swatchbin", "L2621592:C0D73C152103B04553738637326CE740A97DDF71445CB4A03BE2CB66B4C532C0" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-2-5.swatchbin", "L2621592:68CDB72A21F34BF82913221DBD032F3D6EC51F10FAB1A0AB134DA5919B615B02" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-2-6.swatchbin", "L2621592:C518E1B8E41FBEE054AE88C1566D79B38D9AF95BD87837FA2FF4B98FD37CA7A9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-3.swatchbin", "L2621592:2258708F6C9F9F9080948E5BC4846872A88F8A485A28F56ADE426351B3281C2A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-4.swatchbin", "L2621592:394C9BD56A49D7DF5C86745602A8B0FB29CB55CA4644FDEA31F39E6BFBA5BC32" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-5.swatchbin", "L2621592:EEE3B97813FAFCEA1B8B11161E10A9DD41B6C6B4687D48B5391FF30129B03EA3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-6.swatchbin", "L2621592:7FED2C2C63C6823B45435ADDB7F49472681957920CFBFD5B09982E3AB459855F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-4.swatchbin", "L2621592:4A02F7ECA249047F11D7B2F270CA66F63234499B8589E5FF7CA90A4F86CA00D2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-6.swatchbin", "L2621592:3733D394C779308B3722280B3F9643B752F55B2BA969E9CA4F278B205B5DE85E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-3.swatchbin", "L2621592:0AF598A1CC4731F89E111C32770541D1B1007F35EF88572659FCD1A00DABFA5E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-6.swatchbin", "L2621592:61D62C865B96D68661E30CC3112A800BA873F9F7E0C39360AD86D4BA0707596A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-2.swatchbin", "L2621592:1CEAA48D1699F1BABBB85B163E6C5B4A5C023389CE5A45F841BDB68AECAE7109" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-1.swatchbin", "L2621592:096686D30ED03B02532885A036E2425C8D47D6B24D742F99DB8A1E45D3BC5661" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-2.swatchbin", "L2621592:394D305D7FAA5F78A8B0D046241D4C7AA365682DFC1B355DE1B19B102A0AE01E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-1.swatchbin", "L2621592:22B98EEBE74B0FD01010E42D9808F77C13BDF335BD662145FC9669B081B9CFAA" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-2.swatchbin", "L2621592:59D18B32B9FE9DBB9E2D445EFD8FF9C46E63D19506FFEF28D5AF166E6795E1FC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-3.swatchbin", "L2621592:B2FCD20ADE63BE608460097CBE47C65CF4820F5E2C25ABBA09D323B4CC760CFB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-1.swatchbin", "L2621592:42F3566A05C6DAF8F3F370A47358C42ACBDDA79DB4225D42FF7115AA6381EBFB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-2.swatchbin", "L2621592:EFFA77AB44B372F75AFD75709FA7D553C872CA182AFF68457974BB48FC95E982" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-1.swatchbin", "L2621592:7A2AFD5B907708C2D515BA21C1715A80CBDFDF4B3AA648B4C1EFD32C55309F88" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-2.swatchbin", "L2621592:48C0458AD9068846E50D577FA7E7B08E5DAD273E5B3B32E1106B5E135710473D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-3.swatchbin", "L2621592:632CF28C4746A2AA522299C6B8352FDF112CD83612F0A34F5A0244A98C52281D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-1.swatchbin", "L2621592:C9F57812A1308D5F65D6070D1318DB18BF3A002CCDC8A2073D22B8B86A28C53C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-2.swatchbin", "L2621592:7629D56712B87F8811AE96371CC2E43632F9811268E61DF93C71D9DBDCDCB0B4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-1.swatchbin", "L2621592:A26CF44F2F8F9646C61E6D024171DB8429B6057522EF3C7E91B58CBC147FA35C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-2.swatchbin", "L2621592:FCF2ED22D03C087495B18D15F226D1BA0687AC4E3CC960CFCF2422BCD2DC0377" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-3.swatchbin", "L2621592:DD3AA5A87DBD1C3C2FF570AE48547465C138743F2D8ED2E298628218F889E85A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-1.swatchbin", "L2621592:62F14A96E2D8477A4AB00BAA838B4AF7CBDBEC0F77782A74177F5B59CDA90501" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-2.swatchbin", "L2621592:8DD5C765DBBAA3461B44B947EE0658C33B78D94DCB8B994535767FA55765144C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-1.swatchbin", "L2621592:543A43EA596B7DE41AE5600DB00C6E5CBBD418452B6969756D3694DD71E1411B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-2.swatchbin", "L2621592:ACA3228029BFE4622B51F6DA49DB1177E1CAF5482CA6454828DE513A35951355" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-3.swatchbin", "L2621592:F1164E404D88535232441377563B71268C4D89291BC4F724B6796F5B3B21A271" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/0-0-0.swatchbin", "C78A82CFC41A4FED60FAB5EBB7A283E3340228D1D29342AC4F80058E98DAE260" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/1-1-0.swatchbin", "FA2045F2FFFFF0C4097BE4673BAF32E4C098A61BC9E7CC6C86EBF329710D652C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/1-1-1.swatchbin", "1D8B3FA0C12810EB300744255D6B09FA85271D6587CA08FDF64709489BA4E7AF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/2-2-1.swatchbin", "3E897A90CFC1220569384614FDF435EF4BB429FB0B8CE39A05E3267B35C8CD1C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/2-2-2.swatchbin", "FD896714F90CF707AD83BA89BF3D3C5A8DE8235097212C3D827DF91E7FD55BB2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/2-3-2.swatchbin", "65AA7B9F4BFC6F3C1490F7B266888E02366AB9D32B2A6A91FAFE37E5D64B02E2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/0-0-0.swatchbin", "97B1E1F1BDF0620B6AAB25083D72C631515C5BBDC0F03CEB84B7DD257389E932" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/1-1-0.swatchbin", "02C8A2A797EF25EDDC172F46B7C2088EB86556501774EC0F7FBEE609BF959B72" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/1-1-1.swatchbin", "5D647D30BD74C790DEDEECA0F78B1531AACF08D26135556D0381AD3549F69462" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/2-2-1.swatchbin", "97A64DDB9610D891EB2CD4B1554E118020C83378E1C8D1CAF6E1863D8D7C69E9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/2-2-2.swatchbin", "46EC6B0E4CC16A52CBF084B70292DE3B5F6865406C4532B337CE73BEE051D31C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/2-3-2.swatchbin", "15BBFD13708075821937668DCE8571FB18FBBA0485893E1EA630E570E3F7AB0A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/0-0-0.swatchbin", "59997C3B89D8F6BC7A063CDA36E51C353785D841BC3CADD9D11F7C82B46DADA1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/1-1-0.swatchbin", "D2AEDAFD8AAAB678E8A2A8D331CC12AAD1AF6EEDD31D31FB0B51698A3535273D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/1-1-1.swatchbin", "1F6A8D87818F25B573BF8A36710D867490F76B754C11DDED7D95AC2C94510A98" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/2-2-1.swatchbin", "0EE1ED8DD7DE3D208E557E91A369107A36721E5D6BDEB5BA0BEA24095510EBA1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/2-2-2.swatchbin", "80803B074B08F9F6E3AA3DA85C07EAF46200F06747545CF43FC648DD3B666F12" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/2-3-2.swatchbin", "178C7C763F58323FF26EAF3529121CC10E598C2057FA4BC02291448843F1F3D8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/0-0-0.swatchbin", "3322AC8D086F023A56E48FE02779093C4013F4AC83AF3535B4AC7607FCA1B60C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/1-1-0.swatchbin", "1671FE8AB478AFAD9CBB1995444D8BD2CEBFB0FFD5864DDCDE5A5A6D01731D5B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/1-1-1.swatchbin", "6EA4353B3E83E972454BA3D7DD6989E2A7CF339330DAB8300437B6A2A53FCD64" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/2-2-1.swatchbin", "0397E0734F94B2D3D882FAF4709A4A4220DA2DFCBE44A952ABE43F1DC2808B83" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/2-2-2.swatchbin", "C5384A52D2D888DB3DCD2325C8CB435E06E3BE1441C91D7D3126B5180907FE9B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/2-3-2.swatchbin", "42A4E8FE7C198D4A301A468B1146D54003FE274584EF6E53FB2B6A3C4B5CF0AE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-3.swatchbin", "L2621592:A8E0A10463C11F126DA2B2DE8C8E71B9B987E1CF219A9A300EBE130B6563A276" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin", "L2621592:DF86B1068D42E426A54C2DEB80CB0EA77105ED7434308069BE1AB67BF0B34D56" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin", "L2621592:19FF9BE10817A55E495A6AABF921F10777AA0EDB8D40651E62B6135C403FA170" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin", "L2621592:CB658FDD1B5A75345F8B205C1973ED8B81354D31B7A8271D8A2C92F79867B506" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin", "L2621592:C858C6F90B3D80835BA4702608D0694642203A47A297810F45356DCEC769663D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-5.swatchbin", "L2621592:7A618FBB0EF66B233B28BB4910A2316B904B7DEB67049B6DB095FF2C566D83DC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-3.swatchbin", "L2621592:30A3C4DC342E7A77DC5EBACA57BD6BA48D96159C09E21DC0E03345D6C7C529F7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin", "L2621592:C704F5CDF58D5B9983506C28241C610D77DA9F339D90E301C636DE2ED8E2950D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin", "L2621592:09B53BE8D0D3527FB621AF0740320A46BDF3136F12E055364CB1B45B986340E4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin", "L2621592:27F0D212C94C17B88B9BD2E76AD133F22E8E1BD405F26C84716BFF3B44CCC7DC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin", "L2621592:CC868F60C6943D30BA60042D8F9F2F16F519D2B90FC113C4C2251EA73FC10477" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-5.swatchbin", "L2621592:F46C189FD8529D0ACADE8095DEF38B128E5A6ADF085671E0612CA7ADF6947C78" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-3.swatchbin", "L2621592:1E64E2BAAD2B83C39AEC9FF2C324CBC33AAB9E52B05FDB65520F0FAF0472420B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin", "L2621592:8040C408623A163D7441A7B356CFFF5D03DD5C28195306C47312468C02317499" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin", "L2621592:8C0F4058FDA567F2EA375DF3A38BC7A2C824EE2FE75F082A669085FF6A77D109" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin", "L2621592:CCB0CB190A5644A518713C0CB5423C873E492B01FA1A6B40ECD239C6054929FD" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin", "L2621592:D1B7E86C364B077F74C8C0E76E9AA72314C9301C9919583B50DE93E8D7C7ED61" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-5.swatchbin", "L2621592:64F8A822D3F044165A1D1CE46751B02CCFDBA2E2008D69D7B90CA7FB28B878E1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-3.swatchbin", "L2621592:91EC1D30685E8EEA8B5B2D4CF0D01BDEB83C31325176D27F056EA9EA3B8FC896" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin", "L2621592:D52CEA535F93E2727C5BD177FDD6F8062429BD31313DE2E52D7356620101059B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin", "L2621592:ED692C64DE2CF39E2ED9B1A7C5474A43806423519E5F8E60A79E0DFE49218622" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin", "L2621592:5C73A64D32005D93CDB4F87C854A336E04E0F4376ECA2F5D44E03373B7C25C32" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin", "L2621592:CC776AC5D60CC791044002CDCFFDA5011021D538CD720CAF0FAA5C22B9567B3A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-5.swatchbin", "L2621592:AE326DF8629391069E35DE8F613763DF22CC0D6B58E6F8C99AD2B471F17E07F4" }
	};

	private static readonly Dictionary<string, string> mixedDetails = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-1-4.swatchbin", "7ED466323D5815E4DE6F0FB810A09B6FB7BAF8F9C592A8CAA037A4DCCBEB1AAF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-1-5.swatchbin", "F99801EDAAE3A1820204B4681A57DAB498F3465912B58A7BE7FC51508F7A8B6A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-2-5.swatchbin", "5AFF8DB6D5E4528312D5D8F5EB54BB06BB7EBFA28F89D528F8D8C2B5DFE2EC42" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-2-6.swatchbin", "E2B7591B0F5E50D46196B3D5D4543A3FF9039C53FC18DB580F3342EF34224AC4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-3.swatchbin", "CAF463F9E25F2AA62885BA50DAF15E802C1C2F2D8AD1713DC2B40EF1A88C46D7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-4.swatchbin", "86B044A3DD244EE83B554D1B4EAF8658AABD87BA6F69B2A291682E9FC0B54178" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-5.swatchbin", "1F486BEE8CA9301606A6E6E5463E7AFE8348F2B29533E162E431727AB1D4CB6F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-3-6.swatchbin", "E8E4F1803B0ADDDD83839B827B6CC565DA9EB9AC4621134C236141327C9BBB0F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-4.swatchbin", "C5159D7DE7DCC804136825A68FF48A34D217E25BD8C85367DB6C7A1E5A047FE9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-6.swatchbin", "F4B8510DA1CD2A36AFABF407205259895CE63475E6A3C0D62218F9A8867BB239" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-3.swatchbin", "03D6E7D8D90A97E476A66D5D03D4F692CDA102EDA0F547AE7350C81E949B3A68" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-6.swatchbin", "6D5B36A3196E4238AE5884EB6CEC7B0EFA245CFD86AF23F0F059E68898E08017" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-2.swatchbin", "FBAC842E451C67BB7162D49B5B3F925FC978FB31D9E0EF741D86D7A4135CDDB4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-1-4.swatchbin", "6435AB6600FC84990B82F7B14DA6B2DD9029BB3C7B2FE246F84E71EAD08226EF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-1-5.swatchbin", "E20B13ED6A901688B1F9A1C0FDD0436997D991892993D918ABA7E332D9A9D315" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-2-5.swatchbin", "3DB5F5CF9CA32025793FDDCA3F23481902EB7FF668EC74B30E1C2E83B05F4CAC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-2-6.swatchbin", "45F902D1DF08F798FC9DDB057448D52DCF1C2D63058171E7C564CBBB86784421" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-3.swatchbin", "5AD46EBDEB42EE02D06E1833509824A18B3C1E7112F28D1D0CE44E18D90FD2F3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-4.swatchbin", "FC2024EAA7D0854EED21DA8D78C1105D8815ABDA7BDED72A0B76AA7633CDE55A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-5.swatchbin", "4540F7246ACAF76127F471B35B11227509C0A6D4F613EECB2A0DE40B6857CE63" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-3-6.swatchbin", "95C3C37CC4778158C29950463F37AB064282C10D1AD515FB9864000D7FAA163F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-4.swatchbin", "76B8CA13F63D60B068FD2F73220DAAE046F47DBF054736F974C2C9B8EB0D50DF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-6.swatchbin", "8A5584DEC95C25D3B17F6761F5120A76B5490A2B0104DE5EFE94D819F4E2FFA7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-3.swatchbin", "76720AC6E966B68BBDBEB8475EA55A8FD85461267F6C405DBE842826FC48BD50" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-6.swatchbin", "24DB8F61DEB3F358B4BD1621F1169FC3EB8C758AF0CA86A4DB1C7F5223588680" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-2.swatchbin", "45A996B3C681D4B1CD4BC581A2758E865EC54676CBD1DFDD552082A3F83E3389" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-1-4.swatchbin", "24C4686499898205A03313E872F2AD9D85772832F3E7B4C3CE88538B34409D2C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-1-5.swatchbin", "4677432C2C96DEDD8A70BF816C225CF52FC8CDBF12F5480FA040E0B345DE05DE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-2-5.swatchbin", "569EB5087F9507C81E2B99EED6387908A93653CA9F28CC696C7D6FA859F0F62A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-2-6.swatchbin", "C3EF72715D834D36A6C69F361E5144AB7AD01FEA0CBD11B58B1E889EDB5B9B2D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-3.swatchbin", "7E180BA75A161E884D23E6491A684E2B7EFF11AB0F5A8D02EB6ECB4EAF42EC48" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-4.swatchbin", "C8F674433A47E4694CEF30CEA89B9F4466088C4083817A247228B25E739EFB0C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-5.swatchbin", "E21DBDDFB1FB6A6024AB07DB14C2E749544F136F7251AED282C8C4760F8453B1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-3-6.swatchbin", "5254F5A9118A083A93E9CAF77D4A333F12D420B4A824605FCE73493A83C62001" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-4.swatchbin", "8AC241BDE672D47B5A4D6FB726642027FA6ADCE77B02C15D886186DB201A6BBF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-6.swatchbin", "F2DBC284CE915BEBBED083F654B7836502F4BBBE409AD207677244118CEB9575" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-3.swatchbin", "6DF88C9F2D1F3F23646537E3051614DE758D34400F7956DFAD2F798AA2D13A9C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-6.swatchbin", "542A2F30D15EFD7F7E3F1FEC92311B6D9C77736E05487A09C649F2E1FE1B77A2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-2.swatchbin", "88B49859C292150FEC659836C6644E1BE6E52520AB20F4633DACC4191494BE49" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-1-4.swatchbin", "A6B616CF5D7DB61FFDF3D66D569379C689DF9DF530669E671D8050FB5AAF4A67" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-1-5.swatchbin", "486E7DFEA6CA7501C7C38D353B2A328F047F0D685EFBB1F185318DBFF5A96B88" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-2-5.swatchbin", "AD2D171421C3B56F14D2A23470C01027FB2C993143788FAD5650907952663EB6" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-2-6.swatchbin", "7D501F3A60BC0B892F11F6135D680D68345CAAF9C94045C4255675137D463931" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-3.swatchbin", "E8CB6343E8C8277AE49CA33FEB0B347833CABACDCEF4A2DF1D69C52DEB5D8015" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-4.swatchbin", "D57436E6FE4A9B144405A00D8C6BDF31128F623B0C62F51A615A28448F135742" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-5.swatchbin", "D9E2570712AB3F214C588FC7BE6F89307068ACC4D63EEF01826DA3F82FBB3528" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-3-6.swatchbin", "0AEBCA6B062D2E6E9F7E1F6BB45C4814B907C693A69B1D4C2D5C0F43D40C9619" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-4.swatchbin", "F903D8F6E5821B93132D05D1AF6442B600EB84C3396BA8964337EB2AC8148C1C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-6.swatchbin", "86DB5B0B37AEB89F85A4F4D8B97A9DB28350E95CCF08C93ADF3AB55BE9365682" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-3.swatchbin", "811F7190D2B964030402E7A5DA5EBCA48218352408FFF0470EBA3F133D6B9B91" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-6.swatchbin", "C11E0CC7BEF0BCD8D9E5B6F5755A452A4DB0A3B453A363501A918400E8C9636B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-2.swatchbin", "BEBF00DCA0A2BE89B1861B272412DE323FDB0FAF0885F6EABC93E717DAB186CE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-1.swatchbin", "57782EEEF877F9D1595BC2601C68F3D778795AAC47BD20A4D0BB9798A03B70EC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-2.swatchbin", "B6B9F667890773D2D2CD66980543A7FA6453976CAB7B0AF55FA858B959779BF4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-1.swatchbin", "7C6BE594EB654382D5AE2702191FE723E8282BE66FCAE345A63ED247AF3B1CDF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-2.swatchbin", "542564A9F23CAB91FF4CD042AA612EE2A08704507758E50C63E70ACDEBF91304" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-3.swatchbin", "BE027AF7092E7B6D9D9AD8889AC8602875C471D046757E66CD726324BFA9C050" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-1.swatchbin", "D310608A7EB4A2E1A8089F8DEC9F498D96EFB429A29BA50DDA3131776D901B73" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-2.swatchbin", "8D171F16A713BA178E65151077DFF3C60938376A86A2302B2439E55175938EB3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-1.swatchbin", "99F2AAB5BD625062AF9C6DEF6B40DD1556DCC86457EE6630310C1B082F4FDDB2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-2.swatchbin", "B629503BE92FCFA2A83776AB10BD43DEF7E3A6EBBFC8D78EF7CB8822B3A59738" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-3.swatchbin", "25FCA935A2F8E9EC191DD53EFEC2F248E3F60199AF0F022054755B792E216452" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-1.swatchbin", "8A09DADC3C4E81CD9A71ADA97F6E295882FF5BAE727FCE3AE3FF53C65660A2EB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-2.swatchbin", "FA72F82C78A3EF8F39373F605A65D86233D5035520F926B5813326989D90424C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-1.swatchbin", "3135D4D833CA8EE2336957458B393F8F59EE9E936F08FBF7B2E43978841C0F6D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-2.swatchbin", "05B090508B6731A6C7713C52336B3CAF5DD4B25A3F0EE5882F97B6C3A4550B2F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-3.swatchbin", "6B5409F89A5BB77988AF038DF780B3C43004816F6208F0BF6EFD003C56885487" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-1.swatchbin", "439E342101FD469F8356EC5D98A2C8B78AA38BB99BE6C00C8C662BE15C22D695" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-2.swatchbin", "229FAF1D4FBEE53146B5C236BEC7F379B4DBC161E7E8E64BD7641A3BD5369551" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-1.swatchbin", "77572653E0887C78102E6C89FBFCBD53C94D5DCEC60E8538A72965FFB554EC53" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-2.swatchbin", "3FFB28D9B7EEF6027D91BA9E7594D2AAB9BE0EC45E24864DA3D2D1BA35CE32C3" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-3.swatchbin", "71B8E2343E6F49B807EA8A5E66BE5055F5D38945348B1C4C7358DFC011A49E2B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-3.swatchbin", "AF147F3C325AE9BB1377475E1F3482EEFD4755CFAEBC2B30438F0B0A58CB8833" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-3.swatchbin", "AA4A92AECD1C08EAA681FA3EE1A98C2FA021177F80887E412E1639CB997C0BFF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-3.swatchbin", "844AB9DB4F3D3585E441BC05E7D33A3B2382B173BB5AE6F14C5D6E840562592D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-3.swatchbin", "F593F3EE278B1517E825C5DC9FF00E66283C01A34E9266315B475E75A1828882" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin", "7E0C4FE5DF899E58B2BF887F5A4CDA3E0A3A109E3E67C1CB06E0AD9C40BE8163" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin", "5927470971547D416DB1283336794ED7F74604712E58EDD24BB3EA4F113A2DF4" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin", "499F6A21994182CEB161593CD68DCBE95FED884750703BE40E34EE7BAFBC31B7" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin", "EC4803899855438A13F8D461B05EB98A90D9E8F24C08A4EDDFAC2FABB31B83A5" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-5.swatchbin", "BCC02BA6DFB1BE6C6334979BF14CE75879E17DC1DB5272961A7161DC0AAB399E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin", "0E677E462C6580D37C842E9AA772D56751E5D095B6031003E24B0CBFF6045FCC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin", "14622C037342A8E0A615A83129D38174DD476AC1833017526F704E441E7589E9" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin", "4107189875AF8CFB48A7D0FEEE7CFFB423AAB7CD3A4EF3CE17517C9D0C548629" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin", "5DE15E99EF038751D2879D21FD1EE4C6F22EF107721AB569B162B4BCE2134D0E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-5.swatchbin", "4D4666EE202D3DE072DDB9B9A6EA480406B1A21EA10F54A1F43566A0EDDAB3CF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin", "81F68047CFA25FCEBB3B9A0F45BBB52D78DE8ADE8AECC9D103055CF0919D5C4C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin", "A1624DAC420E85223CDCA7FF6267C94FC10A540365D45E1BD38916796E951709" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin", "48897785E969D8CDDF787592AAFB26B0F3E9DD1D100F6C923A73BD8BC84E582A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin", "C4FB7B5924E7CF78B54D86E345ABFB15D73DA80F0C32852520C9D73100F5A681" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-5.swatchbin", "61A770F0AD424FD7C22D7D2B8D5CA981036917C7149983A557BE6376071725A2" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin", "A6A864D674CD2267801C3690925A2761970CEE39F3259E5F3FAE310AEEC81223" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin", "4CEF32ED679C3D638F636303DB41D127BFE67416653F0C8010EAED3F9F569844" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin", "40D75E261D72AF3E876B163F9475BD5A10A3BCDFB5C637A633EC85B215C26CEC" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin", "F27AA70E1F4B5BBB0DDAEC013A317C868956634B377930E5C05E0B02293FE17D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-5.swatchbin", "34FDA5A1FEBCAE064D6468D5B0ED2090E0FC0C841748F4158141FC263B8B63C6" }
	};

	private static readonly Dictionary<string, string> hdOutputs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin", "D4369864D6EDDDF57FC508B35D02FDCACD8C7FF7472E8F7FAE4EEDFD136A51DF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin", "30422DDEB6B54033B8B12D5559EB59547B1162C620BE559C17B98A19041B8F22" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin", "05E9358A1AB40A143F1E129E14A44615FF0999061648423D2F51684BC0F2B136" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin", "706C986CE7B2E54D33E605EB38B36B1B60CE0F168CA67FC1D455D3349910015D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-5.swatchbin", "43C7318E29DD4506B824C617BF7A86747C9D990B3763F980F9805F3E14F7CED8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin", "42BA8E63CF39B52E6503150D46942BAFD4B81A9D1F83834AC45833F1F64D618C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin", "B6CB7CD541B753C32EA2DC0DDAD5326A3F0429285A4D8E375CA78BE329C56048" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin", "86BB6FDAF597F5DFD60C4AF1EA9776FC8B09F8AA347CD610F0B75A1F7934EE46" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin", "ADE9D23FBAA60BA347142E098FAB173BB87F961596CF81BF3EC38CEE7F51E471" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-5.swatchbin", "A9AF546427F1E6E45E930EF4BB8216C437D66ACAA92627F8F9DC420DF7C5093A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin", "D10DDB00BE36F9EBF02A97FCE9F916C0C5D90182031CB1CC2D70F64BF91EEEAF" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin", "BA7EA9116BDA5443E934D3F6939F1D7BBE6FC07CC04B259FB4E480B5461F3066" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin", "38A83460C6AC75FE3F446E6C3EBCC1916AFAC0F0C80A3BB866098587C8D38D2C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin", "295711D177160E5B203395D5CFAF12BF04026ACB967E7FC09A7FC2EA207CFB46" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-5.swatchbin", "292F102A50EBA9023B3F9198C1CAB1B35733C2C642D0F1E8B0965C05D6FC950C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin", "4AD838BB8FA0E60E77D767F8CE4EAD4203FE11204A8C95061C9DB866D27A97AD" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin", "ADD30F1F7E09A27CFD1B174DB4EBD5EA59ABEEB0AAD946178EEA5556F346A36A" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin", "39B7409D72E4C17452C87909CBD50623F3BA1EB9C9E42F3D5944EAA2677E5499" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin", "9061919B2001840ECC2F92D3C9BD1199F7513512D04AFCE4A73739D347974E2F" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-5.swatchbin", "EC8BA40F0EE2DAF9DEE2DC44189E7638B0D3D49E2AB7511C388E1BBFDCAF2184" }
	};

	private static readonly Dictionary<string, string> hdFingerprints = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin", "L11010212:D3CE0FCCA83FECB635C5ACE940FDAABB8A677DF687983E333388B81DB8906530" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin", "L11010212:54E96843181BEF6FC4B2128A1C969ED0382BC52406CAA32D4978E75683E9390B" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin", "L11010212:C1C32CC7EC864F2CFC790B00D4F6D0BD4C28AE615B76148BE726E2C789287378" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin", "L11010212:5431CDF71A4B013E90BAE8D8E4FCE79B857931BB43B7471ED7DE5410FB92A1D0" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-5.swatchbin", "L11010212:EE525AEF1D28B83B4968609FEA8B398DAA22E1FB91825E5F7D4FEBF6B41DD570" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin", "L11010212:3314F01A1DB9B173993DDDEA929F57B3C655338ACF41FD4F9ABC79709C0BEC20" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin", "L11010212:A4628AEECB640718C89D86AA9B20A26EC0F4A8A45CD9E7E2454BB8E2985F20DB" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin", "L11010212:A8E702310EA28CBDD6EBB65C4078D8F144678AD93F639DAF9285CD58E3F8E2F8" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin", "L11010212:B56472909EC48CD398D325344DC557727A707A566D5215F1D9D72FB956A59C1C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-5.swatchbin", "L11010212:12DAB2F5CD1E42E6C0002679717D9CAFF1073BC3F0E92FB048266A3F1FE27323" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin", "L11010212:BCFE80F4176BEE7452C27C42A1E484FCE5A2989066C35A94D7EC665B03FD492C" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin", "L11010212:FE4D4D701FBB558F43086A5CCCA2DEFD8D5886B4931BC8A65AFD971894CDF59D" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin", "L11010212:16DAE060176AC1BC947A85A147BB10F7C8B4BFF32808908856A5C1B522203B51" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin", "L11010212:32DE63B5137F5C785225CA0A588B6D0266CDFB78129AB9BADFEDEB97A147DAE1" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-5.swatchbin", "L11010212:9F932927EB41C7D4D214844A70993D688B8FCD6601FA7C1FCF9DDC7AC4CD07AA" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin", "L11010212:09BEB8E955AA41DBFDB8D7B7B3682FB6ED5CA268891A08820401987879AAFB8E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin", "L11010212:CC7844B596EEBEF91D111A2B6A54D9B7270346C8BB107918602624A6ABA177EE" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin", "L11010212:295AA48AF8B689B4FDC54B12CACD5977370E670942948159088DDAD74D11A23E" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin", "L11010212:A2D4449D111C76B04E0F08550421DB30560861863588066038969EDCA0F54C36" },
		{ "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-5.swatchbin", "L11010212:D4A305923DCAFAB89CEC120BD0BF4E077883A37A0D5E7DF9D973D70E1BA1BF39" }
	};

	private static readonly Dictionary<string, string> industrialHdLandmarks = WithHd(industrialLandmarks, hdFingerprints);

	private static readonly Dictionary<string, string> industrialHdDetails = WithHd(industrialDetails, hdOutputs);

	private static readonly string[] MapStyleIds = new string[3] { "industrial", "industrialhd", "mixed" };

	private static string SavedStyle = "industrial";

	private static string PendingStyle = "industrial";

	private static string ActiveStyle = "industrial";

	private static readonly HashSet<string> PriorMapTiles = new HashSet<string>(StringComparer.Ordinal)
	{
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|0D9165D0C8E846EFF90289814E553A994D66057831983F5806D36F44DB5C1270", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|3D7F59FAD017AA917BA4A0208F00EF78DD496AEF994660E5A3BBF2932F70C7EB", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|9B66BCDB13F2325C25ED6BC3B5A325A9FD8401972586D1A16D47B1C330C88505", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|B78C3E9C52E8A66B8E40C821E7600972CEB8FAA808ADA1BA655D21037C540200", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-1.swatchbin|BAD33845673F9F802F70053FE69399B26B54F292E1DF35AA5FB744036A795B60", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-2.swatchbin|B223A9392E38F83FA29F2612B8537D57FB64739EB35E4160CDB5089AA75063D3", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|8F7D0EE40136ADE59FF1B881CFC822A007AAF451D6FCBEC4502277814A17C3E3", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-1.swatchbin|EB696245FF4868D3E7E06B096DC671D963CEF7A38CD01FFA7F5326E942C8C9F2", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-2.swatchbin|6C09008E17F92ED814C242EF12D8E0D1AE9FC136FEBABAE2609CC8AEDBF3E6F3", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin|6FE9E949A310A74BEAC264A4FE413469C3E7C4077F3988D449669C02D5E1B6CC",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-3.swatchbin|18E3E3B40E5A1FD3BB1DADC4E8CE86BA4671AABC542F660EE70B2F3BEE6BF0CA", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-1.swatchbin|595FA1368CE113BAEE6E5793CD83CF1B4FB41CD1D9373F86CC7B301E4540343C", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-2.swatchbin|F113C4E36460EAC4DDA0A57A1B945CBC094AA1A70A1BBC9C4E69F99CA524C6C8", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|6DFDF59E55FE8C007B60830ED88E5CEC84746DAAC363C06491F3D845984A3D15", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-1.swatchbin|D4063872B3D0D24585F5E74892E9984DC14AE70E79D999BE56A0335CF138D51F", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-2.swatchbin|0D83243550E7902E36FBD29964055DFC67D09EEB58B1E497739CB7F0DD209215", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin|927A3565760CD70E31157008BE04362FEA3344C8458D4BC99D2FCCC3E63B7033", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-3.swatchbin|6FFEDD6B7F01DB4AE68EAB8445FE8A999EB58035DC42048087BE72B3A33A8FDF", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-1.swatchbin|93118AC31775CEC3543A78DBA461613717D3C89962942349A7A90BE87E53D6CE", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-2.swatchbin|1122FDAF6D8471444C516663A02AC69D518A93F5E101E35A804F37F3D7728778",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|185CBDEEC6AB67ABD3D53DE6A6384DFCA75203FF7CDB472E8FB3757178D41050", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-1.swatchbin|6E64258C9BA88FBD15C8AA46F56F28CE3D4A2AED489308D3947CC6D51B24E3A0", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-2.swatchbin|D37B827F33071D5B0FF32623FC84CA32B81FBEC9DD4011E32ECD908E42030EA2", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin|AA772D02274D97390F0DCE6CA3AD0CE87C88CE57CA3BE7B53D3A7DD085F701FD", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-3.swatchbin|9E72D8E4C865A98ACC43903FCDEEB45D03D8B5E816A8217E17A0E5196E3C06C9", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-1.swatchbin|1574B8284B4BED6D755EDA8DAD5EF32C3F0876E4202BAD43763C0519325720F0", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-2.swatchbin|613A1673691B93D040CC84FE327403370C3C0F87B76D90140DACCBAC31853A9E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|FC80B7ACE00DE5BA5A4B19DE22A7D542E178782F842965B76AC4CFBF5371D20E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-1.swatchbin|89167177284E548D8DAB211AAB64C473EB95ADAF663659C925C14CA160BA25F0", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-2.swatchbin|907903CB9400239935A14EB12A61227F447BB0A4E3C12E0FEEB827A409F42BA0",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin|A2B36BB0360EC19A1AC8CF9BD77E37BB2FF4C004282C52B3F7A7CE7963D8409B", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-3.swatchbin|7AAF18E4093A2483778647D26AC1402D4227F38D60CB9810EE9A34D13CC815B8", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-3.swatchbin|0C1E4A7D6A200DBF3A0397F0A74AB0309D9DEE8D3E4C468AE710ED7E31316B85", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-3.swatchbin|AA4A92AECD1C08EAA681FA3EE1A98C2FA021177F80887E412E1639CB997C0BFF", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-3.swatchbin|E390C5527623A43E41A4E5A7C87D6BB092F6F3CB69BBD84C2A0862596217796E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|0779FFB2243837F4EDC064539E380C04D84B9BC57733CE8A2B2E64A890B28334", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|C7BE2CC27388B7B61D99200200E7B781B224B73B2BEE002A9BD334770B47C37E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|D915EAE78659D9881786ED15C94B2833B6A4BC281D6AA7572FD4FF1EFC8A0EEB", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin|5927470971547D416DB1283336794ED7F74604712E58EDD24BB3EA4F113A2DF4", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin|DB917E7665E9F5CD628D234052F6E81B8FFD416DB879173EC5041E51529F8AE1",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin|2C7E0DA0ADEB53AD2305EB0CBB1E358848BDBE03C44AD4A6AC652A54A94BE610", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-5.swatchbin|8DA4D086D39297BD5E456E3ABB077F9B555E446E1E1AEB3E2F10A30F6BFB031C", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin|B213AA9F32F1DAB351D2F5D6DDBAD87B76ABEF41C74DBDE00C6C576CF5ED4D6A", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin|EC4803899855438A13F8D461B05EB98A90D9E8F24C08A4EDDFAC2FABB31B83A5", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-5.swatchbin|A3DAD6B55069930ED06067AC53F34549DF366598787C6BA284DB9E2C01BA36E3", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-5.swatchbin|BCC02BA6DFB1BE6C6334979BF14CE75879E17DC1DB5272961A7161DC0AAB399E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-3.swatchbin|9BD6F294EEA540D8323E12FEB44A060D2B9F5C8F82F6DA60CCA09BAFB633A327", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-3.swatchbin|F593F3EE278B1517E825C5DC9FF00E66283C01A34E9266315B475E75A1828882", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-3.swatchbin|F5C7B3B3EEF90896E9C87F008D17666EF679D5634BD45F2B04C957731CA585B0", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|20DD4B50B109E53EB6CF6308F476CA7290B8FADDD8BC19B7BCB2C204165B661C",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|7622B93D3BC1CFF331E585BA1E511F885FFF6D3C73A0FFDF76EF5D6BF5EF136C", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|D3E12B9577021578A4BEDD336352D361BB235B6CAAFF3A02122EC4C9AECB2F14", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin|14622C037342A8E0A615A83129D38174DD476AC1833017526F704E441E7589E9", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin|328175AB736EC006611384D6CD2947D7F63CDCFBBD3E05217EE037D6B7AC1BAC", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin|3279AE984D032419F3AE3A0E133DDD6F97A149B1EEDECB44F259E4A84BF400B1", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-5.swatchbin|4871C6A1B960EAAA4E2E4665C867FBCED51C1206C149095C17C1A39B177BE64A", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin|5DE15E99EF038751D2879D21FD1EE4C6F22EF107721AB569B162B4BCE2134D0E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin|AAEEDDB49A6B1ED34341D9DCCCA5C8CD7C14457EAAD4C7605907DF3E6837A756", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-5.swatchbin|4D4666EE202D3DE072DDB9B9A6EA480406B1A21EA10F54A1F43566A0EDDAB3CF", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-5.swatchbin|56E7BC8A12A46E61E3413D1AE4D72EB5A21AE9C99B06DF2BE5BE12260B41BDBA",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-3.swatchbin|0E24F4B8A1E1D5A04E6824F7E38E90BA72FA7EE85950D1E5C8C3323B5F513489", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-3.swatchbin|844AB9DB4F3D3585E441BC05E7D33A3B2382B173BB5AE6F14C5D6E840562592D", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-3.swatchbin|FAD16DD8FF969F158F63078A27E7B1255F180064324200C280E07BFD64E78B2C", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|26E60F80F69E351E350AEFBD6DC8E4405445AFA2D3091E33DEBC5A543D7966E9", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|78D2BE51E026C6888F789DC799C41B9BA37096BD6BDDD7ACB01E3EC0F09DCB23", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|C5B57171594516E7C7FC2DAEC345331F416FAD4118AE938DEE7FDC8A0024C4D7", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin|2BFB276705D0DC38BEF2E743A625292134697CC5B1CCC20892B8A5621AC2D579", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin|A1624DAC420E85223CDCA7FF6267C94FC10A540365D45E1BD38916796E951709", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin|02E6429A586882589F68FEF2365BB53C85F154DFBBBA06C7AC0A0DF349420C37", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-5.swatchbin|F616A8254832C7636E7BC428B9E2C0D8175ACAA01B6F0089E55472DD27E13D89",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin|14C3E5DC101C633F78FA9B3CFFB00B2C016F0FBFCD2D8BB703432F0D562FABE8", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin|C4FB7B5924E7CF78B54D86E345ABFB15D73DA80F0C32852520C9D73100F5A681", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-5.swatchbin|537DCF5CEDD8484C6C7C2BB11E085A83C9E6BEB36D4ECA857F56F79230A46915", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-5.swatchbin|61A770F0AD424FD7C22D7D2B8D5CA981036917C7149983A557BE6376071725A2", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-3.swatchbin|2AA5DD204830B637534FE5E14D763DEB8475CEC28CE817B681E0E89242607CDA", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-3.swatchbin|6F4D6DF2688377AB6809343CCA1CFC913E9DD6A1B0ADEE5B4AC9D77DEF38DDFA", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-3.swatchbin|AF147F3C325AE9BB1377475E1F3482EEFD4755CFAEBC2B30438F0B0A58CB8833", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|45E4008D2579B931C07B9C8B66ADD8F6AA263FA700E88725C066CD4213550ACD", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|642661AA1319604F5D155E69FE1A292E384C047910692592EFEBD11C3C9A28F5", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|8DA10D40BC30444F666A986E8DF41069C1B9D9640317D552491D94BDE103774C",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin|4CEF32ED679C3D638F636303DB41D127BFE67416653F0C8010EAED3F9F569844", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin|CC2374630A73E54E574BD8D6D0DA0C4FFB0086EE7EF4265B30134349632059DA", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin|461B84475A8FC6E0EC9E23A85C6CDF8F2A3C5A4BB8AEB1EE265706384E97BF3D", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-5.swatchbin|989B34D73D788284033A6942462C73E719ECD64D710A4A5AB4857539AE5F147A", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin|D7A6FF63BC9BE714719F344DE3821CB27ADC476F13A5BEC4255DC88E8AFA20F2", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin|F27AA70E1F4B5BBB0DDAEC013A317C868956634B377930E5C05E0B02293FE17D", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-5.swatchbin|1FD7AEBBC0AC1E5BCB9D3837A1D574D1FDE94964A122C2634418A5FB9BF87DE9", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-5.swatchbin|34FDA5A1FEBCAE064D6468D5B0ED2090E0FC0C841748F4158141FC263B8B63C6", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|11C8A94288A412A87FD1C0CC83A6303DD8F751DA187CA7D64F661589D3595709", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|1382EF00D4E7BE0BF21CADF2780E02E4B98384C5AC50FF6BBA3D6F9FD56CCBA4",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|207CDCEAF4EFF859D14EC64F38E0F86142699A65D3A736A3075CF56CBB4E5D8D", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|4E20F21FE3C09908A01E487BCDB2F39B556E229D9A5DC67A648199FF60018A88", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|55B101C23203BFE69DCB9223E49847D94F791A3CC5C4BD16DBF755382236102E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-4-5.swatchbin|E5803ACCFE3E6928974D14475051FA211897F49D8F15C7B5DD9A3A9A17B042CF", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin|73F6F2E4945D3533FA86CFB43EF9A4C26A11E9725CC85C0CCC9759DE579F2E60", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-5-4.swatchbin|84B6B456871E8CD1DB020281D0CA1A51A417B344C3D299C7384D476015AC66F0", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin|0C5797F58912CA3290D02D21449BF17AAB0EE6A27949D6104442C870586C917C", "mediapc/UI/Textures/Data_Bound/Map_Brio_Autumn/3-6-4.swatchbin|64E279DE767D25C7B4606B59E54F2DFB632B3D2CF7F84C5B7203B5CE07518354", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|12FF407C91465FBA3C45CFF59991A2192C7289DA8B4172F49B6B1F73061BDD2E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|1584477C23F5C4ABE39AD689D9ECD34FC3A9414A8BDC1598A40FBDFE0D1A2091",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|836C833525ED220A3E5AE16CEEF4AE953CD986388E0841CF13EB5E37EB1D956C", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|8D8D3498CE91E7668741E202035EB95AEAA9425FDBDB3FA4AA091C4DD14DE334", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|E8FB3783A461866F52FEBC1A2D80C0D149D28FE056C69CD516592D55DC67289E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-4-5.swatchbin|F58F82F4C4D64C496B2A00A532F68C29B13114D7F0896F980D0B2FC476B1B6C7", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin|3B093AEACAA4442C3F9BE240D3E17C400F570A886C89B55D301A99F7D1A7A035", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-5-4.swatchbin|7A9C6399849F08CBD564D670A80845F131C1CEBB221EAC2663A8985EC09BE9C8", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin|0A2B3B5C2CC94E7857F32487A21529A5E3535FD3D55B25A78CCAC5BAA8FD7772", "mediapc/UI/Textures/Data_Bound/Map_Brio_Spring/3-6-4.swatchbin|716218879813A099CEADA86C5F9CD1C5473DD13FC23418DD4C909A16F6ACE7D1", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|29B50F18E06F7CE0724C7D9FC4130747215635F4E41BB25779C7B428E64312B1", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|308691A03E272DEBC582FFF5F65395CC6264B8615D90D86AB182B2871D13D201",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|505FC30BC24EEBCF83EDE217820195EC8A5C2FBDEE10A2CF6C9E8618885723F3", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|720895F3530213154A3870693B283F09F120710D096BB2E42C7DDD89EDA75035", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|E70F9103379859A2D55D06A28CA90B65A1F1DAF006F8D9D40D7766C4148EA1AE", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-4-5.swatchbin|F131E82EA24C33D58F5333DD73B97655918F595529B5A19D4133BE01DD20D3E5", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin|7E826DC6993C3F2F677F9437B204D93E5615574EAC1CD43E5587536CF8701417", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-5-4.swatchbin|F904B4670449BC71FF350D28D18A731FCE628887B9995D59A3DCA3DEE942544E", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin|7AE0E2DFB0D58D9F0BEEF25938A7AA45F5A78AF070EE512F7B6B6315E51BC8A9", "mediapc/UI/Textures/Data_Bound/Map_Brio_Summer/3-6-4.swatchbin|FE57AD58AD9A9C2FECA9336A789103CFF23630B9FF8C7A006EEBBDE655A424FA", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|1784AFC0D1E538F051D91CCE1B92449AB19279B4AD0C0A51C0D41BC908F09EB0", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|84B6B83312C03D8F1FC00F8C31DF0FF167213ADC445CB1CCA0B16752C2A2C105",
		"mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|90687968E7AB9411CF8A2B5016F9791257C5D6C3D4520D15B86D05EBB67E48C3", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|A85A270C3AE4894E49CEF115D12DD07A0D9E405B78614CAADC2EC02A39AC648F", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|BAF2C89356D5B7FF0E5ECFB09D4CED75504EAD1E298898273DCD7A1C9225DA58", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-4-5.swatchbin|E0EA15053FB1C2680B8C8E603401D68460BCBA97CC1466041740DCBE781542B5", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin|22AA2DC296412EBE0E8DBA1D721D85853CA8DDE5919842483718D34F25A243F7", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-5-4.swatchbin|B0363627398EFAE15579D3A839ED6E89DDA6019AB636E0F4E7EC44C4ED3FADEF", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin|20CB6D3D0A90CBEB85766D7C392DFA107069021928AF8E3100AAA18D0946F8FF", "mediapc/UI/Textures/Data_Bound/Map_Brio_Winter/3-6-4.swatchbin|FAB3B5E068F0EECFF46B84C67C482137017754D8AAF7A536821EBC4A39024354"
	};

	private static readonly Dictionary<string, HashSet<int>> PortSeams = new Dictionary<string, HashSet<int>>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"3-5-5.swatchbin",
			new HashSet<int>
			{
				3, 4, 5, 56, 57, 58, 59, 60, 61, 62,
				63, 64, 65, 66, 67, 106, 107, 108, 109, 110,
				111, 208, 209, 210, 211, 212, 213, 214, 215, 216,
				226, 227, 228, 229, 230, 231, 232, 409, 410, 411,
				412, 413, 414, 415, 416, 417, 420, 421, 422, 423,
				424, 425, 426, 427, 428, 429, 430, 431, 432, 433,
				434, 435, 436, 437, 438, 439, 440, 441, 442, 443,
				487, 488, 489, 490, 491, 492, 493, 12287, 12799, 13311,
				13823, 14335, 14847, 15359, 15871, 184832, 185344, 185856, 186368, 186880,
				187392, 187904, 188416, 188928, 189440, 189952, 190464, 190976, 191488, 192000,
				192512, 193024, 193536, 194048, 194560, 195072, 195584, 196096, 196608, 197120,
				197632, 198144, 198656, 199168, 199680, 200192, 200704, 201216, 201728, 202240,
				202752, 203264, 203776, 204288, 204800, 205312, 205824, 206336, 206848, 207360,
				207872, 208384, 208896, 209408, 209920, 210432, 210944, 211456, 211968, 212480,
				212992, 213504, 214016, 214528, 215040, 215552, 216064, 216576, 217088, 217600,
				218112, 218624, 219136, 219648, 220160, 220672, 221184, 221696, 222208, 222720,
				223232, 223744, 224256, 224768, 225280, 225792, 226304, 226816, 227328, 227840,
				228352, 228864, 229376, 229888, 230400, 230912, 231424, 231936, 232448, 232960,
				233472, 233984, 234496, 235008, 235520, 236032, 236544, 237056, 237568, 238080,
				238592, 239104, 239616, 240128, 240640, 241152, 241664, 242176, 242688, 243200,
				243712, 244224, 244736, 245248, 245760, 246272, 246784, 247296, 247808, 248320,
				248832, 249344, 249856, 250368, 250880, 251392, 251904, 252416, 252928, 253440,
				253952, 254464, 254976, 255488, 256000, 256512, 257024, 257536, 258048, 258560,
				259072, 259584, 260096, 260608, 261120, 261632, 261633, 261634, 261635, 261636,
				261637, 261638, 261639, 261640, 261641, 261642, 261643, 261644, 261645, 261646,
				261647, 261648, 261649, 261650, 261651, 261652, 261653, 261654, 261655, 261656,
				261657, 261658, 261659, 261660, 261661, 261662, 261663, 261664, 261665, 261666,
				261667, 261668, 261669, 261670, 261671, 261672, 261673, 261674, 261675, 261676,
				261677, 261678, 261679, 261680, 261681, 261682, 261683, 261684, 261685, 261686,
				261687, 261688, 261689, 261690, 261691, 261692, 261693, 261694, 262145, 262146,
				262172, 262173, 262174, 262175, 262176, 262177, 262197, 262198, 262199, 262248,
				262249, 262250, 262251, 262252, 262256, 262257, 262258, 262259, 262260, 262348,
				262349, 262350, 262351, 262352, 262354, 262355, 262356, 262357, 262358, 262359,
				262360, 262361, 262362, 262363, 262364, 262365, 262387, 262388, 262389, 262390,
				265215, 265471, 265727, 265983, 266239, 308224, 308480, 308736, 308992, 309248,
				309504, 309760, 310016, 310272, 310528, 310784, 311040, 311296, 311552, 311808,
				312064, 312320, 312576, 312832, 313088, 313344, 313600, 313856, 314112, 314368,
				314624, 314880, 315136, 315392, 315648, 315904, 316160, 316416, 316672, 316928,
				317184, 317440, 317696, 317952, 318208, 318464, 318720, 318976, 319232, 319488,
				319744, 320000, 320256, 320512, 320768, 321024, 321280, 321536, 321792, 322048,
				322304, 322560, 322816, 323072, 323328, 323584, 323840, 324096, 324352, 324608,
				324864, 325120, 325376, 325632, 325888, 326144, 326400, 326656, 326912, 327168,
				327424, 327425, 327426, 327427, 327428, 327429, 327430, 327431, 327432, 327433,
				327434, 327435, 327436, 327437, 327438, 327439, 327440, 327441, 327442, 327443,
				327444, 327445, 327446, 327447, 327448, 327449, 327450, 327451, 327452, 327453,
				327454, 327455
			}
		},
		{
			"3-4-5.swatchbin",
			new HashSet<int>
			{
				1, 2, 3, 4, 5, 6, 7, 17, 18, 19,
				20, 21, 247, 248, 249, 250, 251, 252, 317, 318,
				319, 320, 321, 322, 323, 324, 325, 326, 327, 328,
				329, 330, 331, 344, 345, 346, 347, 348, 349, 350,
				390, 391, 392, 393, 394, 395, 396, 458, 459, 460,
				461, 462, 463, 464, 1024, 1536, 2048, 2560, 3072, 3584,
				4096, 4608, 5120, 5632, 6144, 6656, 7168, 7680, 8192, 8704,
				9216, 9728, 10240, 10752, 11264, 11776, 12288, 12800, 13312, 13824,
				14336, 14848, 16384, 16896, 17408, 17920, 18432, 18944, 19456, 19968,
				20480, 20992, 21504, 22016, 22528, 23040, 23552, 24064, 24576, 25088,
				25600, 26112, 26624, 27136, 27648, 28160, 28672, 29184, 29696, 30208,
				30719, 30720, 31231, 31232, 31743, 31744, 32255, 32256, 32767, 33279,
				33791, 34303, 34815, 35327, 35839, 36351, 36863, 37375, 37887, 38399,
				38911, 39423, 39935, 40447, 40959, 41471, 41983, 42495, 43007, 43519,
				44031, 44543, 45055, 45567, 46079, 46591, 47103, 47615, 48127, 48639,
				49151, 49663, 50175, 50687, 51199, 51711, 52223, 52735, 53247, 53759,
				54271, 54783, 55295, 55807, 56319, 56831, 57343, 57855, 58367, 58879,
				59391, 59903, 60415, 60927, 61439, 61951, 62463, 62975, 63487, 63999,
				64511, 65023, 65535, 66047, 66559, 67071, 67583, 68095, 68607, 69119,
				69631, 70143, 70655, 71167, 71168, 71679, 71680, 72191, 72192, 72703,
				72704, 73215, 73216, 73727, 74239, 74751, 75263, 75775, 76287, 76799,
				77311, 77823, 78335, 151039, 151040, 151551, 151552, 152063, 152064, 152575,
				152576, 153087, 153088, 153599, 153600, 154112, 220159, 220671, 221183, 221695,
				222207, 222719, 223231, 223743, 224255, 232447, 232959, 233471, 233983, 234495,
				235007, 235519, 236031, 236543, 237055, 237567, 238079, 238591, 239103, 239615,
				240127, 240639, 244736, 245248, 245760, 246272, 246784, 247296, 254976, 255488,
				256000, 256512, 257024, 257536, 258048, 258559, 258560, 259071, 259072, 259583,
				259584, 260095, 260096, 260607, 260608, 261119, 261120, 261631, 261632, 261633,
				261634, 261635, 261636, 261688, 261689, 261690, 261691, 261692, 261693, 261694,
				261695, 261696, 261697, 261698, 261699, 261738, 261739, 261740, 261741, 261742,
				261743, 261841, 261842, 261843, 261844, 261845, 261846, 261847, 261848, 261849,
				261858, 261859, 261860, 261861, 261862, 261863, 261864, 261865, 262042, 262043,
				262044, 262045, 262046, 262047, 262048, 262049, 262050, 262051, 262052, 262053,
				262054, 262055, 262056, 262057, 262058, 262059, 262060, 262061, 262062, 262063,
				262064, 262065, 262066, 262067, 262068, 262069, 262070, 262071, 262072, 262073,
				262074, 262119, 262120, 262121, 262122, 262123, 262124, 262125, 262144, 262145,
				262146, 262147, 262152, 262153, 262154, 262267, 262268, 262269, 262270, 262302,
				262303, 262304, 262305, 262306, 262307, 262308, 262309, 262310, 262316, 262317,
				262318, 262319, 262339, 262340, 262341, 262342, 262373, 262374, 262375, 262400,
				262656, 262912, 263168, 263424, 263680, 263936, 264192, 264448, 264704, 264960,
				265216, 265472, 265728, 266240, 266496, 266752, 267008, 267264, 267520, 267776,
				268032, 268288, 268544, 268800, 269056, 269312, 269568, 269823, 269824, 270079,
				270080, 270335, 270591, 270847, 271103, 271359, 271615, 271871, 272127, 272383,
				272639, 272895, 273151, 273407, 273663, 273919, 274175, 274431, 274687, 274943,
				275199, 275455, 275711, 275967, 276223, 276479, 276735, 276991, 277247, 277503,
				277759, 278015, 278271, 278527, 278783, 279039, 279295, 279551, 279807, 279808,
				280063, 280064, 280319, 280320, 280575, 280831, 281087, 281343, 281599, 281855,
				299776, 300031, 300032, 300287, 300288, 300543, 300544, 317183, 317439, 317695,
				317951, 318207, 318463, 320255, 320511, 320767, 321023, 321279, 321535, 321791,
				322047, 322303, 322559, 323328, 323584, 323840, 325888, 326144, 326400, 326656,
				326911, 326912, 327167, 327168, 327423, 327424, 327425, 327426, 327452, 327453,
				327454, 327455, 327456, 327457, 327477, 327478, 327479, 327528, 327529, 327530,
				327531, 327532, 327533, 327537, 327538, 327539, 327540, 327629, 327630, 327631,
				327632, 327633, 327634, 327635, 327636, 327637, 327638, 327639, 327640, 327641,
				327642, 327643, 327644, 327645, 327667, 327668, 327669, 327670, 327671
			}
		},
		{
			"3-6-2.swatchbin",
			new HashSet<int>
			{
				276, 277, 278, 279, 331, 332, 333, 334, 335, 336,
				337, 388, 389, 390, 391, 392, 393, 26111, 26623, 27135,
				27647, 28159, 28671, 262282, 262283, 262309, 262310, 262311, 262312, 262338,
				262339, 262340, 262341, 268799, 269055, 269311
			}
		},
		{
			"3-5-6.swatchbin",
			new HashSet<int>
			{
				37, 38, 39, 40, 41, 42, 11776, 12288, 12800, 13312,
				13824, 14336, 14848, 15360, 262162, 262163, 262164, 262165, 264960, 265216,
				265472, 265728, 265984
			}
		},
		{
			"3-5-3.swatchbin",
			new HashSet<int>
			{
				9728, 10240, 10752, 11264, 11776, 12288, 12800, 44032, 44544, 45056,
				45568, 46080, 46592, 84992, 85504, 86016, 86528, 87040, 87552, 88064,
				138752, 139264, 139776, 140288, 140800, 151552, 152064, 152576, 153088, 153600,
				154112, 154624, 155136, 155648, 156160, 156672, 157184, 157696, 158208, 158720,
				159232, 159744, 160256, 160768, 161280, 161792, 162304, 162816, 163328, 184320,
				184832, 185344, 185856, 186368, 186880, 221696, 222208, 222720, 223232, 223744,
				224256, 224768, 225280, 225792, 226304, 226816, 227328, 227840, 228352, 228864,
				229376, 229888, 230400, 230912, 231424, 231936, 261690, 261691, 261692, 261693,
				261694, 261695, 261696, 261697, 261776, 261777, 261778, 261779, 261780, 261781,
				261782, 261810, 261811, 261812, 261813, 261814, 261815, 261816, 261817, 261818,
				261819, 261820, 261821, 261822, 261823, 261824, 261825, 261826, 261827, 261828,
				261829, 261830, 261831, 261832, 261833, 261834, 261835, 261836, 261837, 261838,
				261839, 261840, 264448, 264704, 264960, 265216, 273152, 273408, 273664, 283392,
				283648, 283904, 284160, 296704, 296960, 297216, 300032, 300288, 300544, 300800,
				301056, 301312, 301568, 301824, 302080, 302336, 302592, 302848, 303104, 303360,
				303616, 303872, 304128, 308224, 308480, 308736, 317440, 317696, 317952, 318208,
				318464, 318720, 318976, 319232, 319488, 319744, 320000, 320256, 327452, 327453,
				327454, 327455, 327456, 327495, 327496, 327497, 327498, 327499, 327511, 327512,
				327513, 327514, 327515, 327516, 327517, 327518, 327519, 327520, 327521, 327522,
				327523, 327524, 327525, 327526, 327527, 327528
			}
		},
		{
			"3-4-6.swatchbin",
			new HashSet<int>
			{
				4, 5, 6, 7, 8, 9, 66, 67, 68, 69,
				70, 71, 72, 73, 121, 122, 123, 124, 125, 126,
				127, 128, 143, 144, 145, 146, 147, 148, 149, 166,
				167, 168, 169, 170, 171, 172, 173, 174, 175, 176,
				177, 178, 179, 180, 181, 182, 183, 184, 28160, 28672,
				29184, 29696, 30208, 30720, 31232, 31744, 32256, 32768, 33280, 33792,
				34304, 34816, 35328, 35840, 36352, 36864, 37376, 37888, 38400, 38912,
				39424, 39936, 40448, 40960, 41472, 41984, 42496, 43008, 43520, 44032,
				44544, 45056, 45568, 46080, 46592, 47104, 47616, 48128, 48640, 49152,
				49664, 50176, 50688, 51200, 51712, 52224, 52736, 53248, 53760, 54272,
				54784, 55296, 55808, 56320, 56832, 57344, 57856, 58368, 58880, 59392,
				59904, 60416, 60928, 61440, 61952, 62464, 62976, 63488, 64000, 64512,
				65024, 65536, 66048, 66560, 67072, 67584, 68096, 68608, 69120, 69632,
				70144, 70656, 71168, 71680, 72192, 72704, 73216, 73728, 74240, 74752,
				75264, 75776, 76288, 76800, 77312, 77824, 78336, 150528, 151040, 151552,
				152064, 152576, 153088, 219136, 219648, 220160, 220672, 221184, 221696, 222208,
				222720, 223232, 230912, 231424, 231936, 232448, 232960, 233472, 233984, 234496,
				235008, 235520, 236032, 236544, 237056, 237568, 238080, 238592, 239104, 258048,
				258560, 259072, 259584, 260096, 260608, 261120, 261668, 261669, 261670, 261671,
				261672, 261673, 261674, 262146, 262147, 262148, 262177, 262178, 262179, 262180,
				262181, 262203, 262204, 262205, 262206, 262207, 262208, 262209, 262215, 262216,
				262217, 262218, 262227, 262228, 262229, 262230, 262231, 262232, 262233, 262234,
				262235, 262236, 268544, 268800, 269056, 269312, 269568, 269824, 270080, 270336,
				270592, 270848, 271104, 271360, 271616, 271872, 272128, 272384, 272640, 272896,
				273152, 273408, 273664, 273920, 274176, 274432, 274688, 274944, 275200, 275456,
				275712, 275968, 276224, 276480, 276736, 276992, 277248, 277504, 277760, 278016,
				278272, 278528, 278784, 279040, 279296, 279552, 279808, 280064, 280320, 280576,
				280832, 281088, 281344, 281600, 281856, 299776, 300032, 300288, 316928, 317184,
				317440, 317696, 317952, 319744, 320000, 320256, 320512, 320768, 321024, 321280,
				321536, 321792, 322048, 326656, 326912, 327168, 327424, 327425, 327426, 327441,
				327442, 327443, 327444, 327445
			}
		},
		{
			"3-4-4.swatchbin",
			new HashSet<int>
			{
				62, 63, 64, 65, 66, 67, 124, 125, 126, 127,
				128, 129, 130, 131, 132, 133, 134, 135, 136, 137,
				138, 139, 140, 141, 142, 143, 144, 145, 146, 147,
				148, 232, 233, 234, 235, 236, 237, 238, 239, 474,
				475, 476, 477, 478, 479, 3071, 3583, 4095, 4607, 5119,
				5631, 6143, 6655, 7167, 7679, 8191, 8703, 9215, 9727, 10239,
				10751, 11263, 11775, 12287, 12799, 13311, 13823, 14335, 14847, 15359,
				15871, 16895, 17407, 17919, 18431, 18943, 19455, 19967, 20479, 20991,
				21503, 22015, 22527, 23039, 23551, 24063, 24575, 25087, 25599, 26111,
				26623, 27135, 27647, 28159, 28671, 29183, 29695, 30207, 30719, 31231,
				31743, 32255, 32767, 33279, 71679, 72191, 72703, 73215, 73727, 151551,
				152063, 152575, 153087, 153599, 154111, 245247, 245759, 246271, 246783, 247295,
				247807, 253951, 254463, 254975, 255487, 255999, 256511, 257023, 257535, 258047,
				258559, 259071, 259583, 260095, 260607, 262174, 262175, 262176, 262177, 262205,
				262206, 262207, 262208, 262209, 262210, 262211, 262212, 262213, 262214, 262215,
				262216, 262217, 262218, 262260, 262261, 262262, 262263, 262381, 262382, 262383,
				262911, 263167, 263423, 263679, 263935, 264191, 264447, 264703, 264959, 265215,
				265471, 265727, 265983, 266239, 266495, 266751, 267007, 267263, 267519, 267775,
				268031, 268287, 268543, 268799, 269055, 269311, 269567, 269823, 270079, 270335,
				270591, 280063, 280319, 280575, 300031, 300287, 300543, 300799, 323583, 323839,
				324095, 325375, 325631, 325887, 326143, 326399, 326655, 326911, 327167, 327423
			}
		},
		{
			"3-3-6.swatchbin",
			new HashSet<int>
			{
				296, 297, 298, 299, 300, 301, 302, 311, 312, 313,
				314, 315, 316, 317, 327, 328, 329, 330, 331, 332,
				355, 356, 357, 358, 359, 360, 361, 117248, 117760, 118272,
				118784, 119296, 119808, 120320, 160768, 161280, 161792, 162304, 162816, 163328,
				163840, 164352, 164864, 165376, 165888, 166400, 166912, 167424, 167936, 168448,
				168960, 171008, 171520, 172032, 172544, 173056, 173568, 174080, 215552, 216064,
				216576, 217088, 261636, 261637, 261638, 261639, 261640, 261641, 261697, 261698,
				261699, 261700, 261701, 261702, 261703, 261704, 261776, 261777, 261778, 261779,
				261780, 261781, 261798, 261799, 261800, 261801, 261802, 261803, 261804, 261805,
				261806, 261807, 261808, 261809, 261810, 261811, 261812, 261813, 261814, 261815,
				261816, 262292, 262293, 262294, 262295, 262299, 262300, 262301, 262302, 262307,
				262308, 262309, 262310, 262321, 262322, 262323, 262324, 291328, 291584, 291840,
				292096, 302336, 302592, 302848, 303104, 303360, 303616, 303872, 304128, 304384,
				304896, 305152, 305408, 305664, 315904, 316160, 316416, 327426, 327427, 327428,
				327456, 327457, 327458, 327459, 327460, 327496, 327497, 327498, 327507, 327508,
				327509, 327510, 327511, 327512, 327513, 327514, 327515, 327516
			}
		},
		{
			"3-3-5.swatchbin",
			new HashSet<int>
			{
				11, 12, 13, 14, 15, 16, 190, 191, 192, 193,
				194, 195, 196, 197, 198, 199, 200, 201, 202, 203,
				204, 205, 206, 207, 208, 248, 249, 250, 251, 252,
				253, 254, 255, 256, 257, 258, 259, 260, 261, 262,
				263, 264, 265, 266, 267, 268, 269, 270, 271, 272,
				273, 274, 275, 276, 294, 295, 296, 297, 298, 299,
				300, 303, 304, 305, 306, 307, 320, 321, 322, 323,
				324, 325, 326, 327, 328, 329, 330, 331, 332, 333,
				334, 335, 336, 337, 4608, 5120, 5632, 6144, 6656, 13824,
				14336, 14848, 15360, 15872, 16384, 16896, 17408, 59904, 60416, 60928,
				61440, 61952, 62464, 117759, 118271, 118783, 119295, 119807, 120319, 120831,
				121343, 141824, 142336, 142848, 143360, 143872, 144384, 157696, 158208, 158720,
				159232, 159744, 160256, 160768, 161279, 161280, 161791, 161792, 162303, 162304,
				162815, 162816, 163327, 163328, 163839, 163840, 164351, 164863, 165375, 165887,
				166399, 166911, 167423, 167935, 168447, 168959, 169471, 169983, 170495, 171007,
				171519, 172031, 172543, 173055, 173567, 174079, 182272, 182784, 183296, 183808,
				184320, 184832, 216063, 216575, 217087, 217599, 239616, 240128, 240640, 241152,
				241664, 242176, 261633, 261634, 261635, 261636, 261637, 261638, 261639, 261640,
				261649, 261650, 261651, 261652, 261653, 261654, 261879, 261880, 261881, 261882,
				261883, 261884, 261946, 261947, 261948, 261949, 261950, 261951, 261952, 261953,
				261954, 261955, 261956, 261957, 261958, 261959, 261960, 261961, 261977, 261978,
				261979, 261980, 261981, 261982, 262021, 262022, 262023, 262024, 262025, 262026,
				262027, 262090, 262091, 262092, 262093, 262094, 262095, 262096, 262149, 262150,
				262151, 262152, 262239, 262240, 262241, 262242, 262243, 262244, 262245, 262246,
				262247, 262248, 262268, 262269, 262270, 262271, 262272, 262273, 262274, 262275,
				262276, 262277, 262278, 262279, 262280, 262281, 262282, 262283, 262284, 262290,
				262291, 262292, 262293, 262294, 262295, 262296, 262297, 262304, 262305, 262306,
				262307, 262308, 262309, 262310, 262311, 262312, 263424, 263680, 265728, 265984,
				266240, 266496, 277248, 277504, 277760, 291583, 291839, 292095, 292351, 292607,
				297472, 297728, 297984, 301312, 301568, 301824, 302080, 302336, 302591, 302592,
				302847, 302848, 303103, 303104, 303359, 303615, 303871, 304127, 304383, 304639,
				304895, 305151, 305407, 305663, 307712, 307968, 308224, 316159, 316415, 316671,
				322048, 322304, 322560, 327425, 327426, 327427, 327428, 327432, 327433, 327434,
				327435, 327547, 327548, 327549, 327550, 327580, 327581, 327582, 327583, 327584,
				327585, 327586, 327587, 327588, 327596, 327597, 327598, 327599, 327618, 327619,
				327620, 327621, 327653, 327654, 327655, 327656
			}
		},
		{
			"3-3-4.swatchbin",
			new HashSet<int>
			{
				5119, 5631, 6143, 6655, 7167, 13312, 13824, 14335, 14336, 14847,
				14848, 15359, 15360, 15871, 15872, 16383, 16895, 17407, 52224, 52736,
				53248, 53760, 54272, 54784, 55296, 60927, 61439, 61951, 62463, 62975,
				73728, 74240, 74752, 75264, 75776, 76288, 76800, 77312, 77824, 78336,
				78848, 79360, 79872, 80384, 121856, 122368, 122880, 123392, 123904, 124416,
				124928, 125440, 125952, 126464, 126976, 127488, 128000, 128512, 129024, 129536,
				142847, 143359, 143871, 144383, 144895, 156160, 156672, 157184, 157696, 158208,
				158720, 159232, 159743, 159744, 160255, 160256, 160767, 160768, 161279, 161280,
				161791, 161792, 162303, 162304, 162815, 162816, 163327, 163328, 163839, 163840,
				164352, 164864, 165376, 165888, 166400, 166912, 167424, 167936, 168448, 168960,
				169472, 169984, 170496, 171008, 171520, 172032, 172544, 173056, 173568, 174080,
				174592, 175104, 175616, 176128, 176640, 177152, 177664, 178176, 178688, 179200,
				179712, 180224, 180736, 181248, 181760, 182272, 182783, 182784, 183295, 183296,
				183807, 183808, 184319, 184320, 184831, 184832, 185343, 185344, 185856, 186368,
				186880, 187392, 187904, 188416, 188928, 189440, 189952, 190464, 190976, 191488,
				192000, 192512, 193024, 193536, 194048, 194560, 195072, 195584, 196096, 196608,
				197120, 197632, 198144, 198656, 199168, 199680, 200192, 200704, 201216, 240639,
				241151, 241663, 242175, 242687, 243199, 261694, 261695, 261696, 261697, 261698,
				261699, 261700, 261763, 261764, 261765, 261766, 261767, 261768, 261769, 261770,
				261771, 261772, 261773, 261774, 261775, 261776, 261777, 261778, 261779, 261780,
				261781, 261865, 261866, 261867, 261868, 261869, 261870, 261871, 261872, 262106,
				262107, 262108, 262109, 262110, 262111, 263423, 263679, 263935, 265472, 265727,
				265728, 265983, 265984, 266239, 266495, 275200, 275456, 275712, 275968, 277503,
				277759, 278015, 280320, 280576, 280832, 281088, 281344, 281600, 281856, 282112,
				292608, 292864, 293120, 293376, 293632, 293888, 294144, 294400, 297983, 298239,
				298495, 300800, 301056, 301312, 301568, 301824, 302079, 302080, 302335, 302336,
				302591, 302592, 302847, 302848, 303103, 303104, 303360, 303616, 303872, 304128,
				304384, 304640, 304896, 305152, 305408, 305664, 305920, 306176, 306432, 306688,
				306944, 307200, 307456, 307712, 307967, 307968, 308223, 308224, 308479, 308480,
				308736, 308992, 309248, 309504, 309760, 310016, 310272, 310528, 310784, 311040,
				311296, 311552, 311808, 312064, 312320, 322303, 322559, 322815, 323071, 327455,
				327456, 327457, 327458, 327490, 327491, 327492, 327493, 327494, 327495, 327496,
				327497, 327498, 327540, 327541, 327542, 327543, 327544, 327661, 327662, 327663
			}
		},
		{
			"3-3-3.swatchbin",
			new HashSet<int>
			{
				13823, 14335, 14847, 15359, 15871, 16383, 52735, 53247, 53759, 54271,
				54783, 55295, 74751, 75263, 75775, 76287, 76799, 77311, 77823, 78335,
				78847, 79359, 79871, 80383, 80895, 81407, 81919, 122879, 123391, 123903,
				124415, 124927, 125439, 125951, 126463, 126975, 127487, 127999, 128511, 129023,
				129535, 130047, 130559, 157695, 158207, 158719, 159231, 159743, 160255, 160767,
				161279, 161791, 162303, 162815, 163327, 163839, 164351, 164863, 165375, 165887,
				166399, 166911, 167423, 167935, 168447, 168959, 169471, 169983, 170495, 171007,
				171519, 172031, 172543, 173055, 173567, 174079, 174591, 175103, 175615, 176127,
				176639, 177151, 177663, 178175, 178687, 179199, 179711, 180223, 180735, 181247,
				181759, 182271, 182783, 183295, 183807, 184319, 184831, 185343, 185855, 186367,
				186879, 187391, 196095, 196607, 197119, 197631, 198143, 198655, 199167, 199679,
				200191, 200703, 201215, 201727, 202239, 265727, 265983, 266239, 275455, 275711,
				275967, 280831, 281087, 281343, 281599, 281855, 282111, 282367, 282623, 282879,
				293119, 293375, 293631, 293887, 294143, 294399, 294655, 294911, 301567, 301823,
				302079, 302335, 302591, 302847, 303103, 303359, 303615, 303871, 304127, 304383,
				304639, 304895, 305151, 305407, 305663, 305919, 306175, 306431, 306687, 306943,
				307199, 307455, 307711, 307967, 308223, 308479, 308735, 308991, 311295, 311551,
				311807, 312063, 312319, 312575, 312831
			}
		},
		{
			"3-2-6.swatchbin",
			new HashSet<int>
			{
				26624, 27136, 27648, 28160, 28672, 29184, 29696, 41472, 41984, 42496,
				43008, 43520, 44032, 44544, 45056, 45568, 46080, 46592, 47104, 55296,
				55808, 56320, 56832, 57344, 57856, 58368, 58880, 59392, 59904, 60416,
				60928, 117760, 118272, 118784, 119296, 119808, 120320, 120832, 121344, 121856,
				122368, 122880, 154624, 155136, 155648, 156160, 156672, 157184, 157696, 158208,
				158720, 159232, 175616, 176128, 176640, 177152, 177664, 178176, 178688, 181760,
				182272, 182784, 183296, 183808, 184320, 184832, 185344, 185856, 186368, 186880,
				187392, 261928, 261929, 261930, 261931, 261932, 261933, 261934, 261943, 261944,
				261945, 261946, 261947, 261948, 261949, 261959, 261960, 261961, 261962, 261963,
				261964, 261987, 261988, 261989, 261990, 261991, 261992, 268800, 269056, 269312,
				269568, 272128, 272384, 272640, 272896, 273152, 273408, 273664, 275968, 276224,
				276480, 276736, 276992, 277248, 277504, 291584, 291840, 292096, 292352, 292608,
				292864, 300800, 301056, 301312, 301568, 301824, 302080, 305920, 306176, 306432,
				306688, 306944, 307456, 307712, 307968, 308224, 308480, 308736, 308992, 327572,
				327573, 327574, 327575, 327578, 327579, 327580, 327581, 327582, 327587, 327588,
				327589, 327590, 327601, 327602, 327603, 327604
			}
		},
		{
			"3-2-5.swatchbin",
			new HashSet<int>
			{
				5, 6, 7, 8, 9, 10, 11, 12, 13, 14,
				15, 16, 17, 18, 19, 20, 21, 22, 23, 24,
				25, 26, 27, 28, 29, 47, 48, 49, 50, 51,
				52, 53, 404, 405, 406, 407, 408, 409, 410, 411,
				412, 413, 414, 415, 416, 417, 418, 497, 498, 499,
				500, 501, 502, 27647, 28159, 28671, 29183, 29695, 30207, 30719,
				43007, 43519, 44031, 44543, 45055, 45567, 46079, 46591, 47103, 47615,
				48127, 55807, 56319, 56831, 57343, 57855, 58367, 58879, 59391, 59903,
				60415, 117247, 117759, 118271, 118783, 119295, 119807, 120319, 120831, 121343,
				121855, 122367, 154623, 155135, 155647, 156159, 156671, 157183, 157695, 158207,
				158719, 159231, 175615, 176127, 176639, 177151, 177663, 178175, 178687, 179199,
				183295, 183807, 184319, 184831, 185343, 185855, 186367, 186879, 187391, 187903,
				188415, 193535, 194047, 194559, 195071, 195583, 196095, 196607, 197119, 197631,
				198143, 261642, 261643, 261644, 261645, 261646, 261647, 261821, 261822, 261823,
				261824, 261825, 261826, 261827, 261828, 261829, 261830, 261831, 261832, 261833,
				261834, 261835, 261836, 261837, 261838, 261839, 261840, 261841, 261875, 261876,
				261877, 261878, 261879, 261880, 261881, 261882, 261883, 261884, 261885, 261886,
				261887, 261888, 261889, 261890, 261891, 261892, 261893, 261894, 261895, 261896,
				261897, 261898, 261899, 261900, 261901, 261902, 261903, 261904, 261927, 261928,
				261929, 261930, 261931, 261932, 261933, 261935, 261936, 261937, 261938, 261939,
				261954, 261955, 261956, 261957, 261958, 261959, 261960, 261961, 261962, 261963,
				261964, 261965, 261966, 261967, 261968, 261969, 261970, 261971, 261972, 261973,
				262146, 262147, 262148, 262149, 262150, 262151, 262152, 262153, 262154, 262155,
				262156, 262157, 262158, 262167, 262168, 262169, 262170, 262171, 262339, 262340,
				262341, 262342, 262343, 262344, 262345, 262346, 262347, 262348, 262349, 262350,
				262351, 262352, 262392, 262393, 262394, 262395, 269055, 269311, 269567, 269823,
				270079, 272895, 273151, 273407, 273663, 273919, 274175, 275967, 276223, 276479,
				276735, 276991, 277247, 291327, 291583, 291839, 292095, 292351, 292607, 292863,
				300799, 301055, 301311, 301567, 301823, 302079, 305919, 306175, 306431, 306687,
				306943, 307967, 308223, 308479, 308735, 308991, 309247, 309503, 310271, 310527,
				310783, 311039, 311295, 311551, 311807, 312063, 327429, 327430, 327431, 327518,
				327519, 327520, 327521, 327522, 327523, 327524, 327525, 327526, 327527, 327528,
				327529, 327543, 327544, 327545, 327546, 327547, 327548, 327549, 327550, 327551,
				327552, 327553, 327554, 327555, 327556, 327557, 327558, 327559, 327571, 327572,
				327573, 327574, 327575, 327576, 327577, 327585, 327586, 327587, 327588, 327589,
				327590, 327591, 327592, 327593, 327594, 327595, 327596
			}
		},
		{
			"3-1-5.swatchbin",
			new HashSet<int>
			{
				32256, 32768, 33280, 33792, 34304, 34816, 35328, 35840, 36352, 36864,
				37376, 37888, 38400, 38912, 39424, 39936, 40448, 40960, 41472, 41984,
				42496, 43008, 111104, 111616, 112128, 112640, 113152, 113664, 133632, 134144,
				134656, 135168, 135680, 136192, 136704, 137216, 137728, 138240, 138752, 139264,
				139776, 140288, 140800, 141312, 141824, 142336, 142848, 143360, 145920, 146432,
				146944, 147456, 147968, 148480, 158208, 158720, 159232, 159744, 160256, 160768,
				161280, 166400, 166912, 167424, 167936, 177152, 177664, 178176, 178688, 187392,
				187904, 188416, 188928, 189440, 189952, 190464, 190976, 191488, 237568, 238080,
				238592, 239104, 239616, 240128, 244224, 244736, 245248, 245760, 246272, 246784,
				257536, 258048, 258560, 259072, 259584, 260096, 260608, 261635, 261636, 261637,
				261638, 261639, 261640, 261641, 261642, 261643, 261644, 261645, 261646, 261647,
				261648, 261649, 261650, 261651, 261652, 261653, 261654, 261655, 261656, 261657,
				261658, 261659, 261660, 261661, 261662, 261663, 261678, 261679, 261680, 261681,
				261682, 261683, 261684, 261685, 262041, 262042, 262043, 262044, 262045, 262046,
				262047, 262048, 262049, 262050, 262051, 262129, 262130, 262131, 262132, 262133,
				262134, 270336, 270592, 270848, 271104, 271360, 271616, 271872, 272128, 272384,
				272640, 272896, 289792, 290048, 290304, 290560, 295168, 295424, 295680, 295936,
				296192, 296448, 296704, 296960, 297216, 297472, 297728, 297984, 298496, 298752,
				299008, 299264, 301568, 301824, 302080, 302336, 303616, 303872, 304128, 306432,
				306688, 308992, 309248, 309504, 309760, 310016, 321536, 321792, 322048, 322304,
				323072, 323328, 323584, 323840, 326400, 326656, 326912, 327168, 327424, 327425,
				327426, 327427, 327428, 327429, 327430, 327431, 327432, 327433, 327434, 327435,
				327436, 327437, 327438, 327439, 327440, 327447, 327448, 327449, 327450, 327628,
				327629, 327630, 327631, 327632, 327633, 327672, 327673, 327674, 327675
			}
		},
		{
			"3-1-4.swatchbin",
			new HashSet<int>
			{
				30719, 31231, 31743, 32255, 32767, 33279, 33791, 34303, 34815, 35327,
				35839, 36351, 36863, 37375, 37887, 38399, 38911, 39423, 39935, 40447,
				40959, 41471, 41983, 42495, 43007, 43519, 111615, 112127, 112639, 113151,
				113663, 114175, 135679, 136191, 136703, 137215, 137727, 138239, 138751, 139263,
				139775, 140287, 140799, 141311, 141823, 142335, 142847, 143359, 143871, 144383,
				144895, 145407, 146431, 146943, 147455, 147967, 148479, 148991, 159231, 159743,
				160255, 160767, 161279, 161791, 162303, 166911, 167423, 167935, 168447, 177663,
				178175, 178687, 179199, 187903, 188415, 188927, 189439, 189951, 190463, 190975,
				191487, 238079, 238591, 239103, 239615, 240127, 240639, 244223, 244735, 245247,
				245759, 246271, 246783, 247295, 258047, 258559, 259071, 259583, 260095, 260607,
				269311, 269567, 269823, 270079, 270335, 270591, 270847, 271103, 271359, 271615,
				271871, 272127, 272383, 272639, 272895, 273151, 290047, 290303, 290559, 296191,
				296447, 296703, 296959, 297215, 297471, 297727, 297983, 298239, 298495, 298751,
				299007, 299263, 299519, 302079, 302335, 302591, 302847, 303871, 304127, 304383,
				306431, 306687, 306943, 308991, 309247, 309503, 309759, 310015, 321535, 321791,
				322047, 322303, 323327, 323583, 323839, 324095, 326655, 326911, 327167, 327423
			}
		},
		{
			"3-6-3.swatchbin",
			new HashSet<int>
			{
				59, 60, 61, 62, 63, 64, 65, 66, 144, 145,
				146, 147, 148, 149, 150, 151, 182, 183, 184, 185,
				186, 187, 188, 189, 190, 191, 192, 193, 194, 195,
				196, 197, 198, 199, 200, 201, 202, 203, 204, 205,
				206, 25600, 26112, 26624, 27136, 27648, 28160, 262173, 262174, 262175,
				262176, 262177, 262216, 262217, 262218, 262219, 262235, 262236, 262237, 262238,
				262239, 262240, 262241, 262242, 262243, 262244, 262245, 262246, 268544, 268800,
				269056
			}
		},
		{
			"3-5-2.swatchbin",
			new HashSet<int>
			{
				76, 77, 78, 79, 80, 81, 139, 140, 141, 142,
				143, 144, 145, 146, 147, 148, 149, 150, 151, 152,
				153, 154, 155, 156, 157, 158, 332, 333, 334, 335,
				336, 337, 338, 339, 340, 341, 342, 343, 10751, 11263,
				11775, 12287, 12799, 13311, 32256, 32768, 33280, 33792, 34304, 34816,
				35328, 35840, 36352, 36864, 37376, 37888, 38400, 38912, 39424, 39936,
				40448, 40960, 41472, 41984, 44543, 45055, 45567, 46079, 46591, 47103,
				67584, 68096, 68608, 69120, 69632, 70144, 70656, 84991, 85503, 86015,
				86527, 87039, 87551, 88063, 138751, 139263, 139775, 140287, 140799, 141311,
				151039, 151551, 152063, 152575, 153087, 153599, 154111, 154623, 155135, 155647,
				156159, 156671, 157183, 157695, 158207, 184831, 185343, 185855, 186367, 186879,
				187391, 219647, 220159, 220671, 221183, 221695, 222207, 222719, 223231, 223743,
				224255, 224767, 225279, 225791, 226303, 226815, 227327, 227839, 228351, 228863,
				229375, 229887, 230399, 230911, 231423, 231935, 261908, 261909, 261910, 261911,
				261964, 261965, 261966, 261967, 261968, 261969, 261970, 262020, 262021, 262022,
				262023, 262024, 262025, 262182, 262183, 262184, 262214, 262215, 262216, 262217,
				262218, 262219, 262220, 262221, 262222, 262223, 262310, 262311, 262312, 262313,
				262314, 262315, 262316, 264959, 265215, 265471, 270080, 270336, 270592, 270848,
				271104, 271360, 271616, 271872, 272128, 272384, 272640, 273407, 273663, 273919,
				279040, 279296, 279552, 279808, 283391, 283647, 283903, 284159, 296959, 297215,
				297471, 300031, 300287, 300543, 300799, 301055, 301311, 301567, 301823, 308479,
				308735, 308991, 316415, 316671, 316927, 317183, 317439, 317695, 317951, 318207,
				318463, 318719, 318975, 319231, 319487, 319743, 319999, 327562, 327563, 327590,
				327591, 327592, 327593, 327618, 327619, 327620
			}
		},
		{
			"3-5-1.swatchbin",
			new HashSet<int>
			{
				459, 460, 461, 462, 463, 464, 465, 466, 467, 31743,
				32255, 32767, 33279, 33791, 34303, 34815, 35327, 35839, 36351, 36863,
				37375, 37887, 38399, 38911, 39423, 39935, 40447, 40959, 41471, 41983,
				42495, 43007, 43519, 67583, 68095, 68607, 69119, 69631, 70143, 70655,
				71167, 262373, 262374, 262375, 262376, 262377, 270079, 270335, 270591, 270847,
				271103, 271359, 271615, 271871, 272127, 272383, 272639, 272895, 273151, 279039,
				279295, 279551, 279807, 280063
			}
		},
		{
			"3-4-2.swatchbin",
			new HashSet<int>
			{
				48640, 49152, 49664, 50176, 50688, 51200, 51712, 52224, 52736, 53248,
				151040, 151552, 152064, 152576, 153088, 153600, 174592, 175104, 175616, 176128,
				176640, 177152, 177664, 194560, 195072, 195584, 196096, 196608, 197120, 197632,
				198144, 198656, 199168, 199680, 200192, 200704, 201216, 220672, 221184, 221696,
				222208, 222720, 223232, 223744, 224256, 224768, 225280, 225792, 226304, 226816,
				261708, 261709, 261710, 261711, 261712, 261713, 261770, 261771, 261772, 261773,
				261774, 261775, 261776, 261777, 261778, 261779, 261780, 261781, 261782, 261783,
				261784, 261785, 261786, 261787, 261788, 261789, 261962, 261963, 261964, 261965,
				261966, 261967, 261968, 261969, 261970, 261971, 261972, 261973, 274176, 274432,
				274688, 274944, 275200, 275456, 299776, 300032, 300288, 300544, 305920, 306176,
				306432, 306688, 310528, 310784, 311040, 311296, 311552, 311808, 312064, 312320,
				317440, 317696, 317952, 318208, 318464, 318720, 318976, 327462, 327463, 327464,
				327492, 327493, 327494, 327495, 327496, 327497, 327498, 327499, 327500, 327501,
				327502, 327588, 327589, 327590, 327591, 327592, 327593, 327594
			}
		},
		{
			"3-4-1.swatchbin",
			new HashSet<int>
			{
				49663, 50175, 50687, 51199, 51711, 52223, 52735, 53247, 53759, 54271,
				54783, 55295, 151551, 152063, 152575, 153087, 153599, 154111, 175103, 175615,
				176127, 176639, 177151, 177663, 178175, 196095, 196607, 197119, 197631, 198143,
				198655, 199167, 199679, 200191, 200703, 201215, 201727, 202239, 202751, 219647,
				220159, 220671, 221183, 221695, 222207, 222719, 223231, 223743, 224255, 224767,
				225279, 225791, 226303, 226815, 262092, 262093, 262094, 262095, 262096, 262097,
				262098, 262099, 262100, 274687, 274943, 275199, 275455, 275711, 275967, 276223,
				300031, 300287, 300543, 300799, 305919, 306175, 306431, 306687, 311295, 311551,
				311807, 312063, 312319, 312575, 312831, 313087, 316927, 317183, 317439, 317695,
				317951, 318207, 318463, 318719, 318975, 327654, 327655, 327656, 327657, 327658
			}
		},
		{
			"3-5-4.swatchbin",
			new HashSet<int>
			{
				186367, 186879, 187391, 187903, 188415, 188927, 189439, 189951, 190463, 190975,
				191487, 191999, 192511, 193023, 193535, 194047, 194559, 195071, 195583, 196095,
				196607, 197119, 197631, 198143, 198655, 199167, 199679, 200191, 200703, 201215,
				201727, 202239, 202751, 203263, 203775, 204287, 204799, 205311, 205823, 206335,
				206847, 207359, 207871, 208383, 208895, 209407, 209919, 210431, 210943, 211455,
				211967, 212479, 212991, 213503, 214015, 214527, 215039, 215551, 216063, 216575,
				217087, 217599, 218111, 218623, 219135, 219647, 220159, 220671, 221183, 221695,
				222207, 222719, 223231, 223743, 224255, 224767, 225279, 225791, 226303, 226815,
				227327, 227839, 228351, 228863, 229375, 229887, 230399, 230911, 231423, 231935,
				232447, 232959, 233471, 233983, 234495, 235007, 235519, 236031, 236543, 237055,
				237567, 238079, 238591, 239103, 239615, 240127, 240639, 241151, 241663, 242175,
				242687, 243199, 243711, 244223, 244735, 245247, 245759, 246271, 246783, 247295,
				247807, 248319, 248831, 249343, 249855, 250367, 250879, 251391, 251903, 252415,
				252927, 253439, 253951, 254463, 254975, 255487, 255999, 256511, 257023, 257535,
				258047, 258559, 259071, 259583, 260095, 260607, 261119, 261631, 261757, 261758,
				261759, 261760, 261761, 261762, 261763, 261764, 261844, 261845, 261846, 261847,
				261848, 261943, 261944, 261945, 261946, 261947, 261948, 261949, 261950, 262009,
				262010, 262011, 262012, 262013, 262015, 262016, 262017, 262018, 262019, 262020,
				262021, 262027, 262028, 262029, 262030, 262031, 262032, 262033, 262034, 262035,
				262036, 262037, 262038, 262039, 262040, 262041, 262042, 262043, 262044, 262045,
				262046, 262047, 262048, 262049, 262050, 262051, 262052, 262053, 262054, 262055,
				262056, 262057, 262058, 262059, 262060, 262061, 262062, 262063, 262064, 262065,
				262066, 262067, 262068, 262069, 262070, 262071, 262072, 262073, 262074, 262075,
				262076, 262077, 262078, 262079, 262080, 262081, 262082, 262083, 262084, 262085,
				262086, 262087, 262088, 262089, 262090, 262091, 262092, 262093, 262094, 262095,
				262096, 262097, 262098, 262099, 262100, 262101, 262102, 262103, 262104, 262105,
				262106, 262107, 262108, 262109, 262110, 262111, 262112, 262113, 262114, 262115,
				262116, 262117, 262118, 262119, 262120, 262121, 262122, 262123, 262124, 262125,
				262126, 262127, 262128, 262129, 262130, 262131, 262132, 262133, 262134, 262135,
				262136, 262137, 262138, 262139, 262140, 262141, 262142, 262143, 305919, 306175,
				308735, 308991, 309247, 309503, 309759, 310015, 310271, 310527, 310783, 311039,
				311295, 311551, 311807, 312063, 312319, 312575, 312831, 313087, 313343, 313599,
				313855, 314111, 314367, 314623, 314879, 315135, 315391, 315647, 315903, 316159,
				316415, 316671, 316927, 317183, 317439, 317695, 317951, 318207, 318463, 318719,
				318975, 319231, 319487, 319743, 319999, 320255, 320511, 320767, 321023, 321279,
				321535, 321791, 322047, 322303, 322559, 322815, 323071, 323327, 323583, 323839,
				324095, 324351, 324607, 324863, 325119, 325375, 325631, 325887, 326143, 326399,
				326655, 326911, 327167, 327423, 327486, 327487, 327488, 327489, 327490, 327529,
				327530, 327531, 327532, 327579, 327580, 327581, 327582, 327583, 327612, 327613,
				327614, 327615, 327616, 327617, 327618, 327619, 327621, 327622, 327623, 327624,
				327625, 327626, 327627, 327628, 327629, 327630, 327631, 327632, 327633, 327634,
				327635, 327636, 327637, 327638, 327639, 327640, 327641, 327642, 327643, 327644,
				327645, 327646, 327647, 327648, 327649, 327650, 327651, 327652, 327653, 327654,
				327655, 327656, 327657, 327658, 327659, 327660, 327661, 327662, 327663, 327664,
				327665, 327666, 327667, 327668, 327669, 327670, 327671, 327672, 327673, 327674,
				327675, 327676, 327677, 327678, 327679
			}
		},
		{
			"3-6-4.swatchbin",
			new HashSet<int>
			{
				125, 126, 127, 128, 129, 130, 131, 132, 212, 213,
				214, 215, 216, 217, 311, 312, 313, 314, 315, 316,
				317, 318, 378, 379, 380, 382, 383, 384, 385, 386,
				387, 388, 396, 397, 398, 399, 400, 401, 402, 403,
				404, 405, 406, 407, 408, 409, 410, 411, 412, 413,
				414, 415, 416, 417, 418, 419, 420, 421, 422, 423,
				424, 425, 426, 427, 428, 429, 430, 431, 432, 433,
				434, 435, 436, 437, 438, 439, 440, 441, 442, 443,
				444, 445, 446, 447, 448, 449, 450, 451, 452, 453,
				454, 455, 456, 457, 458, 459, 460, 461, 462, 463,
				464, 465, 466, 467, 468, 469, 470, 471, 472, 473,
				474, 475, 476, 477, 478, 479, 480, 481, 482, 483,
				484, 485, 486, 487, 488, 489, 490, 491, 492, 493,
				494, 495, 496, 497, 498, 499, 500, 501, 502, 503,
				504, 505, 506, 507, 508, 509, 510, 511, 1023, 1535,
				2047, 2559, 3071, 3583, 4095, 4607, 5119, 5631, 6143, 6655,
				7167, 7679, 8191, 8703, 9215, 9727, 10239, 10751, 11263, 11775,
				12287, 12799, 13311, 13823, 14335, 14847, 15359, 15871, 16383, 16895,
				17407, 17919, 18431, 18943, 19455, 19967, 20479, 20991, 21503, 22015,
				22527, 23039, 23551, 24063, 24575, 25087, 25599, 26111, 26623, 27135,
				27647, 28159, 28671, 29183, 29695, 30207, 30719, 31231, 262206, 262207,
				262208, 262209, 262210, 262250, 262251, 262252, 262253, 262299, 262300, 262301,
				262302, 262303, 262333, 262334, 262335, 262336, 262337, 262338, 262342, 262343,
				262344, 262345, 262346, 262347, 262348, 262349, 262350, 262351, 262352, 262353,
				262354, 262355, 262356, 262357, 262358, 262359, 262360, 262361, 262362, 262363,
				262364, 262365, 262366, 262367, 262368, 262369, 262370, 262371, 262372, 262373,
				262374, 262375, 262376, 262377, 262378, 262379, 262380, 262381, 262382, 262383,
				262384, 262385, 262386, 262387, 262388, 262389, 262390, 262391, 262392, 262393,
				262394, 262395, 262396, 262397, 262398, 262399, 262655, 262911, 263167, 263423,
				263679, 263935, 264191, 264447, 264703, 264959, 265215, 265471, 265727, 265983,
				266239, 266495, 266751, 267007, 267263, 267519, 267775, 268031, 268287, 268543,
				268799, 269055, 269311, 269567, 269823, 270079
			}
		},
		{
			"3-6-5.swatchbin",
			new HashSet<int>
			{
				0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
				10, 11, 12, 13, 14, 15, 16, 17, 18, 19,
				20, 21, 22, 23, 24, 25, 26, 27, 28, 29,
				30, 31, 32, 33, 34, 35, 36, 37, 38, 39,
				40, 41, 42, 43, 44, 45, 46, 47, 48, 49,
				50, 51, 52, 53, 54, 55, 56, 57, 58, 59,
				60, 61, 512, 1024, 1536, 2048, 2560, 3072, 3584, 4096,
				4608, 5120, 5632, 6144, 6656, 7168, 7680, 8192, 8704, 9216,
				9728, 10240, 10752, 11264, 11776, 12288, 12800, 13312, 13824, 14336,
				14848, 15360, 15872, 16384, 16896, 17408, 17920, 18432, 18944, 19456,
				19968, 20480, 20992, 21504, 22016, 22528, 23040, 23552, 24064, 24576,
				25088, 25600, 26112, 26624, 27136, 27648, 28160, 28672, 29184, 29696,
				30208, 30720, 31232, 262144, 262145, 262146, 262147, 262148, 262149, 262150,
				262151, 262152, 262153, 262154, 262155, 262156, 262157, 262158, 262159, 262160,
				262161, 262162, 262163, 262164, 262165, 262166, 262167, 262168, 262169, 262170,
				262171, 262172, 262173, 262174, 262400, 262656, 262912, 263168, 263424, 263680,
				263936, 264192, 264448, 264704, 264960, 265216, 265472, 265728, 265984, 266240,
				266496, 266752, 267008, 267264, 267520, 267776, 268032, 268288, 268544, 268800,
				269056, 269312, 269568, 269824, 270080
			}
		}
	};

	private static double? AspectOverride;

	private static int? UiOverride;

	private static readonly string[] SkipTop = new string[9] { "windows", "$recycle.bin", "system volume information", "programdata", "recovery", "perflogs", "$windows.~bt", "$windows.~ws", "msocache" };

	private static bool ShadeOn;

	private static byte[] SavedLoading;

	private static readonly string[] TreeScenes = new string[15]
	{
		"Resources/Anthem/Global_KitParts.xaml", "Resources/Anthem/Shared_TextMenus.xaml", "Scenes/Anthem/A_ActiveDeviceContentionPopup.xaml", "Scenes/Anthem/A_CarFilter.xaml", "Scenes/Anthem/A_DifficultyBoot.xaml", "Scenes/Anthem/A_MessageBox.xaml", "Scenes/Anthem/A_PopupAccountMismatch.xaml", "Scenes/Anthem/A_PopupCarAction.xaml", "Scenes/Anthem/A_PopupNetworkInfo.xaml", "Scenes/Anthem/A_PopupSaveConflict.xaml",
		"Scenes/Anthem/A_QuickChatPhraseSelectPopup.xaml", "Scenes/Anthem/A_RecommendedDesigns.xaml", "Scenes/Anthem/A_SkillTree.xaml", "Scenes/Anthem/A_SocialFeed.xaml", "Scenes/Anthem/A_UserContentShowroom.xaml"
	}.Select((string n) => "mediapc/UI/" + n).ToArray();

	private static readonly string[] MapIds = new string[4] { "none", "clear", "terrain", "mini" };

	private static string SavedMap = "terrain";

	private static string PendingMap = "terrain";

	private static readonly Dictionary<string, byte[]> SplashArt = new Dictionary<string, byte[]>();

	private static readonly Dictionary<string, Action> SplashViews = new Dictionary<string, Action>();

	private static bool Selecting;

	private static TaskCompletionSource<bool> BackupAnswer;

	private static readonly string[] UiCodes = new string[7] { "en", "es", "pt-BR", "fr", "de", "ja", "zh-CN" };

	private static readonly string[] UiNames = new string[7] { "English", "Español", "Português (BR)", "Français", "Deutsch", "日本語", "简体中文" };

	private static int UiIndex;

	private static double SampleTime = 3.0;

	private static readonly Dictionary<string, string[]> LocalText = new Dictionary<string, string[]>(StringComparer.Ordinal)
	{
		{
			"Language",
			new string[6] { "Idioma", "Idioma", "Langue", "Sprache", "言語", "语言" }
		},
		{
			"MUSIC ON",
			new string[6] { "MÚSICA SÍ", "MÚSICA LIGADA", "MUSIQUE OUI", "MUSIK AN", "音楽 オン", "音乐开" }
		},
		{
			"MUSIC OFF",
			new string[6] { "MÚSICA NO", "MÚSICA DESLIGADA", "MUSIQUE NON", "MUSIK AUS", "音楽 オフ", "音乐关" }
		},
		{
			"HUD SETUP",
			new string[6] { "AJUSTES DEL HUD", "AJUSTES DO HUD", "RÉGLAGES DU HUD", "HUD EINRICHTEN", "HUD 設定", "HUD 设置" }
		},
		{
			"step1",
			new string[6] { "Pon la escala de la interfaz al ~66%~ (User Interface Scale).", "Defina a escala da interface em ~66%~ (User Interface Scale).", "Réglez l’échelle de l’interface sur ~66 %~ (User Interface Scale).", "Setze die Skalierung der Benutzeroberfläche auf ~66 %~ (User Interface Scale).", "UI の大きさを ~66%~ に設定します (User Interface Scale)。", "将界面缩放设为 ~66%~ (User Interface Scale)。" }
		},
		{
			"step2",
			new string[6] { "Mueve ambos controles de zona segura ~hasta la izquierda~.", "Mova os dois controles de área segura ~até o fim à esquerda~.", "Déplacez les deux curseurs de zone de sécurité ~tout à gauche~.", "Schiebe beide Regler für den sicheren Bereich ~ganz nach links~.", "セーフゾーンの両方のスライダーを~左端~に移動します。", "将两个安全区域滑块拉到~最左侧~。" }
		},
		{
			"step3",
			new string[6] { "Activa el ~radar de derrape~ y el ~velocímetro~ para verlos.", "Ative o ~radar de drift~ e o ~velocímetro~ para exibi-los.", "Activez le ~radar de drift~ et le ~compteur~ pour les afficher.", "Aktiviere ~Drift-Radar~ und ~Tacho~, um sie anzuzeigen.", "~ドリフトレーダー~と~スピードメーター~をオンにします。", "开启~漂移雷达~和~速度表~以显示它们。" }
		},
		{
			"contact",
			new string[6] { "Comentarios", "Contato", "Contact", "Feedback", "お問い合わせ", "反馈" }
		},
		{
			"HUD",
			new string[6] { "HUD", "HUD", "HUD", "HUD", "HUD", "HUD" }
		},
		{
			"1995 Corvette ZR-1 White LCD",
			new string[6] { "Corvette ZR-1 1995 con LCD blanco", "Corvette ZR-1 1995 com LCD branco", "Corvette ZR-1 1995 avec écran LCD blanc", "Corvette ZR-1 1995 mit weißem LCD", "1995 コルベット ZR-1 白色 LCD", "1995 科尔维特 ZR-1 白色 LCD" }
		},
		{
			"mod.corvettelcd",
			new string[6] { "Pantalla central blanca. Conserva el color de las agujas.", "Tela central branca. Preserva as cores dos ponteiros.", "Écran central blanc. Conserve les couleurs des aiguilles.", "Weißes Mitteldisplay. Die Zeigerfarben bleiben erhalten.", "中央ディスプレイを白色にします。針の色は保持されます。", "白色中央显示屏。保留仪表指针颜色。" }
		},
		{
			"CARS",
			new string[6] { "COCHES", "CARROS", "VOITURES", "AUTOS", "車両", "车辆" }
		},
		{
			"1997 TOYOTA SOARER 2.5 GT-T  /  BLACK INTERIOR",
			new string[6] { "1997 TOYOTA SOARER 2.5 GT-T  /  INTERIOR NEGRO", "1997 TOYOTA SOARER 2.5 GT-T  /  INTERIOR PRETO", "1997 TOYOTA SOARER 2.5 GT-T  /  INTÉRIEUR NOIR", "1997 TOYOTA SOARER 2.5 GT-T  /  SCHWARZER INNENRAUM", "1997 トヨタ ソアラ 2.5 GT-T  /  ブラック内装", "1997 丰田 Soarer 2.5 GT-T  /  黑色内饰" }
		},
		{
			"1999 TOYOTA ALTEZZA  /  DEEP SMOKE TAILLIGHTS",
			new string[6] { "1999 TOYOTA ALTEZZA  /  PILOTOS TRASEROS AHUMADOS", "1999 TOYOTA ALTEZZA  /  LANTERNAS TRASEIRAS FUMÊ", "1999 TOYOTA ALTEZZA  /  FEUX ARRIÈRE SURTEINTÉS", "1999 TOYOTA ALTEZZA  /  DUNKEL GETÖNTE RÜCKLEUCHTEN", "1999 トヨタ アルテッツァ  /  ダークスモークテールランプ", "1999 丰田 Altezza  /  深色熏黑尾灯" }
		},
		{
			"mod.soarer",
			new string[6] { "Asientos, salpicadero y puertas en negro con detalles gris oscuro. De lejos aún pueden verse en beige.", "Bancos, painel e portas em preto com detalhes em cinza escuro. À distância, ainda podem parecer bege.", "Sièges, tableau de bord et garnitures de porte noirs avec des touches anthracite. De loin, le beige peut rester visible.", "Schwarze Sitze, Armaturenbrett und Türverkleidungen mit anthrazitfarbenen Akzenten. Aus der Ferne kann noch Beige zu sehen sein.", "シート、ダッシュボード、ドアトリムを黒とチャコールグレーに変更します。遠くからはベージュに見えることがあります。", "座椅、仪表台和车门饰板改为黑色，辅以炭灰色点缀。远处仍可能显示为棕褐色。" }
		},
		{
			"mod.altezza",
			new string[6] { "Oscurece las dos cubiertas exteriores, la carcasa y la moldura central.", "Escurece as duas lentes externas, a carcaça das lanternas e o acabamento central.", "Assombrit les deux optiques extérieures, le boîtier et la garniture centrale.", "Tönt beide äußeren Abdeckungen, das Leuchtengehäuse und die mittlere Blende.", "左右の外側レンズ、ランプハウジング、中央のガーニッシュを暗くします。", "加深两侧外灯罩、灯壳和中央饰板的颜色。" }
		},
		{
			"warn.altezza",
			new string[6] { "El tinte puede reducir la visibilidad. Con el coche parado, comprueba las luces de freno, los intermitentes y la marcha atrás.", "A película pode reduzir a visibilidade. Com o carro parado, confira as luzes de freio, as setas e a luz de ré.", "La teinte peut réduire la visibilité. À l’arrêt, vérifiez les feux de freinage, les clignotants et les feux de recul.", "Die Tönung kann die Sichtbarkeit verringern. Prüfe im Stand Bremslichter, Blinker und Rückfahrlichter.", "ライトが見えにくくなることがあります。停車中にブレーキランプ、ウインカー、バックランプを確認してください。", "熏黑处理可能降低灯光可见度。请在停车时检查刹车灯、转向灯和倒车灯。" }
		},
		{
			"Other car mod",
			new string[6] { "Otro mod de coche", "Outro mod de carro", "Autre mod de voiture", "Anderer Fahrzeugmod", "別の車両MOD", "其他车辆模组" }
		},
		{
			"Check files",
			new string[6] { "Revisar archivos", "Verificar arquivos", "Vérifier les fichiers", "Dateien prüfen", "ファイルを確認", "检查文件" }
		},
		{
			"The game folder's path is too long. Move the game to a shorter path in the Xbox app.",
			new string[6] { "La ruta de la carpeta del juego es demasiado larga. Mueve el juego a una más corta en la app Xbox.", "O caminho da pasta do jogo é longo demais. Mova o jogo para um caminho mais curto no aplicativo Xbox.", "Le chemin du dossier du jeu est trop long. Déplacez le jeu vers un chemin plus court dans l’application Xbox.", "Der Pfad des Spielordners ist zu lang. Verschiebe das Spiel in der Xbox-App in einen kürzeren Pfad.", "ゲームフォルダーのパスが長すぎます。Xbox アプリでゲームを短いパスへ移動してください。", "游戏文件夹路径太长。请在 Xbox 应用中将游戏移到较短的路径。" }
		},
		{
			"The game's map changed in an update. These areas keep the game's own art until the next VHO build: {0}",
			new string[6] { "El mapa del juego cambió con una actualización. Estas zonas conservan el arte del juego hasta la próxima versión de VHO: {0}", "O mapa do jogo mudou em uma atualização. Estas áreas mantêm a arte do jogo até a próxima versão do VHO: {0}", "La carte du jeu a changé lors d’une mise à jour. Ces zones gardent le dessin du jeu jusqu’à la prochaine version de VHO : {0}", "Die Spielkarte wurde durch ein Update geändert. Diese Bereiche behalten bis zum nächsten VHO-Build die Originalgrafik: {0}", "アップデートでゲームのマップが変わりました。次の VHO ビルドまで元のままになるエリア: {0}", "游戏更新更改了地图。在下一个 VHO 版本之前，这些区域保留游戏原图：{0}" }
		},
		{
			"Check car files",
			new string[6] { "Revisar archivos del coche", "Verificar arquivos do carro", "Vérifier les fichiers du véhicule", "Fahrzeugdateien prüfen", "車両ファイルを確認", "检查车辆文件" }
		},
		{
			"GAME",
			new string[6] { "JUEGO", "JOGO", "JEU", "SPIEL", "ゲーム", "游戏" }
		},
		{
			"VIDEOS",
			new string[6] { "VIDEOS", "VÍDEOS", "VIDÉOS", "VIDEOS", "動画", "视频" }
		},
		{
			"TOOLS",
			new string[6] { "HERRAMIENTAS", "FERRAMENTAS", "OUTILS", "TOOLS", "ツール", "工具" }
		},
		{
			"No minimap",
			new string[6] { "Sin minimapa", "Sem minimapa", "Sans mini-carte", "Keine Minikarte", "ミニマップなし", "无小地图" }
		},
		{
			"Enhanced minimap",
			new string[6] { "Minimapa mejorado", "Minimapa melhorado", "Mini-carte améliorée", "Bessere Minikarte", "強化ミニマップ", "增强小地图" }
		},
		{
			"Miniature",
			new string[6] { "Miniatura", "Miniatura", "Miniature", "Miniatur", "小型", "迷你模式" }
		},
		{
			"New selection",
			new string[6] { "Nueva selección", "Nova seleção", "Nouveau choix", "Neue Auswahl", "新しい選択", "新选择" }
		},
		{
			"Not tried in game yet",
			new string[6] { "Sin probar en el juego", "Ainda sem teste no jogo", "Pas encore testé en jeu", "Noch nicht im Spiel getestet", "ゲーム内で未確認", "尚未在游戏内测试" }
		},
		{
			"Installed",
			new string[6] { "Instalado", "Instalado", "Installé", "Installiert", "導入済み", "已安装" }
		},
		{
			"Not installed",
			new string[6] { "Sin instalar", "Não instalado", "Non installé", "Nicht installiert", "未導入", "未安装" }
		},
		{
			"Update ready",
			new string[6] { "Hay actualización", "Atualização pronta", "Mise à jour prête", "Update verfügbar", "更新あり", "有可用更新" }
		},
		{
			"Changed by the game",
			new string[6] { "Modificado por el juego", "Alterado pelo jogo", "Modifié par le jeu", "Vom Spiel geändert", "ゲーム側で変更済み", "已被游戏修改" }
		},
		{
			"Partly installed",
			new string[6] { "Instalación parcial", "Instalação parcial", "Installation partielle", "Teilweise installiert", "一部導入済み", "部分安装" }
		},
		{
			"Game not found",
			new string[6] { "Juego no encontrado", "Jogo não encontrado", "Jeu introuvable", "Spiel nicht gefunden", "ゲームが見つかりません", "找不到游戏" }
		},
		{
			"In, except {0}",
			new string[6] { "Todo salvo {0}", "Tudo menos {0}", "Tout sauf {0}", "Alles außer {0}", "{0} 以外を導入済み", "已安装，缺少 {0}" }
		},
		{
			"Only {0}",
			new string[6] { "Solo {0}", "Apenas {0}", "Seulement {0}", "Nur {0}", "{0} のみ", "仅 {0}" }
		},
		{
			"NOTHING TO APPLY",
			new string[6] { "SIN CAMBIOS", "SEM ALTERAÇÕES", "AUCUN CHANGEMENT", "KEINE ÄNDERUNGEN", "変更なし", "无更改" }
		},
		{
			"APPLY {0} CHANGE",
			new string[6] { "APLICAR {0} CAMBIO", "APLICAR {0} ALTERAÇÃO", "APPLIQUER {0} MODIFICATION", "{0} ÄNDERUNG ANWENDEN", "{0} 件の変更を適用", "应用 {0} 项更改" }
		},
		{
			"APPLY {0} CHANGES",
			new string[6] { "APLICAR {0} CAMBIOS", "APLICAR {0} ALTERAÇÕES", "APPLIQUER {0} MODIFICATIONS", "{0} ÄNDERUNGEN ANWENDEN", "{0} 件の変更を適用", "应用 {0} 项更改" }
		},
		{
			"Working...",
			new string[6] { "Procesando…", "Em andamento…", "En cours…", "In Arbeit…", "処理中…", "处理中…" }
		},
		{
			"Copying {0} ...",
			new string[6] { "Copiando {0}…", "Copiando {0}…", "Copie de {0}…", "Kopiere {0}…", "{0} をコピー中…", "正在复制 {0}…" }
		},
		{
			"Done: {0} file(s) in, {1} taken out.",
			new string[6] { "Listo. Se instalaron {0} archivos y se quitaron {1}.", "Concluído. Arquivos instalados: {0}. Removidos: {1}.", "Terminé. Fichiers installés : {0}. Retirés : {1}.", "Fertig. {0} Dateien installiert, {1} entfernt.", "完了。{0} 件を導入し、{1} 件を削除しました。", "完成。已安装 {0} 个文件，移除 {1} 个。" }
		},
		{
			"{0} left alone (changed since install).",
			new string[6] { "Se conservaron {0} modificados desde la instalación.", "{0} alterados desde a instalação foram preservados.", "{0} conservés car modifiés depuis l’installation.", "{0} seit der Installation geänderte Dateien beibehalten.", "導入後に変更された {0} 件を保持しました。", "已保留安装后发生更改的 {0} 个文件。" }
		},
		{
			"You can close this and start the game.",
			new string[6] { "Ya puedes cerrar esta ventana e iniciar el juego.", "Pode fechar esta janela e iniciar o jogo.", "Vous pouvez fermer cette fenêtre et lancer le jeu.", "Fenster schließen und Spiel starten.", "ウィンドウを閉じてゲームを起動できます。", "可以关闭此窗口并启动游戏。" }
		},
		{
			"HUD CUSTOMIZER",
			new string[6] { "PERSONALIZAR HUD", "PERSONALIZAR HUD", "PERSONNALISER LE HUD", "HUD ANPASSEN", "HUD カスタマイズ", "自定义 HUD" }
		},
		{
			"Move, resize or hide HUD elements. Save your layout, then select Apply to install it. Restore HUD loads an earlier layout with the enhanced minimap.",
			new string[6] { "Mueve, ajusta u oculta elementos del HUD. Guarda el diseño y pulsa Aplicar para instalarlo. Restaurar HUD carga un diseño anterior con el minimapa mejorado.", "Mova, redimensione ou oculte elementos do HUD. Salve o layout e selecione Aplicar para instalar. Restaurar HUD carrega um layout anterior com o minimapa aprimorado.", "Déplacez, redimensionnez ou masquez les éléments du HUD. Enregistrez la disposition et cliquez sur Appliquer pour l’installer. Restaurer le HUD charge une disposition antérieure avec la mini-carte améliorée.", "Verschiebe, skaliere oder verbirg HUD-Elemente. Speichere das Layout und wähle Anwenden, um es zu installieren. HUD wiederherstellen lädt ein früheres Layout mit der verbesserten Minikarte.", "HUD の位置、サイズ、表示を変更できます。レイアウトを保存し、適用を選ぶとインストールされます。「HUD を復元」で、以前のレイアウトを強化ミニマップ付きで読み込めます。", "移动、缩放或隐藏 HUD 元素。保存布局后，选择应用即可安装。“恢复 HUD”会载入之前的布局，并使用增强小地图。" }
		},
		{
			"Customize HUD",
			new string[6] { "Personalizar HUD", "Personalizar HUD", "Personnaliser le HUD", "HUD anpassen", "HUDをカスタマイズ", "自定义 HUD" }
		},
		{
			"Save layout",
			new string[6] { "Guardar diseño", "Salvar layout", "Enregistrer", "Layout speichern", "配置を保存", "保存布局" }
		},
		{
			"Before we apply your changes",
			new string[6] { "Antes de aplicar los cambios", "Antes de aplicar as alterações", "Avant d’appliquer vos modifications", "Vor dem Anwenden", "変更を適用する前に", "应用更改之前" }
		},
		{
			"Other mods may use these files. Select Continue to save and verify a backup before VHO replaces them.",
			new string[6] { "Selecciona Continuar para que VHO guarde y verifique una copia de los archivos antes de reemplazarlos.", "Selecione Continuar para o VHO salvar e verificar uma cópia dos arquivos antes de substituí-los.", "Choisissez Continuer pour que VHO sauvegarde et vérifie les fichiers avant de les remplacer.", "Mit Weiter sichert und prüft VHO die Dateien, bevor sie ersetzt werden.", "「続行」を選ぶと、VHO はファイルを置き換える前にバックアップを作成し、検証します。", "选择“继续”后，VHO 将在替换文件前备份并验证这些文件。" }
		},
		{
			"Cancel to keep your current files. Leave MediaPC intact. Removing VHO restores the files saved here.",
			new string[6] { "Al quitar estos mods, se restaurarán las copias guardadas ahora, incluidos los mods anteriores.", "Ao remover estes mods, as cópias salvas agora serão restauradas, incluindo mods anteriores.", "La suppression de ces mods restaure les copies enregistrées maintenant, y compris les anciens mods de ces fichiers.", "Beim Entfernen dieser Mods werden die jetzigen Kopien einschließlich älterer Mods wiederhergestellt.", "これらのMODを削除すると、古いMODも含めて現在のファイルが復元されます。", "移除这些模组时会恢复当前备份，包括文件中的旧模组。" }
		},
		{
			"View details",
			new string[6] { "Ver detalles", "Ver detalhes", "Voir les détails", "Details anzeigen", "詳細を表示", "查看详情" }
		},
		{
			"Backup folder",
			new string[6] { "Carpeta de respaldo", "Pasta de backup", "Dossier de sauvegarde", "Sicherungsordner", "保存先", "备份文件夹" }
		},
		{
			"Continue",
			new string[6] { "Continuar", "Continuar", "Continuer", "Weiter", "続行", "继续" }
		},
		{
			"Changes canceled.",
			new string[6] { "Cambios cancelados.", "Alterações canceladas.", "Modifications annulées.", "Änderungen abgebrochen.", "変更をキャンセルしました。", "已取消更改。" }
		},
		{
			"Cancel",
			new string[6] { "Cancelar", "Cancelar", "Annuler", "Abbrechen", "キャンセル", "取消" }
		},
		{
			"Show all",
			new string[6] { "Mostrar todo", "Mostrar tudo", "Tout afficher", "Alle anzeigen", "すべて表示", "全部显示" }
		},
		{
			"Reset item",
			new string[6] { "Restablecer", "Redefinir item", "Réinitialiser", "Zurücksetzen", "項目をリセット", "重置此项" }
		},
		{
			"Visible",
			new string[6] { "Visible", "Visível", "Visible", "Sichtbar", "表示", "显示" }
		},
		{
			"Size",
			new string[6] { "Tamaño", "Tamanho", "Taille", "Größe", "サイズ", "大小" }
		},
		{
			"Position",
			new string[6] { "Posición", "Posição", "Position", "Position", "位置", "位置" }
		},
		{
			"Minimap",
			new string[6] { "Minimapa", "Minimapa", "Mini-carte", "Minikarte", "ミニマップ", "小地图" }
		},
		{
			"Compass",
			new string[6] { "Brújula", "Bússola", "Boussole", "Kompass", "コンパス", "指南针" }
		},
		{
			"GPS / FORZALINK",
			new string[6] { "GPS / FORZALINK", "GPS / FORZALINK", "GPS / FORZALINK", "GPS / FORZALINK", "GPS / FORZALINK", "GPS / FORZALINK" }
		},
		{
			"Convoy",
			new string[6] { "Convoy", "Comboio", "Convoi", "Kolonne", "コンボイ", "车队" }
		},
		{
			"Skill feed",
			new string[6] { "Habilidades", "Habilidades", "Prouesses", "Fähigkeiten", "スキル表示", "技术提示" }
		},
		{
			"Race progress",
			new string[6] { "Progreso", "Progresso", "Progression", "Rennfortschritt", "レース進行", "比赛进度" }
		},
		{
			"Car card",
			new string[6] { "Ficha del auto", "Ficha do carro", "Fiche auto", "Fahrzeugkarte", "車両カード", "车辆卡片" }
		},
		{
			"Drift score",
			new string[6] { "Puntos de derrape", "Pontos de drift", "Score de drift", "Driftpunkte", "ドリフト得点", "漂移分数" }
		},
		{
			"Radar",
			new string[6] { "Radar", "Radar", "Radar", "Radar", "レーダー", "雷达" }
		},
		{
			"Speedometer",
			new string[6] { "Velocímetro", "Velocímetro", "Compteur", "Tacho", "速度計", "速度表" }
		},
		{
			"Preview",
			new string[6] { "Vista previa", "Prévia", "Aperçu", "Vorschau", "プレビュー", "预览" }
		},
		{
			"Hidden",
			new string[6] { "Oculto", "Oculto", "Masqué", "Ausgeblendet", "非表示", "已隐藏" }
		},
		{
			"Layout saved. Press APPLY to use it.",
			new string[6] { "Diseño guardado. Pulsa APLICAR para usarlo.", "Layout salvo. Clique em APLICAR para usar.", "Disposition enregistrée. Cliquez sur APPLIQUER pour l’utiliser.", "Layout gespeichert. Mit ANWENDEN aktivieren.", "配置を保存しました。「適用」で反映されます。", "布局已保存。点击“应用”即可生效。" }
		},
		{
			"Return to the HUD tab to enable the map.",
			new string[6] { "Vuelve a HUD para activar el mapa.", "Volte à aba HUD para ativar o mapa.", "Revenez à l’onglet HUD pour activer la carte.", "Karte im Tab HUD aktivieren.", "「HUD」タブに戻ってマップを有効にしてください。", "请返回 HUD 选项卡启用地图。" }
		},
		{
			"Custom layout",
			new string[6] { "Diseño personal", "Layout próprio", "Disposition perso", "Eigenes Layout", "カスタム", "自定义布局" }
		},
		{
			"Hold Ctrl to ignore snapping. Esc cancels.",
			new string[6] { "Mantén Ctrl para mover libremente. Esc cancela.", "Segure Ctrl para mover livremente. Esc cancela.", "Maintenez Ctrl pour déplacer librement. Échap pour annuler.", "Strg für freies Verschieben halten. Esc bricht ab.", "Ctrlを押しながら自由に移動。Escでキャンセル。", "按住 Ctrl 可自由移动。按 Esc 取消。" }
		},
		{
			"Undo",
			new string[6] { "Deshacer", "Desfazer", "Annuler l’action", "Rückgängig", "元に戻す", "撤销" }
		},
		{
			"Redo",
			new string[6] { "Rehacer", "Refazer", "Rétablir", "Wiederholen", "やり直す", "重做" }
		},
		{
			"Snap",
			new string[6] { "Ajustar", "Ajustar", "Aligner", "Einrasten", "スナップ", "吸附" }
		},
		{
			"Align to edges and centers",
			new string[6] { "Alinear con bordes y centros", "Alinhar às bordas e aos centros", "Aligner sur les bords et les centres", "An Kanten und Mittelpunkten ausrichten", "端や中心に合わせる", "与边缘和中心对齐" }
		},
		{
			"Drag from the list or preview. Scroll to resize.",
			new string[6] { "Arrastra desde la lista o la vista previa. Usa la rueda para cambiar el tamaño.", "Arraste da lista ou da prévia. Use a roda para redimensionar.", "Glissez depuis la liste ou l’aperçu. Utilisez la molette pour ajuster la taille.", "Aus Liste oder Vorschau ziehen. Größe mit dem Mausrad ändern.", "リストまたはプレビューからドラッグ。ホイールでサイズ変更。", "从列表或预览中拖动。滚动鼠标滚轮调整大小。" }
		},
		{
			"Release to place. Esc cancels.",
			new string[6] { "Suelta para colocar. Esc cancela.", "Solte para posicionar. Esc cancela.", "Relâchez pour placer. Échap pour annuler.", "Zum Platzieren loslassen. Esc bricht ab.", "離して配置。Esc でキャンセル。", "松开以放置。按 Esc 取消。" }
		},
		{
			"Drop inside the preview.",
			new string[6] { "Suelta en la vista previa.", "Solte na prévia.", "Déposez dans l’aperçu.", "In der Vorschau ablegen.", "プレビュー内にドロップしてください。", "请拖放到预览区域内。" }
		},
		{
			"Online status",
			new string[6] { "Estado en línea", "Status online", "État en ligne", "Online-Status", "オンライン状態", "在线状态" }
		},
		{
			"Drag back onto the preview to show.",
			new string[6] { "Arrastra a la vista previa para mostrar.", "Arraste até a prévia para exibir.", "Glissez sur l’aperçu pour afficher.", "Zum Einblenden in die Vorschau ziehen.", "プレビューにドラッグして表示。", "拖回预览区域即可显示。" }
		},
		{
			"Arrow keys move by 1. Shift moves by 8.",
			new string[6] { "Las flechas mueven 1. Mayús mueve 8.", "As setas movem 1. Shift move 8.", "Flèches pour déplacer de 1. Maj pour 8.", "Pfeile bewegen um 1, mit Umschalt um 8.", "矢印キーで 1、Shift を押しながらで 8 移動。", "方向键移动 1，按住 Shift 移动 8。" }
		},
		{
			"Preview only. Positions are approximate.",
			new string[6] { "Vista previa. Posiciones aproximadas.", "Prévia com posições aproximadas.", "Aperçu. Positions approximatives.", "Vorschau mit ungefähren Positionen.", "プレビューの位置は目安です。", "仅供预览。位置为近似值。" }
		},
		{
			"May overlap",
			new string[6] { "Posible cruce", "Pode sobrepor", "Risque de chevauchement", "Überlappung möglich", "重なる可能性あり", "可能重叠" }
		},
		{
			"Pending",
			new string[6] { "Pendiente", "Pendente", "En attente", "Ausstehend", "未適用", "待应用" }
		},
		{
			"Labels",
			new string[6] { "Etiquetas", "Rótulos", "Libellés", "Beschriftungen", "ラベル", "标签" }
		},
		{
			"WEATHER FIX",
			new string[6] { "FIJAR EL CLIMA", "FIXAR CLIMA", "MÉTÉO FIXE", "WETTER FIXIEREN", "天候を固定", "固定天气" }
		},
		{
			"No Traffic",
			new string[6] { "Sin tráfico", "Sem trânsito", "Sans circulation", "Ohne Verkehr", "一般車なし", "关闭交通车辆" }
		},
		{
			"QUIET BOOT",
			new string[6] { "INICIO SILENCIOSO", "INÍCIO SILENCIOSO", "DÉMARRAGE SILENCIEUX", "LEISER START", "静かな起動", "静音启动" }
		},
		{
			"SKIP FESTIVAL CLIPS",
			new string[6] { "OMITIR VIDEOS DEL FESTIVAL", "PULAR VÍDEOS DO FESTIVAL", "PASSER LES VIDÉOS DU FESTIVAL", "FESTIVALCLIPS ÜBERSPRINGEN", "フェスティバル映像をスキップ", "跳过嘉年华短片" }
		},
		{
			"QUICK WHEELSPINS",
			new string[6] { "SORTEOS RÁPIDOS", "SORTEIOS RÁPIDOS", "TIRAGES RAPIDES", "SCHNELLE WHEELSPINS", "高速ホイールスピン", "快速抽奖" }
		},
		{
			"MENU VIDEO",
			new string[6] { "VIDEO DEL MENÚ", "VÍDEO DO MENU", "VIDÉO DU MENU", "MENÜVIDEO", "メニュー映像", "菜单视频" }
		},
		{
			"LOADING VIDEOS",
			new string[6] { "VIDEOS DE CARGA", "VÍDEOS DE CARREGAMENTO", "VIDÉOS DE CHARGEMENT", "LADEVIDEOS", "ロード映像", "加载视频" }
		},
		{
			"LOADING LOGO",
			new string[6] { "LOGO DE CARGA", "LOGO DE CARREGAMENTO", "LOGO DE CHARGEMENT", "LADELOGO", "ロードロゴ", "加载标志" }
		},
		{
			"SPLASH SCREENS",
			new string[6] { "PANTALLAS DE INICIO", "TELAS DE ABERTURA", "ÉCRANS DE DÉMARRAGE", "STARTBILDER", "起動画面", "启动画面" }
		},
		{
			"mod.splash",
			new string[6] { "Usa las imágenes del club o elige una para cada tamaño. Desmarca para restaurar las originales.", "Use as imagens do clube ou escolha uma para cada tamanho. Desmarque para restaurar as originais.", "Utilisez les images du club ou choisissez les vôtres. Décochez pour rétablir les originaux.", "Nutze die Clubbilder oder wähle eigene Bilder. Häkchen entfernen, um die Originale wiederherzustellen.", "クラブ画像または各サイズの好きな画像を選択します。チェックを外すと元に戻ります。", "使用俱乐部图片或为两种尺寸分别选择图片。取消勾选可恢复原图。" }
		},
		{
			"Launch image",
			new string[6] { "Imagen de inicio", "Imagem de abertura", "Image de démarrage", "Startbild", "起動時の画像", "启动图片" }
		},
		{
			"Window image",
			new string[6] { "Imagen de ventana", "Imagem da janela", "Image de la fenêtre", "Fensterbild", "ウィンドウ画像", "窗口图片" }
		},
		{
			"Club image",
			new string[6] { "Imagen del club", "Imagem do clube", "Image du club", "Clubbild", "クラブ画像", "俱乐部图片" }
		},
		{
			"Custom",
			new string[6] { "Personalizada", "Personalizada", "Personnalisée", "Eigenes Bild", "カスタム", "自定义" }
		},
		{
			"Browse…",
			new string[6] { "Examinar…", "Procurar…", "Parcourir…", "Durchsuchen…", "参照…", "浏览…" }
		},
		{
			"Use club image",
			new string[6] { "Usar la del club", "Usar a do clube", "Image du club", "Clubbild nutzen", "クラブ画像に戻す", "使用俱乐部图片" }
		},
		{
			"Open folder",
			new string[6] { "Abrir carpeta", "Abrir pasta", "Ouvrir le dossier", "Ordner öffnen", "フォルダーを開く", "打开文件夹" }
		},
		{
			"Choose image",
			new string[6] { "Elegir imagen", "Escolher imagem", "Choisir une image", "Bild auswählen", "画像を選択", "选择图片" }
		},
		{
			"Check image",
			new string[6] { "Revisar imagen", "Verificar imagem", "Vérifier l’image", "Bild prüfen", "画像を確認", "检查图片" }
		},
		{
			"Choose the image again.",
			new string[6] { "Vuelve a elegir la imagen.", "Escolha a imagem novamente.", "Choisissez à nouveau l’image.", "Bild erneut auswählen.", "画像を選択し直してください。", "请重新选择图片。" }
		},
		{
			"Choose a PNG, JPG or BMP up to 24 MB.",
			new string[6] { "Elige un PNG, JPG o BMP de hasta 24 MB.", "Escolha um PNG, JPG ou BMP de até 24 MB.", "Choisissez un PNG, JPG ou BMP de 24 Mo maximum.", "PNG, JPG oder BMP bis 24 MB auswählen.", "24 MB 以下の PNG、JPG、BMP を選択してください。", "请选择不超过 24 MB 的 PNG、JPG 或 BMP 图片。" }
		},
		{
			"Required size is {0} pixels.",
			new string[6] { "Se requieren {0} píxeles.", "Tamanho necessário de {0} pixels.", "Taille requise de {0} pixels.", "Erforderliche Größe von {0} Pixeln.", "{0} ピクセルの画像が必要です。", "图片尺寸须为 {0} 像素。" }
		},
		{
			"Use the exact sizes above. VHO saves a local copy and converts each image for the game.",
			new string[6] { "Respeta las medidas indicadas. VHO guarda una copia local y la convierte para el juego.", "Use as dimensões indicadas. O VHO salva uma cópia local e a converte para o jogo.", "Respectez les dimensions indiquées. VHO enregistre une copie locale et la convertit pour le jeu.", "Nutze die angegebenen Maße. VHO speichert eine lokale Kopie und konvertiert sie für das Spiel.", "上記のサイズを使用してください。VHO は画像をローカルにコピーし、ゲーム用に変換します。", "请使用上方标明的尺寸。VHO 会保存本地副本并转换成游戏所需格式。" }
		},
		{
			"Preview saved. Select Splash Screens and press APPLY to use it.",
			new string[6] { "Vista previa guardada. Marca Pantallas de inicio y pulsa APLICAR.", "Prévia salva. Marque Telas de abertura e pressione APLICAR.", "Aperçu enregistré. Cochez Écrans de démarrage et cliquez sur APPLIQUER.", "Vorschau gespeichert. Startbilder auswählen und ANWENDEN drücken.", "プレビューを保存しました。起動画面にチェックを入れ、適用してください。", "预览已保存。请勾选启动画面并点击应用。" }
		},
		{
			"Check the saved image in the splash folder.",
			new string[6] { "Revisa la copia guardada.", "Verifique a imagem salva.", "Vérifiez la copie enregistrée.", "Gespeicherte Kopie prüfen.", "保存された画像を確認してください。", "请检查已保存的图片。" }
		},
		{
			"Check the original backup.",
			new string[6] { "Revisa la copia de seguridad original.", "Verifique o backup original.", "Vérifiez la sauvegarde d’origine.", "Originalsicherung prüfen.", "元のバックアップを確認してください。", "请检查原始备份。" }
		},
		{
			"GARAGE MENUS",
			new string[6] { "MENÚS DEL GARAJE", "MENUS DA GARAGEM", "MENUS DU GARAGE", "GARAGENMENÜS", "ガレージメニュー", "车库菜单" }
		},
		{
			"Upgrades & tuning",
			new string[6] { "MEJORAS Y AJUSTES EN L", "MELHORIAS E AJUSTES EM L", "AMÉLIORATIONS ET RÉGLAGES EN L", "UPGRADES UND TUNING IN L-FORM", "L字型アップグレードとチューニング", "L 形升级和调校" }
		},
		{
			"ACTIVITY",
			new string[6] { "ACTIVIDAD", "ATIVIDADE", "ACTIVITÉ", "AKTIVITÄT", "操作ログ", "操作记录" }
		},
		{
			"What’s new",
			new string[6] { "Novedades", "Novidades", "Nouveautés", "Neuigkeiten", "更新内容", "更新内容" }
		},
		{
			"Changes applied",
			new string[6] { "Cambios aplicados", "Alterações aplicadas", "Modifications appliquées", "Änderungen angewendet", "変更を適用しました", "更改已应用" }
		},
		{
			"Save and close",
			new string[6] { "Guardar y cerrar", "Salvar e fechar", "Enregistrer et fermer", "Speichern und schließen", "保存して閉じる", "保存并关闭" }
		},
		{
			"Save and keep working",
			new string[6] { "Guardar y seguir editando", "Salvar e continuar editando", "Enregistrer et continuer", "Speichern und weiterarbeiten", "保存して作業を続ける", "保存并继续编辑" }
		},
		{
			"Save and launch FH6 (as normal user)",
			new string[6] { "Guardar e iniciar FH6 (usuario estándar)", "Salvar e abrir FH6 (usuário padrão)", "Enregistrer et lancer FH6 (utilisateur standard)", "Speichern und FH6 starten (Standardbenutzer)", "保存して一般ユーザーとして FH6 を起動", "保存并以普通用户身份启动 FH6" }
		},
		{
			"Unchecked mods are removed.",
			new string[6] { "Se quitan los mods sin marcar.", "Mods desmarcados serão removidos.", "Les mods décochés seront retirés.", "Nicht gewählte Mods werden entfernt.", "未選択の MOD は削除されます。", "将移除未勾选的模组。" }
		},
		{
			"Close FH6 before applying changes.",
			new string[6] { "Cierra FH6 antes de aplicar cambios.", "Feche o FH6 antes de aplicar as mudanças.", "Fermez FH6 avant d’appliquer les changements.", "Schließe FH6 vor dem Anwenden.", "変更を適用する前に FH6 を閉じます。", "请先关闭 FH6，再应用更改。" }
		},
		{
			"Checking game and backups",
			new string[6] { "Comprobando el juego y las copias", "Verificando jogo e backups", "Vérification du jeu et des sauvegardes", "Spiel und Sicherungen prüfen", "ゲームとバックアップを確認中", "正在检查游戏和备份" }
		},
		{
			"Checking map files",
			new string[6] { "Comprobando los mapas", "Verificando mapas", "Vérification des cartes", "Kartendateien prüfen", "マップを確認中", "正在检查地图" }
		},
		{
			"Verifying installed files",
			new string[6] { "Verificando archivos instalados", "Verificando arquivos instalados", "Vérification des fichiers installés", "Installierte Dateien prüfen", "インストール済みファイルを確認中", "正在验证已安装文件" }
		},
		{
			"FH6 is already running.",
			new string[6] { "FH6 ya está abierto.", "O FH6 já está aberto.", "FH6 est déjà ouvert.", "FH6 läuft bereits.", "FH6 はすでに起動しています。", "FH6 已在运行。" }
		},
		{
			"Launch failed. Open FH6 from the Xbox app.",
			new string[6] { "No se pudo iniciar. Abre FH6 desde la app Xbox.", "Falha ao iniciar. Abra o FH6 pelo aplicativo Xbox.", "Échec du lancement. Ouvrez FH6 dans l’application Xbox.", "Start fehlgeschlagen. FH6 in der Xbox-App öffnen.", "起動できませんでした。Xbox アプリから FH6 を開いてください。", "启动失败。请从 Xbox 应用启动 FH6。" }
		},
		{
			"EXPERIMENTAL",
			new string[6] { "EXPERIMENTAL", "EXPERIMENTAL", "EXPÉRIMENTAL", "EXPERIMENTELL", "実験", "实验" }
		},
		{
			"PAUSE MENU",
			new string[6] { "MENÚ DE PAUSA", "MENU DE PAUSA", "MENU PAUSE", "PAUSENMENÜ", "ポーズメニュー", "暂停菜单" }
		},
		{
			"Tree menu",
			new string[6] { "Menú en árbol", "Menu em árvore", "Menu en arbre", "Baummenü", "リスト型ポーズ", "列表暂停" }
		},
		{
			"Tree menu + Flyby",
			new string[6] { "Menú en árbol + Flyby", "Menu em árvore + Flyby", "Menu en arbre + Flyby", "Baummenü + Flyby", "ツリーメニュー + Flyby", "树状菜单 + Flyby" }
		},
		{
			"Pause vignette",
			new string[6] { "Viñeta de pausa", "Vinheta de pausa", "Vignette en pause", "Pause-Vignette", "ポーズ時の周辺減光", "暂停暗角" }
		},
		{
			"mod.shade",
			new string[6] { "Oscurece los bordes al pausar.", "Escurece as bordas ao pausar.", "Assombrit les bords du menu de pause.", "Dunkelt beim Pausieren die Ränder ab.", "ポーズ画面の周辺を暗くします。", "暂停时调暗画面边缘。" }
		},
		{
			"mod.left4",
			new string[6] { "Categorías a la izquierda y opciones a la derecha. Cámara normal.", "Categorias à esquerda e opções à direita. Câmera padrão.", "Catégories à gauche et options à droite. Caméra standard.", "Kategorien links, Optionen rechts. Standardkamera.", "左にカテゴリー、右に項目。通常のカメラ。", "左侧为分类，右侧为选项。使用默认镜头。" }
		},
		{
			"mod.pause4",
			new string[6] { "Menú superior con la cámara de FH6.", "Menu no topo com a câmera do FH6.", "Menu en haut avec la caméra FH6.", "Menü oben mit FH6-Kamera.", "上部メニューと FH6 のカメラ。", "顶部菜单，使用 FH6 视角。" }
		},
		{
			"mod.fly4",
			new string[6] { "El mismo menú con barrido de cámara en las pausas compatibles.", "O mesmo menu com movimento de câmera nas pausas compatíveis.", "Même menu avec un lent panoramique dans les scènes de pause compatibles.", "Gleiches Menü mit Kameraschwenk in unterstützten Pausenszenen.", "同じメニューで、対応するポーズ画面ではカメラがゆっくり移動します。", "相同的菜单，在支持的暂停场景中镜头会缓慢移动。" }
		},
		{
			"Add layer and text controls to the editor. Turning this off resets both.",
			new string[6] { "Añade capas y texto al editor. Al desactivar se restablecen ambos.", "Adicione camadas e texto ao editor. Desativar redefine ambos.", "Ajoute les calques et le texte à l’éditeur. Désactiver réinitialise les deux.", "Fügt Ebenen und Text hinzu. Ausschalten setzt beides zurück.", "レイヤーと文字の調整を追加します。オフにすると両方がリセットされます。", "在编辑器中添加图层和文本控件。关闭后将重置两者。" }
		},
		{
			"mod.afterhours",
			new string[6] { "Piezas más grandes y ajustes en los bordes para ver el coche.", "Peças maiores e ajustes nas bordas para ver o carro.", "Agrandit les pièces et déplace les réglages vers les bords pour dégager la vue sur la voiture.", "Größere Teilesymbole und Regler am Rand lassen den Blick aufs Auto frei.", "パーツを拡大し、調整項目を画面端に寄せて車を見やすくします。", "放大零件图标，将调校选项移至屏幕边缘，让车辆清晰可见。" }
		},
		{
			"mod.huda",
			new string[6] { "Elige el mapa y coloca indicadores, radar y puntos. Incluye mapas detallados de Daikoku e Ito.", "Escolha o mapa e posicione os medidores, radar e pontos. Inclui mapas detalhados de Daikoku e Ito.", "Choisissez la carte et placez les compteurs, le radar et le score. Cartes détaillées de Daikoku et Ito incluses.", "Wähle die Karte und platziere Anzeigen, Radar und Punkte. Mit Detailkarten von Daikoku und Ito.", "マップを選び、メーター、レーダー、スコアを配置できます。大黒と伊東の詳細地図付き。", "选择地图并调整仪表、雷达和分数的位置。含大黑和伊东详细地图。" }
		},
		{
			"mod.weather",
			new string[6] { "Intenta mantener el clima del modo Foto. Puede restablecerse al salir.", "Tenta manter o clima do modo Foto. Ele pode mudar ao sair.", "Tente de conserver la météo du mode Photo. Elle peut changer en quittant ce mode.", "Versucht, das Wetter aus dem Fotomodus zu behalten. Es kann beim Verlassen zurückgesetzt werden.", "フォトモードの天候を維持します。終了時に元に戻る場合があります。", "尝试保留拍照模式的天气。退出时天气可能会重置。" }
		},
		{
			"warn.weather",
			new string[6] { "ATENCIÓN. Una vez cambiado el clima en el modo Foto, no vuelvas al valor predeterminado. El juego podría cerrarse de forma inesperada.", "ATENÇÃO. Após mudar o clima no modo Foto, não volte à opção padrão. Isso pode fechar o jogo inesperadamente.", "ATTENTION. Après avoir changé la météo en mode Photo, ne rétablissez pas la valeur par défaut. Le jeu risque de planter.", "ACHTUNG. Nach einer Wetteränderung im Fotomodus nicht auf Standard zurückstellen. Das Spiel kann sonst abstürzen.", "注意\u3000フォトモードで天候を変更した後は、既定値に戻さないでください。ゲームがクラッシュすることがあります。", "注意\u3000更改拍照模式的天气后，请勿调回默认值，否则游戏可能崩溃。" }
		},
		{
			"mod.drivatars",
			new string[6] { "Quita los Drivatars y el tráfico en conducción libre. También elimina el tráfico en carreras callejeras. La parte de tráfico sigue en pruebas.", "Remove Drivatars e trânsito do modo livre. As corridas de rua também ficam sem trânsito. A remoção do trânsito ainda está em teste.", "Retire les Drivatars et la circulation en exploration libre, ainsi que le trafic en course de rue. Suppression du trafic encore en test.", "Entfernt Drivatare und Verkehr in der freien Fahrt sowie Verkehr in Straßenrennen. Die Verkehrsfunktion ist noch im Test.", "フリー走行のDrivatarと一般車、ストリートレースの一般車を非表示にします。一般車の機能はテスト中です。", "移除自由漫游中的 Drivatar 和交通车辆。街头赛也会移除交通车辆。交通部分仍在测试。" }
		},
		{
			"mod.skipclips",
			new string[6] { "Omite los videos del festival y los descubrimientos, como Inicio silencioso hace con el logo.", "Pula os vídeos do festival e de descobertas, como o Início silencioso faz com o logotipo.", "Passe les vidéos du festival et de découverte, comme le démarrage silencieux pour le logo.", "Überspringt Festival- und Entdeckungsclips wie beim leisen Start das Logo.", "起動ロゴと同様に、フェスティバルと発見時の映像をスキップ。", "跳过嘉年华和发现短片，效果类似“静音启动”跳过标志视频。" }
		},
		{
			"mod.wheelspin",
			new string[6] { "Muestra el resultado del sorteo de inmediato. Los premios no cambian.", "Mostra o resultado do sorteio na hora. Os prêmios continuam iguais.", "Affiche immédiatement le résultat du tirage. Les prix restent identiques.", "Zeigt das Wheelspin-Ergebnis sofort an. Die Gewinne bleiben gleich.", "抽選の演出を省き、ホイールスピンの結果をすぐに表示。賞品は変わりません。", "立即显示抽奖结果，奖品保持不变。" }
		},
		{
			"mod.startvideo",
			new string[6] { "Video de bienvenida del club en la pantalla de inicio. Aprox. 790 MB.", "Vídeo de boas-vindas do clube na tela inicial. Cerca de 790 MB.", "Vidéo d’accueil du club sur l’écran de démarrage. Environ 790 Mo.", "Begrüßungsvideo des Clubs auf dem Startbildschirm. Etwa 790 MB.", "スタート画面にクラブのウェルカム映像を表示。約790 MB。", "在开始画面播放俱乐部欢迎视频。约 790 MB。" }
		},
		{
			"mod.loadvideo",
			new string[6] { "Video de carga del club con consejos en lugar de la presentación. Aprox. 790 MB.", "Vídeo do clube com dicas durante o carregamento no lugar da apresentação. Cerca de 790 MB.", "Vidéo du club avec conseils à la place du diaporama de chargement. Environ 790 Mo.", "Clubvideo mit Tipps anstelle der Diashow beim Laden. Etwa 790 MB.", "ロード中のスライドショーをヒント付きのクラブ映像に変更。約790 MB。", "用带提示的俱乐部加载视频替换幻灯片。约 790 MB。" }
		},
		{
			"no minimap",
			new string[6] { "sin minimapa", "sem minimapa", "sans mini-carte", "keine Minikarte", "ミニマップなし", "无小地图" }
		},
		{
			"clear map",
			new string[6] { "mapa transparente", "mapa transparente", "carte transparente", "transparente Karte", "透明マップ", "透明地图" }
		},
		{
			"miniature map",
			new string[6] { "mapa miniatura", "mapa em miniatura", "carte miniature", "Miniaturkarte", "小型マップ", "迷你地图" }
		},
		{
			"map",
			new string[6] { "mapa", "mapa", "carte", "Karte", "マップ", "地图" }
		},
		{
			"map icons",
			new string[6] { "iconos de mapa", "ícones do mapa", "icônes de carte", "Kartensymbole", "マップアイコン", "地图图标" }
		},
		{
			"convoy",
			new string[6] { "convoy", "comboio", "convoi", "Kolonne", "コンボイ", "车队" }
		},
		{
			"radar",
			new string[6] { "radar", "radar", "radar", "Radar", "レーダー", "雷达" }
		},
		{
			"join card",
			new string[6] { "aviso de unión", "aviso de entrada", "carte d’arrivée", "Beitrittskarte", "参加カード", "加入提示" }
		},
		{
			"speedo",
			new string[6] { "velocímetro", "velocímetro", "compteur", "Tacho", "速度計", "速度表" }
		},
		{
			"skill feed",
			new string[6] { "habilidades", "habilidades", "prouesses", "Fähigkeiten", "スキル表示", "技术提示" }
		},
		{
			"name tags",
			new string[6] { "nombres", "nomes", "noms", "Namen", "名前", "玩家名称" }
		},
		{
			"telemetry",
			new string[6] { "telemetría", "telemetria", "télémétrie", "Telemetrie", "テレメトリ", "遥测" }
		},
		{
			"menu music",
			new string[6] { "música del menú", "música do menu", "musique du menu", "Menümusik", "メニュー音楽", "菜单音乐" }
		},
		{
			"splash",
			new string[6] { "imágenes de inicio", "telas de abertura", "écrans de démarrage", "Startbilder", "起動画像", "启动画面" }
		},
		{
			"map picture",
			new string[6] { "imagen de mapa", "imagem do mapa", "image de carte", "Kartenbild", "マップ画像", "地图图片" }
		},
		{
			"map art",
			new string[6] { "gráficos del mapa", "arte do mapa", "graphismes de carte", "Kartengrafik", "マップ素材", "地图素材" }
		},
		{
			"no blur",
			new string[6] { "sin desenfoque", "sem desfoque", "sans flou", "ohne Unschärfe", "ブラーなし", "无模糊" }
		},
		{
			"quick animations",
			new string[6] { "animaciones rápidas", "animações rápidas", "animations rapides", "schnelle Animationen", "高速アニメーション", "快速动画" }
		},
		{
			"videos",
			new string[6] { "videos", "vídeos", "vidéos", "Videos", "動画", "视频" }
		},
		{
			"GAME FOLDER",
			new string[6] { "CARPETA DEL JUEGO", "PASTA DO JOGO", "DOSSIER DU JEU", "SPIELORDNER", "ゲームフォルダー", "游戏文件夹" }
		},
		{
			"Pick the game folder...",
			new string[6] { "Elegir carpeta del juego…", "Escolher pasta do jogo…", "Choisir le dossier du jeu…", "Spielordner wählen…", "ゲームフォルダーを選択…", "选择游戏文件夹…" }
		},
		{
			"Select forzahorizon6.exe or gamelaunchhelper.exe in the Content folder.",
			new string[6] { "Solo si no se detecta el juego. Abre su carpeta Content y elige forzahorizon6.exe o gamelaunchhelper.exe.", "Se o jogo não for encontrado, abra a pasta Content e selecione forzahorizon6.exe ou gamelaunchhelper.exe.", "Si le jeu est introuvable, ouvrez son dossier Content et choisissez forzahorizon6.exe ou gamelaunchhelper.exe.", "Nur bei fehlender Erkennung. Im Ordner Content des Spiels forzahorizon6.exe oder gamelaunchhelper.exe wählen.", "自動検出できない場合は、ゲームの Content フォルダーから forzahorizon6.exe または gamelaunchhelper.exe を選択。", "仅在无法自动找到游戏时使用。打开游戏的 Content 文件夹，选择 forzahorizon6.exe 或 gamelaunchhelper.exe。" }
		},
		{
			"SCREEN SHAPE",
			new string[6] { "FORMATO DE PANTALLA", "FORMATO DA TELA", "FORMAT DE L’ÉCRAN", "BILDFORMAT", "画面比率", "屏幕比例" }
		},
		{
			"The compass, telemetry and My Cars header fit your main display.",
			new string[6] { "Se detecta en el monitor principal. La telemetría, la cabecera del selector de autos y la brújula se adaptan a él.", "Detectado no monitor principal. A telemetria, o cabeçalho da seleção de carros e a bússola se ajustam a ele.", "Détecté sur l’écran principal. La télémétrie, l’en-tête de sélection des voitures et la boussole s’y adaptent.", "Vom Hauptmonitor erkannt. Telemetrie, Kopfzeile der Fahrzeugauswahl und Kompass werden daran angepasst.", "メインモニターから取得し、テレメトリ、車の選択画面の見出し、コンパスを合わせます。", "读取主显示器比例，自动调整遥测页面、选车界面标题和指南针。" }
		},
		{
			"Remove installed mods",
			new string[6] { "Quitar mods instalados", "Remover mods instalados", "Désinstaller les mods", "Installierte Mods entfernen", "導入済みの Mod を削除", "移除已安装的模组" }
		},
		{
			"Restores available backups and keeps files changed since installation.",
			new string[6] { "Elimina los archivos que aún coinciden con el registro de instalación y restaura las copias disponibles. Los archivos modificados pueden permanecer. Guarda juntos el archivo de estado y las copias.", "Remove arquivos que ainda correspondem ao registro e restaura os backups disponíveis. Arquivos alterados podem permanecer. Mantenha o arquivo de estado junto com os backups.", "Retire les fichiers correspondant encore au registre d’installation et restaure les sauvegardes disponibles. Les fichiers modifiés peuvent rester. Gardez le fichier d’état et les sauvegardes ensemble.", "Entfernt erfasste Dateien, die noch dem Installationsprotokoll entsprechen, und stellt verfügbare Sicherungen wieder her. Geänderte Dateien können verbleiben. Statusdatei und Sicherungen zusammen aufbewahren.", "導入記録と一致するファイルを削除し、使用可能なバックアップを復元します。変更済みのファイルは残る場合があります。状態ファイルとバックアップは一緒に保管してください。", "移除仍与安装记录一致的文件并恢复可用备份。已修改的文件可能保留。请将状态文件和备份保存在一起。" }
		},
		{
			"HUD EXTRAS",
			new string[6] { "EXTRAS DEL HUD", "EXTRAS DO HUD", "EXTRAS DU HUD", "HUD-EXTRAS", "HUD の追加機能", "HUD 附加功能" }
		},
		{
			"The HUD also changes menus, night lighting and start music. Keep the installer with its backups and install record.",
			new string[6] { "El HUD cambia los menús, la luz nocturna y la música inicial. Conserva el archivo de estado y las copias con VHO.", "O HUD altera menus, luz noturna e música inicial. Guarde o arquivo de estado e os backups com o VHO.", "Le HUD modifie les menus, l’éclairage de nuit et la musique de démarrage. Gardez le fichier d’état et les sauvegardes avec VHO.", "Das HUD ändert auch Menüs, Nachtlicht und Startmusik. Behalte Statusdatei und Sicherungen bei VHO.", "HUD はメニュー、夜間照明、起動音楽も変更します。状態ファイルとバックアップは VHO と一緒に保管してください。", "HUD 也会更改菜单、夜间照明和启动音乐。请将状态文件和备份与 VHO 保存在一起。" }
		},
		{
			"Not found yet.",
			new string[6] { "Aún no detectado.", "Ainda não encontrado.", "Pas encore détecté.", "Noch nicht gefunden.", "未検出", "尚未找到。" }
		},
		{
			"This monitor: {0}",
			new string[6] { "Este monitor: {0}", "Este monitor: {0}", "Cet écran : {0}", "Dieser Monitor: {0}", "このモニター\u3000{0}", "当前显示器：{0}" }
		},
		{
			"Widescreen 16:9 (like 1920x1080 or 2560x1440)",
			new string[6] { "Panorámico 16:9 (1920×1080 o 2560×1440)", "Tela ampla 16:9 (1920×1080 ou 2560×1440)", "Écran large 16:9 (1920×1080 ou 2560×1440)", "Breitbild 16:9 (1920×1080 oder 2560×1440)", "ワイド 16:9（1920×1080、2560×1440 など）", "宽屏 16:9（如 1920×1080 或 2560×1440）" }
		},
		{
			"16:10 (like 1920x1200)",
			new string[6] { "16:10 (1920×1200)", "16:10 (1920×1200)", "16:10 (1920×1200)", "16:10 (1920×1200)", "16:10（1920×1200 など）", "16:10（如 1920×1200）" }
		},
		{
			"Ultrawide 21:9 (like 3440x1440 or 3840x1600)",
			new string[6] { "Ultrapanorámico 21:9 (3440×1440 o 3840×1600)", "Ultrawide 21:9 (3440×1440 ou 3840×1600)", "Ultra-large 21:9 (3440×1440 ou 3840×1600)", "Ultrabreit 21:9 (3440×1440 oder 3840×1600)", "ウルトラワイド 21:9（3440×1440、3840×1600 など）", "超宽屏 21:9（如 3440×1440 或 3840×1600）" }
		},
		{
			"Super ultrawide 32:9 (like 5120x1440)",
			new string[6] { "Superpanorámico 32:9 (5120×1440)", "Super ultrawide 32:9 (5120×1440)", "Super ultra-large 32:9 (5120×1440)", "Super-Ultrabreit 32:9 (5120×1440)", "スーパーウルトラワイド 32:9（5120×1440 など）", "超宽屏 32:9（如 5120×1440）" }
		},
		{
			"4:3 (like 1600x1200)",
			new string[6] { "4:3 (1600×1200)", "4:3 (1600×1200)", "4:3 (1600×1200)", "4:3 (1600×1200)", "4:3（1600×1200 など）", "4:3（如 1600×1200）" }
		},
		{
			"Width {0}x the height",
			new string[6] { "Ancho {0} veces el alto", "Largura {0} vezes a altura", "Largeur égale à {0} fois la hauteur", "Breite entspricht dem {0}-Fachen der Höhe", "幅は高さの {0} 倍", "宽度为高度的 {0} 倍" }
		},
		{
			"Forza Horizon 6 wasn't found. Open TOOLS and pick the game folder.",
			new string[6] { "No se encontró Forza Horizon 6. Abre HERRAMIENTAS y elige la carpeta del juego.", "Forza Horizon 6 não encontrado. Abra FERRAMENTAS e selecione a pasta do jogo.", "Forza Horizon 6 introuvable. Ouvrez OUTILS et choisissez le dossier du jeu.", "Forza Horizon 6 nicht gefunden. Unter TOOLS den Spielordner wählen.", "Forza Horizon 6 が見つかりません。「ツール」でゲームフォルダーを選択してください。", "未找到 Forza Horizon 6。请打开“工具”并选择游戏文件夹。" }
		},
		{
			"Forza Horizon 6 wasn't found. Pick the game folder first.",
			new string[6] { "No se encontró Forza Horizon 6. Elige la carpeta del juego.", "Forza Horizon 6 não encontrado. Selecione a pasta do jogo.", "Forza Horizon 6 introuvable. Choisissez le dossier du jeu.", "Forza Horizon 6 nicht gefunden. Zuerst Spielordner wählen.", "Forza Horizon 6 が見つかりません。ゲームフォルダーを選択してください。", "未找到 Forza Horizon 6。请先选择游戏文件夹。" }
		},
		{
			"Close Forza Horizon 6 first.",
			new string[6] { "Cierra Forza Horizon 6 antes de continuar.", "Feche o Forza Horizon 6 primeiro.", "Fermez d’abord Forza Horizon 6.", "Zuerst Forza Horizon 6 schließen.", "先に Forza Horizon 6 を閉じてください。", "请先关闭 Forza Horizon 6。" }
		},
		{
			"Find the game: forzahorizon6.exe or gamelaunchhelper.exe (in its Content folder)",
			new string[6] { "Elige forzahorizon6.exe o gamelaunchhelper.exe en Content", "Escolha forzahorizon6.exe ou gamelaunchhelper.exe em Content", "Dans Content, choisissez forzahorizon6.exe ou gamelaunchhelper.exe", "In Content forzahorizon6.exe oder gamelaunchhelper.exe wählen", "Content から forzahorizon6.exe または gamelaunchhelper.exe を選択", "在 Content 中选择 forzahorizon6.exe 或 gamelaunchhelper.exe" }
		},
		{
			"All files",
			new string[6] { "Todos los archivos", "Todos os arquivos", "Tous les fichiers", "Alle Dateien", "すべてのファイル", "所有文件" }
		},
		{
			"That copy is in WindowsApps, which Windows locks. In the Xbox app, move the game to another folder (game > Manage > Files > Move), then pick it there.",
			new string[6] { "Windows bloquea WindowsApps. En Xbox, mueve el juego a otra carpeta (juego > Administrar > Archivos > Mover) y elígelo allí.", "O Windows bloqueia a pasta WindowsApps. No aplicativo Xbox, mova o jogo para outra pasta (jogo > Gerenciar > Arquivos > Mover) e selecione-o lá.", "Windows verrouille WindowsApps. Dans l’application Xbox, déplacez le jeu (jeu > Gérer > Fichiers > Déplacer) et sélectionnez-le dans son nouveau dossier.", "Windows sperrt WindowsApps. Spiel in der Xbox-App verschieben (Spiel > Verwalten > Dateien > Verschieben) und dort erneut auswählen.", "WindowsApps はロックされています。Xbox アプリでゲームを別のフォルダーに移動し（ゲーム > 管理 > ファイル > 移動）、そこで選択してください。", "Windows 会锁定 WindowsApps。请在 Xbox 应用中移动游戏（游戏 > 管理 > 文件 > 移动），再从新文件夹中选择。" }
		},
		{
			"No forzahorizon6.exe in or above that folder. Open the game's Content folder and pick forzahorizon6.exe.",
			new string[6] { "No se encontró forzahorizon6.exe en esta carpeta ni en las superiores. Abre Content y elige forzahorizon6.exe.", "forzahorizon6.exe não encontrado nessa pasta nem nas superiores. Abra Content e selecione forzahorizon6.exe.", "forzahorizon6.exe introuvable dans ce dossier ou ses parents. Ouvrez Content et sélectionnez forzahorizon6.exe.", "forzahorizon6.exe fehlt hier und in den übergeordneten Ordnern. In Content forzahorizon6.exe wählen.", "このフォルダーと親フォルダーに forzahorizon6.exe がありません。Content を開いて forzahorizon6.exe を選択してください。", "当前及上级文件夹中均未找到 forzahorizon6.exe。请打开 Content 文件夹并选择 forzahorizon6.exe。" }
		},
		{
			"Game found: {0}",
			new string[6] { "Juego encontrado: {0}", "Jogo encontrado: {0}", "Jeu trouvé : {0}", "Spiel gefunden: {0}", "ゲームを検出\u3000{0}", "找到游戏：{0}" }
		},
		{
			"Missing original backup. Keep the installer with its state and backups. Check {0}",
			new string[6] { "Falta una copia original. Conserva juntos el instalador, estado y copias. Revisa {0}", "Backup original ausente. Mantenha o instalador, estado e backups juntos. Verifique {0}", "Sauvegarde d’origine manquante. Gardez l’installateur avec son état et ses sauvegardes. Vérifiez {0}", "Originalsicherung fehlt. Installer, Status und Sicherungen zusammen aufbewahren. Prüfen Sie {0}", "元のバックアップがありません。インストーラー、状態ファイル、バックアップを一緒に保管してください。要確認\u3000{0}", "缺少原始备份。请将安装器、状态文件和备份保存在一起。请检查 {0}" }
		},
		{
			"Check the existing VML-Lite backup for {0}",
			new string[6] { "Revisa la copia existente de VML-Lite para {0}", "Confira o backup existente do VML-Lite de {0}", "Vérifiez la sauvegarde VML-Lite actuelle pour {0}", "Vorhandene VML-Lite-Sicherung prüfen für {0}", "既存のVML-Liteバックアップを確認してください\u3000{0}", "检查现有的 VML-Lite 备份：{0}" }
		},
		{
			"A previous custom profile would replace the original map. Review the map backup first.",
			new string[6] { "Un perfil anterior reemplazaría el mapa original. Revisa primero la copia del mapa.", "Um perfil anterior substituiria o mapa original. Confira o backup do mapa primeiro.", "Un ancien profil remplacerait la carte d’origine. Vérifiez d’abord sa sauvegarde.", "Ein früheres Profil würde die Originalkarte ersetzen. Zuerst die Kartensicherung prüfen.", "以前の設定で元のマップが置き換わります。先にマップのバックアップを確認してください。", "以前的自定义配置会替换原始地图。请先检查地图备份。" }
		},
		{
			"Unknown map option.",
			new string[6] { "Opción de mapa desconocida.", "Opção de mapa desconhecida.", "Option de carte inconnue.", "Unbekannte Kartenoption.", "不明なマップ設定です。", "未知的地图选项。" }
		},
		{
			"Missing HUD map resource.",
			new string[6] { "Falta un recurso del mapa del HUD.", "Falta um recurso do mapa do HUD.", "Ressource de carte HUD manquante.", "HUD-Kartenressource fehlt.", "HUDマップのリソースがありません。", "缺少 HUD 地图资源。" }
		},
		{
			"The game's map files weren't found: {0}",
			new string[6] { "No se encontraron los archivos del mapa: {0}", "Arquivos do mapa não encontrados: {0}", "Fichiers de carte introuvables : {0}", "Kartendateien fehlen: {0}", "マップファイルが見つかりません\u3000{0}", "未找到地图文件：{0}" }
		},
		{
			"Map tile missing in the game files: {0}",
			new string[6] { "Falta un bloque del mapa: {0}", "Falta um bloco do mapa: {0}", "Tuile de carte manquante : {0}", "Kartenkachel fehlt: {0}", "マップタイルがありません\u3000{0}", "缺少地图图块：{0}" }
		},
		{
			"Not a plain map tile: {0}",
			new string[6] { "Bloque de mapa no estándar: {0}", "Bloco de mapa fora do padrão: {0}", "Tuile de carte non standard : {0}", "Unerwartetes Kartenkachelformat: {0}", "標準形式ではないマップタイル\u3000{0}", "地图图块格式异常：{0}" }
		},
		{
			"Screen fix: unexpected file {0}",
			new string[6] { "Ajuste de pantalla. Archivo inesperado: {0}", "Ajuste de tela. Arquivo inesperado: {0}", "Ajustement d’écran. Fichier inattendu : {0}", "Bildschirmanpassung. Unerwartete Datei: {0}", "画面調整用ファイルが想定外です\u3000{0}", "屏幕调整时发现异常文件：{0}" }
		},
		{
			"STARTUP",
			new string[6] { "INICIO", "INÍCIO", "DÉMARRAGE", "START", "起動", "启动" }
		},
		{
			"mod.quietblank",
			new string[6] { "Instala una intro silenciosa de 0,1 s. Algunas versiones reproducen el vídeo original.", "Instala uma abertura silenciosa de 0,1 s. Algumas versões reproduzem o vídeo original.", "Installe une intro muette de 0,1 s. Certaines versions lisent la vidéo d’origine.", "Installiert ein stummes Intro von 0,1 s. Manche Versionen spielen weiterhin das Original ab.", "0.1秒の無音映像を導入します。元の映像が再生される場合があります。", "安装 0.1 秒的静音开场。部分版本仍会播放原视频。" }
		},
		{
			"Original backup protected. Review the changed file before APPLY: {0}",
			new string[6] { "Copia original protegida. Revisa el archivo modificado antes de APLICAR: {0}", "Backup original protegido. Confira o arquivo alterado antes de APLICAR: {0}", "Sauvegarde d’origine protégée. Vérifiez le fichier modifié avant d’APPLIQUER : {0}", "Originalsicherung geschützt. Geänderte Datei vor dem ANWENDEN prüfen: {0}", "元のバックアップを保護しています。適用前に変更ファイルを確認してください\u3000{0}", "已保护原始备份。应用前请检查已更改的文件：{0}" }
		},
		{
			"Untracked map tile. Review before APPLY: {0}",
			new string[6] { "Bloque de mapa sin registrar. Revísalo antes de APLICAR: {0}", "Bloco de mapa sem registro. Confira antes de APLICAR: {0}", "Tuile de carte non enregistrée. Vérifiez avant d’APPLIQUER : {0}", "Unbekannte Kartenkachel vor dem ANWENDEN prüfen: {0}", "未登録のマップタイルです。適用前に確認してください\u3000{0}", "地图图块未记录。应用前请检查：{0}" }
		},
		{
			"Invalid HUD layout.",
			new string[6] { "Diseño de HUD no válido.", "Layout do HUD inválido.", "Disposition HUD non valide.", "Ungültiges HUD-Layout.", "HUD配置が無効です。", "HUD 布局无效。" }
		},
		{
			"Unknown HUD element.",
			new string[6] { "Elemento del HUD desconocido.", "Elemento do HUD desconhecido.", "Élément HUD inconnu.", "Unbekanntes HUD-Element.", "不明なHUD項目です。", "未知的 HUD 元素。" }
		},
		{
			"HUD setting out of range.",
			new string[6] { "Ajuste de HUD fuera de los límites.", "Ajuste de HUD fora do limite.", "Réglage HUD hors limites.", "HUD-Einstellung außerhalb des Bereichs.", "HUD設定が範囲外です。", "HUD 设置超出范围。" }
		},
		{
			"Invalid or repeated HUD setting.",
			new string[6] { "Ajuste de HUD no válido o repetido.", "Ajuste de HUD inválido ou repetido.", "Réglage HUD non valide ou en double.", "Ungültige oder doppelte HUD-Einstellung.", "HUD設定が無効または重複しています。", "HUD 设置无效或重复。" }
		},
		{
			"Inconsistent HUD layout.",
			new string[6] { "El diseño del HUD no coincide.", "Layout do HUD inconsistente.", "Disposition HUD incohérente.", "HUD-Layout stimmt nicht überein.", "HUD配置が一致しません。", "HUD 布局不一致。" }
		},
		{
			"{0} selected",
			new string[6] { "Selección · {0}", "Seleção · {0}", "Sélection · {0}", "Auswahl · {0}", "選択中 · {0}", "已选 · {0}" }
		},
		{
			"FREE ROAM",
			new string[6] { "MUNDO LIBRE", "MODO LIVRE", "EXPLORATION", "FREIE FAHRT", "フリー走行", "自由漫游" }
		},
		{
			"Compass only",
			new string[6] { "Solo brújula", "Só bússola", "Boussole seule", "Nur Kompass", "コンパスのみ", "仅指南针" }
		},
		{
			"Below the compass",
			new string[6] { "Bajo la brújula", "Sob a bússola", "Sous la boussole", "Unter dem Kompass", "コンパスの下", "指南针下方" }
		},
		{
			"Bottom left",
			new string[6] { "Abajo a la izquierda", "No canto inferior esquerdo", "En bas à gauche", "Unten links", "左下", "左下角" }
		},
		{
			"VIDEO PACKS",
			new string[6] { "PAQUETES DE VÍDEO", "PACOTES DE VÍDEO", "PACKS VIDÉO", "VIDEOPAKETE", "動画パック", "视频包" }
		},
		{
			"Put a complete pack in the mods folder beside VHO to show Videos. Custom Bink imports are in development.",
			new string[6] { "Pon un paquete completo en la carpeta mods junto a VHO para ver Vídeos. La importación de Bink está en desarrollo.", "Coloque um pacote completo em mods ao lado do VHO para ver Vídeos. A importação de Bink está em desenvolvimento.", "Placez un pack complet dans le dossier mods à côté de VHO pour afficher Vidéos. L’importation Bink est en développement.", "Lege ein vollständiges Paket neben VHO in den Ordner mods, um Videos anzuzeigen. Der Bink-Import ist in Arbeit.", "VHO の隣の mods フォルダーに完全なパックを入れると動画タブが表示されます。Bink の読み込みは開発中です。", "将完整视频包放到 VHO 旁的 mods 文件夹即可显示视频选项卡。自定义 Bink 导入功能正在开发中。" }
		},
		{
			"Remove all installed mods and restore available backups?",
			new string[6] { "¿Quitar los mods instalados y restaurar las copias disponibles?", "Remover todos os mods instalados e restaurar os backups disponíveis?", "Désinstaller tous les mods et restaurer les sauvegardes disponibles ?", "Alle installierten Mods entfernen und verfügbare Sicherungen wiederherstellen?", "すべての Mod を削除し、利用可能なバックアップを復元しますか？", "移除所有已安装的模组并还原可用备份？" }
		},
		{
			"Installed earlier. Uncheck to remove. Reinstalling needs the video pack.",
			new string[6] { "Desmarca para quitarlo. Para reinstalarlo necesitas el paquete de vídeo.", "Desmarque para remover. A reinstalação exige o pacote de vídeo.", "Décochez pour supprimer. Le pack vidéo est requis pour réinstaller.", "Zum Entfernen abwählen. Zur Neuinstallation ist das Videopaket nötig.", "チェックを外すと削除します。再導入には動画パックが必要です。", "取消勾选即可移除。重新安装需要视频包。" }
		},
		{
			"CHECK PACK",
			new string[6] { "Revisar paquete", "Verificar pacote", "Vérifier le pack", "Paket prüfen", "パックを確認", "检查视频包" }
		},
		{
			"All resolutions   ·   User Interface Scale 66%   ·   Both safe zone sliders all the way left",
			new string[6] { "Todas las resoluciones   ·   Interfaz al 66% (User Interface Scale)   ·   Ambas zonas seguras a la izquierda", "Todas as resoluções   ·   Interface em 66% (User Interface Scale)   ·   Áreas seguras totalmente à esquerda", "Toutes résolutions   ·   Interface à 66 % (User Interface Scale)   ·   Zones de sécurité tout à gauche", "Alle Auflösungen   ·   Oberfläche auf 66 % (User Interface Scale)   ·   Sicherer Bereich: beide ganz links", "全解像度対応   ·   UI の大きさ 66% (User Interface Scale)   ·   セーフゾーンの両スライダーを左端へ", "支持所有分辨率   ·   界面缩放 66% (User Interface Scale)   ·   两个安全区域滑块都拉到最左侧" }
		},
		{
			"GitHub guide",
			new string[6] { "Guía de GitHub", "Guia no GitHub", "Guide GitHub", "GitHub-Anleitung", "GitHub ガイド", "GitHub 指南" }
		},
		{
			"Load VHO HUD",
			new string[6] { "Cargar VHO HUD", "Carregar VHO HUD", "Charger VHO HUD", "VHO HUD laden", "VHO HUD を読み込む", "加载 VHO HUD" }
		},
		{
			"Restore HUD",
			new string[6] { "Restaurar HUD", "Restaurar HUD", "Restaurer le HUD", "HUD wiederherstellen", "HUD を復元", "恢复 HUD" }
		},
		{
			"Select HUD to enable the map",
			new string[6] { "Activa el HUD para usar el mapa", "Ative o HUD para usar o mapa", "Activez le HUD pour voir la carte", "HUD für die Karte aktivieren", "HUD を有効にして地図を選択", "启用 HUD 后选择地图" }
		},
		{
			"Below car",
			new string[6] { "Bajo el coche", "Sob o carro", "Sous la voiture", "Unter dem Auto", "車の下", "车下" }
		},
		{
			"Left feed",
			new string[6] { "A la izquierda", "À esquerda", "À gauche", "Links", "左側", "左侧" }
		},
		{
			"Beta",
			new string[6] { "Beta", "Beta", "Bêta", "Beta", "ベータ", "测试版" }
		},
		{
			"No Traffic is on too. Turn it off under GAME.",
			new string[6] { "Sin tráfico también está activado. Puedes quitarlo en JUEGO.", "Sem trânsito também está ativado. Desative em JOGO.", "Sans circulation est aussi activé. Désactivez-le dans JEU.", "Ohne Verkehr ist auch an. Abschalten unter SPIEL.", "「一般車なし」もオンです。「ゲーム」でオフにできます。", "“关闭交通车辆”也已开启，可在“游戏”中关闭。" }
		},
		{
			"HUD backup selected. Review it before applying.",
			new string[6] { "Copia del HUD seleccionada. Revísala antes de aplicar.", "Backup do HUD selecionado. Revise antes de aplicar.", "Sauvegarde du HUD sélectionnée. Vérifiez-la avant d’appliquer.", "HUD-Sicherung ausgewählt. Vor dem Anwenden prüfen.", "HUD のバックアップを選択しました。適用する前に確認してください。", "已选择 HUD 备份。应用前请先查看。" }
		},
		{
			"Select HUD to apply",
			new string[6] { "Marca HUD para aplicar", "Marque HUD para aplicar", "Cochez HUD pour appliquer", "HUD zum Anwenden auswählen", "適用するには HUD を選択", "选择 HUD 后应用" }
		},
		{
			"Turn off Loading videos for the VHO guides. Reinstalling videos needs the original pack.",
			new string[6] { "Quita los vídeos de carga para ver las guías de VHO. Para reinstalarlos hace falta el paquete original.", "Desative os vídeos de carregamento para ver os guias do VHO. Reinstalar exige o pacote original.", "Désactivez les vidéos de chargement pour voir les guides VHO. Les réinstaller demande le pack d’origine.", "Ladevideos ausschalten, um die VHO-Hinweise zu sehen. Zum erneuten Installieren wird das Originalpaket benötigt.", "ロード動画をオフにすると VHO のガイドが表示されます。動画を入れ直すには元のパックが必要です。", "关闭加载视频即可显示 VHO 指南。重新安装视频需要原始资源包。" }
		},
		{
			"VHO HUD selected. Review the checked mods.",
			new string[6] { "VHO HUD seleccionado. Revisa los mods.", "VHO HUD selecionado. Confira os mods.", "VHO HUD sélectionné. Vérifiez les mods.", "VHO HUD ausgewählt. Prüfe die Auswahl.", "VHO HUD を選択しました。項目を確認してください。", "已选择 VHO HUD。请检查勾选的模组。" }
		},
		{
			"My setup adds weather, no traffic, quick spins, quiet boot, skipped clips and splash screens.",
			new string[6] { "Se añaden clima, tráfico desactivado, sorteos rápidos, inicio silencioso, omisión de vídeos e imágenes de inicio.", "Inclui clima, sem trânsito, sorteios rápidos, início silencioso, pular clipes e telas de abertura.", "Météo, circulation coupée, tirages rapides, démarrage silencieux, clips ignorés et écrans de démarrage.", "Mit Wetter, freier Strecke, schnellen Drehungen, leisem Start, übersprungenen Clips und Startbildern.", "天候、交通なし、高速抽選、静かな起動、動画スキップ、起動画面も選択します。", "另外启用天气、无交通、快速抽奖、静音启动、跳过短片和启动画面。" }
		},
		{
			"Save layout and select the HUD for Apply.",
			new string[6] { "Guardar y marcar el HUD para aplicar.", "Salvar e selecionar o HUD para aplicar.", "Enregistrer et sélectionner le HUD pour l’appliquer.", "Speichern wählt das HUD zum Anwenden aus.", "保存すると HUD が適用対象になります。", "保存时会勾选 HUD 以供应用。" }
		},
		{
			"Layout saved.",
			new string[6] { "Diseño guardado.", "Layout salvo.", "Disposition enregistrée.", "Layout gespeichert.", "配置を保存しました。", "布局已保存。" }
		},
		{
			"Save layout to keep your presets.",
			new string[6] { "Guarda el diseño para conservar los ajustes.", "Salve o layout para manter os perfis.", "Enregistrez la disposition pour garder vos profils.", "Speichere das Layout, um Profile zu behalten.", "配置を保存するとプリセットが保存されます。", "保存布局以保留预设。" }
		},
		{
			"Unsaved changes",
			new string[6] { "Cambios sin guardar", "Alterações não salvas", "Modifications non enregistrées", "Ungespeicherte Änderungen", "未保存の変更", "有未保存的更改" }
		},
		{
			"VHO is already open. Use that window.",
			new string[6] { "VHO ya está abierto. Usa esa ventana.", "O VHO já está aberto. Use aquela janela.", "VHO est déjà ouvert. Utilisez cette fenêtre.", "VHO ist bereits geöffnet. Verwende das offene Fenster.", "VHO はすでに開いています。そのウィンドウを使用してください。", "VHO 已打开。请使用该窗口。" }
		},
		{
			"VHO can't read its install record.",
			new string[6] { "VHO no puede leer su registro de instalación.", "O VHO não consegue ler o registro de instalação.", "VHO ne peut pas lire son registre d’installation.", "VHO kann das Installationsprotokoll nicht lesen.", "VHO の導入記録を読み込めません。", "VHO 无法读取安装记录。" }
		},
		{
			"Another VHO window changed this install. Check your choices and APPLY again.",
			new string[6] { "Otra ventana de VHO modificó esta instalación. Revisa la selección y vuelve a aplicar.", "Outra janela do VHO alterou esta instalação. Confira a seleção e aplique novamente.", "Une autre fenêtre VHO a modifié cette installation. Vérifiez vos choix et appliquez de nouveau.", "Ein anderes VHO-Fenster hat diese Installation geändert. Auswahl prüfen und erneut anwenden.", "別の VHO ウィンドウで変更されました。選択内容を確認して、もう一度適用してください。", "另一个 VHO 窗口更改了此安装。请检查所选内容并重新应用。" }
		},
		{
			"VHO's install record is missing. Choose Remove installed mods, then install again.",
			new string[6] { "Falta el registro de instalación de VHO. Elige Quitar mods instalados y vuelve a instalar.", "O registro de instalação do VHO não foi encontrado. Escolha Remover mods instalados e instale novamente.", "Le registre d’installation de VHO est introuvable. Choisissez Désinstaller les mods, puis réinstallez.", "Das VHO-Installationsprotokoll fehlt. Wähle „Installierte Mods entfernen“ und installiere danach neu.", "VHO の導入記録が見つかりません。「導入済みの Mod を削除」を選び、もう一度導入してください。", "找不到 VHO 的安装记录。请选择“移除已安装的模组”，然后重新安装。" }
		},
		{
			"Install record not found",
			new string[6] { "No se encontró el registro de instalación", "Registro de instalação não encontrado", "Registre d’installation introuvable", "Installationsprotokoll nicht gefunden", "導入記録が見つかりません", "找不到安装记录" }
		},
		{
			"Select Continue to move the listed files out of the game folder. Nothing is deleted.",
			new string[6] { "Selecciona Continuar para sacar los archivos de la lista de la carpeta del juego. No se borra nada.", "Selecione Continuar para tirar os arquivos listados da pasta do jogo. Nada é apagado.", "Choisissez Continuer pour sortir les fichiers de la liste du dossier du jeu. Rien n’est supprimé.", "Mit Weiter verschiebt VHO die aufgelisteten Dateien aus dem Spielordner. Es wird nichts gelöscht.", "「続行」を選ぶと、一覧のファイルをゲームフォルダーの外へ移動します。削除はしません。", "选择“继续”会将列表中的文件移出游戏文件夹，不会删除任何文件。" }
		},
		{
			"Still have the old VHO folder? Cancel and open VHO from there to restore your original files.",
			new string[6] { "¿Aún tienes la carpeta anterior de VHO? Cancela y abre VHO desde allí para restaurar los archivos originales.", "Ainda tem a pasta antiga do VHO? Cancele e abra o VHO por ela para restaurar os arquivos originais.", "Vous avez encore l’ancien dossier VHO ? Annulez et ouvrez VHO depuis ce dossier pour restaurer les fichiers d’origine.", "Ist der alte VHO-Ordner noch da? Abbrechen und VHO dort öffnen, um die Originaldateien wiederherzustellen.", "以前の VHO フォルダーが残っている場合は、キャンセルしてそこから VHO を開くと元のファイルを復元できます。", "如果旧的 VHO 文件夹还在，请取消并从那里打开 VHO，以恢复原始文件。" }
		},
		{
			"Files from the missing install moved to: {0}",
			new string[6] { "Archivos de la instalación sin registro movidos a: {0}", "Arquivos da instalação sem registro movidos para: {0}", "Fichiers de l’installation sans registre déplacés vers : {0}", "Dateien der Installation ohne Protokoll verschoben nach: {0}", "記録のないファイルの移動先: {0}", "无记录的安装文件已移至：{0}" }
		},
		{
			"If the menu audio or splash screens are still VHO's, use Verify and repair in the Xbox app.",
			new string[6] { "Si el audio del menú o las pantallas de inicio siguen siendo de VHO, usa Verificar y reparar en la app Xbox.", "Se o áudio do menu ou as telas iniciais ainda forem do VHO, use Verificar e reparar no aplicativo Xbox.", "Si le son du menu ou les écrans de démarrage viennent encore de VHO, utilisez Vérifier et réparer dans l’application Xbox.", "Falls Menüton oder Startbilder noch von VHO stammen, in der Xbox-App „Überprüfen und reparieren“ ausführen.", "メニュー音声や起動画面が VHO のままの場合は、Xbox アプリで「確認と修復」を実行してください。", "如果菜单音频或启动画面仍是 VHO 的，请在 Xbox 应用中使用“验证并修复”。" }
		},
		{
			"Skipped because the game's car files changed or are missing: {0}",
			new string[6] { "Se omitió porque los archivos del coche cambiaron o faltan: {0}", "Ignorado porque os arquivos do carro mudaram ou estão ausentes: {0}", "Ignoré, car les fichiers de la voiture ont changé ou manquent : {0}", "Übersprungen, da die Fahrzeugdateien geändert wurden oder fehlen: {0}", "車両ファイルが変更されたか見つからないため、スキップしました: {0}", "车辆文件已更改或缺失，已跳过：{0}" }
		},
		{
			"Edited VHO screens moved to: {0}",
			new string[6] { "Pantallas de VHO editadas movidas a: {0}", "Telas do VHO editadas movidas para: {0}", "Écrans VHO modifiés déplacés vers : {0}", "Bearbeitete VHO-Bildschirme verschoben nach: {0}", "編集済みの VHO 画面の移動先: {0}", "已编辑的 VHO 界面文件已移至：{0}" }
		},
		{
			"Original file missing. Use Verify and repair in the Xbox app, then try again: {0}",
			new string[6] { "Falta el archivo original. Usa Verificar y reparar en la app Xbox e inténtalo de nuevo: {0}", "Arquivo original ausente. Use Verificar e reparar no aplicativo Xbox e tente de novo: {0}", "Fichier d’origine manquant. Utilisez Vérifier et réparer dans l’application Xbox, puis réessayez : {0}", "Originaldatei fehlt. In der Xbox-App „Überprüfen und reparieren“ ausführen, dann erneut versuchen: {0}", "元のファイルがありません。Xbox アプリで「確認と修復」を実行してから、もう一度お試しください: {0}", "缺少原始文件。请在 Xbox 应用中使用“验证并修复”，然后重试：{0}" }
		},
		{
			"Changed outside VHO. Remove installed mods, then APPLY again: {0}",
			new string[6] { "Modificado fuera de VHO. Quita los mods instalados y vuelve a aplicar: {0}", "Alterado fora do VHO. Remova os mods instalados e aplique novamente: {0}", "Modifié en dehors de VHO. Désinstallez les mods, puis appliquez de nouveau : {0}", "Außerhalb von VHO geändert. Installierte Mods entfernen, dann erneut anwenden: {0}", "VHO の外で変更されています。導入済みの Mod を削除してから、もう一度適用してください: {0}", "文件在 VHO 之外被更改。请先移除已安装的模组，然后重新应用：{0}" }
		},
		{
			"No backup found, so nothing was put back for: {0}",
			new string[6] { "No se encontró una copia, así que no se restauró: {0}", "Nenhum backup encontrado. Não foi restaurado: {0}", "Aucune sauvegarde trouvée. Fichier non restauré : {0}", "Keine Sicherung gefunden. Nicht wiederhergestellt: {0}", "バックアップがないため復元できませんでした: {0}", "未找到备份，无法恢复：{0}" }
		},
		{
			"Folder path too long. Move the VHO folder to a shorter path, such as C:\\VHO.",
			new string[6] { "La ruta es demasiado larga. Mueve la carpeta de VHO a una más corta, como C:\\VHO.", "O caminho é longo demais. Mova a pasta do VHO para um caminho mais curto, como C:\\VHO.", "Le chemin est trop long. Déplacez le dossier VHO vers un chemin plus court, comme C:\\VHO.", "Der Ordnerpfad ist zu lang. Verschiebe den VHO-Ordner in einen kürzeren Pfad, etwa C:\\VHO.", "フォルダーのパスが長すぎます。VHO フォルダーを C:\\VHO などの短いパスへ移動してください。", "文件夹路径太长。请将 VHO 文件夹移到较短的路径，例如 C:\\VHO。" }
		},
		{
			"Save layout, then Apply.",
			new string[6] { "Guarda y aplica.", "Salve e aplique.", "Enregistrez, puis appliquez.", "Speichern, dann anwenden.", "保存後に適用します。", "保存后再应用。" }
		}
	};

	private static readonly Dictionary<string, string> StateKeys = new Dictionary<string, string>();

	private static string LastMessage = "";

	private static readonly string[] PathMessages = new string[16]
	{
		"Game found: ", "Missing original backup. Keep the installer with its state and backups. Check ", "Changed outside VHO. Remove installed mods, then APPLY again: ", "Original file missing. Use Verify and repair in the Xbox app, then try again: ", "The game's map changed in an update. These areas keep the game's own art until the next VHO build: ", "Files from the missing install moved to: ", "Edited VHO screens moved to: ", "Skipped because the game's car files changed or are missing: ", "No backup found, so nothing was put back for: ", "Check the existing VML-Lite backup for ",
		"The game's map files weren't found: ", "Map tile missing in the game files: ", "Not a plain map tile: ", "Screen fix: unexpected file ", "Original backup protected. Review the changed file before APPLY: ", "Untracked map tile. Review before APPLY: "
	};

	private static Window W;

	private static readonly Dictionary<string, CheckBox> Checks = new Dictionary<string, CheckBox>();

	private static readonly Dictionary<string, TextBlock> States = new Dictionary<string, TextBlock>();

	private static readonly string[] Groups = new string[3] { "HUD", "CUSTOM", "GAME" };

	private static string Tab = "HUD";

	private static Action HeadMedia;

	private static PoseTrack GuidePose;

	private static PoseTrack ShelfPose;

	private static bool Headless;

	private static MediaPlayer Music;

	private static bool MusicOn = true;

	private static bool Gone;

	private static BitmapSource[] BigBunny = new BitmapSource[0];

	private static DanceLogo Logo;

	private static int LastFrame = -1;

	private static readonly Random KissRng = new Random();

	private static readonly Dictionary<string, string> Words = new Dictionary<string, string>
	{
		{ "CHECK IMAGE", "Check image" },
		{ "EXTERNAL MATCH", "Matching files (external)" },
		{ "OTHER CAR MOD", "Other car mod" },
		{ "CHECK CAR FILES", "Check car files" },
		{ "CHECK FILES", "Check files" },
		{ "INSTALLED", "Installed" },
		{ "OFF", "Not installed" },
		{ "UPDATE READY", "Update ready" },
		{ "CHANGED BY THE GAME", "Changed by the game" },
		{ "PARTLY INSTALLED", "Partly installed" },
		{ "GAME NOT FOUND", "Game not found" }
	};

	private static readonly Dictionary<string, string> PartNames = new Dictionary<string, string>
	{
		{ "map_none", "no minimap" },
		{ "map_clear", "clear map" },
		{ "map_mini", "miniature map" },
		{ "hud", "map" },
		{ "sharp", "map" },
		{ "mapicons", "map icons" },
		{ "convoylist", "convoy" },
		{ "radar", "radar" },
		{ "joincard", "join card" },
		{ "speedo", "speedo" },
		{ "skillhud", "skill feed" },
		{ "nametags", "name tags" },
		{ "telemetry", "telemetry" },
		{ "silentmenu", "menu music" },
		{ "splash", "splash" },
		{ "mappic", "map picture" },
		{ "tiles", "map art" },
		{ "nomb", "no blur" },
		{ "fastmenus", "quick animations" },
		{ "mono", "dark menus" },
		{ "atmosphere", "lighting" },
		{ "novignette", "no vignette" },
		{ "darknights", "nights" }
	};

	private static bool Applying;

	private static bool ChangedFiles;

	private static bool LaunchRequested;

	private static bool PendingScroll;

	private static readonly int[] Starts = new int[5] { 0, 5, 7, 10, 13 };

	private static bool Lost;

	private static string recordStamp = "";

	private static string asideStamp = "";

	private static readonly List<string> Notes = new List<string>();

	private static readonly HashSet<string> EditedTiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static readonly HashSet<string> Redrawn = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static Mutex onlyWindow;

	private static readonly Regex PointerTail = new Regex("\\\\id-([0-9a-f]{16})\\\\\\.\\.$");

	private static readonly Dictionary<string, string> Planned = new Dictionary<string, string>();

	private static readonly Dictionary<string, Vehicle> Vehicles = VehicleDefinitions().ToDictionary((Vehicle v) => v.Id);

	private static readonly string[] TireKeys = new string[3] { "satin", "gloss", "wet" };

	private static readonly VehicleFile[][] Sidewalls = new VehicleFile[3][]
	{
		new VehicleFile[2]
		{
			new VehicleFile("_fmnext/tires/tires_pg_sidewall.materialbin", "A31DD1F02055C441732157E98512ADDDC9F4C246C6C9AA7675B798573F50BB47", "2C39683B4B211EE1A86DE231A2575E98EC6722651A63C50B706DC1EB624F24D3", 508, new MaterialEdit(12, 4, "/AEAAA=="), new MaterialEdit(84, 4, "EQEAAA=="), new MaterialEdit(88, 4, "EQEAAA=="), new MaterialEdit(232, 1, "CA=="), new MaterialEdit(261, 0, "AwTy5u2ZAcU0W5IAHfvI8JHhBEaxm1C5sYUpxjMzsz6F61E/AACAPwAAgD8="), new MaterialEdit(449, 4, "iRepQg==")),
			new VehicleFile("_fmnext/tires/tires_pg_sidewall_legacy.materialbin", "997FCC56E3B36D718DACA5EB2D7DEBD0875629B10215F688CEC0E2D4D2B1B9C5", "5CB38BFF3205723FA6BFD35579B69623A0664FEF5F897752D60D614B2F99928A", 1112, new MaterialEdit(12, 4, "WAQAAA=="), new MaterialEdit(84, 4, "bwMAAA=="), new MaterialEdit(88, 4, "bwMAAA=="), new MaterialEdit(232, 1, "DA=="), new MaterialEdit(261, 0, "AwTy5u2ZAcU0W5IAHfvI8JHhBEaxm1C5sYUpxjMzsz6F61E/AACAPwAAgD8="), new MaterialEdit(1055, 4, "W+IwvA=="))
		},
		new VehicleFile[2]
		{
			new VehicleFile("_fmnext/tires/tires_pg_sidewall.materialbin", "A31DD1F02055C441732157E98512ADDDC9F4C246C6C9AA7675B798573F50BB47", "848E70BB5459A9906140DC483FB9B7E2EC6843481A5CF1D5BC289CCC9530CB8D", 508, new MaterialEdit(12, 4, "/AEAAA=="), new MaterialEdit(84, 4, "EQEAAA=="), new MaterialEdit(88, 4, "EQEAAA=="), new MaterialEdit(232, 1, "CA=="), new MaterialEdit(261, 0, "AwTy5u2ZAcU0W5IAHfvI8JHhBEaxm1C5sYUpxjMzsz6amRk/AACAPwAAgD8="), new MaterialEdit(449, 4, "wLn79g==")),
			new VehicleFile("_fmnext/tires/tires_pg_sidewall_legacy.materialbin", "997FCC56E3B36D718DACA5EB2D7DEBD0875629B10215F688CEC0E2D4D2B1B9C5", "E634CF4341C81DF602AB4B66A78543011E8309088FCC0E71577F0FAB21449C07", 1112, new MaterialEdit(12, 4, "WAQAAA=="), new MaterialEdit(84, 4, "bwMAAA=="), new MaterialEdit(88, 4, "bwMAAA=="), new MaterialEdit(232, 1, "DA=="), new MaterialEdit(261, 0, "AwTy5u2ZAcU0W5IAHfvI8JHhBEaxm1C5sYUpxjMzsz6amRk/AACAPwAAgD8="), new MaterialEdit(1055, 4, "EkxiCA=="))
		},
		new VehicleFile[2]
		{
			new VehicleFile("_fmnext/tires/tires_pg_sidewall.materialbin", "A31DD1F02055C441732157E98512ADDDC9F4C246C6C9AA7675B798573F50BB47", "375DBC353D5DE1D9E56357FA08D2EBD903C4C63D13183EFD2290070B84FCE4A9", 508, new MaterialEdit(12, 4, "/AEAAA=="), new MaterialEdit(84, 4, "EQEAAA=="), new MaterialEdit(88, 4, "EQEAAA=="), new MaterialEdit(232, 1, "CA=="), new MaterialEdit(261, 0, "AwTy5u2ZAcU0W5IAHfvI8JHhBEaxm1C5sYUpxjMzsz7NzMw+AACAPwAAgD8="), new MaterialEdit(449, 4, "5rpsGw==")),
			new VehicleFile("_fmnext/tires/tires_pg_sidewall_legacy.materialbin", "997FCC56E3B36D718DACA5EB2D7DEBD0875629B10215F688CEC0E2D4D2B1B9C5", "B3CEDD7FF23569DAC0A5FD530444D202AD23352D55943A46209726776A3762C9", 1112, new MaterialEdit(12, 4, "WAQAAA=="), new MaterialEdit(84, 4, "bwMAAA=="), new MaterialEdit(88, 4, "bwMAAA=="), new MaterialEdit(232, 1, "DA=="), new MaterialEdit(261, 0, "AwTy5u2ZAcU0W5IAHfvI8JHhBEaxm1C5sYUpxjMzsz7NzMw+AACAPwAAgD8="), new MaterialEdit(1055, 4, "NE/15Q=="))
		}
	};

	private static readonly string[] RowOrder = new string[9]
	{
		"huda", "left4", "splash", "logo", "loadvideo", "startvideo", "corvettelcd", "weather", "drivatars"
	};

	private static readonly Dictionary<string, TextBlock> Notes2 = new Dictionary<string, TextBlock>();

	private static StackPanel PresetRows;

	private static string PresetsShown;

	private static AppearancePreview HoverCard;

	private static readonly Dictionary<string, RadioButton> PresetButtons = new Dictionary<string, RadioButton>();

	private static RadioButton StockMenus;

	private static RadioButton TreeMenus;

	private static string SavedFade = "100,100";

	private static string PendingFade = "100,100";

	private static string RenderFade = "100,100";

	private static Slider HudSlider;

	private static Slider MenuSlider;

	private static readonly string[] MenuParts = new string[5] { "mono", "left4", "pause4", "afterhours", "shade" };

	private static readonly Regex PanelTags = new Regex("<(?:local:)?(FZMaterial|Border|Grid|FZMaterialPresetRoundtangle|Setter)\\b[^<>]*>", RegexOptions.Compiled);

	private static readonly Regex PanelColor = new Regex("\\b(Color|Background|Value|GradientColorA)=\"#([0-9A-Fa-f]{8})\"", RegexOptions.Compiled);

	private static readonly Regex NamedColor = new Regex("(<Color\\s+x:Key=\"(?=[^\"]*(?:Background|Backing|Glass|Acrylic|Panel))(?![^\"]*(?:_Text\\b|Text_|TextBlock|Transparent))[^\"]*\"\\s*>\\s*)#([0-9A-Fa-f]{8})", RegexOptions.Compiled);

	private static readonly string[] SpinnerPaths = new string[2] { "mediapc/UI/videos/Loading_Spinner.bk2", "mediapc/UI/videos/hires/Loading_Spinner.bk2" };

	private static byte[] SpinnerArt;

	private static readonly List<Action> CustomViews = new List<Action>();

	private static readonly string[] PictureSlots = new string[3] { "legend", "cockpit", "terrain" };

	private static readonly Dictionary<string, string> PictureFiles = new Dictionary<string, string>();

	private static readonly Image[] PictureThumbs = new Image[3];

	private static readonly int[] Weights = new int[16]
	{
		0, 4, 9, 13, 17, 21, 26, 30, 34, 38,
		43, 47, 51, 55, 60, 64
	};

	private static Action CustomNotes;

	private static readonly HashSet<string> OwnVideo = new HashSet<string>();

	private static StackPanel ConfigRows;

	private static string PicksArg;

	private static readonly Dictionary<string, CheckBox> CarBoxes = new Dictionary<string, CheckBox>();

	private static readonly Dictionary<string, TextBlock> CarStates = new Dictionary<string, TextBlock>();

	private static readonly Dictionary<string, TextBlock> CarNotes = new Dictionary<string, TextBlock>();

	private static AppearancePreview CarCards;

	private static double PngScroll;

	private static readonly Dictionary<string, string[]> NewText = new Dictionary<string, string[]>(StringComparer.Ordinal)
	{
		{
			"More on GitHub",
			new string[6] { "Más en GitHub", "Mais no GitHub", "Plus sur GitHub", "Mehr auf GitHub", "GitHub で詳しく見る", "在 GitHub 上查看更多" }
		},
		{
			"CUSTOM",
			new string[6] { "PERSONALIZAR", "PERSONALIZAR", "PERSO", "EIGENES", "カスタム", "自定义" }
		},
		{
			"PRESETS",
			new string[6] { "PRESETS", "PREDEFINIÇÕES", "PRÉRÉGLAGES", "VORLAGEN", "プリセット", "预设" }
		},
		{
			"MENUS",
			new string[6] { "MENÚS", "MENUS", "MENUS", "MENÜS", "メニュー", "菜单" }
		},
		{
			"MORE CAR OPTIONS",
			new string[6] { "MÁS OPCIONES DE COCHE", "MAIS OPÇÕES DE CARRO", "AUTRES OPTIONS AUTO", "MEHR AUTO-OPTIONEN", "その他の車オプション", "更多车辆选项" }
		},
		{
			"MAKE YOUR OWN!",
			new string[6] { "¡HAZ EL TUYO!", "FAÇA O SEU!", "CRÉEZ LE VÔTRE !", "MACH DEIN EIGENES!", "自分だけのHUDを作ろう！", "制作你自己的！" }
		},
		{
			"VHO (suggested)",
			new string[6] { "VHO (recomendado)", "VHO (sugerido)", "VHO (conseillé)", "VHO (empfohlen)", "VHO（おすすめ）", "VHO（推荐）" }
		},
		{
			"Cell-shade Gen2 terrain minimap, with every HUD piece placed and sized.",
			new string[6] { "Minimapa con terreno Cell-shade Gen2 y cada pieza del HUD en su sitio y tamaño.", "Minimapa com terreno Cell-shade Gen2 e cada peça do HUD no lugar e tamanho certos.", "Minicarte avec terrain Cell-shade Gen2, chaque élément du HUD placé et dimensionné.", "Minikarte mit Cell-shade-Gen2-Gelände, jedes HUD-Teil sitzt und passt.", "Cell-shade Gen2 の地形ミニマップ。HUDの位置とサイズは調整済みです。", "带 Cell-shade Gen2 地形的小地图，所有 HUD 元素都已摆好位置和大小。" }
		},
		{
			"VHO, no terrain",
			new string[6] { "VHO, sin terreno", "VHO, sem terreno", "VHO, sans terrain", "VHO, ohne Gelände", "VHO（地形なし）", "VHO（无地形）" }
		},
		{
			"Same HUD with the original minimap style.",
			new string[6] { "El mismo HUD con el estilo original del minimapa.", "O mesmo HUD com o estilo original do minimapa.", "Le même HUD avec le style d’origine de la minicarte.", "Dasselbe HUD mit dem originalen Minikarten-Stil.", "同じHUDで、ミニマップは元のスタイルです。", "相同的 HUD，小地图保持原版风格。" }
		},
		{
			"Your current layout",
			new string[6] { "Tu diseño actual", "Seu layout atual", "Votre disposition actuelle", "Dein aktuelles Layout", "現在のレイアウト", "你当前的布局" }
		},
		{
			"Not saved as a preset yet. Open HUD Maker and choose Save as.",
			new string[6] { "Aún no está guardado como preset. Abre HUD Maker y elige Guardar como.", "Ainda não foi salvo como predefinição. Abra o HUD Maker e escolha Salvar como.", "Pas encore enregistré comme préréglage. Ouvrez HUD Maker et choisissez Enregistrer sous.", "Noch nicht als Vorlage gespeichert. Öffne den HUD Maker und wähle Speichern als.", "まだプリセットとして保存されていません。HUD Maker で名前を付けて保存してください。", "尚未保存为预设。打开 HUD Maker 并选择另存为。" }
		},
		{
			"Yours, from HUD Maker. Terrain minimap.",
			new string[6] { "Tuyo, de HUD Maker. Minimapa con terreno.", "Seu, do HUD Maker. Minimapa com terreno.", "Le vôtre, créé dans HUD Maker. Minicarte avec terrain.", "Deins aus dem HUD Maker. Minikarte mit Gelände.", "HUD Maker で作成。地形ミニマップ。", "你在 HUD Maker 中制作的。地形小地图。" }
		},
		{
			"Yours, from HUD Maker. Original minimap style.",
			new string[6] { "Tuyo, de HUD Maker. Estilo original del minimapa.", "Seu, do HUD Maker. Estilo original do minimapa.", "Le vôtre, créé dans HUD Maker. Style d’origine de la minicarte.", "Deins aus dem HUD Maker. Originaler Minikarten-Stil.", "HUD Maker で作成。元のミニマップスタイル。", "你在 HUD Maker 中制作的。原版小地图风格。" }
		},
		{
			"No HUD",
			new string[6] { "Sin HUD", "Sem HUD", "Pas de HUD", "Kein HUD", "HUDなし", "不安装 HUD" }
		},
		{
			"Keep the game's own HUD and menus. Everything else still installs.",
			new string[6] { "Conserva el HUD y los menús del juego. Lo demás se instala igual.", "Mantém o HUD e os menus do jogo. O resto ainda é instalado.", "Garde le HUD et les menus du jeu. Le reste s’installe quand même.", "Behält HUD und Menüs des Spiels. Alles andere wird trotzdem installiert.", "ゲーム本来のHUDとメニューのまま。他の項目はインストールされます。", "保留游戏自带的 HUD 和菜单，其他内容照常安装。" }
		},
		{
			"HUD Maker",
			new string[6] { "HUD Maker", "HUD Maker", "HUD Maker", "HUD Maker", "HUD Maker", "HUD Maker" }
		},
		{
			"Drag every HUD piece where you want it, resize it or hide it. Save up to 10 presets and they show up above.",
			new string[6] { "Arrastra cada pieza del HUD a donde quieras, cámbiale el tamaño u ocúltala. Guarda hasta 10 presets y aparecerán arriba.", "Arraste cada peça do HUD para onde quiser, redimensione ou oculte. Salve até 10 predefinições e elas aparecem acima.", "Placez chaque élément du HUD où vous voulez, redimensionnez-le ou masquez-le. Enregistrez jusqu’à 10 préréglages, ils apparaissent plus haut.", "Zieh jedes HUD-Teil dorthin, wo du es willst, ändere die Größe oder blende es aus. Bis zu 10 Vorlagen erscheinen oben in der Liste.", "HUDの各パーツを好きな場所へドラッグし、サイズ変更や非表示ができます。プリセットは10個まで保存でき、上に表示されます。", "把每个 HUD 元素拖到你想要的位置，调整大小或隐藏。最多保存 10 个预设，会显示在上方。" }
		},
		{
			"VHO layout",
			new string[6] { "Diseño VHO", "Layout VHO", "Disposition VHO", "VHO-Layout", "VHOレイアウト", "VHO 布局" }
		},
		{
			"Your own layout",
			new string[6] { "Tu propio diseño", "Seu próprio layout", "Votre disposition", "Dein eigenes Layout", "自分のレイアウト", "你自己的布局" }
		},
		{
			"Put every piece back where VHO has it. Undo works.",
			new string[6] { "Devuelve cada pieza a su sitio en VHO. Puedes deshacerlo.", "Coloca cada peça de volta no lugar do VHO. Dá para desfazer.", "Remet chaque élément à sa place VHO. Annulation possible.", "Setzt jedes Teil an den VHO-Platz zurück. Rückgängig geht.", "すべてのパーツをVHOの位置に戻します。元に戻すこともできます。", "把每个元素放回 VHO 的位置，可以撤销。" }
		},
		{
			"HUD opacity",
			new string[6] { "Opacidad del HUD", "Opacidade do HUD", "Opacité du HUD", "HUD-Deckkraft", "HUDの不透明度", "HUD 不透明度" }
		},
		{
			"Menu opacity",
			new string[6] { "Opacidad de los menús", "Opacidade dos menus", "Opacité des menus", "Menü-Deckkraft", "メニューの不透明度", "菜单不透明度" }
		},
		{
			"(experimental)",
			new string[6] { "(experimental)", "(experimental)", "(expérimental)", "(experimentell)", "（実験的）", "（实验性）" }
		},
		{
			"Fades the whole driving HUD, from solid down to invisible. Pop-ups and menus stay visible.",
			new string[6] { "Atenúa todo el HUD de conducción, de opaco a invisible. Los avisos y menús siguen visibles.", "Suaviza todo o HUD de direção, de sólido a invisível. Avisos e menus continuam visíveis.", "Estompe tout le HUD de conduite, d’opaque à invisible. Les messages et menus restent visibles.", "Blendet das ganze Fahr-HUD ab, von deckend bis unsichtbar. Meldungen und Menüs bleiben sichtbar.", "走行中のHUD全体を、不透明から完全な透明まで調整します。ポップアップとメニューは表示されたままです。", "调整整个驾驶 HUD，从完全不透明到不可见。弹窗和菜单保持可见。" }
		},
		{
			"Fades the dark panels in the menus and keeps the text solid. Stops at 30% so you can always find your way back. Needs the VHO HUD or Pause list.",
			new string[6] { "Atenúa los paneles oscuros de los menús y deja el texto opaco. Se detiene en el 30 % para que siempre puedas volver. Requiere el HUD de VHO o la pausa en lista. ", "Suaviza os painéis escuros dos menus e mantém o texto sólido. Para em 30% para você sempre achar o caminho de volta. Requer o HUD do VHO ou a pausa em lista.  ", "Estompe les panneaux sombres des menus et garde le texte net. S’arrête à 30 % pour toujours s’y retrouver. Nécessite le HUD VHO ou la pause en liste. ", "Blendet die dunklen Flächen der Menüs ab, der Text bleibt deckend. Stoppt bei 30 %, damit du immer zurückfindest. Braucht das VHO-HUD oder das Listenmenü.", "メニューの暗いパネルを薄くし、文字はそのままにします。迷わないよう30%までです。VHO HUD またはリスト型ポーズが必要です。", "淡化菜单中的深色面板，文字保持清晰。最低 30%，方便你随时返回。需要 VHO HUD 或列表暂停。" }
		},
		{
			"Stock menus",
			new string[6] { "Menús originales", "Menus originais", "Menus d’origine", "Original-Menüs", "標準メニュー", "原版菜单" }
		},
		{
			"The game's own menu layout. With the VHO HUD on, it gets the dark VHO look.",
			new string[6] { "La disposición de menús del juego. Con el HUD de VHO adopta el aspecto oscuro de VHO.", "O layout de menus do próprio jogo. Com o HUD do VHO, recebe o visual escuro do VHO.", "La disposition des menus du jeu. Avec le HUD VHO, elle prend le style sombre de VHO.", "Der Menüaufbau des Spiels. Mit VHO-HUD bekommt er den dunklen VHO-Look.", "ゲーム本来のメニュー配置です。VHO HUD をオンにすると、ダークなVHOデザインになります。", "游戏自带的菜单布局。启用 VHO HUD 后会换成 VHO 深色外观。" }
		},
		{
			"Pause list",
			new string[6] { "Pausa en lista", "Pausa em lista ", "Pause en liste", "Listenmenü", "リスト型ポーズ", "列表暂停" }
		},
		{
			"The pause menu and the garage open as lists on the left. Settings and pop-ups are the game's own.   ",
			new string[6] { "La pausa y el garaje se abren como listas a la izquierda. Ajustes y avisos son los del juego.           ", "A pausa e a garagem abrem como listas à esquerda. Ajustes e avisos são os do próprio jogo.           ", "La pause et le garage s’ouvrent en liste à gauche. Réglages et messages sont ceux du jeu.                ", "Pausemenü und Garage öffnen links als Liste. Einstellungen und Meldungen kommen vom Spiel.        ", "ポーズとガレージは左側にリスト表示。設定などは元のままです。                         ", "暂停和车库在左侧以列表打开，其余用游戏原版。            " }
		},
		{
			"Smoked tails",
			new string[6] { "Pilotos ahumados", "Lanternas fumê", "Feux fumés", "Getönte Rückleuchten", "スモークテール", "熏黑尾灯" }
		},
		{
			"Dark tail lights for 8 cars. They still light up.",
			new string[6] { "Pilotos traseros oscuros para 8 coches. Siguen encendiéndose.", "Lanternas escuras para 8 carros. Elas ainda acendem.", "Feux arrière sombres pour 8 voitures. Ils s’allument toujours.", "Dunkle Rückleuchten für 8 Autos. Sie leuchten weiterhin.", "8台の車のテールライトを暗くします。点灯はします。", "为 8 辆车换上深色尾灯，仍会亮起。" }
		},
		{
			"Dark interiors",
			new string[6] { "Interiores oscuros", "Interiores escuros", "Intérieurs sombres", "Dunkle Innenräume", "ダークインテリア", "深色内饰" }
		},
		{
			"Black cabins for 6 cars.",
			new string[6] { "Habitáculos negros para 6 coches.", "Cabines pretas para 6 carros.", "Habitacles noirs pour 6 voitures.", "Schwarze Innenräume für 6 Autos.", "6台の車の内装を黒にします。", "为 6 辆车换上黑色内饰。" }
		},
		{
			"{0} of {1} installed",
			new string[6] { "{0} de {1} instalados", "{0} de {1} instalados", "{0} sur {1} installés", "{0} von {1} installiert", "{1}台中{0}台", "已安装 {0} / {1}" }
		},
		{
			"{0} of these cars already have this look from another mod.",
			new string[6] { "{0} de estos coches ya tienen este aspecto por otro mod.", "{0} destes carros já têm esse visual por outro mod.", "{0} de ces voitures ont déjà ce style grâce à un autre mod.", "{0} dieser Autos haben den Look schon durch einen anderen Mod.", "このうち{0}台は別のMODで既に同じ見た目です。", "其中 {0} 辆已由其他模组改成此外观。" }
		},
		{
			"Another mod changed these cars, so they stay as they are:",
			new string[6] { "Otro mod cambió estos coches, así que se quedan como están:", "Outro mod alterou estes carros, então eles ficam como estão:", "Un autre mod a modifié ces voitures, elles restent telles quelles :", "Ein anderer Mod hat diese Autos geändert, sie bleiben so:", "別のMODが変更しているため、次の車はそのままにします:", "其他模组改过这些车，因此保持不变：" }
		},
		{
			"Splash screen",
			new string[6] { "Pantalla de arranque", "Tela de abertura", "Écran de démarrage", "Startbild", "起動画像", "启动画面" }
		},
		{
			"mod.splash",
			new string[6] { "La imagen que muestra Windows mientras arranca FH6. Arte del club o la tuya.", "A imagem que o Windows mostra enquanto o FH6 inicia. Arte do clube ou a sua.", "L’image affichée par Windows au lancement de FH6. Celle du club ou la vôtre.", "Das Bild, das Windows beim Start von FH6 zeigt. Club-Motiv oder dein eigenes.", "FH6の起動中にWindowsが表示する画像です。クラブの画像か自分の画像を使えます。", "FH6 启动时 Windows 显示的图片。可用俱乐部图片或自己的图片。" }
		},
		{
			"Any size works. VHO crops it to fit and keeps a copy.",
			new string[6] { "Vale cualquier tamaño. VHO la recorta y guarda una copia.", "Qualquer tamanho serve. O VHO recorta e guarda uma cópia.", "Toutes les tailles conviennent. VHO recadre l’image et en garde une copie.", "Jede Größe geht. VHO schneidet das Bild zu und behält eine Kopie.", "どんなサイズでも使えます。VHOが切り抜いて、コピーを保存します。", "任何尺寸都可以。VHO 会裁剪并保留一份副本。" }
		},
		{
			"Custom loader icon",
			new string[6] { "Icono de carga propio", "Ícone de carregamento próprio", "Icône de chargement perso", "Eigenes Lade-Symbol", "カスタム読み込みアイコン", "自定义加载图标" }
		},
		{
			"mod.logo",
			new string[6] { "La pequeña animación mientras carga el juego. Incluye ViBunny Kisses. Desmarca para usar la del juego.", "A pequena animação enquanto o jogo carrega. Vem com ViBunny Kisses. Desmarque para usar a do jogo.", "La petite animation pendant le chargement. Livrée avec ViBunny Kisses. Décochez pour celle du jeu.", "Die kleine Animation beim Laden. ViBunny Kisses ist dabei. Abwählen für die des Spiels.", "ロード中の小さなアニメーションです。ViBunny Kisses 付き。チェックを外すとゲーム本来のものになります。", "游戏加载时的小动画。自带 ViBunny Kisses。取消勾选则使用游戏自带的。" }
		},
		{
			"Use ViBunny",
			new string[6] { "Usar ViBunny", "Usar ViBunny", "Utiliser ViBunny", "ViBunny nehmen", "ViBunny を使う", "使用 ViBunny" }
		},
		{
			"A short looping Bink 2 file (.bk2) with a clear background, up to 24 MB.",
			new string[6] { "Un archivo Bink 2 (.bk2) corto en bucle con fondo transparente, hasta 24 MB.", "Um arquivo Bink 2 (.bk2) curto em loop com fundo transparente, até 24 MB.", "Un court fichier Bink 2 (.bk2) en boucle à fond transparent, 24 Mo maximum.", "Eine kurze Bink-2-Schleife (.bk2) mit durchsichtigem Hintergrund, bis 24 MB.", "背景が透明な短いループの Bink 2 ファイル（.bk2）、24 MBまで。", "背景透明的短循环 Bink 2 文件（.bk2），最大 24 MB。" }
		},
		{
			"Choose a loader icon",
			new string[6] { "Elige un icono de carga", "Escolha um ícone de carregamento", "Choisir une icône de chargement", "Lade-Symbol wählen", "読み込みアイコンを選ぶ", "选择加载图标" }
		},
		{
			"Loader icon saved. Press APPLY to use it.",
			new string[6] { "Icono guardado. Pulsa APLICAR para usarlo.", "Ícone salvo. Pressione APLICAR para usá-lo.", "Icône enregistrée. Appuyez sur APPLIQUER pour l’utiliser.", "Lade-Symbol gespeichert. Mit ANWENDEN wird es benutzt.", "アイコンを保存しました。「適用」を押すと使えます。", "图标已保存。按“应用”即可使用。" }
		},
		{
			"Choose the file again.",
			new string[6] { "Elige el archivo de nuevo.", "Escolha o arquivo novamente.", "Choisissez à nouveau le fichier.", "Wähle die Datei noch einmal.", "ファイルをもう一度選んでください。", "请重新选择文件。" }
		},
		{
			"Choose a finished Bink 2 video (.bk2).",
			new string[6] { "Elige un video Bink 2 terminado (.bk2).", "Escolha um vídeo Bink 2 finalizado (.bk2).", "Choisissez une vidéo Bink 2 terminée (.bk2).", "Wähle ein fertiges Bink-2-Video (.bk2).", "完成した Bink 2 動画（.bk2）を選んでください。", "请选择完整的 Bink 2 视频（.bk2）。" }
		},
		{
			"That file is too big. Up to {0} MB works here.",
			new string[6] { "Ese archivo es demasiado grande. Aquí el máximo es {0} MB.", "Esse arquivo é grande demais. Aqui o limite é {0} MB.", "Ce fichier est trop gros. {0} Mo maximum ici.", "Die Datei ist zu groß. Hier gehen bis zu {0} MB.", "ファイルが大きすぎます。ここでは{0} MBまでです。", "文件太大。此处最大 {0} MB。" }
		},
		{
			"Loading pictures",
			new string[6] { "Imágenes de carga", "Imagens de carregamento", "Images de chargement", "Ladebilder", "ロード画像", "加载图片" }
		},
		{
			"Plain black until you add your own. Up to three take turns. Any size works, 3840 x 2160 looks best.",
			new string[6] { "Negro liso hasta que añadas las tuyas. Se alternan hasta tres. Vale cualquier tamaño; 3840 x 2160 se ve mejor.", "Preto liso até você adicionar as suas. Até três se alternam. Qualquer tamanho serve; 3840 x 2160 fica melhor.", "Fond noir tant que vous n’en ajoutez pas. Jusqu’à trois en alternance. Toutes tailles, 3840 x 2160 est l’idéal.", "Schlicht schwarz, bis du eigene nimmst. Bis zu drei wechseln sich ab. Jede Größe geht, 3840 x 2160 sieht am besten aus.", "追加するまでは真っ黒です。3枚まで交互に表示します。どのサイズでも使えますが、3840 x 2160 が最適です。", "添加图片前为纯黑色。最多三张轮流显示。任何尺寸都可以，3840 x 2160 效果最好。" }
		},
		{
			"These need the VHO HUD. Pick a preset under HUD to use them.",
			new string[6] { "Necesitan el HUD de VHO. Elige un preset en HUD para usarlas.", "Elas precisam do HUD do VHO. Escolha uma predefinição em HUD para usá-las.", "Elles nécessitent le HUD VHO. Choisissez un préréglage sous HUD.", "Dafür brauchst du das VHO-HUD. Wähle unter HUD eine Vorlage.", "VHO HUD が必要です。HUDタブでプリセットを選んでください。", "需要 VHO HUD。请在 HUD 中选择一个预设。" }
		},
		{
			"Loading video is on, so it plays instead of these.",
			new string[6] { "El video de carga está activado y se muestra en su lugar.", "O vídeo de carregamento está ligado e aparece no lugar delas.", "La vidéo de chargement est activée et les remplace.", "Das Ladevideo ist an und läuft statt der Bilder.", "ロード動画がオンのため、画像の代わりに再生されます。", "加载视频已开启，会代替图片播放。" }
		},
		{
			"Picture {0}",
			new string[6] { "Imagen {0}", "Imagem {0}", "Image {0}", "Bild {0}", "画像 {0}", "图片 {0}" }
		},
		{
			"Clear",
			new string[6] { "Quitar", "Limpar", "Retirer", "Entfernen", "クリア", "清除" }
		},
		{
			"Loading picture saved. Press APPLY to use it.",
			new string[6] { "Imagen guardada. Pulsa APLICAR para usarla.", "Imagem salva. Pressione APLICAR para usá-la.", "Image enregistrée. Appuyez sur APPLIQUER pour l’utiliser.", "Bild gespeichert. Mit ANWENDEN wird es benutzt.", "画像を保存しました。「適用」を押すと使えます。", "图片已保存。按“应用”即可使用。" }
		},
		{
			"That picture's size won't work. Try one around 3840 x 2160.",
			new string[6] { "El tamaño de esa imagen no sirve. Prueba con una de unos 3840 x 2160.", "O tamanho dessa imagem não serve. Tente uma de cerca de 3840 x 2160.", "La taille de cette image ne convient pas. Essayez environ 3840 x 2160.", "Die Größe des Bildes passt nicht. Nimm eines um 3840 x 2160.", "この画像サイズは使えません。3840 x 2160 前後を試してください。", "该图片尺寸不可用。请尝试约 3840 x 2160 的图片。" }
		},
		{
			"Loading video",
			new string[6] { "Video de carga", "Vídeo de carregamento", "Vidéo de chargement", "Ladevideo", "ロード動画", "加载视频" }
		},
		{
			"mod.loadvideo",
			new string[6] { "Tu propio video en cada pantalla de carga, en lugar de imágenes.", "Seu próprio vídeo em cada tela de carregamento, em vez de imagens.", "Votre vidéo sur chaque écran de chargement, à la place des images.", "Dein eigenes Video auf jedem Ladebildschirm, statt Bildern.", "すべてのロード画面で、画像の代わりに自分の動画を再生します。", "在每个加载画面播放你自己的视频，代替图片。" }
		},
		{
			"Menu video",
			new string[6] { "Video del menú", "Vídeo do menu", "Vidéo du menu", "Menüvideo", "メニュー動画", "菜单视频" }
		},
		{
			"mod.startvideo",
			new string[6] { "Tu propio video detrás de la pantalla de inicio.", "Seu próprio vídeo atrás da tela inicial.", "Votre vidéo derrière l’écran d’accueil.", "Dein eigenes Video hinter dem Startbildschirm.", "スタート画面の背景に自分の動画を再生します。", "在开始画面背后播放你自己的视频。" }
		},
		{
			"One Bink 2 video (.bk2) for the start screen.",
			new string[6] { "Un video Bink 2 (.bk2) para la pantalla de inicio.", "Um vídeo Bink 2 (.bk2) para a tela inicial.", "Une vidéo Bink 2 (.bk2) pour l’écran d’accueil.", "Ein Bink-2-Video (.bk2) für den Startbildschirm.", "スタート画面用の Bink 2 動画（.bk2）を1本。", "用于开始画面的一个 Bink 2 视频（.bk2）。" }
		},
		{
			"One Bink 2 video (.bk2) for every loading screen. It plays instead of the pictures.",
			new string[6] { "Un video Bink 2 (.bk2) para todas las pantallas de carga. Sustituye a las imágenes.", "Um vídeo Bink 2 (.bk2) para todas as telas de carregamento. Substitui as imagens.", "Une vidéo Bink 2 (.bk2) pour tous les écrans de chargement. Elle remplace les images.", "Ein Bink-2-Video (.bk2) für alle Ladebildschirme. Es läuft statt der Bilder.", "すべてのロード画面用の Bink 2 動画（.bk2）を1本。画像の代わりに再生されます。", "用于所有加载画面的一个 Bink 2 视频（.bk2），代替图片播放。" }
		},
		{
			"Choose a menu video",
			new string[6] { "Elige un video del menú", "Escolha um vídeo do menu", "Choisir une vidéo de menu", "Menüvideo wählen", "メニュー動画を選ぶ", "选择菜单视频" }
		},
		{
			"Choose a loading video",
			new string[6] { "Elige un video de carga", "Escolha um vídeo de carregamento", "Choisir une vidéo de chargement", "Ladevideo wählen", "ロード動画を選ぶ", "选择加载视频" }
		},
		{
			"Your own video",
			new string[6] { "Tu propio video", "Seu próprio vídeo", "Votre vidéo", "Dein eigenes Video", "自分の動画", "你自己的视频" }
		},
		{
			"Video pack found beside VHO",
			new string[6] { "Paquete de video encontrado junto a VHO", "Pacote de vídeo encontrado ao lado do VHO", "Pack vidéo trouvé à côté de VHO", "Videopaket neben VHO gefunden", "VHOの隣に動画パックがあります", "在 VHO 旁找到视频包" }
		},
		{
			"Installed earlier. Uncheck to remove.",
			new string[6] { "Instalado antes. Desmarca para quitarlo.", "Instalado antes. Desmarque para remover.", "Installée auparavant. Décochez pour la retirer.", "Schon installiert. Abwählen entfernt es.", "以前インストール済み。チェックを外すと削除します。", "此前已安装。取消勾选即可移除。" }
		},
		{
			"No video chosen yet.",
			new string[6] { "Aún no hay video.", "Nenhum vídeo escolhido ainda.", "Aucune vidéo choisie.", "Noch kein Video gewählt.", "動画はまだ選ばれていません。", "尚未选择视频。" }
		},
		{
			"Copying your video. Big files take a moment.",
			new string[6] { "Copiando tu video. Los archivos grandes tardan un poco.", "Copiando seu vídeo. Arquivos grandes demoram um pouco.", "Copie de votre vidéo. Les gros fichiers prennent un moment.", "Dein Video wird kopiert. Große Dateien dauern etwas.", "動画をコピーしています。大きいファイルは少し時間がかかります。", "正在复制视频。大文件需要一点时间。" }
		},
		{
			"Video saved. Press APPLY to use it.",
			new string[6] { "Video guardado. Pulsa APLICAR para usarlo.", "Vídeo salvo. Pressione APLICAR para usá-lo.", "Vidéo enregistrée. Appuyez sur APPLIQUER pour l’utiliser.", "Video gespeichert. Mit ANWENDEN wird es benutzt.", "動画を保存しました。「適用」を押すと使えます。", "视频已保存。按“应用”即可使用。" }
		},
		{
			"SAVED CONFIGS",
			new string[6] { "CONFIGURACIONES GUARDADAS", "CONFIGURAÇÕES SALVAS", "CONFIGS ENREGISTRÉES", "GESPEICHERTE SETUPS", "保存した構成", "已保存的配置" }
		},
		{
			"Your whole setup: HUD, map, menus, cars, pictures and extras. Loading one only sets the picks. Nothing changes in the game until you press APPLY.",
			new string[6] { "Toda tu configuración: HUD, mapa, menús, coches, imágenes y extras. Cargar una solo marca las opciones. Nada cambia en el juego hasta pulsar APLICAR.", "Toda a sua configuração: HUD, mapa, menus, carros, imagens e extras. Carregar só marca as opções. Nada muda no jogo até pressionar APLICAR.", "Toute votre config : HUD, carte, menus, voitures, images et extras. La charger ne fait que cocher les choix. Rien ne change dans le jeu avant APPLIQUER.", "Dein ganzes Setup: HUD, Karte, Menüs, Autos, Bilder und Extras. Laden setzt nur die Auswahl. Im Spiel ändert sich erst etwas mit ANWENDEN.", "HUD、マップ、メニュー、車、画像、その他すべての設定です。読み込んでも選択が変わるだけで、「適用」を押すまでゲームは変わりません。", "你的整套设置：HUD、地图、菜单、车辆、图片和其他选项。载入只会更改勾选，按“应用”前游戏不会改变。" }
		},
		{
			"Nothing saved yet. VHO keeps your last two after each APPLY.",
			new string[6] { "Aún no hay nada guardado. VHO conserva las dos últimas tras cada APLICAR.", "Nada salvo ainda. O VHO guarda as duas últimas após cada APLICAR.", "Rien d’enregistré. VHO garde les deux dernières après chaque APPLIQUER.", "Noch nichts gespeichert. VHO behält die letzten zwei nach jedem ANWENDEN.", "まだ保存されていません。「適用」のたびに直近2つを残します。", "尚未保存。每次“应用”后 VHO 会保留最近两份。" }
		},
		{
			"Last saved config",
			new string[6] { "Última configuración guardada", "Última configuração salva", "Dernière config enregistrée", "Letztes Setup", "最後に保存した構成", "上次保存的配置" }
		},
		{
			"The one before it",
			new string[6] { "La anterior", "A anterior", "La précédente", "Das davor", "その前の構成", "再上一次" }
		},
		{
			"Name for this config",
			new string[6] { "Nombre para esta configuración", "Nome para esta configuração", "Nom de cette config", "Name für dieses Setup", "この構成の名前", "此配置的名称" }
		},
		{
			"Save picks",
			new string[6] { "Guardar selección", "Salvar seleção", "Enregistrer les choix", "Auswahl speichern", "選択を保存", "保存选择" }
		},
		{
			"Load",
			new string[6] { "Cargar", "Carregar", "Charger", "Laden", "読み込む", "载入" }
		},
		{
			"Delete",
			new string[6] { "Eliminar", "Excluir", "Supprimer", "Löschen", "削除", "删除" }
		},
		{
			"Config saved.",
			new string[6] { "Configuración guardada.", "Configuração salva.", "Config enregistrée.", "Setup gespeichert.", "構成を保存しました。", "配置已保存。" }
		},
		{
			"Config loaded. Check your picks, then press APPLY.",
			new string[6] { "Configuración cargada. Revisa la selección y pulsa APLICAR.", "Configuração carregada. Confira a seleção e pressione APLICAR.", "Config chargée. Vérifiez vos choix, puis APPLIQUER.", "Setup geladen. Prüf die Auswahl, dann ANWENDEN.", "構成を読み込みました。選択を確認して「適用」を押してください。", "配置已载入。检查选择后按“应用”。" }
		},
		{
			"That saved config can't be read.",
			new string[6] { "Esa configuración guardada no se puede leer.", "Não foi possível ler essa configuração salva.", "Cette config enregistrée est illisible.", "Dieses Setup lässt sich nicht lesen.", "この構成は読み込めません。", "无法读取该配置。" }
		},
		{
			"Use a name of up to 24 characters.",
			new string[6] { "Usa un nombre de hasta 24 caracteres.", "Use um nome de até 24 caracteres.", "Utilisez un nom de 24 caractères maximum.", "Nimm einen Namen mit höchstens 24 Zeichen.", "24文字以内の名前にしてください。", "名称最多 24 个字符。" }
		},
		{
			"You can keep up to {0}. Delete one first.",
			new string[6] { "Puedes guardar hasta {0}. Elimina una primero.", "Você pode manter até {0}. Exclua uma primeiro.", "Vous pouvez en garder {0}. Supprimez-en une d’abord.", "Du kannst bis zu {0} behalten. Lösch zuerst eins.", "保存できるのは{0}個までです。先に1つ削除してください。", "最多保留 {0} 个。请先删除一个。" }
		},
		{
			"The suggested setup is picked. Change what you like, then press APPLY.",
			new string[6] { "La configuración recomendada está marcada. Cambia lo que quieras y pulsa APLICAR.", "A configuração sugerida está marcada. Mude o que quiser e pressione APLICAR.", "La config conseillée est cochée. Changez ce que vous voulez, puis APPLIQUER.", "Das empfohlene Setup ist ausgewählt. Ändere, was du willst, dann ANWENDEN.", "おすすめの構成を選んであります。好みに変更して「適用」を押してください。", "已选好推荐设置。按喜好修改后按“应用”。" }
		},
		{
			"Your saved picks are back. Press APPLY when ready.",
			new string[6] { "Tu selección guardada está de vuelta. Pulsa APLICAR cuando quieras.", "Sua seleção salva voltou. Pressione APLICAR quando quiser.", "Vos choix enregistrés sont de retour. Appuyez sur APPLIQUER quand vous voulez.", "Deine gespeicherte Auswahl ist wieder da. ANWENDEN, wenn du bereit bist.", "保存した選択を復元しました。準備ができたら「適用」を押してください。", "已恢复保存的选择。准备好后按“应用”。" }
		},
		{
			"Windows blocks the game folder",
			new string[6] { "Windows bloquea la carpeta del juego", "O Windows bloqueia a pasta do jogo", "Windows bloque le dossier du jeu", "Windows sperrt den Spielordner", "Windowsがゲームフォルダーへの書き込みを拒否しています", "Windows 阻止写入游戏文件夹" }
		},
		{
			"Cancel and return",
			new string[6] { "Cancelar y volver", "Cancelar e voltar", "Annuler et revenir", "Abbrechen und zurück", "キャンセルして戻る", "取消并返回" }
		},
		{
			"Save, close, run as admin",
			new string[6] { "Guardar, cerrar y abrir como administrador", "Salvar, fechar e abrir como administrador", "Enregistrer, fermer, rouvrir en administrateur", "Speichern, schließen, als Admin öffnen", "保存して閉じ、管理者として開く", "保存、关闭并以管理员身份运行" }
		},
		{
			"Your account can't change files there. VHO can save your picks and open again as admin.",
			new string[6] { "Tu cuenta no puede cambiar archivos ahí. VHO puede guardar tu selección y abrirse como administrador.", "Sua conta não pode alterar arquivos lá. O VHO pode salvar sua seleção e abrir como administrador.", "Votre compte ne peut pas y modifier de fichiers. VHO peut enregistrer vos choix et se rouvrir en administrateur.", "Dein Konto darf dort keine Dateien ändern. VHO kann deine Auswahl speichern und als Admin neu starten.", "このアカウントではファイルを変更できません。選択を保存し、管理者として開き直せます。", "你的账户无法更改那里的文件。VHO 可以保存选择并以管理员身份重新打开。" }
		},
		{
			"VHO already runs as admin, so another program or the folder's own settings are in the way. Check the folder, then try again.",
			new string[6] { "VHO ya se ejecuta como administrador, así que lo impide otro programa o los permisos de la carpeta. Revísala e inténtalo de nuevo.", "O VHO já roda como administrador, então outro programa ou as permissões da pasta estão impedindo. Verifique a pasta e tente de novo.", "VHO est déjà administrateur : un autre programme ou les droits du dossier bloquent. Vérifiez le dossier, puis réessayez.", "VHO läuft schon als Admin, also blockieren ein anderes Programm oder die Ordnerrechte. Prüf den Ordner und versuch es noch einmal.", "VHOは既に管理者として実行中です。別のプログラムかフォルダーの設定が原因です。確認してからもう一度試してください。", "VHO 已以管理员身份运行，可能是其他程序或文件夹权限所致。请检查文件夹后重试。" }
		},
		{
			"Windows didn't give permission. Your picks are saved.",
			new string[6] { "Windows no dio permiso. Tu selección está guardada.", "O Windows não deu permissão. Sua seleção está salva.", "Windows n’a pas donné l’autorisation. Vos choix sont enregistrés.", "Windows hat die Erlaubnis nicht erteilt. Deine Auswahl ist gespeichert.", "Windowsの許可が得られませんでした。選択は保存してあります。", "Windows 未授予权限。你的选择已保存。" }
		},
		{
			"Unrecognized start screen. Turn off Menu video under Custom to use the VHO HUD.",
			new string[6] { "Pantalla de inicio desconocida. Desactiva Video del menú en Personalizar para usar el HUD de VHO.", "Tela inicial desconhecida. Desligue o Vídeo do menu em Personalizar para usar o HUD do VHO.", "Écran d’accueil inconnu. Désactivez la vidéo du menu sous Perso pour utiliser le HUD VHO.", "Unbekannter Startbildschirm. Schalte das Menüvideo unter Eigenes aus, um das VHO-HUD zu nutzen.", "不明なスタート画面です。VHO HUD を使うには、カスタムのメニュー動画をオフにしてください。", "无法识别的开始画面。请在自定义中关闭菜单视频以使用 VHO HUD。" }
		}
	};

	private static string HomeDir
	{
		get
		{
			if (!TestMode)
			{
				return ExeDir;
			}
			return Environment.GetEnvironmentVariable("VML_DATA") ?? System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Root.TrimEnd('\\', '/')), "vml-lite-test");
		}
	}

	private static string PointerFile
	{
		get
		{
			if (Root != null)
			{
				return System.IO.Path.Combine(Root, "mediapc", "VML-Lite.folder.txt");
			}
			return null;
		}
	}

	private static string DataDir
	{
		get
		{
			return resolvedDir ?? (resolvedDir = ResolveDir());
		}
	}

	private static string BuildNumber
	{
		get
		{
			using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ver"))
			{
				return (stream == null) ? "dev" : new StreamReader(stream).ReadToEnd().Trim();
			}
		}
	}

	private static string Build
	{
		get
		{
			return "build " + BuildNumber;
		}
	}

	private static string StateFile
	{
		get
		{
			return System.IO.Path.Combine(DataDir, "VML-Lite.state.txt");
		}
	}

	private static string BackupDir
	{
		get
		{
			return System.IO.Path.Combine(DataDir, "VML-Lite backups");
		}
	}

	private static double CardGrow
	{
		get
		{
			return Math.Max(0.8, Math.Min(1.08, (LayoutWidth / 2.0 - 542.3 - 24.0) / 625.8));
		}
	}

	private static double BehindTop
	{
		get
		{
			return 8.0 + 136.9 * CardGrow;
		}
	}

	private static double StatusTop
	{
		get
		{
			return 196.81500000000003;
		}
	}

	private static double LayoutWidth
	{
		get
		{
			return Math.Max(1920.0, Math.Min(6400.0, ScreenAspect() * 1600.0));
		}
	}

	private static string RecoveryDir
	{
		get
		{
			return System.IO.Path.Combine(DataDir, "HUD Backups");
		}
	}

	private static Dictionary<string, string> LandmarkHashes
	{
		get
		{
			if (!(ActiveStyle == "mixed"))
			{
				if (!(ActiveStyle == "industrialhd"))
				{
					return industrialLandmarks;
				}
				return industrialHdLandmarks;
			}
			return mixedLandmarks;
		}
	}

	private static Dictionary<string, string> DetailHashes
	{
		get
		{
			if (!(ActiveStyle == "mixed"))
			{
				if (!(ActiveStyle == "industrialhd"))
				{
					return industrialDetails;
				}
				return industrialHdDetails;
			}
			return mixedDetails;
		}
	}

	private static string SavedPathFile
	{
		get
		{
			return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "gamepath.txt");
		}
	}

	private static string SplashFolder
	{
		get
		{
			return System.IO.Path.Combine(DataDir, "Splash Images");
		}
	}

	private static string LanguageFile
	{
		get
		{
			return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "language.txt");
		}
	}

	private static string MediaDir
	{
		get
		{
			return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "media");
		}
	}

	private static string MusicOffFile
	{
		get
		{
			return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "music-off.txt");
		}
	}

	private static string Pc
	{
		get
		{
			if (!TestMode)
			{
				return Environment.MachineName;
			}
			return Environment.GetEnvironmentVariable("VML_PC") ?? Environment.MachineName;
		}
	}

	private static string SpareDir
	{
		get
		{
			if (Root == null)
			{
				return null;
			}
			if (TestMode)
			{
				return Environment.GetEnvironmentVariable("VML_SPARE");
			}
			return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "records", RootKey());
		}
	}

	private static string AsideDir
	{
		get
		{
			return System.IO.Path.Combine(DataDir, "Set aside", asideStamp);
		}
	}

	private static IEnumerable<string> TirePaths
	{
		get
		{
			return Sidewalls[0].Select((VehicleFile file) => "mediapc/cars/_library/Materials/" + file.Member);
		}
	}

	private static IEnumerable<string> CarExtras
	{
		get
		{
			return TirePaths.Concat(new string[1] { CarSettings });
		}
	}

	private static bool FreshStart
	{
		get
		{
			if (Root != null && !Lost)
			{
				return !State.Keys.Any((string k) => InPlace(k) || k == "cfg|map" || k == "cfg|specialLayout1" || k == "cfg|specialDraft1");
			}
			return false;
		}
	}

	private static string SpinnerFolder
	{
		get
		{
			return System.IO.Path.Combine(DataDir, "Loader Icon");
		}
	}

	private static string PictureFolder
	{
		get
		{
			return System.IO.Path.Combine(DataDir, "Loading Pictures");
		}
	}

	private static string PicksFile
	{
		get
		{
			return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "VML-Lite", "picks.txt");
		}
	}

	private static bool IsAdmin
	{
		get
		{
			using (WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent())
			{
				return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
			}
		}
	}

	private static event Action LanguageChanged;

	[STAThread]
	private static int Main(string[] args)
	{
		string text = Arg(args, "--test");
		string text2 = Arg(args, "--log");
		string text3 = Arg(args, "--png");
		Root = Arg(args, "--root");
		if (Arg(args, "--aspect") != null)
		{
			AspectOverride = double.Parse(Arg(args, "--aspect"), CultureInfo.InvariantCulture);
		}
		if (Arg(args, "--uiscale") != null)
		{
			UiOverride = int.Parse(Arg(args, "--uiscale"));
		}
		if (Root != null)
		{
			Root = System.IO.Path.GetFullPath(Root);
		}
		TestMode = Root != null && text != null;
		Headless = text3 != null;
		PicksArg = Arg(args, "--picks");
		if (Arg(args, "--after") != null)
		{
			WaitFor(Arg(args, "--after"));
		}
		if (text != null && text != "find" && (!TestMode || !File.Exists(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Root), ".vml-test-root")) || !File.Exists(System.IO.Path.Combine(Root, "forzahorizon6.exe")) || new FileInfo(System.IO.Path.Combine(Root, "forzahorizon6.exe")).Length != 0))
		{
			return 64;
		}
		if (text != "find" && !Headless && !FirstWindow())
		{
			if (!TestMode)
			{
				ReadLanguage(args);
			}
			return Fail(T("VHO is already open. Use that window."), text2);
		}
		if (TestMode)
		{
			Directory.CreateDirectory(DataDir);
		}
		LoadPayload();
		foreach (Mod mod in Mods)
		{
			foreach (string file in mod.Files)
			{
				if (!AllowedVehicle(mod, file) && (mod.Id != CarId || !CarExtras.Contains(file)) && !(file == "media/audio/fmodbanks/GLB_RadioPressStart.assets.bank") && !Splash.Contains(file) && (!Allowed.Contains(System.IO.Path.GetExtension(file).ToLowerInvariant()) || !file.StartsWith("mediapc/")))
				{
					return Fail("Refusing to run: unexpected file in the package: " + file, text2);
				}
			}
		}
		if (text == "find")
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text4 = Arg(args, "--scan");
			stringBuilder.AppendLine("find: " + ((text4 != null) ? FindIn(text4.Split(';')) : FindGame()));
			if (Arg(args, "--pick") != null)
			{
				stringBuilder.AppendLine("pick: " + GameDir(Arg(args, "--pick")));
			}
			if (text2 != null)
			{
				File.WriteAllText(text2, stringBuilder.ToString());
			}
			else
			{
				Console.Write(stringBuilder);
			}
			return 0;
		}
		if (Root == null)
		{
			Root = FindGame();
		}
		try
		{
			LoadState();
			ReadMap();
			if (!Headless)
			{
				UpdateSpare();
			}
		}
		catch (Exception ex)
		{
			if (!TestMode)
			{
				ReadLanguage(args);
			}
			return Fail(T("VHO can't read its install record.") + "\n" + ex.Message, text2);
		}
		if (text != null)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			try
			{
				PendingMap = Arg(args, "--map") ?? PendingMap;
				PendingStyle = Arg(args, "--style") ?? PendingStyle;
				string text6 = Arg(args, "--layout");
				if (text6 != null)
				{
					Decode(text6);
					PendingLayout = text6;
				}
				TestPicks(args);
				if (text == "save-layout")
				{
					ReadLayout();
					SavePending(text6);
					stringBuilder2.AppendLine("Saved layout.");
				}
				if (text == "config")
				{
					stringBuilder2.AppendLine(TestConfig(args));
				}
				if (text == "editor" || text == "exercise")
				{
					new Application();
					Headless = true;
					ReadLanguage(args);
					W = BuildWindow();
					EditorPreview(text3, text == "exercise");
					stringBuilder2.AppendLine("Preview complete.");
				}
				switch (text)
				{
				case "install":
					stringBuilder2.AppendLine(Apply((from m in Mods
						where Listed(m) && m.Id != "fly4" && m.Id != "left4"
						select m.Id).ToList()));
					break;
				case "remove":
					stringBuilder2.AppendLine(Apply(new List<string>()));
					break;
				case "set":
					stringBuilder2.AppendLine(Apply((Arg(args, "--want") ?? "").Split(',').ToList()));
					break;
				}
				foreach (Mod mod2 in Mods)
				{
					stringBuilder2.AppendLine(mod2.Id + ": " + Status(mod2));
				}
			}
			catch (Exception ex2)
			{
				stringBuilder2.AppendLine("ERROR: " + ex2.Message);
				stringBuilder2.AppendLine(ex2.StackTrace);
			}
			if (text2 != null)
			{
				File.WriteAllText(text2, stringBuilder2.ToString());
			}
			return 0;
		}
		Application application = new Application();
		application.DispatcherUnhandledException += delegate(object sender, DispatcherUnhandledExceptionEventArgs e)
		{
			if (W != null && Busy(e.Exception))
			{
				e.Handled = true;
				SetStatus(e.Exception.Message);
			}
		};
		Headless = text3 != null;
		ReadLanguage(args);
		Window window = BuildWindow();
		if (text3 != null)
		{
			string text7 = Arg(args, "--tab");
			if (text7 != null)
			{
				ShowTab(text7.ToUpperInvariant());
			}
			if (Arg(args, "--scroll") != null)
			{
				PngScroll = double.Parse(Arg(args, "--scroll"), CultureInfo.InvariantCulture);
			}
			window.Left = -10000.0;
			window.ShowInTaskbar = false;
			window.WindowStartupLocation = WindowStartupLocation.Manual;
			if (Arg(args, "--sample") == "admin")
			{
				AskAdmin();
			}
			if (Arg(args, "--sample") == "busy")
			{
				Find<Grid>("Stage").IsEnabled = false;
				TraceActivity("Working...");
				TraceActivity("Checking game and backups");
				TraceActivity("Checking map files");
			}
			FrameworkElement frameworkElement = (FrameworkElement)window.Content;
			window.Content = null;
			frameworkElement.Resources.MergedDictionaries.Add(window.Resources);
			frameworkElement.Measure(new Size(984.0, 1081.0));
			frameworkElement.Arrange(new Rect(0.0, 0.0, 984.0, 1081.0));
			frameworkElement.UpdateLayout();
			if (PngScroll > 0.0)
			{
				Find<ScrollViewer>((text7 != null && text7.ToUpperInvariant() == "TOOLS") ? "ToolsScroll" : "ListScroll").ScrollToVerticalOffset(PngScroll);
				frameworkElement.UpdateLayout();
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(984, 1081, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(frameworkElement);
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
			using (FileStream stream = File.Create(text3))
			{
				pngBitmapEncoder.Save(stream);
			}
			return 0;
		}
		CloseWithGame();
		application.Run(window);
		if (LaunchRequested && !Headless && !TestMode)
		{
			StartRegisteredGame();
		}
		return 0;
	}

	private static bool HasLabSettings(string layout)
	{
		return layout.Split(';').Any((string x) => x.StartsWith("z:") || x.StartsWith("text:"));
	}

	private static bool Behind(Place[] a)
	{
		return a[BehindSlot].Changed;
	}

	private static bool Reserve(Place[] a)
	{
		if (Behind(a))
		{
			return a[BehindSlot].Visible;
		}
		return false;
	}

	private static int Slot(Place[] a, int i)
	{
		if (i != 4 || !Behind(a))
		{
			return i;
		}
		return BehindSlot;
	}

	private static double DriftTop(Place[] a)
	{
		if (!Reserve(a))
		{
			return StatusTop + 14.0;
		}
		return BehindTop + (double)a[BehindSlot].Y + 106.6 * DriftRatio(a);
	}

	private static double DriftRatio(Place[] a)
	{
		if (!Reserve(a))
		{
			return 1.0;
		}
		return (double)a[BehindSlot].Size * 0.01 * CardGrow;
	}

	private static double DriftRight(Place[] a)
	{
		return 10 - (Reserve(a) ? a[BehindSlot].X : 0);
	}

	private static Point NoticeSpot(Place list)
	{
		double num = (double)list.Size * 0.01;
		double num2 = 10 + list.X;
		double num3 = 725.1225 + (double)list.Y - 642.0 * num;
		double num4 = 507.17333333333335 * num;
		if (num3 - 123.7 * num >= 8.0)
		{
			return new Point(num2, num3 - 123.7 * num);
		}
		double num5 = num2 + 482.0 * num;
		if (num5 + num4 > LayoutWidth - 8.0)
		{
			num5 = Math.Max(8.0, num2 - 8.0 * num - num4);
		}
		return new Point(num5, Math.Max(66.0, num3));
	}

	private static double FeedRoom(Place[] a)
	{
		if (!Reserve(a))
		{
			return 0.0;
		}
		return Math.Max(0.0, BehindTop - StatusTop + (54.0 + 199.888 * (double)a[BehindSlot].Size / 100.0) * CardGrow + (double)a[BehindSlot].Y);
	}

	private static Place Positioned(Place[] values, int i, bool mini)
	{
		Place place = values[Slot(values, i)];
		if (i != 0 || !mini)
		{
			return place;
		}
		Place place2 = new Place();
		place2.X = values[MiniSlot].X;
		place2.Y = values[MiniSlot].Y;
		place2.Visible = place.Visible;
		place2.Size = place.Size;
		return place2;
	}

	private static Rect BaseBox(int i, int size, bool mini, double w, Place[] a)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3;
		double num4;
		double num5;
		double num6;
		switch (i)
		{
		case 0:
			num3 = (mini ? (w * 0.5) : 10.0);
			num4 = (mini ? 63 : 1590);
			num5 = (mini ? 127 : 529);
			num6 = (mini ? 170 : 707);
			num = (mini ? 0.5 : 0.0);
			num2 = ((!mini) ? 1 : 0);
			break;
		case 1:
			num3 = 18.0;
			num4 = 912.52;
			num5 = 367.2;
			num6 = 82.08;
			break;
		case 2:
			num3 = w * 0.5;
			num4 = 8.0;
			num5 = ((w >= 3500.0) ? 1084.6 : 742.0);
			num6 = 50.6;
			num = 0.5;
			break;
		case 3:
			num3 = 10.0;
			num4 = 755.08;
			num5 = 379.2;
			num6 = 513.6;
			num2 = 1.0;
			break;
		case 4:
			num3 = 8.0;
			num4 = 94.0;
			num5 = 414.0;
			num6 = 205.0;
			break;
		case 5:
			num3 = 8.0;
			num4 = 8.0;
			num5 = 345.0;
			num6 = 70.0;
			break;
		case 6:
			num3 = w - 8.0;
			num4 = 8.0;
			num5 = 625.78 * CardGrow;
			num6 = 168.18 * CardGrow;
			num = 1.0;
			break;
		case 7:
			num3 = w - DriftRight(a);
			num4 = DriftTop(a);
			num5 = 319.8 * DriftRatio(a);
			num6 = 123 * DriftRatio(a);
			num = 1.0;
			break;
		case 8:
			num3 = w - 10.0;
			num4 = 1230.6875;
			num5 = 289.34;
			num6 = 289.34;
			num = 1.0;
			num2 = 1.0;
			break;
		case 9:
			num3 = w - 10.0;
			num4 = 1590.0;
			num5 = 349.3125;
			num6 = 349.3125;
			num = 1.0;
			num2 = 1.0;
			break;
		default:
			throw new InvalidDataException("Unknown HUD element.");
		}
		if (i == 4 && Behind(a))
		{
			num3 = w - 10.0;
			num4 = BehindTop;
			num5 = 314.34 * CardGrow;
			num6 = 195.052 * CardGrow;
			num = 1.0;
		}
		num5 *= (double)size * 0.01;
		num6 *= (double)size * 0.01;
		return new Rect(num3 - num5 * num, num4 - num6 * num2, num5, num6);
	}

	private static int SafeOffset(int value, double origin, double limit)
	{
		return Math.Max((int)Math.Ceiling(8.0 - origin - 1E-05), Math.Min((int)Math.Floor(limit - 8.0 + 1E-05), value));
	}

	private static void Fit(Place[] layout, int i, bool mini, double w)
	{
		Place place = layout[(mini && i == 0) ? MiniSlot : Slot(layout, i)];
		Rect rect = BaseBox(i, layout[Slot(layout, i)].Size, mini, w, layout);
		place.X = SafeOffset(place.X, rect.Left, w - rect.Right);
		place.Y = SafeOffset(place.Y, rect.Top, 1600.0 - rect.Bottom);
	}

	private static void FollowCar(Place[] a)
	{
		if (Behind(a))
		{
			a[BehindSlot].Size = a[6].Size;
			a[BehindSlot].X = a[6].X;
			a[BehindSlot].Y = a[6].Y + (int)Math.Round(136.9 * CardGrow * ((double)a[6].Size * 0.01 - 1.0));
		}
	}

	private static void FitAll(Place[] layout)
	{
		double layoutWidth = LayoutWidth;
		Fit(layout, 6, false, layoutWidth);
		FollowCar(layout);
		for (int i = 0; i < Keys.Length; i++)
		{
			Fit(layout, i, false, layoutWidth);
		}
		Fit(layout, 0, true, layoutWidth);
	}

	private static string Encode(Place[] items)
	{
		string text = string.Join(";", (from x in Slots.Select((string k, int i) => (!items[i].Changed) ? null : (k + ":" + items[i].Pack()))
			where x != null
			select x).ToArray());
		string text2 = OrderOf(items);
		if (text2 != NativeOrder(items))
		{
			text = text + ((text == "") ? "" : ";") + "z:" + text2;
		}
		string text3 = Look(items).Pack();
		if (!(text3 == "000000000ABCDEFGHI"))
		{
			return text + ((text == "") ? "" : ";") + "text:" + text3;
		}
		return text;
	}

	private static Place[] Decode(string s)
	{
		Place[] array = Slots.Select((string k) => new Place()).Concat(new Place[1]
		{
			new Place
			{
				Typography = new TextSettings()
			}
		}).ToArray();
		if (string.IsNullOrEmpty(s))
		{
			return array;
		}
		if (s.Length > 400)
		{
			throw new InvalidDataException("Invalid HUD layout.");
		}
		string[] array2 = s.Split(';');
		foreach (string text in array2)
		{
			if (text.StartsWith("z:", StringComparison.Ordinal))
			{
				array[Slots.Length].Layers = CheckOrder(text.Substring(2));
				continue;
			}
			if (text.StartsWith("text:", StringComparison.Ordinal))
			{
				array[Slots.Length].Typography = TextSettings.Parse(text.Substring(5));
				continue;
			}
			string[] array3 = text.Split(':');
			int num2 = Array.IndexOf(Slots, array3[0]);
			if (num2 < 0 || array3.Length != 2)
			{
				throw new InvalidDataException("Unknown HUD element.");
			}
			int[] array4 = (from v in array3[1].Split(',')
				select int.Parse(v, CultureInfo.InvariantCulture)).ToArray();
			if (array4.Length != 5 || array4[0] < -6400 || array4[0] > 6400 || array4[1] < -1600 || array4[1] > 1600 || array4[2] < 70 || array4[2] > 115 || (array4[3] != 0 && array4[3] != 1) || array4[4] < 0 || array4[4] > ((num2 == 6 || num2 == BehindSlot) ? 1 : 0) || (num2 == BehindSlot && array4[4] != 1) || (num2 == MiniSlot && (array4[2] != 100 || array4[3] != 1)))
			{
				throw new InvalidDataException("HUD setting out of range.");
			}
			array[num2] = new Place
			{
				X = array4[0],
				Y = array4[1],
				Size = array4[2],
				Visible = (array4[3] != 0),
				Font = array4[4]
			};
		}
		if (Encode(array) != s)
		{
			throw new InvalidDataException("Invalid or repeated HUD setting.");
		}
		return array;
	}

	private static string ReadLayoutValue(string key, string fallback)
	{
		string value;
		if (!State.TryGetValue(key, out value))
		{
			return fallback;
		}
		try
		{
			Decode(value);
			return value;
		}
		catch (Exception)
		{
			return fallback;
		}
	}

	private static void SelectRender(string s)
	{
		if (RenderLayout != s)
		{
			RenderLayout = s;
			FpCache.Clear();
		}
	}

	private static void ReadLayout()
	{
		SavedLayout = ReadLayoutValue("cfg|specialLayout1", ReadLayoutValue("cfg|layout1", ""));
		bool flag = !State.ContainsKey("cfg|specialLayout1") && !State.ContainsKey("cfg|layout1") && !State.ContainsKey("cfg|map") && !State.ContainsKey("mediapc/UI/Controls/HUDAnnaControl.xaml");
		PendingLayout = ReadLayoutValue("cfg|specialDraft1", flag ? "behind:0,0,100,1,1" : SavedLayout);
		SelectRender(SavedLayout);
	}

	private static void SavePending(string s, bool force = false)
	{
		Decode(s);
		if (s == PendingLayout && !force)
		{
			return;
		}
		CheckRecordOrReload();
		string value;
		bool flag = State.TryGetValue("cfg|specialDraft1", out value);
		if (s == SavedLayout && (s != "" || State.ContainsKey("cfg|map")))
		{
			State.Remove("cfg|specialDraft1");
		}
		else
		{
			State["cfg|specialDraft1"] = s;
		}
		try
		{
			SaveState();
			PendingLayout = s;
		}
		catch
		{
			if (flag)
			{
				State["cfg|specialDraft1"] = value;
			}
			else
			{
				State.Remove("cfg|specialDraft1");
			}
			throw;
		}
	}

	private static void CommitLayout()
	{
		State.Remove("cfg|draftMap1");
		State.Remove("cfg|specialDraft1");
		if (PendingLayout.Length == 0 && !State.ContainsKey("cfg|layout1"))
		{
			State.Remove("cfg|specialLayout1");
		}
		else
		{
			State["cfg|specialLayout1"] = PendingLayout;
		}
		SavedLayout = PendingLayout;
	}

	private static string Num(double n)
	{
		return Math.Round(n, 7).ToString("0.#######", CultureInfo.InvariantCulture);
	}

	private static int Anchor(string text, string token)
	{
		int num = text.IndexOf(token, StringComparison.Ordinal);
		if (num < 0 || text.IndexOf(token, num + token.Length, StringComparison.Ordinal) >= 0)
		{
			throw new InvalidDataException("HUD layout anchor mismatch: " + token);
		}
		return num;
	}

	private static string MoveXY(double x, double y)
	{
		return "<TranslateTransform X=\"" + Num(x) + "\" Y=\"" + Num(y) + "\"/>";
	}

	private static string ScaleXY(double s)
	{
		return "<ScaleTransform ScaleX=\"" + Num(s) + "\" ScaleY=\"" + Num(s) + "\"/>";
	}

	private static string Group(string v)
	{
		return "<TransformGroup>" + v + "</TransformGroup>";
	}

	private static string Offset(Place a, double factor)
	{
		return MoveXY((double)a.X * factor, (double)a.Y * factor);
	}

	private static string WithTransform(string text, string token, string type, Place val, double mult, double cx, double cy, string origin, bool has, bool first = false)
	{
		int startIndex = Anchor(text, token);
		int num = text.LastIndexOf('<', startIndex);
		int num2 = text.IndexOf('>', startIndex);
		string text2 = text.Substring(num, num2 - num);
		if (!text2.StartsWith("<" + type + " ") && !text2.StartsWith("<" + type + "\n") && !text2.StartsWith("<" + type + "\r"))
		{
			throw new InvalidDataException("Incorrect layout host.");
		}
		string text3 = type + ".RenderTransform";
		string text4 = "<" + text3 + ">";
		string text5 = "</" + text3 + ">";
		double num3 = (double)val.Size / 100.0;
		string text6 = ScaleXY(num3) + MoveXY(cx * (1.0 - num3), cy * (1.0 - num3));
		string text7 = ((!val.Visible) ? " Opacity=\"0\"" : "") + ((origin == null) ? "" : (" RenderTransformOrigin=\"" + origin + "\""));
		if (has)
		{
			int num4 = text.IndexOf(text4, num2, StringComparison.Ordinal);
			if (num4 < 0 || num4 - num2 > 4200)
			{
				throw new InvalidDataException("HUD transform missing.");
			}
			int num5 = text.IndexOf(text5, num4, StringComparison.Ordinal);
			if (num5 < 0 || num5 - num4 > 1600)
			{
				throw new InvalidDataException("HUD transform invalid.");
			}
			string text8 = text.Substring(num4 + text4.Length, num5 - num4 - text4.Length);
			string value = Group((first ? (text6 + text8) : (text8 + text6)) + Offset(val, mult));
			text = text.Remove(num4 + text4.Length, text8.Length).Insert(num4 + text4.Length, value);
			return text.Insert(num2, text7);
		}
		string text9 = text4 + Group(text6 + Offset(val, mult)) + text5;
		if (text[num2 - 1] == '/')
		{
			return text.Remove(num2 - 1, 2).Insert(num2 - 1, text7 + ">" + text9 + "</" + type + ">");
		}
		return text.Insert(num2 + 1, text9).Insert(num2, text7);
	}

	private static string Named(string name)
	{
		return "x:Name=\"" + name + "\"";
	}

	private static string ShiftStatus(string t, string key, double amount)
	{
		int num = Anchor(t, Named(key));
		int num2 = t.IndexOf('>', num);
		bool flag = key == "VML_PopupSlot";
		if (flag)
		{
			num2 = t.IndexOf("</Grid.Style>", num, StringComparison.Ordinal);
		}
		string text = (flag ? "<Setter Property=\"Margin\" Value=\"0," : "Margin=\"0,");
		int num3 = t.IndexOf(text, num, num2 - num, StringComparison.Ordinal);
		if (num3 < 0)
		{
			throw new InvalidDataException("Missing HUD slot margin.");
		}
		num3 += text.Length;
		int num4 = t.IndexOf(',', num3);
		double num5 = double.Parse(t.Substring(num3, num4 - num3), CultureInfo.InvariantCulture);
		return t.Remove(num3, num4 - num3).Insert(num3, Num(num5 + amount));
	}

	private static string BehindCar(string t, Place[] a, double unit, double hold)
	{
		int num = Anchor(t, "<Grid " + Named("HUDSkill") + " ");
		int num2 = t.IndexOf("</Grid>", num, StringComparison.Ordinal) + 7;
		if (num2 < num || num2 - num > 1500)
		{
			throw new InvalidDataException("Skill host changed.");
		}
		string text = t.Substring(num, num2 - num);
		Anchor(text, "HUDData.Type=\"HUDStatusSkill\"");
		int num3 = text.IndexOf("</Grid.RenderTransform>", StringComparison.Ordinal);
		if (num3 < 0)
		{
			throw new InvalidDataException("Skill scale changed.");
		}
		Place place = a[BehindSlot];
		double num4 = hold * unit * (double)place.Size * 0.00806 * CardGrow;
		string value = "<Grid x:Name=\"HUDSkill\" Width=\"440\" Height=\"260\" HorizontalAlignment=\"Right\" VerticalAlignment=\"Top\" RenderTransformOrigin=\"1,0\" IsHitTestVisible=\"False\" Margin=\"0," + Num((BehindTop + (double)place.Y) * unit * hold) + "," + Num((double)(10 - place.X) * unit * hold) + ",0\"" + (place.Visible ? "" : " Opacity=\"0\"") + "><Grid.RenderTransform>" + ScaleXY(num4 * 390.0 / 440.0) + "</Grid.RenderTransform>" + text.Substring(num3 + "</Grid.RenderTransform>".Length);
		t = t.Remove(num, num2 - num);
		int num5 = Anchor(t, "<!-- End car model -->");
		int num6 = t.IndexOf("</Grid></Grid></Grid>", num5, StringComparison.Ordinal);
		if (num6 < num5 || num6 > num5 + 40)
		{
			throw new InvalidDataException("Car panel changed.");
		}
		t = t.Insert(num6 + "</Grid></Grid></Grid>".Length, value);
		if (Reserve(a))
		{
			int num7 = Anchor(t, "<local:HUDCurrencyAwardControl HUDData.Type=\"HUDStatusCurrencyAward\"");
			int num8 = t.LastIndexOf("<Grid RenderTransformOrigin=\"0,0\">", num7, StringComparison.Ordinal);
			int num9 = t.IndexOf("</local:HUDCurrencyAwardControl>", num7, StringComparison.Ordinal);
			if (num8 < 0 || num7 - num8 > 450 || num9 < num7 || num9 - num7 > 700)
			{
				throw new InvalidDataException("Award layout changed.");
			}
			string text2 = t.Substring(num8, num9 - num8);
			Anchor(text2, "HorizontalAlignment=\"Left\" VerticalAlignment=\"Top\" Margin=\"720,192.272727,0,0\"");
			double num10 = (double)place.Size * 0.00806 * CardGrow;
			double num11 = Math.Min(1480.0, DriftTop(a) + 100.0 * DriftRatio(a) * (double)a[7].Size * 0.01);
			double num12 = (double)(10 - place.X) + 5.0 * num10;
			text2 = text2.Replace("HorizontalAlignment=\"Left\" VerticalAlignment=\"Top\" Margin=\"720,192.272727,0,0\"", "HorizontalAlignment=\"Right\" VerticalAlignment=\"Top\" Margin=\"0," + Num(num11 * unit) + "," + Num(num12 * unit) + ",0\"").Replace("RenderTransformOrigin=\"0,0\"", "RenderTransformOrigin=\"1,0\"").Replace("<ScaleTransform ScaleX=\"0.75\" ScaleY=\"0.75\"/>", ScaleXY(0.75 * num10));
			t = t.Substring(0, num8) + text2 + t.Substring(num9);
		}
		return ShiftStatus(t, "VML_StatusColumn", FeedRoom(a) * hold * unit);
	}

	private static string CarLettering(string t)
	{
		int num = Anchor(t, Named("VML_CarSlot"));
		int num2 = Anchor(t, "<!-- End car model -->");
		string text = t.Substring(num, num2 - num);
		Anchor(text, Named("VML_ModelInk"));
		text = text.Replace("Opacity=\"0.90\"", "Opacity=\"1\"");
		return t.Substring(0, num) + text + t.Substring(num2);
	}

	private static string SlideSkill(string t)
	{
		string[] array = new string[2] { "A", "B" };
		foreach (string text in array)
		{
			string[] array2 = new string[2] { "Any", "Hidden" };
			foreach (string text2 in array2)
			{
				int num = Anchor(t, "x:Key=\"A_Storyboard_Transition_" + text2 + "ToSkillNew" + text + "\"");
				int num2 = t.IndexOf("</Storyboard>", num, StringComparison.Ordinal);
				string text3 = t.Substring(num, num2 - num);
				int num3 = Anchor(text3, "(TranslateTransform.Y)\" Storyboard.TargetName=\"SkillPanel" + text + "\"");
				int num4 = text3.IndexOf("</DoubleAnimationUsingKeyFrames>", num3, StringComparison.Ordinal);
				int startIndex = Anchor(text3.Substring(num3, num4 - num3), "<EasingDoubleKeyFrame KeyTime=\"0:0:0.0\" Value=\"0\"") + num + num3;
				t = t.Remove(startIndex, "<EasingDoubleKeyFrame KeyTime=\"0:0:0.0\" Value=\"0\"".Length).Insert(startIndex, "<EasingDoubleKeyFrame KeyTime=\"0:0:0.0\" Value=\"-45\"");
			}
		}
		t = t.Replace("<StackPanel HorizontalAlignment=\"Left\" VerticalAlignment=\"Top\" Width=\"440\" Margin=\"0,6,-205,0\"> <!-- vibecheck: left column, feed-style; VML: 440 wide = 486 HUD units, under the map -->", "<StackPanel HorizontalAlignment=\"Right\" VerticalAlignment=\"Top\" Width=\"440\" Margin=\"0,6,0,0\"> <!-- vibecheck: left column, feed-style; VML: 440 wide = 486 HUD units, under the map -->");
		t = t.Replace("<Grid x:Name=\"BottomBounds\" ClipToBounds=\"True\" Height=\"64\" Margin=\"0,-8,0,-8\"> <!-- VML fix_skill_clip v1: clip 8 wider each way -->", "<Grid x:Name=\"BottomBounds\" ClipToBounds=\"False\" Height=\"64\" Margin=\"0,-8,0,-8\"> <!-- VML fix_skill_clip v1: clip 8 wider each way -->");
		t = t.Replace("<Decorator x:Name=\"SkillPanelA\" RenderTransformOrigin=\"0.5,0.5\" ClipToBounds=\"False\" VerticalAlignment=\"Center\"><Grid HorizontalAlignment=\"Left\"><local:FZMaterial Preset=\"{StaticResource A_FZMaterialPresetRoundtangle_SkillPanel_SkillComboBacking}\" Color=\"#C0000000\" Height=\"30\" HorizontalAlignment=\"Stretch\" VerticalAlignment=\"Center\" IsHitTestVisible=\"False\"><local:FZMaterial.OpacityMask><LinearGradientBrush StartPoint=\"0,0.5\" EndPoint=\"1,0.5\"><GradientStop Offset=\"0\" Color=\"#FFFFFFFF\"/><GradientStop Offset=\"0.90\" Color=\"#FFFFFFFF\"/><GradientStop Offset=\"0.93\" Color=\"#BFFFFFFF\"/><GradientStop Offset=\"0.96\" Color=\"#66FFFFFF\"/><GradientStop Offset=\"0.985\" Color=\"#1AFFFFFF\"/><GradientStop Offset=\"1\" Color=\"#00FFFFFF\"/></LinearGradientBrush></local:FZMaterial.OpacityMask></local:FZMaterial> <!-- VML: row backing -->", "<Decorator x:Name=\"SkillPanelA\" RenderTransformOrigin=\"0.5,0.5\" ClipToBounds=\"False\" VerticalAlignment=\"Center\"><Grid HorizontalAlignment=\"Right\">");
		t = t.Replace("<Decorator x:Name=\"SkillPanelB\" RenderTransformOrigin=\"0.5,0.5\" ClipToBounds=\"False\" VerticalAlignment=\"Center\"><Grid HorizontalAlignment=\"Left\"><local:FZMaterial Preset=\"{StaticResource A_FZMaterialPresetRoundtangle_SkillPanel_SkillComboBacking}\" Color=\"#C0000000\" Height=\"30\" HorizontalAlignment=\"Stretch\" VerticalAlignment=\"Center\" IsHitTestVisible=\"False\"><local:FZMaterial.OpacityMask><LinearGradientBrush StartPoint=\"0,0.5\" EndPoint=\"1,0.5\"><GradientStop Offset=\"0\" Color=\"#FFFFFFFF\"/><GradientStop Offset=\"0.90\" Color=\"#FFFFFFFF\"/><GradientStop Offset=\"0.93\" Color=\"#BFFFFFFF\"/><GradientStop Offset=\"0.96\" Color=\"#66FFFFFF\"/><GradientStop Offset=\"0.985\" Color=\"#1AFFFFFF\"/><GradientStop Offset=\"1\" Color=\"#00FFFFFF\"/></LinearGradientBrush></local:FZMaterial.OpacityMask></local:FZMaterial> <!-- VML: row backing -->", "<Decorator x:Name=\"SkillPanelB\" RenderTransformOrigin=\"0.5,0.5\" ClipToBounds=\"False\" VerticalAlignment=\"Center\"><Grid HorizontalAlignment=\"Right\">");
		t = t.Replace("<Viewbox MaxWidth=\"400\" Margin=\"4,0,36,0\" Stretch=\"Uniform\" StretchDirection=\"DownOnly\" HorizontalAlignment=\"Left\">", "<Viewbox MaxWidth=\"323\" Margin=\"4,0,113,0\" Stretch=\"Uniform\" StretchDirection=\"DownOnly\" HorizontalAlignment=\"Right\">");
		t = t.Replace("RenderTransformOrigin=\"0,0.5\" Width=\"110\" Height=\"24\" HorizontalAlignment=\"Left\"", "RenderTransformOrigin=\"0,0.5\" Width=\"110\" Height=\"24\" HorizontalAlignment=\"Right\"");
		t = t.Replace("<Viewbox MaxWidth=\"440\" Stretch=\"Uniform\" StretchDirection=\"DownOnly\" HorizontalAlignment=\"Left\">", "<Viewbox MaxWidth=\"440\" Stretch=\"Uniform\" StretchDirection=\"DownOnly\" HorizontalAlignment=\"Right\">");
		t = t.Replace("<StackPanel x:Name=\"ChainPanel\" Orientation=\"Vertical\" HorizontalAlignment=\"Left\" RenderTransformOrigin=\"0,0.5\" Margin=\"13,2,0,6\">", "<StackPanel x:Name=\"ChainPanel\" Orientation=\"Vertical\" HorizontalAlignment=\"Right\" RenderTransformOrigin=\"1,0.5\" Margin=\"0,-6,5,6\">");
		t = t.Replace("<Grid x:Name=\"ChainMultiplier\" VerticalAlignment=\"Center\" HorizontalAlignment=\"Left\" RenderTransformOrigin=\"0,0.5\" Margin=\"0,0,0,6\"> <!-- VML fix_skill_gap v1 -->", "<Grid x:Name=\"ChainMultiplier\" VerticalAlignment=\"Center\" HorizontalAlignment=\"Right\" RenderTransformOrigin=\"1,0.5\" Margin=\"0,-52,2,0\"> <!-- VML fix_skill_gap v1 -->");
		t = t.Replace("<Decorator x:Name=\"ChainScorePanel\" HorizontalAlignment=\"Left\" RenderTransformOrigin=\"0,0.5\"><Decorator.LayoutTransform><TransformGroup><ScaleTransform ScaleX=\"1.7\" ScaleY=\"1.7\"/><SkewTransform AngleX=\"-10\"/></TransformGroup></Decorator.LayoutTransform> <!-- VML fix_skill_b v1: big slanted score -->", "<Decorator x:Name=\"ChainScorePanel\" HorizontalAlignment=\"Right\" RenderTransformOrigin=\"1,0.5\"><Decorator.LayoutTransform><TransformGroup><ScaleTransform ScaleX=\"1.9\" ScaleY=\"1.72\"/><SkewTransform AngleX=\"-14\"/></TransformGroup></Decorator.LayoutTransform> <!-- VML fix_skill_b v1: big slanted score -->");
		t = t.Replace("<StackPanel x:Name=\"FinalScore\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Opacity=\"0\" RenderTransformOrigin=\"0,0.5\" Orientation=\"Vertical\">", "<StackPanel x:Name=\"FinalScore\" HorizontalAlignment=\"Right\" VerticalAlignment=\"Center\" Opacity=\"0\" RenderTransformOrigin=\"1,0.5\" Orientation=\"Vertical\">");
		t = t.Replace("<StackPanel Orientation=\"Horizontal\" HorizontalAlignment=\"Left\"> <!-- VCCC skill sparkle: score, cheers stuck on beside it -->", "<StackPanel Orientation=\"Horizontal\" HorizontalAlignment=\"Right\"> <!-- VCCC skill sparkle: score, cheers stuck on beside it -->");
		t = t.Replace("<Grid x:Name=\"VML_BankCheer\" Visibility=\"{HUDDataBinding IsPB, Converter={StaticResource A_FZBooleanToVisibilityConverter_UseHidden_Inverse}}\" Width=\"380\" Margin=\"6,-4,-380,0\" HorizontalAlignment=\"Left\" RenderTransformOrigin=\"0,0.5\" IsHitTestVisible=\"False\"><Grid.LayoutTransform><RotateTransform Angle=\"-6\"/></Grid.LayoutTransform><Grid.RenderTransform><TranslateTransform Y=\"-132\"/></Grid.RenderTransform> <!-- b252: keep the cheer above the digits after the skill row clears. -->", "<Grid x:Name=\"VML_BankCheer\" Visibility=\"{HUDDataBinding IsPB, Converter={StaticResource A_FZBooleanToVisibilityConverter_UseHidden_Inverse}}\" Width=\"380\" Margin=\"-260,2,0,0\" HorizontalAlignment=\"Right\" RenderTransformOrigin=\"0,0.5\" IsHitTestVisible=\"False\"><Grid.LayoutTransform><RotateTransform Angle=\"0\"/></Grid.LayoutTransform><Grid.RenderTransform><TranslateTransform Y=\"0\"/></Grid.RenderTransform> <!-- b252: keep the cheer above the digits after the skill row clears. -->");
		t = t.Replace("<Grid><Grid Style=\"{StaticResource VML_Style_CheerEchoB}\"><Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform><local:FZTextBlock Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\" HorizontalAlignment=\"Left\" Color=\"#FF7169CD\"/></Grid><Grid Style=\"{StaticResource VML_Style_CheerEchoA}\"><Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform><local:FZTextBlock Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\" HorizontalAlignment=\"Left\" Color=\"#FF69D7EE\"/></Grid><Grid HorizontalAlignment=\"Left\"> <!-- VML fix_skill_outline v1 --><local:FZTextBlock Color=\"#FF000000\" Margin=\"-0.9,0,0.9,0\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0.9,0,-0.9,0\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0,-0.9,0,0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0,0.9,0,-0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"-0.9,-0.9,0.9,0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0.9,-0.9,-0.9,0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"-0.9,0.9,0.9,-0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0.9,0.9,-0.9,-0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\" Color=\"#FFE9F8FF\" Effect=\"{StaticResource VCCC_Effect_ScoreEdge}\"/></Grid></Grid>", "<Grid HorizontalAlignment=\"Right\"><Grid Style=\"{StaticResource VML_Style_CheerEchoB}\"><Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform><local:FZTextBlock Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\" HorizontalAlignment=\"Left\" Color=\"#FF7169CD\"/></Grid><Grid Style=\"{StaticResource VML_Style_CheerEchoA}\"><Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform><local:FZTextBlock Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\" HorizontalAlignment=\"Left\" Color=\"#FF69D7EE\"/></Grid><Grid HorizontalAlignment=\"Left\"> <!-- VML fix_skill_outline v1 --><local:FZTextBlock Color=\"#FF000000\" Margin=\"-0.9,0,0.9,0\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0.9,0,-0.9,0\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0,-0.9,0,0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0,0.9,0,-0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"-0.9,-0.9,0.9,0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0.9,-0.9,-0.9,0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"-0.9,0.9,0.9,-0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Color=\"#FF000000\" Margin=\"0.9,0.9,-0.9,-0.9\" Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\"/><local:FZTextBlock Style=\"{StaticResource VML_Style_CheerText}\" Text=\"YEAH!\" FontFamily=\"Horizon_C\" CapHeight=\"17.5\" TrackingAdjust=\"0.06\" Color=\"#FFE9F8FF\" Effect=\"{StaticResource VCCC_Effect_ScoreEdge}\"/></Grid></Grid>");
		t = t.Replace("<Decorator HorizontalAlignment=\"Left\" VerticalAlignment=\"Top\">\r\n                <StackPanel x:Name=\"FinalScore\"", "<Viewbox HorizontalAlignment=\"Center\" Margin=\"196,0,14,0\" VerticalAlignment=\"Top\" Stretch=\"Uniform\" StretchDirection=\"DownOnly\"><StackPanel x:Name=\"FinalScore\"");
		t = t.Replace("</Decorator>\r\n            <local:FZMaterial x:Name=\"FinalScoreGlow\"", "</Viewbox><local:FZMaterial x:Name=\"FinalScoreGlow\"");
		t = t.Replace("<Storyboard x:Key=\"A_Storyboard_Transition_AnyToSkillNewA\">", "<Storyboard x:Key=\"A_Storyboard_Transition_AnyToSkillNewA\"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TransformGroup.Children)[3].(TranslateTransform.X)\" Storyboard.TargetName=\"SkillPanelA\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.0\" Value=\"8\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.3\" Value=\"0\"/></DoubleAnimationUsingKeyFrames>");
		t = t.Replace("<Storyboard x:Key=\"A_Storyboard_Transition_HiddenToSkillNewA\">", "<Storyboard x:Key=\"A_Storyboard_Transition_HiddenToSkillNewA\"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TransformGroup.Children)[3].(TranslateTransform.X)\" Storyboard.TargetName=\"SkillPanelA\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.0\" Value=\"8\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.3\" Value=\"0\"/></DoubleAnimationUsingKeyFrames>");
		t = t.Replace("<Storyboard x:Key=\"A_Storyboard_Transition_SkillExpiringAToChainCompleted\">", "<Storyboard x:Key=\"A_Storyboard_Transition_SkillExpiringAToChainCompleted\"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TransformGroup.Children)[3].(TranslateTransform.X)\" Storyboard.TargetName=\"FinalScore\"><LinearDoubleKeyFrame KeyTime=\"0:0:2.5\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:3.0\" Value=\"9\"/></DoubleAnimationUsingKeyFrames>");
		t = t.Replace("<Storyboard x:Key=\"A_Storyboard_Transition_AnyToSkillNewB\">", "<Storyboard x:Key=\"A_Storyboard_Transition_AnyToSkillNewB\"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TransformGroup.Children)[3].(TranslateTransform.X)\" Storyboard.TargetName=\"SkillPanelB\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.0\" Value=\"8\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.3\" Value=\"0\"/></DoubleAnimationUsingKeyFrames>");
		t = t.Replace("<Storyboard x:Key=\"A_Storyboard_Transition_HiddenToSkillNewB\">", "<Storyboard x:Key=\"A_Storyboard_Transition_HiddenToSkillNewB\"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TransformGroup.Children)[3].(TranslateTransform.X)\" Storyboard.TargetName=\"SkillPanelB\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.0\" Value=\"8\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.3\" Value=\"0\"/></DoubleAnimationUsingKeyFrames>");
		t = t.Replace("<Storyboard x:Key=\"A_Storyboard_Transition_SkillExpiringBToChainCompleted\">", "<Storyboard x:Key=\"A_Storyboard_Transition_SkillExpiringBToChainCompleted\"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TransformGroup.Children)[3].(TranslateTransform.X)\" Storyboard.TargetName=\"FinalScore\"><LinearDoubleKeyFrame KeyTime=\"0:0:2.5\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:3.0\" Value=\"9\"/></DoubleAnimationUsingKeyFrames>");
		Anchor(t, "Orientation=\"Vertical\" HorizontalAlignment=\"Right\" RenderTransformOrigin=\"1,0.5\" Margin=\"0,-6,5,6\"");
		Anchor(t, "x:Name=\"VHO_Pop\" Visibility=\"Collapsed\"");
		t = t.Replace("x:Name=\"VHO_Pop\" Visibility=\"Collapsed\"", "x:Name=\"VHO_Pop\" Visibility=\"Visible\"");
		int num5 = Anchor(t, Named("VML_BankCheer"));
		int num6 = t.IndexOf("<StackPanel.RenderTransform>", num5, StringComparison.Ordinal);
		if (num6 < 0)
		{
			throw new InvalidDataException("Missing banked score transform.");
		}
		string text4 = t.Substring(num5, num6 - num5);
		Anchor(text4, "<TranslateTransform Y=\"0\"/>");
		text4 = text4.Replace("<TranslateTransform Y=\"0\"/>", "<TranslateTransform X=\"0\" Y=\"-84\"/>").Replace("CapHeight=\"17.5\"", "CapHeight=\"12\"");
		t = t.Substring(0, num5) + text4 + t.Substring(num6);
		t = t.Replace("<DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.Opacity)\" Storyboard.TargetName=\"VML_BankCheer\">\n                    <DiscreteDoubleKeyFrame KeyTime=\"0:0:0.0\" Value=\"0\"/>\n                    <DiscreteDoubleKeyFrame KeyTime=\"0:0:0.5\" Value=\"0\"/>\n                    <LinearDoubleKeyFrame KeyTime=\"0:0:0.60\" Value=\"1\"/>\n                </DoubleAnimationUsingKeyFrames>", "<DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.Opacity)\" Storyboard.TargetName=\"VML_BankCheer\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.00\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.31\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.45\" Value=\"0.88\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.75\" Value=\"0.88\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.99\" Value=\"0\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\" Storyboard.TargetName=\"VML_BankCheer\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.00\" Value=\"13\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.31\" Value=\"13\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.47\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.75\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.99\" Value=\"-3\"/></DoubleAnimationUsingKeyFrames>");
		t = t.Replace("ScaleX=\"2\" ScaleY=\"2\"/></Grid.LayoutTransform> <!-- VML fix_final_big v1: score 2x -->", "ScaleX=\"2.42\" ScaleY=\"2.19\"/></Grid.LayoutTransform>");
		t = t.Replace("Color=\"#FFBAB8FF\"", "Color=\"#FF48F7E0\"");
		t = t.Replace("x:Key=\"VML_Effect_ScoreTeal\" ShadowDepth=\"0\" BlurRadius=\"14\" Color=\"#FF31CFE1\"", "x:Key=\"VML_Effect_ScoreTeal\" ShadowDepth=\"0\" BlurRadius=\"8\" Color=\"#9C7856C9\"");
		t = t.Replace("<local:FZTextBlock Text=\"{HUDDataBinding FinalScore}\" CapHeight=\"23\" Style=\"{StaticResource A_Style_FZTextBlock_Score}\" FontFamily=\"Moire\" Color=\"#FF84EDFF\" Effect=\"{StaticResource VML_Effect_ScoreTeal}\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Margin=\"0,0,0,0\"\r\n                                           RenderTransformOrigin=\"0.5,0.5\"/>", "<local:FZTextBlock Text=\"{HUDDataBinding FinalScore}\" CapHeight=\"23\" TrackingAdjust=\"-0.035\" Style=\"{StaticResource A_Style_FZTextBlock_Score}\" FontFamily=\"Moire\" Color=\"#FF750FD9\" Effect=\"{StaticResource VML_Effect_ScoreTeal}\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Margin=\"0,0,0,0\"\r\n                                           RenderTransformOrigin=\"0.5,0.5\"/>");
		t = t.Replace("<local:FZTextBlock Text=\"{HUDDataBinding FinalScore}\" CapHeight=\"23\" Style=\"{StaticResource A_Style_FZTextBlock_Score}\" FontFamily=\"Moire\" Color=\"#FF8D80FF\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Margin=\"0,0,0,0\"\r\n                                           RenderTransformOrigin=\"0.5,0.5\"/>", "<local:FZTextBlock Text=\"{HUDDataBinding FinalScore}\" CapHeight=\"23\" TrackingAdjust=\"-0.035\" Style=\"{StaticResource A_Style_FZTextBlock_Score}\" FontFamily=\"Moire\" Color=\"#FF7154B5\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Center\" Margin=\"0,0,0,0\"\r\n                                           RenderTransformOrigin=\"0.5,0.5\"/>");
		t = t.Replace("<local:FZTextBlock Text=\"{HUDDataBinding FinalScore}\" CapHeight=\"23\" Style=\"{StaticResource A_Style_FZTextBlock_Score}\" FontFamily=\"Moire\" Color=\"#FFFFFFFF\" Effect=\"{StaticResource VML_Effect_ScoreViolet}\"\r\n                                           RenderTransformOrigin=\"0.5,0.5\"/>", "<local:FZTextBlock Text=\"{HUDDataBinding FinalScore}\" CapHeight=\"23\" TrackingAdjust=\"-0.035\" Style=\"{StaticResource A_Style_FZTextBlock_Score}\" FontFamily=\"Moire\" Color=\"#FFCBD0E0\" Effect=\"{StaticResource VML_Effect_ScoreViolet}\"\r\n                                           RenderTransformOrigin=\"0.5,0.5\"/>");
		t = t.Replace("Text=\"{HUDDataBinding FinalScore}\" CapHeight=\"23\" Style=", "Text=\"{HUDDataBinding FinalScore}\" CapHeight=\"23\" TrackingAdjust=\"-0.035\" Style=");
		t = t.Replace("<local:FZTextBlock Style=\"{StaticResource A_Style_FZTextBlock_SkillName}\" />", "<local:FZTextBlock CapHeight=\"15\" Color=\"#FFDCDEEF\" Effect=\"{StaticResource VCCC_Effect_ScoreEdge}\" Style=\"{StaticResource A_Style_FZTextBlock_SkillName}\" ><local:FZTextBlock.LayoutTransform><SkewTransform AngleX=\"-13\"/></local:FZTextBlock.LayoutTransform></local:FZTextBlock>");
		t = t.Replace("<local:FZTextBlock Style=\"{StaticResource A_Style_FZTextBlock_SkillName}\"/>", "<local:FZTextBlock CapHeight=\"15\" Color=\"#FFDCDEEF\" Effect=\"{StaticResource VCCC_Effect_ScoreEdge}\" Style=\"{StaticResource A_Style_FZTextBlock_SkillName}\"><local:FZTextBlock.LayoutTransform><SkewTransform AngleX=\"-13\"/></local:FZTextBlock.LayoutTransform></local:FZTextBlock>");
		t = t.Replace("<ScaleTransform ScaleX=\"2.42\" ScaleY=\"2.19\"/>", "<TransformGroup><ScaleTransform ScaleX=\"2.42\" ScaleY=\"2.19\"/><SkewTransform AngleX=\"-14\"/></TransformGroup>");
		t = t.Replace("<Grid Margin=\"0,38,0,0\" VerticalAlignment=\"Top\">", "<Grid Margin=\"0,-20,0,0\" VerticalAlignment=\"Top\">");
		t = t.Replace("<Grid.OpacityMask><LinearGradientBrush StartPoint=\"0,0.5\" EndPoint=\"1,0.5\"><GradientStop Color=\"#00FFFFFF\" Offset=\"0.15\"/><GradientStop Color=\"#FFFFFFFF\" Offset=\"0.9\"/></LinearGradientBrush></Grid.OpacityMask>", "<Grid.OpacityMask><LinearGradientBrush StartPoint=\"0.5,0\" EndPoint=\"0.5,1\"><GradientStop Color=\"#00FFFFFF\" Offset=\"0.18\"/><GradientStop Color=\"#25FFFFFF\" Offset=\"0.39\"/><GradientStop Color=\"#A4FFFFFF\" Offset=\"0.63\"/><GradientStop Color=\"#FFFFFFFF\" Offset=\"0.87\"/></LinearGradientBrush></Grid.OpacityMask>");
		t = t.Replace("<Path Data=\"M0,0 L5,0 L12,8 L5,16 L0,16 L7,8 Z\" Fill=\"#FF75E7E5\" VerticalAlignment=\"Center\" Margin=\"4,0,0,0\"/> <!-- VML: skill chevron -->", "");
		string[] array3 = new string[2] { "A", "B" };
		foreach (string text5 in array3)
		{
			int num7 = Anchor(t, Named("SkillComboBacking" + text5 + "Right"));
			int num8 = t.IndexOf("<local:FZTextBlock ", num7, StringComparison.Ordinal);
			int num9 = t.IndexOf("</local:FZMaterial>", num7, StringComparison.Ordinal);
			if (num8 < num7 || num9 < num8 || num9 - num8 > 650)
			{
				throw new InvalidDataException("Skill points changed.");
			}
			Anchor(t.Substring(num8, num9 - num8), "Tag.SkillScore");
			t = t.Substring(0, num8) + "<StackPanel Orientation=\"Horizontal\"><StackPanel.LayoutTransform><SkewTransform AngleX=\"-13\"/></StackPanel.LayoutTransform><local:FZTextBlock Text=\"+\" FontFamily=\"Moire\" CapHeight=\"17\" Color=\"#FF48F7E0\" Effect=\"{StaticResource VCCC_Effect_ScoreEdge}\" Margin=\"0\" Style=\"{StaticResource A_Style_FZTextBlock_SkillScore}\" VerticalAlignment=\"Center\"/><local:FZTextBlock Text=\"{Binding Tag.SkillScore, RelativeSource={RelativeSource AncestorType=FZMaterial}}\" FontFamily=\"Moire\" CapHeight=\"17\" Color=\"#FF48F7E0\" Effect=\"{StaticResource VCCC_Effect_ScoreEdge}\" Margin=\"0\" Style=\"{StaticResource A_Style_FZTextBlock_SkillScore}\" VerticalAlignment=\"Center\"/></StackPanel>" + t.Substring(num9);
		}
		t = t.Replace("Style=\"{StaticResource A_Style_FZTextBlock_X}\" Color=\"#FFE0E0E0\"", "Style=\"{StaticResource A_Style_FZTextBlock_X}\" Color=\"#FF48F7E0\"");
		int num10 = Anchor(t, Named("ChainMultiplier"));
		int num11 = t.LastIndexOf("<Grid HorizontalAlignment=\"Left\">", num10, StringComparison.Ordinal);
		if (num11 < 0 || num10 - num11 > 180)
		{
			throw new InvalidDataException("Multiplier frame changed.");
		}
		t = t.Remove(num11, "<Grid HorizontalAlignment=\"Left\">".Length).Insert(num11, "<Grid HorizontalAlignment=\"Right\">");
		t = t.Replace("<local:FZMaterial Style=\"{StaticResource A_Style_FZMaterial_ChainMultiplierBackground}\"/>", "<local:FZMaterial Style=\"{StaticResource A_Style_FZMaterial_ChainMultiplierBackground}\" Visibility=\"Collapsed\"/>");
		t = t.Replace("<StackPanel Orientation=\"Horizontal\">\r\n                                    <Decorator Margin=\"0,0,1,0\">", "<StackPanel Orientation=\"Horizontal\"><StackPanel.LayoutTransform><SkewTransform AngleX=\"-12\"/></StackPanel.LayoutTransform>\r\n                                    <Decorator Margin=\"0,0,1,0\">");
		int num12 = Anchor(t, Named("ChainScorePanel"));
		int num13 = t.IndexOf("<Grid><local:FZMaterial Style=\"{StaticResource VML_Style_ChainGlow}\"", num12, StringComparison.Ordinal);
		int num14 = t.IndexOf("</Canvas><Grid> <!-- VML fix_skill_outline v1 -->", num12, StringComparison.Ordinal);
		if (num13 < num12 || num14 < num13)
		{
			throw new InvalidDataException("Chain score layers changed.");
		}
		t = t.Substring(0, num13) + "<Grid>" + t.Substring(num14 + "</Canvas>".Length);
		t = t.Replace("<local:FZTextBlock x:Name=\"ChainScore\" FontFamily=\"Moire\" Text=\"{HUDDataBinding Score}\" Style=\"{StaticResource A_Style_FZTextBlock_Chain_Score}\" RenderTransformOrigin=\"0,0.5\" Effect=\"{StaticResource VCCC_Effect_ScoreEdge}\"/>", "<local:FZTextBlock x:Name=\"ChainScore\" Color=\"#FFCBD0E0\" FontFamily=\"Moire\" Text=\"{HUDDataBinding Score}\" Style=\"{StaticResource A_Style_FZTextBlock_Chain_Score}\" RenderTransformOrigin=\"0,0.5\" Effect=\"{StaticResource VCCC_Effect_ScoreEdge}\"/><Grid IsHitTestVisible=\"False\"><Grid.OpacityMask><LinearGradientBrush StartPoint=\"0.5,0\" EndPoint=\"0.5,1\"><GradientStop Color=\"#00FFFFFF\" Offset=\"0.18\"/><GradientStop Color=\"#25FFFFFF\" Offset=\"0.39\"/><GradientStop Color=\"#A4FFFFFF\" Offset=\"0.63\"/><GradientStop Color=\"#FFFFFFFF\" Offset=\"0.87\"/></LinearGradientBrush></Grid.OpacityMask><local:FZTextBlock Color=\"#FF750FD9\" FontFamily=\"Moire\" Text=\"{HUDDataBinding Score}\" Style=\"{StaticResource A_Style_FZTextBlock_Chain_Score}\" RenderTransformOrigin=\"0,0.5\"/></Grid>");
		t = t.Replace("FontFamily=\"Moire\" Text=\"{HUDDataBinding Score}\"", "FontFamily=\"Moire\" TrackingAdjust=\"-0.035\" Text=\"{HUDDataBinding Score}\"");
		Anchor(t, "<Viewbox HorizontalAlignment=\"Center\" Margin=\"196,0,14,0\" VerticalAlignment=\"Top\" Stretch=\"Uniform\" StretchDirection=\"DownOnly\">");
		t = t.Replace("<Viewbox HorizontalAlignment=\"Center\" Margin=\"196,0,14,0\" VerticalAlignment=\"Top\" Stretch=\"Uniform\" StretchDirection=\"DownOnly\">", "<Canvas x:Name=\"VML_TireMist\" Width=\"0\" Height=\"0\" HorizontalAlignment=\"Right\" VerticalAlignment=\"Top\" IsHitTestVisible=\"False\" Opacity=\"{Binding Opacity, ElementName=FinalScore}\">\r\n    <Canvas.Resources><Style x:Key=\"VML_SprayTint\" TargetType=\"{x:Type local:FZMaterial}\">\r\n        <Setter Property=\"Color\" Value=\"#FFCFCFCF\"/>\r\n        <Style.Triggers><DataTrigger Binding=\"{Binding (local:BindingProxy.A), RelativeSource={RelativeSource AncestorType=local:HUDSkillControl}}\" Value=\"{x:Static local:Season.Winter}\">\r\n            <Setter Property=\"Color\" Value=\"#FFFFFFFF\"/>\r\n        </DataTrigger></Style.Triggers>\r\n    </Style></Canvas.Resources><Grid x:Name=\"VML_Dust0\" Canvas.Left=\"-503\" Canvas.Top=\"-70\" Opacity=\"0\" Width=\"3\" Height=\"3\">\r\n      <Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform>\r\n      \r\n      <local:FZMaterial Style=\"{StaticResource VML_SprayTint}\" Preset=\"{Roundtangle CornerRadius=1.4}\"/>\r\n    </Grid><Grid x:Name=\"VML_Dust1\" Canvas.Left=\"-484\" Canvas.Top=\"-67\" Opacity=\"0\" Width=\"4\" Height=\"4\">\r\n      <Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform>\r\n      \r\n      <local:FZMaterial Style=\"{StaticResource VML_SprayTint}\" Preset=\"{Roundtangle CornerRadius=1.4}\"/>\r\n    </Grid><Grid x:Name=\"VML_Dust2\" Canvas.Left=\"-500\" Canvas.Top=\"-78\" Opacity=\"0\" Width=\"2.5\" Height=\"2.5\">\r\n      <Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform>\r\n      \r\n      <local:FZMaterial Style=\"{StaticResource VML_SprayTint}\" Preset=\"{Roundtangle CornerRadius=1.4}\"/>\r\n    </Grid><Grid x:Name=\"VML_Dust3\" Canvas.Left=\"-483\" Canvas.Top=\"-69\" Opacity=\"0\" Width=\"3\" Height=\"3\">\r\n      <Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform>\r\n      \r\n      <local:FZMaterial Style=\"{StaticResource VML_SprayTint}\" Preset=\"{Roundtangle CornerRadius=1.4}\"/>\r\n    </Grid><Grid x:Name=\"VML_Dust4\" Canvas.Left=\"-487\" Canvas.Top=\"-67\" Opacity=\"0\" Width=\"2.5\" Height=\"2.5\">\r\n      <Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform>\r\n      \r\n      <local:FZMaterial Style=\"{StaticResource VML_SprayTint}\" Preset=\"{Roundtangle CornerRadius=1.4}\"/>\r\n    </Grid><Grid x:Name=\"VML_Dust5\" Canvas.Left=\"-482\" Canvas.Top=\"-73\" Opacity=\"0\" Width=\"4\" Height=\"4\">\r\n      <Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform>\r\n      \r\n      <local:FZMaterial Style=\"{StaticResource VML_SprayTint}\" Preset=\"{Roundtangle CornerRadius=1.4}\"/>\r\n    </Grid><Grid x:Name=\"VML_Dust6\" Canvas.Left=\"-497\" Canvas.Top=\"-69\" Opacity=\"0\" Width=\"2\" Height=\"2\">\r\n      <Grid.RenderTransform><TranslateTransform/></Grid.RenderTransform>\r\n      \r\n      <local:FZMaterial Style=\"{StaticResource VML_SprayTint}\" Preset=\"{Roundtangle CornerRadius=1.4}\"/>\r\n    </Grid></Canvas>" + "<Viewbox HorizontalAlignment=\"Center\" Margin=\"196,0,14,0\" VerticalAlignment=\"Top\" Stretch=\"Uniform\" StretchDirection=\"DownOnly\">".Replace("Margin=\"0,0,5,0\"", "Margin=\"0,0,5,0\" RenderTransformOrigin=\"1,0.5\"") + "<Viewbox.RenderTransform><RotateTransform Angle=\"-5\"/></Viewbox.RenderTransform>");
		t = Regex.Replace(t, "<local:FZMaterial Style=\"\\{StaticResource VCCC_Style_ScoreSpark[0-9]+\\}\"[^>]*>.*?</local:FZMaterial>", "", RegexOptions.Singleline);
		int num15 = Anchor(t, "<Grid Margin=\"0,-20,0,0\" VerticalAlignment=\"Top\">");
		int num16 = Anchor(t, Named("BottomBounds"));
		if (num16 <= num15)
		{
			throw new InvalidDataException("Skill states changed.");
		}
		string text6 = t.Substring(num15, num16 - num15).Replace("#FFCBD0E0", "#FFEEFFFD").Replace("#FF750FD9", "#FF9749EF")
			.Replace("#CCFFFFFF", "#DE58F4DB")
			.Replace("#FF84EDFF", "#FF39EADA")
			.Replace("#FFB9B4FF", "#FFB589FF")
			.Replace("ScaleX=\"2.42\" ScaleY=\"2.19\"", "ScaleX=\"2.5\" ScaleY=\"2.26\"");
		string text7 = t.Substring(num16).Replace("#FF48F7E0", "#FFEEF0F2").Replace("#FFDCDEEF", "#FFF7F7F8")
			.Replace("#FFCBD0E0", "#FFF8F9FA")
			.Replace("#FF750FD9", "#FF868A91");
		return t.Substring(0, num15) + text6 + text7;
	}

	private static string WhiteSkillFeed(string t)
	{
		t = Regex.Replace(t, "#(?:FF|9C)[A-F0-9]{6}", delegate(Match m)
		{
			string value = m.Value;
			if (value.Substring(3, 2) == value.Substring(5, 2) && value.Substring(5, 2) == value.Substring(7, 2))
			{
				return value;
			}
			switch (value)
			{
			case "#FF8A4DFF":
			case "#FF887AFF":
			case "#FF31CFE1":
			case "#FF1FA8C0":
			case "#9C7856C9":
				return "#FF000000";
			case "#FF9B30FF":
				return "#00000000";
			default:
				return "#FFFFFFFF";
			}
		});
		t = t.Replace("#DE58F4DB", "#CCFFFFFF").Replace("Color=\"#C0000000\" Height=\"30\"", "Color=\"#D6000000\" Height=\"36\"").Replace("Property=\"CapHeight\" Value=\"22\"", "Property=\"CapHeight\" Value=\"25\"")
			.Replace("Property=\"CapHeight\" Value=\"18\"", "Property=\"CapHeight\" Value=\"21\"")
			.Replace("Property=\"CapHeight\" Value=\"26\"", "Property=\"CapHeight\" Value=\"29\"")
			.Replace("CapHeight=\"15\"", "CapHeight=\"20\"")
			.Replace("CapHeight=\"17\"", "CapHeight=\"21\"")
			.Replace("CapHeight=\"23\"", "CapHeight=\"25\"")
			.Replace("CapHeight=\"12\"", "CapHeight=\"15\"")
			.Replace("CapHeight=\"17.5\"", "CapHeight=\"20\"");
		t = t.Replace("<Grid Style=\"{StaticResource VML_Style_CheerEchoB}\">", "<Canvas x:Name=\"VML_CheerBurst\" Width=\"0\" Height=\"0\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Bottom\" Opacity=\"0\" IsHitTestVisible=\"False\"><Canvas.RenderTransform><TranslateTransform/></Canvas.RenderTransform><Ellipse Canvas.Left=\"0\" Canvas.Top=\"0\" Width=\"2\" Height=\"2\" Fill=\"#FF84F8D7\"/><Ellipse Canvas.Left=\"9\" Canvas.Top=\"-7\" Width=\"4\" Height=\"4\" Fill=\"#FFB49AFF\"/><Ellipse Canvas.Left=\"18\" Canvas.Top=\"-14\" Width=\"3\" Height=\"3\" Fill=\"#FFFFDA81\"/><Ellipse Canvas.Left=\"27\" Canvas.Top=\"-6\" Width=\"5\" Height=\"5\" Fill=\"#FF84F8D7\"/><Ellipse Canvas.Left=\"36\" Canvas.Top=\"-13\" Width=\"2\" Height=\"2\" Fill=\"#FFB49AFF\"/><Ellipse Canvas.Left=\"45\" Canvas.Top=\"-5\" Width=\"4\" Height=\"4\" Fill=\"#FFFFDA81\"/><Ellipse Canvas.Left=\"54\" Canvas.Top=\"-12\" Width=\"3\" Height=\"3\" Fill=\"#FF84F8D7\"/><Ellipse Canvas.Left=\"63\" Canvas.Top=\"-4\" Width=\"5\" Height=\"5\" Fill=\"#FFB49AFF\"/><Ellipse Canvas.Left=\"72\" Canvas.Top=\"-11\" Width=\"2\" Height=\"2\" Fill=\"#FFFFDA81\"/></Canvas><Grid Style=\"{StaticResource VML_Style_CheerEchoB}\">");
		string[] array = new string[2] { "A", "B" };
		foreach (string text in array)
		{
			string text2 = "<Storyboard x:Key=\"A_Storyboard_Transition_SkillExpiring" + text + "ToChainCompleted\">";
			t = t.Replace(text2, text2 + "<DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_CheerBurst\" Storyboard.TargetProperty=\"(UIElement.Opacity)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.00\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.42\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.54\" Value=\"0.95\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.18\" Value=\"0\"/></DoubleAnimationUsingKeyFrames>\r\n<DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_CheerBurst\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.00\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.42\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.54\" Value=\"4.8\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.18\" Value=\"15\"/></DoubleAnimationUsingKeyFrames>\r\n<DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_CheerBurst\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.00\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.42\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.54\" Value=\"-16.32\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.18\" Value=\"-34\"/></DoubleAnimationUsingKeyFrames>\r\n" + (t.Contains(Named("VML_TireMist")) ? "<DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust0\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.460\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.130\" Value=\"-87\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust0\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.460\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.835\" Value=\"-24\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.130\" Value=\"-15\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust0\" Storyboard.TargetProperty=\"Opacity\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.460\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.530\" Value=\"0.85\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.829\" Value=\"0.55\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.130\" Value=\"0\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust1\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.567\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.302\" Value=\"-106\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust1\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.567\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.979\" Value=\"-9\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.302\" Value=\"0\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust1\" Storyboard.TargetProperty=\"Opacity\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.487\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.637\" Value=\"0.85\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.971\" Value=\"0.55\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.302\" Value=\"0\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust2\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.674\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.474\" Value=\"-64\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust2\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.674\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.122\" Value=\"-30\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.474\" Value=\"-21\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust2\" Storyboard.TargetProperty=\"Opacity\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.514\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.744\" Value=\"0.85\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.114\" Value=\"0.55\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.474\" Value=\"0\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust3\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.781\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.646\" Value=\"-77\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust3\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.781\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.265\" Value=\"-19\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.646\" Value=\"-10\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust3\" Storyboard.TargetProperty=\"Opacity\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.541\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.851\" Value=\"0.85\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.257\" Value=\"0.55\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.646\" Value=\"0\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust4\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.888\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.558\" Value=\"-129\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust4\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.888\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.263\" Value=\"-4\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.558\" Value=\"5\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust4\" Storyboard.TargetProperty=\"Opacity\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.568\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:0.958\" Value=\"0.85\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.257\" Value=\"0.55\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.558\" Value=\"0\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust5\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.995\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.730\" Value=\"-97\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust5\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.995\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.407\" Value=\"-29\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.730\" Value=\"-20\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust5\" Storyboard.TargetProperty=\"Opacity\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.595\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.065\" Value=\"0.85\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.399\" Value=\"0.55\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.730\" Value=\"0\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust6\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.X)\"><LinearDoubleKeyFrame KeyTime=\"0:0:1.102\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.902\" Value=\"-74\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust6\" Storyboard.TargetProperty=\"(UIElement.RenderTransform).(TranslateTransform.Y)\"><LinearDoubleKeyFrame KeyTime=\"0:0:1.102\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.550\" Value=\"-10\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.902\" Value=\"-1\"/></DoubleAnimationUsingKeyFrames><DoubleAnimationUsingKeyFrames Storyboard.TargetName=\"VML_Dust6\" Storyboard.TargetProperty=\"Opacity\"><LinearDoubleKeyFrame KeyTime=\"0:0:0.622\" Value=\"0\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.172\" Value=\"0.85\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.542\" Value=\"0.55\"/><LinearDoubleKeyFrame KeyTime=\"0:0:1.902\" Value=\"0\"/></DoubleAnimationUsingKeyFrames>" : ""));
		}
		return t;
	}

	private static string SwapOne(string t, string a, string b)
	{
		int startIndex = Anchor(t, a);
		return t.Remove(startIndex, a.Length).Insert(startIndex, b);
	}

	private static byte[] EditHud(string part, string rel, byte[] data)
	{
		if (RenderLayout.Length == 0)
		{
			return data;
		}
		bool flag = part == "hud" && rel.EndsWith("/A_Hud.xaml");
		bool flag2 = rel == "mediapc/UI/Controls/HUDAnnaControl.xaml";
		bool flag3 = part == "hud" && rel.EndsWith("/HUDRivalsEverywhereControl.xaml");
		bool flag4 = part == "hud" && rel.EndsWith("/A_NotificationLayer.xaml");
		bool flag5 = part == "skillhud" && rel.EndsWith("/HUDSkillControl.xaml");
		bool flag6 = part == "mono" && rel.EndsWith("/A_CarSelect.xaml");
		if (!flag && !flag2 && !flag3 && !flag4 && !flag5 && !flag6)
		{
			return data;
		}
		Place[] array = Decode(RenderLayout);
		FitAll(array);
		string text = Encoding.UTF8.GetString(data);
		string text2 = text;
		if (flag)
		{
			string value;
			Mods.First((Mod m) => m.Id == "huda").Src.TryGetValue("mediapc/UI/Controls/HUDAnnaControl.xaml", out value);
			if (!array[0].Visible || value == "map_none" || value == "map_mini")
			{
				string text3 = ((value == "map_mini" && array[0].Visible) ? "230" : "102");
				text = SwapOne(text, "HorizontalAlignment=\"Left\" VerticalAlignment=\"Bottom\" Margin=\"24,0,0,24\"", "HorizontalAlignment=\"Center\" VerticalAlignment=\"Top\" Margin=\"0,68,0,0\"");
				text = text.Replace("Width=\"411\" Height=\"68\" VerticalAlignment=\"Bottom\" HorizontalAlignment=\"Left\" Margin=\"12,0,0,12\"", "Width=\"411\" Height=\"68\" VerticalAlignment=\"Top\" HorizontalAlignment=\"Center\" Margin=\"0," + text3 + ",0,0\"");
			}
			else if (array[0].Changed)
			{
				text = WithTransform(text, Named("VML_MapNotice"), "Grid", array[0], 0.9297520661157024, 0.0, 0.0, "0,1", false);
				text = WithTransform(text, Named("VML_Entering"), "Grid", array[0], 1.0227272727272727, 0.0, 0.0, "0,1", false);
			}
			if (array[3].Changed)
			{
				text = WithTransform(text, Named("VML_PartyAnchor"), "Grid", array[3], 0.9297520661157024, 0.0, 0.0, null, false);
			}
			if (Behind(array))
			{
				text = BehindCar(text, array, 1.0227272727272727, 66.0 / (double)UiScale());
				if (Reserve(array))
				{
					text = CarLettering(text);
				}
			}
			else if (array[4].Changed)
			{
				text = WithTransform(text, Named("HUDSkill"), "Grid", array[4], 1.0227272727272727, 0.0, 0.0, null, true);
			}
			if (array[5].Changed)
			{
				text = WithTransform(text, "<local:HUDRaceProgressControl HUDData.", "local:HUDRaceProgressControl", array[5], 67.5 / (double)UiScale(), 0.0, 0.0, "0,0", false);
			}
			if (array[6].Changed)
			{
				text = WithTransform(text, Named("VML_DrivingCar"), "Grid", array[6], 1.0227272727272727 / CardGrow, 0.0, 0.0, "0.940025,0", false);
				if (array[6].Font == 1)
				{
					int num = Anchor(text, Named("VML_ModelFront"));
					int num2 = Anchor(text, "<!-- End car model -->");
					string text4 = text.Substring(num, num2 - num);
					string text5 = "FontFamily=\"Horizon_C\"";
					Anchor(text4, text5);
					text = text.Substring(0, num) + text4.Replace(text5, "FontFamily=\"Horizon_A\"") + text.Substring(num2);
				}
			}
			if (array[8].Changed)
			{
				text = WithTransform(text, Named("HUDProximity"), "Grid", array[8], 0.9297520661157024, 269.0144628099173, 0.0, null, true);
			}
			if (array[9].Changed)
			{
				text = WithTransform(text, Named("VCCC_Speedo"), "local:HUDSpeedometerControl", array[9], 1.0227272727272727, 0.0, 0.0, null, true);
			}
		}
		if (flag2)
		{
			array[0] = Positioned(array, 0, part == "map_mini");
			if (array[0].Changed && part != "map_none")
			{
				if (part == "map_mini")
				{
					text = WithTransform(text, Named("VML_Map_mini"), "Grid", array[0], 0.743801652892562, 196.5, 0.0, null, true, true);
				}
				else
				{
					int num3 = Anchor(text, "<Grid " + Named("Minimap") + " ");
					int num4 = Anchor(text, "<!-- vibeLiNK compass (experimental): top-centre");
					if (num3 >= num4)
					{
						throw new InvalidDataException("Map bounds invalid.");
					}
					string value2 = "<Grid x:Name=\"VML_Map_User\" Grid.Row=\"1\" Grid.Column=\"0\" HorizontalAlignment=\"Left\" VerticalAlignment=\"Top\" Width=\"{StaticResource A_Double_Map_Width}\" Height=\"{StaticResource A_Double_Map_Height}\"><Grid.RowDefinitions><RowDefinition Height=\"0\"/><RowDefinition Height=\"*\"/></Grid.RowDefinitions>";
					text = text.Insert(num4, "</Grid>").Insert(num3, value2);
					text = WithTransform(text, Named("VML_Map_User"), "Grid", array[0], 0.743801652892562, 0.0, 0.0, "0,1", false);
				}
			}
			if (array[1].Changed)
			{
				text = WithTransform(text, Named("VCCC_Stack"), "Grid", array[1], 0.743801652892562, 0.0, 0.0, null, true, true);
			}
			if (array[2].Changed)
			{
				text = WithTransform(text, Named("VCCC_Compass"), "Grid", array[2], 0.743801652892562, 474.5, 0.0, null, true, true);
			}
		}
		if (flag && (array[7].Changed || Reserve(array)))
		{
			Place place = array[7];
			double num5 = 67.5 / (double)UiScale();
			int num6 = Anchor(text, Named("VML_DriftFeed"));
			int num7 = text.IndexOf("Margin=\"", num6, StringComparison.Ordinal) + 8;
			int num8 = text.IndexOf('"', num7);
			if (num7 < num6 || num8 > num6 + 250)
			{
				throw new InvalidDataException("Drift dock changed.");
			}
			text = text.Substring(0, num7) + "0," + Num((DriftTop(array) + (double)place.Y) * num5) + "," + Num((DriftRight(array) - (double)place.X) * num5) + ",0" + text.Substring(num8);
			int num9 = Anchor(text, Named("VML_DriftSize"));
			int num10 = text.IndexOf("<ScaleTransform ScaleX=\"0.82\" ScaleY=\"0.82\"/>", num9, StringComparison.Ordinal);
			if (num10 < num9 || num10 - num9 > 200)
			{
				throw new InvalidDataException("Drift feed scale changed.");
			}
			text = text.Remove(num10, "<ScaleTransform ScaleX=\"0.82\" ScaleY=\"0.82\"/>".Length).Insert(num10, ScaleXY(0.82 * DriftRatio(array) * (double)place.Size * 0.01));
			if (!place.Visible)
			{
				text = text.Insert(num9, "Opacity=\"0\" ");
			}
		}
		if (flag4 && array[3].Changed)
		{
			double num11 = 67.5 / (double)UiScale();
			double num12 = (double)array[3].Size / 100.0;
			string value3 = "<Setter Property=\"HorizontalAlignment\" Value=\"Left\"/>";
			int startIndex = Anchor(text, Named("VML_PopupSlot"));
			int num13 = text.IndexOf(value3, startIndex, StringComparison.Ordinal);
			int num14 = text.IndexOf("</MultiDataTrigger>", num13, StringComparison.Ordinal);
			string input = text.Substring(num13, num14 - num13);
			double num15 = 10 + array[3].X;
			double val = 869.0075 - 42.695 * num12 - (double)array[3].Y;
			input = Regex.Replace(input, "Property=\"Margin\" Value=\"[^\"]+\"", "Property=\"Margin\" Value=\"" + Num(num15 * num11) + ",0,0," + Num(Math.Max(8.0, val) * num11) + "\"");
			if (array[3].Size != 100)
			{
				input = input.Replace(ScaleXY(1.0), ScaleXY(num12));
			}
			if (!array[3].Visible)
			{
				input += "<Setter Property=\"Opacity\" Value=\"0\"/>";
			}
			text = text.Substring(0, num13) + input + text.Substring(num14);
			int num16 = num13 + input.Length;
			while (true)
			{
				int num17 = text.IndexOf("</Style.Triggers>", num16, StringComparison.Ordinal);
				num13 = text.IndexOf(value3, num16, num17 - num16, StringComparison.Ordinal);
				if (num13 < 0)
				{
					break;
				}
				num14 = text.IndexOf("</DataTrigger>", num13, StringComparison.Ordinal);
				input = text.Substring(num13, num14 - num13);
				input = Regex.Replace(input, "Property=\"Margin\" Value=\"[^\"]+\"", "Property=\"Margin\" Value=\"" + Num(NoticeSpot(array[3]).X * num11) + "," + Num(NoticeSpot(array[3]).Y * num11) + ",0,0\"");
				if (array[3].Size != 100)
				{
					input = input + "<Setter Property=\"LayoutTransform\"><Setter.Value>" + ScaleXY(1.3 * num12) + "</Setter.Value></Setter>";
				}
				text = text.Substring(0, num13) + input + text.Substring(num14);
				num16 = num13 + input.Length;
			}
		}
		if (Reserve(array) && flag5)
		{
			text = SlideSkill(text);
		}
		TextSettings pref = Look(array);
		if (flag6)
		{
			text = MenuStats(text, pref);
		}
		if (flag)
		{
			text = CarText(text, pref);
		}
		if (flag5)
		{
			text = SkillText(WhiteSkillFeed(text), pref);
		}
		if (flag || flag2)
		{
			text = ApplyLayers(text, array, flag2);
		}
		if (text2 == text)
		{
			return data;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.XmlResolver = null;
		xmlDocument.LoadXml(text);
		return Encoding.UTF8.GetBytes(text);
	}

	private static bool IsLayoutFile(string x)
	{
		if (!(x == "mediapc/UI/Controls/HUDAnnaControl.xaml") && !x.EndsWith("/A_Hud.xaml") && !x.EndsWith("/HUDRivalsEverywhereControl.xaml") && !x.EndsWith("/A_NotificationLayer.xaml") && !x.EndsWith("/HUDSkillControl.xaml"))
		{
			return x.EndsWith("/A_CarSelect.xaml");
		}
		return true;
	}

	private static string[] HudDocuments()
	{
		return Mods.First((Mod m) => m.Id == "huda").Files.Where(IsLayoutFile).OrderBy((string f) => f, StringComparer.Ordinal).ToArray();
	}

	private static void VerifySnapshot(string path, out string map, out string layout)
	{
		using (ZipArchive zipArchive = ZipFile.OpenRead(path))
		{
			ZipArchiveEntry entry = zipArchive.GetEntry("layout.vml");
			if (entry == null || entry.Length > 16384)
			{
				throw new InvalidDataException("Missing HUD backup settings.");
			}
			string[] array;
			using (StreamReader streamReader = new StreamReader(entry.Open(), Encoding.UTF8))
			{
				array = streamReader.ReadToEnd().Split('\n');
			}
			string[] array2 = HudDocuments();
			if (array.Length != 4 + array2.Length || (array[0] != "VML1" && array[0] != "VML2") || !MapIds.Contains(array[2]))
			{
				throw new InvalidDataException("This HUD backup is incompatible.");
			}
			map = array[2];
			layout = array[3];
			Decode(layout);
			if (array[0] == "VML1")
			{
				layout = LiftRoster(layout);
			}
			for (int i = 0; i < array2.Length; i++)
			{
				ZipArchiveEntry entry2 = zipArchive.GetEntry(array2[i]);
				if (entry2 == null || entry2.Length < 1 || entry2.Length > 16777216)
				{
					throw new InvalidDataException("Incomplete HUD backup.");
				}
				using (Stream inputStream = entry2.Open())
				{
					using (SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider())
					{
						string text = BitConverter.ToString(sHA256CryptoServiceProvider.ComputeHash(inputStream)).Replace("-", "");
						if (text != array[i + 4])
						{
							throw new InvalidDataException("Damaged HUD backup.");
						}
					}
				}
			}
		}
	}

	private static void SnapshotHud()
	{
		if (Root == null || !State.ContainsKey("mediapc/UI/Controls/HUDAnnaControl.xaml"))
		{
			return;
		}
		string[] array = HudDocuments();
		if (array.Length != 6)
		{
			throw new InvalidDataException("Unexpected HUD file list.");
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			string value;
			if (!State.TryGetValue(text, out value) || !File.Exists(Target(text)) || ShaFile(Target(text)) != value)
			{
				return;
			}
		}
		string value2;
		if ((State.TryGetValue("cfg|specialLayout1", out value2) || State.TryGetValue("cfg|layout1", out value2)) && value2 != SavedLayout)
		{
			throw new InvalidDataException("Check the saved HUD layout before editing.");
		}
		IEnumerable<string> values = new string[4]
		{
			"VML2",
			Environment.MachineName,
			SavedMap,
			SavedLayout
		}.Concat(array.Select((string f) => State[f]));
		string text2 = string.Join("\n", values);
		string text3 = Sha(Encoding.UTF8.GetBytes(text2)).Substring(0, 20);
		Directory.CreateDirectory(RecoveryDir);
		string[] files = Directory.GetFiles(RecoveryDir, "HUD-*-" + text3 + ".zip");
		string map;
		string layout;
		foreach (string path in files)
		{
			try
			{
				VerifySnapshot(path, out map, out layout);
				if (map == SavedMap && layout == SavedLayout)
				{
					return;
				}
			}
			catch (InvalidDataException)
			{
			}
		}
		string text4 = System.IO.Path.Combine(RecoveryDir, "HUD-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff", CultureInfo.InvariantCulture) + "-" + text3 + ".zip");
		string text5 = text4 + ".tmp";
		try
		{
			using (ZipArchive zipArchive = ZipFile.Open(text5, ZipArchiveMode.Create))
			{
				using (StreamWriter streamWriter = new StreamWriter(zipArchive.CreateEntry("layout.vml").Open(), new UTF8Encoding(false)))
				{
					streamWriter.Write(text2);
				}
				string[] array3 = array;
				foreach (string text6 in array3)
				{
					zipArchive.CreateEntryFromFile(Target(text6), text6, CompressionLevel.Optimal);
				}
			}
			VerifySnapshot(text5, out map, out layout);
			File.Move(text5, text4);
		}
		finally
		{
			if (File.Exists(text5))
			{
				File.Delete(text5);
			}
		}
	}

	private static void RestoreSnapshot(string path)
	{
		string map;
		string layout;
		VerifySnapshot(path, out map, out layout);
		SnapshotHud();
		StageLayout(layout, map, false);
		Checks["huda"].IsChecked = true;
		UpdateButton();
		SetStatus("HUD backup selected. Review it before applying.");
	}

	private static void PickSnapshot()
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Title = T("Restore HUD");
			openFileDialog.InitialDirectory = RecoveryDir;
			openFileDialog.Filter = "VHO HUD|HUD-*.zip";
			openFileDialog.CheckFileExists = true;
			openFileDialog.Multiselect = false;
			OpenFileDialog openFileDialog2 = openFileDialog;
			if (openFileDialog2.ShowDialog(W) == true)
			{
				RestoreSnapshot(openFileDialog2.FileName);
			}
		}
		catch (Exception ex)
		{
			SetStatus(ex.Message);
		}
	}

	private static bool HasSnapshots()
	{
		try
		{
			return Directory.Exists(RecoveryDir) && Directory.EnumerateFiles(RecoveryDir, "HUD-*.zip").Any();
		}
		catch (IOException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	private static void EditHudLayout()
	{
		try
		{
			SnapshotHud();
			UpdateBackupLink();
			HudEditor hudEditor = new HudEditor();
			hudEditor.Win.Owner = W;
			hudEditor.Win.ShowDialog();
		}
		catch (Exception ex)
		{
			SetStatus(ex.Message);
		}
	}

	private static void StageLayout(string layout, string map, bool changed)
	{
		if (map != "clear")
		{
			map = "terrain";
		}
		Decode(layout);
		CheckRecordOrReload();
		Dictionary<string, string> state = State;
		try
		{
			State = new Dictionary<string, string>(state, state.Comparer);
			if (map == SavedMap)
			{
				State.Remove("cfg|draftMap1");
			}
			else
			{
				State["cfg|draftMap1"] = map;
			}
			bool flag = HasLabSettings(layout);
			SavePending(layout, changed || flag || map != PendingMap || state.ContainsKey("cfg|draftMap1") || map != SavedMap);
			PendingMap = map;
		}
		catch
		{
			State = state;
			throw;
		}
	}

	private static void UpdateBackupLink()
	{
		if (BackupLink != null)
		{
			BackupLink.Visibility = ((!HasSnapshots()) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private static void PrepareLayout(bool active)
	{
		if (!active)
		{
			return;
		}
		Decode(PendingLayout);
		SelectRender(PendingLayout);
		Mod mod = Mods.First((Mod x) => x.Id == "huda");
		string[] array = HudDocuments();
		foreach (string text in array)
		{
			string part = mod.Src[text];
			byte[] b = PartBytes(part, text);
			if (FpMine(mod, text) != Sha(b))
			{
				throw new InvalidDataException("Inconsistent HUD layout.");
			}
		}
	}

	private static void EditorPreview(string path, bool demo)
	{
		HudEditor hudEditor = new HudEditor();
		FrameworkElement frameworkElement = (FrameworkElement)hudEditor.Win.Content;
		hudEditor.Win.Content = null;
		frameworkElement.Measure(new Size(1040.0, 647.0));
		frameworkElement.Arrange(new Rect(0.0, 0.0, 1040.0, 647.0));
		frameworkElement.UpdateLayout();
		if (demo)
		{
			hudEditor.Exercise();
		}
		frameworkElement.UpdateLayout();
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(1040, 647, 96.0, 96.0, PixelFormats.Pbgra32);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawRectangle(Brush("#100D1C"), null, new Rect(0.0, 0.0, 1040.0, 647.0));
		}
		renderTargetBitmap.Render(drawingVisual);
		renderTargetBitmap.Render(frameworkElement);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using (FileStream stream = File.Create(path))
		{
			pngBitmapEncoder.Save(stream);
		}
	}

	private static string Arg(string[] a, string k)
	{
		int num = Array.IndexOf(a, k);
		if (num < 0 || num + 1 >= a.Length)
		{
			return null;
		}
		return a[num + 1];
	}

	private static int Fail(string msg, string log)
	{
		if (log != null)
		{
			File.WriteAllText(log, msg);
		}
		else
		{
			MessageBox.Show(msg, "VHO");
		}
		return 1;
	}

	private static void LoadPayload()
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		string[] manifestResourceNames = Assembly.GetExecutingAssembly().GetManifestResourceNames();
		foreach (string text in manifestResourceNames)
		{
			if (text.StartsWith("mod:"))
			{
				string[] array = text.Split(new char[1] { ':' }, 3);
				if (!dictionary.ContainsKey(array[1]))
				{
					dictionary[array[1]] = new List<string>();
				}
				dictionary[array[1]].Add(array[2]);
			}
		}
		foreach (Mod item in Mods.Concat(new Mod[1] { Both }))
		{
			if (item.Id == CarId)
			{
				foreach (string extra in CarExtras)
				{
					item.Files.Add(extra);
					item.Src.Add(extra, CarId);
				}
			}
			if (item.IsVehicle)
			{
				foreach (string key in Vehicles[item.Id].Files.Keys)
				{
					item.Files.Add(key);
					item.Src.Add(key, item.Id);
				}
			}
			string[] parts = item.Parts;
			foreach (string text2 in parts)
			{
				if (!dictionary.ContainsKey(text2))
				{
					continue;
				}
				foreach (string item2 in dictionary[text2])
				{
					if (!item.Src.ContainsKey(item2))
					{
						item.Files.Add(item2);
					}
					item.Src[item2] = text2;
				}
			}
			if (!item.Tiles)
			{
				continue;
			}
			string[] seasons = Seasons;
			foreach (string text3 in seasons)
			{
				for (int l = 0; l < 4; l++)
				{
					for (int m = 0; m < 1 << l; m++)
					{
						for (int n = 0; n < 1 << l; n++)
						{
							string text4 = "mediapc/UI/Textures/Data_Bound/Map_Brio_" + text3 + "/" + l + "-" + m + "-" + n + ".swatchbin";
							item.Files.Add(text4);
							item.Src[text4] = "tiles";
						}
					}
				}
			}
		}
		ScanPacks(false);
		Mod mod2 = Mods.FirstOrDefault((Mod mod3) => mod3.Files.Count == 0);
		if (mod2 != null)
		{
			throw new InvalidDataException("Missing files for " + mod2.Title);
		}
	}

	private static void ScanPacks(bool data)
	{
		OwnVideo.Clear();
		DiskAlias.Clear();
		foreach (Mod item in Mods.Where((Mod x) => x.Disk != null))
		{
			item.Files.Clear();
			item.Src.Clear();
			item.RestoreOnly = false;
			if (data && FindOwnVideo(item))
			{
				continue;
			}
			List<string> list = new List<string>();
			try
			{
				string[] diskFiles = item.DiskFiles;
				foreach (string text in diskFiles)
				{
					string text2 = text;
					if (text2.Contains("{slot}"))
					{
						string path = DiskPath(item.Disk, item.DiskFiles[0]);
						Match match = (File.Exists(path) ? Regex.Match(File.ReadAllText(path), "pgc36\\d\\d_loading_\\d") : null);
						if (match == null || !match.Success || !LoadSlots.Contains(match.Value))
						{
							list = null;
							break;
						}
						text2 = text2.Replace("{slot}", match.Value);
					}
					if (!File.Exists(DiskPath(item.Disk, text2)) || new FileInfo(DiskPath(item.Disk, text2)).Length == 0)
					{
						list = null;
						break;
					}
					using (File.OpenRead(DiskPath(item.Disk, text2)))
					{
					}
					list.Add(text2);
				}
			}
			catch (IOException)
			{
				list = null;
			}
			catch (UnauthorizedAccessException)
			{
				list = null;
			}
			if (list == null)
			{
				continue;
			}
			foreach (string item2 in list)
			{
				item.Files.Add(item2);
				item.Src[item2] = "disk:" + item.Disk;
			}
			foreach (string item3 in list.ToList())
			{
				Match match2 = Regex.Match(item3, "pgc36\\d\\d_loading_\\d");
				if (!match2.Success || !item3.EndsWith(".bk2"))
				{
					continue;
				}
				string[] loadSlots = LoadSlots;
				foreach (string newValue in loadSlots)
				{
					string text3 = item3.Replace(match2.Value, newValue);
					if (!(text3 == item3) && !item.Src.ContainsKey(text3))
					{
						item.Files.Add(text3);
						item.Src[text3] = "disk:" + item.Disk;
						DiskAlias[text3] = item3;
					}
				}
			}
		}
		foreach (Mod item4 in Mods.Where((Mod x) => x.Disk != null && x.Files.Count == 0))
		{
			item4.RestoreOnly = true;
			string[] diskFiles2 = item4.DiskFiles;
			foreach (string file in diskFiles2)
			{
				IEnumerable<string> enumerable = (file.Contains("{slot}") ? LoadSlots.Select((string slot) => file.Replace("{slot}", slot)) : new string[1] { file });
				foreach (string item5 in enumerable)
				{
					item4.Files.Add(item5);
					item4.Src[item5] = "disk:" + item4.Disk;
				}
			}
		}
	}

	private static string Fp(Stream s)
	{
		long length = s.Length;
		if (length <= 2097152)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				s.CopyTo(memoryStream);
				return Sha(memoryStream.ToArray());
			}
		}
		byte[] b = new byte[2097152];
		ReadFull(s, b, 0, 1048576);
		s.Seek(length - 1048576, SeekOrigin.Begin);
		ReadFull(s, b, 1048576, 1048576);
		return "L" + length + ":" + Sha(b);
	}

	private static void ReadFull(Stream s, byte[] b, int off, int n)
	{
		while (n > 0)
		{
			int num = s.Read(b, off, n);
			if (num <= 0)
			{
				throw new IOException("short read");
			}
			off += num;
			n -= num;
		}
	}

	private static bool HelpTexture(string path)
	{
		if (path.EndsWith(".swatchbin", StringComparison.OrdinalIgnoreCase))
		{
			return System.IO.Path.GetFileName(path).StartsWith("VHO-", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static string FpFile(string p)
	{
		Dictionary<string, string> dictionary = ((Root != null && p.StartsWith(Root, StringComparison.OrdinalIgnoreCase)) ? Seen : null);
		string value;
		if (dictionary != null && dictionary.TryGetValue(p, out value))
		{
			return value;
		}
		if (!File.Exists(p))
		{
			value = null;
		}
		else if (HelpTexture(p))
		{
			value = ShaFile(p);
		}
		else
		{
			using (FileStream s = File.OpenRead(p))
			{
				value = Fp(s);
			}
		}
		if (dictionary != null)
		{
			dictionary[p] = value;
		}
		return value;
	}

	private static string DiskPath(string folder, string rel)
	{
		if (OwnVideo.Contains(folder))
		{
			return VideoFile(folder);
		}
		string value;
		if (DiskAlias.TryGetValue(rel, out value))
		{
			rel = value;
		}
		return System.IO.Path.Combine(ExeDir, "mods", folder, rel.Replace('/', System.IO.Path.DirectorySeparatorChar));
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool CreateHardLink(string link, string target, IntPtr sa);

	private static bool PreviousStartScene(string hash)
	{
		switch (hash)
		{
		default:
			return hash == "1DA1FD29106499525FFB1A6266D1553DF38CCCC51A903C569BCF242369ED6E6A";
		case "0BE85DFF5B1C5F09D3B0547C1517293ACD34E1A83C6AC45A1F64BA71983FA87D":
		case "634E30ECE90690D7EC8E2245E35B174DC6ECE820986467A74F253BD82C58BBEB":
		case "E8C1C7BAEA10C603B07FD14AFB48070CC0905519E006420C9600D60B94FFBD26":
		case "30DB5154F11768B1023009EE965A65DD4F0086EF130A5053DFCECF2B9A08A225":
		case "CF165F729DF1708C3211D1D6C0A13B6D30C8FC9F16AEA6A8E8B94DE5B79E5BC8":
		case "189B55350653E0BBF3A1FE05448245B9F88570173E74C7027B0A8D51BE579C5B":
		case "B36221D44304A60DB187A8F007C0812BEA92B84AE58DCC1F3C1DFDE3D92A7ACE":
		case "E3EC3CC493016E98C902DBF3A734D24054F5929C8D33E2A64E16E7B50A7888B3":
			return true;
		}
	}

	private static string SourcePart(Mod m, string rel)
	{
		string text = m.Src[rel];
		if (rel == "mediapc/UI/Scenes/Anthem/A_Splash.xaml" && m.Id == "startvideo")
		{
			return "startlist";
		}
		return text;
	}

	private static string FpMine(Mod m, string rel)
	{
		return FpPart(SourcePart(m, rel), rel);
	}

	private static byte[] CarSettingsBytes()
	{
		string text = Target(CarSettingsStock);
		FileInfo fileInfo = new FileInfo(text);
		if (!fileInfo.Exists || fileInfo.Length == 0 || fileInfo.Length > 1048576)
		{
			return null;
		}
		string text2 = text + "|" + fileInfo.Length + "|" + fileInfo.LastWriteTimeUtc.Ticks;
		if (text2 != CarSettingsKey)
		{
			Encoding encoding = Encoding.GetEncoding(28591);
			string text3 = encoding.GetString(File.ReadAllBytes(text));
			int num = 0;
			for (int i = 0; i < CarEdits.GetLength(0); i++)
			{
				int num2 = text3.IndexOf(CarEdits[i, 0], StringComparison.Ordinal);
				if (num2 >= 0 && num2 == text3.LastIndexOf(CarEdits[i, 0], StringComparison.Ordinal))
				{
					text3 = text3.Replace(CarEdits[i, 0], CarEdits[i, 1]);
					num++;
				}
			}
			CarSettingsData = ((num == CarEdits.GetLength(0) && text3.Contains("<GlobalCarAttributes ")) ? encoding.GetBytes(text3) : null);
			CarSettingsKey = text2;
		}
		return CarSettingsData;
	}

	private static byte[] TireBytes(string rel)
	{
		using (ZipArchive stock = OpenTireStock("Materials"))
		{
			VehicleFile item = TireFile(WetLook, rel);
			if (stock.Entries.Count((ZipArchiveEntry e) => string.Equals(e.FullName, item.Member, StringComparison.OrdinalIgnoreCase)) != 1)
			{
				throw new InvalidDataException("Missing or duplicate sidewall material.");
			}
			return item.Generate(stock);
		}
	}

	private static bool TiresFit()
	{
		string[] array = new string[2] { "Materials", "shaders/car_tires_pg" }.Select((string n) => Target("media/cars/_library/" + n + ".zip")).ToArray();
		if (!array.All(PlainVehiclePath))
		{
			return false;
		}
		string text = string.Join("|", array.Select((string p) => p + "|" + new FileInfo(p).Length + "|" + new FileInfo(p).LastWriteTimeUtc.Ticks).ToArray());
		if (text != TiresKey)
		{
			try
			{
				CheckTireShader();
				foreach (string tirePath in TirePaths)
				{
					TireBytes(tirePath);
				}
				TiresKnown = true;
			}
			catch (InvalidDataException)
			{
				TiresKnown = false;
			}
			TiresKey = text;
		}
		return TiresKnown;
	}

	private static bool ForeignExtra(string rel)
	{
		string text = Target(rel);
		string value;
		if (!PlainVehiclePath(text))
		{
			return false;
		}
		string text2 = FpFile(text);
		return !(State.TryGetValue(rel, out value) && value == text2) && text2 != FpPart(CarId, rel);
	}

	private static string TireBlock()
	{
		if (TireArchiveConflict() || TirePaths.Any(ForeignExtra))
		{
			return "Another mod changes the tires, so VHO left them alone.";
		}
		if (!TiresFit())
		{
			return "The game's tires don't match this VHO build, so they stay stock.";
		}
		return null;
	}

	private static string SettingsBlock()
	{
		if (ForeignExtra(CarSettings))
		{
			return "Another mod changes the car settings, so VHO left the wheel blur and backfire alone.";
		}
		if (CarSettingsBytes() == null)
		{
			return "The game's car settings don't match this VHO build, so the wheel blur and backfire stay stock.";
		}
		return null;
	}

	private static bool ExtrasPending()
	{
		try
		{
			bool flag = TireBlock() == null;
			bool flag2 = SettingsBlock() == null;
			foreach (string carExtra in CarExtras)
			{
				if ((carExtra == CarSettings) ? flag2 : flag)
				{
					if (FpFile(Target(carExtra)) != FpPart(CarId, carExtra))
					{
						return true;
					}
				}
				else if (State.ContainsKey(carExtra))
				{
					return true;
				}
			}
		}
		catch (Exception e)
		{
			if (!Busy(e))
			{
				throw;
			}
		}
		return false;
	}

	private static string FpPart(string part, string rel)
	{
		if (part == CarId)
		{
			if (rel != CarSettings)
			{
				return TireFile(WetLook, rel).Output;
			}
			byte[] array = CarSettingsBytes();
			return (array == null) ? null : Sha(array);
		}
		if (Vehicles.ContainsKey(part))
		{
			return Vehicles[part].Files[rel].Output;
		}
		if (part == "landmark")
		{
			return LandmarkHashes[rel];
		}
		if (part == "tiles")
		{
			return GenFp(rel);
		}
		string key = part + ":" + rel;
		string value;
		if (FpCache.TryGetValue(key, out value))
		{
			return value;
		}
		if (rel == "mediapc/UI/Scenes/Anthem/Loading.xaml" && part.StartsWith("disk:"))
		{
			byte[] array = VideoScene(part);
			return FpCache[key] = ((array == null) ? null : Sha(array));
		}
		if (part.StartsWith("disk:"))
		{
			return FpCache[key] = FpFile(DiskPath(part.Substring(5), rel));
		}
		if (part != "videoload" && Assembly.GetExecutingAssembly().GetManifestResourceInfo("mod:" + part + ":" + rel) == null)
		{
			return FpCache[key] = null;
		}
		if (HelpTexture(rel))
		{
			return FpCache[key] = Sha(PartBytes(part, rel));
		}
		using (MemoryStream s = new MemoryStream(PartBytes(part, rel)))
		{
			value = Fp(s);
		}
		return FpCache[key] = value;
	}

	private static void RestoreOriginal(string backup, string path)
	{
		if (!File.Exists(backup))
		{
			throw new IOException("Missing original backup. Keep the installer with its state and backups. Check " + path);
		}
		Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
		string text = path + "." + Guid.NewGuid().ToString("N").Substring(0, 8) + ".tmp";
		try
		{
			File.Copy(backup, text, false);
			if (ReviewHash(text) != ReviewHash(backup))
			{
				throw new IOException("Backup verification failed. Check " + path);
			}
			Unlock(text);
			Unlock(path);
			Unlock(backup);
			if (File.Exists(path))
			{
				File.Replace(text, path, null);
			}
			else
			{
				File.Move(text, path);
			}
			File.Delete(backup);
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	private static void WriteMine(Mod m, string rel, string path)
	{
		string part = SourcePart(m, rel);
		if (rel == "mediapc/UI/Scenes/Anthem/Loading.xaml" && part.StartsWith("disk:"))
		{
			Swap(path, delegate(string temp)
			{
				File.WriteAllBytes(temp, VideoScene(part));
			});
			return;
		}
		if (part.StartsWith("disk:"))
		{
			string value;
			if (DiskAlias.TryGetValue(rel, out value))
			{
				string text = System.IO.Path.Combine(Root, value.Replace('/', System.IO.Path.DirectorySeparatorChar));
				if (File.Exists(text) && FpFile(text) == FpMine(m, rel))
				{
					if (File.Exists(path))
					{
						File.Delete(path);
					}
					if (CreateHardLink(path, text, IntPtr.Zero))
					{
						return;
					}
				}
			}
			Swap(path, delegate(string temp)
			{
				File.Copy(DiskPath(part.Substring(5), rel), temp, true);
			});
			return;
		}
		if (part == "landmark" && ActiveStyle == "industrialhd" && hdOutputs.ContainsKey(rel))
		{
			try
			{
				Swap(path, delegate(string temp)
				{
					File.WriteAllBytes(temp, Landmark(rel));
					if (ReviewHash(temp) != hdOutputs[rel])
					{
						throw new IOException("HD terrain write did not verify: " + rel);
					}
				});
				return;
			}
			finally
			{
				Prepared.Remove(rel);
			}
		}
		byte[] bytes = ((part == "landmark") ? Landmark(rel) : ((part == "tiles") ? GenTile(rel) : PartBytes(part, rel)));
		Swap(path, delegate(string temp)
		{
			File.WriteAllBytes(temp, bytes);
		});
	}

	private static string SeasonOf(string rel)
	{
		string text = rel.Substring("mediapc/UI/Textures/Data_Bound/Map_Brio_".Length);
		return text.Substring(0, text.IndexOf('/'));
	}

	private static string SeasonZip(string season)
	{
		return System.IO.Path.Combine(Root, "media", "ui", "textures", "data_bound", "Map_Brio_" + season + ".zip");
	}

	private static string ZipStamp(string zip)
	{
		FileInfo fileInfo = new FileInfo(zip);
		if (!fileInfo.Exists)
		{
			return null;
		}
		return fileInfo.Length + ":" + fileInfo.LastWriteTimeUtc.Ticks;
	}

	private static Dictionary<string, string> WithHd(Dictionary<string, string> basic, Dictionary<string, string> added)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(basic, StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, string> item in added)
		{
			dictionary[item.Key] = item.Value;
		}
		return dictionary;
	}

	private static void SelectStyle(string style)
	{
		if (!MapStyleIds.Contains(style))
		{
			throw new InvalidDataException("Unknown map style.");
		}
		ActiveStyle = style;
		Prepared.Clear();
		FpCache.Clear();
	}

	private static bool KnownMapTile(string rel, string have)
	{
		string text = ((have.Length == 64) ? have : ShaFile(Target(rel)));
		string value;
		if (!DetailHashes.TryGetValue(rel, out value))
		{
			value = LandmarkHashes[rel];
		}
		if (text == value || PriorMapTiles.Contains(rel + "|" + text))
		{
			return true;
		}
		string value2;
		if (industrialDetails.TryGetValue(rel, out value2) && text == value2)
		{
			return true;
		}
		if (mixedDetails.TryGetValue(rel, out value2) && text == value2)
		{
			return true;
		}
		if (hdOutputs.TryGetValue(rel, out value2) && text == value2)
		{
			return true;
		}
		return text == Sha(GenTile(rel));
	}

	private static Dictionary<string, string> CheckLandmarks(bool useHud, bool useTerrain)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Prepared.Clear();
		EditedTiles.Clear();
		Redrawn.Clear();
		foreach (string key in LandmarkHashes.Keys)
		{
			if (!useHud && !State.ContainsKey(key))
			{
				continue;
			}
			string text = FpFile(Target(key));
			string value;
			if (useHud && text != null && (!State.TryGetValue(key, out value) || text != value))
			{
				string path = System.IO.Path.Combine(BackupDir, key.Replace('/', System.IO.Path.DirectorySeparatorChar));
				if (File.Exists(path) != State.ContainsKey(key + "|backup"))
				{
					throw new InvalidDataException("Untracked map tile. Review before APPLY: " + key);
				}
				if (KnownMapTile(key, text))
				{
					dictionary.Add(key, text);
				}
				else if (State.ContainsKey(key))
				{
					throw new InvalidDataException("Changed outside VHO. Remove installed mods, then APPLY again: " + key);
				}
			}
			string value2;
			if (text != null && hdFingerprints.TryGetValue(key, out value2) && text == value2)
			{
				if (ReviewHash(Target(key)) != hdOutputs[key])
				{
					EditedTiles.Add(key);
				}
			}
			else if (text != null && DetailHashes.ContainsKey(key) && text == LandmarkHashes[key] && ShaFile(Target(key)) != DetailHashes[key])
			{
				EditedTiles.Add(key);
			}
			if (useHud && EditedTiles.Contains(key) && State.ContainsKey(key))
			{
				throw new InvalidDataException("Changed outside VHO. Remove installed mods, then APPLY again: " + key);
			}
			if (!useTerrain)
			{
				continue;
			}
			try
			{
				Landmark(key);
			}
			catch (InvalidDataException ex)
			{
				if (!ex.Message.StartsWith("Source ") && !ex.Message.StartsWith("Landmark source changed") && !ex.Message.StartsWith("Map tile missing") && !ex.Message.StartsWith("Not a plain map tile"))
				{
					throw;
				}
				Redrawn.Add(key);
				continue;
			}
			if (ActiveStyle == "industrialhd" && hdOutputs.ContainsKey(key) && text == LandmarkHashes[key])
			{
				Prepared.Remove(key);
			}
		}
		return dictionary;
	}

	private static bool PortSeam(string rel, int b)
	{
		HashSet<int> value;
		if (PortSeams.TryGetValue(System.IO.Path.GetFileName(rel), out value))
		{
			return value.Contains(b);
		}
		return false;
	}

	private static void ExpandMapMip(byte[] source, int sourceOffset, int side, byte[] target, int targetOffset)
	{
		int num = side * 2;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				int num2 = sourceOffset + 8 * ((i >> 1) * side + (j >> 1));
				int num3 = targetOffset + 8 * (num * i + j);
				target[num3] = source[num2];
				target[num3 + 1] = source[num2 + 1];
				target[num3 + 2] = source[num2 + 2];
				target[num3 + 3] = source[num2 + 3];
				for (int k = 0; k < 2; k++)
				{
					int num4 = source[num2 + 4 + 2 * (i & 1) + k] >> 4 * (j & 1);
					byte b = (byte)((num4 & 3) * 5 + ((num4 >> 2) & 3) * 80);
					target[num3 + 4 + 2 * k] = (target[num3 + 5 + 2 * k] = b);
				}
			}
		}
	}

	private static byte[] HighDetailTile(string rel, byte[] previous)
	{
		string name = "landmark:hd-" + SeasonOf(rel) + "-" + System.IO.Path.GetFileNameWithoutExtension(rel);
		using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
		{
			if (previous.Length != 2621592 || stream == null || stream.Length <= 228 || stream.Length > 12583140 || (stream.Length - 64 - 164) % 12 != 0)
			{
				throw new InvalidDataException("Invalid HD terrain resource: " + rel);
			}
			byte[] array = new byte[64];
			byte[] tile = new byte[11010212];
			ReadFull(stream, array, 0, 64);
			if (Sha(previous) != BitConverter.ToString(array, 0, 32).Replace("-", ""))
			{
				throw new InvalidDataException("Source HD terrain has changed: " + rel);
			}
			ReadFull(stream, tile, 0, 164);
			if (BitConverter.ToInt32(tile, 8) != 164 || BitConverter.ToInt32(tile, 12) != tile.Length || BitConverter.ToInt32(tile, 32) != 164 || BitConverter.ToInt32(tile, 36) != 11010048 || BitConverter.ToInt32(tile, 40) != 11010048 || BitConverter.ToInt32(tile, 76) != 4096 || BitConverter.ToInt32(tile, 80) != 4096 || tile[90] != 3 || BitConverter.ToInt32(tile, 116) != 0 || !Enumerable.Range(60, 16).All((int i) => tile[i] == previous[i]) || !Enumerable.Range(84, 6).All((int i) => tile[i] == previous[i]) || tile[91] != previous[91] || BitConverter.ToInt32(tile, 96) != BitConverter.ToInt32(previous, 96))
			{
				throw new InvalidDataException("Invalid HD terrain header: " + rel);
			}
			Buffer.BlockCopy(previous, 152, tile, 8388772, 2621440);
			ExpandMapMip(previous, 152, 512, tile, 164);
			int num = -1;
			byte[] array2 = new byte[4];
			while (stream.Position < stream.Length)
			{
				ReadFull(stream, array2, 0, array2.Length);
				int num2 = BitConverter.ToInt32(array2, 0);
				int num3 = num2 % 1024;
				int num4 = num2 / 1024;
				if (num2 <= num || num2 >= 1048576 || num3 < 4 || num3 >= 1020 || num4 < 4 || num4 >= 1020)
				{
					throw new InvalidDataException("Invalid HD terrain index: " + rel);
				}
				ReadFull(stream, tile, 164 + 8 * num2, 8);
				num = num2;
			}
			string text = Sha(tile);
			using (MemoryStream s = new MemoryStream(tile))
			{
				if (text != hdOutputs[rel] || text != BitConverter.ToString(array, 32, 32).Replace("-", "") || Fp(s) != hdFingerprints[rel])
				{
					throw new InvalidDataException("Unexpected HD terrain output: " + rel);
				}
			}
			return tile;
		}
	}

	private static byte[] DetailTile(byte[] raw, Stream stream, string rel)
	{
		if (raw.Length != 524428)
		{
			throw new InvalidDataException("Source terrain has changed: " + rel);
		}
		if (stream == null || stream.Length <= 216 || stream.Length > 3932376 || (stream.Length - 64 - 152) % 12 != 0)
		{
			throw new InvalidDataException("Invalid detail resource: " + rel);
		}
		byte[] array = new byte[64];
		byte[] array2 = new byte[2621592];
		ReadFull(stream, array, 0, 64);
		if (Sha(raw) != BitConverter.ToString(array, 0, 32).Replace("-", ""))
		{
			throw new InvalidDataException("Source terrain has changed: " + rel);
		}
		ReadFull(stream, array2, 0, 152);
		if (BitConverter.ToInt32(array2, 8) != 152 || BitConverter.ToInt32(array2, 12) != array2.Length || BitConverter.ToInt32(array2, 76) != 2048 || BitConverter.ToInt32(array2, 80) != 2048 || array2[90] != 2)
		{
			throw new InvalidDataException("Invalid terrain header: " + rel);
		}
		Buffer.BlockCopy(raw, 140, array2, 2097304, 524288);
		ExpandMapMip(raw, 140, 256, array2, 152);
		int num = -1;
		byte[] array3 = new byte[4];
		while (stream.Position < stream.Length)
		{
			ReadFull(stream, array3, 0, 4);
			int num2 = BitConverter.ToInt32(array3, 0);
			int num3 = ((num2 >= 262144) ? 256 : 512);
			int num4 = ((num2 >= 262144) ? (num2 - 262144) : num2);
			if (num2 <= num || num2 >= 327680 || ((num4 % num3 == 0 || num4 % num3 == num3 - 1 || num4 / num3 == 0 || num4 / num3 == num3 - 1) && !PortSeam(rel, num2)))
			{
				throw new InvalidDataException("Invalid detail index: " + rel);
			}
			ReadFull(stream, array2, 152 + 8 * num2, 8);
			num = num2;
		}
		if (Sha(array2) != BitConverter.ToString(array, 32, 32).Replace("-", ""))
		{
			throw new InvalidDataException("Terrain verification failed: " + rel);
		}
		array2 = Darken(array2, rel, 152);
		Dictionary<string, string> dictionary = ((ActiveStyle == "mixed") ? mixedDetails : industrialDetails);
		Dictionary<string, string> dictionary2 = ((ActiveStyle == "mixed") ? mixedLandmarks : industrialLandmarks);
		using (MemoryStream s = new MemoryStream(array2))
		{
			if (Sha(array2) != dictionary[rel] || Fp(s) != dictionary2[rel])
			{
				throw new InvalidDataException("Unexpected map output: " + rel);
			}
			return array2;
		}
	}

	private static bool OwnMixedArt(string rel)
	{
		string value;
		if (ActiveStyle == "mixed" && mixedDetails.TryGetValue(rel, out value))
		{
			string value2;
			if (industrialDetails.TryGetValue(rel, out value2))
			{
				return !(value2 == value);
			}
			return true;
		}
		return false;
	}

	private static byte[] Landmark(string rel)
	{
		byte[] value;
		if (Prepared.TryGetValue(rel, out value))
		{
			return value;
		}
		byte[] array = ReadMapTile(rel);
		using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream((OwnMixedArt(rel) ? "landmark:mixed-" : "landmark:") + SeasonOf(rel) + "-" + System.IO.Path.GetFileNameWithoutExtension(rel)))
		{
			if (DetailHashes.ContainsKey(rel))
			{
				byte[] array2 = DetailTile(array, stream, rel);
				if (ActiveStyle == "industrialhd" && hdOutputs.ContainsKey(rel))
				{
					array2 = HighDetailTile(rel, array2);
				}
				return Prepared[rel] = array2;
			}
			if (stream == null || stream.Length <= 64 || stream.Length > 655424 || (stream.Length - 64) % 10 != 0)
			{
				throw new InvalidDataException("Bad landmark resource: " + rel);
			}
			byte[] array4 = new byte[64];
			ReadFull(stream, array4, 0, array4.Length);
			if (array.Length != 524428 || Sha(array) != BitConverter.ToString(array4, 0, 32).Replace("-", ""))
			{
				throw new InvalidDataException("Landmark source changed: " + rel);
			}
			int num = -1;
			while (stream.Position < stream.Length)
			{
				int num2 = stream.ReadByte() | (stream.ReadByte() << 8);
				int num3 = num2 & 0xFF;
				int num4 = num2 >> 8;
				if (num2 <= num || num3 == 0 || num3 == 255 || num4 == 0 || num4 == 255)
				{
					throw new InvalidDataException("Bad landmark index: " + rel);
				}
				ReadFull(stream, array, 140 + num2 * 8, 8);
				num = num2;
			}
			if (Sha(array) != BitConverter.ToString(array4, 32, 32).Replace("-", ""))
			{
				throw new InvalidDataException("Landmark data failed verification: " + rel);
			}
		}
		byte[] array5 = Darken(array, rel);
		if (Sha(array5) != LandmarkHashes[rel])
		{
			throw new InvalidDataException("Unexpected map output: " + rel);
		}
		return Prepared[rel] = array5;
	}

	private static byte[] GenTile(string rel)
	{
		return Darken(ReadMapTile(rel), rel);
	}

	private static byte[] ReadMapTile(string rel)
	{
		string season = SeasonOf(rel);
		string text = SeasonZip(season);
		if (!File.Exists(text))
		{
			throw new Exception("The game's map files weren't found: " + text);
		}
		using (ZipArchive zipArchive = ZipFile.OpenRead(text))
		{
			ZipArchiveEntry entry = zipArchive.GetEntry(System.IO.Path.GetFileName(rel));
			if (entry == null)
			{
				throw new InvalidDataException("Map tile missing in the game files: " + rel);
			}
			using (Stream stream = entry.Open())
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					stream.CopyTo(memoryStream);
					return memoryStream.ToArray();
				}
			}
		}
	}

	private static string GenFp(string rel)
	{
		string text = SeasonOf(rel);
		string text2 = ZipStamp(SeasonZip(text));
		if (text2 == null)
		{
			return "no-game-tiles";
		}
		string value;
		if (State.TryGetValue("gen|src|" + text, out value) && value == text2 && State.TryGetValue("gen|" + rel, out value))
		{
			return value;
		}
		using (ZipArchive zipArchive = ZipFile.OpenRead(SeasonZip(text)))
		{
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				using (Stream stream = entry.Open())
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						stream.CopyTo(memoryStream);
						string value2;
						try
						{
							value2 = Sha(Darken(memoryStream.ToArray(), entry.Name));
						}
						catch (InvalidDataException)
						{
							value2 = "no-game-tiles";
						}
						State["gen|mediapc/UI/Textures/Data_Bound/Map_Brio_" + text + "/" + entry.Name] = value2;
					}
				}
			}
		}
		State["gen|src|" + text] = text2;
		if (!State.TryGetValue("gen|" + rel, out value))
		{
			return "no-game-tiles";
		}
		return value;
	}

	private static byte[] Darken(byte[] raw, string name, int H = 140)
	{
		if (H != 140 && H != 152)
		{
			throw new InvalidDataException("Unsupported map header.");
		}
		if (raw.Length < H || raw[0] != 98 || raw[1] != 117 || raw[2] != 114 || raw[3] != 71 || (raw.Length - H) % 8 != 0)
		{
			throw new InvalidDataException("Not a plain map tile: " + name);
		}
		byte[] array = (byte[])raw.Clone();
		for (int i = H; i < array.Length; i += 8)
		{
			int num = array[i] | (array[i + 1] << 8);
			int num2 = array[i + 2] | (array[i + 3] << 8);
			bool flag = num > num2;
			int num3 = Scale565(num);
			int num4 = Scale565(num2);
			if (flag && num3 <= num4)
			{
				if (num3 < 65535)
				{
					num3 = num4 + 1;
				}
				else
				{
					num4 = num3 - 1;
				}
			}
			else if (!flag && num3 > num4)
			{
				num3 = num4;
			}
			array[i] = (byte)num3;
			array[i + 1] = (byte)(num3 >> 8);
			array[i + 2] = (byte)num4;
			array[i + 3] = (byte)(num4 >> 8);
		}
		return array;
	}

	private static int Scale565(int c)
	{
		int num = (int)Math.Round((double)((c >> 11) & 0x1F) * 0.6, MidpointRounding.ToEven);
		int num2 = (int)Math.Round((double)((c >> 5) & 0x3F) * 0.6, MidpointRounding.ToEven);
		int num3 = (int)Math.Round((double)(c & 0x1F) * 0.6, MidpointRounding.ToEven);
		return (num << 11) | (num2 << 5) | num3;
	}

	private static byte[] PartBytes(string part, string rel)
	{
		if (part == CarId)
		{
			byte[] extra = ((rel == CarSettings) ? CarSettingsBytes() : TireBytes(rel));
			if (extra == null)
			{
				throw new IOException("The game's car settings don't match this VHO build.");
			}
			return extra;
		}
		if (part == "splash" && SplashArt.ContainsKey(rel))
		{
			return SplashArt[rel];
		}
		object obj;
		switch (part)
		{
		case "videoload":
			return OwnLoading(true);
		case "vibunny":
			if (SpinnerPaths.Contains(rel))
			{
				obj = SpinnerArt;
				break;
			}
			goto default;
		default:
			obj = null;
			break;
		case "hud":
			obj = PictureBytes(rel);
			break;
		}
		byte[] array = (byte[])obj;
		if (array != null)
		{
			return array;
		}
		if (part == "hud" && rel == "mediapc/UI/Scenes/Anthem/Loading.xaml")
		{
			return OwnLoading(false);
		}
		return Fade(part, rel, EditHud(part, rel, ScreenFix(rel, StockPart(part, rel))));
	}

	private static double Band(double aspect, double k)
	{
		return (1080.0 * Math.Max(aspect, 1.7777777777777777) / k - 1920.0) / 2.0;
	}

	private static double VBand(double aspect, double k)
	{
		return (1920.0 / Math.Min(aspect, 1.7777777777777777) / k - 1080.0) / 2.0;
	}

	private static double MonitorAspect()
	{
		double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
		double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
		if (!(primaryScreenHeight > 0.0) || !(primaryScreenWidth > 0.0))
		{
			return 1.7777777777777777;
		}
		return Math.Max(1.25, Math.Min(4.0, primaryScreenWidth / primaryScreenHeight));
	}

	private static double ScreenAspect()
	{
		if (AspectOverride.HasValue)
		{
			return AspectOverride.Value;
		}
		return MonitorAspect();
	}

	private static int UiScale()
	{
		return UiOverride ?? 66;
	}

	private static byte[] ScreenFix(string rel, byte[] b)
	{
		double aspect = ScreenAspect();
		double num = (double)UiScale() / 100.0;
		double hold = 0.66 / num * 1.0;
		double num2 = Band(2.4, 0.66) - Band(aspect, 0.66);
		CultureInfo inv = CultureInfo.InvariantCulture;
		List<Tuple<string, string, int>> list = new List<Tuple<string, string, int>>();
		Func<double, string> func = (double v) => Math.Round(v, 1).ToString(inv);
		Func<double, string> F = (double v) => Math.Round(v, 4).ToString(inv);
		if (rel.EndsWith("/Shared_LoadingScreens.xaml"))
		{
			list.Add(Tuple.Create("Value=\"24.001,24.001,0,0\"", "Value=\"" + func(24.0 - Band(aspect, num)) + "," + func(24.0 - VBand(aspect, num)) + ",0,0\"", 1));
		}
		if ((rel == "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml" || rel == "mediapc/UI/Scenes/Anthem/A_TuningOptions.xaml" || rel.EndsWith("/A_DestinationMenu.xaml") || rel.EndsWith("/A_Upgrades.xaml") || rel.EndsWith("/A_GarageMenu.xaml") || rel.EndsWith("/A_OnlinePlayerList.xaml") || (rel.EndsWith(".xaml") && Encoding.UTF8.GetString(b).Contains("x:Name=\"VHO_MenuFrame\""))) && Math.Abs(hold - 1.0) > 1E-09)
		{
			string text = Encoding.UTF8.GetString(b);
			if (text.Contains("x:Name=\"VML_PauseCar\""))
			{
				int num3 = text.IndexOf('>', Anchor(text, "x:Name=\"VML_PauseCar\""));
				string text2 = text.Substring(0, num3).Replace("Margin=\"0,8,8,0\" ClipToBounds=\"True\" UseLayoutRounding=\"True\"", "Margin=\"0," + F(8.0 * hold) + "," + F(8.0 * hold) + ",0\" ClipToBounds=\"True\" UseLayoutRounding=\"True\"");
				b = Encoding.UTF8.GetBytes(text2 + " RenderTransformOrigin=\"1,0\"><Grid.RenderTransform><ScaleTransform ScaleX=\"" + F(hold) + "\" ScaleY=\"" + F(hold) + "\"/></Grid.RenderTransform>" + text.Substring(num3 + 1));
			}
		}
		if (rel == "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml" && ShadeOn)
		{
			b = Encoding.UTF8.GetBytes(ShadePause(Encoding.UTF8.GetString(b)));
		}
		if (rel == "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml" && Encoding.UTF8.GetString(b).Contains("VML_PauseCommands"))
		{
			double num4 = 1920.0 + 2.0 * Band(aspect, num);
			double num5 = num4 - 1080.0;
			string text3 = F(Math.Min(1.0, num5 / 1660.0));
			bool flag = num5 < 1690.0;
			bool flag2 = Encoding.UTF8.GetString(b).Contains("VML left4");
			bool flag3 = Encoding.UTF8.GetString(b).Contains("VML_StripTitle");
			if (flag2)
			{
				text3 = "1";
			}
			if (flag3)
			{
				text3 = F(Math.Min(1.0, (num4 - 90.0) / 1660.0));
				flag = true;
			}
			string text4 = F(Math.Min(1.0, flag2 ? ((1080.0 + 2.0 * VBand(aspect, num) - (Encoding.UTF8.GetString(b).Contains("VML_StickyMap") ? (188.0 + 737.5 * hold) : 306.0)) / (double)(Encoding.UTF8.GetString(b).Contains("VML_StickyMap") ? 812 : 1207)) : ((flag ? (num4 - 100.0) : num5) / 2304.0)));
			if (flag2 && Encoding.UTF8.GetString(b).Contains("VML_StickyMap"))
			{
				list.Add(Tuple.Create("Margin=\"568,0,18,0\"", "Margin=\"" + F(19.0 + 549.0 * hold) + ",0,18,0\"", 1));
			}
			if (flag2 && Encoding.UTF8.GetString(b).Contains("VML_TreeOption"))
			{
				text3 = text4;
			}
			list.Add(Tuple.Create("ScaleX=\"1.00001\" ScaleY=\"1.00001\"", "ScaleX=\"" + text3 + "\" ScaleY=\"" + text3 + "\"", 1));
			list.Add(Tuple.Create("ScaleX=\"1.00002\" ScaleY=\"1.00002\"", "ScaleX=\"" + text4 + "\" ScaleY=\"" + text4 + "\"", 1));
			if (Encoding.UTF8.GetString(b).Contains("ScaleX=\"1.00006\""))
			{
				list.Add(Tuple.Create("ScaleX=\"1.00006\" ScaleY=\"1.00006\"", "ScaleX=\"" + F(hold) + "\" ScaleY=\"" + F(hold) + "\"", 1));
			}
			if (flag && !flag2 && !flag3)
			{
				list.Add(Tuple.Create("Margin=\"20,10,20,0\"", "Margin=\"20,94,20,0\"", 1));
			}
		}
		else if (rel.EndsWith("/A_Map.xaml") && Encoding.UTF8.GetString(b).Contains("VML_ProfileBar"))
		{
			double num6 = 1920.0 + 2.0 * Band(aspect, num) - 1170.0;
			string text5 = F(Math.Min(1.0, num6 / 1880.0));
			list.Add(Tuple.Create("ScaleX=\"1.00005\" ScaleY=\"1.00005\"", "ScaleX=\"" + text5 + "\" ScaleY=\"" + text5 + "\"", 1));
		}
		else if (rel.EndsWith("/A_LiveryLayerSelect.xaml") || rel.EndsWith("/A_LiveryVinylSelect.xaml") || rel.EndsWith("/A_LoadSaveLivery.xaml"))
		{
			int num7 = (int)Math.Floor(1920.0 + 2.0 * Band(aspect, num));
			int num8 = (int)Math.Floor(1080.0 + 2.0 * VBand(aspect, num));
			list.Add(Tuple.Create("Width=\"1920\" Height=\"1080\" Padding=", "Width=\"" + num7 + "\" Height=\"" + num8 + "\" Padding=", 1));
			if (rel.EndsWith("/A_LoadSaveLivery.xaml"))
			{
				int num9 = ((num8 >= 1280) ? 3 : 2);
				int num10 = Math.Min(448, (num8 - 300) / num9);
				int num11 = num10 * num9;
				list.Add(Tuple.Create("Height=\"756\" ItemWidth=\"332\" ItemHeight=\"252\"", "Height=\"" + num11 + "\" ItemWidth=\"" + num10 + "\" ItemHeight=\"" + num10 + "\"", 1));
				list.Add(Tuple.Create("Height=\"748\"", "Height=\"" + (num11 - 8) + "\"", 1));
			}
			else
			{
				bool flag4 = rel.EndsWith("/A_LiveryLayerSelect.xaml");
				string text6 = (flag4 ? "1.00003" : "1.00004");
				double arg = (flag4 ? Math.Min(1.55, Math.Min((double)(num7 - 80) / 1500.0, (double)(num8 - 122) / 970.0)) : Math.Min(1.48, Math.Min((double)(num7 - 60) / 1660.0, (double)(num8 - 114) / 1010.0)));
				list.Add(Tuple.Create("ScaleX=\"" + text6 + "\" ScaleY=\"" + text6 + "\"", "ScaleX=\"" + F(arg) + "\" ScaleY=\"" + F(arg) + "\"", 1));
			}
		}
		else if ((rel.EndsWith("/A_SelectUpgradeArea.xaml") || rel.EndsWith("/A_SelectUpgradePart.xaml")) && Encoding.UTF8.GetString(b).Contains("ItemHeight=\"112\""))
		{
			bool flag5 = rel.EndsWith("/A_SelectUpgradeArea.xaml");
			double num12 = Math.Floor(Band(aspect, num));
			double num13 = Math.Floor(VBand(aspect, num));
			string text7 = func(56.0 - num12);
			double num14 = 18.0 * Math.Floor(Math.Min(1800.0, 1808.0 + 2.0 * num12) / 18.0);
			list.Add(Tuple.Create("Margin=\"56,154,56,0\" Height=\"856\"", "Margin=\"" + text7 + "," + func(154.0 - num13) + "," + text7 + ",0\" Height=\"" + func(Math.Min(1040.0, 816.0 + 2.0 * num13)) + "\"", 1));
			list.Add(Tuple.Create("Width=\"1800\"", "Width=\"" + func(num14) + "\"", 2));
			list.Add(Tuple.Create("ItemWidth=\"" + (flag5 ? "300" : "200") + "\" ItemHeight=\"112\"", "ItemWidth=\"" + func(num14 / (double)(flag5 ? 6 : 9)) + "\" ItemHeight=\"112\"", 1));
		}
		else if ((rel.EndsWith("/A_SelectUpgradeArea.xaml") || rel.EndsWith("/A_SelectUpgradePart.xaml")) && !Encoding.UTF8.GetString(b).Contains("VML_UpgradeColumn"))
		{
			bool flag6 = rel.EndsWith("/A_SelectUpgradeArea.xaml");
			double num15 = Math.Floor(Band(aspect, num));
			double num16 = Math.Floor(VBand(aspect, num));
			string text8 = func(56.0 - num15);
			double arg2 = Math.Min(1040.0, 856.0 + 2.0 * num16);
			double num17 = Math.Min(256.0, 180.0 + num16);
			double num18 = 18.0 * Math.Floor(Math.Min(3402.0, 1808.0 + 2.0 * num15) / 18.0);
			double num19 = num18 / (double)(flag6 ? 6 : 9);
			double num20 = Math.Min(num17 - 48.0, flag6 ? Math.Min(num19 - 172.0, 188.0) : 200.0);
			list.Add(Tuple.Create("Margin=\"56,0,56,116\" Height=\"856\"", "Margin=\"" + text8 + ",0," + text8 + "," + func(116.0 - num16) + "\" Height=\"" + func(arg2) + "\"", 1));
			list.Add(Tuple.Create("Width=\"1800\"", "Width=\"" + func(num18) + "\"", 2));
			list.Add(Tuple.Create("Height=\"180\" ItemWidth=\"" + (flag6 ? "300" : "200") + "\" ItemHeight=\"180\"", "Height=\"" + func(num17) + "\" ItemWidth=\"" + func(num19) + "\" ItemHeight=\"" + func(num17) + "\"", 1));
			string text9 = (flag6 ? "128" : "132");
			list.Add(Tuple.Create("Width=\"" + text9 + "\" Height=\"" + text9 + "\"", "Width=\"" + func(num20) + "\" Height=\"" + func(num20) + "\"", 1));
			if (flag6)
			{
				list.Add(Tuple.Create("Margin=\"144,40,14,40\"", "Margin=\"" + func(num20 + 16.0) + ",40,14,40\"", 1));
				list.Add(Tuple.Create("CapHeight=\"17\" Color=\"#FFF7FAFF\"", "CapHeight=\"" + func((num19 >= 420.0) ? 21 : 17) + "\" Color=\"#FFF7FAFF\"", 1));
			}
		}
		else if (rel == "mediapc/UI/Scenes/Anthem/A_TuningOptions.xaml" && Encoding.UTF8.GetString(b).Contains("VML_ActionsRail"))
		{
			double num21 = Math.Floor(Band(aspect, num));
			double num22 = Math.Floor(VBand(aspect, num));
			list.Add(Tuple.Create("Margin=\"22,168,20,24\"", "Margin=\"" + func(22.0 - num21) + "," + func(168.0 - num22) + "," + func(10.0 - num21) + "," + func(24.0 - num22) + "\"", 1));
			double num23 = 1080.0 + 2.0 * num22 - 168.0 - 24.0 - 68.0;
			double num24 = Math.Min(1.0, Math.Min((1920.0 + 2.0 * num21 - 32.0) / 2277.0, num23 / 808.0));
			string text10 = Num(Math.Floor(num24 * 100000.0) / 100000.0);
			list.Add(Tuple.Create("ScaleX=\"1.00006\" ScaleY=\"1.00006\"", "ScaleX=\"" + text10 + "\" ScaleY=\"" + text10 + "\"", 1));
			double num25 = num23 / num24 - 56.0;
			if (num25 >= 1248.0)
			{
				list.Add(Tuple.Create("Margin=\"1460,0,0,0\"", "Margin=\"0,764,0,0\"", 1));
				list.Add(Tuple.Create("<DockPanel Height=\"752\"", "<DockPanel Height=\"" + func(Math.Min(752.0, num25 - 764.0)) + "\"", 1));
			}
		}
		else if (rel.EndsWith("/A_CarSelect.xaml"))
		{
			double num26 = Band(aspect, num);
			double num27 = VBand(aspect, num);
			double num28 = 361.0;
			double num29 = 1080.0 + 2.0 * num27 - 51.0 - 56.25;
			double num30 = Math.Floor(Math.Min(1.6, (num29 - num28) / 801.5999999999999) * 1000.0) / 1000.0;
			double num31 = Math.Floor(Math.Min(1.28, (num29 - num28) / 748.0) * 1000.0) / 1000.0;
			double num32 = 22.0 + 284.0 * num31 + 14.0 - 116.0 - num26;
			double num33 = -94.0 - num26;
			list.Add(Tuple.Create("TranslateTransform X=\"-1019.6\"", "TranslateTransform X=\"" + func(0.0 - (num26 + 54.0)) + "\"", 2));
			list.Add(Tuple.Create("ScaleTransform ScaleX=\"1.28\" ScaleY=\"1.28\"", "ScaleTransform ScaleX=\"" + F(num31) + "\" ScaleY=\"" + F(num31) + "\"", 1));
			list.Add(Tuple.Create("Margin=\"0,208,0,0\">", "Margin=\"0," + F(208.0 - num27) + ",0," + F(0.0 - num27) + "\">", 1));
			list.Add(Tuple.Create("Margin=\"202,0,-94,0\"", "Margin=\"" + F(num32) + ",0," + F(num33) + ",0\"", 1));
			list.Add(Tuple.Create("Margin=\"-202,0,94,0\"", "Margin=\"" + F(0.0 - num32) + ",0," + F(0.0 - num33) + ",0\"", 1));
			double num34 = 188.0 + 2.0 * num26;
			list.Add(Tuple.Create("ItemWidth=\"190\" Padding=\"190,0,0,0\"", "ItemWidth=\"" + func(250.0) + "\" Padding=\"" + func((1688.0 + num34 - 250.0) / 2.0) + ",0,0,0\"", 1));
			list.Add(Tuple.Create("Width=\"1688\" Margin=\"0,0,0,0\" Tag=\"vml-tabs-wide\"", "Width=\"" + func(1688.0 + num34) + "\" MaxWidth=\"" + func(1688.0 + num34) + "\" Margin=\"0,0," + func(0.0 - num34) + ",0\" Tag=\"vml-tabs-wide\"", 1));
			double num35 = 544.0 * Math.Max(0.0, Band(aspect, num) - Band(1.7777777777777777, num)) / (Band(2.4, 0.66) - Band(1.7777777777777777, 0.66));
			double num36 = Math.Round(379.25 * num30);
			double num37 = Math.Round(267.2 * num30);
			double arg3 = (num36 - 332.0 * num30) / 2.0;
			double arg4 = (num37 - 214.0 * num30) / 2.0;
			double arg5 = (num29 - num28 - 3.0 * num37) / 2.0;
			double arg6 = 0.0 - (188.5 + Band(aspect, num) / 2.0) + num35;
			list.Add(Tuple.Create("TranslateTransform X=\"-690.3\"", "TranslateTransform X=\"" + func(arg6) + "\" Y=\"" + F(arg5) + "\"", 1));
			list.Add(Tuple.Create("ItemWidth=\"418\"", "ItemWidth=\"" + F(num36) + "\"", 1));
			list.Add(Tuple.Create("ItemHeight=\"270\"", "ItemHeight=\"" + F(num37) + "\"", 1));
			list.Add(Tuple.Create("Height=\"810\"", "Height=\"" + F(3.0 * num37) + "\"", 1));
			list.Add(Tuple.Create("<ScaleTransform ScaleX=\"1.26\" ScaleY=\"1.26\" />", "<ScaleTransform ScaleX=\"" + F(num30) + "\" ScaleY=\"" + F(num30) + "\" />", 1));
			list.Add(Tuple.Create("<Style TargetType=\"ListBoxItem\" BasedOn=\"{StaticResource H_Style_FullScreenCarousel_ContainerStyle}\">", "<Style TargetType=\"ListBoxItem\" BasedOn=\"{StaticResource H_Style_FullScreenCarousel_ContainerStyle}\"><Setter Property=\"Margin\" Value=\"" + F(arg3) + "," + F(arg4) + "," + F(arg3) + "," + F(arg4) + "\"/>", 1));
			string text11 = F(arg3) + "," + F(arg4) + "," + F(arg3) + "," + F(arg4);
			list.Add(Tuple.Create("<local:WrapListBox.ItemTemplate>", "<local:WrapListBox.EmptyItemStyle><Style TargetType=\"Control\" BasedOn=\"{StaticResource H_Style_FullScreenCarousel_EmptyItemStyle}\"><Setter Property=\"Margin\" Value=\"" + text11 + "\"/></Style></local:WrapListBox.EmptyItemStyle><local:WrapListBox.ItemTemplate>", 1));
		}
		else if (rel.EndsWith("/A_Telemetry.xaml"))
		{
			list.Add(Tuple.Create("TranslateTransform X=\"-984.5\" Y=\"296.6\"", "TranslateTransform X=\"" + func(-984.5 + num2) + "\" Y=\"" + func(296.6 + VBand(aspect, 0.66) - VBand(2.4, 0.66)) + "\"", 1));
		}
		else if (rel.EndsWith("/HUDAnnaControl.xaml"))
		{
			list.Add(Tuple.Create("TranslateTransform X=\"987.063388\" Y=\"-650.455413\"", "TranslateTransform X=\"" + Math.Round(987.063388 - num2 / 1.375, 3).ToString(inv) + "\" Y=\"-650.455413\"", -1));
		}
		else if (rel.EndsWith("/A_NotificationLayer.xaml") && Math.Abs(hold - 1.0) > 1E-09)
		{
			string text12 = Encoding.UTF8.GetString(b);
			string[][] array = new string[2][]
			{
				new string[3] { "259.5", "284", "649.863636" },
				new string[3] { "420", "240", "649.864" }
			};
			foreach (string[] array2 in array)
			{
				string text13 = "Width=\"" + array2[0] + "\" Height=\"79\" Margin=\"" + array2[1] + ",0,0," + array2[2] + "\">";
				if (text12.Contains(text13))
				{
					double num39 = double.Parse(array2[1], inv);
					double num40 = double.Parse(array2[2], inv);
					list.Add(Tuple.Create(text13, "Width=\"" + array2[0] + "\" Height=\"79\" Margin=\"" + F(num39 * hold) + ",0,0," + F(num40 * hold) + "\" RenderTransformOrigin=\"0,1\"><Grid.RenderTransform><ScaleTransform ScaleX=\"" + F(hold) + "\" ScaleY=\"" + F(hold) + "\"/></Grid.RenderTransform>", 1));
					break;
				}
			}
			string[] array3 = new string[2] { "42.954545", "169.772727" };
			foreach (string text14 in array3)
			{
				string text15 = "Width=\"398.863636\" Height=\"153.409091\" Margin=\"0," + text14 + ",8.181818,0\">";
				if (text12.Contains(text15))
				{
					list.Add(Tuple.Create(text15, "Width=\"398.863636\" Height=\"153.409091\" Margin=\"0," + F(double.Parse(text14, inv) * hold) + "," + F(8.181818 * hold) + ",0\" RenderTransformOrigin=\"1,0\"><Grid.RenderTransform><ScaleTransform ScaleX=\"" + F(hold) + "\" ScaleY=\"" + F(hold) + "\"/></Grid.RenderTransform>", 1));
				}
			}
			if (text12.Contains("MaxWidth=\"101\" MaxHeight=\"17\""))
			{
				list.Add(Tuple.Create("MaxWidth=\"101\" MaxHeight=\"17\"", "MaxWidth=\"" + F(101.0 * hold) + "\" MaxHeight=\"" + F(17.0 * hold) + "\"", 1));
				list.Add(Tuple.Create("Margin=\"0,0,3.068182,5\"", "Margin=\"0,0," + F(3.068182 * hold) + "," + F(5.0 * hold) + "\"", 1));
				list.Add(Tuple.Create("CapHeight=\"15.6\" Opacity=\"0.88\"", "CapHeight=\"" + F(15.6 * hold) + "\" Opacity=\"0.88\"", 1));
			}
			if (text12.Contains("x:Name=\"VML_Notice\""))
			{
				list.Add(Tuple.Create("<Grid x:Name=\"VML_PopupSlot\" Width=\"398.863636\">", "<Grid x:Name=\"VML_PopupSlot\" Width=\"398.863636\"><Grid.RenderTransform><ScaleTransform ScaleX=\"" + F(hold) + "\" ScaleY=\"" + F(hold) + "\"/></Grid.RenderTransform>", 1));
				list.Add(Tuple.Create("Value=\"0,474.545455,8.181818,0\"", "Value=\"0," + F(474.545455 * hold) + "," + F(8.181818 * hold) + ",0\"", 1));
				list.Add(Tuple.Create("Value=\"503.181818,67.5,0,0\"", "Value=\"" + F(503.181818 * hold) + "," + F(67.5 * hold) + ",0,0\"", 2));
				list.Add(Tuple.Create("Value=\"10.227273,0,0,845.09233\"", "Value=\"" + F(10.227273 * hold) + ",0,0," + F(845.09233 * hold) + "\"", 1));
			}
			if (list.Count == 0)
			{
				throw new Exception("Screen fix: unexpected file " + rel);
			}
		}
		if (rel.EndsWith("/HUDAnnaControl.xaml") && LayoutWidth >= 3500.0)
		{
			list.Add(Tuple.Create("Margin=\"150,-20\"", "Margin=\"0,-20\"", 1));
			list.Add(Tuple.Create("Margin=\"-150,20\"", "Margin=\"0,20\"", 1));
			list.Add(Tuple.Create("Canvas.Left=\"697\"", "Canvas.Left=\"847\"", 1));
		}
		if (rel.EndsWith("/A_Hud.xaml") && CardGrow < 1.0799)
		{
			list.Add(Tuple.Create("Margin=\"41.454545,0,-41.454545,0\" RenderTransformOrigin=\"1,0\"><Grid.RenderTransform><ScaleTransform ScaleX=\"1.08\" ScaleY=\"1.08\"/></Grid.RenderTransform><Grid x:Name=\"VML_DrivingCar\"", "Margin=\"" + F(38.383838 * CardGrow) + ",0,-" + F(38.383838 * CardGrow) + ",0\" RenderTransformOrigin=\"1,0\"><Grid.RenderTransform><ScaleTransform ScaleX=\"" + F(CardGrow) + "\" ScaleY=\"" + F(CardGrow) + "\"/></Grid.RenderTransform><Grid x:Name=\"VML_DrivingCar\"", 1));
		}
		bool flag7 = Math.Abs(hold - 1.0) > 1E-09 && (rel.EndsWith("/A_Hud.xaml") || rel.EndsWith("/A_Telemetry.xaml"));
		if (list.Count == 0 && !flag7)
		{
			return b;
		}
		string text16 = Encoding.UTF8.GetString(b);
		foreach (Tuple<string, string, int> item in list)
		{
			int num41 = (text16.Length - text16.Replace(item.Item1, "").Length) / item.Item1.Length;
			if ((item.Item3 < 0) ? (num41 < 1) : (num41 != item.Item3))
			{
				throw new Exception("Screen fix: unexpected file " + rel);
			}
			if (item.Item1 != item.Item2)
			{
				text16 = text16.Replace(item.Item1, item.Item2);
			}
		}
		if (flag7)
		{
			bool flag8 = rel.EndsWith("/A_Hud.xaml");
			if (flag8)
			{
				if (text16.Split(new string[1] { "<Grid x:Name=\"VML_RearArc\" " }, StringSplitOptions.None).Length != 2)
				{
					throw new Exception("Screen fix: unexpected file " + rel);
				}
				int num42 = text16.IndexOf('>', text16.IndexOf("<Grid x:Name=\"VML_RearArc\" ")) + 1;
				text16 = text16.Substring(0, text16.IndexOf("<Grid x:Name=\"VML_RearArc\" ")) + "<Grid x:Name=\"VML_RearArc\" RenderTransformOrigin=\"0.5,1\" " + text16.Substring(text16.IndexOf("<Grid x:Name=\"VML_RearArc\" ") + "<Grid x:Name=\"VML_RearArc\" ".Length, num42 - text16.IndexOf("<Grid x:Name=\"VML_RearArc\" ") - "<Grid x:Name=\"VML_RearArc\" ".Length) + "<Grid.RenderTransform><ScaleTransform ScaleY=\"1\" ScaleX=\"1\"/></Grid.RenderTransform>" + text16.Substring(num42);
			}
			Regex regex = new Regex("<ScaleTransform ScaleY=\"([\\d.]+)\" ScaleX=\"([\\d.]+)\"/>");
			int count = regex.Matches(text16).Count;
			if (count != ((!flag8) ? 1 : 6))
			{
				throw new Exception("Screen fix: unexpected file " + rel);
			}
			text16 = regex.Replace(text16, (Match m) => "<ScaleTransform ScaleY=\"" + F(double.Parse(m.Groups[1].Value, inv) * hold) + "\" ScaleX=\"" + F(double.Parse(m.Groups[2].Value, inv) * hold) + "\"/>");
			if (flag8)
			{
				Regex regex2 = new Regex("<(Grid|StackPanel) x:Name=\"VML_(CarSlot|StatusColumn|SecondaryFeed|DriftFeed)\"[^>]*Margin=\"0,([\\d.]+),([\\d.]+),0\">");
				text16 = regex2.Replace(text16, delegate(Match m)
				{
					string value = m.Groups[1].Value;
					return m.Value.Substring(0, m.Value.IndexOf("Margin=")) + "Margin=\"0," + F(double.Parse(m.Groups[3].Value, inv) * hold) + "," + F(double.Parse(m.Groups[4].Value, inv) * hold) + ",0\" RenderTransformOrigin=\"1,0\"><" + value + ".RenderTransform><ScaleTransform ScaleX=\"" + F(hold) + "\" ScaleY=\"" + F(hold) + "\"/></" + value + ".RenderTransform>";
				});
				Regex regex3 = new Regex("(Value=\")([\\d.]+)(\"/> <!-- vibeLiNK UI scale: radar hold -->)");
				if (regex3.Matches(text16).Count != 1)
				{
					throw new Exception("Screen fix: unexpected file " + rel);
				}
				if (!text16.Contains("VCCC_Converter_DriftRadarRight\" Scale=\"1\" Add=\"-904.010634\""))
				{
					throw new Exception("Unexpected radar layout in " + rel);
				}
				text16 = text16.Replace("VCCC_Converter_DriftRadarRight\" Scale=\"1\" Add=\"-904.010634\"", "VCCC_Converter_DriftRadarRight\" Scale=\"1\" Add=\"-904.010634\"".Replace("-904.010634", F(-904.010634 * hold)));
				text16 = regex3.Replace(text16, (Match m) => m.Groups[1].Value + F(double.Parse(m.Groups[2].Value, inv) * hold) + m.Groups[3].Value);
			}
		}
		return Encoding.UTF8.GetBytes(text16);
	}

	private static string Sha(byte[] b)
	{
		using (SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider())
		{
			return BitConverter.ToString(sHA256CryptoServiceProvider.ComputeHash(b)).Replace("-", "");
		}
	}

	private static string ShaFile(string p)
	{
		if (!File.Exists(p))
		{
			return null;
		}
		return Sha(File.ReadAllBytes(p));
	}

	private static string Target(string rel)
	{
		return System.IO.Path.Combine(Root, rel.Replace('/', System.IO.Path.DirectorySeparatorChar));
	}

	private static string FindGame()
	{
		string[] array = new string[2]
		{
			System.IO.Path.Combine(ExeDir, "VML-Lite.gamepath.txt"),
			SavedPathFile
		};
		foreach (string path in array)
		{
			try
			{
				string text = GameDir(File.ReadAllText(path));
				if (text != null)
				{
					return text;
				}
			}
			catch
			{
			}
		}
		List<string> list = new List<string>();
		DriveInfo[] drives = DriveInfo.GetDrives();
		foreach (DriveInfo driveInfo in drives)
		{
			try
			{
				if (driveInfo.DriveType == DriveType.Fixed && driveInfo.IsReady)
				{
					list.Add(driveInfo.RootDirectory.FullName);
				}
			}
			catch
			{
			}
		}
		return FindIn(list);
	}

	private static string FindIn(IEnumerable<string> roots)
	{
		foreach (string item in Candidates(roots.ToList()))
		{
			if (IsGame(item))
			{
				return item;
			}
		}
		return null;
	}

	private static IEnumerable<string> Candidates(List<string> roots)
	{
		foreach (string r in roots)
		{
			foreach (string lib in XboxLibraries(r))
			{
				foreach (string g in Dirs(lib))
				{
					yield return System.IO.Path.Combine(g, "Content");
				}
			}
			yield return System.IO.Path.Combine(r, "XBOX\\Forza Horizon 6\\Content");
			yield return System.IO.Path.Combine(r, "XboxGames\\Forza Horizon 6\\Content");
			yield return System.IO.Path.Combine(r, "Program Files (x86)\\Steam\\steamapps\\common\\Forza Horizon 6");
			yield return System.IO.Path.Combine(r, "SteamLibrary\\steamapps\\common\\Forza Horizon 6");
		}
		for (int depth = 1; depth <= 3; depth++)
		{
			foreach (string r2 in roots)
			{
				foreach (string g2 in Walk(r2, depth))
				{
					yield return System.IO.Path.Combine(g2, "Content");
					yield return g2;
				}
			}
		}
	}

	private static IEnumerable<string> Walk(string dir, int depth)
	{
		foreach (string sub in Dirs(dir))
		{
			string n = System.IO.Path.GetFileName(sub).ToLowerInvariant();
			if ((System.IO.Path.GetPathRoot(sub).TrimEnd('\\') == dir.TrimEnd('\\') && SkipTop.Contains(n)) || n == "windowsapps")
			{
				continue;
			}
			if (depth == 1)
			{
				if (n.Contains("forza") || n.Contains("6"))
				{
					yield return sub;
				}
				continue;
			}
			foreach (string item in Walk(sub, depth - 1))
			{
				yield return item;
			}
		}
	}

	private static IEnumerable<string> Dirs(string p)
	{
		try
		{
			return Directory.GetDirectories(p);
		}
		catch
		{
			return new string[0];
		}
	}

	private static IEnumerable<string> XboxLibraries(string root)
	{
		List<string> list = new List<string>();
		try
		{
			byte[] array = File.ReadAllBytes(System.IO.Path.Combine(root, ".GamingRoot"));
			if (array.Length > 8)
			{
				string text = Encoding.Unicode.GetString(array, 8, (array.Length - 8) & -2);
				char[] separator = new char[1];
				string[] array2 = text.Split(separator);
				foreach (string text2 in array2)
				{
					if (text2.Trim().Length > 0)
					{
						list.Add(System.IO.Path.Combine(root, text2.Trim().TrimStart('\\')));
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static string GameDir(string p)
	{
		if (string.IsNullOrWhiteSpace(p))
		{
			return null;
		}
		try
		{
			p = System.IO.Path.GetFullPath(p.Trim().Trim('"'));
			if (File.Exists(p))
			{
				p = System.IO.Path.GetDirectoryName(p);
			}
			for (string text = p; text != null; text = System.IO.Path.GetDirectoryName(text))
			{
				if (IsGame(text))
				{
					return text.TrimEnd('\\');
				}
				string text2 = System.IO.Path.Combine(text, "Content");
				if (IsGame(text2))
				{
					return text2;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static bool InWindowsApps(string p)
	{
		if (p != null)
		{
			return p.IndexOf("\\WindowsApps", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	private static bool IsGame(string p)
	{
		if (!string.IsNullOrEmpty(p) && !InWindowsApps(p))
		{
			return File.Exists(System.IO.Path.Combine(p, "forzahorizon6.exe"));
		}
		return false;
	}

	private static void SaveGamePath(string dir)
	{
		try
		{
			File.WriteAllText(System.IO.Path.Combine(ExeDir, "VML-Lite.gamepath.txt"), dir);
		}
		catch
		{
		}
		try
		{
			Directory.CreateDirectory(System.IO.Path.GetDirectoryName(SavedPathFile));
			File.WriteAllText(SavedPathFile, dir);
		}
		catch
		{
		}
	}

	private static bool GameRunning()
	{
		if (TestMode && File.Exists(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Root.TrimEnd('\\', '/')), ".vml-test-root")))
		{
			return false;
		}
		return Process.GetProcessesByName("forzahorizon6").Length > 0;
	}

	private static void LoadState()
	{
		recordStamp = null;
		resolvedDir = null;
		string[] array = (File.Exists(StateFile) ? File.ReadAllLines(StateFile) : null);
		if (array != null && OtherGame(array))
		{
			throw new IOException("This VHO folder already looks after another copy of the game: " + RecordValue(array, "cfg|root"));
		}
		if (array != null && !Whole(array))
		{
			string text = StateFile + ".damaged-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".txt";
			if (!File.Exists(text))
			{
				File.Move(StateFile, text);
			}
			array = null;
		}
		State.Clear();
		Lost = false;
		ReadSplashes();
		if (array == null)
		{
			State["cfg|machine"] = Pc;
			recordStamp = "";
			Lost = PointerFile != null && File.Exists(PointerFile) && LostFiles().Length > 0;
			return;
		}
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			int num = text2.IndexOf('\t');
			if (num > 0 && (!InOverrides(text2) || InPlace(text2)))
			{
				State[text2.Substring(0, num)] = text2.Substring(num + 1);
			}
		}
		string value;
		if (State.TryGetValue("cfg|machine", out value) && !string.Equals(value, Pc, StringComparison.OrdinalIgnoreCase) && !FromHere(DataDir, State.ContainsKey("cfg|install") ? State["cfg|install"] : null))
		{
			string text3 = "";
			int num2 = 2;
			while (File.Exists(StateFile + ".from-" + value + text3 + ".txt") || Directory.Exists(BackupDir + " from " + value + text3))
			{
				text3 = "-" + num2;
				num2++;
			}
			File.Move(StateFile, StateFile + ".from-" + value + text3 + ".txt");
			if (Directory.Exists(BackupDir))
			{
				Directory.Move(BackupDir, BackupDir + " from " + value + text3);
			}
			State.Clear();
		}
		State["cfg|machine"] = Pc;
		recordStamp = RecordStamp();
		Lost = PointerFile != null && File.Exists(PointerFile) && !State.Keys.Any(InPlace) && LostFiles().Length > 0;
		ReadSplashes();
	}

	private static void SaveState()
	{
		string dataDir = DataDir;
		string text = System.IO.Path.Combine(dataDir, "VML-Lite.state.txt");
		string text2 = text + "." + Guid.NewGuid().ToString("N") + ".tmp";
		if (State.Keys.Any(InPlace))
		{
			if (!State.ContainsKey("cfg|install"))
			{
				State["cfg|install"] = Guid.NewGuid().ToString("N").Substring(0, 16);
			}
			State["cfg|root"] = Root;
		}
		string[] array = State.Select((KeyValuePair<string, string> kv) => kv.Key + "\t" + kv.Value).ToArray();
		try
		{
			Directory.CreateDirectory(dataDir);
			File.WriteAllLines(text2, new string[1] { "# VHO install record 2" }.Concat(array).Concat(new string[1] { RecordEnd(array) }).ToArray());
			int num = 0;
			while (true)
			{
				try
				{
					if (File.Exists(text))
					{
						File.Replace(text2, text, null);
					}
					else
					{
						File.Move(text2, text);
					}
				}
				catch (IOException)
				{
					if (num == 10)
					{
						throw;
					}
					goto IL_0147;
				}
				catch (UnauthorizedAccessException)
				{
					if (num == 10)
					{
						throw;
					}
					goto IL_0147;
				}
				break;
				IL_0147:
				Thread.Sleep(100);
				num++;
			}
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
		recordStamp = RecordStamp();
		try
		{
			if (PointerFile == null || Lost)
			{
				return;
			}
			string text3 = PointerTarget();
			if (text3 != null && !SamePath(text3, dataDir) && !State.Keys.Any(InPlace) && HasInstall(text3))
			{
				return;
			}
			string directoryName = System.IO.Path.GetDirectoryName(PointerFile);
			if (State.Keys.Any((string k) => InPlace(k) && (InOverrides(k) || !k.EndsWith("|backup"))))
			{
				Directory.CreateDirectory(directoryName);
				File.WriteAllText(PointerFile, dataDir.TrimEnd('\\') + "\\id-" + State["cfg|install"] + "\\..");
			}
			else if (File.Exists(PointerFile))
			{
				File.Delete(PointerFile);
				if (Directory.Exists(directoryName) && !Directory.EnumerateFileSystemEntries(directoryName).Any())
				{
					Directory.Delete(directoryName);
				}
			}
		}
		catch
		{
		}
	}

	private static bool KnownCarMenuUpdate(string rel, string have)
	{
		if (rel != "mediapc/UI/Resources/Anthem/Shared_CarSelect.xaml" || have != "D0D9538292FF1326584D8ED091B70B644371118E2D0E968062988F4F7C886703")
		{
			return false;
		}
		string value;
		string value2;
		if (State.TryGetValue(rel, out value) && value == "354ADC2F0AC6AC513FAE3063B221A1257121608820AC2B92BAD8B7F264811F61" && State.TryGetValue(rel + "|backup", out value2))
		{
			return File.Exists(System.IO.Path.Combine(BackupDir, rel.Replace('/', System.IO.Path.DirectorySeparatorChar)));
		}
		return false;
	}

	private static byte[] LiftLoading(byte[] data)
	{
		byte[] bytes = LegacyLiftLoading(data);
		string input = Encoding.UTF8.GetString(bytes);
		input = Regex.Replace(input, "<ContentControl\\s+x:Name=\"A_Spinner(?:_ForIE)?\"[^>]*?/>", delegate(Match m)
		{
			string value = m.Value;
			value = Regex.Replace(value, "\\s+(HorizontalAlignment|VerticalAlignment|Margin)=\"[^\"]*\"", "");
			return value.Substring(0, value.Length - 2) + " HorizontalAlignment=\"Left\" VerticalAlignment=\"Top\" Margin=\"24,24,0,0\"/>";
		});
		input = input.Replace("<Color x:Key=\"A_Color_Loading_Bars\">#000000</Color>", "<Color x:Key=\"A_Color_Loading_Bars\">#FF000000</Color>");
		input = Regex.Replace(input, "<MediaElement\\b(?=[^>]*(?:x:Name=\"PART_Video\"|Source=\"game:/Media/UI/Videos/pgc3604_loading_5\\.bk2\"))[^>]*?/>", (Match m) => m.Value.Substring(0, m.Value.Length - 2) + "><MediaElement.OpacityMask><LinearGradientBrush StartPoint=\"0,0.5\" EndPoint=\"1,0.5\"><GradientStop Offset=\"0\" Color=\"#00FFFFFF\"/><GradientStop Offset=\"0.0015\" Color=\"#FFFFFFFF\"/><GradientStop Offset=\"0.9985\" Color=\"#FFFFFFFF\"/><GradientStop Offset=\"1\" Color=\"#00FFFFFF\"/></LinearGradientBrush></MediaElement.OpacityMask></MediaElement>");
		return Encoding.UTF8.GetBytes(input);
	}

	private static byte[] LegacyLiftLoading(byte[] data)
	{
		string text = Encoding.UTF8.GetString(data);
		int num = text.IndexOf("<ContentControl x:Name=\"A_Spinner_ForIE\"", StringComparison.Ordinal);
		if (num < 0 || text.Contains("VML screen corner"))
		{
			return data;
		}
		int num2 = text.IndexOf("/>", num, StringComparison.Ordinal);
		int num3 = text.LastIndexOf("</Grid>", StringComparison.Ordinal);
		if (num2 < num || num3 < num2)
		{
			return data;
		}
		string text2 = text.Substring(num, num2 - num);
		if (!text2.Contains("LoadingReason") || text2.Contains("Margin="))
		{
			return data;
		}
		string text3 = text2 + " HorizontalAlignment=\"Right\" VerticalAlignment=\"Bottom\" Margin=\"0,0,24,24\"/>";
		return Encoding.UTF8.GetBytes(text.Insert(num3, "<!-- VML screen corner -->" + text3 + "\r\n").Remove(num, num2 + 2 - num));
	}

	private static byte[] VideoScene(string part)
	{
		if (SavedLoading != null)
		{
			return SavedLoading;
		}
		string path = DiskPath(part.Substring(5), "mediapc/UI/Scenes/Anthem/Loading.xaml");
		if (!File.Exists(path))
		{
			return null;
		}
		return LiftLoading(File.ReadAllBytes(path));
	}

	private static bool LoadingVideoInstalled()
	{
		return Mods.First((Mod x) => x.Id == "loadvideo").Files.Any((string f) => f != "mediapc/UI/Scenes/Anthem/Loading.xaml" && State.ContainsKey(f));
	}

	private static string ShadePause(string t)
	{
		string text = (t.Contains("<FZMaterialGlassCapture/>") ? "<FZMaterialGlassCapture/>" : "<Control Style=\"{StaticResource A_Style_Control_ScreenBackground}\" />");
		int startIndex = Anchor(t, text) + text.Length;
		return t.Insert(startIndex, "<Border x:Name=\"VML_PauseVignette\" IsHitTestVisible=\"False\"><Border.Background>\r\n          <RadialGradientBrush Center=\"0.5,0.48\" GradientOrigin=\"0.5,0.48\" RadiusX=\"0.68\" RadiusY=\"0.68\">\r\n            <GradientStop Offset=\"0\" Color=\"#18050910\"/><GradientStop Offset=\"0.44\" Color=\"#37050910\"/>\r\n            <GradientStop Offset=\"0.8\" Color=\"#85050910\"/><GradientStop Offset=\"1\" Color=\"#B8050910\"/>\r\n          </RadialGradientBrush></Border.Background></Border>");
	}

	private static string ActivePause()
	{
		string text = FpFile(Target("mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml"));
		string value;
		if (text != null)
		{
			if (text == FpPart("pause4", "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml"))
			{
				return "pause4";
			}
			if (text == FpPart("left4", "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml"))
			{
				if (State.TryGetValue("cfg|pauseStyle", out value) && (value == "fly4" || value == "left4"))
				{
					return value;
				}
				if (!Mods.First((Mod x) => x.Id == "fly4").Files.Any((string f) => f.StartsWith("mediapc/Cinematics/", StringComparison.OrdinalIgnoreCase) && State.ContainsKey(f)))
				{
					return "left4";
				}
				return "fly4";
			}
			if (text == FpPart("mono", "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml"))
			{
				return "";
			}
		}
		if (!State.TryGetValue("cfg|pauseStyle", out value))
		{
			return "";
		}
		return value;
	}

	private static string PauseStatus(Mod m)
	{
		if (ActivePause() != m.Id)
		{
			return "OFF";
		}
		bool flag = false;
		foreach (string file in m.Files)
		{
			string text = FpFile(Target(file));
			if (!(text == FpMine(m, file)))
			{
				string value;
				if (text != null && (!State.TryGetValue(file, out value) || text != value))
				{
					return "CHANGED BY THE GAME";
				}
				flag = true;
			}
		}
		if (!flag)
		{
			return "INSTALLED";
		}
		return "UPDATE READY";
	}

	private static bool GarageSelectedOnDisk()
	{
		return Mods.First((Mod x) => x.Id == "afterhours").Files.Any((string f) => f != "mediapc/UI/Scenes/Anthem/A_TuningOptions.xaml" && State.ContainsKey(f));
	}

	private static string PackageOwner(string id)
	{
		switch (id)
		{
		case "pause4":
		case "fly4":
		case "afterhours":
			return "left4";
		case "quietboot":
		case "wheelspin":
		case "skipclips":
			return "huda";
		default:
			return id;
		}
	}

	private static bool VisibleOption(Mod m)
	{
		if (Listed(m))
		{
			return PackageOwner(m.Id) == m.Id;
		}
		return false;
	}

	private static List<string> Packages(IEnumerable<string> choices)
	{
		HashSet<string> ids = new HashSet<string>(choices.Select(PackageOwner));
		string text = ids.Where((string k) => k == "both" || k == "tails" || k == "interiors").SingleOrDefault();
		if (text != null)
		{
			ids.RemoveWhere((string id) => id != "corvettelcd" && Vehicles.ContainsKey(id));
			foreach (Vehicle value in Vehicles.Values)
			{
				if (InGroup(value, text))
				{
					ids.Add(value.Id);
				}
			}
		}
		return (from m in Mods
			where m.Id != "pause4" && m.Id != "fly4" && ids.Contains(PackageOwner(m.Id))
			select m.Id).ToList();
	}

	private static bool Listed(Mod m)
	{
		if (m.Id == "shade" || m.Id == CarId)
		{
			return false;
		}
		if (m.RestoreOnly)
		{
			return m.Files.Any((string file) => file != "mediapc/UI/Scenes/Anthem/A_Splash.xaml" && file != "mediapc/UI/Scenes/Anthem/Loading.xaml" && State.ContainsKey(file));
		}
		return true;
	}

	private static string SceneOwner(string rel)
	{
		if (rel == "mediapc/UI/Scenes/Anthem/A_TuningOptions.xaml" && (GarageSelectedOnDisk() || FpFile(Target(rel)) == FpPart("afterhours", rel)))
		{
			return "afterhours";
		}
		if (rel == "mediapc/UI/Scenes/Anthem/Loading.xaml" && LoadingVideoInstalled())
		{
			return "loadvideo";
		}
		if (TreeScenes.Contains(rel) && FpFile(Target(rel)) == FpPart("left4", rel))
		{
			return "left4";
		}
		if (rel == "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml")
		{
			return ActivePause();
		}
		return "";
	}

	private static string Status(Mod m)
	{
		try
		{
			return StatusOf(m);
		}
		catch (Exception e)
		{
			if (!Busy(e))
			{
				throw;
			}
			return "CHECK FILES";
		}
	}

	private static string StatusOf(Mod m)
	{
		if (Root == null)
		{
			return "GAME NOT FOUND";
		}
		if (m.Id == "shade")
		{
			if (!ShadeOn)
			{
				return "OFF";
			}
			string current = FpFile(Target("mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml"));
			if (current == null)
			{
				return "UPDATE READY";
			}
			if (State.ContainsKey("mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml") && State["mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml"] != current)
			{
				return "CHANGED BY THE GAME";
			}
			if (!new string[4] { "shade", "mono", "left4", "pause4" }.Any((string part) => FpPart(part, "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml") == current))
			{
				return "UPDATE READY";
			}
			return "INSTALLED";
		}
		if (m.RestoreOnly)
		{
			if (!Listed(m))
			{
				return "OFF";
			}
			if (!m.Files.All((string f) => State.ContainsKey(f) && FpFile(Target(f)) == State[f]))
			{
				return "CHECK PACK";
			}
			if (m.Id == "loadvideo" && Sha(LiftLoading(File.ReadAllBytes(Target("mediapc/UI/Scenes/Anthem/Loading.xaml")))) != State["mediapc/UI/Scenes/Anthem/Loading.xaml"])
			{
				return "UPDATE READY";
			}
			return "INSTALLED";
		}
		if (m.Excl == "pause")
		{
			return PauseStatus(m);
		}
		if (m.Id == CarId)
		{
			return (!CarExtras.Any(State.ContainsKey)) ? "OFF" : (ExtrasPending() ? "UPDATE READY" : "INSTALLED");
		}
		if (m.IsVehicle)
		{
			return VehicleStatus(Vehicles[m.Id]);
		}
		if (m.Id == "splash" && Splash.Any((string r) => State.ContainsKey(SplashKey(r)) && !SplashArt.ContainsKey(r)))
		{
			return "CHECK IMAGE";
		}
		int count = Mods.IndexOf(m);
		foreach (Mod p in Mods.Where((Mod n) => n != m && m.Excl != null && n.Excl == m.Excl))
		{
			if (p.Files.Any((string text3) => text3 != "mediapc/UI/MapProfiles/MapProfileBrioHud.xml" && !LandmarkHashes.ContainsKey(text3) && text3 != "mediapc/UI/MapProfiles/MapIncludes/MapIncludeHudRoads.xml" && (!m.Files.Contains(text3) || FpMine(m, text3) != FpMine(p, text3)) && FpFile(Target(text3)) == FpMine(p, text3)))
			{
				return "OFF";
			}
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = m.Files.Count;
		string value;
		HashSet<string> hashSet = new HashSet<string>(State.TryGetValue("cfg|redrawn", out value) ? (from r in value.Split(',')
			select "mediapc/UI/Textures/Data_Bound/Map_Brio_" + r) : new string[0], StringComparer.OrdinalIgnoreCase);
		foreach (string rel in m.Files)
		{
			string text = SceneOwner(rel);
			if (rel == "mediapc/UI/Scenes/Anthem/A_Splash.xaml" || (m.Id == "huda" && text != ""))
			{
				num4--;
				continue;
			}
			string have = FpFile(Target(rel));
			if (have == null && hashSet.Contains(rel))
			{
				num4--;
			}
			else
			{
				if (have == null)
				{
					continue;
				}
				if (have == FpMine(m, rel) || m.AlsoOk.Any((string a) => FpPart(a, rel) == have))
				{
					num++;
				}
				else if ((LandmarkHashes.ContainsKey(rel) || rel == "mediapc/UI/MapProfiles/MapIncludes/MapIncludeHudRoads.xml") && State.ContainsKey(rel) && have == State[rel])
				{
					num3++;
				}
				else
				{
					if (Mods.Any((Mod n) => n != m && n.Files.Contains(rel) && FpMine(n, rel) == have))
					{
						continue;
					}
					if (text == m.Id && State.ContainsKey(rel))
					{
						if (have == State[rel])
						{
							num3++;
						}
						else
						{
							num2++;
						}
					}
					else if (!Mods.Take(count).Any((Mod n) => n.Files.Contains(rel)))
					{
						if ((State.ContainsKey(rel) && have == State[rel]) || KnownCarMenuUpdate(rel, have))
						{
							num3++;
						}
						else if (State.ContainsKey(rel))
						{
							num2++;
						}
					}
				}
			}
		}
		if (m.Excl != null)
		{
			List<Mod> mates = Mods.Where((Mod n) => n != m && n.Excl == m.Excl).ToList();
			List<string> list = m.Files.Where((string text3) => text3 != "mediapc/UI/MapProfiles/MapProfileBrioHud.xml" && !LandmarkHashes.ContainsKey(text3) && text3 != "mediapc/UI/MapProfiles/MapIncludes/MapIncludeHudRoads.xml" && mates.Any((Mod n) => !n.Files.Contains(text3) || FpMine(n, text3) != FpMine(m, text3))).ToList();
			if (list.Count > 0 && !list.Any((string rel2) => FpFile(Target(rel2)) == FpMine(m, rel2)))
			{
				if (Mods.First((Mod n) => n.Excl == m.Excl) != m || num + num3 + num2 <= 0)
				{
					return "OFF";
				}
				return "UPDATE READY";
			}
		}
		if (num == num4 && m.Files.Contains("mediapc/UI/Scenes/Anthem/A_Splash.xaml"))
		{
			string text2 = FpFile(Target("mediapc/UI/Scenes/Anthem/A_Splash.xaml"));
			if (text2 == null)
			{
				return "PARTLY INSTALLED";
			}
			if (text2 != FpMine(m, "mediapc/UI/Scenes/Anthem/A_Splash.xaml"))
			{
				if (text2 == FpPart("startlist", "mediapc/UI/Scenes/Anthem/A_Splash.xaml") || (State.ContainsKey("mediapc/UI/Scenes/Anthem/A_Splash.xaml") && State["mediapc/UI/Scenes/Anthem/A_Splash.xaml"] == text2))
				{
					return "UPDATE READY";
				}
				return "CHANGED BY THE GAME";
			}
		}
		if (m.Id == "huda" && num == num4 && !m.Files.Contains("mediapc/UI/MapProfiles/MapProfileBrioHud.xml") && File.Exists(Target("mediapc/UI/MapProfiles/MapProfileBrioHud.xml")))
		{
			return "CHANGED BY THE GAME";
		}
		if (num == num4)
		{
			return (m.Id == "huda" && ExtrasPending()) ? "UPDATE READY" : "INSTALLED";
		}
		if (m.Id == "splash" && num == 0 && num2 == 0 && num3 == 0 && Splash.Any((string r) => State.ContainsKey(r)))
		{
			return "UPDATE READY";
		}
		if (num2 > 0)
		{
			return "CHANGED BY THE GAME";
		}
		if ((m.Id == "afterhours" || m.Id == "loadvideo") && num3 > 0 && num + num3 < num4)
		{
			return "PARTLY INSTALLED";
		}
		if (num3 > 0)
		{
			return "UPDATE READY";
		}
		if (num <= 0)
		{
			return "OFF";
		}
		return "PARTLY INSTALLED";
	}

	private static bool EnhancedTerrain(string key)
	{
		switch (key)
		{
		case "mini":
			return ActiveStyle != "mixed";
		default:
			return false;
		case "terrain":
		case "clear":
			return true;
		}
	}

	private static void ChooseMap(string key)
	{
		if (!MapIds.Contains(key))
		{
			throw new Exception("Unknown map option.");
		}
		Mod mod = Mods.First((Mod x) => x.Id == "huda");
		string text = ((key == "terrain") ? "sharp" : ("map_" + key));
		if (Assembly.GetExecutingAssembly().GetManifestResourceInfo("mod:" + text + ":mediapc/UI/Controls/HUDAnnaControl.xaml") == null)
		{
			throw new Exception("Missing HUD map resource.");
		}
		FpCache.Clear();
		mod.Src["mediapc/UI/Controls/HUDAnnaControl.xaml"] = text;
		bool flag = EnhancedTerrain(key) && ActiveStyle != "mixed";
		mod.Src["mediapc/UI/MapProfiles/MapIncludes/MapIncludeHudRoads.xml"] = ((flag && key != "clear") ? "industrial" : "hud");
		mod.Src["mediapc/UI/MapProfiles/MapIncludes/MapIncludeMainRoads.xml"] = (flag ? "industrial" : "hud");
		mod.Src["mediapc/UI/MapProfiles/MapProfileBrioHud.xml"] = (flag ? "industrial" : "mappic");
		foreach (string key2 in LandmarkHashes.Keys)
		{
			mod.Src[key2] = (EnhancedTerrain(key) ? "landmark" : "tiles");
		}
		if (key == "clear" || key == "none")
		{
			mod.Files.Remove("mediapc/UI/MapProfiles/MapProfileBrioHud.xml");
		}
		else if (!mod.Files.Contains("mediapc/UI/MapProfiles/MapProfileBrioHud.xml"))
		{
			mod.Files.Add("mediapc/UI/MapProfiles/MapProfileBrioHud.xml");
		}
	}

	private static void ReadMap()
	{
		LiftRosters();
		ReadLayout();
		ShadeOn = State.ContainsKey("cfg|pauseVignette");
		SavedLoading = null;
		string value;
		SavedMap = ((State.TryGetValue("cfg|map", out value) && MapIds.Contains(value)) ? value : "terrain");
		PendingMap = (((State.TryGetValue("cfg|draftMap1", out value) ? value : SavedMap) == "clear") ? "clear" : "terrain");
		SavedStyle = ((State.TryGetValue("cfg|mapStyle", out value) && MapStyleIds.Contains(value)) ? value : "industrial");
		PendingStyle = "industrial";
		SelectStyle(SavedStyle);
		ScanPacks(true);
		ReadFade();
		ReadSpinner();
		ReadPictures();
		ChooseMap(SavedMap);
	}

	private static string SplashKey(string rel)
	{
		return "cfg|splash|" + rel;
	}

	private static string SplashCopy(string rel, string hash)
	{
		if (!Regex.IsMatch(hash, "\\A[A-F0-9]{64}\\z"))
		{
			throw new InvalidDataException(T("Choose the image again."));
		}
		return System.IO.Path.Combine(SplashFolder, System.IO.Path.GetFileNameWithoutExtension(rel) + "-" + hash + System.IO.Path.GetExtension(rel));
	}

	private static byte[] ReadPicture(string file)
	{
		using (FileStream fileStream = File.OpenRead(file))
		{
			if (fileStream.Length < 16 || fileStream.Length > 25165824)
			{
				throw new InvalidDataException(T("Choose a PNG, JPG or BMP up to 24 MB."));
			}
			byte[] array = new byte[(int)fileStream.Length];
			ReadFull(fileStream, array, 0, array.Length);
			return array;
		}
	}

	private static string SplashSize(string rel)
	{
		if (!(rel == Splash[0]))
		{
			return "620 × 300";
		}
		return "1920 × 1080";
	}

	private static BitmapSource Picture(string rel, byte[] bytes)
	{
		using (MemoryStream bitmapStream = new MemoryStream(bytes))
		{
			BitmapDecoder bitmapDecoder = BitmapDecoder.Create(bitmapStream, BitmapCreateOptions.IgnoreColorProfile, BitmapCacheOption.Default);
			if ((!(bitmapDecoder is PngBitmapDecoder) && !(bitmapDecoder is JpegBitmapDecoder) && !(bitmapDecoder is BmpBitmapDecoder)) || bitmapDecoder.Frames.Count != 1)
			{
				throw new InvalidDataException(T("Choose a PNG, JPG or BMP up to 24 MB."));
			}
			BitmapFrame bitmapFrame = bitmapDecoder.Frames[0];
			int num = ((rel == Splash[0]) ? 1920 : 620);
			int num2 = ((rel == Splash[0]) ? 1080 : 300);
			if (bitmapFrame.PixelWidth != num || bitmapFrame.PixelHeight != num2)
			{
				throw new InvalidDataException(FormatUI("Required size is {0} pixels.", SplashSize(rel)));
			}
			PixelFormat pixelFormat = ((rel == Splash[0]) ? PixelFormats.Bgra32 : PixelFormats.Bgr24);
			int num3 = num * (pixelFormat.BitsPerPixel / 8);
			byte[] pixels = new byte[num3 * num2];
			new FormatConvertedBitmap(bitmapFrame, pixelFormat, null, 0.0).CopyPixels(pixels, num3, 0);
			BitmapSource bitmapSource = BitmapSource.Create(num, num2, 96.0, 96.0, pixelFormat, null, pixels, num3);
			bitmapSource.Freeze();
			return bitmapSource;
		}
	}

	private static byte[] EncodeSplash(string rel, string file)
	{
		byte[] bytes = ReadPicture(file);
		BitmapSource source;
		try
		{
			source = Picture(rel, bytes);
		}
		catch (InvalidDataException)
		{
			source = FitSplash(rel, bytes);
		}
		BitmapEncoder bitmapEncoder = ((rel == Splash[0]) ? ((BitmapEncoder)new PngBitmapEncoder()) : ((BitmapEncoder)new BmpBitmapEncoder()));
		bitmapEncoder.Frames.Add(BitmapFrame.Create(source));
		using (MemoryStream memoryStream = new MemoryStream())
		{
			bitmapEncoder.Save(memoryStream);
			return memoryStream.ToArray();
		}
	}

	private static void ReadSplashes()
	{
		SplashArt.Clear();
		string[] splash = Splash;
		foreach (string text in splash)
		{
			FpCache.Remove("splash:" + text);
			string value;
			if (!State.TryGetValue(SplashKey(text), out value))
			{
				continue;
			}
			try
			{
				byte[] array = ReadPicture(SplashCopy(text, value));
				if (Sha(array) == value)
				{
					SplashArt.Add(text, array);
					continue;
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (InvalidDataException)
			{
			}
			try
			{
				if (Root == null || !File.Exists(Target(text)))
				{
					continue;
				}
				byte[] bytes = ReadPicture(Target(text));
				if (!(Sha(bytes) != value))
				{
					SplashArt.Add(text, bytes);
					Directory.CreateDirectory(SplashFolder);
					Swap(SplashCopy(text, value), delegate(string temp)
					{
						File.WriteAllBytes(temp, bytes);
					});
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (InvalidDataException)
			{
			}
		}
	}

	private static void SetSplash(string rel, string file)
	{
		if (!Splash.Contains(rel))
		{
			throw new ArgumentException("Unknown splash image.");
		}
		CheckRecordOrReload();
		string key = SplashKey(rel);
		string value;
		bool flag = State.TryGetValue(key, out value);
		if (file == null)
		{
			State.Remove(key);
		}
		else
		{
			byte[] array = EncodeSplash(rel, file);
			string text = Sha(array);
			string text2 = SplashCopy(rel, text);
			Directory.CreateDirectory(SplashFolder);
			if (string.Equals(System.IO.Path.GetFullPath(file), System.IO.Path.GetFullPath(text2), StringComparison.OrdinalIgnoreCase) && Sha(ReadPicture(file)) != text)
			{
				throw new IOException(T("Check the saved image in the splash folder."));
			}
			bool flag2 = File.Exists(text2);
			if (!flag2 || new FileInfo(text2).Length != array.Length || Sha(ReadPicture(text2)) != text)
			{
				string text3 = text2 + "." + Guid.NewGuid().ToString("N") + ".tmp";
				try
				{
					using (FileStream fileStream = new FileStream(text3, FileMode.CreateNew, FileAccess.Write, FileShare.None))
					{
						fileStream.Write(array, 0, array.Length);
					}
					if (flag2)
					{
						File.Replace(text3, text2, text3 + ".damaged");
					}
					else
					{
						File.Move(text3, text2);
					}
				}
				finally
				{
					if (File.Exists(text3))
					{
						File.Delete(text3);
					}
				}
			}
			if (Sha(ReadPicture(text2)) != text)
			{
				throw new IOException(T("Check the saved image in the splash folder."));
			}
			State[key] = text;
		}
		try
		{
			SaveState();
		}
		catch
		{
			if (flag)
			{
				State[key] = value;
			}
			else
			{
				State.Remove(key);
			}
			throw;
		}
		ReadSplashes();
	}

	private static void CheckSplashes(List<string> want)
	{
		if (!want.Contains("splash"))
		{
			return;
		}
		string[] splash = Splash;
		foreach (string text in splash)
		{
			string value;
			if (State.TryGetValue(SplashKey(text), out value) && (!SplashArt.ContainsKey(text) || !File.Exists(SplashCopy(text, value)) || Sha(ReadPicture(SplashCopy(text, value))) != value))
			{
				throw new IOException(T("Choose the image again.") + " " + text);
			}
			if (State.ContainsKey(text + "|backup") && !File.Exists(BackupPath(text)))
			{
				throw new IOException("Original file missing. Use Verify and repair in the Xbox app, then try again: " + text);
			}
			if (!State.ContainsKey(text + "|backup") && File.Exists(BackupPath(text)))
			{
				throw new IOException(T("Check the original backup.") + " " + text);
			}
		}
	}

	private static Button PictureButton(string title, Action click)
	{
		Button button = new Button
		{
			Style = (Style)W.FindResource(typeof(Button)),
			Margin = new Thickness(5.0, 0.0, 0.0, 0.0),
			Padding = new Thickness(10.0, 4.0, 10.0, 4.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		UiText(delegate
		{
			button.Content = T(title);
		});
		button.Click += delegate
		{
			try
			{
				click();
			}
			catch (Exception ex)
			{
				SetStatus(ex.Message);
			}
		};
		return button;
	}

	private static void PickSplash(string rel, bool reset)
	{
		string file = null;
		if (!reset)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Title = T("Choose image") + " · " + SplashSize(rel);
			openFileDialog.Filter = "PNG, JPG, BMP|*.png;*.jpg;*.jpeg;*.bmp";
			openFileDialog.CheckFileExists = true;
			openFileDialog.Multiselect = false;
			OpenFileDialog openFileDialog2 = openFileDialog;
			if (Directory.Exists(SplashFolder))
			{
				openFileDialog2.InitialDirectory = SplashFolder;
			}
			if (openFileDialog2.ShowDialog(W) != true)
			{
				return;
			}
			file = openFileDialog2.FileName;
		}
		SetSplash(rel, file);
		if (!reset)
		{
			Checks["splash"].IsChecked = true;
		}
		Refresh(false);
		SetStatus(T("Preview saved. Select Splash Screens and press APPLY to use it."));
	}

	private static Border SplashPanel()
	{
		StackPanel stackPanel = new StackPanel();
		string[] splash = Splash;
		foreach (string text in splash)
		{
			string slot = text;
			DockPanel dockPanel = new DockPanel();
			dockPanel.Margin = new Thickness(10.0, 5.0, 10.0, 5.0);
			DockPanel dockPanel2 = dockPanel;
			Image thumb = new Image
			{
				Width = 110.0,
				Height = 62.0,
				Stretch = Stretch.Uniform,
				Margin = new Thickness(0.0, 0.0, 13.0, 0.0)
			};
			RenderOptions.SetBitmapScalingMode(thumb, BitmapScalingMode.HighQuality);
			dockPanel2.Children.Add(thumb);
			Button choose = PictureButton("Browse…", delegate
			{
				PickSplash(slot, false);
			});
			Button reset = PictureButton("Use club image", delegate
			{
				PickSplash(slot, true);
			});
			DockPanel.SetDock(reset, Dock.Right);
			DockPanel.SetDock(choose, Dock.Right);
			dockPanel2.Children.Add(reset);
			dockPanel2.Children.Add(choose);
			StackPanel stackPanel2 = new StackPanel();
			stackPanel2.VerticalAlignment = VerticalAlignment.Center;
			StackPanel stackPanel3 = stackPanel2;
			TextBlock title = new TextBlock
			{
				Foreground = Brush("#F4F1FF"),
				FontSize = 15.0,
				FontWeight = FontWeights.Bold,
				TextWrapping = TextWrapping.Wrap
			};
			TextBlock detail = new TextBlock
			{
				Foreground = Brush("#BEB6DF"),
				FontSize = 13.0,
				TextWrapping = TextWrapping.Wrap
			};
			stackPanel3.Children.Add(title);
			stackPanel3.Children.Add(detail);
			dockPanel2.Children.Add(stackPanel3);
			Action action = delegate
			{
				bool flag = State.ContainsKey(SplashKey(slot));
				bool flag2 = flag && !SplashArt.ContainsKey(slot);
				title.Text = T((slot == Splash[0]) ? "Launch image" : "Window image") + "   " + SplashSize(slot) + " px";
				detail.Text = (flag2 ? T("Choose the image again.") : (flag ? T("Custom") : T("Club image"))) + "  ·  " + slot;
				detail.Foreground = Brush(flag2 ? "#FFC24D" : (flag ? "#36E2D0" : "#BEB6DF"));
				reset.IsEnabled = flag;
				thumb.Source = (flag2 ? null : Picture(slot, PartBytes("splash", slot)));
				AutomationProperties.SetName(choose, T("Browse…") + " " + slot);
			};
			SplashViews[slot] = action;
			UiText(action);
			stackPanel.Children.Add(dockPanel2);
		}
		DockPanel dockPanel3 = new DockPanel();
		dockPanel3.Margin = new Thickness(10.0, 6.0, 10.0, 6.0);
		DockPanel dockPanel4 = dockPanel3;
		Button element = PictureButton("Open folder", delegate
		{
			Directory.CreateDirectory(SplashFolder);
			Process.Start(new ProcessStartInfo(SplashFolder)
			{
				UseShellExecute = true
			});
		});
		DockPanel.SetDock(element, Dock.Right);
		dockPanel4.Children.Add(element);
		TextBlock help = new TextBlock
		{
			FontSize = 13.0,
			Foreground = Brush("#BEB6DF"),
			TextWrapping = TextWrapping.Wrap,
			VerticalAlignment = VerticalAlignment.Center
		};
		UiText(delegate
		{
			help.Text = T("Choose a PNG, JPG or BMP up to 24 MB.") + " " + T("Any size works. VHO crops it to fit and keeps a copy.");
		});
		dockPanel4.Children.Add(help);
		stackPanel.Children.Add(dockPanel4);
		TextBlock textBlock = More("custom.md#splash-screen");
		textBlock.Margin = new Thickness(10.0, 0.0, 0.0, 8.0);
		stackPanel.Children.Add(textBlock);
		Border border = new Border();
		border.Tag = "CUSTOM";
		border.Child = stackPanel;
		border.Margin = new Thickness(46.0, 0.0, 14.0, 8.0);
		border.CornerRadius = new CornerRadius(6.0);
		border.Background = Brush("#140F24");
		border.BorderThickness = new Thickness(1.0);
		border.BorderBrush = Brush("#463765");
		return border;
	}

	private static Border CustomizerPanel()
	{
		StackPanel stackPanel = new StackPanel();
		TextBlock title = new TextBlock
		{
			FontSize = 19.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = Brush("#F4F1FF")
		};
		UiText(delegate
		{
			title.Text = T("HUD Maker");
		});
		TextBlock textBlock = Heading2("MAKE YOUR OWN!");
		textBlock.Margin = new Thickness(0.0, 0.0, 0.0, 5.0);
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(title);
		TextBlock help = new TextBlock
		{
			TextWrapping = TextWrapping.Wrap,
			FontSize = 15.0,
			LineHeight = 23.0,
			Foreground = Brush("#CBC3E4"),
			Margin = new Thickness(0.0, 5.0, 0.0, 11.0)
		};
		UiText(delegate
		{
			help.Text = T("Drag every HUD piece where you want it, resize it or hide it. Save up to 10 presets and they show up above.");
		});
		stackPanel.Children.Add(help);
		DockPanel dockPanel = new DockPanel();
		dockPanel.LastChildFill = false;
		DockPanel dockPanel2 = dockPanel;
		Button button = new Button();
		button.Style = (Style)W.FindResource(typeof(Button));
		button.Content = T("Customize HUD");
		button.FontSize = 14.0;
		button.Padding = new Thickness(16.0, 7.0, 16.0, 7.0);
		button.Margin = new Thickness(0.0, 0.0, 14.0, 0.0);
		button.Background = Brush("#11353C");
		button.BorderBrush = Brush("#41CCBC");
		button.Foreground = Brush("#85FFEA");
		LayoutButton = button;
		LayoutButton.Click += delegate
		{
			EditHudLayout();
		};
		DockPanel.SetDock(LayoutButton, Dock.Left);
		dockPanel2.Children.Add(LayoutButton);
		BackupLink = PictureButton("Restore HUD", PickSnapshot);
		BackupLink.Padding = new Thickness(9.0, 7.0, 9.0, 7.0);
		BackupLink.Margin = new Thickness(0.0, 0.0, 10.0, 0.0);
		BackupLink.ToolTip = "Load an earlier layout. Apply when ready.";
		DockPanel.SetDock(BackupLink, Dock.Left);
		dockPanel2.Children.Add(BackupLink);
		UpdateBackupLink();
		stackPanel.Children.Add(dockPanel2);
		stackPanel.Children.Add(More("hud-maker.md"));
		Border border = new Border();
		border.Tag = "HUD";
		border.Child = stackPanel;
		border.Margin = new Thickness(6.0, 6.0, 14.0, 8.0);
		border.Padding = new Thickness(18.0);
		border.CornerRadius = new CornerRadius(6.0);
		border.Background = Brush("#140F24");
		border.BorderBrush = Brush("#40335F");
		border.BorderThickness = new Thickness(1.0);
		return border;
	}

	private static void CheckHudFiles(List<string> ids)
	{
		if (!ids.Contains("huda"))
		{
			return;
		}
		string[] array = new string[10] { "mediapc/UI/Controls/HUDAnnaControl.xaml", "mediapc/UI/Controls/HUDNetworkStatusControl.xaml", "mediapc/UI/MapProfiles/MapProfileBrioHud.xml", "mediapc/UI/MapProfiles/MapIncludes/MapIncludeHudRoads.xml", "mediapc/UI/MapProfiles/MapIncludes/MapIncludeMainRoads.xml", "mediapc/UI/Scenes/Anthem/A_Hud.xaml", "mediapc/UI/Scenes/Anthem/A_NotificationLayer.xaml", "mediapc/UI/Controls/NotificationPopupControl.xaml", "mediapc/UI/Controls/HUDRivalsEverywhereControl.xaml", "mediapc/UI/Controls/HUDSkillControl.xaml" };
		foreach (string text in array)
		{
			string text2 = FpFile(Target(text));
			string value;
			bool flag = State.TryGetValue(text, out value);
			string path = System.IO.Path.Combine(BackupDir, text.Replace('/', System.IO.Path.DirectorySeparatorChar));
			if (flag && text2 != null && text2 != value)
			{
				throw new Exception("Changed outside VHO. Remove installed mods, then APPLY again: " + text);
			}
			if (State.ContainsKey(text + "|backup") != File.Exists(path))
			{
				throw new Exception("Check the existing VML-Lite backup for " + text);
			}
		}
	}

	private static string Apply(List<string> want)
	{
		Seen = null;
		string savedLayout = SavedLayout;
		Notes.Clear();
		NewAside();
		Planned.Clear();
		try
		{
			string text = ApplyValidated(Packages(want));
			RememberApply(want);
			return string.Join("\n", new string[1] { text }.Concat(Notes).ToArray());
		}
		catch (Exception ex)
		{
			SavedLayout = savedLayout;
			SelectStyle(SavedStyle);
			SelectFade(SavedFade);
			try
			{
				LoadState();
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			ShadeOn = State.ContainsKey("cfg|pauseVignette");
			SavedLoading = null;
			ChooseMap(SavedMap);
			if (ex is PathTooLongException)
			{
				throw new IOException("Folder path too long. Move the VHO folder to a shorter path, such as C:\\VHO.", ex);
			}
			throw;
		}
		finally
		{
			Prepared.Clear();
			SelectRender(SavedLayout);
			SelectFade(SavedFade);
			UpdateSpare();
		}
	}

	private static string ReviewHash(string path)
	{
		using (FileStream inputStream = File.OpenRead(path))
		{
			using (SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider())
			{
				return BitConverter.ToString(sHA256CryptoServiceProvider.ComputeHash(inputStream)).Replace("-", "");
			}
		}
	}

	private static void ShowBackupReview(string[] paths, TaskCompletionSource<bool> answer, bool lost = false)
	{
		Grid grid = Find<Grid>("BackupReview");
		Find<TextBlock>("BackupTitle").Text = T(lost ? "Install record not found" : "Before we apply your changes");
		Find<TextBlock>("BackupCopy").Text = T(lost ? "Select Continue to move the listed files out of the game folder. Nothing is deleted." : "Other mods may use these files. Select Continue to save and verify a backup before VHO replaces them.");
		Find<TextBlock>("BackupRestore").Text = T(lost ? "Still have the old VHO folder? Cancel and open VHO from there to restore your original files." : "Cancel to keep your current files. Leave MediaPC intact. Removing VHO restores the files saved here.");
		Expander expander = Find<Expander>("BackupDetails");
		expander.Header = T("View details") + " (" + paths.Length + ")";
		expander.IsExpanded = false;
		Find<TextBlock>("BackupFiles").Text = T("Backup folder") + "\n" + (lost ? AsideDir : BackupDir) + "\n\n" + string.Join("\n", paths);
		Find<Button>("BackupContinue").Content = T("Continue");
		Button button = Find<Button>("BackupCancel");
		button.Content = T("Cancel");
		BackupAnswer = answer;
		grid.Visibility = Visibility.Visible;
		button.Focus();
	}

	private static void FinishBackupReview(bool accept)
	{
		TaskCompletionSource<bool> backupAnswer = BackupAnswer;
		if (backupAnswer != null)
		{
			BackupAnswer = null;
			Find<Grid>("BackupReview").Visibility = Visibility.Collapsed;
			Find<TextBlock>("BackupFiles").Text = "";
			backupAnswer.TrySetResult(accept);
		}
	}

	private static bool AskReview(string[] paths, bool lost)
	{
		if (TestMode)
		{
			return Environment.GetEnvironmentVariable("VML_FIXTURE_REVIEW") == "backup";
		}
		if (W == null)
		{
			return false;
		}
		TaskCompletionSource<bool> answer = new TaskCompletionSource<bool>();
		W.Dispatcher.Invoke(delegate
		{
			ShowBackupReview(paths, answer, lost);
		});
		return answer.Task.GetAwaiter().GetResult();
	}

	private static void ConfirmLooseUI(Dictionary<string, string> pending)
	{
		if (pending.Count == 0)
		{
			return;
		}
		string[] array = pending.Keys.OrderBy((string v) => v).ToArray();
		if (!AskReview(array, false))
		{
			throw new OperationCanceledException(TestMode ? ("Unrecognized override. No replacement approved for " + array[0]) : T("Changes canceled."));
		}
		if (GameRunning())
		{
			throw new IOException("Close Forza Horizon 6 first.");
		}
		foreach (KeyValuePair<string, string> item in pending)
		{
			if (ReviewHash(Target(item.Key)) != item.Value || File.Exists(System.IO.Path.Combine(BackupDir, item.Key)))
			{
				throw new IOException("File or backup changed during review. Check " + item.Key);
			}
		}
	}

	private static string ApplyValidated(List<string> want)
	{
		if (Root == null)
		{
			throw new Exception("Forza Horizon 6 wasn't found. Pick the game folder first.");
		}
		ChangedFiles = false;
		NotifyActivity("Checking game and backups");
		if (GameRunning())
		{
			throw new Exception("Close Forza Horizon 6 first.");
		}
		CheckRecord();
		RecoverLost();
		RefillBackups();
		SettleRecord();
		if (Mods.Count((Mod x) => x.Excl == "pause" && want.Contains(x.Id)) > 1)
		{
			throw new InvalidDataException("Select one pause layout.");
		}
		HashSet<string> hashSet = new HashSet<string>(Mods.Where((Mod x) => want.Contains(x.Id)).SelectMany((Mod x) => x.Files));
		foreach (string item in Mods.Where((Mod x) => x.Excl == "pause" || x.Id == "afterhours").SelectMany((Mod x) => x.Files).Distinct()
			.Where(hashSet.Contains))
		{
			string text2 = FpFile(Target(item));
			string value;
			if (text2 != null && State.TryGetValue(item, out value) && text2 != value)
			{
				throw new IOException("Changed outside VHO. Remove installed mods, then APPLY again: " + item);
			}
		}
		want = want.Where((string id) => id != "shade").ToList();
		ShadeOn = Mods.Any((Mod m) => want.Contains(m.Id) && Listed(m));
		if (ShadeOn)
		{
			want.Add("shade");
		}
		SavedLoading = null;
		FpCache.Clear();
		SelectFade(PendingFade);
		Mod mod = Mods.First((Mod x) => x.Id == "startvideo");
		if (want.Contains("huda") && want.Contains("startvideo") && Listed(mod))
		{
			string text3 = (mod.RestoreOnly ? FpFile(Target("mediapc/UI/Scenes/Anthem/A_Splash.xaml")) : FpMine(mod, "mediapc/UI/Scenes/Anthem/A_Splash.xaml"));
			bool flag = mod.RestoreOnly && State.ContainsKey("mediapc/UI/Scenes/Anthem/A_Splash.xaml") && State["mediapc/UI/Scenes/Anthem/A_Splash.xaml"] == text3;
			if (text3 != null && !flag && text3 != FpPart("startlist", "mediapc/UI/Scenes/Anthem/A_Splash.xaml"))
			{
				throw new IOException("Unrecognized start screen. Turn off Menu video under Custom to use the VHO HUD.");
			}
		}
		foreach (Mod item2 in Mods.Where((Mod x) => x.Disk != null && !x.RestoreOnly && want.Contains(x.Id)))
		{
			foreach (string file in item2.Files)
			{
				if (!File.Exists(DiskPath(item2.Disk, file)) || new FileInfo(DiskPath(item2.Disk, file)).Length == 0)
				{
					throw new IOException("Missing video pack file. Check " + file);
				}
			}
		}
		CheckSplashes(want);
		CheckHudFiles(want);
		bool flag2 = want.Contains("huda");
		if (flag2)
		{
			if ((PendingMap == "clear" || PendingMap == "none") && State.ContainsKey("mediapc/UI/MapProfiles/MapProfileBrioHud.xml|backup"))
			{
				throw new Exception("A previous custom profile would replace the original map. Review the map backup first.");
			}
			SelectStyle(PendingStyle);
			ChooseMap(PendingMap);
		}
		if (flag2)
		{
			NotifyActivity("Checking map files");
		}
		Dictionary<string, string> dictionary = CheckLandmarks(flag2, flag2 && EnhancedTerrain(PendingMap));
		if (flag2 && State.ContainsKey("mediapc/UI/Controls/HUDAnnaControl.xaml"))
		{
			Mod hud = Mods.First((Mod m) => m.Id == "huda");
			string[] source = HudDocuments();
			if (source.All((string f) => State.ContainsKey(f) && File.Exists(Target(f))) && (SavedLayout != PendingLayout || SavedMap != PendingMap || source.Any((string f) => FpMine(hud, f) != State[f])))
			{
				SnapshotHud();
			}
		}
		PrepareLayout(flag2);
		int put = 0;
		int took = 0;
		int left = 0;
		VehiclePlan vehiclePlan = PrepareVehicles(want, ref left);
		List<VehiclePlan> extraPlans = PrepareExtras(want.Contains("huda"), ref left);
		Dictionary<string, Mod> desired = new Dictionary<string, Mod>();
		HashSet<string> hashSet2 = new HashSet<string>(Mods.Where((Mod x) => x.RestoreOnly && Listed(x) && want.Contains(x.Id)).SelectMany((Mod x) => x.Files).Where(State.ContainsKey));
		List<Mod> wanted = Mods.Where((Mod x) => x.Id != CarId && !x.IsVehicle && !x.RestoreOnly && want.Contains(x.Id)).ToList();
		wanted = wanted.Where((Mod x) => x.Excl == null || wanted.First((Mod y) => y.Excl == x.Excl) == x).ToList();
		foreach (Mod item3 in wanted)
		{
			foreach (string file2 in item3.Files)
			{
				if (item3.Id != "shade" || !desired.ContainsKey(file2))
				{
					desired[file2] = item3;
				}
			}
		}
		if (flag2 && File.Exists(SeasonZip("Spring")))
		{
			Redrawn.UnionWith((from d in desired
				where d.Key.StartsWith("mediapc/UI/Textures/Data_Bound/Map_Brio_", StringComparison.OrdinalIgnoreCase) && FpMine(d.Value, d.Key) == "no-game-tiles"
				select d.Key).ToList());
		}
		foreach (string item4 in Redrawn)
		{
			desired.Remove(item4);
		}
		if (Redrawn.Count > 0)
		{
			Notes.Add("The game's map changed in an update. These areas keep the game's own art until the next VHO build: " + Redrawn.Count);
			State["cfg|redrawn"] = string.Join(",", Redrawn.Select((string r) => r.Substring("mediapc/UI/Textures/Data_Bound/Map_Brio_".Length)).OrderBy((string r) => r, StringComparer.Ordinal));
		}
		else
		{
			State.Remove("cfg|redrawn");
		}
		if (want.Contains("loadvideo") && Mods.Any((Mod x) => x.Id == "loadvideo" && x.RestoreOnly && Listed(x)))
		{
			string text4 = Target("mediapc/UI/Scenes/Anthem/Loading.xaml");
			if (!State.ContainsKey("mediapc/UI/Scenes/Anthem/Loading.xaml") || FpFile(text4) != State["mediapc/UI/Scenes/Anthem/Loading.xaml"])
			{
				throw new IOException("Loading screen changed. Check Loading.xaml before applying.");
			}
			SavedLoading = LiftLoading(File.ReadAllBytes(text4));
			FpCache.Clear();
			desired["mediapc/UI/Scenes/Anthem/Loading.xaml"] = Mods.First((Mod m) => m.Id == "loadvideo");
		}
		if (want.Contains("weather") && want.Contains("drivatars"))
		{
			foreach (string file3 in Both.Files)
			{
				desired[file3] = Both;
			}
		}
		List<string> list = Mods.Where((Mod x) => x.Id != CarId && !x.IsVehicle).SelectMany((Mod x) => x.Files).Concat(new string[1] { "mediapc/UI/MapProfiles/MapProfileBrioHud.xml" })
			.Distinct()
			.ToList();
		foreach (KeyValuePair<string, string> item5 in dictionary)
		{
			if (FpFile(Target(item5.Key)) != item5.Value)
			{
				throw new IOException("Changed map tile. Review before APPLY: " + item5.Key);
			}
		}
		foreach (KeyValuePair<string, string> item6 in dictionary)
		{
			if (State.ContainsKey(item6.Key))
			{
				State[item6.Key] = item6.Value;
			}
		}
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string key in desired.Keys)
		{
			string text5 = FpFile(Target(key));
			string value2;
			if (text5 != null && State.TryGetValue(key, out value2) && value2 != text5 && !KnownCarMenuUpdate(key, text5))
			{
				throw new IOException("Changed outside VHO. Remove installed mods, then APPLY again: " + key);
			}
			string path = System.IO.Path.Combine(BackupDir, key.Replace('/', System.IO.Path.DirectorySeparatorChar));
			if (!InOverrides(key) && !State.ContainsKey(key) && File.Exists(Target(key)) && Blank(Target(key)))
			{
				throw new IOException("Original file missing. Use Verify and repair in the Xbox app, then try again: " + key);
			}
			if (key.StartsWith("mediapc/", StringComparison.OrdinalIgnoreCase) && !State.ContainsKey(key) && File.Exists(Target(key)) && (EditedTiles.Contains(key) || FpFile(Target(key)) != FpMine(desired[key], key)))
			{
				string text6 = ((File.Exists(path) || State.ContainsKey(key + "|backup")) ? "Existing backup" : (((File.GetAttributes(Target(key)) & FileAttributes.ReparsePoint) != 0) ? "Linked file" : null));
				if (text6 != null)
				{
					throw new IOException(text6 + " in " + key + ". Keep MediaPC intact. Back up this file and restore it with the original mod.");
				}
				dictionary2.Add(key, ReviewHash(Target(key)));
				NotifyActivity("Review  " + key);
			}
			if (State.ContainsKey(key + "|backup") && !File.Exists(path))
			{
				throw new IOException(InOverrides(key) ? ("Missing original backup. Open VHO beside your existing backups. " + key) : ("Original file missing. Use Verify and repair in the Xbox app, then try again: " + key));
			}
			if (File.Exists(path))
			{
				string text7 = FpFile(Target(key));
				if (text7 != null && !(text7 == FpMine(desired[key], key)) && !KnownCarMenuUpdate(key, text7) && (!State.TryGetValue(key, out value2) || text7 != value2 || !State.ContainsKey(key + "|backup")))
				{
					throw new IOException("Original backup protected. Review the changed file before APPLY: " + key);
				}
			}
		}
		foreach (KeyValuePair<string, Mod> item7 in desired)
		{
			string text8 = Target(item7.Key);
			if (File.Exists(text8) && (File.GetAttributes(text8) & FileAttributes.ReadOnly) != 0 && FpFile(text8) != FpMine(item7.Value, item7.Key))
			{
				throw new IOException("Read-only file. Check write access before APPLY: " + item7.Key);
			}
		}
		foreach (string item8 in desired.Keys.Concat(vehiclePlan.Add.Keys).Concat(extraPlans.SelectMany((VehiclePlan x) => x.Add.Keys)))
		{
			try
			{
				System.IO.Path.GetFullPath(Target(item8) + ".12345678.tmp");
				System.IO.Path.GetDirectoryName(Target(item8) + ".12345678.tmp");
			}
			catch (PathTooLongException)
			{
				throw new IOException("The game folder's path is too long. Move the game to a shorter path in the Xbox app.");
			}
		}
		ConfirmLooseUI(dictionary2);
		foreach (KeyValuePair<string, Mod> item9 in desired)
		{
			Planned[item9.Key] = FpMine(item9.Value, item9.Key);
		}
		foreach (KeyValuePair<string, byte[]> item10 in vehiclePlan.Add.Concat(extraPlans.SelectMany((VehiclePlan x) => x.Add)))
		{
			Planned[item10.Key] = Sha(item10.Value);
		}
		foreach (string item11 in list.OrderBy((string r) => (desired.ContainsKey(r) || !State.ContainsKey(r)) ? 1 : (State.ContainsKey(r + "|backup") ? 2 : 0)).ToList())
		{
			if (hashSet2.Contains(item11) && !desired.ContainsKey(item11))
			{
				continue;
			}
			string path2 = Target(item11);
			string text9 = FpFile(path2);
			Mod value3;
			if (desired.TryGetValue(item11, out value3))
			{
				string text10 = FpMine(value3, item11);
				if (text9 == text10 && !EditedTiles.Contains(item11))
				{
					if (State.ContainsKey(item11) && KnownCarMenuUpdate(item11, text9))
					{
						State[item11] = text10;
					}
					continue;
				}
				if (text9 != null && State.ContainsKey(item11) && text9 != State[item11] && !KnownCarMenuUpdate(item11, text9))
				{
					throw new IOException("File changed during review. Check " + item11);
				}
				Begin();
				if (text9 != null && (!State.ContainsKey(item11) || text9 != State[item11]) && !KnownCarMenuUpdate(item11, text9))
				{
					string text11 = System.IO.Path.Combine(BackupDir, item11.Replace('/', System.IO.Path.DirectorySeparatorChar));
					Directory.CreateDirectory(System.IO.Path.GetDirectoryName(text11));
					if (State.ContainsKey(item11 + "|backup"))
					{
						throw new IOException("Original backup protected. Review the changed file before APPLY: " + item11);
					}
					string value4;
					bool flag3 = dictionary2.TryGetValue(item11, out value4);
					if (!State.ContainsKey(item11) && item11.StartsWith("mediapc/", StringComparison.OrdinalIgnoreCase) && (!flag3 || ReviewHash(path2) != value4))
					{
						throw new IOException("Unrecognized override. Review " + item11);
					}
					if (!flag3)
					{
						value4 = ReviewHash(path2);
					}
					if (File.Exists(text11))
					{
						throw new IOException("Original backup protected. Review the changed file before APPLY: " + item11);
					}
					Swap(text11, delegate(string temp)
					{
						File.Copy(path2, temp, false);
					});
					Unlock(text11);
					if (ReviewHash(text11) != value4 || ReviewHash(path2) != value4)
					{
						throw new IOException("Backup verification failed. Check " + item11);
					}
					NotifyActivity("Backup  " + System.IO.Path.GetFileName(item11));
					State[item11 + "|backup"] = value4;
				}
				NotifyActivity("Copying " + System.IO.Path.GetFileName(item11) + " ...");
				try
				{
					Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path2));
					WriteMine(value3, item11, path2);
				}
				catch
				{
					if (InOverrides(item11))
					{
						PruneEmpty(System.IO.Path.GetDirectoryName(path2));
					}
					throw;
				}
				State[item11] = text10;
				put++;
				SaveState();
			}
			else if (State.ContainsKey(item11))
			{
				TakeOut(item11, ref took, ref left);
			}
		}
		HashSet<string> known = new HashSet<string>(list);
		known.UnionWith(CarExtras);
		foreach (Vehicle value5 in Vehicles.Values)
		{
			known.UnionWith(value5.Files.Keys);
		}
		foreach (string item12 in State.Keys.Where((string k) => !k.EndsWith("|backup") && OwnPath(k) && !known.Contains(k)).ToList())
		{
			TakeOut(item12, ref took, ref left);
		}
		NotifyActivity("Verifying installed files");
		List<string> list2 = desired.Keys.Where(delegate(string rel)
		{
			string text13 = FpMine(desired[rel], rel);
			return text13 != null && FpFile(Target(rel)) != text13;
		}).ToList();
		if (list2.Count > 0)
		{
			SaveState();
			throw new IOException("Install incomplete: " + list2.Count + " file(s) did not go in. Press APPLY again. First: " + list2[0]);
		}
		if (ShadeOn)
		{
			State["cfg|pauseVignette"] = "1";
		}
		else
		{
			State.Remove("cfg|pauseVignette");
		}
		Mod mod2 = wanted.FirstOrDefault((Mod x) => x.Excl == "pause");
		if (mod2 == null)
		{
			State.Remove("cfg|pauseStyle");
		}
		else
		{
			State["cfg|pauseStyle"] = mod2.Id;
		}
		if (vehiclePlan.Add.Count > 0 || vehiclePlan.Forget.Count > 0 || extraPlans.Any((VehiclePlan x) => x.Add.Count > 0 || x.Forget.Count > 0))
		{
			Begin();
		}
		vehiclePlan.Commit(ref put, ref took);
		foreach (VehiclePlan extraPlan in extraPlans)
		{
			try
			{
				extraPlan.Commit(ref put, ref took);
			}
			catch (Exception e)
			{
				if (!Busy(e))
				{
					throw;
				}
				if (!Notes.Contains(ExtrasStuck))
				{
					Notes.Add(ExtrasStuck);
				}
			}
		}
		ClearFolders(known);
		State.Remove("cfg|writing");
		if (PendingFade == "100,100")
		{
			State.Remove("cfg|opacity1");
		}
		else
		{
			State["cfg|opacity1"] = PendingFade;
		}
		SavedFade = PendingFade;
		if (flag2)
		{
			State["cfg|map"] = PendingMap;
			State["cfg|mapStyle"] = PendingStyle;
			CommitLayout();
		}
		SaveState();
		if (flag2)
		{
			SavedMap = PendingMap;
			SavedStyle = PendingStyle;
		}
		ChangedFiles = (put > 0 || took > 0) && left == 0;
		string text12 = string.Format("Done: {0} file(s) in, {1} taken out.", put, took);
		if (left > 0)
		{
			text12 += string.Format(" {0} left alone (changed since install).", left);
		}
		return text12;
	}

	private static void PruneEmpty(string dir)
	{
		string text = System.IO.Path.GetFullPath(Root).TrimEnd('\\');
		try
		{
			while (dir != null && System.IO.Path.GetFullPath(dir).TrimEnd('\\') != text && Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
			{
				Directory.Delete(dir);
				dir = System.IO.Path.GetDirectoryName(dir);
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private static void ClearFolders(IEnumerable<string> files)
	{
		foreach (string item in (from d in files.Where(InOverrides).Select(FolderOf)
			where d != null
			select d).Distinct(StringComparer.OrdinalIgnoreCase))
		{
			string text = item;
			while (text != null && !Directory.Exists(text))
			{
				text = System.IO.Path.GetDirectoryName(text);
			}
			if (text != null)
			{
				PruneEmpty(text);
			}
		}
	}

	internal static string T(string key)
	{
		return Localized(key, key);
	}

	private static string Localized(string key, string fallback)
	{
		string[] value;
		if (UiIndex <= 0 || key == null || (!NewText.TryGetValue(key, out value) && !LocalText.TryGetValue(key, out value)))
		{
			return fallback;
		}
		return value[UiIndex - 1];
	}

	private static string FormatUI(string key, params object[] args)
	{
		return string.Format(CultureInfo.InvariantCulture, T(key), args);
	}

	private static void ReadLanguage(string[] args)
	{
		string code = (Headless ? Arg(args, "--lang") : "en");
		if (!Headless)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(LanguageFile);
				if (fileInfo.Exists && fileInfo.Length <= 24)
				{
					code = File.ReadAllText(fileInfo.FullName).Trim();
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
			catch (SecurityException)
			{
			}
		}
		UiIndex = Math.Max(0, Array.FindIndex(UiCodes, (string s) => string.Equals(s, code, StringComparison.OrdinalIgnoreCase)));
		double result;
		if (Headless && double.TryParse(Arg(args, "--logo-time"), NumberStyles.Float, CultureInfo.InvariantCulture, out result) && result >= 0.0 && result <= 3600.0)
		{
			SampleTime = result;
		}
	}

	private static void UiText(Action assign)
	{
		assign();
		LanguageChanged += assign;
	}

	private static TextBlock UiLabel(TextBlock label)
	{
		string key = label.Text;
		UiText(delegate
		{
			label.Text = T(key);
		});
		return label;
	}

	private static void UiButton(Button button)
	{
		string key = button.Content as string;
		if (key != null)
		{
			UiText(delegate
			{
				button.Content = T(key);
			});
		}
	}

	private static void TranslateTools()
	{
		foreach (object child in Find<StackPanel>("Tools").Children)
		{
			TextBlock textBlock = child as TextBlock;
			if (textBlock != null && (LocalText.ContainsKey(textBlock.Text) || NewText.ContainsKey(textBlock.Text)))
			{
				UiLabel(textBlock);
			}
			Button button = child as Button;
			if (button != null && button.Content is string && LocalText.ContainsKey((string)button.Content))
			{
				UiButton(button);
			}
		}
	}

	private static void TranslateStep(string name, string key)
	{
		TextBlock line = Find<TextBlock>(name);
		Inline number = line.Inlines.FirstInline;
		Inline[] original = line.Inlines.Cast<Inline>().Skip(1).ToArray();
		UiText(delegate
		{
			line.Inlines.Clear();
			line.Inlines.Add(number);
			if (UiIndex == 0)
			{
				Inline[] array = original;
				foreach (Inline item in array)
				{
					line.Inlines.Add(item);
				}
			}
			else
			{
				string[] array2 = (" " + T(key)).Split('~');
				for (int j = 0; j < array2.Length; j++)
				{
					Run run = new Run(array2[j]);
					if ((j & 1) != 0)
					{
						run.FontWeight = FontWeights.Bold;
					}
					line.Inlines.Add(run);
				}
			}
		});
	}

	private static void PrepareLanguage()
	{
		ComboBox pick = Find<ComboBox>("VML_Language");
		pick.ItemsSource = UiNames;
		pick.SelectedIndex = UiIndex;
		UiText(delegate
		{
			W.Language = XmlLanguage.GetLanguage(UiCodes[UiIndex]);
			W.FontFamily = new FontFamily((UiIndex == 5) ? "Yu Gothic UI, Meiryo, MS Gothic, Segoe UI" : ((UiIndex == 6) ? "Microsoft YaHei UI, Microsoft YaHei, SimSun, Segoe UI" : "Bahnschrift, Segoe UI"));
			AutomationProperties.SetName(pick, T("Language"));
			pick.ToolTip = T("Language");
		});
		TranslateTools();
		UiLabel(Find<TextBlock>("VML_Directions"));
		TranslateStep("VML_One", "step1");
		TranslateStep("VML_Two", "step2");
		TranslateStep("VML_Three", "step3");
		Run contact = Find<Run>("VML_Contact");
		string original = contact.Text;
		UiText(delegate
		{
			contact.Text = ((UiIndex == 0) ? original : (T("contact") + "  "));
		});
		pick.SelectionChanged += delegate
		{
			int selectedIndex = pick.SelectedIndex;
			if (selectedIndex >= 0 && selectedIndex < UiCodes.Length && selectedIndex != UiIndex)
			{
				UiIndex = selectedIndex;
				if (Program.LanguageChanged != null)
				{
					Program.LanguageChanged();
				}
				ShowScreens();
				RefreshStatusWords();
				UpdateButton();
				SetStatus(LastMessage);
				if (!Headless && !TestMode)
				{
					try
					{
						Directory.CreateDirectory(System.IO.Path.GetDirectoryName(LanguageFile));
						File.WriteAllText(LanguageFile, UiCodes[selectedIndex]);
					}
					catch (IOException)
					{
					}
					catch (UnauthorizedAccessException)
					{
					}
					catch (SecurityException)
					{
					}
				}
			}
		};
	}

	private static void ShowStateWord(Mod m, string key)
	{
		States[m.Id].Text = ((key == "PARTLY INSTALLED") ? PartlyText(m) : T(Words.ContainsKey(key) ? Words[key] : key));
	}

	private static void RefreshStatusWords()
	{
		foreach (Mod item in Mods.Where((Mod x) => x.Id != "shade" && x.Id != CarId))
		{
			string value;
			if (StateKeys.TryGetValue(item.Id, out value))
			{
				ShowStateWord(item, value);
			}
		}
	}

	private static string StatusText(string message)
	{
		if (string.IsNullOrEmpty(message))
		{
			return message;
		}
		if (message.IndexOf('\n') >= 0)
		{
			return string.Join("\n", message.Split('\n').Select(StatusText).ToArray());
		}
		string[] pathMessages = PathMessages;
		foreach (string text in pathMessages)
		{
			if (message.StartsWith(text, StringComparison.Ordinal))
			{
				return FormatUI(text + "{0}", message.Substring(text.Length));
			}
		}
		if (message.StartsWith("Copying ", StringComparison.Ordinal) && message.EndsWith(" ...", StringComparison.Ordinal) && message.Length > 12)
		{
			return FormatUI("Copying {0} ...", message.Substring(8, message.Length - 12));
		}
		if (message.StartsWith("Done: ", StringComparison.Ordinal))
		{
			Match match = Regex.Match(message, "^Done: (\\d+) file\\(s\\) in, (\\d+) taken out\\.(?: (\\d+) left alone \\(changed since install\\)\\.)?( You can close this and start the game\\.)?$");
			if (match.Success)
			{
				string text2 = ((UiIndex == 0) ? ("Installed  " + match.Groups[1].Value + "    •    Removed  " + match.Groups[2].Value) : FormatUI("Done: {0} file(s) in, {1} taken out.", match.Groups[1].Value, match.Groups[2].Value));
				if (match.Groups[3].Success)
				{
					text2 = text2 + " " + FormatUI("{0} left alone (changed since install).", match.Groups[3].Value);
				}
				if (UiIndex != 0 && match.Groups[4].Success)
				{
					text2 = text2 + " " + T("You can close this and start the game.");
				}
				return text2;
			}
		}
		return T(message);
	}

	private static T Find<T>(string name) where T : class
	{
		return W.FindName(name) as T;
	}

	private static Window BuildWindow()
	{
		W = (Window)XamlReader.Parse("\r\n<Window xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'\r\n        Title='VHO' Width='1000' Height='962' MinWidth='790' MinHeight='520' WindowStartupLocation='CenterScreen'\r\n        Background='#07040F' Foreground='#F4F1FF' FontFamily='Bahnschrift, Segoe UI' FontSize='15' UseLayoutRounding='True'\r\n        TextOptions.TextFormattingMode='Display'>\r\n  <Window.Resources>\r\n    <Style x:Key='RailPage' TargetType='RepeatButton'>\r\n      <Setter Property='Focusable' Value='False'/>\r\n      <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></Setter.Value></Setter>\r\n    </Style>\r\n    <Style TargetType='ScrollBar'>\r\n      <Setter Property='Background' Value='#000000'/>\r\n      <Setter Property='Width' Value='15'/>\r\n      <Setter Property='Template'><Setter.Value>\r\n        <ControlTemplate TargetType='ScrollBar'>\r\n          <Border Background='{TemplateBinding Background}'>\r\n            <Track x:Name='PART_Track' Orientation='{TemplateBinding Orientation}' IsDirectionReversed='True'>\r\n              <Track.DecreaseRepeatButton><RepeatButton x:Name='Less' Style='{StaticResource RailPage}' Command='ScrollBar.PageUpCommand'/></Track.DecreaseRepeatButton>\r\n              <Track.Thumb>\r\n                <Thumb Focusable='False'>\r\n                  <Thumb.Template>\r\n                    <ControlTemplate TargetType='Thumb'>\r\n                      <Border Background='Transparent' Padding='3'><Border x:Name='Grip' Background='#63567E' CornerRadius='4'/></Border>\r\n                      <ControlTemplate.Triggers>\r\n                        <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Grip' Property='Background' Value='#AD91E6'/></Trigger>\r\n                        <Trigger Property='IsDragging' Value='True'><Setter TargetName='Grip' Property='Background' Value='#67F7DF'/></Trigger>\r\n                      </ControlTemplate.Triggers>\r\n                    </ControlTemplate>\r\n                  </Thumb.Template>\r\n                </Thumb>\r\n              </Track.Thumb>\r\n              <Track.IncreaseRepeatButton><RepeatButton x:Name='More' Style='{StaticResource RailPage}' Command='ScrollBar.PageDownCommand'/></Track.IncreaseRepeatButton>\r\n            </Track>\r\n          </Border>\r\n          <ControlTemplate.Triggers>\r\n            <Trigger Property='Orientation' Value='Horizontal'>\r\n              <Setter TargetName='PART_Track' Property='IsDirectionReversed' Value='False'/>\r\n              <Setter TargetName='Less' Property='Command' Value='ScrollBar.PageLeftCommand'/>\r\n              <Setter TargetName='More' Property='Command' Value='ScrollBar.PageRightCommand'/>\r\n            </Trigger>\r\n          </ControlTemplate.Triggers>\r\n        </ControlTemplate>\r\n      </Setter.Value></Setter>\r\n      <Style.Triggers>\r\n        <Trigger Property='Orientation' Value='Horizontal'>\r\n          <Setter Property='Width' Value='Auto'/><Setter Property='Height' Value='15'/>\r\n        </Trigger>\r\n      </Style.Triggers>\r\n    </Style>\r\n    <LinearGradientBrush x:Key='Hot' StartPoint='0,0' EndPoint='1,0'><GradientStop Color='#FF2BD6' Offset='0'/><GradientStop Color='#FF8A5B' Offset='1'/></LinearGradientBrush>\r\n    <LinearGradientBrush x:Key='RowSel' StartPoint='0,0' EndPoint='1,0'><GradientStop Color='#55FF2BD6' Offset='0'/><GradientStop Color='#22FF8A5B' Offset='0.6'/><GradientStop Color='#00FF8A5B' Offset='1'/></LinearGradientBrush>\r\n    <Style TargetType='Button'>\r\n      <Setter Property='Foreground' Value='#E6E1FA'/><Setter Property='Background' Value='#1C1533'/><Setter Property='BorderBrush' Value='#43357A'/>\r\n      <Setter Property='FontWeight' Value='SemiBold'/><Setter Property='FontSize' Value='14'/><Setter Property='Padding' Value='16,8'/>\r\n      <Setter Property='Margin' Value='0,0,6,0'/><Setter Property='Cursor' Value='Hand'/>\r\n      <Setter Property='Template'><Setter.Value>\r\n        <ControlTemplate TargetType='Button'>\r\n          <Border x:Name='b' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1.5' Padding='{TemplateBinding Padding}' CornerRadius='4'>\r\n            <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>\r\n          </Border>\r\n          <ControlTemplate.Triggers>\r\n            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='BorderBrush' Value='#FF2BD6'/></Trigger>\r\n            <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.35'/></Trigger>\r\n          </ControlTemplate.Triggers>\r\n        </ControlTemplate>\r\n      </Setter.Value></Setter>\r\n    </Style>\r\n    <Style x:Key='Primary' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>\r\n      <Setter Property='Background' Value='{StaticResource Hot}'/><Setter Property='BorderBrush' Value='#FFC2F1'/>\r\n      <Setter Property='Foreground' Value='#12061F'/><Setter Property='FontWeight' Value='Bold'/><Setter Property='FontSize' Value='15'/><Setter Property='Padding' Value='24,9'/>\r\n    </Style>\r\n    <Style x:Key='TabOn' TargetType='Button' BasedOn='{StaticResource {x:Type Button}}'>\r\n      <Setter Property='Background' Value='{StaticResource Hot}'/><Setter Property='BorderBrush' Value='#FFC2F1'/><Setter Property='Foreground' Value='#12061F'/><Setter Property='FontWeight' Value='Bold'/>\r\n    </Style>\r\n    <Style x:Key='MapChoice' TargetType='RadioButton'>\r\n      <Setter Property='Foreground' Value='#DED9EF'/>\r\n      <Setter Property='Cursor' Value='Hand'/>\r\n      <Setter Property='HorizontalContentAlignment' Value='Stretch'/>\r\n      <Setter Property='Margin' Value='0'/>\r\n      <Setter Property='Template'><Setter.Value>\r\n        <ControlTemplate TargetType='RadioButton'>\r\n          <Border x:Name='card' CornerRadius='5' Padding='10,6,10,6' Background='#1C1531' BorderThickness='1' BorderBrush='#3A3150'>\r\n            <Grid>\r\n              <Grid.ColumnDefinitions><ColumnDefinition Width='26'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>\r\n              <Grid Width='14' Height='14' HorizontalAlignment='Left' VerticalAlignment='Center'>\r\n                <Ellipse x:Name='ring' Stroke='#8A7FAC' StrokeThickness='1.5'/>\r\n                <Ellipse x:Name='dot' Margin='3' Fill='#36E2D0' Visibility='Collapsed'/>\r\n              </Grid>\r\n              <ContentPresenter Grid.Column='1' VerticalAlignment='Center'/>\r\n            </Grid>\r\n          </Border>\r\n          <ControlTemplate.Triggers>\r\n            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='card' Property='Background' Value='#251B40'/></Trigger>\r\n            <Trigger Property='IsChecked' Value='True'>\r\n              <Setter TargetName='ring' Property='Stroke' Value='#36E2D0'/>\r\n              <Setter TargetName='dot' Property='Visibility' Value='Visible'/>\r\n              <Setter TargetName='card' Property='Background' Value='#281E45'/>\r\n              <Setter TargetName='card' Property='BorderBrush' Value='#41CCBC'/>\r\n              <Setter Property='Foreground' Value='#FFFFFF'/>\r\n            </Trigger>\r\n            <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='card' Property='BorderBrush' Value='#36E2D0'/></Trigger>\r\n          </ControlTemplate.Triggers>\r\n        </ControlTemplate>\r\n      </Setter.Value></Setter>\r\n    </Style>\r\n    <Style x:Key='Fader' TargetType='Slider'>\r\n      <Setter Property='Height' Value='26'/><Setter Property='Cursor' Value='Hand'/>\r\n      <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Slider'>\r\n        <Grid Background='Transparent'>\r\n          <Border Height='4' CornerRadius='2' Background='#33284F' VerticalAlignment='Center' Margin='8,0'/>\r\n          <Track x:Name='PART_Track'>\r\n            <Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Grid Background='Transparent'><Border Height='4' CornerRadius='2' Background='#46E5D4' VerticalAlignment='Center' Margin='8,0,0,0'/></Grid></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton>\r\n            <Track.Thumb><Thumb Width='16' Height='16'><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse x:Name='dot' Fill='#F4F1FF' Stroke='#46E5D4' StrokeThickness='3'/><ControlTemplate.Triggers><Trigger Property='IsDragging' Value='True'><Setter TargetName='dot' Property='Stroke' Value='#A970FF'/></Trigger><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='dot' Property='Fill' Value='#FFFFFF'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>\r\n            <Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.IncreaseRepeatButton>\r\n          </Track>\r\n          <Border x:Name='ring' BorderBrush='Transparent' BorderThickness='1.5' CornerRadius='6'/>\r\n        </Grid>\r\n        <ControlTemplate.Triggers><Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='ring' Property='BorderBrush' Value='#6B5FA0'/></Trigger></ControlTemplate.Triggers>\r\n      </ControlTemplate></Setter.Value></Setter>\r\n    </Style>\r\n    <Style x:Key='Check' TargetType='CheckBox'>\r\n      <Setter Property='Cursor' Value='Hand'/><Setter Property='VerticalAlignment' Value='Center'/>\r\n      <Setter Property='Template'><Setter.Value>\r\n        <ControlTemplate TargetType='CheckBox'>\r\n          <Grid Width='24' Height='24' Background='Transparent'>\r\n            <Border x:Name='box' Background='#120C24' BorderBrush='#6B5FA0' BorderThickness='2' CornerRadius='3'/>\r\n            <Path x:Name='tick' Data='M5,12 L10,17 L19,7' Stroke='#12061F' StrokeThickness='3' StrokeStartLineCap='Round' StrokeEndLineCap='Round' Visibility='Collapsed'/>\r\n          </Grid>\r\n          <ControlTemplate.Triggers>\r\n            <Trigger Property='IsChecked' Value='True'>\r\n              <Setter TargetName='box' Property='Background' Value='{StaticResource Hot}'/><Setter TargetName='box' Property='BorderBrush' Value='#FFC2F1'/>\r\n              <Setter TargetName='tick' Property='Visibility' Value='Visible'/>\r\n            </Trigger>\r\n            <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='BorderBrush' Value='#FF2BD6'/></Trigger>\r\n          </ControlTemplate.Triggers>\r\n        </ControlTemplate>\r\n      </Setter.Value></Setter>\r\n    </Style>\r\n  </Window.Resources>\r\n  <Grid Background='#07040F'>\r\n    <Grid x:Name='Stage' Background='#07040F'>\r\n      <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='Auto'/><RowDefinition Height='*'/><RowDefinition Height='Auto'/></Grid.RowDefinitions>\r\n      <!-- the ViBECiTY night cruise across the top: a looping video (a still if the PC can't play it), music on top -->\r\n      <Grid x:Name='Head' Height='300' ClipToBounds='True' Background='#07040F'>\r\n        <!-- Keep all layers in design coordinates. The title and text stay sharp at desktop DPI. -->\r\n        <Viewbox x:Name='VML_TitleMedia' Stretch='Uniform' HorizontalAlignment='Center' VerticalAlignment='Center' IsHitTestVisible='False'>\r\n          <Grid Width='984' Height='300' ClipToBounds='True' UseLayoutRounding='False' TextOptions.TextFormattingMode='Ideal'>\r\n            <Image x:Name='HeadStill' Stretch='Fill' RenderOptions.BitmapScalingMode='HighQuality'/>\r\n            <MediaElement x:Name='HeadVideo' Stretch='Fill' LoadedBehavior='Manual' UnloadedBehavior='Stop' IsMuted='True' ScrubbingEnabled='False' RenderOptions.BitmapScalingMode='HighQuality'/>\r\n            <Rectangle HorizontalAlignment='Right' Width='595' Height='147' VerticalAlignment='Top'>\r\n              <Rectangle.Fill>\r\n                <RadialGradientBrush Center='0.54,0.24' GradientOrigin='0.54,0.24' RadiusX='0.56' RadiusY='0.72'>\r\n                  <GradientStop Color='#CF0A071C' Offset='0'/><GradientStop Color='#8A0A071C' Offset='0.63'/>\r\n                  <GradientStop Color='#000A071C' Offset='1'/>\r\n                </RadialGradientBrush>\r\n              </Rectangle.Fill>\r\n            </Rectangle>\r\n            <!-- A single right-aligned design surface keeps the V, seat and underline registered. -->\r\n            <Viewbox Width='318' Stretch='Uniform' HorizontalAlignment='Right' VerticalAlignment='Top' Margin='0,7,37,0'>\r\n              <Grid x:Name='ReleaseGroup' Width='360' Height='128'>\r\n                <TextBlock HorizontalAlignment='Center' VerticalAlignment='Top' Margin='0,1,0,0' Text='madvillainwill presents' FontFamily='Segoe UI' FontStyle='Italic' FontWeight='SemiBold' FontSize='13' Foreground='#FFCCE6'/>\r\n                <Border HorizontalAlignment='Right' VerticalAlignment='Top' Margin='0,1,6,0' BorderBrush='#FF66B5' BorderThickness='1.25' CornerRadius='3' Padding='5,1' Background='#D7160926' RenderTransformOrigin='0.5,0.5'>\r\n                  <Border.RenderTransform><RotateTransform Angle='-6'/></Border.RenderTransform>\r\n                  <TextBlock FontFamily='Consolas' FontWeight='Bold' FontSize='10.5' Foreground='#FFD2EA' Text='SiNCE &apos;22'/>\r\n                </Border>\r\n                <Grid x:Name='ShelfAnchor' Width='350' Height='19' HorizontalAlignment='Left' VerticalAlignment='Top' Margin='3,75,0,0'>\r\n                  <Border CornerRadius='2' Background='#AEE035B4'>\r\n                    <Border.Effect><DropShadowEffect Color='#E02DBB' BlurRadius='11' ShadowDepth='1' Direction='270' Opacity='.55'/></Border.Effect>\r\n                  </Border>\r\n                  <Border x:Name='ReleaseShelf' CornerRadius='2' BorderThickness='0,1,0,0' BorderBrush='#A9FFD3F7' SnapsToDevicePixels='True'>\r\n                    <Border.Background>\r\n                      <LinearGradientBrush StartPoint='0,0' EndPoint='1,0'>\r\n                        <GradientStop Color='#FF40AC' Offset='0'/><GradientStop Color='#CC1989' Offset='.36'/>\r\n                        <GradientStop Color='#A02BCB' Offset='.68'/><GradientStop Color='#7042D8' Offset='1'/>\r\n                      </LinearGradientBrush>\r\n                    </Border.Background>\r\n                    <StackPanel Orientation='Horizontal' Margin='59,0,1,1' VerticalAlignment='Center' HorizontalAlignment='Center'>\r\n                      <TextBlock x:Name='HeaderRelease' VerticalAlignment='Center' Foreground='White' FontFamily='Consolas' FontWeight='Bold' FontSize='14'/>\r\n                      <Border Width='1' Height='12' Margin='10,0' VerticalAlignment='Center' Background='#AFFFFFFF'/>\r\n                      <TextBlock VerticalAlignment='Center' Foreground='#FFF8FF' FontFamily='Yu Gothic UI, Meiryo UI, MS Gothic' FontWeight='Bold' FontSize='12.5' Text='ドリフト・ラボ'/>\r\n                    </StackPanel>\r\n                  </Border>\r\n                </Grid>\r\n                <Canvas x:Name='LogoCanvas'/>\r\n              </Grid>\r\n            </Viewbox>\r\n            <Canvas x:Name='RoadOverlay' Width='984' Height='300'/>\r\n          </Grid>\r\n        </Viewbox>\r\n        <Border HorizontalAlignment='Left' VerticalAlignment='Bottom' Margin='14,0,0,10' Background='#B3070410' CornerRadius='3' Padding='8,3' IsHitTestVisible='False'>\r\n          <TextBlock x:Name='VerTag' FontSize='12' FontWeight='SemiBold' Foreground='#E6E1FA'/>\r\n        </Border>\r\n        <StackPanel Orientation='Horizontal' HorizontalAlignment='Right' VerticalAlignment='Bottom' Margin='0,0,10,8'>\r\n          <ComboBox x:Name='VML_Language' Width='155' MinHeight='27' FontFamily='Segoe UI, Yu Gothic UI, Microsoft YaHei UI' FontSize='12.5'\r\n                    Foreground='#F5F1FF' Background='#E5110920' Cursor='Hand' Margin='0,0,7,0' VerticalContentAlignment='Center'>\r\n            <ComboBox.ItemContainerStyle>\r\n              <Style TargetType='ComboBoxItem'>\r\n                <Setter Property='Padding' Value='11,5'/>\r\n                <Setter Property='Foreground' Value='#E4DDF9'/>\r\n                <Setter Property='Template'><Setter.Value>\r\n                  <ControlTemplate TargetType='ComboBoxItem'>\r\n                    <Border x:Name='itemFrame' Background='Transparent' Padding='{TemplateBinding Padding}'>\r\n                      <ContentPresenter/>\r\n                    </Border>\r\n                    <ControlTemplate.Triggers>\r\n                      <Trigger Property='IsSelected' Value='True'>\r\n                        <Setter Property='Foreground' Value='#70FFED'/>\r\n                        <Setter TargetName='itemFrame' Property='Background' Value='#27203A'/>\r\n                      </Trigger>\r\n                      <Trigger Property='IsHighlighted' Value='True'>\r\n                        <Setter TargetName='itemFrame' Property='Background' Value='#553A87'/>\r\n                      </Trigger>\r\n                    </ControlTemplate.Triggers>\r\n                  </ControlTemplate>\r\n                </Setter.Value></Setter>\r\n              </Style>\r\n            </ComboBox.ItemContainerStyle>\r\n            <ComboBox.Template>\r\n              <ControlTemplate TargetType='ComboBox'>\r\n                <Grid>\r\n                  <ToggleButton Focusable='False' ClickMode='Press' IsChecked='{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent}, Mode=TwoWay}'>\r\n                    <ToggleButton.Template><ControlTemplate TargetType='ToggleButton'>\r\n                      <Border x:Name='langFrame' Background='#E5110920' BorderBrush='#75629C' BorderThickness='1.5' CornerRadius='4'/>\r\n                      <ControlTemplate.Triggers>\r\n                        <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='langFrame' Property='BorderBrush' Value='#BC8BFF'/></Trigger>\r\n                        <Trigger Property='IsChecked' Value='True'><Setter TargetName='langFrame' Property='BorderBrush' Value='#54E8DC'/></Trigger>\r\n                      </ControlTemplate.Triggers>\r\n                    </ControlTemplate></ToggleButton.Template>\r\n                  </ToggleButton>\r\n                  <Grid IsHitTestVisible='False' Margin='10,3,10,3'>\r\n                    <Grid.ColumnDefinitions><ColumnDefinition Width='24'/><ColumnDefinition Width='*'/><ColumnDefinition Width='12'/></Grid.ColumnDefinitions>\r\n                    <Grid Width='14' Height='14' HorizontalAlignment='Left'>\r\n                      <Ellipse Stroke='#56E3D4' StrokeThickness='1.2'/>\r\n                      <Ellipse Width='6' Stroke='#56E3D4' StrokeThickness='1'/>\r\n                      <Path Stroke='#56E3D4' Data='M1,7 L13,7'/>\r\n                    </Grid>\r\n                    <ContentPresenter Grid.Column='1' VerticalAlignment='Center' Content='{TemplateBinding SelectionBoxItem}'/>\r\n                    <Path Grid.Column='2' HorizontalAlignment='Right' VerticalAlignment='Center' Data='M0,0 L4,4 L8,0' Stroke='#C4A2FF' StrokeThickness='1.6'/>\r\n                  </Grid>\r\n                  <Border x:Name='kbd' IsHitTestVisible='False' CornerRadius='4' BorderThickness='1.5' BorderBrush='Transparent'/>\r\n                  <Popup x:Name='PART_Popup' Placement='Bottom' AllowsTransparency='True' Focusable='False'\r\n                         IsOpen='{TemplateBinding IsDropDownOpen}' PopupAnimation='None'>\r\n                    <Border MinWidth='{TemplateBinding ActualWidth}' Background='#130D24' BorderBrush='#7657B5' BorderThickness='1' CornerRadius='4' Padding='2'>\r\n                      <ScrollViewer MaxHeight='245' VerticalScrollBarVisibility='Auto'>\r\n                        <ItemsPresenter KeyboardNavigation.DirectionalNavigation='Contained'/>\r\n                      </ScrollViewer>\r\n                    </Border>\r\n                  </Popup>\r\n                </Grid>\r\n                <ControlTemplate.Triggers>\r\n                  <Trigger Property='IsKeyboardFocusWithin' Value='True'><Setter TargetName='kbd' Property='BorderBrush' Value='#54E8DC'/></Trigger>\r\n                </ControlTemplate.Triggers>\r\n              </ControlTemplate>\r\n            </ComboBox.Template>\r\n          </ComboBox>\r\n          <Button x:Name='MusicBtn' Style='{StaticResource {x:Type Button}}' Padding='10,4' Margin='0' FontSize='12' Background='#D4070410'/>\r\n        </StackPanel>\r\n      </Grid>\r\n      <Border Grid.Row='1' Margin='18,7,18,0' Background='#091B26' BorderBrush='#227D83' BorderThickness='1' CornerRadius='5' Padding='11,6'>\r\n      <Grid>\r\n        <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>\r\n        <StackPanel VerticalAlignment='Center'>\r\n          <TextBlock x:Name='QuickGuide' FontSize='13.5' FontWeight='SemiBold' Foreground='#A7F7EC' TextWrapping='Wrap' Text='All resolutions   ·   User Interface Scale 66%   ·   Both safe zone sliders all the way left'/>\r\n          <TextBlock x:Name='Status' FontSize='13.5' Margin='0,2,0,0' Foreground='#FFF1CB' TextWrapping='Wrap' MaxHeight='64' Visibility='Collapsed'/>\r\n        </StackPanel>\r\n        <TextBlock Grid.Column='1' Margin='12,0,0,0' VerticalAlignment='Center' FontSize='14' FontWeight='SemiBold'>\r\n          <Hyperlink x:Name='GuideLink' NavigateUri='https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL' Foreground='#73EEE1'><Run x:Name='GuideLabel'/></Hyperlink><Run Text='     '/>\r\n          <Hyperlink x:Name='NotesLink' Foreground='#C7A7FF' NavigateUri='https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/releases/latest'><Run x:Name='NotesLabel'/> ↗</Hyperlink>\r\n        </TextBlock>\r\n      </Grid></Border>\r\n      <Border VerticalAlignment='Top' Grid.Row='2' Margin='18,7,18,0' Background='#F20C0818' BorderBrush='#3A2C63' BorderThickness='1.5' CornerRadius='4'>\r\n        <Grid>\r\n          <Grid.RowDefinitions><RowDefinition Height='Auto'/><RowDefinition Height='*'/></Grid.RowDefinitions>\r\n          <Border Background='#55000000' BorderBrush='#2E2550' BorderThickness='0,0,0,1.5' CornerRadius='3,3,0,0' Padding='9,8'>\r\n            <WrapPanel x:Name='Tabs'/>\r\n          </Border>\r\n          <ScrollViewer x:Name='ListScroll' Grid.Row='1' VerticalScrollBarVisibility='Auto'><StackPanel x:Name='List' Margin='6,2,6,0'/></ScrollViewer>\r\n          <ScrollViewer x:Name='ToolsScroll' Grid.Row='1' Visibility='Collapsed' VerticalScrollBarVisibility='Auto'><StackPanel x:Name='Tools' Margin='18,14,18,12'>\r\n      <Border Margin='0,0,0,14' Background='#140F24' BorderBrush='#403258' BorderThickness='1' CornerRadius='6' Padding='16,10,10,10'>\r\n        <Grid>\r\n          <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>\r\n          <StackPanel VerticalAlignment='Center'>\r\n            <TextBlock x:Name='VML_Directions' Text='HUD SETUP' FontSize='15' FontWeight='Bold' Foreground='#5FF6FF'/>\r\n            <TextBlock x:Name='VML_One' FontSize='14.5' Foreground='#F4F1FF' Margin='0,6,0,0' TextWrapping='Wrap'><Run Text='1.' Foreground='#C9A6FF' FontWeight='Bold'/> Set User Interface Scale to <Run Text='66%' FontWeight='Bold'/>.</TextBlock>\r\n            <TextBlock x:Name='VML_Two' FontSize='14.5' Foreground='#F4F1FF' Margin='0,3,0,0' TextWrapping='Wrap'><Run Text='2.' Foreground='#C9A6FF' FontWeight='Bold'/> Move both safe zone sliders <Run Text='all the way left' FontWeight='Bold'/>.</TextBlock>\r\n            <TextBlock x:Name='VML_Three' FontSize='14.5' Foreground='#F4F1FF' Margin='0,3,0,0' TextWrapping='Wrap'><Run Text='3.' Foreground='#C9A6FF' FontWeight='Bold'/> Turn on <Run Text='Drift Radar' FontWeight='Bold'/> and <Run Text='Speedometer' FontWeight='Bold'/> to see them.</TextBlock>\r\n            <TextBlock FontSize='12.5' Foreground='#9A92BA' Margin='0,8,0,0' TextWrapping='Wrap'><Run x:Name='VML_Contact' Text='Feedback  '/><Hyperlink x:Name='Mail' NavigateUri='mailto:will@vibecheckcarclub.net' Foreground='#5FF6FF'>will@vibecheckcarclub.net</Hyperlink></TextBlock>\r\n          </StackPanel>\r\n          <!-- VIBUNNY lying on the card's bottom edge, blowing hearts -->\r\n          <Grid x:Name='VML_Art' Grid.Column='1' Width='231' Height='113' VerticalAlignment='Bottom' Margin='12,0,0,-13' IsHitTestVisible='False'>\r\n            <Canvas x:Name='Hearts' ClipToBounds='False'/>\r\n            <Image x:Name='BunnyLie' Stretch='Uniform' RenderOptions.BitmapScalingMode='HighQuality'/>\r\n          </Grid>\r\n        </Grid>\r\n      </Border>\r\n            <TextBlock Text='GAME FOLDER' FontSize='12' FontWeight='Bold' Foreground='#8E86A8'/>\r\n            <TextBlock x:Name='GamePath' FontSize='13' Foreground='#E6E1FA' Margin='0,4,0,8' TextWrapping='Wrap'/>\r\n            <Button x:Name='PickGame' Style='{StaticResource {x:Type Button}}' HorizontalAlignment='Left' Content='Pick the game folder...'/>\r\n            <TextBlock Text='Select forzahorizon6.exe or gamelaunchhelper.exe in the Content folder.' FontSize='12' Foreground='#8E86A8' Margin='2,6,0,22' TextWrapping='Wrap'/>\r\n            <TextBlock x:Name='InstalledCheck' FontSize='13' Foreground='#82E8DA' Margin='0,0,0,16' TextWrapping='Wrap'/>\r\n            <TextBlock Text='SCREEN SHAPE' FontSize='12' FontWeight='Bold' Foreground='#8E86A8'/>\r\n            <TextBlock x:Name='ScreenName' FontSize='13' Foreground='#E6E1FA' Margin='0,4,0,0' TextWrapping='Wrap'/>\r\n            <TextBlock FontSize='12' Foreground='#8E86A8' Margin='2,6,0,22' TextWrapping='Wrap'\r\n                       Text='The compass, telemetry and My Cars header fit your main display.'/>\r\n            <Button x:Name='RemoveAll' Style='{StaticResource {x:Type Button}}' HorizontalAlignment='Left' Content='Remove installed mods' Foreground='#F29AC8'/>\r\n            <TextBlock Text='Restores available backups and keeps files changed since installation.' FontSize='12' Foreground='#8E86A8' Margin='2,6,0,22' TextWrapping='Wrap'/>\r\n            <TextBlock Text='USING OTHER MODS?' FontSize='12' FontWeight='Bold' Foreground='#8E86A8'/>\r\n            <TextBlock FontSize='13' Foreground='#C9C2E6' Margin='0,4,0,18' TextWrapping='Wrap' Text='Keep your MediaPC folder intact. If VHO flags a conflict, back up the named file and restore it with the mod that installed it. Leave unrelated files alone.'/>\r\n            <TextBlock Text='HUD EXTRAS' FontSize='12' FontWeight='Bold' Foreground='#8E86A8'/>\r\n            <TextBlock FontSize='12.5' Foreground='#C9C2E6' Margin='0,4,0,0' TextWrapping='Wrap'\r\n                       Text='The HUD also changes menus, night lighting and start music. Keep the installer with its backups and install record.'/>\r\n          </StackPanel></ScrollViewer>\r\n        </Grid>\r\n      </Border>\r\n      <Grid Grid.Row='3' Margin='18,9,18,12'>\r\n        <Grid.ColumnDefinitions><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>\r\n        <Border Background='#060B15' BorderThickness='1' BorderBrush='#27354A' CornerRadius='5' Padding='11,7,4,6'>\r\n          <DockPanel>\r\n            <StackPanel DockPanel.Dock='Top' Orientation='Horizontal' Margin='1,0,0,4'>\r\n              <TextBlock Text='&gt;_' FontFamily='Consolas' Foreground='#40EADA' FontSize='14' FontWeight='Bold'/>\r\n              <TextBlock x:Name='LogTitle' Text='ACTIVITY' Foreground='#B8C9E5' FontWeight='Bold' FontSize='12' Margin='8,2,0,0'/>\r\n              <TextBlock x:Name='Info' Foreground='#9BA9C7' Margin='16,1,0,0' FontSize='13'/>\r\n            </StackPanel>\r\n            <ListBox x:Name='Activity' Height='58' Background='Transparent' BorderThickness='0' Foreground='#ADECD9' FontFamily='Consolas, Segoe UI' FontSize='13'\r\n                     ScrollViewer.HorizontalScrollBarVisibility='Disabled' ScrollViewer.VerticalScrollBarVisibility='Auto' ScrollViewer.CanContentScroll='True' HorizontalContentAlignment='Stretch'>\r\n              <ListBox.Template>\r\n                <ControlTemplate TargetType='ListBox'>\r\n                  <Border Background='#060B15'>\r\n                    <ScrollViewer HorizontalScrollBarVisibility='Disabled' VerticalScrollBarVisibility='Auto' CanContentScroll='True' Background='#060B15' Focusable='False'>\r\n                      <ItemsPresenter/>\r\n                    </ScrollViewer>\r\n                  </Border>\r\n                </ControlTemplate>\r\n              </ListBox.Template>\r\n              <ListBox.ItemContainerStyle>\r\n                <Style TargetType='ListBoxItem'>\r\n                  <Setter Property='Padding' Value='0'/><Setter Property='Focusable' Value='False'/>\r\n                  <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ListBoxItem'>\r\n                    <ContentPresenter/>\r\n                  </ControlTemplate></Setter.Value></Setter>\r\n                </Style>\r\n              </ListBox.ItemContainerStyle>\r\n            </ListBox>\r\n          </DockPanel>\r\n        </Border>\r\n        <StackPanel Grid.Column='1' Margin='15,0,0,0' VerticalAlignment='Center'>\r\n          <Button x:Name='ApplyBtn' Style='{StaticResource Primary}' Margin='0' Padding='18,10' MinWidth='196'/>\r\n          <TextBlock x:Name='ApplyHint' Margin='0,7,0,0' FontSize='12.5' TextAlignment='Center' Foreground='#BEB6D8' Text='Unchecked mods are removed.'/>\r\n        </StackPanel>\r\n      </Grid>\r\n    </Grid>\r\n    <Grid x:Name='BackupReview' Visibility='Collapsed' Background='#C8030210' KeyboardNavigation.TabNavigation='Cycle'>\r\n      <Border Background='#100B20' BorderBrush='#7755AE' BorderThickness='1.5' CornerRadius='10' Padding='24,21' Width='554' MaxHeight='560' HorizontalAlignment='Center' VerticalAlignment='Center'>\r\n       <ScrollViewer VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled' Focusable='False'>\r\n        <StackPanel>\r\n          <TextBlock x:Name='BackupTitle' FontSize='24' Foreground='White' FontWeight='Bold' TextWrapping='Wrap'/>\r\n          <TextBlock x:Name='BackupCopy' FontSize='16' Foreground='#67F7DF' TextWrapping='Wrap' Margin='0,12,0,8'/>\r\n          <TextBlock x:Name='BackupRestore' FontSize='14' Foreground='#DDD8EF' TextWrapping='Wrap'/>\r\n          <Expander x:Name='BackupDetails' Foreground='#D2C5FF' Margin='0,12,0,18'>\r\n            <ScrollViewer MaxHeight='150' VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled'>\r\n              <TextBlock x:Name='BackupFiles' FontSize='13' Foreground='#DDD8EF' TextWrapping='Wrap' Margin='5,6'/>\r\n            </ScrollViewer>\r\n          </Expander>\r\n          <WrapPanel HorizontalAlignment='Right'>\r\n            <Button x:Name='BackupCancel' Style='{StaticResource {x:Type Button}}' Padding='20,10' Margin='0,0,12,0'/>\r\n            <Button x:Name='BackupContinue' Style='{StaticResource Primary}' Padding='20,10' Margin='0'/>\r\n          </WrapPanel>\r\n        </StackPanel>\r\n       </ScrollViewer>\r\n      </Border>\r\n    </Grid>\r\n    <Grid x:Name='AdminPrompt' Visibility='Collapsed' Background='#C8030210' KeyboardNavigation.TabNavigation='Cycle'>\r\n      <Border Background='#100B20' BorderBrush='#7755AE' BorderThickness='1.5' CornerRadius='10' Padding='24,21' Width='516' HorizontalAlignment='Center' VerticalAlignment='Center'>\r\n        <StackPanel>\r\n          <TextBlock x:Name='AdminTitle' Text='Windows blocks the game folder' FontSize='24' Foreground='White' FontWeight='Bold' TextWrapping='Wrap'/>\r\n          <TextBlock x:Name='AdminCopy' FontSize='15' Foreground='#DDD8EF' TextWrapping='Wrap' Margin='0,8,0,18'/>\r\n          <Button x:Name='AdminCancel' Content='Cancel and return' Margin='0,0,0,8' Padding='10,11'/>\r\n          <Button x:Name='AdminSave' Content='Save and close' Margin='0,0,0,8' Padding='10,11'/>\r\n          <Button x:Name='AdminRun' Content='Save, close, run as admin' Style='{StaticResource Primary}' Margin='0' Padding='10,11'/>\r\n        </StackPanel>\r\n      </Border>\r\n    </Grid>\r\n    <Grid x:Name='TestPrompt' Visibility='Collapsed' Background='#C8030210' KeyboardNavigation.TabNavigation='Cycle'>\r\n      <Border Background='#100B20' BorderBrush='#7755AE' BorderThickness='1.5' CornerRadius='10' Padding='24,21' Width='516' HorizontalAlignment='Center' VerticalAlignment='Center'>\r\n        <StackPanel>\r\n          <TextBlock x:Name='PromptTitle' Text='Changes applied' FontSize='26' Foreground='White' FontWeight='Bold' TextWrapping='Wrap'/>\r\n          <TextBlock x:Name='PromptSummary' FontSize='15' Foreground='#67F7DF' TextWrapping='Wrap' Margin='0,6,0,18'/>\r\n          <Button x:Name='SaveClose' Content='Save and close' Margin='0,0,0,8' Padding='10,11'/>\r\n          <Button x:Name='KeepWorking' Content='Save and keep working' Margin='0,0,0,8' Padding='10,11'/>\r\n          <Button x:Name='LaunchGame' Content='Save and launch FH6 (as normal user)' Style='{StaticResource Primary}' Margin='0' Padding='10,11'/>\r\n        </StackPanel>\r\n      </Border>\r\n    </Grid>\r\n  </Grid>\r\n</Window>");
		PrepareLanguage();
		WireControls();
		W.Title = "ViBECHECK HORiZON OVERHAUL   ·   VHO v1.0 (beta) build49";
		Rect workArea = SystemParameters.WorkArea;
		W.MinWidth = Math.Min(W.MinWidth, workArea.Width - 16.0);
		W.MinHeight = Math.Min(W.MinHeight, workArea.Height - 16.0);
		W.Width = Math.Min(W.Width, workArea.Width - 16.0);
		W.Height = Math.Min(W.Height, workArea.Height - 16.0);
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		BuildLook(executingAssembly);
		AddRow(PresetPanel());
		AddRow(CustomizerPanel());
		AddRow(FadePanel(false));
		AddRow(MenusPanel());
		AddRow(FadePanel(true));
		AddRow(CarRow("tails"));
		AddRow(CarRow("interiors"));
		foreach (Mod m in Mods.Where((Mod x) => x.Id != "shade" && x.Id != CarId).OrderBy(Rank))
		{
			if (m.Id == "corvettelcd")
			{
				AddRow(Section("CUSTOM", "MORE CAR OPTIONS"));
			}
			Border row = new Border
			{
				CornerRadius = new CornerRadius(4.0),
				Padding = new Thickness(12.0, 9.0, 14.0, 9.0),
				Margin = new Thickness(0.0, 0.0, 0.0, 4.0),
				Background = Brushes.Transparent,
				Cursor = Cursors.Hand,
				Tag = TabOf(m)
			};
			row.Padding = new Thickness(12.0, 6.0, 14.0, 6.0);
			row.Margin = new Thickness(0.0, 0.0, 0.0, 1.0);
			Grid grid = new Grid();
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			CheckBox cb = new CheckBox
			{
				Style = (Style)W.FindResource("Check")
			};
			StackPanel stackPanel = new StackPanel();
			stackPanel.Margin = new Thickness(14.0, 0.0, 16.0, 0.0);
			StackPanel stackPanel2 = stackPanel;
			TextBlock title = new TextBlock
			{
				FontSize = 16.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = Brush("#F4F1FF")
			};
			title.TextWrapping = TextWrapping.Wrap;
			Run titleRun = new Run();
			title.Inlines.Add(titleRun);
			UiText(delegate
			{
				titleRun.Text = T(m.Title);
				AutomationProperties.SetName(cb, titleRun.Text);
				if (m.Untested)
				{
					title.ToolTip = T("Not tried in game yet");
				}
			});
			if (m.Untested)
			{
				title.Inlines.Add(new Run(" *")
				{
					FontSize = 14.0,
					Foreground = Brush("#C9A6FF")
				});
			}
			stackPanel2.Children.Add(title);
			TextBlock description = new TextBlock
			{
				FontSize = 13.5,
				Foreground = Brush("#BEB3DB"),
				TextWrapping = TextWrapping.Wrap,
				Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
			};
			Action action = delegate
			{
				description.Text = ((m.Disk != null) ? Localized("mod." + m.Id, m.Blurb) : (((m.RestoreOnly && m.Id == "loadvideo") ? T("Turn off Loading videos for the VHO guides. Reinstalling videos needs the original pack.") : (m.RestoreOnly ? T("Installed earlier. Uncheck to remove. Reinstalling needs the video pack.") : Localized((m.Id == "quietboot") ? "mod.quietblank" : (((m.Id == "huda" || m.Id == "left4") ? "bundle." : "mod.") + m.Id), m.Blurb)))));
			};
			UiText(action);
			CustomViews.Add(action);
			stackPanel2.Children.Add(description);
			if (m.Warn != null)
			{
				TextBlock warning = new TextBlock
				{
					FontSize = 12.5,
					FontWeight = FontWeights.SemiBold,
					Foreground = Brush("#FFC24D"),
					TextWrapping = TextWrapping.Wrap,
					Margin = new Thickness(0.0, 3.0, 0.0, 0.0)
				};
				UiText(delegate
				{
					warning.Text = Localized("warn." + m.Id, m.Warn);
				});
				stackPanel2.Children.Add(warning);
			}
			TextBlock textBlock = new TextBlock();
			textBlock.FontSize = 13.0;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			textBlock.TextAlignment = TextAlignment.Right;
			textBlock.Width = 150.0;
			textBlock.TextWrapping = TextWrapping.Wrap;
			TextBlock textBlock2 = textBlock;
			Grid.SetColumn(stackPanel2, 1);
			Grid.SetColumn(textBlock2, 2);
			grid.Children.Add(cb);
			grid.Children.Add(stackPanel2);
			grid.Children.Add(textBlock2);
			row.Child = grid;
			row.DataContext = m;
			row.MouseEnter += delegate
			{
				row.Background = (Brush)W.FindResource("RowSel");
			};
			row.MouseLeave += delegate
			{
				row.Background = Brushes.Transparent;
			};
			row.MouseLeftButtonUp += delegate
			{
				if (!cb.IsMouseOver)
				{
					cb.IsChecked = cb.IsChecked != true;
				}
			};
			Find<StackPanel>("List").Children.Add(row);
			Checks[m.Id] = cb;
			States[m.Id] = textBlock2;
			if (m.Id == "splash")
			{
				AddRow(SplashPanel());
			}
			if (m.Id == "logo")
			{
				AddRow(SpinnerPanel());
				AddRow(PicturesPanel());
			}
			if (m.Disk != null)
			{
				AddRow(VideoPanel(m.Id));
			}
			Mod mm = m;
			cb.Checked += delegate
			{
				foreach (Mod item in Mods.Where((Mod n) => n != mm && mm.Excl != null && n.Excl == mm.Excl))
				{
					Checks[item.Id].IsChecked = false;
				}
				UpdateButton();
			};
			cb.Unchecked += delegate
			{
				UpdateButton();
			};
		}
		WireAdmin();
		Find<StackPanel>("Tools").Children.Insert(1, ConfigPanel());
		Find<Button>("ApplyBtn").Click += delegate
		{
			Run((from mod in Mods
				where VisibleOption(mod) && Checks[mod.Id].IsChecked == true
				select mod.Id).ToList());
		};
		Find<Button>("RemoveAll").Click += delegate
		{
			if (Root != null && MessageBox.Show(W, T("Remove all installed mods and restore available backups?"), T("Remove installed mods"), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes)
			{
				Run(new List<string>());
			}
		};
		Find<Button>("PickGame").Click += delegate
		{
			PickGame();
		};
		ShowScreens();
		TraceActivity(T("Close FH6 before applying changes."));
		if (Headless || TestMode)
		{
			FirstLook();
			return W;
		}
		ShowTab("HUD");
		Find<Grid>("Stage").IsEnabled = false;
		SetStatus("Checking game and backups");
		EventHandler shown = null;
		shown = delegate
		{
			W.ContentRendered -= shown;
			W.Dispatcher.BeginInvoke((Action)delegate
			{
				FirstLook();
				Find<Grid>("Stage").IsEnabled = true;
				if (HeadMedia != null)
				{
					HeadMedia();
				}
			}, DispatcherPriority.Background);
		};
		W.ContentRendered += shown;
		return W;
	}

	private static void FirstLook()
	{
		Refresh(true);
		ShowTab("HUD");
		Suggest();
		BringPicks();
	}

	private static void BuildLook(Assembly asm)
	{
		SetupHead(asm);
		List<BitmapSource> list = new List<BitmapSource>();
		foreach (string item in from n in asm.GetManifestResourceNames()
			where n.StartsWith("bny:lie_art:")
			orderby n
			select n)
		{
			using (Stream streamSource = asm.GetManifestResourceStream(item))
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = streamSource;
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				list.Add(bitmapImage);
			}
		}
		BigBunny = list.ToArray();
		if (BigBunny.Length > 0)
		{
			GuidePose = new PoseTrack(Find<Image>("BunnyLie"), BigBunny);
		}
		Logo = new DanceLogo(Find<Canvas>("LogoCanvas"), Find<Canvas>("RoadOverlay"));
		List<BitmapSource> list2 = new List<BitmapSource>();
		foreach (string item2 in from n in asm.GetManifestResourceNames()
			where n.StartsWith("bny:shelf_art:")
			orderby n
			select n)
		{
			using (Stream streamSource2 = asm.GetManifestResourceStream(item2))
			{
				BitmapImage bitmapImage2 = new BitmapImage();
				bitmapImage2.BeginInit();
				bitmapImage2.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage2.StreamSource = streamSource2;
				bitmapImage2.EndInit();
				bitmapImage2.Freeze();
				list2.Add(bitmapImage2);
			}
		}
		if (list2.Count != 0)
		{
			Thickness margin = Find<Grid>("ShelfAnchor").Margin;
			Image image = new Image();
			image.Width = 80.325;
			image.Height = 119.0;
			image.Stretch = Stretch.Fill;
			image.IsHitTestVisible = false;
			Image image2 = image;
			RenderOptions.SetBitmapScalingMode(image2, BitmapScalingMode.HighQuality);
			Canvas.SetLeft(image2, margin.Left + 26.5 - 36.547875000000005);
			Canvas.SetTop(image2, margin.Top - 69.54062499999999);
			image2.Effect = new DropShadowEffect
			{
				Direction = 270.0,
				ShadowDepth = 1.3,
				BlurRadius = 2.7,
				Color = Color.FromRgb(35, 6, 47),
				Opacity = 0.6
			};
			Find<Canvas>("LogoCanvas").Children.Add(image2);
			ShelfPose = new PoseTrack(image2, list2.ToArray());
		}
		LoadCues(asm);
		if (!Headless)
		{
			W.ContentRendered += delegate
			{
				Logo.Start(() => Music, SetBunnies);
			};
			W.Closed += delegate
			{
				Logo.Stop();
			};
		}
		else
		{
			Logo.Frame(SampleTime, -1.0);
		}
		Find<Hyperlink>("Mail").RequestNavigate += delegate(object s, RequestNavigateEventArgs e)
		{
			try
			{
				Process.Start(e.Uri.AbsoluteUri);
			}
			catch
			{
			}
		};
		SetBunnies(Headless ? (SampleTime + 1.0) : 1.0);
	}

	private static string Unpack(Assembly asm, string res, string name)
	{
		using (Stream stream = asm.GetManifestResourceStream(res))
		{
			if (stream == null)
			{
				return null;
			}
			string text = System.IO.Path.Combine(MediaDir, name);
			try
			{
				if (!File.Exists(text) || new FileInfo(text).Length != stream.Length)
				{
					Directory.CreateDirectory(MediaDir);
					string text2 = text + ".tmp";
					using (FileStream destination = File.Create(text2))
					{
						stream.CopyTo(destination);
					}
					if (File.Exists(text))
					{
						File.Delete(text);
					}
					File.Move(text2, text);
				}
				return text;
			}
			catch
			{
				return null;
			}
		}
	}

	private static void SetupHead(Assembly asm)
	{
		Grid head = Find<Grid>("Head");
		Grid stage = Find<Grid>("Stage");
		stage.SizeChanged += delegate
		{
			double actualHeight = stage.ActualHeight;
			head.Height = Math.Min(stage.ActualWidth * 300.0 / 984.0, Math.Max(88.0, Math.Min(300.0, Math.Max(actualHeight - 543.0, Math.Min(actualHeight - 496.0, 174.0)))));
			Find<ListBox>("Activity").Height = ((actualHeight < 667.0) ? 39 : 58);
		};
		Find<TextBlock>("HeaderRelease").Text = "HORiZON OVERHAUL";
		Find<TextBlock>("VerTag").Text = "VHO v1.0 (beta) build49";
		using (Stream stream = asm.GetManifestResourceStream("hdr:still.jpg"))
		{
			if (stream != null)
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = stream;
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				Find<Image>("HeadStill").Source = bitmapImage;
			}
		}
		Button btn = Find<Button>("MusicBtn");
		if (Headless)
		{
			UiText(delegate
			{
				btn.Content = T("MUSIC ON");
			});
			return;
		}
		MusicOn = !File.Exists(MusicOffFile);
		W.Closed += delegate
		{
			Gone = true;
			Find<MediaElement>("HeadVideo").Close();
			if (Music != null)
			{
				Music.Close();
			}
		};
		UiText(delegate
		{
			btn.Content = T(MusicOn ? "MUSIC ON" : "MUSIC OFF");
		});
		btn.Click += delegate
		{
			MusicOn = !MusicOn;
			btn.Content = T(MusicOn ? "MUSIC ON" : "MUSIC OFF");
			if (Music != null)
			{
				if (MusicOn)
				{
					Music.Play();
				}
				else
				{
					Music.Pause();
				}
			}
			try
			{
				if (MusicOn)
				{
					File.Delete(MusicOffFile);
				}
				else
				{
					Directory.CreateDirectory(System.IO.Path.GetDirectoryName(MusicOffFile));
					File.WriteAllText(MusicOffFile, "off");
				}
			}
			catch
			{
			}
		};
		HeadMedia = delegate
		{
			Task.Run(delegate
			{
				string vp = Unpack(asm, "hdr:cruise.mp4", "cruise-" + BuildNumber + ".mp4");
				string mp = Unpack(asm, "hdr:music.mp3", "music.mp3");
				W.Dispatcher.BeginInvoke((Action)delegate
				{
					StartMedia(vp, mp);
				});
			});
		};
	}

	private static void StartMedia(string vp, string mp)
	{
		if (Gone)
		{
			return;
		}
		MediaElement vid = Find<MediaElement>("HeadVideo");
		if (vp != null)
		{
			vid.MediaEnded += delegate
			{
				vid.Position = TimeSpan.Zero;
				vid.Play();
			};
			vid.MediaFailed += delegate
			{
				vid.Visibility = Visibility.Collapsed;
			};
			vid.Source = new Uri(vp);
			vid.Play();
		}
		else
		{
			vid.Visibility = Visibility.Collapsed;
		}
		if (mp == null)
		{
			Find<Button>("MusicBtn").Visibility = Visibility.Collapsed;
			return;
		}
		MediaPlayer mediaPlayer = new MediaPlayer();
		mediaPlayer.Volume = 0.11;
		Music = mediaPlayer;
		Music.MediaEnded += delegate
		{
			Music.Position = TimeSpan.Zero;
			Music.Play();
		};
		Music.Open(new Uri(mp));
		if (MusicOn)
		{
			Music.Play();
		}
	}

	private static void BlowKisses()
	{
		Canvas c = Find<Canvas>("Hearts");
		Image image = Find<Image>("BunnyLie");
		if (c == null || image == null || image.ActualWidth < 1.0)
		{
			return;
		}
		double num = image.ActualWidth / 178.0;
		double num2 = 30.0 * num;
		double num3 = 54.0 * num;
		string[] array = new string[4] { "#FF3D9A", "#FF9AD8", "#C9A6FF", "#FF4FA8" };
		for (int i = 0; i < 3; i++)
		{
			TextBlock textBlock = new TextBlock();
			textBlock.Text = "♥";
			textBlock.FontSize = 13 + KissRng.Next(8);
			textBlock.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(array[KissRng.Next(array.Length)]));
			textBlock.Opacity = 0.0;
			TextBlock textBlock2 = textBlock;
			textBlock2.Effect = new DropShadowEffect
			{
				ShadowDepth = 0.0,
				BlurRadius = 6.0,
				Color = (Color)ColorConverter.ConvertFromString("#FF3D9A"),
				Opacity = 0.8
			};
			TranslateTransform translateTransform = new TranslateTransform();
			ScaleTransform scaleTransform = new ScaleTransform(0.5, 0.5);
			TransformGroup transformGroup = new TransformGroup();
			transformGroup.Children.Add(scaleTransform);
			transformGroup.Children.Add(translateTransform);
			textBlock2.RenderTransform = transformGroup;
			Canvas.SetLeft(textBlock2, num2 - 6.0);
			Canvas.SetTop(textBlock2, num3 - 12.0);
			c.Children.Add(textBlock2);
			TimeSpan value = TimeSpan.FromSeconds((double)i * 0.28);
			Duration duration = new Duration(TimeSpan.FromSeconds(1.9));
			double toValue = -15 - KissRng.Next(45);
			double toValue2 = -70 - KissRng.Next(45);
			DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames = new DoubleAnimationUsingKeyFrames();
			doubleAnimationUsingKeyFrames.BeginTime = value;
			DoubleAnimationUsingKeyFrames doubleAnimationUsingKeyFrames2 = doubleAnimationUsingKeyFrames;
			doubleAnimationUsingKeyFrames2.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.2))));
			doubleAnimationUsingKeyFrames2.KeyFrames.Add(new LinearDoubleKeyFrame(1.0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1.1))));
			doubleAnimationUsingKeyFrames2.KeyFrames.Add(new LinearDoubleKeyFrame(0.0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1.9))));
			TextBlock el = textBlock2;
			doubleAnimationUsingKeyFrames2.Completed += delegate
			{
				c.Children.Remove(el);
			};
			QuadraticEase quadraticEase = new QuadraticEase();
			quadraticEase.EasingMode = EasingMode.EaseOut;
			QuadraticEase easingFunction = quadraticEase;
			textBlock2.BeginAnimation(UIElement.OpacityProperty, doubleAnimationUsingKeyFrames2);
			translateTransform.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(0.0, toValue, duration)
			{
				BeginTime = value,
				EasingFunction = easingFunction
			});
			translateTransform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(0.0, toValue2, duration)
			{
				BeginTime = value,
				EasingFunction = easingFunction
			});
			scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(0.5, 1.2, duration)
			{
				BeginTime = value
			});
			scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(0.5, 1.2, duration)
			{
				BeginTime = value
			});
		}
	}

	private static void LoadCues(Assembly asm)
	{
		using (Stream stream = asm.GetManifestResourceStream("hdr:cues.json"))
		{
			if (stream == null)
			{
				return;
			}
			string text;
			using (StreamReader streamReader = new StreamReader(stream))
			{
				text = streamReader.ReadToEnd();
			}
			CultureInfo inv = CultureInfo.InvariantCulture;
			Func<string, double> func = (string v) => double.Parse(v, inv);
			Match match = Regex.Match(text, "\"period\":([\\d.]+),\"phase\":([\\d.]+)");
			List<double> list = new List<double>();
			List<int> list2 = new List<int>();
			List<double> list3 = new List<double>();
			int num = text.IndexOf("\"notes\"");
			int num2 = text.IndexOf("\"kicks\"");
			if (num >= 0)
			{
				foreach (Match item in Regex.Matches(text.Substring(num, ((num2 > num) ? num2 : text.Length) - num), "\\[([\\d.]+),(\\d+)\\]"))
				{
					list.Add(func(item.Groups[1].Value));
					list2.Add(int.Parse(item.Groups[2].Value));
				}
			}
			if (num2 >= 0)
			{
				int num3 = text.IndexOf('[', num2);
				int num4 = text.IndexOf(']', num3);
				string[] array = text.Substring(num3 + 1, num4 - num3 - 1).Split(',');
				foreach (string text2 in array)
				{
					if (text2.Trim().Length > 0)
					{
						list3.Add(func(text2.Trim()));
					}
				}
			}
			Logo.SetCues(list.ToArray(), list2.ToArray(), list3.ToArray(), match.Success ? func(match.Groups[1].Value) : 0.0, match.Success ? func(match.Groups[2].Value) : 0.0);
		}
	}

	private static void SetBunnies(double t)
	{
		if (BigBunny.Length > 0)
		{
			int num = ((Tab == "TOOLS") ? GuidePose.Draw(t) : (-1));
			if (!Headless && LastFrame >= 0 && LastFrame < 24 && num >= 24)
			{
				BlowKisses();
			}
			LastFrame = num;
		}
		if (ShelfPose != null)
		{
			ShelfPose.DrawSeated(t);
		}
	}

	private static string ScreenLabel(double a)
	{
		if (Math.Abs(a - 1.7777777777777777) < 0.03)
		{
			return T("Widescreen 16:9 (like 1920x1080 or 2560x1440)");
		}
		if (Math.Abs(a - 1.6) < 0.03)
		{
			return T("16:10 (like 1920x1200)");
		}
		if (a > 2.2 && a < 2.5)
		{
			return T("Ultrawide 21:9 (like 3440x1440 or 3840x1600)");
		}
		if (a > 3.4 && a < 3.7)
		{
			return T("Super ultrawide 32:9 (like 5120x1440)");
		}
		if (Math.Abs(a - 1.3333333333333333) < 0.03)
		{
			return T("4:3 (like 1600x1200)");
		}
		return FormatUI("Width {0}x the height", a.ToString("0.00", CultureInfo.InvariantCulture));
	}

	private static void ShowScreens()
	{
		Find<TextBlock>("ScreenName").Text = FormatUI("This monitor: {0}", ScreenLabel(MonitorAspect()));
	}

	private static string InstalledCheck()
	{
		if (Root == null)
		{
			return T("Not found yet.");
		}
		int num = StateKeys.Values.Count((string value) => value == "INSTALLED");
		return T("Installed") + "   " + num;
	}

	private static void ShowTab(string tab)
	{
		if (tab != "TOOLS" && !Groups.Contains(tab))
		{
			tab = "HUD";
		}
		if (Tab != tab)
		{
			Find<ScrollViewer>("ListScroll").ScrollToTop();
			Find<ScrollViewer>("ToolsScroll").ScrollToTop();
		}
		Tab = tab;
		WrapPanel wrapPanel = Find<WrapPanel>("Tabs");
		int num = 0;
		foreach (string t in Groups.Concat(new string[1] { "TOOLS" }))
		{
			List<Mod> mods = Mods;
			Func<Mod, bool> predicate = (Mod m) => TabOf(m) == t && VisibleOption(m);
			List<Mod> list = mods.Where(predicate).ToList();
			if (t != "TOOLS" && list.Count == 0)
			{
				continue;
			}
			int num2 = list.Where((Mod m) => Checks[m.Id].IsChecked == true).Select(CountAs).Distinct()
				.Count();
			if (num == wrapPanel.Children.Count)
			{
				Button button = new Button();
				button.Padding = new Thickness(12.0, 7.0, 12.0, 7.0);
				Button button2 = button;
				button2.Click += delegate(object sender, RoutedEventArgs e)
				{
					ShowTab((string)((Button)sender).Tag);
				};
				wrapPanel.Children.Add(button2);
			}
			Button button3 = (Button)wrapPanel.Children[num++];
			button3.Tag = t;
			button3.Content = T(t) + ((num2 > 0) ? (" (" + num2 + ")") : "");
			button3.Style = (Style)W.FindResource((t == tab) ? ((object)"TabOn") : ((object)typeof(Button)));
		}
		while (wrapPanel.Children.Count > num)
		{
			wrapPanel.Children.RemoveAt(num);
		}
		foreach (Border child in Find<StackPanel>("List").Children)
		{
			Mod mod = child.DataContext as Mod;
			child.Visibility = ((!((string)child.Tag == tab) || (mod != null && !HasRow(mod))) ? Visibility.Collapsed : Visibility.Visible);
		}
		Find<ScrollViewer>("ListScroll").Visibility = ((tab == "TOOLS") ? Visibility.Collapsed : Visibility.Visible);
		if (tab == "TOOLS")
		{
			Find<TextBlock>("InstalledCheck").Text = InstalledCheck();
		}
		Find<ScrollViewer>("ToolsScroll").Visibility = ((!(tab == "TOOLS")) ? Visibility.Collapsed : Visibility.Visible);
	}

	private static SolidColorBrush Brush(string c)
	{
		return (SolidColorBrush)new BrushConverter().ConvertFromString(c);
	}

	private static void Refresh(bool resetChecks)
	{
		Seen = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		try
		{
			RefreshAll(resetChecks);
		}
		catch (Exception ex)
		{
			if (!Busy(ex))
			{
				throw;
			}
			Find<Button>("RemoveAll").IsEnabled = Root != null && State.Keys.Any(InPlace);
			SetStatus(ex.Message);
		}
	}

	private static bool Mine(Mod m)
	{
		if (!Lost)
		{
			return m.Files.Any(State.ContainsKey);
		}
		return true;
	}

	private static bool OwnsHud(Mod m)
	{
		if (!Lost)
		{
			return m.Files.Any((string f) => f != "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml" && State.ContainsKey(f) && !Mods.Any((Mod n) => n != m && PackageOwner(n.Id) != m.Id && n.Files.Contains(f)));
		}
		return true;
	}

	private static void RefreshAll(bool resetChecks)
	{
		bool selecting = Selecting;
		Selecting = true;
		try
		{
			ReadStates(resetChecks);
		}
		finally
		{
			Selecting = selecting;
		}
		UpdateButton();
		if (Root == null)
		{
			SetStatus("Forza Horizon 6 wasn't found. Open TOOLS and pick the game folder.");
		}
		else
		{
			SetStatus(Lost ? "VHO's install record is missing. Choose Remove installed mods, then install again." : "Close FH6 before applying changes.");
		}
	}

	private static void ReadStates(bool resetChecks)
	{
		foreach (Mod m in Mods.Where((Mod x) => x.Id != "shade" && x.Id != CarId))
		{
			string text = Status(m);
			if (m.Id == "left4" && Root != null && (ActivePause() == "pause4" || ActivePause() == "fly4" || (GarageSelectedOnDisk() && text == "OFF")))
			{
				text = "UPDATE READY";
			}
			if ((m.Id == "huda" || m.Id == "left4") && Root != null)
			{
				Mod[] source = Mods.Where((Mod n) => n.Id != m.Id && n.Id != "pause4" && n.Id != "fly4" && PackageOwner(n.Id) == m.Id).ToArray();
				if (text == "INSTALLED" && source.Select(Status).Any((string t) => t != "INSTALLED"))
				{
					text = "PARTLY INSTALLED";
				}
				if (text == "OFF" && source.Where(Mine).Select(Status).Any((string t) => t == "INSTALLED" || t == "UPDATE READY" || t == "PARTLY INSTALLED"))
				{
					text = "UPDATE READY";
				}
			}
			StateKeys[m.Id] = text;
			ShowStateWord(m, text);
			TextBlock textBlock = States[m.Id];
			object c;
			switch (text)
			{
			default:
				c = "#FFD23F";
				break;
			case "OFF":
				c = "#8E86A8";
				break;
			case "INSTALLED":
			case "EXTERNAL MATCH":
				c = "#00D1C1";
				break;
			}
			textBlock.Foreground = Brush((string)c);
			if (!resetChecks || !VisibleOption(m))
			{
				continue;
			}
			CheckBox checkBox = Checks[m.Id];
			int value;
			if (!m.RestoreOnly)
			{
				if (!(m.Id == "splash") || !(text == "CHECK IMAGE"))
				{
					if (m.IsVehicle)
					{
						value = ((Vehicles[m.Id].Owned || text == "EXTERNAL MATCH") ? 1 : 0);
					}
					else
					{
						switch (text)
						{
						case "UPDATE READY":
						case "PARTLY INSTALLED":
							if (!((m.Id == "huda") ? OwnsHud(m) : Mine(m)) && !Mods.Any((Mod n) => n != m && PackageOwner(n.Id) == m.Id && Mine(n)))
							{
								goto default;
							}
							goto case "INSTALLED";
						default:
							if (!(text == "CHANGED BY THE GAME"))
							{
								value = ((text == "CHECK FILES" && m.Files.Any(State.ContainsKey)) ? 1 : 0);
								break;
							}
							goto case "INSTALLED";
						case "INSTALLED":
							value = 1;
							break;
						}
					}
				}
				else
				{
					value = (Splash.Any((string r) => State.ContainsKey(r)) ? 1 : 0);
				}
			}
			else
			{
				value = (Listed(m) ? 1 : 0);
			}
			checkBox.IsChecked = (byte)value != 0;
		}
		if (resetChecks)
		{
			PendingFade = SavedFade;
			ShowFade();
		}
		ReadCars();
		UpdateBackupLink();
		foreach (Action item in SplashViews.Values.Concat(CustomViews))
		{
			item();
		}
		ShowConfigs();
		Find<Button>("RemoveAll").IsEnabled = Root != null && (Lost || State.Keys.Any(InPlace) || Vehicles.Values.Any((Vehicle v) => v.Owned));
		Find<TextBlock>("GamePath").Text = Root ?? T("Not found yet.");
	}

	private static string PartlyText(Mod m)
	{
		if (m.IsVehicle || m.Id == "splash" || m.Excl == "pause" || m.Id == "afterhours")
		{
			return T("Partly installed");
		}
		Func<string, string> nm = (string p) => (!PartNames.ContainsKey(p)) ? ((!p.StartsWith("disk:")) ? p : "videos") : PartNames[p];
		List<IGrouping<string, string>> source = (from r in m.Files
			where m.Id != "huda" || (r != "mediapc/UI/Scenes/Anthem/A_Splash.xaml" && SceneOwner(r) == "")
			group r by nm(m.Src[r])).ToList();
		List<string> inn = (from g in source
			where g.All((string r) => FpFile(Target(r)) == FpMine(m, r))
			select g.Key).ToList();
		List<string> list = (from g in source
			select g.Key into n
			where !inn.Contains(n)
			select n).ToList();
		if (inn.Count == 0 || list.Count == 0)
		{
			return T("Partly installed");
		}
		if (list.Count > inn.Count)
		{
			return FormatUI("Only {0}", string.Join(", ", inn.Select(T)));
		}
		return FormatUI("In, except {0}", string.Join(", ", list.Select(T)));
	}

	private static void UpdateButton()
	{
		if (Selecting)
		{
			return;
		}
		List<string> selected = Packages(from m in Mods
			where VisibleOption(m) && Checks[m.Id].IsChecked == true
			select m.Id);
		IEnumerable<Mod> source = Mods.Where(Listed).Where(delegate(Mod m)
		{
			string text = Status(m);
			if (m.RestoreOnly)
			{
				if (Listed(m))
				{
					if (selected.Contains(m.Id))
					{
						return text == "UPDATE READY";
					}
					return true;
				}
				return false;
			}
			if (m.Id == "afterhours")
			{
				if (!selected.Contains(m.Id))
				{
					return GarageSelectedOnDisk();
				}
				return text != "INSTALLED";
			}
			if (m.Id == "huda" && Checks[m.Id].IsChecked != true && CarExtras.Any(State.ContainsKey))
			{
				return true;
			}
			if (m.IsVehicle)
			{
				if (!selected.Contains(m.Id))
				{
					return Vehicles[m.Id].Owned;
				}
				if (text != "INSTALLED")
				{
					return text != "EXTERNAL MATCH";
				}
				return false;
			}
			if (m.Excl == "hud" && Checks[m.Id].IsChecked != true)
			{
				switch (text)
				{
				case "OFF":
				case "GAME NOT FOUND":
					return false;
				default:
					return m.Files.Any((string f) => f != "mediapc/UI/Scenes/Anthem/A_Splash.xaml" && f != "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml" && f != "mediapc/UI/Scenes/Anthem/A_TuningOptions.xaml" && !TreeScenes.Contains(f) && f != "mediapc/UI/Scenes/Anthem/Loading.xaml" && State.ContainsKey(f) && !f.StartsWith("mediapc/UI/Textures/Data_Bound/Map_Brio_") && FpFile(Target(f)) == State[f]);
				case "INSTALLED":
					return true;
				}
			}
			if (selected.Contains(m.Id))
			{
				return text != "INSTALLED";
			}
			return (m.Excl == "pause") ? (ActivePause() == m.Id) : m.Files.Any((string f) => f != "mediapc/UI/Scenes/Anthem/A_Splash.xaml" && f != "mediapc/UI/Scenes/Anthem/Loading.xaml" && f != "mediapc/UI/Scenes/Anthem/A_PauseMenu.xaml" && State.ContainsKey(f) && (FpFile(Target(f)) == State[f] || !File.Exists(Target(f))) && (!(m.Id == "weather") || !(FpFile(Target(f)) == FpPart("drivatarsonly", f))) && (!(m.Id == "drivatars") || !(FpFile(Target(f)) == FpPart("weatheronly", f))));
		});
		HashSet<string> hashSet = new HashSet<string>(source.Select(CountAs));
		int num = hashSet.Count;
		if (num == 0 && Root != null && (Mods.Any((Mod m) => VisibleOption(m) && Checks[m.Id].IsChecked == true) ? (Status(Mods.First((Mod m) => m.Id == "shade")) != "INSTALLED") : ShadeOn))
		{
			num++;
		}
		bool flag = Checks["huda"].IsChecked == true && (PendingMap != SavedMap || PendingStyle != SavedStyle || PendingLayout != SavedLayout);
		if (flag && !hashSet.Contains("huda"))
		{
			num++;
		}
		if (FadeChanged() && !flag && !hashSet.Contains("huda") && !hashSet.Contains("left4"))
		{
			num++;
		}
		LayoutButton.Content = T("Customize HUD");
		ShowPresets();
		ShowMenus();
		if (CustomNotes != null)
		{
			CustomNotes();
		}
		Button button = Find<Button>("ApplyBtn");
		button.Content = ((num == 0) ? T("NOTHING TO APPLY") : FormatUI((num == 1) ? "APPLY {0} CHANGE" : "APPLY {0} CHANGES", num));
		button.IsEnabled = Root != null && num > 0;
		int num2 = Mods.Where((Mod m) => VisibleOption(m) && Checks[m.Id].IsChecked == true).Select(CountAs).Distinct()
			.Count();
		Find<TextBlock>("Info").Text = FormatUI("{0} selected", num2);
		if (Find<WrapPanel>("Tabs").Children.Count > 0)
		{
			ShowTab(Tab);
		}
	}

	private static void TraceActivity(string message)
	{
		ListBox log = Find<ListBox>("Activity");
		bool flag = true;
		if (VisualTreeHelper.GetChildrenCount(log) > 0)
		{
			Border border = VisualTreeHelper.GetChild(log, 0) as Border;
			ScrollViewer scrollViewer = ((border == null) ? null : (border.Child as ScrollViewer));
			if (scrollViewer != null)
			{
				flag = scrollViewer.VerticalOffset >= scrollViewer.ScrollableHeight - 0.5;
			}
		}
		TextBlock textBlock = new TextBlock();
		textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
		textBlock.ToolTip = message;
		textBlock.Height = 18.0;
		textBlock.Foreground = Brush("#B7F1E0");
		TextBlock textBlock2 = textBlock;
		textBlock2.Inlines.Add(new Run(DateTime.Now.ToString("HH:mm:ss") + "  ")
		{
			Foreground = Brush("#8495B4")
		});
		textBlock2.Inlines.Add(new Run("> ")
		{
			Foreground = Brush("#36DDCC")
		});
		textBlock2.Inlines.Add(new Run(message));
		while (log.Items.Count >= 160)
		{
			log.Items.RemoveAt(0);
		}
		log.Items.Add(textBlock2);
		if (!flag || PendingScroll)
		{
			return;
		}
		PendingScroll = true;
		log.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, (Action)delegate
		{
			PendingScroll = false;
			log.UpdateLayout();
			Border border2 = ((VisualTreeHelper.GetChildrenCount(log) > 0) ? (VisualTreeHelper.GetChild(log, 0) as Border) : null);
			ScrollViewer scrollViewer2 = ((border2 == null) ? null : (border2.Child as ScrollViewer));
			if (scrollViewer2 != null)
			{
				scrollViewer2.ScrollToBottom();
			}
			else if (log.Items.Count > 0)
			{
				log.ScrollIntoView(log.Items[log.Items.Count - 1]);
			}
		});
	}

	private static void NotifyActivity(string message)
	{
		Action<string> progress = Progress;
		if (progress != null)
		{
			progress(message);
		}
	}

	private static void DismissTest()
	{
		Find<Grid>("TestPrompt").Visibility = Visibility.Collapsed;
		Find<Grid>("Stage").IsEnabled = true;
		W.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
	}

	private static void OfferTest(string summary)
	{
		Find<TextBlock>("PromptSummary").Text = StatusText(summary);
		Find<Grid>("Stage").IsEnabled = false;
		Find<Grid>("TestPrompt").Visibility = Visibility.Visible;
		Find<Button>("KeepWorking").Focus();
	}

	private static void LaunchForTest()
	{
		if (!Applying && Find<Grid>("TestPrompt").Visibility == Visibility.Visible)
		{
			if (Headless || TestMode)
			{
				DismissTest();
			}
			else if (GameRunning())
			{
				DismissTest();
				SetStatus("FH6 is already running.");
			}
			else
			{
				LaunchRequested = true;
				W.Close();
			}
		}
	}

	private static void CloseWithGame()
	{
		bool before = GameRunning();
		DispatcherTimer timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(3.0)
		};
		timer.Tick += delegate
		{
			bool flag = GameRunning();
			if (!flag)
			{
				before = false;
			}
			if (flag && !before && !Applying && W.OwnedWindows.Count <= 0)
			{
				timer.Stop();
				W.Close();
			}
		};
		timer.Start();
	}

	private static void StartRegisteredGame()
	{
		try
		{
			if (GameRunning())
			{
				return;
			}
			using (WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent())
			{
				WindowsPrincipal windowsPrincipal = new WindowsPrincipal(ntIdentity);
				if (windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator))
				{
					string fileName = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
					ProcessStartInfo processStartInfo = new ProcessStartInfo(fileName, "shell:AppsFolder\\Microsoft.ForteBaseGame_8wekyb3d8bbwe!Forzahorizon6");
					processStartInfo.UseShellExecute = false;
					Process.Start(processStartInfo);
					return;
				}
			}
			Type typeFromCLSID = Type.GetTypeFromCLSID(new Guid("45BA127D-10A8-46EA-8AB7-56EA9078943C"), true);
			IApplicationActivationManager applicationActivationManager = (IApplicationActivationManager)Activator.CreateInstance(typeFromCLSID);
			uint pid;
			int num = applicationActivationManager.ActivateApplication("Microsoft.ForteBaseGame_8wekyb3d8bbwe!Forzahorizon6", null, 0u, out pid);
			if (num >= 0 && pid != 0)
			{
				return;
			}
			throw new InvalidOperationException("FH6 activation failed.");
		}
		catch (Exception)
		{
			MessageBox.Show(T("Launch failed. Open FH6 from the Xbox app."), "VHO", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private static void WireControls()
	{
		string[] array = new string[3] { "LogTitle", "PromptTitle", "ApplyHint" };
		foreach (string name in array)
		{
			UiLabel(Find<TextBlock>(name));
		}
		string[] array2 = new string[3] { "SaveClose", "KeepWorking", "LaunchGame" };
		foreach (string name2 in array2)
		{
			UiButton(Find<Button>(name2));
		}
		UiLabel(Find<TextBlock>("QuickGuide"));
		UiText(delegate
		{
			Find<Run>("GuideLabel").Text = T("GitHub guide");
		});
		Find<Hyperlink>("GuideLink").RequestNavigate += delegate(object sender, RequestNavigateEventArgs e)
		{
			e.Handled = true;
			if (TestMode || Headless)
			{
				return;
			}
			try
			{
				Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri)
				{
					UseShellExecute = true
				});
			}
			catch
			{
				SetStatus(e.Uri.AbsoluteUri);
			}
		};
		UiText(delegate
		{
			Find<Run>("NotesLabel").Text = T("What’s new");
		});
		Find<Hyperlink>("NotesLink").RequestNavigate += delegate(object sender, RequestNavigateEventArgs e)
		{
			e.Handled = true;
			if (TestMode || Headless)
			{
				return;
			}
			try
			{
				Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri)
				{
					UseShellExecute = true
				});
			}
			catch
			{
				SetStatus(e.Uri.AbsoluteUri);
			}
		};
		Find<Button>("SaveClose").Click += delegate
		{
			if (!Applying && Find<Grid>("TestPrompt").Visibility == Visibility.Visible)
			{
				LaunchRequested = false;
				W.Close();
			}
		};
		Find<Button>("KeepWorking").Click += delegate
		{
			DismissTest();
		};
		Find<Button>("LaunchGame").Click += delegate
		{
			LaunchForTest();
		};
		Find<Button>("LaunchGame").PreviewMouseRightButtonUp += delegate(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			if (((Button)sender).IsMouseOver)
			{
				LaunchForTest();
			}
		};
		Find<Button>("BackupCancel").Click += delegate
		{
			FinishBackupReview(false);
		};
		Find<Button>("BackupContinue").Click += delegate
		{
			FinishBackupReview(true);
		};
		W.PreviewKeyDown += delegate(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Escape && Find<Grid>("AdminPrompt").Visibility == Visibility.Visible)
			{
				e.Handled = true;
				CloseAdmin();
			}
			else if (BackupAnswer != null && e.Key == Key.Escape)
			{
				e.Handled = true;
				FinishBackupReview(false);
			}
			else
			{
				if (!Applying && e.Key == Key.Tab && (Keyboard.Modifiers == ModifierKeys.Control || Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift)) && Find<Grid>("TestPrompt").Visibility != Visibility.Visible)
				{
					List<Button> list = Find<WrapPanel>("Tabs").Children.OfType<Button>().ToList();
					int num = list.FindIndex((Button b) => (string)b.Tag == Tab);
					if (num >= 0)
					{
						int num2 = (((Keyboard.Modifiers & ModifierKeys.Shift) == 0) ? 1 : (-1));
						Button button = list[(num + num2 + list.Count) % list.Count];
						ShowTab((string)button.Tag);
						button.Focus();
						e.Handled = true;
					}
				}
				if (e.Key == Key.Escape && Find<Grid>("TestPrompt").Visibility == Visibility.Visible)
				{
					e.Handled = true;
					DismissTest();
				}
			}
		};
		W.Closing += delegate(object sender, CancelEventArgs e)
		{
			if (Applying)
			{
				e.Cancel = true;
				FinishBackupReview(false);
			}
		};
	}

	private static void SetStatus(string t)
	{
		string text = StatusText(t);
		TextBlock textBlock = Find<TextBlock>("Status");
		if (LastMessage != t && !t.StartsWith("Close FH6 before applying changes.") && !string.IsNullOrWhiteSpace(text))
		{
			string[] array = text.Split('\n');
			foreach (string message in array)
			{
				TraceActivity(message);
			}
		}
		LastMessage = t;
		textBlock.Visibility = ((t == "Close FH6 before applying changes." || string.IsNullOrEmpty(text)) ? Visibility.Collapsed : Visibility.Visible);
		textBlock.Text = text;
		textBlock.ToolTip = text;
	}

	private static void Run(List<string> want)
	{
		if (Applying)
		{
			return;
		}
		if (GameRunning())
		{
			SetStatus("Close Forza Horizon 6 first.");
			return;
		}
		if (Blocked())
		{
			AskAdmin();
			return;
		}
		Applying = true;
		Find<Grid>("Stage").IsEnabled = false;
		SetStatus("Working...");
		Progress = delegate(string t)
		{
			W.Dispatcher.BeginInvoke((Action)delegate
			{
				TraceActivity(StatusText(t));
			});
		};
		Task.Run(delegate
		{
			string msg = null;
			string err = null;
			try
			{
				msg = Apply(want);
			}
			catch (Exception ex)
			{
				err = ex.Message;
			}
			W.Dispatcher.BeginInvoke((Action)delegate
			{
				Progress = null;
				Applying = false;
				Find<Grid>("Stage").IsEnabled = true;
				if (err != null)
				{
					ChooseMap(SavedMap);
					Refresh(false);
					SetStatus(err);
				}
				else
				{
					Refresh(true);
					SetStatus(msg);
					ForgetPicks();
					if (ChangedFiles)
					{
						OfferTest(msg);
					}
				}
			});
		});
	}

	private static void PickGame()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = T("Find the game: forzahorizon6.exe or gamelaunchhelper.exe (in its Content folder)");
		openFileDialog.Filter = "Forza Horizon 6|forzahorizon6.exe;gamelaunchhelper.exe|" + T("All files") + "|*.*";
		openFileDialog.CheckFileExists = true;
		OpenFileDialog openFileDialog2 = openFileDialog;
		if (openFileDialog2.ShowDialog(W) != true)
		{
			return;
		}
		string text = GameDir(openFileDialog2.FileName);
		if (text == null)
		{
			if (InWindowsApps(openFileDialog2.FileName))
			{
				SetStatus("That copy is in WindowsApps, which Windows locks. In the Xbox app, move the game to another folder (game > Manage > Files > Move), then pick it there.");
			}
			else
			{
				SetStatus("No forzahorizon6.exe in or above that folder. Open the game's Content folder and pick forzahorizon6.exe.");
			}
			return;
		}
		Root = text;
		SaveGamePath(text);
		LoadState();
		ReadMap();
		UpdateSpare();
		Refresh(true);
		Suggest();
		SetStatus("Game found: " + text);
	}

	private static TextSettings Look(Place[] p)
	{
		return p[Slots.Length].Typography;
	}

	private static string LayoutName(string s)
	{
		if (s == "")
		{
			return T("Left feed");
		}
		if (s == "behind:0,0,100,1,1")
		{
			return T("VHO layout");
		}
		return T("Your own layout");
	}

	private static string InsertShadow(string text, string resource, int start)
	{
		int num = text.IndexOf(resource, start, StringComparison.Ordinal);
		if (num < 0)
		{
			throw new InvalidDataException("Text resources are missing.");
		}
		return text.Insert(num + resource.Length, "<DropShadowEffect x:Key=\"VML_LabTextShadow\" Color=\"#CF000000\" ShadowDepth=\"2\" BlurRadius=\"3\" Direction=\"285\"/>");
	}

	private static string Attr(string tag, string name, string value)
	{
		Regex regex = new Regex("\\s" + name + "=\"[^\"]*\"");
		string text = " " + name + "=\"" + value + "\"";
		if (!regex.IsMatch(tag))
		{
			return tag.Insert(tag.IndexOf(' '), text);
		}
		return regex.Replace(tag, text);
	}

	private static string Shade(string tag, int choice)
	{
		if (choice == 0 || tag.Contains("Color=\"#FF000000\""))
		{
			return tag;
		}
		return Attr(tag, "Effect", (choice == 1) ? "{StaticResource VML_LabTextShadow}" : "{x:Null}");
	}

	private static string CarText(string t, TextSettings pref)
	{
		int[] v = pref.Values;
		if (v[0] + v[1] + v[5] == 0)
		{
			return t;
		}
		int num = Anchor(t, Named("VML_DrivingCar"));
		int num2 = Anchor(t, "<!-- End car model -->");
		string text = t.Substring(num, num2 - num);
		if (v[5] == 1)
		{
			text = InsertShadow(text, "<Grid.Resources>", 0);
		}
		string[] sources = new string[3] { "{Binding CarId, Converter={StaticResource VML_UpperModel}}", "{Binding CarId, Converter={CarOrdinalConverter}, ConverterParameter=year}", "{Binding PerformanceIndex, FallbackValue=?}" };
		int models = 0;
		int makes = 0;
		text = Regex.Replace(text, "<local:FZTextBlock [^>]+>", delegate(Match m)
		{
			string text2 = m.Value;
			if (text2.Contains(sources[0]))
			{
				text2 = text2.Replace(sources[0], sources[v[1]]);
				models++;
			}
			else
			{
				if (!text2.Contains("Converter={StaticResource VML_UpperMake}"))
				{
					return text2;
				}
				makes++;
				if (v[0] == 1)
				{
					text2 = Attr(text2, "FontFamily", "Horizon_A");
				}
			}
			return Shade(text2, v[5]);
		});
		if (models != 9 || makes != 9)
		{
			throw new InvalidDataException("Unexpected car label structure.");
		}
		return t.Substring(0, num) + text + t.Substring(num2);
	}

	private static string SkillText(string t, TextSettings pref)
	{
		int[] v = pref.Values;
		if (v[2] + v[3] + v[4] + v[6] == 0)
		{
			return t;
		}
		if (v[6] == 1)
		{
			t = InsertShadow(t, "<UserControl.Resources>", 0);
		}
		if (v[4] != 0)
		{
			string[] array = new string[2] { "A", "B" };
			foreach (string text in array)
			{
				string name = ((v[4] == 1) ? ("SkillComboBacking" + text + "Right") : ("SkillName" + text));
				int startIndex = Anchor(t, Named(name));
				t = t.Insert(startIndex, "Visibility=\"Collapsed\" ");
			}
		}
		string[] titles = new string[3] { "", "Horizon_A", "Moire" };
		string[] digits = new string[3] { "", "Horizon_A", "Horizon_C" };
		return Regex.Replace(t, "<local:FZTextBlock [^>]+>", delegate(Match m)
		{
			string text2 = m.Value;
			if (text2.Contains("A_Style_FZTextBlock_SkillName}"))
			{
				if (v[2] > 0)
				{
					text2 = Attr(text2, "FontFamily", titles[v[2]]);
				}
			}
			else
			{
				if (!text2.Contains("{HUDDataBinding Score}") && !text2.Contains("{HUDDataBinding FinalScore}") && !text2.Contains("{HUDDataBinding MultiplierString}") && !text2.Contains("A_Style_FZTextBlock_SkillScore}"))
				{
					return text2;
				}
				if (v[3] > 0)
				{
					text2 = Attr(text2, "FontFamily", digits[v[3]]);
				}
			}
			return Shade(text2, v[6]);
		});
	}

	private static string MenuStats(string t, TextSettings pref)
	{
		int[] v = pref.Values;
		if (pref.Order == "ABCDEFGHI" && v[7] + v[8] == 0)
		{
			return t;
		}
		int num = Anchor(t, Named("PerformanceBars"));
		if (v[8] == 1)
		{
			t = InsertShadow(t, "<Grid.Resources>", num);
		}
		int startIndex = Anchor(t, Named("PerformanceStats"));
		int num2 = t.IndexOf("<StackPanel>", num, StringComparison.Ordinal) + "<StackPanel>".Length;
		int num3 = t.LastIndexOf("</StackPanel>", startIndex, StringComparison.Ordinal);
		if (num2 <= num || num3 <= num2)
		{
			throw new InvalidDataException("My Cars stats moved.");
		}
		string text = t.Substring(num2, num3 - num2);
		string[] array = new string[9] { "SimPeakPower,", "SimPeakTorque,", "TireLevel,", "CurbWeight,", "VML_PowerToWeight", "WeightDistribution,", "Displacement,", "PowertrainID,", "VML_MyCars_PIRow" };
		int[] array2 = new int[10] { 0, 0, 0, 0, 0, 0, 0, 0, 0, text.Length };
		for (int i = 0; i < 9; i++)
		{
			int num4 = text.IndexOf(array[i], StringComparison.Ordinal);
			if (num4 < 0)
			{
				throw new InvalidDataException("Missing My Cars field.");
			}
			int num5 = i;
			object value;
			switch (i)
			{
			default:
				value = "<DockPanel ";
				break;
			case 8:
				value = "<Decorator ";
				break;
			case 4:
				value = "<Grid ";
				break;
			}
			array2[num5] = text.LastIndexOf((string)value, num4, StringComparison.Ordinal);
			if (array2[i] < 0 || (i > 0 && array2[i] <= array2[i - 1]))
			{
				throw new InvalidDataException("Unexpected My Cars rows.");
			}
		}
		string[] array3 = new string[9];
		for (int j = 0; j < 9; j++)
		{
			array3[j] = text.Substring(array2[j], array2[j + 1] - array2[j]);
		}
		StringBuilder stringBuilder = new StringBuilder();
		string order = pref.Order;
		foreach (char c in order)
		{
			if (char.IsUpper(c))
			{
				stringBuilder.Append(array3[c - 65]);
			}
		}
		string text2 = Regex.Replace(stringBuilder.ToString(), "<FZTextBlock [^>]+>", delegate(Match m)
		{
			string tag = m.Value;
			if (v[7] == 1)
			{
				tag = Attr(tag, "FontFamily", "Horizon_C");
				tag = Attr(tag, "CapHeight", "14");
			}
			return Shade(tag, v[8]);
		});
		return t.Substring(0, num2) + text2 + t.Substring(num3);
	}

	private static string NativeOrder(Place[] a)
	{
		return (Behind(a) ? "NECSD" : "SNECD") + "AM012853";
	}

	private static string OrderOf(Place[] a)
	{
		return a[Slots.Length].Layers ?? NativeOrder(a);
	}

	private static string Band(string order, int level)
	{
		return order.Substring(Starts[level], Starts[level + 1] - Starts[level]);
	}

	private static string CheckOrder(string order)
	{
		if (order.Length != "SNECDAM012853".Length)
		{
			throw new InvalidDataException("Invalid layer count.");
		}
		for (int i = 0; i < 4; i++)
		{
			string b = Band(order, i);
			if (!Band("SNECDAM012853", i).All((char c) => b.Contains(c)))
			{
				throw new InvalidDataException("Invalid layer order.");
			}
		}
		return order;
	}

	private static string OrderedItems(Place[] a)
	{
		string order = OrderOf(a);
		string newValue = Band(order, 1).Replace("A", Band(order, 2)).Replace("M", "9");
		return Band(order, 0).Replace("S", "4").Replace("N", newValue).Replace("E", Band(order, 3))
			.Replace("C", "6")
			.Replace("D", "7");
	}

	private static int Layer(Place[] a, int i)
	{
		return OrderedItems(a).IndexOf((char)(48 + i)) + 1;
	}

	private static void RankBands(List<NativeNode> nodes, NativeNode host, string keys, string wanted, params NativeNode[][] members)
	{
		if (host == null || host.Kind != "Grid")
		{
			throw new InvalidDataException("Unexpected layer host.");
		}
		List<NativeNode> peers = nodes.Where((NativeNode e) => e.Parent == host && !e.Kind.Contains(".")).ToList();
		List<NativeNode> list = wanted.SelectMany((char c) => members[keys.IndexOf(c)]).ToList();
		if (list.Distinct().Count() != list.Count || list.Any((NativeNode x) => !peers.Contains(x)))
		{
			throw new InvalidDataException("HUD layers are not siblings.");
		}
		int num = 0;
		for (int num2 = 0; num2 < peers.Count; num2++)
		{
			NativeNode nativeNode = peers[num2];
			if (list.Contains(nativeNode))
			{
				nativeNode = list[num++];
			}
			nativeNode.Rank = num2;
		}
	}

	private static string ApplyLayers(string source, Place[] a, bool map)
	{
		string text = OrderOf(a);
		string text2 = NativeOrder(a);
		bool num;
		if (!map)
		{
			if (!(text.Substring(0, 7) == text2.Substring(0, 7)))
			{
				goto IL_005e;
			}
			num = Band(text, 3) == Band(text2, 3);
		}
		else
		{
			num = Band(text, 2) == Band(text2, 2);
		}
		if (num)
		{
			return source;
		}
		goto IL_005e;
		IL_005e:
		int num2 = (source.StartsWith("\ufeff", StringComparison.Ordinal) ? 1 : 0);
		List<int> list = new List<int>();
		list.Add(num2);
		List<int> list2 = list;
		for (int i = num2; i < source.Length; i++)
		{
			if (source[i] == '\n' || (source[i] == '\r' && (i + 1 == source.Length || source[i + 1] != '\n')))
			{
				list2.Add(i + 1);
			}
		}
		List<NativeNode> nodes = new List<NativeNode>();
		using (XmlReader xmlReader = XmlReader.Create(new StringReader(source.Substring(num2)), new XmlReaderSettings
		{
			XmlResolver = null,
			DtdProcessing = DtdProcessing.Prohibit
		}))
		{
			IXmlLineInfo xmlLineInfo = (IXmlLineInfo)xmlReader;
			NativeNode nativeNode = null;
			while (xmlReader.Read())
			{
				if (xmlReader.NodeType == XmlNodeType.EndElement)
				{
					nativeNode = nativeNode.Parent;
				}
				else if (xmlReader.NodeType == XmlNodeType.Element)
				{
					NativeNode nativeNode2 = new NativeNode();
					nativeNode2.Parent = nativeNode;
					nativeNode2.Name = xmlReader.GetAttribute("Name", "http://schemas.microsoft.com/winfx/2006/xaml");
					nativeNode2.Kind = xmlReader.LocalName;
					nativeNode2.At = list2[xmlLineInfo.LineNumber - 1] + xmlLineInfo.LinePosition - 1 + xmlReader.Name.Length;
					NativeNode nativeNode3 = nativeNode2;
					nodes.Add(nativeNode3);
					if (!xmlReader.IsEmptyElement)
					{
						nativeNode = nativeNode3;
					}
				}
			}
		}
		Func<string, NativeNode> func = (string name) => nodes.Single((NativeNode n) => n.Name == name);
		if (map)
		{
			NativeNode compass = func("VCCC_Compass");
			NativeNode nativeNode4 = nodes.Single((NativeNode n) => n.Parent == compass.Parent && new string[4] { "Minimap", "VML_Map_mini", "VML_Map_none", "VML_Map_User" }.Contains(n.Name));
			NativeNode nativeNode5 = func("VCCC_Stack");
			if (nativeNode5.Parent != compass.Parent)
			{
				throw new InvalidDataException("Map layer host changed.");
			}
			NativeNode[] array = new NativeNode[3] { nativeNode4, nativeNode5, compass };
			for (int num3 = 0; num3 < 3; num3++)
			{
				array[Band(text, 2)[num3] - 48].Rank = (new int[3] { 0, 12, 20 })[num3];
			}
		}
		else
		{
			NativeNode nativeNode6 = func("HUDAnnaAndSpeedometerAndConvertibleAndLoadingSpinner");
			NativeNode nativeNode7 = func("VCCC_DriftRadarViewport");
			if (Band(text, 0) != Band(text2, 0))
			{
				NativeNode host = func("AdjustableSafeFrame");
				RankBands(nodes, host, "SNECD", Band(text, 0), new NativeNode[1] { func("HUDSkill").Under(host) }, new NativeNode[1] { nativeNode6 }, new NativeNode[1] { nativeNode7.Under(host) }, new NativeNode[1] { func("VML_CarSlot") }, new NativeNode[1] { func("VML_StatusColumn").Under(host) });
			}
			if (Band(text, 1) != "AM")
			{
				RankBands(nodes, nativeNode6, "AM", Band(text, 1), new NativeNode[1] { func("VCCC_Anna").Under(nativeNode6) }, new NativeNode[1] { func("HUDSpeedometerAndHUDStatusConvertible") });
			}
			if (Band(text, 3) != "853")
			{
				NativeNode parent = nativeNode7.Parent;
				RankBands(nodes, parent, "853", Band(text, 3), new NativeNode[1] { nativeNode7 }, new NativeNode[1] { nodes.Single((NativeNode x) => x.Kind == "HUDRaceProgressControl").Under(parent) }, new NativeNode[1] { nodes.Single((NativeNode x) => x.Kind == "HUDMiniLeaderboardControl").Under(parent) });
			}
		}
		StringBuilder stringBuilder = new StringBuilder(source);
		foreach (NativeNode item in nodes.Where((NativeNode x) => x.Rank >= 0).Reverse())
		{
			int num4 = source.IndexOf('>', item.At);
			if (num4 < 0 || (!char.IsWhiteSpace(source[item.At]) && source[item.At] != '>'))
			{
				throw new InvalidDataException("Layer tag changed.");
			}
			string input = source.Substring(item.At, num4 - item.At);
			string text3 = item.Rank.ToString(CultureInfo.InvariantCulture);
			Match match = Regex.Match(input, "\\sZPanel\\.ZIndex=\"([^\"]*)\"");
			if (match.Success)
			{
				Group obj = match.Groups[1];
				stringBuilder.Remove(item.At + obj.Index, obj.Length).Insert(item.At + obj.Index, text3);
			}
			else
			{
				stringBuilder.Insert(item.At, " ZPanel.ZIndex=\"" + text3 + "\"");
			}
		}
		return stringBuilder.ToString();
	}

	private static bool InPlace(string key)
	{
		int num = key.IndexOfAny(new char[2] { '|', '\t' });
		string text = ((num < 0) ? key : key.Substring(0, num));
		if (!OwnPath(text) && !(text == "media/audio/fmodbanks/GLB_RadioPressStart.assets.bank"))
		{
			return Splash.Contains(text);
		}
		return true;
	}

	private static bool OwnPath(string rel)
	{
		if (InOverrides(rel) && !rel.Contains("..") && rel.IndexOfAny(System.IO.Path.GetInvalidPathChars()) < 0)
		{
			return rel.IndexOfAny(new char[4] { ':', '*', '?', '|' }) < 0;
		}
		return false;
	}

	private static bool Busy(Exception e)
	{
		if (!(e is IOException) && !(e is UnauthorizedAccessException))
		{
			return e is InvalidDataException;
		}
		return true;
	}

	private static string RecordEnd(IEnumerable<string> body)
	{
		string[] array = body.ToArray();
		return "# end " + array.Length + " " + Sha(Encoding.UTF8.GetBytes(string.Join("\n", array)));
	}

	private static bool Whole(string[] lines)
	{
		if (lines.Length != 0 && !(lines[0] != "# VHO install record 2"))
		{
			if (lines.Length > 1)
			{
				return lines[lines.Length - 1] == RecordEnd(lines.Skip(1).Take(lines.Length - 2));
			}
			return false;
		}
		return true;
	}

	private static string RecordValue(string[] lines, string key)
	{
		string text = lines.FirstOrDefault((string l) => l.StartsWith(key + "\t", StringComparison.Ordinal));
		if (text != null)
		{
			return text.Substring(key.Length + 1);
		}
		return null;
	}

	private static bool OtherGame(string[] lines)
	{
		string text = RecordValue(lines, "cfg|install");
		string text2 = PointerId(PointerFile);
		if (text == null)
		{
			return false;
		}
		if (text2 != null)
		{
			return text2 != text;
		}
		if (PointerFile != null && File.Exists(PointerFile))
		{
			return false;
		}
		string text3 = RecordValue(lines, "cfg|root");
		if (text3 == null || text3.IndexOfAny(System.IO.Path.GetInvalidPathChars()) >= 0 || SamePath(text3, Root))
		{
			return false;
		}
		return PointerId(System.IO.Path.Combine(text3, "mediapc", "VML-Lite.folder.txt")) == text;
	}

	private static bool InOverrides(string rel)
	{
		return rel.StartsWith("mediapc/", StringComparison.OrdinalIgnoreCase);
	}

	private static string Local(string rel)
	{
		return rel.Replace('/', System.IO.Path.DirectorySeparatorChar);
	}

	private static string BackupPath(string rel)
	{
		return System.IO.Path.Combine(BackupDir, Local(rel));
	}

	private static bool SamePath(string a, string b)
	{
		return string.Equals(System.IO.Path.GetFullPath(a).TrimEnd('\\'), System.IO.Path.GetFullPath(b).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);
	}

	private static string RootKey()
	{
		return Sha(Encoding.UTF8.GetBytes(Root.TrimEnd('\\', '/').ToLowerInvariant())).Substring(0, 20);
	}

	private static bool FirstWindow()
	{
		try
		{
			bool createdNew;
			onlyWindow = new Mutex(true, "Global\\VHO-installer" + (TestMode ? ("-" + RootKey()) : ""), out createdNew);
			return createdNew;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	private static string PointerId(string file)
	{
		if (file == null || !File.Exists(file))
		{
			return null;
		}
		Match match = PointerTail.Match(File.ReadAllText(file).Trim());
		if (!match.Success)
		{
			return null;
		}
		return match.Groups[1].Value;
	}

	private static string PointerTarget()
	{
		if (PointerFile == null || !File.Exists(PointerFile))
		{
			return null;
		}
		string text = PointerTail.Replace(File.ReadAllText(PointerFile).Trim(), "");
		if (text.EndsWith(":", StringComparison.Ordinal))
		{
			text += "\\";
		}
		if (text.Length <= 0 || text.IndexOfAny(System.IO.Path.GetInvalidPathChars()) >= 0 || !System.IO.Path.IsPathRooted(text))
		{
			return null;
		}
		return text;
	}

	private static bool FromHere(string dir, string id)
	{
		string text = PointerTarget();
		string spareDir = SpareDir;
		string text2 = PointerId(PointerFile);
		if (id != null && text2 != null)
		{
			return id == text2;
		}
		if (text == null || !SamePath(text, dir))
		{
			if (spareDir != null)
			{
				return SamePath(spareDir, dir);
			}
			return false;
		}
		return true;
	}

	private static bool HasInstall(string dir)
	{
		string text = System.IO.Path.Combine(dir, "VML-Lite.state.txt");
		string text2 = null;
		if (!File.Exists(text))
		{
			RescueRecord(dir, text);
		}
		if (!File.Exists(text))
		{
			return false;
		}
		string[] array = File.ReadAllLines(text);
		if (!Whole(array) || !array.Any((string l) => l.IndexOf('\t') > 0 && InPlace(l)) || OtherGame(array))
		{
			return false;
		}
		text2 = RecordValue(array, "cfg|machine");
		if (text2 != null && !string.Equals(text2, Pc, StringComparison.OrdinalIgnoreCase))
		{
			return FromHere(dir, RecordValue(array, "cfg|install"));
		}
		return true;
	}

	private static void RescueRecord(string dir, string file)
	{
		try
		{
			if (!Directory.Exists(dir))
			{
				return;
			}
			string[] array = new string[2] { ".*.tmp", "~RF*.TMP" };
			foreach (string text in array)
			{
				foreach (FileInfo item in from f in new DirectoryInfo(dir).GetFiles("VML-Lite.state.txt" + text)
					orderby f.LastWriteTimeUtc descending
					select f)
				{
					string text2 = File.ReadAllText(item.FullName);
					if (text2.EndsWith("\n", StringComparison.Ordinal) && text2.Contains("cfg|machine\t") && Whole(File.ReadAllLines(item.FullName)))
					{
						File.Move(item.FullName, file);
						return;
					}
				}
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private static string ResolveDir()
	{
		string homeDir = HomeDir;
		string text = PointerTarget();
		string spareDir = SpareDir;
		if (text != null && HasInstall(text))
		{
			return text;
		}
		if (HasInstall(homeDir))
		{
			return homeDir;
		}
		if (spareDir != null && HasInstall(spareDir) && (File.Exists(PointerFile) || SpareFits(spareDir)))
		{
			return spareDir;
		}
		string path = System.IO.Path.Combine(homeDir, "VML-Lite.state.txt");
		if (spareDir == null || !File.Exists(path) || !OtherGame(File.ReadAllLines(path)))
		{
			return homeDir;
		}
		return spareDir;
	}

	private static bool SpareFits(string dir)
	{
		foreach (string item in File.ReadLines(System.IO.Path.Combine(dir, "VML-Lite.state.txt")))
		{
			int num = item.IndexOf('\t');
			string text = ((num > 0) ? item.Substring(0, num) : "");
			if ((text == "media/audio/fmodbanks/GLB_RadioPressStart.assets.bank" || Splash.Contains(text)) && FpFile(Target(text)) == item.Substring(num + 1))
			{
				return true;
			}
		}
		return false;
	}

	private static void UpdateSpare()
	{
		string spareDir = SpareDir;
		if (spareDir == null || Lost || SamePath(spareDir, DataDir))
		{
			return;
		}
		string path = System.IO.Path.Combine(spareDir, "VML-Lite.state.txt");
		string text = System.IO.Path.Combine(spareDir, "VML-Lite backups");
		try
		{
			bool flag = HasInstall(DataDir);
			if (flag != State.Keys.Any(InPlace))
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string item in State.Keys.Where((string k) => k.EndsWith("|backup", StringComparison.Ordinal)))
			{
				string rel = item.Substring(0, item.Length - "|backup".Length);
				string text2 = System.IO.Path.Combine(text, Local(rel));
				hashSet.Add(System.IO.Path.GetFullPath(text2));
				FileInfo from = new FileInfo(BackupPath(rel));
				FileInfo fileInfo = new FileInfo(text2);
				if (from.Exists && Sound(from.FullName, State[item]) && (!fileInfo.Exists || fileInfo.Length != from.Length || !(ReviewHash(text2) == ReviewHash(from.FullName))))
				{
					if (fileInfo.Exists)
					{
						RetireSpare(spareDir, text2, rel);
					}
					Directory.CreateDirectory(System.IO.Path.GetDirectoryName(text2));
					Swap(text2, delegate(string temp)
					{
						File.Copy(from.FullName, temp, false);
					});
				}
			}
			if (Directory.Exists(text))
			{
				string[] files = Directory.GetFiles(text, "*", SearchOption.AllDirectories);
				foreach (string text3 in files)
				{
					if (!hashSet.Contains(System.IO.Path.GetFullPath(text3)))
					{
						RetireSpare(spareDir, text3, System.IO.Path.GetFullPath(text3).Substring(System.IO.Path.GetFullPath(text).Length + 1).Replace('\\', '/'));
					}
				}
			}
			if (flag)
			{
				Directory.CreateDirectory(spareDir);
				Swap(path, delegate(string temp)
				{
					File.Copy(StateFile, temp, false);
				});
			}
			else if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private static bool Blank(string file)
	{
		using (FileStream fileStream = File.OpenRead(file))
		{
			byte[] array = new byte[65536];
			int num;
			while ((num = fileStream.Read(array, 0, array.Length)) > 0)
			{
				for (int i = 0; i < num; i++)
				{
					if (array[i] != 0)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	private static bool Sound(string file, string saved)
	{
		if (saved == null || saved.Length != 64)
		{
			return !Blank(file);
		}
		return ReviewHash(file) == saved;
	}

	private static string SpareCopy(string rel)
	{
		string spareDir = SpareDir;
		if (spareDir != null && !SamePath(spareDir, DataDir))
		{
			return System.IO.Path.Combine(spareDir, "VML-Lite backups", Local(rel));
		}
		return null;
	}

	private static bool GoodBackup(string rel)
	{
		string text = BackupPath(rel);
		string copy = SpareCopy(rel);
		string value;
		State.TryGetValue(rel + "|backup", out value);
		if (File.Exists(text))
		{
			if (Sound(text, value))
			{
				return true;
			}
			MoveAside(text, rel);
		}
		if (copy == null || !File.Exists(copy) || !Sound(copy, value))
		{
			return false;
		}
		Directory.CreateDirectory(System.IO.Path.GetDirectoryName(text));
		Swap(text, delegate(string temp)
		{
			File.Copy(copy, temp, false);
		});
		return true;
	}

	private static void RetireSpare(string spare, string file, string rel)
	{
		string path = Target(rel);
		if (File.Exists(path) && ReviewHash(path) == ReviewHash(file))
		{
			Unlock(file);
			File.Delete(file);
			return;
		}
		string text = System.IO.Path.Combine(spare, "Set aside", (asideStamp.Length > 0) ? asideStamp : DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture), Local(rel));
		if (File.Exists(text))
		{
			text = text + "." + Guid.NewGuid().ToString("N").Substring(0, 8);
		}
		Directory.CreateDirectory(System.IO.Path.GetDirectoryName(text));
		File.Move(file, text);
	}

	private static void RefillBackups()
	{
		foreach (string item in State.Keys.Where((string k) => k.EndsWith("|backup", StringComparison.Ordinal)).ToList())
		{
			string rel = item.Substring(0, item.Length - "|backup".Length);
			string text = SpareCopy(rel);
			if (GoodBackup(rel) && State[item].Length != 64 && (text == null || !File.Exists(text) || ReviewHash(text) == ReviewHash(BackupPath(rel))))
			{
				State[item] = ReviewHash(BackupPath(rel));
			}
		}
	}

	private static string RecordStamp()
	{
		FileInfo fileInfo = new FileInfo(StateFile);
		if (!fileInfo.Exists)
		{
			return "";
		}
		return fileInfo.Length + ":" + fileInfo.LastWriteTimeUtc.Ticks;
	}

	private static void CheckRecordOrReload()
	{
		try
		{
			CheckRecord();
		}
		catch (IOException)
		{
			LoadState();
			throw;
		}
	}

	private static void CheckRecord()
	{
		string text = ResolveDir();
		if ((!SamePath(text, DataDir) && HasInstall(text)) || RecordStamp() != recordStamp)
		{
			throw new IOException("Another VHO window changed this install. Check your choices and APPLY again.");
		}
	}

	private static void Swap(string path, Action<string> fill)
	{
		string text = path + "." + Guid.NewGuid().ToString("N").Substring(0, 8) + ".tmp";
		try
		{
			fill(text);
			if (!File.Exists(path))
			{
				File.Move(text, path);
				return;
			}
			try
			{
				File.Replace(text, path, null);
			}
			catch (IOException)
			{
				File.Copy(text, path, true);
			}
			catch (UnauthorizedAccessException)
			{
				File.Copy(text, path, true);
			}
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}

	private static void NewAside()
	{
		string text = (asideStamp = DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture));
		int num = 2;
		while (Directory.Exists(AsideDir))
		{
			asideStamp = text + "-" + num;
			num++;
		}
	}

	private static void MoveAside(string file, string rel)
	{
		if (File.Exists(file))
		{
			string text = System.IO.Path.Combine(AsideDir, Local(rel));
			if (File.Exists(text))
			{
				text = text + "." + Guid.NewGuid().ToString("N").Substring(0, 8);
			}
			Directory.CreateDirectory(System.IO.Path.GetDirectoryName(text));
			File.Move(file, text);
		}
	}

	private static void Unlock(string file)
	{
		if (File.Exists(file))
		{
			FileAttributes attributes = File.GetAttributes(file);
			if ((attributes & FileAttributes.ReadOnly) != 0)
			{
				File.SetAttributes(file, attributes & ~FileAttributes.ReadOnly);
			}
		}
	}

	private static void Forget(string rel)
	{
		State.Remove(rel);
		State.Remove(rel + "|backup");
	}

	private static void Begin()
	{
		if (!State.ContainsKey("cfg|writing"))
		{
			State["cfg|writing"] = string.Join("|", (from p in Planned
				where p.Value != null && FpFile(Target(p.Key)) != p.Value
				select p.Key + ">" + p.Value).ToArray());
			SaveState();
		}
	}

	private static bool MadeByVho(string rel, string have)
	{
		if (rel == CarSettings)
		{
			if (have == OldCarSettings)
			{
				return true;
			}
			try
			{
				return have == FpPart(CarId, rel);
			}
			catch (Exception)
			{
				return false;
			}
		}
		if (TirePaths.Contains(rel))
		{
			return Enumerable.Range(0, TireKeys.Length).Any((int i) => TireFile(i, rel).RecognizesOutput(have));
		}
		foreach (Vehicle value in Vehicles.Values)
		{
			if (value.Files.ContainsKey(rel))
			{
				return value.Files[rel].RecognizesOutput(have);
			}
		}
		try
		{
			return Mods.Any((Mod m) => m.Files.Contains(rel) && FpMine(m, rel) == have) || (LandmarkHashes.ContainsKey(rel) && KnownMapTile(rel, have));
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static void SettleRecord()
	{
		bool flag = false;
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string value;
		if (State.TryGetValue("cfg|writing", out value))
		{
			string[] array = value.Split('|');
			foreach (string text in array)
			{
				int num = text.IndexOf('>');
				if (num > 0)
				{
					dictionary[text.Substring(0, num)] = text.Substring(num + 1);
				}
			}
			State.Remove("cfg|writing");
			flag = true;
			ClearTemps(Mods.SelectMany((Mod m) => m.Files).Distinct().Select(Target));
		}
		if (File.Exists(StateFile))
		{
			ClearTemps(new string[1] { StateFile });
		}
		ClearBackupTemps(BackupDir);
		if (SpareDir != null)
		{
			ClearBackupTemps(System.IO.Path.Combine(SpareDir, "VML-Lite backups"));
		}
		foreach (string item in Mods.SelectMany((Mod m) => m.Files).Distinct().ToList())
		{
			string text2 = BackupPath(item);
			bool flag2 = !InOverrides(item);
			string value2;
			bool flag3 = State.TryGetValue(item, out value2);
			bool flag4 = File.Exists(text2);
			if (!flag3 && !flag4 && State.Remove(item + "|backup"))
			{
				flag = true;
			}
			if (!flag3 && !flag4 && !dictionary.ContainsKey(item))
			{
				continue;
			}
			string text3 = FpFile(Target(item));
			if (text3 == null && flag4 && !flag3)
			{
				if (GoodBackup(item))
				{
					RestoreOriginal(text2, Target(item));
				}
				Forget(item);
				flag = true;
			}
			else
			{
				if (text3 == null || text3 == value2)
				{
					continue;
				}
				string value3;
				bool flag5 = dictionary.TryGetValue(item, out value3) && value3 != text3 && CutOff(item);
				string value4;
				if (flag5 && !flag3)
				{
					if ((!flag4 || GoodBackup(item)) && (flag4 || !flag2))
					{
						MoveAside(Target(item), item);
						if (flag4)
						{
							RestoreOriginal(text2, Target(item));
						}
						Forget(item);
						flag = true;
					}
				}
				else if (flag3 && (flag5 || Blank(Target(item))))
				{
					if (flag2 || flag4)
					{
						State[item] = text3;
					}
					else
					{
						Unlock(Target(item));
						File.Delete(Target(item));
					}
					flag = true;
				}
				else if ((dictionary.TryGetValue(item, out value4) && value4 == text3) || ((flag3 || flag4) && MadeByVho(item, text3)))
				{
					State[item] = text3;
					if (flag4 && !State.ContainsKey(item + "|backup"))
					{
						State[item + "|backup"] = ReviewHash(text2);
					}
					flag = true;
				}
				else if (flag2 || (!flag3 && flag4))
				{
					MoveAside(text2, item);
					Forget(item);
					SaveState();
					NotifyActivity("Original in place  " + System.IO.Path.GetFileName(item));
				}
			}
		}
		if (flag)
		{
			SaveState();
		}
	}

	private static bool CutOff(string rel)
	{
		if (Blank(Target(rel)))
		{
			return true;
		}
		byte[] array = File.ReadAllBytes(Target(rel));
		int num = array.Length;
		while (num > 0 && array[num - 1] == 0)
		{
			num--;
		}
		if (rel.EndsWith(".xaml") || rel.EndsWith(".xml"))
		{
			string text = Encoding.UTF8.GetString(array, 0, num);
			Match match = Regex.Match(text, "<([A-Za-z][\\w:.]*)");
			if (!match.Success || text.IndexOf("</" + match.Groups[1].Value + ">", Math.Max(0, text.Length - 2000), StringComparison.Ordinal) < 0)
			{
				return true;
			}
		}
		foreach (Mod item in Mods.Where((Mod x) => x.Files.Contains(rel)))
		{
			try
			{
				string text2 = SourcePart(item, rel);
				if (text2.StartsWith("disk:"))
				{
					continue;
				}
				byte[] array2 = ((text2 == "landmark") ? Landmark(rel) : ((text2 == "tiles") ? GenTile(rel) : PartBytes(text2, rel)));
				int num2 = 0;
				if (num < array2.Length)
				{
					for (; num2 < num && array[num2] == array2[num2]; num2++)
					{
					}
					if (num2 == num)
					{
						return true;
					}
				}
			}
			catch (Exception)
			{
			}
		}
		return false;
	}

	private static void ClearTemps(IEnumerable<string> files)
	{
		Regex regex = new Regex("^(\\.[0-9a-f]{8,32}\\.tmp|~RF[0-9a-f]+\\.tmp)$", RegexOptions.IgnoreCase);
		foreach (string file in files)
		{
			string directoryName = System.IO.Path.GetDirectoryName(file);
			string fileName = System.IO.Path.GetFileName(file);
			try
			{
				if (!Directory.Exists(directoryName))
				{
					continue;
				}
				string[] files2 = Directory.GetFiles(directoryName, fileName + "*.tmp");
				foreach (string path in files2)
				{
					if (regex.IsMatch(System.IO.Path.GetFileName(path).Substring(fileName.Length)))
					{
						File.Delete(path);
					}
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		Regex regex2 = new Regex("^[0-9a-f]{32}\\.tmp$");
		foreach (string item in Vehicles.Values.SelectMany((Vehicle v) => v.Files.Keys).Concat(CarExtras).Select(FolderOf)
			.Distinct(StringComparer.OrdinalIgnoreCase))
		{
			try
			{
				if (item == null || !Directory.Exists(item))
				{
					continue;
				}
				string[] files3 = Directory.GetFiles(item, "*.tmp");
				foreach (string path2 in files3)
				{
					if (regex2.IsMatch(System.IO.Path.GetFileName(path2)))
					{
						File.Delete(path2);
					}
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	private static void ClearBackupTemps(string dir)
	{
		Regex regex = new Regex("\\.[0-9a-f]{8}\\.tmp$");
		try
		{
			if (!Directory.Exists(dir))
			{
				return;
			}
			string[] files = Directory.GetFiles(dir, "*.tmp", SearchOption.AllDirectories);
			foreach (string text in files)
			{
				if (regex.IsMatch(text))
				{
					File.Delete(text);
				}
			}
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private static string FolderOf(string rel)
	{
		try
		{
			return System.IO.Path.GetDirectoryName(Target(rel));
		}
		catch (PathTooLongException)
		{
			return null;
		}
	}

	private static string[] LostFiles()
	{
		HashSet<string> other = new HashSet<string>(Vehicles.Values.Where((Vehicle v) => File.Exists(v.CompanionReceipt) || v.Files.Keys.Any((string rel) => File.Exists(CompanionBackup(v, rel)))).SelectMany((Vehicle v) => v.Files.Keys));
		return (from rel in Mods.SelectMany((Mod m) => m.Files).Concat(new string[1] { "mediapc/UI/MapProfiles/MapProfileBrioHud.xml" }).Distinct()
			where InOverrides(rel) && !other.Contains(rel) && File.Exists(Target(rel)) && (rel != CarSettings || MadeByVho(rel, FpFile(Target(rel))))
			select rel).OrderBy((string rel) => rel, StringComparer.Ordinal).ToArray();
	}

	private static void RecoverLost()
	{
		if (!Lost)
		{
			return;
		}
		string[] array = LostFiles();
		string[] array2 = array;
		foreach (string rel in array2)
		{
			System.IO.Path.GetFullPath(System.IO.Path.Combine(AsideDir, Local(rel)));
		}
		if (array.Length > 0)
		{
			if (!AskReview(array, true))
			{
				throw new OperationCanceledException(TestMode ? "Install record missing. No move approved." : T("Changes canceled."));
			}
			if (GameRunning())
			{
				throw new IOException("Close Forza Horizon 6 first.");
			}
			string[] array3 = array;
			foreach (string text in array3)
			{
				MoveAside(Target(text), text);
				PruneEmpty(System.IO.Path.GetDirectoryName(Target(text)));
				NotifyActivity("Set aside  " + System.IO.Path.GetFileName(text));
			}
			Notes.Add("Files from the missing install moved to: " + AsideDir);
			Notes.Add("If the menu audio or splash screens are still VHO's, use Verify and repair in the Xbox app.");
		}
		Lost = false;
		SaveState();
	}

	private static bool EditedScreen(string rel, string path)
	{
		if (!InOverrides(rel) || !rel.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase) || new FileInfo(path).Length > 8388608)
		{
			return false;
		}
		string text = File.ReadAllText(path);
		if (!text.Contains("VHO v1.0") && !text.Contains("VHO v5.0") && !text.Contains("VHO v5.1"))
		{
			return text.Contains("VML_");
		}
		return true;
	}

	private static void TakeOut(string rel, ref int took, ref int left)
	{
		Begin();
		string text = Target(rel);
		string text2 = FpFile(text);
		string text3 = BackupPath(rel);
		bool flag = State.ContainsKey(rel + "|backup");
		bool flag2 = (flag ? GoodBackup(rel) : File.Exists(text3));
		if (text2 != null && (text2 != State[rel] || EditedTiles.Contains(rel)))
		{
			if (!EditedScreen(rel, text))
			{
				MoveAside(text3, rel);
				Forget(rel);
				SaveState();
				NotifyActivity("Left alone  " + System.IO.Path.GetFileName(rel));
				left++;
				return;
			}
			MoveAside(text, rel);
			string item = "Edited VHO screens moved to: " + AsideDir;
			if (!Notes.Contains(item))
			{
				Notes.Add(item);
			}
		}
		else if (flag && !flag2)
		{
			if (!InOverrides(rel))
			{
				Notes.Add("Original file missing. Use Verify and repair in the Xbox app, then try again: " + rel);
				left++;
				return;
			}
			Notes.Add("No backup found, so nothing was put back for: " + rel);
		}
		if (flag && flag2)
		{
			RestoreOriginal(text3, text);
		}
		else if (File.Exists(text))
		{
			Unlock(text);
			File.Delete(text);
		}
		Forget(rel);
		NotifyActivity("Undo  " + System.IO.Path.GetFileName(rel));
		PruneEmpty(System.IO.Path.GetDirectoryName(text));
		took++;
		SaveState();
	}

	private static bool AllowedVehicle(Mod m, string path)
	{
		Vehicle value;
		if (m.Group == "CARS" && Vehicles.TryGetValue(m.Id, out value))
		{
			return value.Files.ContainsKey(path);
		}
		return false;
	}

	private static bool PlainVehiclePath(string path)
	{
		bool result = false;
		path = System.IO.Path.GetFullPath(path);
		string b = System.IO.Path.GetFullPath(Root).TrimEnd('\\');
		string b2 = System.IO.Path.GetFullPath(DataDir).TrimEnd('\\');
		string b3 = System.IO.Path.GetFullPath(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)).TrimEnd('\\');
		for (string text = path; text != null && !string.Equals(text, b, StringComparison.OrdinalIgnoreCase) && !string.Equals(text, b2, StringComparison.OrdinalIgnoreCase) && !string.Equals(text, b3, StringComparison.OrdinalIgnoreCase); text = System.IO.Path.GetDirectoryName(text))
		{
			FileAttributes attributes;
			try
			{
				attributes = File.GetAttributes(text);
			}
			catch (FileNotFoundException)
			{
				continue;
			}
			catch (DirectoryNotFoundException)
			{
				continue;
			}
			if ((attributes & FileAttributes.ReparsePoint) != 0)
			{
				throw new IOException("Linked vehicle path. " + text);
			}
			if (string.Equals(text, path, StringComparison.OrdinalIgnoreCase))
			{
				if ((attributes & FileAttributes.Directory) != 0)
				{
					throw new IOException("Expected a file. " + text);
				}
				result = true;
			}
			else if ((attributes & FileAttributes.Directory) == 0)
			{
				throw new IOException("Expected a directory. " + text);
			}
		}
		return result;
	}

	private static bool MatchingExternalVehicle(Vehicle v)
	{
		if (v.Owned || PlainVehiclePath(v.OtherArchive))
		{
			return false;
		}
		foreach (KeyValuePair<string, VehicleFile> file in v.Files)
		{
			string path = Target(file.Key);
			if (PlainVehiclePath(CompanionBackup(v, file.Key)) || State.ContainsKey(file.Key + "|backup") || PlainVehiclePath(System.IO.Path.Combine(BackupDir, file.Key.Replace('/', System.IO.Path.DirectorySeparatorChar))) || !PlainVehiclePath(path) || !file.Value.RecognizesOutput(ReviewHash(path)))
			{
				return false;
			}
		}
		if (PlainVehiclePath(v.CompanionReceipt))
		{
			return ValidReceipt(v);
		}
		return true;
	}

	private static string VehicleStatus(Vehicle v)
	{
		try
		{
			if (MatchingExternalVehicle(v))
			{
				return "EXTERNAL MATCH";
			}
			if (PlainVehiclePath(v.OtherArchive) || PlainVehiclePath(v.CompanionReceipt))
			{
				return v.Owned ? "CHECK CAR FILES" : "OTHER CAR MOD";
			}
			int num = 0;
			bool flag = false;
			foreach (KeyValuePair<string, VehicleFile> file in v.Files)
			{
				string key = file.Key;
				string text = Target(key);
				string value;
				bool flag2 = State.TryGetValue(key, out value);
				if (flag2 && !file.Value.RecognizesOutput(value))
				{
					return "CHECK CAR FILES";
				}
				if (flag2 && value != file.Value.Output)
				{
					flag = true;
				}
				if (PlainVehiclePath(text))
				{
					if (!flag2)
					{
						return v.Owned ? "CHECK CAR FILES" : "OTHER CAR MOD";
					}
					if (FpFile(text) != value)
					{
						return "CHECK CAR FILES";
					}
					num++;
				}
			}
			if (num == v.Files.Count)
			{
				return flag ? "UPDATE READY" : "INSTALLED";
			}
			return v.Owned ? "PARTLY INSTALLED" : "OFF";
		}
		catch (IOException)
		{
			return "CHECK CAR FILES";
		}
		catch (UnauthorizedAccessException)
		{
			return "CHECK CAR FILES";
		}
	}

	private static VehiclePlan PrepareVehicles(List<string> want, ref int left)
	{
		VehiclePlan vehiclePlan = new VehiclePlan();
		List<string> list = new List<string>();
		foreach (Vehicle v in Vehicles.Values)
		{
			bool flag = want.Contains(v.Id);
			if (flag && MatchingExternalVehicle(v))
			{
				NotifyActivity("Matching files left in place. " + v.Car);
				continue;
			}
			if (flag && !v.Supported())
			{
				list.Add(v.Car);
				flag = false;
			}
			if (!flag)
			{
				ReleaseVehicle(v, vehiclePlan, ref left);
				continue;
			}
			if (v.Files.Keys.Any((string rel) => PlainVehiclePath(CompanionBackup(v, rel))))
			{
				throw new IOException("Prior vehicle backup found. Restore it first. " + v.Car);
			}
			if (PlainVehiclePath(v.CompanionReceipt) || PlainVehiclePath(v.OtherArchive))
			{
				throw new IOException("Restore the other car mod first. " + v.Car);
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (KeyValuePair<string, VehicleFile> file in v.Files)
			{
				string key = file.Key;
				string text = Target(key);
				string value;
				bool flag2 = State.TryGetValue(key, out value);
				if (State.ContainsKey(key + "|backup") || PlainVehiclePath(System.IO.Path.Combine(BackupDir, key.Replace('/', '\\'))))
				{
					throw new IOException("Prior vehicle backup found. Restore it first. " + v.Car);
				}
				if (flag2 && !file.Value.RecognizesOutput(value))
				{
					throw new IOException("Unexpected vehicle record. " + v.Car);
				}
				if (PlainVehiclePath(text))
				{
					if (!flag2)
					{
						throw new IOException("Restore the other car mod first. " + v.Car);
					}
					if (FpFile(text) != value)
					{
						throw new IOException("Vehicle file changed outside VHO. " + System.IO.Path.GetFileName(text));
					}
					if (value != file.Value.Output)
					{
						if ((File.GetAttributes(text) & FileAttributes.ReadOnly) != 0)
						{
							throw new IOException("Read-only vehicle model. " + System.IO.Path.GetFileName(text));
						}
						byte[] array = File.ReadAllBytes(text);
						if (Sha(array) != value)
						{
							throw new IOException("Vehicle file changed during review. " + System.IO.Path.GetFileName(text));
						}
						vehiclePlan.Remove.Add(key, array);
						hashSet.Add(key);
					}
				}
				else
				{
					hashSet.Add(key);
				}
			}
			v.Stage(hashSet, vehiclePlan);
		}
		if (list.Count > 0)
		{
			Notes.Add("Skipped because the game's car files changed or are missing: " + string.Join(", ", list));
		}
		return vehiclePlan;
	}

	private static void ReleaseVehicle(Vehicle v, VehiclePlan plan, ref int left)
	{
		foreach (string key in v.Files.Keys)
		{
			string text = Target(key);
			string value;
			if (!State.TryGetValue(key, out value))
			{
				continue;
			}
			plan.Forget.Add(key);
			if (PlainVehiclePath(text))
			{
				byte[] array = File.ReadAllBytes(text);
				if (Sha(array) == value)
				{
					Unlock(text);
					plan.Remove.Add(key, array);
				}
				else
				{
					left++;
				}
			}
		}
	}

	private static string CompanionBackup(Vehicle v, string rel)
	{
		return System.IO.Path.Combine(System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(v.CompanionReceipt)), "vanilla", rel.Replace('/', '\\'));
	}

	private static bool ValidReceipt(Vehicle v)
	{
		try
		{
			if (new FileInfo(v.CompanionReceipt).Length > 262144)
			{
				return false;
			}
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.MaxJsonLength = 262144;
			javaScriptSerializer.RecursionLimit = 12;
			JavaScriptSerializer javaScriptSerializer2 = javaScriptSerializer;
			ReceiptData receiptData = javaScriptSerializer2.Deserialize<ReceiptData>(File.ReadAllText(v.CompanionReceipt));
			if (receiptData == null || receiptData.ModName != v.ExternalId || receiptData.Files == null || receiptData.Files.Length != v.Files.Count)
			{
				return false;
			}
			HashSet<string> hashSet = new HashSet<string>(v.Files.Keys);
			ReceiptFile[] files = receiptData.Files;
			foreach (ReceiptFile receiptFile in files)
			{
				if (receiptFile == null || receiptFile.Action != "Added" || receiptFile.RelPath == null)
				{
					return false;
				}
				string text = receiptFile.RelPath.Replace('\\', '/');
				if (!hashSet.Remove(text) || !v.Files[text].RecognizesOutput(receiptFile.DeployedSHA256) || !string.Equals(receiptFile.DeployedSHA256, ReviewHash(Target(text)), StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}
			}
			return hashSet.Count == 0;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
		catch (FormatException)
		{
			return false;
		}
	}

	private static bool InGroup(Vehicle v, string group)
	{
		if (v.Id != "corvettelcd")
		{
			if (!(group == "both"))
			{
				return group == (v.ExternalId.EndsWith("Smoke", StringComparison.Ordinal) ? "tails" : "interiors");
			}
			return true;
		}
		return false;
	}

	private static VehicleFile TireFile(int finish, string relative)
	{
		return Sidewalls[finish].Single((VehicleFile file) => "mediapc/cars/_library/Materials/" + file.Member == relative);
	}

	private static bool TireArchiveConflict()
	{
		if (!PlainVehiclePath(Target("mediapc/cars/_library/Materials.zip")) && !PlainVehiclePath(Target("mediapc/cars/_library/shaders/car_tires_pg.zip")))
		{
			return PlainVehiclePath(Target("mediapc/cars/_library/shaders/car_tires_pg/car_tires_pg.shaderbin"));
		}
		return true;
	}

	private static ZipArchive OpenTireStock(string name)
	{
		string text = Target("media/cars/_library/" + name + ".zip");
		if (!PlainVehiclePath(text))
		{
			throw new IOException("Missing original " + name + ".zip.");
		}
		return ZipFile.OpenRead(text);
	}

	private static void CheckTireShader()
	{
		using (ZipArchive zipArchive = OpenTireStock("shaders/car_tires_pg"))
		{
			ZipArchiveEntry entry = zipArchive.GetEntry("car_tires_pg.shaderbin");
			if (entry != null && entry.Length == 14080)
			{
				using (Stream stream = entry.Open())
				{
					byte[] array = new byte[(int)entry.Length];
					ReadFull(stream, array, 0, array.Length);
					if (stream.ReadByte() == -1 && Sha(array) == "0B4530398A6CD3409819A3A9289532BF3C52D18689224121DCAD986DD6870270")
					{
						return;
					}
				}
			}
		}
		throw new InvalidDataException("The tire shader has changed.");
	}

	private static List<VehiclePlan> PrepareExtras(bool enable, ref int left)
	{
		List<VehiclePlan> plans = new List<VehiclePlan>();
		foreach (bool settings in new bool[2] { false, true })
		{
			string[] array = (settings ? new string[1] { CarSettings } : TirePaths.ToArray());
			if (!enable && !array.Any(State.ContainsKey))
			{
				continue;
			}
			VehiclePlan plan = new VehiclePlan();
			int num = left;
			try
			{
				string text = ((!enable) ? "" : (settings ? SettingsBlock() : TireBlock()));
				List<KeyValuePair<string, byte[]>> list = array.Select((string rel) => new KeyValuePair<string, byte[]>(rel, (text == null) ? PartBytes(CarId, rel) : null)).ToList();
				if (!string.IsNullOrEmpty(text))
				{
					Notes.Add(text);
				}
				foreach (KeyValuePair<string, byte[]> item in list)
				{
					PrepareExtra(item.Key, item.Value, plan, ref left);
				}
				plans.Add(plan);
			}
			catch (Exception e)
			{
				if (!Busy(e))
				{
					throw;
				}
				left = num;
				Notes.Add((!enable) ? ExtrasStuck : settings ? "VHO couldn't read the car settings, so the wheel blur and backfire stay as they are." : "VHO couldn't read the tire files, so the tires stay as they are.");
			}
		}
		return plans;
	}

	private static void PrepareExtra(string rel, byte[] data, VehiclePlan plan, ref int left)
	{
		string text = Target(rel);
		string value;
		bool flag = State.TryGetValue(rel, out value);
		string text2 = (PlainVehiclePath(text) ? FpFile(text) : null);
		if (data == null && !flag)
		{
			return;
		}
		if (data != null && text2 == Sha(data))
		{
			State[rel] = text2;
			return;
		}
		if (text2 != null && text2 != value)
		{
			plan.Forget.Add(rel);
			left++;
			return;
		}
		if (text2 != null)
		{
			Unlock(text);
			byte[] array = File.ReadAllBytes(text);
			if (Sha(array) != value)
			{
				throw new IOException("File changed during review. Check " + rel);
			}
			plan.Remove.Add(rel, array);
		}
		if (data != null)
		{
			plan.Add.Add(rel, data);
		}
		else
		{
			plan.Forget.Add(rel);
		}
	}

	private static byte[] WhitenCorvetteLcd(byte[] data)
	{
		if (data.Length != 322364 || BitConverter.ToInt32(data, 32) != 140 || BitConverter.ToInt32(data, 76) != 588 || BitConverter.ToInt32(data, 80) != 546)
		{
			throw new InvalidDataException("Unexpected Corvette LCD format.");
		}
		Dictionary<int, byte[]> dictionary = new Dictionary<int, byte[]>();
		dictionary.Add(82012, Convert.FromBase64String("IIAH4AF4/P+DgQEAAAAAAA=="));
		dictionary.Add(135900, Convert.FromBase64String("IA/AA/AA/P8Dfn5+AAAAAA=="));
		dictionary.Add(136108, Convert.FromBase64String("IA/AA/AA/P8Dfn5+AAAAAA=="));
		dictionary.Add(140428, Convert.FromBase64String("IIAH4AF4/P8DAAD4AQAAAA=="));
		dictionary.Add(140604, Convert.FromBase64String("IIAH4AF4/P+DgYH/AQAAAA=="));
		dictionary.Add(161596, Convert.FromBase64String("IIAH4AF4/P8DAAD4AQAAAA=="));
		dictionary.Add(161692, Convert.FromBase64String("IIAH4AF4/P+DgYH/AQAAAA=="));
		dictionary.Add(171260, Convert.FromBase64String("IP19f9/f//+vqqqqAQAAAA=="));
		dictionary.Add(230092, Convert.FromBase64String("II/+o//o///7+fkBAAAAAA=="));
		dictionary.Add(232332, Convert.FromBase64String("IIAH4AF4/P+DgYH/AQAAAA=="));
		Dictionary<int, byte[]> dictionary2 = dictionary;
		int[] array = new int[8] { 4, 6, 6, 6, 3, 2, 0, 6 };
		int[] array2 = new int[8] { 6, 4, 6, 4, 2, 2, 2, 4 };
		int[] array3 = new int[8] { 4, 6, 5, 7, 5, 7, 7, 5 };
		int num = 0;
		for (int i = 140; i < data.Length; i += 16)
		{
			int j;
			for (j = 0; j < 8 && (data[i] & (1 << j)) == 0; j++)
			{
			}
			switch (j)
			{
			case 8:
				throw new InvalidDataException("Invalid Corvette LCD BC7 block.");
			case 4:
			case 5:
				if (((data[i] >> j + 1) & 3) != 0)
				{
					byte[] value;
					if (!dictionary2.TryGetValue(i, out value))
					{
						throw new InvalidDataException("Unexpected rotated Corvette LCD block.");
					}
					Buffer.BlockCopy(value, 0, data, i, 16);
					num++;
					continue;
				}
				break;
			}
			int num2 = j + 1 + array[j];
			int num3 = array2[j] * array3[j];
			for (int k = 0; k < num3; k++)
			{
				int num4 = num2 + k;
				int num5 = (data[i + (num4 >> 3)] >> (num4 & 7)) & 1;
				for (int l = 1; l <= 2; l++)
				{
					int num6 = num2 + l * num3 + k;
					int num7 = i + (num6 >> 3);
					int num8 = num6 & 7;
					data[num7] = (byte)((data[num7] & ~(1 << num8)) | (num5 << num8));
				}
			}
		}
		if (num != dictionary2.Count)
		{
			throw new InvalidDataException("Corvette LCD block count changed.");
		}
		return data;
	}

	private static Vehicle[] VehicleDefinitions()
	{
		return new Vehicle[15]
		{
			new Vehicle("altezza", "TOY_Altezza_99", "VML-AltezzaSmoke", "3E955EFA9A748ED4BC1BFAAAACCF60524DCDDF46284A88EB614ED08F6ED03B61", new VehicleFile("Scene/Exterior/SecondaryLights/glassCTL_a.modelbin", "07F8ED7B6C7C5EEB93784A6557D769414F190FD0645CCD1F7804BAA9CF2B66E6", "8B1D5B6AF58275F363D82573F8A5F8010DC0428866A13EE183EE6CBDD0BBC620", 62632, new MaterialEdit(6805, 12, "0l1lPHcXEjklv+k3"), new MaterialEdit(7380, 4, "npWMVQ=="), new MaterialEdit(7593, 12, "0l1lPHcXEjklv+k3"), new MaterialEdit(7903, 4, "sub9Yw==")), new VehicleFile("Scene/Exterior/SecondaryLights/taillightL_a.modelbin", "EA00860F8E12BEBAAF57C0E68286996A6774B4DA2A608097B761C4FF740EF689", "0EA3A271FF7AEF2D574B1CB99B69510C7EE7022294974A00F93A39047D99F522", "A53136605395843D5DEB59212DC014C823E3CBFF27A377BD688B960678BC2428", 520516, new MaterialEdit(11989, 12, "sPvUPBOohznrDFk4"), new MaterialEdit(12550, 4, "x2R5JQ=="), new MaterialEdit(12797, 12, "zczMPc3MzD3NzMw9"), new MaterialEdit(13078, 4, "HuMolw=="), new MaterialEdit(13325, 12, "sPvUPBOohznrDFk4"), new MaterialEdit(13868, 4, "wYlpUQ==")), new VehicleFile("Scene/Exterior/SecondaryLights/glassLTL_a.modelbin", "72CF288B65F48EBDB76E4F2D627BA26E9084AF1F33BAEC4CE88DB7A9BA1D9E28", "E29B573C72A026E7C1D209795DB06DFAC30BB879592FFE1FFBA747E7FCBAA91B", 84720, new MaterialEdit(12, 4, "8EoBAA=="), new MaterialEdit(84, 4, "8AEAAA=="), new MaterialEdit(88, 4, "8AEAAA=="), new MaterialEdit(104, 4, "IBwAAA=="), new MaterialEdit(108, 4, "CAEAAA=="), new MaterialEdit(112, 4, "CAEAAA=="), new MaterialEdit(128, 4, "KB0AAA=="), new MaterialEdit(132, 4, "KAEAAA=="), new MaterialEdit(136, 4, "KAEAAA=="), new MaterialEdit(152, 4, "UB4AAA=="), new MaterialEdit(176, 4, "uCoAAA=="), new MaterialEdit(200, 4, "6C8AAA=="), new MaterialEdit(224, 4, "6DIAAA=="), new MaterialEdit(248, 4, "IDgAAA=="), new MaterialEdit(272, 4, "4DoAAA=="), new MaterialEdit(296, 4, "0DwAAA=="), new MaterialEdit(320, 4, "WEAAAA=="), new MaterialEdit(344, 4, "2EEAAA=="), new MaterialEdit(368, 4, "UEMAAA=="), new MaterialEdit(392, 4, "QEQAAA=="), new MaterialEdit(416, 4, "yHoAAA=="), new MaterialEdit(440, 4, "+HsAAA=="), new MaterialEdit(464, 4, "QH0AAA=="), new MaterialEdit(488, 4, "iJgAAA=="), new MaterialEdit(512, 4, "UAQBAA=="), new MaterialEdit(536, 4, "XAUBAA=="), new MaterialEdit(560, 4, "vBQBAA=="), new MaterialEdit(584, 4, "rEQBAA=="), new MaterialEdit(608, 4, "3EoBAA=="), new MaterialEdit(6716, 4, "8AEAAA=="), new MaterialEdit(6764, 4, "IgEAAA=="), new MaterialEdit(6768, 4, "IgEAAA=="), new MaterialEdit(6908, 1, "BQMEv9klGQETg3kIAT7ZZH5hIHVHm/1EfaKB5J9/ajw+f2o8Pn9qPD4AAIA/"), new MaterialEdit(7142, 4, "nor0Cg=="), new MaterialEdit(7168, 4, "CAEAAA=="), new MaterialEdit(7216, 4, "WQAAAA=="), new MaterialEdit(7220, 4, "WQAAAA=="), new MaterialEdit(7328, 1, "AgMEv9klGQETg3kIARV96uKnPh9MmzY6gCy/aIp/ajw+f2o8Pn9qPD4AAIA/"), new MaterialEdit(7361, 4, "7fOs8w=="), new MaterialEdit(7388, 4, "KAEAAA=="), new MaterialEdit(7436, 4, "eQAAAA=="), new MaterialEdit(7440, 4, "eQAAAA=="), new MaterialEdit(7548, 1, "AwMEv9klGQETg3kIARV96uKnPh9MmzY6gCy/aIp/ajw+f2o8Pn9qPD4AAIA/"), new MaterialEdit(7613, 4, "5xyMFQ==")), new VehicleFile("Scene/Exterior/SecondaryLights/glassRTL_a.modelbin", "0706E4669F89846D41E9F566891C5FFC589D378F772DDF1B2B10F48311CF7E13", "035D0044561D92F683E0539AE308B0CEBD725A3C933A701933523A067F7A91F7", 84972, new MaterialEdit(12, 4, "7EsBAA=="), new MaterialEdit(84, 4, "8AEAAA=="), new MaterialEdit(88, 4, "8AEAAA=="), new MaterialEdit(104, 4, "IBwAAA=="), new MaterialEdit(108, 4, "CAEAAA=="), new MaterialEdit(112, 4, "CAEAAA=="), new MaterialEdit(128, 4, "KB0AAA=="), new MaterialEdit(132, 4, "KAEAAA=="), new MaterialEdit(136, 4, "KAEAAA=="), new MaterialEdit(152, 4, "UB4AAA=="), new MaterialEdit(176, 4, "uCoAAA=="), new MaterialEdit(200, 4, "6C8AAA=="), new MaterialEdit(224, 4, "6DIAAA=="), new MaterialEdit(248, 4, "IDgAAA=="), new MaterialEdit(272, 4, "4DoAAA=="), new MaterialEdit(296, 4, "wDwAAA=="), new MaterialEdit(320, 4, "SEAAAA=="), new MaterialEdit(344, 4, "yEEAAA=="), new MaterialEdit(368, 4, "QEMAAA=="), new MaterialEdit(392, 4, "MEQAAA=="), new MaterialEdit(416, 4, "oHoAAA=="), new MaterialEdit(440, 4, "0HsAAA=="), new MaterialEdit(464, 4, "GH0AAA=="), new MaterialEdit(488, 4, "iJgAAA=="), new MaterialEdit(512, 4, "TAUBAA=="), new MaterialEdit(536, 4, "WAYBAA=="), new MaterialEdit(560, 4, "aBUBAA=="), new MaterialEdit(584, 4, "yEUBAA=="), new MaterialEdit(608, 4, "2EsBAA=="), new MaterialEdit(6716, 4, "8AEAAA=="), new MaterialEdit(6764, 4, "IgEAAA=="), new MaterialEdit(6768, 4, "IgEAAA=="), new MaterialEdit(6908, 1, "BQMEv9klGQETg3kIAT7ZZH5hIHVHm/1EfaKB5J9/ajw+f2o8Pn9qPD4AAIA/"), new MaterialEdit(7142, 4, "nor0Cg=="), new MaterialEdit(7168, 4, "CAEAAA=="), new MaterialEdit(7216, 4, "WQAAAA=="), new MaterialEdit(7220, 4, "WQAAAA=="), new MaterialEdit(7328, 1, "AgMEv9klGQETg3kIARV96uKnPh9MmzY6gCy/aIp/ajw+f2o8Pn9qPD4AAIA/"), new MaterialEdit(7361, 4, "7fOs8w=="), new MaterialEdit(7388, 4, "KAEAAA=="), new MaterialEdit(7436, 4, "eQAAAA=="), new MaterialEdit(7440, 4, "eQAAAA=="), new MaterialEdit(7548, 1, "AwMEv9klGQETg3kIARV96uKnPh9MmzY6gCy/aIp/ajw+f2o8Pn9qPD4AAIA/"), new MaterialEdit(7613, 4, "5xyMFQ=="))),
			new Vehicle("wrx04smoke", "SUB_WRXSTi_04", "VML-WRX04Smoke", "A93476D5959B5C5353337E2CC31F2E5106E8C6DABE53D3F06421535058E04112", new VehicleFile("Scene/Exterior/SecondaryLights/glassLTL_a.modelbin", "CEFD19DF6E70FEFA53A33554A212153BC0BFE36F3549F7DA9C19A01ACC9353CE", "3747982D6C4F10AA1597DE6CF5654FF1D622BB9E1A7EB4FC0A454F93F5FD184E", 106396, new MaterialEdit(5909, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(5957, 4, "yXvDUg=="), new MaterialEdit(6173, 12, "9C0kPptnEjqbZxI6"), new MaterialEdit(6221, 4, "UyShXw==")), new VehicleFile("Scene/Exterior/SecondaryLights/glassRTL_a.modelbin", "2AD1575DE3D2240846B7D8F886E3A51A20B2F88CDDDFEA8E910EC800CC1585F9", "021B3E05B49E32425B01CEDD90CEF19E14500C8322A3993EF360F9AFC1425C92", 106396, new MaterialEdit(5909, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(5957, 4, "yXvDUg=="), new MaterialEdit(6173, 12, "9C0kPptnEjqbZxI6"), new MaterialEdit(6221, 4, "UyShXw=="))),
			new Vehicle("wrx05smoke", "SUB_WRXSTi_05", "VML-WRX05Smoke", "C3435DC84EE6D2DF5176AF38F4E1F5D5B74C0AB20F090040E1B6AC984AEB7E7C", new VehicleFile("Scene/exterior/SecondaryLights/glassLTL_a.modelbin", "E676AC8400C0648EFAE5FE0D47B575085698E9205BFD76EBD2A366A8566A72CA", "05497F35A129E02F69EC12A7D231F75451FC81F235490D9C637E16712AAF8C56", "4BF62D5616C808B541DAE0FF16522CAC82FEE0B3D53B9846C9D095CCC6D0210B", 69816, new MaterialEdit(5469, 12, "KVwPPilcDz4pXA8+"), new MaterialEdit(5517, 4, "d9G6EQ==")), new VehicleFile("Scene/exterior/SecondaryLights/glassRTL_a.modelbin", "3CB7C8F16895BC4B13BD12E011080A856DBC68880544A2E9DD9FCF99FBB22C9A", "04CCEA88FC9596E9160DD49E60F1F885565B17C842675F342B0ECA5C39037054", "8F151C848D1BFEA6F700DC0A31DC5711872F24AE2C06B4FDBD5F237255B09F79", 81376, new MaterialEdit(5557, 12, "KVwPPilcDz4pXA8+"), new MaterialEdit(5605, 4, "d9G6EQ=="))),
			new Vehicle("evo8smoke", "MIT_LancerEvoVIIIMR_04", "VML-Evo8Smoke", "2C131E25C872C845D0A836E32F1242CF0F76482E301585E3F73695DAA6549FB7", new VehicleFile("Scene/_library/scene/MIT_LancerEvo_Alt_001/Scene/exterior/secondarylights/glassLTL_a.modelbin", "EE19739CB3AB2249E75622C91DE3116E731C334895C790C186B6036255CF0B7F", "BB12FF1AE20EA969E29DBFCFF05207F6F908677646E5EEA74320EC09D0166DB8", 27000, new MaterialEdit(5721, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(5769, 4, "7fOs8w==")), new VehicleFile("Scene/_library/scene/MIT_LancerEvo_Alt_001/Scene/exterior/secondarylights/glassRTL_a.modelbin", "EDF1A153BB81A77E18203E23701A327EBA927818120250E2F6C7600D4088E690", "D6569A45C23DC1C67B1C1D7B1D33309597D838267CB8D1F143DE43F1D633F649", 26992, new MaterialEdit(5721, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(5769, 4, "7fOs8w=="))),
			new Vehicle("evo9smoke", "MIT_LancerEvoIXMR_06", "VML-Evo9Smoke", "B39F97E22E1B840ADF1AEAFADDA57CE65AC6356C2381D6CC0C26AC05E2C26485", new VehicleFile("Scene/_library/Scene/MIT_LancerEvo_Alt_001/Scene/exterior/secondarylights/glassLTL_a.modelbin", "1A8A2D4A60637FE234165CB2DAAB78D98055736DFA588D607F4131C9EDE1BF16", "DC65D09810F5C081B164A4F989EF1491372BEFEAB0EEEF73B13F3A0D18BD9DFB", 27236, new MaterialEdit(5957, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(6005, 4, "7fOs8w==")), new VehicleFile("Scene/_library/Scene/MIT_LancerEvo_Alt_001/Scene/exterior/secondarylights/glassRTL_a.modelbin", "9F0DA5AAE1C844F1379C1E15FD84684D844F62E19BA64EB26B0EC0294E7B4F0B", "71A54F421206C9B291BE53DED6AC2458907CA5B444EBF438EB33A0C2B59B44C1", 27228, new MaterialEdit(5957, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(6005, 4, "7fOs8w=="))),
			new Vehicle("rx8smoke", "MAZ_RX8R3_11", "VML-RX8Smoke", "69790940B6B56C0D6C92AAFF4DAD4EB10FFEA8A6AB3B0423B304141256C24202", new VehicleFile("Scene/Exterior/SecondaryLights/glassLTL_a.modelbin", "E42FE6F7A9AC656668F775F02F885F8B4EBA1AF706F4F00639D3100C8D18D8D9", "21E23A35015BAA4DE2B0C97254DFF0A9F076449DEE649491FCE21E784DBB195C", 79620, new MaterialEdit(4953, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(5001, 4, "7fOs8w==")), new VehicleFile("Scene/Exterior/SecondaryLights/glassRTL_a.modelbin", "B96E149251079194ADE4B16602F11D14035D10CFC8BA13EB97D715D643768E47", "6ADA34B88F6C414BC5C3B9460382422BB30AF4318877DA829B35408BC5D4EDAE", 74696, new MaterialEdit(5865, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(5913, 4, "7fOs8w=="))),
			new Vehicle("wrx08smoke", "SUB_WRXSTi_08", "VML-WRX08Smoke", "06176B85BE3EF30053146867AEE95D082A419ABA415C227300631A9EF551B54C", new VehicleFile("Scene/Exterior/SecondaryLights/glassLTL_a.modelbin", "2F5CE3561AE6FBE60172E570F298462B1B90040FA08D0E82E3E174204760F020", "CD64FA0B7EF21707BDD4BEB7BAB376B3EC7FC2EDEA2B34C932B6F5896ADF4CF2", 80040, new MaterialEdit(6537, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(6585, 4, "UviaVg==")), new VehicleFile("Scene/Exterior/SecondaryLights/glassRTL_a.modelbin", "7B6FE9A15E441AAFC94807C50405CA0C3439ED62D4C275924266791B9AA36AFB", "B0F8E1416EC136E12F0C25064ABB481FC33B16E05616172668BDB3F3DAA332C5", 80040, new MaterialEdit(6537, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(6585, 4, "UviaVg=="))),
			new Vehicle("s2000smoke", "HON_S2000_03", "VML-S2000Smoke", "40800B8C0D0705CA6AA4E63A24224DE67F473A8FC7379B0F7B01AF86F1148232", new VehicleFile("Scene/_library/scene/HON_S2000CR_Alt_001/Scene/exterior/secondarylights/glassltl_a.modelbin", "841D9026E5CD111A1ABD7F96E98826CE68F31D12140501580949679B3B25429D", "0167AA4B30DB5F82A57D13BF30769BE580B2B3F0E2D562C6C7FF92B63D2BFD62", 77772, new MaterialEdit(5637, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(5685, 4, "N3aQWA==")), new VehicleFile("Scene/_library/scene/HON_S2000CR_Alt_001/Scene/exterior/secondarylights/glassrtl_a.modelbin", "37F4D6FC181A668A1E2C188384C36AAF3B403E54F2F50932CF3C923BADA1BAB0", "4F8B007593DCE5FB3687E8B5C5D6BF4C599D8D8105BFCF45046A395C8B4A84AF", 78020, new MaterialEdit(5637, 12, "f2o8Pn9qPD5/ajw+"), new MaterialEdit(5685, 4, "N3aQWA=="))),
			new Vehicle("soarer", "TOY_Soarer_97", "VML-SoarerBlack", "D667077FE9320DC0113C4A0B7BA3586A9E6AEAC15603B4F75DC56F44CFDD725C", new VehicleFile("Scene/Interior/CenterConsole/centerConsoleBezels_a.modelbin", "E942690B6E405F090BA1A212CCA7EAEC5E2BCE0318A1E275D41F32C1F2B66AE9", "2C8B274AB81EAAA95E4224868EB05884C852DB8CDCE0B3D3E44FC4BD517892BD", 350760, new MaterialEdit(10821, 12, "CtejPArXozwK16M8"), new MaterialEdit(10869, 4, "03knvA=="), new MaterialEdit(12289, 12, "tE1nPLRNZzy0TWc8"), new MaterialEdit(12657, 4, "TCPTsw=="), new MaterialEdit(13773, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(14141, 4, "lWNaDw=="), new MaterialEdit(14429, 12, "CtejPArXozwK16M8"), new MaterialEdit(14823, 4, "fxODsQ=="), new MaterialEdit(16413, 12, "CtejPArXozwK16M8"), new MaterialEdit(16838, 4, "a+iq7g=="), new MaterialEdit(17309, 12, "WDm0PFg5tDxYObQ8"), new MaterialEdit(17730, 4, "aHcC4Q=="), new MaterialEdit(20081, 12, "CtejPArXozwK16M8"), new MaterialEdit(20425, 4, "uIxePg==")), new VehicleFile("Scene/Interior/Dash/dashPad_a.modelbin", "FD159ECDD0B471C4AA067D14CBF72D8F3B05BD31BD008D1CFEEF1F8577C7DE9F", "52CD9F43A00D569A3A5A8AF1A9A32E2BBF30DE9D7A50C74EA8531720E9FE5993", 652660, new MaterialEdit(13825, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(14225, 4, "n8yGNQ=="), new MaterialEdit(14449, 12, "CtejPArXozwK16M8"), new MaterialEdit(15062, 4, "vUA82w=="), new MaterialEdit(17521, 12, "tE1nPLRNZzy0TWc8"), new MaterialEdit(17889, 4, "TCPTsw=="), new MaterialEdit(20585, 12, "CtcjPArXIzwK1yM8"), new MaterialEdit(20633, 4, "zFqmIg=="), new MaterialEdit(20857, 12, "CtcjPArXIzwK1yM8"), new MaterialEdit(20905, 4, "zFqmIg=="), new MaterialEdit(25777, 12, "CtejPArXozwK16M8"), new MaterialEdit(26100, 4, "GAB7Cw=="), new MaterialEdit(26569, 12, "CtejPArXozwK16M8"), new MaterialEdit(26988, 4, "4XtkiQ=="), new MaterialEdit(28297, 12, "CtejPArXozwK16M8"), new MaterialEdit(28609, 4, "i7Rq1g=="), new MaterialEdit(29901, 12, "CtejPArXozwK16M8"), new MaterialEdit(30245, 4, "WZukgg==")), new VehicleFile("Scene/Interior/Dash/steeringWheel_a.modelbin", "D1E271C465A197A985AB2F2CDB56509018C6EA300B7393F3E978BDD2EDD4B683", "D16111DB35EBAE7402547F1B579D128A04D724B694A8CF58957F5D4254B321E0", 363688, new MaterialEdit(7833, 12, "CtejPArXozwK16M8"), new MaterialEdit(8382, 4, "T1FoeA=="), new MaterialEdit(8613, 12, "j8L1PI/C9TyPwvU8"), new MaterialEdit(9192, 4, "HkZ3+w=="), new MaterialEdit(9541, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(9909, 4, "2Byi7w=="), new MaterialEdit(10693, 12, "CtejPArXozwK16M8"), new MaterialEdit(11080, 4, "WSk1sA=="), new MaterialEdit(11645, 12, "CtejPArXozwK16M8"), new MaterialEdit(11989, 4, "DJ2MDw==")), new VehicleFile("Scene/Interior/Dash/vents_a__SLOD.modelbin", "A7005C78B951608F35265418459E170089AEECE0699A223D069D884BB722E709", "8594680335F41D1CDBB79D7EB949A74AF295BC704974D4E67ED98238CC1D5F1F", 57476, new MaterialEdit(6197, 12, "CtcjPArXIzwK1yM8"), new MaterialEdit(6245, 4, "zFqmIg==")), new VehicleFile("Scene/Interior/Details/speakerDoorLF_a.modelbin", "2F2974011FD5E9238BCF51BC45EFE9AB846566F7BAF1B6F73656FB472C58DEF0", "F9734FD61C321DE338E5A03974BD686432C5E5CC1C2A75A034D638E63E3CE603", 24476, new MaterialEdit(6009, 12, "Cg8kPAoPJDwKDyQ8"), new MaterialEdit(6531, 4, "tN29+g=="), new MaterialEdit(6813, 12, "zGwwPMxsMDzMbDA8"), new MaterialEdit(7335, 4, "b/spoA==")), new VehicleFile("Scene/Interior/Doors/doorCardLF_a.modelbin", "EA2AE20BB87C8DAB6DB93FC01B0D78278F7D90BF54073A343BD213B68074C328", "C35639B6AB6B928A6B2145E271CD6E638E4298321BFE154891689692CD1E99F8", 310372, new MaterialEdit(8765, 12, "CtejPArXozwK16M8"), new MaterialEdit(9159, 4, "fxODsQ=="), new MaterialEdit(9509, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(9877, 4, "lWNaDw=="), new MaterialEdit(11297, 12, "tE1nPLRNZzy0TWc8"), new MaterialEdit(11665, 4, "TCPTsw=="), new MaterialEdit(11889, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(12347, 4, "LzWvkw=="), new MaterialEdit(12569, 12, "CtejPArXozwK16M8"), new MaterialEdit(12585, 4, "a+iq7g=="), new MaterialEdit(14321, 12, "WDm0PFg5tDxYObQ8"), new MaterialEdit(14710, 4, "nPPYeQ=="), new MaterialEdit(14937, 12, "WDm0PFg5tDxYObQ8"), new MaterialEdit(15358, 4, "aHcC4Q=="), new MaterialEdit(16157, 12, "CtejPArXozwK16M8"), new MaterialEdit(16544, 4, "zrzrwg==")), new VehicleFile("Scene/Interior/Doors/doorCardLF_a__SLOD.modelbin", "0A8E5CBA3123FE18E66A04B05936951E4D11138B71825115DF48E9E055519FE5", "5EE3FCA6C3C270DF2789184693A865263B429366CB86C8541F5FCB12967044BE", 38836, new MaterialEdit(7785, 12, "tE1nPLRNZzy0TWc8"), new MaterialEdit(8153, 4, "TCPTsw=="), new MaterialEdit(8377, 12, "5z67O+c+uzvnPrs7"), new MaterialEdit(8425, 4, "tJJpzA=="), new MaterialEdit(9181, 12, "CtejPArXozwK16M8"), new MaterialEdit(9568, 4, "zrzrwg==")), new VehicleFile("Scene/Interior/Floor/floor_a.modelbin", "B1B45B044DC42491A78B857FCF218B925B959078774A6CBE008F51F61EA0F5E4", "B5C673863A145A7A8270C5EEF19A6CAA999AA3D6611C96EBF6B0936F4A24CD57", 78580, new MaterialEdit(6173, 12, "CtejPArXozwK16M8"), new MaterialEdit(6722, 4, "T1FoeA=="), new MaterialEdit(6945, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(7403, 4, "LzWvkw=="), new MaterialEdit(7621, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(7669, 4, "sYWfLg=="), new MaterialEdit(7893, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(8351, 4, "LzWvkw==")), new VehicleFile("Scene/Interior/Floor/pedals_a.modelbin", "B1F4ED31CCAFA59A27090430E927AC444EB8EF0A752967C46868DC17ABA3F48D", "AC1548FE9662EA90AEFD12C24188CF005CE2BA71CF7112879EE0CBD1B45C71B6", 172696, new MaterialEdit(9273, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(9731, 4, "LzWvkw=="), new MaterialEdit(9949, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(9997, 4, "sYWfLg==")), new VehicleFile("Scene/Interior/Pillar/overheadConsole_a.modelbin", "D079C84B422C24D8267CC36B22576E09A50F674D543AD63C9A1297DF26EF283D", "1C7A1A93508CE9363BE7C6A73EB000ADBB9C20C86E7EE29E545E6C61C7F4F095", 288768, new MaterialEdit(7829, 12, "CtejPArXozwK16M8"), new MaterialEdit(8223, 4, "fxODsQ=="), new MaterialEdit(8537, 12, "+u1rPPrtazz67Ws8"), new MaterialEdit(9119, 4, "Np9nbQ=="), new MaterialEdit(9373, 12, "CtejPArXozwK16M8"), new MaterialEdit(9867, 4, "tyIJtA=="), new MaterialEdit(10769, 12, "CtejPArXozwK16M8"), new MaterialEdit(11318, 4, "T1FoeA=="), new MaterialEdit(11541, 12, "u7cEPLu3BDy7twQ8"), new MaterialEdit(11589, 4, "N+KAag==")), new VehicleFile("Scene/Interior/Pillar/overheadConsole_a__SLOD.modelbin", "0CD64D243F59749FAD9922FFFC590FB421161D0AC25B89C5F5C92EE1E5936473", "4ABEA9EF9912807428E7A0A0C6F23744FA9ABA6C94B4F9459E0BD9CE2652C2F2", 36108, new MaterialEdit(7353, 12, "+u1rPPrtazz67Ws8"), new MaterialEdit(7935, 4, "Np9nbQ=="), new MaterialEdit(8165, 12, "j8L1PI/C9TyPwvU8"), new MaterialEdit(8573, 4, "LSwHBw=="), new MaterialEdit(8797, 12, "CtejPArXozwK16M8"), new MaterialEdit(9346, 4, "T1FoeA=="), new MaterialEdit(9633, 12, "CtejPArXozwK16M8"), new MaterialEdit(10027, 4, "fxODsQ=="), new MaterialEdit(10501, 12, "WDm0PFg5tDxYObQ8"), new MaterialEdit(10890, 4, "nPPYeQ=="), new MaterialEdit(11797, 12, "CtejPArXozwK16M8"), new MaterialEdit(12152, 4, "1/2Ovw=="), new MaterialEdit(13153, 12, "CtejPArXozwK16M8"), new MaterialEdit(13540, 4, "7j9TLw==")), new VehicleFile("Scene/Interior/Seats/parcelShelf_a.modelbin", "D13B19D951281A316F4F8576CCF88EC52F12020154867A3CF049D0AAA84763E6", "279D4C2ECD1A5FBCDECC2C07997F6F4A3FCCFAF0FDA94E46D7D99501475461C1", 106240, new MaterialEdit(6429, 12, "CtejPArXozwK16M8"), new MaterialEdit(6823, 4, "fxODsQ=="), new MaterialEdit(7105, 12, "t6MdPLejHTy3ox08"), new MaterialEdit(7627, 4, "W+K9jA=="), new MaterialEdit(7849, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(8307, 4, "LzWvkw=="), new MaterialEdit(8593, 12, "CtejPArXozwK16M8"), new MaterialEdit(8987, 4, "fxODsQ=="), new MaterialEdit(9205, 12, "+u1rPPrtazz67Ws8"), new MaterialEdit(9253, 4, "wjp2ow==")), new VehicleFile("Scene/Interior/Seats/rearSeats_a__SLOD.modelbin", "DC05DF8ACC02DBCB3C166E442276D4E2769C9460E8DE0E5514AF5D1FA3209FF7", "F7DD7646A64DD79A3ABEF65B4F59297B6A805B743542B3F1A363A107EA77A82C", 172808, new MaterialEdit(6565, 12, "CtcjPArXIzwK1yM8"), new MaterialEdit(6613, 4, "oeuoZQ=="), new MaterialEdit(6901, 12, "CtejPArXozwK16M8"), new MaterialEdit(7295, 4, "fxODsQ=="), new MaterialEdit(7525, 12, "j8L1PI/C9TyPwvU8"), new MaterialEdit(8029, 4, "MQFjCQ=="), new MaterialEdit(8981, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(9029, 4, "sYWfLg==")), new VehicleFile("Scene/Interior/Seats/seatBeltL_a.modelbin", "E7EC9BFA016DF76A40D0265362D168460AEE850034BBD6B860C5C2BA80D4D5E5", "E752C88BF06C0C37FCCFD00737A53B7CB040DC60A0A7E55D8C02F94E83FE65B9", 382656, new MaterialEdit(8185, 12, "CtcjPArXIzwK1yM8"), new MaterialEdit(8233, 4, "oeuoZQ=="), new MaterialEdit(8521, 12, "CtejPArXozwK16M8"), new MaterialEdit(8915, 4, "fxODsQ=="), new MaterialEdit(9145, 12, "j8L1PI/C9TyPwvU8"), new MaterialEdit(9649, 4, "MQFjCQ=="), new MaterialEdit(10597, 12, "u7cEPLu3BDy7twQ8"), new MaterialEdit(10645, 4, "N+KAag=="), new MaterialEdit(10869, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(11424, 4, "Xygp1w=="), new MaterialEdit(11645, 12, "6njVO+p41TvqeNU7"), new MaterialEdit(11725, 4, "wEgR+w=="), new MaterialEdit(11953, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(12001, 4, "sYWfLg=="), new MaterialEdit(12709, 12, "CtejPArXozwK16M8"), new MaterialEdit(13128, 4, "qIBPFQ=="), new MaterialEdit(13353, 12, "WDm0PFg5tDxYObQ8"), new MaterialEdit(13774, 4, "v7znqA=="), new MaterialEdit(14001, 12, "WDm0PFg5tDxYObQ8"), new MaterialEdit(14422, 4, "v7znqA==")), new VehicleFile("Scene/Interior/Seats/seatL_a.modelbin", "D2BCF46A8A7B40DFC75CCD7253C30DB71D3B6A77495ED4321610399998D5D78A", "87D7BEFE465841D05677F36E0C5A7022F8AE28D9748DDBAD36E44228F9FEA436", 488172, new MaterialEdit(6597, 12, "u7cEPLu3BDy7twQ8"), new MaterialEdit(6645, 4, "N+KAag=="), new MaterialEdit(6865, 12, "+u1rPPrtazz67Ws8"), new MaterialEdit(6913, 4, "wjp2ow=="))),
			new Vehicle("gloriablack", "NIS_Gloria_95", "VML-GloriaBlack", "27537C29F8E4B1547DEC1E11B5735DA3A21EA248E0FCF46EC851F92EC78293C3", new VehicleFile("Scene/Interior/CenterConsole/centerConsoleBezels_a.modelbin", "EB5DC03C309E061438577A6F6E632FD655582CAA6AD9A6E448DCAD8D401C70B1", "BA796F8B2855883BB75D859C60B8A5D7C1459D02FFCB2B2E943F86B0C15A39DF", 364652, new MaterialEdit(13785, 12, "9P1UPPT9VDz0/VQ8"), new MaterialEdit(14129, 4, "cVoHQA==")), new VehicleFile("Scene/Interior/Doors/doorCardLF_a.modelbin", "9AE3825D0DA392DD91ACAC2C72B0080D22C6BB9D8B7AB026C24F23A11A9D2B95", "D80F16CB4246180D71DA9C713FED06B480003675D4B19B6651175D28E0562BB4", 360996, new MaterialEdit(9329, 12, "9P1UPPT9VDz0/VQ8"), new MaterialEdit(9673, 4, "cVoHQA==")), new VehicleFile("Scene/Interior/Doors/doorCardLR_a.modelbin", "AF740BEEA300A697C81F8D0951C0C6EEF37A7AC2CFF0527240D96757F8B47862", "BCEA1EED89D1E14540BA8C233FA3CC322ED02BD03250A3127DFECB3AC6336D59", 186508, new MaterialEdit(8073, 12, "9P1UPPT9VDz0/VQ8"), new MaterialEdit(8417, 4, "cVoHQA==")), new VehicleFile("Scene/Interior/Floor/floor_a.modelbin", "EEA18CD66CDAE4AC51E55C274A4B677D29864273F7F4C6D89153952C6B67977E", "37D0686386BCA46928CF2F191EB6EC9E87DCC1B78801A65DB76E846DC0125C4C", 66516, new MaterialEdit(7357, 12, "QmDlO0Jg5TtCYOU7"), new MaterialEdit(7405, 4, "a469AA==")), new VehicleFile("Scene/Interior/Floor/floor_a__SLOD.modelbin", "39BB8FD220242FC6024EA61A65B269B9060D36FFB19A2E602B2A72E564316409", "28BCD695F74DA55D31B992B5D6BA1BC59D86D0683EF20C0A364C3054C646E284", 45948, new MaterialEdit(6521, 12, "QmDlO0Jg5TtCYOU7"), new MaterialEdit(6998, 4, "BAoXiQ=="), new MaterialEdit(7293, 12, "QmDlO0Jg5TtCYOU7"), new MaterialEdit(7770, 4, "lXKHgQ==")), new VehicleFile("Scene/Interior/Pillar/overheadConsole_a.modelbin", "C15C9EE6365EF72AEA3FB967E9C88BF60B8BD71179A90C06357BFBC7C4C1ABBC", "B2C48C1B404C3A43BCB5316F5258738C7B804D85860CF654C33431BE01F9B46C", 209328, new MaterialEdit(10169, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(10758, 4, "3HHUCQ==")), new VehicleFile("Scene/Interior/Pillar/pillarTrim_a.modelbin", "EBE770D7388D9943C624092DFC138BDF7447F018DBF5DC4CC235F1A02386B8E8", "B13FDC9A7AB169D6E449E1C6D15705E755D9D88E11F4BD3CE92D285E53814E6E", 481448, new MaterialEdit(7989, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(8546, 4, "0IufqQ=="), new MaterialEdit(9909, 12, "QmDlO0Jg5TtCYOU7"), new MaterialEdit(9957, 4, "a469AA==")), new VehicleFile("Scene/Interior/Pillar/pillarTrim_race.modelbin", "39A783EE4FD0F8B0962FE9D154D2C30DCBE0FCF0814F66376D98F3F965D9C8A0", "507A4BFA552D1EA614B475F005DDEB4A2086C4D518608A2969FF8D46F7E4390E", 388544, new MaterialEdit(7261, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(7818, 4, "0IufqQ=="), new MaterialEdit(8817, 12, "QmDlO0Jg5TtCYOU7"), new MaterialEdit(8865, 4, "a469AA==")), new VehicleFile("Scene/Interior/Seats/parcelShelf_a.modelbin", "089E00B240C0A3F8CBBC91FD6E07B11227D3922B8F555C7C578EF0740DA7D9AB", "C3AD5C96E16913A48F1BCF7920A4F6AE70278AA036645FBADD87AEF66A3776E2", 150760, new MaterialEdit(7157, 12, "9P1UPPT9VDz0/VQ8"), new MaterialEdit(7501, 4, "cVoHQA=="), new MaterialEdit(7793, 12, "MQisPDEIrDwxCKw8"), new MaterialEdit(7841, 4, "sRi95w=="), new MaterialEdit(8065, 12, "46WbPOOlmzzjpZs8"), new MaterialEdit(8583, 4, "m3bf4A==")), new VehicleFile("Scene/Interior/Seats/parcelShelf_a__SLOD.modelbin", "D285571157624B2977BFC3D627A9B7C8A0F354F9C8D255EADB35CCFB4DCCF756", "52B9527EF3F5652EA81165FA35D91B927CAEA5D4891F9CAF0BC22EC315685336", 73372, new MaterialEdit(6573, 12, "MQisPDEIrDwxCKw8"), new MaterialEdit(6621, 4, "sRi95w=="), new MaterialEdit(8417, 12, "MQisPDEIrDwxCKw8"), new MaterialEdit(8964, 4, "82G4eA==")), new VehicleFile("Scene/Interior/Seats/seatBeltL_a.modelbin", "F399F9247AB847D98C3C7929B0A3D7D3C187FA825494D960D486AEB28A6C8CD1", "B89A481E91B3391D46D10132CC389DBDD6A3E4A356865980CDC162B8F9E925DC", 427568, new MaterialEdit(8301, 12, "9P1UPPT9VDz0/VQ8"), new MaterialEdit(8645, 4, "cVoHQA=="), new MaterialEdit(11093, 12, "MQisPDEIrDwxCKw8"), new MaterialEdit(11640, 4, "82G4eA==")), new VehicleFile("Scene/Interior/Seats/seatL_a.modelbin", "27F3D2DCABB3E02D2F11DC0F442317EB5B800817BF37607F2DF6114770D984C8", "88A717F47D9CEF3AA600AED5CA50D1925312736EB956ADAD519375AC22AF5DBE", 276992, new MaterialEdit(6821, 12, "9P1UPPT9VDz0/VQ8"), new MaterialEdit(7165, 4, "cVoHQA=="), new MaterialEdit(8025, 12, "46WbPOOlmzzjpZs8"), new MaterialEdit(8543, 4, "m3bf4A=="))),
			new Vehicle("chaser91black", "TOY_ChaserGT_91", "VML-Chaser91Black", "D55A242B29BF33C050DD01745C81793E7FAB462B2DD26E1D78C9A3F9F487B123", new VehicleFile("Scene/Interior/CenterConsole/centerConsoleBezels_a.modelbin", "81E8FD21B83188B4E318D6AC9DEA9836B39F48F6E3676AFEBC00AB53497659D6", "F42D13718F81351986BC7D58A0E2D8E57FA505FD2B0414EC5CB62ADFFE864AB5", 134048, new MaterialEdit(13385, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(13939, 4, "Z6RNPQ==")), new VehicleFile("Scene/Interior/Dash/dashPad_a.modelbin", "CABC2506D7DB2BBBD8BC026182545A0E1636BDDB87509C87C65C5A1507003294", "C5B1F49E955E74CECEE7312D0BECDC88E62201A0376D499702EE874FCCEC889F", 449612, new MaterialEdit(20657, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(21261, 4, "dJjQpg==")), new VehicleFile("Scene/Interior/Dash/dashStructure_a.modelbin", "5F91AE4B005D5867191483A52A139BFEBB45FB9123108FC15157BC53A596646B", "7D0294B7CE4C1D19169021C94BB72F4D339BE8B81BD82DEE3DB5078821CA49CB", 255096, new MaterialEdit(13577, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(14181, 4, "aGtClQ==")), new VehicleFile("Scene/Interior/Doors/doorCardLF_a.modelbin", "ACF668F2D67CC15E733E1048D94C60FF655946BE2BE27DD0A055338FFDA03A0E", "AA0AD5ABCF87FC62F3C70B622599FEF2B7760EF0CED7691E2D48445B20A2ECF7", 321364, new MaterialEdit(15485, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(16089, 4, "2IG+Uw=="), new MaterialEdit(16441, 12, "CtcjPArXIzwK1yM8"), new MaterialEdit(16885, 4, "NrpvsQ=="), new MaterialEdit(17105, 12, "QmBlPEJgZTxCYGU8"), new MaterialEdit(17153, 4, "d+8xrA=="), new MaterialEdit(17377, 12, "vHQTPLx0Ezy8dBM8"), new MaterialEdit(17931, 4, "M74EOw==")), new VehicleFile("Scene/Interior/Doors/doorCardLR_a.modelbin", "293BFB5E7552354DBB85EC14FE3B36A3E79556D82C87E28045A9FB3B8CA5C34C", "540FB53F35A033CEEB76ACF3FFCD4DAFEAA936CB4E3DC00BD978A358A27B9DB2", 238664, new MaterialEdit(12137, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(12741, 4, "2IG+Uw=="), new MaterialEdit(13849, 12, "CtcjPArXIzwK1yM8"), new MaterialEdit(14293, 4, "NrpvsQ=="), new MaterialEdit(14513, 12, "QmBlPEJgZTxCYGU8"), new MaterialEdit(14561, 4, "d+8xrA=="), new MaterialEdit(14785, 12, "vHQTPLx0Ezy8dBM8"), new MaterialEdit(15339, 4, "M74EOw==")), new VehicleFile("Scene/Interior/Floor/floor_a.modelbin", "B740BCB8888CF57B3769B276C197B13C8BBD9887CE6501149B9CC0E1F196589C", "AFB684214F4C21503E747477EF8BEF14D76FDFAD53F24639C4F41D87D060B301", 10092, new MaterialEdit(6025, 12, "vHQTPLx0Ezy8dBM8"), new MaterialEdit(6611, 4, "cCv3Cg==")), new VehicleFile("Scene/Interior/Floor/pedals_a.modelbin", "B5F97EF6873445F4143C30E8A8705117DE0AE7BFF614AE40A6164B421824D3AF", "B28471860203F8DC232044EDF5DBA857FBE3DD1ACF156EF59F9406C9A23BC354", 221768, new MaterialEdit(11593, 12, "vHQTPLx0Ezy8dBM8"), new MaterialEdit(12179, 4, "cCv3Cg==")), new VehicleFile("Scene/Interior/Pillar/overheadConsole_a.modelbin", "5E908CFF5A3AB7F3121CA1B4B8FE3ED1B52299DA11A576E00E262D23D6D818DC", "44F8C52D33B75B6D0F758C0AF07A463577CE3107A045FCCC04808E18E8A37043", 298184, new MaterialEdit(18893, 12, "CtcjPArXIzwK1yM8"), new MaterialEdit(19497, 4, "+Lsf2Q=="), new MaterialEdit(21253, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(21807, 4, "Z6RNPQ==")), new VehicleFile("Scene/Interior/Seats/parcelShelf_a.modelbin", "9C43FE6C978E1E966B61B4E20B2F748AB9F4984DF6DCF1BD1697FB276F2D5A9B", "49BA89F930C7877A56481FDF0F010B6E5BBAB87184CC5FFA04E86812DDA135EE", 188976, new MaterialEdit(10657, 12, "QmBlPEJgZTxCYGU8"), new MaterialEdit(10705, 4, "d+8xrA=="), new MaterialEdit(11377, 12, "vHQTPLx0Ezy8dBM8"), new MaterialEdit(11393, 4, "QIju7g==")), new VehicleFile("Scene/Interior/Seats/rearSeats_a__SLOD.modelbin", "6FDD6269D91A361A2E55677083EB587B178518665EB99937B7C41E56F9BCF806", "9CB8D72D1F9A0D1C748FBAFF840477E918D84E4D9CD250A0D9F27771E6E6A25F", 134296, new MaterialEdit(10785, 12, "QmBlPEJgZTxCYGU8"), new MaterialEdit(10833, 4, "d+8xrA==")), new VehicleFile("Scene/Interior/Seats/seatL_a.modelbin", "BE9FD11C8CB464FB2E8312F4494DF720F0EF417F4163046101029781A6413ED9", "3BD13023F97E540B986BF0E4914C16B53404E0A380CE70A1B57E4DF5EC046406", 266124, new MaterialEdit(7449, 12, "QmBlPEJgZTxCYGU8"), new MaterialEdit(7497, 4, "d+8xrA=="))),
			new Vehicle("starionblack", "MIT_Starion_88", "VML-StarionBlack", "FABD7D424FEFF66428F2CB448C5A5DD3DD0F76CC279AEAC4C3B83251E2DC76B6", new VehicleFile("Scene/Interior/Doors/doorCardLF_a.modelbin", "80C1FBA8D003E6D86657E190BF044823F51652745C9104B416C0A36A2C47DD6B", "655114F7687E2EAF44162ABAD68F54B31E31F70F1D8B5CDF722E9937B8A87715", 271132, new MaterialEdit(10225, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(10273, 4, "+movXg=="), new MaterialEdit(11797, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(11845, 4, "Q9TOAA=="), new MaterialEdit(12077, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(12774, 4, "/6Bhtg=="), new MaterialEdit(14273, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(14667, 4, "fcDNzQ=="), new MaterialEdit(16213, 12, "zczMPM3MzDzNzMw8"), new MaterialEdit(16748, 4, "Bh8QRA=="), new MaterialEdit(17985, 12, "zczMPM3MzDzNzMw8"), new MaterialEdit(18404, 4, "l8rh5w==")), new VehicleFile("Scene/Interior/Floor/floor_a.modelbin", "3413A906667C5FC510F8688AAF59F965D0F39F34F3AB49AA8D588AD3190FF29B", "3B81BCB857D0B6A54305C198E2107E81DDA51B0AE61274EF501ED47D7CDB372C", 73532, new MaterialEdit(6649, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(6697, 4, "Q9TOAA==")), new VehicleFile("Scene/Interior/Pillar/overheadConsole_a.modelbin", "382B617A586761610C8055D204050FC99CEB1731D839E71887A50B1B31B65AE8", "0AB827E65EB22349F8D70E373F9BD720BD9B2979C890C148B97109EE52B1016F", 205452, new MaterialEdit(10597, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(11085, 4, "UKeNQA=="), new MaterialEdit(13841, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(13889, 4, "yzHVTA=="), new MaterialEdit(14857, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(14905, 4, "Q9TOAA==")), new VehicleFile("Scene/Interior/Seats/parcelShelf_a.modelbin", "516DDA962BDAD9AB5A45B53CFFBD6D80F4C28681D660C27B4A9677E39EBA09CB", "56EF05E15E4F16289AA60CCFAF8B58B712DAA517D6ED9D64BB81E5063F9D1B24", 103736, new MaterialEdit(8337, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(8845, 4, "D9ziBw=="), new MaterialEdit(9197, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(9779, 4, "1nt6Xw=="), new MaterialEdit(10305, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(10731, 4, "WP5oXA=="), new MaterialEdit(14109, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(14644, 4, "9Re/5g==")), new VehicleFile("Scene/Interior/Seats/seatL_a.modelbin", "8CBA2EEA77A890E21C2A3A3FEA1DB619ABB062E808CECFFC3E676AC52BE63416", "DE572E9DAA0C14B7512FA25321592E4F61C891052BA5EEE74C83EA1D5E3D38B9", 573328, new MaterialEdit(10985, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(11567, 4, "1nt6Xw=="), new MaterialEdit(12501, 12, "QmBlPEJgZTxCYGU8"), new MaterialEdit(12517, 4, "a4VcUQ=="), new MaterialEdit(12749, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(13177, 4, "a4Q7gg=="), new MaterialEdit(14157, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(14563, 4, "a4Q7gg=="), new MaterialEdit(14793, 12, "bxIDPG8SAzxvEgM8"), new MaterialEdit(15084, 4, "a4Q7gg=="), new MaterialEdit(15313, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(15604, 4, "9Re/5g=="), new MaterialEdit(16549, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(17057, 4, "D9ziBw=="), new MaterialEdit(17345, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(17853, 4, "8klmDw=="), new MaterialEdit(18833, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(19368, 4, "9Re/5g=="))),
			new Vehicle("impreza22bblack", "SUB_Impreza22b_98", "VML-Impreza22BBlack", "78599C7F253B3131C20D502C59E0F732C76C76254F4FE72873D68EF3B51C4E9E", new VehicleFile("Scene/Interior/Doors/doorCardLF_a.modelbin", "25942FCD4096EECA0A210C678DEF5E495EAB09F4C8E66110B0A665ECA8AABDC6", "11FD0FFC40691C71E791C4276D5F6F1CC475B7D65C2FA6720FAC82BEB0789D4F", 708800, new MaterialEdit(9045, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(9567, 4, "pW1R+w==")), new VehicleFile("Scene/Interior/Floor/floor_a.modelbin", "320E98CDDD74A9924681400AB46BCC01C0AF61E9AC32FD23816EFF9866C46D04", "5EB40413A38CD4CA3B5AA644B149A17F43BC90A7F82F1F10B0F4564C43D3D02B", 121608, new MaterialEdit(7001, 12, "vHQTPLx0Ezy8dBM8"), new MaterialEdit(7583, 4, "+hkA0w=="), new MaterialEdit(10481, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(11003, 4, "pW1R+w==")), new VehicleFile("Scene/Interior/Pillar/overheadConsole_a.modelbin", "3D9AED2B6EE6EA07AD1145943EEBB7B155FEC692FE7BF356A6B366B375F1924E", "F79FD26A08E21BBB6CCF686A7F4A17D9BC1BAD8604847E0E5CC7A13CC98C3CDB", 357252, new MaterialEdit(7349, 12, "QmBlPEJgZTxCYGU8"), new MaterialEdit(7365, 4, "PA2LfQ==")), new VehicleFile("Scene/Interior/Seats/parcelShelf_a.modelbin", "6881FBF08C2EB4B77A4E9DF51988E1946DA2DC365F797A3299CD43FF7CD28606", "F3DACA5520BAF10987984B108BB48319CB5BB598CB72C01F4E6F6DC09399D786", 93140, new MaterialEdit(5529, 12, "QmBlPEJgZTxCYGU8"), new MaterialEdit(5545, 4, "PA2LfQ=="), new MaterialEdit(7405, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(7927, 4, "pW1R+w==")), new VehicleFile("Scene/Interior/Seats/seatBeltL_a.modelbin", "E8FDBF04F5A1CB85F08A03DA4DFC23A7D9281DA25AFD66421A9E08FE6876FEC8", "01C4747CA5B8CD354A5F2BB023F4CB56511899437F7C25C4162B522B149CD0A9", 551416, new MaterialEdit(7477, 12, "j8J1PI/CdTyPwnU8"), new MaterialEdit(7525, 4, "GmudbQ=="), new MaterialEdit(16481, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(17003, 4, "pW1R+w==")), new VehicleFile("Scene/Interior/Seats/seatL_a.modelbin", "08B9B7FEC7E263A7AA999E573EA8D89BA94D1380629A67F6CD2BED28F240865F", "8A2FFBBC7F36A8958BE7BFB8A5ACC54E820F803B3849A73EE216C631F77F6EEE", 342536, new MaterialEdit(6329, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(6851, 4, "pW1R+w=="))),
			new Vehicle("lfablack", "LEX_LFA_10", "VML-LFABlack", "D21E84C14ED03752DE51AEA6C3C58776242D7671C71E6E725B53C2B6C8BC06B4", new VehicleFile("Scene/Interior/Floor/floor_a.modelbin", "43E910EA36B4A41A353BC7765CC4B9FC27F008AA410595E3A6156ACB666F830B", "C16B4A8E3161A7E44372B82DDB8EB98498866A184672AC5EF121819849ED38E5", 222888, new MaterialEdit(8817, 12, "vHQTPLx0Ezy8dBM8"), new MaterialEdit(8865, 4, "IOTuHA==")), new VehicleFile("Scene/Interior/Pillar/pillarTrim_a.modelbin", "192BD7A3540768284B06FEDB2D86A77A895B53D225958A0E24ED1FD865B73C5F", "A4F93A1281E60C291A4B11135C66DE8A52AF22B3432BAF6CD16D90A61198F15B", 82520, new MaterialEdit(7137, 12, "vHQTPLx0Ezy8dBM8"), new MaterialEdit(7185, 4, "IOTuHA==")), new VehicleFile("Scene/Interior/Seats/seatL_a.modelbin", "FE9C1513986D98991E36CC3C35C79BB309A8134261D1DE7B0BF93BAC391DF79B", "E449B3CC7451FCCA908865B55F47D307806E0608BF67670CB6E8AB7261885E18", 140140, new MaterialEdit(6869, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(7395, 4, "J8DIkA==")), new VehicleFile("Scene/Interior/Seats/seatR_a.modelbin", "50FA67B0F3DD389A61716ADBA69F16939C6D6EBBEE1F950B5E919FD611558B16", "B4F7D7065C423E41712CDFE4C1C3B3E6982AF22FEA11DD652A8BC3050CF3D5DC", 140108, new MaterialEdit(6837, 12, "pptEPKabRDymm0Q8"), new MaterialEdit(7363, 4, "J8DIkA=="))),
			new Vehicle("corvettelcd", "CHE_CorvetteZR1_95", "VML-Corvette95WhiteLCD", "A427CAB9E16829991F4B82C8328793FB9F1D5A271E601459943B97706DC85220", new VehicleFile("UI/Textures/CHE_CorvetteZR1_95.swatchbin", "5F605D96A02A1682AABA899FEA15FBF90D8FA413561B16E28B9722BFA18961EB", "EE3865E16F24E369748151231202EC67E3DD8895D88429136BEA134534C46672", 322364, WhitenCorvetteLcd))
		};
	}

	private static string TabOf(Mod m)
	{
		if (m.Id == "huda")
		{
			return "HUD";
		}
		if (!m.IsVehicle && m.Disk == null && !(m.Id == "logo") && !(m.Id == "splash"))
		{
			return "GAME";
		}
		return "CUSTOM";
	}

	private static int Rank(Mod m)
	{
		int num = Array.IndexOf(RowOrder, m.Id);
		if (num >= 0)
		{
			return num;
		}
		return RowOrder.Length;
	}

	private static bool HasRow(Mod m)
	{
		if (!m.InVehiclePreset && m.Id != "huda" && m.Id != "left4")
		{
			if (!VisibleOption(m))
			{
				return m.Disk != null;
			}
			return true;
		}
		return false;
	}

	private static string CountAs(Mod m)
	{
		if (m.InVehiclePreset)
		{
			if (!InGroup(Vehicles[m.Id], "tails"))
			{
				return "interiors";
			}
			return "tails";
		}
		return PackageOwner(m.Id);
	}

	private static DockPanel HeadRow(string key, string id)
	{
		DockPanel dockPanel = new DockPanel();
		dockPanel.Margin = new Thickness(2.0, 0.0, 2.0, 7.0);
		DockPanel dockPanel2 = dockPanel;
		TextBlock textBlock = new TextBlock();
		textBlock.FontSize = 13.0;
		textBlock.TextAlignment = TextAlignment.Right;
		textBlock.TextWrapping = TextWrapping.Wrap;
		textBlock.MaxWidth = 330.0;
		TextBlock textBlock2 = textBlock;
		DockPanel.SetDock(textBlock2, Dock.Right);
		dockPanel2.Children.Add(textBlock2);
		dockPanel2.Children.Add(Heading2(key));
		Notes2[id] = textBlock2;
		return dockPanel2;
	}

	private static void ShowNotes2()
	{
		foreach (KeyValuePair<string, TextBlock> item in Notes2)
		{
			item.Value.Text = States[item.Key].Text;
			item.Value.Foreground = States[item.Key].Foreground;
		}
	}

	private static void AddRow(UIElement row)
	{
		Find<StackPanel>("List").Children.Add(row);
	}

	private static Border Shelf(string tab, UIElement child, bool under)
	{
		Border border = new Border();
		border.Tag = tab;
		border.Child = child;
		border.Margin = new Thickness(under ? 46 : 6, (!under) ? 6 : 0, 14.0, 8.0);
		border.Padding = new Thickness(under ? 12 : 16, under ? 8 : 12, under ? 12 : 16, under ? 8 : 12);
		border.CornerRadius = new CornerRadius(6.0);
		border.Background = Brush("#140F24");
		border.BorderThickness = new Thickness(1.0);
		border.BorderBrush = Brush("#40335F");
		return border;
	}

	private static TextBlock Words2(string key, double size, string color)
	{
		TextBlock t = new TextBlock
		{
			FontSize = size,
			Foreground = Brush(color),
			TextWrapping = TextWrapping.Wrap
		};
		UiText(delegate
		{
			t.Text = T(key);
		});
		return t;
	}

	private static TextBlock Heading2(string key)
	{
		TextBlock textBlock = Words2(key, 12.0, "#64E8DA");
		textBlock.FontWeight = FontWeights.Bold;
		return textBlock;
	}

	private static TextBlock More(string page)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.FontSize = 13.0;
		textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 0.0);
		textBlock.HorizontalAlignment = HorizontalAlignment.Left;
		TextBlock textBlock2 = textBlock;
		Run run = new Run();
		Hyperlink hyperlink = new Hyperlink(run);
		hyperlink.NavigateUri = new Uri("https://github.com/madvillainwill/VHO-ViBECHECK-HORiZON-OVERHAUL/blob/main/docs/" + page);
		hyperlink.Foreground = Brush("#73EEE1");
		Hyperlink hyperlink2 = hyperlink;
		UiText(delegate
		{
			run.Text = T("More on GitHub") + " ↗";
		});
		hyperlink2.RequestNavigate += delegate(object s, RequestNavigateEventArgs e)
		{
			e.Handled = true;
			if (TestMode || Headless)
			{
				return;
			}
			try
			{
				Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri)
				{
					UseShellExecute = true
				});
			}
			catch
			{
				SetStatus(e.Uri.AbsoluteUri);
			}
		};
		textBlock2.Inlines.Add(hyperlink2);
		return textBlock2;
	}

	private static Border Section(string tab, string key)
	{
		Border border = new Border();
		border.Tag = tab;
		border.Child = Heading2(key);
		border.BorderBrush = Brush("#40365C");
		border.BorderThickness = new Thickness(0.0, 1.0, 0.0, 0.0);
		border.Margin = new Thickness(14.0, 6.0, 14.0, 0.0);
		border.Padding = new Thickness(0.0, 7.0, 0.0, 3.0);
		return border;
	}

	private static RadioButton Choice(string group, string title, string caption, bool translate)
	{
		StackPanel stackPanel = new StackPanel();
		TextBlock textBlock = new TextBlock();
		textBlock.FontSize = 15.5;
		textBlock.FontWeight = FontWeights.SemiBold;
		textBlock.Foreground = Brush("#F8F5FF");
		textBlock.TextWrapping = TextWrapping.Wrap;
		TextBlock textBlock2 = textBlock;
		TextBlock textBlock3 = new TextBlock();
		textBlock3.FontSize = 13.0;
		textBlock3.Foreground = Brush("#BEB3DB");
		textBlock3.TextWrapping = TextWrapping.Wrap;
		textBlock3.Margin = new Thickness(0.0, 1.0, 0.0, 0.0);
		TextBlock textBlock4 = textBlock3;
		stackPanel.Children.Add(textBlock2);
		stackPanel.Children.Add(textBlock4);
		textBlock2.Text = (translate ? T(title) : title);
		textBlock4.Text = T(caption);
		RadioButton radioButton = new RadioButton();
		radioButton.Style = (Style)W.FindResource("MapChoice");
		radioButton.GroupName = group;
		radioButton.Content = stackPanel;
		radioButton.Margin = new Thickness(0.0, 0.0, 0.0, 5.0);
		RadioButton radioButton2 = radioButton;
		AutomationProperties.SetName(radioButton2, textBlock2.Text + ". " + textBlock4.Text);
		return radioButton2;
	}

	private static string PresetMap(string name)
	{
		string value;
		if (!State.TryGetValue("cfg|hudMapPreset1|" + name, out value) || !(value == "clear"))
		{
			return "terrain";
		}
		return "clear";
	}

	private static List<HudPick> HudPicks()
	{
		List<HudPick> list = new List<HudPick>();
		list.Add(new HudPick
		{
			Id = "vho",
			Title = "VHO (suggested)",
			Caption = "Cell-shade Gen2 terrain minimap, with every HUD piece placed and sized.",
			Layout = "behind:0,0,100,1,1",
			Map = "terrain",
			Translate = true
		});
		list.Add(new HudPick
		{
			Id = "plain",
			Title = "VHO, no terrain",
			Caption = "Same HUD with the original minimap style.",
			Layout = "behind:0,0,100,1,1",
			Map = "clear",
			Translate = true
		});
		List<HudPick> list2 = list;
		foreach (string item in State.Keys.Where((string k) => k.StartsWith("cfg|hudPreset1|", StringComparison.Ordinal)).OrderBy((string k) => k, StringComparer.CurrentCultureIgnoreCase))
		{
			string text = item.Substring("cfg|hudPreset1|".Length);
			try
			{
				Decode(State[item]);
			}
			catch (Exception)
			{
				continue;
			}
			list2.Add(new HudPick
			{
				Id = "my:" + text,
				Title = text,
				Caption = ((PresetMap(text) == "clear") ? "Yours, from HUD Maker. Original minimap style." : "Yours, from HUD Maker. Terrain minimap."),
				Layout = State[item],
				Map = PresetMap(text)
			});
		}
		if (!list2.Any((HudPick p) => p.Layout == PendingLayout && p.Map == PendingMap))
		{
			list2.Add(new HudPick
			{
				Id = "now",
				Title = "Your current layout",
				Caption = "Not saved as a preset yet. Open HUD Maker and choose Save as.",
				Layout = PendingLayout,
				Map = PendingMap,
				Translate = true
			});
		}
		list2.Add(new HudPick
		{
			Id = "none",
			Title = "No HUD",
			Caption = "Keep the game's own HUD and menus. Everything else still installs.",
			Translate = true
		});
		return list2;
	}

	private static void ShowPresets()
	{
		if (PresetRows == null)
		{
			return;
		}
		ShowNotes2();
		List<HudPick> list = HudPicks();
		string text = UiIndex + "\n" + string.Join("\n", list.Select((HudPick hudPick) => hudPick.Id + "\t" + hudPick.Layout + "\t" + hudPick.Map).ToArray());
		if (text != PresetsShown)
		{
			bool isKeyboardFocusWithin = PresetRows.IsKeyboardFocusWithin;
			PresetsShown = text;
			PresetRows.Children.Clear();
			PresetButtons.Clear();
			foreach (HudPick item in list)
			{
				HudPick p = item;
				RadioButton radioButton = Choice("HudPreset", p.Title, p.Caption, p.Translate);
				if (p.Id == "vho")
				{
					HoverCard.Bind(radioButton, "industrial");
				}
				radioButton.Checked += delegate
				{
					PickHud(p);
				};
				PresetButtons[p.Id] = radioButton;
				PresetRows.Children.Add(radioButton);
			}
			if (isKeyboardFocusWithin)
			{
				W.Dispatcher.BeginInvoke((Action)delegate
				{
					RadioButton radioButton2 = PresetButtons.Values.FirstOrDefault((RadioButton b) => b.IsChecked == true);
					if (radioButton2 != null)
					{
						radioButton2.Focus();
					}
				});
			}
		}
		bool selecting = Selecting;
		Selecting = true;
		try
		{
			string key = ((Checks["huda"].IsChecked != true) ? "none" : list.First((HudPick hudPick) => hudPick.Layout == PendingLayout && hudPick.Map == PendingMap).Id);
			PresetButtons[key].IsChecked = true;
		}
		finally
		{
			Selecting = selecting;
		}
	}

	private static void PickHud(HudPick p)
	{
		if (Selecting)
		{
			return;
		}
		Selecting = true;
		try
		{
			if (p.Id != "none")
			{
				PendingLayout = p.Layout;
				PendingMap = p.Map;
			}
			Checks["huda"].IsChecked = p.Id != "none";
		}
		finally
		{
			Selecting = false;
		}
		UpdateButton();
	}

	private static Border PresetPanel()
	{
		HoverCard = new AppearancePreview();
		HoverCard.Watch(W);
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(HeadRow("PRESETS", "huda"));
		stackPanel.Children.Add(PresetRows = new StackPanel());
		LanguageChanged += ShowPresets;
		return Shelf("HUD", stackPanel, false);
	}

	private static void Suggest()
	{
		if (!FreshStart)
		{
			return;
		}
		Selecting = true;
		try
		{
			PendingLayout = "behind:0,0,100,1,1";
			PendingMap = "terrain";
			string[] array = new string[3] { "huda", "drivatars", "logo" };
			foreach (string key in array)
			{
				Checks[key].IsChecked = true;
			}
		}
		finally
		{
			Selecting = false;
		}
		TraceActivity(T("The suggested setup is picked. Change what you like, then press APPLY."));
		TraceActivity(T("No Traffic is on too. Turn it off under GAME."));
		UpdateButton();
	}

	private static Border MenusPanel()
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(HeadRow("MENUS", "left4"));
		StackPanel rows = new StackPanel();
		Action assign = delegate
		{
			rows.Children.Clear();
			StockMenus = Choice("Menus", "Stock menus", "The game's own menu layout. With the VHO HUD on, it gets the dark VHO look.", true);
			TreeMenus = Choice("Menus", "Pause list", "The pause menu and the garage open as lists on the left. Settings and pop-ups are the game's own.   ", true);
			rows.Children.Add(StockMenus);
			rows.Children.Add(TreeMenus);
			StockMenus.Checked += delegate
			{
				if (!Selecting)
				{
					Checks["left4"].IsChecked = false;
				}
			};
			TreeMenus.Checked += delegate
			{
				if (!Selecting)
				{
					Checks["left4"].IsChecked = true;
				}
			};
			ShowMenus();
		};
		UiText(assign);
		stackPanel.Children.Add(rows);
		stackPanel.Children.Add(More("menus-and-boot.md"));
		return Shelf("GAME", stackPanel, false);
	}

	private static void ShowMenus()
	{
		if (StockMenus == null || !Checks.ContainsKey("left4"))
		{
			return;
		}
		bool selecting = Selecting;
		Selecting = true;
		try
		{
			((Checks["left4"].IsChecked == true) ? TreeMenus : StockMenus).IsChecked = true;
		}
		finally
		{
			Selecting = selecting;
		}
	}

	private static int[] FadeOf(string s)
	{
		string[] array = s.Split(',');
		int result;
		int result2;
		if (array.Length != 2 || !int.TryParse(array[0], out result) || !int.TryParse(array[1], out result2) || result < 0 || result > 100 || result2 < 30 || result2 > 100)
		{
			throw new InvalidDataException("Opacity is out of range.");
		}
		return new int[2] { result, result2 };
	}

	private static void SelectFade(string s)
	{
		if (RenderFade != s)
		{
			FadeOf(s);
			RenderFade = s;
			FpCache.Clear();
		}
	}

	private static void ReadFade()
	{
		SavedFade = "100,100";
		string value;
		if (State.TryGetValue("cfg|opacity1", out value))
		{
			try
			{
				FadeOf(value);
				SavedFade = value;
			}
			catch (InvalidDataException)
			{
			}
		}
		PendingFade = SavedFade;
		SelectFade(SavedFade);
	}

	private static string Dimmer(string hex, int percent, bool whole)
	{
		int num = Convert.ToInt32(hex.Substring(0, 2), 16);
		if (num < 48 || (!whole && num == 255))
		{
			return hex;
		}
		for (int i = 2; i < 8; i += 2)
		{
			if (Convert.ToInt32(hex.Substring(i, 2), 16) > 48)
			{
				return hex;
			}
		}
		return (num * percent / 100).ToString("X2") + hex.Substring(2);
	}

	private static byte[] Fade(string part, string rel, byte[] data)
	{
		if (RenderFade == "100,100" || !rel.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase))
		{
			return data;
		}
		int[] f = FadeOf(RenderFade);
		if (part == "hud" && rel.EndsWith("/A_Hud.xaml"))
		{
			if (f[0] == 100)
			{
				return data;
			}
			string text = Encoding.UTF8.GetString(data);
			int startIndex = Anchor(text, "x:Name=\"AdjustableSafeFrame\"") + "x:Name=\"AdjustableSafeFrame\"".Length;
			return Encoding.UTF8.GetBytes(text.Insert(startIndex, " Opacity=\"" + ((double)f[0] / 100.0).ToString("0.##", CultureInfo.InvariantCulture) + "\""));
		}
		string fileName = System.IO.Path.GetFileName(rel);
		if (f[1] == 100 || !MenuParts.Contains(part) || fileName.StartsWith("A_Popup") || fileName.EndsWith("MessageBox.xaml") || fileName == "A_ActiveDeviceContentionPopup.xaml" || fileName == "A_PropPlacementHud.xaml")
		{
			return data;
		}
		string text2 = Encoding.UTF8.GetString(data);
		if (text2.Contains("VHO_PopBar"))
		{
			return data;
		}
		text2 = PanelTags.Replace(text2, delegate(Match m)
		{
			bool setter = m.Groups[1].Value == "Setter";
			return (setter && !m.Value.Contains("Property=\"Color\"") && !m.Value.Contains("Property=\"Background\"")) ? m.Value : PanelColor.Replace(m.Value, (Match c) => c.Groups[1].Value + "=\"#" + Dimmer(c.Groups[2].Value, f[1], !setter) + "\"");
		});
		text2 = NamedColor.Replace(text2, (Match m) => m.Groups[1].Value + "#" + Dimmer(m.Groups[2].Value, f[1], true));
		return Encoding.UTF8.GetBytes(text2);
	}

	private static bool FadeChanged()
	{
		int[] array = FadeOf(SavedFade);
		int[] array2 = FadeOf(PendingFade);
		bool flag = Checks["huda"].IsChecked == true;
		if (!flag || array[0] == array2[0])
		{
			if (flag || Checks["left4"].IsChecked == true)
			{
				return array[1] != array2[1];
			}
			return false;
		}
		return true;
	}

	private static Border FadePanel(bool menu)
	{
		StackPanel stackPanel = new StackPanel();
		DockPanel dockPanel = new DockPanel();
		TextBlock number = new TextBlock
		{
			FontSize = 15.0,
			FontWeight = FontWeights.SemiBold,
			Foreground = Brush("#68EFDE"),
			TextAlignment = TextAlignment.Right,
			Width = 60.0
		};
		DockPanel.SetDock(number, Dock.Right);
		dockPanel.Children.Add(number);
		TextBlock title = new TextBlock
		{
			FontSize = 15.5,
			FontWeight = FontWeights.SemiBold,
			Foreground = Brush("#F4F1FF")
		};
		UiText(delegate
		{
			title.Text = T(menu ? "Menu opacity" : "HUD opacity") + "   " + T("(experimental)");
		});
		dockPanel.Children.Add(title);
		stackPanel.Children.Add(dockPanel);
		TextBlock textBlock = Words2(menu ? "Fades the dark panels in the menus and keeps the text solid. Stops at 30% so you can always find your way back. Needs the VHO HUD or Pause list." : "Fades the whole driving HUD, from solid down to invisible. Pop-ups and menus stay visible.", 13.0, "#BEB3DB");
		textBlock.Margin = new Thickness(0.0, 2.0, 0.0, 5.0);
		stackPanel.Children.Add(textBlock);
		Slider slider = new Slider
		{
			Style = (Style)W.FindResource("Fader"),
			Minimum = (menu ? 30 : 0),
			Maximum = 100.0,
			SmallChange = 5.0,
			LargeChange = 10.0,
			TickFrequency = 5.0,
			IsSnapToTickEnabled = true,
			IsMoveToPointEnabled = true,
			Value = 100.0
		};
		AutomationProperties.SetName(slider, menu ? "Menu opacity" : "HUD opacity");
		slider.ValueChanged += delegate
		{
			number.Text = (int)Math.Round(slider.Value) + "%";
			if (!Selecting)
			{
				PendingFade = (int)Math.Round(HudSlider.Value) + "," + (int)Math.Round(MenuSlider.Value);
				UpdateButton();
			}
		};
		number.Text = "100%";
		if (menu)
		{
			MenuSlider = slider;
		}
		else
		{
			HudSlider = slider;
		}
		stackPanel.Children.Add(slider);
		return Shelf(menu ? "GAME" : "HUD", stackPanel, false);
	}

	private static void ShowFade()
	{
		if (HudSlider == null || MenuSlider == null)
		{
			return;
		}
		int[] array = FadeOf(PendingFade);
		bool selecting = Selecting;
		Selecting = true;
		try
		{
			HudSlider.Value = array[0];
			MenuSlider.Value = array[1];
		}
		finally
		{
			Selecting = selecting;
		}
	}

	private static void CheckBink(string file, long limit)
	{
		using (FileStream fileStream = File.OpenRead(file))
		{
			if (limit > 0 && fileStream.Length > limit)
			{
				throw new InvalidDataException(FormatUI("That file is too big. Up to {0} MB works here.", limit >> 20));
			}
			byte[] array = new byte[36];
			if (fileStream.Length < 64)
			{
				throw new InvalidDataException(T("Choose a finished Bink 2 video (.bk2)."));
			}
			ReadFull(fileStream, array, 0, array.Length);
			long num = (long)BitConverter.ToUInt32(array, 4) + 8L;
			if (array[0] != 75 || array[1] != 66 || array[2] != 50 || (array[3] != 106 && array[3] != 110) || num != fileStream.Length || BitConverter.ToUInt32(array, 8) == 0 || BitConverter.ToUInt32(array, 20) == 0 || BitConverter.ToUInt32(array, 24) == 0)
			{
				throw new InvalidDataException(T("Choose a finished Bink 2 video (.bk2)."));
			}
		}
	}

	private static string PickFile(string title, string filter)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = T(title);
		openFileDialog.Filter = filter;
		openFileDialog.CheckFileExists = true;
		openFileDialog.Multiselect = false;
		OpenFileDialog openFileDialog2 = openFileDialog;
		if (openFileDialog2.ShowDialog(W) != true)
		{
			return null;
		}
		return openFileDialog2.FileName;
	}

	private static string ShortName(string file)
	{
		string text = new string((from c in System.IO.Path.GetFileName(file)
			where !char.IsControl(c) && c != '|'
			select c).ToArray());
		if (text.Length <= 60)
		{
			return text;
		}
		return text.Substring(0, 57) + "...";
	}

	private static bool IsHash(string h)
	{
		if (h != null)
		{
			return Regex.IsMatch(h, "\\A[A-F0-9]{64}\\z");
		}
		return false;
	}

	private static void ReadSpinner()
	{
		SpinnerArt = null;
		string[] spinnerPaths = SpinnerPaths;
		foreach (string text in spinnerPaths)
		{
			FpCache.Remove("vibunny:" + text);
		}
		string value;
		if (!State.TryGetValue("cfg|spinner", out value) || !IsHash(value))
		{
			return;
		}
		string text2 = System.IO.Path.Combine(SpinnerFolder, value + ".bk2");
		string[] array = new string[2]
		{
			text2,
			(Root == null) ? null : Target(SpinnerPaths[0])
		};
		foreach (string text3 in array)
		{
			try
			{
				if (text3 == null || !File.Exists(text3) || new FileInfo(text3).Length > 25165824)
				{
					continue;
				}
				byte[] b = File.ReadAllBytes(text3);
				if (Sha(b) != value)
				{
					continue;
				}
				SpinnerArt = b;
				if (text3 != text2)
				{
					Directory.CreateDirectory(SpinnerFolder);
					Swap(text2, delegate(string t)
					{
						File.WriteAllBytes(t, b);
					});
				}
				break;
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	private static void SetSpinner(string file)
	{
		CheckRecordOrReload();
		string value;
		State.TryGetValue("cfg|spinner", out value);
		string value2;
		State.TryGetValue("cfg|spinnerName", out value2);
		if (file == null)
		{
			State.Remove("cfg|spinner");
			State.Remove("cfg|spinnerName");
		}
		else
		{
			CheckBink(file, 25165824L);
			byte[] b = File.ReadAllBytes(file);
			string text = Sha(b);
			Directory.CreateDirectory(SpinnerFolder);
			Swap(System.IO.Path.Combine(SpinnerFolder, text + ".bk2"), delegate(string t)
			{
				File.WriteAllBytes(t, b);
			});
			State["cfg|spinner"] = text;
			State["cfg|spinnerName"] = ShortName(file);
		}
		try
		{
			SaveState();
		}
		catch
		{
			Put("cfg|spinner", value);
			Put("cfg|spinnerName", value2);
			throw;
		}
		ReadSpinner();
	}

	private static void Put(string key, string value)
	{
		if (value == null)
		{
			State.Remove(key);
		}
		else
		{
			State[key] = value;
		}
	}

	private static DockPanel FileRow(TextBlock label, params Button[] buttons)
	{
		DockPanel dockPanel = new DockPanel();
		dockPanel.Margin = new Thickness(0.0, 2.0, 0.0, 2.0);
		DockPanel dockPanel2 = dockPanel;
		foreach (Button item in buttons.Reverse())
		{
			DockPanel.SetDock(item, Dock.Right);
			dockPanel2.Children.Add(item);
		}
		label.VerticalAlignment = VerticalAlignment.Center;
		dockPanel2.Children.Add(label);
		return dockPanel2;
	}

	private static Border SpinnerPanel()
	{
		TextBlock label = new TextBlock
		{
			FontSize = 14.0,
			Foreground = Brush("#F4F1FF"),
			TextWrapping = TextWrapping.Wrap
		};
		Button button = PictureButton("Browse…", delegate
		{
			string text = PickFile("Choose a loader icon", "Bink 2|*.bk2");
			if (text != null)
			{
				SetSpinner(text);
				Checks["logo"].IsChecked = true;
				Refresh(false);
				SetStatus(T("Loader icon saved. Press APPLY to use it."));
			}
		});
		Button reset = PictureButton("Use ViBunny", delegate
		{
			SetSpinner(null);
			Checks["logo"].IsChecked = true;
			Refresh(false);
		});
		Action action = delegate
		{
			bool flag = State.ContainsKey("cfg|spinner");
			string value;
			State.TryGetValue("cfg|spinnerName", out value);
			label.Text = ((!flag) ? "ViBunny Kisses" : ((SpinnerArt == null) ? T("Choose the file again.") : (value ?? T("Custom"))));
			label.Foreground = Brush((flag && SpinnerArt == null) ? "#FFC24D" : (flag ? "#36E2D0" : "#F4F1FF"));
			reset.IsEnabled = flag;
		};
		CustomViews.Add(action);
		UiText(action);
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(FileRow(label, button, reset));
		stackPanel.Children.Add(Words2("A short looping Bink 2 file (.bk2) with a clear background, up to 24 MB.", 13.0, "#BEB6DF"));
		stackPanel.Children.Add(More("custom.md#loader-icon"));
		return Shelf("CUSTOM", stackPanel, true);
	}

	private static string PicturePath(int slot, bool big)
	{
		return "mediapc/" + string.Format("UI/Textures/{0}data_bound/Anthem/LoadingScreensIE/VHO-", big ? "hires/" : "") + PictureSlots[slot] + ".swatchbin";
	}

	private static string PictureCopy(string hash, bool big)
	{
		return System.IO.Path.Combine(PictureFolder, hash + (big ? "-4k" : "") + ".swatchbin");
	}

	private static void ReadPictures()
	{
		PictureFiles.Clear();
		for (int i = 0; i < 3; i++)
		{
			FpCache.Remove("hud:" + PicturePath(i, false));
			FpCache.Remove("hud:" + PicturePath(i, true));
			string value;
			if (State.TryGetValue("cfg|loadpic|" + i, out value) && IsHash(value))
			{
				string text = PictureCopy(value, false);
				string text2 = PictureCopy(value, true);
				if (File.Exists(text) && File.Exists(text2) && new FileInfo(text).Length == 2073740 && new FileInfo(text2).Length == 8294540)
				{
					PictureFiles[PicturePath(i, false)] = text;
					PictureFiles[PicturePath(i, true)] = text2;
				}
			}
		}
	}

	private static byte[] PictureBytes(string rel)
	{
		string value;
		if (!PictureFiles.TryGetValue(rel, out value))
		{
			return null;
		}
		return File.ReadAllBytes(value);
	}

	private static bool WholePicture(byte[] b)
	{
		if (b.Length < 54)
		{
			return false;
		}
		if (b[0] == 137 && b[1] == 80)
		{
			long num2;
			for (long num = 8L; num + 12 <= b.Length; num += num2 + 12)
			{
				num2 = (long)(((ulong)b[num] << 24) | ((ulong)b[num + 1] << 16) | ((ulong)b[num + 2] << 8) | b[num + 3]);
				if (b[num + 4] == 73 && b[num + 5] == 69 && b[num + 6] == 78 && b[num + 7] == 68)
				{
					return true;
				}
			}
			return false;
		}
		if (b[0] == byte.MaxValue && b[1] == 216)
		{
			int i;
			for (i = 2; i + 4 <= b.Length && b[i] == byte.MaxValue && b[i + 1] != 218; i += ((b[i + 1] == byte.MaxValue) ? 1 : (2 + ((b[i + 2] << 8) | b[i + 3]))))
			{
			}
			for (; i + 1 < b.Length; i++)
			{
				if (b[i] == byte.MaxValue && b[i + 1] == 217)
				{
					return true;
				}
			}
			return false;
		}
		if (b[0] == 66 && b[1] == 77 && BitConverter.ToInt32(b, 14) >= 40 && (b[30] == 0 || b[30] == 3))
		{
			long num3 = Math.Abs((long)BitConverter.ToInt32(b, 18));
			long num4 = Math.Abs((long)BitConverter.ToInt32(b, 22));
			return BitConverter.ToUInt32(b, 10) + (num3 * BitConverter.ToUInt16(b, 28) + 31) / 32 * 4 * num4 <= b.Length;
		}
		return true;
	}

	private static byte[] FitPicture(byte[] bytes, int w, int h)
	{
		if (!WholePicture(bytes))
		{
			throw new InvalidDataException(T("Choose a PNG, JPG or BMP up to 24 MB."));
		}
		using (MemoryStream bitmapStream = new MemoryStream(bytes))
		{
			BitmapDecoder bitmapDecoder = BitmapDecoder.Create(bitmapStream, BitmapCreateOptions.IgnoreColorProfile, BitmapCacheOption.OnLoad);
			if (!(bitmapDecoder is PngBitmapDecoder) && !(bitmapDecoder is JpegBitmapDecoder) && !(bitmapDecoder is BmpBitmapDecoder))
			{
				throw new InvalidDataException(T("Choose a PNG, JPG or BMP up to 24 MB."));
			}
			BitmapFrame bitmapFrame = bitmapDecoder.Frames[0];
			if (bitmapFrame.PixelWidth < 64 || bitmapFrame.PixelHeight < 64 || (long)bitmapFrame.PixelWidth * (long)bitmapFrame.PixelHeight > 120000000)
			{
				throw new InvalidDataException(T("That picture's size won't work. Try one around 3840 x 2160."));
			}
			double num = Math.Max((double)w / (double)bitmapFrame.PixelWidth, (double)h / (double)bitmapFrame.PixelHeight);
			double num2 = (double)bitmapFrame.PixelWidth * num;
			double num3 = (double)bitmapFrame.PixelHeight * num;
			DrawingVisual drawingVisual = new DrawingVisual();
			RenderOptions.SetBitmapScalingMode(drawingVisual, BitmapScalingMode.HighQuality);
			using (DrawingContext drawingContext = drawingVisual.RenderOpen())
			{
				drawingContext.DrawRectangle(Brushes.Black, null, new Rect(0.0, 0.0, w, h));
				drawingContext.DrawImage(bitmapFrame, new Rect(((double)w - num2) / 2.0, ((double)h - num3) / 2.0, num2, num3));
			}
			RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(w, h, 96.0, 96.0, PixelFormats.Pbgra32);
			renderTargetBitmap.Render(drawingVisual);
			byte[] array = new byte[w * h * 4];
			renderTargetBitmap.CopyPixels(array, w * 4, 0);
			return array;
		}
	}

	private static void EncodeBlock(byte[] px, int w, int bx, int by, byte[] output, int o)
	{
		double[] array = new double[48];
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		for (int i = 0; i < 16; i++)
		{
			int num4 = ((by * 4 + (i >> 2)) * w + bx * 4 + (i & 3)) * 4;
			num += (array[i * 3] = (int)px[num4 + 2]);
			num2 += (array[i * 3 + 1] = (int)px[num4 + 1]);
			num3 += (array[i * 3 + 2] = (int)px[num4]);
		}
		num /= 16.0;
		num2 /= 16.0;
		num3 /= 16.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		for (int j = 0; j < 16; j++)
		{
			double num11 = array[j * 3] - num;
			double num12 = array[j * 3 + 1] - num2;
			double num13 = array[j * 3 + 2] - num3;
			num5 += num11 * num11;
			num6 += num11 * num12;
			num7 += num11 * num13;
			num8 += num12 * num12;
			num9 += num12 * num13;
			num10 += num13 * num13;
		}
		double num14 = ((num5 >= num8 && num5 >= num10) ? num5 : ((num8 >= num10) ? num6 : num7));
		double num15 = ((num5 >= num8 && num5 >= num10) ? num6 : ((num8 >= num10) ? num8 : num9));
		double num16 = ((num5 >= num8 && num5 >= num10) ? num7 : ((num8 >= num10) ? num9 : num10));
		for (int k = 0; k < 8; k++)
		{
			double num17 = num5 * num14 + num6 * num15 + num7 * num16;
			double num18 = num6 * num14 + num8 * num15 + num9 * num16;
			double num19 = num7 * num14 + num9 * num15 + num10 * num16;
			double num20 = Math.Sqrt(num17 * num17 + num18 * num18 + num19 * num19);
			if (num20 < 1E-09)
			{
				break;
			}
			num14 = num17 / num20;
			num15 = num18 / num20;
			num16 = num19 / num20;
		}
		double num21 = Math.Sqrt(num14 * num14 + num15 * num15 + num16 * num16);
		if (num21 < 1E-09)
		{
			num14 = (num15 = (num16 = 0.57735));
			num21 = 1.0;
		}
		num14 /= num21;
		num15 /= num21;
		num16 /= num21;
		double num22 = 1000000000.0;
		double num23 = -1000000000.0;
		for (int l = 0; l < 16; l++)
		{
			double num24 = (array[l * 3] - num) * num14 + (array[l * 3 + 1] - num2) * num15 + (array[l * 3 + 2] - num3) * num16;
			if (num24 < num22)
			{
				num22 = num24;
			}
			if (num24 > num23)
			{
				num23 = num24;
			}
		}
		int[] array2 = new int[3];
		int[] array3 = new int[3];
		double[] array4 = new double[3] { num, num2, num3 };
		double[] array5 = new double[3] { num14, num15, num16 };
		for (int m = 0; m < 3; m++)
		{
			array2[m] = (int)Math.Max(0.0, Math.Min(127.0, Math.Round((Math.Max(0.0, Math.Min(255.0, array4[m] + array5[m] * num22)) - 1.0) / 2.0)));
			array3[m] = (int)Math.Max(0.0, Math.Min(127.0, Math.Round((Math.Max(0.0, Math.Min(255.0, array4[m] + array5[m] * num23)) - 1.0) / 2.0)));
		}
		int[] array6 = new int[48];
		for (int n = 0; n < 16; n++)
		{
			for (int num25 = 0; num25 < 3; num25++)
			{
				array6[n * 3 + num25] = (64 - Weights[n]) * (array2[num25] * 2 + 1) + Weights[n] * (array3[num25] * 2 + 1) + 32 >> 6;
			}
		}
		int[] array7 = new int[16];
		for (int num26 = 0; num26 < 16; num26++)
		{
			double num27 = 1E+18;
			for (int num28 = 0; num28 < 16; num28++)
			{
				double num29 = array[num26 * 3] - (double)array6[num28 * 3];
				double num30 = array[num26 * 3 + 1] - (double)array6[num28 * 3 + 1];
				double num31 = array[num26 * 3 + 2] - (double)array6[num28 * 3 + 2];
				double num32 = num29 * num29 + num30 * num30 + num31 * num31;
				if (num32 < num27)
				{
					num27 = num32;
					array7[num26] = num28;
				}
			}
		}
		if (array7[0] >= 8)
		{
			int[] array8 = array2;
			array2 = array3;
			array3 = array8;
			for (int num33 = 0; num33 < 16; num33++)
			{
				array7[num33] = 15 - array7[num33];
			}
		}
		ulong num34 = 64uL;
		ulong num35 = 0uL;
		int num36 = 7;
		for (int num37 = 0; num37 < 3; num37++)
		{
			num34 |= (ulong)((long)array2[num37] << num36);
			num36 += 7;
			num34 |= (ulong)((long)array3[num37] << num36);
			num36 += 7;
		}
		num34 |= 0xFE000000000000L;
		num34 |= 0x7F00000000000000L;
		num34 |= 0x8000000000000000uL;
		num35 |= 1;
		num35 |= (ulong)((long)array7[0] << 1);
		num36 = 4;
		for (int num38 = 1; num38 < 16; num38++)
		{
			num35 |= (ulong)((long)array7[num38] << num36);
			num36 += 4;
		}
		for (int num39 = 0; num39 < 8; num39++)
		{
			output[o + num39] = (byte)(num34 >> 8 * num39);
			output[o + 8 + num39] = (byte)(num35 >> 8 * num39);
		}
	}

	private static byte[] MakeTexture(byte[] px, int w, int h, byte[] stock)
	{
		if (stock.Length < 156 || BitConverter.ToInt32(stock, 116) != 9 || BitConverter.ToInt32(stock, 12) != stock.Length)
		{
			throw new InvalidDataException("Unexpected loading picture.");
		}
		byte[] result = new byte[140 + w * h];
		Buffer.BlockCopy(stock, 0, result, 0, 140);
		Action<int, int> action = delegate(int at, int value)
		{
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, result, at, 4);
		};
		action(12, result.Length);
		int[] array = new int[3] { 36, 40, 128 };
		foreach (int arg in array)
		{
			action(arg, w * h);
		}
		action(76, w);
		action(80, h);
		Parallel.For(0, h / 4, delegate(int y)
		{
			for (int i = 0; i < w / 4; i++)
			{
				EncodeBlock(px, w, i, y, result, 140 + (y * (w / 4) + i) * 16);
			}
		});
		return result;
	}

	private static byte[] OwnLoading(bool video)
	{
		string text = Encoding.UTF8.GetString(EditHud("hud", "mediapc/UI/Scenes/Anthem/Loading.xaml", ScreenFix("mediapc/UI/Scenes/Anthem/Loading.xaml", StockPart("hud", "mediapc/UI/Scenes/Anthem/Loading.xaml"))));
		int[] array = (from i in Enumerable.Range(0, 3)
			where PictureFiles.ContainsKey(PicturePath(i, false))
			select i).ToArray();
		if (!video && array.Length == 0)
		{
			return Encoding.UTF8.GetBytes(text);
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (video)
		{
			stringBuilder.Append("<MediaElement Stretch=\"UniformToFill\" Loop=\"True\" Source=\"game:/Media/UI/Videos/" + LoadSlots[3] + ".bk2\"/>");
		}
		else
		{
			for (int num = 0; num < array.Length; num++)
			{
				stringBuilder.Append("<local:FZMaterial ImageSourceNoPreload=\"/ForzaUI;component/Textures/Data_Bound/Anthem/LoadingScreensIE/VHO-" + PictureSlots[array[num]] + ".png\" Width=\"1920\" Height=\"1080\"" + Turns(num, array.Length));
			}
		}
		return Encoding.UTF8.GetBytes(SwapOne(text, "<!-- VHO own pictures -->", stringBuilder.ToString()));
	}

	private static string Turns(int n, int count)
	{
		if (count == 1)
		{
			return "/>";
		}
		Func<double, string> at = (double v) => TimeSpan.FromSeconds(v).ToString("h\\:mm\\:ss\\.ff", CultureInfo.InvariantCulture);
		Func<string, double, int, string> func = (string kind, double t, int v) => "<" + kind + "DoubleKeyFrame KeyTime=\"" + at(t) + "\" Value=\"" + v + "\"/>";
		int num = n * 12;
		int num2 = num + 12;
		int num3 = count * 12;
		string text = ((n == 0) ? (func("Discrete", 0.0, 1) + func("Discrete", num2, 1) + func("Linear", num2 + 1, 0) + func("Discrete", (double)num3 - 0.01, 0)) : (func("Discrete", 0.0, 0) + func("Discrete", num, 0) + func("Linear", num + 1, 1) + func("Discrete", (num2 == num3) ? ((double)num3 - 0.01) : ((double)num2), 1) + ((num2 == num3) ? "" : (func("Discrete", (double)num2 + 1.2, 1) + func("Discrete", (double)num2 + 1.21, 0)))));
		return " Opacity=\"" + ((n == 0) ? 1 : 0) + "\"><local:FZMaterial.Style><Style TargetType=\"{x:Type local:FZMaterial}\"><Style.Triggers><EventTrigger RoutedEvent=\"FrameworkElement.Loaded\"><local:BeginUIStoryboard><local:UIStoryboard RepeatBehavior=\"Forever\"><DoubleAnimationUsingKeyFrames Storyboard.TargetProperty=\"Opacity\">" + text + "</DoubleAnimationUsingKeyFrames></local:UIStoryboard></local:BeginUIStoryboard></EventTrigger></Style.Triggers></Style></local:FZMaterial.Style></local:FZMaterial>";
	}

	private static BitmapSource FitSplash(string rel, byte[] bytes)
	{
		int num = ((rel == Splash[0]) ? 1920 : 620);
		int num2 = ((rel == Splash[0]) ? 1080 : 300);
		BitmapSource source = BitmapSource.Create(num, num2, 96.0, 96.0, PixelFormats.Bgr32, null, FitPicture(bytes, num, num2), num * 4);
		FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(source, PixelFormats.Bgr24, null, 0.0);
		formatConvertedBitmap.Freeze();
		return formatConvertedBitmap;
	}

	private static byte[] StockPart(string part, string rel)
	{
		using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("mod:" + part + ":" + rel))
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				stream.CopyTo(memoryStream);
				return memoryStream.ToArray();
			}
		}
	}

	private static void SetPicture(int slot, string file)
	{
		CheckRecordOrReload();
		string key = "cfg|loadpic|" + slot;
		string value;
		State.TryGetValue(key, out value);
		if (file == null)
		{
			State.Remove(key);
		}
		else
		{
			byte[] bytes = ReadPicture(file);
			byte[] small = MakeTexture(FitPicture(bytes, 1920, 1080), 1920, 1080, StockPart("hud", PicturePath(slot, false)));
			byte[] big = MakeTexture(FitPicture(bytes, 3840, 2160), 3840, 2160, StockPart("hud", PicturePath(slot, true)));
			string text = Sha(big);
			Directory.CreateDirectory(PictureFolder);
			Swap(PictureCopy(text, false), delegate(string t)
			{
				File.WriteAllBytes(t, small);
			});
			Swap(PictureCopy(text, true), delegate(string t)
			{
				File.WriteAllBytes(t, big);
			});
			byte[] pixels = FitPicture(bytes, 320, 180);
			JpegBitmapEncoder jpg = new JpegBitmapEncoder
			{
				QualityLevel = 88
			};
			jpg.Frames.Add(BitmapFrame.Create(BitmapSource.Create(320, 180, 96.0, 96.0, PixelFormats.Bgr32, null, pixels, 1280)));
			Swap(System.IO.Path.Combine(PictureFolder, text + ".jpg"), delegate(string t)
			{
				using (FileStream stream = File.Create(t))
				{
					jpg.Save(stream);
				}
			});
			State[key] = text;
		}
		try
		{
			SaveState();
		}
		catch
		{
			Put(key, value);
			throw;
		}
		ReadPictures();
	}

	private static ImageSource Thumb(int slot)
	{
		string value;
		if (!State.TryGetValue("cfg|loadpic|" + slot, out value) || !IsHash(value))
		{
			return null;
		}
		string path = System.IO.Path.Combine(PictureFolder, value + ".jpg");
		try
		{
			if (!File.Exists(path))
			{
				return null;
			}
			using (FileStream bitmapStream = File.OpenRead(path))
			{
				return BitmapFrame.Create(bitmapStream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
			}
		}
		catch (IOException)
		{
			return null;
		}
		catch (UnauthorizedAccessException)
		{
			return null;
		}
		catch (NotSupportedException)
		{
			return null;
		}
		catch (FileFormatException)
		{
			return null;
		}
	}

	private static Border PicturesPanel()
	{
		StackPanel stackPanel = new StackPanel();
		TextBlock textBlock = Words2("Loading pictures", 16.0, "#F4F1FF");
		textBlock.FontWeight = FontWeights.SemiBold;
		stackPanel.Children.Add(textBlock);
		TextBlock note = new TextBlock
		{
			FontSize = 13.5,
			Foreground = Brush("#BEB3DB"),
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 2.0, 0.0, 7.0)
		};
		stackPanel.Children.Add(note);
		UniformGrid uniformGrid = new UniformGrid();
		uniformGrid.Rows = 1;
		uniformGrid.Columns = 3;
		UniformGrid uniformGrid2 = uniformGrid;
		for (int i = 0; i < 3; i++)
		{
			int slot = i;
			StackPanel stackPanel2 = new StackPanel();
			stackPanel2.Margin = new Thickness((i != 0) ? 5 : 0, 0.0, (i != 2) ? 5 : 0, 0.0);
			StackPanel stackPanel3 = stackPanel2;
			Border border = new Border();
			border.Height = 118.0;
			border.Background = Brush("#0B0817");
			border.BorderBrush = Brush("#463765");
			border.BorderThickness = new Thickness(1.0);
			border.CornerRadius = new CornerRadius(4.0);
			Border border2 = border;
			Grid grid = new Grid();
			TextBlock word = new TextBlock
			{
				FontSize = 13.0,
				Foreground = Brush("#BEB6DF"),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				TextAlignment = TextAlignment.Center,
				TextWrapping = TextWrapping.Wrap,
				Margin = new Thickness(6.0)
			};
			Image thumb = (PictureThumbs[i] = new Image
			{
				Stretch = Stretch.UniformToFill
			});
			grid.Children.Add(word);
			grid.Children.Add(thumb);
			border2.Child = grid;
			stackPanel3.Children.Add(border2);
			WrapPanel wrapPanel = new WrapPanel();
			wrapPanel.HorizontalAlignment = HorizontalAlignment.Center;
			wrapPanel.Margin = new Thickness(0.0, 5.0, 0.0, 0.0);
			WrapPanel wrapPanel2 = wrapPanel;
			Button browse = PictureButton("Browse…", delegate
			{
				string text = PickFile("Choose image", "PNG, JPG, BMP|*.png;*.jpg;*.jpeg;*.bmp");
				if (text != null)
				{
					Mouse.OverrideCursor = Cursors.Wait;
					try
					{
						SetPicture(slot, text);
					}
					finally
					{
						Mouse.OverrideCursor = null;
					}
					Refresh(false);
					SetStatus(T("Loading picture saved. Press APPLY to use it."));
				}
			});
			browse.Margin = new Thickness(0.0, 0.0, 5.0, 0.0);
			Button reset = PictureButton("Clear", delegate
			{
				SetPicture(slot, null);
				Refresh(false);
			});
			reset.Margin = new Thickness(0.0);
			wrapPanel2.Children.Add(browse);
			wrapPanel2.Children.Add(reset);
			stackPanel3.Children.Add(wrapPanel2);
			Action action = delegate
			{
				bool flag = State.ContainsKey("cfg|loadpic|" + slot);
				thumb.Source = (flag ? Thumb(slot) : null);
				word.Text = ((flag && !PictureFiles.ContainsKey(PicturePath(slot, false))) ? T("Choose the image again.") : (flag ? "" : FormatUI("Picture {0}", slot + 1)));
				reset.IsEnabled = flag;
				AutomationProperties.SetName(browse, T("Loading pictures") + " " + (slot + 1) + " " + T("Browse…"));
			};
			CustomViews.Add(action);
			UiText(action);
			uniformGrid2.Children.Add(stackPanel3);
		}
		stackPanel.Children.Add(uniformGrid2);
		UiText(CustomNotes = delegate
		{
			bool flag = Checks.ContainsKey("huda") && Checks["huda"].IsChecked == true;
			bool flag2 = Checks.ContainsKey("loadvideo") && Checks["loadvideo"].IsChecked == true;
			note.Text = T((!flag) ? "These need the VHO HUD. Pick a preset under HUD to use them." : (flag2 ? "Loading video is on, so it plays instead of these." : "Plain black until you add your own. Up to three take turns. Any size works, 3840 x 2160 looks best."));
			note.Foreground = Brush((!flag || flag2) ? "#FFC24D" : "#BEB3DB");
		});
		stackPanel.Children.Add(More("custom.md#loading-pictures"));
		return Shelf("CUSTOM", stackPanel, false);
	}

	private static string VideoFile(string pack)
	{
		return System.IO.Path.Combine(DataDir, "Videos", (pack == "VCCC-StartScreenVideo") ? "Menu video.bk2" : "Loading video.bk2");
	}

	private static bool FindOwnVideo(Mod m)
	{
		string text = VideoFile(m.Disk);
		try
		{
			if (!File.Exists(text))
			{
				return false;
			}
			CheckBink(text, 0L);
		}
		catch (Exception e)
		{
			if (!Busy(e))
			{
				throw;
			}
			return false;
		}
		bool flag = m.Id == "startvideo";
		string text2 = (flag ? "mediapc/UI/Scenes/Anthem/A_Splash.xaml" : "mediapc/UI/Scenes/Anthem/Loading.xaml");
		OwnVideo.Add(m.Disk);
		m.Files.Add(text2);
		m.Src[text2] = (flag ? "startlist" : "videoload");
		string text3 = null;
		string[] array = new string[2] { "mediapc/UI/videos/", "mediapc/UI/videos/hires/" };
		foreach (string text4 in array)
		{
			string[] array2 = (flag ? new string[1] { "pgc3556_start_screen_01" } : LoadSlots);
			foreach (string text5 in array2)
			{
				string text6 = text4 + text5 + ".bk2";
				m.Files.Add(text6);
				m.Src[text6] = "disk:" + m.Disk;
				if (text3 == null)
				{
					text3 = text6;
				}
				else
				{
					DiskAlias[text6] = text3;
				}
			}
		}
		return true;
	}

	private static Border VideoPanel(string id)
	{
		Mod m = Mods.First((Mod x) => x.Id == id);
		TextBlock label = new TextBlock
		{
			FontSize = 14.0,
			TextWrapping = TextWrapping.Wrap
		};
		Button button = PictureButton("Browse…", delegate
		{
			string text = PickFile((id == "startvideo") ? "Choose a menu video" : "Choose a loading video", "Bink 2|*.bk2");
			if (text != null)
			{
				TakeVideo(m, text);
			}
		});
		Button clear = PictureButton("Clear", delegate
		{
			string path = VideoFile(m.Disk);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			ScanPacks(true);
			FpCache.Clear();
			Refresh(false);
		});
		Action action = delegate
		{
			bool flag = OwnVideo.Contains(m.Disk);
			label.Text = (flag ? T("Your own video") : ((!m.RestoreOnly) ? T("Video pack found beside VHO") : (Listed(m) ? T("Installed earlier. Uncheck to remove.") : T("No video chosen yet."))));
			label.Foreground = Brush((flag || !m.RestoreOnly) ? "#36E2D0" : "#F4F1FF");
			clear.IsEnabled = flag;
			Checks[id].IsEnabled = Listed(m);
			if (!Listed(m))
			{
				Checks[id].IsChecked = false;
			}
		};
		CustomViews.Add(action);
		UiText(action);
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(FileRow(label, button, clear));
		stackPanel.Children.Add(Words2((id == "startvideo") ? "One Bink 2 video (.bk2) for the start screen." : "One Bink 2 video (.bk2) for every loading screen. It plays instead of the pictures.", 13.0, "#BEB6DF"));
		stackPanel.Children.Add(More((id == "startvideo") ? "custom.md#menu-video" : "custom.md#loading-video"));
		return Shelf("CUSTOM", stackPanel, true);
	}

	private static void TakeVideo(Mod m, string file)
	{
		if (Applying)
		{
			return;
		}
		CheckBink(file, 0L);
		string to = VideoFile(m.Disk);
		Applying = true;
		Find<Grid>("Stage").IsEnabled = false;
		SetStatus(T("Copying your video. Big files take a moment."));
		Task.Run(delegate
		{
			string err = null;
			try
			{
				CopyVideo(file, to);
			}
			catch (Exception ex)
			{
				err = ex.Message;
			}
			W.Dispatcher.BeginInvoke((Action)delegate
			{
				Applying = false;
				Find<Grid>("Stage").IsEnabled = true;
				ScanPacks(true);
				FpCache.Clear();
				if (err == null)
				{
					Refresh(false);
					Checks[m.Id].IsChecked = true;
					SetStatus(T("Video saved. Press APPLY to use it."));
				}
				else
				{
					Refresh(false);
					SetStatus(err);
				}
			});
		});
	}

	private static void CopyVideo(string file, string to)
	{
		if (!string.Equals(System.IO.Path.GetFullPath(file), System.IO.Path.GetFullPath(to), StringComparison.OrdinalIgnoreCase))
		{
			Directory.CreateDirectory(System.IO.Path.GetDirectoryName(to));
			Swap(to, delegate(string t)
			{
				File.Copy(file, t, true);
			});
			CheckBink(to, 0L);
		}
	}

	private static string PackConfig(IEnumerable<string> ids)
	{
		string value;
		Func<string, string> get = (string k) => (!State.TryGetValue(k, out value)) ? "" : value;
		return string.Join("|", "v1", string.Join(",", ids.Distinct().OrderBy((string x) => x, StringComparer.Ordinal).ToArray()), PendingLayout, PendingMap, TireKeys[WetLook], PendingFade, get("cfg|spinner") + "," + get("cfg|spinnerName").Replace(",", " "), string.Join(",", (from i in Enumerable.Range(0, 3)
			select get("cfg|loadpic|" + i)).ToArray()), string.Join(",", Splash.Select((string r) => get(SplashKey(r))).ToArray()));
	}

	private static IEnumerable<string> Picked()
	{
		return from m in Mods
			where VisibleOption(m) && Checks[m.Id].IsChecked == true
			select m.Id;
	}

	private static string[] ReadConfig(string text)
	{
		string[] array = (text ?? "").Split('|');
		if (array.Length != 9 || array[0] != "v1" || (array[3] != "terrain" && array[3] != "clear") || Array.IndexOf(TireKeys, array[4]) < 0 || array[6].Split(',').Length != 2 || array[7].Split(',').Length != 3 || array[8].Split(',').Length != Splash.Length)
		{
			throw new InvalidDataException(T("That saved config can't be read."));
		}
		Decode(array[2]);
		FadeOf(array[5]);
		foreach (string item in new string[1] { array[6].Split(',')[0] }.Concat(array[7].Split(',')).Concat(array[8].Split(',')))
		{
			if (item != "" && !IsHash(item))
			{
				throw new InvalidDataException(T("That saved config can't be read."));
			}
		}
		return array;
	}

	private static void TakeConfig(string text)
	{
		string[] array = ReadConfig(text);
		CheckRecordOrReload();
		Dictionary<string, string> state = new Dictionary<string, string>(State, State.Comparer);
		try
		{
			Put("cfg|spinner", (array[6].Split(',')[0] == "") ? null : array[6].Split(',')[0]);
			Put("cfg|spinnerName", (array[6].Split(',')[0] == "") ? null : array[6].Split(',')[1]);
			for (int i = 0; i < 3; i++)
			{
				Put("cfg|loadpic|" + i, (array[7].Split(',')[i] == "") ? null : array[7].Split(',')[i]);
			}
			for (int j = 0; j < Splash.Length; j++)
			{
				Put(SplashKey(Splash[j]), (array[8].Split(',')[j] == "") ? null : array[8].Split(',')[j]);
			}
			SaveState();
		}
		catch
		{
			State = state;
			throw;
		}
		PendingLayout = array[2];
		PendingMap = array[3];
		PendingFade = array[5];
		ReadSplashes();
		ReadSpinner();
		ReadPictures();
	}

	private static void LoadConfig(string text)
	{
		TakeConfig(text);
		HashSet<string> hashSet = new HashSet<string>(ReadConfig(text)[1].Split(','));
		Selecting = true;
		try
		{
			foreach (Mod item in Mods.Where((Mod x) => Checks.ContainsKey(x.Id)))
			{
				Checks[item.Id].IsChecked = hashSet.Contains(item.Id) && VisibleOption(item);
			}
			ReadCars();
		}
		finally
		{
			Selecting = false;
		}
		ShowFade();
		Refresh(false);
	}

	private static void KeepConfig(IEnumerable<string> want)
	{
		List<string> list = want.Where((string id) => Mods.Any((Mod m) => m.Id == id)).ToList();
		if (list.Count == 0)
		{
			return;
		}
		string text = PackConfig(list);
		string value;
		if (State.TryGetValue("cfg|configNow", out value))
		{
			int num = value.IndexOf('|');
			if (value.Substring(num + 1) == text)
			{
				return;
			}
			State["cfg|configBefore"] = value;
		}
		State["cfg|configNow"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + "|" + text;
	}

	private static void ShowConfigs()
	{
		if (ConfigRows == null)
		{
			return;
		}
		ConfigRows.Children.Clear();
		Action<string, string, Action> action = delegate(string title, string line, Action remove)
		{
			TextBlock label = new TextBlock
			{
				FontSize = 14.0,
				Foreground = Brush("#F4F1FF"),
				TextTrimming = TextTrimming.CharacterEllipsis,
				Text = title
			};
			Button button = PictureButton("Load", delegate
			{
				LoadConfig(line);
				SetStatus(T("Config loaded. Check your picks, then press APPLY."));
			});
			AutomationProperties.SetName(button, T("Load") + " " + title);
			if (remove == null)
			{
				ConfigRows.Children.Add(FileRow(label, button));
			}
			else
			{
				Button button2 = PictureButton("Delete", remove);
				AutomationProperties.SetName(button2, T("Delete") + " " + title);
				ConfigRows.Children.Add(FileRow(label, button, button2));
			}
		};
		string value;
		if (State.TryGetValue("cfg|configNow", out value))
		{
			action(T("Last saved config") + "   " + value.Substring(0, value.IndexOf('|')), value.Substring(value.IndexOf('|') + 1), null);
		}
		if (State.TryGetValue("cfg|configBefore", out value))
		{
			action(T("The one before it") + "   " + value.Substring(0, value.IndexOf('|')), value.Substring(value.IndexOf('|') + 1), null);
		}
		foreach (string item in State.Keys.Where((string text) => text.StartsWith("cfg|config1|", StringComparison.Ordinal)).OrderBy((string result) => result, StringComparer.CurrentCultureIgnoreCase).ToList())
		{
			string k2 = item;
			action(item.Substring("cfg|config1|".Length), State[item], delegate
			{
				CheckRecordOrReload();
				State.Remove(k2);
				SaveState();
				ShowConfigs();
			});
		}
		if (ConfigRows.Children.Count == 0)
		{
			ConfigRows.Children.Add(Words2("Nothing saved yet. VHO keeps your last two after each APPLY.", 13.0, "#8E86A8"));
		}
	}

	private static bool ConfigName(string n)
	{
		if (!string.IsNullOrWhiteSpace(n) && n.Length <= 24 && n == n.Trim() && !n.Any(char.IsControl) && !n.Contains("|"))
		{
			return !n.Equals("backup", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static void SaveConfig(string name, string line)
	{
		if (!ConfigName(name))
		{
			throw new InvalidDataException(T("Use a name of up to 24 characters."));
		}
		CheckRecordOrReload();
		string value;
		State.TryGetValue("cfg|config1|" + name, out value);
		if (value == null && State.Keys.Count((string k) => k.StartsWith("cfg|config1|", StringComparison.Ordinal)) >= 10)
		{
			throw new InvalidDataException(FormatUI("You can keep up to {0}. Delete one first.", 10));
		}
		State["cfg|config1|" + name] = line;
		try
		{
			SaveState();
		}
		catch
		{
			Put("cfg|config1|" + name, value);
			throw;
		}
	}

	private static Border ConfigPanel()
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(Heading2("SAVED CONFIGS"));
		TextBlock textBlock = Words2("Your whole setup: HUD, map, menus, cars, pictures and extras. Loading one only sets the picks. Nothing changes in the game until you press APPLY.", 13.0, "#C9C2E6");
		textBlock.Margin = new Thickness(0.0, 4.0, 0.0, 6.0);
		stackPanel.Children.Add(textBlock);
		stackPanel.Children.Add(ConfigRows = new StackPanel());
		TextBox name = new TextBox
		{
			FontSize = 14.0,
			MaxLength = 24,
			Foreground = Brush("#FFFFFF"),
			CaretBrush = Brush("#FFFFFF"),
			Background = Brush("#231A38"),
			BorderBrush = Brush("#6B5FA0"),
			Padding = new Thickness(8.0, 5.0, 8.0, 5.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		UiText(delegate
		{
			AutomationProperties.SetName(name, T("Name for this config"));
		});
		Button save = PictureButton("Save picks", delegate
		{
			SaveConfig(name.Text.Trim(), PackConfig(Picked()));
			name.Text = "";
			ShowConfigs();
			SetStatus(T("Config saved."));
		});
		save.IsEnabled = false;
		name.TextChanged += delegate
		{
			save.IsEnabled = ConfigName(name.Text.Trim());
		};
		DockPanel dockPanel = new DockPanel();
		dockPanel.Margin = new Thickness(0.0, 7.0, 0.0, 0.0);
		DockPanel dockPanel2 = dockPanel;
		DockPanel.SetDock(save, Dock.Right);
		TextBlock textBlock2 = Words2("Name for this config", 13.0, "#BEB3DB");
		textBlock2.VerticalAlignment = VerticalAlignment.Center;
		textBlock2.Margin = new Thickness(0.0, 0.0, 9.0, 0.0);
		DockPanel.SetDock(textBlock2, Dock.Left);
		dockPanel2.Children.Add(save);
		dockPanel2.Children.Add(textBlock2);
		dockPanel2.Children.Add(name);
		stackPanel.Children.Add(dockPanel2);
		LanguageChanged += ShowConfigs;
		Border border = new Border();
		border.Child = stackPanel;
		border.Margin = new Thickness(0.0, 0.0, 0.0, 16.0);
		border.Background = Brush("#140F24");
		border.BorderBrush = Brush("#403258");
		border.BorderThickness = new Thickness(1.0);
		border.CornerRadius = new CornerRadius(6.0);
		border.Padding = new Thickness(16.0, 10.0, 16.0, 12.0);
		return border;
	}

	private static bool CanWrite(string dir)
	{
		try
		{
			if (!Directory.Exists(dir))
			{
				return true;
			}
			using (new FileStream(System.IO.Path.Combine(dir, "vho-" + Guid.NewGuid().ToString("N").Substring(0, 12) + ".tmp"), FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose))
			{
			}
			return true;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
		catch (IOException)
		{
			return true;
		}
	}

	private static bool Blocked()
	{
		if (Root != null)
		{
			if (CanWrite(Root) && CanWrite(System.IO.Path.Combine(Root, "mediapc")))
			{
				return !CanWrite(DataDir);
			}
			return true;
		}
		return false;
	}

	private static void SavePicks()
	{
		Directory.CreateDirectory(System.IO.Path.GetDirectoryName(PicksFile));
		Swap(PicksFile, delegate(string t)
		{
			File.WriteAllLines(t, new string[2]
			{
				Root ?? "",
				PackConfig(Picked())
			});
		});
	}

	private static void BringPicks()
	{
		string text = PicksArg ?? PicksFile;
		try
		{
			if (File.Exists(text) && new FileInfo(text).Length <= 65536)
			{
				string[] array = File.ReadAllLines(text);
				if (array.Length == 2 && Root != null && SamePath(array[0], Root))
				{
					LoadConfig(array[1]);
					TraceActivity(T("Your saved picks are back. Press APPLY when ready."));
				}
			}
		}
		catch (Exception ex)
		{
			if (!Busy(ex) && !(ex is ArgumentException))
			{
				throw;
			}
		}
	}

	private static void ForgetPicks()
	{
		string[] array = new string[2] { PicksArg, PicksFile };
		foreach (string text in array)
		{
			try
			{
				if (text != null && File.Exists(text))
				{
					File.Delete(text);
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
	}

	private static void AskAdmin()
	{
		bool isAdmin = IsAdmin;
		Find<TextBlock>("AdminCopy").Text = T(isAdmin ? "VHO already runs as admin, so another program or the folder's own settings are in the way. Check the folder, then try again." : "Your account can't change files there. VHO can save your picks and open again as admin.");
		Find<Button>("AdminRun").Visibility = (isAdmin ? Visibility.Collapsed : Visibility.Visible);
		Find<Grid>("Stage").IsEnabled = false;
		Find<Grid>("AdminPrompt").Visibility = Visibility.Visible;
		Find<Button>(isAdmin ? "AdminCancel" : "AdminRun").Focus();
	}

	private static void CloseAdmin()
	{
		Find<Grid>("AdminPrompt").Visibility = Visibility.Collapsed;
		Find<Grid>("Stage").IsEnabled = true;
	}

	private static void WireAdmin()
	{
		string[] array = new string[3] { "AdminCancel", "AdminSave", "AdminRun" };
		foreach (string name in array)
		{
			UiButton(Find<Button>(name));
		}
		UiLabel(Find<TextBlock>("AdminTitle"));
		Find<Button>("AdminCancel").Click += delegate
		{
			CloseAdmin();
		};
		Find<Button>("AdminSave").Click += delegate
		{
			try
			{
				SavePicks();
				W.Close();
			}
			catch (Exception ex)
			{
				CloseAdmin();
				SetStatus(ex.Message);
			}
		};
		Find<Button>("AdminRun").Click += delegate
		{
			try
			{
				SavePicks();
				if (TestMode || Headless)
				{
					W.Close();
				}
				else
				{
					Process.Start(new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName, "--picks \"" + PicksFile + "\" --after " + Process.GetCurrentProcess().Id)
					{
						UseShellExecute = true,
						Verb = "runas"
					});
					W.Close();
				}
			}
			catch (Win32Exception ex)
			{
				CloseAdmin();
				SetStatus((ex.NativeErrorCode == 1223) ? T("Windows didn't give permission. Your picks are saved.") : ex.Message);
			}
			catch (Exception ex2)
			{
				CloseAdmin();
				SetStatus(ex2.Message);
			}
		};
	}

	private static void WaitFor(string id)
	{
		int result;
		if (!int.TryParse(id, out result))
		{
			return;
		}
		try
		{
			using (Process process = Process.GetProcessById(result))
			{
				process.WaitForExit(15000);
			}
		}
		catch (ArgumentException)
		{
		}
		catch (InvalidOperationException)
		{
		}
		catch (Win32Exception)
		{
		}
	}

	private static Vehicle[] CarsIn(string group)
	{
		return Vehicles.Values.Where((Vehicle v) => InGroup(v, group)).ToArray();
	}

	private static void PickCars(string group, bool on)
	{
		if (Selecting)
		{
			return;
		}
		Selecting = true;
		try
		{
			Vehicle[] array = CarsIn(group);
			foreach (Vehicle vehicle in array)
			{
				Checks[vehicle.Id].IsChecked = on;
			}
		}
		finally
		{
			Selecting = false;
		}
		UpdateButton();
	}

	private static void ReadCars()
	{
		bool selecting = Selecting;
		Selecting = true;
		try
		{
			foreach (string item in CarBoxes.Keys.ToList())
			{
				Vehicle[] array = CarsIn(item);
				int num = array.Count((Vehicle v) => Checks[v.Id].IsChecked == true);
				int num2 = array.Count((Vehicle v) => StateKeys[v.Id] == "INSTALLED");
				int num3 = array.Count((Vehicle v) => StateKeys[v.Id] == "UPDATE READY");
				CarBoxes[item].IsChecked = num == array.Length;
				CarStates[item].Text = ((num2 == array.Length) ? T("Installed") : ((num3 > 0) ? T("Update ready") : ((num2 > 0) ? FormatUI("{0} of {1} installed", num2, array.Length) : T("Not installed"))));
				CarStates[item].Foreground = Brush((num2 == array.Length) ? "#00D1C1" : ((num2 > 0 || num3 > 0) ? "#FFD23F" : "#8E86A8"));
				string text = string.Join(", ", (from v in array
					where StateKeys[v.Id] == "OTHER CAR MOD" || StateKeys[v.Id] == "CHECK CAR FILES"
					select v.Car).ToArray());
				int num4 = array.Count((Vehicle v) => StateKeys[v.Id] == "EXTERNAL MATCH");
				CarNotes[item].Text = ((text != "") ? (T("Another mod changed these cars, so they stay as they are:") + " " + text) : ((num4 > 0) ? FormatUI("{0} of these cars already have this look from another mod.", num4) : ""));
				CarNotes[item].Visibility = ((CarNotes[item].Text == "") ? Visibility.Collapsed : Visibility.Visible);
			}
		}
		finally
		{
			Selecting = selecting;
		}
	}

	private static Border CarRow(string group)
	{
		if (CarCards == null)
		{
			CarCards = new AppearancePreview();
			CarCards.Watch(W);
		}
		bool flag = group == "tails";
		Border row = new Border
		{
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(12.0, 6.0, 14.0, 6.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 1.0),
			Background = Brushes.Transparent,
			Cursor = Cursors.Hand,
			Tag = "CUSTOM"
		};
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		CheckBox checkBox = (CarBoxes[group] = new CheckBox
		{
			Style = (Style)W.FindResource("Check")
		});
		CheckBox box = checkBox;
		StackPanel stackPanel = new StackPanel();
		stackPanel.Margin = new Thickness(14.0, 0.0, 16.0, 0.0);
		StackPanel stackPanel2 = stackPanel;
		TextBlock title = Words2(flag ? "Smoked tails" : "Dark interiors", 16.0, "#F4F1FF");
		title.FontWeight = FontWeights.SemiBold;
		stackPanel2.Children.Add(title);
		stackPanel2.Children.Add(Words2(flag ? "Dark tail lights for 8 cars. They still light up." : "Black cabins for 6 cars.", 13.5, "#BEB3DB"));
		stackPanel2.Children.Add(new TextBlock
		{
			FontSize = 12.5,
			Foreground = Brush("#8E86A8"),
			TextWrapping = TextWrapping.Wrap,
			Margin = new Thickness(0.0, 1.0, 0.0, 0.0),
			Text = (flag ? "Altezza '99, S2000 '03, Evo VIII MR '04, Evo IX MR '06, WRX STI '04 / '05 / '08, RX-8 R3 '11" : "Starion '88, Chaser GT '91, Gloria '95, Soarer 2.5 GT-T '97, Impreza 22B '98, LFA '10")
		});
		TextBlock textBlock = (CarNotes[group] = new TextBlock
		{
			FontSize = 12.5,
			Foreground = Brush("#FFC24D"),
			TextWrapping = TextWrapping.Wrap,
			Visibility = Visibility.Collapsed
		});
		TextBlock element = textBlock;
		stackPanel2.Children.Add(element);
		stackPanel2.Children.Add(More(flag ? "custom.md#smoked-tails" : "custom.md#dark-interiors"));
		TextBlock textBlock3 = (CarStates[group] = new TextBlock
		{
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center,
			TextAlignment = TextAlignment.Right,
			Width = 150.0,
			TextWrapping = TextWrapping.Wrap
		});
		TextBlock element2 = textBlock3;
		Grid.SetColumn(stackPanel2, 1);
		Grid.SetColumn(element2, 2);
		grid.Children.Add(box);
		grid.Children.Add(stackPanel2);
		grid.Children.Add(element2);
		row.Child = grid;
		UiText(delegate
		{
			AutomationProperties.SetName(box, title.Text);
		});
		row.MouseEnter += delegate
		{
			row.Background = (Brush)W.FindResource("RowSel");
		};
		row.MouseLeave += delegate
		{
			row.Background = Brushes.Transparent;
		};
		row.MouseLeftButtonUp += delegate(object s, MouseButtonEventArgs e)
		{
			if (!box.IsMouseOver && !(e.OriginalSource is TextElement))
			{
				box.IsChecked = box.IsChecked != true;
			}
		};
		box.Checked += delegate
		{
			PickCars(group, true);
		};
		box.Unchecked += delegate
		{
			PickCars(group, false);
		};
		CarCards.Bind(row, group);
		return row;
	}

	private static string LiftRoster(string layout)
	{
		Place[] array = Decode(layout);
		if (array[3].X == 0 && array[3].Y == 0)
		{
			return layout;
		}
		array[3].Y = Math.Max(-1600, Math.Min(1600, array[3].Y + 103));
		return Encode(array);
	}

	private static void LiftRosters()
	{
		if (State.ContainsKey("cfg|roster2"))
		{
			return;
		}
		foreach (string item in State.Keys.Where(delegate(string k)
		{
			switch (k)
			{
			default:
				return k.StartsWith("cfg|hudPreset1|", StringComparison.Ordinal);
			case "cfg|specialLayout1":
			case "cfg|specialDraft1":
			case "cfg|layout1":
				return true;
			}
		}).ToList())
		{
			try
			{
				State[item] = LiftRoster(State[item]);
			}
			catch (InvalidDataException)
			{
			}
			catch (FormatException)
			{
			}
			catch (OverflowException)
			{
			}
		}
		State["cfg|roster2"] = "1";
	}

	private static void RememberApply(List<string> want)
	{
		try
		{
			KeepConfig(want);
			SaveState();
		}
		catch (IOException)
		{
		}
		catch (UnauthorizedAccessException)
		{
		}
	}

	private static void TestPicks(string[] args)
	{
		string text;
		if ((text = Arg(args, "--opacity")) != null)
		{
			FadeOf(text);
			PendingFade = text;
		}
		if ((text = Arg(args, "--spinner")) != null)
		{
			SetSpinner((text == "none") ? null : text);
		}
		for (int i = 0; i < 3; i++)
		{
			if ((text = Arg(args, "--pic" + (i + 1))) != null)
			{
				SetPicture(i, (text == "none") ? null : text);
			}
		}
		for (int j = 0; j < 2; j++)
		{
			if ((text = Arg(args, (j == 0) ? "--splash1" : "--splash2")) != null)
			{
				SetSplash(Splash[j], (text == "none") ? null : text);
			}
		}
		string[] array = new string[2] { "startvideo", "loadvideo" };
		foreach (string id in array)
		{
			if ((text = Arg(args, (id == "startvideo") ? "--menu-video" : "--load-video")) != null)
			{
				string text2 = VideoFile(Mods.First((Mod m) => m.Id == id).Disk);
				if (text != "none")
				{
					CheckBink(text, 0L);
					CopyVideo(text, text2);
				}
				else if (File.Exists(text2))
				{
					File.Delete(text2);
				}
				ScanPacks(true);
				FpCache.Clear();
			}
		}
	}

	private static string TestConfig(string[] args)
	{
		string text = Arg(args, "--save-config");
		if (text != null)
		{
			SaveConfig(text, PackConfig((Arg(args, "--want") ?? "").Split(',')));
			return "saved " + text;
		}
		text = Arg(args, "--load-config");
		string value;
		if (!State.TryGetValue((text == "last") ? "cfg|configNow" : ((text == "before") ? "cfg|configBefore" : ("cfg|config1|" + text)), out value))
		{
			return "no such config";
		}
		if (text == "last" || text == "before")
		{
			value = value.Substring(value.IndexOf('|') + 1);
		}
		TakeConfig(value);
		return Apply(ReadConfig(value)[1].Split(',').ToList());
	}
}
internal sealed class DanceLogo
{
	private sealed class Word
	{
		internal readonly Canvas Layer = new Canvas();

		internal readonly List<System.Windows.Shapes.Path> Highlights = new List<System.Windows.Shapes.Path>();
	}

	private const double Width = 360.0;

	private const double Height = 75.0;

	private static readonly string[] Western = new string[4] { "Arial Black", "Segoe UI Black", "Arial", "Segoe UI" };

	internal static readonly string[] Jp = new string[5] { "Yu Gothic", "Yu Gothic UI", "Meiryo", "MS Gothic", "Microsoft YaHei" };

	private readonly Canvas stage = new Canvas
	{
		Width = 360.0,
		Height = 75.0,
		ClipToBounds = true,
		IsHitTestVisible = false
	};

	private readonly RoadLabels roadLabels;

	private readonly Word brand;

	private readonly SolidColorBrush edge = new SolidColorBrush(Color.FromRgb(112, 230, 232));

	private readonly TranslateTransform shine = new TranslateTransform();

	private readonly TranslateTransform sweepMove = new TranslateTransform();

	private readonly Stopwatch clock = Stopwatch.StartNew();

	private readonly double[] amplitude = new double[32];

	private readonly Color[] cycle = new Color[4]
	{
		C("#48EEDB"),
		C("#A16CFF"),
		C("#FF69D9"),
		C("#77ACFF")
	};

	private double[] noteT = new double[0];

	private double[] kickT = new double[0];

	private int[] noteL = new int[0];

	private double beatP;

	private double beatPh;

	private double lastPos = -1.0;

	private double lastMoved = -10.0;

	private Func<MediaPlayer> player;

	private Action<double> animatePoses;

	private static Color C(string s)
	{
		return (Color)ColorConverter.ConvertFromString(s);
	}

	private static double Wrap(double x, double n)
	{
		x %= n;
		if (!(x < 0.0))
		{
			return x;
		}
		return x + n;
	}

	private static double Bounce(double d)
	{
		if (d < 0.0 || d > 0.45)
		{
			return 0.0;
		}
		double num = ((d < 0.075) ? (d / 0.075) : ((0.45 - d) / 0.375));
		return num * num * (3.0 - 2.0 * num);
	}

	private static Color Mix(Color a, Color b, double k)
	{
		return Color.FromRgb((byte)((double)(int)a.R + (double)(b.R - a.R) * k), (byte)((double)(int)a.G + (double)(b.G - a.G) * k), (byte)((double)(int)a.B + (double)(b.B - a.B) * k));
	}

	internal static Typeface Face(string value, string[] candidates, FontWeight weight)
	{
		foreach (string familyName in candidates)
		{
			Typeface typeface = new Typeface(new FontFamily(familyName), FontStyles.Normal, weight, FontStretches.Normal);
			GlyphTypeface glyphTypeface;
			if (!typeface.TryGetGlyphTypeface(out glyphTypeface))
			{
				continue;
			}
			bool flag = true;
			foreach (char c in value)
			{
				ushort value2;
				if (!char.IsWhiteSpace(c) && (!glyphTypeface.CharacterToGlyphMap.TryGetValue(c, out value2) || value2 == 0))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return typeface;
			}
		}
		return null;
	}

	private static FormattedText Shape(string text, Typeface font, double size)
	{
		return new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, font, size, Brushes.White, 1.0);
	}

	public DanceLogo(Canvas into, Canvas road)
	{
		Canvas.SetLeft(stage, 0.0);
		Canvas.SetTop(stage, 1.0);
		into.Children.Add(stage);
		brand = BuildWord("ViBECHECK", Face("ViBECHECK", Western, FontWeights.Black) ?? new Typeface("Segoe UI"), false);
		stage.Children.Add(brand.Layer);
		roadLabels = new RoadLabels(road);
		Frame(0.0, -1.0);
	}

	public void SetCues(double[] notes, int[] letters, double[] kicks, double period, double phase)
	{
		noteT = notes;
		noteL = letters;
		kickT = kicks;
		beatP = period;
		beatPh = phase;
	}

	private static LinearGradientBrush Vertical(double y1, double y2)
	{
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
		linearGradientBrush.MappingMode = BrushMappingMode.Absolute;
		linearGradientBrush.StartPoint = new Point(0.0, y1);
		linearGradientBrush.EndPoint = new Point(0.0, y2);
		return linearGradientBrush;
	}

	private Word BuildWord(string text, Typeface tf, bool east)
	{
		Word word = new Word();
		double num = 0.0;
		Rect empty = Rect.Empty;
		List<Geometry> list = new List<Geometry>();
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			FormattedText formattedText = Shape(c.ToString(), tf, 64.0);
			if (!char.IsWhiteSpace(c))
			{
				Geometry geometry = formattedText.BuildGeometry(new Point(num, 0.0));
				geometry.Freeze();
				list.Add(geometry);
				empty.Union(geometry.Bounds);
			}
			num += formattedText.WidthIncludingTrailingWhitespace + (east ? 3.0 : 1.0);
		}
		double num2 = Math.Min(1.05, 44.0 / Math.Max(1.0, empty.Height));
		double num3 = Math.Min(330.0 / Math.Max(1.0, empty.Width), east ? (num2 * 1.09) : num2);
		double num4 = (east ? (-0.13) : (-0.22));
		MatrixTransform matrixTransform = new MatrixTransform(num3, 0.0, num2 * num4, num2, 180.0 - num3 * (empty.Left + empty.Width * 0.5) - num2 * num4 * (empty.Top + empty.Height * 0.5), 45.0 - num2 * (empty.Top + empty.Height * 0.5));
		matrixTransform.Freeze();
		if (!east && text == "ViBECHECK")
		{
			Matrix matrix = matrixTransform.Matrix;
			matrix.Invert();
			Geometry geometry2 = Geometry.Parse("M 3,18 L 16,15 L 30,55 L 45,16 L 59,19 L 36,67 L 22,67 Z").Clone();
			geometry2.Transform = new MatrixTransform(matrix);
			list[0] = geometry2.GetFlattenedPathGeometry(0.06, ToleranceType.Absolute);
			Rect empty2 = Rect.Empty;
			for (int j = 1; j < list.Count; j++)
			{
				empty2.Union(matrixTransform.TransformBounds(list[j].Bounds));
			}
			Matrix matrix2 = matrixTransform.Matrix;
			matrix2.ScaleAt((empty2.Right - 57.0) / empty2.Width, 1.0, empty2.Right, 0.0);
			matrix2.Append(matrix);
			MatrixTransform matrixTransform2 = new MatrixTransform(matrix2);
			matrixTransform2.Freeze();
			for (int k = 1; k < list.Count; k++)
			{
				Geometry geometry3 = list[k].Clone();
				geometry3.Transform = matrixTransform2;
				geometry3.Freeze();
				list[k] = geometry3;
			}
		}
		LinearGradientBrush linearGradientBrush = Vertical(empty.Top, empty.Bottom);
		linearGradientBrush.GradientStops.Add(new GradientStop(C("#FFFFFF"), 0.0));
		linearGradientBrush.GradientStops.Add(new GradientStop(C("#CDE7FF"), 0.4));
		linearGradientBrush.GradientStops.Add(new GradientStop(C("#443098"), 0.51));
		linearGradientBrush.GradientStops.Add(new GradientStop(C("#8855FF"), 0.64));
		linearGradientBrush.GradientStops.Add(new GradientStop(C("#FF8AE8"), 1.0));
		linearGradientBrush.Freeze();
		LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush();
		linearGradientBrush2.MappingMode = BrushMappingMode.Absolute;
		linearGradientBrush2.StartPoint = new Point(empty.Left, 0.0);
		linearGradientBrush2.EndPoint = new Point(empty.Left + empty.Width * 0.66, 0.0);
		linearGradientBrush2.SpreadMethod = GradientSpreadMethod.Repeat;
		LinearGradientBrush linearGradientBrush3 = linearGradientBrush2;
		linearGradientBrush3.GradientStops.Add(new GradientStop(C("#4D8BFF"), 0.0));
		linearGradientBrush3.GradientStops.Add(new GradientStop(C("#9B5CFF"), 0.25));
		linearGradientBrush3.GradientStops.Add(new GradientStop(C("#FF4FD8"), 0.5));
		linearGradientBrush3.GradientStops.Add(new GradientStop(C("#2FE6D0"), 0.75));
		linearGradientBrush3.GradientStops.Add(new GradientStop(C("#4D8BFF"), 1.0));
		TransformGroup transformGroup = new TransformGroup();
		transformGroup.Children.Add(new ScaleTransform(1.0 / empty.Width, 1.0));
		transformGroup.Children.Add(sweepMove);
		transformGroup.Children.Add(new ScaleTransform(empty.Width, 1.0));
		linearGradientBrush3.Transform = transformGroup;
		LinearGradientBrush linearGradientBrush4 = Vertical(empty.Top, empty.Bottom);
		linearGradientBrush4.GradientStops.Add(new GradientStop(Colors.Transparent, 0.46));
		linearGradientBrush4.GradientStops.Add(new GradientStop(Color.FromArgb(220, 0, 0, 0), 0.58));
		linearGradientBrush4.Freeze();
		LinearGradientBrush linearGradientBrush5 = new LinearGradientBrush();
		linearGradientBrush5.MappingMode = BrushMappingMode.Absolute;
		linearGradientBrush5.StartPoint = new Point(empty.Left, 0.0);
		linearGradientBrush5.EndPoint = new Point(empty.Right, empty.Width * 0.18);
		LinearGradientBrush linearGradientBrush6 = linearGradientBrush5;
		linearGradientBrush6.GradientStops.Add(new GradientStop(Color.FromArgb(0, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.42));
		linearGradientBrush6.GradientStops.Add(new GradientStop(Color.FromArgb(206, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.5));
		linearGradientBrush6.GradientStops.Add(new GradientStop(Color.FromArgb(0, byte.MaxValue, byte.MaxValue, byte.MaxValue), 0.58));
		TransformGroup transformGroup2 = new TransformGroup();
		transformGroup2.Children.Add(new ScaleTransform(1.0 / empty.Width, 1.0));
		transformGroup2.Children.Add(shine);
		transformGroup2.Children.Add(new ScaleTransform(empty.Width, 1.0));
		linearGradientBrush6.Transform = transformGroup2;
		SolidColorBrush solidColorBrush = new SolidColorBrush(C("#190632"));
		solidColorBrush.Freeze();
		foreach (Geometry item in list)
		{
			MatrixTransform renderTransform = matrixTransform;
			System.Windows.Shapes.Path path = new System.Windows.Shapes.Path();
			path.Data = item;
			path.Fill = solidColorBrush;
			path.RenderTransform = renderTransform;
			System.Windows.Shapes.Path element = path;
			Canvas.SetLeft(element, 3.0);
			Canvas.SetTop(element, 4.0);
			word.Layer.Children.Add(element);
			word.Layer.Children.Add(new System.Windows.Shapes.Path
			{
				Data = item,
				Fill = linearGradientBrush,
				Stroke = edge,
				StrokeThickness = (east ? 1.05 : 2.25),
				StrokeLineJoin = PenLineJoin.Round,
				RenderTransform = renderTransform
			});
			System.Windows.Shapes.Path path2 = new System.Windows.Shapes.Path();
			path2.Data = item;
			path2.Fill = linearGradientBrush3;
			path2.OpacityMask = linearGradientBrush4;
			path2.RenderTransform = renderTransform;
			System.Windows.Shapes.Path path3 = path2;
			word.Highlights.Add(path3);
			word.Layer.Children.Add(path3);
			word.Layer.Children.Add(new System.Windows.Shapes.Path
			{
				Data = item,
				Fill = linearGradientBrush6,
				RenderTransform = renderTransform
			});
		}
		return word;
	}

	public void Start(Func<MediaPlayer> p, Action<double> poses)
	{
		player = p;
		animatePoses = poses;
		clock.Restart();
		CompositionTarget.Rendering -= OnFrame;
		CompositionTarget.Rendering += OnFrame;
	}

	public void Stop()
	{
		CompositionTarget.Rendering -= OnFrame;
	}

	private void OnFrame(object sender, EventArgs args)
	{
		double totalSeconds = clock.Elapsed.TotalSeconds;
		Frame(totalSeconds, -1.0);
		animatePoses(totalSeconds + 1.0);
	}

	private void Motion(Word word, double t, double song)
	{
		int count = word.Highlights.Count;
		double val = 0.0;
		if (song >= 0.0)
		{
			Array.Clear(amplitude, 0, count);
			int num = Array.BinarySearch(noteT, song);
			if (num < 0)
			{
				num = ~num;
			}
			int num2 = num - 1;
			while (num2 >= 0 && song - noteT[num2] < 0.45)
			{
				int num3 = Math.Min(count - 1, Math.Max(0, (int)Math.Round((double)(noteL[num2] * (count - 1)) / 8.0)));
				amplitude[num3] = Math.Max(amplitude[num3], Bounce(song - noteT[num2]));
				num2--;
			}
			if (beatP > 0.1)
			{
				double num4 = Math.Floor((song - beatPh) / beatP);
				double d = song - (beatPh + num4 * beatP);
				int num5 = (int)Wrap(num4, count);
				double num6 = Bounce(d);
				amplitude[num5] = Math.Max(amplitude[num5], 0.55 * num6);
				val = 0.3 * num6;
			}
			int num7 = Array.BinarySearch(kickT, song);
			if (num7 < 0)
			{
				num7 = ~num7;
			}
			if (num7 > 0)
			{
				val = Math.Max(val, Bounce(song - kickT[num7 - 1]));
			}
		}
		for (int i = 0; i < count; i++)
		{
			word.Highlights[i].Opacity = ((song < 0.0) ? 0.9 : (0.76 + 0.24 * Math.Max(val, amplitude[i])));
		}
	}

	public void Frame(double t, double song)
	{
		if (song < 0.0 && player != null && noteT.Length > 0)
		{
			MediaPlayer mediaPlayer = player();
			if (mediaPlayer != null)
			{
				double totalSeconds = mediaPlayer.Position.TotalSeconds;
				if (Math.Abs(totalSeconds - lastPos) > 0.0001)
				{
					lastMoved = t;
				}
				lastPos = totalSeconds;
				if (t - lastMoved < 0.5)
				{
					song = totalSeconds;
				}
			}
		}
		double num = Wrap(t * (double)cycle.Length / 6.0, cycle.Length);
		int num2 = (int)num;
		edge.Color = Mix(cycle[num2], cycle[(num2 + 1) % cycle.Length], num - (double)num2);
		shine.X = -1.1 + Math.Min(1.0, Wrap(t, 6.0) / 1.45) * 2.25;
		sweepMove.X = Wrap(t, 6.0) / 6.0 * 0.66;
		Motion(brand, t, song);
		roadLabels.Frame(t);
	}
}
internal sealed class RoadLabels
{
	private const double Loop = 36.0;

	private readonly Canvas edge = new Canvas
	{
		Width = 34.0,
		Height = 180.0,
		IsHitTestVisible = false
	};

	private readonly TranslateTransform crawl = new TranslateTransform();

	private double period;

	private static SolidColorBrush Ink(string v)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(v));
		solidColorBrush.Freeze();
		return solidColorBrush;
	}

	private static void Place(Canvas a, UIElement e, double x, double y)
	{
		Canvas.SetLeft(e, x);
		Canvas.SetTop(e, y);
		a.Children.Add(e);
	}

	private static GradientStop Stop(string hex, double at)
	{
		return new GradientStop(Ink(hex).Color, at);
	}

	private static double Wrap(double v, double p)
	{
		return v - p * Math.Floor(v / p);
	}

	private static LinearGradientBrush Fade(bool vertical)
	{
		LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
		linearGradientBrush.StartPoint = new Point(0.0, 0.0);
		linearGradientBrush.EndPoint = (vertical ? new Point(0.0, 1.0) : new Point(1.0, 0.0));
		LinearGradientBrush linearGradientBrush2 = linearGradientBrush;
		linearGradientBrush2.GradientStops.Add(Stop("#00000000", 0.0));
		linearGradientBrush2.GradientStops.Add(Stop("#FF000000", 0.16));
		linearGradientBrush2.GradientStops.Add(Stop("#FF000000", 0.84));
		linearGradientBrush2.GradientStops.Add(Stop("#00000000", 1.0));
		linearGradientBrush2.Freeze();
		return linearGradientBrush2;
	}

	public RoadLabels(Canvas road)
	{
		edge.Opacity = 0.33;
		edge.OpacityMask = Fade(true);
		Place(edge, new TextBlock
		{
			Text = "ViBECHECK   ·   CAR CLUB",
			FontFamily = new FontFamily("Consolas"),
			FontWeight = FontWeights.Bold,
			FontSize = 11.0,
			Foreground = Ink("#FF78D5"),
			RenderTransform = new RotateTransform(90.0)
		}, 14.0, 21.0);
		if (DanceLogo.Face("バイブチェック", DanceLogo.Jp, FontWeights.Bold) != null)
		{
			Place(edge, new TextBlock
			{
				Text = "バ\nイ\nブ\nチ\nェ\nッ\nク",
				FontSize = 11.0,
				LineHeight = 18.0,
				FontFamily = new FontFamily("Yu Gothic UI, Meiryo, MS Gothic"),
				Foreground = Ink("#CEABFF")
			}, 18.0, 23.0);
		}
		Place(road, edge, 946.0, 36.0);
		Ticker(road);
	}

	private void Ticker(Canvas host)
	{
		Canvas canvas = new Canvas();
		canvas.Width = 487.0;
		canvas.Height = 20.0;
		canvas.ClipToBounds = true;
		canvas.Background = Ink("#BE090616");
		Canvas canvas2 = canvas;
		Border border = new Border();
		border.Width = 487.0;
		border.Height = 20.0;
		border.OpacityMask = Fade(false);
		border.Child = canvas2;
		Border e = border;
		Place(host, e, 219.0, 277.0);
		TextBlock textBlock = new TextBlock();
		textBlock.FontSize = 11.0;
		textBlock.FontFamily = new FontFamily("Consolas");
		textBlock.FontWeight = FontWeights.Bold;
		textBlock.Foreground = Ink("#E1DCF5");
		textBlock.RenderTransform = crawl;
		TextBlock textBlock2 = textBlock;
		TextOptions.SetTextHintingMode(textBlock2, TextHintingMode.Animated);
		for (int i = 0; i < 2; i++)
		{
			string[] array = new string[7] { "WELCOME TO THE ViBECHECK CAR CLUB", "FH6 DRiFT & CRUiSE", "SiLENT CRUiSES ON + OFF ROAD", "ALWAYS #RWD", "TANDEMS", "VIBECHECKCARCLUB.NET", "HORiZON OVERHAUL (VHO)" };
			foreach (string text in array)
			{
				textBlock2.Inlines.Add(new Run(string.Join(" ", text.ToCharArray()) + "   "));
				textBlock2.Inlines.Add(new Run("★   ")
				{
					Foreground = Ink("#FF75B4")
				});
			}
		}
		textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		period = Math.Max(1.0, textBlock2.DesiredSize.Width / 2.0);
		Place(canvas2, textBlock2, 0.0, 3.0);
	}

	public void Frame(double t)
	{
		crawl.X = (0.0 - Wrap(t, 36.0)) * period / 36.0;
	}
}
internal sealed class PoseTrack
{
	private readonly WriteableBitmap surface;

	private readonly Int32Rect region;

	private readonly int stride;

	private readonly byte[][] keys;

	private readonly byte[] pixels;

	private readonly int[] first;

	private readonly int[] last;

	private int shown = -1;

	private int lowerShown = -1;

	public PoseTrack(Image image, BitmapSource[] sequence)
	{
		int pixelWidth = sequence[0].PixelWidth;
		int pixelHeight = sequence[0].PixelHeight;
		stride = pixelWidth * 4;
		region = new Int32Rect(0, 0, pixelWidth, pixelHeight);
		surface = new WriteableBitmap(pixelWidth, pixelHeight, 96.0, 96.0, PixelFormats.Pbgra32, null);
		keys = new byte[sequence.Length][];
		first = new int[keys.Length];
		last = new int[keys.Length];
		pixels = new byte[stride * pixelHeight];
		for (int i = 0; i < keys.Length; i++)
		{
			FormatConvertedBitmap formatConvertedBitmap = new FormatConvertedBitmap(sequence[i], PixelFormats.Pbgra32, null, 0.0);
			keys[i] = new byte[pixels.Length];
			formatConvertedBitmap.CopyPixels(keys[i], stride, 0);
		}
		for (int j = 0; j < keys.Length; j++)
		{
			byte[] array = keys[j];
			byte[] array2 = keys[(j + 1) % keys.Length];
			int k = 0;
			int num;
			for (num = pixels.Length; k < num && array[k] == array2[k]; k++)
			{
			}
			while (num > k && array[num - 1] == array2[num - 1])
			{
				num--;
			}
			first[j] = k;
			last[j] = num;
		}
		Draw(0.0);
		image.Source = surface;
	}

	public int Draw(double seconds)
	{
		return DrawBands(seconds, seconds, pixels.Length);
	}

	public void DrawSeated(double seconds)
	{
		DrawBands(seconds, seconds / 3.0, stride * (region.Height / 2));
	}

	private int DrawBands(double top, double bottom, int split)
	{
		bool changed = false;
		int result = Band(top, 0, split, ref shown, ref changed);
		if (split < pixels.Length)
		{
			Band(bottom, split, pixels.Length, ref lowerShown, ref changed);
		}
		if (changed)
		{
			surface.WritePixels(region, pixels, stride, 0);
		}
		return result;
	}

	private int Band(double seconds, int start, int end, ref int previous, ref bool changed)
	{
		double num = seconds * (double)keys.Length / 4.0;
		int num2 = (int)Math.Floor(num) % keys.Length;
		int num3 = (int)Math.Round((num - Math.Floor(num)) * 256.0);
		int num4 = Math.Max(first[num2], start);
		int num5 = Math.Min(last[num2], end);
		int num6 = num2 * 257 + ((num4 < num5) ? num3 : 0);
		if (num6 == previous)
		{
			return num2;
		}
		byte[] array = keys[num2];
		byte[] array2 = keys[(num2 + 1) % keys.Length];
		Buffer.BlockCopy(array, start, pixels, start, end - start);
		for (int i = num4; i < num5; i++)
		{
			pixels[i] = (byte)(array[i] * (256 - num3) + array2[i] * num3 + 128 >> 8);
		}
		previous = num6;
		changed = true;
		return num2;
	}
}
internal sealed class AppearancePreview
{
	private readonly Popup popup = new Popup
	{
		Placement = PlacementMode.Right,
		AllowsTransparency = true,
		PopupAnimation = PopupAnimation.Fade,
		StaysOpen = true,
		IsHitTestVisible = false,
		Focusable = false,
		HorizontalOffset = 5.0
	};

	private readonly DispatcherTimer delay = new DispatcherTimer
	{
		Interval = TimeSpan.FromMilliseconds(300.0)
	};

	private FrameworkElement target;

	private static readonly Dictionary<string, BitmapSource> cache = new Dictionary<string, BitmapSource>();

	private static SolidColorBrush Ink(string s)
	{
		return new SolidColorBrush((Color)ColorConverter.ConvertFromString(s));
	}

	private static LinearGradientBrush Shade(string a, string b)
	{
		return new LinearGradientBrush(Ink(a).Color, Ink(b).Color, 90.0);
	}

	private static BitmapSource Picture(string key)
	{
		BitmapSource value;
		if (cache.TryGetValue(key, out value))
		{
			return value;
		}
		using (Stream streamSource = Assembly.GetExecutingAssembly().GetManifestResourceStream("preview:" + key))
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.StreamSource = streamSource;
			bitmapImage.EndInit();
			value = ((key == "cars") ? ((BitmapSource)bitmapImage) : ((BitmapSource)new CroppedBitmap(bitmapImage, new Int32Rect(166, 1009, 1248, 832))));
			value.Freeze();
			return cache[key] = value;
		}
	}

	private static Image Scene(bool lamp, bool dark)
	{
		Image image = new Image();
		image.Width = 198.0;
		image.Height = 132.0;
		image.Source = new CroppedBitmap(Picture("cars"), new Int32Rect(dark ? 768 : 0, lamp ? 512 : 0, 768, 512));
		Image result = image;
		RenderOptions.SetBitmapScalingMode(result, BitmapScalingMode.HighQuality);
		return result;
	}

	private static TextBlock Label(string s, string color, double size)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.Text = s;
		textBlock.Foreground = Ink(color);
		textBlock.FontSize = size;
		textBlock.FontWeight = FontWeights.SemiBold;
		textBlock.Margin = new Thickness(0.0, 3.0, 0.0, 4.0);
		return textBlock;
	}

	internal static Border Card(string key)
	{
		StackPanel stackPanel = new StackPanel();
		if (key == "industrial")
		{
			stackPanel.Children.Add(Label("Cell-shade Gen2", "#FFFFFF", 16.0));
			Image image = new Image();
			image.Width = 360.0;
			image.Height = 240.0;
			image.Source = Picture(key);
			Image element = image;
			RenderOptions.SetBitmapScalingMode(element, BitmapScalingMode.HighQuality);
			stackPanel.Children.Add(element);
			stackPanel.Children.Add(Label("Muted terrain and stronger road outlines.", "#D1CBE0", 13.0));
		}
		else
		{
			bool[] array = new bool[2] { true, false };
			foreach (bool flag in array)
			{
				if ((!flag || !(key == "interiors")) && (flag || !(key == "tails")))
				{
					stackPanel.Children.Add(Label(flag ? "Smoked tails" : "Dark interiors", "#FFFFFF", 16.0));
					UniformGrid uniformGrid = new UniformGrid();
					uniformGrid.Columns = 2;
					UniformGrid uniformGrid2 = uniformGrid;
					bool[] array2 = new bool[2] { false, true };
					foreach (bool flag2 in array2)
					{
						StackPanel stackPanel2 = new StackPanel();
						stackPanel2.Margin = new Thickness(3.0, 0.0, 3.0, 0.0);
						StackPanel stackPanel3 = stackPanel2;
						stackPanel3.Children.Add(Scene(flag, flag2));
						stackPanel3.Children.Add(Label(flag2 ? "AFTER" : "BEFORE", flag2 ? "#73F5D9" : "#CBC6E3", 12.0));
						uniformGrid2.Children.Add(stackPanel3);
					}
					stackPanel.Children.Add(uniformGrid2);
				}
			}
			stackPanel.Children.Add(Label("Illustration  /  Appearance varies by car", "#BFB9D7", 12.0));
		}
		Border border = new Border();
		border.Background = Ink("#0D0A18");
		border.Padding = new Thickness(10.0, 6.0, 10.0, 6.0);
		border.BorderThickness = new Thickness(1.0);
		border.BorderBrush = Shade("#C190FF", "#58F5DA");
		border.CornerRadius = new CornerRadius(9.0);
		border.Child = stackPanel;
		border.IsHitTestVisible = false;
		return border;
	}

	private void Hide()
	{
		delay.Stop();
		popup.IsOpen = false;
		target = null;
	}

	public AppearancePreview()
	{
		DispatcherTimer dispatcherTimer = delay;
		EventHandler value = delegate
		{
			delay.Stop();
			if (target != null && target.IsVisible && target.IsEnabled && (target.IsMouseOver || target.IsKeyboardFocusWithin))
			{
				popup.IsOpen = true;
			}
		};
		dispatcherTimer.Tick += value;
	}

	public void Bind(FrameworkElement row, string key)
	{
		Border content = null;
		Action<bool> show = delegate(bool keyboard)
		{
			Hide();
			target = row;
			popup.PlacementTarget = row;
			if (content == null)
			{
				content = Card(key);
			}
			popup.Child = content;
			if (keyboard)
			{
				popup.IsOpen = true;
			}
			else
			{
				delay.Start();
			}
		};
		row.MouseEnter += delegate
		{
			show(false);
		};
		row.MouseLeave += delegate
		{
			if (target == row)
			{
				Hide();
			}
		};
		row.GotKeyboardFocus += delegate
		{
			if (Mouse.LeftButton != MouseButtonState.Pressed)
			{
				show(true);
			}
		};
		row.LostKeyboardFocus += delegate
		{
			if (target == row)
			{
				Hide();
			}
		};
		row.PreviewKeyDown += delegate(object s, KeyEventArgs e)
		{
			if (e.Key == Key.Escape && target == row)
			{
				Hide();
				e.Handled = true;
			}
		};
		row.IsVisibleChanged += delegate
		{
			if (!row.IsVisible && target == row)
			{
				Hide();
			}
		};
		row.IsEnabledChanged += delegate
		{
			if (!row.IsEnabled && target == row)
			{
				Hide();
			}
		};
		row.Unloaded += delegate
		{
			if (target == row)
			{
				Hide();
			}
		};
	}

	public void Watch(Window owner)
	{
		owner.PreviewKeyDown += delegate(object s, KeyEventArgs e)
		{
			if (e.Key == Key.Escape && target != null)
			{
				Hide();
				e.Handled = true;
			}
		};
		owner.Deactivated += delegate
		{
			Hide();
		};
		owner.Closed += delegate
		{
			Hide();
		};
	}
}
