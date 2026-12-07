using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmXuLyBinhLuanViPham : Form
    {
        private readonly BaoCaoBinhLuanBLL baoCaoBLL = new BaoCaoBinhLuanBLL();
        private readonly int? maAdminMacDinh;
        private int maAdminDangNhap;
        private int maBinhLuanDangChon;
        private int maNguoiBinhLuanDangChon;
        private bool dangTaiDuLieu;

        public frmXuLyBinhLuanViPham(int? currentAdminId = null)
        {
            InitializeComponent();
            dgvBaoCao.AutoGenerateColumns = false;
            maAdminMacDinh = currentAdminId;
        }

        private void frmXuLyBinhLuanViPham_Load(object? sender, EventArgs e)
        {
            TaiToanBoDuLieu();
        }

        private void TaiToanBoDuLieu()
        {
            dangTaiDuLieu = true;
            try
            {
                if (cboLocTrangThai.Items.Count > 0 && cboLocTrangThai.SelectedIndex < 0)
                {
                    cboLocTrangThai.SelectedIndex = 0;
                }

                if (baoCaoBLL.KiemTraKetNoi(out string thongBaoKetNoi))
                {
                    lblTrangThaiCSDL.Text = "• " + thongBaoKetNoi;
                    lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
                }
                else
                {
                    lblTrangThaiCSDL.Text = "• Lỗi kết nối CSDL!";
                    lblTrangThaiCSDL.ForeColor = Color.FromArgb(248, 113, 113);
                    CapNhatTrangThaiChuaDangNhap();
                    MessageBox.Show(thongBaoKetNoi, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                TaiAdminDangNhap();
                TaiDanhSachBaoCao();
            }
            catch (Exception ex)
            {
                lblTrangThaiCSDL.Text = "• Lỗi kết nối CSDL!";
                lblTrangThaiCSDL.ForeColor = Color.FromArgb(248, 113, 113);
                CapNhatTrangThaiChuaDangNhap();
                MessageBox.Show("Không thể tải dữ liệu báo cáo bình luận: " + ex.Message,
                    "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangTaiDuLieu = false;
            }
        }

        private void TaiAdminDangNhap()
        {
            NguoiDungDTO? admin = baoCaoBLL.LayAdminDangNhap(maAdminMacDinh);
            if (admin != null)
            {
                maAdminDangNhap = admin.MaNguoiDung;
                txtAdminXuLy.Text = $"{admin.TenDangNhap} - {admin.TenNguoiDung}";
                txtAdminXuLy.ForeColor = Color.FromArgb(30, 41, 59);
                CapNhatQuyenThaoTac(true);
            }
            else
            {
                CapNhatTrangThaiChuaDangNhap();
            }
        }

        private void CapNhatTrangThaiChuaDangNhap()
        {
            maAdminDangNhap = 0;
            txtAdminXuLy.Text = "Chưa đăng nhập Admin (Chỉ xem)";
            txtAdminXuLy.ForeColor = Color.FromArgb(185, 28, 28);
            CapNhatQuyenThaoTac(false);
        }

        private void CapNhatQuyenThaoTac(bool choPhepThaoTac)
        {
            btnXoaBinhLuan.Enabled = choPhepThaoTac;
            btnAnBinhLuan.Enabled = choPhepThaoTac;
            btnTuChoiBaoCao.Enabled = choPhepThaoTac;
            txtGhiChuXuLy.ReadOnly = !choPhepThaoTac;
            txtGhiChuXuLy.BackColor = choPhepThaoTac ? Color.White : Color.WhiteSmoke;

            if (!choPhepThaoTac)
            {
                chkKhoaTaiKhoan.Checked = false;
                chkKhoaTaiKhoan.Enabled = false;
                lblGoiY.Text = "Chưa đăng nhập Admin: chỉ xem danh sách, chưa thể thao tác xử lý.";
                lblGoiY.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else
            {
                chkKhoaTaiKhoan.Enabled = true;
                lblGoiY.Text = "Tùy chọn: áp dụng khi Xóa hoặc Ẩn bình luận vi phạm.";
                lblGoiY.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        private void TaiDanhSachBaoCao(int? maBaoCaoCanChon = null)
        {
            string trangThai = cboLocTrangThai.SelectedItem?.ToString() ?? string.Empty;
            if (trangThai == "Tất cả")
            {
                trangThai = string.Empty;
            }

            DataTable dt = baoCaoBLL.LayDanhSachBaoCaoBinhLuan(trangThai, txtTimKiem.Text);
            dgvBaoCao.DataSource = dt;
            lblTongKet.Text = $"Tổng số báo cáo: {dt.Rows.Count}";

            if (maBaoCaoCanChon.HasValue)
            {
                ChonDongTheoMaBaoCao(maBaoCaoCanChon.Value);
            }
            else if (dt.Rows.Count == 0)
            {
                LamMoiChiTiet();
            }
            else
            {
                dgvBaoCao.ClearSelection();
            }
        }

        private void ChonDongTheoMaBaoCao(int maBaoCao)
        {
            foreach (DataGridViewRow row in dgvBaoCao.Rows)
            {
                if (int.TryParse(row.Cells[colMaBaoCao.Name].Value?.ToString(), out int id) && id == maBaoCao)
                {
                    row.Selected = true;
                    dgvBaoCao.CurrentCell = row.Cells[colMaBaoCao.Name];
                    HienThiChiTietDong(row);
                    return;
                }
            }

            LamMoiChiTiet();
        }

        private void HienThiChiTietDong(DataGridViewRow row)
        {
            maBinhLuanDangChon = int.TryParse(row.Cells[colMaBinhLuan.Name].Value?.ToString(), out int maBL) ? maBL : 0;
            maNguoiBinhLuanDangChon = int.TryParse(row.Cells[colMaNguoiBinhLuan.Name].Value?.ToString(), out int maND) ? maND : 0;

            txtMaBaoCao.Text = row.Cells[colMaBaoCao.Name].Value?.ToString() ?? string.Empty;

            string trangThaiBC = row.Cells[colTrangThaiBaoCao.Name].Value?.ToString() ?? string.Empty;
            txtTrangThaiBaoCao.Text = trangThaiBC;
            ToMauTrangThaiBaoCao(trangThaiBC);

            txtNguoiBaoCao.Text = row.Cells[colNguoiBaoCao.Name].Value?.ToString() ?? string.Empty;

            string tenDN = row.Cells[colTenDangNhapNguoiBinhLuan.Name].Value?.ToString() ?? string.Empty;
            string tenND = row.Cells[colTenNguoiBinhLuan.Name].Value?.ToString() ?? string.Empty;
            string vaiTro = row.Cells[colVaiTroNguoiBinhLuan.Name].Value?.ToString() ?? string.Empty;
            txtNguoiDang.Text = $"{tenDN} - {tenND} ({vaiTro})";

            string trangThaiTK = row.Cells[colTrangThaiTaiKhoan.Name].Value?.ToString() ?? string.Empty;
            txtTrangThaiTK.Text = trangThaiTK;
            ToMauTrangThaiTaiKhoan(trangThaiTK);

            string tenTruyen = row.Cells[colTenTruyen.Name].Value?.ToString() ?? string.Empty;
            string viTri = row.Cells[colViTriBinhLuan.Name].Value?.ToString() ?? string.Empty;
            txtTruyenChuong.Text = $"{tenTruyen} • {viTri}";

            string trangThaiBL = row.Cells[colTrangThaiBinhLuan.Name].Value?.ToString() ?? string.Empty;
            txtTrangThaiBL.Text = trangThaiBL;
            ToMauTrangThaiBinhLuan(trangThaiBL);

            if (DateTime.TryParse(row.Cells[colNgayBaoCao.Name].Value?.ToString(), out DateTime ngayBC))
            {
                txtNgayBaoCao.Text = ngayBC.ToString("dd/MM/yyyy HH:mm");
            }
            else
            {
                txtNgayBaoCao.Clear();
            }

            txtSoBaoCao.Text = row.Cells[colSoLanBiBaoCao.Name].Value?.ToString() ?? "0";
            txtLiDoBaoCao.Text = row.Cells[colLiDo.Name].Value?.ToString() ?? string.Empty;
            txtNoiDungBinhLuan.Text = row.Cells[colNoiDungBinhLuan.Name].Value?.ToString() ?? string.Empty;
            txtGhiChuXuLy.Text = row.Cells[colGhiChuXuLy.Name].Value?.ToString() ?? string.Empty;

            bool daDangNhapAdmin = maAdminDangNhap > 0;
            bool coTheKhoa = daDangNhapAdmin &&
                             string.Equals(trangThaiTK, "HoatDong", StringComparison.OrdinalIgnoreCase) &&
                             !string.Equals(vaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
            chkKhoaTaiKhoan.Checked = false;
            chkKhoaTaiKhoan.Enabled = coTheKhoa;
        }

        private void ToMauTrangThaiBaoCao(string trangThai)
        {
            txtTrangThaiBaoCao.ForeColor = trangThai switch
            {
                "ChoXuLy" => Color.FromArgb(180, 83, 9),
                "DangXuLy" => Color.FromArgb(37, 99, 235),
                "DaXuLy" => Color.FromArgb(22, 163, 74),
                "TuChoi" => Color.FromArgb(100, 116, 139),
                _ => Color.FromArgb(30, 41, 59)
            };
        }

        private void ToMauTrangThaiTaiKhoan(string trangThai)
        {
            txtTrangThaiTK.ForeColor = trangThai == "BiKhoa"
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(22, 163, 74);
        }

        private void ToMauTrangThaiBinhLuan(string trangThai)
        {
            txtTrangThaiBL.ForeColor = trangThai switch
            {
                "DaXoa" => Color.FromArgb(220, 38, 38),
                "An" => Color.FromArgb(180, 83, 9),
                "HienThi" => Color.FromArgb(22, 163, 74),
                _ => Color.FromArgb(30, 41, 59)
            };
        }

        private void LamMoiChiTiet()
        {
            maBinhLuanDangChon = 0;
            maNguoiBinhLuanDangChon = 0;
            txtMaBaoCao.Clear();
            txtTrangThaiBaoCao.Clear();
            txtTrangThaiBaoCao.ForeColor = Color.FromArgb(30, 41, 59);
            txtNguoiBaoCao.Clear();
            txtNguoiDang.Clear();
            txtTrangThaiTK.Clear();
            txtTrangThaiTK.ForeColor = Color.FromArgb(30, 41, 59);
            txtTruyenChuong.Clear();
            txtTrangThaiBL.Clear();
            txtTrangThaiBL.ForeColor = Color.FromArgb(30, 41, 59);
            txtNgayBaoCao.Clear();
            txtSoBaoCao.Clear();
            txtLiDoBaoCao.Clear();
            txtNoiDungBinhLuan.Clear();
            txtGhiChuXuLy.Clear();
            chkKhoaTaiKhoan.Checked = false;
            chkKhoaTaiKhoan.Enabled = maAdminDangNhap > 0;
            dgvBaoCao.ClearSelection();
        }

        private void XuLyHanhDong(string hanhDong, string moTaXacNhan)
        {
            if (maAdminDangNhap <= 0)
            {
                MessageBox.Show("Admin chưa đăng nhập! Vui lòng đăng nhập tài khoản Admin trước khi thao tác xử lý.",
                    "Chưa đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMaBaoCao.Text, out int maBaoCao) || maBaoCao <= 0)
            {
                MessageBox.Show("Vui lòng chọn một báo cáo bình luận trên bảng để xử lý!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool khoaTaiKhoan = hanhDong != "TuChoiBaoCao" && chkKhoaTaiKhoan.Checked;
            string chiTietKhoa = khoaTaiKhoan
                ? $"\n• Đồng thời KHÓA tài khoản người đăng: [{txtNguoiDang.Text}]"
                : string.Empty;

            string thongDiepXacNhan = hanhDong == "XoaBinhLuan"
                ? $"Xác nhận XÓA VĨNH VIỄN bình luận #{maBinhLuanDangChon} và toàn bộ báo cáo liên quan khỏi hệ thống?\n• Admin xử lý: {txtAdminXuLy.Text}{chiTietKhoa}"
                : $"Xác nhận [{moTaXacNhan}] cho báo cáo #{maBaoCao} (bình luận #{maBinhLuanDangChon})?\n• Admin xử lý: {txtAdminXuLy.Text}{chiTietKhoa}";

            if (MessageBox.Show(
                thongDiepXacNhan,
                "Xác nhận xử lý vi phạm",
                MessageBoxButtons.YesNo,
                khoaTaiKhoan || hanhDong == "XoaBinhLuan" ? MessageBoxIcon.Warning : MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            BaoCaoBinhLuanDTO dto = new BaoCaoBinhLuanDTO
            {
                MaBaoCao = maBaoCao,
                MaBinhLuan = maBinhLuanDangChon,
                MaNguoiBinhLuan = maNguoiBinhLuanDangChon,
                MaAdminXuLy = maAdminDangNhap,
                HanhDong = hanhDong,
                KhoaTaiKhoan = khoaTaiKhoan,
                GhiChuXuLy = txtGhiChuXuLy.Text
            };

            if (baoCaoBLL.XuLyBaoCao(dto, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (hanhDong == "XoaBinhLuan")
                {
                    LamMoiChiTiet();
                    TaiDanhSachBaoCao();
                }
                else
                {
                    TaiDanhSachBaoCao(maBaoCao);
                }
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvBaoCao_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            HienThiChiTietDong(dgvBaoCao.Rows[e.RowIndex]);
        }

        private void dgvBaoCao_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null || e.CellStyle == null)
            {
                return;
            }

            string val = e.Value.ToString() ?? string.Empty;

            if (e.ColumnIndex == colTrangThaiBaoCao.Index)
            {
                e.CellStyle.Font = grpChiTiet.Font;
                e.CellStyle.ForeColor = val switch
                {
                    "ChoXuLy" => Color.FromArgb(180, 83, 9),
                    "DangXuLy" => Color.FromArgb(37, 99, 235),
                    "DaXuLy" => Color.FromArgb(22, 163, 74),
                    "TuChoi" => Color.FromArgb(100, 116, 139),
                    _ => Color.FromArgb(30, 41, 59)
                };
            }
            else if (e.ColumnIndex == colTrangThaiBinhLuan.Index)
            {
                e.CellStyle.Font = grpChiTiet.Font;
                e.CellStyle.ForeColor = val switch
                {
                    "DaXoa" => Color.FromArgb(220, 38, 38),
                    "An" => Color.FromArgb(180, 83, 9),
                    "HienThi" => Color.FromArgb(22, 163, 74),
                    _ => Color.FromArgb(30, 41, 59)
                };
            }
            else if (e.ColumnIndex == colTrangThaiTaiKhoan.Index)
            {
                e.CellStyle.Font = grpChiTiet.Font;
                e.CellStyle.ForeColor = val == "BiKhoa"
                    ? Color.FromArgb(220, 38, 38)
                    : Color.FromArgb(22, 163, 74);
            }
        }

        private void btnXoaBinhLuan_Click(object? sender, EventArgs e)
        {
            XuLyHanhDong("XoaBinhLuan", "Xóa bình luận vi phạm");
        }

        private void btnAnBinhLuan_Click(object? sender, EventArgs e)
        {
            XuLyHanhDong("AnBinhLuan", "Ẩn bình luận");
        }

        private void btnTuChoiBaoCao_Click(object? sender, EventArgs e)
        {
            XuLyHanhDong("TuChoiBaoCao", "Từ chối báo cáo");
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            LamMoiChiTiet();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            TaiDanhSachBaoCao();
        }

        private void btnTaiLai_Click(object? sender, EventArgs e)
        {
            dangTaiDuLieu = true;
            try
            {
                txtTimKiem.Clear();
                if (cboLocTrangThai.Items.Count > 0)
                {
                    cboLocTrangThai.SelectedIndex = 0;
                }
            }
            finally
            {
                dangTaiDuLieu = false;
            }

            LamMoiChiTiet();
            TaiDanhSachBaoCao();
        }

        private void btnLamMoiHeThong_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoiChiTiet();
            TaiToanBoDuLieu();
        }

        private void cboLocTrangThai_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTaiDuLieu)
            {
                return;
            }

            TaiDanhSachBaoCao();
        }

        private void txtTimKiem_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDanhSachBaoCao();
            }
        }
    }
}