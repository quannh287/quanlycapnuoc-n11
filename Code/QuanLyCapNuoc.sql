/* ==========================================================================
   QUAN LY THU PHI CAP NUOC SACH  -  De 01  -  Nhom 11  -  IT09.064.N11

   Chay tep nay mot lan bang SQL Server Management Studio la co day du co so
   du lieu kem du lieu mau.

   Hai diem rieng cua bai nay:

   1. Gia nuoc tinh theo bac luy tien. Moi doi tuong su dung co mot biu gia
      rieng chia thanh nhieu bac, moi bac mot don gia. Rieng doi tuong sinh
      hoat thi han muc moi bac con duoc nhan voi so nhan khau cua ho, dung
      nhu cach nganh nuoc dang tinh. Phep chia bac nam trong ham
      dbo.fn_TienNuoc, tra ve tung dong mot bac de hoa don in ra minh bach.

   2. Chuoi chi so cua mot dong ho phai lien tuc. Chi so cu cua ky nay phai
      bang dung chi so moi cua ky lien truoc cua chinh khach do, va khong
      duoc ghi vao mot ky da chot so. Hai luat nay do trigger
      trg_ChiSo_LienTuc giu, dat ngay tren bang nen khong ai lach qua duoc.
   ========================================================================== */

USE master;
GO

IF DB_ID(N'QuanLyCapNuoc_N11') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyCapNuoc_N11 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyCapNuoc_N11;
END
GO

CREATE DATABASE QuanLyCapNuoc_N11;
GO

USE QuanLyCapNuoc_N11;
GO

/* Hai tuy chon nay phai bat thi moi tao duoc cot tinh san co PERSISTED va chi
   muc tren cot tinh san. SSMS bat san, nhung sqlcmd thi mac dinh tat, nen dat
   han o day de chay bang cach nao cung duoc. */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO


/* ==========================================================================
   1. CAC BANG
   ========================================================================== */

/* --- 1.1 Nhan vien -------------------------------------------------------
   Ba vai tro chu khong phai hai: nguoi di ghi so, nguoi lam hoa don va thu
   tien, nguoi quan tri. O cong ty cap nuoc ba viec nay do ba to khac nhau
   lam nen tach ra moi dung thuc te. */
CREATE TABLE tblNhanVien
(
    MaNV          INT IDENTITY(1,1) NOT NULL,
    MaSoNV        NVARCHAR(20)  NOT NULL,
    HoTen         NVARCHAR(100) NOT NULL,
    TenDangNhap   NVARCHAR(50)  NOT NULL,
    MatKhau       NVARCHAR(100) NOT NULL,
    VaiTro        NVARCHAR(30)  NOT NULL,
    DienThoai     NVARCHAR(15)      NULL,
    NgayVaoLam    DATE          NOT NULL CONSTRAINT DF_NhanVien_NgayVaoLam DEFAULT (GETDATE()),
    DangLamViec   BIT           NOT NULL CONSTRAINT DF_NhanVien_DangLamViec DEFAULT (1),

    CONSTRAINT PK_NhanVien       PRIMARY KEY (MaNV),
    CONSTRAINT UQ_NhanVien_MaSo  UNIQUE (MaSoNV),
    CONSTRAINT UQ_NhanVien_Ten   UNIQUE (TenDangNhap),
    CONSTRAINT CK_NhanVien_VaiTro
        CHECK (VaiTro IN (N'Nhân viên ghi số', N'Kế toán', N'Quản trị')),
    CONSTRAINT CK_NhanVien_MatKhau CHECK (LEN(MatKhau) >= 6),
    CONSTRAINT CK_NhanVien_HoTen   CHECK (LEN(LTRIM(RTRIM(HoTen))) >= 3)
);
GO

/* --- 1.2 Tuyen doc so ----------------------------------------------------
   Dia ban chia thanh cac tuyen, moi tuyen giao cho mot nhan vien ghi so. Nho
   vay man hinh ghi so loc duoc dung phan viec cua tung nguoi. */
CREATE TABLE tblTuyenDoc
(
    MaTuyen    INT IDENTITY(1,1) NOT NULL,
    TenTuyen   NVARCHAR(80)  NOT NULL,
    KhuVuc     NVARCHAR(120)     NULL,
    MaNV       INT               NULL,
    ConHoatDong BIT          NOT NULL CONSTRAINT DF_TuyenDoc_ConHoatDong DEFAULT (1),

    CONSTRAINT PK_TuyenDoc      PRIMARY KEY (MaTuyen),
    CONSTRAINT UQ_TuyenDoc_Ten  UNIQUE (TenTuyen),
    CONSTRAINT FK_TuyenDoc_NhanVien
        FOREIGN KEY (MaNV) REFERENCES tblNhanVien(MaNV)
);
GO

/* --- 1.3 Doi tuong su dung nuoc ------------------------------------------
   Sinh hoat, co quan hanh chinh, san xuat, kinh doanh dich vu. Moi doi tuong
   co bieu gia rieng, thue suat rieng va ty le phi bao ve moi truong rieng,
   nen dat luon o day chu khong cam cung trong ma. */
CREATE TABLE tblDoiTuong
(
    MaDoiTuong    INT IDENTITY(1,1) NOT NULL,
    TenDoiTuong   NVARCHAR(80)  NOT NULL,
    MoTa          NVARCHAR(255)     NULL,
    TheoNhanKhau  BIT           NOT NULL,   -- 1: han muc moi bac nhan so nhan khau
    ThueSuat      DECIMAL(5,2)  NOT NULL,   -- thue GTGT, %
    TyLePhiBVMT   DECIMAL(5,2)  NOT NULL,   -- phi bao ve moi truong, % tien nuoc
    ConApDung     BIT           NOT NULL CONSTRAINT DF_DoiTuong_ConApDung DEFAULT (1),

    CONSTRAINT PK_DoiTuong      PRIMARY KEY (MaDoiTuong),
    CONSTRAINT UQ_DoiTuong_Ten  UNIQUE (TenDoiTuong),
    CONSTRAINT CK_DoiTuong_Thue CHECK (ThueSuat  BETWEEN 0 AND 20),
    CONSTRAINT CK_DoiTuong_Phi  CHECK (TyLePhiBVMT BETWEEN 0 AND 50)
);
GO

/* --- 1.4 Bieu gia theo bac ----------------------------------------------
   Moi dong la mot bac gia cua mot doi tuong, co hieu luc tu mot ngay. Cong ty
   dieu chinh gia thi them dot dong moi voi NgayHieuLuc moi chu khong sua dong
   cu, nho vay hoa don thang truoc tinh lai van ra dung so cu. */
CREATE TABLE tblBieuGia
(
    MaBieu       INT IDENTITY(1,1) NOT NULL,
    MaDoiTuong   INT           NOT NULL,
    NgayHieuLuc  DATE          NOT NULL,
    Bac          INT           NOT NULL,
    TuM3         INT           NOT NULL,   -- so m3 cac bac truoc da dung het
    DenM3        INT               NULL,   -- NULL la bac cuoi, khong gioi han
    DonGia       DECIMAL(18,0) NOT NULL,
    GhiChu       NVARCHAR(255)     NULL,

    CONSTRAINT PK_BieuGia      PRIMARY KEY (MaBieu),
    CONSTRAINT UQ_BieuGia_Bac  UNIQUE (MaDoiTuong, NgayHieuLuc, Bac),
    CONSTRAINT FK_BieuGia_DoiTuong
        FOREIGN KEY (MaDoiTuong) REFERENCES tblDoiTuong(MaDoiTuong),
    CONSTRAINT CK_BieuGia_Bac     CHECK (Bac BETWEEN 1 AND 10),
    CONSTRAINT CK_BieuGia_DonGia  CHECK (DonGia > 0 AND DonGia <= 1000000),
    CONSTRAINT CK_BieuGia_Moc     CHECK (TuM3 >= 0 AND (DenM3 IS NULL OR DenM3 > TuM3))
);
GO

/* --- 1.5 Khach hang ------------------------------------------------------
   Danh bo la so hieu dau noi nuoc, in tren hoa don va khong bao gio doi. */
CREATE TABLE tblKhachHang
(
    MaKH         INT IDENTITY(1,1) NOT NULL,
    MaDanhBo     NVARCHAR(20)  NOT NULL,
    HoTen        NVARCHAR(100) NOT NULL,
    SoGiayTo     NVARCHAR(20)      NULL,
    DiaChi       NVARCHAR(200) NOT NULL,
    DienThoai    NVARCHAR(15)      NULL,
    MaTuyen      INT           NOT NULL,
    MaDoiTuong   INT           NOT NULL,
    SoNhanKhau   INT           NOT NULL CONSTRAINT DF_KhachHang_SoNhanKhau DEFAULT (1),
    ChiSoBanDau  INT           NOT NULL CONSTRAINT DF_KhachHang_ChiSoBanDau DEFAULT (0),
    NgayDangKy   DATE          NOT NULL,
    DangSuDung   BIT           NOT NULL CONSTRAINT DF_KhachHang_DangSuDung DEFAULT (1),

    CONSTRAINT PK_KhachHang      PRIMARY KEY (MaKH),
    CONSTRAINT UQ_KhachHang_DanhBo UNIQUE (MaDanhBo),
    CONSTRAINT FK_KhachHang_Tuyen
        FOREIGN KEY (MaTuyen) REFERENCES tblTuyenDoc(MaTuyen),
    CONSTRAINT FK_KhachHang_DoiTuong
        FOREIGN KEY (MaDoiTuong) REFERENCES tblDoiTuong(MaDoiTuong),
    CONSTRAINT CK_KhachHang_DanhBo   CHECK (LEN(LTRIM(RTRIM(MaDanhBo))) >= 6),
    CONSTRAINT CK_KhachHang_NhanKhau CHECK (SoNhanKhau BETWEEN 1 AND 50),
    CONSTRAINT CK_KhachHang_ChiSoDau CHECK (ChiSoBanDau >= 0),
    CONSTRAINT CK_KhachHang_DiaChi   CHECK (LEN(LTRIM(RTRIM(DiaChi))) >= 5)
);
GO

/* --- 1.6 Ky ghi so -------------------------------------------------------
   Moi thang mot ky. Ky da chot thi khoa lai: khong ghi them, khong sua chi so
   nua, de so lieu da len hoa don khong bi doi ve sau. */
CREATE TABLE tblKyGhi
(
    MaKy       INT IDENTITY(1,1) NOT NULL,
    Thang      INT           NOT NULL,
    Nam        INT           NOT NULL,
    NgayBatDau DATE          NOT NULL,
    NgayChot   DATE              NULL,
    TrangThai  NVARCHAR(20)  NOT NULL CONSTRAINT DF_KyGhi_TrangThai DEFAULT (N'Đang ghi'),
    GhiChu     NVARCHAR(255)     NULL,

    CONSTRAINT PK_KyGhi         PRIMARY KEY (MaKy),
    CONSTRAINT UQ_KyGhi_ThangNam UNIQUE (Nam, Thang),
    CONSTRAINT CK_KyGhi_Thang    CHECK (Thang BETWEEN 1 AND 12),
    CONSTRAINT CK_KyGhi_Nam      CHECK (Nam BETWEEN 2000 AND 2100),
    CONSTRAINT CK_KyGhi_TrangThai
        CHECK (TrangThai IN (N'Đang ghi', N'Đã chốt'))
);
GO

/* --- 1.7 Chi so dong ho --------------------------------------------------
   TieuThu la cot tinh san: khong luu roi cap nhat tay thi khong bao gio lech
   khoi hai cot chi so. */
CREATE TABLE tblChiSo
(
    MaChiSo    INT IDENTITY(1,1) NOT NULL,
    MaKy       INT           NOT NULL,
    MaKH       INT           NOT NULL,
    MaNV       INT           NOT NULL,
    NgayGhi    DATE          NOT NULL,
    ChiSoCu    INT           NOT NULL,
    ChiSoMoi   INT           NOT NULL,
    TieuThu    AS (ChiSoMoi - ChiSoCu) PERSISTED,
    GhiChu     NVARCHAR(255)     NULL,

    CONSTRAINT PK_ChiSo        PRIMARY KEY (MaChiSo),
    CONSTRAINT UQ_ChiSo_KyKH   UNIQUE (MaKy, MaKH),
    CONSTRAINT FK_ChiSo_Ky
        FOREIGN KEY (MaKy) REFERENCES tblKyGhi(MaKy),
    CONSTRAINT FK_ChiSo_KhachHang
        FOREIGN KEY (MaKH) REFERENCES tblKhachHang(MaKH),
    CONSTRAINT FK_ChiSo_NhanVien
        FOREIGN KEY (MaNV) REFERENCES tblNhanVien(MaNV),
    CONSTRAINT CK_ChiSo_Duong   CHECK (ChiSoCu >= 0 AND ChiSoMoi >= 0),
    CONSTRAINT CK_ChiSo_TangDan CHECK (ChiSoMoi >= ChiSoCu)
);
GO

