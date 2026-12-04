using System;
using System.Collections.Generic;
using System.Data;
using BepNhanh.DTO;

namespace BepNhanh.DAL
{
    public interface ITaiKhoanDAL
    {
        DataRow Find(string username);
        int Create(string username, string name, string role, int? restaurant, byte[] salt, byte[] hash);
        int RegisterRestaurant(string username, string name, string restaurant, string address, string phone, byte[] salt, byte[] hash);
        DataTable Applications();
        void Review(int adminId, int accountId, bool approve, string reason);
        DataTable List();
        void Enable(int id, bool enabled);
    }

    public interface IThucDonDAL
    {
        DataTable Restaurants(bool all = false);
        DataTable Menu(int restaurant, string keyword, bool all);
        void Save(int id, int restaurant, string name, string category, decimal price, bool available);
        void Delete(int restaurant, int id);
        int SaveRestaurant(int id, string name, string address, bool enabled);
    }

    public interface IDonHangDAL
    {
        DataTable List(TaiKhoan user, string status);
        DataTable Detail(TaiKhoan user, int id, bool history);
        int Place(TaiKhoan user, int restaurant, IReadOnlyList<DongGio> lines, string name, string phone, string address, string note);
        void Change(TaiKhoan user, int id, string next, string note, Func<TaiKhoan, DataRow, string, bool> allowed);
        void Rate(TaiKhoan user, int id, int stars, string note);
        DataTable Revenue(int restaurant, DateTime from, DateTime until);
    }
}
