using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using BepNhanh.DAL;
class SqlProof {
 static string folder;
 static void Save(DataTable table,string name,string title) {
  using(var form=new Form {Text=title,Font=new Font("Segoe UI",11),StartPosition=FormStartPosition.Manual,Location=new Point(-15000,-15000),ClientSize=new Size(1250,420),ShowInTaskbar=false}) {
   var grid=new DataGridView {DataSource=table,Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,RowHeadersVisible=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White,AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells};form.Controls.Add(grid);form.Show();Application.DoEvents();
   using(var bitmap=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(Path.Combine(folder,name+".png"));}form.Close();
  }
 }
 [STAThread] static int Main(string[] args) {
  try {
   Application.EnableVisualStyles();folder=args[0];int order=int.Parse(args[1]);
   var result=SqlStore.Read(@"SELECT d.Id AS [Mã đơn],d.TrangThai AS [Trạng thái],d.TongTien AS [Tổng tiền đơn],SUM(c.DonGia*c.SoLuong) AS [Tổng chi tiết],SUM(ROUND(c.DonGia*c.SoLuong*c.TyLeHoaHong/100,0)) AS [Hoa hồng],SUM(c.DonGia*c.SoLuong-ROUND(c.DonGia*c.SoLuong*c.TyLeHoaHong/100,0)) AS [Thực nhận] FROM DonHang d JOIN ChiTietDon c ON c.DonId=d.Id WHERE d.Id=@p0 GROUP BY d.Id,d.TrangThai,d.TongTien",order);
   var row=result.Rows[0];if((decimal)row["Tổng tiền đơn"]!=118000m || (decimal)row["Tổng chi tiết"]!=118000m || (decimal)row["Hoa hồng"]!=11800m || (decimal)row["Thực nhận"]!=106200m)throw new Exception("SQL totals mismatch");
   Console.WriteLine("PASS SQL order totals, commission and net reconciled");Save(result,"21_SQLDoiChieuDon","SQL Server - Đối chiếu đơn minh chứng");
   var years=SqlStore.Read(@"SELECT YEAR(TaoLuc) AS [Năm],COUNT(*) AS [Số đơn],SUM(CASE WHEN TrangThai='DELIVERED' THEN 1 ELSE 0 END) AS [Đã giao],SUM(CASE WHEN TrangThai='CANCELLED' THEN 1 ELSE 0 END) AS [Đã hủy],SUM(CASE WHEN TrangThai='FAILED' THEN 1 ELSE 0 END) AS [Giao thất bại] FROM DonHang WHERE GhiChu LIKE N'[[]SIM5Y]%' GROUP BY YEAR(TaoLuc) ORDER BY YEAR(TaoLuc)");
   int count=0;foreach(DataRow y in years.Rows){count+=(int)y["Số đơn"];if((int)y["Số đơn"]!=72)throw new Exception("Year count mismatch");}if(count!=360 || years.Rows.Count!=5)throw new Exception("Simulation count mismatch");Console.WriteLine("PASS simulation has 360 orders, 72 per year after two runs");Save(years,"22_SQLMoPhong5Nam","SQL Server - Đối chiếu dữ liệu mô phỏng 2022-2026");
   var mismatches=SqlStore.Read(@"SELECT COUNT(*) AS [Đơn lệch tổng tiền] FROM (SELECT d.Id FROM DonHang d JOIN ChiTietDon c ON c.DonId=d.Id GROUP BY d.Id,d.TongTien HAVING d.TongTien<>SUM(c.DonGia*c.SoLuong)) x");if((int)mismatches.Rows[0][0]!=0)throw new Exception("Order detail totals mismatch");Console.WriteLine("PASS all order totals equal detail totals");
   var history=SqlStore.Read("SELECT COUNT(*) AS [Số bước lịch sử] FROM LichSuDon WHERE DonId=@p0",order);if((int)history.Rows[0][0]!=7)throw new Exception("History mismatch");Console.WriteLine("PASS evidence order retains 6 states and rating history");
   Console.WriteLine("SQL_PROOF_CHECKS=4");return 0;
  }catch(Exception e){Console.Error.WriteLine(e);return 1;}
 }
}
