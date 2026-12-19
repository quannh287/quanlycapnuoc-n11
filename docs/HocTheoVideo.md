# Học nhanh project theo buổi hướng dẫn IT09

Nguồn: buổi Meet 30/09/2026. Có 2 bản transcript trong `docs/`:
- **`IT09-buoi-huong-dan-transcript-manus.md`: bản chính.** Rõ nghĩa hơn, có timestamp; đã vá `.sln` và 1 ký tự lạ.
- **`IT09-buoi-huong-dan-transcript.txt/.srt`: Whisper.** Chỉ để đối chiếu; nhiễu và lặp nhiều, đã sửa năm thi 2026/2027 và cắt rác ở đuôi.
- **Chưa xác minh:** thang điểm (cả hai bản chỉ nghe ra "331"/"ba ba một", `3-3-3-1` là suy ra) và câu có từ tục ở 01:34:08; nghe lại video đoạn 28:51 và 01:34 trước khi dùng.

Mục tiêu (của Nguyễn Hồng Quân): chạy được app trọn luồng và báo cáo, nắm cú pháp WinForms và Crystal Reports, rồi làm đúng việc được phân công: **đặc tả use-case, biểu đồ hoạt động, biểu đồ tuần tự**. Cú pháp học bằng cách tự gõ lại một lát cắt dọc "Khách hàng" thay vì viết lại cả project (56 SP, 12 cửa sổ).

Nguồn phân công: `IT09 - BẢNG PHÂN CÔNG NHIỆM VỤ - ĐỀ 01.docx` và `Báo cáo.pdf` (bảng phân công trang 2–3). Hai nguồn lệch nhau:
- **Bảng .docx:** Quân làm mục 3 (đặc tả use-case, biểu đồ hoạt động, biểu đồ tuần tự, chung với Nguyễn Văn Quân) và mục 7 (code chức năng **Quản lý nhân viên**).
- **Báo cáo.pdf:** Quân làm đặc tả use-case ghi chỉ số, lập hóa đơn, thu tiền (chung với Nguyễn Văn Quân) và mục 7 (dữ liệu mẫu, kiểm thử toàn bộ chương trình, chung với Quý). Cần hỏi nhóm bản nào là bản cuối.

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

### 1. Chạy app trọn luồng và báo cáo (1–2 giờ)
Dùng bản gốc trên VM, tài khoản mẫu `quannh` / `123456` (xem Báo cáo mục 3.1).
- [ ] Đăng nhập, xem màn hình chính (thẻ tiến độ, dải trạng thái)
- [ ] Luồng tháng: mở kỳ ghi số, ghi chỉ số (F2), lập hóa đơn cả kỳ (F3), thu tiền, hủy hóa đơn, chốt kỳ
- [ ] Danh mục: tuyến, đối tượng, biểu giá, khách hàng; thử thêm/sửa/xóa một khách
- [ ] Đăng nhập tài khoản Quản trị, mở danh mục nhân viên (Ctrl+U), thử đổi mật khẩu
- [ ] Tra cứu hóa đơn theo khoảng ngày và 7 bảng thống kê
- [ ] Chạy báo cáo Crystal (Ctrl+P): bảng kê hóa đơn cả kỳ (F2) và hóa đơn một khách (F3)
- [ ] Ghi lại các lỗi gặp phải để làm phần kiểm thử

### 2. Cú pháp WinForms (2–3 giờ, trong `LearnWinform`)
- [ ] Tạo Form mới (Add > Windows Form), kéo `TextBox`, `Button`, `DataGridView` từ Toolbox
- [ ] Nhấp đúp nút để sinh handler `Click`
- [ ] Gắn `DataGridView` vào một bảng qua Data Source (không code)
- [ ] Mở form thứ hai từ menu: `new FormX().Show()`; hộp thoại dùng `ShowDialog()`
- [ ] Form không hiện ở Design: Build lại, đóng và mở lại
- [ ] Gõ lại lát cắt Khách hàng, từ dưới lên, mỗi tầng chỉ gọi tầng ngay dưới:
  - [ ] `TruyCap/Ket.cs`: bọc ADO.NET, chỉ gọi stored procedure (bỏ `BoAnhXa` ở lần đầu, dùng `LayBang`)
  - [ ] `ThucThe/KhachHang.cs`: model
  - [ ] `TruyCap/KhoKhachHang.cs`: gọi 5 SP `cn_KhachHang_*`
  - [ ] `DieuLe/DieuLeKhachHang.cs`: kiểm tra dữ liệu và luật nghiệp vụ
  - [ ] `GiaoDien/CuaSoKhachHang.cs`, `HopThoaiKhachHang.cs`: lưới và hộp thoại
- [ ] Trả lời được: tìm kiếm ở đâu, thêm ở đâu, kết nối DB ở đâu, lỗi hiện qua đâu

