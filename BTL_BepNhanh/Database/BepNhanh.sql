IF DB_ID(N'BepNhanhBTL') IS NULL CREATE DATABASE BepNhanhBTL;
GO
USE BepNhanhBTL;
GO
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
SET XACT_ABORT ON;
BEGIN TRAN;
IF OBJECT_ID('dbo.NhaHang') IS NULL
CREATE TABLE NhaHang(Id int IDENTITY PRIMARY KEY, Ten nvarchar(100) NOT NULL, DiaChi nvarchar(250) NOT NULL, HoatDong bit NOT NULL DEFAULT 1);
IF OBJECT_ID('dbo.NguoiDung') IS NULL
CREATE TABLE NguoiDung(Id int IDENTITY PRIMARY KEY, TenDangNhap nvarchar(40) NOT NULL UNIQUE, HoTen nvarchar(100) NOT NULL,
 VaiTro varchar(12) NOT NULL CHECK(VaiTro IN ('CUSTOMER','RESTAURANT','ADMIN')), NhaHangId int NULL REFERENCES NhaHang(Id),
 Salt binary(16) NOT NULL, MatKhau binary(32) NOT NULL, HoatDong bit NOT NULL DEFAULT 1,
 CHECK((VaiTro='RESTAURANT' AND NhaHangId IS NOT NULL) OR (VaiTro<>'RESTAURANT' AND NhaHangId IS NULL)));
IF OBJECT_ID('dbo.HoSoNhaHang') IS NULL
CREATE TABLE dbo.HoSoNhaHang(
 NguoiDungId int PRIMARY KEY REFERENCES dbo.NguoiDung(Id),
 DienThoai nvarchar(20) NOT NULL,
 TrangThai varchar(10) NOT NULL DEFAULT 'PENDING' CHECK(TrangThai IN ('PENDING','APPROVED','REJECTED')),
 GuiLuc datetime2 NOT NULL DEFAULT SYSDATETIME(),
 DuyetLuc datetime2 NULL,
 NguoiDuyetId int NULL REFERENCES dbo.NguoiDung(Id),
 LyDo nvarchar(250) NULL);
IF OBJECT_ID('dbo.MonAn') IS NULL
CREATE TABLE MonAn(Id int IDENTITY PRIMARY KEY, NhaHangId int NOT NULL REFERENCES NhaHang(Id), Ten nvarchar(100) NOT NULL,
 DanhMuc nvarchar(60) NOT NULL, Gia decimal(12,0) NOT NULL CHECK(Gia>0), ConMon bit NOT NULL DEFAULT 1, UNIQUE(Id,NhaHangId));
IF OBJECT_ID('dbo.DonHang') IS NULL
CREATE TABLE DonHang(Id int IDENTITY PRIMARY KEY, KhachId int NOT NULL REFERENCES NguoiDung(Id), NhaHangId int NOT NULL REFERENCES NhaHang(Id),
 NguoiNhan nvarchar(100) NOT NULL, DienThoai nvarchar(20) NOT NULL, DiaChi nvarchar(250) NOT NULL, GhiChu nvarchar(250) NOT NULL DEFAULT N'',
 TongTien decimal(16,0) NOT NULL CHECK(TongTien>0), TaoLuc datetime2 NOT NULL DEFAULT SYSDATETIME(), GiaoLuc datetime2 NULL,
 TrangThai varchar(12) NOT NULL CHECK(TrangThai IN ('NEW','ACCEPTED','PREPARING','READY','DELIVERING','DELIVERED','CANCELLED','FAILED')),
 UNIQUE(Id,NhaHangId));
IF OBJECT_ID('dbo.ChiTietDon') IS NULL
CREATE TABLE ChiTietDon(DonId int NOT NULL, MonId int NOT NULL, NhaHangId int NOT NULL,
 TenMon nvarchar(100) NOT NULL, DonGia decimal(12,0) NOT NULL CHECK(DonGia>0), SoLuong int NOT NULL CHECK(SoLuong BETWEEN 1 AND 99),
 PRIMARY KEY(DonId,MonId), FOREIGN KEY(DonId,NhaHangId) REFERENCES DonHang(Id,NhaHangId),
 FOREIGN KEY(MonId,NhaHangId) REFERENCES MonAn(Id,NhaHangId));
