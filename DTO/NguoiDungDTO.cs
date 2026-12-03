using System;

namespace N7_D19_PM3.DTO
{
    public class NguoiDungDTO
    {
        public int MaNguoiDung { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string TenNguoiDung { get; set; }
        public string AnhDaiDien { get; set; }
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
        public string TrangThai { get; set; } // 'HoatDong' hoặc 'BiKhoa'
        public DateTime NgayTao { get; set; }
        public DateTime? LanDangNhapCuoi { get; set; }
    }
}