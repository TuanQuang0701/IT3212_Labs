using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Labs.BUS;
using Labs.DTO;

namespace Labs
{
    internal static class KiemThu
    {
        static readonly List<string> results = new List<string>();
        static void Check(string name, bool ok)
        {
            results.Add((ok ? "PASS " : "FAIL ") + name);
            if (!ok)
                throw new Exception(name);
        }

        static bool Reject(Action action)
        {
            try
            {
                action();
                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        }

        internal static int Run(string output)
        {
            string dir = Path.Combine(Path.GetTempPath(), "IT3212_Lab06_" + Guid.NewGuid());
            Directory.CreateDirectory(dir);
            try
            {
                string file = Path.Combine(dir, "sinhvien.csv");
                var bus = new SinhVienBUS(file);
                Check("9 sinh viên mẫu", bus.GetAll().Count == 9);
                Check("3 khoa mỗi khoa 3 sinh viên", bus.GetAll().GroupBy(x => x.MaKhoa).Count() == 3 && bus.GetAll().GroupBy(x => x.MaKhoa).All(x => x.Count() == 3));
                var dto = new SinhVien
                {
                    MaSV = "TEST",
                    HoTen = "Nguyễn, \"An\"",
                    NgaySinh = new DateTime(2005, 1, 1),
                    MaKhoa = "CNTT",
                    DiemTB = 8.2m
                };
                bus.Save(dto, false);
                Check("Thêm và lưu CSV", File.Exists(file) && bus.GetAll().Count == 10);
                Check("CSV tiếng Việt dấu phẩy và ngoặc kép", new SinhVienBUS(file).GetAll().Last().HoTen == dto.HoTen);
                Check("Chặn trùng mã không phân biệt hoa thường", Reject(() => bus.Save(new SinhVien { MaSV = "test", HoTen = "A", MaKhoa = "KT", NgaySinh = dto.NgaySinh, DiemTB = 5 }, false)));
                dto.DiemTB = 11;
                Check("Chặn điểm trên 10", Reject(() => bus.Save(dto, true)));
                dto.DiemTB = -1;
                Check("Chặn điểm âm", Reject(() => bus.Save(dto, true)));
                dto.DiemTB = 0;
                bus.Save(dto, true);
                Check("Sửa điểm 0 hợp lệ", new SinhVienBUS(file).GetAll().Last().DiemTB == 0);
                dto.HoTen = " ";
                Check("Chặn họ tên rỗng", Reject(() => bus.Save(dto, true)));
                dto.HoTen = "An";
                dto.MaKhoa = "KHONGCO";
                Check("Chặn khoa không tồn tại", Reject(() => bus.Save(dto, true)));
                dto.MaKhoa = "CNTT";
                dto.NgaySinh = DateTime.Today.AddDays(1);
                Check("Chặn ngày sinh tương lai", Reject(() => bus.Save(dto, true)));
                bus.Delete("test");
                Check("Xóa lưu lại CSV", new SinhVienBUS(file).GetAll().Count == 9);
                Check("Xóa mã không tồn tại báo lỗi", Reject(() => bus.Delete("MISSING")));
                var products = new SanPhamBUS();
                Check("Tổng tồn kho mẫu", products.Total() == 1500000m);
                products.Save(new SanPham { Ma = "P10", Ten = "Sản phẩm thử", DanhMuc = "Thiết bị", DonGia = 100, SoLuong = 3 }, false);
                Check("Thêm sản phẩm và tính thành tiền", products.Get("P10", false).Single().ThanhTien == 300);
                Check("Tìm gần đúng tên", products.Get("phẩm thử", false).Count == 1);
                Check("Sắp xếp giảm dần", products.Get("", true).First().ThanhTien >= products.Get("", true).Last().ThanhTien);
                products.RenameCategory("Thiết bị", "Máy tính");
                Check("Đổi tên danh mục cập nhật sản phẩm", products.Get("P10", false).Single().DanhMuc == "Máy tính");
                products.RenameProduct("P10", "Tên mới");
                Check("Đổi tên node sản phẩm", products.Get("P10", false).Single().Ten == "Tên mới");
                Check("Chặn danh mục trùng", Reject(() => products.AddCategory("Máy tính")));
                products.DeleteCategory("Máy tính");
                Check("Xóa danh mục xóa các sản phẩm con", products.Get("", false).All(x => x.DanhMuc != "Máy tính"));
                Check("CSV parser ô rỗng", Labs.DAL.SinhVienDAL.Parse("a,,c")[1] == "");
                results.Add("Hoàn tất " + results.Count + " kiểm tra.");
                using (var form = new frmMain())
                {
                    form.Show();
                    System.Windows.Forms.Application.DoEvents();
                    Check("Designer đủ control", form.grid.Width > 900 && form.tree.Parent == form && form.list.Parent == form);
                    form.btnSP.PerformClick();
                    using (var bitmap = new System.Drawing.Bitmap(form.Width, form.Height))
                    {
                        form.DrawToBitmap(bitmap, new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height));
                        bitmap.Save(Path.Combine(Path.GetDirectoryName(output), "02_SanPham.png"));
                    }

                    form.Close();
                }

                File.WriteAllLines(output, results, new System.Text.UTF8Encoding(true));
                return 0;
            }
            catch (Exception ex)
            {
                results.Add("ERROR " + ex);
                File.WriteAllLines(output, results, new System.Text.UTF8Encoding(true));
                return 1;
            }
            finally
            {
                Directory.Delete(dir, true);
            }
        }
    }
}
