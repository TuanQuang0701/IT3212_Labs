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
            InitViews();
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

        Labs.BUS.SinhVienBUS bus = new Labs.BUS.SinhVienBUS(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IT3212", "Lab06", "sinhvien.csv"));
        Labs.BUS.SanPhamBUS products = new Labs.BUS.SanPhamBUS();
        bool sp = false, desc = false;
        BindingList<Labs.DTO.SinhVien> binding;
        void RefreshData()
        {
            if (sp)
            {
                grid.DataSource = products.Get(txtTim.Text, desc);
                tree.Nodes.Clear();
                list.Items.Clear();
                foreach (var cat in products.Categories())
                {
                    var root = tree.Nodes.Add(cat);
                    foreach (var product in products.Get("", false).Where(x => x.DanhMuc == cat))
                    {
                        var node = root.Nodes.Add(product.Ma + " - " + product.Ten);
                        node.Tag = product;
                    }
                }

                tree.ExpandAll();
                lblStatus.Text = "Tổng giá trị tồn kho: " + products.Total().ToString("N0");
                return;
            }

            binding = new BindingList<Labs.DTO.SinhVien>(bus.GetAll());
            grid.DataSource = binding;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Name == "MaSV")
                    col.HeaderText = "Mã sinh viên";
                if (col.Name == "HoTen")
                    col.HeaderText = "Họ và tên";
                if (col.Name == "MaKhoa")
                    col.HeaderText = "Khoa";
                if (col.Name == "NgaySinh")
                {
                    col.HeaderText = "Ngày sinh";
                    col.DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                if (col.Name == "DiemTB")
                {
                    col.HeaderText = "Điểm TB";
                    col.DefaultCellStyle.Format = "N2";
                }
            }

            tree.Nodes.Clear();
            list.Items.Clear();
            foreach (var group in binding.GroupBy(x => x.MaKhoa))
            {
                var n = tree.Nodes.Add(group.Key);
                foreach (var s in group)
                {
                    var c = n.Nodes.Add(s.MaSV + " - " + s.HoTen);
                    c.Tag = s;
                    var it = new ListViewItem(s.MaSV, s.DiemTB >= 5 ? 0 : 1);
                    it.SubItems.Add(s.HoTen);
                    it.SubItems.Add(s.MaKhoa);
                    it.SubItems.Add(s.DiemTB.ToString("N2"));
                    it.Tag = s;
                    list.Items.Add(it);
                }
            }

            tree.ExpandAll();
            lblStatus.Text = binding.Count + " sinh viên. CSV tự lưu sau mỗi thay đổi; dữ liệu được đọc lại khi mở.";
        }

        Labs.DTO.SinhVien ReadSV()
        {
            return new Labs.DTO.SinhVien
            {
                MaSV = txtMa.Text,
                HoTen = txtTen.Text,
                NgaySinh = DateTime.ParseExact(txtNgay.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture),
                MaKhoa = txtKhoa.Text,
                DiemTB = decimal.Parse(txtDiem.Text, System.Globalization.CultureInfo.InvariantCulture)
            };
        }

        Labs.DTO.SanPham ReadSP()
        {
            return new Labs.DTO.SanPham
            {
                Ma = txtMa.Text,
                Ten = txtTen.Text,
                DanhMuc = txtKhoa.Text,
                DonGia = decimal.Parse(txtDiem.Text, System.Globalization.CultureInfo.InvariantCulture),
                SoLuong = int.Parse(txtSL.Text)
            };
        }

        void btnSV_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                sp = false;
                RefreshData();
            });
        }

        void btnSP_Click(object s, EventArgs e)
        {
            sp = true;
            RefreshData();
        }

        void btnThem_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                if (sp)
                    products.Save(ReadSP(), false);
                else
                    bus.Save(ReadSV(), false);
                RefreshData();
            });
        }

        void btnSua_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                if (sp)
                    products.Save(ReadSP(), true);
                else
                    bus.Save(ReadSV(), true);
                RefreshData();
            });
        }

        void btnXoa_Click(object s, EventArgs e)
        {
            if (MessageBox.Show("Xóa mã " + txtMa.Text + "?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            Run(() =>
            {
                if (sp)
                    products.Delete(txtMa.Text);
                else
                    bus.Delete(txtMa.Text);
                RefreshData();
            });
        }

        void btnTim_Click(object s, EventArgs e)
        {
            desc = !desc;
            RefreshData();
        }

        void btnCSV_Click(object s, EventArgs e)
        {
            Run(() =>
            {
                using (var d = new SaveFileDialog
                {
                    Filter = "CSV|*.csv"
                }

                )
                    if (d.ShowDialog() == DialogResult.OK)
                    {
                        bus.ExportCsv(d.FileName);
                        lblStatus.Text = "Đã xuất CSV.";
                    }
            });
        }

        string Ask(string title, string value)
        {
            using (var f = new Form
            {
                Text = title,
                Width = 420,
                Height = 160,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false
            }

            )
            {
                var input = new TextBox
                {
                    Left = 20,
                    Top = 20,
                    Width = 360,
                    Text = value
                };
                var ok = new Button
                {
                    Left = 210,
                    Top = 60,
                    Text = "Đồng ý",
                    DialogResult = DialogResult.OK
                };
                var cancel = new Button
                {
                    Left = 300,
                    Top = 60,
                    Text = "Hủy",
                    DialogResult = DialogResult.Cancel
                };
                f.Controls.AddRange(new Control[] { input, ok, cancel });
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                return f.ShowDialog(this) == DialogResult.OK ? input.Text : null;
            }
        }

        void InitViews()
        {
            FormClosed += (s, e) =>
            {
                tree.Dispose();
                list.Dispose();
            };
            tree.AfterSelect += (s, e) =>
            {
                var sv = e.Node.Tag as Labs.DTO.SinhVien;
                if (sv != null)
                    lblStatus.Text = sv.MaSV + " - " + sv.HoTen + " - " + sv.DiemTB;
            };
            list.View = View.Details;
            list.FullRowSelect = true;
            foreach (var c in new[]
            {
                "Mã",
                "Họ tên",
                "Khoa",
                "Điểm"
            }

            )
                list.Columns.Add(c, 160);
            var images = new ImageList(components);
            images.Images.Add(SystemIcons.Information.ToBitmap());
            images.Images.Add(SystemIcons.Warning.ToBitmap());
            list.SmallImageList = images;
            var menu = new ContextMenuStrip(components);
            menu.Items.Add("Thêm danh mục", null, (s, e) =>
            {
                var name = Ask("Tên danh mục mới", "");
                if (name != null)
                    Run(() =>
                    {
                        products.AddCategory(name);
                        RefreshData();
                    });
            });
            menu.Items.Add("Thêm sản phẩm từ ô nhập", null, (s, e) => Run(() =>
            {
                if (tree.SelectedNode != null)
                {
                    var cat = tree.SelectedNode.Parent ?? tree.SelectedNode;
                    txtKhoa.Text = cat.Text;
                }

                products.Save(ReadSP(), false);
                RefreshData();
            }));
            menu.Items.Add("Đổi tên", null, (s, e) =>
            {
                var node = tree.SelectedNode;
                if (node == null)
                    return;
                var product = node.Tag as Labs.DTO.SanPham;
                var name = Ask("Tên mới", product == null ? node.Text : product.Ten);
                if (name != null)
                    Run(() =>
                    {
                        if (product == null)
                            products.RenameCategory(node.Text, name);
                        else
                            products.RenameProduct(product.Ma, name);
                        RefreshData();
                    });
            });
            menu.Items.Add("Xóa", null, (s, e) =>
            {
                var node = tree.SelectedNode;
                if (node == null)
                    return;
                if (MessageBox.Show("Xóa mục này? Xóa danh mục sẽ xóa cả sản phẩm bên trong.", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
                Run(() =>
                {
                    var product = node.Tag as Labs.DTO.SanPham;
                    if (product == null)
                        products.DeleteCategory(node.Text);
                    else
                        products.Delete(product.Ma);
                    RefreshData();
                });
            });
            menu.Opening += (s, e) => e.Cancel = !sp;
            tree.NodeMouseClick += (s, e) => tree.SelectedNode = e.Node;
            tree.ContextMenuStrip = menu;
            grid.SelectionChanged += (s, e) =>
            {
                if (grid.CurrentRow == null)
                    return;
                var sv = grid.CurrentRow.DataBoundItem as Labs.DTO.SinhVien;
                if (sv != null)
                {
                    txtMa.Text = sv.MaSV;
                    txtTen.Text = sv.HoTen;
                    txtNgay.Text = sv.NgaySinh.ToString("dd/MM/yyyy");
                    txtKhoa.Text = sv.MaKhoa;
                    txtDiem.Text = sv.DiemTB.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }

                var product = grid.CurrentRow.DataBoundItem as Labs.DTO.SanPham;
                if (product != null)
                {
                    txtMa.Text = product.Ma;
                    txtTen.Text = product.Ten;
                    txtKhoa.Text = product.DanhMuc;
                    txtDiem.Text = product.DonGia.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    txtSL.Text = product.SoLuong.ToString();
                }
            };
            RefreshData();
        }
    }
}
