using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Labs.DAL;
using Labs.DTO;
using Labs.BUS;

namespace Labs
{
    internal static class SqlTests
    {
        public static int Run(string path)
        {
            var lines = new List<string>();
            string ma = "ZT" + DateTime.Now.ToString("HHmmssfff");
            var bus = new SinhVienBUS();
            Action<string, bool> check = (n, v) =>
            {
                lines.Add((v ? "PASS " : "FAIL ") + n);
                if (!v)
                    throw new Exception(n);
            };
            Func<Action, bool> reject = a =>
            {
                try
                {
                    a();
                    return false;
                }
                catch (SqlException)
                {
                    return true;
                }
                catch (BusinessException)
                {
                    return true;
                }
            };
            var sv = new SinhVienDTO
            {
                MaSV = ma,
                HoTen = "Kiểm thử Nguyễn, An",
                NgaySinh = new DateTime(2005, 5, 12),
                GioiTinh = true,
                MaKhoa = "CNTT",
                DiemTB = 8.2m,
                Email = ma + "@test.local"
            };
            try
            {
                using (var c = DbConnectionFactory.Create())
                {
                    c.Open();
                    check("Kết nối SQL thật", c.State == ConnectionState.Open && c.Database == "QLSinhVien");
                }

                check("Tối thiểu 24 sinh viên", Convert.ToInt32(SqlHelper.Scalar("SELECT COUNT(*) FROM dbo.SinhVien")) >= 24);
                check("3 khoa 5 học phần", Convert.ToInt32(SqlHelper.Scalar("SELECT COUNT(*) FROM dbo.Khoa")) >= 3 && Convert.ToInt32(SqlHelper.Scalar("SELECT COUNT(*) FROM dbo.HocPhan")) >= 5);
                bus.Save(sv, false);
                check("SP thêm dữ liệu Unicode", Convert.ToString(SqlHelper.Scalar("SELECT HoTen FROM dbo.SinhVien WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, ma, 15))) == sv.HoTen);
                check("Trùng mã bị từ chối", reject(() => bus.Save(sv, false)));
                sv.DiemTB = 11;
                check("BUS chặn điểm 11", reject(() => bus.Save(sv, true)));
                sv.DiemTB = 8.2m;
                check("SQL CHECK điểm", reject(() => SqlHelper.Execute("UPDATE dbo.SinhVien SET DiemTB=-1 WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, ma, 15))));
                check("SQL khóa ngoại khoa", reject(() => SqlHelper.Execute("UPDATE dbo.SinhVien SET MaKhoa='BAD' WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, ma, 15))));
                var r = SqlHelper.Table("SELECT RowVersion FROM dbo.SinhVien WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, ma, 15));
                sv.Version = (byte[])r.Rows[0][0];
                bus.Save(sv, true);
                check("Phát hiện RowVersion cũ", reject(() => bus.Save(sv, true)));
                sv.Version = null;
                string txma = ma + "T";
                sv.MaSV = txma;
                sv.Email = null;
                check("Lỗi học phần làm rollback", reject(() => bus.AddWithEnrollments(sv, new[] { "NET", "BAD_HP" })));
                check("Không có sinh viên dở dang", Convert.ToInt32(SqlHelper.Scalar("SELECT COUNT(*) FROM dbo.SinhVien WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, txma, 15))) == 0);
                bus.AddWithEnrollments(sv, new[] { "NET", "SQL" });
                check("Commit sinh viên và 2 đăng ký", Convert.ToInt32(SqlHelper.Scalar("SELECT COUNT(*) FROM dbo.DangKy WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, txma, 15))) == 2);
                check("DEFAULT ngày đăng ký", SqlHelper.Scalar("SELECT MIN(NgayDangKy) FROM dbo.DangKy WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, txma, 15)) != DBNull.Value);
                check("CHECK học kỳ", reject(() => SqlHelper.Execute("UPDATE dbo.DangKy SET HocKy=4 WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, txma, 15))));
                bus.BatchScores(new[] { new DangKyDTO { MaSV = txma, MaHP = "NET", Diem = 7 }, new DangKyDTO { MaSV = txma, MaHP = "SQL", Diem = 8 } });
                check("Batch commit", Convert.ToDecimal(SqlHelper.Scalar("SELECT SUM(Diem) FROM dbo.DangKy WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, txma, 15))) == 15);
                check("Batch lỗi hoàn tác", reject(() => bus.BatchScores(new[] { new DangKyDTO { MaSV = txma, MaHP = "NET", Diem = 9 }, new DangKyDTO { MaSV = txma, MaHP = "SQL", Diem = 11 } })));
                check("Điểm cũ giữ nguyên sau rollback", Convert.ToDecimal(SqlHelper.Scalar("SELECT Diem FROM dbo.DangKy WHERE MaSV=@m AND MaHP='NET'", SqlHelper.P("@m", SqlDbType.VarChar, txma, 15))) == 7);
                bus.Move(txma, "KT");
                check("Chuyển khoa và lịch sử", Convert.ToInt32(SqlHelper.Scalar("SELECT COUNT(*) FROM dbo.LichSuChuyenKhoa WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, txma, 15))) == 1);
                var duplicate = new SinhVienDTO
                {
                    MaSV = ma + "E",
                    HoTen = "Trùng email",
                    NgaySinh = sv.NgaySinh,
                    GioiTinh = true,
                    MaKhoa = "CNTT",
                    DiemTB = 5,
                    Email = ma + "@test.local"
                };
                check("UNIQUE email", reject(() => bus.Save(duplicate, false)));
                var filtered = SqlHelper.Procedure("dbo.sp_SinhVien_Tim", SqlHelper.P("@TuKhoa", SqlDbType.NVarChar, "Kiểm thử", 100), SqlHelper.P("@MaKhoa", SqlDbType.VarChar, "KT", 10));
                check("SP tìm tham số", filtered.Rows.Cast<DataRow>().Any(x => Convert.ToString(x["MaSV"]) == txma));
                var empty = SqlHelper.Scalar("SELECT MAX(DiemTB) FROM dbo.SinhVien WHERE MaKhoa=@k", SqlHelper.P("@k", SqlDbType.VarChar, "NO_KHOA", 10));
                check("Scalar NULL", empty == DBNull.Value);
                var inject = SqlHelper.Table("SELECT * FROM dbo.SinhVien WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, "' OR 1=1 --", 15));
                check("Tham số không SQL injection", inject.Rows.Count == 0);
                var t = SqlHelper.Table("SELECT * FROM dbo.SinhVien ORDER BY MaSV OFFSET 0 ROWS FETCH NEXT 10 ROWS ONLY");
                check("DataReader nạp DataTable", t.Columns.Contains("HoTen"));
                SqlHelper.Procedure("dbo.sp_SinhVien_Delete", SqlHelper.P("@MaSV", SqlDbType.VarChar, ma, 15));
                check("Xóa mềm", Convert.ToBoolean(SqlHelper.Scalar("SELECT IsActive FROM dbo.SinhVien WHERE MaSV=@m", SqlHelper.P("@m", SqlDbType.VarChar, ma, 15))) == false);
                using (var conn = DbConnectionFactory.Create())
                using (var cmd = new SqlCommand("dbo.sp_SinhVien_InsertOutput", conn))
                {
                    var outDto = new SinhVienDTO
                    {
                        MaSV = ma + "O",
                        HoTen = "Output test",
                        NgaySinh = sv.NgaySinh,
                        GioiTinh = true,
                        MaKhoa = "CNTT",
                        DiemTB = 7,
                        Email = null
                    };
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddRange(SinhVienDAL.Parameters(outDto));
                    var output = cmd.Parameters.Add("@Tong", SqlDbType.Int);
                    output.Direction = ParameterDirection.Output;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    check("SP OUTPUT tổng sinh viên", Convert.ToInt32(output.Value) >= 26);
                }

                using (var conn = DbConnectionFactory.Create())
                using (var adapter = new SqlDataAdapter("SELECT MaSV,HoTen FROM dbo.SinhVien WHERE MaSV=@m", conn))
                {
                    adapter.SelectCommand.Parameters.Add(SqlHelper.P("@m", SqlDbType.VarChar, ma, 15));
                    adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                    var local = new DataTable("SinhVien");
                    adapter.Fill(local);
                    check("DataAdapter Fill và khóa chính", local.Rows.Count == 1 && local.PrimaryKey.Length == 1);
                    local.Rows[0]["HoTen"] = "Tên cập nhật Adapter";
                    check("RowState Modified", local.Rows[0].RowState == DataRowState.Modified && local.GetChanges() != null);
                    local.RejectChanges();
                    check("RejectChanges hoàn tác cục bộ", local.Rows[0].RowState == DataRowState.Unchanged);
                    local.Rows[0]["HoTen"] = "Tên cập nhật Adapter";
                    using (var builder = new SqlCommandBuilder(adapter))
                        check("CommandBuilder Update SQL", adapter.Update(local) == 1);
                    check("Update gọi AcceptChanges", local.Rows[0].RowState == DataRowState.Unchanged);
                    var set = new DataSet("QLSinhVien");
                    set.Tables.Add(local);
                    string xml = Path.Combine(Path.GetDirectoryName(path), "DataSet_Mau.xml");
                    set.WriteXml(xml, XmlWriteMode.WriteSchema);
                    var readXml = new DataSet();
                    readXml.ReadXml(xml, XmlReadMode.ReadSchema);
                    check("XML đọc độc lập kết nối", readXml.Tables["SinhVien"].Rows.Count == 1);
                    var second = local.Clone();
                    second.ImportRow(local.Rows[0]);
                    second.Rows[0]["HoTen"] = "Nguồn 2";
                    local.Merge(second, false);
                    check("Merge trùng khóa ghi đè", local.Rows.Count == 1 && (string)local.Rows[0]["HoTen"] == "Nguồn 2");
                }

                lines.Add("Tất cả kiểm tra SQL đạt. Các mã ZT dùng riêng cho kiểm thử và được dọn trong finally.");
                return 0;
            }
            catch (Exception ex)
            {
                lines.Add("ERROR " + ex);
                return 1;
            }
            finally
            {
                try
                {
                    SqlHelper.Execute("DELETE dbo.DangKy WHERE MaSV LIKE @m;DELETE dbo.SinhVien WHERE MaSV LIKE @m;DELETE dbo.LichSuChuyenKhoa WHERE MaSV LIKE @m", SqlHelper.P("@m", SqlDbType.VarChar, ma + "%", 15));
                }
                catch (Exception e)
                {
                    lines.Add("CLEANUP ERROR " + e.GetType().Name);
                }

                Directory.CreateDirectory(Path.GetDirectoryName(path));
                File.WriteAllLines(path, lines, new System.Text.UTF8Encoding(true));
            }
        }
    }
}
