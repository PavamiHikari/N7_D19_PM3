using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class KiemDuyetTruyenDAL
    {
        // Lấy danh sách truyện kèm tác giả, thể loại và số chương để kiểm duyệt
        public DataTable GetDanhSachTruyen(string trangThaiDuyet = "", string keyword = "")
        {
            string query = @"
                SELECT t.MaTruyen,
                       t.TenTruyen,
                       tg.ButDanh,
                       ISNULL(STUFF((
                           SELECT N', ' + tl.TenTheLoai
                           FROM Truyen_TheLoai ttl
                           INNER JOIN TheLoai tl ON ttl.MaTheLoai = tl.MaTheLoai
                           WHERE ttl.MaTruyen = t.MaTruyen
                           FOR XML PATH(''), TYPE
                       ).value('.', 'NVARCHAR(MAX)'), 1, 2, N''), N'Chưa phân loại') AS TheLoai,
                       (SELECT COUNT(1) FROM Tap tp WHERE tp.MaTruyen = t.MaTruyen) AS SoTap,
                       (SELECT COUNT(1) FROM Chuong c WHERE c.MaTruyen = t.MaTruyen) AS SoChuong,
                       t.TrangThaiPhatHanh,
                       t.TrangThaiDuyet,
                       t.MoTa,
                       t.AnhBia,
                       t.NgayTao,
                       t.CapNhatGanNhat
                FROM Truyen t
                INNER JOIN TacGia tg ON t.MaTacGia = tg.MaTacGia
                WHERE (@TrangThaiDuyet = '' OR t.TrangThaiDuyet = @TrangThaiDuyet)
                  AND (@Keyword = N''
                       OR t.TenTruyen LIKE @SearchPattern
                       OR tg.ButDanh LIKE @SearchPattern
                       OR CAST(t.MaTruyen AS NVARCHAR(20)) = @Keyword)
                ORDER BY t.CapNhatGanNhat DESC, t.MaTruyen DESC";

            string kw = (keyword ?? string.Empty).Trim();
            SqlParameter[] parameters =
            {
                new SqlParameter("@TrangThaiDuyet", SqlDbType.VarChar, 20) { Value = (trangThaiDuyet ?? string.Empty).Trim() },
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = kw },
                new SqlParameter("@SearchPattern", SqlDbType.NVarChar, 102) { Value = "%" + kw + "%" }
            };

            return DBConnect.ExecuteQuery(query, parameters);
        }

        // Lấy danh sách tài khoản Admin đang hoạt động (gán cho MaAdmin khi kiểm duyệt)
        public DataTable GetDanhSachAdmin()
        {
            string query = @"
                SELECT nd.MaNguoiDung, (nd.TenDangNhap + N' - ' + nd.TenNguoiDung) AS HienThi
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE vt.TenVaiTro = N'Admin' AND nd.TrangThai = 'HoatDong'
                ORDER BY nd.MaNguoiDung ASC";

            return DBConnect.ExecuteQuery(query);
        }

        // Lấy lịch sử kiểm duyệt (truyền maTruyen = 0 để xem toàn bộ lịch sử)
        public DataTable GetLichSuKiemDuyet(int maTruyen = 0)
        {
            string query = @"
                SELECT kd.MaKiemDuyet,
                       kd.MaTruyen,
                       t.TenTruyen,
                       nd.TenDangNhap + N' (' + nd.TenNguoiDung + N')' AS NguoiDuyet,
                       kd.KetQua,
                       kd.LiDo,
                       kd.NgayDuyet
                FROM KiemDuyetTruyen kd
                INNER JOIN Truyen t ON kd.MaTruyen = t.MaTruyen
                INNER JOIN NguoiDung nd ON kd.MaAdmin = nd.MaNguoiDung
                WHERE (@MaTruyen = 0 OR kd.MaTruyen = @MaTruyen)
                ORDER BY kd.NgayDuyet DESC, kd.MaKiemDuyet DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaTruyen", SqlDbType.Int) { Value = maTruyen }
            };

            return DBConnect.ExecuteQuery(query, parameters);
        }

        // Cập nhật trạng thái duyệt của truyện + lưu bản ghi vào KiemDuyetTruyen trong 1 Transaction
        public bool ThucHienKiemDuyet(KiemDuyetTruyenDTO kd)
        {
            string query = @"
                BEGIN TRANSACTION;
                BEGIN TRY
                    UPDATE Truyen
                    SET TrangThaiDuyet = @KetQua,
                        CapNhatGanNhat = GETDATE()
                    WHERE MaTruyen = @MaTruyen;

                    IF @@ROWCOUNT = 0
                    BEGIN
                        ROLLBACK TRANSACTION;
                        RETURN;
                    END

                    INSERT INTO KiemDuyetTruyen (MaTruyen, MaAdmin, KetQua, LiDo)
                    VALUES (@MaTruyen, @MaAdmin, @KetQua, @LiDo);

                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                    THROW;
                END CATCH";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaTruyen", SqlDbType.Int) { Value = kd.MaTruyen },
                new SqlParameter("@MaAdmin", SqlDbType.Int) { Value = kd.MaAdmin },
                new SqlParameter("@KetQua", SqlDbType.VarChar, 20) { Value = kd.KetQua },
                new SqlParameter("@LiDo", SqlDbType.NVarChar, 1000)
                {
                    Value = string.IsNullOrWhiteSpace(kd.LiDo) ? (object)DBNull.Value : kd.LiDo.Trim()
                }
            };

            return DBConnect.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
