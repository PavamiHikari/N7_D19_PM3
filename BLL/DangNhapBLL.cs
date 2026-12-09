using System;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    public class DangNhapBLL
    {
        private readonly DangNhapDAL dal = new DangNhapDAL();

        public bool KiemTraKetNoi(out string thongBao)
        {
            return dal.KiemTraKetNoi(out thongBao);
        }

        public bool DangNhapAdmin(string tenDangNhap, string matKhau, out NguoiDungDTO? admin, out string thongBao)
        {
            admin = null;

            string user = (tenDangNhap ?? string.Empty).Trim();
            string pass = matKhau ?? string.Empty;

            if (string.IsNullOrWhiteSpace(user))
            {
                thongBao = "Vui lòng nhập tên đăng nhập!";
                return false;
            }

            if (user.Length > 50)
            {
                thongBao = "Tên đăng nhập không được vượt quá 50 ký tự!";
                return false;
            }

            if (string.IsNullOrEmpty(pass))
            {
                thongBao = "Vui lòng nhập mật khẩu!";
                return false;
            }

            if (pass.Length > 50)
            {
                thongBao = "Mật khẩu không được vượt quá 50 ký tự!";
                return false;
            }

            try
            {
                return dal.DangNhapAdmin(user, pass, out admin, out thongBao);
            }
            catch (SqlException ex)
            {
                thongBao = "Lỗi cơ sở dữ liệu khi đăng nhập: " + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi hệ thống khi đăng nhập: " + ex.Message;
                return false;
            }
        }
    }
}

