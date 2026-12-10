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
