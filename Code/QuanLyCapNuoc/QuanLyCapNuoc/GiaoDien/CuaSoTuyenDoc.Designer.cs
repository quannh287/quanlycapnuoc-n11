namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoTuyenDoc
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
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblPhuDe = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblchkChiHoatDong = new System.Windows.Forms.Label();
            this.chkChiHoatDong = new System.Windows.Forms.CheckBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.pnlLuoi = new System.Windows.Forms.Panel();
            this.luoi = new System.Windows.Forms.DataGridView();
            this.colTenTuyen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhuVuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoKhachHang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrangChu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            this.pnlTieuDe.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.pnlLuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).BeginInit();
            this.SuspendLayout();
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
            this.lblTieuDe.Text = "Tuyến đọc số";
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
            this.lblPhuDe.Text = "Địa bàn chia thành các tuyến, mỗi tuyến giao cho một nhân viên ghi số.";
            this.lblPhuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlLoc
            //
            this.pnlLoc.BackColor = System.Drawing.Color.White;
            this.pnlLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLoc.Controls.Add(this.lblchkChiHoatDong);
            this.pnlLoc.Controls.Add(this.chkChiHoatDong);
            this.pnlLoc.Controls.Add(this.btnThem);
            this.pnlLoc.Controls.Add(this.btnSua);
            this.pnlLoc.Controls.Add(this.btnXoa);
            this.pnlLoc.Location = new System.Drawing.Point(20, 100);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1080, 58);
            this.pnlLoc.TabIndex = 1;
            //
            // lblchkChiHoatDong
            //
            this.lblchkChiHoatDong.AutoSize = false;
            this.lblchkChiHoatDong.Location = new System.Drawing.Point(16, 6);
            this.lblchkChiHoatDong.Name = "lblchkChiHoatDong";
            this.lblchkChiHoatDong.Size = new System.Drawing.Size(260, 18);
            this.lblchkChiHoatDong.TabIndex = 0;
            this.lblchkChiHoatDong.Text = "Chỉ hiện tuyến còn hoạt động";
            this.lblchkChiHoatDong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkChiHoatDong
            //
            this.chkChiHoatDong.AutoSize = false;
            this.chkChiHoatDong.Location = new System.Drawing.Point(16, 28);
            this.chkChiHoatDong.Name = "chkChiHoatDong";
            this.chkChiHoatDong.Size = new System.Drawing.Size(260, 20);
            this.chkChiHoatDong.TabIndex = 1;
            this.chkChiHoatDong.Text = "Chỉ hiện tuyến còn hoạt động";
            this.chkChiHoatDong.UseVisualStyleBackColor = true;
            this.chkChiHoatDong.CheckedChanged += new System.EventHandler(this.ChkChiHoatDong_CheckedChanged);
            //
            // btnThem
            //
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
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
            // btnSua
            //
            this.btnSua.BackColor = System.Drawing.Color.White;
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnSua.FlatAppearance.BorderSize = 1;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnSua.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnSua.Location = new System.Drawing.Point(772, 14);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(144, 30);
            this.btnSua.TabIndex = 3;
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
            this.btnXoa.Location = new System.Drawing.Point(924, 14);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(140, 30);
            this.btnXoa.TabIndex = 4;
            this.btnXoa.Text = "Xóa (Delete)";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.BtnXoa_Click);
            //
            // pnlLuoi
            //
            this.pnlLuoi.BackColor = System.Drawing.Color.White;
            this.pnlLuoi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLuoi.Controls.Add(this.luoi);
            this.pnlLuoi.Location = new System.Drawing.Point(20, 170);
            this.pnlLuoi.Name = "pnlLuoi";
            this.pnlLuoi.Size = new System.Drawing.Size(1080, 400);
            this.pnlLuoi.TabIndex = 2;
            //
            // luoi
            //
            this.luoi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.luoi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTenTuyen,
            this.colKhuVuc,
            this.colTenNhanVien,
            this.colSoKhachHang,
            this.colTinhTrangChu});
            this.luoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.luoi.Location = new System.Drawing.Point(0, 0);
            this.luoi.Name = "luoi";
            this.luoi.RowHeadersVisible = false;
            this.luoi.Size = new System.Drawing.Size(1078, 398);
            this.luoi.TabIndex = 0;
            this.luoi.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Luoi_CellDoubleClick);
            //
            // colTenTuyen
            //
            this.colTenTuyen.DataPropertyName = "TenTuyen";
            this.colTenTuyen.FillWeight = 24F;
            this.colTenTuyen.HeaderText = "Tên tuyến";
            this.colTenTuyen.Name = "colTenTuyen";
            //
            // colKhuVuc
            //
            this.colKhuVuc.DataPropertyName = "KhuVuc";
            this.colKhuVuc.FillWeight = 26F;
            this.colKhuVuc.HeaderText = "Khu vực";
            this.colKhuVuc.Name = "colKhuVuc";
            //
            // colTenNhanVien
            //
            this.colTenNhanVien.DataPropertyName = "TenNhanVien";
            this.colTenNhanVien.FillWeight = 22F;
            this.colTenNhanVien.HeaderText = "Nhân viên ghi số";
            this.colTenNhanVien.Name = "colTenNhanVien";
            //
            // colSoKhachHang
            //
            this.colSoKhachHang.DataPropertyName = "SoKhachHang";
            this.colSoKhachHang.FillWeight = 14F;
            this.colSoKhachHang.HeaderText = "Số khách hàng";
            this.colSoKhachHang.Name = "colSoKhachHang";
            //
            // colTinhTrangChu
            //
            this.colTinhTrangChu.DataPropertyName = "TinhTrangChu";
            this.colTinhTrangChu.FillWeight = 14F;
            this.colTinhTrangChu.HeaderText = "Tình trạng";
            this.colTinhTrangChu.Name = "colTinhTrangChu";
            //
            // lblSoDong
            //
            this.lblSoDong.AutoSize = false;
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoDong.ForeColor = System.Drawing.Color.FromArgb(0x6B, 0x74, 0x80);
            this.lblSoDong.Location = new System.Drawing.Point(22, 588);
            this.lblSoDong.Name = "lblSoDong";
            this.lblSoDong.Size = new System.Drawing.Size(480, 22);
            this.lblSoDong.TabIndex = 3;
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
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng (Esc)";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.BtnDong_Click);
            //
            // CuaSoTuyenDoc
            //
            // Tắt tự co giãn theo phông. Ở chế độ Font, WinForms nhân mọi tọa
            // độ với tỉ lệ giữa phông lúc chạy và phông lúc thiết kế - nhưng hệ
            // số theo chiều dọc và chiều ngang khác nhau, nên ô nằm sát đáy một
            // mảnh sẽ tụt hẳn ra ngoài mảnh ấy. Đặt None thì tọa độ trong tệp
            // này đúng y như đo được, và máy đo bố cục đối chiếu được với chính
            // các con số ở đây.
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1120, 660);
            this.Controls.Add(this.lblSoDong);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.pnlLuoi);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.Name = "CuaSoTuyenDoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tuyến đọc số";
            // Neo lai: cua so co the bi thu nho cho vua man hinh, o nao
            // khong neo se dung yen tai cho cu va tut ra ngoai mep duoi.
            this.pnlLuoi.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Load += new System.EventHandler(this.CuaSoTuyenDoc_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlLoc.ResumeLayout(false);
            this.pnlLuoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblPhuDe;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lblchkChiHoatDong;
        private System.Windows.Forms.CheckBox chkChiHoatDong;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Panel pnlLuoi;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenTuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhuVuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTinhTrangChu;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Button btnDong;
    }
}
