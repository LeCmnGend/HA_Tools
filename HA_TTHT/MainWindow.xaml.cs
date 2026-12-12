using System.Diagnostics;
using System.IO;
using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Data;
using System.Runtime.InteropServices;
using Path = System.IO.Path;
using MessageBox = HA_TTHT.TmtMessageBox;

namespace HA_TTHT;

public partial class MainWindow : Window
{
    private string AssetsRoot => Path.Combine(AppContext.BaseDirectory, "Assets");
    private const string LegacySharedConfigRoot = @"C:\HA_TOOL\HA_CONFIG";
    // Keep the established C: location when deployed there, but remain portable on another machine.
    private string SharedConfigRoot => Directory.Exists(LegacySharedConfigRoot)
        ? LegacySharedConfigRoot
        : Path.Combine(AppContext.BaseDirectory, "HA_CONFIG");
    private string ConfigPath => Path.Combine(SharedConfigRoot, "TMT2023_Config.txt");
    private readonly List<ProvinceOption> _provinces = [];
    private readonly List<DistrictOption> _districts = [];
    private readonly List<MaterialOption> _materialCatalog = [];
    private readonly List<MaterialOption> _defaultMaterialCatalog = [];
    private readonly List<MaterialOption> _customMaterialCatalog = [];
    private readonly List<LiveLoadRow> _liveLoadCatalog = [];
    private readonly List<LiveLoadRow> _defaultLiveLoadCatalog = [];
    private readonly List<LiveLoadRow> _customLiveLoadCatalog = [];
    private readonly ObservableCollection<SlabRow> _slabRows = [];
    private readonly ObservableCollection<WallRow> _wallRows = [];
    private readonly ObservableCollection<StoryRow> _storyRows = [];
    private readonly ObservableCollection<LiveLoadRow> _liveLoadRows = [];
    private readonly ObservableCollection<ConvertedLoadRow> _convertedLoadRows = [];
    private static readonly ExportDialogState _exportDialogState = new();
    private JsonObject? _projectData;
    private string? _projectPath;
    private bool _isLoadingProject;
    private bool _areaSelectionChanged;
    private bool _isDirty;
    private bool _skipClosingPrompt;

    public MainWindow()
    {
        _isLoadingProject = true;
        InitializeComponent();
        LoadLocationData();
        LoadMaterialCatalog();
        LoadLiveLoadCatalog();
        BindDataSources();
        LoadStartupConfig();
        _isLoadingProject = false;
    }

    private void LoadLocationData()
    {
        var path = Path.Combine(AssetsRoot, "QC022022 Default.txt");
        if (!File.Exists(path))
        {
            // Evidence rule: no QC source means no location rows; do not fabricate a city or district.
        }
        else
        {
            var table = string.Empty;
            foreach (var rawLine in File.ReadLines(path))
            {
                // The shipped QC table starts with a UTF-8 BOM before its first TABLE marker.
                // Remove it so the province table is parsed instead of silently skipped.
                var line = rawLine.Trim().TrimStart('\uFEFF');
                if (line.Length == 0)
                {
                    continue;
                }

                if (line.StartsWith("TABLE*", StringComparison.OrdinalIgnoreCase))
                {
                    table = line;
                    continue;
                }

                var fields = line.Split('$');
                if (table.Equals("TABLE*Tinh thanh", StringComparison.OrdinalIgnoreCase) &&
                    fields.Length >= 2 && int.TryParse(fields[0], out var provinceId))
                {
                    _provinces.Add(new ProvinceOption(provinceId, fields[1]));
                }
                 else if (table.Equals("TABLE*Quan huyen", StringComparison.OrdinalIgnoreCase) &&
                         fields.Length >= 6 &&
                         int.TryParse(fields[0], out var districtId) &&
                         int.TryParse(fields[5], out var districtProvinceId))
                {
                    var wind = GetWindDefaults(fields[4], districtId);
                    var windPressure = fields.Length > 6 && TryParseCatalogNumber(fields[6], out _) ? fields[6] : wind.Pressure;
                    var windVelocity = fields.Length > 7 && TryParseCatalogNumber(fields[7], out _) ? fields[7] : wind.Velocity;
                    var explicitVelocity = fields.Length > 7 && TryParseCatalogNumber(fields[7], out _);
                    _districts.Add(new DistrictOption(districtId, districtProvinceId, fields[1], fields[2], fields[4], fields[3], windPressure, windVelocity, explicitVelocity));
                }
            }
        }

        ProvinceComboBox.ItemsSource = _provinces;
        if (_provinces.Count > 0)
        {
            ProvinceComboBox.SelectedIndex = 0;
        }
    }

    private void LoadMaterialCatalog()
    {
        _materialCatalog.Clear();
        _defaultMaterialCatalog.Clear();
        _customMaterialCatalog.Clear();
        var defaultPath = Path.Combine(AssetsRoot, "Material Default.txt");
        if (File.Exists(defaultPath))
            ReadMaterialCatalogFile(defaultPath, _defaultMaterialCatalog, legacyDefault: false);
        else
            ReadMaterialCatalogFile(Path.Combine(AssetsRoot, "Material Default.mat"), _defaultMaterialCatalog, legacyDefault: true);
        _defaultMaterialCatalog.Sort((a, b) => StringComparer.CurrentCulture.Compare(a.Name, b.Name));
        var customPath = Path.Combine(AssetsRoot, "Material Custom.txt");
        var legacyPath = Path.Combine(AssetsRoot, "Material Custom.mat");
        if (File.Exists(customPath))
            ReadMaterialCatalogFile(customPath, _customMaterialCatalog, legacyDefault: false);
        else if (File.Exists(legacyPath) && new FileInfo(legacyPath).Length > 0)
            ReadMaterialCatalogFile(legacyPath, _customMaterialCatalog, legacyDefault: true);
        _materialCatalog.AddRange(_defaultMaterialCatalog);
        _materialCatalog.AddRange(_customMaterialCatalog.Where(custom =>
            !_defaultMaterialCatalog.Any(original => SameMaterial(original, custom))));
        _materialCatalog.Sort((a, b) => StringComparer.CurrentCulture.Compare(a.Name, b.Name));
    }

    private static void ReadMaterialCatalogFile(string path, List<MaterialOption> target, bool legacyDefault)
    {
        if (!File.Exists(path)) return;
        foreach (var rawLine in File.ReadLines(path))
        {
            var fields = rawLine.TrimStart('\uFEFF').Split('$');
            if (fields.Length != 5 || !int.TryParse(fields[0], out var id) ||
                string.IsNullOrWhiteSpace(fields[1]) || !TryParseCatalogNumber(fields[2], out var weight) ||
                !TryParseCatalogNumber(fields[4], out var reliability))
            {
                continue;
            }

            var code = fields[3];
            if (legacyDefault ? code is not ("0" or "1") : code is not ("1" or "2")) continue;
            var unit = legacyDefault ? (code == "0" ? "kN/m³" : "kN/m²") : (code == "1" ? "kN/m³" : "kN/m²");
            // Evidence: ValidateCatalogFile requires a real material ID and name;
            // never synthesize identity for malformed catalog rows.
            target.Add(new MaterialOption(id, fields[1], weight, unit == "kN/m³" ? "1" : "2", unit, reliability));
        }
    }

    private void LoadLiveLoadCatalog()
    {
        _liveLoadCatalog.Clear();
        _defaultLiveLoadCatalog.Clear();
        _customLiveLoadCatalog.Clear();
        ReadLiveLoadCatalogFile(Path.Combine(AssetsRoot, "Live Load Default.lld"), _defaultLiveLoadCatalog);
        ReadLiveLoadCatalogFile(Path.Combine(AssetsRoot, "Live Load Custom.lld"), _customLiveLoadCatalog);
        _liveLoadCatalog.AddRange(_defaultLiveLoadCatalog);
        _liveLoadCatalog.AddRange(_customLiveLoadCatalog.Where(custom => !_defaultLiveLoadCatalog.Any(original => SameLiveLoad(original, custom))));
    }

    private static bool SameLiveLoad(LiveLoadRow a, LiveLoadRow b) =>
        a.ID == b.ID && a.KyHieuKhuVuc == b.KyHieuKhuVuc && a.TenKhuVuc == b.TenKhuVuc && a.PhanLoai == b.PhanLoai &&
        a.TaiPhanBoTieuChuan.Equals(b.TaiPhanBoTieuChuan) && a.HSDoTinCay.Equals(b.HSDoTinCay) &&
        a.PhanDaiHan.Equals(b.PhanDaiHan) && a.TaiPhanBoTinhToan.Equals(b.TaiPhanBoTinhToan);

    private static bool SameMaterial(MaterialOption a, MaterialOption b) =>
        a.Name == b.Name && a.Weight.Equals(b.Weight) && a.UnitCode == b.UnitCode && a.Reliability.Equals(b.Reliability);

