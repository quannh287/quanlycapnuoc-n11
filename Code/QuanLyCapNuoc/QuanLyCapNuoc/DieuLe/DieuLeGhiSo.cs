using System;
using System.Collections.Generic;
using QuanLyCapNuoc.ThucThe;
using QuanLyCapNuoc.TruyCap;

namespace QuanLyCapNuoc.DieuLe
{
    /// <summary>Luật của kỳ ghi số và chỉ số đồng hồ.</summary>
    public class DieuLeGhiSo
    {
        private readonly KhoGhiSo _kho = new KhoGhiSo();

        public List<KyGhi> TraCuuKy(int? nam)
        {
            return _kho.TraCuuKy(nam);
        }

        public KyGhi KyMoiNhat()
        {
            return _kho.KyMoiNhat();
        }

        public int ThemKy(int thang, int nam, DateTime ngayBatDau, string ghiChu)
        {
            if (!PhienLamViec.DuocLamHoaDon)
                throw new LoiDieuLe("Chỉ Kế toán hoặc Quản trị mới mở được kỳ ghi số mới.");

            Soat.TrongKhoang(thang, 1, 12, "Tháng", "numThang");
            Soat.TrongKhoang(nam, 2000, 2100, "Năm", "numNam");

            return _kho.ThemKy(thang, nam, ngayBatDau, Soat.TuyChon(ghiChu));
        }

        public void ChotKy(int maKy, DateTime ngayChot)
        {
            if (!PhienLamViec.DuocLamHoaDon)
                throw new LoiDieuLe("Chỉ Kế toán hoặc Quản trị mới chốt được kỳ ghi số.");
            Soat.KhongOTuongLai(ngayChot, "Ngày chốt", "dtpNgayChot");
            _kho.ChotKy(maKy, ngayChot);
        }

        public void MoLaiKy(int maKy)
        {
            if (!PhienLamViec.LaQuanTri)
                throw new LoiDieuLe("Chỉ tài khoản Quản trị mới mở lại được kỳ đã chốt.");
            _kho.MoLaiKy(maKy);
        }

        public void XoaKy(int maKy)
        {
            if (!PhienLamViec.LaQuanTri)
                throw new LoiDieuLe("Chỉ tài khoản Quản trị mới xóa được kỳ ghi số.");
            _kho.XoaKy(maKy);
        }

        // ---------------------------------------------------------- chi so

        public List<ChiSo> TraCuuChiSo(int? maKy, int? maTuyen, string tuKhoa)
        {
            return _kho.TraCuuChiSo(maKy, maTuyen, tuKhoa);
        }

        public List<KhachCanGhi> DanhSachCanGhi(int maKy, int? maTuyen)
        {
            return _kho.DanhSachCanGhi(maKy, maTuyen);
        }

        private static void KyPhaiDangMo(KyGhi ky)
        {
            if (ky == null)
                throw new LoiDieuLe("Chưa chọn kỳ ghi số.");
            if (!ky.DangMo)
                throw new LoiDieuLe("Kỳ " + ky.TenKy
                                    + " đã chốt nên không ghi hay sửa chỉ số được nữa.");
        }

        public int Ghi(KyGhi ky, KhachCanGhi khach, DateTime ngayGhi,
                       int chiSoMoi, string ghiChu)
        {
            KyPhaiDangMo(ky);
            if (khach == null)
                throw new LoiDieuLe("Chưa chọn khách hàng cần ghi chỉ số.");

            Soat.KhongAm(chiSoMoi, "Chỉ số mới", "numChiSoMoi");
            Soat.KhongOTuongLai(ngayGhi, "Ngày ghi", "dtpNgayGhi");

            if (chiSoMoi < khach.ChiSoCu)
                throw new LoiDieuLe(
                    "Chỉ số mới (" + chiSoMoi + ") không được nhỏ hơn chỉ số cũ ("
                    + khach.ChiSoCu + ") của đồng hồ.", "numChiSoMoi");

            return _kho.Ghi(ky.MaKy, khach.MaKH, PhienLamViec.MaNguoiTruc,
                            ngayGhi, chiSoMoi, Soat.TuyChon(ghiChu));
        }

        public void SuaChiSo(ChiSo c, DateTime ngayGhi, int chiSoMoi, string ghiChu)
        {
            if (c == null)
                throw new LoiDieuLe("Chưa chọn bản ghi chỉ số cần sửa.");
            if (c.TrangThaiKy == KyGhi.DA_CHOT)
                throw new LoiDieuLe("Kỳ " + c.TenKy + " đã chốt nên không sửa chỉ số được nữa.");
            if (c.DaCoHoaDon && c.TrangThaiHoaDon != HoaDon.DA_HUY)
                throw new LoiDieuLe("Chỉ số này đã có hóa đơn " + c.SoHoaDon
                                    + " nên không sửa được. Hãy hủy hóa đơn trước.");

            Soat.KhongAm(chiSoMoi, "Chỉ số mới", "numChiSoMoi");
            Soat.KhongOTuongLai(ngayGhi, "Ngày ghi", "dtpNgayGhi");
            if (chiSoMoi < c.ChiSoCu)
                throw new LoiDieuLe(
                    "Chỉ số mới (" + chiSoMoi + ") không được nhỏ hơn chỉ số cũ ("
                    + c.ChiSoCu + ") của đồng hồ.", "numChiSoMoi");

            _kho.SuaChiSo(c.MaChiSo, ngayGhi, chiSoMoi, Soat.TuyChon(ghiChu));
        }

        public void XoaChiSo(ChiSo c)
        {
            if (c == null)
                throw new LoiDieuLe("Chưa chọn bản ghi chỉ số cần xóa.");
            if (c.TrangThaiKy == KyGhi.DA_CHOT)
                throw new LoiDieuLe("Kỳ " + c.TenKy + " đã chốt nên không xóa chỉ số được nữa.");
            _kho.XoaChiSo(c.MaChiSo);
        }

        public List<DongTienNuoc> XemTruocTien(int maKH, DateTime ngay, int tieuThu)
        {
            if (tieuThu <= 0) return new List<DongTienNuoc>();
            return _kho.XemTruocTien(maKH, ngay, tieuThu);
        }
    }
}
