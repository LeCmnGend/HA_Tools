using System;
using Autodesk.AutoCAD.DatabaseServices;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;

namespace HA_LAT
{
    // Bounded XData route associated with DSG molFunc.Return_XData_String and
    // STR_ELEMENT_INFO.WGet_xData_String; same-hash bodies are stub-only.
    internal static class LatXData
    {
        internal const string ApplicationName = "HOANGVAN";

        private static readonly string[] ConfigPaths =
        {
            @"C:\HA_TOOL\HA_LAT\Work_Log_v2.txt",
            @"C:\KetcauSoft\Config\KCS LAT\Work_Log_v2.txt",
            @"D:\HA_TOOLS\Config\KCS LAT\Work_Log_v2.txt"
        };

        internal static bool TryReadConfig(out string data, out string path)
        {
            data = null;
            path = null;
            foreach (string candidate in ConfigPaths)
            {
                try
                {
                    if (!File.Exists(candidate)) continue;
                    data = File.ReadAllText(candidate);
                    path = candidate;
                    return true;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return false;
        }

        internal static bool TryWriteConfig(string data, string preferredPath = null)
        {
            if (string.IsNullOrWhiteSpace(data)) return false;
            string[] candidates = string.IsNullOrWhiteSpace(preferredPath)
                ? ConfigPaths
                : new[] { preferredPath };
            foreach (string candidate in candidates)
            {
                try
                {
                    string directory = Path.GetDirectoryName(candidate);
                    if (!Directory.Exists(directory)) continue;
                    File.WriteAllText(candidate, data);
                    return true;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            return false;
        }

        internal static bool TryReadNameByLength(out bool byLength)
        {
            byLength = true;
            if (!TryReadConfig(out string data, out _)) return false;
            string[] fields = data.Trim().Split('$');
            if (fields.Length < 19 || !int.TryParse(fields[17], out int mode)) return false;
            if (mode != 1 && mode != 2) return false;
            byLength = mode == 2;
            return true;
        }

        internal static bool TryWriteNameByLength(bool byLength)
        {
            if (!TryReadConfig(out string data, out string path)) return false;
            string[] fields = data.Trim().Split('$');
            if (fields.Length < 19) return false;
            fields[17] = byLength ? "2" : "1";
            return TryWriteConfig(string.Join("$", fields), path);
        }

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

        // Complete records use the twelve-field order retained from the old
        // HA_LAT source/schema and the current port's XData contract. The
        // same-hash DSG methods 06001594/06001595 are stub-only, so they do
        // not prove this field order. Keep the order as an explicit bounded
        // assumption until stronger producer/consumer evidence appears.
        // Empty modified fields use the independent threshold-table calculation.
        // Legacy assumption retained from the old source (see
        // LegacyLatAssumptions.ThresholdEvidence): fields 11/12 are the
        // ordered B#SL and L#H#Fi tables, with the first active threshold used
        // by Return_Section_Type_by_B_L.  This is provenance, not a claim that
        // the protected original method body has been recovered.
        internal sealed class CompleteRecord
        {
            internal int TypeId, Width, L1, SupportLength, Thickness;
            internal int ModifiedLength, ModifiedHeight, SectionType, BarDiameter, BarCount, Quantity;
            internal string Length, BeamLength;

            internal string Serialize()
            {
                return SerializeFields(TypeId.ToString(), Length, SupportLength.ToString(), Width.ToString(),
                    L1.ToString(), Thickness.ToString(), BeamLength, ModifiedLength.ToString(),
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
            // Type_ID^Kichthuoc_L^Kichthuoc_Ladd^Kichthuoc_B^
            // Kichthuoc_L1^Kichthuoc_T^Kichthuoc_LDam^
            // Modify_L^Modify_H^Modify_SecType^Modify_BarFi^Modify_BarNum.
            int[] baseIndices = { 0, 3, 4, 2, 5 };
            for (int i = 0; i < baseIndices.Length; i++)
                if (!int.TryParse(fields[baseIndices[i]], out numbers[i])) return false;

            bool useDefaults = false;
            for (int i = 7; i < 12; i++) useDefaults |= fields[i].Length == 0;
            if (useDefaults)
            {
                if (!TryCalculateDefaults(fields[1], numbers[0], numbers[1], numbers)) return false;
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

        internal static bool TryCalculateDefaults(string lengthText, int typeId, int width, int[] values)
        {
            if (values == null || values.Length < 10 || typeId < 1 || typeId > 4 ||
                !int.TryParse(lengthText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int length)) return false;
            if (!TryReadConfig(out string data, out _)) return false;
            string[] config = data.Trim().Split('$');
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
            if (string.IsNullOrWhiteSpace(text) || columns <= 0) return false;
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
