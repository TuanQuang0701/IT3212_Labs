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
            var menu = new MenuStrip();
            var reports = new ToolStripMenuItem("Báo cáo Crystal");
            reports.Click += (s, e) => OpenReport();
            menu.Items.Add(reports);
            Controls.Add(menu);
            menu.Dock = DockStyle.Bottom;
        }

        void Run(Action a)
        {
            try
            {
                a();
            }
            catch (SqlException e)
            {
                Labs.BUS.Logger.Write("ERROR", "SQL " + e.Number, e);
                string message = e.Number >= 50000 ? e.Message : e.Number == 2601 || e.Number == 2627 ? "Mã hoặc email bị trùng." : e.Number == 547 ? "Vi phạm khóa ngoại hoặc ràng buộc dữ liệu." : "Không thực hiện được thao tác SQL; kiểm tra cấu hình và Logs. Mã lỗi " + e.Number;
                lblStatus.Text = message;
                MessageBox.Show(message, "Thông báo");
            }
            catch (Exception e)
            {
                Labs.BUS.Logger.Write("WARN", "Nhập liệu / nghiệp vụ", e);
                lblStatus.Text = e.Message;
                MessageBox.Show(e.Message, "Thông báo");
            }
        }

        Labs.BUS.SinhVienBUS bus = new Labs.BUS.SinhVienBUS();
        byte[] version;
        Labs.DTO.SinhVienDTO ReadStudent()
        {
            return new Labs.DTO.SinhVienDTO
            {
                MaSV = txtMa.Text.Trim(),
                HoTen = txtTen.Text.Trim(),
                NgaySinh = DateTime.ParseExact(txtNgay.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture),
                GioiTinh = true,
                MaKhoa = txtKhoa.Text.Trim(),
                DiemTB = decimal.Parse(txtDiem.Text, System.Globalization.CultureInfo.InvariantCulture),
                Email = txtEmail.Text.Trim(),
                Version = version
            };
        }

        decimal Num(string s)
        {
            return decimal.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        }

        void ShowTable(DataTable t)
        {
            grid.DataSource = t;
            lblStatus.Text = t.Rows.Count + " dòng";
            foreach (DataGridViewColumn c in grid.Columns)
            {
                if (c.ValueType == typeof(DateTime))
                    c.DefaultCellStyle.Format = "dd/MM/yyyy";
                if (c.ValueType == typeof(decimal))
                    c.DefaultCellStyle.Format = "N2";
                if (c.Name == "RowVersion")
                    c.Visible = false;
            }
        }

        void Init()
        {
            grid.SelectionChanged += (s, e) =>
            {
                if (grid.CurrentRow == null)
                    return;
                var r = grid.CurrentRow.DataBoundItem as DataRowView;
                if (r == null || !r.Row.Table.Columns.Contains("HoTen"))
                    return;
                txtMa.Text = Convert.ToString(r["MaSV"]);
                txtTen.Text = Convert.ToString(r["HoTen"]);
                if (r.Row.Table.Columns.Contains("NgaySinh"))
                    txtNgay.Text = Convert.ToDateTime(r["NgaySinh"]).ToString("dd/MM/yyyy");
                if (r.Row.Table.Columns.Contains("MaKhoa"))
                    txtKhoa.Text = Convert.ToString(r["MaKhoa"]);
                txtDiem.Text = Convert.ToDecimal(r["DiemTB"]).ToString(System.Globalization.CultureInfo.InvariantCulture);
                if (r.Row.Table.Columns.Contains("Email"))
                    txtEmail.Text = Convert.ToString(r["Email"]);
                version = r.Row.Table.Columns.Contains("RowVersion") ? r["RowVersion"] as byte[] : null;
            };
            grid.RowPrePaint += (s, e) =>
            {
                if (grid.Columns.Contains("DiemTB"))
                {
                    decimal d;
                    if (decimal.TryParse(Convert.ToString(grid.Rows[e.RowIndex].Cells["DiemTB"].Value), out d))
                        grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = d < 5 ? Color.MistyRose : d >= 8 ? Color.Honeydew : Color.White;
                }
            };
        }

        void Csv(DataTable t)
        {
            using (var d = new SaveFileDialog
            {
                Filter = "CSV UTF-8|*.csv"
            }

            )
                if (d.ShowDialog() == DialogResult.OK)
                {
                    Func<object, string> q = v => "\"" + Convert.ToString(v).Replace("\"", "\"\"") + "\"";
                    File.WriteAllLines(d.FileName, new[] { string.Join(",", t.Columns.Cast<DataColumn>().Select(c => q(c.ColumnName))) }.Concat(t.Rows.Cast<DataRow>().Select(r => string.Join(",", r.ItemArray.Select(q)))), new System.Text.UTF8Encoding(true));
                    lblStatus.Text = "Đã xuất " + t.Rows.Count + " dòng.";
                }
        }

        void btnLoad_Click(object s, EventArgs e)
        {
            Run(() => ShowTable(bus.All()));
        }

        void btnExport_Click(object s, EventArgs e)
        {
            Run(() => Csv((DataTable)grid.DataSource));
        }

        frmBaoCao openReport;
        void OpenReport()
        {
            if (openReport == null || openReport.IsDisposed)
            {
                openReport = new frmBaoCao();
                openReport.Show(this);
            }
            else
                openReport.Activate();
        }
    }
}
