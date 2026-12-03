using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace N7_D19_PM3
{
    partial class frmQuanLyTheLoai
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
            txtMoTa = new TextBox();
            lblMoTa = new Label();
            txtTenTheLoai = new TextBox();
            lblTen = new Label();
            txtMaTheLoai = new TextBox();
            lblMa = new Label();
            grpDanhSach = new GroupBox();
            dgvTheLoai = new DataGridView();
            pnlHeader.SuspendLayout();
            grpThongTin.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).BeginInit();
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
            pnlHeader.Size = new Size(1050, 76);
            pnlHeader.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(22, 12);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(218, 30);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ THỂ LOẠI";
            // 
            // lblMoTaTieuDe
            // 
            lblMoTaTieuDe.AutoSize = true;
            lblMoTaTieuDe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblMoTaTieuDe.ForeColor = Color.LightGray;
            lblMoTaTieuDe.Location = new Point(24, 46);
            lblMoTaTieuDe.Name = "lblMoTaTieuDe";
            lblMoTaTieuDe.Size = new Size(418, 17);
            lblMoTaTieuDe.TabIndex = 1;
            lblMoTaTieuDe.Text = "Hệ thống quản lý truyện • Thêm, sửa, xóa và quản lý danh sách thể loại";
            // 
            // grpThongTin
            // 
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(txtMoTa);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(txtTenTheLoai);
            grpThongTin.Controls.Add(lblTen);
            grpThongTin.Controls.Add(txtMaTheLoai);
            grpThongTin.Controls.Add(lblMa);
            grpThongTin.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            grpThongTin.Location = new Point(20, 92);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1010, 245);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin Thể loại";
            // 
            // lblMa
            // 
            lblMa.AutoSize = true;
            lblMa.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblMa.Location = new Point(22, 36);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(85, 19);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã thể loại:";
            // 
            // txtMaTheLoai
            // 
            txtMaTheLoai.BackColor = Color.FromArgb(229, 231, 235);
            txtMaTheLoai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtMaTheLoai.Location = new Point(165, 33);
            txtMaTheLoai.Name = "txtMaTheLoai";
            txtMaTheLoai.ReadOnly = true;
            txtMaTheLoai.Size = new Size(140, 26);
            txtMaTheLoai.TabIndex = 1;
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblTen.Location = new Point(22, 74);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(110, 19);
            lblTen.TabIndex = 2;
            lblTen.Text = "Tên thể loại (*):";
            // 
            // txtTenTheLoai
            // 
            txtTenTheLoai.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtTenTheLoai.Location = new Point(165, 71);
            txtTenTheLoai.Name = "txtTenTheLoai";
            txtTenTheLoai.Size = new Size(460, 26);
            txtTenTheLoai.TabIndex = 3;
            // 
            // lblMoTa
            // 
            lblMoTa.AutoSize = true;
            lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            lblMoTa.Location = new Point(22, 112);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Size = new Size(48, 19);
            lblMoTa.TabIndex = 4;
            lblMoTa.Text = "Mô tả:";
            // 
            // txtMoTa
            // 
            txtMoTa.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtMoTa.Location = new Point(165, 109);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(460, 68);
            txtMoTa.TabIndex = 5;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(128, 85, 217);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new System.Drawing.Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(22, 192);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(155, 38);
            btnThem.TabIndex = 6;
            btnThem.Text = "+ Thêm Thể Loại";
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
            btnSua.Location = new Point(190, 192);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(125, 38);
            btnSua.TabIndex = 7;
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
            btnXoa.Location = new Point(328, 192);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(115, 38);
            btnXoa.TabIndex = 8;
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
            btnLamMoi.Location = new Point(456, 192);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(125, 38);
            btnLamMoi.TabIndex = 9;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDanhSach.BackColor = Color.White;
            grpDanhSach.Controls.Add(dgvTheLoai);
            grpDanhSach.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            grpDanhSach.Location = new Point(20, 350);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(1010, 290);
            grpDanhSach.TabIndex = 2;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "Danh sách Thể loại";
            // 
            // dgvTheLoai
            // 
            dgvTheLoai.AllowUserToAddRows = false;
            dgvTheLoai.AllowUserToDeleteRows = false;
            dgvTheLoai.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheLoai.BackgroundColor = Color.White;
            dgvTheLoai.BorderStyle = BorderStyle.FixedSingle;
            dgvTheLoai.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTheLoai.GridColor = Color.LightGray;
            dgvTheLoai.Location = new Point(18, 32);
            dgvTheLoai.MultiSelect = false;
            dgvTheLoai.Name = "dgvTheLoai";
            dgvTheLoai.ReadOnly = true;
            dgvTheLoai.RowHeadersVisible = false;
            dgvTheLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheLoai.Size = new Size(974, 242);
            dgvTheLoai.TabIndex = 0;
            dgvTheLoai.CellClick += dgvTheLoai_CellClick;
            // 
            // frmQuanLyTheLoai
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1050, 660);
            Controls.Add(grpDanhSach);
            Controls.Add(grpThongTin);
            Controls.Add(pnlHeader);
            Name = "frmQuanLyTheLoai";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Trị DGTT_Data - Quản Lý Thể Loại";
            Load += frmQuanLyTheLoai_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTieuDe;
        private Label lblMoTaTieuDe;
        private GroupBox grpThongTin;
        private Label lblMa;
        private TextBox txtMaTheLoai;
        private Label lblTen;
        private TextBox txtTenTheLoai;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private GroupBox grpDanhSach;
        private DataGridView dgvTheLoai;
    }
}