using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class ThongKeDAL
    {
        public ThongKeTongQuanDTO LayThongKeTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            return new ThongKeTongQuanDTO
            {
                TongTruyen = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM Truyen") ?? 0),
                TruyenDaDuyet = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM Truyen WHERE TrangThaiDuyet = 'DaDuyet'") ?? 0),
                TruyenChoDuyet = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM Truyen WHERE TrangThaiDuyet = 'ChoDuyet'") ?? 0),
                TongNguoiDung = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM NguoiDung") ?? 0),
                NguoiDungHoatDong = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM NguoiDung WHERE TrangThai = 'HoatDong'") ?? 0),
                TongTacGia = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM TacGia") ?? 0),
                TongLuotDoc = Convert.ToInt64(DBConnect.ExecuteScalar("SELECT ISNULL(SUM(LuotDoc), 0) FROM Truyen") ?? 0),
                LuotDocTrongKy = Convert.ToInt32(DBConnect.ExecuteScalar(
                    "SELECT COUNT(*) FROM LichSuDoc WHERE ThoiGianDoc BETWEEN @Tu AND @Den",
                    new[] { new SqlParameter("@Tu", tuNgay), new SqlParameter("@Den", denNgay) }) ?? 0),
                TruyenLenTop = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM Truyen WHERE LenTop = 1") ?? 0),
                ChuongDaXuatBan = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM Chuong WHERE TrangThaiXuatBan = 'DaXuatBan'") ?? 0),
                DangKyTrongKy = Convert.ToInt32(DBConnect.ExecuteScalar(
                    "SELECT COUNT(*) FROM NguoiDung WHERE NgayTao BETWEEN @Tu AND @Den",
                    new[] { new SqlParameter("@Tu", tuNgay), new SqlParameter("@Den", denNgay) }) ?? 0),
                DangKyHomNay = Convert.ToInt32(DBConnect.ExecuteScalar(
                    "SELECT COUNT(*) FROM NguoiDung WHERE CAST(NgayTao AS DATE) = CAST(GETDATE() AS DATE)") ?? 0),
                ViPhamChoXuLy = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM ViPham WHERE TrangThai IN ('ChoXuLy', 'DangXuLy')") ?? 0),
                TongBinhLuan = Convert.ToInt32(DBConnect.ExecuteScalar("SELECT COUNT(*) FROM BinhLuan WHERE TrangThai = 'HienThi'") ?? 0)
            };
        }

        public DataTable LayDanhSachTruyen()
        {
            return DBConnect.ExecuteQuery(@"
                SELECT t.MaTruyen, t.TenTruyen, ISNULL(tg.ButDanh, N'Chưa rõ') AS ButDanh,
                       (SELECT COUNT(*) FROM Chuong c WHERE c.MaTruyen = t.MaTruyen) AS SoChuong,
                       t.LuotDoc, t.TrangThaiPhatHanh, t.TrangThaiDuyet,
                       t.LenTop, CASE WHEN t.LenTop = 1 THEN N'Nổi bật' ELSE N'Thường' END AS LenTopText,
                       t.CapNhatGanNhat
                FROM Truyen t
                LEFT JOIN TacGia tg ON t.MaTacGia = tg.MaTacGia
                ORDER BY t.LenTop DESC, t.LuotDoc DESC");
        }

        public DataTable LayDanhSachNguoiDung()
        {
            return DBConnect.ExecuteQuery(@"
                SELECT nd.MaNguoiDung, nd.TenDangNhap, nd.TenNguoiDung,
                       ISNULL(vt.TenVaiTro, N'DocGia') AS TenVaiTro,
                       nd.TrangThai, nd.NgayTao, nd.LanDangNhapCuoi
                FROM NguoiDung nd
                LEFT JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                ORDER BY nd.NgayTao DESC");
        }

        public DataTable LayLichSuDoc(DateTime tuNgay, DateTime denNgay)
        {
            return DBConnect.ExecuteQuery(@"
                SELECT TOP 200 ls.MaLichSu,
                       ISNULL(nd.TenNguoiDung, N'Khách') AS NguoiDoc,
                       t.TenTruyen, c.SoChuong, c.TieuDe AS TieuDeChuong, ls.ThoiGianDoc
                FROM LichSuDoc ls
                LEFT JOIN NguoiDung nd ON ls.MaNguoiDung = nd.MaNguoiDung
                INNER JOIN Truyen t ON ls.MaTruyen = t.MaTruyen
                INNER JOIN Chuong c ON ls.MaChuong = c.MaChuong
                WHERE ls.ThoiGianDoc BETWEEN @Tu AND @Den
                ORDER BY ls.ThoiGianDoc DESC",
                new[] { new SqlParameter("@Tu", tuNgay), new SqlParameter("@Den", denNgay) });
        }

        public DataTable LayLichSuKiemDuyet()
        {
            return DBConnect.ExecuteQuery(@"
                SELECT TOP 200 kd.MaKiemDuyet, t.TenTruyen, nd.TenNguoiDung AS AdminDuyet,
                       kd.KetQua, kd.LiDo, kd.NgayDuyet
                FROM KiemDuyetTruyen kd
                INNER JOIN Truyen t ON kd.MaTruyen = t.MaTruyen
                INNER JOIN NguoiDung nd ON kd.MaAdmin = nd.MaNguoiDung
                ORDER BY kd.NgayDuyet DESC");
        }

        public DataTable LayBaoCaoViPham()
        {
            return DBConnect.ExecuteQuery(@"
                SELECT TOP 200 vp.MaBaoCao, nd.TenNguoiDung AS NguoiBaoCao,
                       vp.LoaiDoiTuong, vp.LiDo, vp.TrangThai,
                       ad.TenNguoiDung AS AdminXuLy, vp.NgayBaoCao, vp.NgayXuLy
                FROM ViPham vp
                INNER JOIN NguoiDung nd ON vp.MaNguoiBaoCao = nd.MaNguoiDung
                LEFT JOIN NguoiDung ad ON vp.MaAdminXuLy = ad.MaNguoiDung
                ORDER BY vp.NgayBaoCao DESC");
        }

        public DataTable LayTopTruyenLuotDoc()
        {
            return DBConnect.ExecuteQuery(@"
                SELECT TOP 7 TenTruyen, LuotDoc, LenTop
                FROM Truyen
                ORDER BY LuotDoc DESC");
        }

        public DataTable LayThongKeTheoTheLoai()
        {
            return DBConnect.ExecuteQuery(@"
                SELECT TOP 8 tl.TenTheLoai, COUNT(ttl.MaTruyen) AS SoTruyen
                FROM TheLoai tl
                LEFT JOIN Truyen_TheLoai ttl ON tl.MaTheLoai = ttl.MaTheLoai
                GROUP BY tl.TenTheLoai
                ORDER BY COUNT(ttl.MaTruyen) DESC, tl.TenTheLoai ASC");
        }
    }
}
