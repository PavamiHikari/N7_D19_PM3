using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmDocGia : Form
    {
        private readonly NguoiDungBLL nguoiDungBLL = new NguoiDungBLL();

        public frmDocGia()
        {
            InitializeComponent();
            DangKySuKien();
            TaiDuLieuBanDau();
        }

        private void DangKySuKien()
        {
            // ================== SỰ KIỆN TAB ĐỘC GIẢ HOẠT ĐỘNG ==================
            dgvDocGiaHoatDong.CellClick += DgvDocGiaHoatDong_CellClick;
            btnCapNhat_HD.Click += BtnCapNhat_HD_Click;
            btnXoa_HD.Click += BtnXoa_HD_Click;
            btnKhoa_HD.Click += BtnKhoa_HD_Click;
            btnNhapMoi_HD.Click += (s, e) => { LamMoiFormDocGiaHD(); TaiDanhSachDocGiaHoatDong(); };
            btnTimKiem_HD.Click += (s, e) => TaiDanhSachDocGiaHoatDong(txtTimKiem_HD.Text);
            btnChonAnh_HD.Click += (s, e) => ChonAnhTuMay(txtAnh_HD, picAvatar_HD);
            txtAnh_HD.Leave += (s, e) => HienThiAnhXemTruoc(picAvatar_HD, txtAnh_HD.Text);

            // ================== SỰ KIỆN TAB ĐỘC GIẢ BỊ KHÓA ==================
            dgvDocGiaBiKhoa.CellClick += DgvDocGiaBiKhoa_CellClick;
            btnCapNhat_BK.Click += BtnCapNhat_BK_Click;
            btnXoa_BK.Click += BtnXoa_BK_Click;
            btnMoKhoa_BK.Click += BtnMoKhoa_BK_Click;
            btnNhapMoi_BK.Click += (s, e) => { LamMoiFormDocGiaBK(); TaiDanhSachDocGiaBiKhoa(); };
            btnTimKiem_BK.Click += (s, e) => TaiDanhSachDocGiaBiKhoa(txtTimKiem_BK.Text);
            btnChonAnh_BK.Click += (s, e) => ChonAnhTuMay(txtAnh_BK, picAvatar_BK);
            txtAnh_BK.Leave += (s, e) => HienThiAnhXemTruoc(picAvatar_BK, txtAnh_BK.Text);
        }

        private void TaiDuLieuBanDau()
        {
            try
            {
                TaiDanhSachDocGiaHoatDong();
                TaiDanhSachDocGiaBiKhoa();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu độc giả: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region ================= TIỆN ÍCH CHỌN & XEM TRƯỚC ẢNH =================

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

        #region ================= XỬ LÝ QUẢN LÝ ĐỘC GIẢ =================

        private void TaiDanhSachDocGiaHoatDong(string keyword = "")
        {
            dgvDocGiaHoatDong.DataSource = nguoiDungBLL.GetDocGiaHoatDong(keyword);
            DinhDangBangDocGia(dgvDocGiaHoatDong);
        }

        private void TaiDanhSachDocGiaBiKhoa(string keyword = "")
        {
            dgvDocGiaBiKhoa.DataSource = nguoiDungBLL.GetDocGiaBiKhoa(keyword);
            DinhDangBangDocGia(dgvDocGiaBiKhoa);
        }

        private void DinhDangBangDocGia(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;
            dgv.Columns["MaNguoiDung"].HeaderText = "Mã";
            dgv.Columns["MaNguoiDung"].FillWeight = 45;
            dgv.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            dgv.Columns["MatKhau"].HeaderText = "Mật khẩu";
            dgv.Columns["TenNguoiDung"].HeaderText = "Tên độc giả";
            dgv.Columns["AnhDaiDien"].HeaderText = "Đường dẫn ảnh";
            dgv.Columns["TenVaiTro"].HeaderText = "Vai trò";
            dgv.Columns["TenVaiTro"].FillWeight = 65;
            dgv.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgv.Columns["TrangThai"].FillWeight = 75;
            dgv.Columns["NgayTao"].HeaderText = "Ngày tạo";
            dgv.Columns["LanDangNhapCuoi"].HeaderText = "Đăng nhập cuối";
        }

        private void DgvDocGiaHoatDong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvDocGiaHoatDong.Rows[e.RowIndex];

            txtMaND_HD.Text = row.Cells["MaNguoiDung"].Value?.ToString();
            txtTenDN_HD.Text = row.Cells["TenDangNhap"].Value?.ToString();
            txtTenND_HD.Text = row.Cells["TenNguoiDung"].Value?.ToString();
            txtMatKhau_HD.Text = row.Cells["MatKhau"].Value?.ToString();
            txtAnh_HD.Text = row.Cells["AnhDaiDien"].Value?.ToString();

            HienThiAnhXemTruoc(picAvatar_HD, txtAnh_HD.Text);
        }

        private void DgvDocGiaBiKhoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvDocGiaBiKhoa.Rows[e.RowIndex];

            txtMaND_BK.Text = row.Cells["MaNguoiDung"].Value?.ToString();
            txtTenDN_BK.Text = row.Cells["TenDangNhap"].Value?.ToString();
            txtTenND_BK.Text = row.Cells["TenNguoiDung"].Value?.ToString();
            txtMatKhau_BK.Text = row.Cells["MatKhau"].Value?.ToString();
            txtAnh_BK.Text = row.Cells["AnhDaiDien"].Value?.ToString();

            HienThiAnhXemTruoc(picAvatar_BK, txtAnh_BK.Text);
        }

        private void CapNhatDocGia(
            TextBox txtMaND,
            TextBox txtTenDN,
            TextBox txtTenND,
            TextBox txtMatKhau,
            TextBox txtAnh,
            Action reloadDanhSach,
            string thongBaoChuaChon,
            string thongBaoThanhCong)
        {
            if (!int.TryParse(txtMaND.Text, out int maND))
            {
                MessageBox.Show(thongBaoChuaChon, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NguoiDungDTO nd = new NguoiDungDTO
            {
                MaNguoiDung = maND,
                TenDangNhap = txtTenDN.Text,
                TenNguoiDung = txtTenND.Text,
                MatKhau = txtMatKhau.Text,
                AnhDaiDien = txtAnh.Text
            };

            string kq = nguoiDungBLL.SuaDocGia(nd);
            if (kq == "OK")
            {
                txtTenDN.Text = nd.TenDangNhap;
                MessageBox.Show(thongBaoThanhCong, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                reloadDanhSach();
            }
            else
            {
                MessageBox.Show(kq, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCapNhat_HD_Click(object sender, EventArgs e)
        {
            CapNhatDocGia(
                txtMaND_HD,
                txtTenDN_HD,
                txtTenND_HD,
                txtMatKhau_HD,
                txtAnh_HD,
                () => TaiDanhSachDocGiaHoatDong(txtTimKiem_HD.Text),
                "Vui lòng chọn độc giả trên bảng để cập nhật!",
                "Cập nhật thông tin độc giả thành công!");
        }

        private void BtnXoa_HD_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_HD.Text, out int maND))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa độc giả [{txtTenND_HD.Text}]?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string kq = nguoiDungBLL.XoaDocGia(maND);
                if (kq == "OK")
                {
                    MessageBox.Show("Xóa độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiFormDocGiaHD();
                    TaiDanhSachDocGiaHoatDong();
                }
                else
                {
                    MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnKhoa_HD_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_HD.Text, out int maND))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần khóa tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Khóa tài khoản [{txtTenDN_HD.Text}]?", "Xác nhận khóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string kq = nguoiDungBLL.KhoaTaiKhoan(maND);
                if (kq == "OK")
                {
                    MessageBox.Show("Đã khóa tài khoản! Tài khoản được chuyển sang tab Quản lý người dùng bị khóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiFormDocGiaHD();
                    TaiDanhSachDocGiaHoatDong();
                    TaiDanhSachDocGiaBiKhoa();
                }
                else
                {
                    MessageBox.Show(kq, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCapNhat_BK_Click(object sender, EventArgs e)
        {
            CapNhatDocGia(
                txtMaND_BK,
                txtTenDN_BK,
                txtTenND_BK,
                txtMatKhau_BK,
                txtAnh_BK,
                () => TaiDanhSachDocGiaBiKhoa(txtTimKiem_BK.Text),
                "Vui lòng chọn độc giả bị khóa để cập nhật!",
                "Cập nhật thông tin thành công!");
        }

        private void BtnXoa_BK_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_BK.Text, out int maND))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa vĩnh viễn độc giả [{txtTenND_BK.Text}]?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string kq = nguoiDungBLL.XoaDocGia(maND);
                if (kq == "OK")
                {
                    MessageBox.Show("Xóa độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LamMoiFormDocGiaBK();
                    TaiDanhSachDocGiaBiKhoa();
                }
                else
                {
                    MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnMoKhoa_BK_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMaND_BK.Text, out int maND))
            {
                MessageBox.Show("Vui lòng chọn tài khoản bị khóa cần mở khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Mở khóa cho tài khoản [{txtTenDN_BK.Text}]?", "Xác nhận mở khóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string kq = nguoiDungBLL.MoKhoaTaiKhoan(maND);
                if (kq == "OK")
                {
                    MessageBox.Show("Mở khóa tài khoản thành công! Người dùng đã được chuyển về danh sách Quản lý người dùng hoạt động.",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LamMoiFormDocGiaBK();
                    TaiDanhSachDocGiaBiKhoa();
                    TaiDanhSachDocGiaHoatDong();
                }
                else
                {
                    MessageBox.Show(kq, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LamMoiFormDocGiaHD()
        {
            txtMaND_HD.Clear();
            txtTenDN_HD.Clear();
            txtTenND_HD.Clear();
            txtMatKhau_HD.Clear();
            txtAnh_HD.Clear();
            txtTimKiem_HD.Clear();
            picAvatar_HD.Image = null;
        }

        private void LamMoiFormDocGiaBK()
        {
            txtMaND_BK.Clear();
            txtTenDN_BK.Clear();
            txtTenND_BK.Clear();
            txtMatKhau_BK.Clear();
            txtAnh_BK.Clear();
            txtTimKiem_BK.Clear();
            picAvatar_BK.Image = null;
        }

        #endregion
    }
}
