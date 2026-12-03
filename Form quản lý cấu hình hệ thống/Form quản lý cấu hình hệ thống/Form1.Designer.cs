using System.Drawing;
using System.Windows.Forms;

namespace Form_quản_lý_cấu_hình_hệ_thống
{
    partial class Form1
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();

            pnlHeader = new Panel();
            btnLamMoiHeThong = new Button();
            btnKhoiTaoMacDinh = new Button();
            lblTrangThaiCSDL = new Label();
            lblSubHeader = new Label();
            lblMainHeader = new Label();

            tabMain = new TabControl();
            tpThietLapNhanh = new TabPage();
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

            tpChiTiet = new TabPage();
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

            pnlSearch = new Panel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocNhom = new Label();
            cboLocNhom = new ComboBox();
            btnTimKiem = new Button();
            dgvCauHinh = new DataGridView();

            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tpThietLapNhanh.SuspendLayout();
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
            tpChiTiet.SuspendLayout();
            grpCauHinhDetail.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCauHinh).BeginInit();
            SuspendLayout();

            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(30, 41, 59);
            headerStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.White;
            headerStyle.WrapMode = DataGridViewTriState.True;

            cellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = Color.White;
            cellStyle.Font = new Font("Segoe UI", 9.5F);
            cellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            cellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            cellStyle.SelectionForeColor = Color.Black;

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(btnLamMoiHeThong);
            pnlHeader.Controls.Add(btnKhoiTaoMacDinh);
            pnlHeader.Controls.Add(lblTrangThaiCSDL);
            pnlHeader.Controls.Add(lblSubHeader);
            pnlHeader.Controls.Add(lblMainHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1390, 96);
            pnlHeader.TabIndex = 0;

            lblMainHeader.AutoSize = true;
            lblMainHeader.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblMainHeader.ForeColor = Color.White;
            lblMainHeader.Location = new Point(21, 16);
            lblMainHeader.Name = "lblMainHeader";
            lblMainHeader.Text = "QUẢN LÝ CẤU HÌNH HỆ THỐNG";

            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9F);
            lblSubHeader.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubHeader.Location = new Point(23, 59);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Text = "Đọc Giả Toàn Trí • Cấu hình website, thông tin hệ thống, giới hạn đăng chương, quy định nội dung & trạng thái";

            lblTrangThaiCSDL.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTrangThaiCSDL.AutoSize = true;
            lblTrangThaiCSDL.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
            lblTrangThaiCSDL.Location = new Point(825, 36);
            lblTrangThaiCSDL.Name = "lblTrangThaiCSDL";
            lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";

            btnKhoiTaoMacDinh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKhoiTaoMacDinh.BackColor = Color.FromArgb(217, 119, 6);
            btnKhoiTaoMacDinh.Cursor = Cursors.Hand;
            btnKhoiTaoMacDinh.FlatAppearance.BorderSize = 0;
            btnKhoiTaoMacDinh.FlatStyle = FlatStyle.Flat;
            btnKhoiTaoMacDinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKhoiTaoMacDinh.ForeColor = Color.White;
            btnKhoiTaoMacDinh.Location = new Point(1080, 24);
            btnKhoiTaoMacDinh.Name = "btnKhoiTaoMacDinh";
            btnKhoiTaoMacDinh.Size = new Size(168, 48);
            btnKhoiTaoMacDinh.Text = "Khôi phục mặc định";
            btnKhoiTaoMacDinh.UseVisualStyleBackColor = false;

            btnLamMoiHeThong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoiHeThong.BackColor = Color.FromArgb(37, 99, 235);
            btnLamMoiHeThong.Cursor = Cursors.Hand;
            btnLamMoiHeThong.FlatAppearance.BorderSize = 0;
            btnLamMoiHeThong.FlatStyle = FlatStyle.Flat;
            btnLamMoiHeThong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoiHeThong.ForeColor = Color.White;
            btnLamMoiHeThong.Location = new Point(1260, 24);
            btnLamMoiHeThong.Name = "btnLamMoiHeThong";
            btnLamMoiHeThong.Size = new Size(110, 48);
            btnLamMoiHeThong.Text = "Làm mới";
            btnLamMoiHeThong.UseVisualStyleBackColor = false;

            // tabMain
            tabMain.Controls.Add(tpThietLapNhanh);
            tabMain.Controls.Add(tpChiTiet);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabMain.ItemSize = new Size(270, 34);
            tabMain.Location = new Point(0, 96);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1390, 724);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.TabIndex = 1;

            // tpThietLapNhanh
            tpThietLapNhanh.BackColor = Color.FromArgb(248, 250, 252);
            tpThietLapNhanh.Controls.Add(tlpQuick);
            tpThietLapNhanh.Controls.Add(pnlQuickFooter);
            tpThietLapNhanh.Name = "tpThietLapNhanh";
            tpThietLapNhanh.Padding = new Padding(14, 16, 14, 16);
            tpThietLapNhanh.Text = "Thiết lập nhanh hệ thống";

            tlpQuick.ColumnCount = 2;
            tlpQuick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpQuick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpQuick.Controls.Add(grpWeb, 0, 0);
            tlpQuick.Controls.Add(grpGioiHan, 1, 0);
            tlpQuick.Controls.Add(grpQuyDinh, 0, 1);
            tlpQuick.Controls.Add(grpTrangThai, 1, 1);
            tlpQuick.Dock = DockStyle.Fill;
            tlpQuick.Name = "tlpQuick";
            tlpQuick.RowCount = 2;
            tlpQuick.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
            tlpQuick.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));

            // grpWeb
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
            grpWeb.Margin = new Padding(0, 0, 8, 8);
            grpWeb.Name = "grpWeb";
            grpWeb.Text = "1. Cấu hình Website & Thông tin hệ thống (Web / Chung)";

            lblTenWebsite.AutoSize = true;
            lblTenWebsite.Font = new Font("Segoe UI", 9.5F);
            lblTenWebsite.ForeColor = Color.Black;
            lblTenWebsite.Location = new Point(21, 40);
            lblTenWebsite.Name = "lblTenWebsite";
            lblTenWebsite.Text = "Tên Website:";

            txtTenWebsite.Font = new Font("Segoe UI", 9.5F);
            txtTenWebsite.Location = new Point(178, 36);
            txtTenWebsite.Name = "txtTenWebsite";
            txtTenWebsite.Size = new Size(455, 29);

            lblMoTaWebsite.AutoSize = true;
            lblMoTaWebsite.Font = new Font("Segoe UI", 9.5F);
            lblMoTaWebsite.ForeColor = Color.Black;
            lblMoTaWebsite.Location = new Point(21, 84);
            lblMoTaWebsite.Name = "lblMoTaWebsite";
            lblMoTaWebsite.Text = "Mô tả / Slogan:";

            txtMoTaWebsite.Font = new Font("Segoe UI", 9.5F);
            txtMoTaWebsite.Location = new Point(178, 80);
            txtMoTaWebsite.Name = "txtMoTaWebsite";
            txtMoTaWebsite.Size = new Size(455, 29);

            lblEmailLienHe.AutoSize = true;
            lblEmailLienHe.Font = new Font("Segoe UI", 9.5F);
            lblEmailLienHe.ForeColor = Color.Black;
            lblEmailLienHe.Location = new Point(21, 128);
            lblEmailLienHe.Name = "lblEmailLienHe";
            lblEmailLienHe.Text = "Email liên hệ:";

            txtEmailLienHe.Font = new Font("Segoe UI", 9.5F);
            txtEmailLienHe.Location = new Point(178, 124);
            txtEmailLienHe.Name = "txtEmailLienHe";
            txtEmailLienHe.Size = new Size(455, 29);

            lblSoTruyenTrang.AutoSize = true;
            lblSoTruyenTrang.Font = new Font("Segoe UI", 9.5F);
            lblSoTruyenTrang.ForeColor = Color.Black;
            lblSoTruyenTrang.Location = new Point(21, 172);
            lblSoTruyenTrang.Name = "lblSoTruyenTrang";
            lblSoTruyenTrang.Text = "Số truyện / trang:";

            numSoTruyenTrang.Font = new Font("Segoe UI", 9.5F);
            numSoTruyenTrang.Location = new Point(178, 168);
            numSoTruyenTrang.Maximum = 100;
            numSoTruyenTrang.Minimum = 5;
            numSoTruyenTrang.Name = "numSoTruyenTrang";
            numSoTruyenTrang.Size = new Size(120, 29);
            numSoTruyenTrang.Value = 20;

            // grpGioiHan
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
            grpGioiHan.Margin = new Padding(8, 0, 0, 8);
            grpGioiHan.Name = "grpGioiHan";
            grpGioiHan.Text = "2. Giới hạn đăng chương & Tác phẩm (Giới Hạn)";

            lblGioiHanChuong.AutoSize = true;
            lblGioiHanChuong.Font = new Font("Segoe UI", 9.5F);
            lblGioiHanChuong.ForeColor = Color.Black;
            lblGioiHanChuong.Location = new Point(21, 46);
            lblGioiHanChuong.Name = "lblGioiHanChuong";
            lblGioiHanChuong.Text = "Số chương tối đa / ngày (mỗi tác giả):";

            numGioiHanChuong.Font = new Font("Segoe UI", 9.5F);
            numGioiHanChuong.Location = new Point(340, 42);
            numGioiHanChuong.Maximum = 500;
            numGioiHanChuong.Minimum = 1;
            numGioiHanChuong.Name = "numGioiHanChuong";
            numGioiHanChuong.Size = new Size(125, 29);
            numGioiHanChuong.Value = 10;

            lblDoDaiToiThieu.AutoSize = true;
            lblDoDaiToiThieu.Font = new Font("Segoe UI", 9.5F);
            lblDoDaiToiThieu.ForeColor = Color.Black;
            lblDoDaiToiThieu.Location = new Point(21, 98);
            lblDoDaiToiThieu.Name = "lblDoDaiToiThieu";
            lblDoDaiToiThieu.Text = "Độ dài tối thiểu mỗi chương (ký tự):";

            numDoDaiToiThieu.Font = new Font("Segoe UI", 9.5F);
            numDoDaiToiThieu.Increment = 100;
            numDoDaiToiThieu.Location = new Point(340, 94);
            numDoDaiToiThieu.Maximum = 10000;
            numDoDaiToiThieu.Minimum = 50;
            numDoDaiToiThieu.Name = "numDoDaiToiThieu";
            numDoDaiToiThieu.Size = new Size(125, 29);
            numDoDaiToiThieu.Value = 500;

            lblKichThuocAnh.AutoSize = true;
            lblKichThuocAnh.Font = new Font("Segoe UI", 9.5F);
            lblKichThuocAnh.ForeColor = Color.Black;
            lblKichThuocAnh.Location = new Point(21, 150);
            lblKichThuocAnh.Name = "lblKichThuocAnh";
            lblKichThuocAnh.Text = "Dung lượng ảnh bìa tối đa (MB):";

            numKichThuocAnh.Font = new Font("Segoe UI", 9.5F);
            numKichThuocAnh.Location = new Point(340, 146);
            numKichThuocAnh.Maximum = 20;
            numKichThuocAnh.Minimum = 1;
            numKichThuocAnh.Name = "numKichThuocAnh";
            numKichThuocAnh.Size = new Size(125, 29);
            numKichThuocAnh.Value = 5;

            // grpQuyDinh
            grpQuyDinh.BackColor = Color.White;
            grpQuyDinh.Controls.Add(chkKiemDuyetTruoc);
            grpQuyDinh.Controls.Add(lblTuKhoaCam);
            grpQuyDinh.Controls.Add(txtTuKhoaCam);
            grpQuyDinh.Controls.Add(lblNoiDungQuyDinh);
            grpQuyDinh.Controls.Add(txtNoiDungQuyDinh);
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
            chkKiemDuyetTruoc.Location = new Point(21, 36);
            chkKiemDuyetTruoc.Name = "chkKiemDuyetTruoc";
            chkKiemDuyetTruoc.Text = "Bắt buộc Admin kiểm duyệt truyện mới trước khi hiển thị";

            lblTuKhoaCam.AutoSize = true;
            lblTuKhoaCam.Font = new Font("Segoe UI", 9.5F);
            lblTuKhoaCam.ForeColor = Color.Black;
            lblTuKhoaCam.Location = new Point(21, 74);
            lblTuKhoaCam.Name = "lblTuKhoaCam";
            lblTuKhoaCam.Text = "Từ khóa cấm (cách nhau dấu phẩy):";

            txtTuKhoaCam.Font = new Font("Segoe UI", 9.5F);
            txtTuKhoaCam.Location = new Point(21, 98);
            txtTuKhoaCam.Multiline = true;
            txtTuKhoaCam.Name = "txtTuKhoaCam";
            txtTuKhoaCam.ScrollBars = ScrollBars.Vertical;
            txtTuKhoaCam.Size = new Size(612, 60);

            lblNoiDungQuyDinh.AutoSize = true;
            lblNoiDungQuyDinh.Font = new Font("Segoe UI", 9.5F);
            lblNoiDungQuyDinh.ForeColor = Color.Black;
            lblNoiDungQuyDinh.Location = new Point(21, 168);
            lblNoiDungQuyDinh.Name = "lblNoiDungQuyDinh";
            lblNoiDungQuyDinh.Text = "Quy định chung khi sáng tác & bình luận:";

            txtNoiDungQuyDinh.Font = new Font("Segoe UI", 9.5F);
            txtNoiDungQuyDinh.Location = new Point(21, 192);
            txtNoiDungQuyDinh.Multiline = true;
            txtNoiDungQuyDinh.Name = "txtNoiDungQuyDinh";
            txtNoiDungQuyDinh.ScrollBars = ScrollBars.Vertical;
            txtNoiDungQuyDinh.Size = new Size(612, 82);

            // grpTrangThai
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
            grpTrangThai.Margin = new Padding(8, 8, 0, 0);
            grpTrangThai.Name = "grpTrangThai";
            grpTrangThai.Text = "4. Thiết lập trạng thái hoạt động hệ thống (Trạng Thái)";

            lblTrangThaiHT.AutoSize = true;
            lblTrangThaiHT.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiHT.ForeColor = Color.Black;
            lblTrangThaiHT.Location = new Point(21, 40);
            lblTrangThaiHT.Name = "lblTrangThaiHT";
            lblTrangThaiHT.Text = "Trạng thái hệ thống:";

            cboTrangThaiHT.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiHT.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            cboTrangThaiHT.Items.AddRange(new object[] { "HoatDong", "BaoTri", "TamNgung" });
            cboTrangThaiHT.Location = new Point(190, 36);
            cboTrangThaiHT.Name = "cboTrangThaiHT";
            cboTrangThaiHT.Size = new Size(225, 29);

            chkChoPhepDangKy.AutoSize = true;
            chkChoPhepDangKy.Checked = true;
            chkChoPhepDangKy.Font = new Font("Segoe UI", 9.5F);
            chkChoPhepDangKy.ForeColor = Color.Black;
            chkChoPhepDangKy.Location = new Point(21, 86);
            chkChoPhepDangKy.Name = "chkChoPhepDangKy";
            chkChoPhepDangKy.Text = "Cho phép độc giả / tác giả đăng ký tài khoản mới";

            chkChoPhepBinhLuan.AutoSize = true;
            chkChoPhepBinhLuan.Checked = true;
            chkChoPhepBinhLuan.Font = new Font("Segoe UI", 9.5F);
            chkChoPhepBinhLuan.ForeColor = Color.Black;
            chkChoPhepBinhLuan.Location = new Point(21, 120);
            chkChoPhepBinhLuan.Name = "chkChoPhepBinhLuan";
            chkChoPhepBinhLuan.Text = "Cho phép người dùng gửi bình luận dưới truyện & chương";

            lblThongBaoBaoTri.AutoSize = true;
            lblThongBaoBaoTri.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoBaoTri.ForeColor = Color.Black;
            lblThongBaoBaoTri.Location = new Point(21, 168);
            lblThongBaoBaoTri.Name = "lblThongBaoBaoTri";
            lblThongBaoBaoTri.Text = "Nội dung thông báo khi bảo trì:";

            txtThongBaoBaoTri.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoBaoTri.Location = new Point(21, 192);
            txtThongBaoBaoTri.Multiline = true;
            txtThongBaoBaoTri.Name = "txtThongBaoBaoTri";
            txtThongBaoBaoTri.ScrollBars = ScrollBars.Vertical;
            txtThongBaoBaoTri.Size = new Size(612, 82);

            // pnlQuickFooter
            pnlQuickFooter.BackColor = Color.FromArgb(241, 245, 249);
            pnlQuickFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickFooter.Controls.Add(lblAdminNhanh);
            pnlQuickFooter.Controls.Add(cboAdminNhanh);
            pnlQuickFooter.Controls.Add(btnLuuNhanh);
            pnlQuickFooter.Dock = DockStyle.Bottom;
            pnlQuickFooter.Name = "pnlQuickFooter";
            pnlQuickFooter.Size = new Size(1354, 68);

            lblAdminNhanh.AutoSize = true;
            lblAdminNhanh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAdminNhanh.Location = new Point(18, 22);
            lblAdminNhanh.Name = "lblAdminNhanh";
            lblAdminNhanh.Text = "Admin cập nhật:";

            cboAdminNhanh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdminNhanh.Font = new Font("Segoe UI", 9.5F);
            cboAdminNhanh.Location = new Point(155, 18);
            cboAdminNhanh.Name = "cboAdminNhanh";
            cboAdminNhanh.Size = new Size(310, 29);

            btnLuuNhanh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuuNhanh.BackColor = Color.FromArgb(40, 167, 69);
            btnLuuNhanh.Cursor = Cursors.Hand;
            btnLuuNhanh.FlatAppearance.BorderSize = 0;
            btnLuuNhanh.FlatStyle = FlatStyle.Flat;
            btnLuuNhanh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuuNhanh.ForeColor = Color.White;
            btnLuuNhanh.Location = new Point(1115, 10);
            btnLuuNhanh.Name = "btnLuuNhanh";
            btnLuuNhanh.Size = new Size(220, 46);
            btnLuuNhanh.Text = "Lưu thiết lập nhanh";
            btnLuuNhanh.UseVisualStyleBackColor = false;

            // tpChiTiet
            tpChiTiet.BackColor = Color.White;
            tpChiTiet.Controls.Add(dgvCauHinh);
            tpChiTiet.Controls.Add(pnlSearch);
            tpChiTiet.Controls.Add(grpCauHinhDetail);
            tpChiTiet.Name = "tpChiTiet";
            tpChiTiet.Padding = new Padding(14, 16, 14, 16);
            tpChiTiet.Text = "Danh sách cấu hình chi tiết (CRUD)";

            // grpCauHinhDetail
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
            grpCauHinhDetail.Name = "grpCauHinhDetail";
            grpCauHinhDetail.Size = new Size(1354, 255);
            grpCauHinhDetail.TabStop = false;
            grpCauHinhDetail.Text = "Chi tiết tham số cấu hình (Bảng CauHinh)";

            lblMaCauHinh.AutoSize = true;
            lblMaCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblMaCauHinh.Location = new Point(21, 40);
            lblMaCauHinh.Name = "lblMaCauHinh";
            lblMaCauHinh.Text = "Mã CH:";

            txtMaCauHinh.BackColor = Color.WhiteSmoke;
            txtMaCauHinh.Font = new Font("Segoe UI", 9.5F);
            txtMaCauHinh.Location = new Point(140, 36);
            txtMaCauHinh.Name = "txtMaCauHinh";
            txtMaCauHinh.ReadOnly = true;
            txtMaCauHinh.Size = new Size(95, 29);

            lblTenCauHinh.AutoSize = true;
            lblTenCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblTenCauHinh.Location = new Point(255, 40);
            lblTenCauHinh.Name = "lblTenCauHinh";
            lblTenCauHinh.Text = "Tên cấu hình (*):";

            txtTenCauHinh.Font = new Font("Segoe UI", 9.5F);
            txtTenCauHinh.Location = new Point(382, 36);
            txtTenCauHinh.Name = "txtTenCauHinh";
            txtTenCauHinh.Size = new Size(300, 29);

            lblNhomCauHinh.AutoSize = true;
            lblNhomCauHinh.Font = new Font("Segoe UI", 9.5F);
            lblNhomCauHinh.Location = new Point(704, 40);
            lblNhomCauHinh.Name = "lblNhomCauHinh";
            lblNhomCauHinh.Text = "Nhóm cấu hình:";

            cboNhomCauHinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhomCauHinh.Font = new Font("Segoe UI", 9.5F);
            cboNhomCauHinh.Items.AddRange(new object[] { "Chung", "Web", "Giới Hạn", "Quy Định", "Trạng Thái" });
            cboNhomCauHinh.Location = new Point(826, 36);
            cboNhomCauHinh.Name = "cboNhomCauHinh";
            cboNhomCauHinh.Size = new Size(165, 29);

            lblAdminChiTiet.AutoSize = true;
            lblAdminChiTiet.Font = new Font("Segoe UI", 9.5F);
            lblAdminChiTiet.Location = new Point(1012, 40);
            lblAdminChiTiet.Name = "lblAdminChiTiet";
            lblAdminChiTiet.Text = "Admin:";

            cboAdminChiTiet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdminChiTiet.Font = new Font("Segoe UI", 9.5F);
            cboAdminChiTiet.Location = new Point(1074, 36);
            cboAdminChiTiet.Name = "cboAdminChiTiet";
            cboAdminChiTiet.Size = new Size(258, 29);

            lblThietLap.AutoSize = true;
            lblThietLap.Font = new Font("Segoe UI", 9.5F);
            lblThietLap.Location = new Point(21, 86);
            lblThietLap.Name = "lblThietLap";
            lblThietLap.Text = "Giá trị thiết lập:";

            txtThietLap.Font = new Font("Segoe UI", 9.5F);
            txtThietLap.Location = new Point(140, 82);
            txtThietLap.Multiline = true;
            txtThietLap.Name = "txtThietLap";
            txtThietLap.ScrollBars = ScrollBars.Vertical;
            txtThietLap.Size = new Size(542, 86);

            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.Location = new Point(704, 86);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Text = "Mô tả:";

            txtMoTa.Font = new Font("Segoe UI", 9.5F);
            txtMoTa.Location = new Point(772, 82);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(560, 86);

            btnThem.BackColor = Color.FromArgb(40, 167, 69);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(140, 186);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(155, 48);
            btnThem.Text = "+ Thêm cấu hình";
            btnThem.UseVisualStyleBackColor = false;

            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(309, 186);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(130, 48);
            btnSua.Text = "Cập nhật";
            btnSua.UseVisualStyleBackColor = false;

            btnXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(453, 186);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 48);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;

            btnMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnMoi.Cursor = Cursors.Hand;
            btnMoi.FlatAppearance.BorderSize = 0;
            btnMoi.FlatStyle = FlatStyle.Flat;
            btnMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMoi.ForeColor = Color.White;
            btnMoi.Location = new Point(582, 186);
            btnMoi.Name = "btnMoi";
            btnMoi.Size = new Size(130, 48);
            btnMoi.Text = "Nhập mới";
            btnMoi.UseVisualStyleBackColor = false;

            // pnlSearch
            pnlSearch.BackColor = Color.FromArgb(248, 250, 252);
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(lblTimKiem);
            pnlSearch.Controls.Add(txtTimKiem);
            pnlSearch.Controls.Add(lblLocNhom);
            pnlSearch.Controls.Add(cboLocNhom);
            pnlSearch.Controls.Add(btnTimKiem);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1354, 64);

            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F);
            lblTimKiem.Location = new Point(16, 20);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Text = "Tìm tên / mô tả:";

            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(140, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(285, 29);

            lblLocNhom.AutoSize = true;
            lblLocNhom.Font = new Font("Segoe UI", 9.5F);
            lblLocNhom.Location = new Point(448, 20);
            lblLocNhom.Name = "lblLocNhom";
            lblLocNhom.Text = "Nhóm cấu hình:";

            cboLocNhom.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocNhom.Font = new Font("Segoe UI", 9.5F);
            cboLocNhom.Items.AddRange(new object[] { "Tất cả", "Chung", "Web", "Giới Hạn", "Quy Định", "Trạng Thái" });
            cboLocNhom.Location = new Point(570, 16);
            cboLocNhom.Name = "cboLocNhom";
            cboLocNhom.Size = new Size(180, 29);

            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(772, 12);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(120, 40);
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;

            // dgvCauHinh
            dgvCauHinh.AllowUserToAddRows = false;
            dgvCauHinh.AllowUserToDeleteRows = false;
            dgvCauHinh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCauHinh.BackgroundColor = Color.White;
            dgvCauHinh.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCauHinh.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvCauHinh.ColumnHeadersHeight = 36;
            dgvCauHinh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCauHinh.DefaultCellStyle = cellStyle;
            dgvCauHinh.Dock = DockStyle.Fill;
            dgvCauHinh.EnableHeadersVisualStyles = false;
            dgvCauHinh.GridColor = Color.FromArgb(226, 232, 240);
            dgvCauHinh.MultiSelect = false;
            dgvCauHinh.Name = "dgvCauHinh";
            dgvCauHinh.ReadOnly = true;
            dgvCauHinh.RowHeadersVisible = false;
            dgvCauHinh.RowTemplate.Height = 30;
            dgvCauHinh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1390, 820);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1120, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Cấu hình hệ thống - Đọc Giả Toàn Trí";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tpThietLapNhanh.ResumeLayout(false);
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
            tpChiTiet.ResumeLayout(false);
            grpCauHinhDetail.ResumeLayout(false);
            grpCauHinhDetail.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCauHinh).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader = null!;
        private Button btnLamMoiHeThong = null!;
        private Button btnKhoiTaoMacDinh = null!;
        private Label lblTrangThaiCSDL = null!;
        private Label lblSubHeader = null!;
        private Label lblMainHeader = null!;

        private TabControl tabMain = null!;
        private TabPage tpThietLapNhanh = null!;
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

        private TabPage tpChiTiet = null!;
        private GroupBox grpCauHinhDetail = null!;
        private Label lblMaCauHinh = null!;
        private TextBox txtMaCauHinh = null!;
        private Label lblTenCauHinh = null!;
        private TextBox txtTenCauHinh = null!;
        private Label lblNhomCauHinh = null!;
        private ComboBox cboNhomCauHinh = null!;
        private Label lblAdminChiTiet = null!;
        private ComboBox cboAdminChiTiet = null!;
        private Label lblThietLap = null!;
        private TextBox txtThietLap = null!;
        private Label lblMoTa = null!;
        private TextBox txtMoTa = null!;
        private Button btnThem = null!;
        private Button btnSua = null!;
        private Button btnXoa = null!;
        private Button btnMoi = null!;

        private Panel pnlSearch = null!;
        private Label lblTimKiem = null!;
        private TextBox txtTimKiem = null!;
        private Label lblLocNhom = null!;
        private ComboBox cboLocNhom = null!;
        private Button btnTimKiem = null!;
        private DataGridView dgvCauHinh = null!;
    }
}