/* --- 1.8 Hoa don ---------------------------------------------------------
   Tien nuoc, thue va phi bao ve moi truong deu chot vao hoa don luc lap, de
   sau nay cong ty doi gia thi hoa don cu van giu nguyen so da phat hanh. */
CREATE TABLE tblHoaDon
(
    MaHD       INT IDENTITY(1,1) NOT NULL,
    SoHoaDon   NVARCHAR(20)  NOT NULL,
    MaChiSo    INT           NOT NULL,
    NgayLap    DATE          NOT NULL,
    TienNuoc   DECIMAL(18,0) NOT NULL,
    ThueGTGT   DECIMAL(18,0) NOT NULL,
    PhiBVMT    DECIMAL(18,0) NOT NULL,
    TongTien   AS (TienNuoc + ThueGTGT + PhiBVMT) PERSISTED,
    TrangThai  NVARCHAR(20)  NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT (N'Chưa thu'),
    NgayThu    DATE              NULL,
    MaNVThu    INT               NULL,
    GhiChu     NVARCHAR(255)     NULL,

    CONSTRAINT PK_HoaDon        PRIMARY KEY (MaHD),
    CONSTRAINT UQ_HoaDon_So     UNIQUE (SoHoaDon),
    CONSTRAINT UQ_HoaDon_ChiSo  UNIQUE (MaChiSo),
    CONSTRAINT FK_HoaDon_ChiSo
        FOREIGN KEY (MaChiSo) REFERENCES tblChiSo(MaChiSo),
    CONSTRAINT FK_HoaDon_NhanVienThu
        FOREIGN KEY (MaNVThu) REFERENCES tblNhanVien(MaNV),
    CONSTRAINT CK_HoaDon_Tien   CHECK (TienNuoc >= 0 AND ThueGTGT >= 0 AND PhiBVMT >= 0),
    CONSTRAINT CK_HoaDon_TrangThai
        CHECK (TrangThai IN (N'Chưa thu', N'Đã thu', N'Đã hủy')),
    CONSTRAINT CK_HoaDon_NgayThu
        CHECK ((TrangThai = N'Đã thu' AND NgayThu IS NOT NULL AND MaNVThu IS NOT NULL)
            OR (TrangThai <> N'Đã thu' AND NgayThu IS NULL AND MaNVThu IS NULL))
);
GO

CREATE INDEX IX_KhachHang_Tuyen ON tblKhachHang(MaTuyen, DangSuDung);
GO
CREATE INDEX IX_ChiSo_KH_Ky     ON tblChiSo(MaKH, MaKy) INCLUDE (ChiSoMoi);
GO
CREATE INDEX IX_HoaDon_TrangThai ON tblHoaDon(TrangThai, NgayLap);
GO


/* ==========================================================================
   2. HAM
   ========================================================================== */

/* --- 2.1 Ngay hieu luc cua bieu gia dang dung ---------------------------
   Lay moc hieu luc gan nhat ma khong vuot qua ngay can tinh. Nho ham nay ma
   tinh lai hoa don thang cu van ra dung bieu gia cua thang do. */
CREATE FUNCTION dbo.fn_NgayBieuGia(@MaDoiTuong INT, @Ngay DATE)
RETURNS DATE
AS
BEGIN
    DECLARE @moc DATE;

    SELECT TOP 1 @moc = b.NgayHieuLuc
    FROM   tblBieuGia b
    WHERE  b.MaDoiTuong  = @MaDoiTuong
      AND  b.NgayHieuLuc <= @Ngay
    ORDER BY b.NgayHieuLuc DESC;

    RETURN @moc;
END
GO

/* --- 2.2 Chia tien nuoc theo bac ----------------------------------------
   Tra ve moi bac mot dong: dung bao nhieu m3 o bac do, don gia bao nhieu,
   thanh tien bao nhieu. Hoa don in nguyen cac dong nay ra nen khach hang
   nhin la hieu vi sao phai tra tung ay tien.

   Rieng doi tuong tinh theo nhan khau thi han muc moi bac duoc nhan voi so
   nhan khau cua ho, dung nhu cach nganh nuoc van lam: ho bon nguoi duoc
   huong bac mot toi 40 m3 chu khong phai 10 m3. */
CREATE FUNCTION dbo.fn_TienNuoc
(
    @MaDoiTuong INT,
    @Ngay       DATE,
    @TieuThu    INT,
    @SoNhanKhau INT
)
RETURNS @bang TABLE
(
    Bac       INT           NOT NULL,
    TuM3      INT           NOT NULL,
    DenM3     INT               NULL,
    SoM3      INT           NOT NULL,
    DonGia    DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL
)
AS
BEGIN
    DECLARE @moc DATE = dbo.fn_NgayBieuGia(@MaDoiTuong, @Ngay);
    IF @moc IS NULL OR @TieuThu IS NULL OR @TieuThu <= 0 RETURN;

    /* He so nhan han muc: chi nhan khi doi tuong tinh theo nhan khau. */
    DECLARE @he INT = 1;
    SELECT @he = CASE WHEN d.TheoNhanKhau = 1 AND @SoNhanKhau > 1
                      THEN @SoNhanKhau ELSE 1 END
    FROM   tblDoiTuong d
    WHERE  d.MaDoiTuong = @MaDoiTuong;

    INSERT @bang (Bac, TuM3, DenM3, SoM3, DonGia, ThanhTien)
    SELECT x.Bac, x.L, x.U, x.SoM3, x.DonGia, x.SoM3 * x.DonGia
    FROM (
        SELECT b.Bac,
               b.TuM3 * @he AS L,
               CASE WHEN b.DenM3 IS NULL THEN NULL ELSE b.DenM3 * @he END AS U,
               b.DonGia,
               CASE
                   WHEN @TieuThu <= b.TuM3 * @he THEN 0
                   WHEN b.DenM3 IS NULL          THEN @TieuThu - b.TuM3 * @he
                   WHEN @TieuThu >= b.DenM3 * @he THEN (b.DenM3 - b.TuM3) * @he
                   ELSE @TieuThu - b.TuM3 * @he
               END AS SoM3
        FROM   tblBieuGia b
        WHERE  b.MaDoiTuong  = @MaDoiTuong
          AND  b.NgayHieuLuc = @moc
    ) x
    WHERE x.SoM3 > 0;

    RETURN;
END
GO

/* --- 2.3 Tong tien nuoc -------------------------------------------------- */
CREATE FUNCTION dbo.fn_TongTienNuoc
(
    @MaDoiTuong INT,
    @Ngay       DATE,
    @TieuThu    INT,
    @SoNhanKhau INT
)
RETURNS DECIMAL(18,0)
AS
BEGIN
    DECLARE @t DECIMAL(18,0);
    SELECT @t = SUM(ThanhTien)
    FROM   dbo.fn_TienNuoc(@MaDoiTuong, @Ngay, @TieuThu, @SoNhanKhau);
    RETURN ISNULL(@t, 0);
END
GO

/* --- 2.4 Ky lien truoc --------------------------------------------------- */
CREATE FUNCTION dbo.fn_KyTruoc(@MaKy INT)
RETURNS INT
AS
BEGIN
    DECLARE @moc INT, @truoc INT;

    SELECT @moc = k.Nam * 12 + k.Thang FROM tblKyGhi k WHERE k.MaKy = @MaKy;
    IF @moc IS NULL RETURN NULL;

    SELECT TOP 1 @truoc = k.MaKy
    FROM   tblKyGhi k
    WHERE  k.Nam * 12 + k.Thang < @moc
    ORDER BY k.Nam * 12 + k.Thang DESC;

    RETURN @truoc;
END
GO

/* --- 2.5 Chi so cuoi cung truoc mot ky -----------------------------------
   Chua co ky nao truoc thi lay chi so ghi tren dong ho luc dau noi, chu khong
   phai 0: dong ho lap cho khach moi van co the dang o mot so nao do. */
CREATE FUNCTION dbo.fn_ChiSoCuoi(@MaKH INT, @MaKy INT)
RETURNS INT
AS
BEGIN
    DECLARE @moc INT, @cs INT;
    SELECT @moc = k.Nam * 12 + k.Thang FROM tblKyGhi k WHERE k.MaKy = @MaKy;
    IF @moc IS NULL RETURN 0;

    SELECT TOP 1 @cs = c.ChiSoMoi
    FROM   tblChiSo c
           INNER JOIN tblKyGhi k ON k.MaKy = c.MaKy
    WHERE  c.MaKH = @MaKH
      AND  k.Nam * 12 + k.Thang < @moc
    ORDER BY k.Nam * 12 + k.Thang DESC;

    IF @cs IS NULL
        SELECT @cs = ChiSoBanDau FROM tblKhachHang WHERE MaKH = @MaKH;

    RETURN ISNULL(@cs, 0);
END
GO

/* --- 2.6 Tieu thu trung binh cua mot khach ------------------------------- */
CREATE FUNCTION dbo.fn_TieuThuTrungBinh(@MaKH INT)
RETURNS DECIMAL(10,1)
AS
BEGIN
    DECLARE @tb DECIMAL(10,1);
    SELECT @tb = AVG(CAST(c.TieuThu AS DECIMAL(10,1)))
    FROM   tblChiSo c WHERE c.MaKH = @MaKH;
    RETURN ISNULL(@tb, 0);
END
GO

/* --- 2.7 So tien mot khach con no --------------------------------------- */
CREATE FUNCTION dbo.fn_ConNo(@MaKH INT)
RETURNS DECIMAL(18,0)
AS
BEGIN
    DECLARE @no DECIMAL(18,0);
    SELECT @no = SUM(h.TongTien)
    FROM   tblHoaDon h
           INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
    WHERE  c.MaKH = @MaKH AND h.TrangThai = N'Chưa thu';
    RETURN ISNULL(@no, 0);
END
GO


/* ==========================================================================
   3. TRIGGER GIU CHUOI CHI SO LIEN TUC
   ========================================================================== */

/* Hai luat khong duoc phep pha:

   a) Ky da chot thi khong ghi them, khong sua chi so nua. So lieu da len hoa
      don ma con sua duoc thi hoa don va chi so lech nhau.

   b) Chi so cu cua ky nay phai bang dung chi so moi cua ky lien truoc cua
      chinh khach do. Sai dieu nay la mat hoac trung mot khuc tieu thu, tien
      nuoc tinh ra sai ma khong ai nhin thay.

   Dat o trigger chu khong chi kiem trong ma C#, vi bat ky ai mo cong cu quan
   tri co so du lieu cung go duoc mot cau UPDATE. */
CREATE TRIGGER trg_ChiSo_LienTuc
ON tblChiSo
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1
               FROM   inserted i
                      INNER JOIN tblKyGhi k ON k.MaKy = i.MaKy
               WHERE  k.TrangThai = N'Đã chốt')
        THROW 61010, N'Kỳ ghi số này đã chốt, không ghi thêm hay sửa chỉ số được nữa.', 1;

    IF EXISTS (SELECT 1
               FROM   inserted i
               WHERE  i.ChiSoCu <> dbo.fn_ChiSoCuoi(i.MaKH, i.MaKy))
        THROW 61011, N'Chỉ số cũ phải bằng đúng chỉ số mới của kỳ liền trước của khách hàng này.', 1;
END
GO

/* Khong cho xoa chi so cua mot ky da chot: so lieu ky do da chot la khong
   sua duoc nua, ke ca khi ai do goi thang lenh DELETE.

   Phep kiem "da co hoa don" thi khong dat o day ma dat trong thu tuc
   cn_ChiSo_Xoa. Ly do: khoa ngoai FK_HoaDon_ChiSo chan lenh DELETE truoc khi
   trigger AFTER DELETE kip chay, nen dat o day thi nhanh ay khong bao gio
   chay toi va nguoi dung chi nhan duoc cau tieng Anh cua may chu. */
CREATE TRIGGER trg_ChiSo_ChanXoa
ON tblChiSo
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1
               FROM   deleted d
                      INNER JOIN tblKyGhi k ON k.MaKy = d.MaKy
               WHERE  k.TrangThai = N'Đã chốt')
        THROW 61013, N'Kỳ ghi số này đã chốt, không xóa chỉ số được nữa.', 1;
END
GO


/* ==========================================================================
   4. KHUNG NHIN
   ========================================================================== */

CREATE VIEW vw_NhanVien
AS
SELECT n.MaNV, n.MaSoNV, n.HoTen, n.TenDangNhap, n.VaiTro,
       n.DienThoai, n.NgayVaoLam, n.DangLamViec,
       SoTuyen = (SELECT COUNT(*) FROM tblTuyenDoc t WHERE t.MaNV = n.MaNV)
FROM   tblNhanVien n;
GO

