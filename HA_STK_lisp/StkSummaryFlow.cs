using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;

namespace HA_STK;

internal static class StkSummaryFlow
{
    // ASSUMPTION stk-lisp-summary-grouping: spatial grouping requires comparison against original TST.
    private sealed class Item
    {
        internal double X, Y;
        internal bool Summary;
        internal ObjectId Attribute;
        internal decimal Mass;
    }

    internal static void Run(Document document)
    {
        Editor editor = document.Editor;
        PromptSelectionResult selected = editor.SelectImplied();
        if (selected.Status != PromptStatus.OK || selected.Value == null || selected.Value.Count == 0)
        {
            selected = editor.GetSelection(new PromptSelectionOptions { MessageForAdding = "\nChọn các block thống kê và tổng STK: " },
                new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "INSERT") }));
            if (selected.Status != PromptStatus.OK || selected.Value == null) return;
        }

        try
        {
            int roundingDigits = StkRoundingSettings.Load().Statistics;
            if (InsertWhenNoSummarySelected(document, selected.Value, roundingDigits)) return;
            var items = new List<Item>();
            double textHeight = 0;
            using (document.LockDocument())
            using (Transaction transaction = document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in selected.Value.GetObjectIds())
                {
                    var block = transaction.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (block == null) continue;
                    var definition = transaction.GetObject(block.BlockTableRecord, OpenMode.ForRead) as BlockTableRecord;
                    if (definition == null) continue;
                    bool summary = definition.Name.Equals(StkBlockNames.SharedStatisticsThickness, StringComparison.OrdinalIgnoreCase);
                    if (!summary && !definition.Name.Equals(StkBlockNames.SharedStatisticsUnit, StringComparison.OrdinalIgnoreCase)) continue;
                    AttributeReference tl = null;
                    foreach (ObjectId attributeId in block.AttributeCollection)
                    {
                        var attribute = transaction.GetObject(attributeId, OpenMode.ForRead) as AttributeReference;
                        if (attribute != null && attribute.Tag.Equals("TL", StringComparison.OrdinalIgnoreCase)) { tl = attribute; break; }
                    }
                    if (tl == null) throw new InvalidOperationException("Block STK thiếu thuộc tính TL.");
                    if (textHeight <= 0 && tl.Height > 0) textHeight = tl.Height;
                    decimal mass = 0;
                    // ASSUMPTION stk-lisp-summary-dash-mass: a dash contributes no known mass.
                    if (!summary && tl.TextString.Trim() != "-" && !decimal.TryParse(tl.TextString, NumberStyles.Float, CultureInfo.CurrentCulture, out mass) &&
                        !decimal.TryParse(tl.TextString, NumberStyles.Float, CultureInfo.InvariantCulture, out mass))
                        throw new InvalidOperationException("Giá trị TL của block STK_UNIT không hợp lệ.");
                    items.Add(new Item { X = block.Position.X, Y = block.Position.Y, Summary = summary, Attribute = tl.ObjectId, Mass = mass });
                }
                if (items.Count == 0 || textHeight <= 0) throw new InvalidOperationException("Không tìm được block STK hợp lệ hoặc chiều cao chữ.");

                var groups = new List<List<Item>>();
                double tolerance = textHeight / 3.0;
                foreach (Item item in items)
                {
                    var group = groups.FirstOrDefault(g => Math.Abs(item.X - g[0].X) <= tolerance);
                    if (group == null) { group = new List<Item>(); groups.Add(group); }
                    group.Add(item);
                }
                int updated = 0;
                foreach (var group in groups.OrderBy(g => g[0].X))
                {
                    decimal sum = 0;
                    int rows = 0;
                    bool afterSummary = false;
                    foreach (Item item in group.OrderByDescending(i => i.Y))
                    {
                        if (!item.Summary)
                        {
                            if (afterSummary) { sum = 0; rows = 0; afterSummary = false; }
                            sum += item.Mass; rows++;
                        }
                        else
                        {
                            if (rows == 0) throw new InvalidOperationException("Block tổng không có dòng STK_UNIT phía trên trong lựa chọn.");
                            var attribute = (AttributeReference)transaction.GetObject(item.Attribute, OpenMode.ForWrite);
                            attribute.TextString = "TỔNG KHỐI LƯỢNG (kG): " + StkRoundingSettings.Format(sum, roundingDigits);
                            updated++;
                            afterSummary = true;
                        }
                    }
                }
                if (updated == 0) throw new InvalidOperationException("Không có block tổng STK_THKL trong lựa chọn.");
                transaction.Commit();
                editor.WriteMessage($"\nHA_STK: đã cập nhật {updated} block tổng.");
            }
        }
        catch (Exception ex) { editor.WriteMessage("\nHA_STK: chưa cập nhật tổng: " + ex.Message); }
    }

    // ASSUMPTION stk-lisp-summary-insert: retain existing update flow and add a single selected-row total.
    private static bool InsertWhenNoSummarySelected(Document document, SelectionSet selected, int digits)
    {
        decimal sum = 0m;
        int count = 0;
        bool hasSummary = false;
        using (var tr = document.Database.TransactionManager.StartTransaction())
        {
            foreach (ObjectId id in selected.GetObjectIds())
            {
                var block = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (block == null) continue;
                var definition = tr.GetObject(block.BlockTableRecord, OpenMode.ForRead) as BlockTableRecord;
                if (definition == null) continue;
                if (definition.Name.Equals(StkBlockNames.SharedStatisticsThickness, StringComparison.OrdinalIgnoreCase))
                {
                    hasSummary = true;
                    break;
                }
                if (!definition.Name.Equals(StkBlockNames.SharedStatisticsUnit, StringComparison.OrdinalIgnoreCase)) continue;
                bool found = false;
                foreach (ObjectId attributeId in block.AttributeCollection)
                {
                    var attribute = tr.GetObject(attributeId, OpenMode.ForRead) as AttributeReference;
                    if (attribute == null || !attribute.Tag.Equals("TL", StringComparison.OrdinalIgnoreCase)) continue;
                    decimal mass = 0m;
                    if (attribute.TextString.Trim() != "-" && !decimal.TryParse(attribute.TextString, NumberStyles.Float, CultureInfo.CurrentCulture, out mass) &&
                        !decimal.TryParse(attribute.TextString, NumberStyles.Float, CultureInfo.InvariantCulture, out mass))
                        throw new InvalidOperationException("Giá trị TL của block STK_UNIT không hợp lệ.");
                    sum += mass;
                    found = true;
                    break;
                }
                if (!found) throw new InvalidOperationException("Block STK thiếu thuộc tính TL.");
                count++;
            }
        }
        if (hasSummary || count == 0) return false;
        PromptPointResult point = document.Editor.GetPoint("\nChọn điểm chèn kết quả: ");
        if (point.Status != PromptStatus.OK) return true;
        using (document.LockDocument())
        {
            if (!StkBlockInserter.EnsureDefinitionFromStyleDrawing(document.Database,
                StkBlockNames.SharedStyleDrawingPath, StkBlockNames.SharedStatisticsThickness,
                out _, out _, out string error)) throw new InvalidOperationException(error);
            using (var tr = document.Database.TransactionManager.StartTransaction())
            {
                var blocks = (BlockTable)tr.GetObject(document.Database.BlockTableId, OpenMode.ForRead);
                var space = (BlockTableRecord)tr.GetObject(document.Database.CurrentSpaceId, OpenMode.ForWrite);
                if (!StkBlockInserter.TryInsertNamed(tr, blocks, space, StkBlockNames.SharedStatisticsThickness,
                    point.Value, StkScale.InitialInsertionScale, out BlockReference block))
                    throw new InvalidOperationException("Không tìm thấy block STK_THKL.");
                StkRowPlan.FillAttributes(tr, block, new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["TYPE"] = "", ["TL"] = "TỔNG KHỐI LƯỢNG (kG): " + StkRoundingSettings.Format(sum, digits)
                });
                tr.Commit();
            }
        }
        document.Editor.WriteMessage($"\nHA_STK: đã chèn tổng của {count} block STK_UNIT.");
        return true;
    }
}
