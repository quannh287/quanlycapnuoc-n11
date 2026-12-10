using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Danh mục đối tượng sử dụng nước.</summary>
    public partial class CuaSoDoiTuong : Form
    {
        private readonly DieuLeGiaNuoc _quyTac = new DieuLeGiaNuoc();
        private readonly BindingSource _nguon = new BindingSource();

        public CuaSoDoiTuong()
        {
            InitializeComponent();
            ThietLapGiaoDien();

            Load += CuaSoDoiTuong_Load;
        }

        /// <summary>
        /// Những thiết lập không thể đặt trong Designer: thuộc tính
        /// AutoGenerateColumns bị ẩn khỏi bảng Properties, và các kiểu ô
        /// (DefaultCellStyle, AlternatingRowsDefaultCellStyle...) là thuộc
        /// tính lồng nhau khiến bộ sinh mã của Designer hiểu sai. Designer sẽ
        /// xóa các dòng này mỗi lần sinh lại tệp .Designer.cs nên phải đặt ở
        /// đây, chạy lúc khởi tạo cửa sổ.
        /// </summary>
        private void ThietLapGiaoDien()
        {
            luoi.AutoGenerateColumns = false;
            luoi.DataSource = _nguon;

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

            colTheoNhanKhau.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colThueSuat.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPhiBVMT.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoBac.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoKhachHang.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Đưa tiêu điểm vào lưới khi cửa sổ đã hiện ra. Gọi Focus() trong
            // Load không ăn vì lúc ấy cửa sổ chưa hiện nên CanFocus còn false.
            Shown += (s, e) => { if (luoi.CanFocus) luoi.Focus(); };

            // Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
            // Gắn vào cả Load lẫn Shown vì phép nhân kích thước theo phông
            // chạy sau khi Load xong.
            Load += (s, e) => CanhGiuaManHinh();
            Shown += (s, e) => CanhGiuaManHinh();
        }

        private void CanhGiuaManHinh()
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

        private void CuaSoDoiTuong_Load(object sender, EventArgs e)
        {
            NapOLoc();
            TaiDanhSach();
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
                bool? loc = chkChiApDung.Checked ? (bool?)true : null;
                List<DoiTuong> ds = _quyTac.TraCuuDoiTuong(loc);
                _nguon.DataSource = ds;
                _nguon.ResetBindings(false);
                lblSoDong.Text = ds.Count + " đối tượng sử dụng";
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private DoiTuong DangChon
        {
            get
            {
                if (luoi.CurrentRow == null) return null;
                return luoi.CurrentRow.DataBoundItem as DoiTuong;
            }
        }

        private void Them()
        {
            using (var ht = new HopThoaiDoiTuong(null))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Sua()
        {
            DoiTuong m = DangChon;
            if (m == null) { BaoLoi("Hãy chọn một dòng."); return; }

            using (var ht = new HopThoaiDoiTuong(m))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Xoa()
        {
            DoiTuong m = DangChon;
            if (m == null) { BaoLoi("Hãy chọn một dòng."); return; }
            if (!XacNhan("Xóa đối tượng " + m.TenDoiTuong + "?")) return;

            try
            {
                _quyTac.XoaDoiTuong(m.MaDoiTuong);
                TaiDanhSach();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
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

        private void Luoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Sua();
        }

        private void ChkChiApDung_CheckedChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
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
        /// Lỗi điều lệ thì hiện nguyên câu vì câu đó viết sẵn bằng tiếng Việt
        /// cho người dùng đọc. Lỗi khác là lỗi kỹ thuật, hiện kèm lời nhắc gọi
        /// người quản trị chứ không ném nguyên vết cho người dùng đọc.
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
