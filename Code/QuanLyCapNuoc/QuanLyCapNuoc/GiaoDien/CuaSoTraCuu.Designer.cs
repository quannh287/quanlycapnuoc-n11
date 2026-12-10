namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoTraCuu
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
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnTraCuu = new System.Windows.Forms.Button();
            this.luoi = new System.Windows.Forms.DataGridView();
            this.colSoHoaDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaDanhBo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenTuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTieuThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTienNuoc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThueGTGT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhiBVMT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayLap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).BeginInit();
            this.SuspendLayout();
            //
            // lblTuNgay
            //
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(15, 17);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(55, 20);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày";
            //
            // dtpTuNgay
            //
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(105, 12);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(150, 26);
            this.dtpTuNgay.TabIndex = 1;
            //
            // lblDenNgay
            //
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(270, 17);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(62, 20);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "đến ngày";
            //
            // dtpDenNgay
            //
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(365, 12);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(150, 26);
            this.dtpDenNgay.TabIndex = 3;
            //
            // btnTraCuu
            //
            this.btnTraCuu.BackColor = System.Drawing.Color.FromArgb(0x3F, 0xA7, 0xA0);
            this.btnTraCuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTraCuu.FlatAppearance.BorderSize = 0;
            this.btnTraCuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraCuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnTraCuu.ForeColor = System.Drawing.Color.White;
            this.btnTraCuu.Location = new System.Drawing.Point(535, 10);
            this.btnTraCuu.Name = "btnTraCuu";
            this.btnTraCuu.Size = new System.Drawing.Size(120, 30);
            this.btnTraCuu.TabIndex = 4;
            this.btnTraCuu.Text = "Tra cứu";
            this.btnTraCuu.UseVisualStyleBackColor = false;
            this.btnTraCuu.Click += new System.EventHandler(this.BtnTraCuu_Click);
            //
            // luoi
            //
            this.luoi.AllowUserToAddRows = false;
            this.luoi.AllowUserToDeleteRows = false;
            this.luoi.AllowUserToResizeRows = false;
            this.luoi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.luoi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.luoi.BackgroundColor = System.Drawing.Color.White;
            this.luoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.luoi.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.luoi.ColumnHeadersHeight = 36;
            this.luoi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.luoi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSoHoaDon,
            this.colMaDanhBo,
            this.colTenKhachHang,
            this.colDiaChi,
            this.colTenTuyen,
            this.colTieuThu,
            this.colTienNuoc,
            this.colThueGTGT,
            this.colPhiBVMT,
            this.colTongTien,
            this.colTrangThai,
            this.colNgayLap});
            this.luoi.EnableHeadersVisualStyles = false;
            this.luoi.GridColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.luoi.Location = new System.Drawing.Point(15, 50);
            this.luoi.MultiSelect = false;
            this.luoi.Name = "luoi";
            this.luoi.ReadOnly = true;
            this.luoi.RowHeadersVisible = false;
            this.luoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.luoi.Size = new System.Drawing.Size(1870, 873);
            this.luoi.TabIndex = 5;
            //
            // colSoHoaDon
            //
            this.colSoHoaDon.DataPropertyName = "SoHoaDon";
            this.colSoHoaDon.FillWeight = 12F;
            this.colSoHoaDon.HeaderText = "Số hóa đơn";
            this.colSoHoaDon.MinimumWidth = 140;
            this.colSoHoaDon.Name = "colSoHoaDon";
            this.colSoHoaDon.ReadOnly = true;
            //
            // colMaDanhBo
            //
            this.colMaDanhBo.DataPropertyName = "MaDanhBo";
            this.colMaDanhBo.FillWeight = 10F;
            this.colMaDanhBo.HeaderText = "Mã danh bộ";
            this.colMaDanhBo.MinimumWidth = 140;
            this.colMaDanhBo.Name = "colMaDanhBo";
            this.colMaDanhBo.ReadOnly = true;
            //
            // colTenKhachHang
            //
            this.colTenKhachHang.DataPropertyName = "TenKhachHang";
            this.colTenKhachHang.FillWeight = 16F;
            this.colTenKhachHang.HeaderText = "Khách hàng";
            this.colTenKhachHang.MinimumWidth = 140;
            this.colTenKhachHang.Name = "colTenKhachHang";
            this.colTenKhachHang.ReadOnly = true;
            //
            // colDiaChi
            //
            this.colDiaChi.DataPropertyName = "DiaChi";
            this.colDiaChi.FillWeight = 20F;
            this.colDiaChi.HeaderText = "Địa chỉ";
            this.colDiaChi.MinimumWidth = 110;
            this.colDiaChi.Name = "colDiaChi";
            this.colDiaChi.ReadOnly = true;
            //
            // colTenTuyen
            //
            this.colTenTuyen.DataPropertyName = "TenTuyen";
            this.colTenTuyen.FillWeight = 14F;
            this.colTenTuyen.HeaderText = "Tuyến đọc";
            this.colTenTuyen.MinimumWidth = 130;
            this.colTenTuyen.Name = "colTenTuyen";
            this.colTenTuyen.ReadOnly = true;
            //
            // colTieuThu
            //
            this.colTieuThu.DataPropertyName = "TieuThu";
            this.colTieuThu.FillWeight = 8F;
            this.colTieuThu.HeaderText = "Tiêu thụ (m³)";
            this.colTieuThu.MinimumWidth = 160;
            this.colTieuThu.Name = "colTieuThu";
            this.colTieuThu.ReadOnly = true;
            //
            // colTienNuoc
            //
            this.colTienNuoc.DataPropertyName = "TienNuoc";
            this.colTienNuoc.FillWeight = 10F;
            this.colTienNuoc.HeaderText = "Tiền nước";
            this.colTienNuoc.MinimumWidth = 130;
            this.colTienNuoc.Name = "colTienNuoc";
            this.colTienNuoc.ReadOnly = true;
            //
            // colThueGTGT
            //
            this.colThueGTGT.DataPropertyName = "ThueGTGT";
            this.colThueGTGT.FillWeight = 9F;
            this.colThueGTGT.HeaderText = "Thuế GTGT";
            this.colThueGTGT.MinimumWidth = 130;
            this.colThueGTGT.Name = "colThueGTGT";
            this.colThueGTGT.ReadOnly = true;
            //
            // colPhiBVMT
            //
            this.colPhiBVMT.DataPropertyName = "PhiBVMT";
            this.colPhiBVMT.FillWeight = 9F;
            this.colPhiBVMT.HeaderText = "Phí BVMT";
            this.colPhiBVMT.MinimumWidth = 120;
            this.colPhiBVMT.Name = "colPhiBVMT";
            this.colPhiBVMT.ReadOnly = true;
            //
            // colTongTien
            //
            this.colTongTien.DataPropertyName = "TongTien";
            this.colTongTien.FillWeight = 10F;
            this.colTongTien.HeaderText = "Tổng tiền";
            this.colTongTien.MinimumWidth = 130;
            this.colTongTien.Name = "colTongTien";
            this.colTongTien.ReadOnly = true;
            //
            // colTrangThai
            //
            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.FillWeight = 9F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 140;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            //
            // colNgayLap
            //
            this.colNgayLap.DataPropertyName = "NgayLap";
            this.colNgayLap.FillWeight = 9F;
            this.colNgayLap.HeaderText = "Ngày lập";
            this.colNgayLap.MinimumWidth = 120;
            this.colNgayLap.Name = "colNgayLap";
            this.colNgayLap.ReadOnly = true;
            //
            // lblSoDong
            //
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoDong.Location = new System.Drawing.Point(15, 937);
            this.lblSoDong.Name = "lblSoDong";
            this.lblSoDong.Size = new System.Drawing.Size(300, 24);
            this.lblSoDong.TabIndex = 6;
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
            this.btnDong.Location = new System.Drawing.Point(1775, 933);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 32);
            this.btnDong.TabIndex = 7;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.BtnDong_Click);
            //
            // CuaSoTraCuu
            //
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1900, 980);
            this.Controls.Add(this.lblTuNgay);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.lblDenNgay);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.btnTraCuu);
            this.Controls.Add(this.luoi);
            this.Controls.Add(this.lblSoDong);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "CuaSoTraCuu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tra cứu hóa đơn theo khoảng ngày";
            this.Load += new System.EventHandler(this.CuaSoTraCuu_Load);
            this.Shown += new System.EventHandler(this.CuaSoTraCuu_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnTraCuu;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoHoaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDanhBo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenTuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTieuThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTienNuoc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThueGTGT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhiBVMT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongTien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayLap;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Button btnDong;
    }
}
