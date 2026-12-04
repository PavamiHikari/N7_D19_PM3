using System;

namespace N7_D19_PM3.DTO
{
    public class BannerDTO
    {
        public int MaBanner { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string HinhAnh { get; set; } = string.Empty;
        public string ViTriHienThi { get; set; } = "TrangChu";
        public int ThuTuHienThi { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public bool TrangThai { get; set; } = true;
        public int MaAdminTao { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