IF OBJECT_ID('dbo.LichSuDon') IS NULL
CREATE TABLE LichSuDon(Id int IDENTITY PRIMARY KEY, DonId int NOT NULL REFERENCES DonHang(Id), NguoiDungId int NOT NULL REFERENCES NguoiDung(Id),
 TuTrangThai varchar(12) NULL, DenTrangThai varchar(12) NOT NULL, SuKien nvarchar(250) NOT NULL, ThoiDiem datetime2 NOT NULL DEFAULT SYSDATETIME());
IF OBJECT_ID('dbo.DanhGia') IS NULL
CREATE TABLE DanhGia(DonId int PRIMARY KEY REFERENCES DonHang(Id), Sao tinyint NOT NULL CHECK(Sao BETWEEN 1 AND 5), NoiDung nvarchar(250) NOT NULL);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_DonHang_Khach')
CREATE INDEX IX_DonHang_Khach ON DonHang(KhachId,Id);
IF NOT EXISTS(SELECT 1 FROM sys.indexes WHERE name='IX_DonHang_NhaHang')
CREATE INDEX IX_DonHang_NhaHang ON DonHang(NhaHangId,Id);
COMMIT;
GO

SET XACT_ABORT ON;
BEGIN TRAN;
IF NOT EXISTS(SELECT 1 FROM NguoiDung WHERE TenDangNhap=N'admin') INSERT NguoiDung(TenDangNhap,HoTen,VaiTro,NhaHangId,Salt,MatKhau) VALUES(N'admin',N'Quản trị demo','ADMIN',NULL,0x159c0dfe49778aecfc6ef2f8a017cd09,0xadff3b43f9d473e9873deb48f2e0cf530148554648d6763d2a5ac1c0c5c3a719);
COMMIT;
GO



CREATE OR ALTER PROCEDURE dbo.usp_BaoCaoDoanhThu
    @NhaHangId int,
    @TuNgay datetime2,
    @DenTruocNgay datetime2
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CONVERT(date, d.GiaoLuc) AS [Ngày giao], n.Ten AS [Nhà hàng],
           COUNT(*) AS [Số đơn], SUM(d.TongTien) AS [Doanh thu]
    FROM dbo.DonHang d JOIN dbo.NhaHang n ON n.Id = d.NhaHangId
    WHERE d.TrangThai = 'DELIVERED'
      AND d.GiaoLuc >= @TuNgay AND d.GiaoLuc < @DenTruocNgay
      AND (@NhaHangId = 0 OR d.NhaHangId = @NhaHangId)
    GROUP BY CONVERT(date, d.GiaoLuc), n.Id, n.Ten
    ORDER BY [Ngày giao], n.Ten;
END;
GO

-- Upgrade preserves existing orders. Old order lines use 0% where no historical fee was recorded.
IF COL_LENGTH('dbo.MonAn','TyLeHoaHong') IS NULL
 ALTER TABLE dbo.MonAn ADD TyLeHoaHong decimal(5,2) NOT NULL CONSTRAINT DF_MonAn_HoaHong DEFAULT 10 CHECK(TyLeHoaHong BETWEEN 0 AND 100);
IF COL_LENGTH('dbo.ChiTietDon','TyLeHoaHong') IS NULL
 ALTER TABLE dbo.ChiTietDon ADD TyLeHoaHong decimal(5,2) NOT NULL CONSTRAINT DF_ChiTietDon_HoaHong DEFAULT 0 CHECK(TyLeHoaHong BETWEEN 0 AND 100);
IF OBJECT_ID('dbo.NhatKyNghiepVu') IS NULL
 CREATE TABLE dbo.NhatKyNghiepVu(
 Id bigint IDENTITY PRIMARY KEY, ThoiDiem datetime2 NOT NULL DEFAULT SYSDATETIME(),
 NguoiDungId int NULL REFERENCES dbo.NguoiDung(Id), NghiepVu nvarchar(80) NOT NULL,
 DoiTuong nvarchar(120) NOT NULL, NoiDung nvarchar(500) NOT NULL, KetQua nvarchar(30) NOT NULL);
GO
CREATE OR ALTER PROCEDURE dbo.usp_HoaHong
 @TuNgay datetime2, @DenTruocNgay datetime2
