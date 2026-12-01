using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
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
            lblStirrup.Click += (s, e) => Pending("Cốt đai lanh tô và dầm ô văng");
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
            if (radDrawMode_Block.IsChecked == true)
                DispatchTool("KCS_VeLanhToEx21");
            else if (radDrawMode_Line.IsChecked == true)
                DispatchTool("KCS_VeLanhToEx31");
            else if (radDrawMode_2Points.IsChecked == true)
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
