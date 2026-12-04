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
            grpCauHinhDetail = new GroupBox();
            lblMaCauHinh = new Label();
            txtMaCauHinh = new TextBox();
            lblTenCauHinh = new Label();
            txtTenCauHinh = new TextBox();
            lblNhomCauHinh = new Label();
            cboNhomCauHinh = new ComboBox();
            lblThietLap = new Label();
            txtThietLap = new TextBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            lblAdminChiTiet = new Label();
            cboAdminChiTiet = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnMoi = new Button();

            pnlSearch = new Panel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocNhom = new Label();
            cboLocNhom = new ComboBox();
            btnLamMoi = new Button();
            dgvCauHinh = new DataGridView();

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
            grpCauHinhDetail.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCauHinh).BeginInit();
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
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1200, 72);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "QUẢN LÝ CẤU HÌNH HỆ THỐNG";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(22, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Đọc Giả Toàn Trí • Cấu hình website, thông tin hệ thống, giới hạn đăng chương, quy định & trạng thái";

            lblDbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDbStatus.AutoSize = true;
            lblDbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDbStatus.ForeColor = Color.FromArgb(250, 204, 21);
            lblDbStatus.Location = new Point(665, 26);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Text = "● Đang kiểm tra kết nối...";

            btnKetNoiDB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKetNoiDB.BackColor = Color.FromArgb(51, 65, 85);
            btnKetNoiDB.FlatAppearance.BorderSize = 0;
            btnKetNoiDB.FlatStyle = FlatStyle.Flat;
            btnKetNoiDB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKetNoiDB.ForeColor = Color.White;
            btnKetNoiDB.Location = new Point(920, 19);
            btnKetNoiDB.Name = "btnKetNoiDB";
            btnKetNoiDB.Size = new Size(110, 34);
            btnKetNoiDB.Text = "Kết nối CSDL";
            btnKetNoiDB.Cursor = Cursors.Hand;
            btnKetNoiDB.Click += btnKetNoiDB_Click;

            btnKhoiTaoMacDinh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKhoiTaoMacDinh.BackColor = Color.FromArgb(217, 119, 6);
            btnKhoiTaoMacDinh.FlatAppearance.BorderSize = 0;
            btnKhoiTaoMacDinh.FlatStyle = FlatStyle.Flat;
            btnKhoiTaoMacDinh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKhoiTaoMacDinh.ForeColor = Color.White;
            btnKhoiTaoMacDinh.Location = new Point(1040, 19);
            btnKhoiTaoMacDinh.Name = "btnKhoiTaoMacDinh";
            btnKhoiTaoMacDinh.Size = new Size(142, 34);
            btnKhoiTaoMacDinh.Text = "Khôi phục mặc định";
            btnKhoiTaoMacDinh.Cursor = Cursors.Hand;
            btnKhoiTaoMacDinh.Click += btnKhoiTaoMacDinh_Click;

            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabThietLapNhanh);
            tabMain.Controls.Add(tabChiTiet);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Location = new Point(0, 72);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(14, 6);
            tabMain.Size = new Size(1200, 678);

            // 
            // tabThietLapNhanh
            // 
            tabThietLapNhanh.BackColor = Color.FromArgb(248, 250, 252);
            tabThietLapNhanh.Controls.Add(tlpQuick);
            tabThietLapNhanh.Controls.Add(pnlQuickFooter);
            tabThietLapNhanh.Name = "tabThietLapNhanh";
            tabThietLapNhanh.Padding = new Padding(12);
            tabThietLapNhanh.Text = "Thiết lập nhanh hệ thống";

            tlpQuick.ColumnCount = 2;
            tlpQuick.Dock = DockStyle.Fill;
            tlpQuick.Name = "tlpQuick";
            tlpQuick.RowCount = 2;
            tlpQuick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpQuick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpQuick.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tlpQuick.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));

            grpWeb.BackColor = Color.White;
            grpWeb.Dock = DockStyle.Fill;
            grpWeb.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpWeb.ForeColor = Color.FromArgb(37, 99, 235);
            grpWeb.Margin = new Padding(0, 0, 8, 8);
            grpWeb.Name = "grpWeb";
            grpWeb.Text = "1. Cấu hình Website & Thông tin hệ thống (Web / Chung)";

            lblTenWebsite.AutoSize = true;
            lblTenWebsite.Font = new Font("Segoe UI", 9.5F);
            lblTenWebsite.ForeColor = Color.Black;
            lblTenWebsite.Location = new Point(18, 36);
            lblTenWebsite.Text = "Tên Website:";

            txtTenWebsite.Font = new Font("Segoe UI", 9.5F);
            txtTenWebsite.Location = new Point(175, 32);
            txtTenWebsite.Name = "txtTenWebsite";
            txtTenWebsite.Size = new Size(370, 27);

            lblMoTaWebsite.AutoSize = true;
            lblMoTaWebsite.Font = new Font("Segoe UI", 9.5F);
            lblMoTaWebsite.ForeColor = Color.Black;
            lblMoTaWebsite.Location = new Point(18, 76);
            lblMoTaWebsite.Text = "Mô tả / Slogan:";

            txtMoTaWebsite.Font = new Font("Segoe UI", 9.5F);
            txtMoTaWebsite.Location = new Point(175, 72);
            txtMoTaWebsite.Name = "txtMoTaWebsite";
            txtMoTaWebsite.Size = new Size(370, 27);

            lblEmailLienHe.AutoSize = true;
            lblEmailLienHe.Font = new Font("Segoe UI", 9.5F);
            lblEmailLienHe.ForeColor = Color.Black;
            lblEmailLienHe.Location = new Point(18, 116);
            lblEmailLienHe.Text = "Email liên hệ:";

            txtEmailLienHe.Font = new Font("Segoe UI", 9.5F);
            txtEmailLienHe.Location = new Point(175, 112);
            txtEmailLienHe.Name = "txtEmailLienHe";
            txtEmailLienHe.Size = new Size(370, 27);

            lblSoTruyenTrang.AutoSize = true;
            lblSoTruyenTrang.Font = new Font("Segoe UI", 9.5F);
            lblSoTruyenTrang.ForeColor = Color.Black;
            lblSoTruyenTrang.Location = new Point(18, 156);
            lblSoTruyenTrang.Text = "Số truyện / trang:";

            numSoTruyenTrang.Font = new Font("Segoe UI", 9.5F);
            numSoTruyenTrang.Location = new Point(175, 152);
            numSoTruyenTrang.Maximum = 100;
            numSoTruyenTrang.Minimum = 5;
            numSoTruyenTrang.Name = "numSoTruyenTrang";
            numSoTruyenTrang.Size = new Size(110, 27);
            numSoTruyenTrang.Value = 20;

            grpWeb.Controls.Add(lblTenWebsite);
            grpWeb.Controls.Add(txtTenWebsite);
            grpWeb.Controls.Add(lblMoTaWebsite);
            grpWeb.Controls.Add(txtMoTaWebsite);
            grpWeb.Controls.Add(lblEmailLienHe);
            grpWeb.Controls.Add(txtEmailLienHe);
            grpWeb.Controls.Add(lblSoTruyenTrang);
            grpWeb.Controls.Add(numSoTruyenTrang);

            grpGioiHan.BackColor = Color.White;
            grpGioiHan.Dock = DockStyle.Fill;
            grpGioiHan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpGioiHan.ForeColor = Color.FromArgb(217, 119, 6);
            grpGioiHan.Margin = new Padding(8, 0, 0, 8);
            grpGioiHan.Name = "grpGioiHan";
            grpGioiHan.Text = "2. Giới hạn đăng chương & Tác phẩm (Giới Hạn)";

            lblGioiHanChuong.AutoSize = true;
            lblGioiHanChuong.Font = new Font("Segoe UI", 9.5F);
            lblGioiHanChuong.ForeColor = Color.Black;
            lblGioiHanChuong.Location = new Point(18, 42);
            lblGioiHanChuong.Text = "Số chương tối đa / ngày (mỗi tác giả):";

            numGioiHanChuong.Font = new Font("Segoe UI", 9.5F);
            numGioiHanChuong.Location = new Point(310, 38);
            numGioiHanChuong.Maximum = 500;
            numGioiHanChuong.Minimum = 1;
            numGioiHanChuong.Name = "numGioiHanChuong";
            numGioiHanChuong.Size = new Size(110, 27);
            numGioiHanChuong.Value = 10;

            lblDoDaiToiThieu.AutoSize = true;
            lblDoDaiToiThieu.Font = new Font("Segoe UI", 9.5F);
            lblDoDaiToiThieu.ForeColor = Color.Black;
            lblDoDaiToiThieu.Location = new Point(18, 92);
            lblDoDaiToiThieu.Text = "Độ dài tối thiểu mỗi chương (ký tự):";

            numDoDaiToiThieu.Font = new Font("Segoe UI", 9.5F);
            numDoDaiToiThieu.Increment = 100;
            numDoDaiToiThieu.Location = new Point(310, 88);
            numDoDaiToiThieu.Maximum = 10000;
            numDoDaiToiThieu.Minimum = 50;
            numDoDaiToiThieu.Name = "numDoDaiToiThieu";
            numDoDaiToiThieu.Size = new Size(110, 27);
            numDoDaiToiThieu.Value = 500;

            lblKichThuocAnh.AutoSize = true;
            lblKichThuocAnh.Font = new Font("Segoe UI", 9.5F);
            lblKichThuocAnh.ForeColor = Color.Black;
            lblKichThuocAnh.Location = new Point(18, 142);
            lblKichThuocAnh.Text = "Dung lượng ảnh bìa tối đa (MB):";

            numKichThuocAnh.Font = new Font("Segoe UI", 9.5F);
            numKichThuocAnh.Location = new Point(310, 138);
            numKichThuocAnh.Maximum = 20;
            numKichThuocAnh.Minimum = 1;
            numKichThuocAnh.Name = "numKichThuocAnh";
            numKichThuocAnh.Size = new Size(110, 27);
            numKichThuocAnh.Value = 5;

            grpGioiHan.Controls.Add(lblGioiHanChuong);
            grpGioiHan.Controls.Add(numGioiHanChuong);
            grpGioiHan.Controls.Add(lblDoDaiToiThieu);
            grpGioiHan.Controls.Add(numDoDaiToiThieu);
            grpGioiHan.Controls.Add(lblKichThuocAnh);
            grpGioiHan.Controls.Add(numKichThuocAnh);

            grpQuyDinh.BackColor = Color.White;
            grpQuyDinh.Dock = DockStyle.Fill;
            grpQuyDinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpQuyDinh.ForeColor = Color.FromArgb(124, 58, 237);
            grpQuyDinh.Margin = new Padding(0, 8, 8, 0);
            grpQuyDinh.Name = "grpQuyDinh";
            grpQuyDinh.Text = "3. Quy định nội dung & Kiểm duyệt (Quy Định)";

            chkKiemDuyetTruoc.AutoSize = true;
            chkKiemDuyetTruoc.Checked = true;
            chkKiemDuyetTruoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkKiemDuyetTruoc.ForeColor = Color.Black;
            chkKiemDuyetTruoc.Location = new Point(18, 34);
            chkKiemDuyetTruoc.Name = "chkKiemDuyetTruoc";
            chkKiemDuyetTruoc.Text = "Bắt buộc Admin kiểm duyệt truyện mới trước khi hiển thị";

            lblTuKhoaCam.AutoSize = true;
            lblTuKhoaCam.Font = new Font("Segoe UI", 9.5F);
            lblTuKhoaCam.ForeColor = Color.Black;
            lblTuKhoaCam.Location = new Point(18, 68);
            lblTuKhoaCam.Text = "Từ khóa cấm (cách nhau dấu phẩy):";

            txtTuKhoaCam.Font = new Font("Segoe UI", 9.5F);
            txtTuKhoaCam.Location = new Point(18, 92);
            txtTuKhoaCam.Multiline = true;
            txtTuKhoaCam.Name = "txtTuKhoaCam";
            txtTuKhoaCam.ScrollBars = ScrollBars.Vertical;
            txtTuKhoaCam.Size = new Size(530, 52);

            lblNoiDungQuyDinh.AutoSize = true;
            lblNoiDungQuyDinh.Font = new Font("Segoe UI", 9.5F);
            lblNoiDungQuyDinh.ForeColor = Color.Black;
            lblNoiDungQuyDinh.Location = new Point(18, 152);
            lblNoiDungQuyDinh.Text = "Quy định chung khi sáng tác & bình luận:";

            txtNoiDungQuyDinh.Font = new Font("Segoe UI", 9.5F);
            txtNoiDungQuyDinh.Location = new Point(18, 176);
            txtNoiDungQuyDinh.Multiline = true;
            txtNoiDungQuyDinh.Name = "txtNoiDungQuyDinh";
            txtNoiDungQuyDinh.ScrollBars = ScrollBars.Vertical;
            txtNoiDungQuyDinh.Size = new Size(530, 74);

            grpQuyDinh.Controls.Add(chkKiemDuyetTruoc);
            grpQuyDinh.Controls.Add(lblTuKhoaCam);
            grpQuyDinh.Controls.Add(txtTuKhoaCam);
            grpQuyDinh.Controls.Add(lblNoiDungQuyDinh);
            grpQuyDinh.Controls.Add(txtNoiDungQuyDinh);

            grpTrangThai.BackColor = Color.White;
            grpTrangThai.Dock = DockStyle.Fill;
            grpTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
            grpTrangThai.Margin = new Padding(8, 8, 0, 0);
            grpTrangThai.Name = "grpTrangThai";
            grpTrangThai.Text = "4. Thiết lập trạng thái hoạt động hệ thống (Trạng Thái)";

            lblTrangThaiHT.AutoSize = true;
            lblTrangThaiHT.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiHT.ForeColor = Color.Black;
            lblTrangThaiHT.Location = new Point(18, 40);
            lblTrangThaiHT.Text = "Trạng thái hệ thống:";

            cboTrangThaiHT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiHT.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            cboTrangThaiHT.Items.AddRange(new object[] { "HoatDong", "BaoTri", "TamNgung" });
            cboTrangThaiHT.Location = new Point(175, 36);
            cboTrangThaiHT.Name = "cboTrangThaiHT";
            cboTrangThaiHT.Size = new Size(210, 27);

            chkChoPhepDangKy.AutoSize = true;
            chkChoPhepDangKy.Checked = true;
            chkChoPhepDangKy.Font = new Font("Segoe UI", 9.5F);
            chkChoPhepDangKy.ForeColor = Color.Black;
            chkChoPhepDangKy.Location = new Point(18, 82);
            chkChoPhepDangKy.Name = "chkChoPhepDangKy";
            chkChoPhepDangKy.Text = "Cho phép độc giả / tác giả đăng ký tài khoản mới";

            chkChoPhepBinhLuan.AutoSize = true;
            chkChoPhepBinhLuan.Checked = true;
            chkChoPhepBinhLuan.Font = new Font("Segoe UI", 9.5F);
            chkChoPhepBinhLuan.ForeColor = Color.Black;
            chkChoPhepBinhLuan.Location = new Point(18, 114);
            chkChoPhepBinhLuan.Name = "chkChoPhepBinhLuan";
            chkChoPhepBinhLuan.Text = "Cho phép người dùng gửi bình luận dưới truyện & chương";

            lblThongBaoBaoTri.AutoSize = true;
            lblThongBaoBaoTri.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoBaoTri.ForeColor = Color.Black;
            lblThongBaoBaoTri.Location = new Point(18, 152);
            lblThongBaoBaoTri.Text = "Nội dung thông báo khi bảo trì:";

            txtThongBaoBaoTri.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoBaoTri.Location = new Point(18, 176);
            txtThongBaoBaoTri.Multiline = true;
            txtThongBaoBaoTri.Name = "txtThongBaoBaoTri";
            txtThongBaoBaoTri.ScrollBars = ScrollBars.Vertical;
            txtThongBaoBaoTri.Size = new Size(530, 74);

            grpTrangThai.Controls.Add(lblTrangThaiHT);
            grpTrangThai.Controls.Add(cboTrangThaiHT);
            grpTrangThai.Controls.Add(chkChoPhepDangKy);
            grpTrangThai.Controls.Add(chkChoPhepBinhLuan);
            grpTrangThai.Controls.Add(lblThongBaoBaoTri);
            grpTrangThai.Controls.Add(txtThongBaoBaoTri);

            tlpQuick.Controls.Add(grpWeb, 0, 0);
            tlpQuick.Controls.Add(grpGioiHan, 1, 0);
            tlpQuick.Controls.Add(grpQuyDinh, 0, 1);
            tlpQuick.Controls.Add(grpTrangThai, 1, 1);

            pnlQuickFooter.BackColor = Color.FromArgb(241, 245, 249);
            pnlQuickFooter.Controls.Add(lblAdminNhanh);
            pnlQuickFooter.Controls.Add(cboAdminNhanh);
            pnlQuickFooter.Controls.Add(btnLuuNhanh);
            pnlQuickFooter.Dock = DockStyle.Bottom;
            pnlQuickFooter.Name = "pnlQuickFooter";
            pnlQuickFooter.Size = new Size(1168, 56);

            lblAdminNhanh.AutoSize = true;
            lblAdminNhanh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAdminNhanh.Location = new Point(12, 18);
            lblAdminNhanh.Text = "Admin cập nhật:";

            cboAdminNhanh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdminNhanh.Font = new Font("Segoe UI", 9.5F);
            cboAdminNhanh.Location = new Point(135, 14);
            cboAdminNhanh.Name = "cboAdminNhanh";
            cboAdminNhanh.Size = new Size(280, 27);

            btnLuuNhanh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuuNhanh.BackColor = Color.FromArgb(22, 163, 74);
            btnLuuNhanh.FlatAppearance.BorderSize = 0;
            btnLuuNhanh.FlatStyle = FlatStyle.Flat;
            btnLuuNhanh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuuNhanh.ForeColor = Color.White;
            btnLuuNhanh.Location = new Point(955, 9);
            btnLuuNhanh.Name = "btnLuuNhanh";
            btnLuuNhanh.Size = new Size(200, 38);
            btnLuuNhanh.Text = "Lưu thiết lập nhanh";
            btnLuuNhanh.Cursor = Cursors.Hand;
            btnLuuNhanh.Click += btnLuuNhanh_Click;

            // 
            // tabChiTiet
            // 
            tabChiTiet.BackColor = Color.FromArgb(248, 250, 252);
            tabChiTiet.Controls.Add(dgvCauHinh);
            tabChiTiet.Controls.Add(pnlSearch);
            tabChiTiet.Controls.Add(grpCauHinhDetail);
            tabChiTiet.Name = "tabChiTiet";
            tabChiTiet.Padding = new Padding(12);
            tabChiTiet.Text = "Danh sách cấu hình chi tiết (CRUD)";

            grpCauHinhDetail.BackColor = Color.White;
            grpCauHinhDetail.Dock = DockStyle.Top;
            grpCauHinhDetail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpCauHinhDetail.ForeColor = Color.FromArgb(30, 41, 59);
            grpCauHinhDetail.Name = "grpCauHinhDetail";
            grpCauHinhDetail.Size = new Size(1168, 215);
            grpCauHinhDetail.TabStop = false;
            grpCauHinhDetail.Text = "Chi tiết tham số cấu hình (Bảng CauHinh)";

            lblMaCauHinh.AutoSize = true;
            lblMaCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblMaCauHinh.Location = new Point(18, 34);
            lblMaCauHinh.Text = "Mã CH:";

            txtMaCauHinh.BackColor = Color.FromArgb(241, 245, 249);
            txtMaCauHinh.Font = new Font("Segoe UI", 9.5F);
            txtMaCauHinh.Location = new Point(125, 30);
            txtMaCauHinh.Name = "txtMaCauHinh";
            txtMaCauHinh.ReadOnly = true;
            txtMaCauHinh.Size = new Size(85, 27);

            lblTenCauHinh.AutoSize = true;
            lblTenCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblTenCauHinh.Location = new Point(228, 34);
            lblTenCauHinh.Text = "Tên cấu hình (*):";

            txtTenCauHinh.Font = new Font("Segoe UI", 9.5F);
            txtTenCauHinh.Location = new Point(345, 30);
            txtTenCauHinh.Name = "txtTenCauHinh";
            txtTenCauHinh.Size = new Size(280, 27);

            lblNhomCauHinh.AutoSize = true;
            lblNhomCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblNhomCauHinh.Location = new Point(645, 34);
            lblNhomCauHinh.Text = "Nhóm cấu hình:";

            cboNhomCauHinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhomCauHinh.Font = new Font("Segoe UI", 9.5F);
            cboNhomCauHinh.Items.AddRange(new object[] { "Chung", "Web", "Giới Hạn", "Quy Định", "Trạng Thái" });
            cboNhomCauHinh.Location = new Point(755, 30);
            cboNhomCauHinh.Name = "cboNhomCauHinh";
            cboNhomCauHinh.Size = new Size(155, 27);

            lblAdminChiTiet.AutoSize = true;
            lblAdminChiTiet.Font = new Font("Segoe UI", 9.5F);
            lblAdminChiTiet.Location = new Point(925, 34);
            lblAdminChiTiet.Text = "Admin:";

            cboAdminChiTiet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdminChiTiet.Font = new Font("Segoe UI", 9.5F);
            cboAdminChiTiet.Location = new Point(980, 30);
            cboAdminChiTiet.Name = "cboAdminChiTiet";
            cboAdminChiTiet.Size = new Size(170, 27);

            lblThietLap.AutoSize = true;
            lblThietLap.Font = new Font("Segoe UI", 9.5F);
            lblThietLap.Location = new Point(18, 74);
            lblThietLap.Text = "Giá trị thiết lập:";

            txtThietLap.Font = new Font("Segoe UI", 9.5F);
            txtThietLap.Location = new Point(125, 70);
            txtThietLap.Multiline = true;
            txtThietLap.Name = "txtThietLap";
            txtThietLap.ScrollBars = ScrollBars.Vertical;
            txtThietLap.Size = new Size(500, 74);

            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.Location = new Point(645, 74);
            lblMoTa.Text = "Mô tả:";

            txtMoTa.Font = new Font("Segoe UI", 9.5F);
            txtMoTa.Location = new Point(700, 70);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(450, 74);

            btnThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(125, 162);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(135, 36);
            btnThem.Text = "+ Thêm cấu hình";
            btnThem.Cursor = Cursors.Hand;
            btnThem.Click += btnThem_Click;

            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(270, 162);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(115, 36);
            btnSua.Text = "Cập nhật";
            btnSua.Cursor = Cursors.Hand;
            btnSua.Click += btnSua_Click;

            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(395, 162);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(95, 36);
            btnXoa.Text = "Xóa";
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.Click += btnXoa_Click;

            btnMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnMoi.FlatAppearance.BorderSize = 0;
            btnMoi.FlatStyle = FlatStyle.Flat;
            btnMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMoi.ForeColor = Color.White;
            btnMoi.Location = new Point(500, 162);
            btnMoi.Name = "btnMoi";
            btnMoi.Size = new Size(110, 36);
            btnMoi.Text = "Nhập mới";
            btnMoi.Cursor = Cursors.Hand;
            btnMoi.Click += btnMoi_Click;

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

            pnlSearch.BackColor = Color.FromArgb(241, 245, 249);
            pnlSearch.Controls.Add(lblTimKiem);
            pnlSearch.Controls.Add(txtTimKiem);
            pnlSearch.Controls.Add(lblLocNhom);
            pnlSearch.Controls.Add(cboLocNhom);
            pnlSearch.Controls.Add(btnLamMoi);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1168, 48);

            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F);
            lblTimKiem.Location = new Point(10, 14);
            lblTimKiem.Text = "Tìm tên / mô tả:";

            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(125, 10);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(270, 27);
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            lblLocNhom.AutoSize = true;
            lblLocNhom.Font = new Font("Segoe UI", 9.5F);
            lblLocNhom.Location = new Point(415, 14);
            lblLocNhom.Text = "Nhóm cấu hình:";

            cboLocNhom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocNhom.Font = new Font("Segoe UI", 9.5F);
            cboLocNhom.Items.AddRange(new object[] { "Tất cả", "Chung", "Web", "Giới Hạn", "Quy Định", "Trạng Thái" });
            cboLocNhom.Location = new Point(525, 10);
            cboLocNhom.Name = "cboLocNhom";
            cboLocNhom.Size = new Size(165, 27);
            cboLocNhom.SelectedIndexChanged += cboLocNhom_SelectedIndexChanged;

            btnLamMoi.BackColor = Color.FromArgb(37, 99, 235);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(710, 9);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(95, 29);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvCauHinh.AllowUserToAddRows = false;
            dgvCauHinh.AllowUserToDeleteRows = false;
            dgvCauHinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCauHinh.BackgroundColor = Color.White;
            dgvCauHinh.BorderStyle = BorderStyle.FixedSingle;
            dgvCauHinh.ColumnHeadersHeight = 36;
            dgvCauHinh.Dock = DockStyle.Fill;
            dgvCauHinh.MultiSelect = false;
            dgvCauHinh.Name = "dgvCauHinh";
            dgvCauHinh.ReadOnly = true;
            dgvCauHinh.RowHeadersVisible = false;
            dgvCauHinh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCauHinh.SelectionChanged += dgvCauHinh_SelectionChanged;

            // 
            // frmQuanLyCauHinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1080, 680);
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
            grpCauHinhDetail.ResumeLayout(false);
            grpCauHinhDetail.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCauHinh).EndInit();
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
