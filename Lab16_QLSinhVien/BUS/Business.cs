using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Configuration;
using Labs.DAL;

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
