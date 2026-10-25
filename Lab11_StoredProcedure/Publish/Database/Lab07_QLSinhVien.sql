SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
GO
IF DB_ID(N'QLSinhVien') IS NULL CREATE DATABASE QLSinhVien;
GO
USE QLSinhVien;
GO
IF OBJECT_ID('dbo.Khoa') IS NULL CREATE TABLE dbo.Khoa(MaKhoa varchar(10) PRIMARY KEY,TenKhoa nvarchar(100) NOT NULL UNIQUE);
IF OBJECT_ID('dbo.SinhVien') IS NULL CREATE TABLE dbo.SinhVien(MaSV varchar(15) PRIMARY KEY,HoTen nvarchar(100) NOT NULL,NgaySinh date NOT NULL,GioiTinh bit NOT NULL,MaKhoa varchar(10) NOT NULL REFERENCES dbo.Khoa(MaKhoa),DiemTB decimal(4,2) NOT NULL DEFAULT 0 CHECK(DiemTB BETWEEN 0 AND 10),Email varchar(100) NULL,IsActive bit NOT NULL DEFAULT 1,RowVersion rowversion);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='UX_SinhVien_Email') CREATE UNIQUE INDEX UX_SinhVien_Email ON dbo.SinhVien(Email) WHERE Email IS NOT NULL;
IF OBJECT_ID('dbo.HocPhan') IS NULL CREATE TABLE dbo.HocPhan(MaHP varchar(10) PRIMARY KEY,TenHP nvarchar(120) NOT NULL,SoTinChi int NOT NULL CHECK(SoTinChi BETWEEN 1 AND 6));
IF OBJECT_ID('dbo.DangKy') IS NULL CREATE TABLE dbo.DangKy(MaSV varchar(15) NOT NULL REFERENCES dbo.SinhVien(MaSV),MaHP varchar(10) NOT NULL REFERENCES dbo.HocPhan(MaHP),HocKy int NOT NULL CHECK(HocKy BETWEEN 1 AND 3),Diem decimal(4,2) NULL CHECK(Diem BETWEEN 0 AND 10),NgayDangKy datetime2 NOT NULL DEFAULT SYSDATETIME(),PRIMARY KEY(MaSV,MaHP));
IF OBJECT_ID('dbo.LichSuChuyenKhoa') IS NULL CREATE TABLE dbo.LichSuChuyenKhoa(Id int IDENTITY PRIMARY KEY,MaSV varchar(15) NOT NULL,MaKhoaCu varchar(10) NOT NULL,MaKhoaMoi varchar(10) NOT NULL,ThoiDiem datetime2 NOT NULL DEFAULT SYSDATETIME());
IF OBJECT_ID('dbo.AuditLog') IS NULL CREATE TABLE dbo.AuditLog(Id int IDENTITY PRIMARY KEY,NguoiDung nvarchar(100) NOT NULL,ThoiDiem datetime2 NOT NULL DEFAULT SYSDATETIME(),ThaoTac nvarchar(100) NOT NULL,DoiTuong nvarchar(100) NOT NULL,ChiTiet nvarchar(1000));
IF OBJECT_ID('dbo.TaiKhoan') IS NULL CREATE TABLE dbo.TaiKhoan(TenDangNhap varchar(50) PRIMARY KEY,Salt varbinary(32) NOT NULL,PasswordHash varbinary(32) NOT NULL,VaiTro varchar(20) NOT NULL CHECK(VaiTro IN('Admin','Viewer')));
GO
IF NOT EXISTS(SELECT 1 FROM dbo.Khoa) INSERT dbo.Khoa VALUES('CNTT',N'Công nghệ thông tin'),('OTO',N'Công nghệ kỹ thuật ô tô'),('KT',N'Kinh tế');
IF NOT EXISTS(SELECT 1 FROM dbo.HocPhan) INSERT dbo.HocPhan VALUES('NET',N'Lập trình .NET',3),('SQL',N'Cơ sở dữ liệu',3),('OOP',N'Lập trình hướng đối tượng',3),('WEB',N'Lập trình Web',3),('ENG',N'Tiếng Anh',2);
DECLARE @i int=1;
WHILE @i<=24
BEGIN
 DECLARE @ma varchar(15)='SV'+RIGHT('000'+CAST(@i AS varchar(3)),3);
 IF NOT EXISTS(SELECT 1 FROM dbo.SinhVien WHERE MaSV=@ma)
 INSERT dbo.SinhVien(MaSV,HoTen,NgaySinh,GioiTinh,MaKhoa,DiemTB,Email) VALUES(@ma,CHOOSE((@i-1)%8+1,N'Nguyễn An',N'Trần Bình',N'Lê Chi',N'Phạm Dũng',N'Vũ Hà',N'Hoàng Linh',N'Đỗ Minh',N'Tạ Vinh')+' '+CAST(@i AS nvarchar(3)),DATEFROMPARTS(2003+@i%4,1+@i%12,1+@i%27),@i%2,CHOOSE((@i-1)%3+1,'CNTT','OTO','KT'),CAST(4+@i%13*.5 AS decimal(4,2)),LOWER(@ma)+'@eaut.edu.vn');
 IF NOT EXISTS(SELECT 1 FROM dbo.DangKy WHERE MaSV=@ma AND MaHP='NET') INSERT dbo.DangKy(MaSV,MaHP,HocKy,Diem)VALUES(@ma,'NET',1,5+@i%11*.5);
 SET @i+=1;
