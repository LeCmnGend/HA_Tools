using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace HA_EQL;

public class MainWindow : Window, IComponentConnector
{
	private enum ToastKind
	{
		Success,
		Error,
		Warning,
		Information
	}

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

	private EqlQc02ReferenceData _locationData;

	internal Image TitleIcon;

	internal TextBlock DocumentTitleText;

	internal Image ImportEtabsToolbarIcon;

	internal ComboBox ProvinceComboBox;

	internal ComboBox DistrictComboBox;

	internal TextBox SpectrumTypeTextBox;

	internal ComboBox SoilTypeComboBox;

	internal TextBlock ReferenceAccelerationText;

	internal Image ProvinceInfoIcon;

	internal Image SoilInfoIcon;

	internal Image AccelerationInfoIcon;

	internal Label StructuralCharacteristicLabel;

	internal Label KwLabel;

	internal ComboBox ConsequenceClassComboBox;

	internal TextBox ConsequenceFactorTextBox;

	internal Image ConsequenceInfoIcon;

	internal ComboBox DuctilityClassComboBox;

	internal ComboBox StructuralCharacteristicComboBox;

	internal TextBox KwTextBox;

	internal CheckBox RegularityByElevationCheckBox;

	internal CheckBox RegularityByPlanCheckBox;

	internal TextBlock AccelerationGSummaryText;

	internal TextBlock GroundAccelerationSummaryText;

	internal TextBlock ImportanceFactorSummaryText;

	internal TextBlock DesignAccelerationText;

	internal TextBlock SpectrumSSummaryText;

	internal TextBlock SpectrumTBSummaryText;

	internal TextBlock SpectrumTCSummaryText;

	internal TextBlock SpectrumTDSummaryText;

	internal TextBlock BehaviorFactorSummaryText;

	internal RadioButton ResponseSpectrumRadioButton;

	internal RadioButton EquivalentLateralForceRadioButton;

	internal RadioButton ModalResponseSpectrumRadioButton;

	internal DataGrid CalculationResultsGrid;

	internal DataGrid StructuralResultsGrid;

	internal StackPanel ToastStackPanel;

	private bool _contentLoaded;

	public MainWindow()
	{
		InitializeComponent();
		UpdateDuctilityDependentControls();
		string text = Path.Combine(AppContext.BaseDirectory, "Assets", "embedded", "assets", "images", "button", "load_etabs_sap.png");
		if (File.Exists(text))
		{
			ImportEtabsToolbarIcon.Source = new BitmapImage(new Uri(text, UriKind.Absolute));
		}
		LoadButtonInfoIcon(ProvinceInfoIcon);
		LoadButtonInfoIcon(SoilInfoIcon);
		LoadButtonInfoIcon(AccelerationInfoIcon);
		LoadButtonInfoIcon(ConsequenceInfoIcon);
		_selectedSoilType = GetSelectedText(SoilTypeComboBox);
		_selectedConsequenceClass = GetSelectedText(ConsequenceClassComboBox);
		if (TryGetConsequenceFactor(_selectedConsequenceClass, out var factor))
		{
			_consequenceFactor = factor;
			ConsequenceFactorTextBox.Text = FormatSummaryValue(factor);
		}
		_selectedStructuralCharacteristic = GetSelectedText(StructuralCharacteristicComboBox);
		_regularityByElevation = RegularityByElevationCheckBox.IsChecked == true;
		_regularityByPlan = RegularityByPlanCheckBox.IsChecked == true;
		_locationData = EqlQc02ReferenceData.Load(AppContext.BaseDirectory);
		SetReferenceLocation(0, "Thanh Hóa", 0, "Huyện Bá Thước");
		RefreshDerivedSummary();
		Title = "HA EQL";
		SetDocumentFileName(null);
		string text2 = Path.Combine(AppContext.BaseDirectory, "Assets", "embedded", "assets", "logo", "icon_eql_2026.ico");
		if (File.Exists(text2))
		{
			BitmapImage source = (BitmapImage)(Icon = new BitmapImage(new Uri(text2, UriKind.Absolute)));
			TitleIcon.Source = source;
		}
	}

	private static void LoadButtonInfoIcon(Image image)
	{
		string text = Path.Combine(AppContext.BaseDirectory, "Assets", "embedded", "assets", "images", "button", "info-32.png");
		if (File.Exists(text))
		{
			image.Source = new BitmapImage(new Uri(text, UriKind.Absolute));
		}
	}

