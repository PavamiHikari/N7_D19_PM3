using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class BaoCaoViPhamBLL
    {
        private readonly BaoCaoViPhamDAL dal = new BaoCaoViPhamDAL();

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

        public DataTable LayDanhSachNguoiBaoCao()
        {
            return dal.LayDanhSachNguoiBaoCao();
        }

        public DataTable LayDanhSachDoiTuongTheoLoai(string loaiDoiTuong)
        {
            return dal.LayDanhSachDoiTuongTheoLoai(loaiDoiTuong);
        }

        public DataTable LayDanhSachBaoCaoViPham(string loaiDoiTuong = "", string trangThai = "", string keyword = "")
        {
            return dal.LayDanhSachBaoCaoViPham(loaiDoiTuong, trangThai, keyword);
        }

        public bool TiepNhanBaoCaoMoi(BaoCaoViPhamDTO dto, out int maBaoCaoMoi, out string thongBao)
        {
            maBaoCaoMoi = 0;

            if (dto == null || dto.MaNguoiBaoCao <= 0)
            {
                thongBao = "Vui lòng chọn người báo cáo!";
                return false;
            }

            if (!LaLoaiDoiTuongHopLe(dto.LoaiDoiTuong))
            {
                thongBao = "Loại đối tượng vi phạm không hợp lệ (chỉ hỗ trợ NguoiDung, TacGia, Truyen, Tap, Chuong)!";
                return false;
            }

            if (dto.MaDoiTuong <= 0)
            {
                thongBao = "Vui lòng chọn đối tượng bị báo cáo!";
                return false;
            }

            dto.LiDo = (dto.LiDo ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(dto.LiDo))
            {
                thongBao = "Vui lòng nhập lý do báo cáo vi phạm!";
                return false;
            }

            if (dto.LiDo.Length > 1000)
            {
                thongBao = "Lý do báo cáo không được vượt quá 1000 ký tự!";
                return false;
            }

            try
            {
                return dal.TiepNhanBaoCaoMoi(dto, out maBaoCaoMoi, out thongBao);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                thongBao = "Dữ liệu tiếp nhận báo cáo không hợp lệ (kiểm tra người báo cáo hoặc đối tượng)!";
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

        public bool XuLyBaoCaoViPham(BaoCaoViPhamDTO dto, out string thongBao)
        {
            if (dto == null || dto.MaBaoCao <= 0)
            {
                thongBao = "Vui lòng chọn một báo cáo vi phạm trên bảng để xử lý!";
                return false;
            }

            if (dto.MaAdminXuLy <= 0)
            {
                thongBao = "Admin chưa đăng nhập! Không thể thực hiện xử lý báo cáo.";
                return false;
            }

            if (dto.TrangThai != "DangXuLy" && dto.TrangThai != "DaXuLy" && dto.TrangThai != "TuChoi")
            {
                thongBao = "Trạng thái xử lý không hợp lệ!";
                return false;
            }

            dto.GhiChuXuLy = (dto.GhiChuXuLy ?? string.Empty).Trim();

            if (dto.TrangThai == "TuChoi" && string.IsNullOrWhiteSpace(dto.GhiChuXuLy))
            {
                thongBao = "Vui lòng nhập ghi chú xử lý khi từ chối báo cáo!";
                return false;
            }

            if (dto.GhiChuXuLy.Length > 1000)
            {
                thongBao = "Ghi chú xử lý không được vượt quá 1000 ký tự!";
                return false;
            }

            if (dto.TrangThai != "DaXuLy")
            {
                dto.ApDungBienPhap = false;
                dto.BienPhap = string.Empty;
            }
            else if (dto.ApDungBienPhap && string.IsNullOrWhiteSpace(dto.BienPhap))
            {
                thongBao = "Vui lòng chọn biện pháp xử lý áp dụng lên đối tượng!";
                return false;
            }

            try
            {
                return dal.XuLyBaoCaoViPham(dto, out thongBao);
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

        private static bool LaLoaiDoiTuongHopLe(string loaiDoiTuong)
        {
            return loaiDoiTuong == "NguoiDung"
                || loaiDoiTuong == "TacGia"
                || loaiDoiTuong == "Truyen"
                || loaiDoiTuong == "Tap"
                || loaiDoiTuong == "Chuong";
        }
    }
}

