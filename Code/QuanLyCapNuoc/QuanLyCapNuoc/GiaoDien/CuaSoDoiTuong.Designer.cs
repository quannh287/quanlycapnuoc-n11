namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoDoiTuong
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
            this.colTenDoiTuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTheoNhanKhau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThueSuat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhiBVMT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoBac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblchkChiApDung = new System.Windows.Forms.Label();
            this.chkChiApDung = new System.Windows.Forms.CheckBox();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            //
            // pnlLuoi
            //
            this.pnlLuoi.BackColor = System.Drawing.Color.White;
            this.pnlLuoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLuoi.Location = new System.Drawing.Point(20, 170);
            this.pnlLuoi.Name = "pnlLuoi";
            this.pnlLuoi.Size = new System.Drawing.Size(1080, 400);
            this.pnlLuoi.TabIndex = 2;
            //
            // luoi
            //
            this.luoi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenDoiTuong,
            this.colMoTa,
            this.colTheoNhanKhau,
            this.colThueSuat,
            this.colPhiBVMT,
            this.colSoBac,
            this.colSoKhachHang});
            this.luoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.luoi.Location = new System.Drawing.Point(0, 0);
            this.luoi.Name = "luoi";
            this.luoi.Size = new System.Drawing.Size(1078, 398);
            this.luoi.TabIndex = 0;
            this.luoi.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Luoi_CellDoubleClick);
            //
            // colTenDoiTuong
            //
            this.colTenDoiTuong.DataPropertyName = "TenDoiTuong";
            this.colTenDoiTuong.FillWeight = 24F;
            this.colTenDoiTuong.HeaderText = "Tên đối tượng";
            this.colTenDoiTuong.MinimumWidth = 160;
            this.colTenDoiTuong.Name = "colTenDoiTuong";
            //
            // colMoTa
            //
            this.colMoTa.DataPropertyName = "MoTa";
            this.colMoTa.FillWeight = 30F;
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.MinimumWidth = 100;
            this.colMoTa.Name = "colMoTa";
            //
            // colTheoNhanKhau
            //
            this.colTheoNhanKhau.DataPropertyName = "TheoNhanKhauChu";
            this.colTheoNhanKhau.FillWeight = 14F;
            this.colTheoNhanKhau.HeaderText = "Theo nhân khẩu";
            this.colTheoNhanKhau.MinimumWidth = 150;
            this.colTheoNhanKhau.Name = "colTheoNhanKhau";
            //
            // colThueSuat
            //
            this.colThueSuat.DataPropertyName = "ThueSuatChu";
            this.colThueSuat.FillWeight = 12F;
            this.colThueSuat.HeaderText = "Thuế GTGT";
            this.colThueSuat.MinimumWidth = 110;
            this.colThueSuat.Name = "colThueSuat";
            //
            // colPhiBVMT
            //
            this.colPhiBVMT.DataPropertyName = "PhiBVMTChu";
            this.colPhiBVMT.FillWeight = 12F;
            this.colPhiBVMT.HeaderText = "Phí BVMT";
            this.colPhiBVMT.MinimumWidth = 110;
            this.colPhiBVMT.Name = "colPhiBVMT";
            //
            // colSoBac
            //
            this.colSoBac.DataPropertyName = "SoBac";
            this.colSoBac.FillWeight = 9F;
            this.colSoBac.HeaderText = "Số bậc";
            this.colSoBac.MinimumWidth = 90;
            this.colSoBac.Name = "colSoBac";
            //
            // colSoKhachHang
            //
            this.colSoKhachHang.DataPropertyName = "SoKhachHang";
            this.colSoKhachHang.FillWeight = 11F;
            this.colSoKhachHang.HeaderText = "Số khách";
            this.colSoKhachHang.MinimumWidth = 100;
            this.colSoKhachHang.Name = "colSoKhachHang";
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(31, 58, 95);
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
            this.lblTieuDe.Text = "Đối tượng sử dụng nước";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPhuDe
            //
            this.lblPhuDe.AutoSize = false;
            this.lblPhuDe.ForeColor = System.Drawing.Color.FromArgb(63, 167, 160);
            this.lblPhuDe.Location = new System.Drawing.Point(24, 48);
            this.lblPhuDe.Name = "lblPhuDe";
            this.lblPhuDe.Size = new System.Drawing.Size(1072, 22);
            this.lblPhuDe.TabIndex = 1;
            this.lblPhuDe.Text = "Mỗi đối tượng có biểu giá, thuế suất và phí bảo vệ môi trường riêng.";
            this.lblPhuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlLoc
            //
            this.pnlLoc.BackColor = System.Drawing.Color.White;
            this.pnlLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoc.Controls.Add(this.lblchkChiApDung);
            this.pnlLoc.Controls.Add(this.chkChiApDung);
            this.pnlLoc.Controls.Add(this.btnThem);
            this.pnlLoc.Controls.Add(this.btnSua);
            this.pnlLoc.Controls.Add(this.btnXoa);
            this.pnlLoc.Location = new System.Drawing.Point(20, 100);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1080, 58);
            this.pnlLoc.TabIndex = 1;
            //
            // lblchkChiApDung
            //
            this.lblchkChiApDung.AutoSize = false;
            this.lblchkChiApDung.Location = new System.Drawing.Point(16, 6);
            this.lblchkChiApDung.Name = "lblchkChiApDung";
            this.lblchkChiApDung.Size = new System.Drawing.Size(260, 18);
            this.lblchkChiApDung.TabIndex = 0;
            this.lblchkChiApDung.Text = "Chỉ hiện đối tượng còn áp dụng";
            this.lblchkChiApDung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkChiApDung
            //
            this.chkChiApDung.AutoSize = false;
            this.chkChiApDung.Location = new System.Drawing.Point(16, 28);
            this.chkChiApDung.Name = "chkChiApDung";
            this.chkChiApDung.Size = new System.Drawing.Size(260, 20);
            this.chkChiApDung.TabIndex = 1;
            this.chkChiApDung.Text = "Chỉ hiện đối tượng còn áp dụng";
            this.chkChiApDung.UseVisualStyleBackColor = true;
            this.chkChiApDung.CheckedChanged += new System.EventHandler(this.ChkChiApDung_CheckedChanged);
            //
            // btnXoa
            //
            this.btnXoa.BackColor = System.Drawing.Color.White;
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 224);
            this.btnXoa.FlatAppearance.BorderSize = 1;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnXoa.ForeColor = System.Drawing.Color.FromArgb(28, 34, 43);
            this.btnXoa.Location = new System.Drawing.Point(924, 14);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(140, 30);
            this.btnXoa.TabIndex = 4;
            this.btnXoa.Text = "Xóa (Delete)";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.BtnXoa_Click);
            //
            // btnSua
            //
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 224);
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(28, 34, 43);
            this.btnSua.Location = new System.Drawing.Point(772, 14);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(144, 30);
            this.btnSua.TabIndex = 3;
            this.btnSua.Text = "Sửa (Enter)";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.BtnSua_Click);
            //
            // btnThem
            //
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(604, 14);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(160, 30);
            this.btnThem.TabIndex = 2;
            this.btnThem.Text = "Thêm mới (Insert)";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.BtnThem_Click);
            //
            // lblSoDong
            //
            this.lblSoDong.AutoSize = false;
            this.lblSoDong.ForeColor = System.Drawing.Color.FromArgb(107, 116, 128);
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
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 224);
            this.btnDong.FlatAppearance.BorderSize = 1;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(28, 34, 43);
            this.btnDong.Location = new System.Drawing.Point(960, 584);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(140, 30);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng (Esc)";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.BtnDong_Click);
            //
            // CuaSoDoiTuong
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 247);
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1120, 660);
            this.Controls.Add(this.pnlLuoi);
            this.Controls.Add(this.pnlTieuDe);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.lblSoDong);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(28, 34, 43);
            this.Name = "CuaSoDoiTuong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đối tượng sử dụng nước";
            this.pnlLuoi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlLuoi;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDoiTuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTheoNhanKhau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThueSuat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhiBVMT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoBac;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoKhachHang;
        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lblchkChiApDung;
        private System.Windows.Forms.CheckBox chkChiApDung;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Button btnDong;
    }
}
