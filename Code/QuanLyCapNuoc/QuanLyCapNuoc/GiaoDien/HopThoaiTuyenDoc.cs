using System;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Thêm hoặc sửa một tuyến đọc số.</summary>
    public partial class HopThoaiTuyenDoc : Form
    {
        private const string CHUA_PHAN_CONG = "— Chưa phân công —";

        private readonly DieuLeNhanSu _quyTac = new DieuLeNhanSu();
        private readonly TuyenDoc _dangSua;

        public HopThoaiTuyenDoc(TuyenDoc sua)
        {
            _dangSua = sua;
            InitializeComponent();
            NapNhanVien();

            if (_dangSua != null)
            {
                Text = "Sửa tuyến đọc số";
                txtTenTuyen.Text = _dangSua.TenTuyen;
                txtKhuVuc.Text = _dangSua.KhuVuc;
                chkConHoatDong.Checked = _dangSua.ConHoatDong;
                ChonNhanVien(_dangSua.MaNV);
            }
            else
            {
                Text = "Thêm tuyến đọc số";
                chkConHoatDong.Checked = true;
                cboNhanVien.SelectedIndex = 0;
            }
        }

        private void HopThoaiTuyenDoc_Shown(object sender, EventArgs e)
        {
            if (txtTenTuyen.CanFocus) txtTenTuyen.Focus();
        }

        private void NapNhanVien()
        {
            cboNhanVien.Items.Clear();
            cboNhanVien.Items.Add(CHUA_PHAN_CONG);
            try
            {
                foreach (NhanVien n in _quyTac.TraCuu(null, true))
                    if (n.VaiTro == NhanVien.GHI_SO) cboNhanVien.Items.Add(n);
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void ChonNhanVien(int? maNV)
        {
            if (maNV == null) { cboNhanVien.SelectedIndex = 0; return; }
            foreach (object o in cboNhanVien.Items)
            {
                var n = o as NhanVien;
                if (n != null && n.MaNV == maNV.Value) { cboNhanVien.SelectedItem = o; return; }
            }
            cboNhanVien.SelectedIndex = 0;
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
            var t = _dangSua ?? new TuyenDoc();
            t.TenTuyen = txtTenTuyen.Text.Trim();
            t.KhuVuc = txtKhuVuc.Text.Trim();
            t.ConHoatDong = chkConHoatDong.Checked;
            var n = cboNhanVien.SelectedItem as NhanVien;
            t.MaNV = n == null ? (int?)null : n.MaNV;

            try
            {
                if (_dangSua == null) _quyTac.ThemTuyen(t);
                else _quyTac.SuaTuyen(t);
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
