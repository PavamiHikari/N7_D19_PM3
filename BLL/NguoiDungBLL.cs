using System;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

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

        // Kiểm tra quyền khi Khóa / Mở khóa / Xóa (Chỉ áp dụng cho DocGia, cấm đụng vào Admin)
        private string KiemTraQuyenKhoaXoa(int maNguoiDung, int currentAdminId = 0)
        {
            if (maNguoiDung <= 0)
                return "Vui lòng chọn tài khoản trên bảng!";

            if (currentAdminId > 0 && maNguoiDung == currentAdminId)
                return "Không thể tự khóa hoặc xóa chính tài khoản đang đăng nhập!";

            string vaiTro = dal.GetTenVaiTroByMaNguoiDung(maNguoiDung);
            if (string.IsNullOrEmpty(vaiTro))
                return "Không tìm thấy tài khoản trong hệ thống!";

            if (vaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                return "Không được phép khóa hoặc xóa tài khoản Admin!";

            if (!vaiTro.Equals("DocGia", StringComparison.OrdinalIgnoreCase))
                return $"Không được phép thao tác lên vai trò [{vaiTro}] tại màn hình này!";

            return "OK";
        }

        // Kiểm tra quyền khi Cập nhật thông tin (Cho phép DocGia và chính Admin đang đăng nhập)
        private string KiemTraQuyenSua(int maNguoiDung, int currentAdminId = 0)
        {
            if (maNguoiDung <= 0)
                return "Vui lòng chọn tài khoản cần sửa trên bảng!";

            string vaiTro = dal.GetTenVaiTroByMaNguoiDung(maNguoiDung);
            if (string.IsNullOrEmpty(vaiTro))
                return "Không tìm thấy tài khoản trong hệ thống!";

            if (vaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                if (currentAdminId > 0 && maNguoiDung != currentAdminId)
                    return "Không được phép chỉnh sửa thông tin của tài khoản Admin khác!";
                return "OK";
            }

            if (!vaiTro.Equals("DocGia", StringComparison.OrdinalIgnoreCase))
                return $"Không được phép chỉnh sửa vai trò [{vaiTro}] tại màn hình này!";

            return "OK";
        }

        public string SuaDocGia(NguoiDungDTO nd, int currentAdminId = 0)
        {
            if (nd == null)
                return "Vui lòng chọn tài khoản cần sửa trên bảng!";

            string checkQuyen = KiemTraQuyenSua(nd.MaNguoiDung, currentAdminId);
            if (checkQuyen != "OK")
                return checkQuyen;

            if (string.IsNullOrWhiteSpace(nd.TenDangNhap))
                return "Tên đăng nhập không được để trống!";

            string tenDangNhap = nd.TenDangNhap.Trim();
            if (tenDangNhap.Length > 50)
                return "Tên đăng nhập không được vượt quá 50 ký tự!";

            if (!Regex.IsMatch(tenDangNhap, @"^[\x21-\x7E]+$"))
                return "Tên đăng nhập chỉ được chứa ký tự ASCII không dấu và không khoảng trắng!";

            nd.TenDangNhap = tenDangNhap;

            if (string.IsNullOrWhiteSpace(nd.TenNguoiDung))
                return "Tên người dùng không được để trống!";

            if (nd.TenNguoiDung.Trim().Length > 100)
                return "Tên người dùng không được vượt quá 100 ký tự!";

            if (string.IsNullOrWhiteSpace(nd.MatKhau) || nd.MatKhau.Length < 4)
                return "Mật khẩu phải có ít nhất 4 ký tự!";

            if (nd.MatKhau.Length > 50)
                return "Mật khẩu không được vượt quá 50 ký tự!";

            if (!Regex.IsMatch(nd.MatKhau, @"^[\x21-\x7E]+$"))
                return "Mật khẩu chỉ được chứa ký tự ASCII không dấu và không khoảng trắng!";

            if (!string.IsNullOrWhiteSpace(nd.AnhDaiDien) && nd.AnhDaiDien.Trim().Length > 500)
                return "Đường dẫn ảnh đại diện không được vượt quá 500 ký tự!";

            try
            {
                if (dal.IsTenDangNhapExists(tenDangNhap, nd.MaNguoiDung))
                    return "Tên đăng nhập này đã tồn tại trong hệ thống!";

                return dal.UpdateNguoiDung(nd) ? "OK" : "Cập nhật thông tin thất bại!";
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

        public string KhoaTaiKhoan(int maNguoiDung, int currentAdminId = 0)
        {
            string checkQuyen = KiemTraQuyenKhoaXoa(maNguoiDung, currentAdminId);
            if (checkQuyen != "OK")
                return checkQuyen;

            try
            {
                return dal.UpdateTrangThai(maNguoiDung, "BiKhoa") ? "OK" : "Khóa tài khoản thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        public string MoKhoaTaiKhoan(int maNguoiDung, int currentAdminId = 0)
        {
            string checkQuyen = KiemTraQuyenKhoaXoa(maNguoiDung, currentAdminId);
            if (checkQuyen != "OK")
                return checkQuyen;

            try
            {
                return dal.UpdateTrangThai(maNguoiDung, "HoatDong") ? "OK" : "Mở khóa tài khoản thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        public string XoaDocGia(int maNguoiDung, int currentAdminId = 0)
        {
            string checkQuyen = KiemTraQuyenKhoaXoa(maNguoiDung, currentAdminId);
            if (checkQuyen != "OK")
                return checkQuyen;

            try
            {
                return dal.DeleteNguoiDung(maNguoiDung) ? "OK" : "Xóa tài khoản thất bại!";
            }
            catch (SqlException ex) when (ex.Number == 547)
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
