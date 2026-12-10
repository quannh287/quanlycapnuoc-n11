using System;

namespace QuanLyCapNuoc.DieuLe
{
    /// <summary>
    /// Lỗi do dữ liệu người dùng nhập hoặc do luật nghiệp vụ chặn.
    ///
    /// Tách riêng khỏi lỗi kỹ thuật vì hai loại này hiện cho người dùng khác
    /// nhau: lỗi điều lệ thì hiện nguyên câu, còn lỗi kỹ thuật thì kèm lời nhắc
    /// gọi người quản trị.
    /// </summary>
    public class LoiDieuLe : Exception
    {
        /// <summary>Tên ô nhập đang sai, để màn hình đưa con trỏ về đúng chỗ.</summary>
        public string TenO { get; private set; }

        public LoiDieuLe(string thongBao, string tenO = null) : base(thongBao)
        {
            TenO = tenO;
        }
    }
}
