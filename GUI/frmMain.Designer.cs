using System.Drawing;
using System.Windows.Forms;

namespace N7_D19_PM3.GUI
{
    partial class frmMain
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
            pnlHeader = new Panel();
            btnDangXuat = new Button();
            btnDangNhap = new Button();
            lblPhuDe = new Label();
            lblTieuDe = new Label();
            pnlTrangThaiAuth = new Panel();
            lblTrangThaiCSDL = new Label();
            lblTrangThaiDangNhap = new Label();
            pnlFooter = new Panel();
            lblHuongDan = new Label();
            pnlMainContent = new Panel();
            tlpNhomChucNang = new TableLayoutPanel();
            grpNoiDung = new GroupBox();
            btnKiemDuyetTruyen = new Button();
            btnQuanLyTheLoai = new Button();
            btnQuanLyChuong = new Button();
            btnQuanLyTruyen = new Button();
            lblMoTaNoiDung = new Label();
            grpNguoiDungViPham = new GroupBox();
            btnQuanLyBaoCaoViPham = new Button();
            btnXuLyBinhLuanViPham = new Button();
            btnQuanLyTacGia = new Button();
            btnQuanLyDocGia = new Button();
            lblMoTaNguoiDung = new Label();
            grpHeThong = new GroupBox();
            btnThongKeBaoCao = new Button();
            btnQuanLyCauHinh = new Button();
            btnBannerThongBao = new Button();
            lblMoTaHeThong = new Label();
            pnlHeader.SuspendLayout();
            pnlTrangThaiAuth.SuspendLayout();
            pnlFooter.SuspendLayout();
            pnlMainContent.SuspendLayout();
            tlpNhomChucNang.SuspendLayout();
            grpNoiDung.SuspendLayout();
            grpNguoiDungViPham.SuspendLayout();
            grpHeThong.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(15, 23, 42);
            pnlHeader.Controls.Add(btnDangXuat);
            pnlHeader.Controls.Add(btnDangNhap);
            pnlHeader.Controls.Add(lblPhuDe);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1240, 90);
            pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(24, 14);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(469, 37);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "HỆ THỐNG QUẢN TRỊ ĐỌC GIẢ TOÀN TRÍ";
            // 
            // lblPhuDe
            // 
            lblPhuDe.AutoSize = true;
            lblPhuDe.Font = new Font("Segoe UI", 9.5F);
            lblPhuDe.ForeColor = Color.FromArgb(148, 163, 184);
            lblPhuDe.Location = new Point(26, 52);
            lblPhuDe.Name = "lblPhuDe";
            lblPhuDe.Size = new Size(478, 21);
            lblPhuDe.TabIndex = 1;
            lblPhuDe.Text = "Trang chủ điều hướng các phân hệ quản trị • Yêu cầu xác thực Admin";
            // 
            // btnDangNhap
            // 
            btnDangNhap.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangNhap.BackColor = Color.FromArgb(37, 99, 235);
            btnDangNhap.Cursor = Cursors.Hand;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(906, 24);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(172, 42);
            btnDangNhap.TabIndex = 2;
            btnDangNhap.Text = "Đăng nhập Admin";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDangXuat.BackColor = Color.FromArgb(185, 28, 28);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.Enabled = false;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(1088, 24);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(128, 42);
            btnDangXuat.TabIndex = 3;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // pnlTrangThaiAuth
            // 
            pnlTrangThaiAuth.BackColor = Color.FromArgb(254, 242, 242);
            pnlTrangThaiAuth.BorderStyle = BorderStyle.FixedSingle;
            pnlTrangThaiAuth.Controls.Add(lblTrangThaiCSDL);
            pnlTrangThaiAuth.Controls.Add(lblTrangThaiDangNhap);
            pnlTrangThaiAuth.Dock = DockStyle.Top;
            pnlTrangThaiAuth.Location = new Point(0, 90);
            pnlTrangThaiAuth.Name = "pnlTrangThaiAuth";
            pnlTrangThaiAuth.Size = new Size(1240, 50);
            pnlTrangThaiAuth.TabIndex = 1;
            // 
            // lblTrangThaiDangNhap
            // 
            lblTrangThaiDangNhap.AutoSize = true;
            lblTrangThaiDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTrangThaiDangNhap.ForeColor = Color.FromArgb(185, 28, 28);
            lblTrangThaiDangNhap.Location = new Point(24, 13);
            lblTrangThaiDangNhap.Name = "lblTrangThaiDangNhap";
            lblTrangThaiDangNhap.Size = new Size(572, 23);
            lblTrangThaiDangNhap.TabIndex = 0;
            lblTrangThaiDangNhap.Text = "Trạng thái: Chưa đăng nhập Admin — Toàn bộ 11 chức năng đang bị khóa";
            // 
            // lblTrangThaiCSDL
            // 
            lblTrangThaiCSDL.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTrangThaiCSDL.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrangThaiCSDL.ForeColor = Color.FromArgb(100, 116, 139);
            lblTrangThaiCSDL.Location = new Point(926, 14);
            lblTrangThaiCSDL.Name = "lblTrangThaiCSDL";
            lblTrangThaiCSDL.Size = new Size(288, 21);
            lblTrangThaiCSDL.TabIndex = 1;
            lblTrangThaiCSDL.Text = "• Đang kiểm tra kết nối CSDL...";
            lblTrangThaiCSDL.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.BorderStyle = BorderStyle.FixedSingle;
            pnlFooter.Controls.Add(lblHuongDan);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 698);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(1240, 42);
            pnlFooter.TabIndex = 2;
            // 
            // lblHuongDan
            // 
            lblHuongDan.AutoSize = true;
            lblHuongDan.Font = new Font("Segoe UI", 9F);
            lblHuongDan.ForeColor = Color.FromArgb(100, 116, 139);
            lblHuongDan.Location = new Point(24, 10);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(680, 20);
            lblHuongDan.TabIndex = 0;
            lblHuongDan.Text = "Lưu ý: Toàn bộ các form quản lý chỉ mở được sau khi đăng nhập Admin. Khi đăng xuất, các form con đang mở sẽ tự động đóng.";
            // 
            // pnlMainContent
            // 
            pnlMainContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlMainContent.Controls.Add(tlpNhomChucNang);
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(0, 140);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Padding = new Padding(24, 20, 24, 20);
            pnlMainContent.Size = new Size(1240, 558);
            pnlMainContent.TabIndex = 3;
            // 
            // tlpNhomChucNang
            // 
            tlpNhomChucNang.ColumnCount = 3;
            tlpNhomChucNang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpNhomChucNang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpNhomChucNang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33334F));
            tlpNhomChucNang.Controls.Add(grpNoiDung, 0, 0);
            tlpNhomChucNang.Controls.Add(grpNguoiDungViPham, 1, 0);
            tlpNhomChucNang.Controls.Add(grpHeThong, 2, 0);
            tlpNhomChucNang.Dock = DockStyle.Fill;
            tlpNhomChucNang.Location = new Point(24, 20);
            tlpNhomChucNang.Name = "tlpNhomChucNang";
            tlpNhomChucNang.RowCount = 1;
            tlpNhomChucNang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNhomChucNang.Size = new Size(1192, 518);
            tlpNhomChucNang.TabIndex = 0;
            // 
            // grpNoiDung
            // 
            grpNoiDung.BackColor = Color.White;
            grpNoiDung.Controls.Add(btnKiemDuyetTruyen);
            grpNoiDung.Controls.Add(btnQuanLyTheLoai);
            grpNoiDung.Controls.Add(btnQuanLyChuong);
            grpNoiDung.Controls.Add(btnQuanLyTruyen);
            grpNoiDung.Controls.Add(lblMoTaNoiDung);
            grpNoiDung.Dock = DockStyle.Fill;
            grpNoiDung.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpNoiDung.ForeColor = Color.FromArgb(30, 58, 138);
            grpNoiDung.Location = new Point(0, 0);
            grpNoiDung.Margin = new Padding(0, 0, 12, 0);
            grpNoiDung.Name = "grpNoiDung";
            grpNoiDung.Size = new Size(385, 518);
            grpNoiDung.TabIndex = 0;
            grpNoiDung.TabStop = false;
            grpNoiDung.Text = "1. Quản lý Nội dung & Danh mục";
            // 
            // lblMoTaNoiDung
            // 
            lblMoTaNoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMoTaNoiDung.Font = new Font("Segoe UI", 9F);
            lblMoTaNoiDung.ForeColor = Color.FromArgb(100, 116, 139);
            lblMoTaNoiDung.Location = new Point(18, 32);
            lblMoTaNoiDung.Name = "lblMoTaNoiDung";
            lblMoTaNoiDung.Size = new Size(349, 36);
            lblMoTaNoiDung.TabIndex = 0;
            lblMoTaNoiDung.Text = "Quản lý đầu truyện, chương truyện, danh mục thể loại và quy trình kiểm duyệt.";
            // 
            // btnQuanLyTruyen
            // 
            btnQuanLyTruyen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnQuanLyTruyen.BackColor = Color.FromArgb(203, 213, 225);
            btnQuanLyTruyen.Cursor = Cursors.Hand;
            btnQuanLyTruyen.Enabled = false;
            btnQuanLyTruyen.FlatAppearance.BorderSize = 0;
            btnQuanLyTruyen.FlatStyle = FlatStyle.Flat;
            btnQuanLyTruyen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyTruyen.ForeColor = Color.White;
            btnQuanLyTruyen.Location = new Point(18, 82);
            btnQuanLyTruyen.Name = "btnQuanLyTruyen";
            btnQuanLyTruyen.Padding = new Padding(14, 0, 14, 0);
            btnQuanLyTruyen.Size = new Size(349, 72);
            btnQuanLyTruyen.TabIndex = 1;
            btnQuanLyTruyen.Text = "Quản lý Truyện\r\n(Thêm, sửa, xóa và theo dõi đầu truyện)";
            btnQuanLyTruyen.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyTruyen.UseVisualStyleBackColor = false;
            btnQuanLyTruyen.Click += btnQuanLyTruyen_Click;
            // 
            // btnQuanLyChuong
            // 
            btnQuanLyChuong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnQuanLyChuong.BackColor = Color.FromArgb(203, 213, 225);
            btnQuanLyChuong.Cursor = Cursors.Hand;
            btnQuanLyChuong.Enabled = false;
            btnQuanLyChuong.FlatAppearance.BorderSize = 0;
            btnQuanLyChuong.FlatStyle = FlatStyle.Flat;
            btnQuanLyChuong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyChuong.ForeColor = Color.White;
            btnQuanLyChuong.Location = new Point(18, 170);
            btnQuanLyChuong.Name = "btnQuanLyChuong";
            btnQuanLyChuong.Padding = new Padding(14, 0, 14, 0);
            btnQuanLyChuong.Size = new Size(349, 72);
            btnQuanLyChuong.TabIndex = 2;
            btnQuanLyChuong.Text = "Quản lý Chương\r\n(Biên tập nội dung và trạng thái chương)";
            btnQuanLyChuong.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyChuong.UseVisualStyleBackColor = false;
            btnQuanLyChuong.Click += btnQuanLyChuong_Click;
            // 
            // btnQuanLyTheLoai
            // 
            btnQuanLyTheLoai.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnQuanLyTheLoai.BackColor = Color.FromArgb(203, 213, 225);
            btnQuanLyTheLoai.Cursor = Cursors.Hand;
            btnQuanLyTheLoai.Enabled = false;
            btnQuanLyTheLoai.FlatAppearance.BorderSize = 0;
            btnQuanLyTheLoai.FlatStyle = FlatStyle.Flat;
            btnQuanLyTheLoai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyTheLoai.ForeColor = Color.White;
            btnQuanLyTheLoai.Location = new Point(18, 258);
            btnQuanLyTheLoai.Name = "btnQuanLyTheLoai";
            btnQuanLyTheLoai.Padding = new Padding(14, 0, 14, 0);
            btnQuanLyTheLoai.Size = new Size(349, 72);
            btnQuanLyTheLoai.TabIndex = 3;
            btnQuanLyTheLoai.Text = "Quản lý Thể loại\r\n(Danh mục và phân loại thể loại truyện)";
            btnQuanLyTheLoai.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyTheLoai.UseVisualStyleBackColor = false;
            btnQuanLyTheLoai.Click += btnQuanLyTheLoai_Click;
            // 
            // btnKiemDuyetTruyen
            // 
            btnKiemDuyetTruyen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnKiemDuyetTruyen.BackColor = Color.FromArgb(203, 213, 225);
            btnKiemDuyetTruyen.Cursor = Cursors.Hand;
            btnKiemDuyetTruyen.Enabled = false;
            btnKiemDuyetTruyen.FlatAppearance.BorderSize = 0;
            btnKiemDuyetTruyen.FlatStyle = FlatStyle.Flat;
            btnKiemDuyetTruyen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnKiemDuyetTruyen.ForeColor = Color.White;
            btnKiemDuyetTruyen.Location = new Point(18, 346);
            btnKiemDuyetTruyen.Name = "btnKiemDuyetTruyen";
            btnKiemDuyetTruyen.Padding = new Padding(14, 0, 14, 0);
            btnKiemDuyetTruyen.Size = new Size(349, 72);
            btnKiemDuyetTruyen.TabIndex = 4;
            btnKiemDuyetTruyen.Text = "Kiểm duyệt Truyện\r\n(Duyệt xuất bản hoặc yêu cầu chỉnh sửa)";
            btnKiemDuyetTruyen.TextAlign = ContentAlignment.MiddleLeft;
            btnKiemDuyetTruyen.UseVisualStyleBackColor = false;
            btnKiemDuyetTruyen.Click += btnKiemDuyetTruyen_Click;
            // 
            // grpNguoiDungViPham
            // 
            grpNguoiDungViPham.BackColor = Color.White;
            grpNguoiDungViPham.Controls.Add(btnQuanLyBaoCaoViPham);
            grpNguoiDungViPham.Controls.Add(btnXuLyBinhLuanViPham);
            grpNguoiDungViPham.Controls.Add(btnQuanLyTacGia);
            grpNguoiDungViPham.Controls.Add(btnQuanLyDocGia);
            grpNguoiDungViPham.Controls.Add(lblMoTaNguoiDung);
            grpNguoiDungViPham.Dock = DockStyle.Fill;
            grpNguoiDungViPham.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpNguoiDungViPham.ForeColor = Color.FromArgb(15, 118, 110);
            grpNguoiDungViPham.Location = new Point(403, 0);
            grpNguoiDungViPham.Margin = new Padding(6, 0, 6, 0);
            grpNguoiDungViPham.Name = "grpNguoiDungViPham";
            grpNguoiDungViPham.Size = new Size(385, 518);
            grpNguoiDungViPham.TabIndex = 1;
            grpNguoiDungViPham.TabStop = false;
            grpNguoiDungViPham.Text = "2. Người dùng, Tác giả & Vi phạm";
            // 
            // lblMoTaNguoiDung
            // 
            lblMoTaNguoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMoTaNguoiDung.Font = new Font("Segoe UI", 9F);
            lblMoTaNguoiDung.ForeColor = Color.FromArgb(100, 116, 139);
            lblMoTaNguoiDung.Location = new Point(18, 32);
            lblMoTaNguoiDung.Name = "lblMoTaNguoiDung";
            lblMoTaNguoiDung.Size = new Size(349, 36);
            lblMoTaNguoiDung.TabIndex = 0;
            lblMoTaNguoiDung.Text = "Quản lý tài khoản độc giả, hồ sơ tác giả, xử lý bình luận và báo cáo vi phạm.";
            // 
            // btnQuanLyDocGia
            // 
            btnQuanLyDocGia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnQuanLyDocGia.BackColor = Color.FromArgb(203, 213, 225);
            btnQuanLyDocGia.Cursor = Cursors.Hand;
            btnQuanLyDocGia.Enabled = false;
            btnQuanLyDocGia.FlatAppearance.BorderSize = 0;
            btnQuanLyDocGia.FlatStyle = FlatStyle.Flat;
            btnQuanLyDocGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyDocGia.ForeColor = Color.White;
            btnQuanLyDocGia.Location = new Point(18, 82);
            btnQuanLyDocGia.Name = "btnQuanLyDocGia";
            btnQuanLyDocGia.Padding = new Padding(14, 0, 14, 0);
            btnQuanLyDocGia.Size = new Size(349, 72);
            btnQuanLyDocGia.TabIndex = 1;
            btnQuanLyDocGia.Text = "Quản lý Độc giả\r\n(Tài khoản độc giả, khóa và mở khóa)";
            btnQuanLyDocGia.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyDocGia.UseVisualStyleBackColor = false;
            btnQuanLyDocGia.Click += btnQuanLyDocGia_Click;
            // 
            // btnQuanLyTacGia
            // 
            btnQuanLyTacGia.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnQuanLyTacGia.BackColor = Color.FromArgb(203, 213, 225);
            btnQuanLyTacGia.Cursor = Cursors.Hand;
            btnQuanLyTacGia.Enabled = false;
            btnQuanLyTacGia.FlatAppearance.BorderSize = 0;
            btnQuanLyTacGia.FlatStyle = FlatStyle.Flat;
            btnQuanLyTacGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyTacGia.ForeColor = Color.White;
            btnQuanLyTacGia.Location = new Point(18, 170);
            btnQuanLyTacGia.Name = "btnQuanLyTacGia";
            btnQuanLyTacGia.Padding = new Padding(14, 0, 14, 0);
            btnQuanLyTacGia.Size = new Size(349, 72);
            btnQuanLyTacGia.TabIndex = 2;
            btnQuanLyTacGia.Text = "Quản lý Tác giả\r\n(Hồ sơ tác giả, bút danh và liên kết tài khoản)";
            btnQuanLyTacGia.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyTacGia.UseVisualStyleBackColor = false;
            btnQuanLyTacGia.Click += btnQuanLyTacGia_Click;
            // 
            // btnXuLyBinhLuanViPham
            // 
            btnXuLyBinhLuanViPham.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnXuLyBinhLuanViPham.BackColor = Color.FromArgb(203, 213, 225);
            btnXuLyBinhLuanViPham.Cursor = Cursors.Hand;
            btnXuLyBinhLuanViPham.Enabled = false;
            btnXuLyBinhLuanViPham.FlatAppearance.BorderSize = 0;
            btnXuLyBinhLuanViPham.FlatStyle = FlatStyle.Flat;
            btnXuLyBinhLuanViPham.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXuLyBinhLuanViPham.ForeColor = Color.White;
            btnXuLyBinhLuanViPham.Location = new Point(18, 258);
            btnXuLyBinhLuanViPham.Name = "btnXuLyBinhLuanViPham";
            btnXuLyBinhLuanViPham.Padding = new Padding(14, 0, 14, 0);
            btnXuLyBinhLuanViPham.Size = new Size(349, 72);
            btnXuLyBinhLuanViPham.TabIndex = 3;
            btnXuLyBinhLuanViPham.Text = "Xử lý Bình luận vi phạm\r\n(Ẩn/xóa bình luận và khóa tài khoản vi phạm)";
            btnXuLyBinhLuanViPham.TextAlign = ContentAlignment.MiddleLeft;
            btnXuLyBinhLuanViPham.UseVisualStyleBackColor = false;
            btnXuLyBinhLuanViPham.Click += btnXuLyBinhLuanViPham_Click;
            // 
            // btnQuanLyBaoCaoViPham
            // 
            btnQuanLyBaoCaoViPham.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnQuanLyBaoCaoViPham.BackColor = Color.FromArgb(203, 213, 225);
            btnQuanLyBaoCaoViPham.Cursor = Cursors.Hand;
            btnQuanLyBaoCaoViPham.Enabled = false;
            btnQuanLyBaoCaoViPham.FlatAppearance.BorderSize = 0;
            btnQuanLyBaoCaoViPham.FlatStyle = FlatStyle.Flat;
            btnQuanLyBaoCaoViPham.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyBaoCaoViPham.ForeColor = Color.White;
            btnQuanLyBaoCaoViPham.Location = new Point(18, 346);
            btnQuanLyBaoCaoViPham.Name = "btnQuanLyBaoCaoViPham";
            btnQuanLyBaoCaoViPham.Padding = new Padding(14, 0, 14, 0);
            btnQuanLyBaoCaoViPham.Size = new Size(349, 72);
            btnQuanLyBaoCaoViPham.TabIndex = 4;
            btnQuanLyBaoCaoViPham.Text = "Quản lý Báo cáo vi phạm\r\n(Người dùng, tác giả, truyện, tập và chương)";
            btnQuanLyBaoCaoViPham.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyBaoCaoViPham.UseVisualStyleBackColor = false;
            btnQuanLyBaoCaoViPham.Click += btnQuanLyBaoCaoViPham_Click;
            // 
            // grpHeThong
            // 
            grpHeThong.BackColor = Color.White;
            grpHeThong.Controls.Add(btnThongKeBaoCao);
            grpHeThong.Controls.Add(btnQuanLyCauHinh);
            grpHeThong.Controls.Add(btnBannerThongBao);
            grpHeThong.Controls.Add(lblMoTaHeThong);
            grpHeThong.Dock = DockStyle.Fill;
            grpHeThong.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grpHeThong.ForeColor = Color.FromArgb(67, 56, 202);
            grpHeThong.Location = new Point(806, 0);
            grpHeThong.Margin = new Padding(12, 0, 0, 0);
            grpHeThong.Name = "grpHeThong";
            grpHeThong.Size = new Size(386, 518);
            grpHeThong.TabIndex = 2;
            grpHeThong.TabStop = false;
            grpHeThong.Text = "3. Hệ thống, Truyền thông & Thống kê";
            // 
            // lblMoTaHeThong
            // 
            lblMoTaHeThong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblMoTaHeThong.Font = new Font("Segoe UI", 9F);
            lblMoTaHeThong.ForeColor = Color.FromArgb(100, 116, 139);
            lblMoTaHeThong.Location = new Point(18, 32);
            lblMoTaHeThong.Name = "lblMoTaHeThong";
            lblMoTaHeThong.Size = new Size(350, 36);
            lblMoTaHeThong.TabIndex = 0;
            lblMoTaHeThong.Text = "Điều hành banner, thông báo, cấu hình toàn hệ thống và báo cáo thống kê.";
            // 
            // btnBannerThongBao
            // 
            btnBannerThongBao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnBannerThongBao.BackColor = Color.FromArgb(203, 213, 225);
            btnBannerThongBao.Cursor = Cursors.Hand;
            btnBannerThongBao.Enabled = false;
            btnBannerThongBao.FlatAppearance.BorderSize = 0;
            btnBannerThongBao.FlatStyle = FlatStyle.Flat;
            btnBannerThongBao.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBannerThongBao.ForeColor = Color.White;
            btnBannerThongBao.Location = new Point(18, 82);
            btnBannerThongBao.Name = "btnBannerThongBao";
            btnBannerThongBao.Padding = new Padding(14, 0, 14, 0);
            btnBannerThongBao.Size = new Size(350, 72);
            btnBannerThongBao.TabIndex = 1;
            btnBannerThongBao.Text = "Quản lý Banner & Thông báo\r\n(Banner trang chủ và thông báo hệ thống)";
            btnBannerThongBao.TextAlign = ContentAlignment.MiddleLeft;
            btnBannerThongBao.UseVisualStyleBackColor = false;
            btnBannerThongBao.Click += btnBannerThongBao_Click;
            // 
            // btnQuanLyCauHinh
            // 
            btnQuanLyCauHinh.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnQuanLyCauHinh.BackColor = Color.FromArgb(203, 213, 225);
            btnQuanLyCauHinh.Cursor = Cursors.Hand;
            btnQuanLyCauHinh.Enabled = false;
            btnQuanLyCauHinh.FlatAppearance.BorderSize = 0;
            btnQuanLyCauHinh.FlatStyle = FlatStyle.Flat;
            btnQuanLyCauHinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnQuanLyCauHinh.ForeColor = Color.White;
            btnQuanLyCauHinh.Location = new Point(18, 170);
            btnQuanLyCauHinh.Name = "btnQuanLyCauHinh";
            btnQuanLyCauHinh.Padding = new Padding(14, 0, 14, 0);
            btnQuanLyCauHinh.Size = new Size(350, 72);
            btnQuanLyCauHinh.TabIndex = 2;
            btnQuanLyCauHinh.Text = "Quản lý Cấu hình hệ thống\r\n(Quy định, giới hạn đăng tải và chế độ bảo trì)";
            btnQuanLyCauHinh.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyCauHinh.UseVisualStyleBackColor = false;
            btnQuanLyCauHinh.Click += btnQuanLyCauHinh_Click;
            // 
            // btnThongKeBaoCao
            // 
            btnThongKeBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnThongKeBaoCao.BackColor = Color.FromArgb(203, 213, 225);
            btnThongKeBaoCao.Cursor = Cursors.Hand;
            btnThongKeBaoCao.Enabled = false;
            btnThongKeBaoCao.FlatAppearance.BorderSize = 0;
            btnThongKeBaoCao.FlatStyle = FlatStyle.Flat;
            btnThongKeBaoCao.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThongKeBaoCao.ForeColor = Color.White;
            btnThongKeBaoCao.Location = new Point(18, 258);
            btnThongKeBaoCao.Name = "btnThongKeBaoCao";
            btnThongKeBaoCao.Padding = new Padding(14, 0, 14, 0);
            btnThongKeBaoCao.Size = new Size(350, 72);
            btnThongKeBaoCao.TabIndex = 3;
            btnThongKeBaoCao.Text = "Thống kê & Báo cáo\r\n(Số liệu tổng hợp lượt đọc, truyện và vi phạm)";
            btnThongKeBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnThongKeBaoCao.UseVisualStyleBackColor = false;
            btnThongKeBaoCao.Click += btnThongKeBaoCao_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(1240, 740);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTrangThaiAuth);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1120, 710);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản trị Đọc Giả Toàn Trí - Trang chủ";
            Load += frmMain_Load;
            FormClosed += frmMain_FormClosed;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlTrangThaiAuth.ResumeLayout(false);
            pnlTrangThaiAuth.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            pnlMainContent.ResumeLayout(false);
            tlpNhomChucNang.ResumeLayout(false);
            grpNoiDung.ResumeLayout(false);
            grpNguoiDungViPham.ResumeLayout(false);
            grpHeThong.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblPhuDe;
        private Button btnDangNhap;
        private Button btnDangXuat;
        private Panel pnlTrangThaiAuth;
        private Label lblTrangThaiDangNhap;
        private Label lblTrangThaiCSDL;
        private Panel pnlFooter;
        private Label lblHuongDan;
        private Panel pnlMainContent;
        private TableLayoutPanel tlpNhomChucNang;
        private GroupBox grpNoiDung;
        private Label lblMoTaNoiDung;
        private Button btnQuanLyTruyen;
        private Button btnQuanLyChuong;
        private Button btnQuanLyTheLoai;
        private Button btnKiemDuyetTruyen;
        private GroupBox grpNguoiDungViPham;
        private Label lblMoTaNguoiDung;
        private Button btnQuanLyDocGia;
        private Button btnQuanLyTacGia;
        private Button btnXuLyBinhLuanViPham;
        private Button btnQuanLyBaoCaoViPham;
        private GroupBox grpHeThong;
        private Label lblMoTaHeThong;
        private Button btnBannerThongBao;
        private Button btnQuanLyCauHinh;
        private Button btnThongKeBaoCao;
    }
}
