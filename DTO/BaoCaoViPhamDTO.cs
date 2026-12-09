using System;

namespace N7_D19_PM3.DTO
{
    public class BaoCaoViPhamDTO
    {
        public int MaBaoCao { get; set; }
        public int MaNguoiBaoCao { get; set; }
        public string LoaiDoiTuong { get; set; } = string.Empty; // NguoiDung | TacGia | Truyen | Tap | Chuong
        public int MaDoiTuong { get; set; }
        public string LiDo { get; set; } = string.Empty;
        public string TrangThai { get; set; } = "ChoXuLy"; // ChoXuLy | DangXuLy | DaXuLy | TuChoi
        public int MaAdminXuLy { get; set; }
        public string GhiChuXuLy { get; set; } = string.Empty;
        public bool ApDungBienPhap { get; set; }
        public string BienPhap { get; set; } = string.Empty;
        public DateTime NgayBaoCao { get; set; }
        public DateTime? NgayXuLy { get; set; }
    }
}

