using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BepNhanh.BUS;
using BepNhanh.DTO;

namespace BepNhanh.GUI
{
    public sealed partial class BangDieuKhienForm : UngDungForm
    {
        private readonly TaiKhoan user;
        private readonly IThucDonBUS menu=new ThucDonBUS();
        private readonly IDonHangBUS orders=new DonHangBUS();
        private readonly TaiKhoanBUS accounts=new TaiKhoanBUS();
        private readonly List<DongGio> cart=new List<DongGio>();
        private int cartRestaurant;
        public bool DangXuat { get; private set; }

        public BangDieuKhienForm()
        {
            InitializeComponent();
        }

        public BangDieuKhienForm(TaiKhoan user) : this()
        {
            this.user = user;
            string role = user.VaiTro == "CUSTOMER" ? "Khách hàng" : user.VaiTro == "RESTAURANT" ? "Nhà hàng" : "Quản trị";
            Text = "Bếp Nhanh · " + role;
            lblHeader.Text = "BẾP NHANH   /   " + role + "   /   " + user.HoTen;
            ConfigureTabs();
            Shown += (sender, args) => Ui.Run(Build);
        }

        private void DangXuat_Click(object sender, EventArgs e)
        {
            DangXuat = true;
            Close();
        }

        private void ConfigureTabs()
        {
            tabs.TabPages.Clear();
            bool isCustomer=user.VaiTro=="CUSTOMER";
            bool isRestaurant=user.VaiTro=="RESTAURANT";
            btnHuyDon.Visible=isCustomer;btnDanhGia.Visible=isCustomer;
            btnNhanDon.Visible=isRestaurant;btnTuChoi.Visible=isRestaurant;
            btnChuanBi.Visible=false;btnSanSang.Visible=false;
            btnBatDauGiao.Visible=isRestaurant;btnDaGiao.Visible=isRestaurant;btnGiaoThatBai.Visible=isRestaurant;
            if (user.VaiTro == "CUSTOMER") tabs.TabPages.Add(tabCustomer);
            tabOrders.Text = user.VaiTro == "CUSTOMER" ? "Đơn của tôi" : "Đơn hàng";
            if(user.VaiTro!="ADMIN") tabs.TabPages.Add(tabOrders);
            if (user.VaiTro == "RESTAURANT") tabs.TabPages.AddRange(new[]{tabMenu,tabKitchen});
            if (user.VaiTro == "ADMIN") tabs.TabPages.AddRange(new[] { tabApplications, tabRestaurants, tabAccounts,tabLogs,tabCommission });
            if (user.VaiTro == "RESTAURANT") tabs.TabPages.Add(tabRevenue);
        }

        private void Build()
        {
            if(user.VaiTro=="CUSTOMER") CustomerMenu();
            if(user.VaiTro!="ADMIN") AddOrders();
            if(user.VaiTro=="RESTAURANT") { RestaurantMenu();Kitchen(); }
            if(user.VaiTro=="ADMIN") { Applications();Restaurants();Accounts();AdminOperations(); }
            if(user.VaiTro=="RESTAURANT") Revenue();
        }

        private static void Bind(Button button, Action action)
        {
            button.Click += (sender, args) => Ui.Run(action);
        }

        private void CustomerMenu()
        {
            restaurant.DisplayMember = "Tên nhà hàng";
            restaurant.ValueMember = "Mã";
            Action updateCart=()=>cartLabel.Text="Giỏ hàng · "+cart.Sum(i=>i.SoLuong)+" món · "+cart.Sum(i=>i.ThanhTien).ToString("N0")+" đ";
            Action load=()=>gridCustomer.DataSource=restaurant.SelectedValue is int id ? menu.Menu(user,id,search.Text) : null;
            restaurant.DataSource=menu.Restaurants(user);
            restaurant.SelectionChangeCommitted+=(s,e)=>Ui.Run(load);
            Bind(btnTimMon,load);
            Bind(btnTaiNhaHang,()=>{restaurant.DataSource=menu.Restaurants(user);load();});
            Bind(btnThemVaoGio,()=>{
                var row=Ui.Row(gridCustomer);int id=(int)row["Mã"],selected=(int)restaurant.SelectedValue;
                if(cart.Count>0 && cartRestaurant!=selected) throw new InvalidOperationException("Mỗi giỏ chỉ chứa món của một nhà hàng.");
                var existing=cart.Find(x=>x.MonId==id);
                if(existing!=null)
                {
                    if(existing.SoLuong>=99) throw new InvalidOperationException("Tối đa 99 phần mỗi món.");
                    if(existing.Gia!=(decimal)row["Đơn giá"]) throw new InvalidOperationException("Giá đã đổi. Hãy xóa món khỏi giỏ rồi thêm lại.");
                    existing.SoLuong++;
                }
                else cart.Add(new DongGio{MonId=id,Ten=(string)row["Món"],Gia=(decimal)row["Đơn giá"],SoLuong=1});
                cartRestaurant=selected;updateCart();
            });
            Bind(btnMoGio,()=>{ShowCart();updateCart();});
            load();updateCart();
        }

