namespace Labs
{
    partial class frmDangNhap
    {
        System.Windows.Forms.TextBox txtUser, txtPassword;
        void InitializeComponent()
        {
            this.Text = "Đăng nhập Lab16";
            this.ClientSize = new System.Drawing.Size(380, 210);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            var label = new System.Windows.Forms.Label
            {
                Text = "Tài khoản",
                Left = 20,
                Top = 20,
                Width = 130
            };
            txtUser = new System.Windows.Forms.TextBox
            {
                Left = 150,
                Top = 20,
                Width = 200
            };
            var pass = new System.Windows.Forms.Label
            {
                Text = "Mật khẩu",
                Left = 20,
                Top = 65,
                Width = 130
            };
            txtPassword = new System.Windows.Forms.TextBox
            {
                Left = 150,
                Top = 65,
                Width = 200,
                UseSystemPasswordChar = true
            };
            var ok = new System.Windows.Forms.Button
            {
                Text = "Đăng nhập",
                Left = 150,
                Top = 120,
                Width = 100,
                DialogResult = System.Windows.Forms.DialogResult.OK
            };
            var cancel = new System.Windows.Forms.Button
            {
                Text = "Hủy",
                Left = 260,
                Top = 120,
                Width = 90,
                DialogResult = System.Windows.Forms.DialogResult.Cancel
            };
            this.Controls.AddRange(new System.Windows.Forms.Control[] { label, txtUser, pass, txtPassword, ok, cancel });
            this.AcceptButton = ok;
            this.CancelButton = cancel;
        }
    }
}
