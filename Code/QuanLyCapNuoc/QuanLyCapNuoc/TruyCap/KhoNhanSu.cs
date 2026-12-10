using System.Collections.Generic;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.TruyCap
{
    /// <summary>Nhân viên và tuyến đọc số.</summary>
    public class KhoNhanSu
    {
        public NhanVien DangNhap(string ten, string matKhau)
        {
            return Ket.LayMot<NhanVien>("cn_NhanVien_DangNhap",
                Ket.TSChuoi("@TenDangNhap", ten),
                Ket.TSChuoi("@MatKhau", matKhau));
        }

        public List<NhanVien> TraCuuNhanVien(string tuKhoa, bool? conLamViec)
        {
            return Ket.LayDanhSach<NhanVien>("cn_NhanVien_TraCuu",
                Ket.TSChuoi("@TuKhoa", tuKhoa),
                Ket.TS("@ConLamViec", conLamViec));
        }

        public int ThemNhanVien(NhanVien n, string matKhau)
        {
            return Ket.ChayLayMa("cn_NhanVien_Them", "@MaNV",
                Ket.TSChuoi("@MaSoNV", n.MaSoNV),
                Ket.TSChuoi("@HoTen", n.HoTen),
                Ket.TSChuoi("@TenDangNhap", n.TenDangNhap),
                Ket.TSChuoi("@MatKhau", matKhau),
                Ket.TSChuoi("@VaiTro", n.VaiTro),
                Ket.TSChuoi("@DienThoai", n.DienThoai),
                Ket.TS("@NgayVaoLam", n.NgayVaoLam));
        }

        public void SuaNhanVien(NhanVien n)
        {
            Ket.Chay("cn_NhanVien_Sua",
                Ket.TS("@MaNV", n.MaNV),
                Ket.TSChuoi("@MaSoNV", n.MaSoNV),
                Ket.TSChuoi("@HoTen", n.HoTen),
                Ket.TSChuoi("@TenDangNhap", n.TenDangNhap),
                Ket.TSChuoi("@VaiTro", n.VaiTro),
                Ket.TSChuoi("@DienThoai", n.DienThoai),
                Ket.TS("@NgayVaoLam", n.NgayVaoLam),
                Ket.TS("@DangLamViec", n.DangLamViec));
        }

        public void XoaNhanVien(int maNV)
        {
            Ket.Chay("cn_NhanVien_Xoa", Ket.TS("@MaNV", maNV));
        }

        public void DoiMatKhau(int maNV, string cu, string moi)
        {
            Ket.Chay("cn_NhanVien_DoiMatKhau",
                Ket.TS("@MaNV", maNV),
                Ket.TSChuoi("@MatKhauCu", cu),
                Ket.TSChuoi("@MatKhauMoi", moi));
        }

        public void DatLaiMatKhau(int maNV, string moi)
        {
            Ket.Chay("cn_NhanVien_DatLaiMatKhau",
                Ket.TS("@MaNV", maNV),
                Ket.TSChuoi("@MatKhauMoi", moi));
        }

        // ------------------------------------------------------- tuyen doc

        public List<TuyenDoc> TraCuuTuyen(bool? conHoatDong)
        {
            return Ket.LayDanhSach<TuyenDoc>("cn_TuyenDoc_TraCuu",
                Ket.TS("@ConHoatDong", conHoatDong));
        }

        public int ThemTuyen(TuyenDoc t)
        {
            return Ket.ChayLayMa("cn_TuyenDoc_Them", "@MaTuyen",
                Ket.TSChuoi("@TenTuyen", t.TenTuyen),
                Ket.TSChuoi("@KhuVuc", t.KhuVuc),
                Ket.TS("@MaNV", t.MaNV));
        }

        public void SuaTuyen(TuyenDoc t)
        {
            Ket.Chay("cn_TuyenDoc_Sua",
                Ket.TS("@MaTuyen", t.MaTuyen),
                Ket.TSChuoi("@TenTuyen", t.TenTuyen),
                Ket.TSChuoi("@KhuVuc", t.KhuVuc),
                Ket.TS("@MaNV", t.MaNV),
                Ket.TS("@ConHoatDong", t.ConHoatDong));
        }

        public void XoaTuyen(int maTuyen)
        {
            Ket.Chay("cn_TuyenDoc_Xoa", Ket.TS("@MaTuyen", maTuyen));
        }
    }
}
