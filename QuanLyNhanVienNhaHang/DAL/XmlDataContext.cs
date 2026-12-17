using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>Thông tin sự kiện: một file dữ liệu XML vừa được ghi.</summary>
    public class DuLieuThayDoiEventArgs : EventArgs
    {
        public DuLieuThayDoiEventArgs(string tenFile)
        {
            TenFile = tenFile;
        }

        public string TenFile { get; private set; }
    }

    /// <summary>
    /// "Ngữ cảnh dữ liệu" XML của toàn ứng dụng (singleton):
    /// <list type="bullet">
    /// <item>Quản lý đường dẫn thư mục Data, Schemas, Reports, SaoLuu.</item>
    /// <item>Nạp file XML vào cây DOM (XmlDocument) và giữ bộ đệm; tự nạp lại khi file bị sửa từ bên ngoài.</item>
    /// <item>Kiểm tra cây DOM theo lược đồ XSD trước khi ghi; dữ liệu sai lược đồ sẽ không bao giờ được ghi.</item>
    /// <item>Ghi file an toàn: ghi ra file tạm rồi thay thế, giữ bản .bak của lần ghi trước.</item>
    /// </list>
    /// </summary>
    public sealed class XmlDataContext
    {
        private const string XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

        private static XmlDataContext _hienTai;

        private readonly object _khoa = new object();
        private readonly Dictionary<string, MucDem> _boDem = new Dictionary<string, MucDem>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, XmlSchemaSet> _schema = new Dictionary<string, XmlSchemaSet>(StringComparer.OrdinalIgnoreCase);

        private XmlDataContext(string thuMucGoc)
        {
            ThuMucGoc = Path.GetFullPath(thuMucGoc);
            ThuMucDuLieu = Path.Combine(ThuMucGoc, "Data");
            ThuMucSchema = Path.Combine(ThuMucGoc, "Schemas");
            ThuMucBaoCao = Path.Combine(ThuMucGoc, "Reports");
            ThuMucSaoLuu = Path.Combine(ThuMucGoc, "SaoLuu");
            Directory.CreateDirectory(ThuMucDuLieu);
        }

        /// <summary>Ngữ cảnh đang dùng. Phải gọi <see cref="KhoiTao"/> trước.</summary>
        public static XmlDataContext Current
        {
            get
            {
                if (_hienTai == null)
                    throw new InvalidOperationException("XmlDataContext chưa được khởi tạo. Hãy gọi XmlDataContext.KhoiTao(...) khi khởi động.");
                return _hienTai;
            }
        }

        public static bool DaKhoiTao
        {
            get { return _hienTai != null; }
        }

        /// <summary>
        /// Khởi tạo ngữ cảnh với thư mục gốc (thư mục chứa file .exe) và tạo các file
        /// danh sách còn thiếu với phần tử gốc rỗng (hợp lệ theo XSD).
        /// </summary>
        public static XmlDataContext KhoiTao(string thuMucGoc)
        {
            var ctx = new XmlDataContext(thuMucGoc);
            ctx.DamBaoCacFileTonTai();
            _hienTai = ctx;
            return ctx;
        }

        public string ThuMucGoc { get; private set; }
        public string ThuMucDuLieu { get; private set; }
        public string ThuMucSchema { get; private set; }
        public string ThuMucBaoCao { get; private set; }
        public string ThuMucSaoLuu { get; private set; }

        /// <summary>Khóa đồng bộ dùng chung cho mọi thao tác đọc/ghi XML.</summary>
        public object KhoaDongBo
        {
            get { return _khoa; }
        }

        /// <summary>Phát ra sau mỗi lần ghi thành công một file dữ liệu.</summary>
        public event EventHandler<DuLieuThayDoiEventArgs> DuLieuThayDoi;

        public string DuongDan(string tenFile)
        {
            return Path.Combine(ThuMucDuLieu, tenFile);
        }

        public string DuongDanSchema(string tenFile)
        {
            return Path.Combine(ThuMucSchema, TepXml.TenSchema(tenFile));
        }

        // ======================================================================
        //  NẠP TÀI LIỆU
        // ======================================================================

        /// <summary>
        /// Trả về cây DOM của file (dùng bộ đệm; nạp lại nếu file trên đĩa đã thay đổi).
        /// Lưu ý: tài liệu trả về là bản dùng chung — chỉ được sửa thông qua XmlRepository/<see cref="Luu"/>.
        /// File chưa tồn tại → trả về tài liệu rỗng (chưa ghi xuống đĩa).
        /// </summary>
        public XmlDocument TaiTaiLieu(string tenFile)
        {
            lock (_khoa)
            {
                string duongDan = DuongDan(tenFile);
                DateTime thoiGian = File.Exists(duongDan) ? File.GetLastWriteTimeUtc(duongDan) : DateTime.MinValue;

                MucDem muc;
                if (_boDem.TryGetValue(tenFile, out muc) && muc.ThoiGianGhi == thoiGian)
                    return muc.TaiLieu;

                XmlDocument doc = thoiGian == DateTime.MinValue ? TaoTaiLieuRong(tenFile) : DocFile(tenFile, duongDan);
                _boDem[tenFile] = new MucDem(doc, thoiGian);
                return doc;
            }
        }

        private static XmlDocument DocFile(string tenFile, string duongDan)
        {
            var doc = new XmlDocument();
            var caiDat = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                IgnoreComments = false,
                IgnoreWhitespace = true
            };
            try
            {
                using (XmlReader r = XmlReader.Create(duongDan, caiDat))
                {
                    doc.Load(r);
                }
            }
            catch (XmlException ex)
            {
                throw new XmlDataException("File " + tenFile + " bị lỗi cú pháp XML tại dòng " + ex.LineNumber
                                           + ", cột " + ex.LinePosition + ": " + ex.Message, ex);
            }
            catch (IOException ex)
            {
                throw new XmlDataException("Không đọc được file " + tenFile + ": " + ex.Message, ex);
            }

            string goc = TepXml.PhanTuGoc(tenFile);
            if (doc.DocumentElement == null || doc.DocumentElement.Name != goc)
                throw new XmlDataException("File " + tenFile + " phải có phần tử gốc <" + goc + ">.");
            return doc;
        }

        /// <summary>
        /// Tạo tài liệu chỉ có phần tử gốc, kèm khai báo xsi:noNamespaceSchemaLocation
        /// để các trình soạn thảo (Visual Studio...) tự nhận lược đồ.
        /// </summary>
        public XmlDocument TaoTaiLieuRong(string tenFile)
        {
            var doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            XmlElement goc = doc.CreateElement(TepXml.PhanTuGoc(tenFile));
            goc.SetAttribute("xmlns:xsi", XsiNamespace);
            XmlAttribute viTri = doc.CreateAttribute("xsi", "noNamespaceSchemaLocation", XsiNamespace);
            viTri.Value = "../Schemas/" + TepXml.TenSchema(tenFile);
            goc.Attributes.Append(viTri);
            doc.AppendChild(goc);
            return doc;
        }

        /// <summary>Tạo các file danh sách còn thiếu (phần tử gốc rỗng). CauHinh.xml do CauHinhDAL tạo.</summary>
        public void DamBaoCacFileTonTai()
        {
            lock (_khoa)
            {
                foreach (string tenFile in TepXml.TatCa)
                {
                    if (!TepXml.LaDanhSach(tenFile)) continue;
                    string duongDan = DuongDan(tenFile);
                    if (!File.Exists(duongDan)) GhiXuongDia(duongDan, TaoTaiLieuRong(tenFile));
                }
            }
        }

        // ======================================================================
        //  LƯU TÀI LIỆU
        // ======================================================================

        /// <summary>
        /// Kiểm tra <paramref name="doc"/> theo lược đồ XSD rồi ghi xuống file.
        /// Nếu không hợp lệ: hủy mọi thay đổi trong bộ đệm và ném <see cref="XmlValidationException"/>.
        /// </summary>
        public void Luu(string tenFile, XmlDocument doc)
        {
            lock (_khoa)
            {
                List<string> loi = KiemTraTaiLieu(tenFile, doc);
                if (loi.Count > 0)
                {
                    HuyThayDoi(tenFile);
                    throw new XmlValidationException(tenFile, loi);
                }

                string duongDan = DuongDan(tenFile);
                GhiXuongDia(duongDan, doc);
                _boDem[tenFile] = new MucDem(doc, File.GetLastWriteTimeUtc(duongDan));
            }
            BaoThayDoi(tenFile);
        }

        /// <summary>Bỏ tài liệu khỏi bộ đệm (lần đọc sau sẽ nạp lại từ đĩa) — dùng để hủy thay đổi dở dang.</summary>
        public void HuyThayDoi(string tenFile)
        {
            lock (_khoa)
            {
                _boDem.Remove(tenFile);
            }
        }

        public void XoaBoDem()
        {
            lock (_khoa)
            {
                _boDem.Clear();
            }
        }

        /// <summary>
        /// Ghi nguyên văn nội dung XML (từ màn hình Công cụ XML) sau khi kiểm tra cú pháp và XSD.
        /// Ném <see cref="XmlValidationException"/> nếu không hợp lệ.
        /// </summary>
        public void GhiNoiDung(string tenFile, string noiDungXml)
        {
            List<LoiXml> loi = KiemTraNoiDung(tenFile, noiDungXml);
            if (loi.Count > 0)
            {
                var ds = new List<string>();
                foreach (LoiXml l in loi) ds.Add(l.ToString());
                throw new XmlValidationException(tenFile, ds);
            }

            var doc = new XmlDocument();
            doc.LoadXml(noiDungXml);
            lock (_khoa)
            {
                string duongDan = DuongDan(tenFile);
                GhiXuongDia(duongDan, doc);
                _boDem.Remove(tenFile);
            }
            BaoThayDoi(tenFile);
        }

        /// <summary>Phát sự kiện DuLieuThayDoi (gọi sau khi một file bị thay thế từ bên ngoài, ví dụ phục hồi sao lưu).</summary>
        public void BaoThayDoi(string tenFile)
        {
            EventHandler<DuLieuThayDoiEventArgs> h = DuLieuThayDoi;
            if (h != null) h(this, new DuLieuThayDoiEventArgs(tenFile));
        }

        /// <summary>Ghi an toàn: file tạm → thay thế file cũ (giữ bản .bak).</summary>
        private static void GhiXuongDia(string duongDan, XmlDocument doc)
        {
            var caiDat = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                NewLineChars = "\r\n",
                NewLineHandling = NewLineHandling.Replace,
                Encoding = new UTF8Encoding(false)
            };

            string fileTam = duongDan + ".tmp";
            using (XmlWriter w = XmlWriter.Create(fileTam, caiDat))
            {
                doc.Save(w);
            }

            if (File.Exists(duongDan))
            {
                try
                {
                    File.Replace(fileTam, duongDan, duongDan + ".bak", true);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is PlatformNotSupportedException)
                {
                    File.Copy(fileTam, duongDan, true);
                    File.Delete(fileTam);
                }
            }
            else
            {
                File.Move(fileTam, duongDan);
            }
        }

        // ======================================================================
        //  KIỂM TRA HỢP LỆ THEO XSD
        // ======================================================================

        /// <summary>Bộ lược đồ đã biên dịch của file (nạp một lần, có xử lý xs:include).</summary>
        public XmlSchemaSet LaySchema(string tenFile)
        {
            lock (_khoa)
            {
                XmlSchemaSet tapLuocDo;
                if (_schema.TryGetValue(tenFile, out tapLuocDo)) return tapLuocDo;

                string duongDan = DuongDanSchema(tenFile);
                if (!File.Exists(duongDan))
                    throw new XmlDataException("Không tìm thấy lược đồ " + duongDan + ". Hãy kiểm tra thư mục Schemas.");

                tapLuocDo = new XmlSchemaSet { XmlResolver = new XmlUrlResolver() };
                try
                {
                    tapLuocDo.Add(null, duongDan);
                    tapLuocDo.Compile();
                }
                catch (XmlSchemaException ex)
                {
                    throw new XmlDataException("Lược đồ " + TepXml.TenSchema(tenFile) + " có lỗi tại dòng "
                                               + ex.LineNumber + ": " + ex.Message, ex);
                }

                _schema[tenFile] = tapLuocDo;
                return tapLuocDo;
            }
        }

        /// <summary>Kiểm tra cây DOM trong bộ nhớ theo XSD; trả về danh sách lỗi (rỗng = hợp lệ).</summary>
        public List<string> KiemTraTaiLieu(string tenFile, XmlDocument doc)
        {
            var loi = new List<string>();
            doc.Schemas = LaySchema(tenFile);
            doc.Validate((s, e) =>
            {
                if (e.Severity == XmlSeverityType.Error) loi.Add(e.Message);
            });
            return loi;
        }

        /// <summary>Kiểm tra file trên đĩa theo XSD, có số dòng/cột của từng lỗi.</summary>
        public List<LoiXml> KiemTraHopLe(string tenFile)
        {
            string duongDan = DuongDan(tenFile);
            if (!File.Exists(duongDan))
                return new List<LoiXml> { new LoiXml { MucDo = "Lỗi", NoiDung = "Không tìm thấy file " + duongDan } };

            using (var docFile = new StreamReader(duongDan, Encoding.UTF8, true))
            {
                return KiemTraNoiDungTuReader(tenFile, docFile, duongDan);
            }
        }

        /// <summary>Kiểm tra một chuỗi XML (chưa ghi) theo lược đồ của file.</summary>
        public List<LoiXml> KiemTraNoiDung(string tenFile, string noiDungXml)
        {
            using (var sr = new StringReader(noiDungXml ?? ""))
            {
                return KiemTraNoiDungTuReader(tenFile, sr, null);
            }
        }

        private List<LoiXml> KiemTraNoiDungTuReader(string tenFile, TextReader nguon, string baseUri)
        {
            var loi = new List<LoiXml>();
            var caiDat = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema,
                DtdProcessing = DtdProcessing.Prohibit
            };
            caiDat.Schemas = LaySchema(tenFile);
            caiDat.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            caiDat.ValidationEventHandler += (s, e) => loi.Add(new LoiXml
            {
                Dong = e.Exception != null ? e.Exception.LineNumber : 0,
                Cot = e.Exception != null ? e.Exception.LinePosition : 0,
                MucDo = e.Severity == XmlSeverityType.Error ? "Lỗi" : "Cảnh báo",
                NoiDung = e.Message
            });

            try
            {
                using (XmlReader r = baseUri == null ? XmlReader.Create(nguon, caiDat) : XmlReader.Create(nguon, caiDat, baseUri))
                {
                    bool daGapGoc = false;
                    while (r.Read())
                    {
                        if (!daGapGoc && r.NodeType == XmlNodeType.Element)
                        {
                            daGapGoc = true;
                            string goc = TepXml.PhanTuGoc(tenFile);
                            if (r.LocalName != goc)
                                loi.Add(new LoiXml { MucDo = "Lỗi", NoiDung = "Phần tử gốc phải là <" + goc + ">, không phải <" + r.LocalName + ">." });
                        }
                    }
                }
            }
            catch (XmlException ex)
            {
                loi.Add(new LoiXml { Dong = ex.LineNumber, Cot = ex.LinePosition, MucDo = "Lỗi cú pháp", NoiDung = ex.Message });
            }

            // Chỉ giữ cảnh báo khi không có lỗi thật để danh sách gọn gàng.
            if (loi.Exists(l => l.MucDo != "Cảnh báo")) loi.RemoveAll(l => l.MucDo == "Cảnh báo");
            return loi;
        }

        /// <summary>Kiểm tra toàn bộ file dữ liệu. Trả về file → danh sách lỗi (chỉ chứa file có lỗi).</summary>
        public Dictionary<string, List<LoiXml>> KiemTraToanBo()
        {
            var kq = new Dictionary<string, List<LoiXml>>();
            foreach (string tenFile in TepXml.TatCa)
            {
                List<LoiXml> loi;
                try
                {
                    loi = KiemTraHopLe(tenFile);
                }
                catch (XmlDataException ex)
                {
                    loi = new List<LoiXml> { new LoiXml { MucDo = "Lỗi", NoiDung = ex.Message } };
                }
                if (loi.Count > 0) kq[tenFile] = loi;
            }
            return kq;
        }

        /// <summary>Số bản ghi chính trong file (dùng hàm XPath count()).</summary>
        public int DemBanGhi(string tenFile)
        {
            string banGhi = TepXml.PhanTuBanGhi(tenFile);
            if (banGhi == null) return -1;
            lock (_khoa)
            {
                XmlDocument doc = TaiTaiLieu(tenFile);
                object kq = doc.CreateNavigator().Evaluate("count(/" + TepXml.PhanTuGoc(tenFile) + "/" + banGhi + ")");
                return Convert.ToInt32(kq);
            }
        }

        private sealed class MucDem
        {
            public MucDem(XmlDocument taiLieu, DateTime thoiGianGhi)
            {
                TaiLieu = taiLieu;
                ThoiGianGhi = thoiGianGhi;
            }

            public XmlDocument TaiLieu { get; private set; }
            public DateTime ThoiGianGhi { get; private set; }
        }
    }
}
