using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using BepNhanh.DAL;
using BepNhanh.DTO;

namespace BepNhanh.BUS
{
    public sealed class DonHangBUS : IDonHangBUS
    {
        private readonly IDonHangDAL data=new DonHangDAL();
        public static readonly string[] States={"NEW","ACCEPTED","PREPARING","READY","DELIVERING","DELIVERED","CANCELLED","FAILED"};

        private static void Check(TaiKhoan user) => TaiKhoanBUS.Require(user,"CUSTOMER","RESTAURANT");
        public DataTable List(TaiKhoan user,string status) { Check(user); return data.List(user,status); }
        public DataTable Detail(TaiKhoan user,int id,bool history) { Check(user); return data.Detail(user,id,history); }

        public int Place(TaiKhoan user,int restaurant,IReadOnlyList<DongGio> lines,string contact,string phone,string address,string note)
        {
            TaiKhoanBUS.Require(user,"CUSTOMER");
            if (lines==null || lines.Count==0 || lines.Count>100 || lines.Any(x=>x.SoLuong<1 || x.SoLuong>99)
                || lines.Select(x=>x.MonId).Distinct().Count()!=lines.Count)
                throw new InvalidOperationException("Kiểm tra món và số lượng trong giỏ.");
            phone=TaiKhoanBUS.Text(phone,20,"Điện thoại");
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone,@"^\+?[0-9]{9,15}$"))
                throw new InvalidOperationException("Số điện thoại cần 9–15 chữ số, có thể bắt đầu bằng +.");
            return data.Place(user,restaurant,lines,TaiKhoanBUS.Text(contact,100,"Người nhận"),phone,
                TaiKhoanBUS.Text(address,250,"Địa chỉ"),TaiKhoanBUS.Text(note,250,"Ghi chú",false));
        }

        public void Change(TaiKhoan user,int id,string next,string note)
        {
            Check(user);
            note=TaiKhoanBUS.Text(note,250,"Lý do",next=="CANCELLED" || next=="FAILED");
            data.Change(user,id,next,note.Length==0?"Cập nhật đơn":note,Allowed);
        }

        private static bool Allowed(TaiKhoan user,DataRow order,string next)
        {
            string current=(string)order["TrangThai"];
            switch(user.VaiTro)
            {
                case "CUSTOMER": return (int)order["KhachId"]==user.Id && current=="NEW" && next=="CANCELLED";
                case "RESTAURANT": return (int)order["NhaHangId"]==user.NhaHangId &&
                    ((current=="NEW" && (next=="ACCEPTED" || next=="CANCELLED"))
                    || (current=="ACCEPTED" && next=="PREPARING") || (current=="PREPARING" && next=="READY")
                    || (current=="READY" && next=="DELIVERING")
                    || (current=="DELIVERING" && (next=="DELIVERED" || next=="FAILED")));
                default: return false;
            }
        }

        public void Rate(TaiKhoan user,int id,int stars,string note)
        {
            TaiKhoanBUS.Require(user,"CUSTOMER");
            if (stars<1 || stars>5) throw new InvalidOperationException("Số sao hợp lệ từ 1 đến 5.");
            data.Rate(user,id,stars,TaiKhoanBUS.Text(note,250,"Đánh giá",false));
        }

        public DataTable Revenue(TaiKhoan user,DateTime from,DateTime to)
        {
            TaiKhoanBUS.Require(user,"RESTAURANT");
            if (from.Date>to.Date) throw new InvalidOperationException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
            var result=data.Revenue(user.NhaHangId,from.Date,to.Date.AddDays(1));
            NhatKyDAL.Record("Xem doanh thu","Nhà hàng #"+user.NhaHangId,"Khoảng "+from.ToString("dd/MM/yyyy")+" - "+to.ToString("dd/MM/yyyy"),true);
            return result;
        }
    }
}
