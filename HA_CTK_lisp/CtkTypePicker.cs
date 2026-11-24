using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HA_CTK
{
    internal sealed class CtkTypePicker : Window
    {
        internal int SelectedType { get; private set; }

        internal CtkTypePicker()
        {
            Title = "Loại thống kê";
            Width = 600;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;

            var frame = new Border { Margin = new Thickness(5), Background = Brush("#ecebef"), BorderBrush = Brush("#388E3C"), BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(5) };
            var outer = new Grid();
            outer.RowDefinitions.Add(new RowDefinition { Height = new GridLength(26) });
            outer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            frame.Child = outer;
            Content = frame;

            var title = new Border { Background = Brush("#388E3C"), CornerRadius = new CornerRadius(3, 3, 0, 0), Child = new TextBlock { Text = "Chọn loại thống kê", Foreground = Brushes.White, Margin = new Thickness(38, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center } };
            title.MouseLeftButtonDown += (sender, e) => DragMove();
            outer.Children.Add(title);
            var content = new Border { Margin = new Thickness(10), Background = Brush("#a7c1a0") };
            Grid.SetRow(content, 1);
            outer.Children.Add(content);
            var grid = new Grid();
            content.Child = grid;
            for (int column = 0; column < 5; column++) grid.ColumnDefinitions.Add(new ColumnDefinition());
            for (int row = 0; row < 11; row++) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto, MinHeight = 55 });

            for (int index = 0; index < CtkTypeImages.PickerTypes.Length; index++)
            {
                int type = CtkTypeImages.PickerTypes[index];
                BitmapImage bitmap;
                using (var stream = CtkTypeImages.Open(type))
                {
                    bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                    bitmap.Freeze();
                }
                var picture = new Image { Name = "picT" + type, Source = bitmap, Stretch = Stretch.Fill };
                picture.MouseLeftButtonDown += SelectPicture;
                var cell = new Border { Width = 112, Height = 54, Child = picture };
                Grid.SetRow(cell, index / 5);
                Grid.SetColumn(cell, index % 5);
                grid.Children.Add(cell);
            }
        }

        private void SelectPicture(object sender, MouseButtonEventArgs e)
        {
            if (sender is Image image && image.Name.StartsWith("picT") && int.TryParse(image.Name.Substring(4), out int type))
            {
                SelectedType = type;
                Close();
            }
        }

        private static Brush Brush(string color) => (Brush)new BrushConverter().ConvertFromString(color);
    }
}
