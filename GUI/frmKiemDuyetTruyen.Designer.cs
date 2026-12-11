using System.Drawing;
using System.Windows.Forms;

namespace N7_D19_PM3.GUI
{
    partial class frmKiemDuyetTruyen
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
            pnlHeader = new Panel();
            btnLamMoiHeThong = new Button();
            lblTrangThaiCSDL = new Label();
            lblSubHeader = new Label();
            lblMainHeader = new Label();
            tabMain = new TabControl();
            tpKiemDuyet = new TabPage();
            dgvTruyen = new DataGridView();
            pnlSearch = new Panel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocTrangThai = new Label();
            cboLocTrangThai = new ComboBox();
            btnTimKiem = new Button();
            grpThongTin = new GroupBox();
            lblMaTruyen = new Label();
            txtMaTruyen = new TextBox();
            lblTrangThaiHienTai = new Label();
            txtTrangThaiHienTai = new TextBox();
            lblAdmin = new Label();
            cboAdmin = new ComboBox();
            lblTenTruyen = new Label();
            txtTenTruyen = new TextBox();
            lblTacGia = new Label();
            txtTacGia = new TextBox();
            lblTheLoai = new Label();
            txtTheLoai = new TextBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            lblLiDo = new Label();
            txtLiDo = new TextBox();
            picAnhBia = new PictureBox();
            btnDuyet = new Button();
            btnYeuCauSua = new Button();
            btnTuChoi = new Button();
            btnNhapMoi = new Button();
            tpLichSu = new TabPage();
            dgvLichSu = new DataGridView();
            pnlLichSuTop = new Panel();
            lblLichSuInfo = new Label();
            btnXemTatCaLichSu = new Button();
            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tpKiemDuyet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).BeginInit();
            pnlSearch.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhBia).BeginInit();
            tpLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
            pnlLichSuTop.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(btnLamMoiHeThong);
            pnlHeader.Controls.Add(lblTrangThaiCSDL);
            pnlHeader.Controls.Add(lblSubHeader);
            pnlHeader.Controls.Add(lblMainHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1399, 96);
            pnlHeader.TabIndex = 1;
            // 
            // btnLamMoiHeThong
            // 
            btnLamMoiHeThong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoiHeThong.BackColor = Color.FromArgb(37, 99, 235);
            btnLamMoiHeThong.Cursor = Cursors.Hand;
            btnLamMoiHeThong.FlatAppearance.BorderSize = 0;
            btnLamMoiHeThong.FlatStyle = FlatStyle.Flat;
            btnLamMoiHeThong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoiHeThong.ForeColor = Color.White;
            btnLamMoiHeThong.Location = new Point(1269, 24);
            btnLamMoiHeThong.Name = "btnLamMoiHeThong";
            btnLamMoiHeThong.Size = new Size(110, 48);
            btnLamMoiHeThong.TabIndex = 0;
            btnLamMoiHeThong.Text = "Làm mới";
            btnLamMoiHeThong.UseVisualStyleBackColor = false;
            // 
            // lblTrangThaiCSDL
            // 
            lblTrangThaiCSDL.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTrangThaiCSDL.AutoSize = true;
            lblTrangThaiCSDL.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
            lblTrangThaiCSDL.Location = new Point(983, 36);
            lblTrangThaiCSDL.Name = "lblTrangThaiCSDL";
            lblTrangThaiCSDL.Size = new Size(230, 21);
            lblTrangThaiCSDL.TabIndex = 1;
            lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";
            // 
            // lblSubHeader
            // 
            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9F);
            lblSubHeader.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubHeader.Location = new Point(23, 59);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Size = new Size(575, 20);
            lblSubHeader.TabIndex = 2;
            lblSubHeader.Text = "Đọc Giả Toàn Trí • Phê duyệt, yêu cầu chỉnh sửa, từ chối và theo dõi lịch sử kiểm duyệt";
            // 
            // lblMainHeader
            // 
            lblMainHeader.AutoSize = true;
            lblMainHeader.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblMainHeader.ForeColor = Color.White;
            lblMainHeader.Location = new Point(21, 16);
            lblMainHeader.Name = "lblMainHeader";
            lblMainHeader.Size = new Size(266, 35);
            lblMainHeader.TabIndex = 3;
            lblMainHeader.Text = "KIỂM DUYỆT TRUYỆN";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tpKiemDuyet);
            tabMain.Controls.Add(tpLichSu);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabMain.ItemSize = new Size(210, 34);
            tabMain.Location = new Point(0, 96);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1399, 892);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.TabIndex = 0;
            // 
            // tpKiemDuyet
            // 
            tpKiemDuyet.BackColor = Color.White;
            tpKiemDuyet.Controls.Add(dgvTruyen);
            tpKiemDuyet.Controls.Add(pnlSearch);
            tpKiemDuyet.Controls.Add(grpThongTin);
            tpKiemDuyet.Location = new Point(4, 38);
            tpKiemDuyet.Name = "tpKiemDuyet";
            tpKiemDuyet.Padding = new Padding(14, 16, 14, 16);
            tpKiemDuyet.Size = new Size(1391, 850);
            tpKiemDuyet.TabIndex = 0;
            tpKiemDuyet.Text = "Kiểm duyệt truyện";
            // 
            // dgvTruyen
            // 
            dgvTruyen.AllowUserToAddRows = false;
            dgvTruyen.AllowUserToDeleteRows = false;
            dgvTruyen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTruyen.BackgroundColor = Color.White;
            dgvTruyen.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvTruyen.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvTruyen.ColumnHeadersHeight = 36;
            dgvTruyen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvTruyen.DefaultCellStyle = dataGridViewCellStyle2;
            dgvTruyen.Dock = DockStyle.Fill;
            dgvTruyen.EnableHeadersVisualStyles = false;
            dgvTruyen.GridColor = Color.FromArgb(226, 232, 240);
            dgvTruyen.Location = new Point(14, 467);
            dgvTruyen.MultiSelect = false;
            dgvTruyen.Name = "dgvTruyen";
            dgvTruyen.ReadOnly = true;
            dgvTruyen.RowHeadersVisible = false;
            dgvTruyen.RowHeadersWidth = 51;
            dgvTruyen.RowTemplate.Height = 30;
            dgvTruyen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTruyen.Size = new Size(1363, 367);
            dgvTruyen.TabIndex = 0;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(248, 250, 252);
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(lblTimKiem);
            pnlSearch.Controls.Add(txtTimKiem);
            pnlSearch.Controls.Add(lblLocTrangThai);
            pnlSearch.Controls.Add(cboLocTrangThai);
            pnlSearch.Controls.Add(btnTimKiem);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(14, 401);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1363, 66);
            pnlSearch.TabIndex = 1;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F);
            lblTimKiem.Location = new Point(18, 20);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(147, 21);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm truyện / tác giả:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(175, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(360, 29);
            txtTimKiem.TabIndex = 1;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            lblLocTrangThai.Location = new Point(558, 20);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(125, 21);
            lblLocTrangThai.TabIndex = 2;
            lblLocTrangThai.Text = "Trạng thái duyệt:";
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "ChoDuyet", "DaDuyet", "YeuCauChinhSua", "TuChoi" });
            cboLocTrangThai.Location = new Point(695, 16);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(190, 29);
            cboLocTrangThai.TabIndex = 3;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(905, 11);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(120, 42);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(lblMaTruyen);
            grpThongTin.Controls.Add(txtMaTruyen);
            grpThongTin.Controls.Add(lblTrangThaiHienTai);
            grpThongTin.Controls.Add(txtTrangThaiHienTai);
            grpThongTin.Controls.Add(lblAdmin);
            grpThongTin.Controls.Add(cboAdmin);
            grpThongTin.Controls.Add(lblTenTruyen);
            grpThongTin.Controls.Add(txtTenTruyen);
            grpThongTin.Controls.Add(lblTacGia);
            grpThongTin.Controls.Add(txtTacGia);
            grpThongTin.Controls.Add(lblTheLoai);
            grpThongTin.Controls.Add(txtTheLoai);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(txtMoTa);
            grpThongTin.Controls.Add(lblLiDo);
            grpThongTin.Controls.Add(txtLiDo);
            grpThongTin.Controls.Add(picAnhBia);
            grpThongTin.Controls.Add(btnDuyet);
            grpThongTin.Controls.Add(btnYeuCauSua);
            grpThongTin.Controls.Add(btnTuChoi);
            grpThongTin.Controls.Add(btnNhapMoi);
            grpThongTin.Dock = DockStyle.Top;
            grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTin.Location = new Point(14, 16);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1363, 385);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin truyện & Thao tác kiểm duyệt";
            // 
            // lblMaTruyen
            // 
            lblMaTruyen.AutoSize = true;
            lblMaTruyen.Font = new Font("Segoe UI", 9.5F);
            lblMaTruyen.Location = new Point(21, 42);
            lblMaTruyen.Name = "lblMaTruyen";
            lblMaTruyen.Size = new Size(84, 21);
            lblMaTruyen.TabIndex = 0;
            lblMaTruyen.Text = "Mã truyện:";
            // 
            // txtMaTruyen
            // 
            txtMaTruyen.BackColor = Color.WhiteSmoke;
            txtMaTruyen.Font = new Font("Segoe UI", 9.5F);
            txtMaTruyen.Location = new Point(140, 38);
            txtMaTruyen.Name = "txtMaTruyen";
            txtMaTruyen.ReadOnly = true;
            txtMaTruyen.Size = new Size(110, 29);
            txtMaTruyen.TabIndex = 1;
            // 
            // lblTrangThaiHienTai
            // 
            lblTrangThaiHienTai.AutoSize = true;
            lblTrangThaiHienTai.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiHienTai.Location = new Point(270, 42);
            lblTrangThaiHienTai.Name = "lblTrangThaiHienTai";
            lblTrangThaiHienTai.Size = new Size(125, 21);
            lblTrangThaiHienTai.TabIndex = 2;
            lblTrangThaiHienTai.Text = "Trạng thái duyệt:";
            // 
            // txtTrangThaiHienTai
            // 
            txtTrangThaiHienTai.BackColor = Color.WhiteSmoke;
            txtTrangThaiHienTai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTrangThaiHienTai.Location = new Point(405, 38);
            txtTrangThaiHienTai.Name = "txtTrangThaiHienTai";
            txtTrangThaiHienTai.ReadOnly = true;
            txtTrangThaiHienTai.Size = new Size(185, 29);
            txtTrangThaiHienTai.TabIndex = 3;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Segoe UI", 9.5F);
            lblAdmin.Location = new Point(610, 42);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(123, 21);
            lblAdmin.TabIndex = 4;
            lblAdmin.Text = "Admin duyệt (*):";
            // 
            // cboAdmin
            // 
            cboAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdmin.Font = new Font("Segoe UI", 9.5F);
            cboAdmin.Location = new Point(745, 38);
            cboAdmin.Name = "cboAdmin";
            cboAdmin.Size = new Size(275, 29);
            cboAdmin.TabIndex = 5;
            // 
            // lblTenTruyen
            // 
            lblTenTruyen.AutoSize = true;
            lblTenTruyen.Font = new Font("Segoe UI", 9.5F);
            lblTenTruyen.Location = new Point(21, 86);
            lblTenTruyen.Name = "lblTenTruyen";
            lblTenTruyen.Size = new Size(85, 21);
            lblTenTruyen.TabIndex = 6;
            lblTenTruyen.Text = "Tên truyện:";
            // 
            // txtTenTruyen
            // 
            txtTenTruyen.BackColor = Color.WhiteSmoke;
            txtTenTruyen.Font = new Font("Segoe UI", 9.5F);
            txtTenTruyen.Location = new Point(140, 82);
            txtTenTruyen.Name = "txtTenTruyen";
            txtTenTruyen.ReadOnly = true;
            txtTenTruyen.Size = new Size(450, 29);
            txtTenTruyen.TabIndex = 7;
            // 
            // lblTacGia
            // 
            lblTacGia.AutoSize = true;
            lblTacGia.Font = new Font("Segoe UI", 9.5F);
            lblTacGia.Location = new Point(610, 86);
            lblTacGia.Name = "lblTacGia";
            lblTacGia.Size = new Size(59, 21);
            lblTacGia.TabIndex = 8;
            lblTacGia.Text = "Tác giả:";
            // 
            // txtTacGia
            // 
            txtTacGia.BackColor = Color.WhiteSmoke;
            txtTacGia.Font = new Font("Segoe UI", 9.5F);
            txtTacGia.Location = new Point(745, 82);
            txtTacGia.Name = "txtTacGia";
            txtTacGia.ReadOnly = true;
            txtTacGia.Size = new Size(275, 29);
            txtTacGia.TabIndex = 9;
            // 
            // lblTheLoai
            // 
            lblTheLoai.AutoSize = true;
            lblTheLoai.Font = new Font("Segoe UI", 9.5F);
            lblTheLoai.Location = new Point(21, 130);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Size = new Size(67, 21);
            lblTheLoai.TabIndex = 10;
            lblTheLoai.Text = "Thể loại:";
            // 
            // txtTheLoai
            // 
            txtTheLoai.BackColor = Color.WhiteSmoke;
            txtTheLoai.Font = new Font("Segoe UI", 9.5F);
            txtTheLoai.Location = new Point(140, 126);
            txtTheLoai.Name = "txtTheLoai";
            txtTheLoai.ReadOnly = true;
            txtTheLoai.Size = new Size(880, 29);
            txtTheLoai.TabIndex = 11;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.Location = new Point(21, 174);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(102, 21);
            lblMoTa.TabIndex = 12;
            lblMoTa.Text = "Mô tả truyện:";
            // 
            // txtMoTa
            // 
            txtMoTa.BackColor = Color.WhiteSmoke;
            txtMoTa.Font = new Font("Segoe UI", 9.5F);
            txtMoTa.Location = new Point(140, 170);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ReadOnly = true;
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(880, 62);
            txtMoTa.TabIndex = 13;
            // 
            // lblLiDo
            // 
            lblLiDo.AutoSize = true;
            lblLiDo.Font = new Font("Segoe UI", 9.5F);
            lblLiDo.Location = new Point(21, 248);
            lblLiDo.Name = "lblLiDo";
            lblLiDo.Size = new Size(117, 21);
            lblLiDo.TabIndex = 14;
            lblLiDo.Text = "Lý do / Ghi chú:";
            // 
            // txtLiDo
            // 
            txtLiDo.Font = new Font("Segoe UI", 9.5F);
            txtLiDo.Location = new Point(140, 244);
            txtLiDo.Multiline = true;
            txtLiDo.Name = "txtLiDo";
            txtLiDo.ScrollBars = ScrollBars.Vertical;
            txtLiDo.Size = new Size(880, 58);
            txtLiDo.TabIndex = 15;
            // 
            // picAnhBia
            // 
            picAnhBia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAnhBia.BackColor = Color.FromArgb(226, 232, 240);
            picAnhBia.BorderStyle = BorderStyle.FixedSingle;
            picAnhBia.Location = new Point(1045, 36);
            picAnhBia.Name = "picAnhBia";
            picAnhBia.Size = new Size(295, 326);
            picAnhBia.SizeMode = PictureBoxSizeMode.Zoom;
            picAnhBia.TabIndex = 16;
            picAnhBia.TabStop = false;
            // 
            // btnDuyet
            // 
            btnDuyet.BackColor = Color.FromArgb(40, 167, 69);
            btnDuyet.Cursor = Cursors.Hand;
            btnDuyet.FlatAppearance.BorderSize = 0;
            btnDuyet.FlatStyle = FlatStyle.Flat;
            btnDuyet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDuyet.ForeColor = Color.White;
            btnDuyet.Location = new Point(140, 316);
            btnDuyet.Name = "btnDuyet";
            btnDuyet.Size = new Size(155, 48);
            btnDuyet.TabIndex = 17;
            btnDuyet.Text = "Duyệt truyện";
            btnDuyet.UseVisualStyleBackColor = false;
            // 
            // btnYeuCauSua
            // 
            btnYeuCauSua.BackColor = Color.FromArgb(217, 119, 6);
            btnYeuCauSua.Cursor = Cursors.Hand;
            btnYeuCauSua.FlatAppearance.BorderSize = 0;
            btnYeuCauSua.FlatStyle = FlatStyle.Flat;
            btnYeuCauSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnYeuCauSua.ForeColor = Color.White;
            btnYeuCauSua.Location = new Point(312, 316);
            btnYeuCauSua.Name = "btnYeuCauSua";
            btnYeuCauSua.Size = new Size(185, 48);
            btnYeuCauSua.TabIndex = 18;
            btnYeuCauSua.Text = "Yêu cầu chỉnh sửa";
            btnYeuCauSua.UseVisualStyleBackColor = false;
            // 
            // btnTuChoi
            // 
            btnTuChoi.BackColor = Color.FromArgb(220, 53, 69);
            btnTuChoi.Cursor = Cursors.Hand;
            btnTuChoi.FlatAppearance.BorderSize = 0;
            btnTuChoi.FlatStyle = FlatStyle.Flat;
            btnTuChoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTuChoi.ForeColor = Color.White;
            btnTuChoi.Location = new Point(514, 316);
            btnTuChoi.Name = "btnTuChoi";
            btnTuChoi.Size = new Size(150, 48);
            btnTuChoi.TabIndex = 19;
            btnTuChoi.Text = "Từ chối";
            btnTuChoi.UseVisualStyleBackColor = false;
            // 
            // btnNhapMoi
            // 
            btnNhapMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnNhapMoi.Cursor = Cursors.Hand;
            btnNhapMoi.FlatAppearance.BorderSize = 0;
            btnNhapMoi.FlatStyle = FlatStyle.Flat;
            btnNhapMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNhapMoi.ForeColor = Color.White;
            btnNhapMoi.Location = new Point(681, 316);
            btnNhapMoi.Name = "btnNhapMoi";
            btnNhapMoi.Size = new Size(135, 48);
            btnNhapMoi.TabIndex = 20;
            btnNhapMoi.Text = "Nhập mới";
            btnNhapMoi.UseVisualStyleBackColor = false;
            // 
            // tpLichSu
            // 
            tpLichSu.BackColor = Color.White;
            tpLichSu.Controls.Add(dgvLichSu);
            tpLichSu.Controls.Add(pnlLichSuTop);
            tpLichSu.Location = new Point(4, 38);
            tpLichSu.Name = "tpLichSu";
            tpLichSu.Padding = new Padding(14, 16, 14, 16);
            tpLichSu.Size = new Size(192, 58);
            tpLichSu.TabIndex = 1;
            tpLichSu.Text = "Lịch sử kiểm duyệt";
            // 
            // dgvLichSu
            // 
            dgvLichSu.AllowUserToAddRows = false;
            dgvLichSu.AllowUserToDeleteRows = false;
            dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSu.BackgroundColor = Color.White;
            dgvLichSu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLichSu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvLichSu.ColumnHeadersHeight = 36;
            dgvLichSu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvLichSu.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLichSu.Dock = DockStyle.Fill;
            dgvLichSu.EnableHeadersVisualStyles = false;
            dgvLichSu.GridColor = Color.FromArgb(226, 232, 240);
            dgvLichSu.Location = new Point(14, 78);
            dgvLichSu.MultiSelect = false;
            dgvLichSu.Name = "dgvLichSu";
            dgvLichSu.ReadOnly = true;
            dgvLichSu.RowHeadersVisible = false;
            dgvLichSu.RowHeadersWidth = 51;
            dgvLichSu.RowTemplate.Height = 30;
            dgvLichSu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSu.Size = new Size(164, 0);
            dgvLichSu.TabIndex = 0;
            // 
            // pnlLichSuTop
            // 
            pnlLichSuTop.BackColor = Color.FromArgb(248, 250, 252);
            pnlLichSuTop.BorderStyle = BorderStyle.FixedSingle;
            pnlLichSuTop.Controls.Add(lblLichSuInfo);
            pnlLichSuTop.Controls.Add(btnXemTatCaLichSu);
            pnlLichSuTop.Dock = DockStyle.Top;
            pnlLichSuTop.Location = new Point(14, 16);
            pnlLichSuTop.Name = "pnlLichSuTop";
            pnlLichSuTop.Size = new Size(164, 62);
            pnlLichSuTop.TabIndex = 1;
            // 
            // lblLichSuInfo
            // 
            lblLichSuInfo.AutoSize = true;
            lblLichSuInfo.Font = new Font("Segoe UI", 9.5F);
            lblLichSuInfo.Location = new Point(18, 20);
            lblLichSuInfo.Name = "lblLichSuInfo";
            lblLichSuInfo.Size = new Size(675, 21);
            lblLichSuInfo.TabIndex = 0;
            lblLichSuInfo.Text = "Chọn một truyện ở tab Kiểm duyệt để xem lịch sử riêng, hoặc bấm nút bên cạnh để xem toàn bộ.";
            // 
            // btnXemTatCaLichSu
            // 
            btnXemTatCaLichSu.BackColor = Color.FromArgb(37, 99, 235);
            btnXemTatCaLichSu.Cursor = Cursors.Hand;
            btnXemTatCaLichSu.FlatAppearance.BorderSize = 0;
            btnXemTatCaLichSu.FlatStyle = FlatStyle.Flat;
            btnXemTatCaLichSu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXemTatCaLichSu.ForeColor = Color.White;
            btnXemTatCaLichSu.Location = new Point(760, 10);
            btnXemTatCaLichSu.Name = "btnXemTatCaLichSu";
            btnXemTatCaLichSu.Size = new Size(180, 40);
            btnXemTatCaLichSu.TabIndex = 1;
            btnXemTatCaLichSu.Text = "Xem tất cả lịch sử";
            btnXemTatCaLichSu.UseVisualStyleBackColor = false;
            // 
            // frmKiemDuyetTruyen
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1399, 988);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Name = "frmKiemDuyetTruyen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kiểm duyệt Truyện - Độc Giả Toàn Trí";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tpKiemDuyet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhBia).EndInit();
            tpLichSu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
            pnlLichSuTop.ResumeLayout(false);
            pnlLichSuTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblMainHeader;
        private Label lblSubHeader;
        private Label lblTrangThaiCSDL;
        private Button btnLamMoiHeThong;

        private TabControl tabMain;
        private TabPage tpKiemDuyet;
        private TabPage tpLichSu;

        private GroupBox grpThongTin;
        private Label lblMaTruyen;
        private TextBox txtMaTruyen;
        private Label lblTrangThaiHienTai;
        private TextBox txtTrangThaiHienTai;
        private Label lblAdmin;
        private ComboBox cboAdmin;
        private Label lblTenTruyen;
        private TextBox txtTenTruyen;
        private Label lblTacGia;
        private TextBox txtTacGia;
        private Label lblTheLoai;
        private TextBox txtTheLoai;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Label lblLiDo;
        private TextBox txtLiDo;
        private PictureBox picAnhBia;
        private Button btnDuyet;
        private Button btnYeuCauSua;
        private Button btnTuChoi;
        private Button btnNhapMoi;

        private Panel pnlSearch;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocTrangThai;
        private ComboBox cboLocTrangThai;
        private Button btnTimKiem;
        private DataGridView dgvTruyen;

        private Panel pnlLichSuTop;
        private Label lblLichSuInfo;
        private Button btnXemTatCaLichSu;
        private DataGridView dgvLichSu;
    }
}
