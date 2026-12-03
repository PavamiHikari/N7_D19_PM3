using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    // Lớp thực hiện các thao tác truy vấn SQL Server cho bảng TheLoai
    public class TheLoaiDAL
    {
        // 
        public DataTable LayDanhSachTheLoai()
        {
            DataTable bangDuLieu = new DataTable();
            string cauTruyVan = "SELECT MaTheLoai, TenTheLoai, MoTa FROM TheLoai ORDER BY MaTheLoai ASC";

            // 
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
        public bool KiemTraTrungTenTheLoai(string tenTheLoai, int maTheLoaiBoQua)
        {
            string cauTruyVan = "SELECT COUNT(*) FROM TheLoai WHERE TenTheLoai = @TenTheLoai AND MaTheLoai <> @MaTheLoaiBoQua";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                  
                    cauLenh.Parameters.AddWithValue("@TenTheLoai", tenTheLoai);
                    cauLenh.Parameters.AddWithValue("@MaTheLoaiBoQua", maTheLoaiBoQua);

               
                    int soLuongTrung = Convert.ToInt32(cauLenh.ExecuteScalar());

                    if (soLuongTrung > 0)
                    {
                        return true; 
                    }
                    else
                    {
                        return false; 
                    }
                }
            }
        }

        public bool ThemTheLoai(TheLoaiDTO theLoai)
        {
            string cauTruyVan = "INSERT INTO TheLoai (TenTheLoai, MoTa) VALUES (@TenTheLoai, @MoTa)";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@TenTheLoai", theLoai.TenTheLoai);

                    // 
                    if (string.IsNullOrWhiteSpace(theLoai.MoTa))
                    {
                        cauLenh.Parameters.AddWithValue("@MoTa", DBNull.Value);
                    }
                    else
                    {
                        cauLenh.Parameters.AddWithValue("@MoTa", theLoai.MoTa);
                    }

                    // 
                    int soDongAnhHuong = cauLenh.ExecuteNonQuery();

                    if (soDongAnhHuong > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        //
        public bool SuaTheLoai(TheLoaiDTO theLoai)
        {
            string cauTruyVan = "UPDATE TheLoai SET TenTheLoai = @TenTheLoai, MoTa = @MoTa WHERE MaTheLoai = @MaTheLoai";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@MaTheLoai", theLoai.MaTheLoai);
                    cauLenh.Parameters.AddWithValue("@TenTheLoai", theLoai.TenTheLoai);

                    if (string.IsNullOrWhiteSpace(theLoai.MoTa))
                    {
                        cauLenh.Parameters.AddWithValue("@MoTa", DBNull.Value);
                    }
                    else
                    {
                        cauLenh.Parameters.AddWithValue("@MoTa", theLoai.MoTa);
                    }

                    int soDongAnhHuong = cauLenh.ExecuteNonQuery();

                    if (soDongAnhHuong > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        // 
        public bool XoaTheLoai(int maTheLoai)
        {
            string cauTruyVan = "DELETE FROM TheLoai WHERE MaTheLoai = @MaTheLoai";

            using (SqlConnection ketNoi = KetNoiCSDL.TaoKetNoi())
            {
                ketNoi.Open();
                using (SqlCommand cauLenh = new SqlCommand(cauTruyVan, ketNoi))
                {
                    cauLenh.Parameters.AddWithValue("@MaTheLoai", maTheLoai);

                    int soDongAnhHuong = cauLenh.ExecuteNonQuery();

                    if (soDongAnhHuong > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
    }
}