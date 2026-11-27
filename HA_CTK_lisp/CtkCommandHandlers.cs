using System;
using System.Collections.Generic;
using DataTable = System.Data.DataTable;
using System.Globalization;
using System.IO;
using System.Reflection;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Forms = System.Windows.Forms;

namespace HA_CTK
{
    internal static class CtkCommandHandlers
    {
        internal static void ImportCtk()
        {
            string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "CTK Export.txt");
            if (!File.Exists(path))
            {
                Forms.MessageBox.Show("Không tìm thấy file xuất ra!", "");
                return;
            }
            ImportCtkFile(path);
        }
        internal static void CtkMain()
        {
            string filePath;
            using (var dialog = new Forms.OpenFileDialog
            {
                Title = "Select a CTK 6 file",
                Filter = "CTK ver 6.0 File (*.tk6)|*.tk6",
                CheckFileExists = true
            })
            {
                if (dialog.ShowDialog() != Forms.DialogResult.OK)
                    return;
                filePath = dialog.FileName;
            }
            ImportCtkFile(filePath);
        }

        private static void ImportCtkFile(string filePath)
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var editor = document.Editor;

            var rows = new List<ThongKeInfo> { default(ThongKeInfo) };
            int lineNumber = 0;
            try
            {
                foreach (string line in File.ReadLines(filePath))
                {
                    lineNumber++;
                    if (string.IsNullOrEmpty(line))
                        continue;

                    var row = new ThongKeInfo();
                    row.Set_from_String(line);
                    rows.Add(row);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is FormatException || ex is InvalidCastException || ex is OverflowException)
            {
                editor.WriteMessage($"\nHA_CTK: import failed at line {lineNumber}: {ex.Message}");
                return;
            }

            CtkStatistics.TK_List = rows.ToArray();
            CtkStatistics.TK_Num = rows.Count - 1;
            editor.WriteMessage($"\nHA_CTK: imported {CtkStatistics.TK_Num} records.");
            var point = editor.GetPoint("\nChon diem chen bang thong ke: ");
            if (point.Status != PromptStatus.OK)
                return;

            try
            {
                CtkBlockDrawing.Draw(document.Database, point.Value, rows);
                editor.WriteMessage($"\nHA_CTK: da chen {rows.Count - 1} dong thong ke.");
            }
            catch (Exception ex)
            {
                editor.WriteMessage($"\nHA_CTK: khong the chen bang: {ex.Message}");
            }
        }
        internal static void AdjustStatistics()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var options = new PromptSelectionOptions { MessageForAdding = "\nChon cac block dong thong ke can hieu chinh: " };
            var filter = new SelectionFilter(new[] { new TypedValue(0, "INSERT") });
            var selected = document.Editor.SelectImplied();
            if (selected.Status != PromptStatus.OK || selected.Value.Count == 0)
                selected = document.Editor.GetSelection(options, filter);
            if (selected.Status != PromptStatus.OK) return;
            var ids = StatisticsBlocks(document.Database, selected.Value.GetObjectIds());
            if (ids.Count == 0) return;
            try
            {
                if (CtkAdjustTest.Edit(document.Database, ids.ToArray()))
                    document.Editor.WriteMessage("\nHA_CTK: da hieu chinh block; dong tong hop chua tu cap nhat.");
            }
            catch (Exception ex) { document.Editor.WriteMessage("\nHA_CTK: khong the hieu chinh: " + ex.Message); }
        }
        internal static void TongHopThep()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var selection = document.Editor.GetSelection(new SelectionFilter(new[] { new TypedValue(0, "INSERT") }));
            if (selection.Status != PromptStatus.OK)
            {
                document.Editor.WriteMessage("\nThank you for using!!! SM. Hồ Việt Hùng");
                return;
            }
            var masses = new SortedDictionary<int, decimal>();
            var points = new List<Point3d>();
            int duplicates = 0;
            decimal lastTextHeight = 0m;
            try
            {
                using (var transaction = document.Database.TransactionManager.StartTransaction())
                {
                    foreach (ObjectId id in selection.Value.GetObjectIds())
                    {
                        var block = (BlockReference)transaction.GetObject(id, OpenMode.ForRead);
                        var definition = (BlockTableRecord)transaction.GetObject(block.BlockTableRecord, OpenMode.ForRead);
                        if (!definition.Name.StartsWith("TK_", StringComparison.Ordinal)) continue;
                        int diameter = 0;
                        decimal mass = 0;
                        foreach (ObjectId attributeId in block.AttributeCollection)
                        {
                            var attribute = (AttributeReference)transaction.GetObject(attributeId, OpenMode.ForRead);
                            lastTextHeight = new decimal(attribute.Height);
                            if (attribute.Tag == "DK") diameter = Convert.ToInt32(Math.Round(Microsoft.VisualBasic.Conversion.Val(attribute.TextString)));
                            if (attribute.Tag == "TL") mass = new decimal(Microsoft.VisualBasic.Conversion.Val(attribute.TextString));
                        }
                        bool duplicate = false;
                        foreach (var point in points)
                            if (Math.Abs(block.Position.X - point.X) < 0.2 * Convert.ToDouble(lastTextHeight) && Math.Abs(block.Position.Y - point.Y) < 0.2 * Convert.ToDouble(lastTextHeight)) { duplicate = true; break; }
                        if (duplicate) { duplicates++; continue; }
                        points.Add(block.Position);
                        masses.TryGetValue(diameter, out decimal previous);
                        masses[diameter] = checked(previous + mass);
                    }
                    transaction.Commit();
                }
                if (masses.Count > 0 && lastTextHeight > 0m)
                {
                    var insertion = document.Editor.GetPoint("\nChọn điểm chèn kết quả: ");
                    if (insertion.Status == PromptStatus.OK)
                    {
                        var settings = HaCtkSettings.Load(@"C:\HA_TOOL\HA_CONFIG\HA_Config.txt");
                        DrawThtSummary(document.Database, insertion.Value, masses, lastTextHeight, settings, duplicates);
                    }
                }
                document.Editor.WriteMessage("\nThank you for using!!! SM. Hồ Việt Hùng");
            }
            // DSG evidence: TongHopThep catches and routes the exception to
            // clsFunc.WPF_MsgBox_Error("Lỗi: " + ex.Message, "").
            catch (Exception ex)
            {
                Forms.MessageBox.Show("Lỗi: " + ex.Message, "", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error);
            }
        }
        private static void DrawThtSummary(Database db, Point3d point, SortedDictionary<int, decimal> masses, decimal height, HaCtkSettings settings, int duplicates)
        {
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var blocks = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var space = (BlockTableRecord)tr.GetObject(blocks[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                var styles = (TextStyleTable)tr.GetObject(db.TextStyleTableId, OpenMode.ForRead);
                ObjectId style = styles[settings.TextStyle];
                void TextLeft(double x, double y, string value)
                {
                    var text = new DBText();
                    text.SetDatabaseDefaults(db); text.Layer = settings.TextSummaryLayer; text.TextStyleId = style;
                    text.Position = new Point3d(x, y, 0); text.Height = Convert.ToDouble(height); text.WidthFactor = 0.7; text.TextString = value;
                    space.AppendEntity(text); tr.AddNewlyCreatedDBObject(text, true);
                }
                double h = Convert.ToDouble(height);
                TextLeft(point.X + 2 * h / 2.5, point.Y - 4.3 * h / 2.5, "KLCT: (kG)");
                if (masses.Count > 10)
                    throw new InvalidDataException("THT gốc chỉ có 10 ô đường kính.");
                int index = 0;
                foreach (var pair in masses)
                {
                    int column = index % 5;
                    double y = masses.Count < 6
                        ? point.Y - 7.4 * h / 2.5
                        : (index < 5 ? point.Y - 4.3 * h / 2.5 : point.Y - 8.3 * h / 2.5);
                    string separator = pair.Key >= 10 ? ": " : " : ";
                    string value = "%%c" + pair.Key + separator + Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Math.Round(pair.Value, settings.SummaryRoundingDigits)).Trim();
                    TextLeft(point.X + (20 + column * 22) * h / 2.5, y, value);
                    index++;
                }
                tr.Commit();
            }
            if (duplicates > 0)
                // DSG evidence uses WPF_MsgBox_Thongbao with an empty title.
                Forms.MessageBox.Show("Có " + duplicates + " Block thống kê bị trùng và đã được loại ra khỏi kết quả!", "", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Information);
        }
        internal static void TongHopThep2() => PreviewDiameterTotals("THT22");
        internal static void TongHopThep3() => PreviewDiameterTotals("THT33");

        private static void PreviewDiameterTotals(string commandName)
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var selection = document.Editor.GetSelection(new SelectionFilter(new[] { new TypedValue(0, "INSERT") }));
            if (selection.Status != PromptStatus.OK)
            {
                document.Editor.WriteMessage(commandName == "THT22"
                    ? "\nThank you for using!!! SM. Hồ Việt Hùng"
                    : "\nThanks for using!  KetcauSoft.com");
                return;
            }
            var groups = new SortedDictionary<int, (decimal mass, decimal length)>();
            var positions = new List<Point3d>();
            decimal textHeight = 0m;
            int duplicates = 0;
            try
            {
                using (var transaction = document.Database.TransactionManager.StartTransaction())
                {
                    foreach (ObjectId id in selection.Value.GetObjectIds())
                    {
                        var block = (BlockReference)transaction.GetObject(id, OpenMode.ForRead);
                        var definition = (BlockTableRecord)transaction.GetObject(block.BlockTableRecord, OpenMode.ForRead);
                        if (!definition.Name.StartsWith("TK_", StringComparison.Ordinal)) continue;
                        int diameter = 0;
                        decimal mass = 0, length = 0;
                        foreach (ObjectId attributeId in block.AttributeCollection)
                        {
                            var attribute = (AttributeReference)transaction.GetObject(attributeId, OpenMode.ForRead);
                            textHeight = new decimal(attribute.Height);
                            if (attribute.Tag == "DK") diameter = Convert.ToInt32(Math.Round(Microsoft.VisualBasic.Conversion.Val(attribute.TextString)));
                            else if (attribute.Tag == "TL") mass = new decimal(Microsoft.VisualBasic.Conversion.Val(attribute.TextString));
                            else if (attribute.Tag == "DT") length = new decimal(Microsoft.VisualBasic.Conversion.Val(attribute.TextString));
                        }
                        bool duplicate = false;
                        foreach (Point3d previousPoint in positions)
                            if (Math.Abs(block.Position.X - previousPoint.X) < 0.2 * Convert.ToDouble(textHeight) &&
                                Math.Abs(block.Position.Y - previousPoint.Y) < 0.2 * Convert.ToDouble(textHeight))
                            { duplicate = true; break; }
                        if (duplicate) { duplicates++; continue; }
                        positions.Add(block.Position);
                        groups.TryGetValue(diameter, out var previous);
                        groups[diameter] = (checked(previous.mass + mass), checked(previous.length + length));
                    }
                    transaction.Commit();
                }
                var settings = HaCtkSettings.Load(@"C:\HA_TOOL\HA_CONFIG\HA_Config.txt");
                decimal factor = 1m + settings.SteelWastePercent / 100m;
                if (groups.Count > 0 && textHeight > 0m)
                {
                    var point = document.Editor.GetPoint("\nChọn điểm chèn kết quả: ");
                    if (point.Status == PromptStatus.OK)
                    {
                        if (commandName == "THT22") DrawTht2(document.Database, point.Value, groups, textHeight, factor, settings);
                        else DrawTht3(document.Database, point.Value, groups, textHeight, factor, settings);
                        if (duplicates > 0)
                            // DSG evidence uses WPF_MsgBox_Thongbao with an empty title.
                            Forms.MessageBox.Show("Có " + duplicates + " Block thống kê bị trùng và đã được loại ra khỏi kết quả!", "", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Information);
                    }
                }
                document.Editor.WriteMessage(commandName == "THT22"
                    ? "\nThank you for using!!! SM. Hồ Việt Hùng"
                    : "\nThanks for using!  KetcauSoft.com");
            }
            catch (Exception ex) { document.Editor.WriteMessage("\nHA_CTK: khong the doc thong ke " + commandName + ": " + ex.Message); }
        }
        private static void DrawTht2(Database db, Point3d point, SortedDictionary<int, (decimal mass, decimal length)> groups, decimal height, decimal factor, HaCtkSettings settings)
        {
            double h = Convert.ToDouble(height);
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var blocks = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var space = (BlockTableRecord)tr.GetObject(blocks[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                var styles = (TextStyleTable)tr.GetObject(db.TextStyleTableId, OpenMode.ForRead);
                ObjectId style = styles[settings.TextStyle];
                double width = 189 * h / 2.5;
                double bottom = point.Y - 2 * groups.Count * h - 1.5 * h / 2.5;
                var corners = new[] { new Point2d(point.X, point.Y), new Point2d(point.X + width, point.Y), new Point2d(point.X + width, bottom), new Point2d(point.X, bottom), new Point2d(point.X, point.Y) };
                var border = new Polyline();
                border.SetDatabaseDefaults(db); border.Layer = settings.BorderLayer;
                for (int i = 0; i < corners.Length; i++) border.AddVertexAt(i, corners[i], 0, 0, 0);
                space.AppendEntity(border); tr.AddNewlyCreatedDBObject(border, true);
                int row = 0;
                foreach (var group in groups)
                {
                    row++;
                    string text = "- TRỌNG LƯỢNG THÉP CÓ ĐƯỜNG KÍNH %%c" + group.Key;
                    if (group.Key > 8)
                        text += " (" + checked((int)Math.Ceiling(Convert.ToDouble(group.Value.length * factor) / 11.7)) + " CÂY)";
                    text += "; CHIỀU DÀI = " + Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Math.Round(group.Value.length, settings.SummaryRoundingDigits)) + " m";
                    text += " = " + Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Math.Round(group.Value.mass * factor, settings.SummaryRoundingDigits)) + " kg";
                    var label = new DBText();
                    label.SetDatabaseDefaults(db); label.Layer = settings.StatisticsLayer; label.TextStyleId = style;
                    label.Position = new Point3d(point.X + 2 * h / 2.5, point.Y - 2 * h * row, 0);
                    label.Height = h; label.WidthFactor = 0.7; label.TextString = text;
                    space.AppendEntity(label); tr.AddNewlyCreatedDBObject(label, true);
                }
                tr.Commit();
            }
        }
        private static void DrawTht3(Database db, Point3d point, SortedDictionary<int, (decimal mass, decimal length)> groups, decimal height, decimal factor, HaCtkSettings settings)
        {
            double h = Convert.ToDouble(height), unit = h / 2.5;
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var blocks = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var space = (BlockTableRecord)tr.GetObject(blocks[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                var styles = (TextStyleTable)tr.GetObject(db.TextStyleTableId, OpenMode.ForRead);
                ObjectId style = styles[settings.TextStyle];
                Point3d P(double x, double y) => new Point3d(point.X + x * unit, point.Y - y * unit, 0);
                void LineAt(double x1, double y1, double x2, double y2)
                {
                    var line = new Line(P(x1, y1), P(x2, y2));
                    line.SetDatabaseDefaults(db); line.Layer = settings.StatisticsLayer;
                    space.AppendEntity(line); tr.AddNewlyCreatedDBObject(line, true);
                }
                void TextAt(double x, double y, string value, double textHeight, string layer, bool middle, double width, short color = 256)
                {
                    var text = new DBText();
                    text.SetDatabaseDefaults(db); text.Layer = layer; text.TextStyleId = style;
                    text.TextString = value; text.Height = textHeight; text.WidthFactor = width; text.ColorIndex = color;
                    text.HorizontalMode = TextHorizontalMode.TextCenter;
                    if (middle) text.VerticalMode = TextVerticalMode.TextVerticalMid;
                    space.AppendEntity(text); tr.AddNewlyCreatedDBObject(text, true);
                    text.AlignmentPoint = P(x, y); text.AdjustAlignment(db);
                }
                var header = new Polyline();
                header.SetDatabaseDefaults(db); header.Layer = settings.StatisticsLayer;
                var headerCorners = new[] { P(0, 0), P(120, 0), P(120, 12), P(0, 12), P(0, 0) };
                for (int i = 0; i < headerCorners.Length; i++) header.AddVertexAt(i, new Point2d(headerCorners[i].X, headerCorners[i].Y), 0, 0, 0);
                space.AppendEntity(header); tr.AddNewlyCreatedDBObject(header, true);
                foreach (int x in new[] { 0, 30, 60, 90, 120 }) LineAt(x, 12, x, 22 + 7 * groups.Count);
                for (int i = 0; i <= groups.Count; i++) LineAt(0, 22 + 7 * i, 120, 22 + 7 * i);
                TextAt(60, 8.32, "BẢNG TỔNG HỢP CỐT THÉP", 4.5 * unit, settings.StatisticsLayer, false, 1, 4);
                TextAt(15, 18.25, "ĐƯỜNG KÍNH (mm)", h, settings.StatisticsLayer, false, 0.7);
                TextAt(45, 18.25, "TRỌNG LƯỢNG (kG)", h, settings.StatisticsLayer, false, 0.7);
                TextAt(75, 18.25, "CHIỀU DÀI (m)", h, settings.StatisticsLayer, false, 0.7);
                TextAt(105, 18.25, "SỐ CÂY", h, settings.StatisticsLayer, false, 0.7);
                int row = 0;
                foreach (var group in groups)
                {
                    double y = 26.75 + 7 * row++;
                    TextAt(15, y, group.Key.ToString(), h, settings.StatisticsLayer, true, 0.75);
                    TextAt(45, y, Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Math.Round(group.Value.mass * factor, settings.SummaryRoundingDigits)), h, settings.StatisticsLayer, true, 0.75);
                    TextAt(75, y, Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Math.Round(group.Value.length, settings.SummaryRoundingDigits)), h, settings.StatisticsLayer, true, 0.75);
                    if (group.Key > 8)
                        TextAt(105, y, Math.Ceiling(Convert.ToDouble(group.Value.length * factor) / 11.7).ToString(), h, settings.StatisticsLayer, true, 0.75);
                }
                tr.Commit();
            }
        }
        internal static void TongHopCotDai()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var selection = document.Editor.GetSelection(new SelectionFilter(new[] { new TypedValue(0, "INSERT") }));
            if (selection.Status != PromptStatus.OK) return;
            int count = 0, duplicates = 0;
            var groups = new Dictionary<(int type, int diameter, int l1, int l2, int m), int>();
            var positions = new List<Point3d>();
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in selection.Value.GetObjectIds())
                {
                    var block = (BlockReference)transaction.GetObject(id, OpenMode.ForRead);
                    var definition = (BlockTableRecord)transaction.GetObject(block.BlockTableRecord, OpenMode.ForRead);
                    if (definition.Name != "TK_4" && definition.Name != "TK_14") continue;
                    count++;
                    var fields = new Dictionary<string, string>(StringComparer.Ordinal);
                    double textHeight = 0;
                    foreach (ObjectId attributeId in block.AttributeCollection)
                    {
                        var attribute = (AttributeReference)transaction.GetObject(attributeId, OpenMode.ForRead);
                        fields[attribute.Tag] = attribute.TextString;
                        textHeight = attribute.Height;
                    }
                    if (!fields.ContainsKey("DK") || !fields.ContainsKey("SLA") || !fields.ContainsKey("L2") || !fields.ContainsKey("M") || (definition.Name == "TK_14" && !fields.ContainsKey("L1"))) continue;
                    var position = block.Position;
                    bool duplicate = false;
                    foreach (var previous in positions)
                        if (Math.Abs(position.X - previous.X) < 0.2 * textHeight && Math.Abs(position.Y - previous.Y) < 0.2 * textHeight) { duplicate = true; break; }
                    if (duplicate) { duplicates++; continue; }
                    positions.Add(position);
                    int Read(string tag) => Convert.ToInt32(Math.Round(Microsoft.VisualBasic.CompilerServices.Conversions.ToDouble(fields[tag])));
                    var key = (definition.Name == "TK_4" ? 3 : 13, Read("DK"), definition.Name == "TK_14" ? Read("L1") : 0, Read("L2"), Read("M"));
                    groups.TryGetValue(key, out int quantity);
                    groups[key] = checked(quantity + Read("SLA"));
                }
                transaction.Commit();
            }
            if (groups.Count == 0) { document.Editor.WriteMessage("\nHA_CTK: khong co cot dai hop le."); return; }
            var insertion = document.Editor.GetPoint("\nChọn điểm chèn kết quả: ");
            if (insertion.Status != PromptStatus.OK) return;
            var entries = new List<KeyValuePair<(int type, int diameter, int l1, int l2, int m), int>>(groups);
            // shortcut: sort priority and tie handling need further comparison with D1C.
            entries.Sort((a, b) => { int c = b.Key.type.CompareTo(a.Key.type); if (c == 0) c = a.Key.l2.CompareTo(b.Key.l2); if (c == 0) c = a.Key.l1.CompareTo(b.Key.l1); return c; });
            var rows = new List<ThongKeInfo> { new ThongKeInfo(), new ThongKeInfo { A_Symbol = 1, B_Name = "TH CỐT ĐAI", E_SL = 1 } };
            foreach (var entry in entries)
                if (entry.Value != 0) rows.Add(new ThongKeInfo { A_Symbol = 2, B_Name = (rows.Count - 1).ToString(), C_Type = entry.Key.type, D_Fi = entry.Key.diameter, E_SL = entry.Value, F_L1 = entry.Key.l1, G_L2 = entry.Key.l2, M_M = entry.Key.m });
            using (document.LockDocument()) CtkBlockDrawing.Draw(document.Database, insertion.Value, rows);
            document.Editor.WriteMessage($"\nHA_CTK: da doc {count} block, loai {duplicates} block trung, ve {rows.Count - 2} nhom cot dai.");
        }
        internal static void TongHopLai()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var options = new PromptSelectionOptions { MessageForAdding = "\nChọn các thống kê: " };
            var selection = document.Editor.GetSelection(options, new SelectionFilter(new[] { new TypedValue(0, "INSERT") }));
            if (selection.Status != PromptStatus.OK || selection.Value.Count == 0) return;
            try
            {
                var settings = HaCtkSettings.Load(@"C:\HA_TOOL\HA_CONFIG\HA_Config.txt");
                int updated = CtkSummaryWriter.UpdateSummaries(document, selection.Value.GetObjectIds(), settings);
                document.Editor.WriteMessage($"\nHA_CTK: đã cập nhật {updated} block tổng hợp.");
            }
            catch (Exception ex)
            {
                document.Editor.WriteMessage("\nHA_CTK: không thể phân nhóm: " + ex.Message);
            }
        }
        internal static void ChenThongKe()
        {
            try { CtkMainForm.Show(); }
            catch (Exception ex)
            {
                Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nHA_CTK: khong mo duoc form thong ke: " + ex.Message);
            }
        }
        internal static void HieuChinhThongKe2()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var options = new PromptSelectionOptions { MessageForAdding = "\nChon cac block dong thong ke can hieu chinh: " };
            var selected = document.Editor.SelectImplied();
            if (selected.Status != PromptStatus.OK || selected.Value.Count == 0)
                selected = document.Editor.GetSelection(options, new SelectionFilter(new[] { new TypedValue(0, "INSERT") }));
            if (selected.Status != PromptStatus.OK) return;
            var ids = StatisticsBlocks(document.Database, selected.Value.GetObjectIds());
            if (ids.Count == 0) return;
            if (ids.Count == 1)
            {
                try
                {
                    if (!CanPrepareSingleCtm(document.Database, ids[0])) return;
                    CtkMainForm.Show(document.Database, ids[0]);
                }
                catch (Exception ex) { document.Editor.WriteMessage("\nHA_CTK: khong the doc block: " + ex.Message); return; }
                return;
            }
            try
            {
                if (CtkAdjustTest.Edit(document.Database, ids.ToArray(), ctm: true))
                    document.Editor.WriteMessage("\nHA_CTK: da hieu chinh cac block.");
            }
            catch (Exception ex) { document.Editor.WriteMessage("\nHA_CTK: khong the hieu chinh: " + ex.Message); }
        }
        private static bool CanPrepareSingleCtm(Database db, ObjectId id)
        {
            using (var tr = db.TransactionManager.StartTransaction())
            {
                var block = (BlockReference)tr.GetObject(id, OpenMode.ForRead);
                var definition = (BlockTableRecord)tr.GetObject(block.BlockTableRecord, OpenMode.ForRead);
                double suffix = Microsoft.VisualBasic.Conversion.Val(definition.Name.Substring(3));
                // CtkBlockDrawing maps C_Type 67 to TK_67; TK_67 is not the
                // generic n-1 sequence used by TK_2..TK_66.
                int blockNumber = checked((int)Math.Round(suffix));
                int type = blockNumber == 67 ? 67 : checked(blockNumber - 1);
                decimal quantity = decimal.Zero, total = decimal.Zero;
                foreach (ObjectId attributeId in block.AttributeCollection)
                {
                    var attribute = tr.GetObject(attributeId, OpenMode.ForRead) as AttributeReference;
                    if (attribute == null) continue;
                    if (attribute.Tag == (type == 67 ? "SV" : "SL1")) quantity = new decimal(Microsoft.VisualBasic.Conversion.Val(attribute.TextString));
                    if (attribute.Tag == "SLA") total = new decimal(Microsoft.VisualBasic.Conversion.Val(attribute.TextString));
                }
                tr.Commit();
                if (type != 67 && (quantity == 0 || total == 0))
                {
                    Forms.MessageBox.Show("Số lượng cấu kiện hoặc Số lượng tổng đang = 0", "");
                    return false;
                }
                return true;
            }
        }
        private static List<ObjectId> StatisticsBlocks(Database db, ObjectId[] selected)
        {
            var ids = new List<ObjectId>();
            using (var tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in selected)
                {
                    var block = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (block == null) continue;
                    var definition = (BlockTableRecord)tr.GetObject(block.BlockTableRecord, OpenMode.ForRead);
                    if (definition.Name.StartsWith("TK_", StringComparison.Ordinal)) ids.Add(id);
                }
                tr.Commit();
            }
            return ids;
        }
        internal static void XuatExcel() => NotImplemented("Xuat_Excel");
        private static DataTable CreateCauKienTable()
        {
            var table = new DataTable("Data_CauKien_Table");
            var id = table.Columns.Add("id", typeof(int));
            id.AutoIncrement = true;
            id.AutoIncrementSeed = 1;
            id.AutoIncrementStep = 1;
            table.Columns.Add("label", typeof(string));
            return table;
        }

        private static DataTable CreateThongKeTable()
        {
            var table = new DataTable("Data_ThongKe_Table");
            var id = table.Columns.Add("id", typeof(int));
            id.AutoIncrement = true;
            id.AutoIncrementSeed = 1;
            id.AutoIncrementStep = 1;
            table.Columns.Add("caukien_id", typeof(int));
            table.Columns.Add("sh", typeof(string));
            table.Columns.Add("type", typeof(int));
            table.Columns.Add("fi", typeof(int));
            table.Columns.Add("l1", typeof(int));
            table.Columns.Add("l2", typeof(int));
            table.Columns.Add("l3", typeof(int));
            table.Columns.Add("l4", typeof(int));
            table.Columns.Add("l5", typeof(int));
            table.Columns.Add("l6", typeof(int));
            table.Columns.Add("l7", typeof(int));
            table.Columns.Add("m", typeof(int));
            table.Columns.Add("h", typeof(int));
            table.Columns.Add("d", typeof(int));
            table.Columns.Add("r", typeof(int));
            table.Columns.Add("dai", typeof(int));
            table.Columns.Add("sl1", typeof(int));
            table.Columns.Add("sla", typeof(int));
            table.Columns.Add("dt", typeof(decimal));
            table.Columns.Add("tl", typeof(decimal));
            table.Columns.Add("toado_y", typeof(decimal));
            return table;
        }

        private static Dictionary<string, string> ReadAttributeTexts(Transaction transaction, BlockReference block)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (ObjectId attributeId in block.AttributeCollection)
            {
                var attribute = transaction.GetObject(attributeId, OpenMode.ForRead) as AttributeReference;
                if (attribute != null) values[attribute.Tag] = attribute.TextString;
            }
            return values;
        }

        // VB Conversion.Val-compatible numeric prefix used by Lay_DL_Thong_Ke_Ex.
        private static double ReadValLike(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0.0;
            int i = 0;
            while (i < text.Length && char.IsWhiteSpace(text[i])) i++;
            int start = i;
            if (i < text.Length && (text[i] == '+' || text[i] == '-')) i++;
            bool digits = false;
            while (i < text.Length && char.IsDigit(text[i])) { i++; digits = true; }
            if (i < text.Length && text[i] == '.')
            {
                i++;
                while (i < text.Length && char.IsDigit(text[i])) { i++; digits = true; }
            }
            if (!digits) return 0.0;
            return double.TryParse(text.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value : 0.0;
        }

        private static int ReadIntAttribute(Dictionary<string, string> values, string tag)
        {
            return values.TryGetValue(tag, out string text) ? checked((int)Math.Round(ReadValLike(text))) : 0;
        }

        private static decimal? ReadDecimalAttribute(Dictionary<string, string> values, string tag)
        {
            return values.TryGetValue(tag, out string text) ? (decimal?)Convert.ToDecimal(ReadValLike(text), CultureInfo.InvariantCulture) : null;
        }

        // Inverse of CtkBlockDrawing.BlockName. TK_67 is the dedicated C_Type 67 path.
        private static bool TryGetBlockType(string blockName, out int type, out string xData)
        {
            type = 0;
            xData = "";
            if (string.IsNullOrEmpty(blockName)) return false;
            if (blockName.Equals("TK_0", StringComparison.OrdinalIgnoreCase))
            {
                xData = "TK_0";
                return true;
            }
            if (!blockName.StartsWith("TK_", StringComparison.OrdinalIgnoreCase) ||
                !int.TryParse(blockName.Substring(3), NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
                return false;
            if (number == 67) type = 67;
            else if (number >= 1 && number <= 66) type = number - 1;
            else return false;
            return true;
        }

        private static bool TryBuildRowFromAttributes(string blockName, Dictionary<string, string> values, out ThongKeInfo row)
        {
            row = default(ThongKeInfo);
            if (!TryGetBlockType(blockName, out int type, out string xData)) return false;
            // TK_67 templates may expose the legacy aliases instead of SL1/L1.
            if (type == 67)
            {
                if (!values.ContainsKey("SL1") && values.TryGetValue("SV", out string sv)) values["SL1"] = sv;
                if (!values.ContainsKey("L1") && values.TryGetValue("BUOC", out string buoc)) values["L1"] = buoc;
            }
            row.A_Symbol = 2;
            row.B_Name = values.TryGetValue("SH", out string sh) ? sh : "";
            row.C_Type = type;
            row.xData = xData;
            row.D_Fi = ReadIntAttribute(values, "DK");
            row.E_SL = ReadIntAttribute(values, "SL1");
            row.F_L1 = ReadIntAttribute(values, "L1");
            row.G_L2 = ReadIntAttribute(values, "L2");
            row.H_L3 = ReadIntAttribute(values, "L3");
            row.I_L4 = ReadIntAttribute(values, "L4");
            row.J_L5 = ReadIntAttribute(values, "L5");
            row.K_L6 = ReadIntAttribute(values, "L6");
            row.L_L7 = ReadIntAttribute(values, "L7");
            row.M_M = ReadIntAttribute(values, "M");
            row.N_R = ReadIntAttribute(values, "R");
            row.P_D = ReadIntAttribute(values, "D");
            row.Q_H = ReadIntAttribute(values, "H");
            return true;
        }

        private static void AddThongKeRow(DataTable table, ThongKeInfo row, int componentId, int componentCount, decimal y,
            int? slaOverride, int? daiOverride, decimal? dtOverride, decimal? tlOverride, HaCtkSettings settings)
        {
            int length = daiOverride ?? (row.TryGetDrawingLength(out int rawLength) ? CtkBlockDrawing.AdjustLength(rawLength, row.D_Fi, settings.LapFactor) : 0);
            int sla = slaOverride ?? checked((row.C_Type == 67 ? 1 : row.E_SL) * componentCount);
            decimal dt = dtOverride ?? new decimal((double)checked(length * sla) / 1000.0);
            decimal tl = tlOverride ?? new decimal(Math.Pow(row.D_Fi, 2) * 0.006165376 * (double)dt);
            var dataRow = table.NewRow();
            dataRow["caukien_id"] = componentId;
            dataRow["sh"] = row.B_Name ?? "";
            dataRow["type"] = row.C_Type;
            dataRow["fi"] = row.D_Fi;
            dataRow["l1"] = row.F_L1; dataRow["l2"] = row.G_L2; dataRow["l3"] = row.H_L3;
            dataRow["l4"] = row.I_L4; dataRow["l5"] = row.J_L5; dataRow["l6"] = row.K_L6; dataRow["l7"] = row.L_L7;
            dataRow["m"] = row.M_M; dataRow["h"] = row.Q_H; dataRow["d"] = row.P_D; dataRow["r"] = row.N_R;
            dataRow["dai"] = length; dataRow["sl1"] = row.E_SL; dataRow["sla"] = sla;
            dataRow["dt"] = Math.Round(dt, settings.RoundingDigits);
            dataRow["tl"] = Math.Round(tl, settings.RoundingDigits);
            dataRow["toado_y"] = y;
            table.Rows.Add(dataRow);
        }

        internal static void LayDuLieuThongKe()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var editor = document.Editor;
            var entityOptions = new PromptEntityOptions("\nChọn tên cấu kiện: ");
            entityOptions.AddAllowedClass(typeof(DBText), false);
            var entityResult = editor.GetEntity(entityOptions);
            if (entityResult.Status != PromptStatus.OK) return;

            string label;
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                var text = transaction.GetObject(entityResult.ObjectId, OpenMode.ForRead) as DBText;
                if (text == null) { editor.WriteMessage("\nHA_CTK: phải chọn DBText."); return; }
                label = text.TextString;
                transaction.Commit();
            }

            var cauKien = CreateCauKienTable();
            var cauKienRow = cauKien.NewRow();
            cauKienRow["label"] = label;
            cauKien.Rows.Add(cauKienRow);
            int componentId = (int)cauKienRow["id"];
            var selection = editor.GetSelection(new SelectionFilter(new[] { new TypedValue(0, "INSERT") }));
            if (selection.Status != PromptStatus.OK) return;

            HaCtkSettings settings;
            try { settings = HaCtkSettings.Load(@"C:\HA_TOOL\HA_CONFIG\HA_Config.txt"); }
            catch (Exception ex) { editor.WriteMessage("\nHA_CTK: không đọc được cấu hình: " + ex.Message); return; }

            int blocks = 0, attributes = 0, rows = 0;
            var thongKe = CreateThongKeTable();
            var tkRows = new List<ThongKeInfo> { default(ThongKeInfo) };
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in selection.Value.GetObjectIds())
                {
                    var block = transaction.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (block == null) continue;
                    blocks++;
                    var values = ReadAttributeTexts(transaction, block);
                    attributes += values.Count;
                    if (!TryBuildRowFromAttributes(block.Name, values, out ThongKeInfo row)) continue;
                    int? sla = values.ContainsKey("SLA") ? ReadIntAttribute(values, "SLA") : (int?)null;
                    int? dai = values.ContainsKey("DAI") ? ReadIntAttribute(values, "DAI") : (int?)null;
                    decimal? dt = ReadDecimalAttribute(values, "DT");
                    decimal? tl = ReadDecimalAttribute(values, "TL");
                    AddThongKeRow(thongKe, row, componentId, 1, new decimal(block.Position.Y), sla, dai, dt, tl, settings);
                    tkRows.Add(row);
                    rows++;
                }
                transaction.Commit();
            }
            CtkStatistics.TK_List = tkRows.ToArray();
            CtkStatistics.TK_Num = rows;
            editor.WriteMessage($"\nHA_CTK: đã đọc {blocks} block, {attributes} thuộc tính; phục hồi {rows} dòng thép cho cấu kiện '{label}'.");
        }
        internal static void HieuChinhChieuDaiNoiThep()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            int updated = 0, skipped = 0;
            int[] required = { 2,2,2,130,130,130,3,131,131,7,7,135,135,131,131,7,640,7,3,131,131,7,31,135,15,15,143,135,7,129,129,135,143,387,15,135,135,15,7,7,7,259,3,7,143,63,127,7,7,135,15,143,143,7,135,7,135,135,135,3,3,3,7,7,7,15,143,0 };
            string[] dimensionTags = { "L1", "L2", "L3", "L4", "L5", "L6", "L7", "M", "R", "D", "H" };
            try
            {
                var settings = HaCtkSettings.Load(@"C:\HA_TOOL\HA_CONFIG\HA_Config.txt");
                using (document.LockDocument())
                using (var transaction = document.Database.TransactionManager.StartTransaction())
                {
                    var selection = document.Editor.GetSelection(new SelectionFilter(new[] { new TypedValue(0, "INSERT") }));
                    if (selection.Status != PromptStatus.OK) return;
                    var lap = document.Editor.GetInteger(new PromptIntegerOptions("\nNhập chiều dài nối chồng (theo đường kính): ") { AllowZero = true, AllowNegative = false });
                    if (lap.Status != PromptStatus.OK) return;
                    foreach (ObjectId id in selection.Value.GetObjectIds())
                    {
                        var block = (BlockReference)transaction.GetObject(id, OpenMode.ForRead);
                        var definition = (BlockTableRecord)transaction.GetObject(block.BlockTableRecord, OpenMode.ForRead);
                        if (!definition.Name.StartsWith("TK_", StringComparison.OrdinalIgnoreCase) || !int.TryParse(definition.Name.Substring(3), out int blockNumber) || blockNumber < 1 || blockNumber > 67) { skipped++; continue; }
                        // TK_67 is the dedicated Add_TK_Type67_Ex block.
                        int type = blockNumber == 67 ? 67 : blockNumber - 1;
                        var values = new Dictionary<string, string>(StringComparer.Ordinal);
                        foreach (ObjectId attributeId in block.AttributeCollection)
                        {
                            var attribute = (AttributeReference)transaction.GetObject(attributeId, OpenMode.ForRead);
                            values[attribute.Tag] = attribute.TextString;
                        }
                        // Original TK_67 blocks use BUOC/SV in place of L1/SL1.
                        // Normalize those aliases before applying the common 18-field path.
                        if (type == 67)
                        {
                            if (!values.ContainsKey("SL1") && values.TryGetValue("SV", out string sv)) values["SL1"] = sv;
                            if (!values.ContainsKey("L1") && values.TryGetValue("BUOC", out string buoc)) values["L1"] = buoc;
                        }
                        bool missing = !values.ContainsKey("DK") || !values.ContainsKey("SL1") || !values.ContainsKey("SLA");
                        // The recovered mask is keyed by the TK_ suffix
                        // (C_Type + 1) for the regular 0..65 writers.  TK_67
                        // is the exceptional mesh writer and uses L1 + D,
                        // matching its dedicated form mask (513).  The old
                        // unguarded type+1 access crashed this branch.
                        int mask = type == 67
                            ? 513
                            : type >= 0 && type + 1 < required.Length ? required[type + 1] : 0;
                        for (int i = 0; i < dimensionTags.Length; i++)
                            if ((mask & (1 << i)) != 0 && !values.ContainsKey(dimensionTags[i])) missing = true;
                        if (missing) { skipped++; continue; }
                        int diameter = Convert.ToInt32(Math.Round(Microsoft.VisualBasic.CompilerServices.Conversions.ToDouble(values["DK"])));
                        int quantity = Convert.ToInt32(Math.Round(Microsoft.VisualBasic.CompilerServices.Conversions.ToDouble(values["SL1"])));
                        int total = Convert.ToInt32(Math.Round(Microsoft.VisualBasic.CompilerServices.Conversions.ToDouble(values["SLA"])));
                        int[] dimensions = new int[dimensionTags.Length];
                        for (int i = 0; i < dimensionTags.Length; i++)
                            if (values.TryGetValue(dimensionTags[i], out string text)) dimensions[i] = Microsoft.VisualBasic.CompilerServices.Conversions.ToInteger(new decimal(Microsoft.VisualBasic.CompilerServices.Conversions.ToDouble(text)));
                        var row = new ThongKeInfo { C_Type = type, D_Fi = diameter, E_SL = quantity, F_L1 = dimensions[0], G_L2 = dimensions[1], H_L3 = dimensions[2], I_L4 = dimensions[3], J_L5 = dimensions[4], K_L6 = dimensions[5], L_L7 = dimensions[6], M_M = dimensions[7], N_R = dimensions[8], P_D = dimensions[9], Q_H = dimensions[10] };
                        int rawLength;
                        bool hasLength;
                        if (type == 67) hasLength = row.TryGetDrawingLength(out rawLength);
                        else hasLength = row.TryGetSicmaL(out rawLength);
                        if (!hasLength) { skipped++; continue; }
                        if (rawLength > 11700 && diameter >= 10 && (decimal)lap.Value * diameter >= 11700) { skipped++; continue; }
                        int length = CtkBlockDrawing.AdjustLength(rawLength, diameter, lap.Value);
                        decimal dt = (decimal)length * total / 1000m;
                        decimal unitMass = Microsoft.VisualBasic.CompilerServices.Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(Microsoft.VisualBasic.CompilerServices.Operators.ExponentObject(diameter, 2), 0.006165376));
                        decimal tl = dt * unitMass;
                        foreach (ObjectId attributeId in block.AttributeCollection)
                        {
                            var attribute = (AttributeReference)transaction.GetObject(attributeId, OpenMode.ForRead);
                            decimal value;
                            switch (attribute.Tag)
                            {
                                case "DAI": value = length; break;
                                case "DT": value = Math.Round(dt, settings.RoundingDigits); break;
                                case "TL": value = Math.Round(tl, settings.RoundingDigits); break;
                                default: continue;
                            }
                            attribute.UpgradeOpen();
                            attribute.TextString = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(value);
                        }
                        updated++;
                    }
                    transaction.Commit();
                }
                document.Editor.WriteMessage($"\nHA_CTK: da cap nhat {updated} block; bo qua {skipped} block chua xac minh hoac thieu du lieu.");
            }
            catch (Exception ex) { document.Editor.WriteMessage("\nHA_CTK: khong the hieu chinh chieu dai noi: " + ex.Message); }
        }

        private static void NotImplemented(string handlerName)
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            document?.Editor.WriteMessage($"\nHA_CTK: {handlerName} handler is not implemented yet.");
        }
    }
}
