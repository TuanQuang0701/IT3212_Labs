using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using Labs.DAL;

namespace Labs.BUS
{
    public sealed class UserSession
    {
        public string Name { get; internal set; }
        public string Role { get; internal set; }

        public bool IsAdmin
        {
            get
            {
                return Role == "Admin";
            }
        }
    }

    public static class AuthenticationService
    {
        static byte[] Hash(string password, byte[] salt)
        {
            using (var h = new Rfc2898DeriveBytes(password, salt, 120000, HashAlgorithmName.SHA256))
                return h.GetBytes(32);
        }

        public static void SeedDemo()
        {
            foreach (var user in new[]
            {
                new[]
                {
                    "admin",
                    "Admin@123",
                    "Admin"
                },
                new[]
                {
                    "viewer",
                    "Viewer@123",
                    "Viewer"
                }
            }

            )
            {
                if (Convert.ToInt32(SqlHelper.Scalar("SELECT COUNT(*) FROM dbo.TaiKhoan WHERE TenDangNhap=@u", SqlHelper.P("@u", SqlDbType.VarChar, user[0], 50))) > 0)
                    continue;
                byte[] salt = new byte[32];
                using (var rng = RandomNumberGenerator.Create())
                    rng.GetBytes(salt);
                SqlHelper.Execute("INSERT dbo.TaiKhoan VALUES(@u,@s,@h,@r)", SqlHelper.P("@u", SqlDbType.VarChar, user[0], 50), SqlHelper.P("@s", SqlDbType.VarBinary, salt, 32), SqlHelper.P("@h", SqlDbType.VarBinary, Hash(user[1], salt), 32), SqlHelper.P("@r", SqlDbType.VarChar, user[2], 20));
            }
        }

        public static UserSession Login(string username, string password)
        {
            var t = SqlHelper.Table("SELECT * FROM dbo.TaiKhoan WHERE TenDangNhap=@u", SqlHelper.P("@u", SqlDbType.VarChar, username.Trim(), 50));
            if (t.Rows.Count != 1)
                throw new BusinessException("Tên đăng nhập hoặc mật khẩu không đúng.");
            var r = t.Rows[0];
            var actual = Hash(password, (byte[])r["Salt"]);
            var expected = (byte[])r["PasswordHash"];
            int diff = actual.Length ^ expected.Length;
            for (int i = 0; i < Math.Min(actual.Length, expected.Length); i++)
                diff |= actual[i] ^ expected[i];
            if (diff != 0)
                throw new BusinessException("Tên đăng nhập hoặc mật khẩu không đúng.");
            return new UserSession
            {
                Name = (string)r["TenDangNhap"],
                Role = (string)r["VaiTro"]
            };
        }

        public static void DemandAdmin(UserSession user)
        {
            if (user == null || !user.IsAdmin)
                throw new BusinessException("Chỉ Admin được thay đổi dữ liệu.");
        }
    }
}
