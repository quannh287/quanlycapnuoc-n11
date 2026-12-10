namespace QuanLyCapNuoc.GiaoDien
{
    partial class HopThoaiDoiMatKhau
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
            this.lblMatKhauCu = new System.Windows.Forms.Label();
            this.txtMatKhauCu = new System.Windows.Forms.TextBox();
            this.lblMatKhauMoi = new System.Windows.Forms.Label();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.lblNhacLai = new System.Windows.Forms.Label();
            this.txtNhacLai = new System.Windows.Forms.TextBox();
            this.btnDoi = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblMatKhauCu
            //
            this.lblMatKhauCu.AutoSize = true;
            this.lblMatKhauCu.Location = new System.Drawing.Point(20, 25);
            this.lblMatKhauCu.Name = "lblMatKhauCu";
            this.lblMatKhauCu.Size = new System.Drawing.Size(0, 17);
            this.lblMatKhauCu.Text = "Mật khẩu hiện tại";
            //
            // txtMatKhauCu
            //
            this.txtMatKhauCu.Location = new System.Drawing.Point(210, 20);
            this.txtMatKhauCu.Name = "txtMatKhauCu";
            this.txtMatKhauCu.Size = new System.Drawing.Size(220, 26);
            this.txtMatKhauCu.UseSystemPasswordChar = true;
            //
            // lblMatKhauMoi
            //
            this.lblMatKhauMoi.AutoSize = true;
            this.lblMatKhauMoi.Location = new System.Drawing.Point(20, 65);
            this.lblMatKhauMoi.Name = "lblMatKhauMoi";
            this.lblMatKhauMoi.Size = new System.Drawing.Size(0, 17);
            this.lblMatKhauMoi.Text = "Mật khẩu mới";
            //
            // txtMatKhauMoi
            //
            this.txtMatKhauMoi.Location = new System.Drawing.Point(210, 60);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(220, 26);
            this.txtMatKhauMoi.UseSystemPasswordChar = true;
            //
            // lblNhacLai
            //
            this.lblNhacLai.AutoSize = true;
            this.lblNhacLai.Location = new System.Drawing.Point(20, 105);
            this.lblNhacLai.Name = "lblNhacLai";
            this.lblNhacLai.Size = new System.Drawing.Size(0, 17);
            this.lblNhacLai.Text = "Nhập lại";
            //
            // txtNhacLai
            //
            this.txtNhacLai.Location = new System.Drawing.Point(210, 100);
            this.txtNhacLai.Name = "txtNhacLai";
            this.txtNhacLai.Size = new System.Drawing.Size(220, 26);
            this.txtNhacLai.UseSystemPasswordChar = true;
            //
            // btnDoi
            //
            this.btnDoi.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.btnDoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDoi.FlatAppearance.BorderSize = 0;
            this.btnDoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnDoi.ForeColor = System.Drawing.Color.White;
            this.btnDoi.Location = new System.Drawing.Point(210, 150);
            this.btnDoi.Name = "btnDoi";
            this.btnDoi.Size = new System.Drawing.Size(120, 32);
            this.btnDoi.Text = "Đổi mật khẩu";
            this.btnDoi.UseVisualStyleBackColor = false;
            this.btnDoi.Click += new System.EventHandler(this.BtnDoi_Click);
            //
            // btnHuy
            //
            this.btnHuy.BackColor = System.Drawing.Color.White;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatAppearance.BorderSize = 1;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnHuy.Location = new System.Drawing.Point(340, 150);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 32);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.BtnHuy_Click);
            //
            // HopThoaiDoiMatKhau
            //
            this.AcceptButton = this.btnDoi;
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(480, 280);
            this.Controls.Add(this.lblMatKhauCu);
            this.Controls.Add(this.txtMatKhauCu);
            this.Controls.Add(this.lblMatKhauMoi);
            this.Controls.Add(this.txtMatKhauMoi);
            this.Controls.Add(this.lblNhacLai);
            this.Controls.Add(this.txtNhacLai);
            this.Controls.Add(this.btnDoi);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HopThoaiDoiMatKhau";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đổi mật khẩu";
            this.Shown += new System.EventHandler(this.HopThoaiDoiMatKhau_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblMatKhauCu;
        private System.Windows.Forms.TextBox txtMatKhauCu;
        private System.Windows.Forms.Label lblMatKhauMoi;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private System.Windows.Forms.Label lblNhacLai;
        private System.Windows.Forms.TextBox txtNhacLai;
        private System.Windows.Forms.Button btnDoi;
        private System.Windows.Forms.Button btnHuy;
    }
}
