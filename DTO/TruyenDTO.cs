using System;

namespace N7_D19_PM3.DTO
{
    public class TruyenDTO
    {
        public int MaTruyen { get; set; }
        public int MaTacGia { get; set; }
        public string ButDanh { get; set; } = string.Empty;
        public string TenTruyen { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public string AnhBia { get; set; } = string.Empty;
        public string TrangThaiPhatHanh { get; set; } = "DangTienHanh";
        public string TrangThaiDuyet { get; set; } = "ChoDuyet";
        public bool LenTop { get; set; }
        public long LuotDoc { get; set; }
        public DateTime NgayTao { get; set; }
        public DateTime CapNhatGanNhat { get; set; }
    }
}