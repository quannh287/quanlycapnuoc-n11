# Quản lý thu phí cấp nước sạch — Đề 01 — Nhóm 11 (IT09.064.N11)

Chương trình quản lý hồ sơ khách hàng dùng nước, ghi chỉ số đồng hồ hằng
tháng, tính tiền theo biểu giá bậc thang, lập và thu hóa đơn, tra cứu, thống
kê và in báo cáo trên Crystal Reports.

---

## 1. Cài đặt

### 1.1. Tạo cơ sở dữ liệu

1. Mở **SQL Server Management Studio**, kết nối tới máy chủ (mặc định
   `.\SQLEXPRESS`).
2. Mở tệp `Code/QuanLyCapNuoc.sql`.
3. Bấm **Execute (F5)**.

Tệp này chạy một lượt là xong: nó tự xóa cơ sở dữ liệu cũ nếu có, tạo lại
`QuanLyCapNuoc_N11` với đủ 8 bảng, 7 hàm, 10 khung nhìn, 2 trigger, 55 Stored
Procedure và nạp luôn dữ liệu mẫu.

Các kỳ ghi số trong dữ liệu mẫu **tính ngược từ tháng hiện tại**, nên chạy vào
lúc nào dữ liệu cũng mới: bốn kỳ trước đã chốt và đã lập hóa đơn, kỳ tháng này
đang ghi dở.

### 1.2. Chạy chương trình

1. Mở `Code/QuanLyCapNuoc/QuanLyCapNuoc.sln` bằng **Visual Studio 2022**.
2. Bấm **F5**.

Máy chủ tên khác thì sửa chuỗi kết nối trong `QuanLyCapNuoc/App.config`, không
phải sửa mã nguồn:

```xml
<add name="QuanLyCapNuoc"
     connectionString="Server=.\SQLEXPRESS;Database=QuanLyCapNuoc_N11;Integrated Security=True;TrustServerCertificate=True" />
```

### 1.3. Yêu cầu môi trường

| Thành phần | Yêu cầu |
|---|---|
| Hệ điều hành | Windows 10 trở lên |
| Nền tảng | .NET Framework 4.7.2 |
| Cơ sở dữ liệu | SQL Server 2019 Express trở lên |
| Thư viện báo cáo | SAP Crystal Reports runtime for .NET Framework 13.0 |
| Môi trường biên dịch | Visual Studio 2022 |

---

## 2. Tài khoản đăng nhập của dữ liệu mẫu

| Tên đăng nhập | Mật khẩu | Họ tên | Vai trò |
|---|---|---|---|
| `quan` | `quan123` | Chu Hồng Quân | Quản trị |
| `quannh` | `123456` | Nguyễn Hồng Quân | Nhân viên ghi số |
| `quannv` | `123456` | Nguyễn Văn Quân | Nhân viên ghi số |
| `quynt` | `123456` | Nguyễn Tân Quý | Nhân viên ghi số |
| `quytx` | `123456` | Trần Xuân Quý | Kế toán |

Chỉ tài khoản **Quản trị** mới mở được danh mục nhân viên; các vai trò còn lại
làm được mọi nghiệp vụ trên sổ nước.

---

## 3. Màn hình chính

```
┌─ thực đơn: Hệ thống · Danh mục · Nghiệp vụ · Tra cứu · Trợ giúp ───────┐
│                                                                        │
│  Kỳ: [ 9/2026 ▾ ]  Tuyến: [ Tất cả ▾ ]  Trạng thái: [ Tất cả ▾ ]      │
│  Tìm: [__________]                                                     │
│                                                                        │
│  ┌──────────────────────────────────────────────────────────────────┐ │
│  │ Danh bộ │ Khách hàng │ Địa chỉ │ Chỉ số cũ │ Chỉ số mới │ Tiêu   │ │
│  │         │            │         │           │            │ thụ    │ │
│  └──────────────────────────────────────────────────────────────────┘ │
│                                                                        │
└─ dải trạng thái: người trực · tiến độ ghi số của kỳ ──────────────────┘
```

Chọn kỳ ở trên rồi làm việc trên danh sách bên dưới. Dải trạng thái cho biết
kỳ đang chọn đã ghi được bao nhiêu khách trên tổng số.

---

## 4. Phím tắt

Đề bài yêu cầu hạn chế thao tác chuột. Mọi chức năng đều gọi được bằng bàn
phím; bảng dưới đây cũng hiện ngay trong chương trình khi bấm `F1`.

