using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using QuanLyCapNuoc.DieuLe;
using QuanLyCapNuoc.TruyCap;

namespace QuanLyCapNuoc.GiaoDien
{
    /// <summary>
    /// Hai mẫu báo cáo Crystal Reports của chương trình.
    ///
    /// Hai tệp .rpt nằm trong thư mục BaoCao cạnh tệp chạy. Chúng được dựng
    /// theo lược đồ của hai khung nhìn vw_BaoCaoHoaDon và vw_ChiTietHoaDon,
    /// nhưng lúc chạy thì không để báo cáo tự mở kết nối tới máy chủ: chương
    /// trình gọi thủ tục lấy sẵn bảng kết quả rồi truyền vào bằng
    /// SetDataSource. Nhờ vậy báo cáo dùng đúng chuỗi kết nối trong App.config
    /// và không hỏi lại mật khẩu máy chủ khi mở trên máy khác.
    ///
    /// Tên bảng của DataTable phải đặt đúng bằng tên khung nhìn, vì đó là tên
    /// mà tệp .rpt đang trỏ tới; đặt sai thì báo cáo hiện ra trắng trơn mà
    /// không báo lỗi gì.
    /// </summary>
    public partial class CuaSoBaoCao : Form
    {
        private sealed class Mau
        {
            public string Ten;          // tên hiện trên nút
            public string TepRpt;       // tên tệp .rpt trong thư mục BaoCao
            public string KhungNhin;    // tên bảng mà .rpt trỏ tới
            public string ThuTuc;       // thủ tục nạp dữ liệu
        }

        private static readonly Mau BangKe = new Mau
        {
            Ten = "Bảng kê hóa đơn cả kỳ  (F2)",
            TepRpt = "BangKeHoaDon.rpt",
            KhungNhin = "vw_BaoCaoHoaDon",
            ThuTuc = "cn_BaoCao_BangKe"
        };

        private static readonly Mau HoaDon = new Mau
        {
            Ten = "Hóa đơn của khách đang chọn  (F3)",
            TepRpt = "HoaDonNuoc.rpt",
            KhungNhin = "vw_ChiTietHoaDon",
            ThuTuc = "cn_BaoCao_HoaDon"
        };

        private readonly int _maKy;
        private readonly string _soHoaDon;

        private ReportDocument _baoCao;

        public CuaSoBaoCao(int maKy) : this(maKy, null) { }

        public CuaSoBaoCao(int maKy, string soHoaDon)
        {
            InitializeComponent();
            ThietLapGiaoDien();

            _maKy = maKy;
            _soHoaDon = string.IsNullOrWhiteSpace(soHoaDon) ? null : soHoaDon.Trim();
        }

        /// <summary>
        /// Chỗ dành cho phần dựng giao diện không gán được trong
        /// InitializeComponent. Form này không cần thêm gì, giữ lại để khớp
        /// khuôn mẫu chung của các cửa sổ khác.
        /// </summary>
        private void ThietLapGiaoDien()
        {
        }

        protected override bool ProcessCmdKey(ref Message m, Keys phim)
        {
            if (phim == Keys.F2) { Xem(BangKe); return true; }
            if (phim == Keys.F3) { Xem(HoaDon); return true; }
            if (phim == Keys.Escape) { Close(); return true; }
            return base.ProcessCmdKey(ref m, phim);
        }

        // ==================================================== sự kiện cửa sổ

        private void CuaSoBaoCao_Load(object sender, EventArgs e)
        {
            // Phần co giãn phải chạy trước, giữ đúng thứ tự cũ: gắn phép co
            // giãn màn hình rồi mới gắn Load += Xem(BangKe).
            ThuChoVua();
            Xem(BangKe);
        }

        private void CuaSoBaoCao_Shown(object sender, EventArgs e)
        {
            ThuChoVua();
        }

        private void CuaSoBaoCao_FormClosed(object sender, FormClosedEventArgs e)
        {
            GiaiPhongBaoCao();
        }

        private void NutBangKe_Click(object sender, EventArgs e)
        {
            Xem(BangKe);
        }

        private void NutHoaDon_Click(object sender, EventArgs e)
        {
            Xem(HoaDon);
        }

        // ==================================================== nạp báo cáo

