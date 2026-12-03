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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();

            pnlHeader = new Panel();
            btnLamMoiHeThong = new Button();
            lblTrangThaiCSDL = new Label();
            lblSubHeader = new Label();
            lblMainHeader = new Label();

            tabMain = new TabControl();
            tpKiemDuyet = new TabPage();
            tpLichSu = new TabPage();

            grpThongTin = new GroupBox();
            lblMaTruyen = new Label();
            txtMaTruyen = new TextBox();
            lblTrangThaiHienTai = new Label();
            txtTrangThaiHienTai = new TextBox();
            lblTenTruyen = new Label();
            txtTenTruyen = new TextBox();
            lblTacGia = new Label();
            txtTacGia = new TextBox();
            lblTheLoai = new Label();
            txtTheLoai = new TextBox();
            lblAdmin = new Label();
            cboAdmin = new ComboBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            lblLiDo = new Label();
            txtLiDo = new TextBox();
            picAnhBia = new PictureBox();
            btnDuyet = new Button();
            btnYeuCauSua = new Button();
            btnTuChoi = new Button();
            btnNhapMoi = new Button();

            pnlSearch = new Panel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocTrangThai = new Label();
            cboLocTrangThai = new ComboBox();
            btnTimKiem = new Button();

            dgvTruyen = new DataGridView();

            pnlLichSuTop = new Panel();
            lblLichSuInfo = new Label();
            btnXemTatCaLichSu = new Button();
            dgvLichSu = new DataGridView();

            pnlHeader.SuspendLayout();
            tabMain.SuspendLayout();
            tpKiemDuyet.SuspendLayout();
            tpLichSu.SuspendLayout();
            grpThongTin.SuspendLayout();
            pnlSearch.SuspendLayout();
            pnlLichSuTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhBia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
            SuspendLayout();

            // Style chung cho DataGridView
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
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Size = new Size(1399, 96);
            pnlHeader.Controls.Add(btnLamMoiHeThong);
            pnlHeader.Controls.Add(lblTrangThaiCSDL);
            pnlHeader.Controls.Add(lblSubHeader);
            pnlHeader.Controls.Add(lblMainHeader);

            lblMainHeader.AutoSize = true;
            lblMainHeader.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblMainHeader.ForeColor = Color.White;
            lblMainHeader.Location = new Point(21, 16);
            lblMainHeader.Text = "KIỂM DUYỆT TRUYỆN";

            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9F);
            lblSubHeader.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubHeader.Location = new Point(23, 59);
            lblSubHeader.Text = "Đọc Giả Toàn Trí • Phê duyệt, yêu cầu chỉnh sửa, từ chối và theo dõi lịch sử kiểm duyệt";

            lblTrangThaiCSDL.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTrangThaiCSDL.AutoSize = true;
            lblTrangThaiCSDL.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
            lblTrangThaiCSDL.Location = new Point(983, 36);
            lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";

            btnLamMoiHeThong.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLamMoiHeThong.BackColor = Color.FromArgb(37, 99, 235);
            btnLamMoiHeThong.Cursor = Cursors.Hand;
            btnLamMoiHeThong.FlatAppearance.BorderSize = 0;
            btnLamMoiHeThong.FlatStyle = FlatStyle.Flat;
            btnLamMoiHeThong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLamMoiHeThong.ForeColor = Color.White;
            btnLamMoiHeThong.Location = new Point(1269, 24);
            btnLamMoiHeThong.Size = new Size(110, 48);
            btnLamMoiHeThong.Text = "Làm mới";
            btnLamMoiHeThong.UseVisualStyleBackColor = false;

            // tabMain
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabMain.ItemSize = new Size(210, 34);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.Controls.Add(tpKiemDuyet);
            tabMain.Controls.Add(tpLichSu);

            // tpKiemDuyet
            tpKiemDuyet.BackColor = Color.White;
            tpKiemDuyet.Padding = new Padding(14, 16, 14, 16);
            tpKiemDuyet.Text = "Kiểm duyệt truyện";
            tpKiemDuyet.Controls.Add(dgvTruyen);
            tpKiemDuyet.Controls.Add(pnlSearch);
            tpKiemDuyet.Controls.Add(grpThongTin);

            // grpThongTin
            grpThongTin.Dock = DockStyle.Top;
            grpThongTin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpThongTin.Size = new Size(1363, 385);
            grpThongTin.Text = "Thông tin truyện & Thao tác kiểm duyệt";

            lblMaTruyen.AutoSize = true;
            lblMaTruyen.Font = new Font("Segoe UI", 9.5F);
            lblMaTruyen.Location = new Point(21, 42);
            lblMaTruyen.Text = "Mã truyện:";

            txtMaTruyen.BackColor = Color.WhiteSmoke;
            txtMaTruyen.Font = new Font("Segoe UI", 9.5F);
            txtMaTruyen.Location = new Point(140, 38);
            txtMaTruyen.ReadOnly = true;
            txtMaTruyen.Size = new Size(110, 29);

            lblTrangThaiHienTai.AutoSize = true;
            lblTrangThaiHienTai.Font = new Font("Segoe UI", 9.5F);
            lblTrangThaiHienTai.Location = new Point(270, 42);
            lblTrangThaiHienTai.Text = "Trạng thái duyệt:";

            txtTrangThaiHienTai.BackColor = Color.WhiteSmoke;
            txtTrangThaiHienTai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txtTrangThaiHienTai.Location = new Point(405, 38);
            txtTrangThaiHienTai.ReadOnly = true;
            txtTrangThaiHienTai.Size = new Size(185, 29);

            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Segoe UI", 9.5F);
            lblAdmin.Location = new Point(610, 42);
            lblAdmin.Text = "Admin duyệt (*):";

            cboAdmin.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAdmin.Font = new Font("Segoe UI", 9.5F);
            cboAdmin.Location = new Point(745, 38);
            cboAdmin.Size = new Size(275, 29);

            lblTenTruyen.AutoSize = true;
            lblTenTruyen.Font = new Font("Segoe UI", 9.5F);
            lblTenTruyen.Location = new Point(21, 86);
            lblTenTruyen.Text = "Tên truyện:";

            txtTenTruyen.BackColor = Color.WhiteSmoke;
            txtTenTruyen.Font = new Font("Segoe UI", 9.5F);
            txtTenTruyen.Location = new Point(140, 82);
            txtTenTruyen.ReadOnly = true;
            txtTenTruyen.Size = new Size(450, 29);

            lblTacGia.AutoSize = true;
            lblTacGia.Font = new Font("Segoe UI", 9.5F);
            lblTacGia.Location = new Point(610, 86);
            lblTacGia.Text = "Tác giả:";

            txtTacGia.BackColor = Color.WhiteSmoke;
            txtTacGia.Font = new Font("Segoe UI", 9.5F);
            txtTacGia.Location = new Point(745, 82);
            txtTacGia.ReadOnly = true;
            txtTacGia.Size = new Size(275, 29);

            lblTheLoai.AutoSize = true;
            lblTheLoai.Font = new Font("Segoe UI", 9.5F);
            lblTheLoai.Location = new Point(21, 130);
            lblTheLoai.Text = "Thể loại:";

            txtTheLoai.BackColor = Color.WhiteSmoke;
            txtTheLoai.Font = new Font("Segoe UI", 9.5F);
            txtTheLoai.Location = new Point(140, 126);
            txtTheLoai.ReadOnly = true;
            txtTheLoai.Size = new Size(880, 29);

            lblMoTa.AutoSize = true;
            lblMoTa.Font = new Font("Segoe UI", 9.5F);
            lblMoTa.Location = new Point(21, 174);
            lblMoTa.Text = "Mô tả truyện:";

            txtMoTa.BackColor = Color.WhiteSmoke;
            txtMoTa.Font = new Font("Segoe UI", 9.5F);
            txtMoTa.Location = new Point(140, 170);
            txtMoTa.Multiline = true;
            txtMoTa.ReadOnly = true;
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(880, 62);

            lblLiDo.AutoSize = true;
            lblLiDo.Font = new Font("Segoe UI", 9.5F);
            lblLiDo.Location = new Point(21, 248);
            lblLiDo.Text = "Lý do / Ghi chú:";

            txtLiDo.Font = new Font("Segoe UI", 9.5F);
            txtLiDo.Location = new Point(140, 244);
            txtLiDo.Multiline = true;
            txtLiDo.ScrollBars = ScrollBars.Vertical;
            txtLiDo.Size = new Size(880, 58);

            picAnhBia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAnhBia.BackColor = Color.FromArgb(226, 232, 240);
            picAnhBia.BorderStyle = BorderStyle.FixedSingle;
            picAnhBia.Location = new Point(1045, 36);
            picAnhBia.Size = new Size(295, 326);
            picAnhBia.SizeMode = PictureBoxSizeMode.Zoom;

            btnDuyet.BackColor = Color.FromArgb(40, 167, 69);
            btnDuyet.Cursor = Cursors.Hand;
            btnDuyet.FlatAppearance.BorderSize = 0;
            btnDuyet.FlatStyle = FlatStyle.Flat;
            btnDuyet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDuyet.ForeColor = Color.White;
            btnDuyet.Location = new Point(140, 316);
            btnDuyet.Size = new Size(155, 48);
            btnDuyet.Text = "Duyệt truyện";
            btnDuyet.UseVisualStyleBackColor = false;

            btnYeuCauSua.BackColor = Color.FromArgb(217, 119, 6);
            btnYeuCauSua.Cursor = Cursors.Hand;
            btnYeuCauSua.FlatAppearance.BorderSize = 0;
            btnYeuCauSua.FlatStyle = FlatStyle.Flat;
            btnYeuCauSua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnYeuCauSua.ForeColor = Color.White;
            btnYeuCauSua.Location = new Point(312, 316);
            btnYeuCauSua.Size = new Size(185, 48);
            btnYeuCauSua.Text = "Yêu cầu chỉnh sửa";
            btnYeuCauSua.UseVisualStyleBackColor = false;

            btnTuChoi.BackColor = Color.FromArgb(220, 53, 69);
            btnTuChoi.Cursor = Cursors.Hand;
            btnTuChoi.FlatAppearance.BorderSize = 0;
            btnTuChoi.FlatStyle = FlatStyle.Flat;
            btnTuChoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTuChoi.ForeColor = Color.White;
            btnTuChoi.Location = new Point(514, 316);
            btnTuChoi.Size = new Size(150, 48);
            btnTuChoi.Text = "Từ chối";
            btnTuChoi.UseVisualStyleBackColor = false;

            btnNhapMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnNhapMoi.Cursor = Cursors.Hand;
            btnNhapMoi.FlatAppearance.BorderSize = 0;
            btnNhapMoi.FlatStyle = FlatStyle.Flat;
            btnNhapMoi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNhapMoi.ForeColor = Color.White;
            btnNhapMoi.Location = new Point(681, 316);
            btnNhapMoi.Size = new Size(135, 48);
            btnNhapMoi.Text = "Nhập mới";
            btnNhapMoi.UseVisualStyleBackColor = false;

            grpThongTin.Controls.AddRange(new Control[]
            {
                lblMaTruyen, txtMaTruyen, lblTrangThaiHienTai, txtTrangThaiHienTai,
                lblAdmin, cboAdmin, lblTenTruyen, txtTenTruyen, lblTacGia, txtTacGia,
                lblTheLoai, txtTheLoai, lblMoTa, txtMoTa, lblLiDo, txtLiDo,
                picAnhBia, btnDuyet, btnYeuCauSua, btnTuChoi, btnNhapMoi
            });

            // pnlSearch
            pnlSearch.BackColor = Color.FromArgb(248, 250, 252);
            pnlSearch.BorderStyle = BorderStyle.FixedSingle;
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Size = new Size(1363, 66);

            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 9.5F);
            lblTimKiem.Location = new Point(18, 20);
            lblTimKiem.Text = "Tìm truyện / tác giả:";

            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(175, 16);
            txtTimKiem.Size = new Size(360, 29);

            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            lblLocTrangThai.Location = new Point(558, 20);
            lblLocTrangThai.Text = "Trạng thái duyệt:";

            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "ChoDuyet", "DaDuyet", "YeuCauChinhSua", "TuChoi" });
            cboLocTrangThai.Location = new Point(695, 16);
            cboLocTrangThai.Size = new Size(190, 29);

            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(905, 11);
            btnTimKiem.Size = new Size(120, 42);
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;

            pnlSearch.Controls.AddRange(new Control[]
            {
                lblTimKiem, txtTimKiem, lblLocTrangThai, cboLocTrangThai, btnTimKiem
            });

            // dgvTruyen
            dgvTruyen.AllowUserToAddRows = false;
            dgvTruyen.AllowUserToDeleteRows = false;
            dgvTruyen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTruyen.BackgroundColor = Color.White;
            dgvTruyen.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTruyen.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvTruyen.ColumnHeadersHeight = 36;
            dgvTruyen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTruyen.DefaultCellStyle = cellStyle;
            dgvTruyen.Dock = DockStyle.Fill;
            dgvTruyen.EnableHeadersVisualStyles = false;
            dgvTruyen.GridColor = Color.FromArgb(226, 232, 240);
            dgvTruyen.MultiSelect = false;
            dgvTruyen.ReadOnly = true;
            dgvTruyen.RowHeadersVisible = false;
            dgvTruyen.RowTemplate.Height = 30;
            dgvTruyen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // tpLichSu
            tpLichSu.BackColor = Color.White;
            tpLichSu.Padding = new Padding(14, 16, 14, 16);
            tpLichSu.Text = "Lịch sử kiểm duyệt";
            tpLichSu.Controls.Add(dgvLichSu);
            tpLichSu.Controls.Add(pnlLichSuTop);

            pnlLichSuTop.BackColor = Color.FromArgb(248, 250, 252);
            pnlLichSuTop.BorderStyle = BorderStyle.FixedSingle;
            pnlLichSuTop.Dock = DockStyle.Top;
            pnlLichSuTop.Size = new Size(1363, 62);

            lblLichSuInfo.AutoSize = true;
            lblLichSuInfo.Font = new Font("Segoe UI", 9.5F);
            lblLichSuInfo.Location = new Point(18, 20);
            lblLichSuInfo.Text = "Chọn một truyện ở tab Kiểm duyệt để xem lịch sử riêng, hoặc bấm nút bên cạnh để xem toàn bộ.";

            btnXemTatCaLichSu.BackColor = Color.FromArgb(37, 99, 235);
            btnXemTatCaLichSu.Cursor = Cursors.Hand;
            btnXemTatCaLichSu.FlatAppearance.BorderSize = 0;
            btnXemTatCaLichSu.FlatStyle = FlatStyle.Flat;
            btnXemTatCaLichSu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXemTatCaLichSu.ForeColor = Color.White;
            btnXemTatCaLichSu.Location = new Point(760, 10);
            btnXemTatCaLichSu.Size = new Size(180, 40);
            btnXemTatCaLichSu.Text = "Xem tất cả lịch sử";
            btnXemTatCaLichSu.UseVisualStyleBackColor = false;

            pnlLichSuTop.Controls.Add(lblLichSuInfo);
            pnlLichSuTop.Controls.Add(btnXemTatCaLichSu);

            dgvLichSu.AllowUserToAddRows = false;
            dgvLichSu.AllowUserToDeleteRows = false;
            dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSu.BackgroundColor = Color.White;
            dgvLichSu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLichSu.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvLichSu.ColumnHeadersHeight = 36;
            dgvLichSu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLichSu.DefaultCellStyle = cellStyle;
            dgvLichSu.Dock = DockStyle.Fill;
            dgvLichSu.EnableHeadersVisualStyles = false;
            dgvLichSu.GridColor = Color.FromArgb(226, 232, 240);
            dgvLichSu.MultiSelect = false;
            dgvLichSu.ReadOnly = true;
            dgvLichSu.RowHeadersVisible = false;
            dgvLichSu.RowTemplate.Height = 30;
            dgvLichSu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // frmKiemDuyetTruyen
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1399, 988);
            Controls.Add(tabMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9F);
            Name = "frmKiemDuyetTruyen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kiểm duyệt Truyện - Đọc Giả Toàn Trí";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            tabMain.ResumeLayout(false);
            tpKiemDuyet.ResumeLayout(false);
            tpLichSu.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            pnlLichSuTop.ResumeLayout(false);
            pnlLichSuTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhBia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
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