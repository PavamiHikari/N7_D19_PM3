using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class NguoiDungDAL
    {
        public DataTable GetDocGiaByTrangThai(string trangThai, string keyword = "")
        {
            string kw = (keyword ?? string.Empty).Trim();

            string query = @"
                SELECT nd.MaNguoiDung, nd.TenDangNhap, nd.MatKhau, nd.TenNguoiDung, 
                       nd.AnhDaiDien, vt.TenVaiTro, nd.TrangThai, nd.NgayTao, nd.LanDangNhapCuoi
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE vt.TenVaiTro = N'DocGia' 
                  AND nd.TrangThai = @TrangThai
                  AND (@Keyword = N'' 
                       OR nd.TenDangNhap LIKE @SearchPattern 
                       OR nd.TenNguoiDung LIKE @SearchPattern 
                       OR CAST(nd.MaNguoiDung AS NVARCHAR(20)) = @Keyword)
                ORDER BY nd.MaNguoiDung DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TrangThai", SqlDbType.VarChar, 20) { Value = trangThai },
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = kw },
                new SqlParameter("@SearchPattern", SqlDbType.NVarChar, 102) { Value = "%" + kw + "%" }
            };

            return DBConnect.ExecuteQuery(query, parameters);
        }

        public string GetTenVaiTroByMaNguoiDung(int maNguoiDung)
        {
            string query = @"
                SELECT vt.TenVaiTro
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE nd.MaNguoiDung = @MaNguoiDung";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            object result = DBConnect.ExecuteScalar(query, parameters);
            return result?.ToString() ?? string.Empty;
        }

        public bool IsTenDangNhapExists(string tenDangNhap, int excludeMaNguoiDung = 0)
        {
            string query = @"
                SELECT COUNT(1) FROM NguoiDung
                WHERE TenDangNhap = @TenDangNhap AND MaNguoiDung <> @ExcludeMaNguoiDung";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = (tenDangNhap ?? string.Empty).Trim() },
                new SqlParameter("@ExcludeMaNguoiDung", SqlDbType.Int) { Value = excludeMaNguoiDung }
            };

            return Convert.ToInt32(DBConnect.ExecuteScalar(query, parameters)) > 0;
        }

        public bool UpdateNguoiDung(NguoiDungDTO nd)
        {
            string query = @"
                UPDATE NguoiDung
                SET TenDangNhap = @TenDangNhap,
                    TenNguoiDung = @TenNguoiDung,
                    MatKhau = @MatKhau,
                    AnhDaiDien = @AnhDaiDien
                WHERE MaNguoiDung = @MaNguoiDung
                  AND MaVaiTro = (SELECT MaVaiTro FROM VaiTro WHERE TenVaiTro = N'DocGia')";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = (nd.TenDangNhap ?? string.Empty).Trim() },
                new SqlParameter("@TenNguoiDung", SqlDbType.NVarChar, 100) { Value = (nd.TenNguoiDung ?? string.Empty).Trim() },
                new SqlParameter("@MatKhau", SqlDbType.VarChar, 50) { Value = nd.MatKhau },
                new SqlParameter("@AnhDaiDien", SqlDbType.NVarChar, 500)
                {
                    Value = string.IsNullOrWhiteSpace(nd.AnhDaiDien) ? (object)DBNull.Value : nd.AnhDaiDien.Trim()
                },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = nd.MaNguoiDung }
            };

            return DBConnect.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateTrangThai(int maNguoiDung, string trangThaiMoi)
        {
            string query = @"
                UPDATE NguoiDung
                SET TrangThai = @TrangThai
                WHERE MaNguoiDung = @MaNguoiDung
                  AND MaVaiTro = (SELECT MaVaiTro FROM VaiTro WHERE TenVaiTro = N'DocGia')";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TrangThai", SqlDbType.VarChar, 20) { Value = trangThaiMoi },
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            return DBConnect.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteNguoiDung(int maNguoiDung)
        {
            string query = @"
                DELETE FROM NguoiDung 
                WHERE MaNguoiDung = @MaNguoiDung
                  AND MaVaiTro = (SELECT MaVaiTro FROM VaiTro WHERE TenVaiTro = N'DocGia')";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int) { Value = maNguoiDung }
            };

            return DBConnect.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
