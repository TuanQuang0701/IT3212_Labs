using System;
using System.Windows.Forms;

namespace Labs
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length == 2 && args[0] == "--report-capture")
            {
                using (var f = new frmBaoCao())
                {
                    f.LoadReport("SinhVien", "", 0, 10, 10, 1);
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

            if (args.Length > 0 && args[0] == "--capture")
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

            Application.ThreadException += (s, e) => MessageBox.Show(e.Exception.Message, "Lỗi");
            Application.Run(new frmMain());
        }
    }
}
