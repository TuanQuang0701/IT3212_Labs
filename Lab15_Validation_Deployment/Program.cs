using System;
using System.Windows.Forms;

namespace Labs
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length == 2 && args[0] == "--sql-test")
            {
                Environment.ExitCode = SqlTests.Run(args[1]);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                try
                {
                    Labs.BUS.Logger.Write("FATAL", "Lỗi giao diện toàn cục", e.Exception);
                }
                catch
                {
                }

                MessageBox.Show("Có lỗi ngoài dự kiến. Ứng dụng sẽ đóng; kiểm tra Logs.");
                Application.Exit();
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                try
                {
                    Labs.BUS.Logger.Write("FATAL", "Lỗi nền kết thúc tiến trình", e.ExceptionObject as Exception);
                }
                catch
                {
                }
            };
            if (args.Length == 2 && args[0] == "--test")
            {
                Environment.ExitCode = KiemThu.Run(args[1]);
                return;
            }

            if (args.Length == 2 && args[0] == "--capture")
            {
                using (var f = new frmMain())
                {
                    f.Show();
                    Application.DoEvents();
                    using (var b = new System.Drawing.Bitmap(f.Width, f.Height))
                    {
                        f.DrawToBitmap(b, new System.Drawing.Rectangle(0, 0, b.Width, b.Height));
                        b.Save(args[1]);
                    }

                    f.Close();
                }

                return;
            }

            Application.Run(new frmMain());
        }
    }
}
