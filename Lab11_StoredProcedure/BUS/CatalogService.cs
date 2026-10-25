using System;
using System.Linq;
using System.Data;
using System.Collections.Generic;
using System.Globalization;
using Labs.DTO;
using Labs.DAL;

namespace Labs.BUS
{
    public class CatalogService
    {
        readonly CatalogRepository dal = new CatalogRepository();
        readonly UserSession user;
        public CatalogService(UserSession session)
        {
            if (session == null)
                throw new BusinessException("Cần đăng nhập.");
            user = session;
        }

        public DataTable List(string entity, string keyword = "", string khoa = "", decimal min = 0, decimal max = 10)
        {
            if (min < 0 || max > 10 || min > max)
                throw new BusinessException("Khoảng điểm từ 0 đến 10, min không lớn hơn max.");
            return dal.List(entity, keyword, khoa, min, max);
        }

        public void SaveStudent(SinhVienDTO s, bool edit)
        {
            AuthenticationService.DemandAdmin(user);
            var valid = SinhVienValidator.Validate(s);
            if (!valid.IsValid)
                throw new BusinessException(string.Join(Environment.NewLine, valid.Errors));
            dal.SaveStudent(s, edit, user.Name);
        }

        public void DeleteStudent(string ma)
        {
            AuthenticationService.DemandAdmin(user);
            dal.DeleteStudent(ma, user.Name);
        }

        public void Catalog(string kind, string action, string ma, string ten, int credits)
        {
            AuthenticationService.DemandAdmin(user);
            if (string.IsNullOrWhiteSpace(ma) || ma.Length > 10)
                throw new BusinessException("Mã danh mục bắt buộc, tối đa 10 ký tự.");
            if (action != "delete" && (string.IsNullOrWhiteSpace(ten) || ten.Length > (kind == "Khoa" ? 100 : 120)))
                throw new BusinessException("Tên danh mục không hợp lệ.");
            if (kind == "HocPhan" && action != "delete" && (credits < 1 || credits > 6))
                throw new BusinessException("Số tín chỉ từ 1 đến 6.");
            dal.Catalog(kind, action, ma, ten, credits, user.Name);
        }

        public void Enrollment(DangKyDTO d, string action)
        {
            AuthenticationService.DemandAdmin(user);
            if (string.IsNullOrWhiteSpace(d.MaSV) || string.IsNullOrWhiteSpace(d.MaHP) || d.HocKy < 1 || d.HocKy > 3 || d.Diem < 0 || d.Diem > 10)
                throw new BusinessException("Đăng ký thiếu mã hoặc sai học kỳ/điểm.");
            dal.Enrollment(d, action, user.Name);
        }

        public void Register(SinhVienDTO s, string hps)
        {
            AuthenticationService.DemandAdmin(user);
            var v = SinhVienValidator.Validate(s);
            if (!v.IsValid)
                throw new BusinessException(string.Join("; ", v.Errors));
            var list = hps.Split(',').Select(x => x.Trim()).ToList();
            if (list.Any(string.IsNullOrWhiteSpace) || list.Distinct().Count() != list.Count)
                throw new BusinessException("Danh sách học phần rỗng hoặc trùng.");
            dal.Register(s, list, user.Name);
        }

        public DataTable Dashboard()
        {
            return dal.Statistics();
        }

        public DataTable Ranking()
        {
            return dal.Ranking();
        }

        public DataTable Classifications()
        {
            return dal.Classifications();
        }

        public DataTable Audit()
        {
            AuthenticationService.DemandAdmin(user);
            return dal.AuditList();
        }

        public List<string> ImportExcel(string path, bool save)
        {
            AuthenticationService.DemandAdmin(user);
            var t = ExcelService.Import(path);
            var expected = new[]
            {
                "MaSV",
                "HoTen",
                "NgaySinh",
                "GioiTinh",
                "MaKhoa",
                "DiemTB",
                "Email"
            };
            if (expected.Any(c => !t.Columns.Contains(c)))
                throw new BusinessException("Excel cần các cột " + string.Join(",", expected));
            var rows = new List<SinhVienDTO>();
            var errors = new List<string>();
            var keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int row = 1;
            foreach (DataRow r in t.Rows)
            {
                row++;
                try
                {
                    string date = Convert.ToString(r["NgaySinh"]);
                    DateTime dob;
                    double oa;
                    if (double.TryParse(date, NumberStyles.Float, CultureInfo.InvariantCulture, out oa))
                        dob = DateTime.FromOADate(oa);
                    else
                        dob = DateTime.ParseExact(date, new[] { "dd/MM/yyyy", "yyyy-MM-dd" }, CultureInfo.InvariantCulture, DateTimeStyles.None);
                    string sex = Convert.ToString(r["GioiTinh"]);
                    if (!new[]
                    {
                        "True",
                        "False",
                        "1",
                        "0",
                        "Nam",
                        "Nữ"
                    }.Contains(sex))
                        throw new FormatException("Giới tính True/False, 1/0 hoặc Nam/Nữ.");
                    var s = new SinhVienDTO
                    {
                        MaSV = Convert.ToString(r["MaSV"]).Trim(),
                        HoTen = Convert.ToString(r["HoTen"]).Trim(),
                        NgaySinh = dob,
                        GioiTinh = sex == "True" || sex == "1" || sex == "Nam",
                        MaKhoa = Convert.ToString(r["MaKhoa"]),
                        DiemTB = decimal.Parse(Convert.ToString(r["DiemTB"]), CultureInfo.InvariantCulture),
                        Email = Convert.ToString(r["Email"])
                    };
                    var result = SinhVienValidator.Validate(s);
                    if (!keys.Add(s.MaSV))
                        result.Errors.Add("Mã trùng trong tệp.");
                    if (!result.IsValid)
                        errors.Add("Dòng " + row + ": " + string.Join("; ", result.Errors));
                    else
                        rows.Add(s);
                }
                catch (Exception e)
                {
                    errors.Add("Dòng " + row + ": " + e.Message);
                }
            }

            if (errors.Count == 0 && save)
                dal.Import(rows, user.Name);
            return errors;
        }
    }
}
