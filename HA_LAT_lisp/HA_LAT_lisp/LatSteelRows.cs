using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace HA_LAT
{
    // Legacy assumption catalog carried forward from D:\HA_TOOLS\HA_LAT_lisp.
    // These are deliberately retained as source-visible provenance: they are
    // not claims that the protected helpers have been recovered.  A stronger
    // artifact may replace an entry later, but an unverified entry must remain
    // available to every client that continues the reverse-engineering work.
    internal static class LegacyLatAssumptions
    {
        internal const string WGetLabel =
            "ASSUMPTION/OPEN: STR_ELEMENT_INFO.WGet_Label(index) body is unavailable; bounded display label is used.";
        internal const string StirrupQuantity =
            "ASSUMPTION/OPEN: Config_Stirrup.WGet_Quantity_by_L(WGet_LDam(), Cover, false) body is unavailable.";
        internal const string CanopyMainQuantity =
            "ASSUMPTION/OPEN: Config_OVang_Main.WGet_Quantity_by_L(WGet_Lth(), Cover, false) body is unavailable.";
        internal const string CanopySubQuantity =
            "ASSUMPTION/OPEN: Config_OVang_Sub.WGet_Quantity_by_L(Kichthuoc_L1, Cover, true) body is unavailable.";
        internal const string LegacyTypeIdProxy =
            "ASSUMPTION/OPEN: proxy 06012C92 (input value not decoded in the old source evidence).";

        // Old source evidence for the two ordered threshold tables.  The
        // implementation below remains bounded by the current config reader;
        // this text preserves the earlier runtime-matrix interpretation.
        internal const string ThresholdEvidence =
            "EVIDENCE/LEGACY: Config_Limit_B_for_SecType_BarNum (B#SL) is field 11; " +
            "Config_Limit_L_for_H_BarFi (L#H#Fi) is field 12; " +
            "Return_Section_Type_by_B_L(Type_ID,B,L) uses the first active threshold. " +
            "Runtime matrix: B below second B-row => 1; type 4 stays 2; other types " +
            "use the second L-row as the 2/3 boundary.";
    }

    // Bounded CTK call-plan observations associated with DSG 0600155D
    // (molFunc.Return_Thong_Ke_List). The current same-artifact body is
    // stub-only; WGet_Label stays unresolved and protected quantity/L3
    // helpers use explicit ASSUMPTION fallbacks below. This is not a claim
    // that the original statistics method body has been recovered.
    internal enum LatSteelRowKind
    {
        Component,
        MainRebarL2,
        StirrupL2,
        StirrupL1L2,
        CanopySubStirrupL2,
        CanopyMainRebarL1L2L3
    }

    internal sealed class LatSteelRow
    {
        internal LatSteelRowKind Kind;
        internal string CtkMethod;
        internal string DisplayName;
        internal int TypeId;
        internal string TypeIdSource;
        internal string LabelSource;
        internal int Diameter;
        internal int Quantity;
        internal int Length1;
        internal int Length2;
        internal int Length3;
        internal string Length3Source;
        internal string QuantitySource;
        internal string XData;

        internal string Describe()
        {
            string type = TypeId >= 0 ? TypeId.ToString(CultureInfo.InvariantCulture) : TypeIdSource;
            return CtkMethod + "(" + type + ", Fi=" + Diameter.ToString(CultureInfo.InvariantCulture) + ", SL=" + QuantitySource +
                ", L1=" + Length1.ToString(CultureInfo.InvariantCulture) +
                ", L2=" + Length2.ToString(CultureInfo.InvariantCulture) +
                ", L3=" + (Length3Source ?? Length3.ToString(CultureInfo.InvariantCulture)) + ")";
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
            // ASSUMPTION: same-artifact main BAML tooltip defines the user
            // syntax for Kichthuoc_LDam: 0 means the plate length, and +N
            // means plate length + N. The protected WGet_LDam body remains
            // stub-only; preserve raw XData and resolve only this bounded
            // source-visible input convention for CTK row lengths.
            int ldam = ParseBeamLength(record.BeamLength, lth);
            int width = record.Width;
            int height = record.ModifiedHeight;
            int inferredQuantity = Math.Max(1, record.BarCount);
            int cover;
            if (!TryReadBodyCover(out cover))
                throw new InvalidOperationException("Thiếu SYS_KCS_CONFIG_Detail_Cover_PhanThan trong HA_CONFIG.");
            // Bounded CAD/statistics validation: never emit negative bar
            // lengths or a zero-diameter/zero-count main bar. The original
            // guard body is unavailable, so reject malformed geometry rather
            // than inventing a clamp or silently writing invalid CTK rows.
            if (lth <= 0 || ldam <= 0 || width <= 0 || height <= 0 ||
                record.BarDiameter <= 0 || record.BarCount <= 0 ||
                ldam < 2 * cover || width < 2 * cover || height < 2 * cover)
                throw new InvalidOperationException("Kích thước/XData không đủ để tạo dòng CTK hợp lệ.");
            var rows = new List<LatSteelRow>();

            // IL 782-798: Add_TK_CK(WGet_Label(index), Quantity).
            rows.Add(new LatSteelRow
            {
                Kind = LatSteelRowKind.Component,
                CtkMethod = "Add_TK_CK",
                // ASSUMPTION: bounded display label follows the current editor
                // name-mode route because the original WGet_Label body is
                // stub-only. It is not presented as the recovered label.
                DisplayName = BuildBoundedDisplayLabel(record, index),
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

            // IL 947-1182: section-type dispatch. The protected quantity body
            // is unavailable, so the bounded ASSUMPTION quantity is retained
            // with provenance instead of being silently dropped.
            if (record.SectionType == 3)
            {
                rows.Add(new LatSteelRow
                {
                    Kind = LatSteelRowKind.StirrupL1L2,
                    CtkMethod = "Add_TK_Stirrup_L1_L2",
                    TypeId = 13,
                    TypeIdSource = "IL 0600155D T978 ldc.i4.s 13 trước Add_TK_Stirrup_L1_L2 (06002AEE); " + LegacyLatAssumptions.LegacyTypeIdProxy,
                    Diameter = 0,
                    Quantity = inferredQuantity,
                    QuantitySource = "ASSUMPTION: Config_Stirrup.WGet_Quantity_by_L -> max(1, STR_ELEMENT_INFO.Modify_BarNum)",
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
                    TypeId = 3,
                    TypeIdSource = "IL 0600155D T458/T1116/T1494 ldc.i4.3 trước Add_TK_Stirrup_L2 (06002AEC); " + LegacyLatAssumptions.LegacyTypeIdProxy,
                    Diameter = 0,
                    Quantity = inferredQuantity,
                    QuantitySource = "ASSUMPTION: Config_Stirrup.WGet_Quantity_by_L -> max(1, STR_ELEMENT_INFO.Modify_BarNum)",
                    Length2 = width - 2 * cover
                });
            }

            // Runtime CTK trace for Type_ID 2/3 calls the three-length rebar
            // writer before the secondary stirrup writer. The protected
            // quantity/L3 helpers are represented by explicit assumptions.
            if (record.TypeId == 2 || record.TypeId == 3)
            {
                rows.Add(new LatSteelRow
                {
                    Kind = LatSteelRowKind.CanopyMainRebarL1L2L3,
                    CtkMethod = "Add_TK_Rebar_L1_L2_L3",
                    TypeId = 8,
                    TypeIdSource = "IL 0600155D T1590 ldc.i4.8 trước Add_TK_Rebar_L1_L2_L3 (06002AE4)",
                    Diameter = 0,
                    Quantity = inferredQuantity,
                    QuantitySource = "ASSUMPTION: Config_OVang_Main.WGet_Quantity_by_L -> max(1, STR_ELEMENT_INFO.Modify_BarNum)",
                    Length1 = record.Thickness - cover,
                    Length2 = width + record.L1 - 2 * cover,
                    Length3 = record.L1,
                    Length3Source = "ASSUMPTION: WGet_L1 -> STR_ELEMENT_INFO.Kichthuoc_L1"
                });
                rows.Add(new LatSteelRow
                {
                    Kind = LatSteelRowKind.CanopySubStirrupL2,
                    CtkMethod = "Add_TK_Stirrup_L2",
                    TypeId = 3,
                    TypeIdSource = "IL 0600155D T1494 ldc.i4.3 trước Add_TK_Stirrup_L2 (06002AEC)",
                    Diameter = 0,
                    Quantity = inferredQuantity,
                    QuantitySource = "ASSUMPTION: Config_OVang_Sub.WGet_Quantity_by_L -> max(1, STR_ELEMENT_INFO.Modify_BarNum)",
                    Length2 = lth - 2 * cover
                });
            }
            return rows;
        }

        private static string BuildBoundedDisplayLabel(LatXData.CompleteRecord record, int index)
        {
            bool byLength;
            if (LatXData.TryReadNameByLength(out byLength) && byLength)
                return "LAT-L" + record.ModifiedLength.ToString(CultureInfo.InvariantCulture) +
                    "-T" + record.TypeId.ToString(CultureInfo.InvariantCulture) +
                    "-N" + (index + 1).ToString(CultureInfo.InvariantCulture);
            return "LAT-N" + (index + 1).ToString(CultureInfo.InvariantCulture);
        }

        private static int ParseRequired(string value, string name)
        {
            int result;
            if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
                throw new InvalidOperationException(name + " không phải số nguyên đã xác minh.");
            return result;
        }

        private static int ParseBeamLength(string value, int plateLength)
        {
            if (value == null) throw new InvalidOperationException("Kichthuoc_LDam bị thiếu.");
            string text = value.Trim();
            if (text == "0") return plateLength;
            if (text.StartsWith("+", StringComparison.Ordinal))
            {
                int offset;
                if (!int.TryParse(text.Substring(1), NumberStyles.Integer, CultureInfo.InvariantCulture, out offset) || offset < 0)
                    throw new InvalidOperationException("Kichthuoc_LDam dạng +N không hợp lệ.");
                return checked(plateLength + offset);
            }
            return ParseRequired(text, "Kichthuoc_LDam");
        }

        private static bool TryReadBodyCover(out int value)
        {
            value = 0;
            // Keep the first path in sync with HA_CONFIG.HaConfigFile.DefaultPath.
            // The other locations match the existing HA_LAT configuration lookup
            // and the current Dropbox HA_TOOL deployment. HA_CONFIG stores entries
            // as {KEY:VALUE}, not one key per line.
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string assemblyDirectory = Path.GetDirectoryName(typeof(LatSteelRows).Assembly.Location) ?? string.Empty;
            string[] paths =
            {
                Path.Combine(assemblyDirectory, "HA_Config.txt"),
                @"F:\Resources\HA_Config.txt",
                @"C:\HA_TOOL\HA_CONFIG\HA_Config.txt",
                @"D:\HA_TOOLS\Resources\HA_CONFIG\HA_CONFIG.txt",
                @"D:\HA_TOOLS\HA_CTK_lisp\bin\Release\net48\HA_Config.txt",
                Path.Combine(userProfile, @"Dropbox\HA_TOOLS\HA_TOOL\HA_CONFIG\HA_Config.txt")
            };
            foreach (string path in paths)
            {
                try
                {
                    if (!File.Exists(path)) continue;
                    string text = File.ReadAllText(path);
                    Match match = Regex.Match(text,
                        @"\{SYS_KCS_CONFIG_Detail_Cover_PhanThan:([^{}]*)\}");
                    if (match.Success && int.TryParse(match.Groups[1].Value.Trim(), NumberStyles.Integer,
                        CultureInfo.InvariantCulture, out value)) return true;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return false;
        }
    }
}
