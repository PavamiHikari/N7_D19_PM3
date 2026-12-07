using System.Drawing;
using System.Windows.Forms;

namespace N7_D19_PM3.GUI
{
    partial class frmXuLyBinhLuanViPham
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            btnLamMoiHeThong = new Button();
            lblTrangThaiCSDL = new Label();
            lblTieuDe = new Label();
            pnlMain = new Panel();
            grpDanhSach = new GroupBox();
            dgvBaoCao = new DataGridView();
            colMaBaoCao = new DataGridViewTextBoxColumn();
            colMaBinhLuan = new DataGridViewTextBoxColumn();
            colTenDangNhapNguoiBinhLuan = new DataGridViewTextBoxColumn();
            colTenNguoiBinhLuan = new DataGridViewTextBoxColumn();
            colTrangThaiTaiKhoan = new DataGridViewTextBoxColumn();
            colTenTruyen = new DataGridViewTextBoxColumn();
            colViTriBinhLuan = new DataGridViewTextBoxColumn();
            colNoiDungBinhLuan = new DataGridViewTextBoxColumn();
            colTrangThaiBinhLuan = new DataGridViewTextBoxColumn();
            colNguoiBaoCao = new DataGridViewTextBoxColumn();
            colLiDo = new DataGridViewTextBoxColumn();
            colTrangThaiBaoCao = new DataGridViewTextBoxColumn();
            colSoLanBiBaoCao = new DataGridViewTextBoxColumn();
            colAdminXuLy = new DataGridViewTextBoxColumn();
            colNgayBaoCao = new DataGridViewTextBoxColumn();
            colMaNguoiBinhLuan = new DataGridViewTextBoxColumn();
            colVaiTroNguoiBinhLuan = new DataGridViewTextBoxColumn();
            colNgayBinhLuan = new DataGridViewTextBoxColumn();
            colGhiChuXuLy = new DataGridViewTextBoxColumn();
            colNgayXuLy = new DataGridViewTextBoxColumn();
            pnlSearch = new Panel();
            lblTongKet = new Label();
            btnTaiLai = new Button();
            btnTimKiem = new Button();
            cboLocTrangThai = new ComboBox();
            lblLocTrangThai = new Label();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            grpChiTiet = new GroupBox();
            btnLamMoi = new Button();
            btnTuChoiBaoCao = new Button();
            btnAnBinhLuan = new Button();
            btnXoaBinhLuan = new Button();
            lblGoiY = new Label();
            chkKhoaTaiKhoan = new CheckBox();
            txtGhiChuXuLy = new TextBox();
            lblGhiChuXuLy = new Label();
            txtNoiDungBinhLuan = new TextBox();
            lblNoiDungBL = new Label();
            txtLiDoBaoCao = new TextBox();
            lblLiDoBaoCao = new Label();
            txtSoBaoCao = new TextBox();
            lblSoBaoCao = new Label();
            txtNgayBaoCao = new TextBox();
            lblNgayBaoCao = new Label();
            txtTrangThaiBL = new TextBox();
            lblTrangThaiBL = new Label();
            txtTruyenChuong = new TextBox();
            lblTruyenChuong = new Label();
            txtTrangThaiTK = new TextBox();
            lblTrangThaiTK = new Label();
            txtNguoiDang = new TextBox();
            lblNguoiDang = new Label();
            txtAdminXuLy = new TextBox();
            lblAdmin = new Label();
            txtNguoiBaoCao = new TextBox();
            lblNguoiBaoCao = new Label();
            txtTrangThaiBaoCao = new TextBox();
            lblTrangThaiBaoCao = new Label();
            txtMaBaoCao = new TextBox();
            lblMaBaoCao = new Label();
            pnlHeader.SuspendLayout();
            pnlMain.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            pnlSearch.SuspendLayout();
            grpChiTiet.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(btnLamMoiHeThong);
            pnlHeader.Controls.Add(lblTrangThaiCSDL);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1380, 86);
            pnlHeader.TabIndex = 0;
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
            btnLamMoiHeThong.Location = new Point(1246, 20);
            btnLamMoiHeThong.Name = "btnLamMoiHeThong";
            btnLamMoiHeThong.Size = new Size(112, 46);
            btnLamMoiHeThong.TabIndex = 3;
            btnLamMoiHeThong.Text = "Làm mới";
            btnLamMoiHeThong.UseVisualStyleBackColor = false;
            btnLamMoiHeThong.Click += btnLamMoiHeThong_Click;
            // 
            // lblTrangThaiCSDL
            // 
            lblTrangThaiCSDL.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTrangThaiCSDL.AutoSize = true;
            lblTrangThaiCSDL.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
            lblTrangThaiCSDL.Location = new Point(980, 32);
            lblTrangThaiCSDL.Name = "lblTrangThaiCSDL";
            lblTrangThaiCSDL.Size = new Size(230, 21);
            lblTrangThaiCSDL.TabIndex = 2;
            lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(22, 14);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(345, 35);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "XỬ LÝ BÌNH LUẬN VI PHẠM";
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(grpDanhSach);
            pnlMain.Controls.Add(pnlSearch);
            pnlMain.Controls.Add(grpChiTiet);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 86);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(14, 12, 14, 14);
            pnlMain.Size = new Size(1380, 814);
            pnlMain.TabIndex = 1;
            // 
            // grpDanhSach
            // 
            grpDanhSach.BackColor = Color.White;
            grpDanhSach.Controls.Add(dgvBaoCao);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDanhSach.Location = new Point(14, 422);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Padding = new Padding(10, 8, 10, 10);
            grpDanhSach.Size = new Size(1352, 378);
            grpDanhSach.TabIndex = 2;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách bình luận bị báo cáo";
            // 
            // dgvBaoCao
            // 
            dgvBaoCao.AllowUserToAddRows = false;
            dgvBaoCao.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvBaoCao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.BackgroundColor = Color.White;
            dgvBaoCao.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBaoCao.ColumnHeadersHeight = 36;
            dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBaoCao.Columns.AddRange(new DataGridViewColumn[]
            {
                colMaBaoCao,
                colMaBinhLuan,
                colTenDangNhapNguoiBinhLuan,
                colTenNguoiBinhLuan,
                colTrangThaiTaiKhoan,
                colTenTruyen,
                colViTriBinhLuan,
                colNoiDungBinhLuan,
                colTrangThaiBinhLuan,
                colNguoiBaoCao,
                colLiDo,
                colTrangThaiBaoCao,
                colSoLanBiBaoCao,
                colAdminXuLy,
                colNgayBaoCao,
                colMaNguoiBinhLuan,
                colVaiTroNguoiBinhLuan,
                colNgayBinhLuan,
                colGhiChuXuLy,
                colNgayXuLy
            });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBaoCao.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBaoCao.Dock = DockStyle.Fill;
            dgvBaoCao.EnableHeadersVisualStyles = false;
            dgvBaoCao.GridColor = Color.FromArgb(226, 232, 240);
            dgvBaoCao.Location = new Point(10, 30);
            dgvBaoCao.MultiSelect = false;
            dgvBaoCao.Name = "dgvBaoCao";
            dgvBaoCao.ReadOnly = true;
            dgvBaoCao.RowHeadersVisible = false;
            dgvBaoCao.RowHeadersWidth = 51;
            dgvBaoCao.RowTemplate.Height = 30;
            dgvBaoCao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBaoCao.Size = new Size(1332, 338);
            dgvBaoCao.TabIndex = 0;
            dgvBaoCao.CellClick += dgvBaoCao_CellClick;
            dgvBaoCao.CellFormatting += dgvBaoCao_CellFormatting;
            // 
            // colMaBaoCao
            // 
            colMaBaoCao.DataPropertyName = "MaBaoCao";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaBaoCao.DefaultCellStyle = dataGridViewCellStyle4;
            colMaBaoCao.FillWeight = 48F;
            colMaBaoCao.HeaderText = "Mã BC";
            colMaBaoCao.MinimumWidth = 6;
            colMaBaoCao.Name = "colMaBaoCao";
            colMaBaoCao.ReadOnly = true;
            // 
            // colMaBinhLuan
            // 
            colMaBinhLuan.DataPropertyName = "MaBinhLuan";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaBinhLuan.DefaultCellStyle = dataGridViewCellStyle5;
            colMaBinhLuan.FillWeight = 48F;
            colMaBinhLuan.HeaderText = "Mã BL";
            colMaBinhLuan.MinimumWidth = 6;
            colMaBinhLuan.Name = "colMaBinhLuan";
            colMaBinhLuan.ReadOnly = true;
            // 
            // colTenDangNhapNguoiBinhLuan
            // 
            colTenDangNhapNguoiBinhLuan.DataPropertyName = "TenDangNhapNguoiBinhLuan";
            colTenDangNhapNguoiBinhLuan.FillWeight = 95F;
            colTenDangNhapNguoiBinhLuan.HeaderText = "Tài khoản BL";
            colTenDangNhapNguoiBinhLuan.MinimumWidth = 6;
            colTenDangNhapNguoiBinhLuan.Name = "colTenDangNhapNguoiBinhLuan";
            colTenDangNhapNguoiBinhLuan.ReadOnly = true;
            // 
            // colTenNguoiBinhLuan
            // 
            colTenNguoiBinhLuan.DataPropertyName = "TenNguoiBinhLuan";
            colTenNguoiBinhLuan.FillWeight = 110F;
            colTenNguoiBinhLuan.HeaderText = "Người bình luận";
            colTenNguoiBinhLuan.MinimumWidth = 6;
            colTenNguoiBinhLuan.Name = "colTenNguoiBinhLuan";
            colTenNguoiBinhLuan.ReadOnly = true;
            // 
            // colTrangThaiTaiKhoan
            // 
            colTrangThaiTaiKhoan.DataPropertyName = "TrangThaiTaiKhoan";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThaiTaiKhoan.DefaultCellStyle = dataGridViewCellStyle6;
            colTrangThaiTaiKhoan.FillWeight = 82F;
            colTrangThaiTaiKhoan.HeaderText = "TT tài khoản";
            colTrangThaiTaiKhoan.MinimumWidth = 6;
            colTrangThaiTaiKhoan.Name = "colTrangThaiTaiKhoan";
            colTrangThaiTaiKhoan.ReadOnly = true;
            // 
            // colTenTruyen
            // 
            colTenTruyen.DataPropertyName = "TenTruyen";
            colTenTruyen.FillWeight = 120F;
            colTenTruyen.HeaderText = "Truyện";
            colTenTruyen.MinimumWidth = 6;
            colTenTruyen.Name = "colTenTruyen";
            colTenTruyen.ReadOnly = true;
            // 
            // colViTriBinhLuan
            // 
            colViTriBinhLuan.DataPropertyName = "ViTriBinhLuan";
            colViTriBinhLuan.FillWeight = 145F;
            colViTriBinhLuan.HeaderText = "Vị trí bình luận";
            colViTriBinhLuan.MinimumWidth = 6;
            colViTriBinhLuan.Name = "colViTriBinhLuan";
            colViTriBinhLuan.ReadOnly = true;
            // 
            // colNoiDungBinhLuan
            // 
            colNoiDungBinhLuan.DataPropertyName = "NoiDungBinhLuan";
            colNoiDungBinhLuan.FillWeight = 175F;
            colNoiDungBinhLuan.HeaderText = "Nội dung bình luận";
            colNoiDungBinhLuan.MinimumWidth = 6;
            colNoiDungBinhLuan.Name = "colNoiDungBinhLuan";
            colNoiDungBinhLuan.ReadOnly = true;
            // 
            // colTrangThaiBinhLuan
            // 
            colTrangThaiBinhLuan.DataPropertyName = "TrangThaiBinhLuan";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThaiBinhLuan.DefaultCellStyle = dataGridViewCellStyle7;
            colTrangThaiBinhLuan.FillWeight = 82F;
            colTrangThaiBinhLuan.HeaderText = "TT bình luận";
            colTrangThaiBinhLuan.MinimumWidth = 6;
            colTrangThaiBinhLuan.Name = "colTrangThaiBinhLuan";
            colTrangThaiBinhLuan.ReadOnly = true;
            // 
            // colNguoiBaoCao
            // 
            colNguoiBaoCao.DataPropertyName = "NguoiBaoCao";
            colNguoiBaoCao.FillWeight = 110F;
            colNguoiBaoCao.HeaderText = "Người báo cáo";
            colNguoiBaoCao.MinimumWidth = 6;
            colNguoiBaoCao.Name = "colNguoiBaoCao";
            colNguoiBaoCao.ReadOnly = true;
            // 
            // colLiDo
            // 
            colLiDo.DataPropertyName = "LiDo";
            colLiDo.FillWeight = 145F;
            colLiDo.HeaderText = "Lý do báo cáo";
            colLiDo.MinimumWidth = 6;
            colLiDo.Name = "colLiDo";
            colLiDo.ReadOnly = true;
            // 
            // colTrangThaiBaoCao
            // 
            colTrangThaiBaoCao.DataPropertyName = "TrangThaiBaoCao";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThaiBaoCao.DefaultCellStyle = dataGridViewCellStyle8;
            colTrangThaiBaoCao.FillWeight = 82F;
            colTrangThaiBaoCao.HeaderText = "TT báo cáo";
            colTrangThaiBaoCao.MinimumWidth = 6;
            colTrangThaiBaoCao.Name = "colTrangThaiBaoCao";
            colTrangThaiBaoCao.ReadOnly = true;
            // 
            // colSoLanBiBaoCao
            // 
            colSoLanBiBaoCao.DataPropertyName = "SoLanBiBaoCao";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLanBiBaoCao.DefaultCellStyle = dataGridViewCellStyle9;
            colSoLanBiBaoCao.FillWeight = 50F;
            colSoLanBiBaoCao.HeaderText = "Số BC";
            colSoLanBiBaoCao.MinimumWidth = 6;
            colSoLanBiBaoCao.Name = "colSoLanBiBaoCao";
            colSoLanBiBaoCao.ReadOnly = true;
            // 
            // colAdminXuLy
            // 
            colAdminXuLy.DataPropertyName = "AdminXuLy";
            colAdminXuLy.FillWeight = 105F;
            colAdminXuLy.HeaderText = "Admin đã xử lý";
            colAdminXuLy.MinimumWidth = 6;
            colAdminXuLy.Name = "colAdminXuLy";
            colAdminXuLy.ReadOnly = true;
            // 
            // colNgayBaoCao
            // 
            colNgayBaoCao.DataPropertyName = "NgayBaoCao";
            dataGridViewCellStyle10.Format = "dd/MM/yyyy HH:mm";
            colNgayBaoCao.DefaultCellStyle = dataGridViewCellStyle10;
            colNgayBaoCao.FillWeight = 110F;
            colNgayBaoCao.HeaderText = "Ngày báo cáo";
            colNgayBaoCao.MinimumWidth = 6;
            colNgayBaoCao.Name = "colNgayBaoCao";
            colNgayBaoCao.ReadOnly = true;
            // 
            // colMaNguoiBinhLuan
            // 
            colMaNguoiBinhLuan.DataPropertyName = "MaNguoiBinhLuan";
            colMaNguoiBinhLuan.HeaderText = "Mã người BL";
            colMaNguoiBinhLuan.MinimumWidth = 6;
            colMaNguoiBinhLuan.Name = "colMaNguoiBinhLuan";
            colMaNguoiBinhLuan.ReadOnly = true;
            colMaNguoiBinhLuan.Visible = false;
            // 
            // colVaiTroNguoiBinhLuan
            // 
            colVaiTroNguoiBinhLuan.DataPropertyName = "VaiTroNguoiBinhLuan";
            colVaiTroNguoiBinhLuan.HeaderText = "Vai trò";
            colVaiTroNguoiBinhLuan.MinimumWidth = 6;
            colVaiTroNguoiBinhLuan.Name = "colVaiTroNguoiBinhLuan";
            colVaiTroNguoiBinhLuan.ReadOnly = true;
            colVaiTroNguoiBinhLuan.Visible = false;
            // 
            // colNgayBinhLuan
            // 
            colNgayBinhLuan.DataPropertyName = "NgayBinhLuan";
            colNgayBinhLuan.HeaderText = "Ngày BL";
            colNgayBinhLuan.MinimumWidth = 6;
            colNgayBinhLuan.Name = "colNgayBinhLuan";
            colNgayBinhLuan.ReadOnly = true;
            colNgayBinhLuan.Visible = false;
            // 
            // colGhiChuXuLy
            // 
            colGhiChuXuLy.DataPropertyName = "GhiChuXuLy";
            colGhiChuXuLy.HeaderText = "Ghi chú xử lý";
            colGhiChuXuLy.MinimumWidth = 6;
            colGhiChuXuLy.Name = "colGhiChuXuLy";
            colGhiChuXuLy.ReadOnly = true;
            colGhiChuXuLy.Visible = false;
            // 
            // colNgayXuLy
            // 
            colNgayXuLy.DataPropertyName = "NgayXuLy";
            colNgayXuLy.HeaderText = "Ngày xử lý";
            colNgayXuLy.MinimumWidth = 6;
            colNgayXuLy.Name = "colNgayXuLy";
            colNgayXuLy.ReadOnly = true;
            colNgayXuLy.Visible = false;
            // 
            // pnlSearch
            // 
            pnlSearch.BackColor = Color.FromArgb(248, 250, 252);
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Controls.Add(lblTongKet);
            pnlSearch.Controls.Add(btnTaiLai);
            pnlSearch.Controls.Add(btnTimKiem);
            pnlSearch.Controls.Add(cboLocTrangThai);
            pnlSearch.Controls.Add(lblLocTrangThai);
            pnlSearch.Controls.Add(txtTimKiem);
            pnlSearch.Controls.Add(lblTimKiem);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(14, 360);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1352, 62);
            pnlSearch.TabIndex = 1;
            // 
            // lblTongKet
            // 
            lblTongKet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTongKet.AutoSize = true;
            lblTongKet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTongKet.ForeColor = Color.FromArgb(30, 41, 59);
            lblTongKet.Location = new Point(1150, 19);
            lblTongKet.Name = "lblTongKet";
            lblTongKet.Size = new Size(151, 21);
            lblTongKet.TabIndex = 6;
            lblTongKet.Text = "Tổng số báo cáo: 0";
            // 
            // btnTaiLai
            // 
            btnTaiLai.BackColor = Color.FromArgb(71, 85, 105);
            btnTaiLai.Cursor = Cursors.Hand;
            btnTaiLai.FlatAppearance.BorderSize = 0;
            btnTaiLai.FlatStyle = FlatStyle.Flat;
            btnTaiLai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTaiLai.ForeColor = Color.White;
            btnTaiLai.Location = new Point(845, 10);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(115, 38);
            btnTaiLai.TabIndex = 5;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.UseVisualStyleBackColor = false;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(718, 10);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(115, 38);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "ChoXuLy", "DangXuLy", "DaXuLy", "TuChoi" });
            cboLocTrangThai.Location = new Point(525, 15);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(175, 29);
            cboLocTrangThai.TabIndex = 3;
            cboLocTrangThai.SelectedIndexChanged += cboLocTrangThai_SelectedIndexChanged;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            lblLocTrangThai.Location = new Point(382, 19);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(140, 21);
            lblLocTrangThai.TabIndex = 2;
            lblLocTrangThai.Text = "Trạng thái báo cáo:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(98, 15);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(265, 29);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F);
            lblTimKiem.Location = new Point(18, 19);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(77, 21);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // grpChiTiet
            // 
            grpChiTiet.BackColor = Color.White;
            grpChiTiet.Controls.Add(btnLamMoi);
            grpChiTiet.Controls.Add(btnTuChoiBaoCao);
            grpChiTiet.Controls.Add(btnAnBinhLuan);
            grpChiTiet.Controls.Add(btnXoaBinhLuan);
            grpChiTiet.Controls.Add(lblGoiY);
            grpChiTiet.Controls.Add(chkKhoaTaiKhoan);
            grpChiTiet.Controls.Add(txtGhiChuXuLy);
            grpChiTiet.Controls.Add(lblGhiChuXuLy);
            grpChiTiet.Controls.Add(txtNoiDungBinhLuan);
            grpChiTiet.Controls.Add(lblNoiDungBL);
            grpChiTiet.Controls.Add(txtLiDoBaoCao);
            grpChiTiet.Controls.Add(lblLiDoBaoCao);
            grpChiTiet.Controls.Add(txtSoBaoCao);
            grpChiTiet.Controls.Add(lblSoBaoCao);
            grpChiTiet.Controls.Add(txtNgayBaoCao);
            grpChiTiet.Controls.Add(lblNgayBaoCao);
            grpChiTiet.Controls.Add(txtTrangThaiBL);
            grpChiTiet.Controls.Add(lblTrangThaiBL);
            grpChiTiet.Controls.Add(txtTruyenChuong);
            grpChiTiet.Controls.Add(lblTruyenChuong);
            grpChiTiet.Controls.Add(txtTrangThaiTK);
            grpChiTiet.Controls.Add(lblTrangThaiTK);
            grpChiTiet.Controls.Add(txtNguoiDang);
            grpChiTiet.Controls.Add(lblNguoiDang);
            grpChiTiet.Controls.Add(txtAdminXuLy);
            grpChiTiet.Controls.Add(lblAdmin);
            grpChiTiet.Controls.Add(txtNguoiBaoCao);
            grpChiTiet.Controls.Add(lblNguoiBaoCao);
            grpChiTiet.Controls.Add(txtTrangThaiBaoCao);
            grpChiTiet.Controls.Add(lblTrangThaiBaoCao);
            grpChiTiet.Controls.Add(txtMaBaoCao);
            grpChiTiet.Controls.Add(lblMaBaoCao);
            grpChiTiet.Dock = DockStyle.Top;
            grpChiTiet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpChiTiet.Location = new Point(14, 12);
            grpChiTiet.Name = "grpChiTiet";
            grpChiTiet.Size = new Size(1352, 348);
            grpChiTiet.TabIndex = 0;
            grpChiTiet.TabStop = false;
            grpChiTiet.Text = "Thông tin báo cáo";
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(765, 280);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(135, 46);
            btnLamMoi.TabIndex = 31;
            btnLamMoi.Text = "Nhập mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnTuChoiBaoCao
            // 
            btnTuChoiBaoCao.BackColor = Color.FromArgb(71, 85, 105);
            btnTuChoiBaoCao.Cursor = Cursors.Hand;
            btnTuChoiBaoCao.Enabled = false;
            btnTuChoiBaoCao.FlatAppearance.BorderSize = 0;
            btnTuChoiBaoCao.FlatStyle = FlatStyle.Flat;
            btnTuChoiBaoCao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTuChoiBaoCao.ForeColor = Color.White;
            btnTuChoiBaoCao.Location = new Point(575, 280);
            btnTuChoiBaoCao.Name = "btnTuChoiBaoCao";
            btnTuChoiBaoCao.Size = new Size(175, 46);
            btnTuChoiBaoCao.TabIndex = 30;
            btnTuChoiBaoCao.Text = "Từ chối báo cáo";
            btnTuChoiBaoCao.UseVisualStyleBackColor = false;
            btnTuChoiBaoCao.Click += btnTuChoiBaoCao_Click;
            // 
            // btnAnBinhLuan
            // 
            btnAnBinhLuan.BackColor = Color.FromArgb(217, 119, 6);
            btnAnBinhLuan.Cursor = Cursors.Hand;
            btnAnBinhLuan.Enabled = false;
            btnAnBinhLuan.FlatAppearance.BorderSize = 0;
            btnAnBinhLuan.FlatStyle = FlatStyle.Flat;
            btnAnBinhLuan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAnBinhLuan.ForeColor = Color.White;
            btnAnBinhLuan.Location = new Point(395, 280);
            btnAnBinhLuan.Name = "btnAnBinhLuan";
            btnAnBinhLuan.Size = new Size(165, 46);
            btnAnBinhLuan.TabIndex = 29;
            btnAnBinhLuan.Text = "Ẩn bình luận";
            btnAnBinhLuan.UseVisualStyleBackColor = false;
            btnAnBinhLuan.Click += btnAnBinhLuan_Click;
            // 
            // btnXoaBinhLuan
            // 
            btnXoaBinhLuan.BackColor = Color.FromArgb(220, 53, 69);
            btnXoaBinhLuan.Cursor = Cursors.Hand;
            btnXoaBinhLuan.Enabled = false;
            btnXoaBinhLuan.FlatAppearance.BorderSize = 0;
            btnXoaBinhLuan.FlatStyle = FlatStyle.Flat;
            btnXoaBinhLuan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXoaBinhLuan.ForeColor = Color.White;
            btnXoaBinhLuan.Location = new Point(175, 280);
            btnXoaBinhLuan.Name = "btnXoaBinhLuan";
            btnXoaBinhLuan.Size = new Size(205, 46);
            btnXoaBinhLuan.TabIndex = 28;
            btnXoaBinhLuan.Text = "Xóa bình luận vi phạm";
            btnXoaBinhLuan.UseVisualStyleBackColor = false;
            btnXoaBinhLuan.Click += btnXoaBinhLuan_Click;
            // 
            // lblGoiY
            // 
            lblGoiY.AutoSize = true;
            lblGoiY.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblGoiY.ForeColor = Color.FromArgb(185, 28, 28);
            lblGoiY.Location = new Point(504, 244);
            lblGoiY.Name = "lblGoiY";
            lblGoiY.Size = new Size(446, 20);
            lblGoiY.TabIndex = 27;
            lblGoiY.Text = "Chưa đăng nhập Admin: chỉ xem danh sách, chưa thể thao tác xử lý.";
            // 
            // chkKhoaTaiKhoan
            // 
            chkKhoaTaiKhoan.AutoSize = true;
            chkKhoaTaiKhoan.Cursor = Cursors.Hand;
            chkKhoaTaiKhoan.Enabled = false;
            chkKhoaTaiKhoan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkKhoaTaiKhoan.ForeColor = Color.FromArgb(185, 28, 28);
            chkKhoaTaiKhoan.Location = new Point(175, 242);
            chkKhoaTaiKhoan.Name = "chkKhoaTaiKhoan";
            chkKhoaTaiKhoan.Size = new Size(317, 25);
            chkKhoaTaiKhoan.TabIndex = 26;
            chkKhoaTaiKhoan.Text = "Khóa tài khoản người đăng bình luận";
            chkKhoaTaiKhoan.UseVisualStyleBackColor = true;
            // 
            // txtGhiChuXuLy
            // 
            txtGhiChuXuLy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGhiChuXuLy.BackColor = Color.WhiteSmoke;
            txtGhiChuXuLy.Font = new Font("Segoe UI", 9.5F);
            txtGhiChuXuLy.Location = new Point(905, 176);
            txtGhiChuXuLy.Multiline = true;
            txtGhiChuXuLy.Name = "txtGhiChuXuLy";
            txtGhiChuXuLy.ReadOnly = true;
            txtGhiChuXuLy.ScrollBars = ScrollBars.Vertical;
            txtGhiChuXuLy.Size = new Size(425, 50);
            txtGhiChuXuLy.TabIndex = 25;
            // 
            // lblGhiChuXuLy
            // 
            lblGhiChuXuLy.AutoSize = true;
            lblGhiChuXuLy.Font = new Font("Segoe UI", 9.5F);
            lblGhiChuXuLy.Location = new Point(795, 180);
            lblGhiChuXuLy.Name = "lblGhiChuXuLy";
            lblGhiChuXuLy.Size = new Size(102, 21);
            lblGhiChuXuLy.TabIndex = 24;
            lblGhiChuXuLy.Text = "Ghi chú xử lý:";
            // 
            // txtNoiDungBinhLuan
            // 
            txtNoiDungBinhLuan.BackColor = Color.FromArgb(255, 251, 235);
            txtNoiDungBinhLuan.Font = new Font("Segoe UI", 9.5F);
            txtNoiDungBinhLuan.Location = new Point(175, 148);
            txtNoiDungBinhLuan.Multiline = true;
            txtNoiDungBinhLuan.Name = "txtNoiDungBinhLuan";
            txtNoiDungBinhLuan.ReadOnly = true;
            txtNoiDungBinhLuan.ScrollBars = ScrollBars.Vertical;
            txtNoiDungBinhLuan.Size = new Size(600, 78);
            txtNoiDungBinhLuan.TabIndex = 23;
            // 
            // lblNoiDungBL
            // 
            lblNoiDungBL.AutoSize = true;
            lblNoiDungBL.Font = new Font("Segoe UI", 9.5F);
            lblNoiDungBL.Location = new Point(18, 152);
            lblNoiDungBL.Name = "lblNoiDungBL";
            lblNoiDungBL.Size = new Size(147, 21);
            lblNoiDungBL.TabIndex = 22;
            lblNoiDungBL.Text = "Nội dung bình luận:";
            // 
            // txtLiDoBaoCao
            // 
            txtLiDoBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLiDoBaoCao.BackColor = Color.WhiteSmoke;
            txtLiDoBaoCao.Font = new Font("Segoe UI", 9.5F);
            txtLiDoBaoCao.Location = new Point(905, 108);
            txtLiDoBaoCao.Multiline = true;
            txtLiDoBaoCao.Name = "txtLiDoBaoCao";
            txtLiDoBaoCao.ReadOnly = true;
            txtLiDoBaoCao.ScrollBars = ScrollBars.Vertical;
            txtLiDoBaoCao.Size = new Size(425, 58);
            txtLiDoBaoCao.TabIndex = 21;
            // 
            // lblLiDoBaoCao
            // 
            lblLiDoBaoCao.AutoSize = true;
            lblLiDoBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblLiDoBaoCao.Location = new Point(795, 112);
            lblLiDoBaoCao.Name = "lblLiDoBaoCao";
            lblLiDoBaoCao.Size = new Size(108, 21);
            lblLiDoBaoCao.TabIndex = 20;
            lblLiDoBaoCao.Text = "Lý do báo cáo:";
            // 
            // txtSoBaoCao
            // 
            txtSoBaoCao.BackColor = Color.WhiteSmoke;
            txtSoBaoCao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtSoBaoCao.Location = new Point(695, 108);
            txtSoBaoCao.Name = "txtSoBaoCao";
            txtSoBaoCao.ReadOnly = true;
            txtSoBaoCao.Size = new Size(80, 29);
            txtSoBaoCao.TabIndex = 19;
            txtSoBaoCao.TextAlign = HorizontalAlignment.Center;
            // 
            // lblSoBaoCao
            // 
            lblSoBaoCao.AutoSize = true;
            lblSoBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblSoBaoCao.Location = new Point(616, 112);
            lblSoBaoCao.Name = "lblSoBaoCao";
            lblSoBaoCao.Size = new Size(79, 21);
            lblSoBaoCao.TabIndex = 18;
            lblSoBaoCao.Text = "Số lần BC:";
            // 
            // txtNgayBaoCao
            // 
            txtNgayBaoCao.BackColor = Color.WhiteSmoke;
            txtNgayBaoCao.Font = new Font("Segoe UI", 9.5F);
            txtNgayBaoCao.Location = new Point(428, 108);
            txtNgayBaoCao.Name = "txtNgayBaoCao";
            txtNgayBaoCao.ReadOnly = true;
            txtNgayBaoCao.Size = new Size(172, 29);
            txtNgayBaoCao.TabIndex = 17;
            // 
            // lblNgayBaoCao
            // 
            lblNgayBaoCao.AutoSize = true;
            lblNgayBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblNgayBaoCao.Location = new Point(312, 112);
            lblNgayBaoCao.Name = "lblNgayBaoCao";
            lblNgayBaoCao.Size = new Size(108, 21);
            lblNgayBaoCao.TabIndex = 16;
            lblNgayBaoCao.Text = "Ngày báo cáo:";
            // 
            // txtTrangThaiBL
            // 
            txtTrangThaiBL.BackColor = Color.WhiteSmoke;
            txtTrangThaiBL.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTrangThaiBL.Location = new Point(175, 108);
            txtTrangThaiBL.Name = "txtTrangThaiBL";
            txtTrangThaiBL.ReadOnly = true;
            txtTrangThaiBL.Size = new Size(125, 29);
            txtTrangThaiBL.TabIndex = 15;
            // 
            // lblTrangThaiBL
            // 
            lblTrangThaiBL.AutoSize = true;
            lblTrangThaiBL.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiBL.Location = new Point(18, 112);
            lblTrangThaiBL.Name = "lblTrangThaiBL";
            lblTrangThaiBL.Size = new Size(98, 21);
            lblTrangThaiBL.TabIndex = 14;
            lblTrangThaiBL.Text = "TT bình luận:";
            // 
            // txtTruyenChuong
            // 
            txtTruyenChuong.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTruyenChuong.BackColor = Color.WhiteSmoke;
            txtTruyenChuong.Font = new Font("Segoe UI", 9.5F);
            txtTruyenChuong.Location = new Point(905, 70);
            txtTruyenChuong.Name = "txtTruyenChuong";
            txtTruyenChuong.ReadOnly = true;
            txtTruyenChuong.Size = new Size(425, 29);
            txtTruyenChuong.TabIndex = 13;
            // 
            // lblTruyenChuong
            // 
            lblTruyenChuong.AutoSize = true;
            lblTruyenChuong.Font = new Font("Segoe UI", 9.5F);
            lblTruyenChuong.Location = new Point(795, 74);
            lblTruyenChuong.Name = "lblTruyenChuong";
            lblTruyenChuong.Size = new Size(107, 21);
            lblTruyenChuong.TabIndex = 12;
            lblTruyenChuong.Text = "Truyện / Vị trí:";
            // 
            // txtTrangThaiTK
            // 
            txtTrangThaiTK.BackColor = Color.WhiteSmoke;
            txtTrangThaiTK.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTrangThaiTK.Location = new Point(635, 70);
            txtTrangThaiTK.Name = "txtTrangThaiTK";
            txtTrangThaiTK.ReadOnly = true;
            txtTrangThaiTK.Size = new Size(140, 29);
            txtTrangThaiTK.TabIndex = 11;
            // 
            // lblTrangThaiTK
            // 
            lblTrangThaiTK.AutoSize = true;
            lblTrangThaiTK.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiTK.Location = new Point(520, 74);
            lblTrangThaiTK.Name = "lblTrangThaiTK";
            lblTrangThaiTK.Size = new Size(97, 21);
            lblTrangThaiTK.TabIndex = 10;
            lblTrangThaiTK.Text = "TT tài khoản:";
            // 
            // txtNguoiDang
            // 
            txtNguoiDang.BackColor = Color.WhiteSmoke;
            txtNguoiDang.Font = new Font("Segoe UI", 9.5F);
            txtNguoiDang.Location = new Point(175, 70);
            txtNguoiDang.Name = "txtNguoiDang";
            txtNguoiDang.ReadOnly = true;
            txtNguoiDang.Size = new Size(325, 29);
            txtNguoiDang.TabIndex = 9;
            // 
            // lblNguoiDang
            // 
            lblNguoiDang.AutoSize = true;
            lblNguoiDang.Font = new Font("Segoe UI", 9.5F);
            lblNguoiDang.Location = new Point(18, 74);
            lblNguoiDang.Name = "lblNguoiDang";
            lblNguoiDang.Size = new Size(126, 21);
            lblNguoiDang.TabIndex = 8;
            lblNguoiDang.Text = "Người bình luận:";
            // 
            // txtAdminXuLy
            // 
            txtAdminXuLy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdminXuLy.BackColor = Color.WhiteSmoke;
            txtAdminXuLy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtAdminXuLy.ForeColor = Color.FromArgb(185, 28, 28);
            txtAdminXuLy.Location = new Point(1005, 32);
            txtAdminXuLy.Name = "txtAdminXuLy";
            txtAdminXuLy.ReadOnly = true;
            txtAdminXuLy.Size = new Size(325, 29);
            txtAdminXuLy.TabIndex = 7;
            txtAdminXuLy.Text = "Chưa đăng nhập Admin (Chỉ xem)";
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Segoe UI", 9.5F);
            lblAdmin.Location = new Point(905, 36);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(95, 21);
            lblAdmin.TabIndex = 6;
            lblAdmin.Text = "Admin xử lý:";
            // 
            // txtNguoiBaoCao
            // 
            txtNguoiBaoCao.BackColor = Color.WhiteSmoke;
            txtNguoiBaoCao.Font = new Font("Segoe UI", 9.5F);
            txtNguoiBaoCao.Location = new Point(635, 32);
            txtNguoiBaoCao.Name = "txtNguoiBaoCao";
            txtNguoiBaoCao.ReadOnly = true;
            txtNguoiBaoCao.Size = new Size(250, 29);
            txtNguoiBaoCao.TabIndex = 5;
            // 
            // lblNguoiBaoCao
            // 
            lblNguoiBaoCao.AutoSize = true;
            lblNguoiBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblNguoiBaoCao.Location = new Point(520, 36);
            lblNguoiBaoCao.Name = "lblNguoiBaoCao";
            lblNguoiBaoCao.Size = new Size(115, 21);
            lblNguoiBaoCao.TabIndex = 4;
            lblNguoiBaoCao.Text = "Người báo cáo:";
            // 
            // txtTrangThaiBaoCao
            // 
            txtTrangThaiBaoCao.BackColor = Color.WhiteSmoke;
            txtTrangThaiBaoCao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTrangThaiBaoCao.Location = new Point(360, 32);
            txtTrangThaiBaoCao.Name = "txtTrangThaiBaoCao";
            txtTrangThaiBaoCao.ReadOnly = true;
            txtTrangThaiBaoCao.Size = new Size(140, 29);
            txtTrangThaiBaoCao.TabIndex = 3;
            // 
            // lblTrangThaiBaoCao
            // 
            lblTrangThaiBaoCao.AutoSize = true;
            lblTrangThaiBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiBaoCao.Location = new Point(268, 36);
            lblTrangThaiBaoCao.Name = "lblTrangThaiBaoCao";
            lblTrangThaiBaoCao.Size = new Size(87, 21);
            lblTrangThaiBaoCao.TabIndex = 2;
            lblTrangThaiBaoCao.Text = "TT báo cáo:";
            // 
            // txtMaBaoCao
            // 
            txtMaBaoCao.BackColor = Color.WhiteSmoke;
            txtMaBaoCao.Font = new Font("Segoe UI", 9.5F);
            txtMaBaoCao.Location = new Point(175, 32);
            txtMaBaoCao.Name = "txtMaBaoCao";
            txtMaBaoCao.ReadOnly = true;
            txtMaBaoCao.Size = new Size(80, 29);
            txtMaBaoCao.TabIndex = 1;
            // 
            // lblMaBaoCao
            // 
            lblMaBaoCao.AutoSize = true;
            lblMaBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblMaBaoCao.Location = new Point(18, 36);
            lblMaBaoCao.Name = "lblMaBaoCao";
            lblMaBaoCao.Size = new Size(93, 21);
            lblMaBaoCao.TabIndex = 0;
            lblMaBaoCao.Text = "Mã báo cáo:";
            // 
            // frmXuLyBinhLuanViPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1380, 900);
            Controls.Add(pnlMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1240, 760);
            Name = "frmXuLyBinhLuanViPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Xử lý bình luận vi phạm - Đọc Giả Toàn Trí";
            Load += frmXuLyBinhLuanViPham_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMain.ResumeLayout(false);
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpChiTiet.ResumeLayout(false);
            grpChiTiet.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblTrangThaiCSDL;
        private Button btnLamMoiHeThong;

        private Panel pnlMain;
        private GroupBox grpChiTiet;
        private Label lblMaBaoCao;
        private TextBox txtMaBaoCao;
        private Label lblTrangThaiBaoCao;
        private TextBox txtTrangThaiBaoCao;
        private Label lblNguoiBaoCao;
        private TextBox txtNguoiBaoCao;
        private Label lblAdmin;
        private TextBox txtAdminXuLy;

        private Label lblNguoiDang;
        private TextBox txtNguoiDang;
        private Label lblTrangThaiTK;
        private TextBox txtTrangThaiTK;
        private Label lblTruyenChuong;
        private TextBox txtTruyenChuong;

        private Label lblTrangThaiBL;
        private TextBox txtTrangThaiBL;
        private Label lblNgayBaoCao;
        private TextBox txtNgayBaoCao;
        private Label lblSoBaoCao;
        private TextBox txtSoBaoCao;
        private Label lblLiDoBaoCao;
        private TextBox txtLiDoBaoCao;

        private Label lblNoiDungBL;
        private TextBox txtNoiDungBinhLuan;
        private Label lblGhiChuXuLy;
        private TextBox txtGhiChuXuLy;

        private CheckBox chkKhoaTaiKhoan;
        private Label lblGoiY;
        private Button btnXoaBinhLuan;
        private Button btnAnBinhLuan;
        private Button btnTuChoiBaoCao;
        private Button btnLamMoi;

        private Panel pnlSearch;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocTrangThai;
        private ComboBox cboLocTrangThai;
        private Button btnTimKiem;
        private Button btnTaiLai;
        private Label lblTongKet;

        private GroupBox grpDanhSach;
        private DataGridView dgvBaoCao;
        private DataGridViewTextBoxColumn colMaBaoCao;
        private DataGridViewTextBoxColumn colMaBinhLuan;
        private DataGridViewTextBoxColumn colTenDangNhapNguoiBinhLuan;
        private DataGridViewTextBoxColumn colTenNguoiBinhLuan;
        private DataGridViewTextBoxColumn colTrangThaiTaiKhoan;
        private DataGridViewTextBoxColumn colTenTruyen;
        private DataGridViewTextBoxColumn colViTriBinhLuan;
        private DataGridViewTextBoxColumn colNoiDungBinhLuan;
        private DataGridViewTextBoxColumn colTrangThaiBinhLuan;
        private DataGridViewTextBoxColumn colNguoiBaoCao;
        private DataGridViewTextBoxColumn colLiDo;
        private DataGridViewTextBoxColumn colTrangThaiBaoCao;
        private DataGridViewTextBoxColumn colSoLanBiBaoCao;
        private DataGridViewTextBoxColumn colAdminXuLy;
        private DataGridViewTextBoxColumn colNgayBaoCao;
        private DataGridViewTextBoxColumn colMaNguoiBinhLuan;
        private DataGridViewTextBoxColumn colVaiTroNguoiBinhLuan;
        private DataGridViewTextBoxColumn colNgayBinhLuan;
        private DataGridViewTextBoxColumn colGhiChuXuLy;
        private DataGridViewTextBoxColumn colNgayXuLy;
    }
}
