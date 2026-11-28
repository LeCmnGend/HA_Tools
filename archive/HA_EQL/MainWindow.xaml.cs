using System;
using System.Collections.Generic;
using System.Globalization;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace HA_EQL;

public partial class MainWindow : Window
{
    private string? _currentFilePath;
    private List<EqlNativeTable>? _nativeTables;
    private string _selectedSoilType = "C";
    private int _selectedProvinceId;
    private int _selectedDistrictId;
    private string _selectedMethod = "GIA_TRI_PHO";
    private string _selectedStructuralCharacteristic = "Hệ khung, hoặc tương đương";
    private bool _accelerationUseDefault = true;
    private bool _accelerationIsRealValue;
    private decimal _accelerationValue = 10.0m;
    private string _selectedConsequenceClass = "C3-b";
    private decimal _consequenceFactor = 1.4m;
    private bool _regularityByElevation = true;
    private bool _regularityByPlan = true;
    private bool _isLoadingDocument;
    private bool _isSettingCalculationMethod;
    private EqlStructuralModel? _importedStructuralModel;
    private EqlCalculationSnapshot? _lastCalculation;
    private EqlQc02ReferenceData _locationData = null!;

    public MainWindow()
    {
        InitializeComponent();
        UpdateDuctilityDependentControls();
        string etabsSapIconPath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "embedded",
            "assets",
            "images",
            "button",
            "load_etabs_sap.png");
        if (File.Exists(etabsSapIconPath))
        {
            ImportEtabsToolbarIcon.Source = new BitmapImage(new Uri(etabsSapIconPath, UriKind.Absolute));
        }

        LoadButtonInfoIcon(ProvinceInfoIcon);
        LoadButtonInfoIcon(SoilInfoIcon);
        LoadButtonInfoIcon(AccelerationInfoIcon);
        LoadButtonInfoIcon(ConsequenceInfoIcon);

        _selectedSoilType = GetSelectedText(SoilTypeComboBox);
        _selectedConsequenceClass = GetSelectedText(ConsequenceClassComboBox);
        if (TryGetConsequenceFactor(_selectedConsequenceClass, out decimal initialFactor))
        {
            _consequenceFactor = initialFactor;
            ConsequenceFactorTextBox.Text = FormatSummaryValue(initialFactor);
        }

        _selectedStructuralCharacteristic = GetSelectedText(StructuralCharacteristicComboBox);
        _regularityByElevation = RegularityByElevationCheckBox.IsChecked == true;
        _regularityByPlan = RegularityByPlanCheckBox.IsChecked == true;
        _locationData = EqlQc02ReferenceData.Load(AppContext.BaseDirectory);
        SetReferenceLocation(0, "Thanh Hóa", 0, "Huyện Bá Thước");
        RefreshDerivedSummary();
        Title = "HA EQL";
        SetDocumentFileName(null);

