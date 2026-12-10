namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>
    /// Đối tượng sử dụng nước. Mỗi đối tượng có biểu giá riêng, thuế suất riêng
    /// và tỉ lệ phí bảo vệ môi trường riêng.
    /// </summary>
    public class DoiTuong
    {
        [Cot("MaDoiTuong")]   public int MaDoiTuong { get; set; }
        [Cot("TenDoiTuong")]  public string TenDoiTuong { get; set; }
        [Cot("MoTa")]         public string MoTa { get; set; }
        [Cot("TheoNhanKhau")] public bool TheoNhanKhau { get; set; }
        [Cot("ThueSuat")]     public decimal ThueSuat { get; set; }
        [Cot("TyLePhiBVMT")]  public decimal TyLePhiBVMT { get; set; }
        [Cot("ConApDung")]    public bool ConApDung { get; set; }
        [Cot("SoBac")]        public int SoBac { get; set; }
        [Cot("SoKhachHang")]  public int SoKhachHang { get; set; }

        public string TheoNhanKhauChu
        {
            get { return TheoNhanKhau ? "Có" : "Không"; }
        }

        public string ThueSuatChu { get { return ThueSuat.ToString("0.##") + " %"; } }
        public string PhiBVMTChu  { get { return TyLePhiBVMT.ToString("0.##") + " %"; } }

        public string TinhTrangChu
        {
            get { return ConApDung ? "Đang áp dụng" : "Đã ngừng"; }
        }

        public override string ToString() { return TenDoiTuong; }
    }
}
