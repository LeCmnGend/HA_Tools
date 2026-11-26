using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HA_STK
{
    // Layout from the original KCS STK.exe KCS_STK.frmMain, captured at runtime in Windows Sandbox.
    // Dump: HA_STK\.ai-context\kcs-stk-frmmain-controls.txt
    internal sealed class MainForm : Form
    {
        private MenuStrip MenuStrip1;
        private ToolStripMenuItem mnuFile, mnuTools;
        private ToolStripMenuItem mnuFile_New, mnuFile_Open, mnuFile_Save, mnuFile_Save_As, mnuFile_Export, mnuFile_Create_Text_File_Data, ExitToolStripMenuItem;
        private ToolStripMenuItem mnuTools_UserDefine, mnuTool_Copy;
        private VScrollBar VScrollBar1;
        private CheckBox chkPower_Insert;
        private PictureBox picTK;
        private GroupBox GroupBox1, grpTK;
        private TextBox txtCK_Name, txtCK_Num;
        private Label Label14, Label15;
        private Button butCK_Add, butCK_Mod, butCK_Del, butDel, butMod;
        private Button butSelectType;
        private PictureBox picType;
        private Label lblTypeCode, lblTypeName;

        // The original frmType input surface is retained as a recoverable code path.
        // It is not attached to the cleaned selector card until the corresponding
        // resource-backed behavior is verified; retaining it here prevents UI denoise
        // from becoming a functional deletion.
        private TextBox txtSH, txtSL, txtMo, txtL, txtL1, txtL2, txtL3, txtL4;
        private Label Label16, lblSL, lblMo, lblL, lblL1, lblL2, lblL3, lblL4;
        private Button butGetMaxLabel, butAdd;
        private ComboBox cboType;

        public MainForm()
        {
            Font = new Font("Microsoft Sans Serif", 9F);
            Text = "HA STK - Phần mềm thống kê thép hình";
            ClientSize = new Size(542, 603);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            // Menu
            MenuStrip1 = new MenuStrip { Name = "MenuStrip1", Dock = DockStyle.Top, Font = new Font("Segoe UI", 9F) };
            mnuFile = new ToolStripMenuItem { Name = "mnuFile", Text = "File" };
            mnuFile_New = new ToolStripMenuItem { Name = "mnuFile_New", Text = "New" };
            mnuFile_Open = new ToolStripMenuItem { Name = "mnuFile_Open", Text = "Open" };
            mnuFile_Save = new ToolStripMenuItem { Name = "mnuFile_Save", Text = "Save" };
            mnuFile_Save_As = new ToolStripMenuItem { Name = "mnuFile_Save_As", Text = "Save As" };
            mnuFile_Export = new ToolStripMenuItem { Name = "mnuFile_Export", Text = "Export" };
            mnuFile_Create_Text_File_Data = new ToolStripMenuItem { Name = "mnuFile_Create_Text_File_Data", Text = "Tạo file Text dữ liệu" };
            ExitToolStripMenuItem = new ToolStripMenuItem { Name = "ExitToolStripMenuItem", Text = "Exit" };
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] {
                mnuFile_New, mnuFile_Open, new ToolStripSeparator(), mnuFile_Save, mnuFile_Save_As,
                new ToolStripSeparator(), mnuFile_Export, new ToolStripSeparator(), mnuFile_Create_Text_File_Data,
                new ToolStripSeparator(), ExitToolStripMenuItem });
            // Shortcuts recovered from the original InitializeComponent (ShortcutKeys setters, Keys values 131150, 131151, 131155, 196691, 131141).
            mnuFile_New.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            mnuFile_Open.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            mnuFile_Save.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            mnuFile_Save_As.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.S;
            mnuFile_Export.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E;
            mnuTools = new ToolStripMenuItem { Name = "mnuTools", Text = "Công cụ" };
            mnuTools_UserDefine = new ToolStripMenuItem { Name = "mnuTools_UserDefine", Text = "Dữ liệu tùy chỉnh" };
            mnuTool_Copy = new ToolStripMenuItem { Name = "mnuTool_Copy", Text = "Copy cấu kiện" };
            mnuTools.DropDownItems.AddRange(new ToolStripItem[] { mnuTools_UserDefine, mnuTool_Copy });
            MenuStrip1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuTools });
            MainMenuStrip = MenuStrip1;

            // Canvas and scroll bar
            picTK = new PictureBox { Name = "picTK", Location = new Point(187, 27), Size = new Size(325, 548), BorderStyle = BorderStyle.FixedSingle, BackColor = Color.White };
            VScrollBar1 = new VScrollBar { Name = "VScrollBar1", Location = new Point(514, 24), Size = new Size(24, 538) };
            chkPower_Insert = new CheckBox { Name = "chkPower_Insert", Location = new Point(187, 581), Size = new Size(93, 20), Text = "Power Insert" };

            // Cấu Kiện group
            GroupBox1 = new GroupBox { Name = "GroupBox1", Location = new Point(5, 27), Size = new Size(173, 126), Text = "Cấu Kiện" };
            Label14 = new Label { Name = "Label14", Location = new Point(6, 18), Size = new Size(80, 19), Text = "Tên cấu kiện" };
            txtCK_Name = new TextBox { Name = "txtCK_Name", Location = new Point(9, 37), Size = new Size(157, 22), Text = "DT-1", Font = new Font("Arial Narrow", 9.75F) };
            Label15 = new Label { Name = "Label15", Location = new Point(6, 67), Size = new Size(80, 19), Text = "Số lượng" };
            txtCK_Num = new TextBox { Name = "txtCK_Num", Location = new Point(86, 64), Size = new Size(80, 21), Text = "1" };
            butCK_Add = new Button { Name = "butCK_Add", Location = new Point(6, 89), Size = new Size(64, 30), Text = "Add" };
            butCK_Mod = new Button { Name = "butCK_Mod", Location = new Point(71, 89), Size = new Size(47, 30), Text = "Mod" };
            butCK_Del = new Button { Name = "butCK_Del", Location = new Point(119, 89), Size = new Size(47, 30), Text = "Del" };
            GroupBox1.Controls.AddRange(new Control[] { Label14, txtCK_Name, Label15, txtCK_Num, butCK_Add, butCK_Mod, butCK_Del });

            // Original frmMain statistics group: dimensions and child positions recovered from the shipped control tree.
            grpTK = new GroupBox { Name = "grpTK", Location = new Point(5, 159), Size = new Size(173, 347), Text = "Thống Kê" };
            picType = new PictureBox { Name = "picType", Location = new Point(9, 20), Size = new Size(52, 52), SizeMode = PictureBoxSizeMode.Zoom, TabStop = false };
            lblTypeCode = new Label { Name = "lblTypeCode", Visible = false };
            lblTypeName = new Label { Name = "lblTypeName", Visible = false };
            butSelectType = new Button { Name = "butSelectType", Visible = false };

            // Original statistics-entry controls are reconstructed and kept available
            // for the restored handlers, but are not mixed into the cleaned selector card.
            Label16 = new Label { Name = "Label16", Location = new Point(6, 118), Size = new Size(80, 19), Text = "Số hiệu" };
            txtSH = new TextBox { Name = "txtSH", Location = new Point(86, 115), Size = new Size(50, 21) };
            lblSL = new Label { Name = "lblSL", Location = new Point(6, 145), Size = new Size(80, 19), Text = "Số lượng:" };
            txtSL = new TextBox { Name = "txtSL", Location = new Point(86, 142), Size = new Size(50, 21) };
            lblMo = new Label { Name = "lblMo", Location = new Point(6, 287), Size = new Size(80, 19), Text = "mo (kg/m) ...." };
            txtMo = new TextBox { Name = "txtMo", Location = new Point(86, 284), Size = new Size(80, 21) };
            lblL = new Label { Name = "lblL", Location = new Point(6, 318), Size = new Size(80, 19), Text = "L ................" };
            txtL = new TextBox { Name = "txtL", Location = new Point(86, 315), Size = new Size(80, 21) };
            lblL1 = new Label { Name = "lblL1", Location = new Point(6, 185), Size = new Size(80, 19), Text = "S1 ..............." };
            txtL1 = new TextBox { Name = "txtL1", Location = new Point(86, 182), Size = new Size(80, 21) };
            lblL2 = new Label { Name = "lblL2", Location = new Point(6, 210), Size = new Size(80, 19), Text = "S2 ..............." };
            txtL2 = new TextBox { Name = "txtL2", Location = new Point(86, 207), Size = new Size(80, 21) };
            lblL3 = new Label { Name = "lblL3", Location = new Point(6, 235), Size = new Size(80, 19), Text = "S3 ..............." };
            txtL3 = new TextBox { Name = "txtL3", Location = new Point(86, 232), Size = new Size(80, 21) };
            lblL4 = new Label { Name = "lblL4", Location = new Point(6, 260), Size = new Size(80, 19), Text = "S4 ..............." };
            txtL4 = new TextBox { Name = "txtL4", Location = new Point(86, 257), Size = new Size(80, 21) };
            butGetMaxLabel = new Button { Name = "butGetMaxLabel", Location = new Point(138, 115), Size = new Size(28, 23), Text = ">" };
            butAdd = new Button { Name = "butAdd", Location = new Point(12, 512), Size = new Size(73, 84), Text = "Add" };
            cboType = new ComboBox { Name = "cboType", Location = new Point(9, 78), Size = new Size(157, 22), DropDownStyle = ComboBoxStyle.DropDownList };
            grpTK.Controls.AddRange(new Control[] { txtMo, lblMo, cboType, butGetMaxLabel, txtSH, Label16, picType, txtL, lblL, txtL4, lblL4, txtL3, lblL3, txtL2, lblL2, txtL1, lblL1, txtSL, lblSL });
            butAdd.Click += (s, e) => AddStatisticRow();

            // Bottom buttons
            butDel = new Button { Name = "butDel", Location = new Point(91, 556), Size = new Size(80, 40), Text = "Delete" };
            butMod = new Button { Name = "butMod", Location = new Point(91, 512), Size = new Size(80, 40), Text = "Modify" };
            Controls.AddRange(new Control[] { MenuStrip1, GroupBox1, grpTK, picTK, VScrollBar1, chkPower_Insert, butAdd, butDel, butMod });

            // The visible UI is the evidence-backed 16-type selector.
            InitSteel();
            ApplyTypeSelection(1);

            // User-approved HA STK logo.
            var logoPath = System.IO.Path.Combine(
                System.AppDomain.CurrentDomain.BaseDirectory, "Assets", "Logo", "logo_user_2026.png");
            if (System.IO.File.Exists(logoPath))
            {
                using (var bitmap = new Bitmap(logoPath))
                using (var smallBitmap = new Bitmap(bitmap, new Size(32, 32)))
                {
                    Icon = Icon.FromHandle(smallBitmap.GetHicon());
                }
            }
        }

        // Steel data: Assets\KCS Steel v2.txt (one JSON row per section size).
        // Mo is part of the original catalog row and drives the read-only mo field.
        private sealed class SteelRow { public string Label; public int TypeId; public double Mo; public double[] Sizes = new double[4]; }
        private System.Collections.Generic.List<SteelRow> steel = new System.Collections.Generic.List<SteelRow>();

        // Prefixes are used only to render known catalog designations in the list.
        private static readonly System.Collections.Generic.Dictionary<int, string> Prefix =
            new System.Collections.Generic.Dictionary<int, string>
            {
                [1] = "L", [2] = "L", [3] = "H", [4] = "H", [5] = "C",
                [6] = "C", [7] = "Hộp", [8] = "C", [9] = "Z", [10] = "Pile"
            };

        private void InitSteel()
        {
            var path = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Assets", "KCS Steel v2.txt");
            var rx = new System.Text.RegularExpressions.Regex(
                @"""label"":""([^""]*)"",""typeid"":(\d+),""mo"":[-0-9.Ee]+,""size1"":([-0-9.Ee]+),""size2"":([-0-9.Ee]+),""size3"":([-0-9.Ee]+),""size4"":([-0-9.Ee]+)");
            if (System.IO.File.Exists(path))
            {
                foreach (var line in System.IO.File.ReadAllLines(path, System.Text.Encoding.UTF8))
                {
                    var m = rx.Match(line);
                    if (!m.Success) continue;
                    var moMatch = System.Text.RegularExpressions.Regex.Match(line, @"""mo"":([-0-9.Ee]+)");
                    if (!moMatch.Success) continue;
                    var inv = System.Globalization.CultureInfo.InvariantCulture;
                    steel.Add(new SteelRow
                    {
                        Label = m.Groups[1].Value,
                        TypeId = int.Parse(m.Groups[2].Value, inv),
                        Mo = double.Parse(moMatch.Groups[1].Value, inv),
                        Sizes = new[] {
                            double.Parse(m.Groups[3].Value, inv), double.Parse(m.Groups[4].Value, inv),
                            double.Parse(m.Groups[5].Value, inv), double.Parse(m.Groups[6].Value, inv) }
                    });
                }
            }

            for (int i = 0; i < steel.Count; i++)
            {
                int n = 0;
                for (int k = 0; k < steel[i].Sizes.Length; k++) if (steel[i].Sizes[k] != 0) n = k + 1;
                if (steel[i].TypeId >= 0 && steel[i].TypeId < sizeCount.Length) sizeCount[steel[i].TypeId] = n;
                cboType.Items.Add(Designation(steel[i]));
            }

            picType.Cursor = Cursors.Hand;
            picType.Click += (s, e) => ShowTypePicker();
            butSelectType.Click += (s, e) => ShowTypePicker();
            butGetMaxLabel.Click += (s, e) => GetMaxStatisticLabel();
            cboType.SelectedIndexChanged += OnCustomSelect;
            mnuTools_UserDefine.Click += (s, e) => ShowUserDataDialog();
            mnuTool_Copy.Click += (s, e) => CopyComponent();
            mnuFile_New.Click += (s, e) => NewStkFile();
            mnuFile_Open.Click += (s, e) => OpenStkFile();
            mnuFile_Save.Click += (s, e) => SaveStkFile(false);
            mnuFile_Save_As.Click += (s, e) => SaveStkFile(true);
            mnuFile_Export.Click += (s, e) => ExportStkData();
            mnuFile_Create_Text_File_Data.Click += (s, e) => CreateTextDataFile();
            ExitToolStripMenuItem.Click += (s, e) => Close();
            butCK_Add.Click += (s, e) => AddComponentRow();
            butCK_Mod.Click += (s, e) => ModifyComponentCount();
            butCK_Del.Click += (s, e) => DeleteComponent();
            butMod.Click += (s, e) => ModifySelectedRow();
            picTK.Paint += (s, e) => DrawStkList(e.Graphics);
            picTK.MouseDown += OnStkListMouseDown;
            picTK.Resize += (s, e) => UpdateStkScroll();
            VScrollBar1.Scroll += (s, e) => picTK.Invalidate();
            UpdateStkScroll();
            BackColor = Color.White;
            CtkTheme.Apply(this);
        }

        // File > Open: standard Windows open dialog, title "Open", filter "STK File (*.stk)".
        // The codec is kept in StkFile; this handler only commits a successfully read document to the form state.
        private string currentStkPath;
        private List<StkRecord> stkRecords = new List<StkRecord>();
        private int selectedTypeCode = 1;
        private int selectedRecord = -1;
        private int selectedHeader = -1;   // component (DataType 1) row the Cấu Kiện panel refers to
        private int currentTypeId = 1;
        private int[] sizeCount = new int[100];
        private int currentSizeCount = 4;
        private bool customMode;

        private void ResetStkView()
        {
            selectedRecord = -1;
            selectedHeader = -1;
            UpdateStkScroll();
        }

        private void NewStkFile()
        {
            stkRecords = new List<StkRecord>();
            currentStkPath = null;
            Text = "HA STK - Phần mềm thống kê thép hình";
            ResetStkView();
        }

        private void OpenStkFile()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Open";
                dlg.Filter = "STK File (*.stk)|*.stk";
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var loadedRecords = StkFile.Read(dlg.FileName);
                    stkRecords = loadedRecords;
                    currentStkPath = dlg.FileName;
                    Text = "HA STK - " + System.IO.Path.GetFileNameWithoutExtension(dlg.FileName);
                    ResetStkView();
                }
                catch (System.Exception ex)
                {
                    KcsMessage.Show(this, ex.Message);
                }
            }
        }

        // File > Save / Save As: writes stkRecords with StkFile.Write.
        private void SaveStkFile(bool saveAs)
        {
            var targetPath = currentStkPath;
            if (saveAs || targetPath == null)
            {
                using (var dlg = new SaveFileDialog())
                {
                    dlg.Filter = "STK File (*.stk)|*.stk";
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    targetPath = dlg.FileName;
                }
            }
            try
            {
                StkFile.Write(targetPath, stkRecords);
                currentStkPath = targetPath;
                Text = "HA STK - " + System.IO.Path.GetFileNameWithoutExtension(targetPath);
            }
            catch (System.Exception ex)
            {
                KcsMessage.Show(this, ex.Message);
            }
        }

        // File > Export: portable UTF-8 CSV export of the current .stk rows.
        // The separate "Tạo file Text dữ liệu" menu remains reserved for its own format.
        private void ExportStkData()
        {
            if (stkRecords.Count == 0)
            {
                KcsMessage.Show(this, "Chưa có dữ liệu để Export.");
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Export dữ liệu STK";
                dlg.Filter = "CSV UTF-8 (*.csv)|*.csv|All files (*.*)|*.*";
                dlg.DefaultExt = "csv";
                dlg.AddExtension = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var inv = System.Globalization.CultureInfo.InvariantCulture;
                    var lines = new System.Collections.Generic.List<string>
                    {
                        "DataType,Label,TypeId,SL,Mo,S1,S2,S3,S4,L"
                    };
                    foreach (var r in stkRecords)
                    {
                        lines.Add(string.Join(",", new[]
                        {
                            r.DataType.ToString(inv),
                            CsvCell(r.Label),
                            r.TypeId.ToString(inv),
                            r.SL.ToString(inv),
                            r.Mo.ToString("0.#############################", inv),
                            r.Sizes[0].ToString("0.#############################", inv),
                            r.Sizes[1].ToString("0.#############################", inv),
                            r.Sizes[2].ToString("0.#############################", inv),
                            r.Sizes[3].ToString("0.#############################", inv),
                            r.L.ToString(inv)
                        }));
                    }
                    System.IO.File.WriteAllLines(dlg.FileName, lines, new System.Text.UTF8Encoding(true));
                }
                catch (System.Exception ex)
                {
                    KcsMessage.Show(this, ex.Message);
                }
            }
        }

        private static string CsvCell(string value)
        {
            var text = value ?? "";
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        }

        // File > Tạo file Text dữ liệu: readable pipe-delimited text for all current .stk rows.
        // This is intentionally separate from the CSV Export format.
        private void CreateTextDataFile()
        {
            if (stkRecords.Count == 0)
            {
                KcsMessage.Show(this, "Chưa có dữ liệu để tạo file Text.");
                return;
            }

            using (var dlg = new SaveFileDialog())
            {
                dlg.Title = "Tạo file Text dữ liệu STK";
                dlg.Filter = "Text data (*.txt)|*.txt|All files (*.*)|*.*";
                dlg.DefaultExt = "txt";
                dlg.AddExtension = true;
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    var inv = System.Globalization.CultureInfo.InvariantCulture;
                    var text = new System.Text.StringBuilder();
                    text.AppendLine("# HA STK data");
                    text.AppendLine("# DataType|Label|TypeId|SL|Mo|S1|S2|S3|S4|L");
                    foreach (var r in stkRecords)
                    {
                        text.Append(r.DataType.ToString(inv)).Append('|')
                            .Append(TextCell(r.Label)).Append('|')
                            .Append(r.TypeId.ToString(inv)).Append('|')
                            .Append(r.SL.ToString(inv)).Append('|')
                            .Append(r.Mo.ToString("0.#############################", inv)).Append('|')
                            .Append(r.Sizes[0].ToString("0.#############################", inv)).Append('|')
                            .Append(r.Sizes[1].ToString("0.#############################", inv)).Append('|')
                            .Append(r.Sizes[2].ToString("0.#############################", inv)).Append('|')
                            .Append(r.Sizes[3].ToString("0.#############################", inv)).Append('|')
                            .AppendLine(r.L.ToString(inv));
                    }
                    System.IO.File.WriteAllText(dlg.FileName, text.ToString(), new System.Text.UTF8Encoding(true));
                }
                catch (System.Exception ex)
                {
                    KcsMessage.Show(this, ex.Message);
                }
            }
        }

        private static string TextCell(string value)
        {
            return (value ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
        }

        // ---- Danh sách thống kê trên picTK (mép cột theo ảnh STK gốc 1:1) ----
        private const int StkRowH = 30;
        // The original fixed form places picTK at 325x548; its inner table uses these fixed x offsets.
        private static readonly int[] StkColumnOffsets = { 0, 41, 201, 271, 324 };

        private int[] StkEdges(int w)
        {
            var edges = new int[5];
            int right = System.Math.Max(0, System.Math.Min(StkColumnOffsets[4], w - 1));
            for (int k = 0; k < StkColumnOffsets.Length; k++)
                edges[k] = System.Math.Min(StkColumnOffsets[k], right);
            edges[4] = right;
            return edges;
        }

        // Designation of a stat row: the steel row of the same typeid whose non-zero sizes equal the row's sizes.
        // Without a match, the sizes are written out.
        private string RowDesignation(StkRecord r)
        {
            if (r.TypeId == 91)
            {
                if (userDefine == null) LoadUserDefine();
                if (r.Sizes != null && r.Sizes.Length > 0 &&
                    r.Sizes[0] >= 1m && r.Sizes[0] <= int.MaxValue && decimal.Truncate(r.Sizes[0]) == r.Sizes[0])
                {
                    int key = (int)r.Sizes[0];
                    foreach (var custom in userDefine)
                        if (custom.Index == key) return custom.Name;
                }
                return "";
            }

            foreach (var s in steel)
            {
                if (s.TypeId != r.TypeId) continue;
                bool any = false, ok = true;
                for (int k = 0; k < 4; k++)
                {
                    if (s.Sizes[k] == 0) continue;
                    any = true;
                    if (System.Math.Abs(s.Sizes[k] - (double)r.Sizes[k]) > 1e-9) { ok = false; break; }
                }
                if (ok && any) return Designation(s);
            }
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            var parts = new System.Collections.Generic.List<string>();
            for (int k = 0; k < 4; k++) if (r.Sizes[k] != 0) parts.Add(r.Sizes[k].ToString("0.###", inv));
            string prefix = Prefix.TryGetValue(r.TypeId, out var knownPrefix) ? knownPrefix : "";
            return prefix + "-" + string.Join("x", parts);
        }

        private void DrawStkList(System.Drawing.Graphics g)
        {
            g.Clear(Color.White);
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            int w = picTK.ClientSize.Width;
            int viewH = picTK.ClientSize.Height;
            int scroll = VScrollBar1.Enabled ? VScrollBar1.Value : 0;
            var edges = StkEdges(w);
            using (var pen = new Pen(CtkTheme.Border))
            using (var fText = new Font("Microsoft Sans Serif", 9F))
            using (var fHead = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold))
            using (var brHeaderFill = new SolidBrush(CtkTheme.Dark))
            using (var brHeaderText = new SolidBrush(CtkTheme.TextOnPrimary))
            using (var brBlack = new SolidBrush(CtkTheme.Text))
            using (var fLeft = new StringFormat { LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
            using (var fRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                for (int i = 0; i < stkRecords.Count; i++)
                {
                    var r = stkRecords[i];
                    int y = i * StkRowH - scroll;
                    if (y + StkRowH < 0 || y > viewH) continue;
                    if (r.DataType == 1)
                    {
                        // Component row: dark green band (CTK style), name on the left, Số lượng on the right, white bold.
                        g.FillRectangle(brHeaderFill, 0, y, w, StkRowH);
                        g.DrawRectangle(pen, 0, y, w - 1, StkRowH);
                        g.DrawString(r.Label, fHead, brHeaderText, new RectangleF(edges[0] + 4, y, edges[4] - edges[0] - 8, StkRowH), fLeft);
                        g.DrawString(r.SL.ToString(inv), fHead, brHeaderText, new RectangleF(edges[3], y, edges[4] - edges[3] - 6, StkRowH), fRight);
                    }
                    else
                    {
                        // Statistic row: Số hiệu | designation | L | Số lượng.
                        g.DrawRectangle(pen, 0, y, w - 1, StkRowH);
                        for (int k = 1; k < 4; k++) g.DrawLine(pen, edges[k], y, edges[k], y + StkRowH);
                        string[] cells = { r.Label, RowDesignation(r), r.L.ToString(inv), r.SL.ToString(inv) };
                        for (int k = 0; k < 4; k++)
                            g.DrawString(cells[k], fText, brBlack, new RectangleF(edges[k] + 4, y, edges[k + 1] - edges[k] - 8, StkRowH), fLeft);
                    }
                    if (i == selectedRecord)
                    {
                        using (var sel = new Pen(CtkTheme.Accent, 3)) g.DrawRectangle(sel, 1, y + 1, w - 3, StkRowH - 3);
                    }
                }
            }
        }

        // Click a row: keep component editing and update only the recovered type card.
        private void OnStkListMouseDown(object sender, MouseEventArgs e)
        {
            int idx = (e.Y + (VScrollBar1.Enabled ? VScrollBar1.Value : 0)) / StkRowH;
            if (idx < 0 || idx >= stkRecords.Count)
            {
                selectedRecord = -1;
                selectedHeader = -1;
                picTK.Invalidate();
                return;
            }

            var r = stkRecords[idx];
            selectedRecord = idx;
            if (r.DataType == 1)
            {
                selectedHeader = idx;
                FillComponentFields(r);
            }
            else
            {
                int h = idx - 1;
                while (h >= 0 && stkRecords[h].DataType != 1) h--;
                selectedHeader = h;
                if (h >= 0) FillComponentFields(stkRecords[h]);
                FillStatisticFields(r);
            }
            picTK.Invalidate();
        }

        // Del (Cấu Kiện): confirm "Xác minh:" (Yes / No, as in the original), then remove the selected component
        // and the statistic rows that follow it (up to the next component row).
        private void DeleteComponent()
        {
            if (selectedHeader < 0 || selectedHeader >= stkRecords.Count || stkRecords[selectedHeader].DataType != 1)
            {
                KcsMessage.Show(this, "Chưa chọn cấu kiện.");
                return;
            }
            var comp = stkRecords[selectedHeader];
            var answer = MessageBox.Show(this, "Bạn đã chọn xoá cấu kiện: '" + comp.Label + "'?", "Xác minh:",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            int end = selectedHeader + 1;
            while (end < stkRecords.Count && stkRecords[end].DataType != 1) end++;
            stkRecords.RemoveRange(selectedHeader, end - selectedHeader);
            selectedHeader = -1;
            selectedRecord = -1;
            UpdateStkScroll();
        }

        // Công cụ > Copy cấu kiện: duplicate the selected component and its statistic rows.
        private void CopyComponent()
        {
            if (selectedHeader < 0 || selectedHeader >= stkRecords.Count || stkRecords[selectedHeader].DataType != 1)
            {
                KcsMessage.Show(this, "Chưa chọn cấu kiện.");
                return;
            }

            int end = selectedHeader + 1;
            while (end < stkRecords.Count && stkRecords[end].DataType != 1) end++;

            var copies = new List<StkRecord>();
            for (int i = selectedHeader; i < end; i++) copies.Add(CloneRecord(stkRecords[i]));
            copies[0].Label = NextCopyLabel(stkRecords[selectedHeader].Label);

            stkRecords.InsertRange(end, copies);
            selectedHeader = end;
            selectedRecord = end;
            FillComponentFields(stkRecords[selectedHeader]);
            UpdateStkScroll();
            picTK.Invalidate();
        }

        private string NextCopyLabel(string label)
        {
            var baseLabel = string.IsNullOrWhiteSpace(label) ? "Cấu kiện" : label.Trim();
            var candidate = baseLabel + " (Copy)";
            int suffix = 2;
            while (ContainsComponentLabel(candidate))
            {
                candidate = baseLabel + " (Copy " + suffix.ToString(System.Globalization.CultureInfo.InvariantCulture) + ")";
                suffix++;
            }
            return candidate;
        }

        private bool ContainsComponentLabel(string label)
        {
            for (int i = 0; i < stkRecords.Count; i++)
                if (stkRecords[i].DataType == 1 && string.Equals(stkRecords[i].Label, label, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private static StkRecord CloneRecord(StkRecord source)
        {
            return new StkRecord
            {
                DataType = source.DataType,
                Label = source.Label,
                TypeId = source.TypeId,
                SL = source.SL,
                Mo = source.Mo,
                Sizes = source.Sizes == null ? new decimal[4] : (decimal[])source.Sizes.Clone(),
                L = source.L
            };
        }

        // Mod (Cấu Kiện): writes Số lượng to the selected component row.
        private void ModifyComponentCount()
        {
            if (selectedHeader < 0 || selectedHeader >= stkRecords.Count || stkRecords[selectedHeader].DataType != 1)
            {
                KcsMessage.Show(this, "Chưa chọn cấu kiện.");
                return;
            }
            int sl;
            if (!int.TryParse(txtCK_Num.Text, out sl))
            {
                KcsMessage.Show(this, "Số lượng không hợp lệ.");
                return;
            }
            stkRecords[selectedHeader].SL = sl;
            picTK.Invalidate();
        }

        private void ModifySelectedRow()
        {
            if (selectedRecord < 0 || selectedRecord >= stkRecords.Count)
            {
                KcsMessage.Show(this, "Chưa chọn dòng.");
                return;
            }

            if (stkRecords[selectedRecord].DataType == 1)
            {
                ModifyComponentCount();
                return;
            }

            if (stkRecords[selectedRecord].DataType != 2)
            {
                KcsMessage.Show(this, "Loại dòng không được hỗ trợ.");
                return;
            }

            int sl, l;
            decimal mo;
            decimal[] sizes;
            if (!TryReadStatisticFields(out sl, out mo, out sizes, out l))
            {
                KcsMessage.Show(this, "Thông số thống kê không hợp lệ.");
                return;
            }

            if (currentTypeId >= 1 && currentTypeId <= 10)
            {
                decimal[] catalogSizes;
                decimal catalogMo;
                if (!TryReadSelectedCatalogSizes(out catalogSizes, out catalogMo))
                {
                    KcsMessage.Show(this, "Chưa chọn tiết diện thép.");
                    return;
                }
                sizes = catalogSizes;
                mo = catalogMo;
            }
            else if (currentTypeId == 91)
            {
                UserRow custom;
                if (!TryReadSelectedCustomSection(out custom))
                {
                    KcsMessage.Show(this, "Chưa chọn dữ liệu tùy chỉnh.");
                    return;
                }
                sizes = new decimal[4];
                sizes[0] = custom.Index;
            }

            var row = stkRecords[selectedRecord];
            row.Label = txtSH.Text.Trim();
            row.TypeId = currentTypeId > 0 ? currentTypeId : row.TypeId;
            row.SL = sl;
            row.Mo = mo;
            row.Sizes[0] = sizes[0];
            row.Sizes[1] = sizes[1];
            row.Sizes[2] = sizes[2];
            row.Sizes[3] = sizes[3];
            row.L = l;
            picTK.Invalidate();
        }

        private void FillComponentFields(StkRecord comp)
        {
            txtCK_Name.Text = comp.Label;
            txtCK_Num.Text = comp.SL.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        // The original control tree places a ">" button beside Số hiệu.
        // Recover its safe behavior from the STK row schema: choose the next
        // numeric label within the selected component's statistic block.
        private void GetMaxStatisticLabel()
        {
            int start = 0;
            int end = stkRecords.Count;
            if (selectedHeader >= 0 && selectedHeader < stkRecords.Count && stkRecords[selectedHeader].DataType == 1)
            {
                start = selectedHeader + 1;
                end = start;
                while (end < stkRecords.Count && stkRecords[end].DataType != 1) end++;
            }

            int max = 0;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            for (int i = start; i < end; i++)
            {
                var row = stkRecords[i];
                if (row.DataType != 2) continue;
                int label;
                if (int.TryParse(row.Label, System.Globalization.NumberStyles.Integer, inv, out label))
                    max = System.Math.Max(max, label);
            }

            txtSH.Text = (max + 1).ToString(inv);
            txtSH.Focus();
            txtSH.SelectAll();
        }

        private void FillStatisticFields(StkRecord r)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            currentTypeId = r.TypeId;
            if (r.TypeId >= 1 && r.TypeId <= 10) ShowSection(r.TypeId);
            else if (r.TypeId == 12) ShowPlate();
            else if (r.TypeId == 98) ShowArea();
            else if (r.TypeId == 13) ShowBolt();
            else if (r.TypeId == 99) ShowType99();
            else if (r.TypeId == 91) ShowCustom(null, FindCustomPosition(r.Sizes), false);
            else
            {
                RestoreSteelRows();
                ShowSizeRows(r.TypeId == 11 ? 4 : 0);
                UpdateTypeCard(r.TypeId);
            }
            int pos = cboType.Items.IndexOf(RowDesignation(r));
            if (pos >= 0) cboType.SelectedIndex = pos;
            txtSH.Text = r.Label ?? "";
            txtSL.Text = r.SL.ToString(inv);
            txtL1.Text = r.Sizes[0].ToString("0.###", inv);
            txtL2.Text = r.Sizes[1].ToString("0.###", inv);
            txtL3.Text = r.Sizes[2].ToString("0.###", inv);
            txtL4.Text = r.Sizes[3].ToString("0.###", inv);
            txtMo.Text = r.Mo.ToString("0.###", inv);
            txtL.Text = r.L.ToString(inv);
        }

        private void ShowSizeRows(int n)
        {
            currentSizeCount = n;
            lblL1.Visible = txtL1.Visible = n >= 1;
            lblL2.Visible = txtL2.Visible = n >= 2;
            lblL3.Visible = txtL3.Visible = n >= 3;
            lblL4.Visible = txtL4.Visible = n >= 4;
        }

        private void HideSizeRows()
        {
            lblL1.Visible = txtL1.Visible = false;
            lblL2.Visible = txtL2.Visible = false;
            lblL3.Visible = txtL3.Visible = false;
            lblL4.Visible = txtL4.Visible = false;
            currentSizeCount = 0;
        }

        private static bool TryDec(string text, out decimal value)
        {
            return decimal.TryParse(text, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out value);
        }

        private bool TryReadStatisticFields(out int sl, out decimal mo, out decimal[] sizes, out int l)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            mo = 0m;
            l = 0;
            sizes = new decimal[4];
            if (!int.TryParse(txtSL.Text, System.Globalization.NumberStyles.Integer, inv, out sl) ||
                !TryDec(txtMo.Text, out mo) ||
                !int.TryParse(txtL.Text, System.Globalization.NumberStyles.Integer, inv, out l))
                return false;

            var boxes = new[] { txtL1, txtL2, txtL3, txtL4 };
            int count = System.Math.Max(0, System.Math.Min(currentSizeCount, boxes.Length));
            for (int i = 0; i < count; i++)
                if (!TryDec(boxes[i].Text, out sizes[i])) return false;
            return true;
        }

        // Original Get_Data always persists Length1..Length4, including catalog types 1..10.
        // Those fields are hidden in the recovered panel, so read them from the selected catalog row.
        private bool TryReadSelectedCatalogSizes(out decimal[] sizes, out decimal mo)
        {
            sizes = new decimal[4];
            mo = 0m;
            if (currentTypeId < 1 || currentTypeId > 10) return false;
            if (cboType.SelectedIndex < 0 || cboType.SelectedIndex >= steel.Count) return false;

            var section = steel[cboType.SelectedIndex];
            if (section.TypeId != currentTypeId) return false;
            for (int k = 0; k < sizes.Length; k++) sizes[k] = (decimal)section.Sizes[k];
            mo = (decimal)section.Mo;
            return true;
        }

        private bool TryReadSelectedCustomSection(out UserRow selected)
        {
            selected = null;
            if (currentTypeId != 91 || userDefine == null || cboType.SelectedIndex < 0 || cboType.SelectedIndex >= userDefine.Count)
                return false;
            selected = userDefine[cboType.SelectedIndex];
            return selected.Index > 0;
        }

        private int FindCustomPosition(decimal[] sizes)
        {
            if (userDefine == null) LoadUserDefine();
            if (sizes == null || sizes.Length == 0 || sizes[0] < 1m || sizes[0] > int.MaxValue || decimal.Truncate(sizes[0]) != sizes[0])
                return -1;
            int key = (int)sizes[0];
            for (int i = 0; i < userDefine.Count; i++)
                if (userDefine[i].Index == key) return i;
            return -1;
        }

        private void AddStatisticRow()
        {
            if (!PickerResourceNames.ContainsKey(currentTypeId))
            {
                KcsMessage.Show(this, "Chưa chọn mã loại hợp lệ.");
                return;
            }

            int sl, l;
            decimal mo;
            decimal[] sizes;
            if (!TryReadStatisticFields(out sl, out mo, out sizes, out l))
            {
                KcsMessage.Show(this, "Thông số nhập không hợp lệ.");
                return;
            }

            if (currentTypeId >= 1 && currentTypeId <= 10)
            {
                decimal[] catalogSizes;
                decimal catalogMo;
                if (!TryReadSelectedCatalogSizes(out catalogSizes, out catalogMo))
                {
                    KcsMessage.Show(this, "Chưa chọn tiết diện thép.");
                    return;
                }
                sizes = catalogSizes;
                mo = catalogMo;
            }
            else if (currentTypeId == 91)
            {
                UserRow custom;
                if (!TryReadSelectedCustomSection(out custom))
                {
                    KcsMessage.Show(this, "Chưa chọn dữ liệu tùy chỉnh.");
                    return;
                }
                sizes = new decimal[4];
                sizes[0] = custom.Index;
            }

            stkRecords.Add(new StkRecord
            {
                DataType = 2,
                Label = txtSH.Text.Trim(),
                TypeId = currentTypeId,
                SL = sl,
                Mo = mo,
                Sizes = sizes,
                L = l
            });
            UpdateStkScroll();
        }

        // Scroll range follows the number of rows. Effective range = total - view height.
        private void UpdateStkScroll()
        {
            int total = stkRecords.Count * StkRowH;
            int view = picTK.ClientSize.Height;
            if (total <= view)
            {
                VScrollBar1.Enabled = false;
                VScrollBar1.Value = 0;
            }
            else
            {
                VScrollBar1.Enabled = true;
                VScrollBar1.Minimum = 0;
                VScrollBar1.Maximum = total - 1;
                VScrollBar1.LargeChange = view;
                VScrollBar1.SmallChange = StkRowH;
                if (VScrollBar1.Value > total - view) VScrollBar1.Value = total - view;
            }
            picTK.Invalidate();
        }

        // Add (component): one DataType 1 row = name (txtCK_Name) and Số lượng (txtCK_Num).
        private void AddComponentRow()
        {
            int sl;
            if (!int.TryParse(txtCK_Num.Text, out sl))
            {
                KcsMessage.Show(this, "Số lượng không hợp lệ.");
                return;
            }
            stkRecords.Add(new StkRecord { DataType = 1, Label = txtCK_Name.Text.Trim(), SL = sl });
            UpdateStkScroll();
        }

        // "Xác minh:" confirmation before deleting (original wording and OK / Cancel buttons).
        private bool ConfirmVerify(System.Windows.Forms.IWin32Window owner, string text)
        {
            using (var f = new Form())
            {
                f.Font = new Font("Microsoft Sans Serif", 9F);
                f.Text = "Xác minh:";
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ShowInTaskbar = false;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(298, 130);

                var icon = new PictureBox { Image = SystemIcons.Question.ToBitmap(), Location = new Point(16, 22), Size = new Size(32, 32), SizeMode = PictureBoxSizeMode.StretchImage };
                var lbl = new Label { Text = text, Location = new Point(60, 30), AutoSize = true };
                var btnOk = new Button { Text = "OK", Location = new Point(96, 82), Size = new Size(80, 26), DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = "Cancel", Location = new Point(186, 82), Size = new Size(80, 26), DialogResult = DialogResult.Cancel };

                f.Controls.Add(icon);
                f.Controls.Add(lbl);
                f.Controls.Add(btnOk);
                f.Controls.Add(btnCancel);
                f.AcceptButton = btnOk;
                f.CancelButton = btnCancel;
                return f.ShowDialog(owner) == DialogResult.OK;
            }
        }

        // Child dialog opened by Thêm / Hiệu chỉnh: Tên and Mo (kG/m) inside a sunken panel, Hoàn thành / Hủy bỏ.
        // Layout estimated from the original screenshot (not measured).
        private bool ShowUserDataEdit(System.Windows.Forms.IWin32Window owner, ref string name, ref string mo)
        {
            using (var f = new Form())
            {
                f.Font = new Font("Microsoft Sans Serif", 9F);
                f.Text = "Dữ liệu tùy chỉnh";
                f.FormBorderStyle = FormBorderStyle.FixedSingle;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(369, 230);
                f.Icon = this.Icon;

                var panel = new Panel { Location = new Point(10, 16), Size = new Size(349, 113), BorderStyle = BorderStyle.Fixed3D };
                var lblName = new Label { Text = "Tên", Location = new Point(15, 28), AutoSize = true };
                var txtName = new TextBox { Text = name, Location = new Point(90, 22), Size = new Size(176, 20) };
                var lblMo = new Label { Text = "Mo (kG/m)", Location = new Point(15, 55), AutoSize = true };
                var txtMo = new TextBox { Text = mo, Location = new Point(90, 48), Size = new Size(85, 20) };
                var btnOk = new Button { Text = "Hoàn thành", Location = new Point(100, 154), Size = new Size(85, 45), DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = "Hủy bỏ", Location = new Point(191, 154), Size = new Size(85, 45), DialogResult = DialogResult.Cancel };

                panel.Controls.Add(lblName);
                panel.Controls.Add(txtName);
                panel.Controls.Add(lblMo);
                panel.Controls.Add(txtMo);
                f.Controls.Add(panel);
                f.Controls.Add(btnOk);
                f.Controls.Add(btnCancel);
                f.AcceptButton = btnOk;
                f.CancelButton = btnCancel;

                if (f.ShowDialog(owner) != DialogResult.OK) return false;
                name = txtName.Text;
                mo = txtMo.Text;
                return true;
            }
        }

        // "Dữ liệu tùy chỉnh": table of custom sections (STT, Tên, Mo (kG/m)) with Thêm / Hiệu chỉnh / Xóa and Hoàn thành / Hủy bỏ.
        // Layout is estimated from the original screenshot (not measured in the sandbox: the menu handler fails headless).
        private void ShowUserDataDialog()
        {
            if (userDefine == null) LoadUserDefine();
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            using (var f = new Form())
            {
                f.Font = new Font("Microsoft Sans Serif", 9F);
                f.Text = "Dữ liệu tùy chỉnh";
                f.FormBorderStyle = FormBorderStyle.FixedSingle;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(546, 620);
                f.Icon = this.Icon;

                var grid = new DataGridView
                {
                    Location = new Point(32, 56),
                    Size = new Size(411, 497),
                    BackgroundColor = Color.DarkGray,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    AllowUserToResizeRows = false,
                    RowHeadersVisible = false,
                    MultiSelect = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                    BorderStyle = BorderStyle.Fixed3D,
                };
                grid.Columns.Add("STT", "STT");
                grid.Columns.Add("Ten", "Tên");
                grid.Columns.Add("Mo", "Mo (kG/m)");
                grid.Columns[0].Width = 51; grid.Columns[0].ReadOnly = true;
                grid.Columns[1].Width = 194;
                grid.Columns[2].Width = 106;

                int SelectedRowIndex()
                {
                    if (grid.SelectedRows.Count > 0) return grid.SelectedRows[0].Index;
                    return grid.CurrentCell == null ? -1 : grid.CurrentCell.RowIndex;
                }

                foreach (var r in userDefine)
                {
                    grid.Rows.Add(r.Index, r.Name, r.Mo.ToString("0.00", inv));
                }
                if (grid.Rows.Count > 0) grid.Rows[0].Selected = true;

                var btnAdd = new Button { Text = "Thêm", Location = new Point(460, 57), Size = new Size(85, 42) };
                var btnEdit = new Button { Text = "Hiệu chỉnh", Location = new Point(460, 115), Size = new Size(85, 42) };
                var btnDel = new Button { Text = "Xóa", Location = new Point(460, 173), Size = new Size(85, 42) };
                var btnOk = new Button { Text = "Hoàn thành", Location = new Point(197, 568), Size = new Size(85, 44) };
                var btnCancel = new Button { Text = "Hủy bỏ", Location = new Point(290, 568), Size = new Size(85, 44), DialogResult = DialogResult.Cancel };
                string selectedName = customMode && cboType.SelectedIndex >= 0
                    ? System.Convert.ToString(cboType.SelectedItem)
                    : null;
                int selectedIndex = customMode ? cboType.SelectedIndex : -1;
                bool saved = false;

                btnAdd.Click += (s, e) =>
                {
                    string n = "", m = "0.00";
                    double mo;
                    if (!ShowUserDataEdit(f, ref n, ref m)) return;
                    if (n.Trim() == "" || !TryParseUserMo(m, out mo))
                    {
                        KcsMessage.Show(f, "Tên hoặc Mo (kG/m) không hợp lệ.");
                        return;
                    }
                    int nextIndex = 1;
                    foreach (DataGridViewRow existing in grid.Rows)
                    {
                        int existingIndex;
                        if (int.TryParse(System.Convert.ToString(existing.Cells[0].Value ?? ""), out existingIndex))
                            nextIndex = System.Math.Max(nextIndex, existingIndex + 1);
                    }
                    int idx = grid.Rows.Add(nextIndex, n.Trim(), mo.ToString("0.00", inv));
                    grid.ClearSelection();
                    grid.Rows[idx].Selected = true;
                    grid.CurrentCell = grid.Rows[idx].Cells[1];
                    selectedName = n.Trim();
                    selectedIndex = idx;
                };
                btnEdit.Click += (s, e) =>
                {
                    int rowIndex = SelectedRowIndex();
                    if (rowIndex < 0 || rowIndex >= grid.Rows.Count) return;
                    var row = grid.Rows[rowIndex];
                    string oldName = System.Convert.ToString(row.Cells[1].Value ?? "");
                    string n = System.Convert.ToString(row.Cells[1].Value ?? ""), m = System.Convert.ToString(row.Cells[2].Value ?? "");
                    double mo;
                    if (!ShowUserDataEdit(f, ref n, ref m)) return;
                    if (n.Trim() == "" || !TryParseUserMo(m, out mo))
                    {
                        KcsMessage.Show(f, "Tên hoặc Mo (kG/m) không hợp lệ.");
                        return;
                    }
                    row.Cells[1].Value = n.Trim();
                    row.Cells[2].Value = mo.ToString("0.00", inv);
                    if (string.Equals(oldName, selectedName, System.StringComparison.Ordinal))
                        selectedName = n.Trim();
                    selectedIndex = rowIndex;
                };
                btnDel.Click += (s, e) =>
                {
                    int rowIndex = SelectedRowIndex();
                    if (rowIndex < 0 || rowIndex >= grid.Rows.Count) return;
                    var row = grid.Rows[rowIndex];
                    string name = System.Convert.ToString(row.Cells[1].Value ?? "");
                    if (!ConfirmVerify(f, "Xóa dữ liệu: " + name)) return;
                    grid.Rows.RemoveAt(rowIndex);
                    if (string.Equals(name, selectedName, System.StringComparison.Ordinal))
                    {
                        selectedName = null;
                        selectedIndex = rowIndex;
                    }
                };
                btnOk.Click += (s, e) =>
                {
                    var rows = new System.Collections.Generic.List<UserRow>();
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        var name = System.Convert.ToString(row.Cells[1].Value ?? "").Trim();
                        int index;
                        double mo;
                        if (!int.TryParse(System.Convert.ToString(row.Cells[0].Value ?? ""), System.Globalization.NumberStyles.Integer, inv, out index) ||
                            index < 1 || name == "" || !TryParseUserMo(System.Convert.ToString(row.Cells[2].Value ?? ""), out mo))
                        {
                            KcsMessage.Show(f, "Dữ liệu tùy chỉnh không hợp lệ.");
                            return;
                        }
                        rows.Add(new UserRow { Index = index, Name = name, Mo = mo });
                    }
                    var lines = new System.Collections.Generic.List<string>();
                    for (int i = 0; i < rows.Count; i++)
                        lines.Add(rows[i].Index.ToString(inv) + "$" + rows[i].Name + "$" + rows[i].Mo.ToString("0.00", inv));
                    var path = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Assets", "user_define.txt");
                    try
                    {
                        System.IO.File.WriteAllLines(path, lines, new System.Text.UTF8Encoding(true));
                        userDefine = rows;
                        saved = true;
                    }
                    catch (System.Exception ex)
                    {
                        KcsMessage.Show(f, ex.Message);
                        return;
                    }
                    f.DialogResult = DialogResult.OK;
                };

                f.Controls.Add(grid);
                f.Controls.Add(btnAdd);
                f.Controls.Add(btnEdit);
                f.Controls.Add(btnDel);
                f.Controls.Add(btnOk);
                f.Controls.Add(btnCancel);
                f.AcceptButton = btnOk;
                f.CancelButton = btnCancel;
                f.ShowDialog(this);
                if (saved && customMode && currentTypeId == 91)
                    ShowCustom(selectedName, selectedIndex);
            }
        }

        // Icon positions in the original frmType (client 347x348, icons 52x52), captured from KCS STK.exe in Windows Sandbox.
        // Icon number NN = Assets\Images\KCS_STK.g.resources__resources_tNN_*.png (pixel-identical to picType NN).
        private static readonly int[][] PickerLayout =
        {
            new[] { 1, 2, 3 }, new[] { 2, 60, 3 }, new[] { 3, 118, 3 }, new[] { 4, 176, 3 }, new[] { 5, 234, 3 }, new[] { 6, 292, 3 },
            new[] { 7, 2, 61 }, new[] { 8, 60, 61 }, new[] { 9, 118, 61 }, new[] { 10, 176, 61 },
            new[] { 11, 2, 119 },
            new[] { 12, 2, 177 }, new[] { 98, 60, 177 },
            new[] { 13, 2, 235 },
            new[] { 99, 2, 293 }, new[] { 91, 60, 293 },
        };

        private static readonly System.Collections.Generic.Dictionary<int, string> PickerResourceNames =
            new System.Collections.Generic.Dictionary<int, string>
            {
                [1] = "T01_GOC_DEU_CANH",
                [2] = "T02_GOC_KHONG_DEU_CANH",
                [3] = "T03_THEP_I",
                [4] = "T04_THEP_H",
                [5] = "T05_THEP_C",
                [6] = "T06_THEP_C_CANH_SONG_CONG",
                [7] = "T07_THEP_HOP",
                [8] = "T08_XA_GO_C",
                [9] = "T09_XA_GO_Z",
                [10] = "T10_THEP_ONG",
                [11] = "T11_THEP_TO_HOP",
                [12] = "T12_THEP_BAN",
                [13] = "T13_BU_LONG",
                [91] = "T91_USER_DEFINE2",
                [98] = "T98_ST",
                [99] = "T99_USER_DEFINE",
            };

        private static readonly string[] SectionFiles =
        {
            null,
            "KCS_STK.g.resources__resources_t01_goc_deu_canh.png",
            "KCS_STK.g.resources__resources_t02_goc_khong_deu_canh.png",
            "KCS_STK.g.resources__resources_t03_thep_i.png",
            "KCS_STK.g.resources__resources_t04_thep_h.png",
            "KCS_STK.g.resources__resources_t05_thep_c.png",
            "KCS_STK.g.resources__resources_t06_thep_c_canh_song_cong.png",
            "KCS_STK.g.resources__resources_t07_thep_hop.png",
            "KCS_STK.g.resources__resources_t08_xa_go_c.png",
            "KCS_STK.g.resources__resources_t09_xa_go_z.png",
            "KCS_STK.g.resources__resources_t10_thep_ong.png"
        };

        private static System.Drawing.Image LoadPickerImage(int num)
        {
            var dir = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Assets", "Images");
            var files = System.IO.Directory.GetFiles(dir, "KCS_STK.g.resources__resources_t" + num.ToString("00") + "_*.png");
            if (files.Length == 0) return null;
            using (var fs = new System.IO.FileStream(files[0], System.IO.FileMode.Open, System.IO.FileAccess.Read))
            using (var img = System.Drawing.Image.FromStream(fs))
            {
                return new System.Drawing.Bitmap(img);
            }
        }

        private void UpdateTypeCard(int typeCode)
        {
            selectedTypeCode = typeCode;
            lblTypeCode.Text = "Mã loại: " + typeCode.ToString(System.Globalization.CultureInfo.InvariantCulture);
            lblTypeName.Text = PickerResourceNames.TryGetValue(typeCode, out var name) ? name : "Chưa có resource";

            var img = LoadPickerImage(typeCode);
            if (img != null)
            {
                var old = picType.Image;
                picType.Image = img;
                if (old != null) old.Dispose();
            }
        }

        private void ApplyTypeSelection(int typeCode)
        {
            if (typeCode >= 1 && typeCode <= 10) ShowSection(typeCode);
            else
            {
                UpdateTypeCard(typeCode);
                if (typeCode == 12) ShowPlate();
                else if (typeCode == 98) ShowArea();
                else if (typeCode == 13) ShowBolt();
                else if (typeCode == 99) ShowType99();
                else if (typeCode == 91) ShowCustom();
                else
                {
                    RestoreSteelRows();
                    ShowSizeRows(typeCode == 11 ? 4 : 0);
                }
            }
        }

        private void RestoreSteelRows()
        {
            customMode = false;
            Label16.Visible = txtSH.Visible = true;
            lblSL.Visible = txtSL.Visible = true;
            lblMo.Visible = txtMo.Visible = true;
            lblL.Visible = txtL.Visible = true;
            cboType.Visible = true;
            butGetMaxLabel.Visible = butAdd.Visible = true;
            txtMo.Enabled = false;
            cboType.Items.Clear();
            foreach (var row in steel) cboType.Items.Add(Designation(row));
        }

        private void ShowSection(int typeId)
        {
            if (typeId < 1 || typeId >= SectionFiles.Length)
            {
                UpdateTypeCard(typeId);
                return;
            }
            currentTypeId = typeId;
            customMode = false;
            RestoreSteelRows();
            // Evidence from the recovered frmMain type-switch path: standard
            // catalog sections (type 1..10) use the designation and mo fields;
            // S1..S4 are not shown on the original read-mode panel.
            ShowSizeRows(0);
            txtMo.Enabled = false;
            int firstIndex = -1;
            for (int i = 0; i < steel.Count; i++)
            {
                if (steel[i].TypeId == typeId)
                {
                    firstIndex = i;
                    txtMo.Text = steel[i].Mo.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
                    break;
                }
            }
            if (firstIndex >= 0) cboType.SelectedIndex = firstIndex;
            UpdateTypeCard(typeId);
            var path = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Assets", "Images", SectionFiles[typeId]);
            if (System.IO.File.Exists(path))
            {
                using (var fs = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                using (var img = System.Drawing.Image.FromStream(fs))
                {
                    var old = picType.Image;
                    picType.Image = new System.Drawing.Bitmap(img);
                    if (old != null) old.Dispose();
                }
            }
        }

        private void ShowPlate()
        {
            currentTypeId = 12;
            customMode = false;
            RestoreSteelRows();
            // Original frmMain type switch kpVrhWvRH8 enables only txtL1 for T12.
            ShowSizeRows(1);
            UpdateTypeCard(12);
        }

        private void ShowArea()
        {
            currentTypeId = 98;
            customMode = false;
            RestoreSteelRows();
            // Original frmMain type switch kpVrhWvRH8 enables only txtL1 for T98.
            ShowSizeRows(1);
            UpdateTypeCard(98);
        }

        private void ShowBolt()
        {
            currentTypeId = 13;
            customMode = false;
            RestoreSteelRows();
            // Original frmMain type switch kpVrhWvRH8 enables only txtL1 for T13.
            ShowSizeRows(1);
            UpdateTypeCard(13);
        }

        // Type 99 is a catalog-driven geometric section profile in the original.
        // Do not reuse the Type 91 custom mass list when its catalog is unavailable.
        private void ShowType99()
        {
            currentTypeId = 99;
            customMode = false;
            RestoreSteelRows();
            HideSizeRows();
            txtSH.Text = "";
            txtMo.Text = "";
            txtMo.Enabled = false;
            UpdateTypeCard(99);
            // The shipped steel.mdb/steel.txt contain no verified Type 99 catalog.
            // Keeping the selector empty is safer than presenting Type 91 rows as Type 99.
            cboType.Items.Clear();
        }

        private void ShowCustom(string selectedName = null, int selectedIndex = -1, bool selectFirstWhenMissing = true)
        {
            currentTypeId = 91;
            RestoreSteelRows();
            customMode = true;
            HideSizeRows();
            txtMo.Enabled = false;
            UpdateTypeCard(91);
            if (userDefine == null) LoadUserDefine();
            cboType.Items.Clear();
            foreach (var r in userDefine) cboType.Items.Add(r.Name);
            int preferred = -1;
            if (!string.IsNullOrWhiteSpace(selectedName))
            {
                for (int i = 0; i < userDefine.Count; i++)
                {
                    if (string.Equals(userDefine[i].Name, selectedName.Trim(), System.StringComparison.Ordinal))
                    {
                        preferred = i;
                        break;
                    }
                }
            }
            if (preferred < 0 && selectedIndex >= 0 && selectedIndex < cboType.Items.Count)
                preferred = selectedIndex;
            if (preferred < 0 && selectFirstWhenMissing && cboType.Items.Count > 0) preferred = 0;
            cboType.SelectedIndex = preferred;
        }

        private void OnCustomSelect(object sender, System.EventArgs e)
        {
            if (customMode)
            {
                if (cboType.SelectedIndex < 0 || userDefine == null || cboType.SelectedIndex >= userDefine.Count) return;
                var row = userDefine[cboType.SelectedIndex];
                txtMo.Text = row.Mo.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
                return;
            }

            if (cboType.SelectedIndex < 0 || cboType.SelectedIndex >= steel.Count) return;
            var section = steel[cboType.SelectedIndex];
            currentTypeId = section.TypeId;
            UpdateTypeCard(currentTypeId);
            if (currentTypeId >= 1 && currentTypeId <= 10)
            {
                ShowSizeRows(0);
                txtMo.Enabled = false;
                txtMo.Text = section.Mo.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture);
            }
            else
            {
                ShowSizeRows(currentTypeId == 11 ? 4 : 0);
            }
        }

        private void ShowTypePicker()
        {
            using (var f = new Form())
            {
                f.Font = new Font("Microsoft Sans Serif", 9F);
                f.Text = "Chon loai thep";
                f.FormBorderStyle = FormBorderStyle.FixedSingle;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.ShowIcon = false;
                f.StartPosition = FormStartPosition.CenterParent;
                f.ClientSize = new Size(347, 348);
                int picked = 0;
                foreach (var p in PickerLayout)
                {
                    int num = p[0];
                    var pb = new PictureBox
                    {
                        Name = "picType" + num.ToString("00"),
                        Location = new Point(p[1], p[2]),
                        Size = new Size(52, 52),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        BorderStyle = BorderStyle.Fixed3D,
                        Image = LoadPickerImage(num),
                        Cursor = Cursors.Hand,
                        TabStop = false,
                    };
                    pb.Click += (s, e) => { picked = num; f.DialogResult = DialogResult.OK; };
                    f.Controls.Add(pb);
                }
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    if (PickerResourceNames.ContainsKey(picked)) ApplyTypeSelection(picked);
                }
            }
        }

        // "L-40x3", "H-100x100x6x8": prefix + non-zero sizes joined by 'x'.
        private static string Designation(SteelRow r)
        {
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            int n = 0;
            for (int i = 0; i < 4; i++) if (r.Sizes[i] != 0) n = i + 1;
            var parts = new System.Collections.Generic.List<string>();
            for (int i = 0; i < n; i++) parts.Add(r.Sizes[i].ToString("0.###", inv));
            return (Prefix.TryGetValue(r.TypeId, out var prefix) ? prefix : "") + "-" + string.Join("x", parts);
        }

        // Custom section list: Assets\user_define.txt, one row per line: index$designation$mo (e.g. 3$D20$2.47).
        private sealed class UserRow { public int Index; public string Name; public double Mo; }
        private System.Collections.Generic.List<UserRow> userDefine;

        private static bool TryParseUserMo(string text, out double mo)
        {
            var styles = System.Globalization.NumberStyles.Float;
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            if (!double.TryParse(text, styles, inv, out mo))
                double.TryParse(text, styles, System.Globalization.CultureInfo.CurrentCulture, out mo);
            return !double.IsNaN(mo) && !double.IsInfinity(mo);
        }

        private void LoadUserDefine()
        {
            userDefine = new System.Collections.Generic.List<UserRow>();
            var path = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Assets", "user_define.txt");
            if (!System.IO.File.Exists(path)) return;
            foreach (var line in System.IO.File.ReadAllLines(path, System.Text.Encoding.UTF8))
            {
                var f = line.Trim().Split('$');
                if (f.Length < 3) continue;
                int index;
                double mo;
                var name = f[1].Trim();
                if (!int.TryParse(f[0], System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out index) ||
                    index < 1 || name == "" || !TryParseUserMo(f[2], out mo)) continue;
                userDefine.Add(new UserRow { Index = index, Name = name, Mo = mo });
            }
        }

    }
}
