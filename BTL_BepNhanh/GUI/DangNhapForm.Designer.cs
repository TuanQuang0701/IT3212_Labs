using System.Drawing;
using System.Windows.Forms;

namespace BepNhanh.GUI
{
    partial class DangNhapForm
    {
        private FlowLayoutPanel loginPage;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private FlowLayoutPanel buttons;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnRegisterRestaurant;

        private void InitializeComponent()
        {
            SuspendLayout();
            Text = "Bếp Nhanh · Đăng nhập";
            ClientSize = new Size(480, 278);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);
            BackColor = Color.FromArgb(245, 248, 246);
            ForeColor = Color.FromArgb(20, 42, 38);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            loginPage = new FlowLayoutPanel();
            loginPage.Name = "loginPage";
            loginPage.Dock = DockStyle.Fill;
            loginPage.FlowDirection = FlowDirection.TopDown;
            loginPage.WrapContents = false;
            loginPage.Padding = new Padding(22);
            lblTitle = new Label();
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "BẾP NHANH  /  ĐĂNG NHẬP";
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            loginPage.Controls.Add(lblTitle);
            lblUsername = new Label();
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Tên đăng nhập";
            lblUsername.AutoSize = true;
            lblUsername.Margin = new Padding(3, 5, 3, 0);
            loginPage.Controls.Add(lblUsername);
            txtUsername = new TextBox();
            txtUsername.Name = "txtUsername";
            txtUsername.Width = 400;
            loginPage.Controls.Add(txtUsername);
            lblPassword = new Label();
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Mật khẩu";
            lblPassword.AutoSize = true;
            lblPassword.Margin = new Padding(3, 5, 3, 0);
            loginPage.Controls.Add(lblPassword);
            txtPassword = new TextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.Width = 400;
            loginPage.Controls.Add(txtPassword);
            txtPassword.UseSystemPasswordChar = true;
            buttons = new FlowLayoutPanel();
            buttons.Name = "buttons";
            buttons.Size = new Size(425, 80);
            btnLogin = new Button();
            btnLogin.Name = "btnLogin";
            btnLogin.Text = "Đăng nhập";
            btnLogin.AutoSize = true;
            btnLogin.Height = 33;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.BackColor = Color.FromArgb(0, 104, 85);
            btnLogin.ForeColor = Color.White;
            btnLogin.Padding = new Padding(7, 0, 7, 0);
            btnLogin.FlatAppearance.BorderSize = 0;
            buttons.Controls.Add(btnLogin);
            btnRegister = new Button();
            btnRegister.Name = "btnRegister";
            btnRegister.Text = "Đăng ký khách hàng";
            btnRegister.AutoSize = true;
            btnRegister.Height = 33;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.BackColor = Color.FromArgb(0, 104, 85);
            btnRegister.ForeColor = Color.White;
            btnRegister.Padding = new Padding(7, 0, 7, 0);
            btnRegister.FlatAppearance.BorderSize = 0;
            buttons.Controls.Add(btnRegister);
            btnRegisterRestaurant = new Button();
            btnRegisterRestaurant.Name = "btnRegisterRestaurant";
            btnRegisterRestaurant.Text = "Đăng ký nhà hàng";
            btnRegisterRestaurant.AutoSize = true;
            btnRegisterRestaurant.Height = 33;
            btnRegisterRestaurant.FlatStyle = FlatStyle.Flat;
            btnRegisterRestaurant.BackColor = Color.FromArgb(0, 104, 85);
            btnRegisterRestaurant.ForeColor = Color.White;
            btnRegisterRestaurant.Padding = new Padding(7, 0, 7, 0);
            btnRegisterRestaurant.FlatAppearance.BorderSize = 0;
            buttons.Controls.Add(btnRegisterRestaurant);
            loginPage.Controls.Add(buttons);
            Controls.Add(loginPage);
            AcceptButton = btnLogin;
            btnLogin.Click += DangNhap_Click;
            btnRegister.Click += DangKy_Click;
            btnRegisterRestaurant.Click += DangKyNhaHang_Click;
            Name = "DangNhapForm";
            ResumeLayout(false);
        }
    }
}
