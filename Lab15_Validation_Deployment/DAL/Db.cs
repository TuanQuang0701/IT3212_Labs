using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;

namespace Labs.DAL
{
    public static class DbConnectionFactory
    {
        public static SqlConnection Create()
        {
            var cs = ConfigurationManager.ConnectionStrings["QLSinhVien"];
            if (cs == null)
                throw new ConfigurationErrorsException("Thiếu connectionStrings/QLSinhVien trong App.config.");
            return new SqlConnection(cs.ConnectionString);
        }
    }

    public static class SqlHelper
    {
        public static SqlParameter P(string n, SqlDbType t, object v, int size = 0)
        {
            var p = size > 0 ? new SqlParameter(n, t, size) : new SqlParameter(n, t);
            p.Value = v ?? DBNull.Value;
            if (t == SqlDbType.Decimal)
            {
                p.Precision = 4;
                p.Scale = 2;
            }

            return p;
        }

        public static DataTable Table(string sql, params SqlParameter[] ps)
        {
            using (var c = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.AddRange(ps);
                c.Open();
                using (var r = cmd.ExecuteReader())
                {
                    var t = new DataTable();
                    t.Load(r);
                    return t;
                }
            }
        }

        public static object Scalar(string sql, params SqlParameter[] ps)
        {
            using (var c = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.AddRange(ps);
                c.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int Execute(string sql, params SqlParameter[] ps)
        {
            using (var c = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.AddRange(ps);
                c.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static DataTable Procedure(string name, params SqlParameter[] ps)
        {
            using (var c = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(name, c))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(ps);
                c.Open();
                using (var r = cmd.ExecuteReader())
                {
                    var t = new DataTable();
                    t.Load(r);
                    return t;
                }
            }
        }
    }

    public class SinhVienDAL
    {
        public static SqlParameter[] Parameters(Labs.DTO.SinhVienDTO s)
        {
            return new[]
            {
                SqlHelper.P("@MaSV", SqlDbType.VarChar, s.MaSV, 15),
                SqlHelper.P("@HoTen", SqlDbType.NVarChar, s.HoTen, 100),
                SqlHelper.P("@NgaySinh", SqlDbType.Date, s.NgaySinh),
                SqlHelper.P("@GioiTinh", SqlDbType.Bit, s.GioiTinh),
                SqlHelper.P("@MaKhoa", SqlDbType.VarChar, s.MaKhoa, 10),
                SqlHelper.P("@DiemTB", SqlDbType.Decimal, s.DiemTB),
                SqlHelper.P("@Email", SqlDbType.VarChar, string.IsNullOrWhiteSpace(s.Email) ? null : s.Email, 100)
            };
        }

        public DataTable All()
        {
            return SqlHelper.Table("SELECT * FROM dbo.SinhVien WHERE IsActive=1 ORDER BY MaSV");
        }

        public int Save(Labs.DTO.SinhVienDTO s, bool edit)
        {
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                return Save(s, edit, c, null);
            }
        }

        public int Save(Labs.DTO.SinhVienDTO s, bool edit, SqlConnection c, SqlTransaction tx)
        {
            using (var cmd = new SqlCommand(edit ? "dbo.sp_SinhVien_Update" : "dbo.sp_SinhVien_Insert", c, tx))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddRange(Parameters(s));
                if (edit)
                    cmd.Parameters.Add(SqlHelper.P("@Version", SqlDbType.Binary, s.Version, 8));
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void InsertEnrollment(string ma, string hp, int hk, decimal? diem, SqlConnection c, SqlTransaction tx)
        {
            using (var cmd = new SqlCommand("INSERT dbo.DangKy(MaSV,MaHP,HocKy,Diem)VALUES(@ma,@hp,@hk,@diem)", c, tx))
            {
                cmd.Parameters.AddRange(new[] { SqlHelper.P("@ma", SqlDbType.VarChar, ma, 15), SqlHelper.P("@hp", SqlDbType.VarChar, hp, 10), SqlHelper.P("@hk", SqlDbType.Int, hk), SqlHelper.P("@diem", SqlDbType.Decimal, diem.HasValue ? (object)diem.Value : null) });
                cmd.ExecuteNonQuery();
            }
        }
    }
}
