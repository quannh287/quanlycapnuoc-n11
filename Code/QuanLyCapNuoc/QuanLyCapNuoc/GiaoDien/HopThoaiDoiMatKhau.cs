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
                HienLoi(loi);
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
