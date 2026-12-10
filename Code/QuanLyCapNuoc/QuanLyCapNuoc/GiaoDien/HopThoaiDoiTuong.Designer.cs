namespace QuanLyCapNuoc.GiaoDien
{
    partial class HopThoaiDoiTuong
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
            this.lblTenDoiTuong = new System.Windows.Forms.Label();
            this.txtTenDoiTuong = new System.Windows.Forms.TextBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.txtMoTa = new System.Windows.Forms.TextBox();
            this.lblTheoNhanKhau = new System.Windows.Forms.Label();
            this.chkTheoNhanKhau = new System.Windows.Forms.CheckBox();
            this.lblThueSuat = new System.Windows.Forms.Label();
            this.numThueSuat = new System.Windows.Forms.NumericUpDown();
            this.lblPhiBVMT = new System.Windows.Forms.Label();
            this.numPhiBVMT = new System.Windows.Forms.NumericUpDown();
            this.lblConApDung = new System.Windows.Forms.Label();
            this.chkConApDung = new System.Windows.Forms.CheckBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numThueSuat)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPhiBVMT)).BeginInit();
            this.SuspendLayout();
            //
            // lblTenDoiTuong
            //
            this.lblTenDoiTuong.AutoSize = true;
            this.lblTenDoiTuong.Location = new System.Drawing.Point(20, 25);
            this.lblTenDoiTuong.Name = "lblTenDoiTuong";
            this.lblTenDoiTuong.Size = new System.Drawing.Size(0, 17);
            this.lblTenDoiTuong.Text = "Tên đối tượng";
            //
            // txtTenDoiTuong
            //
            this.txtTenDoiTuong.Location = new System.Drawing.Point(210, 20);
            this.txtTenDoiTuong.Name = "txtTenDoiTuong";
            this.txtTenDoiTuong.Size = new System.Drawing.Size(260, 26);
            //
            // lblMoTa
            //
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Location = new System.Drawing.Point(20, 65);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(0, 17);
            this.lblMoTa.Text = "Mô tả";
            //
            // txtMoTa
            //
            this.txtMoTa.Location = new System.Drawing.Point(210, 60);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(260, 26);
            //
            // lblTheoNhanKhau
            //
            this.lblTheoNhanKhau.AutoSize = true;
            this.lblTheoNhanKhau.Location = new System.Drawing.Point(20, 105);
            this.lblTheoNhanKhau.Name = "lblTheoNhanKhau";
            this.lblTheoNhanKhau.Size = new System.Drawing.Size(0, 17);
            this.lblTheoNhanKhau.Text = "Tính theo nhân khẩu";
            //
            // chkTheoNhanKhau
            //
            this.chkTheoNhanKhau.Location = new System.Drawing.Point(210, 100);
            this.chkTheoNhanKhau.Name = "chkTheoNhanKhau";
            this.chkTheoNhanKhau.Size = new System.Drawing.Size(260, 24);
            //
            // lblThueSuat
            //
            this.lblThueSuat.AutoSize = true;
            this.lblThueSuat.Location = new System.Drawing.Point(20, 145);
            this.lblThueSuat.Name = "lblThueSuat";
            this.lblThueSuat.Size = new System.Drawing.Size(0, 17);
            this.lblThueSuat.Text = "Thuế GTGT (%)";
            //
            // numThueSuat
            //
            this.numThueSuat.DecimalPlaces = 2;
            this.numThueSuat.Location = new System.Drawing.Point(210, 140);
            this.numThueSuat.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.numThueSuat.Name = "numThueSuat";
            this.numThueSuat.Size = new System.Drawing.Size(260, 26);
            //
            // lblPhiBVMT
            //
            this.lblPhiBVMT.AutoSize = true;
            this.lblPhiBVMT.Location = new System.Drawing.Point(20, 185);
            this.lblPhiBVMT.Name = "lblPhiBVMT";
            this.lblPhiBVMT.Size = new System.Drawing.Size(0, 17);
            this.lblPhiBVMT.Text = "Phí BVMT (%)";
            //
            // numPhiBVMT
            //
            this.numPhiBVMT.DecimalPlaces = 2;
            this.numPhiBVMT.Location = new System.Drawing.Point(210, 180);
            this.numPhiBVMT.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numPhiBVMT.Name = "numPhiBVMT";
            this.numPhiBVMT.Size = new System.Drawing.Size(260, 26);
            //
            // lblConApDung
            //
            this.lblConApDung.AutoSize = true;
            this.lblConApDung.Location = new System.Drawing.Point(20, 225);
            this.lblConApDung.Name = "lblConApDung";
            this.lblConApDung.Size = new System.Drawing.Size(0, 17);
            this.lblConApDung.Text = "Còn áp dụng";
            //
            // chkConApDung
            //
            this.chkConApDung.Location = new System.Drawing.Point(210, 220);
            this.chkConApDung.Name = "chkConApDung";
            this.chkConApDung.Size = new System.Drawing.Size(260, 24);
            //
            // btnLuu
            //
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(210, 270);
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
            this.btnHuy.Location = new System.Drawing.Point(340, 270);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(120, 32);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.BtnHuy_Click);
            //
            // HopThoaiDoiTuong
            //
            this.AcceptButton = this.btnLuu;
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(490, 322);
            this.Controls.Add(this.lblTenDoiTuong);
            this.Controls.Add(this.txtTenDoiTuong);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.txtMoTa);
            this.Controls.Add(this.lblTheoNhanKhau);
            this.Controls.Add(this.chkTheoNhanKhau);
            this.Controls.Add(this.lblThueSuat);
            this.Controls.Add(this.numThueSuat);
            this.Controls.Add(this.lblPhiBVMT);
            this.Controls.Add(this.numPhiBVMT);
            this.Controls.Add(this.lblConApDung);
            this.Controls.Add(this.chkConApDung);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HopThoaiDoiTuong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm đối tượng sử dụng";
            this.Shown += new System.EventHandler(this.HopThoaiDoiTuong_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.numThueSuat)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPhiBVMT)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTenDoiTuong;
        private System.Windows.Forms.TextBox txtTenDoiTuong;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.TextBox txtMoTa;
        private System.Windows.Forms.Label lblTheoNhanKhau;
        private System.Windows.Forms.CheckBox chkTheoNhanKhau;
        private System.Windows.Forms.Label lblThueSuat;
        private System.Windows.Forms.NumericUpDown numThueSuat;
        private System.Windows.Forms.Label lblPhiBVMT;
        private System.Windows.Forms.NumericUpDown numPhiBVMT;
        private System.Windows.Forms.Label lblConApDung;
        private System.Windows.Forms.CheckBox chkConApDung;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
