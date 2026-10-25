using System;
using System.Linq;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Labs.BUS;
using Labs.DTO;

namespace Labs
{
    public partial class frmMain : Form
    {
        internal bool Testing;
        UserSession user;
        CatalogService service;
        byte[] version;
        public frmMain()
        {
            InitializeComponent();
            tabs.Enabled = false;
            FormClosing += (s, e) =>
            {
                if (!Testing && Visible && MessageBox.Show("Thoát ứng dụng?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    e.Cancel = true;
            };
        }

        void Guard(Action action)
        {
            try
            {
                if (service == null)
                    throw new BusinessException("Cần đăng nhập trước.");
                action();
            }
            catch (BusinessException e)
            {
                lblStatus.Text = e.Message;
                MessageBox.Show(e.Message, "Dữ liệu");
            }
            catch (Exception e)
            {
                try
                {
                    Logger.Write("ERROR", "Thao tác ứng dụng", e);
                }
                catch
                {
                }

                lblStatus.Text = "Thao tác chưa hoàn tất. " + (e is System.Data.SqlClient.SqlException ? "Kiểm tra ràng buộc, kết nối hoặc bản ghi đã bị sửa." : e.Message);
                MessageBox.Show(lblStatus.Text, "Thông báo");
            }
        }

        internal void LoginForTest(string name, string password)
        {
            AuthenticationService.SeedDemo();
            user = AuthenticationService.Login(name, password);
            service = new CatalogService(user);
            tabs.Enabled = true;
            lblUser.Text = user.Name + " / " + user.Role;
            foreach (var c in ControlsOf(this).OfType<Button>())
            {
                string tag = c.Tag as string;
                if (tag != null && tag.Contains(":"))
                    c.Enabled = tag.EndsWith(":Load") || user.IsAdmin;
            }

            btnRegister.Enabled = btnRollback.Enabled = btnImport.Enabled = btnAudit.Enabled = btnBackup.Enabled = btnRestore.Enabled = user.IsAdmin;
            Reload("SinhVien");
        }

        static System.Collections.Generic.IEnumerable<Control> ControlsOf(Control root)
        {
            foreach (Control c in root.Controls)
            {
                yield return c;
                foreach (var child in ControlsOf(c))
                    yield return child;
            }
        }

        void Login_Click(object sender, EventArgs e)
        {
            using (var f = new frmDangNhap())
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    try
                    {
                        LoginForTest(f.Username, f.Password);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex is BusinessException ? ex.Message : "Chưa kết nối CSDL. Chạy script Database và kiểm tra App.config.");
                    }
            }
        }

        TextBox Input(string entity, string field)
        {
            return (TextBox)ControlsOf(this).First(x => x.Name == entity + field);
        }

        DataGridView Grid(string entity)
        {
            return (DataGridView)ControlsOf(this).First(x => x.Name == "grid" + entity);
        }

        decimal Decimal(string s)
        {
            return decimal.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        }

        SinhVienDTO Student()
        {
            string sex = SinhVienGioiTinh.Text;
            if (sex != "Nam" && sex != "Nữ")
                throw new BusinessException("Giới tính phải Nam hoặc Nữ.");
            return new SinhVienDTO
            {
                MaSV = SinhVienMaSV.Text.Trim(),
                HoTen = SinhVienHoTen.Text.Trim(),
                NgaySinh = DateTime.ParseExact(SinhVienNgaySinh.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture),
                GioiTinh = sex == "Nam",
                MaKhoa = SinhVienMaKhoa.Text.Trim(),
                DiemTB = Decimal(SinhVienDiemTB.Text),
                Email = SinhVienEmail.Text.Trim(),
                Version = version
            };
        }

