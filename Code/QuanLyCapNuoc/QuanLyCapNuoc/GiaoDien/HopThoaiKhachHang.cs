using System;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Thêm hoặc sửa một khách hàng dùng nước.</summary>
    public partial class HopThoaiKhachHang : Form
    {
        private readonly DieuLeKhachHang _quyTac = new DieuLeKhachHang();
        private readonly DieuLeNhanSu _quyTacNhanSu = new DieuLeNhanSu();
        private readonly DieuLeGiaNuoc _quyTacGia = new DieuLeGiaNuoc();
        private readonly KhachHang _dangSua;

        public HopThoaiKhachHang(KhachHang sua)
        {
            _dangSua = sua;
            InitializeComponent();
            NapOLoc();

            if (_dangSua != null)
            {
                Text = "Sửa khách hàng";
                txtMaDanhBo.Text = _dangSua.MaDanhBo;
                txtHoTen.Text = _dangSua.HoTen;
                txtSoGiayTo.Text = _dangSua.SoGiayTo;
                txtDiaChi.Text = _dangSua.DiaChi;
                txtDienThoai.Text = _dangSua.DienThoai;
                numSoNhanKhau.Value = Math.Max(1, _dangSua.SoNhanKhau);
                numChiSoBanDau.Value = Math.Max(0, _dangSua.ChiSoBanDau);
                dtpNgayDangKy.Value = _dangSua.NgayDangKy.Date < dtpNgayDangKy.MinDate
                    ? dtpNgayDangKy.MinDate : _dangSua.NgayDangKy.Date;
                chkDangSuDung.Checked = _dangSua.DangSuDung;
                ChonTrongDanhSach(cboTuyen, _dangSua.MaTuyen);
                ChonTrongDanhSach(cboDoiTuong, _dangSua.MaDoiTuong);
                numChiSoBanDau.Enabled = _dangSua.SoHoaDon == 0;
            }
            else
            {
                Text = "Thêm khách hàng";
                dtpNgayDangKy.Value = DateTime.Today;
                chkDangSuDung.Checked = true;
            }
        }

        private void HopThoaiKhachHang_Shown(object sender, EventArgs e)
        {
            if (txtMaDanhBo.CanFocus) txtMaDanhBo.Focus();
        }

        private void NapOLoc()
        {
            try
            {
                cboTuyen.Items.Clear();
                foreach (TuyenDoc t in _quyTacNhanSu.TraCuuTuyen(true)) cboTuyen.Items.Add(t);
                if (cboTuyen.Items.Count > 0) cboTuyen.SelectedIndex = 0;

                cboDoiTuong.Items.Clear();
                foreach (DoiTuong d in _quyTacGia.TraCuuDoiTuong(true)) cboDoiTuong.Items.Add(d);
                if (cboDoiTuong.Items.Count > 0) cboDoiTuong.SelectedIndex = 0;
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private static void ChonTrongDanhSach(ComboBox cbo, int ma)
        {
            foreach (object o in cbo.Items)
            {
                var t = o as TuyenDoc;
                if (t != null && t.MaTuyen == ma) { cbo.SelectedItem = o; return; }
                var d = o as DoiTuong;
                if (d != null && d.MaDoiTuong == ma) { cbo.SelectedItem = o; return; }
            }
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
            var k = _dangSua ?? new KhachHang();
            k.MaDanhBo = txtMaDanhBo.Text.Trim();
            k.HoTen = txtHoTen.Text.Trim();
            k.SoGiayTo = txtSoGiayTo.Text.Trim();
            k.DiaChi = txtDiaChi.Text.Trim();
            k.DienThoai = txtDienThoai.Text.Trim();
            k.SoNhanKhau = (int)numSoNhanKhau.Value;
            k.ChiSoBanDau = (int)numChiSoBanDau.Value;
            k.NgayDangKy = dtpNgayDangKy.Value.Date;
            k.DangSuDung = chkDangSuDung.Checked;
            var t = cboTuyen.SelectedItem as TuyenDoc;
            k.MaTuyen = t == null ? 0 : t.MaTuyen;
            var d = cboDoiTuong.SelectedItem as DoiTuong;
            k.MaDoiTuong = d == null ? 0 : d.MaDoiTuong;

            try
            {
                if (_dangSua == null) _quyTac.Them(k);
                else _quyTac.Sua(k);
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
