using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace HA_STK;

// Builds the STK1 drawing plan from a read .stk file.
// Verified against the drawing Drawing1 (inch units, block units mm, scale 1.0):
//  - Block column X equals the insertion point X. Title at (0, 0).
//  - Rows follow the title at -32, then -9 per row. Each group lists its detail rows
//    first (file order), then its header row.
//  - Group label text: X +7, rotated 90 degrees, height 3.5, layer KCS_THONGKE.
//    Its Y is the group centre minus 8.3, with a fitted -0.96 per character beyond 4.
//  - "(SL: n)" text: X +12, Y +0.135 from the label, height 2.5, n = header quantity.
// Attribute values are the verified rules in
// .ai-context/stk-sample-sss-vs-drawing1.md section 6 and 7.
// ASSUMPTION stk-lisp-row-layout: fitted label placement and sample-derived rules may not generalize.
internal static class StkRowPlan
{
    internal const string CatalogPath = @"C:\HA_TOOL\HA_STK\Assets\user_define.txt";
    internal const string LabelLayer = "KCS_THONGKE";
    internal const string LabelStyle = "KCS_SMTEXT";

    private const double TitleToFirstRow = -32.0;
    private const double RowStep = -9.0;
    private const double LabelX = 7.0;
    private const double SlX = 12.0;
    private const double SlYOffset = 0.135;
    private const double LabelCentreOffset = -8.3;
    private const double LabelPerExtraChar = -0.96;

    internal sealed class BlockPlan
    {
        internal string BlockName;
        internal double X;
        internal double Y;
        internal Dictionary<string, string> Values;
    }

    internal sealed class TextPlan
    {
        internal string Text;
        internal double X;
        internal double Y;
        internal double Height;
        internal bool Rotate90;
    }

    internal sealed class CatalogEntry
    {
        internal int Index;
        internal string Name;
        internal decimal Mo;
    }

