# Hướng dẫn đọc code, debug, sửa và bảo vệ — Quản lý thu phí cấp nước

Dành cho buổi phản biện / demo. Tất cả đường dẫn tính từ `Code/QuanLyCapNuoc/QuanLyCapNuoc/` (C#) và `Code/QuanLyCapNuoc.sql` (CSDL).

---

## 0. Mở File Explorer trong Visual Studio

- **Solution Explorer** (cây thư mục bên phải): `Ctrl+Alt+L`, hoặc menu *View → Solution Explorer*.
- **Mở thư mục project trong Windows Explorer**: chuột phải project `QuanLyCapNuoc` → *Open Folder in File Explorer*.
- **Mở file nhanh theo tên**: `Ctrl+,` (Go to All) rồi gõ tên, ví dụ `DieuLeHoaDon`.
- **Tìm chữ trong toàn bộ code**: `Ctrl+Shift+F` (Find in Files).
- **Nhảy tới định nghĩa**: đặt con trỏ lên tên hàm/lớp rồi nhấn `F12`. **Xem nơi được gọi**: `Shift+F12`.

---

## 1. Bức tranh tổng thể (nói được trong 1 phút)

- **Bài toán**: nhân viên ghi chỉ số đồng hồ nước → hệ thống tính tiền theo bậc thang → lập hóa đơn → thu tiền → chốt kỳ.
- **Công nghệ**: C# WinForms (.NET Framework 4.7.2), SQL Server, Crystal Reports. Không có Entity Framework, không có SQL viết thẳng trong C#.
- **Kiến trúc 4 tầng**, tầng trên chỉ gọi tầng ngay dưới:

| Tầng | Thư mục | Việc của nó | Ví dụ file |
|---|---|---|---|
| Giao diện | `GiaoDien/` | Form, nút, lưới, bắt sự kiện, hiện lỗi | `CuaSoChinh.cs` |
| Điều lệ (nghiệp vụ) | `DieuLe/` | Kiểm tra dữ liệu, phân quyền, luật | `DieuLeHoaDon.cs` |
| Truy cập dữ liệu | `TruyCap/` | Gọi Stored Procedure, đổ kết quả thành đối tượng | `Ket.cs`, `KhoHoaDon.cs` |
| Thực thể | `ThucThe/` | Lớp dữ liệu thuần (`HoaDon`, `ChiSo`…) | `HoaDon.cs` |

- **Luật đặt ở 2 chỗ có chủ đích**: C# (`DieuLe`) để báo lỗi sớm, thân thiện; SQL (trigger/SP) để không ai lách được kể cả khi gõ thẳng lệnh vào SSMS.

---

## 2. Một đường đi xuyên suốt: bấm "Lập hóa đơn (F3)"

Đây là ví dụ tốt nhất để giảng, vì chạm đủ 4 tầng + CSDL.

1. **Giao diện** — `GiaoDien/CuaSoChinh.cs`
   - Nút `btnLapHoaDon` → `BtnLapHoaDon_Click` → `LapHoaDonCaKy()`.
   - Hàm hỏi xác nhận, rồi gọi `_quyTacHoaDon.LapCaKy(k, DateTime.Today)`.
   - Bọc `try/catch`, lỗi đi qua `HienLoi(...)`.
2. **Điều lệ** — `DieuLe/DieuLeHoaDon.cs` → `LapCaKy`
   - `ChiKeToan()`: vai trò phải là Kế toán hoặc Quản trị (đọc từ `PhienLamViec`).
   - Chặn: chưa chọn kỳ; kỳ chưa ghi chỉ số nào; kỳ đã lập đủ hóa đơn.
   - `Soat.KhongOTuongLai(...)`: ngày lập không ở tương lai.
   - Rồi gọi xuống `_kho.LapCaKy(...)`.
3. **Truy cập dữ liệu** — `TruyCap/KhoHoaDon.cs` → `LapCaKy`
   - Chỉ có một dòng gọi `Ket.ChayLayMa("cn_HoaDon_LapCaKy", "@SoLap", ...)`.
4. **Lớp kết nối** — `TruyCap/Ket.cs` → `ChayLayMa`
   - Mở `SqlConnection` từ chuỗi trong `App.config`, tạo `SqlCommand` kiểu `StoredProcedure`, thêm tham số OUTPUT, `ExecuteNonQuery`, trả giá trị OUTPUT.
   - `using` đảm bảo đóng kết nối kể cả khi lỗi.
5. **CSDL** — `QuanLyCapNuoc.sql` (khoảng dòng 1460) → `cn_HoaDon_LapCaKy`
   - Một câu `INSERT … SELECT` lập hóa đơn cho **mọi chỉ số chưa có hóa đơn** của kỳ.
   - Tiền nước = `dbo.fn_TongTienNuoc(...)` (gọi bằng `CROSS APPLY`).
   - GTGT và phí BVMT = `ROUND(tiền × tỉ lệ / 100)`, tỉ lệ lấy từ `tblDoiTuong`.
   - Số hóa đơn = `HD` + 2 số cuối năm + tháng 2 số + 5 số mã chỉ số, ví dụ `HD261200161`.
   - `@SoLap = @@ROWCOUNT` trả về số hóa đơn đã lập → hiện "Đã lập 12 hóa đơn".

**Điểm ăn tiền khi bảo vệ**: lập cả kỳ bằng **một câu set-based**, không lặp từng dòng bằng C#, nên nhanh và nguyên tử (hoặc cả kỳ thành công, hoặc không có gì).

---

## 3. Đọc CSDL

### 3.1 Tám bảng (nhớ theo luồng)
`tblNhanVien` → `tblTuyenDoc` (phụ trách) → `tblKhachHang` ← `tblDoiTuong` ← `tblBieuGia`; `tblKyGhi` + `tblKhachHang` → `tblChiSo` → `tblHoaDon` (1–1 với chỉ số).

### 3.2 Hàm quan trọng nhất: `fn_TienNuoc` (dòng ~292)
- **Input**: đối tượng, ngày, số m³ tiêu thụ, số nhân khẩu. **Output**: mỗi bậc một dòng (số m³ ở bậc đó, đơn giá, thành tiền) — chính là bảng chi tiết in trên hóa đơn.
- **Bước 1**: `fn_NgayBieuGia` chọn đợt giá hiệu lực gần nhất không quá ngày tính → tính lại hóa đơn cũ vẫn ra đúng giá cũ.
- **Bước 2**: hệ số `@he` = số nhân khẩu nếu đối tượng `TheoNhanKhau = 1` (hộ gia đình), ngược lại = 1. Hạn mức mỗi bậc nhân với `@he`.
- **Bước 3**: `CASE` chia m³ vào bậc:
  - tiêu thụ ≤ mốc dưới → 0 m³ ở bậc này;
  - bậc cuối (`DenM3` NULL) → phần còn lại;
  - tiêu thụ ≥ mốc trên → đầy bậc `(Den - Tu) × he`;
  - còn lại → phần lẻ `TieuThu - Tu × he`.
- **Ví dụ khớp với màn hình demo**: hộ 6 nhân khẩu, bậc 1 gốc 0–10 m³ → hạn mức 0–60 m³. Dùng 27 m³ nên cả 27 m³ nằm ở bậc 1 × 6.800 = 183.600. GTGT 5% = 9.180, BVMT 10% = 18.360, tổng 211.140.

### 3.3 Trigger
- `trg_ChiSo_LienTuc` (dòng ~447), chạy sau INSERT/UPDATE trên `tblChiSo`:
  - kỳ đã chốt → `THROW 61010`;
  - `ChiSoCu` ≠ `fn_ChiSoCuoi(khách, kỳ)` → `THROW 61011`.
- `trg_ChiSo_ChanXoa`: chặn xóa chỉ số của kỳ đã chốt.
- **Câu hỏi hay gặp**: "Sao không kiểm trong C# thôi?" → vì ai mở SSMS gõ `UPDATE` cũng lách được; luật toàn vẹn phải đặt tại nơi giữ dữ liệu.

### 3.4 Stored Procedure (55 cái, tên `cn_<Bảng>_<HànhĐộng>`)
Các SP đáng đọc, theo thứ tự nghiệp vụ:

| SP | Dòng ~ | Luật chính |
|---|---|---|
| `cn_NhanVien_DangNhap` | 666 | Sai tài khoản/mật khẩu → lỗi 61101; đã nghỉ việc → 61102 |
| `cn_KyGhi_Them` | 1178 | Không mở kỳ trùng tháng; không mở kỳ mới khi kỳ trước chưa chốt |
| `cn_ChiSo_Ghi` | 1296 | Mỗi khách một chỉ số mỗi kỳ; **tự lấy `ChiSoCu` từ `fn_ChiSoCuoi`**, người dùng không nhập tay |
| `cn_HoaDon_LapMot` / `LapCaKy` | 1419 / 1460 | Xem mục 2 |
| `cn_HoaDon_ThuTien` | 1490 | Chưa thu mới thu được; đã hủy thì không thu |
| `cn_HoaDon_Huy` | 1513 | Đã thu thì không hủy |
| `cn_KyGhi_Chot` | 1204 | Còn chỉ số chưa lập hóa đơn thì không chốt |

- **Mã lỗi 61xxx** là của nhóm; C# nhận ra qua `SqlException.Number` trong khoảng 61000–61999 và hiện nguyên câu tiếng Việt (xem `HienLoi` trong `CuaSoDangNhap.cs`).

---

## 4. Đọc C# theo từng tầng

### 4.1 `ThucThe/` — đọc 1 file là hiểu hết
- `HoaDon.cs`: mỗi thuộc tính có `[Cot("Tên cột")]` để biết lấy từ cột nào của kết quả SQL. Các thuộc tính chỉ-đọc như `NgayLapChu`, `TenKy` là dữ liệu đã định dạng để lưới hiển thị. `DaThu`, `DaHuy` là cờ tiện lợi.
- `NhanVien.cs`: `LaQuanTri`, `DuocLamHoaDon` là nơi quyết định **quyền**.
- `PhienLamViec.cs`: lớp `static` giữ người đang đăng nhập và kỳ đang làm việc, để mọi form dùng chung một nguồn.

### 4.2 `TruyCap/` — chỉ 2 file cần hiểu kỹ
- `Ket.cs` (121 dòng): có 5 hàm — `LayDanhSach<T>`, `LayMot<T>`, `Chay`, `ChayLayMa`, `LayBang`. Mọi `Kho*` đều đi qua đây.
- `BoAnhXa.cs` (103 dòng): đây là **ORM tự viết nhỏ**.
  - Soi `[Cot]` bằng reflection **một lần cho mỗi kiểu**, cất vào `_soDo` (có `lock`) để lần sau không soi lại.
  - Cột NULL: thuộc tính nhận null thì gán null; thuộc tính kiểu giá trị thì giữ mặc định (tránh ném lỗi vô nghĩa).
  - Cột thiếu trong kết quả thì bỏ qua → một lớp dùng được cho nhiều SP/view.
- `Kho*.cs`: chỉ là "bản dịch" mỏng từ hàm C# sang tên SP + tham số. Đọc một file là đủ.
- `Ket.TS` / `Ket.TSChuoi`: dựng `SqlParameter`; chuỗi rỗng thành `DBNull`.
- **Chống SQL injection**: toàn bộ dùng tham số của Stored Procedure, không nối chuỗi SQL.

### 4.3 `DieuLe/` — nơi chứa luật
- `Soat.cs`: bộ hàm kiểm tra dùng chung (`BatBuoc`, `SoDuong`, `TrongKhoang`, `KhongOTuongLai`, `DienThoai`, `MatKhau`). Đọc 75 dòng là xong.
- `LoiDieuLe.cs`: exception riêng, mang `TenO` = tên ô nhập sai để form đưa con trỏ về đúng ô.
- Mẫu chung của mọi hàm nghiệp vụ: **kiểm quyền → kiểm dữ liệu → gọi kho**.
- `DieuLeGhiSo`: mở/chốt kỳ, ghi/sửa/xóa chỉ số. Lưu ý `Ghi`: chặn `chiSoMoi < ChiSoCu`.
- `DieuLeGiaNuoc`: chỉ Quản trị sửa biểu giá (`ChiQuanTri()`); kiểm thuế 0–20%, phí BVMT 0–50%, đơn giá ≤ 1.000.000.

### 4.4 `GiaoDien/` — mỗi form có 3 file
- `X.cs`: code bạn viết (sự kiện, nghiệp vụ). `X.Designer.cs`: **Visual Studio sinh ra**, chứa `InitializeComponent()` — đừng sửa tay nếu không cần. `X.resx`: tài nguyên.
- Mẫu chung trong mỗi form:
  - `ThietLapGiaoDien()`: những thứ Designer không đặt được (kiểu lưới, `AutoGenerateColumns = false`, canh cửa sổ).
  - `Load` → nạp dữ liệu; sự kiện nút → gọi hàm nghiệp vụ → `try/catch` → `HienLoi`.
  - `ProcessCmdKey`: bắt phím tắt (xem `CuaSoChinh.cs`).
- `CuaSoChinh.cs` (723 dòng): đọc theo thứ tự `ThietLapGiaoDien` → `Nap` → `DoiKy` → `TaiDanhSach` → `HienTienDo` → các hàm nghiệp vụ (`MoGhiChiSo`, `LapHoaDonCaKy`, `ThuTien`, `ChotKy`).
  - **Hộp tìm kiếm có debounce**: gõ chữ → `timerTimKiem` khởi động lại → hết nhịp mới gọi `TaiDanhSach()`, tránh gọi SQL mỗi phím.
  - `Mo(Form)`: mở cửa sổ con dạng hộp thoại rồi tự nạp lại danh sách và bốn ô tiến độ khi đóng.
  - Nút bị khóa khi kỳ đã chốt (`k.DangMo`).
- `CuaSoBaoCao.cs`: nạp `BaoCao/*.rpt` bằng `ReportDocument.Load`, đẩy dữ liệu bằng `SetDataSource(bang)`. Báo cáo dùng chung chuỗi kết nối trong `App.config`, không có chuỗi riêng trong file `.rpt`.

---

## 5. Cách chạy và debug trong Visual Studio

1. Mở `QuanLyCapNuoc.sln`; Platform chọn **x86** (máy ARM64) hoặc Any CPU/x86 (máy x64 thường).
2. **Đặt breakpoint**: bấm lề trái dòng code hoặc `F9`.
3. Chạy có debug: `F5`. Chạy không debug: `Ctrl+F5`.
4. Khi dừng ở breakpoint:
   - `F10` bước qua dòng; `F11` bước vào hàm; `Shift+F11` thoát ra khỏi hàm; `F5` chạy tiếp.
   - Cửa sổ **Locals** / **Autos** xem giá trị biến; **Watch** gõ biểu thức; **Call Stack** xem chuỗi hàm đã gọi (rất đẹp khi demo 4 tầng).
   - Rê chuột lên biến để xem giá trị; có thể sửa giá trị ngay trong Locals để thử.
5. **Chuỗi breakpoint nên đặt để demo luồng**:
   1. `DieuLe/DieuLeNhanSu.cs` → `DangNhap` (bấm Đăng nhập).
   2. `DieuLe/DieuLeHoaDon.cs` → `LapCaKy` dòng gọi `ChiKeToan()`.
   3. `TruyCap/Ket.cs` → `ChayLayMa`, dòng `lenh.ExecuteNonQuery()`.
   Nhìn **Call Stack** ở bước 3 sẽ thấy đủ: `Ket` ← `KhoHoaDon` ← `DieuLeHoaDon` ← `CuaSoChinh`.
6. **Bắt lỗi nghiệp vụ**: để `LoiDieuLe` văng lỗi, vào *Debug → Windows → Exception Settings*, bỏ chọn *Break when this exception type is thrown* cho `LoiDieuLe` nếu VS dừng quá nhiều lần khi demo.
7. **Debug phía SQL**: trong SSMS chạy tay, ví dụ:
   - `SELECT * FROM dbo.fn_TienNuoc(1, GETDATE(), 27, 6);` (xem chia bậc)
   - `EXEC cn_HoaDon_LapCaKy @MaKy = 1, @NgayLap = '2026-12-10', @SoLap = 0;` (lưu ý tham số OUTPUT)
   - `SELECT * FROM vw_HoaDon;`

---

## 6. Thay đổi giao diện

### Quy tắc làm việc với Designer
- Mở thiết kế: bấm đúp file `.cs` của form, hoặc `Shift+F7` khi đang xem code. Toolbox: `Ctrl+Alt+X`. Properties: `F4`.
- Đổi chữ/màu/kích thước: chọn control → sửa trong Properties (Text, BackColor, Font, Size…).
- Sau khi sửa, **Build lại** (`Ctrl+Shift+B`) rồi chạy.
- Chú ý: một số thiết lập **nằm trong code, không nằm trong Designer** — ví dụ màu header lưới nằm trong `ThietLapGiaoDien()` (`CuaSoChinh.cs`) và hàm `KeLuoi` (`CuaSoGhiChiSo.cs`). Sửa trong Designer mà không thấy đổi → tìm trong 2 chỗ này.

### Bài tập gợi ý (làm được trong buổi demo)
1. **Đổi tiêu đề form đăng nhập**: `CuaSoDangNhap` → chọn `lblTieuDe` → sửa `Text`.
2. **Đổi màu chủ đạo**: màu chàm `0x1F, 0x3A, 0x5F` lặp ở nhiều file (không có lớp style chung). Dùng `Ctrl+Shift+H` (Replace in Files), phạm vi *Entire Solution*, thay chuỗi `0x1F, 0x3A, 0x5F` bằng màu mới. Đó cũng là một điểm nên tự nhận là hạn chế.
3. **Đổi cỡ chữ lưới**: tìm `Segoe UI", 9.75f` bằng `Ctrl+Shift+F`, sửa cỡ.
4. **Thêm một cột vào lưới chính** (ví dụ "Ngày ghi"): (a) mở `CuaSoChinh` ở Designer, chọn lưới `luoi` → *Edit Columns…* → Add, đặt `DataPropertyName = "NgayGhiChu"` (thuộc tính đã có sẵn trong `ChiSo.cs`); (b) chạy lại. Không cần sửa SQL vì view đã trả cột đó.
5. **Đổi thứ tự phím tắt / thêm phím**: `CuaSoChinh.cs` → `ProcessCmdKey`; hoặc ShortcutKeys của từng `ToolStripMenuItem` trong Designer.

---

## 7. Thay đổi tính năng — chỉ đường đi qua các tầng

Quy tắc: **một tính năng mới đi qua tối đa 5 điểm**: SQL → `ThucThe` → `TruyCap` → `DieuLe` → `GiaoDien`.

### Ví dụ A — Thêm trường "Email" cho khách hàng
1. SQL: `ALTER TABLE tblKhachHang ADD Email NVARCHAR(100) NULL;`, rồi cập nhật `vw_KhachHang`, `cn_KhachHang_Them`, `cn_KhachHang_Sua` (thêm tham số `@Email`).
2. `ThucThe/KhachHang.cs`: thêm `[Cot("Email")] public string Email { get; set; }`.
3. `TruyCap/KhoKhachHang.cs`: truyền thêm `Ket.TSChuoi("@Email", k.Email)` vào hai hàm Thêm/Sửa.
4. `DieuLe/DieuLeKhachHang.cs`: kiểm tra định dạng (thêm hàm `Soat.Email` nếu cần).
5. `GiaoDien/HopThoaiKhachHang`: kéo `TextBox` `txtEmail` + `Label` trong Designer; gán/đọc giá trị ở hàm nạp và hàm lưu.

### Ví dụ B — Cảnh báo khi tiêu thụ bất thường
- Dữ liệu đã có sẵn: `KhachCanGhi.TieuThuTB` (SP `cn_ChiSo_CanGhi` gọi `fn_TieuThuTrungBinh`).
- Chỗ chèn: `DieuLe/DieuLeGhiSo.cs` → `Ghi(...)`, ngay sau khi kiểm `chiSoMoi < khach.ChiSoCu`.
- Ý tưởng: tính `tieuThu = chiSoMoi - khach.ChiSoCu`; nếu `khach.TieuThuTB > 0 && tieuThu > 3 * khach.TieuThuTB` thì cho form hỏi lại "Mức dùng gấp hơn 3 lần trung bình, vẫn lưu?". Vì `Ghi` ném lỗi chứ không hỏi, cách gọn nhất là để **form** (`CuaSoGhiChiSo`) kiểm và hỏi trước khi gọi `_quyTac.Ghi`.

### Ví dụ C — Đổi thuế GTGT hoặc biểu giá
- **Không cần sửa code**: vào *Danh mục → Đối tượng sử dụng* (đổi thuế/phí), *Danh mục → Biểu giá* (thêm đợt giá mới theo ngày hiệu lực). Chỉ tài khoản Quản trị làm được.

### Ví dụ D — Thêm một vai trò hay quyền
- Hằng vai trò: `ThucThe/NhanVien.cs`. Quyền: `LaQuanTri`, `DuocLamHoaDon` cùng nơi. Danh sách hợp lệ kiểm trong `DieuLeNhanSu.SoatNhanVien` và ràng buộc `CHECK` của cột `VaiTro` trong SQL — phải sửa cả hai.

---

## 8. Kịch bản demo 5 phút

1. Đăng nhập `quan` / `quan123` → màn hình chính, chỉ vào 4 thẻ tiến độ.
2. `F2` ghi chỉ số cho một khách → nhìn ô **tạm tính theo bậc** thay đổi khi gõ số.
3. Thử nhập chỉ số mới **nhỏ hơn** chỉ số cũ → hiện lỗi tiếng Việt, con trỏ về đúng ô (`LoiDieuLe.TenO`).
4. `F3` lập hóa đơn cả kỳ → "Đã lập N hóa đơn".
5. `F4` thu một hóa đơn; thử thu lần hai → bị chặn; thử hủy hóa đơn đã thu → bị chặn.
6. `Ctrl+P` mở báo cáo Crystal: bảng kê + hóa đơn một khách.
7. `F7` chốt kỳ; thử ghi chỉ số lại → bị chặn bởi trigger (có thể chứng minh bằng cách gõ `UPDATE` trong SSMS).
8. Đăng nhập tài khoản **Nhân viên ghi số** → menu Nhân viên bị khóa, không lập được hóa đơn (phân quyền).

---

## 9. Câu hỏi phản biện dễ gặp

- **Vì sao dùng Stored Procedure?** Đề bài yêu cầu; ngoài ra chống SQL injection, tập trung luật, đổi CSDL không phải biên dịch lại.
- **Vì sao chia 4 tầng?** Đổi cách lấy dữ liệu chỉ sửa `TruyCap`; đổi luật chỉ sửa `DieuLe`; test từng tầng.
- **`[Cot]` và `BoAnhXa` để làm gì?** Thay cho việc viết tay hàm đọc `SqlDataReader` ở từng lớp; thêm cột chỉ cần thêm một thuộc tính.
- **Giá thay đổi thì hóa đơn cũ có sai không?** Không. Biểu giá lưu theo `NgayHieuLuc`, thêm đợt mới chứ không sửa đợt cũ; `fn_NgayBieuGia` chọn đúng đợt.
- **Chuỗi chỉ số bị đứt thì sao?** Trigger `trg_ChiSo_LienTuc` chặn; `ChiSoCu` được hệ thống tự lấy, người dùng không gõ.
- **Hai người thu cùng một hóa đơn?** SP kiểm `TrangThai` trước khi UPDATE; lần thứ hai nhận lỗi 61804.
- **Khách đã có chỉ số có xóa được không?** Không, chỉ đánh dấu ngừng sử dụng (khóa ngoại + luật nghiệp vụ).

---

## 10. Những điểm yếu nên biết trước (đừng để hội đồng phát hiện trước bạn)

- **Mật khẩu lưu chữ thường** trong `tblNhanVien.MatKhau`; `cn_NhanVien_DangNhap` so sánh trực tiếp. Báo cáo đã tự nhận hạn chế này. Hướng sửa: băm có muối (PBKDF2/bcrypt) và so sánh băm.
- **Báo cáo nói có lớp `KieuHien`** dùng chung cho màu sắc, nhưng **trong mã nguồn không còn lớp này**: comment trong `CuaSoKhachHang.cs` và `HopThoaiHoaDon.cs` ghi "trước đây dùng chung qua KieuHien, nay viết thẳng tại đây". Mỗi form tự khai báo màu và kiểu lưới, nên màu chàm lặp lại ở nhiều file. Nếu bị hỏi, nói thẳng đây là chỗ báo cáo chưa cập nhật theo code, đồng thời là hạn chế về trùng lặp.
- **Hàm `ThuChoVua` / `CanhGiuaManHinh` bị sao chép** gần như nguyên văn ở nhiều form (đã thấy ở `CuaSoChinh`, `CuaSoDangNhap`, `CuaSoGhiChiSo`).
- **Phân quyền** mới theo 3 vai trò, kiểm trong `DieuLe` bằng `PhienLamViec`; chưa có nhật ký thao tác.
- **Chuỗi kết nối mặc định** `Server=.\SQLEXPRESS` + Windows Authentication: máy khác phải sửa `App.config` và cấp login cho tài khoản Windows.
- **Không thấy test tự động trong repo** (solution chỉ có 1 project), dù báo cáo mục 3.8 có bảng "kết quả kiểm thử tự động". Hãy chuẩn bị câu trả lời trung thực về cách nhóm đã kiểm thử.

---

## 11. Đọc C# khi quen JS/TS/Dart

### 11.1 Ánh xạ kiến trúc sang thứ bạn đã biết

| Trong project | Giống gì trong RN / Flutter |
|---|---|
| SQL Server + Stored Procedure | Backend + REST endpoint (`cn_HoaDon_LapCaKy` ≈ `POST /invoices/batch`) |
| `Ket.cs` | HTTP client (axios / dio) |
| `Kho*.cs` | Repository / API service |
| `BoAnhXa.cs` + `[Cot]` | `fromJson` tự động bằng decorator/reflection |
| `ThucThe/*.cs` | Model / interface (`HoaDon`, `ChiSo`) |
| `DieuLe/*.cs` | Service / use-case / validator |
| `GiaoDien/*.cs` | Screen + Widget/Component |
| `PhienLamViec` (static) | Global store (Redux / Provider / singleton) |
| `Program.Main` + `Application.Run(form)` | `main()` + `runApp()` |

### 11.2 Cú pháp: C# so với TS và Dart

| C# (trong project) | TS / Dart tương đương |
|---|---|
| `using QuanLyCapNuoc.DieuLe;` | `import ... from` |
| `namespace X { class Y {} }` | module / thư mục; không bắt buộc 1 file = 1 class |
| `public int MaHD { get; set; }` | thuộc tính có getter/setter (`maHD: number`) |
| `public string TenKy { get { return ...; } }` | getter tính toán: `get tenKy() { ... }` |
| `[Cot("MaHD")]` | decorator `@Cot("MaHD")` (Dart: annotation) |
| `const string DA_THU = "Đã thu";` | `static readonly` / `static const` |
| `private readonly KhoHoaDon _kho = new KhoHoaDon();` | `private readonly _kho = new KhoHoaDon()` (Dart: `final`) |
| `static class` | class chỉ có static; không tạo được instance |
| `int?`, `DateTime?` | `number \| null` (Dart: `int?`) |
| `a ?? b`, `a?.b` | giống hệt JS/Dart |
| `List<T>` | `T[]` / `List<T>` |
| `Dictionary<K,V>` | `Map<K,V>` |
| `x => x.Ten == "A"` | arrow function |
| `ds.Where(...).ToList()` | `ds.filter(...)` |
| `ds.FirstOrDefault(...)` | `ds.find(...)` (không thấy thì trả `null`) |
| `loi as LoiDieuLe` | giống `instanceof` + ép kiểu, **không ném lỗi**, sai kiểu thì ra `null` |
| `throw new LoiDieuLe("...")` | `throw new Error("...")` |
| `catch (Exception loi)` | `catch (e)`, có thể lọc theo kiểu |
| `params SqlParameter[] thamSo` | rest args `...thamSo` |
| `T LayMot<T>(...) where T : new()` | generic có ràng buộc: T phải tạo được bằng `new T()` |
| `btn.Click += handler;` | `addEventListener("click", handler)` |
| `(s, e) => { ... }` | handler nhận `(sender, eventArgs)` |
| `override` / `base.X()` | `override` / `super.X()` |
| `partial class` | xem 11.3 |

### 11.3 Ba thứ lạ nhất

- **`partial class`** — một class chia ra nhiều file. `CuaSoChinh.cs` (code bạn viết) và `CuaSoChinh.Designer.cs` (Visual Studio sinh) là **cùng một class**. Giống `part 'x.g.dart'` của Flutter khi dùng code-gen. Vì vậy trong `.cs` dùng được `luoi`, `btnLapHoaDon`… mà không thấy khai báo: chúng được khai báo trong `.Designer.cs`.
- **`using (var x = ...) { }`** — khối này tự gọi `Dispose()` (đóng kết nối) khi ra khỏi dấu `}`, kể cả khi có lỗi. Giống `try { } finally { x.close(); }`. Xem `Ket.LayDanhSach`.
- **`out` / `ref`** — tham số truyền ra. `_soDo.TryGetValue(kieu, out co)` nghĩa là hàm vừa trả `true/false`, vừa **gán kết quả vào biến `co`**. Giống destructuring một cặp `[found, value]`.

### 11.4 WinForms so với React / Flutter

| WinForms | React / Flutter |
|---|---|
| `Form` | Screen / Page |
| `Control` (Button, TextBox, Label) | Widget / Component |
| `X.Designer.cs` | JSX/widget tree sinh ra từ công cụ kéo thả |
| `btn.Click += ...` | `onClick` / `onPressed` |
| `DataGridView` + `BindingSource` | Table + state; gán `DataSource = ds` ≈ `setState(list)` |
| `ShowDialog()` | `await showDialog(...)` (modal) |
| `MessageBox.Show(...)` | `alert()` / `confirm()` |
| `Application.Run(form)` | `runApp()` + event loop |

**Khác biệt quan trọng nhất**: project này **không dùng `async/await`**. Mọi lệnh gọi SQL là đồng bộ trên luồng giao diện, nên khi SQL chậm thì cả form đứng hình. Với bài tập lớn thì chấp nhận được, nhưng đây là điểm nên biết nếu bị hỏi về hiệu năng.

**Không có `setState` tự động**: đổi dữ liệu xong phải tự gọi lại hàm nạp (`TaiDanhSach()`, `HienTienDo()`) để cập nhật màn hình. Đây là lý do `Mo(Form)` trong `CuaSoChinh` luôn nạp lại danh sách sau khi đóng cửa sổ con.

### 11.5 Cách đọc một file C# lạ, theo thứ tự

1. Nhìn dòng `class X` và các `private readonly` đầu class: đó là các phụ thuộc (tầng nó gọi xuống).
2. Đọc các hàm `public` trước (cổng vào), bỏ qua hàm `private` ở lượt đầu.
3. Với form: bắt đầu từ hàm `*_Click` / `*_Load`, đi theo hàm nó gọi.
4. Gặp tên lạ thì bấm `F12` để nhảy tới định nghĩa, `Shift+F12` để xem ai gọi nó.
5. Gặp tên control không thấy khai báo (ví dụ `luoi`) thì mở `.Designer.cs` cùng tên.

---

## 12. Đánh giá design pattern

**Kết luận ngắn**: code có phân tầng rõ (Layered + Repository-lite + Data Mapper + Service Layer), nhưng **chưa áp dụng pattern GoF nào một cách có chủ đích**. Không có interface, không có DI, không có MVP/MVC.

### 12.1 Pattern đã có (nên nói tên khi bảo vệ)

| Pattern | Ở đâu | Mức độ |
|---|---|---|
| **Layered Architecture** | 4 thư mục `GiaoDien / DieuLe / TruyCap / ThucThe` | Rõ, nhưng có 1 chỗ vượt cấp (xem 12.2) |
| **Repository** (dạng nhẹ, thực chất là DAO) | `TruyCap/Kho*.cs` | Có, nhưng không có interface nên không thay thế/mock được |
| **Data Mapper** (metadata mapping) | `BoAnhXa` + `[Cot]` | Tốt: reflection một lần rồi cache `_soDo` có `lock` |
| **Service Layer** (kiểu Transaction Script) | `DieuLe/*.cs`: mỗi hàm là một nghiệp vụ | Có |
| **Facade/Gateway cho ADO.NET** | `Ket.cs` | Có: một nơi duy nhất mở kết nối và gọi SP |
| **Anemic Domain Model** | `ThucThe/*.cs` chỉ có dữ liệu và vài cờ tiện (`DaThu`) | Có, luật nằm ở `DieuLe` chứ không ở thực thể |
| **Custom Exception phân loại lỗi** | `LoiDieuLe` (nghiệp vụ) so với lỗi kỹ thuật | Có, không phải GoF nhưng là thiết kế tốt |
| **Observer** | `btn.Click += ...` do WinForms cung cấp sẵn | Có sẵn trong framework |
| **Ambient Context** | `PhienLamViec` (static) | Gần Singleton nhưng không phải Singleton đúng nghĩa |

### 12.2 Chưa có hoặc sai so với báo cáo

- **Không có interface / abstract / virtual / async nào** trong toàn bộ mã (grep trên các file `.cs` không Designer). Hệ quả: không có Dependency Inversion, không mock được để test.
- **Không có Dependency Injection**: `new DieuLeXxx()` / `new KhoXxx()` xuất hiện ở hơn 30 chỗ, từng form tự tạo.
- **Không có Factory, Strategy, Builder, Adapter** tự viết. (grep ra `Instance` và `Adapter` chỉ là `BindingFlags.Instance` và `SqlDataAdapter` của thư viện.)
- **Không phải MVC/MVP/MVVM**: form vừa dựng giao diện vừa bắt sự kiện (code-behind), chỉ ủy quyền luật cho `DieuLe`.
- **Vượt tầng**: `GiaoDien/CuaSoBaoCao.cs` dòng 138–139 gọi thẳng `Ket.LayBang(...)`, bỏ qua `DieuLe` và `Kho`. Báo cáo mục 2.4.1 viết "không có tầng nào gọi vượt cấp", câu này không đúng với code.
- **`PhienLamViec` là trạng thái toàn cục**: tiện nhưng khó test và dễ rò trạng thái giữa các phần.

### 12.3 Trùng lặp (vi phạm DRY)

| Đoạn lặp | Số bản sao |
|---|---|
| `HienLoi(Exception)` | 20 form, mỗi form một bản |
| Canh cửa sổ vừa màn hình (`ThuChoVua`, `CanhGiuaManHinh`, `ThuChoVuaManHinh`) | 9 bản |
| Kiểu lưới (`KeLuoi`) | 1 hàm ở `CuaSoGhiChiSo`, các form còn lại chép inline |
| `ChiQuanTri()` | 3 bản trong các lớp `DieuLe` |

### 12.4 SOLID nhanh

- **S** (một trách nhiệm): khá tốt theo tầng; `CuaSoChinh` (723 dòng) làm hơi nhiều.
- **O** (mở/đóng): yếu, thêm vai trò hay báo cáo phải sửa nhiều chỗ.
- **I, D** (interface, đảo phụ thuộc): chưa có.

### 12.5 Cải tiến rẻ nhất (nếu muốn nói "hướng phát triển")

1. **`BaseForm`** (Template Method): gom `HienLoi`, `ThuChoVua`, `KeLuoi` thành một lớp cha, 20 form kế thừa. Xóa được vài trăm dòng lặp.
2. Chuyển lệnh gọi `Ket.LayBang` của `CuaSoBaoCao` vào `KhoHoaDon`, rồi đi qua `DieuLeHoaDon`. Sửa được lỗi vượt tầng.
3. Thêm `IKhoHoaDon` và truyền vào constructor của `DieuLeHoaDon` (DI thủ công). Mở đường cho unit test.

### 12.6 Cách nói khi bị hỏi "nhóm dùng design pattern nào?"

"Nhóm dùng **kiến trúc phân tầng** làm khung, với **Repository** cho truy cập dữ liệu, **Data Mapper** tự viết bằng attribute và reflection, và **Service Layer** cho nghiệp vụ. Nhóm chưa dùng DI hay interface nên chưa viết được unit test, đó là hạn chế và hướng phát triển."
