using System;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Mở một kỳ ghi số mới.</summary>
    public partial class HopThoaiKyGhi : Form
    {
        private readonly DieuLeGhiSo _quyTac = new DieuLeGhiSo();

        public HopThoaiKyGhi()
        {
            InitializeComponent();

            numThang.Value = DateTime.Today.Month;
            numNam.Value = DateTime.Today.Year;
            dtpNgayBatDau.Value = DateTime.Today;
        }

        private void HopThoaiKyGhi_Shown(object sender, EventArgs e)
        {
            if (numThang.CanFocus) numThang.Focus();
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
            try
            {
                _quyTac.ThemKy((int)numThang.Value, (int)numNam.Value,
                    dtpNgayBatDau.Value.Date, txtGhiChu.Text);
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

        private static void BaoLoi(string thongBao)
        {
            MessageBox.Show(thongBao, "Chưa thực hiện được", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
        }
    }
}
