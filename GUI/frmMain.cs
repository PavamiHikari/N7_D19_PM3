using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using N7_D19_PM3.BLL;

namespace N7_D19_PM3.GUI
{
    public partial class frmMain : Form
    {
        private readonly DangNhapBLL dangNhapBLL = new DangNhapBLL();
        private readonly List<Form> cacFormConDangMo = new List<Form>();

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object? sender, EventArgs e)
        {
            KiemTraKetNoiCSDL();
            CapNhatTrangThaiDangNhap();
        }

        private void frmMain_FormClosed(object? sender, FormClosedEventArgs e)
        {
            DongTatCaFormCon();
            AdminSession.DangXuat();
        }

        private void KiemTraKetNoiCSDL()
        {
            if (dangNhapBLL.KiemTraKetNoi(out string thongBao))
            {
                lblTrangThaiCSDL.Text = "• " + thongBao;
                lblTrangThaiCSDL.ForeColor = Color.FromArgb(22, 163, 74);
            }
            else
            {
                lblTrangThaiCSDL.Text = "• Lỗi kết nối CSDL!";
                lblTrangThaiCSDL.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        private void CapNhatTrangThaiDangNhap()
        {
            bool daDangNhap = AdminSession.DaDangNhap;

            btnDangNhap.Enabled = !daDangNhap;
            btnDangXuat.Enabled = daDangNhap;

            if (daDangNhap)
            {
                pnlTrangThaiAuth.BackColor = Color.FromArgb(240, 253, 244);
                lblTrangThaiDangNhap.Text = $"Đã đăng nhập Admin: {AdminSession.TenHienThi} — Toàn bộ 11 phân hệ đã mở khóa";
                lblTrangThaiDangNhap.ForeColor = Color.FromArgb(21, 128, 61);
            }
            else
            {
                pnlTrangThaiAuth.BackColor = Color.FromArgb(254, 242, 242);
                lblTrangThaiDangNhap.Text = "Trạng thái: Chưa đăng nhập Admin — Toàn bộ 11 chức năng đang bị khóa";
                lblTrangThaiDangNhap.ForeColor = Color.FromArgb(185, 28, 28);
            }

            CapNhatNhomNut(new[] { btnQuanLyTruyen, btnQuanLyChuong, btnQuanLyTheLoai, btnKiemDuyetTruyen },
                daDangNhap, Color.FromArgb(37, 99, 235));
            CapNhatNhomNut(new[] { btnQuanLyDocGia, btnQuanLyTacGia, btnXuLyBinhLuanViPham, btnQuanLyBaoCaoViPham },
                daDangNhap, Color.FromArgb(15, 118, 110));
            CapNhatNhomNut(new[] { btnBannerThongBao, btnQuanLyCauHinh, btnThongKeBaoCao },
                daDangNhap, Color.FromArgb(67, 56, 202));
        }

        private static void CapNhatNhomNut(Button[] buttons, bool moKhoa, Color mauKichHoat)
        {
            Color mauKhoa = Color.FromArgb(203, 213, 225);
            foreach (Button btn in buttons)
            {
                btn.Enabled = moKhoa;
                btn.BackColor = moKhoa ? mauKichHoat : mauKhoa;
            }
        }

        private void DongTatCaFormCon()
        {
            foreach (Form form in cacFormConDangMo.ToArray())
            {
                if (!form.IsDisposed)
                {
                    form.Close();
                }
            }
            cacFormConDangMo.Clear();
        }

        private void MoFormCon<T>(Func<T> taoForm) where T : Form
        {
            if (!AdminSession.DaDangNhap)
            {
                MessageBox.Show("Bạn phải đăng nhập bằng tài khoản Admin trước khi mở các form chức năng!",
                    "Chưa đăng nhập Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapNhatTrangThaiDangNhap();
                return;
            }

            foreach (Form daMo in cacFormConDangMo)
            {
                if (!daMo.IsDisposed && daMo is T)
                {
                    if (daMo.WindowState == FormWindowState.Minimized)
                    {
                        daMo.WindowState = FormWindowState.Normal;
                    }
                    daMo.Activate();
                    return;
                }
            }

            try
            {
                T form = taoForm();
                form.FormClosed += (_, _) => cacFormConDangMo.Remove(form);
                cacFormConDangMo.Add(form);
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở form chức năng: " + ex.Message,
                    "Lỗi mở Form", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            using (frmDangNhap frm = new frmDangNhap())
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    CapNhatTrangThaiDangNhap();
                }
            }
        }

        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            DongTatCaFormCon();
            AdminSession.DangXuat();
            CapNhatTrangThaiDangNhap();
        }

        private void btnQuanLyTruyen_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmQuanLyTruyen());
        }

        private void btnQuanLyChuong_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmQuanLyChuong());
        }

        private void btnQuanLyTheLoai_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmQuanLyTheLoai());
        }

        private void btnKiemDuyetTruyen_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmKiemDuyetTruyen(AdminSession.CurrentAdminId));
        }

        private void btnQuanLyDocGia_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmDocGia());
        }

        private void btnQuanLyTacGia_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmTacGia());
        }

        private void btnXuLyBinhLuanViPham_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmXuLyBinhLuanViPham(AdminSession.CurrentAdminId));
        }

        private void btnQuanLyBaoCaoViPham_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmQuanLyBaoCaoViPham(AdminSession.CurrentAdminId));
        }

        private void btnBannerThongBao_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmQuanLyBannerThongBao(AdminSession.CurrentAdminId));
        }

        private void btnQuanLyCauHinh_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmQuanLyCauHinh(AdminSession.CurrentAdminId));
        }

        private void btnThongKeBaoCao_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmThongKeBaoCao());
        }
    }
}

