using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>
    /// Biểu giá nước theo bậc.
    ///
    /// Bên trái là các bậc giá, dòng nào đang áp dụng thì tô đậm. Bên phải là ô
    /// thử tính: gõ một mức tiêu thụ giả định vào là thấy ngay tiền nước chia ra
    /// từng bậc, kèm hạn mức đã nhân theo số nhân khẩu.
    /// </summary>
    public partial class CuaSoBieuGia : Form
    {
        private const string MOI_DOI_TUONG = "— Tất cả đối tượng —";

        // Cùng bảng màu với mọi cửa sổ khác trong chương trình.
        private static readonly Color MAU_CHAM = Color.FromArgb(0x1F, 0x3A, 0x5F);
        private static readonly Color MAU_CHU_CHINH = Color.FromArgb(0x1C, 0x22, 0x2B);
        private static readonly Color MAU_NEN_LUOI = Color.White;
        private static readonly Color MAU_NEN_XEN_KE = Color.FromArgb(0xF4, 0xF8, 0xF8);
        private static readonly Color MAU_NEN_CHON = Color.FromArgb(0xDD, 0xEE, 0xED);
        private static readonly Font PHONG_THUONG = new Font("Segoe UI", 9.75f);
        private static readonly Font PHONG_DAM = new Font("Segoe UI Semibold", 9.75f);

        private readonly DieuLeGiaNuoc _quyTac = new DieuLeGiaNuoc();
        private readonly BindingSource _nguon = new BindingSource();
        private readonly BindingSource _nguonThu = new BindingSource();

        public CuaSoBieuGia()
        {
            InitializeComponent();
            ThietLapGiaoDien();

            luoi.DataSource = _nguon;
            luoiThu.DataSource = _nguonThu;

            btnThem.Click += (s, e) => Them();
            btnSua.Click += (s, e) => Sua();
            btnXoa.Click += (s, e) => Xoa();
            btnDong.Click += (s, e) => Close();
            btnThuTinh.Click += (s, e) => ThuTinh();
            cboDoiTuong.SelectedIndexChanged += (s, e) => TaiDanhSach();
            chkHienHanh.CheckedChanged += (s, e) => TaiDanhSach();

            numTieuThu.Value = 25;
            numNhanKhau.Value = 4;

            Load += (s, e) => { NapDoiTuong(); TaiDanhSach(); };
            Load += (s, e) => CanhCuaVuaManHinh();
            Shown += (s, e) => CanhCuaVuaManHinh();
            Shown += (s, e) => { if (luoi.CanFocus) luoi.Focus(); };
        }

        /// <summary>
        /// Những thiết lập không thể đặt trong Designer: property bị ẩn khỏi
        /// panel Properties (AutoGenerateColumns) hoặc là chuỗi gán lồng vào
        /// kiểu DataGridViewCellStyle/RowTemplate - Designer sẽ xóa đi mỗi lần
        /// sinh lại tệp CuaSoBieuGia.Designer.cs nếu đặt trong InitializeComponent.
        /// </summary>
        private void ThietLapGiaoDien()
        {
            luoi.AutoGenerateColumns = false;
            luoiThu.AutoGenerateColumns = false;

            TrangTriLuoi(luoi);
            TrangTriLuoi(luoiThu);

            colHieuLucTu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colBac.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colMucDung.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGia.DefaultCellStyle.Format = "#,##0";
            colHienTrang.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            colMucDungThu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoM3.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSoM3.DefaultCellStyle.Format = "#,##0";
            colDonGiaThu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDonGiaThu.DefaultCellStyle.Format = "#,##0";
            colThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colThanhTien.DefaultCellStyle.Format = "#,##0";
        }

        /// <summary>Kiểu hàng/cột chung: tiêu đề chàm chữ trắng, hàng xen kẽ nhạt.</summary>
        private static void TrangTriLuoi(DataGridView luoi)
        {
            luoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            luoi.RowTemplate.Height = 30;

            luoi.ColumnHeadersDefaultCellStyle.BackColor = MAU_CHAM;
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.Font = PHONG_DAM;
            luoi.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.ColumnHeadersDefaultCellStyle.SelectionBackColor = MAU_CHAM;
            luoi.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            // Hàng tiêu đề cao cố định nên chỉ vừa một dòng chữ; cấm xuống dòng
            // để tiêu đề dài thì thu gọn bằng dấu ba chấm chứ không cụt chân chữ.
            luoi.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            luoi.DefaultCellStyle.Font = PHONG_THUONG;
            luoi.DefaultCellStyle.ForeColor = MAU_CHU_CHINH;
            luoi.DefaultCellStyle.BackColor = MAU_NEN_LUOI;
            luoi.DefaultCellStyle.SelectionBackColor = MAU_NEN_CHON;
            luoi.DefaultCellStyle.SelectionForeColor = MAU_CHU_CHINH;
            luoi.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.AlternatingRowsDefaultCellStyle.BackColor = MAU_NEN_XEN_KE;
        }

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
        ///
        /// Kích thước ghi trong Designer tính theo phông chuẩn, đến lúc chạy còn
        /// bị AutoScaleMode.Font nhân lên theo phông và độ phóng của máy. Gắn vào
        /// cả Load lẫn Shown: riêng Load thì chưa đủ, vì phép nhân kích thước
        /// chạy sau khi Load xong, lúc đó đo được vẫn là cỡ chưa nhân.
        /// </summary>
        private void CanhCuaVuaManHinh()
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

        /// <summary>Tô đậm dòng giá đang có hiệu lực.</summary>
        private void Luoi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = luoi.Rows[e.RowIndex].DataBoundItem as BacGia;
            if (dong == null || !dong.DangApDung) return;

            e.CellStyle.Font = PHONG_DAM;
            e.CellStyle.ForeColor = MAU_CHAM;
        }

        private void Luoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Sua();
        }

        protected override bool ProcessCmdKey(ref Message m, Keys phim)
        {
            if (phim == Keys.Insert) { Them(); return true; }
            if (phim == Keys.F5) { ThuTinh(); return true; }
            if (luoi.Focused)
            {
                if (phim == Keys.Enter) { Sua(); return true; }
                if (phim == Keys.Delete) { Xoa(); return true; }
            }
            return base.ProcessCmdKey(ref m, phim);
        }

        private void NapDoiTuong()
        {
            try
            {
                cboDoiTuong.Items.Clear();
                cboDoiTuong.Items.Add(MOI_DOI_TUONG);
                foreach (DoiTuong d in _quyTac.TraCuuDoiTuong(null)) cboDoiTuong.Items.Add(d);
                cboDoiTuong.SelectedIndex = cboDoiTuong.Items.Count > 1 ? 1 : 0;
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private DoiTuong DoiTuongDangChon { get { return cboDoiTuong.SelectedItem as DoiTuong; } }

        private void TaiDanhSach()
        {
            try
            {
                DoiTuong d = DoiTuongDangChon;
                List<BacGia> ds = _quyTac.TraCuuBieuGia(
                    d == null ? (int?)null : d.MaDoiTuong, chkHienHanh.Checked);
                _nguon.DataSource = ds;
                _nguon.ResetBindings(false);
                lblSoDong.Text = ds.Count + " bậc giá";

                numNhanKhau.Enabled = d != null && d.TheoNhanKhau;
                if (d != null && !d.TheoNhanKhau) numNhanKhau.Value = 1;
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private BacGia DangChon
        {
            get { return luoi.CurrentRow == null ? null : luoi.CurrentRow.DataBoundItem as BacGia; }
        }

        private void Them()
        {
            DoiTuong d = DoiTuongDangChon;
            using (var ht = new HopThoaiBacGia(null, d))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Sua()
        {
            BacGia b = DangChon;
            if (b == null) { BaoLoi("Hãy chọn một bậc giá."); return; }

            using (var ht = new HopThoaiBacGia(b, null))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Xoa()
        {
            BacGia b = DangChon;
            if (b == null) { BaoLoi("Hãy chọn một bậc giá."); return; }
            if (!XacNhan("Xóa bậc " + b.Bac + " của " + b.TenDoiTuong
                         + " áp dụng từ " + b.NgayHieuLucChu + "?")) return;

            try
            {
                _quyTac.XoaBac(b.MaBieu);
                TaiDanhSach();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void ThuTinh()
        {
            DoiTuong d = DoiTuongDangChon;
            if (d == null)
            {
                BaoLoi("Hãy chọn một đối tượng sử dụng để thử tính.");
                return;
            }

            try
            {
                List<DongTienNuoc> ds = _quyTac.ThuTinh(
                    d.MaDoiTuong, DateTime.Today,
                    (int)numTieuThu.Value, (int)numNhanKhau.Value);

                _nguonThu.DataSource = ds;
                _nguonThu.ResetBindings(false);

                decimal tien = ds.Sum(x => x.ThanhTien);
                decimal thue = Math.Round(tien * d.ThueSuat / 100m, 0);
                decimal phi = Math.Round(tien * d.TyLePhiBVMT / 100m, 0);

                lblTongThu.Text =
                    "Tiền nước " + DinhDangTien(tien)
                    + "   +   thuế " + DinhDangTien(thue)
                    + "   +   phí " + DinhDangTien(phi)
                    + Environment.NewLine
                    + "Tổng cộng:  " + DinhDangTien(tien + thue + phi);
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private static string DinhDangTien(decimal gt)
        {
            return gt.ToString("#,##0") + " đ";
        }

        private static void Bao(string thongBao)
        {
            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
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
