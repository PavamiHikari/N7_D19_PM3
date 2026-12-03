using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;

namespace N7_D19_PM3.BLL
{
    public class TruyenBLL
    {
        private TruyenDAL truyenDAL = new TruyenDAL();

        public DataTable LayDanhSachTacGia()
        {
            return truyenDAL.LayDanhSachTacGia();
        }

        public DataTable TimKiemTruyen(int maTacGia, string tuKhoaTenTruyen)
        {
            string tuKhoaSach = (tuKhoaTenTruyen ?? string.Empty).Trim();
            return truyenDAL.TimKiemTruyen(maTacGia, tuKhoaSach);
        }

        public bool XoaTruyen(int maTruyen, out string thongBao)
        {
            if (maTruyen <= 0)
            {
                thongBao = "Vui lòng chọn một truyện trong danh sách để xóa!";
                return false;
            }

            try
            {
                if (truyenDAL.XoaTruyen(maTruyen))
                {
                    thongBao = "Xóa truyện thành công!";
                    return true;
                }

                thongBao = "Không tìm thấy truyện cần xóa!";
                return false;
            }
            catch (SqlException loiSql)
            {
                thongBao = "Lỗi cơ sở dữ liệu khi xóa truyện: " + loiSql.Message;
                return false;
            }
            catch (Exception loiChung)
            {
                thongBao = "Đã xảy ra lỗi: " + loiChung.Message;
                return false;
            }
        }
    }
}