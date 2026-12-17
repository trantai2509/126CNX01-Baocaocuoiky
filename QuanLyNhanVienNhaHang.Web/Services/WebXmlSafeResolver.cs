using System;
using System.IO;
using System.Net;
using System.Xml;
using QuanLyNhanVienNhaHang.Web.Data;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    /// <summary>
    /// Bộ phân giải URI an toàn cho XML/XSLT/DTD của bản Web:
    /// chỉ cho phép tệp cục bộ bên trong thư mục App_Data\ (Xml, Schemas, Reports, Exports, SaoLuu),
    /// chặn hoàn toàn truy cập mạng HTTP/HTTPS, UNC và tệp ngoài phạm vi (phòng chống XXE).
    /// </summary>
    public sealed class WebXmlSafeResolver : XmlUrlResolver
    {
        private readonly WebStoragePaths _paths;

        public WebXmlSafeResolver(WebStoragePaths paths)
        {
            _paths = paths ?? throw new ArgumentNullException(nameof(paths));
        }

        public override ICredentials Credentials
        {
            set { }
        }

        public override Uri ResolveUri(Uri baseUri, string relativeUri)
        {
            Uri resolved = base.ResolveUri(baseUri, relativeUri);
            ValidateSafe(resolved);
            return resolved;
        }

        public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
        {
            ValidateSafe(absoluteUri);
            return base.GetEntity(absoluteUri, role, ofObjectToReturn);
        }

        private void ValidateSafe(Uri uri)
        {
            if (uri == null)
                throw new XmlException("URI tài nguyên XML không được rỗng.");
            if (!uri.IsAbsoluteUri)
                return;
            if (!string.Equals(uri.Scheme, Uri.UriSchemeFile, StringComparison.OrdinalIgnoreCase) || uri.IsUnc)
                throw new XmlException("Đã chặn truy cập tài nguyên bên ngoài không an toàn (XXE): " + uri.AbsoluteUri);

            string fullPath = Path.GetFullPath(uri.LocalPath);
            string allowedRoot = Path.GetFullPath(_paths.AppDataRoot)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase))
                throw new XmlException("Đã chặn đọc tệp ngoài thư mục App_Data của ứng dụng Web (XXE): " + fullPath);
        }
    }
}
