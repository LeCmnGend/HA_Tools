using System;
using System.IO;
using System.Reflection;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

[assembly: CommandClass(typeof(HA_LAT.LatCommands))]

namespace HA_LAT
{
    public sealed class LatCommands
    {
        static LatCommands()
        {
            AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
            {
                if (new AssemblyName(args.Name).Name != "MaterialDesignThemes.Wpf") return null;
                using (var stream = typeof(LatCommands).Assembly.GetManifestResourceStream("HA_LAT.MaterialDesignThemes.Wpf.dll"))
                {
                    if (stream == null) return null;
                    using (var buffer = new MemoryStream())
                    {
                        stream.CopyTo(buffer);
                        return Assembly.Load(buffer.ToArray());
                    }
                }
            };
        }

        private static void Pending(string name)
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            document?.Editor.WriteMessage("\nHA_LAT: " + name + " - chua trien khai.");
        }

        [CommandMethod("HA_LAT_AT1")]
        public void Draw()
        {
            try
            {
                LatMainWindow.ShowWindow();
            }
            catch (System.Exception ex)
            {
                Application.ShowAlertDialog("HA_LAT: Không mở được cửa sổ.\n" + ex);
            }
        }
        [CommandMethod("HA_LAT_ATK1")]
        public void Schedule() => SelectPendingTool("thongkelanhto1");
        [CommandMethod("KCS_VeLanhTo1")]
        public void DrawOriginalName() => Draw();
        [CommandMethod("KCS_ThongKeLanhTo1")]
        public void ScheduleOriginalName() => SelectPendingTool("thongkelanhto1");
        [CommandMethod("KCS_VeLanhToEx1")]
        public void DrawEx()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            PendingDrawStart = null;
            PendingDrawEnd = null;
            PendingLineStart = null;
            PendingLineEnd = null;
            PendingEndpointTrace = null;
            var editor = document.Editor;
            var first = editor.GetPoint(new PromptPointOptions("\nChọn điểm P1: "));
            if (first.Status != PromptStatus.OK) return;
            var options = new PromptPointOptions("\nChọn điểm P2: ")
            {
                UseBasePoint = true,
                BasePoint = first.Value
            };
            var second = editor.GetPoint(options);
            if (second.Status != PromptStatus.OK) return;
            PendingDrawStart = first.Value;
            PendingDrawEnd = second.Value;
            var input = LatMainWindow.PendingDrawInput;
            if (input == null || !TryReadPositive(input.Width, out int width) ||
                !TryReadPositive(input.ParameterT, out int thickness))
            {
                document.Editor.WriteMessage("\nHA_LAT: Cần nhập B và T lớn hơn 0; chưa tạo cấu kiện.");
                return;
            }
            int supportLength = 0;
            bool showSupport = input.ShowSupport == true && TryReadPositive(input.SupportLength, out supportLength);
            CalculateDrawLine(first.Value, second.Value, supportLength, showSupport,
                out var lineStart, out var lineEnd);
            PendingLineStart = lineStart;
            PendingLineEnd = lineEnd;
            PendingEndpointTrace = LatEndpointTransform.Capture(first.Value, second.Value, showSupport);
            if (CreateLintelPolyline(document, lineStart, lineEnd, input, width, thickness))
                document.Editor.WriteMessage("\nHA_LAT: Đã tạo polyline lanh tô và ghi XData HOANGVAN.");
        }

        private static bool TryReadPositive(string text, out int value)
        {
            return int.TryParse(text, out value) && value > 0;
        }

        // DSG Draw_Lanh_To adds P2 then P1 to an ArrayList, then calls
        // clsFunc.Add_PLine_with_XData. It does not construct a closed rectangle.
        private static bool CreateLintelPolyline(Document document, Point2d start, Point2d end,
            LatMainWindow.DrawInput input, int width, int thickness)
        {
            Vector2d axis = end - start;
            if (axis.Length <= Tolerance.Global.EqualPoint) return false;
            var polyline = new Polyline(2);
            // Preserve the original ArrayList order observed before 06003DDC.
            polyline.AddVertexAt(0, end, 0, 0, 0);
            polyline.AddVertexAt(1, start, 0, 0, 0);
            if (int.TryParse(input.PolylineWidth, out int polylineWidth) && polylineWidth > 0)
                polyline.ConstantWidth = polylineWidth;
            string length = axis.Length.ToString(System.Globalization.CultureInfo.InvariantCulture);
            string xdata = LatXData.SerializeFields(
                ((int)input.ElementType).ToString(), length, width.ToString(), input.L1 ?? "0",
                input.SupportLength ?? "0", thickness.ToString(), input.BeamLength ?? "0", "", "", "", "", "");
            using (document.LockDocument())
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                var space = (BlockTableRecord)transaction.GetObject(
                    SymbolUtilityServices.GetBlockModelSpaceId(document.Database), OpenMode.ForWrite);
                polyline.Layer = ReadLintelLayer();
                if (TryGetWidthColor(width, out int color))
                    polyline.ColorIndex = color;
                space.AppendEntity(polyline);
                transaction.AddNewlyCreatedDBObject(polyline, true);
                LatXData.WriteInTransaction(document.Database, transaction, polyline, xdata);
                transaction.Commit();
            }
            return true;
        }

        internal static Autodesk.AutoCAD.Geometry.Point3d? PendingDrawStart { get; private set; }
        internal static Autodesk.AutoCAD.Geometry.Point3d? PendingDrawEnd { get; private set; }
        internal static Autodesk.AutoCAD.Geometry.Point2d? PendingLineStart { get; private set; }
        internal static Autodesk.AutoCAD.Geometry.Point2d? PendingLineEnd { get; private set; }
        internal static LatEndpointTrace PendingEndpointTrace { get; private set; }

        // DSG 0600153F: angle=atan2(dY,dX); when Config_TheHienDoanKe is true,
        // P1 -= Config_Lke*(cos(angle),sin(angle)); P2 += the same vector.
        private static void CalculateDrawLine(Autodesk.AutoCAD.Geometry.Point3d first,
            Autodesk.AutoCAD.Geometry.Point3d second, int support, bool showSupport,
            out Autodesk.AutoCAD.Geometry.Point2d start, out Autodesk.AutoCAD.Geometry.Point2d end)
        {
            decimal x1 = Convert.ToDecimal(first.X), y1 = Convert.ToDecimal(first.Y);
            decimal x2 = Convert.ToDecimal(second.X), y2 = Convert.ToDecimal(second.Y);
            if (showSupport)
            {
                decimal angle = Convert.ToDecimal(Math.Atan2(
                    Convert.ToDouble(y2 - y1), Convert.ToDouble(x2 - x1)));
                double xOffset = support * Math.Cos(Convert.ToDouble(angle));
                double yOffset = support * Math.Sin(Convert.ToDouble(angle));
                x1 = Convert.ToDecimal(Convert.ToDouble(x1) - xOffset);
                y1 = Convert.ToDecimal(Convert.ToDouble(y1) - yOffset);
                x2 = Convert.ToDecimal(Convert.ToDouble(x2) + xOffset);
                y2 = Convert.ToDecimal(Convert.ToDouble(y2) + yOffset);
            }
            start = new Autodesk.AutoCAD.Geometry.Point2d(Convert.ToDouble(x1), Convert.ToDouble(y1));
            end = new Autodesk.AutoCAD.Geometry.Point2d(Convert.ToDouble(x2), Convert.ToDouble(y2));
        }

        public void DrawEx2() => SelectDrawObjects("INSERT", "\nChọn các block cửa: ", "KCS_VeLanhToEx21");
        public void DrawEx3() => SelectDrawObjects("LINE", "\nChọn các line cửa: ", "KCS_VeLanhToEx31");

        internal static ObjectId[] PendingDrawObjects { get; private set; }
        internal static System.Collections.Generic.IReadOnlyList<System.Tuple<Autodesk.AutoCAD.Geometry.Point3d, Autodesk.AutoCAD.Geometry.Point3d>> PendingDrawSegments { get; private set; }

        internal static System.Collections.Generic.IReadOnlyList<System.Tuple<Autodesk.AutoCAD.Geometry.Point2d, Autodesk.AutoCAD.Geometry.Point2d>> PendingDrawAxes { get; private set; }

        internal sealed class BlockSelectionInfo
        {
            internal ObjectId Id;
            internal Autodesk.AutoCAD.Geometry.Point3d Position;
            internal double Rotation;
            internal Autodesk.AutoCAD.Geometry.Point3d AxisStart;
            internal Autodesk.AutoCAD.Geometry.Point3d AxisEnd;
            internal bool HasAxis;
        }
        internal static System.Collections.Generic.IReadOnlyList<BlockSelectionInfo> PendingDrawBlocks { get; private set; }

        // DSG Get_Selection_Block / Get_Selection_Line use DXF type 0 and GetSelection.
        private static void SelectDrawObjects(string dxfType, string message, string command)
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            PendingDrawObjects = null;
            PendingDrawSegments = null;
            PendingDrawAxes = null;
            PendingDrawBlocks = null;
            PendingEndpointTrace = null;
            var options = new PromptSelectionOptions { MessageForAdding = message };
            var filter = new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, dxfType) });
            var result = document.Editor.GetSelection(options, filter);
            if (result.Status != PromptStatus.OK) return;
            PendingDrawObjects = result.Value.GetObjectIds();
            if (dxfType == "INSERT")
            {
                var blocks = new System.Collections.Generic.List<BlockSelectionInfo>();
                using (var transaction = document.Database.TransactionManager.StartTransaction())
                {
                    foreach (ObjectId id in PendingDrawObjects)
                    {
                        var block = (BlockReference)transaction.GetObject(id, OpenMode.ForRead);
                        var info = new BlockSelectionInfo
                        {
                            Id = id,
                            Position = block.Position,
                            Rotation = block.Rotation
                        };
                        info.HasAxis = TryGetBlockAxis(block, out info.AxisStart, out info.AxisEnd);
                        blocks.Add(info);
                    }
                    transaction.Commit();
                }
                PendingDrawBlocks = blocks;
            }
            if (dxfType == "LINE")
            {
                var segments = new System.Collections.Generic.List<System.Tuple<Autodesk.AutoCAD.Geometry.Point3d, Autodesk.AutoCAD.Geometry.Point3d>>();
                using (var transaction = document.Database.TransactionManager.StartTransaction())
                {
                    foreach (ObjectId id in PendingDrawObjects)
                    {
                        var line = (Line)transaction.GetObject(id, OpenMode.ForRead);
                        segments.Add(System.Tuple.Create(line.StartPoint, line.EndPoint));
                    }
                    transaction.Commit();
                }
                PendingDrawSegments = segments;
                var input = LatMainWindow.PendingDrawInput;
                if (input != null && input.ShowSupport.HasValue &&
                    int.TryParse(input.SupportLength, out int supportLength))
                {
                    var axes = new System.Collections.Generic.List<System.Tuple<Autodesk.AutoCAD.Geometry.Point2d, Autodesk.AutoCAD.Geometry.Point2d>>();
                    foreach (var segment in segments)
                    {
                        CalculateDrawLine(segment.Item1, segment.Item2, supportLength, input.ShowSupport.Value,
                            out var start, out var end);
                        PendingEndpointTrace = LatEndpointTransform.Capture(segment.Item1, segment.Item2, input.ShowSupport.Value);
                        axes.Add(System.Tuple.Create(start, end));
                    }
                    PendingDrawAxes = axes;
                }
            }
            DrawSelectedObjects(document, command);
        }

        // The original protected DLL reaches Draw_Lanh_To after the selection helpers.
        // The exact steel/section construction remains unavailable; this keeps the
        // verified selection axes and routes both selection modes through the same
        // XData-writing drawing path as the two-point command.
        private static void DrawSelectedObjects(Document document, string command)
        {
            var input = LatMainWindow.PendingDrawInput;
            if (input == null || !TryReadPositive(input.Width, out int width) ||
                !TryReadPositive(input.ParameterT, out int thickness))
            {
                document.Editor.WriteMessage("\nHA_LAT: Cần nhập B và T lớn hơn 0; chưa tạo cấu kiện.");
                return;
            }

            int supportLength = 0;
            bool showSupport = input.ShowSupport == true &&
                TryReadPositive(input.SupportLength, out supportLength);
            int created = 0;
            var axes = new System.Collections.Generic.List<System.Tuple<Point2d, Point2d>>();

            if (PendingDrawSegments != null)
            {
                foreach (var segment in PendingDrawSegments)
                {
                    CalculateDrawLine(segment.Item1, segment.Item2, supportLength, showSupport,
                        out var start, out var end);
                    PendingEndpointTrace = LatEndpointTransform.Capture(segment.Item1, segment.Item2, showSupport);
                    axes.Add(System.Tuple.Create(start, end));
                    if (CreateLintelPolyline(document, start, end, input, width, thickness))
                        created++;
                }
            }

            if (PendingDrawBlocks != null)
            {
                foreach (var block in PendingDrawBlocks)
                {
                    if (!TryBuildBlockAxis(block, input, out var first, out var second))
                        continue;
                    CalculateDrawLine(first, second, supportLength, showSupport,
                        out var start, out var end);
                    PendingEndpointTrace = LatEndpointTransform.Capture(first, second, showSupport);
                    axes.Add(System.Tuple.Create(start, end));
                    if (CreateLintelPolyline(document, start, end, input, width, thickness))
                        created++;
                }
            }

            PendingDrawAxes = axes;

            document.Editor.WriteMessage(created > 0
                ? "\nHA_LAT: Đã tạo " + created + " polyline lanh tô và ghi XData HOANGVAN."
                : "\nHA_LAT: Không suy ra được trục từ đối tượng đã chọn.");
        }

        private static bool TryGetBlockAxis(BlockReference block, out Point3d start, out Point3d end)
        {
            start = Point3d.Origin;
            end = Point3d.Origin;
            try
            {
                Extents3d extents = block.GeometricExtents;
                var corners = new[]
                {
                    new Point3d(extents.MinPoint.X, extents.MinPoint.Y, block.Position.Z),
                    new Point3d(extents.MinPoint.X, extents.MaxPoint.Y, block.Position.Z),
                    new Point3d(extents.MaxPoint.X, extents.MinPoint.Y, block.Position.Z),
                    new Point3d(extents.MaxPoint.X, extents.MaxPoint.Y, block.Position.Z)
                };
                Vector2d axis = new Vector2d(Math.Cos(block.Rotation), Math.Sin(block.Rotation));
                double min = double.MaxValue, max = double.MinValue;
                foreach (Point3d corner in corners)
                {
                    double projection = corner.X * axis.X + corner.Y * axis.Y;
                    min = Math.Min(min, projection);
                    max = Math.Max(max, projection);
                }
                if (max - min <= Tolerance.Global.EqualPoint) return false;
                Point3d center = block.Position;
                double centerProjection = center.X * axis.X + center.Y * axis.Y;
                start = new Point3d(center.X + (min - centerProjection) * axis.X,
                    center.Y + (min - centerProjection) * axis.Y, center.Z);
                end = new Point3d(center.X + (max - centerProjection) * axis.X,
                    center.Y + (max - centerProjection) * axis.Y, center.Z);
                return true;
            }
            catch (Autodesk.AutoCAD.Runtime.Exception)
            {
                return false;
            }
        }

        private static bool TryBuildBlockAxis(BlockSelectionInfo block, LatMainWindow.DrawInput input,
            out Point3d start, out Point3d end)
        {
            if (block.HasAxis)
            {
                start = block.AxisStart;
                end = block.AxisEnd;
                return true;
            }
            int span;
            if (!TryReadPositive(input.BeamLength, out span) && !TryReadPositive(input.L1, out span))
            {
                start = Point3d.Origin;
                end = Point3d.Origin;
                return false;
            }
            Vector3d axis = new Vector3d(Math.Cos(block.Rotation), Math.Sin(block.Rotation), 0.0);
            double half = span / 2.0;
            start = block.Position - axis * half;
            end = block.Position + axis * half;
            return true;
        }
        [CommandMethod("latxoatext1")]
        public void DeleteText()
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            var editor = document.Editor;
            var selection = SelectToolWindow(editor);
            if (selection == null) return;

            var texts = FilterToolObjects(document, selection, "DBText", null);
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in texts)
                    transaction.GetObject(id, OpenMode.ForWrite).Erase();
                transaction.Commit();
            }
            WriteToolCompletion(editor);
        }

        // Shared by the four tools in DSG: Get_Window, then Editor.SelectWindow.
        private static SelectionSet SelectToolWindow(Editor editor)
        {
            var first = editor.GetPoint(new PromptPointOptions("\nĐiểm thứ 1: "));
            if (first.Status == PromptStatus.Cancel) { WriteToolCompletion(editor); return null; }
            var second = editor.GetCorner(new PromptCornerOptions("\nĐiểm thứ 2: ", first.Value));
            if (second.Status == PromptStatus.Cancel) { WriteToolCompletion(editor); return null; }
            var result = editor.SelectWindow(first.Value, second.Value);
            if (result.Status != PromptStatus.OK) { WriteToolCompletion(editor); return null; }
            if (result.Value.Count == 0)
            {
                Application.ShowAlertDialog("Không có đối tượng nào được chọn!");
                WriteToolCompletion(editor);
                return null;
            }
            return result.Value;
        }

        // DSG molFunc.Return_ObjectArray_from_SelectionSet_* (06001555/06001556).
        private static System.Collections.Generic.List<ObjectId> FilterToolObjects(
            Document document, SelectionSet selection, string typeName, string layer)
        {
            var result = new System.Collections.Generic.List<ObjectId>();
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                foreach (SelectedObject selected in selection)
                {
                    if (selected == null) continue;
                    var obj = transaction.GetObject(selected.ObjectId, OpenMode.ForRead);
                    if (obj.GetType().Name != typeName) continue;
                    if (layer != null && (!(obj is Entity entity) ||
                        !string.Equals(entity.Layer, layer, StringComparison.Ordinal))) continue;
                    result.Add(selected.ObjectId);
                }
                transaction.Commit();
            }
            return result;
        }

        // clsKCS_Config loads the first line of the shared KCS configuration.
        private static string ReadLintelLayer()
        {
            const string configPath = @"C:\Ketcausoft\Com\KCS Config v2023.txt";
            if (!File.Exists(configPath)) return "KCS_LANH_TO";
            string line;
            using (var reader = new StreamReader(configPath, true)) line = reader.ReadLine();
            if (line == null) throw new FormatException("Tệp cấu hình rỗng.");
            var match = System.Text.RegularExpressions.Regex.Match(line, @"\{SYS_L_LANH_TO:([^{}]*)\}");
            return match.Success ? match.Groups[1].Value : "KCS_LANH_TO";
        }

        internal static System.Collections.Generic.IReadOnlyList<ObjectId> PendingToolObjects { get; private set; }
        internal static System.Collections.Generic.IReadOnlyDictionary<ObjectId, LatXData.CompleteRecord> PendingToolXData { get; private set; }
        internal static System.Collections.Generic.IReadOnlyList<LatXData.CompleteRecord> PendingGroupedXData { get; private set; }
        internal static System.Collections.Generic.IReadOnlyList<LatSteelRow> PendingSteelRows { get; private set; }

        // Exact key recovered from 06001557 Return_Element_List. A matching
        // record increments Quantity; no other field participates in the
        // recovered equality branch.
        private static System.Collections.Generic.List<LatXData.CompleteRecord> GroupLintelRecords(
            System.Collections.Generic.IEnumerable<LatXData.CompleteRecord> records)
        {
            var grouped = new System.Collections.Generic.List<LatXData.CompleteRecord>();
            foreach (var record in records)
            {
                LatXData.CompleteRecord match = null;
                foreach (var candidate in grouped)
                {
                    if (candidate.TypeId == record.TypeId &&
                        candidate.ModifiedLength == record.ModifiedLength &&
                        candidate.SupportLength == record.SupportLength &&
                        candidate.ModifiedHeight == record.ModifiedHeight &&
                        candidate.BarDiameter == record.BarDiameter &&
                        candidate.BarCount == record.BarCount &&
                        candidate.Width == record.Width)
                    {
                        match = candidate;
                        break;
                    }
                }
                if (match == null)
                {
                    record.Quantity = record.Quantity > 0 ? record.Quantity : 1;
                    grouped.Add(record);
                }
                else
                {
                    match.Quantity += record.Quantity > 0 ? record.Quantity : 1;
                }
            }
            return grouped;
        }

        private static void SelectPendingTool(string name)
        {
            var document = Application.DocumentManager.MdiActiveDocument;
            if (document == null) return;
            PendingToolObjects = null;
            PendingToolXData = null;
            PendingGroupedXData = null;
            PendingSteelRows = null;
            var selection = SelectToolWindow(document.Editor);
            if (selection == null) return;
            string layer;
            try { layer = ReadLintelLayer(); }
            catch (System.Exception ex)
            {
                document.Editor.WriteMessage("\nHA_LAT: Không đọc được layer lanh tô: " + ex.Message);
                return;
            }
            var objects = FilterToolObjects(document, selection, "Polyline", layer);
            if (objects.Count == 0)
            {
                Application.ShowAlertDialog("Không có đối tượng nào được chọn!");
                WriteToolCompletion(document.Editor);
                return;
            }
            PendingToolObjects = objects;
            var parsed = new System.Collections.Generic.Dictionary<ObjectId, LatXData.CompleteRecord>();
            using (var transaction = document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in objects)
                {
                    var entity = transaction.GetObject(id, OpenMode.ForRead);
                    string raw = LatXData.Read(entity, transaction);
                    if (LatXData.TryReadCompleteRecord(raw, out var record)) parsed.Add(id, record);
                }
                transaction.Commit();
            }
            PendingToolXData = parsed;
            if (parsed.Count != objects.Count)
                document.Editor.WriteMessage("\nHA_LAT: Một số XData không thuộc phạm vi đã xác minh; chưa sửa.");
            if (name == "thongkelanhto1")
            {
                if (parsed.Count != objects.Count) return;
                var grouped = GroupLintelRecords(parsed.Values);
                PendingGroupedXData = grouped;
                var steelRows = new System.Collections.Generic.List<LatSteelRow>();
                try
                {
                    for (int i = 0; i < grouped.Count; i++)
                        steelRows.AddRange(LatSteelRows.Build(grouped[i], i + 1));
                    PendingSteelRows = steelRows;
                    document.Editor.WriteMessage("\nHA_LAT: Đã gom " + parsed.Count + " cấu kiện thành " + grouped.Count +
                        " nhóm; đã dựng " + steelRows.Count + " dòng gọi CTK theo 0600155D.");
                    foreach (var row in steelRows)
                        document.Editor.WriteMessage("\nHA_LAT: " + row.Describe());
                }
                catch (System.Exception ex)
                {
                    PendingSteelRows = null;
                    document.Editor.WriteMessage("\nHA_LAT: Luồng dòng thép dừng tại dữ liệu cấu hình/helper chưa giải: " + ex.Message);
                }
                return;
            }
            if (name == "latdoiberongb1")
            {
                if (parsed.Count != objects.Count) return;
                string currentWidth = ReadOriginalToolDefault(1);
                if (currentWidth == null || !TryGetOriginalNumber("Nhập bề rộng B", currentWidth, true, out int width)) return;
                foreach (var record in parsed.Values)
                {
                    if (!LatXData.TryUpdateWidth(record, width))
                    {
                        document.Editor.WriteMessage("\nHA_LAT: Cấu hình tiết diện chưa thuộc phạm vi đã xác minh; chưa sửa.");
                        return;
                    }
                }
                if (!TryGetWidthColor(width, out int color))
                {
                    document.Editor.WriteMessage("\nHA_LAT: Không đọc được bảng màu bề rộng gốc; chưa sửa.");
                    return;
                }
                using (var transaction = document.Database.TransactionManager.StartTransaction())
                {
                    foreach (ObjectId id in objects)
                    {
                        var entity = (Entity)transaction.GetObject(id, OpenMode.ForWrite);
                        LatXData.Write(entity, parsed[id].Serialize());
                        entity.ColorIndex = color;
                    }
                    transaction.Commit();
                }
                WriteToolCompletion(document.Editor);
                return;
            }
            if (name == "latdoigocanfa1" || name == "latdoichieudailadd1")
            {
                if (parsed.Count != objects.Count) return;
                bool isSupport = name == "latdoichieudailadd1";
                string prompt = isSupport ? "Nhập chiều dài kê lên tường" : "Nhập góc Anfa của giằng tường";
                string defaultValue = ReadOriginalToolDefault(isSupport ? 6 : 3);
                if (defaultValue == null)
                {
                    document.Editor.WriteMessage("\nHA_LAT: Không đọc được giá trị mặc định gốc.");
                    return;
                }
                if (!TryGetOriginalNumber(prompt, defaultValue, isSupport, out int number)) return;
                using (var transaction = document.Database.TransactionManager.StartTransaction())
                {
                    foreach (ObjectId id in objects)
                    {
                        var entity = transaction.GetObject(id, OpenMode.ForWrite);
                        var record = parsed[id];
                        if (isSupport) record.SupportLength = number;
                        else record.Thickness = number;
                        LatXData.Write(entity, record.Serialize());
                    }
                    transaction.Commit();
                }
                WriteToolCompletion(document.Editor);
                return;
            }
            Pending(name);
        }

        private static System.Collections.Generic.List<string> widthColors;

        // DSG Return_Width_Index keeps the configured order and appends new widths in memory.
        private static bool TryGetWidthColor(int width, out int color)
        {
            color = 0;
            if (widthColors == null)
            {
                string data = ReadOriginalToolDefault(8);
                if (data == null) return false;
                widthColors = new System.Collections.Generic.List<string>(data.Split('^'));
            }
            string key = width.ToString();
            int index = widthColors.IndexOf(key);
            if (index < 0) { widthColors.Add(key); index = widthColors.Count - 1; }
            color = index + 1;
            return true;
        }

        private static string ReadOriginalToolDefault(int index)
        {
            const string path = @"C:\Ketcausoft\Config\KCS LAT\Work_Log_v2.txt";
            try
            {
                var fields = File.ReadAllText(path).Trim().Split('$');
                return fields.Length > index ? fields[index] : null;
            }
            catch (IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

        private static bool TryGetOriginalNumber(string prompt, string defaultValue, bool positive, out int number)
        {
            number = 0;
            while (true)
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox(prompt, prompt, defaultValue, -1, -1);
                if (input.Length == 0) return false;
                if (Microsoft.VisualBasic.Information.IsNumeric(input))
                {
                    try
                    {
                        double value = Microsoft.VisualBasic.CompilerServices.Conversions.ToDouble(input);
                        if (!positive || value > 0)
                        {
                            number = Microsoft.VisualBasic.CompilerServices.Conversions.ToInteger(input);
                            return true;
                        }
                    }
                    catch (OverflowException) { }
                    catch (InvalidCastException) { }
                }
                Application.ShowAlertDialog(positive ? "Cần nhập số tự nhiên > 0" : "Cần nhập số");
            }
        }

        private static void WriteToolCompletion(Editor editor)
        {
            editor.WriteMessage("\nThanks for using!  http://ketcausoft.com");
        }
        [CommandMethod("latdoiberongb1")]
        public void ChangeWidth() => SelectPendingTool("latdoiberongb1");
        [CommandMethod("latdoigocanfa1")]
        public void ChangeAngle() => SelectPendingTool("latdoigocanfa1");
        [CommandMethod("latdoichieudailadd1")]
        public void ChangeLength() => SelectPendingTool("latdoichieudailadd1");
    }
}
