using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.VisualBasic.CompilerServices;

namespace HA_CONFIG
{
    public partial class MainWindow : Window
    {
        private IDictionary<string, string> values;
        private Dictionary<TextBox, string> fields;
        public bool LoadFailed { get; private set; }
        public MainWindow()
        {
            InitializeComponent();
            fields = new Dictionary<TextBox, string>
            {
                { txtLamtron_TK, "SYS_KCS_CONFIG_THONGKE_Lamtron_TK" },
                { txtLamtron_THT, "SYS_KCS_CONFIG_THONGKE_Lamtron_THT" },
                { txtTHT_HaoHutThep, "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut" },
                { txtThongKe_Scale, "SYS_KCS_CONFIG_THONGKE_Scale" },
                { txtKyHieuThep_DuongKinh, "SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh" },
                { txtKyHieuThep_KhoangCach, "SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach" },
                { txtDetail_ChieuDaiNoiChong, "SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong" },
                { txtDetail_KhoangCach2DoanNoi, "SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi" },
                { txtDetail_ChieuDaiNeo, "SYS_KCS_CONFIG_Detail_ChieuDaiNeo" },
                { txtDetail_Cover_PhanThan, "SYS_KCS_CONFIG_Detail_Cover_PhanThan" },
                { txtDetail_Cover_PhanMong, "SYS_KCS_CONFIG_Detail_Cover_PhanMong" },
                { txtDetail_Cover_San, "SYS_KCS_CONFIG_Detail_Cover_San" },
                { txtDetail_StirrupHook, "SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc" },
                { txtDetail_LotMong_T1, "SYS_KCS_CONFIG_Detail_LotMong_T1" },
                { txtDetail_LotMong_T2, "SYS_KCS_CONFIG_Detail_LotMong_T2" },
                { txtConfig_Fi, "SYS_KCS_CONFIG_Fi_Array" },
                { txtTextHeight, "SYS_KCS_CONFIG_TEXT_HEIGHT" }
            };
            try
            {
                values = HaConfigFile.Load(HaConfigFile.DefaultPath);
                foreach (var field in fields) field.Key.Text = values[field.Value];
                txtConfig_Fi.Text = string.Join(", ", ParseFi(values["SYS_KCS_CONFIG_Fi_Array"]));
                radTHCT_TheoNhomDK.IsChecked = values["SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type"] == "1";
                radTHCT_TheoDK.IsChecked = values["SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type"] != "1";
                chkTHCT_TongHopTungCauKien.IsChecked = bool.Parse(values["SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien"]);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không đọc được cấu hình", MessageBoxButton.OK, MessageBoxImage.Error); LoadFailed = true; }
        }
        private void Close_Click(object sender, RoutedEventArgs e) { Close(); }
        private static List<int> ParseFi(string text)
        {
            var result = new List<int>();
            foreach (string raw in text.Split(','))
            {
                string item = raw.Trim();
                if (item == "") continue;
                if (!int.TryParse(item, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                    throw new InvalidDataException("Đường kính thép Fi không hợp lệ: '" + item + "'");
                result.Add(value);
            }
            return result;
        }
        private static decimal ParseDecimal(string text)
        {
            if (decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal value)) return value;
            if (decimal.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)) return value;
            throw new InvalidDataException("Giá trị số không hợp lệ: '" + text + "'");
        }
        private void Title_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left && e.ButtonState == MouseButtonState.Pressed) DragMove();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var updated = new Dictionary<string, string>(values, StringComparer.Ordinal);
                foreach (var field in fields) updated[field.Value] = field.Key.Text;
                updated["SYS_KCS_CONFIG_Fi_Array"] = string.Join(",", ParseFi(txtConfig_Fi.Text).Select(value => Conversions.ToString(value)));
                foreach (var field in new[] { txtDetail_ChieuDaiNoiChong, txtDetail_KhoangCach2DoanNoi,
                    txtDetail_ChieuDaiNeo, txtDetail_Cover_PhanThan, txtDetail_Cover_PhanMong,
                    txtDetail_Cover_San, txtDetail_StirrupHook, txtDetail_LotMong_T1, txtDetail_LotMong_T2,
                    txtLamtron_THT, txtLamtron_TK, txtThongKe_Scale })
                    updated[fields[field]] = Conversions.ToString(Conversions.ToInteger(field.Text));
                foreach (var field in new[] { txtTHT_HaoHutThep, txtTextHeight })
                    updated[fields[field]] = ParseDecimal(field.Text).ToString(CultureInfo.InvariantCulture);
                updated["SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type"] = radTHCT_TheoNhomDK.IsChecked == true ? "1" : "2";
                updated["SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien"] = (chkTHCT_TongHopTungCauKien.IsChecked == true).ToString();
                HaConfigFile.Save(HaConfigFile.DefaultPath, updated);
                values = updated;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Không lưu được cấu hình", MessageBoxButton.OK, MessageBoxImage.Error); }
        }
    }
}
