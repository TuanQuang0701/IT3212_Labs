using System;
using System.Linq;
using System.Collections.Generic;
using Labs.DTO;
using Labs.DAL;

namespace Labs.BUS
{
    public class SinhVienBUS
    {
        readonly SinhVienDAL dal;
        public SinhVienBUS(string file)
        {
            dal = new SinhVienDAL(file);
        }

        public List<SinhVien> GetAll()
        {
            return dal.GetAll();
        }

        public void Save(SinhVien sv, bool edit)
        {
            if (string.IsNullOrWhiteSpace(sv.MaSV) || string.IsNullOrWhiteSpace(sv.HoTen))
                throw new ArgumentException("Nhập mã và họ tên.");
            if (sv.DiemTB < 0 || sv.DiemTB > 10)
                throw new ArgumentException("Điểm phải trong [0,10].");
            if (sv.NgaySinh > DateTime.Today)
                throw new ArgumentException("Ngày sinh không được ở tương lai.");
            if (!new[]
            {
                "CNTT",
                "OTO",
                "KT"
            }.Contains(sv.MaKhoa))
                throw new ArgumentException("Khoa phải là CNTT, OTO hoặc KT.");
            sv.MaSV = sv.MaSV.Trim();
            sv.HoTen = sv.HoTen.Trim();
            if (sv.HoTen.Contains("\n") || sv.HoTen.Contains("\r"))
                throw new ArgumentException("Họ tên không chứa xuống dòng.");
            var ds = dal.GetAll();
            var i = ds.FindIndex(x => x.MaSV.Equals(sv.MaSV, StringComparison.OrdinalIgnoreCase));
            if (edit)
            {
                if (i < 0)
                    throw new ArgumentException("Không tìm thấy mã cần sửa.");
                ds[i] = sv;
            }
            else
            {
                if (i >= 0)
                    throw new ArgumentException("Trùng mã sinh viên.");
                ds.Add(sv);
            }

            dal.Save(ds);
        }

        public void ExportCsv(string path) { new SinhVienDAL(path).Save(dal.GetAll()); }
        public void Delete(string ma)
        {
            var ds = dal.GetAll();
            if (ds.RemoveAll(x => x.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase)) == 0)
                throw new ArgumentException("Không tìm thấy mã.");
            dal.Save(ds);
        }
    }

    public class SanPhamBUS
    {
        readonly SanPhamDAL dal = new SanPhamDAL();
        List<SanPham> data
        {
            get
            {
                return dal.Products;
            }
        }

        public List<SanPham> Get(string keyword, bool desc)
        {
            var q = data.Where(x => x.Ma.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0 || x.Ten.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
            return (desc ? q.OrderByDescending(x => x.ThanhTien) : q.OrderBy(x => x.ThanhTien)).ToList();
        }

        public List<string> Categories()
        {
            return new List<string>(dal.Categories);
        }

        public void AddCategory(string name)
        {
            name = name.Trim();
            if (name.Length == 0 || dal.Categories.Any(x => x.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Tên danh mục rỗng hoặc trùng.");
            dal.Categories.Add(name);
        }

        public void RenameCategory(string old, string name)
        {
            name = name.Trim();
            if (!dal.Categories.Contains(old))
                throw new ArgumentException("Không tìm thấy danh mục.");
            if (old == name)
                return;
            if (name.Length == 0 || dal.Categories.Any(x => x.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Tên danh mục rỗng hoặc trùng.");
            dal.Categories[dal.Categories.IndexOf(old)] = name;
            foreach (var x in data.Where(x => x.DanhMuc == old))
                x.DanhMuc = name;
        }

        public void DeleteCategory(string name)
        {
            data.RemoveAll(x => x.DanhMuc == name);
            dal.Categories.Remove(name);
        }

        public void RenameProduct(string ma, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên sản phẩm không rỗng.");
            var old = data.First(x => x.Ma == ma);
            old.Ten = name.Trim();
        }

        public decimal Total()
        {
            return data.Sum(x => x.ThanhTien);
        }

        public void Save(SanPham sp, bool edit)
        {
            if (string.IsNullOrWhiteSpace(sp.Ma) || string.IsNullOrWhiteSpace(sp.Ten) || string.IsNullOrWhiteSpace(sp.DanhMuc) || sp.DonGia < 0 || sp.SoLuong < 0)
                throw new ArgumentException("Sản phẩm thiếu thông tin hoặc giá/số lượng âm.");
            var old = data.Find(x => x.Ma.Equals(sp.Ma, StringComparison.OrdinalIgnoreCase));
            if (edit)
            {
                if (old == null)
                    throw new ArgumentException("Không có mã cần sửa.");
                data.Remove(old);
            }
            else if (old != null)
                throw new ArgumentException("Trùng mã sản phẩm.");
            if (!dal.Categories.Contains(sp.DanhMuc))
                dal.Categories.Add(sp.DanhMuc);
            data.Add(sp);
        }

        public void Delete(string ma)
        {
            if (data.RemoveAll(x => x.Ma == ma) == 0)
                throw new ArgumentException("Không tìm thấy sản phẩm.");
        }
    }
}