        void Reload(string entity)
        {
            Grid(entity).DataSource = service.List(entity);
            if (Grid(entity).Columns.Contains("RowVersion"))
                Grid(entity).Columns["RowVersion"].Visible = false;
            foreach (DataGridViewColumn c in Grid(entity).Columns)
            {
                if (c.ValueType == typeof(DateTime))
                    c.DefaultCellStyle.Format = "dd/MM/yyyy";
                if (c.ValueType == typeof(decimal))
                    c.DefaultCellStyle.Format = "N2";
            }

            lblStatus.Text = entity + ": " + Grid(entity).Rows.Count + " dòng";
        }

        void Crud_Click(object sender, EventArgs e)
        {
            Guard(() =>
            {
                string[] tag = ((string)((Button)sender).Tag).Split(':');
                string entity = tag[0], action = tag[1];
                if (action == "Load")
                {
                    Reload(entity);
                    return;
                }

                if (action == "Delete" && MessageBox.Show("Xóa bản ghi đang nhập? Sinh viên dùng xóa mềm.", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
                if (entity == "SinhVien")
                {
                    if (action == "Delete")
                        service.DeleteStudent(SinhVienMaSV.Text);
                    else
                        service.SaveStudent(Student(), action == "Edit");
                }
                else if (entity == "Khoa" || entity == "HocPhan")
                {
                    service.Catalog(entity, action.ToLowerInvariant(), Input(entity, entity == "Khoa" ? "MaKhoa" : "MaHP").Text, Input(entity, entity == "Khoa" ? "TenKhoa" : "TenHP").Text, entity == "HocPhan" ? int.Parse(HocPhanSoTinChi.Text) : 0);
                }
                else
                    service.Enrollment(new DangKyDTO { MaSV = DangKyMaSV.Text, MaHP = DangKyMaHP.Text, HocKy = int.Parse(DangKyHocKy.Text), Diem = string.IsNullOrWhiteSpace(DangKyDiem.Text) ? (decimal? )null : Decimal(DangKyDiem.Text) }, action.ToLowerInvariant());
                Reload(entity);
            });
        }

        void SelectRow(object sender, EventArgs e)
        {
            if (service == null)
                return;
            var g = (DataGridView)sender;
            if (g.CurrentRow == null)
                return;
            var row = g.CurrentRow.DataBoundItem as DataRowView;
            if (row == null)
                return;
            string entity = (string)g.Tag;
            foreach (DataColumn c in row.Row.Table.Columns)
            {
                var input = ControlsOf(this).OfType<TextBox>().FirstOrDefault(x => x.Name == entity + c.ColumnName);
                if (input == null)
                    continue;
                var v = row[c.ColumnName];
                input.Text = v is DateTime ? ((DateTime)v).ToString("dd/MM/yyyy") : v is bool ? ((bool)v ? "Nam" : "Nữ") : Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture);
            }

            if (entity == "SinhVien")
            {
                version = (byte[])row["RowVersion"];
                detailSinhVien.DataSource = service.List("DangKy", Convert.ToString(row["MaSV"]));
            }

            if (entity == "Khoa")
                detailKhoa.DataSource = service.List("SinhVien", "", Convert.ToString(row["MaKhoa"]));
        }

        void Tools_Click(object sender, EventArgs e)
        {
            Guard(() =>
            {
                if (sender == btnSearch)
                {
                    gridSearch.DataSource = service.List("SinhVien", TuKhoa.Text, KhoaLoc.Text, Decimal(DiemMin.Text), Decimal(DiemMax.Text));
                    lblStatus.Text = gridSearch.Rows.Count + " kết quả; bấm tiêu đề cột để sắp xếp.";
                }
                else if (sender == btnExcel)
                {
                    DataTable t = gridSearch.DataSource as DataTable;
                    if (t == null)
                        throw new BusinessException("Tìm kiếm trước khi xuất.");
                    using (var d = new SaveFileDialog
                    {
                        Filter = "Excel Workbook|*.xlsx"
                    }

                    )
                        if (d.ShowDialog() == DialogResult.OK)
                        {
                            ExcelService.Export(t.DefaultView.ToTable(), d.FileName);
                            lblStatus.Text = "Đã xuất đúng tập đang lọc/sắp xếp.";
                        }
                }
                else if (sender == btnImport)
                {
                    using (var d = new OpenFileDialog
                    {
                        Filter = "Excel Workbook|*.xlsx"
                    }

                    )
                        if (d.ShowDialog() == DialogResult.OK)
                        {
                            var errors = service.ImportExcel(d.FileName, false);
                            if (errors.Count > 0)
                            {
                                var report = Path.Combine(Path.GetDirectoryName(d.FileName), "Loi_nhap_Excel.txt");
                                File.WriteAllLines(report, errors, System.Text.Encoding.UTF8);
                                MessageBox.Show(string.Join(Environment.NewLine, errors.Take(10)) + "\nChi tiết: " + report);
                            }
                            else if (MessageBox.Show("Dữ liệu hợp lệ. Nhập tất cả trong một giao dịch?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {
                                service.ImportExcel(d.FileName, true);
                                Reload("SinhVien");
                            }
                        }
                }
                else if (sender == btnRegister)
                {
                    service.Register(Student(), DanhSachHP.Text);
                    Reload("SinhVien");
                    lblStatus.Text = "Commit sinh viên và đăng ký thành công.";
                }
                else
                {
                    var dto = Student();
                    dto.MaSV = "TX" + DateTime.Now.ToString("HHmmssfff");
                    dto.Email = null;
                    bool fail = false;
                    try
                    {
                        service.Register(dto, "NET,BAD_HP");
                    }
                    catch (System.Data.SqlClient.SqlException)
                    {
                        fail = true;
                    }

                    int remain = service.List("SinhVien", dto.MaSV).Rows.Count;
                    lblStatus.Text = "Lỗi dự kiến=" + fail + "; SV còn lại=" + remain;
                    if (!fail || remain != 0)
                        throw new BusinessException("Kiểm chứng rollback không đạt.");
                }
            });
        }

        void Dashboard_Click(object sender, EventArgs e)
        {
            Guard(() =>
            {
                var t = service.Dashboard();
                gridStats.DataSource = t;
                gridRanking.DataSource = service.Ranking();
                foreach (Control old in chartHost.Controls.Cast<Control>().ToArray())
                    old.Dispose();
                var chart = new Chart
                {
                    Dock = DockStyle.Fill
                };
                chart.ChartAreas.Add(new ChartArea());
                var s = chart.Series.Add("Sinh viên theo khoa");
                s.ChartType = SeriesChartType.Column;
                foreach (DataRow r in t.Rows)
                    s.Points.AddXY(r["TenKhoa"], r["SoSinhVien"]);
                chartHost.Controls.Add(chart);
                lblStatus.Text = "Xếp loại: " + string.Join("; ", service.Classifications().Rows.Cast<DataRow>().Select(r => r[0] + " " + r[1]));
            });
        }

        frmBaoCao reportForm;
        void Admin_Click(object sender, EventArgs e)
        {
            Guard(() =>
            {
                if (sender == btnReports)
                {
                    if (reportForm == null || reportForm.IsDisposed)
                    {
                        reportForm = new frmBaoCao();
                        reportForm.Show(this);
                    }
                    else
                        reportForm.Activate();
                }
                else if (sender == btnAudit)
                    gridAudit.DataSource = service.Audit();
                else if (sender == btnBackup)
                {
                    AuthenticationService.DemandAdmin(user);
                    if (MessageBox.Show("Sao lưu QLSinhVien vào thư mục Backup mặc định của SQL Server?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        lblStatus.Text = BackupService.Backup();
                    }
                }
                else
                {
                    AuthenticationService.DemandAdmin(user);
                    MessageBox.Show("Xem Database/03_Backup_Restore.sql. Phục hồi vào database kiểm chứng riêng, không ghi đè QLSinhVien đang dùng. Đóng ứng dụng kết nối bản kiểm chứng trước khi restore.");
                }
            });
        }
    }
}
