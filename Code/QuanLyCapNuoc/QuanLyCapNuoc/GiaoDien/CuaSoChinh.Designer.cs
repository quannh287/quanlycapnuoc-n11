namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoChinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool dangHuy)
        {
            if (dangHuy && components != null) components.Dispose();
            base.Dispose(dangHuy);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            this.timerTimKiem = new System.Windows.Forms.Timer(this.components);
            this.nguonDuLieu = new System.Windows.Forms.BindingSource(this.components);
            this.menuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.tach1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTuyenDoc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDoiTuong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBieuGia = new System.Windows.Forms.ToolStripMenuItem();
            this.tach2 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNghiepVu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGhiChiSo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuLapHoaDon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThuTien = new System.Windows.Forms.ToolStripMenuItem();
            this.tach3 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuMoKy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChotKy = new System.Windows.Forms.ToolStripMenuItem();
            this.tach4 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuHuyHoaDon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraCuu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraCuuHoaDon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTuoiNo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.tach5 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuNapLai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTroGiup = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhimTat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGioiThieu = new System.Windows.Forms.ToolStripMenuItem();
            this.thanhTrangThai = new System.Windows.Forms.StatusStrip();
            this.nhanNguoiTruc = new System.Windows.Forms.ToolStripStatusLabel();
            this.nhanTongQuan = new System.Windows.Forms.ToolStripStatusLabel();
            this.nhanCsdl = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlThan = new System.Windows.Forms.Panel();
            this.luoi = new System.Windows.Forms.DataGridView();
            this.cotMaDanhBo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotTenKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotTenTuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotChiSoCu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotChiSoMoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotTieuThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotSoHoaDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cotTrangThaiHoaDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblTieuDeLuoi = new System.Windows.Forms.Label();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblTuyen = new System.Windows.Forms.Label();
            this.cboTuyen = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnGhiChiSo = new System.Windows.Forms.Button();
            this.btnLapHoaDon = new System.Windows.Forms.Button();
            this.btnThuTien = new System.Windows.Forms.Button();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.pnlKy = new System.Windows.Forms.Panel();
            this.lblNhanKy = new System.Windows.Forms.Label();
            this.cboKy = new System.Windows.Forms.ComboBox();
            this.lblTinhTrangKy = new System.Windows.Forms.Label();
            this.btnMoKy = new System.Windows.Forms.Button();
            this.btnChotKy = new System.Windows.Forms.Button();
            this.pnlDaGhi = new System.Windows.Forms.Panel();
            this.lblNhanDaGhi = new System.Windows.Forms.Label();
            this.lblSoDaGhi = new System.Windows.Forms.Label();
            this.lblPhuDaGhi = new System.Windows.Forms.Label();
            this.pnlHoaDon = new System.Windows.Forms.Panel();
            this.lblNhanHoaDon = new System.Windows.Forms.Label();
            this.lblSoHoaDon = new System.Windows.Forms.Label();
            this.lblPhuHoaDon = new System.Windows.Forms.Label();
            this.pnlDaThu = new System.Windows.Forms.Panel();
            this.lblNhanDaThu = new System.Windows.Forms.Label();
            this.lblSoDaThu = new System.Windows.Forms.Label();
            this.lblPhuDaThu = new System.Windows.Forms.Label();
            this.pnlConNo = new System.Windows.Forms.Panel();
            this.lblNhanConNo = new System.Windows.Forms.Label();
            this.lblSoConNo = new System.Windows.Forms.Label();
            this.lblPhuConNo = new System.Windows.Forms.Label();
            this.ctxLuoi = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctxHuyHoaDon = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.nguonDuLieu)).BeginInit();
            this.menuChinh.SuspendLayout();
            this.thanhTrangThai.SuspendLayout();
            this.pnlThan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).BeginInit();
            this.pnlLoc.SuspendLayout();
            this.pnlKy.SuspendLayout();
            this.pnlDaGhi.SuspendLayout();
            this.pnlHoaDon.SuspendLayout();
            this.pnlDaThu.SuspendLayout();
            this.pnlConNo.SuspendLayout();
            this.ctxLuoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // timerTimKiem
            // 
            this.timerTimKiem.Interval = 400;
            this.timerTimKiem.Tick += new System.EventHandler(this.TimerTimKiem_Tick);
            // 
            // menuChinh
            // 
            this.menuChinh.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.menuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuNghiepVu,
            this.mnuTraCuu,
            this.mnuTroGiup});
            this.menuChinh.Location = new System.Drawing.Point(0, 0);
            this.menuChinh.Name = "menuChinh";
            this.menuChinh.Size = new System.Drawing.Size(1300, 25);
            this.menuChinh.TabIndex = 2;
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuDoiMatKhau,
            this.tach1,
            this.mnuThoat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(74, 21);
            this.mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDoiMatKhau
            // 
            this.mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            this.mnuDoiMatKhau.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.M)));
            this.mnuDoiMatKhau.Size = new System.Drawing.Size(202, 22);
            this.mnuDoiMatKhau.Text = "Đổi mật khẩu";
            this.mnuDoiMatKhau.Click += new System.EventHandler(this.MnuDoiMatKhau_Click);
            // 
            // tach1
            // 
            this.tach1.Name = "tach1";
            this.tach1.Size = new System.Drawing.Size(199, 6);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(202, 22);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.MnuThoat_Click);
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuKhachHang,
            this.mnuTuyenDoc,
            this.mnuDoiTuong,
            this.mnuBieuGia,
            this.tach2,
            this.mnuNhanVien});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(78, 21);
            this.mnuDanhMuc.Text = "Danh mục";
            // 
            // mnuKhachHang
            // 
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.K)));
            this.mnuKhachHang.Size = new System.Drawing.Size(256, 22);
            this.mnuKhachHang.Text = "Khách hàng dùng nước";
            this.mnuKhachHang.Click += new System.EventHandler(this.MnuKhachHang_Click);
            // 
            // mnuTuyenDoc
            // 
            this.mnuTuyenDoc.Name = "mnuTuyenDoc";
            this.mnuTuyenDoc.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
            this.mnuTuyenDoc.Size = new System.Drawing.Size(256, 22);
            this.mnuTuyenDoc.Text = "Tuyến đọc số";
            this.mnuTuyenDoc.Click += new System.EventHandler(this.MnuTuyenDoc_Click);
            // 
            // mnuDoiTuong
            // 
            this.mnuDoiTuong.Name = "mnuDoiTuong";
            this.mnuDoiTuong.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.mnuDoiTuong.Size = new System.Drawing.Size(256, 22);
            this.mnuDoiTuong.Text = "Đối tượng sử dụng";
            this.mnuDoiTuong.Click += new System.EventHandler(this.MnuDoiTuong_Click);
            // 
            // mnuBieuGia
            // 
            this.mnuBieuGia.Name = "mnuBieuGia";
            this.mnuBieuGia.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)));
            this.mnuBieuGia.Size = new System.Drawing.Size(256, 22);
            this.mnuBieuGia.Text = "Biểu giá theo bậc";
            this.mnuBieuGia.Click += new System.EventHandler(this.MnuBieuGia_Click);
            // 
            // tach2
            // 
            this.tach2.Name = "tach2";
            this.tach2.Size = new System.Drawing.Size(253, 6);
            // 
            // mnuNhanVien
            // 
            this.mnuNhanVien.Name = "mnuNhanVien";
            this.mnuNhanVien.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.mnuNhanVien.Size = new System.Drawing.Size(256, 22);
            this.mnuNhanVien.Text = "Nhân viên";
            this.mnuNhanVien.Click += new System.EventHandler(this.MnuNhanVien_Click);
            // 
            // mnuNghiepVu
            // 
            this.mnuNghiepVu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuGhiChiSo,
            this.mnuLapHoaDon,
            this.mnuThuTien,
            this.tach3,
            this.mnuMoKy,
            this.mnuChotKy,
            this.tach4,
            this.mnuHuyHoaDon});
            this.mnuNghiepVu.Name = "mnuNghiepVu";
            this.mnuNghiepVu.Size = new System.Drawing.Size(80, 21);
            this.mnuNghiepVu.Text = "Nghiệp vụ";
            // 
            // mnuGhiChiSo
            // 
            this.mnuGhiChiSo.Name = "mnuGhiChiSo";
            this.mnuGhiChiSo.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.mnuGhiChiSo.Size = new System.Drawing.Size(204, 22);
            this.mnuGhiChiSo.Text = "Ghi chỉ số nước";
            this.mnuGhiChiSo.Click += new System.EventHandler(this.MnuGhiChiSo_Click);
            // 
            // mnuLapHoaDon
            // 
            this.mnuLapHoaDon.Name = "mnuLapHoaDon";
            this.mnuLapHoaDon.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.mnuLapHoaDon.Size = new System.Drawing.Size(204, 22);
            this.mnuLapHoaDon.Text = "Lập hóa đơn cả kỳ";
            this.mnuLapHoaDon.Click += new System.EventHandler(this.MnuLapHoaDon_Click);
            // 
            // mnuThuTien
            // 
            this.mnuThuTien.Name = "mnuThuTien";
            this.mnuThuTien.ShortcutKeys = System.Windows.Forms.Keys.F4;
            this.mnuThuTien.Size = new System.Drawing.Size(204, 22);
            this.mnuThuTien.Text = "Thu tiền hóa đơn";
            this.mnuThuTien.Click += new System.EventHandler(this.MnuThuTien_Click);
            // 
            // tach3
            // 
            this.tach3.Name = "tach3";
            this.tach3.Size = new System.Drawing.Size(201, 6);
            // 
            // mnuMoKy
            // 
            this.mnuMoKy.Name = "mnuMoKy";
            this.mnuMoKy.ShortcutKeys = System.Windows.Forms.Keys.F6;
            this.mnuMoKy.Size = new System.Drawing.Size(204, 22);
            this.mnuMoKy.Text = "Mở kỳ ghi số mới";
            this.mnuMoKy.Click += new System.EventHandler(this.MnuMoKy_Click);
            // 
            // mnuChotKy
            // 
            this.mnuChotKy.Name = "mnuChotKy";
            this.mnuChotKy.ShortcutKeys = System.Windows.Forms.Keys.F7;
            this.mnuChotKy.Size = new System.Drawing.Size(204, 22);
            this.mnuChotKy.Text = "Chốt kỳ ghi số";
            this.mnuChotKy.Click += new System.EventHandler(this.MnuChotKy_Click);
            // 
            // tach4
            // 
            this.tach4.Name = "tach4";
            this.tach4.Size = new System.Drawing.Size(201, 6);
            // 
            // mnuHuyHoaDon
            // 
            this.mnuHuyHoaDon.Name = "mnuHuyHoaDon";
            this.mnuHuyHoaDon.ShortcutKeyDisplayString = "Delete";
            this.mnuHuyHoaDon.Size = new System.Drawing.Size(204, 22);
            this.mnuHuyHoaDon.Text = "Hủy hóa đơn";
            this.mnuHuyHoaDon.Click += new System.EventHandler(this.MnuHuyHoaDon_Click);
            // 
            // mnuTraCuu
            // 
            this.mnuTraCuu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTraCuuHoaDon,
            this.mnuThongKe,
            this.mnuTuoiNo,
            this.mnuBaoCao,
            this.tach5,
            this.mnuNapLai});
            this.mnuTraCuu.Name = "mnuTraCuu";
            this.mnuTraCuu.Size = new System.Drawing.Size(130, 21);
            this.mnuTraCuu.Text = "Tra cứu - Thống kê";
            // 
            // mnuTraCuuHoaDon
            // 
            this.mnuTraCuuHoaDon.Name = "mnuTraCuuHoaDon";
            this.mnuTraCuuHoaDon.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.mnuTraCuuHoaDon.Size = new System.Drawing.Size(326, 22);
            this.mnuTraCuuHoaDon.Text = "Tra cứu hóa đơn theo khoảng ngày";
            this.mnuTraCuuHoaDon.Click += new System.EventHandler(this.MnuTraCuuHoaDon_Click);
            // 
            // mnuThongKe
            // 
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.mnuThongKe.Size = new System.Drawing.Size(326, 22);
            this.mnuThongKe.Text = "Bảng thống kê";
            this.mnuThongKe.Click += new System.EventHandler(this.MnuThongKe_Click);
            // 
            // mnuTuoiNo
            // 
            this.mnuTuoiNo.Name = "mnuTuoiNo";
            this.mnuTuoiNo.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.mnuTuoiNo.Size = new System.Drawing.Size(326, 22);
            this.mnuTuoiNo.Text = "Tuổi nợ khách hàng";
            this.mnuTuoiNo.Click += new System.EventHandler(this.MnuTuoiNo_Click);
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.mnuBaoCao.Size = new System.Drawing.Size(326, 22);
            this.mnuBaoCao.Text = "Báo cáo Crystal Reports";
            this.mnuBaoCao.Click += new System.EventHandler(this.MnuBaoCao_Click);
            // 
            // tach5
            // 
            this.tach5.Name = "tach5";
            this.tach5.Size = new System.Drawing.Size(323, 6);
            // 
            // mnuNapLai
            // 
            this.mnuNapLai.Name = "mnuNapLai";
            this.mnuNapLai.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.mnuNapLai.Size = new System.Drawing.Size(326, 22);
            this.mnuNapLai.Text = "Nạp lại";
            this.mnuNapLai.Click += new System.EventHandler(this.MnuNapLai_Click);
            // 
            // mnuTroGiup
            // 
            this.mnuTroGiup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuPhimTat,
            this.mnuGioiThieu});
            this.mnuTroGiup.Name = "mnuTroGiup";
            this.mnuTroGiup.Size = new System.Drawing.Size(69, 21);
            this.mnuTroGiup.Text = "Trợ giúp";
            // 
            // mnuPhimTat
            // 
            this.mnuPhimTat.Name = "mnuPhimTat";
            this.mnuPhimTat.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.mnuPhimTat.Size = new System.Drawing.Size(178, 22);
            this.mnuPhimTat.Text = "Bảng phím tắt";
            this.mnuPhimTat.Click += new System.EventHandler(this.MnuPhimTat_Click);
            // 
            // mnuGioiThieu
            // 
            this.mnuGioiThieu.Name = "mnuGioiThieu";
            this.mnuGioiThieu.Size = new System.Drawing.Size(178, 22);
            this.mnuGioiThieu.Text = "Giới thiệu";
            this.mnuGioiThieu.Click += new System.EventHandler(this.MnuGioiThieu_Click);
            // 
            // thanhTrangThai
            // 
            this.thanhTrangThai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.thanhTrangThai.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.thanhTrangThai.ForeColor = System.Drawing.Color.White;
            this.thanhTrangThai.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nhanNguoiTruc,
            this.nhanTongQuan,
            this.nhanCsdl});
            this.thanhTrangThai.Location = new System.Drawing.Point(0, 798);
            this.thanhTrangThai.Name = "thanhTrangThai";
            this.thanhTrangThai.Size = new System.Drawing.Size(1300, 22);
            this.thanhTrangThai.SizingGrip = false;
            this.thanhTrangThai.TabIndex = 3;
            // 
            // nhanNguoiTruc
            // 
            this.nhanNguoiTruc.Name = "nhanNguoiTruc";
            this.nhanNguoiTruc.Size = new System.Drawing.Size(0, 17);
            // 
            // nhanTongQuan
            // 
            this.nhanTongQuan.Name = "nhanTongQuan";
            this.nhanTongQuan.Size = new System.Drawing.Size(1285, 17);
            this.nhanTongQuan.Spring = true;
            // 
            // nhanCsdl
            // 
            this.nhanCsdl.Name = "nhanCsdl";
            this.nhanCsdl.Size = new System.Drawing.Size(0, 17);
            // 
            // pnlThan
            // 
            this.pnlThan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.pnlThan.Controls.Add(this.luoi);
            this.pnlThan.Controls.Add(this.pnlLoc);
            this.pnlThan.Controls.Add(this.lblSoDong);
            this.pnlThan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlThan.Location = new System.Drawing.Point(0, 195);
            this.pnlThan.Name = "pnlThan";
            this.pnlThan.Size = new System.Drawing.Size(1300, 603);
            this.pnlThan.TabIndex = 0;
            // 
            // luoi
            // 
            this.luoi.AllowUserToAddRows = false;
            this.luoi.AllowUserToDeleteRows = false;
            this.luoi.AllowUserToResizeRows = false;
            this.luoi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.luoi.BackgroundColor = System.Drawing.Color.White;
            this.luoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.luoi.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.luoi.ColumnHeadersHeight = 36;
            this.luoi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.luoi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cotMaDanhBo,
            this.cotTenKhachHang,
            this.cotDiaChi,
            this.cotTenTuyen,
            this.cotChiSoCu,
            this.cotChiSoMoi,
            this.cotTieuThu,
            this.cotSoHoaDon,
            this.cotTrangThaiHoaDon});
            this.luoi.ContextMenuStrip = this.ctxLuoi;
            this.luoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.luoi.EnableHeadersVisualStyles = false;
            this.luoi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(224)))));
            this.luoi.Location = new System.Drawing.Point(0, 96);
            this.luoi.MultiSelect = false;
            this.luoi.Name = "luoi";
            this.luoi.ReadOnly = true;
            this.luoi.RowHeadersVisible = false;
            this.luoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.luoi.Size = new System.Drawing.Size(1300, 483);
            this.luoi.TabIndex = 0;
            this.luoi.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Luoi_CellDoubleClick);
            this.luoi.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.Luoi_CellFormatting);
            this.luoi.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.luoi_CellMouseDown);
            // 
            // cotMaDanhBo
            // 
            this.cotMaDanhBo.DataPropertyName = "MaDanhBo";
            this.cotMaDanhBo.FillWeight = 13F;
            this.cotMaDanhBo.HeaderText = "Mã danh bộ";
            this.cotMaDanhBo.MinimumWidth = 110;
            this.cotMaDanhBo.Name = "cotMaDanhBo";
            this.cotMaDanhBo.ReadOnly = true;
            // 
            // cotTenKhachHang
            // 
            this.cotTenKhachHang.DataPropertyName = "TenKhachHang";
            this.cotTenKhachHang.FillWeight = 20F;
            this.cotTenKhachHang.HeaderText = "Khách hàng";
            this.cotTenKhachHang.MinimumWidth = 150;
            this.cotTenKhachHang.Name = "cotTenKhachHang";
            this.cotTenKhachHang.ReadOnly = true;
            // 
            // cotDiaChi
            // 
            this.cotDiaChi.DataPropertyName = "DiaChi";
            this.cotDiaChi.FillWeight = 22F;
            this.cotDiaChi.HeaderText = "Địa chỉ";
            this.cotDiaChi.MinimumWidth = 160;
            this.cotDiaChi.Name = "cotDiaChi";
            this.cotDiaChi.ReadOnly = true;
            // 
            // cotTenTuyen
            // 
            this.cotTenTuyen.DataPropertyName = "TenTuyen";
            this.cotTenTuyen.FillWeight = 15F;
            this.cotTenTuyen.HeaderText = "Tuyến";
            this.cotTenTuyen.MinimumWidth = 120;
            this.cotTenTuyen.Name = "cotTenTuyen";
            this.cotTenTuyen.ReadOnly = true;
            // 
            // cotChiSoCu
            // 
            this.cotChiSoCu.DataPropertyName = "ChiSoCu";
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle13.Format = "#,##0";
            this.cotChiSoCu.DefaultCellStyle = dataGridViewCellStyle13;
            this.cotChiSoCu.FillWeight = 11F;
            this.cotChiSoCu.HeaderText = "Chỉ số cũ";
            this.cotChiSoCu.MinimumWidth = 100;
            this.cotChiSoCu.Name = "cotChiSoCu";
            this.cotChiSoCu.ReadOnly = true;
            // 
            // cotChiSoMoi
            // 
            this.cotChiSoMoi.DataPropertyName = "ChiSoMoi";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle14.Format = "#,##0";
            this.cotChiSoMoi.DefaultCellStyle = dataGridViewCellStyle14;
            this.cotChiSoMoi.FillWeight = 11F;
            this.cotChiSoMoi.HeaderText = "Chỉ số mới";
            this.cotChiSoMoi.MinimumWidth = 100;
            this.cotChiSoMoi.Name = "cotChiSoMoi";
            this.cotChiSoMoi.ReadOnly = true;
            // 
            // cotTieuThu
            // 
            this.cotTieuThu.DataPropertyName = "TieuThu";
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle15.Format = "#,##0";
            this.cotTieuThu.DefaultCellStyle = dataGridViewCellStyle15;
            this.cotTieuThu.FillWeight = 10F;
            this.cotTieuThu.HeaderText = "Tiêu thụ";
            this.cotTieuThu.MinimumWidth = 95;
            this.cotTieuThu.Name = "cotTieuThu";
            this.cotTieuThu.ReadOnly = true;
            // 
            // cotSoHoaDon
            // 
            this.cotSoHoaDon.DataPropertyName = "SoHoaDon";
            this.cotSoHoaDon.FillWeight = 13F;
            this.cotSoHoaDon.HeaderText = "Số hóa đơn";
            this.cotSoHoaDon.MinimumWidth = 110;
            this.cotSoHoaDon.Name = "cotSoHoaDon";
            this.cotSoHoaDon.ReadOnly = true;
            // 
            // cotTrangThaiHoaDon
            // 
            this.cotTrangThaiHoaDon.DataPropertyName = "TrangThaiHoaDon";
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.cotTrangThaiHoaDon.DefaultCellStyle = dataGridViewCellStyle16;
            this.cotTrangThaiHoaDon.FillWeight = 12F;
            this.cotTrangThaiHoaDon.HeaderText = "Hóa đơn";
            this.cotTrangThaiHoaDon.MinimumWidth = 100;
            this.cotTrangThaiHoaDon.Name = "cotTrangThaiHoaDon";
            this.cotTrangThaiHoaDon.ReadOnly = true;
            // 
            // pnlLoc
            // 
            this.pnlLoc.BackColor = System.Drawing.Color.White;
            this.pnlLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoc.Controls.Add(this.lblTieuDeLuoi);
            this.pnlLoc.Controls.Add(this.lblTim);
            this.pnlLoc.Controls.Add(this.txtTim);
            this.pnlLoc.Controls.Add(this.lblTuyen);
            this.pnlLoc.Controls.Add(this.cboTuyen);
            this.pnlLoc.Controls.Add(this.lblTrangThai);
            this.pnlLoc.Controls.Add(this.cboTrangThai);
            this.pnlLoc.Controls.Add(this.btnGhiChiSo);
            this.pnlLoc.Controls.Add(this.btnLapHoaDon);
            this.pnlLoc.Controls.Add(this.btnThuTien);
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.Location = new System.Drawing.Point(0, 0);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1300, 96);
            this.pnlLoc.TabIndex = 1;
            // 
            // lblTieuDeLuoi
            // 
            this.lblTieuDeLuoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblTieuDeLuoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.lblTieuDeLuoi.Location = new System.Drawing.Point(18, 10);
            this.lblTieuDeLuoi.Name = "lblTieuDeLuoi";
            this.lblTieuDeLuoi.Size = new System.Drawing.Size(420, 24);
            this.lblTieuDeLuoi.TabIndex = 0;
            this.lblTieuDeLuoi.Text = "Sổ ghi chỉ số của kỳ đang chọn";
            this.lblTieuDeLuoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTim
            // 
            this.lblTim.Location = new System.Drawing.Point(18, 40);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(346, 22);
            this.lblTim.TabIndex = 1;
            this.lblTim.Text = "Tìm theo danh bộ, tên khách hoặc địa chỉ";
            this.lblTim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(18, 62);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(330, 25);
            this.txtTim.TabIndex = 2;
            this.txtTim.TextChanged += new System.EventHandler(this.TxtTim_TextChanged);
            // 
            // lblTuyen
            // 
            this.lblTuyen.Location = new System.Drawing.Point(366, 40);
            this.lblTuyen.Name = "lblTuyen";
            this.lblTuyen.Size = new System.Drawing.Size(200, 20);
            this.lblTuyen.TabIndex = 3;
            this.lblTuyen.Text = "Tuyến đọc";
            this.lblTuyen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboTuyen
            // 
            this.cboTuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTuyen.Location = new System.Drawing.Point(366, 62);
            this.cboTuyen.Name = "cboTuyen";
            this.cboTuyen.Size = new System.Drawing.Size(220, 25);
            this.cboTuyen.TabIndex = 4;
            this.cboTuyen.SelectedIndexChanged += new System.EventHandler(this.CboTuyen_SelectedIndexChanged);
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(604, 40);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(200, 20);
            this.lblTrangThai.TabIndex = 5;
            this.lblTrangThai.Text = "Tình trạng hóa đơn";
            this.lblTrangThai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Location = new System.Drawing.Point(604, 62);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(190, 25);
            this.cboTrangThai.TabIndex = 6;
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.CboTrangThai_SelectedIndexChanged);
            // 
            // btnGhiChiSo
            // 
            this.btnGhiChiSo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.btnGhiChiSo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGhiChiSo.FlatAppearance.BorderSize = 0;
            this.btnGhiChiSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGhiChiSo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnGhiChiSo.ForeColor = System.Drawing.Color.White;
            this.btnGhiChiSo.Location = new System.Drawing.Point(812, 58);
            this.btnGhiChiSo.Name = "btnGhiChiSo";
            this.btnGhiChiSo.Size = new System.Drawing.Size(150, 30);
            this.btnGhiChiSo.TabIndex = 7;
            this.btnGhiChiSo.Text = "Ghi chỉ số (F2)";
            this.btnGhiChiSo.UseVisualStyleBackColor = false;
            this.btnGhiChiSo.Click += new System.EventHandler(this.BtnGhiChiSo_Click);
            // 
            // btnLapHoaDon
            // 
            this.btnLapHoaDon.BackColor = System.Drawing.Color.White;
            this.btnLapHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLapHoaDon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(224)))));
            this.btnLapHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLapHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnLapHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(34)))), ((int)(((byte)(43)))));
            this.btnLapHoaDon.Location = new System.Drawing.Point(972, 58);
            this.btnLapHoaDon.Name = "btnLapHoaDon";
            this.btnLapHoaDon.Size = new System.Drawing.Size(156, 30);
            this.btnLapHoaDon.TabIndex = 8;
            this.btnLapHoaDon.Text = "Lập hóa đơn (F3)";
            this.btnLapHoaDon.UseVisualStyleBackColor = false;
            this.btnLapHoaDon.Click += new System.EventHandler(this.BtnLapHoaDon_Click);
            // 
            // btnThuTien
            // 
            this.btnThuTien.BackColor = System.Drawing.Color.White;
            this.btnThuTien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThuTien.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(224)))));
            this.btnThuTien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThuTien.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnThuTien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(34)))), ((int)(((byte)(43)))));
            this.btnThuTien.Location = new System.Drawing.Point(1138, 58);
            this.btnThuTien.Name = "btnThuTien";
            this.btnThuTien.Size = new System.Drawing.Size(140, 30);
            this.btnThuTien.TabIndex = 9;
            this.btnThuTien.Text = "Thu tiền (F4)";
            this.btnThuTien.UseVisualStyleBackColor = false;
            this.btnThuTien.Click += new System.EventHandler(this.BtnThuTien_Click);
            // 
            // lblSoDong
            // 
            this.lblSoDong.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSoDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(116)))), ((int)(((byte)(128)))));
            this.lblSoDong.Location = new System.Drawing.Point(0, 579);
            this.lblSoDong.Name = "lblSoDong";
            this.lblSoDong.Size = new System.Drawing.Size(1300, 24);
            this.lblSoDong.TabIndex = 2;
            this.lblSoDong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlKy
            // 
            this.pnlKy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.pnlKy.Controls.Add(this.lblNhanKy);
            this.pnlKy.Controls.Add(this.cboKy);
            this.pnlKy.Controls.Add(this.lblTinhTrangKy);
            this.pnlKy.Controls.Add(this.btnMoKy);
            this.pnlKy.Controls.Add(this.btnChotKy);
            this.pnlKy.Controls.Add(this.pnlDaGhi);
            this.pnlKy.Controls.Add(this.pnlHoaDon);
            this.pnlKy.Controls.Add(this.pnlDaThu);
            this.pnlKy.Controls.Add(this.pnlConNo);
            this.pnlKy.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKy.Location = new System.Drawing.Point(0, 25);
            this.pnlKy.Name = "pnlKy";
            this.pnlKy.Size = new System.Drawing.Size(1300, 170);
            this.pnlKy.TabIndex = 1;
            // 
            // lblNhanKy
            // 
            this.lblNhanKy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblNhanKy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblNhanKy.Location = new System.Drawing.Point(24, 14);
            this.lblNhanKy.Name = "lblNhanKy";
            this.lblNhanKy.Size = new System.Drawing.Size(320, 20);
            this.lblNhanKy.TabIndex = 0;
            this.lblNhanKy.Text = "KỲ GHI SỐ ĐANG LÀM VIỆC";
            this.lblNhanKy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboKy
            // 
            this.cboKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKy.Location = new System.Drawing.Point(24, 38);
            this.cboKy.Name = "cboKy";
            this.cboKy.Size = new System.Drawing.Size(236, 25);
            this.cboKy.TabIndex = 1;
            this.cboKy.SelectedIndexChanged += new System.EventHandler(this.CboKy_SelectedIndexChanged);
            // 
            // lblTinhTrangKy
            // 
            this.lblTinhTrangKy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblTinhTrangKy.ForeColor = System.Drawing.Color.White;
            this.lblTinhTrangKy.Location = new System.Drawing.Point(266, 40);
            this.lblTinhTrangKy.Name = "lblTinhTrangKy";
            this.lblTinhTrangKy.Size = new System.Drawing.Size(88, 24);
            this.lblTinhTrangKy.TabIndex = 2;
            this.lblTinhTrangKy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnMoKy
            // 
            this.btnMoKy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.btnMoKy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMoKy.FlatAppearance.BorderSize = 0;
            this.btnMoKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoKy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnMoKy.ForeColor = System.Drawing.Color.White;
            this.btnMoKy.Location = new System.Drawing.Point(24, 76);
            this.btnMoKy.Name = "btnMoKy";
            this.btnMoKy.Size = new System.Drawing.Size(126, 30);
            this.btnMoKy.TabIndex = 3;
            this.btnMoKy.Text = "Mở kỳ mới";
            this.btnMoKy.UseVisualStyleBackColor = false;
            this.btnMoKy.Click += new System.EventHandler(this.BtnMoKy_Click);
            // 
            // btnChotKy
            // 
            this.btnChotKy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.btnChotKy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChotKy.FlatAppearance.BorderSize = 0;
            this.btnChotKy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChotKy.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnChotKy.ForeColor = System.Drawing.Color.White;
            this.btnChotKy.Location = new System.Drawing.Point(158, 76);
            this.btnChotKy.Name = "btnChotKy";
            this.btnChotKy.Size = new System.Drawing.Size(126, 30);
            this.btnChotKy.TabIndex = 4;
            this.btnChotKy.Text = "Chốt kỳ (F7)";
            this.btnChotKy.UseVisualStyleBackColor = false;
            this.btnChotKy.Click += new System.EventHandler(this.BtnChotKy_Click);
            // 
            // pnlDaGhi
            // 
            this.pnlDaGhi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(83)))), ((int)(((byte)(126)))));
            this.pnlDaGhi.Controls.Add(this.lblNhanDaGhi);
            this.pnlDaGhi.Controls.Add(this.lblSoDaGhi);
            this.pnlDaGhi.Controls.Add(this.lblPhuDaGhi);
            this.pnlDaGhi.Location = new System.Drawing.Point(360, 20);
            this.pnlDaGhi.Name = "pnlDaGhi";
            this.pnlDaGhi.Size = new System.Drawing.Size(224, 120);
            this.pnlDaGhi.TabIndex = 5;
            // 
            // lblNhanDaGhi
            // 
            this.lblNhanDaGhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblNhanDaGhi.Location = new System.Drawing.Point(16, 14);
            this.lblNhanDaGhi.Name = "lblNhanDaGhi";
            this.lblNhanDaGhi.Size = new System.Drawing.Size(206, 22);
            this.lblNhanDaGhi.TabIndex = 0;
            this.lblNhanDaGhi.Text = "Đã ghi chỉ số";
            this.lblNhanDaGhi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSoDaGhi
            // 
            this.lblSoDaGhi.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblSoDaGhi.ForeColor = System.Drawing.Color.White;
            this.lblSoDaGhi.Location = new System.Drawing.Point(16, 38);
            this.lblSoDaGhi.Name = "lblSoDaGhi";
            this.lblSoDaGhi.Size = new System.Drawing.Size(206, 42);
            this.lblSoDaGhi.TabIndex = 1;
            this.lblSoDaGhi.Text = "0";
            this.lblSoDaGhi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPhuDaGhi
            // 
            this.lblPhuDaGhi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblPhuDaGhi.Location = new System.Drawing.Point(16, 84);
            this.lblPhuDaGhi.Name = "lblPhuDaGhi";
            this.lblPhuDaGhi.Size = new System.Drawing.Size(206, 22);
            this.lblPhuDaGhi.TabIndex = 2;
            this.lblPhuDaGhi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlHoaDon
            // 
            this.pnlHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(83)))), ((int)(((byte)(126)))));
            this.pnlHoaDon.Controls.Add(this.lblNhanHoaDon);
            this.pnlHoaDon.Controls.Add(this.lblSoHoaDon);
            this.pnlHoaDon.Controls.Add(this.lblPhuHoaDon);
            this.pnlHoaDon.Location = new System.Drawing.Point(596, 20);
            this.pnlHoaDon.Name = "pnlHoaDon";
            this.pnlHoaDon.Size = new System.Drawing.Size(224, 120);
            this.pnlHoaDon.TabIndex = 6;
            // 
            // lblNhanHoaDon
            // 
            this.lblNhanHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblNhanHoaDon.Location = new System.Drawing.Point(16, 14);
            this.lblNhanHoaDon.Name = "lblNhanHoaDon";
            this.lblNhanHoaDon.Size = new System.Drawing.Size(206, 22);
            this.lblNhanHoaDon.TabIndex = 0;
            this.lblNhanHoaDon.Text = "Đã lập hóa đơn";
            this.lblNhanHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSoHoaDon
            // 
            this.lblSoHoaDon.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblSoHoaDon.ForeColor = System.Drawing.Color.White;
            this.lblSoHoaDon.Location = new System.Drawing.Point(16, 38);
            this.lblSoHoaDon.Name = "lblSoHoaDon";
            this.lblSoHoaDon.Size = new System.Drawing.Size(206, 42);
            this.lblSoHoaDon.TabIndex = 1;
            this.lblSoHoaDon.Text = "0";
            this.lblSoHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPhuHoaDon
            // 
            this.lblPhuHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblPhuHoaDon.Location = new System.Drawing.Point(16, 84);
            this.lblPhuHoaDon.Name = "lblPhuHoaDon";
            this.lblPhuHoaDon.Size = new System.Drawing.Size(206, 22);
            this.lblPhuHoaDon.TabIndex = 2;
            this.lblPhuHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDaThu
            // 
            this.pnlDaThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(83)))), ((int)(((byte)(126)))));
            this.pnlDaThu.Controls.Add(this.lblNhanDaThu);
            this.pnlDaThu.Controls.Add(this.lblSoDaThu);
            this.pnlDaThu.Controls.Add(this.lblPhuDaThu);
            this.pnlDaThu.Location = new System.Drawing.Point(832, 20);
            this.pnlDaThu.Name = "pnlDaThu";
            this.pnlDaThu.Size = new System.Drawing.Size(224, 120);
            this.pnlDaThu.TabIndex = 7;
            // 
            // lblNhanDaThu
            // 
            this.lblNhanDaThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblNhanDaThu.Location = new System.Drawing.Point(16, 14);
            this.lblNhanDaThu.Name = "lblNhanDaThu";
            this.lblNhanDaThu.Size = new System.Drawing.Size(206, 22);
            this.lblNhanDaThu.TabIndex = 0;
            this.lblNhanDaThu.Text = "Đã thu tiền";
            this.lblNhanDaThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSoDaThu
            // 
            this.lblSoDaThu.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblSoDaThu.ForeColor = System.Drawing.Color.White;
            this.lblSoDaThu.Location = new System.Drawing.Point(16, 38);
            this.lblSoDaThu.Name = "lblSoDaThu";
            this.lblSoDaThu.Size = new System.Drawing.Size(206, 42);
            this.lblSoDaThu.TabIndex = 1;
            this.lblSoDaThu.Text = "0";
            this.lblSoDaThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPhuDaThu
            // 
            this.lblPhuDaThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblPhuDaThu.Location = new System.Drawing.Point(16, 84);
            this.lblPhuDaThu.Name = "lblPhuDaThu";
            this.lblPhuDaThu.Size = new System.Drawing.Size(206, 22);
            this.lblPhuDaThu.TabIndex = 2;
            this.lblPhuDaThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlConNo
            // 
            this.pnlConNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(83)))), ((int)(((byte)(126)))));
            this.pnlConNo.Controls.Add(this.lblNhanConNo);
            this.pnlConNo.Controls.Add(this.lblSoConNo);
            this.pnlConNo.Controls.Add(this.lblPhuConNo);
            this.pnlConNo.Location = new System.Drawing.Point(1068, 20);
            this.pnlConNo.Name = "pnlConNo";
            this.pnlConNo.Size = new System.Drawing.Size(224, 120);
            this.pnlConNo.TabIndex = 8;
            // 
            // lblNhanConNo
            // 
            this.lblNhanConNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblNhanConNo.Location = new System.Drawing.Point(16, 14);
            this.lblNhanConNo.Name = "lblNhanConNo";
            this.lblNhanConNo.Size = new System.Drawing.Size(206, 22);
            this.lblNhanConNo.TabIndex = 0;
            this.lblNhanConNo.Text = "Còn phải thu";
            this.lblNhanConNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSoConNo
            // 
            this.lblSoConNo.Font = new System.Drawing.Font("Segoe UI Semibold", 18F);
            this.lblSoConNo.ForeColor = System.Drawing.Color.White;
            this.lblSoConNo.Location = new System.Drawing.Point(16, 38);
            this.lblSoConNo.Name = "lblSoConNo";
            this.lblSoConNo.Size = new System.Drawing.Size(206, 42);
            this.lblSoConNo.TabIndex = 1;
            this.lblSoConNo.Text = "0";
            this.lblSoConNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPhuConNo
            // 
            this.lblPhuConNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblPhuConNo.Location = new System.Drawing.Point(16, 84);
            this.lblPhuConNo.Name = "lblPhuConNo";
            this.lblPhuConNo.Size = new System.Drawing.Size(206, 22);
            this.lblPhuConNo.TabIndex = 2;
            this.lblPhuConNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ctxLuoi
            // 
            this.ctxLuoi.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ctxHuyHoaDon});
            this.ctxLuoi.Name = "ctxLuoi";
            this.ctxLuoi.Size = new System.Drawing.Size(181, 48);
            // 
            // ctxHuyHoaDon
            // 
            this.ctxHuyHoaDon.Name = "ctxHuyHoaDon";
            this.ctxHuyHoaDon.Size = new System.Drawing.Size(180, 22);
            this.ctxHuyHoaDon.Text = "Hủy hóa đơn";
            this.ctxHuyHoaDon.Click += new System.EventHandler(this.ctxHuyHoaDon_Click);
            // 
            // CuaSoChinh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(1300, 820);
            this.Controls.Add(this.pnlThan);
            this.Controls.Add(this.pnlKy);
            this.Controls.Add(this.menuChinh);
            this.Controls.Add(this.thanhTrangThai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(34)))), ((int)(((byte)(43)))));
            this.MainMenuStrip = this.menuChinh;
            this.MinimumSize = new System.Drawing.Size(1180, 700);
            this.Name = "CuaSoChinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý thu phí cấp nước sạch - Nhóm 11 - IT09.064.N11";
            this.Load += new System.EventHandler(this.CuaSoChinh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nguonDuLieu)).EndInit();
            this.menuChinh.ResumeLayout(false);
            this.menuChinh.PerformLayout();
            this.thanhTrangThai.ResumeLayout(false);
            this.thanhTrangThai.PerformLayout();
            this.pnlThan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).EndInit();
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.pnlKy.ResumeLayout(false);
            this.pnlDaGhi.ResumeLayout(false);
            this.pnlHoaDon.ResumeLayout(false);
            this.pnlDaThu.ResumeLayout(false);
            this.pnlConNo.ResumeLayout(false);
            this.ctxLuoi.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer timerTimKiem;
        private System.Windows.Forms.BindingSource nguonDuLieu;
        private System.Windows.Forms.MenuStrip menuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuDoiMatKhau;
        private System.Windows.Forms.ToolStripSeparator tach1;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuKhachHang;
        private System.Windows.Forms.ToolStripMenuItem mnuTuyenDoc;
        private System.Windows.Forms.ToolStripMenuItem mnuDoiTuong;
        private System.Windows.Forms.ToolStripMenuItem mnuBieuGia;
        private System.Windows.Forms.ToolStripSeparator tach2;
        private System.Windows.Forms.ToolStripMenuItem mnuNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnuNghiepVu;
        private System.Windows.Forms.ToolStripMenuItem mnuGhiChiSo;
        private System.Windows.Forms.ToolStripMenuItem mnuLapHoaDon;
        private System.Windows.Forms.ToolStripMenuItem mnuThuTien;
        private System.Windows.Forms.ToolStripSeparator tach3;
        private System.Windows.Forms.ToolStripMenuItem mnuMoKy;
        private System.Windows.Forms.ToolStripMenuItem mnuChotKy;
        private System.Windows.Forms.ToolStripSeparator tach4;
        private System.Windows.Forms.ToolStripMenuItem mnuHuyHoaDon;
        private System.Windows.Forms.ToolStripMenuItem mnuTraCuu;
        private System.Windows.Forms.ToolStripMenuItem mnuTraCuuHoaDon;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuTuoiNo;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.ToolStripSeparator tach5;
        private System.Windows.Forms.ToolStripMenuItem mnuNapLai;
        private System.Windows.Forms.ToolStripMenuItem mnuTroGiup;
        private System.Windows.Forms.ToolStripMenuItem mnuPhimTat;
        private System.Windows.Forms.ToolStripMenuItem mnuGioiThieu;
        private System.Windows.Forms.StatusStrip thanhTrangThai;
        private System.Windows.Forms.ToolStripStatusLabel nhanNguoiTruc;
        private System.Windows.Forms.ToolStripStatusLabel nhanTongQuan;
        private System.Windows.Forms.ToolStripStatusLabel nhanCsdl;
        private System.Windows.Forms.Panel pnlThan;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotMaDanhBo;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotTenKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotTenTuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotChiSoCu;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotChiSoMoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotTieuThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotSoHoaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn cotTrangThaiHoaDon;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lblTieuDeLuoi;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblTuyen;
        private System.Windows.Forms.ComboBox cboTuyen;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnGhiChiSo;
        private System.Windows.Forms.Button btnLapHoaDon;
        private System.Windows.Forms.Button btnThuTien;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Panel pnlKy;
        private System.Windows.Forms.Label lblNhanKy;
        private System.Windows.Forms.ComboBox cboKy;
        private System.Windows.Forms.Label lblTinhTrangKy;
        private System.Windows.Forms.Button btnMoKy;
        private System.Windows.Forms.Button btnChotKy;
        private System.Windows.Forms.Panel pnlDaGhi;
        private System.Windows.Forms.Label lblNhanDaGhi;
        private System.Windows.Forms.Label lblSoDaGhi;
        private System.Windows.Forms.Label lblPhuDaGhi;
        private System.Windows.Forms.Panel pnlHoaDon;
        private System.Windows.Forms.Label lblNhanHoaDon;
        private System.Windows.Forms.Label lblSoHoaDon;
        private System.Windows.Forms.Label lblPhuHoaDon;
        private System.Windows.Forms.Panel pnlDaThu;
        private System.Windows.Forms.Label lblNhanDaThu;
        private System.Windows.Forms.Label lblSoDaThu;
        private System.Windows.Forms.Label lblPhuDaThu;
        private System.Windows.Forms.Panel pnlConNo;
        private System.Windows.Forms.Label lblNhanConNo;
        private System.Windows.Forms.Label lblSoConNo;
        private System.Windows.Forms.Label lblPhuConNo;
        private System.Windows.Forms.ContextMenuStrip ctxLuoi;
        private System.Windows.Forms.ToolStripMenuItem ctxHuyHoaDon;
    }
}
