using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Configuration;
using Labs.DAL;

namespace Labs.DTO
{
    public class SinhVienDTO
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public bool GioiTinh { get; set; }
        public string MaKhoa { get; set; }
        public decimal DiemTB { get; set; }
        public string Email { get; set; }
        public byte[] Version { get; set; }
    }

    public class KhoaDTO
    {
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
    }

    public class HocPhanDTO
    {
        public string MaHP { get; set; }
        public string TenHP { get; set; }
        public int SoTinChi { get; set; }
    }

    public class DangKyDTO
    {
        public string MaSV { get; set; }
        public string MaHP { get; set; }
        public int HocKy { get; set; }
        public decimal? Diem { get; set; }
    }
}

namespace Labs.BUS
{
    public class BusinessException : Exception
    {
        public BusinessException(string s) : base(s)
        {
        }
    }

    public class ValidationResult
    {
        public List<string> Errors { get; } = new List<string>();

        public bool IsValid
        {
            get
            {
                return Errors.Count == 0;
            }
        }
    }

    public static class SinhVienValidator
    {
        public static int Age(DateTime dob, DateTime today)
        {
            int n = today.Year - dob.Year;
            if (dob.Date > today.AddYears(-n))
                n--;
            return n;
        }

        public static ValidationResult Validate(Labs.DTO.SinhVienDTO s)
        {
            var r = new ValidationResult();
            if (string.IsNullOrWhiteSpace(s.MaSV) || s.MaSV.Trim().Length > 15)
                r.Errors.Add("Mã bắt buộc, tối đa 15 ký tự.");
            if (string.IsNullOrWhiteSpace(s.HoTen) || s.HoTen.Trim().Length > 100)
                r.Errors.Add("Họ tên bắt buộc, tối đa 100 ký tự.");
            if (Age(s.NgaySinh, DateTime.Today) < 16 || Age(s.NgaySinh, DateTime.Today) > 100)
                r.Errors.Add("Tuổi sinh viên phải từ 16 đến 100.");
            if (s.DiemTB < 0 || s.DiemTB > 10)
                r.Errors.Add("Điểm từ 0 đến 10.");
            if (string.IsNullOrWhiteSpace(s.MaKhoa))
                r.Errors.Add("Thiếu mã khoa.");
            if (!string.IsNullOrWhiteSpace(s.Email))
            {
                try
                {
                    var m = new System.Net.Mail.MailAddress(s.Email);
                    if (m.Address != s.Email || s.Email.Length > 100)
                        throw new Exception();
                }
                catch
                {
                    r.Errors.Add("Email không hợp lệ.");
                }
            }

            return r;
        }
    }

    public class SinhVienBUS
    {
        readonly SinhVienDAL dal = new SinhVienDAL();
        public DataTable All()
        {
            return dal.All();
        }

        public DataTable Search(string word, string khoa)
        {
            return SqlHelper.Procedure("dbo.sp_SinhVien_Tim", SqlHelper.P("@TuKhoa", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(word) ? null : word, 100), SqlHelper.P("@MaKhoa", SqlDbType.VarChar, string.IsNullOrWhiteSpace(khoa) ? null : khoa, 10));
        }

        public void Validate(Labs.DTO.SinhVienDTO s)
        {
            var r = SinhVienValidator.Validate(s);
            if (!r.IsValid)
                throw new BusinessException(string.Join(Environment.NewLine, r.Errors));
        }

        public int Save(Labs.DTO.SinhVienDTO s, bool edit)
        {
            Validate(s);
            return dal.Save(s, edit);
        }

        public void AddWithEnrollments(Labs.DTO.SinhVienDTO s, IEnumerable<string> hp)
        {
            Validate(s);
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        dal.Save(s, false, c, tx);
                        foreach (var h in hp)
                            dal.InsertEnrollment(s.MaSV, h, 1, null, c, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Move(string ma, string khoa)
        {
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand("DECLARE @old varchar(10);SELECT @old=MaKhoa FROM dbo.SinhVien WITH(UPDLOCK) WHERE MaSV=@ma;IF @old IS NULL THROW 50006,N'Không tìm thấy mã sinh viên.',1;UPDATE dbo.SinhVien SET MaKhoa=@k WHERE MaSV=@ma;INSERT dbo.LichSuChuyenKhoa(MaSV,MaKhoaCu,MaKhoaMoi)VALUES(@ma,@old,@k);", c, tx))
                        {
                            cmd.Parameters.AddRange(new[] { SqlHelper.P("@ma", SqlDbType.VarChar, ma, 15), SqlHelper.P("@k", SqlDbType.VarChar, khoa, 10) });
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void DeleteDepartment(string old, string target)
        {
            if (old == target || string.IsNullOrWhiteSpace(target))
                throw new BusinessException("Chọn khoa đích khác khoa cần xóa.");
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand("UPDATE dbo.SinhVien SET MaKhoa=@target WHERE MaKhoa=@old;DELETE dbo.Khoa WHERE MaKhoa=@old;", c, tx))
                        {
                            cmd.Parameters.AddRange(new[] { SqlHelper.P("@target", SqlDbType.VarChar, target, 10), SqlHelper.P("@old", SqlDbType.VarChar, old, 10) });
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void BatchScores(IEnumerable<Labs.DTO.DangKyDTO> ds)
        {
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        foreach (var d in ds)
                        {
                            if (d.Diem < 0 || d.Diem > 10)
                                throw new BusinessException("Điểm ngoài [0,10], hoàn tác toàn bộ.");
                            using (var cmd = new SqlCommand("UPDATE dbo.DangKy SET Diem=@d WHERE MaSV=@m AND MaHP=@h", c, tx))
                            {
                                cmd.Parameters.AddRange(new[] { SqlHelper.P("@d", SqlDbType.Decimal, d.Diem), SqlHelper.P("@m", SqlDbType.VarChar, d.MaSV, 15), SqlHelper.P("@h", SqlDbType.VarChar, d.MaHP, 10) });
                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new BusinessException("Không tìm thấy đăng ký.");
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }

    public static class Logger
    {
        static readonly object sync = new object ();
        public static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IT3212", "Logs");
        public static void Write(string level, string message, Exception e = null)
        {
            lock (sync)
            {
                Directory.CreateDirectory(Folder);
                foreach (var p in Directory.GetFiles(Folder, "*.log"))
                    if (File.GetLastWriteTime(p) < DateTime.Now.AddDays(-14))
                        File.Delete(p);
                var file = Path.Combine(Folder, DateTime.Today.ToString("yyyyMMdd") + ".log");
                if (File.Exists(file) && new FileInfo(file).Length > 1048576)
                    File.Move(file, file + "." + DateTime.Now.ToString("HHmmssfff") + ".log");
                File.AppendAllText(file, DateTime.Now.ToString("O") + " " + level + " " + message + " " + (e == null ? "" : e.GetType().Name + " " + e.StackTrace) + Environment.NewLine, Encoding.UTF8);
            }
        }
    }

    public static class ConfigurationService
    {
        public static void Protect()
        {
            var c = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var s = c.GetSection("connectionStrings");
            if (!s.SectionInformation.IsProtected)
            {
                s.SectionInformation.ProtectSection("DataProtectionConfigurationProvider");
                s.SectionInformation.ForceSave = true;
                c.Save(ConfigurationSaveMode.Modified);
            }
        }
    }
}
