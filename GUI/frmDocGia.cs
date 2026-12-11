using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmDocGia : Form
    {
        private readonly NguoiDungBLL bll = new NguoiDungBLL();
        private readonly int currentAdminId;

        private bool isShowPasswordHD = false;
        private bool isShowPasswordBK = false;

        public frmDocGia() : this(0)
        {
        }

        public frmDocGia(int maAdminHienTai)
        {
            InitializeComponent();
            //currentAdminId = maAdminHienTai > 0 ? maAdminHienTai : AdminSession.CurrentAdminId;
            RegisterEvents();
        }

        private void RegisterEvents()
        {
            this.Load += FrmDocGia_Load;
            tabDocGiaSub.SelectedIndexChanged += TabDocGiaSub_SelectedIndexChanged;

            // --- TAB HOẠT ĐỘNG ---
            btnTimKiem_HD.Click += (s, e) => LoadDataHoatDong();
            txtTimKiem_HD.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadDataHoatDong(); };
            dgvDocGiaHoatDong.CellClick += DgvDocGiaHoatDong_CellClick;
            dgvDocGiaHoatDong.CellFormatting += DgvDocGiaHoatDong_CellFormatting;

            btnHienMK_HD.Click += BtnHienMK_HD_Click;
            btnChonAnh_HD.Click += (s, e) => ChonAnhDaiDien(txtAnh_HD, picAvatar_HD);
            btnCapNhat_HD.Click += BtnCapNhat_HD_Click;
            btnKhoa_HD.Click += BtnKhoa_HD_Click;
            btnXoa_HD.Click += BtnXoa_HD_Click;
            btnNhapMoi_HD.Click += (s, e) => ClearFormHD();

            // --- TAB BỊ KHÓA ---
            btnTimKiem_BK.Click += (s, e) => LoadDataBiKhoa();
            txtTimKiem_BK.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoadDataBiKhoa(); };
            dgvDocGiaBiKhoa.CellClick += DgvDocGiaBiKhoa_CellClick;
            dgvDocGiaBiKhoa.CellFormatting += DgvDocGiaBiKhoa_CellFormatting;

            btnHienMK_BK.Click += BtnHienMK_BK_Click;
            btnChonAnh_BK.Click += (s, e) => ChonAnhDaiDien(txtAnh_BK, picAvatar_BK);
            btnCapNhat_BK.Click += BtnCapNhat_BK_Click;
            btnMoKhoa_BK.Click += BtnMoKhoa_BK_Click;
            btnXoa_BK.Click += BtnXoa_BK_Click;
            btnNhapMoi_BK.Click += (s, e) => ClearFormBK();
        }

        private void FrmDocGia_Load(object sender, EventArgs e)
        {
            LoadDataHoatDong();
            LoadDataBiKhoa();
            ClearFormHD();
            ClearFormBK();
        }

        private void TabDocGiaSub_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabDocGiaSub.SelectedTab == tpDocGiaHoatDong)
                LoadDataHoatDong();
            else
                LoadDataBiKhoa();
        }

        #region Load & Format DataGridView

        public void LoadData()
        {
            LoadDataHoatDong();
            LoadDataBiKhoa();
        }

        private void LoadDataHoatDong()
        {
            try
            {
                DataTable dt = bll.GetDocGiaHoatDong(txtTimKiem_HD.Text);
                dgvDocGiaHoatDong.DataSource = dt;
                FormatGridColumns(dgvDocGiaHoatDong);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối/tải dữ liệu Hoạt động:\n" + ex.Message,
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDataBiKhoa()
        {
            try
            {
                DataTable dt = bll.GetDocGiaBiKhoa(txtTimKiem_BK.Text);
                dgvDocGiaBiKhoa.DataSource = dt;
                FormatGridColumns(dgvDocGiaBiKhoa);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối/tải dữ liệu Bị khóa:\n" + ex.Message,
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatGridColumns(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;

            if (dgv.Columns.Contains("MaNguoiDung"))
            {
                dgv.Columns["MaNguoiDung"].HeaderText = "Mã TK";
                dgv.Columns["MaNguoiDung"].FillWeight = 55;
            }
            if (dgv.Columns.Contains("TenDangNhap"))
            {
                dgv.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                dgv.Columns["TenDangNhap"].FillWeight = 90;
            }
            if (dgv.Columns.Contains("MatKhau"))
            {
                dgv.Columns["MatKhau"].HeaderText = "Mật khẩu";
                dgv.Columns["MatKhau"].FillWeight = 80;
            }
            if (dgv.Columns.Contains("TenNguoiDung"))
            {
                dgv.Columns["TenNguoiDung"].HeaderText = "Họ và tên";
                dgv.Columns["TenNguoiDung"].FillWeight = 120;
            }
            if (dgv.Columns.Contains("TenVaiTro"))
            {
                dgv.Columns["TenVaiTro"].HeaderText = "Vai trò";
                dgv.Columns["TenVaiTro"].FillWeight = 65;
            }
            if (dgv.Columns.Contains("TrangThai"))
            {
                dgv.Columns["TrangThai"].HeaderText = "Trạng thái";
                dgv.Columns["TrangThai"].FillWeight = 70;
            }
            if (dgv.Columns.Contains("NgayTao"))
            {
                dgv.Columns["NgayTao"].HeaderText = "Ngày tạo";
                dgv.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgv.Columns["NgayTao"].FillWeight = 75;
            }
            if (dgv.Columns.Contains("LanDangNhapCuoi"))
            {
                dgv.Columns["LanDangNhapCuoi"].HeaderText = "Đăng nhập cuối";
                dgv.Columns["LanDangNhapCuoi"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgv.Columns["LanDangNhapCuoi"].FillWeight = 95;
            }
            if (dgv.Columns.Contains("AnhDaiDien"))
            {
                dgv.Columns["AnhDaiDien"].Visible = false;
            }
        }

        private void DgvDocGiaHoatDong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDocGiaHoatDong.Columns[e.ColumnIndex].Name == "MatKhau" && e.Value != null && !isShowPasswordHD)
            {
                e.Value = new string('●', e.Value.ToString().Length);
                e.FormattingApplied = true;
            }
        }

        private void DgvDocGiaBiKhoa_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDocGiaBiKhoa.Columns[e.ColumnIndex].Name == "MatKhau" && e.Value != null && !isShowPasswordBK)
            {
                e.Value = new string('●', e.Value.ToString().Length);
                e.FormattingApplied = true;
            }
        }

        #endregion

        #region Ẩn / Hiện Mật khẩu & Chọn Ảnh

        private void BtnHienMK_HD_Click(object sender, EventArgs e)
        {
            isShowPasswordHD = !isShowPasswordHD;
            txtMatKhau_HD.UseSystemPasswordChar = !isShowPasswordHD;
            btnHienMK_HD.Text = isShowPasswordHD ? "Ẩn" : "Hiện";
            dgvDocGiaHoatDong.Refresh();
        }

        private void BtnHienMK_BK_Click(object sender, EventArgs e)
        {
            isShowPasswordBK = !isShowPasswordBK;
            txtMatKhau_BK.UseSystemPasswordChar = !isShowPasswordBK;
            btnHienMK_BK.Text = isShowPasswordBK ? "Ẩn" : "Hiện";
            dgvDocGiaBiKhoa.Refresh();
        }

        private void ChonAnhDaiDien(TextBox txtPath, PictureBox picBox)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh đại diện";
                ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtPath.Text = ofd.FileName;
                    LoadAvatarPreview(ofd.FileName, picBox);
                }
            }
        }

        private void LoadAvatarPreview(string path, PictureBox picBox)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        picBox.Image = Image.FromStream(fs);
                    }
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

        #region Tab Hoạt động - Sự kiện & CRUD

        private void DgvDocGiaHoatDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDocGiaHoatDong.Rows[e.RowIndex];
            txtMaND_HD.Text = row.Cells["MaNguoiDung"].Value?.ToString();
            txtTenDN_HD.Text = row.Cells["TenDangNhap"].Value?.ToString();
            txtTenND_HD.Text = row.Cells["TenNguoiDung"].Value?.ToString();
            txtMatKhau_HD.Text = row.Cells["MatKhau"].Value?.ToString();
            txtAnh_HD.Text = row.Cells["AnhDaiDien"].Value?.ToString();

            LoadAvatarPreview(txtAnh_HD.Text, picAvatar_HD);

            // Bảo vệ tài khoản Admin: Khóa nút Khóa & Xóa nếu dòng được chọn là Admin
            string vaiTro = row.Cells["TenVaiTro"].Value?.ToString() ?? string.Empty;
            bool isAdminRow = vaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase);

            btnKhoa_HD.Enabled = !isAdminRow;
            btnXoa_HD.Enabled = !isAdminRow;
        }

        private void BtnCapNhat_HD_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_HD.Text, out int maND) || maND <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng trước khi cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NguoiDungDTO nd = new NguoiDungDTO
            {
                MaNguoiDung = maND,
                TenDangNhap = txtTenDN_HD.Text.Trim(),
                TenNguoiDung = txtTenND_HD.Text.Trim(),
                MatKhau = txtMatKhau_HD.Text,
                AnhDaiDien = txtAnh_HD.Text.Trim()
            };

            string kq = bll.SuaDocGia(nd, currentAdminId);
            if (kq == "OK")
            {
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataHoatDong();
            }
            else
            {
                MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnKhoa_HD_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_HD.Text, out int maND) || maND <= 0)
            {
                MessageBox.Show("Vui lòng chọn độc giả cần khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn khóa tài khoản [{txtTenDN_HD.Text}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string kq = bll.KhoaTaiKhoan(maND, currentAdminId);
            if (kq == "OK")
            {
                MessageBox.Show("Đã khóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataHoatDong();
                LoadDataBiKhoa();
                ClearFormHD();
            }
            else
            {
                MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoa_HD_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_HD.Text, out int maND) || maND <= 0)
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn XÓA VĨNH VIỄN tài khoản [{txtTenDN_HD.Text}]?", "Cảnh báo xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string kq = bll.XoaDocGia(maND, currentAdminId);
            if (kq == "OK")
            {
                MessageBox.Show("Đã xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataHoatDong();
                ClearFormHD();
            }
            else
            {
                MessageBox.Show(kq, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearFormHD()
        {
            txtMaND_HD.Clear();
            txtTenDN_HD.Clear();
            txtTenND_HD.Clear();
            txtMatKhau_HD.Clear();
            txtAnh_HD.Clear();
            picAvatar_HD.Image = null;

            isShowPasswordHD = false;
            txtMatKhau_HD.UseSystemPasswordChar = true;
            btnHienMK_HD.Text = "Hiện";

            btnKhoa_HD.Enabled = true;
            btnXoa_HD.Enabled = true;
            dgvDocGiaHoatDong.ClearSelection();
            dgvDocGiaHoatDong.Refresh();
        }

        #endregion

        #region Tab Bị khóa - Sự kiện & CRUD

        private void DgvDocGiaBiKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvDocGiaBiKhoa.Rows[e.RowIndex];
            txtMaND_BK.Text = row.Cells["MaNguoiDung"].Value?.ToString();
            txtTenDN_BK.Text = row.Cells["TenDangNhap"].Value?.ToString();
            txtTenND_BK.Text = row.Cells["TenNguoiDung"].Value?.ToString();
            txtMatKhau_BK.Text = row.Cells["MatKhau"].Value?.ToString();
            txtAnh_BK.Text = row.Cells["AnhDaiDien"].Value?.ToString();

            LoadAvatarPreview(txtAnh_BK.Text, picAvatar_BK);
        }

        private void BtnCapNhat_BK_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_BK.Text, out int maND) || maND <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản trên bảng trước khi cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NguoiDungDTO nd = new NguoiDungDTO
            {
                MaNguoiDung = maND,
                TenDangNhap = txtTenDN_BK.Text.Trim(),
                TenNguoiDung = txtTenND_BK.Text.Trim(),
                MatKhau = txtMatKhau_BK.Text,
                AnhDaiDien = txtAnh_BK.Text.Trim()
            };

            string kq = bll.SuaDocGia(nd, currentAdminId);
            if (kq == "OK")
            {
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataBiKhoa();
            }
            else
            {
                MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnMoKhoa_BK_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_BK.Text, out int maND) || maND <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần mở khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Mở khóa cho tài khoản [{txtTenDN_BK.Text}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string kq = bll.MoKhoaTaiKhoan(maND, currentAdminId);
            if (kq == "OK")
            {
                MessageBox.Show("Đã mở khóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataBiKhoa();
                LoadDataHoatDong();
                ClearFormBK();
            }
            else
            {
                MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoa_BK_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_BK.Text, out int maND) || maND <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn XÓA VĨNH VIỄN tài khoản [{txtTenDN_BK.Text}]?", "Cảnh báo xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            string kq = bll.XoaDocGia(maND, currentAdminId);
            if (kq == "OK")
            {
                MessageBox.Show("Đã xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataBiKhoa();
                ClearFormBK();
            }
            else
            {
                MessageBox.Show(kq, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearFormBK()
        {
            txtMaND_BK.Clear();
            txtTenDN_BK.Clear();
            txtTenND_BK.Clear();
            txtMatKhau_BK.Clear();
            txtAnh_BK.Clear();
            picAvatar_BK.Image = null;

            isShowPasswordBK = false;
            txtMatKhau_BK.UseSystemPasswordChar = true;
            btnHienMK_BK.Text = "Hiện";

            dgvDocGiaBiKhoa.ClearSelection();
            dgvDocGiaBiKhoa.Refresh();
        }

        #endregion
    }
}
