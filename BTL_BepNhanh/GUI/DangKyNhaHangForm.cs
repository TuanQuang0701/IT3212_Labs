using System;
using System.Windows.Forms;
using BepNhanh.BUS;

namespace BepNhanh.GUI
{
    public sealed partial class DangKyNhaHangForm : UngDungForm
    {
        public string Username => txtUsername.Text.Trim();

        public DangKyNhaHangForm()
        {
            InitializeComponent();
        }

        private void GuiHoSo_Click(object sender, EventArgs e)
        {
            Ui.Run(() =>
            {
                new TaiKhoanBUS().RegisterRestaurant(Username, txtName.Text, txtPassword.Text,
                    txtRestaurant.Text, txtAddress.Text, txtPhone.Text);
                MessageBox.Show(this, "Đã gửi hồ sơ. Đăng nhập lại để xem trạng thái xét duyệt.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            });
        }
    }
}
