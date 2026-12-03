using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace N7_D19_PM3
{
    partial class frmQuanLyChuong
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
            btnSua = new Button();
            btnThem = new Button();
            txtNoiDung = new TextBox();
            lblNoiDung = new Label();
            cboTrangThai = new ComboBox();
            lblTrangThai = new Label();
            txtTieuDe = new TextBox();
            lblTieuDeChuong = new Label();
            nudSoChuong = new NumericUpDown();
            lblSoChuong = new Label();
            cboTruyen = new ComboBox();
            lblTruyen = new Label();
            txtLuotDoc = new TextBox();
            lblLuotDoc = new Label();
            txtMaChuong = new TextBox();
            lblMa = new Label();
            grpDanhSach = new GroupBox();
            cboLocTruyen = new ComboBox();
            lblLocTruyen = new Label();
            dgvChuong = new DataGridView();
            pnlHeader.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoChuong).BeginInit();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChuong).BeginInit();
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
            lblTieuDe.Size = new Size(295, 30);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ CHƯƠNG TRUYỆN";
            // 
            // lblMoTaTieuDe
            // 
            lblMoTaTieuDe.AutoSize = true;
            lblMoTaTieuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblMoTaTieuDe.ForeColor = Color.LightGray;
            lblMoTaTieuDe.Location = new Point(24, 46);
            lblMoTaTieuDe.Name = "lblMoTaTieuDe";
            lblMoTaTieuDe.Size = new Size(495, 17);
            lblMoTaTieuDe.TabIndex = 1;
            lblMoTaTieuDe.Text = "Hệ thống quản lý truyện • Quản lý danh sách chương, số chương và trạng thái xuất bản";
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(txtNoiDung);
            grpThongTin.Controls.Add(lblNoiDung);
            grpThongTin.Controls.Add(cboTrangThai);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(txtTieuDe);
            grpThongTin.Controls.Add(lblTieuDeChuong);
            grpThongTin.Controls.Add(nudSoChuong);
            grpThongTin.Controls.Add(lblSoChuong);
            grpThongTin.Controls.Add(cboTruyen);
            grpThongTin.Controls.Add(lblTruyen);
            grpThongTin.Controls.Add(txtLuotDoc);
            grpThongTin.Controls.Add(lblLuotDoc);
            grpThongTin.Controls.Add(txtMaChuong);
            grpThongTin.Controls.Add(lblMa);
            grpThongTin.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            grpThongTin.Location = new Point(20, 88);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1080, 305);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin Chương truyện";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblMa.Location = new Point(22, 35);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(88, 19);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã chương:";
            // 
            // txtMaChuong
            // 
            txtMaChuong.BackColor = Color.FromArgb(229, 231, 235);
            txtMaChuong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtMaChuong.Location = new Point(155, 32);
            txtMaChuong.Name = "txtMaChuong";
            txtMaChuong.ReadOnly = true;
            txtMaChuong.Size = new Size(105, 26);
            txtMaChuong.TabIndex = 1;
            // 
            // lblLuotDoc
            // 
            lblLuotDoc.AutoSize = true;
            lblLuotDoc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblLuotDoc.Location = new Point(275, 35);
            lblLuotDoc.Name = "lblLuotDoc";
            lblLuotDoc.Size = new Size(69, 19);
            lblLuotDoc.TabIndex = 2;
            lblLuotDoc.Text = "Lượt đọc:";
            // 
            // txtLuotDoc
            // 
            txtLuotDoc.BackColor = Color.FromArgb(229, 231, 235);
            txtLuotDoc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtLuotDoc.Location = new Point(350, 32);
            txtLuotDoc.Name = "txtLuotDoc";
            txtLuotDoc.ReadOnly = true;
            txtLuotDoc.Size = new Size(85, 26);
            txtLuotDoc.TabIndex = 3;
            txtLuotDoc.Text = "0";
            // 
            // lblTruyen
            // 
            lblTruyen.AutoSize = true;
            lblTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTruyen.Location = new Point(22, 73);
            lblTruyen.Name = "lblTruyen";
            lblTruyen.Size = new Size(73, 19);
            lblTruyen.TabIndex = 4;
            lblTruyen.Text = "Truyện (*):";
            // 
            // cboTruyen
            // 
            cboTruyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            cboTruyen.FormattingEnabled = true;
            cboTruyen.Location = new Point(155, 70);
            cboTruyen.Name = "cboTruyen";
            cboTruyen.Size = new Size(280, 27);
            cboTruyen.TabIndex = 5;
            // 
            // lblSoChuong
            // 
            lblSoChuong.AutoSize = true;
            lblSoChuong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblSoChuong.Location = new Point(22, 111);
            lblSoChuong.Name = "lblSoChuong";
            lblSoChuong.Size = new Size(102, 19);
            lblSoChuong.TabIndex = 6;
            lblSoChuong.Text = "Số chương (*):";
            // 
            // nudSoChuong
            // 
            nudSoChuong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            nudSoChuong.Location = new Point(155, 108);
            nudSoChuong.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudSoChuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoChuong.Name = "nudSoChuong";
            nudSoChuong.Size = new Size(125, 26);
            nudSoChuong.TabIndex = 7;
            nudSoChuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblTieuDeChuong
            // 
            lblTieuDeChuong.AutoSize = true;
            lblTieuDeChuong.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTieuDeChuong.Location = new Point(22, 149);
            lblTieuDeChuong.Name = "lblTieuDeChuong";
            lblTieuDeChuong.Size = new Size(59, 19);
            lblTieuDeChuong.TabIndex = 8;
            lblTieuDeChuong.Text = "Tiêu đề:";
            // 
            // txtTieuDe
            // 
            txtTieuDe.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtTieuDe.Location = new Point(155, 146);
            txtTieuDe.Name = "txtTieuDe";
            txtTieuDe.Size = new Size(280, 26);
            txtTieuDe.TabIndex = 9;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTrangThai.Location = new Point(22, 187);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(99, 19);
            lblTrangThai.TabIndex = 10;
            lblTrangThai.Text = "Trạng thái (*):";
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(155, 184);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(280, 27);
            cboTrangThai.TabIndex = 11;
            // 
            // lblNoiDung
            // 
            lblNoiDung.AutoSize = true;
            lblNoiDung.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblNoiDung.Location = new Point(465, 32);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(146, 19);
            lblNoiDung.TabIndex = 12;
            lblNoiDung.Text = "Nội dung chương (*):";
            // 
            // txtNoiDung
            // 
            txtNoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNoiDung.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtNoiDung.Location = new Point(465, 58);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.ScrollBars = ScrollBars.Vertical;
            txtNoiDung.Size = new Size(593, 180);
            txtNoiDung.TabIndex = 13;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(128, 85, 217);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(22, 252);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(155, 38);
            btnThem.TabIndex = 14;
            btnThem.Text = "+ Thêm Chương";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(41, 40, 50);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(190, 252);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(125, 38);
            btnSua.TabIndex = 15;
            btnSua.Text = "Cập Nhật";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(185, 28, 28);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(328, 252);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 38);
            btnXoa.TabIndex = 16;
            btnXoa.Text = "Xóa";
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
            btnLamMoi.Location = new Point(456, 252);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(125, 38);
            btnLamMoi.TabIndex = 17;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDanhSach.BackColor = Color.White;
            grpDanhSach.Controls.Add(cboLocTruyen);
            grpDanhSach.Controls.Add(lblLocTruyen);
            grpDanhSach.Controls.Add(dgvChuong);
            grpDanhSach.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            grpDanhSach.Location = new Point(20, 405);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(1080, 295);
            grpDanhSach.TabIndex = 2;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách Chương truyện";
            // 
            // lblLocTruyen
            // 
            lblLocTruyen.AutoSize = true;
            lblLocTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblLocTruyen.Location = new Point(18, 34);
            lblLocTruyen.Name = "lblLocTruyen";
            lblLocTruyen.Size = new Size(115, 19);
            lblLocTruyen.TabIndex = 0;
            lblLocTruyen.Text = "Lọc theo truyện:";
            // 
            // cboLocTruyen
            // 
            cboLocTruyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTruyen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            cboLocTruyen.FormattingEnabled = true;
            cboLocTruyen.Location = new Point(142, 30);
            cboLocTruyen.Name = "cboLocTruyen";
            cboLocTruyen.Size = new Size(340, 27);
            cboLocTruyen.TabIndex = 1;
            cboLocTruyen.SelectedIndexChanged += cboLocTruyen_SelectedIndexChanged;
            // 
            // dgvChuong
            // 
            dgvChuong.AllowUserToAddRows = false;
            dgvChuong.AllowUserToDeleteRows = false;
            dgvChuong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChuong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChuong.BackgroundColor = Color.White;
            dgvChuong.BorderStyle = BorderStyle.FixedSingle;
            dgvChuong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChuong.GridColor = Color.LightGray;
            dgvChuong.Location = new Point(18, 68);
            dgvChuong.MultiSelect = false;
            dgvChuong.Name = "dgvChuong";
            dgvChuong.ReadOnly = true;
            dgvChuong.RowHeadersVisible = false;
            dgvChuong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChuong.Size = new Size(1044, 212);
            dgvChuong.TabIndex = 2;
            dgvChuong.CellClick += dgvChuong_CellClick;
            dgvChuong.CellFormatting += dgvChuong_CellFormatting;
            // 
            // frmQuanLyChuong
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1120, 720);
            Controls.Add(grpDanhSach);
            Controls.Add(grpThongTin);
            Controls.Add(pnlHeader);
            Name = "frmQuanLyChuong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Trị DGTT_Data - Quản Lý Chương Truyện";
            Load += frmQuanLyChuong_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoChuong).EndInit();
            grpDanhSach.ResumeLayout(false);
            grpDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChuong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblMoTaTieuDe;
        private GroupBox grpThongTin;
        private Label lblMa;
        private TextBox txtMaChuong;
        private Label lblLuotDoc;
        private TextBox txtLuotDoc;
        private Label lblTruyen;
        private ComboBox cboTruyen;
        private Label lblSoChuong;
        private NumericUpDown nudSoChuong;
        private Label lblTieuDeChuong;
        private TextBox txtTieuDe;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Label lblNoiDung;
        private TextBox txtNoiDung;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private GroupBox grpDanhSach;
        private Label lblLocTruyen;
        private ComboBox cboLocTruyen;
        private DataGridView dgvChuong;
    }
}