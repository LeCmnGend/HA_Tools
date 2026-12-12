using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace HA_LAT
{
    // Independent HA_CTK adapter. This follows the verified RCB/RCC flow:
    // sentinel row, verified detail rows, then CtkBlockDrawing.Draw.  The
    // component row uses a bounded display label when the original label
    // helper is a stub; quantity-helper rows use the observed current stub
    // value (zero) without claiming recovered quantity semantics.
    // It never loads the original KetcauSoft DSG assembly.  Prefer the
    // source-backed HA_CTK net48 build when present; packaged dependencies
    // remain fallback paths for machines without D:\HA_TOOLS.
    internal static class LatOriginalCtkBridge
    {
        internal static int GetOpeningLengthAssumption(Point3d first, Point3d second)
        {
            // ASSUMPTION: the retained call-plan associates Return_Khoang_Cach(P1,P2)
            // with KCS_Round(distance,10); nearest-10 keeps the drawing route usable.
            // Same-hash token 06001579 stores ldc.i4.0; ret, but capture read the body,
            // not a live call. Draw_Lanh_To (0600153F) is stub-only, so call reachability
            // and mapping to XData Kichthuoc_L remain OPEN; this is not original parity.
            double distance = first.DistanceTo(second);
            if (double.IsNaN(distance) || double.IsInfinity(distance) || distance < 0.0)
                return 0;
            return checked((int)(Math.Round(distance / 10.0, MidpointRounding.AwayFromZero) * 10.0));
        }

        internal static bool TryGetOriginalDefaults(int typeId, int width, int length,
            out int height, out int barDiameter, out int barCount, out int sectionType)
        {
            height = barDiameter = barCount = sectionType = 0;
            var values = new int[10];
            if (!LatXData.TryCalculateDefaults(length.ToString(), typeId, width, values)) return false;
            height = values[6];
            sectionType = values[7];
            barDiameter = values[8];
            barCount = values[9];
            return true;
        }

        internal static int Draw(Document document, IList<LatXData.CompleteRecord> records)
        {
            if (document == null) throw new ArgumentNullException("document");
            if (records == null || records.Count == 0) return 0;
            Assembly ctk = LoadCtk();
            if (ctk == null) throw new FileNotFoundException("Không tìm thấy HA_CTK.dll.");
            Type rowType = ctk.GetType("HA_CTK.ThongKeInfo", true);
            Type drawingType = ctk.GetType("HA_CTK.CtkBlockDrawing", true);
            Type statisticsType = ctk.GetType("HA_CTK.CtkStatistics", true);
            MethodInfo draw = drawingType.GetMethod("Draw", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (draw == null) throw new MissingMethodException("HA_CTK.CtkBlockDrawing.Draw");
            Type listType = typeof(List<>).MakeGenericType(rowType);
            ParameterInfo[] parameters = draw.GetParameters();
            if (parameters.Length != 3 || parameters[0].ParameterType != typeof(Database) ||
                parameters[1].ParameterType != typeof(Point3d) ||
                !parameters[2].ParameterType.IsAssignableFrom(listType))
                throw new MissingMethodException("HA_CTK.CtkBlockDrawing.Draw(Database, Point3d, IList<ThongKeInfo>)");

            var rows = (IList)Activator.CreateInstance(listType);
            rows.Add(Activator.CreateInstance(rowType)); // one-based CTK sentinel
            int detailCount = 0;
            for (int index = 0; index < records.Count; index++)
            {
                List<LatSteelRow> plan = LatSteelRows.Build(records[index], index);
                foreach (LatSteelRow item in plan)
                {
                    // The current DSG artifact exposes label/quantity helpers as
                    // stubs. Keep verified rows, observed-stub rows, and the
                    // explicitly marked source assumptions; omit only rows
                    // whose unresolved fields have no bounded route. This
                    // reconnects usable CTK output without claiming parity.
                    bool componentFallback = item.Kind == LatSteelRowKind.Component &&
                        !string.IsNullOrWhiteSpace(item.DisplayName) &&
                        item.QuantitySource == "STR_ELEMENT_INFO.Quantity";
                    bool verifiedMainRebar = item.QuantitySource == "STR_ELEMENT_INFO.Modify_BarNum";
                    bool observedQuantityStub = item.QuantitySource != null &&
                        item.QuantitySource.IndexOf("WGet_Quantity_by_L", StringComparison.Ordinal) >= 0 &&
                        item.Quantity == 0;
                    bool inferredQuantity = item.QuantitySource != null &&
                        item.QuantitySource.StartsWith("ASSUMPTION:", StringComparison.Ordinal);
                    // The current hash-pinned helper body returns zero. Keep
                    // that observed route, while ASSUMPTION rows use the
                    // bounded fallback documented in LatSteelRows.
                    if ((!componentFallback && !verifiedMainRebar && !observedQuantityStub && !inferredQuantity) || item.TypeId < 0)
                        continue;
                    // HA_CTK.CtkStatistics.Add_TK_CK writes A_Symbol=1 for a
                    // component row; rebar rows use A_Symbol=2. Preserve that
                    // source-backed distinction instead of treating every row
                    // as a detail record.
                    int symbol = item.Kind == LatSteelRowKind.Component ? 1 : 2;
                    rows.Add(Row(rowType, symbol, item.DisplayName ?? item.Kind.ToString(), item.TypeId, item.Diameter,
                        item.Quantity, item.Length1, item.Length2, item.Length3, item.XData));
                    detailCount++;
                }
            }

            Array array = Array.CreateInstance(rowType, rows.Count);
            rows.CopyTo(array, 0);
            const BindingFlags any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
            FieldInfo table = statisticsType.GetField("TK_List", any);
            FieldInfo count = statisticsType.GetField("TK_Num", any);
            if (table == null || count == null || count.FieldType != typeof(int) || table.FieldType != array.GetType())
                throw new MissingFieldException("HA_CTK.CtkStatistics", "TK_List / TK_Num");
            using (document.LockDocument())
            {
                table.SetValue(null, array);
                count.SetValue(null, rows.Count - 1);
                draw.Invoke(null, new object[] { document.Database, Point3d.Origin, rows });
            }
            return detailCount;
        }

        private static object Row(Type rowType, int symbol, string name, int type, int diameter,
            int quantity, int l1, int l2, int l3, string xData)
        {
            object row = Activator.CreateInstance(rowType);
            void Set(string field, object value) => rowType.GetField(field).SetValue(row, value);
            Set("A_Symbol", symbol); Set("B_Name", name ?? string.Empty); Set("C_Type", type);
            Set("D_Fi", diameter); Set("E_SL", quantity); Set("F_L1", l1); Set("G_L2", l2); Set("H_L3", l3);
            Set("xData", xData ?? string.Empty);
            return row;
        }

        private static Assembly LoadCtk()
        {
            string local = Path.GetDirectoryName(typeof(LatOriginalCtkBridge).Assembly.Location) ?? string.Empty;
            string[] candidates = { @"D:\HA_TOOLS\HA_CTK_lisp\bin\Release\net48\HA_CTK.dll",
                @"D:\HA_TOOLS\HA_CTK_lisp\bin\Release\net10.0-windows\HA_CTK.dll",
                Path.Combine(local, "HA_CTK.dll"), Path.Combine(local, "HA_CTK_net10.dll"),
                @"D:\hackaton-kcs\HA_LAT_lisp\Resources\HA_LAT\Port\Dependencies\HA_CTK.dll",
                @"C:\HA_TOOL\HA_CTK_lisp\HA_CTK.dll", @"C:\HA_TOOL\HA_CTK_lisp\HA_CTK_net10.dll" };
            foreach (string candidate in candidates)
                if (File.Exists(candidate)) return Assembly.LoadFrom(candidate);
            return null;
        }
    }
}
