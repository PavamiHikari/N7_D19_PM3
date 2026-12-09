using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace N7_D19_PM3.DAL
{
    public class TruyenDAL
    {
        //
        public DataTable LayDanhSachTacGia()
        {
            DataTable bangDuLieu = new DataTable();
            string cauTruyVan = "SELECT MaTacGia, ButDanh FROM TacGia ORDER BY ButDanh ASC";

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

        // n
        public DataTable TimKiemTruyen(int maTacGia, string tuKhoaTenTruyen)
        {
            DataTable bangDuLieu = new DataTable();
            string cauTruyVan = @"
                SELECT t.MaTruyen, t.TenTruyen, tg.ButDanh, t.TrangThaiPhatHanh,
                       t.TrangThaiDuyet, t.LuotDoc, t.AnhBia
                FROM Truyen t
                INNER JOIN TacGia tg ON t.MaTacGia = tg.MaTacGia
                WHERE (@MaTacGia = 0 OR t.MaTacGia = @MaTacGia)
                  AND (@TuKhoa = N'' OR t.TenTruyen LIKE N'%' + @TuKhoa + N'%')
                ORDER BY t.MaTruyen DESC";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@MaTacGia", maTacGia);
                    cauLenh.Parameters.AddWithValue("@TuKhoa", tuKhoaTenTruyen ?? string.Empty);

                    using (SqlDataAdapter boDocDuLieu = new SqlDataAdapter(cauLenh))
                    {
                        boDocDuLieu.Fill(bangDuLieu);
                    }
                }
            }

            return bangDuLieu;
        }

        // 
        public bool XoaTruyen(int maTruyen)
        {
            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlTransaction giaoDich = ketNoi.BeginTransaction())
                {
                    try
                    {
                        string sqlDonDuLieu = @"
                            DELETE FROM ViPham 
                            WHERE MaTruyen = @MaTruyen 
                               OR MaTap IN (SELECT MaTap FROM Tap WHERE MaTruyen = @MaTruyen)
                               OR MaChuong IN (SELECT MaChuong FROM Chuong WHERE MaTruyen = @MaTruyen)
                               OR MaBinhLuan IN (SELECT MaBinhLuan FROM BinhLuan WHERE MaTruyen = @MaTruyen);

                            DELETE FROM LichSuDoc WHERE MaTruyen = @MaTruyen;
                            DELETE FROM BinhLuan WHERE MaTruyen = @MaTruyen;
                            DELETE FROM Truyen_TheLoai WHERE MaTruyen = @MaTruyen;
                            DELETE FROM KiemDuyetTruyen WHERE MaTruyen = @MaTruyen;
                            DELETE FROM Chuong WHERE MaTruyen = @MaTruyen;
                            DELETE FROM Tap WHERE MaTruyen = @MaTruyen;
                            DELETE FROM Truyen WHERE MaTruyen = @MaTruyen;
                            SELECT @@ROWCOUNT;";

                        using (SqlCommand cauLenh = new SqlCommand(sqlDonDuLieu, ketNoi, giaoDich))
                        {
                            cauLenh.Parameters.AddWithValue("@MaTruyen", maTruyen);
                            int soDongTruyenBiXoa = Convert.ToInt32(cauLenh.ExecuteScalar());

                            giaoDich.Commit();
                            return soDongTruyenBiXoa > 0;
                        }
                    }
                    catch
                    {
                        giaoDich.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}