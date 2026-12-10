using System;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Thêm hoặc sửa một bậc trong biểu giá nước.</summary>
    public partial class HopThoaiBacGia : Form
    {
        private readonly DieuLeGiaNuoc _quyTac = new DieuLeGiaNuoc();
        private readonly BacGia _dangSua;

        public HopThoaiBacGia(BacGia sua, DoiTuong macDinh)
        {
            _dangSua = sua;
            InitializeComponent();
            NapDoiTuong();

            numDenM3.Enabled = !chkKhongGioiHan.Checked;

            if (_dangSua != null)
            {
                Text = "Sửa bậc giá";
                ChonDoiTuong(_dangSua.MaDoiTuong);
                cboDoiTuong.Enabled = false;
                dtpNgayHieuLuc.Value = _dangSua.NgayHieuLuc.Date;
                numBac.Value = Math.Max(1, _dangSua.Bac);
                numTuM3.Value = Math.Max(0, _dangSua.TuM3);
                if (_dangSua.DenM3 == null)
                {
                    chkKhongGioiHan.Checked = true;
                }
                else
                {
                    numDenM3.Value = Math.Max(0, _dangSua.DenM3.Value);
                    chkKhongGioiHan.Checked = false;
                }
                numDonGia.Value = Math.Max(0, _dangSua.DonGia);
                txtGhiChu.Text = _dangSua.GhiChu;
            }
            else
            {
                Text = "Thêm bậc giá";
                dtpNgayHieuLuc.Value = DateTime.Today;
                if (macDinh != null) ChonDoiTuong(macDinh.MaDoiTuong);
            }
        }

        private void HopThoaiBacGia_Shown(object sender, EventArgs e)
        {
            if (numBac.CanFocus) numBac.Focus();
        }

        private void ChkKhongGioiHan_CheckedChanged(object sender, EventArgs e)
        {
            numDenM3.Enabled = !chkKhongGioiHan.Checked;
        }

        private void NapDoiTuong()
        {
            try
            {
                cboDoiTuong.Items.Clear();
                foreach (DoiTuong d in _quyTac.TraCuuDoiTuong(true)) cboDoiTuong.Items.Add(d);
                if (cboDoiTuong.Items.Count > 0) cboDoiTuong.SelectedIndex = 0;
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void ChonDoiTuong(int ma)
        {
            foreach (object o in cboDoiTuong.Items)
            {
                var d = o as DoiTuong;
                if (d != null && d.MaDoiTuong == ma) { cboDoiTuong.SelectedItem = o; return; }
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
            var b = _dangSua ?? new BacGia();
            var d = cboDoiTuong.SelectedItem as DoiTuong;
            b.MaDoiTuong = d == null ? 0 : d.MaDoiTuong;
            b.NgayHieuLuc = dtpNgayHieuLuc.Value.Date;
            b.Bac = (int)numBac.Value;
            b.TuM3 = (int)numTuM3.Value;
            b.DenM3 = chkKhongGioiHan.Checked ? (int?)null : (int)numDenM3.Value;
            b.DonGia = numDonGia.Value;
            b.GhiChu = txtGhiChu.Text.Trim();

            try
            {
                if (_dangSua == null) _quyTac.ThemBac(b);
                else _quyTac.SuaBac(b);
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
