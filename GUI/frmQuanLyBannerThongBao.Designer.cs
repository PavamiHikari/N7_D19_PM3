namespace N7_D19_PM3.GUI
{
    partial class frmQuanLyBannerThongBao
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblDbStatus = new Label();
            btnKetNoiDB = new Button();
            btnLamMoiTatCa = new Button();
            tabMain = new TabControl();
            tabBanner = new TabPage();
            dgvBanner = new DataGridView();
            pnlBannerSearch = new Panel();
            lblBannerTim = new Label();
            txtBannerTim = new TextBox();
            lblBannerLocViTri = new Label();
            cboBannerLocViTri = new ComboBox();
            lblBannerLocTrangThai = new Label();
            cboBannerLocTrangThai = new ComboBox();
            btnBannerTim = new Button();
            grpBannerInfo = new GroupBox();
            lblMaBanner = new Label();
            txtMaBanner = new TextBox();
            lblBannerTieuDe = new Label();
            txtBannerTieuDe = new TextBox();
            lblBannerHinhAnh = new Label();
            txtBannerHinhAnh = new TextBox();
            btnChonAnh = new Button();
            picBannerPreview = new PictureBox();
            lblBannerViTri = new Label();
            cboBannerViTri = new ComboBox();
            lblBannerThuTu = new Label();
            numBannerThuTu = new NumericUpDown();
            lblBannerAdmin = new Label();
            cboBannerAdmin = new ComboBox();
            lblBannerBatDau = new Label();
            dtpBannerBatDau = new DateTimePicker();
            lblBannerKetThuc = new Label();
            dtpBannerKetThuc = new DateTimePicker();
            chkBannerTrangThai = new CheckBox();
            btnBannerThem = new Button();
            btnBannerSua = new Button();
            btnBannerXoa = new Button();
            btnBannerBatTat = new Button();
            btnBannerMoi = new Button();
            tabThongBao = new TabPage();
            dgvThongBao = new DataGridView();
            pnlThongBaoSearch = new Panel();
            lblThongBaoTim = new Label();
            txtThongBaoTim = new TextBox();
            lblThongBaoLocLoai = new Label();
            cboThongBaoLocLoai = new ComboBox();
            chkThongBaoLocTrangChu = new CheckBox();
            btnThongBaoTim = new Button();
            grpThongBaoInfo = new GroupBox();
            lblMaThongBao = new Label();
            txtMaThongBao = new TextBox();
            lblThongBaoTieuDe = new Label();
            txtThongBaoTieuDe = new TextBox();
            lblThongBaoLoai = new Label();
            cboThongBaoLoai = new ComboBox();
            lblThongBaoNoiDung = new Label();
            txtThongBaoNoiDung = new TextBox();
            lblThongBaoHetHan = new Label();
            dtpThongBaoHetHan = new DateTimePicker();
            lblThongBaoAdmin = new Label();
            cboThongBaoAdmin = new ComboBox();
            chkThongBaoTrangChu = new CheckBox();
            btnThongBaoThem = new Button();
            btnThongBaoSua = new Button();
            btnThongBaoXoa = new Button();
            btnThongBaoGhim = new Button();
            btnThongBaoMoi = new Button();
            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tabBanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBanner).BeginInit();
            pnlBannerSearch.SuspendLayout();
            grpBannerInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBannerPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBannerThuTu).BeginInit();
            tabThongBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongBao).BeginInit();
            pnlThongBaoSearch.SuspendLayout();
            grpThongBaoInfo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblDbStatus);
            pnlHeader.Controls.Add(btnKetNoiDB);
            pnlHeader.Controls.Add(btnLamMoiTatCa);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1371, 96);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(23, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(512, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ BANNER & THÔNG BÁO HỆ THỐNG";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(25, 56);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(581, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Đọc Giả Toàn Trí • Quản trị banner quảng cáo, thông báo hệ thống & nội dung trang chủ";
            // 
            // lblDbStatus
            // 
            lblDbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDbStatus.AutoSize = true;
            lblDbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDbStatus.ForeColor = Color.FromArgb(250, 204, 21);
            lblDbStatus.Location = new Point(846, 35);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Size = new Size(185, 20);
            lblDbStatus.TabIndex = 2;
            lblDbStatus.Text = "● Đang kiểm tra kết nối...";
            // 
            // btnKetNoiDB
            // 
            btnKetNoiDB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKetNoiDB.BackColor = Color.FromArgb(51, 65, 85);
            btnKetNoiDB.Cursor = Cursors.Hand;
            btnKetNoiDB.FlatAppearance.BorderSize = 0;
            btnKetNoiDB.FlatStyle = FlatStyle.Flat;
            btnKetNoiDB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKetNoiDB.ForeColor = Color.White;
            btnKetNoiDB.Location = new Point(1114, 25);
            btnKetNoiDB.Margin = new Padding(3, 4, 3, 4);
            btnKetNoiDB.Name = "btnKetNoiDB";
            btnKetNoiDB.Size = new Size(126, 45);
            btnKetNoiDB.TabIndex = 3;
            btnKetNoiDB.Text = "Kết nối CSDL";
            btnKetNoiDB.UseVisualStyleBackColor = false;
            btnKetNoiDB.Click += btnKetNoiDB_Click;
            // 
            // btnLamMoiTatCa
            // 
            btnLamMoiTatCa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoiTatCa.BackColor = Color.FromArgb(37, 99, 235);
            btnLamMoiTatCa.Cursor = Cursors.Hand;
            btnLamMoiTatCa.FlatAppearance.BorderSize = 0;
            btnLamMoiTatCa.FlatStyle = FlatStyle.Flat;
            btnLamMoiTatCa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoiTatCa.ForeColor = Color.White;
            btnLamMoiTatCa.Location = new Point(1251, 25);
            btnLamMoiTatCa.Margin = new Padding(3, 4, 3, 4);
            btnLamMoiTatCa.Name = "btnLamMoiTatCa";
            btnLamMoiTatCa.Size = new Size(103, 45);
            btnLamMoiTatCa.TabIndex = 4;
            btnLamMoiTatCa.Text = "Làm mới";
            btnLamMoiTatCa.UseVisualStyleBackColor = false;
            btnLamMoiTatCa.Click += btnLamMoiTatCa_Click;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabBanner);
            tabMain.Controls.Add(tabThongBao);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Location = new Point(0, 96);
            tabMain.Margin = new Padding(3, 4, 3, 4);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(14, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1371, 904);
            tabMain.TabIndex = 0;
            // 
            // tabBanner
            // 
            tabBanner.BackColor = Color.FromArgb(248, 250, 252);
            tabBanner.Controls.Add(dgvBanner);
            tabBanner.Controls.Add(pnlBannerSearch);
            tabBanner.Controls.Add(grpBannerInfo);
            tabBanner.Location = new Point(4, 38);
            tabBanner.Margin = new Padding(3, 4, 3, 4);
            tabBanner.Name = "tabBanner";
            tabBanner.Padding = new Padding(14, 16, 14, 16);
            tabBanner.Size = new Size(1363, 862);
            tabBanner.TabIndex = 0;
            tabBanner.Text = "Quản lý Banner quảng cáo";
            // 
            // dgvBanner
            // 
            dgvBanner.AllowUserToAddRows = false;
            dgvBanner.AllowUserToDeleteRows = false;
            dgvBanner.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBanner.BackgroundColor = Color.White;
            dgvBanner.ColumnHeadersHeight = 36;
            dgvBanner.Dock = DockStyle.Fill;
            dgvBanner.Location = new Point(14, 407);
            dgvBanner.Margin = new Padding(3, 4, 3, 4);
            dgvBanner.MultiSelect = false;
            dgvBanner.Name = "dgvBanner";
            dgvBanner.ReadOnly = true;
            dgvBanner.RowHeadersVisible = false;
            dgvBanner.RowHeadersWidth = 51;
            dgvBanner.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBanner.Size = new Size(1335, 439);
            dgvBanner.TabIndex = 0;
            dgvBanner.SelectionChanged += dgvBanner_SelectionChanged;
            // 
            // pnlBannerSearch
            // 
            pnlBannerSearch.BackColor = Color.FromArgb(241, 245, 249);
            pnlBannerSearch.Controls.Add(lblBannerTim);
            pnlBannerSearch.Controls.Add(txtBannerTim);
            pnlBannerSearch.Controls.Add(lblBannerLocViTri);
            pnlBannerSearch.Controls.Add(cboBannerLocViTri);
            pnlBannerSearch.Controls.Add(lblBannerLocTrangThai);
            pnlBannerSearch.Controls.Add(cboBannerLocTrangThai);
            pnlBannerSearch.Controls.Add(btnBannerTim);
            pnlBannerSearch.Dock = DockStyle.Top;
            pnlBannerSearch.Location = new Point(14, 343);
            pnlBannerSearch.Margin = new Padding(3, 4, 3, 4);
            pnlBannerSearch.Name = "pnlBannerSearch";
            pnlBannerSearch.Size = new Size(1335, 64);
            pnlBannerSearch.TabIndex = 1;
            // 
            // lblBannerTim
            // 
            lblBannerTim.AutoSize = true;
            lblBannerTim.Font = new Font("Segoe UI", 9.5F);
            lblBannerTim.Location = new Point(11, 19);
            lblBannerTim.Name = "lblBannerTim";
            lblBannerTim.Size = new Size(90, 21);
            lblBannerTim.TabIndex = 0;
            lblBannerTim.Text = "Tìm tiêu đề:";
            // 
            // txtBannerTim
            // 
            txtBannerTim.Font = new Font("Segoe UI", 9.5F);
            txtBannerTim.Location = new Point(112, 13);
            txtBannerTim.Margin = new Padding(3, 4, 3, 4);
            txtBannerTim.Name = "txtBannerTim";
            txtBannerTim.Size = new Size(285, 29);
            txtBannerTim.TabIndex = 1;
            txtBannerTim.TextChanged += txtBannerTim_TextChanged;
            // 
            // lblBannerLocViTri
            // 
            lblBannerLocViTri.AutoSize = true;
            lblBannerLocViTri.Font = new Font("Segoe UI", 9.5F);
            lblBannerLocViTri.Location = new Point(417, 19);
            lblBannerLocViTri.Name = "lblBannerLocViTri";
            lblBannerLocViTri.Size = new Size(46, 21);
            lblBannerLocViTri.TabIndex = 2;
            lblBannerLocViTri.Text = "Vị trí:";
            // 
            // cboBannerLocViTri
            // 
            cboBannerLocViTri.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerLocViTri.Font = new Font("Segoe UI", 9.5F);
            cboBannerLocViTri.Items.AddRange(new object[] { "Tất cả", "TrangChu", "BannerChinh", "Sidebar", "ChanTrang" });
            cboBannerLocViTri.Location = new Point(474, 13);
            cboBannerLocViTri.Margin = new Padding(3, 4, 3, 4);
            cboBannerLocViTri.Name = "cboBannerLocViTri";
            cboBannerLocViTri.Size = new Size(165, 29);
            cboBannerLocViTri.TabIndex = 3;
            cboBannerLocViTri.SelectedIndexChanged += cboBannerLocViTri_SelectedIndexChanged;
            // 
            // lblBannerLocTrangThai
            // 
            lblBannerLocTrangThai.AutoSize = true;
            lblBannerLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            lblBannerLocTrangThai.Location = new Point(657, 19);
            lblBannerLocTrangThai.Name = "lblBannerLocTrangThai";
            lblBannerLocTrangThai.Size = new Size(82, 21);
            lblBannerLocTrangThai.TabIndex = 4;
            lblBannerLocTrangThai.Text = "Trạng thái:";
            // 
            // cboBannerLocTrangThai
            // 
            cboBannerLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboBannerLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Hiển thị", "Đang ẩn" });
            cboBannerLocTrangThai.Location = new Point(749, 13);
            cboBannerLocTrangThai.Margin = new Padding(3, 4, 3, 4);
            cboBannerLocTrangThai.Name = "cboBannerLocTrangThai";
            cboBannerLocTrangThai.Size = new Size(154, 29);
            cboBannerLocTrangThai.TabIndex = 5;
            cboBannerLocTrangThai.SelectedIndexChanged += cboBannerLocTrangThai_SelectedIndexChanged;
            // 
            // btnBannerTim
            // 
            btnBannerTim.BackColor = Color.FromArgb(37, 99, 235);
            btnBannerTim.Cursor = Cursors.Hand;
            btnBannerTim.FlatAppearance.BorderSize = 0;
            btnBannerTim.FlatStyle = FlatStyle.Flat;
            btnBannerTim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBannerTim.ForeColor = Color.White;
            btnBannerTim.Location = new Point(920, 12);
            btnBannerTim.Margin = new Padding(3, 4, 3, 4);
            btnBannerTim.Name = "btnBannerTim";
            btnBannerTim.Size = new Size(109, 39);
            btnBannerTim.TabIndex = 6;
            btnBannerTim.Text = "Tìm kiếm";
            btnBannerTim.UseVisualStyleBackColor = false;
            btnBannerTim.Click += btnBannerTim_Click;
            // 
            // grpBannerInfo
            // 
            grpBannerInfo.BackColor = Color.White;
            grpBannerInfo.Controls.Add(lblMaBanner);
            grpBannerInfo.Controls.Add(txtMaBanner);
            grpBannerInfo.Controls.Add(lblBannerTieuDe);
            grpBannerInfo.Controls.Add(txtBannerTieuDe);
            grpBannerInfo.Controls.Add(lblBannerHinhAnh);
            grpBannerInfo.Controls.Add(txtBannerHinhAnh);
            grpBannerInfo.Controls.Add(btnChonAnh);
            grpBannerInfo.Controls.Add(picBannerPreview);
            grpBannerInfo.Controls.Add(lblBannerViTri);
            grpBannerInfo.Controls.Add(cboBannerViTri);
            grpBannerInfo.Controls.Add(lblBannerThuTu);
            grpBannerInfo.Controls.Add(numBannerThuTu);
            grpBannerInfo.Controls.Add(lblBannerAdmin);
            grpBannerInfo.Controls.Add(cboBannerAdmin);
            grpBannerInfo.Controls.Add(lblBannerBatDau);
            grpBannerInfo.Controls.Add(dtpBannerBatDau);
            grpBannerInfo.Controls.Add(lblBannerKetThuc);
            grpBannerInfo.Controls.Add(dtpBannerKetThuc);
            grpBannerInfo.Controls.Add(chkBannerTrangThai);
            grpBannerInfo.Controls.Add(btnBannerThem);
            grpBannerInfo.Controls.Add(btnBannerSua);
            grpBannerInfo.Controls.Add(btnBannerXoa);
            grpBannerInfo.Controls.Add(btnBannerBatTat);
            grpBannerInfo.Controls.Add(btnBannerMoi);
            grpBannerInfo.Dock = DockStyle.Top;
            grpBannerInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBannerInfo.ForeColor = Color.FromArgb(30, 41, 59);
            grpBannerInfo.Location = new Point(14, 16);
            grpBannerInfo.Margin = new Padding(3, 4, 3, 4);
            grpBannerInfo.Name = "grpBannerInfo";
            grpBannerInfo.Padding = new Padding(3, 4, 3, 4);
            grpBannerInfo.Size = new Size(1335, 327);
            grpBannerInfo.TabIndex = 2;
            grpBannerInfo.TabStop = false;
            grpBannerInfo.Text = "Thông tin Banner quảng cáo";
            // 
            // lblMaBanner
            // 
            lblMaBanner.AutoSize = true;
            lblMaBanner.Font = new Font("Segoe UI", 9.5F);
            lblMaBanner.Location = new Point(21, 45);
            lblMaBanner.Name = "lblMaBanner";
            lblMaBanner.Size = new Size(88, 21);
            lblMaBanner.TabIndex = 0;
            lblMaBanner.Text = "Mã Banner:";
            // 
            // txtMaBanner
            // 
            txtMaBanner.BackColor = Color.FromArgb(241, 245, 249);
            txtMaBanner.Font = new Font("Segoe UI", 9.5F);
            txtMaBanner.Location = new Point(135, 40);
            txtMaBanner.Margin = new Padding(3, 4, 3, 4);
            txtMaBanner.Name = "txtMaBanner";
            txtMaBanner.ReadOnly = true;
            txtMaBanner.Size = new Size(114, 29);
            txtMaBanner.TabIndex = 1;
            // 
            // lblBannerTieuDe
            // 
            lblBannerTieuDe.AutoSize = true;
            lblBannerTieuDe.Font = new Font("Segoe UI", 9.5F);
            lblBannerTieuDe.Location = new Point(270, 45);
            lblBannerTieuDe.Name = "lblBannerTieuDe";
            lblBannerTieuDe.Size = new Size(84, 21);
            lblBannerTieuDe.TabIndex = 2;
            lblBannerTieuDe.Text = "Tiêu đề (*):";
            // 
            // txtBannerTieuDe
            // 
            txtBannerTieuDe.Font = new Font("Segoe UI", 9.5F);
            txtBannerTieuDe.Location = new Point(366, 40);
            txtBannerTieuDe.Margin = new Padding(3, 4, 3, 4);
            txtBannerTieuDe.Name = "txtBannerTieuDe";
            txtBannerTieuDe.Size = new Size(565, 29);
            txtBannerTieuDe.TabIndex = 3;
            // 
            // lblBannerHinhAnh
            // 
            lblBannerHinhAnh.AutoSize = true;
            lblBannerHinhAnh.Font = new Font("Segoe UI", 9.5F);
            lblBannerHinhAnh.Location = new Point(21, 99);
            lblBannerHinhAnh.Name = "lblBannerHinhAnh";
            lblBannerHinhAnh.Size = new Size(97, 21);
            lblBannerHinhAnh.TabIndex = 4;
            lblBannerHinhAnh.Text = "Hình ảnh (*):";
            // 
            // txtBannerHinhAnh
            // 
            txtBannerHinhAnh.Font = new Font("Segoe UI", 9.5F);
            txtBannerHinhAnh.Location = new Point(135, 93);
            txtBannerHinhAnh.Margin = new Padding(3, 4, 3, 4);
            txtBannerHinhAnh.Name = "txtBannerHinhAnh";
            txtBannerHinhAnh.Size = new Size(691, 29);
            txtBannerHinhAnh.TabIndex = 5;
            txtBannerHinhAnh.TextChanged += txtBannerHinhAnh_TextChanged;
            // 
            // btnChonAnh
            // 
            btnChonAnh.BackColor = Color.FromArgb(71, 85, 105);
            btnChonAnh.Cursor = Cursors.Hand;
            btnChonAnh.FlatAppearance.BorderSize = 0;
            btnChonAnh.FlatStyle = FlatStyle.Flat;
            btnChonAnh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh.ForeColor = Color.White;
            btnChonAnh.Location = new Point(834, 92);
            btnChonAnh.Margin = new Padding(3, 4, 3, 4);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(97, 39);
            btnChonAnh.TabIndex = 6;
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = false;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // picBannerPreview
            // 
            picBannerPreview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            picBannerPreview.BackColor = Color.FromArgb(241, 245, 249);
            picBannerPreview.BorderStyle = BorderStyle.FixedSingle;
            picBannerPreview.Location = new Point(954, 37);
            picBannerPreview.Margin = new Padding(3, 4, 3, 4);
            picBannerPreview.Name = "picBannerPreview";
            picBannerPreview.Size = new Size(361, 263);
            picBannerPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picBannerPreview.TabIndex = 7;
            picBannerPreview.TabStop = false;
            // 
            // lblBannerViTri
            // 
            lblBannerViTri.AutoSize = true;
            lblBannerViTri.Font = new Font("Segoe UI", 9.5F);
            lblBannerViTri.Location = new Point(21, 152);
            lblBannerViTri.Name = "lblBannerViTri";
            lblBannerViTri.Size = new Size(102, 21);
            lblBannerViTri.TabIndex = 8;
            lblBannerViTri.Text = "Vị trí hiển thị:";
            // 
            // cboBannerViTri
            // 
            cboBannerViTri.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerViTri.Font = new Font("Segoe UI", 9.5F);
            cboBannerViTri.Items.AddRange(new object[] { "TrangChu", "BannerChinh", "Sidebar", "ChanTrang" });
            cboBannerViTri.Location = new Point(135, 147);
            cboBannerViTri.Margin = new Padding(3, 4, 3, 4);
            cboBannerViTri.Name = "cboBannerViTri";
            cboBannerViTri.Size = new Size(199, 29);
            cboBannerViTri.TabIndex = 9;
            // 
            // lblBannerThuTu
            // 
            lblBannerThuTu.AutoSize = true;
            lblBannerThuTu.Font = new Font("Segoe UI", 9.5F);
            lblBannerThuTu.Location = new Point(357, 152);
            lblBannerThuTu.Name = "lblBannerThuTu";
            lblBannerThuTu.Size = new Size(57, 21);
            lblBannerThuTu.TabIndex = 10;
            lblBannerThuTu.Text = "Thứ tự:";
            // 
            // numBannerThuTu
            // 
            numBannerThuTu.Font = new Font("Segoe UI", 9.5F);
            numBannerThuTu.Location = new Point(429, 147);
            numBannerThuTu.Margin = new Padding(3, 4, 3, 4);
            numBannerThuTu.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numBannerThuTu.Name = "numBannerThuTu";
            numBannerThuTu.Size = new Size(91, 29);
            numBannerThuTu.TabIndex = 11;
            // 
            // lblBannerAdmin
            // 
            lblBannerAdmin.AutoSize = true;
            lblBannerAdmin.Font = new Font("Segoe UI", 9.5F);
            lblBannerAdmin.Location = new Point(543, 152);
            lblBannerAdmin.Name = "lblBannerAdmin";
            lblBannerAdmin.Size = new Size(85, 21);
            lblBannerAdmin.TabIndex = 12;
            lblBannerAdmin.Text = "Admin tạo:";
            // 
            // cboBannerAdmin
            // 
            cboBannerAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerAdmin.Font = new Font("Segoe UI", 9.5F);
            cboBannerAdmin.Location = new Point(634, 147);
            cboBannerAdmin.Margin = new Padding(3, 4, 3, 4);
            cboBannerAdmin.Name = "cboBannerAdmin";
            cboBannerAdmin.Size = new Size(297, 29);
            cboBannerAdmin.TabIndex = 13;
            // 
            // lblBannerBatDau
            // 
            lblBannerBatDau.AutoSize = true;
            lblBannerBatDau.Font = new Font("Segoe UI", 9.5F);
            lblBannerBatDau.Location = new Point(21, 205);
            lblBannerBatDau.Name = "lblBannerBatDau";
            lblBannerBatDau.Size = new Size(106, 21);
            lblBannerBatDau.TabIndex = 14;
            lblBannerBatDau.Text = "Ngày bắt đầu:";
            // 
            // dtpBannerBatDau
            // 
            dtpBannerBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpBannerBatDau.Font = new Font("Segoe UI", 9.5F);
            dtpBannerBatDau.Format = DateTimePickerFormat.Custom;
            dtpBannerBatDau.Location = new Point(135, 200);
            dtpBannerBatDau.Margin = new Padding(3, 4, 3, 4);
            dtpBannerBatDau.Name = "dtpBannerBatDau";
            dtpBannerBatDau.ShowCheckBox = true;
            dtpBannerBatDau.Size = new Size(222, 29);
            dtpBannerBatDau.TabIndex = 15;
            // 
            // lblBannerKetThuc
            // 
            lblBannerKetThuc.AutoSize = true;
            lblBannerKetThuc.Font = new Font("Segoe UI", 9.5F);
            lblBannerKetThuc.Location = new Point(377, 205);
            lblBannerKetThuc.Name = "lblBannerKetThuc";
            lblBannerKetThuc.Size = new Size(109, 21);
            lblBannerKetThuc.TabIndex = 16;
            lblBannerKetThuc.Text = "Ngày kết thúc:";
            // 
            // dtpBannerKetThuc
            // 
            dtpBannerKetThuc.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpBannerKetThuc.Font = new Font("Segoe UI", 9.5F);
            dtpBannerKetThuc.Format = DateTimePickerFormat.Custom;
            dtpBannerKetThuc.Location = new Point(497, 200);
            dtpBannerKetThuc.Margin = new Padding(3, 4, 3, 4);
            dtpBannerKetThuc.Name = "dtpBannerKetThuc";
            dtpBannerKetThuc.ShowCheckBox = true;
            dtpBannerKetThuc.Size = new Size(222, 29);
            dtpBannerKetThuc.TabIndex = 17;
            // 
            // chkBannerTrangThai
            // 
            chkBannerTrangThai.AutoSize = true;
            chkBannerTrangThai.Checked = true;
            chkBannerTrangThai.CheckState = CheckState.Checked;
            chkBannerTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkBannerTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
            chkBannerTrangThai.Location = new Point(743, 204);
            chkBannerTrangThai.Margin = new Padding(3, 4, 3, 4);
            chkBannerTrangThai.Name = "chkBannerTrangThai";
            chkBannerTrangThai.Size = new Size(191, 25);
            chkBannerTrangThai.TabIndex = 18;
            chkBannerTrangThai.Text = "Hiển thị trên website";
            // 
            // btnBannerThem
            // 
            btnBannerThem.BackColor = Color.FromArgb(22, 163, 74);
            btnBannerThem.Cursor = Cursors.Hand;
            btnBannerThem.FlatAppearance.BorderSize = 0;
            btnBannerThem.FlatStyle = FlatStyle.Flat;
            btnBannerThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerThem.ForeColor = Color.White;
            btnBannerThem.Location = new Point(21, 259);
            btnBannerThem.Margin = new Padding(3, 4, 3, 4);
            btnBannerThem.Name = "btnBannerThem";
            btnBannerThem.Size = new Size(143, 48);
            btnBannerThem.TabIndex = 19;
            btnBannerThem.Text = "+ Thêm Banner";
            btnBannerThem.UseVisualStyleBackColor = false;
            btnBannerThem.Click += btnBannerThem_Click;
            // 
            // btnBannerSua
            // 
            btnBannerSua.BackColor = Color.FromArgb(37, 99, 235);
            btnBannerSua.Cursor = Cursors.Hand;
            btnBannerSua.FlatAppearance.BorderSize = 0;
            btnBannerSua.FlatStyle = FlatStyle.Flat;
            btnBannerSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerSua.ForeColor = Color.White;
            btnBannerSua.Location = new Point(175, 259);
            btnBannerSua.Margin = new Padding(3, 4, 3, 4);
            btnBannerSua.Name = "btnBannerSua";
            btnBannerSua.Size = new Size(126, 48);
            btnBannerSua.TabIndex = 20;
            btnBannerSua.Text = "Cập nhật";
            btnBannerSua.UseVisualStyleBackColor = false;
            btnBannerSua.Click += btnBannerSua_Click;
            // 
            // btnBannerXoa
            // 
            btnBannerXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnBannerXoa.Cursor = Cursors.Hand;
            btnBannerXoa.FlatAppearance.BorderSize = 0;
            btnBannerXoa.FlatStyle = FlatStyle.Flat;
            btnBannerXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerXoa.ForeColor = Color.White;
            btnBannerXoa.Location = new Point(312, 259);
            btnBannerXoa.Margin = new Padding(3, 4, 3, 4);
            btnBannerXoa.Name = "btnBannerXoa";
            btnBannerXoa.Size = new Size(109, 48);
            btnBannerXoa.TabIndex = 21;
            btnBannerXoa.Text = "Xóa";
            btnBannerXoa.UseVisualStyleBackColor = false;
            btnBannerXoa.Click += btnBannerXoa_Click;
            // 
            // btnBannerBatTat
            // 
            btnBannerBatTat.BackColor = Color.FromArgb(217, 119, 6);
            btnBannerBatTat.Cursor = Cursors.Hand;
            btnBannerBatTat.FlatAppearance.BorderSize = 0;
            btnBannerBatTat.FlatStyle = FlatStyle.Flat;
            btnBannerBatTat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerBatTat.ForeColor = Color.White;
            btnBannerBatTat.Location = new Point(432, 259);
            btnBannerBatTat.Margin = new Padding(3, 4, 3, 4);
            btnBannerBatTat.Name = "btnBannerBatTat";
            btnBannerBatTat.Size = new Size(160, 48);
            btnBannerBatTat.TabIndex = 22;
            btnBannerBatTat.Text = "Ẩn / Hiện nhanh";
            btnBannerBatTat.UseVisualStyleBackColor = false;
            btnBannerBatTat.Click += btnBannerBatTat_Click;
            // 
            // btnBannerMoi
            // 
            btnBannerMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnBannerMoi.Cursor = Cursors.Hand;
            btnBannerMoi.FlatAppearance.BorderSize = 0;
            btnBannerMoi.FlatStyle = FlatStyle.Flat;
            btnBannerMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerMoi.ForeColor = Color.White;
            btnBannerMoi.Location = new Point(603, 259);
            btnBannerMoi.Margin = new Padding(3, 4, 3, 4);
            btnBannerMoi.Name = "btnBannerMoi";
            btnBannerMoi.Size = new Size(120, 48);
            btnBannerMoi.TabIndex = 23;
            btnBannerMoi.Text = "Nhập mới";
            btnBannerMoi.UseVisualStyleBackColor = false;
            btnBannerMoi.Click += btnBannerMoi_Click;
            // 
            // tabThongBao
            // 
            tabThongBao.BackColor = Color.FromArgb(248, 250, 252);
            tabThongBao.Controls.Add(dgvThongBao);
            tabThongBao.Controls.Add(pnlThongBaoSearch);
            tabThongBao.Controls.Add(grpThongBaoInfo);
            tabThongBao.Location = new Point(4, 38);
            tabThongBao.Margin = new Padding(3, 4, 3, 4);
            tabThongBao.Name = "tabThongBao";
            tabThongBao.Padding = new Padding(14, 16, 14, 16);
            tabThongBao.Size = new Size(1363, 862);
            tabThongBao.TabIndex = 1;
            tabThongBao.Text = "Quản lý Thông báo & Trang chủ";
            // 
            // dgvThongBao
            // 
            dgvThongBao.AllowUserToAddRows = false;
            dgvThongBao.AllowUserToDeleteRows = false;
            dgvThongBao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongBao.BackgroundColor = Color.White;
            dgvThongBao.ColumnHeadersHeight = 36;
            dgvThongBao.Dock = DockStyle.Fill;
            dgvThongBao.Location = new Point(14, 407);
            dgvThongBao.Margin = new Padding(3, 4, 3, 4);
            dgvThongBao.MultiSelect = false;
            dgvThongBao.Name = "dgvThongBao";
            dgvThongBao.ReadOnly = true;
            dgvThongBao.RowHeadersVisible = false;
            dgvThongBao.RowHeadersWidth = 51;
            dgvThongBao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongBao.Size = new Size(1335, 439);
            dgvThongBao.TabIndex = 0;
            dgvThongBao.SelectionChanged += dgvThongBao_SelectionChanged;
            // 
            // pnlThongBaoSearch
            // 
            pnlThongBaoSearch.BackColor = Color.FromArgb(241, 245, 249);
            pnlThongBaoSearch.Controls.Add(lblThongBaoTim);
            pnlThongBaoSearch.Controls.Add(txtThongBaoTim);
            pnlThongBaoSearch.Controls.Add(lblThongBaoLocLoai);
            pnlThongBaoSearch.Controls.Add(cboThongBaoLocLoai);
            pnlThongBaoSearch.Controls.Add(chkThongBaoLocTrangChu);
            pnlThongBaoSearch.Controls.Add(btnThongBaoTim);
            pnlThongBaoSearch.Dock = DockStyle.Top;
            pnlThongBaoSearch.Location = new Point(14, 343);
            pnlThongBaoSearch.Margin = new Padding(3, 4, 3, 4);
            pnlThongBaoSearch.Name = "pnlThongBaoSearch";
            pnlThongBaoSearch.Size = new Size(1335, 64);
            pnlThongBaoSearch.TabIndex = 1;
            // 
            // lblThongBaoTim
            // 
            lblThongBaoTim.AutoSize = true;
            lblThongBaoTim.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoTim.Location = new Point(11, 19);
            lblThongBaoTim.Name = "lblThongBaoTim";
            lblThongBaoTim.Size = new Size(77, 21);
            lblThongBaoTim.TabIndex = 0;
            lblThongBaoTim.Text = "Tìm kiếm:";
            // 
            // txtThongBaoTim
            // 
            txtThongBaoTim.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoTim.Location = new Point(97, 13);
            txtThongBaoTim.Margin = new Padding(3, 4, 3, 4);
            txtThongBaoTim.Name = "txtThongBaoTim";
            txtThongBaoTim.Size = new Size(308, 29);
            txtThongBaoTim.TabIndex = 1;
            txtThongBaoTim.TextChanged += txtThongBaoTim_TextChanged;
            // 
            // lblThongBaoLocLoai
            // 
            lblThongBaoLocLoai.AutoSize = true;
            lblThongBaoLocLoai.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoLocLoai.Location = new Point(429, 19);
            lblThongBaoLocLoai.Name = "lblThongBaoLocLoai";
            lblThongBaoLocLoai.Size = new Size(42, 21);
            lblThongBaoLocLoai.TabIndex = 2;
            lblThongBaoLocLoai.Text = "Loại:";
            // 
            // cboThongBaoLocLoai
            // 
            cboThongBaoLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoLocLoai.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoLocLoai.Items.AddRange(new object[] { "Tất cả", "HeThong", "SuKien", "BaoTri", "Khac" });
            cboThongBaoLocLoai.Location = new Point(478, 13);
            cboThongBaoLocLoai.Margin = new Padding(3, 4, 3, 4);
            cboThongBaoLocLoai.Name = "cboThongBaoLocLoai";
            cboThongBaoLocLoai.Size = new Size(171, 29);
            cboThongBaoLocLoai.TabIndex = 3;
            cboThongBaoLocLoai.SelectedIndexChanged += cboThongBaoLocLoai_SelectedIndexChanged;
            // 
            // chkThongBaoLocTrangChu
            // 
            chkThongBaoLocTrangChu.AutoSize = true;
            chkThongBaoLocTrangChu.Font = new Font("Segoe UI", 9.5F);
            chkThongBaoLocTrangChu.Location = new Point(672, 17);
            chkThongBaoLocTrangChu.Margin = new Padding(3, 4, 3, 4);
            chkThongBaoLocTrangChu.Name = "chkThongBaoLocTrangChu";
            chkThongBaoLocTrangChu.Size = new Size(274, 25);
            chkThongBaoLocTrangChu.TabIndex = 4;
            chkThongBaoLocTrangChu.Text = "Chỉ hiện thông báo ghim trang chủ";
            chkThongBaoLocTrangChu.CheckedChanged += chkThongBaoLocTrangChu_CheckedChanged;
            // 
            // btnThongBaoTim
            // 
            btnThongBaoTim.BackColor = Color.FromArgb(37, 99, 235);
            btnThongBaoTim.Cursor = Cursors.Hand;
            btnThongBaoTim.FlatAppearance.BorderSize = 0;
            btnThongBaoTim.FlatStyle = FlatStyle.Flat;
            btnThongBaoTim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThongBaoTim.ForeColor = Color.White;
            btnThongBaoTim.Location = new Point(954, 12);
            btnThongBaoTim.Margin = new Padding(3, 4, 3, 4);
            btnThongBaoTim.Name = "btnThongBaoTim";
            btnThongBaoTim.Size = new Size(109, 39);
            btnThongBaoTim.TabIndex = 5;
            btnThongBaoTim.Text = "Tìm kiếm";
            btnThongBaoTim.UseVisualStyleBackColor = false;
            btnThongBaoTim.Click += btnThongBaoTim_Click;
            // 
            // grpThongBaoInfo
            // 
            grpThongBaoInfo.BackColor = Color.White;
            grpThongBaoInfo.Controls.Add(lblMaThongBao);
            grpThongBaoInfo.Controls.Add(txtMaThongBao);
            grpThongBaoInfo.Controls.Add(lblThongBaoTieuDe);
            grpThongBaoInfo.Controls.Add(txtThongBaoTieuDe);
            grpThongBaoInfo.Controls.Add(lblThongBaoLoai);
            grpThongBaoInfo.Controls.Add(cboThongBaoLoai);
            grpThongBaoInfo.Controls.Add(lblThongBaoNoiDung);
            grpThongBaoInfo.Controls.Add(txtThongBaoNoiDung);
            grpThongBaoInfo.Controls.Add(lblThongBaoHetHan);
            grpThongBaoInfo.Controls.Add(dtpThongBaoHetHan);
            grpThongBaoInfo.Controls.Add(lblThongBaoAdmin);
            grpThongBaoInfo.Controls.Add(cboThongBaoAdmin);
            grpThongBaoInfo.Controls.Add(chkThongBaoTrangChu);
            grpThongBaoInfo.Controls.Add(btnThongBaoThem);
            grpThongBaoInfo.Controls.Add(btnThongBaoSua);
            grpThongBaoInfo.Controls.Add(btnThongBaoXoa);
            grpThongBaoInfo.Controls.Add(btnThongBaoGhim);
            grpThongBaoInfo.Controls.Add(btnThongBaoMoi);
            grpThongBaoInfo.Dock = DockStyle.Top;
            grpThongBaoInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongBaoInfo.ForeColor = Color.FromArgb(30, 41, 59);
            grpThongBaoInfo.Location = new Point(14, 16);
            grpThongBaoInfo.Margin = new Padding(3, 4, 3, 4);
            grpThongBaoInfo.Name = "grpThongBaoInfo";
            grpThongBaoInfo.Padding = new Padding(3, 4, 3, 4);
            grpThongBaoInfo.Size = new Size(1335, 327);
            grpThongBaoInfo.TabIndex = 2;
            grpThongBaoInfo.TabStop = false;
            grpThongBaoInfo.Text = "Thông tin Thông báo hệ thống";
            // 
            // lblMaThongBao
            // 
            lblMaThongBao.AutoSize = true;
            lblMaThongBao.Font = new Font("Segoe UI", 9.5F);
            lblMaThongBao.Location = new Point(21, 45);
            lblMaThongBao.Name = "lblMaThongBao";
            lblMaThongBao.Size = new Size(56, 21);
            lblMaThongBao.TabIndex = 0;
            lblMaThongBao.Text = "Mã TB:";
            // 
            // txtMaThongBao
            // 
            txtMaThongBao.BackColor = Color.FromArgb(241, 245, 249);
            txtMaThongBao.Font = new Font("Segoe UI", 9.5F);
            txtMaThongBao.Location = new Point(114, 40);
            txtMaThongBao.Margin = new Padding(3, 4, 3, 4);
            txtMaThongBao.Name = "txtMaThongBao";
            txtMaThongBao.ReadOnly = true;
            txtMaThongBao.Size = new Size(97, 29);
            txtMaThongBao.TabIndex = 1;
            // 
            // lblThongBaoTieuDe
            // 
            lblThongBaoTieuDe.AutoSize = true;
            lblThongBaoTieuDe.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoTieuDe.Location = new Point(231, 45);
            lblThongBaoTieuDe.Name = "lblThongBaoTieuDe";
            lblThongBaoTieuDe.Size = new Size(84, 21);
            lblThongBaoTieuDe.TabIndex = 2;
            lblThongBaoTieuDe.Text = "Tiêu đề (*):";
            // 
            // txtThongBaoTieuDe
            // 
            txtThongBaoTieuDe.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoTieuDe.Location = new Point(329, 40);
            txtThongBaoTieuDe.Margin = new Padding(3, 4, 3, 4);
            txtThongBaoTieuDe.Name = "txtThongBaoTieuDe";
            txtThongBaoTieuDe.Size = new Size(582, 29);
            txtThongBaoTieuDe.TabIndex = 3;
            // 
            // lblThongBaoLoai
            // 
            lblThongBaoLoai.AutoSize = true;
            lblThongBaoLoai.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoLoai.Location = new Point(933, 45);
            lblThongBaoLoai.Name = "lblThongBaoLoai";
            lblThongBaoLoai.Size = new Size(117, 21);
            lblThongBaoLoai.TabIndex = 4;
            lblThongBaoLoai.Text = "Loại thông báo:";
            // 
            // cboThongBaoLoai
            // 
            cboThongBaoLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoLoai.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoLoai.Items.AddRange(new object[] { "HeThong", "SuKien", "BaoTri", "Khac" });
            cboThongBaoLoai.Location = new Point(1063, 40);
            cboThongBaoLoai.Margin = new Padding(3, 4, 3, 4);
            cboThongBaoLoai.Name = "cboThongBaoLoai";
            cboThongBaoLoai.Size = new Size(245, 29);
            cboThongBaoLoai.TabIndex = 5;
            // 
            // lblThongBaoNoiDung
            // 
            lblThongBaoNoiDung.AutoSize = true;
            lblThongBaoNoiDung.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoNoiDung.Location = new Point(21, 96);
            lblThongBaoNoiDung.Name = "lblThongBaoNoiDung";
            lblThongBaoNoiDung.Size = new Size(99, 21);
            lblThongBaoNoiDung.TabIndex = 6;
            lblThongBaoNoiDung.Text = "Nội dung (*):";
            // 
            // txtThongBaoNoiDung
            // 
            txtThongBaoNoiDung.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoNoiDung.Location = new Point(114, 93);
            txtThongBaoNoiDung.Margin = new Padding(3, 4, 3, 4);
            txtThongBaoNoiDung.Multiline = true;
            txtThongBaoNoiDung.Name = "txtThongBaoNoiDung";
            txtThongBaoNoiDung.ScrollBars = ScrollBars.Vertical;
            txtThongBaoNoiDung.Size = new Size(797, 143);
            txtThongBaoNoiDung.TabIndex = 7;
            // 
            // lblThongBaoHetHan
            // 
            lblThongBaoHetHan.AutoSize = true;
            lblThongBaoHetHan.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoHetHan.Location = new Point(933, 99);
            lblThongBaoHetHan.Name = "lblThongBaoHetHan";
            lblThongBaoHetHan.Size = new Size(106, 21);
            lblThongBaoHetHan.TabIndex = 8;
            lblThongBaoHetHan.Text = "Ngày hết hạn:";
            // 
            // dtpThongBaoHetHan
            // 
            dtpThongBaoHetHan.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpThongBaoHetHan.Font = new Font("Segoe UI", 9.5F);
            dtpThongBaoHetHan.Format = DateTimePickerFormat.Custom;
            dtpThongBaoHetHan.Location = new Point(1063, 93);
            dtpThongBaoHetHan.Margin = new Padding(3, 4, 3, 4);
            dtpThongBaoHetHan.Name = "dtpThongBaoHetHan";
            dtpThongBaoHetHan.ShowCheckBox = true;
            dtpThongBaoHetHan.Size = new Size(245, 29);
            dtpThongBaoHetHan.TabIndex = 9;
            // 
            // lblThongBaoAdmin
            // 
            lblThongBaoAdmin.AutoSize = true;
            lblThongBaoAdmin.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoAdmin.Location = new Point(933, 152);
            lblThongBaoAdmin.Name = "lblThongBaoAdmin";
            lblThongBaoAdmin.Size = new Size(85, 21);
            lblThongBaoAdmin.TabIndex = 10;
            lblThongBaoAdmin.Text = "Admin tạo:";
            // 
            // cboThongBaoAdmin
            // 
            cboThongBaoAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoAdmin.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoAdmin.Location = new Point(1063, 147);
            cboThongBaoAdmin.Margin = new Padding(3, 4, 3, 4);
            cboThongBaoAdmin.Name = "cboThongBaoAdmin";
            cboThongBaoAdmin.Size = new Size(245, 29);
            cboThongBaoAdmin.TabIndex = 11;
            // 
            // chkThongBaoTrangChu
            // 
            chkThongBaoTrangChu.AutoSize = true;
            chkThongBaoTrangChu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkThongBaoTrangChu.ForeColor = Color.FromArgb(37, 99, 235);
            chkThongBaoTrangChu.Location = new Point(933, 203);
            chkThongBaoTrangChu.Margin = new Padding(3, 4, 3, 4);
            chkThongBaoTrangChu.Name = "chkThongBaoTrangChu";
            chkThongBaoTrangChu.Size = new Size(248, 25);
            chkThongBaoTrangChu.TabIndex = 12;
            chkThongBaoTrangChu.Text = "Ghim hiển thị trên trang chủ";
            // 
            // btnThongBaoThem
            // 
            btnThongBaoThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThongBaoThem.Cursor = Cursors.Hand;
            btnThongBaoThem.FlatAppearance.BorderSize = 0;
            btnThongBaoThem.FlatStyle = FlatStyle.Flat;
            btnThongBaoThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoThem.ForeColor = Color.White;
            btnThongBaoThem.Location = new Point(114, 259);
            btnThongBaoThem.Margin = new Padding(3, 4, 3, 4);
            btnThongBaoThem.Name = "btnThongBaoThem";
            btnThongBaoThem.Size = new Size(166, 48);
            btnThongBaoThem.TabIndex = 13;
            btnThongBaoThem.Text = "+ Thêm Thông báo";
            btnThongBaoThem.UseVisualStyleBackColor = false;
            btnThongBaoThem.Click += btnThongBaoThem_Click;
            // 
            // btnThongBaoSua
            // 
            btnThongBaoSua.BackColor = Color.FromArgb(37, 99, 235);
            btnThongBaoSua.Cursor = Cursors.Hand;
            btnThongBaoSua.FlatAppearance.BorderSize = 0;
            btnThongBaoSua.FlatStyle = FlatStyle.Flat;
            btnThongBaoSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoSua.ForeColor = Color.White;
            btnThongBaoSua.Location = new Point(291, 259);
            btnThongBaoSua.Margin = new Padding(3, 4, 3, 4);
            btnThongBaoSua.Name = "btnThongBaoSua";
            btnThongBaoSua.Size = new Size(126, 48);
            btnThongBaoSua.TabIndex = 14;
            btnThongBaoSua.Text = "Cập nhật";
            btnThongBaoSua.UseVisualStyleBackColor = false;
            btnThongBaoSua.Click += btnThongBaoSua_Click;
            // 
            // btnThongBaoXoa
            // 
            btnThongBaoXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnThongBaoXoa.Cursor = Cursors.Hand;
            btnThongBaoXoa.FlatAppearance.BorderSize = 0;
            btnThongBaoXoa.FlatStyle = FlatStyle.Flat;
            btnThongBaoXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoXoa.ForeColor = Color.White;
            btnThongBaoXoa.Location = new Point(429, 259);
            btnThongBaoXoa.Margin = new Padding(3, 4, 3, 4);
            btnThongBaoXoa.Name = "btnThongBaoXoa";
            btnThongBaoXoa.Size = new Size(109, 48);
            btnThongBaoXoa.TabIndex = 15;
            btnThongBaoXoa.Text = "Xóa";
            btnThongBaoXoa.UseVisualStyleBackColor = false;
            btnThongBaoXoa.Click += btnThongBaoXoa_Click;
            // 
            // btnThongBaoGhim
            // 
            btnThongBaoGhim.BackColor = Color.FromArgb(217, 119, 6);
            btnThongBaoGhim.Cursor = Cursors.Hand;
            btnThongBaoGhim.FlatAppearance.BorderSize = 0;
            btnThongBaoGhim.FlatStyle = FlatStyle.Flat;
            btnThongBaoGhim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoGhim.ForeColor = Color.White;
            btnThongBaoGhim.Location = new Point(549, 259);
            btnThongBaoGhim.Margin = new Padding(3, 4, 3, 4);
            btnThongBaoGhim.Name = "btnThongBaoGhim";
            btnThongBaoGhim.Size = new Size(211, 48);
            btnThongBaoGhim.TabIndex = 16;
            btnThongBaoGhim.Text = "Ghim / Bỏ ghim Trang chủ";
            btnThongBaoGhim.UseVisualStyleBackColor = false;
            btnThongBaoGhim.Click += btnThongBaoGhim_Click;
            // 
            // btnThongBaoMoi
            // 
            btnThongBaoMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnThongBaoMoi.Cursor = Cursors.Hand;
            btnThongBaoMoi.FlatAppearance.BorderSize = 0;
            btnThongBaoMoi.FlatStyle = FlatStyle.Flat;
            btnThongBaoMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoMoi.ForeColor = Color.White;
            btnThongBaoMoi.Location = new Point(771, 259);
            btnThongBaoMoi.Margin = new Padding(3, 4, 3, 4);
            btnThongBaoMoi.Name = "btnThongBaoMoi";
            btnThongBaoMoi.Size = new Size(120, 48);
            btnThongBaoMoi.TabIndex = 17;
            btnThongBaoMoi.Text = "Nhập mới";
            btnThongBaoMoi.UseVisualStyleBackColor = false;
            btnThongBaoMoi.Click += btnThongBaoMoi_Click;
            // 
            // frmQuanLyBannerThongBao
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 1000);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1197, 891);
            Name = "frmQuanLyBannerThongBao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Banner và Thông báo - Độc Giả Toàn Trí";
            Load += frmQuanLyBannerThongBao_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tabBanner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBanner).EndInit();
            pnlBannerSearch.ResumeLayout(false);
            pnlBannerSearch.PerformLayout();
            grpBannerInfo.ResumeLayout(false);
            grpBannerInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBannerPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBannerThuTu).EndInit();
            tabThongBao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThongBao).EndInit();
            pnlThongBaoSearch.ResumeLayout(false);
            pnlThongBaoSearch.PerformLayout();
            grpThongBaoInfo.ResumeLayout(false);
            grpThongBaoInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblDbStatus = null!;
        private Button btnKetNoiDB = null!;
        private Button btnLamMoiTatCa = null!;

        private TabControl tabMain = null!;
        private TabPage tabBanner = null!;
        private TabPage tabThongBao = null!;

        private GroupBox grpBannerInfo = null!;
        private Label lblMaBanner = null!;
        private TextBox txtMaBanner = null!;
        private Label lblBannerTieuDe = null!;
        private TextBox txtBannerTieuDe = null!;
        private Label lblBannerHinhAnh = null!;
        private TextBox txtBannerHinhAnh = null!;
        private Button btnChonAnh = null!;
        private PictureBox picBannerPreview = null!;
        private Label lblBannerViTri = null!;
        private ComboBox cboBannerViTri = null!;
        private Label lblBannerThuTu = null!;
        private NumericUpDown numBannerThuTu = null!;
        private Label lblBannerBatDau = null!;
        private DateTimePicker dtpBannerBatDau = null!;
        private Label lblBannerKetThuc = null!;
        private DateTimePicker dtpBannerKetThuc = null!;
        private CheckBox chkBannerTrangThai = null!;
        private Label lblBannerAdmin = null!;
        private ComboBox cboBannerAdmin = null!;
        private Button btnBannerThem = null!;
        private Button btnBannerSua = null!;
        private Button btnBannerXoa = null!;
        private Button btnBannerBatTat = null!;
        private Button btnBannerMoi = null!;

        private Panel pnlBannerSearch = null!;
        private Label lblBannerTim = null!;
        private TextBox txtBannerTim = null!;
        private Label lblBannerLocViTri = null!;
        private ComboBox cboBannerLocViTri = null!;
        private Label lblBannerLocTrangThai = null!;
        private ComboBox cboBannerLocTrangThai = null!;
        private Button btnBannerTim = null!;
        private DataGridView dgvBanner = null!;

        private GroupBox grpThongBaoInfo = null!;
        private Label lblMaThongBao = null!;
        private TextBox txtMaThongBao = null!;
        private Label lblThongBaoTieuDe = null!;
        private TextBox txtThongBaoTieuDe = null!;
        private Label lblThongBaoLoai = null!;
        private ComboBox cboThongBaoLoai = null!;
        private CheckBox chkThongBaoTrangChu = null!;
        private Label lblThongBaoHetHan = null!;
        private DateTimePicker dtpThongBaoHetHan = null!;
        private Label lblThongBaoAdmin = null!;
        private ComboBox cboThongBaoAdmin = null!;
        private Label lblThongBaoNoiDung = null!;
        private TextBox txtThongBaoNoiDung = null!;
        private Button btnThongBaoThem = null!;
        private Button btnThongBaoSua = null!;
        private Button btnThongBaoXoa = null!;
        private Button btnThongBaoGhim = null!;
        private Button btnThongBaoMoi = null!;

        private Panel pnlThongBaoSearch = null!;
        private Label lblThongBaoTim = null!;
        private TextBox txtThongBaoTim = null!;
        private Label lblThongBaoLocLoai = null!;
        private ComboBox cboThongBaoLocLoai = null!;
        private CheckBox chkThongBaoLocTrangChu = null!;
        private Button btnThongBaoTim = null!;
        private DataGridView dgvThongBao = null!;
    }
}