        string iconPath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "embedded",
            "assets",
            "logo",
            "icon_eql_2026.ico");
        if (File.Exists(iconPath))
        {
            BitmapImage icon = new BitmapImage(new Uri(iconPath, UriKind.Absolute));
            Icon = icon;
            TitleIcon.Source = icon;
        }
    }

    private static void LoadButtonInfoIcon(System.Windows.Controls.Image image)
    {
        string iconPath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "embedded",
            "assets",
            "images",
            "button",
            "info-32.png");
        if (File.Exists(iconPath))
        {
            image.Source = new BitmapImage(new Uri(iconPath, UriKind.Absolute));
        }
    }

    private void SetReferenceLocation(int provinceId, string? provinceName, int districtId, string? districtName)
    {
        bool wasLoadingDocument = _isLoadingDocument;
        _isLoadingDocument = true;
        try
        {
            ProvinceComboBox.ItemsSource = _locationData.Provinces;
            ProvinceComboBox.SelectedValue = _locationData.Provinces
                .FirstOrDefault(item => string.Equals(item.Name, provinceName, StringComparison.Ordinal))?.Id
                ?? _locationData.Provinces.FirstOrDefault(item => provinceId > 0 && item.Id == provinceId)?.Id
                ?? _locationData.Provinces.FirstOrDefault()?.Id;

            EqlProvinceRecord? province = ProvinceComboBox.SelectedItem as EqlProvinceRecord;
            IReadOnlyList<EqlDistrictRecord> districts = province is null
                ? Array.Empty<EqlDistrictRecord>()
                : _locationData.Districts.Where(item => item.ProvinceId == province.Id).ToArray();
            DistrictComboBox.ItemsSource = districts;
            DistrictComboBox.SelectedValue = districts
                .FirstOrDefault(item => string.Equals(item.Name, districtName, StringComparison.Ordinal))?.Id
                ?? districts.FirstOrDefault(item => districtId > 0 && item.Id == districtId)?.Id
                ?? districts.FirstOrDefault()?.Id;

            UpdateSelectedLocationState();
        }
        finally
        {
            _isLoadingDocument = wasLoadingDocument;
        }
    }

    private void UpdateSelectedLocationState()
    {
        if (ProvinceComboBox.SelectedItem is EqlProvinceRecord province)
        {
            _selectedProvinceId = province.Id;
            SpectrumTypeTextBox.Text = province.SpectrumType.ToString(CultureInfo.InvariantCulture);
        }
        else
        {
            _selectedProvinceId = 0;
            SpectrumTypeTextBox.Text = string.Empty;
        }

        _selectedDistrictId = DistrictComboBox.SelectedItem is EqlDistrictRecord district ? district.Id : 0;
    }

    public void SetDocumentFileName(string? filePath)
    {
        string fileName = string.IsNullOrWhiteSpace(filePath)
            ? "[Unsaved File]"
            : $"[{Path.GetFileName(filePath)}]";

        DocumentTitleText.Text = $"HA EQL - File = {fileName}";
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void WindowMinimize_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void WindowClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void OpenFile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Open",
            Filter = "EQL 2026 project files (*.eql26)|*.eql26|HA EQL project files (*.eql)|*.eql|All files (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            EqlProjectFile document = EqlProjectFileStore.Load(dialog.FileName);
            ApplyProjectDocument(document);
            _nativeTables = document.NativeTables;
            _currentFilePath = dialog.FileName;
            SetDocumentFileName(_currentFilePath);
            ShowToast("Đã mở file", ToastKind.Success);

            // EQL26 stores project inputs and modal data. The original EQL recalculates
            // after opening; the result arrays are not persisted in the project file.
            if (document.NativeTables is not null)
            {
                RunCalculation_Click(this, new RoutedEventArgs());
            }
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, ToastKind.Error);
        }
    }

    private void NewFile_Click(object sender, RoutedEventArgs e)
    {
        _currentFilePath = null;
        _nativeTables = null;
        _importedStructuralModel = null;
        _lastCalculation = null;
        SetReferenceLocation(0, "Thanh Hóa", 0, "Huyện Bá Thước");
        SelectComboItem(SoilTypeComboBox, "A", 0);
        SelectComboItem(ConsequenceClassComboBox, "C1", 0);
        SelectComboItem(DuctilityClassComboBox, "DCM", 0);
        SelectComboItem(StructuralCharacteristicComboBox, "Hệ tường, hoặc tương đương", 1);
        KwTextBox.Text = "1";
        _regularityByElevation = true;
        _regularityByPlan = true;
        RegularityByElevationCheckBox.IsChecked = true;
        RegularityByPlanCheckBox.IsChecked = true;
        _accelerationUseDefault = true;
        _accelerationIsRealValue = false;
        _accelerationValue = 10.0m;
        ReferenceAccelerationText.Text = "Theo địa danh";
        SetCalculationMethod();
        RefreshDerivedSummary();
        SetDocumentFileName(null);
        ShowToast("Đã tạo file", ToastKind.Success);
    }

    private void SaveFile_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_currentFilePath))
        {
            SaveAsFile_Click(sender, e);
            return;
        }

        SaveProjectToPath(_currentFilePath!);
    }

    private void SaveAsFile_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Save As",
            Filter = "EQL 2026 project files (*.eql26)|*.eql26|HA EQL project files (*.eql)|*.eql|All files (*.*)|*.*",
            FilterIndex = _nativeTables is null ? 2 : 1,
            DefaultExt = _nativeTables is null ? ".eql" : ".eql26",
            AddExtension = true,
            OverwritePrompt = true
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        SaveProjectToPath(dialog.FileName);
    }

    private void SaveProjectToPath(string filePath)
    {
        try
        {
            EqlProjectFileStore.Save(filePath, BuildProjectDocument());
            _currentFilePath = filePath;
            SetDocumentFileName(_currentFilePath);
            ShowToast("Đã lưu file", ToastKind.Success);
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, ToastKind.Error);
        }
    }

    private EqlProjectFile BuildProjectDocument()
    {
        decimal kw = 1.0m;
        decimal.TryParse(KwTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out kw);

        return new EqlProjectFile
        {
            NativeTables = _nativeTables,
            DesignConfig = new EqlDesignConfig
            {
                BuildingLocation = new EqlBuildingLocation
                {
                    ProvinceId = _selectedProvinceId,
                    ProvinceLabel = GetSelectedText(ProvinceComboBox),
                    DistrictId = _selectedDistrictId,
                    DistrictLabel = GetSelectedText(DistrictComboBox)
                }
            },
            GeneralInfo = new EqlGeneralInfo
            {
                SoilType = _selectedSoilType,
                ConsequenceClass = _selectedConsequenceClass,
                DuctilityClass = GetSelectedText(DuctilityClassComboBox),
                StructuralCharacteristicId = StructuralCharacteristicIdForLabel(GetSelectedText(StructuralCharacteristicComboBox)),
                Kw = kw,
                CalculationMethod = _selectedMethod,
                RegularityByElevation = _regularityByElevation,
                RegularityByPlan = _regularityByPlan,
                AccelerationOption = new EqlAccelerationOption
                {
                    UseDefaultByLocation = _accelerationUseDefault,
                    IsRealValue = _accelerationIsRealValue,
                    Value = _accelerationValue
                }
            },
            StructuralModel = _importedStructuralModel,
            LastCalculation = _lastCalculation is not null &&
                string.Equals(_lastCalculation.Method, _selectedMethod, StringComparison.Ordinal)
                ? _lastCalculation
                : null
        };
    }

    private void ApplyProjectDocument(EqlProjectFile document)
    {
        _isLoadingDocument = true;
        try
        {
            EqlBuildingLocation location = document.DesignConfig?.BuildingLocation ?? new EqlBuildingLocation();
            EqlGeneralInfo general = document.GeneralInfo ?? new EqlGeneralInfo();

            SetReferenceLocation(location.ProvinceId, location.ProvinceLabel, location.DistrictId, location.DistrictLabel);

            SelectComboItem(SoilTypeComboBox, general.SoilType, SoilIndex(general.SoilType));
            SelectComboItem(ConsequenceClassComboBox, general.ConsequenceClass, -1);
            SelectComboItem(DuctilityClassComboBox, general.DuctilityClass, -1);
            SelectComboItem(StructuralCharacteristicComboBox, StructuralCharacteristicLabelForId(general.StructuralCharacteristicId), -1);
            KwTextBox.Text = general.Kw.ToString("0.##", CultureInfo.InvariantCulture);

            _regularityByElevation = general.RegularityByElevation;
            _regularityByPlan = general.RegularityByPlan;
            RegularityByElevationCheckBox.IsChecked = _regularityByElevation;
            RegularityByPlanCheckBox.IsChecked = _regularityByPlan;

            SetCalculationMethod();

            EqlAccelerationOption acceleration = general.AccelerationOption ?? new EqlAccelerationOption();
            _accelerationUseDefault = acceleration.UseDefaultByLocation;
            _accelerationIsRealValue = acceleration.IsRealValue;
            _accelerationValue = acceleration.Value;
            ReferenceAccelerationText.Text = _accelerationUseDefault
                ? "Theo địa danh"
                : $"Tùy chỉnh: {_accelerationValue.ToString("0.##", CultureInfo.InvariantCulture)}";

            _importedStructuralModel = document.StructuralModel;
        }
        finally
        {
            _isLoadingDocument = false;
        }

        RefreshDerivedSummary();
        _lastCalculation = document.LastCalculation is not null &&
            string.Equals(document.LastCalculation.Method, _selectedMethod, StringComparison.Ordinal)
            ? document.LastCalculation
            : null;
        DisplayLastCalculation();
    }

    private static string GetSelectedText(System.Windows.Controls.ComboBox comboBox)
    {
        return comboBox.SelectedItem switch
        {
            System.Windows.Controls.ComboBoxItem item => item.Content?.ToString() ?? string.Empty,
            EqlProvinceRecord province => province.Name,
            EqlDistrictRecord district => district.Name,
            _ => string.Empty
        };
    }

    private static void SelectComboItem(System.Windows.Controls.ComboBox comboBox, string? label, int fallbackIndex)
    {
        if (!string.IsNullOrWhiteSpace(label))
        {
            for (int i = 0; i < comboBox.Items.Count; i++)
            {
                if (string.Equals((comboBox.Items[i] as System.Windows.Controls.ComboBoxItem)?.Content?.ToString(), label, StringComparison.Ordinal))
                {
                    comboBox.SelectedIndex = i;
                    return;
                }

                string itemLabel = comboBox.Items[i] switch
                {
                    EqlProvinceRecord province => province.Name,
                    EqlDistrictRecord district => district.Name,
                    _ => string.Empty
                };
                if (string.Equals(itemLabel, label, StringComparison.Ordinal))
                {
                    comboBox.SelectedIndex = i;
                    return;
                }
            }
        }

        if (fallbackIndex >= 0 && fallbackIndex < comboBox.Items.Count)
        {
            comboBox.SelectedIndex = fallbackIndex;
        }
    }

    private static int SoilIndex(string? soilType)
    {
        return soilType switch
        {
            "A" => 0,
            "B" => 1,
            "C" => 2,
            "D" => 3,
            "E" => 4,
            _ => 2
        };
    }

    private static string StructuralCharacteristicIdForLabel(string? label)
    {
        return label switch
        {
            "Hệ khung, hoặc tương đương" => "HE_KHUNG",
            "Hệ tường, hoặc tương đương" => "HE_TUONG_GHEP",
            "Hệ con lắc ngược" => "HE_CON_LAC_NGUOC",
            "Hệ tường không ghép" => "HE_TUONG_KHONG_GHEP",
            "Hệ dễ xoắn" => "HE_DE_XOAN",
            _ => label ?? string.Empty
        };
    }

    private static string StructuralCharacteristicLabelForId(string? id)
    {
        return id switch
        {
            "HE_KHUNG" => "Hệ khung, hoặc tương đương",
            "HE_TUONG_GHEP" => "Hệ tường, hoặc tương đương",
            "HE_CON_LAC_NGUOC" => "Hệ con lắc ngược",
            "HE_TUONG_KHONG_GHEP" => "Hệ tường không ghép",
            "HE_DE_XOAN" => "Hệ dễ xoắn",
            _ => id ?? string.Empty
        };
    }

    private void DistrictComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        UpdateSelectedLocationState();
        RefreshDerivedSummary();
    }

    private void RunCalculation_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!CheckCalculationInputs())
            {
                return;
            }

            _lastCalculation = null;
            DisplayLastCalculation();
            _lastCalculation = EqlResponseSpectrumCalculator.CalculateSpectrum(GetResponseSpectrumParameters());

            DisplayLastCalculation();
        }
        catch (Exception ex)
        {
            _lastCalculation = null;
            CalculationResultsGrid.ItemsSource = null;
            StructuralResultsGrid.ItemsSource = null;
            ShowToast(ex.Message, ToastKind.Error);
        }
    }

    private void ExportCalculation_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            RunCalculation_Click(sender, e);
            if (_lastCalculation is null)
            {
                return;
            }

            EqlProvinceRecord province = (EqlProvinceRecord)ProvinceComboBox.SelectedItem;
            EqlDistrictRecord district = (EqlDistrictRecord)DistrictComboBox.SelectedItem;
            EqlOriginalCalculationBridge.Calculate(_selectedMethod, _importedStructuralModel, province.Id, district.Id,
                GetSelectedText(SoilTypeComboBox), GetSelectedText(ConsequenceClassComboBox),
                GetSelectedText(DuctilityClassComboBox), GetSelectedText(StructuralCharacteristicComboBox),
                decimal.Parse(KwTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture),
                _regularityByElevation, _regularityByPlan, _accelerationUseDefault, _accelerationIsRealValue, _accelerationValue);
            string result = EqlOriginalCalculationBridge.ExportResult();
            if (string.Equals(result, "Success", StringComparison.OrdinalIgnoreCase))
            {
                ShowToast("Đã xuất kết quả theo mẫu của EQL gốc", ToastKind.Success);
            }
            else if (string.Equals(result, "Failed", StringComparison.OrdinalIgnoreCase))
            {
                ShowToast("EQL gốc không xuất được tệp kết quả", ToastKind.Error);
            }
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, ToastKind.Error);
        }
    }

    private void CopyResults_Click(object sender, RoutedEventArgs e)
    {
        if (_lastCalculation is null || _lastCalculation.Method != "GIA_TRI_PHO" || _lastCalculation.SpectrumPoints.Count < 41)
        {
            ShowToast("Hãy tính giá trị phổ trước khi sao chép", ToastKind.Warning);
            return;
        }

        try
        {
            var rows = _lastCalculation.SpectrumPoints.Take(41).Select(point =>
                point.Period.ToString("0.0000", CultureInfo.InvariantCulture) + "\t" +
                Math.Round(point.Sd, 4).ToString("0.0000", CultureInfo.InvariantCulture));
            Clipboard.SetText(string.Join("\n", rows));
            ShowToast("Đã sao chép số liệu phổ", ToastKind.Success);
        }
        catch (System.Runtime.InteropServices.ExternalException ex)
        {
            ShowToast("Không thể sao chép số liệu: " + ex.Message, ToastKind.Error);
        }
    }

    private bool CheckCalculationInputs()
    {
        if (!decimal.TryParse(KwTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal kw))
        {
            ShowToast("Hệ số kw phải là số hợp lệ", ToastKind.Warning);
            KwTextBox.Focus();
            KwTextBox.SelectAll();
            return false;
        }

        if (kw < 0.5m && MessageBox.Show(
                this,
                "Hệ số kw nhỏ hơn 0,5. Tiếp tục tính toán?",
                "Xác nhận hệ số kw",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) != MessageBoxResult.Yes)
        {
            KwTextBox.Focus();
            KwTextBox.SelectAll();
            return false;
        }

        if (!string.Equals(_selectedMethod, "GIA_TRI_PHO", StringComparison.Ordinal) &&
            (_importedStructuralModel is null || _importedStructuralModel.Stories.Count == 0))
        {
            ShowToast("Phương pháp này cần dữ liệu tầng và khối lượng từ ETABS/MDB", ToastKind.Warning);
            return false;
        }

        return true;
    }

    private void DisplayLastCalculation()
    {
        if (_lastCalculation is null || !string.Equals(_lastCalculation.Method, _selectedMethod, StringComparison.Ordinal))
        {
            CalculationResultsGrid.ItemsSource = null;
            StructuralResultsGrid.ItemsSource = null;
            return;
        }

        bool isSpectrum = string.Equals(_lastCalculation.Method, "GIA_TRI_PHO", StringComparison.Ordinal);
        CalculationResultsGrid.ItemsSource = isSpectrum ? _lastCalculation.SpectrumPoints : null;
        StructuralResultsGrid.ItemsSource = isSpectrum ? null : _lastCalculation.StructuralForces;
        CalculationResultsGrid.Visibility = isSpectrum ? Visibility.Visible : Visibility.Collapsed;
        StructuralResultsGrid.Visibility = isSpectrum ? Visibility.Collapsed : Visibility.Visible;
    }

    private async void ImportMdb_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Đọc dữ liệu từ MDB / ACCDB",
            Filter = "Cơ sở dữ liệu Access (*.mdb;*.accdb)|*.mdb;*.accdb|Tất cả tệp (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            IReadOnlyList<string> cases = await Task.Run(() => EqlOriginalImportBridge.ListMdbModalCases(dialog.FileName));
            string? modalCase = cases.Count == 1 ? cases[0] : SelectMdbModalCase(cases);
            if (modalCase is null || string.IsNullOrWhiteSpace(modalCase))
            {
                return;
            }

            EqlStructuralModel model = await Task.Run(() => EqlOriginalImportBridge.ReadMdb(dialog.FileName, modalCase));
            ApplyImportedStructuralModel(model);
            ShowToast($"Đã nạp {model.Stories.Count} tầng và {model.Modes.Count} mode từ MDB", ToastKind.Success);
            RunCalculation_Click(sender, e);
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, ToastKind.Error);
        }
    }

    private async void ImportEtabs_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            EqlStructuralModel model = await EqlOriginalImportBridge.ReadEtabsAsync(this);
            ApplyImportedStructuralModel(model);
            ShowToast($"Đã nạp {model.Stories.Count} tầng và {model.Modes.Count} mode từ ETABS", ToastKind.Success);
            RunCalculation_Click(sender, e);
        }
        catch (Exception ex)
        {
            ShowToast(ex.Message, ToastKind.Error);
        }
    }

    private string? SelectMdbModalCase(IReadOnlyList<string> cases)
    {
        var dialog = new Window
        {
            Title = "Chọn trường hợp dao động",
            Owner = this,
            Width = 390,
            Height = 210,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize
        };
        var layout = new System.Windows.Controls.Grid { Margin = new Thickness(12) };
        layout.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        layout.RowDefinitions.Add(new System.Windows.Controls.RowDefinition { Height = GridLength.Auto });
        var caseList = new System.Windows.Controls.ListBox { ItemsSource = cases, SelectedIndex = cases.Count > 0 ? 0 : -1 };
        layout.Children.Add(caseList);
        var buttons = new System.Windows.Controls.StackPanel
        {
            Orientation = System.Windows.Controls.Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 10, 0, 0)
        };
        var accept = new System.Windows.Controls.Button { Content = "Chọn", Width = 78, Margin = new Thickness(0, 0, 8, 0), IsDefault = true };
        accept.Click += (_, _) =>
        {
            if (caseList.SelectedItem is string)
            {
                dialog.DialogResult = true;
            }
        };
        var cancel = new System.Windows.Controls.Button { Content = "Hủy", Width = 78, IsCancel = true };
        buttons.Children.Add(accept);
        buttons.Children.Add(cancel);
        System.Windows.Controls.Grid.SetRow(buttons, 1);
        layout.Children.Add(buttons);
        dialog.Content = layout;
        return dialog.ShowDialog() == true ? caseList.SelectedItem as string : null;
    }

    internal void ApplyImportedStructuralModel(EqlStructuralModel model)
    {
        _importedStructuralModel = model ?? throw new ArgumentNullException(nameof(model));
        _lastCalculation = null;
        CalculationResultsGrid.ItemsSource = null;
        StructuralResultsGrid.ItemsSource = null;
    }

    private EqlResponseSpectrumParameters GetResponseSpectrumParameters()
    {
        if (ProvinceComboBox.SelectedItem is not EqlProvinceRecord province ||
            DistrictComboBox.SelectedItem is not EqlDistrictRecord district ||
            ConsequenceClassComboBox.SelectedItem is not System.Windows.Controls.ComboBoxItem consequenceItem ||
            DuctilityClassComboBox.SelectedItem is not System.Windows.Controls.ComboBoxItem ductilityItem ||
            SoilTypeComboBox.SelectedItem is not System.Windows.Controls.ComboBoxItem soilItem ||
            !decimal.TryParse(KwTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal kw))
        {
            throw new InvalidOperationException("Kiểm tra địa danh, cấp hậu quả, cấp dẻo, loại nền đất và hệ số kw.");
        }

        return EqlResponseSpectrumCalculator.CalculateParameters(
            province,
            district,
            soilItem.Content?.ToString() ?? string.Empty,
            consequenceItem.Content?.ToString() ?? string.Empty,
            ductilityItem.Content?.ToString() ?? string.Empty,
            GetSelectedText(StructuralCharacteristicComboBox),
            kw,
            _regularityByElevation,
            _regularityByPlan,
            _accelerationUseDefault,
            _accelerationIsRealValue,
            _accelerationValue);
    }

    private void RefreshDerivedSummary()
    {
        if (ProvinceComboBox is null || DistrictComboBox is null || SoilTypeComboBox is null ||
            ConsequenceClassComboBox is null || DuctilityClassComboBox is null || StructuralCharacteristicComboBox is null ||
            KwTextBox is null || AccelerationGSummaryText is null || GroundAccelerationSummaryText is null ||
            ImportanceFactorSummaryText is null || DesignAccelerationText is null || SpectrumSSummaryText is null ||
            SpectrumTBSummaryText is null || SpectrumTCSummaryText is null || SpectrumTDSummaryText is null ||
            BehaviorFactorSummaryText is null)
        {
            return;
        }

        if (!_isLoadingDocument)
        {
            _lastCalculation = null;
        }

        if (CalculationResultsGrid is not null)
        {
            CalculationResultsGrid.ItemsSource = null;
        }
        if (StructuralResultsGrid is not null)
        {
            StructuralResultsGrid.ItemsSource = null;
        }

        try
        {
            EqlResponseSpectrumParameters p = GetResponseSpectrumParameters();
            AccelerationGSummaryText.Text = FormatSummaryValue(p.AccelerationG);
            GroundAccelerationSummaryText.Text = FormatSummaryValue(p.GroundAcceleration);
            ImportanceFactorSummaryText.Text = FormatSummaryValue(p.ImportanceFactor);
            DesignAccelerationText.Text = FormatSummaryValue(p.DesignAcceleration);
            SpectrumSSummaryText.Text = FormatSummaryValue(p.S);
            SpectrumTBSummaryText.Text = FormatSummaryValue(p.TB);
            SpectrumTCSummaryText.Text = FormatSummaryValue(p.TC);
            SpectrumTDSummaryText.Text = FormatSummaryValue(p.TD);
            BehaviorFactorSummaryText.Text = FormatSummaryValue(p.Q);
        }
        catch (Exception ex) when (ex is InvalidOperationException || ex is FormatException || ex is OverflowException)
        {
            AccelerationGSummaryText.Text = "—";
            GroundAccelerationSummaryText.Text = "—";
            DesignAccelerationText.Text = "—";
            SpectrumSSummaryText.Text = "—";
            SpectrumTBSummaryText.Text = "—";
            SpectrumTCSummaryText.Text = "—";
            SpectrumTDSummaryText.Text = "—";
            BehaviorFactorSummaryText.Text = "—";
        }
    }

    private static string FormatSummaryValue(decimal value) => value.ToString("0.####", CultureInfo.InvariantCulture);

    private void CalculationMethod_Checked(object sender, RoutedEventArgs e)
    {
        if (_isSettingCalculationMethod)
        {
            return;
        }

        if (sender == EquivalentLateralForceRadioButton || sender == ModalResponseSpectrumRadioButton)
        {
            _isSettingCalculationMethod = true;
            try
            {
                ResponseSpectrumRadioButton.IsChecked = true;
            }
            finally
            {
                _isSettingCalculationMethod = false;
            }

            _selectedMethod = "GIA_TRI_PHO";
            ShowToast("Chức năng chưa hỗ trợ", ToastKind.Warning);
            return;
        }

        if (sender == ResponseSpectrumRadioButton)
        {
            _selectedMethod = "GIA_TRI_PHO";
        }
    }

    private void SetCalculationMethod()
    {
        _isSettingCalculationMethod = true;
        try
        {
            ResponseSpectrumRadioButton.IsChecked = true;
            EquivalentLateralForceRadioButton.IsChecked = false;
            ModalResponseSpectrumRadioButton.IsChecked = false;
        }
        finally
        {
            _isSettingCalculationMethod = false;
        }

        _selectedMethod = "GIA_TRI_PHO";
    }

    private void ConsequenceClassComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (ConsequenceClassComboBox.SelectedItem is not System.Windows.Controls.ComboBoxItem item)
        {
            return;
        }

        string consequenceClass = item.Content?.ToString() ?? string.Empty;
        if (!TryGetConsequenceFactor(consequenceClass, out decimal factor))
        {
            return;
        }

        if (ConsequenceFactorTextBox is null || ImportanceFactorSummaryText is null || DesignAccelerationText is null)
        {
            return;
        }

        _selectedConsequenceClass = consequenceClass;
        _consequenceFactor = factor;
        string factorText = factor.ToString("0.##", CultureInfo.InvariantCulture);
        ConsequenceFactorTextBox.Text = factorText;
        ImportanceFactorSummaryText.Text = factorText;
        RefreshDerivedSummary();
    }

    private static bool TryGetConsequenceFactor(string consequenceClass, out decimal factor)
    {
        switch (consequenceClass)
        {
            case "C1":
                factor = 0.8m;
                return true;
            case "C2":
                factor = 1.0m;
                return true;
            case "C3-a":
                factor = 1.2m;
                return true;
            case "C3-b":
                factor = 1.4m;
                return true;
            default:
                factor = default;
                return false;
        }
    }

    private void DuctilityClassComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (DuctilityClassComboBox.SelectedItem is not System.Windows.Controls.ComboBoxItem item)
        {
            return;
        }

        if (StructuralCharacteristicComboBox is null || KwTextBox is null)
        {
            return;
        }

        UpdateDuctilityDependentControls();
        RefreshDerivedSummary();
    }

    private void UpdateDuctilityDependentControls()
    {
        bool isLimitedDuctility = string.Equals(GetSelectedText(DuctilityClassComboBox), "DCL", StringComparison.Ordinal);
        if (StructuralCharacteristicComboBox is null || KwTextBox is null ||
            StructuralCharacteristicLabel is null || KwLabel is null ||
            RegularityByElevationCheckBox is null || RegularityByPlanCheckBox is null)
        {
            return;
        }

        StructuralCharacteristicComboBox.IsEnabled = !isLimitedDuctility;
        KwTextBox.IsEnabled = !isLimitedDuctility;
        StructuralCharacteristicLabel.IsEnabled = !isLimitedDuctility;
        KwLabel.IsEnabled = !isLimitedDuctility;
        RegularityByElevationCheckBox.IsEnabled = !isLimitedDuctility;
        RegularityByPlanCheckBox.IsEnabled = !isLimitedDuctility;
    }

    private void StructuralCharacteristicComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (StructuralCharacteristicComboBox.SelectedItem is not System.Windows.Controls.ComboBoxItem item)
        {
            return;
        }

        _selectedStructuralCharacteristic = item.Content?.ToString() ?? string.Empty;
        if (KwTextBox is null)
        {
            return;
        }

        KwTextBox.Text = "1";
        RefreshDerivedSummary();
    }

    private void ProvinceComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (ProvinceComboBox.SelectedItem is not EqlProvinceRecord province || DistrictComboBox is null)
        {
            return;
        }

        _selectedProvinceId = province.Id;
        SpectrumTypeTextBox.Text = province.SpectrumType.ToString(CultureInfo.InvariantCulture);
        string? previousDistrictName = GetSelectedText(DistrictComboBox);
        EqlDistrictRecord[] districts = _locationData.Districts
            .Where(item => item.ProvinceId == province.Id)
            .ToArray();
        DistrictComboBox.ItemsSource = districts;
        DistrictComboBox.SelectedValue = districts
            .FirstOrDefault(item => string.Equals(item.Name, previousDistrictName, StringComparison.Ordinal))?.Id
            ?? districts.FirstOrDefault()?.Id;
        UpdateSelectedLocationState();
        RefreshDerivedSummary();
    }

    private void SoilTypeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (SoilTypeComboBox.SelectedItem is not System.Windows.Controls.ComboBoxItem item)
        {
            return;
        }

        _selectedSoilType = item.Content?.ToString() ?? string.Empty;
        RefreshDerivedSummary();
    }

    private void KwTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        if (KwTextBox is not null)
        {
            RefreshDerivedSummary();
        }
    }

    private void RegularityByElevationCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        UpdateRegularityByElevation(true);
    }

    private void RegularityByElevationCheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        UpdateRegularityByElevation(false);
    }

    private void RegularityByPlanCheckBox_Checked(object sender, RoutedEventArgs e)
    {
        UpdateRegularityByPlan(true);
    }

    private void RegularityByPlanCheckBox_Unchecked(object sender, RoutedEventArgs e)
    {
        UpdateRegularityByPlan(false);
    }

    private enum ToastKind
    {
        Success,
        Error,
        Warning,
        Information
    }

    private void ShowToast(string message, ToastKind kind)
    {
        if (ToastStackPanel is null || string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        (Color background, string glyph) = kind switch
        {
            ToastKind.Success => (Color.FromRgb(40, 167, 69), "✓"),
            ToastKind.Error => (Color.FromRgb(220, 53, 69), "✕"),
            ToastKind.Warning => (Color.FromRgb(255, 193, 7), "!"),
            _ => (Color.FromRgb(23, 162, 184), "i")
        };

        var content = new Grid();
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var icon = new TextBlock
        {
            Text = glyph,
            Foreground = Brushes.White,
            FontSize = 16,
            FontWeight = FontWeights.Bold,
            Margin = new Thickness(0, 0, 10, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetColumn(icon, 0);
        var text = new TextBlock
        {
            Text = message + Environment.NewLine + DateTime.Now.ToString("dd/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture).ToLowerInvariant(),
            Foreground = Brushes.White,
            FontSize = 11,
            TextWrapping = TextWrapping.Wrap,
            VerticalAlignment = VerticalAlignment.Center
        };
        Grid.SetColumn(text, 1);
        content.Children.Add(icon);
        content.Children.Add(text);

        var toast = new Border
        {
            Width = 200,
            MinHeight = 48,
            Margin = new Thickness(0, 0, 0, 5),
            Padding = new Thickness(8, 5, 8, 5),
            CornerRadius = new CornerRadius(5),
            Background = new SolidColorBrush(background),
            Child = content,
            Opacity = 0
        };
        ToastStackPanel.Children.Insert(0, toast);
        toast.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300)));

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            var fadeOut = new DoubleAnimation(0, TimeSpan.FromMilliseconds(300));
            fadeOut.Completed += (_, _) => ToastStackPanel.Children.Remove(toast);
            toast.BeginAnimation(OpacityProperty, fadeOut);
        };
        timer.Start();
    }

    private void UpdateRegularityByElevation(bool isRegular)
    {
        _regularityByElevation = isRegular;
        if (!_isLoadingDocument)
        {
            RefreshDerivedSummary();
        }
    }

    private void UpdateRegularityByPlan(bool isRegular)
    {
        _regularityByPlan = isRegular;
        if (!_isLoadingDocument)
        {
            RefreshDerivedSummary();
        }
    }

    private void InfoLink_Click(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement { Tag: string url }
            || !Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể mở liên kết", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        e.Handled = true;
    }

    private void ReferenceAcceleration_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        var dialog = new AccelerationOptionWindow(
            _accelerationUseDefault,
            _accelerationIsRealValue,
            _accelerationValue)
        {
            Owner = this
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        _accelerationUseDefault = dialog.UseDefaultByLocation;
        _accelerationIsRealValue = dialog.IsRealValue;
        _accelerationValue = dialog.Value;
        ReferenceAccelerationText.Text = _accelerationUseDefault
            ? "Theo địa danh"
            : $"Tùy chỉnh: {_accelerationValue.ToString("0.##", CultureInfo.InvariantCulture)}";
        RefreshDerivedSummary();
    }

    private void HelpUserGuide_Click(object sender, RoutedEventArgs e)
    {
        string guidePath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            "original",
            "data",
            "docs",
            "EQL- Huong dan su dung.pdf");

        if (!File.Exists(guidePath))
        {
            MessageBox.Show(this, "Không tìm thấy tài liệu hướng dẫn sử dụng.", "Trợ giúp", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = guidePath,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Không thể mở hướng dẫn sử dụng", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void HelpAbout_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            this,
            "HA EQL\n\nCông cụ tính toán phổ phản ứng công trình.",
            "Giới thiệu",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
