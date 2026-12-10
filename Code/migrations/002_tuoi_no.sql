CREATE OR ALTER PROCEDURE cn_ThongKe_TuoiNo
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaDanhBo, TenKhachHang, TenTuyen,
           No0_30   = SUM(CASE WHEN DATEDIFF(DAY, NgayLap, GETDATE()) <= 30 THEN TongTien ELSE 0 END),
           No31_60  = SUM(CASE WHEN DATEDIFF(DAY, NgayLap, GETDATE()) BETWEEN 31 AND 60 THEN TongTien ELSE 0 END),
           NoTren60 = SUM(CASE WHEN DATEDIFF(DAY, NgayLap, GETDATE()) > 60 THEN TongTien ELSE 0 END),
           TongNo   = SUM(TongTien)
    FROM   vw_HoaDon
    WHERE  TrangThai = N'Chưa thu'
    GROUP BY MaDanhBo, TenKhachHang, TenTuyen
    ORDER BY NoTren60 DESC, TongNo DESC;
END
GO
