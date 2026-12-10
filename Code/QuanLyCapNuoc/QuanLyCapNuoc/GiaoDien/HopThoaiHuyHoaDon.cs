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
                HienThiLoi.Hien(this, loi);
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
    }
}
