using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>
    /// Màn hình đăng nhập.
    ///
    /// Bố cục: một dải chàm chạy dọc sát mép trái, biểu mẫu căn trái trên nền
    /// trắng ngà. Không dùng thẻ nổi ở giữa như phần mềm quản trị thường thấy.
    /// </summary>
    public partial class CuaSoDangNhap : Form
    {
        private readonly DieuLeNhanSu _quyTac = new DieuLeNhanSu();

        public CuaSoDangNhap()
        {
            InitializeComponent();
            ThietLapGiaoDien();
        }

        /// <summary>
        /// Những việc không đặt được trong Designer: canh giữa màn hình và đặt
        /// tiêu điểm sau khi cửa sổ đã hiện ra. Designer sẽ xóa đi mọi lần sinh
        /// lại file .Designer.cs nếu đặt ở đó.
        /// </summary>
        private void ThietLapGiaoDien()
        {
            this.Load += (s, e) => CanhGiuaManHinh();
            this.Shown += (s, e) => CanhGiuaManHinh();
            this.Shown += (s, e) =>
            {
                if (txtTenDangNhap.CanFocus) txtTenDangNhap.Focus();
            };
        }

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
        ///
        /// Kích thước ghi trong Designer tính theo phông chuẩn, đến lúc chạy còn
        /// bị AutoScaleMode nhân lên theo phông và độ phóng của máy. Máy để
        /// phóng to 125% hoặc màn hình nhỏ là cửa sổ cao hơn màn hình, phần đáy
        /// tụt xuống dưới mép dưới.
        /// </summary>
        private void CanhGiuaManHinh()
        {
            if (this.WindowState != FormWindowState.Normal) return;

            Rectangle vung = Screen.FromControl(this).WorkingArea;
            int rong = Math.Min(this.Width, vung.Width);
            int cao = Math.Min(this.Height, vung.Height);
            if (rong == this.Width && cao == this.Height) return;

            if (this.MinimumSize.Width > rong || this.MinimumSize.Height > cao)
                this.MinimumSize = new Size(Math.Min(this.MinimumSize.Width, rong),
                                             Math.Min(this.MinimumSize.Height, cao));

            this.Size = new Size(rong, cao);
            this.Location = new Point(vung.X + (vung.Width - rong) / 2,
                                       vung.Y + (vung.Height - cao) / 2);
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            Vao();
        }

        private void BtnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Vao()
        {
            try
            {
                NhanVien nv = _quyTac.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                if (nv == null) return;

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
                txtMatKhau.Clear();
            }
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
                MessageBox.Show(le.Message, "Chưa thực hiện được", MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                if (!string.IsNullOrEmpty(le.TenO))
                {
                    Control[] tim = this.Controls.Find(le.TenO, true);
                    if (tim.Length > 0 && tim[0].CanFocus) tim[0].Focus();
                }
                return;
            }

            var sql = loi as System.Data.SqlClient.SqlException;
            if (sql != null && sql.Number >= 61000 && sql.Number < 62000)
            {
                MessageBox.Show(sql.Message, "Chưa thực hiện được", MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Có lỗi kỹ thuật, hãy báo người quản trị." +
                            Environment.NewLine + Environment.NewLine + loi.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
