using System;
using Autodesk.AutoCAD.DatabaseServices;

namespace HA_LAT
{
    // DSG molFunc.Return_XData_String and STR_ELEMENT_INFO.WGet_xData_String.
    internal static class LatXData
    {
        internal const string ApplicationName = "HOANGVAN";

        internal static string Read(DBObject entity, Transaction transaction)
        {
            string result = string.Empty;
            var target = transaction.GetObject(entity.ObjectId, OpenMode.ForRead);
            using (var data = target.GetXDataForApplication(ApplicationName))
            {
                if (data == null) return result;
                foreach (TypedValue item in data)
                    if (item.TypeCode == 1000)
                        result = Convert.ToString(item.Value);
            }
            return result;
        }

        // Complete records use the twelve-field order observed in DSG 06001595/06001594.
        // Empty modified fields use the bounded default-table lookup below.
        internal sealed class CompleteRecord
        {
            internal int TypeId, Width, L1, SupportLength, Thickness;
            internal int ModifiedLength, ModifiedHeight, SectionType, BarDiameter, BarCount, Quantity;
            internal string Length, BeamLength;

            internal string Serialize()
            {
                return SerializeFields(TypeId.ToString(), Length, Width.ToString(), L1.ToString(),
                    SupportLength.ToString(), Thickness.ToString(), BeamLength, ModifiedLength.ToString(),
                    ModifiedHeight.ToString(), SectionType.ToString(), BarDiameter.ToString(), BarCount.ToString());
            }
        }

        internal static bool TryReadCompleteRecord(string value, out CompleteRecord record)
        {
            record = null;
            if (value == null) return false;
            var fields = value.Split('^');
            if (fields.Length < 12) return false;
            var numbers = new int[10];
            // STR_ELEMENT_INFO serialization order is:
            // Type_ID^Kichthuoc_L^Kichthuoc_B^Kichthuoc_L1^
            // Kichthuoc_Ladd^Kichthuoc_T^Kichthuoc_LDam^
            // Modify_L^Modify_H^Modify_SecType^Modify_BarFi^Modify_BarNum.
            int[] baseIndices = { 0, 2, 3, 4, 5 };
            for (int i = 0; i < baseIndices.Length; i++)
                if (!int.TryParse(fields[baseIndices[i]], out numbers[i])) return false;

            bool useDefaults = false;
            for (int i = 7; i < 12; i++) useDefaults |= fields[i].Length == 0;
            if (useDefaults)
            {
                if (!TryCalculateDefaults(fields[1], numbers[0], numbers[2], numbers)) return false;
            }
            else
            {
                for (int i = 0; i < 5; i++)
                    if (!int.TryParse(fields[i + 7], out numbers[i + 5])) return false;
            }
            record = new CompleteRecord
            {
                TypeId = numbers[0], Length = fields[1], Width = numbers[1], L1 = numbers[2],
                SupportLength = numbers[3], Thickness = numbers[4], BeamLength = fields[6],
                ModifiedLength = numbers[5], ModifiedHeight = numbers[6], SectionType = numbers[7],
                BarDiameter = numbers[8], BarCount = numbers[9], Quantity = 1
            };
            return true;
        }

