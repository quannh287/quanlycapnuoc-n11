using System;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Thêm hoặc sửa một nhân viên.</summary>
    public partial class HopThoaiNhanVien : Form
    {
        private readonly DieuLeNhanSu _quyTac = new DieuLeNhanSu();
        private readonly NhanVien _dangSua;

        public HopThoaiNhanVien(NhanVien sua)
        {
            _dangSua = sua;
            InitializeComponent();

            cboVaiTro.Items.AddRange(new object[] { NhanVien.GHI_SO, NhanVien.KE_TOAN, NhanVien.QUAN_TRI });

            if (_dangSua != null)
            {
                Text = "Sửa nhân viên";
                txtMaSoNV.Text = _dangSua.MaSoNV;
                txtHoTen.Text = _dangSua.HoTen;
                txtTenDangNhap.Text = _dangSua.TenDangNhap;
                txtTenDangNhap.Enabled = false;
                cboVaiTro.SelectedItem = _dangSua.VaiTro;
                txtDienThoai.Text = _dangSua.DienThoai;
                dtpNgayVaoLam.Value = _dangSua.NgayVaoLam.Date;
                chkDangLamViec.Checked = _dangSua.DangLamViec;
                lblGoiYMatKhau.Text = "Để trống nếu không muốn đặt lại mật khẩu.";
            }
            else
            {
                Text = "Thêm nhân viên";
                cboVaiTro.SelectedIndex = 0;
                dtpNgayVaoLam.Value = DateTime.Today;
                chkDangLamViec.Checked = true;
                lblGoiYMatKhau.Text = "Ít nhất 6 ký tự.";
            }
        }

        private void HopThoaiNhanVien_Shown(object sender, EventArgs e)
        {
            if (txtMaSoNV.CanFocus) txtMaSoNV.Focus();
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
            var n = _dangSua ?? new NhanVien();
            n.MaSoNV = txtMaSoNV.Text.Trim();
            n.HoTen = txtHoTen.Text.Trim();
            n.TenDangNhap = txtTenDangNhap.Text.Trim();
            n.VaiTro = cboVaiTro.SelectedItem as string;
            n.DienThoai = txtDienThoai.Text.Trim();
            n.NgayVaoLam = dtpNgayVaoLam.Value.Date;
            n.DangLamViec = chkDangLamViec.Checked;

            try
            {
                if (_dangSua == null)
                {
                    _quyTac.Them(n, txtMatKhau.Text);
                }
                else
                {
                    _quyTac.Sua(n);
                    if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                        _quyTac.DatLaiMatKhau(n.MaNV, txtMatKhau.Text);
                }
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
