using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Hồ sơ khách hàng dùng nước.</summary>
    public partial class CuaSoKhachHang : Form
    {
        private const string MOI_TUYEN = "— Tất cả tuyến —";
        private const string MOI_DOI_TUONG = "— Tất cả đối tượng —";

        private readonly DieuLeKhachHang _quyTac = new DieuLeKhachHang();
        private readonly DieuLeNhanSu _quyTacNhanSu = new DieuLeNhanSu();
        private readonly DieuLeGiaNuoc _quyTacGia = new DieuLeGiaNuoc();
        private readonly BindingSource _nguon = new BindingSource();

        public CuaSoKhachHang()
        {
            InitializeComponent();
            ThietLapGiaoDien();
        }

        /// <summary>
        /// Những việc dựng giao diện không thể đặt trong Designer: thuộc tính
        /// bị ẩn khỏi bảng Properties (AutoGenerateColumns), hoặc là gán lồng
        /// vào kiểu DataGridViewCellStyle/RowTemplate - Designer sẽ xóa các
        /// dòng này đi mỗi lần sinh lại tệp .Designer.cs nếu để trong đó.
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
            // Hàng tiêu đề cao cố định nên chỉ vừa một dòng chữ; cấm xuống dòng
            // để tiêu đề dài thì thu gọn bằng dấu ba chấm chứ không cụt chân chữ.
            luoi.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            luoi.RowTemplate.Height = 30;
            luoi.DefaultCellStyle.Font = new Font("Segoe UI", 9.75f);
            luoi.DefaultCellStyle.ForeColor = Color.FromArgb(0x1C, 0x22, 0x2B);
            luoi.DefaultCellStyle.BackColor = Color.White;
            luoi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xDD, 0xEE, 0xED);
            luoi.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0x1C, 0x22, 0x2B);
            luoi.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(0xF4, 0xF8, 0xF8);

            colSoNhanKhau.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTieuThuTB.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colConNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colConNo.DefaultCellStyle.Format = "#,##0";

            luoi.DataSource = _nguon;
        }

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
        ///
        /// Kích thước ghi trong Designer tính theo phông chuẩn, đến lúc chạy còn
        /// bị AutoScaleMode.Font nhân lên theo phông và độ phóng của máy. Máy để
        /// phóng to 125% hoặc màn hình 1366x768 là cửa sổ cao hơn màn hình, phần
        /// đáy tụt xuống dưới mép dưới.
        ///
        /// Gắn vào cả Load lẫn Shown: riêng Load thì chưa đủ, vì phép nhân kích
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

        private void CuaSoKhachHang_Load(object sender, EventArgs e)
        {
            ThuChoVuaManHinh();
            NapOLoc();
            TaiDanhSach();
        }

        /// <summary>
        /// Đặt tiêu điểm vào ô tìm kiếm khi cửa sổ đã hiện ra.
        ///
        /// Gọi Focus() trong Load thì không ăn: lúc ấy cửa sổ chưa hiện nên
        /// CanFocus còn false, rồi WinForms lại tự đưa tiêu điểm về ô đầu tiên
        /// trong thứ tự Tab. Hậu quả là Enter và Delete chết cứng cho tới khi
        /// người dùng bấm chuột vào lưới.
        /// </summary>
        private void CuaSoKhachHang_Shown(object sender, EventArgs e)
        {
            ThuChoVuaManHinh();
            if (txtTim.CanFocus) txtTim.Focus();
        }

        protected override bool ProcessCmdKey(ref Message m, Keys phim)
        {
            if (phim == Keys.Insert) { Them(); return true; }
            if (phim == (Keys.Control | Keys.F)) { txtTim.Focus(); txtTim.SelectAll(); return true; }
            if (txtTim.Focused && phim == Keys.Enter && luoi.Rows.Count > 0)
            {
                luoi.Focus();
                return true;
            }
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
                cboTuyen.Items.Clear();
                cboTuyen.Items.Add(MOI_TUYEN);
                foreach (TuyenDoc t in _quyTacNhanSu.TraCuuTuyen(null)) cboTuyen.Items.Add(t);
                cboTuyen.SelectedIndex = 0;

                cboDoiTuong.Items.Clear();
                cboDoiTuong.Items.Add(MOI_DOI_TUONG);
                foreach (DoiTuong d in _quyTacGia.TraCuuDoiTuong(null)) cboDoiTuong.Items.Add(d);
                cboDoiTuong.SelectedIndex = 0;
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

        private int? MaDoiTuong
        {
            get { var d = cboDoiTuong.SelectedItem as DoiTuong; return d == null ? (int?)null : d.MaDoiTuong; }
        }

        private void TaiDanhSach()
        {
            try
            {
                List<KhachHang> ds = _quyTac.TraCuu(txtTim.Text, MaTuyen, MaDoiTuong, null);
                _nguon.DataSource = ds;
                _nguon.ResetBindings(false);
                lblSoDong.Text = ds.Count + " khách hàng";
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private KhachHang DangChon
        {
            get
            {
                if (luoi.CurrentRow == null) return null;
                return luoi.CurrentRow.DataBoundItem as KhachHang;
            }
        }

        private void TxtTim_TextChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void CboLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void Luoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Sua();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            Them();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            Sua();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            Xoa();
        }

        private void BtnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Them()
        {
            using (var ht = new HopThoaiKhachHang(null))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Sua()
        {
            KhachHang k = DangChon;
            if (k == null) { BaoLoi("Hãy chọn một khách hàng."); return; }

            using (var ht = new HopThoaiKhachHang(k))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Xoa()
        {
            KhachHang k = DangChon;
            if (k == null) { BaoLoi("Hãy chọn một khách hàng."); return; }
            if (!XacNhan("Xóa khách hàng " + k.MaDanhBo + " - " + k.HoTen + "?")) return;

            try
            {
                _quyTac.Xoa(k.MaKH);
                TaiDanhSach();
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
