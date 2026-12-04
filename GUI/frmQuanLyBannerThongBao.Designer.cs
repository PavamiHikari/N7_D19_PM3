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
            tabThongBao = new TabPage();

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
            lblBannerBatDau = new Label();
            dtpBannerBatDau = new DateTimePicker();
            lblBannerKetThuc = new Label();
            dtpBannerKetThuc = new DateTimePicker();
            chkBannerTrangThai = new CheckBox();
            lblBannerAdmin = new Label();
            cboBannerAdmin = new ComboBox();
            btnBannerThem = new Button();
            btnBannerSua = new Button();
            btnBannerXoa = new Button();
            btnBannerBatTat = new Button();
            btnBannerMoi = new Button();

            pnlBannerSearch = new Panel();
            lblBannerTim = new Label();
            txtBannerTim = new TextBox();
            lblBannerLocViTri = new Label();
            cboBannerLocViTri = new ComboBox();
            lblBannerLocTrangThai = new Label();
            cboBannerLocTrangThai = new ComboBox();
            btnBannerTim = new Button();
            dgvBanner = new DataGridView();

            grpThongBaoInfo = new GroupBox();
            lblMaThongBao = new Label();
            txtMaThongBao = new TextBox();
            lblThongBaoTieuDe = new Label();
            txtThongBaoTieuDe = new TextBox();
            lblThongBaoLoai = new Label();
            cboThongBaoLoai = new ComboBox();
            chkThongBaoTrangChu = new CheckBox();
            lblThongBaoHetHan = new Label();
            dtpThongBaoHetHan = new DateTimePicker();
            lblThongBaoAdmin = new Label();
            cboThongBaoAdmin = new ComboBox();
            lblThongBaoNoiDung = new Label();
            txtThongBaoNoiDung = new TextBox();
            btnThongBaoThem = new Button();
            btnThongBaoSua = new Button();
            btnThongBaoXoa = new Button();
            btnThongBaoGhim = new Button();
            btnThongBaoMoi = new Button();

            pnlThongBaoSearch = new Panel();
            lblThongBaoTim = new Label();
            txtThongBaoTim = new TextBox();
            lblThongBaoLocLoai = new Label();
            cboThongBaoLocLoai = new ComboBox();
            chkThongBaoLocTrangChu = new CheckBox();
            btnThongBaoTim = new Button();
            dgvThongBao = new DataGridView();

            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tabBanner.SuspendLayout();
            tabThongBao.SuspendLayout();
            grpBannerInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBannerPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBannerThuTu).BeginInit();
            pnlBannerSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBanner).BeginInit();
            grpThongBaoInfo.SuspendLayout();
            pnlThongBaoSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongBao).BeginInit();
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
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 72);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "QUẢN LÝ BANNER & THÔNG BÁO HỆ THỐNG";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(22, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Đọc Giả Toàn Trí • Quản trị banner quảng cáo, thông báo hệ thống & nội dung trang chủ";

            lblDbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDbStatus.AutoSize = true;
            lblDbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDbStatus.ForeColor = Color.FromArgb(250, 204, 21);
            lblDbStatus.Location = new Point(740, 26);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Text = "● Đang kiểm tra kết nối...";

            btnKetNoiDB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKetNoiDB.BackColor = Color.FromArgb(51, 65, 85);
            btnKetNoiDB.FlatAppearance.BorderSize = 0;
            btnKetNoiDB.FlatStyle = FlatStyle.Flat;
            btnKetNoiDB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKetNoiDB.ForeColor = Color.White;
            btnKetNoiDB.Location = new Point(975, 19);
            btnKetNoiDB.Name = "btnKetNoiDB";
            btnKetNoiDB.Size = new Size(110, 34);
            btnKetNoiDB.Text = "Kết nối CSDL";
            btnKetNoiDB.Cursor = Cursors.Hand;
            btnKetNoiDB.Click += btnKetNoiDB_Click;

            btnLamMoiTatCa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoiTatCa.BackColor = Color.FromArgb(37, 99, 235);
            btnLamMoiTatCa.FlatAppearance.BorderSize = 0;
            btnLamMoiTatCa.FlatStyle = FlatStyle.Flat;
            btnLamMoiTatCa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoiTatCa.ForeColor = Color.White;
            btnLamMoiTatCa.Location = new Point(1095, 19);
            btnLamMoiTatCa.Name = "btnLamMoiTatCa";
            btnLamMoiTatCa.Size = new Size(90, 34);
            btnLamMoiTatCa.Text = "Làm mới";
            btnLamMoiTatCa.Cursor = Cursors.Hand;
            btnLamMoiTatCa.Click += btnLamMoiTatCa_Click;

            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabBanner);
            tabMain.Controls.Add(tabThongBao);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Location = new Point(0, 72);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(14, 6);
            tabMain.Size = new Size(1200, 678);

            // 
            // tabBanner
            // 
            tabBanner.BackColor = Color.FromArgb(248, 250, 252);
            tabBanner.Controls.Add(dgvBanner);
            tabBanner.Controls.Add(pnlBannerSearch);
            tabBanner.Controls.Add(grpBannerInfo);
            tabBanner.Name = "tabBanner";
            tabBanner.Padding = new Padding(12);
            tabBanner.Text = "Quản lý Banner quảng cáo";

            // 
            // grpBannerInfo
            // 
            grpBannerInfo.BackColor = Color.White;
            grpBannerInfo.Dock = DockStyle.Top;
            grpBannerInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBannerInfo.ForeColor = Color.FromArgb(30, 41, 59);
            grpBannerInfo.Location = new Point(12, 12);
            grpBannerInfo.Name = "grpBannerInfo";
            grpBannerInfo.Size = new Size(1168, 245);
            grpBannerInfo.TabStop = false;
            grpBannerInfo.Text = "Thông tin Banner quảng cáo";

            lblMaBanner.AutoSize = true;
            lblMaBanner.Font = new Font("Segoe UI", 9.5F);
            lblMaBanner.Location = new Point(18, 34);
            lblMaBanner.Name = "lblMaBanner";
            lblMaBanner.Text = "Mã Banner:";

            txtMaBanner.BackColor = Color.FromArgb(241, 245, 249);
            txtMaBanner.Font = new Font("Segoe UI", 9.5F);
            txtMaBanner.Location = new Point(118, 30);
            txtMaBanner.Name = "txtMaBanner";
            txtMaBanner.ReadOnly = true;
            txtMaBanner.Size = new Size(100, 27);

            lblBannerTieuDe.AutoSize = true;
            lblBannerTieuDe.Font = new Font("Segoe UI", 9.5F);
            lblBannerTieuDe.Location = new Point(236, 34);
            lblBannerTieuDe.Name = "lblBannerTieuDe";
            lblBannerTieuDe.Text = "Tiêu đề (*):";

            txtBannerTieuDe.Font = new Font("Segoe UI", 9.5F);
            txtBannerTieuDe.Location = new Point(320, 30);
            txtBannerTieuDe.Name = "txtBannerTieuDe";
            txtBannerTieuDe.Size = new Size(495, 27);

            lblBannerHinhAnh.AutoSize = true;
            lblBannerHinhAnh.Font = new Font("Segoe UI", 9.5F);
            lblBannerHinhAnh.Location = new Point(18, 74);
            lblBannerHinhAnh.Name = "lblBannerHinhAnh";
            lblBannerHinhAnh.Text = "Hình ảnh (*):";

            txtBannerHinhAnh.Font = new Font("Segoe UI", 9.5F);
            txtBannerHinhAnh.Location = new Point(118, 70);
            txtBannerHinhAnh.Name = "txtBannerHinhAnh";
            txtBannerHinhAnh.Size = new Size(605, 27);
            txtBannerHinhAnh.TextChanged += txtBannerHinhAnh_TextChanged;

            btnChonAnh.BackColor = Color.FromArgb(71, 85, 105);
            btnChonAnh.FlatAppearance.BorderSize = 0;
            btnChonAnh.FlatStyle = FlatStyle.Flat;
            btnChonAnh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh.ForeColor = Color.White;
            btnChonAnh.Location = new Point(730, 69);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(85, 29);
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.Cursor = Cursors.Hand;
            btnChonAnh.Click += btnChonAnh_Click;

            lblBannerViTri.AutoSize = true;
            lblBannerViTri.Font = new Font("Segoe UI", 9.5F);
            lblBannerViTri.Location = new Point(18, 114);
            lblBannerViTri.Name = "lblBannerViTri";
            lblBannerViTri.Text = "Vị trí hiển thị:";

            cboBannerViTri.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerViTri.Font = new Font("Segoe UI", 9.5F);
            cboBannerViTri.Items.AddRange(new object[] { "TrangChu", "BannerChinh", "Sidebar", "ChanTrang" });
            cboBannerViTri.Location = new Point(118, 110);
            cboBannerViTri.Name = "cboBannerViTri";
            cboBannerViTri.Size = new Size(175, 27);

            lblBannerThuTu.AutoSize = true;
            lblBannerThuTu.Font = new Font("Segoe UI", 9.5F);
            lblBannerThuTu.Location = new Point(312, 114);
            lblBannerThuTu.Name = "lblBannerThuTu";
            lblBannerThuTu.Text = "Thứ tự:";

            numBannerThuTu.Font = new Font("Segoe UI", 9.5F);
            numBannerThuTu.Location = new Point(375, 110);
            numBannerThuTu.Maximum = 999;
            numBannerThuTu.Minimum = 0;
            numBannerThuTu.Name = "numBannerThuTu";
            numBannerThuTu.Size = new Size(80, 27);

            lblBannerAdmin.AutoSize = true;
            lblBannerAdmin.Font = new Font("Segoe UI", 9.5F);
            lblBannerAdmin.Location = new Point(475, 114);
            lblBannerAdmin.Name = "lblBannerAdmin";
            lblBannerAdmin.Text = "Admin tạo:";

            cboBannerAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerAdmin.Font = new Font("Segoe UI", 9.5F);
            cboBannerAdmin.Location = new Point(555, 110);
            cboBannerAdmin.Name = "cboBannerAdmin";
            cboBannerAdmin.Size = new Size(260, 27);

            lblBannerBatDau.AutoSize = true;
            lblBannerBatDau.Font = new Font("Segoe UI", 9.5F);
            lblBannerBatDau.Location = new Point(18, 154);
            lblBannerBatDau.Name = "lblBannerBatDau";
            lblBannerBatDau.Text = "Ngày bắt đầu:";

            dtpBannerBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpBannerBatDau.Font = new Font("Segoe UI", 9.5F);
            dtpBannerBatDau.Format = DateTimePickerFormat.Custom;
            dtpBannerBatDau.Location = new Point(118, 150);
            dtpBannerBatDau.Name = "dtpBannerBatDau";
            dtpBannerBatDau.ShowCheckBox = true;
            dtpBannerBatDau.Size = new Size(195, 27);

            lblBannerKetThuc.AutoSize = true;
            lblBannerKetThuc.Font = new Font("Segoe UI", 9.5F);
            lblBannerKetThuc.Location = new Point(330, 154);
            lblBannerKetThuc.Name = "lblBannerKetThuc";
            lblBannerKetThuc.Text = "Ngày kết thúc:";

            dtpBannerKetThuc.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpBannerKetThuc.Font = new Font("Segoe UI", 9.5F);
            dtpBannerKetThuc.Format = DateTimePickerFormat.Custom;
            dtpBannerKetThuc.Location = new Point(435, 150);
            dtpBannerKetThuc.Name = "dtpBannerKetThuc";
            dtpBannerKetThuc.ShowCheckBox = true;
            dtpBannerKetThuc.Size = new Size(195, 27);

            chkBannerTrangThai.AutoSize = true;
            chkBannerTrangThai.Checked = true;
            chkBannerTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkBannerTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
            chkBannerTrangThai.Location = new Point(650, 153);
            chkBannerTrangThai.Name = "chkBannerTrangThai";
            chkBannerTrangThai.Text = "Hiển thị trên website";

            picBannerPreview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            picBannerPreview.BackColor = Color.FromArgb(241, 245, 249);
            picBannerPreview.BorderStyle = BorderStyle.FixedSingle;
            picBannerPreview.Location = new Point(835, 28);
            picBannerPreview.Name = "picBannerPreview";
            picBannerPreview.Size = new Size(315, 198);
            picBannerPreview.SizeMode = PictureBoxSizeMode.Zoom;

            btnBannerThem.BackColor = Color.FromArgb(22, 163, 74);
            btnBannerThem.FlatAppearance.BorderSize = 0;
            btnBannerThem.FlatStyle = FlatStyle.Flat;
            btnBannerThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerThem.ForeColor = Color.White;
            btnBannerThem.Location = new Point(18, 194);
            btnBannerThem.Name = "btnBannerThem";
            btnBannerThem.Size = new Size(125, 36);
            btnBannerThem.Text = "+ Thêm Banner";
            btnBannerThem.Cursor = Cursors.Hand;
            btnBannerThem.Click += btnBannerThem_Click;

            btnBannerSua.BackColor = Color.FromArgb(37, 99, 235);
            btnBannerSua.FlatAppearance.BorderSize = 0;
            btnBannerSua.FlatStyle = FlatStyle.Flat;
            btnBannerSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerSua.ForeColor = Color.White;
            btnBannerSua.Location = new Point(153, 194);
            btnBannerSua.Name = "btnBannerSua";
            btnBannerSua.Size = new Size(110, 36);
            btnBannerSua.Text = "Cập nhật";
            btnBannerSua.Cursor = Cursors.Hand;
            btnBannerSua.Click += btnBannerSua_Click;

            btnBannerXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnBannerXoa.FlatAppearance.BorderSize = 0;
            btnBannerXoa.FlatStyle = FlatStyle.Flat;
            btnBannerXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerXoa.ForeColor = Color.White;
            btnBannerXoa.Location = new Point(273, 194);
            btnBannerXoa.Name = "btnBannerXoa";
            btnBannerXoa.Size = new Size(95, 36);
            btnBannerXoa.Text = "Xóa";
            btnBannerXoa.Cursor = Cursors.Hand;
            btnBannerXoa.Click += btnBannerXoa_Click;

            btnBannerBatTat.BackColor = Color.FromArgb(217, 119, 6);
            btnBannerBatTat.FlatAppearance.BorderSize = 0;
            btnBannerBatTat.FlatStyle = FlatStyle.Flat;
            btnBannerBatTat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerBatTat.ForeColor = Color.White;
            btnBannerBatTat.Location = new Point(378, 194);
            btnBannerBatTat.Name = "btnBannerBatTat";
            btnBannerBatTat.Size = new Size(140, 36);
            btnBannerBatTat.Text = "Ẩn / Hiện nhanh";
            btnBannerBatTat.Cursor = Cursors.Hand;
            btnBannerBatTat.Click += btnBannerBatTat_Click;

            btnBannerMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnBannerMoi.FlatAppearance.BorderSize = 0;
            btnBannerMoi.FlatStyle = FlatStyle.Flat;
            btnBannerMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerMoi.ForeColor = Color.White;
            btnBannerMoi.Location = new Point(528, 194);
            btnBannerMoi.Name = "btnBannerMoi";
            btnBannerMoi.Size = new Size(105, 36);
            btnBannerMoi.Text = "Nhập mới";
            btnBannerMoi.Cursor = Cursors.Hand;
            btnBannerMoi.Click += btnBannerMoi_Click;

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

            // 
            // pnlBannerSearch
            // 
            pnlBannerSearch.BackColor = Color.FromArgb(241, 245, 249);
            pnlBannerSearch.Dock = DockStyle.Top;
            pnlBannerSearch.Location = new Point(12, 257);
            pnlBannerSearch.Name = "pnlBannerSearch";
            pnlBannerSearch.Size = new Size(1168, 48);

            lblBannerTim.AutoSize = true;
            lblBannerTim.Font = new Font("Segoe UI", 9.5F);
            lblBannerTim.Location = new Point(10, 14);
            lblBannerTim.Name = "lblBannerTim";
            lblBannerTim.Text = "Tìm tiêu đề:";

            txtBannerTim.Font = new Font("Segoe UI", 9.5F);
            txtBannerTim.Location = new Point(98, 10);
            txtBannerTim.Name = "txtBannerTim";
            txtBannerTim.Size = new Size(250, 27);
            txtBannerTim.TextChanged += txtBannerTim_TextChanged;

            lblBannerLocViTri.AutoSize = true;
            lblBannerLocViTri.Font = new Font("Segoe UI", 9.5F);
            lblBannerLocViTri.Location = new Point(365, 14);
            lblBannerLocViTri.Name = "lblBannerLocViTri";
            lblBannerLocViTri.Text = "Vị trí:";

            cboBannerLocViTri.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerLocViTri.Font = new Font("Segoe UI", 9.5F);
            cboBannerLocViTri.Items.AddRange(new object[] { "Tất cả", "TrangChu", "BannerChinh", "Sidebar", "ChanTrang" });
            cboBannerLocViTri.Location = new Point(415, 10);
            cboBannerLocViTri.Name = "cboBannerLocViTri";
            cboBannerLocViTri.Size = new Size(145, 27);
            cboBannerLocViTri.SelectedIndexChanged += cboBannerLocViTri_SelectedIndexChanged;

            lblBannerLocTrangThai.AutoSize = true;
            lblBannerLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            lblBannerLocTrangThai.Location = new Point(575, 14);
            lblBannerLocTrangThai.Name = "lblBannerLocTrangThai";
            lblBannerLocTrangThai.Text = "Trạng thái:";

            cboBannerLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboBannerLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Hiển thị", "Đang ẩn" });
            cboBannerLocTrangThai.Location = new Point(655, 10);
            cboBannerLocTrangThai.Name = "cboBannerLocTrangThai";
            cboBannerLocTrangThai.Size = new Size(135, 27);
            cboBannerLocTrangThai.SelectedIndexChanged += cboBannerLocTrangThai_SelectedIndexChanged;

            btnBannerTim.BackColor = Color.FromArgb(37, 99, 235);
            btnBannerTim.FlatAppearance.BorderSize = 0;
            btnBannerTim.FlatStyle = FlatStyle.Flat;
            btnBannerTim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBannerTim.ForeColor = Color.White;
            btnBannerTim.Location = new Point(805, 9);
            btnBannerTim.Name = "btnBannerTim";
            btnBannerTim.Size = new Size(95, 29);
            btnBannerTim.Text = "Tìm kiếm";
            btnBannerTim.Cursor = Cursors.Hand;
            btnBannerTim.Click += btnBannerTim_Click;

            pnlBannerSearch.Controls.Add(lblBannerTim);
            pnlBannerSearch.Controls.Add(txtBannerTim);
            pnlBannerSearch.Controls.Add(lblBannerLocViTri);
            pnlBannerSearch.Controls.Add(cboBannerLocViTri);
            pnlBannerSearch.Controls.Add(lblBannerLocTrangThai);
            pnlBannerSearch.Controls.Add(cboBannerLocTrangThai);
            pnlBannerSearch.Controls.Add(btnBannerTim);

            // 
            // dgvBanner
            // 
            dgvBanner.AllowUserToAddRows = false;
            dgvBanner.AllowUserToDeleteRows = false;
            dgvBanner.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBanner.BackgroundColor = Color.White;
            dgvBanner.BorderStyle = BorderStyle.FixedSingle;
            dgvBanner.ColumnHeadersHeight = 36;
            dgvBanner.Dock = DockStyle.Fill;
            dgvBanner.MultiSelect = false;
            dgvBanner.Name = "dgvBanner";
            dgvBanner.ReadOnly = true;
            dgvBanner.RowHeadersVisible = false;
            dgvBanner.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBanner.SelectionChanged += dgvBanner_SelectionChanged;

            // 
            // tabThongBao
            // 
            tabThongBao.BackColor = Color.FromArgb(248, 250, 252);
            tabThongBao.Controls.Add(dgvThongBao);
            tabThongBao.Controls.Add(pnlThongBaoSearch);
            tabThongBao.Controls.Add(grpThongBaoInfo);
            tabThongBao.Name = "tabThongBao";
            tabThongBao.Padding = new Padding(12);
            tabThongBao.Text = "Quản lý Thông báo & Trang chủ";

            // 
            // grpThongBaoInfo
            // 
            grpThongBaoInfo.BackColor = Color.White;
            grpThongBaoInfo.Dock = DockStyle.Top;
            grpThongBaoInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongBaoInfo.ForeColor = Color.FromArgb(30, 41, 59);
            grpThongBaoInfo.Location = new Point(12, 12);
            grpThongBaoInfo.Name = "grpThongBaoInfo";
            grpThongBaoInfo.Size = new Size(1168, 245);
            grpThongBaoInfo.TabStop = false;
            grpThongBaoInfo.Text = "Thông tin Thông báo hệ thống";

            lblMaThongBao.AutoSize = true;
            lblMaThongBao.Font = new Font("Segoe UI", 9.5F);
            lblMaThongBao.Location = new Point(18, 34);
            lblMaThongBao.Name = "lblMaThongBao";
            lblMaThongBao.Text = "Mã TB:";

            txtMaThongBao.BackColor = Color.FromArgb(241, 245, 249);
            txtMaThongBao.Font = new Font("Segoe UI", 9.5F);
            txtMaThongBao.Location = new Point(100, 30);
            txtMaThongBao.Name = "txtMaThongBao";
            txtMaThongBao.ReadOnly = true;
            txtMaThongBao.Size = new Size(85, 27);

            lblThongBaoTieuDe.AutoSize = true;
            lblThongBaoTieuDe.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoTieuDe.Location = new Point(202, 34);
            lblThongBaoTieuDe.Name = "lblThongBaoTieuDe";
            lblThongBaoTieuDe.Text = "Tiêu đề (*):";

            txtThongBaoTieuDe.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoTieuDe.Location = new Point(288, 30);
            txtThongBaoTieuDe.Name = "txtThongBaoTieuDe";
            txtThongBaoTieuDe.Size = new Size(510, 27);

            lblThongBaoLoai.AutoSize = true;
            lblThongBaoLoai.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoLoai.Location = new Point(816, 34);
            lblThongBaoLoai.Name = "lblThongBaoLoai";
            lblThongBaoLoai.Text = "Loại thông báo:";

            cboThongBaoLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoLoai.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoLoai.Items.AddRange(new object[] { "HeThong", "SuKien", "BaoTri", "Khac" });
            cboThongBaoLoai.Location = new Point(930, 30);
            cboThongBaoLoai.Name = "cboThongBaoLoai";
            cboThongBaoLoai.Size = new Size(215, 27);

            lblThongBaoNoiDung.AutoSize = true;
            lblThongBaoNoiDung.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoNoiDung.Location = new Point(18, 72);
            lblThongBaoNoiDung.Name = "lblThongBaoNoiDung";
            lblThongBaoNoiDung.Text = "Nội dung (*):";

            txtThongBaoNoiDung.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoNoiDung.Location = new Point(100, 70);
            txtThongBaoNoiDung.Multiline = true;
            txtThongBaoNoiDung.Name = "txtThongBaoNoiDung";
            txtThongBaoNoiDung.ScrollBars = ScrollBars.Vertical;
            txtThongBaoNoiDung.Size = new Size(698, 108);

            lblThongBaoHetHan.AutoSize = true;
            lblThongBaoHetHan.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoHetHan.Location = new Point(816, 74);
            lblThongBaoHetHan.Name = "lblThongBaoHetHan";
            lblThongBaoHetHan.Text = "Ngày hết hạn:";

            dtpThongBaoHetHan.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpThongBaoHetHan.Font = new Font("Segoe UI", 9.5F);
            dtpThongBaoHetHan.Format = DateTimePickerFormat.Custom;
            dtpThongBaoHetHan.Location = new Point(930, 70);
            dtpThongBaoHetHan.Name = "dtpThongBaoHetHan";
            dtpThongBaoHetHan.ShowCheckBox = true;
            dtpThongBaoHetHan.Size = new Size(215, 27);

            lblThongBaoAdmin.AutoSize = true;
            lblThongBaoAdmin.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoAdmin.Location = new Point(816, 114);
            lblThongBaoAdmin.Name = "lblThongBaoAdmin";
            lblThongBaoAdmin.Text = "Admin tạo:";

            cboThongBaoAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoAdmin.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoAdmin.Location = new Point(930, 110);
            cboThongBaoAdmin.Name = "cboThongBaoAdmin";
            cboThongBaoAdmin.Size = new Size(215, 27);

            chkThongBaoTrangChu.AutoSize = true;
            chkThongBaoTrangChu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkThongBaoTrangChu.ForeColor = Color.FromArgb(37, 99, 235);
            chkThongBaoTrangChu.Location = new Point(816, 152);
            chkThongBaoTrangChu.Name = "chkThongBaoTrangChu";
            chkThongBaoTrangChu.Text = "Ghim hiển thị trên trang chủ";

            btnThongBaoThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThongBaoThem.FlatAppearance.BorderSize = 0;
            btnThongBaoThem.FlatStyle = FlatStyle.Flat;
            btnThongBaoThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoThem.ForeColor = Color.White;
            btnThongBaoThem.Location = new Point(100, 194);
            btnThongBaoThem.Name = "btnThongBaoThem";
            btnThongBaoThem.Size = new Size(145, 36);
            btnThongBaoThem.Text = "+ Thêm Thông báo";
            btnThongBaoThem.Cursor = Cursors.Hand;
            btnThongBaoThem.Click += btnThongBaoThem_Click;

            btnThongBaoSua.BackColor = Color.FromArgb(37, 99, 235);
            btnThongBaoSua.FlatAppearance.BorderSize = 0;
            btnThongBaoSua.FlatStyle = FlatStyle.Flat;
            btnThongBaoSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoSua.ForeColor = Color.White;
            btnThongBaoSua.Location = new Point(255, 194);
            btnThongBaoSua.Name = "btnThongBaoSua";
            btnThongBaoSua.Size = new Size(110, 36);
            btnThongBaoSua.Text = "Cập nhật";
            btnThongBaoSua.Cursor = Cursors.Hand;
            btnThongBaoSua.Click += btnThongBaoSua_Click;

            btnThongBaoXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnThongBaoXoa.FlatAppearance.BorderSize = 0;
            btnThongBaoXoa.FlatStyle = FlatStyle.Flat;
            btnThongBaoXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoXoa.ForeColor = Color.White;
            btnThongBaoXoa.Location = new Point(375, 194);
            btnThongBaoXoa.Name = "btnThongBaoXoa";
            btnThongBaoXoa.Size = new Size(95, 36);
            btnThongBaoXoa.Text = "Xóa";
            btnThongBaoXoa.Cursor = Cursors.Hand;
            btnThongBaoXoa.Click += btnThongBaoXoa_Click;

            btnThongBaoGhim.BackColor = Color.FromArgb(217, 119, 6);
            btnThongBaoGhim.FlatAppearance.BorderSize = 0;
            btnThongBaoGhim.FlatStyle = FlatStyle.Flat;
            btnThongBaoGhim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoGhim.ForeColor = Color.White;
            btnThongBaoGhim.Location = new Point(480, 194);
            btnThongBaoGhim.Name = "btnThongBaoGhim";
            btnThongBaoGhim.Size = new Size(185, 36);
            btnThongBaoGhim.Text = "Ghim / Bỏ ghim Trang chủ";
            btnThongBaoGhim.Cursor = Cursors.Hand;
            btnThongBaoGhim.Click += btnThongBaoGhim_Click;

            btnThongBaoMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnThongBaoMoi.FlatAppearance.BorderSize = 0;
            btnThongBaoMoi.FlatStyle = FlatStyle.Flat;
            btnThongBaoMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoMoi.ForeColor = Color.White;
            btnThongBaoMoi.Location = new Point(675, 194);
            btnThongBaoMoi.Name = "btnThongBaoMoi";
            btnThongBaoMoi.Size = new Size(105, 36);
            btnThongBaoMoi.Text = "Nhập mới";
            btnThongBaoMoi.Cursor = Cursors.Hand;
            btnThongBaoMoi.Click += btnThongBaoMoi_Click;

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

            // 
            // pnlThongBaoSearch
            // 
            pnlThongBaoSearch.BackColor = Color.FromArgb(241, 245, 249);
            pnlThongBaoSearch.Dock = DockStyle.Top;
            pnlThongBaoSearch.Location = new Point(12, 257);
            pnlThongBaoSearch.Name = "pnlThongBaoSearch";
            pnlThongBaoSearch.Size = new Size(1168, 48);

            lblThongBaoTim.AutoSize = true;
            lblThongBaoTim.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoTim.Location = new Point(10, 14);
            lblThongBaoTim.Name = "lblThongBaoTim";
            lblThongBaoTim.Text = "Tìm kiếm:";

            txtThongBaoTim.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoTim.Location = new Point(85, 10);
            txtThongBaoTim.Name = "txtThongBaoTim";
            txtThongBaoTim.Size = new Size(270, 27);
            txtThongBaoTim.TextChanged += txtThongBaoTim_TextChanged;

            lblThongBaoLocLoai.AutoSize = true;
            lblThongBaoLocLoai.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoLocLoai.Location = new Point(375, 14);
            lblThongBaoLocLoai.Name = "lblThongBaoLocLoai";
            lblThongBaoLocLoai.Text = "Loại:";

            cboThongBaoLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoLocLoai.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoLocLoai.Items.AddRange(new object[] { "Tất cả", "HeThong", "SuKien", "BaoTri", "Khac" });
            cboThongBaoLocLoai.Location = new Point(418, 10);
            cboThongBaoLocLoai.Name = "cboThongBaoLocLoai";
            cboThongBaoLocLoai.Size = new Size(150, 27);
            cboThongBaoLocLoai.SelectedIndexChanged += cboThongBaoLocLoai_SelectedIndexChanged;

            chkThongBaoLocTrangChu.AutoSize = true;
            chkThongBaoLocTrangChu.Font = new Font("Segoe UI", 9.5F);
            chkThongBaoLocTrangChu.Location = new Point(588, 13);
            chkThongBaoLocTrangChu.Name = "chkThongBaoLocTrangChu";
            chkThongBaoLocTrangChu.Text = "Chỉ hiện thông báo ghim trang chủ";
            chkThongBaoLocTrangChu.CheckedChanged += chkThongBaoLocTrangChu_CheckedChanged;

            btnThongBaoTim.BackColor = Color.FromArgb(37, 99, 235);
            btnThongBaoTim.FlatAppearance.BorderSize = 0;
            btnThongBaoTim.FlatStyle = FlatStyle.Flat;
            btnThongBaoTim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThongBaoTim.ForeColor = Color.White;
            btnThongBaoTim.Location = new Point(835, 9);
            btnThongBaoTim.Name = "btnThongBaoTim";
            btnThongBaoTim.Size = new Size(95, 29);
            btnThongBaoTim.Text = "Tìm kiếm";
            btnThongBaoTim.Cursor = Cursors.Hand;
            btnThongBaoTim.Click += btnThongBaoTim_Click;

            pnlThongBaoSearch.Controls.Add(lblThongBaoTim);
            pnlThongBaoSearch.Controls.Add(txtThongBaoTim);
            pnlThongBaoSearch.Controls.Add(lblThongBaoLocLoai);
            pnlThongBaoSearch.Controls.Add(cboThongBaoLocLoai);
            pnlThongBaoSearch.Controls.Add(chkThongBaoLocTrangChu);
            pnlThongBaoSearch.Controls.Add(btnThongBaoTim);

            // 
            // dgvThongBao
            // 
            dgvThongBao.AllowUserToAddRows = false;
            dgvThongBao.AllowUserToDeleteRows = false;
            dgvThongBao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongBao.BackgroundColor = Color.White;
            dgvThongBao.BorderStyle = BorderStyle.FixedSingle;
            dgvThongBao.ColumnHeadersHeight = 36;
            dgvThongBao.Dock = DockStyle.Fill;
            dgvThongBao.MultiSelect = false;
            dgvThongBao.Name = "dgvThongBao";
            dgvThongBao.ReadOnly = true;
            dgvThongBao.RowHeadersVisible = false;
            dgvThongBao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThongBao.SelectionChanged += dgvThongBao_SelectionChanged;

            // 
            // frmQuanLyBannerThongBao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1050, 680);
            Name = "frmQuanLyBannerThongBao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Banner và Thông báo - Đọc Giả Toàn Trí";
            Load += frmQuanLyBannerThongBao_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tabBanner.ResumeLayout(false);
            tabThongBao.ResumeLayout(false);
            grpBannerInfo.ResumeLayout(false);
            grpBannerInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBannerPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBannerThuTu).EndInit();
            pnlBannerSearch.ResumeLayout(false);
            pnlBannerSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBanner).EndInit();
            grpThongBaoInfo.ResumeLayout(false);
            grpThongBaoInfo.PerformLayout();
            pnlThongBaoSearch.ResumeLayout(false);
            pnlThongBaoSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongBao).EndInit();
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