CREATE VIEW vw_TuyenDoc
AS
SELECT t.MaTuyen, t.TenTuyen, t.KhuVuc, t.MaNV, t.ConHoatDong,
       TenNhanVien = ISNULL(n.HoTen, N'(chưa giao)'),
       SoKhachHang = (SELECT COUNT(*) FROM tblKhachHang k
                      WHERE k.MaTuyen = t.MaTuyen AND k.DangSuDung = 1)
FROM   tblTuyenDoc t
       LEFT JOIN tblNhanVien n ON n.MaNV = t.MaNV;
GO

CREATE VIEW vw_DoiTuong
AS
SELECT d.MaDoiTuong, d.TenDoiTuong, d.MoTa, d.TheoNhanKhau,
       d.ThueSuat, d.TyLePhiBVMT, d.ConApDung,
       SoBac = (SELECT COUNT(*) FROM tblBieuGia b
                WHERE b.MaDoiTuong = d.MaDoiTuong
                  AND b.NgayHieuLuc = dbo.fn_NgayBieuGia(d.MaDoiTuong, GETDATE())),
       SoKhachHang = (SELECT COUNT(*) FROM tblKhachHang k
                      WHERE k.MaDoiTuong = d.MaDoiTuong)
FROM   tblDoiTuong d;
GO

CREATE VIEW vw_BieuGia
AS
SELECT b.MaBieu, b.MaDoiTuong, d.TenDoiTuong, b.NgayHieuLuc, b.Bac,
       b.TuM3, b.DenM3, b.DonGia, b.GhiChu,
       DangApDung = CASE WHEN b.NgayHieuLuc
                              = dbo.fn_NgayBieuGia(b.MaDoiTuong, GETDATE())
                         THEN 1 ELSE 0 END
FROM   tblBieuGia b
       INNER JOIN tblDoiTuong d ON d.MaDoiTuong = b.MaDoiTuong;
GO

CREATE VIEW vw_KhachHang
AS
SELECT k.MaKH, k.MaDanhBo, k.HoTen, k.SoGiayTo, k.DiaChi, k.DienThoai,
       k.MaTuyen, t.TenTuyen, k.MaDoiTuong, d.TenDoiTuong,
       k.SoNhanKhau, k.ChiSoBanDau, k.NgayDangKy, k.DangSuDung,
       SoHoaDon    = (SELECT COUNT(*) FROM tblHoaDon h
                      INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
                      WHERE c.MaKH = k.MaKH),
       ConNo       = dbo.fn_ConNo(k.MaKH),
       TieuThuTB   = dbo.fn_TieuThuTrungBinh(k.MaKH)
FROM   tblKhachHang k
       INNER JOIN tblTuyenDoc  t ON t.MaTuyen    = k.MaTuyen
       INNER JOIN tblDoiTuong  d ON d.MaDoiTuong = k.MaDoiTuong;
GO

CREATE VIEW vw_KyGhi
AS
SELECT k.MaKy, k.Thang, k.Nam, k.NgayBatDau, k.NgayChot, k.TrangThai, k.GhiChu,
       SoDaGhi   = (SELECT COUNT(*) FROM tblChiSo c WHERE c.MaKy = k.MaKy),
       SoHoaDon  = (SELECT COUNT(*) FROM tblHoaDon h
                    INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
                    WHERE c.MaKy = k.MaKy),
       SoDaThu   = (SELECT COUNT(*) FROM tblHoaDon h
                    INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
                    WHERE c.MaKy = k.MaKy AND h.TrangThai = N'Đã thu'),
       TongTien  = ISNULL((SELECT SUM(h.TongTien) FROM tblHoaDon h
                           INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
                           WHERE c.MaKy = k.MaKy AND h.TrangThai <> N'Đã hủy'), 0),
       DaThuTien = ISNULL((SELECT SUM(h.TongTien) FROM tblHoaDon h
                           INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
                           WHERE c.MaKy = k.MaKy AND h.TrangThai = N'Đã thu'), 0)
FROM   tblKyGhi k;
GO

CREATE VIEW vw_ChiSo
AS
SELECT c.MaChiSo, c.MaKy, k.Thang, k.Nam, k.TrangThai AS TrangThaiKy,
       c.MaKH, kh.MaDanhBo, kh.HoTen AS TenKhachHang, kh.DiaChi,
       kh.MaTuyen, t.TenTuyen, kh.SoNhanKhau,
       kh.MaDoiTuong, d.TenDoiTuong,
       c.MaNV, n.HoTen AS TenNhanVien,
       c.NgayGhi, c.ChiSoCu, c.ChiSoMoi, c.TieuThu, c.GhiChu,
       MaHD      = h.MaHD,
       SoHoaDon  = h.SoHoaDon,
       TrangThaiHoaDon = ISNULL(h.TrangThai, N'Chưa lập')
FROM   tblChiSo c
       INNER JOIN tblKyGhi     k  ON k.MaKy       = c.MaKy
       INNER JOIN tblKhachHang kh ON kh.MaKH      = c.MaKH
       INNER JOIN tblTuyenDoc  t  ON t.MaTuyen    = kh.MaTuyen
       INNER JOIN tblDoiTuong  d  ON d.MaDoiTuong = kh.MaDoiTuong
       INNER JOIN tblNhanVien  n  ON n.MaNV       = c.MaNV
       LEFT  JOIN tblHoaDon    h  ON h.MaChiSo    = c.MaChiSo;
GO

CREATE VIEW vw_HoaDon
AS
SELECT h.MaHD, h.SoHoaDon, h.MaChiSo, h.NgayLap,
       h.TienNuoc, h.ThueGTGT, h.PhiBVMT, h.TongTien,
       h.TrangThai, h.NgayThu, h.MaNVThu, h.GhiChu,
       TenNVThu = ISNULL(nt.HoTen, N''),
       c.MaKy, k.Thang, k.Nam,
       c.MaKH, kh.MaDanhBo, kh.HoTen AS TenKhachHang, kh.DiaChi,
       kh.SoNhanKhau, d.TenDoiTuong, t.TenTuyen,
       c.ChiSoCu, c.ChiSoMoi, c.TieuThu
FROM   tblHoaDon   h
       INNER JOIN tblChiSo    c  ON c.MaChiSo    = h.MaChiSo
       INNER JOIN tblKyGhi    k  ON k.MaKy       = c.MaKy
       INNER JOIN tblKhachHang kh ON kh.MaKH     = c.MaKH
       INNER JOIN tblDoiTuong d  ON d.MaDoiTuong = kh.MaDoiTuong
       INNER JOIN tblTuyenDoc t  ON t.MaTuyen    = kh.MaTuyen
       LEFT  JOIN tblNhanVien nt ON nt.MaNV      = h.MaNVThu;
GO

/* Nguon cho bao cao Crystal: bang ke hoa don cua mot ky.

   Cot tien va cot nam tra ve duoi dang chuoi da dinh dang san. Ly do: Crystal
   Reports tu dat dinh dang cho moi cot so, nen so tien hien ra "200100.00" con
   nam hien ra "2,026" - dung la nam bi chen dau phan cach nghin. Dinh dang
   ngay tai cau truy van thi in ra dung y nhu da doc duoc o day.
   Cot MaKy giu nguyen kieu so vi chuong trinh loc theo no. */
CREATE VIEW vw_BaoCaoHoaDon
AS
SELECT h.SoHoaDon, h.MaKy, h.Thang,
       Nam       = CAST(h.Nam AS NVARCHAR(4)),
       h.MaDanhBo, h.TenKhachHang, h.DiaChi, h.TenTuyen, h.TenDoiTuong,
       h.ChiSoCu, h.ChiSoMoi, h.TieuThu,
       TienNuoc  = FORMAT(h.TienNuoc, N'N0'),
       ThueGTGT  = FORMAT(h.ThueGTGT, N'N0'),
       PhiBVMT   = FORMAT(h.PhiBVMT,  N'N0'),
       TongTien  = FORMAT(h.TongTien, N'N0'),
       h.TrangThai,
       NgayLap   = CONVERT(NVARCHAR(10), h.NgayLap, 103)
FROM   vw_HoaDon h;
GO

/* Nguon cho bao cao Crystal: mot hoa don in chi tiet tung bac gia. */
CREATE VIEW vw_ChiTietHoaDon
AS
SELECT h.SoHoaDon, h.MaDanhBo, h.TenKhachHang, h.DiaChi,
       h.Thang,
       Nam       = CAST(h.Nam AS NVARCHAR(4)),
       h.TenDoiTuong, h.SoNhanKhau,
       h.ChiSoCu, h.ChiSoMoi, h.TieuThu,
       g.Bac, g.TuM3,
       DenM3     = ISNULL(CAST(g.DenM3 AS NVARCHAR(10)), N'trở lên'),
       g.SoM3,
       DonGia    = FORMAT(g.DonGia,    N'N0'),
       ThanhTien = FORMAT(g.ThanhTien, N'N0'),
       TienNuoc  = FORMAT(h.TienNuoc,  N'N0'),
       ThueGTGT  = FORMAT(h.ThueGTGT,  N'N0'),
       PhiBVMT   = FORMAT(h.PhiBVMT,   N'N0'),
       TongTien  = FORMAT(h.TongTien,  N'N0'),
       ThuTu = g.Bac
FROM   vw_HoaDon h
       INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
       INNER JOIN tblKhachHang kh ON kh.MaKH = c.MaKH
       CROSS APPLY dbo.fn_TienNuoc(kh.MaDoiTuong, h.NgayLap,
                                   c.TieuThu, kh.SoNhanKhau) g;
GO


/* ==========================================================================
   5. STORED PROCEDURE

   Moi thao tac them, sua, xoa deu di qua thu tuc o day, dung nhu de bai yeu
   cau. Ma C# khong co lay mot cau INSERT, UPDATE hay DELETE nao viet thang.
   ========================================================================== */


/* --------------------------------------------------------- 5.1 NHAN VIEN */

CREATE PROCEDURE cn_NhanVien_DangNhap
    @TenDangNhap NVARCHAR(50),
    @MatKhau     NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM tblNhanVien
                   WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau)
        THROW 61101, N'Tên đăng nhập hoặc mật khẩu không đúng.', 1;

    IF NOT EXISTS (SELECT 1 FROM tblNhanVien
                   WHERE TenDangNhap = @TenDangNhap AND DangLamViec = 1)
        THROW 61102, N'Tài khoản này đã nghỉ việc, không đăng nhập được.', 1;

    SELECT * FROM vw_NhanVien WHERE TenDangNhap = @TenDangNhap;
END
GO

CREATE PROCEDURE cn_NhanVien_TraCuu
    @TuKhoa   NVARCHAR(100) = NULL,
    @ConLamViec BIT         = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_NhanVien
    WHERE  (@TuKhoa IS NULL OR @TuKhoa = N''
            OR HoTen LIKE N'%' + @TuKhoa + N'%'
            OR MaSoNV LIKE N'%' + @TuKhoa + N'%'
            OR TenDangNhap LIKE N'%' + @TuKhoa + N'%')
      AND  (@ConLamViec IS NULL OR DangLamViec = @ConLamViec)
    ORDER BY HoTen;
END
GO

CREATE PROCEDURE cn_NhanVien_Them
    @MaSoNV      NVARCHAR(20),
    @HoTen       NVARCHAR(100),
    @TenDangNhap NVARCHAR(50),
    @MatKhau     NVARCHAR(100),
    @VaiTro      NVARCHAR(30),
    @DienThoai   NVARCHAR(15) = NULL,
    @NgayVaoLam  DATE,
    @MaNV        INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM tblNhanVien WHERE MaSoNV = @MaSoNV)
        THROW 61103, N'Mã số nhân viên này đã có trong danh sách.', 1;
    IF EXISTS (SELECT 1 FROM tblNhanVien WHERE TenDangNhap = @TenDangNhap)
        THROW 61104, N'Tên đăng nhập này đã có người dùng.', 1;

    INSERT tblNhanVien (MaSoNV, HoTen, TenDangNhap, MatKhau, VaiTro,
                        DienThoai, NgayVaoLam, DangLamViec)
    VALUES (@MaSoNV, @HoTen, @TenDangNhap, @MatKhau, @VaiTro,
            @DienThoai, @NgayVaoLam, 1);

    SET @MaNV = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE cn_NhanVien_Sua
    @MaNV        INT,
    @MaSoNV      NVARCHAR(20),
    @HoTen       NVARCHAR(100),
    @TenDangNhap NVARCHAR(50),
    @VaiTro      NVARCHAR(30),
    @DienThoai   NVARCHAR(15) = NULL,
    @NgayVaoLam  DATE,
    @DangLamViec BIT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM tblNhanVien WHERE MaNV = @MaNV)
        THROW 61105, N'Không tìm thấy nhân viên cần sửa.', 1;
    IF EXISTS (SELECT 1 FROM tblNhanVien WHERE MaSoNV = @MaSoNV AND MaNV <> @MaNV)
        THROW 61103, N'Mã số nhân viên này đã có trong danh sách.', 1;
    IF EXISTS (SELECT 1 FROM tblNhanVien WHERE TenDangNhap = @TenDangNhap AND MaNV <> @MaNV)
        THROW 61104, N'Tên đăng nhập này đã có người dùng.', 1;

    UPDATE tblNhanVien
    SET    MaSoNV = @MaSoNV, HoTen = @HoTen, TenDangNhap = @TenDangNhap,
           VaiTro = @VaiTro, DienThoai = @DienThoai,
           NgayVaoLam = @NgayVaoLam, DangLamViec = @DangLamViec
    WHERE  MaNV = @MaNV;
