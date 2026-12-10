using System;
using System.Collections.Generic;
using QuanLyCapNuoc.ThucThe;
using QuanLyCapNuoc.TruyCap;

namespace QuanLyCapNuoc.DieuLe
{
    /// <summary>Luật của nhân viên và tuyến đọc số.</summary>
    public class DieuLeNhanSu
    {
        private readonly KhoNhanSu _kho = new KhoNhanSu();

        public NhanVien DangNhap(string ten, string matKhau)
        {
            Soat.BatBuoc(ten, "Tên đăng nhập", "txtTenDangNhap");
            Soat.BatBuoc(matKhau, "Mật khẩu", "txtMatKhau");

            NhanVien nv = _kho.DangNhap(ten, matKhau);
            if (nv == null)
                throw new LoiDieuLe("Tên đăng nhập hoặc mật khẩu không đúng.",
                                    "txtTenDangNhap");
            PhienLamViec.DangNhap(nv);
            return nv;
        }

        public List<NhanVien> TraCuu(string tuKhoa, bool? conLamViec)
        {
            return _kho.TraCuuNhanVien(tuKhoa, conLamViec);
        }

        private static void ChiQuanTri()
        {
            if (!PhienLamViec.LaQuanTri)
                throw new LoiDieuLe("Chỉ tài khoản Quản trị mới sửa được danh mục nhân viên.");
        }

        private static void SoatNhanVien(NhanVien n)
        {
            n.MaSoNV = Soat.BatBuoc(n.MaSoNV, "Mã số nhân viên", "txtMaSoNV", 3);
            n.HoTen = Soat.BatBuoc(n.HoTen, "Họ và tên", "txtHoTen", 3);
            n.TenDangNhap = Soat.BatBuoc(n.TenDangNhap, "Tên đăng nhập", "txtTenDangNhap", 3);
            n.DienThoai = Soat.DienThoai(n.DienThoai, "txtDienThoai");

            if (n.VaiTro != NhanVien.GHI_SO && n.VaiTro != NhanVien.KE_TOAN
                && n.VaiTro != NhanVien.QUAN_TRI)
                throw new LoiDieuLe("Vai trò không hợp lệ.", "cboVaiTro");

            Soat.KhongOTuongLai(n.NgayVaoLam, "Ngày vào làm", "dtpNgayVaoLam");
        }

        public int Them(NhanVien n, string matKhau)
        {
            ChiQuanTri();
            SoatNhanVien(n);
            Soat.MatKhau(matKhau, "txtMatKhau");
            return _kho.ThemNhanVien(n, matKhau);
        }

        public void Sua(NhanVien n)
        {
            ChiQuanTri();
            SoatNhanVien(n);

            /* Tự khóa chính mình thì lần đăng nhập sau không vào được nữa. */
            if (n.MaNV == PhienLamViec.MaNguoiTruc && !n.DangLamViec)
                throw new LoiDieuLe("Không đánh dấu nghỉ việc cho chính tài khoản đang đăng nhập.");

            _kho.SuaNhanVien(n);
        }

        public void Xoa(int maNV)
        {
            ChiQuanTri();
            if (maNV == PhienLamViec.MaNguoiTruc)
                throw new LoiDieuLe("Không xóa được chính tài khoản đang đăng nhập.");
            _kho.XoaNhanVien(maNV);
        }

        public void DoiMatKhau(string cu, string moi, string nhacLai)
        {
            Soat.BatBuoc(cu, "Mật khẩu hiện tại", "txtMatKhauCu");
            Soat.MatKhau(moi, "txtMatKhauMoi");
            if (moi != nhacLai)
                throw new LoiDieuLe("Hai lần nhập mật khẩu mới không giống nhau.",
                                    "txtNhacLai");
            if (moi == cu)
                throw new LoiDieuLe("Mật khẩu mới phải khác mật khẩu hiện tại.",
                                    "txtMatKhauMoi");

            _kho.DoiMatKhau(PhienLamViec.MaNguoiTruc, cu, moi);
        }

        public void DatLaiMatKhau(int maNV, string moi)
        {
            ChiQuanTri();
            Soat.MatKhau(moi, "txtMatKhauMoi");
            _kho.DatLaiMatKhau(maNV, moi);
        }

        // ------------------------------------------------------- tuyen doc

        public List<TuyenDoc> TraCuuTuyen(bool? conHoatDong)
        {
            return _kho.TraCuuTuyen(conHoatDong);
        }

        private static void SoatTuyen(TuyenDoc t)
        {
            t.TenTuyen = Soat.BatBuoc(t.TenTuyen, "Tên tuyến đọc", "txtTenTuyen", 3);
            t.KhuVuc = Soat.TuyChon(t.KhuVuc);
        }

        public int ThemTuyen(TuyenDoc t)
        {
            ChiQuanTri();
            SoatTuyen(t);
            return _kho.ThemTuyen(t);
        }

        public void SuaTuyen(TuyenDoc t)
        {
            ChiQuanTri();
            SoatTuyen(t);
            _kho.SuaTuyen(t);
        }

        public void XoaTuyen(int maTuyen)
        {
            ChiQuanTri();
            _kho.XoaTuyen(maTuyen);
        }
    }
}
