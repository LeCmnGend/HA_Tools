using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Autodesk.AutoCAD.DatabaseServices;
using AcApplication = Autodesk.AutoCAD.ApplicationServices.Application;

namespace HA_LAT
{
    // Static UI reconstruction of KCS_LAT.vEditor.
    // The current-port HOANGVAN parser populates the grid. The original label
    // helper is a DSG stub, so the UI uses a deterministic source-derived
    // display label.
    internal partial class LatEditorListWindow : Window
    {
        private static LatEditorListWindow current;
        internal sealed class EditorRow
        {
            internal ObjectId ObjectId { get; private set; }
            internal LatXData.CompleteRecord Record { get; private set; }
            public int ID { get; private set; }
            internal bool NameByLength { get; set; }
            public string Type { get { return Record.TypeId.ToString(CultureInfo.InvariantCulture); } }
            public string Label
            {
                get
                {
                    // ASSUMPTION: display-only fallback; it is not written as
                    // the original WGet_Label result or treated as parity.
                    return NameByLength
                        ? "LAT-L" + Record.ModifiedLength.ToString(CultureInfo.InvariantCulture) +
                          "-T" + Record.TypeId.ToString(CultureInfo.InvariantCulture) +
                          "-N" + ID.ToString(CultureInfo.InvariantCulture)
                        : "LAT-N" + ID.ToString(CultureInfo.InvariantCulture);
                }
            }
            public string Modify_L { get { return Record.ModifiedLength.ToString(CultureInfo.InvariantCulture); } }
            public string Kichthuoc_Ladd { get { return Record.SupportLength.ToString(CultureInfo.InvariantCulture); } }
            public string Sectype { get { return Record.SectionType.ToString(CultureInfo.InvariantCulture); } }
            public string SecSize { get { return Record.ModifiedHeight.ToString(CultureInfo.InvariantCulture); } }
            public string BarInfo { get { return Record.BarDiameter.ToString(CultureInfo.InvariantCulture); } }
            public int Quantity { get { return Record.Quantity; } }

            internal EditorRow(int id, ObjectId objectId, LatXData.CompleteRecord record)
            {
                ID = id;
                ObjectId = objectId;
                Record = record;
            }
        }

        public IList<EditorRow> ListEditor { get; private set; }

        private LatEditorListWindow(IReadOnlyDictionary<ObjectId, LatXData.CompleteRecord> records)
        {
            InitializeComponent();
            ListEditor = new List<EditorRow>();
            if (records != null)
            {
                int index = 1;
                foreach (var item in records)
                {
                    var row = new EditorRow(index++, item.Key, item.Value) { NameByLength = true };
                    ListEditor.Add(row);
                }
            }
            DataContext = this;
            btnClose.Click += (s, e) => Close();
            btnCancel.Click += (s, e) => Close();
            btnDone.Click += btnOK_Click;
            dgvLstEle.MouseDoubleClick += dgvLstEle_MouseDoubleClick;
            radName_by_STT.Checked += RadioButton_Checked;
            radName_by_L.Checked += RadioButton_Checked;
            borMain.MouseLeftButtonDown += Border_MouseDown;
            if (LatXData.TryReadNameByLength(out bool byLength))
            {
                radName_by_L.IsChecked = byLength;
                radName_by_STT.IsChecked = !byLength;
                foreach (EditorRow row in ListEditor) row.NameByLength = byLength;
            }
        }

        // Original event names recovered from KCS_LAT.vEditor.
        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.GetPosition(borMain).Y <= 26 && e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnOK_Click(object sender, RoutedEventArgs e) => Close();

        private void dgvLstEle_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var row = dgvLstEle.SelectedItem as EditorRow;
            if (row == null)
            {
                Pending("Hiệu chỉnh dòng cấu kiện: chưa có dữ liệu XData hợp lệ");
                return;
            }
            LatEditorExWindow.ShowWindow(row);
            dgvLstEle.Items.Refresh();
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            bool byLength = radName_by_L.IsChecked == true;
            foreach (EditorRow row in ListEditor) row.NameByLength = byLength;
            LatXData.TryWriteNameByLength(byLength);
            dgvLstEle.Items.Refresh();
        }

        internal static void ShowWindow()
        {
            ShowWindow(LatCommands.PendingToolXData);
        }

        internal static void ShowWindow(IReadOnlyDictionary<ObjectId, LatXData.CompleteRecord> records)
        {
            if (current != null)
            {
                if (!current.IsVisible) current.Show();
                current.Activate();
                return;
            }

            var window = new LatEditorListWindow(records);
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
