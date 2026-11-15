USE BepNhanhBTL;
GO
SET XACT_ABORT ON;
BEGIN TRAN;
IF NOT EXISTS(SELECT 1 FROM NhaHang WHERE Ten=N'Bếp Nhà')
 INSERT NhaHang(Ten,DiaChi) VALUES(N'Bếp Nhà',N'12 Nguyễn Trãi, Hà Nội');
IF NOT EXISTS(SELECT 1 FROM NhaHang WHERE Ten=N'Cơm Góc Phố')
 INSERT NhaHang(Ten,DiaChi) VALUES(N'Cơm Góc Phố',N'28 Trần Phú, Hà Nội');
DECLARE @n1 int=(SELECT MIN(Id) FROM NhaHang WHERE Ten=N'Bếp Nhà');
DECLARE @n2 int=(SELECT MIN(Id) FROM NhaHang WHERE Ten=N'Cơm Góc Phố');
IF NOT EXISTS(SELECT 1 FROM MonAn WHERE NhaHangId=@n1 AND Ten=N'Cơm gà sốt tiêu') INSERT MonAn(NhaHangId,Ten,DanhMuc,Gia) VALUES(@n1,N'Cơm gà sốt tiêu',N'Món chính',59000);
IF NOT EXISTS(SELECT 1 FROM MonAn WHERE NhaHangId=@n1 AND Ten=N'Mì trộn bò') INSERT MonAn(NhaHangId,Ten,DanhMuc,Gia) VALUES(@n1,N'Mì trộn bò',N'Món chính',65000);
IF NOT EXISTS(SELECT 1 FROM MonAn WHERE NhaHangId=@n1 AND Ten=N'Trà chanh') INSERT MonAn(NhaHangId,Ten,DanhMuc,Gia) VALUES(@n1,N'Trà chanh',N'Đồ uống',22000);
IF NOT EXISTS(SELECT 1 FROM MonAn WHERE NhaHangId=@n2 AND Ten=N'Cơm sườn nướng') INSERT MonAn(NhaHangId,Ten,DanhMuc,Gia) VALUES(@n2,N'Cơm sườn nướng',N'Món chính',56000);
IF NOT EXISTS(SELECT 1 FROM MonAn WHERE NhaHangId=@n2 AND Ten=N'Canh rong biển') INSERT MonAn(NhaHangId,Ten,DanhMuc,Gia) VALUES(@n2,N'Canh rong biển',N'Món thêm',18000);
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'khach') INSERT NguoiDung(TenDangNhap,HoTen,VaiTro,NhaHangId,Salt,MatKhau) VALUES(N'khach',N'Khách mẫu','CUSTOMER',NULL,0x712695e4fe1ba2dcf2b1f7e25eca98c4,0x8a8ab357c86196eda7a83c983417b6ffa9638d5c26a0d206266979088eb2c0f4);
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'khach2') INSERT NguoiDung(TenDangNhap,HoTen,VaiTro,NhaHangId,Salt,MatKhau) VALUES(N'khach2',N'Khách thứ hai','CUSTOMER',NULL,0x6ba48441ee13a38e68ac9421bec1227e,0x881398158e886026436f3a55991505956fde513cd539b720b113eb850ce7ad5c);
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'nhahang') INSERT NguoiDung(TenDangNhap,HoTen,VaiTro,NhaHangId,Salt,MatKhau) VALUES(N'nhahang',N'Bếp Nhà','RESTAURANT',@n1,0xeac1983b0a1becd61496a51130066589,0x44d1d8710ef7ade80cde43bb57777cebb4897050c3a63f7a30da6218e966adac);
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'nhahang2') INSERT NguoiDung(TenDangNhap,HoTen,VaiTro,NhaHangId,Salt,MatKhau) VALUES(N'nhahang2',N'Cơm Góc Phố','RESTAURANT',@n2,0x0970ab1eaae6c530ce6bcad4c31042fa,0x16650398e4416bf924b854b1612f1f0d744ddcf419b4a06a5eec95fc91762273);
COMMIT;
GO
