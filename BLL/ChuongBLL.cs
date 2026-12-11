using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class ChuongBLL
    {
        private ChuongDAL chuongDAL = new ChuongDAL();

        public DataTable LayDanhSachTruyen()
        {
            return chuongDAL.LayDanhSachTruyen();
        }

        public DataTable LayDanhSachChuong(int maTruyenLoc = 0)
        {
            return chuongDAL.LayDanhSachChuong(maTruyenLoc);
        }

        private bool KiemTraDuLieuHopLe(ChuongDTO chuong, out string thongBao)
        {
            chuong.TieuDe = (chuong.TieuDe ?? string.Empty).Trim();
            chuong.NoiDung = (chuong.NoiDung ?? string.Empty).Trim();

            if (chuong.MaTruyen <= 0)
            {
                thongBao = "Vui lòng chọn truyện cho chương này!";
                return false;
            }

            if (chuong.SoChuong <= 0)
            {
                thongBao = "Số chương phải lớn hơn 0!";
                return false;
            }

            if (chuong.TieuDe.Length > 255)
            {
                thongBao = "Tiêu đề chương không được vượt quá 255 ký tự!";
                return false;
            }

            if (string.IsNullOrEmpty(chuong.NoiDung))
            {
                thongBao = "Vui lòng nhập nội dung chương!";
                return false;
            }

            if (chuong.TrangThaiXuatBan != "BanNhap" &&
                chuong.TrangThaiXuatBan != "DaXuatBan" &&
                chuong.TrangThaiXuatBan != "An")
            {
                thongBao = "Trạng thái xuất bản không hợp lệ!";
                return false;
            }

            thongBao = string.Empty;
            return true;
        }

        public bool ThemChuong(ChuongDTO chuong, out string thongBao)
        {
            if (!KiemTraDuLieuHopLe(chuong, out thongBao))
            {
                return false;
            }

            try
            {
                if (chuongDAL.KiemTraTrungSoChuong(chuong.MaTruyen, chuong.SoChuong, 0))
                {
                    thongBao = "Số chương này đã tồn tại trong truyện đã chọn!";
                    return false;
                }

                if (chuongDAL.ThemChuong(chuong))
                {
                    thongBao = "Thêm chương mới thành công!";
                    return true;
                }

                thongBao = "Thêm chương thất bại. Vui lòng thử lại!";
                return false;
            }
            catch (SqlException loiSql)
            {
                thongBao = "Lỗi cơ sở dữ liệu: " + loiSql.Message;
                return false;
            }
            catch (Exception loiChung)
            {
                thongBao = "Đã xảy ra lỗi: " + loiChung.Message;
                return false;
            }
        }

        public bool SuaChuong(ChuongDTO chuong, out string thongBao)
        {
            if (chuong.MaChuong <= 0)
            {
                thongBao = "Vui lòng chọn một chương trong danh sách để cập nhật!";
                return false;
            }

            if (!KiemTraDuLieuHopLe(chuong, out thongBao))
            {
                return false;
            }

            try
            {
                if (chuongDAL.KiemTraTrungSoChuong(chuong.MaTruyen, chuong.SoChuong, chuong.MaChuong))
                {
                    thongBao = "Số chương này đã bị trùng với chương khác trong cùng truyện!";
                    return false;
                }

                if (chuongDAL.SuaChuong(chuong))
                {
                    thongBao = "Cập nhật chương thành công!";
                    return true;
                }

                thongBao = "Không tìm thấy chương cần cập nhật!";
                return false;
            }
            catch (SqlException loiSql)
            {
                thongBao = "Lỗi cơ sở dữ liệu: " + loiSql.Message;
                return false;
            }
            catch (Exception loiChung)
            {
                thongBao = "Đã xảy ra lỗi: " + loiChung.Message;
                return false;
            }
        }

        public bool CapNhatTrangThaiChuong(int maChuong, string trangThaiXuatBan)
        {
            return CapNhatTrangThaiChuong(maChuong, trangThaiXuatBan, out _);
        }

        public bool CapNhatTrangThaiChuong(int maChuong, string trangThaiXuatBan, out string thongBao)
        {
            if (maChuong <= 0)
            {
                thongBao = "Vui lòng chọn một chương trong danh sách để cập nhật trạng thái!";
                return false;
            }

            trangThaiXuatBan = (trangThaiXuatBan ?? string.Empty).Trim();
            if (trangThaiXuatBan != "BanNhap" &&
                trangThaiXuatBan != "DaXuatBan" &&
                trangThaiXuatBan != "An")
            {
                thongBao = "Trạng thái xuất bản không hợp lệ!";
                return false;
            }

            try
            {
                if (chuongDAL.CapNhatTrangThaiChuong(maChuong, trangThaiXuatBan))
                {
                    thongBao = "Cập nhật trạng thái chương thành công!";
                    return true;
                }

                thongBao = "Không tìm thấy chương cần cập nhật trạng thái!";
                return false;
            }
            catch (SqlException loiSql)
            {
                thongBao = "Lỗi cơ sở dữ liệu: " + loiSql.Message;
                return false;
            }
            catch (Exception loiChung)
            {
                thongBao = "Đã xảy ra lỗi: " + loiChung.Message;
                return false;
            }
        }

        public bool XoaChuong(int maChuong, out string thongBao)
        {
            if (maChuong <= 0)
            {
                thongBao = "Vui lòng chọn một chương trong danh sách để xóa!";
                return false;
            }

            try
            {
                if (chuongDAL.XoaChuong(maChuong))
                {
                    thongBao = "Xóa chương thành công!";
                    return true;
                }

                thongBao = "Không tìm thấy chương cần xóa!";
                return false;
            }
            catch (SqlException loiSql)
            {
                thongBao = "Lỗi cơ sở dữ liệu khi xóa: " + loiSql.Message;
                return false;
            }
            catch (Exception loiChung)
            {
                thongBao = "Đã xảy ra lỗi: " + loiChung.Message;
                return false;
            }
        }
    }
}