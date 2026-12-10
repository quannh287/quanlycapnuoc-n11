using System;
using System.Text.RegularExpressions;

namespace QuanLyCapNuoc.DieuLe
{
    /// <summary>
    /// Các phép soát dữ liệu dùng chung. Gom vào một chỗ để mọi màn hình báo lỗi
    /// bằng cùng một câu chữ, người dùng đọc quen mắt.
    /// </summary>
    public static class Soat
    {
        public static string BatBuoc(string gt, string ten, string o, int toiThieu = 1)
        {
            string s = (gt ?? "").Trim();
            if (s.Length == 0)
                throw new LoiDieuLe("Chưa nhập " + ten.ToLower() + ".", o);
            if (s.Length < toiThieu)
                throw new LoiDieuLe(ten + " phải dài ít nhất " + toiThieu + " ký tự.", o);
            return s;
        }

        public static string TuyChon(string gt)
        {
            string s = (gt ?? "").Trim();
            return s.Length == 0 ? null : s;
        }

        public static void SoDuong(int gt, string ten, string o)
        {
            if (gt <= 0)
                throw new LoiDieuLe(ten + " phải lớn hơn 0.", o);
        }

        public static void KhongAm(int gt, string ten, string o)
        {
            if (gt < 0)
                throw new LoiDieuLe(ten + " không được là số âm.", o);
        }

        public static void TrongKhoang(int gt, int tu, int den, string ten, string o)
        {
            if (gt < tu || gt > den)
                throw new LoiDieuLe(ten + " phải nằm trong khoảng " + tu
                                    + " đến " + den + ".", o);
        }

        public static void TienDuong(decimal gt, string ten, string o)
        {
            if (gt <= 0)
                throw new LoiDieuLe(ten + " phải lớn hơn 0.", o);
        }

        public static void KhongOTuongLai(DateTime ngay, string ten, string o)
        {
            if (ngay.Date > DateTime.Today)
                throw new LoiDieuLe(ten + " không được ở tương lai.", o);
        }

        /// <summary>Điện thoại để trống được, nhưng đã nhập thì phải đúng dạng.</summary>
        public static string DienThoai(string gt, string o)
        {
            string s = TuyChon(gt);
            if (s == null) return null;
            if (!Regex.IsMatch(s, @"^[0-9+ .()-]{8,15}$"))
                throw new LoiDieuLe("Số điện thoại chỉ gồm chữ số và dài 8 đến 15 ký tự.", o);
            return s;
        }

        public static void MatKhau(string gt, string o)
        {
            if ((gt ?? "").Length < 6)
                throw new LoiDieuLe("Mật khẩu phải dài ít nhất 6 ký tự.", o);
        }
    }
}
