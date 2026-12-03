using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class BaoCaoBinhLuanBLL
    {
        private readonly BaoCaoBinhLuanDAL dal = new BaoCaoBinhLuanDAL();

        public bool KiemTraKetNoi(out string thongBao)
        {
            return dal.KiemTraKetNoi(out thongBao);
        }

        public NguoiDungDTO? LayAdminDangNhap(int? maAdmin)
        {
            if (!maAdmin.HasValue || maAdmin.Value <= 0)
            {
                return null;
            }

            return dal.LayAdminDangNhap(maAdmin.Value);
        }

        public DataTable LayDanhSachBaoCaoBinhLuan(string trangThaiBaoCao = "", string keyword = "")
        {
            return dal.LayDanhSachBaoCaoBinhLuan(trangThaiBaoCao, keyword);
        }

        public bool XuLyBaoCao(BaoCaoBinhLuanDTO dto, out string thongBao)
        {
            if (dto == null || dto.MaBaoCao <= 0)
            {
                thongBao = "Chọn một báo cáo bình luận để xử lý!";
                return false;
            }

            if (dto.MaAdminXuLy <= 0)
            {
                thongBao = "Chọn quản trị viên thực hiện xử lý!";
                return false;
            }

            if (dto.HanhDong != "XoaBinhLuan" &&
                dto.HanhDong != "AnBinhLuan" &&
                dto.HanhDong != "TuChoiBaoCao")
            {
                thongBao = "Hành động xử lý không hợp lệ!";
                return false;
            }

            dto.GhiChuXuLy = (dto.GhiChuXuLy ?? string.Empty).Trim();

            if (dto.HanhDong == "TuChoiBaoCao" && string.IsNullOrWhiteSpace(dto.GhiChuXuLy))
            {
                thongBao = "Nhập ghi chú xử lý khi từ chối báo cáo!";
                return false;
            }

            if (dto.GhiChuXuLy.Length > 1000)
            {
                thongBao = "Ghi chú xử lý không được vượt quá 1000 ký tự!";
                return false;
            }

            if (dto.HanhDong == "TuChoiBaoCao")
            {
                dto.KhoaTaiKhoan = false;
            }

            try
            {
                return dal.ThucHienXuLyBaoCao(dto, out thongBao);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                thongBao = "Dữ liệu xử lý không hợp lệ (kiểm tra lại mã báo cáo hoặc tài khoản Admin)!";
                return false;
            }
            catch (SqlException ex)
            {
                thongBao = "Lỗi cơ sở dữ liệu: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi hệ thống: " + ex.Message;
                return false;
            }
        }
    }
}

