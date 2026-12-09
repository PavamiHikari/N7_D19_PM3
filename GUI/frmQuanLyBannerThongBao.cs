using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmQuanLyBannerThongBao : Form
    {
        private sealed class AdminItem
        {
            public int MaNguoiDung { get; set; }
            public string TenHienThi { get; set; } = string.Empty;
            public override string ToString() => TenHienThi;
        }

        private readonly BannerBLL bannerBLL = new BannerBLL();
        private readonly ThongBaoBLL thongBaoBLL = new ThongBaoBLL();
        private readonly int? maAdminMacDinh;
        private DataTable _bannerTable = new();
        private DataTable _thongBaoTable = new();
        private static readonly HttpClient _httpClient = new() { Timeout = TimeSpan.FromSeconds(4) };

        public frmQuanLyBannerThongBao(int? currentAdminId = null)
        {
            InitializeComponent();
            maAdminMacDinh = currentAdminId;
            btnKetNoiDB.Visible = false;
            ConfigureDataGridViews();
        }

        private void frmQuanLyBannerThongBao_Load(object? sender, EventArgs e)
        {
            cboBannerViTri.SelectedIndex = 0;
            cboBannerLocViTri.SelectedIndex = 0;
            cboBannerLocTrangThai.SelectedIndex = 0;

            cboThongBaoLoai.SelectedIndex = 0;
            cboThongBaoLocLoai.SelectedIndex = 0;

            dtpBannerBatDau.Checked = false;
            dtpBannerKetThuc.Checked = false;
            dtpThongBaoHetHan.Checked = false;

            LoadAllData();
        }

        private void ConfigureDataGridViews()
        {
            foreach (var dgv in new[] { dgvBanner, dgvThongBao })
            {
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
                dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
                dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
                dgv.RowTemplate.Height = 30;
            }
        }

        private void LoadAllData()
        {
            if (bannerBLL.KiemTraKetNoi(out string thongBao))
            {
                lblDbStatus.Text = "● " + thongBao;
                lblDbStatus.ForeColor = Color.FromArgb(74, 222, 128);
                LoadAdmins();
                LoadBanners();
                LoadThongBao();
            }
            else
            {
                lblDbStatus.Text = "● Lỗi kết nối CSDL!";
                lblDbStatus.ForeColor = Color.FromArgb(248, 113, 113);
                MessageBox.Show(thongBao, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAdmins()
        {
            var admins = new List<AdminItem>();
            DataTable dt = bannerBLL.LayDanhSachAdmin();
            foreach (DataRow row in dt.Rows)
            {
                admins.Add(new AdminItem
                {
                    MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                    TenHienThi = $"{row["MaNguoiDung"]} - {row["TenNguoiDung"]} ({row["TenDangNhap"]})"
                });
            }

            cboBannerAdmin.Items.Clear();
            cboThongBaoAdmin.Items.Clear();
            foreach (var a in admins)
            {
                cboBannerAdmin.Items.Add(a);
                cboThongBaoAdmin.Items.Add(a);
            }

            SelectDefaultAdmin(cboBannerAdmin);
            SelectDefaultAdmin(cboThongBaoAdmin);
        }

        private void SelectDefaultAdmin(ComboBox combo)
        {
            if (maAdminMacDinh.HasValue)
            {
                SelectAdminInCombo(combo, maAdminMacDinh.Value);
                if (combo.SelectedIndex >= 0) return;
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private void LoadBanners()
        {
            _bannerTable = bannerBLL.LayDanhSachBanner();
            ApplyBannerFilter();
        }

        private void LoadThongBao()
        {
            _thongBaoTable = thongBaoBLL.LayDanhSachThongBao();
            ApplyThongBaoFilter();
        }

        private void ApplyBannerFilter()
        {
            if (_bannerTable.Columns.Count == 0) return;

            var dv = _bannerTable.DefaultView;
            var filters = new List<string>();

            string keyword = txtBannerTim.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(keyword))
            {
                filters.Add($"TieuDe LIKE '%{keyword}%'");
            }

            string viTri = cboBannerLocViTri.SelectedItem?.ToString() ?? "Tất cả";
            if (viTri != "Tất cả")
            {
                filters.Add($"ViTriHienThi = '{viTri}'");
            }

            string trangThai = cboBannerLocTrangThai.SelectedItem?.ToString() ?? "Tất cả";
            if (trangThai == "Hiển thị")
            {
                filters.Add("TrangThai = true");
            }
            else if (trangThai == "Đang ẩn")
            {
                filters.Add("TrangThai = false");
            }

            dv.RowFilter = string.Join(" AND ", filters);
            dgvBanner.DataSource = dv;
            FormatBannerGrid();
        }

        private void FormatBannerGrid()
        {
            if (dgvBanner.Columns.Count == 0) return;
            void SetCol(string name, string header, int fillWeight, bool visible = true)
            {
                var col = dgvBanner.Columns[name];
                if (col == null) return;
                col.HeaderText = header;
                col.FillWeight = fillWeight;
                col.Visible = visible;
            }

            SetCol("MaBanner", "Mã", 45);
            SetCol("TieuDe", "Tiêu đề Banner", 170);
            SetCol("HinhAnh", "Đường dẫn ảnh", 140);
            SetCol("ViTriHienThi", "Vị trí", 85);
            SetCol("ThuTuHienThi", "Thứ tự", 55);
            SetCol("NgayBatDau", "Ngày bắt đầu", 105);
            SetCol("NgayKetThuc", "Ngày kết thúc", 105);
            SetCol("TrangThai", "TT", 40, false);
            SetCol("TrangThaiText", "Trạng thái", 80);
            SetCol("MaAdminTao", "MaAdmin", 40, false);
            SetCol("TenAdminTao", "Admin tạo", 100);
            SetCol("NgayTao", "Ngày tạo", 105);
        }

        private void ApplyThongBaoFilter()
        {
            if (_thongBaoTable.Columns.Count == 0) return;

            var dv = _thongBaoTable.DefaultView;
            var filters = new List<string>();

            string keyword = txtThongBaoTim.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(keyword))
            {
                filters.Add($"(TieuDe LIKE '%{keyword}%' OR NoiDung LIKE '%{keyword}%')");
            }

            string loai = cboThongBaoLocLoai.SelectedItem?.ToString() ?? "Tất cả";
            if (loai != "Tất cả")
            {
                filters.Add($"LoaiThongBao = '{loai}'");
            }

            if (chkThongBaoLocTrangChu.Checked)
            {
                filters.Add("HienThiTrangChu = true");
            }

            dv.RowFilter = string.Join(" AND ", filters);
            dgvThongBao.DataSource = dv;
            FormatThongBaoGrid();
        }

        private void FormatThongBaoGrid()
        {
            if (dgvThongBao.Columns.Count == 0) return;
            void SetCol(string name, string header, int fillWeight, bool visible = true)
            {
                var col = dgvThongBao.Columns[name];
                if (col == null) return;
                col.HeaderText = header;
                col.FillWeight = fillWeight;
                col.Visible = visible;
            }

            SetCol("MaThongBao", "Mã", 45);
            SetCol("TieuDe", "Tiêu đề thông báo", 160);
            SetCol("NoiDung", "Nội dung", 220);
            SetCol("LoaiThongBao", "Loại", 80);
            SetCol("HienThiTrangChu", "Ghim", 40, false);
            SetCol("HienThiTrangChuText", "Trang chủ", 80);
            SetCol("MaAdminTao", "MaAdmin", 40, false);
            SetCol("TenAdminTao", "Admin tạo", 100);
            SetCol("NgayTao", "Ngày tạo", 105);
            SetCol("NgayHetHan", "Ngày hết hạn", 105);
        }

        private void dgvBanner_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvBanner.CurrentRow == null || dgvBanner.CurrentRow.IsNewRow) return;
            var row = dgvBanner.CurrentRow;
            txtMaBanner.Text = row.Cells["MaBanner"].Value?.ToString() ?? "";
            txtBannerTieuDe.Text = row.Cells["TieuDe"].Value?.ToString() ?? "";
            txtBannerHinhAnh.Text = row.Cells["HinhAnh"].Value?.ToString() ?? "";
            cboBannerViTri.SelectedItem = row.Cells["ViTriHienThi"].Value?.ToString() ?? "TrangChu";
            numBannerThuTu.Value = Math.Clamp(Convert.ToInt32(row.Cells["ThuTuHienThi"].Value ?? 0), 0, 999);
            chkBannerTrangThai.Checked = row.Cells["TrangThai"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["TrangThai"].Value);

            if (row.Cells["NgayBatDau"].Value != null && row.Cells["NgayBatDau"].Value != DBNull.Value)
            {
                dtpBannerBatDau.Checked = true;
                dtpBannerBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);
            }
            else
            {
                dtpBannerBatDau.Checked = false;
            }

            if (row.Cells["NgayKetThuc"].Value != null && row.Cells["NgayKetThuc"].Value != DBNull.Value)
            {
                dtpBannerKetThuc.Checked = true;
                dtpBannerKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
            }
            else
            {
                dtpBannerKetThuc.Checked = false;
            }

            SelectAdminInCombo(cboBannerAdmin, row.Cells["MaAdminTao"].Value);
        }

        private void dgvThongBao_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvThongBao.CurrentRow == null || dgvThongBao.CurrentRow.IsNewRow) return;
            var row = dgvThongBao.CurrentRow;
            txtMaThongBao.Text = row.Cells["MaThongBao"].Value?.ToString() ?? "";
            txtThongBaoTieuDe.Text = row.Cells["TieuDe"].Value?.ToString() ?? "";
            txtThongBaoNoiDung.Text = row.Cells["NoiDung"].Value?.ToString() ?? "";
            cboThongBaoLoai.SelectedItem = row.Cells["LoaiThongBao"].Value?.ToString() ?? "HeThong";
            chkThongBaoTrangChu.Checked = row.Cells["HienThiTrangChu"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["HienThiTrangChu"].Value);

            if (row.Cells["NgayHetHan"].Value != null && row.Cells["NgayHetHan"].Value != DBNull.Value)
            {
                dtpThongBaoHetHan.Checked = true;
                dtpThongBaoHetHan.Value = Convert.ToDateTime(row.Cells["NgayHetHan"].Value);
            }
            else
            {
                dtpThongBaoHetHan.Checked = false;
            }

            SelectAdminInCombo(cboThongBaoAdmin, row.Cells["MaAdminTao"].Value);
        }

        private static void SelectAdminInCombo(ComboBox combo, object? maAdminObj)
        {
            if (maAdminObj == null || maAdminObj == DBNull.Value) return;
            int ma = Convert.ToInt32(maAdminObj);
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is AdminItem item && item.MaNguoiDung == ma)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        private int? GetSelectedAdminId(ComboBox combo)
        {
            return combo.SelectedItem is AdminItem item ? item.MaNguoiDung : maAdminMacDinh;
        }

        private void btnChonAnh_Click(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn hình ảnh Banner",
                Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.webp;*.bmp)|*.jpg;*.jpeg;*.png;*.webp;*.bmp|Tất cả (*.*)|*.*"
            };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                txtBannerHinhAnh.Text = ofd.FileName;
            }
        }

        private async void txtBannerHinhAnh_TextChanged(object? sender, EventArgs e)
        {
            string path = txtBannerHinhAnh.Text.Trim();
            picBannerPreview.Image = null;
            if (string.IsNullOrEmpty(path)) return;

            try
            {
                string localPath = File.Exists(path)
                    ? path
                    : Path.Combine(Application.StartupPath, path);
                if (!File.Exists(localPath))
                {
                    localPath = Path.Combine(Application.StartupPath, "Images", Path.GetFileName(path));
                }

                if (File.Exists(localPath))
                {
                    using var fs = new FileStream(localPath, FileMode.Open, FileAccess.Read);
                    using var img = Image.FromStream(fs);
                    picBannerPreview.Image?.Dispose();
                    picBannerPreview.Image = new Bitmap(img);
                }
                else if (Uri.TryCreate(path, UriKind.Absolute, out var uri) &&
                         (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
                {
                    byte[] bytes = await _httpClient.GetByteArrayAsync(uri);
                    using var ms = new MemoryStream(bytes);
                    if (txtBannerHinhAnh.Text.Trim() == path)
                    {
                        picBannerPreview.Image = Image.FromStream(ms);
                    }
                }
            }
            catch
            {
                picBannerPreview.Image = null;
            }
        }

        private BannerDTO BuildBannerDto(int maBanner, int maAdmin) => new()
        {
            MaBanner = maBanner,
            TieuDe = txtBannerTieuDe.Text.Trim(),
            HinhAnh = txtBannerHinhAnh.Text.Trim(),
            ViTriHienThi = cboBannerViTri.SelectedItem?.ToString() ?? "TrangChu",
            ThuTuHienThi = (int)numBannerThuTu.Value,
            NgayBatDau = dtpBannerBatDau.Checked ? dtpBannerBatDau.Value : null,
            NgayKetThuc = dtpBannerKetThuc.Checked ? dtpBannerKetThuc.Value : null,
            TrangThai = chkBannerTrangThai.Checked,
            MaAdminTao = maAdmin
        };

        private void btnBannerThem_Click(object? sender, EventArgs e)
        {
            int? maAdmin = GetSelectedAdminId(cboBannerAdmin);
            if (!maAdmin.HasValue || maAdmin.Value <= 0)
            {
                MessageBox.Show("Chưa có tài khoản Admin hoạt động trong CSDL để tạo Banner!", "Thiếu Admin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (bannerBLL.ThemBanner(BuildBannerDto(0, maAdmin.Value), out string thongBao))
                {
                    LoadBanners();
                    ClearBannerInputs();
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm Banner:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBannerSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBanner.Text, out int maBanner))
            {
                MessageBox.Show("Vui lòng chọn Banner cần cập nhật!", "Chưa chọn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maAdmin = GetSelectedAdminId(cboBannerAdmin) ?? 0;
            try
            {
                if (bannerBLL.CapNhatBanner(BuildBannerDto(maBanner, maAdmin), out string thongBao))
                {
                    LoadBanners();
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật Banner:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBannerXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBanner.Text, out int maBanner))
            {
                MessageBox.Show("Vui lòng chọn Banner cần xóa!", "Chưa chọn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa Banner #{maBanner} không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                if (bannerBLL.XoaBanner(maBanner))
                {
                    LoadBanners();
                    ClearBannerInputs();
                    MessageBox.Show("Đã xóa Banner!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa Banner:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBannerBatTat_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaBanner.Text, out int maBanner))
            {
                MessageBox.Show("Vui lòng chọn Banner để ẩn/hiện!", "Chưa chọn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (bannerBLL.DoiTrangThaiBanner(maBanner, !chkBannerTrangThai.Checked))
                {
                    LoadBanners();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đổi trạng thái Banner:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBannerMoi_Click(object? sender, EventArgs e) => ClearBannerInputs();

        private void ClearBannerInputs()
        {
            txtMaBanner.Clear();
            txtBannerTieuDe.Clear();
            txtBannerHinhAnh.Clear();
            picBannerPreview.Image = null;
            cboBannerViTri.SelectedIndex = 0;
            numBannerThuTu.Value = 0;
            dtpBannerBatDau.Checked = false;
            dtpBannerKetThuc.Checked = false;
            chkBannerTrangThai.Checked = true;
            txtBannerTieuDe.Focus();
        }

        private ThongBaoDTO BuildThongBaoDto(int maTB, int maAdmin) => new()
        {
            MaThongBao = maTB,
            TieuDe = txtThongBaoTieuDe.Text.Trim(),
            NoiDung = txtThongBaoNoiDung.Text.Trim(),
            LoaiThongBao = cboThongBaoLoai.SelectedItem?.ToString() ?? "HeThong",
            HienThiTrangChu = chkThongBaoTrangChu.Checked,
            MaAdminTao = maAdmin,
            NgayHetHan = dtpThongBaoHetHan.Checked ? dtpThongBaoHetHan.Value : null
        };

        private void btnThongBaoThem_Click(object? sender, EventArgs e)
        {
            int? maAdmin = GetSelectedAdminId(cboThongBaoAdmin);
            if (!maAdmin.HasValue || maAdmin.Value <= 0)
            {
                MessageBox.Show("Chưa có tài khoản Admin hoạt động trong CSDL để tạo Thông báo!", "Thiếu Admin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (thongBaoBLL.ThemThongBao(BuildThongBaoDto(0, maAdmin.Value), out string thongBao))
                {
                    LoadThongBao();
                    ClearThongBaoInputs();
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm Thông báo:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongBaoSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaThongBao.Text, out int maTB))
            {
                MessageBox.Show("Vui lòng chọn Thông báo cần cập nhật!", "Chưa chọn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maAdmin = GetSelectedAdminId(cboThongBaoAdmin) ?? 0;
            try
            {
                if (thongBaoBLL.CapNhatThongBao(BuildThongBaoDto(maTB, maAdmin), out string thongBao))
                {
                    LoadThongBao();
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật Thông báo:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongBaoXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaThongBao.Text, out int maTB))
            {
                MessageBox.Show("Vui lòng chọn Thông báo cần xóa!", "Chưa chọn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa Thông báo #{maTB} không?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                if (thongBaoBLL.XoaThongBao(maTB))
                {
                    LoadThongBao();
                    ClearThongBaoInputs();
                    MessageBox.Show("Đã xóa Thông báo!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa Thông báo:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongBaoGhim_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaThongBao.Text, out int maTB))
            {
                MessageBox.Show("Vui lòng chọn Thông báo để ghim/bỏ ghim!", "Chưa chọn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (thongBaoBLL.DoiGhimTrangChu(maTB, !chkThongBaoTrangChu.Checked))
                {
                    LoadThongBao();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật ghim trang chủ:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThongBaoMoi_Click(object? sender, EventArgs e) => ClearThongBaoInputs();

        private void ClearThongBaoInputs()
        {
            txtMaThongBao.Clear();
            txtThongBaoTieuDe.Clear();
            txtThongBaoNoiDung.Clear();
            cboThongBaoLoai.SelectedIndex = 0;
            chkThongBaoTrangChu.Checked = false;
            dtpThongBaoHetHan.Checked = false;
            txtThongBaoTieuDe.Focus();
        }

        private void btnKetNoiDB_Click(object? sender, EventArgs e) => LoadAllData();

        private void btnLamMoiTatCa_Click(object? sender, EventArgs e) => LoadAllData();

        private void txtBannerTim_TextChanged(object? sender, EventArgs e) => ApplyBannerFilter();

        private void cboBannerLocViTri_SelectedIndexChanged(object? sender, EventArgs e) => ApplyBannerFilter();

        private void cboBannerLocTrangThai_SelectedIndexChanged(object? sender, EventArgs e) => ApplyBannerFilter();

        private void btnBannerTim_Click(object? sender, EventArgs e) => ApplyBannerFilter();

        private void txtThongBaoTim_TextChanged(object? sender, EventArgs e) => ApplyThongBaoFilter();

        private void cboThongBaoLocLoai_SelectedIndexChanged(object? sender, EventArgs e) => ApplyThongBaoFilter();

        private void chkThongBaoLocTrangChu_CheckedChanged(object? sender, EventArgs e) => ApplyThongBaoFilter();

        private void btnThongBaoTim_Click(object? sender, EventArgs e) => ApplyThongBaoFilter();
    }
}
