using System;
using System.Globalization;
using System.Xml;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Hàm tiện ích đọc/ghi giá trị trong cây DOM.
    /// Mọi giá trị trong file XML đều dùng định dạng bất biến (InvariantCulture):
    /// ngày yyyy-MM-dd, giờ HH:mm, số thập phân dùng dấu chấm — độc lập với cài đặt vùng của Windows.
    /// </summary>
    public static class XmlHelper
    {
        public static readonly CultureInfo BatBien = CultureInfo.InvariantCulture;
        public const string DinhDangNgay = "yyyy-MM-dd";
        public const string DinhDangNgayGio = "yyyy-MM-dd'T'HH:mm:ss";
        public const string DinhDangGio = @"hh\:mm";

        /// <summary>
        /// Tạo chuỗi hằng XPath an toàn cho giá trị bất kỳ (chống lỗi/chèn mã khi giá trị chứa dấu nháy).
        /// Ví dụ: O'Brien → concat('O', "'", 'Brien').
        /// </summary>
        public static string XPathLiteral(string giaTri)
        {
            if (giaTri == null) giaTri = "";
            if (giaTri.IndexOf('\'') < 0) return "'" + giaTri + "'";
            if (giaTri.IndexOf('"') < 0) return "\"" + giaTri + "\"";
            string[] phan = giaTri.Split('\'');
            return "concat('" + string.Join("', \"'\", '", phan) + "')";
        }

        /// <summary>Biểu thức XPath đổi thuộc tính ngày yyyy-MM-dd thành số yyyyMMdd để so sánh lớn/nhỏ.</summary>
        public static string XPathSoNgay(string tenThuocTinh)
        {
            return "number(translate(@" + tenThuocTinh + ",'-',''))";
        }

        /// <summary>Ngày dạng số yyyyMMdd (dùng kèm XPathSoNgay).</summary>
        public static string SoNgay(DateTime ngay)
        {
            return ngay.ToString("yyyyMMdd", BatBien);
        }

        // =============================== ĐỌC ===============================

        /// <summary>Nội dung phần tử con đầu tiên tên <paramref name="ten"/>; null nếu không có.</summary>
        public static string Chuoi(XmlElement e, string ten)
        {
            XmlElement con = e[ten];
            return con == null ? null : con.InnerText;
        }

        public static string ChuoiBatBuoc(XmlElement e, string ten)
        {
            string v = Chuoi(e, ten);
            if (v == null) throw new XmlDataException("Thiếu phần tử <" + ten + "> trong " + MoTa(e));
            return v;
        }

        public static string ThuocTinh(XmlElement e, string ten)
        {
            return e.HasAttribute(ten) ? e.GetAttribute(ten) : null;
        }

        public static int SoNguyen(string giaTri, int macDinh = 0)
        {
            if (string.IsNullOrWhiteSpace(giaTri)) return macDinh;
            return int.Parse(giaTri.Trim(), NumberStyles.Integer, BatBien);
        }

        public static int SoNguyen(XmlElement e, string ten, int macDinh = 0)
        {
            try { return SoNguyen(Chuoi(e, ten), macDinh); }
            catch (FormatException ex) { throw LoiGiaTri(e, ten, ex); }
        }

        public static decimal SoThuc(string giaTri, decimal macDinh = 0m)
        {
            if (string.IsNullOrWhiteSpace(giaTri)) return macDinh;
            return decimal.Parse(giaTri.Trim(), NumberStyles.Number, BatBien);
        }

        public static decimal SoThuc(XmlElement e, string ten, decimal macDinh = 0m)
        {
            try { return SoThuc(Chuoi(e, ten), macDinh); }
            catch (FormatException ex) { throw LoiGiaTri(e, ten, ex); }
        }

        public static DateTime Ngay(string giaTri)
        {
            return DateTime.ParseExact(giaTri.Trim(), DinhDangNgay, BatBien, DateTimeStyles.None);
        }

        public static DateTime Ngay(XmlElement e, string ten)
        {
            try { return Ngay(ChuoiBatBuoc(e, ten)); }
            catch (FormatException ex) { throw LoiGiaTri(e, ten, ex); }
        }

        /// <summary>Đọc thuộc tính ngày (ví dụ Ngay="2026-10-01").</summary>
        public static DateTime NgayThuocTinh(XmlElement e, string tenThuocTinh)
        {
            try { return Ngay(e.GetAttribute(tenThuocTinh)); }
            catch (FormatException ex) { throw LoiGiaTri(e, "@" + tenThuocTinh, ex); }
        }

        public static DateTime? NgayGio(XmlElement e, string ten)
        {
            string v = Chuoi(e, ten);
            if (string.IsNullOrWhiteSpace(v)) return null;
            try { return DateTime.ParseExact(v.Trim(), DinhDangNgayGio, BatBien, DateTimeStyles.None); }
            catch (FormatException ex) { throw LoiGiaTri(e, ten, ex); }
        }

        public static TimeSpan Gio(string giaTri)
        {
            return TimeSpan.ParseExact(giaTri.Trim(), DinhDangGio, BatBien);
        }

        public static TimeSpan Gio(XmlElement e, string ten)
        {
            try { return Gio(ChuoiBatBuoc(e, ten)); }
            catch (FormatException ex) { throw LoiGiaTri(e, ten, ex); }
        }

        public static TimeSpan? GioTuyChon(XmlElement e, string ten)
        {
            string v = Chuoi(e, ten);
            if (string.IsNullOrWhiteSpace(v)) return null;
            try { return Gio(v); }
            catch (FormatException ex) { throw LoiGiaTri(e, ten, ex); }
        }

        public static bool Logic(XmlElement e, string ten, bool macDinh = false)
        {
            string v = Chuoi(e, ten);
            if (string.IsNullOrWhiteSpace(v)) return macDinh;
            return XmlConvert.ToBoolean(v.Trim());
        }

        /// <summary>Chuyển mã trong XML (ví dụ "DangLam") thành giá trị enum.</summary>
        public static T Enum<T>(string giaTri) where T : struct
        {
            T kq;
            if (giaTri != null && System.Enum.TryParse(giaTri.Trim(), false, out kq)
                && System.Enum.IsDefined(typeof(T), kq))
                return kq;
            throw new XmlDataException("Giá trị '" + giaTri + "' không hợp lệ cho " + typeof(T).Name);
        }

        public static T Enum<T>(XmlElement e, string ten) where T : struct
        {
            return Enum<T>(ChuoiBatBuoc(e, ten));
        }

        // =============================== GHI ===============================

        /// <summary>Thêm phần tử con có nội dung (luôn tạo, kể cả khi chuỗi rỗng).</summary>
        public static XmlElement ThemCon(XmlElement cha, string ten, string giaTri)
        {
            XmlElement con = cha.OwnerDocument.CreateElement(ten);
            con.InnerText = giaTri ?? "";
            cha.AppendChild(con);
            return con;
        }

        /// <summary>Chỉ thêm phần tử con khi có giá trị (dùng cho phần tử minOccurs="0").</summary>
        public static void ThemConNeuCo(XmlElement cha, string ten, string giaTri)
        {
            if (!string.IsNullOrWhiteSpace(giaTri)) ThemCon(cha, ten, giaTri.Trim());
        }

        public static string VietNgay(DateTime d)
        {
            return d.ToString(DinhDangNgay, BatBien);
        }

        public static string VietNgayGio(DateTime d)
        {
            return d.ToString(DinhDangNgayGio, BatBien);
        }

        public static string VietGio(TimeSpan t)
        {
            return t.ToString(DinhDangGio, BatBien);
        }

        /// <summary>7.5 → "7.5"; 7500000 → "7500000" (tối đa 2 chữ số thập phân, không có số 0 thừa).</summary>
        public static string VietSo(decimal d)
        {
            return d.ToString("0.##", BatBien);
        }

        public static string VietSo(int i)
        {
            return i.ToString(BatBien);
        }

        public static string VietLogic(bool b)
        {
            return b ? "true" : "false";
        }

        // =============================== NỘI BỘ ===============================

        private static string MoTa(XmlElement e)
        {
            string moTa = "<" + e.Name;
            foreach (XmlAttribute a in e.Attributes)
            {
                if (a.Prefix == "xmlns" || a.Name == "xmlns" || a.Prefix == "xsi") continue;
                moTa += " " + a.Name + "=\"" + a.Value + "\"";
            }
            return moTa + ">";
        }

        private static XmlDataException LoiGiaTri(XmlElement e, string ten, Exception inner)
        {
            return new XmlDataException("Giá trị của " + ten + " trong " + MoTa(e) + " sai định dạng.", inner);
        }
    }
}
