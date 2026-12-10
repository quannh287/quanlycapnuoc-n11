using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.TruyCap
{
    /// <summary>Hóa đơn tiền nước, thu tiền và các bảng thống kê.</summary>
    public class KhoHoaDon
    {
        public List<HoaDon> TraCuu(int? maKy, string trangThai, string tuKhoa)
        {
            return Ket.LayDanhSach<HoaDon>("cn_HoaDon_TraCuu",
                Ket.TS("@MaKy", maKy),
                Ket.TSChuoi("@TrangThai", trangThai),
                Ket.TSChuoi("@TuKhoa", tuKhoa));
        }

        public List<DongTienNuoc> ChiTietBac(int maHD)
        {
            return Ket.LayDanhSach<DongTienNuoc>("cn_HoaDon_ChiTietBac",
                Ket.TS("@MaHD", maHD));
        }

        public int LapMot(int maChiSo, DateTime ngayLap)
        {
            return Ket.ChayLayMa("cn_HoaDon_LapMot", "@MaHD",
                Ket.TS("@MaChiSo", maChiSo),
                Ket.TS("@NgayLap", ngayLap));
        }

        public int LapCaKy(int maKy, DateTime ngayLap)
        {
            return Ket.ChayLayMa("cn_HoaDon_LapCaKy", "@SoLap",
                Ket.TS("@MaKy", maKy),
                Ket.TS("@NgayLap", ngayLap));
        }

        public void ThuTien(int maHD, DateTime ngayThu, int maNVThu)
        {
            Ket.Chay("cn_HoaDon_ThuTien",
                Ket.TS("@MaHD", maHD),
                Ket.TS("@NgayThu", ngayThu),
                Ket.TS("@MaNVThu", maNVThu));
        }

        public void Huy(int maHD, string ghiChu)
        {
            Ket.Chay("cn_HoaDon_Huy",
                Ket.TS("@MaHD", maHD), Ket.TSChuoi("@GhiChu", ghiChu));
        }

        public void Xoa(int maHD)
        {
            Ket.Chay("cn_HoaDon_Xoa", Ket.TS("@MaHD", maHD));
        }

        public DataTable BangKeBaoCao(int maKy)
        {
            return Ket.LayBang("cn_BaoCao_BangKe", Ket.TS("@MaKy", maKy));
        }

        public DataTable HoaDonBaoCao(string soHoaDon)
        {
            return Ket.LayBang("cn_BaoCao_HoaDon", Ket.TSChuoi("@SoHoaDon", soHoaDon));
        }

        // -------------------------------------------------------- thong ke

        public DataTable TheoKy()
        {
            return Ket.LayBang("cn_ThongKe_TheoKy");
        }

        public DataTable TheoTuyen(int maKy)
        {
            return Ket.LayBang("cn_ThongKe_TheoTuyen", Ket.TS("@MaKy", maKy));
        }

        public DataTable KhachDungNhieu(int maKy, int soDong)
        {
            return Ket.LayBang("cn_ThongKe_KhachDungNhieu",
                Ket.TS("@MaKy", maKy), Ket.TS("@SoDong", soDong));
        }

        public DataTable CongNo()
        {
            return Ket.LayBang("cn_ThongKe_CongNo");
        }

        public DataTable TuoiNo()
        {
            return Ket.LayBang("cn_ThongKe_TuoiNo");
        }

        public DataTable TheoDoiTuong(int maKy)
        {
            return Ket.LayBang("cn_ThongKe_TheoDoiTuong", Ket.TS("@MaKy", maKy));
        }

        public DataTable NhanVienGhiSo(int maKy)
        {
            return Ket.LayBang("cn_ThongKe_NhanVienGhiSo", Ket.TS("@MaKy", maKy));
        }

        public DataTable BieuGiaHienHanh()
        {
            return Ket.LayBang("cn_ThongKe_BieuGiaHienHanh");
        }

        public DataTable TraCuuKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            return Ket.LayBang("cn_ThongKe_TraCuuKhoangNgay",
                Ket.TS("@TuNgay", tuNgay), Ket.TS("@DenNgay", denNgay));
        }
    }
}
