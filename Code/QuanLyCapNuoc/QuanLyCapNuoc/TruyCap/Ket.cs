using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyCapNuoc.TruyCap
{
    /// <summary>
    /// Chỗ duy nhất mở kết nối và gọi Stored Procedure. Mọi kho dữ liệu đều đi
    /// qua đây nên đổi cách kết nối chỉ phải sửa một chỗ.
    /// </summary>
    public static class Ket
    {
        public static string ChuoiKetNoi
        {
            get
            {
                ConnectionStringSettings c =
                    ConfigurationManager.ConnectionStrings["QuanLyCapNuoc"];
                if (c == null || string.IsNullOrWhiteSpace(c.ConnectionString))
                    throw new InvalidOperationException(
                        "Chưa khai báo chuỗi kết nối QuanLyCapNuoc trong tệp App.config.");
                return c.ConnectionString;
            }
        }

        private static SqlConnection Mo()
        {
            var ket = new SqlConnection(ChuoiKetNoi);
            ket.Open();
            return ket;
        }

        private static SqlCommand TaoLenh(SqlConnection ket, string thuTuc,
                                          SqlParameter[] thamSo)
        {
            var lenh = new SqlCommand(thuTuc, ket) { CommandType = CommandType.StoredProcedure };
            if (thamSo != null) lenh.Parameters.AddRange(thamSo);
            return lenh;
        }

        /// <summary>Gọi thủ tục và đổ kết quả thành danh sách đối tượng.</summary>
        public static List<T> LayDanhSach<T>(string thuTuc, params SqlParameter[] thamSo)
            where T : new()
        {
            using (SqlConnection ket = Mo())
            using (SqlCommand lenh = TaoLenh(ket, thuTuc, thamSo))
            using (SqlDataReader doc = lenh.ExecuteReader())
            {
                return BoAnhXa.DocDanhSach<T>(doc);
            }
        }

        /// <summary>Gọi thủ tục và lấy đúng một đối tượng, không có thì trả null.</summary>
        public static T LayMot<T>(string thuTuc, params SqlParameter[] thamSo)
            where T : class, new()
        {
            List<T> ds = LayDanhSach<T>(thuTuc, thamSo);
            return ds.Count == 0 ? null : ds[0];
        }

        /// <summary>Gọi thủ tục không cần kết quả trả về.</summary>
        public static void Chay(string thuTuc, params SqlParameter[] thamSo)
        {
            using (SqlConnection ket = Mo())
            using (SqlCommand lenh = TaoLenh(ket, thuTuc, thamSo))
            {
                lenh.ExecuteNonQuery();
            }
        }

        /// <summary>Gọi thủ tục có tham số OUTPUT tên @Ma, trả về giá trị đó.</summary>
        public static int ChayLayMa(string thuTuc, string tenThamSoRa,
                                    params SqlParameter[] thamSo)
        {
            var ra = new SqlParameter(tenThamSoRa, SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            using (SqlConnection ket = Mo())
            using (SqlCommand lenh = TaoLenh(ket, thuTuc, thamSo))
            {
                lenh.Parameters.Add(ra);
                lenh.ExecuteNonQuery();
                return ra.Value == DBNull.Value ? 0 : Convert.ToInt32(ra.Value);
            }
        }

        /// <summary>Bảng thống kê thì để nguyên DataTable vì mỗi bảng một hình dạng.</summary>
        public static DataTable LayBang(string thuTuc, params SqlParameter[] thamSo)
        {
            var bang = new DataTable();
            using (SqlConnection ket = Mo())
            using (SqlCommand lenh = TaoLenh(ket, thuTuc, thamSo))
            using (var doc = new SqlDataAdapter(lenh))
            {
                doc.Fill(bang);
            }
            return bang;
        }

        // ---------------------------------------------------------------
        // Mấy hàm dựng tham số cho gọn chỗ gọi
        // ---------------------------------------------------------------

        public static SqlParameter TS(string ten, object gt)
        {
            return new SqlParameter(ten, gt ?? DBNull.Value);
        }

        public static SqlParameter TSChuoi(string ten, string gt)
        {
            return new SqlParameter(ten, SqlDbType.NVarChar)
            {
                Value = string.IsNullOrWhiteSpace(gt) ? (object)DBNull.Value : gt.Trim()
            };
        }
    }
}
