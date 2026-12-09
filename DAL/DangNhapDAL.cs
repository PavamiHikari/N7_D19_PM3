using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class DangNhapDAL
    {
        private const string DatabaseName = "DGTT_Data";

        private static SqlConnection TaoVaMoKetNoi()
        {
            SqlConnection conn = KetNoiCSDL.TaoKetNoi();
            conn.Open();
            if (!string.Equals(conn.Database, DatabaseName, StringComparison.OrdinalIgnoreCase))
            {
                conn.ChangeDatabase(DatabaseName);
            }
            return conn;
        }

        public bool KiemTraKetNoi(out string thongBao)
        {
            try
            {
                using (SqlConnection conn = TaoVaMoKetNoi())
                {
                    thongBao = "Đã kết nối CSDL " + conn.Database;
                    return true;
                }
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi kết nối CSDL: " + ex.Message;
                return false;
            }
        }

        public bool DangNhapAdmin(string tenDangNhap, string matKhau, out NguoiDungDTO? admin, out string thongBao)
        {
            admin = null;

            string query = @"
                SELECT nd.MaNguoiDung,
                       nd.TenDangNhap,
                       nd.MatKhau,
                       nd.TenNguoiDung,
                       nd.AnhDaiDien,
                       nd.MaVaiTro,
                       vt.TenVaiTro,
                       nd.TrangThai,
                       nd.NgayTao
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE nd.TenDangNhap = @TenDangNhap";

            using (SqlConnection conn = TaoVaMoKetNoi())
            {
                NguoiDungDTO? ungVien = null;
                string matKhauCSDL = string.Empty;

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50).Value = tenDangNhap.Trim();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            matKhauCSDL = reader["MatKhau"]?.ToString() ?? string.Empty;
                            ungVien = new NguoiDungDTO
                            {
                                MaNguoiDung = Convert.ToInt32(reader["MaNguoiDung"]),
                                TenDangNhap = reader["TenDangNhap"]?.ToString() ?? string.Empty,
                                MatKhau = string.Empty, // Không lưu mật khẩu trong session bộ nhớ
                                TenNguoiDung = reader["TenNguoiDung"]?.ToString() ?? string.Empty,
                                AnhDaiDien = reader["AnhDaiDien"] == DBNull.Value
                                    ? string.Empty
                                    : (reader["AnhDaiDien"]?.ToString() ?? string.Empty),
                                MaVaiTro = Convert.ToInt32(reader["MaVaiTro"]),
                                TenVaiTro = reader["TenVaiTro"]?.ToString() ?? string.Empty,
                                TrangThai = reader["TrangThai"]?.ToString() ?? string.Empty,
                                NgayTao = Convert.ToDateTime(reader["NgayTao"]),
                                LanDangNhapCuoi = DateTime.Now
                            };
                        }
                    }
                }

                if (ungVien == null || !string.Equals(matKhauCSDL, matKhau, StringComparison.Ordinal))
                {
                    thongBao = "Tên đăng nhập hoặc mật khẩu không chính xác!";
                    return false;
                }

                if (!string.Equals(ungVien.TenVaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    thongBao = "Tài khoản này không có quyền Quản trị viên (Admin)!";
                    return false;
                }

                if (!string.Equals(ungVien.TrangThai, "HoatDong", StringComparison.OrdinalIgnoreCase))
                {
                    thongBao = "Tài khoản Admin này đang bị khóa, không thể đăng nhập!";
                    return false;
                }

                string sqlCapNhat = @"
                    UPDATE NguoiDung
                    SET LanDangNhapCuoi = GETDATE()
                    WHERE MaNguoiDung = @MaNguoiDung";

                using (SqlCommand cmdUpdate = new SqlCommand(sqlCapNhat, conn))
                {
                    cmdUpdate.Parameters.Add("@MaNguoiDung", SqlDbType.Int).Value = ungVien.MaNguoiDung;
                    cmdUpdate.ExecuteNonQuery();
                }

                admin = ungVien;
                thongBao = $"Đăng nhập thành công! Xin chào {ungVien.TenNguoiDung}.";
                return true;
            }
        }
    }
}

