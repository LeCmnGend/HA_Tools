using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json.Nodes;
using System.Windows;
using MessageBox = HA_TTHT.TmtMessageBox;
using System.Windows.Controls;

namespace HA_TTHT;

public partial class MainWindow
{
    private sealed record LoadCaseEntry(string Name, int Type, double Reliability);
    private sealed record LoadCaseGroup(string Name, int Type, IReadOnlyList<LoadCaseEntry> Loads);

    // Evidence: TMT has LoadCase and GroupLoadCase models plus group-editor code,
    // but SaveData serializes no load-case/group fields. HA stores a separate
    // versioned extension; its persistence is not claimed as TMT persistence.
    private readonly ObservableCollection<LoadCaseEntry> _loadCases = [];
    private readonly ObservableCollection<LoadCaseGroup> _loadCaseGroups = [];
    private bool _loadCaseStateWritable = true;
    private bool _loadCaseStateChanged;
    private const string ExtensionLoadCaseStateKey = "HA_LoadCaseState";
    // Evidence: TMT declares LoaiTaiTrong in this order and defines these exact
    // SYS_TAI_*_LABEL values.
    private static readonly string[] LoadTypeNames =
    [
        "Thường xuyên", "Tạm thời dài hạn", "Tạm thời ngắn hạn", "Đặc biệt"
    ];

    private void LoadExtensionLoadCaseState(JsonObject data)
    {
        _loadCases.Clear();
        _loadCaseGroups.Clear();
        _loadCaseStateChanged = false;
        _loadCaseStateWritable = true;
        if (!data.TryGetPropertyValue(ExtensionLoadCaseStateKey, out var raw)) return;

        try
        {
            if (raw is not JsonObject state || ReadInt(state, "Version", -1) != 1 ||
                state["Cases"] is not JsonArray cases || state["Groups"] is not JsonArray groups)
                throw new InvalidOperationException();
            var loadedCases = new List<LoadCaseEntry>();
            foreach (var node in cases)
            {
                if (node is not JsonObject item) throw new InvalidOperationException();
                var name = ReadString(item, "Name");
                var type = ReadInt(item, "Type", -1);
                if (item["Reliability"] is not JsonValue reliabilityNode ||
                    !reliabilityNode.TryGetValue<double>(out var reliability))
                    throw new InvalidOperationException();
                if (string.IsNullOrWhiteSpace(name) || type < 0 || type >= LoadTypeNames.Length ||
                    double.IsNaN(reliability) || double.IsInfinity(reliability) ||
                    loadedCases.Any(entry => entry.Name == name))
                    throw new InvalidOperationException();
                loadedCases.Add(new LoadCaseEntry(name, type, reliability));
            }
            var loadedGroups = new List<LoadCaseGroup>();
            foreach (var node in groups)
            {
                if (node is not JsonObject item || item["Loads"] is not JsonArray names)
                    throw new InvalidOperationException();
                var name = ReadString(item, "Name");
                var type = ReadInt(item, "Type", -1);
                if (string.IsNullOrWhiteSpace(name) || type < 0 || type > 2 ||
                    loadedGroups.Any(group => group.Name == name))
                    throw new InvalidOperationException();
                var selected = new List<LoadCaseEntry>();
                foreach (var load in names)
                {
                    var loadName = load?.GetValue<string>() ?? "";
                    var match = loadedCases.FirstOrDefault(entry => entry.Name == loadName && entry.Type == type);
                    if (match is null || selected.Contains(match)) throw new InvalidOperationException();
                    selected.Add(match);
                }
                if (selected.Count == 0 || loadedGroups.Any(group =>
                    group.Type == type && group.Loads.Any(selected.Contains)))
                    throw new InvalidOperationException();
                loadedGroups.Add(new LoadCaseGroup(name, type, selected));
            }
            foreach (var item in loadedCases) _loadCases.Add(item);
            foreach (var item in loadedGroups) _loadCaseGroups.Add(item);
        }
        catch (Exception ex) when (ex is InvalidOperationException or FormatException)
        {
            // Preserve an unknown extension untouched; disable editing until supported.
            _loadCases.Clear();
            _loadCaseGroups.Clear();
            _loadCaseStateWritable = false;
        }
    }

