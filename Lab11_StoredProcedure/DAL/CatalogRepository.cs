using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Labs.DAL
{
    public class CatalogRepository
    {
        public DataTable List(string entity, string keyword = "", string khoa = "", decimal min = 0, decimal max = 10)
        {
            if (entity == "SinhVien")
                return SqlHelper.Table("SELECT s.*,k.TenKhoa FROM dbo.SinhVien s JOIN dbo.Khoa k ON s.MaKhoa=k.MaKhoa WHERE s.IsActive=1 AND (@q='' OR s.MaSV LIKE '%'+@q+'%' OR s.HoTen LIKE N'%'+@q+N'%')AND(@k='' OR s.MaKhoa=@k)AND s.DiemTB BETWEEN @min AND @max ORDER BY s.MaSV", SqlHelper.P("@q", SqlDbType.NVarChar, keyword, 100), SqlHelper.P("@k", SqlDbType.VarChar, khoa, 10), SqlHelper.P("@min", SqlDbType.Decimal, min), SqlHelper.P("@max", SqlDbType.Decimal, max));
            if (entity == "Khoa")
                return SqlHelper.Table("SELECT * FROM dbo.Khoa ORDER BY MaKhoa");
            if (entity == "HocPhan")
                return SqlHelper.Table("SELECT * FROM dbo.HocPhan ORDER BY TenHP");
            if (entity == "DangKy")
                return SqlHelper.Table("SELECT d.*,s.HoTen,h.TenHP FROM dbo.DangKy d JOIN dbo.SinhVien s ON d.MaSV=s.MaSV JOIN dbo.HocPhan h ON d.MaHP=h.MaHP WHERE @q='' OR d.MaSV=@q ORDER BY d.MaSV,d.HocKy,h.TenHP", SqlHelper.P("@q", SqlDbType.VarChar, keyword, 15));
            throw new ArgumentException("Danh mục không hợp lệ.");
        }

        public DataTable Statistics()
        {
            return SqlHelper.Table("SELECT k.TenKhoa,COUNT(s.MaSV) SoSinhVien,AVG(s.DiemTB) DiemTB,MAX(s.DiemTB) CaoNhat FROM dbo.Khoa k LEFT JOIN dbo.SinhVien s ON k.MaKhoa=s.MaKhoa AND s.IsActive=1 GROUP BY k.TenKhoa");
        }

        public DataTable Ranking()
        {
            return SqlHelper.Table("SELECT TOP 10 MaSV,HoTen,DiemTB FROM dbo.SinhVien WHERE IsActive=1 ORDER BY DiemTB DESC,MaSV");
        }

        public DataTable Classifications()
        {
            return SqlHelper.Table("SELECT CASE WHEN DiemTB>=9 THEN N'Xuất sắc' WHEN DiemTB>=8 THEN N'Giỏi' WHEN DiemTB>=6.5 THEN N'Khá' WHEN DiemTB>=5 THEN N'Trung bình' ELSE N'Yếu' END XepLoai,COUNT(*) SoLuong FROM dbo.SinhVien WHERE IsActive=1 GROUP BY CASE WHEN DiemTB>=9 THEN N'Xuất sắc' WHEN DiemTB>=8 THEN N'Giỏi' WHEN DiemTB>=6.5 THEN N'Khá' WHEN DiemTB>=5 THEN N'Trung bình' ELSE N'Yếu' END");
        }

        public static void Audit(string user, string action, string entity, string data, SqlConnection c, SqlTransaction tx)
        {
            using (var cmd = new SqlCommand("INSERT dbo.AuditLog(NguoiDung,ThaoTac,DoiTuong,ChiTiet)VALUES(@u,@a,@e,@d)", c, tx))
            {
                cmd.Parameters.AddRange(new[] { SqlHelper.P("@u", SqlDbType.NVarChar, user, 100), SqlHelper.P("@a", SqlDbType.NVarChar, action, 100), SqlHelper.P("@e", SqlDbType.NVarChar, entity, 100), SqlHelper.P("@d", SqlDbType.NVarChar, data, 1000) });
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable AuditList()
        {
            return SqlHelper.Table("SELECT TOP 200 * FROM dbo.AuditLog ORDER BY Id DESC");
        }

        public void SaveStudent(Labs.DTO.SinhVienDTO dto, bool edit, string user)
        {
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        new SinhVienDAL().Save(dto, edit, c, tx);
                        Audit(user, edit ? "Sửa" : "Thêm", "SinhVien", dto.MaSV + "; " + dto.HoTen, c, tx);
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

        public void Catalog(string kind, string action, string ma, string ten, int credits, string user)
        {
            string sql;
            SqlParameter[] ps;
            if (kind == "Khoa")
            {
                if (action == "delete")
                {
                    sql = "dbo.sp_Khoa_Delete";
                    ps = new[]
                    {
                        SqlHelper.P("@MaKhoa", SqlDbType.VarChar, ma, 10)
                    };
                }
                else
                {
                    sql = "dbo.sp_Khoa_Save";
                    ps = new[]
                    {
                        SqlHelper.P("@MaKhoa", SqlDbType.VarChar, ma, 10),
                        SqlHelper.P("@TenKhoa", SqlDbType.NVarChar, ten, 100),
                        SqlHelper.P("@Edit", SqlDbType.Bit, action == "edit")
                    };
                }
            }
            else if (kind == "HocPhan")
            {
                sql = action == "delete" ? "DELETE dbo.HocPhan WHERE MaHP=@m" : action == "edit" ? "UPDATE dbo.HocPhan SET TenHP=@t,SoTinChi=@tc WHERE MaHP=@m" : "INSERT dbo.HocPhan VALUES(@m,@t,@tc)";
                ps = new[]
                {
                    SqlHelper.P("@m", SqlDbType.VarChar, ma, 10),
                    SqlHelper.P("@t", SqlDbType.NVarChar, ten, 120),
                    SqlHelper.P("@tc", SqlDbType.Int, credits)
                };
            }
            else
                throw new ArgumentException("Danh mục không hợp lệ.");
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand(sql, c, tx))
                        {
                            if (kind == "Khoa")
                                cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddRange(ps);
                            var rows = cmd.ExecuteNonQuery();
                            if (kind == "HocPhan" && rows == 0)
                                throw new ArgumentException("Không tìm thấy mã.");
                        }

                        Audit(user, action, kind, ma + "; " + ten, c, tx);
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

        public void DeleteStudent(string ma, string user)
        {
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand("dbo.sp_SinhVien_Delete", c, tx))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.Add(SqlHelper.P("@MaSV", SqlDbType.VarChar, ma, 15));
                            cmd.ExecuteNonQuery();
                        }

                        Audit(user, "Xóa mềm", "SinhVien", ma, c, tx);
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

        public void Enrollment(Labs.DTO.DangKyDTO d, string action, string user)
        {
            string sql = action == "delete" ? "DELETE dbo.DangKy WHERE MaSV=@m AND MaHP=@h" : action == "edit" ? "UPDATE dbo.DangKy SET Diem=@d,HocKy=@k WHERE MaSV=@m AND MaHP=@h" : "INSERT dbo.DangKy(MaSV,MaHP,HocKy,Diem)VALUES(@m,@h,@k,@d)";
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        using (var cmd = new SqlCommand(sql, c, tx))
                        {
                            cmd.Parameters.AddRange(new[] { SqlHelper.P("@m", SqlDbType.VarChar, d.MaSV, 15), SqlHelper.P("@h", SqlDbType.VarChar, d.MaHP, 10), SqlHelper.P("@k", SqlDbType.Int, d.HocKy), SqlHelper.P("@d", SqlDbType.Decimal, d.Diem.HasValue ? (object)d.Diem.Value : null) });
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new ArgumentException("Không tìm thấy đăng ký.");
                        }

                        Audit(user, action, "DangKy", d.MaSV + "/" + d.MaHP, c, tx);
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

        public void Register(Labs.DTO.SinhVienDTO s, IEnumerable<string> hps, string user)
        {
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        var dal = new SinhVienDAL();
                        dal.Save(s, false, c, tx);
                        foreach (var hp in hps)
                            dal.InsertEnrollment(s.MaSV, hp.Trim(), 1, null, c, tx);
                        Audit(user, "Đăng ký ban đầu", "SinhVien+DangKy", s.MaSV, c, tx);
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

        public void Import(IEnumerable<Labs.DTO.SinhVienDTO> students, string user)
        {
            using (var c = DbConnectionFactory.Create())
            {
                c.Open();
                using (var tx = c.BeginTransaction())
                {
                    try
                    {
                        var dal = new SinhVienDAL();
                        int count = 0;
                        foreach (var s in students)
                        {
                            dal.Save(s, false, c, tx);
                            count++;
                        }

                        Audit(user, "Nhập Excel", "SinhVien", count + " dòng", c, tx);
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
}
