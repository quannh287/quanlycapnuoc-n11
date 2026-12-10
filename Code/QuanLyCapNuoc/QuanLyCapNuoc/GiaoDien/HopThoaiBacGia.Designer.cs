namespace QuanLyCapNuoc.GiaoDien
{
    partial class HopThoaiBacGia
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
            this.lblDoiTuong = new System.Windows.Forms.Label();
            this.cboDoiTuong = new System.Windows.Forms.ComboBox();
            this.lblNgayHieuLuc = new System.Windows.Forms.Label();
            this.dtpNgayHieuLuc = new System.Windows.Forms.DateTimePicker();
            this.lblSoBac = new System.Windows.Forms.Label();
            this.numBac = new System.Windows.Forms.NumericUpDown();
            this.lblMocDuoi = new System.Windows.Forms.Label();
            this.numTuM3 = new System.Windows.Forms.NumericUpDown();
            this.lblKhongGioiHan = new System.Windows.Forms.Label();
            this.chkKhongGioiHan = new System.Windows.Forms.CheckBox();
            this.lblMocTren = new System.Windows.Forms.Label();
            this.numDenM3 = new System.Windows.Forms.NumericUpDown();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.txtGhiChu = new System.Windows.Forms.TextBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numBac)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTuM3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDenM3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            this.SuspendLayout();
            //
            // lblDoiTuong
            //
            this.lblDoiTuong.AutoSize = true;
            this.lblDoiTuong.Location = new System.Drawing.Point(20, 25);
            this.lblDoiTuong.Name = "lblDoiTuong";
            this.lblDoiTuong.Size = new System.Drawing.Size(0, 17);
            this.lblDoiTuong.Text = "Đối tượng";
            //
            // cboDoiTuong
            //
            this.cboDoiTuong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDoiTuong.Location = new System.Drawing.Point(210, 20);
            this.cboDoiTuong.Name = "cboDoiTuong";
            this.cboDoiTuong.Size = new System.Drawing.Size(260, 26);
            //
            // lblNgayHieuLuc
            //
            this.lblNgayHieuLuc.AutoSize = true;
            this.lblNgayHieuLuc.Location = new System.Drawing.Point(20, 61);
            this.lblNgayHieuLuc.Name = "lblNgayHieuLuc";
            this.lblNgayHieuLuc.Size = new System.Drawing.Size(0, 17);
            this.lblNgayHieuLuc.Text = "Hiệu lực từ ngày";
            //
            // dtpNgayHieuLuc
            //
            this.dtpNgayHieuLuc.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayHieuLuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayHieuLuc.Location = new System.Drawing.Point(210, 56);
            this.dtpNgayHieuLuc.Name = "dtpNgayHieuLuc";
            this.dtpNgayHieuLuc.Size = new System.Drawing.Size(260, 26);
            //
            // lblSoBac
            //
            this.lblSoBac.AutoSize = true;
            this.lblSoBac.Location = new System.Drawing.Point(20, 97);
            this.lblSoBac.Name = "lblSoBac";
            this.lblSoBac.Size = new System.Drawing.Size(0, 17);
            this.lblSoBac.Text = "Số hiệu bậc";
            //
            // numBac
            //
            this.numBac.Location = new System.Drawing.Point(210, 92);
            this.numBac.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numBac.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numBac.Name = "numBac";
            this.numBac.Size = new System.Drawing.Size(260, 26);
            this.numBac.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblMocDuoi
            //
            this.lblMocDuoi.AutoSize = true;
            this.lblMocDuoi.Location = new System.Drawing.Point(20, 133);
            this.lblMocDuoi.Name = "lblMocDuoi";
            this.lblMocDuoi.Size = new System.Drawing.Size(0, 17);
            this.lblMocDuoi.Text = "Mốc dưới (m³)";
            //
            // numTuM3
            //
            this.numTuM3.Location = new System.Drawing.Point(210, 128);
            this.numTuM3.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numTuM3.Name = "numTuM3";
            this.numTuM3.Size = new System.Drawing.Size(260, 26);
            //
            // lblKhongGioiHan
            //
            this.lblKhongGioiHan.AutoSize = true;
            this.lblKhongGioiHan.Location = new System.Drawing.Point(20, 169);
            this.lblKhongGioiHan.Name = "lblKhongGioiHan";
            this.lblKhongGioiHan.Size = new System.Drawing.Size(0, 17);
            this.lblKhongGioiHan.Text = "Không giới hạn trên";
            //
            // chkKhongGioiHan
            //
            this.chkKhongGioiHan.Location = new System.Drawing.Point(210, 164);
            this.chkKhongGioiHan.Name = "chkKhongGioiHan";
            this.chkKhongGioiHan.Size = new System.Drawing.Size(260, 24);
            this.chkKhongGioiHan.CheckedChanged += new System.EventHandler(this.ChkKhongGioiHan_CheckedChanged);
            //
            // lblMocTren
            //
            this.lblMocTren.AutoSize = true;
            this.lblMocTren.Location = new System.Drawing.Point(20, 205);
            this.lblMocTren.Name = "lblMocTren";
            this.lblMocTren.Size = new System.Drawing.Size(0, 17);
            this.lblMocTren.Text = "Mốc trên (m³)";
            //
            // numDenM3
            //
            this.numDenM3.Location = new System.Drawing.Point(210, 200);
            this.numDenM3.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numDenM3.Name = "numDenM3";
            this.numDenM3.Size = new System.Drawing.Size(260, 26);
            //
            // lblDonGia
            //
            this.lblDonGia.AutoSize = true;
            this.lblDonGia.Location = new System.Drawing.Point(20, 241);
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Size = new System.Drawing.Size(0, 17);
            this.lblDonGia.Text = "Đơn giá (đ/m³)";
            //
            // numDonGia
            //
            this.numDonGia.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            this.numDonGia.Location = new System.Drawing.Point(210, 236);
            this.numDonGia.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new System.Drawing.Size(260, 26);
            //
            // lblGhiChu
            //
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(20, 277);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(0, 17);
            this.lblGhiChu.Text = "Ghi chú";
            //
            // txtGhiChu
            //
            this.txtGhiChu.Location = new System.Drawing.Point(210, 272);
            this.txtGhiChu.Name = "txtGhiChu";
            this.txtGhiChu.Size = new System.Drawing.Size(260, 26);
            //
            // btnLuu
            //
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(210, 318);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(120, 32);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.BtnLuu_Click);
            //
            // btnHuy
            //
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatAppearance.BorderSize = 1;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnHuy.Location = new System.Drawing.Point(340, 318);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(120, 32);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.BtnHuy_Click);
            //
            // HopThoaiBacGia
            //
            this.AcceptButton = this.btnLuu;
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(510, 400);
            this.Controls.Add(this.lblDoiTuong);
            this.Controls.Add(this.cboDoiTuong);
            this.Controls.Add(this.lblNgayHieuLuc);
            this.Controls.Add(this.dtpNgayHieuLuc);
            this.Controls.Add(this.lblSoBac);
            this.Controls.Add(this.numBac);
            this.Controls.Add(this.lblMocDuoi);
            this.Controls.Add(this.numTuM3);
            this.Controls.Add(this.lblKhongGioiHan);
            this.Controls.Add(this.chkKhongGioiHan);
            this.Controls.Add(this.lblMocTren);
            this.Controls.Add(this.numDenM3);
            this.Controls.Add(this.lblDonGia);
            this.Controls.Add(this.numDonGia);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.txtGhiChu);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HopThoaiBacGia";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm bậc giá";
            this.Shown += new System.EventHandler(this.HopThoaiBacGia_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.numBac)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTuM3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDenM3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblDoiTuong;
        private System.Windows.Forms.ComboBox cboDoiTuong;
        private System.Windows.Forms.Label lblNgayHieuLuc;
        private System.Windows.Forms.DateTimePicker dtpNgayHieuLuc;
        private System.Windows.Forms.Label lblSoBac;
        private System.Windows.Forms.NumericUpDown numBac;
        private System.Windows.Forms.Label lblMocDuoi;
        private System.Windows.Forms.NumericUpDown numTuM3;
        private System.Windows.Forms.Label lblKhongGioiHan;
        private System.Windows.Forms.CheckBox chkKhongGioiHan;
        private System.Windows.Forms.Label lblMocTren;
        private System.Windows.Forms.NumericUpDown numDenM3;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TextBox txtGhiChu;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
