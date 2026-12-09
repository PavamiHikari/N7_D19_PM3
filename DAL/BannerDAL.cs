using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class BannerDAL
    {
        public DataTable LayDanhSachAdmin()
        {
            string sql = @"
                SELECT nd.MaNguoiDung, nd.TenDangNhap, nd.TenNguoiDung
                FROM NguoiDung nd
                LEFT JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE (vt.TenVaiTro = N'Admin' OR nd.MaVaiTro = 1)
                  AND nd.TrangThai = 'HoatDong'
                ORDER BY nd.MaNguoiDung";
            return DBConnect.ExecuteQuery(sql);
        }

        public DataTable LayDanhSachBanner()
        {
            string sql = @"
                SELECT b.MaBanner, b.TieuDe, b.HinhAnh, b.ViTriHienThi, b.ThuTuHienThi,
                       b.NgayBatDau, b.NgayKetThuc, b.TrangThai,
                       CASE WHEN b.TrangThai = 1 THEN N'Hiển thị' ELSE N'Đang ẩn' END AS TrangThaiText,
                       b.MaAdminTao, ISNULL(nd.TenNguoiDung, N'Admin') AS TenAdminTao, b.NgayTao
                FROM Banner b
                LEFT JOIN NguoiDung nd ON b.MaAdminTao = nd.MaNguoiDung
                ORDER BY b.ThuTuHienThi ASC, b.MaBanner DESC";
            return DBConnect.ExecuteQuery(sql);
        }

        public bool ThemBanner(BannerDTO dto)
        {
            string sql = @"
                INSERT INTO Banner (TieuDe, HinhAnh, ViTriHienThi, ThuTuHienThi, NgayBatDau, NgayKetThuc, TrangThai, MaAdminTao)
                VALUES (@TieuDe, @HinhAnh, @ViTriHienThi, @ThuTuHienThi, @NgayBatDau, @NgayKetThuc, @TrangThai, @MaAdminTao)";
            SqlParameter[] p =
            {
                new SqlParameter("@TieuDe", dto.TieuDe),
                new SqlParameter("@HinhAnh", dto.HinhAnh),
                new SqlParameter("@ViTriHienThi", dto.ViTriHienThi),
                new SqlParameter("@ThuTuHienThi", dto.ThuTuHienThi),
                new SqlParameter("@NgayBatDau", (object?)dto.NgayBatDau ?? DBNull.Value),
                new SqlParameter("@NgayKetThuc", (object?)dto.NgayKetThuc ?? DBNull.Value),
                new SqlParameter("@TrangThai", dto.TrangThai),
                new SqlParameter("@MaAdminTao", dto.MaAdminTao)
            };
            return DBConnect.ExecuteNonQuery(sql, p) > 0;
        }

        public bool CapNhatBanner(BannerDTO dto)
        {
            string sql = @"
                UPDATE Banner
                SET TieuDe = @TieuDe,
                    HinhAnh = @HinhAnh,
                    ViTriHienThi = @ViTriHienThi,
                    ThuTuHienThi = @ThuTuHienThi,
                    NgayBatDau = @NgayBatDau,
                    NgayKetThuc = @NgayKetThuc,
                    TrangThai = @TrangThai
                WHERE MaBanner = @MaBanner";
            SqlParameter[] p =
            {
                new SqlParameter("@MaBanner", dto.MaBanner),
                new SqlParameter("@TieuDe", dto.TieuDe),
                new SqlParameter("@HinhAnh", dto.HinhAnh),
                new SqlParameter("@ViTriHienThi", dto.ViTriHienThi),
                new SqlParameter("@ThuTuHienThi", dto.ThuTuHienThi),
                new SqlParameter("@NgayBatDau", (object?)dto.NgayBatDau ?? DBNull.Value),
                new SqlParameter("@NgayKetThuc", (object?)dto.NgayKetThuc ?? DBNull.Value),
                new SqlParameter("@TrangThai", dto.TrangThai)
            };
            return DBConnect.ExecuteNonQuery(sql, p) > 0;
        }

        public bool XoaBanner(int maBanner)
        {
            string sql = "DELETE FROM Banner WHERE MaBanner = @MaBanner";
            return DBConnect.ExecuteNonQuery(sql, new[] { new SqlParameter("@MaBanner", maBanner) }) > 0;
        }

        public bool DoiTrangThaiBanner(int maBanner, bool trangThai)
        {
            string sql = "UPDATE Banner SET TrangThai = @TrangThai WHERE MaBanner = @MaBanner";
            SqlParameter[] p =
            {
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@MaBanner", maBanner)
            };
            return DBConnect.ExecuteNonQuery(sql, p) > 0;
        }
    }
}
