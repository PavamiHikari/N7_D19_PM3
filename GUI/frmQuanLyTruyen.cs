using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using N7_D19_PM3.BLL;

namespace N7_D19_PM3
{
    public partial class frmQuanLyTruyen : Form
    {
        #region 1. 

        private TruyenBLL truyenBLL = new TruyenBLL();

        public frmQuanLyTruyen()
        {
            InitializeComponent();
        }

        private void frmQuanLyTruyen_Load(object sender, EventArgs e)
        {
            TaiDanhSachTacGia();
            TaiDanhSachTruyen(0, string.Empty);
            DinhDangBangTruyen();
        }

        #endregion

        #region 2. 

        private void TaiDanhSachTacGia()
        {
            try
            {
                DataTable dtTacGia = truyenBLL.LayDanhSachTacGia();
                DataRow dongTatCa = dtTacGia.NewRow();
                dongTatCa["MaTacGia"] = 0;
                dongTatCa["ButDanh"] = "Tất cả tác giả";
                dtTacGia.Rows.InsertAt(dongTatCa, 0);

                cboTacGia.DataSource = dtTacGia;
                cboTacGia.ValueMember = "MaTacGia";
                cboTacGia.DisplayMember = "ButDanh";
                cboTacGia.SelectedIndex = 0;
            }
            catch (Exception loi)
            {
                MessageBox.Show("Không thể tải danh sách tác giả: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangBangTruyen()
        {
            if (dgvTruyen.Columns.Count == 0)
            {
                return;
            }

            if (!dgvTruyen.Columns.Contains("STT"))
            {
                DataGridViewTextBoxColumn cotSTT = new DataGridViewTextBoxColumn();
                cotSTT.Name = "STT";
                cotSTT.HeaderText = "STT";
                cotSTT.ReadOnly = true;
                cotSTT.SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvTruyen.Columns.Insert(0, cotSTT);
            }
            dgvTruyen.Columns["STT"].DisplayIndex = 0;

            dgvTruyen.CellFormatting -= dgvTruyen_CellFormatting;
            dgvTruyen.CellFormatting += dgvTruyen_CellFormatting;

            dgvTruyen.EnableHeadersVisualStyles = false;
            dgvTruyen.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(128, 85, 217);
            dgvTruyen.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTruyen.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold);
            dgvTruyen.ColumnHeadersHeight = 36;
            dgvTruyen.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            dgvTruyen.RowTemplate.Height = 32;

            if (dgvTruyen.Columns.Contains("AnhBia"))
            {
                dgvTruyen.Columns["AnhBia"].Visible = false;
            }

            dgvTruyen.Columns["MaTruyen"].HeaderText = "Mã Truyện";
            dgvTruyen.Columns["TenTruyen"].HeaderText = "Tên Truyện";
            dgvTruyen.Columns["ButDanh"].HeaderText = "Tác Giả";
            dgvTruyen.Columns["TrangThaiPhatHanh"].HeaderText = "Tình Trạng";
            dgvTruyen.Columns["TrangThaiDuyet"].HeaderText = "Duyệt";
            dgvTruyen.Columns["LuotDoc"].HeaderText = "Lượt Đọc";

            dgvTruyen.Columns["STT"].FillWeight = 7;
            dgvTruyen.Columns["MaTruyen"].FillWeight = 10;
            dgvTruyen.Columns["TenTruyen"].FillWeight = 25;
            dgvTruyen.Columns["ButDanh"].FillWeight = 17;
            dgvTruyen.Columns["TrangThaiPhatHanh"].FillWeight = 16;
            dgvTruyen.Columns["TrangThaiDuyet"].FillWeight = 14;
            dgvTruyen.Columns["LuotDoc"].FillWeight = 11;

            CanGiuaCotSo(dgvTruyen, "STT", "MaTruyen", "LuotDoc");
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

        private void dgvTruyen_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTruyen.Columns[e.ColumnIndex].Name == "STT")
            {
                e.Value = (e.RowIndex + 1).ToString();
                e.FormattingApplied = true;
            }
        }

        private void HienThiAnhBia(string duongDanAnh)
        {
            if (picAnhBia.Image != null)
            {
                picAnhBia.Image.Dispose();
                picAnhBia.Image = null;
            }

            if (string.IsNullOrWhiteSpace(duongDanAnh))
            {
                return;
            }

            try
            {
                string duongDanHopLe = string.Empty;

                if (File.Exists(duongDanAnh))
                {
                    duongDanHopLe = duongDanAnh;
                }
                else
                {
                    string thuMucChay = Application.StartupPath;
                    string duongDan1 = Path.Combine(thuMucChay, duongDanAnh);
                    string duongDan2 = Path.Combine(thuMucChay, "Images", Path.GetFileName(duongDanAnh));

                    if (File.Exists(duongDan1))
                    {
                        duongDanHopLe = duongDan1;
                    }
                    else if (File.Exists(duongDan2))
                    {
                        duongDanHopLe = duongDan2;
                    }
                }

                if (!string.IsNullOrEmpty(duongDanHopLe))
                {
                    using (FileStream luongAnh = new FileStream(duongDanHopLe, FileMode.Open, FileAccess.Read))
                    {
                        picAnhBia.Image = Image.FromStream(luongAnh);
                    }
                }
            }
            catch
            {
                picAnhBia.Image = null;
            }
        }

        private void XoaTrangThongTin()
        {
            txtMaTruyen.Clear();
            txtTenTruyen.Clear();
            txtTacGia.Clear();
            txtTrangThai.Clear();
            txtDuyet.Clear();
            txtLuotDoc.Clear();
            HienThiAnhBia(string.Empty);
            dgvTruyen.ClearSelection();
        }

        #endregion

        #region 3. 

        private void TaiDanhSachTruyen(int maTacGia, string tuKhoa)
        {
            try
            {
                dgvTruyen.DataSource = truyenBLL.TimKiemTruyen(maTacGia, tuKhoa);
            }
            catch (Exception loi)
            {
                MessageBox.Show("Không thể tải danh sách truyện: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 4. 

        private void dgvTruyen_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow dongDangChon = dgvTruyen.Rows[e.RowIndex];

            txtMaTruyen.Text = dongDangChon.Cells["MaTruyen"].Value.ToString();
            txtTenTruyen.Text = dongDangChon.Cells["TenTruyen"].Value.ToString();
            txtTacGia.Text = dongDangChon.Cells["ButDanh"].Value.ToString();
            txtTrangThai.Text = dongDangChon.Cells["TrangThaiPhatHanh"].Value.ToString();
            txtDuyet.Text = dongDangChon.Cells["TrangThaiDuyet"].Value.ToString();
            txtLuotDoc.Text = dongDangChon.Cells["LuotDoc"].Value.ToString();

            string anhBia = dongDangChon.Cells["AnhBia"].Value?.ToString() ?? string.Empty;
            HienThiAnhBia(anhBia);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            int maTacGia = 0;
            if (cboTacGia.SelectedValue != null)
            {
                int.TryParse(cboTacGia.SelectedValue.ToString(), out maTacGia);
            }

            TaiDanhSachTruyen(maTacGia, txtTimTenTruyen.Text);
            XoaTrangThongTin();
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            cboTacGia.SelectedIndex = 0;
            txtTimTenTruyen.Clear();
            TaiDanhSachTruyen(0, string.Empty);
            XoaTrangThongTin();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            XoaTrangThongTin();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaTruyen.Text, out int maTruyen);

            if (maTruyen <= 0)
            {
                MessageBox.Show("Vui lòng chọn một truyện trong danh sách để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa truyện \"" + txtTenTruyen.Text + "\" không?\n(Toàn bộ chương và dữ liệu liên quan của truyện này cũng sẽ bị xóa)",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan == DialogResult.No)
            {
                return;
            }

            string thongBao;
            bool thanhCong = truyenBLL.XoaTruyen(maTruyen, out thongBao);

            if (thanhCong)
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnTim_Click(sender, e);
            }
            else
            {
                MessageBox.Show(thongBao, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}