using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class ThongBaoDAL
    {
        public DataTable LayDanhSachThongBao()
        {
            string sql = @"
                SELECT tb.MaThongBao, tb.TieuDe, tb.NoiDung, tb.LoaiThongBao, tb.HienThiTrangChu,
                       CASE WHEN tb.HienThiTrangChu = 1 THEN N'Đã ghim' ELSE N'Không' END AS HienThiTrangChuText,
                       tb.MaAdminTao, ISNULL(nd.TenNguoiDung, N'Admin') AS TenAdminTao, tb.NgayTao, tb.NgayHetHan
                FROM ThongBao tb
                LEFT JOIN NguoiDung nd ON tb.MaAdminTao = nd.MaNguoiDung
                ORDER BY tb.HienThiTrangChu DESC, tb.NgayTao DESC";
            return DBConnect.ExecuteQuery(sql);
        }

        public bool ThemThongBao(ThongBaoDTO dto)
        {
            string sql = @"
                INSERT INTO ThongBao (TieuDe, NoiDung, LoaiThongBao, HienThiTrangChu, MaAdminTao, NgayHetHan)
                VALUES (@TieuDe, @NoiDung, @LoaiThongBao, @HienThiTrangChu, @MaAdminTao, @NgayHetHan)";
            SqlParameter[] p =
            {
                new SqlParameter("@TieuDe", dto.TieuDe),
                new SqlParameter("@NoiDung", dto.NoiDung),
                new SqlParameter("@LoaiThongBao", dto.LoaiThongBao),
                new SqlParameter("@HienThiTrangChu", dto.HienThiTrangChu),
                new SqlParameter("@MaAdminTao", dto.MaAdminTao),
                new SqlParameter("@NgayHetHan", (object?)dto.NgayHetHan ?? DBNull.Value)
            };
            return DBConnect.ExecuteNonQuery(sql, p) > 0;
        }

        public bool CapNhatThongBao(ThongBaoDTO dto)
        {
            string sql = @"
                UPDATE ThongBao
                SET TieuDe = @TieuDe,
                    NoiDung = @NoiDung,
                    LoaiThongBao = @LoaiThongBao,
                    HienThiTrangChu = @HienThiTrangChu,
                    NgayHetHan = @NgayHetHan
                WHERE MaThongBao = @MaThongBao";
            SqlParameter[] p =
            {
                new SqlParameter("@MaThongBao", dto.MaThongBao),
                new SqlParameter("@TieuDe", dto.TieuDe),
                new SqlParameter("@NoiDung", dto.NoiDung),
                new SqlParameter("@LoaiThongBao", dto.LoaiThongBao),
                new SqlParameter("@HienThiTrangChu", dto.HienThiTrangChu),
                new SqlParameter("@NgayHetHan", (object?)dto.NgayHetHan ?? DBNull.Value)
            };
            return DBConnect.ExecuteNonQuery(sql, p) > 0;
        }

        public bool XoaThongBao(int maThongBao)
        {
            string sql = "DELETE FROM ThongBao WHERE MaThongBao = @MaThongBao";
            return DBConnect.ExecuteNonQuery(sql, new[] { new SqlParameter("@MaThongBao", maThongBao) }) > 0;
        }

        public bool DoiGhimTrangChu(int maThongBao, bool ghim)
        {
            string sql = "UPDATE ThongBao SET HienThiTrangChu = @Ghim WHERE MaThongBao = @MaThongBao";
            SqlParameter[] p =
            {
                new SqlParameter("@Ghim", ghim),
                new SqlParameter("@MaThongBao", maThongBao)
            };
            return DBConnect.ExecuteNonQuery(sql, p) > 0;
        }
    }
}
