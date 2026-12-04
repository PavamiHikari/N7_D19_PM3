using System.Data;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class BannerBLL
    {
        private readonly BannerDAL dal = new BannerDAL();

        public bool KiemTraKetNoi(out string thongBao) => DBConnect.KiemTraKetNoi(out thongBao);

        public DataTable LayDanhSachAdmin() => dal.LayDanhSachAdmin();

        public DataTable LayDanhSachBanner() => dal.LayDanhSachBanner();

        public bool ThemBanner(BannerDTO dto, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(dto.TieuDe))
            {
                thongBao = "Vui lòng nhập tiêu đề Banner!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(dto.HinhAnh))
            {
                thongBao = "Vui lòng nhập đường dẫn hoặc chọn hình ảnh Banner!";
                return false;
            }
            if (dto.NgayBatDau.HasValue && dto.NgayKetThuc.HasValue && dto.NgayKetThuc.Value < dto.NgayBatDau.Value)
            {
                thongBao = "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!";
                return false;
            }

            bool ok = dal.ThemBanner(dto);
            thongBao = ok ? "Thêm Banner thành công!" : "Không thể thêm Banner!";
            return ok;
        }

        public bool CapNhatBanner(BannerDTO dto, out string thongBao)
        {
            if (dto.MaBanner <= 0)
            {
                thongBao = "Vui lòng chọn Banner cần cập nhật!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(dto.TieuDe))
            {
                thongBao = "Vui lòng nhập tiêu đề Banner!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(dto.HinhAnh))
            {
                thongBao = "Vui lòng nhập đường dẫn hoặc chọn hình ảnh Banner!";
                return false;
            }
            if (dto.NgayBatDau.HasValue && dto.NgayKetThuc.HasValue && dto.NgayKetThuc.Value < dto.NgayBatDau.Value)
            {
                thongBao = "Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!";
                return false;
            }

            bool ok = dal.CapNhatBanner(dto);
            thongBao = ok ? "Cập nhật Banner thành công!" : "Không thể cập nhật Banner!";
            return ok;
        }

        public bool XoaBanner(int maBanner) => maBanner > 0 && dal.XoaBanner(maBanner);

        public bool DoiTrangThaiBanner(int maBanner, bool trangThai) => maBanner > 0 && dal.DoiTrangThaiBanner(maBanner, trangThai);
    }
}
