using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Ctl = System.Windows.Controls;
using Wpf = System.Windows;

namespace HA_STK;

// Independent CAD-side port of the verified selection/read/form/write seam.
// It intentionally does not copy the original KCS form or its decompiled helpers.
internal static class StkAdjustFlow
{
    private static readonly string[] EditableTags =
    {
        "SHOW", "SH", "DAI", "SL1", "SLA", "TL", "TYPE", "TCD", "TDT"
    };

    private static readonly HashSet<string> NumericTags =
        new HashSet<string>(new[] { "DAI", "SL1", "SLA", "TL", "TCD" }, StringComparer.OrdinalIgnoreCase);

    // ASSUMPTION stk-lisp-insert-single: reuse the editor and existing unit-block writer for one new row.
    internal static void InsertSingle(Document document)
    {
        var initial = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["TYPE"] = "1", ["SHOW"] = "", ["SH"] = "1", ["SL1"] = "1",
            ["SLA"] = "1", ["DAI"] = "1"
        };
        var form = new StkAdjustForm(new[] { new StkAdjustRow(ObjectId.Null, 0, initial) }, true);
        if (form.ShowDialog() != true) return;
        var values = new Dictionary<string, string>(initial, StringComparer.OrdinalIgnoreCase);
        foreach (var item in form.Values) values[item.Key] = item.Value;
        if (!StkAdjustForm.TryParseDecimal(values["SL1"], out decimal quantity) ||
            !StkAdjustForm.TryParseDecimal(values["DAI"], out decimal length) ||
            !StkAdjustForm.TryParseDecimal(values["SCALE"], out decimal scale)) return;
        values["SLA"] = values["SL1"];
        values["TCD"] = (length * quantity / 1000m).ToString("0.############################", CultureInfo.InvariantCulture);
        values["TDT"] = "-";
        try
        {
            int digits = StkRoundingSettings.Load().Statistics;
            int type = int.TryParse(values["TYPE"], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0;
            if (type == 11 || type == 12 || type == 13 || type == 98)
            {
                // ASSUMPTION stk-lisp-insert-single: reuse special-section totals from import.
                if (!RecalculateSpecialTotals(values, type, digits))
                    throw new InvalidOperationException("Không xác định được kích thước tiết diện đã chọn.");
            }
            else
            {
                if (!TryCalculateMass(values, digits, out string mass))
                    throw new InvalidOperationException("Không xác định được khối lượng đơn vị của tiết diện đã chọn.");
                values["TL"] = mass;
            }
            PromptPointResult point = document.Editor.GetPoint("\nChọn điểm chèn: ");
            if (point.Status != PromptStatus.OK) return;
            using (document.LockDocument())
            {
                if (!StkBlockInserter.EnsureDefinitionFromStyleDrawing(document.Database,
                    StkBlockNames.SharedStyleDrawingPath, StkBlockNames.SharedStatisticsUnit,
                    out _, out _, out string error)) throw new InvalidOperationException(error);
                using (Transaction tr = document.Database.TransactionManager.StartTransaction())
                {
                    var blocks = (BlockTable)tr.GetObject(document.Database.BlockTableId, OpenMode.ForRead);
                    var space = (BlockTableRecord)tr.GetObject(document.Database.CurrentSpaceId, OpenMode.ForWrite);
                    if (!StkBlockInserter.TryInsertNamed(tr, blocks, space, StkBlockNames.SharedStatisticsUnit,
                        point.Value, scale, out BlockReference block))
                        throw new InvalidOperationException("Không tìm thấy block STK_UNIT.");
                    StkRowPlan.FillAttributes(tr, block, values);
                    tr.Commit();
                }
            }
        }
        catch (System.Exception ex)
        {
            document.Editor.WriteMessage("\nHA_STK: không thể chèn thống kê: " + ex.Message);
        }
    }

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
        {
            var form = new StkAdjustForm(rows, single);
            if (form.ShowDialog() != true) return;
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
        // ASSUMPTION stk-lisp-adjust-recalculation: CTK-derived count and ordering require original STK verification.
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

                bool Changed(string key) => values.TryGetValue(key, out string newValue) &&
                    (!row.Values.TryGetValue(key, out string oldValue) || !string.Equals(newValue, oldValue,
                        key.Equals("SHOW", StringComparison.OrdinalIgnoreCase) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal));
                if (single && !Changed("SHOW") && row.Values.TryGetValue("SHOW", out string originalShow))
                    effective["SHOW"] = originalShow;
                bool singleQuantityChanged = single && Changed("SL1");
                if (singleQuantityChanged || (!single && values.TryGetValue("SL1", out string changedSl1) && !string.IsNullOrWhiteSpace(changedSl1)) ||
                    (values.TryGetValue("SLCK", out string changedCount) && !string.IsNullOrWhiteSpace(changedCount)))
                {
                    if (!effective.TryGetValue("SL1", out string newSl1Text) ||
                        !StkAdjustForm.TryParseDecimal(newSl1Text, out decimal newSl1) || newSl1 <= 0)
                        throw new InvalidOperationException("Không đọc được SL1 để tính số lượng.");
                    decimal count;
                    if (!single && values.TryGetValue("SLCK", out string countText) && !string.IsNullOrWhiteSpace(countText) &&
                        StkAdjustForm.TryParseDecimal(countText, out decimal enteredCount)) count = enteredCount;
                    else
                    {
                        if (!row.Values.TryGetValue("SL1", out string oldSl1Text) ||
                            !row.Values.TryGetValue("SLA", out string oldSlaText) ||
                            !StkAdjustForm.TryParseDecimal(oldSl1Text, out decimal oldSl1) ||
                            !StkAdjustForm.TryParseDecimal(oldSlaText, out decimal oldSla) || oldSl1 <= 0)
                            throw new InvalidOperationException("Không đọc được SL1 và SLA để xác định số cấu kiện.");
                        // ASSUMPTION stk-lisp-single-count-ctk: single follows CTK's rounded internal count.
                        count = single ? Convert.ToInt32(oldSla / oldSl1) : decimal.Floor(oldSla / oldSl1);
                    }
                    effective["SLA"] = (newSl1 * count).ToString("0.###", CultureInfo.InvariantCulture);
                }

                bool recalculate = (single && (singleQuantityChanged || Changed("DAI") || Changed("SHOW") || Changed("TYPE"))) ||
                    (!single && values.TryGetValue("SL1", out string editedSl1) && !string.IsNullOrWhiteSpace(editedSl1)) ||
                    (values.TryGetValue("SLCK", out string editedCount) && !string.IsNullOrWhiteSpace(editedCount));
                int effectiveType = effective.TryGetValue("TYPE", out string typeText) &&
                    int.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedType) ? parsedType : 0;
                bool specialType = effectiveType == 11 || effectiveType == 12 || effectiveType == 13 || effectiveType == 98;
                if (Changed("TYPE") && effectiveType != 12 && effectiveType != 98)
                    effective["TDT"] = "-";
                if (recalculate && specialType && !RecalculateSpecialTotals(effective, effectiveType, roundingDigits))
                    throw new InvalidOperationException("Không đọc được kích thước tiết diện để tính lại khối lượng.");
                if (recalculate && !specialType && effective.TryGetValue("SLA", out string totalText) &&
                    effective.TryGetValue("DAI", out string lengthText) &&
                    StkAdjustForm.TryParseDecimal(totalText, out decimal total) &&
                    StkAdjustForm.TryParseDecimal(lengthText, out decimal length))
                    effective["TCD"] = (length * total / 1000m).ToString("0.############################", CultureInfo.InvariantCulture);

