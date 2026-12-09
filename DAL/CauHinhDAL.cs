using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class CauHinhDAL
    {
        public DataTable LayDanhSachAdmin()
        {
            return DBConnect.ExecuteQuery(@"
                SELECT nd.MaNguoiDung, nd.TenDangNhap, nd.TenNguoiDung
                FROM NguoiDung nd
                LEFT JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE (vt.TenVaiTro = N'Admin' OR nd.MaVaiTro = 1)
                  AND nd.TrangThai = 'HoatDong'
                ORDER BY nd.MaNguoiDung");
        }

        public DataTable LayDanhSachCauHinh()
        {
            return DBConnect.ExecuteQuery(@"
                SELECT ch.MaCauHinh, ch.TenCauHinh, ch.ThietLap, ch.GiaTriMacDinh, ch.NhomCauHinh, ch.MoTa,
                       ch.MaAdminCapNhat, ISNULL(nd.TenNguoiDung, N'Hệ thống') AS TenAdminCapNhat, ch.NgayCapNhat
                FROM CauHinh ch
                LEFT JOIN NguoiDung nd ON ch.MaAdminCapNhat = nd.MaNguoiDung
                ORDER BY ch.NhomCauHinh, ch.TenCauHinh");
        }

        public void LuuHoacCapNhatCauHinh(CauHinhDTO dto)
        {
            string sql = @"
                IF EXISTS (SELECT 1 FROM CauHinh WHERE TenCauHinh = @Ten)
                    UPDATE CauHinh
                    SET ThietLap = @ThietLap,
                        NhomCauHinh = @Nhom,
                        MoTa = COALESCE(@MoTa, MoTa),
                        MaAdminCapNhat = @MaAdmin,
                        NgayCapNhat = GETDATE()
                    WHERE TenCauHinh = @Ten
                ELSE
                    INSERT INTO CauHinh (TenCauHinh, ThietLap, GiaTriMacDinh, NhomCauHinh, MoTa, MaAdminCapNhat)
                    VALUES (@Ten, @ThietLap, COALESCE(@GiaTriMacDinh, @ThietLap), @Nhom, @MoTa, @MaAdmin)";

            SqlParameter[] p =
            {
                new SqlParameter("@Ten", dto.TenCauHinh),
                new SqlParameter("@ThietLap", (object?)dto.ThietLap ?? DBNull.Value),
                new SqlParameter("@GiaTriMacDinh", (object?)dto.GiaTriMacDinh ?? DBNull.Value),
                new SqlParameter("@Nhom", dto.NhomCauHinh),
                new SqlParameter("@MoTa", string.IsNullOrWhiteSpace(dto.MoTa) ? (object)DBNull.Value : dto.MoTa),
                new SqlParameter("@MaAdmin", (object?)dto.MaAdminCapNhat ?? DBNull.Value)
            };
            DBConnect.ExecuteNonQuery(sql, p);
        }

        public int KhoiPhucMacDinh(int maAdmin)
        {
            string sql = @"
                UPDATE CauHinh
                SET ThietLap = GiaTriMacDinh,
                    MaAdminCapNhat = @MaAdmin,
                    NgayCapNhat = GETDATE()
                WHERE GiaTriMacDinh IS NOT NULL";

            return DBConnect.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaAdmin", maAdmin)
            });
        }

        public bool ThemCauHinh(CauHinhDTO dto)
        {
            string sql = @"
                INSERT INTO CauHinh (TenCauHinh, ThietLap, GiaTriMacDinh, NhomCauHinh, MoTa, MaAdminCapNhat)
                VALUES (@Ten, @ThietLap, @GiaTriMacDinh, @Nhom, @MoTa, @MaAdmin)";
            SqlParameter[] p =
            {
                new SqlParameter("@Ten", dto.TenCauHinh),
                new SqlParameter("@ThietLap", (object?)dto.ThietLap ?? DBNull.Value),
                new SqlParameter("@GiaTriMacDinh", string.IsNullOrWhiteSpace(dto.GiaTriMacDinh) ? (object)DBNull.Value : dto.GiaTriMacDinh),
                new SqlParameter("@Nhom", dto.NhomCauHinh),
                new SqlParameter("@MoTa", string.IsNullOrWhiteSpace(dto.MoTa) ? (object)DBNull.Value : dto.MoTa),
                new SqlParameter("@MaAdmin", (object?)dto.MaAdminCapNhat ?? DBNull.Value)
            };
            return DBConnect.ExecuteNonQuery(sql, p) > 0;
        }

        public bool CapNhatCauHinh(CauHinhDTO dto)
        {
            string sql = @"
                UPDATE CauHinh
                SET TenCauHinh = @Ten,
                    ThietLap = @ThietLap,
                    NhomCauHinh = @Nhom,
                    MoTa = @MoTa,
                    MaAdminCapNhat = @MaAdmin,
                    NgayCapNhat = GETDATE()
                WHERE MaCauHinh = @MaCH";
            SqlParameter[] p =
            {
                new SqlParameter("@MaCH", dto.MaCauHinh),
                new SqlParameter("@Ten", dto.TenCauHinh),
                new SqlParameter("@ThietLap", (object?)dto.ThietLap ?? DBNull.Value),
                new SqlParameter("@Nhom", dto.NhomCauHinh),
                new SqlParameter("@MoTa", string.IsNullOrWhiteSpace(dto.MoTa) ? (object)DBNull.Value : dto.MoTa),
                new SqlParameter("@MaAdmin", (object?)dto.MaAdminCapNhat ?? DBNull.Value)
            };
            return DBConnect.ExecuteNonQuery(sql, p) > 0;
        }

        public bool XoaCauHinh(int maCauHinh)
        {
            return DBConnect.ExecuteNonQuery("DELETE FROM CauHinh WHERE MaCauHinh = @MaCH",
                new[] { new SqlParameter("@MaCH", maCauHinh) }) > 0;
        }
    }
}
