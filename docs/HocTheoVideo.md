# Học nhanh project theo buổi hướng dẫn IT09

Nguồn: buổi Meet 30/09/2026. Có 2 bản transcript trong `docs/`:
- **`IT09-buoi-huong-dan-transcript-manus.md`: bản chính.** Rõ nghĩa hơn, có timestamp; đã vá `.sln` và 1 ký tự lạ.
- **`IT09-buoi-huong-dan-transcript.txt/.srt`: Whisper.** Chỉ để đối chiếu; nhiễu và lặp nhiều, đã sửa năm thi 2026/2027 và cắt rác ở đuôi.
- **Chưa xác minh:** thang điểm (cả hai bản chỉ nghe ra "331"/"ba ba một", `3-3-3-1` là suy ra) và câu có từ tục ở 01:34:08; nghe lại video đoạn 28:51 và 01:34 trước khi dùng.

Mục tiêu: tự code lại **một lát cắt dọc "Khách hàng"** thay vì viết lại cả project (56 SP, 12 cửa sổ), rồi đọc phần còn lại bằng cách so với lát cắt đó. Ước tính ~2 ngày.

## Quy tắc

- **Làm trên VM Windows.** Project là .NET Framework 4.7.2 + SQL Express + Crystal Reports 13 (chỉ x86); Mac chỉ để đọc.
- **Project học riêng** (`HocWinForms`), ngoài repo thật hoặc nhánh riêng.
- **Tự gõ, không copy.** Đọc một tầng, đóng file, gõ lại theo trí nhớ, rồi so.
- **Đặt tên control theo quy tắc:** `txt…`, `btn…`, `dgv…`; tên trùng sẽ báo lỗi.

## Đối chiếu RN / Dart

| WinForms | Tương đương |
|---|---|
| Form | Screen |
| Control (Button, TextBox) | Component |
| `*.Designer.cs` | JSX sinh tự động, không sửa tay |
| Handler `Click` | `onPress` |
| `App.config` | `.env` |
| `Ket` / `Kho*` / `DieuLe*` | client / repository / service |

## Checklist

### 0. Môi trường (~1 giờ)
- [x] Visual Studio **2022** (bản 2026 chạy code nhưng không build được Crystal Report)
- [x] SQL Server Express + SSMS; chạy `Code/QuanLyCapNuoc.sql` tạo DB
- [x] Crystal Reports SDK `13.0.34`; cài thủ công nếu script `.ps1` lỗi (lỗi 1606)
- [x] Build **x86** (`PlatformTarget=x86`, bỏ Prefer32Bit), tránh cảnh báo lệch MSIL/AMD64
- [x] Mở `.sln`, sửa `connectionString` trong `App.config`, đăng nhập thử
- [x] VM Windows ARM64: lỗi `Microsoft.Data.SqlClient 5.0.0.0` ở Add Connection thì cài thêm **Data sources for SQL Server support** + **SQL Server Data Tools** (tab Individual components); workload Data bị ẩn. Kiểm DB bằng `sqlcmd -C`

### 1. Làm quen WinForms (2–3 giờ)
- [ ] Tạo Form mới (Add > Windows Form), kéo `TextBox`, `Button`, `DataGridView` từ Toolbox
- [ ] Nhấp đúp nút để sinh handler `Click`
- [ ] Gắn `DataGridView` vào một bảng qua Data Source (không code)
- [ ] Mở form thứ hai từ menu: `new FormX().Show()`
- [ ] Form không hiện ở Design: Build lại, đóng và mở lại

### 2. Dựng 4 tầng "Khách hàng" (nửa ngày)
Đọc rồi gõ lại, từ dưới lên:
- [ ] `TruyCap/Ket.cs` — bọc ADO.NET, chỉ gọi stored procedure
- [ ] `ThucThe/KhachHang.cs` — model
- [ ] `TruyCap/KhoKhachHang.cs` — repository
- [ ] `DieuLe/DieuLeKhachHang.cs` — kiểm tra dữ liệu, nghiệp vụ
- [ ] `GiaoDien/CuaSoKhachHang.cs`, `HopThoaiKhachHang.cs` — lưới và hộp thoại
- [ ] Mỗi tầng chỉ gọi tầng ngay dưới nó

### 3. CRUD và validate (nửa ngày)
- [ ] Viết SP `Them`, `Sua`, `Xoa`, `TimKiem` trong SSMS
- [ ] Gắn vào form; lỗi hiển thị qua `HienThiLoi`
- [ ] Trả lời được: tìm kiếm ở đâu, thêm ở đâu, kết nối DB ở đâu

### 4. Crystal Report (2–3 giờ)
- [ ] Add > Reporting, kết nối OLE DB (ADO) tới SQL Server, chọn bảng và cột
- [ ] Kéo field vào báo cáo (View > Document Outline nếu thiếu Data Field)
- [ ] Hiển thị bằng form viewer
- [ ] Xuất ra đẹp hơn khi xem ở Design — bình thường

### 5. Luyện câu hỏi thi (nửa ngày, mỗi bài ≤ 30–40 phút)
- [ ] Thêm hoặc bớt một cột trên lưới
- [ ] Tạo form mới, gắn vào menu, thêm sự kiện click
- [ ] Validate một trường (rỗng, sai định dạng)
- [ ] `ALTER TABLE` thêm cột (kiểm tra tồn tại qua `INFORMATION_SCHEMA.COLUMNS` trước)
- [ ] Tạo view nối 2–3 bảng và dùng làm nguồn cho lưới

### 6. Đọc phần còn lại (1 ngày)
- [ ] Đọc `docs/BaoVe-HuongDan-DocCode.md`
- [ ] So Hóa đơn, Ghi chỉ số, Tuổi nợ với lát cắt vừa dựng; chỉ đọc chỗ khác mẫu
- [ ] Đọc riêng: trigger, mã danh bộ tự cấp (`seq_MaDanhBo`), chốt kỳ (`cn_KyGhi_Chot`)

## Lưu ý từ buổi hướng dẫn

- **Điều kiện thi:** bài phải chạy được; thao tác hơn tốc độ gõ.
- **Cấu trúc điểm 3-3-3-1:** giao diện, kết nối CSDL, Crystal Report, làm việc nhóm.
- **Thi nhóm 6 người,** ~25–30 phút mỗi nhóm.
- **Chạy thử trước 1–2 ngày;** không test dữ liệu quá lớn.
