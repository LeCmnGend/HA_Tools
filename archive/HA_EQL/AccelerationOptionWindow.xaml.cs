using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace HA_EQL;

public partial class AccelerationOptionWindow : Window
{
    public AccelerationOptionWindow(bool useDefaultByLocation, bool isRealValue, decimal value)
    {
        InitializeComponent();
        DefaultOptionRadio.IsChecked = useDefaultByLocation;
        CustomOptionRadio.IsChecked = !useDefaultByLocation;
        RealValueRadio.IsChecked = isRealValue;
        ConvertedValueRadio.IsChecked = !isRealValue;
        ValueTextBox.Text = value.ToString("0.##", CultureInfo.InvariantCulture);
        UpdateCustomInputState();
    }

    public bool UseDefaultByLocation => DefaultOptionRadio.IsChecked == true;

    public bool IsRealValue => RealValueRadio.IsChecked == true;

    public decimal Value { get; private set; }

    private void AccelerationMode_Checked(object sender, RoutedEventArgs e)
    {
        UpdateCustomInputState();
    }

    private void UpdateCustomInputState()
    {
        if (CustomOptionRadio is null || RealValueRadio is null || ConvertedValueRadio is null || ValueTextBox is null)
        {
            return;
        }

        bool customEnabled = CustomOptionRadio.IsChecked == true;
        RealValueRadio.IsEnabled = customEnabled;
        ConvertedValueRadio.IsEnabled = customEnabled;
        ValueTextBox.IsEnabled = customEnabled;
    }

    private void Complete_Click(object sender, RoutedEventArgs e)
    {
        if (!decimal.TryParse(ValueTextBox.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) || value < 0)
        {
            MessageBox.Show(this, "Giá trị gia tốc không hợp lệ.", "Tùy chọn gia tốc nền", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Value = value;
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }
}
