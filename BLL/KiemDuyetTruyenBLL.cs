using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class KiemDuyetTruyenBLL
    {
        private readonly KiemDuyetTruyenDAL dal = new KiemDuyetTruyenDAL();

        public DataTable GetDanhSachTruyen(string trangThaiDuyet = "", string keyword = "")
        {
            return dal.GetDanhSachTruyen(trangThaiDuyet, keyword);
        }

        public DataTable GetDanhSachAdmin()
        {
            return dal.GetDanhSachAdmin();
        }

        public DataTable GetLichSuKiemDuyet(int maTruyen = 0)
        {
            return dal.GetLichSuKiemDuyet(maTruyen);
        }

        public string ThucHienKiemDuyet(KiemDuyetTruyenDTO kd)
        {
            if (kd == null || kd.MaTruyen <= 0)
                return "Vui lòng chọn truyện cần kiểm duyệt trên bảng!";

            if (kd.MaAdmin <= 0)
                return "Vui lòng chọn quản trị viên thực hiện kiểm duyệt!";

            if (kd.KetQua != "DaDuyet" && kd.KetQua != "TuChoi" && kd.KetQua != "YeuCauChinhSua")
                return "Kết quả kiểm duyệt không hợp lệ!";

            if ((kd.KetQua == "TuChoi" || kd.KetQua == "YeuCauChinhSua") && string.IsNullOrWhiteSpace(kd.LiDo))
                return "Vui lòng nhập lý do khi Từ chối hoặc Yêu cầu chỉnh sửa!";

            if (!string.IsNullOrWhiteSpace(kd.LiDo) && kd.LiDo.Trim().Length > 1000)
                return "Lý do kiểm duyệt không được vượt quá 1000 ký tự!";

            try
            {
                return dal.ThucHienKiemDuyet(kd) ? "OK" : "Không tìm thấy truyện hoặc kiểm duyệt thất bại!";
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return "Dữ liệu kiểm duyệt không hợp lệ (kiểm tra lại mã truyện hoặc tài khoản Admin)!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }
    }
}
