using System;
using System.Data;

namespace BepNhanh.DAL
{
    public sealed class TaiKhoanDAL : ITaiKhoanDAL
    {
        public static bool IsActive(BepNhanh.DTO.TaiKhoan user) =>
            SqlStore.Read("SELECT Id FROM NguoiDung WHERE Id=@p0 AND HoatDong=1 AND VaiTro=@p1 AND ISNULL(NhaHangId,0)=@p2 AND NOT EXISTS (SELECT 1 FROM HoSoNhaHang h WHERE h.NguoiDungId=NguoiDung.Id AND h.TrangThai<>'APPROVED')",
                user.Id,user.VaiTro,user.NhaHangId).Rows.Count > 0;

        public DataRow Find(string username)
        {
            var result = SqlStore.Read("SELECT u.*, h.TrangThai AS TrangThaiHoSo, h.LyDo FROM NguoiDung u LEFT JOIN HoSoNhaHang h ON h.NguoiDungId=u.Id WHERE u.TenDangNhap=@p0", username);
            return result.Rows.Count == 0 ? null : result.Rows[0];
        }

        public int Create(string username, string name, string role, int? restaurant, byte[] salt, byte[] hash)
        {
            return SqlStore.Transaction((c,t) =>
            {
                if (role == "RESTAURANT" && SqlStore.Value(c, t,
                    @"SELECT 1 FROM HoSoNhaHang h JOIN NguoiDung u ON u.Id=h.NguoiDungId
                      WHERE u.NhaHangId=@p0 AND h.TrangThai<>'APPROVED'", restaurant) != null)
                    throw new InvalidOperationException("Hồ sơ nhà hàng cần được duyệt trước.");

                return Convert.ToInt32(SqlStore.Value(c,t,
                    @"INSERT NguoiDung(TenDangNhap,HoTen,VaiTro,NhaHangId,Salt,MatKhau)
                      VALUES(@p0,@p1,@p2,@p3,@p4,@p5); SELECT CONVERT(int,SCOPE_IDENTITY());",username,name,role,restaurant,salt,hash));
            });
        }

        public int RegisterRestaurant(string username, string name, string restaurant, string address,
            string phone, byte[] salt, byte[] hash)
        {
            return SqlStore.Transaction((c, t) =>
            {
                int restaurantId = Convert.ToInt32(SqlStore.Value(c, t,
                    "INSERT NhaHang(Ten,DiaChi,HoatDong) VALUES(@p0,@p1,0); SELECT CONVERT(int,SCOPE_IDENTITY());", restaurant, address));
                int accountId = Convert.ToInt32(SqlStore.Value(c, t,
                    @"INSERT NguoiDung(TenDangNhap,HoTen,VaiTro,NhaHangId,Salt,MatKhau)
                      VALUES(@p0,@p1,'RESTAURANT',@p2,@p3,@p4); SELECT CONVERT(int,SCOPE_IDENTITY());",
                    username, name, restaurantId, salt, hash));
                SqlStore.Write(c, t, "INSERT HoSoNhaHang(NguoiDungId,DienThoai) VALUES(@p0,@p1)", accountId, phone);
                return accountId;
            });
        }

        public DataTable Applications() => SqlStore.Read(@"
            SELECT h.NguoiDungId AS [Mã], n.Ten AS [Nhà hàng], n.DiaChi AS [Địa chỉ], u.HoTen AS [Người liên hệ],
                h.DienThoai AS [Điện thoại],
                CASE h.TrangThai WHEN 'PENDING' THEN N'Chờ duyệt' WHEN 'APPROVED' THEN N'Đã duyệt'
                    ELSE N'Từ chối' END AS [Trạng thái],
                h.LyDo AS [Lý do], h.GuiLuc AS [Ngày gửi], h.DuyetLuc AS [Ngày xử lý]
            FROM HoSoNhaHang h JOIN NguoiDung u ON u.Id=h.NguoiDungId JOIN NhaHang n ON n.Id=u.NhaHangId
            ORDER BY CASE h.TrangThai WHEN 'PENDING' THEN 0 ELSE 1 END, h.GuiLuc DESC");

        public void Review(int adminId, int accountId, bool approve, string reason)
        {
            SqlStore.Transaction((c, t) =>
            {
                int count = SqlStore.Write(c, t,
                    @"UPDATE HoSoNhaHang SET TrangThai=@p1,DuyetLuc=SYSDATETIME(),NguoiDuyetId=@p2,LyDo=@p3
                      WHERE NguoiDungId=@p0 AND TrangThai='PENDING'",
                    accountId, approve ? "APPROVED" : "REJECTED", adminId, reason);
                if (count != 1)
                    throw new InvalidOperationException("Hồ sơ đã được xử lý hoặc không tồn tại.");

                if (approve)
                    SqlStore.Write(c, t, "UPDATE NhaHang SET HoatDong=1 WHERE Id=(SELECT NhaHangId FROM NguoiDung WHERE Id=@p0)", accountId);
                return true;
            });
        }

        public DataTable List() => SqlStore.Read(@"SELECT Id AS [Mã], TenDangNhap AS [Tên đăng nhập], HoTen AS [Họ tên],
          VaiTro AS [Vai trò], HoatDong AS [Hoạt động] FROM NguoiDung WHERE VaiTro IN ('CUSTOMER','RESTAURANT','ADMIN') ORDER BY Id");

        public void Enable(int id, bool enabled) => SqlStore.Transaction((c,t) =>
            SqlStore.Write(c,t,"UPDATE NguoiDung SET HoatDong=@p1 WHERE Id=@p0 AND VaiTro IN ('CUSTOMER','RESTAURANT')",id,enabled)==1
            ? true : throw new InvalidOperationException("Chỉ đổi trạng thái tài khoản khách hàng và nhà hàng."));
    }
}