END
GO

CREATE PROCEDURE cn_NhanVien_Xoa
    @MaNV INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM tblChiSo WHERE MaNV = @MaNV)
        THROW 61106, N'Nhân viên này đã ghi chỉ số nên không xóa được. Hãy đánh dấu đã nghỉ việc.', 1;
    IF EXISTS (SELECT 1 FROM tblHoaDon WHERE MaNVThu = @MaNV)
        THROW 61107, N'Nhân viên này đã thu tiền hóa đơn nên không xóa được. Hãy đánh dấu đã nghỉ việc.', 1;
    IF EXISTS (SELECT 1 FROM tblTuyenDoc WHERE MaNV = @MaNV)
        THROW 61108, N'Nhân viên này đang phụ trách tuyến đọc. Hãy giao tuyến cho người khác trước.', 1;

    DELETE tblNhanVien WHERE MaNV = @MaNV;
    IF @@ROWCOUNT = 0
        THROW 61105, N'Không tìm thấy nhân viên cần xóa.', 1;
END
GO

CREATE PROCEDURE cn_NhanVien_DoiMatKhau
    @MaNV       INT,
    @MatKhauCu  NVARCHAR(100),
    @MatKhauMoi NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM tblNhanVien WHERE MaNV = @MaNV AND MatKhau = @MatKhauCu)
        THROW 61109, N'Mật khẩu hiện tại không đúng.', 1;

    UPDATE tblNhanVien SET MatKhau = @MatKhauMoi WHERE MaNV = @MaNV;
END
GO

CREATE PROCEDURE cn_NhanVien_DatLaiMatKhau
    @MaNV       INT,
    @MatKhauMoi NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblNhanVien SET MatKhau = @MatKhauMoi WHERE MaNV = @MaNV;
    IF @@ROWCOUNT = 0
        THROW 61105, N'Không tìm thấy nhân viên cần đặt lại mật khẩu.', 1;
END
GO


/* --------------------------------------------------------- 5.2 TUYEN DOC */

CREATE PROCEDURE cn_TuyenDoc_TraCuu
    @ConHoatDong BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_TuyenDoc
    WHERE (@ConHoatDong IS NULL OR ConHoatDong = @ConHoatDong)
    ORDER BY TenTuyen;
END
GO

CREATE PROCEDURE cn_TuyenDoc_Them
    @TenTuyen NVARCHAR(80),
    @KhuVuc   NVARCHAR(120) = NULL,
    @MaNV     INT = NULL,
    @MaTuyen  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblTuyenDoc WHERE TenTuyen = @TenTuyen)
        THROW 61201, N'Tên tuyến đọc này đã có.', 1;

    INSERT tblTuyenDoc (TenTuyen, KhuVuc, MaNV, ConHoatDong)
    VALUES (@TenTuyen, @KhuVuc, @MaNV, 1);
    SET @MaTuyen = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE cn_TuyenDoc_Sua
    @MaTuyen     INT,
    @TenTuyen    NVARCHAR(80),
    @KhuVuc      NVARCHAR(120) = NULL,
    @MaNV        INT = NULL,
    @ConHoatDong BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblTuyenDoc WHERE TenTuyen = @TenTuyen AND MaTuyen <> @MaTuyen)
        THROW 61201, N'Tên tuyến đọc này đã có.', 1;

    UPDATE tblTuyenDoc
    SET    TenTuyen = @TenTuyen, KhuVuc = @KhuVuc,
           MaNV = @MaNV, ConHoatDong = @ConHoatDong
    WHERE  MaTuyen = @MaTuyen;
    IF @@ROWCOUNT = 0
        THROW 61202, N'Không tìm thấy tuyến đọc cần sửa.', 1;
END
GO

CREATE PROCEDURE cn_TuyenDoc_Xoa
    @MaTuyen INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblKhachHang WHERE MaTuyen = @MaTuyen)
        THROW 61203, N'Tuyến này đang có khách hàng nên không xóa được. Hãy chuyển khách sang tuyến khác trước.', 1;

    DELETE tblTuyenDoc WHERE MaTuyen = @MaTuyen;
    IF @@ROWCOUNT = 0
        THROW 61202, N'Không tìm thấy tuyến đọc cần xóa.', 1;
END
GO


/* -------------------------------------------------------- 5.3 DOI TUONG */

CREATE PROCEDURE cn_DoiTuong_TraCuu
    @ConApDung BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_DoiTuong
    WHERE (@ConApDung IS NULL OR ConApDung = @ConApDung)
    ORDER BY TenDoiTuong;
END
GO

CREATE PROCEDURE cn_DoiTuong_Them
    @TenDoiTuong  NVARCHAR(80),
    @MoTa         NVARCHAR(255) = NULL,
    @TheoNhanKhau BIT,
    @ThueSuat     DECIMAL(5,2),
    @TyLePhiBVMT  DECIMAL(5,2),
    @MaDoiTuong   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblDoiTuong WHERE TenDoiTuong = @TenDoiTuong)
        THROW 61301, N'Tên đối tượng sử dụng này đã có.', 1;

    INSERT tblDoiTuong (TenDoiTuong, MoTa, TheoNhanKhau, ThueSuat, TyLePhiBVMT, ConApDung)
    VALUES (@TenDoiTuong, @MoTa, @TheoNhanKhau, @ThueSuat, @TyLePhiBVMT, 1);
    SET @MaDoiTuong = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE cn_DoiTuong_Sua
    @MaDoiTuong   INT,
    @TenDoiTuong  NVARCHAR(80),
    @MoTa         NVARCHAR(255) = NULL,
    @TheoNhanKhau BIT,
    @ThueSuat     DECIMAL(5,2),
    @TyLePhiBVMT  DECIMAL(5,2),
    @ConApDung    BIT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblDoiTuong WHERE TenDoiTuong = @TenDoiTuong AND MaDoiTuong <> @MaDoiTuong)
        THROW 61301, N'Tên đối tượng sử dụng này đã có.', 1;

    UPDATE tblDoiTuong
    SET    TenDoiTuong = @TenDoiTuong, MoTa = @MoTa,
           TheoNhanKhau = @TheoNhanKhau, ThueSuat = @ThueSuat,
           TyLePhiBVMT = @TyLePhiBVMT, ConApDung = @ConApDung
    WHERE  MaDoiTuong = @MaDoiTuong;
    IF @@ROWCOUNT = 0
        THROW 61302, N'Không tìm thấy đối tượng sử dụng cần sửa.', 1;
END
GO

CREATE PROCEDURE cn_DoiTuong_Xoa
    @MaDoiTuong INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblKhachHang WHERE MaDoiTuong = @MaDoiTuong)
        THROW 61303, N'Đối tượng này đang có khách hàng nên không xóa được.', 1;
    IF EXISTS (SELECT 1 FROM tblBieuGia WHERE MaDoiTuong = @MaDoiTuong)
        THROW 61304, N'Đối tượng này đang có biểu giá nên không xóa được. Hãy xóa biểu giá trước.', 1;

    DELETE tblDoiTuong WHERE MaDoiTuong = @MaDoiTuong;
    IF @@ROWCOUNT = 0
        THROW 61302, N'Không tìm thấy đối tượng sử dụng cần xóa.', 1;
END
GO


/* --------------------------------------------------------- 5.4 BIEU GIA */

CREATE PROCEDURE cn_BieuGia_TraCuu
    @MaDoiTuong INT = NULL,
    @ChiHienHanh BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_BieuGia
    WHERE (@MaDoiTuong IS NULL OR MaDoiTuong = @MaDoiTuong)
      AND (@ChiHienHanh = 0 OR DangApDung = 1)
    ORDER BY TenDoiTuong, NgayHieuLuc DESC, Bac;
END
GO

CREATE PROCEDURE cn_BieuGia_HienHanh
    @Ngay DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.TenDoiTuong, b.Bac, b.TuM3, b.DenM3, b.DonGia, b.NgayHieuLuc
    FROM   tblBieuGia b
           INNER JOIN tblDoiTuong d ON d.MaDoiTuong = b.MaDoiTuong
    WHERE  b.NgayHieuLuc = dbo.fn_NgayBieuGia(b.MaDoiTuong, @Ngay)
    ORDER BY d.TenDoiTuong, b.Bac;
END
GO

CREATE PROCEDURE cn_BieuGia_Them
    @MaDoiTuong  INT,
    @NgayHieuLuc DATE,
    @Bac         INT,
    @TuM3        INT,
    @DenM3       INT = NULL,
    @DonGia      DECIMAL(18,0),
    @GhiChu      NVARCHAR(255) = NULL,
    @MaBieu      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblBieuGia
               WHERE MaDoiTuong = @MaDoiTuong AND NgayHieuLuc = @NgayHieuLuc AND Bac = @Bac)
        THROW 61401, N'Bậc này của đợt giá này đã có rồi.', 1;

    INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
    VALUES (@MaDoiTuong, @NgayHieuLuc, @Bac, @TuM3, @DenM3, @DonGia, @GhiChu);
    SET @MaBieu = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE cn_BieuGia_Sua
    @MaBieu      INT,
    @MaDoiTuong  INT,
    @NgayHieuLuc DATE,
    @Bac         INT,
    @TuM3        INT,
    @DenM3       INT = NULL,
    @DonGia      DECIMAL(18,0),
    @GhiChu      NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblBieuGia
               WHERE MaDoiTuong = @MaDoiTuong AND NgayHieuLuc = @NgayHieuLuc
                 AND Bac = @Bac AND MaBieu <> @MaBieu)
        THROW 61401, N'Bậc này của đợt giá này đã có rồi.', 1;

    UPDATE tblBieuGia
    SET    MaDoiTuong = @MaDoiTuong, NgayHieuLuc = @NgayHieuLuc, Bac = @Bac,
           TuM3 = @TuM3, DenM3 = @DenM3, DonGia = @DonGia, GhiChu = @GhiChu
    WHERE  MaBieu = @MaBieu;
    IF @@ROWCOUNT = 0
        THROW 61402, N'Không tìm thấy bậc giá cần sửa.', 1;
END
GO

CREATE PROCEDURE cn_BieuGia_Xoa
    @MaBieu INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE tblBieuGia WHERE MaBieu = @MaBieu;
    IF @@ROWCOUNT = 0
        THROW 61402, N'Không tìm thấy bậc giá cần xóa.', 1;
END
GO

/* Thu tinh tien nuoc theo mot muc tieu thu gia dinh, dung cho o xem thu tren
   man hinh bieu gia. */
CREATE PROCEDURE cn_BieuGia_ThuTinh
    @MaDoiTuong INT,
    @Ngay       DATE,
    @TieuThu    INT,
    @SoNhanKhau INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.fn_TienNuoc(@MaDoiTuong, @Ngay, @TieuThu, @SoNhanKhau)
    ORDER BY Bac;
END
GO


/* ------------------------------------------------------- 5.5 KHACH HANG */

CREATE PROCEDURE cn_KhachHang_TraCuu
    @TuKhoa     NVARCHAR(100) = NULL,
    @MaTuyen    INT = NULL,
    @MaDoiTuong INT = NULL,
    @DangSuDung BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_KhachHang
    WHERE  (@TuKhoa IS NULL OR @TuKhoa = N''
            OR HoTen    LIKE N'%' + @TuKhoa + N'%'
            OR MaDanhBo LIKE N'%' + @TuKhoa + N'%'
            OR DiaChi   LIKE N'%' + @TuKhoa + N'%'
            OR ISNULL(DienThoai, N'') LIKE N'%' + @TuKhoa + N'%')
      AND  (@MaTuyen    IS NULL OR MaTuyen    = @MaTuyen)
      AND  (@MaDoiTuong IS NULL OR MaDoiTuong = @MaDoiTuong)
      AND  (@DangSuDung IS NULL OR DangSuDung = @DangSuDung)
    ORDER BY MaDanhBo;
END
GO

CREATE PROCEDURE cn_KhachHang_MotKhach
    @MaKH INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_KhachHang WHERE MaKH = @MaKH;
END
GO

/* Mã danh bộ in trên hóa đơn nên chỉ được cấp một lần; bắt đầu sau 40 khách mẫu. */
CREATE SEQUENCE seq_MaDanhBo AS INT START WITH 10041 INCREMENT BY 1;
GO

