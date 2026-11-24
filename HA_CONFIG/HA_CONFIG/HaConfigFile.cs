using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace HA_CONFIG
{
    public static class HaConfigFile
    {
        public const string DefaultPath = @"F:\Resources\HA_Config.txt";
        private static readonly HashSet<string> KnownKeys = new HashSet<string>(StringComparer.Ordinal)
        {
            "SYS_KCS_CONFIG_Text_WidthFactor",
            "SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh",
            "SYS_KCS_CONFIG_App_KSM_isStartup_withCAD",
            "SYS_KCS_CONFIG_TEXT_HEIGHT_BIG",
            "SYS_KCS_CONFIG_THONGKE_Lamtron_THT",
            "SYS_KCS_CONFIG_TEXT_HEIGHT",
            "SYS_KCS_CONFIG_FILE_STYLE",
            "SYS_KCS_CONFIG_Detail_Cover_PhanMong",
            "SYS_KCS_CONFIG_DIM_Ext",
            "SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc",
            "SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi",
            "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut",
            "SYS_KCS_CONFIG_Detail_Cover_PhanThan",
            "SYS_KCS_CONFIG_DIM_Foot",
            "SYS_KCS_CONFIG_BorderGap",
            "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type",
            "SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien",
            "SYS_KCS_CONFIG_THONGKE_Scale",
            "SYS_KCS_CONFIG_Detail_ChieuDaiNeo",
            "SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong",
            "SYS_KCS_CONFIG_Detail_LotMong_T1",
            "SYS_KCS_CONFIG_DIM_Space",
            "SYS_KCS_CONFIG_SectionSymbol_Lenght",
            "SYS_KCS_CONFIG_TEXT_HEIGHT_MID",
            "SYS_KCS_CONFIG_Fi_Array",
            "SYS_KCS_CONFIG_Detail_LotMong_T2",
            "SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach",
            "SYS_KCS_CONFIG_Text_Space",
            "SYS_KCS_CONFIG_Detail_Cover_San",
            "SYS_KCS_CONFIG_THONGKE_Lamtron_TK",
            "SYS_KCS_CONFIG_DIM_Foot2",
            "SYS_L_DIM",
            "SYS_L_XREF",
            "SYS_L_STIRRUP",
            "SYS_L_BEAM",
            "SYS_L_TEXT_SLCK",
            "SYS_L_TEXT",
            "SYS_L_HATCH_PILE",
            "SYS_L_COLUMN_FINISH",
            "SYS_L_SOTHEP_TEXT",
            "SYS_L_STEEL",
            "SYS_L_TEXT_BANVE_SO",
            "SYS_L_AXIS_SUB",
            "SYS_L_Plotter",
            "SYS_L_SSD_HIDDEN",
            "SYS_L_AXIS_LABEL",
            "SYS_L_KHONG_IN",
            "SYS_L_AXIS_CIRCLE",
            "SYS_L_THONGKE_THIN",
            "SYS_L_TEXT_TMCS",
            "SYS_L_HATCH_COLUMN",
            "SYS_L_STEEL_BOTTOM",
            "SYS_L_PILE",
            "SYS_L_COMMENT",
            "SYS_L_SSD",
            "SYS_L_AXIS",
            "SYS_L_BORDER",
            "SYS_L_XREF_LOCK",
            "SYS_L_HIDDEN",
            "SYS_L_STEEL_SNODE",
            "SYS_L_SOTHEP_CIRCLE",
            "SYS_L_TEXT_TCK",
            "SYS_L_STEEL_HIDDEN",
            "SYS_L_THONGKE",
            "SYS_L_COLUMN",
            "SYS_L_TEXT_THCT",
            "SYS_L_WALL",
            "SYS_L_TEXT_TMC",
            "SYS_L_LANH_TO",
            "SYS_L_STEEL_TOP",
            "SYS_L_HATCH",
            "SYS_L_TEXT_BANVE_TEN",
            "SYS_L_CHI",
            "SYS_L_Plotter_Block",
            "SYS_TextStyle",
            "SYS_HatchPattern_BetongCotThep",
            "SYS_HatchPattern_BetongLot",
        };

        public static void Save(string path, IDictionary<string, string> values)
        {
            if (path == null) throw new ArgumentNullException(nameof(path));
            if (values == null) throw new ArgumentNullException(nameof(values));
            if (values.Count != 77) throw new InvalidDataException("Expected exactly 77 configuration keys.");
            var config = new StringBuilder(); var layers = new StringBuilder();
            var textStyle = new StringBuilder(); var hatch = new StringBuilder();
            int configCount = 0, layerCount = 0, textCount = 0, hatchCount = 0;
            foreach (var item in values)
            {
                if (string.IsNullOrEmpty(item.Key) || item.Value == null ||
                    item.Key.IndexOfAny(new[] { '{', '}', ':' }) >= 0 ||
                    item.Value.IndexOfAny(new[] { '{', '}', '\r', '\n' }) >= 0)
                    throw new InvalidDataException("Invalid configuration key or value.");
                if (!KnownKeys.Contains(item.Key)) throw new InvalidDataException("Unknown configuration key: " + item.Key);
                StringBuilder group;
                if (item.Key.StartsWith("SYS_KCS_CONFIG_", StringComparison.Ordinal)) { group = config; configCount++; }
                else if (item.Key.StartsWith("SYS_L_", StringComparison.Ordinal)) { group = layers; layerCount++; }
                else if (item.Key == "SYS_TextStyle") { group = textStyle; textCount++; }
                else if (item.Key == "SYS_HatchPattern_BetongCotThep" || item.Key == "SYS_HatchPattern_BetongLot") { group = hatch; hatchCount++; }
                else throw new InvalidDataException("Unknown configuration key: " + item.Key);
                group.Append('{').Append(item.Key).Append(':').Append(item.Value).Append('}');
            }
            if (configCount != 31 || layerCount != 43 || textCount != 1 || hatchCount != 2)
                throw new InvalidDataException("Configuration groups must contain 31, 43, 1 and 2 keys.");
            if (!int.TryParse(values["SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong"], NumberStyles.Integer, CultureInfo.InvariantCulture, out int lap) || lap < 0 ||
                !int.TryParse(values["SYS_KCS_CONFIG_THONGKE_Lamtron_TK"], NumberStyles.Integer, CultureInfo.InvariantCulture, out int digits) || digits < 0 || digits > 28 ||
                !int.TryParse(values["SYS_KCS_CONFIG_THONGKE_Scale"], NumberStyles.Integer, CultureInfo.InvariantCulture, out int scale) || scale <= 0 ||
                !int.TryParse(values["SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type"], NumberStyles.Integer, CultureInfo.InvariantCulture, out _) ||
                !bool.TryParse(values["SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien"], out _))
                throw new InvalidDataException("Invalid CTK settings: check lap factor, rounding, scale and summary settings.");
            string content = "{CONFIG:" + config + "}{LAYER:" + layers + "}{TextStyle:" + textStyle + "}{HatchPattern:" + hatch + "}";
            string fullPath = Path.GetFullPath(path);
            string directory = Path.GetDirectoryName(fullPath);
            Directory.CreateDirectory(directory);
            string temp = Path.Combine(directory, ".ha-config-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                File.WriteAllText(temp, content + Environment.NewLine, new UTF8Encoding(false));
                if (File.Exists(fullPath)) File.Replace(temp, fullPath, null);
                else File.Move(temp, fullPath);
            }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        public static IDictionary<string, string> Load(string path)
        {
            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (Match match in Regex.Matches(File.ReadAllText(path), @"\{([^{}:]+):([^{}]*)\}"))
                result.Add(match.Groups[1].Value, match.Groups[2].Value);
            return result;
        }
    }
}
