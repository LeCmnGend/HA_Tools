using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace HA_CTK
{
    internal sealed class HaCtkSettings
    {
        internal int LapFactor = 40;
        internal int StirrupHookFactor = 10;
        internal int BodyCover = 25;
        internal int RoundingDigits = 2;
        internal int SummaryRoundingDigits = 1;
        internal decimal SteelWastePercent = 5m;
        internal int Scale = 1;
        internal bool ComponentSummary = true;
        internal int SummaryType = 1;
        internal string ComponentNameLayer = "KCS_TEXT_TCK";
        internal string ComponentCountLayer = "KCS_TEXT_SLCK";
        internal string StatisticsLayer = "KCS_THONGKE";
        internal string BorderLayer = "KCS_BORDER";
        internal string TextLayer = "KCS_TEXT";
        internal string TextSummaryLayer = "KCS_TEXT_THCT";
        internal string TextStyle = "KCS_SMTEXT";
        internal string DiameterSymbol = "%%c";

        internal static HaCtkSettings Load(string path)
        {
            var result = new HaCtkSettings();
            if (!File.Exists(path)) throw new FileNotFoundException("HA_CONFIG settings file not found.", path);
            string text = File.ReadAllText(path);
            bool hasStatisticsRounding = false, hasSummaryRounding = false;
            foreach (Match match in Regex.Matches(text, @"\{(SYS_[^:{}]+):([^{}]*)\}"))
            {
                string value = match.Groups[2].Value.Trim();
                switch (match.Groups[1].Value)
                {
                    case "SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong": result.LapFactor = int.Parse(value, CultureInfo.InvariantCulture); break;
                    case "SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc": result.StirrupHookFactor = int.Parse(value, CultureInfo.InvariantCulture); break;
                    case "SYS_KCS_CONFIG_Detail_Cover_PhanThan": result.BodyCover = int.Parse(value, CultureInfo.InvariantCulture); break;
                    case "SYS_KCS_CONFIG_THONGKE_Lamtron_TK": result.RoundingDigits = int.Parse(value, CultureInfo.InvariantCulture); hasStatisticsRounding = true; break;
                    case "SYS_KCS_CONFIG_THONGKE_Lamtron_THT": result.SummaryRoundingDigits = int.Parse(value, CultureInfo.InvariantCulture); hasSummaryRounding = true; break;
                    case "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut": result.SteelWastePercent = decimal.Parse(value, CultureInfo.InvariantCulture); break;
                    case "SYS_KCS_CONFIG_THONGKE_Scale": result.Scale = int.Parse(value, CultureInfo.InvariantCulture); break;
                    case "SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien": result.ComponentSummary = bool.Parse(value); break;
                    case "SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type": result.SummaryType = int.Parse(value, CultureInfo.InvariantCulture); break;
                    case "SYS_L_TEXT_TCK": result.ComponentNameLayer = value; break;
                    case "SYS_L_TEXT_SLCK": result.ComponentCountLayer = value; break;
                    case "SYS_L_THONGKE": result.StatisticsLayer = value; break;
                    case "SYS_L_BORDER": result.BorderLayer = value; break;
                    case "SYS_L_TEXT": result.TextLayer = value; break;
                    case "SYS_L_TEXT_THCT": result.TextSummaryLayer = value; break;
                    case "SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh": result.DiameterSymbol = value; break;
                    case "SYS_TextStyle": result.TextStyle = value; break;
                }
            }
            if (!hasStatisticsRounding || !hasSummaryRounding || result.LapFactor < 0 || result.RoundingDigits < 0 || result.RoundingDigits > 28 || result.SummaryRoundingDigits < 0 || result.SummaryRoundingDigits > 15 || result.Scale <= 0)
                throw new InvalidDataException("Invalid HA_CONFIG statistics settings.");

            // Original CTK stores this value in the shared SYS_KCS_CONFIG state;
            // STR_Thong_Ke_Info.Get_M reads that state for every stirrup row.
            // Keep the reconstructed static Add_TK_* helpers on the same value.
            CtkStatistics.StirrupHookFactor = result.StirrupHookFactor;
            return result;
        }
    }
}
