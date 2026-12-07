using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;
using WinFormsDialogResult = System.Windows.Forms.DialogResult;
using WinFormsOpenFileDialog = System.Windows.Forms.OpenFileDialog;

namespace HA_STK;

public sealed class HaStkCommands
{
    [CommandMethod("STK1")]
    public void Stk1() => StartStk1Flow();

    [CommandMethod("Import_STK1")]
    // ASSUMPTION stk-lisp-import-routing: keep the HA file-picker fallback if the default export is missing.
    public void ImportStk() => StartStk1Flow(@"C:\Ketcausoft\Com\STK Export.stk");

    [CommandMethod("Import_STK_v21")]
    public void ImportStkV2() => StartStk1Flow();

    [CommandMethod("hieuchinhstk1", CommandFlags.UsePickSet)]
    [CommandMethod("STM1", CommandFlags.UsePickSet)]
    public void AdjustStk()
    {
        Document document = Application.DocumentManager.MdiActiveDocument;
        if (document == null) return;
        StkAdjustFlow.Run(document);
    }

    [CommandMethod("STKCONFIG1")]
    public void OpenStkConfig()
    {
        const string path = @"C:\HA_TOOL\HA_CONFIG\HA CONFIG.exe";
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = path,
                WorkingDirectory = System.IO.Path.GetDirectoryName(path),
                UseShellExecute = true
            });
        }
        catch (System.Exception ex)
        {
            Application.DocumentManager.MdiActiveDocument?.Editor.WriteMessage("\nHA_STK: không mở được HA CONFIG: " + ex.Message);
        }
    }

    [CommandMethod("chenthongkestk1")]
    public void InsertStatistics()
    {
        Document document = Application.DocumentManager.MdiActiveDocument;
        if (document != null) StkAdjustFlow.InsertSingle(document);
    }

    [CommandMethod("TongHopThepstk1", CommandFlags.UsePickSet)]
    [CommandMethod("TST1", CommandFlags.UsePickSet)]
    public void SteelSummary()
    {
        Document document = Application.DocumentManager.MdiActiveDocument;
        if (document != null) StkSummaryFlow.Run(document);
    }

    [CommandMethod("TongHopThepstk2old1", CommandFlags.UsePickSet)]
    public void SteelSummaryOld()
    {
        Document document = Application.DocumentManager.MdiActiveDocument;
        if (document != null) StkShapeSummary.Run(document, true);
    }

    [CommandMethod("TongHopThepstk21", CommandFlags.UsePickSet)]
    public void SteelSummaryV2()
    {
        Document document = Application.DocumentManager.MdiActiveDocument;
        if (document != null) StkShapeSummary.Run(document);
    }

    // Preserve the user-facing shorthand behavior while mapping the long names to their original output routes.
    [CommandMethod("TST21", CommandFlags.UsePickSet)]
    public void SteelSummaryTableAlias() => SteelSummaryV2();

    [CommandMethod("TST31", CommandFlags.UsePickSet)]
    public void SteelSummaryLineAlias() => SteelSummaryOld();

    private static void Placeholder(string command)
    {
        Editor editor = Autodesk.AutoCAD.ApplicationServices.Core.Application.DocumentManager.MdiActiveDocument?.Editor;
        editor?.WriteMessage($"\nHA_STK: {command} handler is not implemented yet.");
    }

    private static void StartStk1Flow(string defaultPath = null)
    {
        Document document = Application.DocumentManager.MdiActiveDocument;
        Editor editor = document?.Editor;
        if (document == null || editor == null) return;

        using (var dialog = new WinFormsOpenFileDialog
        {
            Title = "Open",
            Filter = "STK File (*.stk)|*.stk",
            CheckFileExists = true,
            Multiselect = false
        })
        {
            string selectedPath = defaultPath;
            if (string.IsNullOrWhiteSpace(selectedPath) || !System.IO.File.Exists(selectedPath))
            {
                if (dialog.ShowDialog() != WinFormsDialogResult.OK || string.IsNullOrWhiteSpace(dialog.FileName)) return;
                selectedPath = dialog.FileName;
            }

            StkFileReadResult read;
            try
            {
                read = StkFileReader.Read(selectedPath);
            }
            catch (System.Exception ex)
            {
                editor.WriteMessage($"\nHA_STK STK1: cannot read STK file: {ex.Message}");
                return;
            }

            decimal scale = StkScale.InitialInsertionScale;
            PromptPointResult point = editor.GetPoint("\nChọn điểm chèn: ");
            if (point.Status != PromptStatus.OK) return;

            List<StkRowPlan.BlockPlan> blockPlan;
            List<StkRowPlan.TextPlan> textPlan;
            string planError;
            int roundingDigits;
            try { roundingDigits = StkRoundingSettings.Load().Statistics; }
            catch (System.Exception ex) { editor.WriteMessage("\nHA_STK: không đọc được cấu hình làm tròn: " + ex.Message); return; }
            bool planReady;
            try { planReady = StkRowPlan.Build(read, point.Value, roundingDigits, out blockPlan, out textPlan, out planError); }
            catch (System.Exception ex)
            {
                editor.WriteMessage("\nHA_STK STK1: không thể lập bảng thống kê: " + ex.Message);
                return;
            }
            if (!planReady)
            {
                editor.WriteMessage($"\nHA_STK STK1: {planError}");
                return;
            }

            editor.WriteMessage($"\nHA_STK STK1 build {BuildStamp()}: {read.Groups.Count} cấu kiện, {read.RecordCount} dòng, scale {scale:0.###}, tại {FormatPoint(point.Value)}.");

            using (document.LockDocument())
            {
                // Make sure every block the plan uses exists in this drawing before writing.
                foreach (string name in new[]
                {
                    StkBlockNames.SharedStatisticsTitle,
                    StkBlockNames.SharedStatisticsUnit,
                    StkBlockNames.SharedStatisticsThickness
                })
                {
                    bool imported;
                    string[] attributeTags;
                    string styleError;
                    try
                    {
                        if (!StkBlockInserter.EnsureDefinitionFromStyleDrawing(
                            document.Database,
                            StkBlockNames.SharedStyleDrawingPath,
                            name,
                            out imported,
                            out attributeTags,
                            out styleError))
                        {
                            editor.WriteMessage($"\nHA_STK STK1: {styleError}");
                            return;
                        }
                    }
                    catch (System.Exception ex)
                    {
                        editor.WriteMessage($"\nHA_STK STK1: cannot read style drawing for '{name}': {ex.Message}");
                        return;
                    }
                }

                using (Transaction transaction = document.Database.TransactionManager.StartTransaction())
                {
                    BlockTable blocks = (BlockTable)transaction.GetObject(
                        document.Database.BlockTableId,
                        OpenMode.ForRead);
                    BlockTableRecord modelSpace = (BlockTableRecord)transaction.GetObject(
                        blocks[BlockTableRecord.ModelSpace],
                        OpenMode.ForWrite);

                    int inserted = 0;
                    foreach (StkRowPlan.BlockPlan item in blockPlan)
                    {
                        var position = new Point3d(point.Value.X + item.X, point.Value.Y + item.Y, point.Value.Z);
                        if (!StkBlockInserter.TryInsertNamed(transaction, blocks, modelSpace, item.BlockName, position, scale, out BlockReference reference))
                        {
                            editor.WriteMessage($"\nHA_STK STK1: block '{item.BlockName}' not found; nothing committed.");
                            return;
                        }
                        StkRowPlan.FillAttributes(transaction, reference, item.Values);
                        inserted++;
                    }

                    foreach (StkRowPlan.TextPlan text in textPlan)
                    {
                        DBText created = StkRowPlan.CreateText(transaction, document.Database, text, point.Value);
                        modelSpace.AppendEntity(created);
                        transaction.AddNewlyCreatedDBObject(created, true);
                    }

                    transaction.Commit();
                    editor.WriteMessage($"\nHA_STK STK1: đã vẽ {inserted} khối và {textPlan.Count} nhãn.");
                }
            }
        }
    }

    private static string FormatPoint(Point3d point)
        => $"({point.X:0.###}, {point.Y:0.###}, {point.Z:0.###})";

    // Shows which DLL file AutoCAD actually loaded, so a stale in-session build is visible.
    private static string BuildStamp()
    {
        try
        {
            string path = typeof(HaStkCommands).Assembly.Location;
            return string.IsNullOrEmpty(path)
                ? "?"
                : System.IO.File.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm:ss");
        }
        catch (System.Exception)
        {
            return "?";
        }
    }
}
