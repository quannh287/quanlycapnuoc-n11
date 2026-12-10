namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>
    /// Một dòng trong bảng chia tiền nước theo bậc. Hóa đơn in nguyên các dòng
    /// này ra nên khách hàng nhìn là hiểu vì sao phải trả từng ấy tiền.
    /// </summary>
    public class DongTienNuoc
    {
        [Cot("Bac")]       public int Bac { get; set; }
        [Cot("TuM3")]      public int TuM3 { get; set; }
        [Cot("DenM3")]     public int? DenM3 { get; set; }
        [Cot("SoM3")]      public int SoM3 { get; set; }
        [Cot("DonGia")]    public decimal DonGia { get; set; }
        [Cot("ThanhTien")] public decimal ThanhTien { get; set; }

        public string BacChu { get { return "Bậc " + Bac; } }

        public string KhoangChu
        {
            get
            {
                if (DenM3 == null) return "trên " + TuM3 + " m³";
                return TuM3 + " - " + DenM3 + " m³";
            }
        }

        public string DonGiaChu    { get { return DonGia.ToString("#,##0"); } }
        public string ThanhTienChu { get { return ThanhTien.ToString("#,##0"); } }
    }
}
