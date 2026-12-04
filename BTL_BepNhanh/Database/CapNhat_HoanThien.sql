USE BepNhanhBTL;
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
