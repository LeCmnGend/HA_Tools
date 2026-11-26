using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;

namespace HA_STK;

// The original drawing helpers assign the same scalar to X, Y, and Z:
// new Scale3d(Dk3XSE1SNo, Dk3XSE1SNo, Dk3XSE1SNo).
// STK, Import_STK, and Import_STK_v2 set Dk3XSE1SNo to decimal 1 before drawing.
internal static class StkScale
{
    internal const decimal InitialInsertionScale = 1m;

    internal static void Apply(BlockReference blockReference, decimal scale)
    {
        double value = decimal.ToDouble(scale);
        blockReference.ScaleFactors = new Scale3d(value, value, value);
    }
}
