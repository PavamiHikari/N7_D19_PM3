using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Form_thống_kê_và_báo_cáo
{
    public partial class Form1 : Form
    {
        private sealed class ChartPoint
        {
            public string Label { get; set; } = string.Empty;
            public long Value { get; set; }
            public bool Highlight { get; set; }
        }

        private List<ChartPoint> topTruyenPoints = new List<ChartPoint>();
        private List<ChartPoint> theLoaiPoints = new List<ChartPoint>();

        public Form1()
        {
            InitializeComponent();
            ThemThanhMauKpi();
            DangKySuKien();
        }

        private void ThemThanhMauKpi()
        {
            var items = new (Panel Pnl, Color Accent)[]
            {
                (pnlKpiTruyen, Color.FromArgb(37, 99, 235)),
                (pnlKpiNguoiDung, Color.FromArgb(22, 163, 74)),
                (pnlKpiLuotDoc, Color.FromArgb(124, 58, 237)),
                (pnlKpiNoiBat, Color.FromArgb(217, 119, 6)),
                (pnlKpiDangKy, Color.FromArgb(8, 145, 178)),
                (pnlKpiHoatDong, Color.FromArgb(220, 53, 69))
            };
            foreach (var (pnl, accent) in items)
            {
                pnl.Controls.Add(new Panel { BackColor = accent, Dock = DockStyle.Top, Height = 4 });
            }
        }

        private void DangKySuKien()
        {
            Load += Form1_Load;
            btnLamMoiHeThong.Click += (s, e) => TaiToanBoDuLieu();
            btnLocThongKe.Click += (s, e) => TaiToanBoDuLieu();
            btnXuatCsv.Click += BtnXuatCsv_Click;

            pnlChartTopTruyen.Paint += PnlChartTopTruyen_Paint;
            pnlChartTopTruyen.Resize += (s, e) => pnlChartTopTruyen.Invalidate();
            pnlChartTheLoai.Paint += PnlChartTheLoai_Paint;
            pnlChartTheLoai.Resize += (s, e) => pnlChartTheLoai.Invalidate();

            btnTimTruyen.Click += (s, e) => TaiBangTruyen();
            cboTrangThaiDuyet.SelectedIndexChanged += (s, e) => TaiBangTruyen();
            chkChiLenTop.CheckedChanged += (s, e) => TaiBangTruyen();

            btnTimND.Click += (s, e) => TaiBangNguoiDung();
            cboVaiTro.SelectedIndexChanged += (s, e) => TaiBangNguoiDung();
            cboTrangThaiND.SelectedIndexChanged += (s, e) => TaiBangNguoiDung();

            cboLoaiHoatDong.SelectedIndexChanged += (s, e) => TaiBangHoatDong();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;

            if (cboTrangThaiDuyet.SelectedIndex < 0) cboTrangThaiDuyet.SelectedIndex = 0;
            if (cboVaiTro.SelectedIndex < 0) cboVaiTro.SelectedIndex = 0;
            if (cboTrangThaiND.SelectedIndex < 0) cboTrangThaiND.SelectedIndex = 0;
            if (cboLoaiHoatDong.SelectedIndex < 0) cboLoaiHoatDong.SelectedIndex = 0;

            TaiToanBoDuLieu();
        }

        private void TaiToanBoDuLieu()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1);
            if (denNgay < tuNgay)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int tongTruyen = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Truyen") ?? 0);
                int daDuyet = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Truyen WHERE TrangThaiDuyet = 'DaDuyet'") ?? 0);
                int choDuyet = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Truyen WHERE TrangThaiDuyet = 'ChoDuyet'") ?? 0);
                lblKpiTruyenVal.Text = tongTruyen.ToString("N0");
                lblKpiTruyenSub.Text = $"Đã duyệt: {daDuyet:N0} | Chờ duyệt: {choDuyet:N0}";

                int tongND = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM NguoiDung") ?? 0);
                int ndHoatDong = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM NguoiDung WHERE TrangThai = 'HoatDong'") ?? 0);
                int tongTacGia = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM TacGia") ?? 0);
                lblKpiNguoiDungVal.Text = tongND.ToString("N0");
                lblKpiNguoiDungSub.Text = $"Hoạt động: {ndHoatDong:N0} | Tác giả: {tongTacGia:N0}";

                long tongLuotDoc = Convert.ToInt64(DatabaseHelper.ExecuteScalar("SELECT ISNULL(SUM(LuotDoc), 0) FROM Truyen") ?? 0);
                int docTrongKy = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM LichSuDoc WHERE ThoiGianDoc BETWEEN @Tu AND @Den",
                    new SqlParameter("@Tu", SqlDbType.DateTime) { Value = tuNgay },
                    new SqlParameter("@Den", SqlDbType.DateTime) { Value = denNgay }) ?? 0);
                lblKpiLuotDocVal.Text = tongLuotDoc.ToString("N0");
                lblKpiLuotDocSub.Text = $"Lượt đọc trong kỳ: {docTrongKy:N0}";

                int lenTop = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Truyen WHERE LenTop = 1") ?? 0);
                int chuongXuatBan = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Chuong WHERE TrangThaiXuatBan = 'DaXuatBan'") ?? 0);
                lblKpiNoiBatVal.Text = lenTop.ToString("N0");
                lblKpiNoiBatSub.Text = $"Chương đã xuất bản: {chuongXuatBan:N0}";

                int dangKyKy = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM NguoiDung WHERE NgayTao BETWEEN @Tu AND @Den",
                    new SqlParameter("@Tu", SqlDbType.DateTime) { Value = tuNgay },
                    new SqlParameter("@Den", SqlDbType.DateTime) { Value = denNgay }) ?? 0);
                int dangKyHomNay = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM NguoiDung WHERE CAST(NgayTao AS DATE) = CAST(GETDATE() AS DATE)") ?? 0);
                lblKpiDangKyVal.Text = dangKyKy.ToString("N0");
                lblKpiDangKySub.Text = $"Đăng ký hôm nay: {dangKyHomNay:N0}";

                int viPhamCho = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM ViPham WHERE TrangThai IN ('ChoXuLy', 'DangXuLy')") ?? 0);
                int binhLuan = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM BinhLuan WHERE TrangThai = 'HienThi'") ?? 0);
                lblKpiHoatDongVal.Text = viPhamCho.ToString("N0");
                lblKpiHoatDongSub.Text = $"Chờ xử lý | Bình luận: {binhLuan:N0}";

                TaiBieuDo();
                TaiBangTruyen();
                TaiBangNguoiDung();
                TaiBangHoatDong();

                lblTrangThaiCSDL.Text = "• Đã kết nối CSDL DGTT_Data";
                lblTrangThaiCSDL.ForeColor = Color.FromArgb(74, 222, 128);
            }
            catch (Exception ex)
            {
                lblTrangThaiCSDL.Text = "• Lỗi kết nối CSDL!";
                lblTrangThaiCSDL.ForeColor = Color.FromArgb(248, 113, 113);
                MessageBox.Show("Không thể kết nối CSDL: " + ex.Message, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiBieuDo()
        {
            DataTable dtTop = DatabaseHelper.ExecuteQuery("SELECT TOP 7 TenTruyen, LuotDoc, LenTop FROM Truyen ORDER BY LuotDoc DESC, MaTruyen ASC");
            topTruyenPoints = dtTop.AsEnumerable().Select(r => new ChartPoint
            {
                Label = r["TenTruyen"]?.ToString() ?? "",
                Value = Convert.ToInt64(r["LuotDoc"]),
                Highlight = Convert.ToBoolean(r["LenTop"])
            }).ToList();

            DataTable dtCat = DatabaseHelper.ExecuteQuery(@"
                SELECT TOP 8 tl.TenTheLoai, COUNT(ttl.MaTruyen) AS SoTruyen
                FROM TheLoai tl
                LEFT JOIN Truyen_TheLoai ttl ON tl.MaTheLoai = ttl.MaTheLoai
                GROUP BY tl.TenTheLoai
                ORDER BY COUNT(ttl.MaTruyen) DESC, tl.TenTheLoai ASC");
            theLoaiPoints = dtCat.AsEnumerable().Select(r => new ChartPoint
            {
                Label = r["TenTheLoai"]?.ToString() ?? "",
                Value = Convert.ToInt64(r["SoTruyen"])
            }).ToList();

            pnlChartTopTruyen.Invalidate();
            pnlChartTheLoai.Invalidate();
        }

        private void TaiBangTruyen()
        {
            string kw = txtTimTruyen.Text.Trim();
            string duyet = cboTrangThaiDuyet.SelectedItem?.ToString() ?? "";
            if (duyet == "Tất cả") duyet = "";

            string sql = @"
                SELECT t.MaTruyen, t.TenTruyen, ISNULL(tg.ButDanh, N'Chưa rõ') AS ButDanh,
                       (SELECT COUNT(1) FROM Chuong c WHERE c.MaTruyen = t.MaTruyen) AS SoChuong,
                       t.LuotDoc, t.TrangThaiPhatHanh, t.TrangThaiDuyet, t.LenTop,
                       CASE WHEN t.LenTop = 1 THEN N'Nổi bật' ELSE N'Thường' END AS LenTopText,
                       t.CapNhatGanNhat
                FROM Truyen t
                LEFT JOIN TacGia tg ON t.MaTacGia = tg.MaTacGia
                WHERE (@Keyword = N'' OR t.TenTruyen LIKE @Search OR ISNULL(tg.ButDanh, N'') LIKE @Search OR CAST(t.MaTruyen AS NVARCHAR(20)) = @Keyword)
                  AND (@Duyet = '' OR t.TrangThaiDuyet = @Duyet)
                  AND (@ChiLenTop = 0 OR t.LenTop = 1)
                ORDER BY t.LenTop DESC, t.LuotDoc DESC, t.MaTruyen DESC";

            dgvTruyen.DataSource = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 255) { Value = kw },
                new SqlParameter("@Search", SqlDbType.NVarChar, 257) { Value = "%" + kw + "%" },
                new SqlParameter("@Duyet", SqlDbType.VarChar, 20) { Value = duyet },
                new SqlParameter("@ChiLenTop", SqlDbType.Bit) { Value = chkChiLenTop.Checked });

            SetCol(dgvTruyen, "MaTruyen", "Mã", 45);
            SetCol(dgvTruyen, "TenTruyen", "Tên truyện", 180);
            SetCol(dgvTruyen, "ButDanh", "Tác giả", 120);
            SetCol(dgvTruyen, "SoChuong", "Số chương", 75);
            SetCol(dgvTruyen, "LuotDoc", "Lượt đọc", 85);
            SetCol(dgvTruyen, "TrangThaiPhatHanh", "Phát hành", 95);
            SetCol(dgvTruyen, "TrangThaiDuyet", "Kiểm duyệt", 95);
            SetCol(dgvTruyen, "LenTop", "LenTop", 40, false);
            SetCol(dgvTruyen, "LenTopText", "Nổi bật", 75);
            SetCol(dgvTruyen, "CapNhatGanNhat", "Cập nhật gần nhất", 120);
        }

        private void TaiBangNguoiDung()
        {
            string kw = txtTimND.Text.Trim();
            string vaiTro = cboVaiTro.SelectedItem?.ToString() ?? "";
            if (vaiTro == "Tất cả") vaiTro = "";
            string tt = cboTrangThaiND.SelectedItem?.ToString() ?? "";
            if (tt == "Tất cả") tt = "";

            string sql = @"
                SELECT nd.MaNguoiDung, nd.TenDangNhap, nd.TenNguoiDung,
                       ISNULL(vt.TenVaiTro, N'DocGia') AS TenVaiTro,
                       nd.TrangThai, nd.NgayTao, nd.LanDangNhapCuoi
                FROM NguoiDung nd
                LEFT JOIN VaiTro vt ON nd.MaVaiTro = vt.MaVaiTro
                WHERE (@Keyword = N'' OR nd.TenNguoiDung LIKE @Search OR nd.TenDangNhap LIKE @Search OR CAST(nd.MaNguoiDung AS NVARCHAR(20)) = @Keyword)
                  AND (@VaiTro = N'' OR ISNULL(vt.TenVaiTro, N'') = @VaiTro)
                  AND (@TT = '' OR nd.TrangThai = @TT)
                ORDER BY nd.NgayTao DESC, nd.MaNguoiDung DESC";

            dgvNguoiDung.DataSource = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Keyword", SqlDbType.NVarChar, 100) { Value = kw },
                new SqlParameter("@Search", SqlDbType.NVarChar, 102) { Value = "%" + kw + "%" },
                new SqlParameter("@VaiTro", SqlDbType.NVarChar, 50) { Value = vaiTro },
                new SqlParameter("@TT", SqlDbType.VarChar, 20) { Value = tt });

            SetCol(dgvNguoiDung, "MaNguoiDung", "Mã ND", 55);
            SetCol(dgvNguoiDung, "TenDangNhap", "Tên đăng nhập", 120);
            SetCol(dgvNguoiDung, "TenNguoiDung", "Họ tên", 150);
            SetCol(dgvNguoiDung, "TenVaiTro", "Vai trò", 85);
            SetCol(dgvNguoiDung, "TrangThai", "Trạng thái", 95);
            SetCol(dgvNguoiDung, "NgayTao", "Ngày đăng ký", 120);
            SetCol(dgvNguoiDung, "LanDangNhapCuoi", "Đăng nhập cuối", 120);
        }

        private void TaiBangHoatDong()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1);

            int idx = cboLoaiHoatDong.SelectedIndex;
            if (idx == 0)
            {
                dgvHoatDong.DataSource = DatabaseHelper.ExecuteQuery(@"
                    SELECT TOP 200 ls.MaLichSu, ISNULL(nd.TenNguoiDung, N'Khách') AS NguoiDoc,
                           t.TenTruyen, c.SoChuong, c.TieuDe AS TieuDeChuong, ls.ThoiGianDoc
                    FROM LichSuDoc ls
                    LEFT JOIN NguoiDung nd ON ls.MaNguoiDung = nd.MaNguoiDung
                    INNER JOIN Truyen t ON ls.MaTruyen = t.MaTruyen
                    INNER JOIN Chuong c ON ls.MaChuong = c.MaChuong
                    WHERE ls.ThoiGianDoc BETWEEN @Tu AND @Den
                    ORDER BY ls.ThoiGianDoc DESC",
                    new SqlParameter("@Tu", SqlDbType.DateTime) { Value = tuNgay },
                    new SqlParameter("@Den", SqlDbType.DateTime) { Value = denNgay });

                SetCol(dgvHoatDong, "MaLichSu", "Mã LS", 55);
                SetCol(dgvHoatDong, "NguoiDoc", "Người đọc", 130);
                SetCol(dgvHoatDong, "TenTruyen", "Tên truyện", 180);
                SetCol(dgvHoatDong, "SoChuong", "Số chương", 75);
                SetCol(dgvHoatDong, "TieuDeChuong", "Tiêu đề chương", 180);
                SetCol(dgvHoatDong, "ThoiGianDoc", "Thời gian đọc", 125);
            }
            else if (idx == 1)
            {
                dgvHoatDong.DataSource = DatabaseHelper.ExecuteQuery(@"
                    SELECT TOP 200 kd.MaKiemDuyet, t.TenTruyen, nd.TenNguoiDung AS AdminDuyet,
                           kd.KetQua, kd.LiDo, kd.NgayDuyet
                    FROM KiemDuyetTruyen kd
                    INNER JOIN Truyen t ON kd.MaTruyen = t.MaTruyen
                    INNER JOIN NguoiDung nd ON kd.MaAdmin = nd.MaNguoiDung
                    ORDER BY kd.NgayDuyet DESC");

                SetCol(dgvHoatDong, "MaKiemDuyet", "Mã KD", 55);
                SetCol(dgvHoatDong, "TenTruyen", "Tên truyện", 170);
                SetCol(dgvHoatDong, "AdminDuyet", "Admin duyệt", 125);
                SetCol(dgvHoatDong, "KetQua", "Kết quả", 95);
                SetCol(dgvHoatDong, "LiDo", "Lý do / Ghi chú", 190);
                SetCol(dgvHoatDong, "NgayDuyet", "Ngày duyệt", 125);
            }
            else
            {
                dgvHoatDong.DataSource = DatabaseHelper.ExecuteQuery(@"
                    SELECT TOP 200 vp.MaBaoCao, nd.TenNguoiDung AS NguoiBaoCao, vp.LoaiDoiTuong,
                           vp.LiDo, vp.TrangThai, ad.TenNguoiDung AS AdminXuLy, vp.NgayBaoCao, vp.NgayXuLy
                    FROM ViPham vp
                    INNER JOIN NguoiDung nd ON vp.MaNguoiBaoCao = nd.MaNguoiDung
                    LEFT JOIN NguoiDung ad ON vp.MaAdminXuLy = ad.MaNguoiDung
                    ORDER BY vp.NgayBaoCao DESC");

                SetCol(dgvHoatDong, "MaBaoCao", "Mã BC", 55);
                SetCol(dgvHoatDong, "NguoiBaoCao", "Người báo cáo", 125);
                SetCol(dgvHoatDong, "LoaiDoiTuong", "Đối tượng", 90);
                SetCol(dgvHoatDong, "LiDo", "Lý do vi phạm", 180);
                SetCol(dgvHoatDong, "TrangThai", "Trạng thái", 90);
                SetCol(dgvHoatDong, "AdminXuLy", "Admin xử lý", 115);
                SetCol(dgvHoatDong, "NgayBaoCao", "Ngày báo cáo", 115);
                SetCol(dgvHoatDong, "NgayXuLy", "Ngày xử lý", 115);
            }
        }

        private static void SetCol(DataGridView dgv, string colName, string headerText, int fillWeight, bool visible = true)
        {
            if (dgv.Columns[colName] is { } col)
            {
                col.HeaderText = headerText;
                col.FillWeight = fillWeight;
                col.Visible = visible;
            }
        }

        private void PnlChartTopTruyen_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = pnlChartTopTruyen.ClientRectangle;

            using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 8.5f);
            using var labelFont = new Font("Segoe UI", 9f);
            using var valFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            g.DrawString("Top truyện có lượt đọc cao nhất", titleFont, Brushes.MidnightBlue, 16, 14);
            g.DrawString("Màu cam: Truyện đang gắn nổi bật (LenTop = 1)", subFont, Brushes.DimGray, 16, 36);

            if (topTruyenPoints.Count == 0)
            {
                g.DrawString("Chưa có dữ liệu truyện.", labelFont, Brushes.Gray, 20, 75);
                return;
            }

            long maxVal = Math.Max(1, topTruyenPoints.Max(p => p.Value));
            int topY = 68;
            int leftLabelW = 205;
            int rightPad = 85;
            int barMaxW = Math.Max(60, rect.Width - leftLabelW - rightPad - 20);
            int rowH = Math.Min(48, Math.Max(30, (rect.Height - topY - 20) / topTruyenPoints.Count));

            for (int i = 0; i < topTruyenPoints.Count; i++)
            {
                ChartPoint p = topTruyenPoints[i];
                int y = topY + i * rowH;

                string shortName = p.Label.Length > 25 ? p.Label[..23] + ".." : p.Label;
                g.DrawString(shortName, labelFont, Brushes.Black, new RectangleF(14, y + 4, leftLabelW - 10, 22));

                int barW = (int)Math.Max(6, (double)p.Value / maxVal * barMaxW);
                var barRect = new Rectangle(leftLabelW, y + 4, barW, Math.Max(16, rowH - 14));
                Color barColor = p.Highlight ? Color.FromArgb(245, 158, 11) : Color.FromArgb(37, 99, 235);
                using var brush = new SolidBrush(barColor);
                g.FillRectangle(brush, barRect);

                g.DrawString(p.Value.ToString("N0"), valFont, Brushes.DarkSlateGray, barRect.Right + 6, y + 5);
            }
        }

        private void PnlChartTheLoai_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = pnlChartTheLoai.ClientRectangle;

            using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 8.5f);
            using var labelFont = new Font("Segoe UI", 8.5f);
            using var valFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            g.DrawString("Phân bố số lượng truyện theo Thể loại", titleFont, Brushes.MidnightBlue, 16, 14);
            g.DrawString("Thống kê từ bảng TheLoai & Truyen_TheLoai", subFont, Brushes.DimGray, 16, 36);

            if (theLoaiPoints.Count == 0)
            {
                g.DrawString("Chưa có dữ liệu thể loại.", labelFont, Brushes.Gray, 20, 75);
                return;
            }

            long maxVal = Math.Max(1, theLoaiPoints.Max(p => p.Value));
            int chartTop = 72;
            int chartBottom = rect.Height - 54;
            int chartHeight = Math.Max(60, chartBottom - chartTop);
            int leftMargin = 24;
            int usableW = Math.Max(120, rect.Width - leftMargin * 2);
            int slotW = usableW / theLoaiPoints.Count;
            int barW = Math.Min(46, Math.Max(18, slotW - 16));

            using var axisPen = new Pen(Color.LightGray, 1);
            g.DrawLine(axisPen, leftMargin, chartBottom, rect.Width - leftMargin, chartBottom);

            Color[] palette =
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(139, 92, 246),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(6, 182, 212),
                Color.FromArgb(236, 72, 153)
            };

            for (int i = 0; i < theLoaiPoints.Count; i++)
            {
                ChartPoint p = theLoaiPoints[i];
                int x = leftMargin + i * slotW + (slotW - barW) / 2;
                int h = (int)Math.Max(4, (double)p.Value / maxVal * chartHeight);
                int y = chartBottom - h;

                using var brush = new SolidBrush(palette[i % palette.Length]);
                g.FillRectangle(brush, x, y, barW, h);

                string valStr = p.Value.ToString("N0");
                SizeF valSize = g.MeasureString(valStr, valFont);
                g.DrawString(valStr, valFont, Brushes.Black, x + (barW - valSize.Width) / 2, y - 18);

                string lbl = p.Label.Length > 11 ? p.Label[..10] + ".." : p.Label;
                var lblRect = new RectangleF(leftMargin + i * slotW, chartBottom + 6, slotW, 38);
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(lbl, labelFont, Brushes.DarkSlateGray, lblRect, sf);
            }
        }

        private void BtnXuatCsv_Click(object? sender, EventArgs e)
        {
            DataGridView target = tabMain.SelectedTab == tpNguoiDung
                ? dgvNguoiDung
                : tabMain.SelectedTab == tpHoatDong
                    ? dgvHoatDong
                    : dgvTruyen;

            if (target.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Title = "Xuất báo cáo CSV",
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"BaoCao_DGTT_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                var visibleCols = target.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToList();
                sb.AppendLine(string.Join(",", visibleCols.Select(c => EscapeCsv(c.HeaderText))));

                foreach (DataGridViewRow row in target.Rows)
                {
                    if (row.IsNewRow) continue;
                    var cells = visibleCols.Select(c => EscapeCsv(row.Cells[c.Index].Value?.ToString() ?? ""));
                    sb.AppendLine(string.Join(",", cells));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show($"Xuất báo cáo thành công:\n{sfd.FileName}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất CSV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string EscapeCsv(string value)
        {
            if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }
            return value;
        }
    }
}
