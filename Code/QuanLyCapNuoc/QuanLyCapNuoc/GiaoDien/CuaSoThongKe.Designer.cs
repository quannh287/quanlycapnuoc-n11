namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoThongKe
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
            this.lblLoai = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.lblKy = new System.Windows.Forms.Label();
            this.cboKy = new System.Windows.Forms.ComboBox();
            this.btnXem = new System.Windows.Forms.Button();
            this.luoi = new System.Windows.Forms.DataGridView();
            this.lblSoDong = new System.Windows.Forms.Label();
            this.btnDong = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).BeginInit();
            this.SuspendLayout();
            //
            // lblLoai
            //
            this.lblLoai.AutoSize = true;
            this.lblLoai.Location = new System.Drawing.Point(15, 17);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(97, 17);
            this.lblLoai.TabIndex = 0;
            this.lblLoai.Text = "Loại thống kê";
            //
            // cboLoai
            //
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.Location = new System.Drawing.Point(145, 12);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(340, 26);
            this.cboLoai.TabIndex = 1;
            this.cboLoai.SelectedIndexChanged += new System.EventHandler(this.CboLoai_SelectedIndexChanged);
            //
            // lblKy
            //
            this.lblKy.AutoSize = true;
            this.lblKy.Location = new System.Drawing.Point(505, 17);
            this.lblKy.Name = "lblKy";
            this.lblKy.Size = new System.Drawing.Size(27, 17);
            this.lblKy.TabIndex = 2;
            this.lblKy.Text = "Kỳ";
            //
            // cboKy
            //
            this.cboKy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKy.Location = new System.Drawing.Point(545, 12);
            this.cboKy.Name = "cboKy";
            this.cboKy.Size = new System.Drawing.Size(190, 26);
            this.cboKy.TabIndex = 3;
            //
            // btnXem
            //
            this.btnXem.BackColor = System.Drawing.Color.FromArgb(0x3F, 0xA7, 0xA0);
            this.btnXem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXem.FlatAppearance.BorderSize = 0;
            this.btnXem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.btnXem.ForeColor = System.Drawing.Color.White;
            this.btnXem.Location = new System.Drawing.Point(755, 10);
            this.btnXem.Name = "btnXem";
            this.btnXem.Size = new System.Drawing.Size(110, 30);
            this.btnXem.TabIndex = 4;
            this.btnXem.Text = "Xem";
            this.btnXem.UseVisualStyleBackColor = false;
            this.btnXem.Click += new System.EventHandler(this.BtnXem_Click);
            //
            // luoi
            //
            // Lưới này đổi hẳn bộ cột tùy loại báo cáo đang chọn (xem Xem() và
            // DungCotTheoBang trong CuaSoThongKe.cs), nên không khai cột cố định
            // ở đây - Designer vẫn cho kéo thả, mở "Edit Columns..." bình thường,
            // chỉ là lúc chạy cột được dựng lại hoàn toàn theo dữ liệu thật.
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
            this.luoi.EnableHeadersVisualStyles = false;
            this.luoi.GridColor = System.Drawing.Color.FromArgb(0xD5, 0xDA, 0xE0);
            this.luoi.Location = new System.Drawing.Point(15, 50);
            this.luoi.MultiSelect = false;
            this.luoi.Name = "luoi";
            this.luoi.ReadOnly = true;
            this.luoi.RowHeadersVisible = false;
            this.luoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.luoi.Size = new System.Drawing.Size(1470, 793);
            this.luoi.TabIndex = 5;
            //
            // lblSoDong
            //
            this.lblSoDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoDong.Location = new System.Drawing.Point(15, 857);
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
            this.btnDong.Location = new System.Drawing.Point(1375, 853);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(110, 32);
            this.btnDong.TabIndex = 7;
            this.btnDong.Text = "Đóng";
            this.btnDong.UseVisualStyleBackColor = false;
            this.btnDong.Click += new System.EventHandler(this.BtnDong_Click);
            //
            // CuaSoThongKe
            //
            this.BackColor = System.Drawing.Color.FromArgb(0xFA, 0xFA, 0xF7);
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1500, 900);
            this.Controls.Add(this.lblLoai);
            this.Controls.Add(this.cboLoai);
            this.Controls.Add(this.lblKy);
            this.Controls.Add(this.cboKy);
            this.Controls.Add(this.btnXem);
            this.Controls.Add(this.luoi);
            this.Controls.Add(this.lblSoDong);
            this.Controls.Add(this.btnDong);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "CuaSoThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bảng thống kê";
            this.Load += new System.EventHandler(this.CuaSoThongKe_Load);
            this.Shown += new System.EventHandler(this.CuaSoThongKe_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.luoi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.Label lblKy;
        private System.Windows.Forms.ComboBox cboKy;
        private System.Windows.Forms.Button btnXem;
        private System.Windows.Forms.DataGridView luoi;
        private System.Windows.Forms.Label lblSoDong;
        private System.Windows.Forms.Button btnDong;
    }
}