CREATE PROCEDURE cn_KhachHang_Them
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

CREATE PROCEDURE cn_KhachHang_Sua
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
CREATE TRIGGER trg_KhachHang_KhoaDanhBo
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

CREATE PROCEDURE cn_KhachHang_Xoa
    @MaKH INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblChiSo WHERE MaKH = @MaKH)
        THROW 61505, N'Khách hàng này đã có chỉ số nước nên không xóa được. Hãy đánh dấu ngừng sử dụng.', 1;

    DELETE tblKhachHang WHERE MaKH = @MaKH;
    IF @@ROWCOUNT = 0
        THROW 61504, N'Không tìm thấy khách hàng cần xóa.', 1;
END
GO


/* ---------------------------------------------------------- 5.6 KY GHI */

CREATE PROCEDURE cn_KyGhi_TraCuu
    @Nam INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_KyGhi
    WHERE (@Nam IS NULL OR Nam = @Nam)
    ORDER BY Nam DESC, Thang DESC;
END
GO

CREATE PROCEDURE cn_KyGhi_KyMoiNhat
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 * FROM vw_KyGhi ORDER BY Nam DESC, Thang DESC;
END
GO

CREATE PROCEDURE cn_KyGhi_Them
    @Thang      INT,
    @Nam        INT,
    @NgayBatDau DATE,
    @GhiChu     NVARCHAR(255) = NULL,
    @MaKy       INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM tblKyGhi WHERE Thang = @Thang AND Nam = @Nam)
        THROW 61601, N'Kỳ ghi số của tháng này đã có rồi.', 1;

    /* Khong cho mo ky moi khi ky truoc chua chot: bo qua mot thang la chuoi
       chi so dut quang, tinh tien nuoc thang sau se sai. */
    IF EXISTS (SELECT 1 FROM tblKyGhi
               WHERE TrangThai = N'Đang ghi'
                 AND Nam * 12 + Thang < @Nam * 12 + @Thang)
        THROW 61602, N'Còn kỳ trước chưa chốt. Hãy chốt kỳ đó trước khi mở kỳ mới.', 1;

    INSERT tblKyGhi (Thang, Nam, NgayBatDau, TrangThai, GhiChu)
    VALUES (@Thang, @Nam, @NgayBatDau, N'Đang ghi', @GhiChu);
    SET @MaKy = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE cn_KyGhi_Chot
    @MaKy     INT,
    @NgayChot DATE
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM tblKyGhi WHERE MaKy = @MaKy)
        THROW 61603, N'Không tìm thấy kỳ ghi số.', 1;
    IF EXISTS (SELECT 1 FROM tblKyGhi WHERE MaKy = @MaKy AND TrangThai = N'Đã chốt')
        THROW 61604, N'Kỳ này đã chốt rồi.', 1;

    /* Chot ky la khoa so lieu lai, nen moi chi so phai co hoa don truoc da. */
    IF EXISTS (SELECT 1 FROM tblChiSo c
               WHERE c.MaKy = @MaKy
                 AND NOT EXISTS (SELECT 1 FROM tblHoaDon h WHERE h.MaChiSo = c.MaChiSo))
        THROW 61605, N'Còn chỉ số chưa lập hóa đơn. Hãy lập hết hóa đơn của kỳ rồi mới chốt.', 1;

    UPDATE tblKyGhi
    SET    TrangThai = N'Đã chốt', NgayChot = @NgayChot
    WHERE  MaKy = @MaKy;
END
GO

CREATE PROCEDURE cn_KyGhi_MoLai
    @MaKy INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE tblKyGhi SET TrangThai = N'Đang ghi', NgayChot = NULL WHERE MaKy = @MaKy;
    IF @@ROWCOUNT = 0
        THROW 61603, N'Không tìm thấy kỳ ghi số.', 1;
END
GO

CREATE PROCEDURE cn_KyGhi_Xoa
    @MaKy INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblChiSo WHERE MaKy = @MaKy)
        THROW 61606, N'Kỳ này đã có chỉ số nên không xóa được.', 1;

    DELETE tblKyGhi WHERE MaKy = @MaKy;
    IF @@ROWCOUNT = 0
        THROW 61603, N'Không tìm thấy kỳ ghi số cần xóa.', 1;
END
GO


/* ----------------------------------------------------------- 5.7 CHI SO */

CREATE PROCEDURE cn_ChiSo_TraCuu
    @MaKy    INT = NULL,
    @MaTuyen INT = NULL,
    @TuKhoa  NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_ChiSo
    WHERE  (@MaKy    IS NULL OR MaKy    = @MaKy)
      AND  (@MaTuyen IS NULL OR MaTuyen = @MaTuyen)
      AND  (@TuKhoa  IS NULL OR @TuKhoa = N''
            OR TenKhachHang LIKE N'%' + @TuKhoa + N'%'
            OR MaDanhBo     LIKE N'%' + @TuKhoa + N'%')
    ORDER BY MaDanhBo;
END
GO

/* Danh sach khach cua mot tuyen chua ghi chi so trong ky, kem chi so cu lay
   san tu ky truoc. Man hinh ghi so chi viec go chi so moi. */
CREATE PROCEDURE cn_ChiSo_CanGhi
    @MaKy    INT,
    @MaTuyen INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT k.MaKH, k.MaDanhBo, k.HoTen, k.DiaChi, k.SoNhanKhau,
           k.MaTuyen, t.TenTuyen, k.MaDoiTuong, d.TenDoiTuong,
           ChiSoCu   = dbo.fn_ChiSoCuoi(k.MaKH, @MaKy),
           TieuThuTB = dbo.fn_TieuThuTrungBinh(k.MaKH)
    FROM   tblKhachHang k
           INNER JOIN tblTuyenDoc t ON t.MaTuyen    = k.MaTuyen
           INNER JOIN tblDoiTuong d ON d.MaDoiTuong = k.MaDoiTuong
    WHERE  k.DangSuDung = 1
      AND  (@MaTuyen IS NULL OR k.MaTuyen = @MaTuyen)
      AND  NOT EXISTS (SELECT 1 FROM tblChiSo c
                       WHERE c.MaKy = @MaKy AND c.MaKH = k.MaKH)
    ORDER BY t.TenTuyen, k.MaDanhBo;
END
GO

CREATE PROCEDURE cn_ChiSo_Ghi
    @MaKy     INT,
    @MaKH     INT,
    @MaNV     INT,
    @NgayGhi  DATE,
    @ChiSoMoi INT,
    @GhiChu   NVARCHAR(255) = NULL,
    @MaChiSo  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM tblChiSo WHERE MaKy = @MaKy AND MaKH = @MaKH)
        THROW 61701, N'Khách hàng này đã được ghi chỉ số trong kỳ này rồi.', 1;

    DECLARE @cu INT = dbo.fn_ChiSoCuoi(@MaKH, @MaKy);
    IF @ChiSoMoi < @cu
        THROW 61702, N'Chỉ số mới không được nhỏ hơn chỉ số cũ của đồng hồ.', 1;

    INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi, GhiChu)
    VALUES (@MaKy, @MaKH, @MaNV, @NgayGhi, @cu, @ChiSoMoi, @GhiChu);

    SET @MaChiSo = SCOPE_IDENTITY();
END
GO

CREATE PROCEDURE cn_ChiSo_Sua
    @MaChiSo  INT,
    @NgayGhi  DATE,
    @ChiSoMoi INT,
    @GhiChu   NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM tblHoaDon WHERE MaChiSo = @MaChiSo AND TrangThai <> N'Đã hủy')
        THROW 61703, N'Chỉ số này đã có hóa đơn nên không sửa được. Hãy hủy hóa đơn trước.', 1;

    DECLARE @cu INT;
    SELECT @cu = ChiSoCu FROM tblChiSo WHERE MaChiSo = @MaChiSo;
    IF @cu IS NULL
        THROW 61704, N'Không tìm thấy bản ghi chỉ số cần sửa.', 1;
    IF @ChiSoMoi < @cu
        THROW 61702, N'Chỉ số mới không được nhỏ hơn chỉ số cũ của đồng hồ.', 1;

    UPDATE tblChiSo
    SET    NgayGhi = @NgayGhi, ChiSoMoi = @ChiSoMoi, GhiChu = @GhiChu
    WHERE  MaChiSo = @MaChiSo;
END
GO

CREATE PROCEDURE cn_ChiSo_Xoa
    @MaChiSo INT
AS
BEGIN
    SET NOCOUNT ON;

    /* Phai kiem hoa don TRUOC khi xoa, khong duoc de trigger bao.
       Khoa ngoai FK_HoaDon_ChiSo chan lenh DELETE som hon moi trigger AFTER
       DELETE, nen neu trong vao trigger thi nguoi dung nhan duoc cau tieng
       Anh cua may chu chu khong phai cau tieng Viet cua chuong trinh. */
    IF EXISTS (SELECT 1 FROM tblHoaDon WHERE MaChiSo = @MaChiSo)
        THROW 61012, N'Chỉ số này đã có hóa đơn nên không xóa được. Hãy hủy hóa đơn trước.', 1;

    DELETE tblChiSo WHERE MaChiSo = @MaChiSo;
    IF @@ROWCOUNT = 0
        THROW 61704, N'Không tìm thấy bản ghi chỉ số cần xóa.', 1;
END
GO

/* Xem truoc tien nuoc cua mot muc chi so, dung cho o tom tat tren man hinh
   ghi so truoc khi bam luu. */
CREATE PROCEDURE cn_ChiSo_XemTruocTien
    @MaKH     INT,
    @Ngay     DATE,
    @TieuThu  INT
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @dt INT, @nk INT;
    SELECT @dt = MaDoiTuong, @nk = SoNhanKhau FROM tblKhachHang WHERE MaKH = @MaKH;

    SELECT * FROM dbo.fn_TienNuoc(@dt, @Ngay, @TieuThu, @nk) ORDER BY Bac;
END
GO


/* ----------------------------------------------------------- 5.8 HOA DON */

CREATE PROCEDURE cn_HoaDon_TraCuu
    @MaKy      INT = NULL,
    @TrangThai NVARCHAR(20) = NULL,
    @TuKhoa    NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_HoaDon
    WHERE  (@MaKy      IS NULL OR MaKy = @MaKy)
      AND  (@TrangThai IS NULL OR TrangThai = @TrangThai)
      AND  (@TuKhoa    IS NULL OR @TuKhoa = N''
            OR SoHoaDon     LIKE N'%' + @TuKhoa + N'%'
            OR MaDanhBo     LIKE N'%' + @TuKhoa + N'%'
            OR TenKhachHang LIKE N'%' + @TuKhoa + N'%')
    ORDER BY SoHoaDon;
END
GO

CREATE PROCEDURE cn_HoaDon_ChiTietBac
    @MaHD INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT g.*
    FROM   tblHoaDon h
           INNER JOIN tblChiSo c    ON c.MaChiSo = h.MaChiSo
           INNER JOIN tblKhachHang k ON k.MaKH   = c.MaKH
           CROSS APPLY dbo.fn_TienNuoc(k.MaDoiTuong, h.NgayLap,
                                       c.TieuThu, k.SoNhanKhau) g
    WHERE  h.MaHD = @MaHD
    ORDER BY g.Bac;
END
GO

CREATE PROCEDURE cn_HoaDon_LapMot
    @MaChiSo INT,
    @NgayLap DATE,
    @MaHD    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM tblHoaDon WHERE MaChiSo = @MaChiSo)
        THROW 61801, N'Chỉ số này đã có hóa đơn rồi.', 1;

    DECLARE @dt INT, @nk INT, @tt INT, @thang INT, @nam INT;
    SELECT @dt = k.MaDoiTuong, @nk = k.SoNhanKhau, @tt = c.TieuThu,
           @thang = ky.Thang, @nam = ky.Nam
    FROM   tblChiSo c
           INNER JOIN tblKhachHang k ON k.MaKH = c.MaKH
           INNER JOIN tblKyGhi ky    ON ky.MaKy = c.MaKy
    WHERE  c.MaChiSo = @MaChiSo;

    IF @dt IS NULL
        THROW 61802, N'Không tìm thấy bản ghi chỉ số để lập hóa đơn.', 1;

    DECLARE @tien DECIMAL(18,0) = dbo.fn_TongTienNuoc(@dt, @NgayLap, @tt, @nk);
    DECLARE @ts DECIMAL(5,2), @tp DECIMAL(5,2);
    SELECT @ts = ThueSuat, @tp = TyLePhiBVMT FROM tblDoiTuong WHERE MaDoiTuong = @dt;

    DECLARE @so NVARCHAR(20) =
        N'HD' + RIGHT(CAST(@nam AS NVARCHAR(4)), 2)
              + RIGHT(N'0' + CAST(@thang AS NVARCHAR(2)), 2)
              + RIGHT(N'00000' + CAST(@MaChiSo AS NVARCHAR(10)), 5);

    INSERT tblHoaDon (SoHoaDon, MaChiSo, NgayLap, TienNuoc, ThueGTGT, PhiBVMT, TrangThai)
    VALUES (@so, @MaChiSo, @NgayLap, @tien,
            ROUND(@tien * @ts / 100.0, 0), ROUND(@tien * @tp / 100.0, 0),
            N'Chưa thu');

    SET @MaHD = SCOPE_IDENTITY();
