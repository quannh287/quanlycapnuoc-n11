using System;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Hủy một hóa đơn kèm lý do.</summary>
    public partial class HopThoaiHuyHoaDon : Form
    {
        private readonly DieuLeHoaDon _quyTac = new DieuLeHoaDon();
        private readonly HoaDon _hoaDon;

        public HopThoaiHuyHoaDon(HoaDon h)
        {
            _hoaDon = h;
            InitializeComponent();

            Text = "Hủy hóa đơn " + h.SoHoaDon;
            lblThongTin.Text =
                "Khách hàng:  " + h.TenKhachHang + Environment.NewLine +
                "Kỳ:  " + h.TenKy + "   -   Tổng tiền:  " + DinhDangTien(h.TongTien);

            CancelButton = btnDong;
        }

        private void HopThoaiHuyHoaDon_Shown(object sender, EventArgs e)
        {
            if (txtLyDo.CanFocus) txtLyDo.Focus();
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            Huy();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Huy()
        {
            try
            {
                _quyTac.Huy(_hoaDon, txtLyDo.Text);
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
