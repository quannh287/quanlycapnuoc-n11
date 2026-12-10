using System.Data;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>
    /// Bảng thống kê trả về hình dạng khác nhau tùy từng bảng nên để nguyên
    /// DataTable, không ép vào lớp cố định.
    /// </summary>
    public class KetQuaThongKe
    {
        public DataTable Bang { get; set; }
        public string GiaiThich { get; set; }
    }
}
