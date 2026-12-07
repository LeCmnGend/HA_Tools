using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace HA_STK;

// Initial reconstruction from the supplied TST2 example; validate against the original.
// ASSUMPTION stk-lisp-shape-summary: sorting, stock length and TST31 aggregation remain unverified.
internal static class StkShapeSummary
{
    private sealed class Totals { internal decimal Mass, Length, Area, Quantity; internal bool HasArea, HasLength, HasMass, HasQuantity; internal int Type; internal string Name; }

    internal static void Run(Document document, bool byLine = false)
    {
        var editor = document.Editor;
        var selected = editor.SelectImplied();
        if (selected.Status != PromptStatus.OK || selected.Value == null || selected.Value.Count == 0)
            selected = editor.GetSelection(new PromptSelectionOptions { MessageForAdding = "\nChọn các block thống kê STK_UNIT: " },
                new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "INSERT") }));
        if (selected.Status != PromptStatus.OK || selected.Value == null) return;
        try
        {
            int roundingDigits = StkRoundingSettings.Load().Summary;
            var groups = new Dictionary<string, Totals>(StringComparer.OrdinalIgnoreCase);
            var order = new List<string>();
            var seen = new Dictionary<Point3d, List<(Scale3d Scale, Dictionary<string, string> Fields)>>();
            int coincidentCount = 0;
            double textHeight = 0;
            bool mixedTextHeights = false;
            using (var tr = document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in selected.Value.GetObjectIds())
                {
                    var block = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (block == null) continue;
                    var definition = tr.GetObject(block.BlockTableRecord, OpenMode.ForRead) as BlockTableRecord;
                    if (definition == null || !definition.Name.Equals(StkBlockNames.SharedStatisticsUnit, StringComparison.OrdinalIgnoreCase)) continue;
                    var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    foreach (ObjectId aid in block.AttributeCollection)
                    {
                        var a = tr.GetObject(aid, OpenMode.ForRead) as AttributeReference;
                        if (a != null)
                        {
                            fields[a.Tag.Trim()] = a.TextString.Trim();
                            if (a.Tag.Trim().Equals("TL", StringComparison.OrdinalIgnoreCase) && a.Height > 0)
                            {
                                if (textHeight <= 0) textHeight = a.Height;
                                else if (Math.Abs(a.Height - textHeight) > 1e-8 * Math.Max(a.Height, textHeight)) mixedTextHeights = true;
                            }
                        }
                    }
                    // ASSUMPTION stk-lisp-summary-exact-duplicate: warn but retain uncertain duplicates.
                    if (!seen.TryGetValue(block.Position, out var atPoint))
                        seen.Add(block.Position, atPoint = new List<(Scale3d, Dictionary<string, string>)>());
                    if (atPoint.Any(previous => previous.Scale.Equals(block.ScaleFactors) &&
                        previous.Fields.Count == fields.Count && previous.Fields.All(pair =>
                            fields.TryGetValue(pair.Key, out string value) && string.Equals(pair.Value, value, StringComparison.Ordinal))))
                        coincidentCount++;
                    atPoint.Add((block.ScaleFactors, fields));
                    if (!fields.TryGetValue("SHOW", out string name) || string.IsNullOrWhiteSpace(name) ||
                        !fields.TryGetValue("TL", out string massText) || !fields.TryGetValue("TCD", out string lengthText))
                        throw new InvalidOperationException("Block thiếu loại thép hoặc có TL/TCD không hợp lệ.");
                    // ASSUMPTION stk-lisp-summary-dash-mass: retain dash-valued bolt mass as unavailable.
                    bool hasMass = TryNumber(fields, "TL", out decimal mass);
                    if (!hasMass && massText.Trim() != "-")
                        throw new InvalidOperationException("Block có TL không hợp lệ.");
                    // ASSUMPTION stk-lisp-summary-dash-length: a dash means no available length.
                    bool hasLength = TryNumber(fields, "TCD", out decimal length);
                    if (!hasLength && lengthText.Trim() != "-")
                        throw new InvalidOperationException("Block thiếu loại thép hoặc có TL/TCD không hợp lệ.");
                    if (!fields.TryGetValue("TYPE", out string typeText) || !int.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int type))
                        throw new InvalidOperationException("Block thiếu mã TYPE hợp lệ; không thể sắp xếp loại thép.");
                    // ASSUMPTION stk-lisp-plate-summary-thickness: group plate/area rows by their final size.
                    // Other same-name sections remain separate by type (stk-lisp-summary-type-key).
                    string groupName = name;
                    string key = type.ToString(CultureInfo.InvariantCulture) + "\0" + name;
                    decimal boltQuantity = 0m, boltLength = 0m;
                    bool hasBoltLength = type == 13 && TryNumber(fields, "DAI", out boltLength);
                    bool hasBoltQuantity = byLine && hasBoltLength && TryNumber(fields, "SLA", out boltQuantity);
                    // ASSUMPTION stk-lisp-table-bolt-length: the table distinguishes bolt lengths too.
                    if (hasBoltLength && (!byLine || hasBoltQuantity))
                    {
                        string lengthValue = boltLength.ToString("0.############################", CultureInfo.InvariantCulture);
                        key += "\0" + lengthValue;
                        groupName = name + "-" + lengthValue + (byLine ? "" : " (CK)");
                    }
                    if ((type == 12 || type == 98) && TryPlateThickness(name, out decimal thickness))
                    {
                        string thicknessText = thickness.ToString("0.############################", CultureInfo.InvariantCulture);
                        key = "PLATE\0" + thicknessText;
                        groupName = "THÉP BẢN " + thicknessText + "mm";
                    }
                    if (!groups.TryGetValue(key, out Totals total)) { groups.Add(key, total = new Totals { Type = type, Name = groupName }); order.Add(key); }
                    if (hasMass) { total.Mass += mass; total.HasMass = true; }
                    if (hasLength) { total.Length += length; total.HasLength = true; }
                    if (TryNumber(fields, "TDT", out decimal area)) { total.Area += area; total.HasArea = true; }
                    if (hasBoltQuantity) { total.Quantity += boltQuantity; total.HasQuantity = true; }
                }
                tr.Commit();
            }
            if (groups.Count == 0) { editor.WriteMessage("\nHA_STK: không có block STK_UNIT trong lựa chọn."); return; }
            if (coincidentCount > 0)
                editor.WriteMessage($"\nHA_STK: có {coincidentCount} block cùng vị trí và dữ liệu; vẫn giữ trong kết quả, cần kiểm tra block trùng.");
            if (mixedTextHeights)
                editor.WriteMessage("\nHA_STK: chiều cao chữ trong lựa chọn không đồng nhất; bảng dùng chiều cao đầu tiên.");
            // ASSUMPTION stk-lisp-summary-text-scale: use the first observed TL attribute height.
            double scale = textHeight > 0 ? textHeight / 2.5 : 1.0;
            var point = editor.GetPoint("\nChọn điểm chèn kết quả: ");
            if (point.Status != PromptStatus.OK) return;
            if (byLine)
            {
                DrawLines(document, point.Value, groups, order, roundingDigits, scale);
                editor.WriteMessage($"\nHA_STK: đã tạo tổng hợp {groups.Count} loại thép.");
                return;
            }
            using (document.LockDocument())
            using (var tr = document.Database.TransactionManager.StartTransaction())
            {
                var space = (BlockTableRecord)tr.GetObject(document.Database.CurrentSpaceId, OpenMode.ForWrite);
                var styles = (TextStyleTable)tr.GetObject(document.Database.TextStyleTableId, OpenMode.ForRead);
                var layers = (LayerTable)tr.GetObject(document.Database.LayerTableId, OpenMode.ForRead);
                if (!styles.Has("KCS_SMTEXT") || !layers.Has("KCS_THONGKE"))
                    throw new InvalidOperationException("Thiếu layer KCS_THONGKE hoặc text style KCS_SMTEXT.");
                Point3d P(double x, double y) => new Point3d(point.Value.X + x * scale, point.Value.Y - y * scale, point.Value.Z);
                void LineAt(double x1, double y1, double x2, double y2)
                {
                    var line = new Line(P(x1, y1), P(x2, y2));
                    line.SetDatabaseDefaults(); line.Layer = "KCS_THONGKE";
                    space.AppendEntity(line); tr.AddNewlyCreatedDBObject(line, true);
                }
                void TextAt(double x, double y, string value, double height, bool left, short color)
                {
                    var text = new DBText(); text.SetDatabaseDefaults();
                    text.Layer = "KCS_THONGKE"; text.TextStyleId = styles["KCS_SMTEXT"];
                    text.TextString = value; text.Height = height * scale; text.WidthFactor = height == 4.5 ? 1 : 0.75;
                    text.ColorIndex = color; text.HorizontalMode = left ? TextHorizontalMode.TextLeft : TextHorizontalMode.TextCenter;
                    text.VerticalMode = TextVerticalMode.TextVerticalMid;
                    space.AppendEntity(text); tr.AddNewlyCreatedDBObject(text, true);
                    text.AlignmentPoint = P(x, y); text.AdjustAlignment(document.Database);
                }
                double bottom = 22 + 7 * (groups.Count + 1);
                LineAt(0, 0, 198.5, 0); LineAt(0, 0, 0, bottom); LineAt(198.5, 0, 198.5, bottom);
                LineAt(0, 12, 198.5, 12); LineAt(0, 22, 198.5, 22);
                double[] boundaries = { 0, 48.5, 78.5, 108.5, 138.5, 168.5, 198.5 };
                for (int c = 1; c < boundaries.Length - 1; c++) LineAt(boundaries[c], 12, boundaries[c], bottom - 7);
                for (int r = 1; r <= groups.Count + 1; r++) LineAt(0, 22 + 7 * r, 198.5, 22 + 7 * r);
                TextAt(99.25, 6, "BẢNG TỔNG HỢP THÉP HÌNH", 4.5, false, 4);
                string[] headers = { "LOẠI THÉP", "DIỆN TÍCH (m2)", "KHỐI LƯỢNG (KG)", "CHIỀU DÀI (m)", "SỐ LƯỢNG", "SỐ CÂY" };
                for (int c = 0; c < headers.Length; c++) TextAt((boundaries[c] + boundaries[c + 1]) / 2, 17, headers[c], 2.5, false, 256);
                decimal massSum = 0; int row = 0;
                foreach (string key in order.OrderBy(key => groups[key].Type).ThenBy(key => groups[key].Name, StringComparer.OrdinalIgnoreCase))
                {
                    Totals t = groups[key]; massSum += t.Mass;
                    string[] cells = { t.Name, t.HasArea ? t.Area.ToString("0.############################", CultureInfo.InvariantCulture) : "-", t.HasMass ? StkRoundingSettings.Format(t.Mass, roundingDigits) : "-", t.HasLength ? t.Length.ToString("0.############################", CultureInfo.InvariantCulture) : "-", "-", t.HasLength ? Math.Ceiling(t.Length / 6m).ToString(CultureInfo.InvariantCulture) : "-" };
                    for (int c = 0; c < cells.Length; c++) TextAt((boundaries[c] + boundaries[c + 1]) / 2, 25.5 + 7 * row, cells[c], 2.5, false, 256);
                    row++;
                }
                TextAt(2, 25.5 + 7 * row, "TỔNG HỢP KHỐI LƯỢNG : " + StkRoundingSettings.Format(massSum, roundingDigits) + " (KG)", 2.5, true, 256);
                tr.Commit();
            }
            editor.WriteMessage($"\nHA_STK: đã tạo bảng tổng hợp {groups.Count} loại thép.");
        }
        catch (Exception ex) { editor.WriteMessage("\nHA_STK: không tạo được bảng tổng hợp: " + ex.Message); }
    }

    private static void DrawLines(Document document, Point3d point, Dictionary<string, Totals> groups, List<string> order, int roundingDigits, double scale)
    {
        using (document.LockDocument())
        using (var tr = document.Database.TransactionManager.StartTransaction())
        {
            var db = document.Database;
            var space = (BlockTableRecord)tr.GetObject(db.CurrentSpaceId, OpenMode.ForWrite);
            var layers = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            var styles = (TextStyleTable)tr.GetObject(db.TextStyleTableId, OpenMode.ForRead);
            if (!layers.Has("KCS_BORDER") || !layers.Has("KCS_THONGKE") || !styles.Has("KCS_SMTEXT"))
                throw new InvalidOperationException("Thiếu layer hoặc text style của bảng STK.");
            Point3d P(double x, double y) => new Point3d(point.X + x * scale, point.Y - y * scale, point.Z);
            void Edge(double x1, double y1, double x2, double y2)
            {
                var line = new Line(P(x1, y1), P(x2, y2)); line.SetDatabaseDefaults(); line.Layer = "KCS_BORDER";
                space.AppendEntity(line); tr.AddNewlyCreatedDBObject(line, true);
            }
            void Write(int row, string value)
            {
                var text = new DBText(); text.SetDatabaseDefaults(); text.Layer = "KCS_THONGKE";
                text.TextStyleId = styles["KCS_SMTEXT"]; text.Height = 2.5 * scale; text.WidthFactor = 0.75;
                text.Position = P(1, 5 + row * 6); text.TextString = value;
                space.AppendEntity(text); tr.AddNewlyCreatedDBObject(text, true);
            }
            double bottom = 7 + groups.Count * 6;
            Edge(0, 0, 198.5, 0); Edge(0, bottom, 198.5, bottom);
            Edge(0, 0, 0, bottom); Edge(198.5, 0, 198.5, bottom);
            decimal sum = groups.Values.Sum(t => t.Mass);
            Write(0, "TỔNG HỢP KHỐI LƯỢNG (KG): " + StkRoundingSettings.Format(sum, roundingDigits));
            int row = 1;
            foreach (string key in order.OrderBy(key => groups[key].Type).ThenBy(key => groups[key].Name, StringComparer.OrdinalIgnoreCase))
            {
                Totals t = groups[key];
                // ASSUMPTION stk-lisp-line-summary-special-types: use recovered special-type labels.
                if (t.Type == 13 && t.HasQuantity)
                {
                    Write(row++, "TỔNG SỐ LƯỢNG BU LÔNG " + t.Name + " (CK): " + t.Quantity.ToString("0.###", CultureInfo.InvariantCulture));
                    continue;
                }
                if ((t.Type == 12 || t.Type == 98) && t.HasArea && t.Name.StartsWith("THÉP BẢN ", StringComparison.Ordinal))
                {
                    Write(row++, "TỔNG DIỆN TÍCH " + t.Name + " (m2): " + t.Area.ToString("0.############################", CultureInfo.InvariantCulture) +
                        ";   TỔNG KHỐI LƯỢNG " + t.Name + " (KG): " + (t.HasMass ? StkRoundingSettings.Format(t.Mass, roundingDigits) : "-"));
                    continue;
                }
                Write(row++, "TỔNG CHIỀU DÀI " + t.Name + " (m): " + (t.HasLength ? t.Length.ToString("0.############################", CultureInfo.InvariantCulture) : "-") +
                    ";   TỔNG KHỐI LƯỢNG " + t.Name + " (KG): " + (t.HasMass ? StkRoundingSettings.Format(t.Mass, roundingDigits) : "-"));
            }
            tr.Commit();
        }
    }

    private static bool TryNumber(Dictionary<string, string> values, string tag, out decimal number)
    {
        number = 0;
        return values.TryGetValue(tag, out string text) &&
            (decimal.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out number) ||
             decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number));
    }

    private static bool TryPlateThickness(string designation, out decimal thickness)
    {
        thickness = 0m;
        int separator = Math.Max(designation.LastIndexOf('x'), designation.LastIndexOf('X'));
        if (separator < 0 || separator == designation.Length - 1) return false;
        string value = designation.Substring(separator + 1).Trim();
        return (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out thickness) ||
            decimal.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out thickness)) && thickness >= 0;
    }
}
