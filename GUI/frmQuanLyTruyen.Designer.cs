namespace N7_D19_PM3
{
    partial class frmQuanLyTruyen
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
            lblMoTaTieuDe = new Label();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            picAnhBia = new PictureBox();
            txtLuotDoc = new TextBox();
            lblLuotDoc = new Label();
            txtDuyet = new TextBox();
            lblDuyet = new Label();
            txtTrangThai = new TextBox();
            lblTrangThai = new Label();
            txtTacGia = new TextBox();
            lblTacGia = new Label();
            txtTenTruyen = new TextBox();
            lblTenTruyen = new Label();
            txtMaTruyen = new TextBox();
            lblMaTruyen = new Label();
            grpDanhSach = new GroupBox();
            dgvTruyen = new DataGridView();
            btnTaiLai = new Button();
            btnTim = new Button();
            txtTimTenTruyen = new TextBox();
            lblLocTenTruyen = new Label();
            cboTacGia = new ComboBox();
            lblLocTacGia = new Label();
            pnlHeader.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhBia).BeginInit();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(41, 40, 50);
            pnlHeader.Controls.Add(lblMoTaTieuDe);
            pnlHeader.Controls.Add(lblTieuDe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1120, 76);
            pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(22, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(216, 30);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ TRUYỆN";
            // 
            // lblMoTaTieuDe
            // 
            lblMoTaTieuDe.AutoSize = true;
            lblMoTaTieuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblMoTaTieuDe.ForeColor = Color.LightGray;
            lblMoTaTieuDe.Location = new Point(24, 46);
            lblMoTaTieuDe.Name = "lblMoTaTieuDe";
            lblMoTaTieuDe.Size = new Size(445, 17);
            lblMoTaTieuDe.TabIndex = 1;
            lblMoTaTieuDe.Text = "Hệ thống quản lý truyện • Tra cứu thông tin truyện theo tác giả và xóa truyện";
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(picAnhBia);
            grpThongTin.Controls.Add(txtLuotDoc);
            grpThongTin.Controls.Add(lblLuotDoc);
            grpThongTin.Controls.Add(txtDuyet);
            grpThongTin.Controls.Add(lblDuyet);
            grpThongTin.Controls.Add(txtTrangThai);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(txtTacGia);
            grpThongTin.Controls.Add(lblTacGia);
            grpThongTin.Controls.Add(txtTenTruyen);
            grpThongTin.Controls.Add(lblTenTruyen);
            grpThongTin.Controls.Add(txtMaTruyen);
            grpThongTin.Controls.Add(lblMaTruyen);
            grpThongTin.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            grpThongTin.Location = new Point(20, 88);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1080, 265);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin Truyện";
            // 
            // lblMaTruyen
            // 
            lblMaTruyen.AutoSize = true;
            lblMaTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblMaTruyen.Location = new Point(22, 42);
            lblMaTruyen.Name = "lblMaTruyen";
            lblMaTruyen.Size = new Size(80, 19);
            lblMaTruyen.TabIndex = 0;
            lblMaTruyen.Text = "Mã truyện:";
            // 
            // txtMaTruyen
            // 
            txtMaTruyen.BackColor = Color.FromArgb(229, 231, 235);
            txtMaTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtMaTruyen.Location = new Point(135, 39);
            txtMaTruyen.Name = "txtMaTruyen";
            txtMaTruyen.ReadOnly = true;
            txtMaTruyen.Size = new Size(110, 26);
            txtMaTruyen.TabIndex = 1;
            // 
            // lblTenTruyen
            // 
            lblTenTruyen.AutoSize = true;
            lblTenTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTenTruyen.Location = new Point(22, 86);
            lblTenTruyen.Name = "lblTenTruyen";
            lblTenTruyen.Size = new Size(83, 19);
            lblTenTruyen.TabIndex = 2;
            lblTenTruyen.Text = "Tên truyện:";
            // 
            // txtTenTruyen
            // 
            txtTenTruyen.BackColor = Color.FromArgb(229, 231, 235);
            txtTenTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtTenTruyen.Location = new Point(135, 83);
            txtTenTruyen.Name = "txtTenTruyen";
            txtTenTruyen.ReadOnly = true;
            txtTenTruyen.Size = new Size(280, 26);
            txtTenTruyen.TabIndex = 3;
            // 
            // lblTacGia
            // 
            lblTacGia.AutoSize = true;
            lblTacGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTacGia.Location = new Point(22, 130);
            lblTacGia.Name = "lblTacGia";
            lblTacGia.Size = new Size(57, 19);
            lblTacGia.TabIndex = 4;
            lblTacGia.Text = "Tác giả:";
            // 
            // txtTacGia
            // 
            txtTacGia.BackColor = Color.FromArgb(229, 231, 235);
            txtTacGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtTacGia.Location = new Point(135, 127);
            txtTacGia.Name = "txtTacGia";
            txtTacGia.ReadOnly = true;
            txtTacGia.Size = new Size(280, 26);
            txtTacGia.TabIndex = 5;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTrangThai.Location = new Point(445, 42);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(81, 19);
            lblTrangThai.TabIndex = 6;
            lblTrangThai.Text = "Tình trạng:";
            // 
            // txtTrangThai
            // 
            txtTrangThai.BackColor = Color.FromArgb(229, 231, 235);
            txtTrangThai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtTrangThai.Location = new Point(545, 39);
            txtTrangThai.Name = "txtTrangThai";
            txtTrangThai.ReadOnly = true;
            txtTrangThai.Size = new Size(195, 26);
            txtTrangThai.TabIndex = 7;
            // 
            // lblDuyet
            // 
            lblDuyet.AutoSize = true;
            lblDuyet.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblDuyet.Location = new Point(445, 86);
            lblDuyet.Name = "lblDuyet";
            lblDuyet.Size = new Size(49, 19);
            lblDuyet.TabIndex = 8;
            lblDuyet.Text = "Duyệt:";
            // 
            // txtDuyet
            // 
            txtDuyet.BackColor = Color.FromArgb(229, 231, 235);
            txtDuyet.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtDuyet.Location = new Point(545, 83);
            txtDuyet.Name = "txtDuyet";
            txtDuyet.ReadOnly = true;
            txtDuyet.Size = new Size(195, 26);
            txtDuyet.TabIndex = 9;
            // 
            // lblLuotDoc
            // 
            lblLuotDoc.AutoSize = true;
            lblLuotDoc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblLuotDoc.Location = new Point(445, 130);
            lblLuotDoc.Name = "lblLuotDoc";
            lblLuotDoc.Size = new Size(69, 19);
            lblLuotDoc.TabIndex = 10;
            lblLuotDoc.Text = "Lượt đọc:";
            // 
            // txtLuotDoc
            // 
            txtLuotDoc.BackColor = Color.FromArgb(229, 231, 235);
            txtLuotDoc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtLuotDoc.Location = new Point(545, 127);
            txtLuotDoc.Name = "txtLuotDoc";
            txtLuotDoc.ReadOnly = true;
            txtLuotDoc.Size = new Size(195, 26);
            txtLuotDoc.TabIndex = 11;
            // 
            // picAnhBia
            // 
            picAnhBia.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            picAnhBia.BackColor = Color.FromArgb(248, 249, 250);
            picAnhBia.BorderStyle = BorderStyle.FixedSingle;
            picAnhBia.Location = new Point(820, 28);
            picAnhBia.Name = "picAnhBia";
            picAnhBia.Size = new Size(230, 215);
            picAnhBia.SizeMode = PictureBoxSizeMode.Zoom;
            picAnhBia.TabIndex = 12;
            picAnhBia.TabStop = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(185, 28, 28);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(22, 195);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(140, 38);
            btnXoa.TabIndex = 13;
            btnXoa.Text = "Xóa Truyện";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(175, 195);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(125, 38);
            btnLamMoi.TabIndex = 14;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDanhSach.BackColor = Color.White;
            grpDanhSach.Controls.Add(dgvTruyen);
            grpDanhSach.Controls.Add(btnTaiLai);
            grpDanhSach.Controls.Add(btnTim);
            grpDanhSach.Controls.Add(txtTimTenTruyen);
            grpDanhSach.Controls.Add(lblLocTenTruyen);
            grpDanhSach.Controls.Add(cboTacGia);
            grpDanhSach.Controls.Add(lblLocTacGia);
            grpDanhSach.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            grpDanhSach.Location = new Point(20, 365);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(1080, 335);
            grpDanhSach.TabIndex = 2;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách Truyện";
            // 
            // lblLocTacGia
            // 
            lblLocTacGia.AutoSize = true;
            lblLocTacGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblLocTacGia.Location = new Point(18, 35);
            lblLocTacGia.Name = "lblLocTacGia";
            lblLocTacGia.Size = new Size(57, 19);
            lblLocTacGia.TabIndex = 0;
            lblLocTacGia.Text = "Tác giả:";
            // 
            // cboTacGia
            // 
            cboTacGia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTacGia.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            cboTacGia.FormattingEnabled = true;
            cboTacGia.Location = new Point(82, 31);
            cboTacGia.Name = "cboTacGia";
            cboTacGia.Size = new Size(230, 27);
            cboTacGia.TabIndex = 1;
            // 
            // lblLocTenTruyen
            // 
            lblLocTenTruyen.AutoSize = true;
            lblLocTenTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblLocTenTruyen.Location = new Point(330, 35);
            lblLocTenTruyen.Name = "lblLocTenTruyen";
            lblLocTenTruyen.Size = new Size(83, 19);
            lblLocTenTruyen.TabIndex = 2;
            lblLocTenTruyen.Text = "Tên truyện:";
            // 
            // txtTimTenTruyen
            // 
            txtTimTenTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtTimTenTruyen.Location = new Point(422, 31);
            txtTimTenTruyen.Name = "txtTimTenTruyen";
            txtTimTenTruyen.Size = new Size(240, 26);
            txtTimTenTruyen.TabIndex = 3;
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.FromArgb(128, 85, 217);
            btnTim.FlatAppearance.BorderSize = 0;
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnTim.ForeColor = Color.White;
            btnTim.Location = new Point(678, 28);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(100, 33);
            btnTim.TabIndex = 4;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.BackColor = Color.FromArgb(41, 40, 50);
            btnTaiLai.FlatAppearance.BorderSize = 0;
            btnTaiLai.FlatStyle = FlatStyle.Flat;
            btnTaiLai.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnTaiLai.ForeColor = Color.White;
            btnTaiLai.Location = new Point(788, 28);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(105, 33);
            btnTaiLai.TabIndex = 5;
            btnTaiLai.Text = "Tải Lại";
            btnTaiLai.UseVisualStyleBackColor = false;
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // dgvTruyen
            // 
            dgvTruyen.AllowUserToAddRows = false;
            dgvTruyen.AllowUserToDeleteRows = false;
            dgvTruyen.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTruyen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTruyen.BackgroundColor = Color.White;
            dgvTruyen.BorderStyle = BorderStyle.FixedSingle;
            dgvTruyen.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTruyen.GridColor = Color.LightGray;
            dgvTruyen.Location = new Point(18, 72);
            dgvTruyen.MultiSelect = false;
            dgvTruyen.Name = "dgvTruyen";
            dgvTruyen.ReadOnly = true;
            dgvTruyen.RowHeadersVisible = false;
            dgvTruyen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTruyen.Size = new Size(1044, 248);
            dgvTruyen.TabIndex = 6;
            dgvTruyen.CellClick += dgvTruyen_CellClick;
            // 
            // frmQuanLyTruyen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1120, 720);
            Controls.Add(grpDanhSach);
            Controls.Add(grpThongTin);
            Controls.Add(pnlHeader);
            Name = "frmQuanLyTruyen";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Trị DGTT_Data - Quản Lý Truyện";
            Load += frmQuanLyTruyen_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAnhBia).EndInit();
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblMoTaTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaTruyen;
        private TextBox txtMaTruyen;
        private Label lblTenTruyen;
        private TextBox txtTenTruyen;
        private Label lblTacGia;
        private TextBox txtTacGia;
        private Label lblTrangThai;
        private TextBox txtTrangThai;
        private Label lblDuyet;
        private TextBox txtDuyet;
        private Label lblLuotDoc;
        private TextBox txtLuotDoc;
        private PictureBox picAnhBia;
        private Button btnXoa;
        private Button btnLamMoi;
        private GroupBox grpDanhSach;
        private Label lblLocTacGia;
        private ComboBox cboTacGia;
        private Label lblLocTenTruyen;
        private TextBox txtTimTenTruyen;
        private Button btnTim;
        private Button btnTaiLai;
        private DataGridView dgvTruyen;
    }
}