AS
BEGIN
 SET NOCOUNT ON;
 SELECT CONVERT(date,d.GiaoLuc) AS [Ngày giao],n.Ten AS [Nhà hàng],
 COUNT(DISTINCT d.Id) AS [Số đơn],
 SUM(ROUND(c.DonGia*c.SoLuong*c.TyLeHoaHong/100,0)) AS [Hoa hồng]
 FROM dbo.DonHang d JOIN dbo.ChiTietDon c ON c.DonId=d.Id JOIN dbo.NhaHang n ON n.Id=d.NhaHangId
 WHERE d.TrangThai='DELIVERED' AND d.GiaoLuc>=@TuNgay AND d.GiaoLuc<@DenTruocNgay
 GROUP BY CONVERT(date,d.GiaoLuc),n.Id,n.Ten ORDER BY [Ngày giao];
END;
GO
CREATE OR ALTER PROCEDURE dbo.usp_BaoCaoDoanhThu
 @NhaHangId int, @TuNgay datetime2, @DenTruocNgay datetime2
AS
BEGIN
 SET NOCOUNT ON;
 IF @NhaHangId<=0 THROW 50001,N'Chọn nhà hàng cụ thể.',1;
 SELECT CONVERT(date,d.GiaoLuc) AS [Ngày giao],n.Ten AS [Nhà hàng],
 COUNT(DISTINCT d.Id) AS [Số đơn],
 SUM(c.DonGia*c.SoLuong) AS [Doanh thu],
 SUM(ROUND(c.DonGia*c.SoLuong*c.TyLeHoaHong/100,0)) AS [Hoa hồng],
 SUM(c.DonGia*c.SoLuong-ROUND(c.DonGia*c.SoLuong*c.TyLeHoaHong/100,0)) AS [Thực nhận]
 FROM dbo.DonHang d JOIN dbo.ChiTietDon c ON c.DonId=d.Id JOIN dbo.NhaHang n ON n.Id=d.NhaHangId
 WHERE d.NhaHangId=@NhaHangId AND d.TrangThai='DELIVERED'
 AND d.GiaoLuc>=@TuNgay AND d.GiaoLuc<@DenTruocNgay
 GROUP BY CONVERT(date,d.GiaoLuc),n.Id,n.Ten ORDER BY [Ngày giao];
END;
GO

CREATE OR ALTER TRIGGER dbo.tr_Log_MonAn ON dbo.MonAn AFTER INSERT,UPDATE,DELETE AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @actor int=TRY_CONVERT(int,SESSION_CONTEXT(N'ActorId'));
 INSERT dbo.NhatKyNghiepVu(NguoiDungId,NghiepVu,DoiTuong,NoiDung,KetQua)
 SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE Id=@actor) THEN @actor END,
 CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N'Cập nhật'
 WHEN EXISTS(SELECT 1 FROM inserted) THEN N'Tạo mới' ELSE N'Xóa' END,
 N'MonAn',LEFT(CONCAT(N'Mã đối tượng ',(SELECT STRING_AGG(CONVERT(nvarchar(max),Id),N',') FROM (SELECT Id FROM inserted UNION SELECT Id FROM deleted) ids),N'. Thêm/sửa ',(SELECT COUNT(*) FROM inserted),N' dòng; dữ liệu trước ',(SELECT COUNT(*) FROM deleted),N' dòng'),500),N'Thành công';
END;
GO

CREATE OR ALTER TRIGGER dbo.tr_Log_NguoiDung ON dbo.NguoiDung AFTER INSERT,UPDATE,DELETE AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @actor int=TRY_CONVERT(int,SESSION_CONTEXT(N'ActorId'));
 INSERT dbo.NhatKyNghiepVu(NguoiDungId,NghiepVu,DoiTuong,NoiDung,KetQua)
 SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE Id=@actor) THEN @actor END,
 CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N'Cập nhật'
 WHEN EXISTS(SELECT 1 FROM inserted) THEN N'Tạo mới' ELSE N'Xóa' END,
 N'NguoiDung',LEFT(CONCAT(N'Mã đối tượng ',(SELECT STRING_AGG(CONVERT(nvarchar(max),Id),N',') FROM (SELECT Id FROM inserted UNION SELECT Id FROM deleted) ids),N'. Thêm/sửa ',(SELECT COUNT(*) FROM inserted),N' dòng; dữ liệu trước ',(SELECT COUNT(*) FROM deleted),N' dòng'),500),N'Thành công';
END;
GO

