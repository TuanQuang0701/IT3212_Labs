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
            FormClosed += (s, e) =>
            {
                if (adapter != null)
                    adapter.Dispose();
                if (connection != null)
                    connection.Dispose();
            };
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

        DataSet data = new DataSet("QLSinhVien");
        SqlDataAdapter adapter;
        SqlConnection connection;
        string XmlPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IT3212", "Lab10.xml");
            }
        }

        void btnLoad_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                if (adapter != null)
                    adapter.Dispose();
                if (connection != null)
                    connection.Dispose();
                connection = Labs.DAL.DbConnectionFactory.Create();
                adapter = new SqlDataAdapter("SELECT MaSV,HoTen,NgaySinh,GioiTinh,MaKhoa,DiemTB,Email FROM dbo.SinhVien", connection);
                adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                data = new DataSet("QLSinhVien");
                adapter.Fill(data, "SinhVien");
                using (var k = new SqlDataAdapter("SELECT * FROM dbo.Khoa", connection))
                    k.Fill(data, "Khoa");
                data.Relations.Add("Khoa_SinhVien", data.Tables["Khoa"].Columns["MaKhoa"], data.Tables["SinhVien"].Columns["MaKhoa"]);
                ShowTable(data.Tables["SinhVien"]);
                grid.ReadOnly = false;
                grid.AllowUserToAddRows = true;
                lblStatus.Text = "Đã nạp " + data.Relations.Count + " quan hệ. Sửa lưới rồi bấm Update SQL.";
            });
        }

        void btnFilter_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                var v = new DataView(data.Tables["SinhVien"]);
                v.RowFilter = "MaKhoa='" + txtKhoa.Text.Replace("'", "''") + "' AND DiemTB >= " + Num(txtMin.Text).ToString(System.Globalization.CultureInfo.InvariantCulture);
                v.Sort = "DiemTB DESC,MaSV ASC";
                grid.DataSource = v;
                lblStatus.Text = "Lọc cục bộ, không truy vấn SQL.";
            });
        }

        void btnUpdate_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                grid.EndEdit();
                BindingContext[grid.DataSource].EndCurrentEdit();
                if (adapter == null)
                    throw new Exception("Nạp SQL trước.");
                using (var b = new SqlCommandBuilder(adapter))
                {
                    lblStatus.Text = "Đã cập nhật " + adapter.Update(data.Tables["SinhVien"]) + " dòng.";
                }
            });
        }

        void btnManual_Click(object s, EventArgs e)
        {
            var t = new DataTable("BangDiem");
            t.Columns.Add("Ma", typeof(string));
            t.Columns.Add("HoTen", typeof(string));
            t.Columns.Add("Diem", typeof(decimal));
            t.Columns.Add("XepLoai", typeof(string), "IIF(Diem>=9,'Xuất sắc',IIF(Diem>=8,'Giỏi',IIF(Diem>=6.5,'Khá',IIF(Diem>=5,'Trung bình','Yếu'))))");
            t.Rows.Add("SV01", "Nguyễn An", 8.2m);
            ShowTable(t);
        }

        void btnState_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                grid.EndEdit();
                BindingContext[grid.DataSource].EndCurrentEdit();
                var changes = data.GetChanges();
                lblStatus.Text = changes == null ? "Không có thay đổi" : string.Join("; ", changes.Tables["SinhVien"].Rows.Cast<DataRow>().Select(r => r.RowState.ToString()));
            });
        }

        void btnAccept_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("AcceptChanges chỉ chấp nhận cục bộ, KHÔNG lưu SQL và sẽ mất dấu thay đổi cho Update. Tiếp tục?", "Minh họa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                data.AcceptChanges();
                lblStatus.Text = "Đã AcceptChanges cục bộ, chưa ghi SQL.";
            }
        }

        void btnReject_Click(object s, EventArgs e)
        {
            data.RejectChanges();
            lblStatus.Text = "Đã hoàn tác thay đổi cục bộ.";
        }

        void btnXml_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                Directory.CreateDirectory(Path.GetDirectoryName(XmlPath));
                data.WriteXml(XmlPath, XmlWriteMode.WriteSchema);
                lblStatus.Text = "Đã lưu " + XmlPath;
            });
        }

        void btnRead_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                data = new DataSet();
                data.ReadXml(XmlPath, XmlReadMode.ReadSchema);
                ShowTable(data.Tables["SinhVien"]);
                lblStatus.Text = "Đọc XML không cần SQL.";
            });
        }

        void btnMerge_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                var t = data.Tables["SinhVien"];
                var second = t.Clone();
                if (t.Rows.Count > 0)
                {
                    second.ImportRow(t.Rows[0]);
                    second.Rows[0]["HoTen"] = "Tên từ nguồn 2";
                }

                t.Merge(second, false, MissingSchemaAction.Add);
                ShowTable(t);
                lblStatus.Text = "Merge theo khóa MaSV, nguồn 2 ghi đè dòng trùng.";
            });
        }

        void btnRelation_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                if (!data.Tables.Contains("Khoa"))
                    throw new Exception("Nạp DataSet trước.");
                var parent = data.Tables["Khoa"].Select("MaKhoa='" + txtKhoa.Text.Replace("'", "''") + "'").FirstOrDefault();
                if (parent == null)
                    throw new Exception("Không tìm thấy khoa.");
                var children = parent.GetChildRows("Khoa_SinhVien");
                ShowTable(children.Length == 0 ? data.Tables["SinhVien"].Clone() : children.CopyToDataTable());
                lblStatus.Text = "GetChildRows: " + children.Length + " sinh viên.";
            });
        }
    }
}