END;
GO
CREATE OR ALTER VIEW dbo.vw_BaoCaoSinhVien AS SELECT s.MaSV,s.HoTen,s.NgaySinh,CASE s.GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END GioiTinh,s.MaKhoa,k.TenKhoa,s.DiemTB,s.Email FROM dbo.SinhVien s JOIN dbo.Khoa k ON s.MaKhoa=k.MaKhoa WHERE s.IsActive=1;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SinhVien_Insert @MaSV varchar(15),@HoTen nvarchar(100),@NgaySinh date,@GioiTinh bit,@MaKhoa varchar(10),@DiemTB decimal(4,2),@Email varchar(100)=NULL AS
BEGIN
 SET NOCOUNT ON;
 IF EXISTS(SELECT 1 FROM dbo.SinhVien WHERE MaSV=@MaSV) THROW 50001,N'Mã sinh viên đã tồn tại.',1;
 INSERT dbo.SinhVien(MaSV,HoTen,NgaySinh,GioiTinh,MaKhoa,DiemTB,Email)VALUES(@MaSV,@HoTen,@NgaySinh,@GioiTinh,@MaKhoa,@DiemTB,@Email);
 SELECT CAST(1 AS int);
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SinhVien_Update @MaSV varchar(15),@HoTen nvarchar(100),@NgaySinh date,@GioiTinh bit,@MaKhoa varchar(10),@DiemTB decimal(4,2),@Email varchar(100)=NULL,@Version binary(8)=NULL AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.SinhVien SET HoTen=@HoTen,NgaySinh=@NgaySinh,GioiTinh=@GioiTinh,MaKhoa=@MaKhoa,DiemTB=@DiemTB,Email=@Email WHERE MaSV=@MaSV AND (@Version IS NULL OR RowVersion=@Version) AND IsActive=1;
 IF @@ROWCOUNT=0 THROW 50002,N'Mã không tồn tại hoặc dữ liệu đã được người khác sửa. Tải lại trước khi sửa.',1;
 SELECT CAST(1 AS int);
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SinhVien_Delete @MaSV varchar(15) AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.SinhVien SET IsActive=0 WHERE MaSV=@MaSV AND IsActive=1;
 IF @@ROWCOUNT=0 THROW 50003,N'Không tìm thấy sinh viên đang hoạt động.',1;
 SELECT CAST(1 AS int);
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SinhVien_TheoKhoa @MaKhoa varchar(10)=NULL AS SELECT * FROM dbo.vw_BaoCaoSinhVien WHERE @MaKhoa IS NULL OR MaKhoa=@MaKhoa ORDER BY HoTen,MaSV;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SinhVien_Tim @TuKhoa nvarchar(100)=NULL,@MaKhoa varchar(10)=NULL AS SELECT * FROM dbo.vw_BaoCaoSinhVien WHERE (@TuKhoa IS NULL OR HoTen LIKE N'%'+@TuKhoa+N'%' OR MaSV LIKE '%'+@TuKhoa+'%')AND(@MaKhoa IS NULL OR MaKhoa=@MaKhoa)ORDER BY HoTen,MaSV;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SinhVien_InsertOutput @MaSV varchar(15),@HoTen nvarchar(100),@NgaySinh date,@GioiTinh bit,@MaKhoa varchar(10),@DiemTB decimal(4,2),@Email varchar(100)=NULL,@Tong int OUTPUT AS
BEGIN
 SET NOCOUNT ON;
 INSERT dbo.SinhVien(MaSV,HoTen,NgaySinh,GioiTinh,MaKhoa,DiemTB,Email)VALUES(@MaSV,@HoTen,@NgaySinh,@GioiTinh,@MaKhoa,@DiemTB,@Email);
 SELECT @Tong=COUNT(*) FROM dbo.SinhVien WHERE IsActive=1;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Khoa_Save @MaKhoa varchar(10),@TenKhoa nvarchar(100),@Edit bit AS
BEGIN
 SET NOCOUNT ON;
 IF @Edit=1 BEGIN UPDATE dbo.Khoa SET TenKhoa=@TenKhoa WHERE MaKhoa=@MaKhoa;IF @@ROWCOUNT=0 THROW 50004,N'Không tìm thấy khoa.',1;END
 ELSE INSERT dbo.Khoa VALUES(@MaKhoa,@TenKhoa);
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Khoa_Delete @MaKhoa varchar(10) AS
BEGIN
 IF EXISTS(SELECT 1 FROM dbo.SinhVien WHERE MaKhoa=@MaKhoa) THROW 50005,N'Khoa đang có sinh viên, không thể xóa.',1;
 DELETE dbo.Khoa WHERE MaKhoa=@MaKhoa;
 IF @@ROWCOUNT=0 THROW 50004,N'Không tìm thấy khoa.',1;
END;
GO

GO
INSERT dbo.DangKy(MaSV,MaHP,HocKy,Diem) SELECT s.MaSV,CASE CONVERT(int,RIGHT(s.MaSV,3))%4 WHEN 0 THEN 'SQL' WHEN 1 THEN 'OOP' WHEN 2 THEN 'WEB' ELSE 'ENG' END,1+CONVERT(int,RIGHT(s.MaSV,3))%3,5+CONVERT(int,RIGHT(s.MaSV,3))%11*.5 FROM dbo.SinhVien s WHERE s.MaSV LIKE 'SV[0-9][0-9][0-9]' AND NOT EXISTS(SELECT 1 FROM dbo.DangKy d WHERE d.MaSV=s.MaSV AND d.MaHP=CASE CONVERT(int,RIGHT(s.MaSV,3))%4 WHEN 0 THEN 'SQL' WHEN 1 THEN 'OOP' WHEN 2 THEN 'WEB' ELSE 'ENG' END);
GO