        private void ShowCart()
        {
            using(var form=new Form{Text="Giỏ hàng · Thanh toán khi nhận",ClientSize=new Size(850,425),StartPosition=FormStartPosition.CenterParent})
            {
                Ui.Theme(form);
                var grid=Ui.Grid();var bar=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=51};
                form.Controls.Add(grid);form.Controls.Add(bar);
                Action bind=()=>grid.DataSource=cart.Select(i=>new { Mã=i.MonId,Món=i.Ten,Giá=i.Gia,Số_lượng=i.SoLuong,Thành_tiền=i.ThanhTien }).ToList();
                Ui.Button(bar,"Giảm 1 phần",()=>{
                    if(grid.CurrentRow==null)return;
                    int id=(int)grid.CurrentRow.Cells[0].Value;
                    var item=cart.First(x=>x.MonId==id);
                    if(--item.SoLuong==0)cart.Remove(item);bind();
                });
                Ui.Button(bar,"Xóa giỏ",()=>{cart.Clear();bind();});
                Ui.Button(bar,"Đặt đơn COD",()=>{
                    if(cart.Count==0)throw new InvalidOperationException("Giỏ đang trống.");
                    using(var input=new InputForm("Xác nhận đơn · "+cart.Sum(i=>i.ThanhTien).ToString("N0")+" đ"))
                    {
                        var contact=input.Field("Người nhận");contact.Text=user.HoTen;
                        var phone=input.Field("Điện thoại");var address=input.Field("Địa chỉ giao");var note=input.Field("Ghi chú");
                        int id=0;
                        input.Save(()=>id=orders.Place(user,cartRestaurant,cart,contact.Text,phone.Text,address.Text,note.Text));
                        if(input.ShowDialog(form)==DialogResult.OK)
                        { cart.Clear();MessageBox.Show("Đã đặt đơn #"+id);form.Close(); }
                    }
                });
                bind();form.ShowDialog(this);
            }
        }

        private void AddOrders()
        {
            btnHuyDon.Visible = false;
            btnDanhGia.Visible = false;
            btnNhanDon.Visible = false;
            btnTuChoi.Visible = false;
            btnChuanBi.Visible = false;
            btnSanSang.Visible = false;
            btnBatDauGiao.Visible = false;
            btnDaGiao.Visible = false;
            btnGiaoThatBai.Visible = false;
            state.Items.AddRange(new[]{"Tất cả"}.Concat(DonHangBUS.States).ToArray());
            state.SelectedIndex = 0;
            Action refresh=()=>gridOrders.DataSource=orders.List(user,state.SelectedIndex<=0?"":state.Text);
            Func<int> selected=()=>(int)Ui.Row(gridOrders)["Mã đơn"];
            Bind(btnTaiDon,refresh);
            state.SelectionChangeCommitted+=(s,e)=>Ui.Run(refresh);
            Bind(btnChiTiet,()=>ShowTable("Chi tiết đơn",orders.Detail(user,selected(),false)));
            Bind(btnLichSu,()=>ShowTable("Lịch sử đơn",orders.Detail(user,selected(),true)));
            var actions = new List<(Button button, string next)>();
            void Change(Button button, string label, string next, bool reason)
            {
                button.Visible = true;
                Bind(button, () =>
                {
                int id=selected();
                if(reason)
                {
                    using(var form=new InputForm(label))
                    {
                        var note=form.Field("Lý do");form.Save(()=>orders.Change(user,id,next,note.Text));
                        if(form.ShowDialog(this)!=DialogResult.OK)return;
                    }
                }
                else orders.Change(user,id,next,"");
                refresh();
                });
                actions.Add((button, next));
            }
            if(user.VaiTro=="CUSTOMER")
            {
                Change(btnHuyDon,"Hủy đơn","CANCELLED",true);
                btnDanhGia.Visible = true; Bind(btnDanhGia,()=>{
                    int id=selected();
                    using(var form=new InputForm("Đánh giá đơn"))
                    {
                        var stars=form.Choices("Số sao",new[]{"5","4","3","2","1"});var note=form.Field("Nhận xét");
                        form.Save(()=>orders.Rate(user,id,int.Parse(stars.Text),note.Text));form.ShowDialog(this);
                    }
                });
            }
            if(user.VaiTro=="RESTAURANT")
            {
                Change(btnNhanDon,"Nhận đơn","ACCEPTED",false);Change(btnTuChoi,"Từ chối","CANCELLED",true);

                Change(btnBatDauGiao,"Bắt đầu giao","DELIVERING",false);
                Change(btnDaGiao,"Đã giao","DELIVERED",false);
                Change(btnGiaoThatBai,"Giao thất bại","FAILED",true);
            }
            void UpdateActions()
            {
                var row=(gridOrders.CurrentRow?.DataBoundItem as DataRowView)?.Row;
                string current=row?["Trạng thái"] as string;
                foreach(var item in actions)
                {
                    switch(item.next)
                    {
                        case "CANCELLED":
                        case "ACCEPTED": item.button.Enabled=current=="NEW"; break;
                        case "PREPARING": item.button.Enabled=current=="ACCEPTED"; break;
                        case "READY": item.button.Enabled=current=="PREPARING"; break;
                        case "DELIVERING": item.button.Enabled=current=="READY"; break;
                        case "DELIVERED":
                        case "FAILED": item.button.Enabled=current=="DELIVERING"; break;
                    }
                }
            }
            gridOrders.SelectionChanged+=(s,e)=>UpdateActions();
            refresh();
            UpdateActions();
        }

