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
        byte[] version = null;
        int page = 0;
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
                if (grid.CurrentRow != null && grid.Columns.Contains("MaSV"))
                {
                    var row = grid.CurrentRow.DataBoundItem as DataRowView;
                    if (row != null)
                        txtChiTiet.Text = "Mã: " + row["MaSV"] + " | Họ tên: " + row["HoTen"] + " | Ngày sinh: " + Convert.ToDateTime(row["NgaySinh"]).ToString("dd/MM/yyyy") + " | Khoa: " + row["TenKhoa"] + " | Điểm: " + row["DiemTB"] + " | Email: " + row["Email"];
                }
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

        bool descending = false;
        void Search()
        {
            decimal min = Num(txtMin.Text), max = Num(txtMax.Text);
            int amin = int.Parse(txtAgeMin.Text), amax = int.Parse(txtAgeMax.Text);
            if (min < 0 || max > 10 || min > max || amin < 0 || amax < amin || amax > 120)
                throw new ArgumentException("Khoảng điểm/tuổi không hợp lệ.");
            string col = txtSort.Text;
            if (!new[]
            {
                "MaSV",
                "HoTen",
                "DiemTB"
            }.Contains(col))
                throw new ArgumentException("Cột sắp xếp chỉ MaSV, HoTen, DiemTB.");
            bool? sex = null;
            if (txtSex.Text != "")
            {
                if (txtSex.Text != "Nam" && txtSex.Text != "Nữ")
                    throw new ArgumentException("Giới tính Nam hoặc Nữ.");
                sex = txtSex.Text == "Nam";
            }

            var today = DateTime.Today;
            var t = Labs.DAL.SqlHelper.Table("SELECT s.*,k.TenKhoa FROM dbo.SinhVien s JOIN dbo.Khoa k ON s.MaKhoa=k.MaKhoa WHERE s.IsActive=1 AND (@ma='' OR s.MaSV LIKE '%'+@ma+'%')AND(@ten='' OR s.HoTen LIKE N'%'+@ten+N'%')AND(@k='' OR s.MaKhoa=@k)AND(@sex IS NULL OR s.GioiTinh=@sex)AND s.DiemTB BETWEEN @min AND @max AND s.NgaySinh>@old AND s.NgaySinh<=@young ORDER BY s." + col + (descending ? " DESC" : " ASC") + (col == "MaSV" ? "" : ",s.MaSV") + " OFFSET @offset ROWS FETCH NEXT 10 ROWS ONLY", Labs.DAL.SqlHelper.P("@ma", SqlDbType.VarChar, txtMa.Text, 15), Labs.DAL.SqlHelper.P("@ten", SqlDbType.NVarChar, txtTen.Text, 100), Labs.DAL.SqlHelper.P("@k", SqlDbType.VarChar, txtKhoa.Text, 10), Labs.DAL.SqlHelper.P("@sex", SqlDbType.Bit, sex.HasValue ? (object)sex.Value : null), Labs.DAL.SqlHelper.P("@min", SqlDbType.Decimal, min), Labs.DAL.SqlHelper.P("@max", SqlDbType.Decimal, max), Labs.DAL.SqlHelper.P("@old", SqlDbType.Date, today.AddYears(-amax - 1)), Labs.DAL.SqlHelper.P("@young", SqlDbType.Date, today.AddYears(-amin)), Labs.DAL.SqlHelper.P("@offset", SqlDbType.Int, page * 10));
            ShowTable(t);
            lblStatus.Text = "Trang " + (page + 1) + ", " + t.Rows.Count + " dòng. Xóa mã/họ tên/khoa để bỏ điều kiện.";
        }

        void btnFind_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                page = 0;
                Search();
            });
        }

        void btnPrev_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                page = Math.Max(0, page - 1);
                Search();
            });
        }

        void btnNext_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                if (grid.Rows.Count == 10)
                {
                    page++;
                    Search();
                }
            });
        }

        void btnSort_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                descending = !descending;
                page = 0;
                Search();
            });
        }

        void btnExport_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                if (grid.DataSource is DataTable)
                    Csv((DataTable)grid.DataSource);
            });
        }
    }
}
