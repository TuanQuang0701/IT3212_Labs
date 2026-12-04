using System;
using System.Security.Cryptography;
using BepNhanh.DAL;
using BepNhanh.DTO;

namespace BepNhanh.BUS
{
    public sealed class TaiKhoanBUS
    {
        private readonly ITaiKhoanDAL data = new TaiKhoanDAL();

        internal static string Text(string value, int max, string label, bool required = true)
        {
            value = (value ?? "").Trim();
            if ((required && value.Length == 0) || value.Length > max)
                throw new InvalidOperationException(label + " không hợp lệ (tối đa " + max + " ký tự).");
            return value;
        }

        internal static void Require(TaiKhoan user, params string[] roles)
        {
            if (user==null || Array.IndexOf(roles,user.VaiTro)<0)
                throw new InvalidOperationException("Tài khoản không có quyền thực hiện.");
            if (!TaiKhoanDAL.IsActive(user)) throw new InvalidOperationException("Phiên đăng nhập không còn hiệu lực.");
            SqlStore.ActorId.Value = user.Id;
        }

        private static byte[] Hash(string password, byte[] salt)
        {
            using (var derive = new Rfc2898DeriveBytes(password,salt,120000,HashAlgorithmName.SHA256))
                return derive.GetBytes(32);
        }

        public TaiKhoan Login(string username, string password)
        {
            SqlStore.ActorId.Value = null;
            var row = data.Find(Text(username,40,"Tên đăng nhập"));
            if (row != null && (bool)row["HoatDong"] && (string)row["VaiTro"] != "DRIVER")
            {
                byte[] actual=Hash(password,(byte[])row["Salt"]), expected=(byte[])row["MatKhau"];
                int difference=0;
                for(int i=0;i<expected.Length;i++) difference |= actual[i]^expected[i];
                if (difference == 0)
                {
                    switch (row["TrangThaiHoSo"] as string)
                    {
                        case "PENDING": throw new InvalidOperationException("Hồ sơ nhà hàng đang chờ admin duyệt.");
                        case "REJECTED": throw new InvalidOperationException("Hồ sơ bị từ chối. Lý do: " + (string)row["LyDo"]);
                    }
                    SqlStore.ActorId.Value = (int)row["Id"];
                    NhatKyDAL.Record("Đăng nhập", username, "Xác thực thành công", true);
                    return new TaiKhoan((int)row["Id"],(string)row["HoTen"],(string)row["VaiTro"],
                    row.IsNull("NhaHangId") ? 0 : (int)row["NhaHangId"]);
                }
            }
            NhatKyDAL.Record("Đăng nhập", username, "Xác thực thất bại", false);
            throw new InvalidOperationException("Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã khóa.");
        }

        public int Register(string username, string name, string password) => Create(username,name,password,"CUSTOMER",null);

        public int RegisterRestaurant(string username, string name, string password, string restaurant,
            string address, string phone)
        {
            restaurant = Text(restaurant, 100, "Tên nhà hàng");
            address = Text(address, 250, "Địa chỉ");
            phone = Text(phone, 20, "Điện thoại");
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\+?[0-9]{9,15}$"))
                throw new InvalidOperationException("Điện thoại cần từ 9 đến 15 chữ số.");
            var credentials = PrepareCredentials(username, name, password);
            return data.RegisterRestaurant(credentials.username, credentials.name, restaurant, address, phone,
                credentials.salt, credentials.hash);
        }

        public System.Data.DataTable Applications(TaiKhoan actor)
        {
            Require(actor, "ADMIN");
            return data.Applications();
        }

        public void Review(TaiKhoan actor, int accountId, bool approve, string reason)
        {
            Require(actor, "ADMIN");
            data.Review(actor.Id, accountId, approve, approve ? null : Text(reason, 250, "Lý do từ chối"));
        }

        public int CreatePartner(TaiKhoan actor,string username,string name,string password,int? restaurant)
        {
            Require(actor,"ADMIN");
            if (!(restaurant>0))
                throw new InvalidOperationException("Chọn nhà hàng cho tài khoản.");
            return Create(username,name,password,"RESTAURANT",restaurant);
        }

        private int Create(string username, string name, string password,string role,int? restaurant)
        {
            var credentials = PrepareCredentials(username, name, password);
            return data.Create(credentials.username, credentials.name, role, restaurant, credentials.salt, credentials.hash);
        }

        private (string username, string name, byte[] salt, byte[] hash) PrepareCredentials(string username, string name, string password)
        {
            username=Text(username,40,"Tên đăng nhập");
            name=Text(name,100,"Họ tên");
            if (!System.Text.RegularExpressions.Regex.IsMatch(username,@"^[a-zA-Z0-9_.-]{3,40}$"))
                throw new InvalidOperationException("Tên đăng nhập cần 3–40 ký tự chữ, số, dấu chấm, gạch dưới hoặc gạch ngang.");
            if (password==null || password.Length<8 || password.Length>128)
                throw new InvalidOperationException("Mật khẩu cần 8–128 ký tự.");
            if (data.Find(username)!=null) throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");
            var salt=new byte[16];
            using(var generator=RandomNumberGenerator.Create()) generator.GetBytes(salt);
            return (username, name, salt, Hash(password, salt));
        }

        public System.Data.DataTable List(TaiKhoan user) { Require(user,"ADMIN"); return data.List(); }
        public void Enable(TaiKhoan user,int id,bool active) { Require(user,"ADMIN"); data.Enable(id,active); }
    }
}