    private void SaveExtensionLoadCaseState(JsonObject data)
    {
        if (!_loadCaseStateWritable || !_loadCaseStateChanged) return;
        var cases = new JsonArray();
        foreach (var item in _loadCases)
            cases.Add(new JsonObject { ["Name"] = item.Name, ["Type"] = item.Type, ["Reliability"] = item.Reliability });
        var groups = new JsonArray();
        foreach (var group in _loadCaseGroups)
        {
            var names = new JsonArray();
            foreach (var item in group.Loads) names.Add(item.Name);
            groups.Add(new JsonObject { ["Name"] = group.Name, ["Type"] = group.Type, ["Loads"] = names });
        }
        data[ExtensionLoadCaseStateKey] = new JsonObject { ["Version"] = 1, ["Cases"] = cases, ["Groups"] = groups };
    }

    private void MarkLoadCaseStateChanged()
    {
        _loadCaseStateChanged = true;
        MarkProjectModified();
    }

    private Window CreateLoadCaseWindow(string title, double width, double height, Window? owner = null) => new()
    {
        Title = title,
        Owner = owner ?? this,
        Width = width,
        Height = height,
        ResizeMode = ResizeMode.NoResize,
        WindowStartupLocation = WindowStartupLocation.CenterScreen,
        ShowInTaskbar = false
    };

    private static Grid LoadCaseForm(int rows, double labelWidth)
    {
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(labelWidth) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        for (var i = 0; i < rows; i++)
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        grid.RowDefinitions.Add(new RowDefinition());
        return grid;
    }

    private static void AddLoadCaseButtons(Grid grid, int row, Button ok, Button cancel)
    {
        var buttons = new Grid();
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        buttons.ColumnDefinitions.Add(new ColumnDefinition());
        ok.HorizontalAlignment = HorizontalAlignment.Right;
        cancel.HorizontalAlignment = HorizontalAlignment.Left;
        cancel.BorderBrush = cancel.Foreground = new System.Windows.Media.SolidColorBrush(
            System.Windows.Media.Color.FromRgb(0x32, 0x6C, 0xF3));
        Grid.SetColumn(cancel, 1);
        buttons.Children.Add(ok);
        buttons.Children.Add(cancel);
        Grid.SetRow(buttons, row);
        Grid.SetColumnSpan(buttons, 2);
        grid.Children.Add(buttons);
    }

