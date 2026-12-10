using System;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>Một hộ hoặc đơn vị dùng nước, nhận diện bằng mã danh bộ.</summary>
    public class KhachHang
    {
        [Cot("MaKH")]        public int MaKH { get; set; }
        [Cot("MaDanhBo")]    public string MaDanhBo { get; set; }
        [Cot("HoTen")]       public string HoTen { get; set; }
        [Cot("SoGiayTo")]    public string SoGiayTo { get; set; }
        [Cot("DiaChi")]      public string DiaChi { get; set; }
        [Cot("DienThoai")]   public string DienThoai { get; set; }
        [Cot("MaTuyen")]     public int MaTuyen { get; set; }
        [Cot("TenTuyen")]    public string TenTuyen { get; set; }
        [Cot("MaDoiTuong")]  public int MaDoiTuong { get; set; }
        [Cot("TenDoiTuong")] public string TenDoiTuong { get; set; }
        [Cot("SoNhanKhau")]  public int SoNhanKhau { get; set; }
        [Cot("ChiSoBanDau")] public int ChiSoBanDau { get; set; }
        [Cot("NgayDangKy")]  public DateTime NgayDangKy { get; set; }
        [Cot("DangSuDung")]  public bool DangSuDung { get; set; }
        [Cot("SoHoaDon")]    public int SoHoaDon { get; set; }
        [Cot("ConNo")]       public decimal ConNo { get; set; }
        [Cot("TieuThuTB")]   public decimal TieuThuTB { get; set; }

        public string NgayDangKyChu { get { return NgayDangKy.ToString("dd/MM/yyyy"); } }
        public string ConNoChu      { get { return ConNo.ToString("#,##0"); } }
        public string TieuThuTBChu  { get { return TieuThuTB.ToString("0.#") + " m³"; } }

        public string TinhTrangChu
        {
            get { return DangSuDung ? "Đang dùng" : "Đã ngừng"; }
        }

        public override string ToString()
        {
            return MaDanhBo + "  -  " + HoTen;
        }
    }
}
