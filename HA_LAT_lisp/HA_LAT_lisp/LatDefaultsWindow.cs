using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HA_LAT
{
    internal partial class LatDefaultsWindow : Window
    {
        public ObservableCollection<HeightRow> ListH { get; } = new ObservableCollection<HeightRow>();
        public ObservableCollection<WidthRow> ListB { get; } = new ObservableCollection<WidthRow>();
        private readonly string configPath;
        private readonly string[] originalFields;

        internal LatDefaultsWindow(string data, string path)
        {
            string[] fields = data.Trim().Split('$');
            if (fields.Length < 13) throw new FormatException("Cấu hình gốc không đủ trường.");
            originalFields = fields;
            configPath = path;
            int id = 0;
            foreach (string row in fields[12].Split('^'))
            {
                string[] values = row.Split('#');
                if (values.Length != 3) throw new FormatException("Bảng chiều cao gốc không hợp lệ.");
                ListH.Add(new HeightRow { ID = ++id, L = values[0], H = values[1], Fi = values[2] });
            }
            id = 0;
            foreach (string row in fields[11].Split('^'))
            {
                string[] values = row.Split('#');
                if (values.Length != 2) throw new FormatException("Bảng số lượng thép gốc không hợp lệ.");
                ListB.Add(new WidthRow { ID = ++id, B = values[0], SL = values[1] });
            }
            InitializeComponent();
            DataContext = this;
            Loaded += vConfig_Loaded;
            dgvH.PreviewKeyDown += dgvH_PreviewKeyDown;
            dgvB.PreviewKeyDown += dgvB_PreviewKeyDown;
            btnAddH.Click += btnAddDgvH_Click;
            btnRemoveH.Click += btnRemoveDgvH_Click;
            btnAddB.Click += btnAddDgvB_Click;
            btnRemoveB.Click += btnRemoveDgvB_Click;
            btnDone.IsEnabled = true;
            btnCancel.Click += (sender, e) => Close();
            btnDone.Click += btnOK_Click;
            borMain.MouseLeftButtonDown += Border_MouseDown;
        }

        // ASSUMPTION: the locked original Loaded route refreshes the two
        // threshold tables after binding. Constructor parsing remains the
        // authoritative source for values; this only refreshes the view.
        private void vConfig_Loaded(object sender, RoutedEventArgs e)
        {
            dgvH.Items.Refresh();
            dgvB.Items.Refresh();
        }

        // ASSUMPTION: Enter commits and Escape cancels the active cell edit;
        // this is the bounded WPF editing route for the otherwise locked hook.
        private void dgvH_PreviewKeyDown(object sender, KeyEventArgs e) => HandleGridEditKey(sender, e);

        private void dgvB_PreviewKeyDown(object sender, KeyEventArgs e) => HandleGridEditKey(sender, e);

        private static void HandleGridEditKey(object sender, KeyEventArgs e)
        {
            if (!(sender is DataGrid grid)) return;
            if (e.Key == Key.Enter)
            {
                grid.CommitEdit(DataGridEditingUnit.Cell, true);
                grid.CommitEdit(DataGridEditingUnit.Row, true);
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                grid.CancelEdit();
                e.Handled = true;
            }
        }

        private void btnAddDgvH_Click(object sender, RoutedEventArgs e)
        {
            // Bounded validation: an empty table must not reach Last() and
            // crash. The original add-handler body is unresolved, so keep the
            // current table contract and fail closed until a row exists.
            if (ListH.Count == 0)
            {
                LatMainWindow.Pending("Không thể thêm dòng H khi bảng đang rỗng");
                return;
            }
            var last = ListH.Last();
            ListH.Add(new HeightRow { ID = checked(last.ID + 1), L = last.L, H = last.H, Fi = last.Fi });
        }

        private void btnRemoveDgvH_Click(object sender, RoutedEventArgs e)
        {
            // DSG RemoveDgvHRow filters ID > 1 and renumbers following rows.
            if (dgvH.SelectedItems.Count != 1 || !(dgvH.SelectedItem is HeightRow row) || row.ID <= 1) return;
            int previousIndex = ListH.IndexOf(row) - 1;
            int removedId = row.ID;
            ListH.Remove(row);
            foreach (var item in ListH.Where(item => item.ID > removedId)) item.ID--;
            dgvH.Items.Refresh();
            dgvH.SelectedIndex = previousIndex;
        }

        private void btnAddDgvB_Click(object sender, RoutedEventArgs e)
        {
            // Bounded validation: an empty table must not reach Last() and
            // crash. The original add-handler body is unresolved, so keep the
            // current table contract and fail closed until a row exists.
            if (ListB.Count == 0)
            {
                LatMainWindow.Pending("Không thể thêm dòng B khi bảng đang rỗng");
                return;
            }
            var last = ListB.Last();
            ListB.Add(new WidthRow { ID = checked(last.ID + 1), B = last.B, SL = last.SL });
        }

        private void btnRemoveDgvB_Click(object sender, RoutedEventArgs e)
        {
            // The corresponding B-table flow uses the same ID filter.
            if (dgvB.SelectedItems.Count != 1 || !(dgvB.SelectedItem is WidthRow row) || row.ID <= 1) return;
            int previousIndex = ListB.IndexOf(row) - 1;
            int removedId = row.ID;
            ListB.Remove(row);
            foreach (var item in ListB.Where(item => item.ID > removedId)) item.ID--;
            dgvB.Items.Refresh();
            dgvB.SelectedIndex = previousIndex;
        }

        private void btnOK_Click(object sender, RoutedEventArgs e)
        {
            if (ListH.Count == 0 || ListB.Count == 0)
            {
                LatMainWindow.Pending("Bảng mặc định không được rỗng");
                return;
            }
            if (!TryValidateTables(out string validationError))
            {
                LatMainWindow.Pending(validationError);
                return;
            }
            string[] fields = (string[])originalFields.Clone();
            fields[11] = string.Join("^", ListB.Select(x => x.B + "#" + x.SL));
            fields[12] = string.Join("^", ListH.Select(x => x.L + "#" + x.H + "#" + x.Fi));
            if (!LatXData.TryWriteConfig(string.Join("$", fields), configPath))
            {
                LatMainWindow.Pending("Không ghi được cấu hình mặc định");
                return;
            }
            Close();
        }

        private bool TryValidateTables(out string error)
        {
            error = null;
            int previousB = int.MinValue;
            foreach (WidthRow row in ListB)
            {
                int b;
                int quantity;
                if (!int.TryParse(row.B, NumberStyles.Integer, CultureInfo.InvariantCulture, out b) ||
                    !int.TryParse(row.SL, NumberStyles.Integer, CultureInfo.InvariantCulture, out quantity) ||
                    b <= 0 || quantity <= 0 || b <= previousB)
                {
                    error = "Bảng B phải có B và số lượng là số nguyên dương, B tăng dần";
                    return false;
                }
                previousB = b;
            }

            int previousL = int.MinValue;
            foreach (HeightRow row in ListH)
            {
                int length;
                int height;
                int diameter;
                if (!int.TryParse(row.L, NumberStyles.Integer, CultureInfo.InvariantCulture, out length) ||
                    !int.TryParse(row.H, NumberStyles.Integer, CultureInfo.InvariantCulture, out height) ||
                    !int.TryParse(row.Fi, NumberStyles.Integer, CultureInfo.InvariantCulture, out diameter) ||
                    length <= 0 || height <= 0 ||
                    diameter <= 0 || length <= previousL)
                {
                    error = "Bảng H phải có L, H, Fi là số nguyên dương, L tăng dần";
                    return false;
                }
                previousL = length;
            }
            return true;
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.GetPosition(borMain).Y <= 26 && e.ButtonState == MouseButtonState.Pressed) DragMove();
        }

        public sealed class HeightRow { public int ID { get; set; } public string L { get; set; } public string H { get; set; } public string Fi { get; set; } }
        public sealed class WidthRow { public int ID { get; set; } public string B { get; set; } public string SL { get; set; } }
    }
}
