using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Tra cứu hóa đơn theo khoảng ngày lập.</summary>
    public partial class CuaSoTraCuu : Form
    {
        private readonly DieuLeHoaDon _quyTac = new DieuLeHoaDon();

        public CuaSoTraCuu()
        {
            InitializeComponent();
            ThietLapGiaoDien();

            // Mặc định lùi lại ba tháng chứ không lấy từ đầu tháng này. Hóa
            // đơn chỉ lập khi đã chốt kỳ, mà kỳ của tháng này thì đang ghi dở,
            // nên lấy từ đầu tháng này là cửa sổ mở ra trống trơn.
            DateTime dau = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpTuNgay.Value = dau.AddMonths(-3);
            dtpDenNgay.Value = DateTime.Today;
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

            // Cột tiền chấm nhóm nghìn, cột số đo (m³) và ngày thì để trơn /
            // canh giữa - cùng quy ước với DungCotTheoBang trước đây.
            colTieuThu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTienNuoc.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTienNuoc.DefaultCellStyle.Format = "N0";
            colThueGTGT.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThueGTGT.DefaultCellStyle.Format = "N0";
            colPhiBVMT.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPhiBVMT.DefaultCellStyle.Format = "N0";
            colTongTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTongTien.DefaultCellStyle.Format = "N0";
            colNgayLap.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNgayLap.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void TraCuu()
        {
            try
            {
                var bang = _quyTac.TraCuuKhoangNgay(dtpTuNgay.Value.Date, dtpDenNgay.Value.Date);

                // Cột đã khai cố định ở Designer theo đúng lược đồ mà
                // cn_ThongKe_TraCuuKhoangNgay luôn trả về (bỏ Tháng và Năm:
                // số hóa đơn đã mang sẵn kỳ trong tên, còn cột Ngày lập nữa).
                // AutoGenerateColumns = false nên gán DataSource là đủ, lưới
                // tự khớp theo DataPropertyName của từng cột.
                luoi.DataSource = bang;
                lblSoDong.Text = bang.Rows.Count + " hóa đơn";
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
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

        private void CuaSoTraCuu_Load(object sender, EventArgs e)
        {
            ThuChoVuaManHinh();
            TraCuu();
        }

        private void CuaSoTraCuu_Shown(object sender, EventArgs e)
        {
            ThuChoVuaManHinh();
        }

        private void BtnTraCuu_Click(object sender, EventArgs e)
        {
            TraCuu();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        // --------------------------------------------------------------
        // Hộp thoại thông báo viết thẳng tại đây, không gọi qua lớp dùng
        // chung, để Designer dựng cửa sổ này không phải tải thêm lớp khác.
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
