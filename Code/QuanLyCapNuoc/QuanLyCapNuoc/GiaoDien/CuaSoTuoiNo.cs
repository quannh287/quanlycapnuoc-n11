using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;

namespace QuanLyCapNuoc.GiaoDien
{
    public partial class CuaSoTuoiNo : Form
    {
        private readonly DieuLeHoaDon _quyTac = new DieuLeHoaDon();

        public CuaSoTuoiNo()
        {
            InitializeComponent();
            KieuLuoi();
        }

        private void CuaSoTuoiNo_Load(object sender, EventArgs e)
        {
            try
            {
                luoi.DataSource = _quyTac.TuoiNo();
                DatCot("MaDanhBo", "Mã danh bộ", false);
                DatCot("TenKhachHang", "Khách hàng", false);
                DatCot("TenTuyen", "Tuyến đọc", false);
                DatCot("No0_30", "0–30 ngày", true);
                DatCot("No31_60", "31–60 ngày", true);
                DatCot("NoTren60", "Trên 60 ngày", true);
                DatCot("TongNo", "Tổng nợ", true);
            }
            catch (Exception loi)
            {
                HienThiLoi.Hien(this, loi);
            }
        }

        // Designer xóa các dòng gán kiểu lồng này mỗi lần sinh lại nên đặt ở đây
        private void KieuLuoi()
        {
            luoi.EnableHeadersVisualStyles = false;
            luoi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0x1F, 0x3A, 0x5F);
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            luoi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75f);
            luoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            luoi.ColumnHeadersHeight = 36;
            luoi.RowTemplate.Height = 30;
            luoi.BackgroundColor = Color.White;
            luoi.BorderStyle = BorderStyle.None;
            luoi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            luoi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(0xF4, 0xF8, 0xF8);
        }

        private void DatCot(string ten, string tieuDe, bool laTien)
        {
            luoi.Columns[ten].HeaderText = tieuDe;
            if (!laTien) return;
            luoi.Columns[ten].DefaultCellStyle.Format = "N0";
            luoi.Columns[ten].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
