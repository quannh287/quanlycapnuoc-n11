using System;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Đổi mật khẩu của chính tài khoản đang đăng nhập.</summary>
    public partial class HopThoaiDoiMatKhau : Form
    {
        private readonly DieuLeNhanSu _quyTac = new DieuLeNhanSu();

        public HopThoaiDoiMatKhau()
        {
            InitializeComponent();
        }

        private void HopThoaiDoiMatKhau_Shown(object sender, EventArgs e)
        {
            if (txtMatKhauCu.CanFocus) txtMatKhauCu.Focus();
        }

        private void BtnDoi_Click(object sender, EventArgs e)
        {
            Doi();
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Doi()
        {
            try
            {
                _quyTac.DoiMatKhau(txtMatKhauCu.Text, txtMatKhauMoi.Text, txtNhacLai.Text);
                Bao("Đã đổi mật khẩu.");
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

        private static void Bao(string thongBao)
        {
            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private static void BaoLoi(string thongBao)
        {
            MessageBox.Show(thongBao, "Chưa thực hiện được", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
        }
    }
}
