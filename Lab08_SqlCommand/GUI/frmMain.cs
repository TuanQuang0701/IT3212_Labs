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

        void btnCount_Click(object s, EventArgs e)
        {
            Run(() => lblStatus.Text = "Số sinh viên: " + Labs.DAL.SqlHelper.Scalar("SELECT COUNT(*) FROM dbo.SinhVien WHERE IsActive=1"));
        }

        void btnReader_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                var t = Labs.DAL.SqlHelper.Table("SELECT MaSV,HoTen,DiemTB FROM dbo.SinhVien WHERE IsActive=1 ORDER BY HoTen,MaSV");
                ShowTable(t);
                var list = new ListBox
                {
                    Dock = DockStyle.Fill
                };
                foreach (DataRow r in t.Rows)
                    list.Items.Add(r["MaSV"] + " - " + r["HoTen"] + " - " + r["DiemTB"]);
                var f = new Form
                {
                    Text = "SqlDataReader - ListBox",
                    Width = 600,
                    Height = 420
                };
                f.Controls.Add(list);
                f.Show(this);
            });
        }

        void btnInsert_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                var d = ReadStudent();
                bus.Validate(d);
                lblStatus.Text = "Số dòng thêm: " + Labs.DAL.SqlHelper.Execute("INSERT dbo.SinhVien(MaSV,HoTen,NgaySinh,GioiTinh,MaKhoa,DiemTB,Email)VALUES(@MaSV,@HoTen,@NgaySinh,@GioiTinh,@MaKhoa,@DiemTB,@Email)", Labs.DAL.SinhVienDAL.Parameters(d));
            });
        }

        void btnScore_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                decimal d = Num(txtDiem.Text);
                if (d < 0 || d > 10)
                    throw new ArgumentException("Điểm 0..10.");
                int rows = Labs.DAL.SqlHelper.Execute("UPDATE dbo.SinhVien SET DiemTB=@d WHERE MaSV=@m", Labs.DAL.SqlHelper.P("@d", SqlDbType.Decimal, d), Labs.DAL.SqlHelper.P("@m", SqlDbType.VarChar, txtMa.Text, 15));
                lblStatus.Text = rows == 0 ? "Không tìm thấy mã" : "Đã sửa " + rows + " dòng";
            });
        }

        void btnKhoa_Click(object s, EventArgs e)
        {
            Run(() => ShowTable(Labs.DAL.SqlHelper.Procedure("dbo.sp_SinhVien_TheoKhoa", Labs.DAL.SqlHelper.P("@MaKhoa", SqlDbType.VarChar, string.IsNullOrWhiteSpace(txtKhoa.Text) ? null : txtKhoa.Text, 10))));
        }

        void btnFind_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                var t = Labs.DAL.SqlHelper.Table("SELECT * FROM dbo.SinhVien WHERE MaSV=@m", Labs.DAL.SqlHelper.P("@m", SqlDbType.VarChar, txtMa.Text, 15));
                ShowTable(t);
                if (t.Rows.Count == 0)
                    lblStatus.Text = "Không tìm thấy mã.";
            });
        }

        void btnMax_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                var v = Labs.DAL.SqlHelper.Scalar("SELECT MAX(DiemTB) FROM dbo.SinhVien WHERE MaKhoa=@k AND IsActive=1", Labs.DAL.SqlHelper.P("@k", SqlDbType.VarChar, txtKhoa.Text, 10));
                lblStatus.Text = v == DBNull.Value ? "Khoa chưa có sinh viên" : "Điểm cao nhất: " + v;
            });
        }

        void btnDelete_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Xóa vật lý " + txtMa.Text + "? Bản ghi có đăng ký sẽ bị khóa ngoại chặn.", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Run(() => lblStatus.Text = "Số dòng xóa: " + Labs.DAL.SqlHelper.Execute("DELETE dbo.SinhVien WHERE MaSV=@m", Labs.DAL.SqlHelper.P("@m", SqlDbType.VarChar, txtMa.Text, 15)));
        }

        void btnOutput_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                var d = ReadStudent();
                bus.Validate(d);
                using (var c = Labs.DAL.DbConnectionFactory.Create())
                using (var cmd = new SqlCommand("dbo.sp_SinhVien_InsertOutput", c))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(Labs.DAL.SinhVienDAL.Parameters(d));
                    var output = cmd.Parameters.Add("@Tong", SqlDbType.Int);
                    output.Direction = ParameterDirection.Output;
                    c.Open();
                    cmd.ExecuteNonQuery();
                    lblStatus.Text = "Tổng sau khi thêm: " + output.Value;
                }
            });
        }
    }
}
