namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>
    /// Một khách trong danh sách cần ghi chỉ số của kỳ: chưa có bản ghi nào
    /// trong kỳ này, kèm sẵn chỉ số cũ lấy từ kỳ trước.
    /// </summary>
    public class KhachCanGhi
    {
        [Cot("MaKH")]        public int MaKH { get; set; }
        [Cot("MaDanhBo")]    public string MaDanhBo { get; set; }
        [Cot("HoTen")]       public string HoTen { get; set; }
        [Cot("DiaChi")]      public string DiaChi { get; set; }
        [Cot("SoNhanKhau")]  public int SoNhanKhau { get; set; }
        [Cot("MaTuyen")]     public int MaTuyen { get; set; }
        [Cot("TenTuyen")]    public string TenTuyen { get; set; }
        [Cot("MaDoiTuong")]  public int MaDoiTuong { get; set; }
        [Cot("TenDoiTuong")] public string TenDoiTuong { get; set; }
        [Cot("ChiSoCu")]     public int ChiSoCu { get; set; }
        [Cot("TieuThuTB")]   public decimal TieuThuTB { get; set; }

        public string TieuThuTBChu { get { return TieuThuTB.ToString("0.#"); } }

        public override string ToString()
        {
            return MaDanhBo + "  -  " + HoTen;
        }
    }
}
