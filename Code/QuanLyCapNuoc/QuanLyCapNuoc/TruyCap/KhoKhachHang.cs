using System.Collections.Generic;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.TruyCap
{
    /// <summary>Hồ sơ khách hàng dùng nước.</summary>
    public class KhoKhachHang
    {
        public List<KhachHang> TraCuu(string tuKhoa, int? maTuyen,
                                      int? maDoiTuong, bool? dangSuDung)
        {
            return Ket.LayDanhSach<KhachHang>("cn_KhachHang_TraCuu",
                Ket.TSChuoi("@TuKhoa", tuKhoa),
                Ket.TS("@MaTuyen", maTuyen),
                Ket.TS("@MaDoiTuong", maDoiTuong),
                Ket.TS("@DangSuDung", dangSuDung));
        }

        public KhachHang MotKhach(int maKH)
        {
            return Ket.LayMot<KhachHang>("cn_KhachHang_MotKhach",
                Ket.TS("@MaKH", maKH));
        }

        public int Them(KhachHang k)
        {
            return Ket.ChayLayMa("cn_KhachHang_Them", "@MaKH",
                Ket.TSChuoi("@MaDanhBo", k.MaDanhBo),
                Ket.TSChuoi("@HoTen", k.HoTen),
                Ket.TSChuoi("@SoGiayTo", k.SoGiayTo),
                Ket.TSChuoi("@DiaChi", k.DiaChi),
                Ket.TSChuoi("@DienThoai", k.DienThoai),
                Ket.TS("@MaTuyen", k.MaTuyen),
                Ket.TS("@MaDoiTuong", k.MaDoiTuong),
                Ket.TS("@SoNhanKhau", k.SoNhanKhau),
                Ket.TS("@ChiSoBanDau", k.ChiSoBanDau),
                Ket.TS("@NgayDangKy", k.NgayDangKy));
        }

        public void Sua(KhachHang k)
        {
            Ket.Chay("cn_KhachHang_Sua",
                Ket.TS("@MaKH", k.MaKH),
                Ket.TSChuoi("@MaDanhBo", k.MaDanhBo),
                Ket.TSChuoi("@HoTen", k.HoTen),
                Ket.TSChuoi("@SoGiayTo", k.SoGiayTo),
                Ket.TSChuoi("@DiaChi", k.DiaChi),
                Ket.TSChuoi("@DienThoai", k.DienThoai),
                Ket.TS("@MaTuyen", k.MaTuyen),
                Ket.TS("@MaDoiTuong", k.MaDoiTuong),
                Ket.TS("@SoNhanKhau", k.SoNhanKhau),
                Ket.TS("@ChiSoBanDau", k.ChiSoBanDau),
                Ket.TS("@NgayDangKy", k.NgayDangKy),
                Ket.TS("@DangSuDung", k.DangSuDung));
        }

        public void Xoa(int maKH)
        {
            Ket.Chay("cn_KhachHang_Xoa", Ket.TS("@MaKH", maKH));
        }
    }
}
