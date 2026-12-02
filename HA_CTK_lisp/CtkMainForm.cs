using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Markup;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using CadApplication = Autodesk.AutoCAD.ApplicationServices.Application;
using Image = System.Windows.Controls.Image;
using OpenMode = Autodesk.AutoCAD.DatabaseServices.OpenMode;
using Visibility = System.Windows.Visibility;

namespace HA_CTK
{
    internal static class CtkMainForm
    {
        internal static void Show(Database database = null, ObjectId blockId = default(ObjectId))
        {
            if (CadApplication.DocumentManager.MdiActiveDocument == null) return;
            bool edit = database != null;
            var settings = HaCtkSettings.Load(@"C:\HA_TOOL\HA_CONFIG\HA_Config.txt");
            Window form;
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("HA_CTK.Resources.CtkMainForm.xaml"))
            {
                if (stream == null) throw new InvalidOperationException("Khong tim thay giao dien thong ke.");
                form = (Window)XamlReader.Load(stream);
            }
            using (Stream icon = Assembly.GetExecutingAssembly().GetManifestResourceStream("HA_CTK.Resources.favicon.ico"))
            {
                if (icon != null)
                    ((Image)form.FindName("icon")).Source = System.Windows.Media.Imaging.BitmapFrame.Create(icon, System.Windows.Media.Imaging.BitmapCreateOptions.None, System.Windows.Media.Imaging.BitmapCacheOption.OnLoad);
            }
            var titleBar = (FrameworkElement)form.FindName("titleBar");
            titleBar.MouseLeftButtonDown += (sender, e) => { if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed) form.DragMove(); };
            ((Button)form.FindName("closeButton")).Click += (sender, e) => form.Close();
            ((Button)form.FindName("cancelButton")).Click += (sender, e) => form.Close();
            ((TextBox)form.FindName("txtAo")).Text = Conversions.ToString(settings.BodyCover);
            int initialType = 1;
            int componentCount = 1;
            if (edit)
            {
                initialType = LoadBlock(form, database, blockId, out componentCount);
                ((Button)form.FindName("butInsert")).Visibility = Visibility.Collapsed;
                ((CheckBox)form.FindName("chk_Auto_Get_Data")).Visibility = Visibility.Hidden;
            }
            int selectedType = initialType;
            CtkMainFormControl.Apply(form, selectedType);
            // DE7 and the 2015 form agree on diameter validation and dependent fields.
            var diameterBox = (TextBox)form.FindName("txtFi");
            diameterBox.TextChanged += (sender, e) =>
            {
                int diameter = checked((int)Math.Round(Conversion.Val(diameterBox.Text)));
                if (diameter <= 0 || diameter > 40)
                {
                    MessageBox.Show("Đường kính nhập không đúng!", "Thông báo:");
                    diameterBox.Text = Conversions.ToString(18);
                    diameterBox.Focus();
                    return;
                }
                ((TextBox)form.FindName("txtM")).Text = Conversions.ToString(CtkStatistics.GetMainFormM(diameter, settings));
                if (selectedType == 14)
                    ((TextBox)form.FindName("txtL3")).Text = Conversions.ToString(checked(45 * diameter));
            };
            if (edit)
            {
                var update = (Button)form.FindName("butUpdate");
                update.IsEnabled = true;
                update.Click += (sender, e) =>
                {
                    try
                    {
                        UpdateBlock(form, database, blockId, selectedType, componentCount, settings);
                        form.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không cập nhật được block: " + ex.Message, "HA_CTK");
                    }
                };
            }
            else
            {
                var document = CadApplication.DocumentManager.MdiActiveDocument;
                var insert = (Button)form.FindName("butInsert");
                insert.IsEnabled = true;
                insert.Click += (sender, e) =>
                {
                    try
                    {
                        var row = ReadRow(form, selectedType, out double scale);
                        if (scale <= 0) throw new InvalidDataException("Tỉ lệ chèn không phù hợp!");
                        if (CadApplication.DocumentManager.MdiActiveDocument != document)
                            throw new InvalidOperationException("Bản vẽ hiện hành đã thay đổi.");
                        using (document.LockDocument())
                        {
                            Autodesk.AutoCAD.Internal.Utils.SetFocusToDwgView();
                            var point = document.Editor.GetPoint("\nChọn điểm chèn: ");
                            if (point.Status != PromptStatus.OK) return;
                            using (var transaction = document.Database.TransactionManager.StartTransaction())
                            {
                                CtkBlockDrawing.InsertUnit(transaction, document.Database, point.Value, row, 1, settings, scale);
                                transaction.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không chèn được block: " + ex.Message, "HA_CTK");
                    }
                };
            }
            ((Button)form.FindName("btnQuickCal")).Click += (sender, e) =>
                ((TextBox)form.FindName("txtSL")).Text = Conversions.ToString(CtkQuickCalculator.Show(form));
            foreach (string dimension in new[] { "L1", "L2", "L3", "L4", "L5", "L6", "L7", "M", "R", "D", "H" })
            {
                string target = dimension == "L3" ? "L1" : dimension;
                ((Button)form.FindName("btn" + dimension)).Click += (sender, e) =>
                {
                    Autodesk.AutoCAD.Internal.Utils.SetFocusToDwgView();
                    var result = CadApplication.DocumentManager.MdiActiveDocument.Editor.GetDistance("Pick chọn chiều dài :");
                    if (result.Status != PromptStatus.OK) return;
                    double distance = Math.Round(result.Value, 0);
                    if (distance != 0) ((TextBox)form.FindName("txt" + target)).Text = Conversions.ToString(distance);
                };
            }
            ((Image)form.FindName("picType")).MouseDown += (sender, e) =>
            {
                var picker = new CtkTypePicker { Owner = form };
                picker.ShowDialog();
                selectedType = picker.SelectedType;
                CtkMainFormControl.Apply(form, selectedType);
                // DE4 uses VB Val for both diameter reads via proxy WCjqw66I0h.
                double diameter = Conversion.Val(((TextBox)form.FindName("txtFi")).Text);
                if (selectedType == 14) ((TextBox)form.FindName("txtL3")).Text = Conversions.ToString(45 * diameter);
                int fi = checked((int)Math.Round(diameter));
                ((TextBox)form.FindName("txtM")).Text = Conversions.ToString(CtkStatistics.GetMainFormM(fi, settings));
            };
            new WindowInteropHelper(form).Owner = CadApplication.MainWindow.Handle;
            CadApplication.DocumentManager.MdiActiveDocument.Editor.WriteMessage(edit
                ? "\nHA_CTK: Cap nhat thu nghiem; cac loai khong co block rieng se duoc tu choi."
                : "\nHA_CTK: Chen thu nghiem; loai 66 la nhanh khoi luong, khong chen block rieng.");
            if (edit) form.ShowDialog();
            else form.Show();
        }

        private static int LoadBlock(Window form, Database database, ObjectId id, out int componentCount)
        {
            using (var transaction = database.TransactionManager.StartTransaction())
            {
                var block = (BlockReference)transaction.GetObject(id, OpenMode.ForRead);
                var definition = (BlockTableRecord)transaction.GetObject(block.BlockTableRecord, OpenMode.ForRead);
                if (!definition.Name.StartsWith("TK_", StringComparison.OrdinalIgnoreCase) ||
                    !int.TryParse(definition.Name.Substring(3), out int blockNumber) ||
                    blockNumber < 1 || blockNumber > 67)
                    throw new InvalidDataException("Không nhận diện được loại block TK_.");
                // Draw_TK_Unit has one exceptional suffix: TK_67 is the
                // dedicated type 67 writer, not the generic n-1 sequence.
                int type = blockNumber == 67 ? 67 : blockNumber - 1;
                var values = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (ObjectId attributeId in block.AttributeCollection)
                {
                    var attribute = transaction.GetObject(attributeId, OpenMode.ForRead) as AttributeReference;
                    if (attribute != null) values[attribute.Tag] = attribute.TextString;
                }
                if (type == 67)
                {
                    if (!values.ContainsKey("SV") && values.TryGetValue("SL1", out string sl1)) values["SV"] = sl1;
                    if (!values.ContainsKey("SL1") && values.TryGetValue("SV", out string sv)) values["SL1"] = sv;
                    if (!values.ContainsKey("BUOC") && values.TryGetValue("L1", out string l1)) values["BUOC"] = l1;
                    if (!values.ContainsKey("L1") && values.TryGetValue("BUOC", out string buoc)) values["L1"] = buoc;
                }
                decimal quantity = new decimal(Conversion.Val(values.TryGetValue(type == 67 ? "SV" : "SL1", out string quantityText) ? quantityText : ""));
                decimal total = new decimal(Conversion.Val(values.TryGetValue("SLA", out string totalText) ? totalText : ""));
                if (type == 67)
                {
                    // The mesh block stores SV as its unit count and SLA as
                    // the component total.  Its original editor treats the
                    // block as one generated unit when reopening it.
                    componentCount = total == 0m ? 1 : Convert.ToInt32(total);
                }
                else
                {
                    if (quantity == 0m) throw new InvalidDataException("Block không có SL1 hợp lệ.");
                    componentCount = Convert.ToInt32(decimal.Divide(total, quantity));
                }
                ((TextBox)form.FindName("txtSH")).Text = values.TryGetValue("SH", out string name) ? name : "";
                // D1E IL_0C19 -> IL_0E5B -> IL_17E6 under the captured guard state.
                string cover = values.TryGetValue("A", out string coverText) ? coverText : "";
                ((TextBox)form.FindName("txtAo")).Text = Conversions.ToString(new decimal(Conversion.Val(cover)));
                var tags = new[] { "DK", type == 67 ? "SV" : "SL1", type == 67 ? "BUOC" : "L1", "L2", "L3", "L4", "L5", "L6", "L7", "M", "R", "D", "H" };
                var controls = new[] { "Fi", "SL", "L1", "L2", "L3", "L4", "L5", "L6", "L7", "M", "R", "D", "H" };
                for (int i = 0; i < tags.Length; i++)
                {
                    string value = values.TryGetValue(tags[i], out string text) ? text : "";
                    ((TextBox)form.FindName("txt" + controls[i])).Text = Conversions.ToString(new decimal(Conversion.Val(value)));
                }
                ((TextBox)form.FindName("txtScale")).Text = Conversions.ToString(new decimal(block.ScaleFactors.X));
                transaction.Commit();
                return type;
            }
        }

        private static void UpdateBlock(Window form, Database database, ObjectId id, int type, int componentCount, HaCtkSettings settings)
        {
            var row = ReadRow(form, type, out double scale);
            var document = CadApplication.DocumentManager.MdiActiveDocument;
            if (document == null || document.Database != database)
                throw new InvalidOperationException("Ban ve hien hanh da thay doi.");
            using (document.LockDocument())
            {
                Autodesk.AutoCAD.Geometry.Point3d position;
                using (var erase = database.TransactionManager.StartTransaction())
                {
                    var original = (BlockReference)erase.GetObject(id, OpenMode.ForWrite);
                    position = original.Position;
                    original.Erase();
                    erase.Commit();
                }

                using (var insert = database.TransactionManager.StartTransaction())
                {
                    CtkBlockDrawing.InsertUnit(insert, database, position, row, componentCount, settings, scale);
                    insert.Commit();
                }
            }
        }

        private static ThongKeInfo ReadRow(Window form, int type, out double scale)
        {
            if (!(type >= 1 && type <= 67))
                throw new NotSupportedException("Loai thanh nay chua duoc ho tro trong ban thu nghiem.");
            string Text(string name) => ((TextBox)form.FindName("txt" + name)).Text;
            object Expression(string name) => CtkExpressionParts.Solve(Text(name));
            object length1 = Expression("L1");
            object length2 = Expression("L2");
            object length3 = Expression("L3");
            object length4 = Expression("L4");
            object length5 = Expression("L5");
            // The type table and all length formulas are recovered in
            // ThongKeInfo.TryGetDrawingLength.  Keep the UI checks limited to
            // fields that the selected type actually consumes.
            if ((type == 5 || type == 37 || type == 38 || type == 40) && Operators.ConditionalCompareObjectLess(length1, 1, false))
            {
                ((TextBox)form.FindName("txtL1")).Focus();
                throw new InvalidDataException("L1 không phù hợp!");
            }
            if (Array.IndexOf(new[] { 1, 3, 5, 8, 13, 14, 16, 17, 20, 21, 23, 24, 27, 37, 38, 40 }, type) >= 0 &&
                Operators.ConditionalCompareObjectLess(length2, 1, false))
            {
                ((TextBox)form.FindName("txtL2")).Focus();
                throw new InvalidDataException("L2 không phù hợp!");
            }
            if (Array.IndexOf(new[] { 8, 14, 16, 20, 21, 23, 24, 27, 37, 38 }, type) >= 0 &&
                Operators.ConditionalCompareObjectLess(length3, 1, false))
            {
                ((TextBox)form.FindName("txtL3")).Focus();
                throw new InvalidDataException("L3 không phù hợp!");
            }
            if ((type == 21 || type == 23 || type == 24) && Operators.ConditionalCompareObjectLess(length4, 1, false))
            {
                ((TextBox)form.FindName("txtL4")).Focus();
                throw new InvalidDataException("L4 không phù hợp!");
            }
            if (type == 21 && Operators.ConditionalCompareObjectLess(length5, 1, false))
            {
                ((TextBox)form.FindName("txtL5")).Focus();
                throw new InvalidDataException("L5 không phù hợp!");
            }
            var row = new ThongKeInfo { B_Name = Text("SH") };
            // Type 66 is the mass-only branch; TK_67 is handled by its
            // dedicated geometric writer and remains type 67 here.
            if (type == 66)
                throw new NotSupportedException("Loại 66 là nhánh khối lượng, không có block TK riêng.");
            row.Set_from_Value(type, Conversions.ToDouble(Text("Fi")), Expression("SL"),
                length1, length2, length3, length4,
                length5, Expression("L6"), Expression("L7"),
                Conversions.ToDouble(Text("M")), Conversions.ToDouble(Text("D")),
                Conversions.ToDouble(Text("R")), Conversions.ToDouble(Text("H")));
            scale = Conversions.ToDouble(Text("Scale"));
            return row;
        }
    }
}
