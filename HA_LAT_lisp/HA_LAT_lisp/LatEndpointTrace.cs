using System;
using Autodesk.AutoCAD.Geometry;

namespace HA_LAT
{
    // Bounded call-plan/geometry-trace evidence associated with DSG 0600153F
    // Draw_Lanh_To. The current same-artifact body is stub-only, so the
    // endpoint transform is an evidence-backed bounded reconstruction, not a
    // claim that the original method body has been recovered. Dispatcher
    // reachability and exact runtime parity remain OPEN.
    internal sealed class LatEndpointTrace
    {
        internal Point3d P1;
        internal Point3d P2;
        internal double RawDistance;
        internal string RoundedLengthSource;
        internal string SupportLengthSource;
        internal bool SupportBranchEnabled;
        internal string OffsetSource;
        internal string GeometrySink;
    }

    internal static class LatEndpointTransform
    {
        internal static LatEndpointTrace Capture(Point3d p1, Point3d p2, bool supportBranchEnabled = false)
        {
            return new LatEndpointTrace
            {
                P1 = p1,
                P2 = p2,
                // IL_075C: Return_Khoang_Cach(P1.X,P1.Y,P2.X,P2.Y).
                RawDistance = p1.DistanceTo(p2),
                // IL_0706: KCS_Round(distance, 10); exact rounding body is
                // not substituted here.
                RoundedLengthSource = "molKCS_Extentions.KCS_Round(Return_Khoang_Cach(P1,P2),10)",
                SupportLengthSource = "SYS_CONFIG.Config_Lke (04000714)",
                SupportBranchEnabled = supportBranchEnabled,
                // IL_02CC/02E4 and IL_02F8/03F3/0449: P1 -= Lke*(cos,sin),
                // P2 += Lke*(cos,sin), where angle=atan2(dY,dX).
                OffsetSource = "P1-(Lke*cos(angle),Lke*sin(angle)); P2+(Lke*cos(angle),Lke*sin(angle))",
                GeometrySink = "clsFunc.Add_PLine_with_XData(06003DDC)"
            };
        }
    }
}
