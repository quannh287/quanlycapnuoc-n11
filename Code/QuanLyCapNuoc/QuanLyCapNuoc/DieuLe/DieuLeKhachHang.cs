using System.Collections.Generic;
using QuanLyCapNuoc.ThucThe;
using QuanLyCapNuoc.TruyCap;

namespace QuanLyCapNuoc.DieuLe
{
    /// <summary>Luật của hồ sơ khách hàng.</summary>
    public class DieuLeKhachHang
    {
        private readonly KhoKhachHang _kho = new KhoKhachHang();

        public List<KhachHang> TraCuu(string tuKhoa, int? maTuyen,
                                      int? maDoiTuong, bool? dangSuDung)
        {
            return _kho.TraCuu(tuKhoa, maTuyen, maDoiTuong, dangSuDung);
        }

        public KhachHang MotKhach(int maKH)
        {
            return _kho.MotKhach(maKH);
        }

        private static void SoatKhach(KhachHang k)
        {
            k.MaDanhBo = Soat.BatBuoc(k.MaDanhBo, "Mã danh bộ", "txtMaDanhBo", 6);
            k.HoTen = Soat.BatBuoc(k.HoTen, "Họ tên hoặc tên đơn vị", "txtHoTen", 3);
            k.DiaChi = Soat.BatBuoc(k.DiaChi, "Địa chỉ", "txtDiaChi", 5);
            k.SoGiayTo = Soat.TuyChon(k.SoGiayTo);
            k.DienThoai = Soat.DienThoai(k.DienThoai, "txtDienThoai");

            Soat.TrongKhoang(k.SoNhanKhau, 1, 50, "Số nhân khẩu", "numSoNhanKhau");
            Soat.KhongAm(k.ChiSoBanDau, "Chỉ số ban đầu của đồng hồ", "numChiSoBanDau");
            Soat.KhongOTuongLai(k.NgayDangKy, "Ngày đăng ký", "dtpNgayDangKy");

            if (k.MaTuyen <= 0)
                throw new LoiDieuLe("Chưa chọn tuyến đọc số.", "cboTuyen");
            if (k.MaDoiTuong <= 0)
                throw new LoiDieuLe("Chưa chọn đối tượng sử dụng.", "cboDoiTuong");
        }

        public int Them(KhachHang k)
        {
            SoatKhach(k);
            return _kho.Them(k);
        }

        public void Sua(KhachHang k)
        {
            SoatKhach(k);

            /* Đổi chỉ số ban đầu khi đồng hồ đã có kỳ ghi thì cả chuỗi phía sau
               lệch theo, mà chuỗi đó đã lên hóa đơn rồi. */
            if (k.SoHoaDon > 0)
            {
                KhachHang cu = _kho.MotKhach(k.MaKH);
                if (cu != null && cu.ChiSoBanDau != k.ChiSoBanDau)
                    throw new LoiDieuLe(
                        "Khách hàng này đã có chỉ số và hóa đơn nên không đổi được "
                        + "chỉ số ban đầu của đồng hồ.", "numChiSoBanDau");
            }

            _kho.Sua(k);
        }

        public void Xoa(int maKH)
        {
            _kho.Xoa(maKH);
        }
    }
}
