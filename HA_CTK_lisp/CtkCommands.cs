using Autodesk.AutoCAD.Runtime;

namespace HA_CTK
{
    public sealed class CtkCommands
    {
        [CommandMethod("HA_CTK_IMPORT")]
        public void ImportCtk() => CtkCommandHandlers.ImportCtk();

        [CommandMethod("HA_CTK_MAIN")]
        public void CtkMain() => CtkCommandHandlers.CtkMain();

        [CommandMethod("HA_CTK_ADJUST_STATISTICS", CommandFlags.UsePickSet)]
        public void AdjustStatistics() => CtkCommandHandlers.AdjustStatistics();

        [CommandMethod("HA_CTK_TONGHOPTHEP")]
        public void TongHopThep() => CtkCommandHandlers.TongHopThep();

        [CommandMethod("HA_CTK_TONGHOPTHEP2")]
        public void TongHopThep2() => CtkCommandHandlers.TongHopThep2();

        [CommandMethod("HA_CTK_TONGHOPTHEP3")]
        public void TongHopThep3() => CtkCommandHandlers.TongHopThep3();

        [CommandMethod("HA_CTK_TONGHOPCOTDAI")]
        public void TongHopCotDai() => CtkCommandHandlers.TongHopCotDai();

        [CommandMethod("HA_CTK_TONGHOPLAI")]
        public void TongHopLai() => CtkCommandHandlers.TongHopLai();

        [CommandMethod("HA_CTK_CHENTHONGKE")]
        public void ChenThongKe() => CtkCommandHandlers.ChenThongKe();

        [CommandMethod("HA_CTK_HIEUCHINHTHONGKE2", CommandFlags.UsePickSet)]
        public void HieuChinhThongKe2() => CtkCommandHandlers.HieuChinhThongKe2();

        [CommandMethod("HA_CTK_XUATEXCEL")]
        public void XuatExcel() => CtkCommandHandlers.XuatExcel();

        [CommandMethod("HA_CTK_LAYDULIEUTK")]
        public void LayDuLieuThongKe() => CtkCommandHandlers.LayDuLieuThongKe();

        [CommandMethod("HA_CTK_HIEUCHINHCHIEUDAINOITHEP")]
        public void HieuChinhChieuDaiNoiThep() => CtkCommandHandlers.HieuChinhChieuDaiNoiThep();
    }
}
