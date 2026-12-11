using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class ChuongDAL
    {
        // 
        public DataTable LayDanhSachTruyen()
        {
            DataTable bangDuLieu = new DataTable();
            string cauTruyVan = "SELECT MaTruyen, TenTruyen FROM Truyen ORDER BY TenTruyen ASC";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlDataAdapter boDocDuLieu = new SqlDataAdapter(cauTruyVan, ketNoi))
                {
                    boDocDuLieu.Fill(bangDuLieu);
                }
            }

            return bangDuLieu;
        }

        // 
        public DataTable LayDanhSachChuong(int maTruyenLoc = 0)
        {
            DataTable bangDuLieu = new DataTable();
            string cauTruyVan = @"
                SELECT c.MaChuong, c.MaTruyen, t.TenTruyen, c.SoChuong, c.TieuDe,
                       c.NoiDung, c.TrangThaiXuatBan, c.LuotDoc, c.NgayTao, c.NgayCapNhat
                FROM Chuong c
                INNER JOIN Truyen t ON c.MaTruyen = t.MaTruyen
                WHERE (@MaTruyen = 0 OR c.MaTruyen = @MaTruyen)
                ORDER BY t.TenTruyen ASC, c.SoChuong ASC";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@MaTruyen", maTruyenLoc);
                    using (SqlDataAdapter boDocDuLieu = new SqlDataAdapter(cauLenh))
                    {
                        boDocDuLieu.Fill(bangDuLieu);
                    }
                }
            }

            return bangDuLieu;
        }

        // 
        public bool KiemTraTrungSoChuong(int maTruyen, int soChuong, int maChuongBoQua)
        {
            string cauTruyVan = @"
                SELECT COUNT(*) FROM Chuong
                WHERE MaTruyen = @MaTruyen AND SoChuong = @SoChuong AND MaChuong <> @MaChuongBoQua";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@MaTruyen", maTruyen);
                    cauLenh.Parameters.AddWithValue("@SoChuong", soChuong);
                    cauLenh.Parameters.AddWithValue("@MaChuongBoQua", maChuongBoQua);

                    int soLuongTrung = Convert.ToInt32(cauLenh.ExecuteScalar());
                    return soLuongTrung > 0;
                }
            }
        }

        // 
        public bool ThemChuong(ChuongDTO chuong)
        {
            string cauTruyVan = @"
                INSERT INTO Chuong (MaTruyen, SoChuong, TieuDe, NoiDung, TrangThaiXuatBan)
                VALUES (@MaTruyen, @SoChuong, @TieuDe, @NoiDung, @TrangThaiXuatBan)";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@MaTruyen", chuong.MaTruyen);
                    cauLenh.Parameters.AddWithValue("@SoChuong", chuong.SoChuong);
                    cauLenh.Parameters.AddWithValue("@TieuDe", string.IsNullOrWhiteSpace(chuong.TieuDe) ? DBNull.Value : chuong.TieuDe);
                    cauLenh.Parameters.AddWithValue("@NoiDung", chuong.NoiDung);
                    cauLenh.Parameters.AddWithValue("@TrangThaiXuatBan", chuong.TrangThaiXuatBan);

                    return cauLenh.ExecuteNonQuery() > 0;
                }
            }
        }

        // 
        public bool SuaChuong(ChuongDTO chuong)
        {
            string cauTruyVan = @"
                UPDATE Chuong
                SET MaTruyen = @MaTruyen,
                    SoChuong = @SoChuong,
                    TieuDe = @TieuDe,
                    NoiDung = @NoiDung,
                    TrangThaiXuatBan = @TrangThaiXuatBan,
                    NgayCapNhat = GETDATE()
                WHERE MaChuong = @MaChuong";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@MaChuong", chuong.MaChuong);
                    cauLenh.Parameters.AddWithValue("@MaTruyen", chuong.MaTruyen);
                    cauLenh.Parameters.AddWithValue("@SoChuong", chuong.SoChuong);
                    cauLenh.Parameters.AddWithValue("@TieuDe", string.IsNullOrWhiteSpace(chuong.TieuDe) ? DBNull.Value : chuong.TieuDe);
                    cauLenh.Parameters.AddWithValue("@NoiDung", chuong.NoiDung);
                    cauLenh.Parameters.AddWithValue("@TrangThaiXuatBan", chuong.TrangThaiXuatBan);

                    return cauLenh.ExecuteNonQuery() > 0;
                }
            }
        }

        // Cập nhật trạng thái xuất bản chương
        public bool CapNhatTrangThaiChuong(int maChuong, string trangThaiXuatBan)
        {
            string cauTruyVan = @"
                UPDATE Chuong
                SET TrangThaiXuatBan = @TrangThaiXuatBan,
                    NgayCapNhat = GETDATE()
                WHERE MaChuong = @MaChuong";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.Add(new SqlParameter("@MaChuong", SqlDbType.Int) { Value = maChuong });
                    cauLenh.Parameters.Add(new SqlParameter("@TrangThaiXuatBan", SqlDbType.VarChar, 20) { Value = trangThaiXuatBan });

                    return cauLenh.ExecuteNonQuery() > 0;
                }
            }
        }

        // 
        public bool XoaChuong(int maChuong)
        {
            string cauTruyVan = "DELETE FROM Chuong WHERE MaChuong = @MaChuong";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@MaChuong", maChuong);
                    return cauLenh.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}