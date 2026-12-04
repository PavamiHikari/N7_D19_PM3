using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmQuanLyCauHinh : Form
    {
        private sealed class AdminItem
        {
            public int MaNguoiDung { get; set; }
            public string TenHienThi { get; set; } = string.Empty;
            public override string ToString() => TenHienThi;
        }

        private static readonly CauHinhDTO[] DefaultConfigs =
        {
            new() { TenCauHinh = "TenWebsite", ThietLap = "Đọc Giả Toàn Trí", NhomCauHinh = "Web", MoTa = "Tên hiển thị chính thức của website" },
            new() { TenCauHinh = "MoTaWebsite", ThietLap = "Nền tảng đọc truyện và sáng tác truyện trực tuyến", NhomCauHinh = "Web", MoTa = "Mô tả ngắn / slogan hiển thị ở trang chủ" },
            new() { TenCauHinh = "EmailLienHe", ThietLap = "hotro@docgiatoantri.vn", NhomCauHinh = "Chung", MoTa = "Email liên hệ hỗ trợ người dùng và tác giả" },
            new() { TenCauHinh = "SoTruyenMoiTrang", ThietLap = "20", NhomCauHinh = "Web", MoTa = "Số lượng truyện hiển thị trên mỗi trang danh sách" },
            new() { TenCauHinh = "GioiHanChuongMoiNgay", ThietLap = "10", NhomCauHinh = "Giới Hạn", MoTa = "Số chương tối đa một tác giả được đăng trong 1 ngày" },
            new() { TenCauHinh = "DoDaiToiThieuChuong", ThietLap = "500", NhomCauHinh = "Giới Hạn", MoTa = "Số ký tự tối thiểu cho mỗi chương truyện" },
            new() { TenCauHinh = "KichThuocAnhBiaToiDaMB", ThietLap = "5", NhomCauHinh = "Giới Hạn", MoTa = "Dung lượng ảnh bìa tối đa cho phép (MB)" },
            new() { TenCauHinh = "KiemDuyetTruocKhiXuatBan", ThietLap = "true", NhomCauHinh = "Quy Định", MoTa = "Bắt buộc Admin duyệt truyện mới trước khi hiển thị" },
            new() { TenCauHinh = "TuKhoaCam", ThietLap = "spam, lừa đảo, cá độ, phản cảm", NhomCauHinh = "Quy Định", MoTa = "Danh sách từ khóa bị chặn trong nội dung & bình luận" },
            new() { TenCauHinh = "NoiDungQuyDinh", ThietLap = "Không đăng nội dung vi phạm pháp luật, bản quyền hoặc kích động thù địch.", NhomCauHinh = "Quy Định", MoTa = "Quy định chung dành cho tác giả và độc giả" },
            new() { TenCauHinh = "TrangThaiHeThong", ThietLap = "HoatDong", NhomCauHinh = "Trạng Thái", MoTa = "Trạng thái hoạt động hiện tại: HoatDong / BaoTri / TamNgung" },
            new() { TenCauHinh = "ChoPhepDangKy", ThietLap = "true", NhomCauHinh = "Trạng Thái", MoTa = "Cho phép đăng ký tài khoản mới" },
            new() { TenCauHinh = "ChoPhepBinhLuan", ThietLap = "true", NhomCauHinh = "Trạng Thái", MoTa = "Cho phép bình luận dưới truyện và chương" },
            new() { TenCauHinh = "ThongBaoBaoTri", ThietLap = "Hệ thống đang bảo trì nâng cấp, vui lòng quay lại sau ít phút.", NhomCauHinh = "Trạng Thái", MoTa = "Thông báo hiển thị khi hệ thống chuyển sang chế độ bảo trì" }
        };

        private readonly CauHinhBLL cauHinhBLL = new CauHinhBLL();
        private readonly int? maAdminMacDinh;
        private DataTable _cauHinhTable = new();

        public frmQuanLyCauHinh(int? currentAdminId = null)
        {
            InitializeComponent();
            maAdminMacDinh = currentAdminId;
            btnKetNoiDB.Visible = false;
            ConfigureGrid();
        }

        private void frmQuanLyCauHinh_Load(object? sender, EventArgs e)
        {
            cboNhomCauHinh.SelectedIndex = 0;
            cboLocNhom.SelectedIndex = 0;
            cboTrangThaiHT.SelectedIndex = 0;
            LoadAllData();
        }

        private void ConfigureGrid()
        {
            dgvCauHinh.EnableHeadersVisualStyles = false;
            dgvCauHinh.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvCauHinh.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCauHinh.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvCauHinh.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvCauHinh.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvCauHinh.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dgvCauHinh.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvCauHinh.RowTemplate.Height = 30;
        }

        private void LoadAllData()
        {
            if (cauHinhBLL.KiemTraKetNoi(out string thongBao))
            {
                lblDbStatus.Text = "● " + thongBao;
                lblDbStatus.ForeColor = Color.FromArgb(74, 222, 128);
                LoadAdmins();
                LoadCauHinh();
            }
            else
            {
                lblDbStatus.Text = "● Lỗi kết nối CSDL!";
                lblDbStatus.ForeColor = Color.FromArgb(248, 113, 113);
                MessageBox.Show(thongBao, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SyncQuickSettingsFromTable();
        }

        private void LoadAdmins()
        {
            var admins = new List<AdminItem>();
            DataTable dt = cauHinhBLL.LayDanhSachAdmin();
            foreach (DataRow row in dt.Rows)
            {
                admins.Add(new AdminItem
                {
                    MaNguoiDung = Convert.ToInt32(row["MaNguoiDung"]),
                    TenHienThi = $"{row["MaNguoiDung"]} - {row["TenNguoiDung"]} ({row["TenDangNhap"]})"
                });
            }

            if (admins.Count == 0)
            {
                admins.Add(new AdminItem { MaNguoiDung = 1, TenHienThi = "1 - Quản trị viên (admin)" });
            }

            cboAdminNhanh.Items.Clear();
            cboAdminChiTiet.Items.Clear();
            foreach (var a in admins)
            {
                cboAdminNhanh.Items.Add(a);
                cboAdminChiTiet.Items.Add(a);
            }
            SelectDefaultAdmin(cboAdminNhanh);
            SelectDefaultAdmin(cboAdminChiTiet);
        }

        private void SelectDefaultAdmin(ComboBox combo)
        {
            if (maAdminMacDinh.HasValue)
            {
                for (int i = 0; i < combo.Items.Count; i++)
                {
                    if (combo.Items[i] is AdminItem item && item.MaNguoiDung == maAdminMacDinh.Value)
                    {
                        combo.SelectedIndex = i;
                        return;
                    }
                }
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        }

        private void LoadCauHinh()
        {
            _cauHinhTable = cauHinhBLL.LayDanhSachCauHinh();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (_cauHinhTable.Columns.Count == 0) return;

            var dv = _cauHinhTable.DefaultView;
            var filters = new List<string>();

            string kw = txtTimKiem.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(kw))
            {
                filters.Add($"(TenCauHinh LIKE '%{kw}%' OR MoTa LIKE '%{kw}%' OR ThietLap LIKE '%{kw}%')");
            }

            string nhom = cboLocNhom.SelectedItem?.ToString() ?? "Tất cả";
            if (nhom != "Tất cả")
            {
                filters.Add($"NhomCauHinh = '{nhom}'");
            }

            dv.RowFilter = string.Join(" AND ", filters);
            dgvCauHinh.DataSource = dv;

            SetCol("MaCauHinh", "Mã", 45);
            SetCol("TenCauHinh", "Tên cấu hình", 150);
            SetCol("ThietLap", "Giá trị thiết lập", 180);
            SetCol("NhomCauHinh", "Nhóm", 85);
            SetCol("MoTa", "Mô tả", 200);
            SetCol("MaAdminCapNhat", "MaAdmin", 40, false);
            SetCol("TenAdminCapNhat", "Admin cập nhật", 110);
            SetCol("NgayCapNhat", "Ngày cập nhật", 115);
        }

        private void SetCol(string name, string header, int fillWeight, bool visible = true)
        {
            var col = dgvCauHinh.Columns[name];
            if (col == null) return;
            col.HeaderText = header;
            col.FillWeight = fillWeight;
            col.Visible = visible;
        }

        private string GetConfigValue(string key, string fallback)
        {
            var row = _cauHinhTable.AsEnumerable()
                .FirstOrDefault(r => string.Equals(r.Field<string>("TenCauHinh"), key, StringComparison.OrdinalIgnoreCase));
            return row?["ThietLap"]?.ToString() ?? fallback;
        }

        private void SyncQuickSettingsFromTable()
        {
            txtTenWebsite.Text = GetConfigValue("TenWebsite", "Đọc Giả Toàn Trí");
            txtMoTaWebsite.Text = GetConfigValue("MoTaWebsite", "Nền tảng đọc truyện và sáng tác truyện trực tuyến");
            txtEmailLienHe.Text = GetConfigValue("EmailLienHe", "hotro@docgiatoantri.vn");

            if (int.TryParse(GetConfigValue("SoTruyenMoiTrang", "20"), out int soTruyen))
                numSoTruyenTrang.Value = Math.Clamp(soTruyen, (int)numSoTruyenTrang.Minimum, (int)numSoTruyenTrang.Maximum);

            if (int.TryParse(GetConfigValue("GioiHanChuongMoiNgay", "10"), out int ghChuong))
                numGioiHanChuong.Value = Math.Clamp(ghChuong, (int)numGioiHanChuong.Minimum, (int)numGioiHanChuong.Maximum);

            if (int.TryParse(GetConfigValue("DoDaiToiThieuChuong", "500"), out int doDai))
                numDoDaiToiThieu.Value = Math.Clamp(doDai, (int)numDoDaiToiThieu.Minimum, (int)numDoDaiToiThieu.Maximum);

            if (int.TryParse(GetConfigValue("KichThuocAnhBiaToiDaMB", "5"), out int anhMax))
                numKichThuocAnh.Value = Math.Clamp(anhMax, (int)numKichThuocAnh.Minimum, (int)numKichThuocAnh.Maximum);

            chkKiemDuyetTruoc.Checked = !string.Equals(GetConfigValue("KiemDuyetTruocKhiXuatBan", "true"), "false", StringComparison.OrdinalIgnoreCase);
            txtTuKhoaCam.Text = GetConfigValue("TuKhoaCam", "spam, lừa đảo, cá độ, phản cảm");
            txtNoiDungQuyDinh.Text = GetConfigValue("NoiDungQuyDinh", "Không đăng nội dung vi phạm pháp luật, bản quyền hoặc kích động thù địch.");

            string tt = GetConfigValue("TrangThaiHeThong", "HoatDong");
            cboTrangThaiHT.SelectedItem = cboTrangThaiHT.Items.Contains(tt) ? tt : "HoatDong";

            chkChoPhepDangKy.Checked = !string.Equals(GetConfigValue("ChoPhepDangKy", "true"), "false", StringComparison.OrdinalIgnoreCase);
            chkChoPhepBinhLuan.Checked = !string.Equals(GetConfigValue("ChoPhepBinhLuan", "true"), "false", StringComparison.OrdinalIgnoreCase);
            txtThongBaoBaoTri.Text = GetConfigValue("ThongBaoBaoTri", "Hệ thống đang bảo trì nâng cấp, vui lòng quay lại sau ít phút.");
        }

        private void dgvCauHinh_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvCauHinh.CurrentRow == null || dgvCauHinh.CurrentRow.IsNewRow) return;
            var row = dgvCauHinh.CurrentRow;
            txtMaCauHinh.Text = row.Cells["MaCauHinh"].Value?.ToString() ?? "";
            txtTenCauHinh.Text = row.Cells["TenCauHinh"].Value?.ToString() ?? "";
            txtThietLap.Text = row.Cells["ThietLap"].Value?.ToString() ?? "";
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString() ?? "";

            string nhom = row.Cells["NhomCauHinh"].Value?.ToString() ?? "Chung";
            cboNhomCauHinh.SelectedItem = cboNhomCauHinh.Items.Contains(nhom) ? nhom : "Chung";

            if (row.Cells["MaAdminCapNhat"].Value != null && row.Cells["MaAdminCapNhat"].Value != DBNull.Value)
            {
                int maAdmin = Convert.ToInt32(row.Cells["MaAdminCapNhat"].Value);
                for (int i = 0; i < cboAdminChiTiet.Items.Count; i++)
                {
                    if (cboAdminChiTiet.Items[i] is AdminItem item && item.MaNguoiDung == maAdmin)
                    {
                        cboAdminChiTiet.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private int GetAdminId(ComboBox combo) => combo.SelectedItem is AdminItem item ? item.MaNguoiDung : (maAdminMacDinh ?? 1);

        private void btnLuuNhanh_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenWebsite.Text))
            {
                MessageBox.Show("Tên website không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenWebsite.Focus();
                return;
            }

            int maAdmin = GetAdminId(cboAdminNhanh);
            var items = new[]
            {
                new CauHinhDTO { TenCauHinh = "TenWebsite", ThietLap = txtTenWebsite.Text.Trim(), NhomCauHinh = "Web", MoTa = "Tên hiển thị chính thức của website", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "MoTaWebsite", ThietLap = txtMoTaWebsite.Text.Trim(), NhomCauHinh = "Web", MoTa = "Mô tả ngắn / slogan hiển thị ở trang chủ", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "EmailLienHe", ThietLap = txtEmailLienHe.Text.Trim(), NhomCauHinh = "Chung", MoTa = "Email liên hệ hỗ trợ người dùng và tác giả", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "SoTruyenMoiTrang", ThietLap = numSoTruyenTrang.Value.ToString(), NhomCauHinh = "Web", MoTa = "Số lượng truyện hiển thị trên mỗi trang danh sách", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "GioiHanChuongMoiNgay", ThietLap = numGioiHanChuong.Value.ToString(), NhomCauHinh = "Giới Hạn", MoTa = "Số chương tối đa một tác giả được đăng trong 1 ngày", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "DoDaiToiThieuChuong", ThietLap = numDoDaiToiThieu.Value.ToString(), NhomCauHinh = "Giới Hạn", MoTa = "Số ký tự tối thiểu cho mỗi chương truyện", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "KichThuocAnhBiaToiDaMB", ThietLap = numKichThuocAnh.Value.ToString(), NhomCauHinh = "Giới Hạn", MoTa = "Dung lượng ảnh bìa tối đa cho phép (MB)", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "KiemDuyetTruocKhiXuatBan", ThietLap = chkKiemDuyetTruoc.Checked ? "true" : "false", NhomCauHinh = "Quy Định", MoTa = "Bắt buộc Admin duyệt truyện mới trước khi hiển thị", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "TuKhoaCam", ThietLap = txtTuKhoaCam.Text.Trim(), NhomCauHinh = "Quy Định", MoTa = "Danh sách từ khóa bị chặn trong nội dung & bình luận", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "NoiDungQuyDinh", ThietLap = txtNoiDungQuyDinh.Text.Trim(), NhomCauHinh = "Quy Định", MoTa = "Quy định chung dành cho tác giả và độc giả", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "TrangThaiHeThong", ThietLap = cboTrangThaiHT.SelectedItem?.ToString() ?? "HoatDong", NhomCauHinh = "Trạng Thái", MoTa = "Trạng thái hoạt động hiện tại: HoatDong / BaoTri / TamNgung", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "ChoPhepDangKy", ThietLap = chkChoPhepDangKy.Checked ? "true" : "false", NhomCauHinh = "Trạng Thái", MoTa = "Cho phép đăng ký tài khoản mới", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "ChoPhepBinhLuan", ThietLap = chkChoPhepBinhLuan.Checked ? "true" : "false", NhomCauHinh = "Trạng Thái", MoTa = "Cho phép bình luận dưới truyện và chương", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "ThongBaoBaoTri", ThietLap = txtThongBaoBaoTri.Text.Trim(), NhomCauHinh = "Trạng Thái", MoTa = "Thông báo hiển thị khi hệ thống chuyển sang chế độ bảo trì", MaAdminCapNhat = maAdmin }
            };

            try
            {
                cauHinhBLL.LuuNhieuCauHinh(items);
                LoadCauHinh();
                MessageBox.Show("Đã lưu toàn bộ cấu hình nhanh hệ thống!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu cấu hình:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoiTaoMacDinh_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Khôi phục các tham số cấu hình về giá trị mặc định?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int maAdmin = GetAdminId(cboAdminNhanh);
            try
            {
                var list = DefaultConfigs.Select(c => new CauHinhDTO
                {
                    TenCauHinh = c.TenCauHinh,
                    ThietLap = c.ThietLap,
                    NhomCauHinh = c.NhomCauHinh,
                    MoTa = c.MoTa,
                    MaAdminCapNhat = maAdmin
                });
                cauHinhBLL.LuuNhieuCauHinh(list);
                LoadCauHinh();
                SyncQuickSettingsFromTable();

                MessageBox.Show("Đã khôi phục cấu hình mặc định!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khôi phục mặc định:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private CauHinhDTO BuildDetailDto(int maCH = 0) => new()
        {
            MaCauHinh = maCH,
            TenCauHinh = txtTenCauHinh.Text.Trim(),
            ThietLap = txtThietLap.Text.Trim(),
            NhomCauHinh = cboNhomCauHinh.SelectedItem?.ToString() ?? "Chung",
            MoTa = txtMoTa.Text.Trim(),
            MaAdminCapNhat = GetAdminId(cboAdminChiTiet)
        };

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cauHinhBLL.ThemCauHinh(BuildDetailDto(), out string thongBao))
                {
                    LoadCauHinh();
                    SyncQuickSettingsFromTable();
                    ClearDetailInputs();
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm cấu hình:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaCauHinh.Text, out int maCH))
            {
                MessageBox.Show("Vui lòng chọn cấu hình cần cập nhật!", "Chưa chọn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (cauHinhBLL.CapNhatCauHinh(BuildDetailDto(maCH), out string thongBao))
                {
                    LoadCauHinh();
                    SyncQuickSettingsFromTable();
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật cấu hình:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaCauHinh.Text, out int maCH))
            {
                MessageBox.Show("Vui lòng chọn cấu hình cần xóa!", "Chưa chọn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa cấu hình #{maCH}?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                if (cauHinhBLL.XoaCauHinh(maCH))
                {
                    LoadCauHinh();
                    ClearDetailInputs();
                    MessageBox.Show("Đã xóa cấu hình!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa cấu hình:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMoi_Click(object? sender, EventArgs e) => ClearDetailInputs();

        private void ClearDetailInputs()
        {
            txtMaCauHinh.Clear();
            txtTenCauHinh.Clear();
            txtThietLap.Clear();
            txtMoTa.Clear();
            cboNhomCauHinh.SelectedIndex = 0;
            txtTenCauHinh.Focus();
        }

        private void btnKetNoiDB_Click(object? sender, EventArgs e) => LoadAllData();

        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => ApplyFilter();

        private void cboLocNhom_SelectedIndexChanged(object? sender, EventArgs e) => ApplyFilter();

        private void btnLamMoi_Click(object? sender, EventArgs e) => LoadAllData();
    }
}
