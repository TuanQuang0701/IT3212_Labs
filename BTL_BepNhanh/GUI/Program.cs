using System;
using System.Windows.Forms;
using BepNhanh.BUS;
using BepNhanh.DTO;

namespace BepNhanh.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                using (var login=new DangNhapForm())
                {
                    if (login.ShowDialog()!=DialogResult.OK) return;
                    using (var main=new BangDieuKhienForm(login.User))
                    {
                        Application.Run(main);
                        if (!main.DangXuat) return;
                    }
                }
            }
        }
    }

}
