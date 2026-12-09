using System;
using System.Windows.Forms;
using N7_D19_PM3.BLL;
using N7_D19_PM3.DTO;

namespace N7_D19_PM3.GUI
{
    public partial class frmDangNhap : Form
    {
        private readonly DangNhapBLL dangNhapBLL = new DangNhapBLL();

        public NguoiDungDTO? AdminDaDangNhap { get; private set; }

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Shown(object? sender, EventArgs e)
        {
            txtTenDangNhap.Focus();
        }

        private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void txtInput_TextChanged(object? sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(lblThongBaoLoi.Text))
            {
                lblThongBaoLoi.Text = string.Empty;
            }
        }

        private void btnDangNhap_Click(object? sender, EventArgs e)
        {
            lblThongBaoLoi.Text = string.Empty;

            if (!dangNhapBLL.DangNhapAdmin(txtTenDangNhap.Text, txtMatKhau.Text, out NguoiDungDTO? admin, out string thongBao))
            {
                lblThongBaoLoi.Text = thongBao;
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    txtTenDangNhap.Focus();
                }
                else
                {
                    txtMatKhau.Focus();
                    txtMatKhau.SelectAll();
                }
                return;
            }

            if (admin == null)
            {
                lblThongBaoLoi.Text = "Không thể xác thực thông tin tài khoản Admin!";
                return;
            }

            AdminSession.DangNhap(admin);
            AdminDaDangNhap = admin;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}

