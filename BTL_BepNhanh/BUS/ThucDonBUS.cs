using System;
using System.Data;
using BepNhanh.DAL;
using BepNhanh.DTO;

namespace BepNhanh.BUS
{
    public sealed class ThucDonBUS : IThucDonBUS
    {
        private readonly IThucDonDAL data = new ThucDonDAL();
        public DataTable Restaurants(TaiKhoan user)
        { TaiKhoanBUS.Require(user,"CUSTOMER","ADMIN"); return data.Restaurants(user.VaiTro=="ADMIN"); }

        public DataTable Menu(TaiKhoan user,int restaurant,string keyword)
        {
            TaiKhoanBUS.Require(user,"CUSTOMER","RESTAURANT");
            return data.Menu(user.VaiTro=="RESTAURANT"?user.NhaHangId:restaurant,
                TaiKhoanBUS.Text(keyword,100,"Từ khóa",false),user.VaiTro=="RESTAURANT");
        }

        public void SaveMenu(TaiKhoan user,int id,string name,string category,decimal price,bool available)
        {
            TaiKhoanBUS.Require(user,"RESTAURANT");
            if (price<=0 || price>999999999999m || price!=decimal.Truncate(price))
                throw new InvalidOperationException("Đơn giá phải là số tiền nguyên dương.");
            data.Save(id,user.NhaHangId,TaiKhoanBUS.Text(name,100,"Tên món"),TaiKhoanBUS.Text(category,60,"Danh mục"),price,available);
        }

        public void DeleteMenu(TaiKhoan user, int id)
        {
            TaiKhoanBUS.Require(user, "RESTAURANT");
            data.Delete(user.NhaHangId, id);
        }

        public int SaveRestaurant(TaiKhoan user,int id,string name,string address,bool active)
        {
            TaiKhoanBUS.Require(user,"ADMIN");
            return data.SaveRestaurant(id,TaiKhoanBUS.Text(name,100,"Tên nhà hàng"),TaiKhoanBUS.Text(address,250,"Địa chỉ"),active);
        }
    }
}
