using System.Drawing;
using System.Windows.Forms;

namespace N7_D19_PM3.GUI
{
    partial class frmQuanLyBaoCaoViPham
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
            DataGridViewCellStyle dataGridViewCellStyle21 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle22 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle30 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle23 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle24 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle25 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle26 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle27 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle28 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle29 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle20 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle19 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            btnLamMoiHeThong = new Button();
            lblTrangThaiCSDL = new Label();
            lblTieuDe = new Label();
            tabMain = new TabControl();
            tpQuanLyXuLy = new TabPage();
            grpDanhSach = new GroupBox();
            dgvBaoCao = new DataGridView();
            colMaBaoCao = new DataGridViewTextBoxColumn();
            colLoaiDoiTuongHienThi = new DataGridViewTextBoxColumn();
            colMaDoiTuong = new DataGridViewTextBoxColumn();
            colTenDoiTuong = new DataGridViewTextBoxColumn();
            colChiTietDoiTuong = new DataGridViewTextBoxColumn();
            colTrangThaiDoiTuong = new DataGridViewTextBoxColumn();
            colNguoiBaoCao = new DataGridViewTextBoxColumn();
            colLiDo = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            colSoBaoCaoCungDoiTuong = new DataGridViewTextBoxColumn();
            colAdminXuLy = new DataGridViewTextBoxColumn();
            colNgayBaoCao = new DataGridViewTextBoxColumn();
            colLoaiDoiTuong = new DataGridViewTextBoxColumn();
            colGhiChuXuLy = new DataGridViewTextBoxColumn();
            colNgayXuLy = new DataGridViewTextBoxColumn();
            pnlSearch = new Panel();
            lblTongKet = new Label();
            btnTaiLai = new Button();
            btnTimKiem = new Button();
            cboLocTrangThai = new ComboBox();
            lblLocTrangThai = new Label();
            cboLocLoai = new ComboBox();
            lblLocLoai = new Label();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            grpChiTiet = new GroupBox();
            btnLamMoiChiTiet = new Button();
            btnTuChoiBaoCao = new Button();
            btnHoanTatXuLy = new Button();
            btnTiepNhanXuLy = new Button();
            lblQuyenHan = new Label();
            cboBienPhap = new ComboBox();
            chkApDungBienPhap = new CheckBox();
            txtGhiChuXuLy = new TextBox();
            lblGhiChuXuLy = new Label();
            txtLiDo = new TextBox();
            lblLiDo = new Label();
            txtSoBaoCao = new TextBox();
            lblSoBaoCao = new Label();
            txtNgayBaoCao = new TextBox();
            lblNgayBaoCao = new Label();
            txtChiTietDT = new TextBox();
            lblChiTietDT = new Label();
            txtNguoiBaoCao = new TextBox();
            lblNguoiBaoCao = new Label();
            txtTrangThaiDT = new TextBox();
            lblTrangThaiDT = new Label();
            txtTenDoiTuong = new TextBox();
            lblTenDoiTuong = new Label();
            txtAdminXuLy = new TextBox();
            lblAdminXuLy = new Label();
            txtLoaiDoiTuong = new TextBox();
            lblLoaiDoiTuong = new Label();
            txtTrangThaiBC = new TextBox();
            lblTrangThaiBC = new Label();
            txtMaBaoCao = new TextBox();
            lblMaBaoCao = new Label();
            tpTiepNhanMoi = new TabPage();
            grpChoXuLyMoi = new GroupBox();
            dgvChoXuLy = new DataGridView();
            colChoMaBaoCao = new DataGridViewTextBoxColumn();
            colChoLoaiDoiTuong = new DataGridViewTextBoxColumn();
            colChoTenDoiTuong = new DataGridViewTextBoxColumn();
            colChoChiTiet = new DataGridViewTextBoxColumn();
            colChoNguoiBaoCao = new DataGridViewTextBoxColumn();
            colChoLiDo = new DataGridViewTextBoxColumn();
            colChoTrangThai = new DataGridViewTextBoxColumn();
            colChoNgayBaoCao = new DataGridViewTextBoxColumn();
            grpTiepNhanMoi = new GroupBox();
            btnLamMoiTiepNhan = new Button();
            btnGuiBaoCao = new Button();
            txtLiDoMoi = new TextBox();
            lblLiDoMoi = new Label();
            txtTrangThaiDoiTuongMoi = new TextBox();
            lblTrangThaiDoiTuongMoi = new Label();
            cboDoiTuongMoi = new ComboBox();
            lblDoiTuongMoi = new Label();
            cboLoaiDoiTuongMoi = new ComboBox();
            lblLoaiDoiTuongMoi = new Label();
            cboNguoiBaoCaoMoi = new ComboBox();
            lblNguoiBaoCaoMoi = new Label();
            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tpQuanLyXuLy.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            pnlSearch.SuspendLayout();
            grpChiTiet.SuspendLayout();
            tpTiepNhanMoi.SuspendLayout();
            grpChoXuLyMoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChoXuLy).BeginInit();
            grpTiepNhanMoi.SuspendLayout();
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
            pnlHeader.Size = new Size(1400, 82);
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
            btnLamMoiHeThong.Location = new Point(1266, 18);
            btnLamMoiHeThong.Name = "btnLamMoiHeThong";
            btnLamMoiHeThong.Size = new Size(112, 46);
            btnLamMoiHeThong.TabIndex = 2;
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
            lblTrangThaiCSDL.Location = new Point(995, 30);
            lblTrangThaiCSDL.Name = "lblTrangThaiCSDL";
            lblTrangThaiCSDL.Size = new Size(230, 21);
            lblTrangThaiCSDL.TabIndex = 1;
            lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(22, 22);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(359, 35);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ BÁO CÁO VI PHẠM";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tpQuanLyXuLy);
            tabMain.Controls.Add(tpTiepNhanMoi);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabMain.ItemSize = new Size(240, 34);
            tabMain.Location = new Point(0, 82);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1400, 838);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.TabIndex = 1;
            // 
            // tpQuanLyXuLy
            // 
            tpQuanLyXuLy.BackColor = Color.WhiteSmoke;
            tpQuanLyXuLy.Controls.Add(grpDanhSach);
            tpQuanLyXuLy.Controls.Add(pnlSearch);
            tpQuanLyXuLy.Controls.Add(grpChiTiet);
            tpQuanLyXuLy.Location = new Point(4, 38);
            tpQuanLyXuLy.Name = "tpQuanLyXuLy";
            tpQuanLyXuLy.Padding = new Padding(12);
            tpQuanLyXuLy.Size = new Size(1392, 796);
            tpQuanLyXuLy.TabIndex = 0;
            tpQuanLyXuLy.Text = "Quản lý & Xử lý báo cáo";
            // 
            // grpDanhSach
            // 
            grpDanhSach.BackColor = Color.White;
            grpDanhSach.Controls.Add(dgvBaoCao);
            grpDanhSach.Dock = DockStyle.Fill;
            grpDanhSach.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDanhSach.Location = new Point(12, 420);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Padding = new Padding(10, 8, 10, 10);
            grpDanhSach.Size = new Size(1368, 364);
            grpDanhSach.TabIndex = 2;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách báo cáo vi phạm (Người dùng, Tác giả, Truyện, Tập, Chương)";
            // 
            // dgvBaoCao
            // 
            dgvBaoCao.AllowUserToAddRows = false;
            dgvBaoCao.AllowUserToDeleteRows = false;
            dataGridViewCellStyle21.BackColor = Color.FromArgb(248, 250, 252);
            dgvBaoCao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle21;
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.BackgroundColor = Color.White;
            dgvBaoCao.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle22.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle22.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle22.ForeColor = Color.White;
            dataGridViewCellStyle22.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = DataGridViewTriState.True;
            dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle22;
            dgvBaoCao.ColumnHeadersHeight = 36;
            dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBaoCao.Columns.AddRange(new DataGridViewColumn[] { colMaBaoCao, colLoaiDoiTuongHienThi, colMaDoiTuong, colTenDoiTuong, colChiTietDoiTuong, colTrangThaiDoiTuong, colNguoiBaoCao, colLiDo, colTrangThai, colSoBaoCaoCungDoiTuong, colAdminXuLy, colNgayBaoCao, colLoaiDoiTuong, colGhiChuXuLy, colNgayXuLy });
            dataGridViewCellStyle30.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle30.BackColor = Color.White;
            dataGridViewCellStyle30.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle30.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle30.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle30.SelectionForeColor = Color.Black;
            dataGridViewCellStyle30.WrapMode = DataGridViewTriState.False;
            dgvBaoCao.DefaultCellStyle = dataGridViewCellStyle30;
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
            dgvBaoCao.Size = new Size(1348, 324);
            dgvBaoCao.TabIndex = 0;
            dgvBaoCao.CellClick += dgvBaoCao_CellClick;
            dgvBaoCao.CellFormatting += dgvBaoCao_CellFormatting;
            // 
            // colMaBaoCao
            // 
            colMaBaoCao.DataPropertyName = "MaBaoCao";
            dataGridViewCellStyle23.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaBaoCao.DefaultCellStyle = dataGridViewCellStyle23;
            colMaBaoCao.FillWeight = 46F;
            colMaBaoCao.HeaderText = "Mã BC";
            colMaBaoCao.MinimumWidth = 6;
            colMaBaoCao.Name = "colMaBaoCao";
            colMaBaoCao.ReadOnly = true;
            // 
            // colLoaiDoiTuongHienThi
            // 
            colLoaiDoiTuongHienThi.DataPropertyName = "LoaiDoiTuongHienThi";
            dataGridViewCellStyle24.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colLoaiDoiTuongHienThi.DefaultCellStyle = dataGridViewCellStyle24;
            colLoaiDoiTuongHienThi.FillWeight = 82F;
            colLoaiDoiTuongHienThi.HeaderText = "Đối tượng";
            colLoaiDoiTuongHienThi.MinimumWidth = 6;
            colLoaiDoiTuongHienThi.Name = "colLoaiDoiTuongHienThi";
            colLoaiDoiTuongHienThi.ReadOnly = true;
            // 
            // colMaDoiTuong
            // 
            colMaDoiTuong.DataPropertyName = "MaDoiTuong";
            dataGridViewCellStyle25.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMaDoiTuong.DefaultCellStyle = dataGridViewCellStyle25;
            colMaDoiTuong.FillWeight = 48F;
            colMaDoiTuong.HeaderText = "Mã ĐT";
            colMaDoiTuong.MinimumWidth = 6;
            colMaDoiTuong.Name = "colMaDoiTuong";
            colMaDoiTuong.ReadOnly = true;
            // 
            // colTenDoiTuong
            // 
            colTenDoiTuong.DataPropertyName = "TenDoiTuong";
            colTenDoiTuong.FillWeight = 135F;
            colTenDoiTuong.HeaderText = "Tên đối tượng";
            colTenDoiTuong.MinimumWidth = 6;
            colTenDoiTuong.Name = "colTenDoiTuong";
            colTenDoiTuong.ReadOnly = true;
            // 
            // colChiTietDoiTuong
            // 
            colChiTietDoiTuong.DataPropertyName = "ChiTietDoiTuong";
            colChiTietDoiTuong.FillWeight = 155F;
            colChiTietDoiTuong.HeaderText = "Chi tiết";
            colChiTietDoiTuong.MinimumWidth = 6;
            colChiTietDoiTuong.Name = "colChiTietDoiTuong";
            colChiTietDoiTuong.ReadOnly = true;
            // 
            // colTrangThaiDoiTuong
            // 
            colTrangThaiDoiTuong.DataPropertyName = "TrangThaiDoiTuong";
            dataGridViewCellStyle26.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThaiDoiTuong.DefaultCellStyle = dataGridViewCellStyle26;
            colTrangThaiDoiTuong.FillWeight = 92F;
            colTrangThaiDoiTuong.HeaderText = "TT đối tượng";
            colTrangThaiDoiTuong.MinimumWidth = 6;
            colTrangThaiDoiTuong.Name = "colTrangThaiDoiTuong";
            colTrangThaiDoiTuong.ReadOnly = true;
            // 
            // colNguoiBaoCao
            // 
            colNguoiBaoCao.DataPropertyName = "NguoiBaoCao";
            colNguoiBaoCao.FillWeight = 115F;
            colNguoiBaoCao.HeaderText = "Người báo cáo";
            colNguoiBaoCao.MinimumWidth = 6;
            colNguoiBaoCao.Name = "colNguoiBaoCao";
            colNguoiBaoCao.ReadOnly = true;
            // 
            // colLiDo
            // 
            colLiDo.DataPropertyName = "LiDo";
            colLiDo.FillWeight = 155F;
            colLiDo.HeaderText = "Lý do báo cáo";
            colLiDo.MinimumWidth = 6;
            colLiDo.Name = "colLiDo";
            colLiDo.ReadOnly = true;
            // 
            // colTrangThai
            // 
            colTrangThai.DataPropertyName = "TrangThai";
            dataGridViewCellStyle27.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTrangThai.DefaultCellStyle = dataGridViewCellStyle27;
            colTrangThai.FillWeight = 82F;
            colTrangThai.HeaderText = "TT báo cáo";
            colTrangThai.MinimumWidth = 6;
            colTrangThai.Name = "colTrangThai";
            colTrangThai.ReadOnly = true;
            // 
            // colSoBaoCaoCungDoiTuong
            // 
            colSoBaoCaoCungDoiTuong.DataPropertyName = "SoBaoCaoCungDoiTuong";
            dataGridViewCellStyle28.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoBaoCaoCungDoiTuong.DefaultCellStyle = dataGridViewCellStyle28;
            colSoBaoCaoCungDoiTuong.FillWeight = 48F;
            colSoBaoCaoCungDoiTuong.HeaderText = "Số BC";
            colSoBaoCaoCungDoiTuong.MinimumWidth = 6;
            colSoBaoCaoCungDoiTuong.Name = "colSoBaoCaoCungDoiTuong";
            colSoBaoCaoCungDoiTuong.ReadOnly = true;
            // 
            // colAdminXuLy
            // 
            colAdminXuLy.DataPropertyName = "AdminXuLy";
            colAdminXuLy.FillWeight = 105F;
            colAdminXuLy.HeaderText = "Admin xử lý";
            colAdminXuLy.MinimumWidth = 6;
            colAdminXuLy.Name = "colAdminXuLy";
            colAdminXuLy.ReadOnly = true;
            // 
            // colNgayBaoCao
            // 
            colNgayBaoCao.DataPropertyName = "NgayBaoCao";
            dataGridViewCellStyle29.Format = "dd/MM/yyyy HH:mm";
            colNgayBaoCao.DefaultCellStyle = dataGridViewCellStyle29;
            colNgayBaoCao.FillWeight = 108F;
            colNgayBaoCao.HeaderText = "Ngày báo cáo";
            colNgayBaoCao.MinimumWidth = 6;
            colNgayBaoCao.Name = "colNgayBaoCao";
            colNgayBaoCao.ReadOnly = true;
            // 
            // colLoaiDoiTuong
            // 
            colLoaiDoiTuong.DataPropertyName = "LoaiDoiTuong";
            colLoaiDoiTuong.HeaderText = "Mã loại";
            colLoaiDoiTuong.MinimumWidth = 6;
            colLoaiDoiTuong.Name = "colLoaiDoiTuong";
            colLoaiDoiTuong.ReadOnly = true;
            colLoaiDoiTuong.Visible = false;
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
            pnlSearch.Controls.Add(cboLocLoai);
            pnlSearch.Controls.Add(lblLocLoai);
            pnlSearch.Controls.Add(txtTimKiem);
            pnlSearch.Controls.Add(lblTimKiem);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(12, 358);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1368, 62);
            pnlSearch.TabIndex = 1;
            // 
            // lblTongKet
            // 
            lblTongKet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTongKet.AutoSize = true;
            lblTongKet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTongKet.ForeColor = Color.FromArgb(30, 41, 59);
            lblTongKet.Location = new Point(1178, 19);
            lblTongKet.Name = "lblTongKet";
            lblTongKet.Size = new Size(151, 21);
            lblTongKet.TabIndex = 8;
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
            btnTaiLai.Location = new Point(870, 11);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(88, 38);
            btnTaiLai.TabIndex = 7;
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
            btnTimKiem.Location = new Point(763, 11);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(98, 38);
            btnTimKiem.TabIndex = 6;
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
            cboLocTrangThai.Location = new Point(614, 15);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(135, 29);
            cboLocTrangThai.TabIndex = 5;
            cboLocTrangThai.SelectedIndexChanged += cboLocFilter_SelectedIndexChanged;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            lblLocTrangThai.Location = new Point(524, 19);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(82, 21);
            lblLocTrangThai.TabIndex = 4;
            lblLocTrangThai.Text = "Trạng thái:";
            // 
            // cboLocLoai
            // 
            cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoai.Font = new Font("Segoe UI", 9.5F);
            cboLocLoai.FormattingEnabled = true;
            cboLocLoai.Items.AddRange(new object[] { "Tất cả", "NguoiDung", "TacGia", "Truyen", "Tap", "Chuong" });
            cboLocLoai.Location = new Point(375, 15);
            cboLocLoai.Name = "cboLocLoai";
            cboLocLoai.Size = new Size(135, 29);
            cboLocLoai.TabIndex = 3;
            cboLocLoai.SelectedIndexChanged += cboLocFilter_SelectedIndexChanged;
            // 
            // lblLocLoai
            // 
            lblLocLoai.AutoSize = true;
            lblLocLoai.Font = new Font("Segoe UI", 9.5F);
            lblLocLoai.Location = new Point(287, 19);
            lblLocLoai.Name = "lblLocLoai";
            lblLocLoai.Size = new Size(83, 21);
            lblLocLoai.TabIndex = 2;
            lblLocLoai.Text = "Đối tượng:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(98, 15);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(175, 29);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F);
            lblTimKiem.Location = new Point(16, 19);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(77, 21);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // grpChiTiet
            // 
            grpChiTiet.BackColor = Color.White;
            grpChiTiet.Controls.Add(btnLamMoiChiTiet);
            grpChiTiet.Controls.Add(btnTuChoiBaoCao);
            grpChiTiet.Controls.Add(btnHoanTatXuLy);
            grpChiTiet.Controls.Add(btnTiepNhanXuLy);
            grpChiTiet.Controls.Add(lblQuyenHan);
            grpChiTiet.Controls.Add(cboBienPhap);
            grpChiTiet.Controls.Add(chkApDungBienPhap);
            grpChiTiet.Controls.Add(txtGhiChuXuLy);
            grpChiTiet.Controls.Add(lblGhiChuXuLy);
            grpChiTiet.Controls.Add(txtLiDo);
            grpChiTiet.Controls.Add(lblLiDo);
            grpChiTiet.Controls.Add(txtSoBaoCao);
            grpChiTiet.Controls.Add(lblSoBaoCao);
            grpChiTiet.Controls.Add(txtNgayBaoCao);
            grpChiTiet.Controls.Add(lblNgayBaoCao);
            grpChiTiet.Controls.Add(txtChiTietDT);
            grpChiTiet.Controls.Add(lblChiTietDT);
            grpChiTiet.Controls.Add(txtNguoiBaoCao);
            grpChiTiet.Controls.Add(lblNguoiBaoCao);
            grpChiTiet.Controls.Add(txtTrangThaiDT);
            grpChiTiet.Controls.Add(lblTrangThaiDT);
            grpChiTiet.Controls.Add(txtTenDoiTuong);
            grpChiTiet.Controls.Add(lblTenDoiTuong);
            grpChiTiet.Controls.Add(txtAdminXuLy);
            grpChiTiet.Controls.Add(lblAdminXuLy);
            grpChiTiet.Controls.Add(txtLoaiDoiTuong);
            grpChiTiet.Controls.Add(lblLoaiDoiTuong);
            grpChiTiet.Controls.Add(txtTrangThaiBC);
            grpChiTiet.Controls.Add(lblTrangThaiBC);
            grpChiTiet.Controls.Add(txtMaBaoCao);
            grpChiTiet.Controls.Add(lblMaBaoCao);
            grpChiTiet.Dock = DockStyle.Top;
            grpChiTiet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpChiTiet.Location = new Point(12, 12);
            grpChiTiet.Name = "grpChiTiet";
            grpChiTiet.Size = new Size(1368, 346);
            grpChiTiet.TabIndex = 0;
            grpChiTiet.TabStop = false;
            grpChiTiet.Text = "Thông tin chi tiết & Xử lý báo cáo vi phạm";
            // 
            // btnLamMoiChiTiet
            // 
            btnLamMoiChiTiet.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoiChiTiet.Cursor = Cursors.Hand;
            btnLamMoiChiTiet.FlatAppearance.BorderSize = 0;
            btnLamMoiChiTiet.FlatStyle = FlatStyle.Flat;
            btnLamMoiChiTiet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoiChiTiet.ForeColor = Color.White;
            btnLamMoiChiTiet.Location = new Point(755, 280);
            btnLamMoiChiTiet.Name = "btnLamMoiChiTiet";
            btnLamMoiChiTiet.Size = new Size(135, 46);
            btnLamMoiChiTiet.TabIndex = 30;
            btnLamMoiChiTiet.Text = "Nhập mới";
            btnLamMoiChiTiet.UseVisualStyleBackColor = false;
            btnLamMoiChiTiet.Click += btnLamMoiChiTiet_Click;
            // 
            // btnTuChoiBaoCao
            // 
            btnTuChoiBaoCao.BackColor = Color.FromArgb(220, 53, 69);
            btnTuChoiBaoCao.Cursor = Cursors.Hand;
            btnTuChoiBaoCao.Enabled = false;
            btnTuChoiBaoCao.FlatAppearance.BorderSize = 0;
            btnTuChoiBaoCao.FlatStyle = FlatStyle.Flat;
            btnTuChoiBaoCao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTuChoiBaoCao.ForeColor = Color.White;
            btnTuChoiBaoCao.Location = new Point(565, 280);
            btnTuChoiBaoCao.Name = "btnTuChoiBaoCao";
            btnTuChoiBaoCao.Size = new Size(175, 46);
            btnTuChoiBaoCao.TabIndex = 29;
            btnTuChoiBaoCao.Text = "Từ chối báo cáo";
            btnTuChoiBaoCao.UseVisualStyleBackColor = false;
            btnTuChoiBaoCao.Click += btnTuChoiBaoCao_Click;
            // 
            // btnHoanTatXuLy
            // 
            btnHoanTatXuLy.BackColor = Color.FromArgb(22, 163, 74);
            btnHoanTatXuLy.Cursor = Cursors.Hand;
            btnHoanTatXuLy.Enabled = false;
            btnHoanTatXuLy.FlatAppearance.BorderSize = 0;
            btnHoanTatXuLy.FlatStyle = FlatStyle.Flat;
            btnHoanTatXuLy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnHoanTatXuLy.ForeColor = Color.White;
            btnHoanTatXuLy.Location = new Point(365, 280);
            btnHoanTatXuLy.Name = "btnHoanTatXuLy";
            btnHoanTatXuLy.Size = new Size(185, 46);
            btnHoanTatXuLy.TabIndex = 28;
            btnHoanTatXuLy.Text = "Hoàn tất xử lý";
            btnHoanTatXuLy.UseVisualStyleBackColor = false;
            btnHoanTatXuLy.Click += btnHoanTatXuLy_Click;
            // 
            // btnTiepNhanXuLy
            // 
            btnTiepNhanXuLy.BackColor = Color.FromArgb(37, 99, 235);
            btnTiepNhanXuLy.Cursor = Cursors.Hand;
            btnTiepNhanXuLy.Enabled = false;
            btnTiepNhanXuLy.FlatAppearance.BorderSize = 0;
            btnTiepNhanXuLy.FlatStyle = FlatStyle.Flat;
            btnTiepNhanXuLy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTiepNhanXuLy.ForeColor = Color.White;
            btnTiepNhanXuLy.Location = new Point(165, 280);
            btnTiepNhanXuLy.Name = "btnTiepNhanXuLy";
            btnTiepNhanXuLy.Size = new Size(185, 46);
            btnTiepNhanXuLy.TabIndex = 27;
            btnTiepNhanXuLy.Text = "Tiếp nhận xử lý";
            btnTiepNhanXuLy.UseVisualStyleBackColor = false;
            btnTiepNhanXuLy.Click += btnTiepNhanXuLy_Click;
            // 
            // lblQuyenHan
            // 
            lblQuyenHan.AutoSize = true;
            lblQuyenHan.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblQuyenHan.ForeColor = Color.FromArgb(185, 28, 28);
            lblQuyenHan.Location = new Point(792, 242);
            lblQuyenHan.Name = "lblQuyenHan";
            lblQuyenHan.Size = new Size(320, 20);
            lblQuyenHan.TabIndex = 26;
            lblQuyenHan.Text = "Chưa đăng nhập Admin: chỉ xem, chưa thể xử lý.";
            // 
            // cboBienPhap
            // 
            cboBienPhap.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBienPhap.Enabled = false;
            cboBienPhap.Font = new Font("Segoe UI", 9.5F);
            cboBienPhap.FormattingEnabled = true;
            cboBienPhap.Location = new Point(465, 238);
            cboBienPhap.Name = "cboBienPhap";
            cboBienPhap.Size = new Size(310, 29);
            cboBienPhap.TabIndex = 25;
            // 
            // chkApDungBienPhap
            // 
            chkApDungBienPhap.AutoSize = true;
            chkApDungBienPhap.Cursor = Cursors.Hand;
            chkApDungBienPhap.Enabled = false;
            chkApDungBienPhap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkApDungBienPhap.ForeColor = Color.FromArgb(185, 28, 28);
            chkApDungBienPhap.Location = new Point(165, 240);
            chkApDungBienPhap.Name = "chkApDungBienPhap";
            chkApDungBienPhap.Size = new Size(290, 25);
            chkApDungBienPhap.TabIndex = 24;
            chkApDungBienPhap.Text = "Áp dụng biện pháp lên đối tượng:";
            chkApDungBienPhap.UseVisualStyleBackColor = true;
            chkApDungBienPhap.CheckedChanged += chkApDungBienPhap_CheckedChanged;
            // 
            // txtGhiChuXuLy
            // 
            txtGhiChuXuLy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGhiChuXuLy.BackColor = Color.WhiteSmoke;
            txtGhiChuXuLy.Font = new Font("Segoe UI", 9.5F);
            txtGhiChuXuLy.Location = new Point(835, 148);
            txtGhiChuXuLy.Multiline = true;
            txtGhiChuXuLy.Name = "txtGhiChuXuLy";
            txtGhiChuXuLy.ReadOnly = true;
            txtGhiChuXuLy.ScrollBars = ScrollBars.Vertical;
            txtGhiChuXuLy.Size = new Size(515, 76);
            txtGhiChuXuLy.TabIndex = 23;
            // 
            // lblGhiChuXuLy
            // 
            lblGhiChuXuLy.AutoSize = true;
            lblGhiChuXuLy.Font = new Font("Segoe UI", 9.5F);
            lblGhiChuXuLy.Location = new Point(722, 152);
            lblGhiChuXuLy.Name = "lblGhiChuXuLy";
            lblGhiChuXuLy.Size = new Size(102, 21);
            lblGhiChuXuLy.TabIndex = 22;
            lblGhiChuXuLy.Text = "Ghi chú xử lý:";
            // 
            // txtLiDo
            // 
            txtLiDo.BackColor = Color.FromArgb(255, 251, 235);
            txtLiDo.Font = new Font("Segoe UI", 9.5F);
            txtLiDo.Location = new Point(165, 148);
            txtLiDo.Multiline = true;
            txtLiDo.Name = "txtLiDo";
            txtLiDo.ReadOnly = true;
            txtLiDo.ScrollBars = ScrollBars.Vertical;
            txtLiDo.Size = new Size(540, 76);
            txtLiDo.TabIndex = 21;
            // 
            // lblLiDo
            // 
            lblLiDo.AutoSize = true;
            lblLiDo.Font = new Font("Segoe UI", 9.5F);
            lblLiDo.Location = new Point(18, 152);
            lblLiDo.Name = "lblLiDo";
            lblLiDo.Size = new Size(108, 21);
            lblLiDo.TabIndex = 20;
            lblLiDo.Text = "Lý do báo cáo:";
            // 
            // txtSoBaoCao
            // 
            txtSoBaoCao.BackColor = Color.WhiteSmoke;
            txtSoBaoCao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtSoBaoCao.Location = new Point(1110, 108);
            txtSoBaoCao.Name = "txtSoBaoCao";
            txtSoBaoCao.ReadOnly = true;
            txtSoBaoCao.Size = new Size(75, 29);
            txtSoBaoCao.TabIndex = 19;
            txtSoBaoCao.TextAlign = HorizontalAlignment.Center;
            // 
            // lblSoBaoCao
            // 
            lblSoBaoCao.AutoSize = true;
            lblSoBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblSoBaoCao.Location = new Point(1026, 112);
            lblSoBaoCao.Name = "lblSoBaoCao";
            lblSoBaoCao.Size = new Size(79, 21);
            lblSoBaoCao.TabIndex = 18;
            lblSoBaoCao.Text = "Số lần BC:";
            // 
            // txtNgayBaoCao
            // 
            txtNgayBaoCao.BackColor = Color.WhiteSmoke;
            txtNgayBaoCao.Font = new Font("Segoe UI", 9.5F);
            txtNgayBaoCao.Location = new Point(835, 108);
            txtNgayBaoCao.Name = "txtNgayBaoCao";
            txtNgayBaoCao.ReadOnly = true;
            txtNgayBaoCao.Size = new Size(175, 29);
            txtNgayBaoCao.TabIndex = 17;
            // 
            // lblNgayBaoCao
            // 
            lblNgayBaoCao.AutoSize = true;
            lblNgayBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblNgayBaoCao.Location = new Point(722, 112);
            lblNgayBaoCao.Name = "lblNgayBaoCao";
            lblNgayBaoCao.Size = new Size(108, 21);
            lblNgayBaoCao.TabIndex = 16;
            lblNgayBaoCao.Text = "Ngày báo cáo:";
            // 
            // txtChiTietDT
            // 
            txtChiTietDT.BackColor = Color.WhiteSmoke;
            txtChiTietDT.Font = new Font("Segoe UI", 9.5F);
            txtChiTietDT.Location = new Point(165, 108);
            txtChiTietDT.Name = "txtChiTietDT";
            txtChiTietDT.ReadOnly = true;
            txtChiTietDT.Size = new Size(540, 29);
            txtChiTietDT.TabIndex = 15;
            // 
            // lblChiTietDT
            // 
            lblChiTietDT.AutoSize = true;
            lblChiTietDT.Font = new Font("Segoe UI", 9.5F);
            lblChiTietDT.Location = new Point(18, 112);
            lblChiTietDT.Name = "lblChiTietDT";
            lblChiTietDT.Size = new Size(134, 21);
            lblChiTietDT.TabIndex = 14;
            lblChiTietDT.Text = "Chi tiết đối tượng:";
            // 
            // txtNguoiBaoCao
            // 
            txtNguoiBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNguoiBaoCao.BackColor = Color.WhiteSmoke;
            txtNguoiBaoCao.Font = new Font("Segoe UI", 9.5F);
            txtNguoiBaoCao.Location = new Point(990, 70);
            txtNguoiBaoCao.Name = "txtNguoiBaoCao";
            txtNguoiBaoCao.ReadOnly = true;
            txtNguoiBaoCao.Size = new Size(360, 29);
            txtNguoiBaoCao.TabIndex = 13;
            // 
            // lblNguoiBaoCao
            // 
            lblNguoiBaoCao.AutoSize = true;
            lblNguoiBaoCao.Font = new Font("Segoe UI", 9.5F);
            lblNguoiBaoCao.Location = new Point(872, 74);
            lblNguoiBaoCao.Name = "lblNguoiBaoCao";
            lblNguoiBaoCao.Size = new Size(115, 21);
            lblNguoiBaoCao.TabIndex = 12;
            lblNguoiBaoCao.Text = "Người báo cáo:";
            // 
            // txtTrangThaiDT
            // 
            txtTrangThaiDT.BackColor = Color.WhiteSmoke;
            txtTrangThaiDT.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTrangThaiDT.Location = new Point(660, 70);
            txtTrangThaiDT.Name = "txtTrangThaiDT";
            txtTrangThaiDT.ReadOnly = true;
            txtTrangThaiDT.Size = new Size(195, 29);
            txtTrangThaiDT.TabIndex = 11;
            // 
            // lblTrangThaiDT
            // 
            lblTrangThaiDT.AutoSize = true;
            lblTrangThaiDT.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiDT.Location = new Point(552, 74);
            lblTrangThaiDT.Name = "lblTrangThaiDT";
            lblTrangThaiDT.Size = new Size(101, 21);
            lblTrangThaiDT.TabIndex = 10;
            lblTrangThaiDT.Text = "TT đối tượng:";
            // 
            // txtTenDoiTuong
            // 
            txtTenDoiTuong.BackColor = Color.WhiteSmoke;
            txtTenDoiTuong.Font = new Font("Segoe UI", 9.5F);
            txtTenDoiTuong.Location = new Point(165, 70);
            txtTenDoiTuong.Name = "txtTenDoiTuong";
            txtTenDoiTuong.ReadOnly = true;
            txtTenDoiTuong.Size = new Size(370, 29);
            txtTenDoiTuong.TabIndex = 9;
            // 
            // lblTenDoiTuong
            // 
            lblTenDoiTuong.AutoSize = true;
            lblTenDoiTuong.Font = new Font("Segoe UI", 9.5F);
            lblTenDoiTuong.Location = new Point(18, 74);
            lblTenDoiTuong.Name = "lblTenDoiTuong";
            lblTenDoiTuong.Size = new Size(143, 21);
            lblTenDoiTuong.TabIndex = 8;
            lblTenDoiTuong.Text = "Đối tượng vi phạm:";
            // 
            // txtAdminXuLy
            // 
            txtAdminXuLy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAdminXuLy.BackColor = Color.WhiteSmoke;
            txtAdminXuLy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtAdminXuLy.ForeColor = Color.FromArgb(185, 28, 28);
            txtAdminXuLy.Location = new Point(890, 32);
            txtAdminXuLy.Name = "txtAdminXuLy";
            txtAdminXuLy.ReadOnly = true;
            txtAdminXuLy.Size = new Size(460, 29);
            txtAdminXuLy.TabIndex = 7;
            txtAdminXuLy.Text = "Chưa đăng nhập Admin (Chỉ xem)";
            // 
            // lblAdminXuLy
            // 
            lblAdminXuLy.AutoSize = true;
            lblAdminXuLy.Font = new Font("Segoe UI", 9.5F);
            lblAdminXuLy.Location = new Point(788, 36);
            lblAdminXuLy.Name = "lblAdminXuLy";
            lblAdminXuLy.Size = new Size(95, 21);
            lblAdminXuLy.TabIndex = 6;
            lblAdminXuLy.Text = "Admin xử lý:";
            // 
            // txtLoaiDoiTuong
            // 
            txtLoaiDoiTuong.BackColor = Color.WhiteSmoke;
            txtLoaiDoiTuong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtLoaiDoiTuong.Location = new Point(620, 32);
            txtLoaiDoiTuong.Name = "txtLoaiDoiTuong";
            txtLoaiDoiTuong.ReadOnly = true;
            txtLoaiDoiTuong.Size = new Size(150, 29);
            txtLoaiDoiTuong.TabIndex = 5;
            // 
            // lblLoaiDoiTuong
            // 
            lblLoaiDoiTuong.AutoSize = true;
            lblLoaiDoiTuong.Font = new Font("Segoe UI", 9.5F);
            lblLoaiDoiTuong.Location = new Point(502, 36);
            lblLoaiDoiTuong.Name = "lblLoaiDoiTuong";
            lblLoaiDoiTuong.Size = new Size(114, 21);
            lblLoaiDoiTuong.TabIndex = 4;
            lblLoaiDoiTuong.Text = "Loại đối tượng:";
            // 
            // txtTrangThaiBC
            // 
            txtTrangThaiBC.BackColor = Color.WhiteSmoke;
            txtTrangThaiBC.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTrangThaiBC.Location = new Point(350, 32);
            txtTrangThaiBC.Name = "txtTrangThaiBC";
            txtTrangThaiBC.ReadOnly = true;
            txtTrangThaiBC.Size = new Size(135, 29);
            txtTrangThaiBC.TabIndex = 3;
            // 
            // lblTrangThaiBC
            // 
            lblTrangThaiBC.AutoSize = true;
            lblTrangThaiBC.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiBC.Location = new Point(258, 36);
            lblTrangThaiBC.Name = "lblTrangThaiBC";
            lblTrangThaiBC.Size = new Size(87, 21);
            lblTrangThaiBC.TabIndex = 2;
            lblTrangThaiBC.Text = "TT báo cáo:";
            // 
            // txtMaBaoCao
            // 
            txtMaBaoCao.BackColor = Color.WhiteSmoke;
            txtMaBaoCao.Font = new Font("Segoe UI", 9.5F);
            txtMaBaoCao.Location = new Point(165, 32);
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
            // tpTiepNhanMoi
            // 
            tpTiepNhanMoi.BackColor = Color.WhiteSmoke;
            tpTiepNhanMoi.Controls.Add(grpChoXuLyMoi);
            tpTiepNhanMoi.Controls.Add(grpTiepNhanMoi);
            tpTiepNhanMoi.Location = new Point(4, 38);
            tpTiepNhanMoi.Name = "tpTiepNhanMoi";
            tpTiepNhanMoi.Padding = new Padding(12);
            tpTiepNhanMoi.Size = new Size(1392, 796);
            tpTiepNhanMoi.TabIndex = 1;
            tpTiepNhanMoi.Text = "Tiếp nhận báo cáo mới";
            // 
            // grpChoXuLyMoi
            // 
            grpChoXuLyMoi.BackColor = Color.White;
            grpChoXuLyMoi.Controls.Add(dgvChoXuLy);
            grpChoXuLyMoi.Dock = DockStyle.Fill;
            grpChoXuLyMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpChoXuLyMoi.Location = new Point(12, 298);
            grpChoXuLyMoi.Name = "grpChoXuLyMoi";
            grpChoXuLyMoi.Padding = new Padding(10, 8, 10, 10);
            grpChoXuLyMoi.Size = new Size(1368, 486);
            grpChoXuLyMoi.TabIndex = 1;
            grpChoXuLyMoi.TabStop = false;
            grpChoXuLyMoi.Text = "Danh sách báo cáo đang chờ xử lý";
            // 
            // dgvChoXuLy
            // 
            dgvChoXuLy.AllowUserToAddRows = false;
            dgvChoXuLy.AllowUserToDeleteRows = false;
            dataGridViewCellStyle16.BackColor = Color.FromArgb(248, 250, 252);
            dgvChoXuLy.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            dgvChoXuLy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChoXuLy.BackgroundColor = Color.White;
            dgvChoXuLy.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle17.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle17.ForeColor = Color.White;
            dataGridViewCellStyle17.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
            dgvChoXuLy.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            dgvChoXuLy.ColumnHeadersHeight = 36;
            dgvChoXuLy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChoXuLy.Columns.AddRange(new DataGridViewColumn[] { colChoMaBaoCao, colChoLoaiDoiTuong, colChoTenDoiTuong, colChoChiTiet, colChoNguoiBaoCao, colChoLiDo, colChoTrangThai, colChoNgayBaoCao });
            dataGridViewCellStyle20.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = Color.White;
            dataGridViewCellStyle20.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle20.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle20.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle20.SelectionForeColor = Color.Black;
            dataGridViewCellStyle20.WrapMode = DataGridViewTriState.False;
            dgvChoXuLy.DefaultCellStyle = dataGridViewCellStyle20;
            dgvChoXuLy.Dock = DockStyle.Fill;
            dgvChoXuLy.EnableHeadersVisualStyles = false;
            dgvChoXuLy.GridColor = Color.FromArgb(226, 232, 240);
            dgvChoXuLy.Location = new Point(10, 30);
            dgvChoXuLy.MultiSelect = false;
            dgvChoXuLy.Name = "dgvChoXuLy";
            dgvChoXuLy.ReadOnly = true;
            dgvChoXuLy.RowHeadersVisible = false;
            dgvChoXuLy.RowHeadersWidth = 51;
            dgvChoXuLy.RowTemplate.Height = 30;
            dgvChoXuLy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChoXuLy.Size = new Size(1348, 446);
            dgvChoXuLy.TabIndex = 0;
            // 
            // colChoMaBaoCao
            // 
            colChoMaBaoCao.DataPropertyName = "MaBaoCao";
            dataGridViewCellStyle18.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colChoMaBaoCao.DefaultCellStyle = dataGridViewCellStyle18;
            colChoMaBaoCao.FillWeight = 50F;
            colChoMaBaoCao.HeaderText = "Mã BC";
            colChoMaBaoCao.MinimumWidth = 6;
            colChoMaBaoCao.Name = "colChoMaBaoCao";
            colChoMaBaoCao.ReadOnly = true;
            // 
            // colChoLoaiDoiTuong
            // 
            colChoLoaiDoiTuong.DataPropertyName = "LoaiDoiTuongHienThi";
            colChoLoaiDoiTuong.FillWeight = 85F;
            colChoLoaiDoiTuong.HeaderText = "Đối tượng";
            colChoLoaiDoiTuong.MinimumWidth = 6;
            colChoLoaiDoiTuong.Name = "colChoLoaiDoiTuong";
            colChoLoaiDoiTuong.ReadOnly = true;
            // 
            // colChoTenDoiTuong
            // 
            colChoTenDoiTuong.DataPropertyName = "TenDoiTuong";
            colChoTenDoiTuong.FillWeight = 140F;
            colChoTenDoiTuong.HeaderText = "Tên đối tượng";
            colChoTenDoiTuong.MinimumWidth = 6;
            colChoTenDoiTuong.Name = "colChoTenDoiTuong";
            colChoTenDoiTuong.ReadOnly = true;
            // 
            // colChoChiTiet
            // 
            colChoChiTiet.DataPropertyName = "ChiTietDoiTuong";
            colChoChiTiet.FillWeight = 160F;
            colChoChiTiet.HeaderText = "Chi tiết";
            colChoChiTiet.MinimumWidth = 6;
            colChoChiTiet.Name = "colChoChiTiet";
            colChoChiTiet.ReadOnly = true;
            // 
            // colChoNguoiBaoCao
            // 
            colChoNguoiBaoCao.DataPropertyName = "NguoiBaoCao";
            colChoNguoiBaoCao.FillWeight = 120F;
            colChoNguoiBaoCao.HeaderText = "Người báo cáo";
            colChoNguoiBaoCao.MinimumWidth = 6;
            colChoNguoiBaoCao.Name = "colChoNguoiBaoCao";
            colChoNguoiBaoCao.ReadOnly = true;
            // 
            // colChoLiDo
            // 
            colChoLiDo.DataPropertyName = "LiDo";
            colChoLiDo.FillWeight = 175F;
            colChoLiDo.HeaderText = "Lý do báo cáo";
            colChoLiDo.MinimumWidth = 6;
            colChoLiDo.Name = "colChoLiDo";
            colChoLiDo.ReadOnly = true;
            // 
            // colChoTrangThai
            // 
            colChoTrangThai.DataPropertyName = "TrangThai";
            colChoTrangThai.FillWeight = 80F;
            colChoTrangThai.HeaderText = "Trạng thái";
            colChoTrangThai.MinimumWidth = 6;
            colChoTrangThai.Name = "colChoTrangThai";
            colChoTrangThai.ReadOnly = true;
            // 
            // colChoNgayBaoCao
            // 
            colChoNgayBaoCao.DataPropertyName = "NgayBaoCao";
            dataGridViewCellStyle19.Format = "dd/MM/yyyy HH:mm";
            colChoNgayBaoCao.DefaultCellStyle = dataGridViewCellStyle19;
            colChoNgayBaoCao.FillWeight = 110F;
            colChoNgayBaoCao.HeaderText = "Ngày báo cáo";
            colChoNgayBaoCao.MinimumWidth = 6;
            colChoNgayBaoCao.Name = "colChoNgayBaoCao";
            colChoNgayBaoCao.ReadOnly = true;
            // 
            // grpTiepNhanMoi
            // 
            grpTiepNhanMoi.BackColor = Color.White;
            grpTiepNhanMoi.Controls.Add(btnLamMoiTiepNhan);
            grpTiepNhanMoi.Controls.Add(btnGuiBaoCao);
            grpTiepNhanMoi.Controls.Add(txtLiDoMoi);
            grpTiepNhanMoi.Controls.Add(lblLiDoMoi);
            grpTiepNhanMoi.Controls.Add(txtTrangThaiDoiTuongMoi);
            grpTiepNhanMoi.Controls.Add(lblTrangThaiDoiTuongMoi);
            grpTiepNhanMoi.Controls.Add(cboDoiTuongMoi);
            grpTiepNhanMoi.Controls.Add(lblDoiTuongMoi);
            grpTiepNhanMoi.Controls.Add(cboLoaiDoiTuongMoi);
            grpTiepNhanMoi.Controls.Add(lblLoaiDoiTuongMoi);
            grpTiepNhanMoi.Controls.Add(cboNguoiBaoCaoMoi);
            grpTiepNhanMoi.Controls.Add(lblNguoiBaoCaoMoi);
            grpTiepNhanMoi.Dock = DockStyle.Top;
            grpTiepNhanMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpTiepNhanMoi.Location = new Point(12, 12);
            grpTiepNhanMoi.Name = "grpTiepNhanMoi";
            grpTiepNhanMoi.Size = new Size(1368, 286);
            grpTiepNhanMoi.TabIndex = 0;
            grpTiepNhanMoi.TabStop = false;
            grpTiepNhanMoi.Text = "Tiếp nhận báo cáo vi phạm mới";
            // 
            // btnLamMoiTiepNhan
            // 
            btnLamMoiTiepNhan.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoiTiepNhan.Cursor = Cursors.Hand;
            btnLamMoiTiepNhan.FlatAppearance.BorderSize = 0;
            btnLamMoiTiepNhan.FlatStyle = FlatStyle.Flat;
            btnLamMoiTiepNhan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoiTiepNhan.ForeColor = Color.White;
            btnLamMoiTiepNhan.Location = new Point(415, 218);
            btnLamMoiTiepNhan.Name = "btnLamMoiTiepNhan";
            btnLamMoiTiepNhan.Size = new Size(145, 46);
            btnLamMoiTiepNhan.TabIndex = 11;
            btnLamMoiTiepNhan.Text = "Nhập mới";
            btnLamMoiTiepNhan.UseVisualStyleBackColor = false;
            btnLamMoiTiepNhan.Click += btnLamMoiTiepNhan_Click;
            // 
            // btnGuiBaoCao
            // 
            btnGuiBaoCao.BackColor = Color.FromArgb(37, 99, 235);
            btnGuiBaoCao.Cursor = Cursors.Hand;
            btnGuiBaoCao.FlatAppearance.BorderSize = 0;
            btnGuiBaoCao.FlatStyle = FlatStyle.Flat;
            btnGuiBaoCao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuiBaoCao.ForeColor = Color.White;
            btnGuiBaoCao.Location = new Point(195, 218);
            btnGuiBaoCao.Name = "btnGuiBaoCao";
            btnGuiBaoCao.Size = new Size(205, 46);
            btnGuiBaoCao.TabIndex = 10;
            btnGuiBaoCao.Text = "Tiếp nhận báo cáo";
            btnGuiBaoCao.UseVisualStyleBackColor = false;
            btnGuiBaoCao.Click += btnGuiBaoCao_Click;
            // 
            // txtLiDoMoi
            // 
            txtLiDoMoi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtLiDoMoi.Font = new Font("Segoe UI", 9.5F);
            txtLiDoMoi.Location = new Point(195, 118);
            txtLiDoMoi.Multiline = true;
            txtLiDoMoi.Name = "txtLiDoMoi";
            txtLiDoMoi.ScrollBars = ScrollBars.Vertical;
            txtLiDoMoi.Size = new Size(1155, 84);
            txtLiDoMoi.TabIndex = 9;
            // 
            // lblLiDoMoi
            // 
            lblLiDoMoi.AutoSize = true;
            lblLiDoMoi.Font = new Font("Segoe UI", 9.5F);
            lblLiDoMoi.Location = new Point(20, 122);
            lblLiDoMoi.Name = "lblLiDoMoi";
            lblLiDoMoi.Size = new Size(129, 21);
            lblLiDoMoi.TabIndex = 8;
            lblLiDoMoi.Text = "Lý do báo cáo (*):";
            // 
            // txtTrangThaiDoiTuongMoi
            // 
            txtTrangThaiDoiTuongMoi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTrangThaiDoiTuongMoi.BackColor = Color.WhiteSmoke;
            txtTrangThaiDoiTuongMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTrangThaiDoiTuongMoi.Location = new Point(955, 76);
            txtTrangThaiDoiTuongMoi.Name = "txtTrangThaiDoiTuongMoi";
            txtTrangThaiDoiTuongMoi.ReadOnly = true;
            txtTrangThaiDoiTuongMoi.Size = new Size(395, 29);
            txtTrangThaiDoiTuongMoi.TabIndex = 7;
            // 
            // lblTrangThaiDoiTuongMoi
            // 
            lblTrangThaiDoiTuongMoi.AutoSize = true;
            lblTrangThaiDoiTuongMoi.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiDoiTuongMoi.Location = new Point(805, 80);
            lblTrangThaiDoiTuongMoi.Name = "lblTrangThaiDoiTuongMoi";
            lblTrangThaiDoiTuongMoi.Size = new Size(137, 21);
            lblTrangThaiDoiTuongMoi.TabIndex = 6;
            lblTrangThaiDoiTuongMoi.Text = "Trạng thái hiện tại:";
            // 
            // cboDoiTuongMoi
            // 
            cboDoiTuongMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoiTuongMoi.Font = new Font("Segoe UI", 9.5F);
            cboDoiTuongMoi.FormattingEnabled = true;
            cboDoiTuongMoi.Location = new Point(195, 76);
            cboDoiTuongMoi.Name = "cboDoiTuongMoi";
            cboDoiTuongMoi.Size = new Size(590, 29);
            cboDoiTuongMoi.TabIndex = 5;
            cboDoiTuongMoi.SelectedIndexChanged += cboDoiTuongMoi_SelectedIndexChanged;
            // 
            // lblDoiTuongMoi
            // 
            lblDoiTuongMoi.AutoSize = true;
            lblDoiTuongMoi.Font = new Font("Segoe UI", 9.5F);
            lblDoiTuongMoi.Location = new Point(20, 80);
            lblDoiTuongMoi.Name = "lblDoiTuongMoi";
            lblDoiTuongMoi.Size = new Size(162, 21);
            lblDoiTuongMoi.TabIndex = 4;
            lblDoiTuongMoi.Text = "Đối tượng báo cáo (*):";
            // 
            // cboLoaiDoiTuongMoi
            // 
            cboLoaiDoiTuongMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDoiTuongMoi.Font = new Font("Segoe UI", 9.5F);
            cboLoaiDoiTuongMoi.FormattingEnabled = true;
            cboLoaiDoiTuongMoi.Items.AddRange(new object[] { "NguoiDung", "TacGia", "Truyen", "Tap", "Chuong" });
            cboLoaiDoiTuongMoi.Location = new Point(785, 34);
            cboLoaiDoiTuongMoi.Name = "cboLoaiDoiTuongMoi";
            cboLoaiDoiTuongMoi.Size = new Size(250, 29);
            cboLoaiDoiTuongMoi.TabIndex = 3;
            cboLoaiDoiTuongMoi.SelectedIndexChanged += cboLoaiDoiTuongMoi_SelectedIndexChanged;
            // 
            // lblLoaiDoiTuongMoi
            // 
            lblLoaiDoiTuongMoi.AutoSize = true;
            lblLoaiDoiTuongMoi.Font = new Font("Segoe UI", 9.5F);
            lblLoaiDoiTuongMoi.Location = new Point(640, 38);
            lblLoaiDoiTuongMoi.Name = "lblLoaiDoiTuongMoi";
            lblLoaiDoiTuongMoi.Size = new Size(135, 21);
            lblLoaiDoiTuongMoi.TabIndex = 2;
            lblLoaiDoiTuongMoi.Text = "Loại đối tượng (*):";
            // 
            // cboNguoiBaoCaoMoi
            // 
            cboNguoiBaoCaoMoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNguoiBaoCaoMoi.Font = new Font("Segoe UI", 9.5F);
            cboNguoiBaoCaoMoi.FormattingEnabled = true;
            cboNguoiBaoCaoMoi.Location = new Point(195, 34);
            cboNguoiBaoCaoMoi.Name = "cboNguoiBaoCaoMoi";
            cboNguoiBaoCaoMoi.Size = new Size(420, 29);
            cboNguoiBaoCaoMoi.TabIndex = 1;
            // 
            // lblNguoiBaoCaoMoi
            // 
            lblNguoiBaoCaoMoi.AutoSize = true;
            lblNguoiBaoCaoMoi.Font = new Font("Segoe UI", 9.5F);
            lblNguoiBaoCaoMoi.Location = new Point(20, 38);
            lblNguoiBaoCaoMoi.Name = "lblNguoiBaoCaoMoi";
            lblNguoiBaoCaoMoi.Size = new Size(136, 21);
            lblNguoiBaoCaoMoi.TabIndex = 0;
            lblNguoiBaoCaoMoi.Text = "Người báo cáo (*):";
            // 
            // frmQuanLyBaoCaoViPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1400, 920);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1240, 760);
            Name = "frmQuanLyBaoCaoViPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý báo cáo vi phạm - Đọc Giả Toàn Trí";
            Load += frmQuanLyBaoCaoViPham_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tpQuanLyXuLy.ResumeLayout(false);
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            grpChiTiet.ResumeLayout(false);
            grpChiTiet.PerformLayout();
            tpTiepNhanMoi.ResumeLayout(false);
            grpChoXuLyMoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChoXuLy).EndInit();
            grpTiepNhanMoi.ResumeLayout(false);
            grpTiepNhanMoi.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblTrangThaiCSDL;
        private Button btnLamMoiHeThong;

        private TabControl tabMain;
        private TabPage tpQuanLyXuLy;
        private TabPage tpTiepNhanMoi;

        private GroupBox grpChiTiet;
        private Label lblMaBaoCao;
        private TextBox txtMaBaoCao;
        private Label lblTrangThaiBC;
        private TextBox txtTrangThaiBC;
        private Label lblLoaiDoiTuong;
        private TextBox txtLoaiDoiTuong;
        private Label lblAdminXuLy;
        private TextBox txtAdminXuLy;
        private Label lblTenDoiTuong;
        private TextBox txtTenDoiTuong;
        private Label lblTrangThaiDT;
        private TextBox txtTrangThaiDT;
        private Label lblNguoiBaoCao;
        private TextBox txtNguoiBaoCao;
        private Label lblChiTietDT;
        private TextBox txtChiTietDT;
        private Label lblNgayBaoCao;
        private TextBox txtNgayBaoCao;
        private Label lblSoBaoCao;
        private TextBox txtSoBaoCao;
        private Label lblLiDo;
        private TextBox txtLiDo;
        private Label lblGhiChuXuLy;
        private TextBox txtGhiChuXuLy;
        private CheckBox chkApDungBienPhap;
        private ComboBox cboBienPhap;
        private Label lblQuyenHan;
        private Button btnTiepNhanXuLy;
        private Button btnHoanTatXuLy;
        private Button btnTuChoiBaoCao;
        private Button btnLamMoiChiTiet;

        private Panel pnlSearch;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Label lblLocLoai;
        private ComboBox cboLocLoai;
        private Label lblLocTrangThai;
        private ComboBox cboLocTrangThai;
        private Button btnTimKiem;
        private Button btnTaiLai;
        private Label lblTongKet;

        private GroupBox grpDanhSach;
        private DataGridView dgvBaoCao;
        private DataGridViewTextBoxColumn colMaBaoCao;
        private DataGridViewTextBoxColumn colLoaiDoiTuongHienThi;
        private DataGridViewTextBoxColumn colMaDoiTuong;
        private DataGridViewTextBoxColumn colTenDoiTuong;
        private DataGridViewTextBoxColumn colChiTietDoiTuong;
        private DataGridViewTextBoxColumn colTrangThaiDoiTuong;
        private DataGridViewTextBoxColumn colNguoiBaoCao;
        private DataGridViewTextBoxColumn colLiDo;
        private DataGridViewTextBoxColumn colTrangThai;
        private DataGridViewTextBoxColumn colSoBaoCaoCungDoiTuong;
        private DataGridViewTextBoxColumn colAdminXuLy;
        private DataGridViewTextBoxColumn colNgayBaoCao;
        private DataGridViewTextBoxColumn colLoaiDoiTuong;
        private DataGridViewTextBoxColumn colGhiChuXuLy;
        private DataGridViewTextBoxColumn colNgayXuLy;

        private GroupBox grpTiepNhanMoi;
        private Label lblNguoiBaoCaoMoi;
        private ComboBox cboNguoiBaoCaoMoi;
        private Label lblLoaiDoiTuongMoi;
        private ComboBox cboLoaiDoiTuongMoi;
        private Label lblDoiTuongMoi;
        private ComboBox cboDoiTuongMoi;
        private Label lblTrangThaiDoiTuongMoi;
        private TextBox txtTrangThaiDoiTuongMoi;
        private Label lblLiDoMoi;
        private TextBox txtLiDoMoi;
        private Button btnGuiBaoCao;
        private Button btnLamMoiTiepNhan;

        private GroupBox grpChoXuLyMoi;
        private DataGridView dgvChoXuLy;
        private DataGridViewTextBoxColumn colChoMaBaoCao;
        private DataGridViewTextBoxColumn colChoLoaiDoiTuong;
        private DataGridViewTextBoxColumn colChoTenDoiTuong;
        private DataGridViewTextBoxColumn colChoChiTiet;
        private DataGridViewTextBoxColumn colChoNguoiBaoCao;
        private DataGridViewTextBoxColumn colChoLiDo;
        private DataGridViewTextBoxColumn colChoTrangThai;
        private DataGridViewTextBoxColumn colChoNgayBaoCao;
    }
}

