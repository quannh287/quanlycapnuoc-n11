using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>Danh mục tuyến đọc số.</summary>
    public partial class CuaSoTuyenDoc : Form
    {
        // Màu và phông dùng trong hàm nay deu lay dung gia tri KieuHien dinh
        // nghia, chi la chep thang vao day vi KieuHien khong con dung trong
        // man hinh nay nua.
        private static readonly Color MAU_CHAM = Color.FromArgb(0x1F, 0x3A, 0x5F);
        private static readonly Color MAU_VIEN = Color.FromArgb(0xD5, 0xDA, 0xE0);
        private static readonly Color MAU_NEN_LUOI = Color.White;
        private static readonly Color MAU_NEN_XEN_KE = Color.FromArgb(0xF4, 0xF8, 0xF8);
        private static readonly Color MAU_NEN_CHON = Color.FromArgb(0xDD, 0xEE, 0xED);
        private static readonly Color MAU_CHU_CHINH = Color.FromArgb(0x1C, 0x22, 0x2B);
        private static readonly Font PHONG_THUONG = new Font("Segoe UI", 9.75f);
        private static readonly Font PHONG_DAM = new Font("Segoe UI Semibold", 9.75f);

        private readonly DieuLeNhanSu _quyTac = new DieuLeNhanSu();
        private readonly BindingSource _nguon = new BindingSource();

        public CuaSoTuyenDoc()
        {
            InitializeComponent();
            ThietLapGiaoDien();
        }

        /// <summary>
        /// Những việc không thể đặt trong Designer: thuộc tính bị ẩn khỏi
        /// panel Properties (AutoGenerateColumns), hay gán lồng vào kiểu
        /// DataGridViewCellStyle/RowTemplate - Designer sẽ xóa đi mỗi lần
        /// sinh lại tệp .Designer.cs nếu đặt ở đó.
        /// </summary>
        private void ThietLapGiaoDien()
        {
            luoi.AutoGenerateColumns = false;
            luoi.AllowUserToAddRows = false;
            luoi.AllowUserToDeleteRows = false;
            luoi.AllowUserToResizeRows = false;
            luoi.ReadOnly = true;
            luoi.MultiSelect = false;
            luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            luoi.BorderStyle = BorderStyle.None;
            luoi.BackgroundColor = MAU_NEN_LUOI;
            luoi.EnableHeadersVisualStyles = false;
            luoi.GridColor = MAU_VIEN;
            luoi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            luoi.ColumnHeadersHeight = 36;
            luoi.ColumnHeadersDefaultCellStyle.BackColor = MAU_CHAM;
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.Font = PHONG_DAM;
            luoi.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.ColumnHeadersDefaultCellStyle.SelectionBackColor = MAU_CHAM;
            luoi.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            // Hàng tiêu đề cao cố định nên chỉ vừa một dòng chữ; cấm xuống dòng
            // để tiêu đề dài thì thu gọn bằng dấu ba chấm chứ không cụt chân chữ.
            luoi.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            luoi.RowTemplate.Height = 30;
            luoi.DefaultCellStyle.Font = PHONG_THUONG;
            luoi.DefaultCellStyle.ForeColor = MAU_CHU_CHINH;
            luoi.DefaultCellStyle.BackColor = MAU_NEN_LUOI;
            luoi.DefaultCellStyle.SelectionBackColor = MAU_NEN_CHON;
            luoi.DefaultCellStyle.SelectionForeColor = MAU_CHU_CHINH;
            luoi.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.AlternatingRowsDefaultCellStyle.BackColor = MAU_NEN_XEN_KE;

            colSoKhachHang.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colTinhTrangChu.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            luoi.DataSource = _nguon;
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

        private void CuaSoTuyenDoc_Load(object sender, EventArgs e)
        {
            CanGiuaManHinh();
            NapOLoc();
            TaiDanhSach();
        }

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa, và
        /// đặt tiêu điểm vào lưới.
        ///
        /// Kích thước ghi trong Designer tính theo phông chuẩn, đến lúc chạy còn
        /// bị AutoScaleMode nhân lên theo phông và độ phóng của máy. Máy để
        /// phóng to 125% hoặc màn hình nhỏ là cửa sổ cao hơn màn hình, phần đáy
        /// tụt xuống dưới mép dưới - nên phải co lại và căn giữa ở đây.
        /// </summary>
        private void CanGiuaManHinh()
        {
            if (WindowState != FormWindowState.Normal) return;

            Rectangle vung = Screen.FromControl(this).WorkingArea;
            int rong = Math.Min(Width, vung.Width);
            int cao = Math.Min(Height, vung.Height);
            if (rong != Width || cao != Height)
            {
                Size = new Size(rong, cao);
                Location = new Point(vung.X + (vung.Width - rong) / 2,
                                     vung.Y + (vung.Height - cao) / 2);
            }

            if (luoi.CanFocus) luoi.Focus();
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
                bool? loc = chkChiHoatDong.Checked ? (bool?)true : null;
                List<TuyenDoc> ds = _quyTac.TraCuuTuyen(loc);
                _nguon.DataSource = ds;
                _nguon.ResetBindings(false);
                lblSoDong.Text = ds.Count + " tuyến đọc";
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private TuyenDoc DangChon
        {
            get
            {
                if (luoi.CurrentRow == null) return null;
                return luoi.CurrentRow.DataBoundItem as TuyenDoc;
            }
        }

        private void BtnThem_Click(object sender, EventArgs e) { Them(); }
        private void BtnSua_Click(object sender, EventArgs e) { Sua(); }
        private void BtnXoa_Click(object sender, EventArgs e) { Xoa(); }
        private void BtnDong_Click(object sender, EventArgs e) { Close(); }

        private void ChkChiHoatDong_CheckedChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void Luoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Sua();
        }

        private void Them()
        {
            using (var ht = new HopThoaiTuyenDoc(null))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Sua()
        {
            TuyenDoc m = DangChon;
            if (m == null) { BaoLoi("Hãy chọn một dòng."); return; }

            using (var ht = new HopThoaiTuyenDoc(m))
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            TaiDanhSach();
        }

        private void Xoa()
        {
            TuyenDoc m = DangChon;
            if (m == null) { BaoLoi("Hãy chọn một dòng."); return; }
            if (!XacNhan("Xóa tuyến đọc " + m.TenTuyen + "?")) return;

            try
            {
                _quyTac.XoaTuyen(m.MaTuyen);
                TaiDanhSach();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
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
                // Lỗi do chính các thủ tục trong cơ sở dữ liệu ném ra, câu chữ đã
                // viết sẵn cho người dùng nên hiện nguyên.
                BaoLoi(sql.Message);
                return;
            }

            MessageBox.Show("Có lỗi kỹ thuật, hãy báo người quản trị." +
                            Environment.NewLine + Environment.NewLine + loi.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
