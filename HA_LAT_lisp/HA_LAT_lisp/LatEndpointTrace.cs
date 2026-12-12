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
                // Diagnostic 3D input-point distance; it is not an observed live KCS_Round invocation.
                RawDistance = p1.DistanceTo(p2),
                // The call-plan rounding link is an assumption; the stored body is 0 if executed.
                RoundedLengthSource = "ASSUMPTION: distance rounded to 10; 06001579 body => 0 if executed; live call NOT_CAPTURED",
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
