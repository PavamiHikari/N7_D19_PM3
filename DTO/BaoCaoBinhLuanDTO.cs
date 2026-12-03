using System;

namespace N7_D19_PM3.DTO
{
    public class BaoCaoBinhLuanDTO
    {
        public int MaBaoCao { get; set; }
        public int MaBinhLuan { get; set; }
        public int MaNguoiBinhLuan { get; set; }
        public int MaAdminXuLy { get; set; }
        public string HanhDong { get; set; } = string.Empty; // XoaBinhLuan | AnBinhLuan | TuChoiBaoCao
        public bool KhoaTaiKhoan { get; set; }
        public string GhiChuXuLy { get; set; } = string.Empty;
        public DateTime? NgayXuLy { get; set; }
    }
}

