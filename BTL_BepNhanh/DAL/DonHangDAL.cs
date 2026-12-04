using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using BepNhanh.DTO;

namespace BepNhanh.DAL
{
    public sealed class DonHangDAL : IDonHangDAL
    {
        private const string Scope = @"(@p0='ADMIN' OR (@p0='CUSTOMER' AND d.KhachId=@p1)
          OR (@p0='RESTAURANT' AND d.NhaHangId=@p2))";
        private const string Join = " FROM DonHang d JOIN NhaHang n ON n.Id=d.NhaHangId ";

        public DataTable List(TaiKhoan user, string status) => SqlStore.Read(
            @"SELECT d.Id AS [Mã đơn], n.Ten AS [Nhà hàng], d.TrangThai AS [Trạng thái], d.TongTien AS [Tổng tiền],
              d.NguoiNhan AS [Người nhận], d.DienThoai AS [Điện thoại], d.DiaChi AS [Địa chỉ],
              d.TaoLuc AS [Đặt lúc]" + Join + "WHERE "+Scope+
              " AND (@p3='' OR d.TrangThai=@p3) ORDER BY d.Id DESC",user.VaiTro,user.Id,user.NhaHangId,status);

        public DataTable Detail(TaiKhoan user, int id, bool history) => SqlStore.Read((history ?
            @"SELECT h.ThoiDiem AS [Thời điểm], u.HoTen AS [Người thực hiện], h.DenTrangThai AS [Trạng thái], h.SuKien AS [Sự kiện]
              FROM LichSuDon h JOIN NguoiDung u ON u.Id=h.NguoiDungId WHERE h.DonId IN " :
            @"SELECT TenMon AS [Món], DonGia AS [Đơn giá], SoLuong AS [Số lượng], DonGia*SoLuong AS [Thành tiền]
              FROM ChiTietDon WHERE DonId IN ") + "(SELECT d.Id" + Join + "WHERE " + Scope +
              " AND d.Id=@p3)" + (history ? " ORDER BY h.Id" : ""),user.VaiTro,user.Id,user.NhaHangId,id);

        public int Place(TaiKhoan user, int restaurant, IReadOnlyList<DongGio> lines,
            string name, string phone, string address, string note) => SqlStore.Transaction((c,t) =>
        {
            if (SqlStore.Value(c,t,"SELECT Id FROM NhaHang WITH(HOLDLOCK) WHERE Id=@p0 AND HoatDong=1",restaurant)==null)
                throw new InvalidOperationException("Nhà hàng đã ngừng hoạt động.");
            var items = new List<DongGio>();
            foreach (var line in lines.OrderBy(l=>l.MonId))
            {
                var table=SqlStore.Read(c,t,"SELECT Ten,Gia,TyLeHoaHong FROM MonAn WITH(HOLDLOCK) WHERE Id=@p0 AND NhaHangId=@p1 AND ConMon=1",line.MonId,restaurant);
                if (table.Rows.Count==0) throw new InvalidOperationException("Có món đã hết hoặc không thuộc nhà hàng.");
                var item=table.Rows[0];
                if ((decimal)item["Gia"]!=line.Gia)
                    throw new InvalidOperationException("Giá món đã thay đổi. Hãy bỏ món khỏi giỏ và thêm lại.");
                items.Add(new DongGio { MonId=line.MonId, Ten=(string)item["Ten"], Gia=(decimal)item["Gia"], SoLuong=line.SoLuong });
            }
            int id=Convert.ToInt32(SqlStore.Value(c,t,@"INSERT DonHang(KhachId,NhaHangId,NguoiNhan,DienThoai,DiaChi,GhiChu,TongTien,TrangThai)
              VALUES(@p0,@p1,@p2,@p3,@p4,@p5,@p6,'NEW'); SELECT CONVERT(int,SCOPE_IDENTITY());",user.Id,restaurant,name,phone,address,note,items.Sum(i=>i.ThanhTien)));
            foreach (var item in items)
                SqlStore.Write(c,t,"INSERT ChiTietDon(DonId,MonId,NhaHangId,TenMon,DonGia,SoLuong,TyLeHoaHong) SELECT @p0,@p1,@p2,@p3,@p4,@p5,TyLeHoaHong FROM MonAn WHERE Id=@p1 AND NhaHangId=@p2",id,item.MonId,restaurant,item.Ten,item.Gia,item.SoLuong);
            Log(c,t,id,user.Id,null,"NEW","Đặt đơn COD");
            return id;
        });

        private static DataRow Lock(SqlConnection c, SqlTransaction t, int id)
        {
            var result=SqlStore.Read(c,t,"SELECT * FROM DonHang WITH(UPDLOCK,HOLDLOCK) WHERE Id=@p0",id);
            if (result.Rows.Count==0) throw new InvalidOperationException("Không tìm thấy đơn.");
            return result.Rows[0];
        }

        private static void Log(SqlConnection c, SqlTransaction t, int id, int actor, string before, string after, string note)
        {
            SqlStore.Write(c,t,"INSERT NhatKyNghiepVu(NguoiDungId,NghiepVu,DoiTuong,NoiDung,KetQua) VALUES(@p0,N'Xử lý đơn',@p1,@p2,N'Thành công')",
                actor,"Đơn #"+id,(before??"Khởi tạo")+" -> "+after+": "+note);
            SqlStore.Write(c,t,@"INSERT LichSuDon(DonId,NguoiDungId,TuTrangThai,DenTrangThai,SuKien) VALUES(@p0,@p1,@p2,@p3,@p4)",
                id,actor,before,after,note);
        }

        public void Change(TaiKhoan user, int id, string next, string note, Func<TaiKhoan,DataRow,string,bool> allowed)
        {
            SqlStore.Transaction((c,t)=>
            {
                var order=Lock(c,t,id);
                var before=(string)order["TrangThai"];
                if (!allowed(user,order,next)) throw new InvalidOperationException("Đơn đã đổi trạng thái hoặc tài khoản không có quyền thực hiện.");
                SqlStore.Write(c,t,@"UPDATE DonHang SET TrangThai=@p1,GiaoLuc=CASE WHEN @p1='DELIVERED' THEN SYSDATETIME() ELSE NULL END WHERE Id=@p0",id,next);
                Log(c,t,id,user.Id,before,next,note);
                return true;
            });
        }

        public void Rate(TaiKhoan user, int id, int stars, string note) => SqlStore.Transaction((c,t)=>
        {
            var order=Lock(c,t,id);
            if ((int)order["KhachId"]!=user.Id || (string)order["TrangThai"]!="DELIVERED")
                throw new InvalidOperationException("Chỉ đánh giá đơn của mình đã giao thành công.");
            if (SqlStore.Value(c,t,"SELECT DonId FROM DanhGia WHERE DonId=@p0",id)!=null)
                throw new InvalidOperationException("Đơn này đã được đánh giá.");
            SqlStore.Write(c,t,"INSERT DanhGia VALUES(@p0,@p1,@p2)",id,stars,note);
            Log(c,t,id,user.Id,"DELIVERED","DELIVERED","Đánh giá "+stars+" sao");
            return true;
        });

        public DataTable Revenue(int restaurant, DateTime from, DateTime until)
        {
            using (var connection = SqlStore.Open())
            using (var command = new SqlCommand("dbo.usp_BaoCaoDoanhThu", connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@NhaHangId", SqlDbType.Int).Value = restaurant;
                command.Parameters.Add("@TuNgay", SqlDbType.DateTime2).Value = from;
                command.Parameters.Add("@DenTruocNgay", SqlDbType.DateTime2).Value = until;
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
