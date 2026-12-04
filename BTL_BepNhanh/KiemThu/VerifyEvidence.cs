using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Windows.Forms;
using BepNhanh.BUS;
using BepNhanh.DTO;
using BepNhanh.GUI;

internal static class VerifyEvidence
{
    static string folder;
    static int checks;
    static void Assert(bool ok,string name) { if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name); }
    static void Reject(Action action,string name) { try {action();}catch(InvalidOperationException){Assert(true,name);return;}throw new Exception("Unexpected success: "+name); }
    static T Get<T>(object form,string name) { return (T)form.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(form); }
    static void Show(Form form) {
        form.StartPosition=FormStartPosition.Manual;form.Location=new Point(-15000,-15000);
        form.ShowInTaskbar=false;form.ClientSize=new Size(1250,680);form.Show();Application.DoEvents();
    }
    static void Tab(Form form,string name) {Get<TabControl>(form,"tabs").SelectTab(name);Application.DoEvents();}
    static void Click(Form form,string name) {var button=Get<Button>(form,name);Assert(button.Enabled,"GUI action enabled: "+name);button.PerformClick();Application.DoEvents();}
    static void Snap(Form form,string name) {
        Application.DoEvents();form.PerformLayout();form.Refresh();Application.DoEvents();
        using(var bmp=new Bitmap(form.Width,form.Height)) {
            form.DrawToBitmap(bmp,new Rectangle(Point.Empty,bmp.Size));bmp.Save(Path.Combine(folder,name+".png"));
        }
    }
    static void GridEvidence(string title,DataTable data,string name) {
        using(var form=new Form {Text=title,Font=new Font("Segoe UI",10)}) {
            var grid=new DataGridView {Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.AllCells,DataSource=data};
            form.Controls.Add(grid);Show(form);Snap(form,name);form.Close();
        }
    }
    static string Hash(string file) {using(var sha=SHA256.Create())return Convert.ToBase64String(sha.ComputeHash(File.ReadAllBytes(file)));}
    static void Crystal(DataTable data) {
        var type=typeof(BangDieuKhienForm).Assembly.GetType("BepNhanh.GUI.CrystalRevenueReport",true);
        string template=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Reports","DoanhThuTemplate.rpt");
        string before=Hash(template);
        for(int i=1;i<=3;i++) {
            string path=Path.Combine(folder,"BaoCaoDoanhThu_"+i+".pdf");
            type.GetMethod("Export").Invoke(null,new object[]{data,path});
            Assert(File.Exists(path) && new FileInfo(path).Length>1000,"Crystal PDF export "+i);
            Assert(Hash(template)==before,"Crystal template unchanged "+i);
        }
        bool captured=false;int ticks=0;
        using(var timer=new Timer {Interval=700}) {
            timer.Tick+=(s,e)=> {
                ticks++;
                var reportForm=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Controls.Cast<Control>().Any(c=>c.GetType().Name=="CrystalReportViewer"));
                Console.WriteLine("PREVIEW_TICK="+ticks+"; FORMS="+string.Join(",",Application.OpenForms.Cast<Form>().Select(f=>f.Text)));
                if(reportForm!=null) {
                    reportForm.StartPosition=FormStartPosition.Manual;reportForm.Location=new Point(-15000,-15000);
                    if(ticks>=2) {
                        object viewer=reportForm.Controls[0];
                        Assert(viewer.GetType().GetProperty("ReportSource").GetValue(viewer,null)!=null,"Crystal viewer has report source");
                        Snap(reportForm,"17_CrystalPreview");captured=true;timer.Stop();reportForm.Close();
                    }
                }
                if(ticks>30) {timer.Stop();throw new Exception("Crystal preview timeout");}
            };
            timer.Start();type.GetMethod("Preview").Invoke(null,new object[]{data});timer.Stop();
        }
        Assert(captured,"Crystal report preview opened and captured");
    }
    [STAThread] static int Main(string[] args) {
        try {
            folder=args[0];Directory.CreateDirectory(folder);Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            var accounts=new TaiKhoanBUS();var menu=new ThucDonBUS();var orders=new DonHangBUS();var operations=new VanHanhBUS();
            string suffix=DateTime.Now.ToString("HHmmss");const string password="BepNhanh@31";
            var admin=accounts.Login("admin",password);
            if(args.Length>1) {var onlyRestaurant=accounts.Login(args[1],password);Crystal(orders.Revenue(onlyRestaurant,DateTime.Today,DateTime.Today));Console.WriteLine("CRYSTAL_CHECKS="+checks);return 0;}
            string customerName="khach.mc"+suffix,restaurantName="quan.mc"+suffix;
            int customerId=accounts.Register(customerName,"Khách minh chứng",password);
            var customer=accounts.Login(customerName,password);Assert(customer.Id==customerId,"register customer with audit trigger enabled");
            int manualRestaurant=menu.SaveRestaurant(admin,0,"Quán kiểm thử tạo mới "+suffix,"Hà Nội",false);
            Assert(manualRestaurant>0,"admin creates restaurant with audit trigger enabled");
            int application=accounts.RegisterRestaurant(restaurantName,"Chủ quán Bếp Quang",password,"Bếp Quang minh chứng","15 Nguyễn Trãi, Hà Nội","0912345678");
            Reject(()=>accounts.Login(restaurantName,password),"pending restaurant login denied");
            using(var form=new BangDieuKhienForm(admin)) {Show(form);Tab(form,"tabApplications");Snap(form,"03_HoSoChoDuyet");form.Close();}
            accounts.Review(admin,application,true,null);var restaurant=accounts.Login(restaurantName,password);
            menu.SaveMenu(restaurant,0,"Cơm gà sốt tiêu","Món chính",59000,true);
            menu.SaveMenu(restaurant,0,"Canh rau theo mùa","Món thêm",15000,true);
            menu.SaveMenu(restaurant,0,"Trà chanh","Đồ uống",12000,true);
            int partnerId=accounts.CreatePartner(admin,"quan.phu"+suffix,"Nhân viên nhà hàng",password,restaurant.NhaHangId);
            Assert(partnerId>0,"create partner account with audit trigger enabled");
            using(var form=new BangDieuKhienForm(customer)) {
                Show(form);Tab(form,"tabCustomer");Get<ComboBox>(form,"restaurant").SelectedValue=restaurant.NhaHangId;Click(form,"btnTimMon");Snap(form,"04_KhachChonMon");form.Close();
            }
            var food=menu.Menu(customer,restaurant.NhaHangId,"Cơm gà").Rows[0];
            int id=orders.Place(customer,restaurant.NhaHangId,new[]{new DongGio {MonId=(int)food["Mã"],Gia=(decimal)food["Đơn giá"],SoLuong=2}},"Khách minh chứng","0912345678","15 Nguyễn Trãi, Hà Nội","Đơn minh chứng quy trình COD");
            Console.WriteLine("EVIDENCE_ORDER="+id+"; RESTAURANT="+restaurant.NhaHangId+"; CUSTOMER="+customerId);
            using(var form=new BangDieuKhienForm(customer)) {Show(form);Tab(form,"tabOrders");Snap(form,"05_KhachDonMoi");form.Close();}
            using(var form=new BangDieuKhienForm(restaurant)) {
                Show(form);Tab(form,"tabMenu");Snap(form,"06_ThucDon");Tab(form,"tabOrders");Snap(form,"07_NhaHangDonMoi");
                Click(form,"btnNhanDon");Assert(orders.List(restaurant,"ACCEPTED").Rows.Count==1,"GUI accept NEW order");
                Tab(form,"tabKitchen");Click(form,"btnBepTai");Snap(form,"08_BepChoCheBien");Click(form,"btnBepBatDau");
                Assert(orders.List(restaurant,"PREPARING").Rows.Count==1,"GUI kitchen starts preparation");Snap(form,"09_BepDangCheBien");
                Click(form,"btnBepXong");Assert(orders.List(restaurant,"READY").Rows.Count==1,"GUI kitchen finishes preparation");Snap(form,"10_BepSanSang");
                Tab(form,"tabOrders");Click(form,"btnTaiDon");Click(form,"btnBatDauGiao");Assert(orders.List(restaurant,"DELIVERING").Rows.Count==1,"GUI starts delivery");Snap(form,"11_DangGiao");
                Click(form,"btnDaGiao");Assert(orders.List(restaurant,"DELIVERED").Rows.Count==1,"GUI completes delivery");Snap(form,"12_GiaoThanhCong");
                Tab(form,"tabRevenue");Click(form,"btnXemDoanhThu");Snap(form,"13_DoanhThuNhaHang");form.Close();
            }
            var revenue=orders.Revenue(restaurant,DateTime.Today,DateTime.Today);var row=revenue.Rows[0];
            Assert((decimal)row["Doanh thu"]==118000m && (decimal)row["Hoa hồng"]==11800m && (decimal)row["Thực nhận"]==106200m,"SQL revenue / commission / net match order totals");
            GridEvidence("Lịch sử đơn #"+id,orders.Detail(customer,id,true),"14_LichSuDon");
            orders.Rate(customer,id,5,"Món ngon, xử lý đúng tiến độ");Reject(()=>menu.DeleteMenu(restaurant,(int)food["Mã"]),"used menu item cannot be deleted");
            var logs=operations.Logs(admin,DateTime.Today,DateTime.Today,"");Assert(logs.Rows.Count>0,"empty log keyword returns records");
            Assert(operations.Logs(admin,DateTime.Today,DateTime.Today,"Đăng nhập").Rows.Count>0,"log keyword matches business operation");
            Assert(operations.Logs(admin,DateTime.Today,DateTime.Today,"NO_MATCH_"+suffix).Rows.Count==0,"unmatched log keyword returns no records");
            using(var form=new BangDieuKhienForm(admin)) {Show(form);Tab(form,"tabLogs");Snap(form,"15_NhatKyNghiepVu");Tab(form,"tabCommission");Snap(form,"16_HoaHongNenTang");Tab(form,"tabAccounts");Snap(form,"18_TaiKhoan");form.Close();}
            using(var form=new BangDieuKhienForm(customer)) {Show(form);Tab(form,"tabOrders");Snap(form,"19_KhachDaGiao");form.Close();}
            Crystal(revenue);
            accounts.Enable(admin,partnerId,false);Reject(()=>accounts.Login("quan.phu"+suffix,password),"locked partner account cannot login");
            File.WriteAllText(Path.Combine(folder,"manifest.txt"),"Order="+id+Environment.NewLine+"RestaurantId="+restaurant.NhaHangId+Environment.NewLine+"Customer="+customerName+Environment.NewLine+"Restaurant="+restaurantName+Environment.NewLine+"Password="+password+Environment.NewLine+"Checks="+checks);
            Console.WriteLine("EVIDENCE_CHECKS="+checks);return 0;
        } catch(Exception e) {Console.Error.WriteLine(e);return 1;}
    }
}
