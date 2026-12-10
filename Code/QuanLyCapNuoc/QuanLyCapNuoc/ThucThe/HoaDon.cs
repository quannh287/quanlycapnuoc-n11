using System;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>Hóa đơn tiền nước của một kỳ cho một khách.</summary>
    public class HoaDon
    {
        public const string CHUA_THU = "Chưa thu";
        public const string DA_THU   = "Đã thu";
        public const string DA_HUY   = "Đã hủy";

        [Cot("MaHD")]         public int MaHD { get; set; }
        [Cot("SoHoaDon")]     public string SoHoaDon { get; set; }
        [Cot("MaChiSo")]      public int MaChiSo { get; set; }
        [Cot("NgayLap")]      public DateTime NgayLap { get; set; }
        [Cot("TienNuoc")]     public decimal TienNuoc { get; set; }
        [Cot("ThueGTGT")]     public decimal ThueGTGT { get; set; }
        [Cot("PhiBVMT")]      public decimal PhiBVMT { get; set; }
        [Cot("TongTien")]     public decimal TongTien { get; set; }
        [Cot("TrangThai")]    public string TrangThai { get; set; }
        [Cot("NgayThu")]      public DateTime? NgayThu { get; set; }
        [Cot("MaNVThu")]      public int? MaNVThu { get; set; }
        [Cot("TenNVThu")]     public string TenNVThu { get; set; }
        [Cot("GhiChu")]       public string GhiChu { get; set; }
        [Cot("MaKy")]         public int MaKy { get; set; }
        [Cot("Thang")]        public int Thang { get; set; }
        [Cot("Nam")]          public int Nam { get; set; }
        [Cot("MaKH")]         public int MaKH { get; set; }
        [Cot("MaDanhBo")]     public string MaDanhBo { get; set; }
        [Cot("TenKhachHang")] public string TenKhachHang { get; set; }
        [Cot("DiaChi")]       public string DiaChi { get; set; }
        [Cot("SoNhanKhau")]   public int SoNhanKhau { get; set; }
        [Cot("TenDoiTuong")]  public string TenDoiTuong { get; set; }
        [Cot("TenTuyen")]     public string TenTuyen { get; set; }
        [Cot("ChiSoCu")]      public int ChiSoCu { get; set; }
        [Cot("ChiSoMoi")]     public int ChiSoMoi { get; set; }
        [Cot("TieuThu")]      public int TieuThu { get; set; }

        public string NgayLapChu  { get { return NgayLap.ToString("dd/MM/yyyy"); } }
        public string NgayThuChu
        {
            get { return NgayThu == null ? "" : NgayThu.Value.ToString("dd/MM/yyyy"); }
        }
        public string TongTienChu { get { return TongTien.ToString("#,##0"); } }
        public string TenKy
        {
            get { return "Tháng " + Thang.ToString("00") + "/" + Nam; }
        }

        public bool DaThu   { get { return TrangThai == DA_THU; } }
        public bool DaHuy   { get { return TrangThai == DA_HUY; } }
        public bool ConNo   { get { return TrangThai == CHUA_THU; } }
    }
}
