using System;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>Một nhân viên của công ty cấp nước.</summary>
    public class NhanVien
    {
        public const string GHI_SO   = "Nhân viên ghi số";
        public const string KE_TOAN  = "Kế toán";
        public const string QUAN_TRI = "Quản trị";

        [Cot("MaNV")]        public int MaNV { get; set; }
        [Cot("MaSoNV")]      public string MaSoNV { get; set; }
        [Cot("HoTen")]       public string HoTen { get; set; }
        [Cot("TenDangNhap")] public string TenDangNhap { get; set; }
        [Cot("VaiTro")]      public string VaiTro { get; set; }
        [Cot("DienThoai")]   public string DienThoai { get; set; }
        [Cot("NgayVaoLam")]  public DateTime NgayVaoLam { get; set; }
        [Cot("DangLamViec")] public bool DangLamViec { get; set; }
        [Cot("SoTuyen")]     public int SoTuyen { get; set; }

        public string NgayVaoLamChu { get { return NgayVaoLam.ToString("dd/MM/yyyy"); } }

        public string TinhTrangChu
        {
            get { return DangLamViec ? "Đang làm việc" : "Đã nghỉ"; }
        }

        /// <summary>Quản trị mới được sửa danh mục nhân viên và biểu giá.</summary>
        public bool LaQuanTri { get { return VaiTro == QUAN_TRI; } }

        /// <summary>Kế toán và quản trị mới được lập hóa đơn, thu tiền.</summary>
        public bool DuocLamHoaDon
        {
            get { return VaiTro == KE_TOAN || VaiTro == QUAN_TRI; }
        }

        public override string ToString() { return HoTen; }
    }
}
