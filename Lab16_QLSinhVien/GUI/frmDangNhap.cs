using System;
using System.Windows.Forms;

namespace Labs
{
    public partial class frmDangNhap : Form
    {
        public string Username
        {
            get
            {
                return txtUser.Text;
            }
        }

        public string Password
        {
            get
            {
                return txtPassword.Text;
            }
        }

        public frmDangNhap()
        {
            InitializeComponent();
        }
    }
}
