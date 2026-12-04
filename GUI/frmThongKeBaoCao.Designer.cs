namespace N7_D19_PM3.GUI
{
    partial class frmThongKeBaoCao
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblDbStatus = new Label();
            btnKetNoiDB = new Button();
            btnXuatCsv = new Button();

            pnlFilterBar = new Panel();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnLocThongKe = new Button();
            btnLamMoi = new Button();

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
            tabBieuDo = new TabPage();
            tlpCharts = new TableLayoutPanel();
            pnlChartTopTruyen = new Panel();
            pnlChartTheLoai = new Panel();

            tabTruyen = new TabPage();
            pnlTruyenFilter = new Panel();
            lblTimTruyen = new Label();
            txtTimTruyen = new TextBox();
            lblLocDuyet = new Label();
            cboTrangThaiDuyet = new ComboBox();
            chkChiLenTop = new CheckBox();
            dgvTruyen = new DataGridView();

            tabNguoiDung = new TabPage();
            pnlNguoiDungFilter = new Panel();
            lblTimND = new Label();
            txtTimND = new TextBox();
            lblLocVaiTro = new Label();
            cboVaiTro = new ComboBox();
            lblLocTrangThaiND = new Label();
            cboTrangThaiND = new ComboBox();
            dgvNguoiDung = new DataGridView();

            tabHoatDong = new TabPage();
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
            tabBieuDo.SuspendLayout();
            tlpCharts.SuspendLayout();
            tabTruyen.SuspendLayout();
            pnlTruyenFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).BeginInit();
            tabNguoiDung.SuspendLayout();
            pnlNguoiDungFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).BeginInit();
            tabHoatDong.SuspendLayout();
            pnlHoatDongFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoatDong).BeginInit();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblDbStatus);
            pnlHeader.Controls.Add(btnKetNoiDB);
            pnlHeader.Controls.Add(btnXuatCsv);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1240, 72);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "THỐNG KÊ & BÁO CÁO HỆ THỐNG";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(22, 42);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Đọc Giả Toàn Trí • Thống kê truyện, người dùng, lượt đọc, truyện nổi bật, đăng ký & hoạt động";

            lblDbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDbStatus.AutoSize = true;
            lblDbStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDbStatus.ForeColor = Color.FromArgb(250, 204, 21);
            lblDbStatus.Location = new Point(730, 26);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Text = "● Đang kiểm tra kết nối...";

            btnKetNoiDB.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnKetNoiDB.BackColor = Color.FromArgb(51, 65, 85);
            btnKetNoiDB.FlatAppearance.BorderSize = 0;
            btnKetNoiDB.FlatStyle = FlatStyle.Flat;
            btnKetNoiDB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKetNoiDB.ForeColor = Color.White;
            btnKetNoiDB.Location = new Point(980, 19);
            btnKetNoiDB.Name = "btnKetNoiDB";
            btnKetNoiDB.Size = new Size(110, 34);
            btnKetNoiDB.Text = "Kết nối CSDL";
            btnKetNoiDB.Cursor = Cursors.Hand;
            btnKetNoiDB.Click += btnKetNoiDB_Click;

            btnXuatCsv.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXuatCsv.BackColor = Color.FromArgb(22, 163, 74);
            btnXuatCsv.FlatAppearance.BorderSize = 0;
            btnXuatCsv.FlatStyle = FlatStyle.Flat;
            btnXuatCsv.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXuatCsv.ForeColor = Color.White;
            btnXuatCsv.Location = new Point(1100, 19);
            btnXuatCsv.Name = "btnXuatCsv";
            btnXuatCsv.Size = new Size(122, 34);
            btnXuatCsv.Text = "Xuất báo cáo CSV";
            btnXuatCsv.Cursor = Cursors.Hand;
            btnXuatCsv.Click += btnXuatCsv_Click;

            // 
            // pnlFilterBar
            // 
            pnlFilterBar.BackColor = Color.FromArgb(241, 245, 249);
            pnlFilterBar.Controls.Add(lblTuNgay);
            pnlFilterBar.Controls.Add(dtpTuNgay);
            pnlFilterBar.Controls.Add(lblDenNgay);
            pnlFilterBar.Controls.Add(dtpDenNgay);
            pnlFilterBar.Controls.Add(btnLocThongKe);
            pnlFilterBar.Controls.Add(btnLamMoi);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(0, 72);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Size = new Size(1240, 48);

            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTuNgay.Location = new Point(20, 14);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Text = "Từ ngày:";

            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Font = new Font("Segoe UI", 9.5F);
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(88, 10);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(135, 27);

            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDenNgay.Location = new Point(242, 14);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Text = "Đến ngày:";

            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Font = new Font("Segoe UI", 9.5F);
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(316, 10);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(135, 27);

            btnLocThongKe.BackColor = Color.FromArgb(37, 99, 235);
            btnLocThongKe.FlatAppearance.BorderSize = 0;
            btnLocThongKe.FlatStyle = FlatStyle.Flat;
            btnLocThongKe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLocThongKe.ForeColor = Color.White;
            btnLocThongKe.Location = new Point(468, 9);
            btnLocThongKe.Name = "btnLocThongKe";
            btnLocThongKe.Size = new Size(115, 30);
            btnLocThongKe.Text = "Áp dụng kỳ lọc";
            btnLocThongKe.Cursor = Cursors.Hand;
            btnLocThongKe.Click += btnLocThongKe_Click;

            btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(593, 9);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 30);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.Click += btnLamMoi_Click;

            // 
            // tlpKpi
            // 
            tlpKpi.BackColor = Color.FromArgb(248, 250, 252);
            tlpKpi.ColumnCount = 6;
            tlpKpi.Dock = DockStyle.Top;
            tlpKpi.Location = new Point(0, 120);
            tlpKpi.Name = "tlpKpi";
            tlpKpi.Padding = new Padding(14, 10, 14, 10);
            tlpKpi.RowCount = 1;
            tlpKpi.Size = new Size(1240, 116);
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.6667F));
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlKpiTruyen.BackColor = Color.White;
            pnlKpiTruyen.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiTruyen.Dock = DockStyle.Fill;
            pnlKpiTruyen.Margin = new Padding(5, 2, 5, 2);
            pnlKpiTruyen.Name = "pnlKpiTruyen";
            pnlKpiTruyen.Controls.Add(lblKpiTruyenTitle);
            pnlKpiTruyen.Controls.Add(lblKpiTruyenVal);
            pnlKpiTruyen.Controls.Add(lblKpiTruyenSub);
            lblKpiTruyenTitle.AutoSize = true;
            lblKpiTruyenTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiTruyenTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiTruyenTitle.Location = new Point(10, 12);
            lblKpiTruyenTitle.Text = "TỔNG SỐ TRUYỆN";
            lblKpiTruyenVal.AutoSize = true;
            lblKpiTruyenVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiTruyenVal.ForeColor = Color.FromArgb(37, 99, 235);
            lblKpiTruyenVal.Location = new Point(10, 32);
            lblKpiTruyenVal.Text = "0";
            lblKpiTruyenSub.AutoSize = true;
            lblKpiTruyenSub.Font = new Font("Segoe UI", 8F);
            lblKpiTruyenSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiTruyenSub.Location = new Point(10, 68);

            pnlKpiNguoiDung.BackColor = Color.White;
            pnlKpiNguoiDung.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiNguoiDung.Dock = DockStyle.Fill;
            pnlKpiNguoiDung.Margin = new Padding(5, 2, 5, 2);
            pnlKpiNguoiDung.Name = "pnlKpiNguoiDung";
            pnlKpiNguoiDung.Controls.Add(lblKpiNguoiDungTitle);
            pnlKpiNguoiDung.Controls.Add(lblKpiNguoiDungVal);
            pnlKpiNguoiDung.Controls.Add(lblKpiNguoiDungSub);
            lblKpiNguoiDungTitle.AutoSize = true;
            lblKpiNguoiDungTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiNguoiDungTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiNguoiDungTitle.Location = new Point(10, 12);
            lblKpiNguoiDungTitle.Text = "NGƯỜI DÙNG";
            lblKpiNguoiDungVal.AutoSize = true;
            lblKpiNguoiDungVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiNguoiDungVal.ForeColor = Color.FromArgb(22, 163, 74);
            lblKpiNguoiDungVal.Location = new Point(10, 32);
            lblKpiNguoiDungVal.Text = "0";
            lblKpiNguoiDungSub.AutoSize = true;
            lblKpiNguoiDungSub.Font = new Font("Segoe UI", 8F);
            lblKpiNguoiDungSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiNguoiDungSub.Location = new Point(10, 68);

            pnlKpiLuotDoc.BackColor = Color.White;
            pnlKpiLuotDoc.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiLuotDoc.Dock = DockStyle.Fill;
            pnlKpiLuotDoc.Margin = new Padding(5, 2, 5, 2);
            pnlKpiLuotDoc.Name = "pnlKpiLuotDoc";
            pnlKpiLuotDoc.Controls.Add(lblKpiLuotDocTitle);
            pnlKpiLuotDoc.Controls.Add(lblKpiLuotDocVal);
            pnlKpiLuotDoc.Controls.Add(lblKpiLuotDocSub);
            lblKpiLuotDocTitle.AutoSize = true;
            lblKpiLuotDocTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiLuotDocTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiLuotDocTitle.Location = new Point(10, 12);
            lblKpiLuotDocTitle.Text = "TỔNG LƯỢT ĐỌC";
            lblKpiLuotDocVal.AutoSize = true;
            lblKpiLuotDocVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiLuotDocVal.ForeColor = Color.FromArgb(124, 58, 237);
            lblKpiLuotDocVal.Location = new Point(10, 32);
            lblKpiLuotDocVal.Text = "0";
            lblKpiLuotDocSub.AutoSize = true;
            lblKpiLuotDocSub.Font = new Font("Segoe UI", 8F);
            lblKpiLuotDocSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiLuotDocSub.Location = new Point(10, 68);

            pnlKpiNoiBat.BackColor = Color.White;
            pnlKpiNoiBat.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiNoiBat.Dock = DockStyle.Fill;
            pnlKpiNoiBat.Margin = new Padding(5, 2, 5, 2);
            pnlKpiNoiBat.Name = "pnlKpiNoiBat";
            pnlKpiNoiBat.Controls.Add(lblKpiNoiBatTitle);
            pnlKpiNoiBat.Controls.Add(lblKpiNoiBatVal);
            pnlKpiNoiBat.Controls.Add(lblKpiNoiBatSub);
            lblKpiNoiBatTitle.AutoSize = true;
            lblKpiNoiBatTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiNoiBatTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiNoiBatTitle.Location = new Point(10, 12);
            lblKpiNoiBatTitle.Text = "TRUYỆN NỔI BẬT";
            lblKpiNoiBatVal.AutoSize = true;
            lblKpiNoiBatVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiNoiBatVal.ForeColor = Color.FromArgb(217, 119, 6);
            lblKpiNoiBatVal.Location = new Point(10, 32);
            lblKpiNoiBatVal.Text = "0";
            lblKpiNoiBatSub.AutoSize = true;
            lblKpiNoiBatSub.Font = new Font("Segoe UI", 8F);
            lblKpiNoiBatSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiNoiBatSub.Location = new Point(10, 68);

            pnlKpiDangKy.BackColor = Color.White;
            pnlKpiDangKy.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiDangKy.Dock = DockStyle.Fill;
            pnlKpiDangKy.Margin = new Padding(5, 2, 5, 2);
            pnlKpiDangKy.Name = "pnlKpiDangKy";
            pnlKpiDangKy.Controls.Add(lblKpiDangKyTitle);
            pnlKpiDangKy.Controls.Add(lblKpiDangKyVal);
            pnlKpiDangKy.Controls.Add(lblKpiDangKySub);
            lblKpiDangKyTitle.AutoSize = true;
            lblKpiDangKyTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiDangKyTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiDangKyTitle.Location = new Point(10, 12);
            lblKpiDangKyTitle.Text = "ĐĂNG KÝ TRONG KỲ";
            lblKpiDangKyVal.AutoSize = true;
            lblKpiDangKyVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiDangKyVal.ForeColor = Color.FromArgb(8, 145, 178);
            lblKpiDangKyVal.Location = new Point(10, 32);
            lblKpiDangKyVal.Text = "0";
            lblKpiDangKySub.AutoSize = true;
            lblKpiDangKySub.Font = new Font("Segoe UI", 8F);
            lblKpiDangKySub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiDangKySub.Location = new Point(10, 68);

            pnlKpiHoatDong.BackColor = Color.White;
            pnlKpiHoatDong.BorderStyle = BorderStyle.FixedSingle;
            pnlKpiHoatDong.Dock = DockStyle.Fill;
            pnlKpiHoatDong.Margin = new Padding(5, 2, 5, 2);
            pnlKpiHoatDong.Name = "pnlKpiHoatDong";
            pnlKpiHoatDong.Controls.Add(lblKpiHoatDongTitle);
            pnlKpiHoatDong.Controls.Add(lblKpiHoatDongVal);
            pnlKpiHoatDong.Controls.Add(lblKpiHoatDongSub);
            lblKpiHoatDongTitle.AutoSize = true;
            lblKpiHoatDongTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblKpiHoatDongTitle.ForeColor = Color.FromArgb(100, 116, 139);
            lblKpiHoatDongTitle.Location = new Point(10, 12);
            lblKpiHoatDongTitle.Text = "VI PHẠM / BÌNH LUẬN";
            lblKpiHoatDongVal.AutoSize = true;
            lblKpiHoatDongVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblKpiHoatDongVal.ForeColor = Color.FromArgb(220, 38, 38);
            lblKpiHoatDongVal.Location = new Point(10, 32);
            lblKpiHoatDongVal.Text = "0";
            lblKpiHoatDongSub.AutoSize = true;
            lblKpiHoatDongSub.Font = new Font("Segoe UI", 8F);
            lblKpiHoatDongSub.ForeColor = Color.FromArgb(71, 85, 105);
            lblKpiHoatDongSub.Location = new Point(10, 68);

            tlpKpi.Controls.Add(pnlKpiTruyen, 0, 0);
            tlpKpi.Controls.Add(pnlKpiNguoiDung, 1, 0);
            tlpKpi.Controls.Add(pnlKpiLuotDoc, 2, 0);
            tlpKpi.Controls.Add(pnlKpiNoiBat, 3, 0);
            tlpKpi.Controls.Add(pnlKpiDangKy, 4, 0);
            tlpKpi.Controls.Add(pnlKpiHoatDong, 5, 0);

            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabBieuDo);
            tabMain.Controls.Add(tabTruyen);
            tabMain.Controls.Add(tabNguoiDung);
            tabMain.Controls.Add(tabHoatDong);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Location = new Point(0, 236);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(12, 6);
            tabMain.Size = new Size(1240, 534);

            // 
            // tabBieuDo
            // 
            tabBieuDo.BackColor = Color.FromArgb(248, 250, 252);
            tabBieuDo.Controls.Add(tlpCharts);
            tabBieuDo.Name = "tabBieuDo";
            tabBieuDo.Padding = new Padding(12);
            tabBieuDo.Text = "Biểu đồ tổng quan";

            tlpCharts.ColumnCount = 2;
            tlpCharts.Dock = DockStyle.Fill;
            tlpCharts.Name = "tlpCharts";
            tlpCharts.RowCount = 1;
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlChartTopTruyen.BackColor = Color.White;
            pnlChartTopTruyen.BorderStyle = BorderStyle.FixedSingle;
            pnlChartTopTruyen.Dock = DockStyle.Fill;
            pnlChartTopTruyen.Margin = new Padding(0, 0, 8, 0);
            pnlChartTopTruyen.Name = "pnlChartTopTruyen";
            pnlChartTopTruyen.Paint += pnlChartTopTruyen_Paint;
            pnlChartTopTruyen.Resize += pnlChartTopTruyen_Resize;

            pnlChartTheLoai.BackColor = Color.White;
            pnlChartTheLoai.BorderStyle = BorderStyle.FixedSingle;
            pnlChartTheLoai.Dock = DockStyle.Fill;
            pnlChartTheLoai.Margin = new Padding(8, 0, 0, 0);
            pnlChartTheLoai.Name = "pnlChartTheLoai";
            pnlChartTheLoai.Paint += pnlChartTheLoai_Paint;
            pnlChartTheLoai.Resize += pnlChartTheLoai_Resize;

            tlpCharts.Controls.Add(pnlChartTopTruyen, 0, 0);
            tlpCharts.Controls.Add(pnlChartTheLoai, 1, 0);

            // 
            // tabTruyen
            // 
            tabTruyen.BackColor = Color.FromArgb(248, 250, 252);
            tabTruyen.Controls.Add(dgvTruyen);
            tabTruyen.Controls.Add(pnlTruyenFilter);
            tabTruyen.Name = "tabTruyen";
            tabTruyen.Padding = new Padding(12);
            tabTruyen.Text = "Truyện nổi bật & Lượt đọc";

            pnlTruyenFilter.BackColor = Color.FromArgb(241, 245, 249);
            pnlTruyenFilter.Controls.Add(lblTimTruyen);
            pnlTruyenFilter.Controls.Add(txtTimTruyen);
            pnlTruyenFilter.Controls.Add(lblLocDuyet);
            pnlTruyenFilter.Controls.Add(cboTrangThaiDuyet);
            pnlTruyenFilter.Controls.Add(chkChiLenTop);
            pnlTruyenFilter.Dock = DockStyle.Top;
            pnlTruyenFilter.Name = "pnlTruyenFilter";
            pnlTruyenFilter.Size = new Size(1208, 48);

            lblTimTruyen.AutoSize = true;
            lblTimTruyen.Font = new Font("Segoe UI", 9.5F);
            lblTimTruyen.Location = new Point(10, 14);
            lblTimTruyen.Text = "Tìm tên truyện / tác giả:";

            txtTimTruyen.Font = new Font("Segoe UI", 9.5F);
            txtTimTruyen.Location = new Point(165, 10);
            txtTimTruyen.Name = "txtTimTruyen";
            txtTimTruyen.Size = new Size(260, 27);
            txtTimTruyen.TextChanged += txtTimTruyen_TextChanged;

            lblLocDuyet.AutoSize = true;
            lblLocDuyet.Font = new Font("Segoe UI", 9.5F);
            lblLocDuyet.Location = new Point(445, 14);
            lblLocDuyet.Text = "Trạng thái duyệt:";

            cboTrangThaiDuyet.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiDuyet.Font = new Font("Segoe UI", 9.5F);
            cboTrangThaiDuyet.Items.AddRange(new object[] { "Tất cả", "DaDuyet", "ChoDuyet", "YeuCauChinhSua", "TuChoi" });
            cboTrangThaiDuyet.Location = new Point(560, 10);
            cboTrangThaiDuyet.Name = "cboTrangThaiDuyet";
            cboTrangThaiDuyet.Size = new Size(165, 27);
            cboTrangThaiDuyet.SelectedIndexChanged += cboTrangThaiDuyet_SelectedIndexChanged;

            chkChiLenTop.AutoSize = true;
            chkChiLenTop.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkChiLenTop.ForeColor = Color.FromArgb(217, 119, 6);
            chkChiLenTop.Location = new Point(745, 13);
            chkChiLenTop.Name = "chkChiLenTop";
            chkChiLenTop.Text = "Chỉ hiện truyện nổi bật (Lên Top)";
            chkChiLenTop.CheckedChanged += chkChiLenTop_CheckedChanged;

            dgvTruyen.AllowUserToAddRows = false;
            dgvTruyen.AllowUserToDeleteRows = false;
            dgvTruyen.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTruyen.BackgroundColor = Color.White;
            dgvTruyen.BorderStyle = BorderStyle.FixedSingle;
            dgvTruyen.ColumnHeadersHeight = 36;
            dgvTruyen.Dock = DockStyle.Fill;
            dgvTruyen.MultiSelect = false;
            dgvTruyen.Name = "dgvTruyen";
            dgvTruyen.ReadOnly = true;
            dgvTruyen.RowHeadersVisible = false;
            dgvTruyen.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 
            // tabNguoiDung
            // 
            tabNguoiDung.BackColor = Color.FromArgb(248, 250, 252);
            tabNguoiDung.Controls.Add(dgvNguoiDung);
            tabNguoiDung.Controls.Add(pnlNguoiDungFilter);
            tabNguoiDung.Name = "tabNguoiDung";
            tabNguoiDung.Padding = new Padding(12);
            tabNguoiDung.Text = "Người dùng & Lượt đăng ký";

            pnlNguoiDungFilter.BackColor = Color.FromArgb(241, 245, 249);
            pnlNguoiDungFilter.Controls.Add(lblTimND);
            pnlNguoiDungFilter.Controls.Add(txtTimND);
            pnlNguoiDungFilter.Controls.Add(lblLocVaiTro);
            pnlNguoiDungFilter.Controls.Add(cboVaiTro);
            pnlNguoiDungFilter.Controls.Add(lblLocTrangThaiND);
            pnlNguoiDungFilter.Controls.Add(cboTrangThaiND);
            pnlNguoiDungFilter.Dock = DockStyle.Top;
            pnlNguoiDungFilter.Name = "pnlNguoiDungFilter";
            pnlNguoiDungFilter.Size = new Size(1208, 48);

            lblTimND.AutoSize = true;
            lblTimND.Font = new Font("Segoe UI", 9.5F);
            lblTimND.Location = new Point(10, 14);
            lblTimND.Text = "Tìm tên / tài khoản:";

            txtTimND.Font = new Font("Segoe UI", 9.5F);
            txtTimND.Location = new Point(142, 10);
            txtTimND.Name = "txtTimND";
            txtTimND.Size = new Size(250, 27);
            txtTimND.TextChanged += txtTimND_TextChanged;

            lblLocVaiTro.AutoSize = true;
            lblLocVaiTro.Font = new Font("Segoe UI", 9.5F);
            lblLocVaiTro.Location = new Point(412, 14);
            lblLocVaiTro.Text = "Vai trò:";

            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Font = new Font("Segoe UI", 9.5F);
            cboVaiTro.Items.AddRange(new object[] { "Tất cả", "Admin", "TacGia", "DocGia" });
            cboVaiTro.Location = new Point(468, 10);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(140, 27);
            cboVaiTro.SelectedIndexChanged += cboVaiTro_SelectedIndexChanged;

            lblLocTrangThaiND.AutoSize = true;
            lblLocTrangThaiND.Font = new Font("Segoe UI", 9.5F);
            lblLocTrangThaiND.Location = new Point(628, 14);
            lblLocTrangThaiND.Text = "Trạng thái:";

            cboTrangThaiND.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThaiND.Font = new Font("Segoe UI", 9.5F);
            cboTrangThaiND.Items.AddRange(new object[] { "Tất cả", "HoatDong", "BiKhoa" });
            cboTrangThaiND.Location = new Point(705, 10);
            cboTrangThaiND.Name = "cboTrangThaiND";
            cboTrangThaiND.Size = new Size(140, 27);
            cboTrangThaiND.SelectedIndexChanged += cboTrangThaiND_SelectedIndexChanged;

            dgvNguoiDung.AllowUserToAddRows = false;
            dgvNguoiDung.AllowUserToDeleteRows = false;
            dgvNguoiDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNguoiDung.BackgroundColor = Color.White;
            dgvNguoiDung.BorderStyle = BorderStyle.FixedSingle;
            dgvNguoiDung.ColumnHeadersHeight = 36;
            dgvNguoiDung.Dock = DockStyle.Fill;
            dgvNguoiDung.MultiSelect = false;
            dgvNguoiDung.Name = "dgvNguoiDung";
            dgvNguoiDung.ReadOnly = true;
            dgvNguoiDung.RowHeadersVisible = false;
            dgvNguoiDung.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 
            // tabHoatDong
            // 
            tabHoatDong.BackColor = Color.FromArgb(248, 250, 252);
            tabHoatDong.Controls.Add(dgvHoatDong);
            tabHoatDong.Controls.Add(pnlHoatDongFilter);
            tabHoatDong.Name = "tabHoatDong";
            tabHoatDong.Padding = new Padding(12);
            tabHoatDong.Text = "Hoạt động hệ thống";

            pnlHoatDongFilter.BackColor = Color.FromArgb(241, 245, 249);
            pnlHoatDongFilter.Controls.Add(lblLoaiHoatDong);
            pnlHoatDongFilter.Controls.Add(cboLoaiHoatDong);
            pnlHoatDongFilter.Dock = DockStyle.Top;
            pnlHoatDongFilter.Name = "pnlHoatDongFilter";
            pnlHoatDongFilter.Size = new Size(1208, 48);

            lblLoaiHoatDong.AutoSize = true;
            lblLoaiHoatDong.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblLoaiHoatDong.Location = new Point(10, 14);
            lblLoaiHoatDong.Text = "Chọn nhật ký hoạt động:";

            cboLoaiHoatDong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiHoatDong.Font = new Font("Segoe UI", 9.5F);
            cboLoaiHoatDong.Items.AddRange(new object[]
            {
                "Lịch sử đọc gần đây",
                "Lịch sử kiểm duyệt truyện",
                "Báo cáo vi phạm"
            });
            cboLoaiHoatDong.Location = new Point(175, 10);
            cboLoaiHoatDong.Name = "cboLoaiHoatDong";
            cboLoaiHoatDong.Size = new Size(250, 27);
            cboLoaiHoatDong.SelectedIndexChanged += cboLoaiHoatDong_SelectedIndexChanged;

            dgvHoatDong.AllowUserToAddRows = false;
            dgvHoatDong.AllowUserToDeleteRows = false;
            dgvHoatDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoatDong.BackgroundColor = Color.White;
            dgvHoatDong.BorderStyle = BorderStyle.FixedSingle;
            dgvHoatDong.ColumnHeadersHeight = 36;
            dgvHoatDong.Dock = DockStyle.Fill;
            dgvHoatDong.MultiSelect = false;
            dgvHoatDong.Name = "dgvHoatDong";
            dgvHoatDong.ReadOnly = true;
            dgvHoatDong.RowHeadersVisible = false;
            dgvHoatDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // 
            // frmThongKeBaoCao
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 770);
            Controls.Add(tabMain);
            Controls.Add(tlpKpi);
            Controls.Add(pnlFilterBar);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(1080, 700);
            Name = "frmThongKeBaoCao";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê và Báo cáo - Đọc Giả Toàn Trí";
            Load += frmThongKeBaoCao_Load;

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            tlpKpi.ResumeLayout(false);
            pnlKpiTruyen.ResumeLayout(false);
            pnlKpiNguoiDung.ResumeLayout(false);
            pnlKpiLuotDoc.ResumeLayout(false);
            pnlKpiNoiBat.ResumeLayout(false);
            pnlKpiDangKy.ResumeLayout(false);
            pnlKpiHoatDong.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabBieuDo.ResumeLayout(false);
            tlpCharts.ResumeLayout(false);
            tabTruyen.ResumeLayout(false);
            pnlTruyenFilter.ResumeLayout(false);
            pnlTruyenFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTruyen).EndInit();
            tabNguoiDung.ResumeLayout(false);
            pnlNguoiDungFilter.ResumeLayout(false);
            pnlNguoiDungFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).EndInit();
            tabHoatDong.ResumeLayout(false);
            pnlHoatDongFilter.ResumeLayout(false);
            pnlHoatDongFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoatDong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblDbStatus = null!;
        private Button btnKetNoiDB = null!;
        private Button btnXuatCsv = null!;

        private Panel pnlFilterBar = null!;
        private Label lblTuNgay = null!;
        private DateTimePicker dtpTuNgay = null!;
        private Label lblDenNgay = null!;
        private DateTimePicker dtpDenNgay = null!;
        private Button btnLocThongKe = null!;
        private Button btnLamMoi = null!;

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
        private TabPage tabBieuDo = null!;
        private TableLayoutPanel tlpCharts = null!;
        private Panel pnlChartTopTruyen = null!;
        private Panel pnlChartTheLoai = null!;

        private TabPage tabTruyen = null!;
        private Panel pnlTruyenFilter = null!;
        private Label lblTimTruyen = null!;
        private TextBox txtTimTruyen = null!;
        private Label lblLocDuyet = null!;
        private ComboBox cboTrangThaiDuyet = null!;
        private CheckBox chkChiLenTop = null!;
        private DataGridView dgvTruyen = null!;

        private TabPage tabNguoiDung = null!;
        private Panel pnlNguoiDungFilter = null!;
        private Label lblTimND = null!;
        private TextBox txtTimND = null!;
        private Label lblLocVaiTro = null!;
        private ComboBox cboVaiTro = null!;
        private Label lblLocTrangThaiND = null!;
        private ComboBox cboTrangThaiND = null!;
        private DataGridView dgvNguoiDung = null!;

        private TabPage tabHoatDong = null!;
        private Panel pnlHoatDongFilter = null!;
        private Label lblLoaiHoatDong = null!;
        private ComboBox cboLoaiHoatDong = null!;
        private DataGridView dgvHoatDong = null!;
    }
}