**Nghiệp vụ hằng tháng:**

| Phím | Việc |
|---|---|
| `F2` | Ghi chỉ số nước |
| `F3` | Lập hóa đơn cả kỳ |
| `F4` | Thu tiền hóa đơn |
| `F5` | Nạp lại danh sách |
| `F6` | Mở kỳ ghi số mới |
| `F7` | Chốt kỳ ghi số |
| `Delete` | Hủy hóa đơn — chỉ ăn khi con trỏ đang ở bảng |

**Mở các cửa sổ khác:**

| Phím | Việc |
|---|---|
| `Ctrl+K` | Khách hàng dùng nước |
| `Ctrl+T` | Tuyến đọc số |
| `Ctrl+D` | Đối tượng sử dụng |
| `Ctrl+G` | Biểu giá theo bậc |
| `Ctrl+U` | Nhân viên — chỉ tài khoản Quản trị |
| `Ctrl+R` | Tra cứu hóa đơn theo khoảng ngày |
| `Ctrl+B` | Bảng thống kê |
| `Ctrl+P` | Báo cáo Crystal Reports |
| `Ctrl+M` | Đổi mật khẩu |
| `Ctrl+F` | Nhảy vào ô tìm kiếm |
| `F1` | Bảng phím tắt |

**Trong các cửa sổ danh mục:**

| Phím | Việc |
|---|---|
| `Insert` | Thêm mới — nhận ở mọi chỗ trong cửa sổ |
| `Enter` | Đang gõ ở ô tìm thì nhảy xuống bảng; đang ở bảng thì sửa dòng |
| `Delete` | Xóa dòng đang chọn |
| `Esc` | Đóng cửa sổ |

**Trong cửa sổ báo cáo:** `F2` bảng kê hóa đơn cả kỳ, `F3` hóa đơn của khách
đang chọn, `Esc` đóng.

`Delete` cố tình chỉ ăn khi con trỏ ở bảng. Gắn nó làm phím tắt thực đơn thì
người dùng đang gõ trong ô tìm mà bấm `Delete` để xóa một chữ sẽ bị nhảy ra
hộp hỏi hủy hóa đơn.

---

## 5. Một tháng làm việc đi theo thứ tự nào

1. **`F6` mở kỳ ghi số mới.** Không mở được khi kỳ trước chưa chốt — mỗi lúc
   chỉ có đúng một kỳ đang ghi.
2. **`F2` ghi chỉ số nước** cho từng khách. Chương trình lấy sẵn chỉ số cũ
   bằng đúng chỉ số mới của kỳ liền trước, ô tóm tắt bên dưới hiện luôn tiền
   nước tạm tính theo từng bậc trước khi bấm lưu.
3. **`F3` lập hóa đơn cả kỳ** khi đã ghi xong. Muốn lập lẻ cho một khách thì
   dùng lệnh trong thực đơn Nghiệp vụ.
4. **`F4` thu tiền** từng hóa đơn. Hóa đơn đã thu thì không thu lại và cũng
   không hủy được nữa.
5. **`F7` chốt kỳ.** Không chốt được khi còn chỉ số chưa lập hóa đơn. Kỳ đã
   chốt thì không ghi thêm, không sửa và không xóa chỉ số được nữa — trigger
   trên bảng canh việc này nên không đường nào lách qua.

---

## 6. Hai điểm riêng của bài này

### 6.1. Giá nước tính theo bậc lũy tiến, có nhân theo nhân khẩu

Mỗi đối tượng sử dụng có một biểu giá riêng chia thành nhiều bậc, mỗi bậc một
đơn giá. Riêng đối tượng **sinh hoạt hộ gia đình** thì hạn mức mỗi bậc còn
được nhân với số nhân khẩu của hộ, đúng như cách ngành nước đang tính: hộ bốn
người dùng 30 m³ vẫn nằm trong bậc một, còn hộ một người thì đã sang bậc hai.

Phép chia bậc nằm trong hàm `dbo.fn_TienNuoc`, trả về **từng dòng một bậc** chứ
không trả về một con số tổng, nhờ vậy hóa đơn in ra minh bạch từng bậc.

Biểu giá lưu theo `NgayHieuLuc`, nên đổi giá không làm sai hóa đơn cũ: tra lại
hóa đơn tháng trước vẫn ra đúng đơn giá của thời điểm đó.

