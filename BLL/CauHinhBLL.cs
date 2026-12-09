using System.Collections.Generic;
using System.Data;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class CauHinhBLL
    {
        private readonly CauHinhDAL dal = new CauHinhDAL();

        public bool KiemTraKetNoi(out string thongBao) => DBConnect.KiemTraKetNoi(out thongBao);

        public DataTable LayDanhSachAdmin() => dal.LayDanhSachAdmin();

        public DataTable LayDanhSachCauHinh() => dal.LayDanhSachCauHinh();

        public int KhoiPhucMacDinh(int maAdmin) => maAdmin > 0 ? dal.KhoiPhucMacDinh(maAdmin) : 0;

        public void LuuNhieuCauHinh(IEnumerable<CauHinhDTO> items)
        {
            foreach (var item in items)
            {
                dal.LuuHoacCapNhatCauHinh(item);
            }
        }

        public bool ThemCauHinh(CauHinhDTO dto, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(dto.TenCauHinh))
            {
                thongBao = "Vui lòng nhập Tên cấu hình!";
                return false;
            }
            bool ok = dal.ThemCauHinh(dto);
            thongBao = ok ? "Thêm cấu hình thành công!" : "Không thể thêm cấu hình!";
            return ok;
        }

        public bool CapNhatCauHinh(CauHinhDTO dto, out string thongBao)
        {
            if (dto.MaCauHinh <= 0)
            {
                thongBao = "Vui lòng chọn cấu hình cần cập nhật!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(dto.TenCauHinh))
            {
                thongBao = "Tên cấu hình không được để trống!";
                return false;
            }
            bool ok = dal.CapNhatCauHinh(dto);
            thongBao = ok ? "Cập nhật cấu hình thành công!" : "Không thể cập nhật cấu hình!";
            return ok;
        }

        public bool XoaCauHinh(int maCauHinh) => maCauHinh > 0 && dal.XoaCauHinh(maCauHinh);
    }
}