                if (!single && hasNumericBaseLabel && effective.ContainsKey("SH"))
                {
                    int rank = Array.IndexOf(orderedRows, row);
                    effective["SH"] = (baseLabel + Math.Max(0, rank)).ToString("0.###", CultureInfo.CurrentCulture);
                }

                if (recalculate && !specialType)
                {
                    if (!TryCalculateMass(effective, roundingDigits, out string calculatedMass))
                        throw new InvalidOperationException("Không xác định được khối lượng đơn vị để tính lại; các giá trị cũ được giữ nguyên.");
                    effective["TL"] = calculatedMass;
                }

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

    // ASSUMPTION stk-lisp-adjust-special-totals: reuse the sampled import helpers for adjustment.
    private static bool RecalculateSpecialTotals(Dictionary<string, string> values, int type, int roundingDigits)
    {
        if (type == 13)
        {
            values["TL"] = "-";
            values["TCD"] = "-";
            values["TDT"] = "-";
            return true;
        }
        if (!values.TryGetValue("SHOW", out string show) ||
            !values.TryGetValue("SLA", out string quantityText) ||
            !values.TryGetValue("DAI", out string lengthText) ||
            !StkAdjustForm.TryParseDecimal(quantityText, out decimal quantity) ||
            !StkAdjustForm.TryParseDecimal(lengthText, out decimal length)) return false;

        string prefix = type == 11 ? "H-" : type == 12 ? "-" : "S x t -";
        if (!show.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;
        string[] parts = show.Substring(prefix.Length).Split(new[] { 'x', 'X' });
        int expected = type == 11 ? 4 : type == 12 ? 3 : 2;
        if (parts.Length != expected) return false;
        var size = new decimal[expected];
        for (int i = 0; i < expected; i++)
            if (!StkAdjustForm.TryParseDecimal(parts[i], out size[i])) return false;

        decimal mass;
        if (type == 11)
        {
            decimal section = 2m * size[1] * size[3] + (size[0] - 2m * size[3]) * size[2];
            mass = section * 7850m / 1000000m * length / 1000m * quantity;
            values["TCD"] = (length * quantity / 1000m).ToString("0.############################", CultureInfo.InvariantCulture);
            values["TDT"] = "-";
        }
        else
        {
            decimal area = type == 12 ? size[0] * size[1] : size[0];
            mass = size[0] * size[1] * (type == 12 ? size[2] : 1m) * 7850m / 1000000000m * quantity;
            values["TCD"] = "-";
            values["TDT"] = (area * quantity / 1000000m).ToString("0.############################", CultureInfo.InvariantCulture);
        }
        values["TL"] = StkRoundingSettings.Format(Math.Round(mass, roundingDigits, MidpointRounding.AwayFromZero), roundingDigits);
        return true;
    }

    private static bool TryCalculateMass(IReadOnlyDictionary<string, string> values, int roundingDigits, out string mass)
    {
        mass = string.Empty;
        if (!values.TryGetValue("SHOW", out string show) ||
            !values.TryGetValue("SLA", out string quantityText) ||
            !values.TryGetValue("DAI", out string lengthText)) return false;
        int typeCode = values.TryGetValue("TYPE", out string typeText) &&
            int.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedType) ? parsedType : 0;
        if (!StkAdjustFlow.StkAdjustForm.TryParseDecimal(quantityText, out decimal quantity) ||
            !StkAdjustFlow.StkAdjustForm.TryParseDecimal(lengthText, out decimal length) ||
            !StkAdjustFlow.StkAdjustForm.TryParseDecimal(StkAdjustFlow.StkAdjustForm.ResolveMo(show, typeCode), out decimal mo)) return false;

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

    private sealed class StkAdjustForm
    {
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
        private readonly bool _inserting;
        private int _typeCode;
        private bool _typeChanged;
        private readonly Wpf.Window _window;
        private readonly Ctl.Image _imgType;
        private readonly Ctl.ComboBox _show;
        private readonly Ctl.TextBox _mo;
        private readonly Ctl.TextBox[] _sizes = new Ctl.TextBox[4];
        private bool _sizesDirty;
        private bool _loadingSizes;
        private bool _moDirty;
        private bool _loadingMo;
        private readonly Dictionary<string, Ctl.TextBox> _inputs =
            new Dictionary<string, Ctl.TextBox>(StringComparer.OrdinalIgnoreCase);

        internal IReadOnlyDictionary<string, string> Values
        {
            get
            {
                var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                if (_single)
                {
                    string show = ComboText();
                    if (_sizesDirty && SpecialSizeCount(_typeCode) > 0)
                    {
                        var dimensions = new decimal[4];
                        for (int i = 0; i < SpecialSizeCount(_typeCode); i++)
                            TryParseDecimal(_sizes[i].Text, out dimensions[i]);
                        show = StkRowPlan.FormatStandardDesignation(_typeCode, dimensions[0], dimensions[1], dimensions[2], dimensions[3], 0m);
                    }
                    if (_typeCode == 99 && _moDirty && TryParseDecimal(_mo.Text, out decimal unitMass))
                        show = "Mo-" + unitMass.ToString(CultureInfo.InvariantCulture);
                    result["SHOW"] = show;
                }
                if (_typeChanged) result["TYPE"] = _typeCode.ToString(CultureInfo.InvariantCulture);
                if (_inserting) result["SCALE"] = ((Ctl.TextBox)_window.FindName("txtScale")).Text;
                foreach (var item in _inputs) result[item.Key] = item.Value.Text;
                return result;
            }
        }

        internal StkAdjustForm(IReadOnlyList<StkAdjustRow> rows, bool single)
        {
            _single = single;
            _inserting = single && rows.Count == 1 && rows[0].Id.IsNull;
            _typeCode = ReadTypeCode(rows);
            _window = StkWpfDialogs.LoadWindow(single ? "StkAdjustSingle.xaml" : "StkAdjustMulti.xaml");
            StkWpfDialogs.AttachHeader(_window);

            if (!single)
            {
                foreach (string tag in new[] { "SH", "SL1", "SLCK" })
                    _inputs[tag] = (Ctl.TextBox)_window.FindName("txt" + tag);
                ((Ctl.Button)_window.FindName("butOK")).Click += (sender, e) =>
                {
                    if (ValidateInput()) _window.DialogResult = true;
                };
                ((Ctl.Button)_window.FindName("butNew")).Click += (sender, e) =>
                {
                    foreach (var box in _inputs.Values) box.Clear();
                };
                return;
            }

            _imgType = (Ctl.Image)_window.FindName("imgType");
            _imgType.Source = LoadTypeBitmap(_typeCode);
            _imgType.MouseLeftButtonUp += (sender, e) => ShowTypePicker();
            _show = (Ctl.ComboBox)_window.FindName("cmbShow");
            _mo = (Ctl.TextBox)_window.FindName("txtMo");
            _mo.TextChanged += (sender, e) => { if (!_loadingMo && _typeCode == 99) _moDirty = true; };
            ((Ctl.DockPanel)_window.FindName("scalePanel")).Visibility = _inserting ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
            for (int i = 0; i < _sizes.Length; i++)
            {
                _sizes[i] = (Ctl.TextBox)_window.FindName("txtSize" + (i + 1));
                _sizes[i].TextChanged += (sender, e) => { if (!_loadingSizes) _sizesDirty = true; };
            }
            foreach (string tag in new[] { "SH", "SL1", "DAI" })
            {
                _inputs[tag] = (Ctl.TextBox)_window.FindName("txt" + tag);
                _inputs[tag].Text = GetCommonValue(rows, tag);
            }

            string showValue = GetCommonValue(rows, "SHOW");
            _show.AddHandler(Ctl.TextBox.TextChangedEvent, new Ctl.TextChangedEventHandler((sender, e) => RefreshFromShow()), true);
            _show.SelectionChanged += (sender, e) => RefreshFromShow();
            LoadShowOptions(_typeCode, showValue, preserveUnknown: true);
            LoadSpecialSizes(showValue);
            RefreshMassUnit();

            ((Ctl.Button)_window.FindName("butOK")).Click += (sender, e) =>
            {
                if (ValidateInput()) _window.DialogResult = true;
            };
        }

        internal bool? ShowDialog()
        {
            StkWpfDialogs.SetOwner(_window, null);
            return _window.ShowDialog();
        }

        private static System.Windows.Media.Imaging.BitmapSource LoadTypeBitmap(int typeCode)
        {
            string prefix = "HA_STK.Images.KCS_STK.g.resources__resources_t" + typeCode.ToString("00", CultureInfo.InvariantCulture) + "_";
            string resourceName = Array.Find(typeof(StkAdjustForm).Assembly.GetManifestResourceNames(),
                name => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
            return resourceName == null ? null : StkWpfDialogs.DecodeEmbedded(resourceName);
        }

        private string ComboText()
        {
            if (_show.IsEditable) return _show.Text ?? string.Empty;
            return _show.SelectedItem as string ?? string.Empty;
        }

        private void ShowTypePicker()
        {
            var picker = new StkTypePickerForm(_typeCode, _window);
            if (picker.ShowDialog() != true) return;
            ApplyTypeSelection(picker.SelectedTypeCode);
        }

        private void ApplyTypeSelection(int typeCode)
        {
            if (!PickerResourceNames.ContainsKey(typeCode)) return;
            if (typeCode == _typeCode) return;
            _typeCode = typeCode;
            _typeChanged = true;
            _imgType.Source = LoadTypeBitmap(typeCode);
            LoadShowOptions(typeCode, ComboText());
            LoadSpecialSizes(ComboText());
            RefreshMassUnit();
        }

        private static int SpecialSizeCount(int type)
            => type == 11 ? 4 : type == 12 ? 3 : type == 13 ? 1 : type == 98 ? 2 : 0;

        // Evidence: archive MainForm.ShowSection uses ShowSizeRows(0) for catalog
        // sections; HA keeps catalog dimensions read-only and exposes editable sizes only for special types.
        private static int DisplaySizeCount(int type)
            => type == 1 || type == 3 || type == 5 || type == 6 || type == 10 ? 2 :
               type == 2 || type == 7 ? 3 : type == 4 || type == 8 || type == 9 ? 4 : SpecialSizeCount(type);

        private void LoadSpecialSizes(string show)
        {
            int count = DisplaySizeCount(_typeCode);
            ((Ctl.StackPanel)_window.FindName("dimensionsPanel")).Visibility = count > 0 ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
            string prefix = _typeCode == 1 || _typeCode == 2 ? "L-" :
                _typeCode == 3 || _typeCode == 4 || _typeCode == 11 ? "H-" :
                _typeCode == 5 || _typeCode == 6 || _typeCode == 8 ? "C-" :
                _typeCode == 7 ? "Hộp-" : _typeCode == 9 ? "Z-" : _typeCode == 10 ? "Pile-" :
                _typeCode == 12 ? "-" : _typeCode == 13 ? "Bolt M-" : "S x t -";
            string[] parts = count > 0 && show.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                ? show.Substring(prefix.Length).Split(new[] { 'x', 'X' }) : Array.Empty<string>();
            _loadingSizes = true;
            string[] labels = _typeCode == 11 ? new[] { "H", "B", "Tw", "Tf" } :
                _typeCode == 12 ? new[] { "L1", "L2", "t", "S4" } :
                _typeCode == 13 ? new[] { "Đường kính", "S2", "S3", "S4" } :
                _typeCode == 98 ? new[] { "Diện tích", "t", "S3", "S4" } :
                new[] { "S1", "S2", "S3", "S4" };
            for (int i = 0; i < _sizes.Length; i++)
            {
                ((Ctl.DockPanel)_window.FindName("dimension" + (i + 1))).Visibility = i < count ? Wpf.Visibility.Visible : Wpf.Visibility.Collapsed;
                ((Ctl.TextBlock)_window.FindName("lblSize" + (i + 1))).Text = labels[i];
                _sizes[i].IsReadOnly = SpecialSizeCount(_typeCode) == 0;
                _sizes[i].Text = i < parts.Length ? parts[i] : string.Empty;
            }
            _loadingSizes = false;
            _sizesDirty = _typeChanged && SpecialSizeCount(_typeCode) > 0 && parts.Length != count;
        }

        private void LoadShowOptions(int typeCode, string preferred, bool preserveUnknown = false)
        {
            List<string> options = LoadCatalogDesignations(typeCode);
            if (typeCode == 91) options = LoadUserDesignations();
            int selected = options.FindIndex(option => option.Equals(preferred, StringComparison.OrdinalIgnoreCase));
            if (preserveUnknown && selected < 0 && !string.IsNullOrWhiteSpace(preferred))
            {
                options.Insert(0, preferred);
                selected = 0;
            }
            _show.Items.Clear();
            foreach (string option in options) _show.Items.Add(option);
            _show.IsEditable = options.Count == 0;
            if (selected >= 0) _show.SelectedIndex = selected;
            else if (options.Count > 0) _show.SelectedIndex = 0;
            else _show.Text = preferred ?? string.Empty;
        }

        private void RefreshMassUnit()
        {
            if (_mo == null) return;
            _loadingMo = true;
            _mo.IsEnabled = _typeCode == 99;
            _mo.IsReadOnly = _typeCode != 99;
            _mo.Text = ResolveMo(ComboText(), _typeCode);
            _loadingMo = false;
            _moDirty = false;
        }

        private void RefreshFromShow()
        {
            LoadSpecialSizes(ComboText());
            RefreshMassUnit();
        }

        private bool ValidateInput()
        {
            if (_inserting)
            {
                var scale = (Ctl.TextBox)_window.FindName("txtScale");
                if (!TryParseDecimal(scale.Text, out decimal value) || value <= 0)
                {
                    StkWpfDialogs.ShowMessage(_window, "Tỉ lệ chèn phải là số dương hợp lệ.", "Lỗi:", true);
                    scale.Focus();
                    return false;
                }
            }
            if (_single && _sizesDirty)
            {
                for (int i = 0; i < SpecialSizeCount(_typeCode); i++)
                {
                    if (TryParseDecimal(_sizes[i].Text, out decimal size) && size >= 0) continue;
                    StkWpfDialogs.ShowMessage(_window, "S" + (i + 1) + " phải là số không âm hợp lệ.", "Lỗi:", true);
                    _sizes[i].Focus();
                    return false;
                }
            }
            if (_single && _typeCode == 99 && (_moDirty || _typeChanged) &&
                (!TryParseDecimal(_mo.Text, out decimal mass) || mass <= 0))
            {
                StkWpfDialogs.ShowMessage(_window, "mo phải là số dương hợp lệ.", "Lỗi:", true);
                _mo.Focus();
                return false;
            }
            if (!_single && !string.IsNullOrWhiteSpace(_inputs["SH"].Text) &&
                (!TryParseDecimal(_inputs["SH"].Text, out decimal sh) || sh < 1 || sh != decimal.Truncate(sh)))
            {
                StkWpfDialogs.ShowMessage(_window, "SH phải là số nguyên ≥ 1!", "Lỗi:", true);
                _inputs["SH"].Focus();
                return false;
            }
            foreach (string tag in (_single ? new[] { "SL1", "DAI" } : new[] { "SL1", "SLCK" }))
            {
                string text = _inputs[tag].Text.Trim();
                if (!_single && text.Length == 0) continue;
                if (TryParseDecimal(text, out decimal number) && (_single ? number > 0 : number >= 1) &&
                    (tag == "DAI" || number == decimal.Truncate(number))) continue;
                string message = !_single ? tag + " phải là số nguyên ≥ 1!" : tag + " phải là số dương hợp lệ.";
                StkWpfDialogs.ShowMessage(_window, message, "Lỗi:", true);
                _inputs[tag].Focus();
                return false;
            }
            return true;
        }

        private sealed class StkTypePickerForm
        {
            private readonly Wpf.Window _window;

            internal int SelectedTypeCode { get; private set; }

            internal StkTypePickerForm(int currentTypeCode, Wpf.Window owner)
            {
                SelectedTypeCode = currentTypeCode;
                _window = StkWpfDialogs.LoadWindow("StkTypePicker.xaml");
                StkWpfDialogs.AttachHeader(_window);
                foreach (int typeCode in PickerResourceNames.Keys)
                {
                    var image = (Ctl.Image)_window.FindName("picT" + typeCode.ToString("00", CultureInfo.InvariantCulture));
                    if (image == null) continue;
                    image.Source = LoadTypeBitmap(typeCode);
                    int code = typeCode;
                    image.MouseLeftButtonUp += (sender, e) =>
                    {
                        SelectedTypeCode = code;
                        _window.DialogResult = true;
                    };
                }
                StkWpfDialogs.SetOwner(_window, owner);
            }

            internal bool? ShowDialog()
            {
                return _window.ShowDialog();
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

        private static int ReadTypeCode(IReadOnlyList<StkAdjustRow> rows)
        {
            if (rows.Count == 0 || !rows[0].Values.TryGetValue("TYPE", out string typeText)) return 1;
            return int.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int type) && PickerResourceNames.ContainsKey(type)
                ? type
                : 1;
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

        internal static string ResolveMo(string show, int typeCode = 0)
        {
            if (string.IsNullOrWhiteSpace(show)) return string.Empty;
            if (typeCode == 99 && show.Trim().StartsWith("Mo-", StringComparison.OrdinalIgnoreCase))
            {
                string value = show.Trim().Substring(3);
                return decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal mo)
                    ? mo.ToString(CultureInfo.InvariantCulture) : string.Empty;
            }
            string path = StkRowPlan.CatalogPath.Replace("user_define.txt", "KCS Steel v2.txt");
            string normalized = show.Trim().ToUpperInvariant().Replace(" ", string.Empty);
            if (typeCode != 91 && System.IO.File.Exists(path))
            {
                foreach (string line in System.IO.File.ReadLines(path))
                {
                    if (typeCode != 0 && ReadJsonInt(line, "typeid") != typeCode) continue;
                    string[] parts = line.Split(new[] { '"', ':' , ',' });
                    if (parts.Length < 2 || !line.Contains("\"mo\"")) continue;
                    string designation = BuildDesignation(line);
                    if (!designation.Equals(normalized, StringComparison.OrdinalIgnoreCase)) continue;
                    int marker = line.IndexOf("\"mo\":", StringComparison.OrdinalIgnoreCase);
                    string number = line.Substring(marker + 5).TrimStart();
                    int end = 0;
                    while (end < number.Length && (char.IsDigit(number[end]) || number[end] == '.' || number[end] == '-')) end++;
                    if (decimal.TryParse(number.Substring(0, end), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal mo))
                        return mo.ToString(CultureInfo.InvariantCulture);
                }
            }

            string customPath = StkRowPlan.CatalogPath;
            if ((typeCode == 0 || typeCode == 91) && System.IO.File.Exists(customPath))
            {
                foreach (string line in System.IO.File.ReadLines(customPath))
                {
                    string[] parts = line.Split('$');
                    if (parts.Length < 3 || !parts[1].Trim().Equals(show.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                    if (decimal.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal mo))
                        return mo.ToString(CultureInfo.InvariantCulture);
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
            decimal[] size = { ReadJsonDecimal(line, "size1"), ReadJsonDecimal(line, "size2"), ReadJsonDecimal(line, "size3"), ReadJsonDecimal(line, "size4") };
            return (StkRowPlan.FormatStandardDesignation(type, size[0], size[1], size[2], size[3], ReadJsonDecimal(line, "mo")) ?? string.Empty).ToUpperInvariant();
        }

        private static int ReadJsonInt(string line, string key)
        {
            return int.TryParse(ReadJsonNumber(line, key), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
        }

        private static decimal ReadJsonDecimal(string line, string key)
        {
            return decimal.TryParse(ReadJsonNumber(line, key), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal value) ? value : 0;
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
    }
}