### 6.2. Chuỗi chỉ số của một đồng hồ không được đứt quãng

Chỉ số cũ của kỳ này phải bằng **đúng** chỉ số mới của kỳ liền trước của chính
khách đó, và không được ghi vào một kỳ đã chốt. Hai luật này do trigger
`trg_ChiSo_LienTuc` giữ, đặt ngay trên bảng chứ không phải ở giao diện, nên
một câu lệnh chạy thẳng vào máy chủ cũng bị chặn.

---

## 7. Sơ đồ

Có 3 sơ đồ trong `Code/AnhChup/` (mỗi sơ đồ giữ kèm tệp nguồn `.drawio`, mở
lại bằng https://app.diagrams.net để sửa): `SoDo_ChucNang` (phân cấp chức
năng), `SoDo_CSDL` (quan hệ cơ sở dữ liệu), `SoDo_UseCase` (ca sử dụng).

Sơ đồ CSDL có **2 phiên bản** cùng mô tả một lược đồ, chọn dùng bản nào tùy ý:

| Tệp | Dùng làm gì |
|---|---|
| `Code/AnhChup/SoDo_CSDL.png` (+ `.drawio`) | Vẽ tay theo phong cách BA, có thể chỉnh sửa trực tiếp trong draw.io |
| `Code/AnhChup/SoDo_CSDL_dbdiagram.png` | Ảnh chụp thật từ https://dbdiagram.io, tự động dựng từ `Code/QuanLyCapNuoc.dbml` — dán lại nội dung file này vào dbdiagram.io để xem/chỉnh trực tiếp |

Ba tệp (`.sql`, `.dbml`, `.drawio`) mô tả cùng một lược đồ — sửa CSDL thì phải
sửa cả ba cho khớp.

---

## 8. Báo cáo Crystal Reports

Hai mẫu nằm trong `QuanLyCapNuoc/BaoCao`, mở bằng `Ctrl+P`:

| Tệp | Nội dung |
|---|---|
| `HoaDonNuoc.rpt` | Hóa đơn tiền nước của một khách: phần đầu là thông tin khách và chỉ số, phần thân là từng bậc giá |
| `BangKeHoaDon.rpt` | Bảng kê toàn bộ hóa đơn của một kỳ, kèm tuyến đọc và trạng thái thu |

Hai tệp `.rpt` được thiết kế theo lược đồ của hai khung nhìn
`vw_ChiTietHoaDon` và `vw_BaoCaoHoaDon`, nhưng lúc chạy thì chương trình gọi
thủ tục lấy sẵn bảng kết quả rồi truyền vào bằng `SetDataSource`. Nhờ vậy báo
cáo dùng đúng chuỗi kết nối trong `App.config` và không hỏi lại mật khẩu máy
chủ khi mở trên máy khác.

Hai khung nhìn này trả về cột tiền và cột năm dưới dạng **chuỗi đã định dạng
sẵn**. Lý do: Crystal Reports tự đặt định dạng cho mọi cột số, nên để nguyên
kiểu số thì tiền hiện ra `200100.00` còn năm hiện ra `2,026` — đúng là năm bị
chèn dấu phân cách nghìn.

---

## 8. Cấu trúc mã nguồn

```
Code/
├─ QuanLyCapNuoc.sql              lược đồ + dữ liệu mẫu, chạy một lượt
├─ QuanLyCapNuoc.dbml              lược đồ ở dạng DBML (dán vào dbdiagram.io)
├─ AnhChup/                        ba sơ đồ (kèm nguồn .drawio) + 2 bản ERD
└─ QuanLyCapNuoc/
   ├─ QuanLyCapNuoc.sln
   └─ QuanLyCapNuoc/
      ├─ ThucThe/     các lớp dữ liệu thuần, không biết gì về CSDL
      ├─ TruyCap/     gọi Stored Procedure qua ADO.NET
      ├─ DieuLe/      luật nghiệp vụ và kiểm tra dữ liệu
      ├─ GiaoDien/    cửa sổ, hộp thoại, lưới
      └─ BaoCao/      hai tệp .rpt của Crystal Reports
```

Tầng trên chỉ gọi xuống tầng ngay dưới nó. Toàn bộ thao tác thêm, sửa, xóa đều
đi qua Stored Procedure — mã C# không có lấy một câu `INSERT`, `UPDATE` hay
`DELETE` nào viết thẳng.
