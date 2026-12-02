using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace HA_STK;

// WPF hosting for the STK dialogs. Each XAML is generated from the DSG theme (kcs dsg.dll),
// embedded as HA_STK.Resources.<file>, and loaded the same way HA_CTK loads its forms.
internal static class StkWpfDialogs
{
    internal static Window LoadWindow(string fileName)
    {
        using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("HA_STK.Resources." + fileName))
        {
            if (stream == null) throw new InvalidOperationException("HA_STK: missing form resource " + fileName);
            return (Window)XamlReader.Load(stream);
        }
    }

    internal static void AttachHeader(Window window)
    {
        var titleBar = (FrameworkElement)window.FindName("titleBar");
        titleBar.MouseLeftButtonDown += (sender, e) =>
        {
            if (e.ButtonState == MouseButtonState.Pressed && !IsInsideButton(e.OriginalSource as DependencyObject, titleBar)) window.DragMove();
        };
        var icon = (Image)window.FindName("icon");
        if (icon != null) icon.Source = DecodeEmbedded("HA_STK.Resources.HA_STK.ico");
    }

    internal static void ShowMessage(Window owner, string text, string title, bool error)
    {
        Window window = LoadWindow("StkMessage.xaml");
        AttachHeader(window);
        ((TextBlock)window.FindName("lblForm_Title")).Text = title;
        ((TextBlock)window.FindName("txtMessage")).Text = text;
        ((Image)window.FindName("imgMain")).Source = DecodeEmbedded(error
            ? "HA_STK.Images.KCS_STK.g.resources__assets_images_button_caution-128.png"
            : "HA_STK.Images.KCS_STK.g.resources__assets_images_button_info-128.png");
        SetOwner(window, owner);
        window.ShowDialog();
    }

    // Owner is the calling WPF window when there is one; otherwise the AutoCAD main window.
    internal static void SetOwner(Window window, Window owner)
    {
        if (owner != null) window.Owner = owner;
        else new WindowInteropHelper(window).Owner = Autodesk.AutoCAD.ApplicationServices.Application.MainWindow.Handle;
    }

    internal static BitmapSource DecodeEmbedded(string resourceName)
    {
        using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
        {
            if (stream == null) return null;
            BitmapFrame frame = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            frame.Freeze();
            return frame;
        }
    }

    private static bool IsInsideButton(DependencyObject source, DependencyObject stop)
    {
        for (var current = source; current != null && current != stop; current = VisualTreeHelper.GetParent(current))
            if (current is Button) return true;
        return false;
    }
}
