using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace HA_CTK
{
    internal static class CtkBlockDrawing
    {
        // Add_TK_Ex (REA 060029ED) writes these 18 standard attributes.
        // SL, BUOC and SV are legacy aliases used by older block templates;
        // BUOC/SV are also used by the dedicated TK_67 writer.
        internal static readonly string[] FullBlockAttributeTags =
        {
            "SH", "DK", "SL1", "SLA", "DAI", "DT", "TL",
            "L1", "L2", "L3", "L4", "L5", "L6", "L7",
            "M", "R", "D", "H"
        };

        // shortcut: layout and attribute mapping are provisional; compare with CTK before extending.
        internal static void Draw(Database db, Point3d point, IList<ThongKeInfo> rows)
        {
            // Draw_TK_Unit 06000D07 coverage:
            // -1/0 = supplied xData block, 1..65 = TK_(type+1),
            // 66 = mass-only branch, 67 = dedicated TK_67 writer.
            string configPath = @"C:\HA_TOOL\HA_CONFIG\HA_Config.txt";
            string path = @"C:\HA_TOOL\HA_CONFIG\HA_STYLE.dwg";
            var settings = HaCtkSettings.Load(configPath);
            // Import_CTK and CTK_MainFunc assign SYS_TK_Scale_Factor = 1 before drawing.
            settings.Scale = 1;
            if (!File.Exists(path)) throw new FileNotFoundException("HA_STYLE.dwg not found at the resolved style path", path);
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "THONGKE_TITLE" };
            if (settings.ComponentSummary) names.Add(settings.SummaryType == 1 ? "CTK_THKL" : "CTK_THKL2");
            bool hasComponent = false;
            for (int i = 1; i < rows.Count; i++)
            {
                if (rows[i].A_Symbol == 1) hasComponent = true;
                else if (hasComponent && rows[i].A_Symbol == 2 && rows[i].C_Type != 66)
                {
                    // Add_TK_Type0_Ex inserts the supplied xData block directly.
                    // Do not require a synthetic TK_0 definition for that path.
                    if ((rows[i].C_Type == -1 || rows[i].C_Type == 0) && !string.IsNullOrEmpty(rows[i].xData))
                        names.Add(rows[i].xData);
                    else
                        names.Add(BlockName(rows[i]));
                }
            }

            using (var template = new Database(false, true))
            {
                template.ReadDwgFile(path, FileOpenMode.OpenForReadAndAllShare, true, "");
                var ids = new ObjectIdCollection();
                using (var read = template.TransactionManager.StartTransaction())
                {
                    var blocks = (BlockTable)read.GetObject(template.BlockTableId, OpenMode.ForRead);
                    foreach (string name in names)
                    {
                        if (!blocks.Has(name)) throw new InvalidDataException("Missing block " + name + " in HA_STYLE.dwg");
                        ids.Add(blocks[name]);
                    }
                    foreach (var row in rows)
                        if (row.A_Symbol == 2 && (row.C_Type == -1 || row.C_Type == 0) && !string.IsNullOrEmpty(row.xData) && blocks.Has(row.xData) && names.Add(row.xData))
                            ids.Add(blocks[row.xData]);
                    read.Commit();
                }
                template.WblockCloneObjects(ids, db.BlockTableId, new IdMapping(), DuplicateRecordCloning.Ignore, false);
                using (var read = template.TransactionManager.StartTransaction())
                {
                    var layers = (LayerTable)read.GetObject(template.LayerTableId, OpenMode.ForRead);
                    var styles = (TextStyleTable)read.GetObject(template.TextStyleTableId, OpenMode.ForRead);
                    var layerIds = new ObjectIdCollection();
                    foreach (string layer in new HashSet<string>(StringComparer.OrdinalIgnoreCase) { settings.ComponentNameLayer, settings.ComponentCountLayer, settings.StatisticsLayer })
                    {
                        if (!layers.Has(layer)) throw new InvalidDataException("Missing layer " + layer + " in HA_STYLE.dwg");
                        layerIds.Add(layers[layer]);
                    }
                    if (!styles.Has(settings.TextStyle)) throw new InvalidDataException("Missing text style " + settings.TextStyle + " in HA_STYLE.dwg");
                    template.WblockCloneObjects(layerIds, db.LayerTableId, new IdMapping(), DuplicateRecordCloning.Ignore, false);
                    template.WblockCloneObjects(new ObjectIdCollection { styles[settings.TextStyle] }, db.TextStyleTableId, new IdMapping(), DuplicateRecordCloning.Ignore, false);
                    read.Commit();
                }
            }

            using (var tr = db.TransactionManager.StartTransaction())
            {
                var blocks = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                var space = (BlockTableRecord)tr.GetObject(blocks[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
                Insert(tr, space, blocks["THONGKE_TITLE"], point, null, 0, settings);
                double y = -35 * settings.Scale;
                hasComponent = false;
                int componentCount = 0;
                string componentName = null;
                double componentTop = 0;
                var masses = new double[3];
                var unknownMass = new bool[3];
                // shortcut: diameter ordering and lap adjustment need original runtime comparison.
                var diameterMasses = new SortedDictionary<int, double?>();
                for (int i = 1; i < rows.Count; i++)
                {
                    var row = rows[i];
                    if (row.A_Symbol == 1)
                    {
                        if (hasComponent) FinishComponent(tr, space, db, blocks, point, componentTop, ref y, componentName, componentCount, settings, masses, unknownMass, diameterMasses);
                        hasComponent = true; componentName = row.B_Name; componentCount = row.E_SL; componentTop = y; continue;
                    }
                    if (!hasComponent) continue;
                    // Draw_TK_Unit sets V_1 to point.X + 15 * SYS_TK_Scale_Factor before Add_TK_Type*_Ex.
                    if (row.A_Symbol == 2)
                    {
                        // The original cursor advances before the unit is written.
                        // A normal row is 9*scale; double-height types consume 18*scale.
                        AdvanceDetailRow(ref y, row.C_Type, settings.Scale);
                        var pos = point + new Vector3d(15 * settings.Scale, y, 0);
                        bool insertedCustom = false;
                        if ((row.C_Type == -1 || row.C_Type == 0) && !string.IsNullOrEmpty(row.xData))
                        {
                            if (!blocks.Has(row.xData)) throw new InvalidDataException("Missing type 0 block " + row.xData);
                            var custom = new BlockReference(pos, blocks[row.xData]);
                            // REA: the original set_layer(41) resolves to SYS_L_THONGKE_THIN;
                            // HA_Config maps that logical layer to KCS_THONGKE_THIN.
                            custom.Layer = settings.StatisticsLayer;
                            space.AppendEntity(custom); tr.AddNewlyCreatedDBObject(custom, true);
                            insertedCustom = true;
                        }
                        // Type 0/-1 custom rows are complete block inserts; the original
                        // path does not append a second synthetic TK_0/TK_1 block.
                        if (!insertedCustom && row.C_Type != 66)
                            Insert(tr, space, blocks[BlockName(row)], pos, row, componentCount, settings);
                        if (settings.ComponentSummary)
                        {
                            int group = row.D_Fi <= 10 ? 0 : row.D_Fi <= 18 ? 1 : 2;
                            // Type 67 uses Add_TK_Type67_Ex's geometric length for drawing/mass.
                            // Type 66 is blockless and Get_SicmaL has no case for it;
                            // retain an unknown mass instead of inventing a length.
                            int length;
                            bool resolved;
                            if (row.C_Type == 67) resolved = row.TryGetDrawingLength(out length);
                            else resolved = row.TryGetSicmaL(out length);
                            if (!resolved) { unknownMass[group] = true; diameterMasses[row.D_Fi] = null; }
                            else
                            {
                                // Draw_TK_Unit IL_0478 -> IL_2204 uses one unit for
                                // the special 66/67 branches; ordinary rows use E_SL.
                                int rowQuantity = (row.C_Type == 66 || row.C_Type == 67) ? 1 : row.E_SL;
                                double mass = (double)AdjustLength(length, row.D_Fi, settings.LapFactor) * row.D_Fi * row.D_Fi * 0.006165376 * rowQuantity * componentCount / 1000.0;
                                masses[group] += mass;
                                if (!diameterMasses.TryGetValue(row.D_Fi, out double? current)) diameterMasses[row.D_Fi] = mass;
                                else if (current.HasValue) diameterMasses[row.D_Fi] = current.Value + mass;
                            }
                        }
                    }
                }
                if (hasComponent) FinishComponent(tr, space, db, blocks, point, componentTop, ref y, componentName, componentCount, settings, masses, unknownMass, diameterMasses);
                tr.Commit();
            }
        }

        private static void FinishComponent(Transaction tr, BlockTableRecord space, Database db, BlockTable blocks, Point3d origin, double top, ref double bottom, string name, int count, HaCtkSettings settings, double[] masses, bool[] unknownMass, SortedDictionary<int, double?> diameterMasses)
        {
            // The RCC bridge currently supplies the verified component header before
            // its detail rows are connected.  DSG Draw_TK_Unit returns in this state,
            // but the original Add_CK_Name is still reached for a real detail group.
            // Reserve one table row here so the verified column/story name is visible
            // without fabricating a steel detail block.
            if (bottom == top)
            {
                bottom -= 9 * settings.Scale;
                AddStatisticsSeparator(tr, space, db, origin, bottom, settings);
                AddComponentLabels(tr, space, db, origin, top, bottom, name, count, settings);
                Array.Clear(masses, 0, masses.Length); Array.Clear(unknownMass, 0, unknownMass.Length); diameterMasses.Clear();
                return;
            }
            if (settings.ComponentSummary)
            {
                bottom -= 9 * settings.Scale;
                var insertPoint = origin + new Vector3d(15 * settings.Scale, bottom, 0);
                if (settings.SummaryType == 1)
                    Add_THKL_Ex(tr, space, blocks, insertPoint, settings, masses, unknownMass);
                else
                    Add_THKL_2_Ex(tr, space, blocks, insertPoint, settings, BuildMassTexts(diameterMasses, settings));
            }
            else
            {
                // D07 IL_330E -> IL_2373 on the captured original guard state.
                var line = new Line(new Point3d(origin.X, origin.Y + bottom, 0),
                    new Point3d(origin.X + 189 * settings.Scale, origin.Y + bottom, 0));
                line.SetDatabaseDefaults(db);
                line.Layer = settings.StatisticsLayer;
                space.AppendEntity(line);
                tr.AddNewlyCreatedDBObject(line, true);
            }
            AddComponentLabels(tr, space, db, origin, top, bottom, name, count, settings);
            Array.Clear(masses, 0, masses.Length); Array.Clear(unknownMass, 0, unknownMass.Length); diameterMasses.Clear();
        }

        // REA runtime evidence: kcs_cad_core.molFunc_CTK::Add_THKL_Ex
        // (060029EF-Add_THKL_Ex.il, 542 bytes, 131 decoded instructions).
        // The method creates CTK_THKL, sets insert/scale/layer, then writes
        // the three rounded mass arguments to TL1, TL2 and TL3.
        private static void Add_THKL_Ex(Transaction tr, BlockTableRecord space, BlockTable blocks,
            Point3d insertPoint, HaCtkSettings settings, double[] masses, bool[] unknownMass)
        {
            var block = new BlockReference(insertPoint, blocks["CTK_THKL"]);
            // REA: Add_THKL_Ex uses numeric layer 41, mapped by config to KCS_THONGKE_THIN.
            block.Layer = settings.StatisticsLayer;
            block.ScaleFactors = new Scale3d(settings.Scale);
            space.AppendEntity(block);
            tr.AddNewlyCreatedDBObject(block, true);

            var definition = (BlockTableRecord)tr.GetObject(block.BlockTableRecord, OpenMode.ForRead);
            foreach (ObjectId id in definition)
            {
                var attribute = tr.GetObject(id, OpenMode.ForRead) as AttributeDefinition;
                if (attribute == null || attribute.Constant) continue;

                var reference = new AttributeReference();
                reference.SetAttributeFromBlock(attribute, block.BlockTransform);
                int index = attribute.Tag.Equals("TL1", StringComparison.OrdinalIgnoreCase) ? 0
                    : attribute.Tag.Equals("TL2", StringComparison.OrdinalIgnoreCase) ? 1
                    : attribute.Tag.Equals("TL3", StringComparison.OrdinalIgnoreCase) ? 2 : -1;
                if (index >= 0)
                    reference.TextString = unknownMass[index]
                        ? "?"
                        : Math.Round(Convert.ToDecimal(masses[index]), settings.SummaryRoundingDigits)
                            .ToString("F" + settings.SummaryRoundingDigits, CultureInfo.CurrentCulture);
                block.AttributeCollection.AppendAttribute(reference);
                tr.AddNewlyCreatedDBObject(reference, true);
            }
        }

        // REA runtime evidence: kcs_cad_core.molFunc_CTK::Add_THKL_2_Ex
        // (060029F0-Add_THKL_2_Ex.il, 774 bytes, 180 decoded instructions).
        // The method enumerates the supplied list and writes each item in order
        // to TL{1}, TL{2}, ... on CTK_THKL2. Formatting happens before this call.
        private static void Add_THKL_2_Ex(Transaction tr, BlockTableRecord space, BlockTable blocks,
            Point3d insertPoint, HaCtkSettings settings, IList<string> massTexts)
        {
            var block = new BlockReference(insertPoint, blocks["CTK_THKL2"]);
            // REA: Add_THKL_2_Ex uses numeric layer 41, mapped by config to KCS_THONGKE_THIN.
            block.Layer = settings.StatisticsLayer;
            block.ScaleFactors = new Scale3d(settings.Scale);
            space.AppendEntity(block);
            tr.AddNewlyCreatedDBObject(block, true);

            var definition = (BlockTableRecord)tr.GetObject(block.BlockTableRecord, OpenMode.ForRead);
            foreach (ObjectId id in definition)
            {
                var attribute = tr.GetObject(id, OpenMode.ForRead) as AttributeDefinition;
                if (attribute == null || attribute.Constant) continue;

                var reference = new AttributeReference();
                reference.SetAttributeFromBlock(attribute, block.BlockTransform);
                if (attribute.Tag.StartsWith("TL", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(attribute.Tag.Substring(2), out int slot)
                    && slot >= 1 && slot <= massTexts.Count)
                    reference.TextString = massTexts[slot - 1];
                block.AttributeCollection.AppendAttribute(reference);
                tr.AddNewlyCreatedDBObject(reference, true);
            }
        }

        // REA supplies already formatted strings to Add_THKL_2_Ex.  Keep that
        // formatting outside the helper, which only enumerates and assigns TLn.
        private static IList<string> BuildMassTexts(SortedDictionary<int, double?> diameterMasses, HaCtkSettings settings)
        {
            var massTexts = new List<string>();
            foreach (var entry in diameterMasses)
            {
                string mass = entry.Value.HasValue
                    ? Math.Round(Convert.ToDecimal(entry.Value.Value), settings.SummaryRoundingDigits)
                        .ToString("F" + settings.SummaryRoundingDigits, CultureInfo.CurrentCulture)
                    : "?";
                massTexts.Add(settings.DiameterSymbol + entry.Key.ToString(CultureInfo.CurrentCulture) + ": " + mass);
            }
            return massTexts;
        }

        private static void AddStatisticsSeparator(Transaction tr, BlockTableRecord space, Database db, Point3d origin, double bottom, HaCtkSettings settings)
        {
            var line = new Line(new Point3d(origin.X, origin.Y + bottom, 0),
                new Point3d(origin.X + 189 * settings.Scale, origin.Y + bottom, 0));
            line.SetDatabaseDefaults(db);
            line.Layer = settings.StatisticsLayer;
            space.AppendEntity(line);
            tr.AddNewlyCreatedDBObject(line, true);
        }

        private static void AddComponentLabels(Transaction tr, BlockTableRecord space, Database db, Point3d origin, double top, double bottom, string name, int count, HaCtkSettings settings)
        {
            double y = origin.Y + (top + bottom) / 2;
            var styles = (TextStyleTable)tr.GetObject(db.TextStyleTableId, OpenMode.ForRead);
            foreach (var item in new[] { (Text: (name ?? "").Trim(), X: 7.0, Height: 3.5, Layer: settings.ComponentNameLayer), (Text: "(SL: " + count.ToString(CultureInfo.InvariantCulture) + ")", X: 12.0, Height: 2.5, Layer: settings.ComponentCountLayer) })
            {
                var text = new DBText();
                text.SetDatabaseDefaults(db);
                text.TextString = item.Text; text.Layer = item.Layer; text.TextStyleId = styles[settings.TextStyle];
                text.Height = item.Height * settings.Scale; text.WidthFactor = 0.7; text.Rotation = Math.PI / 2;
                text.HorizontalMode = TextHorizontalMode.TextCenter;
                space.AppendEntity(text); tr.AddNewlyCreatedDBObject(text, true);
                text.AlignmentPoint = new Point3d(origin.X + item.X * settings.Scale, y, 0);
                text.AdjustAlignment(db);
            }
        }

        private static string BlockName(ThongKeInfo row)
        {
            int type = row.C_Type;
            if (type == -1 || type == 0) return string.IsNullOrEmpty(row.xData) ? "TK_1" : "TK_0";
            // Types 0 and 67 have separate original insertion paths.
            int blockNumber = type >= 1 && type <= 65 ? type + 1 : type;
            return "TK_" + blockNumber.ToString(CultureInfo.InvariantCulture);
        }

        private static int RowHeightSteps(int type)
        {
            // Draw_TK_Unit 06000D07: -1, 67 and selected types 28-45 advance
            // two 9-unit steps. All other verified types advance one step.
            switch (type)
            {
                case -1: case 28: case 29: case 30: case 31: case 32:
                case 35: case 37: case 40: case 43: case 44: case 45: case 67:
                    return 2;
                default:
                    return 1;
            }
        }

        private static void AdvanceDetailRow(ref double y, int type, double scale)
        {
            if (scale <= 0) throw new InvalidDataException("Scale must be greater than zero.");
            y -= 9 * RowHeightSteps(type) * scale;
        }

        // CTK Insert_TK_Unit and Draw_TK_Unit call the same type writers for types 1..65 and 67.
        internal static ObjectId InsertUnit(Transaction tr, Database db, Point3d point, ThongKeInfo row, int componentCount, HaCtkSettings settings, double scale)
        {
            if (!((row.C_Type >= 1 && row.C_Type <= 65) || row.C_Type == 67))
                throw new NotSupportedException("Loai thanh chua duoc xac minh de chen rieng.");
            var blocks = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
            string name = BlockName(row);
            if (!blocks.Has(name)) throw new InvalidDataException("Missing block " + name + " in drawing.");
            var space = (BlockTableRecord)tr.GetObject(blocks[BlockTableRecord.ModelSpace], OpenMode.ForWrite);
            row.B_Name = (row.B_Name ?? "").Trim();
            return Insert(tr, space, blocks[name], new Point3d(point.X, point.Y, 0), row, componentCount, settings, scale);
        }

        private static ObjectId Insert(Transaction tr, BlockTableRecord space, ObjectId id, Point3d point, ThongKeInfo? row, int componentCount, HaCtkSettings settings, double? scale = null)
        {
            var block = new BlockReference(point, id);
            block.Layer = settings.StatisticsLayer;
            block.ScaleFactors = new Scale3d(scale ?? settings.Scale);
            space.AppendEntity(block); tr.AddNewlyCreatedDBObject(block, true);
            var definition = (BlockTableRecord)tr.GetObject(id, OpenMode.ForRead);
            foreach (ObjectId item in definition)
            {
                var attribute = tr.GetObject(item, OpenMode.ForRead) as AttributeDefinition;
                if (attribute == null || attribute.Constant) continue;
                var reference = new AttributeReference();
                reference.SetAttributeFromBlock(attribute, block.BlockTransform);
                if (row.HasValue && TryMapBlockAttribute(attribute.Tag, row.Value, componentCount, settings, out string text))
                    reference.TextString = text;
                block.AttributeCollection.AppendAttribute(reference); tr.AddNewlyCreatedDBObject(reference, true);
            }
            return block.ObjectId;
        }

        // Keeps the 18-field mapping in one place so InsertUnit and TK_67 aliases
        // cannot silently diverge when another block template is loaded.
        private static bool TryMapBlockAttribute(string tag, ThongKeInfo r, int componentCount, HaCtkSettings settings, out string text)
        {
            text = null;
            switch ((tag ?? "").ToUpperInvariant())
            {
                case "SH": text = r.B_Name ?? ""; return true;
                case "DK": text = r.D_Fi.ToString(CultureInfo.CurrentCulture); return true;
                case "SL":
                case "SL1": text = (r.C_Type == 67 ? 1 : r.E_SL).ToString(CultureInfo.CurrentCulture); return true;
                case "SLA": text = checked((r.C_Type == 67 ? 1 : r.E_SL) * componentCount).ToString(CultureInfo.CurrentCulture); return true;
                case "DAI":
                    if ((r.C_Type >= -1 && r.C_Type <= 65 || r.C_Type == 67) && r.TryGetDrawingLength(out int length))
                    {
                        text = AdjustLength(length, r.D_Fi, settings.LapFactor).ToString(CultureInfo.CurrentCulture);
                        return true;
                    }
                    return false;
                case "DT":
                case "TL":
                    // Type 66 has no TK block writer; its mass path is handled by Draw.
                    if ((r.C_Type >= -1 && r.C_Type <= 65 || r.C_Type == 67) && r.TryGetDrawingLength(out int rawLength))
                    {
                        int adjustedLength = AdjustLength(rawLength, r.D_Fi, settings.LapFactor);
                        int totalCount = checked((r.C_Type == 67 ? 1 : r.E_SL) * componentCount);
                        decimal totalLength = new decimal((double)checked(adjustedLength * totalCount) / 1000.0);
                        decimal value = tag.Equals("DT", StringComparison.OrdinalIgnoreCase)
                            ? totalLength
                            : new decimal(Math.Pow(r.D_Fi, 2) * 0.006165376 * (double)totalLength);
                        text = Math.Round(value, settings.RoundingDigits).ToString(
                            tag.Equals("TL", StringComparison.OrdinalIgnoreCase) ? "F" + settings.RoundingDigits : null,
                            CultureInfo.CurrentCulture);
                        return true;
                    }
                    return false;
                case "L1": text = r.F_L1.ToString(CultureInfo.CurrentCulture); return true;
                case "BUOC": if (r.C_Type == 67) { text = r.F_L1.ToString(CultureInfo.CurrentCulture); return true; } return false;
                case "SV": if (r.C_Type == 67) { text = r.E_SL.ToString(CultureInfo.CurrentCulture); return true; } return false;
                case "L2": text = r.G_L2.ToString(CultureInfo.CurrentCulture); return true;
                case "L3": text = r.H_L3.ToString(CultureInfo.CurrentCulture); return true;
                case "L4": text = r.I_L4.ToString(CultureInfo.CurrentCulture); return true;
                case "L5": text = r.J_L5.ToString(CultureInfo.CurrentCulture); return true;
                case "L6": text = r.K_L6.ToString(CultureInfo.CurrentCulture); return true;
                case "L7": text = r.L_L7.ToString(CultureInfo.CurrentCulture); return true;
                case "M": text = r.M_M.ToString(CultureInfo.CurrentCulture); return true;
                case "R": text = r.N_R.ToString(CultureInfo.CurrentCulture); return true;
                case "D": text = r.P_D.ToString(CultureInfo.CurrentCulture); return true;
                case "H": text = r.Q_H.ToString(CultureInfo.CurrentCulture); return true;
                default: return false;
            }
        }

        internal static int AdjustLength(int length, int diameter, int lapFactor)
        {
            if (length <= 11700 || diameter < 10) return length;
            decimal lap = checked(lapFactor * diameter);
            if (lap >= 11700) throw new InvalidDataException("Lap length must be less than 11700 mm.");
            decimal joints = decimal.Floor((length - lap - 1) / (11700 - lap));
            return Convert.ToInt32(length + lap * joints);
        }
    }
}
