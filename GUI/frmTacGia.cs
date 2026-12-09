using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace N7_D19_PM3.GUI
{
    public partial class frmTacGia : Form
    {
        private readonly TacGiaBLL tacGiaBLL = new TacGiaBLL();

        public frmTacGia()
        {
            InitializeComponent();
            DangKySuKien();
            TaiDuLieuBanDau();
        }

        private void DangKySuKien()
        {
            dgvTacGia.CellClick += DgvTacGia_CellClick;
            btnThem_TG.Click += BtnThem_TG_Click;
            btnCapNhat_TG.Click += BtnCapNhat_TG_Click;
            btnXoa_TG.Click += BtnXoa_TG_Click;
            btnNhapMoi_TG.Click += (s, e) => { LamMoiFormTacGia(); TaiDanhSachTacGia(); };
            btnTimKiem_TG.Click += (s, e) => TaiDanhSachTacGia(txtTimKiem_TG.Text);
            cboLocTrangThai_TG.SelectedIndexChanged += (s, e) => TaiDanhSachTacGia(txtTimKiem_TG.Text);
            btnChonAnh_TG.Click += (s, e) => ChonAnhTuMay(txtAnh_TG, picAvatar_TG);
            txtAnh_TG.Leave += (s, e) => HienThiAnhXemTruoc(picAvatar_TG, txtAnh_TG.Text);
        }

        private void TaiDuLieuBanDau()
        {
            try
            {
                cboTrangThai_TG.SelectedIndex = 0;
                cboLocTrangThai_TG.SelectedIndex = 0;

                TaiDanhSachTacGia();
                TaiComboBoxTaiKhoanTacGia();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu tác giả: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Tiện ích chọn & xem trước ảnh: 

        private void ChonAnhTuMay(TextBox txtDuongDan, PictureBox picBox)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh đại diện";
                ofd.Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.webp;*.bmp)|*.jpg;*.jpeg;*.png;*.webp;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtDuongDan.Text = ofd.FileName;
                    HienThiAnhXemTruoc(picBox, ofd.FileName);
                }
            }
        }

        private void HienThiAnhXemTruoc(PictureBox picBox, string pathOrUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pathOrUrl))
                {
                    picBox.Image = null;
                    return;
                }

                string localPath = File.Exists(pathOrUrl)
                    ? pathOrUrl
                    : Path.Combine(Application.StartupPath, pathOrUrl);
                if (!File.Exists(localPath))
                {
                    localPath = Path.Combine(Application.StartupPath, "Images", Path.GetFileName(pathOrUrl));
                }

                if (File.Exists(localPath))
                {
                    using (var fs = new FileStream(localPath, FileMode.Open, FileAccess.Read))
                    using (var img = Image.FromStream(fs))
                    {
                        picBox.Image?.Dispose();
                        picBox.Image = new Bitmap(img);
                    }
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

        #region Xử lý quản lý tác giả:

        private void TaiDanhSachTacGia(string keyword = "")
        {
            DataTable dt = tacGiaBLL.GetDanhSachTacGia(keyword);

            string trangThaiLoc = cboLocTrangThai_TG.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(trangThaiLoc) && trangThaiLoc != "Tất cả")
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"TrangThai = '{trangThaiLoc}'";
                dgvTacGia.DataSource = dv.ToTable();
            }
            else
            {
                dgvTacGia.DataSource = dt;
            }

            if (dgvTacGia.Columns.Count == 0) return;

            dgvTacGia.Columns["MaTacGia"].HeaderText = "Mã";
            dgvTacGia.Columns["MaTacGia"].FillWeight = 45;
            dgvTacGia.Columns["MaNguoiDung"].HeaderText = "Mã TK";
            dgvTacGia.Columns["MaNguoiDung"].FillWeight = 55;
            dgvTacGia.Columns["TenDangNhap"].HeaderText = "Tài khoản liên kết";
            dgvTacGia.Columns["ButDanh"].HeaderText = "Bút danh";
            dgvTacGia.Columns["GioiThieu"].HeaderText = "Giới thiệu";
            dgvTacGia.Columns["AnhDaiDien"].HeaderText = "Đường dẫn ảnh";
            dgvTacGia.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvTacGia.Columns["TrangThai"].FillWeight = 75;
            dgvTacGia.Columns["NgayTao"].HeaderText = "Ngày tạo";
        }

        private void TaiComboBoxTaiKhoanTacGia(int? currentMaND = null)
        {
            cboTaiKhoan_TG.DataSource = tacGiaBLL.GetTaiKhoanKhaDung(currentMaND);  
            cboTaiKhoan_TG.DisplayMember = "HienThi";
            cboTaiKhoan_TG.ValueMember = "MaNguoiDung";

            if (currentMaND.HasValue)
                cboTaiKhoan_TG.SelectedValue = currentMaND.Value;
            else
                cboTaiKhoan_TG.SelectedIndex = 0;
        }

        private void DgvTacGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvTacGia.Rows[e.RowIndex];

            txtMa_TG.Text = row.Cells["MaTacGia"].Value?.ToString();
            txtButDanh_TG.Text = row.Cells["ButDanh"].Value?.ToString();
            txtGioiThieu_TG.Text = row.Cells["GioiThieu"].Value?.ToString();
            txtAnh_TG.Text = row.Cells["AnhDaiDien"].Value?.ToString();

            string trangThai = row.Cells["TrangThai"].Value?.ToString();
            if (!string.IsNullOrEmpty(trangThai) && cboTrangThai_TG.Items.Contains(trangThai))
                cboTrangThai_TG.SelectedItem = trangThai;

            int? maND = row.Cells["MaNguoiDung"].Value != DBNull.Value
                ? (int?)Convert.ToInt32(row.Cells["MaNguoiDung"].Value)
                : null;

            TaiComboBoxTaiKhoanTacGia(maND);
            HienThiAnhXemTruoc(picAvatar_TG, txtAnh_TG.Text);
        }

        private TacGiaDTO LayDuLieuTacGiaTuForm(bool isUpdate)
        {
            int maTG = 0;
            if (isUpdate) int.TryParse(txtMa_TG.Text, out maTG);

            int? maND = (cboTaiKhoan_TG.SelectedValue != null && cboTaiKhoan_TG.SelectedValue != DBNull.Value)
                ? (int?)Convert.ToInt32(cboTaiKhoan_TG.SelectedValue)
                : null;

            return new TacGiaDTO
            {
                MaTacGia = maTG,
                MaNguoiDung = maND,
                ButDanh = txtButDanh_TG.Text,
                GioiThieu = txtGioiThieu_TG.Text,
                AnhDaiDien = txtAnh_TG.Text,
                TrangThai = cboTrangThai_TG.SelectedItem?.ToString() ?? "HoatDong"
            };
        }

        private void BtnThem_TG_Click(object sender, EventArgs e)
        {
            TacGiaDTO tg = LayDuLieuTacGiaTuForm(isUpdate: false);
            string kq = tacGiaBLL.ThemTacGia(tg);

            if (kq == "OK")
            {
                MessageBox.Show("Thêm tác giả mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiFormTacGia();
                TaiDanhSachTacGia();
            }
            else
            {
                MessageBox.Show(kq, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCapNhat_TG_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa_TG.Text))
            {
                MessageBox.Show("Vui lòng chọn tác giả trên bảng để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TacGiaDTO tg = LayDuLieuTacGiaTuForm(isUpdate: true);
            string kq = tacGiaBLL.SuaTacGia(tg);

            if (kq == "OK")
            {
                MessageBox.Show("Cập nhật thông tin tác giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTacGia(txtTimKiem_TG.Text);
                TaiComboBoxTaiKhoanTacGia(tg.MaNguoiDung);
            }
            else
            {
                MessageBox.Show(kq, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_TG_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMa_TG.Text, out int maTG))
            {
                MessageBox.Show("Vui lòng chọn tác giả cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa tác giả [{txtButDanh_TG.Text}]?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string kq = tacGiaBLL.XoaTacGia(maTG);      
                if (kq == "OK")
                {
                    MessageBox.Show("Xóa tác giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiFormTacGia();
                    TaiDanhSachTacGia();
                }
                else
                {
                    MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void LamMoiFormTacGia()
        {
            txtMa_TG.Clear();
            txtButDanh_TG.Clear();
            txtGioiThieu_TG.Clear();
            txtAnh_TG.Clear();
            txtTimKiem_TG.Clear();
            picAvatar_TG.Image = null;
            if (cboTrangThai_TG.Items.Count > 0) cboTrangThai_TG.SelectedIndex = 0;
            TaiComboBoxTaiKhoanTacGia(null);
        }

        #endregion
    }
}
