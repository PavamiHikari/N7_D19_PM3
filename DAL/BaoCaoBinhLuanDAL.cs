using System;
using System.Data;
using Microsoft.Data.SqlClient;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.DAL
{
    public class BaoCaoBinhLuanDAL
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

        public DataTable LayDanhSachBaoCaoBinhLuan(string trangThaiBaoCao = "", string keyword = "")
        {
            string query = @"
                SELECT vp.MaBaoCao,
                       vp.MaBinhLuan,
                       bl.MaNguoiDung AS MaNguoiBinhLuan,
                       ndTacGia.TenDangNhap AS TenDangNhapNguoiBinhLuan,
                       ndTacGia.TenNguoiDung AS TenNguoiBinhLuan,
                       vtTacGia.TenVaiTro AS VaiTroNguoiBinhLuan,
                       ndTacGia.TrangThai AS TrangThaiTaiKhoan,
                       t.TenTruyen,
                       CASE
                           WHEN bl.MaChuong IS NULL THEN N'Trang truyện'
                           ELSE N'Chương ' + CAST(c.SoChuong AS NVARCHAR(20)) + ISNULL(N': ' + c.TieuDe, N'')
                       END AS ViTriBinhLuan,
                       bl.NoiDung AS NoiDungBinhLuan,
                       bl.TrangThai AS TrangThaiBinhLuan,
                       bl.NgayTao AS NgayBinhLuan,
                       (ndBaoCao.TenDangNhap + N' (' + ndBaoCao.TenNguoiDung + N')') AS NguoiBaoCao,
                       vp.LiDo,
                       vp.TrangThai AS TrangThaiBaoCao,
                       vp.NgayBaoCao,
                       (SELECT COUNT(1)
                        FROM ViPham vp2
                        WHERE vp2.LoaiDoiTuong = 'BinhLuan'
                          AND vp2.MaBinhLuan = vp.MaBinhLuan) AS SoLanBiBaoCao,
                       ISNULL(ndAdmin.TenDangNhap + N' - ' + ndAdmin.TenNguoiDung, N'') AS AdminXuLy,
                       vp.GhiChuXuLy,
                       vp.NgayXuLy
                FROM ViPham vp
                INNER JOIN BinhLuan bl ON vp.MaBinhLuan = bl.MaBinhLuan
                INNER JOIN NguoiDung ndTacGia ON bl.MaNguoiDung = ndTacGia.MaNguoiDung
                INNER JOIN VaiTro vtTacGia ON ndTacGia.MaVaiTro = vtTacGia.MaVaiTro
                INNER JOIN NguoiDung ndBaoCao ON vp.MaNguoiBaoCao = ndBaoCao.MaNguoiDung
                INNER JOIN Truyen t ON bl.MaTruyen = t.MaTruyen
                LEFT JOIN Chuong c ON bl.MaChuong = c.MaChuong
                LEFT JOIN NguoiDung ndAdmin ON vp.MaAdminXuLy = ndAdmin.MaNguoiDung
                WHERE vp.LoaiDoiTuong = 'BinhLuan'
                  AND (@TrangThaiBaoCao = '' OR vp.TrangThai = @TrangThaiBaoCao)
                  AND (@Keyword = N''
                       OR bl.NoiDung LIKE @SearchPattern
                       OR vp.LiDo LIKE @SearchPattern
                       OR ndTacGia.TenDangNhap LIKE @SearchPattern
                       OR ndTacGia.TenNguoiDung LIKE @SearchPattern
                       OR ndBaoCao.TenDangNhap LIKE @SearchPattern
                       OR ndBaoCao.TenNguoiDung LIKE @SearchPattern
                       OR t.TenTruyen LIKE @SearchPattern
                       OR CAST(vp.MaBaoCao AS NVARCHAR(20)) = @Keyword
                       OR CAST(vp.MaBinhLuan AS NVARCHAR(20)) = @Keyword)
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
            string statusFilter = (trangThaiBaoCao ?? string.Empty).Trim();

            DataTable dt = new DataTable();
            using (SqlConnection conn = TaoVaMoKetNoi())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@TrangThaiBaoCao", SqlDbType.VarChar, 20).Value = statusFilter;
                cmd.Parameters.Add("@Keyword", SqlDbType.NVarChar, 100).Value = kw;
                cmd.Parameters.Add("@SearchPattern", SqlDbType.NVarChar, 102).Value = "%" + kw + "%";

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public bool ThucHienXuLyBaoCao(BaoCaoBinhLuanDTO dto, out string thongBao)
        {
            using (SqlConnection conn = TaoVaMoKetNoi())
            using (SqlTransaction tran = conn.BeginTransaction())
            {
                try
                {
                    //lấy lại danh sách
                    string sqlCheck = @"
                        SELECT vp.MaBinhLuan,
                               bl.MaNguoiDung,
                               bl.TrangThai AS TrangThaiBinhLuan,
                               nd.TrangThai AS TrangThaiTaiKhoan,
                               vt.TenVaiTro AS VaiTroNguoiBinhLuan
                        FROM ViPham vp
                        INNER JOIN BinhLuan bl ON vp.MaBinhLuan = bl.MaBinhLuan
                        INNER JOIN NguoiDung nd ON bl.MaNguoiDung = nd.MaNguoiDung
                        INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                        WHERE vp.MaBaoCao = @MaBaoCao
                          AND vp.LoaiDoiTuong = 'BinhLuan'";

                    int maBinhLuan;
                    int maNguoiBinhLuan;
                    string trangThaiBinhLuan;
                    string trangThaiTaiKhoan;
                    string vaiTroNguoiBinhLuan;

                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn, tran))
                    {
                        cmdCheck.Parameters.Add("@MaBaoCao", SqlDbType.Int).Value = dto.MaBaoCao;
                        using (SqlDataReader reader = cmdCheck.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                thongBao = "Không tìm thấy báo cáo bình luận cần xử lý!";
                                tran.Rollback();
                                return false;
                            }

                            maBinhLuan = Convert.ToInt32(reader["MaBinhLuan"]);
                            maNguoiBinhLuan = Convert.ToInt32(reader["MaNguoiDung"]);
                            trangThaiBinhLuan = reader["TrangThaiBinhLuan"].ToString() ?? string.Empty;
                            trangThaiTaiKhoan = reader["TrangThaiTaiKhoan"].ToString() ?? string.Empty;
                            vaiTroNguoiBinhLuan = reader["VaiTroNguoiBinhLuan"].ToString() ?? string.Empty;
                        }
                    }

                    if (dto.HanhDong == "TuChoiBaoCao")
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
                        thongBao = "Đã từ chối báo cáo bình luận!";
                        return true;
                    }

                    if (dto.HanhDong == "XoaBinhLuan")
                    {
                        if (trangThaiBinhLuan == "DaXoa" && (!dto.KhoaTaiKhoan || trangThaiTaiKhoan == "BiKhoa"))
                        {
                            thongBao = "Bình luận này đã ở trạng thái Đã xóa!";
                            tran.Rollback();
                            return false;
                        }
                    }
                    else if (dto.HanhDong == "AnBinhLuan")
                    {
                        if (trangThaiBinhLuan == "DaXoa")
                        {
                            thongBao = "Bình luận này đã bị xóa, không thể chuyển sang trạng thái Ẩn!";
                            tran.Rollback();
                            return false;
                        }
                        if (trangThaiBinhLuan == "An" && (!dto.KhoaTaiKhoan || trangThaiTaiKhoan == "BiKhoa"))
                        {
                            thongBao = "Bình luận này đã ở trạng thái Ẩn!";
                            tran.Rollback();
                            return false;
                        }
                    }

                    if (dto.KhoaTaiKhoan)
                    {
                        if (maNguoiBinhLuan == dto.MaAdminXuLy)
                        {
                            thongBao = "Không thể tự khóa tài khoản Admin đang thực hiện xử lý!";
                            tran.Rollback();
                            return false;
                        }
                        if (string.Equals(vaiTroNguoiBinhLuan, "Admin", StringComparison.OrdinalIgnoreCase))
                        {
                            thongBao = "Không thể khóa tài khoản Admin!";
                            tran.Rollback();
                            return false;
                        }
                    }

                    string trangThaiBinhLuanMoi = dto.HanhDong == "XoaBinhLuan" ? "DaXoa" : "An";

                    if (trangThaiBinhLuan != trangThaiBinhLuanMoi)
                    {
                        string sqlCapNhatBL = @"
                            UPDATE BinhLuan
                            SET TrangThai = @TrangThaiMoi
                            WHERE MaBinhLuan = @MaBinhLuan";

                        using (SqlCommand cmdBL = new SqlCommand(sqlCapNhatBL, conn, tran))
                        {
                            cmdBL.Parameters.Add("@TrangThaiMoi", SqlDbType.NVarChar, 20).Value = trangThaiBinhLuanMoi;
                            cmdBL.Parameters.Add("@MaBinhLuan", SqlDbType.Int).Value = maBinhLuan;
                            cmdBL.ExecuteNonQuery();
                        }
                    }

                    bool daKhoaMoi = false;
                    if (dto.KhoaTaiKhoan && trangThaiTaiKhoan != "BiKhoa")
                    {
                        string sqlKhoaTK = @"
                            UPDATE NguoiDung
                            SET TrangThai = 'BiKhoa'
                            WHERE MaNguoiDung = @MaNguoiDung";

                        using (SqlCommand cmdTK = new SqlCommand(sqlKhoaTK, conn, tran))
                        {
                            cmdTK.Parameters.Add("@MaNguoiDung", SqlDbType.Int).Value = maNguoiBinhLuan;
                            cmdTK.ExecuteNonQuery();
                            daKhoaMoi = true;
                        }
                    }

                    string ghiChu = string.IsNullOrWhiteSpace(dto.GhiChuXuLy)
                        ? TaoGhiChuMacDinh(dto.HanhDong, dto.KhoaTaiKhoan)
                        : dto.GhiChuXuLy.Trim();

                    string sqlCapNhatBaoCao = @"
                        UPDATE ViPham
                        SET TrangThai = 'DaXuLy',
                            MaAdminXuLy = @MaAdminXuLy,
                            GhiChuXuLy = @GhiChuXuLy,
                            NgayXuLy = GETDATE()
                        WHERE MaBaoCao = @MaBaoCao";

                    using (SqlCommand cmdVP = new SqlCommand(sqlCapNhatBaoCao, conn, tran))
                    {
                        cmdVP.Parameters.Add("@MaAdminXuLy", SqlDbType.Int).Value = dto.MaAdminXuLy;
                        cmdVP.Parameters.Add("@GhiChuXuLy", SqlDbType.NVarChar, 1000).Value = ghiChu;
                        cmdVP.Parameters.Add("@MaBaoCao", SqlDbType.Int).Value = dto.MaBaoCao;
                        cmdVP.ExecuteNonQuery();
                    }

                    // xóa bình luận là xóa báo cáo
                    if (dto.HanhDong == "XoaBinhLuan")
                    {
                        string sqlDongBaoCaoLienQuan = @"
                            UPDATE ViPham
                            SET TrangThai = 'DaXuLy',
                                MaAdminXuLy = @MaAdminXuLy,
                                GhiChuXuLy = ISNULL(GhiChuXuLy, @GhiChuLienQuan),
                                NgayXuLy = GETDATE()
                            WHERE LoaiDoiTuong = 'BinhLuan'
                              AND MaBinhLuan = @MaBinhLuan
                              AND MaBaoCao <> @MaBaoCao
                              AND TrangThai IN ('ChoXuLy', 'DangXuLy')";

                        using (SqlCommand cmdRelated = new SqlCommand(sqlDongBaoCaoLienQuan, conn, tran))
                        {
                            cmdRelated.Parameters.Add("@MaAdminXuLy", SqlDbType.Int).Value = dto.MaAdminXuLy;
                            cmdRelated.Parameters.Add("@GhiChuLienQuan", SqlDbType.NVarChar, 1000).Value =
                                $"Bình luận đã bị xóa khi xử lý báo cáo #{dto.MaBaoCao}.";
                            cmdRelated.Parameters.Add("@MaBinhLuan", SqlDbType.Int).Value = maBinhLuan;
                            cmdRelated.Parameters.Add("@MaBaoCao", SqlDbType.Int).Value = dto.MaBaoCao;
                            cmdRelated.ExecuteNonQuery();
                        }
                    }

                    tran.Commit();

                    string moTaKetQua = dto.HanhDong == "XoaBinhLuan"
                        ? "Đã xóa bình luận vi phạm"
                        : "Đã ẩn bình luận vi phạm";

                    if (daKhoaMoi)
                    {
                        moTaKetQua += " và khóa tài khoản người đăng bình luận";
                    }
                    else if (dto.KhoaTaiKhoan && trangThaiTaiKhoan == "BiKhoa")
                    {
                        moTaKetQua += " (tài khoản người đăng đã bị khóa trước đó)";
                    }

                    thongBao = moTaKetQua + "!";
                    return true;
                }
                catch
                {
                    try
                    {
                        tran.Rollback();
                    }
                    catch
                    {
                        // Bỏ qua lỗi rollback nếu kết nối đã đóng
                    }
                    throw;
                }
            }
        }

        private static string TaoGhiChuMacDinh(string hanhDong, bool khoaTaiKhoan)
        {
            string hanhDongText = hanhDong == "XoaBinhLuan"
                ? "Đã xóa bình luận vi phạm."
                : "Đã chuyển trạng thái bình luận sang Ẩn.";

            return khoaTaiKhoan
                ? hanhDongText + " Đồng thời khóa tài khoản người đăng bình luận."
                : hanhDongText;
        }
    }
}
