using System;
using System.IO;
using System.Net;
using System.Xml;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Bộ phân giải URI an toàn cho XML/XSLT/DTD: chỉ cho phép đọc tệp cục bộ (file://)
    /// nằm trong thư mục Data, Schemas hoặc Reports của ứng dụng; chặn mọi truy cập mạng (http/https),
    /// đường dẫn UNC và mọi tệp bên ngoài phạm vi ứng dụng nhằm phòng chống lỗ hổng XXE.
    /// </summary>
    public sealed class XmlSafeResolver : XmlUrlResolver
    {
        public override ICredentials Credentials
        {
            set { /* Không sử dụng thông tin xác thực mạng. */ }
        }

        public override Uri ResolveUri(Uri baseUri, string relativeUri)
        {
            Uri ketQua = base.ResolveUri(baseUri, relativeUri);
            KiemTraAnToan(ketQua);
            return ketQua;
        }

        public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
        {
            KiemTraAnToan(absoluteUri);
            return base.GetEntity(absoluteUri, role, ofObjectToReturn);
        }

        private static void KiemTraAnToan(Uri uri)
        {
            if (uri == null)
                throw new XmlException("URI tài nguyên XML không được rỗng.");

            if (!uri.IsAbsoluteUri)
                return;

            if (!string.Equals(uri.Scheme, Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase) || uri.IsUnc)
                throw new XmlException("Đã chặn truy cập tài nguyên bên ngoài không an toàn (XXE): " + uri.AbsoluteUri);

            string duongDan;
            try
            {
                duongDan = Path.GetFullPath(uri.LocalPath);
            }
            catch (Exception ex)
            {
                throw new XmlException("Đường dẫn tài nguyên XML không hợp lệ: " + ex.Message, ex);
            }

            if (!XmlDataContext.DaKhoiTao)
                throw new XmlException("XmlDataContext chưa được khởi tạo nên không thể phân giải tài nguyên cục bộ.");

            XmlDataContext ctx = XmlDataContext.Current;
            if (!ThuocThuMuc(duongDan, ctx.ThuMucDuLieu)
                && !ThuocThuMuc(duongDan, ctx.ThuMucBaoCao)
                && !ThuocThuMuc(duongDan, ctx.ThuMucSchema))
            {
                throw new XmlException("Đã chặn đọc tệp ngoài phạm vi dữ liệu/lược đồ của hệ thống (XXE): " + duongDan);
            }
        }

        private static bool ThuocThuMuc(string file, string thuMuc)
        {
            if (string.IsNullOrEmpty(thuMuc)) return false;
            string chuanThuMuc = Path.GetFullPath(thuMuc)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                + Path.DirectorySeparatorChar;
            return file.StartsWith(chuanThuMuc, StringComparison.OrdinalIgnoreCase);
        }
    }
}