    private static Button LoadCaseButton(string text, bool isDefault = false, bool isCancel = false) => new()
    {
        Content = text, Width = 65, Height = 28, Margin = new Thickness(10), Padding = new Thickness(0),
        IsDefault = isDefault, IsCancel = isCancel, FontWeight = FontWeights.DemiBold,
        Style = (Style)Application.Current.FindResource("TmtConstructionButton"),
        Background = isDefault ? new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(50, 108, 243)) : System.Windows.Media.Brushes.White,
        Foreground = isDefault ? System.Windows.Media.Brushes.White : new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(50, 108, 243))
    };

    private int? SelectLoadGroupType(Window owner)
    {
        var dialog = CreateLoadCaseWindow("Chọn nhóm tải trọng", 350, 220, owner);
        var panel = new Grid();
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        for (var i = 0; i < 3; i++) panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        panel.RowDefinitions.Add(new RowDefinition());
        var choices = new[]
        {
            "Nhóm tải trọng thường xuyên",
            "Nhóm tải trọng tạm thời dài hạn",
            "Nhóm tải trọng tạm thời ngắn hạn"
        };
        var radios = choices.Select((text, index) => new RadioButton
        {
            Content = text, Margin = new Thickness(15, 0, 0, 0),
            GroupName = "TmtGroupType", IsChecked = index == 0
        }).ToArray();
        for (var i = 0; i < radios.Length; i++) { Grid.SetRow(radios[i], i + 1); panel.Children.Add(radios[i]); }
        var ok = LoadCaseButton("OK", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        ok.Click += (_, _) => dialog.DialogResult = true;
        AddLoadCaseButtons(panel, 4, ok, cancel);
        dialog.Content = panel;
        return dialog.ShowDialog() == true ? Array.FindIndex(radios, radio => radio.IsChecked == true) : null;
    }

    private LoadCaseEntry? EditLoadCase(Window owner, LoadCaseEntry? existing)
    {
        var dialog = CreateLoadCaseWindow("Lớp cấu tạo sàn", 350, 220, owner);
        var name = new TextBox { Text = existing?.Name ?? "", Margin = new Thickness(2, 2, 15, 2) };
        var type = new ComboBox { ItemsSource = LoadTypeNames, SelectedIndex = existing?.Type ?? 0, Margin = new Thickness(2, 2, 15, 2) };
        var factor = new TextBox { Text = (existing?.Reliability ?? 1.0).ToString("G", CultureInfo.CurrentCulture), Margin = new Thickness(2, 2, 15, 2) };
        var panel = LoadCaseForm(3, 150);
        AddFormRow(panel, 1, "Tên loại tải trọng", name);
        AddFormRow(panel, 2, "Nhóm tải trọng", type);
        AddFormRow(panel, 3, "Hệ số độ tin cậy", factor);
        var ok = LoadCaseButton("OK", isDefault: true);
        var cancel = LoadCaseButton("Thoát", isCancel: true);
        LoadCaseEntry? result = null;
        ok.Click += (_, _) =>
        {
            var value = name.Text.Trim();
            if (value.Length == 0 || type.SelectedIndex < 0 ||
                !TryParseCatalogNumber(factor.Text, out var reliability) ||
                _loadCases.Any(item => !ReferenceEquals(item, existing) && item.Name == value))
            {
                MessageBox.Show(dialog, "Kiểm tra tên, nhóm và hệ số độ tin cậy; tên không được trùng.", "Loại tải trọng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            result = new LoadCaseEntry(value, type.SelectedIndex, reliability);
            dialog.DialogResult = true;
        };
        AddLoadCaseButtons(panel, 4, ok, cancel);
        dialog.Content = panel;
        return dialog.ShowDialog() == true ? result : null;
    }

    private LoadCaseGroup? EditLoadCaseGroup(Window owner, int groupType, LoadCaseGroup? existing)
    {
        var dialog = CreateLoadCaseWindow("Lớp cấu tạo sàn", 350, 380, owner);
        var name = new TextBox { Text = existing?.Name ?? "", Margin = new Thickness(2, 2, 15, 2) };
        var alreadyAssigned = new HashSet<LoadCaseEntry>(_loadCaseGroups
            .Where(group => !ReferenceEquals(group, existing) && group.Type == groupType)
            .SelectMany(group => group.Loads));
        var chosen = new ObservableCollection<LoadCaseEntry>(existing?.Loads ?? Array.Empty<LoadCaseEntry>());
        var available = new ObservableCollection<LoadCaseEntry>(_loadCases.Where(item =>
            item.Type == groupType && !alreadyAssigned.Contains(item) && !chosen.Contains(item)));
        var all = new ListBox { ItemsSource = available, DisplayMemberPath = nameof(LoadCaseEntry.Name), SelectionMode = SelectionMode.Extended, Margin = new Thickness(5) };
        var selected = new ListBox { ItemsSource = chosen, DisplayMemberPath = nameof(LoadCaseEntry.Name), SelectionMode = SelectionMode.Extended, Margin = new Thickness(5) };
        var panel = new Grid();
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(15) });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(220) });
        panel.RowDefinitions.Add(new RowDefinition());
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        panel.ColumnDefinitions.Add(new ColumnDefinition());
        AddFormRow(panel, 1, "Tên nhóm", name);
        var lists = new Grid();
        lists.ColumnDefinitions.Add(new ColumnDefinition());
        lists.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(35) });
        lists.ColumnDefinitions.Add(new ColumnDefinition());
        lists.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        lists.RowDefinitions.Add(new RowDefinition());
        var leftTitle = new TextBlock { Text = "Danh sách tải trọng", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        var rightTitle = new TextBlock { Text = "Lựa chọn", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        Grid.SetColumn(rightTitle, 2); Grid.SetRow(all, 1); Grid.SetRow(selected, 1); Grid.SetColumn(selected, 2);
        lists.Children.Add(leftTitle); lists.Children.Add(rightTitle); lists.Children.Add(all); lists.Children.Add(selected);
        var actions = new StackPanel { Margin = new Thickness(0, 30, 0, 0) };
        Button Arrow(string file, double width, double height) => new()
        {
            Content = new Image
            {
                Width = width, Height = height, Stretch = System.Windows.Media.Stretch.Fill,
                Source = new System.Windows.Media.Imaging.BitmapImage(
                    new Uri(System.IO.Path.Combine(AssetsRoot, "icons", file), UriKind.Absolute))
            },
            Width = 25, Height = 25, Margin = new Thickness(0, 0, 0, 10), Padding = new Thickness(0)
        };
        var oneRight = Arrow("greater-than-60.png", 10, 12);
        var oneLeft = Arrow("less-than-60.png", 10, 12);
        var allRight = Arrow("double-right-64.png", 15, 15);
        var allLeft = Arrow("double-left-64.png", 15, 15);
        void Transfer(IEnumerable<LoadCaseEntry> items, ObservableCollection<LoadCaseEntry> from, ObservableCollection<LoadCaseEntry> to)
        {
            foreach (var item in items.ToList()) { from.Remove(item); to.Add(item); }
        }
        oneRight.Click += (_, _) => Transfer(all.SelectedItems.Cast<LoadCaseEntry>(), available, chosen);
        oneLeft.Click += (_, _) => Transfer(selected.SelectedItems.Cast<LoadCaseEntry>(), chosen, available);
        allRight.Click += (_, _) => Transfer(available, available, chosen);
        allLeft.Click += (_, _) => Transfer(chosen, chosen, available);
        actions.Children.Add(oneRight); actions.Children.Add(oneLeft); actions.Children.Add(allRight); actions.Children.Add(allLeft);
        Grid.SetColumn(actions, 1); Grid.SetRow(actions, 1); lists.Children.Add(actions);
        Grid.SetRow(lists, 2); Grid.SetColumnSpan(lists, 2); panel.Children.Add(lists);
        var ok = LoadCaseButton("OK", isDefault: true); var cancel = LoadCaseButton("Thoát", isCancel: true);
        LoadCaseGroup? result = null;
        ok.Click += (_, _) =>
        {
            var value = name.Text.Trim();
            if (value.Length == 0 || chosen.Count == 0 ||
                _loadCaseGroups.Any(group => !ReferenceEquals(group, existing) && group.Name == value))
            {
                MessageBox.Show(dialog, "Nhập tên nhóm không trùng và chọn ít nhất một tải trọng.", "Nhóm tải trọng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            result = new LoadCaseGroup(value, groupType, chosen.ToList());
            dialog.DialogResult = true;
        };
        AddLoadCaseButtons(panel, 3, ok, cancel);
        dialog.Content = panel;
        return dialog.ShowDialog() == true ? result : null;
    }

    // Evidence: TMT InitializeComponent binds mnuBtnThietLapHoatTai to ORtwdNojjU,
    // which constructs vLiveLoadManager. This HA group manager is a separate
    // extension; no original group-manager entry binding is claimed here.
    private void LoadCaseManager_Click(object sender, RoutedEventArgs e)
    {
        if (!_loadCaseStateWritable)
        {
            MessageBox.Show(this, "Dữ liệu nhóm tải trọng trong file chưa được hỗ trợ. Dữ liệu gốc được giữ nguyên.", "Nhóm tải trọng", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        var dialog = CreateLoadCaseWindow("Thiết lập nhóm tải trọng", 600, 430);
        var cases = new ListBox { ItemsSource = _loadCases, DisplayMemberPath = nameof(LoadCaseEntry.Name), Margin = new Thickness(5) };
        var groups = new ListBox { ItemsSource = _loadCaseGroups, DisplayMemberPath = nameof(LoadCaseGroup.Name), Margin = new Thickness(5) };
        var panel = new Grid { Margin = new Thickness(10) };
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(32) });
        panel.RowDefinitions.Add(new RowDefinition());
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(45) });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(25) });
        panel.ColumnDefinitions.Add(new ColumnDefinition()); panel.ColumnDefinitions.Add(new ColumnDefinition());
        var labels = new[] { "Danh sách tải trọng", "Nhóm tải trọng" };
        for (var i = 0; i < labels.Length; i++) { var label = new TextBlock { Text = labels[i], VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(5) }; Grid.SetColumn(label, i); panel.Children.Add(label); }
        Grid.SetRow(cases, 1); Grid.SetRow(groups, 1); Grid.SetColumn(groups, 1); panel.Children.Add(cases); panel.Children.Add(groups);
        var actions = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
        Button Action(string text) => new() { Content = text, Margin = new Thickness(4), Padding = new Thickness(6, 2, 6, 2) };
        var addCase = Action("Thêm tải"); var editCase = Action("Sửa tải");
        var addGroup = Action("Thêm nhóm"); var editGroup = Action("Sửa nhóm"); var close = Action("Thoát");
        addCase.Click += (_, _) => { if (EditLoadCase(dialog, null) is { } item) { _loadCases.Add(item); MarkLoadCaseStateChanged(); } };
        editCase.Click += (_, _) =>
        {
            if (cases.SelectedItem is not LoadCaseEntry old || EditLoadCase(dialog, old) is not { } item) return;
            if (item.Type != old.Type && _loadCaseGroups.Any(group => group.Loads.Contains(old)))
            {
                MessageBox.Show(dialog, "Không đổi nhóm của tải trọng đang có trong nhóm.", "Loại tải trọng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _loadCases[_loadCases.IndexOf(old)] = item;
            for (var i = 0; i < _loadCaseGroups.Count; i++)
            {
                var group = _loadCaseGroups[i];
                if (group.Loads.Contains(old))
                    _loadCaseGroups[i] = group with { Loads = group.Loads.Select(load => ReferenceEquals(load, old) ? item : load).ToList() };
            }
            MarkLoadCaseStateChanged();
        };
        addGroup.Click += (_, _) => { if (SelectLoadGroupType(dialog) is int type && EditLoadCaseGroup(dialog, type, null) is { } item) { _loadCaseGroups.Add(item); MarkLoadCaseStateChanged(); } };
        editGroup.Click += (_, _) => { if (groups.SelectedItem is LoadCaseGroup old && EditLoadCaseGroup(dialog, old.Type, old) is { } item) { _loadCaseGroups[_loadCaseGroups.IndexOf(old)] = item; MarkLoadCaseStateChanged(); } };
        close.Click += (_, _) => dialog.Close();
        actions.Children.Add(addCase); actions.Children.Add(editCase); actions.Children.Add(addGroup); actions.Children.Add(editGroup); actions.Children.Add(close);
        Grid.SetRow(actions, 2); Grid.SetColumnSpan(actions, 2); panel.Children.Add(actions);
        var persistenceNote = new TextBlock
        {
            Text = "Lưu cùng file HA TTHT; chưa xác minh tương thích với TMT gốc.",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetRow(persistenceNote, 3); Grid.SetColumnSpan(persistenceNote, 2); panel.Children.Add(persistenceNote);
        dialog.Content = panel; dialog.ShowDialog();
    }
}
