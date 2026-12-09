using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmQuanLyBaoCaoViPham : Form
    {
        private sealed class BienPhapItem
        {
            public string Ma { get; }
            public string TenHienThi { get; }

            public BienPhapItem(string ma, string tenHienThi)
            {
                Ma = ma;
                TenHienThi = tenHienThi;
            }
        }

        private readonly BaoCaoViPhamBLL baoCaoBLL = new BaoCaoViPhamBLL();
        private readonly int? maAdminMacDinh;
        private int maAdminDangNhap;
        private string loaiDoiTuongDangChon = string.Empty;
        private string trangThaiBaoCaoDangChon = string.Empty;
        private DataTable dtDoiTuongMoi = new DataTable();
        private bool dangTaiDuLieu;

        public frmQuanLyBaoCaoViPham(int? currentAdminId = null)
        {
            InitializeComponent();
            dgvBaoCao.AutoGenerateColumns = false;
            dgvChoXuLy.AutoGenerateColumns = false;
            maAdminMacDinh = currentAdminId;
        }

        private void frmQuanLyBaoCaoViPham_Load(object? sender, EventArgs e)
        {
            TaiToanBoDuLieu();
        }

        private void TaiToanBoDuLieu()
        {
            dangTaiDuLieu = true;
            try
            {
                if (cboLocLoai.Items.Count > 0 && cboLocLoai.SelectedIndex < 0)
                {
                    cboLocLoai.SelectedIndex = 0;
                }
                if (cboLocTrangThai.Items.Count > 0 && cboLocTrangThai.SelectedIndex < 0)
                {
                    cboLocTrangThai.SelectedIndex = 0;
                }
                if (cboLoaiDoiTuongMoi.Items.Count > 0 && cboLoaiDoiTuongMoi.SelectedIndex < 0)
                {
                    cboLoaiDoiTuongMoi.SelectedIndex = 0;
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
                TaiDuLieuTabTiepNhan();
            }
            catch (Exception ex)
            {
                lblTrangThaiCSDL.Text = "• Lỗi kết nối CSDL!";
                lblTrangThaiCSDL.ForeColor = Color.FromArgb(248, 113, 113);
                CapNhatTrangThaiChuaDangNhap();
                MessageBox.Show("Không thể tải dữ liệu báo cáo vi phạm: " + ex.Message,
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
            txtGhiChuXuLy.ReadOnly = !choPhepThaoTac;
            txtGhiChuXuLy.BackColor = choPhepThaoTac ? Color.White : Color.WhiteSmoke;

            if (!choPhepThaoTac)
            {
                btnTiepNhanXuLy.Enabled = false;
                btnHoanTatXuLy.Enabled = false;
                btnTuChoiBaoCao.Enabled = false;
                chkApDungBienPhap.Checked = false;
                chkApDungBienPhap.Enabled = false;
                cboBienPhap.Enabled = false;
                lblQuyenHan.Text = "Chưa đăng nhập Admin: chỉ xem, chưa thể xử lý.";
                lblQuyenHan.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else
            {
                CapNhatNutTheoTrangThaiBaoCao();
                lblQuyenHan.Text = "Áp dụng biện pháp trực tiếp lên đối tượng khi Hoàn tất xử lý.";
                lblQuyenHan.ForeColor = Color.FromArgb(100, 116, 139);
            }
        }

        private void CapNhatNutTheoTrangThaiBaoCao()
        {
            if (maAdminDangNhap <= 0)
            {
                btnTiepNhanXuLy.Enabled = false;
                btnHoanTatXuLy.Enabled = false;
                btnTuChoiBaoCao.Enabled = false;
                chkApDungBienPhap.Checked = false;
                chkApDungBienPhap.Enabled = false;
                cboBienPhap.Enabled = false;
                return;
            }

            if (string.IsNullOrEmpty(trangThaiBaoCaoDangChon))
            {
                btnTiepNhanXuLy.Enabled = true;
                btnHoanTatXuLy.Enabled = true;
                btnTuChoiBaoCao.Enabled = true;
                chkApDungBienPhap.Enabled = cboBienPhap.Items.Count > 0;
                cboBienPhap.Enabled = chkApDungBienPhap.Enabled && chkApDungBienPhap.Checked;
                return;
            }

            bool conChoHoacDang = trangThaiBaoCaoDangChon == "ChoXuLy" || trangThaiBaoCaoDangChon == "DangXuLy";
            btnTiepNhanXuLy.Enabled = trangThaiBaoCaoDangChon == "ChoXuLy";
            btnHoanTatXuLy.Enabled = conChoHoacDang;
            btnTuChoiBaoCao.Enabled = conChoHoacDang;

            chkApDungBienPhap.Enabled = conChoHoacDang && cboBienPhap.Items.Count > 0;
            if (!chkApDungBienPhap.Enabled)
            {
                chkApDungBienPhap.Checked = false;
            }
            cboBienPhap.Enabled = chkApDungBienPhap.Enabled && chkApDungBienPhap.Checked;
        }

        private void TaiDanhSachBaoCao(int? maBaoCaoCanChon = null)
        {
            string loai = cboLocLoai.SelectedItem?.ToString() ?? string.Empty;
            if (loai == "Tất cả")
            {
                loai = string.Empty;
            }

            string trangThai = cboLocTrangThai.SelectedItem?.ToString() ?? string.Empty;
            if (trangThai == "Tất cả")
            {
                trangThai = string.Empty;
            }

            DataTable dt = baoCaoBLL.LayDanhSachBaoCaoViPham(loai, trangThai, txtTimKiem.Text);
            dgvBaoCao.DataSource = dt;
            lblTongKet.Text = $"Tổng số báo cáo: {dt.Rows.Count}";

            dgvChoXuLy.DataSource = baoCaoBLL.LayDanhSachBaoCaoViPham(string.Empty, "ChoXuLy", string.Empty);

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

        private void TaiDuLieuTabTiepNhan()
        {
            DataTable dtNguoiBC = baoCaoBLL.LayDanhSachNguoiBaoCao();
            cboNguoiBaoCaoMoi.DataSource = dtNguoiBC;
            cboNguoiBaoCaoMoi.DisplayMember = "HienThi";
            cboNguoiBaoCaoMoi.ValueMember = "MaNguoiDung";
            if (dtNguoiBC.Rows.Count > 0)
            {
                cboNguoiBaoCaoMoi.SelectedIndex = 0;
            }

            TaiDanhSachDoiTuongMoi();
        }

        private void TaiDanhSachDoiTuongMoi()
        {
            string loai = cboLoaiDoiTuongMoi.SelectedItem?.ToString() ?? "NguoiDung";
            dtDoiTuongMoi = baoCaoBLL.LayDanhSachDoiTuongTheoLoai(loai);
            cboDoiTuongMoi.DataSource = dtDoiTuongMoi;
            cboDoiTuongMoi.DisplayMember = "HienThi";
            cboDoiTuongMoi.ValueMember = "MaDoiTuong";

            if (dtDoiTuongMoi.Rows.Count > 0)
            {
                cboDoiTuongMoi.SelectedIndex = 0;
                CapNhatTrangThaiDoiTuongMoi();
            }
            else
            {
                txtTrangThaiDoiTuongMoi.Text = "Chưa có dữ liệu";
            }
        }

        private void CapNhatTrangThaiDoiTuongMoi()
        {
            if (cboDoiTuongMoi.SelectedIndex >= 0 && cboDoiTuongMoi.SelectedIndex < dtDoiTuongMoi.Rows.Count)
            {
                txtTrangThaiDoiTuongMoi.Text = dtDoiTuongMoi.Rows[cboDoiTuongMoi.SelectedIndex]["TrangThaiHienTai"]?.ToString() ?? string.Empty;
            }
            else
            {
                txtTrangThaiDoiTuongMoi.Clear();
            }
        }

        private void NapBienPhapTheoLoai(string loaiDoiTuong)
        {
            var items = new List<BienPhapItem>();
            switch (loaiDoiTuong)
            {
                case "NguoiDung":
                    items.Add(new BienPhapItem("KhoaTaiKhoan", "Khóa tài khoản người dùng (BiKhoa)"));
                    break;
                case "TacGia":
                    items.Add(new BienPhapItem("TamNgungTacGia", "Tạm ngưng tác giả (TamNgung)"));
                    items.Add(new BienPhapItem("KhoaTacGia", "Khóa hồ sơ tác giả (BiKhoa)"));
                    items.Add(new BienPhapItem("KhoaTacGiaVaTaiKhoan", "Khóa hồ sơ tác giả & tài khoản liên kết"));
                    break;
                case "Truyen":
                    items.Add(new BienPhapItem("TamNgungTruyen", "Tạm ngưng phát hành truyện (TamNgung)"));
                    items.Add(new BienPhapItem("YeuCauChinhSuaTruyen", "Yêu cầu chỉnh sửa truyện (YeuCauChinhSua)"));
                    items.Add(new BienPhapItem("TuChoiTruyen", "Từ chối duyệt & tạm ngưng truyện (TuChoi)"));
                    break;
                case "Tap":
                    items.Add(new BienPhapItem("AnTap", "Ẩn tập truyện (An)"));
                    items.Add(new BienPhapItem("BanNhapTap", "Đưa tập truyện về Bản nháp (BanNhap)"));
                    break;
                case "Chuong":
                    items.Add(new BienPhapItem("AnChuong", "Ẩn chương truyện (An)"));
                    items.Add(new BienPhapItem("BanNhapChuong", "Đưa chương truyện về Bản nháp (BanNhap)"));
                    break;
            }

            cboBienPhap.DataSource = items;
            cboBienPhap.DisplayMember = nameof(BienPhapItem.TenHienThi);
            cboBienPhap.ValueMember = nameof(BienPhapItem.Ma);
            if (items.Count > 0)
            {
                cboBienPhap.SelectedIndex = 0;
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
            loaiDoiTuongDangChon = row.Cells[colLoaiDoiTuong.Name].Value?.ToString() ?? string.Empty;
            trangThaiBaoCaoDangChon = row.Cells[colTrangThai.Name].Value?.ToString() ?? string.Empty;

            txtMaBaoCao.Text = row.Cells[colMaBaoCao.Name].Value?.ToString() ?? string.Empty;
            txtTrangThaiBC.Text = trangThaiBaoCaoDangChon;
            ToMauTrangThaiBaoCao(trangThaiBaoCaoDangChon);

            txtLoaiDoiTuong.Text = row.Cells[colLoaiDoiTuongHienThi.Name].Value?.ToString() ?? string.Empty;
            txtTenDoiTuong.Text = row.Cells[colTenDoiTuong.Name].Value?.ToString() ?? string.Empty;
            txtTrangThaiDT.Text = row.Cells[colTrangThaiDoiTuong.Name].Value?.ToString() ?? string.Empty;
            txtNguoiBaoCao.Text = row.Cells[colNguoiBaoCao.Name].Value?.ToString() ?? string.Empty;
            txtChiTietDT.Text = row.Cells[colChiTietDoiTuong.Name].Value?.ToString() ?? string.Empty;

            if (DateTime.TryParse(row.Cells[colNgayBaoCao.Name].Value?.ToString(), out DateTime ngayBC))
            {
                txtNgayBaoCao.Text = ngayBC.ToString("dd/MM/yyyy HH:mm");
            }
            else
            {
                txtNgayBaoCao.Clear();
            }

            txtSoBaoCao.Text = row.Cells[colSoBaoCaoCungDoiTuong.Name].Value?.ToString() ?? "0";
            txtLiDo.Text = row.Cells[colLiDo.Name].Value?.ToString() ?? string.Empty;
            txtGhiChuXuLy.Text = row.Cells[colGhiChuXuLy.Name].Value?.ToString() ?? string.Empty;

            NapBienPhapTheoLoai(loaiDoiTuongDangChon);
            chkApDungBienPhap.Checked = false;
            CapNhatNutTheoTrangThaiBaoCao();
        }

        private void ToMauTrangThaiBaoCao(string trangThai)
        {
            txtTrangThaiBC.ForeColor = trangThai switch
            {
                "ChoXuLy" => Color.FromArgb(180, 83, 9),
                "DangXuLy" => Color.FromArgb(37, 99, 235),
                "DaXuLy" => Color.FromArgb(22, 163, 74),
                "TuChoi" => Color.FromArgb(100, 116, 139),
                _ => Color.FromArgb(30, 41, 59)
            };
        }

        private void LamMoiChiTiet()
        {
            loaiDoiTuongDangChon = string.Empty;
            trangThaiBaoCaoDangChon = string.Empty;
            txtMaBaoCao.Clear();
            txtTrangThaiBC.Clear();
            txtTrangThaiBC.ForeColor = Color.FromArgb(30, 41, 59);
            txtLoaiDoiTuong.Clear();
            txtTenDoiTuong.Clear();
            txtTrangThaiDT.Clear();
            txtNguoiBaoCao.Clear();
            txtChiTietDT.Clear();
            txtNgayBaoCao.Clear();
            txtSoBaoCao.Clear();
            txtLiDo.Clear();
            txtGhiChuXuLy.Clear();
            cboBienPhap.DataSource = null;
            chkApDungBienPhap.Checked = false;
            CapNhatNutTheoTrangThaiBaoCao();
            dgvBaoCao.ClearSelection();
        }

        private void XuLyBaoCao(string trangThaiMoi, string moTaXacNhan)
        {
            if (maAdminDangNhap <= 0)
            {
                MessageBox.Show("Admin chưa đăng nhập! Vui lòng đăng nhập tài khoản Admin trước khi thao tác xử lý.",
                    "Chưa đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMaBaoCao.Text, out int maBaoCao) || maBaoCao <= 0)
            {
                MessageBox.Show("Vui lòng chọn một báo cáo vi phạm trên bảng để xử lý!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool apDungBienPhap = trangThaiMoi == "DaXuLy" && chkApDungBienPhap.Checked;
            string maBienPhap = apDungBienPhap ? (cboBienPhap.SelectedValue?.ToString() ?? string.Empty) : string.Empty;
            string tenBienPhap = apDungBienPhap ? cboBienPhap.Text : string.Empty;

            string chiTietBienPhap = apDungBienPhap
                ? $"\n• Biện pháp áp dụng: [{tenBienPhap}]"
                : string.Empty;

            if (MessageBox.Show(
                $"Xác nhận [{moTaXacNhan}] cho báo cáo #{maBaoCao} ({txtLoaiDoiTuong.Text}: {txtTenDoiTuong.Text})?\n• Admin xử lý: {txtAdminXuLy.Text}{chiTietBienPhap}",
                "Xác nhận xử lý báo cáo",
                MessageBoxButtons.YesNo,
                apDungBienPhap || trangThaiMoi == "TuChoi" ? MessageBoxIcon.Warning : MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            BaoCaoViPhamDTO dto = new BaoCaoViPhamDTO
            {
                MaBaoCao = maBaoCao,
                MaAdminXuLy = maAdminDangNhap,
                TrangThai = trangThaiMoi,
                GhiChuXuLy = txtGhiChuXuLy.Text,
                ApDungBienPhap = apDungBienPhap,
                BienPhap = maBienPhap
            };

            if (baoCaoBLL.XuLyBaoCaoViPham(dto, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachBaoCao(maBaoCao);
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

            if (e.ColumnIndex == colTrangThai.Index)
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
            else if (e.ColumnIndex == colTrangThaiDoiTuong.Index)
            {
                e.CellStyle.Font = grpChiTiet.Font;
                e.CellStyle.ForeColor = val switch
                {
                    "BiKhoa" or "TuChoi" => Color.FromArgb(220, 38, 38),
                    "TamNgung" or "An" or "YeuCauChinhSua" => Color.FromArgb(180, 83, 9),
                    "HoatDong" or "DaXuatBan" => Color.FromArgb(22, 163, 74),
                    _ => Color.FromArgb(30, 41, 59)
                };
            }
        }

        private void chkApDungBienPhap_CheckedChanged(object? sender, EventArgs e)
        {
            cboBienPhap.Enabled = maAdminDangNhap > 0 && chkApDungBienPhap.Enabled && chkApDungBienPhap.Checked;
        }

        private void btnTiepNhanXuLy_Click(object? sender, EventArgs e)
        {
            XuLyBaoCao("DangXuLy", "Tiếp nhận xử lý");
        }

        private void btnHoanTatXuLy_Click(object? sender, EventArgs e)
        {
            XuLyBaoCao("DaXuLy", "Hoàn tất xử lý");
        }

        private void btnTuChoiBaoCao_Click(object? sender, EventArgs e)
        {
            XuLyBaoCao("TuChoi", "Từ chối báo cáo");
        }

        private void btnLamMoiChiTiet_Click(object? sender, EventArgs e)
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
                if (cboLocLoai.Items.Count > 0) cboLocLoai.SelectedIndex = 0;
                if (cboLocTrangThai.Items.Count > 0) cboLocTrangThai.SelectedIndex = 0;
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

        private void cboLocFilter_SelectedIndexChanged(object? sender, EventArgs e)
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

        private void cboLoaiDoiTuongMoi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangTaiDuLieu)
            {
                return;
            }

            TaiDanhSachDoiTuongMoi();
        }

        private void cboDoiTuongMoi_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatTrangThaiDoiTuongMoi();
        }

        private void btnGuiBaoCao_Click(object? sender, EventArgs e)
        {
            if (cboNguoiBaoCaoMoi.SelectedValue == null ||
                !int.TryParse(cboNguoiBaoCaoMoi.SelectedValue.ToString(), out int maNguoiBaoCao))
            {
                MessageBox.Show("Vui lòng chọn người báo cáo hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboDoiTuongMoi.SelectedValue == null ||
                !int.TryParse(cboDoiTuongMoi.SelectedValue.ToString(), out int maDoiTuong))
            {
                MessageBox.Show("Vui lòng chọn đối tượng bị báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BaoCaoViPhamDTO dto = new BaoCaoViPhamDTO
            {
                MaNguoiBaoCao = maNguoiBaoCao,
                LoaiDoiTuong = cboLoaiDoiTuongMoi.SelectedItem?.ToString() ?? string.Empty,
                MaDoiTuong = maDoiTuong,
                LiDo = txtLiDoMoi.Text
            };

            if (baoCaoBLL.TiepNhanBaoCaoMoi(dto, out int maBaoCaoMoi, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtLiDoMoi.Clear();
                TaiDanhSachBaoCao(maBaoCaoMoi);
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoiTiepNhan_Click(object? sender, EventArgs e)
        {
            txtLiDoMoi.Clear();
            if (cboNguoiBaoCaoMoi.Items.Count > 0) cboNguoiBaoCaoMoi.SelectedIndex = 0;
            if (cboLoaiDoiTuongMoi.Items.Count > 0) cboLoaiDoiTuongMoi.SelectedIndex = 0;
        }
    }
}