### 3. Crystal Reports (2–3 giờ)
- [ ] Add > Reporting, kết nối OLE DB (ADO) tới SQL Server, chọn bảng và cột
- [ ] Kéo field vào báo cáo (View > Document Outline nếu thiếu Data Field)
- [ ] Hiển thị bằng form viewer
- [ ] Đọc cách bản gốc nạp dữ liệu: gọi SP lấy bảng rồi `SetDataSource` (Báo cáo mục 3.7)
- [ ] Hiểu vì sao view trả tiền và năm dạng chuỗi (tránh `200100.00` và `2,026`)
- [ ] Xuất ra đẹp hơn khi xem ở Design: bình thường

### 4. Việc được phân công (chính)
Làm cho từng chức năng, theo thứ tự: Ghi chỉ số, Lập hóa đơn cả kỳ, Thu tiền, rồi Quản lý nhân viên. Mẫu đặc tả có sẵn ở Báo cáo bảng 2.2 và 2.3.

**4a. Đặc tả use-case** (Tên, Tác nhân, Mục đích, Điều kiện trước, Luồng chính, Luồng phụ, Điều kiện sau, Ngoại lệ)
- [ ] Ghi chỉ số nước (đã có bảng 2.2, đọc và đối chiếu code)
- [ ] Lập hóa đơn cả kỳ (đã có bảng 2.3, đọc và đối chiếu code)
- [ ] Thu tiền (chưa có; kiểm tra trạng thái hóa đơn trước khi ghi nhận)
- [ ] Quản lý nhân viên (chỉ Quản trị; đã ghi số hoặc thu tiền thì không xóa, chỉ đánh dấu nghỉ việc)
- [ ] Hỏi nhóm: có cần thêm use-case nào khác không

**4b. Biểu đồ hoạt động** (mỗi chức năng một sơ đồ: bắt đầu, nhánh quyết định, kết thúc)
- [ ] Ghi chỉ số: nhập chỉ số mới nhỏ hơn cũ thì báo lỗi; đã có chỉ số thì chuyển sang sửa
- [ ] Lập hóa đơn cả kỳ: không còn chỉ số chưa lập thì dừng; thiếu bậc giá thì dừng cả lượt
- [ ] Thu tiền
- [ ] Quản lý nhân viên

**4c. Biểu đồ tuần tự** (trace thật trong code: Form, DieuLe, Kho, Ket, SP, trigger)
- [ ] Ghi chỉ số: `cn_ChiSo_Ghi`, trigger `trg_ChiSo_LienTuc`
- [ ] Lập hóa đơn: `cn_HoaDon_LapCaKy`, `fn_TienNuoc`
- [ ] Thu tiền
- [ ] Đăng nhập: `cn_NhanVien_DangNhap`
- [ ] Quản lý nhân viên: thêm, sửa, xóa/nghỉ việc
- [ ] Công cụ vẽ: chọn một cái (draw.io, PlantUML, hay công cụ của nhóm) và thống nhất với Nguyễn Văn Quân

**4d. Kiểm thử và dữ liệu mẫu** (nếu theo bảng của Báo cáo.pdf)
- [ ] Chuẩn bị dữ liệu mẫu, chạy hết các luồng ở mục 1 và ghi lỗi

### 5. Đọc phần còn lại (khi còn thời gian)
- [ ] Đọc `docs/BaoVe-HuongDan-DocCode.md`
- [ ] So Hóa đơn, Ghi chỉ số, Tuổi nợ với lát cắt Khách hàng; chỉ đọc chỗ khác mẫu
- [ ] Đọc riêng: trigger, mã danh bộ tự cấp (`seq_MaDanhBo`), chốt kỳ (`cn_KyGhi_Chot`)

### 6. Luyện câu hỏi thi (nửa ngày, mỗi bài ≤ 30–40 phút)
- [ ] Thêm hoặc bớt một cột trên lưới
- [ ] Tạo form mới, gắn vào menu, thêm sự kiện click
- [ ] Validate một trường (rỗng, sai định dạng)
- [ ] `ALTER TABLE` thêm cột (kiểm tra tồn tại qua `INFORMATION_SCHEMA.COLUMNS` trước)
- [ ] Tạo view nối 2–3 bảng và dùng làm nguồn cho lưới

## Lưu ý từ buổi hướng dẫn

- **Điều kiện thi:** bài phải chạy được; thao tác hơn tốc độ gõ.
- **Cấu trúc điểm 3-3-3-1:** giao diện, kết nối CSDL, Crystal Report, làm việc nhóm.
- **Thi nhóm 6 người,** ~25–30 phút mỗi nhóm.
- **Chạy thử trước 1–2 ngày;** không test dữ liệu quá lớn.