    internal static Dictionary<int, CatalogEntry> LoadCatalog(string path)
    {
        var entries = new Dictionary<int, CatalogEntry>();
        if (!File.Exists(path)) return entries;

        foreach (string raw in File.ReadAllLines(path, System.Text.Encoding.UTF8))
        {
            string line = raw.Replace("\uFEFF", "").Trim();
            if (line.Length == 0) continue;
            string[] parts = line.Split('$');
            if (parts.Length < 3) continue;
            int index;
            decimal mo;
            if (!int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out index)) continue;
            if (!decimal.TryParse(parts[2].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out mo)) continue;
            entries[index] = new CatalogEntry { Index = index, Name = parts[1].Trim(), Mo = mo };
        }
        return entries;
    }

    internal static bool Build(
        StkFileReadResult read,
        Point3d origin,
        int roundingDigits,
        out List<BlockPlan> blocks,
        out List<TextPlan> texts,
        out string error)
    {
        blocks = new List<BlockPlan>();
        texts = new List<TextPlan>();
        error = null;

        if (read.UngroupedRecords.Count > 0)
        {
            error = $"{read.UngroupedRecords.Count} dòng không thuộc cấu kiện nào; không vẽ.";
            return false;
        }

        Dictionary<int, CatalogEntry> catalog = null;
        if (read.Groups.Any(g => g.Details.Any(d => d.ElementTypeCode == 91)))
        {
            catalog = LoadCatalog(CatalogPath);
        }

        blocks.Add(new BlockPlan { BlockName = StkBlockNames.SharedStatisticsTitle, X = 0, Y = 0, Values = null });

        int rowIndex = 0;
        foreach (StkComponentGroup group in read.Groups)
        {
            var rowYs = new List<double>();
            decimal sumTl = 0m;

            foreach (StkRecord detail in group.Details)
            {
                double y = TitleToFirstRow + RowStep * rowIndex;
                rowIndex++;

                string show;
                if (!DetailShow(detail, catalog, out show, out error)) return false;

                // The group header quantity (SL) multiplies every row: SL 2 means two assemblies.
                int groupQty = group.Header.Quantity;
                long totalQty = (long)detail.Quantity * groupQty;
                decimal tcd = (decimal)detail.LengthValue * totalQty / 1000m;
                // ASSUMPTION stk-lisp-special-mass: extend sampled helper formulas using HA Config precision.
                decimal? area = detail.ElementTypeCode == 12 ? detail.Length1 * detail.Length2 :
                    detail.ElementTypeCode == 98 ? detail.Length1 : (decimal?)null;
                decimal? tl;
                if (detail.ElementTypeCode == 13) tl = null;
                else if (detail.ElementTypeCode == 12 || detail.ElementTypeCode == 98)
                    tl = Math.Round(detail.Length1 * detail.Length2 * (detail.ElementTypeCode == 12 ? detail.Length3 : 1m) * 7850m / 1000000000m * totalQty,
                        roundingDigits, MidpointRounding.AwayFromZero);
                else if (detail.ElementTypeCode == 11)
                {
                    decimal section = 2m * detail.Length2 * detail.Length4 + (detail.Length1 - 2m * detail.Length4) * detail.Length3;
                    tl = Math.Round(section * 7850m / 1000000m * detail.LengthValue / 1000m * totalQty,
                        roundingDigits, MidpointRounding.AwayFromZero);
                }
                else
                {
                    decimal tlPerAssembly = Math.Round(detail.MoValue * ((decimal)detail.LengthValue * detail.Quantity / 1000m),
                        roundingDigits, MidpointRounding.AwayFromZero);
                    tl = tlPerAssembly * groupQty;
                }
                if (tl.HasValue) sumTl += tl.Value;

                blocks.Add(new BlockPlan
                {
                    BlockName = StkBlockNames.SharedStatisticsUnit,
                    X = 0,
                    Y = y,
                    Values = new Dictionary<string, string>
                    {
                        { "SHOW", show },
                        { "SH", detail.Label },
                        { "DAI", detail.LengthValue.ToString(CultureInfo.InvariantCulture) },
                        { "SL1", detail.Quantity.ToString(CultureInfo.InvariantCulture) },
                        { "SLA", totalQty.ToString(CultureInfo.InvariantCulture) },
                        { "TL", tl.HasValue ? StkRoundingSettings.Format(tl.Value, roundingDigits) : "-" },
                        { "TYPE", detail.ElementTypeCode.ToString(CultureInfo.InvariantCulture) },
                        { "TCD", area.HasValue || detail.ElementTypeCode == 13 ? "-" : tcd.ToString("0.############################", CultureInfo.InvariantCulture) },
                        { "TDT", area.HasValue ? (area.Value * totalQty / 1000000m).ToString("0.############################", CultureInfo.InvariantCulture) : "-" }
                    }
                });
                rowYs.Add(y);
            }

            double headerY = TitleToFirstRow + RowStep * rowIndex;
            rowIndex++;
            rowYs.Add(headerY);

            blocks.Add(new BlockPlan
            {
                BlockName = StkBlockNames.SharedStatisticsThickness,
                X = 0,
                Y = headerY,
                Values = new Dictionary<string, string>
                {
                    { "TYPE", "" },
                    { "TL", "TỔNG KHỐI LƯỢNG (kG): " + StkRoundingSettings.Format(sumTl, roundingDigits) }
                }
            });

            string label = group.Header.Label;
            double centre = rowYs.Average();
            double labelY = centre + LabelCentreOffset + LabelPerExtraChar * (label.Length - 4);

            texts.Add(new TextPlan { Text = label, X = LabelX, Y = labelY, Height = 3.5, Rotate90 = true });
            texts.Add(new TextPlan
            {
                Text = "(SL: " + group.Header.Quantity.ToString(CultureInfo.InvariantCulture) + ")",
                X = SlX,
                Y = labelY + SlYOffset,
                Height = 2.5,
                Rotate90 = true
            });
        }

        return true;
    }

    private static bool DetailShow(StkRecord r, Dictionary<int, CatalogEntry> catalog, out string show, out string error)
    {
        error = null;
        show = null;
        if (r.ElementTypeCode != 91)
        {
            show = FormatStandardDesignation(r.ElementTypeCode, r.Length1, r.Length2, r.Length3, r.Length4, r.MoValue);
            if (show != null) return true;
            error = $"Loại phần tử {r.ElementTypeCode} (dòng '{r.Label}') chưa có quy tắc; không vẽ.";
            return false;
        }
        if (r.Length1 < 1m || r.Length1 > int.MaxValue || decimal.Truncate(r.Length1) != r.Length1)
        {
            error = $"Loại 91 dòng '{r.Label}': STT dữ liệu tùy chỉnh không hợp lệ.";
            return false;
        }
        int index = (int)r.Length1;
        if (catalog != null && catalog.TryGetValue(index, out CatalogEntry entry))
        {
            show = entry.Name;
            return true;
        }
        error = $"Loại 91 dòng '{r.Label}': không có STT {index} trong {CatalogPath}.";
        return false;
    }

    // Sampled original formatter; decimal rendering and special-type drawing remain subject to verification.
    internal static string FormatStandardDesignation(int type, decimal a, decimal b, decimal c, decimal d, decimal mo)
    {
        string first = F(a), second = F(b), third = F(c), fourth = F(d);
        switch (type)
        {
            case 1: return "L-" + first + "x" + second;
            case 2: return "L-" + first + "x" + second + "x" + third;
            case 3: return "H-" + first + "x" + second;
            case 4: case 11: return "H-" + first + "x" + second + "x" + third + "x" + fourth;
            case 5: case 6: return "C-" + first + "x" + second;
            case 7: return "Hộp-" + first + "x" + second + "x" + third;
            case 8: return "C-" + first + "x" + second + "x" + third + "x" + fourth;
            case 9: return "Z-" + first + "x" + second + "x" + third + "x" + fourth;
            case 10: return "Pile-" + first + "x" + second;
            case 12: return "-" + first + "x" + second + "x" + third;
            case 13: return "Bolt M-" + first;
            case 98: return "S x t -" + first + "x" + second;
            case 99: return "Mo-" + F(mo);
            default: return null;
        }
    }

    private static string F(decimal value)
        => value.ToString("0.############################", CultureInfo.InvariantCulture);

    // Writes attribute values into a freshly inserted block reference.
    internal static void FillAttributes(Transaction transaction, BlockReference reference, Dictionary<string, string> values)
    {
        if (values == null || values.Count == 0) return;

        var definition = (BlockTableRecord)transaction.GetObject(reference.BlockTableRecord, OpenMode.ForRead);
        if (!definition.HasAttributeDefinitions) return;

        foreach (ObjectId id in definition)
        {
            var attributeDefinition = transaction.GetObject(id, OpenMode.ForRead) as AttributeDefinition;
            if (attributeDefinition == null || attributeDefinition.Constant) continue;

            var attributeReference = new AttributeReference();
            attributeReference.SetAttributeFromBlock(attributeDefinition, reference.BlockTransform);
            attributeReference.Position = attributeDefinition.Position.TransformBy(reference.BlockTransform);
            string value;
            if (values.TryGetValue(attributeDefinition.Tag, out value))
                attributeReference.TextString = value;
            reference.AttributeCollection.AppendAttribute(attributeReference);
            transaction.AddNewlyCreatedDBObject(attributeReference, true);
        }
    }

    internal static DBText CreateText(Transaction transaction, Database database, TextPlan plan, Point3d origin)
    {
        var text = new DBText
        {
            Position = new Point3d(origin.X + plan.X, origin.Y + plan.Y, origin.Z),
            Height = plan.Height,
            TextString = plan.Text,
            Rotation = plan.Rotate90 ? Math.PI / 2.0 : 0.0
        };

        var layers = (LayerTable)transaction.GetObject(database.LayerTableId, OpenMode.ForRead);
        if (layers.Has(LabelLayer)) text.Layer = LabelLayer;

        var styles = (TextStyleTable)transaction.GetObject(database.TextStyleTableId, OpenMode.ForRead);
        if (styles.Has(LabelStyle)) text.TextStyleId = styles[LabelStyle];

        return text;
    }
}
