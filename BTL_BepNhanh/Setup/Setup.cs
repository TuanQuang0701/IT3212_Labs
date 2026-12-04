using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

internal static class Setup
{
    private const string AppExe = "BepNhanh.GUI.exe";

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        using (var form = new Form {
            Text = "Cài đặt Bếp Nhanh", Width = 490, Height = 235,
            StartPosition = FormStartPosition.CenterScreen, FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false, MinimizeBox = false, Font = System.Drawing.SystemFonts.MessageBoxFont
        })
        {
            var label = new Label { Left = 22, Top = 20, Width = 420, Height = 42,
                Text = "Nhập tên máy chủ SQL Server. Bộ cài sử dụng tài khoản Windows hiện tại." };
            var instance = new TextBox { Left = 22, Top = 63, Width = 420, Text = @".\SQLEXPRESS" };
            var init = new CheckBox { Left = 22, Top = 98, Width = 420,
                Text = "Kiểm tra kết nối và tạo cơ sở dữ liệu khi cần", Checked = true };
            var cancel = new Button { Text = "Hủy", Left = 348, Top = 140, Width = 94, DialogResult = DialogResult.Cancel };
            var install = new Button { Text = "Cài đặt", Left = 243, Top = 140, Width = 94 };
            form.Controls.AddRange(new Control[] { label, instance, init, install, cancel });
            form.AcceptButton = install;
            form.CancelButton = cancel;
            install.Click += delegate
            {
                form.UseWaitCursor = true;
                try
                {
                    if (String.IsNullOrWhiteSpace(instance.Text))
                        throw new ArgumentException("Hãy nhập tên máy chủ SQL Server.");

                    bool shortcutCreated;
                    string exe = Install(instance.Text.Trim(), init.Checked, out shortcutCreated);
                    string message = init.Checked
                        ? "Đã cài Bếp Nhanh và kiểm tra cơ sở dữ liệu."
                        : "Đã cài Bếp Nhanh. Hãy chuẩn bị cơ sở dữ liệu trên máy chủ đã chọn trước khi đăng nhập.";
                    if (!shortcutCreated)
                        message += "\nWindows không lưu được lối tắt. File chạy nằm ở " + exe;
                    form.UseWaitCursor = false;
                    if (MessageBox.Show(form, message + "\n\nMở ứng dụng ngay?", form.Text,
                        MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                        Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = Path.GetDirectoryName(exe) });
                    form.Close();
                }
                catch (Exception error)
                {
                    form.UseWaitCursor = false;
                    MessageBox.Show(form, error.Message, form.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            Application.Run(form);
        }
    }

    private static string Install(string instance, bool initialize, out bool shortcutCreated)
    {
        string location = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BepNhanh");
        string staged = Path.Combine(Path.GetTempPath(), "BepNhanh-" + Guid.NewGuid().ToString("N"));
        try
        {
            using (Stream zip = Assembly.GetExecutingAssembly().GetManifestResourceStream("BepNhanh.zip"))
            using (var archive = new ZipArchive(zip, ZipArchiveMode.Read))
                archive.ExtractToDirectory(staged);

            var connection = new SqlConnectionStringBuilder {
                DataSource = instance, InitialCatalog = "BepNhanhBTL", IntegratedSecurity = true, ConnectTimeout = 5
            };
            if (initialize)
                PrepareDatabase(connection, Path.Combine(staged, "BepNhanh.sql"));

            string config = Path.Combine(staged, AppExe + ".config");
            XDocument settings = XDocument.Load(config);
            settings.Root.Element("connectionStrings").Element("add").SetAttributeValue("connectionString", connection.ConnectionString);
            settings.Save(config);

            Directory.CreateDirectory(location);
            foreach (string source in Directory.GetFiles(staged, "*", SearchOption.AllDirectories))
            {
                string relative = source.Substring(staged.Length).TrimStart(Path.DirectorySeparatorChar);
                string destination = Path.Combine(location, relative);
                Directory.CreateDirectory(Path.GetDirectoryName(destination));
                File.Copy(source, destination, true);
            }

            string exe = Path.Combine(location, AppExe);
            shortcutCreated = false;
            try
            {
                AddShortcut(exe);
                shortcutCreated = true;
            }
            catch (COMException) { }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return exe;
        }
        finally
        {
            if (Directory.Exists(staged))
                Directory.Delete(staged, true);
        }
    }

    private static void PrepareDatabase(SqlConnectionStringBuilder connection, string script)
    {
        try
        {
            var server = new SqlConnectionStringBuilder(connection.ConnectionString) { InitialCatalog = "master" };
            using (var sql = new SqlConnection(server.ConnectionString))
            {
                sql.Open();
                // The script also upgrades existing databases without deleting their data.
                string[] batches = Regex.Split(File.ReadAllText(script, Encoding.UTF8),
                    @"^[ \t]*GO[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
                foreach (string batch in batches)
                    if (!String.IsNullOrWhiteSpace(batch))
                        using (var command = new SqlCommand(batch, sql))
                            command.ExecuteNonQuery();
            }

            using (var sql = new SqlConnection(connection.ConnectionString))
            using (var check = new SqlCommand("SELECT TOP (0) u.Id FROM dbo.NguoiDung u LEFT JOIN dbo.HoSoNhaHang h ON h.NguoiDungId=u.Id", sql))
            {
                sql.Open();
                check.ExecuteNonQuery();
            }
        }
        catch (SqlException error)
        {
            throw new InvalidOperationException(
                "Không chuẩn bị được dữ liệu. Kiểm tra tên máy chủ, dịch vụ SQL Server và quyền của tài khoản Windows.\n\n" + error.Message,
                error);
        }
    }

    private static void AddShortcut(string exe)
    {
        Type type = Type.GetTypeFromProgID("WScript.Shell", true);
        dynamic shell = Activator.CreateInstance(type);
        try
        {
            string programs = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
            Directory.CreateDirectory(programs);
            dynamic link = shell.CreateShortcut(Path.Combine(programs, "Bep Nhanh.lnk"));
            try
            {
                link.TargetPath = exe;
                link.WorkingDirectory = Path.GetDirectoryName(exe);
                link.Save();
            }
            finally { Marshal.FinalReleaseComObject(link); }
        }
        finally { Marshal.FinalReleaseComObject(shell); }
    }
}
