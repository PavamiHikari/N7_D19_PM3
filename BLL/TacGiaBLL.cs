using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class TacGiaBLL
    {
        private readonly TacGiaDAL dal = new TacGiaDAL();

        public DataTable GetDanhSachTacGia(string keyword = "")
        {
            return dal.GetAllTacGia(keyword);
        }

        public DataTable GetTaiKhoanKhaDung(int? currentMaNguoiDung = null)
        {
            DataTable dt = dal.GetTaiKhoanTacGiaKhaDung(currentMaNguoiDung);
            DataRow emptyRow = dt.NewRow();
            emptyRow["MaNguoiDung"] = DBNull.Value;
            emptyRow["HienThi"] = "-- Chưa liên kết tài khoản --";
            dt.Rows.InsertAt(emptyRow, 0);
            return dt;
        }

        public string ThemTacGia(TacGiaDTO tg)
        {
            if (tg == null || string.IsNullOrWhiteSpace(tg.ButDanh))
                return "Bút danh tác giả không được để trống!";

            string butDanh = tg.ButDanh.Trim();
            if (butDanh.Length > 100)
                return "Bút danh tác giả không được vượt quá 100 ký tự!";

            tg.ButDanh = butDanh;

            try
            {
                if (dal.IsButDanhExists(butDanh))
                    return "Bút danh này đã tồn tại trong hệ thống!";

                return dal.InsertTacGia(tg) ? "OK" : "Thêm tác giả thất bại!";
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return "Tài khoản người dùng này đã được liên kết với một tác giả khác!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        public string SuaTacGia(TacGiaDTO tg)
        {
            if (tg == null || tg.MaTacGia <= 0)
                return "Vui lòng chọn tác giả cần sửa trên bảng!";

            if (string.IsNullOrWhiteSpace(tg.ButDanh))
                return "Bút danh tác giả không được để trống!";

            string butDanh = tg.ButDanh.Trim();
            if (butDanh.Length > 100)
                return "Bút danh tác giả không được vượt quá 100 ký tự!";

            tg.ButDanh = butDanh;

            try
            {
                if (dal.IsButDanhExists(butDanh, tg.MaTacGia))
                    return "Bút danh này đã được sử dụng bởi tác giả khác!";

                return dal.UpdateTacGia(tg) ? "OK" : "Cập nhật tác giả thất bại!";
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return "Tài khoản người dùng này đã được liên kết với một tác giả khác!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        public string XoaTacGia(int maTacGia)
        {
            if (maTacGia <= 0)
                return "Vui lòng chọn tác giả cần xóa!";

            try
            {
                return dal.DeleteTacGia(maTacGia) ? "OK" : "Xóa tác giả thất bại!";
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return "Không thể xóa tác giả này vì đã có truyện đăng tải trong hệ thống! Bạn có thể chuyển trạng thái sang 'TamNgung' hoặc 'BiKhoa'.";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }
    }
}
