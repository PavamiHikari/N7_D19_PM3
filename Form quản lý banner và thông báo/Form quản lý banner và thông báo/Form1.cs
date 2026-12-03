using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Form_quản_lý_banner_và_thông_báo
{
    public partial class Form1 : Form
    {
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
                LamMoiFormBanner();
                LamMoiFormThongBao();
                TaiToanBoDuLieu();
            };

            // Banner
            dgvBanner.CellClick += DgvBanner_CellClick;
            btnChonAnh.Click += BtnChonAnh_Click;
            txtBannerHinhAnh.Leave += (s, e) => HienThiAnhXemTruoc(picBannerPreview, txtBannerHinhAnh.Text);
            btnBannerThem.Click += BtnBannerThem_Click;
            btnBannerSua.Click += BtnBannerSua_Click;
            btnBannerXoa.Click += BtnBannerXoa_Click;
            btnBannerBatTat.Click += BtnBannerBatTat_Click;
            btnBannerMoi.Click += (s, e) => { LamMoiFormBanner(); TaiDanhSachBanner(); };
            btnBannerTim.Click += (s, e) => TaiDanhSachBanner();
            cboBannerLocViTri.SelectedIndexChanged += (s, e) => TaiDanhSachBanner();
            cboBannerLocTrangThai.SelectedIndexChanged += (s, e) => TaiDanhSachBanner();

            // ThongBao
            dgvThongBao.CellClick += DgvThongBao_CellClick;
            btnThongBaoThem.Click += BtnThongBaoThem_Click;
            btnThongBaoSua.Click += BtnThongBaoSua_Click;
            btnThongBaoXoa.Click += BtnThongBaoXoa_Click;
            btnThongBaoGhim.Click += BtnThongBaoGhim_Click;
            btnThongBaoMoi.Click += (s, e) => { LamMoiFormThongBao(); TaiDanhSachThongBao(); };
            btnThongBaoTim.Click += (s, e) => TaiDanhSachThongBao();
            cboThongBaoLocLoai.SelectedIndexChanged += (s, e) => TaiDanhSachThongBao();
            chkThongBaoLocTrangChu.CheckedChanged += (s, e) => TaiDanhSachThongBao();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            if (cboBannerViTri.SelectedIndex < 0) cboBannerViTri.SelectedIndex = 0;
            if (cboBannerLocViTri.SelectedIndex < 0) cboBannerLocViTri.SelectedIndex = 0;
            if (cboBannerLocTrangThai.SelectedIndex < 0) cboBannerLocTrangThai.SelectedIndex = 0;

            if (cboThongBaoLoai.SelectedIndex < 0) cboThongBaoLoai.SelectedIndex = 0;
            if (cboThongBaoLocLoai.SelectedIndex < 0) cboThongBaoLocLoai.SelectedIndex = 0;

            dtpBannerBatDau.Checked = false;
            dtpBannerKetThuc.Checked = false;
            dtpThongBaoHetHan.Checked = false;

            TaiToanBoDuLieu();
        }

        private void TaiToanBoDuLieu()
        {
            try
            {
                TaiComboBoxAdmin();
                TaiDanhSachBanner();
                TaiDanhSachThongBao();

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

            cboBannerAdmin.DataSource = dt1;
            cboBannerAdmin.DisplayMember = "HienThi";
            cboBannerAdmin.ValueMember = "MaNguoiDung";

            cboThongBaoAdmin.DataSource = dt2;
            cboThongBaoAdmin.DisplayMember = "HienThi";
            cboThongBaoAdmin.ValueMember = "MaNguoiDung";

            if (dt1.Rows.Count > 0)
            {
                cboBannerAdmin.SelectedIndex = 0;
                cboThongBaoAdmin.SelectedIndex = 0;
            }
        }

        #region ================= QUẢN LÝ BANNER =================

        private void TaiDanhSachBanner()
        {
            string kw = txtBannerTim.Text.Trim();
            string viTri = cboBannerLocViTri.SelectedItem?.ToString() ?? "";
            if (viTri == "Tất cả") viTri = "";

            string ttText = cboBannerLocTrangThai.SelectedItem?.ToString() ?? "";
            string tt = ttText == "Hiển thị" ? "1" : ttText == "Đang ẩn" ? "0" : "";

            string sql = @"
                SELECT b.MaBanner, b.TieuDe, b.HinhAnh, b.ViTriHienThi, b.ThuTuHienThi,
                       b.NgayBatDau, b.NgayKetThuc, b.TrangThai,
                       CASE WHEN b.TrangThai = 1 THEN N'Hiển thị' ELSE N'Đang ẩn' END AS TrangThaiText,
                       b.MaAdminTao, ISNULL(nd.TenNguoiDung, N'Admin') AS TenAdminTao, b.NgayTao
                FROM Banner b
                LEFT JOIN NguoiDung nd ON b.MaAdminTao = nd.MaNguoiDung
                WHERE (@Keyword = N'' OR b.TieuDe LIKE @Search OR CAST(b.MaBanner AS NVARCHAR(20)) = @Keyword)
                  AND (@ViTri = '' OR b.ViTriHienThi = @ViTri)
                  AND (@TT = '' OR (@TT = '1' AND b.TrangThai = 1) OR (@TT = '0' AND b.TrangThai = 0))
                ORDER BY b.ThuTuHienThi ASC, b.MaBanner DESC";

            dgvBanner.DataSource = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 200) { Value = kw },
                new SqlParameter("@Search", SqlDbType.NVarChar, 202) { Value = "%" + kw + "%" },
                new SqlParameter("@ViTri", SqlDbType.VarChar, 50) { Value = viTri },
                new SqlParameter("@TT", SqlDbType.VarChar, 10) { Value = tt });

            SetCol(dgvBanner, "MaBanner", "Mã", 45);
            SetCol(dgvBanner, "TieuDe", "Tiêu đề Banner", 170);
            SetCol(dgvBanner, "HinhAnh", "Đường dẫn ảnh", 145);
            SetCol(dgvBanner, "ViTriHienThi", "Vị trí", 85);
            SetCol(dgvBanner, "ThuTuHienThi", "Thứ tự", 55);
            SetCol(dgvBanner, "NgayBatDau", "Ngày bắt đầu", 105);
            SetCol(dgvBanner, "NgayKetThuc", "Ngày kết thúc", 105);
            SetCol(dgvBanner, "TrangThai", "TT", 40, false);
            SetCol(dgvBanner, "TrangThaiText", "Trạng thái", 85);
            SetCol(dgvBanner, "MaAdminTao", "MaAdmin", 40, false);
            SetCol(dgvBanner, "TenAdminTao", "Admin tạo", 105);
            SetCol(dgvBanner, "NgayTao", "Ngày tạo", 105);
        }

        private void DgvBanner_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvBanner.Rows[e.RowIndex];

            txtMaBanner.Text = row.Cells["MaBanner"].Value?.ToString() ?? "";
            txtBannerTieuDe.Text = row.Cells["TieuDe"].Value?.ToString() ?? "";
            txtBannerHinhAnh.Text = row.Cells["HinhAnh"].Value?.ToString() ?? "";

            string viTri = row.Cells["ViTriHienThi"].Value?.ToString() ?? "TrangChu";
            if (cboBannerViTri.Items.Contains(viTri)) cboBannerViTri.SelectedItem = viTri;

            numBannerThuTu.Value = Math.Clamp(Convert.ToInt32(row.Cells["ThuTuHienThi"].Value ?? 0), 0, 999);
            chkBannerTrangThai.Checked = row.Cells["TrangThai"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["TrangThai"].Value);

            if (row.Cells["NgayBatDau"].Value != null && row.Cells["NgayBatDau"].Value != DBNull.Value)
            {
                dtpBannerBatDau.Checked = true;
                dtpBannerBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
            }
            else dtpBannerBatDau.Checked = false;

            if (row.Cells["NgayKetThuc"].Value != null && row.Cells["NgayKetThuc"].Value != DBNull.Value)
            {
                dtpBannerKetThuc.Checked = true;
                dtpBannerKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
            }
            else dtpBannerKetThuc.Checked = false;

            if (row.Cells["MaAdminTao"].Value != null && row.Cells["MaAdminTao"].Value != DBNull.Value)
                cboBannerAdmin.SelectedValue = Convert.ToInt32(row.Cells["MaAdminTao"].Value);

            HienThiAnhXemTruoc(picBannerPreview, txtBannerHinhAnh.Text);
        }

        private bool KiemTraBanner(out DateTime? batDau, out DateTime? ketThuc)
        {
            batDau = dtpBannerBatDau.Checked ? dtpBannerBatDau.Value : null;
            ketThuc = dtpBannerKetThuc.Checked ? dtpBannerKetThuc.Value : null;

            if (string.IsNullOrWhiteSpace(txtBannerTieuDe.Text))
            {
                MessageBox.Show("Tiêu đề Banner không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBannerTieuDe.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtBannerHinhAnh.Text))
            {
                MessageBox.Show("Đường dẫn hình ảnh Banner không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBannerHinhAnh.Focus();
                return false;
            }
            if (batDau.HasValue && ketThuc.HasValue && ketThuc.Value < batDau.Value)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnBannerThem_Click(object? sender, EventArgs e)
        {
            if (!KiemTraBanner(out var batDau, out var ketThuc)) return;
            if (!int.TryParse(cboBannerAdmin.SelectedValue?.ToString(), out int maAdmin))
            {
                MessageBox.Show("Vui lòng chọn quản trị viên tạo Banner!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = @"
                    INSERT INTO Banner (TieuDe, HinhAnh, ViTriHienThi, ThuTuHienThi, NgayBatDau, NgayKetThuc, TrangThai, MaAdminTao)
                    VALUES (@TieuDe, @HinhAnh, @ViTri, @ThuTu, @BatDau, @KetThuc, @TrangThai, @MaAdmin)";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@TieuDe", SqlDbType.NVarChar, 200) { Value = txtBannerTieuDe.Text.Trim() },
                    new SqlParameter("@HinhAnh", SqlDbType.VarChar, 500) { Value = txtBannerHinhAnh.Text.Trim() },
                    new SqlParameter("@ViTri", SqlDbType.VarChar, 50) { Value = cboBannerViTri.SelectedItem?.ToString() ?? "TrangChu" },
                    new SqlParameter("@ThuTu", SqlDbType.Int) { Value = (int)numBannerThuTu.Value },
                    new SqlParameter("@BatDau", SqlDbType.DateTime) { Value = (object?)batDau ?? DBNull.Value },
                    new SqlParameter("@KetThuc", SqlDbType.DateTime) { Value = (object?)ketThuc ?? DBNull.Value },
                    new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = chkBannerTrangThai.Checked },
                    new SqlParameter("@MaAdmin", SqlDbType.Int) { Value = maAdmin });

                MessageBox.Show("Thêm Banner thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiFormBanner();
                TaiDanhSachBanner();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm Banner: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBannerSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBanner.Text, out int maBanner))
            {
                MessageBox.Show("Vui lòng chọn Banner cần cập nhật trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!KiemTraBanner(out var batDau, out var ketThuc)) return;

            try
            {
                string sql = @"
                    UPDATE Banner
                    SET TieuDe = @TieuDe, HinhAnh = @HinhAnh, ViTriHienThi = @ViTri,
                        ThuTuHienThi = @ThuTu, NgayBatDau = @BatDau, NgayKetThuc = @KetThuc, TrangThai = @TrangThai
                    WHERE MaBanner = @MaBanner";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@MaBanner", SqlDbType.Int) { Value = maBanner },
                    new SqlParameter("@TieuDe", SqlDbType.NVarChar, 200) { Value = txtBannerTieuDe.Text.Trim() },
                    new SqlParameter("@HinhAnh", SqlDbType.VarChar, 500) { Value = txtBannerHinhAnh.Text.Trim() },
                    new SqlParameter("@ViTri", SqlDbType.VarChar, 50) { Value = cboBannerViTri.SelectedItem?.ToString() ?? "TrangChu" },
                    new SqlParameter("@ThuTu", SqlDbType.Int) { Value = (int)numBannerThuTu.Value },
                    new SqlParameter("@BatDau", SqlDbType.DateTime) { Value = (object?)batDau ?? DBNull.Value },
                    new SqlParameter("@KetThuc", SqlDbType.DateTime) { Value = (object?)ketThuc ?? DBNull.Value },
                    new SqlParameter("@TrangThai", SqlDbType.Bit) { Value = chkBannerTrangThai.Checked });

                MessageBox.Show("Cập nhật Banner thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachBanner();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật Banner: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBannerXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBanner.Text, out int maBanner))
            {
                MessageBox.Show("Vui lòng chọn Banner cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa Banner [{txtBannerTieuDe.Text}]?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Banner WHERE MaBanner = @Ma",
                    new SqlParameter("@Ma", SqlDbType.Int) { Value = maBanner });
                MessageBox.Show("Xóa Banner thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiFormBanner();
                TaiDanhSachBanner();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa Banner: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBannerBatTat_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBanner.Text, out int maBanner))
            {
                MessageBox.Show("Vui lòng chọn Banner cần ẩn/hiện trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool trangThaiMoi = !chkBannerTrangThai.Checked;
                DatabaseHelper.ExecuteNonQuery("UPDATE Banner SET TrangThai = @TT WHERE MaBanner = @Ma",
                    new SqlParameter("@TT", SqlDbType.Bit) { Value = trangThaiMoi },
                    new SqlParameter("@Ma", SqlDbType.Int) { Value = maBanner });
                chkBannerTrangThai.Checked = trangThaiMoi;
                TaiDanhSachBanner();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi trạng thái Banner: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiFormBanner()
        {
            txtMaBanner.Clear();
            txtBannerTieuDe.Clear();
            txtBannerHinhAnh.Clear();
            txtBannerTim.Clear();
            picBannerPreview.Image = null;
            if (cboBannerViTri.Items.Count > 0) cboBannerViTri.SelectedIndex = 0;
            numBannerThuTu.Value = 0;
            dtpBannerBatDau.Checked = false;
            dtpBannerKetThuc.Checked = false;
            chkBannerTrangThai.Checked = true;
        }

        #endregion

        #region ================= QUẢN LÝ THÔNG BÁO =================

        private void TaiDanhSachThongBao()
        {
            string kw = txtThongBaoTim.Text.Trim();
            string loai = cboThongBaoLocLoai.SelectedItem?.ToString() ?? "";
            if (loai == "Tất cả") loai = "";

            string sql = @"
                SELECT tb.MaThongBao, tb.TieuDe, tb.NoiDung, tb.LoaiThongBao, tb.HienThiTrangChu,
                       CASE WHEN tb.HienThiTrangChu = 1 THEN N'Đã ghim' ELSE N'Không' END AS HienThiTrangChuText,
                       tb.MaAdminTao, ISNULL(nd.TenNguoiDung, N'Admin') AS TenAdminTao, tb.NgayTao, tb.NgayHetHan
                FROM ThongBao tb
                LEFT JOIN NguoiDung nd ON tb.MaAdminTao = nd.MaNguoiDung
                WHERE (@Keyword = N'' OR tb.TieuDe LIKE @Search OR tb.NoiDung LIKE @Search OR CAST(tb.MaThongBao AS NVARCHAR(20)) = @Keyword)
                  AND (@Loai = '' OR tb.LoaiThongBao = @Loai)
                  AND (@ChiGhim = 0 OR tb.HienThiTrangChu = 1)
                ORDER BY tb.HienThiTrangChu DESC, tb.NgayTao DESC, tb.MaThongBao DESC";

            dgvThongBao.DataSource = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 255) { Value = kw },
                new SqlParameter("@Search", SqlDbType.NVarChar, 257) { Value = "%" + kw + "%" },
                new SqlParameter("@Loai", SqlDbType.VarChar, 30) { Value = loai },
                new SqlParameter("@ChiGhim", SqlDbType.Bit) { Value = chkThongBaoLocTrangChu.Checked });

            SetCol(dgvThongBao, "MaThongBao", "Mã", 45);
            SetCol(dgvThongBao, "TieuDe", "Tiêu đề thông báo", 160);
            SetCol(dgvThongBao, "NoiDung", "Nội dung", 220);
            SetCol(dgvThongBao, "LoaiThongBao", "Loại", 80);
            SetCol(dgvThongBao, "HienThiTrangChu", "Ghim", 40, false);
            SetCol(dgvThongBao, "HienThiTrangChuText", "Trang chủ", 85);
            SetCol(dgvThongBao, "MaAdminTao", "MaAdmin", 40, false);
            SetCol(dgvThongBao, "TenAdminTao", "Admin tạo", 105);
            SetCol(dgvThongBao, "NgayTao", "Ngày tạo", 105);
            SetCol(dgvThongBao, "NgayHetHan", "Ngày hết hạn", 105);
        }

        private void DgvThongBao_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvThongBao.Rows[e.RowIndex];

            txtMaThongBao.Text = row.Cells["MaThongBao"].Value?.ToString() ?? "";
            txtThongBaoTieuDe.Text = row.Cells["TieuDe"].Value?.ToString() ?? "";
            txtThongBaoNoiDung.Text = row.Cells["NoiDung"].Value?.ToString() ?? "";

            string loai = row.Cells["LoaiThongBao"].Value?.ToString() ?? "HeThong";
            if (cboThongBaoLoai.Items.Contains(loai)) cboThongBaoLoai.SelectedItem = loai;

            chkThongBaoTrangChu.Checked = row.Cells["HienThiTrangChu"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["HienThiTrangChu"].Value);

            if (row.Cells["NgayHetHan"].Value != null && row.Cells["NgayHetHan"].Value != DBNull.Value)
            {
                dtpThongBaoHetHan.Checked = true;
                dtpThongBaoHetHan.Value = Convert.ToDateTime(row.Cells["NgayHetHan"].Value);
            }
            else dtpThongBaoHetHan.Checked = false;

            if (row.Cells["MaAdminTao"].Value != null && row.Cells["MaAdminTao"].Value != DBNull.Value)
                cboThongBaoAdmin.SelectedValue = Convert.ToInt32(row.Cells["MaAdminTao"].Value);
        }

        private void BtnThongBaoThem_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtThongBaoTieuDe.Text) || string.IsNullOrWhiteSpace(txtThongBaoNoiDung.Text))
            {
                MessageBox.Show("Tiêu đề và nội dung Thông báo không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(cboThongBaoAdmin.SelectedValue?.ToString(), out int maAdmin))
            {
                MessageBox.Show("Vui lòng chọn quản trị viên tạo Thông báo!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime? hetHan = dtpThongBaoHetHan.Checked ? dtpThongBaoHetHan.Value : null;
            if (hetHan.HasValue && hetHan.Value < DateTime.Now.AddMinutes(-1))
            {
                MessageBox.Show("Ngày hết hạn không được nhỏ hơn thời điểm tạo!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = @"
                    INSERT INTO ThongBao (TieuDe, NoiDung, LoaiThongBao, HienThiTrangChu, MaAdminTao, NgayHetHan)
                    VALUES (@TieuDe, @NoiDung, @Loai, @Ghim, @MaAdmin, @HetHan)";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@TieuDe", SqlDbType.NVarChar, 255) { Value = txtThongBaoTieuDe.Text.Trim() },
                    new SqlParameter("@NoiDung", SqlDbType.NVarChar, -1) { Value = txtThongBaoNoiDung.Text.Trim() },
                    new SqlParameter("@Loai", SqlDbType.VarChar, 30) { Value = cboThongBaoLoai.SelectedItem?.ToString() ?? "HeThong" },
                    new SqlParameter("@Ghim", SqlDbType.Bit) { Value = chkThongBaoTrangChu.Checked },
                    new SqlParameter("@MaAdmin", SqlDbType.Int) { Value = maAdmin },
                    new SqlParameter("@HetHan", SqlDbType.DateTime) { Value = (object?)hetHan ?? DBNull.Value });

                MessageBox.Show("Thêm Thông báo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiFormThongBao();
                TaiDanhSachThongBao();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm Thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThongBaoSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaThongBao.Text, out int maTB))
            {
                MessageBox.Show("Vui lòng chọn Thông báo cần cập nhật trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtThongBaoTieuDe.Text) || string.IsNullOrWhiteSpace(txtThongBaoNoiDung.Text))
            {
                MessageBox.Show("Tiêu đề và nội dung Thông báo không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DateTime? hetHan = dtpThongBaoHetHan.Checked ? dtpThongBaoHetHan.Value : null;

            try
            {
                string sql = @"
                    UPDATE ThongBao
                    SET TieuDe = @TieuDe, NoiDung = @NoiDung, LoaiThongBao = @Loai,
                        HienThiTrangChu = @Ghim, NgayHetHan = @HetHan
                    WHERE MaThongBao = @MaTB";

                DatabaseHelper.ExecuteNonQuery(sql,
                    new SqlParameter("@MaTB", SqlDbType.Int) { Value = maTB },
                    new SqlParameter("@TieuDe", SqlDbType.NVarChar, 255) { Value = txtThongBaoTieuDe.Text.Trim() },
                    new SqlParameter("@NoiDung", SqlDbType.NVarChar, -1) { Value = txtThongBaoNoiDung.Text.Trim() },
                    new SqlParameter("@Loai", SqlDbType.VarChar, 30) { Value = cboThongBaoLoai.SelectedItem?.ToString() ?? "HeThong" },
                    new SqlParameter("@Ghim", SqlDbType.Bit) { Value = chkThongBaoTrangChu.Checked },
                    new SqlParameter("@HetHan", SqlDbType.DateTime) { Value = (object?)hetHan ?? DBNull.Value });

                MessageBox.Show("Cập nhật Thông báo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachThongBao();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật Thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThongBaoXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaThongBao.Text, out int maTB))
            {
                MessageBox.Show("Vui lòng chọn Thông báo cần xóa trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa Thông báo [{txtThongBaoTieuDe.Text}]?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM ThongBao WHERE MaThongBao = @Ma",
                    new SqlParameter("@Ma", SqlDbType.Int) { Value = maTB });
                MessageBox.Show("Xóa Thông báo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiFormThongBao();
                TaiDanhSachThongBao();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa Thông báo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnThongBaoGhim_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaThongBao.Text, out int maTB))
            {
                MessageBox.Show("Vui lòng chọn Thông báo cần ghim/bỏ ghim trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool ghimMoi = !chkThongBaoTrangChu.Checked;
                DatabaseHelper.ExecuteNonQuery("UPDATE ThongBao SET HienThiTrangChu = @Ghim WHERE MaThongBao = @Ma",
                    new SqlParameter("@Ghim", SqlDbType.Bit) { Value = ghimMoi },
                    new SqlParameter("@Ma", SqlDbType.Int) { Value = maTB });
                chkThongBaoTrangChu.Checked = ghimMoi;
                TaiDanhSachThongBao();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật ghim trang chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiFormThongBao()
        {
            txtMaThongBao.Clear();
            txtThongBaoTieuDe.Clear();
            txtThongBaoNoiDung.Clear();
            txtThongBaoTim.Clear();
            if (cboThongBaoLoai.Items.Count > 0) cboThongBaoLoai.SelectedIndex = 0;
            chkThongBaoTrangChu.Checked = false;
            dtpThongBaoHetHan.Checked = false;
        }

        #endregion

        #region ================= TIỆN ÍCH =================

        private static void SetCol(DataGridView dgv, string colName, string headerText, int fillWeight, bool visible = true)
        {
            if (dgv.Columns[colName] is { } col)
            {
                col.HeaderText = headerText;
                col.FillWeight = fillWeight;
                col.Visible = visible;
            }
        }

        private void BtnChonAnh_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Title = "Chọn hình ảnh Banner",
                Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.webp;*.bmp)|*.jpg;*.jpeg;*.png;*.webp;*.bmp|Tất cả (*.*)|*.*"
            };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                txtBannerHinhAnh.Text = ofd.FileName;
                HienThiAnhXemTruoc(picBannerPreview, ofd.FileName);
            }
        }

        private static void HienThiAnhXemTruoc(PictureBox picBox, string pathOrUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pathOrUrl))
                {
                    picBox.Image = null;
                    return;
                }
                if (File.Exists(pathOrUrl))
                {
                    using var fs = new FileStream(pathOrUrl, FileMode.Open, FileAccess.Read);
                    picBox.Image = Image.FromStream(fs);
                }
                else if (Uri.IsWellFormedUriString(pathOrUrl, UriKind.Absolute))
                {
                    picBox.LoadAsync(pathOrUrl);
                }
                else
                {
                    picBox.Image = null;
                }
            }
            catch
            {
                picBox.Image = null;
            }
        }

        #endregion
    }
}
