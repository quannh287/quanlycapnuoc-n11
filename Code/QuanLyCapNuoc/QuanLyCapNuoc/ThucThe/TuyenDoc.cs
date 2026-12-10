namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>Một tuyến đọc số, giao cho một nhân viên phụ trách.</summary>
    public class TuyenDoc
    {
        [Cot("MaTuyen")]     public int MaTuyen { get; set; }
        [Cot("TenTuyen")]    public string TenTuyen { get; set; }
        [Cot("KhuVuc")]      public string KhuVuc { get; set; }
        [Cot("MaNV")]        public int? MaNV { get; set; }
        [Cot("TenNhanVien")] public string TenNhanVien { get; set; }
        [Cot("ConHoatDong")] public bool ConHoatDong { get; set; }
        [Cot("SoKhachHang")] public int SoKhachHang { get; set; }

        public string TinhTrangChu
        {
            get { return ConHoatDong ? "Đang hoạt động" : "Đã ngừng"; }
        }

        public override string ToString() { return TenTuyen; }
    }
}
