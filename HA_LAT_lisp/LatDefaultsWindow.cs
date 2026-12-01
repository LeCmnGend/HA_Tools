using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace HA_LAT
{
    internal partial class LatDefaultsWindow : Window
    {
        public ObservableCollection<HeightRow> ListH { get; } = new ObservableCollection<HeightRow>();
        public ObservableCollection<WidthRow> ListB { get; } = new ObservableCollection<WidthRow>();

        internal LatDefaultsWindow(string data)
        {
            string[] fields = data.Trim().Split('$');
            if (fields.Length < 13) throw new FormatException("Cấu hình gốc không đủ trường.");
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
            // DSG vConfig.DGV_BeginningEdit protects the first threshold in each table.
            dgvH.BeginningEdit += (sender, e) =>
            {
                if (e.Row.GetIndex() == 0 && e.Column.DisplayIndex == 1) e.Cancel = true;
            };
            dgvB.BeginningEdit += (sender, e) =>
            {
                if (e.Row.GetIndex() == 0) e.Cancel = true;
            };
            btnAddH.Click += (sender, e) =>
            {
                var last = ListH.Last();
                ListH.Add(new HeightRow { ID = checked(last.ID + 1), L = last.L, H = last.H, Fi = last.Fi });
            };
            btnAddB.Click += (sender, e) =>
            {
                var last = ListB.Last();
                ListB.Add(new WidthRow { ID = checked(last.ID + 1), B = last.B, SL = last.SL });
            };
            btnRemoveH.Click += (sender, e) =>
            {
                // DSG RemoveDgvHRow filters ID > 1 and renumbers following rows.
                if (dgvH.SelectedItems.Count != 1 || !(dgvH.SelectedItem is HeightRow row) || row.ID <= 1) return;
                int previousIndex = ListH.IndexOf(row) - 1;
                int removedId = row.ID;
                ListH.Remove(row);
                foreach (var item in ListH.Where(item => item.ID > removedId)) item.ID--;
                dgvH.Items.Refresh();
                dgvH.SelectedIndex = previousIndex;
            };
            btnRemoveB.Click += (sender, e) =>
            {
                // The corresponding B-table flow uses the same ID filter.
                if (dgvB.SelectedItems.Count != 1 || !(dgvB.SelectedItem is WidthRow row) || row.ID <= 1) return;
                int previousIndex = ListB.IndexOf(row) - 1;
                int removedId = row.ID;
                ListB.Remove(row);
                foreach (var item in ListB.Where(item => item.ID > removedId)) item.ID--;
                dgvB.Items.Refresh();
                dgvB.SelectedIndex = previousIndex;
            };
            btnDone.IsEnabled = false;
            btnCancel.Click += (sender, e) => Close();
            borMain.MouseLeftButtonDown += (sender, e) =>
            {
                if (e.GetPosition(borMain).Y <= 26 && e.ButtonState == MouseButtonState.Pressed) DragMove();
            };
        }

        public sealed class HeightRow { public int ID { get; set; } public string L { get; set; } public string H { get; set; } public string Fi { get; set; } }
        public sealed class WidthRow { public int ID { get; set; } public string B { get; set; } public string SL { get; set; } }
    }
}