        // Bounded to the two ordered tables observed in WORK_LOG_INFO:
        // Config_Limit_B_for_SecType_BarNum (B#SL) is field 11 and
        // Config_Limit_L_for_H_BarFi (L#H#Fi) is field 12.
        // Return_Section_Type_by_B_L(Type_ID,B,L) uses the first active
        // threshold in each ordered table. Runtime matrix evidence confirms:
        // B below the second B-row => 1; otherwise type 4 stays at 2;
        // other types use the second L-row as the 2/3 boundary.
        private static bool TryCalculateDefaults(string lengthText, int typeId, int width, int[] values)
        {
            if (typeId < 1 || typeId > 4 || !int.TryParse(lengthText, out int length)) return false;
            const string path = @"C:\Ketcausoft\Config\KCS LAT\Work_Log_v2.txt";
            if (!System.IO.File.Exists(path)) return false;
            string[] config;
            try { config = System.IO.File.ReadAllText(path).Trim().Split('$'); }
            catch (System.IO.IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
            if (config.Length < 13 || !TryParseTable(config[11], 2, out var widthRows) ||
                !TryParseTable(config[12], 3, out var lengthRows) || widthRows.Length == 0 ||
                lengthRows.Length == 0 || width < widthRows[0][0] || length < lengthRows[0][0]) return false;
            int widthRow = FindThreshold(widthRows, width);
            int lengthRow = FindThreshold(lengthRows, length);
            values[5] = length;
            values[6] = lengthRows[lengthRow][1];
            values[8] = lengthRows[lengthRow][2];
            values[9] = widthRows[widthRow][1];
            if (!TryResolveSectionType(typeId, width, length, widthRows, lengthRows,
                out values[7])) return false;
            return true;
        }

        private static bool TryResolveSectionType(int typeId, int width, int length,
            int[][] widthRows, int[][] lengthRows, out int sectionType)
        {
            sectionType = 0;
            if (typeId < 1 || typeId > 4 || widthRows == null || lengthRows == null ||
                widthRows.Length < 2 || lengthRows.Length < 2) return false;

            int widthBoundary = widthRows[1][0];
            int lengthBoundary = lengthRows[1][0];
            if (width < widthBoundary)
            {
                sectionType = 1;
                return true;
            }

            if (typeId == 4 || length < lengthBoundary)
            {
                sectionType = 2;
                return true;
            }

            sectionType = 3;
            return true;
        }

        internal static bool TryUpdateWidth(CompleteRecord record, int width)
        {
            var values = new int[10];
            if (!TryCalculateDefaults(record.ModifiedLength.ToString(), record.TypeId, width, values)) return false;
            record.Width = width;
            record.ModifiedHeight = values[6];
            record.SectionType = values[7];
            record.BarCount = values[9];
            return true;
        }

        private static bool TryParseTable(string text, int columns, out int[][] result)
        {
            result = null;
            string[] rows = text.Split('^');
            var parsed = new int[rows.Length][];
            for (int i = 0; i < rows.Length; i++)
            {
                var cells = rows[i].Split('#');
                if (cells.Length != columns) return false;
                parsed[i] = new int[columns];
                for (int j = 0; j < columns; j++)
                    if (!int.TryParse(cells[j], out parsed[i][j])) return false;
                if (i > 0 && parsed[i][0] <= parsed[i - 1][0]) return false;
            }
            result = parsed;
            return true;
        }

        private static int FindThreshold(int[][] rows, int value)
        {
            int index = 0;
            while (index + 1 < rows.Length && value >= rows[index + 1][0]) index++;
            return index;
        }

        // DSG molFunc.Assign_XData_String and clsFunc.AddRegAppTableRecord.
        internal static void Write(DBObject entity, string value)
        {
            var document = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
            if (document == null) throw new InvalidOperationException("Không có bản vẽ đang mở.");
            using (var transaction = document.TransactionManager.StartTransaction())
            {
                WriteInTransaction(document.Database, transaction, (Entity)entity, value);
                transaction.Commit();
            }
        }

        internal static void WriteInTransaction(Database database, Transaction transaction, Entity entity, string value)
        {
            var table = (RegAppTable)transaction.GetObject(database.RegAppTableId, OpenMode.ForRead);
            if (!table.Has(ApplicationName))
            {
                table.UpgradeOpen();
                using (var record = new RegAppTableRecord())
                {
                    record.Name = ApplicationName;
                    table.Add(record);
                    transaction.AddNewlyCreatedDBObject(record, true);
                }
            }
            using (var data = new ResultBuffer(
                new TypedValue(1001, ApplicationName),
                new TypedValue(1000, value)))
            {
                entity.XData = data;
            }
        }

        internal static string SerializeFields(
            string typeId, string length, string support, string width,
            string canopyLength, string thickness, string beamLength,
            string modifiedLength, string modifiedHeight, string sectionType,
            string barDiameter, string barCount)
        {
            return string.Join("^", new[] { typeId, length, support, width,
                canopyLength, thickness, beamLength, modifiedLength, modifiedHeight,
                sectionType, barDiameter, barCount });
        }
    }
}
