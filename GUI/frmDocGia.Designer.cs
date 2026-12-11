using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
namespace N7_D19_PM3.GUI
{
    partial class frmDocGia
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            tabDocGiaSub = new TabControl();
            tpDocGiaHoatDong = new TabPage();
            dgvDocGiaHoatDong = new DataGridView();
            pnlSearchHD = new Panel();
            btnTimKiem_HD = new Button();
            txtTimKiem_HD = new TextBox();
            lblTim_HD = new Label();
            grpThongTinDocGiaHD = new GroupBox();
            picAvatar_HD = new PictureBox();
            btnNhapMoi_HD = new Button();
            btnKhoa_HD = new Button();
            btnXoa_HD = new Button();
            btnCapNhat_HD = new Button();
            btnChonAnh_HD = new Button();
            txtAnh_HD = new TextBox();
            lblAnh_HD = new Label();
            btnHienMK_HD = new Button();
            txtMatKhau_HD = new TextBox();
            lblMatKhau_HD = new Label();
            txtTenND_HD = new TextBox();
            lblTenND_HD = new Label();
            txtTenDN_HD = new TextBox();
            lblTenDN_HD = new Label();
            txtMaND_HD = new TextBox();
            lblMaND_HD = new Label();
            tpDocGiaBiKhoa = new TabPage();
            dgvDocGiaBiKhoa = new DataGridView();
            pnlSearchBK = new Panel();
            btnTimKiem_BK = new Button();
            txtTimKiem_BK = new TextBox();
            lblTim_BK = new Label();
            grpThongTinDocGiaBK = new GroupBox();
            picAvatar_BK = new PictureBox();
            btnNhapMoi_BK = new Button();
            btnMoKhoa_BK = new Button();
            btnXoa_BK = new Button();
            btnCapNhat_BK = new Button();
            btnChonAnh_BK = new Button();
            txtAnh_BK = new TextBox();
            lblAnh_BK = new Label();
            btnHienMK_BK = new Button();
            txtMatKhau_BK = new TextBox();
            lblMatKhau_BK = new Label();
            txtTenND_BK = new TextBox();
            lblTenND_BK = new Label();
            txtTenDN_BK = new TextBox();
            lblTenDN_BK = new Label();
            txtMaND_BK = new TextBox();
            lblMaND_BK = new Label();
            tabDocGiaSub.SuspendLayout();
            tpDocGiaHoatDong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocGiaHoatDong).BeginInit();
            pnlSearchHD.SuspendLayout();
            grpThongTinDocGiaHD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar_HD).BeginInit();
            tpDocGiaBiKhoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocGiaBiKhoa).BeginInit();
            pnlSearchBK.SuspendLayout();
            grpThongTinDocGiaBK.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar_BK).BeginInit();
            SuspendLayout();

            // 
            // tabDocGiaSub
            // 
            tabDocGiaSub.Controls.Add(tpDocGiaHoatDong);
            tabDocGiaSub.Controls.Add(tpDocGiaBiKhoa);
            tabDocGiaSub.Dock = DockStyle.Fill;
            tabDocGiaSub.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            tabDocGiaSub.ItemSize = new Size(230, 30);
            tabDocGiaSub.Location = new Point(9, 11);
            tabDocGiaSub.Margin = new Padding(3, 4, 3, 4);
            tabDocGiaSub.Name = "tabDocGiaSub";
            tabDocGiaSub.SelectedIndex = 0;
            tabDocGiaSub.Size = new Size(1373, 828);
            tabDocGiaSub.TabIndex = 0;

            // 
            // tpDocGiaHoatDong
            // 
            tpDocGiaHoatDong.BackColor = Color.White;
            tpDocGiaHoatDong.Controls.Add(grpThongTinDocGiaHD);
            tpDocGiaHoatDong.Controls.Add(pnlSearchHD);
            tpDocGiaHoatDong.Controls.Add(dgvDocGiaHoatDong);
            tpDocGiaHoatDong.Location = new Point(4, 34);
            tpDocGiaHoatDong.Margin = new Padding(3, 4, 3, 4);
            tpDocGiaHoatDong.Name = "tpDocGiaHoatDong";
            tpDocGiaHoatDong.Padding = new Padding(11, 13, 11, 13);
            tpDocGiaHoatDong.Size = new Size(1365, 790);
            tpDocGiaHoatDong.TabIndex = 0;
            tpDocGiaHoatDong.Text = "Quản lý người dùng (Hoạt động)";

            // 
            // dgvDocGiaHoatDong
            // 
            dgvDocGiaHoatDong.AllowUserToAddRows = false;
            dgvDocGiaHoatDong.AllowUserToDeleteRows = false;
            dgvDocGiaHoatDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDocGiaHoatDong.BackgroundColor = Color.White;
            dgvDocGiaHoatDong.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDocGiaHoatDong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDocGiaHoatDong.ColumnHeadersHeight = 36;
            dgvDocGiaHoatDong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDocGiaHoatDong.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDocGiaHoatDong.Dock = DockStyle.Fill;
            dgvDocGiaHoatDong.EnableHeadersVisualStyles = false;
            dgvDocGiaHoatDong.GridColor = Color.FromArgb(226, 232, 240);
            dgvDocGiaHoatDong.Location = new Point(11, 386);
            dgvDocGiaHoatDong.Margin = new Padding(3, 4, 3, 4);
            dgvDocGiaHoatDong.MultiSelect = false;
            dgvDocGiaHoatDong.Name = "dgvDocGiaHoatDong";
            dgvDocGiaHoatDong.ReadOnly = true;
            dgvDocGiaHoatDong.RowHeadersVisible = false;
            dgvDocGiaHoatDong.RowHeadersWidth = 51;
            dgvDocGiaHoatDong.RowTemplate.Height = 30;
            dgvDocGiaHoatDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDocGiaHoatDong.Size = new Size(1343, 391);
            dgvDocGiaHoatDong.TabIndex = 2;

            // 
            // pnlSearchHD
            // 
            pnlSearchHD.BackColor = Color.FromArgb(248, 250, 252);
            pnlSearchHD.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchHD.Controls.Add(btnTimKiem_HD);
            pnlSearchHD.Controls.Add(txtTimKiem_HD);
            pnlSearchHD.Controls.Add(lblTim_HD);
            pnlSearchHD.Dock = DockStyle.Top;
            pnlSearchHD.Location = new Point(11, 317);
            pnlSearchHD.Margin = new Padding(3, 4, 3, 4);
            pnlSearchHD.Name = "pnlSearchHD";
            pnlSearchHD.Size = new Size(1343, 69);
            pnlSearchHD.TabIndex = 1;

            // 
            // btnTimKiem_HD
            // 
            btnTimKiem_HD.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem_HD.Cursor = Cursors.Hand;
            btnTimKiem_HD.FlatAppearance.BorderSize = 0;
            btnTimKiem_HD.FlatStyle = FlatStyle.Flat;
            btnTimKiem_HD.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem_HD.ForeColor = Color.White;
            btnTimKiem_HD.Location = new Point(589, 12);
            btnTimKiem_HD.Margin = new Padding(3, 4, 3, 4);
            btnTimKiem_HD.Name = "btnTimKiem_HD";
            btnTimKiem_HD.Size = new Size(120, 43);
            btnTimKiem_HD.TabIndex = 2;
            btnTimKiem_HD.Text = "Tìm kiếm";
            btnTimKiem_HD.UseVisualStyleBackColor = false;

            // 
            // txtTimKiem_HD
            // 
            txtTimKiem_HD.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem_HD.Location = new Point(166, 16);
            txtTimKiem_HD.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem_HD.Name = "txtTimKiem_HD";
            txtTimKiem_HD.Size = new Size(405, 29);
            txtTimKiem_HD.TabIndex = 1;

            // 
            // lblTim_HD
            // 
            lblTim_HD.AutoSize = true;
            lblTim_HD.Font = new Font("Segoe UI", 9.5F);
            lblTim_HD.Location = new Point(18, 20);
            lblTim_HD.Name = "lblTim_HD";
            lblTim_HD.Size = new Size(131, 21);
            lblTim_HD.TabIndex = 0;
            lblTim_HD.Text = "Tìm kiếm độc giả:";

            // 
            // grpThongTinDocGiaHD
            // 
            grpThongTinDocGiaHD.Controls.Add(picAvatar_HD);
            grpThongTinDocGiaHD.Controls.Add(btnNhapMoi_HD);
            grpThongTinDocGiaHD.Controls.Add(btnKhoa_HD);
            grpThongTinDocGiaHD.Controls.Add(btnXoa_HD);
            grpThongTinDocGiaHD.Controls.Add(btnCapNhat_HD);
            grpThongTinDocGiaHD.Controls.Add(btnChonAnh_HD);
            grpThongTinDocGiaHD.Controls.Add(txtAnh_HD);
            grpThongTinDocGiaHD.Controls.Add(lblAnh_HD);
            grpThongTinDocGiaHD.Controls.Add(btnHienMK_HD);
            grpThongTinDocGiaHD.Controls.Add(txtMatKhau_HD);
            grpThongTinDocGiaHD.Controls.Add(lblMatKhau_HD);
            grpThongTinDocGiaHD.Controls.Add(txtTenND_HD);
            grpThongTinDocGiaHD.Controls.Add(lblTenND_HD);
            grpThongTinDocGiaHD.Controls.Add(txtTenDN_HD);
            grpThongTinDocGiaHD.Controls.Add(lblTenDN_HD);
            grpThongTinDocGiaHD.Controls.Add(txtMaND_HD);
            grpThongTinDocGiaHD.Controls.Add(lblMaND_HD);
            grpThongTinDocGiaHD.Dock = DockStyle.Top;
            grpThongTinDocGiaHD.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTinDocGiaHD.Location = new Point(11, 13);
            grpThongTinDocGiaHD.Margin = new Padding(3, 4, 3, 4);
            grpThongTinDocGiaHD.Name = "grpThongTinDocGiaHD";
            grpThongTinDocGiaHD.Padding = new Padding(3, 4, 3, 4);
            grpThongTinDocGiaHD.Size = new Size(1343, 304);
            grpThongTinDocGiaHD.TabIndex = 0;
            grpThongTinDocGiaHD.TabStop = false;
            grpThongTinDocGiaHD.Text = "Thông tin Độc giả đang hoạt động";

            // 
            // picAvatar_HD
            // 
            picAvatar_HD.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAvatar_HD.BackColor = Color.FromArgb(226, 232, 240);
            picAvatar_HD.BorderStyle = BorderStyle.FixedSingle;
            picAvatar_HD.Location = new Point(981, 33);
            picAvatar_HD.Margin = new Padding(3, 4, 3, 4);
            picAvatar_HD.Name = "picAvatar_HD";
            picAvatar_HD.Size = new Size(337, 246);
            picAvatar_HD.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar_HD.TabIndex = 16;
            picAvatar_HD.TabStop = false;

            // 
            // btnNhapMoi_HD
            // 
            btnNhapMoi_HD.BackColor = Color.FromArgb(100, 116, 139);
            btnNhapMoi_HD.Cursor = Cursors.Hand;
            btnNhapMoi_HD.FlatAppearance.BorderSize = 0;
            btnNhapMoi_HD.FlatStyle = FlatStyle.Flat;
            btnNhapMoi_HD.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNhapMoi_HD.ForeColor = Color.White;
            btnNhapMoi_HD.Location = new Point(497, 227);
            btnNhapMoi_HD.Margin = new Padding(3, 4, 3, 4);
            btnNhapMoi_HD.Name = "btnNhapMoi_HD";
            btnNhapMoi_HD.Size = new Size(131, 51);
            btnNhapMoi_HD.TabIndex = 15;
            btnNhapMoi_HD.Text = "Nhập mới";
            btnNhapMoi_HD.UseVisualStyleBackColor = false;

            // 
            // btnKhoa_HD
            // 
            btnKhoa_HD.BackColor = Color.FromArgb(217, 119, 6);
            btnKhoa_HD.Cursor = Cursors.Hand;
            btnKhoa_HD.FlatAppearance.BorderSize = 0;
            btnKhoa_HD.FlatStyle = FlatStyle.Flat;
            btnKhoa_HD.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKhoa_HD.ForeColor = Color.White;
            btnKhoa_HD.Location = new Point(314, 227);
            btnKhoa_HD.Margin = new Padding(3, 4, 3, 4);
            btnKhoa_HD.Name = "btnKhoa_HD";
            btnKhoa_HD.Size = new Size(166, 51);
            btnKhoa_HD.TabIndex = 14;
            btnKhoa_HD.Text = "Khóa tài khoản";
            btnKhoa_HD.UseVisualStyleBackColor = false;

            // 
            // btnXoa_HD
            // 
            btnXoa_HD.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa_HD.Cursor = Cursors.Hand;
            btnXoa_HD.FlatAppearance.BorderSize = 0;
            btnXoa_HD.FlatStyle = FlatStyle.Flat;
            btnXoa_HD.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa_HD.ForeColor = Color.White;
            btnXoa_HD.Location = new Point(177, 227);
            btnXoa_HD.Margin = new Padding(3, 4, 3, 4);
            btnXoa_HD.Name = "btnXoa_HD";
            btnXoa_HD.Size = new Size(120, 51);
            btnXoa_HD.TabIndex = 13;
            btnXoa_HD.Text = "Xóa";
            btnXoa_HD.UseVisualStyleBackColor = false;

            // 
            // btnCapNhat_HD
            // 
            btnCapNhat_HD.BackColor = Color.FromArgb(37, 99, 235);
            btnCapNhat_HD.Cursor = Cursors.Hand;
            btnCapNhat_HD.FlatAppearance.BorderSize = 0;
            btnCapNhat_HD.FlatStyle = FlatStyle.Flat;
            btnCapNhat_HD.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat_HD.ForeColor = Color.White;
            btnCapNhat_HD.Location = new Point(23, 227);
            btnCapNhat_HD.Margin = new Padding(3, 4, 3, 4);
            btnCapNhat_HD.Name = "btnCapNhat_HD";
            btnCapNhat_HD.Size = new Size(137, 51);
            btnCapNhat_HD.TabIndex = 12;
            btnCapNhat_HD.Text = "Cập nhật";
            btnCapNhat_HD.UseVisualStyleBackColor = false;

            // 
            // btnChonAnh_HD
            // 
            btnChonAnh_HD.BackColor = Color.FromArgb(71, 85, 105);
            btnChonAnh_HD.Cursor = Cursors.Hand;
            btnChonAnh_HD.FlatAppearance.BorderSize = 0;
            btnChonAnh_HD.FlatStyle = FlatStyle.Flat;
            btnChonAnh_HD.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh_HD.ForeColor = Color.White;
            btnChonAnh_HD.Location = new Point(811, 152);
            btnChonAnh_HD.Margin = new Padding(3, 4, 3, 4);
            btnChonAnh_HD.Name = "btnChonAnh_HD";
            btnChonAnh_HD.Size = new Size(120, 40);
            btnChonAnh_HD.TabIndex = 11;
            btnChonAnh_HD.Text = "Chọn ảnh";
            btnChonAnh_HD.UseVisualStyleBackColor = false;

            // 
            // txtAnh_HD
            // 
            txtAnh_HD.Font = new Font("Segoe UI", 9.5F);
            txtAnh_HD.Location = new Point(166, 156);
            txtAnh_HD.Margin = new Padding(3, 4, 3, 4);
            txtAnh_HD.Name = "txtAnh_HD";
            txtAnh_HD.Size = new Size(633, 29);
            txtAnh_HD.TabIndex = 10;

            // 
            // lblAnh_HD
            // 
            lblAnh_HD.AutoSize = true;
            lblAnh_HD.Font = new Font("Segoe UI", 9.5F);
            lblAnh_HD.Location = new Point(21, 160);
            lblAnh_HD.Name = "lblAnh_HD";
            lblAnh_HD.Size = new Size(100, 21);
            lblAnh_HD.TabIndex = 9;
            lblAnh_HD.Text = "Ảnh đại diện:";

            // 
            // btnHienMK_HD
            // 
            btnHienMK_HD.BackColor = Color.FromArgb(71, 85, 105);
            btnHienMK_HD.Cursor = Cursors.Hand;
            btnHienMK_HD.FlatAppearance.BorderSize = 0;
            btnHienMK_HD.FlatStyle = FlatStyle.Flat;
            btnHienMK_HD.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHienMK_HD.ForeColor = Color.White;
            btnHienMK_HD.Location = new Point(851, 98);
            btnHienMK_HD.Margin = new Padding(3, 4, 3, 4);
            btnHienMK_HD.Name = "btnHienMK_HD";
            btnHienMK_HD.Size = new Size(80, 31);
            btnHienMK_HD.TabIndex = 8;
            btnHienMK_HD.Text = "Hiện";
            btnHienMK_HD.UseVisualStyleBackColor = false;

            // 
            // txtMatKhau_HD
            // 
            txtMatKhau_HD.Font = new Font("Segoe UI", 9.5F);
            txtMatKhau_HD.Location = new Point(514, 99);
            txtMatKhau_HD.Margin = new Padding(3, 4, 3, 4);
            txtMatKhau_HD.Name = "txtMatKhau_HD";
            txtMatKhau_HD.Size = new Size(329, 29);
            txtMatKhau_HD.TabIndex = 7;
            txtMatKhau_HD.UseSystemPasswordChar = true;

            // 
            // lblMatKhau_HD
            // 
            lblMatKhau_HD.AutoSize = true;
            lblMatKhau_HD.Font = new Font("Segoe UI", 9.5F);
            lblMatKhau_HD.Location = new Point(394, 103);
            lblMatKhau_HD.Name = "lblMatKhau_HD";
            lblMatKhau_HD.Size = new Size(99, 21);
            lblMatKhau_HD.TabIndex = 6;
            lblMatKhau_HD.Text = "Mật khẩu (*):";

            // 
            // txtTenND_HD
            // 
            txtTenND_HD.Font = new Font("Segoe UI", 9.5F);
            txtTenND_HD.Location = new Point(514, 43);
            txtTenND_HD.Margin = new Padding(3, 4, 3, 4);
            txtTenND_HD.Name = "txtTenND_HD";
            txtTenND_HD.Size = new Size(417, 29);
            txtTenND_HD.TabIndex = 5;

            // 
            // lblTenND_HD
            // 
            lblTenND_HD.AutoSize = true;
            lblTenND_HD.Font = new Font("Segoe UI", 9.5F);
            lblTenND_HD.Location = new Point(394, 47);
            lblTenND_HD.Name = "lblTenND_HD";
            lblTenND_HD.Size = new Size(111, 21);
            lblTenND_HD.TabIndex = 4;
            lblTenND_HD.Text = "Tên độc giả (*):";

            // 
            // txtTenDN_HD
            // 
            txtTenDN_HD.Font = new Font("Segoe UI", 9.5F);
            txtTenDN_HD.Location = new Point(166, 99);
            txtTenDN_HD.Margin = new Padding(3, 4, 3, 4);
            txtTenDN_HD.Name = "txtTenDN_HD";
            txtTenDN_HD.Size = new Size(199, 29);
            txtTenDN_HD.TabIndex = 3;

            // 
            // lblTenDN_HD
            // 
            lblTenDN_HD.AutoSize = true;
            lblTenDN_HD.Font = new Font("Segoe UI", 9.5F);
            lblTenDN_HD.Location = new Point(21, 103);
            lblTenDN_HD.Name = "lblTenDN_HD";
            lblTenDN_HD.Size = new Size(134, 21);
            lblTenDN_HD.TabIndex = 2;
            lblTenDN_HD.Text = "Tên đăng nhập (*):";

            // 
            // txtMaND_HD
            // 
            txtMaND_HD.BackColor = Color.WhiteSmoke;
            txtMaND_HD.Font = new Font("Segoe UI", 9.5F);
            txtMaND_HD.Location = new Point(166, 43);
            txtMaND_HD.Margin = new Padding(3, 4, 3, 4);
            txtMaND_HD.Name = "txtMaND_HD";
            txtMaND_HD.ReadOnly = true;
            txtMaND_HD.Size = new Size(199, 29);
            txtMaND_HD.TabIndex = 1;

            // 
            // lblMaND_HD
            // 
            lblMaND_HD.AutoSize = true;
            lblMaND_HD.Font = new Font("Segoe UI", 9.5F);
            lblMaND_HD.Location = new Point(21, 47);
            lblMaND_HD.Name = "lblMaND_HD";
            lblMaND_HD.Size = new Size(89, 21);
            lblMaND_HD.TabIndex = 0;
            lblMaND_HD.Text = "Mã độc giả:";

            // 
            // tpDocGiaBiKhoa
            // 
            tpDocGiaBiKhoa.BackColor = Color.White;
            tpDocGiaBiKhoa.Controls.Add(grpThongTinDocGiaBK);
            tpDocGiaBiKhoa.Controls.Add(pnlSearchBK);
            tpDocGiaBiKhoa.Controls.Add(dgvDocGiaBiKhoa);
            tpDocGiaBiKhoa.Location = new Point(4, 34);
            tpDocGiaBiKhoa.Margin = new Padding(3, 4, 3, 4);
            tpDocGiaBiKhoa.Name = "tpDocGiaBiKhoa";
            tpDocGiaBiKhoa.Padding = new Padding(11, 13, 11, 13);
            tpDocGiaBiKhoa.Size = new Size(1365, 790);
            tpDocGiaBiKhoa.TabIndex = 1;
            tpDocGiaBiKhoa.Text = "Quản lý người dùng bị khóa";

            // 
            // dgvDocGiaBiKhoa
            // 
            dgvDocGiaBiKhoa.AllowUserToAddRows = false;
            dgvDocGiaBiKhoa.AllowUserToDeleteRows = false;
            dgvDocGiaBiKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDocGiaBiKhoa.BackgroundColor = Color.White;
            dgvDocGiaBiKhoa.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvDocGiaBiKhoa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvDocGiaBiKhoa.ColumnHeadersHeight = 36;
            dgvDocGiaBiKhoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvDocGiaBiKhoa.DefaultCellStyle = dataGridViewCellStyle4;
            dgvDocGiaBiKhoa.Dock = DockStyle.Fill;
            dgvDocGiaBiKhoa.EnableHeadersVisualStyles = false;
            dgvDocGiaBiKhoa.GridColor = Color.FromArgb(226, 232, 240);
            dgvDocGiaBiKhoa.Location = new Point(11, 386);
            dgvDocGiaBiKhoa.Margin = new Padding(3, 4, 3, 4);
            dgvDocGiaBiKhoa.MultiSelect = false;
            dgvDocGiaBiKhoa.Name = "dgvDocGiaBiKhoa";
            dgvDocGiaBiKhoa.ReadOnly = true;
            dgvDocGiaBiKhoa.RowHeadersVisible = false;
            dgvDocGiaBiKhoa.RowHeadersWidth = 51;
            dgvDocGiaBiKhoa.RowTemplate.Height = 30;
            dgvDocGiaBiKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDocGiaBiKhoa.Size = new Size(1343, 391);
            dgvDocGiaBiKhoa.TabIndex = 2;

            // 
            // pnlSearchBK
            // 
            pnlSearchBK.BackColor = Color.FromArgb(248, 250, 252);
            pnlSearchBK.BorderStyle = BorderStyle.FixedSingle;
            pnlSearchBK.Controls.Add(btnTimKiem_BK);
            pnlSearchBK.Controls.Add(txtTimKiem_BK);
            pnlSearchBK.Controls.Add(lblTim_BK);
            pnlSearchBK.Dock = DockStyle.Top;
            pnlSearchBK.Location = new Point(11, 317);
            pnlSearchBK.Margin = new Padding(3, 4, 3, 4);
            pnlSearchBK.Name = "pnlSearchBK";
            pnlSearchBK.Size = new Size(1343, 69);
            pnlSearchBK.TabIndex = 1;

            // 
            // btnTimKiem_BK
            // 
            btnTimKiem_BK.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem_BK.Cursor = Cursors.Hand;
            btnTimKiem_BK.FlatAppearance.BorderSize = 0;
            btnTimKiem_BK.FlatStyle = FlatStyle.Flat;
            btnTimKiem_BK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem_BK.ForeColor = Color.White;
            btnTimKiem_BK.Location = new Point(589, 12);
            btnTimKiem_BK.Margin = new Padding(3, 4, 3, 4);
            btnTimKiem_BK.Name = "btnTimKiem_BK";
            btnTimKiem_BK.Size = new Size(120, 43);
            btnTimKiem_BK.TabIndex = 2;
            btnTimKiem_BK.Text = "Tìm kiếm";
            btnTimKiem_BK.UseVisualStyleBackColor = false;

            // 
            // txtTimKiem_BK
            // 
            txtTimKiem_BK.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem_BK.Location = new Point(166, 16);
            txtTimKiem_BK.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem_BK.Name = "txtTimKiem_BK";
            txtTimKiem_BK.Size = new Size(405, 29);
            txtTimKiem_BK.TabIndex = 1;

            // 
            // lblTim_BK
            // 
            lblTim_BK.AutoSize = true;
            lblTim_BK.Font = new Font("Segoe UI", 9.5F);
            lblTim_BK.Location = new Point(18, 20);
            lblTim_BK.Name = "lblTim_BK";
            lblTim_BK.Size = new Size(145, 21);
            lblTim_BK.TabIndex = 0;
            lblTim_BK.Text = "Tìm tài khoản khóa:";

            // 
            // grpThongTinDocGiaBK
            // 
            grpThongTinDocGiaBK.Controls.Add(picAvatar_BK);
            grpThongTinDocGiaBK.Controls.Add(btnNhapMoi_BK);
            grpThongTinDocGiaBK.Controls.Add(btnMoKhoa_BK);
            grpThongTinDocGiaBK.Controls.Add(btnXoa_BK);
            grpThongTinDocGiaBK.Controls.Add(btnCapNhat_BK);
            grpThongTinDocGiaBK.Controls.Add(btnChonAnh_BK);
            grpThongTinDocGiaBK.Controls.Add(txtAnh_BK);
            grpThongTinDocGiaBK.Controls.Add(lblAnh_BK);
            grpThongTinDocGiaBK.Controls.Add(btnHienMK_BK);
            grpThongTinDocGiaBK.Controls.Add(txtMatKhau_BK);
            grpThongTinDocGiaBK.Controls.Add(lblMatKhau_BK);
            grpThongTinDocGiaBK.Controls.Add(txtTenND_BK);
            grpThongTinDocGiaBK.Controls.Add(lblTenND_BK);
            grpThongTinDocGiaBK.Controls.Add(txtTenDN_BK);
            grpThongTinDocGiaBK.Controls.Add(lblTenDN_BK);
            grpThongTinDocGiaBK.Controls.Add(txtMaND_BK);
            grpThongTinDocGiaBK.Controls.Add(lblMaND_BK);
            grpThongTinDocGiaBK.Dock = DockStyle.Top;
            grpThongTinDocGiaBK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTinDocGiaBK.Location = new Point(11, 13);
            grpThongTinDocGiaBK.Margin = new Padding(3, 4, 3, 4);
            grpThongTinDocGiaBK.Name = "grpThongTinDocGiaBK";
            grpThongTinDocGiaBK.Padding = new Padding(3, 4, 3, 4);
            grpThongTinDocGiaBK.Size = new Size(1343, 304);
            grpThongTinDocGiaBK.TabIndex = 0;
            grpThongTinDocGiaBK.TabStop = false;
            grpThongTinDocGiaBK.Text = "Thông tin Độc giả bị khóa";

            // 
            // picAvatar_BK
            // 
            picAvatar_BK.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAvatar_BK.BackColor = Color.FromArgb(226, 232, 240);
            picAvatar_BK.BorderStyle = BorderStyle.FixedSingle;
            picAvatar_BK.Location = new Point(981, 33);
            picAvatar_BK.Margin = new Padding(3, 4, 3, 4);
            picAvatar_BK.Name = "picAvatar_BK";
            picAvatar_BK.Size = new Size(337, 246);
            picAvatar_BK.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar_BK.TabIndex = 16;
            picAvatar_BK.TabStop = false;

            // 
            // btnNhapMoi_BK
            // 
            btnNhapMoi_BK.BackColor = Color.FromArgb(100, 116, 139);
            btnNhapMoi_BK.Cursor = Cursors.Hand;
            btnNhapMoi_BK.FlatAppearance.BorderSize = 0;
            btnNhapMoi_BK.FlatStyle = FlatStyle.Flat;
            btnNhapMoi_BK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNhapMoi_BK.ForeColor = Color.White;
            btnNhapMoi_BK.Location = new Point(514, 227);
            btnNhapMoi_BK.Margin = new Padding(3, 4, 3, 4);
            btnNhapMoi_BK.Name = "btnNhapMoi_BK";
            btnNhapMoi_BK.Size = new Size(131, 51);
            btnNhapMoi_BK.TabIndex = 15;
            btnNhapMoi_BK.Text = "Nhập mới";
            btnNhapMoi_BK.UseVisualStyleBackColor = false;

            // 
            // btnMoKhoa_BK
            // 
            btnMoKhoa_BK.BackColor = Color.FromArgb(40, 167, 69);
            btnMoKhoa_BK.Cursor = Cursors.Hand;
            btnMoKhoa_BK.FlatAppearance.BorderSize = 0;
            btnMoKhoa_BK.FlatStyle = FlatStyle.Flat;
            btnMoKhoa_BK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMoKhoa_BK.ForeColor = Color.White;
            btnMoKhoa_BK.Location = new Point(314, 227);
            btnMoKhoa_BK.Margin = new Padding(3, 4, 3, 4);
            btnMoKhoa_BK.Name = "btnMoKhoa_BK";
            btnMoKhoa_BK.Size = new Size(183, 51);
            btnMoKhoa_BK.TabIndex = 14;
            btnMoKhoa_BK.Text = "Mở khóa tài khoản";
            btnMoKhoa_BK.UseVisualStyleBackColor = false;

            // 
            // btnXoa_BK
            // 
            btnXoa_BK.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa_BK.Cursor = Cursors.Hand;
            btnXoa_BK.FlatAppearance.BorderSize = 0;
            btnXoa_BK.FlatStyle = FlatStyle.Flat;
            btnXoa_BK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa_BK.ForeColor = Color.White;
            btnXoa_BK.Location = new Point(177, 227);
            btnXoa_BK.Margin = new Padding(3, 4, 3, 4);
            btnXoa_BK.Name = "btnXoa_BK";
            btnXoa_BK.Size = new Size(120, 51);
            btnXoa_BK.TabIndex = 13;
            btnXoa_BK.Text = "Xóa";
            btnXoa_BK.UseVisualStyleBackColor = false;

            // 
            // btnCapNhat_BK
            // 
            btnCapNhat_BK.BackColor = Color.FromArgb(37, 99, 235);
            btnCapNhat_BK.Cursor = Cursors.Hand;
            btnCapNhat_BK.FlatAppearance.BorderSize = 0;
            btnCapNhat_BK.FlatStyle = FlatStyle.Flat;
            btnCapNhat_BK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCapNhat_BK.ForeColor = Color.White;
            btnCapNhat_BK.Location = new Point(23, 227);
            btnCapNhat_BK.Margin = new Padding(3, 4, 3, 4);
            btnCapNhat_BK.Name = "btnCapNhat_BK";
            btnCapNhat_BK.Size = new Size(137, 51);
            btnCapNhat_BK.TabIndex = 12;
            btnCapNhat_BK.Text = "Cập nhật";
            btnCapNhat_BK.UseVisualStyleBackColor = false;

            // 
            // btnChonAnh_BK
            // 
            btnChonAnh_BK.BackColor = Color.FromArgb(71, 85, 105);
            btnChonAnh_BK.Cursor = Cursors.Hand;
            btnChonAnh_BK.FlatAppearance.BorderSize = 0;
            btnChonAnh_BK.FlatStyle = FlatStyle.Flat;
            btnChonAnh_BK.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh_BK.ForeColor = Color.White;
            btnChonAnh_BK.Location = new Point(811, 152);
            btnChonAnh_BK.Margin = new Padding(3, 4, 3, 4);
            btnChonAnh_BK.Name = "btnChonAnh_BK";
            btnChonAnh_BK.Size = new Size(120, 40);
            btnChonAnh_BK.TabIndex = 11;
            btnChonAnh_BK.Text = "Chọn ảnh";
            btnChonAnh_BK.UseVisualStyleBackColor = false;

            // 
            // txtAnh_BK
            // 
            txtAnh_BK.Font = new Font("Segoe UI", 9.5F);
            txtAnh_BK.Location = new Point(166, 156);
            txtAnh_BK.Margin = new Padding(3, 4, 3, 4);
            txtAnh_BK.Name = "txtAnh_BK";
            txtAnh_BK.Size = new Size(633, 29);
            txtAnh_BK.TabIndex = 10;

            // 
            // lblAnh_BK
            // 
            lblAnh_BK.AutoSize = true;
            lblAnh_BK.Font = new Font("Segoe UI", 9.5F);
            lblAnh_BK.Location = new Point(21, 160);
            lblAnh_BK.Name = "lblAnh_BK";
            lblAnh_BK.Size = new Size(100, 21);
            lblAnh_BK.TabIndex = 9;
            lblAnh_BK.Text = "Ảnh đại diện:";

            // 
            // btnHienMK_BK
            // 
            btnHienMK_BK.BackColor = Color.FromArgb(71, 85, 105);
            btnHienMK_BK.Cursor = Cursors.Hand;
            btnHienMK_BK.FlatAppearance.BorderSize = 0;
            btnHienMK_BK.FlatStyle = FlatStyle.Flat;
            btnHienMK_BK.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHienMK_BK.ForeColor = Color.White;
            btnHienMK_BK.Location = new Point(851, 98);
            btnHienMK_BK.Margin = new Padding(3, 4, 3, 4);
            btnHienMK_BK.Name = "btnHienMK_BK";
            btnHienMK_BK.Size = new Size(80, 31);
            btnHienMK_BK.TabIndex = 8;
            btnHienMK_BK.Text = "Hiện";
            btnHienMK_BK.UseVisualStyleBackColor = false;

            // 
            // txtMatKhau_BK
            // 
            txtMatKhau_BK.Font = new Font("Segoe UI", 9.5F);
            txtMatKhau_BK.Location = new Point(514, 99);
            txtMatKhau_BK.Margin = new Padding(3, 4, 3, 4);
            txtMatKhau_BK.Name = "txtMatKhau_BK";
            txtMatKhau_BK.Size = new Size(329, 29);
            txtMatKhau_BK.TabIndex = 7;
            txtMatKhau_BK.UseSystemPasswordChar = true;

            // 
            // lblMatKhau_BK
            // 
            lblMatKhau_BK.AutoSize = true;
            lblMatKhau_BK.Font = new Font("Segoe UI", 9.5F);
            lblMatKhau_BK.Location = new Point(394, 103);
            lblMatKhau_BK.Name = "lblMatKhau_BK";
            lblMatKhau_BK.Size = new Size(99, 21);
            lblMatKhau_BK.TabIndex = 6;
            lblMatKhau_BK.Text = "Mật khẩu (*):";

            // 
            // txtTenND_BK
            // 
            txtTenND_BK.Font = new Font("Segoe UI", 9.5F);
            txtTenND_BK.Location = new Point(514, 43);
            txtTenND_BK.Margin = new Padding(3, 4, 3, 4);
            txtTenND_BK.Name = "txtTenND_BK";
            txtTenND_BK.Size = new Size(417, 29);
            txtTenND_BK.TabIndex = 5;

            // 
            // lblTenND_BK
            // 
            lblTenND_BK.AutoSize = true;
            lblTenND_BK.Font = new Font("Segoe UI", 9.5F);
            lblTenND_BK.Location = new Point(394, 47);
            lblTenND_BK.Name = "lblTenND_BK";
            lblTenND_BK.Size = new Size(111, 21);
            lblTenND_BK.TabIndex = 4;
            lblTenND_BK.Text = "Tên độc giả (*):";

            // 
            // txtTenDN_BK
            // 
            txtTenDN_BK.Font = new Font("Segoe UI", 9.5F);
            txtTenDN_BK.Location = new Point(166, 99);
            txtTenDN_BK.Margin = new Padding(3, 4, 3, 4);
            txtTenDN_BK.Name = "txtTenDN_BK";
            txtTenDN_BK.Size = new Size(199, 29);
            txtTenDN_BK.TabIndex = 3;

            // 
            // lblTenDN_BK
            // 
            lblTenDN_BK.AutoSize = true;
            lblTenDN_BK.Font = new Font("Segoe UI", 9.5F);
            lblTenDN_BK.Location = new Point(21, 103);
            lblTenDN_BK.Name = "lblTenDN_BK";
            lblTenDN_BK.Size = new Size(134, 21);
            lblTenDN_BK.TabIndex = 2;
            lblTenDN_BK.Text = "Tên đăng nhập (*):";

            // 
            // txtMaND_BK
            // 
            txtMaND_BK.BackColor = Color.WhiteSmoke;
            txtMaND_BK.Font = new Font("Segoe UI", 9.5F);
            txtMaND_BK.Location = new Point(166, 43);
            txtMaND_BK.Margin = new Padding(3, 4, 3, 4);
            txtMaND_BK.Name = "txtMaND_BK";
            txtMaND_BK.ReadOnly = true;
            txtMaND_BK.Size = new Size(199, 29);
            txtMaND_BK.TabIndex = 1;

            // 
            // lblMaND_BK
            // 
            lblMaND_BK.AutoSize = true;
            lblMaND_BK.Font = new Font("Segoe UI", 9.5F);
            lblMaND_BK.Location = new Point(21, 47);
            lblMaND_BK.Name = "lblMaND_BK";
            lblMaND_BK.Size = new Size(89, 21);
            lblMaND_BK.TabIndex = 0;
            lblMaND_BK.Text = "Mã độc giả:";

            // 
            // frmDocGia
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1391, 850);
            Controls.Add(tabDocGiaSub);
            Font = new Font("Segoe UI", 9F);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmDocGia";
            Padding = new Padding(9, 11, 9, 11);
            Text = "Quản lý Độc giả - Đọc Giả Toàn Trí";
            tabDocGiaSub.ResumeLayout(false);
            tpDocGiaHoatDong.ResumeLayout(false);
            tpDocGiaHoatDong.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocGiaHoatDong).EndInit();
            pnlSearchHD.ResumeLayout(false);
            pnlSearchHD.PerformLayout();
            grpThongTinDocGiaHD.ResumeLayout(false);
            grpThongTinDocGiaHD.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar_HD).EndInit();
            tpDocGiaBiKhoa.ResumeLayout(false);
            tpDocGiaBiKhoa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocGiaBiKhoa).EndInit();
            pnlSearchBK.ResumeLayout(false);
            pnlSearchBK.PerformLayout();
            grpThongTinDocGiaBK.ResumeLayout(false);
            grpThongTinDocGiaBK.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar_BK).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabDocGiaSub;
        private TabPage tpDocGiaHoatDong;
        private TabPage tpDocGiaBiKhoa;
        private GroupBox grpThongTinDocGiaHD;
        private Label lblMaND_HD;
        private TextBox txtMaND_HD;
        private Label lblTenDN_HD;
        private TextBox txtTenDN_HD;
        private Label lblTenND_HD;
        private TextBox txtTenND_HD;
        private Label lblMatKhau_HD;
        private TextBox txtMatKhau_HD;
        private Button btnHienMK_HD;
        private Label lblAnh_HD;
        private TextBox txtAnh_HD;
        private Button btnChonAnh_HD;
        private Button btnCapNhat_HD;
        private Button btnXoa_HD;
        private Button btnKhoa_HD;
        private Button btnNhapMoi_HD;
        private PictureBox picAvatar_HD;
        private Panel pnlSearchHD;
        private Label lblTim_HD;
        private TextBox txtTimKiem_HD;
        private Button btnTimKiem_HD;
        private DataGridView dgvDocGiaHoatDong;
        private GroupBox grpThongTinDocGiaBK;
        private Label lblMaND_BK;
        private TextBox txtMaND_BK;
        private Label lblTenDN_BK;
        private TextBox txtTenDN_BK;
        private Label lblTenND_BK;
        private TextBox txtTenND_BK;
        private Label lblMatKhau_BK;
        private TextBox txtMatKhau_BK;
        private Button btnHienMK_BK;
        private Label lblAnh_BK;
        private TextBox txtAnh_BK;
        private Button btnChonAnh_BK;
        private Button btnCapNhat_BK;
        private Button btnXoa_BK;
        private Button btnMoKhoa_BK;
        private Button btnNhapMoi_BK;
        private PictureBox picAvatar_BK;
        private Panel pnlSearchBK;
        private Label lblTim_BK;
        private TextBox txtTimKiem_BK;
        private Button btnTimKiem_BK;
        private DataGridView dgvDocGiaBiKhoa;
    }
}
