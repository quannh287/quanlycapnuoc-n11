# Quản lý thu phí cấp nước sạch

Bài tập lớn môn **Lập trình Hướng sự kiện** (Đề 01, nhóm 11, IT09) — Đại học Mở Hà Nội. Ứng dụng WinForms ghi chỉ số đồng hồ nước hằng tháng, tính tiền theo biểu giá bậc thang, lập và thu hóa đơn, tra cứu, thống kê và in báo cáo.

## Công nghệ

- **Ứng dụng**: C# WinForms, .NET Framework 4.7.2
- **CSDL**: SQL Server (Express), toàn bộ thêm/sửa/xóa qua Stored Procedure
- **Báo cáo**: SAP Crystal Reports runtime 13.0 (bảng kê hóa đơn, hóa đơn tiền nước)

## Chạy nhanh

- **Tạo CSDL**: mở `Code/QuanLyCapNuoc.sql` bằng SSMS, bấm F5. Tệp tự tạo lại `QuanLyCapNuoc_N11` kèm dữ liệu mẫu.
- **Chạy ứng dụng**: mở `Code/QuanLyCapNuoc/QuanLyCapNuoc.sln` bằng Visual Studio 2022, bấm F5.
- **Máy chủ SQL khác tên**: sửa `Server=` trong `App.config`, không cần sửa mã nguồn.
- **Windows ARM64**: build với Platform **x86**, vì Crystal Reports runtime là bản 32-bit.
- **Hướng dẫn đầy đủ**: xem [`Code/HUONG_DAN.md`](Code/HUONG_DAN.md).

## Tài khoản mẫu

- `quan` / `quan123` — Quản trị
- Các tài khoản còn lại: xem `Code/HUONG_DAN.md`

## Phân quyền

- **Nhân viên ghi số**: ghi chỉ số nước
- **Kế toán**: thêm quyền lập hóa đơn, thu tiền, hủy hóa đơn, mở và chốt kỳ
- **Quản trị**: thêm quyền sửa nhân viên, biểu giá, mở lại hoặc xóa kỳ

## Phím tắt chính

- `F2` ghi chỉ số, `F3` lập hóa đơn cả kỳ, `F4` thu tiền, `F7` chốt kỳ
- `Ctrl+P` báo cáo Crystal Reports, `Ctrl+R` tra cứu theo khoảng ngày, `Ctrl+B` bảng thống kê

## Cấu trúc mã nguồn

Kiến trúc bốn tầng, tầng trên chỉ gọi tầng ngay dưới. Thư mục nằm trong `Code/QuanLyCapNuoc/QuanLyCapNuoc/`.

| Tầng | Thư mục | Vai trò |
|---|---|---|
| Giao diện | `GiaoDien/` | Cửa sổ, hộp thoại; `HienThiLoi` hiện lỗi dùng chung |
| Điều lệ | `DieuLe/` | Luật nghiệp vụ, kiểm tra dữ liệu, phân quyền |
| Truy cập dữ liệu | `TruyCap/` | Gọi Stored Procedure, ánh xạ kết quả thành đối tượng |
| Thực thể | `ThucThe/` | Lớp dữ liệu |

Các thư mục khác: `BaoCao/` (tệp `.rpt`), `Code/AnhChup/` (sơ đồ CSDL, chức năng, use-case), `Code/QuanLyCapNuoc.dbml` (lược đồ cho dbdiagram.io).

## Mã danh bộ

- **Tự cấp một lần:** hệ thống sinh `DB` + số thứ tự từ `seq_MaDanhBo` khi thêm khách; form không cho nhập hay sửa.
- **Bất biến ở DB:** trigger `trg_KhachHang_KhoaDanhBo` chặn mọi UPDATE đổi mã. DB đã cài sẵn chạy `Code/migrations/001_madanhbo_tu_cap.sql`.

## Hạn chế đã biết

- Mật khẩu lưu dạng chuỗi thường trong CSDL, chưa băm
- Chưa có nhật ký thao tác
- Chưa có kiểm thử tự động

## Nhóm thực hiện

Giảng viên hướng dẫn: ThS. Bùi Văn Công. Sinh viên lớp CNT223: Chu Hồng Quân, Nguyễn Hồng Quân, Nguyễn Văn Quân, Nguyễn Tân Quý, Trần Xuân Quý.
