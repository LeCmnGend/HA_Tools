using System;
using System.IO;
using System.Reflection;

namespace HA_CTK
{
    internal static class CtkTypeImages
    {
        // Original vType.xaml places 51 pictures in this row-major order, five per row.
        internal static readonly int[] PickerTypes =
        {
            1, 3, 5, 7, 8, 11, 12, 13, 14, 15, 16, 17, 19, 20, 21,
            22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 36, 37,
            38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 49, 51, 52, 54, 57,
            58, 61, 63, 64, 67, 0
        };

        // Original vType uses the numeric suffix of picT... as the selected type.
        // Picker images are embedded from the shared repo Resources folder (..\Resources) at build time.
        internal static Stream Open(int type)
        {
            string name = "HA_CTK.Resources.T" + type.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".bmp";
            return Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
                ?? throw new FileNotFoundException("Khong tim thay anh loai thong ke.", name);
        }
    }
}
