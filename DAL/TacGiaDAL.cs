using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class TacGiaDAL
    {
        // Lấy danh sách tác giả kèm tên đăng nhập liên kết (nếu có)
        public DataTable GetAllTacGia(string keyword = "")
        {
            string query = @"
                SELECT tg.MaTacGia, tg.MaNguoiDung, nd.TenDangNhap, tg.ButDanh, 
                       tg.GioiThieu, tg.AnhDaiDien, tg.TrangThai, tg.NgayTao
                FROM TacGia tg
                LEFT JOIN NguoiDung nd ON tg.MaNguoiDung = nd.MaNguoiDung
                WHERE (@Keyword = N'' OR tg.ButDanh LIKE @SearchPattern OR CAST(tg.MaTacGia AS NVARCHAR(20)) = @Keyword)
                ORDER BY tg.MaTacGia DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = keyword.Trim() },
                new SqlParameter("@SearchPattern", SqlDbType.NVarChar, 102) { Value = "%" + keyword.Trim() + "%" }
            };

            return DBConnect.ExecuteQuery(query, parameters);
        }

        // Lấy danh sách tài khoản có vai trò 'TacGia' chưa gắn với hồ sơ tác giả nào (hoặc đang gắn với tác giả hiện tại)
        public DataTable GetTaiKhoanTacGiaKhaDung(int? currentMaNguoiDung = null)
        {
            string query = @"
                SELECT nd.MaNguoiDung, (nd.TenDangNhap + N' - ' + nd.TenNguoiDung) AS HienThi
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE vt.TenVaiTro = N'TacGia'
                  AND (nd.MaNguoiDung NOT IN (SELECT MaNguoiDung FROM TacGia WHERE MaNguoiDung IS NOT NULL)
                       OR (@CurrentMaND IS NOT NULL AND nd.MaNguoiDung = @CurrentMaND))";

            SqlParameter[] parameters =
            {
                new SqlParameter("@CurrentMaND", SqlDbType.Int)
                {
                    Value = currentMaNguoiDung.HasValue ? (object)currentMaNguoiDung.Value : DBNull.Value
                }
            };

            return DBConnect.ExecuteQuery(query, parameters);
        }

        // Kiểm tra trùng bút danh
        public bool IsButDanhExists(string butDanh, int excludeMaTacGia = 0)
        {
            string query = @"
                SELECT COUNT(1) FROM TacGia 
                WHERE ButDanh = @ButDanh AND MaTacGia <> @ExcludeMaTacGia";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ButDanh", SqlDbType.NVarChar, 100) { Value = butDanh.Trim() },
                new SqlParameter("@ExcludeMaTacGia", SqlDbType.Int) { Value = excludeMaTacGia }
            };

            return Convert.ToInt32(DBConnect.ExecuteScalar(query, parameters)) > 0;
        }

        // Thêm tác giả mới
        public bool InsertTacGia(TacGiaDTO tg)
        {
            string query = @"
                INSERT INTO TacGia (MaNguoiDung, ButDanh, GioiThieu, AnhDaiDien, TrangThai)
                VALUES (@MaNguoiDung, @ButDanh, @GioiThieu, @AnhDaiDien, @TrangThai)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int)
                {
                    Value = tg.MaNguoiDung.HasValue ? (object)tg.MaNguoiDung.Value : DBNull.Value
                },
                new SqlParameter("@ButDanh", SqlDbType.NVarChar, 100) { Value = tg.ButDanh.Trim() },
                new SqlParameter("@GioiThieu", SqlDbType.NVarChar, -1)
                {
                    Value = string.IsNullOrWhiteSpace(tg.GioiThieu) ? (object)DBNull.Value : tg.GioiThieu.Trim()
                },
                new SqlParameter("@AnhDaiDien", SqlDbType.NVarChar, 500)
                {
                    Value = string.IsNullOrWhiteSpace(tg.AnhDaiDien) ? (object)DBNull.Value : tg.AnhDaiDien.Trim()
                },
                new SqlParameter("@TrangThai", SqlDbType.VarChar, 20) { Value = tg.TrangThai }
            };

            return DBConnect.ExecuteNonQuery(query, parameters) > 0;
        }

        // Cập nhật thông tin tác giả
        public bool UpdateTacGia(TacGiaDTO tg)
        {
            string query = @"
                UPDATE TacGia
                SET MaNguoiDung = @MaNguoiDung,
                    ButDanh = @ButDanh,
                    GioiThieu = @GioiThieu,
                    AnhDaiDien = @AnhDaiDien,
                    TrangThai = @TrangThai
                WHERE MaTacGia = @MaTacGia";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNguoiDung", SqlDbType.Int)
                {
                    Value = tg.MaNguoiDung.HasValue ? (object)tg.MaNguoiDung.Value : DBNull.Value
                },
                new SqlParameter("@ButDanh", SqlDbType.NVarChar, 100) { Value = tg.ButDanh.Trim() },
                new SqlParameter("@GioiThieu", SqlDbType.NVarChar, -1)
                {
                    Value = string.IsNullOrWhiteSpace(tg.GioiThieu) ? (object)DBNull.Value : tg.GioiThieu.Trim()
                },
                new SqlParameter("@AnhDaiDien", SqlDbType.NVarChar, 500)
                {
                    Value = string.IsNullOrWhiteSpace(tg.AnhDaiDien) ? (object)DBNull.Value : tg.AnhDaiDien.Trim()
                },
                new SqlParameter("@TrangThai", SqlDbType.VarChar, 20) { Value = tg.TrangThai },
                new SqlParameter("@MaTacGia", SqlDbType.Int) { Value = tg.MaTacGia }
            };

            return DBConnect.ExecuteNonQuery(query, parameters) > 0;
        }

        // Xóa tác giả
        public bool DeleteTacGia(int maTacGia)
        {
            string query = "DELETE FROM TacGia WHERE MaTacGia = @MaTacGia";
            SqlParameter[] parameters =
            {
                new SqlParameter("@MaTacGia", SqlDbType.Int) { Value = maTacGia }
            };

            return DBConnect.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}