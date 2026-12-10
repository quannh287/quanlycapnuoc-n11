/* Chuyen DB da cai san sang mo hinh ma danh bo tu cap va bat bien. Chay lai nhieu lan van an toan. */
USE QuanLyCapNuoc_N11;
GO

IF OBJECT_ID(N'seq_MaDanhBo', N'SO') IS NULL
BEGIN
    DECLARE @bd INT = ISNULL((SELECT MAX(TRY_CAST(SUBSTRING(MaDanhBo, 3, 18) AS INT))
                              FROM tblKhachHang WHERE MaDanhBo LIKE N'DB[0-9]%'), 10000) + 1;
    DECLARE @sql NVARCHAR(200) =
        N'CREATE SEQUENCE seq_MaDanhBo AS INT START WITH ' + CAST(@bd AS NVARCHAR(12)) + N' INCREMENT BY 1;';
    EXEC (@sql);
END
GO

CREATE OR ALTER PROCEDURE cn_KhachHang_Them
    @HoTen      NVARCHAR(100),
    @SoGiayTo   NVARCHAR(20) = NULL,
    @DiaChi     NVARCHAR(200),
    @DienThoai  NVARCHAR(15) = NULL,
    @MaTuyen    INT,
    @MaDoiTuong INT,
    @SoNhanKhau INT,
    @ChiSoBanDau INT,
    @NgayDangKy DATE,
    @MaKH       INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM tblTuyenDoc WHERE MaTuyen = @MaTuyen AND ConHoatDong = 1)
        THROW 61502, N'Tuyến đọc không tồn tại hoặc đã ngừng hoạt động.', 1;
    IF NOT EXISTS (SELECT 1 FROM tblDoiTuong WHERE MaDoiTuong = @MaDoiTuong AND ConApDung = 1)
        THROW 61503, N'Đối tượng sử dụng không tồn tại hoặc đã ngừng áp dụng.', 1;

    DECLARE @so INT, @MaDanhBo NVARCHAR(20);
    SET @so = NEXT VALUE FOR seq_MaDanhBo;
    SET @MaDanhBo = N'DB' + CAST(@so AS NVARCHAR(18));

    INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai,
                         MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau,
                         NgayDangKy, DangSuDung)
    VALUES (@MaDanhBo, @HoTen, @SoGiayTo, @DiaChi, @DienThoai,
            @MaTuyen, @MaDoiTuong, @SoNhanKhau, @ChiSoBanDau, @NgayDangKy, 1);

    SET @MaKH = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROCEDURE cn_KhachHang_Sua
    @MaKH       INT,
    @HoTen      NVARCHAR(100),
    @SoGiayTo   NVARCHAR(20) = NULL,
    @DiaChi     NVARCHAR(200),
    @DienThoai  NVARCHAR(15) = NULL,
    @MaTuyen    INT,
    @MaDoiTuong INT,
    @SoNhanKhau INT,
    @ChiSoBanDau INT,
    @NgayDangKy DATE,
    @DangSuDung BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE tblKhachHang
    SET    HoTen = @HoTen, SoGiayTo = @SoGiayTo,
           DiaChi = @DiaChi, DienThoai = @DienThoai, MaTuyen = @MaTuyen,
           MaDoiTuong = @MaDoiTuong, SoNhanKhau = @SoNhanKhau,
           ChiSoBanDau = @ChiSoBanDau,
           NgayDangKy = @NgayDangKy, DangSuDung = @DangSuDung
    WHERE  MaKH = @MaKH;
    IF @@ROWCOUNT = 0
        THROW 61504, N'Không tìm thấy khách hàng cần sửa.', 1;
END
GO

/* Chặn đổi mã danh bộ ở DB để công cụ quản trị cũng không sửa lọt. */
CREATE OR ALTER TRIGGER trg_KhachHang_KhoaDanhBo
ON tblKhachHang
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(MaDanhBo)
       AND EXISTS (SELECT 1
                   FROM   inserted i
                          INNER JOIN deleted d ON d.MaKH = i.MaKH
                   WHERE  i.MaDanhBo <> d.MaDanhBo)
        THROW 61506, N'Mã danh bộ do hệ thống cấp và không được thay đổi.', 1;
END
GO