namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoGhiChiSo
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
            this.lblTuyen = new System.Windows.Forms.Label();
            this.cboTuyen = new System.Windows.Forms.ComboBox();
            this.lblCanGhi = new System.Windows.Forms.Label();
            this.luoiCanGhi = new System.Windows.Forms.DataGridView();
            this.colCanGhiMaDanhBo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanGhiHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanGhiTenTuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanGhiChiSoCu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanGhiTieuThuTBChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDaGhi = new System.Windows.Forms.Label();
            this.luoiDaGhi = new System.Windows.Forms.DataGridView();
            this.colDaGhiMaDanhBo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaGhiTenKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaGhiNgayGhi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaGhiChiSoCu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaGhiChiSoMoi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaGhiTieuThu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaGhiSoHoaDon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnl = new System.Windows.Forms.Panel();
            this.lblChiSoCu = new System.Windows.Forms.Label();
            this.l1 = new System.Windows.Forms.Label();
            this.numChiSoMoi = new System.Windows.Forms.NumericUpDown();
            this.l2 = new System.Windows.Forms.Label();
            this.dtpNgayGhi = new System.Windows.Forms.DateTimePicker();
            this.l3 = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnGhi = new System.Windows.Forms.Button();
            this.btnXoaChiSo = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.luoiCanGhi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.luoiDaGhi)).BeginInit();
            this.pnl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numChiSoMoi)).BeginInit();
            this.SuspendLayout();
            //
            // lblTuyen
            //
            this.lblTuyen.AutoSize = true;
            this.lblTuyen.Location = new System.Drawing.Point(15, 17);
            this.lblTuyen.Name = "lblTuyen";
            this.lblTuyen.Size = new System.Drawing.Size(85, 17);
            this.lblTuyen.TabIndex = 0;
            this.lblTuyen.Text = "Lọc theo tuyến";
            //
            // cboTuyen
            //
            this.cboTuyen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTuyen.Location = new System.Drawing.Point(150, 12);
            this.cboTuyen.Name = "cboTuyen";
            this.cboTuyen.Size = new System.Drawing.Size(240, 25);
            this.cboTuyen.TabIndex = 1;
            this.cboTuyen.SelectedIndexChanged += new System.EventHandler(this.CboTuyen_SelectedIndexChanged);
            //
            // lblCanGhi
            //
            this.lblCanGhi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblCanGhi.Location = new System.Drawing.Point(15, 46);
            this.lblCanGhi.Name = "lblCanGhi";
            this.lblCanGhi.Size = new System.Drawing.Size(500, 20);
            this.lblCanGhi.TabIndex = 2;
            this.lblCanGhi.Text = "Khách chưa ghi chỉ số kỳ này (nhấp đúp để chọn)";
            //
            // luoiCanGhi
            //
            this.luoiCanGhi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.luoiCanGhi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCanGhiMaDanhBo,
            this.colCanGhiHoTen,
            this.colCanGhiTenTuyen,
            this.colCanGhiChiSoCu,
            this.colCanGhiTieuThuTBChu});
            this.luoiCanGhi.Location = new System.Drawing.Point(15, 68);
            this.luoiCanGhi.Name = "luoiCanGhi";
            this.luoiCanGhi.Size = new System.Drawing.Size(955, 220);
            this.luoiCanGhi.TabIndex = 3;
            this.luoiCanGhi.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.LuoiCanGhi_CellDoubleClick);
            //
            // colCanGhiMaDanhBo
            //
            this.colCanGhiMaDanhBo.DataPropertyName = "MaDanhBo";
            this.colCanGhiMaDanhBo.HeaderText = "Mã danh bộ";
            this.colCanGhiMaDanhBo.Name = "colCanGhiMaDanhBo";
            this.colCanGhiMaDanhBo.Width = 160;
            //
            // colCanGhiHoTen
            //
            this.colCanGhiHoTen.DataPropertyName = "HoTen";
            this.colCanGhiHoTen.HeaderText = "Khách hàng";
            this.colCanGhiHoTen.Name = "colCanGhiHoTen";
            this.colCanGhiHoTen.Width = 260;
            //
            // colCanGhiTenTuyen
            //
            this.colCanGhiTenTuyen.DataPropertyName = "TenTuyen";
            this.colCanGhiTenTuyen.HeaderText = "Tuyến";
            this.colCanGhiTenTuyen.Name = "colCanGhiTenTuyen";
            this.colCanGhiTenTuyen.Width = 180;
            //
            // colCanGhiChiSoCu
            //
            this.colCanGhiChiSoCu.DataPropertyName = "ChiSoCu";
            this.colCanGhiChiSoCu.HeaderText = "Chỉ số cũ";
            this.colCanGhiChiSoCu.Name = "colCanGhiChiSoCu";
            this.colCanGhiChiSoCu.Width = 140;
            //
            // colCanGhiTieuThuTBChu
            //
            this.colCanGhiTieuThuTBChu.DataPropertyName = "TieuThuTBChu";
            this.colCanGhiTieuThuTBChu.HeaderText = "Tiêu thụ TB";
            this.colCanGhiTieuThuTBChu.Name = "colCanGhiTieuThuTBChu";
            this.colCanGhiTieuThuTBChu.Width = 140;
            //
            // lblDaGhi
            //
            this.lblDaGhi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblDaGhi.Location = new System.Drawing.Point(15, 298);
            this.lblDaGhi.Name = "lblDaGhi";
            this.lblDaGhi.Size = new System.Drawing.Size(500, 20);
            this.lblDaGhi.TabIndex = 4;
            this.lblDaGhi.Text = "Đã ghi trong kỳ này (nhấp đúp để sửa/xóa)";
            //
            // luoiDaGhi
            //
            this.luoiDaGhi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.luoiDaGhi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDaGhiMaDanhBo,
            this.colDaGhiTenKhachHang,
            this.colDaGhiNgayGhi,
            this.colDaGhiChiSoCu,
            this.colDaGhiChiSoMoi,
            this.colDaGhiTieuThu,
            this.colDaGhiSoHoaDon});
            this.luoiDaGhi.Location = new System.Drawing.Point(15, 320);
            this.luoiDaGhi.Name = "luoiDaGhi";
            this.luoiDaGhi.Size = new System.Drawing.Size(955, 220);
            this.luoiDaGhi.TabIndex = 5;
            this.luoiDaGhi.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.LuoiDaGhi_CellDoubleClick);
            //
            // colDaGhiMaDanhBo
            //
            this.colDaGhiMaDanhBo.DataPropertyName = "MaDanhBo";
            this.colDaGhiMaDanhBo.HeaderText = "Mã danh bộ";
            this.colDaGhiMaDanhBo.Name = "colDaGhiMaDanhBo";
            this.colDaGhiMaDanhBo.Width = 140;
            //
            // colDaGhiTenKhachHang
            //
            this.colDaGhiTenKhachHang.DataPropertyName = "TenKhachHang";
            this.colDaGhiTenKhachHang.HeaderText = "Khách hàng";
            this.colDaGhiTenKhachHang.Name = "colDaGhiTenKhachHang";
            this.colDaGhiTenKhachHang.Width = 210;
            //
            // colDaGhiNgayGhi
            //
            this.colDaGhiNgayGhi.DataPropertyName = "NgayGhiChu";
            this.colDaGhiNgayGhi.HeaderText = "Ngày ghi";
            this.colDaGhiNgayGhi.Name = "colDaGhiNgayGhi";
            this.colDaGhiNgayGhi.Width = 110;
            //
            // colDaGhiChiSoCu
            //
            this.colDaGhiChiSoCu.DataPropertyName = "ChiSoCu";
            this.colDaGhiChiSoCu.HeaderText = "Cũ";
            this.colDaGhiChiSoCu.Name = "colDaGhiChiSoCu";
            this.colDaGhiChiSoCu.Width = 90;
            //
            // colDaGhiChiSoMoi
            //
            this.colDaGhiChiSoMoi.DataPropertyName = "ChiSoMoi";
            this.colDaGhiChiSoMoi.HeaderText = "Mới";
            this.colDaGhiChiSoMoi.Name = "colDaGhiChiSoMoi";
            this.colDaGhiChiSoMoi.Width = 90;
            //
            // colDaGhiTieuThu
            //
            this.colDaGhiTieuThu.DataPropertyName = "TieuThu";
            this.colDaGhiTieuThu.HeaderText = "Tiêu thụ";
            this.colDaGhiTieuThu.Name = "colDaGhiTieuThu";
            this.colDaGhiTieuThu.Width = 100;
            //
            // colDaGhiSoHoaDon
            //
            this.colDaGhiSoHoaDon.DataPropertyName = "SoHoaDon";
            this.colDaGhiSoHoaDon.HeaderText = "Hóa đơn";
            this.colDaGhiSoHoaDon.Name = "colDaGhiSoHoaDon";
            this.colDaGhiSoHoaDon.Width = 140;
            //
            // pnl
            //
            this.pnl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)
            | System.Windows.Forms.AnchorStyles.Bottom)));
            this.pnl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl.Controls.Add(this.lblChiSoCu);
            this.pnl.Controls.Add(this.l1);
            this.pnl.Controls.Add(this.numChiSoMoi);
            this.pnl.Controls.Add(this.l2);
            this.pnl.Controls.Add(this.dtpNgayGhi);
            this.pnl.Controls.Add(this.l3);
            this.pnl.Controls.Add(this.txtGhiChu);
            this.pnl.Controls.Add(this.btnGhi);
            this.pnl.Controls.Add(this.btnXoaChiSo);
            this.pnl.Controls.Add(this.btnDong);
            this.pnl.Location = new System.Drawing.Point(15, 550);
            this.pnl.Name = "pnl";
            this.pnl.Size = new System.Drawing.Size(955, 150);
            this.pnl.TabIndex = 6;
            //
            // lblChiSoCu
            //
            this.lblChiSoCu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblChiSoCu.Location = new System.Drawing.Point(14, 12);
            this.lblChiSoCu.Name = "lblChiSoCu";
            this.lblChiSoCu.Size = new System.Drawing.Size(920, 24);
            this.lblChiSoCu.TabIndex = 0;
            //
            // l1
            //
            this.l1.AutoSize = true;
            this.l1.Location = new System.Drawing.Point(14, 50);
            this.l1.Name = "l1";
            this.l1.Size = new System.Drawing.Size(74, 17);
            this.l1.TabIndex = 1;
            this.l1.Text = "Chỉ số mới";
            //
            // numChiSoMoi
            //
            this.numChiSoMoi.Location = new System.Drawing.Point(120, 46);
            this.numChiSoMoi.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.numChiSoMoi.Name = "numChiSoMoi";
            this.numChiSoMoi.Size = new System.Drawing.Size(120, 25);
            this.numChiSoMoi.TabIndex = 2;
            //
            // l2
            //
            this.l2.AutoSize = true;
            this.l2.Location = new System.Drawing.Point(260, 50);
            this.l2.Name = "l2";
            this.l2.Size = new System.Drawing.Size(60, 17);
            this.l2.TabIndex = 3;
            this.l2.Text = "Ngày ghi";
            //
            // dtpNgayGhi
            //
            this.dtpNgayGhi.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayGhi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayGhi.Location = new System.Drawing.Point(350, 46);
            this.dtpNgayGhi.Name = "dtpNgayGhi";
            this.dtpNgayGhi.Size = new System.Drawing.Size(140, 25);
            this.dtpNgayGhi.TabIndex = 4;
            //
            // l3
            //
            this.l3.AutoSize = true;
            this.l3.Location = new System.Drawing.Point(510, 50);
            this.l3.Name = "l3";
            this.l3.Size = new System.Drawing.Size(52, 17);
            this.l3.TabIndex = 5;
            this.l3.Text = "Ghi chú";
            //
            // txtGhiChu
            //
            this.txtGhiChu.Location = new System.Drawing.Point(600, 46);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(280, 25);
            this.txtGhiChu.TabIndex = 6;
            //
            // btnGhi
            //
            this.btnGhi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGhi.FlatAppearance.BorderSize = 0;
            this.btnGhi.BackColor = System.Drawing.Color.FromArgb(0x3F, 0xA7, 0xA0);
            this.btnGhi.ForeColor = System.Drawing.Color.White;
            this.btnGhi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnGhi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGhi.Location = new System.Drawing.Point(14, 92);
            this.btnGhi.Name = "btnGhi";
            this.btnGhi.Size = new System.Drawing.Size(140, 34);
            this.btnGhi.TabIndex = 7;
            this.btnGhi.Text = "Ghi chỉ số";
            this.btnGhi.UseVisualStyleBackColor = false;
            this.btnGhi.Click += new System.EventHandler(this.BtnGhi_Click);
            //
            // btnXoaChiSo
            //
            this.btnXoaChiSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaChiSo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnXoaChiSo.FlatAppearance.BorderSize = 1;
            this.btnXoaChiSo.BackColor = System.Drawing.Color.White;
            this.btnXoaChiSo.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnXoaChiSo.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnXoaChiSo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaChiSo.Enabled = false;
            this.btnXoaChiSo.Location = new System.Drawing.Point(164, 92);
            this.btnXoaChiSo.Name = "btnXoaChiSo";
            this.btnXoaChiSo.Size = new System.Drawing.Size(130, 34);
            this.btnXoaChiSo.TabIndex = 8;
            this.btnXoaChiSo.Text = "Xóa bản ghi";
            this.btnXoaChiSo.UseVisualStyleBackColor = false;
            this.btnXoaChiSo.Click += new System.EventHandler(this.BtnXoaChiSo_Click);
            //
            // btnDong
            //
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnDong.FlatAppearance.BorderSize = 1;
            this.btnDong.BackColor = System.Drawing.Color.White;
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.Location = new System.Drawing.Point(806, 92);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(120, 34);
            this.btnDong.TabIndex = 9;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.BtnDong_Click);
            //
            // CuaSoGhiChiSo
            //
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1000, 760);
            this.Controls.Add(this.lblTuyen);
            this.Controls.Add(this.cboTuyen);
            this.Controls.Add(this.lblCanGhi);
            this.Controls.Add(this.luoiCanGhi);
            this.Controls.Add(this.lblDaGhi);
            this.Controls.Add(this.luoiDaGhi);
            this.Controls.Add(this.pnl);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "CuaSoGhiChiSo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.CuaSoGhiChiSo_Load);
            this.Shown += new System.EventHandler(this.CuaSoGhiChiSo_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.luoiCanGhi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.luoiDaGhi)).EndInit();
            this.pnl.ResumeLayout(false);
            this.pnl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numChiSoMoi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTuyen;
        private System.Windows.Forms.ComboBox cboTuyen;
        private System.Windows.Forms.Label lblCanGhi;
        private System.Windows.Forms.DataGridView luoiCanGhi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCanGhiMaDanhBo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCanGhiHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCanGhiTenTuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCanGhiChiSoCu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCanGhiTieuThuTBChu;
        private System.Windows.Forms.Label lblDaGhi;
        private System.Windows.Forms.DataGridView luoiDaGhi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaGhiMaDanhBo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaGhiTenKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaGhiNgayGhi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaGhiChiSoCu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaGhiChiSoMoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaGhiTieuThu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaGhiSoHoaDon;
        private System.Windows.Forms.Panel pnl;
        private System.Windows.Forms.Label lblChiSoCu;
        private System.Windows.Forms.Label l1;
        private System.Windows.Forms.NumericUpDown numChiSoMoi;
        private System.Windows.Forms.Label l2;
        private System.Windows.Forms.DateTimePicker dtpNgayGhi;
        private System.Windows.Forms.Label l3;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnGhi;
        private System.Windows.Forms.Button btnXoaChiSo;
        private System.Windows.Forms.Button btnDong;
    }
}
