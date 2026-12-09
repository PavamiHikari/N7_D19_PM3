using System;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public static class AdminSession
    {
        public static NguoiDungDTO? CurrentAdmin { get; private set; }

        public static bool DaDangNhap =>
            CurrentAdmin != null
            && CurrentAdmin.MaNguoiDung > 0
            && string.Equals(CurrentAdmin.TenVaiTro, "Admin", StringComparison.OrdinalIgnoreCase)
            && string.Equals(CurrentAdmin.TrangThai, "HoatDong", StringComparison.OrdinalIgnoreCase);

        public static int? CurrentAdminId => DaDangNhap ? CurrentAdmin!.MaNguoiDung : null;

        public static string TenHienThi =>
            DaDangNhap
                ? $"{CurrentAdmin!.TenNguoiDung} ({CurrentAdmin.TenDangNhap})"
                : "Chưa đăng nhập Admin";

        public static void DangNhap(NguoiDungDTO admin)
        {
            if (admin == null || admin.MaNguoiDung <= 0)
            {
                throw new ArgumentException("Thông tin tài khoản Admin không hợp lệ.", nameof(admin));
            }

            if (!string.Equals(admin.TenVaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Chỉ tài khoản có vai trò Admin mới được phép thiết lập phiên quản trị.");
            }

            if (!string.Equals(admin.TrangThai, "HoatDong", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Tài khoản Admin đang bị khóa.");
            }

            CurrentAdmin = admin;
        }

        public static void DangXuat()
        {
            CurrentAdmin = null;
        }
    }
}

