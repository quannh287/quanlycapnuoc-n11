using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Bảng thống kê: chọn loại báo cáo rồi xem dạng bảng.</summary>
    public partial class CuaSoThongKe : Form
    {
        private const string THEO_KY = "Doanh thu theo kỳ";
        private const string THEO_TUYEN = "Theo tuyến đọc số (kỳ đang chọn)";
        private const string THEO_DOI_TUONG = "Theo đối tượng sử dụng (kỳ đang chọn)";
        private const string CONG_NO = "Công nợ khách hàng";
        private const string NHAN_VIEN_GHI_SO = "Năng suất ghi số (kỳ đang chọn)";
        private const string BIEU_GIA_HIEN_HANH = "Biểu giá hiện hành";
        private const string KHACH_DUNG_NHIEU = "Khách dùng nhiều nhất (kỳ đang chọn)";

        /// <summary>
        /// Dạng ngày dùng chung cho cột ngày của lưới. Không ép thì .NET lấy
        /// định dạng của máy, máy để tiếng Anh là ra 8/16/2026 kiểu Mỹ.
        /// </summary>
        private const string DANG_NGAY = "dd/MM/yyyy";

        private readonly DieuLeHoaDon _quyTac = new DieuLeHoaDon();
        private readonly DieuLeGhiSo _quyTacGhiSo = new DieuLeGhiSo();

        public CuaSoThongKe()
        {
            InitializeComponent();
            ThietLapGiaoDien();

            cboLoai.Items.AddRange(new object[] { THEO_KY, THEO_TUYEN, THEO_DOI_TUONG,
                CONG_NO, NHAN_VIEN_GHI_SO, BIEU_GIA_HIEN_HANH, KHACH_DUNG_NHIEU });
        }

        /// <summary>
        /// Những việc dựng giao diện không thể đặt trong Designer: thuộc tính
        /// bị ẩn khỏi bảng Properties (AutoGenerateColumns), hoặc là gán lồng
        /// vào kiểu DataGridViewCellStyle/RowTemplate - Designer sẽ xóa các
        /// dòng này đi mỗi lần sinh lại tệp .Designer.cs nếu để trong đó.
        /// </summary>
        private void ThietLapGiaoDien()
        {
            luoi.AutoGenerateColumns = false;

            luoi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0x1F, 0x3A, 0x5F);
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75f);
            luoi.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0x1F, 0x3A, 0x5F);
            luoi.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            // Hàng tiêu đề cao cố định nên chỉ vừa một dòng chữ; cấm xuống dòng
            // để tiêu đề dài thì thu gọn bằng dấu ba chấm chứ không cụt chân chữ.
            luoi.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            luoi.RowTemplate.Height = 30;
            luoi.DefaultCellStyle.Font = new Font("Segoe UI", 9.75f);
            luoi.DefaultCellStyle.ForeColor = Color.FromArgb(0x1C, 0x22, 0x2B);
            luoi.DefaultCellStyle.BackColor = Color.White;
            luoi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xDD, 0xEE, 0xED);
            luoi.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0x1C, 0x22, 0x2B);
            luoi.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(0xF4, 0xF8, 0xF8);
        }

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
        ///
        /// Kích thước ghi trong Designer tính theo phông chuẩn, đến lúc chạy còn
        /// bị AutoScaleMode.Font nhân lên theo phông và độ phóng của máy. Máy để
        /// phóng to 125% hoặc màn hình 1366x768 là cửa sổ cao hơn màn hình, phần
        /// đáy tụt xuống dưới mép dưới.
        ///
        /// Gắn vào cả Load lẫn Shown: riêng Load thì chưa đủ, vì phép nhân kích
        /// thước chạy sau khi Load xong, lúc đó đo được vẫn là cỡ chưa nhân.
        /// </summary>
        private void ThuChoVuaManHinh()
        {
            if (WindowState != FormWindowState.Normal) return;

            Rectangle vung = Screen.FromControl(this).WorkingArea;
            int rong = Math.Min(Width, vung.Width);
            int cao = Math.Min(Height, vung.Height);
            if (rong == Width && cao == Height) return;

            if (MinimumSize.Width > rong || MinimumSize.Height > cao)
                MinimumSize = new Size(Math.Min(MinimumSize.Width, rong),
                                       Math.Min(MinimumSize.Height, cao));

            Size = new Size(rong, cao);
            Location = new Point(vung.X + (vung.Width - rong) / 2,
                                 vung.Y + (vung.Height - cao) / 2);
        }

        private void CuaSoThongKe_Load(object sender, EventArgs e)
        {
            ThuChoVuaManHinh();
            NapKy();
            cboLoai.SelectedIndex = 0;
        }

        private void CuaSoThongKe_Shown(object sender, EventArgs e)
        {
            ThuChoVuaManHinh();
        }

        private void NapKy()
        {
            try
            {
                cboKy.Items.Clear();
                foreach (KyGhi k in _quyTacGhiSo.TraCuuKy(null)) cboKy.Items.Add(k);
                if (cboKy.Items.Count > 0) cboKy.SelectedIndex = 0;
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void CapNhatCanKy()
        {
            string loai = cboLoai.SelectedItem as string;
            cboKy.Enabled = loai == THEO_TUYEN || loai == THEO_DOI_TUONG
                || loai == NHAN_VIEN_GHI_SO || loai == KHACH_DUNG_NHIEU;
        }

        private void CboLoai_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatCanKy();
        }

        private void BtnXem_Click(object sender, EventArgs e)
        {
            Xem();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Xem()
        {
            string loai = cboLoai.SelectedItem as string;
            if (loai == null) return;
            var ky = cboKy.SelectedItem as KyGhi;

            try
            {
                DataTable bang;
                switch (loai)
                {
                    case THEO_TUYEN:
                        if (ky == null) { BaoLoi("Hãy chọn một kỳ."); return; }
                        bang = _quyTac.TheoTuyen(ky.MaKy);
                        break;
                    case THEO_DOI_TUONG:
                        if (ky == null) { BaoLoi("Hãy chọn một kỳ."); return; }
                        bang = _quyTac.TheoDoiTuong(ky.MaKy);
                        break;
                    case NHAN_VIEN_GHI_SO:
                        if (ky == null) { BaoLoi("Hãy chọn một kỳ."); return; }
                        bang = _quyTac.NhanVienGhiSo(ky.MaKy);
                        break;
                    case KHACH_DUNG_NHIEU:
                        if (ky == null) { BaoLoi("Hãy chọn một kỳ."); return; }
                        bang = _quyTac.KhachDungNhieu(ky.MaKy, 20);
                        break;
                    case CONG_NO:
                        bang = _quyTac.CongNo();
                        break;
                    case BIEU_GIA_HIEN_HANH:
                        bang = _quyTac.BieuGiaHienHanh();
                        break;
                    default:
                        bang = _quyTac.TheoKy();
                        break;
                }

                DungCotTheoBang(luoi, bang, TieuDeChoBang(bang));
                lblSoDong.Text = bang.Rows.Count + " dòng";
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        // --------------------------------------------------------------
        // Dựng cột lưới theo bảng - bộ cột đổi hẳn tùy loại báo cáo đang
        // chọn, nên không khai được cố định trong Designer. Những phép
        // dựng này trước đây nằm trong KieuHien dùng chung, chép thẳng vào
        // đây để Designer của cửa sổ này không phải tải lớp KieuHien.
        // --------------------------------------------------------------

        /// <summary>
        /// Tên tiếng Việt của mọi cột có thể xuất hiện trên các lưới nhận dữ
        /// liệu dạng bảng. Bảng thống kê mỗi loại một hình dạng nên không đặt
        /// tiêu đề sẵn trong Designer được; gom về một chỗ thế này thì cùng một
        /// cột ở bảng nào cũng đọc ra cùng một tên.
        /// </summary>
        private static readonly Dictionary<string, string> TenCot =
            new Dictionary<string, string>
        {
            { "Bac", "Bậc" },
            { "ChiSoCu", "Chỉ số cũ" },
            { "ChiSoMoi", "Chỉ số mới" },
            { "ConNo", "Còn nợ" },
            { "DaThuTien", "Tiền đã thu" },
            { "DenM3", "Đến (m³)" },
            { "DiaChi", "Địa chỉ" },
            { "DonGia", "Đơn giá" },
            { "DonGiaBinhQuan", "Đơn giá bình quân" },
            { "HoaDonCuNhat", "Hóa đơn cũ nhất" },
            { "HoTen", "Họ tên" },
            { "KhuVuc", "Khu vực" },
            { "MaDanhBo", "Mã danh bộ" },
            { "MaSoNV", "Mã số NV" },
            { "Nam", "Năm" },
            { "NgayHieuLuc", "Ngày hiệu lực" },
            { "NgayLap", "Ngày lập" },
            { "PhiBVMT", "Phí BVMT" },
            { "SoDaGhi", "Đã ghi" },
            { "SoDaThu", "Số HĐ đã thu" },
            { "SoHoaDon", "Số hóa đơn" },
            { "SoHoaDonDaThu", "Hóa đơn đã thu" },
            { "SoHoaDonNo", "Hóa đơn còn nợ" },
            { "SoKhachGhi", "Số khách đã ghi" },
            { "SoKhachHang", "Số khách hàng" },
            { "SoNhanKhau", "Số nhân khẩu" },
            { "SoTuyen", "Số tuyến" },
            { "TenDoiTuong", "Đối tượng" },
            { "TenKhachHang", "Khách hàng" },
            { "TenNhanVien", "Nhân viên" },
            { "TenTuyen", "Tuyến đọc" },
            { "Thang", "Tháng" },
            { "TheoNhanKhau", "Theo nhân khẩu" },
            { "ThueGTGT", "Thuế GTGT" },
            { "TienNuoc", "Tiền nước" },
            { "TieuThu", "Tiêu thụ (m³)" },
            { "TongNo", "Tổng nợ" },
            { "TongTien", "Tổng tiền" },
            { "TongTieuThu", "Tổng tiêu thụ (m³)" },
            { "TrangThai", "Trạng thái" },
            { "TuM3", "Từ (m³)" },
            { "VaiTro", "Vai trò" }
        };

        /// <summary>
        /// Từ điển tiêu đề cho đúng những cột của bảng này, giữ nguyên thứ tự.
        /// Cột không có trong danh sách là khóa nội bộ, bỏ qua chứ không hiện -
        /// nếu không, mã khóa sẽ nằm chình ình trên màn hình người dùng.
        /// </summary>
        private static Dictionary<string, string> TieuDeChoBang(DataTable bang)
        {
            var ra = new Dictionary<string, string>();
            foreach (DataColumn c in bang.Columns)
            {
                string ten;
                if (TenCot.TryGetValue(c.ColumnName, out ten))
                    ra[c.ColumnName] = ten;
            }
            return ra;
        }

        /// <summary>Dựng cột cho lưới nhận dữ liệu dạng bảng thống kê.</summary>
        private static void DungCotTheoBang(DataGridView luoi, DataTable bang,
                                            Dictionary<string, string> tieuDe,
                                            Dictionary<string, string> dinhDang = null)
        {
            luoi.Columns.Clear();
            luoi.AutoGenerateColumns = false;

            foreach (DataColumn c in bang.Columns)
            {
                // Từ điển tiêu đề đóng luôn vai trò danh sách cột được phép hiện:
                // câu truy vấn hay trả về cả khóa nội bộ, không chặn thì chúng
                // hiện ra màn hình với đúng tên trường trong cơ sở dữ liệu.
                if (tieuDe != null && !tieuDe.ContainsKey(c.ColumnName)) continue;

                string ten = tieuDe != null ? tieuDe[c.ColumnName] : c.ColumnName;
                string dd = dinhDang != null && dinhDang.ContainsKey(c.ColumnName)
                            ? dinhDang[c.ColumnName] : null;

                bool laSo = c.DataType == typeof(decimal) || c.DataType == typeof(int)
                            || c.DataType == typeof(double);
                bool laNgay = c.DataType == typeof(DateTime);

                // Cột ngày phải ép dd/MM/yyyy, không ép thì .NET lấy định dạng
                // của máy, máy để tiếng Anh là ra 8/16/2026 kiểu Mỹ.
                if (dd == null && laNgay) dd = DANG_NGAY;

                // Cột tiền trong cơ sở dữ liệu khai kiểu decimal, cột đếm khai
                // kiểu int. Nhờ vậy phân biệt được: tiền thì chấm nhóm nghìn
                // (1.546.060), còn số hóa đơn hay số m3 thì để trơn.
                if (dd == null && c.DataType == typeof(decimal)) dd = "N0";

                int tiLe = TiLeTheoNoiDung(bang, c, ten, dd);
                DataGridViewContentAlignment canLe =
                    laSo ? DataGridViewContentAlignment.MiddleRight
                         : (laNgay ? DataGridViewContentAlignment.MiddleCenter
                                   : DataGridViewContentAlignment.MiddleLeft);

                ThemCot(luoi, c.ColumnName, ten, tiLe, dd, canLe);
            }

            // Để nguyên AutoGenerateColumns = false. Bật lên rồi mới gán DataSource
            // thì WinForms tự thêm cột cho mọi cột còn lại của bảng.
            luoi.DataSource = bang;
        }

        private static DataGridViewTextBoxColumn ThemCot(DataGridView luoi,
            string thuocTinh, string tieuDe, int tiLe, string dinhDang = null,
            DataGridViewContentAlignment canLe = DataGridViewContentAlignment.MiddleLeft)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                DataPropertyName = thuocTinh,
                HeaderText = tieuDe,
                Name = "cot" + thuocTinh,
                FillWeight = tiLe,
                SortMode = DataGridViewColumnSortMode.Automatic,
                MinimumWidth = BeRongToiThieu(tieuDe)
            };
            cot.DefaultCellStyle.Alignment = canLe;
            if (dinhDang != null) cot.DefaultCellStyle.Format = dinhDang;
            luoi.Columns.Add(cot);
            return cot;
        }

        /// <summary>
        /// Cân bề ngang cột theo nội dung thật của cột đó.
        ///
        /// Trước đây mọi cột chữ đều nhận cùng một tỉ lệ 18, thành ra cột
        /// "Tiêu thụ" chỉ chứa hai chữ số cũng rộng bằng cột "Tuyến đọc" chứa
        /// "Tuyến 01 - Quang Trung", và cột tuyến thì bị cắt cụt thành
        /// "Tuyến 01 - Quan...". Ở đây đo thử hai trăm dòng đầu rồi lấy bề
        /// rộng lớn nhất làm tỉ lệ, cột nào cần nhiều chỗ thì được nhiều chỗ.
        ///
        /// Chặn trên 40 để một ô địa chỉ dài bất thường không nuốt hết phần
        /// của các cột còn lại.
        /// </summary>
        private static int TiLeTheoNoiDung(DataTable bang, DataColumn cot,
                                           string tieuDe, string dinhDang)
        {
            const int SO_DONG_DO = 200;
            int rong = BeRongToiThieu(tieuDe);

            int n = Math.Min(bang.Rows.Count, SO_DONG_DO);
            for (int i = 0; i < n; i++)
            {
                object o = bang.Rows[i][cot];
                if (o == null || o == DBNull.Value) continue;

                string chu = dinhDang != null && o is IFormattable
                             ? ((IFormattable)o).ToString(dinhDang, null)
                             : o.ToString();
                int w = TextRenderer.MeasureText(chu, new Font("Segoe UI", 9.75f),
                            new Size(int.MaxValue, int.MaxValue),
                            TextFormatFlags.NoPadding).Width + 16;
                if (w > rong) rong = w;
            }

            return Math.Max(8, Math.Min(rong / 6, 40));
        }

        /// <summary>
        /// Bề rộng tối thiểu để tiêu đề cột hiện đủ chữ.
        ///
        /// Lưới chia cột theo tỉ lệ, cột nào tỉ lệ nhỏ mà tiêu đề dài thì chữ bị
        /// cắt thành "Ngày ghi ch...". Đặt sẵn mức tối thiểu đo bằng đúng phông
        /// của hàng tiêu đề thì kiểu cắt ấy không xảy ra được nữa.
        /// </summary>
        private static int BeRongToiThieu(string tieuDe)
        {
            const int LE_HAI_BEN = 16;   // Padding(8, 0, 8, 0) của hàng tiêu đề
            const int CHO_MUI_TEN = 28;  // chỗ cho mũi tên sắp xếp

            Size co = TextRenderer.MeasureText(tieuDe ?? "", new Font("Segoe UI Semibold", 9.75f),
                                               new Size(int.MaxValue, int.MaxValue),
                                               TextFormatFlags.NoPadding);
            return co.Width + LE_HAI_BEN + CHO_MUI_TEN;
        }

        // --------------------------------------------------------------
        // Hộp thoại thông báo (trước đây dùng chung qua KieuHien, nay viết
        // thẳng tại đây để Designer không phải tải lớp KieuHien).
        // --------------------------------------------------------------

        private static void BaoLoi(string thongBao)
        {
            MessageBox.Show(thongBao, "Chưa thực hiện được", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Hiện lỗi cho người dùng và đưa con trỏ về đúng ô sai.
        ///
        /// Lỗi điều lệ thì hiện nguyên câu vì câu đó viết sẵn bằng tiếng Việt cho
        /// người dùng đọc. Lỗi khác là lỗi kỹ thuật, hiện kèm lời nhắc gọi người
        /// quản trị chứ không ném nguyên vết cho người dùng đọc.
        /// </summary>
        private void HienLoi(Exception loi)
        {
            var le = loi as LoiDieuLe;
            if (le != null)
            {
                BaoLoi(le.Message);
                DuaConTroVe(le.TenO);
                return;
            }

            var sql = loi as System.Data.SqlClient.SqlException;
            if (sql != null && sql.Number >= 61000 && sql.Number < 62000)
            {
                // Lỗi do chính các thủ tục trong cơ sở dữ liệu ném ra, câu chữ đã
                // viết sẵn cho người dùng nên hiện nguyên.
                BaoLoi(sql.Message);
                return;
            }

            MessageBox.Show("Có lỗi kỹ thuật, hãy báo người quản trị." +
                            Environment.NewLine + Environment.NewLine + loi.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void DuaConTroVe(string tenO)
        {
            if (string.IsNullOrEmpty(tenO)) return;
            Control[] tim = Controls.Find(tenO, true);
            if (tim.Length > 0 && tim[0].CanFocus) tim[0].Focus();
        }
    }
}
