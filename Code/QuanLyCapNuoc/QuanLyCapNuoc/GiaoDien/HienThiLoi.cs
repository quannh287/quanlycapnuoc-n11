using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyCapNuoc.DieuLe;

namespace QuanLyCapNuoc.GiaoDien
{
    internal static class HienThiLoi
    {
        public static void Hien(Form chu, Exception loi)
        {
            var le = loi as LoiDieuLe;
            if (le != null)
            {
                Canh(chu, le.Message);
                if (!string.IsNullOrEmpty(le.TenO))
                {
                    Control[] tim = chu.Controls.Find(le.TenO, true);
                    if (tim.Length > 0 && tim[0].CanFocus) tim[0].Focus();
                }
                return;
            }

            var sql = loi as SqlException;
            // 61000-61999 là lỗi do chính stored procedure ném, câu tiếng Việt đã viết sẵn.
            if (sql != null && sql.Number >= 61000 && sql.Number < 62000)
            {
                Canh(chu, sql.Message);
                return;
            }

            MessageBox.Show(chu, "Có lỗi kỹ thuật, hãy báo người quản trị."
                + Environment.NewLine + Environment.NewLine + loi.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static void Canh(Form chu, string noiDung)
        {
            MessageBox.Show(chu, noiDung, "Chưa thực hiện được",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
