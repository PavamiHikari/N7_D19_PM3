using System;
using System.Collections.Generic;
using System.Text;

namespace N7_D19_PM3.DTO
{
    public class KiemDuyetTruyenDTO
    {
        public int MaKiemDuyet { get; set; }
        public int MaTruyen { get; set; }
        public int MaAdmin { get; set; }
        public string KetQua { get; set; } // 'DaDuyet', 'TuChoi', 'YeuCauChinhSua'
        public string LiDo { get; set; }   // Khớp tên cột LiDo trong bảng KiemDuyetTruyen
        public DateTime NgayDuyet { get; set; }
    }
}
