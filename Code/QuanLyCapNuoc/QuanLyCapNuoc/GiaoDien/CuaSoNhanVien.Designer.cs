namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoNhanVien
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
            this.pnlLuoi = new System.Windows.Forms.Panel();
            this.luoi = new System.Windows.Forms.DataGridView();
            this.colMaSoNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDangNhap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVaiTro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayVaoLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lbltxtTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblchkConLamViec = new System.Windows.Forms.Label();
            this.chkConLamViec = new System.Windows.Forms.CheckBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnlLuoi.SuspendLayout();
            this.pnlTieuDe.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).BeginInit();
            this.SuspendLayout();
            //
            // pnlLuoi
            //
            this.pnlLuoi.BackColor = System.Drawing.Color.White;
            this.pnlLuoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLuoi.Controls.Add(this.luoi);
            this.pnlLuoi.Location = new System.Drawing.Point(20, 170);
            this.pnlLuoi.Name = "pnlLuoi";
            this.pnlLuoi.Size = new System.Drawing.Size(1080, 400);
            this.pnlLuoi.TabIndex = 0;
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
            this.colMaSoNV,
            this.colHoTen,
            this.colTenDangNhap,
            this.colVaiTro,
            this.colDienThoai,
            this.colNgayVaoLam,
            this.colTinhTrang});
            this.luoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.luoi.EnableHeadersVisualStyles = false;
            this.luoi.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(218)))), ((int)(((byte)(224)))));
            this.luoi.Location = new System.Drawing.Point(0, 0);
            this.luoi.MultiSelect = false;
            this.luoi.Name = "luoi";
            this.luoi.ReadOnly = true;
            this.luoi.RowHeadersVisible = false;
            this.luoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.luoi.Size = new System.Drawing.Size(1078, 398);
            this.luoi.TabIndex = 0;
            this.luoi.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.luoi_CellDoubleClick);
            //
            // colMaSoNV
            //
            this.colMaSoNV.DataPropertyName = "MaSoNV";
            this.colMaSoNV.FillWeight = 12F;
            this.colMaSoNV.HeaderText = "Mã số NV";
            this.colMaSoNV.Name = "colMaSoNV";
            this.colMaSoNV.ReadOnly = true;
            this.colMaSoNV.Width = 110;
            //
            // colHoTen
            //
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 24F;
            this.colHoTen.HeaderText = "Họ và tên";
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            this.colHoTen.Width = 110;
            //
            // colTenDangNhap
            //
            this.colTenDangNhap.DataPropertyName = "TenDangNhap";
            this.colTenDangNhap.FillWeight = 16F;
            this.colTenDangNhap.HeaderText = "Tên đăng nhập";
            this.colTenDangNhap.Name = "colTenDangNhap";
            this.colTenDangNhap.ReadOnly = true;
            this.colTenDangNhap.Width = 130;
            //
            // colVaiTro
            //
            this.colVaiTro.DataPropertyName = "VaiTro";
            this.colVaiTro.FillWeight = 20F;
            this.colVaiTro.HeaderText = "Vai trò";
            this.colVaiTro.Name = "colVaiTro";
            this.colVaiTro.ReadOnly = true;
            this.colVaiTro.Width = 110;
            //
            // colDienThoai
            //
            this.colDienThoai.DataPropertyName = "DienThoai";
            this.colDienThoai.FillWeight = 14F;
            this.colDienThoai.HeaderText = "Điện thoại";
            this.colDienThoai.Name = "colDienThoai";
            this.colDienThoai.ReadOnly = true;
            this.colDienThoai.Width = 110;
            //
            // colNgayVaoLam
            //
            this.colNgayVaoLam.DataPropertyName = "NgayVaoLamChu";
            this.colNgayVaoLam.FillWeight = 13F;
            this.colNgayVaoLam.HeaderText = "Vào làm";
            this.colNgayVaoLam.Name = "colNgayVaoLam";
            this.colNgayVaoLam.ReadOnly = true;
            this.colNgayVaoLam.Width = 110;
            //
            // colTinhTrang
            //
            this.colTinhTrang.DataPropertyName = "TinhTrangChu";
            this.colTinhTrang.FillWeight = 14F;
            this.colTinhTrang.HeaderText = "Tình trạng";
            this.colTinhTrang.Name = "colTinhTrang";
            this.colTinhTrang.ReadOnly = true;
            this.colTinhTrang.Width = 110;
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Controls.Add(this.lblPhuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1120, 84);
            this.pnlTieuDe.TabIndex = 1;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = false;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 15F);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(24, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(1072, 32);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Danh mục nhân viên";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPhuDe
            //
            this.lblPhuDe.AutoSize = false;
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(63)))), ((int)(((byte)(167)))), ((int)(((byte)(160)))));
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(1072, 22);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Chỉ tài khoản Quản trị mới mở và sửa được danh mục này.";
            this.lblPhuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlLoc
            //
            this.pnlLoc.BackColor = System.Drawing.Color.White;
            this.pnlLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoc.Controls.Add(this.lbltxtTim);
            this.pnlLoc.Controls.Add(this.txtTim);
            this.pnlLoc.Controls.Add(this.lblchkConLamViec);
            this.pnlLoc.Controls.Add(this.chkConLamViec);
            this.pnlLoc.Controls.Add(this.btnThem);
            this.pnlLoc.Controls.Add(this.btnSua);
            this.pnlLoc.Controls.Add(this.btnXoa);
            this.pnlLoc.Location = new System.Drawing.Point(20, 100);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1080, 58);
            this.pnlLoc.TabIndex = 2;
            //
            // lbltxtTim
            //
            this.lbltxtTim.AutoSize = false;
            this.lbltxtTim.Location = new System.Drawing.Point(16, 6);
            this.lbltxtTim.Name = "lbltxtTim";
            this.lbltxtTim.Size = new System.Drawing.Size(336, 22);
            this.lbltxtTim.TabIndex = 0;
            this.lbltxtTim.Text = "Tìm theo họ tên, mã số, tên đăng nhập";
            this.lbltxtTim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtTim
            //
            this.txtTim.Location = new System.Drawing.Point(16, 26);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(320, 26);
            this.txtTim.TabIndex = 1;
            this.txtTim.TextChanged += new System.EventHandler(this.txtTim_TextChanged);
            //
            // lblchkConLamViec
            //
            this.lblchkConLamViec.AutoSize = false;
            this.lblchkConLamViec.Location = new System.Drawing.Point(358, 6);
            this.lblchkConLamViec.Name = "lblchkConLamViec";
            this.lblchkConLamViec.Size = new System.Drawing.Size(240, 18);
            this.lblchkConLamViec.TabIndex = 2;
            this.lblchkConLamViec.Text = "Chỉ hiện người còn làm việc";
            this.lblchkConLamViec.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkConLamViec
            //
            this.chkConLamViec.AutoSize = false;
            this.chkConLamViec.Location = new System.Drawing.Point(358, 28);
            this.chkConLamViec.Name = "chkConLamViec";
            this.chkConLamViec.Size = new System.Drawing.Size(240, 20);
            this.chkConLamViec.TabIndex = 3;
            this.chkConLamViec.Text = "Chỉ hiện người còn làm việc";
            this.chkConLamViec.CheckedChanged += new System.EventHandler(this.chkConLamViec_CheckedChanged);
            //
            // btnThem
            //
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(604, 14);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(160, 30);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm mới (Insert)";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnSua
            //
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(34)))), ((int)(((byte)(43)))));
            this.btnSua.Location = new System.Drawing.Point(772, 14);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(144, 30);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Sửa (Enter)";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(34)))), ((int)(((byte)(43)))));
            this.btnXoa.Location = new System.Drawing.Point(924, 14);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(140, 30);
            this.btnXoa.TabIndex = 6;
            this.btnXoa.Text = "Xóa (Delete)";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // lblSoDong
            //
            this.lblSoDong.AutoSize = false;
            this.lblSoDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(116)))), ((int)(((byte)(128)))));
            this.lblSoDong.Location = new System.Drawing.Point(22, 588);
            this.lblSoDong.Name = "lblSoDong";
            this.lblSoDong.Size = new System.Drawing.Size(480, 22);
            this.lblSoDong.TabIndex = 3;
            this.lblSoDong.Text = "";
            this.lblSoDong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnDong
            //
            this.btnDong.BackColor = System.Drawing.Color.White;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(34)))), ((int)(((byte)(43)))));
            this.btnDong.Location = new System.Drawing.Point(960, 584);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(140, 30);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng (Esc)";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            //
            // CuaSoNhanVien
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(247)))));
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1120, 660);
            this.Controls.Add(this.pnlLuoi);
            this.Controls.Add(this.pnlTieuDe);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.lblSoDong);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(34)))), ((int)(((byte)(43)))));
            this.Name = "CuaSoNhanVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Danh mục nhân viên";
            this.pnlLuoi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLuoi.ResumeLayout(false);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlLoc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlLuoi;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSoNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDangNhap;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVaiTro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayVaoLam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTinhTrang;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lbltxtTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblchkConLamViec;
        private System.Windows.Forms.CheckBox chkConLamViec;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Button btnDong;
    }
}
