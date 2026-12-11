using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmKiemDuyetTruyen : Form
    {
        private readonly KiemDuyetTruyenBLL kiemDuyetBLL = new KiemDuyetTruyenBLL();
        private readonly int? maAdminMacDinh;

        public frmKiemDuyetTruyen(int? currentAdminId = null)
        {
            InitializeComponent();
            maAdminMacDinh = currentAdminId;
            DangKySuKien();
            TaiToanBoDuLieu();
            ApDungMauTieuDeDam(dgvTruyen);
            ApDungMauTieuDeDam(dgvLichSu);
        }

        private void ApDungMauTieuDeDam(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(30, 64, 175);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void DangKySuKien()
        {
            btnLamMoiHeThong.Click += (s, e) =>
            {
                LamMoiForm();
                TaiToanBoDuLieu();
            };

            dgvTruyen.CellClick += DgvTruyen_CellClick;
            btnTimKiem.Click += (s, e) => TaiDanhSachTruyen();
            cboLocTrangThai.SelectedIndexChanged += (s, e) => TaiDanhSachTruyen();
            btnNhapMoi.Click += (s, e) => { LamMoiForm(); TaiDanhSachTruyen(); };

            btnDuyet.Click += (s, e) => XuLyKiemDuyet("DaDuyet", "Duyệt truyện");
            btnYeuCauSua.Click += (s, e) => XuLyKiemDuyet("YeuCauChinhSua", "Yêu cầu chỉnh sửa");
            btnTuChoi.Click += (s, e) => XuLyKiemDuyet("TuChoi", "Từ chối truyện");

            btnXemTatCaLichSu.Click += (s, e) => TaiLichSuKiemDuyet(0);
        }

        private void TaiToanBoDuLieu()
        {
            try
            {
                if (cboLocTrangThai.Items.Count > 0 && cboLocTrangThai.SelectedIndex < 0)
                    cboLocTrangThai.SelectedItem = "ChoDuyet";

                TaiComboBoxAdmin();
                TaiDanhSachTruyen();
                TaiLichSuKiemDuyet(0);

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
            DataTable dtAdmin = kiemDuyetBLL.GetDanhSachAdmin();
            cboAdmin.DataSource = dtAdmin;
            cboAdmin.DisplayMember = "HienThi";
            cboAdmin.ValueMember = "MaNguoiDung";

            if (maAdminMacDinh.HasValue)
                cboAdmin.SelectedValue = maAdminMacDinh.Value;
            else if (dtAdmin.Rows.Count > 0)
                cboAdmin.SelectedIndex = 0;
        }

        private void TaiDanhSachTruyen()
        {
            string trangThai = cboLocTrangThai.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(trangThai) || trangThai == "Tất cả")
                trangThai = "";

            dgvTruyen.DataSource = kiemDuyetBLL.GetDanhSachTruyen(trangThai, txtTimKiem.Text);
            DinhDangBangTruyen();
        }

        private void DinhDangBangTruyen()
        {
            if (dgvTruyen.Columns.Count == 0) return;

            dgvTruyen.Columns["MaTruyen"].HeaderText = "Mã";
            dgvTruyen.Columns["MaTruyen"].FillWeight = 40;
            dgvTruyen.Columns["TenTruyen"].HeaderText = "Tên truyện";
            dgvTruyen.Columns["TenTruyen"].FillWeight = 130;
            dgvTruyen.Columns["ButDanh"].HeaderText = "Tác giả";
            dgvTruyen.Columns["TheLoai"].HeaderText = "Thể loại";
            dgvTruyen.Columns["SoTap"].HeaderText = "Số tập";
            dgvTruyen.Columns["SoTap"].FillWeight = 50;
            dgvTruyen.Columns["SoChuong"].HeaderText = "Số chương";
            dgvTruyen.Columns["SoChuong"].FillWeight = 60;
            dgvTruyen.Columns["TrangThaiPhatHanh"].HeaderText = "Phát hành";
            dgvTruyen.Columns["TrangThaiPhatHanh"].FillWeight = 80;
            dgvTruyen.Columns["TrangThaiDuyet"].HeaderText = "Trạng thái duyệt";
            dgvTruyen.Columns["TrangThaiDuyet"].FillWeight = 90;
            dgvTruyen.Columns["NgayTao"].HeaderText = "Ngày tạo";
            dgvTruyen.Columns["CapNhatGanNhat"].HeaderText = "Cập nhật gần nhất";

            // Ẩn cột dài trên lưới (đã hiển thị ở khung chi tiết phía trên)
            dgvTruyen.Columns["MoTa"].Visible = false;
            dgvTruyen.Columns["AnhBia"].Visible = false;
        }

        private void TaiLichSuKiemDuyet(int maTruyen)
        {
            dgvLichSu.DataSource = kiemDuyetBLL.GetLichSuKiemDuyet(maTruyen);
            if (dgvLichSu.Columns.Count == 0) return;

            dgvLichSu.Columns["MaKiemDuyet"].HeaderText = "Mã KD";
            dgvLichSu.Columns["MaKiemDuyet"].FillWeight = 45;
            dgvLichSu.Columns["MaTruyen"].HeaderText = "Mã truyện";
            dgvLichSu.Columns["MaTruyen"].FillWeight = 55;
            dgvLichSu.Columns["TenTruyen"].HeaderText = "Tên truyện";
            dgvLichSu.Columns["TenTruyen"].FillWeight = 130;
            dgvLichSu.Columns["NguoiDuyet"].HeaderText = "Admin duyệt";
            dgvLichSu.Columns["KetQua"].HeaderText = "Kết quả";
            dgvLichSu.Columns["KetQua"].FillWeight = 85;
            dgvLichSu.Columns["LiDo"].HeaderText = "Lý do / Ghi chú";
            dgvLichSu.Columns["LiDo"].FillWeight = 160;
            dgvLichSu.Columns["NgayDuyet"].HeaderText = "Ngày duyệt";
        }

        private void DgvTruyen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvTruyen.Rows[e.RowIndex];

            txtMaTruyen.Text = row.Cells["MaTruyen"].Value?.ToString();
            txtTenTruyen.Text = row.Cells["TenTruyen"].Value?.ToString();
            txtTacGia.Text = row.Cells["ButDanh"].Value?.ToString();
            txtTheLoai.Text = row.Cells["TheLoai"].Value?.ToString();
            txtTrangThaiHienTai.Text = row.Cells["TrangThaiDuyet"].Value?.ToString();
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();

            string anhBia = row.Cells["AnhBia"].Value?.ToString();
            HienThiAnhXemTruoc(picAnhBia, anhBia);

            if (int.TryParse(txtMaTruyen.Text, out int maTruyen))
            {
                TaiLichSuKiemDuyet(maTruyen);
            }
        }

        private void XuLyKiemDuyet(string ketQua, string tenHanhDong)
        {
            if (!int.TryParse(txtMaTruyen.Text, out int maTruyen))
            {
                MessageBox.Show("Vui lòng chọn truyện cần kiểm duyệt trên bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboAdmin.SelectedValue == null || !int.TryParse(cboAdmin.SelectedValue.ToString(), out int maAdmin))
            {
                MessageBox.Show("Chưa có tài khoản Admin hợp lệ để thực hiện kiểm duyệt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận [{tenHanhDong}] cho truyện [{txtTenTruyen.Text}]?",
                "Xác nhận kiểm duyệt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            KiemDuyetTruyenDTO kd = new KiemDuyetTruyenDTO
            {
                MaTruyen = maTruyen,
                MaAdmin = maAdmin,
                KetQua = ketQua,
                LiDo = txtLiDo.Text
            };

            string kq = kiemDuyetBLL.ThucHienKiemDuyet(kd);
            if (kq == "OK")
            {
                MessageBox.Show($"{tenHanhDong} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtLiDo.Clear();
                txtTrangThaiHienTai.Text = ketQua;
                TaiDanhSachTruyen();
                TaiLichSuKiemDuyet(maTruyen);
            }
            else
            {
                MessageBox.Show(kq, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LamMoiForm()
        {
            txtMaTruyen.Clear();
            txtTenTruyen.Clear();
            txtTacGia.Clear();
            txtTheLoai.Clear();
            txtTrangThaiHienTai.Clear();
            txtMoTa.Clear();
            txtLiDo.Clear();
            txtTimKiem.Clear();
            picAnhBia.Image = null;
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

                if (File.Exists(pathOrUrl))
                {
                    using (var fs = new FileStream(pathOrUrl, FileMode.Open, FileAccess.Read))
                    {
                        picBox.Image = Image.FromStream(fs);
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
    }
}
