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
        var options = new PromptSelectionOptions
        {
            MessageForAdding = "\nChọn các block thống kê STK_UNIT cần hiệu chỉnh: "
        };
        var selection = editor.GetSelection(
            options,
            new SelectionFilter(new[] { new TypedValue((int)DxfCode.Start, "INSERT") }));

        if (selection.Status != PromptStatus.OK || selection.Value.Count == 0) return;

        List<StkAdjustRow> rows;
        int ignored;
        try
        {
            rows = ReadRows(document.Database, selection.Value.GetObjectIds(), out ignored);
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
                WriteRows(document, rows, form.Values, single);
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
                    if (attribute != null) values[attribute.Tag] = attribute.TextString ?? string.Empty;
                }

                rows.Add(new StkAdjustRow(id, block.Position.Y, values));
            }
            transaction.Commit();
        }
        return rows;
    }

    private static void WriteRows(Document document, IReadOnlyList<StkAdjustRow> rows, IReadOnlyDictionary<string, string> values, bool single)
    {
        using (document.LockDocument())
        using (Transaction transaction = document.Database.TransactionManager.StartTransaction())
        {
            foreach (StkAdjustRow row in rows)
            {
                var block = transaction.GetObject(row.Id, OpenMode.ForRead) as BlockReference;
                if (block == null) continue;

                foreach (ObjectId attributeId in block.AttributeCollection)
                {
                    var attribute = transaction.GetObject(attributeId, OpenMode.ForWrite) as AttributeReference;
                    if (attribute == null || !EditableTags.Contains(attribute.Tag, StringComparer.OrdinalIgnoreCase)) continue;
                    if (!values.TryGetValue(attribute.Tag, out string text)) continue;
                    if (!single && string.IsNullOrWhiteSpace(text)) continue;
                    attribute.TextString = text;
                }
            }
            transaction.Commit();
        }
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
        private readonly bool _single;
        private readonly Dictionary<string, Forms.TextBox> _inputs =
            new Dictionary<string, Forms.TextBox>(StringComparer.OrdinalIgnoreCase);

        internal IReadOnlyDictionary<string, string> Values
        {
            get
            {
                var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in _inputs) result[item.Key] = item.Value.Text;
                return result;
            }
        }

        internal StkAdjustForm(IReadOnlyList<StkAdjustRow> rows, bool single)
        {
            _single = single;
            Text = single ? "Hiệu chỉnh thống kê" : "Hiệu chỉnh nhiều thống kê";
            Width = single ? 520 : 300;
            Height = single ? 390 : 300;
            StartPosition = Forms.FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;

            var grid = new Forms.TableLayoutPanel
            {
                Dock = Forms.DockStyle.Fill,
                AutoScroll = true,
                Padding = new Forms.Padding(10),
                ColumnCount = 2
            };
            grid.ColumnStyles.Add(new Forms.ColumnStyle(Forms.SizeType.Absolute, 70));
            grid.ColumnStyles.Add(new Forms.ColumnStyle(Forms.SizeType.Percent, 100));

            foreach (string tag in EditableTags)
            {
                int row = grid.RowCount;
                grid.RowCount = row + 1;
                grid.RowStyles.Add(new Forms.RowStyle(Forms.SizeType.AutoSize));
                grid.Controls.Add(new Forms.Label
                {
                    Text = tag,
                    AutoSize = true,
                    Anchor = Forms.AnchorStyles.Left,
                    Margin = new Forms.Padding(0, 5, 4, 5)
                }, 0, row);

                string value = single && rows[0].Values.TryGetValue(tag, out string found) ? found : string.Empty;
                var box = new Forms.TextBox
                {
                    Dock = Forms.DockStyle.Fill,
                    Text = value,
                    Margin = new Forms.Padding(0, 2, 0, 2)
                };
                _inputs[tag] = box;
                grid.Controls.Add(box, 1, row);
            }

            var ok = new Forms.Button { Text = "Cập nhật", DialogResult = Forms.DialogResult.OK, Width = 90 };
            var cancel = new Forms.Button { Text = "Hủy", DialogResult = Forms.DialogResult.Cancel, Width = 90 };
            ok.Click += ValidateInput;
            var buttons = new Forms.FlowLayoutPanel
            {
                Dock = Forms.DockStyle.Bottom,
                Height = 45,
                FlowDirection = Forms.FlowDirection.RightToLeft,
                Padding = new Forms.Padding(8)
            };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(ok);
            Controls.Add(grid);
            Controls.Add(buttons);
            AcceptButton = ok;
            CancelButton = cancel;
        }

        private void ValidateInput(object sender, EventArgs e)
        {
            foreach (string tag in NumericTags)
            {
                string text = _inputs[tag].Text.Trim();
                if (!_single && text.Length == 0) continue;
                if (decimal.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out _) ||
                    decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out _)) continue;
                DialogResult = Forms.DialogResult.None;
                Forms.MessageBox.Show(tag + " phải là số.", "Lỗi", Forms.MessageBoxButtons.OK, Forms.MessageBoxIcon.Warning);
                _inputs[tag].Focus();
                return;
            }
        }
    }
}
