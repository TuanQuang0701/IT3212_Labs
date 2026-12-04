USE [BepNhanhBTL];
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
