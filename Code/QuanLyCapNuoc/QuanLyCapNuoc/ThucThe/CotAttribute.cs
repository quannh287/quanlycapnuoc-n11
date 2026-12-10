using System;

namespace QuanLyCapNuoc.ThucThe
{
    /// <summary>
    /// Đánh dấu một thuộc tính lấy giá trị từ cột nào của kết quả truy vấn.
    ///
    /// Nhóm chọn cách này thay vì viết tay hàm đọc cho từng lớp: mỗi lớp chỉ
    /// việc ghi tên cột lên thuộc tính, còn phần đọc do lớp BoAnhXa lo. Thêm
    /// một cột mới thì thêm một thuộc tính là xong, không phải sửa chỗ nào khác.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public sealed class CotAttribute : Attribute
    {
        public CotAttribute(string ten)
        {
            Ten = ten;
        }

        /// <summary>Tên cột trong kết quả truy vấn.</summary>
        public string Ten { get; private set; }
    }
}