        private void Xem(Mau mau)
        {
            if (mau == HoaDon && _soHoaDon == null)
            {
                BaoLoi(
                    "Chưa chọn hóa đơn nào. Hãy đóng cửa sổ này, chọn một dòng " +
                    "đã lập hóa đơn ở màn hình chính rồi mở lại báo cáo.");
                return;
            }

            string duongDan = Path.Combine(Application.StartupPath, "BaoCao", mau.TepRpt);
            if (!File.Exists(duongDan))
            {
                BaoLoi("Không tìm thấy tệp mẫu báo cáo:" + Environment.NewLine +
                                duongDan);
                return;
            }

            try
            {
                DataTable bang = mau == BangKe
                    ? Ket.LayBang(mau.ThuTuc, Ket.TS("@MaKy", _maKy))
                    : Ket.LayBang(mau.ThuTuc, Ket.TSChuoi("@SoHoaDon", _soHoaDon));

                if (bang.Rows.Count == 0)
                {
                    // Báo bằng nhãn chứ không bằng hộp thoại. Hàm này chạy ngay
                    // lúc Load, mà hộp thoại lúc Load thì chặn cả chương trình:
                    // máy đo bố cục và bộ chụp màn hình đều đứng im chờ người
                    // bấm nút - đã mất một lượt chạy vì đúng lỗi này.
                    GiaiPhongBaoCao();
                    nhan.Text = "Kỳ này chưa có hóa đơn nào để in.";
                    return;
                }

                // Tên bảng phải trùng tên khung nhìn mà .rpt trỏ tới
                bang.TableName = mau.KhungNhin;

                GiaiPhongBaoCao();
                _baoCao = new ReportDocument();
                _baoCao.Load(duongDan);
                _baoCao.SetDataSource(bang);

                trinhXem.ReportSource = _baoCao;
                trinhXem.RefreshReport();

                nhan.Text = mau == BangKe
                    ? string.Format("Bảng kê hóa đơn - {0} dòng", bang.Rows.Count)
                    : string.Format("Hóa đơn {0} - {1} bậc giá", _soHoaDon, bang.Rows.Count);

                DanhDauNutDangXem(mau);

                // Đưa tiêu điểm về dải nút. Không làm thì tiêu điểm nằm ở thẻ
                // "Main Report" của trình xem và hiện một khung chấm quanh
                // thẻ ấy, trông như cửa sổ đang chờ người dùng bấm vào đó.
                (mau == BangKe ? nutBangKe : nutHoaDon).Focus();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void DanhDauNutDangXem(Mau mau)
        {
            DatNutPhu(nutBangKe);
            DatNutPhu(nutHoaDon);
            DatNutChinh(mau == BangKe ? nutBangKe : nutHoaDon);
        }

        private void GiaiPhongBaoCao()
        {
            if (_baoCao == null) return;
            trinhXem.ReportSource = null;
            _baoCao.Close();
            _baoCao.Dispose();
            _baoCao = null;
        }

        // ==================================================== kiểu nút

        private static void DatNutChinh(Button nut)
        {
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderSize = 0;
            nut.BackColor = Color.FromArgb(31, 58, 95);
            nut.ForeColor = Color.White;
            nut.Font = new Font("Segoe UI Semibold", 9.75f);
            nut.Cursor = Cursors.Hand;
        }

        private static void DatNutPhu(Button nut)
        {
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderColor = Color.FromArgb(213, 218, 224);
            nut.FlatAppearance.BorderSize = 1;
            nut.BackColor = Color.White;
            nut.ForeColor = Color.FromArgb(28, 34, 43);
            nut.Font = new Font("Segoe UI", 9.75f);
            nut.Cursor = Cursors.Hand;
        }

        // ==================================================== co giãn cửa sổ

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
        ///
        /// Kích thước ghi trong Designer tính theo phông chuẩn, đến lúc chạy còn
        /// bị AutoScaleMode.Font nhân lên theo phông và độ phóng của máy. Máy để
        /// phóng to 125 % hoặc màn hình 1366 x 768 là cửa sổ cao hơn màn hình,
        /// phần đáy tụt xuống dưới mép dưới.
        ///
        /// Gắn vào cả Load lẫn Shown: riêng Load thì chưa đủ, vì phép nhân kích
        /// thước chạy sau khi Load xong, lúc đó đo được vẫn là cỡ chưa nhân.
        /// </summary>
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

        // ==================================================== thông báo lỗi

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

        private void BaoLoi(string thongBao)
        {
            MessageBox.Show(thongBao, "Chưa thực hiện được", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
        }

        private void DuaConTroVe(string tenO)
        {
            if (string.IsNullOrEmpty(tenO)) return;
            Control[] tim = Controls.Find(tenO, true);
            if (tim.Length > 0 && tim[0].CanFocus) tim[0].Focus();
        }
    }
}
