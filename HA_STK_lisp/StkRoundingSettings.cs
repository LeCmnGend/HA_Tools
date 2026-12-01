using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace HA_STK;

internal sealed class StkRoundingSettings
{
    internal int Statistics { get; private set; }
    internal int Summary { get; private set; }

    internal static StkRoundingSettings Load()
    {
        const string path = @"C:\HA_TOOL\HA_CONFIG\HA_Config.txt";
        string text = File.ReadAllText(path);
        int? statistics = null, summary = null;
        foreach (Match match in Regex.Matches(text, @"\{(SYS_[^:{}]+):([^{}]*)\}"))
        {
            string key = match.Groups[1].Value;
            if (key != "SYS_KCS_CONFIG_THONGKE_Lamtron_TK" && key != "SYS_KCS_CONFIG_THONGKE_Lamtron_THT") continue;
            if (!int.TryParse(match.Groups[2].Value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) || value < 0 || value > 28)
                throw new InvalidDataException("Mức làm tròn HA Config không hợp lệ: " + key);
            if (key.EndsWith("_TK", StringComparison.Ordinal)) statistics = value; else summary = value;
        }
        if (!statistics.HasValue || !summary.HasValue) throw new InvalidDataException("HA Config thiếu mức làm tròn thống kê hoặc tổng hợp.");
        return new StkRoundingSettings { Statistics = statistics.Value, Summary = summary.Value };
    }

    internal static string Format(decimal value, int digits) => value.ToString("F" + digits, CultureInfo.InvariantCulture);
}
