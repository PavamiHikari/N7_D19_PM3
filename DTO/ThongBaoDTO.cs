using System;

namespace N7_D19_PM3.DTO
{
    public class ThongBaoDTO
    {
        public int MaThongBao { get; set; }
        public string TieuDe { get; set; } = string.Empty;
        public string NoiDung { get; set; } = string.Empty;
        public string LoaiThongBao { get; set; } = "HeThong";
        public bool HienThiTrangChu { get; set; }
        public int MaAdminTao { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime? NgayHetHan { get; set; }
    }
}
