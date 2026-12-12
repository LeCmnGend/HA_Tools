using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AcApplication = Autodesk.AutoCAD.ApplicationServices.Application;

namespace HA_LAT
{
    // IDs are the KCS_LAT.molSYS_VAR constants recovered from the original.
    internal enum LatElementType { Lintel = 1, CanopyType1 = 2, CanopyType2 = 3, WallTie = 4 }

    internal partial class LatMainWindow : UserControl
    {
        // Snapshot of the controls used by DSG frmMain.Get_Data; source-side
        // conversion and bounded validation are connected, while exact
        // original validation parity remains an evidence limit.
        internal sealed class DrawInput
        {
            internal LatElementType ElementType;
            internal string Width, ParameterT, L1, BeamLength, PlanScale, PolylineWidth, SupportLength;
            internal object Stirrup, CanopyMain, CanopySecondary;
            internal bool? ShowSupport, ShowCount, BlockStyle;
        }

        internal static DrawInput PendingDrawInput { get; private set; }
        private static LatMainWindow current;
        private static Window hostWindow;
        private LatElementType selectedType = LatElementType.Lintel;
        private string configPath;

        private LatMainWindow()
        {
            InitializeComponent();
            Add_Handle();
            Loaded += frmMain_Loaded;
            SelectType(LatElementType.Lintel);
        }

