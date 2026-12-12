using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Autodesk.AutoCAD.DatabaseServices;
using AcApplication = Autodesk.AutoCAD.ApplicationServices.Application;

namespace HA_LAT
{
    // Static UI reconstruction of KCS_LAT.vEditorEx_LanhTo.
    // Current-port numeric fields round-trip through the existing HOANGVAN
    // XData writer; exact original field semantics remain evidence-limited.
    // The original label helper is a DSG stub; the display uses the list editor's
    // source-derived fallback and does not write it back as original XData.
    internal partial class LatEditorExWindow : Window
    {
        private static LatEditorExWindow current;
        private readonly LatEditorListWindow.EditorRow row;

        private LatEditorExWindow(LatEditorListWindow.EditorRow editorRow)
        {
            row = editorRow;
            InitializeComponent();
            LoadRecordValues();
            btnClose.Click += (s, e) => Close();
            btnCancel.Click += (s, e) => Close();
            btnDone.Click += btnOK_Click;
            cboSecType.PreviewMouseWheel += cbx_PreviewMouseWheel;
            cboFi.PreviewMouseWheel += cbx_PreviewMouseWheel;
            txtL.TextChanged += txtL_TextChanged;
            txtLadd.TextChanged += txtLadd_TextChanged;
            borMain.MouseLeftButtonDown += Border_MouseDown;
        }

        // Original event names recovered from KCS_LAT.vEditorEx_LanhTo.
        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.GetPosition(borMain).Y <= 26 && e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (row == null)
            {
                Pending("Hiệu chỉnh cấu kiện: chưa có bản ghi XData");
                return;
            }

            if (!TryReadPositive(txtL.Text, out int length) ||
                !TryReadNonNegative(txtLadd.Text, out int support) ||
                !TryReadPositive(txtH.Text, out int height) ||
                !TryReadPositive(txtBarNum.Text, out int barCount) ||
                !TryReadPositive(cboSecType.SelectedItem as string, out int sectionType) ||
                !TryReadPositive(cboFi.SelectedItem as string, out int barDiameter))
            {
                Pending("Hiệu chỉnh cấu kiện: trường số không hợp lệ");
                return;
            }

            var document = AcApplication.DocumentManager.MdiActiveDocument;
            if (document == null || row.ObjectId.IsNull)
            {
                Pending("Hiệu chỉnh cấu kiện: không có đối tượng CAD");
                return;
            }

            row.Record.ModifiedLength = length;
            row.Record.SupportLength = support;
            row.Record.ModifiedHeight = height;
            row.Record.SectionType = sectionType;
            row.Record.BarDiameter = barDiameter;
            row.Record.BarCount = barCount;
            using (document.LockDocument())
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                var entity = (Entity)transaction.GetObject(row.ObjectId, OpenMode.ForWrite);
                LatXData.WriteInTransaction(document.Database, transaction, entity, row.Record.Serialize());
                transaction.Commit();
            }
            Close();
        }

        private void LoadRecordValues()
        {
            if (row == null) return;
            var record = row.Record;
            txtL.Text = record.ModifiedLength.ToString(CultureInfo.InvariantCulture);
            txtLadd.Text = record.SupportLength.ToString(CultureInfo.InvariantCulture);
            txtH.Text = record.ModifiedHeight.ToString(CultureInfo.InvariantCulture);
            txtBarNum.Text = record.BarCount.ToString(CultureInfo.InvariantCulture);
            txtLabel.Text = row.Label;
            txtLabel.IsEnabled = false;
            chkGopCKCungChieuDai.IsEnabled = false;
            cboSecType.Items.Clear();
            cboSecType.Items.Add("1");
            cboSecType.Items.Add("2");
            cboSecType.Items.Add("3");
            string section = record.SectionType.ToString(CultureInfo.InvariantCulture);
            if (!cboSecType.Items.Contains(section)) cboSecType.Items.Add(section);
            cboSecType.SelectedItem = section;
            cboFi.Items.Clear();
            foreach (int diameter in LatMainWindow.ReadBarDiameters())
                cboFi.Items.Add(diameter.ToString(CultureInfo.InvariantCulture));
            string barDiameter = record.BarDiameter.ToString(CultureInfo.InvariantCulture);
            if (!cboFi.Items.Contains(barDiameter)) cboFi.Items.Add(barDiameter);
            cboFi.SelectedItem = barDiameter;
        }

        private static bool TryReadPositive(string text, out int value)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value > 0;
        }

        private static bool TryReadNonNegative(string text, out int value)
        {
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value >= 0;
        }

        private void cbx_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            // ASSUMPTION: standard bounded selector behavior; original wheel
            // handler body is unavailable, so only the selected item changes.
            var combo = sender as ComboBox;
            if (combo == null || combo.Items.Count == 0) return;
            int next = combo.SelectedIndex + (e.Delta > 0 ? -1 : 1);
            if (next < 0) next = 0;
            if (next >= combo.Items.Count) next = combo.Items.Count - 1;
            combo.SelectedIndex = next;
            e.Handled = true;
        }

        private void txtLadd_TextChanged(object sender, TextChangedEventArgs e)
        {
            // ASSUMPTION: bounded editor feedback; save-time validation remains
            // authoritative and exact original visual styling is unresolved.
            UpdateNumericHint(txtLadd, false);
        }

        private void txtL_TextChanged(object sender, TextChangedEventArgs e)
        {
            // ASSUMPTION: bounded editor feedback; save-time validation remains
            // authoritative and exact original visual styling is unresolved.
            UpdateNumericHint(txtL, true);
        }

        private static void UpdateNumericHint(TextBox box, bool positive)
        {
            if (box == null) return;
            if (!int.TryParse(box.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ||
                (positive ? value <= 0 : value < 0))
                box.ToolTip = positive ? "Nhập số nguyên > 0" : "Nhập số nguyên không âm";
            else
                box.ToolTip = null;
        }

        internal static void ShowWindow(LatEditorListWindow.EditorRow editorRow)
        {
            if (current != null)
            {
                if (!current.IsVisible) current.Show();
                current.Activate();
                return;
            }

            var window = new LatEditorExWindow(editorRow);
            current = window;
            window.Closed += (s, e) => current = null;
            try { AcApplication.ShowModalWindow(window); }
            catch { current = null; throw; }
        }

        private static void Pending(string message)
        {
            AcApplication.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nHA_LAT: " + message + ".");
        }
    }
}
