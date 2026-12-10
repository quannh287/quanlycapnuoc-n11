using System;
using System.Collections.Generic;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.TruyCap
{
    /// <summary>Đối tượng sử dụng và biểu giá theo bậc.</summary>
    public class KhoGiaNuoc
    {
        public List<DoiTuong> TraCuuDoiTuong(bool? conApDung)
        {
            return Ket.LayDanhSach<DoiTuong>("cn_DoiTuong_TraCuu",
                Ket.TS("@ConApDung", conApDung));
        }

        public int ThemDoiTuong(DoiTuong d)
        {
            return Ket.ChayLayMa("cn_DoiTuong_Them", "@MaDoiTuong",
                Ket.TSChuoi("@TenDoiTuong", d.TenDoiTuong),
                Ket.TSChuoi("@MoTa", d.MoTa),
                Ket.TS("@TheoNhanKhau", d.TheoNhanKhau),
                Ket.TS("@ThueSuat", d.ThueSuat),
                Ket.TS("@TyLePhiBVMT", d.TyLePhiBVMT));
        }

        public void SuaDoiTuong(DoiTuong d)
        {
            Ket.Chay("cn_DoiTuong_Sua",
                Ket.TS("@MaDoiTuong", d.MaDoiTuong),
                Ket.TSChuoi("@TenDoiTuong", d.TenDoiTuong),
                Ket.TSChuoi("@MoTa", d.MoTa),
                Ket.TS("@TheoNhanKhau", d.TheoNhanKhau),
                Ket.TS("@ThueSuat", d.ThueSuat),
                Ket.TS("@TyLePhiBVMT", d.TyLePhiBVMT),
                Ket.TS("@ConApDung", d.ConApDung));
        }

        public void XoaDoiTuong(int ma)
        {
            Ket.Chay("cn_DoiTuong_Xoa", Ket.TS("@MaDoiTuong", ma));
        }

        // -------------------------------------------------------- bieu gia

        public List<BacGia> TraCuuBieuGia(int? maDoiTuong, bool chiHienHanh)
        {
            return Ket.LayDanhSach<BacGia>("cn_BieuGia_TraCuu",
                Ket.TS("@MaDoiTuong", maDoiTuong),
                Ket.TS("@ChiHienHanh", chiHienHanh));
        }

        public int ThemBac(BacGia b)
        {
            return Ket.ChayLayMa("cn_BieuGia_Them", "@MaBieu",
                Ket.TS("@MaDoiTuong", b.MaDoiTuong),
                Ket.TS("@NgayHieuLuc", b.NgayHieuLuc),
                Ket.TS("@Bac", b.Bac),
                Ket.TS("@TuM3", b.TuM3),
                Ket.TS("@DenM3", b.DenM3),
                Ket.TS("@DonGia", b.DonGia),
                Ket.TSChuoi("@GhiChu", b.GhiChu));
        }

        public void SuaBac(BacGia b)
        {
            Ket.Chay("cn_BieuGia_Sua",
                Ket.TS("@MaBieu", b.MaBieu),
                Ket.TS("@MaDoiTuong", b.MaDoiTuong),
                Ket.TS("@NgayHieuLuc", b.NgayHieuLuc),
                Ket.TS("@Bac", b.Bac),
                Ket.TS("@TuM3", b.TuM3),
                Ket.TS("@DenM3", b.DenM3),
                Ket.TS("@DonGia", b.DonGia),
                Ket.TSChuoi("@GhiChu", b.GhiChu));
        }

        public void XoaBac(int maBieu)
        {
            Ket.Chay("cn_BieuGia_Xoa", Ket.TS("@MaBieu", maBieu));
        }

        /// <summary>Thử tính tiền nước cho một mức tiêu thụ giả định.</summary>
        public List<DongTienNuoc> ThuTinh(int maDoiTuong, DateTime ngay,
                                          int tieuThu, int soNhanKhau)
        {
            return Ket.LayDanhSach<DongTienNuoc>("cn_BieuGia_ThuTinh",
                Ket.TS("@MaDoiTuong", maDoiTuong),
                Ket.TS("@Ngay", ngay),
                Ket.TS("@TieuThu", tieuThu),
                Ket.TS("@SoNhanKhau", soNhanKhau));
        }
    }
}
