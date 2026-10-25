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
            InitDetail();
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

        Labs.BUS.CatalogService catalog = new Labs.BUS.CatalogService(new Labs.BUS.UserSession { Name = Environment.UserName, Role = "Admin" });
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

        void btnAdd_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                bus.Save(ReadStudent(), false);
                ShowTable(bus.All());
            });
        }

        void btnEdit_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                bus.Save(ReadStudent(), true);
                ShowTable(bus.All());
            });
        }

        void btnDelete_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Ẩn sinh viên " + txtMa.Text + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Run(() =>
                {
                    catalog.DeleteStudent(txtMa.Text);
                    ShowTable(bus.All());
                });
        }

        void btnSearch_Click(object s, EventArgs e)
        {
            Run(() => ShowTable(bus.Search(txtTen.Text, txtKhoa.Text)));
        }

        void btnKhoa_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                ShowTable(catalog.List("Khoa"));
                grid.SelectionChanged -= MasterChanged;
                grid.SelectionChanged += MasterChanged;
            });
        }

        void MasterChanged(object s, EventArgs e)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("TenKhoa") || grid.Columns.Contains("MaSV"))
                return;
            string k = Convert.ToString(grid.CurrentRow.Cells["MaKhoa"].Value);
            txtKhoa.Text = k;
            txtTen.Text = Convert.ToString(grid.CurrentRow.Cells["TenKhoa"].Value);
            Run(() => detail.DataSource = catalog.List("SinhVien", "", k));
        }

        void SaveK(bool edit)
        {
            catalog.Catalog("Khoa", edit ? "edit" : "add", txtKhoa.Text, txtTen.Text, 0);
            ShowTable(catalog.List("Khoa"));
        }

        void btnKAdd_Click(object s, EventArgs e)
        {
            Run(() => SaveK(false));
        }

        void btnKEdit_Click(object s, EventArgs e)
        {
            Run(() => SaveK(true));
        }

        void btnKDel_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Xóa khoa " + txtKhoa.Text + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Run(() =>
                {
                    catalog.Catalog("Khoa", "delete", txtKhoa.Text, "", 0);
                    ShowTable(catalog.List("Khoa"));
                });
        }

        void btnHP_Click(object s, EventArgs e)
        {
            Run(() => ShowTable(catalog.List("HocPhan")));
        }

        void SaveHP(bool edit)
        {
            catalog.Catalog("HocPhan", edit ? "edit" : "add", txtHP.Text, txtTen.Text, int.Parse(txtTinChi.Text));
            ShowTable(catalog.List("HocPhan"));
        }

        void btnHPAdd_Click(object s, EventArgs e)
        {
            Run(() => SaveHP(false));
        }

        void btnHPEdit_Click(object s, EventArgs e)
        {
            Run(() => SaveHP(true));
        }

        void btnHPDel_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Xóa học phần?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Run(() =>
                {
                    catalog.Catalog("HocPhan", "delete", txtHP.Text, "", 0);
                    ShowTable(catalog.List("HocPhan"));
                });
        }

        void LoadDK()
        {
            detail.DataSource = catalog.List("DangKy", txtMa.Text);
        }

        void btnDK_Click(object s, EventArgs e)
        {
            Run(LoadDK);
        }

        void btnDKAdd_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                catalog.Enrollment(new Labs.DTO.DangKyDTO { MaSV = txtMa.Text, MaHP = txtHP.Text, HocKy = int.Parse(txtHK.Text), Diem = Num(txtDiem.Text) }, "add");
                LoadDK();
            });
        }

        void btnDKEdit_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                bus.BatchScores(new[] { new Labs.DTO.DangKyDTO { MaSV = txtMa.Text, MaHP = txtHP.Text, Diem = Num(txtDiem.Text) } });
                LoadDK();
            });
        }

        void btnDKDel_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Hủy đăng ký?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Run(() =>
                {
                    catalog.Enrollment(new Labs.DTO.DangKyDTO { MaSV = txtMa.Text, MaHP = txtHP.Text, HocKy = 1 }, "delete");
                    LoadDK();
                });
        }

        void btnCommit_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                bus.AddWithEnrollments(ReadStudent(), txtHP.Text.Split(','));
                ShowTable(bus.All());
                lblStatus.Text = "Commit: đã lưu sinh viên và đăng ký.";
            });
        }

        void btnRollback_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                var dto = ReadStudent();
                dto.MaSV = "TX" + DateTime.Now.ToString("HHmmssfff");
                dto.Email = null;
                bool failed = false;
                try
                {
                    bus.AddWithEnrollments(dto, new[] { "NET", "BAD_HP" });
                }
                catch (SqlException)
                {
                    failed = true;
                }

                int remain = bus.All().Rows.Cast<DataRow>().Count(r => Convert.ToString(r["MaSV"]) == dto.MaSV);
                lblStatus.Text = "Lỗi dự kiến: " + failed + "; sinh viên còn lại sau rollback: " + remain;
                if (!failed || remain != 0)
                    throw new Exception("Kiểm chứng rollback không đạt.");
            });
        }

        void btnMove_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                bus.Move(txtMa.Text, txtKhoa.Text);
                ShowTable(bus.All());
            });
        }

        void btnSafe_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Chuyển toàn bộ SV khoa nguồn (ô Mã khoa) sang khoa đích (ô Khoa đích) rồi xóa khoa nguồn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Run(() =>
                {
                    bus.DeleteDepartment(txtKhoa.Text, txtTarget.Text);
                    ShowTable(catalog.List("Khoa"));
                });
        }

        void btnBatch_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                using (var f = new Form
                {
                    Text = "Điểm hàng loạt: sửa lưới rồi Lưu tất cả",
                    Width = 650,
                    Height = 400
                }

                )
                {
                    var g = new DataGridView
                    {
                        Dock = DockStyle.Fill,
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    };
                    var t = catalog.List("DangKy", txtMa.Text);
                    g.DataSource = t;
                    g.Columns["MaSV"].ReadOnly = g.Columns["MaHP"].ReadOnly = true;
                    g.AllowUserToAddRows = false;
                    var b = new Button
                    {
                        Text = "Lưu tất cả",
                        Dock = DockStyle.Bottom
                    };
                    b.Click += (a, z) => Run(() =>
                    {
                        g.EndEdit();
                        bus.BatchScores(t.Rows.Cast<DataRow>().Select(r => new Labs.DTO.DangKyDTO { MaSV = (string)r["MaSV"], MaHP = (string)r["MaHP"], Diem = r.IsNull("Diem") ? (decimal? )null : Convert.ToDecimal(r["Diem"]) }));
                        f.Close();
                        LoadDK();
                    });
                    f.Controls.Add(g);
                    f.Controls.Add(b);
                    f.ShowDialog(this);
                }
            });
        }

        DataGridView detail = new DataGridView();
        void InitDetail()
        {
            grid.Height = 150;
            detail.SetBounds(18, grid.Bottom + 8, 1060, 150);
            detail.ReadOnly = true;
            detail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(detail);
            grid.SelectionChanged += (s, e) =>
            {
                if (grid.Columns.Contains("MaSV") && grid.CurrentRow != null)
                    Run(LoadDK);
            };
        }
    }
}
