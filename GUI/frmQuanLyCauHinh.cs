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
            SetCol("TenCauHinh", "Tên cấu hình", 145);
            SetCol("ThietLap", "Giá trị thiết lập", 170);
            SetCol("GiaTriMacDinh", "Giá trị mặc định", 140);
            SetCol("NhomCauHinh", "Nhóm", 80);
            SetCol("MoTa", "Mô tả", 190);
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

        private string GetConfigValue(string key)
        {
            var row = _cauHinhTable.AsEnumerable()
                .FirstOrDefault(r => string.Equals(r.Field<string>("TenCauHinh"), key, StringComparison.OrdinalIgnoreCase));
            return row?["ThietLap"] == DBNull.Value ? string.Empty : (row?["ThietLap"]?.ToString() ?? string.Empty);
        }

        private void SyncQuickSettingsFromTable()
        {
            txtTenWebsite.Text = GetConfigValue("TenWebsite");
            txtMoTaWebsite.Text = GetConfigValue("MoTaWebsite");
            txtEmailLienHe.Text = GetConfigValue("EmailLienHe");

            numSoTruyenTrang.Value = int.TryParse(GetConfigValue("SoTruyenMoiTrang"), out int soTruyen)
                ? Math.Clamp(soTruyen, (int)numSoTruyenTrang.Minimum, (int)numSoTruyenTrang.Maximum)
                : numSoTruyenTrang.Minimum;

            numGioiHanChuong.Value = int.TryParse(GetConfigValue("GioiHanChuongMoiNgay"), out int ghChuong)
                ? Math.Clamp(ghChuong, (int)numGioiHanChuong.Minimum, (int)numGioiHanChuong.Maximum)
                : numGioiHanChuong.Minimum;

            numDoDaiToiThieu.Value = int.TryParse(GetConfigValue("DoDaiToiThieuChuong"), out int doDai)
                ? Math.Clamp(doDai, (int)numDoDaiToiThieu.Minimum, (int)numDoDaiToiThieu.Maximum)
                : numDoDaiToiThieu.Minimum;

            numKichThuocAnh.Value = int.TryParse(GetConfigValue("KichThuocAnhBiaToiDaMB"), out int anhMax)
                ? Math.Clamp(anhMax, (int)numKichThuocAnh.Minimum, (int)numKichThuocAnh.Maximum)
                : numKichThuocAnh.Minimum;

            chkKiemDuyetTruoc.Checked = string.Equals(GetConfigValue("KiemDuyetTruocKhiXuatBan"), "true", StringComparison.OrdinalIgnoreCase);
            txtTuKhoaCam.Text = GetConfigValue("TuKhoaCam");
            txtNoiDungQuyDinh.Text = GetConfigValue("NoiDungQuyDinh");

            string tt = GetConfigValue("TrangThaiHeThong");
            if (cboTrangThaiHT.Items.Contains(tt))
            {
                cboTrangThaiHT.SelectedItem = tt;
            }
            else if (cboTrangThaiHT.Items.Count > 0)
            {
                cboTrangThaiHT.SelectedIndex = 0;
            }

            chkChoPhepDangKy.Checked = string.Equals(GetConfigValue("ChoPhepDangKy"), "true", StringComparison.OrdinalIgnoreCase);
            chkChoPhepBinhLuan.Checked = string.Equals(GetConfigValue("ChoPhepBinhLuan"), "true", StringComparison.OrdinalIgnoreCase);
            txtThongBaoBaoTri.Text = GetConfigValue("ThongBaoBaoTri");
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

        private int? GetAdminId(ComboBox combo) => combo.SelectedItem is AdminItem item ? item.MaNguoiDung : maAdminMacDinh;

        private void btnLuuNhanh_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenWebsite.Text))
            {
                MessageBox.Show("Tên website không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenWebsite.Focus();
                return;
            }

            int? maAdmin = GetAdminId(cboAdminNhanh);
            if (!maAdmin.HasValue || maAdmin.Value <= 0)
            {
                MessageBox.Show("Chưa có tài khoản Admin hoạt động trong CSDL để lưu cấu hình!", "Thiếu Admin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var items = new[]
            {
                new CauHinhDTO { TenCauHinh = "TenWebsite", ThietLap = txtTenWebsite.Text.Trim(), NhomCauHinh = "Web", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "MoTaWebsite", ThietLap = txtMoTaWebsite.Text.Trim(), NhomCauHinh = "Web", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "EmailLienHe", ThietLap = txtEmailLienHe.Text.Trim(), NhomCauHinh = "Chung", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "SoTruyenMoiTrang", ThietLap = numSoTruyenTrang.Value.ToString(), NhomCauHinh = "Web", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "GioiHanChuongMoiNgay", ThietLap = numGioiHanChuong.Value.ToString(), NhomCauHinh = "Giới Hạn", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "DoDaiToiThieuChuong", ThietLap = numDoDaiToiThieu.Value.ToString(), NhomCauHinh = "Giới Hạn", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "KichThuocAnhBiaToiDaMB", ThietLap = numKichThuocAnh.Value.ToString(), NhomCauHinh = "Giới Hạn", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "KiemDuyetTruocKhiXuatBan", ThietLap = chkKiemDuyetTruoc.Checked ? "true" : "false", NhomCauHinh = "Quy Định", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "TuKhoaCam", ThietLap = txtTuKhoaCam.Text.Trim(), NhomCauHinh = "Quy Định", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "NoiDungQuyDinh", ThietLap = txtNoiDungQuyDinh.Text.Trim(), NhomCauHinh = "Quy Định", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "TrangThaiHeThong", ThietLap = cboTrangThaiHT.SelectedItem?.ToString() ?? "HoatDong", NhomCauHinh = "Trạng Thái", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "ChoPhepDangKy", ThietLap = chkChoPhepDangKy.Checked ? "true" : "false", NhomCauHinh = "Trạng Thái", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "ChoPhepBinhLuan", ThietLap = chkChoPhepBinhLuan.Checked ? "true" : "false", NhomCauHinh = "Trạng Thái", MaAdminCapNhat = maAdmin },
                new CauHinhDTO { TenCauHinh = "ThongBaoBaoTri", ThietLap = txtThongBaoBaoTri.Text.Trim(), NhomCauHinh = "Trạng Thái", MaAdminCapNhat = maAdmin }
            };

            try
            {
                cauHinhBLL.LuuNhieuCauHinh(items);
                LoadCauHinh();
                MessageBox.Show("Đã lưu toàn bộ cấu hình nhanh vào CSDL!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu cấu hình:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoiTaoMacDinh_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Khôi phục các tham số cấu hình về giá trị mặc định lưu trong CSDL?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int? maAdmin = GetAdminId(cboAdminNhanh);
            if (!maAdmin.HasValue || maAdmin.Value <= 0)
            {
                MessageBox.Show("Chưa có tài khoản Admin hoạt động trong CSDL!", "Thiếu Admin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int soDong = cauHinhBLL.KhoiPhucMacDinh(maAdmin.Value);
                LoadCauHinh();
                SyncQuickSettingsFromTable();

                if (soDong > 0)
                {
                    MessageBox.Show($"Đã khôi phục {soDong} tham số cấu hình từ giá trị mặc định trong CSDL!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Chưa có tham số cấu hình nào khai báo giá trị mặc định (GiaTriMacDinh) trong CSDL!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khôi phục mặc định:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private CauHinhDTO BuildDetailDto(int maCH, int? maAdmin) => new()
        {
            MaCauHinh = maCH,
            TenCauHinh = txtTenCauHinh.Text.Trim(),
            ThietLap = txtThietLap.Text.Trim(),
            NhomCauHinh = cboNhomCauHinh.SelectedItem?.ToString() ?? "Chung",
            MoTa = txtMoTa.Text.Trim(),
            MaAdminCapNhat = maAdmin
        };

        private void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (cauHinhBLL.ThemCauHinh(BuildDetailDto(0, GetAdminId(cboAdminChiTiet)), out string thongBao))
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
                if (cauHinhBLL.CapNhatCauHinh(BuildDetailDto(maCH, GetAdminId(cboAdminChiTiet)), out string thongBao))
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
                    SyncQuickSettingsFromTable();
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
