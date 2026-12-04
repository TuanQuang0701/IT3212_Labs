using System;
using System.Data;
using System.Data.SqlClient;

namespace BepNhanh.DAL
{
    public sealed class ThucDonDAL : IThucDonDAL
    {
        public DataTable Restaurants(bool all = false) => SqlStore.Read(
            "SELECT Id AS [Mã], Ten AS [Tên nhà hàng], DiaChi AS [Địa chỉ], HoatDong AS [Hoạt động] FROM NhaHang WHERE @p0=1 OR HoatDong=1 ORDER BY Ten",all);
        public DataTable Menu(int restaurant, string keyword, bool all) => SqlStore.Read(
            @"SELECT Id AS [Mã], Ten AS [Món], DanhMuc AS [Danh mục], Gia AS [Đơn giá], ConMon AS [Còn món], TyLeHoaHong AS [Hoa hồng %]
              FROM MonAn WHERE NhaHangId=@p0 AND (@p2=1 OR (ConMon=1 AND EXISTS (SELECT 1 FROM NhaHang WHERE Id=@p0 AND HoatDong=1))) AND (CHARINDEX(@p1,Ten)>0 OR CHARINDEX(@p1,DanhMuc)>0 OR @p1=N'') ORDER BY DanhMuc,Ten",restaurant,keyword,all);
        public void Save(int id, int restaurant, string name, string category, decimal price, bool available)
        {
            int count = SqlStore.Transaction((c,t) => SqlStore.Write(c,t,id==0 ?
                "INSERT MonAn(NhaHangId,Ten,DanhMuc,Gia,ConMon) VALUES(@p1,@p2,@p3,@p4,@p5)" :
                "UPDATE MonAn SET Ten=@p2,DanhMuc=@p3,Gia=@p4,ConMon=@p5 WHERE Id=@p0 AND NhaHangId=@p1",
                id,restaurant,name,category,price,available));
            if (count==0) throw new InvalidOperationException("Món ăn không thuộc nhà hàng.");
        }

        public void Delete(int restaurant, int id)
        {
            try
            {
                using (var connection = SqlStore.Open())
                {
                    if (SqlStore.Write(connection, null, "DELETE FROM dbo.MonAn WHERE Id=@p0 AND NhaHangId=@p1",
                        id, restaurant) == 0)
                        throw new InvalidOperationException("Không tìm thấy món trong thực đơn của nhà hàng.");
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("Món đã có trong đơn hàng. Hãy bỏ chọn Còn món để ngừng bán.", ex);
            }
        }

        public int SaveRestaurant(int id, string name, string address, bool enabled) =>
            SqlStore.Transaction((c,t) =>
            {
                if (id==0) return Convert.ToInt32(SqlStore.Value(c,t,
                    "INSERT NhaHang(Ten,DiaChi,HoatDong) VALUES(@p0,@p1,@p2); SELECT CONVERT(int,SCOPE_IDENTITY());",name,address,enabled));
                if (SqlStore.Write(c,t,"UPDATE NhaHang SET Ten=@p1,DiaChi=@p2,HoatDong=@p3 WHERE Id=@p0 AND (@p3=0 OR NOT EXISTS (SELECT 1 FROM HoSoNhaHang h JOIN NguoiDung u ON u.Id=h.NguoiDungId WHERE u.NhaHangId=@p0 AND h.TrangThai<>'APPROVED'))",id,name,address,enabled)==0)
                    throw new InvalidOperationException("Không tìm thấy nhà hàng hoặc hồ sơ chưa được duyệt.");
                return id;
            });
    }
}
