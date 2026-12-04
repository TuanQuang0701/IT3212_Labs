using System;
using System.Data;
using BepNhanh.DAL;
using BepNhanh.DTO;
namespace BepNhanh.BUS
{
    public sealed class VanHanhBUS
    {
        private readonly NhatKyDAL data=new NhatKyDAL();
        public DataTable Kitchen(TaiKhoan user)
        { TaiKhoanBUS.Require(user,"RESTAURANT");return data.Kitchen(user.NhaHangId); }
        public DataTable Logs(TaiKhoan user,DateTime from,DateTime to,string keyword)
        {
            TaiKhoanBUS.Require(user,"ADMIN");CheckDates(from,to);
            return data.List(from.Date,to.Date.AddDays(1),TaiKhoanBUS.Text(keyword,100,"Từ khóa",false));
        }
        public DataTable Commission(TaiKhoan user,DateTime from,DateTime to)
        { TaiKhoanBUS.Require(user,"ADMIN");CheckDates(from,to);return data.Commission(from.Date,to.Date.AddDays(1)); }
        private static void CheckDates(DateTime from,DateTime to)
        { if(from.Date>to.Date || to.Date==DateTime.MaxValue.Date)throw new InvalidOperationException("Khoảng ngày không hợp lệ."); }
    }
}
