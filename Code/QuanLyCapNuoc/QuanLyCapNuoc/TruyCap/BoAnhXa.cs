using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using QuanLyCapNuoc.ThucThe;

namespace QuanLyCapNuoc.TruyCap
{
    /// <summary>
    /// Đổ một dòng kết quả truy vấn thành đối tượng, dựa vào dấu [Cot] đánh trên
    /// từng thuộc tính.
    ///
    /// Soi reflection tốn thời gian nên chỉ soi đúng một lần cho mỗi kiểu rồi
    /// nhớ lại sơ đồ; những lần sau chỉ việc tra sơ đồ đã nhớ. Nhờ vậy đổ một
    /// bảng vài nghìn dòng vẫn nhanh như viết tay.
    /// </summary>
    public static class BoAnhXa
    {
        /// <summary>Một ô: thuộc tính nào lấy từ cột tên gì.</summary>
        private class Moi
        {
            public PropertyInfo ThuocTinh;
            public string TenCot;
            public Type KieuThuc;      // kiểu thật, đã bóc Nullable
            public bool ChoRong;       // thuộc tính có nhận null hay không
        }

        private static readonly Dictionary<Type, List<Moi>> _soDo =
            new Dictionary<Type, List<Moi>>();
        private static readonly object _khoa = new object();

        private static List<Moi> LaySoDo(Type kieu)
        {
            lock (_khoa)
            {
                List<Moi> co;
                if (_soDo.TryGetValue(kieu, out co)) return co;

                var ds = new List<Moi>();
                foreach (PropertyInfo p in kieu.GetProperties(
                             BindingFlags.Public | BindingFlags.Instance))
                {
                    if (!p.CanWrite) continue;
                    var dau = (CotAttribute)Attribute.GetCustomAttribute(
                        p, typeof(CotAttribute));
                    if (dau == null) continue;

                    Type kt = Nullable.GetUnderlyingType(p.PropertyType)
                              ?? p.PropertyType;
                    ds.Add(new Moi
                    {
                        ThuocTinh = p,
                        TenCot = dau.Ten,
                        KieuThuc = kt,
                        ChoRong = !p.PropertyType.IsValueType
                                  || Nullable.GetUnderlyingType(p.PropertyType) != null
                    });
                }
                _soDo[kieu] = ds;
                return ds;
            }
        }

        /// <summary>Tập tên cột thật sự có trong kết quả, để bỏ qua cột thiếu.</summary>
        private static HashSet<string> TenCotCo(IDataRecord doc)
        {
            var co = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < doc.FieldCount; i++) co.Add(doc.GetName(i));
            return co;
        }

        public static T Doc<T>(IDataRecord doc, HashSet<string> cotCo) where T : new()
        {
            var mon = new T();
            foreach (Moi m in LaySoDo(typeof(T)))
            {
                if (!cotCo.Contains(m.TenCot)) continue;

                object gt = doc[m.TenCot];
                if (gt == null || gt == DBNull.Value)
                {
                    /* Cột rỗng thì để nguyên giá trị mặc định của thuộc tính. Gán
                       null vào một thuộc tính không nhận null sẽ ném lỗi, mà lỗi
                       ấy chẳng nói lên điều gì cho người dùng. */
                    if (m.ChoRong) m.ThuocTinh.SetValue(mon, null, null);
                    continue;
                }

                m.ThuocTinh.SetValue(mon, Convert.ChangeType(gt, m.KieuThuc), null);
            }
            return mon;
        }

        /// <summary>Đổ cả một tập kết quả thành danh sách đối tượng.</summary>
        public static List<T> DocDanhSach<T>(IDataReader doc) where T : new()
        {
            var ds = new List<T>();
            HashSet<string> cotCo = TenCotCo(doc);
            while (doc.Read()) ds.Add(Doc<T>(doc, cotCo));
            return ds;
        }
    }
}
