using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Danh mục nhân viên của công ty cấp nước.</summary>
    public partial class CuaSoNhanVien : Form
    {
        private readonly DieuLeNhanSu _quyTac = new DieuLeNhanSu();
        private readonly BindingSource _nguon = new BindingSource();

        public CuaSoNhanVien()
        {
            InitializeComponent();
            ThietLapGiaoDien();

            luoi.DataSource = _nguon;

            Load += CuaSoNhanVien_Load;
            Shown += CuaSoNhanVien_Shown;
        }

        /// <summary>
        /// Những việc không đặt được trong Designer: property bị ẩn khỏi panel
        /// Properties, hoặc Designer sẽ xóa đi mỗi lần sinh lại tệp Designer.cs.
        /// </summary>
        private void ThietLapGiaoDien()
        {
            luoi.AutoGenerateColumns = false;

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

            colNgayVaoLam.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTinhTrang.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
        ///
        /// Gắn vào cả Load lẫn Shown: riêng Load thì chưa đủ, vì phép nhân kích
        /// thước theo phông chạy sau khi Load xong, lúc đó đo được vẫn là cỡ
        /// chưa nhân.
        /// </summary>
        private void CuaSoNhanVien_Load(object sender, EventArgs e)
        {
            ThuChoVua();
            NapOLoc();
            TaiDanhSach();
        }

        private void CuaSoNhanVien_Shown(object sender, EventArgs e)
        {
            ThuChoVua();
            if (txtTim.CanFocus) txtTim.Focus();
        }

        private void ThuChoVua()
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

        protected override bool ProcessCmdKey(ref Message m, Keys phim)
        {
            if (phim == Keys.Insert) { Them(); return true; }
            if (luoi.Focused)
            {
                if (phim == Keys.Enter) { Sua(); return true; }
                if (phim == Keys.Delete) { Xoa(); return true; }
            }
            return base.ProcessCmdKey(ref m, phim);
        }

        private void NapOLoc()
        {
            try
            {

            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void TaiDanhSach()
        {
            try
            {
                bool? loc = chkConLamViec.Checked ? (bool?)true : null;
                List<NhanVien> ds = _quyTac.TraCuu(txtTim.Text, loc);
                _nguon.DataSource = ds;
                _nguon.ResetBindings(false);
                lblSoDong.Text = ds.Count + " nhân viên";
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private NhanVien DangChon
        {
            get
            {
                if (luoi.CurrentRow == null) return null;
                return luoi.CurrentRow.DataBoundItem as NhanVien;
            }
        }

        private void Them()
        {
            using (var ht = new HopThoaiNhanVien(null))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Sua()
        {
            NhanVien m = DangChon;
            if (m == null) { BaoLoi("Hãy chọn một dòng."); return; }

            using (var ht = new HopThoaiNhanVien(m))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Xoa()
        {
            NhanVien m = DangChon;
            if (m == null) { BaoLoi("Hãy chọn một dòng."); return; }
            if (!XacNhan("Xóa nhân viên " + m.HoTen + "?")) return;

            try
            {
                _quyTac.Xoa(m.MaNV);
                TaiDanhSach();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void BaoLoi(string thongBao)
        {
            MessageBox.Show(thongBao, "Chưa thực hiện được", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
        }

        private bool XacNhan(string cauHoi)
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
                if (!string.IsNullOrEmpty(le.TenO))
                {
                    Control[] tim = Controls.Find(le.TenO, true);
                    if (tim.Length > 0 && tim[0].CanFocus) tim[0].Focus();
                }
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

        private void btnThem_Click(object sender, EventArgs e)
        {
            Them();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            Sua();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            Xoa();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void luoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Sua();
        }

        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void chkConLamViec_CheckedChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }
    }
}
