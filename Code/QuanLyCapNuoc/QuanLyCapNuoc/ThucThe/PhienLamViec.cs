using System;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>
    /// Người đang trực và kỳ đang làm việc.
    ///
    /// Kỳ làm việc để ở đây vì gần như màn hình nào cũng cần biết đang thao tác
    /// trên kỳ nào; để mỗi màn hình tự giữ một bản thì rất dễ lệch nhau.
    /// </summary>
    public static class PhienLamViec
    {
        public static NhanVien NguoiTruc { get; private set; }
        public static KyGhi KyLamViec { get; private set; }

        public static void DangNhap(NhanVien nv)
        {
            if (nv == null) throw new ArgumentNullException("nv");
            NguoiTruc = nv;
        }

        public static void DatKy(KyGhi ky)
        {
            KyLamViec = ky;
        }

        public static void Thoat()
        {
            NguoiTruc = null;
            KyLamViec = null;
        }

        public static int MaNguoiTruc
        {
            get { return NguoiTruc == null ? 0 : NguoiTruc.MaNV; }
        }

        public static bool LaQuanTri
        {
            get { return NguoiTruc != null && NguoiTruc.LaQuanTri; }
        }

        public static bool DuocLamHoaDon
        {
            get { return NguoiTruc != null && NguoiTruc.DuocLamHoaDon; }
        }
    }
}
