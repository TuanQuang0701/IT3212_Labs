using System;
using System.Collections.Generic;
using System.Data;
using BepNhanh.DTO;

namespace BepNhanh.BUS
{
    public interface IThucDonBUS
    {
        DataTable Restaurants(TaiKhoan user);
        DataTable Menu(TaiKhoan user, int restaurant, string keyword);
        void SaveMenu(TaiKhoan user, int id, string name, string category, decimal price, bool available);
        void DeleteMenu(TaiKhoan user, int id);
        int SaveRestaurant(TaiKhoan user, int id, string name, string address, bool active);
    }

    public interface IDonHangBUS
    {
        DataTable List(TaiKhoan user, string status);
        DataTable Detail(TaiKhoan user, int id, bool history);
        int Place(TaiKhoan user, int restaurant, IReadOnlyList<DongGio> lines, string contact, string phone, string address, string note);
        void Change(TaiKhoan user, int id, string next, string note);
        void Rate(TaiKhoan user, int id, int stars, string note);
        DataTable Revenue(TaiKhoan user, DateTime from, DateTime to);
    }
}
