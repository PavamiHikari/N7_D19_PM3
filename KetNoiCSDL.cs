using Microsoft.Data.SqlClient;   // Thư viện vừa cài, để dùng SqlConnection

namespace N7_D19_PM3
{
    public static class KetNoiCSDL
    {
        // Chuỗi kết nối: cho C# biết "gọi" tới đâu
        private const string ChuoiKetNoi =
            @"Data Source=SCHALE-PC;Initial Catalog=DGTT_Data;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=""SQL Server Management Studio"";Command Timeout=0";

        // Hàm tạo ra một kết nối MỚI (chưa mở)
        public static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(ChuoiKetNoi);
        }

        // Hàm kiểm tra kết nối: trả về true nếu thành công
        public static bool KiemTra(out string thongBao)
        {
            try
            {
                using (SqlConnection conn = TaoKetNoi())
                {
                    conn.Open();   // Thử mở kết nối
                    thongBao = "Kết nối thành công tới: " + conn.Database;
                    return true;
                }
            }
            catch (SqlException ex)
            {
                thongBao = "Lỗi SQL: " + ex.Message;
                return false;
            }
        }
    }
}