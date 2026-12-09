using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>
    /// Ghi chỉ số nước cho một kỳ: nửa trên là khách chưa ghi, nửa dưới là
    /// khách đã ghi trong kỳ này (sửa hoặc xóa được, trừ khi đã có hóa đơn).
    /// </summary>
    public partial class CuaSoGhiChiSo : Form
    {
        private const string MOI_TUYEN = "— Tất cả tuyến —";

        private readonly DieuLeGhiSo _quyTac = new DieuLeGhiSo();
        private readonly DieuLeNhanSu _quyTacNhanSu = new DieuLeNhanSu();
        private readonly KyGhi _ky;
        private readonly BindingSource _nguonCanGhi = new BindingSource();
        private readonly BindingSource _nguonDaGhi = new BindingSource();

        private ChiSo _dangSuaChiSo;

        public CuaSoGhiChiSo(KyGhi ky)
        {
            _ky = ky;
            InitializeComponent();
            ThietLapGiaoDien();

            Text = "Ghi chỉ số nước - " + ky.TenKy;
        }

        /// <summary>
        /// Những phần không đặt được trong Designer: property nằm khuất khỏi
        /// panel Properties (như AutoGenerateColumns), hoặc là property lồng
        /// trên DataGridViewCellStyle/DataGridViewRow mà Designer không sinh
        /// lại code cho được. Designer sẽ xóa đi mỗi lần sinh lại file
        /// .Designer.cs, nên phải đặt ở đây, chạy lúc cửa sổ khởi tạo.
        /// </summary>
        private void ThietLapGiaoDien()
        {
            luoiCanGhi.AutoGenerateColumns = false;
            luoiDaGhi.AutoGenerateColumns = false;

            KeLuoi(luoiCanGhi);
            KeLuoi(luoiDaGhi);

            colCanGhiChiSoCu.DefaultCellStyle.Format = "#,##0";
            colCanGhiChiSoCu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCanGhiTieuThuTBChu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colDaGhiNgayGhi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDaGhiChiSoCu.DefaultCellStyle.Format = "#,##0";
            colDaGhiChiSoCu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDaGhiChiSoMoi.DefaultCellStyle.Format = "#,##0";
            colDaGhiChiSoMoi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDaGhiTieuThu.DefaultCellStyle.Format = "#,##0";
            colDaGhiTieuThu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            luoiCanGhi.DataSource = _nguonCanGhi;
            luoiDaGhi.DataSource = _nguonDaGhi;
        }

        /// <summary>Dáng lưới dùng chung cho cả hai bảng của cửa sổ này.</summary>
        private static void KeLuoi(DataGridView luoi)
        {
            luoi.AllowUserToAddRows = false;
            luoi.AllowUserToDeleteRows = false;
            luoi.AllowUserToResizeRows = false;
            luoi.ReadOnly = true;
            luoi.MultiSelect = false;
            luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            luoi.BorderStyle = BorderStyle.None;
            luoi.BackgroundColor = Color.White;
            luoi.EnableHeadersVisualStyles = false;
            luoi.RowHeadersVisible = false;
            luoi.GridColor = Color.FromArgb(0xD5, 0xDA, 0xE0);
            luoi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            luoi.ColumnHeadersHeight = 36;
            luoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            luoi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0x1F, 0x3A, 0x5F);
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75f);
            luoi.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0x1F, 0x3A, 0x5F);
            luoi.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            luoi.RowTemplate.Height = 30;
            luoi.DefaultCellStyle.Font = new Font("Segoe UI", 9.75f);
            luoi.DefaultCellStyle.ForeColor = Color.FromArgb(0x1C, 0x22, 0x2B);
            luoi.DefaultCellStyle.BackColor = Color.White;
            luoi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xDD, 0xEE, 0xED);
            luoi.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0x1C, 0x22, 0x2B);
            luoi.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(0xF4, 0xF8, 0xF8);
        }

        private void CuaSoGhiChiSo_Load(object sender, EventArgs e)
        {
            ThuChoVuaManHinh();
            NapTuyen();
            TaiDanhSach();
        }

        private void CuaSoGhiChiSo_Shown(object sender, EventArgs e)
        {
            ThuChoVuaManHinh();
        }

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
        ///
        /// Kích thước ghi trong Designer tính theo phông chuẩn, đến lúc chạy còn
        /// bị AutoScaleMode.Font nhân lên theo phông và độ phóng của máy. Máy để
        /// phóng to 125% hoặc màn hình 1366x768 là cửa sổ cao hơn màn hình, phần
        /// đáy tụt xuống dưới mép dưới.
        ///
        /// Gọi ở cả Load lẫn Shown: riêng Load thì chưa đủ, vì phép nhân kích
        /// thước chạy sau khi Load xong, lúc đó đo được vẫn là cỡ chưa nhân.
        /// </summary>
        private void ThuChoVuaManHinh()
        {
            if (WindowState != FormWindowState.Normal) return;

            Rectangle vung = Screen.FromControl(this).WorkingArea;
            int rong = Math.Min(Width, vung.Width);
            int cao = Math.Min(Height, vung.Height);
            if (rong == Width && cao == Height) return;

            if (MinimumSize.Width > rong || MinimumSize.Height > cao)
                MinimumSize = new Size(Math.Min(MinimumSize.Width, rong),
                                       Math.Min(MinimumSize.Height, cao));

            Size = new Size(rong, cao);
            Location = new Point(vung.X + (vung.Width - rong) / 2,
                                  vung.Y + (vung.Height - cao) / 2);
        }

        private void NapTuyen()
        {
            try
            {
                cboTuyen.Items.Clear();
                cboTuyen.Items.Add(MOI_TUYEN);
                foreach (TuyenDoc t in _quyTacNhanSu.TraCuuTuyen(true)) cboTuyen.Items.Add(t);
                cboTuyen.SelectedIndex = 0;
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private int? MaTuyen
        {
            get { var t = cboTuyen.SelectedItem as TuyenDoc; return t == null ? (int?)null : t.MaTuyen; }
        }

        private void CboTuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            try
            {
                List<KhachCanGhi> canGhi = _quyTac.DanhSachCanGhi(_ky.MaKy, MaTuyen);
                _nguonCanGhi.DataSource = canGhi;
                _nguonCanGhi.ResetBindings(false);

                List<ChiSo> daGhi = _quyTac.TraCuuChiSo(_ky.MaKy, MaTuyen, null);
                _nguonDaGhi.DataSource = daGhi;
                _nguonDaGhi.ResetBindings(false);

                XoaFormNhap();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void LuoiCanGhi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ChonKhachCanGhi();
        }

        private void LuoiDaGhi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ChonChiSoDaGhi();
        }

        private void ChonKhachCanGhi()
        {
            var k = luoiCanGhi.CurrentRow == null ? null : luoiCanGhi.CurrentRow.DataBoundItem as KhachCanGhi;
            if (k == null) return;

            _dangSuaChiSo = null;
            lblChiSoCu.Text = "Khách " + k.MaDanhBo + " - " + k.HoTen
                + "   -   chỉ số cũ:  " + k.ChiSoCu.ToString("#,##0");
            numChiSoMoi.Minimum = k.ChiSoCu;
            numChiSoMoi.Value = k.ChiSoCu;
            dtpNgayGhi.Value = DateTime.Today;
            txtGhiChu.Clear();
            btnGhi.Text = "Ghi chỉ số";
            btnXoaChiSo.Enabled = false;
        }

        private void ChonChiSoDaGhi()
        {
            var c = luoiDaGhi.CurrentRow == null ? null : luoiDaGhi.CurrentRow.DataBoundItem as ChiSo;
            if (c == null) return;

            _dangSuaChiSo = c;
            lblChiSoCu.Text = "Khách " + c.MaDanhBo + " - " + c.TenKhachHang
                + "   -   chỉ số cũ:  " + c.ChiSoCu.ToString("#,##0")
                + (c.DaCoHoaDon ? "   (đã có hóa đơn " + c.SoHoaDon + ")" : "");
            numChiSoMoi.Minimum = c.ChiSoCu;
            numChiSoMoi.Value = Math.Max(c.ChiSoCu, c.ChiSoMoi);
            dtpNgayGhi.Value = c.NgayGhi.Date;
            txtGhiChu.Text = c.GhiChu;
            btnGhi.Text = "Lưu sửa";
            btnXoaChiSo.Enabled = true;
        }

        private void XoaFormNhap()
        {
            _dangSuaChiSo = null;
            lblChiSoCu.Text = "Chọn một khách ở bảng trên (chưa ghi) hoặc bảng dưới (đã ghi) để bắt đầu.";
            numChiSoMoi.Minimum = 0;
            numChiSoMoi.Value = 0;
            dtpNgayGhi.Value = DateTime.Today;
            txtGhiChu.Clear();
            btnGhi.Text = "Ghi chỉ số";
            btnXoaChiSo.Enabled = false;
        }

        private void BtnGhi_Click(object sender, EventArgs e)
        {
            Ghi();
        }

        private void Ghi()
        {
            try
            {
                if (_dangSuaChiSo != null)
                {
                    _quyTac.SuaChiSo(_dangSuaChiSo, dtpNgayGhi.Value.Date,
                        (int)numChiSoMoi.Value, txtGhiChu.Text);
                }
                else
                {
                    var k = luoiCanGhi.CurrentRow == null ? null : luoiCanGhi.CurrentRow.DataBoundItem as KhachCanGhi;
                    if (k == null) { BaoLoi("Hãy chọn một khách hàng ở bảng trên."); return; }
                    _quyTac.Ghi(_ky, k, dtpNgayGhi.Value.Date,
                        (int)numChiSoMoi.Value, txtGhiChu.Text);
                }
                TaiDanhSach();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void BtnXoaChiSo_Click(object sender, EventArgs e)
        {
            XoaChiSo();
        }

        private void XoaChiSo()
        {
            if (_dangSuaChiSo == null) return;
            if (!XacNhan("Xóa bản ghi chỉ số của " + _dangSuaChiSo.TenKhachHang + "?")) return;

            try
            {
                _quyTac.XoaChiSo(_dangSuaChiSo);
                TaiDanhSach();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static void BaoLoi(string thongBao)
        {
            MessageBox.Show(thongBao, "Chưa thực hiện được", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
        }

        private static bool XacNhan(string cauHoi)
        {
            return MessageBox.Show(cauHoi, "Xác nhận", MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question,
                                   MessageBoxDefaultButton.Button2) == DialogResult.Yes;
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