    private static void ReadLiveLoadCatalogFile(string path, List<LiveLoadRow> target)
    {
        if (!File.Exists(path)) return;
        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.TrimStart('\uFEFF');
            var fields = line.Split('$');
            // TMT's .lld records are exactly eight positional fields. Keep empty
            // text fields (for example an empty code) but never silently discard
            // extra or truncated fields.
            if (fields.Length != 8 || !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) ||
                !TryParseCatalogNumber(fields[4], out var standard) || !TryParseCatalogNumber(fields[5], out var reliability) ||
                !TryParseCatalogNumber(fields[6], out var longTerm) || !TryParseCatalogNumber(fields[7], out var calculated)) continue;
            target.Add(new LiveLoadRow(new JsonObject { ["ID"] = id, ["KyHieuKhuVuc"] = fields[1], ["TenKhuVuc"] = fields[2], ["PhanLoai"] = fields[3], ["TaiPhanBoTieuChuan"] = standard, ["HSDoTinCay"] = reliability, ["PhanDaiHan"] = longTerm, ["TaiPhanBoTinhToan"] = calculated }));
        }
    }

    private void LoadStartupConfig()
    {
        if (!File.Exists(ConfigPath))
        {
            return;
        }

        try
        {
            var data = JsonNode.Parse(File.ReadAllText(ConfigPath)) as JsonObject;
            if (data is null || !data.ContainsKey("TinhId"))
            {
                return;
            }

            _projectData = data;
            LoadProjectIntoForm(data);
            SetProjectModified(false);
            SetStatus("Đã đọc cấu hình dự án gần nhất.");
        }
        catch (Exception ex) when (ex is IOException or JsonException or InvalidDataException)
        {
            SetStatus("Không đọc được cấu hình tạm; dùng dữ liệu mặc định.");
        }
    }

    // Evidence: TMT returns 55 for ListIDQuanHuyenV55 and 56 otherwise.
    // QC022022 Default.txt maps all 17 IDs in that list to wind zone IV.
    private static readonly HashSet<int> WindZoneIvVelocity55Districts =
        [57, 58, 59, 61, 62, 63, 64, 65, 67, 68, 69, 70, 71, 314, 316, 319, 324];

    private static (string Pressure, string Velocity) GetWindDefaults(string zone, int? districtId = null) =>
        zone switch
        {
            // Values follow the source application's QC 02:2022/TCVN 2737 lookup.
            "I" => ("65", "36"),
            "II" => ("95", "44"),
            "III" => ("125", "50"),
            "IV" => ("155", districtId is null ? "—" : WindZoneIvVelocity55Districts.Contains(districtId.Value) ? "55" : "56"),
            "V" => ("185", "61"),
            _ => ("—", "—")
        };

    private void BindDataSources()
    {
        SlabListBox.ItemsSource = _slabRows;
        WallListBox.ItemsSource = _wallRows;
        HeightGrid.ItemsSource = _storyRows;
        TemporaryLoadsGrid.ItemsSource = _liveLoadRows;
        ConvertedLoadsGrid.ItemsSource = _convertedLoadRows;
    }

    private void SetStatus(string message) => StatusText.Text = message;

    private void SlabAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string action)
        {
            return;
        }

        var selectedIndex = SlabListBox.SelectedIndex;
        var selected = SlabListBox.SelectedItem as SlabRow;
        switch (action)
        {
            case "Add":
            {
                var data = new JsonObject
                {
                    ["Name"] = "",
                    ["ListVatLieuCauTao"] = new JsonArray()
                };
                if (!ShowConstructionEditor("", data, isWall: false)) return;
                _slabRows.Add(new SlabRow(data));
                SlabListBox.SelectedIndex = _slabRows.Count - 1;
                MarkProjectModified();
                SetStatus($"Đã thêm sàn: {ReadString(data, "Name")}");
                break;
            }
            case "Copy":
                if (selected is not null)
                {
                    var copy = new SlabRow((JsonObject)selected.Data.DeepClone());
                    if (!ShowConstructionEditor(copy.Name, copy.Data, isWall: false)) return;
                    _slabRows.Insert(selectedIndex + 1, copy);
                    SlabListBox.SelectedIndex = selectedIndex + 1;
                    MarkProjectModified();
                    SetStatus($"Đã copy sàn: {selected.Name}");
                }
                break;
            case "Edit":
                if (selected is not null)
                {
                    if (!ShowConstructionEditor(selected.Name, selected.Data, isWall: false)) return;
                    selected.Refresh();
                    SlabListBox.SelectedIndex = selectedIndex;
                    MarkProjectModified();
                    SetStatus($"Đã sửa sàn: {ReadString(selected.Data, "Name")}");
                }
                break;
            case "Delete":
                if (selected is not null)
                {
                    _slabRows.RemoveAt(selectedIndex);
                    MarkProjectModified();
                    SetStatus($"Đã xóa sàn: {selected.Name}");
                }
                break;
            case "Up":
                MoveSlab(selectedIndex, selectedIndex - 1);
                break;
            case "Down":
                MoveSlab(selectedIndex, selectedIndex + 1);
                break;
        }
    }

    private void SlabListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(SlabListBox, source) is ListBoxItem &&
            SlabListBox.SelectedItem is SlabRow selected)
        {
            var index = SlabListBox.SelectedIndex;
            if (ShowConstructionEditor(selected.Name, selected.Data, isWall: false))
            {
                selected.Refresh();
                SlabListBox.SelectedIndex = index;
            }
            e.Handled = true;
        }
    }

    private void WallAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string action)
        {
            return;
        }

        var selectedIndex = WallListBox.SelectedIndex;
        var selected = WallListBox.SelectedItem as WallRow;
        switch (action)
        {
            case "Add":
            {
                var data = new JsonObject
                {
                    ["Name"] = "",
                    ["ListVatLieuCauTao"] = new JsonArray()
                };
                if (!ShowConstructionEditor("", data, isWall: true)) return;
                _wallRows.Add(new WallRow(data));
                WallListBox.SelectedIndex = _wallRows.Count - 1;
                MarkProjectModified();
                SetStatus($"Đã thêm tường: {ReadString(data, "Name")}");
                break;
            }
            case "Copy":
                if (selected is not null)
                {
                    var copy = new WallRow((JsonObject)selected.Data.DeepClone());
                    if (!ShowConstructionEditor(copy.Name, copy.Data, isWall: true)) return;
                    _wallRows.Insert(selectedIndex + 1, copy);
                    WallListBox.SelectedIndex = selectedIndex + 1;
                    MarkProjectModified();
                    SetStatus($"Đã copy tường: {selected.Name}");
                }
                break;
            case "Edit":
                if (selected is not null)
                {
                    if (!ShowConstructionEditor(selected.Name, selected.Data, isWall: true)) return;
                    selected.Refresh();
                    WallListBox.SelectedIndex = selectedIndex;
                    MarkProjectModified();
                    SetStatus($"Đã sửa tường: {ReadString(selected.Data, "Name")}");
                }
                break;
            case "Delete":
                if (selected is not null)
                {
                    _wallRows.RemoveAt(selectedIndex);
                    MarkProjectModified();
                    SetStatus($"Đã xóa tường: {selected.Name}");
                }
                break;
            case "Up":
                MoveWall(selectedIndex, selectedIndex - 1);
                break;
            case "Down":
                MoveWall(selectedIndex, selectedIndex + 1);
                break;
        }
    }

    private void WallListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(WallListBox, source) is ListBoxItem &&
            WallListBox.SelectedItem is WallRow selected)
        {
            var index = WallListBox.SelectedIndex;
            if (ShowConstructionEditor(selected.Name, selected.Data, isWall: true))
            {
                selected.Refresh();
                WallListBox.SelectedIndex = index;
            }
            e.Handled = true;
        }
    }

    private string? PromptForListName(string title, string fieldLabel, string initialValue)
    {
        var input = new TextBox { Text = initialValue, Margin = new Thickness(0, 8, 0, 14), MinWidth = 300 };
        var save = new Button { Content = "Lưu", IsDefault = true, MinWidth = 76, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "Hủy", IsCancel = true, MinWidth = 76 };
        var dialog = new Window
        {
            Title = title,
            Owner = this,
            Width = 380,
            Height = 155,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false
        };
        save.Click += (_, _) => dialog.DialogResult = true;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        buttons.Children.Add(save);
        buttons.Children.Add(cancel);
        var content = new StackPanel { Margin = new Thickness(14) };
        content.Children.Add(new TextBlock { Text = fieldLabel });
        content.Children.Add(input);
        content.Children.Add(buttons);
        dialog.Content = content;
        input.SelectAll();
        input.Focus();

        return dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(input.Text)
            ? input.Text.Trim()
            : null;
    }

    private void ShowSlabDetails(SlabRow slab)
    {
        ShowConstructionDetails(slab.Name, slab.Data, isWall: false);
    }

    private void ShowConstructionDetails(string itemName, JsonObject data, bool isWall)
    {
        ShowConstructionEditor(itemName, data, isWall);
    }

    private bool ShowConstructionEditor(string itemName, JsonObject data, bool isWall)
    {
        var materials = data["ListVatLieuCauTao"] as JsonArray ?? new JsonArray();
        var rows = new ObservableCollection<MaterialLayerRow>(
            materials.OfType<JsonObject>().Select(node => new MaterialLayerRow(node)));
        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            CanUserAddRows = false,
            IsReadOnly = true,
            SelectionUnit = DataGridSelectionUnit.FullRow,
            Margin = new Thickness(5),
            Background = new SolidColorBrush(Color.FromRgb(238, 238, 238)),
            BorderThickness = new Thickness(0),
            GridLinesVisibility = DataGridGridLinesVisibility.None,
            RowHeaderWidth = 60,
            HeadersVisibility = DataGridHeadersVisibility.All,
            RowHeight = 26,
            ColumnHeaderHeight = 36,
            AlternationCount = 2,
            ItemsSource = rows
        };
        ApplyDialogGridStyle(grid);
        grid.Columns.Add(new DataGridTextColumn { Header = "Loại vật liệu", Binding = new Binding(nameof(MaterialLayerRow.Name)), Width = isWall ? new DataGridLength(200) : new DataGridLength(200, DataGridLengthUnitType.Star) });
        grid.Columns.Add(new DataGridTextColumn { Header = "Trọng lượng đơn vị", Binding = new Binding(nameof(MaterialLayerRow.Weight)), Width = isWall ? new DataGridLength(120) : new DataGridLength(120, DataGridLengthUnitType.Star) });
        grid.Columns.Add(new DataGridTextColumn { Header = "Chiều dày (mm)", Binding = new Binding(nameof(MaterialLayerRow.Thickness)), Width = isWall ? new DataGridLength(100) : new DataGridLength(100, DataGridLengthUnitType.Star) });
        grid.Columns.Add(new DataGridTextColumn { Header = "Hệ số độ tin cậy", Binding = new Binding(nameof(MaterialLayerRow.Reliability)) { StringFormat = "{0:N2}" }, Width = isWall ? new DataGridLength(110) : new DataGridLength(110, DataGridLengthUnitType.Star) });
        if (!isWall)
        {
            grid.Columns.Add(new DataGridTextColumn { Header = "Tải tiêu chuẩn (kN/m²)", Binding = new Binding(nameof(MaterialLayerRow.StandardLoad)) { StringFormat = "{0:N2}" }, Width = new DataGridLength(140, DataGridLengthUnitType.Star) });
            grid.Columns.Add(new DataGridTextColumn { Header = "Tải tính toán (kN/m²)", Binding = new Binding(nameof(MaterialLayerRow.CalculatedLoad)) { StringFormat = "{0:N2}" }, Width = new DataGridLength(130, DataGridLengthUnitType.Star) });
            ScrollViewer.SetHorizontalScrollBarVisibility(grid, ScrollBarVisibility.Disabled);
        }

        Button ConstructionIcon(string file, string tooltip, double leftMargin) => new()
        {
            Width = 25,
            Height = 25,
            Margin = new Thickness(leftMargin, 0, 0, 0),
            ToolTip = tooltip,
            BorderThickness = new Thickness(0),
            Background = new ImageBrush(new System.Windows.Media.Imaging.BitmapImage(new Uri(Path.Combine(AssetsRoot, "icons", file), UriKind.Absolute)))
        };
        var add = ConstructionIcon("add-48.png", "Thêm", 10);
        var edit = ConstructionIcon("edit-96.png", "Chỉnh sửa", 10);
        var remove = ConstructionIcon("cancel-48.png", "Xóa", 6);
        var up = ConstructionIcon("scroll-up-48.png", "Di chuyển lên", 6);
        var down = ConstructionIcon("scroll-down-48.png", "Di chuyển xuống", 6);
        var save = new Button { Content = "OK", IsDefault = true, Margin = new Thickness(10), Style = (Style)Application.Current.FindResource("TmtConstructionButton"), Background = new SolidColorBrush(Color.FromRgb(50, 108, 243)), Foreground = Brushes.White };
        var cancel = new Button { Content = "Thoát", IsCancel = true, Margin = new Thickness(10), Style = (Style)Application.Current.FindResource("TmtConstructionButton") };
        var dialog = new Window
        {
            Title = "Hiệu chỉnh cấu tạo sàn",
            Owner = this,
            Width = isWall ? 630 : 900,
            Height = 400,
            Background = Brushes.White,
            Foreground = new SolidColorBrush(Color.FromRgb(0x22, 0x22, 0x22)),
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = false
        };
        dialog.Resources.MergedDictionaries.Add(new HandyControl.Themes.ThemeResources());
        dialog.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/HandyControl;component/Themes/Theme.xaml", UriKind.Absolute)
        });
        grid.ClearValue(Control.BackgroundProperty);
        grid.ClearValue(Control.BorderThicknessProperty);
        grid.ClearValue(DataGrid.RowHeightProperty);
        grid.ClearValue(DataGrid.ColumnHeaderHeightProperty);
        grid.ClearValue(DataGrid.GridLinesVisibilityProperty);
        grid.ClearValue(DataGrid.AlternationCountProperty);
        ApplyLightDialogTheme(dialog);
        grid.Style = (Style)dialog.FindResource("DataGrid.Small");
        HandyControl.Controls.DataGridAttach.SetShowRowNumber(grid, true);
        save.ClearValue(FrameworkElement.HeightProperty);
        save.ClearValue(Control.PaddingProperty);
        save.ClearValue(Control.BackgroundProperty);
        save.ClearValue(Control.ForegroundProperty);
        save.Style = (Style)dialog.FindResource("ButtonPrimary");
        cancel.ClearValue(FrameworkElement.HeightProperty);
        cancel.ClearValue(Control.PaddingProperty);
        cancel.ClearValue(Control.BackgroundProperty);
        cancel.Style = (Style)dialog.FindResource(typeof(Button));
        cancel.BorderBrush = new SolidColorBrush(Color.FromRgb(0x32, 0x6C, 0xF3));

        add.Click += (_, _) =>
        {
            if (PromptConstructionLayer(dialog, isWall) is { } layer)
            {
                rows.Add(new MaterialLayerRow(layer));
                grid.SelectedIndex = rows.Count - 1;
            }
        };
        void EditSelectedLayer()
        {
            if (grid.SelectedItem is MaterialLayerRow row && PromptConstructionLayer(dialog, isWall, row) is { } edited)
            {
                var index = grid.SelectedIndex;
                rows[index] = new MaterialLayerRow(edited);
                grid.SelectedIndex = index;
            }
        }
        edit.Click += (_, _) => EditSelectedLayer();
        // Evidence: TMT 2023 slab/wall handlers delegate to the edit route,
        // return when no material is selected, and open CurrentFunction = 1.
        grid.MouseDoubleClick += (_, e) =>
        {
            if (e.OriginalSource is DependencyObject source &&
                ItemsControl.ContainerFromElement(grid, source) is DataGridRow)
            {
                EditSelectedLayer();
                e.Handled = true;
            }
        };
        remove.Click += (_, _) =>
        {
            if (grid.SelectedIndex >= 0 && grid.SelectedIndex < rows.Count)
            {
                rows.RemoveAt(grid.SelectedIndex);
            }
        };
        up.Click += (_, _) => MoveMaterialRow(rows, grid, -1);
        down.Click += (_, _) => MoveMaterialRow(rows, grid, 1);
        var nameInput = new TextBox { Text = itemName, Width = 300, Height = 28, Margin = new Thickness(20, 2, 2, 2), VerticalContentAlignment = VerticalAlignment.Center, BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)) };
        save.Click += (_, _) =>
        {
            var editedName = nameInput.Text.Trim();
            if (editedName.Length == 0)
            {
                MessageBox.Show(dialog, isWall ? "Nhập tên loại tường." : "Nhập tên loại sàn.",
                    dialog.Title, MessageBoxButton.OK, MessageBoxImage.Warning);
                nameInput.Focus();
                return;
            }
            var saved = new JsonArray();
            foreach (var row in rows)
            {
                saved.Add(row.Data.DeepClone());
            }
            data["Name"] = editedName;
            data["ListVatLieuCauTao"] = saved;
            if (!isWall)
            {
                RefreshConvertedLoadsForSlab(itemName, editedName, data);
            }
            dialog.DialogResult = true;
        };

        var nameRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        nameRow.Children.Add(new TextBlock { Text = isWall ? "Tên loại tường" : "Tên loại sàn", Margin = new Thickness(15, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center });
        nameRow.Children.Add(nameInput);
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        toolbar.Children.Add(add);
        toolbar.Children.Add(edit);
        toolbar.Children.Add(remove);
        toolbar.Children.Add(up);
        toolbar.Children.Add(down);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        buttons.Children.Add(save);
        buttons.Children.Add(cancel);
        var content = new Grid { Margin = new Thickness(0) };
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });
        content.RowDefinitions.Add(new RowDefinition());
        if (!isWall) content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(48) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
        Grid.SetRow(nameRow, 1);
        Grid.SetRow(toolbar, 2);
        var gridFrame = new Border { Background = new SolidColorBrush(Color.FromRgb(238, 238, 238)), BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(4), Margin = new Thickness(5, 0, 5, 0), Child = grid };
        Grid.SetRow(gridFrame, 3);
        Grid.SetRow(buttons, isWall ? 4 : 5);
        content.Children.Add(nameRow);
        content.Children.Add(toolbar);
        content.Children.Add(gridFrame);
        if (!isWall)
        {
            var totalLabel = new TextBlock { Text = "Tổng tải trọng", FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
            var standardTotal = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(5, 0, 0, 0) };
            var designTotal = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(5, 0, 0, 0) };
            var totals = new Grid { Margin = new Thickness(5, 0, 5, 0) };
            totals.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
            totals.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(530, GridUnitType.Star) });
            totals.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140, GridUnitType.Star) });
            totals.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130, GridUnitType.Star) });
            Grid.SetColumnSpan(totalLabel, 2);
            Grid.SetColumn(standardTotal, 2);
            Grid.SetColumn(designTotal, 3);
            totals.Children.Add(totalLabel);
            totals.Children.Add(standardTotal);
            totals.Children.Add(designTotal);
            var totalFrame = new Border { Margin = new Thickness(5, 6, 5, 2), Background = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromRgb(220, 220, 220)), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(4), Child = totals };
            void AlignTotals()
            {
                if (grid.ActualWidth <= 0 || totalFrame.ActualWidth <= 0)
                {
                    return;
                }
                var widths = new[] { grid.RowHeaderActualWidth, grid.Columns.Take(4).Sum(column => column.ActualWidth), grid.Columns[4].ActualWidth, grid.Columns[5].ActualWidth };
                for (var i = 0; i < widths.Length; i++)
                {
                    if (widths[i] > 0 && (!totals.ColumnDefinitions[i].Width.IsAbsolute || Math.Abs(totals.ColumnDefinitions[i].Width.Value - widths[i]) > 0.1))
                        totals.ColumnDefinitions[i].Width = new GridLength(widths[i]);
                }
                // Start the totals row exactly where the DataGrid's first column starts, so each total sits under its column.
                var innerLeft = grid.TranslatePoint(new Point(grid.BorderThickness.Left + grid.Padding.Left, 0), totalFrame).X - totalFrame.BorderThickness.Left;
                totals.Margin = new Thickness(Math.Max(0, innerLeft), 0, 0, 0);
                AlignTotalText(standardTotal, 4, 2);
                AlignTotalText(designTotal, 5, 3);
            }
            // Cell text padding comes from the DataGrid style, so take the x of a real row value instead of a guessed margin.
            void AlignTotalText(TextBlock text, int columnIndex, int totalsColumn)
            {
                if (rows.Count == 0 || grid.Columns[columnIndex].GetCellContent(rows[0]) is not FrameworkElement cell)
                {
                    return;
                }
                var cellLeft = cell.TranslatePoint(new Point(0, 0), totalFrame).X;
                var columnLeft = totals.TranslatePoint(new Point(totals.ColumnDefinitions.Take(totalsColumn).Sum(column => column.ActualWidth), 0), totalFrame).X;
                var left = Math.Max(0, cellLeft - columnLeft);
                if (Math.Abs(text.Margin.Left - left) > 0.1)
                {
                    text.Margin = new Thickness(left, 0, 0, 0);
                }
            }
            grid.LayoutUpdated += (_, _) => AlignTotals();
            void RefreshTotals()
            {
                standardTotal.Text = $"{rows.Sum(row => row.StandardLoad):N2}";
                designTotal.Text = $"{rows.Sum(row => row.CalculatedLoad):N2}";
            }
            rows.CollectionChanged += (_, _) => RefreshTotals();
            RefreshTotals();
            Grid.SetRow(totalFrame, 4);
            content.Children.Add(totalFrame);
        }
        content.Children.Add(buttons);
        dialog.Content = content;

        if (dialog.ShowDialog() == true)
        {
            MarkProjectModified();
            var savedName = ReadString(data, "Name");
            SetStatus($"Đã lưu cấu tạo {savedName}.");
            return true;
        }
        return false;
    }

    private JsonObject? PromptConstructionLayer(Window owner, bool isWall, MaterialLayerRow? current = null)
    {
        var material = new ComboBox
        {
            ItemsSource = _materialCatalog,
            DisplayMemberPath = nameof(MaterialOption.Name),
            SelectedIndex = _materialCatalog.Count > 0 ? 0 : -1,
            Margin = new Thickness(2, 2, 15, 2)
        };
        if (current is not null)
        {
            var matched = _materialCatalog.FirstOrDefault(option =>
                option.Name == current.Name && option.Weight == current.Weight &&
                option.Unit == current.Unit && option.Reliability == current.Reliability);
            if (matched is null)
            {
                var unitCode = GetMaterialUnitCode(current.Unit);
                if (unitCode is not null)
                {
                    matched = new MaterialOption(0, current.Name, current.Weight, unitCode, current.Unit, current.Reliability);
                    material.ItemsSource = _materialCatalog.Concat(new[] { matched }).ToList();
                }
            }
            material.SelectedItem = matched;
        }
        var thickness = new TextBox { Text = current?.Thickness ?? "", Margin = new Thickness(2, 2, 15, 2) };
        void UpdateThicknessVisibility() => thickness.Visibility =
            material.SelectedItem is MaterialOption selected && IsAreaMaterialUnit(selected.Unit) ? Visibility.Collapsed : Visibility.Visible;
        material.SelectionChanged += (_, _) => UpdateThicknessVisibility();
        UpdateThicknessVisibility();
        var result = (JsonObject?)null;
        var dialog = new Window
        {
            Title = "Lớp cấu tạo sàn",
            Owner = owner,
            Width = 450,
            Height = 200,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = false
        };
        dialog.Resources.MergedDictionaries.Add(new HandyControl.Themes.ThemeResources());
        dialog.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/HandyControl;component/Themes/Theme.xaml", UriKind.Absolute)
        });
        ApplyLightDialogTheme(dialog);
        material.Style = (Style)dialog.FindResource("ComboBoxExtend");
        var ok = LoadCaseButton("OK", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        ok.Click += (_, _) =>
        {
            if (material.SelectedItem is not MaterialOption option)
            {
                return;
            }
            if (GetMaterialUnitCode(option.Unit) is not { } unitCode)
            {
                MessageBox.Show(dialog, "Đơn vị vật liệu không được hỗ trợ.", "Lớp cấu tạo sàn", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var thicknessValue = 0.0;
            var isVolumeMaterial = unitCode == "1";
            if (isVolumeMaterial && !TryParseCatalogNumber(thickness.Text, out thicknessValue))
            {
                MessageBox.Show(dialog, "Chiều dày phải là số hợp lệ.", "Lớp cấu tạo sàn", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            result = current is null ? CreateMaterialLayer(option) : (JsonObject)current.Data.DeepClone();
            result["VatLieu"] = CreateMaterialLayer(option)["VatLieu"]!.DeepClone();
            result["ChieuDay"] = thickness.Text.Trim();
            var standard = isVolumeMaterial ? option.Weight * thicknessValue / 1000.0 : option.Weight;
            result["TaiTieuChuan"] = standard;
            result["TaiTinhToan"] = standard * option.Reliability;
            dialog.DialogResult = true;
        };
        var form = new Grid();
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        form.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        form.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        form.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        form.RowDefinitions.Add(new RowDefinition());
        AddFormRow(form, 1, "Vật liệu", material);
        AddFormRow(form, 2, "Chiều dày (mm)", thickness);
        AddLoadCaseButtons(form, 3, ok, cancel);
        dialog.Content = form;
        dialog.ShowDialog();
        return result;
    }

    private MaterialOption? SelectMaterialFromCatalog()
    {
        if (_materialCatalog.Count == 0)
        {
            MessageBox.Show(this, "Không tìm thấy danh mục vật liệu trong Assets.", "Thêm vật liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }

        var list = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.All, RowHeaderWidth = 60, RowHeight = 30, ColumnHeaderHeight = 30, GridLinesVisibility = DataGridGridLinesVisibility.None, Background = Brushes.White, BorderThickness = new Thickness(0), ItemsSource = _materialCatalog, SelectionMode = DataGridSelectionMode.Single, MinWidth = 760, MinHeight = 300, Margin = new Thickness(5) };
        list.Columns.Add(new DataGridTextColumn { Header = "Tên vật liệu", Binding = new Binding(nameof(MaterialOption.Name)), Width = 300 });
        list.Columns.Add(new DataGridTextColumn { Header = "Trọng lượng đơn vị", Binding = new Binding(nameof(MaterialOption.Weight)), Width = 120 });
        list.Columns.Add(new DataGridTextColumn { Header = "Đơn vị", Binding = new Binding(nameof(MaterialOption.Unit)), Width = 80 });
        list.Columns.Add(new DataGridTextColumn { Header = "Hệ số độ tin cậy", Binding = new Binding(nameof(MaterialOption.Reliability)) { StringFormat = "{0:N2}" }, Width = 110 });
        var dialog = new Window
        {
            Title = "Thư viện vật liệu mặc định",
            Owner = this,
            Width = 800,
            Height = 450,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = false
        };
        dialog.Resources.MergedDictionaries.Add(new HandyControl.Themes.ThemeResources());
        dialog.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/HandyControl;component/Themes/Theme.xaml", UriKind.Absolute)
        });
        list.ClearValue(Control.BackgroundProperty);
        list.ClearValue(Control.BorderThicknessProperty);
        list.ClearValue(DataGrid.RowHeightProperty);
        list.ClearValue(DataGrid.ColumnHeaderHeightProperty);
        list.ClearValue(DataGrid.GridLinesVisibilityProperty);
        list.ClearValue(FrameworkElement.MinWidthProperty);
        list.ClearValue(FrameworkElement.MinHeightProperty);
        list.Style = (Style)dialog.FindResource("DataGrid.Small");
        HandyControl.Controls.DataGridAttach.SetShowRowNumber(list, true);
        var add = LoadCaseButton("Thêm", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        add.ClearValue(FrameworkElement.HeightProperty);
        add.ClearValue(Control.PaddingProperty);
        add.ClearValue(Control.BackgroundProperty);
        add.ClearValue(Control.ForegroundProperty);
        add.Style = (Style)dialog.FindResource("ButtonPrimary");
        cancel.ClearValue(FrameworkElement.HeightProperty);
        cancel.ClearValue(Control.PaddingProperty);
        cancel.ClearValue(Control.BackgroundProperty);
        cancel.Style = (Style)dialog.FindResource(typeof(Button));
        cancel.BorderBrush = new SolidColorBrush(Color.FromRgb(0x32, 0x6C, 0xF3));
        add.Click += (_, _) => { if (list.SelectedItem is MaterialOption) dialog.DialogResult = true; };
        var buttons = new Grid();
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        add.HorizontalAlignment = HorizontalAlignment.Right;
        cancel.HorizontalAlignment = HorizontalAlignment.Left;
        Grid.SetColumn(cancel, 1);
        buttons.Children.Add(add);
        buttons.Children.Add(cancel);
        var content = new Grid();
        content.RowDefinitions.Add(new RowDefinition());
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
        Grid.SetRow(list, 0);
        Grid.SetRow(buttons, 1);
        content.Children.Add(list);
        content.Children.Add(buttons);
        dialog.Content = content;
        return dialog.ShowDialog() == true ? list.SelectedItem as MaterialOption : null;
    }

    private static string? GetMaterialUnitCode(string unit) =>
        unit == "1" || IsVolumeMaterialUnit(unit) ? "1" : unit == "2" || IsAreaMaterialUnit(unit) ? "2" : null;

    private static bool IsVolumeMaterialUnit(string unit) =>
        unit.Equals("kN/m³", StringComparison.OrdinalIgnoreCase) ||
        unit.Equals("kN/m3", StringComparison.OrdinalIgnoreCase);

    private static bool IsAreaMaterialUnit(string unit) =>
        unit.Equals("kN/m²", StringComparison.OrdinalIgnoreCase) ||
        unit.Equals("kN/m2", StringComparison.OrdinalIgnoreCase);

    private static JsonObject CreateMaterialLayer(MaterialOption option) => new()
    {
        ["VatLieu"] = new JsonObject
        {
            ["Name"] = option.Name,
            ["TrongLuong"] = option.Weight,
            ["DonVi"] = option.Unit,
            ["HSDoTinCay"] = option.Reliability
        },
        ["ChieuDay"] = "",
        ["TaiTieuChuan"] = option.Weight,
        ["TaiTinhToan"] = option.Weight * option.Reliability
    };

    private MaterialLayerRow? PromptMaterialEdit(MaterialLayerRow current, Window? owner = null)
    {
        var name = new TextBox { Text = current.Name, Margin = new Thickness(2, 2, 15, 2) };
        var weight = new TextBox { Text = current.Weight.ToString(CultureInfo.CurrentCulture), Margin = new Thickness(2, 2, 15, 2) };
        var unit = new ComboBox { ItemsSource = new[] { "kN/m³", "kN/m²" }, Text = current.Unit, IsEditable = false, Margin = new Thickness(2, 2, 15, 2) };
        var reliability = new TextBox { Text = current.Reliability.ToString(CultureInfo.CurrentCulture), Margin = new Thickness(2, 2, 15, 2) };
        var dialog = new Window { Title = "vHieuChinhVatLieu", Owner = owner ?? this, Width = 350, Height = 250, ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterScreen, ShowInTaskbar = false };
        dialog.Resources.MergedDictionaries.Add(new HandyControl.Themes.ThemeResources());
        dialog.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/HandyControl;component/Themes/Theme.xaml", UriKind.Absolute)
        });
        name.Style = (Style)dialog.FindResource("TextBoxExtend");
        weight.Style = (Style)dialog.FindResource("TextBoxExtend");
        unit.Style = (Style)dialog.FindResource("ComboBoxExtend");
        reliability.Style = (Style)dialog.FindResource("TextBoxExtend");
        var save = LoadCaseButton("Lưu", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(name.Text) || !TryParseCatalogNumber(weight.Text, out _) || !TryParseCatalogNumber(reliability.Text, out _))
            {
                MessageBox.Show(dialog, "Tên, trọng lượng và hệ số tin cậy phải hợp lệ.", "Sửa vật liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (unit.Text == "kN/m³" && !TryParseCatalogNumber(current.Thickness, out _))
            {
                MessageBox.Show(dialog, "Chiều dày phải là số hợp lệ với vật liệu kN/m³.", "Sửa vật liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            dialog.DialogResult = true;
        };
        var panel = new Grid();
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(130) });
        panel.ColumnDefinitions.Add(new ColumnDefinition());
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        for (var i = 0; i < 4; i++) panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        panel.RowDefinitions.Add(new RowDefinition());
        AddFormRow(panel, 1, "Tên vật liệu", name);
        AddFormRow(panel, 2, "Trọng lượng riêng", weight);
        AddFormRow(panel, 3, "Đơn vị", unit);
        AddFormRow(panel, 4, "Hệ số độ tin cậy", reliability);
        AddLoadCaseButtons(panel, 5, save, cancel);
        dialog.Content = panel;
        if (dialog.ShowDialog() != true || !TryParseCatalogNumber(weight.Text, out var savedWeight) || !TryParseCatalogNumber(reliability.Text, out var savedReliability))
        {
            return null;
        }

        var edited = (JsonObject)current.Data.DeepClone();
        var material = edited["VatLieu"] as JsonObject ?? new JsonObject();
        material["Name"] = name.Text.Trim();
        material["TrongLuong"] = savedWeight;
        material["DonVi"] = unit.Text.Trim();
        material["HSDoTinCay"] = savedReliability;
        edited["VatLieu"] = material;
        var standard = savedWeight;
        if (unit.Text == "kN/m³" && TryParseCatalogNumber(current.Thickness, out var thicknessValue))
            standard = savedWeight * thicknessValue / 1000d;
        edited["TaiTieuChuan"] = standard;
        edited["TaiTinhToan"] = standard * savedReliability;
        return new MaterialLayerRow(edited);
    }

    private static void MoveMaterialRow(ObservableCollection<MaterialLayerRow> rows, DataGrid grid, int offset)
    {
        var from = grid.SelectedIndex;
        var to = from + offset;
        if (from < 0 || to < 0 || from >= rows.Count || to >= rows.Count)
        {
            return;
        }
        rows.Move(from, to);
        grid.SelectedIndex = to;
    }

    private void MoveSlab(int from, int to)
    {
        if (from < 0 || to < 0 || from >= _slabRows.Count || to >= _slabRows.Count)
        {
            return;
        }

        _slabRows.Move(from, to);
        SlabListBox.SelectedIndex = to;
        MarkProjectModified();
        SetStatus("Đã đổi thứ tự danh sách sàn.");
    }

    private void MoveWall(int from, int to)
    {
        if (from < 0 || to < 0 || from >= _wallRows.Count || to >= _wallRows.Count)
        {
            return;
        }

        _wallRows.Move(from, to);
        WallListBox.SelectedIndex = to;
        MarkProjectModified();
        SetStatus("Đã đổi thứ tự danh sách tường.");
    }

    private void EditStory()
    {
        var selectedIndex = HeightGrid.SelectedIndex;
        if (HeightGrid.SelectedItem is not StoryRow selected)
        {
            return;
        }

        var story = PromptForStory("Sửa tầng", selected);
        if (story is null)
        {
            return;
        }

        selected.Data["Height"] = story.Height;
        selected.Data["HSLoMoCua"] = story.HSLoMoCua;
        selected.Refresh();
        HeightGrid.SelectedIndex = selectedIndex;
        MarkProjectModified();
        SetStatus("Đã sửa thông tin tầng.");
    }

    private void HeightGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(HeightGrid, source) is DataGridRow &&
            HeightGrid.SelectedItem is StoryRow)
        {
            EditStory();
            e.Handled = true;
        }
    }

    private void StoryAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string action)
        {
            return;
        }

        var selectedIndex = HeightGrid.SelectedIndex;
        var selected = HeightGrid.SelectedItem as StoryRow;
        switch (action)
        {
            case "Add":
            {
                var story = PromptForStory("Thêm tầng", null);
                if (story is null)
                {
                    return;
                }

                _storyRows.Add(story);
                HeightGrid.SelectedIndex = _storyRows.Count - 1;
                MarkProjectModified();
                SetStatus("Đã thêm tầng.");
                break;
            }
            case "Copy":
                if (selected is not null)
                {
                    _storyRows.Insert(selectedIndex + 1, new StoryRow((JsonObject)selected.Data.DeepClone()));
                    HeightGrid.SelectedIndex = selectedIndex + 1;
                    MarkProjectModified();
                    SetStatus("Đã copy tầng.");
                }
                break;
            case "Edit":
                EditStory();
                break;
            case "Delete":
                if (selected is not null)
                {
                    _storyRows.RemoveAt(selectedIndex);
                    MarkProjectModified();
                    SetStatus("Đã xóa tầng.");
                }
                break;
            case "Up":
                MoveStory(selectedIndex, selectedIndex - 1);
                break;
            case "Down":
                MoveStory(selectedIndex, selectedIndex + 1);
                break;
        }
    }

    private StoryRow? PromptForStory(string title, StoryRow? current)
    {
        var heightInput = new TextBox
        {
            Text = current?.Height.ToString(CultureInfo.CurrentCulture) ?? "",
            Margin = new Thickness(2, 2, 15, 2)
        };
        var openingInput = new TextBox
        {
            Text = current?.HSLoMoCua.ToString(CultureInfo.CurrentCulture) ?? "",
            Margin = new Thickness(2, 2, 15, 2)
        };
        var dialog = new Window
        {
            Title = "Lớp cấu tạo sàn",
            Owner = this,
            Width = 300,
            Height = 200,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = false
        };
        var save = LoadCaseButton("OK", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        save.Click += (_, _) =>
        {
            if (!TryParseStoryNumber(heightInput.Text, out var height) ||
                height < 0 ||
                !TryParseStoryNumber(openingInput.Text, out var openingFactor) ||
                openingFactor <= 0 || openingFactor > 1)
            {
                ShowStoryValidationWarning(dialog, title, "Nhập chiều cao và hệ số lỗ mở bằng số hợp lệ.");
                return;
            }

            dialog.DialogResult = true;
        };
        var content = new Grid();
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        content.ColumnDefinitions.Add(new ColumnDefinition());
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        content.RowDefinitions.Add(new RowDefinition());
        AddFormRow(content, 1, "Chiều cao tầng (mm)", heightInput);
        AddFormRow(content, 2, "Hệ số lỗ mở cửa", openingInput);
        AddLoadCaseButtons(content, 3, save, cancel);
        dialog.Content = content;
        heightInput.Focus();

        if (dialog.ShowDialog() != true ||
            !TryParseStoryNumber(heightInput.Text, out var savedHeight) ||
            !TryParseStoryNumber(openingInput.Text, out var savedOpeningFactor))
        {
            return null;
        }

        return new StoryRow(new JsonObject
        {
            ["Height"] = savedHeight,
            ["HSLoMoCua"] = savedOpeningFactor
        });
    }

    private static bool TryParseStoryNumber(string text, out double value)
    {
        var valid = double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
                    double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        return valid && IsFinite(value);
    }

    private void MoveStory(int from, int to)
    {
        if (from < 0 || to < 0 || from >= _storyRows.Count || to >= _storyRows.Count)
        {
            return;
        }

        _storyRows.Move(from, to);
        HeightGrid.SelectedIndex = to;
        MarkProjectModified();
        SetStatus("Đã đổi thứ tự danh sách tầng.");
    }

    private void LiveLoadAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string action)
        {
            return;
        }

        var selectedIndex = TemporaryLoadsGrid.SelectedIndex;
        switch (action)
        {
            case "Add":
            {
                var loads = SelectLiveLoadFromCatalog();
                if (loads.Count == 0)
                {
                    return;
                }

                foreach (var load in loads)
                    if (!_liveLoadRows.Any(existing => SameLiveLoad(existing, load))) _liveLoadRows.Add(load);
                TemporaryLoadsGrid.SelectedIndex = _liveLoadRows.Count - 1;
                MarkProjectModified();
                SetStatus($"Đã thêm {loads.Count} hoạt tải.");
                break;
            }
            case "Delete":
                if (selectedIndex >= 0 && selectedIndex < _liveLoadRows.Count)
                {
                    var removed = _liveLoadRows[selectedIndex];
                    _liveLoadRows.RemoveAt(selectedIndex);
                    MarkProjectModified();
                    SetStatus($"Đã xóa hoạt tải: {removed.TenKhuVuc}");
                }
                break;
            case "Up":
                MoveLiveLoad(selectedIndex, selectedIndex - 1);
                break;
            case "Down":
                MoveLiveLoad(selectedIndex, selectedIndex + 1);
                break;
        }
    }

    private List<LiveLoadRow> SelectLiveLoadFromCatalog()
    {
        LoadLiveLoadCatalog();
        if (_liveLoadCatalog.Count == 0)
        {
            MessageBox.Show(this, "Không tìm thấy danh mục hoạt tải trong Assets.", "Thêm hoạt tải", MessageBoxButton.OK, MessageBoxImage.Warning);
            return [];
        }

        var rows = new ObservableCollection<LiveLoadRow>(_liveLoadCatalog);
        var catalogChanged = false;
        var view = CollectionViewSource.GetDefaultView(rows);
        var list = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.Column, RowHeaderWidth = 0, RowHeight = 30, ColumnHeaderHeight = 30, GridLinesVisibility = DataGridGridLinesVisibility.None, Background = Brushes.White, BorderThickness = new Thickness(0), ItemsSource = view, SelectionMode = DataGridSelectionMode.Extended, SelectionUnit = DataGridSelectionUnit.FullRow, Margin = new Thickness(5) };
        ApplyDialogGridStyle(list);
        list.Columns.Add(new DataGridTextColumn { Header = "Khu vực", Binding = new Binding(nameof(LiveLoadRow.TenKhuVuc)), Width = new DataGridLength(6, DataGridLengthUnitType.Star) });
        list.Columns.Add(new DataGridTextColumn { Header = "Phân loại", Binding = new Binding(nameof(LiveLoadRow.PhanLoai)), Width = new DataGridLength(4, DataGridLengthUnitType.Star) });
        list.Columns.Add(new DataGridTextColumn { Header = "qₖ,ₜ (kN/m²)", Binding = new Binding(nameof(LiveLoadRow.TaiPhanBoTieuChuan)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
        list.Columns.Add(new DataGridTextColumn { Header = "γf", Binding = new Binding(nameof(LiveLoadRow.HSDoTinCay)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
        list.Columns.Add(new DataGridTextColumn { Header = "η", Binding = new Binding(nameof(LiveLoadRow.PhanDaiHan)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
        list.Columns.Add(new DataGridTextColumn { Header = "qᵈ,ₜ (kN/m²)", Binding = new Binding(nameof(LiveLoadRow.TaiPhanBoTinhToan)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
        var dialog = new Window
        {
            Title = "Thiết lập tải trọng",
            Owner = this,
            Width = 960,
            Height = 500,
            ResizeMode = ResizeMode.CanResize,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = false
        };
        dialog.Resources.MergedDictionaries.Add(new HandyControl.Themes.ThemeResources());
        dialog.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/HandyControl;component/Themes/Theme.xaml", UriKind.Absolute)
        });
        list.ClearValue(Control.BackgroundProperty);
        list.ClearValue(Control.BorderThicknessProperty);
        list.ClearValue(DataGrid.RowHeightProperty);
        list.ClearValue(DataGrid.ColumnHeaderHeightProperty);
        list.ClearValue(DataGrid.GridLinesVisibilityProperty);
        list.Style = (Style)dialog.FindResource("DataGrid.Small");
        Button Icon(string file, string tooltip, double left) => new()
        {
            Width = 25, Height = 25, Margin = new Thickness(left, 0, 0, 0),
            BorderThickness = new Thickness(0), ToolTip = tooltip,
            Background = new ImageBrush(new System.Windows.Media.Imaging.BitmapImage(new Uri(Path.Combine(AssetsRoot, "icons", file), UriKind.Absolute)))
        };
        var add = Icon("add-48.png", "Thêm", 10);
        var remove = Icon("cancel-48.png", "Xóa", 6);
        var edit = Icon("edit-96.png", "Chỉnh sửa", 6);
        var library = Icon("library-96.png", "Thư viện", 6);
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal };
        toolbar.Children.Add(add); toolbar.Children.Add(remove); toolbar.Children.Add(edit); toolbar.Children.Add(library);

        var categoriesPath = Path.Combine(AssetsRoot, "Categories.txt");
        var categories = File.Exists(categoriesPath) ? File.ReadAllLines(categoriesPath).Where(x => !string.IsNullOrWhiteSpace(x)).ToArray() : [];
        var filter = new ComboBox { Width = 300, Margin = new Thickness(2), ItemsSource = categories };
        var filterPanel = new StackPanel { Orientation = Orientation.Horizontal };
        filterPanel.Children.Add(new TextBlock { Text = "Lọc theo khu vực", Margin = new Thickness(15, 0, 15, 0), VerticalAlignment = VerticalAlignment.Center });
        filterPanel.Children.Add(filter);
        filter.SelectionChanged += (_, _) =>
        {
            var selected = filter.SelectedIndex;
            var all = selected < 0 || selected == categories.Length - 1;
            view.Filter = item => all || item is LiveLoadRow row && row.ID == selected;
        };
        if (categories.Length > 0) filter.SelectedIndex = categories.Length - 1;

        add.Click += (_, _) =>
        {
            var blank = new LiveLoadRow(new JsonObject { ["ID"] = 0, ["KyHieuKhuVuc"] = "", ["TenKhuVuc"] = "", ["PhanLoai"] = "", ["TaiPhanBoTieuChuan"] = 0, ["HSDoTinCay"] = 0, ["PhanDaiHan"] = 0, ["TaiPhanBoTinhToan"] = 0 });
            if (PromptLiveLoadEdit(blank, dialog) is { } created) { rows.Add(created); catalogChanged = true; }
        };
        void EditSelectedLiveLoad()
        {
            if (list.SelectedItem is not LiveLoadRow item) return;
            if (_defaultLiveLoadCatalog.Any(original => SameLiveLoad(original, item)))
            {
                MessageBox.Show(dialog, "Hoạt tải gốc không thể chỉnh sửa.", "Thiết lập tải trọng", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (PromptLiveLoadEdit(item, dialog) is { } edited) { rows[rows.IndexOf(item)] = edited; catalogChanged = true; }
        }
        edit.Click += (_, _) => EditSelectedLiveLoad();
        // Evidence: TMT 2023 live-load handler delegates to the edit route,
        // rejects IndSelectedRow < 0, and opens the editor with CurrentFunction = 1.
        list.MouseDoubleClick += (_, e) =>
        {
            if (e.OriginalSource is DependencyObject source &&
                ItemsControl.ContainerFromElement(list, source) is DataGridRow)
            {
                EditSelectedLiveLoad();
                e.Handled = true;
            }
        };
        remove.Click += (_, _) =>
        {
            foreach (var item in list.SelectedItems.Cast<LiveLoadRow>().ToList())
            {
                if (_defaultLiveLoadCatalog.Any(original => SameLiveLoad(original, item)))
                {
                    MessageBox.Show(dialog, "Hoạt tải gốc không thể xóa.", "Thiết lập tải trọng", MessageBoxButton.OK, MessageBoxImage.Information);
                    continue;
                }
                rows.Remove(item); catalogChanged = true;
            }
        };
        library.Click += (_, _) =>
        {
            foreach (var item in SelectLiveLoadLibrary(dialog))
                if (!rows.Any(existing => SameLiveLoad(existing, item))) { rows.Add(item); catalogChanged = true; }
        };
        var ok = LoadCaseButton("OK", isDefault: true);
        ok.HorizontalAlignment = HorizontalAlignment.Center;
        ok.Click += (_, _) =>
        {
            if (catalogChanged)
            {
                try
                {
                    // TMT's installed custom catalogue is a complete active list,
                    // not only the rows that differ from the default library.
                    File.WriteAllLines(Path.Combine(AssetsRoot, "Live Load Custom.lld"), rows.Select((item, index) => new LiveLoadEditorRow(item).ToLine(index + 1)), new UTF8Encoding(false));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    MessageBox.Show(dialog, $"Không lưu được danh mục hoạt tải.\n{ex.Message}", "Thiết lập tải trọng", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
            dialog.DialogResult = true;
        };
        var content = new Grid();
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        content.RowDefinitions.Add(new RowDefinition());
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
        Grid.SetRow(filterPanel, 1); Grid.SetRow(list, 2); Grid.SetRow(ok, 3);
        content.Children.Add(toolbar); content.Children.Add(filterPanel); content.Children.Add(list); content.Children.Add(ok);
        dialog.Content = content;

        return dialog.ShowDialog() == true
            ? list.SelectedItems.Cast<LiveLoadRow>().Select(item => new LiveLoadRow((JsonObject)item.Data.DeepClone())).ToList()
            : [];
    }

    private LiveLoadRow? PromptLiveLoadEdit(LiveLoadRow current, Window? owner = null, bool isNew = false)
    {
        var categoryPath = Path.Combine(AssetsRoot, "Categories.txt");
        var categories = File.Exists(categoryPath)
            ? File.ReadAllLines(categoryPath).Where(line => !string.IsNullOrWhiteSpace(line)).ToArray()
            : Array.Empty<string>();
        var category = new ComboBox { ItemsSource = categories, SelectedIndex = current.ID >= 0 && current.ID < categories.Length ? current.ID : -1, Margin = new Thickness(2, 2, 15, 2) };
        var area = new TextBox { Text = current.TenKhuVuc, Margin = new Thickness(0, 2, 15, 2) };
        var kind = new TextBox { Text = current.PhanLoai, Margin = new Thickness(0, 2, 15, 2) };
        var standard = new TextBox { Text = current.TaiPhanBoTieuChuan.ToString("G", CultureInfo.CurrentCulture), Margin = new Thickness(0, 2, 15, 2) };
        var reliability = new TextBox { Text = current.HSDoTinCay.ToString("G", CultureInfo.CurrentCulture), Margin = new Thickness(0, 2, 15, 2) };
        var longTerm = new TextBox { Text = current.PhanDaiHan.ToString("G", CultureInfo.CurrentCulture), Margin = new Thickness(0, 2, 15, 2) };
        var calculated = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
        void UpdateCalculated()
        {
            calculated.Text = TryParseCatalogNumber(standard.Text, out var s) && TryParseCatalogNumber(reliability.Text, out var r)
                ? (s * r).ToString("G", CultureInfo.CurrentCulture) : "";
        }
        standard.TextChanged += (_, _) => UpdateCalculated();
        reliability.TextChanged += (_, _) => UpdateCalculated();
        UpdateCalculated();
        var result = (LiveLoadRow?)null;
        var dialog = new Window { Title = "Hiệu chỉnh hoạt tải", Owner = owner ?? this, Width = 400, Height = 350, ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterScreen, ShowInTaskbar = false };
        var save = LoadCaseButton("OK", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        save.Click += (_, _) =>
        {
            if (category.SelectedIndex < 0 || !TryParseCatalogNumber(standard.Text, out var standardValue) || !TryParseCatalogNumber(reliability.Text, out var reliabilityValue) || !TryParseCatalogNumber(longTerm.Text, out var longTermValue))
            {
                MessageBox.Show(dialog, "Giá trị hoạt tải không hợp lệ.", "Hiệu chỉnh hoạt tải", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var edited = (JsonObject)current.Data.DeepClone();
            // TMT initializes new rows with ID=0 and preserves the stored area code.
            if (!isNew) edited["ID"] = category.SelectedIndex;
            edited["TenKhuVuc"] = area.Text.Trim();
            edited["PhanLoai"] = kind.Text.Trim();
            edited["TaiPhanBoTieuChuan"] = standardValue;
            edited["HSDoTinCay"] = reliabilityValue;
            edited["PhanDaiHan"] = longTermValue;
            edited["TaiPhanBoTinhToan"] = standardValue * reliabilityValue;
            result = new LiveLoadRow(edited);
            dialog.DialogResult = true;
        };
        var form = new Grid();
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var reliabilityLabel = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) };
        reliabilityLabel.Inlines.Add(new Run("Hệ số độ tin cậy "));
        reliabilityLabel.Inlines.Add(new Run("g") { FontFamily = new System.Windows.Media.FontFamily("Symbol"), FontSize = 15 });
        reliabilityLabel.Inlines.Add(new Run("f") { BaselineAlignment = BaselineAlignment.Subscript, FontSize = 9 });
        var reductionLabel = new TextBlock { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) };
        reductionLabel.Inlines.Add(new Run("Hệ số giảm hoạt tải "));
        reductionLabel.Inlines.Add(new Run("y") { FontFamily = new System.Windows.Media.FontFamily("Symbol"), FontSize = 13 });
        var fields = new (UIElement Label, UIElement Control)[]
        {
            (new TextBlock { Text = "Ký hiệu", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) }, category),
            (new TextBlock { Text = "Khu vực", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) }, area),
            (new TextBlock { Text = "Phân loại", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) }, kind),
            (new TextBlock { Text = "Tải tiêu chuẩn (kN/m²)", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) }, standard),
            (reliabilityLabel, reliability),
            (reductionLabel, longTerm),
            (new TextBlock { Text = "Tải tính toán (kN/m²)", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) }, calculated)
        };
        form.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        for (var i = 0; i < fields.Length; i++)
        {
            form.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
            AddFormRow(form, i + 1, fields[i].Label, fields[i].Control);
        }
        form.RowDefinitions.Add(new RowDefinition());
        AddLoadCaseButtons(form, fields.Length + 1, save, cancel);
        dialog.Content = form;
        dialog.ShowDialog();
        return result;
    }

    private static bool TryParseCatalogNumber(string text, out double value)
    {
        var valid = double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
                    double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        return valid && IsFinite(value);
    }

    private void MoveLiveLoad(int from, int to)
    {
        if (from < 0 || to < 0 || from >= _liveLoadRows.Count || to >= _liveLoadRows.Count)
        {
            return;
        }

        _liveLoadRows.Move(from, to);
        TemporaryLoadsGrid.SelectedIndex = to;
        MarkProjectModified();
        SetStatus("Đã đổi thứ tự danh sách hoạt tải.");
    }

    private void ConvertedLoadAction_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string action)
        {
            return;
        }

        var selectedIndex = ConvertedLoadsGrid.SelectedIndex;
        switch (action)
        {
            case "Add":
                if (ShowConvertedLoadEditor(null) is { } added)
                {
                    _convertedLoadRows.Add(new ConvertedLoadRow(added));
                    ConvertedLoadsGrid.SelectedIndex = _convertedLoadRows.Count - 1;
                    MarkProjectModified();
                    SetStatus("Đã thêm tải trọng quy đổi.");
                }
                break;
            case "Edit":
                EditConvertedLoad(selectedIndex);
                break;
            case "Delete":
                if (selectedIndex >= 0 && selectedIndex < _convertedLoadRows.Count)
                {
                    _convertedLoadRows.RemoveAt(selectedIndex);
                    MarkProjectModified();
                    SetStatus("Đã xóa tải trọng quy đổi.");
                }
                break;
            case "Up":
                MoveConvertedLoad(selectedIndex, selectedIndex - 1);
                break;
            case "Down":
                MoveConvertedLoad(selectedIndex, selectedIndex + 1);
                break;
        }
    }

    private void EditConvertedLoad(int index)
    {
        if (index < 0 || index >= _convertedLoadRows.Count ||
            ShowConvertedLoadEditor(_convertedLoadRows[index].Data) is not { } edited) return;
        _convertedLoadRows[index] = new ConvertedLoadRow(edited);
        ConvertedLoadsGrid.SelectedIndex = index;
        MarkProjectModified();
        SetStatus("Đã sửa tải trọng quy đổi.");
    }

    private void ConvertedLoadsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        // Evidence: TMT 2023 lstTaiQuyDoi double-click delegates to the edit
        // route, rejects SelectedIndex == -1, and opens CurrentFunction = 1.
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(ConvertedLoadsGrid, source) is DataGridRow)
        {
            EditConvertedLoad(ConvertedLoadsGrid.SelectedIndex);
            e.Handled = true;
        }
    }

    private JsonObject? ShowConvertedLoadEditor(JsonObject? existing)
    {
        var regular = new RadioButton { Content = "Tải trọng thường xuyên", GroupName = "ConvertedLoadType", Margin = new Thickness(15, 0, 0, 0) };
        var temporary = new RadioButton { Content = "Tải trọng tạm thời", GroupName = "ConvertedLoadType", Margin = new Thickness(30, 0, 0, 0) };
        var loadName = new ComboBox { Margin = new Thickness(15, 2, 15, 2), DisplayMemberPath = nameof(ConvertedLoadChoice.Name) };
        var width = new RadioButton { Content = "Bề rộng (m)", GroupName = "ConvertedLoadKind", Margin = new Thickness(15, 0, 0, 0) };
        var height = new RadioButton { Content = "Chiều cao (m)", GroupName = "ConvertedLoadKind", Margin = new Thickness(23, 0, 0, 0) };
        var area = new RadioButton { Content = "Diện tích (m²)", GroupName = "ConvertedLoadKind", Margin = new Thickness(23, 0, 0, 0) };
        var factor = new TextBox { Text = existing is null ? "" : ReadDouble(existing, "GiaTriQuyDoi").ToString("0.##", CultureInfo.CurrentCulture), Margin = new Thickness(15, 2, 15, 2) };
        var radioStyle = (Style)FindResource(typeof(RadioButton));
        foreach (var radio in new[] { regular, temporary, width, height, area }) radio.Style = radioStyle;
        loadName.Style = (Style)FindResource("TmtComboBox");
        factor.Style = (Style)FindResource("TmtInputTextBox");
        var result = (JsonObject?)null;

        var existingGroup = existing is null ? "" : ReadString(existing, "NhomTaiTrong");
        var existingKind = existing is null ? "" : ReadString(existing, "DangQuyDoiName");
        if (string.IsNullOrWhiteSpace(existingKind) && existing is not null)
        {
            existingKind = ReadInt(existing, "DangQuyDoi", -1) switch
            {
                0 => "Bề rộng (m)",
                1 => "Chiều cao (m)",
                2 => "Diện tích (m²)",
                _ => ""
            };
        }
        regular.IsChecked = existing is not null && IsRegularConvertedGroup(existingGroup);
        temporary.IsChecked = existing is not null && IsTemporaryConvertedGroup(existingGroup);
        // Evidence rule: unknown or missing conversion kind stays unselected.
        width.IsChecked = existing is not null && IsConvertedKind(existingKind, "Bề rộng");
        height.IsChecked = existing is not null && IsConvertedKind(existingKind, "Chiều cao");
        area.IsChecked = existing is not null && IsConvertedKind(existingKind, "Diện tích");

        void RefreshLoadChoices()
        {
            var choices = regular.IsChecked == true
                ? BuildSlabChoices()
                : temporary.IsChecked == true ? BuildLiveLoadChoices() : [];
            loadName.ItemsSource = choices;
            var selectedName = existing is null ? "" : ReadString(existing, "TenTaiTrong");
            var selectedSource = existing?["LoadCase"] as JsonObject;
            // Evidence: TMT IndSelectedTaiTrong defaults to CLR index 0 for a new row;
            // preserve unmatched saved rows as unselected instead of replacing them.
            loadName.SelectedItem = choices.FirstOrDefault(choice =>
                choice.Name == selectedName && (selectedSource is null || SameConvertedLoadSource(choice.LoadCase, selectedSource)));
            if (existing is null && loadName.SelectedItem is null)
                loadName.SelectedIndex = choices.Count > 0 ? 0 : -1;
        }

        regular.Checked += (_, _) => RefreshLoadChoices();
        temporary.Checked += (_, _) => RefreshLoadChoices();
        RefreshLoadChoices();

        var save = LoadCaseButton(existing is null ? "Thêm" : "OK", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        var dialog = new Window
        {
            Title = "vHieuChinhVatLieu",
            Owner = this,
            Width = 500,
            Height = 250,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            ShowInTaskbar = false
        };

        save.Click += (_, _) =>
        {
            if (loadName.SelectedItem is not ConvertedLoadChoice choice)
            {
                MessageBox.Show(dialog, "Chưa chọn loại tải trọng.", "Tải trọng quy đổi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!TryParseStoryNumber(factor.Text, out var conversion) || conversion <= 0)
            {
                MessageBox.Show(dialog, "Giá trị quy đổi phải lớn hơn 0.", "Tải trọng quy đổi", MessageBoxButton.OK, MessageBoxImage.Warning);
                factor.Focus();
                return;
            }

            if (width.IsChecked != true && height.IsChecked != true && area.IsChecked != true)
            {
                MessageBox.Show(dialog, "Chưa chọn dạng quy đổi.", "Tải trọng quy đổi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (regular.IsChecked != true && temporary.IsChecked != true)
            {
                MessageBox.Show(dialog, "Chưa chọn loại tải trọng.", "Tải trọng quy đổi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var kind = width.IsChecked == true ? "Bề rộng (m)" : height.IsChecked == true ? "Chiều cao (m)" : "Diện tích (m²)";
            var kindCode = width.IsChecked == true ? 0 : height.IsChecked == true ? 1 : 2;
            result = existing is null ? new JsonObject() : (JsonObject)existing.DeepClone();
            // TMT serializes both enum properties as numeric values. Keep the
            // display label separately so HA can render the same Vietnamese UI.
            result["NhomTaiTrong"] = regular.IsChecked == true ? 0 : 1;
            result["TenTaiTrong"] = choice.Name;
            result["DangQuyDoi"] = kindCode;
            result["DangQuyDoiName"] = kind;
            result["GiaTriQuyDoi"] = conversion;
            result["TaiTieuChuanTrenDienTich"] = choice.Standard;
            result["TaiTinhToanTrenDienTich"] = choice.Calculated;
            result["TaiTieuChuan"] = choice.Standard * conversion;
            result["TaiTinhToan"] = choice.Calculated * conversion;
            result["LoadCase"] = choice.LoadCase.DeepClone();
            dialog.DialogResult = true;
        };

        var form = new Grid();
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
        form.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        form.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        for (var i = 0; i < 4; i++)
        {
            form.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        }
        form.RowDefinitions.Add(new RowDefinition());
        AddFormRow(form, 1, "Loại tải trọng", new StackPanel { Orientation = Orientation.Horizontal, Children = { regular, temporary } });
        AddFormRow(form, 2, "Tên tải trọng", loadName);
        AddFormRow(form, 3, "Dạng quy đổi", new StackPanel { Orientation = Orientation.Horizontal, Children = { width, height, area } });
        AddFormRow(form, 4, "Giá trị quy đổi", factor);
        AddLoadCaseButtons(form, 5, save, cancel);
        dialog.Content = form;
        dialog.ShowDialog();
        return result;
    }

    private static void AddFormRow(Grid form, int row, string label, UIElement control)
    {
        var text = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(15, 0, 0, 0) };
        Grid.SetRow(text, row);
        Grid.SetColumn(text, 0);
        form.Children.Add(text);
        Grid.SetRow(control, row);
        Grid.SetColumn(control, 1);
        form.Children.Add(control);
    }

    private static void AddFormRow(Grid form, int row, UIElement label, UIElement control)
    {
        Grid.SetRow(label, row);
        Grid.SetColumn(label, 0);
        form.Children.Add(label);
        Grid.SetRow(control, row);
        Grid.SetColumn(control, 1);
        form.Children.Add(control);
    }

    private static bool SameConvertedLoadSource(JsonObject left, JsonObject right)
    {
        // TMT matches a live-load source by ID and area name. Slab sources have
        // no ID and are matched by their name.
        var leftHasId = left.ContainsKey("ID");
        var rightHasId = right.ContainsKey("ID");
        if (leftHasId || rightHasId)
            return leftHasId && rightHasId && ReadInt(left, "ID", int.MinValue) == ReadInt(right, "ID", int.MaxValue) &&
                   string.Equals(ReadString(left, "TenKhuVuc"), ReadString(right, "TenKhuVuc"), StringComparison.Ordinal);
        return string.Equals(ReadString(left, "Name"), ReadString(right, "Name"), StringComparison.Ordinal);
    }

    // Dialogs merge HandyControl's theme locally; the original app uses a light app-level theme.
    // Without these overrides the window and the ComboBox popup render black or transparent.
    private static void ApplyLightDialogTheme(Window dialog)
    {
        dialog.Background = Brushes.White;
        dialog.Foreground = new SolidColorBrush(Color.FromRgb(0x22, 0x22, 0x22));
        dialog.Resources["RegionBrush"] = Brushes.White;
    }

    private static void ApplyDialogGridStyle(DataGrid grid)
    {
        // Original construction, material and live-load dialogs use DataGrid.Small.
        // Reuse the neutral appearance observed in the supplied original screenshot.
        grid.ColumnHeaderStyle = (Style)Application.Current.FindResource("TmtConstructionHeader");
        grid.RowStyle = (Style)Application.Current.FindResource("TmtConstructionRow");
        grid.RowHeaderStyle = (Style)Application.Current.FindResource("TmtConstructionRowHeader");
        grid.CellStyle = (Style)Application.Current.FindResource("TmtDialogCell");
        grid.Background = new SolidColorBrush(Color.FromRgb(238, 238, 238));
        grid.RowHeight = 26;
        grid.ColumnHeaderHeight = 36;
        grid.AlternationCount = 2;
        grid.CanUserResizeColumns = false;
        grid.CanUserReorderColumns = false;
        grid.CanUserSortColumns = false;
        grid.FontSize = 13;
    }

    private List<ConvertedLoadChoice> BuildSlabChoices() =>
        _slabRows.Select(row =>
        {
            var (standard, calculated) = GetSlabTotals(row.Data);
            return new ConvertedLoadChoice(row.Name, standard, calculated, (JsonObject)row.Data.DeepClone());
        }).ToList();

    private List<ConvertedLoadChoice> BuildLiveLoadChoices() =>
        _liveLoadRows.Select(row => new ConvertedLoadChoice(row.TenKhuVuc, row.TaiPhanBoTieuChuan, row.TaiPhanBoTinhToan, (JsonObject)row.Data.DeepClone())).ToList();

    private static (double Standard, double Calculated) GetSlabTotals(JsonObject data)
    {
        if (data["ListVatLieuCauTao"] is not JsonArray layers)
        {
            return (0, 0);
        }

        return (
            layers.OfType<JsonObject>().Sum(layer => ReadDouble(layer, "TaiTieuChuan")),
            layers.OfType<JsonObject>().Sum(layer => ReadDouble(layer, "TaiTinhToan")));
    }

    private static bool IsRegularConvertedGroup(string group) =>
        group.Contains("Thường", StringComparison.OrdinalIgnoreCase) ||
        group.Contains("Thuong", StringComparison.OrdinalIgnoreCase) || group == "0";

    private static bool IsTemporaryConvertedGroup(string group) =>
        group.Contains("Tạm", StringComparison.OrdinalIgnoreCase) ||
        group.Contains("Tam", StringComparison.OrdinalIgnoreCase) || group == "1";

    private static bool IsConvertedKind(string value, string expected) =>
        value.Contains(expected, StringComparison.OrdinalIgnoreCase) ||
        (expected.StartsWith("Bề", StringComparison.Ordinal) && value.Contains("BeRong", StringComparison.OrdinalIgnoreCase)) ||
        (expected.StartsWith("Chiều", StringComparison.Ordinal) && value.Contains("ChieuCao", StringComparison.OrdinalIgnoreCase)) ||
        (expected.StartsWith("Diện", StringComparison.Ordinal) && value.Contains("DienTich", StringComparison.OrdinalIgnoreCase));

    private void MoveConvertedLoad(int from, int to)
    {
        if (from < 0 || to < 0 || from >= _convertedLoadRows.Count || to >= _convertedLoadRows.Count)
        {
            return;
        }

        _convertedLoadRows.Move(from, to);
        ConvertedLoadsGrid.SelectedIndex = to;
        MarkProjectModified();
        SetStatus("Đã đổi thứ tự danh sách tải trọng quy đổi.");
    }

    private void ImportanceClassComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ImportanceFactorComboBox is null)
        {
            return;
        }

        // Original TMT stores one factor per class: C1=0.8, C2=1.0,
        // C3-a=1.2, C3-b=1.4.
        ImportanceFactorComboBox.SelectedIndex = Clamp(ImportanceClassComboBox.SelectedIndex, 0, 3);
        UpdateSeismicPreview();
        MarkProjectModified();
    }

    private void ProvinceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProvinceComboBox.SelectedItem is not ProvinceOption province)
        {
            return;
        }

        DistrictComboBox.ItemsSource = GetDistrictsForProvince(province.Id);
        if (!_isLoadingProject)
        {
            DistrictComboBox.SelectedIndex = DistrictComboBox.Items.Count > 0 ? 0 : -1;
        }
        MarkProjectModified();
    }

    private void DistrictComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // A district change also changes the area even when the new district
        // has no selectable areas and the area ComboBox emits no event.
        if (!_isLoadingProject) _areaSelectionChanged = true;
        RefreshLocationValues(DistrictComboBox.SelectedItem as DistrictOption, updateArea: !_isLoadingProject);
        MarkProjectModified();
    }

    private void KhuVucComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isLoadingProject) _areaSelectionChanged = true;
        UpdateLocationValues(DistrictComboBox.SelectedItem as DistrictOption);
        MarkProjectModified();
    }

    private void RefreshLocationValues(DistrictOption? district, bool updateArea)
    {
        var selected = updateArea ? null : KhuVucComboBox.SelectedItem?.ToString();
        RefreshKhuVucOptions(district, selected);
        UpdateLocationValues(district);
    }

    private void UpdateLocationValues(DistrictOption? district)
    {
        var selectedArea = KhuVucComboBox.SelectedItem?.ToString();
        // Evidence: QC Return_List_Chu_Thich filters by district and province
        // and returns area labels; HA QC rows store those labels comma-delimited.
        List<DistrictOption> districtRows = district is null ? [] : _districts
            .Where(row => row.ProvinceId == district.ProvinceId && row.Name == district.Name)
            .ToList();
        var variant = district is null ? null : string.IsNullOrWhiteSpace(selectedArea)
            ? districtRows.Count == 1 ? districtRows[0] : null
            : districtRows.FirstOrDefault(row => row.Area.Split(',').Any(area => area.Trim() == selectedArea));
        WindZoneValue.Text = variant?.WindZone ?? "—";
        GroundAccelerationValue.Text = variant?.GroundAcceleration ?? "—";
        UpdateSeismicPreview();
        WindPressureValue.Text = variant?.WindPressure ?? "—";
        WindVelocityValue.Text = variant is null ? "—" :
            variant.HasExplicitWindVelocity ? variant.WindVelocity :
            GetWindDefaults(variant.WindZone, variant.Id).Velocity;
    }

    private void RefreshKhuVucOptions(DistrictOption? district, string? selected)
    {
        var options = new List<string>();
        List<DistrictOption> variants = district is null ? [] : _districts
            .Where(row => row.ProvinceId == district.ProvinceId && row.Name == district.Name).ToList();
        if (variants.Count > 1)
        {
            foreach (var row in variants)
                options.AddRange(row.Area.Split(',').Select(part => part.Trim()).Where(part => part.Length > 0));
        }

        var distinctOptions = options.Distinct(StringComparer.Ordinal).ToList();
        KhuVucComboBox.ItemsSource = distinctOptions;
        KhuVucComboBox.Visibility = distinctOptions.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        AllAreasText.Visibility = distinctOptions.Count > 0 ? Visibility.Collapsed : Visibility.Visible;
        if (distinctOptions.Count == 0) return;
        if (string.IsNullOrWhiteSpace(selected))
        {
            KhuVucComboBox.SelectedIndex = -1;
            return;
        }

        KhuVucComboBox.SelectedItem = distinctOptions.FirstOrDefault(option =>
            string.Equals(option, selected, StringComparison.Ordinal));
    }

    private void SoilType_Changed(object sender, RoutedEventArgs e) => MarkProjectModified();

    private void NewFile_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfirmSavePendingChanges())
        {
            return;
        }

        _projectData = CreateNewProjectData();
        _projectPath = null;
        LoadProjectIntoForm(_projectData);
        SetProjectModified(false);
        SetStatus("Đã tạo dữ liệu dự án mới.");
    }

    private void OpenFile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Mở dữ liệu dự án TMT",
            Filter = "Dự án TMT 2023 (*.tmt2023)|*.tmt2023|Tất cả tệp (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true || !ConfirmSavePendingChanges())
        {
            return;
        }

        try
        {
            var data = JsonNode.Parse(File.ReadAllText(dialog.FileName)) as JsonObject
                ?? throw new InvalidDataException("Tệp không chứa một đối tượng SaveData dạng JSON.");
            if (!data.ContainsKey("TinhId") || !data.ContainsKey("HuyenId"))
            {
                throw new InvalidDataException("Tệp thiếu mã tỉnh hoặc mã quận/huyện của SaveData TMT.");
            }

            _projectData = data;
            _projectPath = dialog.FileName;
            LoadProjectIntoForm(data);
            SetProjectModified(false);
            SetStatus($"Đã mở: {Path.GetFileName(_projectPath)}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            MessageBox.Show(this, $"Không mở được tệp dự án.\n{ex.Message}", "HA TTHT — Mở tệp", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_projectPath))
        {
            SaveAs_Click(sender, e);
            return;
        }

        SaveProjectToPath(_projectPath!);
    }

    private void SaveAs_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Lưu dữ liệu dự án TMT",
            Filter = "Dự án TMT 2023 (*.tmt2023)|*.tmt2023|Tất cả tệp (*.*)|*.*",
            DefaultExt = "tmt2023",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = string.IsNullOrWhiteSpace(_projectPath) ? "HA_TTHT.tmt2023" : Path.GetFileName(_projectPath)
        };

        if (dialog.ShowDialog(this) == true)
        {
            SaveProjectToPath(dialog.FileName);
        }
    }

    // TMT tracks the dirty state independently of whether Save As has assigned
    // a path, so a modified new project must also prompt before replacement.
    private bool HasUnsavedChanges() => _isDirty;

    private bool ConfirmSavePendingChanges()
    {
        if (!HasUnsavedChanges())
        {
            return true;
        }

        var answer = MessageBox.Show(
            this,
            "Dữ liệu dự án đã thay đổi. Lưu trước khi tiếp tục?",
            "HA TTHT — Dữ liệu chưa lưu",
            MessageBoxButton.YesNoCancel,
            MessageBoxImage.Warning);

        return answer switch
        {
            MessageBoxResult.Yes => SaveCurrentProject(),
            MessageBoxResult.No => true,
            _ => false
        };
    }

    private bool SaveCurrentProject()
    {
        if (string.IsNullOrWhiteSpace(_projectPath))
        {
            SaveAs_Click(this, new RoutedEventArgs());
            return !_isDirty;
        }

        return SaveProjectToPath(_projectPath!);
    }

    // Matches HA PBC ToastManager.Show: green success toast, top-right, 3 seconds, no input capture.
    private void ShowSaveToast(string message)
    {
        if (Content is not Grid root)
        {
            return;
        }

        // Overlay canvas spans every row and has no desired size, so the toast never pushes menu or toolbar rows.
        var overlay = new Canvas { IsHitTestVisible = false };
        Grid.SetRowSpan(overlay, Math.Max(1, root.RowDefinitions.Count));
        Grid.SetColumnSpan(overlay, Math.Max(1, root.ColumnDefinitions.Count));
        Panel.SetZIndex(overlay, 1000);
        var toast = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(40, 167, 69)),
            CornerRadius = new CornerRadius(4),
            Padding = new Thickness(14, 8, 14, 8),
            Child = new TextBlock { Text = message, Foreground = Brushes.White, FontSize = 13 },
        };
        Canvas.SetRight(toast, 5);
        Canvas.SetTop(toast, 30);
        overlay.Children.Add(toast);
        root.Children.Add(overlay);

        var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            root.Children.Remove(overlay);
        };
        timer.Start();
    }

    private bool SaveProjectToPath(string path)
    {
        try
        {
            _projectData ??= CreateNewProjectData();
            UpdateProjectDataFromForm(_projectData);
            var json = _projectData.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            SaveConfigSnapshot(json);
            _projectPath = path;
            SetProjectModified(false);
            SetStatus($"Đã lưu: {Path.GetFileName(path)}");
            ShowSaveToast("Đã lưu!");
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            MessageBox.Show(this, $"Không lưu được tệp dự án.\n{ex.Message}", "HA TTHT — Lưu tệp", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
    }

    private void SaveConfigSnapshot(string json)
    {
        try
        {
            Directory.CreateDirectory(SharedConfigRoot);
            File.WriteAllText(ConfigPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
        catch (IOException)
        {
            // The shared HA_CONFIG folder can be read-only; the selected project remains saved.
        }
        catch (UnauthorizedAccessException)
        {
            // The shared HA_CONFIG folder can be read-only; the selected project remains saved.
        }
    }

    private JsonObject CreateNewProjectData() => new()
    {
        ["SoftwareVersion"] = 0,
        ["TinhId"] = ProvinceComboBox.SelectedItem is ProvinceOption province ? province.Id : _provinces.FirstOrDefault()?.Id ?? 1,
        ["HuyenId"] = Math.Max(DistrictComboBox.SelectedIndex, 0),
        ["KhuVuc"] = "",
        ["IdHSTamQTDongDat"] = 0,
        ["IsTinhHSTamQTDongDatTheoTang"] = true,
        ["IdSoTang"] = 1,
        ["IsKhongTinhDongDat"] = false,
        ["IdLoaiDat"] = 2,
        ["ListSlab"] = new JsonArray(),
        ["ListWall"] = new JsonArray(),
        ["ListStory"] = new JsonArray(),
        ["ListLiveLoad"] = new JsonArray(),
        ["ListTaiQuyDoi"] = new JsonArray(),
        ["Is4Den8Tang"] = true,
        ["Is9Den24"] = false,
        ["IsTren24"] = false,
        ["IsLoaiA"] = false,
        ["IsLoaiB"] = false,
        ["IsLoaiC"] = true,
        ["IsLoaiD"] = false
    };

    private void LoadProjectIntoForm(JsonObject data)
    {
        _isLoadingProject = true;
        _areaSelectionChanged = false;
        LoadExtensionLoadCaseState(data);
        _slabRows.Clear();
        if (data["ListSlab"] is JsonArray slabs)
        {
            foreach (var slab in slabs.OfType<JsonObject>())
            {
                _slabRows.Add(new SlabRow(slab));
            }
        }
        _wallRows.Clear();
        if (data["ListWall"] is JsonArray walls)
        {
            foreach (var wall in walls.OfType<JsonObject>())
            {
                _wallRows.Add(new WallRow(wall));
            }
        }
        _storyRows.Clear();
        if (data["ListStory"] is JsonArray stories)
        {
            foreach (var story in stories.OfType<JsonObject>())
            {
                _storyRows.Add(new StoryRow(story));
            }
        }
        _liveLoadRows.Clear();
        if (data["ListLiveLoad"] is JsonArray liveLoads)
        {
            foreach (var liveLoad in liveLoads.OfType<JsonObject>())
            {
                _liveLoadRows.Add(new LiveLoadRow(liveLoad));
            }
        }
        _convertedLoadRows.Clear();
        if (data["ListTaiQuyDoi"] is JsonArray convertedLoads)
        {
            foreach (var convertedLoad in convertedLoads.OfType<JsonObject>())
            {
                _convertedLoadRows.Add(new ConvertedLoadRow(convertedLoad));
            }
        }

        var provinceId = ReadInt(data, "TinhId", _provinces.FirstOrDefault()?.Id ?? 1);
        var province = _provinces.FirstOrDefault(option => option.Id == provinceId);
        ProvinceComboBox.SelectedItem = province;

        // TMT binds SelectedIdHuyen to SelectedIndex and saves that value.
        var districtIndex = ReadInt(data, "HuyenId", 0);
        var provinceDistricts = GetDistrictsForProvince(provinceId);
        DistrictComboBox.ItemsSource = provinceDistricts;
        // Evidence: TMT binds HuyenId to SelectedIndex and saves/loads that value.
        if (districtIndex >= 0 && districtIndex < provinceDistricts.Count)
            DistrictComboBox.SelectedIndex = districtIndex;
        RefreshLocationValues(DistrictComboBox.SelectedItem as DistrictOption, updateArea: false);
        var khuVuc = ReadString(data, "KhuVuc");
        RefreshKhuVucOptions(DistrictComboBox.SelectedItem as DistrictOption, khuVuc);

        ImportanceClassComboBox.SelectedIndex = Clamp(ReadInt(data, "IdHSTamQTDongDat", 0), 0, 3);
        var soilType = Clamp(ReadInt(data, "IdLoaiDat", 2), 0, 3);
        SoilTypeA.IsChecked = soilType == 0;
        SoilTypeB.IsChecked = soilType == 1;
        SoilTypeC.IsChecked = soilType == 2;
        SoilTypeD.IsChecked = soilType == 3;
        _isLoadingProject = false;
        UpdateSeismicPreview();
        UpdateWindowTitle();
    }

    private List<DistrictOption> GetDistrictsForProvince(int provinceId) => _districts
        .Where(district => district.ProvinceId == provinceId)
        // Evidence: QC Return_List_Quan_Huyen filters by province, groups by
        // the district-name field, and takes the first row from each source-order group.
        .GroupBy(district => district.Name, StringComparer.Ordinal)
        .Select(group => group.First())
        .ToList();

    private static int ReadInt(JsonObject data, string key, int fallback)
    {
        try
        {
            return data[key]?.GetValue<int>() ?? fallback;
        }
        catch (Exception ex) when (ex is InvalidOperationException or FormatException)
        {
            return fallback;
        }
    }

    private static bool ReadBool(JsonObject data, string key, bool fallback)
    {
        try
        {
            return data[key]?.GetValue<bool>() ?? fallback;
        }
        catch (Exception ex) when (ex is InvalidOperationException or FormatException)
        {
            return fallback;
        }
    }

    private void UpdateProjectDataFromForm(JsonObject data)
    {
        data["SoftwareVersion"] = ReadInt(data, "SoftwareVersion", 0);
        var slabs = new JsonArray();
        foreach (var slab in _slabRows)
        {
            slabs.Add(slab.Data.DeepClone());
        }
        data["ListSlab"] = slabs;
        var walls = new JsonArray();
        foreach (var wall in _wallRows)
        {
            walls.Add(wall.Data.DeepClone());
        }
        data["ListWall"] = walls;
        var stories = new JsonArray();
        foreach (var story in _storyRows)
        {
            stories.Add(story.Data.DeepClone());
        }
        data["ListStory"] = stories;
        var liveLoads = new JsonArray();
        foreach (var liveLoad in _liveLoadRows)
        {
            liveLoads.Add(liveLoad.Data.DeepClone());
        }
        data["ListLiveLoad"] = liveLoads;

        var convertedLoads = new JsonArray();
        foreach (var convertedLoad in _convertedLoadRows)
        {
            convertedLoads.Add(convertedLoad.Data.DeepClone());
        }
        data["ListTaiQuyDoi"] = convertedLoads;
        SaveExtensionLoadCaseState(data);

        if (ProvinceComboBox.SelectedItem is ProvinceOption province)
        {
            data["TinhId"] = province.Id;
        }
        // TMT SaveData.HuyenId is the selected district index.
        data["HuyenId"] = DistrictComboBox.SelectedIndex;
        var khuVuc = KhuVucComboBox.SelectedItem?.ToString() ?? "";
        // The original uses an empty area when no district area list is available.
        if (_areaSelectionChanged || !data.ContainsKey("KhuVuc"))
            data["KhuVuc"] = khuVuc;

        // Keep original SaveData options that the reconstructed form does not expose yet.
        data["IsTinhHSTamQTDongDatTheoTang"] = ReadBool(data, "IsTinhHSTamQTDongDatTheoTang", true);
        data["IdSoTang"] = ReadInt(data, "IdSoTang", 1);
        data["IsKhongTinhDongDat"] = ReadBool(data, "IsKhongTinhDongDat", false);
        data["Is4Den8Tang"] = ReadBool(data, "Is4Den8Tang", true);
        data["Is9Den24"] = ReadBool(data, "Is9Den24", false);
        data["IsTren24"] = ReadBool(data, "IsTren24", false);

        // TMT stores the zero-based ENUM_CAPHAUQUACONGTRINH value directly.
        data["IdHSTamQTDongDat"] = Math.Max(ImportanceClassComboBox.SelectedIndex, 0);
        var soilType = SoilTypeA.IsChecked == true ? 0 : SoilTypeB.IsChecked == true ? 1 : SoilTypeC.IsChecked == true ? 2 : 3;
        data["IdLoaiDat"] = soilType;
        data["IsLoaiA"] = soilType == 0;
        data["IsLoaiB"] = soilType == 1;
        data["IsLoaiC"] = soilType == 2;
        data["IsLoaiD"] = soilType == 3;
    }

    private void MarkProjectModified()
    {
        if (_isLoadingProject)
        {
            return;
        }

        SetProjectModified(true);
    }

    private void SetProjectModified(bool modified)
    {
        _isDirty = modified;
        UpdateWindowTitle();
    }

    private void UpdateWindowTitle()
    {
        var name = string.IsNullOrWhiteSpace(_projectPath) ? "Dự án mới" : Path.GetFileName(_projectPath);
        Title = $"HA TTHT — {name}{(_isDirty ? " *" : "")}";
    }

    private void Excel_Click(object sender, RoutedEventArgs e) => ExportExcelWithOptions();

    private void Pdf_Click(object sender, RoutedEventArgs e) => ExportPdfWithOptions();

    private void ExportExcelWithOptions()
    {
        var options = ShowExportOptions();
        if (options is null)
        {
            return;
        }

        var save = new SaveFileDialog
        {
            Title = "Xuất dữ liệu Excel",
            Filter = "Tệp Excel (*.xlsx)|*.xlsx|Tất cả tệp (*.*)|*.*",
            DefaultExt = "xlsx",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = "10 01 Tai trong.xlsx"
        };
        if (save.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            var template = FindExcelTemplate(options.TemplateFolder);
            if (template is null)
            {
                throw new FileNotFoundException("Không tìm thấy file mẫu Excel trong Assets/Form.");
            }

            if (!ExportExcelWithTemplate(template, save.FileName))
            {
                MessageBox.Show(this, "Không tìm thấy Microsoft Excel để hoàn tất xuất file .xlsx.", "HA TTHT — Xuất Excel", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (options.OpenFile)
            {
                Process.Start(new ProcessStartInfo { FileName = save.FileName, UseShellExecute = true });
            }
            else if (options.OpenFolder)
            {
                Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = $"/select,\"{save.FileName}\"", UseShellExecute = true });
            }

            SetStatus($"Đã xuất Excel: {Path.GetFileName(save.FileName)}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or COMException or InvalidOperationException or System.Reflection.TargetInvocationException)
        {
            MessageBox.Show(this, $"Không xuất được Excel.\n{(ex.InnerException ?? ex).Message}", "HA TTHT — Xuất Excel", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool ExportExcelWithTemplate(string templatePath, string outputPath)
    {
        var excelType = Type.GetTypeFromProgID("Excel.Application");
        if (excelType is null)
        {
            return false;
        }

        object? excel = null;
        object? workbooks = null;
        object? workbook = null;
        object? sheets = null;
        object? sheet = null;
        var workbookClosed = false;
        var excelQuit = false;
        try
        {
            excel = Activator.CreateInstance(excelType);
            if (excel is null)
            {
                return false;
            }

            excelType.InvokeMember("Visible", System.Reflection.BindingFlags.SetProperty, null, excel, new object[] { false });
            excelType.InvokeMember("DisplayAlerts", System.Reflection.BindingFlags.SetProperty, null, excel, new object[] { false });
            workbooks = excelType.InvokeMember("Workbooks", System.Reflection.BindingFlags.GetProperty, null, excel, null);
            workbook = workbooks!.GetType().InvokeMember("Open", System.Reflection.BindingFlags.InvokeMethod, null, workbooks, new object[] { templatePath });
            sheets = workbook!.GetType().InvokeMember("Worksheets", System.Reflection.BindingFlags.GetProperty, null, workbook, null);
            sheet = sheets!.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, sheets, new object[] { 1 });
            WriteExcelRows(sheet!);
            workbook.GetType().InvokeMember("SaveAs", System.Reflection.BindingFlags.InvokeMethod, null, workbook, new object[] { outputPath, 51 });
            workbook.GetType().InvokeMember("Close", System.Reflection.BindingFlags.InvokeMethod, null, workbook, new object[] { false });
            workbookClosed = true;
            excelType.InvokeMember("Quit", System.Reflection.BindingFlags.InvokeMethod, null, excel, null);
            excelQuit = true;
            return File.Exists(outputPath);
        }
        finally
        {
            if (!workbookClosed && workbook is not null)
            {
                TryCloseExcelObject(workbook);
            }
            if (!excelQuit && excel is not null)
            {
                TryQuitExcelObject(excelType, excel);
            }

            foreach (var value in new[] { sheet, sheets, workbook, workbooks, excel })
            {
                ReleaseExcelObject(value);
            }
        }
    }

    private static void TryCloseExcelObject(object workbook)
    {
        try
        {
            workbook.GetType().InvokeMember("Close", System.Reflection.BindingFlags.InvokeMethod, null, workbook, new object[] { false });
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException or System.Reflection.TargetInvocationException)
        {
            // Cleanup must not replace the export exception that caused this path.
        }
    }

    private static void TryQuitExcelObject(Type excelType, object excel)
    {
        try
        {
            excelType.InvokeMember("Quit", System.Reflection.BindingFlags.InvokeMethod, null, excel, null);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException or System.Reflection.TargetInvocationException)
        {
            // Cleanup must not replace the export exception that caused this path.
        }
    }

    private static void ReleaseExcelObject(object? value)
    {
        try
        {
            if (value is not null && Marshal.IsComObject(value))
            {
                Marshal.FinalReleaseComObject(value);
            }
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            // Continue releasing the other Excel COM objects.
        }
    }

    private void WriteExcelRows(object sheet)
    {
        WriteExcelSlabSections(sheet);
        WriteExcelWallSections(sheet);
        var liveLoadEnd = WriteExcelLiveLoadRows(sheet);
        WriteExcelConvertedLoadRows(sheet, liveLoadEnd);
        WriteExcelLocationValues(sheet);
    }

    private void WriteExcelLocationValues(object sheet)
    {
        var province = ProvinceComboBox.SelectedItem as ProvinceOption;
        var district = DistrictComboBox.SelectedItem as DistrictOption;
        var location = $"- Địa điểm xây dựng : {district?.Name}, {province?.Name}";
        SetExcelCell(sheet, 1287, 2, location);
        SetExcelCell(sheet, 1288, 2, $"- Vùng gió : {WindZoneValue.Text}");
        var pressure = $"- Áp lực gió cơ sở W0 : {WindPressureValue.Text} daN/m2";
        SetExcelCell(sheet, 1289, 2, pressure);
        SetExcelCharacterStyle(sheet, 1289, 2, 21, 1, "Subscript");
        SetExcelCharacterStyle(sheet, 1289, 2, pressure.Length, 1, "Superscript");
        SetExcelCell(sheet, 1290, 2, $"- Vận tốc gió cơ sở V3s,50 : {WindVelocityValue.Text} m/s");
        SetExcelCharacterStyle(sheet, 1290, 2, 22, 5, "Subscript");
        SetExcelCell(sheet, 1294, 2, location);
        SetExcelCell(sheet, 1295, 2, $"- Đỉnh gia tốc nền tham chiếu (Agr) : {GroundAccelerationValue.Text}*g m/s2");
        var factor = GetSeismicFactor();
        if (_projectData is not null && ReadBool(_projectData, "IsTinhHSTamQTDongDatTheoTang", true))
        {
            if (ReadBool(_projectData, "IsKhongTinhDongDat", false))
                for (var row = 1293; row <= 1300; row++) SetExcelRowHidden(sheet, row, true);
        }
        var soil = SoilTypeA.IsChecked == true ? "A" : SoilTypeB.IsChecked == true ? "B" : SoilTypeC.IsChecked == true ? "C" : "D";
        SetExcelCell(sheet, 1296, 2, $"- Hệ số tầm quan trọng : {factor}");
        SetExcelCell(sheet, 1297, 2, $"- Loại nền đất : {soil}");
        if (!TryParseCatalogNumber(GroundAccelerationValue.Text, out var acceleration))
            throw new InvalidOperationException("Không xác định được gia tốc nền để xuất báo cáo.");
        var designAcceleration = acceleration * factor;
        SetExcelCell(sheet, 1298, 2, $"- Gia tốc nền thiết kế (Ag) : {Math.Round(designAcceleration, 3)}*g m/s2");
        var (assessment, instruction) = GetSeismicAssessment(designAcceleration);
        SetExcelCell(sheet, 1299, 2, $"- Đánh giá mức độ động đất theo TCVN 9386:2025 : {assessment}");
        SetExcelCell(sheet, 1300, 2, instruction);
        var referenceText = $"- Đỉnh gia tốc nền tham chiếu (Agr) : {GroundAccelerationValue.Text}*g m/s2";
        var designText = $"- Gia tốc nền thiết kế (Ag) : {Math.Round(designAcceleration, 3)}*g m/s2";
        SetExcelCharacterStyle(sheet, 1295, 2, "- Đỉnh gia tốc nền tham chiếu (Agr) : ".Length - 5, 2, "Subscript");
        SetExcelCharacterStyle(sheet, 1295, 2, referenceText.Length, 1, "Superscript");
        SetExcelCharacterStyle(sheet, 1298, 2, "- Gia tốc nền thiết kế (Ag) : ".Length - 4, 1, "Subscript");
        SetExcelCharacterStyle(sheet, 1298, 2, designText.Length, 1, "Superscript");
    }

    private double GetSeismicFactor()
    {
        var factor = new[] { 0.8, 1.0, 1.2, 1.4 }[Clamp(ImportanceFactorComboBox.SelectedIndex, 0, 3)];
        if (_projectData is null || !ReadBool(_projectData, "IsTinhHSTamQTDongDatTheoTang", true)) return factor;
        factor = 0;
        if (ReadBool(_projectData, "Is4Den8Tang", true)) factor = 0.8;
        if (ReadBool(_projectData, "Is9Den24", false)) factor = 1.0;
        if (ReadBool(_projectData, "IsTren24", false)) factor = 1.2;
        return factor;
    }

    private static (string Assessment, string Instruction) GetSeismicAssessment(double designAcceleration) =>
        designAcceleration < 0.04 ? ("Động đất rất yếu (Ag < 0.04*g)", "→ Không cần thiết kế kháng chấn") :
        designAcceleration < 0.08 ? ("Động đất yếu (0.04*g < Ag < 0.08*g)", "→ Chỉ cần áp dụng các giải pháp kháng chấn đã được giảm nhẹ") :
        ("Động đất mạnh (Ag > 0.08*g)", "→ Cần tính toán cấu tạo kháng chấn (Chi tiết xem bảng tính toán kèm theo)");

    private void UpdateSeismicPreview()
    {
        if (SeismicReferencePreview is null || GroundAccelerationValue is null || ImportanceFactorComboBox is null) return;
        var reference = GroundAccelerationValue.Text;
        SeismicReferencePreview.Text = $"- Đỉnh gia tốc nền tham chiếu (Agr) : {reference}*g m/s²";
        if (!TryParseCatalogNumber(reference, out var acceleration))
        {
            SeismicDesignPreview.Text = "- Gia tốc nền thiết kế (Ag) : —";
            SeismicAssessmentPreview.Text = "- Đánh giá mức độ động đất theo TCVN 9386:2025 : —";
            SeismicInstructionPreview.Text = "";
            return;
        }
        var designAcceleration = acceleration * GetSeismicFactor();
        var (assessment, instruction) = GetSeismicAssessment(designAcceleration);
        SeismicDesignPreview.Text = $"- Gia tốc nền thiết kế (Ag) : {Math.Round(designAcceleration, 3)}*g m/s²";
        SeismicAssessmentPreview.Text = $"- Đánh giá mức độ động đất theo TCVN 9386:2025 : {assessment}";
        SeismicInstructionPreview.Text = instruction;
    }

    private void WriteExcelSlabSections(object sheet)
    {
        var rowOffset = 0;
        foreach (var slab in _slabRows)
        {
            var layers = GetLayerRows(slab.Data, "ListVatLieuCauTao").ToList();
            var titleRow = 45 + rowOffset;
            CopyExcelTemplateRow(sheet, 40, titleRow);
            CopyExcelTemplateRow(sheet, 41, titleRow + 1);
            SetExcelCell(sheet, titleRow, 2, slab.Name);

            var standardTotal = 0d;
            var calculatedTotal = 0d;
            for (var i = 0; i < layers.Count; i++)
            {
                var row = titleRow + 2 + i;
                CopyExcelTemplateRow(sheet, 42, row);
                var layer = layers[i];
                var unit = layer["VatLieu"] is JsonObject material ? ReadString(material, "DonVi") : "";
                var unitCode = GetMaterialUnitCode(unit) ?? throw new InvalidOperationException($"Đơn vị vật liệu không hợp lệ: {unit}");
                var isVolumeWeight = unitCode == "1";
                SetExcelCell(sheet, row, 2, i + 1);
                SetExcelCell(sheet, row, 3, GetLayerMaterialName(layer));
                SetExcelCell(sheet, row, 5, isVolumeWeight ? ReadString(layer, "ChieuDay") : "");
                SetExcelCell(sheet, row, 6, isVolumeWeight ? (object)GetLayerMaterialNumber(layer, "TrongLuong") : "");
                SetExcelCell(sheet, row, 7, GetLayerMaterialNumber(layer, "HSDoTinCay"));
                var standard = ReadDouble(layer, "TaiTieuChuan");
                var calculated = ReadDouble(layer, "TaiTinhToan");
                SetExcelCell(sheet, row, 8, standard);
                SetExcelCell(sheet, row, 9, calculated);
                standardTotal += standard;
                calculatedTotal += calculated;
            }

            var totalRow = titleRow + layers.Count + 2;
            CopyExcelTemplateRow(sheet, 43, totalRow);
            SetExcelCell(sheet, totalRow, 8, standardTotal);
            SetExcelCell(sheet, totalRow, 9, calculatedTotal);
            rowOffset += layers.Count + 4;
            var conversionRow = totalRow + 1;
            SetExcelRowVisible(sheet, conversionRow);
            foreach (var load in _convertedLoadRows.Where(load =>
                         (load.NhomTaiTrong is "0" or "Thường xuyên") && load.TenTaiTrong == slab.Name))
            {
                var area = IsConvertedKind(load.DangQuyDoiName, "Diện tích");
                var height = IsConvertedKind(load.DangQuyDoiName, "Chiều cao");
                var width = IsConvertedKind(load.DangQuyDoiName, "Bề rộng");
                if (!area && !height && !width)
                    throw new InvalidOperationException($"Dạng quy đổi không hợp lệ: {load.DangQuyDoiName}");
                var dimension = area ? "diện tích" : height ? "chiều cao" : "chiều rộng";
                var dimensionUnit = area ? "m2" : "m";
                var loadUnit = area ? "kN" : "kN/m";
                var symbol = area ? "Q" : "q";
                var prefix = $"   Quy đổi theo {dimension} với giá trị là {Math.Round(load.GiaTriQuyDoi, 2)} {dimensionUnit}";
                var standard = $"; {symbol}k,t = {Math.Round(load.TaiTieuChuan, 2)} {loadUnit}";
                var calculated = $"{(area ? ";" : ",")} {symbol}d,t = {Math.Round(load.TaiTinhToan, 2)} {loadUnit}";
                SetExcelCell(sheet, conversionRow, 2, prefix + standard + calculated);
                SetExcelCharacterStyle(sheet, conversionRow, 2, prefix.Length + 4, 3, "Subscript");
                SetExcelCharacterStyle(sheet, conversionRow, 2, prefix.Length + standard.Length + 4, 3, "Subscript");
                if (area) SetExcelCharacterStyle(sheet, conversionRow, 2, prefix.Length, 1, "Superscript");
                SetExcelRowVisible(sheet, ++conversionRow);
                rowOffset++;
            }
        }
    }

    private void WriteExcelWallSections(object sheet)
    {
        if (_storyRows.Count == 0) return;
        var rowOffset = 0;
        foreach (var wall in _wallRows)
        {
            var layers = GetLayerRows(wall.Data, "ListVatLieuCauTao").ToList();
            var openingFactors = _storyRows
                .Select(story => story.HSLoMoCua)
                .Distinct()
                .ToList();
            var titleRow = 529 + rowOffset;
            CopyExcelTemplateRow(sheet, 515, titleRow);
            CopyExcelTemplateRow(sheet, 516, titleRow + 1);
            SetExcelCell(sheet, titleRow, 2, wall.Name);

            var standardTotal = 0d;
            var calculatedTotal = 0d;
            for (var i = 0; i < layers.Count; i++)
            {
                var row = titleRow + 2 + i;
                CopyExcelTemplateRow(sheet, 517, row);
                var layer = layers[i];
                var unit = layer["VatLieu"] is JsonObject material ? ReadString(material, "DonVi") : "";
                var unitCode = GetMaterialUnitCode(unit) ?? throw new InvalidOperationException($"Đơn vị vật liệu không hợp lệ: {unit}");
                var isVolumeWeight = unitCode == "1";
                var weight = GetLayerMaterialNumber(layer, "TrongLuong");
                var reliability = GetLayerMaterialNumber(layer, "HSDoTinCay");
                SetExcelCell(sheet, row, 2, i + 1);
                SetExcelCell(sheet, row, 3, GetLayerMaterialName(layer));
                SetExcelCell(sheet, row, 5, isVolumeWeight ? ReadString(layer, "ChieuDay") : "");
                SetExcelCell(sheet, row, 6, isVolumeWeight ? (object)weight : "");
                SetExcelCell(sheet, row, 7, reliability);
                var thicknessText = ReadString(layer, "ChieuDay");
                if (isVolumeWeight && !TryParseCatalogNumber(thicknessText, out _))
                    throw new InvalidOperationException($"Chiều dày vật liệu không hợp lệ: {thicknessText}");
                var thickness = isVolumeWeight && TryParseCatalogNumber(thicknessText, out var parsedThickness) ? parsedThickness : 0d;
                var standard = isVolumeWeight ? weight * thickness / 1000d : weight;
                var calculated = standard * reliability;
                SetExcelCell(sheet, row, 8, standard);
                SetExcelCell(sheet, row, 9, calculated);
                standardTotal += standard;
                calculatedTotal += calculated;
            }

            var totalRow = titleRow + layers.Count + 2;
            CopyExcelTemplateRow(sheet, 518, totalRow);
            SetExcelCell(sheet, totalRow, 8, standardTotal);
            SetExcelCell(sheet, totalRow, 9, calculatedTotal);
            SetExcelRowVisible(sheet, totalRow + 1);

            var openingTitleRow = titleRow + layers.Count + 4;
            CopyExcelTemplateRow(sheet, 520, openingTitleRow);
            var openingHeaderRow = openingTitleRow + 1;
            CopyExcelTemplateRow(sheet, 521, openingHeaderRow);
            for (var i = 0; i < openingFactors.Count; i++)
            {
                var row = openingTitleRow + 2 + i;
                CopyExcelTemplateRow(sheet, 522, row);
                var factor = openingFactors[i];
                SetExcelCell(sheet, row, 2, i + 1);
                SetExcelCell(sheet, row, 3, factor);
                SetExcelCell(sheet, row, 4, standardTotal * factor);
                SetExcelCell(sheet, row, 5, calculatedTotal * factor);
            }

            var lengthTitleRow = openingTitleRow + openingFactors.Count + 3;
            SetExcelRowVisible(sheet, lengthTitleRow - 1);
            CopyExcelTemplateRow(sheet, 524, lengthTitleRow);
            CopyExcelTemplateRange(sheet, "B525:H526", lengthTitleRow + 1);
            SetExcelRowVisible(sheet, lengthTitleRow + 1);
            SetExcelRowVisible(sheet, lengthTitleRow + 2);
            SetExcelRowHeight(sheet, lengthTitleRow + 2, 34);
            for (var i = 0; i < _storyRows.Count; i++)
            {
                var row = lengthTitleRow + 3 + i;
                CopyExcelTemplateRow(sheet, 527, row);
                var story = _storyRows[i];
                var standardPerLength = standardTotal * story.Height / 1000d;
                var calculatedPerLength = calculatedTotal * story.Height / 1000d;
                SetExcelCell(sheet, row, 2, i + 1);
                SetExcelCell(sheet, row, 3, story.Height);
                SetExcelCell(sheet, row, 4, story.HSLoMoCua);
                SetExcelCell(sheet, row, 5, standardPerLength);
                SetExcelCell(sheet, row, 6, calculatedPerLength);
                SetExcelCell(sheet, row, 7, standardPerLength * story.HSLoMoCua);
                SetExcelCell(sheet, row, 8, calculatedPerLength * story.HSLoMoCua);
            }
            SetExcelRowVisible(sheet, lengthTitleRow + 3 + _storyRows.Count);

            rowOffset += layers.Count + openingFactors.Count + _storyRows.Count + 12;
        }
    }

    private int WriteExcelLiveLoadRows(object sheet)
    {
        if (_liveLoadRows.Count == 0) return 0;
        var row = 913;
        var index = 0;
        CopyExcelTemplateRow(sheet, 895, row);
        foreach (var group in _liveLoadRows.OrderBy(load => load.ID).GroupBy(load => load.ID))
        {
            if (group.Key < 0 || group.Key > 9)
                throw new InvalidOperationException($"Loại hoạt tải không hợp lệ: {group.Key}");
            CopyExcelTemplateRow(sheet, 896 + group.Key, ++row);
            foreach (var liveLoad in group)
            {
            CopyExcelTemplateRow(sheet, 906, ++row);
            SetExcelCell(sheet, row, 2, ++index);
            SetExcelCell(sheet, row, 3, liveLoad.TenKhuVuc);
            SetExcelCell(sheet, row, 4, liveLoad.PhanLoai);
            SetExcelCell(sheet, row, 6, liveLoad.TaiPhanBoTieuChuan);
            SetExcelCell(sheet, row, 7, liveLoad.HSDoTinCay);
            SetExcelCell(sheet, row, 8, liveLoad.PhanDaiHan);
            SetExcelCell(sheet, row, 9, liveLoad.TaiPhanBoTinhToan);
            var nameLines = (int)Math.Ceiling(liveLoad.TenKhuVuc.Length / 30d);
            var typeLines = (int)Math.Ceiling(liveLoad.PhanLoai.Length / 15d);
            var lines = Math.Max(nameLines, typeLines);
            if (lines > 1) SetExcelRowHeight(sheet, row, 18 + 16 * (lines - 1));
            if (nameLines > 1) SetExcelCellWrap(sheet, row, 3);
            if (typeLines > 1) SetExcelCellWrap(sheet, row, 4);
            }
        }
        return row;
    }

    private void WriteExcelConvertedLoadRows(object sheet, int liveLoadEnd)
    {
        var headerRow = liveLoadEnd + 1;
        SetExcelRowVisible(sheet, headerRow);
        if (!_convertedLoadRows.Any(load => load.NhomTaiTrong is "1" or "Tạm thời")) return;
        CopyExcelTemplateRow(sheet, 908, headerRow + 1);
        CopyExcelTemplateRow(sheet, 909, headerRow + 2);
        var outputIndex = 0;
        for (var i = 0; i < _convertedLoadRows.Count; i++)
        {
            var converted = _convertedLoadRows[i];
            if (converted.NhomTaiTrong is not ("1" or "Tạm thời")) continue;
            var row = headerRow + 3 + outputIndex++;
            CopyExcelTemplateRow(sheet, 910, row);
            var loadCase = converted.Data["LoadCase"] as JsonObject;
            var kind = converted.DangQuyDoiName;
            var isArea = IsConvertedKind(kind, "Diện tích");
            var isWidth = IsConvertedKind(kind, "Bề rộng");
            var isHeight = IsConvertedKind(kind, "Chiều cao");
            if (!isArea && !isWidth && !isHeight)
                throw new InvalidOperationException($"Dạng quy đổi không hợp lệ: {kind}");
            var unit = isArea ? "m²" : "m";
            SetExcelCell(sheet, row, 2, outputIndex);
            var areaName = ReadString(loadCase ?? new JsonObject(), "TenKhuVuc");
            var category = ReadString(loadCase ?? new JsonObject(), "PhanLoai");
            if (string.IsNullOrWhiteSpace(areaName)) areaName = converted.TenTaiTrong;
            if (string.IsNullOrWhiteSpace(category)) category = converted.NhomTaiTrong;
            SetExcelCell(sheet, row, 3, areaName);
            SetExcelCell(sheet, row, 4, category);
            SetExcelCell(sheet, row, 6, kind);
            var loadUnit = unit == "m²" ? "kN" : "kN/m";
            SetExcelCell(sheet, row, 7, $"{Math.Round(converted.GiaTriQuyDoi, 2)} {unit}");
            SetExcelCell(sheet, row, 8, $"{Math.Round(converted.TaiTieuChuan, 2)} {loadUnit}");
            SetExcelCell(sheet, row, 9, $"{Math.Round(converted.TaiTinhToan, 2)} {loadUnit}");
            var standardText = $"{Math.Round(converted.TaiTieuChuan, 2)} {loadUnit}";
            var calculatedText = $"{Math.Round(converted.TaiTinhToan, 2)} {loadUnit}";
            var lines = new[] { (int)Math.Ceiling(areaName.Length / 30d), (int)Math.Ceiling(category.Length / 15d),
                (int)Math.Ceiling(standardText.Length / 8d), (int)Math.Ceiling(calculatedText.Length / 8d) }.Max();
            if (lines > 1)
            {
                SetExcelRowHeight(sheet, row, 18 + 16 * (lines - 1));
                for (var column = 3; column <= 9; column++) SetExcelCellWrap(sheet, row, column);
            }
        }
    }

    private static IEnumerable<JsonObject> GetLayerRows(JsonObject owner, string key) =>
        owner[key] is JsonArray layers ? layers.OfType<JsonObject>() : [];

    private static string GetLayerMaterialName(JsonObject layer) =>
        layer["VatLieu"] is JsonObject material ? ReadString(material, "Name") : "";

    private static double GetLayerMaterialNumber(JsonObject layer, string key) =>
        layer["VatLieu"] is JsonObject material ? ReadDouble(material, key) : 0;

    private static void SetExcelCell(object sheet, int row, int column, object? value)
    {
        var cells = sheet.GetType().InvokeMember("Cells", System.Reflection.BindingFlags.GetProperty, null, sheet, null);
        object? cell = null;
        try
        {
            cell = cells!.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, cells, new object[] { row, column });
            cell!.GetType().InvokeMember("Value", System.Reflection.BindingFlags.SetProperty, null, cell, new[] { value ?? string.Empty });
        }
        finally
        {
            if (cell is not null && Marshal.IsComObject(cell)) Marshal.FinalReleaseComObject(cell);
            if (cells is not null && Marshal.IsComObject(cells)) Marshal.FinalReleaseComObject(cells);
        }
    }

    private static void SetExcelCharacterStyle(object sheet, int row, int column, int start, int length, string property)
    {
        object? cells = null;
        object? cell = null;
        object? characters = null;
        object? font = null;
        try
        {
            cells = sheet.GetType().InvokeMember("Cells", System.Reflection.BindingFlags.GetProperty, null, sheet, null);
            cell = cells!.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, cells, new object[] { row, column });
            characters = cell!.GetType().InvokeMember("Characters", System.Reflection.BindingFlags.GetProperty, null, cell, new object[] { start, length });
            font = characters!.GetType().InvokeMember("Font", System.Reflection.BindingFlags.GetProperty, null, characters, null);
            font!.GetType().InvokeMember(property, System.Reflection.BindingFlags.SetProperty, null, font, new object[] { true });
        }
        finally
        {
            ReleaseExcelObject(font);
            ReleaseExcelObject(characters);
            ReleaseExcelObject(cell);
            ReleaseExcelObject(cells);
        }
    }

    private static void SetExcelCellWrap(object sheet, int row, int column)
    {
        object? cells = null;
        object? cell = null;
        try
        {
            cells = sheet.GetType().InvokeMember("Cells", System.Reflection.BindingFlags.GetProperty, null, sheet, null);
            cell = cells!.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, cells, new object[] { row, column });
            cell!.GetType().InvokeMember("WrapText", System.Reflection.BindingFlags.SetProperty, null, cell, new object[] { true });
        }
        finally
        {
            ReleaseExcelObject(cell);
            ReleaseExcelObject(cells);
        }
    }

    private static void CopyExcelTemplateRow(object sheet, int sourceRow, int targetRow)
    {
        CopyExcelTemplateRange(sheet, $"B{sourceRow}:I{sourceRow}", targetRow);
        SetExcelRowVisible(sheet, targetRow);
        if (sourceRow is 40 or 515) SetExcelRowHeight(sheet, targetRow, 22);
        if (sourceRow is 41 or 516 or 521 or 895 or 909) SetExcelRowHeight(sheet, targetRow, 34);
    }

    private static void CopyExcelTemplateRange(object sheet, string address, int targetRow)
    {
        var range = sheet.GetType().InvokeMember("Range", System.Reflection.BindingFlags.GetProperty, null, sheet, new object[] { address });
        var cells = sheet.GetType().InvokeMember("Cells", System.Reflection.BindingFlags.GetProperty, null, sheet, null);
        object? source = null;
        object? target = null;
        try
        {
            source = range;
            target = cells!.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, cells, new object[] { targetRow, 2 });
            source!.GetType().InvokeMember("Copy", System.Reflection.BindingFlags.InvokeMethod, null, source, new[] { target });
        }
        finally
        {
            ReleaseExcelObject(target);
            ReleaseExcelObject(source);
            ReleaseExcelObject(cells);
        }
    }

    private static void SetExcelRowVisible(object sheet, int row) => SetExcelRowHidden(sheet, row, false);

    private static void SetExcelRowHeight(object sheet, int row, double height)
    {
        object? rows = null;
        object? target = null;
        try
        {
            rows = sheet.GetType().InvokeMember("Rows", System.Reflection.BindingFlags.GetProperty, null, sheet, null);
            target = rows!.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, rows, new object[] { row });
            target!.GetType().InvokeMember("RowHeight", System.Reflection.BindingFlags.SetProperty, null, target, new object[] { (object)height });
        }
        finally
        {
            ReleaseExcelObject(target);
            ReleaseExcelObject(rows);
        }
    }

    private static void SetExcelRowHidden(object sheet, int row, bool hidden)
    {
        object? rows = null;
        object? target = null;
        try
        {
            rows = sheet.GetType().InvokeMember("Rows", System.Reflection.BindingFlags.GetProperty, null, sheet, null);
            target = rows!.GetType().InvokeMember("Item", System.Reflection.BindingFlags.GetProperty, null, rows, new object[] { row });
            target!.GetType().InvokeMember("Hidden", System.Reflection.BindingFlags.SetProperty, null, target, new object[] { hidden });
        }
        finally
        {
            ReleaseExcelObject(target);
            ReleaseExcelObject(rows);
        }
    }

    private void ExportPdfWithOptions()
    {
        var options = ShowExportOptions();
        if (options is null)
        {
            return;
        }

        var save = new SaveFileDialog
        {
            Title = "Xuất báo cáo PDF",
            Filter = "Tệp PDF (*.pdf)|*.pdf|Tất cả tệp (*.*)|*.*",
            DefaultExt = "pdf",
            AddExtension = true,
            OverwritePrompt = true,
            FileName = "10 01 Tai trong.pdf"
        };
        if (save.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            var template = FindExcelTemplate(options.TemplateFolder);
            if (template is null)
            {
                throw new FileNotFoundException("Không tìm thấy file mẫu Excel trong Assets/Form.");
            }

            if (!ExportPdfWithExcel(template, save.FileName))
            {
                MessageBox.Show(this, "Không tìm thấy Microsoft Excel để xuất PDF theo mẫu.", "HA TTHT — Xuất PDF", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (options.OpenFile)
            {
                Process.Start(new ProcessStartInfo { FileName = save.FileName, UseShellExecute = true });
            }
            else if (options.OpenFolder)
            {
                Process.Start(new ProcessStartInfo { FileName = "explorer.exe", Arguments = $"/select,\"{save.FileName}\"", UseShellExecute = true });
            }

            SetStatus($"Đã xuất PDF: {Path.GetFileName(save.FileName)}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or COMException or InvalidOperationException or System.Reflection.TargetInvocationException)
        {
            MessageBox.Show(this, $"Không xuất được PDF.\n{(ex.InnerException ?? ex).Message}", "HA TTHT — Xuất PDF", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private ExportOptions? ShowExportOptions()
    {
        var templateRoot = Path.Combine(AssetsRoot, "Form");
        var folders = Directory.Exists(templateRoot)
            ? Directory.GetDirectories(templateRoot)
                .Select(Path.GetFileName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Cast<string>()
                .ToList()
            : new List<string>();
        if (folders.Count == 0)
        {
            MessageBox.Show(this, "Không tìm thấy thư mục mẫu Excel trong Assets/Form.", "HA TTHT — Tuỳ chọn xuất", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }

        var folder = new ComboBox
        {
            Height = 30,
            ItemsSource = folders,
            SelectedIndex = Math.Max(0, Math.Min(_exportDialogState.SelectedIndex, folders.Count - 1)),
            Margin = new Thickness(7, 0, 6, 0)
        };
        var openFile = CreateExportOptionRadioButton("Mở file sau khi Export", _exportDialogState.OpenFile);
        var openFolder = CreateExportOptionRadioButton("Mở thư mục chứa file sau khi Export", _exportDialogState.OpenFolder);
        var result = (ExportOptions?)null;
        var dialog = CreateCompactDialog("Tuỳ chọn", 280, 260);

        var ok = new Button { Content = "OK", Width = 65, Height = 30, Padding = new Thickness(0), FontSize = 12, IsDefault = true, Background = new SolidColorBrush(Color.FromRgb(50, 108, 243)), Foreground = Brushes.White, BorderThickness = new Thickness(0), Margin = new Thickness(0, 0, 20, 0) };
        var cancel = new Button { Content = "Thoát", Width = 65, Height = 30, Padding = new Thickness(0), FontSize = 12, IsCancel = true, Background = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromRgb(50, 108, 243)), Foreground = new SolidColorBrush(Color.FromRgb(50, 108, 243)), BorderThickness = new Thickness(1) };
        ok.Click += (_, _) =>
        {
            _exportDialogState.SelectedIndex = Math.Max(folder.SelectedIndex, 0);
            _exportDialogState.OpenFile = openFile.IsChecked == true;
            _exportDialogState.OpenFolder = openFolder.IsChecked == true;
            result = new ExportOptions(folder.SelectedItem?.ToString() ?? folders[0], _exportDialogState.OpenFile, _exportDialogState.OpenFolder);
            dialog.DialogResult = true;
        };

        folder.SelectionChanged += (_, _) => _exportDialogState.SelectedIndex = Math.Max(folder.SelectedIndex, 0);
        openFile.Checked += (_, _) =>
        {
            _exportDialogState.OpenFile = true;
            _exportDialogState.OpenFolder = false;
        };
        openFolder.Checked += (_, _) =>
        {
            _exportDialogState.OpenFile = false;
            _exportDialogState.OpenFolder = true;
        };

        var templateGrid = new Grid();
        templateGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        templateGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(58) });
        templateGrid.Children.Add(folder);
        folder.Width = 180;
        folder.HorizontalAlignment = HorizontalAlignment.Left;
        folder.Margin = new Thickness(5, 0, 0, 0);
        folder.FontSize = 12;
        folder.Foreground = new SolidColorBrush(Color.FromRgb(30, 30, 30));
        folder.Background = new SolidColorBrush(Color.FromRgb(250, 250, 250));
        folder.BorderBrush = new SolidColorBrush(Color.FromRgb(200, 200, 200));
        folder.BorderThickness = new Thickness(1);
        folder.Padding = new Thickness(4, 0, 4, 0);
        var browse = new Button { Width = 32, Height = 32, Padding = new Thickness(0), BorderThickness = new Thickness(0), Background = Brushes.Transparent, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 0, 0, 0), ToolTip = "Mở thư mục chứa file mẫu", Content = new Image { Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(Path.Combine(AppContext.BaseDirectory, "Assets/icons/folder-48.png"))), Stretch = Stretch.Uniform } };
        browse.Click += (_, _) => Process.Start(new ProcessStartInfo { FileName = Path.Combine(AssetsRoot, "Form"), UseShellExecute = true });
        Grid.SetColumn(browse, 1);
        templateGrid.Children.Add(browse);

        var group = new Border
        {
            Margin = new Thickness(6, 5, 6, 0),
            BorderThickness = new Thickness(1),
            BorderBrush = new SolidColorBrush(Color.FromRgb(22, 160, 93)),
            Background = Brushes.White,
            CornerRadius = new CornerRadius(4),
            ClipToBounds = true
        };
        var groupBody = new Grid();
        groupBody.RowDefinitions.Add(new RowDefinition { Height = new GridLength(21) });
        groupBody.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var groupHeader = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(24, 160, 95)),
            Child = new TextBlock
            {
                Text = "Tuỳ chọn mẫu Excel",
                Foreground = Brushes.White,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            }
        };
        Grid.SetRow(groupHeader, 0);
        groupBody.Children.Add(groupHeader);
        var fields = new Grid { Margin = new Thickness(0, 2, 0, 4) };
        fields.RowDefinitions.Add(new RowDefinition { Height = new GridLength(42) });
        fields.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });
        fields.RowDefinitions.Add(new RowDefinition { Height = new GridLength(35) });
        Grid.SetRow(templateGrid, 0);
        fields.Children.Add(templateGrid);
        Grid.SetRow(openFile, 1);
        Grid.SetRow(openFolder, 2);
        fields.Children.Add(openFile);
        fields.Children.Add(openFolder);
        Grid.SetRow(fields, 1);
        groupBody.Children.Add(fields);
        group.Child = groupBody;

        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        var body = new Grid();
        body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(150) });
        body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
        Grid.SetRow(group, 0);
        Grid.SetRow(buttons, 1);
        body.Children.Add(group);
        body.Children.Add(buttons);
        dialog.ContentHost.Child = body;
        dialog.ShowDialog();
        return result;
    }

    private static RadioButton CreateExportOptionRadioButton(string content, bool isChecked)
    {
        var button = new RadioButton
        {
            Content = content,
            IsChecked = isChecked,
            Margin = new Thickness(5, 0, 0, 0),
            Foreground = new SolidColorBrush(Color.FromRgb(30, 30, 30)),
            FontSize = 12,
            VerticalContentAlignment = VerticalAlignment.Center
        };

        var root = new FrameworkElementFactory(typeof(StackPanel));
        root.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
        root.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);

        var mark = new FrameworkElementFactory(typeof(Grid));
        mark.SetValue(FrameworkElement.WidthProperty, 16d);
        mark.SetValue(FrameworkElement.HeightProperty, 16d);
        mark.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);

        var ring = new FrameworkElementFactory(typeof(Ellipse));
        ring.Name = "RadioRing";
        ring.SetValue(Shape.FillProperty, Brushes.White);
        ring.SetValue(Shape.StrokeProperty, new SolidColorBrush(Color.FromRgb(175, 175, 175)));
        ring.SetValue(Shape.StrokeThicknessProperty, 1d);
        mark.AppendChild(ring);

        var dot = new FrameworkElementFactory(typeof(Ellipse));
        dot.Name = "RadioDot";
        dot.SetValue(FrameworkElement.WidthProperty, 8d);
        dot.SetValue(FrameworkElement.HeightProperty, 8d);
        dot.SetValue(Shape.FillProperty, new SolidColorBrush(Color.FromRgb(50, 108, 243)));
        dot.SetValue(FrameworkElement.VisibilityProperty, Visibility.Collapsed);
        mark.AppendChild(dot);
        root.AppendChild(mark);

        var label = new FrameworkElementFactory(typeof(ContentPresenter));
        label.SetValue(ContentPresenter.ContentSourceProperty, "Content");
        label.SetValue(FrameworkElement.MarginProperty, new Thickness(7, 0, 0, 0));
        label.SetValue(FrameworkElement.VerticalAlignmentProperty, VerticalAlignment.Center);
        root.AppendChild(label);

        var template = new ControlTemplate(typeof(RadioButton)) { VisualTree = root };
        var checkedTrigger = new Trigger { Property = ToggleButton.IsCheckedProperty, Value = true };
        checkedTrigger.Setters.Add(new Setter(Shape.StrokeProperty, new SolidColorBrush(Color.FromRgb(50, 108, 243)), "RadioRing"));
        checkedTrigger.Setters.Add(new Setter(FrameworkElement.VisibilityProperty, Visibility.Visible, "RadioDot"));
        template.Triggers.Add(checkedTrigger);
        button.Template = template;
        return button;
    }

    private string? FindExcelTemplate(string folderName)
    {
        var folder = Path.Combine(AssetsRoot, "Form", folderName);
        return Directory.Exists(folder)
            ? Directory.EnumerateFiles(folder, "*.xlsx", SearchOption.TopDirectoryOnly).FirstOrDefault()
            : null;
    }

    private bool ExportPdfWithExcel(string templatePath, string pdfPath)
    {
        var excelType = Type.GetTypeFromProgID("Excel.Application");
        if (excelType is null)
        {
            return false;
        }

        object? excel = null;
        object? workbooks = null;
        object? workbook = null;
        var workbookClosed = false;
        var excelQuit = false;
        var workbookPath = Path.Combine(Path.GetTempPath(), $"HA_TTHT_{Guid.NewGuid():N}.xlsx");
        try
        {
            if (!ExportExcelWithTemplate(templatePath, workbookPath)) return false;
            excel = Activator.CreateInstance(excelType);
            if (excel is null)
            {
                return false;
            }

            excelType.InvokeMember("Visible", System.Reflection.BindingFlags.SetProperty, null, excel, new object[] { false });
            excelType.InvokeMember("ScreenUpdating", System.Reflection.BindingFlags.SetProperty, null, excel, new object[] { false });
            excelType.InvokeMember("DisplayAlerts", System.Reflection.BindingFlags.SetProperty, null, excel, new object[] { false });
            workbooks = excelType.InvokeMember("Workbooks", System.Reflection.BindingFlags.GetProperty, null, excel, null);
            var workbooksType = workbooks!.GetType();
            workbook = workbooksType.InvokeMember("Open", System.Reflection.BindingFlags.InvokeMethod, null, workbooks, new object[] { workbookPath });
            workbook.GetType().InvokeMember("ExportAsFixedFormat", System.Reflection.BindingFlags.InvokeMethod, null, workbook, new object[] { 0, pdfPath });
            workbook.GetType().InvokeMember("Close", System.Reflection.BindingFlags.InvokeMethod, null, workbook, new object[] { false });
            workbookClosed = true;
            excelType.InvokeMember("Quit", System.Reflection.BindingFlags.InvokeMethod, null, excel, null);
            excelQuit = true;
            return File.Exists(pdfPath);
        }
        finally
        {
            if (!workbookClosed && workbook is not null)
            {
                TryCloseExcelObject(workbook);
            }
            if (!excelQuit && excel is not null)
            {
                TryQuitExcelObject(excelType, excel);
            }

            foreach (var value in new[] { workbook, workbooks, excel })
            {
                ReleaseExcelObject(value);
            }
            try
            {
                if (File.Exists(workbookPath)) File.Delete(workbookPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Keep any export error intact if the temporary workbook is locked.
            }
        }
    }

    private CompactDialog CreateCompactDialog(string title, double width, double height)
    {
        var dialog = new CompactDialog(this, title, width, height);
        return dialog;
    }

    private static void ShowStoryValidationWarning(Window owner, string title, string message)
    {
        var dialog = new CompactDialog(owner, title, 390, 155)
        {
            WindowStartupLocation = WindowStartupLocation.CenterOwner
        };
        var ok = new Button
        {
            Content = "OK",
            IsDefault = true,
            IsCancel = true,
            Style = (Style)Application.Current.FindResource("TmtConstructionButton"),
            Background = new SolidColorBrush(Color.FromRgb(50, 108, 243)),
            Foreground = Brushes.White,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 16, 0, 0)
        };
        ok.Click += (_, _) => dialog.Close();
        var content = new StackPanel { Margin = new Thickness(20) };
        content.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });
        content.Children.Add(ok);
        dialog.ContentHost.Child = content;
        dialog.ShowDialog();
    }

    private void WallLoadSummary_Click(object sender, RoutedEventArgs e)
    {
        var summaryGrid = BuildWallLoadSummaryGrid();
        var dialog = new Window
        {
            Title = "vSummay_WallLoad",
            Owner = this,
            SizeToContent = SizeToContent.WidthAndHeight,
            Height = Double.NaN,
            MinWidth = 300,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
            AllowsTransparency = true,
            Topmost = true,
            Background = Brushes.Transparent
        };

        var frame = new Border
        {
            Background = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(56, 142, 60)),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(5)
        };
        var content = new Grid();
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(80) });

        var titleBar = new Border
        {
            Background = new SolidColorBrush(Color.FromRgb(56, 142, 60)),
            CornerRadius = new CornerRadius(3, 3, 0, 0),
            Padding = new Thickness(9, 0, 4, 0)
        };
        var titleLayout = new DockPanel();
        var closeTitle = new Button
        {
            Content = "×",
            Width = 26,
            Height = 24,
            Padding = new Thickness(0),
            Foreground = Brushes.White,
            Background = Brushes.Transparent,
            BorderThickness = new Thickness(0),
            FontSize = 18,
            VerticalContentAlignment = VerticalAlignment.Center
        };
        closeTitle.Click += (_, _) => dialog.Close();
        DockPanel.SetDock(closeTitle, Dock.Right);
        titleLayout.Children.Add(closeTitle);
        titleLayout.Children.Add(new Image
        {
            Width = 18,
            Height = 18,
            Margin = new Thickness(10, 0, 0, 0),
            Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(Path.Combine(AssetsRoot, "icon.ico"), UriKind.Absolute))
        });
        titleLayout.Children.Add(new TextBlock
        {
            Text = "Tổng hợp giá trị tải trọng tường",
            Foreground = Brushes.White,
            VerticalAlignment = VerticalAlignment.Center,
            FontSize = 12
        });
        titleBar.Child = titleLayout;
        titleBar.MouseLeftButtonDown += (_, _) => dialog.DragMove();
        Grid.SetRow(titleBar, 0);
        content.Children.Add(titleBar);

        var summaryFrame = new Border
        {
            MinHeight = 200,
            Margin = new Thickness(11, 10, 11, 5),
            BorderBrush = new SolidColorBrush(Color.FromRgb(215, 224, 234)),
            BorderThickness = new Thickness(1),
            Background = Brushes.White,
            Child = new ScrollViewer
            {
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = summaryGrid
            }
        };
        var topMost = new CheckBox
        {
            Content = "Nổi lên trên tất cả các ứng dụng",
            Margin = new Thickness(11, 0, 0, 3),
            VerticalAlignment = VerticalAlignment.Top,
            FontSize = 12,
            IsChecked = true
        };
        topMost.Checked += (_, _) => dialog.Topmost = true;
        topMost.Unchecked += (_, _) => dialog.Topmost = false;
        var summaryBody = new StackPanel();
        summaryBody.Children.Add(summaryFrame);
        summaryBody.Children.Add(topMost);
        Grid.SetRow(summaryBody, 1);
        content.Children.Add(summaryBody);
        var close = new Button
        {
            Content = "Đóng cửa sổ",
            Width = 78,
            Height = 32,
            Background = new SolidColorBrush(Color.FromRgb(240, 45, 55)),
            Foreground = Brushes.White,
            BorderThickness = new Thickness(0),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Bottom,
            IsCancel = true
        };
        close.Click += (_, _) => dialog.Close();
        var footer = new Grid();
        footer.Children.Add(close);
        Grid.SetRow(footer, 2);
        content.Children.Add(footer);

        frame.Child = content;
        dialog.Content = frame;
        dialog.ShowDialog();
    }

    private Grid BuildWallLoadSummaryGrid()
    {
        var grid = new Grid { Margin = new Thickness(5) };
        var stories = _storyRows.ToList();
        var walls = _wallRows.ToList();
        if (stories.Count == 0 || walls.Count == 0)
        {
            return grid;
        }

        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(105) });
        foreach (var _ in stories)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(78) });
        }

        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(30) });
        foreach (var _ in walls)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(50) });
        }

        AddSummaryCell(grid, "Tường", 0, 0, true);
        for (var storyIndex = 0; storyIndex < stories.Count; storyIndex++)
        {
            AddSummaryCell(grid, $"Tầng {storyIndex + 1}\n{stories[storyIndex].Height:0.##} mm", storyIndex + 1, 0, true);
        }

        for (var wallIndex = 0; wallIndex < walls.Count; wallIndex++)
        {
            var wall = walls[wallIndex];
            AddSummaryCell(grid, wall.Name, 0, wallIndex + 1, false);
            var wallLoad = GetWallSurfaceLoad(wall.Data);
            for (var storyIndex = 0; storyIndex < stories.Count; storyIndex++)
            {
                var story = stories[storyIndex];
                var standard = wallLoad * story.Height / 1000d;
                var calculated = standard * story.HSLoMoCua;
                AddSummaryCell(grid, $"{standard:0.##}\n{calculated:0.##}", storyIndex + 1, wallIndex + 1, false, calculated > 0 ? Color.FromRgb(30, 30, 30) : Color.FromRgb(150, 150, 150));
            }
        }

        return grid;
    }

    private static void AddSummaryCell(Grid grid, string text, int column, int row, bool header, Color? foreground = null)
    {
        var border = new Border
        {
            BorderBrush = new SolidColorBrush(Color.FromRgb(225, 225, 225)),
            BorderThickness = new Thickness(0, 0, 1, 1),
            Background = header ? new SolidColorBrush(Color.FromRgb(245, 245, 245)) : Brushes.White,
            Padding = new Thickness(4, 2, 4, 2)
        };
        border.Child = new TextBlock
        {
            Text = text,
            TextWrapping = TextWrapping.Wrap,
            TextAlignment = header ? TextAlignment.Center : TextAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            Foreground = new SolidColorBrush(foreground ?? (header ? Color.FromRgb(30, 30, 30) : Color.FromRgb(30, 30, 30))),
            FontWeight = header ? FontWeights.SemiBold : FontWeights.Normal,
            FontSize = 11
        };
        Grid.SetColumn(border, column);
        Grid.SetRow(border, row);
        grid.Children.Add(border);
    }

    private static double GetWallSurfaceLoad(JsonObject wall)
    {
        if (wall["ListVatLieuCauTao"] is not JsonArray layers)
        {
            return 0;
        }

        var result = 0d;
        foreach (var layer in layers.OfType<JsonObject>())
        {
            if (layer["VatLieu"] is not JsonObject material)
            {
                continue;
            }

            var weight = ReadDouble(material, "TrongLuong");
            var unit = ReadString(material, "DonVi");
            var unitCode = GetMaterialUnitCode(unit);
            if (unitCode is null)
            {
                continue;
            }
            if (unitCode == "2")
            {
                result += weight;
                continue;
            }

            var thicknessText = ReadString(layer, "ChieuDay");
            if (TryParseStoryNumber(thicknessText, out var thickness))
                result += weight * thickness / 1000d;
        }

        return result;
    }

    private void MaterialSettings_Click(object sender, RoutedEventArgs e) => EditMaterialCatalog();
    private void LiveLoadSettings_Click(object sender, RoutedEventArgs e) => EditLiveLoadCatalog();

    private void ImportMaterials_Click(object sender, RoutedEventArgs e)
    {
        var open = new OpenFileDialog { Filter = "Material Files  (*.txt)|*.txt", Multiselect = false, CheckFileExists = true };
        if (open.ShowDialog(this) != true) return;
        var answer = MessageBox.Show(this,
            "Phần mềm sẽ khởi động lại để hoàn tất quá trình nhập dữ liệu", "Xác nhận", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        if (!ValidateCatalogFile(open.FileName, "Material Custom.txt"))
        {
            MessageBox.Show(this, "Tệp không có dòng dữ liệu đúng định dạng danh mục TMT.", "HA TTHT — Nhập danh mục", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        try
        {
            Directory.CreateDirectory(AssetsRoot);
            File.Copy(open.FileName, Path.Combine(AssetsRoot, "Material Custom.txt"), true);
            var executable = Process.GetCurrentProcess().MainModule?.FileName;
            if (string.IsNullOrWhiteSpace(executable)) throw new InvalidOperationException("Không xác định được đường dẫn ứng dụng.");
            Process.Start(executable);
            Application.Current.Shutdown();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            MessageBox.Show(this, $"Không nhập được danh mục.\n{ex.Message}", "HA TTHT — Nhập danh mục", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private void ExportMaterials_Click(object sender, RoutedEventArgs e)
    {
        var save = new SaveFileDialog { Filter = "Material Files  (*.txt)|*.txt", AddExtension = true, OverwritePrompt = true };
        if (save.ShowDialog(this) != true) return;
        try
        {
            var customPath = Path.Combine(AssetsRoot, "Material Custom.txt");
            if (File.Exists(customPath))
                File.Copy(customPath, save.FileName, true);
            else if (File.Exists(Path.Combine(AssetsRoot, "Material Custom.mat")))
                File.WriteAllLines(save.FileName, _materialCatalog.Select((m, index) => string.Join("$", (index + 1).ToString(CultureInfo.InvariantCulture), m.Name, m.Weight.ToString("G", CultureInfo.InvariantCulture), m.UnitCode, m.Reliability.ToString("G", CultureInfo.InvariantCulture))), new UTF8Encoding(false));
            else
                throw new FileNotFoundException("Không tìm thấy danh mục vật liệu tùy chỉnh.");
            SetStatus($"Đã xuất danh mục: {Path.GetFileName(save.FileName)}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, $"Không xuất được danh mục.\n{ex.Message}", "HA TTHT — Xuất danh mục", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private void ImportLiveLoads_Click(object sender, RoutedEventArgs e)
    {
        var open = new OpenFileDialog { Filter = "Danh mục hoạt tải (*.lld)|*.lld", Multiselect = false, CheckFileExists = true };
        if (open.ShowDialog(this) != true) return;
        var answer = HandyControl.Controls.MessageBox.Show(this,
            "Phần mềm sẽ khởi động lại để hoàn tất quá trình nhập dữ liệu", "Xác nhận", MessageBoxButton.YesNoCancel);
        if (answer != MessageBoxResult.Yes) return;
        if (!ValidateCatalogFile(open.FileName, "Live Load Custom.lld"))
        {
            MessageBox.Show(this, "Tệp không có dòng dữ liệu đúng định dạng danh mục TMT.", "HA TTHT — Nhập danh mục", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        try
        {
            Directory.CreateDirectory(AssetsRoot);
            File.Copy(open.FileName, Path.Combine(AssetsRoot, "Live Load Custom.lld"), true);
            var executable = Process.GetCurrentProcess().MainModule?.FileName;
            if (string.IsNullOrWhiteSpace(executable)) throw new InvalidOperationException("Không xác định được đường dẫn ứng dụng.");
            Process.Start(executable);
            Application.Current.Shutdown();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            MessageBox.Show(this, $"Không nhập được danh mục.\n{ex.Message}", "HA TTHT — Nhập danh mục", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private void ExportLiveLoads_Click(object sender, RoutedEventArgs e)
    {
        LoadLiveLoadCatalog();
        SaveCatalogFile("Danh mục hoạt tải (*.lld)|*.lld", "Live Load.lld", _customLiveLoadCatalog.Select((x, i) => new LiveLoadEditorRow(x).ToLine(i + 1)));
    }

    private static bool ValidateCatalogFile(string path, string assetName)
    {
        var hasMaterialRows = false;
        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.TrimStart('\uFEFF');
            var fields = line.Split('$');
            if (assetName.StartsWith("Material", StringComparison.Ordinal))
            {
                if (fields.Length != 5 || !int.TryParse(fields[0], out _) || string.IsNullOrWhiteSpace(fields[1]) || fields[3] is not ("1" or "2") || !TryParseCatalogNumber(fields[2], out _) || !TryParseCatalogNumber(fields[4], out _)) return false;
                hasMaterialRows = true;
            }
            else
            {
                if (fields.Length != 8 || !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out _) ||
                    !TryParseCatalogNumber(fields[4], out _) || !TryParseCatalogNumber(fields[5], out _) ||
                    !TryParseCatalogNumber(fields[6], out _) || !TryParseCatalogNumber(fields[7], out _)) return false;
                hasMaterialRows = true;
            }
        }
        return hasMaterialRows;
    }

    private void SaveCatalogFile(string filter, string suggestedName, IEnumerable<string> rows)
    {
        var save = new SaveFileDialog { Filter = filter, AddExtension = true, OverwritePrompt = true, FileName = suggestedName };
        if (save.ShowDialog(this) != true) return;
        try { File.WriteAllLines(save.FileName, rows, new UTF8Encoding(false)); SetStatus($"Đã xuất danh mục: {Path.GetFileName(save.FileName)}"); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { MessageBox.Show(this, $"Không xuất được danh mục.\n{ex.Message}", "HA TTHT — Xuất danh mục", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void EditMaterialCatalog()
    {
        var rows = new ObservableCollection<MaterialOption>(_materialCatalog);
        var grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, ItemsSource = rows, Margin = new Thickness(5), Background = Brushes.White, BorderThickness = new Thickness(0), GridLinesVisibility = DataGridGridLinesVisibility.None, RowHeaderWidth = 60, SelectionMode = DataGridSelectionMode.Extended, HeadersVisibility = DataGridHeadersVisibility.All, RowHeight = 30, ColumnHeaderHeight = 30 };
        ApplyDialogGridStyle(grid);
        grid.Columns.Add(new DataGridTextColumn { Header = "Tên vật liệu", Binding = new Binding(nameof(MaterialOption.Name)), Width = new DataGridLength(300) });
        grid.Columns.Add(new DataGridTextColumn { Header = "Trọng lượng đơn vị", Binding = new Binding(nameof(MaterialOption.Weight)), Width = new DataGridLength(120) });
        grid.Columns.Add(new DataGridTextColumn { Header = "Đơn vị", Binding = new Binding(nameof(MaterialOption.Unit)), Width = new DataGridLength(80) });
        grid.Columns.Add(new DataGridTextColumn { Header = "Hệ số độ tin cậy", Binding = new Binding(nameof(MaterialOption.Reliability)) { StringFormat = "{0:N2}" }, Width = new DataGridLength(110) });
        grid.LoadingRow += (_, e) => e.Row.Header = (e.Row.GetIndex() + 1).ToString(CultureInfo.CurrentCulture);
        var dialog = new Window { Title = "Thiết lập vật liệu", Owner = this, Width = 700, Height = 500, ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterScreen, ShowInTaskbar = false };
        dialog.Resources.MergedDictionaries.Add(new HandyControl.Themes.ThemeResources());
        dialog.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/HandyControl;component/Themes/Theme.xaml", UriKind.Absolute)
        });
        grid.ClearValue(Control.BackgroundProperty);
        grid.ClearValue(Control.BorderThicknessProperty);
        grid.ClearValue(DataGrid.RowHeightProperty);
        grid.ClearValue(DataGrid.ColumnHeaderHeightProperty);
        grid.ClearValue(DataGrid.GridLinesVisibilityProperty);
        grid.Style = (Style)dialog.FindResource("DataGrid.Small");
        HandyControl.Controls.DataGridAttach.SetShowRowNumber(grid, true);
        Button IconButton(string file, string tooltip) => new() { Width = 25, Height = 25, Margin = new Thickness(6, 0, 0, 0), ToolTip = tooltip, BorderThickness = new Thickness(0), Background = new ImageBrush(new System.Windows.Media.Imaging.BitmapImage(new Uri(Path.Combine(AssetsRoot, "icons", file), UriKind.Absolute))) };
        var add = IconButton("add-48.png", "Thêm");
        var remove = IconButton("cancel-48.png", "Xóa");
        var edit = IconButton("edit-96.png", "Chỉnh sửa");
        var library = IconButton("library-96.png", "Thư viện");
        add.Margin = new Thickness(10, 0, 0, 0);
        library.Margin = new Thickness(0);
        var ok = LoadCaseButton("OK", isDefault: true);
        ok.HorizontalAlignment = HorizontalAlignment.Center;
        MaterialOption? Prompt(MaterialOption item)
        {
            var edited = PromptMaterialEdit(new MaterialLayerRow(CreateMaterialLayer(item)), dialog);
            if (edited is null || (edited.Unit != "kN/m³" && edited.Unit != "kN/m²")) return null;
            return new MaterialOption(item.Id, edited.Name, edited.Weight, edited.Unit == "kN/m³" ? "1" : "2", edited.Unit, edited.Reliability);
        }
        bool IsUsed(MaterialOption item) => _slabRows.Select(x => x.Data).Concat(_wallRows.Select(x => x.Data))
            .SelectMany(x => GetLayerRows(x, "ListVatLieuCauTao"))
            .Any(x => x["VatLieu"] is JsonObject m && ReadString(m, "Name") == item.Name && ReadDouble(m, "TrongLuong") == item.Weight && ReadDouble(m, "HSDoTinCay") == item.Reliability && ReadString(m, "DonVi") == item.Unit);
        void EditSelected()
        {
            if (grid.SelectedItem is not MaterialOption item) return;
            var replacement = Prompt(item);
            if (replacement is not null)
            {
                if (ReplaceMaterialReferences(item, replacement)) MarkProjectModified();
                rows[rows.IndexOf(item)] = replacement;
            }
        }
        // Evidence: TMT vmHieuChinhVatLieu initializes a new material weight to 2.5
        // and reliability to 1.1 before the editor opens.
        add.Click += (_, _) => { var item = Prompt(new MaterialOption(0, "", 2.5, "1", "kN/m³", 1.1)); if (item is not null) rows.Add(item); };
        edit.Click += (_, _) => EditSelected();
        grid.MouseDoubleClick += (_, _) => EditSelected();
        remove.Click += (_, _) => { foreach (var item in grid.SelectedItems.Cast<MaterialOption>().ToList()) { if (IsUsed(item)) { MessageBox.Show(dialog, $"Vật liệu đang được sử dụng: {item.Name}", "Thiết lập vật liệu", MessageBoxButton.OK, MessageBoxImage.Warning); continue; } rows.Remove(item); } };
        library.Click += (_, _) => { foreach (var item in SelectMaterialLibrary(dialog)) if (!rows.Any(x => x.Name == item.Name && x.Weight == item.Weight && x.Unit == item.Unit && x.Reliability == item.Reliability)) rows.Add(item); };
        ok.Click += (_, _) => dialog.DialogResult = true;
        var toolbar = new StackPanel { Orientation = Orientation.Horizontal, Height = 40, VerticalAlignment = VerticalAlignment.Top };
        toolbar.Children.Add(add); toolbar.Children.Add(remove); toolbar.Children.Add(edit);
        toolbar.Children.Add(new HandyControl.Controls.Divider { MaxHeight = 25, Orientation = Orientation.Vertical });
        toolbar.Children.Add(library);
        var panel = new Grid();
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(40) });
        panel.RowDefinitions.Add(new RowDefinition());
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
        Grid.SetRow(toolbar, 0);
        Grid.SetRow(grid, 1);
        Grid.SetRow(ok, 2);
        ok.VerticalAlignment = VerticalAlignment.Center;
        panel.Children.Add(toolbar);
        panel.Children.Add(grid);
        panel.Children.Add(ok);
        dialog.Content = panel;
        if (dialog.ShowDialog() != true) return;
        try { SaveCustomMaterials(rows.Select((item, index) => item with { Id = index + 1 })); LoadMaterialCatalog(); SetStatus("Đã lưu danh mục vật liệu trong Assets."); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { MessageBox.Show(this, $"Không lưu được danh mục vật liệu.\n{ex.Message}", "Thiết lập vật liệu", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private void SaveCustomMaterials(IEnumerable<MaterialOption> items)
    {
        var path = Path.Combine(AssetsRoot, "Material Custom.txt");
        var rows = items.Select(m => string.Join("$", m.Id.ToString(CultureInfo.InvariantCulture), m.Name, m.Weight.ToString("G", CultureInfo.InvariantCulture), m.UnitCode, m.Reliability.ToString("G", CultureInfo.InvariantCulture)));
        File.WriteAllLines(path, rows, new UTF8Encoding(false));
    }

    private bool ReplaceMaterialReferences(MaterialOption oldMaterial, MaterialOption replacement)
    {
        var changed = false;
        foreach (var owner in _slabRows.Select(row => row.Data).Concat(_wallRows.Select(row => row.Data)))
        {
            foreach (var layer in GetLayerRows(owner, "ListVatLieuCauTao"))
            {
                if (layer["VatLieu"] is not JsonObject material || !SameMaterial(material, oldMaterial)) continue;
                ApplyMaterialToLayer(layer, replacement);
                changed = true;
            }
        }

        if (!changed) return false;
        foreach (var converted in _convertedLoadRows)
        {
            if (!IsRegularConvertedGroup(ReadString(converted.Data, "NhomTaiTrong"))) continue;
            var slab = _slabRows.FirstOrDefault(row => row.Name == ReadString(converted.Data, "TenTaiTrong"));
            if (slab is null) continue;
            var totals = GetSlabTotals(slab.Data);
            converted.Data["LoadCase"] = slab.Data.DeepClone();
            converted.Data["TaiTieuChuanTrenDienTich"] = totals.Standard;
            converted.Data["TaiTinhToanTrenDienTich"] = totals.Calculated;
            var factor = ReadDouble(converted.Data, "GiaTriQuyDoi");
            converted.Data["TaiTieuChuan"] = totals.Standard * factor;
            converted.Data["TaiTinhToan"] = totals.Calculated * factor;
        }
        return true;
    }

    private static bool SameMaterial(JsonObject material, MaterialOption option) =>
        ReadString(material, "Name") == option.Name &&
        ReadDouble(material, "TrongLuong").Equals(option.Weight) &&
        ReadString(material, "DonVi") == option.Unit &&
        ReadDouble(material, "HSDoTinCay").Equals(option.Reliability);

    private static void ApplyMaterialToLayer(JsonObject layer, MaterialOption option)
    {
        var material = layer["VatLieu"] as JsonObject ?? new JsonObject();
        material["Name"] = option.Name;
        material["TrongLuong"] = option.Weight;
        material["DonVi"] = option.Unit;
        material["HSDoTinCay"] = option.Reliability;
        layer["VatLieu"] = material;
        var standard = option.Weight;
        if (option.Unit == "kN/m³" && TryParseStoryNumber(ReadString(layer, "ChieuDay"), out var thickness))
            standard = option.Weight * thickness / 1000d;
        layer["TaiTieuChuan"] = standard;
        layer["TaiTinhToan"] = standard * option.Reliability;
    }

    private void RefreshConvertedLoadsForSlab(string previousName, string currentName, JsonObject slab)
    {
        var totals = GetSlabTotals(slab);
        foreach (var converted in _convertedLoadRows)
        {
            if (!IsRegularConvertedGroup(ReadString(converted.Data, "NhomTaiTrong"))) continue;
            var loadName = ReadString(converted.Data, "TenTaiTrong");
            var sourceName = converted.Data["LoadCase"] is JsonObject source
                ? ReadString(source, "Name")
                : ReadString(converted.Data, "LoadCase");
            if (loadName != previousName && sourceName != previousName && loadName != currentName && sourceName != currentName) continue;

            converted.Data["TenTaiTrong"] = currentName;
            converted.Data["LoadCase"] = slab.DeepClone();
            converted.Data["TaiTieuChuanTrenDienTich"] = totals.Standard;
            converted.Data["TaiTinhToanTrenDienTich"] = totals.Calculated;
            var factor = ReadDouble(converted.Data, "GiaTriQuyDoi");
            converted.Data["TaiTieuChuan"] = totals.Standard * factor;
            converted.Data["TaiTinhToan"] = totals.Calculated * factor;
        }
    }

    private void EditLiveLoadCatalog()
    {
        SelectLiveLoadFromCatalog();
        LoadLiveLoadCatalog();
    }

    private Window CreateCatalogEditor<T>(string title, ObservableCollection<T> rows, (string Header, string Property)[] columns, Action addRow, Action? addFromLibrary = null)
    {
        var grid = new DataGrid { AutoGenerateColumns = false, CanUserAddRows = false, ItemsSource = rows, Margin = new Thickness(5), MinHeight = 300, Background = Brushes.White, BorderThickness = new Thickness(0), GridLinesVisibility = DataGridGridLinesVisibility.None, RowHeaderWidth = 0, RowHeight = 30, ColumnHeaderHeight = 30 };
        foreach (var column in columns) grid.Columns.Add(new DataGridTextColumn { Header = column.Header, Binding = new Binding(column.Property) { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.LostFocus }, Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        Button CatalogIcon(string file, string tooltip, double leftMargin) => new()
        {
            Width = 25,
            Height = 25,
            Margin = new Thickness(leftMargin, 0, 0, 0),
            ToolTip = tooltip,
            BorderThickness = new Thickness(0),
            Background = new ImageBrush(new System.Windows.Media.Imaging.BitmapImage(new Uri(Path.Combine(AssetsRoot, "icons", file), UriKind.Absolute)))
        };
        var add = CatalogIcon("add-48.png", "Thêm", 10);
        var remove = CatalogIcon("cancel-48.png", "Xóa", 6);
        var save = new Button { Content = "OK", IsDefault = true, Width = 65, Height = 28, Padding = new Thickness(0), Margin = new Thickness(10, 0, 6, 0) };
        var cancel = new Button { Content = "Thoát", IsCancel = true, Width = 65, Height = 28, Padding = new Thickness(0) };
        var library = CatalogIcon("library-96.png", "Thư viện", 0);
        var dialog = new Window { Title = title, Owner = this, Width = 960, Height = 500, ResizeMode = ResizeMode.CanResize, WindowStartupLocation = WindowStartupLocation.CenterScreen, ShowInTaskbar = false };
        add.Click += (_, _) => addRow();
        remove.Click += (_, _) => { if (grid.SelectedItem is T selected) rows.Remove(selected); };
        library.Click += (_, _) => addFromLibrary?.Invoke();
        save.Click += (_, _) => { grid.CommitEdit(DataGridEditingUnit.Cell, true); grid.CommitEdit(DataGridEditingUnit.Row, true); dialog.DialogResult = true; };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 0, 12, 12) };
        buttons.Children.Add(add); buttons.Children.Add(remove); if (addFromLibrary is not null) buttons.Children.Add(library); buttons.Children.Add(save); buttons.Children.Add(cancel);
        var panel = new DockPanel(); DockPanel.SetDock(buttons, Dock.Bottom); panel.Children.Add(buttons); panel.Children.Add(grid); dialog.Content = panel;
        return dialog;
    }

    private List<MaterialOption> SelectMaterialLibrary(Window owner) => SelectCatalogRows("Thư viện vật liệu mặc định", _defaultMaterialCatalog, nameof(MaterialOption.Name), owner);
    private List<LiveLoadRow> SelectLiveLoadLibrary(Window owner) => SelectCatalogRows("Thư viện tải trọng", _defaultLiveLoadCatalog, nameof(LiveLoadRow.DisplayText), owner);

    private List<T> SelectCatalogRows<T>(string title, IReadOnlyList<T> options, string displayMemberPath, Window owner)
    {
        if (options.Count == 0) return [];
        var isMaterial = typeof(T) == typeof(MaterialOption);
        var list = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, HeadersVisibility = DataGridHeadersVisibility.All, RowHeaderWidth = isMaterial ? 60 : 0, RowHeight = 30, ColumnHeaderHeight = 30, GridLinesVisibility = DataGridGridLinesVisibility.None, Background = Brushes.White, BorderThickness = new Thickness(0), ItemsSource = options, SelectionMode = DataGridSelectionMode.Extended, MinWidth = isMaterial ? 760 : 1040, MinHeight = 300, Margin = new Thickness(5) };
        if (!isMaterial) ApplyDialogGridStyle(list);
        if (isMaterial)
        {
            list.Columns.Add(new DataGridTextColumn { Header = "Tên vật liệu", Binding = new Binding(nameof(MaterialOption.Name)), Width = 300 });
            list.Columns.Add(new DataGridTextColumn { Header = "Trọng lượng đơn vị", Binding = new Binding(nameof(MaterialOption.Weight)), Width = 120 });
            list.Columns.Add(new DataGridTextColumn { Header = "Đơn vị", Binding = new Binding(nameof(MaterialOption.Unit)), Width = 80 });
            list.Columns.Add(new DataGridTextColumn { Header = "Hệ số độ tin cậy", Binding = new Binding(nameof(MaterialOption.Reliability)) { StringFormat = "{0:N2}" }, Width = 110 });
        }
        else if (typeof(T) == typeof(LiveLoadRow))
        {
            list.Columns.Add(new DataGridTextColumn { Header = "Khu vực", Binding = new Binding(nameof(LiveLoadRow.TenKhuVuc)), Width = new DataGridLength(6, DataGridLengthUnitType.Star) });
            list.Columns.Add(new DataGridTextColumn { Header = "Phân loại", Binding = new Binding(nameof(LiveLoadRow.PhanLoai)), Width = new DataGridLength(4, DataGridLengthUnitType.Star) });
            list.Columns.Add(new DataGridTextColumn { Header = "qₖ,ₜ (kN/m²)", Binding = new Binding(nameof(LiveLoadRow.TaiPhanBoTieuChuan)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
            list.Columns.Add(new DataGridTextColumn { Header = "γf", Binding = new Binding(nameof(LiveLoadRow.HSDoTinCay)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
            list.Columns.Add(new DataGridTextColumn { Header = "η", Binding = new Binding(nameof(LiveLoadRow.PhanDaiHan)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
            list.Columns.Add(new DataGridTextColumn { Header = "qᵈ,ₜ (kN/m²)", Binding = new Binding(nameof(LiveLoadRow.TaiPhanBoTinhToan)), Width = new DataGridLength(2, DataGridLengthUnitType.Star) });
        }
        var add = LoadCaseButton("Thêm", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        var dialog = new Window { Title = title, Owner = owner, Width = isMaterial ? 800 : 1100, Height = isMaterial ? 450 : 500, ResizeMode = isMaterial ? ResizeMode.NoResize : ResizeMode.CanResize, WindowStartupLocation = WindowStartupLocation.CenterScreen, ShowInTaskbar = false };
        if (isMaterial)
        {
            // TMT's Application.xaml loads these exact HandyControl resources;
            // scope them to this dialog to avoid changing unrelated windows.
            dialog.Resources.MergedDictionaries.Add(new HandyControl.Themes.ThemeResources());
            dialog.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/HandyControl;component/Themes/Theme.xaml", UriKind.Absolute)
            });
            list.ClearValue(Control.BackgroundProperty);
            list.ClearValue(Control.BorderThicknessProperty);
            list.ClearValue(DataGrid.RowHeightProperty);
            list.ClearValue(DataGrid.ColumnHeaderHeightProperty);
            list.ClearValue(DataGrid.GridLinesVisibilityProperty);
            list.ClearValue(FrameworkElement.MinWidthProperty);
            list.ClearValue(FrameworkElement.MinHeightProperty);
            list.Style = (Style)dialog.FindResource("DataGrid.Small");
            HandyControl.Controls.DataGridAttach.SetShowRowNumber(list, true);
            add.ClearValue(FrameworkElement.HeightProperty);
            add.ClearValue(Control.PaddingProperty);
            add.ClearValue(Control.BackgroundProperty);
            add.ClearValue(Control.ForegroundProperty);
            add.Style = (Style)dialog.FindResource("ButtonPrimary");
            cancel.ClearValue(FrameworkElement.HeightProperty);
            cancel.ClearValue(Control.PaddingProperty);
            cancel.ClearValue(Control.BackgroundProperty);
            cancel.Style = (Style)dialog.FindResource(typeof(Button));
            cancel.BorderBrush = new SolidColorBrush(Color.FromRgb(0x32, 0x6C, 0xF3));
        }
        add.Click += (_, _) => { if (list.SelectedItems.Count > 0) dialog.DialogResult = true; };
        if (isMaterial)
        {
            // Evidence: TMT 2023 material-library handler copies selected rows into
            // the manager list; the current route requires at least one selection.
            list.MouseDoubleClick += (_, e) =>
            {
                if (e.OriginalSource is DependencyObject source &&
                    ItemsControl.ContainerFromElement(list, source) is DataGridRow && list.SelectedItems.Count > 0)
                {
                    dialog.DialogResult = true;
                    e.Handled = true;
                }
            };
        }
        var buttons = new Grid { Height = 52 };
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(add, 0); add.HorizontalAlignment = HorizontalAlignment.Right;
        Grid.SetColumn(cancel, 1); cancel.HorizontalAlignment = HorizontalAlignment.Left;
        buttons.Children.Add(add); buttons.Children.Add(cancel);
        var panel = new Grid();
        panel.RowDefinitions.Add(new RowDefinition());
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
        Grid.SetRow(list, 0); Grid.SetRow(buttons, 1);
        panel.Children.Add(list); panel.Children.Add(buttons); dialog.Content = panel;
        return dialog.ShowDialog() == true ? list.SelectedItems.Cast<T>().ToList() : [];
    }

    private void ExportExcelCsv()
    {
        var dialog = new SaveFileDialog
        {
            Title = "Xuất dữ liệu mở bằng Excel",
            Filter = "Excel CSV (*.csv)|*.csv|Tất cả tệp (*.*)|*.*",
            DefaultExt = "csv",
            AddExtension = true,
            FileName = "HA_TTHT.csv",
            OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        var lines = new List<string>
        {
            "Nhóm;Tên;Chi tiết 1;Chi tiết 2;Giá trị 1;Giá trị 2;Giá trị 3"
        };
        lines.AddRange(_slabRows.Select(s => JoinCsv(s.Name, "Sàn", "", "", "", "")));
        lines.AddRange(_wallRows.Select(w => JoinCsv(w.Name, "Tường", "", "", "", "")));
        lines.AddRange(_storyRows.Select(s => JoinCsv("Tầng", "", "", "", s.Height, s.HSLoMoCua, "")));
        lines.AddRange(_liveLoadRows.Select(l => JoinCsv(l.KyHieuKhuVuc, l.TenKhuVuc, l.PhanLoai, "Hoạt tải", l.TaiPhanBoTieuChuan, l.HSDoTinCay, l.TaiPhanBoTinhToan)));
        lines.AddRange(_convertedLoadRows.Select(l => JoinCsv(l.NhomTaiTrong, l.TenTaiTrong, l.LoadCaseName, l.DangQuyDoiName, l.GiaTriQuyDoi, l.TaiTieuChuan, l.TaiTinhToan)));
        File.WriteAllLines(dialog.FileName, lines, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        SetStatus($"Đã xuất dữ liệu Excel: {Path.GetFileName(dialog.FileName)}");
    }

    private static string Csv(object? value)
    {
        var text = Convert.ToString(value, CultureInfo.CurrentCulture) ?? "";
        return text.IndexOf(';') >= 0 || text.IndexOf('"') >= 0 || text.IndexOf('\r') >= 0 || text.IndexOf('\n') >= 0
            ? $"\"{text.Replace("\"", "\"\"")}\""
            : text;
    }

    private static string JoinCsv(params object?[] values) => string.Join(";", values.Select(Csv));

    private static int Clamp(int value, int min, int max) => Math.Max(min, Math.Min(max, value));

    private static bool IsFinite(double value) => !double.IsNaN(value) && !double.IsInfinity(value);

    private void OpenAssets_Click(object sender, RoutedEventArgs e)
    {
        var templateRoot = Path.Combine(AssetsRoot, "Form");
        Directory.CreateDirectory(templateRoot);
        Process.Start(new ProcessStartInfo { FileName = templateRoot, UseShellExecute = true });
        SetStatus("Đã mở thư mục chứa mẫu file Excel.");
    }

    private void About_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "HA TTHT\nForm chính khử nhiễu từ TMT 2023\n\nCác luồng đọc, ghi và danh mục đang dùng dữ liệu trong Assets.",
            "HA TTHT",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        if (!HasUnsavedChanges())
        {
            ShutdownApplication();
            return;
        }

        var answer = ShowExitConfirmation("Bạn có muốn lưu dự án trước khi thoát không?");

        if (answer == MessageBoxResult.Cancel)
        {
            return;
        }

        if (answer == MessageBoxResult.Yes)
        {
            if (!SaveCurrentProject())
            {
                return;
            }
        }

        _skipClosingPrompt = true;
        ShutdownApplication();
    }

    private void MainWindow_Closing(object? sender, CancelEventArgs e)
    {
        if (_skipClosingPrompt || !HasUnsavedChanges()) return;

        var answer = ShowExitConfirmation("Bạn có muốn lưu dự án trước khi thoát không?");
        if (answer == MessageBoxResult.Cancel)
        {
            e.Cancel = true;
            return;
        }

        if (answer == MessageBoxResult.Yes && !SaveCurrentProject())
            e.Cancel = true;
    }

    private MessageBoxResult ShowExitConfirmation(string message)
    {
        var dialog = CreateCompactDialog("Xác nhận", 390, 155);
        dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var result = MessageBoxResult.Cancel;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
        var style = (Style)Application.Current.FindResource("TmtConstructionButton");
        Button AddChoice(string label, MessageBoxResult choice)
        {
            var button = new Button { Content = label, Style = style, Width = 85, Margin = new Thickness(8, 0, 0, 0) };
            button.Click += (_, _) => { result = choice; dialog.DialogResult = true; };
            buttons.Children.Add(button);
            return button;
        }
        var save = AddChoice("Lưu", MessageBoxResult.Yes);
        save.Background = new SolidColorBrush(Color.FromRgb(50, 108, 243));
        save.Foreground = Brushes.White;
        AddChoice("Không lưu", MessageBoxResult.No);
        AddChoice("Hủy", MessageBoxResult.Cancel).IsCancel = true;
        var content = new StackPanel { Margin = new Thickness(20) };
        content.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });
        content.Children.Add(buttons);
        dialog.ContentHost.Child = content;
        dialog.ShowDialog();
        return result;
    }

    private void ShutdownApplication()
    {
        Application.Current.Shutdown();
    }

    private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.Source == MainTabs && MainTabs.SelectedItem is TabItem tab)
        {
            SetStatus($"Đã chọn: {tab.Header}");
        }
    }

    private sealed record ProvinceOption(int Id, string Name)
    {
        public override string ToString() => Name;
    }

    private sealed record ExportOptions(string TemplateFolder, bool OpenFile, bool OpenFolder);

    private sealed class ExportDialogState
    {
        public int SelectedIndex { get; set; }
        public bool OpenFile { get; set; } = true;
        public bool OpenFolder { get; set; }
    }

    private sealed record DistrictOption(
        int Id,
        int ProvinceId,
        string Name,
        string Area,
        string WindZone,
        string GroundAcceleration,
        string WindPressure,
        string WindVelocity,
        bool HasExplicitWindVelocity = false)
    {
        public override string ToString() => Name;
    }

    private sealed record MaterialOption(int Id, string Name, double Weight, string UnitCode, string Unit, double Reliability);

    private sealed class MaterialEditorRow
    {
        public int Id { get; private set; }
        public string Name { get; set; } = "";
        public string Weight { get; set; } = "2.5";
        public string Unit { get; set; } = "kN/m³";
        public string Reliability { get; set; } = "1.1";
        public MaterialEditorRow() { }
        public MaterialEditorRow(MaterialOption item) { Id = item.Id; Name = item.Name; Weight = item.Weight.ToString("G", CultureInfo.InvariantCulture); Unit = item.Unit; Reliability = item.Reliability.ToString("G", CultureInfo.InvariantCulture); }
        public MaterialOption ToOption(int fallbackId)
        {
            TryParseCatalogNumber(Weight, out var weight);
            TryParseCatalogNumber(Reliability, out var reliability);
            return new MaterialOption(Id > 0 ? Id : fallbackId, Name.Trim(), weight, GetMaterialUnitCode(Unit) ?? "", Unit, reliability);
        }
    }

    private sealed class LiveLoadEditorRow
    {
        public int Id { get; private set; }
        public string Code { get; set; } = "";
        public string Area { get; set; } = "";
        public string Category { get; set; } = "";
        public string Standard { get; set; } = "0";
        public string Reliability { get; set; } = "0";
        public string LongTerm { get; set; } = "0";
        public string Calculated { get; set; } = "0";
        public bool HasId { get; private set; }
        public LiveLoadEditorRow() { }
        public LiveLoadEditorRow(LiveLoadRow item)
        {
            Id = item.ID;
            HasId = true;
            Code = item.KyHieuKhuVuc; Area = item.TenKhuVuc; Category = item.PhanLoai;
            Standard = item.TaiPhanBoTieuChuan.ToString("G", CultureInfo.InvariantCulture);
            Reliability = item.HSDoTinCay.ToString("G", CultureInfo.InvariantCulture);
            LongTerm = item.PhanDaiHan.ToString("G", CultureInfo.InvariantCulture);
            Calculated = item.TaiPhanBoTinhToan.ToString("G", CultureInfo.InvariantCulture);
        }
        public string ToLine(int id)
        {
            TryParseCatalogNumber(Standard, out var standard); TryParseCatalogNumber(Reliability, out var reliability);
            TryParseCatalogNumber(LongTerm, out var longTerm); TryParseCatalogNumber(Calculated, out var calculated);
            return string.Join("$", (HasId ? Id : id).ToString(CultureInfo.InvariantCulture), Code, Area, Category, standard.ToString("G", CultureInfo.InvariantCulture), reliability.ToString("G", CultureInfo.InvariantCulture), longTerm.ToString("G", CultureInfo.InvariantCulture), calculated.ToString("G", CultureInfo.InvariantCulture));
        }
    }

    private sealed record ConvertedLoadChoice(string Name, double Standard, double Calculated, JsonObject LoadCase)
    {
        public override string ToString() => Name;
    }

    private sealed record MaterialLayerRow(JsonObject Data)
    {
        public string Name => Data["VatLieu"] is JsonObject material ? ReadString(material, "Name") : "";
        public string Unit => Data["VatLieu"] is JsonObject material ? ReadString(material, "DonVi") : "";
        public string Thickness => ReadString(Data, "ChieuDay");
        public double Weight => Data["VatLieu"] is JsonObject material ? ReadDouble(material, "TrongLuong") : 0;
        public double Reliability => Data["VatLieu"] is JsonObject material ? ReadDouble(material, "HSDoTinCay") : 0;
        public double StandardLoad => ReadDouble(Data, "TaiTieuChuan");
        public double CalculatedLoad => ReadDouble(Data, "TaiTinhToan");
    }

    // Rows raise PropertyChanged like the original PropertyChangedBase view models, so the list refreshes on edit.
    private abstract class DataRow(JsonObject data) : INotifyPropertyChanged
    {
        public JsonObject Data { get; } = data;

        public event PropertyChangedEventHandler? PropertyChanged;

        // Empty property name tells WPF that every bound property changed.
        public void Refresh() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string.Empty));
    }

    private sealed class SlabRow(JsonObject data) : DataRow(data)
    {
        public string Name => Data["Name"]?.GetValue<string>() ?? "";
    }

    private sealed class WallRow(JsonObject data) : DataRow(data)
    {
        public string Name => Data["Name"]?.GetValue<string>() ?? "";
    }

    private sealed class StoryRow(JsonObject data) : DataRow(data)
    {
        public double Height => ReadDouble(Data, "Height");
        public double HSLoMoCua => ReadDouble(Data, "HSLoMoCua");
    }

    private sealed record LiveLoadRow(JsonObject Data)
    {
        public int ID => ReadInt(Data, "ID", 0);
        public string KyHieuKhuVuc => ReadString(Data, "KyHieuKhuVuc");
        public string TenKhuVuc => ReadString(Data, "TenKhuVuc");
        public string PhanLoai => ReadString(Data, "PhanLoai");
        public double TaiPhanBoTieuChuan => ReadDouble(Data, "TaiPhanBoTieuChuan");
        public double HSDoTinCay => ReadDouble(Data, "HSDoTinCay");
        public double PhanDaiHan => ReadDouble(Data, "PhanDaiHan");
        public double TaiPhanBoTinhToan => ReadDouble(Data, "TaiPhanBoTinhToan");
        public string DisplayText => $"{KyHieuKhuVuc} | {TenKhuVuc} | {PhanLoai} | {TaiPhanBoTieuChuan.ToString(CultureInfo.CurrentCulture)}";
    }

    private sealed record ConvertedLoadRow(JsonObject Data)
    {
        public string NhomTaiTrong => ReadString(Data, "NhomTaiTrong") switch
        {
            "0" => "Thường xuyên",
            "1" => "Tạm thời",
            "ThuongXuyen" => "Thường xuyên",
            "TamThoi" => "Tạm thời",
            var value => value
        };
        public string TenTaiTrong => ReadString(Data, "TenTaiTrong");
        public string LoadCaseName => Data["LoadCase"] is JsonObject loadCase ? ReadString(loadCase, "Name") : Data["LoadCase"]?.ToString() ?? "";
        public string DangQuyDoiName => ReadString(Data, "DangQuyDoiName");
        public double GiaTriQuyDoi => ReadDouble(Data, "GiaTriQuyDoi");
        public double TaiTieuChuan => ReadDouble(Data, "TaiTieuChuan");
        public double TaiTinhToan => ReadDouble(Data, "TaiTinhToan");
        public double TaiTieuChuanTrenDienTich => ReadDouble(Data, "TaiTieuChuanTrenDienTich");
        public double TaiTinhToanTrenDienTich => ReadDouble(Data, "TaiTinhToanTrenDienTich");
    }

    private sealed class CompactDialog : Window
    {
        public Border ContentHost { get; } = new Border
        {
            Background = Brushes.White,
            Padding = new Thickness(0)
        };

        public CompactDialog(Window owner, string title, double width, double height)
        {
            Owner = owner;
            Title = title;
            Width = width;
            Height = height;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            ShowInTaskbar = false;
            WindowStyle = WindowStyle.SingleBorderWindow;
            AllowsTransparency = false;
            Background = Brushes.White;
            Content = ContentHost;
        }
    }

    private static string ReadString(JsonObject data, string key)
    {
        try
        {
            return data[key]?.GetValue<string>() ?? "";
        }
        catch (Exception ex) when (ex is InvalidOperationException or FormatException)
        {
            return data[key]?.ToString() ?? "";
        }
    }

    private static double ReadDouble(JsonObject data, string key)
    {
        try
        {
            return data[key]?.GetValue<double>() ?? 0;
        }
        catch (Exception ex) when (ex is InvalidOperationException or FormatException)
        {
            return 0;
        }
    }
}

