using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Xem chi tiết và thu tiền một hóa đơn.</summary>
    public partial class HopThoaiHoaDon : Form
    {
        private readonly DieuLeHoaDon _quyTac = new DieuLeHoaDon();
        private readonly HoaDon _hoaDon;
        private readonly BindingSource _nguon = new BindingSource();

        public HopThoaiHoaDon(HoaDon h)
        {
            _hoaDon = h;
            InitializeComponent();
            ThietLapGiaoDien();

            Text = "Hóa đơn " + h.SoHoaDon;
            lblThongTin.Text =
                "Khách hàng:  " + h.TenKhachHang + "   (" + h.MaDanhBo + ")" + Environment.NewLine +
                "Địa chỉ:  " + h.DiaChi + Environment.NewLine +
                "Kỳ:  " + h.TenKy + "   -   Chỉ số " + h.ChiSoCu + " → " + h.ChiSoMoi
                + "   (" + h.TieuThu + " m³)" + Environment.NewLine +
                "Ngày lập:  " + h.NgayLapChu + "   -   Trạng thái:  " + h.TrangThai;
            lblTongTien.Text = "Tổng tiền phải thu:  " + DinhDangTien(h.TongTien);

            NapChiTiet();

            dtpNgayThu.Value = DateTime.Today;
            if (h.DaThu || h.DaHuy)
            {
                dtpNgayThu.Enabled = false;
                btnThuTien.Enabled = false;
            }

            CancelButton = btnDong;
        }

        /// <summary>
        /// Những việc dựng giao diện không thể đặt trong Designer: thuộc tính
        /// bị ẩn khỏi bảng Properties (AutoGenerateColumns), hoặc là gán lồng
        /// vào kiểu DataGridViewCellStyle - Designer sẽ xóa các dòng này đi
        /// mỗi lần sinh lại tệp .Designer.cs nếu để trong đó.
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

            colKhoang.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoM3.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoM3.DefaultCellStyle.Format = "#,##0";
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGia.DefaultCellStyle.Format = "#,##0";
            colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.DefaultCellStyle.Format = "#,##0";

            luoi.DataSource = _nguon;
        }

        private void NapChiTiet()
        {
            try
            {
                List<DongTienNuoc> ds = _quyTac.ChiTietBac(_hoaDon.MaHD);
                _nguon.DataSource = ds;
                _nguon.ResetBindings(false);
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void BtnThuTien_Click(object sender, EventArgs e)
        {
            ThuTien();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ThuTien()
        {
            try
            {
                _quyTac.ThuTien(_hoaDon, dtpNgayThu.Value.Date);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        // --------------------------------------------------------------
        // Hộp thoại thông báo (trước đây dùng chung qua KieuHien, nay viết
        // thẳng tại đây để Designer không phải tải lớp KieuHien).
        // --------------------------------------------------------------

        private static string DinhDangTien(decimal gt)
        {
            return gt.ToString("#,##0") + " đ";
        }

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
