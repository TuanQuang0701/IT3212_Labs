using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Configuration;
using Labs.DTO;
using Labs.BUS;

namespace Labs
{
    internal static class KiemThu
    {
        internal static int Run(string output)
        {
            var lines = new List<string>();
            Action<string, bool> check = (name, ok) =>
            {
                lines.Add((ok ? "PASS " : "FAIL ") + name);
                if (!ok)
                    throw new Exception(name);
            };
            string temp = Path.Combine(Path.GetDirectoryName(output), "lab15_" + Guid.NewGuid() + ".config");
            try
            {
                var sv = new SinhVienDTO
                {
                    MaSV = "SV01",
                    HoTen = "Nguyễn An",
                    NgaySinh = new DateTime(2005, 5, 12),
                    MaKhoa = "CNTT",
                    DiemTB = 8.2m,
                    Email = "an@example.com"
                };
                check("Sinh viên hợp lệ", SinhVienValidator.Validate(sv).IsValid);
                sv.MaSV = " ";
                sv.HoTen = "";
                sv.DiemTB = 11;
                sv.Email = "khong-hop-le";
                check("Trả nhiều lỗi cùng lúc", SinhVienValidator.Validate(sv).Errors.Count >= 4);
                sv.MaSV = "SV01";
                sv.HoTen = "Nguyễn An";
                sv.Email = null;
                sv.DiemTB = 0;
                check("Biên điểm 0", SinhVienValidator.Validate(sv).IsValid);
                sv.DiemTB = 10;
                check("Biên điểm 10", SinhVienValidator.Validate(sv).IsValid);
                sv.DiemTB = -1;
                check("Chặn điểm âm", !SinhVienValidator.Validate(sv).IsValid);
                sv.DiemTB = 8;
                sv.NgaySinh = DateTime.Today.AddYears(-15);
                check("Chặn tuổi dưới 16", !SinhVienValidator.Validate(sv).IsValid);
                sv.NgaySinh = DateTime.Today.AddYears(-16);
                check("Chấp nhận tuổi 16", SinhVienValidator.Validate(sv).IsValid);
                check("Tuổi trước sinh nhật", SinhVienValidator.Age(new DateTime(2005, 12, 20), new DateTime(2026, 10, 25)) == 20);
                check("Tuổi đúng sinh nhật", SinhVienValidator.Age(new DateTime(2005, 10, 25), new DateTime(2026, 10, 25)) == 21);
                check("BusinessException riêng", new BusinessException("Lỗi thử") is Exception);
                string marker = "LAB15_TEST_" + Guid.NewGuid();
                Logger.Write("INFO", marker);
                check("Ghi log UTF8", Directory.GetFiles(Logger.Folder, "*.log").Any(p => File.ReadAllText(p).Contains(marker)));
                string old = Path.Combine(Logger.Folder, "lab15-old-test.log");
                File.WriteAllText(old, "old");
                File.SetLastWriteTime(old, DateTime.Now.AddDays(-16));
                Logger.Write("INFO", "Kiểm tra hết hạn");
                check("Dọn log quá 14 ngày", !File.Exists(old));
                File.WriteAllText(temp, "<configuration><connectionStrings><add name=\"test\" connectionString=\"Data Source=test;Integrated Security=True\"/></connectionStrings></configuration>");
                var map = new ExeConfigurationFileMap
                {
                    ExeConfigFilename = temp
                };
                var config = ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);
                config.GetSection("connectionStrings").SectionInformation.ProtectSection("DataProtectionConfigurationProvider");
                config.Save(ConfigurationSaveMode.Modified);
                check("DPAPI ghi ciphertext", File.ReadAllText(temp).Contains("EncryptedData") && !File.ReadAllText(temp).Contains("Data Source=test"));
                var reopened = ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);
                check("Đọc lại DPAPI cùng người dùng", reopened.ConnectionStrings.ConnectionStrings["test"].ConnectionString.Contains("Data Source=test"));
                using (var form = new frmMain())
                {
                    form.Show();
                    System.Windows.Forms.Application.DoEvents();
                    form.btnValidate.PerformClick();
                    check("Form kiểm tra hợp lệ không SQL", form.grid.Rows.Count > 0 && form.lblStatus.Text.Contains("hợp lệ"));
                    form.btnConfig.PerformClick();
                    check("Form đọc cấu hình không SQL", form.grid.Rows.Count >= 5);
                    using (var bitmap = new System.Drawing.Bitmap(form.Width, form.Height))
                    {
                        form.DrawToBitmap(bitmap, new System.Drawing.Rectangle(0, 0, bitmap.Width, bitmap.Height));
                        bitmap.Save(Path.Combine(Path.GetDirectoryName(output), "02_CauHinh.png"));
                    }

                    form.Close();
                }

                lines.Add("Hoàn tất kiểm tra ngoại tuyến. SQL, Crystal và máy sạch chưa được kiểm chứng.");
                File.WriteAllLines(output, lines, new System.Text.UTF8Encoding(true));
                return 0;
            }
            catch (Exception e)
            {
                lines.Add("ERROR " + e);
                File.WriteAllLines(output, lines, new System.Text.UTF8Encoding(true));
                return 1;
            }
            finally
            {
                if (File.Exists(temp))
                    File.Delete(temp);
            }
        }
    }
}
