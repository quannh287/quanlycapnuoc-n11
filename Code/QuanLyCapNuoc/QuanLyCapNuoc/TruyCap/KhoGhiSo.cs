using System;
using System.Collections.Generic;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.TruyCap
{
    /// <summary>Kỳ ghi số và chỉ số đồng hồ.</summary>
    public class KhoGhiSo
    {
        public List<KyGhi> TraCuuKy(int? nam)
        {
            return Ket.LayDanhSach<KyGhi>("cn_KyGhi_TraCuu", Ket.TS("@Nam", nam));
        }

        public KyGhi KyMoiNhat()
        {
            return Ket.LayMot<KyGhi>("cn_KyGhi_KyMoiNhat");
        }

        public int ThemKy(int thang, int nam, DateTime ngayBatDau, string ghiChu)
        {
            return Ket.ChayLayMa("cn_KyGhi_Them", "@MaKy",
                Ket.TS("@Thang", thang),
                Ket.TS("@Nam", nam),
                Ket.TS("@NgayBatDau", ngayBatDau),
                Ket.TSChuoi("@GhiChu", ghiChu));
        }

        public void ChotKy(int maKy, DateTime ngayChot)
        {
            Ket.Chay("cn_KyGhi_Chot",
                Ket.TS("@MaKy", maKy), Ket.TS("@NgayChot", ngayChot));
        }

        public void MoLaiKy(int maKy)
        {
            Ket.Chay("cn_KyGhi_MoLai", Ket.TS("@MaKy", maKy));
        }

        public void XoaKy(int maKy)
        {
            Ket.Chay("cn_KyGhi_Xoa", Ket.TS("@MaKy", maKy));
        }

        // ---------------------------------------------------------- chi so

        public List<ChiSo> TraCuuChiSo(int? maKy, int? maTuyen, string tuKhoa)
        {
            return Ket.LayDanhSach<ChiSo>("cn_ChiSo_TraCuu",
                Ket.TS("@MaKy", maKy),
                Ket.TS("@MaTuyen", maTuyen),
                Ket.TSChuoi("@TuKhoa", tuKhoa));
        }

        /// <summary>Khách của tuyến chưa ghi chỉ số trong kỳ, kèm sẵn chỉ số cũ.</summary>
        public List<KhachCanGhi> DanhSachCanGhi(int maKy, int? maTuyen)
        {
            return Ket.LayDanhSach<KhachCanGhi>("cn_ChiSo_CanGhi",
                Ket.TS("@MaKy", maKy),
                Ket.TS("@MaTuyen", maTuyen));
        }

        public int Ghi(int maKy, int maKH, int maNV, DateTime ngayGhi,
                       int chiSoMoi, string ghiChu)
        {
            return Ket.ChayLayMa("cn_ChiSo_Ghi", "@MaChiSo",
                Ket.TS("@MaKy", maKy),
                Ket.TS("@MaKH", maKH),
                Ket.TS("@MaNV", maNV),
                Ket.TS("@NgayGhi", ngayGhi),
                Ket.TS("@ChiSoMoi", chiSoMoi),
                Ket.TSChuoi("@GhiChu", ghiChu));
        }

        public void SuaChiSo(int maChiSo, DateTime ngayGhi, int chiSoMoi, string ghiChu)
        {
            Ket.Chay("cn_ChiSo_Sua",
                Ket.TS("@MaChiSo", maChiSo),
                Ket.TS("@NgayGhi", ngayGhi),
                Ket.TS("@ChiSoMoi", chiSoMoi),
                Ket.TSChuoi("@GhiChu", ghiChu));
        }

        public void XoaChiSo(int maChiSo)
        {
            Ket.Chay("cn_ChiSo_Xoa", Ket.TS("@MaChiSo", maChiSo));
        }

        /// <summary>Xem trước tiền nước của một mức tiêu thụ, trước khi lưu.</summary>
        public List<DongTienNuoc> XemTruocTien(int maKH, DateTime ngay, int tieuThu)
        {
            return Ket.LayDanhSach<DongTienNuoc>("cn_ChiSo_XemTruocTien",
                Ket.TS("@MaKH", maKH),
                Ket.TS("@Ngay", ngay),
                Ket.TS("@TieuThu", tieuThu));
        }
    }
}
