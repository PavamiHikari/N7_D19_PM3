using System;
using System.Data;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class ThongKeBLL
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        public bool KiemTraKetNoi(out string thongBao) => DBConnect.KiemTraKetNoi(out thongBao);

        public ThongKeTongQuanDTO LayThongKeTongQuan(DateTime tuNgay, DateTime denNgay) =>
            dal.LayThongKeTongQuan(tuNgay, denNgay);

        public DataTable LayDanhSachTruyen() => dal.LayDanhSachTruyen();

        public DataTable LayDanhSachNguoiDung() => dal.LayDanhSachNguoiDung();

        public DataTable LayLichSuDoc(DateTime tuNgay, DateTime denNgay) => dal.LayLichSuDoc(tuNgay, denNgay);

        public DataTable LayLichSuKiemDuyet() => dal.LayLichSuKiemDuyet();

        public DataTable LayBaoCaoViPham() => dal.LayBaoCaoViPham();

        public DataTable LayTopTruyenLuotDoc() => dal.LayTopTruyenLuotDoc();

        public DataTable LayThongKeTheoTheLoai() => dal.LayThongKeTheoTheLoai();
    }
}
