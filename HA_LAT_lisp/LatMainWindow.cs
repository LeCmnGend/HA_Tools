using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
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

    internal partial class LatMainWindow : Window
    {
        // Snapshot of the controls used by DSG frmMain.Get_Data; conversion and validation remain pending.
        internal sealed class DrawInput
        {
            internal LatElementType ElementType;
            internal string Width, ParameterT, L1, BeamLength, PlanScale, PolylineWidth, SupportLength;
            internal object Stirrup, CanopyMain, CanopySecondary;
            internal bool? ShowSupport, ShowCount, BlockStyle;
        }

        internal static DrawInput PendingDrawInput { get; private set; }
        private static LatMainWindow current;
        private LatElementType selectedType = LatElementType.Lintel;

        private LatMainWindow()
        {
            InitializeComponent();
            radLanhTo.Checked += (s, e) => SelectType(LatElementType.Lintel);
            radGiangTuong.Checked += (s, e) => SelectType(LatElementType.WallTie);
            radOV_Type1.Checked += (s, e) => SelectType(LatElementType.CanopyType1);
            radOV_Type2.Checked += (s, e) => SelectType(LatElementType.CanopyType2);
            menuDefaults.Click += (s, e) => ShowDefaults();
            lblStirrup.Click += (s, e) => SelectStirrup();
            lblOVang_Main.Click += (s, e) => Pending("Cốt thép chính bản ô văng");
            lblOVang_Sub.Click += (s, e) => Pending("Cốt thép cấu tạo bản ô văng");
            btnDeleteText.Click += (s, e) => DispatchTool("latxoatext1");
            btnWidth.Click += (s, e) => DispatchTool("latdoiberongb1");
            btnSupport.Click += (s, e) => DispatchTool("latdoichieudailadd1");
            btnAngle.Click += (s, e) => DispatchTool("latdoigocanfa1");
            btnSchedule.Click += (s, e) => DispatchTool("HA_LAT_ATK1");
            btnDraw.Click += (s, e) => DispatchDrawMode();
            btnClose.Click += (s, e) => Close();
            btnCancel.Click += (s, e) => Close();
            borMain.MouseLeftButtonDown += (s, e) =>
            {
                if (e.GetPosition(borMain).Y <= 26 && e.ButtonState == MouseButtonState.Pressed)
                    DragMove();
            };
            SelectType(LatElementType.Lintel);
            LoadOriginalDisplayValues();
        }

        internal static void ShowWindow()
        {
            if (current != null)
            {
                if (!current.IsVisible) current.Show();
                current.WindowState = WindowState.Normal;
                current.Activate();
                return;
            }
            var window = new LatMainWindow();
            current = window;
            window.Closed += (s, e) => current = null;
            try { AcApplication.ShowModelessWindow(window); }
            catch { current = null; throw; }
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
            // User decision: only the original two-point drawing mode remains.
            DispatchTool("KCS_VeLanhToEx1");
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
            const string path = @"C:\Ketcausoft\Config\KCS LAT\Work_Log_v2.txt";
            try
            {
                var fields = File.ReadAllText(path).Trim().Split('$');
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
            if (!TryParseBarLabel(lblStirrup.Content as string, out var current)) return;
            var selected = ShowBarSelector(current);
            if (selected.HasValue) lblStirrup.Content = FormatBarLabel(selected.Value);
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

        private static BarSelection? ShowBarSelector(BarSelection defaultValue)
        {
            var diameters = ReadBarDiameters();
            var dialog = new Window
            {
                Title = "Chọn cốt thép",
                Width = 240,
                SizeToContent = SizeToContent.Height,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                Background = Brushes.White
            };
            var root = new StackPanel { Margin = new Thickness(12) };
            var fiRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
            fiRow.Children.Add(new TextBlock { Text = "Đường kính", Width = 90, VerticalAlignment = VerticalAlignment.Center });
            var fiBox = new ComboBox { Width = 110, ItemsSource = diameters };
            fiBox.SelectedItem = diameters.Contains(defaultValue.Fi) ? defaultValue.Fi : diameters[0];
            fiRow.Children.Add(fiBox);
            root.Children.Add(fiRow);
            bool useCount = defaultValue.A == 0;
            var valueRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 10) };
            valueRow.Children.Add(new TextBlock { Text = useCount ? "Số lượng" : "Khoảng rải", Width = 90, VerticalAlignment = VerticalAlignment.Center });
            var valueBox = new TextBox { Width = 110, Text = (useCount ? defaultValue.N : defaultValue.A).ToString(CultureInfo.InvariantCulture) };
            valueRow.Children.Add(valueBox);
            root.Children.Add(valueRow);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            var done = new Button { Content = "Hoàn thành", IsDefault = true, Width = 90, Margin = new Thickness(0, 0, 4, 0) };
            var cancel = new Button { Content = "Hủy bỏ", IsCancel = true, Width = 70 };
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
            dialog.Content = root;
            dialog.ShowDialog();
            return result;
        }

        private static List<int> ReadBarDiameters()
        {
            string[] paths = { @"C:\Ketcausoft\Com\KCS Config v2023.txt", @"C:\HA_TOOL\HA_CONFIG\HA_Config.txt" };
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
            const string originalSettings = @"C:\Ketcausoft\Config\KCS LAT\Work_Log_v2.txt";
            try
            {
                var dialog = new LatDefaultsWindow(File.ReadAllText(originalSettings));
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

        private static void Pending(string feature)
        {
            AcApplication.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nHA_LAT: " + feature + " - chưa triển khai.");
        }
    }
}
