using System;
using System.Windows.Forms;
using QuanLyCapNuoc.GiaoDien;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var dangNhap = new CuaSoDangNhap())
            {
                if (dangNhap.ShowDialog() != DialogResult.OK) return;
            }

            Application.Run(new CuaSoChinh());
            PhienLamViec.Thoat();
        }
    }
}
