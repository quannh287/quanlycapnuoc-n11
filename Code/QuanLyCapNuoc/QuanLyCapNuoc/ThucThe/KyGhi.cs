using System;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>
    /// Một kỳ ghi số, mỗi tháng một kỳ. Kỳ đã chốt thì khóa lại, không ghi thêm
    /// và không sửa chỉ số nữa.
    /// </summary>
    public class KyGhi
    {
        public const string DANG_GHI = "Đang ghi";
        public const string DA_CHOT  = "Đã chốt";

        [Cot("MaKy")]       public int MaKy { get; set; }
        [Cot("Thang")]      public int Thang { get; set; }
        [Cot("Nam")]        public int Nam { get; set; }
        [Cot("NgayBatDau")] public DateTime NgayBatDau { get; set; }
        [Cot("NgayChot")]   public DateTime? NgayChot { get; set; }
        [Cot("TrangThai")]  public string TrangThai { get; set; }
        [Cot("GhiChu")]     public string GhiChu { get; set; }
        [Cot("SoDaGhi")]    public int SoDaGhi { get; set; }
        [Cot("SoHoaDon")]   public int SoHoaDon { get; set; }
        [Cot("SoDaThu")]    public int SoDaThu { get; set; }
        [Cot("TongTien")]   public decimal TongTien { get; set; }
        [Cot("DaThuTien")]  public decimal DaThuTien { get; set; }

        public bool DangMo { get { return TrangThai == DANG_GHI; } }

        public string TenKy
        {
            get { return "Tháng " + Thang.ToString("00") + "/" + Nam; }
        }

        public string NgayChotChu
        {
            get { return NgayChot == null ? "" : NgayChot.Value.ToString("dd/MM/yyyy"); }
        }

        public decimal ConNo { get { return TongTien - DaThuTien; } }

        public override string ToString() { return TenKy; }
    }
}
