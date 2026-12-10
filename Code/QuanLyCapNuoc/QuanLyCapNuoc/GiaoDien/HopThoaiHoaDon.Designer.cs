namespace QuanLyCapNuoc.GiaoDien
{
    partial class HopThoaiHoaDon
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
            this.lblThongTin = new System.Windows.Forms.Label();
            this.luoi = new System.Windows.Forms.DataGridView();
            this.colBac = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKhoang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoM3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.lblNgayThu = new System.Windows.Forms.Label();
            this.dtpNgayThu = new System.Windows.Forms.DateTimePicker();
            this.btnThuTien = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).BeginInit();
            this.SuspendLayout();
            //
            // lblThongTin
            //
            this.lblThongTin.AutoSize = false;
            this.lblThongTin.Location = new System.Drawing.Point(20, 16);
            this.lblThongTin.Name = "lblThongTin";
            this.lblThongTin.Size = new System.Drawing.Size(560, 90);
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
            this.colBac,
            this.colKhoang,
            this.colSoM3,
            this.colDonGia,
            this.colThanhTien});
            this.luoi.EnableHeadersVisualStyles = false;
            this.luoi.GridColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.luoi.Location = new System.Drawing.Point(20, 112);
            this.luoi.MultiSelect = false;
            this.luoi.Name = "luoi";
            this.luoi.ReadOnly = true;
            this.luoi.RowHeadersVisible = false;
            this.luoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.luoi.Size = new System.Drawing.Size(560, 260);
            //
            // colBac
            //
            this.colBac.DataPropertyName = "BacChu";
            this.colBac.FillWeight = 12F;
            this.colBac.HeaderText = "Bậc";
            this.colBac.Name = "colBac";
            this.colBac.ReadOnly = true;
            //
            // colKhoang
            //
            this.colKhoang.DataPropertyName = "KhoangChu";
            this.colKhoang.FillWeight = 22F;
            this.colKhoang.HeaderText = "Mức dùng";
            this.colKhoang.Name = "colKhoang";
            this.colKhoang.ReadOnly = true;
            //
            // colSoM3
            //
            this.colSoM3.DataPropertyName = "SoM3";
            this.colSoM3.FillWeight = 10F;
            this.colSoM3.HeaderText = "m³";
            this.colSoM3.Name = "colSoM3";
            this.colSoM3.ReadOnly = true;
            //
            // colDonGia
            //
            this.colDonGia.DataPropertyName = "DonGia";
            this.colDonGia.FillWeight = 18F;
            this.colDonGia.HeaderText = "Đơn giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            //
            // colThanhTien
            //
            this.colThanhTien.DataPropertyName = "ThanhTien";
            this.colThanhTien.FillWeight = 20F;
            this.colThanhTien.HeaderText = "Thành tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            //
            // lblTongTien
            //
            this.lblTongTien.AutoSize = false;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.lblTongTien.ForeColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.lblTongTien.Location = new System.Drawing.Point(20, 382);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(560, 26);
            //
            // lblNgayThu
            //
            this.lblNgayThu.AutoSize = false;
            this.lblNgayThu.Location = new System.Drawing.Point(20, 424);
            this.lblNgayThu.Name = "lblNgayThu";
            this.lblNgayThu.Size = new System.Drawing.Size(120, 26);
            this.lblNgayThu.Text = "Ngày thu tiền";
            //
            // dtpNgayThu
            //
            this.dtpNgayThu.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayThu.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayThu.Location = new System.Drawing.Point(150, 420);
            this.dtpNgayThu.Name = "dtpNgayThu";
            this.dtpNgayThu.Size = new System.Drawing.Size(180, 26);
            //
            // btnThuTien
            //
            this.btnThuTien.BackColor = System.Drawing.Color.FromArgb(0x3F, 0xA7, 0xA0);
            this.btnThuTien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThuTien.FlatAppearance.BorderSize = 0;
            this.btnThuTien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThuTien.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnThuTien.ForeColor = System.Drawing.Color.White;
            this.btnThuTien.Location = new System.Drawing.Point(340, 470);
            this.btnThuTien.Name = "btnThuTien";
            this.btnThuTien.Size = new System.Drawing.Size(120, 34);
            this.btnThuTien.Text = "Thu tiền";
            this.btnThuTien.UseVisualStyleBackColor = false;
            this.btnThuTien.Click += new System.EventHandler(this.BtnThuTien_Click);
            //
            // btnDong
            //
            this.btnDong.BackColor = System.Drawing.Color.White;
            this.btnDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDong.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnDong.FlatAppearance.BorderSize = 1;
            this.btnDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDong.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnDong.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnDong.Location = new System.Drawing.Point(470, 470);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 34);
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.BtnDong_Click);
            //
            // HopThoaiHoaDon
            //
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(620, 560);
            this.Controls.Add(this.lblThongTin);
            this.Controls.Add(this.luoi);
            this.Controls.Add(this.lblTongTien);
            this.Controls.Add(this.lblNgayThu);
            this.Controls.Add(this.dtpNgayThu);
            this.Controls.Add(this.btnThuTien);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HopThoaiHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hóa đơn";
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblThongTin;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBac;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKhoang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoM3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Label lblNgayThu;
        private System.Windows.Forms.DateTimePicker dtpNgayThu;
        private System.Windows.Forms.Button btnThuTien;
        private System.Windows.Forms.Button btnDong;
    }
}
