using System;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Thêm hoặc sửa một đối tượng sử dụng nước.</summary>
    public partial class HopThoaiDoiTuong : Form
    {
        private readonly DieuLeGiaNuoc _quyTac = new DieuLeGiaNuoc();
        private readonly DoiTuong _dangSua;

        public HopThoaiDoiTuong(DoiTuong sua)
        {
            _dangSua = sua;
            InitializeComponent();

            if (_dangSua != null)
            {
                Text = "Sửa đối tượng sử dụng";
                txtTenDoiTuong.Text = _dangSua.TenDoiTuong;
                txtMoTa.Text = _dangSua.MoTa;
                chkTheoNhanKhau.Checked = _dangSua.TheoNhanKhau;
                numThueSuat.Value = _dangSua.ThueSuat;
                numPhiBVMT.Value = _dangSua.TyLePhiBVMT;
                chkConApDung.Checked = _dangSua.ConApDung;
            }
            else
            {
                Text = "Thêm đối tượng sử dụng";
                chkConApDung.Checked = true;
            }
        }

        private void HopThoaiDoiTuong_Shown(object sender, EventArgs e)
        {
            if (txtTenDoiTuong.CanFocus) txtTenDoiTuong.Focus();
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            Luu();
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Luu()
        {
            var d = _dangSua ?? new DoiTuong();
            d.TenDoiTuong = txtTenDoiTuong.Text.Trim();
            d.MoTa = txtMoTa.Text.Trim();
            d.TheoNhanKhau = chkTheoNhanKhau.Checked;
            d.ThueSuat = numThueSuat.Value;
            d.TyLePhiBVMT = numPhiBVMT.Value;
            d.ConApDung = chkConApDung.Checked;

            try
            {
                if (_dangSua == null) _quyTac.ThemDoiTuong(d);
                else _quyTac.SuaDoiTuong(d);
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
