using System.Drawing;
using System.Windows.Forms;

namespace BepNhanh.GUI
{
    partial class DangKyNhaHangForm
    {
        private FlowLayoutPanel body;
        private Button btnGuiHoSo;
        private Label lblRestaurant;
        private TextBox txtRestaurant;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblName;
        private TextBox txtName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;

        private void InitializeComponent()
        {
            SuspendLayout();
            body = new FlowLayoutPanel();
            body.Name = "body";
            body.Dock = DockStyle.Fill;
            body.FlowDirection = FlowDirection.TopDown;
            body.WrapContents = false;
            body.AutoScroll = true;
            body.Padding = new Padding(20);
            lblRestaurant = new Label();
            lblRestaurant.Name = "lblRestaurant";
            lblRestaurant.Text = "Tên nhà hàng";
            lblRestaurant.AutoSize = true;
            body.Controls.Add(lblRestaurant);
            txtRestaurant = new TextBox();
            txtRestaurant.Name = "txtRestaurant";
            txtRestaurant.Width = 410;
            body.Controls.Add(txtRestaurant);
            lblAddress = new Label();
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Địa chỉ quán";
            lblAddress.AutoSize = true;
            body.Controls.Add(lblAddress);
            txtAddress = new TextBox();
            txtAddress.Name = "txtAddress";
            txtAddress.Width = 410;
            body.Controls.Add(txtAddress);
            lblName = new Label();
            lblName.Name = "lblName";
            lblName.Text = "Họ tên người liên hệ";
            lblName.AutoSize = true;
            body.Controls.Add(lblName);
            txtName = new TextBox();
            txtName.Name = "txtName";
            txtName.Width = 410;
            body.Controls.Add(txtName);
            lblPhone = new Label();
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Điện thoại liên hệ";
            lblPhone.AutoSize = true;
            body.Controls.Add(lblPhone);
            txtPhone = new TextBox();
            txtPhone.Name = "txtPhone";
            txtPhone.Width = 410;
            body.Controls.Add(txtPhone);
            lblUsername = new Label();
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Tên đăng nhập";
            lblUsername.AutoSize = true;
            body.Controls.Add(lblUsername);
            txtUsername = new TextBox();
            txtUsername.Name = "txtUsername";
            txtUsername.Width = 410;
            body.Controls.Add(txtUsername);
            lblPassword = new Label();
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Mật khẩu";
            lblPassword.AutoSize = true;
            body.Controls.Add(lblPassword);
            txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.Width = 410;
            body.Controls.Add(txtPassword);
            txtPassword.UseSystemPasswordChar = true;
            btnGuiHoSo = new Button();
            btnGuiHoSo.Name = "btnGuiHoSo";
            btnGuiHoSo.Text = "Gửi hồ sơ";
            btnGuiHoSo.AutoSize = true;
            btnGuiHoSo.Height = 33;
            btnGuiHoSo.BackColor = Color.FromArgb(0, 104, 85);
            btnGuiHoSo.ForeColor = Color.White;
            btnGuiHoSo.Click += GuiHoSo_Click;
            body.Controls.Add(btnGuiHoSo);
            Controls.Add(body);
            AcceptButton = btnGuiHoSo;
            ClientSize = new Size(465, 385);
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 248, 246);
            StartPosition = FormStartPosition.CenterParent;
            Name = "DangKyNhaHangForm";
            Text = "Đăng ký nhà hàng";
            ResumeLayout(false);
        }
    }
}
