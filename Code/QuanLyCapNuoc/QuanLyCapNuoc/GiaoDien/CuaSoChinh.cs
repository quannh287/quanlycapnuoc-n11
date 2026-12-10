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
    /// Cửa sổ chính: bảng điều khiển theo kỳ ghi số.
    ///
    /// Ngành nước làm việc theo chu kỳ tháng, nên nhóm để cả màn hình xoay quanh
    /// một kỳ: chọn kỳ ở dải trên, bốn ô tiến độ cho biết kỳ ấy đã ghi được bao
    /// nhiêu, lập hóa đơn được bao nhiêu, thu được bao nhiêu và còn phải thu bao
    /// nhiêu; phần dưới là sổ ghi chỉ số của chính kỳ đó. Các danh mục mở ra cửa
    /// sổ riêng chứ không thay nội dung ở giữa.
    /// </summary>
    public partial class CuaSoChinh : Form
    {
        private const string MOI_TUYEN = "— Tất cả tuyến —";
        private const string MOI_TRANG_THAI = "— Tất cả —";

        private readonly DieuLeGhiSo _quyTacGhi = new DieuLeGhiSo();
        private readonly DieuLeHoaDon _quyTacHoaDon = new DieuLeHoaDon();
        private readonly DieuLeNhanSu _quyTacNhanSu = new DieuLeNhanSu();
        private readonly DieuLeKhachHang _quyTacKhach = new DieuLeKhachHang();

        public CuaSoChinh()
        {
            InitializeComponent();
            ThietLapGiaoDien();
        }

        // ------------------------------------------------------------------
        // Thiết lập không đặt được trong Designer
        // ------------------------------------------------------------------

        /// <summary>
        /// Những thiết lập không thể đặt trong Designer: Designer sinh lại
        /// toàn bộ tệp CuaSoChinh.Designer.cs mỗi lần lưu, nên AutoGenerateColumns,
        /// kiểu dáng ô theo DataGridViewCellStyle, và việc canh cửa sổ phải đặt ở
        /// đây để không bị xóa mất.
        /// </summary>
        private void ThietLapGiaoDien()
        {
            luoi.AutoGenerateColumns = false;
            luoi.RowTemplate.Height = 30;

            luoi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0x1F, 0x3A, 0x5F);
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75f);
            luoi.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(0x1F, 0x3A, 0x5F);
            luoi.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            // Hàng tiêu đề cao cố định nên chỉ vừa một dòng chữ; cấm xuống dòng
            // để tiêu đề dài thì thu gọn bằng dấu ba chấm chứ không cụt chân chữ.
            luoi.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            luoi.DefaultCellStyle.Font = new Font("Segoe UI", 9.75f);
            luoi.DefaultCellStyle.ForeColor = Color.FromArgb(0x1C, 0x22, 0x2B);
            luoi.DefaultCellStyle.BackColor = Color.White;
            luoi.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0xDD, 0xEE, 0xED);
            luoi.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0x1C, 0x22, 0x2B);
            luoi.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            luoi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(0xF4, 0xF8, 0xF8);

            luoi.DataSource = nguonDuLieu;

            // Phóng to ở Shown chứ không tin vào WindowState trong Designer: cuối
            // InitializeComponent, ResumeLayout kéo theo phép nhân kích thước
            // theo phông, mà phép đó gán lại Size; gán Size cho cửa sổ đang phóng
            // to thì WinForms đưa nó về trạng thái thường.
            Load += (s, e) => ThuChoVua();
            Shown += (s, e) => ThuChoVua();
            Shown += (s, e) => WindowState = FormWindowState.Maximized;

            // Gọi Focus() trong Load thì không ăn: lúc ấy cửa sổ chưa hiện nên
            // CanFocus còn false, rồi WinForms lại tự đưa tiêu điểm về ô đầu tiên
            // trong thứ tự Tab. Hậu quả là Enter và Delete chết cứng cho tới khi
            // người dùng bấm chuột vào lưới.
            Shown += (s, e) => { if (txtTim.CanFocus) txtTim.Focus(); };
        }

        /// <summary>
        /// Thu cửa sổ cho vừa vùng làm việc của màn hình rồi đưa vào giữa.
        ///
        /// Kích thước ghi trong Designer tính theo phông chuẩn, đến lúc chạy còn
        /// bị AutoScaleMode.Font nhân lên theo phông và độ phóng của máy. Máy để
        /// phóng to 125 % hoặc màn hình 1366 x 768 là cửa sổ cao hơn màn hình,
        /// phần đáy tụt xuống dưới mép dưới.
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

        // ------------------------------------------------------------------
        // Sự kiện điều khiển (wiring ở InitializeComponent)
        // ------------------------------------------------------------------

        private void CuaSoChinh_Load(object sender, EventArgs e)
        {
            Nap();
        }

        private void TxtTim_TextChanged(object sender, EventArgs e)
        {
            timerTimKiem.Stop();
            timerTimKiem.Start();
        }

        private void TimerTimKiem_Tick(object sender, EventArgs e)
        {
            timerTimKiem.Stop();
            TaiDanhSach();
        }

        private void CboKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoiKy();
        }

        private void CboTuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void CboTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void BtnGhiChiSo_Click(object sender, EventArgs e)
        {
            MoGhiChiSo();
        }

        private void BtnLapHoaDon_Click(object sender, EventArgs e)
        {
            LapHoaDonCaKy();
        }

        private void BtnThuTien_Click(object sender, EventArgs e)
        {
            ThuTien();
        }

        private void BtnMoKy_Click(object sender, EventArgs e)
        {
            MoKyMoi();
        }

        private void BtnChotKy_Click(object sender, EventArgs e)
        {
            ChotKy();
        }

        private void Luoi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = luoi.Rows[e.RowIndex].DataBoundItem as ChiSo;
            if (dong == null) return;

            if (luoi.Columns[e.ColumnIndex].Name == "cotTrangThaiHoaDon")
            {
                Color mau;
                if (dong.TrangThaiHoaDon == "Đã thu") mau = Color.FromArgb(0x1B, 0x7A, 0x4B);
                else if (dong.TrangThaiHoaDon == "Đã hủy") mau = Color.FromArgb(0x6B, 0x74, 0x80);
                else mau = Color.FromArgb(0xA0, 0x3E, 0x2F);

                e.CellStyle.ForeColor = mau;
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.75f);
            }
        }

        private void Luoi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ThuTien();
        }

        protected override bool ProcessCmdKey(ref Message m, Keys phim)
        {
            if (phim == (Keys.Control | Keys.F)) { txtTim.Focus(); txtTim.SelectAll(); return true; }

            if (txtTim.Focused && phim == Keys.Enter && luoi.Rows.Count > 0)
            {
                luoi.Focus();
                return true;
            }

            // Delete chỉ ăn khi con trỏ ở bảng. Gắn Delete làm phím tắt thực đơn
            // thì người dùng đang gõ trong ô tìm mà bấm Delete để xóa một chữ sẽ
            // bị nhảy ra hộp hỏi hủy hóa đơn.
            if (luoi.Focused && phim == Keys.Delete) { HuyHoaDon(); return true; }

            return base.ProcessCmdKey(ref m, phim);
        }

        // ------------------------------------------------------------------
        // Sự kiện thực đơn (wiring ở InitializeComponent)
        // ------------------------------------------------------------------

        private void MnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            DoiMatKhau();
        }

        private void MnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MnuKhachHang_Click(object sender, EventArgs e)
        {
            Mo(new CuaSoKhachHang());
        }

        private void MnuTuyenDoc_Click(object sender, EventArgs e)
        {
            Mo(new CuaSoTuyenDoc());
        }

        private void MnuDoiTuong_Click(object sender, EventArgs e)
        {
            Mo(new CuaSoDoiTuong());
        }

        private void MnuBieuGia_Click(object sender, EventArgs e)
        {
            Mo(new CuaSoBieuGia());
        }

        private void MnuNhanVien_Click(object sender, EventArgs e)
        {
            Mo(new CuaSoNhanVien());
        }

        private void MnuGhiChiSo_Click(object sender, EventArgs e)
        {
            MoGhiChiSo();
        }

        private void MnuLapHoaDon_Click(object sender, EventArgs e)
        {
            LapHoaDonCaKy();
        }

        private void MnuThuTien_Click(object sender, EventArgs e)
        {
            ThuTien();
        }

        private void MnuMoKy_Click(object sender, EventArgs e)
        {
            MoKyMoi();
        }

        private void MnuChotKy_Click(object sender, EventArgs e)
        {
            ChotKy();
        }

        private void MnuHuyHoaDon_Click(object sender, EventArgs e)
        {
            HuyHoaDon();
        }

        private void MnuTraCuuHoaDon_Click(object sender, EventArgs e)
        {
            Mo(new CuaSoTraCuu());
        }

        private void MnuThongKe_Click(object sender, EventArgs e)
        {
            Mo(new CuaSoThongKe());
        }

        private void MnuBaoCao_Click(object sender, EventArgs e)
        {
            MoBaoCao();
        }

        private void MnuNapLai_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
            HienTienDo();
        }

        private void MnuPhimTat_Click(object sender, EventArgs e)
        {
            HienPhimTat();
        }

        private void MnuGioiThieu_Click(object sender, EventArgs e)
        {
            GioiThieu();
        }

        // ------------------------------------------------------------------
        // Nạp dữ liệu
        // ------------------------------------------------------------------

        private void Nap()
        {
            try
            {
                mnuNhanVien.Enabled = PhienLamViec.LaQuanTri;

                cboTrangThai.Items.Clear();
                cboTrangThai.Items.Add(MOI_TRANG_THAI);
                cboTrangThai.Items.Add(HoaDon.CHUA_THU);
                cboTrangThai.Items.Add(HoaDon.DA_THU);
                cboTrangThai.Items.Add(HoaDon.DA_HUY);
                cboTrangThai.SelectedIndex = 0;

                NapTuyen();
                NapKy();
                HienNguoiTruc();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void NapTuyen()
        {
            cboTuyen.Items.Clear();
            cboTuyen.Items.Add(MOI_TUYEN);
            foreach (TuyenDoc t in _quyTacNhanSu.TraCuuTuyen(true)) cboTuyen.Items.Add(t);
            cboTuyen.SelectedIndex = 0;
        }

        private void NapKy()
        {
            cboKy.Items.Clear();
            List<KyGhi> ds = _quyTacGhi.TraCuuKy(null);
            foreach (KyGhi k in ds) cboKy.Items.Add(k);
            if (cboKy.Items.Count > 0) cboKy.SelectedIndex = 0;
        }

        private KyGhi KyDangChon { get { return cboKy.SelectedItem as KyGhi; } }

        private int? TuyenDangLoc
        {
            get
            {
                var t = cboTuyen.SelectedItem as TuyenDoc;
                return t == null ? (int?)null : t.MaTuyen;
            }
        }

        private void DoiKy()
        {
            KyGhi k = KyDangChon;
            if (k == null) return;

            PhienLamViec.DatKy(k);
            lblTinhTrangKy.Text = k.TrangThai;
            lblTinhTrangKy.ForeColor = k.DangMo ? Color.FromArgb(0x3F, 0xA7, 0xA0) : Color.Gainsboro;

            btnGhiChiSo.Enabled = k.DangMo;
            btnChotKy.Enabled = k.DangMo;
            btnLapHoaDon.Enabled = k.DangMo;

            TaiDanhSach();
            HienTienDo();
        }

        private void TaiDanhSach()
        {
            KyGhi k = KyDangChon;
            if (k == null) return;

            try
            {
                List<ChiSo> ds = _quyTacGhi.TraCuuChiSo(k.MaKy, TuyenDangLoc, txtTim.Text);

                string tt = cboTrangThai.SelectedItem as string;
                if (tt != null && tt != MOI_TRANG_THAI)
                    ds = ds.Where(x => x.TrangThaiHoaDon == tt).ToList();

                nguonDuLieu.DataSource = ds;
                nguonDuLieu.ResetBindings(false);
                lblSoDong.Text = "   " + ds.Count + " bản ghi chỉ số";
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void HienTienDo()
        {
            KyGhi k = KyDangChon;
            if (k == null) return;

            try
            {
                // Đọc lại kỳ từ cơ sở dữ liệu để bốn ô tiến độ luôn là số mới nhất
                KyGhi moi = _quyTacGhi.TraCuuKy(null).FirstOrDefault(x => x.MaKy == k.MaKy);
                if (moi == null) return;

                int tongKhach = _quyTacKhach.TraCuu(null, null, null, true).Count;

                lblSoDaGhi.Text = moi.SoDaGhi.ToString("#,##0");
                lblPhuDaGhi.Text = "trên tổng " + tongKhach + " khách hàng";

                lblSoHoaDon.Text = moi.SoHoaDon.ToString("#,##0");
                lblPhuHoaDon.Text = moi.SoDaGhi == 0 ? "chưa có chỉ số"
                                    : "còn " + (moi.SoDaGhi - moi.SoHoaDon) + " chưa lập";

                lblSoDaThu.Text = moi.SoDaThu.ToString("#,##0");
                lblPhuDaThu.Text = DinhDangTien(moi.DaThuTien);

                lblSoConNo.Text = (moi.SoHoaDon - moi.SoDaThu).ToString("#,##0");
                lblPhuConNo.Text = DinhDangTien(moi.ConNo);

                nhanTongQuan.Text = moi.TenKy + "   •   đã ghi " + moi.SoDaGhi
                                     + "/" + tongKhach + "   •   tổng tiền "
                                     + DinhDangTien(moi.TongTien)
                                     + "   •   còn phải thu "
                                     + DinhDangTien(moi.ConNo);
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void HienNguoiTruc()
        {
            NhanVien n = PhienLamViec.NguoiTruc;
            nhanNguoiTruc.Text = n == null ? ""
                : "Nhân viên: " + n.HoTen + "  (" + n.VaiTro + ")";
            nhanCsdl.Text = "CSDL: QuanLyCapNuoc_N11";
        }

        // ------------------------------------------------------------------
        // Nghiệp vụ
        // ------------------------------------------------------------------

        private void Mo(Form cuaSo)
        {
            using (cuaSo)
            {
                cuaSo.ShowDialog(this);
            }
            TaiDanhSach();
            HienTienDo();
        }

        private ChiSo DongDangChon
        {
            get { return luoi.CurrentRow == null ? null : luoi.CurrentRow.DataBoundItem as ChiSo; }
        }

        private void MoGhiChiSo()
        {
            KyGhi k = KyDangChon;
            if (k == null) { BaoLoi("Chưa có kỳ ghi số nào."); return; }
            if (!k.DangMo)
            {
                BaoLoi("Kỳ " + k.TenKy + " đã chốt nên không ghi thêm được.");
                return;
            }
            Mo(new CuaSoGhiChiSo(k));
            NapKy();
        }

        private void LapHoaDonCaKy()
        {
            KyGhi k = KyDangChon;
            if (k == null) return;

            try
            {
                if (!XacNhan("Lập hóa đơn cho mọi bản ghi chỉ số của "
                             + k.TenKy.ToLower() + " chưa có hóa đơn?"))
                    return;

                int n = _quyTacHoaDon.LapCaKy(k, DateTime.Today);
                Bao("Đã lập " + n + " hóa đơn.");
                NapKy();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void ThuTien()
        {
            ChiSo c = DongDangChon;
            if (c == null) { BaoLoi("Hãy chọn một dòng trong bảng."); return; }
            if (!c.DaCoHoaDon)
            {
                BaoLoi("Bản ghi này chưa có hóa đơn. Hãy lập hóa đơn trước (F3).");
                return;
            }

            try
            {
                List<HoaDon> ds = _quyTacHoaDon.TraCuu(c.MaKy, null, c.MaDanhBo);
                HoaDon h = ds.FirstOrDefault(x => x.MaChiSo == c.MaChiSo);
                if (h == null) { BaoLoi("Không tìm thấy hóa đơn."); return; }

                using (var ht = new HopThoaiHoaDon(h))
                {
                    if (ht.ShowDialog(this) != DialogResult.OK) return;
                }
                TaiDanhSach();
                HienTienDo();
                NapKy();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void HuyHoaDon()
        {
            ChiSo c = DongDangChon;
            if (c == null) { BaoLoi("Hãy chọn một dòng trong bảng."); return; }
            if (!c.DaCoHoaDon) { BaoLoi("Bản ghi này chưa có hóa đơn."); return; }

            try
            {
                List<HoaDon> ds = _quyTacHoaDon.TraCuu(c.MaKy, null, c.MaDanhBo);
                HoaDon h = ds.FirstOrDefault(x => x.MaChiSo == c.MaChiSo);
                if (h == null) return;

                using (var ht = new HopThoaiHuyHoaDon(h))
                {
                    if (ht.ShowDialog(this) != DialogResult.OK) return;
                }
                TaiDanhSach();
                HienTienDo();
                NapKy();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void MoKyMoi()
        {
            using (var ht = new HopThoaiKyGhi())
            {
                if (ht.ShowDialog(this) != DialogResult.OK) return;
            }
            NapKy();
        }

        private void ChotKy()
        {
            KyGhi k = KyDangChon;
            if (k == null) return;

            try
            {
                if (!k.DangMo) { BaoLoi("Kỳ này đã chốt rồi."); return; }
                if (!XacNhan("Chốt " + k.TenKy.ToLower() + "?" + Environment.NewLine
                        + "Chốt rồi thì không ghi thêm và không sửa chỉ số của kỳ này được nữa."))
                    return;

                _quyTacGhi.ChotKy(k.MaKy, DateTime.Today);
                Bao("Đã chốt " + k.TenKy.ToLower() + ".");
                NapKy();
            }
            catch (Exception loi)
            {
                HienLoi(loi);
            }
        }

        private void DoiMatKhau()
        {
            using (var ht = new HopThoaiDoiMatKhau())
            {
                ht.ShowDialog(this);
            }
        }

        private void MoBaoCao()
        {
            KyGhi k = KyDangChon;
            // Truyền luôn số hóa đơn của dòng đang chọn để in ngay được hóa đơn
            // của khách đó, khỏi phải chọn lại trong cửa sổ báo cáo.
            ChiSo c = DongDangChon;
            using (var cs = new CuaSoBaoCao(k == null ? 0 : k.MaKy,
                                            c == null ? null : c.SoHoaDon))
            {
                cs.ShowDialog(this);
            }
        }

        private static void HienPhimTat()
        {
            MessageBox.Show(
                "F1      -  Bảng phím tắt này" + Environment.NewLine +
                "F2      -  Ghi chỉ số nước" + Environment.NewLine +
                "F3      -  Lập hóa đơn cả kỳ" + Environment.NewLine +
                "F4      -  Thu tiền hóa đơn" + Environment.NewLine +
                "F5      -  Nạp lại" + Environment.NewLine +
                "F6      -  Mở kỳ ghi số mới" + Environment.NewLine +
                "F7      -  Chốt kỳ ghi số" + Environment.NewLine +
                Environment.NewLine +
                "Ctrl+K  -  Khách hàng dùng nước" + Environment.NewLine +
                "Ctrl+T  -  Tuyến đọc số" + Environment.NewLine +
                "Ctrl+D  -  Đối tượng sử dụng" + Environment.NewLine +
                "Ctrl+G  -  Biểu giá theo bậc" + Environment.NewLine +
                "Ctrl+U  -  Nhân viên (chỉ Quản trị)" + Environment.NewLine +
                "Ctrl+R  -  Tra cứu hóa đơn theo khoảng ngày" + Environment.NewLine +
                "Ctrl+B  -  Bảng thống kê" + Environment.NewLine +
                "Ctrl+P  -  Báo cáo Crystal Reports" + Environment.NewLine +
                "Ctrl+M  -  Đổi mật khẩu" + Environment.NewLine +
                "Ctrl+F  -  Nhảy vào ô tìm kiếm" + Environment.NewLine +
                "Delete  -  Hủy hóa đơn (khi con trỏ ở bảng)" + Environment.NewLine +
                Environment.NewLine +
                "Trong các cửa sổ danh mục:" + Environment.NewLine +
                "Insert  -  Thêm mới (nhận ở mọi chỗ trong cửa sổ)" + Environment.NewLine +
                "Enter   -  Đang gõ tìm thì nhảy xuống bảng," + Environment.NewLine +
                "           đang ở bảng thì sửa dòng đang chọn" + Environment.NewLine +
                "Delete  -  Xóa dòng đang chọn (khi con trỏ ở bảng)" + Environment.NewLine +
                "Ctrl+S  -  Lưu, khi đang ở trong hộp thoại nhập liệu" + Environment.NewLine +
                "Esc     -  Đóng cửa sổ, bỏ thao tác đang làm",
                "Danh sách phím tắt", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void GioiThieu()
        {
            MessageBox.Show(
                "QUẢN LÝ THU PHÍ CẤP NƯỚC SẠCH" + Environment.NewLine + Environment.NewLine +
                "Bài tập lớn môn Lập trình Hướng sự kiện - IT09" + Environment.NewLine +
                "Đề 01 - Nhóm 11 - Lớp IT09.064.N11" + Environment.NewLine + Environment.NewLine +
                "Chu Hồng Quân, Nguyễn Hồng Quân, Nguyễn Văn Quân," + Environment.NewLine +
                "Nguyễn Tân Quý, Trần Xuân Quý" + Environment.NewLine + Environment.NewLine +
                "Giảng viên hướng dẫn: ThS. Bùi Văn Công",
                "Giới thiệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ------------------------------------------------------------------
        // Hộp thoại thông báo và định dạng dùng chung trong cửa sổ này
        // ------------------------------------------------------------------

        private void Bao(string thongBao)
        {
            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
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
                // Lỗi do chính các thủ tục trong cơ sở dữ liệu ném ra, câu chữ đã
                // viết sẵn cho người dùng nên hiện nguyên.
                BaoLoi(sql.Message);
                return;
            }

            MessageBox.Show("Có lỗi kỹ thuật, hãy báo người quản trị." +
                            Environment.NewLine + Environment.NewLine + loi.Message,
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static string DinhDangTien(decimal gt)
        {
            return gt.ToString("#,##0") + " đ";
        }
    }
}
