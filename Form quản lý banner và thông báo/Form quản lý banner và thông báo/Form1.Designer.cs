using System.Drawing;
using System.Windows.Forms;

namespace Form_quản_lý_banner_và_thông_báo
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
            lblTrangThaiCSDL = new Label();
            lblSubHeader = new Label();
            lblMainHeader = new Label();

            tabMain = new TabControl();
            tpBanner = new TabPage();
            tpThongBao = new TabPage();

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
            tpBanner.SuspendLayout();
            tpThongBao.SuspendLayout();
            grpBannerInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBannerPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBannerThuTu).BeginInit();
            pnlBannerSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBanner).BeginInit();
            grpThongBaoInfo.SuspendLayout();
            pnlThongBaoSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongBao).BeginInit();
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
            lblMainHeader.Text = "QUẢN LÝ BANNER & THÔNG BÁO HỆ THỐNG";

            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9F);
            lblSubHeader.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubHeader.Location = new Point(23, 59);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Text = "Đọc Giả Toàn Trí • Thêm, sửa, xóa banner quảng cáo, thông báo hệ thống và nội dung trang chủ";

            lblTrangThaiCSDL.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTrangThaiCSDL.AutoSize = true;
            lblTrangThaiCSDL.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
            lblTrangThaiCSDL.Location = new Point(985, 36);
            lblTrangThaiCSDL.Name = "lblTrangThaiCSDL";
            lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";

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
            tabMain.Controls.Add(tpBanner);
            tabMain.Controls.Add(tpThongBao);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabMain.ItemSize = new Size(250, 34);
            tabMain.Location = new Point(0, 96);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1390, 724);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.TabIndex = 1;

            // tpBanner
            tpBanner.BackColor = Color.White;
            tpBanner.Controls.Add(dgvBanner);
            tpBanner.Controls.Add(pnlBannerSearch);
            tpBanner.Controls.Add(grpBannerInfo);
            tpBanner.Name = "tpBanner";
            tpBanner.Padding = new Padding(14, 16, 14, 16);
            tpBanner.Text = "Quản lý Banner quảng cáo";

            // grpBannerInfo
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
            grpBannerInfo.Name = "grpBannerInfo";
            grpBannerInfo.Size = new Size(1354, 290);
            grpBannerInfo.TabStop = false;
            grpBannerInfo.Text = "Thông tin Banner quảng cáo";

            lblMaBanner.AutoSize = true;
            lblMaBanner.Font = new Font("Segoe UI", 9.5F);
            lblMaBanner.Location = new Point(21, 40);
            lblMaBanner.Name = "lblMaBanner";
            lblMaBanner.Text = "Mã Banner:";

            txtMaBanner.BackColor = Color.WhiteSmoke;
            txtMaBanner.Font = new Font("Segoe UI", 9.5F);
            txtMaBanner.Location = new Point(132, 36);
            txtMaBanner.Name = "txtMaBanner";
            txtMaBanner.ReadOnly = true;
            txtMaBanner.Size = new Size(105, 29);

            lblBannerTieuDe.AutoSize = true;
            lblBannerTieuDe.Font = new Font("Segoe UI", 9.5F);
            lblBannerTieuDe.Location = new Point(258, 40);
            lblBannerTieuDe.Name = "lblBannerTieuDe";
            lblBannerTieuDe.Text = "Tiêu đề (*):";

            txtBannerTieuDe.Font = new Font("Segoe UI", 9.5F);
            txtBannerTieuDe.Location = new Point(352, 36);
            txtBannerTieuDe.Name = "txtBannerTieuDe";
            txtBannerTieuDe.Size = new Size(610, 29);

            lblBannerHinhAnh.AutoSize = true;
            lblBannerHinhAnh.Font = new Font("Segoe UI", 9.5F);
            lblBannerHinhAnh.Location = new Point(21, 86);
            lblBannerHinhAnh.Name = "lblBannerHinhAnh";
            lblBannerHinhAnh.Text = "Hình ảnh (*):";

            txtBannerHinhAnh.Font = new Font("Segoe UI", 9.5F);
            txtBannerHinhAnh.Location = new Point(132, 82);
            txtBannerHinhAnh.Name = "txtBannerHinhAnh";
            txtBannerHinhAnh.Size = new Size(700, 29);

            btnChonAnh.BackColor = Color.FromArgb(71, 85, 105);
            btnChonAnh.Cursor = Cursors.Hand;
            btnChonAnh.FlatAppearance.BorderSize = 0;
            btnChonAnh.FlatStyle = FlatStyle.Flat;
            btnChonAnh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnChonAnh.ForeColor = Color.White;
            btnChonAnh.Location = new Point(844, 78);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(118, 38);
            btnChonAnh.Text = "Chọn ảnh";
            btnChonAnh.UseVisualStyleBackColor = false;

            lblBannerViTri.AutoSize = true;
            lblBannerViTri.Font = new Font("Segoe UI", 9.5F);
            lblBannerViTri.Location = new Point(21, 132);
            lblBannerViTri.Name = "lblBannerViTri";
            lblBannerViTri.Text = "Vị trí hiển thị:";

            cboBannerViTri.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerViTri.Font = new Font("Segoe UI", 9.5F);
            cboBannerViTri.Items.AddRange(new object[] { "TrangChu", "BannerChinh", "Sidebar", "ChanTrang" });
            cboBannerViTri.Location = new Point(132, 128);
            cboBannerViTri.Name = "cboBannerViTri";
            cboBannerViTri.Size = new Size(190, 29);

            lblBannerThuTu.AutoSize = true;
            lblBannerThuTu.Font = new Font("Segoe UI", 9.5F);
            lblBannerThuTu.Location = new Point(342, 132);
            lblBannerThuTu.Name = "lblBannerThuTu";
            lblBannerThuTu.Text = "Thứ tự:";

            numBannerThuTu.Font = new Font("Segoe UI", 9.5F);
            numBannerThuTu.Location = new Point(408, 128);
            numBannerThuTu.Maximum = 999;
            numBannerThuTu.Minimum = 0;
            numBannerThuTu.Name = "numBannerThuTu";
            numBannerThuTu.Size = new Size(95, 29);

            lblBannerAdmin.AutoSize = true;
            lblBannerAdmin.Font = new Font("Segoe UI", 9.5F);
            lblBannerAdmin.Location = new Point(525, 132);
            lblBannerAdmin.Name = "lblBannerAdmin";
            lblBannerAdmin.Text = "Admin tạo (*):";

            cboBannerAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerAdmin.Font = new Font("Segoe UI", 9.5F);
            cboBannerAdmin.Location = new Point(638, 128);
            cboBannerAdmin.Name = "cboBannerAdmin";
            cboBannerAdmin.Size = new Size(324, 29);

            lblBannerBatDau.AutoSize = true;
            lblBannerBatDau.Font = new Font("Segoe UI", 9.5F);
            lblBannerBatDau.Location = new Point(21, 178);
            lblBannerBatDau.Name = "lblBannerBatDau";
            lblBannerBatDau.Text = "Ngày bắt đầu:";

            dtpBannerBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpBannerBatDau.Font = new Font("Segoe UI", 9.5F);
            dtpBannerBatDau.Format = DateTimePickerFormat.Custom;
            dtpBannerBatDau.Location = new Point(132, 174);
            dtpBannerBatDau.Name = "dtpBannerBatDau";
            dtpBannerBatDau.ShowCheckBox = true;
            dtpBannerBatDau.Size = new Size(215, 29);

            lblBannerKetThuc.AutoSize = true;
            lblBannerKetThuc.Font = new Font("Segoe UI", 9.5F);
            lblBannerKetThuc.Location = new Point(368, 178);
            lblBannerKetThuc.Name = "lblBannerKetThuc";
            lblBannerKetThuc.Text = "Ngày kết thúc:";

            dtpBannerKetThuc.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpBannerKetThuc.Font = new Font("Segoe UI", 9.5F);
            dtpBannerKetThuc.Format = DateTimePickerFormat.Custom;
            dtpBannerKetThuc.Location = new Point(485, 174);
            dtpBannerKetThuc.Name = "dtpBannerKetThuc";
            dtpBannerKetThuc.ShowCheckBox = true;
            dtpBannerKetThuc.Size = new Size(215, 29);

            chkBannerTrangThai.AutoSize = true;
            chkBannerTrangThai.Checked = true;
            chkBannerTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkBannerTrangThai.ForeColor = Color.FromArgb(22, 163, 74);
            chkBannerTrangThai.Location = new Point(724, 177);
            chkBannerTrangThai.Name = "chkBannerTrangThai";
            chkBannerTrangThai.Text = "Hiển thị trên website";

            picBannerPreview.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picBannerPreview.BackColor = Color.FromArgb(226, 232, 240);
            picBannerPreview.BorderStyle = BorderStyle.FixedSingle;
            picBannerPreview.Location = new Point(988, 34);
            picBannerPreview.Name = "picBannerPreview";
            picBannerPreview.Size = new Size(346, 236);
            picBannerPreview.SizeMode = PictureBoxSizeMode.Zoom;

            btnBannerThem.BackColor = Color.FromArgb(40, 167, 69);
            btnBannerThem.Cursor = Cursors.Hand;
            btnBannerThem.FlatAppearance.BorderSize = 0;
            btnBannerThem.FlatStyle = FlatStyle.Flat;
            btnBannerThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerThem.ForeColor = Color.White;
            btnBannerThem.Location = new Point(132, 222);
            btnBannerThem.Name = "btnBannerThem";
            btnBannerThem.Size = new Size(150, 48);
            btnBannerThem.Text = "+ Thêm Banner";
            btnBannerThem.UseVisualStyleBackColor = false;

            btnBannerSua.BackColor = Color.FromArgb(37, 99, 235);
            btnBannerSua.Cursor = Cursors.Hand;
            btnBannerSua.FlatAppearance.BorderSize = 0;
            btnBannerSua.FlatStyle = FlatStyle.Flat;
            btnBannerSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerSua.ForeColor = Color.White;
            btnBannerSua.Location = new Point(296, 222);
            btnBannerSua.Name = "btnBannerSua";
            btnBannerSua.Size = new Size(130, 48);
            btnBannerSua.Text = "Cập nhật";
            btnBannerSua.UseVisualStyleBackColor = false;

            btnBannerXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnBannerXoa.Cursor = Cursors.Hand;
            btnBannerXoa.FlatAppearance.BorderSize = 0;
            btnBannerXoa.FlatStyle = FlatStyle.Flat;
            btnBannerXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerXoa.ForeColor = Color.White;
            btnBannerXoa.Location = new Point(440, 222);
            btnBannerXoa.Name = "btnBannerXoa";
            btnBannerXoa.Size = new Size(115, 48);
            btnBannerXoa.Text = "Xóa";
            btnBannerXoa.UseVisualStyleBackColor = false;

            btnBannerBatTat.BackColor = Color.FromArgb(217, 119, 6);
            btnBannerBatTat.Cursor = Cursors.Hand;
            btnBannerBatTat.FlatAppearance.BorderSize = 0;
            btnBannerBatTat.FlatStyle = FlatStyle.Flat;
            btnBannerBatTat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerBatTat.ForeColor = Color.White;
            btnBannerBatTat.Location = new Point(569, 222);
            btnBannerBatTat.Name = "btnBannerBatTat";
            btnBannerBatTat.Size = new Size(165, 48);
            btnBannerBatTat.Text = "Ẩn / Hiện nhanh";
            btnBannerBatTat.UseVisualStyleBackColor = false;

            btnBannerMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnBannerMoi.Cursor = Cursors.Hand;
            btnBannerMoi.FlatAppearance.BorderSize = 0;
            btnBannerMoi.FlatStyle = FlatStyle.Flat;
            btnBannerMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerMoi.ForeColor = Color.White;
            btnBannerMoi.Location = new Point(748, 222);
            btnBannerMoi.Name = "btnBannerMoi";
            btnBannerMoi.Size = new Size(130, 48);
            btnBannerMoi.Text = "Nhập mới";
            btnBannerMoi.UseVisualStyleBackColor = false;

            // pnlBannerSearch
            pnlBannerSearch.BackColor = Color.FromArgb(248, 250, 252);
            pnlBannerSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlBannerSearch.Controls.Add(lblBannerTim);
            pnlBannerSearch.Controls.Add(txtBannerTim);
            pnlBannerSearch.Controls.Add(lblBannerLocViTri);
            pnlBannerSearch.Controls.Add(cboBannerLocViTri);
            pnlBannerSearch.Controls.Add(lblBannerLocTrangThai);
            pnlBannerSearch.Controls.Add(cboBannerLocTrangThai);
            pnlBannerSearch.Controls.Add(btnBannerTim);
            pnlBannerSearch.Dock = DockStyle.Top;
            pnlBannerSearch.Location = new Point(14, 306);
            pnlBannerSearch.Name = "pnlBannerSearch";
            pnlBannerSearch.Size = new Size(1354, 64);

            lblBannerTim.AutoSize = true;
            lblBannerTim.Font = new Font("Segoe UI", 9.5F);
            lblBannerTim.Location = new Point(16, 20);
            lblBannerTim.Name = "lblBannerTim";
            lblBannerTim.Text = "Tìm kiếm:";

            txtBannerTim.Font = new Font("Segoe UI", 9.5F);
            txtBannerTim.Location = new Point(96, 16);
            txtBannerTim.Name = "txtBannerTim";
            txtBannerTim.Size = new Size(280, 29);

            lblBannerLocViTri.AutoSize = true;
            lblBannerLocViTri.Font = new Font("Segoe UI", 9.5F);
            lblBannerLocViTri.Location = new Point(398, 20);
            lblBannerLocViTri.Name = "lblBannerLocViTri";
            lblBannerLocViTri.Text = "Vị trí:";

            cboBannerLocViTri.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerLocViTri.Font = new Font("Segoe UI", 9.5F);
            cboBannerLocViTri.Items.AddRange(new object[] { "Tất cả", "TrangChu", "BannerChinh", "Sidebar", "ChanTrang" });
            cboBannerLocViTri.Location = new Point(452, 16);
            cboBannerLocViTri.Name = "cboBannerLocViTri";
            cboBannerLocViTri.Size = new Size(160, 29);

            lblBannerLocTrangThai.AutoSize = true;
            lblBannerLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            lblBannerLocTrangThai.Location = new Point(634, 20);
            lblBannerLocTrangThai.Name = "lblBannerLocTrangThai";
            lblBannerLocTrangThai.Text = "Trạng thái:";

            cboBannerLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBannerLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboBannerLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Hiển thị", "Đang ẩn" });
            cboBannerLocTrangThai.Location = new Point(718, 16);
            cboBannerLocTrangThai.Name = "cboBannerLocTrangThai";
            cboBannerLocTrangThai.Size = new Size(150, 29);

            btnBannerTim.BackColor = Color.FromArgb(37, 99, 235);
            btnBannerTim.Cursor = Cursors.Hand;
            btnBannerTim.FlatAppearance.BorderSize = 0;
            btnBannerTim.FlatStyle = FlatStyle.Flat;
            btnBannerTim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBannerTim.ForeColor = Color.White;
            btnBannerTim.Location = new Point(890, 12);
            btnBannerTim.Name = "btnBannerTim";
            btnBannerTim.Size = new Size(120, 40);
            btnBannerTim.Text = "Tìm kiếm";
            btnBannerTim.UseVisualStyleBackColor = false;

            // dgvBanner
            dgvBanner.AllowUserToAddRows = false;
            dgvBanner.AllowUserToDeleteRows = false;
            dgvBanner.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBanner.BackgroundColor = Color.White;
            dgvBanner.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBanner.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvBanner.ColumnHeadersHeight = 36;
            dgvBanner.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBanner.DefaultCellStyle = cellStyle;
            dgvBanner.Dock = DockStyle.Fill;
            dgvBanner.EnableHeadersVisualStyles = false;
            dgvBanner.GridColor = Color.FromArgb(226, 232, 240);
            dgvBanner.MultiSelect = false;
            dgvBanner.Name = "dgvBanner";
            dgvBanner.ReadOnly = true;
            dgvBanner.RowHeadersVisible = false;
            dgvBanner.RowTemplate.Height = 30;
            dgvBanner.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // tpThongBao
            tpThongBao.BackColor = Color.White;
            tpThongBao.Controls.Add(dgvThongBao);
            tpThongBao.Controls.Add(pnlThongBaoSearch);
            tpThongBao.Controls.Add(grpThongBaoInfo);
            tpThongBao.Name = "tpThongBao";
            tpThongBao.Padding = new Padding(14, 16, 14, 16);
            tpThongBao.Text = "Quản lý Thông báo & Trang chủ";

            // grpThongBaoInfo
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
            grpThongBaoInfo.Name = "grpThongBaoInfo";
            grpThongBaoInfo.Size = new Size(1354, 290);
            grpThongBaoInfo.TabStop = false;
            grpThongBaoInfo.Text = "Thông tin Thông báo hệ thống";

            lblMaThongBao.AutoSize = true;
            lblMaThongBao.Font = new Font("Segoe UI", 9.5F);
            lblMaThongBao.Location = new Point(21, 40);
            lblMaThongBao.Name = "lblMaThongBao";
            lblMaThongBao.Text = "Mã TB:";

            txtMaThongBao.BackColor = Color.WhiteSmoke;
            txtMaThongBao.Font = new Font("Segoe UI", 9.5F);
            txtMaThongBao.Location = new Point(120, 36);
            txtMaThongBao.Name = "txtMaThongBao";
            txtMaThongBao.ReadOnly = true;
            txtMaThongBao.Size = new Size(95, 29);

            lblThongBaoTieuDe.AutoSize = true;
            lblThongBaoTieuDe.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoTieuDe.Location = new Point(238, 40);
            lblThongBaoTieuDe.Name = "lblThongBaoTieuDe";
            lblThongBaoTieuDe.Text = "Tiêu đề (*):";

            txtThongBaoTieuDe.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoTieuDe.Location = new Point(330, 36);
            txtThongBaoTieuDe.Name = "txtThongBaoTieuDe";
            txtThongBaoTieuDe.Size = new Size(585, 29);

            lblThongBaoLoai.AutoSize = true;
            lblThongBaoLoai.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoLoai.Location = new Point(940, 40);
            lblThongBaoLoai.Name = "lblThongBaoLoai";
            lblThongBaoLoai.Text = "Loại thông báo:";

            cboThongBaoLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoLoai.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoLoai.Items.AddRange(new object[] { "HeThong", "SuKien", "BaoTri", "Khac" });
            cboThongBaoLoai.Location = new Point(1062, 36);
            cboThongBaoLoai.Name = "cboThongBaoLoai";
            cboThongBaoLoai.Size = new Size(270, 29);

            lblThongBaoNoiDung.AutoSize = true;
            lblThongBaoNoiDung.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoNoiDung.Location = new Point(21, 86);
            lblThongBaoNoiDung.Name = "lblThongBaoNoiDung";
            lblThongBaoNoiDung.Text = "Nội dung (*):";

            txtThongBaoNoiDung.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoNoiDung.Location = new Point(120, 82);
            txtThongBaoNoiDung.Multiline = true;
            txtThongBaoNoiDung.Name = "txtThongBaoNoiDung";
            txtThongBaoNoiDung.ScrollBars = ScrollBars.Vertical;
            txtThongBaoNoiDung.Size = new Size(795, 122);

            lblThongBaoHetHan.AutoSize = true;
            lblThongBaoHetHan.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoHetHan.Location = new Point(940, 86);
            lblThongBaoHetHan.Name = "lblThongBaoHetHan";
            lblThongBaoHetHan.Text = "Ngày hết hạn:";

            dtpThongBaoHetHan.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpThongBaoHetHan.Font = new Font("Segoe UI", 9.5F);
            dtpThongBaoHetHan.Format = DateTimePickerFormat.Custom;
            dtpThongBaoHetHan.Location = new Point(1062, 82);
            dtpThongBaoHetHan.Name = "dtpThongBaoHetHan";
            dtpThongBaoHetHan.ShowCheckBox = true;
            dtpThongBaoHetHan.Size = new Size(270, 29);

            lblThongBaoAdmin.AutoSize = true;
            lblThongBaoAdmin.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoAdmin.Location = new Point(940, 132);
            lblThongBaoAdmin.Name = "lblThongBaoAdmin";
            lblThongBaoAdmin.Text = "Admin tạo (*):";

            cboThongBaoAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoAdmin.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoAdmin.Location = new Point(1062, 128);
            cboThongBaoAdmin.Name = "cboThongBaoAdmin";
            cboThongBaoAdmin.Size = new Size(270, 29);

            chkThongBaoTrangChu.AutoSize = true;
            chkThongBaoTrangChu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkThongBaoTrangChu.ForeColor = Color.FromArgb(37, 99, 235);
            chkThongBaoTrangChu.Location = new Point(940, 178);
            chkThongBaoTrangChu.Name = "chkThongBaoTrangChu";
            chkThongBaoTrangChu.Text = "Ghim hiển thị trên trang chủ";

            btnThongBaoThem.BackColor = Color.FromArgb(40, 167, 69);
            btnThongBaoThem.Cursor = Cursors.Hand;
            btnThongBaoThem.FlatAppearance.BorderSize = 0;
            btnThongBaoThem.FlatStyle = FlatStyle.Flat;
            btnThongBaoThem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoThem.ForeColor = Color.White;
            btnThongBaoThem.Location = new Point(120, 222);
            btnThongBaoThem.Name = "btnThongBaoThem";
            btnThongBaoThem.Size = new Size(165, 48);
            btnThongBaoThem.Text = "+ Thêm Thông báo";
            btnThongBaoThem.UseVisualStyleBackColor = false;

            btnThongBaoSua.BackColor = Color.FromArgb(37, 99, 235);
            btnThongBaoSua.Cursor = Cursors.Hand;
            btnThongBaoSua.FlatAppearance.BorderSize = 0;
            btnThongBaoSua.FlatStyle = FlatStyle.Flat;
            btnThongBaoSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoSua.ForeColor = Color.White;
            btnThongBaoSua.Location = new Point(299, 222);
            btnThongBaoSua.Name = "btnThongBaoSua";
            btnThongBaoSua.Size = new Size(130, 48);
            btnThongBaoSua.Text = "Cập nhật";
            btnThongBaoSua.UseVisualStyleBackColor = false;

            btnThongBaoXoa.BackColor = Color.FromArgb(220, 53, 69);
            btnThongBaoXoa.Cursor = Cursors.Hand;
            btnThongBaoXoa.FlatAppearance.BorderSize = 0;
            btnThongBaoXoa.FlatStyle = FlatStyle.Flat;
            btnThongBaoXoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoXoa.ForeColor = Color.White;
            btnThongBaoXoa.Location = new Point(443, 222);
            btnThongBaoXoa.Name = "btnThongBaoXoa";
            btnThongBaoXoa.Size = new Size(115, 48);
            btnThongBaoXoa.Text = "Xóa";
            btnThongBaoXoa.UseVisualStyleBackColor = false;

            btnThongBaoGhim.BackColor = Color.FromArgb(217, 119, 6);
            btnThongBaoGhim.Cursor = Cursors.Hand;
            btnThongBaoGhim.FlatAppearance.BorderSize = 0;
            btnThongBaoGhim.FlatStyle = FlatStyle.Flat;
            btnThongBaoGhim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoGhim.ForeColor = Color.White;
            btnThongBaoGhim.Location = new Point(572, 222);
            btnThongBaoGhim.Name = "btnThongBaoGhim";
            btnThongBaoGhim.Size = new Size(215, 48);
            btnThongBaoGhim.Text = "Ghim / Bỏ ghim Trang chủ";
            btnThongBaoGhim.UseVisualStyleBackColor = false;

            btnThongBaoMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnThongBaoMoi.Cursor = Cursors.Hand;
            btnThongBaoMoi.FlatAppearance.BorderSize = 0;
            btnThongBaoMoi.FlatStyle = FlatStyle.Flat;
            btnThongBaoMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoMoi.ForeColor = Color.White;
            btnThongBaoMoi.Location = new Point(801, 222);
            btnThongBaoMoi.Name = "btnThongBaoMoi";
            btnThongBaoMoi.Size = new Size(130, 48);
            btnThongBaoMoi.Text = "Nhập mới";
            btnThongBaoMoi.UseVisualStyleBackColor = false;

            // pnlThongBaoSearch
            pnlThongBaoSearch.BackColor = Color.FromArgb(248, 250, 252);
            pnlThongBaoSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlThongBaoSearch.Controls.Add(lblThongBaoTim);
            pnlThongBaoSearch.Controls.Add(txtThongBaoTim);
            pnlThongBaoSearch.Controls.Add(lblThongBaoLocLoai);
            pnlThongBaoSearch.Controls.Add(cboThongBaoLocLoai);
            pnlThongBaoSearch.Controls.Add(chkThongBaoLocTrangChu);
            pnlThongBaoSearch.Controls.Add(btnThongBaoTim);
            pnlThongBaoSearch.Dock = DockStyle.Top;
            pnlThongBaoSearch.Location = new Point(14, 306);
            pnlThongBaoSearch.Name = "pnlThongBaoSearch";
            pnlThongBaoSearch.Size = new Size(1354, 64);

            lblThongBaoTim.AutoSize = true;
            lblThongBaoTim.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoTim.Location = new Point(16, 20);
            lblThongBaoTim.Name = "lblThongBaoTim";
            lblThongBaoTim.Text = "Tìm kiếm:";

            txtThongBaoTim.Font = new Font("Segoe UI", 9.5F);
            txtThongBaoTim.Location = new Point(96, 16);
            txtThongBaoTim.Name = "txtThongBaoTim";
            txtThongBaoTim.Size = new Size(285, 29);

            lblThongBaoLocLoai.AutoSize = true;
            lblThongBaoLocLoai.Font = new Font("Segoe UI", 9.5F);
            lblThongBaoLocLoai.Location = new Point(402, 20);
            lblThongBaoLocLoai.Name = "lblThongBaoLocLoai";
            lblThongBaoLocLoai.Text = "Loại:";

            cboThongBaoLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboThongBaoLocLoai.Font = new Font("Segoe UI", 9.5F);
            cboThongBaoLocLoai.Items.AddRange(new object[] { "Tất cả", "HeThong", "SuKien", "BaoTri", "Khac" });
            cboThongBaoLocLoai.Location = new Point(450, 16);
            cboThongBaoLocLoai.Name = "cboThongBaoLocLoai";
            cboThongBaoLocLoai.Size = new Size(165, 29);

            chkThongBaoLocTrangChu.AutoSize = true;
            chkThongBaoLocTrangChu.Font = new Font("Segoe UI", 9.5F);
            chkThongBaoLocTrangChu.Location = new Point(638, 19);
            chkThongBaoLocTrangChu.Name = "chkThongBaoLocTrangChu";
            chkThongBaoLocTrangChu.Text = "Chỉ hiện thông báo ghim trang chủ";

            btnThongBaoTim.BackColor = Color.FromArgb(37, 99, 235);
            btnThongBaoTim.Cursor = Cursors.Hand;
            btnThongBaoTim.FlatAppearance.BorderSize = 0;
            btnThongBaoTim.FlatStyle = FlatStyle.Flat;
            btnThongBaoTim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnThongBaoTim.ForeColor = Color.White;
            btnThongBaoTim.Location = new Point(905, 12);
            btnThongBaoTim.Name = "btnThongBaoTim";
            btnThongBaoTim.Size = new Size(120, 40);
            btnThongBaoTim.Text = "Tìm kiếm";
            btnThongBaoTim.UseVisualStyleBackColor = false;

            // dgvThongBao
            dgvThongBao.AllowUserToAddRows = false;
            dgvThongBao.AllowUserToDeleteRows = false;
            dgvThongBao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongBao.BackgroundColor = Color.White;
            dgvThongBao.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvThongBao.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvThongBao.ColumnHeadersHeight = 36;
            dgvThongBao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvThongBao.DefaultCellStyle = cellStyle;
            dgvThongBao.Dock = DockStyle.Fill;
            dgvThongBao.EnableHeadersVisualStyles = false;
            dgvThongBao.GridColor = Color.FromArgb(226, 232, 240);
            dgvThongBao.MultiSelect = false;
            dgvThongBao.Name = "dgvThongBao";
            dgvThongBao.ReadOnly = true;
            dgvThongBao.RowHeadersVisible = false;
            dgvThongBao.RowTemplate.Height = 30;
            dgvThongBao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1390, 820);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1120, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Banner và Thông báo - Đọc Giả Toàn Trí";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tpBanner.ResumeLayout(false);
            tpThongBao.ResumeLayout(false);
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
        private Button btnLamMoiHeThong = null!;
        private Label lblTrangThaiCSDL = null!;
        private Label lblSubHeader = null!;
        private Label lblMainHeader = null!;

        private TabControl tabMain = null!;
        private TabPage tpBanner = null!;
        private TabPage tpThongBao = null!;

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
        private Label lblBannerAdmin = null!;
        private ComboBox cboBannerAdmin = null!;
        private Label lblBannerBatDau = null!;
        private DateTimePicker dtpBannerBatDau = null!;
        private Label lblBannerKetThuc = null!;
        private DateTimePicker dtpBannerKetThuc = null!;
        private CheckBox chkBannerTrangThai = null!;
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
        private Label lblThongBaoNoiDung = null!;
        private TextBox txtThongBaoNoiDung = null!;
        private Label lblThongBaoHetHan = null!;
        private DateTimePicker dtpThongBaoHetHan = null!;
        private Label lblThongBaoAdmin = null!;
        private ComboBox cboThongBaoAdmin = null!;
        private CheckBox chkThongBaoTrangChu = null!;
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