END
GO

/* Lap hoa don cho ca ky: chay mot lan cho moi chi so chua co hoa don. */
CREATE PROCEDURE cn_HoaDon_LapCaKy
    @MaKy    INT,
    @NgayLap DATE,
    @SoLap   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT tblHoaDon (SoHoaDon, MaChiSo, NgayLap, TienNuoc, ThueGTGT, PhiBVMT, TrangThai)
    SELECT N'HD' + RIGHT(CAST(ky.Nam AS NVARCHAR(4)), 2)
                 + RIGHT(N'0' + CAST(ky.Thang AS NVARCHAR(2)), 2)
                 + RIGHT(N'00000' + CAST(c.MaChiSo AS NVARCHAR(10)), 5),
           c.MaChiSo, @NgayLap,
           t.Tien,
           ROUND(t.Tien * d.ThueSuat    / 100.0, 0),
           ROUND(t.Tien * d.TyLePhiBVMT / 100.0, 0),
           N'Chưa thu'
    FROM   tblChiSo c
           INNER JOIN tblKyGhi     ky ON ky.MaKy      = c.MaKy
           INNER JOIN tblKhachHang k  ON k.MaKH       = c.MaKH
           INNER JOIN tblDoiTuong  d  ON d.MaDoiTuong = k.MaDoiTuong
           CROSS APPLY (SELECT Tien = dbo.fn_TongTienNuoc(k.MaDoiTuong, @NgayLap,
                                                          c.TieuThu, k.SoNhanKhau)) t
    WHERE  c.MaKy = @MaKy
      AND  NOT EXISTS (SELECT 1 FROM tblHoaDon h WHERE h.MaChiSo = c.MaChiSo);

    SET @SoLap = @@ROWCOUNT;
END
GO

CREATE PROCEDURE cn_HoaDon_ThuTien
    @MaHD    INT,
    @NgayThu DATE,
    @MaNVThu INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @tt NVARCHAR(20);
    SELECT @tt = TrangThai FROM tblHoaDon WHERE MaHD = @MaHD;
    IF @tt IS NULL
        THROW 61803, N'Không tìm thấy hóa đơn.', 1;
    IF @tt = N'Đã thu'
        THROW 61804, N'Hóa đơn này đã thu tiền rồi.', 1;
    IF @tt = N'Đã hủy'
        THROW 61805, N'Hóa đơn này đã hủy nên không thu tiền được.', 1;

    UPDATE tblHoaDon
    SET    TrangThai = N'Đã thu', NgayThu = @NgayThu, MaNVThu = @MaNVThu
    WHERE  MaHD = @MaHD;
END
GO

CREATE PROCEDURE cn_HoaDon_Huy
    @MaHD   INT,
    @GhiChu NVARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @tt NVARCHAR(20);
    SELECT @tt = TrangThai FROM tblHoaDon WHERE MaHD = @MaHD;
    IF @tt IS NULL
        THROW 61803, N'Không tìm thấy hóa đơn.', 1;
    IF @tt = N'Đã thu'
        THROW 61806, N'Hóa đơn đã thu tiền thì không hủy được.', 1;

    UPDATE tblHoaDon
    SET    TrangThai = N'Đã hủy', NgayThu = NULL, MaNVThu = NULL, GhiChu = @GhiChu
    WHERE  MaHD = @MaHD;
END
GO

CREATE PROCEDURE cn_HoaDon_Xoa
    @MaHD INT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1 FROM tblHoaDon WHERE MaHD = @MaHD AND TrangThai = N'Đã thu')
        THROW 61807, N'Hóa đơn đã thu tiền thì không xóa được.', 1;

    DELETE tblHoaDon WHERE MaHD = @MaHD;
    IF @@ROWCOUNT = 0
        THROW 61803, N'Không tìm thấy hóa đơn cần xóa.', 1;
END
GO


/* ---------------------------------------------------------- 5.9 THONG KE */

CREATE PROCEDURE cn_ThongKe_TheoKy
AS
BEGIN
    SET NOCOUNT ON;
    SELECT k.Thang, k.Nam, k.TrangThai,
           SoKhachGhi = k.SoDaGhi,
           TongTieuThu = ISNULL((SELECT SUM(c.TieuThu) FROM tblChiSo c WHERE c.MaKy = k.MaKy), 0),
           SoHoaDon = k.SoHoaDon, SoDaThu = k.SoDaThu,
           TongTien = k.TongTien, DaThuTien = k.DaThuTien,
           ConNo = k.TongTien - k.DaThuTien
    FROM   vw_KyGhi k
    ORDER BY k.Nam DESC, k.Thang DESC;
END
GO

CREATE PROCEDURE cn_ThongKe_TheoTuyen
    @MaKy INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.TenTuyen, t.KhuVuc,
           TenNhanVien = ISNULL(n.HoTen, N'(chưa giao)'),
           SoKhachHang = COUNT(DISTINCT k.MaKH),
           SoDaGhi     = COUNT(c.MaChiSo),
           TongTieuThu = ISNULL(SUM(c.TieuThu), 0),
           TongTien    = ISNULL(SUM(h.TongTien), 0)
    FROM   tblTuyenDoc t
           LEFT JOIN tblNhanVien  n ON n.MaNV    = t.MaNV
           LEFT JOIN tblKhachHang k ON k.MaTuyen = t.MaTuyen AND k.DangSuDung = 1
           LEFT JOIN tblChiSo     c ON c.MaKH    = k.MaKH AND c.MaKy = @MaKy
           LEFT JOIN tblHoaDon    h ON h.MaChiSo = c.MaChiSo AND h.TrangThai <> N'Đã hủy'
    GROUP BY t.TenTuyen, t.KhuVuc, n.HoTen
    ORDER BY TongTien DESC;
END
GO

CREATE PROCEDURE cn_ThongKe_KhachDungNhieu
    @MaKy INT,
    @SoDong INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@SoDong)
           k.MaDanhBo, k.HoTen, k.DiaChi, d.TenDoiTuong, k.SoNhanKhau,
           c.ChiSoCu, c.ChiSoMoi, c.TieuThu,
           TongTien = ISNULL(h.TongTien, 0)
    FROM   tblChiSo c
           INNER JOIN tblKhachHang k ON k.MaKH       = c.MaKH
           INNER JOIN tblDoiTuong  d ON d.MaDoiTuong = k.MaDoiTuong
           LEFT  JOIN tblHoaDon    h ON h.MaChiSo    = c.MaChiSo
    WHERE  c.MaKy = @MaKy
    ORDER BY c.TieuThu DESC;
END
GO

CREATE PROCEDURE cn_ThongKe_CongNo
AS
BEGIN
    SET NOCOUNT ON;
    /* Ky cu nhat phai lay bang MIN tren chuoi 'nnnntt' vi so sanh chuoi kieu
       ay moi ra dung thu tu thoi gian; nhung nguoi doc thi quen '07/2026' chu
       khong quen '2026/07', nen dao lai o vong ngoai. */
    SELECT MaDanhBo, TenKhachHang, DiaChi, TenTuyen, SoHoaDonNo, TongNo,
           HoaDonCuNhat = RIGHT(KyCuNhat, 2) + N'/' + LEFT(KyCuNhat, 4)
    FROM (
        SELECT h.MaDanhBo, h.TenKhachHang, h.DiaChi, h.TenTuyen,
               SoHoaDonNo = COUNT(*),
               TongNo     = SUM(h.TongTien),
               KyCuNhat   = MIN(CAST(h.Nam AS NVARCHAR(4))
                                + RIGHT(N'0' + CAST(h.Thang AS NVARCHAR(2)), 2))
        FROM   vw_HoaDon h
        WHERE  h.TrangThai = N'Chưa thu'
        GROUP BY h.MaDanhBo, h.TenKhachHang, h.DiaChi, h.TenTuyen
    ) t
    ORDER BY TongNo DESC;
END
GO

CREATE PROCEDURE cn_ThongKe_TuoiNo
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

CREATE PROCEDURE cn_ThongKe_TheoDoiTuong
    @MaKy INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.TenDoiTuong,
           SoKhachHang = COUNT(DISTINCT k.MaKH),
           TongTieuThu = ISNULL(SUM(c.TieuThu), 0),
           TongTien    = ISNULL(SUM(h.TongTien), 0),
           DonGiaBinhQuan = CASE WHEN ISNULL(SUM(c.TieuThu), 0) = 0 THEN 0
                                 ELSE ROUND(ISNULL(SUM(h.TienNuoc), 0)
                                            / SUM(c.TieuThu), 0) END
    FROM   tblDoiTuong d
           LEFT JOIN tblKhachHang k ON k.MaDoiTuong = d.MaDoiTuong
           LEFT JOIN tblChiSo     c ON c.MaKH = k.MaKH AND c.MaKy = @MaKy
           LEFT JOIN tblHoaDon    h ON h.MaChiSo = c.MaChiSo AND h.TrangThai <> N'Đã hủy'
    GROUP BY d.TenDoiTuong
    ORDER BY TongTien DESC;
END
GO

CREATE PROCEDURE cn_ThongKe_NhanVienGhiSo
    @MaKy INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT n.MaSoNV, n.HoTen, n.VaiTro,
           SoTuyen  = (SELECT COUNT(*) FROM tblTuyenDoc t WHERE t.MaNV = n.MaNV),
           SoDaGhi  = COUNT(c.MaChiSo),
           TongTieuThu = ISNULL(SUM(c.TieuThu), 0),
           SoHoaDonDaThu = (SELECT COUNT(*) FROM tblHoaDon h
                            INNER JOIN tblChiSo c2 ON c2.MaChiSo = h.MaChiSo
                            WHERE h.MaNVThu = n.MaNV AND c2.MaKy = @MaKy)
    FROM   tblNhanVien n
           LEFT JOIN tblChiSo c ON c.MaNV = n.MaNV AND c.MaKy = @MaKy
    GROUP BY n.MaNV, n.MaSoNV, n.HoTen, n.VaiTro
    ORDER BY SoDaGhi DESC, n.HoTen;
END
GO

CREATE PROCEDURE cn_ThongKe_BieuGiaHienHanh
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.TenDoiTuong, b.Bac, b.TuM3, b.DenM3, b.DonGia,
           b.NgayHieuLuc,
           TheoNhanKhau = CASE WHEN d.TheoNhanKhau = 1 THEN N'Có' ELSE N'Không' END
    FROM   tblBieuGia b
           INNER JOIN tblDoiTuong d ON d.MaDoiTuong = b.MaDoiTuong
    WHERE  b.NgayHieuLuc = dbo.fn_NgayBieuGia(b.MaDoiTuong, GETDATE())
    ORDER BY d.TenDoiTuong, b.Bac;
END
GO

CREATE PROCEDURE cn_ThongKe_TraCuuKhoangNgay
    @TuNgay  DATE,
    @DenNgay DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT h.SoHoaDon, h.Thang, h.Nam, h.MaDanhBo, h.TenKhachHang,
           h.DiaChi, h.TenTuyen, h.TieuThu,
           h.TienNuoc, h.ThueGTGT, h.PhiBVMT, h.TongTien,
           h.TrangThai, h.NgayLap
    FROM   vw_HoaDon h
    WHERE  h.NgayLap BETWEEN @TuNgay AND @DenNgay
    ORDER BY h.NgayLap, h.SoHoaDon;
END
GO


/* --------------------------------------------------------- 5.10 BAO CAO

   Hai thu tuc nay chi de nap du lieu cho hai mau Crystal Reports. Chung lay
   dung hai khung nhin ma tep .rpt da duoc dung theo, nen bang ket qua tra ve
   khop tung cot mot voi lieu do bao cao dang cho - thieu hay thua mot cot la
   Crystal khong ve ra duoc. Vi the dung SELECT * chu khong liet ke lai cot:
   sau nay them cot vao khung nhin thi bao cao van chay. */

CREATE PROCEDURE cn_BaoCao_HoaDon
    @SoHoaDon NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_ChiTietHoaDon
    WHERE  SoHoaDon = @SoHoaDon
    ORDER BY ThuTu;
END
GO

CREATE PROCEDURE cn_BaoCao_BangKe
    @MaKy INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM vw_BaoCaoHoaDon
    WHERE  MaKy = @MaKy
    ORDER BY SoHoaDon;
END
GO


/* ==========================================================================
   6. DU LIEU MAU

   Cac ky ghi so tinh nguoc tu thang hien tai nen chay luc nao du lieu cung
   moi. Bon ky truoc da chot va da lap hoa don, ky thang nay dang ghi do dang.
   ========================================================================== */

