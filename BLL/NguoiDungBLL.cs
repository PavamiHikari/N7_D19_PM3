using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using N7_D19_PM3.DTO;
using N7_D19_PM3.DAL;

namespace N7_D19_PM3.BLL
{
    public class NguoiDungBLL
    {
        private readonly NguoiDungDAL dal = new NguoiDungDAL();

        public DataTable GetDocGiaHoatDong(string keyword = "")
        {
            return dal.GetDocGiaByTrangThai("HoatDong", keyword);
        }

        public DataTable GetDocGiaBiKhoa(string keyword = "")
        {
            return dal.GetDocGiaByTrangThai("BiKhoa", keyword);
        }

        public string SuaDocGia(NguoiDungDTO nd)
        {
            if (nd == null || nd.MaNguoiDung <= 0)
                return "Vui lòng chọn độc giả cần sửa trên bảng!";

            if (string.IsNullOrWhiteSpace(nd.TenDangNhap))
                return "Tên đăng nhập không được để trống!";

            string tenDangNhap = nd.TenDangNhap.Trim();
            if (tenDangNhap.Length > 50)
                return "Tên đăng nhập không được vượt quá 50 ký tự!";

            // CSDL quy định TenDangNhap VARCHAR(50) không dấu
            if (!Regex.IsMatch(tenDangNhap, @"^[\x21-\x7E]+$"))
                return "Tên đăng nhập chỉ được chứa ký tự ASCII không dấu và không khoảng trắng!";

            nd.TenDangNhap = tenDangNhap;

            if (string.IsNullOrWhiteSpace(nd.TenNguoiDung))
                return "Tên người dùng không được để trống!";

            if (string.IsNullOrWhiteSpace(nd.MatKhau) || nd.MatKhau.Length < 4)
                return "Mật khẩu phải có ít nhất 4 ký tự!";

            // CSDL quy định MatKhau VARCHAR(50) không dấu
            if (!Regex.IsMatch(nd.MatKhau, @"^[\x21-\x7E]+$"))
                return "Mật khẩu chỉ được chứa ký tự ASCII không dấu và không khoảng trắng!";

            try
            {
                if (dal.IsTenDangNhapExists(tenDangNhap, nd.MaNguoiDung))
                    return "Tên đăng nhập này đã tồn tại trong hệ thống!";

                return dal.UpdateNguoiDung(nd) ? "OK" : "Cập nhật thông tin độc giả thất bại!";
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return "Tên đăng nhập này đã tồn tại trong hệ thống!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        public string KhoaTaiKhoan(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return "Vui lòng chọn độc giả cần khóa!";

            try
            {
                return dal.UpdateTrangThai(maNguoiDung, "BiKhoa") ? "OK" : "Khóa tài khoản thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        public string MoKhoaTaiKhoan(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return "Vui lòng chọn tài khoản bị khóa cần mở khóa!";

            try
            {
                return dal.UpdateTrangThai(maNguoiDung, "HoatDong") ? "OK" : "Mở khóa tài khoản thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        public string XoaDocGia(int maNguoiDung)
        {
            if (maNguoiDung <= 0)
                return "Vui lòng chọn độc giả cần xóa!";

            try
            {
                return dal.DeleteNguoiDung(maNguoiDung) ? "OK" : "Xóa độc giả thất bại!";
            }
            catch (SqlException ex) when (ex.Number == 547) // Lỗi ràng buộc khóa ngoại FK
            {
                return "Không thể xóa vĩnh viễn độc giả này vì đã phát sinh lịch sử đọc, bình luận hoặc báo cáo vi phạm. Hãy sử dụng chức năng Khóa tài khoản!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }
    }
}
