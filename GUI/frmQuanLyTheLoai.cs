using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3
{
    public partial class frmQuanLyTheLoai : Form
    {
        private TheLoaiBLL theLoaiBLL = new TheLoaiBLL();

        public frmQuanLyTheLoai()
        {
            InitializeComponent();
        }

        private void frmQuanLyTheLoai_Load(object sender, EventArgs e)
        {
            TaiDanhSachTheLoai();
            DinhDangBangTheLoai();
        }

        private void TaiDanhSachTheLoai()
        {
            try
            {
                dgvTheLoai.DataSource = theLoaiBLL.LayDanhSachTheLoai();
            }
            catch (Exception loi)
            {
                MessageBox.Show("Không thể tải danh sách thể loại: " + loi.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangBangTheLoai()
        {
            if (dgvTheLoai.Columns.Count == 0)
            {
                return;
            }

            if (!dgvTheLoai.Columns.Contains("STT"))
            {
                DataGridViewTextBoxColumn cotSTT = new DataGridViewTextBoxColumn();
                cotSTT.Name = "STT";
                cotSTT.HeaderText = "STT";
                cotSTT.ReadOnly = true;
                cotSTT.SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvTheLoai.Columns.Insert(0, cotSTT);
            }
            dgvTheLoai.Columns["STT"].DisplayIndex = 0;

            dgvTheLoai.CellFormatting -= dgvTheLoai_CellFormatting;
            dgvTheLoai.CellFormatting += dgvTheLoai_CellFormatting;

            dgvTheLoai.EnableHeadersVisualStyles = false;
            dgvTheLoai.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(128, 85, 217);
            dgvTheLoai.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTheLoai.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            dgvTheLoai.ColumnHeadersHeight = 36;
            dgvTheLoai.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            dgvTheLoai.RowTemplate.Height = 32;

            dgvTheLoai.Columns["MaTheLoai"].HeaderText = "Mã Thể Loại";
            dgvTheLoai.Columns["TenTheLoai"].HeaderText = "Tên Thể Loại";
            dgvTheLoai.Columns["MoTa"].HeaderText = "Mô Tả";

            dgvTheLoai.Columns["STT"].FillWeight = 8;
            dgvTheLoai.Columns["MaTheLoai"].FillWeight = 14;
            dgvTheLoai.Columns["TenTheLoai"].FillWeight = 28;
            dgvTheLoai.Columns["MoTa"].FillWeight = 50;

            CanGiuaCotSo(dgvTheLoai, "STT", "MaTheLoai");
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

        private void dgvTheLoai_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTheLoai.Columns[e.ColumnIndex].Name == "STT")
            {
                e.Value = (e.RowIndex + 1).ToString();
                e.FormattingApplied = true;
            }
        }

        private void XoaTrangONhap()
        {
            txtMaTheLoai.Clear();
            txtTenTheLoai.Clear();
            txtMoTa.Clear();
            dgvTheLoai.ClearSelection();
            txtTenTheLoai.Focus();
        }

        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow dongDangChon = dgvTheLoai.Rows[e.RowIndex];
            txtMaTheLoai.Text = dongDangChon.Cells["MaTheLoai"].Value?.ToString() ?? string.Empty;
            txtTenTheLoai.Text = dongDangChon.Cells["TenTheLoai"].Value?.ToString() ?? string.Empty;
            txtMoTa.Text = dongDangChon.Cells["MoTa"].Value?.ToString() ?? string.Empty;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            TheLoaiDTO theLoaiMoi = new TheLoaiDTO();
            theLoaiMoi.TenTheLoai = txtTenTheLoai.Text;
            theLoaiMoi.MoTa = txtMoTa.Text;

            string thongBao;
            if (theLoaiBLL.ThemTheLoai(theLoaiMoi, out thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTheLoai();
                XoaTrangONhap();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaTheLoai.Text, out int maTheLoai);

            TheLoaiDTO theLoaiCapNhat = new TheLoaiDTO();
            theLoaiCapNhat.MaTheLoai = maTheLoai;
            theLoaiCapNhat.TenTheLoai = txtTenTheLoai.Text;
            theLoaiCapNhat.MoTa = txtMoTa.Text;

            string thongBao;
            if (theLoaiBLL.SuaTheLoai(theLoaiCapNhat, out thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTheLoai();
                XoaTrangONhap();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaTheLoai.Text, out int maTheLoai);
            if (maTheLoai <= 0)
            {
                MessageBox.Show("Vui lòng chọn một thể loại trong danh sách để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa thể loại \"" + txtTenTheLoai.Text + "\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan == DialogResult.No)
            {
                return;
            }

            string thongBao;
            if (theLoaiBLL.XoaTheLoai(maTheLoai, out thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTheLoai();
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
    }
}