SET NOCOUNT ON;
GO

/* --- 6.1 Nhan vien --- */
INSERT tblNhanVien (MaSoNV, HoTen, TenDangNhap, MatKhau, VaiTro, DienThoai, NgayVaoLam)
VALUES (N'NV001', N'Chu Hồng Quân', N'quan', N'quan123', N'Quản trị', N'0912345601', DATEADD(YEAR, -3, CAST(GETDATE() AS DATE)));
INSERT tblNhanVien (MaSoNV, HoTen, TenDangNhap, MatKhau, VaiTro, DienThoai, NgayVaoLam)
VALUES (N'NV002', N'Nguyễn Hồng Quân', N'quannh', N'123456', N'Nhân viên ghi số', N'0912345602', DATEADD(YEAR, -3, CAST(GETDATE() AS DATE)));
INSERT tblNhanVien (MaSoNV, HoTen, TenDangNhap, MatKhau, VaiTro, DienThoai, NgayVaoLam)
VALUES (N'NV003', N'Nguyễn Văn Quân', N'quannv', N'123456', N'Nhân viên ghi số', N'0912345603', DATEADD(YEAR, -3, CAST(GETDATE() AS DATE)));
INSERT tblNhanVien (MaSoNV, HoTen, TenDangNhap, MatKhau, VaiTro, DienThoai, NgayVaoLam)
VALUES (N'NV004', N'Nguyễn Tân Quý', N'quynt', N'123456', N'Nhân viên ghi số', N'0912345604', DATEADD(YEAR, -3, CAST(GETDATE() AS DATE)));
INSERT tblNhanVien (MaSoNV, HoTen, TenDangNhap, MatKhau, VaiTro, DienThoai, NgayVaoLam)
VALUES (N'NV005', N'Trần Xuân Quý', N'quytx', N'123456', N'Kế toán', N'0912345605', DATEADD(YEAR, -3, CAST(GETDATE() AS DATE)));
GO

/* --- 6.2 Tuyen doc so --- */
INSERT tblTuyenDoc (TenTuyen, KhuVuc, MaNV) VALUES (N'Tuyến 01 - Quang Trung', N'Phường Quang Trung', 2);
INSERT tblTuyenDoc (TenTuyen, KhuVuc, MaNV) VALUES (N'Tuyến 02 - Lê Lợi', N'Phường Lê Lợi', 2);
INSERT tblTuyenDoc (TenTuyen, KhuVuc, MaNV) VALUES (N'Tuyến 03 - Trần Phú', N'Phường Trần Phú', 3);
INSERT tblTuyenDoc (TenTuyen, KhuVuc, MaNV) VALUES (N'Tuyến 04 - Nguyễn Trãi', N'Phường Nguyễn Trãi', 3);
INSERT tblTuyenDoc (TenTuyen, KhuVuc, MaNV) VALUES (N'Tuyến 05 - Tân Lập', N'Xã Tân Lập', 4);
GO

/* --- 6.3 Doi tuong su dung --- */
INSERT tblDoiTuong (TenDoiTuong, MoTa, TheoNhanKhau, ThueSuat, TyLePhiBVMT)
VALUES (N'Sinh hoạt hộ gia đình', N'Nước dùng cho sinh hoạt của hộ dân cư, hạn mức mỗi bậc nhân theo số nhân khẩu', 1, 5, 10);
INSERT tblDoiTuong (TenDoiTuong, MoTa, TheoNhanKhau, ThueSuat, TyLePhiBVMT)
VALUES (N'Cơ quan hành chính', N'Trụ sở cơ quan nhà nước, trường học, bệnh viện', 0, 5, 10);
INSERT tblDoiTuong (TenDoiTuong, MoTa, TheoNhanKhau, ThueSuat, TyLePhiBVMT)
VALUES (N'Đơn vị sản xuất', N'Nhà máy, cơ sở sản xuất trong địa bàn', 0, 5, 15);
INSERT tblDoiTuong (TenDoiTuong, MoTa, TheoNhanKhau, ThueSuat, TyLePhiBVMT)
VALUES (N'Kinh doanh dịch vụ', N'Nhà hàng, khách sạn, cửa hàng dịch vụ', 0, 5, 15);
GO

/* --- 6.4 Bieu gia theo bac ---
   Hai dot gia: dot cu ap dung tu dau nam ngoai, dot moi tu dau thang nay tru
   di hai thang. Nho co hai dot ma nhin vao hoa don cac ky la thay ro gia da
   doi giua chung, con hoa don ky cu tinh lai van ra dung so cu. */
DECLARE @gia_cu  DATE = DATEFROMPARTS(YEAR(GETDATE()) - 1, 1, 1);
DECLARE @gia_moi DATE = DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1));

INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (1, @gia_cu, 1, 0, 10, 6000, N'Biểu giá cũ');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (1, @gia_moi, 1, 0, 10, 6800, N'Biểu giá điều chỉnh');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (1, @gia_cu, 2, 10, 20, 7100, N'Biểu giá cũ');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (1, @gia_moi, 2, 10, 20, 8100, N'Biểu giá điều chỉnh');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (1, @gia_cu, 3, 20, 30, 8700, N'Biểu giá cũ');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (1, @gia_moi, 3, 20, 30, 9900, N'Biểu giá điều chỉnh');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (1, @gia_cu, 4, 30, NULL, 15900, N'Biểu giá cũ');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (1, @gia_moi, 4, 30, NULL, 18000, N'Biểu giá điều chỉnh');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (2, @gia_cu, 1, 0, NULL, 12000, N'Biểu giá cũ');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (2, @gia_moi, 1, 0, NULL, 13500, N'Biểu giá điều chỉnh');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (3, @gia_cu, 1, 0, NULL, 11600, N'Biểu giá cũ');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (3, @gia_moi, 1, 0, NULL, 13100, N'Biểu giá điều chỉnh');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (4, @gia_cu, 1, 0, NULL, 22100, N'Biểu giá cũ');
INSERT tblBieuGia (MaDoiTuong, NgayHieuLuc, Bac, TuM3, DenM3, DonGia, GhiChu)
VALUES (4, @gia_moi, 1, 0, NULL, 24900, N'Biểu giá điều chỉnh');
GO

