using System;
using System.Data;
namespace BepNhanh.DAL
{
    public sealed class NhatKyDAL
    {
        public static void Record(string operation, string target, string note, bool success)
        {
            using(var c=SqlStore.Open())
                SqlStore.Write(c,null,"INSERT NhatKyNghiepVu(NguoiDungId,NghiepVu,DoiTuong,NoiDung,KetQua) VALUES(@p0,@p1,@p2,@p3,@p4)",
                    SqlStore.ActorId.Value,operation,target,note,success?"Thành công":"Thất bại");
        }
        public DataTable List(DateTime from,DateTime until,string keyword) => SqlStore.Read(@"
          SELECT TOP(2000) l.Id AS [Mã log], l.ThoiDiem AS [Thời điểm],ISNULL(u.TenDangNhap,N'Hệ thống') AS [Người dùng],
          l.NghiepVu AS [Nghiệp vụ], l.DoiTuong AS [Đối tượng],l.NoiDung AS [Nội dung],l.KetQua AS [Kết quả]
          FROM NhatKyNghiepVu l LEFT JOIN NguoiDung u ON u.Id=l.NguoiDungId
          WHERE l.ThoiDiem>=@p0 AND l.ThoiDiem<@p1
          AND (@p2=N'' OR CHARINDEX(@p2,l.NghiepVu)>0 OR CHARINDEX(@p2,l.DoiTuong)>0 OR CHARINDEX(@p2,ISNULL(u.TenDangNhap,N''))>0 OR CHARINDEX(@p2,l.KetQua)>0)
          ORDER BY l.Id DESC",from,until,keyword);
        public DataTable Commission(DateTime from,DateTime until) => SqlStore.Read(
          "EXEC dbo.usp_HoaHong @TuNgay=@p0,@DenTruocNgay=@p1",from,until);
        public DataTable Kitchen(int restaurant) => SqlStore.Read(@"
          SELECT d.Id AS [Mã đơn],d.TaoLuc AS [Đặt lúc],d.TrangThai AS [Trạng thái],
          c.TenMon AS [Món],c.SoLuong AS [Số lượng],d.GhiChu AS [Ghi chú]
          FROM DonHang d JOIN ChiTietDon c ON c.DonId=d.Id
          WHERE d.NhaHangId=@p0 AND d.TrangThai IN ('ACCEPTED','PREPARING','READY')
          ORDER BY d.TaoLuc,d.Id,c.MonId",restaurant);
    }
}
