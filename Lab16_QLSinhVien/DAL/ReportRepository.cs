using System;
using System.Data;
using System.Data.SqlClient;

namespace Labs.DAL
{
    public static class ReportRepository
    {
        public static DataTable Get(string type, string khoa, decimal min, decimal max, int top, int semester)
        {
            if (type == "SinhVien" || type == "SinhVienNhom" || type == "Top")
                return Named(SqlHelper.Table("SELECT TOP(@top) * FROM dbo.vw_BaoCaoSinhVien WHERE (@k='' OR MaKhoa=@k)AND DiemTB BETWEEN @min AND @max ORDER BY " + (type == "Top" ? "DiemTB DESC,MaSV" : "TenKhoa,HoTen,MaSV"), SqlHelper.P("@top", SqlDbType.Int, type == "Top" ? top : int.MaxValue), SqlHelper.P("@k", SqlDbType.VarChar, khoa, 10), SqlHelper.P("@min", SqlDbType.Decimal, min), SqlHelper.P("@max", SqlDbType.Decimal, max)), "SinhVienReport");
            if (type == "Khoa")
                return Named(SqlHelper.Table("SELECT k.MaKhoa,k.TenKhoa,COUNT(s.MaSV) SoSinhVien FROM dbo.Khoa k LEFT JOIN dbo.SinhVien s ON k.MaKhoa=s.MaKhoa AND s.IsActive=1 GROUP BY k.MaKhoa,k.TenKhoa"), "KhoaReport");
            if (type == "HocPhan")
                return Named(SqlHelper.Table("SELECT MaHP,TenHP,SoTinChi FROM dbo.HocPhan ORDER BY TenHP"), "HocPhanReport");
            if (type == "ThongKe")
                return Named(SqlHelper.Table("SELECT k.TenKhoa,COUNT(s.MaSV) SoSinhVien,AVG(s.DiemTB) DiemTrungBinh,MIN(s.DiemTB) DiemThapNhat,MAX(s.DiemTB) DiemCaoNhat FROM dbo.Khoa k LEFT JOIN dbo.SinhVien s ON k.MaKhoa=s.MaKhoa AND s.IsActive=1 GROUP BY k.TenKhoa"), "ThongKeReport");
            if (type == "DangKy")
                return Named(SqlHelper.Table("SELECT d.HocKy,h.MaHP,h.TenHP,COUNT(*) SoDangKy,AVG(d.Diem) DiemTrungBinh FROM dbo.DangKy d JOIN dbo.HocPhan h ON d.MaHP=h.MaHP WHERE d.HocKy=@hk GROUP BY d.HocKy,h.MaHP,h.TenHP ORDER BY d.HocKy,h.TenHP", SqlHelper.P("@hk", SqlDbType.Int, semester)), "DangKyReport");
            if (type == "BieuDo")
                return Named(SqlHelper.Table("SELECT k.MaKhoa,k.TenKhoa,COUNT(s.MaSV) SoSinhVien FROM dbo.Khoa k LEFT JOIN dbo.SinhVien s ON k.MaKhoa=s.MaKhoa AND s.IsActive=1 GROUP BY k.MaKhoa,k.TenKhoa"), "KhoaReport");
            throw new ArgumentException("Loại báo cáo không hợp lệ.");
        }

        static DataTable Named(DataTable t, string name)
        {
            t.TableName = name;
            return t;
        }
    }
}
