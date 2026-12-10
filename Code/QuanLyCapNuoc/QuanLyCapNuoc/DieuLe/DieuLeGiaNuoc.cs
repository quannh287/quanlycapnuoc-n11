using System;
using System.Collections.Generic;
using QuanLyCapNuoc.ThucThe;
using QuanLyCapNuoc.TruyCap;

namespace QuanLyCapNuoc.DieuLe
{
    /// <summary>Luật của đối tượng sử dụng và biểu giá theo bậc.</summary>
    public class DieuLeGiaNuoc
    {
        private readonly KhoGiaNuoc _kho = new KhoGiaNuoc();

        public List<DoiTuong> TraCuuDoiTuong(bool? conApDung)
        {
            return _kho.TraCuuDoiTuong(conApDung);
        }

        private static void ChiQuanTri()
        {
            if (!PhienLamViec.LaQuanTri)
                throw new LoiDieuLe("Chỉ tài khoản Quản trị mới sửa được biểu giá nước.");
        }

        private static void SoatDoiTuong(DoiTuong d)
        {
            d.TenDoiTuong = Soat.BatBuoc(d.TenDoiTuong, "Tên đối tượng", "txtTenDoiTuong", 3);
            d.MoTa = Soat.TuyChon(d.MoTa);

            if (d.ThueSuat < 0 || d.ThueSuat > 20)
                throw new LoiDieuLe("Thuế suất phải nằm trong khoảng 0 đến 20 phần trăm.",
                                    "numThueSuat");
            if (d.TyLePhiBVMT < 0 || d.TyLePhiBVMT > 50)
                throw new LoiDieuLe("Tỉ lệ phí bảo vệ môi trường phải nằm trong khoảng 0 đến 50 phần trăm.",
                                    "numPhiBVMT");
        }

        public int ThemDoiTuong(DoiTuong d)
        {
            ChiQuanTri();
            SoatDoiTuong(d);
            return _kho.ThemDoiTuong(d);
        }

        public void SuaDoiTuong(DoiTuong d)
        {
            ChiQuanTri();
            SoatDoiTuong(d);
            _kho.SuaDoiTuong(d);
        }

        public void XoaDoiTuong(int ma)
        {
            ChiQuanTri();
            _kho.XoaDoiTuong(ma);
        }

        // -------------------------------------------------------- bieu gia

        public List<BacGia> TraCuuBieuGia(int? maDoiTuong, bool chiHienHanh)
        {
            return _kho.TraCuuBieuGia(maDoiTuong, chiHienHanh);
        }

        private static void SoatBac(BacGia b)
        {
            Soat.TrongKhoang(b.Bac, 1, 10, "Số hiệu bậc", "numBac");
            Soat.KhongAm(b.TuM3, "Mốc dưới", "numTuM3");
            Soat.TienDuong(b.DonGia, "Đơn giá", "numDonGia");

            if (b.DenM3 != null && b.DenM3.Value <= b.TuM3)
                throw new LoiDieuLe("Mốc trên phải lớn hơn mốc dưới.", "numDenM3");
            if (b.DonGia > 1000000)
                throw new LoiDieuLe("Đơn giá vượt quá mức hợp lý.", "numDonGia");

            b.GhiChu = Soat.TuyChon(b.GhiChu);
        }

        public int ThemBac(BacGia b)
        {
            ChiQuanTri();
            SoatBac(b);
            return _kho.ThemBac(b);
        }

        public void SuaBac(BacGia b)
        {
            ChiQuanTri();
            SoatBac(b);
            _kho.SuaBac(b);
        }

        public void XoaBac(int maBieu)
        {
            ChiQuanTri();
            _kho.XoaBac(maBieu);
        }

        /// <summary>Thử tính tiền nước cho một mức tiêu thụ giả định.</summary>
        public List<DongTienNuoc> ThuTinh(int maDoiTuong, DateTime ngay,
                                          int tieuThu, int soNhanKhau)
        {
            if (tieuThu <= 0)
                throw new LoiDieuLe("Mức tiêu thụ để thử tính phải lớn hơn 0.", "numTieuThu");
            if (soNhanKhau <= 0) soNhanKhau = 1;

            List<DongTienNuoc> ds = _kho.ThuTinh(maDoiTuong, ngay, tieuThu, soNhanKhau);
            if (ds.Count == 0)
                throw new LoiDieuLe("Chưa có biểu giá nào hiệu lực tại ngày này cho đối tượng đã chọn.");
            return ds;
        }
    }
}
