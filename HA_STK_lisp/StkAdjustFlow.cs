using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Forms = System.Windows.Forms;

namespace HA_STK;

// Independent CAD-side port of the verified selection/read/form/write seam.
// It intentionally does not copy the original KCS form or its decompiled helpers.
internal static class StkAdjustFlow
{
    private static readonly string[] EditableTags =
    {
        "SHOW", "SH", "DAI", "SL1", "SLA", "TL", "TCD", "TDT"
    };

    private static readonly HashSet<string> NumericTags =
        new HashSet<string>(new[] { "DAI", "SL1", "SLA", "TL", "TCD" }, StringComparer.OrdinalIgnoreCase);

    internal static void Run(Document document)
    {
        Editor editor = document.Editor;
        ObjectId[] selectedIds;
        PromptSelectionResult implied = editor.SelectImplied();
        if (implied.Status == PromptStatus.OK && implied.Value != null && implied.Value.Count > 0)
        {
            selectedIds = implied.Value.GetObjectIds();
        }
        else
        {
            var options = new PromptSelectionOptions
            {
                MessageForAdding = "\nChọn các block thống kê STK_UNIT cần hiệu chỉnh: "
            };
            PromptSelectionResult selection = editor.GetSelection(
                options,
                new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "INSERT") }));
            if (selection.Status != PromptStatus.OK || selection.Value == null || selection.Value.Count == 0) return;
            selectedIds = selection.Value.GetObjectIds();
        }

        List<StkAdjustRow> rows;
        int ignored;
        try
        {
            rows = ReadRows(document.Database, selectedIds, out ignored);
        }
        catch (System.Exception ex)
        {
            editor.WriteMessage("\nHA_STK: không thể đọc block hiệu chỉnh: " + ex.Message);
            return;
        }

        if (rows.Count == 0)
        {
            editor.WriteMessage("\nHA_STK: không có block STK_UNIT hợp lệ trong lựa chọn.");
            return;
        }

        bool single = rows.Count == 1;
        using (var form = new StkAdjustForm(rows, single))
        {
            if (form.ShowDialog() != Forms.DialogResult.OK) return;
            try
            {
                WriteRows(document, rows, form.Values, single, StkRoundingSettings.Load().Statistics);
            }
            catch (System.Exception ex)
            {
                editor.WriteMessage("\nHA_STK: không thể ghi block hiệu chỉnh: " + ex.Message);
                return;
            }
        }

        editor.WriteMessage($"\nHA_STK: đã hiệu chỉnh {rows.Count} block STK_UNIT; bỏ qua {ignored} block không thuộc STK.");
    }

    private static List<StkAdjustRow> ReadRows(Database database, ObjectId[] selected, out int ignored)
    {
        var rows = new List<StkAdjustRow>();
        ignored = 0;
        using (Transaction transaction = database.TransactionManager.StartTransaction())
        {
            foreach (ObjectId id in selected)
            {
                var block = transaction.GetObject(id, OpenMode.ForRead) as BlockReference;
                if (block == null) { ignored++; continue; }

                var definition = transaction.GetObject(block.BlockTableRecord, OpenMode.ForRead) as BlockTableRecord;
                if (definition == null || !definition.Name.Equals(StkBlockNames.SharedStatisticsUnit, StringComparison.OrdinalIgnoreCase))
                {
                    ignored++;
                    continue;
                }

                var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (ObjectId attributeId in block.AttributeCollection)
                {
                    var attribute = transaction.GetObject(attributeId, OpenMode.ForRead) as AttributeReference;
                    if (attribute != null) values[attribute.Tag.Trim()] = attribute.TextString ?? string.Empty;
                }

                rows.Add(new StkAdjustRow(id, block.Position.Y, values));
            }
            transaction.Commit();
        }
        return rows;
    }

    private static void WriteRows(Document document, IReadOnlyList<StkAdjustRow> rows, IReadOnlyDictionary<string, string> values, bool single, int roundingDigits)
    {
        decimal baseLabel = 0m;
        bool hasNumericBaseLabel = !single &&
            values.TryGetValue("SH", out string baseLabelText) &&
            TryParseShBase(baseLabelText, out baseLabel);
        var orderedRows = rows.OrderByDescending(row => row.Elevation).ToArray();

        using (document.LockDocument())
        using (Transaction transaction = document.Database.TransactionManager.StartTransaction())
        {
            foreach (StkAdjustRow row in rows)
            {
                var block = transaction.GetObject(row.Id, OpenMode.ForRead) as BlockReference;
                if (block == null) continue;

                var effective = new Dictionary<string, string>(row.Values, StringComparer.OrdinalIgnoreCase);
                foreach (var item in values)
                {
                    if (single || !string.IsNullOrWhiteSpace(item.Value))
                        effective[item.Key] = item.Value;
                }

                if (single || (values.TryGetValue("SL1", out string changedSl1) && !string.IsNullOrWhiteSpace(changedSl1)) ||
                    (values.TryGetValue("SLCK", out string changedCount) && !string.IsNullOrWhiteSpace(changedCount)))
                {
                    if (!row.Values.TryGetValue("SL1", out string oldSl1Text) ||
                        !row.Values.TryGetValue("SLA", out string oldSlaText) ||
                        !effective.TryGetValue("SL1", out string newSl1Text) ||
                        !StkAdjustForm.TryParseDecimal(oldSl1Text, out decimal oldSl1) ||
                        !StkAdjustForm.TryParseDecimal(oldSlaText, out decimal oldSla) ||
                        !StkAdjustForm.TryParseDecimal(newSl1Text, out decimal newSl1) || oldSl1 <= 0)
                        throw new InvalidOperationException("Không đọc được SL1 và SLA để xác định số cấu kiện.");
                    decimal count = decimal.Floor(oldSla / oldSl1);
                    if (!single && values.TryGetValue("SLCK", out string countText) && !string.IsNullOrWhiteSpace(countText) &&
                        StkAdjustForm.TryParseDecimal(countText, out decimal enteredCount)) count = enteredCount;
                    effective["SLA"] = (newSl1 * count).ToString("0.###", CultureInfo.InvariantCulture);
                }

                bool recalculate = single || (values.TryGetValue("SL1", out string editedSl1) && !string.IsNullOrWhiteSpace(editedSl1)) ||
                    (values.TryGetValue("SLCK", out string editedCount) && !string.IsNullOrWhiteSpace(editedCount));
                if (recalculate && effective.TryGetValue("SLA", out string totalText) &&
                    effective.TryGetValue("DAI", out string lengthText) &&
                    StkAdjustForm.TryParseDecimal(totalText, out decimal total) &&
                    StkAdjustForm.TryParseDecimal(lengthText, out decimal length))
                    effective["TCD"] = (length * total / 1000m).ToString("0.###", CultureInfo.InvariantCulture);

                if (!single && hasNumericBaseLabel && effective.ContainsKey("SH"))
                {
                    int rank = Array.IndexOf(orderedRows, row);
                    effective["SH"] = (baseLabel + Math.Max(0, rank)).ToString("0.###", CultureInfo.CurrentCulture);
                }

                if (recalculate && TryCalculateMass(effective, roundingDigits, out string calculatedMass))
                    effective["TL"] = calculatedMass;

                foreach (ObjectId attributeId in block.AttributeCollection)
                {
                    var attribute = transaction.GetObject(attributeId, OpenMode.ForWrite) as AttributeReference;
                    if (attribute == null || !EditableTags.Contains(attribute.Tag.Trim(), StringComparer.OrdinalIgnoreCase)) continue;
                    if (!effective.TryGetValue(attribute.Tag.Trim(), out string text)) continue;
                    if (!single && string.IsNullOrWhiteSpace(text)) continue;
                    attribute.TextString = text;
                }
            }
            transaction.Commit();
        }
    }

    private static bool TryCalculateMass(IReadOnlyDictionary<string, string> values, int roundingDigits, out string mass)
    {
        mass = string.Empty;
        if (!values.TryGetValue("SHOW", out string show) ||
            !values.TryGetValue("SLA", out string quantityText) ||
            !values.TryGetValue("DAI", out string lengthText)) return false;
        if (!StkAdjustFlow.StkAdjustForm.TryParseDecimal(quantityText, out decimal quantity) ||
            !StkAdjustFlow.StkAdjustForm.TryParseDecimal(lengthText, out decimal length) ||
            !StkAdjustFlow.StkAdjustForm.TryParseDecimal(StkAdjustFlow.StkAdjustForm.ResolveMo(show), out decimal mo)) return false;

        mass = StkRoundingSettings.Format(Math.Round(mo * length * quantity / 1000m, roundingDigits, MidpointRounding.AwayFromZero), roundingDigits);
        return true;
    }

    private static bool TryParseShBase(string text, out decimal value)
    {
        value = 0m;
        return decimal.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
               decimal.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private sealed class StkAdjustRow
    {
        internal ObjectId Id { get; }
        internal double Elevation { get; }
        internal Dictionary<string, string> Values { get; }

        internal StkAdjustRow(ObjectId id, double elevation, Dictionary<string, string> values)
        {
            Id = id;
            Elevation = elevation;
            Values = values;
        }
    }

    private sealed class StkAdjustForm : Forms.Form
    {
        private static readonly int[][] PickerLayout =
        {
            new[] { 1, 2, 3 }, new[] { 2, 60, 3 }, new[] { 3, 118, 3 }, new[] { 4, 176, 3 }, new[] { 5, 234, 3 }, new[] { 6, 292, 3 },
            new[] { 7, 2, 61 }, new[] { 8, 60, 61 }, new[] { 9, 118, 61 }, new[] { 10, 176, 61 },
            new[] { 11, 2, 119 },
            new[] { 12, 2, 177 }, new[] { 98, 60, 177 },
            new[] { 13, 2, 235 },
            new[] { 99, 2, 293 }, new[] { 91, 60, 293 }
        };

        private static readonly Dictionary<int, string> PickerResourceNames =
            new Dictionary<int, string>
            {
                [1] = "T01_GOC_DEU_CANH", [2] = "T02_GOC_KHONG_DEU_CANH", [3] = "T03_THEP_I",
                [4] = "T04_THEP_H", [5] = "T05_THEP_C", [6] = "T06_THEP_C_CANH_SONG_CONG",
                [7] = "T07_THEP_HOP", [8] = "T08_XA_GO_C", [9] = "T09_XA_GO_Z", [10] = "T10_THEP_ONG",
                [11] = "T11_THEP_TO_HOP", [12] = "T12_THEP_BAN", [13] = "T13_BU_LONG",
                [91] = "T91_USER_DEFINE2", [98] = "T98_ST", [99] = "T99_USER_DEFINE"
            };

        private readonly bool _single;
        private int _typeCode;
        private bool _typeChanged;
        private readonly Forms.ComboBox _show;
        private readonly Forms.PictureBox _icon;
        private readonly Forms.TextBox _mo;
        private readonly Dictionary<string, Forms.TextBox> _inputs =
            new Dictionary<string, Forms.TextBox>(StringComparer.OrdinalIgnoreCase);

        internal IReadOnlyDictionary<string, string> Values
        {
            get
            {
                var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                if (_single) result["SHOW"] = _show.Text;
                if (_single || _typeChanged) result["TYPE"] = _typeCode.ToString(CultureInfo.InvariantCulture);
                foreach (var item in _inputs) result[item.Key] = item.Value.Text;
                return result;
            }
        }

        internal StkAdjustForm(IReadOnlyList<StkAdjustRow> rows, bool single)
        {
            _single = single;
            _typeCode = ReadTypeCode(rows);
            Text = "HA STK";
            ClientSize = new System.Drawing.Size(380, 285);
            FormBorderStyle = Forms.FormBorderStyle.FixedDialog;
            StartPosition = Forms.FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            if (!single)
            {
                Text = "Hieu chinh thong ke";
                ClientSize = new System.Drawing.Size(265, 145);
                var panel = new Forms.Panel { Location = new System.Drawing.Point(12, 8), Size = new System.Drawing.Size(116, 128), BorderStyle = Forms.BorderStyle.FixedSingle };
                string[] names = { "SH", "SL1", "SLCK" };
                for (int i = 0; i < names.Length; i++)
                {
                    panel.Controls.Add(new Forms.Label { Text = names[i], Location = new System.Drawing.Point(10, 14 + 27 * i), AutoSize = true });
                    var box = new Forms.TextBox { Location = new System.Drawing.Point(50, 10 + 27 * i), Size = new System.Drawing.Size(48, 21) };
                    _inputs[names[i]] = box;
                    panel.Controls.Add(box);
                }
                Controls.Add(panel);
                var accept = new Forms.Button { Text = "Chấp nhận", Location = new System.Drawing.Point(173, 20), Size = new System.Drawing.Size(78, 29) };
                accept.Click += (sender, e) => { if (ValidateInput()) DialogResult = Forms.DialogResult.OK; };
                var clear = new Forms.Button { Text = "Hủy nhập", Location = new System.Drawing.Point(173, 56), Size = new System.Drawing.Size(78, 29) };
                clear.Click += (sender, e) => { foreach (var box in _inputs.Values) box.Clear(); };
                var cancel = new Forms.Button { Text = "Thoát", Location = new System.Drawing.Point(173, 92), Size = new System.Drawing.Size(78, 29), DialogResult = Forms.DialogResult.Cancel };
                Controls.Add(accept); Controls.Add(clear); Controls.Add(cancel);
                AcceptButton = accept; CancelButton = cancel;
                return;
            }

            var group = new Forms.GroupBox
            {
                Text = "Thống Kê",
                Location = new System.Drawing.Point(10, 8),
                Size = new System.Drawing.Size(360, 210)
            };

            _icon = new Forms.PictureBox
            {
                Location = new System.Drawing.Point(10, 24),
                Size = new System.Drawing.Size(52, 52),
                BorderStyle = Forms.BorderStyle.Fixed3D,
                SizeMode = Forms.PictureBoxSizeMode.Zoom,
                Image = LoadTypeIcon(_typeCode)
            };
            _icon.Click += (sender, e) => ShowTypePicker();
            group.Controls.Add(_icon);

            string showValue = GetCommonValue(rows, "SHOW");
            _show = new Forms.ComboBox
            {
                Location = new System.Drawing.Point(10, 80),
                Size = new System.Drawing.Size(155, 23),
                DropDownStyle = Forms.ComboBoxStyle.DropDown,
                Text = showValue
            };
            _show.TextChanged += (sender, e) => RefreshMassUnit();
            LoadShowOptions(_typeCode, showValue);
            group.Controls.Add(_show);

            AddField(group, rows, "Số hiệu", "SH", new System.Drawing.Point(10, 120), 48);
            AddField(group, rows, "Số lượng", "SL1", new System.Drawing.Point(10, 156), 48);
            _mo = AddReadOnlyField(group, "mo (kg/m) ....", ResolveMo(showValue), new System.Drawing.Point(180, 120), 82);
            AddField(group, rows, "L ..............", "DAI", new System.Drawing.Point(180, 156), 82);
            Controls.Add(group);

            var update = new Forms.Button
            {
                Text = "Cập nhật",
                Location = new System.Drawing.Point(155, 245),
                Size = new System.Drawing.Size(95, 34)
            };
            update.Click += (sender, e) =>
            {
                if (ValidateInput()) DialogResult = Forms.DialogResult.OK;
            };
            var exit = new Forms.Button
            {
                Text = "Thoát",
                Location = new System.Drawing.Point(265, 245),
                Size = new System.Drawing.Size(95, 34)
            };
            exit.Click += (sender, e) => DialogResult = Forms.DialogResult.Cancel;
            Controls.Add(update);
            Controls.Add(exit);
            AcceptButton = update;
            CancelButton = exit;
        }

        private static System.Drawing.Image LoadTypeIcon(int typeCode)
        {
            var assembly = typeof(StkAdjustForm).Assembly;
            string prefix = typeCode.ToString("00", CultureInfo.InvariantCulture);
            string resourcePrefix = "HA_STK.Images.KCS_STK.g.resources__resources_t" + prefix + "_";
            string resourceName = Array.Find(assembly.GetManifestResourceNames(),
                name => name.StartsWith(resourcePrefix, StringComparison.OrdinalIgnoreCase));
            if (resourceName == null) return null;

            using (var stream = assembly.GetManifestResourceStream(resourceName))
            using (var source = System.Drawing.Image.FromStream(stream))
            {
                return new System.Drawing.Bitmap(source);
            }
        }

        private static string GetCommonValue(IReadOnlyList<StkAdjustRow> rows, string tag)
        {
            if (rows.Count == 0 || !rows[0].Values.TryGetValue(tag, out string first)) return string.Empty;
            for (int i = 1; i < rows.Count; i++)
                if (!rows[i].Values.TryGetValue(tag, out string current) || !current.Equals(first, StringComparison.OrdinalIgnoreCase))
                    return string.Empty;
            return first ?? string.Empty;
        }

        private void AddField(Forms.Control parent, IReadOnlyList<StkAdjustRow> rows, string label, string tag, System.Drawing.Point location, int width)
        {
            parent.Controls.Add(new Forms.Label
            {
                Text = label,
                Location = location,
                AutoSize = true
            });
            string value = tag.Equals("SH", StringComparison.OrdinalIgnoreCase) && !_single
                ? string.Empty
                : GetCommonValue(rows, tag);
            var box = new Forms.TextBox
            {
                Location = new System.Drawing.Point(location.X + 78, location.Y - 3),
                Size = new System.Drawing.Size(width, 21),
                Text = value,
                TextAlign = Forms.HorizontalAlignment.Right
            };
            _inputs[tag] = box;
            parent.Controls.Add(box);
        }

        private static Forms.TextBox AddReadOnlyField(Forms.Control parent, string label, string value, System.Drawing.Point location, int width)
        {
            parent.Controls.Add(new Forms.Label
            {
                Text = label,
                Location = location,
                AutoSize = true
            });
            var box = new Forms.TextBox
            {
                Location = new System.Drawing.Point(location.X + 100, location.Y - 3),
                Size = new System.Drawing.Size(width, 21),
                Text = value,
                ReadOnly = true,
                Enabled = false,
                TextAlign = Forms.HorizontalAlignment.Right
            };
            parent.Controls.Add(box);
            return box;
        }

        private static int ReadTypeCode(IReadOnlyList<StkAdjustRow> rows)
        {
            if (rows.Count == 0 || !rows[0].Values.TryGetValue("TYPE", out string typeText)) return 1;
            return int.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int type) && PickerResourceNames.ContainsKey(type)
                ? type
                : 1;
        }

        private void ShowTypePicker()
        {
            using (var picker = new StkTypePickerForm(_typeCode))
            {
                if (picker.ShowDialog(this) != Forms.DialogResult.OK) return;
                ApplyTypeSelection(picker.SelectedTypeCode);
            }
        }

        private void ApplyTypeSelection(int typeCode)
        {
            if (!PickerResourceNames.ContainsKey(typeCode)) return;
            _typeCode = typeCode;
            _typeChanged = true;
            var old = _icon.Image;
            _icon.Image = LoadTypeIcon(typeCode);
            if (old != null) old.Dispose();
            LoadShowOptions(typeCode, _show.Text);
            RefreshMassUnit();
        }

        private void LoadShowOptions(int typeCode, string preferred)
        {
            List<string> options = LoadCatalogDesignations(typeCode);
            if (typeCode == 91) options = LoadUserDesignations();
            _show.BeginUpdate();
            try
            {
                _show.Items.Clear();
                foreach (string option in options) _show.Items.Add(option);
                _show.DropDownStyle = options.Count > 0 ? Forms.ComboBoxStyle.DropDownList : Forms.ComboBoxStyle.DropDown;
                int selected = options.FindIndex(option => option.Equals(preferred, StringComparison.OrdinalIgnoreCase));
                if (selected >= 0) _show.SelectedIndex = selected;
                else if (options.Count > 0) _show.SelectedIndex = 0;
                else _show.Text = preferred ?? string.Empty;
            }
            finally
            {
                _show.EndUpdate();
            }
        }

        private static List<string> LoadCatalogDesignations(int typeCode)
        {
            var result = new List<string>();
            if (typeCode < 1 || typeCode > 10) return result;
            string path = StkRowPlan.CatalogPath.Replace("user_define.txt", "KCS Steel v2.txt");
            if (!System.IO.File.Exists(path)) return result;
            foreach (string line in System.IO.File.ReadLines(path))
            {
                if (ReadJsonInt(line, "typeid") != typeCode) continue;
                string designation = BuildDesignation(line);
                if (designation.Length > 0 && !result.Contains(designation, StringComparer.OrdinalIgnoreCase)) result.Add(designation);
            }
            return result;
        }

        private static List<string> LoadUserDesignations()
        {
            var result = new List<string>();
            string path = StkRowPlan.CatalogPath;
            if (!System.IO.File.Exists(path)) return result;
            foreach (string line in System.IO.File.ReadLines(path))
            {
                string[] parts = line.Split('$');
                if (parts.Length < 3) continue;
                string designation = parts[1].Trim();
                if (designation.Length > 0 && !result.Contains(designation, StringComparer.OrdinalIgnoreCase)) result.Add(designation);
            }
            return result;
        }

        private void RefreshMassUnit()
        {
            if (_mo != null) _mo.Text = ResolveMo(_show.Text);
        }

        internal static string ResolveMo(string show)
        {
            if (string.IsNullOrWhiteSpace(show)) return string.Empty;
            string path = StkRowPlan.CatalogPath.Replace("user_define.txt", "KCS Steel v2.txt");
            if (!System.IO.File.Exists(path)) return string.Empty;
            string normalized = show.Trim().ToUpperInvariant().Replace(" ", string.Empty);
            foreach (string line in System.IO.File.ReadLines(path))
            {
                string[] parts = line.Split(new[] { '"', ':' , ',' });
                if (parts.Length < 2 || !line.Contains("\"mo\"")) continue;
                string designation = BuildDesignation(line);
                if (!designation.Equals(normalized, StringComparison.OrdinalIgnoreCase)) continue;
                int marker = line.IndexOf("\"mo\":", StringComparison.OrdinalIgnoreCase);
                string number = line.Substring(marker + 5).TrimStart();
                int end = 0;
                while (end < number.Length && (char.IsDigit(number[end]) || number[end] == '.' || number[end] == '-')) end++;
                if (decimal.TryParse(number.Substring(0, end), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal mo))
                    return mo.ToString("0.##", CultureInfo.InvariantCulture);
            }

            string customPath = StkRowPlan.CatalogPath;
            if (System.IO.File.Exists(customPath))
            {
                foreach (string line in System.IO.File.ReadLines(customPath))
                {
                    string[] parts = line.Split('$');
                    if (parts.Length < 3 || !parts[1].Trim().Equals(show.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                    if (decimal.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal mo))
                        return mo.ToString("0.##", CultureInfo.InvariantCulture);
                }
            }
            return string.Empty;
        }

        internal static bool TryParseDecimal(string text, out decimal value)
        {
            return decimal.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
                   decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        private static string BuildDesignation(string line)
        {
            int type = ReadJsonInt(line, "typeid");
            double[] size = { ReadJsonDouble(line, "size1"), ReadJsonDouble(line, "size2"), ReadJsonDouble(line, "size3"), ReadJsonDouble(line, "size4") };
            string prefix = type == 1 || type == 2 ? "L-" : type == 3 || type == 4 ? "H-" :
                type == 5 || type == 6 || type == 8 ? "C-" : type == 7 ? "Hộp-" :
                type == 9 ? "Z-" : type == 10 ? "Pile-" : string.Empty;
            if (prefix.Length == 0) return string.Empty;
            var values = size.Where(value => Math.Abs(value) > 0.000001).Select(value => value.ToString("0.###", CultureInfo.InvariantCulture));
            return prefix + string.Join("x", values).ToUpperInvariant();
        }

        private static int ReadJsonInt(string line, string key)
        {
            return int.TryParse(ReadJsonNumber(line, key), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
        }

        private static double ReadJsonDouble(string line, string key)
        {
            return double.TryParse(ReadJsonNumber(line, key), NumberStyles.Float, CultureInfo.InvariantCulture, out double value) ? value : 0;
        }

        private static string ReadJsonNumber(string line, string key)
        {
            int marker = line.IndexOf("\"" + key + "\":", StringComparison.OrdinalIgnoreCase);
            if (marker < 0) return string.Empty;
            string number = line.Substring(marker + key.Length + 3).TrimStart();
            int end = 0;
            while (end < number.Length && (char.IsDigit(number[end]) || number[end] == '.' || number[end] == '-')) end++;
            return number.Substring(0, end);
        }

        private sealed class StkTypePickerForm : Forms.Form
        {
            internal int SelectedTypeCode { get; private set; }

            internal StkTypePickerForm(int currentTypeCode)
            {
                Text = "Chọn loại thép";
                Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
                FormBorderStyle = Forms.FormBorderStyle.FixedSingle;
                MaximizeBox = false;
                MinimizeBox = false;
                ShowIcon = false;
                StartPosition = Forms.FormStartPosition.CenterParent;
                ClientSize = new System.Drawing.Size(347, 348);
                SelectedTypeCode = currentTypeCode;

                foreach (int[] item in PickerLayout)
                {
                    int typeCode = item[0];
                    var button = new Forms.PictureBox
                    {
                        Name = "picType" + typeCode.ToString("00", CultureInfo.InvariantCulture),
                        Location = new System.Drawing.Point(item[1], item[2]),
                        Size = new System.Drawing.Size(52, 52),
                        SizeMode = Forms.PictureBoxSizeMode.Zoom,
                        BorderStyle = Forms.BorderStyle.Fixed3D,
                        Image = LoadTypeIcon(typeCode),
                        Cursor = Forms.Cursors.Hand,
                        TabStop = false
                    };
                    button.Click += (sender, e) =>
                    {
                        SelectedTypeCode = typeCode;
                        DialogResult = Forms.DialogResult.OK;
                    };
                    Controls.Add(button);
                }
            }
        }

        private bool ValidateInput()
        {
            if (!_single && !string.IsNullOrWhiteSpace(_inputs["SH"].Text) &&
                (!TryParseDecimal(_inputs["SH"].Text, out decimal sh) || sh <= 1 || sh != decimal.Truncate(sh)))
            {
                Forms.MessageBox.Show("SH phải là số nguyên > 1!", "Lỗi:", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error);
                _inputs["SH"].Focus();
                return false;
            }
            foreach (string tag in (_single ? new[] { "SL1", "DAI" } : new[] { "SL1", "SLCK" }))
            {
                string text = _inputs[tag].Text.Trim();
                if (!_single && text.Length == 0) continue;
                if (TryParseDecimal(text, out decimal number) && number > (_single ? 0 : 1) &&
                    (tag == "DAI" || number == decimal.Truncate(number))) continue;
                string message = !_single ? tag + " phải là số nguyên > 1!" : tag + " phải là số dương hợp lệ.";
                Forms.MessageBox.Show(message, "Lỗi:", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Error);
                _inputs[tag].Focus();
                return false;
            }
            return true;
        }
    }
}
