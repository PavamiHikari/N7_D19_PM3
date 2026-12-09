using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class BaoCaoViPhamDAL
    {
        private const string DatabaseName = "DGTT_Data";

        private static SqlConnection TaoVaMoKetNoi()
        {
            SqlConnection conn = KetNoiCSDL.TaoKetNoi();
            conn.Open();
            if (!string.Equals(conn.Database, DatabaseName, StringComparison.OrdinalIgnoreCase))
            {
                conn.ChangeDatabase(DatabaseName);
            }
            return conn;
        }

        public bool KiemTraKetNoi(out string thongBao)
        {
            try
            {
                using (SqlConnection conn = TaoVaMoKetNoi())
                {
                    thongBao = "Đã kết nối CSDL " + conn.Database;
                    return true;
                }
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi kết nối CSDL: " + ex.Message;
                return false;
            }
        }

        public NguoiDungDTO? LayAdminDangNhap(int maAdmin)
        {
            if (maAdmin <= 0)
            {
                return null;
            }

            string query = @"
                SELECT nd.MaNguoiDung,
                       nd.TenDangNhap,
                       nd.TenNguoiDung,
                       vt.TenVaiTro,
                       nd.TrangThai
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE vt.TenVaiTro = N'Admin'
                  AND nd.TrangThai = 'HoatDong'
                  AND nd.MaNguoiDung = @MaAdmin";

            using (SqlConnection conn = TaoVaMoKetNoi())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@MaAdmin", SqlDbType.Int).Value = maAdmin;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new NguoiDungDTO
                    {
                        MaNguoiDung = Convert.ToInt32(reader["MaNguoiDung"]),
                        TenDangNhap = reader["TenDangNhap"].ToString() ?? string.Empty,
                        TenNguoiDung = reader["TenNguoiDung"].ToString() ?? string.Empty,
                        TenVaiTro = reader["TenVaiTro"].ToString() ?? string.Empty,
                        TrangThai = reader["TrangThai"].ToString() ?? string.Empty
                    };
                }
            }
        }

        public DataTable LayDanhSachNguoiBaoCao()
        {
            string query = @"
                SELECT nd.MaNguoiDung,
                       (nd.TenDangNhap + N' - ' + nd.TenNguoiDung + N' (' + vt.TenVaiTro + N')') AS HienThi
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE nd.TrangThai = 'HoatDong'
                ORDER BY nd.MaNguoiDung ASC";

            DataTable dt = new DataTable();
            using (SqlConnection conn = TaoVaMoKetNoi())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }
            return dt;
        }

        public DataTable LayDanhSachDoiTuongTheoLoai(string loaiDoiTuong)
        {
            string query = loaiDoiTuong switch
            {
                "NguoiDung" => @"
                    SELECT nd.MaNguoiDung AS MaDoiTuong,
                           (nd.TenDangNhap + N' - ' + nd.TenNguoiDung + N' (' + vt.TenVaiTro + N')') AS HienThi,
                           nd.TrangThai AS TrangThaiHienTai
                    FROM NguoiDung nd
                    INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                    ORDER BY nd.MaNguoiDung ASC",

                "TacGia" => @"
                    SELECT tg.MaTacGia AS MaDoiTuong,
                           (tg.ButDanh + CASE WHEN nd.TenDangNhap IS NOT NULL
                                              THEN N' (TK: ' + nd.TenDangNhap + N')'
                                              ELSE N' (Chưa liên kết TK)' END) AS HienThi,
                           tg.TrangThai AS TrangThaiHienTai
                    FROM TacGia tg
                    LEFT JOIN NguoiDung nd ON tg.MaNguoiDung = nd.MaNguoiDung
                    ORDER BY tg.MaTacGia ASC",

                "Truyen" => @"
                    SELECT t.MaTruyen AS MaDoiTuong,
                           (t.TenTruyen + N' - Tác giả: ' + tg.ButDanh) AS HienThi,
                           (t.TrangThaiPhatHanh + N' / ' + t.TrangThaiDuyet) AS TrangThaiHienTai
                    FROM Truyen t
                    INNER JOIN TacGia tg ON t.MaTacGia = tg.MaTacGia
                    ORDER BY t.MaTruyen ASC",

                "Tap" => @"
                    SELECT tap.MaTap AS MaDoiTuong,
                           (t.TenTruyen + N' • Tập ' + CAST(tap.SoTap AS NVARCHAR(20))
                            + CASE WHEN NULLIF(LTRIM(RTRIM(tap.TieuDe)), N'') IS NOT NULL
                                   THEN N': ' + tap.TieuDe ELSE N'' END) AS HienThi,
                           tap.TrangThaiXuatBan AS TrangThaiHienTai
                    FROM Tap tap
                    INNER JOIN Truyen t ON tap.MaTruyen = t.MaTruyen
                    ORDER BY t.MaTruyen ASC, tap.SoTap ASC",

                "Chuong" => @"
                    SELECT c.MaChuong AS MaDoiTuong,
                           (t.TenTruyen
                            + CASE WHEN tap.MaTap IS NOT NULL
                                   THEN N' • Tập ' + CAST(tap.SoTap AS NVARCHAR(20)) ELSE N'' END
                            + N' • Chương ' + CAST(c.SoChuong AS NVARCHAR(20))
                            + CASE WHEN NULLIF(LTRIM(RTRIM(c.TieuDe)), N'') IS NOT NULL
                                   THEN N': ' + c.TieuDe ELSE N'' END) AS HienThi,
                           c.TrangThaiXuatBan AS TrangThaiHienTai
                    FROM Chuong c
                    INNER JOIN Truyen t ON c.MaTruyen = t.MaTruyen
                    LEFT JOIN Tap tap ON c.MaTap = tap.MaTap
                    ORDER BY t.MaTruyen ASC, c.SoChuong ASC",

                _ => string.Empty
            };

            DataTable dt = new DataTable();
            if (string.IsNullOrEmpty(query))
            {
                return dt;
            }

            using (SqlConnection conn = TaoVaMoKetNoi())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }
            return dt;
        }

        public DataTable LayDanhSachBaoCaoViPham(string loaiDoiTuong = "", string trangThai = "", string keyword = "")
        {
            string query = @"
                SELECT vp.MaBaoCao,
                       vp.LoaiDoiTuong,
                       CASE vp.LoaiDoiTuong
                           WHEN 'NguoiDung' THEN N'Người dùng'
                           WHEN 'TacGia' THEN N'Tác giả'
                           WHEN 'Truyen' THEN N'Truyện'
                           WHEN 'Tap' THEN N'Tập truyện'
                           WHEN 'Chuong' THEN N'Chương'
                           ELSE vp.LoaiDoiTuong
                       END AS LoaiDoiTuongHienThi,
                       COALESCE(vp.MaTaiKhoanBiBaoCao, vp.MaTacGia, vp.MaTruyen, vp.MaTap, vp.MaChuong) AS MaDoiTuong,
                       CASE vp.LoaiDoiTuong
                           WHEN 'NguoiDung' THEN ndTarget.TenDangNhap + N' - ' + ndTarget.TenNguoiDung
                           WHEN 'TacGia' THEN tgTarget.ButDanh
                           WHEN 'Truyen' THEN trTarget.TenTruyen
                           WHEN 'Tap' THEN N'Tập ' + CAST(tapTarget.SoTap AS NVARCHAR(20))
                                             + CASE WHEN NULLIF(LTRIM(RTRIM(tapTarget.TieuDe)), N'') IS NOT NULL
                                                    THEN N': ' + tapTarget.TieuDe ELSE N'' END
                           WHEN 'Chuong' THEN N'Chương ' + CAST(chTarget.SoChuong AS NVARCHAR(20))
                                             + CASE WHEN NULLIF(LTRIM(RTRIM(chTarget.TieuDe)), N'') IS NOT NULL
                                                    THEN N': ' + chTarget.TieuDe ELSE N'' END
                           ELSE N''
                       END AS TenDoiTuong,
                       CASE vp.LoaiDoiTuong
                           WHEN 'NguoiDung' THEN N'Vai trò: ' + vtTarget.TenVaiTro
                                                 + CASE WHEN tgLinked.MaTacGia IS NOT NULL
                                                        THEN N' • Tác giả: ' + tgLinked.ButDanh ELSE N'' END
                           WHEN 'TacGia' THEN CASE WHEN ndOfTacGia.TenDangNhap IS NOT NULL
                                                   THEN N'Tài khoản: ' + ndOfTacGia.TenDangNhap + N' (' + ndOfTacGia.TenNguoiDung + N')'
                                                   ELSE N'Chưa liên kết tài khoản người dùng' END
                           WHEN 'Truyen' THEN N'Tác giả: ' + tgOfTruyen.ButDanh + N' • Duyệt: ' + trTarget.TrangThaiDuyet
                           WHEN 'Tap' THEN N'Truyện: ' + trOfTap.TenTruyen
                           WHEN 'Chuong' THEN N'Truyện: ' + trOfChuong.TenTruyen
                                             + CASE WHEN tapOfChuong.MaTap IS NOT NULL
                                                    THEN N' • Tập ' + CAST(tapOfChuong.SoTap AS NVARCHAR(20))
                                                         + CASE WHEN NULLIF(LTRIM(RTRIM(tapOfChuong.TieuDe)), N'') IS NOT NULL
                                                                THEN N': ' + tapOfChuong.TieuDe ELSE N'' END
                                                    ELSE N'' END
                           ELSE N''
                       END AS ChiTietDoiTuong,
                       CASE vp.LoaiDoiTuong
                           WHEN 'NguoiDung' THEN ndTarget.TrangThai
                           WHEN 'TacGia' THEN tgTarget.TrangThai
                           WHEN 'Truyen' THEN trTarget.TrangThaiPhatHanh + N' (' + trTarget.TrangThaiDuyet + N')'
                           WHEN 'Tap' THEN tapTarget.TrangThaiXuatBan
                           WHEN 'Chuong' THEN chTarget.TrangThaiXuatBan
                           ELSE N''
                       END AS TrangThaiDoiTuong,
                       (ndBaoCao.TenDangNhap + N' (' + ndBaoCao.TenNguoiDung + N')') AS NguoiBaoCao,
                       vp.LiDo,
                       vp.TrangThai,
                       vp.NgayBaoCao,
                       (SELECT COUNT(1)
                        FROM ViPham vp2
                        WHERE vp2.LoaiDoiTuong = vp.LoaiDoiTuong
                          AND COALESCE(vp2.MaTaiKhoanBiBaoCao, vp2.MaTacGia, vp2.MaTruyen, vp2.MaTap, vp2.MaChuong)
                            = COALESCE(vp.MaTaiKhoanBiBaoCao, vp.MaTacGia, vp.MaTruyen, vp.MaTap, vp.MaChuong)) AS SoBaoCaoCungDoiTuong,
                       ISNULL(ndAdmin.TenDangNhap + N' - ' + ndAdmin.TenNguoiDung, N'') AS AdminXuLy,
                       vp.GhiChuXuLy,
                       vp.NgayXuLy
                FROM ViPham vp
                INNER JOIN NguoiDung ndBaoCao ON vp.MaNguoiBaoCao = ndBaoCao.MaNguoiDung
                LEFT JOIN NguoiDung ndTarget ON vp.MaTaiKhoanBiBaoCao = ndTarget.MaNguoiDung
                LEFT JOIN VaiTro vtTarget ON ndTarget.MaVaiTro = vtTarget.MaVaiTro
                LEFT JOIN TacGia tgLinked ON tgLinked.MaNguoiDung = ndTarget.MaNguoiDung
                LEFT JOIN TacGia tgTarget ON vp.MaTacGia = tgTarget.MaTacGia
                LEFT JOIN NguoiDung ndOfTacGia ON tgTarget.MaNguoiDung = ndOfTacGia.MaNguoiDung
                LEFT JOIN Truyen trTarget ON vp.MaTruyen = trTarget.MaTruyen
                LEFT JOIN TacGia tgOfTruyen ON trTarget.MaTacGia = tgOfTruyen.MaTacGia
                LEFT JOIN Tap tapTarget ON vp.MaTap = tapTarget.MaTap
                LEFT JOIN Truyen trOfTap ON tapTarget.MaTruyen = trOfTap.MaTruyen
                LEFT JOIN Chuong chTarget ON vp.MaChuong = chTarget.MaChuong
                LEFT JOIN Truyen trOfChuong ON chTarget.MaTruyen = trOfChuong.MaTruyen
                LEFT JOIN Tap tapOfChuong ON chTarget.MaTap = tapOfChuong.MaTap
                LEFT JOIN NguoiDung ndAdmin ON vp.MaAdminXuLy = ndAdmin.MaNguoiDung
                WHERE vp.LoaiDoiTuong IN ('NguoiDung', 'TacGia', 'Truyen', 'Tap', 'Chuong')
                  AND (@LoaiDoiTuong = '' OR vp.LoaiDoiTuong = @LoaiDoiTuong)
                  AND (@TrangThai = '' OR vp.TrangThai = @TrangThai)
                  AND (@Keyword = N''
                       OR vp.LiDo LIKE @SearchPattern
                       OR ISNULL(vp.GhiChuXuLy, N'') LIKE @SearchPattern
                       OR ndBaoCao.TenDangNhap LIKE @SearchPattern
                       OR ndBaoCao.TenNguoiDung LIKE @SearchPattern
                       OR ISNULL(ndTarget.TenDangNhap, N'') LIKE @SearchPattern
                       OR ISNULL(ndTarget.TenNguoiDung, N'') LIKE @SearchPattern
                       OR ISNULL(tgTarget.ButDanh, N'') LIKE @SearchPattern
                       OR ISNULL(trTarget.TenTruyen, N'') LIKE @SearchPattern
                       OR ISNULL(trOfTap.TenTruyen, N'') LIKE @SearchPattern
                       OR ISNULL(trOfChuong.TenTruyen, N'') LIKE @SearchPattern
                       OR ISNULL(tapTarget.TieuDe, N'') LIKE @SearchPattern
                       OR ISNULL(chTarget.TieuDe, N'') LIKE @SearchPattern
                       OR CAST(vp.MaBaoCao AS NVARCHAR(20)) = @Keyword)
                ORDER BY
                    CASE vp.TrangThai
                        WHEN 'ChoXuLy' THEN 0
                        WHEN 'DangXuLy' THEN 1
                        WHEN 'DaXuLy' THEN 2
                        ELSE 3
                    END,
                    vp.NgayBaoCao DESC,
                    vp.MaBaoCao DESC";

            string kw = (keyword ?? string.Empty).Trim();

            DataTable dt = new DataTable();
            using (SqlConnection conn = TaoVaMoKetNoi())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@LoaiDoiTuong", SqlDbType.VarChar, 20).Value = (loaiDoiTuong ?? string.Empty).Trim();
                cmd.Parameters.Add("@TrangThai", SqlDbType.VarChar, 20).Value = (trangThai ?? string.Empty).Trim();
                cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Value = kw;
                cmd.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 102).Value = "%" + kw + "%";

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public bool TiepNhanBaoCaoMoi(BaoCaoViPhamDTO dto, out int maBaoCaoMoi, out string thongBao)
        {
            maBaoCaoMoi = 0;

            using (SqlConnection conn = TaoVaMoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    // Kiểm tra người báo cáo hợp lệ và đang hoạt động
                    string sqlReporter = "SELECT TrangThai FROM NguoiDung WHERE MaNguoiDung = @MaND";
                    using (SqlCommand cmdRep = new SqlCommand(sqlReporter, conn, tran))
                    {
                        cmdRep.Parameters.Add("@MaND", SqlDbType.Int).Value = dto.MaNguoiBaoCao;
                        object? repStatus = cmdRep.ExecuteScalar();
                        if (repStatus == null || repStatus == DBNull.Value)
                        {
                            thongBao = "Không tìm thấy người báo cáo trong hệ thống!";
                            tran.Rollback();
                            return false;
                        }
                        if (!string.Equals(repStatus.ToString(), "HoatDong", StringComparison.OrdinalIgnoreCase))
                        {
                            thongBao = "Tài khoản người báo cáo đang bị khóa, không thể gửi báo cáo!";
                            tran.Rollback();
                            return false;
                        }
                    }

                    // Kiểm tra đối tượng tồn tại & không tự báo cáo chính mình
                    if (!KiemTraDoiTuongHopLeKhiTiepNhan(conn, tran, dto, out thongBao))
                    {
                        tran.Rollback();
                        return false;
                    }

                    // Tránh gửi trùng báo cáo đang chờ / đang xử lý từ cùng người báo cáo trên cùng đối tượng
                    string sqlCheckDup = @"
                        SELECT COUNT(1)
                        FROM ViPham
                        WHERE MaNguoiBaoCao = @MaNguoiBaoCao
                          AND LoaiDoiTuong = @LoaiDoiTuong
                          AND TrangThai IN ('ChoXuLy', 'DangXuLy')
                          AND ((@LoaiDoiTuong = 'NguoiDung' AND MaTaiKhoanBiBaoCao = @MaDoiTuong)
                            OR (@LoaiDoiTuong = 'TacGia' AND MaTacGia = @MaDoiTuong)
                            OR (@LoaiDoiTuong = 'Truyen' AND MaTruyen = @MaDoiTuong)
                            OR (@LoaiDoiTuong = 'Tap' AND MaTap = @MaDoiTuong)
                            OR (@LoaiDoiTuong = 'Chuong' AND MaChuong = @MaDoiTuong))";

                    using (SqlCommand cmdDup = new SqlCommand(sqlCheckDup, conn, tran))
                    {
                        cmdDup.Parameters.Add("@MaNguoiBaoCao", SqlDbType.Int).Value = dto.MaNguoiBaoCao;
                        cmdDup.Parameters.Add("@LoaiDoiTuong", SqlDbType.VarChar, 20).Value = dto.LoaiDoiTuong;
                        cmdDup.Parameters.Add("@MaDoiTuong", SqlDbType.Int).Value = dto.MaDoiTuong;
                        if (Convert.ToInt32(cmdDup.ExecuteScalar()) > 0)
                        {
                            thongBao = "Người báo cáo này đã gửi báo cáo đang chờ xử lý cho đối tượng này!";
                            tran.Rollback();
                            return false;
                        }
                    }

                    string sqlInsert = @"
                        INSERT INTO ViPham
                            (MaNguoiBaoCao, LoaiDoiTuong, MaTruyen, MaTap, MaChuong, MaTaiKhoanBiBaoCao, MaTacGia, MaBinhLuan, LiDo, TrangThai)
                        VALUES
                            (@MaNguoiBaoCao, @LoaiDoiTuong, @MaTruyen, @MaTap, @MaChuong, @MaTaiKhoanBiBaoCao, @MaTacGia, NULL, @LiDo, 'ChoXuLy');
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    using (SqlCommand cmdIns = new SqlCommand(sqlInsert, conn, tran))
                    {
                        cmdIns.Parameters.Add("@MaNguoiBaoCao", SqlDbType.Int).Value = dto.MaNguoiBaoCao;
                        cmdIns.Parameters.Add("@LoaiDoiTuong", SqlDbType.VarChar, 20).Value = dto.LoaiDoiTuong;
                        cmdIns.Parameters.Add("@MaTruyen", SqlDbType.Int).Value = dto.LoaiDoiTuong == "Truyen" ? dto.MaDoiTuong : DBNull.Value;
                        cmdIns.Parameters.Add("@MaTap", SqlDbType.Int).Value = dto.LoaiDoiTuong == "Tap" ? dto.MaDoiTuong : DBNull.Value;
                        cmdIns.Parameters.Add("@MaChuong", SqlDbType.Int).Value = dto.LoaiDoiTuong == "Chuong" ? dto.MaDoiTuong : DBNull.Value;
                        cmdIns.Parameters.Add("@MaTaiKhoanBiBaoCao", SqlDbType.Int).Value = dto.LoaiDoiTuong == "NguoiDung" ? dto.MaDoiTuong : DBNull.Value;
                        cmdIns.Parameters.Add("@MaTacGia", SqlDbType.Int).Value = dto.LoaiDoiTuong == "TacGia" ? dto.MaDoiTuong : DBNull.Value;
                        cmdIns.Parameters.Add("@LiDo", SqlDbType.NVarChar, 1000).Value = dto.LiDo.Trim();

                        maBaoCaoMoi = Convert.ToInt32(cmdIns.ExecuteScalar());
                    }

                    tran.Commit();
                    thongBao = $"Đã tiếp nhận báo cáo vi phạm #{maBaoCaoMoi} (trạng thái ChoXuLy)!";
                    return true;
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
                }
            }
        }

        private static bool KiemTraDoiTuongHopLeKhiTiepNhan(SqlConnection conn, SqlTransaction tran, BaoCaoViPhamDTO dto, out string thongBao)
        {
            if (dto.LoaiDoiTuong == "NguoiDung")
            {
                if (dto.MaDoiTuong == dto.MaNguoiBaoCao)
                {
                    thongBao = "Không thể tự báo cáo tài khoản của chính mình!";
                    return false;
                }

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM NguoiDung WHERE MaNguoiDung = @Id", conn, tran))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = dto.MaDoiTuong;
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        thongBao = "Không tìm thấy người dùng bị báo cáo!";
                        return false;
                    }
                }
                thongBao = string.Empty;
                return true;
            }

            if (dto.LoaiDoiTuong == "TacGia")
            {
                using (SqlCommand cmd = new SqlCommand("SELECT MaNguoiDung FROM TacGia WHERE MaTacGia = @Id", conn, tran))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = dto.MaDoiTuong;
                    object? linkedUser = cmd.ExecuteScalar();
                    if (linkedUser == null)
                    {
                        thongBao = "Không tìm thấy tác giả bị báo cáo!";
                        return false;
                    }
                    if (linkedUser != DBNull.Value && Convert.ToInt32(linkedUser) == dto.MaNguoiBaoCao)
                    {
                        thongBao = "Không thể tự báo cáo hồ sơ tác giả của chính mình!";
                        return false;
                    }
                }
                thongBao = string.Empty;
                return true;
            }

            string sqlExists = dto.LoaiDoiTuong switch
            {
                "Truyen" => "SELECT COUNT(1) FROM Truyen WHERE MaTruyen = @Id",
                "Tap" => "SELECT COUNT(1) FROM Tap WHERE MaTap = @Id",
                "Chuong" => "SELECT COUNT(1) FROM Chuong WHERE MaChuong = @Id",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(sqlExists))
            {
                thongBao = "Loại đối tượng báo cáo không hợp lệ!";
                return false;
            }

            using (SqlCommand cmd = new SqlCommand(sqlExists, conn, tran))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = dto.MaDoiTuong;
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                {
                    thongBao = "Không tìm thấy đối tượng bị báo cáo trong CSDL!";
                    return false;
                }
            }

            thongBao = string.Empty;
            return true;
        }

        public bool XuLyBaoCaoViPham(BaoCaoViPhamDTO dto, out string thongBao)
        {
            using (SqlConnection conn = TaoVaMoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    string sqlCheck = @"
                        SELECT LoaiDoiTuong,
                               TrangThai,
                               COALESCE(MaTaiKhoanBiBaoCao, MaTacGia, MaTruyen, MaTap, MaChuong) AS MaDoiTuong
                        FROM ViPham WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaBaoCao = @MaBaoCao
                          AND LoaiDoiTuong IN ('NguoiDung', 'TacGia', 'Truyen', 'Tap', 'Chuong')";

                    string loaiDoiTuong;
                    string trangThaiHienTai;
                    int maDoiTuong;

                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, tran))
                    {
                        cmdCheck.Parameters.Add("@MaBaoCao", SqlDbType.Int).Value = dto.MaBaoCao;
                        using (SqlDataReader reader = cmdCheck.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                thongBao = "Không tìm thấy báo cáo vi phạm cần xử lý!";
                                tran.Rollback();
                                return false;
                            }

                            loaiDoiTuong = reader["LoaiDoiTuong"].ToString() ?? string.Empty;
                            trangThaiHienTai = reader["TrangThai"].ToString() ?? string.Empty;
                            maDoiTuong = reader["MaDoiTuong"] == DBNull.Value ? 0 : Convert.ToInt32(reader["MaDoiTuong"]);
                        }
                    }

                    if (dto.TrangThai == "DangXuLy")
                    {
                        if (trangThaiHienTai != "ChoXuLy")
                        {
                            thongBao = "Chỉ báo cáo đang ở trạng thái ChoXuLy mới có thể tiếp nhận xử lý!";
                            tran.Rollback();
                            return false;
                        }

                        string ghiChuDangXL = string.IsNullOrWhiteSpace(dto.GhiChuXuLy)
                            ? "Admin đã tiếp nhận và đang kiểm tra báo cáo vi phạm."
                            : dto.GhiChuXuLy.Trim();

                        string sqlNhan = @"
                            UPDATE ViPham
                            SET TrangThai = 'DangXuLy',
                                MaAdminXuLy = @MaAdminXuLy,
                                GhiChuXuLy = @GhiChuXuLy
                            WHERE MaBaoCao = @MaBaoCao";

                        using (SqlCommand cmd = new SqlCommand(sqlNhan, conn, tran))
                        {
                            cmd.Parameters.Add("@MaAdminXuLy", SqlDbType.Int).Value = dto.MaAdminXuLy;
                            cmd.Parameters.Add("@GhiChuXuLy", SqlDbType.NVarChar, 1000).Value = ghiChuDangXL;
                            cmd.Parameters.Add("@MaBaoCao", SqlDbType.Int).Value = dto.MaBaoCao;
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        thongBao = $"Đã tiếp nhận xử lý báo cáo #{dto.MaBaoCao} (DangXuLy)!";
                        return true;
                    }

                    if (trangThaiHienTai == "DaXuLy" || trangThaiHienTai == "TuChoi")
                    {
                        thongBao = $"Báo cáo này đã ở trạng thái {trangThaiHienTai}, không thể xử lý lại!";
                        tran.Rollback();
                        return false;
                    }

                    if (dto.TrangThai == "TuChoi")
                    {
                        string sqlTuChoi = @"
                            UPDATE ViPham
                            SET TrangThai = 'TuChoi',
                                MaAdminXuLy = @MaAdminXuLy,
                                GhiChuXuLy = @GhiChuXuLy,
                                NgayXuLy = GETDATE()
                            WHERE MaBaoCao = @MaBaoCao";

                        using (SqlCommand cmd = new SqlCommand(sqlTuChoi, conn, tran))
                        {
                            cmd.Parameters.Add("@MaAdminXuLy", SqlDbType.Int).Value = dto.MaAdminXuLy;
                            cmd.Parameters.Add("@GhiChuXuLy", SqlDbType.NVarChar, 1000).Value = dto.GhiChuXuLy.Trim();
                            cmd.Parameters.Add("@MaBaoCao", SqlDbType.Int).Value = dto.MaBaoCao;
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                        thongBao = $"Đã từ chối báo cáo #{dto.MaBaoCao}!";
                        return true;
                    }

                    // Hoàn tất xử lý (DaXuLy) kèm biện pháp tùy chọn trên đối tượng vi phạm
                    string moTaBienPhap = string.Empty;
                    if (dto.ApDungBienPhap)
                    {
                        if (!ApDungBienPhapLenDoiTuong(conn, tran, loaiDoiTuong, maDoiTuong, dto.MaAdminXuLy, dto.BienPhap, out moTaBienPhap, out string loiBienPhap))
                        {
                            thongBao = loiBienPhap;
                            tran.Rollback();
                            return false;
                        }
                    }

                    string ghiChuHoanTat = string.IsNullOrWhiteSpace(dto.GhiChuXuLy)
                        ? (string.IsNullOrEmpty(moTaBienPhap)
                            ? "Đã kiểm tra và hoàn tất xử lý báo cáo vi phạm."
                            : moTaBienPhap)
                        : dto.GhiChuXuLy.Trim();

                    string sqlHoanTat = @"
                        UPDATE ViPham
                        SET TrangThai = 'DaXuLy',
                            MaAdminXuLy = @MaAdminXuLy,
                            GhiChuXuLy = @GhiChuXuLy,
                            NgayXuLy = GETDATE()
                        WHERE MaBaoCao = @MaBaoCao";

                    using (SqlCommand cmdVP = new SqlCommand(sqlHoanTat, conn, tran))
                    {
                        cmdVP.Parameters.Add("@MaAdminXuLy", SqlDbType.Int).Value = dto.MaAdminXuLy;
                        cmdVP.Parameters.Add("@GhiChuXuLy", SqlDbType.NVarChar, 1000).Value = ghiChuHoanTat;
                        cmdVP.Parameters.Add("@MaBaoCao", SqlDbType.Int).Value = dto.MaBaoCao;
                        cmdVP.ExecuteNonQuery();
                    }

                    tran.Commit();
                    thongBao = string.IsNullOrEmpty(moTaBienPhap)
                        ? $"Đã hoàn tất xử lý báo cáo #{dto.MaBaoCao}!"
                        : $"Đã hoàn tất xử lý báo cáo #{dto.MaBaoCao} ({moTaBienPhap})!";
                    return true;
                }
                catch
                {
                    try { tran.Rollback(); } catch { }
                    throw;
                }
            }
        }

        private static bool ApDungBienPhapLenDoiTuong(
            SqlConnection conn,
            SqlTransaction tran,
            string loaiDoiTuong,
            int maDoiTuong,
            int maAdminXuLy,
            string bienPhap,
            out string moTaBienPhap,
            out string loi)
        {
            moTaBienPhap = string.Empty;
            loi = string.Empty;

            switch (loaiDoiTuong)
            {
                case "NguoiDung":
                    if (bienPhap != "KhoaTaiKhoan")
                    {
                        loi = "Vui lòng chọn biện pháp xử lý hợp lệ cho Người dùng!";
                        return false;
                    }
                    if (!KiemTraCoTheKhoaNguoiDung(conn, tran, maDoiTuong, maAdminXuLy, out loi))
                    {
                        return false;
                    }
                    ExecUpdate(conn, tran, "UPDATE NguoiDung SET TrangThai = 'BiKhoa' WHERE MaNguoiDung = @Id", maDoiTuong);
                    moTaBienPhap = "Đã khóa tài khoản người dùng (BiKhoa).";
                    return true;

                case "TacGia":
                    if (bienPhap == "TamNgungTacGia")
                    {
                        ExecUpdate(conn, tran, "UPDATE TacGia SET TrangThai = 'TamNgung' WHERE MaTacGia = @Id", maDoiTuong);
                        moTaBienPhap = "Đã chuyển tác giả sang Tạm ngưng (TamNgung).";
                        return true;
                    }
                    if (bienPhap == "KhoaTacGia")
                    {
                        ExecUpdate(conn, tran, "UPDATE TacGia SET TrangThai = 'BiKhoa' WHERE MaTacGia = @Id", maDoiTuong);
                        moTaBienPhap = "Đã khóa hồ sơ tác giả (BiKhoa).";
                        return true;
                    }
                    if (bienPhap == "KhoaTacGiaVaTaiKhoan")
                    {
                        int? linkedUserId = null;
                        using (SqlCommand cmd = new SqlCommand("SELECT MaNguoiDung FROM TacGia WHERE MaTacGia = @Id", conn, tran))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = maDoiTuong;
                            object? res = cmd.ExecuteScalar();
                            if (res != null && res != DBNull.Value)
                            {
                                linkedUserId = Convert.ToInt32(res);
                            }
                        }

                        if (linkedUserId.HasValue && !KiemTraCoTheKhoaNguoiDung(conn, tran, linkedUserId.Value, maAdminXuLy, out loi))
                        {
                            return false;
                        }

                        ExecUpdate(conn, tran, "UPDATE TacGia SET TrangThai = 'BiKhoa' WHERE MaTacGia = @Id", maDoiTuong);
                        if (linkedUserId.HasValue)
                        {
                            ExecUpdate(conn, tran, "UPDATE NguoiDung SET TrangThai = 'BiKhoa' WHERE MaNguoiDung = @Id", linkedUserId.Value);
                            moTaBienPhap = "Đã khóa hồ sơ tác giả và tài khoản người dùng liên kết.";
                        }
                        else
                        {
                            moTaBienPhap = "Đã khóa hồ sơ tác giả (tác giả này chưa liên kết tài khoản người dùng).";
                        }
                        return true;
                    }
                    loi = "Vui lòng chọn biện pháp xử lý hợp lệ cho Tác giả!";
                    return false;

                case "Truyen":
                    if (bienPhap == "TamNgungTruyen")
                    {
                        ExecUpdate(conn, tran, "UPDATE Truyen SET TrangThaiPhatHanh = 'TamNgung', CapNhatGanNhat = GETDATE() WHERE MaTruyen = @Id", maDoiTuong);
                        moTaBienPhap = "Đã tạm ngưng phát hành truyện (TamNgung).";
                        return true;
                    }
                    if (bienPhap == "YeuCauChinhSuaTruyen")
                    {
                        ExecUpdate(conn, tran, "UPDATE Truyen SET TrangThaiDuyet = 'YeuCauChinhSua', CapNhatGanNhat = GETDATE() WHERE MaTruyen = @Id", maDoiTuong);
                        moTaBienPhap = "Đã chuyển truyện sang Yêu cầu chỉnh sửa (YeuCauChinhSua).";
                        return true;
                    }
                    if (bienPhap == "TuChoiTruyen")
                    {
                        ExecUpdate(conn, tran, "UPDATE Truyen SET TrangThaiDuyet = 'TuChoi', TrangThaiPhatHanh = 'TamNgung', CapNhatGanNhat = GETDATE() WHERE MaTruyen = @Id", maDoiTuong);
                        moTaBienPhap = "Đã từ chối duyệt và tạm ngưng truyện (TuChoi).";
                        return true;
                    }
                    loi = "Vui lòng chọn biện pháp xử lý hợp lệ cho Truyện!";
                    return false;

                case "Tap":
                    if (bienPhap == "AnTap")
                    {
                        ExecUpdate(conn, tran, "UPDATE Tap SET TrangThaiXuatBan = 'An', NgayCapNhat = GETDATE() WHERE MaTap = @Id", maDoiTuong);
                        moTaBienPhap = "Đã ẩn tập truyện (An).";
                        return true;
                    }
                    if (bienPhap == "BanNhapTap")
                    {
                        ExecUpdate(conn, tran, "UPDATE Tap SET TrangThaiXuatBan = 'BanNhap', NgayCapNhat = GETDATE() WHERE MaTap = @Id", maDoiTuong);
                        moTaBienPhap = "Đã chuyển tập truyện về Bản nháp (BanNhap).";
                        return true;
                    }
                    loi = "Vui lòng chọn biện pháp xử lý hợp lệ cho Tập truyện!";
                    return false;

                case "Chuong":
                    if (bienPhap == "AnChuong")
                    {
                        ExecUpdate(conn, tran, "UPDATE Chuong SET TrangThaiXuatBan = 'An', NgayCapNhat = GETDATE() WHERE MaChuong = @Id", maDoiTuong);
                        moTaBienPhap = "Đã ẩn chương truyện (An).";
                        return true;
                    }
                    if (bienPhap == "BanNhapChuong")
                    {
                        ExecUpdate(conn, tran, "UPDATE Chuong SET TrangThaiXuatBan = 'BanNhap', NgayCapNhat = GETDATE() WHERE MaChuong = @Id", maDoiTuong);
                        moTaBienPhap = "Đã chuyển chương truyện về Bản nháp (BanNhap).";
                        return true;
                    }
                    loi = "Vui lòng chọn biện pháp xử lý hợp lệ cho Chương truyện!";
                    return false;

                default:
                    loi = "Loại đối tượng không được hỗ trợ!";
                    return false;
            }
        }

        private static bool KiemTraCoTheKhoaNguoiDung(SqlConnection conn, SqlTransaction tran, int maNguoiDung, int maAdminXuLy, out string loi)
        {
            if (maNguoiDung == maAdminXuLy)
            {
                loi = "Không thể tự khóa tài khoản Admin đang thực hiện xử lý!";
                return false;
            }

            string sql = @"
                SELECT vt.TenVaiTro
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE nd.MaNguoiDung = @Id";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = maNguoiDung;
                object? roleObj = cmd.ExecuteScalar();
                if (roleObj == null || roleObj == DBNull.Value)
                {
                    loi = "Không tìm thấy tài khoản người dùng cần khóa!";
                    return false;
                }
                if (string.Equals(roleObj.ToString(), "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    loi = "Không thể khóa tài khoản Admin từ chức năng xử lý vi phạm!";
                    return false;
                }
            }

            loi = string.Empty;
            return true;
        }

        private static void ExecUpdate(SqlConnection conn, SqlTransaction tran, string sql, int id)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.ExecuteNonQuery();
            }
        }
    }
}

