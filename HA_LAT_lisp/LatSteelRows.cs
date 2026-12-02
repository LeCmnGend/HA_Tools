using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace HA_LAT
{
    // Static port of the CTK call sites recovered from DSG 0600155D
    // (molFunc.Return_Thong_Ke_List).  This is a call plan, not a guessed
    // replacement for protected helpers.  Values which originate in
    // WGet_Quantity_by_L or WGet_Label stay explicitly unresolved.
    internal enum LatSteelRowKind
    {
        Component,
        MainRebarL2,
        StirrupL2,
        StirrupL1L2,
        CanopySubStirrupL2,
        CanopyMainRebarL1L2
    }

    internal sealed class LatSteelRow
    {
        internal LatSteelRowKind Kind;
        internal string CtkMethod;
        internal int TypeId;
        internal string TypeIdSource;
        internal string LabelSource;
        internal int Diameter;
        internal int Quantity;
        internal int Length1;
        internal int Length2;
        internal string QuantitySource;
        internal string XData;

        internal string Describe()
        {
            string type = TypeId >= 0 ? TypeId.ToString(CultureInfo.InvariantCulture) : TypeIdSource;
            return CtkMethod + "(" + type + ", Fi=" + Diameter.ToString(CultureInfo.InvariantCulture) + ", SL=" + QuantitySource +
                ", L1=" + Length1.ToString(CultureInfo.InvariantCulture) +
                ", L2=" + Length2.ToString(CultureInfo.InvariantCulture) + ")";
        }
    }

    internal static class LatSteelRows
    {
        // loc0 in the original IL is SYS_KCS_CONFIG_Detail_Cover_PhanThan
        // (04001A5E).  It is read from the shared HA_CONFIG, not fabricated.

        internal static List<LatSteelRow> Build(LatXData.CompleteRecord record, int index)
        {
            if (record == null) throw new ArgumentNullException("record");
            if (record.SectionType < 1 || record.SectionType > 3)
                throw new InvalidOperationException("Modify_SecType ngoài nhánh 0600155D.");

            int lth = ParseRequired(record.Length, "Kichthuoc_L");
            int ldam = ParseRequired(record.BeamLength, "Kichthuoc_LDam");
            int width = record.Width;
            int height = record.ModifiedHeight;
            int cover;
            if (!TryReadBodyCover(out cover))
                throw new InvalidOperationException("Thiếu SYS_KCS_CONFIG_Detail_Cover_PhanThan trong HA_CONFIG.");
            var rows = new List<LatSteelRow>();

            // IL 782-798: Add_TK_CK(WGet_Label(index), Quantity).
            rows.Add(new LatSteelRow
            {
                Kind = LatSteelRowKind.Component,
                CtkMethod = "Add_TK_CK",
                TypeId = record.TypeId,
                LabelSource = "STR_ELEMENT_INFO.WGet_Label(" + index.ToString(CultureInfo.InvariantCulture) + ")",
                Quantity = record.Quantity,
                QuantitySource = "STR_ELEMENT_INFO.Quantity",
                XData = record.Serialize()
            });

            // IL 1288-1344: Add_TK_Rebar_L2(1, Modify_BarFi,
            // Modify_BarNum, WGet_LDam()-2*cover, "").
            rows.Add(new LatSteelRow
            {
                Kind = LatSteelRowKind.MainRebarL2,
                CtkMethod = "Add_TK_Rebar_L2",
                TypeId = 1,
                Diameter = record.BarDiameter,
                Quantity = record.BarCount,
                QuantitySource = "STR_ELEMENT_INFO.Modify_BarNum",
                Length2 = ldam - 2 * cover,
                XData = string.Empty
            });

            // IL 947-1182: section-type dispatch.  The spacing/count helper
            // remains a named source expression until its protected body is
            // recovered; do not replace it with a home-made rounding rule.
            if (record.SectionType == 3)
            {
                rows.Add(new LatSteelRow
                {
                    Kind = LatSteelRowKind.StirrupL1L2,
                    CtkMethod = "Add_TK_Stirrup_L1_L2",
                    TypeId = -1,
                    TypeIdSource = "proxy 06012C92 (chưa giải giá trị đầu vào)",
                    Diameter = 0,
                    QuantitySource = "Config_Stirrup.WGet_Quantity_by_L(WGet_LDam(),Cover,false)",
                    Length1 = width - 2 * cover,
                    Length2 = height - 2 * cover
                });
            }
            else
            {
                rows.Add(new LatSteelRow
                {
                    Kind = LatSteelRowKind.StirrupL2,
                    CtkMethod = "Add_TK_Stirrup_L2",
                    TypeId = -1,
                    TypeIdSource = "proxy 06012C92 (chưa giải giá trị đầu vào)",
                    Diameter = 0,
                    QuantitySource = "Config_Stirrup.WGet_Quantity_by_L(WGet_LDam(),Cover,false)",
                    Length2 = width - 2 * cover
                });
            }

            // IL 1218/1494-1683: type 2/3 (ô văng) adds the secondary stirrup
            // and main bar rows.  The original checks Type_ID==2 || 3.
            if (record.TypeId == 2 || record.TypeId == 3)
            {
                rows.Add(new LatSteelRow
                {
                    Kind = LatSteelRowKind.CanopySubStirrupL2,
                    CtkMethod = "Add_TK_Stirrup_L2",
                    TypeId = -1,
                    TypeIdSource = "proxy 06012C92 (chưa giải giá trị đầu vào)",
                    Diameter = 0,
                    QuantitySource = "Config_OVang_Sub.WGet_Quantity_by_L(Kichthuoc_L1,Cover,true)",
                    Length2 = lth - 2 * cover
                });
                rows.Add(new LatSteelRow
                {
                    Kind = LatSteelRowKind.CanopyMainRebarL1L2,
                    CtkMethod = "Add_TK_Rebar_L1_L2",
                    TypeId = -1,
                    TypeIdSource = "proxy 06012C92 (chưa giải giá trị đầu vào)",
                    Diameter = 0,
                    QuantitySource = "Config_OVang_Main.WGet_Quantity_by_L(WGet_Lth(),Cover,false)",
                    Length1 = record.Thickness - cover,
                    Length2 = width + record.L1 - 2 * cover
                });
            }
            return rows;
        }

        private static int ParseRequired(string value, string name)
        {
            int result;
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
                throw new InvalidOperationException(name + " không phải số nguyên đã xác minh.");
            return result;
        }

        private static bool TryReadBodyCover(out int value)
        {
            value = 0;
            const string path = @"C:\HA_TOOL\HA_CONFIG\HA_Config.txt";
            if (!File.Exists(path)) return false;
            foreach (string raw in File.ReadLines(path))
            {
                int separator = raw.IndexOf(':');
                if (separator < 0) continue;
                string key = raw.Substring(0, separator).Trim();
                if (!string.Equals(key, "SYS_KCS_CONFIG_Detail_Cover_PhanThan", StringComparison.Ordinal)) continue;
                return int.TryParse(raw.Substring(separator + 1).Trim(), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out value);
            }
            return false;
        }
    }
}
