using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmThongKeBaoCao : Form
    {
        private sealed class ChartPoint
        {
            public string Label { get; set; } = string.Empty;
            public long Value { get; set; }
            public bool Highlight { get; set; }
        }

        private readonly ThongKeBLL thongKeBLL = new ThongKeBLL();
        private DataTable _truyenTable = new();
        private DataTable _nguoiDungTable = new();
        private DataTable _lichSuDocTable = new();
        private DataTable _kiemDuyetTable = new();
        private DataTable _viPhamTable = new();

        private List<ChartPoint> _topTruyenPoints = new();
        private List<ChartPoint> _theLoaiPoints = new();

        public frmThongKeBaoCao()
        {
            InitializeComponent();
            btnKetNoiDB.Visible = false;
            AddKpiAccentBars();
            StyleGrid(dgvTruyen);
            StyleGrid(dgvNguoiDung);
            StyleGrid(dgvHoatDong);
        }

        private void AddKpiAccentBars()
        {
            var items = new (Panel Pnl, Color Accent)[]
            {
                (pnlKpiTruyen, Color.FromArgb(37, 99, 235)),
                (pnlKpiNguoiDung, Color.FromArgb(22, 163, 74)),
                (pnlKpiLuotDoc, Color.FromArgb(124, 58, 237)),
                (pnlKpiNoiBat, Color.FromArgb(217, 119, 6)),
                (pnlKpiDangKy, Color.FromArgb(8, 145, 178)),
                (pnlKpiHoatDong, Color.FromArgb(220, 38, 38))
            };
            foreach (var (pnl, accent) in items)
            {
                pnl.Controls.Add(new Panel { BackColor = accent, Dock = DockStyle.Top, Height = 4 });
            }
        }

        private void frmThongKeBaoCao_Load(object? sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;

            cboTrangThaiDuyet.SelectedIndex = 0;
            cboVaiTro.SelectedIndex = 0;
            cboTrangThaiND.SelectedIndex = 0;
            cboLoaiHoatDong.SelectedIndex = 0;

            LoadAllData();
        }

        private static void StyleGrid(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.RowTemplate.Height = 30;
        }

        private void LoadAllData()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1);
            if (denNgay < tuNgay)
            {
                MessageBox.Show("Ngày kết thúc phải lớn hơn hoặc bằng ngày bắt đầu!", "Khoảng thời gian không hợp lệ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (thongKeBLL.KiemTraKetNoi(out string thongBao))
            {
                lblDbStatus.Text = "● " + thongBao;
                lblDbStatus.ForeColor = Color.FromArgb(74, 222, 128);
                LoadFromDatabase(tuNgay, denNgay);
            }
            else
            {
                lblDbStatus.Text = "● Lỗi kết nối CSDL!";
                lblDbStatus.ForeColor = Color.FromArgb(248, 113, 113);
                MessageBox.Show(thongBao, "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ApplyTruyenFilter();
            ApplyNguoiDungFilter();
            LoadHoatDongGrid();
            pnlChartTopTruyen.Invalidate();
            pnlChartTheLoai.Invalidate();
        }

        private void LoadFromDatabase(DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                ThongKeTongQuanDTO kpi = thongKeBLL.LayThongKeTongQuan(tuNgay, denNgay);
                lblKpiTruyenVal.Text = kpi.TongTruyen.ToString("N0");
                lblKpiTruyenSub.Text = $"Đã duyệt: {kpi.TruyenDaDuyet:N0} | Chờ duyệt: {kpi.TruyenChoDuyet:N0}";

                lblKpiNguoiDungVal.Text = kpi.TongNguoiDung.ToString("N0");
                lblKpiNguoiDungSub.Text = $"Hoạt động: {kpi.NguoiDungHoatDong:N0} | Tác giả: {kpi.TongTacGia:N0}";

                lblKpiLuotDocVal.Text = kpi.TongLuotDoc.ToString("N0");
                lblKpiLuotDocSub.Text = $"Lượt đọc trong kỳ: {kpi.LuotDocTrongKy:N0}";

                lblKpiNoiBatVal.Text = kpi.TruyenLenTop.ToString("N0");
                lblKpiNoiBatSub.Text = $"Chương đã xuất bản: {kpi.ChuongDaXuatBan:N0}";

                lblKpiDangKyVal.Text = kpi.DangKyTrongKy.ToString("N0");
                lblKpiDangKySub.Text = $"Đăng ký hôm nay: {kpi.DangKyHomNay:N0}";

                lblKpiHoatDongVal.Text = kpi.ViPhamChoXuLy.ToString("N0");
                lblKpiHoatDongSub.Text = $"Chờ xử lý | Bình luận: {kpi.TongBinhLuan:N0}";

                _truyenTable = thongKeBLL.LayDanhSachTruyen();
                _nguoiDungTable = thongKeBLL.LayDanhSachNguoiDung();
                _lichSuDocTable = thongKeBLL.LayLichSuDoc(tuNgay, denNgay);
                _kiemDuyetTable = thongKeBLL.LayLichSuKiemDuyet();
                _viPhamTable = thongKeBLL.LayBaoCaoViPham();

                DataTable dtTop = thongKeBLL.LayTopTruyenLuotDoc();
                _topTruyenPoints = dtTop.AsEnumerable().Select(r => new ChartPoint
                {
                    Label = r["TenTruyen"]?.ToString() ?? "",
                    Value = Convert.ToInt64(r["LuotDoc"]),
                    Highlight = Convert.ToBoolean(r["LenTop"])
                }).ToList();

                DataTable dtCat = thongKeBLL.LayThongKeTheoTheLoai();
                _theLoaiPoints = dtCat.AsEnumerable().Select(r => new ChartPoint
                {
                    Label = r["TenTheLoai"]?.ToString() ?? "",
                    Value = Convert.ToInt64(r["SoTruyen"])
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi truy vấn thống kê:\n{ex.Message}", "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyTruyenFilter()
        {
            if (_truyenTable.Columns.Count == 0) return;
            var dv = _truyenTable.DefaultView;
            var filters = new List<string>();

            string kw = txtTimTruyen.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(kw))
                filters.Add($"(TenTruyen LIKE '%{kw}%' OR ButDanh LIKE '%{kw}%')");

            string duyet = cboTrangThaiDuyet.SelectedItem?.ToString() ?? "Tất cả";
            if (duyet != "Tất cả")
                filters.Add($"TrangThaiDuyet = '{duyet}'");

            if (chkChiLenTop.Checked)
                filters.Add("LenTop = true");

            dv.RowFilter = string.Join(" AND ", filters);
            dgvTruyen.DataSource = dv;

            if (dgvTruyen.Columns["LenTop"] is { } colLenTop) colLenTop.Visible = false;
            SetHeader(dgvTruyen, "MaTruyen", "Mã");
            SetHeader(dgvTruyen, "TenTruyen", "Tên truyện");
            SetHeader(dgvTruyen, "ButDanh", "Tác giả");
            SetHeader(dgvTruyen, "SoChuong", "Số chương");
            SetHeader(dgvTruyen, "LuotDoc", "Lượt đọc");
            SetHeader(dgvTruyen, "TrangThaiPhatHanh", "Phát hành");
            SetHeader(dgvTruyen, "TrangThaiDuyet", "Kiểm duyệt");
            SetHeader(dgvTruyen, "LenTopText", "Nổi bật");
            SetHeader(dgvTruyen, "CapNhatGanNhat", "Cập nhật gần nhất");
        }

        private void ApplyNguoiDungFilter()
        {
            if (_nguoiDungTable.Columns.Count == 0) return;
            var dv = _nguoiDungTable.DefaultView;
            var filters = new List<string>();

            string kw = txtTimND.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(kw))
                filters.Add($"(TenNguoiDung LIKE '%{kw}%' OR TenDangNhap LIKE '%{kw}%')");

            string vaiTro = cboVaiTro.SelectedItem?.ToString() ?? "Tất cả";
            if (vaiTro != "Tất cả")
                filters.Add($"TenVaiTro = '{vaiTro}'");

            string tt = cboTrangThaiND.SelectedItem?.ToString() ?? "Tất cả";
            if (tt != "Tất cả")
                filters.Add($"TrangThai = '{tt}'");

            dv.RowFilter = string.Join(" AND ", filters);
            dgvNguoiDung.DataSource = dv;

            SetHeader(dgvNguoiDung, "MaNguoiDung", "Mã ND");
            SetHeader(dgvNguoiDung, "TenDangNhap", "Tên đăng nhập");
            SetHeader(dgvNguoiDung, "TenNguoiDung", "Họ tên");
            SetHeader(dgvNguoiDung, "TenVaiTro", "Vai trò");
            SetHeader(dgvNguoiDung, "TrangThai", "Trạng thái");
            SetHeader(dgvNguoiDung, "NgayTao", "Ngày đăng ký");
            SetHeader(dgvNguoiDung, "LanDangNhapCuoi", "Đăng nhập cuối");
        }

        private void LoadHoatDongGrid()
        {
            int idx = cboLoaiHoatDong.SelectedIndex;
            if (idx == 0) dgvHoatDong.DataSource = _lichSuDocTable;
            else if (idx == 1) dgvHoatDong.DataSource = _kiemDuyetTable;
            else dgvHoatDong.DataSource = _viPhamTable;
        }

        private static void SetHeader(DataGridView dgv, string colName, string header)
        {
            if (dgv.Columns[colName] is { } col)
                col.HeaderText = header;
        }

        private void pnlChartTopTruyen_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = pnlChartTopTruyen.ClientRectangle;

            using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 8.5f);
            using var labelFont = new Font("Segoe UI", 9f);
            using var valFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            g.DrawString("Top truyện có lượt đọc cao nhất", titleFont, Brushes.MidnightBlue, 16, 14);
            g.DrawString("Màu cam: Truyện đang gắn nổi bật (LenTop = 1)", subFont, Brushes.DimGray, 16, 36);

            if (_topTruyenPoints.Count == 0)
            {
                g.DrawString("Chưa có dữ liệu truyện.", labelFont, Brushes.Gray, 20, 75);
                return;
            }

            long maxVal = Math.Max(1, _topTruyenPoints.Max(p => p.Value));
            int topY = 68;
            int leftLabelW = 185;
            int rightPad = 75;
            int barMaxW = Math.Max(60, rect.Width - leftLabelW - rightPad - 20);
            int rowH = Math.Min(48, Math.Max(30, (rect.Height - topY - 20) / _topTruyenPoints.Count));

            for (int i = 0; i < _topTruyenPoints.Count; i++)
            {
                var p = _topTruyenPoints[i];
                int y = topY + i * rowH;

                string shortName = p.Label.Length > 24 ? p.Label[..22] + ".." : p.Label;
                g.DrawString(shortName, labelFont, Brushes.Black, new RectangleF(14, y + 4, leftLabelW - 10, 22));

                int barW = (int)Math.Max(6, (double)p.Value / maxVal * barMaxW);
                var barRect = new Rectangle(leftLabelW, y + 4, barW, Math.Max(16, rowH - 14));
                Color barColor = p.Highlight ? Color.FromArgb(245, 158, 11) : Color.FromArgb(37, 99, 235);
                using var brush = new SolidBrush(barColor);
                g.FillRectangle(brush, barRect);

                g.DrawString(p.Value.ToString("N0"), valFont, Brushes.DarkSlateGray, barRect.Right + 6, y + 5);
            }
        }

        private void pnlChartTheLoai_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = pnlChartTheLoai.ClientRectangle;

            using var titleFont = new Font("Segoe UI", 11f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 8.5f);
            using var labelFont = new Font("Segoe UI", 8.5f);
            using var valFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);

            g.DrawString("Phân bố số lượng truyện theo Thể loại", titleFont, Brushes.MidnightBlue, 16, 14);
            g.DrawString("Thống kê từ bảng TheLoai & Truyen_TheLoai", subFont, Brushes.DimGray, 16, 36);

            if (_theLoaiPoints.Count == 0)
            {
                g.DrawString("Chưa có dữ liệu thể loại.", labelFont, Brushes.Gray, 20, 75);
                return;
            }

            long maxVal = Math.Max(1, _theLoaiPoints.Max(p => p.Value));
            int chartTop = 72;
            int chartBottom = rect.Height - 54;
            int chartHeight = Math.Max(60, chartBottom - chartTop);
            int leftMargin = 24;
            int usableW = Math.Max(120, rect.Width - leftMargin * 2);
            int slotW = usableW / _theLoaiPoints.Count;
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

            for (int i = 0; i < _theLoaiPoints.Count; i++)
            {
                var p = _theLoaiPoints[i];
                int x = leftMargin + i * slotW + (slotW - barW) / 2;
                int h = (int)Math.Max(4, (double)p.Value / maxVal * chartHeight);
                int y = chartBottom - h;

                using var brush = new SolidBrush(palette[i % palette.Length]);
                g.FillRectangle(brush, x, y, barW, h);

                string valStr = p.Value.ToString("N0");
                var valSize = g.MeasureString(valStr, valFont);
                g.DrawString(valStr, valFont, Brushes.Black, x + (barW - valSize.Width) / 2, y - 18);

                string lbl = p.Label.Length > 11 ? p.Label[..10] + ".." : p.Label;
                var lblRect = new RectangleF(leftMargin + i * slotW, chartBottom + 6, slotW, 38);
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString(lbl, labelFont, Brushes.DarkSlateGray, lblRect, sf);
            }
        }

        private void btnXuatCsv_Click(object? sender, EventArgs e)
        {
            DataGridView target = tabMain.SelectedTab == tabNguoiDung
                ? dgvNguoiDung
                : tabMain.SelectedTab == tabHoatDong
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
                MessageBox.Show($"Xuất báo cáo thành công:\n{sfd.FileName}", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xuất CSV:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnKetNoiDB_Click(object? sender, EventArgs e) => LoadAllData();

        private void btnLocThongKe_Click(object? sender, EventArgs e) => LoadAllData();

        private void btnLamMoi_Click(object? sender, EventArgs e) => LoadAllData();

        private void pnlChartTopTruyen_Resize(object? sender, EventArgs e) => pnlChartTopTruyen.Invalidate();

        private void pnlChartTheLoai_Resize(object? sender, EventArgs e) => pnlChartTheLoai.Invalidate();

        private void txtTimTruyen_TextChanged(object? sender, EventArgs e) => ApplyTruyenFilter();

        private void cboTrangThaiDuyet_SelectedIndexChanged(object? sender, EventArgs e) => ApplyTruyenFilter();

        private void chkChiLenTop_CheckedChanged(object? sender, EventArgs e) => ApplyTruyenFilter();

        private void txtTimND_TextChanged(object? sender, EventArgs e) => ApplyNguoiDungFilter();

        private void cboVaiTro_SelectedIndexChanged(object? sender, EventArgs e) => ApplyNguoiDungFilter();

        private void cboTrangThaiND_SelectedIndexChanged(object? sender, EventArgs e) => ApplyNguoiDungFilter();

        private void cboLoaiHoatDong_SelectedIndexChanged(object? sender, EventArgs e) => LoadHoatDongGrid();
    }
}
