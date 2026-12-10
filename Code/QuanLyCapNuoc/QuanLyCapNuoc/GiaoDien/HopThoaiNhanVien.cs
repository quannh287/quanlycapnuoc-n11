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