        // Original KCS_LAT.frmMain event names recovered from static REA metadata.
        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.GetPosition(borMain).Y <= 26 && e.ButtonState == MouseButtonState.Pressed)
            {
                Window host = Window.GetWindow(this);
                if (host != null) host.DragMove();
            }
        }

        private void btnHuy_Click(object sender, RoutedEventArgs e)
        {
            hostWindow?.Close();
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (!Get_Data() || !Check_Input()) return;
            DispatchDrawMode();
        }

        private void frmMain_Loaded(object sender, RoutedEventArgs e) => LoadOriginalDisplayValues();

        // Original helper surface retained; recovered routes are connected and
        // unresolved original semantics remain explicit.
        private void save_config()
        {
            if (!LatXData.TryReadConfig(out string data, out string path))
            {
                Pending("Không tìm thấy cấu hình gốc để lưu");
                return;
            }
            string[] fields = data.Trim().Split('$');
            if (fields.Length < 19)
            {
                Pending("Cấu hình gốc không đủ trường để lưu");
                return;
            }
            fields[1] = txtB.Text.Trim();
            fields[2] = txtL1.Text.Trim();
            fields[3] = txtT.Text.Trim();
            fields[4] = txtLDam.Text.Trim();
            fields[5] = txtPLWidth.Text.Trim();
            fields[6] = txtLk.Text.Trim();
            fields[7] = (chkDoanKeLenTuong.IsChecked == true).ToString();
            fields[10] = txtPlan_DScale.Text.Trim();
            fields[13] = SerializeBarLabel(lblStirrup.Content as string);
            fields[14] = SerializeBarLabel(lblOVang_Main.Content as string);
            fields[15] = SerializeBarLabel(lblOVang_Sub.Content as string);
            fields[16] = (chkHienThiSoLuong.IsChecked == true).ToString();
            fields[18] = (chkIsBlockStyle.IsChecked == true).ToString();
            if (!LatXData.TryWriteConfig(string.Join("$", fields), path))
                Pending("Không ghi được cấu hình gốc");
        }

        private void load_config() => LoadOriginalDisplayValues();

        // ASSUMPTION: the locked original Add_Handle route is the event-binding
        // phase for frmMain. Bind the recovered current-port surface once here;
        // this connects the UI without claiming the missing original body.
        private void Add_Handle()
        {
            radLanhTo.Checked += RadioButton_Checked;
            radGiangTuong.Checked += RadioButton_Checked;
            radOV_Type1.Checked += RadioButton_Checked;
            radOV_Type2.Checked += RadioButton_Checked;
            menuDefaults.Click += mnuDEF_DefaultValue_Click;
            menuHelpManual.Click += mnuHELP_HTU_Click;
            menuHelpAbout.Click += mnuHELP_About_Click;
            lblStirrup.Click += LinkButton_Click;
            lblOVang_Main.Click += LinkButton_Click;
            lblOVang_Sub.Click += LinkButton_Click;
            btnDeleteText.Click += butDelete_Label_Click;
            btnWidth.Click += butMod_B_Click;
            btnSupport.Click += butMod_Ladd_Click;
            btnAngle.Click += butMod_Anfa_Click;
            btnSchedule.Click += butATK_Click;
            btnDraw.Click += btnOK_Click;
            btnClose.Click += btnHuy_Click;
            btnCancel.Click += btnHuy_Click;
            borMain.MouseLeftButtonDown += Border_MouseDown;
        }

        private void Show_Data() => LatEditorListWindow.ShowWindow();

        private bool Get_Data()
        {
            return !string.IsNullOrWhiteSpace(txtB.Text) &&
                !string.IsNullOrWhiteSpace(txtT.Text) &&
                !string.IsNullOrWhiteSpace(txtL1.Text) &&
                !string.IsNullOrWhiteSpace(txtLDam.Text) &&
                !string.IsNullOrWhiteSpace(txtPlan_DScale.Text) &&
                !string.IsNullOrWhiteSpace(txtPLWidth.Text) &&
                !string.IsNullOrWhiteSpace(txtLk.Text);
        }

        private bool Check_Input()
        {
            string[] required = { txtB.Text, txtT.Text, txtL1.Text, txtLDam.Text, txtPlan_DScale.Text, txtPLWidth.Text, txtLk.Text };
            foreach (string text in required)
                // The current XData/CAD schema stores these dimensions as
                // integers and the draw route consumes int values. Keep the
                // legacy +N beam-length syntax accepted by Int32 parsing,
                // while rejecting decimal input before command dispatch.
                if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) || value < 0)
                {
                    Pending("Thông số đầu vào phải là số nguyên không âm");
                    return false;
                }
            string[] barLabels =
            {
                lblStirrup.Content as string,
                lblOVang_Main.Content as string,
                lblOVang_Sub.Content as string
            };
            if (barLabels.Any(label => !TryParseBarLabel(label, out _)))
            {
                Pending("Thông số cốt thép chưa hợp lệ");
                return false;
            }
            return true;
        }

        private void Set_Form() => LoadOriginalDisplayValues();

        private void mnuDEF_DefaultValue_Click(object sender, RoutedEventArgs e) => ShowDefaults();

        private void mnuHELP_HTU_Click(object sender, RoutedEventArgs e)
        {
            // ASSUMPTION: 0600162D proves application-relative help launch;
            // encrypted filename is unresolved, so only bounded LAT/HTU PDFs are searched.
            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string[] helpMatches;
            try
            {
                var candidates = new List<string>();
                if (Directory.Exists(basePath))
                    candidates.AddRange(Directory.EnumerateFiles(basePath, "*.pdf", SearchOption.TopDirectoryOnly)
                        .Where(path =>
                            Path.GetFileName(path).IndexOf("LAT", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            Path.GetFileName(path).IndexOf("HTU", StringComparison.OrdinalIgnoreCase) >= 0));

                // Evidence-backed installation candidate: the user-identified
                // DSG directory contains HTU_KSS.pdf. Its contents and exact
                // original launch logic remain unresolved.
                const string installedHelp = @"C:\Ketcausoft\DSG\HTU_KSS.pdf";
                if (File.Exists(installedHelp)) candidates.Add(installedHelp);
                helpMatches = candidates.Distinct(StringComparer.OrdinalIgnoreCase).Take(2).ToArray();
            }
            catch (IOException) { helpMatches = new string[0]; }
            catch (UnauthorizedAccessException) { helpMatches = new string[0]; }
            catch (ArgumentException) { helpMatches = new string[0]; }
            if (helpMatches.Length != 1)
            {
                Pending(helpMatches.Length == 0
                    ? "Không tìm thấy tệp hướng dẫn LAT cạnh ứng dụng; tên tệp gốc vẫn chưa giải mã"
                    : "Có nhiều tệp hướng dẫn LAT cạnh ứng dụng; tên tệp gốc vẫn chưa giải mã");
                return;
            }
            try
            {
                Process.Start(new ProcessStartInfo { FileName = helpMatches[0], UseShellExecute = true });
            }
            catch (System.ComponentModel.Win32Exception)
            {
                Pending("Không mở được tệp hướng dẫn LAT");
            }
            catch (InvalidOperationException)
            {
                Pending("Không mở được tệp hướng dẫn LAT");
            }
            catch (IOException)
            {
                Pending("Không mở được tệp hướng dẫn LAT");
            }
            catch (UnauthorizedAccessException)
            {
                Pending("Không mở được tệp hướng dẫn LAT");
            }
        }

        // ASSUMPTION: same-hash DSG 0x0600162E proves an About-dialog route;
        // the license input/fields are unknown, so expose only a bounded
        // identity dialog and do not fabricate license data.
        private void mnuHELP_About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "HA_LAT\nTriển khai lanh tô\n\nThông tin license gốc chưa có evidence đủ để khôi phục.",
                "About HA_LAT",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void butDelete_Label_Click(object sender, RoutedEventArgs e) => DispatchTool("latxoatext1");

        private void butMod_B_Click(object sender, RoutedEventArgs e) => DispatchTool("latdoiberongb1");

        private void butMod_Ladd_Click(object sender, RoutedEventArgs e) => DispatchTool("latdoichieudailadd1");

        private void butMod_Anfa_Click(object sender, RoutedEventArgs e) => DispatchTool("latdoigocanfa1");

        private void butATK_Click(object sender, RoutedEventArgs e) => DispatchTool("HA_LAT_ATK1");

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (ReferenceEquals(sender, radLanhTo)) SelectType(LatElementType.Lintel);
            else if (ReferenceEquals(sender, radGiangTuong)) SelectType(LatElementType.WallTie);
            else if (ReferenceEquals(sender, radOV_Type1)) SelectType(LatElementType.CanopyType1);
            else if (ReferenceEquals(sender, radOV_Type2)) SelectType(LatElementType.CanopyType2);
        }

        private void LinkButton_Click(object sender, RoutedEventArgs e)
        {
            if (ReferenceEquals(sender, lblStirrup)) SelectStirrup();
            else if (ReferenceEquals(sender, lblOVang_Main)) SelectBar(lblOVang_Main);
            else if (ReferenceEquals(sender, lblOVang_Sub)) SelectBar(lblOVang_Sub);
        }

        internal static void ShowWindow()
        {
            if (hostWindow != null)
            {
                hostWindow.Activate();
                return;
            }
            var window = new LatMainWindow();
            current = window;
            // ASSUMPTION: AutoCAD modeless hosting connects the original WPF
            // Window layout; the protected original show method remains unknown.
            hostWindow = new Window
            {
                Title = "Triển khai Lanh Tô",
                Width = 320,
                Height = 780,
                Left = 25,
                Top = 175,
                WindowStartupLocation = WindowStartupLocation.Manual,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent,
                Content = window
            };
            hostWindow.Closed += (sender, args) =>
            {
                hostWindow = null;
                current = null;
            };
            AcApplication.ShowModelessWindow(hostWindow);
        }

        private void DispatchDrawMode()
        {
            PendingDrawInput = new DrawInput
            {
                ElementType = selectedType,
                Width = txtB.Text,
                ParameterT = txtT.Text,
                L1 = txtL1.Text,
                BeamLength = txtLDam.Text,
                PlanScale = txtPlan_DScale.Text,
                PolylineWidth = txtPLWidth.Text,
                SupportLength = txtLk.Text,
                Stirrup = lblStirrup.Content,
                CanopyMain = lblOVang_Main.Content,
                CanopySecondary = lblOVang_Sub.Content,
                ShowSupport = chkDoanKeLenTuong.IsChecked,
                ShowCount = chkHienThiSoLuong.IsChecked,
                BlockStyle = chkIsBlockStyle.IsChecked
            };
            // User-selected legacy block/line modes were removed from the UI;
            // the remaining source route is the two-point draw command.
            DispatchTool("HA_LAT_DRAW1");
        }

        private static void DispatchTool(string command)
        {
            var document = AcApplication.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            using (document.LockDocument())
            {
                Autodesk.AutoCAD.Internal.Utils.SetFocusToDwgView();
                document.SendStringToExecute(command + " ", true, false, false);
            }
        }

        private void LoadOriginalDisplayValues()
        {
            try
            {
                if (!LatXData.TryReadConfig(out string data, out string path))
                    throw new FileNotFoundException("Không tìm thấy Work_Log_v2.txt.");
                configPath = path;
                var fields = data.Trim().Split('$');
                if (fields.Length != 19) throw new FormatException("Cấu hình gốc không đủ 19 trường.");
                var stirrup = FormatBarLabel(fields[13]);
                var canopyMain = FormatBarLabel(fields[14]);
                var canopySecondary = FormatBarLabel(fields[15]);
                var showSupport = bool.Parse(fields[7]);
                var showCount = bool.Parse(fields[16]);
                var showBlock = bool.Parse(fields[18]);
                txtB.Text = fields[1];
                txtL1.Text = fields[2];
                txtT.Text = fields[3];
                txtLDam.Text = fields[4];
                txtPLWidth.Text = fields[5];
                txtLk.Text = fields[6];
                txtPlan_DScale.Text = fields[10];
                chkDoanKeLenTuong.IsChecked = showSupport;
                chkHienThiSoLuong.IsChecked = showCount;
                chkIsBlockStyle.IsChecked = showBlock;
                lblStirrup.Content = stirrup;
                lblOVang_Main.Content = canopyMain;
                lblOVang_Sub.Content = canopySecondary;
            }
            catch (Exception ex)
            {
                AcApplication.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nHA_LAT: Không đọc được thông số gốc: " + ex.Message);
            }
        }

        private static string FormatBarLabel(string value)
        {
            var parts = value.Split('#');
            if (parts.Length != 3) throw new FormatException("Thông số cốt thép gốc không hợp lệ.");
            return "D" + parts[1] + "a" + parts[0];
        }

        // Original 06001636: WPF_Get_Select_Bar(default) then Set_from_ShowText.
        private void SelectStirrup()
        {
            SelectBar(lblStirrup);
        }

        private static void SelectBar(Button target)
        {
            if (target == null || !TryParseBarLabel(target.Content as string, out var current)) return;
            var selected = ShowBarSelector(current);
            if (selected.HasValue) target.Content = FormatBarLabel(selected.Value);
        }

        private static bool TryParseBarLabel(string text, out BarSelection value)
        {
            value = default(BarSelection);
            if (string.IsNullOrWhiteSpace(text)) return false;
            string normalized = text.Trim().ToUpperInvariant();
            int d = normalized.IndexOf('D');
            int a = normalized.IndexOf('A', d + 1);
            if (d < 0) return false;
            if (a >= 0)
            {
                if (!int.TryParse(normalized.Substring(d + 1, a - d - 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int fi) ||
                    !int.TryParse(normalized.Substring(a + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int spacing)) return false;
                value = new BarSelection { Fi = fi, A = spacing };
                return fi > 0 && spacing > 0;
            }
            if (!int.TryParse(normalized.Substring(0, d), NumberStyles.Integer, CultureInfo.InvariantCulture, out int count) ||
                !int.TryParse(normalized.Substring(d + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out int countFi)) return false;
            value = new BarSelection { N = count, Fi = countFi, A = 0 };
            return count > 0 && countFi > 0;
        }

        private static string FormatBarLabel(BarSelection value)
        {
            return value.A > 0
                ? "D" + value.Fi.ToString(CultureInfo.InvariantCulture) + "a" + value.A.ToString(CultureInfo.InvariantCulture)
                : value.N.ToString(CultureInfo.InvariantCulture) + "D" + value.Fi.ToString(CultureInfo.InvariantCulture);
        }

        private static string SerializeBarLabel(string text)
        {
            if (!TryParseBarLabel(text, out BarSelection value)) return text ?? string.Empty;
            return value.A > 0
                ? value.A.ToString(CultureInfo.InvariantCulture) + "#" + value.Fi.ToString(CultureInfo.InvariantCulture) + "#0"
                : value.N.ToString(CultureInfo.InvariantCulture) + "#" + value.Fi.ToString(CultureInfo.InvariantCulture) + "#0";
        }

        private static BarSelection? ShowBarSelector(BarSelection defaultValue)
        {
            var diameters = ReadBarDiameters();
            var dialog = new Window
            {
                Title = "Chọn cốt thép",
                Width = 240,
                Height = 235,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = Brushes.Transparent
            };
            var root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
            root.RowDefinitions.Add(new RowDefinition());
            root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
            var frame = new Border { Margin = new Thickness(5), Background = Brushes.White,
                BorderBrush = (Brush)current.FindResource("KCS_DarkPrimaryColor"),
                BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5),
                Effect = (System.Windows.Media.Effects.Effect)current.FindResource("KCS_DropShadow"), Child = root };
            var header = new Border { Background = (Brush)current.FindResource("KCS_DarkPrimaryColor"),
                CornerRadius = new CornerRadius(3, 3, 0, 0) };
            var headerGrid = new Grid();
            var title = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            title.Children.Add(new Image { Height = 18, Margin = new Thickness(10, 0, 0, 0),
                Source = new BitmapImage(new Uri("pack://application:,,,/HA_LAT;component/Original/Images/favicon.ico", UriKind.Absolute)) });
            title.Children.Add(new TextBlock { Text = "Chọn cốt thép", Margin = new Thickness(10, 1, 0, 0), Foreground = Brushes.White });
            headerGrid.Children.Add(title);
            var close = new Button { Width = 20, Height = 20, Margin = new Thickness(0, 0, 5, 0),
                HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center,
                IsCancel = true, Style = (Style)current.FindResource("KCS_CloseButton") };
            headerGrid.Children.Add(close);
            header.Child = headerGrid;
            header.MouseLeftButtonDown += (s, e) => { if (e.ButtonState == MouseButtonState.Pressed) dialog.DragMove(); };
            root.Children.Add(header);
            var body = new Border { Padding = new Thickness(10) };
            Grid.SetRow(body, 1);
            var bodyPanel = new StackPanel();
            var group = new GroupBox();
            var fields = new StackPanel { Margin = new Thickness(10, 20, 5, 15) };
            var fiRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 4) };
            fiRow.Children.Add(new TextBlock { Text = "Đường kính", Width = 74, VerticalAlignment = VerticalAlignment.Center });
            var fiBox = new ComboBox { Width = 108, Height = 25, Background = Brushes.White, ItemsSource = diameters };
            fiBox.SelectedItem = diameters.Contains(defaultValue.Fi) ? defaultValue.Fi : diameters[0];
            fiRow.Children.Add(fiBox);
            fields.Children.Add(fiRow);
            bool useCount = defaultValue.A == 0;
            var valueRow = new StackPanel { Orientation = Orientation.Horizontal };
            valueRow.Children.Add(new TextBlock { Text = useCount ? "Số lượng" : "Khoảng cách", Width = 74, VerticalAlignment = VerticalAlignment.Center });
            var valueBox = new TextBox { Width = 108, Height = 25, Text = (useCount ? defaultValue.N : defaultValue.A).ToString(CultureInfo.InvariantCulture) };
            valueRow.Children.Add(valueBox);
            fields.Children.Add(valueRow);
            group.Content = fields;
            bodyPanel.Children.Add(group);
            body.Child = bodyPanel;
            root.Children.Add(body);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetRow(buttons, 2);
            var done = new Button { Content = "Hoàn thành", IsDefault = true, Width = 80, Height = 36, Padding = new Thickness(5), Style = (Style)current.FindResource("KCS_SuccessButton") };
            var cancel = new Button { Content = "Hủy bỏ", IsCancel = true, Width = 60, Height = 36, Padding = new Thickness(5), Margin = new Thickness(2, 0, 0, 0), Style = (Style)current.FindResource("KCS_DangerButton") };
            buttons.Children.Add(done);
            buttons.Children.Add(cancel);
            root.Children.Add(buttons);
            BarSelection? result = null;
            done.Click += (s, e) =>
            {
                if (fiBox.SelectedItem == null || !int.TryParse(valueBox.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int spacing) || spacing <= 0)
                {
                    MessageBox.Show("Cần nhập số tự nhiên > 0", "Chọn cốt thép", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                result = new BarSelection
                {
                    N = useCount ? spacing : 0,
                    Fi = Convert.ToInt32(fiBox.SelectedItem, CultureInfo.InvariantCulture),
                    A = useCount ? 0 : spacing
                };
                dialog.DialogResult = true;
            };
            dialog.Content = frame;
            dialog.ShowDialog();
            return result;
        }

        internal static List<int> ReadBarDiameters()
        {
            string assemblyDirectory = Path.GetDirectoryName(typeof(LatMainWindow).Assembly.Location) ?? string.Empty;
            string[] paths =
            {
                // Legacy source path retained as evidence-backed fallback.
                @"C:\Ketcausoft\Com\KCS Config v2023.txt",
                Path.Combine(assemblyDirectory, "HA_Config.txt"),
                @"C:\HA_TOOL\HA_CONFIG\HA_Config.txt",
                @"D:\HA_TOOLS\Resources\HA_CONFIG\HA_CONFIG.txt",
                @"D:\HA_TOOLS\HA_CTK_lisp\bin\Release\net48\HA_Config.txt"
            };
            foreach (string path in paths)
            {
                try
                {
                    if (!File.Exists(path)) continue;
                    var match = Regex.Match(File.ReadAllText(path), @"\{SYS_KCS_CONFIG_Fi_Array:([^{}]*)\}");
                    if (!match.Success) continue;
                    var values = new List<int>();
                    foreach (string item in match.Groups[1].Value.Split(','))
                        if (int.TryParse(item.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int fi) && fi > 0) values.Add(fi);
                    if (values.Count > 0) return values;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return new List<int> { 6, 8, 10, 12, 14, 16, 18, 20, 22, 25, 28, 32 };
        }

        private struct BarSelection
        {
            internal int N;
            internal int Fi;
            internal int A;
        }

        private void ShowDefaults()
        {
            try
            {
                if (!LatXData.TryReadConfig(out string data, out string path))
                    throw new FileNotFoundException("Không tìm thấy Work_Log_v2.txt.");
                var dialog = new LatDefaultsWindow(data, path);
                AcApplication.ShowModalWindow(dialog);
            }
            catch (Exception ex)
            {
                AcApplication.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nHA_LAT: Không đọc được cấu hình gốc: " + ex.Message);
            }
        }

        private void SelectType(LatElementType type)
        {
            selectedType = type;
            bool wall = type == LatElementType.WallTie;
            bool canopy = type == LatElementType.CanopyType1 || type == LatElementType.CanopyType2;
            lblPara1.Text = wall ? "Anfa (Độ)" : "T (mm)";
            txtT.Visibility = wall || canopy ? Visibility.Visible : Visibility.Hidden;
            txtL1.Visibility = canopy ? Visibility.Visible : Visibility.Hidden;
            txtLDam.Visibility = canopy ? Visibility.Visible : Visibility.Hidden;
            picModel.Visibility = wall || canopy ? Visibility.Visible : Visibility.Hidden;
            string file = wall ? "giang_tuong.png" : type == LatElementType.CanopyType1 ? "type_ov_1.png" : type == LatElementType.CanopyType2 ? "type_ov_2.png" : null;
            picModel.Source = file == null ? null : new BitmapImage(new Uri("pack://application:,,,/HA_LAT;component/Original/Images/" + file, UriKind.Absolute));
        }

        private static string TypeName(LatElementType type)
        {
            switch (type)
            {
                case LatElementType.Lintel: return "lanh tô";
                case LatElementType.WallTie: return "giằng tường";
                case LatElementType.CanopyType1: return "ô văng loại 1";
                case LatElementType.CanopyType2: return "ô văng loại 2";
                default: throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        internal static void Pending(string feature)
        {
            AcApplication.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nHA_LAT: " + feature + ".");
        }
    }
}
