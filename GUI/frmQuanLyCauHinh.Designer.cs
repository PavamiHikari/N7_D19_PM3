namespace N7_D19_PM3.GUI
{
    partial class frmQuanLyCauHinh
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
            btnKhoiTaoMacDinh = new Button();
            tabMain = new TabControl();
            tabThietLapNhanh = new TabPage();
            tlpQuick = new TableLayoutPanel();
            grpWeb = new GroupBox();
            lblTenWebsite = new Label();
            txtTenWebsite = new TextBox();
            lblMoTaWebsite = new Label();
            txtMoTaWebsite = new TextBox();
            lblEmailLienHe = new Label();
            txtEmailLienHe = new TextBox();
            lblSoTruyenTrang = new Label();
            numSoTruyenTrang = new NumericUpDown();
            grpGioiHan = new GroupBox();
            lblGioiHanChuong = new Label();
            numGioiHanChuong = new NumericUpDown();
            lblDoDaiToiThieu = new Label();
            numDoDaiToiThieu = new NumericUpDown();
            lblKichThuocAnh = new Label();
            numKichThuocAnh = new NumericUpDown();
            grpQuyDinh = new GroupBox();
            chkKiemDuyetTruoc = new CheckBox();
            lblTuKhoaCam = new Label();
            txtTuKhoaCam = new TextBox();
            lblNoiDungQuyDinh = new Label();
            txtNoiDungQuyDinh = new TextBox();
            grpTrangThai = new GroupBox();
            lblTrangThaiHT = new Label();
            cboTrangThaiHT = new ComboBox();
            chkChoPhepDangKy = new CheckBox();
            chkChoPhepBinhLuan = new CheckBox();
            lblThongBaoBaoTri = new Label();
            txtThongBaoBaoTri = new TextBox();
            pnlQuickFooter = new Panel();
            lblAdminNhanh = new Label();
            cboAdminNhanh = new ComboBox();
            btnLuuNhanh = new Button();
            tabChiTiet = new TabPage();
            dgvCauHinh = new DataGridView();
            pnlSearch = new Panel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocNhom = new Label();
            cboLocNhom = new ComboBox();
            btnLamMoi = new Button();
            grpCauHinhDetail = new GroupBox();
            lblMaCauHinh = new Label();
            txtMaCauHinh = new TextBox();
            lblTenCauHinh = new Label();
            txtTenCauHinh = new TextBox();
            lblNhomCauHinh = new Label();
            cboNhomCauHinh = new ComboBox();
            lblAdminChiTiet = new Label();
            cboAdminChiTiet = new ComboBox();
            lblThietLap = new Label();
            txtThietLap = new TextBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnMoi = new Button();
            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tabThietLapNhanh.SuspendLayout();
            tlpQuick.SuspendLayout();
            grpWeb.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoTruyenTrang).BeginInit();
            grpGioiHan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGioiHanChuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDoDaiToiThieu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numKichThuocAnh).BeginInit();
            grpQuyDinh.SuspendLayout();
            grpTrangThai.SuspendLayout();
            pnlQuickFooter.SuspendLayout();
            tabChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCauHinh).BeginInit();
            pnlSearch.SuspendLayout();
            grpCauHinhDetail.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblDbStatus);
            pnlHeader.Controls.Add(btnKetNoiDB);
            pnlHeader.Controls.Add(btnKhoiTaoMacDinh);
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
            lblTitle.Size = new Size(375, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ CẤU HÌNH HỆ THỐNG";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(25, 56);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(663, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Đọc Giả Toàn Trí • Cấu hình website, thông tin hệ thống, giới hạn đăng chương, quy định & trạng thái";
            // 
            // lblDbStatus
            // 
            lblDbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDbStatus.AutoSize = true;
            lblDbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDbStatus.ForeColor = Color.FromArgb(250, 204, 21);
            lblDbStatus.Location = new Point(760, 35);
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
            btnKetNoiDB.Location = new Point(1051, 25);
            btnKetNoiDB.Margin = new Padding(3, 4, 3, 4);
            btnKetNoiDB.Name = "btnKetNoiDB";
            btnKetNoiDB.Size = new Size(126, 45);
            btnKetNoiDB.TabIndex = 3;
            btnKetNoiDB.Text = "Kết nối CSDL";
            btnKetNoiDB.UseVisualStyleBackColor = false;
            btnKetNoiDB.Click += btnKetNoiDB_Click;
            // 
            // btnKhoiTaoMacDinh
            // 
            btnKhoiTaoMacDinh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKhoiTaoMacDinh.BackColor = Color.FromArgb(217, 119, 6);
            btnKhoiTaoMacDinh.Cursor = Cursors.Hand;
            btnKhoiTaoMacDinh.FlatAppearance.BorderSize = 0;
            btnKhoiTaoMacDinh.FlatStyle = FlatStyle.Flat;
            btnKhoiTaoMacDinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKhoiTaoMacDinh.ForeColor = Color.White;
            btnKhoiTaoMacDinh.Location = new Point(1189, 25);
            btnKhoiTaoMacDinh.Margin = new Padding(3, 4, 3, 4);
            btnKhoiTaoMacDinh.Name = "btnKhoiTaoMacDinh";
            btnKhoiTaoMacDinh.Size = new Size(162, 45);
            btnKhoiTaoMacDinh.TabIndex = 4;
            btnKhoiTaoMacDinh.Text = "Khôi phục mặc định";
            btnKhoiTaoMacDinh.UseVisualStyleBackColor = false;
            btnKhoiTaoMacDinh.Click += btnKhoiTaoMacDinh_Click;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabThietLapNhanh);
            tabMain.Controls.Add(tabChiTiet);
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
            // tabThietLapNhanh
            // 
            tabThietLapNhanh.BackColor = Color.FromArgb(248, 250, 252);
            tabThietLapNhanh.Controls.Add(tlpQuick);
            tabThietLapNhanh.Controls.Add(pnlQuickFooter);
            tabThietLapNhanh.Location = new Point(4, 38);
            tabThietLapNhanh.Margin = new Padding(3, 4, 3, 4);
            tabThietLapNhanh.Name = "tabThietLapNhanh";
            tabThietLapNhanh.Padding = new Padding(14, 16, 14, 16);
            tabThietLapNhanh.Size = new Size(1363, 862);
            tabThietLapNhanh.TabIndex = 0;
            tabThietLapNhanh.Text = "Thiết lập nhanh hệ thống";
            // 
            // tlpQuick
            // 
            tlpQuick.ColumnCount = 2;
            tlpQuick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpQuick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpQuick.Controls.Add(grpWeb, 0, 0);
            tlpQuick.Controls.Add(grpGioiHan, 1, 0);
            tlpQuick.Controls.Add(grpQuyDinh, 0, 1);
            tlpQuick.Controls.Add(grpTrangThai, 1, 1);
            tlpQuick.Dock = DockStyle.Fill;
            tlpQuick.Location = new Point(14, 16);
            tlpQuick.Margin = new Padding(3, 4, 3, 4);
            tlpQuick.Name = "tlpQuick";
            tlpQuick.RowCount = 2;
            tlpQuick.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tlpQuick.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
            tlpQuick.Size = new Size(1335, 755);
            tlpQuick.TabIndex = 0;
            // 
            // grpWeb
            // 
            grpWeb.BackColor = Color.White;
            grpWeb.Controls.Add(lblTenWebsite);
            grpWeb.Controls.Add(txtTenWebsite);
            grpWeb.Controls.Add(lblMoTaWebsite);
            grpWeb.Controls.Add(txtMoTaWebsite);
            grpWeb.Controls.Add(lblEmailLienHe);
            grpWeb.Controls.Add(txtEmailLienHe);
            grpWeb.Controls.Add(lblSoTruyenTrang);
            grpWeb.Controls.Add(numSoTruyenTrang);
            grpWeb.Dock = DockStyle.Fill;
            grpWeb.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpWeb.ForeColor = Color.FromArgb(37, 99, 235);
            grpWeb.Location = new Point(0, 0);
            grpWeb.Margin = new Padding(0, 0, 9, 11);
            grpWeb.Name = "grpWeb";
            grpWeb.Padding = new Padding(3, 4, 3, 4);
            grpWeb.Size = new Size(658, 351);
            grpWeb.TabIndex = 0;
            grpWeb.TabStop = false;
            grpWeb.Text = "1. Cấu hình Website & Thông tin hệ thống";
            // 
            // lblTenWebsite
            // 
            lblTenWebsite.AutoSize = true;
            lblTenWebsite.Font = new Font("Segoe UI", 9.5F);
            lblTenWebsite.ForeColor = Color.Black;
            lblTenWebsite.Location = new Point(21, 48);
            lblTenWebsite.Name = "lblTenWebsite";
            lblTenWebsite.Size = new Size(95, 21);
            lblTenWebsite.TabIndex = 0;
            lblTenWebsite.Text = "Tên Website:";
            // 
            // txtTenWebsite
            // 
            txtTenWebsite.Font = new Font("Segoe UI", 9.5F);
            txtTenWebsite.Location = new Point(200, 43);
            txtTenWebsite.Margin = new Padding(3, 4, 3, 4);
            txtTenWebsite.Name = "txtTenWebsite";
            txtTenWebsite.Size = new Size(422, 29);
            txtTenWebsite.TabIndex = 1;
            // 
            // lblMoTaWebsite
            // 
            lblMoTaWebsite.AutoSize = true;
            lblMoTaWebsite.Font = new Font("Segoe UI", 9.5F);
            lblMoTaWebsite.ForeColor = Color.Black;
            lblMoTaWebsite.Location = new Point(21, 101);
            lblMoTaWebsite.Name = "lblMoTaWebsite";
            lblMoTaWebsite.Size = new Size(115, 21);
            lblMoTaWebsite.TabIndex = 2;
            lblMoTaWebsite.Text = "Mô tả / Slogan:";
            // 
            // txtMoTaWebsite
            // 
            txtMoTaWebsite.Font = new Font("Segoe UI", 9.5F);
            txtMoTaWebsite.Location = new Point(200, 96);
            txtMoTaWebsite.Margin = new Padding(3, 4, 3, 4);
            txtMoTaWebsite.Name = "txtMoTaWebsite";
            txtMoTaWebsite.Size = new Size(422, 29);
            txtMoTaWebsite.TabIndex = 3;
            // 
            // lblEmailLienHe
            // 
            lblEmailLienHe.AutoSize = true;
            lblEmailLienHe.Font = new Font("Segoe UI", 9.5F);
            lblEmailLienHe.ForeColor = Color.Black;
            lblEmailLienHe.Location = new Point(21, 155);
            lblEmailLienHe.Name = "lblEmailLienHe";
            lblEmailLienHe.Size = new Size(101, 21);
            lblEmailLienHe.TabIndex = 4;
            lblEmailLienHe.Text = "Email liên hệ:";
            // 
            // txtEmailLienHe
            // 
            txtEmailLienHe.Font = new Font("Segoe UI", 9.5F);
            txtEmailLienHe.Location = new Point(200, 149);
            txtEmailLienHe.Margin = new Padding(3, 4, 3, 4);
            txtEmailLienHe.Name = "txtEmailLienHe";
            txtEmailLienHe.Size = new Size(422, 29);
            txtEmailLienHe.TabIndex = 5;
            // 
            // lblSoTruyenTrang
            // 
            lblSoTruyenTrang.AutoSize = true;
            lblSoTruyenTrang.Font = new Font("Segoe UI", 9.5F);
            lblSoTruyenTrang.ForeColor = Color.Black;
            lblSoTruyenTrang.Location = new Point(21, 208);
            lblSoTruyenTrang.Name = "lblSoTruyenTrang";
            lblSoTruyenTrang.Size = new Size(131, 21);
            lblSoTruyenTrang.TabIndex = 6;
            lblSoTruyenTrang.Text = "Số truyện / trang:";
            // 
            // numSoTruyenTrang
            // 
            numSoTruyenTrang.Font = new Font("Segoe UI", 9.5F);
            numSoTruyenTrang.Location = new Point(200, 203);
            numSoTruyenTrang.Margin = new Padding(3, 4, 3, 4);
            numSoTruyenTrang.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numSoTruyenTrang.Name = "numSoTruyenTrang";
            numSoTruyenTrang.Size = new Size(126, 29);
            numSoTruyenTrang.TabIndex = 7;
            numSoTruyenTrang.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // grpGioiHan
            // 
            grpGioiHan.BackColor = Color.White;
            grpGioiHan.Controls.Add(lblGioiHanChuong);
            grpGioiHan.Controls.Add(numGioiHanChuong);
            grpGioiHan.Controls.Add(lblDoDaiToiThieu);
            grpGioiHan.Controls.Add(numDoDaiToiThieu);
            grpGioiHan.Controls.Add(lblKichThuocAnh);
            grpGioiHan.Controls.Add(numKichThuocAnh);
            grpGioiHan.Dock = DockStyle.Fill;
            grpGioiHan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpGioiHan.ForeColor = Color.FromArgb(217, 119, 6);
            grpGioiHan.Location = new Point(676, 0);
            grpGioiHan.Margin = new Padding(9, 0, 0, 11);
            grpGioiHan.Name = "grpGioiHan";
            grpGioiHan.Padding = new Padding(3, 4, 3, 4);
            grpGioiHan.Size = new Size(659, 351);
            grpGioiHan.TabIndex = 1;
            grpGioiHan.TabStop = false;
            grpGioiHan.Text = "2. Giới hạn đăng chương & Tác phẩm";
            // 
            // lblGioiHanChuong
            // 
            lblGioiHanChuong.AutoSize = true;
            lblGioiHanChuong.Font = new Font("Segoe UI", 9.5F);
            lblGioiHanChuong.ForeColor = Color.Black;
            lblGioiHanChuong.Location = new Point(21, 56);
            lblGioiHanChuong.Name = "lblGioiHanChuong";
            lblGioiHanChuong.Size = new Size(269, 21);
            lblGioiHanChuong.TabIndex = 0;
            lblGioiHanChuong.Text = "Số chương tối đa / ngày (mỗi tác giả):";
            // 
            // numGioiHanChuong
            // 
            numGioiHanChuong.Font = new Font("Segoe UI", 9.5F);
            numGioiHanChuong.Location = new Point(354, 51);
            numGioiHanChuong.Margin = new Padding(3, 4, 3, 4);
            numGioiHanChuong.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            numGioiHanChuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numGioiHanChuong.Name = "numGioiHanChuong";
            numGioiHanChuong.Size = new Size(126, 29);
            numGioiHanChuong.TabIndex = 1;
            numGioiHanChuong.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblDoDaiToiThieu
            // 
            lblDoDaiToiThieu.AutoSize = true;
            lblDoDaiToiThieu.Font = new Font("Segoe UI", 9.5F);
            lblDoDaiToiThieu.ForeColor = Color.Black;
            lblDoDaiToiThieu.Location = new Point(21, 123);
            lblDoDaiToiThieu.Name = "lblDoDaiToiThieu";
            lblDoDaiToiThieu.Size = new Size(255, 21);
            lblDoDaiToiThieu.TabIndex = 2;
            lblDoDaiToiThieu.Text = "Độ dài tối thiểu mỗi chương (ký tự):";
            // 
            // numDoDaiToiThieu
            // 
            numDoDaiToiThieu.Font = new Font("Segoe UI", 9.5F);
            numDoDaiToiThieu.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numDoDaiToiThieu.Location = new Point(354, 117);
            numDoDaiToiThieu.Margin = new Padding(3, 4, 3, 4);
            numDoDaiToiThieu.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numDoDaiToiThieu.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            numDoDaiToiThieu.Name = "numDoDaiToiThieu";
            numDoDaiToiThieu.Size = new Size(126, 29);
            numDoDaiToiThieu.TabIndex = 3;
            numDoDaiToiThieu.Value = new decimal(new int[] { 500, 0, 0, 0 });
            // 
            // lblKichThuocAnh
            // 
            lblKichThuocAnh.AutoSize = true;
            lblKichThuocAnh.Font = new Font("Segoe UI", 9.5F);
            lblKichThuocAnh.ForeColor = Color.Black;
            lblKichThuocAnh.Location = new Point(21, 189);
            lblKichThuocAnh.Name = "lblKichThuocAnh";
            lblKichThuocAnh.Size = new Size(231, 21);
            lblKichThuocAnh.TabIndex = 4;
            lblKichThuocAnh.Text = "Dung lượng ảnh bìa tối đa (MB):";
            // 
            // numKichThuocAnh
            // 
            numKichThuocAnh.Font = new Font("Segoe UI", 9.5F);
            numKichThuocAnh.Location = new Point(354, 184);
            numKichThuocAnh.Margin = new Padding(3, 4, 3, 4);
            numKichThuocAnh.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            numKichThuocAnh.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numKichThuocAnh.Name = "numKichThuocAnh";
            numKichThuocAnh.Size = new Size(126, 29);
            numKichThuocAnh.TabIndex = 5;
            numKichThuocAnh.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // grpQuyDinh
            // 
            grpQuyDinh.BackColor = Color.White;
            grpQuyDinh.Controls.Add(chkKiemDuyetTruoc);
            grpQuyDinh.Controls.Add(lblTuKhoaCam);
            grpQuyDinh.Controls.Add(txtTuKhoaCam);
            grpQuyDinh.Controls.Add(lblNoiDungQuyDinh);
            grpQuyDinh.Controls.Add(txtNoiDungQuyDinh);
            grpQuyDinh.Dock = DockStyle.Fill;
            grpQuyDinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpQuyDinh.ForeColor = Color.FromArgb(124, 58, 237);
            grpQuyDinh.Location = new Point(0, 373);
            grpQuyDinh.Margin = new Padding(0, 11, 9, 0);
            grpQuyDinh.Name = "grpQuyDinh";
            grpQuyDinh.Padding = new Padding(3, 4, 3, 4);
            grpQuyDinh.Size = new Size(658, 382);
            grpQuyDinh.TabIndex = 2;
            grpQuyDinh.TabStop = false;
            grpQuyDinh.Text = "3. Quy định nội dung & Kiểm duyệt";
            // 
            // chkKiemDuyetTruoc
            // 
            chkKiemDuyetTruoc.AutoSize = true;
            chkKiemDuyetTruoc.Checked = true;
            chkKiemDuyetTruoc.CheckState = CheckState.Checked;
            chkKiemDuyetTruoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkKiemDuyetTruoc.ForeColor = Color.Black;
            chkKiemDuyetTruoc.Location = new Point(21, 45);
            chkKiemDuyetTruoc.Margin = new Padding(3, 4, 3, 4);
            chkKiemDuyetTruoc.Name = "chkKiemDuyetTruoc";
            chkKiemDuyetTruoc.Size = new Size(468, 25);
            chkKiemDuyetTruoc.TabIndex = 0;
            chkKiemDuyetTruoc.Text = "Bắt buộc Admin kiểm duyệt truyện mới trước khi hiển thị";
            // 
            // lblTuKhoaCam
            // 
            lblTuKhoaCam.AutoSize = true;
            lblTuKhoaCam.Font = new Font("Segoe UI", 9.5F);
            lblTuKhoaCam.ForeColor = Color.Black;
            lblTuKhoaCam.Location = new Point(21, 91);
            lblTuKhoaCam.Name = "lblTuKhoaCam";
            lblTuKhoaCam.Size = new Size(253, 21);
            lblTuKhoaCam.TabIndex = 1;
            lblTuKhoaCam.Text = "Từ khóa cấm (cách nhau dấu phẩy):";
            // 
            // txtTuKhoaCam
            // 
            txtTuKhoaCam.Font = new Font("Segoe UI", 9.5F);
            txtTuKhoaCam.Location = new Point(21, 123);
            txtTuKhoaCam.Margin = new Padding(3, 4, 3, 4);
            txtTuKhoaCam.Multiline = true;
            txtTuKhoaCam.Name = "txtTuKhoaCam";
            txtTuKhoaCam.ScrollBars = ScrollBars.Vertical;
            txtTuKhoaCam.Size = new Size(605, 68);
            txtTuKhoaCam.TabIndex = 2;
            // 
            // lblNoiDungQuyDinh
            // 
            lblNoiDungQuyDinh.AutoSize = true;
            lblNoiDungQuyDinh.Font = new Font("Segoe UI", 9.5F);
            lblNoiDungQuyDinh.ForeColor = Color.Black;
            lblNoiDungQuyDinh.Location = new Point(21, 203);
            lblNoiDungQuyDinh.Name = "lblNoiDungQuyDinh";
            lblNoiDungQuyDinh.Size = new Size(283, 21);
            lblNoiDungQuyDinh.TabIndex = 3;
            lblNoiDungQuyDinh.Text = "Quy định chung khi sáng tác & bình luận:";
            // 
            // txtNoiDungQuyDinh
            // 
            txtNoiDungQuyDinh.Font = new Font("Segoe UI", 9.5F);
            txtNoiDungQuyDinh.Location = new Point(21, 235);
            txtNoiDungQuyDinh.Margin = new Padding(3, 4, 3, 4);
            txtNoiDungQuyDinh.Multiline = true;
            txtNoiDungQuyDinh.Name = "txtNoiDungQuyDinh";
            txtNoiDungQuyDinh.ScrollBars = ScrollBars.Vertical;
            txtNoiDungQuyDinh.Size = new Size(605, 97);
            txtNoiDungQuyDinh.TabIndex = 4;
            // 
            // grpTrangThai
            // 
            grpTrangThai.BackColor = Color.White;
            grpTrangThai.Controls.Add(lblTrangThaiHT);
            grpTrangThai.Controls.Add(cboTrangThaiHT);
            grpTrangThai.Controls.Add(chkChoPhepDangKy);
            grpTrangThai.Controls.Add(chkChoPhepBinhLuan);
            grpTrangThai.Controls.Add(lblThongBaoBaoTri);
            grpTrangThai.Controls.Add(txtThongBaoBaoTri);
            grpTrangThai.Dock = DockStyle.Fill;
            grpTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
            grpTrangThai.Location = new Point(676, 373);
            grpTrangThai.Margin = new Padding(9, 11, 0, 0);
            grpTrangThai.Name = "grpTrangThai";
            grpTrangThai.Padding = new Padding(3, 4, 3, 4);
            grpTrangThai.Size = new Size(659, 382);
            grpTrangThai.TabIndex = 3;
            grpTrangThai.TabStop = false;
            grpTrangThai.Text = "4. Thiết lập trạng thái hoạt động hệ thống";
            // 
            // lblTrangThaiHT
            // 
            lblTrangThaiHT.AutoSize = true;
            lblTrangThaiHT.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiHT.ForeColor = Color.Black;
            lblTrangThaiHT.Location = new Point(21, 53);
            lblTrangThaiHT.Name = "lblTrangThaiHT";
            lblTrangThaiHT.Size = new Size(148, 21);
            lblTrangThaiHT.TabIndex = 0;
            lblTrangThaiHT.Text = "Trạng thái hệ thống:";
            // 
            // cboTrangThaiHT
            // 
            cboTrangThaiHT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiHT.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            cboTrangThaiHT.Items.AddRange(new object[] { "HoatDong", "BaoTri", "TamNgung" });
            cboTrangThaiHT.Location = new Point(200, 48);
            cboTrangThaiHT.Margin = new Padding(3, 4, 3, 4);
            cboTrangThaiHT.Name = "cboTrangThaiHT";
            cboTrangThaiHT.Size = new Size(239, 29);
            cboTrangThaiHT.TabIndex = 1;
            // 
            // chkChoPhepDangKy
            // 
            chkChoPhepDangKy.AutoSize = true;
            chkChoPhepDangKy.Checked = true;
            chkChoPhepDangKy.CheckState = CheckState.Checked;
            chkChoPhepDangKy.Font = new Font("Segoe UI", 9.5F);
            chkChoPhepDangKy.ForeColor = Color.Black;
            chkChoPhepDangKy.Location = new Point(21, 109);
            chkChoPhepDangKy.Margin = new Padding(3, 4, 3, 4);
            chkChoPhepDangKy.Name = "chkChoPhepDangKy";
            chkChoPhepDangKy.Size = new Size(371, 25);
            chkChoPhepDangKy.TabIndex = 2;
            chkChoPhepDangKy.Text = "Cho phép độc giả / tác giả đăng ký tài khoản mới";
            // 
            // chkChoPhepBinhLuan
            // 
            chkChoPhepBinhLuan.AutoSize = true;
            chkChoPhepBinhLuan.Checked = true;
            chkChoPhepBinhLuan.CheckState = CheckState.Checked;
            chkChoPhepBinhLuan.Font = new Font("Segoe UI", 9.5F);
            chkChoPhepBinhLuan.ForeColor = Color.Black;
            chkChoPhepBinhLuan.Location = new Point(21, 152);
            chkChoPhepBinhLuan.Margin = new Padding(3, 4, 3, 4);
            chkChoPhepBinhLuan.Name = "chkChoPhepBinhLuan";
            chkChoPhepBinhLuan.Size = new Size(425, 25);
            chkChoPhepBinhLuan.TabIndex = 3;
            chkChoPhepBinhLuan.Text = "Cho phép người dùng gửi bình luận dưới truyện & chương";
            // 
            // lblThongBaoBaoTri
            // 
            lblThongBaoBaoTri.AutoSize = true;
            lblThongBaoBaoTri.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoBaoTri.ForeColor = Color.Black;
            lblThongBaoBaoTri.Location = new Point(21, 203);
            lblThongBaoBaoTri.Name = "lblThongBaoBaoTri";
            lblThongBaoBaoTri.Size = new Size(227, 21);
            lblThongBaoBaoTri.TabIndex = 4;
            lblThongBaoBaoTri.Text = "Nội dung thông báo khi bảo trì:";
            // 
            // txtThongBaoBaoTri
            // 
            txtThongBaoBaoTri.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoBaoTri.Location = new Point(21, 235);
            txtThongBaoBaoTri.Margin = new Padding(3, 4, 3, 4);
            txtThongBaoBaoTri.Multiline = true;
            txtThongBaoBaoTri.Name = "txtThongBaoBaoTri";
            txtThongBaoBaoTri.ScrollBars = ScrollBars.Vertical;
            txtThongBaoBaoTri.Size = new Size(605, 97);
            txtThongBaoBaoTri.TabIndex = 5;
            // 
            // pnlQuickFooter
            // 
            pnlQuickFooter.BackColor = Color.FromArgb(241, 245, 249);
            pnlQuickFooter.Controls.Add(lblAdminNhanh);
            pnlQuickFooter.Controls.Add(cboAdminNhanh);
            pnlQuickFooter.Controls.Add(btnLuuNhanh);
            pnlQuickFooter.Dock = DockStyle.Bottom;
            pnlQuickFooter.Location = new Point(14, 771);
            pnlQuickFooter.Margin = new Padding(3, 4, 3, 4);
            pnlQuickFooter.Name = "pnlQuickFooter";
            pnlQuickFooter.Size = new Size(1335, 75);
            pnlQuickFooter.TabIndex = 1;
            // 
            // lblAdminNhanh
            // 
            lblAdminNhanh.AutoSize = true;
            lblAdminNhanh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAdminNhanh.Location = new Point(14, 24);
            lblAdminNhanh.Name = "lblAdminNhanh";
            lblAdminNhanh.Size = new Size(135, 21);
            lblAdminNhanh.TabIndex = 0;
            lblAdminNhanh.Text = "Admin cập nhật:";
            // 
            // cboAdminNhanh
            // 
            cboAdminNhanh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdminNhanh.Font = new Font("Segoe UI", 9.5F);
            cboAdminNhanh.Location = new Point(154, 19);
            cboAdminNhanh.Margin = new Padding(3, 4, 3, 4);
            cboAdminNhanh.Name = "cboAdminNhanh";
            cboAdminNhanh.Size = new Size(319, 29);
            cboAdminNhanh.TabIndex = 1;
            // 
            // btnLuuNhanh
            // 
            btnLuuNhanh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuuNhanh.BackColor = Color.FromArgb(22, 163, 74);
            btnLuuNhanh.Cursor = Cursors.Hand;
            btnLuuNhanh.FlatAppearance.BorderSize = 0;
            btnLuuNhanh.FlatStyle = FlatStyle.Flat;
            btnLuuNhanh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuuNhanh.ForeColor = Color.White;
            btnLuuNhanh.Location = new Point(1092, 12);
            btnLuuNhanh.Margin = new Padding(3, 4, 3, 4);
            btnLuuNhanh.Name = "btnLuuNhanh";
            btnLuuNhanh.Size = new Size(229, 51);
            btnLuuNhanh.TabIndex = 2;
            btnLuuNhanh.Text = "Lưu thiết lập nhanh";
            btnLuuNhanh.UseVisualStyleBackColor = false;
            btnLuuNhanh.Click += btnLuuNhanh_Click;
            // 
            // tabChiTiet
            // 
            tabChiTiet.BackColor = Color.FromArgb(248, 250, 252);
            tabChiTiet.Controls.Add(dgvCauHinh);
            tabChiTiet.Controls.Add(pnlSearch);
            tabChiTiet.Controls.Add(grpCauHinhDetail);
            tabChiTiet.Location = new Point(4, 38);
            tabChiTiet.Margin = new Padding(3, 4, 3, 4);
            tabChiTiet.Name = "tabChiTiet";
            tabChiTiet.Padding = new Padding(14, 16, 14, 16);
            tabChiTiet.Size = new Size(1363, 862);
            tabChiTiet.TabIndex = 1;
            tabChiTiet.Text = "Danh sách cấu hình chi tiết (CRUD)";
            // 
            // dgvCauHinh
            // 
            dgvCauHinh.AllowUserToAddRows = false;
            dgvCauHinh.AllowUserToDeleteRows = false;
            dgvCauHinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCauHinh.BackgroundColor = Color.White;
            dgvCauHinh.ColumnHeadersHeight = 36;
            dgvCauHinh.Dock = DockStyle.Fill;
            dgvCauHinh.Location = new Point(14, 367);
            dgvCauHinh.Margin = new Padding(3, 4, 3, 4);
            dgvCauHinh.MultiSelect = false;
            dgvCauHinh.Name = "dgvCauHinh";
            dgvCauHinh.ReadOnly = true;
            dgvCauHinh.RowHeadersVisible = false;
            dgvCauHinh.RowHeadersWidth = 51;
            dgvCauHinh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCauHinh.Size = new Size(1335, 479);
            dgvCauHinh.TabIndex = 0;
            dgvCauHinh.SelectionChanged += dgvCauHinh_SelectionChanged;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(241, 245, 249);
            pnlSearch.Controls.Add(lblTimKiem);
            pnlSearch.Controls.Add(txtTimKiem);
            pnlSearch.Controls.Add(lblLocNhom);
            pnlSearch.Controls.Add(cboLocNhom);
            pnlSearch.Controls.Add(btnLamMoi);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(14, 303);
            pnlSearch.Margin = new Padding(3, 4, 3, 4);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1335, 64);
            pnlSearch.TabIndex = 1;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F);
            lblTimKiem.Location = new Point(11, 19);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(119, 21);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm tên / mô tả:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(143, 13);
            txtTimKiem.Margin = new Padding(3, 4, 3, 4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(308, 29);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lblLocNhom
            // 
            lblLocNhom.AutoSize = true;
            lblLocNhom.Font = new Font("Segoe UI", 9.5F);
            lblLocNhom.Location = new Point(474, 19);
            lblLocNhom.Name = "lblLocNhom";
            lblLocNhom.Size = new Size(120, 21);
            lblLocNhom.TabIndex = 2;
            lblLocNhom.Text = "Nhóm cấu hình:";
            // 
            // cboLocNhom
            // 
            cboLocNhom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocNhom.Font = new Font("Segoe UI", 9.5F);
            cboLocNhom.Items.AddRange(new object[] { "Tất cả", "Chung", "Web", "Giới Hạn", "Quy Định", "Trạng Thái" });
            cboLocNhom.Location = new Point(600, 13);
            cboLocNhom.Margin = new Padding(3, 4, 3, 4);
            cboLocNhom.Name = "cboLocNhom";
            cboLocNhom.Size = new Size(188, 29);
            cboLocNhom.TabIndex = 3;
            cboLocNhom.SelectedIndexChanged += cboLocNhom_SelectedIndexChanged;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(37, 99, 235);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(811, 12);
            btnLamMoi.Margin = new Padding(3, 4, 3, 4);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(109, 39);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // grpCauHinhDetail
            // 
            grpCauHinhDetail.BackColor = Color.White;
            grpCauHinhDetail.Controls.Add(lblMaCauHinh);
            grpCauHinhDetail.Controls.Add(txtMaCauHinh);
            grpCauHinhDetail.Controls.Add(lblTenCauHinh);
            grpCauHinhDetail.Controls.Add(txtTenCauHinh);
            grpCauHinhDetail.Controls.Add(lblNhomCauHinh);
            grpCauHinhDetail.Controls.Add(cboNhomCauHinh);
            grpCauHinhDetail.Controls.Add(lblAdminChiTiet);
            grpCauHinhDetail.Controls.Add(cboAdminChiTiet);
            grpCauHinhDetail.Controls.Add(lblThietLap);
            grpCauHinhDetail.Controls.Add(txtThietLap);
            grpCauHinhDetail.Controls.Add(lblMoTa);
            grpCauHinhDetail.Controls.Add(txtMoTa);
            grpCauHinhDetail.Controls.Add(btnThem);
            grpCauHinhDetail.Controls.Add(btnSua);
            grpCauHinhDetail.Controls.Add(btnXoa);
            grpCauHinhDetail.Controls.Add(btnMoi);
            grpCauHinhDetail.Dock = DockStyle.Top;
            grpCauHinhDetail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpCauHinhDetail.ForeColor = Color.FromArgb(30, 41, 59);
            grpCauHinhDetail.Location = new Point(14, 16);
            grpCauHinhDetail.Margin = new Padding(3, 4, 3, 4);
            grpCauHinhDetail.Name = "grpCauHinhDetail";
            grpCauHinhDetail.Padding = new Padding(3, 4, 3, 4);
            grpCauHinhDetail.Size = new Size(1335, 287);
            grpCauHinhDetail.TabIndex = 2;
            grpCauHinhDetail.TabStop = false;
            grpCauHinhDetail.Text = "Chi tiết tham số cấu hình (Bảng CauHinh)";
            // 
            // lblMaCauHinh
            // 
            lblMaCauHinh.AutoSize = true;
            lblMaCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblMaCauHinh.Location = new Point(21, 45);
            lblMaCauHinh.Name = "lblMaCauHinh";
            lblMaCauHinh.Size = new Size(60, 21);
            lblMaCauHinh.TabIndex = 0;
            lblMaCauHinh.Text = "Mã CH:";
            // 
            // txtMaCauHinh
            // 
            txtMaCauHinh.BackColor = Color.FromArgb(241, 245, 249);
            txtMaCauHinh.Font = new Font("Segoe UI", 9.5F);
            txtMaCauHinh.Location = new Point(143, 40);
            txtMaCauHinh.Margin = new Padding(3, 4, 3, 4);
            txtMaCauHinh.Name = "txtMaCauHinh";
            txtMaCauHinh.ReadOnly = true;
            txtMaCauHinh.Size = new Size(97, 29);
            txtMaCauHinh.TabIndex = 1;
            // 
            // lblTenCauHinh
            // 
            lblTenCauHinh.AutoSize = true;
            lblTenCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblTenCauHinh.Location = new Point(261, 45);
            lblTenCauHinh.Name = "lblTenCauHinh";
            lblTenCauHinh.Size = new Size(120, 21);
            lblTenCauHinh.TabIndex = 2;
            lblTenCauHinh.Text = "Tên cấu hình (*):";
            // 
            // txtTenCauHinh
            // 
            txtTenCauHinh.Font = new Font("Segoe UI", 9.5F);
            txtTenCauHinh.Location = new Point(394, 40);
            txtTenCauHinh.Margin = new Padding(3, 4, 3, 4);
            txtTenCauHinh.Name = "txtTenCauHinh";
            txtTenCauHinh.Size = new Size(319, 29);
            txtTenCauHinh.TabIndex = 3;
            // 
            // lblNhomCauHinh
            // 
            lblNhomCauHinh.AutoSize = true;
            lblNhomCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblNhomCauHinh.Location = new Point(737, 45);
            lblNhomCauHinh.Name = "lblNhomCauHinh";
            lblNhomCauHinh.Size = new Size(120, 21);
            lblNhomCauHinh.TabIndex = 4;
            lblNhomCauHinh.Text = "Nhóm cấu hình:";
            // 
            // cboNhomCauHinh
            // 
            cboNhomCauHinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhomCauHinh.Font = new Font("Segoe UI", 9.5F);
            cboNhomCauHinh.Items.AddRange(new object[] { "Chung", "Web", "Giới Hạn", "Quy Định", "Trạng Thái" });
            cboNhomCauHinh.Location = new Point(863, 40);
            cboNhomCauHinh.Margin = new Padding(3, 4, 3, 4);
            cboNhomCauHinh.Name = "cboNhomCauHinh";
            cboNhomCauHinh.Size = new Size(177, 29);
            cboNhomCauHinh.TabIndex = 5;
            // 
            // lblAdminChiTiet
            // 
            lblAdminChiTiet.AutoSize = true;
            lblAdminChiTiet.Font = new Font("Segoe UI", 9.5F);
            lblAdminChiTiet.Location = new Point(1057, 45);
            lblAdminChiTiet.Name = "lblAdminChiTiet";
            lblAdminChiTiet.Size = new Size(59, 21);
            lblAdminChiTiet.TabIndex = 6;
            lblAdminChiTiet.Text = "Admin:";
            // 
            // cboAdminChiTiet
            // 
            cboAdminChiTiet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdminChiTiet.Font = new Font("Segoe UI", 9.5F);
            cboAdminChiTiet.Location = new Point(1120, 40);
            cboAdminChiTiet.Margin = new Padding(3, 4, 3, 4);
            cboAdminChiTiet.Name = "cboAdminChiTiet";
            cboAdminChiTiet.Size = new Size(194, 29);
            cboAdminChiTiet.TabIndex = 7;
            // 
            // lblThietLap
            // 
            lblThietLap.AutoSize = true;
            lblThietLap.Font = new Font("Segoe UI", 9.5F);
            lblThietLap.Location = new Point(21, 99);
            lblThietLap.Name = "lblThietLap";
            lblThietLap.Size = new Size(115, 21);
            lblThietLap.TabIndex = 8;
            lblThietLap.Text = "Giá trị thiết lập:";
            // 
            // txtThietLap
            // 
            txtThietLap.Font = new Font("Segoe UI", 9.5F);
            txtThietLap.Location = new Point(143, 93);
            txtThietLap.Margin = new Padding(3, 4, 3, 4);
            txtThietLap.Multiline = true;
            txtThietLap.Name = "txtThietLap";
            txtThietLap.ScrollBars = ScrollBars.Vertical;
            txtThietLap.Size = new Size(571, 97);
            txtThietLap.TabIndex = 9;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.Location = new Point(737, 99);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(53, 21);
            lblMoTa.TabIndex = 10;
            lblMoTa.Text = "Mô tả:";
            // 
            // txtMoTa
            // 
            txtMoTa.Font = new Font("Segoe UI", 9.5F);
            txtMoTa.Location = new Point(800, 93);
            txtMoTa.Margin = new Padding(3, 4, 3, 4);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(514, 97);
            txtMoTa.TabIndex = 11;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(143, 216);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(154, 48);
            btnThem.TabIndex = 12;
            btnThem.Text = "+ Thêm cấu hình";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(309, 216);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(131, 48);
            btnSua.TabIndex = 13;
            btnSua.Text = "Cập nhật";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(451, 216);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(109, 48);
            btnXoa.TabIndex = 14;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnMoi
            // 
            btnMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnMoi.Cursor = Cursors.Hand;
            btnMoi.FlatAppearance.BorderSize = 0;
            btnMoi.FlatStyle = FlatStyle.Flat;
            btnMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMoi.ForeColor = Color.White;
            btnMoi.Location = new Point(571, 216);
            btnMoi.Margin = new Padding(3, 4, 3, 4);
            btnMoi.Name = "btnMoi";
            btnMoi.Size = new Size(126, 48);
            btnMoi.TabIndex = 15;
            btnMoi.Text = "Nhập mới";
            btnMoi.UseVisualStyleBackColor = false;
            btnMoi.Click += btnMoi_Click;
            // 
            // frmQuanLyCauHinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1371, 1000);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1232, 891);
            Name = "frmQuanLyCauHinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Cấu hình hệ thống - Đọc Giả Toàn Trí";
            Load += frmQuanLyCauHinh_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tabThietLapNhanh.ResumeLayout(false);
            tlpQuick.ResumeLayout(false);
            grpWeb.ResumeLayout(false);
            grpWeb.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoTruyenTrang).EndInit();
            grpGioiHan.ResumeLayout(false);
            grpGioiHan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGioiHanChuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDoDaiToiThieu).EndInit();
            ((System.ComponentModel.ISupportInitialize)numKichThuocAnh).EndInit();
            grpQuyDinh.ResumeLayout(false);
            grpQuyDinh.PerformLayout();
            grpTrangThai.ResumeLayout(false);
            grpTrangThai.PerformLayout();
            pnlQuickFooter.ResumeLayout(false);
            pnlQuickFooter.PerformLayout();
            tabChiTiet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCauHinh).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpCauHinhDetail.ResumeLayout(false);
            grpCauHinhDetail.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblDbStatus = null!;
        private Button btnKetNoiDB = null!;
        private Button btnKhoiTaoMacDinh = null!;

        private TabControl tabMain = null!;
        private TabPage tabThietLapNhanh = null!;
        private TableLayoutPanel tlpQuick = null!;

        private GroupBox grpWeb = null!;
        private Label lblTenWebsite = null!;
        private TextBox txtTenWebsite = null!;
        private Label lblMoTaWebsite = null!;
        private TextBox txtMoTaWebsite = null!;
        private Label lblEmailLienHe = null!;
        private TextBox txtEmailLienHe = null!;
        private Label lblSoTruyenTrang = null!;
        private NumericUpDown numSoTruyenTrang = null!;

        private GroupBox grpGioiHan = null!;
        private Label lblGioiHanChuong = null!;
        private NumericUpDown numGioiHanChuong = null!;
        private Label lblDoDaiToiThieu = null!;
        private NumericUpDown numDoDaiToiThieu = null!;
        private Label lblKichThuocAnh = null!;
        private NumericUpDown numKichThuocAnh = null!;

        private GroupBox grpQuyDinh = null!;
        private CheckBox chkKiemDuyetTruoc = null!;
        private Label lblTuKhoaCam = null!;
        private TextBox txtTuKhoaCam = null!;
        private Label lblNoiDungQuyDinh = null!;
        private TextBox txtNoiDungQuyDinh = null!;

        private GroupBox grpTrangThai = null!;
        private Label lblTrangThaiHT = null!;
        private ComboBox cboTrangThaiHT = null!;
        private CheckBox chkChoPhepDangKy = null!;
        private CheckBox chkChoPhepBinhLuan = null!;
        private Label lblThongBaoBaoTri = null!;
        private TextBox txtThongBaoBaoTri = null!;

        private Panel pnlQuickFooter = null!;
        private Label lblAdminNhanh = null!;
        private ComboBox cboAdminNhanh = null!;
        private Button btnLuuNhanh = null!;

        private TabPage tabChiTiet = null!;
        private GroupBox grpCauHinhDetail = null!;
        private Label lblMaCauHinh = null!;
        private TextBox txtMaCauHinh = null!;
        private Label lblTenCauHinh = null!;
        private TextBox txtTenCauHinh = null!;
        private Label lblNhomCauHinh = null!;
        private ComboBox cboNhomCauHinh = null!;
        private Label lblThietLap = null!;
        private TextBox txtThietLap = null!;
        private Label lblMoTa = null!;
        private TextBox txtMoTa = null!;
        private Label lblAdminChiTiet = null!;
        private ComboBox cboAdminChiTiet = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnMoi = null!;

        private Panel pnlSearch = null!;
        private Label lblTimKiem = null!;
        private TextBox txtTimKiem = null!;
        private Label lblLocNhom = null!;
        private ComboBox cboLocNhom = null!;
        private Button btnLamMoi = null!;
        private DataGridView dgvCauHinh = null!;
    }
}
