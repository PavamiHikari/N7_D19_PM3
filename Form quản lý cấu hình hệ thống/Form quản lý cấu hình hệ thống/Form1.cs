using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Form_quản_lý_cấu_hình_hệ_thống
{
    public partial class Form1 : Form
    {
        private sealed record CauHinhItem(string Ten, string ThietLap, string Nhom, string MoTa);

        private static readonly CauHinhItem[] MacDinh =
        {
            new("TenWebsite", "Đọc Giả Toàn Trí", "Web", "Tên hiển thị chính thức của website"),
            new("MoTaWebsite", "Nền tảng đọc truyện và sáng tác truyện trực tuyến", "Web", "Mô tả ngắn / slogan hiển thị ở trang chủ"),
            new("EmailLienHe", "hotro@docgiatoantri.vn", "Chung", "Email liên hệ hỗ trợ người dùng và tác giả"),
            new("SoTruyenMoiTrang", "20", "Web", "Số lượng truyện hiển thị trên mỗi trang danh sách"),
            new("GioiHanChuongMoiNgay", "10", "Giới Hạn", "Số chương tối đa một tác giả được đăng trong 1 ngày"),
            new("DoDaiToiThieuChuong", "500", "Giới Hạn", "Số ký tự tối thiểu cho mỗi chương truyện"),
            new("KichThuocAnhBiaToiDaMB", "5", "Giới Hạn", "Dung lượng ảnh bìa tối đa cho phép (MB)"),
            new("KiemDuyetTruocKhiXuatBan", "true", "Quy Định", "Bắt buộc Admin duyệt truyện mới trước khi hiển thị"),
            new("TuKhoaCam", "spam, lừa đảo, cá độ, phản cảm", "Quy Định", "Danh sách từ khóa bị chặn trong nội dung & bình luận"),
            new("NoiDungQuyDinh", "Không đăng nội dung vi phạm pháp luật, bản quyền hoặc kích động thù địch.", "Quy Định", "Quy định chung dành cho tác giả và độc giả"),
            new("TrangThaiHeThong", "HoatDong", "Trạng Thái", "Trạng thái hoạt động hiện tại: HoatDong / BaoTri / TamNgung"),
            new("ChoPhepDangKy", "true", "Trạng Thái", "Cho phép đăng ký tài khoản mới"),
            new("ChoPhepBinhLuan", "true", "Trạng Thái", "Cho phép bình luận dưới truyện và chương"),
            new("ThongBaoBaoTri", "Hệ thống đang bảo trì nâng cấp, vui lòng quay lại sau ít phút.", "Trạng Thái", "Thông báo hiển thị khi hệ thống chuyển sang chế độ bảo trì")
        };

        private DataTable dtCauHinhAll = new DataTable();

        public Form1()
        {
            InitializeComponent();
            DangKySuKien();
        }

        private void DangKySuKien()
        {
            Load += Form1_Load;

            btnLamMoiHeThong.Click += (s, e) =>
            {
                LamMoiFormChiTiet();
                TaiToanBoDuLieu();
            };
            btnKhoiTaoMacDinh.Click += BtnKhoiTaoMacDinh_Click;
            btnLuuNhanh.Click += BtnLuuNhanh_Click;

            dgvCauHinh.CellClick += DgvCauHinh_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnMoi.Click += (s, e) => { LamMoiFormChiTiet(); TaiDanhSachCauHinh(); };
            btnTimKiem.Click += (s, e) => TaiDanhSachCauHinh();
            cboLocNhom.SelectedIndexChanged += (s, e) => TaiDanhSachCauHinh();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            if (cboNhomCauHinh.SelectedIndex < 0) cboNhomCauHinh.SelectedIndex = 0;
            if (cboLocNhom.SelectedIndex < 0) cboLocNhom.SelectedIndex = 0;
            if (cboTrangThaiHT.SelectedIndex < 0) cboTrangThaiHT.SelectedIndex = 0;

            TaiToanBoDuLieu();
        }

        private void TaiToanBoDuLieu()
        {
            try
            {
                TaiComboBoxAdmin();
                TaiDanhSachCauHinh();
                DongBoThietLapNhanh();

                lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";
                lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
            }
            catch (Exception ex)
            {
                lblTrangThaiCSDL.Text = "• Lỗi kết nối CSDL!";
                lblTrangThaiCSDL.ForeColor = Color.FromArgb(248, 113, 113);
                MessageBox.Show("Không thể kết nối CSDL: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiComboBoxAdmin()
        {
            string sql = @"
                SELECT nd.MaNguoiDung, (nd.TenDangNhap + N' - ' + nd.TenNguoiDung) AS HienThi
                FROM NguoiDung nd
                INNER JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE vt.TenVaiTro = N'Admin' AND nd.TrangThai = 'HoatDong'
                ORDER BY nd.MaNguoiDung ASC";

            DataTable dt1 = DatabaseHelper.ExecuteQuery(sql);
            DataTable dt2 = dt1.Copy();

            cboAdminNhanh.DataSource = dt1;
            cboAdminNhanh.DisplayMember = "HienThi";
            cboAdminNhanh.ValueMember = "MaNguoiDung";

            cboAdminChiTiet.DataSource = dt2;
            cboAdminChiTiet.DisplayMember = "HienThi";
            cboAdminChiTiet.ValueMember = "MaNguoiDung";

            if (dt1.Rows.Count > 0)
            {
                cboAdminNhanh.SelectedIndex = 0;
                cboAdminChiTiet.SelectedIndex = 0;
            }
        }

        private void TaiDanhSachCauHinh()
        {
            string kw = txtTimKiem.Text.Trim();
            string nhom = cboLocNhom.SelectedItem?.ToString() ?? "";
            if (nhom == "Tất cả") nhom = "";

            string baseSql = @"
                SELECT ch.MaCauHinh, ch.TenCauHinh, ch.ThietLap, ch.NhomCauHinh, ch.MoTa,
                       ch.MaAdminCapNhat, ISNULL(nd.TenNguoiDung, N'Hệ thống') AS TenAdminCapNhat, ch.NgayCapNhat
                FROM CauHinh ch
                LEFT JOIN NguoiDung nd ON ch.MaAdminCapNhat = nd.MaNguoiDung";

            dtCauHinhAll = DatabaseHelper.ExecuteQuery(baseSql + " ORDER BY ch.NhomCauHinh ASC, ch.TenCauHinh ASC");

            string filterSql = baseSql + @"
                WHERE (@Keyword = N'' OR ch.TenCauHinh LIKE @Search OR ISNULL(ch.ThietLap, N'') LIKE @Search
                       OR ISNULL(ch.MoTa, N'') LIKE @Search OR CAST(ch.MaCauHinh AS NVARCHAR(20)) = @Keyword)
                  AND (@Nhom = N'' OR ch.NhomCauHinh = @Nhom)
                ORDER BY ch.NhomCauHinh ASC, ch.TenCauHinh ASC";

            dgvCauHinh.DataSource = DatabaseHelper.ExecuteQuery(filterSql,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 200) { Value = kw },
                new SqlParameter("@Search", SqlDbType.NVarChar, 202) { Value = "%" + kw + "%" },
                new SqlParameter("@Nhom", SqlDbType.NVarChar, 50) { Value = nhom });

            SetCol("MaCauHinh", "Mã", 45);
            SetCol("TenCauHinh", "Tên cấu hình", 155);
            SetCol("ThietLap", "Giá trị thiết lập", 185);
            SetCol("NhomCauHinh", "Nhóm", 85);
            SetCol("MoTa", "Mô tả", 200);
            SetCol("MaAdminCapNhat", "MaAdmin", 40, false);
            SetCol("TenAdminCapNhat", "Admin cập nhật", 110);
            SetCol("NgayCapNhat", "Ngày cập nhật", 115);
        }

        private void SetCol(string colName, string headerText, int fillWeight, bool visible = true)
        {
            if (dgvCauHinh.Columns[colName] is { } col)
            {
                col.HeaderText = headerText;
                col.FillWeight = fillWeight;
                col.Visible = visible;
            }
        }

        private string LayGiaTri(string ten, string macDinh)
        {
            if (dtCauHinhAll.Columns.Count == 0) return macDinh;
            DataRow? row = dtCauHinhAll.AsEnumerable()
                .FirstOrDefault(r => string.Equals(r.Field<string>("TenCauHinh"), ten, StringComparison.OrdinalIgnoreCase));
            return row?["ThietLap"]?.ToString() ?? macDinh;
        }

        private void DongBoThietLapNhanh()
        {
            txtTenWebsite.Text = LayGiaTri("TenWebsite", "Đọc Giả Toàn Trí");
            txtMoTaWebsite.Text = LayGiaTri("MoTaWebsite", "Nền tảng đọc truyện và sáng tác truyện trực tuyến");
            txtEmailLienHe.Text = LayGiaTri("EmailLienHe", "hotro@docgiatoantri.vn");

            if (int.TryParse(LayGiaTri("SoTruyenMoiTrang", "20"), out int soTruyen))
                numSoTruyenTrang.Value = Math.Clamp(soTruyen, (int)numSoTruyenTrang.Minimum, (int)numSoTruyenTrang.Maximum);
            if (int.TryParse(LayGiaTri("GioiHanChuongMoiNgay", "10"), out int ghChuong))
                numGioiHanChuong.Value = Math.Clamp(ghChuong, (int)numGioiHanChuong.Minimum, (int)numGioiHanChuong.Maximum);
            if (int.TryParse(LayGiaTri("DoDaiToiThieuChuong", "500"), out int doDai))
                numDoDaiToiThieu.Value = Math.Clamp(doDai, (int)numDoDaiToiThieu.Minimum, (int)numDoDaiToiThieu.Maximum);
            if (int.TryParse(LayGiaTri("KichThuocAnhBiaToiDaMB", "5"), out int anhMax))
                numKichThuocAnh.Value = Math.Clamp(anhMax, (int)numKichThuocAnh.Minimum, (int)numKichThuocAnh.Maximum);

            chkKiemDuyetTruoc.Checked = !string.Equals(LayGiaTri("KiemDuyetTruocKhiXuatBan", "true"), "false", StringComparison.OrdinalIgnoreCase);
            txtTuKhoaCam.Text = LayGiaTri("TuKhoaCam", "spam, lừa đảo, cá độ, phản cảm");
            txtNoiDungQuyDinh.Text = LayGiaTri("NoiDungQuyDinh", "Không đăng nội dung vi phạm pháp luật, bản quyền hoặc kích động thù địch.");

            string tt = LayGiaTri("TrangThaiHeThong", "HoatDong");
            cboTrangThaiHT.SelectedItem = cboTrangThaiHT.Items.Contains(tt) ? tt : "HoatDong";

            chkChoPhepDangKy.Checked = !string.Equals(LayGiaTri("ChoPhepDangKy", "true"), "false", StringComparison.OrdinalIgnoreCase);
            chkChoPhepBinhLuan.Checked = !string.Equals(LayGiaTri("ChoPhepBinhLuan", "true"), "false", StringComparison.OrdinalIgnoreCase);
            txtThongBaoBaoTri.Text = LayGiaTri("ThongBaoBaoTri", "Hệ thống đang bảo trì nâng cấp, vui lòng quay lại sau ít phút.");
        }

        private static int? LayMaAdmin(ComboBox cbo)
            => cbo.SelectedValue != null && int.TryParse(cbo.SelectedValue.ToString(), out int id) ? id : null;

        private static void UpsertCauHinh(string ten, string thietLap, string nhom, string moTa, int? maAdmin)
        {
            string sql = @"
                IF EXISTS (SELECT 1 FROM CauHinh WHERE TenCauHinh = @Ten)
                    UPDATE CauHinh
                    SET ThietLap = @ThietLap, NhomCauHinh = @Nhom, MoTa = @MoTa,
                        MaAdminCapNhat = @MaAdmin, NgayCapNhat = GETDATE()
                    WHERE TenCauHinh = @Ten
                ELSE
                    INSERT INTO CauHinh (TenCauHinh, ThietLap, NhomCauHinh, MoTa, MaAdminCapNhat)
                    VALUES (@Ten, @ThietLap, @Nhom, @MoTa, @MaAdmin)";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@Ten", SqlDbType.NVarChar, 100) { Value = ten.Trim() },
                new SqlParameter("@ThietLap", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(thietLap) ? DBNull.Value : thietLap.Trim() },
                new SqlParameter("@Nhom", SqlDbType.NVarChar, 50) { Value = nhom.Trim() },
                new SqlParameter("@MoTa", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(moTa) ? DBNull.Value : moTa.Trim() },
                new SqlParameter("@MaAdmin", SqlDbType.Int) { Value = (object?)maAdmin ?? DBNull.Value });
        }

        private void BtnLuuNhanh_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenWebsite.Text))
            {
                MessageBox.Show("Tên website không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenWebsite.Focus();
                return;
            }

            int? maAdmin = LayMaAdmin(cboAdminNhanh);
            var items = new[]
            {
                new CauHinhItem("TenWebsite", txtTenWebsite.Text.Trim(), "Web", "Tên hiển thị chính thức của website"),
                new CauHinhItem("MoTaWebsite", txtMoTaWebsite.Text.Trim(), "Web", "Mô tả ngắn / slogan hiển thị ở trang chủ"),
                new CauHinhItem("EmailLienHe", txtEmailLienHe.Text.Trim(), "Chung", "Email liên hệ hỗ trợ người dùng và tác giả"),
                new CauHinhItem("SoTruyenMoiTrang", numSoTruyenTrang.Value.ToString(), "Web", "Số lượng truyện hiển thị trên mỗi trang danh sách"),
                new CauHinhItem("GioiHanChuongMoiNgay", numGioiHanChuong.Value.ToString(), "Giới Hạn", "Số chương tối đa một tác giả được đăng trong 1 ngày"),
                new CauHinhItem("DoDaiToiThieuChuong", numDoDaiToiThieu.Value.ToString(), "Giới Hạn", "Số ký tự tối thiểu cho mỗi chương truyện"),
                new CauHinhItem("KichThuocAnhBiaToiDaMB", numKichThuocAnh.Value.ToString(), "Giới Hạn", "Dung lượng ảnh bìa tối đa cho phép (MB)"),
                new CauHinhItem("KiemDuyetTruocKhiXuatBan", chkKiemDuyetTruoc.Checked ? "true" : "false", "Quy Định", "Bắt buộc Admin duyệt truyện mới trước khi hiển thị"),
                new CauHinhItem("TuKhoaCam", txtTuKhoaCam.Text.Trim(), "Quy Định", "Danh sách từ khóa bị chặn trong nội dung & bình luận"),
                new CauHinhItem("NoiDungQuyDinh", txtNoiDungQuyDinh.Text.Trim(), "Quy Định", "Quy định chung dành cho tác giả và độc giả"),
                new CauHinhItem("TrangThaiHeThong", cboTrangThaiHT.SelectedItem?.ToString() ?? "HoatDong", "Trạng Thái", "Trạng thái hoạt động hiện tại: HoatDong / BaoTri / TamNgung"),
                new CauHinhItem("ChoPhepDangKy", chkChoPhepDangKy.Checked ? "true" : "false", "Trạng Thái", "Cho phép đăng ký tài khoản mới"),
                new CauHinhItem("ChoPhepBinhLuan", chkChoPhepBinhLuan.Checked ? "true" : "false", "Trạng Thái", "Cho phép bình luận dưới truyện và chương"),
                new CauHinhItem("ThongBaoBaoTri", txtThongBaoBaoTri.Text.Trim(), "Trạng Thái", "Thông báo hiển thị khi hệ thống chuyển sang chế độ bảo trì")
            };

            try
            {
                foreach (var item in items)
                    UpsertCauHinh(item.Ten, item.ThietLap, item.Nhom, item.MoTa, maAdmin);

                MessageBox.Show("Đã lưu toàn bộ cấu hình nhanh hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachCauHinh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu cấu hình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKhoiTaoMacDinh_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Khôi phục các tham số cấu hình về giá trị mặc định?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                int? maAdmin = LayMaAdmin(cboAdminNhanh);
                foreach (var item in MacDinh)
                    UpsertCauHinh(item.Ten, item.ThietLap, item.Nhom, item.MoTa, maAdmin);

                MessageBox.Show("Đã khôi phục cấu hình mặc định!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachCauHinh();
                DongBoThietLapNhanh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khôi phục mặc định: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCauHinh_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvCauHinh.Rows[e.RowIndex];

            txtMaCauHinh.Text = row.Cells["MaCauHinh"].Value?.ToString() ?? "";
            txtTenCauHinh.Text = row.Cells["TenCauHinh"].Value?.ToString() ?? "";
            txtThietLap.Text = row.Cells["ThietLap"].Value?.ToString() ?? "";
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString() ?? "";

            string nhom = row.Cells["NhomCauHinh"].Value?.ToString() ?? "Chung";
            if (cboNhomCauHinh.Items.Contains(nhom)) cboNhomCauHinh.SelectedItem = nhom;

            if (row.Cells["MaAdminCapNhat"].Value != null && row.Cells["MaAdminCapNhat"].Value != DBNull.Value)
                cboAdminChiTiet.SelectedValue = Convert.ToInt32(row.Cells["MaAdminCapNhat"].Value);
        }

        private void BtnThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenCauHinh.Text))
            {
                MessageBox.Show("Tên cấu hình không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenCauHinh.Focus();
                return;
            }

            try
            {
                string sql = @"
                    INSERT INTO CauHinh (TenCauHinh, ThietLap, NhomCauHinh, MoTa, MaAdminCapNhat)
                    VALUES (@Ten, @ThietLap, @Nhom, @MoTa, @MaAdmin)";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@Ten", SqlDbType.NVarChar, 100) { Value = txtTenCauHinh.Text.Trim() },
                    new SqlParameter("@ThietLap", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(txtThietLap.Text) ? DBNull.Value : txtThietLap.Text.Trim() },
                    new SqlParameter("@Nhom", SqlDbType.NVarChar, 50) { Value = cboNhomCauHinh.SelectedItem?.ToString() ?? "Chung" },
                    new SqlParameter("@MoTa", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(txtMoTa.Text) ? DBNull.Value : txtMoTa.Text.Trim() },
                    new SqlParameter("@MaAdmin", SqlDbType.Int) { Value = (object?)LayMaAdmin(cboAdminChiTiet) ?? DBNull.Value });

                MessageBox.Show("Thêm cấu hình thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiFormChiTiet();
                TaiDanhSachCauHinh();
                DongBoThietLapNhanh();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show("Tên cấu hình này đã tồn tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm cấu hình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaCauHinh.Text, out int maCH))
            {
                MessageBox.Show("Vui lòng chọn cấu hình cần cập nhật trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenCauHinh.Text))
            {
                MessageBox.Show("Tên cấu hình không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = @"
                    UPDATE CauHinh
                    SET TenCauHinh = @Ten, ThietLap = @ThietLap, NhomCauHinh = @Nhom,
                        MoTa = @MoTa, MaAdminCapNhat = @MaAdmin, NgayCapNhat = GETDATE()
                    WHERE MaCauHinh = @MaCH";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@MaCH", SqlDbType.Int) { Value = maCH },
                    new SqlParameter("@Ten", SqlDbType.NVarChar, 100) { Value = txtTenCauHinh.Text.Trim() },
                    new SqlParameter("@ThietLap", SqlDbType.NVarChar, -1) { Value = string.IsNullOrWhiteSpace(txtThietLap.Text) ? DBNull.Value : txtThietLap.Text.Trim() },
                    new SqlParameter("@Nhom", SqlDbType.NVarChar, 50) { Value = cboNhomCauHinh.SelectedItem?.ToString() ?? "Chung" },
                    new SqlParameter("@MoTa", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(txtMoTa.Text) ? DBNull.Value : txtMoTa.Text.Trim() },
                    new SqlParameter("@MaAdmin", SqlDbType.Int) { Value = (object?)LayMaAdmin(cboAdminChiTiet) ?? DBNull.Value });

                MessageBox.Show("Cập nhật cấu hình thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachCauHinh();
                DongBoThietLapNhanh();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                MessageBox.Show("Tên cấu hình bị trùng với bản ghi khác!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật cấu hình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaCauHinh.Text, out int maCH))
            {
                MessageBox.Show("Vui lòng chọn cấu hình cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa cấu hình [{txtTenCauHinh.Text}]?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM CauHinh WHERE MaCauHinh = @MaCH",
                    new SqlParameter("@MaCH", SqlDbType.Int) { Value = maCH });
                MessageBox.Show("Xóa cấu hình thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiFormChiTiet();
                TaiDanhSachCauHinh();
                DongBoThietLapNhanh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa cấu hình: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiFormChiTiet()
        {
            txtMaCauHinh.Clear();
            txtTenCauHinh.Clear();
            txtThietLap.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();
            if (cboNhomCauHinh.Items.Count > 0) cboNhomCauHinh.SelectedIndex = 0;
        }
    }
}
