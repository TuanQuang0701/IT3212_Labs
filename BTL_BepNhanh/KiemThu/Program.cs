using System;
using System.Data;
using BepNhanh.DTO;
using BepNhanh.BUS;

internal static class Program
{
    private static void Verify(bool value,string title)
    {
        if (!value) throw new Exception(title);
        Console.WriteLine("PASS " + title);
    }

    private static void Reject(Action act,string title)
    {
        try { act(); }
        catch (InvalidOperationException) { Console.WriteLine("PASS " + title); return; }
        throw new Exception("Unexpected success: "+title);
    }

    private static int Main()
    {
        try
        {
            var accounts=new TaiKhoanBUS();
            var orders=new DonHangBUS();
            var menu=new ThucDonBUS();
            var customer=accounts.Login("khach","BepNhanh@31");
            var otherCustomer=accounts.Login("khach2","BepNhanh@31");
            var restaurant=accounts.Login("nhahang","BepNhanh@31");
            var otherRestaurant=accounts.Login("nhahang2","BepNhanh@31");
            var admin=accounts.Login("admin","BepNhanh@31");
            Verify(admin.VaiTro=="ADMIN" && restaurant.NhaHangId!=otherRestaurant.NhaHangId,"authenticate roles");
            Reject(()=>accounts.Login("admin","bad"),"reject wrong password");
            var food=menu.Menu(customer,restaurant.NhaHangId,"").Rows[0];
            var cart=new[]{new DongGio {MonId=(int)food["Mã"], Gia=(decimal)food["Đơn giá"], SoLuong=2}};
            int seedRestaurantId=restaurant.NhaHangId;
            const string disposableDish = "Món kiểm thử CRUD";
            menu.SaveMenu(restaurant,0,disposableDish,"Kiểm thử",40000m,true);
            var created=menu.Menu(restaurant,seedRestaurantId,disposableDish).Rows[0];
            int dishId=(int)created["Mã"];
            menu.SaveMenu(restaurant,dishId,disposableDish,"Kiểm thử",45000m,true);
            Verify((decimal)menu.Menu(restaurant,seedRestaurantId,disposableDish).Rows[0]["Đơn giá"]==45000m,"create, read and update dish");
            Reject(()=>menu.DeleteMenu(customer,dishId),"customer cannot delete menu items");
            Reject(()=>menu.DeleteMenu(otherRestaurant,dishId),"restaurant cannot delete another restaurant's dish");
            menu.DeleteMenu(restaurant,dishId);
            Verify(menu.Menu(restaurant,seedRestaurantId,disposableDish).Rows.Count==0,"delete unused dish");
            Func<int> place=()=>orders.Place(customer,seedRestaurantId,cart,"Kiểm thử BTL","0912345678","15 Nguyễn Trãi","Tự động");
            if(Environment.GetEnvironmentVariable("BEP_VERIFY")=="seed")
            {
                Verify(orders.List(customer,"").Rows.Count==0,"clean demo database");
                return 0;
            }
            string suffix=Guid.NewGuid().ToString("N").Substring(0,12);
            string pending="quan."+suffix;
            const string password="TestBep@123";
            int application=accounts.RegisterRestaurant(pending,"Chủ quán thử",password,
                "Quán thử "+suffix,"15 Nguyễn Trãi","0912345678");
            Reject(()=>accounts.Login(pending,password),"pending restaurant cannot enter dashboard");
            Reject(()=>accounts.Review(customer,application,true,null),"customer cannot approve restaurant");
            Verify(accounts.Applications(admin).Select("[Mã] = "+application).Length==1,"admin sees submitted application");
            Verify(menu.Restaurants(customer).Select("[Tên nhà hàng] = 'Quán thử "+suffix+"'").Length==0,"pending restaurant hidden from customers");
            accounts.Review(admin,application,true,null);
            Reject(()=>accounts.Review(admin,application,true,null),"application cannot be approved twice");
            var newRestaurant=accounts.Login(pending,password);
            menu.SaveMenu(newRestaurant,0,"Món kiểm thử","Món chính",45000,true);
            var item=menu.Menu(customer,newRestaurant.NhaHangId,"Món kiểm thử").Rows[0];
            int id=orders.Place(customer,newRestaurant.NhaHangId,new[]{
                new DongGio { MonId=(int)item["Mã"], Gia=(decimal)item["Đơn giá"], SoLuong=1 }
            },"Khách kiểm thử","0912345678","15 Nguyễn Trãi","");
            Verify(orders.List(newRestaurant,"NEW").Select("[Mã đơn] = "+id).Length==1,"customer orders from newly approved restaurant");
            int rejected=accounts.RegisterRestaurant("tuchoi."+suffix,"Chủ quán thử",password,
                "Quán từ chối "+suffix,"15 Nguyễn Trãi","0912345678");
            accounts.Review(admin,rejected,false,"Thiếu thông tin");
            Reject(()=>accounts.Login("tuchoi."+suffix,password),"rejected restaurant cannot enter dashboard");
            restaurant=newRestaurant;
            Console.WriteLine("ORDER="+id);
            Verify(orders.Detail(otherCustomer,id,false).Rows.Count==0,"customer cannot view another customer's order");
            Reject(()=>orders.Change(otherRestaurant,id,"ACCEPTED",""),"restaurant cannot accept another restaurant's order");
            orders.Change(restaurant,id,"ACCEPTED","");
            Reject(()=>orders.Change(customer,id,"CANCELLED","Test"),"customer cannot cancel accepted order");
            orders.Change(restaurant,id,"PREPARING","");
            Reject(()=>orders.Change(restaurant,id,"DELIVERING",""),"restaurant cannot dispatch before ready");
            orders.Change(restaurant,id,"READY","");
            Reject(()=>orders.Change(admin,id,"DELIVERING",""),"admin cannot update delivery");
            Reject(()=>orders.Change(otherRestaurant,id,"DELIVERING",""),"other restaurant cannot dispatch");
            orders.Change(restaurant,id,"DELIVERING","");
            Reject(()=>orders.Change(otherRestaurant,id,"DELIVERED",""),"other restaurant cannot complete delivery");
            orders.Change(restaurant,id,"DELIVERED","");
            orders.Rate(customer,id,5,"Tốt");
            Verify(orders.Detail(customer,id,true).Rows.Count==7,"order history through rating");
            Verify(orders.Detail(customer,id,false).Rows.Count==1,"order detail retained");
            Verify(orders.Revenue(restaurant,DateTime.Today,DateTime.Today).Rows.Count>0,"delivered order counted as revenue");
            Reject(()=>orders.Revenue(admin,DateTime.Today,DateTime.Today),"admin cannot inspect restaurant revenue");
            Reject(()=>orders.List(admin,""),"admin cannot inspect order financial totals");
            var operation=new VanHanhBUS();
            Reject(()=>operation.Kitchen(admin),"admin cannot enter kitchen");
            Reject(()=>operation.Logs(customer,DateTime.Today,DateTime.Today,""),"customer cannot read audit log");
            Verify(operation.Commission(admin,DateTime.Today,DateTime.Today).Rows.Count>0,"platform commission available");
            Verify(operation.Logs(admin,DateTime.Today,DateTime.Today,"").Rows.Count>0,"business actions audited");
            Verify(operation.Kitchen(otherRestaurant).Select("[Mã đơn] = "+id).Length==0,"kitchen scoped to own restaurant");
            Verify((decimal)orders.Revenue(restaurant,DateTime.Today,DateTime.Today).Rows[0]["Hoa hồng"]==4500m,"commission recorded at purchase");
            Reject(()=>menu.DeleteMenu(restaurant,(int)item["Mã"]),"used dish cannot be deleted");
            menu.SaveMenu(restaurant,(int)item["Mã"],"Món kiểm thử đổi giá","Món chính",60000m,true);
            Verify((decimal)orders.Detail(customer,id,false).Rows[0]["Đơn giá"]==45000m,"order price snapshot survives menu update");
            Reject(()=>orders.Place(customer,restaurant.NhaHangId,new[]{new DongGio {MonId=(int)item["Mã"],Gia=45000m,SoLuong=1}},"Khách thử","0912345678","Hà Nội",""),"stale cart price rejected");
            Func<int> extra=()=>orders.Place(customer,restaurant.NhaHangId,new[]{new DongGio {MonId=(int)item["Mã"],Gia=60000m,SoLuong=1}},"Khách thử","0912345678","Hà Nội","");
            int ownCancelled=extra();orders.Change(customer,ownCancelled,"CANCELLED","Khách hủy");
            int failed=extra();
            foreach(var next in new[]{"ACCEPTED","PREPARING","READY","DELIVERING","FAILED"})orders.Change(restaurant,failed,next,"Giao thử thất bại");
            Verify((decimal)orders.Revenue(restaurant,DateTime.Today,DateTime.Today).Rows[0]["Doanh thu"]==45000m,"cancelled and failed orders excluded from revenue");
            int cancelled=place();
            Console.WriteLine("ORDER="+cancelled);
            orders.Change(customer,cancelled,"CANCELLED","Hủy kiểm thử");
            Verify(orders.Detail(customer,cancelled,true).Rows.Count==2,"cancellation recorded");
            accounts.Enable(admin,application,false);
            Reject(()=>orders.List(restaurant,""),"locked restaurant session denied on next operation");
            return 0;
        }
        catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
