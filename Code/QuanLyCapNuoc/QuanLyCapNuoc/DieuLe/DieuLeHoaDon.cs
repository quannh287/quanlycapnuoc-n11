using System;
using System.Collections.Generic;
using System.Data;
using QuanLyCapNuoc.ThucThe;
using QuanLyCapNuoc.TruyCap;

namespace QuanLyCapNuoc.DieuLe
{
    /// <summary>Luật của hóa đơn tiền nước và các bảng thống kê.</summary>
    public class DieuLeHoaDon
    {
        private readonly KhoHoaDon _kho = new KhoHoaDon();

        public List<HoaDon> TraCuu(int? maKy, string trangThai, string tuKhoa)
        {
            return _kho.TraCuu(maKy, trangThai, tuKhoa);
        }

        public List<DongTienNuoc> ChiTietBac(int maHD)
        {
            return _kho.ChiTietBac(maHD);
        }

        public DataTable BangKeBaoCao(int maKy)
        {
            return _kho.BangKeBaoCao(maKy);
        }

        public DataTable HoaDonBaoCao(string soHoaDon)
        {
            string so = Soat.BatBuoc(soHoaDon, "Số hóa đơn", null);
            return _kho.HoaDonBaoCao(so);
        }

        private static void ChiKeToan()
        {
            if (!PhienLamViec.DuocLamHoaDon)
                throw new LoiDieuLe("Chỉ Kế toán hoặc Quản trị mới làm được hóa đơn.");
        }

        public int LapCaKy(KyGhi ky, DateTime ngayLap)
        {
            ChiKeToan();
            if (ky == null)
                throw new LoiDieuLe("Chưa chọn kỳ ghi số.");
            if (ky.SoDaGhi == 0)
                throw new LoiDieuLe("Kỳ " + ky.TenKy
                                    + " chưa ghi chỉ số nào nên chưa lập hóa đơn được.");
            if (ky.SoHoaDon >= ky.SoDaGhi)
                throw new LoiDieuLe("Kỳ " + ky.TenKy + " đã lập đủ hóa đơn rồi.");

            Soat.KhongOTuongLai(ngayLap, "Ngày lập hóa đơn", "dtpNgayLap");
            return _kho.LapCaKy(ky.MaKy, ngayLap);
        }

        public int LapMot(ChiSo c, DateTime ngayLap)
        {
            ChiKeToan();
            if (c == null)
                throw new LoiDieuLe("Chưa chọn bản ghi chỉ số.");
            if (c.DaCoHoaDon)
                throw new LoiDieuLe("Chỉ số này đã có hóa đơn " + c.SoHoaDon + " rồi.");

            Soat.KhongOTuongLai(ngayLap, "Ngày lập hóa đơn", "dtpNgayLap");
            return _kho.LapMot(c.MaChiSo, ngayLap);
        }

        public void ThuTien(HoaDon h, DateTime ngayThu)
        {
            ChiKeToan();
            if (h == null)
                throw new LoiDieuLe("Chưa chọn hóa đơn cần thu tiền.");
            if (h.DaThu)
                throw new LoiDieuLe("Hóa đơn " + h.SoHoaDon + " đã thu tiền rồi.");
            if (h.DaHuy)
                throw new LoiDieuLe("Hóa đơn " + h.SoHoaDon + " đã hủy nên không thu được.");

            Soat.KhongOTuongLai(ngayThu, "Ngày thu tiền", "dtpNgayThu");
            if (ngayThu.Date < h.NgayLap.Date)
                throw new LoiDieuLe("Ngày thu tiền không được trước ngày lập hóa đơn.",
                                    "dtpNgayThu");

            _kho.ThuTien(h.MaHD, ngayThu, PhienLamViec.MaNguoiTruc);
        }

        public void Huy(HoaDon h, string lyDo)
        {
            ChiKeToan();
            if (h == null)
                throw new LoiDieuLe("Chưa chọn hóa đơn cần hủy.");
            if (h.DaThu)
                throw new LoiDieuLe("Hóa đơn " + h.SoHoaDon
                                    + " đã thu tiền nên không hủy được.");

            string s = Soat.BatBuoc(lyDo, "Lý do hủy", "txtLyDo", 5);
            _kho.Huy(h.MaHD, s);
        }

        // -------------------------------------------------------- thong ke

        public DataTable TheoKy()               { return _kho.TheoKy(); }
        public DataTable TheoTuyen(int maKy)    { return _kho.TheoTuyen(maKy); }
        public DataTable CongNo()               { return _kho.CongNo(); }
        public DataTable TuoiNo()               { return _kho.TuoiNo(); }
        public DataTable TheoDoiTuong(int maKy) { return _kho.TheoDoiTuong(maKy); }
        public DataTable NhanVienGhiSo(int maKy){ return _kho.NhanVienGhiSo(maKy); }
        public DataTable BieuGiaHienHanh()      { return _kho.BieuGiaHienHanh(); }

        public DataTable KhachDungNhieu(int maKy, int soDong)
        {
            if (soDong <= 0) soDong = 20;
            return _kho.KhachDungNhieu(maKy, soDong);
        }

        public DataTable TraCuuKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay > denNgay)
                throw new LoiDieuLe("Ngày bắt đầu phải trước ngày kết thúc.", "dtpTuNgay");
            return _kho.TraCuuKhoangNgay(tuNgay, denNgay);
        }
    }
}
