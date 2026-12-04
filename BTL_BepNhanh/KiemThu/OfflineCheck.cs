using System;
using System.Data;
using System.Reflection;
using System.Windows.Forms;
using BepNhanh.BUS;
using BepNhanh.DTO;
using BepNhanh.GUI;
class OfflineCheck {
 static int checks;
 static TaiKhoan User(string role,int restaurant=1) {
  return (TaiKhoan)Activator.CreateInstance(typeof(TaiKhoan),BindingFlags.NonPublic|BindingFlags.Instance,null,new object[]{1,"Test",role,restaurant},null);
 }
 static void Assert(bool pass,string title){if(!pass)throw new Exception(title);checks++;Console.WriteLine("PASS "+title);}
 static bool Allowed(TaiKhoan user,string before,string after,int customer=1,int restaurant=1){
  var t=new DataTable();t.Columns.Add("TrangThai");t.Columns.Add("KhachId",typeof(int));t.Columns.Add("NhaHangId",typeof(int));
  var row=t.Rows.Add(before,customer,restaurant);
  return (bool)typeof(DonHangBUS).GetMethod("Allowed",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{user,row,after});
 }
 [STAThread] static void Main(){
  var restaurant=User("RESTAURANT");var customer=User("CUSTOMER");var admin=User("ADMIN");
  foreach(var pair in new[]{"NEW,ACCEPTED","ACCEPTED,PREPARING","PREPARING,READY","READY,DELIVERING","DELIVERING,DELIVERED","DELIVERING,FAILED","NEW,CANCELLED"}){
   var parts=pair.Split(',');
   Assert(Allowed(restaurant,parts[0],parts[1]),"restaurant transition "+pair);
   Assert(!Allowed(User("RESTAURANT",2),parts[0],parts[1]),"other restaurant denied "+pair);
   Assert(!Allowed(admin,parts[0],parts[1]),"admin denied "+pair);
  }
  Assert(Allowed(customer,"NEW","CANCELLED"),"customer cancels own NEW");
  Assert(!Allowed(customer,"ACCEPTED","CANCELLED"),"customer cannot cancel accepted");
  Assert(!Allowed(customer,"NEW","CANCELLED",2),"customer cannot cancel another order");
  Assert(!Allowed(restaurant,"PREPARING","DELIVERING"),"cannot skip READY");
  foreach(string role in new[]{"CUSTOMER","RESTAURANT","ADMIN"}){
   using(var f=new BangDieuKhienForm()){
    typeof(BangDieuKhienForm).GetField("user",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(f,User(role));
    typeof(BangDieuKhienForm).GetMethod("ConfigureTabs",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(f,null);
    var tabs=(TabControl)typeof(BangDieuKhienForm).GetField("tabs",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(f);
    Assert(tabs.TabPages.ContainsKey("tabRevenue")== (role=="RESTAURANT"),role+" revenue visibility");
    Assert(tabs.TabPages.ContainsKey("tabKitchen")== (role=="RESTAURANT"),role+" kitchen visibility");
    Assert(tabs.TabPages.ContainsKey("tabLogs")== (role=="ADMIN"),role+" audit visibility");
    Assert(tabs.TabPages.ContainsKey("tabCommission")== (role=="ADMIN"),role+" commission visibility");
   }
  }
  Assert(typeof(BangDieuKhienForm).BaseType==typeof(UngDungForm),"dashboard inherits common form");
  Assert(typeof(DangNhapForm).BaseType==typeof(UngDungForm),"login inherits common form");
  Assert(typeof(DangKyNhaHangForm).BaseType==typeof(UngDungForm),"register inherits common form");
  Assert(typeof(IThucDonBUS).IsAssignableFrom(typeof(ThucDonBUS)),"menu interface implementation");
  Assert(typeof(IDonHangBUS).IsAssignableFrom(typeof(DonHangBUS)),"order interface implementation");
  Console.WriteLine("OFFLINE_CHECKS="+checks+"; SQL integration is tested separately.");
 }
}