/* --- 6.5 Khach hang --- */
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10001', N'Đặng Thị Thảo', N'0051015407', N'161 Lê Lợi', N'0961144753', 1, 1, 6, 672, DATEADD(MONTH, -39, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10002', N'Ngô Thị Hùng', N'0047753458', N'94 Nguyễn Trãi', N'0999476552', 2, 1, 2, 167, DATEADD(MONTH, -40, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10003', N'Bùi Đức Quyên', N'0068186732', N'54 Hoàng Diệu', N'0945744695', 3, 1, 6, 605, DATEADD(MONTH, -38, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10004', N'Ngô Văn Yến', N'0059539583', N'176 Trần Phú', N'0911113211', 4, 1, 7, 228, DATEADD(MONTH, -28, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10005', N'Ngô Hữu Thảo', N'0017630884', N'49 Hoàng Diệu', N'0984427592', 5, 1, 5, 283, DATEADD(MONTH, -33, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10006', N'Trần Đức An', N'0026663049', N'158 Phan Chu Trinh', N'0925192370', 1, 1, 4, 794, DATEADD(MONTH, -33, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10007', N'Vũ Văn Vân', N'0019282274', N'31 Nguyễn Trãi', N'0919790718', 2, 1, 5, 675, DATEADD(MONTH, -33, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10008', N'Vũ Tuấn Giang', N'0017799786', N'166 Trần Phú', N'0974773153', 3, 1, 1, 495, DATEADD(MONTH, -24, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10009', N'Lê Đức Thảo', N'0053223707', N'45 Lê Lợi', N'0980951455', 4, 1, 1, 452, DATEADD(MONTH, -27, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10010', N'Hoàng Thanh Đạt', N'0061878964', N'151 Tân Lập', N'0921626585', 5, 1, 3, 429, DATEADD(MONTH, -30, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10011', N'Đặng Minh Cường', N'0073540903', N'176 Tân Lập', N'0973147229', 1, 1, 3, 296, DATEADD(MONTH, -37, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10012', N'Phạm Đức Bình', N'0047061382', N'184 Lê Lợi', N'0994497106', 2, 1, 1, 426, DATEADD(MONTH, -19, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10013', N'Đặng Minh Mai', N'0081902659', N'212 Ngô Quyền', N'0983063941', 3, 1, 7, 656, DATEADD(MONTH, -14, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10014', N'Trần Thị Trung', N'0093212394', N'55 Ngô Quyền', N'0973650069', 4, 1, 4, 794, DATEADD(MONTH, -32, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10015', N'Ngô Đức Dũng', N'0089523949', N'2 Quang Trung', N'0939506608', 5, 1, 3, 796, DATEADD(MONTH, -9, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10016', N'Đỗ Thị Bình', N'0047162424', N'144 Tân Lập', N'0997430167', 1, 1, 5, 482, DATEADD(MONTH, -15, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10017', N'Bùi Hữu Mai', N'0084522962', N'31 Quang Trung', N'0920782504', 2, 1, 1, 629, DATEADD(MONTH, -10, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10018', N'Đỗ Văn Yến', N'0087337108', N'7 Trần Phú', N'0985709335', 3, 1, 3, 575, DATEADD(MONTH, -12, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10019', N'Hoàng Thị Vân', N'0027252099', N'122 Lê Lợi', N'0958083204', 4, 1, 6, 883, DATEADD(MONTH, -31, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10020', N'Nguyễn Thanh An', N'0080599038', N'211 Lê Lợi', N'0925271571', 5, 1, 4, 472, DATEADD(MONTH, -18, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10021', N'Ngô Tuấn Oanh', N'0089295873', N'144 Hoàng Diệu', N'0963399990', 1, 1, 5, 387, DATEADD(MONTH, -17, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10022', N'Lê Ngọc Yến', N'0052384908', N'23 Tân Lập', N'0917906077', 2, 1, 1, 131, DATEADD(MONTH, -19, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10023', N'Hoàng Đức Phúc', N'0031772050', N'45 Nguyễn Trãi', N'0993164671', 3, 1, 2, 801, DATEADD(MONTH, -25, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10024', N'Trần Quang Cường', N'0019920854', N'36 Lê Lợi', N'0991191218', 4, 1, 4, 498, DATEADD(MONTH, -27, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10025', N'Trần Tuấn Mai', N'0070182219', N'181 Tân Lập', N'0981602106', 5, 1, 6, 839, DATEADD(MONTH, -15, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10026', N'Trần Minh Khanh', N'0078666041', N'240 Lê Lợi', N'0930204015', 1, 1, 3, 278, DATEADD(MONTH, -10, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10027', N'Đặng Đức Cường', N'0060999102', N'22 Ngô Quyền', N'0988345646', 2, 1, 7, 359, DATEADD(MONTH, -21, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10028', N'Nguyễn Quang Mai', N'0070521256', N'64 Tân Lập', N'0992497079', 3, 1, 7, 622, DATEADD(MONTH, -14, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10029', N'Đặng Thị An', N'0091375520', N'249 Ngô Quyền', N'0959358127', 4, 1, 6, 184, DATEADD(MONTH, -31, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10030', N'Đặng Thị Cường', N'0057469792', N'5 Nguyễn Trãi', N'0938858194', 5, 1, 5, 409, DATEADD(MONTH, -39, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10031', N'Trường THCS Quang Trung', N'0095140955', N'122 Lê Lợi', N'0928050886', 1, 2, 1, 1313, DATEADD(MONTH, -25, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10032', N'Trạm Y tế phường Lê Lợi', N'0027594824', N'174 Phan Chu Trinh', N'0971526023', 2, 2, 1, 1481, DATEADD(MONTH, -34, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10033', N'UBND phường Trần Phú', N'0079929327', N'113 Trần Phú', N'0950272324', 3, 2, 1, 1085, DATEADD(MONTH, -29, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10034', N'Trường Tiểu học Tân Lập', N'0010225196', N'226 Quang Trung', N'0980915260', 4, 2, 1, 1538, DATEADD(MONTH, -19, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10035', N'Công ty CP Cơ khí Tân Lập', N'0074041505', N'89 Lê Lợi', N'0958347884', 5, 3, 1, 1053, DATEADD(MONTH, -15, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10036', N'Xưởng may Đại Thành', N'0077210116', N'94 Phan Chu Trinh', N'0969851314', 1, 3, 1, 1523, DATEADD(MONTH, -21, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10037', N'Nhà máy nước đá Hồng Phát', N'0054713711', N'238 Ngô Quyền', N'0996978351', 2, 3, 1, 2010, DATEADD(MONTH, -8, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10038', N'Nhà hàng Sen Hồ', N'0038011224', N'151 Quang Trung', N'0987558776', 3, 4, 1, 3399, DATEADD(MONTH, -36, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10039', N'Khách sạn Bình Minh', N'0079345679', N'111 Quang Trung', N'0930342081', 4, 4, 1, 2074, DATEADD(MONTH, -27, CAST(GETDATE() AS DATE)));
INSERT tblKhachHang (MaDanhBo, HoTen, SoGiayTo, DiaChi, DienThoai, MaTuyen, MaDoiTuong, SoNhanKhau, ChiSoBanDau, NgayDangKy)
VALUES (N'DB10040', N'Cửa hàng giặt là Sạch Xanh', N'0050787126', N'222 Nguyễn Trãi', N'0975579722', 5, 4, 1, 602, DATEADD(MONTH, -34, CAST(GETDATE() AS DATE)));
GO

/* --- 6.6 Ky ghi so ---
   Nam ky: bon ky truoc da chot, ky cua thang nay dang ghi. */
DECLARE @dau DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
INSERT tblKyGhi (Thang, Nam, NgayBatDau, TrangThai)
SELECT MONTH(m), YEAR(m), m, N'Đang ghi' FROM (SELECT m = DATEADD(MONTH, -4, @dau)) x;
INSERT tblKyGhi (Thang, Nam, NgayBatDau, TrangThai)
SELECT MONTH(m), YEAR(m), m, N'Đang ghi' FROM (SELECT m = DATEADD(MONTH, -3, @dau)) x;
INSERT tblKyGhi (Thang, Nam, NgayBatDau, TrangThai)
SELECT MONTH(m), YEAR(m), m, N'Đang ghi' FROM (SELECT m = DATEADD(MONTH, -2, @dau)) x;
INSERT tblKyGhi (Thang, Nam, NgayBatDau, TrangThai)
SELECT MONTH(m), YEAR(m), m, N'Đang ghi' FROM (SELECT m = DATEADD(MONTH, -1, @dau)) x;
INSERT tblKyGhi (Thang, Nam, NgayBatDau, TrangThai)
SELECT MONTH(m), YEAR(m), m, N'Đang ghi' FROM (SELECT m = DATEADD(MONTH, -0, @dau)) x;
GO

/* --- 6.7 Chi so dong ho ---
   Chi so cu cua ky sau lay dung chi so moi cua ky truoc. Trigger
   trg_ChiSo_LienTuc kiem lai tung dong, nen neu bo so nay tinh sai thi script
   dung ngay tai day. */
/* ky thu 1 (lui 4 thang) - 40 ban ghi */
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 1, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 672, 701);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 2, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 167, 201);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 3, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 605, 799);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 4, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 228, 287);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 5, 4, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 283, 323);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 6, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 794, 822);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 7, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 675, 741);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 8, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 495, 508);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 9, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 452, 460);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 10, 4, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 429, 451);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 11, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 296, 322);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 12, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 426, 441);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 13, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 656, 696);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 14, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 794, 817);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 15, 4, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 796, 848);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 16, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 482, 648);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 17, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 629, 641);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 18, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 575, 587);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 19, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 883, 915);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 20, 4, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 472, 565);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 21, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 387, 505);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 22, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 131, 144);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 23, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 801, 833);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 24, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 498, 526);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 25, 4, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 839, 871);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 26, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 278, 293);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 27, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 359, 392);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 28, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 622, 669);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 29, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 184, 271);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 30, 4, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 409, 439);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 31, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1313, 1432);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 32, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1481, 1554);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 33, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1085, 1204);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 34, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1538, 1643);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 35, 4, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1053, 1285);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 36, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1523, 1766);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 37, 2, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2010, 2216);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 38, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 3399, 3533);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 39, 3, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2074, 2221);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (1, 40, 4, DATEADD(DAY, 25, DATEADD(MONTH, -4, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 602, 776);
GO

/* ky thu 2 (lui 3 thang) - 40 ban ghi */
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 1, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 701, 728);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 2, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 201, 242);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 3, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 799, 998);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 4, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 287, 341);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 5, 4, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 323, 358);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 6, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 822, 853);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 7, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 741, 808);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 8, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 508, 520);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 9, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 460, 468);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 10, 4, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 451, 475);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 11, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 322, 340);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 12, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 441, 460);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 13, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 696, 729);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 14, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 817, 840);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 15, 4, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 848, 900);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 16, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 648, 810);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 17, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 641, 651);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 18, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 587, 595);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 19, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 915, 946);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 20, 4, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 565, 657);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 21, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 505, 619);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 22, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 144, 159);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 23, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 833, 870);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 24, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 526, 547);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 25, 4, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 871, 897);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 26, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 293, 310);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 27, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 392, 422);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 28, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 669, 709);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 29, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 271, 357);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 30, 4, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 439, 467);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 31, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1432, 1535);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 32, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1554, 1653);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 33, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1204, 1309);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 34, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1643, 1708);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 35, 4, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1285, 1504);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 36, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1766, 1971);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 37, 2, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2216, 2463);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 38, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 3533, 3675);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 39, 3, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2221, 2399);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (2, 40, 4, DATEADD(DAY, 25, DATEADD(MONTH, -3, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 776, 904);
GO

/* ky thu 3 (lui 2 thang) - 40 ban ghi */
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 1, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 728, 750);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 2, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 242, 277);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 3, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 998, 1193);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 4, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 341, 397);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 5, 4, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 358, 389);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 6, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 853, 888);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 7, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 808, 878);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 8, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 520, 533);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 9, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 468, 485);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 10, 4, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 475, 500);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 11, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 340, 362);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 12, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 460, 482);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 13, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 729, 762);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 14, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 840, 862);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 15, 4, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 900, 950);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 16, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 810, 975);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 17, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 651, 661);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 18, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 595, 604);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 19, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 946, 972);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 20, 4, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 657, 745);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 21, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 619, 739);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 22, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 159, 175);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 23, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 870, 902);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 24, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 547, 573);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 25, 4, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 897, 932);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 26, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 310, 320);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 27, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 422, 449);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 28, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 709, 753);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 29, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 357, 438);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 30, 4, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 467, 496);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 31, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1535, 1604);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 32, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1653, 1772);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 33, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1309, 1387);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 34, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1708, 1818);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 35, 4, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1504, 1749);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 36, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1971, 2193);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 37, 2, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2463, 2685);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 38, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 3675, 3847);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 39, 3, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2399, 2537);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (3, 40, 4, DATEADD(DAY, 25, DATEADD(MONTH, -2, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 904, 1084);
GO

/* ky thu 4 (lui 1 thang) - 40 ban ghi */
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 1, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 750, 776);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 2, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 277, 318);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 3, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1193, 1390);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 4, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 397, 450);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 5, 4, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 389, 421);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 6, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 888, 916);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 7, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 878, 941);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 8, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 533, 545);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 9, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 485, 498);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 10, 4, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 500, 522);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 11, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 362, 382);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 12, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 482, 503);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 13, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 762, 795);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 14, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 862, 882);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 15, 4, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 950, 1003);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 16, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 975, 1141);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 17, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 661, 668);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 18, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 604, 619);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 19, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 972, 999);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 20, 4, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 745, 837);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 21, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 739, 859);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 22, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 175, 184);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 23, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 902, 931);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 24, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 573, 597);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 25, 4, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 932, 967);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 26, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 320, 333);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 27, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 449, 479);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 28, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 753, 792);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 29, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 438, 527);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 30, 4, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 496, 526);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 31, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1604, 1688);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 32, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1772, 1872);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 33, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1387, 1487);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 34, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1818, 1888);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 35, 4, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1749, 1991);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 36, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2193, 2413);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 37, 2, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2685, 2918);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 38, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 3847, 3980);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 39, 3, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 2537, 2704);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (4, 40, 4, DATEADD(DAY, 25, DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1084, 1262);
GO

/* ky thu 5 (lui 0 thang) - 12 ban ghi */
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 1, 2, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 776, 803);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 2, 2, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 318, 354);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 3, 3, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 1390, 1586);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 4, 3, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 450, 509);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 5, 4, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 421, 452);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 6, 2, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 916, 945);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 7, 2, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 941, 1002);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 8, 3, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 545, 561);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 9, 3, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 498, 507);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 10, 4, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 522, 546);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 11, 2, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 382, 402);
INSERT tblChiSo (MaKy, MaKH, MaNV, NgayGhi, ChiSoCu, ChiSoMoi) VALUES (5, 12, 2, DATEADD(DAY, 25, DATEADD(MONTH, -0, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))), 503, 521);
GO

/* --- 6.8 Hoa don ---
   Lap hoa don cho bon ky da xong bang chinh thu tuc cn_HoaDon_LapCaKy, ngay
   lap la ngay cuoi thang cua ky do. Lam vay thi so tien trong du lieu mau la
   do chuong trinh tinh ra chu khong phai go tay, sai la lo ngay. */
DECLARE @n INT, @ngay DATE;
SET @ngay = EOMONTH(DATEADD(MONTH, -4, GETDATE()));
EXEC cn_HoaDon_LapCaKy @MaKy = 1, @NgayLap = @ngay, @SoLap = @n OUTPUT;
SET @ngay = EOMONTH(DATEADD(MONTH, -3, GETDATE()));
EXEC cn_HoaDon_LapCaKy @MaKy = 2, @NgayLap = @ngay, @SoLap = @n OUTPUT;
SET @ngay = EOMONTH(DATEADD(MONTH, -2, GETDATE()));
EXEC cn_HoaDon_LapCaKy @MaKy = 3, @NgayLap = @ngay, @SoLap = @n OUTPUT;
SET @ngay = EOMONTH(DATEADD(MONTH, -1, GETDATE()));
EXEC cn_HoaDon_LapCaKy @MaKy = 4, @NgayLap = @ngay, @SoLap = @n OUTPUT;
GO

/* --- 6.9 Thu tien ---
   Ky cang cu thi thu duoc cang nhieu. Ky vua roi con mot phan chua thu de
   bang cong no co so lieu that.

   Chon hoa don nao da thu bang cach nhan ma hoa don voi mot so nguyen to roi
   lay du cho 100. Neu lay thang ma hoa don thi ky dau chi co ma tu 1 den 40,
   du cho 100 luon nho hon nguong nen ca ky deu thanh da thu. */
DECLARE @thu DATE;
SET @thu = DATEADD(DAY, 8, EOMONTH(DATEADD(MONTH, -4, GETDATE())));
UPDATE h
SET    TrangThai = N'Đã thu', NgayThu = @thu, MaNVThu = 5
FROM   tblHoaDon h
       INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
WHERE  c.MaKy = 1 AND (h.MaHD * 7919) % 100 < 95;
SET @thu = DATEADD(DAY, 8, EOMONTH(DATEADD(MONTH, -3, GETDATE())));
UPDATE h
SET    TrangThai = N'Đã thu', NgayThu = @thu, MaNVThu = 5
FROM   tblHoaDon h
       INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
WHERE  c.MaKy = 2 AND (h.MaHD * 7919) % 100 < 90;
SET @thu = DATEADD(DAY, 8, EOMONTH(DATEADD(MONTH, -2, GETDATE())));
UPDATE h
SET    TrangThai = N'Đã thu', NgayThu = @thu, MaNVThu = 5
FROM   tblHoaDon h
       INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
WHERE  c.MaKy = 3 AND (h.MaHD * 7919) % 100 < 80;
SET @thu = DATEADD(DAY, 8, EOMONTH(DATEADD(MONTH, -1, GETDATE())));
UPDATE h
SET    TrangThai = N'Đã thu', NgayThu = @thu, MaNVThu = 5
FROM   tblHoaDon h
       INNER JOIN tblChiSo c ON c.MaChiSo = h.MaChiSo
WHERE  c.MaKy = 4 AND (h.MaHD * 7919) % 100 < 55;
GO

/* --- 6.10 Chot bon ky da xong ---
   Chot bang chinh thu tuc cn_KyGhi_Chot, nen neu con chi so nao chua co hoa
   don thi thu tuc se chan lai. */
DECLARE @c DATE;
SET @c = DATEADD(DAY, 2, EOMONTH(DATEADD(MONTH, -4, GETDATE())));
EXEC cn_KyGhi_Chot @MaKy = 1, @NgayChot = @c;
SET @c = DATEADD(DAY, 2, EOMONTH(DATEADD(MONTH, -3, GETDATE())));
EXEC cn_KyGhi_Chot @MaKy = 2, @NgayChot = @c;
SET @c = DATEADD(DAY, 2, EOMONTH(DATEADD(MONTH, -2, GETDATE())));
EXEC cn_KyGhi_Chot @MaKy = 3, @NgayChot = @c;
SET @c = DATEADD(DAY, 2, EOMONTH(DATEADD(MONTH, -1, GETDATE())));
EXEC cn_KyGhi_Chot @MaKy = 4, @NgayChot = @c;
GO

PRINT N'--- Da nap xong du lieu mau ---';
GO
