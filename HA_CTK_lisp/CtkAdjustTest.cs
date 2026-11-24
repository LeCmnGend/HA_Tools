using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.AutoCAD.DatabaseServices;
using Forms = System.Windows.Forms;

namespace HA_CTK
{
    // shortcut: test form and writeback are provisional until both original TKM paths are fully traced.
    internal static class CtkAdjustTest
    {
        internal static bool Edit(Database db, ObjectId[] ids, bool ctm = false)
        {
            var rows = new List<Dictionary<string, string>>();
            var elevations = new List<double>();
            using (var tr = db.TransactionManager.StartTransaction())
            {
                foreach (ObjectId id in ids)
                {
                    var block = tr.GetObject(id, OpenMode.ForRead) as BlockReference;
                    if (block == null) throw new InvalidOperationException("Chi duoc chon block thong ke TK_.");
                    var definition = (BlockTableRecord)tr.GetObject(block.BlockTableRecord, OpenMode.ForRead);
                    if (!definition.Name.StartsWith("TK_", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidOperationException("Chi duoc chon block thong ke TK_.");
                    elevations.Add(block.Position.Y);
                    var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["_BLOCK"] = definition.Name };
                    foreach (ObjectId aid in block.AttributeCollection)
                    {
                        var attribute = tr.GetObject(aid, OpenMode.ForRead) as AttributeReference;
                        if (attribute != null) fields[attribute.Tag] = attribute.TextString;
                    }
                    // TK_67 has two template families in the recovered
                    // drawings.  Normalize the legacy aliases before the UI
                    // and recalculation path read them, so a re-opened block
                    // never fails only because its template uses SV/BUOC.
                    if (definition.Name.Equals("TK_67", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!fields.ContainsKey("SV") && fields.TryGetValue("SL1", out string sl1)) fields["SV"] = sl1;
                        if (!fields.ContainsKey("SL1") && fields.TryGetValue("SV", out string sv)) fields["SL1"] = sv;
                        if (!fields.ContainsKey("BUOC") && fields.TryGetValue("L1", out string l1)) fields["BUOC"] = l1;
                        if (!fields.ContainsKey("L1") && fields.TryGetValue("BUOC", out string buoc)) fields["L1"] = buoc;
                    }
                    fields["_SLCK"] = Initial(fields, "SLCK", ids.Length == 1);
                    rows.Add(fields);
                }
                tr.Commit();
            }
            bool single = ids.Length == 1;
            var sortedElevations = elevations.OrderByDescending(y => y).ToArray();
            string[] main = { "SH", "DK", "SL1", "SLCK" };
            var inputs = new Dictionary<string, Forms.TextBox>(StringComparer.OrdinalIgnoreCase);
            Forms.TableLayoutPanel singleGrid = null;
            Forms.Panel singleHeader = null;
            using (var form = new Forms.Form { Text = single ? "Hiệu chỉnh 1 cấu kiện" : "Hiệu chỉnh nhiều", Width = single ? 450 : 200, Height = single ? 300 : 270, StartPosition = Forms.FormStartPosition.CenterScreen, AutoScroll = false, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, Padding = new Forms.Padding(5) })
            {
                    form.FormBorderStyle = Forms.FormBorderStyle.None;
                    form.BackColor = System.Drawing.Color.White;
                    var header = new Forms.Panel { Dock = Forms.DockStyle.Top, Height = 26, BackColor = System.Drawing.Color.FromArgb(56, 142, 60) };
                    var title = new Forms.Label { Text = single ? "☰   Hiệu chỉnh thống kê" : "☰   Hiệu chỉnh nhiều", Dock = Forms.DockStyle.Fill, ForeColor = System.Drawing.Color.White, TextAlign = System.Drawing.ContentAlignment.MiddleLeft, Padding = new Forms.Padding(10, 0, 0, 0) };
                    var close = new Forms.Button { Text = "×", Dock = Forms.DockStyle.Right, Width = 20, Height = 20, FlatStyle = Forms.FlatStyle.Flat, ForeColor = System.Drawing.Color.White, DialogResult = Forms.DialogResult.Cancel, TabStop = false, Margin = new Forms.Padding(0, 3, 5, 0) };
                    close.FlatAppearance.BorderSize = 0;
                    header.Controls.Add(title); header.Controls.Add(close);
                    System.Drawing.Point dragStart = System.Drawing.Point.Empty;
                    title.MouseDown += (sender, e) => { if (e.Button == Forms.MouseButtons.Left) dragStart = e.Location; };
                    title.MouseMove += (sender, e) => { if (e.Button == Forms.MouseButtons.Left) { var p = form.PointToScreen(e.Location); form.Location = new System.Drawing.Point(p.X - dragStart.X, p.Y - dragStart.Y); } };
                    singleHeader = header;
                if (single)
                {
                    var grid = new Forms.TableLayoutPanel { Dock = Forms.DockStyle.Top, AutoSize = true, AutoSizeMode = Forms.AutoSizeMode.GrowAndShrink, ColumnCount = 8, RowCount = 5, Padding = new Forms.Padding(10) };
                    singleGrid = grid;
                    for (int i = 0; i < 8; i++)
                        grid.ColumnStyles.Add(i % 2 == 0
                            ? new Forms.ColumnStyle(Forms.SizeType.Absolute, 30)
                            : new Forms.ColumnStyle(Forms.SizeType.Percent, 25));
                    for (int i = 0; i < 5; i++) grid.RowStyles.Add(new Forms.RowStyle(Forms.SizeType.AutoSize));
                    string mask = GeometryMask(rows[0]["_BLOCK"]);
                    Action<string, int, int> addField = (key, column, row) =>
                    {
                        if (key == null || (Array.IndexOf(main, key) < 0 && (mask == null ? !rows[0].ContainsKey(key) && !(key == "L1" && rows[0].ContainsKey("BUOC")) : Array.IndexOf(mask.Split(','), key) < 0))) return;
                        var label = new Forms.Label { Text = key, Dock = Forms.DockStyle.Fill, AutoSize = false, Margin = Forms.Padding.Empty, TextAlign = System.Drawing.ContentAlignment.MiddleLeft };
                        string value = Array.IndexOf(main, key) >= 0 ? Initial(rows[0], key, true) : rows[0].TryGetValue(key, out string found) ? found : key == "L1" && rows[0].TryGetValue("BUOC", out string step) ? step : "";
                        var box = new Forms.TextBox { Width = 50, Height = 24, Anchor = Forms.AnchorStyles.Left, Margin = new Forms.Padding(0, 3, 0, 3), Text = value };
                        box.LostFocus += (sender, e) => box.SelectAll();
                        grid.Controls.Add(label, column, row);
                        grid.Controls.Add(box, column + 1, row);
                        inputs.Add(key, box);
                    };
                    addField("SH", 0, 0); addField("DK", 0, 1); addField("SL1", 0, 2); addField("SLCK", 0, 3); addField("L1", 0, 4);
                    addField("L2", 2, 0); addField("L3", 2, 1); addField("L4", 2, 2); addField("L5", 2, 3); addField("L6", 2, 4);
                    addField("L7", 4, 0); addField("M", 4, 1); addField("R", 4, 2); addField("D", 4, 3); addField("H", 4, 4);
                    addField("A", 6, 0); addField("A1", 6, 1); addField("A2", 6, 2);
                    if (inputs.TryGetValue("M", out var m) && int.TryParse(rows[0]["_BLOCK"].Substring(3), out int type) && AutoMType(type))
                        inputs["DK"].TextChanged += (sender, e) => UpdateM(inputs["DK"].Text, m);
                    form.Controls.Add(grid);
                }
                else
                {
                    var panel = new Forms.TableLayoutPanel { Dock = Forms.DockStyle.Fill, Padding = new Forms.Padding(10), ColumnCount = 2, RowCount = 4 };
                    panel.ColumnStyles.Add(new Forms.ColumnStyle(Forms.SizeType.Absolute, 44));
                    panel.ColumnStyles.Add(new Forms.ColumnStyle(Forms.SizeType.Percent, 100));
                    for (int i = 0; i < 4; i++) panel.RowStyles.Add(new Forms.RowStyle(Forms.SizeType.Percent, 25));
                    for (int i = 0; i < main.Length; i++)
                    {
                        string key = main[i];
                        panel.Controls.Add(new Forms.Label { Text = key, Dock = Forms.DockStyle.Fill, Margin = Forms.Padding.Empty, TextAlign = System.Drawing.ContentAlignment.MiddleLeft }, 0, i);
                        var box = new Forms.TextBox { Width = 100, MinimumSize = new System.Drawing.Size(0, 24), Anchor = Forms.AnchorStyles.None, Margin = new Forms.Padding(5, 2, 0, 2) };
                        box.LostFocus += (sender, e) => box.SelectAll();
                        panel.Controls.Add(box, 1, i); inputs.Add(key, box);
                    }
                    form.Controls.Add(panel);
                }
                form.Controls.Add(header);
                 var ok = new Forms.Button { Text = "Hoàn thành", DialogResult = Forms.DialogResult.OK, Width = 80, Height = 36, Margin = Forms.Padding.Empty };
                 var cancel = new Forms.Button { Text = "Hủy bỏ", DialogResult = Forms.DialogResult.Cancel, Width = 60, Height = 36, Margin = new Forms.Padding(2, 0, 0, 0) };
                var buttons = new Forms.FlowLayoutPanel { Dock = Forms.DockStyle.Bottom, Height = 80, FlowDirection = Forms.FlowDirection.LeftToRight };
                buttons.Resize += (sender, e) => buttons.Padding = new Forms.Padding(Math.Max(0, (buttons.ClientSize.Width - ok.Width - cancel.Width - ok.Margin.Horizontal - cancel.Margin.Horizontal) / 2), 19, 0, 0);
                ok.BackColor = System.Drawing.Color.FromArgb(13, 110, 253); ok.ForeColor = System.Drawing.Color.White; cancel.BackColor = System.Drawing.Color.FromArgb(237, 27, 36); cancel.ForeColor = System.Drawing.Color.White; ok.FlatStyle = cancel.FlatStyle = Forms.FlatStyle.Flat;
                buttons.Controls.Add(ok); buttons.Controls.Add(cancel); form.Controls.Add(buttons); form.AcceptButton = ok; form.CancelButton = cancel;
                if (single)
                {
                    form.PerformLayout();
                    form.ClientSize = new System.Drawing.Size(form.ClientSize.Width, singleHeader.Height + singleGrid.PreferredSize.Height + buttons.Height);
                }
                if (single) ok.Click += (sender, e) => ValidateSingle(form, inputs, rows[0]["_BLOCK"]);
                else if (!ctm) ok.Click += (sender, e) => ValidateMultiple(form, inputs);
                if (form.ShowDialog() != Forms.DialogResult.OK) return false;
                // Multi-block updates apply numeric fields only when the converted value is positive.
                if (!single && inputs["SH"].Text.Length == 0 && new[] { "DK", "SL1", "SLCK" }.All(key => inputs[key].Text.Length == 0 || Math.Round(Microsoft.VisualBasic.Conversion.Val(inputs[key].Text)) == 0)) return false;
                if (ctm && rows.Any(fields => Number(fields, "SL1") == 0))
                {
                    Forms.MessageBox.Show("Số lượng cấu kiện = 0", "Lỗi:");
                    return false;
                }
                var settings = HaCtkSettings.Load(@"C:\HA_TOOL\HA_CONFIG\HA_Config.txt");
                using (var tr = db.TransactionManager.StartTransaction())
                {
                    for (int i = 0; i < ids.Length; i++)
                    {
                        var fields = rows[i];
                        foreach (var item in inputs)
                            if (item.Value.Text.Length > 0)
                            {
                                // shortcut: TK_67 mapping remains provisional pending its original fall-through trace.
                                bool special = single && (fields["_BLOCK"].Equals("TK_66", StringComparison.OrdinalIgnoreCase) || fields["_BLOCK"].Equals("TK_67", StringComparison.OrdinalIgnoreCase));
                                string key = special && item.Key == "SL1" && fields.ContainsKey("SV") ? "SV" : item.Key;
                                string value = item.Key != "SH" ? checked((int)Math.Round(Microsoft.VisualBasic.Conversion.Val(item.Value.Text))).ToString(CultureInfo.CurrentCulture) : item.Value.Text;
                                if (!single && item.Key != "SH" && int.Parse(value, CultureInfo.CurrentCulture) <= 0) continue;
                                if (!single && item.Key == "SH")
                                {
                                    int rank = Array.FindIndex(sortedElevations, y => Math.Floor(y) == Math.Floor(elevations[i]));
                                    value = (Microsoft.VisualBasic.Conversion.Val(value) + rank).ToString(CultureInfo.CurrentCulture);
                                }
                                if (key == "SLCK" || fields.ContainsKey(key)) fields[key] = value;
                                if (single && item.Key == "L1" && fields.ContainsKey("BUOC")) fields["BUOC"] = value;
                            }
                        Recalculate(fields, settings, single, ctm);
                        var block = (BlockReference)tr.GetObject(ids[i], OpenMode.ForRead);
                        foreach (ObjectId aid in block.AttributeCollection)
                        {
                            var attribute = tr.GetObject(aid, OpenMode.ForWrite) as AttributeReference;
                            // Multi-block original V176 writes only these seven tags.
                            if (!single && attribute != null && !new[] { "SH", "DK", "DAI", "SL1", "SLA", "DT", "TL" }.Contains(attribute.Tag, StringComparer.OrdinalIgnoreCase)) continue;
                            if (attribute != null && fields.TryGetValue(attribute.Tag, out string text)) attribute.TextString = text;
                        }
                    }
                    tr.Commit();
                }
                return true;
            }
        }

        private static void ValidateMultiple(Forms.Form form, Dictionary<string, Forms.TextBox> inputs)
        {
            foreach (string key in new[] { "SH", "DK", "SL1", "SLCK" })
            {
                string text = inputs[key].Text;
                if (text.Length == 0) continue;
                double value = Microsoft.VisualBasic.Conversion.Val(text);
                if (key != "SH") value = Math.Round(value);
                if ((key == "DK" && value > 40) || (key != "DK" && value < 1) || value > int.MaxValue || value < int.MinValue)
                {
                    form.DialogResult = Forms.DialogResult.None;
                    string message = key == "DK" ? "Đường kính không đúng!" : key + " phải là số nguyên > 1!";
                    Forms.MessageBox.Show(message, "Lỗi:");
                    inputs[key].Focus();
                    return;
                }
            }
        }

        private static bool AutoMType(int type)
        {
            switch (type)
            {
                case 3: case 4: case 5: case 7: case 8: case 11: case 12: case 13: case 14: case 16: case 19: case 20: case 23: case 26: case 27: case 29: case 30: case 31: case 32: case 33: case 35: case 36: case 44: case 49: case 51: case 52: case 54: case 56: case 57: case 58: case 66: return true;
                default: return false;
            }
        }

        private static void UpdateM(string text, Forms.TextBox m)
        {
            // shortcut: empty or invalid diameter keeps M until original exception handling is verified.
            double diameter;
            try { diameter = Microsoft.VisualBasic.CompilerServices.Conversions.ToDouble(text); }
            catch (Exception ex) when (ex is FormatException || ex is InvalidCastException || ex is OverflowException) { return; }
            if (diameter <= 6) m.Text = "50";
            else if (diameter == 7 || diameter == 8) m.Text = "60";
            else if (diameter == 9 || diameter == 10) m.Text = "80";
            else if (diameter >= 11) m.Text = "100";
        }

        private static void ValidateSingle(Forms.Form form, Dictionary<string, Forms.TextBox> inputs, string blockName)
        {
            int.TryParse(blockName.Substring(3), out int type);
            // shortcut: types outside 1..66 and mutable original guards still need runtime verification.
            foreach (string key in new[] { "DK", "SL1", "SLCK", "L1", "L2", "L3", "L4", "L5", "L6", "L7", "M", "R", "D", "H" })
            {
                if (!inputs.ContainsKey(key)) continue;
                if ((key == "L1" || key == "L2" || key == "L3" || key == "L4") && (type < 1 || type > 66)) continue;
                if (key == "L1" && (type <= 5 || type == 16)) continue;
                if (key == "L2" && (type == 16 || type == 29 || type == 30 || type == 66)) continue;
                if (key == "L3" && (type <= 8 || type == 13 || type == 14 || type == 16 || type == 18 || type == 19 || type == 20 || type == 29 || type == 30 || type == 33 || type == 36 || type == 41 || type == 42 || (type >= 59 && type <= 61) || type == 66)) continue;
                if (key == "L4" && !(type == 22 || (type >= 24 && type <= 26) || type == 32 || type == 34 || type == 37 || type == 44 || type == 45 || (type >= 50 && type <= 52) || type == 65 || type == 66)) continue;
                if (key == "L5" && type != 22 && type != 45) continue;
                if (key == "L6" && type != 45) continue;
                if (key == "L7" && type != 46) continue;
                if (key == "M" && !AutoMType(type)) continue;
                if (key == "R" && type != 33 && type != 41) continue;
                if (key == "D" && type != 16) continue;
                if (key == "H" && type != 30 && type != 36) continue;
                double value = Math.Round(Microsoft.VisualBasic.Conversion.Val(inputs[key].Text));
                if ((key == "DK" && value > 40) || (key != "DK" && value < 1))
                {
                    form.DialogResult = Forms.DialogResult.None;
                    string message = key == "DK" ? "Đường kính" : key == "SL1" || key == "SLCK" ? "Số lượng" : key;
                    Forms.MessageBox.Show(message + " không đúng!", "Lỗi:");
                    inputs[key].Focus();
                    return;
                }
            }
        }

        private static string GeometryMask(string blockName)
        {
            if (!blockName.StartsWith("TK_", StringComparison.OrdinalIgnoreCase) || !int.TryParse(blockName.Substring(3), out int type)) return null;
            // shortcut: TK_0 uses attribute-based fields until its original fall-through is resolved.
            switch (type)
            {
                case 1: case 2: return "L2";
                case 3: case 4: case 5: return "L2,M";
                case 6: case 18: case 42: case 59: case 60: case 61: return "L1,L2";
                case 7: case 8: case 13: case 14: case 19: case 20: return "L1,L2,M";
                case 9: case 10: case 15: case 17: case 21: case 28: case 38: case 39: case 40: case 43: case 47: case 48: case 53: case 55: case 62: case 63: case 64: return "L1,L2,L3";
                case 11: case 12: case 23: case 27: case 31: case 35: case 49: case 54: case 56: case 57: case 58: return "L1,L2,L3,M";
                case 16: return "M,D";
                case 22: return "L1,L2,L3,L4,L5";
                case 24: case 25: case 34: case 37: case 50: case 65: return "L1,L2,L3,L4";
                case 26: case 32: case 44: case 51: case 52: case 66: return "L1,L2,L3,L4,M";
                case 29: return "L1,M";
                case 30: return "L1,M,H";
                case 33: return "L1,L2,M,R";
                case 36: return "L1,L2,M,H";
                case 41: return "L1,L2,R";
                case 45: return "L1,L2,L3,L4,L5,L6";
                case 46: return "L1,L2,L3,L4,L5,L6,L7";
                // shortcut: TK_67 follows CTK 2015 until the current original fall-through is verified.
                case 67: return "L1,D";
                default: return null;
            }
        }

        private static string Initial(Dictionary<string, string> fields, string key, bool single)
        {
            bool special = single && (fields["_BLOCK"].Equals("TK_66", StringComparison.OrdinalIgnoreCase) || fields["_BLOCK"].Equals("TK_67", StringComparison.OrdinalIgnoreCase));
            if (key == "SL1" && special && fields.TryGetValue("SV", out string turns)) return turns;
            if (key != "SLCK") return fields.TryGetValue(key, out string value) ? value : "";
            // shortcut: TK_67 initializes SLCK to 1 as in CTK 2015; verify against the current original.
            if (single && fields["_BLOCK"].Equals("TK_67", StringComparison.OrdinalIgnoreCase)) return "1";
            if (special) return fields.TryGetValue("SLA", out string total) ? total : "";
            int sl1 = Number(fields, "SL1"), sla = Number(fields, "SLA");
            if (sl1 <= 0) return "";
            // The original textbox displays Int(SLA / SL1), even though a separate internal value is rounded.
            return decimal.Floor((decimal)sla / sl1).ToString(CultureInfo.CurrentCulture);
        }

        private static int Number(Dictionary<string, string> fields, string key)
        {
            if (!fields.TryGetValue(key, out string text))
                throw new InvalidOperationException("Khong doc duoc gia tri " + key + " cua block.");
            return checked((int)Math.Round(Microsoft.VisualBasic.Conversion.Val(text)));
        }

        private static int Optional(Dictionary<string, string> fields, string key) => fields.ContainsKey(key) ? Number(fields, key) : 0;

        private static void Recalculate(Dictionary<string, string> fields, HaCtkSettings settings, bool single, bool ctm)
        {
            if (!int.TryParse(fields["_BLOCK"].Substring(3), out int blockNumber)) throw new InvalidOperationException("Khong nhan dien duoc loai block.");
            int type = blockNumber == 67 ? 67 : blockNumber == 0 ? 0 : blockNumber - 1;
            int sl1 = Number(fields, "SL1");
            int count = fields.ContainsKey("SLCK") ? Number(fields, "SLCK") : Number(fields, "_SLCK");
            var row = new ThongKeInfo { C_Type = type, D_Fi = Number(fields, "DK"), E_SL = type == 67 && !ctm ? Number(fields, "SV") : sl1, F_L1 = type == 67 && !ctm ? Number(fields, "BUOC") : Optional(fields, "L1"), G_L2 = Optional(fields, "L2"), H_L3 = Optional(fields, "L3"), I_L4 = Optional(fields, "L4"), J_L5 = Optional(fields, "L5"), K_L6 = Optional(fields, "L6"), L_L7 = Optional(fields, "L7"), M_M = Optional(fields, "M"), N_R = Optional(fields, "R"), P_D = Optional(fields, "D"), Q_H = Optional(fields, "H") };
            int raw;
            // CTM outside the original 66-case switch needs its dispatcher path verified.
            if (ctm && !single && (blockNumber < 1 || blockNumber > 66)) throw new InvalidOperationException("CTM chua xac minh duong tinh cua " + fields["_BLOCK"] + ".");
            if (ctm && !single && blockNumber == 1) raw = Number(fields, "DAI");
            else if (ctm && !single && blockNumber == 16) raw = checked((int)Math.Round(3.14 * Optional(fields, "A") + 2 * row.M_M));
            else if (!row.TryGetDrawingLength(out raw)) throw new InvalidOperationException("Loai thanh chua ho tro tinh lai.");
            // shortcut: retain TK_0's existing length when its block has no L2, until its original path is resolved.
            int length = !ctm && blockNumber == 0 && !fields.ContainsKey("L2") ? Number(fields, "DAI") : CtkBlockDrawing.AdjustLength(raw, row.D_Fi, settings.LapFactor);
            int total = single && (blockNumber == 66 || blockNumber == 67) ? count : checked(sl1 * count);
            if (single && (blockNumber == 66 || blockNumber == 67)) fields["SL1"] = "1";
            decimal dt = single ? (decimal)length * total / 1000m : new decimal((double)checked(length * total) / 1000.0);
            decimal tl = new decimal(Math.Pow(row.D_Fi, 2) * 0.006165376 * (double)dt);
            fields["SLA"] = total.ToString(CultureInfo.CurrentCulture);
            fields["DAI"] = length.ToString(CultureInfo.CurrentCulture);
            // The original single-block V73 writeback uses one digit; the multi-block path remains provisional.
            int digits = single ? 1 : settings.RoundingDigits;
            fields["DT"] = Math.Round(dt, digits).ToString(CultureInfo.CurrentCulture);
            fields["TL"] = Math.Round(tl, digits).ToString(CultureInfo.CurrentCulture);
        }
    }
}
