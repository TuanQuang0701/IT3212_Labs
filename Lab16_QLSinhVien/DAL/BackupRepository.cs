using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace Labs.DAL
{
    public static class BackupRepository
    {
        public static string Create()
        {
            string file = "QLSinhVien_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";
            using (var c = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand("DECLARE @dir nvarchar(4000)=CONVERT(nvarchar(4000),SERVERPROPERTY('InstanceDefaultBackupPath'));IF @dir IS NULL THROW 50020,N'Chưa xác định thư mục backup.',1;IF RIGHT(@dir,1)<>N'\\' SET @dir+=N'\\';DECLARE @path nvarchar(4000)=@dir+@file;BACKUP DATABASE QLSinhVien TO DISK=@path WITH CHECKSUM;RESTORE VERIFYONLY FROM DISK=@path WITH CHECKSUM;SELECT @path;", c))
            {
                cmd.CommandTimeout = 120;
                cmd.Parameters.Add(SqlHelper.P("@file", SqlDbType.NVarChar, file, 100));
                c.Open();
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }
    }
}
