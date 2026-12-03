using System;

namespace N7_D19_PM3.DTO     
{
    public class TacGiaDTO
    {
        public int MaTacGia { get; set; }
        public int? MaNguoiDung { get; set; } // Nullable theo thiết kế CSDL
        public string TenDangNhapLienKet { get; set; }
        public string ButDanh { get; set; }
        public string GioiThieu { get; set; }
        public string AnhDaiDien { get; set; }
        public string TrangThai { get; set; } // 'HoatDong', 'TamNgung', 'BiKhoa'
        public DateTime NgayTao { get; set; }
    }
}