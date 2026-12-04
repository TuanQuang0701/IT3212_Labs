using System.Windows.Forms;
using BepNhanh.BUS;
using BepNhanh.DTO;

namespace BepNhanh.GUI
{
    public sealed partial class DangNhapForm : UngDungForm
    {
        public TaiKhoan User { get; private set; }

        public DangNhapForm()
        {
            InitializeComponent();
        }

        private void DangNhap_Click(object sender, System.EventArgs e)
        {
            Ui.Run(() =>
            {
                User = new TaiKhoanBUS().Login(txtUsername.Text, txtPassword.Text);
                DialogResult = DialogResult.OK;
            });
        }

        private void DangKy_Click(object sender, System.EventArgs e)
        {
            Ui.Run(() =>
            {
                using (var form = new InputForm("Đăng ký khách hàng"))
                {
                    var username = form.Field("Tên đăng nhập");
                    var name = form.Field("Họ tên");
                    var password = form.Field("Mật khẩu", true);
                    form.Save(() => new TaiKhoanBUS().Register(username.Text, name.Text, password.Text));
                    if (form.ShowDialog(this) == DialogResult.OK)
                    {
                        txtUsername.Text = username.Text;
                        txtPassword.Focus();
                    }
                }
            });
        }
        private void DangKyNhaHang_Click(object sender, System.EventArgs e)
        {
            using (var form = new DangKyNhaHangForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = form.Username;
                    txtPassword.Focus();
                }
            }
        }
    }
}
