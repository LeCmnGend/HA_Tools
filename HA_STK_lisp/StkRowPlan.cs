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
                int totalQty = detail.Quantity * groupQty;
                decimal tcd = (decimal)detail.LengthValue * totalQty / 1000m;
                decimal tlPerAssembly = Math.Round(
                    detail.MoValue * ((decimal)detail.LengthValue * detail.Quantity / 1000m),
                    roundingDigits,
                    MidpointRounding.AwayFromZero);
                decimal tl = tlPerAssembly * groupQty;
                sumTl += tl;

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
                        { "TL", StkRoundingSettings.Format(tl, roundingDigits) },
                        { "TYPE", detail.ElementTypeCode.ToString(CultureInfo.InvariantCulture) },
                        { "TCD", tcd.ToString("0.###", CultureInfo.InvariantCulture) },
                        { "TDT", "-" }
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
        string l1 = F(r.Length1), l2 = F(r.Length2), l3 = F(r.Length3), l4 = F(r.Length4);

        switch (r.ElementTypeCode)
        {
            case 1: show = "L-" + l1 + "x" + l2; return true;
            case 3: show = "H-" + l1 + "x" + l2; return true;
            case 4: show = "H-" + l1 + "x" + l2 + "x" + l3 + "x" + l4; return true;
            case 8: show = "C-" + l1 + "x" + l2 + "x" + l3 + "x" + l4; return true;
            // ASSUMPTION stk-lisp-standard-designation: reuse the archived HA STK designation fallback.
            case 2:
            case 5:
            case 6:
            case 7:
            case 9:
            case 10:
                string prefix = r.ElementTypeCode == 2 ? "L" :
                    r.ElementTypeCode == 5 || r.ElementTypeCode == 6 ? "C" :
                    r.ElementTypeCode == 7 ? "Hộp" : r.ElementTypeCode == 9 ? "Z" : "Pile";
                var sizes = new[] { r.Length1, r.Length2, r.Length3, r.Length4 }
                    .Where(value => value != 0m).Select(F);
                show = prefix + "-" + string.Join("x", sizes);
                return true;
            case 91:
                int index = (int)decimal.Truncate(r.Length1);
                CatalogEntry entry;
                if (catalog != null && catalog.TryGetValue(index, out entry))
                {
                    show = entry.Name;
                    return true;
                }
                error = $"Loại 91 dòng '{r.Label}': không có STT {index} trong {CatalogPath}.";
                return false;
            default:
                error = $"Loại phần tử {r.ElementTypeCode} (dòng '{r.Label}') chưa có quy tắc; không vẽ.";
                return false;
        }
    }

    private static string F(decimal value)
        => value.ToString("0.###", CultureInfo.InvariantCulture);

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