CREATE OR ALTER TRIGGER dbo.tr_Log_NhaHang ON dbo.NhaHang AFTER INSERT,UPDATE,DELETE AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @actor int=TRY_CONVERT(int,SESSION_CONTEXT(N'ActorId'));
 INSERT dbo.NhatKyNghiepVu(NguoiDungId,NghiepVu,DoiTuong,NoiDung,KetQua)
 SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE Id=@actor) THEN @actor END,
 CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N'Cập nhật'
 WHEN EXISTS(SELECT 1 FROM inserted) THEN N'Tạo mới' ELSE N'Xóa' END,
 N'NhaHang',LEFT(CONCAT(N'Mã đối tượng ',(SELECT STRING_AGG(CONVERT(nvarchar(max),Id),N',') FROM (SELECT Id FROM inserted UNION SELECT Id FROM deleted) ids),N'. Thêm/sửa ',(SELECT COUNT(*) FROM inserted),N' dòng; dữ liệu trước ',(SELECT COUNT(*) FROM deleted),N' dòng'),500),N'Thành công';
END;
GO

CREATE OR ALTER TRIGGER dbo.tr_Log_HoSoNhaHang ON dbo.HoSoNhaHang AFTER INSERT,UPDATE,DELETE AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @actor int=TRY_CONVERT(int,SESSION_CONTEXT(N'ActorId'));
 INSERT dbo.NhatKyNghiepVu(NguoiDungId,NghiepVu,DoiTuong,NoiDung,KetQua)
 SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE Id=@actor) THEN @actor END,
 CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N'Cập nhật'
 WHEN EXISTS(SELECT 1 FROM inserted) THEN N'Tạo mới' ELSE N'Xóa' END,
 N'HoSoNhaHang',LEFT(CONCAT(N'Mã đối tượng ',(SELECT STRING_AGG(CONVERT(nvarchar(max),NguoiDungId),N',') FROM (SELECT NguoiDungId FROM inserted UNION SELECT NguoiDungId FROM deleted) ids),N'. Thêm/sửa ',(SELECT COUNT(*) FROM inserted),N' dòng; dữ liệu trước ',(SELECT COUNT(*) FROM deleted),N' dòng'),500),N'Thành công';
END;
GO

CREATE OR ALTER TRIGGER dbo.tr_Log_DonHang ON dbo.DonHang AFTER INSERT,UPDATE,DELETE AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @actor int=TRY_CONVERT(int,SESSION_CONTEXT(N'ActorId'));
 INSERT dbo.NhatKyNghiepVu(NguoiDungId,NghiepVu,DoiTuong,NoiDung,KetQua)
 SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE Id=@actor) THEN @actor END,
 CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N'Cập nhật'
 WHEN EXISTS(SELECT 1 FROM inserted) THEN N'Tạo mới' ELSE N'Xóa' END,
 N'DonHang',LEFT(CONCAT(N'Mã đối tượng ',(SELECT STRING_AGG(CONVERT(nvarchar(max),Id),N',') FROM (SELECT Id FROM inserted UNION SELECT Id FROM deleted) ids),N'. Thêm/sửa ',(SELECT COUNT(*) FROM inserted),N' dòng; dữ liệu trước ',(SELECT COUNT(*) FROM deleted),N' dòng'),500),N'Thành công';
END;
GO

CREATE OR ALTER TRIGGER dbo.tr_Log_DanhGia ON dbo.DanhGia AFTER INSERT,UPDATE,DELETE AS
BEGIN
 SET NOCOUNT ON;
 DECLARE @actor int=TRY_CONVERT(int,SESSION_CONTEXT(N'ActorId'));
 INSERT dbo.NhatKyNghiepVu(NguoiDungId,NghiepVu,DoiTuong,NoiDung,KetQua)
 SELECT CASE WHEN EXISTS(SELECT 1 FROM dbo.NguoiDung WHERE Id=@actor) THEN @actor END,
 CASE WHEN EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted) THEN N'Cập nhật'
 WHEN EXISTS(SELECT 1 FROM inserted) THEN N'Tạo mới' ELSE N'Xóa' END,
 N'DanhGia',LEFT(CONCAT(N'Mã đối tượng ',(SELECT STRING_AGG(CONVERT(nvarchar(max),DonId),N',') FROM (SELECT DonId FROM inserted UNION SELECT DonId FROM deleted) ids),N'. Thêm/sửa ',(SELECT COUNT(*) FROM inserted),N' dòng; dữ liệu trước ',(SELECT COUNT(*) FROM deleted),N' dòng'),500),N'Thành công';
END;
GO
