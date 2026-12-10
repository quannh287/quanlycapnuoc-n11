using System;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>Một bậc trong biểu giá của một đối tượng, có hiệu lực từ một ngày.</summary>
    public class BacGia
    {
        [Cot("MaBieu")]      public int MaBieu { get; set; }
        [Cot("MaDoiTuong")]  public int MaDoiTuong { get; set; }
        [Cot("TenDoiTuong")] public string TenDoiTuong { get; set; }
        [Cot("NgayHieuLuc")] public DateTime NgayHieuLuc { get; set; }
        [Cot("Bac")]         public int Bac { get; set; }
        [Cot("TuM3")]        public int TuM3 { get; set; }
        [Cot("DenM3")]       public int? DenM3 { get; set; }
        [Cot("DonGia")]      public decimal DonGia { get; set; }
        [Cot("GhiChu")]      public string GhiChu { get; set; }
        [Cot("DangApDung")]  public bool DangApDung { get; set; }

        public string NgayHieuLucChu { get { return NgayHieuLuc.ToString("dd/MM/yyyy"); } }
        public string DonGiaChu { get { return DonGia.ToString("#,##0") + " đ/m³"; } }

        /// <summary>Khoảng của bậc, ví dụ "0 - 10 m³" hoặc "trên 30 m³".</summary>
        public string KhoangChu
        {
            get
            {
                if (DenM3 == null) return "trên " + TuM3 + " m³";
                return TuM3 + " - " + DenM3 + " m³";
            }
        }

        public string HienTrangChu { get { return DangApDung ? "Đang áp dụng" : ""; } }
    }
}
