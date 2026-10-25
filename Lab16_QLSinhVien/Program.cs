using System;
using System.Windows.Forms;
using Labs.BUS;

namespace Labs
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length == 2 && (args[0] == "--capture" || args[0] == "--viewer-capture"))
            {
                using (var f = new frmMain())
                {
                    f.Testing = true;
                    f.LoginForTest(args[0]=="--viewer-capture"?"viewer":"admin",args[0]=="--viewer-capture"?"Viewer@123":"Admin@123");
                    f.Show();
                    Application.DoEvents();
                    using (var image = new System.Drawing.Bitmap(f.Width, f.Height))
                    {
                        f.DrawToBitmap(image, new System.Drawing.Rectangle(0, 0, image.Width, image.Height));
                        image.Save(args[1]);
                    }

                    f.Close();
                }

                return;
            }

            Application.ThreadException += (s, e) =>
            {
                Logger.Write("FATAL", "Lỗi giao diện", e.Exception);
                MessageBox.Show("Có lỗi ngoài dự kiến, xem Logs.");
                Application.Exit();
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                try
                {
                    Logger.Write("FATAL", "Lỗi nền", e.ExceptionObject as Exception);
                }
                catch
                {
                }
            };
            Application.Run(new frmMain());
        }
    }
}