	private void SetReferenceLocation(int provinceId, string? provinceName, int districtId, string? districtName)
	{
		bool isLoadingDocument = _isLoadingDocument;
		_isLoadingDocument = true;
		try
		{
			ProvinceComboBox.ItemsSource = _locationData.Provinces;
			ComboBox provinceComboBox = ProvinceComboBox;
			EqlProvinceRecord eqlProvinceRecord = _locationData.Provinces.FirstOrDefault((EqlProvinceRecord item) => string.Equals(item.Name, provinceName, StringComparison.Ordinal));
			int? num;
			if (eqlProvinceRecord == null)
			{
				EqlProvinceRecord eqlProvinceRecord2 = _locationData.Provinces.FirstOrDefault((EqlProvinceRecord item) => provinceId > 0 && item.Id == provinceId);
				num = ((eqlProvinceRecord2 != null) ? new int?(eqlProvinceRecord2.Id) : _locationData.Provinces.FirstOrDefault()?.Id);
			}
			else
			{
				num = eqlProvinceRecord.Id;
			}
			provinceComboBox.SelectedValue = num;
			EqlProvinceRecord province = ProvinceComboBox.SelectedItem as EqlProvinceRecord;
			IReadOnlyList<EqlDistrictRecord> readOnlyList = ((province == null) ? Array.Empty<EqlDistrictRecord>() : _locationData.Districts.Where((EqlDistrictRecord item) => item.ProvinceId == province.Id).ToArray());
			DistrictComboBox.ItemsSource = readOnlyList;
			ComboBox districtComboBox = DistrictComboBox;
			EqlDistrictRecord eqlDistrictRecord = readOnlyList.FirstOrDefault((EqlDistrictRecord item) => string.Equals(item.Name, districtName, StringComparison.Ordinal));
			int? num2;
			if (eqlDistrictRecord == null)
			{
				EqlDistrictRecord eqlDistrictRecord2 = readOnlyList.FirstOrDefault((EqlDistrictRecord item) => districtId > 0 && item.Id == districtId);
				num2 = ((eqlDistrictRecord2 != null) ? new int?(eqlDistrictRecord2.Id) : readOnlyList.FirstOrDefault()?.Id);
			}
			else
			{
				num2 = eqlDistrictRecord.Id;
			}
			districtComboBox.SelectedValue = num2;
			UpdateSelectedLocationState();
		}
		finally
		{
			_isLoadingDocument = isLoadingDocument;
		}
	}

	private void UpdateSelectedLocationState()
	{
		if (ProvinceComboBox.SelectedItem is EqlProvinceRecord eqlProvinceRecord)
		{
			_selectedProvinceId = eqlProvinceRecord.Id;
			SpectrumTypeTextBox.Text = eqlProvinceRecord.SpectrumType.ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			_selectedProvinceId = 0;
			SpectrumTypeTextBox.Text = string.Empty;
		}
		_selectedDistrictId = ((DistrictComboBox.SelectedItem is EqlDistrictRecord eqlDistrictRecord) ? eqlDistrictRecord.Id : 0);
	}

