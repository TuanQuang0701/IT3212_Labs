using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Labs
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            Init();
        }

        void Run(Action a)
        {
            try
            {
                a();
            }
            catch (Exception e)
            {
                lblStatus.Text = e.Message;
                MessageBox.Show(e.Message, "Thông báo");
            }
        }

        DataTable table = new DataTable();
        void Init()
        {
            table.Columns.Add("Mục kiểm tra");
            table.Columns.Add("Kết quả");
            grid.DataSource = table;
            lblStatus.Text = "Kiểm tra dữ liệu, log và cấu hình chạy không cần SQL. Kiểm tra SQL/Crystal báo đúng tình trạng môi trường.";
        }

        void Guard(Action action)
        {
            try
            {
                action();
            }
            catch (Labs.BUS.BusinessException e)
            {
                Labs.BUS.Logger.Write("WARN", "Vi phạm nghiệp vụ", e);
                MessageBox.Show(e.Message, "Dữ liệu chưa hợp lệ");
            }
            catch (SqlException e)
            {
                Labs.BUS.Logger.Write("ERROR", "SQL error " + e.Number, e);
                MessageBox.Show("Chưa kết nối được CSDL. Kiểm tra instance, dịch vụ SQL và file cấu hình.", "Kết nối");
            }
            catch (FormatException e)
            {
                Labs.BUS.Logger.Write("WARN", "Sai định dạng nhập", e);
                MessageBox.Show("Ngày dùng dd/MM/yyyy, điểm là số (ví dụ 8.5).", "Dữ liệu nhập");
            }
            catch (Exception e)
            {
                Labs.BUS.Logger.Write("ERROR", "Lỗi chưa xác định", e);
                MessageBox.Show("Thao tác chưa hoàn tất. Xem Logs để kiểm tra.", "Thông báo");
            }
        }

        Labs.DTO.SinhVienDTO Read()
        {
            DateTime dob;
            decimal score;
            var errors = new List<string>();
            if (!DateTime.TryParseExact(txtNgay.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dob))
                errors.Add("Ngày sinh sai định dạng dd/MM/yyyy.");
            if (!decimal.TryParse(txtDiem.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out score))
                errors.Add("Điểm phải là số.");
            if (errors.Count > 0)
                throw new Labs.BUS.BusinessException(string.Join(Environment.NewLine, errors));
            return new Labs.DTO.SinhVienDTO
            {
                MaSV = txtMa.Text,
                HoTen = txtTen.Text,
                NgaySinh = dob,
                DiemTB = score,
                MaKhoa = txtKhoa.Text,
                Email = txtEmail.Text
            };
        }

        void btnValidate_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                var v = Labs.BUS.SinhVienValidator.Validate(Read());
                table.Rows.Clear();
                if (v.IsValid)
                    table.Rows.Add("Dữ liệu sinh viên", "Hợp lệ");
                else
                    foreach (var msg in v.Errors)
                        table.Rows.Add("Lỗi nhập", msg);
                lblStatus.Text = v.IsValid ? "Dữ liệu hợp lệ, chưa lưu CSDL." : v.Errors.Count + " lỗi cần sửa.";
            });
        }

        void btnLog_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                Labs.BUS.Logger.Write("INFO", "Người dùng thử ghi log");
                lblStatus.Text = "Đã ghi log vào " + Labs.BUS.Logger.Folder;
            });
        }

        void btnBusiness_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                throw new Labs.BUS.BusinessException("Ví dụ: mã sinh viên đã tồn tại, vui lòng nhập mã khác.");
            });
        }

        void btnSql_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                using (var c = Labs.DAL.DbConnectionFactory.Create())
                {
                    c.Open();
                    lblStatus.Text = "Kết nối thành công: " + c.Database;
                }
            });
        }

        void btnConfig_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                var config = System.Configuration.ConfigurationManager.OpenExeConfiguration(System.Configuration.ConfigurationUserLevel.None);
                table.Rows.Clear();
                table.Rows.Add("Config path", config.FilePath);
                var cs = new SqlConnectionStringBuilder(System.Configuration.ConfigurationManager.ConnectionStrings["QLSinhVien"].ConnectionString);
                table.Rows.Add("Instance", cs.DataSource);
                table.Rows.Add("Database", cs.InitialCatalog);
                table.Rows.Add("Windows Authentication", cs.IntegratedSecurity);
                table.Rows.Add("Thư mục xuất", System.Configuration.ConfigurationManager.AppSettings["ExportFolder"]);
                table.Rows.Add("Protected", config.GetSection("connectionStrings").SectionInformation.IsProtected);
            });
        }

        void btnGlobal_Click(object s, EventArgs e)
        {
            throw new InvalidOperationException("Lỗi thử Application.ThreadException");
        }

        void btnRotate_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                for (int i = 0; i < 1300; i++)
                    Labs.BUS.Logger.Write("INFO", new string ('x', 900));
                table.Rows.Clear();
                foreach (var file in Directory.GetFiles(Labs.BUS.Logger.Folder, "*.log"))
                    table.Rows.Add(Path.GetFileName(file), new FileInfo(file).Length + " bytes");
                lblStatus.Text = "Tệp hiện tại xoay vòng khi vượt 1 MiB; giữ tối đa 14 ngày.";
            });
        }

        void btnProtect_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Mã hóa connectionStrings bằng DPAPI trên máy này? Không sao chép config đã mã hóa sang máy khác. Giữ bản App.config nguồn để triển khai lại.", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Guard(() =>
                {
                    Labs.BUS.ConfigurationService.Protect();
                    lblStatus.Text = "Đã mã hóa. Đóng và mở ứng dụng để kiểm tra đọc config.";
                });
        }

        void btnCheck_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                table.Rows.Clear();
                table.Rows.Add(".NET", Environment.Version);
                table.Rows.Add("Kiến trúc tiến trình", Environment.Is64BitProcess ? "x64" : "x86");
                try
                {
                    Labs.BUS.Logger.Write("INFO", "Kiểm tra quyền ghi");
                    table.Rows.Add("Ghi Logs", "Được");
                }
                catch (Exception ex)
                {
                    table.Rows.Add("Ghi Logs", ex.GetType().Name);
                }

                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IT3212", "Exports");
                try
                {
                    Directory.CreateDirectory(folder);
                    var test = Path.Combine(folder, "write-test.tmp");
                    File.WriteAllText(test, "test");
                    File.Delete(test);
                    table.Rows.Add("Ghi tệp xuất", folder);
                }
                catch (Exception ex)
                {
                    table.Rows.Add("Ghi tệp xuất", ex.GetType().Name);
                }

                try
                {
                    using (var c = Labs.DAL.DbConnectionFactory.Create())
                    {
                        c.Open();
                        table.Rows.Add("SQL Server / database", c.DataSource + " / " + c.Database);
                    }
                }
                catch (SqlException ex)
                {
                    table.Rows.Add("SQL Server / database", "Chưa kết nối được; mã " + ex.Number);
                }

                try
                {
                    var a = System.Reflection.Assembly.Load("CrystalDecisions.CrystalReports.Engine, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
                    table.Rows.Add("Crystal runtime", a.GetName().Version);
                }
                catch
                {
                    table.Rows.Add("Crystal runtime", "Chưa phát hiện runtime tương thích");
                }

                lblStatus.Text = "Đã kiểm tra; các mục thiếu hiển thị đúng trạng thái.";
            });
        }

        void btnFolder_Click(object s, EventArgs e)
        {
            Guard(() =>
            {
                Directory.CreateDirectory(Labs.BUS.Logger.Folder);
                System.Diagnostics.Process.Start("explorer.exe", Labs.BUS.Logger.Folder);
            });
        }

        void btnPublish_Click(object s, EventArgs e)
        {
            MessageBox.Show("Thư mục Publish cạnh mã nguồn chứa EXE và cấu hình. Chép cả thư mục sang máy Windows có .NET Framework 4.8. Phần kết nối cần SQL Server; báo cáo cần Crystal runtime. Xem Huong_dan_trien_khai.txt.");
        }
    }
}
