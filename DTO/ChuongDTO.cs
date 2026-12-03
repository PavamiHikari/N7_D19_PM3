using System;

namespace N7_D19_PM3.DTO
{
    public class ChuongDTO
    {
        public int MaChuong { get; set; }
        public int MaTruyen { get; set; }
        public int SoChuong { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public string TrangThaiXuatBan { get; set; } = "BanNhap"; // BanNhap | DaXuatBan | An
        public long LuotDoc { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime NgayCapNhat { get; set; }
    }
}