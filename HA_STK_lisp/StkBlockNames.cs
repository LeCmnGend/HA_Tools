using System;
using System.Globalization;

namespace HA_STK;

// Block identifiers verified against the original STK drawing/source.
internal static class StkBlockNames
{
    internal const string SharedStyleDrawingPath = @"C:\HA_TOOL\HA_CONFIG\HA_STYLE.dwg";
    internal const string SharedStatisticsTitle = "STK_TITLE";
    internal const string SharedSummaryByRange = "CTK_THKL";
    internal const string SharedSummaryByDiameter = "CTK_THKL2";
    internal const string SharedStatisticsUnit = "STK_UNIT";
    internal const string SharedStatisticsThickness = "STK_THKL";

    // Block definitions present in HA_STYLE.dwg, read through tCAD 2.1.0 (read-only).
    // Evidence: .ai-context/stk-block-tags-tcad-2.1.0.md.
    // The tag names are verified; the value each tag must receive is NOT verified yet.
    internal static readonly string[] StkUnitTags = { "SHOW", "SH", "DAI", "SL1", "SLA", "TL", "TYPE", "TCD", "TDT" };
    internal static readonly string[] StkThicknessTags = { "TYPE", "TL" };
    internal static readonly string[] TkBlock1Tags = { "TL", "DT", "SLA", "SL1", "DAI", "DK", "SH" };
    internal static readonly string[] TkBlock2Tags = { "L2", "TL", "DT", "SLA", "SL1", "DAI", "DK", "SH" };
    internal static readonly string[] CtkThklTags = { "TYPE", "TL1", "TL2", "TL3" };
    internal static readonly string[] CtkThkl2Tags = { "TYPE", "TL1", "TL2", "TL3", "TL4", "TL5", "TL6", "TL7", "TL8", "TL9", "TL10" };

    // Kept separate from STK TypeId until the original STK literal and the
    // TypeId-to-CTK mapping are independently verified.
    internal static string SharedDetailForCtkType(int ctkType, string customBlockName)
    {
        if (ctkType == -1 || ctkType == 0)
            return string.IsNullOrEmpty(customBlockName) ? "TK_1" : "TK_0";

        int blockNumber = ctkType >= 1 && ctkType <= 65 ? ctkType + 1 : ctkType;
        return "TK_" + blockNumber.ToString(CultureInfo.InvariantCulture);
    }
}
