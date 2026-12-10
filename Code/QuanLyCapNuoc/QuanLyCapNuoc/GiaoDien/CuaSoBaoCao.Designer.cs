namespace QuanLyCapNuoc.GiaoDien
{
    partial class CuaSoBaoCao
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
            this.trinhXem = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.dai = new System.Windows.Forms.Panel();
            this.nutBangKe = new System.Windows.Forms.Button();
            this.nutHoaDon = new System.Windows.Forms.Button();
            this.nhan = new System.Windows.Forms.Label();
            this.dai.SuspendLayout();
            this.SuspendLayout();
            //
            // trinhXem
            //
            this.trinhXem.DisplayStatusBar = false;
            this.trinhXem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.trinhXem.Location = new System.Drawing.Point(0, 54);
            this.trinhXem.Name = "trinhXem";
            this.trinhXem.ShowCloseButton = false;
            this.trinhXem.ShowGroupTreeButton = false;
            this.trinhXem.ShowLogo = false;
            this.trinhXem.ShowParameterPanelButton = false;
            this.trinhXem.Size = new System.Drawing.Size(1060, 646);
            this.trinhXem.TabIndex = 0;
            this.trinhXem.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            //
            // dai
            //
            this.dai.BackColor = System.Drawing.Color.White;
            this.dai.Controls.Add(this.nutBangKe);
            this.dai.Controls.Add(this.nutHoaDon);
            this.dai.Controls.Add(this.nhan);
            this.dai.Dock = System.Windows.Forms.DockStyle.Top;
            this.dai.Location = new System.Drawing.Point(0, 0);
            this.dai.Name = "dai";
            this.dai.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.dai.Size = new System.Drawing.Size(1060, 54);
            this.dai.TabIndex = 1;
            //
            // nutBangKe
            //
            this.nutBangKe.BackColor = System.Drawing.Color.FromArgb(31, 58, 95);
            this.nutBangKe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nutBangKe.FlatAppearance.BorderSize = 0;
            this.nutBangKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nutBangKe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F);
            this.nutBangKe.ForeColor = System.Drawing.Color.White;
            this.nutBangKe.Location = new System.Drawing.Point(10, 8);
            this.nutBangKe.Name = "nutBangKe";
            this.nutBangKe.Size = new System.Drawing.Size(280, 36);
            this.nutBangKe.TabIndex = 0;
            this.nutBangKe.Text = "Bảng kê hóa đơn cả kỳ  (F2)";
            this.nutBangKe.UseVisualStyleBackColor = false;
            this.nutBangKe.Click += new System.EventHandler(this.NutBangKe_Click);
            //
            // nutHoaDon
            //
            this.nutHoaDon.BackColor = System.Drawing.Color.White;
            this.nutHoaDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nutHoaDon.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(213, 218, 224);
            this.nutHoaDon.FlatAppearance.BorderSize = 1;
            this.nutHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nutHoaDon.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.nutHoaDon.ForeColor = System.Drawing.Color.FromArgb(28, 34, 43);
            this.nutHoaDon.Location = new System.Drawing.Point(300, 8);
            this.nutHoaDon.Name = "nutHoaDon";
            this.nutHoaDon.Size = new System.Drawing.Size(330, 36);
            this.nutHoaDon.TabIndex = 1;
            this.nutHoaDon.Text = "Hóa đơn của khách đang chọn  (F3)";
            this.nutHoaDon.UseVisualStyleBackColor = false;
            this.nutHoaDon.Click += new System.EventHandler(this.NutHoaDon_Click);
            //
            // nhan
            //
            this.nhan.AutoSize = true;
            this.nhan.ForeColor = System.Drawing.Color.FromArgb(107, 116, 128);
            this.nhan.Location = new System.Drawing.Point(646, 17);
            this.nhan.Name = "nhan";
            this.nhan.Size = new System.Drawing.Size(0, 17);
            this.nhan.TabIndex = 2;
            //
            // CuaSoBaoCao
            //
            this.BackColor = System.Drawing.Color.FromArgb(250, 250, 247);
            this.ClientSize = new System.Drawing.Size(1060, 700);
            this.Controls.Add(this.trinhXem);
            this.Controls.Add(this.dai);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "CuaSoBaoCao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo - Quản lý thu phí cấp nước sạch";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CuaSoBaoCao_FormClosed);
            this.Load += new System.EventHandler(this.CuaSoBaoCao_Load);
            this.Shown += new System.EventHandler(this.CuaSoBaoCao_Shown);
            this.dai.ResumeLayout(false);
            this.dai.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private CrystalDecisions.Windows.Forms.CrystalReportViewer trinhXem;
        private System.Windows.Forms.Panel dai;
        private System.Windows.Forms.Button nutBangKe;
        private System.Windows.Forms.Button nutHoaDon;
        private System.Windows.Forms.Label nhan;
    }
}
