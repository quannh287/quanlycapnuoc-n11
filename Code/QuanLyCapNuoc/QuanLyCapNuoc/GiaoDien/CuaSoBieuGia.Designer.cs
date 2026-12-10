namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoBieuGia
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlLuoi = new System.Windows.Forms.Panel();
            this.luoi = new System.Windows.Forms.DataGridView();
            this.colDoiTuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHieuLucTu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMucDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHienTrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblDoiTuong = new System.Windows.Forms.Label();
            this.cboDoiTuong = new System.Windows.Forms.ComboBox();
            this.chkHienHanh = new System.Windows.Forms.CheckBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.pnlThu = new System.Windows.Forms.Panel();
            this.lblThuTinh = new System.Windows.Forms.Label();
            this.lblGiaiThichThu = new System.Windows.Forms.Label();
            this.lblTieuThu = new System.Windows.Forms.Label();
            this.numTieuThu = new System.Windows.Forms.NumericUpDown();
            this.lblNhanKhau = new System.Windows.Forms.Label();
            this.numNhanKhau = new System.Windows.Forms.NumericUpDown();
            this.btnThuTinh = new System.Windows.Forms.Button();
            this.luoiThu = new System.Windows.Forms.DataGridView();
            this.colBacThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMucDungThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoM3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGiaThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTongThu = new System.Windows.Forms.Label();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnlLuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).BeginInit();
            this.pnlTieuDe.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.pnlThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTieuThu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNhanKhau)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.luoiThu)).BeginInit();
            this.SuspendLayout();
            //
            // pnlLuoi
            //
            this.pnlLuoi.BackColor = System.Drawing.Color.White;
            this.pnlLuoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLuoi.Controls.Add(this.luoi);
            this.pnlLuoi.Location = new System.Drawing.Point(20, 176);
            this.pnlLuoi.Name = "pnlLuoi";
            this.pnlLuoi.Size = new System.Drawing.Size(690, 400);
            this.pnlLuoi.TabIndex = 0;
            //
            // luoi
            //
            this.luoi.AllowUserToAddRows = false;
            this.luoi.AllowUserToDeleteRows = false;
            this.luoi.AllowUserToResizeRows = false;
            this.luoi.BackgroundColor = System.Drawing.Color.White;
            this.luoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.luoi.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.luoi.ColumnHeadersHeight = 36;
            this.luoi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.luoi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDoiTuong,
            this.colHieuLucTu,
            this.colBac,
            this.colMucDung,
            this.colDonGia,
            this.colHienTrang});
            this.luoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.luoi.EnableHeadersVisualStyles = false;
            this.luoi.GridColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.luoi.Location = new System.Drawing.Point(0, 0);
            this.luoi.MultiSelect = false;
            this.luoi.Name = "luoi";
            this.luoi.ReadOnly = true;
            this.luoi.RowHeadersVisible = false;
            this.luoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.luoi.Size = new System.Drawing.Size(688, 398);
            this.luoi.TabIndex = 0;
            this.luoi.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Luoi_CellDoubleClick);
            this.luoi.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.Luoi_CellFormatting);
            //
            // colDoiTuong
            //
            this.colDoiTuong.DataPropertyName = "TenDoiTuong";
            this.colDoiTuong.HeaderText = "Đối tượng";
            this.colDoiTuong.Name = "colDoiTuong";
            this.colDoiTuong.FillWeight = 24F;
            //
            // colHieuLucTu
            //
            this.colHieuLucTu.DataPropertyName = "NgayHieuLucChu";
            this.colHieuLucTu.HeaderText = "Hiệu lực từ";
            this.colHieuLucTu.Name = "colHieuLucTu";
            this.colHieuLucTu.FillWeight = 16F;
            //
            // colBac
            //
            this.colBac.DataPropertyName = "Bac";
            this.colBac.HeaderText = "Bậc";
            this.colBac.Name = "colBac";
            this.colBac.FillWeight = 8F;
            //
            // colMucDung
            //
            this.colMucDung.DataPropertyName = "KhoangChu";
            this.colMucDung.HeaderText = "Mức dùng";
            this.colMucDung.Name = "colMucDung";
            this.colMucDung.FillWeight = 18F;
            //
            // colDonGia
            //
            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.FillWeight = 16F;
            //
            // colHienTrang
            //
            this.colHienTrang.DataPropertyName = "HienTrangChu";
            this.colHienTrang.HeaderText = "Hiện trạng";
            this.colHienTrang.Name = "colHienTrang";
            this.colHienTrang.FillWeight = 16F;
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Controls.Add(this.lblPhuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1180, 84);
            this.pnlTieuDe.TabIndex = 1;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(24, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1132, 32);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Biểu giá nước theo bậc";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPhuDe
            //
            this.lblPhuDe.AutoSize = false;
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(0x3F, 0xA7, 0xA0);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(1132, 22);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Đổi giá là thêm đợt mới theo ngày hiệu lực, không sửa đợt cũ, nhờ vậy tính lại h" +
    "óa đơn tháng trước vẫn ra đúng số cũ.";
            this.lblPhuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlLoc
            //
            this.pnlLoc.BackColor = System.Drawing.Color.White;
            this.pnlLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoc.Controls.Add(this.lblDoiTuong);
            this.pnlLoc.Controls.Add(this.cboDoiTuong);
            this.pnlLoc.Controls.Add(this.chkHienHanh);
            this.pnlLoc.Controls.Add(this.btnThem);
            this.pnlLoc.Controls.Add(this.btnSua);
            this.pnlLoc.Controls.Add(this.btnXoa);
            this.pnlLoc.Location = new System.Drawing.Point(20, 100);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1140, 62);
            this.pnlLoc.TabIndex = 2;
            //
            // lblDoiTuong
            //
            this.lblDoiTuong.AutoSize = false;
            this.lblDoiTuong.Location = new System.Drawing.Point(16, 8);
            this.lblDoiTuong.Name = "lblDoiTuong";
            this.lblDoiTuong.Size = new System.Drawing.Size(200, 18);
            this.lblDoiTuong.TabIndex = 0;
            this.lblDoiTuong.Text = "Đối tượng sử dụng";
            this.lblDoiTuong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboDoiTuong
            //
            this.cboDoiTuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoiTuong.Location = new System.Drawing.Point(16, 28);
            this.cboDoiTuong.Name = "cboDoiTuong";
            this.cboDoiTuong.Size = new System.Drawing.Size(250, 26);
            this.cboDoiTuong.TabIndex = 1;
            //
            // chkHienHanh
            //
            this.chkHienHanh.AutoSize = false;
            this.chkHienHanh.Location = new System.Drawing.Point(290, 30);
            this.chkHienHanh.Name = "chkHienHanh";
            this.chkHienHanh.Size = new System.Drawing.Size(260, 20);
            this.chkHienHanh.TabIndex = 2;
            this.chkHienHanh.Text = "Chỉ hiện đợt giá đang áp dụng";
            //
            // btnXoa
            //
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.Location = new System.Drawing.Point(984, 18);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(140, 30);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa (Delete)";
            this.btnXoa.UseVisualStyleBackColor = false;
            //
            // btnSua
            //
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.Location = new System.Drawing.Point(832, 18);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(144, 30);
            this.btnSua.TabIndex = 4;
            this.btnSua.Text = "Sửa (Enter)";
            this.btnSua.UseVisualStyleBackColor = false;
            //
            // btnThem
            //
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.Location = new System.Drawing.Point(656, 18);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(168, 30);
            this.btnThem.TabIndex = 3;
            this.btnThem.Text = "Thêm bậc (Insert)";
            this.btnThem.UseVisualStyleBackColor = false;
            //
            // pnlThu
            //
            this.pnlThu.BackColor = System.Drawing.Color.White;
            this.pnlThu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThu.Controls.Add(this.lblThuTinh);
            this.pnlThu.Controls.Add(this.lblGiaiThichThu);
            this.pnlThu.Controls.Add(this.lblTieuThu);
            this.pnlThu.Controls.Add(this.numTieuThu);
            this.pnlThu.Controls.Add(this.lblNhanKhau);
            this.pnlThu.Controls.Add(this.numNhanKhau);
            this.pnlThu.Controls.Add(this.btnThuTinh);
            this.pnlThu.Controls.Add(this.luoiThu);
            this.pnlThu.Controls.Add(this.lblTongThu);
            this.pnlThu.Location = new System.Drawing.Point(740, 176);
            this.pnlThu.Name = "pnlThu";
            this.pnlThu.Size = new System.Drawing.Size(480, 400);
            this.pnlThu.TabIndex = 3;
            //
            // lblThuTinh
            //
            this.lblThuTinh.AutoSize = false;
            this.lblThuTinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblThuTinh.ForeColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.lblThuTinh.Location = new System.Drawing.Point(16, 12);
            this.lblThuTinh.Name = "lblThuTinh";
            this.lblThuTinh.Size = new System.Drawing.Size(300, 24);
            this.lblThuTinh.TabIndex = 0;
            this.lblThuTinh.Text = "Thử tính tiền nước";
            this.lblThuTinh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblGiaiThichThu
            //
            this.lblGiaiThichThu.AutoSize = false;
            this.lblGiaiThichThu.Location = new System.Drawing.Point(16, 38);
            this.lblGiaiThichThu.Name = "lblGiaiThichThu";
            this.lblGiaiThichThu.Size = new System.Drawing.Size(446, 50);
            this.lblGiaiThichThu.TabIndex = 1;
            this.lblGiaiThichThu.Text = "Gõ một mức tiêu thụ giả định để xem tiền nước chia ra từng bậc.";
            this.lblGiaiThichThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTieuThu
            //
            this.lblTieuThu.AutoSize = false;
            this.lblTieuThu.Location = new System.Drawing.Point(16, 96);
            this.lblTieuThu.Name = "lblTieuThu";
            this.lblTieuThu.Size = new System.Drawing.Size(130, 18);
            this.lblTieuThu.TabIndex = 2;
            this.lblTieuThu.Text = "Tiêu thụ (m³)";
            this.lblTieuThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numTieuThu
            //
            this.numTieuThu.DecimalPlaces = 0;
            this.numTieuThu.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numTieuThu.Location = new System.Drawing.Point(16, 116);
            this.numTieuThu.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numTieuThu.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTieuThu.Name = "numTieuThu";
            this.numTieuThu.Size = new System.Drawing.Size(120, 26);
            this.numTieuThu.TabIndex = 3;
            this.numTieuThu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numTieuThu.ThousandsSeparator = true;
            //
            // lblNhanKhau
            //
            this.lblNhanKhau.AutoSize = false;
            this.lblNhanKhau.Location = new System.Drawing.Point(154, 96);
            this.lblNhanKhau.Name = "lblNhanKhau";
            this.lblNhanKhau.Size = new System.Drawing.Size(150, 18);
            this.lblNhanKhau.TabIndex = 4;
            this.lblNhanKhau.Text = "Số nhân khẩu";
            this.lblNhanKhau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numNhanKhau
            //
            this.numNhanKhau.DecimalPlaces = 0;
            this.numNhanKhau.Increment = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNhanKhau.Location = new System.Drawing.Point(154, 116);
            this.numNhanKhau.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numNhanKhau.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numNhanKhau.Name = "numNhanKhau";
            this.numNhanKhau.Size = new System.Drawing.Size(100, 26);
            this.numNhanKhau.TabIndex = 5;
            this.numNhanKhau.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numNhanKhau.ThousandsSeparator = true;
            //
            // btnThuTinh
            //
            this.btnThuTinh.FlatAppearance.BorderSize = 0;
            this.btnThuTinh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThuTinh.BackColor = System.Drawing.Color.FromArgb(0x3F, 0xA7, 0xA0);
            this.btnThuTinh.ForeColor = System.Drawing.Color.White;
            this.btnThuTinh.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnThuTinh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThuTinh.Location = new System.Drawing.Point(268, 114);
            this.btnThuTinh.Name = "btnThuTinh";
            this.btnThuTinh.Size = new System.Drawing.Size(144, 30);
            this.btnThuTinh.TabIndex = 6;
            this.btnThuTinh.Text = "Tính thử";
            this.btnThuTinh.UseVisualStyleBackColor = false;
            //
            // luoiThu
            //
            this.luoiThu.AllowUserToAddRows = false;
            this.luoiThu.AllowUserToDeleteRows = false;
            this.luoiThu.AllowUserToResizeRows = false;
            this.luoiThu.BackgroundColor = System.Drawing.Color.White;
            this.luoiThu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.luoiThu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.luoiThu.ColumnHeadersHeight = 36;
            this.luoiThu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.luoiThu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colBacThu,
            this.colMucDungThu,
            this.colSoM3,
            this.colDonGiaThu,
            this.colThanhTien});
            this.luoiThu.EnableHeadersVisualStyles = false;
            this.luoiThu.GridColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.luoiThu.Location = new System.Drawing.Point(16, 156);
            this.luoiThu.MultiSelect = false;
            this.luoiThu.Name = "luoiThu";
            this.luoiThu.ReadOnly = true;
            this.luoiThu.RowHeadersVisible = false;
            this.luoiThu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.luoiThu.Size = new System.Drawing.Size(446, 184);
            this.luoiThu.TabIndex = 7;
            //
            // colBacThu
            //
            this.colBacThu.DataPropertyName = "BacChu";
            this.colBacThu.HeaderText = "Bậc";
            this.colBacThu.Name = "colBacThu";
            this.colBacThu.FillWeight = 14F;
            //
            // colMucDungThu
            //
            this.colMucDungThu.DataPropertyName = "KhoangChu";
            this.colMucDungThu.HeaderText = "Mức dùng";
            this.colMucDungThu.Name = "colMucDungThu";
            this.colMucDungThu.FillWeight = 24F;
            //
            // colSoM3
            //
            this.colSoM3.DataPropertyName = "SoM3";
            this.colSoM3.HeaderText = "m³";
            this.colSoM3.Name = "colSoM3";
            this.colSoM3.FillWeight = 12F;
            //
            // colDonGiaThu
            //
            this.colDonGiaThu.DataPropertyName = "DonGia";
            this.colDonGiaThu.HeaderText = "Đơn giá";
            this.colDonGiaThu.Name = "colDonGiaThu";
            this.colDonGiaThu.FillWeight = 22F;
            //
            // colThanhTien
            //
            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.FillWeight = 24F;
            //
            // lblTongThu
            //
            this.lblTongThu.AutoSize = false;
            this.lblTongThu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblTongThu.ForeColor = System.Drawing.Color.FromArgb(0xA0, 0x3E, 0x2F);
            this.lblTongThu.Location = new System.Drawing.Point(16, 350);
            this.lblTongThu.Name = "lblTongThu";
            this.lblTongThu.Size = new System.Drawing.Size(446, 34);
            this.lblTongThu.TabIndex = 8;
            this.lblTongThu.Text = "";
            this.lblTongThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSoDong
            //
            this.lblSoDong.AutoSize = false;
            this.lblSoDong.ForeColor = System.Drawing.Color.FromArgb(0x6B, 0x74, 0x80);
            this.lblSoDong.Location = new System.Drawing.Point(22, 600);
            this.lblSoDong.Name = "lblSoDong";
            this.lblSoDong.Size = new System.Drawing.Size(480, 22);
            this.lblSoDong.TabIndex = 4;
            this.lblSoDong.Text = "";
            this.lblSoDong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnDong
            //
            this.btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnDong.FlatAppearance.BorderSize = 1;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.BackColor = System.Drawing.Color.White;
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.Location = new System.Drawing.Point(1020, 596);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(140, 30);
            this.btnDong.TabIndex = 5;
            this.btnDong.Text = "Đóng (Esc)";
            this.btnDong.UseVisualStyleBackColor = false;
            //
            // CuaSoBieuGia
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1240, 700);
            this.Controls.Add(this.pnlLuoi);
            this.Controls.Add(this.pnlThu);
            this.Controls.Add(this.pnlTieuDe);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.lblSoDong);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.Name = "CuaSoBieuGia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Biểu giá nước theo bậc";
            this.pnlLuoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlThu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLuoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).EndInit();
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlLoc.ResumeLayout(false);
            this.pnlThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numTieuThu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNhanKhau)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.luoiThu)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLuoi;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDoiTuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHieuLucTu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBac;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMucDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHienTrang;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lblDoiTuong;
        private System.Windows.Forms.ComboBox cboDoiTuong;
        private System.Windows.Forms.CheckBox chkHienHanh;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Panel pnlThu;
        private System.Windows.Forms.Label lblThuTinh;
        private System.Windows.Forms.Label lblGiaiThichThu;
        private System.Windows.Forms.Label lblTieuThu;
        private System.Windows.Forms.NumericUpDown numTieuThu;
        private System.Windows.Forms.Label lblNhanKhau;
        private System.Windows.Forms.NumericUpDown numNhanKhau;
        private System.Windows.Forms.Button btnThuTinh;
        private System.Windows.Forms.DataGridView luoiThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBacThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMucDungThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoM3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGiaThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Label lblTongThu;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Button btnDong;
    }
}
