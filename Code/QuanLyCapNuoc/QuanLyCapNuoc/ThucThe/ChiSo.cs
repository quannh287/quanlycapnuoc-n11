using System;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>Một lần ghi chỉ số đồng hồ của một khách trong một kỳ.</summary>
    public class ChiSo
    {
        [Cot("MaChiSo")]         public int MaChiSo { get; set; }
        [Cot("MaKy")]            public int MaKy { get; set; }
        [Cot("Thang")]           public int Thang { get; set; }
        [Cot("Nam")]             public int Nam { get; set; }
        [Cot("TrangThaiKy")]     public string TrangThaiKy { get; set; }
        [Cot("MaKH")]            public int MaKH { get; set; }
        [Cot("MaDanhBo")]        public string MaDanhBo { get; set; }
        [Cot("TenKhachHang")]    public string TenKhachHang { get; set; }
        [Cot("DiaChi")]          public string DiaChi { get; set; }
        [Cot("MaTuyen")]         public int MaTuyen { get; set; }
        [Cot("TenTuyen")]        public string TenTuyen { get; set; }
        [Cot("SoNhanKhau")]      public int SoNhanKhau { get; set; }
        [Cot("MaDoiTuong")]      public int MaDoiTuong { get; set; }
        [Cot("TenDoiTuong")]     public string TenDoiTuong { get; set; }
        [Cot("MaNV")]            public int MaNV { get; set; }
        [Cot("TenNhanVien")]     public string TenNhanVien { get; set; }
        [Cot("NgayGhi")]         public DateTime NgayGhi { get; set; }
        [Cot("ChiSoCu")]         public int ChiSoCu { get; set; }
        [Cot("ChiSoMoi")]        public int ChiSoMoi { get; set; }
        [Cot("TieuThu")]         public int TieuThu { get; set; }
        [Cot("GhiChu")]          public string GhiChu { get; set; }
        [Cot("MaHD")]            public int? MaHD { get; set; }
        [Cot("SoHoaDon")]        public string SoHoaDon { get; set; }
        [Cot("TrangThaiHoaDon")] public string TrangThaiHoaDon { get; set; }

        public string NgayGhiChu { get { return NgayGhi.ToString("dd/MM/yyyy"); } }
        public string TieuThuChu { get { return TieuThu.ToString("#,##0") + " m³"; } }
        public string TenKy
        {
            get { return "Tháng " + Thang.ToString("00") + "/" + Nam; }
        }

        public bool DaCoHoaDon { get { return MaHD != null; } }
    }
}
