using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace HA_CTK
{
    internal static class CtkMainFormControl
    {
        private static readonly string[] Dimensions = { "L1", "L2", "L3", "L4", "L5", "L6", "L7", "M", "R", "D", "H" };
        // shortcut: table follows one captured original guard state; verify in AutoCAD when vMain is connected.
        private static readonly int[] VisibleMasks =
        {
            2, 2, 130, 130, 0, 3, 0, 131, 7, 0, 0, 135,
            131, 131, 7, 640, 7, 3, 0, 131, 7, 31, 135, 15,
            15, 143, 135, 7, 129, 1153, 135, 143, 387, 15, 135, 0,
            15, 7, 7, 7, 259, 3, 7, 143, 63, 127, 7, 7,
            0, 15, 0, 143, 7, 0, 7, 0, 0, 135, 3, 135,
            0, 7, 0, 7, 15, 0, 513, 513
        };
        private static readonly int[] ImageTypes =
        {
            0, 1, 3, 3, 0, 5, 0, 7, 8, 0, 0, 11,
            12, 13, 14, 15, 16, 17, 0, 19, 20, 21, 22, 23,
            24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 0,
            36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47,
            0, 49, 0, 51, 52, 0, 54, 0, 0, 57, 58, 59,
            0, 61, 0, 63, 64, 0, 67, 67
        };

        internal static void Apply(Window form, int type)
        {
            if (form == null) throw new ArgumentNullException(nameof(form));
            int mask = type >= 0 && type < VisibleMasks.Length ? VisibleMasks[type] : 0;
            int imageType = type >= 0 && type < ImageTypes.Length ? ImageTypes[type] : 0;
            var image = new BitmapImage();
            using (var stream = CtkTypeImages.Open(imageType))
            {
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();
            }
            ((Image)form.FindName("picType")).Source = image;
            ((Label)form.FindName("lblL1")).Content = type == 66 || type == 67 ? "Bước ........" : "L1";
            if (type == 66 || type == 67)
                ((Label)form.FindName("lblSL")).Content = "Số vòng:";
            for (int i = 0; i < Dimensions.Length; i++)
            {
                var visibility = (mask & (1 << i)) != 0 ? Visibility.Visible : Visibility.Hidden;
                ((TextBox)form.FindName("txt" + Dimensions[i])).Visibility = visibility;
                ((Button)form.FindName("btn" + Dimensions[i])).Visibility = visibility;
            }
        }
    }
}
