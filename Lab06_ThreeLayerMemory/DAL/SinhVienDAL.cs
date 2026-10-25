using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Globalization;
using Labs.DTO;

namespace Labs.DAL
{
    public class SinhVienDAL
    {
        readonly string path;
        List<SinhVien> data;
        public SinhVienDAL(string file)
        {
            path = file;
            data = File.Exists(path) ? Read() : Seed();
        }

        public List<SinhVien> GetAll()
        {
            return data.Select(x => new SinhVien { MaSV = x.MaSV, HoTen = x.HoTen, NgaySinh = x.NgaySinh, MaKhoa = x.MaKhoa, DiemTB = x.DiemTB }).ToList();
        }

        public void Save(List<SinhVien> ds)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".tmp";
            File.WriteAllLines(temp, new[] { "MaSV,HoTen,NgaySinh,MaKhoa,DiemTB" }.Concat(ds.Select(x => string.Join(",", Q(x.MaSV), Q(x.HoTen), x.NgaySinh.ToString("yyyy-MM-dd"), Q(x.MaKhoa), x.DiemTB.ToString(CultureInfo.InvariantCulture)))), new UTF8Encoding(true));
            File.Copy(temp, path, true);
            File.Delete(temp);
            data = ds;
        }

        static string Q(string s)
        {
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        public static List<string> Parse(string s)
        {
            var r = new List<string>();
            var b = new StringBuilder();
            bool q = false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '"')
                {
                    if (q && i + 1 < s.Length && s[i + 1] == '"')
                    {
                        b.Append(c);
                        i++;
                    }
                    else
                        q = !q;
                }
                else if (c == ',' && !q)
                {
                    r.Add(b.ToString());
                    b.Clear();
                }
                else
                    b.Append(c);
            }

            if (q)
                throw new FormatException("CSV chưa đóng dấu ngoặc kép.");
            r.Add(b.ToString());
            return r;
        }

        List<SinhVien> Read()
        {
            return File.ReadAllLines(path, Encoding.UTF8).Skip(1).Where(x => x.Length > 0).Select(x =>
            {
                var a = Parse(x);
                if (a.Count != 5)
                    throw new FormatException("CSV sai số cột.");
                return new SinhVien
                {
                    MaSV = a[0],
                    HoTen = a[1],
                    NgaySinh = DateTime.ParseExact(a[2], "yyyy-MM-dd", CultureInfo.InvariantCulture),
                    MaKhoa = a[3],
                    DiemTB = decimal.Parse(a[4], CultureInfo.InvariantCulture)
                };
            }).ToList();
        }

        static List<SinhVien> Seed()
        {
            var r = new List<SinhVien>();
            var names = new[]
            {
                "Nguyễn An",
                "Trần Bình",
                "Lê Chi",
                "Phạm Dũng",
                "Hoàng Hà",
                "Vũ Linh",
                "Đỗ Minh",
                "Bùi Nam",
                "Tạ Vinh"
            };
            for (int i = 0; i < 9; i++)
                r.Add(new SinhVien { MaSV = "SV" + (i + 1).ToString("00"), HoTen = names[i], NgaySinh = new DateTime(2005, 1 + i, 12), MaKhoa = new[] { "CNTT", "OTO", "KT" }[i / 3], DiemTB = 5 + i * .5m });
            return r;
        }
    }
}