	public void SetDocumentFileName(string? filePath)
	{
		string text = (string.IsNullOrWhiteSpace(filePath) ? "[Unsaved File]" : ("[" + Path.GetFileName(filePath) + "]"));
		DocumentTitleText.Text = "HA EQL - File = " + text;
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
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "Open",
			Filter = "EQL 2026 project files (*.eql26)|*.eql26|HA EQL project files (*.eql)|*.eql|All files (*.*)|*.*",
			CheckFileExists = true,
			Multiselect = false
		};
		if (openFileDialog.ShowDialog(this) != true)
		{
			return;
		}
		try
		{
			EqlProjectFile eqlProjectFile = EqlProjectFileStore.Load(openFileDialog.FileName);
			ApplyProjectDocument(eqlProjectFile);
			_nativeTables = eqlProjectFile.NativeTables;
			_currentFilePath = openFileDialog.FileName;
			SetDocumentFileName(_currentFilePath);
			ShowToast("Đã mở file", ToastKind.Success);
			if (eqlProjectFile.NativeTables != null)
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
		}
		else
		{
			SaveProjectToPath(_currentFilePath);
		}
	}

	private void SaveAsFile_Click(object sender, RoutedEventArgs e)
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Save As",
			Filter = "EQL 2026 project files (*.eql26)|*.eql26|HA EQL project files (*.eql)|*.eql|All files (*.*)|*.*",
			FilterIndex = ((_nativeTables != null) ? 1 : 2),
			DefaultExt = ((_nativeTables == null) ? ".eql" : ".eql26"),
			AddExtension = true,
			OverwritePrompt = true
		};
		if (saveFileDialog.ShowDialog(this) == true)
		{
			SaveProjectToPath(saveFileDialog.FileName);
		}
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
		decimal result = 1.0m;
		decimal.TryParse(KwTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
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
				Kw = result,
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
			LastCalculation = ((_lastCalculation != null && string.Equals(_lastCalculation.Method, _selectedMethod, StringComparison.Ordinal)) ? _lastCalculation : null)
		};
	}

	private void ApplyProjectDocument(EqlProjectFile document)
	{
		_isLoadingDocument = true;
		try
		{
			EqlBuildingLocation eqlBuildingLocation = document.DesignConfig?.BuildingLocation ?? new EqlBuildingLocation();
			EqlGeneralInfo eqlGeneralInfo = document.GeneralInfo ?? new EqlGeneralInfo();
			SetReferenceLocation(eqlBuildingLocation.ProvinceId, eqlBuildingLocation.ProvinceLabel, eqlBuildingLocation.DistrictId, eqlBuildingLocation.DistrictLabel);
			SelectComboItem(SoilTypeComboBox, eqlGeneralInfo.SoilType, SoilIndex(eqlGeneralInfo.SoilType));
			SelectComboItem(ConsequenceClassComboBox, eqlGeneralInfo.ConsequenceClass, -1);
			SelectComboItem(DuctilityClassComboBox, eqlGeneralInfo.DuctilityClass, -1);
			SelectComboItem(StructuralCharacteristicComboBox, StructuralCharacteristicLabelForId(eqlGeneralInfo.StructuralCharacteristicId), -1);
			KwTextBox.Text = eqlGeneralInfo.Kw.ToString("0.##", CultureInfo.InvariantCulture);
			_regularityByElevation = eqlGeneralInfo.RegularityByElevation;
			_regularityByPlan = eqlGeneralInfo.RegularityByPlan;
			RegularityByElevationCheckBox.IsChecked = _regularityByElevation;
			RegularityByPlanCheckBox.IsChecked = _regularityByPlan;
			SetCalculationMethod();
			EqlAccelerationOption eqlAccelerationOption = eqlGeneralInfo.AccelerationOption ?? new EqlAccelerationOption();
			_accelerationUseDefault = eqlAccelerationOption.UseDefaultByLocation;
			_accelerationIsRealValue = eqlAccelerationOption.IsRealValue;
			_accelerationValue = eqlAccelerationOption.Value;
			ReferenceAccelerationText.Text = (_accelerationUseDefault ? "Theo địa danh" : ("Tùy chỉnh: " + _accelerationValue.ToString("0.##", CultureInfo.InvariantCulture)));
			_importedStructuralModel = document.StructuralModel;
		}
		finally
		{
			_isLoadingDocument = false;
		}
		RefreshDerivedSummary();
		_lastCalculation = ((document.LastCalculation != null && string.Equals(document.LastCalculation.Method, _selectedMethod, StringComparison.Ordinal)) ? document.LastCalculation : null);
		DisplayLastCalculation();
	}

	private static string GetSelectedText(ComboBox comboBox)
	{
		object selectedItem = comboBox.SelectedItem;
		if (!(selectedItem is ComboBoxItem { Content: var content }))
		{
			if (!(selectedItem is EqlProvinceRecord eqlProvinceRecord))
			{
				if (selectedItem is EqlDistrictRecord eqlDistrictRecord)
				{
					return eqlDistrictRecord.Name;
				}
				return string.Empty;
			}
			return eqlProvinceRecord.Name;
		}
		return content?.ToString() ?? string.Empty;
	}

	private static void SelectComboItem(ComboBox comboBox, string? label, int fallbackIndex)
	{
		if (!string.IsNullOrWhiteSpace(label))
		{
			for (int i = 0; i < comboBox.Items.Count; i++)
			{
				if (string.Equals((comboBox.Items[i] as ComboBoxItem)?.Content?.ToString(), label, StringComparison.Ordinal))
				{
					comboBox.SelectedIndex = i;
					return;
				}
				object obj = comboBox.Items[i];
				string a;
				if (obj is EqlProvinceRecord eqlProvinceRecord)
				{
					a = eqlProvinceRecord.Name;
				}
				else
				{
					a = ((!(obj is EqlDistrictRecord eqlDistrictRecord)) ? string.Empty : eqlDistrictRecord.Name);
				}
				if (string.Equals(a, label, StringComparison.Ordinal))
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
			_ => 2, 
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
			_ => label ?? string.Empty, 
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
			_ => id ?? string.Empty, 
		};
	}

	private void DistrictComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		UpdateSelectedLocationState();
		RefreshDerivedSummary();
	}

	private void RunCalculation_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (CheckCalculationInputs())
			{
				_lastCalculation = null;
				DisplayLastCalculation();
				_lastCalculation = EqlResponseSpectrumCalculator.CalculateSpectrum(GetResponseSpectrumParameters());
				DisplayLastCalculation();
			}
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
			if (_lastCalculation != null)
			{
				EqlProvinceRecord eqlProvinceRecord = (EqlProvinceRecord)ProvinceComboBox.SelectedItem;
				EqlDistrictRecord eqlDistrictRecord = (EqlDistrictRecord)DistrictComboBox.SelectedItem;
				EqlOriginalCalculationBridge.Calculate(_selectedMethod, _importedStructuralModel, eqlProvinceRecord.Id, eqlDistrictRecord.Id, GetSelectedText(SoilTypeComboBox), GetSelectedText(ConsequenceClassComboBox), GetSelectedText(DuctilityClassComboBox), GetSelectedText(StructuralCharacteristicComboBox), decimal.Parse(KwTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture), _regularityByElevation, _regularityByPlan, _accelerationUseDefault, _accelerationIsRealValue, _accelerationValue);
				string a = EqlOriginalCalculationBridge.ExportResult();
				if (string.Equals(a, "Success", StringComparison.OrdinalIgnoreCase))
				{
					ShowToast("Đã xuất kết quả theo mẫu của EQL gốc", ToastKind.Success);
				}
				else if (string.Equals(a, "Failed", StringComparison.OrdinalIgnoreCase))
				{
					ShowToast("EQL gốc không xuất được tệp kết quả", ToastKind.Error);
				}
			}
		}
		catch (Exception ex)
		{
			ShowToast(ex.Message, ToastKind.Error);
		}
	}

	private void CopyResults_Click(object sender, RoutedEventArgs e)
	{
		if (_lastCalculation == null || _lastCalculation.Method != "GIA_TRI_PHO" || _lastCalculation.SpectrumPoints.Count < 41)
		{
			ShowToast("Hãy tính giá trị phổ trước khi sao chép", ToastKind.Warning);
			return;
		}
		try
		{
			IEnumerable<string> values = from point in _lastCalculation.SpectrumPoints.Take(41)
				select point.Period.ToString("0.0000", CultureInfo.InvariantCulture) + "\t" + Math.Round(point.Sd, 4).ToString("0.0000", CultureInfo.InvariantCulture);
			Clipboard.SetText(string.Join("\n", values));
			ShowToast("Đã sao chép số liệu phổ", ToastKind.Success);
		}
		catch (ExternalException ex)
		{
			ShowToast("Không thể sao chép số liệu: " + ex.Message, ToastKind.Error);
		}
	}

	private bool CheckCalculationInputs()
	{
		if (!decimal.TryParse(KwTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
		{
			ShowToast("Hệ số kw phải là số hợp lệ", ToastKind.Warning);
			KwTextBox.Focus();
			KwTextBox.SelectAll();
			return false;
		}
		if (result < 0.5m && MessageBox.Show(this, "Hệ số kw nhỏ hơn 0,5. Tiếp tục tính toán?", "Xác nhận hệ số kw", MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			KwTextBox.Focus();
			KwTextBox.SelectAll();
			return false;
		}
		if (!string.Equals(_selectedMethod, "GIA_TRI_PHO", StringComparison.Ordinal) && (_importedStructuralModel == null || _importedStructuralModel.Stories.Count == 0))
		{
			ShowToast("Phương pháp này cần dữ liệu tầng và khối lượng từ ETABS/MDB", ToastKind.Warning);
			return false;
		}
		return true;
	}

	private void DisplayLastCalculation()
	{
		if (_lastCalculation == null || !string.Equals(_lastCalculation.Method, _selectedMethod, StringComparison.Ordinal))
		{
			CalculationResultsGrid.ItemsSource = null;
			StructuralResultsGrid.ItemsSource = null;
			return;
		}
		bool flag = string.Equals(_lastCalculation.Method, "GIA_TRI_PHO", StringComparison.Ordinal);
		CalculationResultsGrid.ItemsSource = (flag ? _lastCalculation.SpectrumPoints : null);
		StructuralResultsGrid.ItemsSource = (flag ? null : _lastCalculation.StructuralForces);
		CalculationResultsGrid.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		StructuralResultsGrid.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
	}

	private async void ImportMdb_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog dialog = new OpenFileDialog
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
			IReadOnlyList<string> readOnlyList = await Task.Run(() => EqlOriginalImportBridge.ListMdbModalCases(dialog.FileName));
			string modalCase = ((readOnlyList.Count == 1) ? readOnlyList[0] : SelectMdbModalCase(readOnlyList));
			if (modalCase != null && !string.IsNullOrWhiteSpace(modalCase))
			{
				EqlStructuralModel eqlStructuralModel = await Task.Run(() => EqlOriginalImportBridge.ReadMdb(dialog.FileName, modalCase));
				ApplyImportedStructuralModel(eqlStructuralModel);
				ShowToast($"Đã nạp {eqlStructuralModel.Stories.Count} tầng và {eqlStructuralModel.Modes.Count} mode từ MDB", ToastKind.Success);
				RunCalculation_Click(sender, e);
			}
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
			EqlStructuralModel eqlStructuralModel = await EqlOriginalImportBridge.ReadEtabsAsync(this);
			ApplyImportedStructuralModel(eqlStructuralModel);
			ShowToast($"Đã nạp {eqlStructuralModel.Stories.Count} tầng và {eqlStructuralModel.Modes.Count} mode từ ETABS", ToastKind.Success);
			RunCalculation_Click(sender, e);
		}
		catch (Exception ex)
		{
			ShowToast(ex.Message, ToastKind.Error);
		}
	}

	private string? SelectMdbModalCase(IReadOnlyList<string> cases)
	{
		Window dialog = new Window
		{
			Title = "Chọn trường hợp dao động",
			Owner = this,
			Width = 390.0,
			Height = 210.0,
			WindowStartupLocation = WindowStartupLocation.CenterOwner,
			ResizeMode = ResizeMode.NoResize
		};
		Grid grid = new Grid
		{
			Margin = new Thickness(12.0)
		};
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = new GridLength(1.0, GridUnitType.Star)
		});
		grid.RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Auto
		});
		ListBox caseList = new ListBox
		{
			ItemsSource = cases,
			SelectedIndex = ((cases.Count <= 0) ? (-1) : 0)
		};
		grid.Children.Add(caseList);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right,
			Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
		};
		Button button = new Button
		{
			Content = "Chọn",
			Width = 78.0,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0),
			IsDefault = true
		};
		button.Click += (object _, RoutedEventArgs _) =>
		{
			if (caseList.SelectedItem is string)
			{
				dialog.DialogResult = true;
			}
		};
		Button element = new Button
		{
			Content = "Hủy",
			Width = 78.0,
			IsCancel = true
		};
		stackPanel.Children.Add(button);
		stackPanel.Children.Add(element);
		Grid.SetRow(stackPanel, 1);
		grid.Children.Add(stackPanel);
		dialog.Content = grid;
		if (dialog.ShowDialog() != true)
		{
			return null;
		}
		return caseList.SelectedItem as string;
	}

	internal void ApplyImportedStructuralModel(EqlStructuralModel model)
	{
		_importedStructuralModel = model ?? throw new ArgumentNullException("model");
		_lastCalculation = null;
		CalculationResultsGrid.ItemsSource = null;
		StructuralResultsGrid.ItemsSource = null;
	}

	private EqlResponseSpectrumParameters GetResponseSpectrumParameters()
	{
		EqlProvinceRecord obj = ProvinceComboBox.SelectedItem as EqlProvinceRecord;
		if (obj == null || !(DistrictComboBox.SelectedItem is EqlDistrictRecord district) || !(ConsequenceClassComboBox.SelectedItem is ComboBoxItem comboBoxItem) || !(DuctilityClassComboBox.SelectedItem is ComboBoxItem comboBoxItem2) || !(SoilTypeComboBox.SelectedItem is ComboBoxItem comboBoxItem3) || !decimal.TryParse(KwTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
		{
			throw new InvalidOperationException("Kiểm tra địa danh, cấp hậu quả, cấp dẻo, loại nền đất và hệ số kw.");
		}
		return EqlResponseSpectrumCalculator.CalculateParameters(obj, district, comboBoxItem3.Content?.ToString() ?? string.Empty, comboBoxItem.Content?.ToString() ?? string.Empty, comboBoxItem2.Content?.ToString() ?? string.Empty, GetSelectedText(StructuralCharacteristicComboBox), result, _regularityByElevation, _regularityByPlan, _accelerationUseDefault, _accelerationIsRealValue, _accelerationValue);
	}

	private void RefreshDerivedSummary()
	{
		if (ProvinceComboBox == null || DistrictComboBox == null || SoilTypeComboBox == null || ConsequenceClassComboBox == null || DuctilityClassComboBox == null || StructuralCharacteristicComboBox == null || KwTextBox == null || AccelerationGSummaryText == null || GroundAccelerationSummaryText == null || ImportanceFactorSummaryText == null || DesignAccelerationText == null || SpectrumSSummaryText == null || SpectrumTBSummaryText == null || SpectrumTCSummaryText == null || SpectrumTDSummaryText == null || BehaviorFactorSummaryText == null)
		{
			return;
		}
		if (!_isLoadingDocument)
		{
			_lastCalculation = null;
		}
		if (CalculationResultsGrid != null)
		{
			CalculationResultsGrid.ItemsSource = null;
		}
		if (StructuralResultsGrid != null)
		{
			StructuralResultsGrid.ItemsSource = null;
		}
		try
		{
			EqlResponseSpectrumParameters responseSpectrumParameters = GetResponseSpectrumParameters();
			AccelerationGSummaryText.Text = FormatSummaryValue(responseSpectrumParameters.AccelerationG);
			GroundAccelerationSummaryText.Text = FormatSummaryValue(responseSpectrumParameters.GroundAcceleration);
			ImportanceFactorSummaryText.Text = FormatSummaryValue(responseSpectrumParameters.ImportanceFactor);
			DesignAccelerationText.Text = FormatSummaryValue(responseSpectrumParameters.DesignAcceleration);
			SpectrumSSummaryText.Text = FormatSummaryValue(responseSpectrumParameters.S);
			SpectrumTBSummaryText.Text = FormatSummaryValue(responseSpectrumParameters.TB);
			SpectrumTCSummaryText.Text = FormatSummaryValue(responseSpectrumParameters.TC);
			SpectrumTDSummaryText.Text = FormatSummaryValue(responseSpectrumParameters.TD);
			BehaviorFactorSummaryText.Text = FormatSummaryValue(responseSpectrumParameters.Q);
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

	private static string FormatSummaryValue(decimal value)
	{
		return value.ToString("0.####", CultureInfo.InvariantCulture);
	}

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
		}
		else if (sender == ResponseSpectrumRadioButton)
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

	private void ConsequenceClassComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ConsequenceClassComboBox.SelectedItem is ComboBoxItem { Content: var content })
		{
			string text = content?.ToString() ?? string.Empty;
			if (TryGetConsequenceFactor(text, out var factor) && ConsequenceFactorTextBox != null && ImportanceFactorSummaryText != null && DesignAccelerationText != null)
			{
				_selectedConsequenceClass = text;
				_consequenceFactor = factor;
				string text2 = factor.ToString("0.##", CultureInfo.InvariantCulture);
				ConsequenceFactorTextBox.Text = text2;
				ImportanceFactorSummaryText.Text = text2;
				RefreshDerivedSummary();
			}
		}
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
			factor = 0m;
			return false;
		}
	}

	private void DuctilityClassComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (DuctilityClassComboBox.SelectedItem is ComboBoxItem && StructuralCharacteristicComboBox != null && KwTextBox != null)
		{
			UpdateDuctilityDependentControls();
			RefreshDerivedSummary();
		}
	}

	private void UpdateDuctilityDependentControls()
	{
		bool flag = string.Equals(GetSelectedText(DuctilityClassComboBox), "DCL", StringComparison.Ordinal);
		if (StructuralCharacteristicComboBox != null && KwTextBox != null && StructuralCharacteristicLabel != null && KwLabel != null && RegularityByElevationCheckBox != null && RegularityByPlanCheckBox != null)
		{
			StructuralCharacteristicComboBox.IsEnabled = !flag;
			KwTextBox.IsEnabled = !flag;
			StructuralCharacteristicLabel.IsEnabled = !flag;
			KwLabel.IsEnabled = !flag;
			RegularityByElevationCheckBox.IsEnabled = !flag;
			RegularityByPlanCheckBox.IsEnabled = !flag;
		}
	}

	private void StructuralCharacteristicComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (StructuralCharacteristicComboBox.SelectedItem is ComboBoxItem comboBoxItem)
		{
			_selectedStructuralCharacteristic = comboBoxItem.Content?.ToString() ?? string.Empty;
			if (KwTextBox != null)
			{
				KwTextBox.Text = "1";
				RefreshDerivedSummary();
			}
		}
	}

	private void ProvinceComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		object selectedItem = ProvinceComboBox.SelectedItem;
		EqlProvinceRecord province = selectedItem as EqlProvinceRecord;
		if (province != null && DistrictComboBox != null)
		{
			_selectedProvinceId = province.Id;
			SpectrumTypeTextBox.Text = province.SpectrumType.ToString(CultureInfo.InvariantCulture);
			string previousDistrictName = GetSelectedText(DistrictComboBox);
			EqlDistrictRecord[] array = _locationData.Districts.Where((EqlDistrictRecord item) => item.ProvinceId == province.Id).ToArray();
			DistrictComboBox.ItemsSource = array;
			ComboBox districtComboBox = DistrictComboBox;
			EqlDistrictRecord eqlDistrictRecord = array.FirstOrDefault((EqlDistrictRecord item) => string.Equals(item.Name, previousDistrictName, StringComparison.Ordinal));
			districtComboBox.SelectedValue = ((eqlDistrictRecord != null) ? new int?(eqlDistrictRecord.Id) : array.FirstOrDefault()?.Id);
			UpdateSelectedLocationState();
			RefreshDerivedSummary();
		}
	}

	private void SoilTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (SoilTypeComboBox.SelectedItem is ComboBoxItem comboBoxItem)
		{
			_selectedSoilType = comboBoxItem.Content?.ToString() ?? string.Empty;
			RefreshDerivedSummary();
		}
	}

	private void KwTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (KwTextBox != null)
		{
			RefreshDerivedSummary();
		}
	}

	private void RegularityByElevationCheckBox_Checked(object sender, RoutedEventArgs e)
	{
		UpdateRegularityByElevation(isRegular: true);
	}

	private void RegularityByElevationCheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		UpdateRegularityByElevation(isRegular: false);
	}

	private void RegularityByPlanCheckBox_Checked(object sender, RoutedEventArgs e)
	{
		UpdateRegularityByPlan(isRegular: true);
	}

	private void RegularityByPlanCheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		UpdateRegularityByPlan(isRegular: false);
	}

	private void ShowToast(string message, ToastKind kind)
	{
		if (ToastStackPanel == null || string.IsNullOrWhiteSpace(message))
		{
			return;
		}
		(Color, string) tuple = kind switch
		{
			ToastKind.Success => (Color.FromRgb(40, 167, 69), "✓"), 
			ToastKind.Error => (Color.FromRgb(220, 53, 69), "✕"), 
			ToastKind.Warning => (Color.FromRgb(byte.MaxValue, 193, 7), "!"), 
			_ => (Color.FromRgb(23, 162, 184), "i"), 
		};
		Color item = tuple.Item1;
		string item2 = tuple.Item2;
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		TextBlock element = new TextBlock
		{
			Text = item2,
			Foreground = Brushes.White,
			FontSize = 16.0,
			FontWeight = FontWeights.Bold,
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element, 0);
		TextBlock element2 = new TextBlock
		{
			Text = message + Environment.NewLine + DateTime.Now.ToString("dd/MM/yyyy h:mm:ss tt", CultureInfo.InvariantCulture).ToLowerInvariant(),
			Foreground = Brushes.White,
			FontSize = 11.0,
			TextWrapping = TextWrapping.Wrap,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element2, 1);
		grid.Children.Add(element);
		grid.Children.Add(element2);
		Border toast = new Border
		{
			Width = 200.0,
			MinHeight = 48.0,
			Margin = new Thickness(0.0, 0.0, 0.0, 5.0),
			Padding = new Thickness(8.0, 5.0, 8.0, 5.0),
			CornerRadius = new CornerRadius(5.0),
			Background = new SolidColorBrush(item),
			Child = grid,
			Opacity = 0.0
		};
		ToastStackPanel.Children.Insert(0, toast);
		toast.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(300.0)));
		DispatcherTimer timer = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds(3.0)
		};
		timer.Tick += (object _, EventArgs _) =>
		{
			timer.Stop();
			DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, TimeSpan.FromMilliseconds(300.0));
			doubleAnimation.Completed += (object obj, EventArgs e) =>
			{
				ToastStackPanel.Children.Remove(toast);
			};
			toast.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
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
		if (sender is FrameworkElement { Tag: string tag } && Uri.TryCreate(tag, UriKind.Absolute, out var result) && (!(result.Scheme != Uri.UriSchemeHttp) || !(result.Scheme != Uri.UriSchemeHttps)))
		{
			try
			{
				Process.Start(new ProcessStartInfo(result.AbsoluteUri)
				{
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Không thể mở liên kết", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			e.Handled = true;
		}
	}

	private void ReferenceAcceleration_Click(object sender, MouseButtonEventArgs e)
	{
		AccelerationOptionWindow accelerationOptionWindow = new AccelerationOptionWindow(_accelerationUseDefault, _accelerationIsRealValue, _accelerationValue)
		{
			Owner = this
		};
		if (accelerationOptionWindow.ShowDialog() == true)
		{
			_accelerationUseDefault = accelerationOptionWindow.UseDefaultByLocation;
			_accelerationIsRealValue = accelerationOptionWindow.IsRealValue;
			_accelerationValue = accelerationOptionWindow.Value;
			ReferenceAccelerationText.Text = (_accelerationUseDefault ? "Theo địa danh" : ("Tùy chỉnh: " + _accelerationValue.ToString("0.##", CultureInfo.InvariantCulture)));
			RefreshDerivedSummary();
		}
	}

	private void HelpUserGuide_Click(object sender, RoutedEventArgs e)
	{
		string text = Path.Combine(AppContext.BaseDirectory, "Assets", "original", "data", "docs", "EQL- Huong dan su dung.pdf");
		if (!File.Exists(text))
		{
			MessageBox.Show(this, "Không tìm thấy tài liệu hướng dẫn sử dụng.", "Trợ giúp", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show(this, ex.Message, "Không thể mở hướng dẫn sử dụng", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void HelpAbout_Click(object sender, RoutedEventArgs e)
	{
		MessageBox.Show(this, "HA EQL\n\nCông cụ tính toán phổ phản ứng công trình.", "Giới thiệu", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.14.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/HA EQL;component/mainwindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "10.0.14.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			((Border)target).MouseLeftButtonDown += TitleBar_MouseLeftButtonDown;
			break;
		case 2:
			TitleIcon = (Image)target;
			break;
		case 3:
			DocumentTitleText = (TextBlock)target;
			break;
		case 4:
			((Button)target).Click += WindowMinimize_Click;
			break;
		case 5:
			((Button)target).Click += WindowClose_Click;
			break;
		case 6:
			((MenuItem)target).Click += NewFile_Click;
			break;
		case 7:
			((MenuItem)target).Click += OpenFile_Click;
			break;
		case 8:
			((MenuItem)target).Click += SaveFile_Click;
			break;
		case 9:
			((MenuItem)target).Click += SaveAsFile_Click;
			break;
		case 10:
			((MenuItem)target).Click += WindowClose_Click;
			break;
		case 11:
			((MenuItem)target).Click += HelpUserGuide_Click;
			break;
		case 12:
			((MenuItem)target).Click += HelpAbout_Click;
			break;
		case 13:
			((Button)target).Click += NewFile_Click;
			break;
		case 14:
			((Button)target).Click += OpenFile_Click;
			break;
		case 15:
			((Button)target).Click += SaveFile_Click;
			break;
		case 16:
			((Button)target).Click += ImportEtabs_Click;
			break;
		case 17:
			ImportEtabsToolbarIcon = (Image)target;
			break;
		case 18:
			((Button)target).Click += ImportMdb_Click;
			break;
		case 19:
			((Button)target).Click += RunCalculation_Click;
			break;
		case 20:
			((Button)target).Click += ExportCalculation_Click;
			break;
		case 21:
			((Button)target).Click += CopyResults_Click;
			break;
		case 22:
			ProvinceComboBox = (ComboBox)target;
			ProvinceComboBox.SelectionChanged += ProvinceComboBox_SelectionChanged;
			break;
		case 23:
			DistrictComboBox = (ComboBox)target;
			DistrictComboBox.SelectionChanged += DistrictComboBox_SelectionChanged;
			break;
		case 24:
			SpectrumTypeTextBox = (TextBox)target;
			break;
		case 25:
			SoilTypeComboBox = (ComboBox)target;
			SoilTypeComboBox.SelectionChanged += SoilTypeComboBox_SelectionChanged;
			break;
		case 26:
			ReferenceAccelerationText = (TextBlock)target;
			ReferenceAccelerationText.MouseLeftButtonUp += ReferenceAcceleration_Click;
			break;
		case 27:
			ProvinceInfoIcon = (Image)target;
			ProvinceInfoIcon.MouseLeftButtonUp += InfoLink_Click;
			break;
		case 28:
			SoilInfoIcon = (Image)target;
			SoilInfoIcon.MouseLeftButtonUp += InfoLink_Click;
			break;
		case 29:
			AccelerationInfoIcon = (Image)target;
			AccelerationInfoIcon.MouseLeftButtonUp += InfoLink_Click;
			break;
		case 30:
			StructuralCharacteristicLabel = (Label)target;
			break;
		case 31:
			KwLabel = (Label)target;
			break;
		case 32:
			ConsequenceClassComboBox = (ComboBox)target;
			ConsequenceClassComboBox.SelectionChanged += ConsequenceClassComboBox_SelectionChanged;
			break;
		case 33:
			ConsequenceFactorTextBox = (TextBox)target;
			break;
		case 34:
			ConsequenceInfoIcon = (Image)target;
			ConsequenceInfoIcon.MouseLeftButtonUp += InfoLink_Click;
			break;
		case 35:
			DuctilityClassComboBox = (ComboBox)target;
			DuctilityClassComboBox.SelectionChanged += DuctilityClassComboBox_SelectionChanged;
			break;
		case 36:
			StructuralCharacteristicComboBox = (ComboBox)target;
			StructuralCharacteristicComboBox.SelectionChanged += StructuralCharacteristicComboBox_SelectionChanged;
			break;
		case 37:
			KwTextBox = (TextBox)target;
			KwTextBox.TextChanged += KwTextBox_TextChanged;
			break;
		case 38:
			RegularityByElevationCheckBox = (CheckBox)target;
			RegularityByElevationCheckBox.Checked += RegularityByElevationCheckBox_Checked;
			RegularityByElevationCheckBox.Unchecked += RegularityByElevationCheckBox_Unchecked;
			break;
		case 39:
			RegularityByPlanCheckBox = (CheckBox)target;
			RegularityByPlanCheckBox.Checked += RegularityByPlanCheckBox_Checked;
			RegularityByPlanCheckBox.Unchecked += RegularityByPlanCheckBox_Unchecked;
			break;
		case 40:
			AccelerationGSummaryText = (TextBlock)target;
			break;
		case 41:
			GroundAccelerationSummaryText = (TextBlock)target;
			break;
		case 42:
			ImportanceFactorSummaryText = (TextBlock)target;
			break;
		case 43:
			DesignAccelerationText = (TextBlock)target;
			break;
		case 44:
			SpectrumSSummaryText = (TextBlock)target;
			break;
		case 45:
			SpectrumTBSummaryText = (TextBlock)target;
			break;
		case 46:
			SpectrumTCSummaryText = (TextBlock)target;
			break;
		case 47:
			SpectrumTDSummaryText = (TextBlock)target;
			break;
		case 48:
			BehaviorFactorSummaryText = (TextBlock)target;
			break;
		case 49:
			ResponseSpectrumRadioButton = (RadioButton)target;
			ResponseSpectrumRadioButton.Checked += CalculationMethod_Checked;
			break;
		case 50:
			EquivalentLateralForceRadioButton = (RadioButton)target;
			EquivalentLateralForceRadioButton.Checked += CalculationMethod_Checked;
			break;
		case 51:
			ModalResponseSpectrumRadioButton = (RadioButton)target;
			ModalResponseSpectrumRadioButton.Checked += CalculationMethod_Checked;
			break;
		case 52:
			CalculationResultsGrid = (DataGrid)target;
			break;
		case 53:
			StructuralResultsGrid = (DataGrid)target;
			break;
		case 54:
			ToastStackPanel = (StackPanel)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
