namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoKhachHang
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
            this.colMaDanhBo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenTuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDoiTuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoNhanKhau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTieuThuTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colConNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lbltxtTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblcboTuyen = new System.Windows.Forms.Label();
            this.cboTuyen = new System.Windows.Forms.ComboBox();
            this.lblcboDoiTuong = new System.Windows.Forms.Label();
            this.cboDoiTuong = new System.Windows.Forms.ComboBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).BeginInit();
            this.pnlLuoi.SuspendLayout();
            this.pnlTieuDe.SuspendLayout();
            this.pnlLoc.SuspendLayout();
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
            this.pnlLuoi.TabIndex = 4;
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
            this.colMaDanhBo,
            this.colHoTen,
            this.colDiaChi,
            this.colTenTuyen,
            this.colTenDoiTuong,
            this.colSoNhanKhau,
            this.colTieuThuTB,
            this.colConNo});
            this.luoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.luoi.EnableHeadersVisualStyles = false;
            this.luoi.GridColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.luoi.Location = new System.Drawing.Point(0, 0);
            this.luoi.MultiSelect = false;
            this.luoi.Name = "luoi";
            this.luoi.ReadOnly = true;
            this.luoi.RowHeadersVisible = false;
            this.luoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.luoi.Size = new System.Drawing.Size(1078, 398);
            this.luoi.TabIndex = 0;
            this.luoi.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Luoi_CellDoubleClick);
            //
            // colMaDanhBo
            //
            this.colMaDanhBo.DataPropertyName = "MaDanhBo";
            this.colMaDanhBo.FillWeight = 13F;
            this.colMaDanhBo.HeaderText = "Mã danh bộ";
            this.colMaDanhBo.Name = "colMaDanhBo";
            this.colMaDanhBo.ReadOnly = true;
            //
            // colHoTen
            //
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 20F;
            this.colHoTen.HeaderText = "Họ tên hoặc đơn vị";
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            //
            // colDiaChi
            //
            this.colDiaChi.DataPropertyName = "DiaChi";
            this.colDiaChi.FillWeight = 22F;
            this.colDiaChi.HeaderText = "Địa chỉ";
            this.colDiaChi.Name = "colDiaChi";
            this.colDiaChi.ReadOnly = true;
            //
            // colTenTuyen
            //
            this.colTenTuyen.DataPropertyName = "TenTuyen";
            this.colTenTuyen.FillWeight = 16F;
            this.colTenTuyen.HeaderText = "Tuyến đọc";
            this.colTenTuyen.Name = "colTenTuyen";
            this.colTenTuyen.ReadOnly = true;
            //
            // colTenDoiTuong
            //
            this.colTenDoiTuong.DataPropertyName = "TenDoiTuong";
            this.colTenDoiTuong.FillWeight = 18F;
            this.colTenDoiTuong.HeaderText = "Đối tượng";
            this.colTenDoiTuong.Name = "colTenDoiTuong";
            this.colTenDoiTuong.ReadOnly = true;
            //
            // colSoNhanKhau
            //
            this.colSoNhanKhau.DataPropertyName = "SoNhanKhau";
            this.colSoNhanKhau.FillWeight = 10F;
            this.colSoNhanKhau.HeaderText = "Nhân khẩu";
            this.colSoNhanKhau.Name = "colSoNhanKhau";
            this.colSoNhanKhau.ReadOnly = true;
            //
            // colTieuThuTB
            //
            this.colTieuThuTB.DataPropertyName = "TieuThuTBChu";
            this.colTieuThuTB.FillWeight = 12F;
            this.colTieuThuTB.HeaderText = "Tiêu thụ TB";
            this.colTieuThuTB.Name = "colTieuThuTB";
            this.colTieuThuTB.ReadOnly = true;
            //
            // colConNo
            //
            this.colConNo.DataPropertyName = "ConNo";
            this.colConNo.FillWeight = 13F;
            this.colConNo.HeaderText = "Còn nợ";
            this.colConNo.Name = "colConNo";
            this.colConNo.ReadOnly = true;
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Controls.Add(this.lblPhuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1120, 84);
            this.pnlTieuDe.TabIndex = 0;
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
            this.lblTieuDe.Text = "Khách hàng dùng nước";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPhuDe
            //
            this.lblPhuDe.AutoSize = false;
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(0x3F, 0xA7, 0xA0);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(1072, 22);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Mỗi khách một mã danh bộ. Số nhân khẩu quyết định hạn mức mỗi bậc giá.";
            this.lblPhuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlLoc
            //
            this.pnlLoc.BackColor = System.Drawing.Color.White;
            this.pnlLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoc.Controls.Add(this.lbltxtTim);
            this.pnlLoc.Controls.Add(this.txtTim);
            this.pnlLoc.Controls.Add(this.lblcboTuyen);
            this.pnlLoc.Controls.Add(this.cboTuyen);
            this.pnlLoc.Controls.Add(this.lblcboDoiTuong);
            this.pnlLoc.Controls.Add(this.cboDoiTuong);
            this.pnlLoc.Controls.Add(this.btnThem);
            this.pnlLoc.Controls.Add(this.btnSua);
            this.pnlLoc.Controls.Add(this.btnXoa);
            this.pnlLoc.Location = new System.Drawing.Point(20, 100);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1080, 58);
            this.pnlLoc.TabIndex = 3;
            //
            // lbltxtTim
            //
            this.lbltxtTim.AutoSize = false;
            this.lbltxtTim.Location = new System.Drawing.Point(16, 6);
            this.lbltxtTim.Name = "lbltxtTim";
            this.lbltxtTim.Size = new System.Drawing.Size(280, 22);
            this.lbltxtTim.TabIndex = 0;
            this.lbltxtTim.Text = "Tìm theo danh bộ, tên hoặc địa chỉ";
            this.lbltxtTim.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtTim
            //
            this.txtTim.Location = new System.Drawing.Point(16, 26);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(270, 26);
            this.txtTim.TabIndex = 1;
            this.txtTim.TextChanged += new System.EventHandler(this.TxtTim_TextChanged);
            //
            // lblcboTuyen
            //
            this.lblcboTuyen.AutoSize = false;
            this.lblcboTuyen.Location = new System.Drawing.Point(298, 6);
            this.lblcboTuyen.Name = "lblcboTuyen";
            this.lblcboTuyen.Size = new System.Drawing.Size(150, 18);
            this.lblcboTuyen.TabIndex = 2;
            this.lblcboTuyen.Text = "Tuyến đọc";
            this.lblcboTuyen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboTuyen
            //
            this.cboTuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTuyen.Location = new System.Drawing.Point(298, 26);
            this.cboTuyen.Name = "cboTuyen";
            this.cboTuyen.Size = new System.Drawing.Size(150, 26);
            this.cboTuyen.TabIndex = 3;
            this.cboTuyen.SelectedIndexChanged += new System.EventHandler(this.CboLoc_SelectedIndexChanged);
            //
            // lblcboDoiTuong
            //
            this.lblcboDoiTuong.AutoSize = false;
            this.lblcboDoiTuong.Location = new System.Drawing.Point(460, 6);
            this.lblcboDoiTuong.Name = "lblcboDoiTuong";
            this.lblcboDoiTuong.Size = new System.Drawing.Size(160, 22);
            this.lblcboDoiTuong.TabIndex = 4;
            this.lblcboDoiTuong.Text = "Đối tượng sử dụng";
            this.lblcboDoiTuong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboDoiTuong
            //
            this.cboDoiTuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoiTuong.Location = new System.Drawing.Point(460, 26);
            this.cboDoiTuong.Name = "cboDoiTuong";
            this.cboDoiTuong.Size = new System.Drawing.Size(150, 26);
            this.cboDoiTuong.TabIndex = 5;
            this.cboDoiTuong.SelectedIndexChanged += new System.EventHandler(this.CboLoc_SelectedIndexChanged);
            //
            // btnThem
            //
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(626, 14);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(140, 30);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Thêm mới (Insert)";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.BtnThem_Click);
            //
            // btnSua
            //
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnSua.Location = new System.Drawing.Point(776, 14);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(130, 30);
            this.btnSua.TabIndex = 7;
            this.btnSua.Text = "Sửa (Enter)";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.BtnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnXoa.Location = new System.Drawing.Point(916, 14);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(130, 30);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "Xóa (Delete)";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.BtnXoa_Click);
            //
            // lblSoDong
            //
            this.lblSoDong.AutoSize = false;
            this.lblSoDong.ForeColor = System.Drawing.Color.FromArgb(0x6B, 0x74, 0x80);
            this.lblSoDong.Location = new System.Drawing.Point(22, 588);
            this.lblSoDong.Name = "lblSoDong";
            this.lblSoDong.Size = new System.Drawing.Size(480, 22);
            this.lblSoDong.TabIndex = 5;
            this.lblSoDong.Text = "";
            this.lblSoDong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnDong
            //
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.BackColor = System.Drawing.Color.White;
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnDong.FlatAppearance.BorderSize = 1;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnDong.Location = new System.Drawing.Point(960, 584);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(140, 30);
            this.btnDong.TabIndex = 6;
            this.btnDong.Text = "Đóng (Esc)";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.BtnDong_Click);
            //
            // CuaSoKhachHang
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1120, 660);
            this.Controls.Add(this.pnlLuoi);
            this.Controls.Add(this.pnlTieuDe);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.lblSoDong);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.Name = "CuaSoKhachHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khách hàng dùng nước";
            this.pnlLuoi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Load += new System.EventHandler(this.CuaSoKhachHang_Load);
            this.Shown += new System.EventHandler(this.CuaSoKhachHang_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).EndInit();
            this.pnlLuoi.ResumeLayout(false);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlLoc.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlLuoi;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDanhBo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenTuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDoiTuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoNhanKhau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTieuThuTB;
        private System.Windows.Forms.DataGridViewTextBoxColumn colConNo;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lbltxtTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblcboTuyen;
        private System.Windows.Forms.ComboBox cboTuyen;
        private System.Windows.Forms.Label lblcboDoiTuong;
        private System.Windows.Forms.ComboBox cboDoiTuong;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Button btnDong;
    }
}
