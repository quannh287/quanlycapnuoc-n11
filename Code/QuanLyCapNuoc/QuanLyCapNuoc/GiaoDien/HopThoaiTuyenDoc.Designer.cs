namespace QuanLyCapNuoc.GiaoDien
{
    partial class HopThoaiTuyenDoc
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
            this.lblTenTuyen = new System.Windows.Forms.Label();
            this.txtTenTuyen = new System.Windows.Forms.TextBox();
            this.lblKhuVuc = new System.Windows.Forms.Label();
            this.txtKhuVuc = new System.Windows.Forms.TextBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblConHoatDong = new System.Windows.Forms.Label();
            this.chkConHoatDong = new System.Windows.Forms.CheckBox();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTenTuyen
            //
            this.lblTenTuyen.AutoSize = true;
            this.lblTenTuyen.Location = new System.Drawing.Point(20, 25);
            this.lblTenTuyen.Name = "lblTenTuyen";
            this.lblTenTuyen.Size = new System.Drawing.Size(0, 17);
            this.lblTenTuyen.Text = "Tên tuyến";
            //
            // txtTenTuyen
            //
            this.txtTenTuyen.Location = new System.Drawing.Point(210, 20);
            this.txtTenTuyen.Name = "txtTenTuyen";
            this.txtTenTuyen.Size = new System.Drawing.Size(260, 26);
            //
            // lblKhuVuc
            //
            this.lblKhuVuc.AutoSize = true;
            this.lblKhuVuc.Location = new System.Drawing.Point(20, 65);
            this.lblKhuVuc.Name = "lblKhuVuc";
            this.lblKhuVuc.Size = new System.Drawing.Size(0, 17);
            this.lblKhuVuc.Text = "Khu vực";
            //
            // txtKhuVuc
            //
            this.txtKhuVuc.Location = new System.Drawing.Point(210, 60);
            this.txtKhuVuc.Name = "txtKhuVuc";
            this.txtKhuVuc.Size = new System.Drawing.Size(260, 26);
            //
            // lblNhanVien
            //
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Location = new System.Drawing.Point(20, 105);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(0, 17);
            this.lblNhanVien.Text = "Nhân viên phụ trách";
            //
            // cboNhanVien
            //
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.Location = new System.Drawing.Point(210, 100);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(260, 26);
            //
            // lblConHoatDong
            //
            this.lblConHoatDong.AutoSize = true;
            this.lblConHoatDong.Location = new System.Drawing.Point(20, 145);
            this.lblConHoatDong.Name = "lblConHoatDong";
            this.lblConHoatDong.Size = new System.Drawing.Size(0, 17);
            this.lblConHoatDong.Text = "Đang hoạt động";
            //
            // chkConHoatDong
            //
            this.chkConHoatDong.Location = new System.Drawing.Point(210, 140);
            this.chkConHoatDong.Name = "chkConHoatDong";
            this.chkConHoatDong.Size = new System.Drawing.Size(260, 24);
            //
            // btnLuu
            //
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(0x1F, 0x3A, 0x5F);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatAppearance.BorderSize = 0;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(210, 190);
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
            this.btnHuy.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.btnHuy.FlatAppearance.BorderSize = 1;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.btnHuy.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.btnHuy.Location = new System.Drawing.Point(340, 190);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(120, 32);
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = false;
            this.btnHuy.Click += new System.EventHandler(this.BtnHuy_Click);
            //
            // HopThoaiTuyenDoc
            //
            this.AcceptButton = this.btnLuu;
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(510, 280);
            this.Controls.Add(this.lblTenTuyen);
            this.Controls.Add(this.txtTenTuyen);
            this.Controls.Add(this.lblKhuVuc);
            this.Controls.Add(this.txtKhuVuc);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.cboNhanVien);
            this.Controls.Add(this.lblConHoatDong);
            this.Controls.Add(this.chkConHoatDong);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.ForeColor = System.Drawing.Color.FromArgb(0x1C, 0x22, 0x2B);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HopThoaiTuyenDoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm tuyến đọc số";
            this.Shown += new System.EventHandler(this.HopThoaiTuyenDoc_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTenTuyen;
        private System.Windows.Forms.TextBox txtTenTuyen;
        private System.Windows.Forms.Label lblKhuVuc;
        private System.Windows.Forms.TextBox txtKhuVuc;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblConHoatDong;
        private System.Windows.Forms.CheckBox chkConHoatDong;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
    }
}
