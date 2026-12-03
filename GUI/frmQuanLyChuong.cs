using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3
{
    public partial class frmQuanLyChuong : Form
    {
        #region 1. 

        private ChuongBLL chuongBLL = new ChuongBLL();
        private bool dangTaiComboBox = false;

        public frmQuanLyChuong()
        {
            InitializeComponent();
        }

        private void frmQuanLyChuong_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBoxTrangThai();
            TaiDanhSachTruyenVaoComboBox();
            TaiDanhSachChuong(0);
            DinhDangBangChuong();
        }

        #endregion

        #region 2. 

        private void KhoiTaoComboBoxTrangThai()
        {
            DataTable dtTrangThai = new DataTable();
            dtTrangThai.Columns.Add("MaTrangThai", typeof(string));
            dtTrangThai.Columns.Add("TenTrangThai", typeof(string));

            dtTrangThai.Rows.Add("BanNhap", "Bản nháp");
            dtTrangThai.Rows.Add("DaXuatBan", "Đã xuất bản");
            dtTrangThai.Rows.Add("An", "Ẩn");

            cboTrangThai.DataSource = dtTrangThai;
            cboTrangThai.ValueMember = "MaTrangThai";
            cboTrangThai.DisplayMember = "TenTrangThai";
            cboTrangThai.SelectedValue = "BanNhap";
        }

        private void TaiDanhSachTruyenVaoComboBox()
        {
            try
            {
                dangTaiComboBox = true;

                DataTable dtTruyenNhap = chuongBLL.LayDanhSachTruyen();
                cboTruyen.DataSource = dtTruyenNhap;
                cboTruyen.ValueMember = "MaTruyen";
                cboTruyen.DisplayMember = "TenTruyen";

                DataTable dtTruyenLoc = chuongBLL.LayDanhSachTruyen();
                DataRow dongTatCa = dtTruyenLoc.NewRow();
                dongTatCa["MaTruyen"] = 0;
                dongTatCa["TenTruyen"] = "-- Tất cả truyện --";
                dtTruyenLoc.Rows.InsertAt(dongTatCa, 0);

                cboLocTruyen.DataSource = dtTruyenLoc;
                cboLocTruyen.ValueMember = "MaTruyen";
                cboLocTruyen.DisplayMember = "TenTruyen";
                cboLocTruyen.SelectedIndex = 0;
            }
            catch (Exception loi)
            {
                MessageBox.Show("Không thể tải danh sách truyện: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                dangTaiComboBox = false;
            }
        }

        private void DinhDangBangChuong()
        {
            if (dgvChuong.Columns.Count == 0)
            {
                return;
            }

            if (!dgvChuong.Columns.Contains("STT"))
            {
                DataGridViewTextBoxColumn cotSTT = new DataGridViewTextBoxColumn();
                cotSTT.Name = "STT";
                cotSTT.HeaderText = "STT";
                cotSTT.ReadOnly = true;
                cotSTT.SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvChuong.Columns.Insert(0, cotSTT);
            }
            dgvChuong.Columns["STT"].DisplayIndex = 0;

            dgvChuong.EnableHeadersVisualStyles = false;
            dgvChuong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(128, 85, 217);
            dgvChuong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChuong.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvChuong.ColumnHeadersHeight = 36;
            dgvChuong.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            dgvChuong.RowTemplate.Height = 32;

            dgvChuong.Columns["MaTruyen"].Visible = false;
            dgvChuong.Columns["NoiDung"].Visible = false;

            dgvChuong.Columns["MaChuong"].HeaderText = "Mã Chương";
            dgvChuong.Columns["TenTruyen"].HeaderText = "Tên Truyện";
            dgvChuong.Columns["SoChuong"].HeaderText = "Số Chương";
            dgvChuong.Columns["TieuDe"].HeaderText = "Tiêu Đề Chương";
            dgvChuong.Columns["TrangThaiXuatBan"].HeaderText = "Trạng Thái";
            dgvChuong.Columns["LuotDoc"].HeaderText = "Lượt Đọc";
            dgvChuong.Columns["NgayTao"].HeaderText = "Ngày Tạo";
            dgvChuong.Columns["NgayCapNhat"].HeaderText = "Cập Nhật";

            dgvChuong.Columns["STT"].FillWeight = 6;
            dgvChuong.Columns["MaChuong"].FillWeight = 9;
            dgvChuong.Columns["TenTruyen"].FillWeight = 22;
            dgvChuong.Columns["SoChuong"].FillWeight = 10;
            dgvChuong.Columns["TieuDe"].FillWeight = 20;
            dgvChuong.Columns["TrangThaiXuatBan"].FillWeight = 11;
            dgvChuong.Columns["LuotDoc"].FillWeight = 8;
            dgvChuong.Columns["NgayTao"].FillWeight = 11;
            dgvChuong.Columns["NgayCapNhat"].FillWeight = 11;

            CanGiuaCotSo(dgvChuong, "STT", "MaChuong", "SoChuong", "LuotDoc");
        }

        private void CanGiuaCotSo(DataGridView bang, params string[] tenCacCot)
        {
            foreach (string tenCot in tenCacCot)
            {
                if (bang.Columns.Contains(tenCot))
                {
                    bang.Columns[tenCot].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    bang.Columns[tenCot].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void XoaTrangONhap()
        {
            txtMaChuong.Clear();
            txtLuotDoc.Text = "0";
            nudSoChuong.Value = 1;
            txtTieuDe.Clear();
            txtNoiDung.Clear();
            cboTrangThai.SelectedValue = "BanNhap";

            int maTruyenDangLoc = LayMaTruyenDangLoc();
            if (maTruyenDangLoc > 0)
            {
                cboTruyen.SelectedValue = maTruyenDangLoc;
            }
            else if (cboTruyen.Items.Count > 0)
            {
                cboTruyen.SelectedIndex = 0;
            }

            dgvChuong.ClearSelection();
            txtTieuDe.Focus();
        }

        #endregion

        #region 3. 

        private int LayMaTruyenDangLoc()
        {
            if (cboLocTruyen.SelectedValue != null && int.TryParse(cboLocTruyen.SelectedValue.ToString(), out int maTruyen))
            {
                return maTruyen;
            }
            return 0;
        }

        private void TaiDanhSachChuong(int maTruyenLoc)
        {
            try
            {
                dgvChuong.DataSource = chuongBLL.LayDanhSachChuong(maTruyenLoc);
            }
            catch (Exception loi)
            {
                MessageBox.Show("Không thể tải danh sách chương: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 4. 

        private void cboLocTruyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiComboBox)
            {
                return;
            }

            int maTruyenLoc = LayMaTruyenDangLoc();
            TaiDanhSachChuong(maTruyenLoc);
        }

        private void dgvChuong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            string tenCot = dgvChuong.Columns[e.ColumnIndex].Name;
            if (tenCot == "STT")
            {
                e.Value = (e.RowIndex + 1).ToString();
                e.FormattingApplied = true;
                return;
            }

            if (e.Value == null)
            {
                return;
            }

            if (tenCot == "TrangThaiXuatBan")
            {
                string maTrangThai = e.Value.ToString();
                if (maTrangThai == "BanNhap")
                {
                    e.Value = "Bản nháp";
                }
                else if (maTrangThai == "DaXuatBan")
                {
                    e.Value = "Đã xuất bản";
                }
                else if (maTrangThai == "An")
                {
                    e.Value = "Ẩn";
                }
                e.FormattingApplied = true;
            }
            else if (tenCot == "NgayTao" || tenCot == "NgayCapNhat")
            {
                if (e.Value is DateTime thoiGian)
                {
                    e.Value = thoiGian.ToString("dd/MM/yyyy HH:mm");
                    e.FormattingApplied = true;
                }
            }
        }

        private void dgvChuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow dongDangChon = dgvChuong.Rows[e.RowIndex];

            txtMaChuong.Text = dongDangChon.Cells["MaChuong"].Value.ToString();
            cboTruyen.SelectedValue = Convert.ToInt32(dongDangChon.Cells["MaTruyen"].Value);
            nudSoChuong.Value = Convert.ToDecimal(dongDangChon.Cells["SoChuong"].Value);
            txtTieuDe.Text = dongDangChon.Cells["TieuDe"].Value?.ToString() ?? string.Empty;
            txtNoiDung.Text = dongDangChon.Cells["NoiDung"].Value?.ToString() ?? string.Empty;
            cboTrangThai.SelectedValue = dongDangChon.Cells["TrangThaiXuatBan"].Value.ToString();
            txtLuotDoc.Text = dongDangChon.Cells["LuotDoc"].Value.ToString();
        }

        #endregion

        #region 5. Sự kiện các nút bấm chức năng

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboTruyen.SelectedValue == null)
            {
                MessageBox.Show("Chưa có dữ liệu truyện để thêm chương!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChuongDTO chuongMoi = new ChuongDTO();
            chuongMoi.MaTruyen = Convert.ToInt32(cboTruyen.SelectedValue);
            chuongMoi.SoChuong = Convert.ToInt32(nudSoChuong.Value);
            chuongMoi.TieuDe = txtTieuDe.Text;
            chuongMoi.NoiDung = txtNoiDung.Text;
            chuongMoi.TrangThaiXuatBan = cboTrangThai.SelectedValue?.ToString() ?? "BanNhap";

            string thongBao;
            bool thanhCong = chuongBLL.ThemChuong(chuongMoi, out thongBao);

            if (thanhCong)
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachChuong(LayMaTruyenDangLoc());
                XoaTrangONhap();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaChuong.Text, out int maChuong);

            ChuongDTO chuongCapNhat = new ChuongDTO();
            chuongCapNhat.MaChuong = maChuong;
            chuongCapNhat.MaTruyen = cboTruyen.SelectedValue != null ? Convert.ToInt32(cboTruyen.SelectedValue) : 0;
            chuongCapNhat.SoChuong = Convert.ToInt32(nudSoChuong.Value);
            chuongCapNhat.TieuDe = txtTieuDe.Text;
            chuongCapNhat.NoiDung = txtNoiDung.Text;
            chuongCapNhat.TrangThaiXuatBan = cboTrangThai.SelectedValue?.ToString() ?? "BanNhap";

            string thongBao;
            bool thanhCong = chuongBLL.SuaChuong(chuongCapNhat, out thongBao);

            if (thanhCong)
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachChuong(LayMaTruyenDangLoc());
                XoaTrangONhap();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaChuong.Text, out int maChuong);

            if (maChuong <= 0)
            {
                MessageBox.Show("Vui lòng chọn một chương trong danh sách để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa Chương " + nudSoChuong.Value + " không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan == DialogResult.No)
            {
                return;
            }

            string thongBao;
            bool thanhCong = chuongBLL.XoaChuong(maChuong, out thongBao);

            if (thanhCong)
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachChuong(LayMaTruyenDangLoc());
                XoaTrangONhap();
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaTrangONhap();
        }

        #endregion
    }
}