        private void RestaurantMenu()
        {
            Action reload=()=>gridMenu.DataSource=menu.Menu(user,user.NhaHangId,"");
            Action<DataRow> edit=row=>{
                using(var form=new InputForm("Món ăn"))
                {
                    var name=form.Field("Tên món");var category=form.Field("Danh mục");var price=form.Field("Đơn giá (đồng, nhập số)");
                    var flag=form.Flag("Còn món",row==null || (bool)row["Còn món"]);
                    if(row!=null){ name.Text=(string)row["Món"];category.Text=(string)row["Danh mục"];price.Text=((decimal)row["Đơn giá"]).ToString("0"); }
                    form.Save(()=>menu.SaveMenu(user,row==null?0:(int)row["Mã"],name.Text,category.Text,decimal.Parse(price.Text),flag.Checked));
                    if(form.ShowDialog(this)==DialogResult.OK)reload();
                }
            };
            Bind(btnThemMon,()=>edit(null));
            Bind(btnSuaMon,()=>edit(Ui.Row(gridMenu)));
            Bind(btnXoaMon, () =>
            {
                var row = Ui.Row(gridMenu);
                if (MessageBox.Show(this, "Xóa món " + row["Món"] + " khỏi thực đơn?", "Xóa món",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                menu.DeleteMenu(user, (int)row["Mã"]);
                reload();
            });
            Bind(btnTaiThucDon,reload);
            reload();
        }

        private void Applications()
        {
            Action reload = () => gridApplications.DataSource = accounts.Applications(user);
            Bind(btnTaiHoSo, reload);
            Bind(btnDuyetHoSo, () =>
            {
                var row = Ui.Row(gridApplications);
                if (MessageBox.Show(this, "Duyệt hồ sơ của " + row["Nhà hàng"] + "?", "Duyệt nhà hàng",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return;
                accounts.Review(user, (int)row["Mã"], true, null);
                reload();
                gridRestaurants.DataSource = menu.Restaurants(user);
                gridAccounts.DataSource = accounts.List(user);
            });
            Bind(btnTuChoiHoSo, () =>
            {
                int id = (int)Ui.Row(gridApplications)["Mã"];
                using (var form = new InputForm("Từ chối hồ sơ nhà hàng"))
                {
                    var reason = form.Field("Lý do từ chối");
                    form.Save(() => accounts.Review(user, id, false, reason.Text));
                    if (form.ShowDialog(this) == DialogResult.OK) reload();
                }
            });
            reload();
        }

        private void Restaurants()
        {
            Action reload=()=>gridRestaurants.DataSource=menu.Restaurants(user);
            Action<DataRow> edit=row=>{
                using(var form=new InputForm("Nhà hàng"))
                {
                    var name=form.Field("Tên nhà hàng");var address=form.Field("Địa chỉ");
                    var active=form.Flag("Hoạt động",row==null || (bool)row["Hoạt động"]);
                    if(row!=null) {name.Text=(string)row["Tên nhà hàng"];address.Text=(string)row["Địa chỉ"];}
                    form.Save(()=>menu.SaveRestaurant(user,row==null?0:(int)row["Mã"],name.Text,address.Text,active.Checked));
                    if(form.ShowDialog(this)==DialogResult.OK)reload();
                }
            };
            Bind(btnThemNhaHang,()=>edit(null));Bind(btnSuaNhaHang,()=>edit(Ui.Row(gridRestaurants)));
            reload();
        }

        private void Accounts()
        {
            Action reload=()=>gridAccounts.DataSource=accounts.List(user);
            Bind(btnDoiTrangThaiTaiKhoan,()=>{
                var row=Ui.Row(gridAccounts);
                if(MessageBox.Show("Đổi trạng thái của "+row["Tên đăng nhập"]+"?","Tài khoản",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                accounts.Enable(user,(int)row["Mã"],!(bool)row["Hoạt động"]);reload();
            });
            Bind(btnTaoDoiTac,()=>{
                using(var form=new InputForm("Tạo tài khoản nhà hàng"))
                {
                    var username=form.Field("Tên đăng nhập");var name=form.Field("Họ tên");var password=form.Field("Mật khẩu",true);
                    var restaurant=form.Choices("Nhà hàng",menu.Restaurants(user),"Tên nhà hàng","Mã");
                    form.Save(()=>accounts.CreatePartner(user,username.Text,name.Text,password.Text,
                        restaurant.SelectedValue is int restaurantId?(int?)restaurantId:null));
                    if(form.ShowDialog(this)==DialogResult.OK)reload();
                }
            });
            Bind(btnTaiTaiKhoan,reload);reload();
        }

        private void Revenue()
        {
            from.Value = DateTime.Today.AddDays(-30);
            Action reload=()=>{
                var results=orders.Revenue(user,from.Value,to.Value);
                gridRevenue.DataSource=results;total.Text="Tổng COD đã giao: "+results.Rows.Cast<DataRow>().Sum(row=>(decimal)row["Doanh thu"]).ToString("N0")+" đ";
            };
            Bind(btnXemCrystal,()=>{reload();CrystalRevenueReport.Preview((DataTable)gridRevenue.DataSource);});
            Bind(btnXuatDoanhThu, () =>
            {
                reload();
                var results = (DataTable)gridRevenue.DataSource;
                if (results.Rows.Count == 0)
                {
                    MessageBox.Show(this, "Không có đơn đã giao trong khoảng ngày đã chọn.", "Doanh thu");
                    return;
                }
                using (var dialog = new SaveFileDialog
                {
                    Filter = "Tệp PDF (*.pdf)|*.pdf",
                    FileName = "BepNhanh_DoanhThu.pdf"
                })
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    CrystalRevenueReport.Export(results, dialog.FileName);
                    MessageBox.Show(this, "Đã lưu báo cáo doanh thu.", "Doanh thu");
                }
            });
            Bind(btnXemDoanhThu,reload);reload();
        }


        private void Kitchen()
        {
            var service=new VanHanhBUS();
            Action reload=()=>gridKitchen.DataSource=service.Kitchen(user);
            Bind(btnBepTai,reload);
            Bind(btnBepBatDau,()=>{orders.Change(user,(int)Ui.Row(gridKitchen)["Mã đơn"],"PREPARING","Bếp bắt đầu chế biến");reload();});
            Bind(btnBepXong,()=>{orders.Change(user,(int)Ui.Row(gridKitchen)["Mã đơn"],"READY","Bếp hoàn tất chế biến");reload();});
            gridKitchen.SelectionChanged+=(s,e)=>{
                var row=(gridKitchen.CurrentRow?.DataBoundItem as DataRowView)?.Row;
                btnBepBatDau.Enabled=(string)row?["Trạng thái"]=="ACCEPTED";
                btnBepXong.Enabled=(string)row?["Trạng thái"]=="PREPARING";
            };
            reload();
        }
        private void AdminOperations()
        {
            var service=new VanHanhBUS();
            logFrom.Value=DateTime.Today.AddDays(-30);
            feeFrom.Value=DateTime.Today.AddDays(-30);
            Action logs=()=>gridLogs.DataSource=service.Logs(user,logFrom.Value,logTo.Value,logKeyword.Text);
            Action fees=()=>gridCommission.DataSource=service.Commission(user,feeFrom.Value,feeTo.Value);
            Bind(btnLogTai,logs);Bind(btnFeeTai,fees);logs();fees();
        }

        private void ShowTable(string title,DataTable data)
        {
            using(var dialog=new Form { Text=title,ClientSize=new Size(850,430),StartPosition=FormStartPosition.CenterParent })
            { Ui.Theme(dialog);var grid=Ui.Grid();grid.DataSource=data;dialog.Controls.Add(grid);dialog.ShowDialog(this); }
        }
    }
}
