using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DAL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.BLL
{
    
    public class TheLoaiBLL
    {
        
        private TheLoaiDAL theLoaiDAL = new TheLoaiDAL();

        //
        public DataTable LayDanhSachTheLoai()
        {
            return theLoaiDAL.LayDanhSachTheLoai();
        }

        // 
        public bool ThemTheLoai(TheLoaiDTO theLoai, out string thongBao)
        {

            theLoai.TenTheLoai = theLoai.TenTheLoai.Trim();
            theLoai.MoTa = theLoai.MoTa.Trim();

          
            if (string.IsNullOrEmpty(theLoai.TenTheLoai))
            {
                thongBao = "Vui lòng nhập tên thể loại!";
                return false;
            }

        
            if (theLoai.TenTheLoai.Length > 100)
            {
                thongBao = "Tên thể loại không được vượt quá 100 ký tự!";
                return false;
            }

            if (theLoai.MoTa.Length > 500)
            {
                thongBao = "Mô tả thể loại không được vượt quá 500 ký tự!";
                return false;
            }

            try
            {
       
                bool daTonTai = theLoaiDAL.KiemTraTrungTenTheLoai(theLoai.TenTheLoai, 0);
                if (daTonTai == true)
                {
                    thongBao = "Tên thể loại này đã tồn tại trong hệ thống!";
                    return false;
                }

               
                bool ketQua = theLoaiDAL.ThemTheLoai(theLoai);
                if (ketQua == true)
                {
                    thongBao = "Thêm thể loại mới thành công!";
                    return true;
                }
                else
                {
                    thongBao = "Thêm thể loại thất bại. Vui lòng thử lại!";
                    return false;
                }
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

        //
        public bool SuaTheLoai(TheLoaiDTO theLoai, out string thongBao)
        {
         
            if (theLoai.MaTheLoai <= 0)
            {
                thongBao = "Vui lòng chọn một thể loại trong danh sách để cập nhật!";
                return false;
            }

          
            theLoai.TenTheLoai = theLoai.TenTheLoai.Trim();
            theLoai.MoTa = theLoai.MoTa.Trim();

            if (string.IsNullOrEmpty(theLoai.TenTheLoai))
            {
                thongBao = "Tên thể loại không được để trống!";
                return false;
            }

            if (theLoai.TenTheLoai.Length > 100)
            {
                thongBao = "Tên thể loại không được vượt quá 100 ký tự!";
                return false;
            }

            if (theLoai.MoTa.Length > 500)
            {
                thongBao = "Mô tả thể loại không được vượt quá 500 ký tự!";
                return false;
            }

            try
            {
   
                bool daTonTai = theLoaiDAL.KiemTraTrungTenTheLoai(theLoai.TenTheLoai, theLoai.MaTheLoai);
                if (daTonTai == true)
                {
                    thongBao = "Tên thể loại này đã được sử dụng cho thể loại khác!";
                    return false;
                }

               
                bool ketQua = theLoaiDAL.SuaTheLoai(theLoai);
                if (ketQua == true)
                {
                    thongBao = "Cập nhật thể loại thành công!";
                    return true;
                }
                else
                {
                    thongBao = "Không tìm thấy thể loại cần cập nhật!";
                    return false;
                }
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

        //
        public bool XoaTheLoai(int maTheLoai, out string thongBao)
        {
            
            if (maTheLoai <= 0)
            {
                thongBao = "Vui lòng chọn một thể loại trong danh sách để xóa!";
                return false;
            }

            try
            {
             
                bool ketQua = theLoaiDAL.XoaTheLoai(maTheLoai);
                if (ketQua == true)
                {
                    thongBao = "Xóa thể loại thành công!";
                    return true;
                }
                else
                {
                    thongBao = "Không tìm thấy thể loại cần xóa!";
                    return false;
                }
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