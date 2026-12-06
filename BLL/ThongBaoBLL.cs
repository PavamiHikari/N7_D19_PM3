using System;
using System.Data;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class ThongBaoBLL
    {
        private readonly ThongBaoDAL dal = new ThongBaoDAL();

        public DataTable LayDanhSachThongBao() => dal.LayDanhSachThongBao();

        public bool ThemThongBao(ThongBaoDTO dto, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(dto.TieuDe))
            {
                thongBao = "Vui lòng nhập tiêu đề Thông báo!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(dto.NoiDung))
            {
                thongBao = "Vui lòng nhập nội dung Thông báo!";
                return false;
            }
            if (dto.NgayHetHan.HasValue && dto.NgayHetHan.Value < DateTime.Now.AddMinutes(-1))
            {
                thongBao = "Ngày hết hạn không được nhỏ hơn thời điểm tạo!";
                return false;
            }

            bool ok = dal.ThemThongBao(dto);
            thongBao = ok ? "Thêm Thông báo thành công!" : "Không thể thêm Thông báo!";
            return ok;
        }

        public bool CapNhatThongBao(ThongBaoDTO dto, out string thongBao)
        {
            if (dto.MaThongBao <= 0)
            {
                thongBao = "Vui lòng chọn Thông báo cần cập nhật!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(dto.TieuDe))
            {
                thongBao = "Vui lòng nhập tiêu đề Thông báo!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(dto.NoiDung))
            {
                thongBao = "Vui lòng nhập nội dung Thông báo!";
                return false;
            }

            bool ok = dal.CapNhatThongBao(dto);
            thongBao = ok ? "Cập nhật Thông báo thành công!" : "Không thể cập nhật Thông báo!";
            return ok;
        }

        public bool XoaThongBao(int maThongBao) => maThongBao > 0 && dal.XoaThongBao(maThongBao);

        public bool DoiGhimTrangChu(int maThongBao, bool ghim) => maThongBao > 0 && dal.DoiGhimTrangChu(maThongBao, ghim);
    }
}
