using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HA_TTHT;

internal static class TmtMessageBox
{
    public static MessageBoxResult Show(string message, string title, MessageBoxButton buttons, MessageBoxImage icon) =>
        Show(Application.Current.MainWindow, message, title, buttons, icon);

    public static MessageBoxResult Show(Window owner, string message, string title, MessageBoxButton buttons, MessageBoxImage icon)
    {
        var result = buttons == MessageBoxButton.OK ? MessageBoxResult.OK : MessageBoxResult.Cancel;
        var dialog = new Window
        {
            Title = title, Owner = owner, Width = 410, SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ShowInTaskbar = false, Background = Brushes.White
        };
        var panel = new StackPanel { Margin = new Thickness(20) };
        panel.Children.Add(new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap });
        var choices = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
        void Add(string label, MessageBoxResult value, bool primary = false, bool cancel = false)
        {
            var button = new Button
            {
                Content = label, Width = 85, Margin = new Thickness(8, 0, 0, 0), IsCancel = cancel,
                Style = (Style)Application.Current.FindResource("TmtConstructionButton")
            };
            if (primary)
            {
                button.Background = new SolidColorBrush(Color.FromRgb(50, 108, 243));
                button.Foreground = Brushes.White;
                button.IsDefault = true;
            }
            button.Click += (_, _) => { result = value; dialog.Close(); };
            choices.Children.Add(button);
        }
        switch (buttons)
        {
            case MessageBoxButton.YesNoCancel:
                Add("Có", MessageBoxResult.Yes, primary: true);
                Add("Không", MessageBoxResult.No);
                Add("Hủy", MessageBoxResult.Cancel, cancel: true);
                break;
            case MessageBoxButton.YesNo:
                result = MessageBoxResult.No;
                Add("Có", MessageBoxResult.Yes, primary: true);
                Add("Không", MessageBoxResult.No, cancel: true);
                break;
            case MessageBoxButton.OKCancel:
                Add("OK", MessageBoxResult.OK, primary: true);
                Add("Hủy", MessageBoxResult.Cancel, cancel: true);
                break;
            default:
                Add("OK", MessageBoxResult.OK, primary: true, cancel: true);
                break;
        }
        panel.Children.Add(choices);
        dialog.Content = panel;
        dialog.ShowDialog();
        return result;
    }
}
