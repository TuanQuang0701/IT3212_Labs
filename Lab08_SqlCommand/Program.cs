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
            if (args.Length > 0 && args[0] == "--capture")
            {
                using (var f = new frmMain())
                {
                    f.Show();
                    Application.DoEvents();
                    f.btnReader.PerformClick();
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

            Application.ThreadException += (s, e) => MessageBox.Show(e.Exception.Message, "Lỗi");
            Application.Run(new frmMain());
        }
    }
}
