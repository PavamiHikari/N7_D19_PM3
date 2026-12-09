using System;

namespace N7_D19_PM3.DTO
{
    public class CauHinhDTO
    {
        public int MaCauHinh { get; set; }
        public string TenCauHinh { get; set; } = string.Empty;
        public string ThietLap { get; set; } = string.Empty;
        public string? GiaTriMacDinh { get; set; }
        public string NhomCauHinh { get; set; } = "Chung";
        public string MoTa { get; set; } = string.Empty;
        public int? MaAdminCapNhat { get; set; }
        public DateTime NgayCapNhat { get; set; }
    }
}
