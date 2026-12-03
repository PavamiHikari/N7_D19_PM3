using System.Drawing;
using System.Windows.Forms;
namespace N7_D19_PM3.GUI
{
    partial class frmTacGia
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            dgvTacGia = new DataGridView();
            pnlSearchTG = new Panel();
            cboLocTrangThai_TG = new ComboBox();
            lblLocTrangThai_TG = new Label();
            btnTimKiem_TG = new Button();
            txtTimKiem_TG = new TextBox();
            lblTim_TG = new Label();
            grpThongTinTacGia = new GroupBox();
            picAvatar_TG = new PictureBox();
            btnNhapMoi_TG = new Button();
            btnXoa_TG = new Button();
            btnCapNhat_TG = new Button();
            btnThem_TG = new Button();
            txtGioiThieu_TG = new TextBox();
            lblGioiThieu_TG = new Label();
            cboTrangThai_TG = new ComboBox();
            lblTrangThai_TG = new Label();
            cboTaiKhoan_TG = new ComboBox();
            lblTaiKhoan_TG = new Label();
            btnChonAnh_TG = new Button();
            txtAnh_TG = new TextBox();
            lblAnh_TG = new Label();
            txtButDanh_TG = new TextBox();
            lblButDanh_TG = new Label();
            txtMa_TG = new TextBox();
            lblMa_TG = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTacGia).BeginInit();
            pnlSearchTG.SuspendLayout();
            grpThongTinTacGia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar_TG).BeginInit();
            SuspendLayout();

            // 
            // dgvTacGia
            // 
            dgvTacGia.AllowUserToAddRows = false;
            dgvTacGia.AllowUserToDeleteRows = false;
            dgvTacGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTacGia.BackgroundColor = Color.White;
            dgvTacGia.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvTacGia.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvTacGia.ColumnHeadersHeight = 36;
            dgvTacGia.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle6.SelectionForeColor = Color.Black;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvTacGia.DefaultCellStyle = dataGridViewCellStyle6;
            dgvTacGia.Dock = DockStyle.Fill;
            dgvTacGia.EnableHeadersVisualStyles = false;
            dgvTacGia.GridColor = Color.FromArgb(226, 232, 240);
            dgvTacGia.Location = new Point(14, 434);
            dgvTacGia.Margin = new Padding(3, 4, 3, 4);
            dgvTacGia.MultiSelect = false;
            dgvTacGia.Name = "dgvTacGia";
            dgvTacGia.ReadOnly = true;
            dgvTacGia.RowHeadersVisible = false;
            dgvTacGia.RowHeadersWidth = 51;
            dgvTacGia.RowTemplate.Height = 30;
            dgvTacGia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTacGia.Size = new Size(1363, 400);
            dgvTacGia.TabIndex = 2;

            // 
            // pnlSearchTG
            // 
            pnlSearchTG.BackColor = Color.FromArgb(248, 250, 252);
            pnlSearchTG.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchTG.Controls.Add(cboLocTrangThai_TG);
            pnlSearchTG.Controls.Add(lblLocTrangThai_TG);
            pnlSearchTG.Controls.Add(btnTimKiem_TG);
            pnlSearchTG.Controls.Add(txtTimKiem_TG);
            pnlSearchTG.Controls.Add(lblTim_TG);
            pnlSearchTG.Dock = DockStyle.Top;
            pnlSearchTG.Location = new Point(14, 365);
            pnlSearchTG.Margin = new Padding(3, 4, 3, 4);
            pnlSearchTG.Name = "pnlSearchTG";
            pnlSearchTG.Size = new Size(1363, 69);
            pnlSearchTG.TabIndex = 1;

            // 
            // cboLocTrangThai_TG
            // 
            cboLocTrangThai_TG.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai_TG.Font = new Font("Segoe UI", 9.5F);
            cboLocTrangThai_TG.FormattingEnabled = true;
            cboLocTrangThai_TG.Items.AddRange(new object[] { "Tất cả", "HoatDong", "TamNgung", "BiKhoa" });
            cboLocTrangThai_TG.Location = new Point(646, 15);
            cboLocTrangThai_TG.Margin = new Padding(3, 4, 3, 4);
            cboLocTrangThai_TG.Name = "cboLocTrangThai_TG";
            cboLocTrangThai_TG.Size = new Size(182, 29);
            cboLocTrangThai_TG.TabIndex = 4;

            // 
            // lblLocTrangThai_TG
            // 
            lblLocTrangThai_TG.AutoSize = true;
            lblLocTrangThai_TG.Font = new Font("Segoe UI", 9.5F);
            lblLocTrangThai_TG.Location = new Point(549, 20);
            lblLocTrangThai_TG.Name = "lblLocTrangThai_TG";
            lblLocTrangThai_TG.Size = new Size(82, 21);
            lblLocTrangThai_TG.TabIndex = 3;
            lblLocTrangThai_TG.Text = "Trạng thái:";

            // 
            // btnTimKiem_TG
            // 
            btnTimKiem_TG.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem_TG.Cursor = Cursors.Hand;
            btnTimKiem_TG.FlatAppearance.BorderSize = 0;
            btnTimKiem_TG.FlatStyle = FlatStyle.Flat;
            btnTimKiem_TG.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem_TG.ForeColor = Color.White;
            btnTimKiem_TG.Location = new Point(851, 12);
            btnTimKiem_TG.Margin = new Padding(3, 4, 3, 4);
            btnTimKiem_TG.Name = "btnTimKiem_TG";
            btnTimKiem_TG.Size = new Size(120, 43);
            btnTimKiem_TG.TabIndex = 2;
            btnTimKiem_TG.Text = "Tìm kiếm";
            btnTimKiem_TG.UseVisualStyleBackColor = false;

            // 
            // txtTimKiem_TG
            // 
            txtTimKiem_TG.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem_TG.Location = new Point(143, 16);
            txtTimKiem_TG.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem_TG.Name = "txtTimKiem_TG";
            txtTimKiem_TG.Size = new Size(382, 29);
            txtTimKiem_TG.TabIndex = 1;

            // 
            // lblTim_TG
            // 
            lblTim_TG.AutoSize = true;
            lblTim_TG.Font = new Font("Segoe UI", 9.5F);
            lblTim_TG.Location = new Point(18, 20);
            lblTim_TG.Name = "lblTim_TG";
            lblTim_TG.Size = new Size(105, 21);
            lblTim_TG.TabIndex = 0;
            lblTim_TG.Text = "Tìm bút danh:";

            // 
            // grpThongTinTacGia
            // 
            grpThongTinTacGia.Controls.Add(picAvatar_TG);
            grpThongTinTacGia.Controls.Add(btnNhapMoi_TG);
            grpThongTinTacGia.Controls.Add(btnXoa_TG);
            grpThongTinTacGia.Controls.Add(btnCapNhat_TG);
            grpThongTinTacGia.Controls.Add(btnThem_TG);
            grpThongTinTacGia.Controls.Add(txtGioiThieu_TG);
            grpThongTinTacGia.Controls.Add(lblGioiThieu_TG);
            grpThongTinTacGia.Controls.Add(cboTrangThai_TG);
            grpThongTinTacGia.Controls.Add(lblTrangThai_TG);
            grpThongTinTacGia.Controls.Add(cboTaiKhoan_TG);
            grpThongTinTacGia.Controls.Add(lblTaiKhoan_TG);
            grpThongTinTacGia.Controls.Add(btnChonAnh_TG);
            grpThongTinTacGia.Controls.Add(txtAnh_TG);
            grpThongTinTacGia.Controls.Add(lblAnh_TG);
            grpThongTinTacGia.Controls.Add(txtButDanh_TG);
            grpThongTinTacGia.Controls.Add(lblButDanh_TG);
            grpThongTinTacGia.Controls.Add(txtMa_TG);
            grpThongTinTacGia.Controls.Add(lblMa_TG);
            grpThongTinTacGia.Dock = DockStyle.Top;
            grpThongTinTacGia.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTinTacGia.Location = new Point(14, 16);
            grpThongTinTacGia.Margin = new Padding(3, 4, 3, 4);
            grpThongTinTacGia.Name = "grpThongTinTacGia";
            grpThongTinTacGia.Padding = new Padding(3, 4, 3, 4);
            grpThongTinTacGia.Size = new Size(1363, 349);
            grpThongTinTacGia.TabIndex = 0;
            grpThongTinTacGia.TabStop = false;
            grpThongTinTacGia.Text = "Thông tin Hồ sơ Tác giả";

            // 
            // picAvatar_TG
            // 
            picAvatar_TG.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAvatar_TG.BackColor = Color.FromArgb(226, 232, 240);
            picAvatar_TG.BorderStyle = BorderStyle.FixedSingle;
            picAvatar_TG.Location = new Point(990, 33);
            picAvatar_TG.Margin = new Padding(3, 4, 3, 4);
            picAvatar_TG.Name = "picAvatar_TG";
            picAvatar_TG.Size = new Size(348, 293);
            picAvatar_TG.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar_TG.TabIndex = 17;
            picAvatar_TG.TabStop = false;

            // 
            // btnNhapMoi_TG
            // 
            btnNhapMoi_TG.BackColor = Color.FromArgb(100, 116, 139);
            btnNhapMoi_TG.Cursor = Cursors.Hand;
            btnNhapMoi_TG.FlatAppearance.BorderSize = 0;
            btnNhapMoi_TG.FlatStyle = FlatStyle.Flat;
            btnNhapMoi_TG.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNhapMoi_TG.ForeColor = Color.White;
            btnNhapMoi_TG.Location = new Point(486, 277);
            btnNhapMoi_TG.Margin = new Padding(3, 4, 3, 4);
            btnNhapMoi_TG.Name = "btnNhapMoi_TG";
            btnNhapMoi_TG.Size = new Size(131, 51);
            btnNhapMoi_TG.TabIndex = 16;
            btnNhapMoi_TG.Text = "Nhập mới";
            btnNhapMoi_TG.UseVisualStyleBackColor = false;

            // 
            // btnXoa_TG
            // 
            btnXoa_TG.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa_TG.Cursor = Cursors.Hand;
            btnXoa_TG.FlatAppearance.BorderSize = 0;
            btnXoa_TG.FlatStyle = FlatStyle.Flat;
            btnXoa_TG.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa_TG.ForeColor = Color.White;
            btnXoa_TG.Location = new Point(349, 277);
            btnXoa_TG.Margin = new Padding(3, 4, 3, 4);
            btnXoa_TG.Name = "btnXoa_TG";
            btnXoa_TG.Size = new Size(120, 51);
            btnXoa_TG.TabIndex = 15;
            btnXoa_TG.Text = "Xóa";
            btnXoa_TG.UseVisualStyleBackColor = false;

            // 
            // btnCapNhat_TG
            // 
            btnCapNhat_TG.BackColor = Color.FromArgb(37, 99, 235);
            btnCapNhat_TG.Cursor = Cursors.Hand;
            btnCapNhat_TG.FlatAppearance.BorderSize = 0;
            btnCapNhat_TG.FlatStyle = FlatStyle.Flat;
            btnCapNhat_TG.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat_TG.ForeColor = Color.White;
            btnCapNhat_TG.Location = new Point(194, 277);
            btnCapNhat_TG.Margin = new Padding(3, 4, 3, 4);
            btnCapNhat_TG.Name = "btnCapNhat_TG";
            btnCapNhat_TG.Size = new Size(137, 51);
            btnCapNhat_TG.TabIndex = 14;
            btnCapNhat_TG.Text = "Cập nhật";
            btnCapNhat_TG.UseVisualStyleBackColor = false;

            // 
            // btnThem_TG
            // 
            btnThem_TG.BackColor = Color.FromArgb(40, 167, 69);
            btnThem_TG.Cursor = Cursors.Hand;
            btnThem_TG.FlatAppearance.BorderSize = 0;
            btnThem_TG.FlatStyle = FlatStyle.Flat;
            btnThem_TG.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem_TG.ForeColor = Color.White;
            btnThem_TG.Location = new Point(23, 277);
            btnThem_TG.Margin = new Padding(3, 4, 3, 4);
            btnThem_TG.Name = "btnThem_TG";
            btnThem_TG.Size = new Size(154, 51);
            btnThem_TG.TabIndex = 13;
            btnThem_TG.Text = "+ Thêm Tác giả";
            btnThem_TG.UseVisualStyleBackColor = false;

            // 
            // txtGioiThieu_TG
            // 
            txtGioiThieu_TG.Font = new Font("Segoe UI", 9.5F);
            txtGioiThieu_TG.Location = new Point(154, 195);
            txtGioiThieu_TG.Margin = new Padding(3, 4, 3, 4);
            txtGioiThieu_TG.Multiline = true;
            txtGioiThieu_TG.Name = "txtGioiThieu_TG";
            txtGioiThieu_TG.ScrollBars = ScrollBars.Vertical;
            txtGioiThieu_TG.Size = new Size(788, 63);
            txtGioiThieu_TG.TabIndex = 12;

            // 
            // lblGioiThieu_TG
            // 
            lblGioiThieu_TG.AutoSize = true;
            lblGioiThieu_TG.Font = new Font("Segoe UI", 9.5F);
            lblGioiThieu_TG.Location = new Point(21, 199);
            lblGioiThieu_TG.Name = "lblGioiThieu_TG";
            lblGioiThieu_TG.Size = new Size(81, 21);
            lblGioiThieu_TG.TabIndex = 11;
            lblGioiThieu_TG.Text = "Giới thiệu:";

            // 
            // cboTrangThai_TG
            // 
            cboTrangThai_TG.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai_TG.Font = new Font("Segoe UI", 9.5F);
            cboTrangThai_TG.FormattingEnabled = true;
            cboTrangThai_TG.Items.AddRange(new object[] { "HoatDong", "TamNgung", "BiKhoa" });
            cboTrangThai_TG.Location = new Point(714, 144);
            cboTrangThai_TG.Margin = new Padding(3, 4, 3, 4);
            cboTrangThai_TG.Name = "cboTrangThai_TG";
            cboTrangThai_TG.Size = new Size(228, 29);
            cboTrangThai_TG.TabIndex = 10;

            // 
            // lblTrangThai_TG
            // 
            lblTrangThai_TG.AutoSize = true;
            lblTrangThai_TG.Font = new Font("Segoe UI", 9.5F);
            lblTrangThai_TG.Location = new Point(611, 148);
            lblTrangThai_TG.Name = "lblTrangThai_TG";
            lblTrangThai_TG.Size = new Size(82, 21);
            lblTrangThai_TG.TabIndex = 9;
            lblTrangThai_TG.Text = "Trạng thái:";

            // 
            // cboTaiKhoan_TG
            // 
            cboTaiKhoan_TG.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTaiKhoan_TG.Font = new Font("Segoe UI", 9.5F);
            cboTaiKhoan_TG.FormattingEnabled = true;
            cboTaiKhoan_TG.Location = new Point(154, 144);
            cboTaiKhoan_TG.Margin = new Padding(3, 4, 3, 4);
            cboTaiKhoan_TG.Name = "cboTaiKhoan_TG";
            cboTaiKhoan_TG.Size = new Size(428, 29);
            cboTaiKhoan_TG.TabIndex = 8;

            // 
            // lblTaiKhoan_TG
            // 
            lblTaiKhoan_TG.AutoSize = true;
            lblTaiKhoan_TG.Font = new Font("Segoe UI", 9.5F);
            lblTaiKhoan_TG.Location = new Point(21, 148);
            lblTaiKhoan_TG.Name = "lblTaiKhoan_TG";
            lblTaiKhoan_TG.Size = new Size(99, 21);
            lblTaiKhoan_TG.TabIndex = 7;
            lblTaiKhoan_TG.Text = "Tài khoản LK:";

            // 
            // btnChonAnh_TG
            // 
            btnChonAnh_TG.BackColor = Color.FromArgb(71, 85, 105);
            btnChonAnh_TG.Cursor = Cursors.Hand;
            btnChonAnh_TG.FlatAppearance.BorderSize = 0;
            btnChonAnh_TG.FlatStyle = FlatStyle.Flat;
            btnChonAnh_TG.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh_TG.ForeColor = Color.White;
            btnChonAnh_TG.Location = new Point(823, 89);
            btnChonAnh_TG.Margin = new Padding(3, 4, 3, 4);
            btnChonAnh_TG.Name = "btnChonAnh_TG";
            btnChonAnh_TG.Size = new Size(120, 40);
            btnChonAnh_TG.TabIndex = 6;
            btnChonAnh_TG.Text = "Chọn ảnh";
            btnChonAnh_TG.UseVisualStyleBackColor = false;

            // 
            // txtAnh_TG
            // 
            txtAnh_TG.Font = new Font("Segoe UI", 9.5F);
            txtAnh_TG.Location = new Point(154, 93);
            txtAnh_TG.Margin = new Padding(3, 4, 3, 4);
            txtAnh_TG.Name = "txtAnh_TG";
            txtAnh_TG.Size = new Size(657, 29);
            txtAnh_TG.TabIndex = 5;

            // 
            // lblAnh_TG
            // 
            lblAnh_TG.AutoSize = true;
            lblAnh_TG.Font = new Font("Segoe UI", 9.5F);
            lblAnh_TG.Location = new Point(21, 97);
            lblAnh_TG.Name = "lblAnh_TG";
            lblAnh_TG.Size = new Size(100, 21);
            lblAnh_TG.TabIndex = 4;
            lblAnh_TG.Text = "Ảnh đại diện:";

            // 
            // txtButDanh_TG
            // 
            txtButDanh_TG.Font = new Font("Segoe UI", 9.5F);
            txtButDanh_TG.Location = new Point(429, 43);
            txtButDanh_TG.Margin = new Padding(3, 4, 3, 4);
            txtButDanh_TG.Name = "txtButDanh_TG";
            txtButDanh_TG.Size = new Size(514, 29);
            txtButDanh_TG.TabIndex = 3;

            // 
            // lblButDanh_TG
            // 
            lblButDanh_TG.AutoSize = true;
            lblButDanh_TG.Font = new Font("Segoe UI", 9.5F);
            lblButDanh_TG.Location = new Point(320, 47);
            lblButDanh_TG.Name = "lblButDanh_TG";
            lblButDanh_TG.Size = new Size(96, 21);
            lblButDanh_TG.TabIndex = 2;
            lblButDanh_TG.Text = "Bút danh (*):";

            // 
            // txtMa_TG
            // 
            txtMa_TG.BackColor = Color.WhiteSmoke;
            txtMa_TG.Font = new Font("Segoe UI", 9.5F);
            txtMa_TG.Location = new Point(154, 43);
            txtMa_TG.Margin = new Padding(3, 4, 3, 4);
            txtMa_TG.Name = "txtMa_TG";
            txtMa_TG.ReadOnly = true;
            txtMa_TG.Size = new Size(142, 29);
            txtMa_TG.TabIndex = 1;

            // 
            // lblMa_TG
            // 
            lblMa_TG.AutoSize = true;
            lblMa_TG.Font = new Font("Segoe UI", 9.5F);
            lblMa_TG.Location = new Point(21, 47);
            lblMa_TG.Name = "lblMa_TG";
            lblMa_TG.Size = new Size(84, 21);
            lblMa_TG.TabIndex = 0;
            lblMa_TG.Text = "Mã tác giả:";

            // 
            // frmTacGia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1391, 850);
            Controls.Add(dgvTacGia);
            Controls.Add(pnlSearchTG);
            Controls.Add(grpThongTinTacGia);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmTacGia";
            Padding = new Padding(14, 16, 14, 16);
            Text = "Quản lý Tác giả - Đọc Giả Toàn Trí";
            ((System.ComponentModel.ISupportInitialize)dgvTacGia).EndInit();
            pnlSearchTG.ResumeLayout(false);
            pnlSearchTG.PerformLayout();
            grpThongTinTacGia.ResumeLayout(false);
            grpThongTinTacGia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar_TG).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongTinTacGia;
        private Label lblMa_TG;
        private TextBox txtMa_TG;
        private Label lblButDanh_TG;
        private TextBox txtButDanh_TG;
        private Label lblAnh_TG;
        private TextBox txtAnh_TG;
        private Button btnChonAnh_TG;
        private Label lblTaiKhoan_TG;
        private ComboBox cboTaiKhoan_TG;
        private Label lblTrangThai_TG;
        private ComboBox cboTrangThai_TG;
        private Label lblGioiThieu_TG;
        private TextBox txtGioiThieu_TG;
        private Button btnThem_TG;
        private Button btnCapNhat_TG;
        private Button btnXoa_TG;
        private Button btnNhapMoi_TG;
        private PictureBox picAvatar_TG;
        private Panel pnlSearchTG;
        private Label lblTim_TG;
        private TextBox txtTimKiem_TG;
        private Button btnTimKiem_TG;
        private Label lblLocTrangThai_TG;
        private ComboBox cboLocTrangThai_TG;
        private DataGridView dgvTacGia;
    }
}