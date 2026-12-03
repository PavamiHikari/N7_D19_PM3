using System.Drawing;
using System.Windows.Forms;

namespace Form_thống_kê_và_báo_cáo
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
            btnXuatCsv = new Button();
            lblTrangThaiCSDL = new Label();
            lblSubHeader = new Label();
            lblMainHeader = new Label();

            pnlFilterBar = new Panel();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnLocThongKe = new Button();

            tlpKpi = new TableLayoutPanel();
            pnlKpiTruyen = new Panel();
            lblKpiTruyenTitle = new Label();
            lblKpiTruyenVal = new Label();
            lblKpiTruyenSub = new Label();

            pnlKpiNguoiDung = new Panel();
            lblKpiNguoiDungTitle = new Label();
            lblKpiNguoiDungVal = new Label();
            lblKpiNguoiDungSub = new Label();

            pnlKpiLuotDoc = new Panel();
            lblKpiLuotDocTitle = new Label();
            lblKpiLuotDocVal = new Label();
            lblKpiLuotDocSub = new Label();

            pnlKpiNoiBat = new Panel();
            lblKpiNoiBatTitle = new Label();
            lblKpiNoiBatVal = new Label();
            lblKpiNoiBatSub = new Label();

            pnlKpiDangKy = new Panel();
            lblKpiDangKyTitle = new Label();
            lblKpiDangKyVal = new Label();
            lblKpiDangKySub = new Label();

            pnlKpiHoatDong = new Panel();
            lblKpiHoatDongTitle = new Label();
            lblKpiHoatDongVal = new Label();
            lblKpiHoatDongSub = new Label();

            tabMain = new TabControl();
            tpBieuDo = new TabPage();
            tlpCharts = new TableLayoutPanel();
            pnlChartTopTruyen = new Panel();
            pnlChartTheLoai = new Panel();

            tpTruyen = new TabPage();
            pnlTruyenFilter = new Panel();
            lblTimTruyen = new Label();
            txtTimTruyen = new TextBox();
            lblLocDuyet = new Label();
            cboTrangThaiDuyet = new ComboBox();
            chkChiLenTop = new CheckBox();
            btnTimTruyen = new Button();
            dgvTruyen = new DataGridView();

            tpNguoiDung = new TabPage();
            pnlNguoiDungFilter = new Panel();
            lblTimND = new Label();
            txtTimND = new TextBox();
            lblLocVaiTro = new Label();
            cboVaiTro = new ComboBox();
            lblLocTrangThaiND = new Label();
            cboTrangThaiND = new ComboBox();
            btnTimND = new Button();
            dgvNguoiDung = new DataGridView();

            tpHoatDong = new TabPage();
            pnlHoatDongFilter = new Panel();
            lblLoaiHoatDong = new Label();
            cboLoaiHoatDong = new ComboBox();
            dgvHoatDong = new DataGridView();

            pnlHeader.SuspendLayout();
            pnlFilterBar.SuspendLayout();
            tlpKpi.SuspendLayout();
            pnlKpiTruyen.SuspendLayout();
            pnlKpiNguoiDung.SuspendLayout();
            pnlKpiLuotDoc.SuspendLayout();
            pnlKpiNoiBat.SuspendLayout();
            pnlKpiDangKy.SuspendLayout();
            pnlKpiHoatDong.SuspendLayout();
            tabMain.SuspendLayout();
            tpBieuDo.SuspendLayout();
            tlpCharts.SuspendLayout();
            tpTruyen.SuspendLayout();
            pnlTruyenFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).BeginInit();
            tpNguoiDung.SuspendLayout();
            pnlNguoiDungFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).BeginInit();
            tpHoatDong.SuspendLayout();
            pnlHoatDongFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoatDong).BeginInit();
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
            pnlHeader.Controls.Add(btnXuatCsv);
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
            lblMainHeader.Text = "THỐNG KÊ & BÁO CÁO HỆ THỐNG";

            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 9F);
            lblSubHeader.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubHeader.Location = new Point(23, 59);
            lblSubHeader.Name = "lblSubHeader";
            lblSubHeader.Text = "Đọc Giả Toàn Trí • Thống kê số lượng truyện, người dùng, lượt đọc, truyện nổi bật, đăng ký và hoạt động hệ thống";

            lblTrangThaiCSDL.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTrangThaiCSDL.AutoSize = true;
            lblTrangThaiCSDL.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
            lblTrangThaiCSDL.Location = new Point(845, 36);
            lblTrangThaiCSDL.Name = "lblTrangThaiCSDL";
            lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";

            btnXuatCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXuatCsv.BackColor = Color.FromArgb(40, 167, 69);
            btnXuatCsv.Cursor = Cursors.Hand;
            btnXuatCsv.FlatAppearance.BorderSize = 0;
            btnXuatCsv.FlatStyle = FlatStyle.Flat;
            btnXuatCsv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnXuatCsv.ForeColor = Color.White;
            btnXuatCsv.Location = new Point(1100, 24);
            btnXuatCsv.Name = "btnXuatCsv";
            btnXuatCsv.Size = new Size(148, 48);
            btnXuatCsv.Text = "Xuất báo cáo CSV";
            btnXuatCsv.UseVisualStyleBackColor = false;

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

            // pnlFilterBar
            pnlFilterBar.BackColor = Color.FromArgb(248, 250, 252);
            pnlFilterBar.BorderStyle = BorderStyle.FixedSingle;
            pnlFilterBar.Controls.Add(lblTuNgay);
            pnlFilterBar.Controls.Add(dtpTuNgay);
            pnlFilterBar.Controls.Add(lblDenNgay);
            pnlFilterBar.Controls.Add(dtpDenNgay);
            pnlFilterBar.Controls.Add(btnLocThongKe);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(0, 96);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1390, 58);
            pnlFilterBar.TabIndex = 1;

            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTuNgay.Location = new Point(21, 18);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Text = "Từ ngày:";

            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Font = new Font("Segoe UI", 9.5F);
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(94, 14);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(150, 29);

            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDenNgay.Location = new Point(264, 18);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Text = "Đến ngày:";

            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Font = new Font("Segoe UI", 9.5F);
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(346, 14);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(150, 29);

            btnLocThongKe.BackColor = Color.FromArgb(37, 99, 235);
            btnLocThongKe.Cursor = Cursors.Hand;
            btnLocThongKe.FlatAppearance.BorderSize = 0;
            btnLocThongKe.FlatStyle = FlatStyle.Flat;
            btnLocThongKe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLocThongKe.ForeColor = Color.White;
            btnLocThongKe.Location = new Point(518, 10);
            btnLocThongKe.Name = "btnLocThongKe";
            btnLocThongKe.Size = new Size(140, 38);
            btnLocThongKe.Text = "Áp dụng kỳ lọc";
            btnLocThongKe.UseVisualStyleBackColor = false;

            // tlpKpi
            tlpKpi.BackColor = Color.FromArgb(248, 250, 252);
            tlpKpi.ColumnCount = 6;
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.Controls.Add(pnlKpiTruyen, 0, 0);
            tlpKpi.Controls.Add(pnlKpiNguoiDung, 1, 0);
            tlpKpi.Controls.Add(pnlKpiLuotDoc, 2, 0);
            tlpKpi.Controls.Add(pnlKpiNoiBat, 3, 0);
            tlpKpi.Controls.Add(pnlKpiDangKy, 4, 0);
            tlpKpi.Controls.Add(pnlKpiHoatDong, 5, 0);
            tlpKpi.Dock = DockStyle.Top;
            tlpKpi.Location = new Point(0, 154);
            tlpKpi.Name = "tlpKpi";
            tlpKpi.Padding = new Padding(14, 10, 14, 10);
            tlpKpi.RowCount = 1;
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpi.Size = new Size(1390, 118);
            tlpKpi.TabIndex = 2;

            // KPI 1
            pnlKpiTruyen.BackColor = Color.White;
            pnlKpiTruyen.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiTruyen.Controls.Add(lblKpiTruyenTitle);
            pnlKpiTruyen.Controls.Add(lblKpiTruyenVal);
            pnlKpiTruyen.Controls.Add(lblKpiTruyenSub);
            pnlKpiTruyen.Dock = DockStyle.Fill;
            pnlKpiTruyen.Margin = new Padding(5, 2, 5, 2);
            pnlKpiTruyen.Name = "pnlKpiTruyen";
            lblKpiTruyenTitle.AutoSize = true;
            lblKpiTruyenTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiTruyenTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiTruyenTitle.Location = new Point(10, 12);
            lblKpiTruyenTitle.Name = "lblKpiTruyenTitle";
            lblKpiTruyenTitle.Text = "TỔNG SỐ TRUYỆN";
            lblKpiTruyenVal.AutoSize = true;
            lblKpiTruyenVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiTruyenVal.ForeColor = Color.FromArgb(37, 99, 235);
            lblKpiTruyenVal.Location = new Point(10, 32);
            lblKpiTruyenVal.Name = "lblKpiTruyenVal";
            lblKpiTruyenVal.Text = "0";
            lblKpiTruyenSub.AutoSize = true;
            lblKpiTruyenSub.Font = new Font("Segoe UI", 8F);
            lblKpiTruyenSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiTruyenSub.Location = new Point(10, 70);
            lblKpiTruyenSub.Name = "lblKpiTruyenSub";
            lblKpiTruyenSub.Text = "";

            // KPI 2
            pnlKpiNguoiDung.BackColor = Color.White;
            pnlKpiNguoiDung.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiNguoiDung.Controls.Add(lblKpiNguoiDungTitle);
            pnlKpiNguoiDung.Controls.Add(lblKpiNguoiDungVal);
            pnlKpiNguoiDung.Controls.Add(lblKpiNguoiDungSub);
            pnlKpiNguoiDung.Dock = DockStyle.Fill;
            pnlKpiNguoiDung.Margin = new Padding(5, 2, 5, 2);
            pnlKpiNguoiDung.Name = "pnlKpiNguoiDung";
            lblKpiNguoiDungTitle.AutoSize = true;
            lblKpiNguoiDungTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiNguoiDungTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiNguoiDungTitle.Location = new Point(10, 12);
            lblKpiNguoiDungTitle.Name = "lblKpiNguoiDungTitle";
            lblKpiNguoiDungTitle.Text = "NGƯỜI DÙNG";
            lblKpiNguoiDungVal.AutoSize = true;
            lblKpiNguoiDungVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiNguoiDungVal.ForeColor = Color.FromArgb(22, 163, 74);
            lblKpiNguoiDungVal.Location = new Point(10, 32);
            lblKpiNguoiDungVal.Name = "lblKpiNguoiDungVal";
            lblKpiNguoiDungVal.Text = "0";
            lblKpiNguoiDungSub.AutoSize = true;
            lblKpiNguoiDungSub.Font = new Font("Segoe UI", 8F);
            lblKpiNguoiDungSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiNguoiDungSub.Location = new Point(10, 70);
            lblKpiNguoiDungSub.Name = "lblKpiNguoiDungSub";
            lblKpiNguoiDungSub.Text = "";

            // KPI 3
            pnlKpiLuotDoc.BackColor = Color.White;
            pnlKpiLuotDoc.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiLuotDoc.Controls.Add(lblKpiLuotDocTitle);
            pnlKpiLuotDoc.Controls.Add(lblKpiLuotDocVal);
            pnlKpiLuotDoc.Controls.Add(lblKpiLuotDocSub);
            pnlKpiLuotDoc.Dock = DockStyle.Fill;
            pnlKpiLuotDoc.Margin = new Padding(5, 2, 5, 2);
            pnlKpiLuotDoc.Name = "pnlKpiLuotDoc";
            lblKpiLuotDocTitle.AutoSize = true;
            lblKpiLuotDocTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiLuotDocTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiLuotDocTitle.Location = new Point(10, 12);
            lblKpiLuotDocTitle.Name = "lblKpiLuotDocTitle";
            lblKpiLuotDocTitle.Text = "TỔNG LƯỢT ĐỌC";
            lblKpiLuotDocVal.AutoSize = true;
            lblKpiLuotDocVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiLuotDocVal.ForeColor = Color.FromArgb(124, 58, 237);
            lblKpiLuotDocVal.Location = new Point(10, 32);
            lblKpiLuotDocVal.Name = "lblKpiLuotDocVal";
            lblKpiLuotDocVal.Text = "0";
            lblKpiLuotDocSub.AutoSize = true;
            lblKpiLuotDocSub.Font = new Font("Segoe UI", 8F);
            lblKpiLuotDocSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiLuotDocSub.Location = new Point(10, 70);
            lblKpiLuotDocSub.Name = "lblKpiLuotDocSub";
            lblKpiLuotDocSub.Text = "";

            // KPI 4
            pnlKpiNoiBat.BackColor = Color.White;
            pnlKpiNoiBat.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiNoiBat.Controls.Add(lblKpiNoiBatTitle);
            pnlKpiNoiBat.Controls.Add(lblKpiNoiBatVal);
            pnlKpiNoiBat.Controls.Add(lblKpiNoiBatSub);
            pnlKpiNoiBat.Dock = DockStyle.Fill;
            pnlKpiNoiBat.Margin = new Padding(5, 2, 5, 2);
            pnlKpiNoiBat.Name = "pnlKpiNoiBat";
            lblKpiNoiBatTitle.AutoSize = true;
            lblKpiNoiBatTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiNoiBatTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiNoiBatTitle.Location = new Point(10, 12);
            lblKpiNoiBatTitle.Name = "lblKpiNoiBatTitle";
            lblKpiNoiBatTitle.Text = "TRUYỆN NỔI BẬT";
            lblKpiNoiBatVal.AutoSize = true;
            lblKpiNoiBatVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiNoiBatVal.ForeColor = Color.FromArgb(217, 119, 6);
            lblKpiNoiBatVal.Location = new Point(10, 32);
            lblKpiNoiBatVal.Name = "lblKpiNoiBatVal";
            lblKpiNoiBatVal.Text = "0";
            lblKpiNoiBatSub.AutoSize = true;
            lblKpiNoiBatSub.Font = new Font("Segoe UI", 8F);
            lblKpiNoiBatSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiNoiBatSub.Location = new Point(10, 70);
            lblKpiNoiBatSub.Name = "lblKpiNoiBatSub";
            lblKpiNoiBatSub.Text = "";

            // KPI 5
            pnlKpiDangKy.BackColor = Color.White;
            pnlKpiDangKy.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiDangKy.Controls.Add(lblKpiDangKyTitle);
            pnlKpiDangKy.Controls.Add(lblKpiDangKyVal);
            pnlKpiDangKy.Controls.Add(lblKpiDangKySub);
            pnlKpiDangKy.Dock = DockStyle.Fill;
            pnlKpiDangKy.Margin = new Padding(5, 2, 5, 2);
            pnlKpiDangKy.Name = "pnlKpiDangKy";
            lblKpiDangKyTitle.AutoSize = true;
            lblKpiDangKyTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiDangKyTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiDangKyTitle.Location = new Point(10, 12);
            lblKpiDangKyTitle.Name = "lblKpiDangKyTitle";
            lblKpiDangKyTitle.Text = "ĐĂNG KÝ TRONG KỲ";
            lblKpiDangKyVal.AutoSize = true;
            lblKpiDangKyVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiDangKyVal.ForeColor = Color.FromArgb(8, 145, 178);
            lblKpiDangKyVal.Location = new Point(10, 32);
            lblKpiDangKyVal.Name = "lblKpiDangKyVal";
            lblKpiDangKyVal.Text = "0";
            lblKpiDangKySub.AutoSize = true;
            lblKpiDangKySub.Font = new Font("Segoe UI", 8F);
            lblKpiDangKySub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiDangKySub.Location = new Point(10, 70);
            lblKpiDangKySub.Name = "lblKpiDangKySub";
            lblKpiDangKySub.Text = "";

            // KPI 6
            pnlKpiHoatDong.BackColor = Color.White;
            pnlKpiHoatDong.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiHoatDong.Controls.Add(lblKpiHoatDongTitle);
            pnlKpiHoatDong.Controls.Add(lblKpiHoatDongVal);
            pnlKpiHoatDong.Controls.Add(lblKpiHoatDongSub);
            pnlKpiHoatDong.Dock = DockStyle.Fill;
            pnlKpiHoatDong.Margin = new Padding(5, 2, 5, 2);
            pnlKpiHoatDong.Name = "pnlKpiHoatDong";
            lblKpiHoatDongTitle.AutoSize = true;
            lblKpiHoatDongTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiHoatDongTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiHoatDongTitle.Location = new Point(10, 12);
            lblKpiHoatDongTitle.Name = "lblKpiHoatDongTitle";
            lblKpiHoatDongTitle.Text = "VI PHẠM / BÌNH LUẬN";
            lblKpiHoatDongVal.AutoSize = true;
            lblKpiHoatDongVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiHoatDongVal.ForeColor = Color.FromArgb(220, 53, 69);
            lblKpiHoatDongVal.Location = new Point(10, 32);
            lblKpiHoatDongVal.Name = "lblKpiHoatDongVal";
            lblKpiHoatDongVal.Text = "0";
            lblKpiHoatDongSub.AutoSize = true;
            lblKpiHoatDongSub.Font = new Font("Segoe UI", 8F);
            lblKpiHoatDongSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiHoatDongSub.Location = new Point(10, 70);
            lblKpiHoatDongSub.Name = "lblKpiHoatDongSub";
            lblKpiHoatDongSub.Text = "";

            // tabMain
            tabMain.Controls.Add(tpBieuDo);
            tabMain.Controls.Add(tpTruyen);
            tabMain.Controls.Add(tpNguoiDung);
            tabMain.Controls.Add(tpHoatDong);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabMain.ItemSize = new Size(230, 34);
            tabMain.Location = new Point(0, 272);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1390, 548);
            tabMain.SizeMode = TabSizeMode.Fixed;
            tabMain.TabIndex = 3;

            // tpBieuDo
            tpBieuDo.BackColor = Color.White;
            tpBieuDo.Controls.Add(tlpCharts);
            tpBieuDo.Name = "tpBieuDo";
            tpBieuDo.Padding = new Padding(14, 16, 14, 16);
            tpBieuDo.Text = "Biểu đồ tổng quan";

            tlpCharts.ColumnCount = 2;
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpCharts.Controls.Add(pnlChartTopTruyen, 0, 0);
            tlpCharts.Controls.Add(pnlChartTheLoai, 1, 0);
            tlpCharts.Dock = DockStyle.Fill;
            tlpCharts.Name = "tlpCharts";
            tlpCharts.RowCount = 1;
            tlpCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlChartTopTruyen.BackColor = Color.White;
            pnlChartTopTruyen.BorderStyle = BorderStyle.FixedSingle;
            pnlChartTopTruyen.Dock = DockStyle.Fill;
            pnlChartTopTruyen.Margin = new Padding(0, 0, 8, 0);
            pnlChartTopTruyen.Name = "pnlChartTopTruyen";

            pnlChartTheLoai.BackColor = Color.White;
            pnlChartTheLoai.BorderStyle = BorderStyle.FixedSingle;
            pnlChartTheLoai.Dock = DockStyle.Fill;
            pnlChartTheLoai.Margin = new Padding(8, 0, 0, 0);
            pnlChartTheLoai.Name = "pnlChartTheLoai";

            // tpTruyen
            tpTruyen.BackColor = Color.White;
            tpTruyen.Controls.Add(dgvTruyen);
            tpTruyen.Controls.Add(pnlTruyenFilter);
            tpTruyen.Name = "tpTruyen";
            tpTruyen.Padding = new Padding(14, 16, 14, 16);
            tpTruyen.Text = "Truyện nổi bật & Lượt đọc";

            pnlTruyenFilter.BackColor = Color.FromArgb(248, 250, 252);
            pnlTruyenFilter.BorderStyle = BorderStyle.FixedSingle;
            pnlTruyenFilter.Controls.Add(lblTimTruyen);
            pnlTruyenFilter.Controls.Add(txtTimTruyen);
            pnlTruyenFilter.Controls.Add(lblLocDuyet);
            pnlTruyenFilter.Controls.Add(cboTrangThaiDuyet);
            pnlTruyenFilter.Controls.Add(chkChiLenTop);
            pnlTruyenFilter.Controls.Add(btnTimTruyen);
            pnlTruyenFilter.Dock = DockStyle.Top;
            pnlTruyenFilter.Name = "pnlTruyenFilter";
            pnlTruyenFilter.Size = new Size(1354, 64);

            lblTimTruyen.AutoSize = true;
            lblTimTruyen.Font = new Font("Segoe UI", 9.5F);
            lblTimTruyen.Location = new Point(16, 20);
            lblTimTruyen.Name = "lblTimTruyen";
            lblTimTruyen.Text = "Tìm tên truyện / tác giả:";

            txtTimTruyen.Font = new Font("Segoe UI", 9.5F);
            txtTimTruyen.Location = new Point(182, 16);
            txtTimTruyen.Name = "txtTimTruyen";
            txtTimTruyen.Size = new Size(265, 29);

            lblLocDuyet.AutoSize = true;
            lblLocDuyet.Font = new Font("Segoe UI", 9.5F);
            lblLocDuyet.Location = new Point(468, 20);
            lblLocDuyet.Name = "lblLocDuyet";
            lblLocDuyet.Text = "Trạng thái duyệt:";

            cboTrangThaiDuyet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiDuyet.Font = new Font("Segoe UI", 9.5F);
            cboTrangThaiDuyet.Items.AddRange(new object[] { "Tất cả", "DaDuyet", "ChoDuyet", "YeuCauChinhSua", "TuChoi" });
            cboTrangThaiDuyet.Location = new Point(588, 16);
            cboTrangThaiDuyet.Name = "cboTrangThaiDuyet";
            cboTrangThaiDuyet.Size = new Size(165, 29);

            chkChiLenTop.AutoSize = true;
            chkChiLenTop.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkChiLenTop.ForeColor = Color.FromArgb(217, 119, 6);
            chkChiLenTop.Location = new Point(774, 19);
            chkChiLenTop.Name = "chkChiLenTop";
            chkChiLenTop.Text = "Chỉ hiện truyện nổi bật (Lên Top)";

            btnTimTruyen.BackColor = Color.FromArgb(37, 99, 235);
            btnTimTruyen.Cursor = Cursors.Hand;
            btnTimTruyen.FlatAppearance.BorderSize = 0;
            btnTimTruyen.FlatStyle = FlatStyle.Flat;
            btnTimTruyen.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimTruyen.ForeColor = Color.White;
            btnTimTruyen.Location = new Point(1040, 12);
            btnTimTruyen.Name = "btnTimTruyen";
            btnTimTruyen.Size = new Size(120, 40);
            btnTimTruyen.Text = "Tìm kiếm";
            btnTimTruyen.UseVisualStyleBackColor = false;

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
            dgvTruyen.Name = "dgvTruyen";
            dgvTruyen.ReadOnly = true;
            dgvTruyen.RowHeadersVisible = false;
            dgvTruyen.RowTemplate.Height = 30;
            dgvTruyen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // tpNguoiDung
            tpNguoiDung.BackColor = Color.White;
            tpNguoiDung.Controls.Add(dgvNguoiDung);
            tpNguoiDung.Controls.Add(pnlNguoiDungFilter);
            tpNguoiDung.Name = "tpNguoiDung";
            tpNguoiDung.Padding = new Padding(14, 16, 14, 16);
            tpNguoiDung.Text = "Người dùng & Lượt đăng ký";

            pnlNguoiDungFilter.BackColor = Color.FromArgb(248, 250, 252);
            pnlNguoiDungFilter.BorderStyle = BorderStyle.FixedSingle;
            pnlNguoiDungFilter.Controls.Add(lblTimND);
            pnlNguoiDungFilter.Controls.Add(txtTimND);
            pnlNguoiDungFilter.Controls.Add(lblLocVaiTro);
            pnlNguoiDungFilter.Controls.Add(cboVaiTro);
            pnlNguoiDungFilter.Controls.Add(lblLocTrangThaiND);
            pnlNguoiDungFilter.Controls.Add(cboTrangThaiND);
            pnlNguoiDungFilter.Controls.Add(btnTimND);
            pnlNguoiDungFilter.Dock = DockStyle.Top;
            pnlNguoiDungFilter.Name = "pnlNguoiDungFilter";
            pnlNguoiDungFilter.Size = new Size(1354, 64);

            lblTimND.AutoSize = true;
            lblTimND.Font = new Font("Segoe UI", 9.5F);
            lblTimND.Location = new Point(16, 20);
            lblTimND.Name = "lblTimND";
            lblTimND.Text = "Tìm tên / tài khoản:";

            txtTimND.Font = new Font("Segoe UI", 9.5F);
            txtTimND.Location = new Point(156, 16);
            txtTimND.Name = "txtTimND";
            txtTimND.Size = new Size(265, 29);

            lblLocVaiTro.AutoSize = true;
            lblLocVaiTro.Font = new Font("Segoe UI", 9.5F);
            lblLocVaiTro.Location = new Point(442, 20);
            lblLocVaiTro.Name = "lblLocVaiTro";
            lblLocVaiTro.Text = "Vai trò:";

            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Font = new Font("Segoe UI", 9.5F);
            cboVaiTro.Items.AddRange(new object[] { "Tất cả", "Admin", "TacGia", "DocGia" });
            cboVaiTro.Location = new Point(502, 16);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(150, 29);

            lblLocTrangThaiND.AutoSize = true;
            lblLocTrangThaiND.Font = new Font("Segoe UI", 9.5F);
            lblLocTrangThaiND.Location = new Point(674, 20);
            lblLocTrangThaiND.Name = "lblLocTrangThaiND";
            lblLocTrangThaiND.Text = "Trạng thái:";

            cboTrangThaiND.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiND.Font = new Font("Segoe UI", 9.5F);
            cboTrangThaiND.Items.AddRange(new object[] { "Tất cả", "HoatDong", "BiKhoa" });
            cboTrangThaiND.Location = new Point(756, 16);
            cboTrangThaiND.Name = "cboTrangThaiND";
            cboTrangThaiND.Size = new Size(150, 29);

            btnTimND.BackColor = Color.FromArgb(37, 99, 235);
            btnTimND.Cursor = Cursors.Hand;
            btnTimND.FlatAppearance.BorderSize = 0;
            btnTimND.FlatStyle = FlatStyle.Flat;
            btnTimND.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTimND.ForeColor = Color.White;
            btnTimND.Location = new Point(928, 12);
            btnTimND.Name = "btnTimND";
            btnTimND.Size = new Size(120, 40);
            btnTimND.Text = "Tìm kiếm";
            btnTimND.UseVisualStyleBackColor = false;

            dgvNguoiDung.AllowUserToAddRows = false;
            dgvNguoiDung.AllowUserToDeleteRows = false;
            dgvNguoiDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNguoiDung.BackgroundColor = Color.White;
            dgvNguoiDung.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNguoiDung.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvNguoiDung.ColumnHeadersHeight = 36;
            dgvNguoiDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNguoiDung.DefaultCellStyle = cellStyle;
            dgvNguoiDung.Dock = DockStyle.Fill;
            dgvNguoiDung.EnableHeadersVisualStyles = false;
            dgvNguoiDung.GridColor = Color.FromArgb(226, 232, 240);
            dgvNguoiDung.MultiSelect = false;
            dgvNguoiDung.Name = "dgvNguoiDung";
            dgvNguoiDung.ReadOnly = true;
            dgvNguoiDung.RowHeadersVisible = false;
            dgvNguoiDung.RowTemplate.Height = 30;
            dgvNguoiDung.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // tpHoatDong
            tpHoatDong.BackColor = Color.White;
            tpHoatDong.Controls.Add(dgvHoatDong);
            tpHoatDong.Controls.Add(pnlHoatDongFilter);
            tpHoatDong.Name = "tpHoatDong";
            tpHoatDong.Padding = new Padding(14, 16, 14, 16);
            tpHoatDong.Text = "Hoạt động hệ thống";

            pnlHoatDongFilter.BackColor = Color.FromArgb(248, 250, 252);
            pnlHoatDongFilter.BorderStyle = BorderStyle.FixedSingle;
            pnlHoatDongFilter.Controls.Add(lblLoaiHoatDong);
            pnlHoatDongFilter.Controls.Add(cboLoaiHoatDong);
            pnlHoatDongFilter.Dock = DockStyle.Top;
            pnlHoatDongFilter.Name = "pnlHoatDongFilter";
            pnlHoatDongFilter.Size = new Size(1354, 64);

            lblLoaiHoatDong.AutoSize = true;
            lblLoaiHoatDong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLoaiHoatDong.Location = new Point(16, 20);
            lblLoaiHoatDong.Name = "lblLoaiHoatDong";
            lblLoaiHoatDong.Text = "Chọn nhật ký hoạt động:";

            cboLoaiHoatDong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiHoatDong.Font = new Font("Segoe UI", 9.5F);
            cboLoaiHoatDong.Items.AddRange(new object[]
            {
                "Lịch sử đọc gần đây",
                "Lịch sử kiểm duyệt truyện",
                "Báo cáo vi phạm"
            });
            cboLoaiHoatDong.Location = new Point(202, 16);
            cboLoaiHoatDong.Name = "cboLoaiHoatDong";
            cboLoaiHoatDong.Size = new Size(280, 29);

            dgvHoatDong.AllowUserToAddRows = false;
            dgvHoatDong.AllowUserToDeleteRows = false;
            dgvHoatDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoatDong.BackgroundColor = Color.White;
            dgvHoatDong.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHoatDong.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvHoatDong.ColumnHeadersHeight = 36;
            dgvHoatDong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHoatDong.DefaultCellStyle = cellStyle;
            dgvHoatDong.Dock = DockStyle.Fill;
            dgvHoatDong.EnableHeadersVisualStyles = false;
            dgvHoatDong.GridColor = Color.FromArgb(226, 232, 240);
            dgvHoatDong.MultiSelect = false;
            dgvHoatDong.Name = "dgvHoatDong";
            dgvHoatDong.ReadOnly = true;
            dgvHoatDong.RowHeadersVisible = false;
            dgvHoatDong.RowTemplate.Height = 30;
            dgvHoatDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1390, 820);
            Controls.Add(tabMain);
            Controls.Add(tlpKpi);
            Controls.Add(pnlFilterBar);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1120, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê và Báo cáo - Đọc Giả Toàn Trí";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            tlpKpi.ResumeLayout(false);
            pnlKpiTruyen.ResumeLayout(false);
            pnlKpiTruyen.PerformLayout();
            pnlKpiNguoiDung.ResumeLayout(false);
            pnlKpiNguoiDung.PerformLayout();
            pnlKpiLuotDoc.ResumeLayout(false);
            pnlKpiLuotDoc.PerformLayout();
            pnlKpiNoiBat.ResumeLayout(false);
            pnlKpiNoiBat.PerformLayout();
            pnlKpiDangKy.ResumeLayout(false);
            pnlKpiDangKy.PerformLayout();
            pnlKpiHoatDong.ResumeLayout(false);
            pnlKpiHoatDong.PerformLayout();
            tabMain.ResumeLayout(false);
            tpBieuDo.ResumeLayout(false);
            tlpCharts.ResumeLayout(false);
            tpTruyen.ResumeLayout(false);
            pnlTruyenFilter.ResumeLayout(false);
            pnlTruyenFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).EndInit();
            tpNguoiDung.ResumeLayout(false);
            pnlNguoiDungFilter.ResumeLayout(false);
            pnlNguoiDungFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).EndInit();
            tpHoatDong.ResumeLayout(false);
            pnlHoatDongFilter.ResumeLayout(false);
            pnlHoatDongFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoatDong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader = null!;
        private Button btnLamMoiHeThong = null!;
        private Button btnXuatCsv = null!;
        private Label lblTrangThaiCSDL = null!;
        private Label lblSubHeader = null!;
        private Label lblMainHeader = null!;

        private Panel pnlFilterBar = null!;
        private Label lblTuNgay = null!;
        private DateTimePicker dtpTuNgay = null!;
        private Label lblDenNgay = null!;
        private DateTimePicker dtpDenNgay = null!;
        private Button btnLocThongKe = null!;

        private TableLayoutPanel tlpKpi = null!;
        private Panel pnlKpiTruyen = null!;
        private Label lblKpiTruyenTitle = null!;
        private Label lblKpiTruyenVal = null!;
        private Label lblKpiTruyenSub = null!;
        private Panel pnlKpiNguoiDung = null!;
        private Label lblKpiNguoiDungTitle = null!;
        private Label lblKpiNguoiDungVal = null!;
        private Label lblKpiNguoiDungSub = null!;
        private Panel pnlKpiLuotDoc = null!;
        private Label lblKpiLuotDocTitle = null!;
        private Label lblKpiLuotDocVal = null!;
        private Label lblKpiLuotDocSub = null!;
        private Panel pnlKpiNoiBat = null!;
        private Label lblKpiNoiBatTitle = null!;
        private Label lblKpiNoiBatVal = null!;
        private Label lblKpiNoiBatSub = null!;
        private Panel pnlKpiDangKy = null!;
        private Label lblKpiDangKyTitle = null!;
        private Label lblKpiDangKyVal = null!;
        private Label lblKpiDangKySub = null!;
        private Panel pnlKpiHoatDong = null!;
        private Label lblKpiHoatDongTitle = null!;
        private Label lblKpiHoatDongVal = null!;
        private Label lblKpiHoatDongSub = null!;

        private TabControl tabMain = null!;
        private TabPage tpBieuDo = null!;
        private TableLayoutPanel tlpCharts = null!;
        private Panel pnlChartTopTruyen = null!;
        private Panel pnlChartTheLoai = null!;

        private TabPage tpTruyen = null!;
        private Panel pnlTruyenFilter = null!;
        private Label lblTimTruyen = null!;
        private TextBox txtTimTruyen = null!;
        private Label lblLocDuyet = null!;
        private ComboBox cboTrangThaiDuyet = null!;
        private CheckBox chkChiLenTop = null!;
        private Button btnTimTruyen = null!;
        private DataGridView dgvTruyen = null!;

        private TabPage tpNguoiDung = null!;
        private Panel pnlNguoiDungFilter = null!;
        private Label lblTimND = null!;
        private TextBox txtTimND = null!;
        private Label lblLocVaiTro = null!;
        private ComboBox cboVaiTro = null!;
        private Label lblLocTrangThaiND = null!;
        private ComboBox cboTrangThaiND = null!;
        private Button btnTimND = null!;
        private DataGridView dgvNguoiDung = null!;

        private TabPage tpHoatDong = null!;
        private Panel pnlHoatDongFilter = null!;
        private Label lblLoaiHoatDong = null!;
        private ComboBox cboLoaiHoatDong = null!;
        private DataGridView dgvHoatDong = null!;
    }
}
