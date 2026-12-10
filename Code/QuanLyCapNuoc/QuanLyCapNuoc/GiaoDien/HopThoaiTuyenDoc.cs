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
                HienThiLoi.Hien(this, loi);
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
