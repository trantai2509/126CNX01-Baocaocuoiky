using System;
using System.Collections.Generic;
using System.Xml;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Kho dữ liệu tổng quát trên một file XML dạng danh sách, dùng DOM (XmlDocument) + XPath.
    /// <para>Cấu trúc file: &lt;PhanTuGoc&gt;&lt;PhanTu Khoa=".."&gt;...&lt;/PhanTu&gt;...&lt;/PhanTuGoc&gt;</para>
    /// <para>Lớp con chỉ cần khai báo tên file/phần tử/khóa và cách ánh xạ giữa phần tử XML với đối tượng DTO.</para>
    /// <para>Mọi thao tác ghi đi qua <see cref="ThucHien"/>: sửa DOM → kiểm tra XSD → ghi file;
    /// nếu có lỗi thì cây DOM trong bộ đệm được hủy để không còn thay đổi dở dang.</para>
    /// </summary>
    public abstract class XmlRepository<T> where T : class
    {
        protected XmlDataContext Context
        {
            get { return XmlDataContext.Current; }
        }

        /// <summary>Tên file trong thư mục Data, ví dụ "NhanVien.xml".</summary>
        protected abstract string TenFile { get; }

        /// <summary>Tên phần tử bản ghi, ví dụ "NhanVien".</summary>
        protected abstract string TenPhanTu { get; }

        /// <summary>Tên thuộc tính khóa chính, ví dụ "MaNV".</summary>
        protected abstract string TenKhoa { get; }

        protected abstract string LayKhoa(T doiTuong);

        /// <summary>Phần tử XML → đối tượng.</summary>
        protected abstract T DocPhanTu(XmlElement e);

        /// <summary>
        /// Đối tượng → nội dung phần tử XML: các thuộc tính (trừ khóa) và phần tử con
        /// theo ĐÚNG thứ tự khai báo trong xs:sequence của lược đồ.
        /// </summary>
        protected abstract void GhiPhanTu(XmlElement e, T doiTuong);

        protected string PhanTuGoc
        {
            get { return TepXml.PhanTuGoc(TenFile); }
        }

        /// <summary>"/DanhSachNhanVien/NhanVien"</summary>
        protected string XPathTatCa
        {
            get { return "/" + PhanTuGoc + "/" + TenPhanTu; }
        }

        /// <summary>"/DanhSachNhanVien/NhanVien[@MaNV='NV001']"</summary>
        protected string XPathTheoKhoa(string khoa)
        {
            return XPathTatCa + "[@" + TenKhoa + "=" + XmlHelper.XPathLiteral(khoa) + "]";
        }

        // ============================== ĐỌC ==============================

        public List<T> LayTatCa()
        {
            return TruyVan(null);
        }

        /// <summary>
        /// Lấy các bản ghi thỏa vị từ XPath (viết kèm cặp ngoặc vuông), ví dụ:
        /// "[@MaBP='BP01']", "[TrangThai='DangLam']", "[starts-with(@Ngay,'2026-10')]".
        /// </summary>
        public List<T> TruyVan(string viTuXPath)
        {
            lock (Context.KhoaDongBo)
            {
                XmlDocument doc = Context.TaiTaiLieu(TenFile);
                var ds = new List<T>();
                XmlNodeList cacNut = doc.SelectNodes(XPathTatCa + (viTuXPath ?? ""));
                if (cacNut == null) return ds;
                foreach (XmlNode nut in cacNut)
                {
                    var e = nut as XmlElement;
                    if (e != null) ds.Add(DocPhanTu(e));
                }
                return ds;
            }
        }

        public T LayTheoMa(string khoa)
        {
            if (string.IsNullOrEmpty(khoa)) return null;
            lock (Context.KhoaDongBo)
            {
                XmlDocument doc = Context.TaiTaiLieu(TenFile);
                var e = doc.SelectSingleNode(XPathTheoKhoa(khoa)) as XmlElement;
                return e == null ? null : DocPhanTu(e);
            }
        }

        public bool TonTai(string khoa)
        {
            if (string.IsNullOrEmpty(khoa)) return false;
            lock (Context.KhoaDongBo)
            {
                return Context.TaiTaiLieu(TenFile).SelectSingleNode(XPathTheoKhoa(khoa)) != null;
            }
        }

        /// <summary>Đếm bản ghi bằng hàm XPath count(), có thể kèm vị từ.</summary>
        public int Dem(string viTuXPath = null)
        {
            lock (Context.KhoaDongBo)
            {
                XmlDocument doc = Context.TaiTaiLieu(TenFile);
                object kq = doc.CreateNavigator().Evaluate("count(" + XPathTatCa + (viTuXPath ?? "") + ")");
                return Convert.ToInt32(kq);
            }
        }

        /// <summary>Tất cả giá trị khóa hiện có (dùng để sinh mã mới).</summary>
        public List<string> LayTatCaKhoa()
        {
            lock (Context.KhoaDongBo)
            {
                var ds = new List<string>();
                XmlNodeList cacNut = Context.TaiTaiLieu(TenFile).SelectNodes(XPathTatCa + "/@" + TenKhoa);
                if (cacNut != null)
                    foreach (XmlNode n in cacNut) ds.Add(n.Value);
                return ds;
            }
        }

        // ============================== GHI ==============================

        /// <summary>Thêm mới (ném lỗi nếu trùng khóa).</summary>
        public void Them(T doiTuong)
        {
            ThucHien(doc =>
            {
                string khoa = LayKhoa(doiTuong);
                if (doc.SelectSingleNode(XPathTheoKhoa(khoa)) != null)
                    throw new XmlDataException("Mã " + khoa + " đã tồn tại trong " + TenFile + ".");
                doc.DocumentElement.AppendChild(TaoPhanTu(doc, doiTuong));
            });
        }

        /// <summary>Thêm nhiều bản ghi trong một lần ghi file.</summary>
        public void ThemNhieu(IEnumerable<T> danhSach)
        {
            ThucHien(doc =>
            {
                foreach (T dt in danhSach)
                {
                    string khoa = LayKhoa(dt);
                    if (doc.SelectSingleNode(XPathTheoKhoa(khoa)) != null)
                        throw new XmlDataException("Mã " + khoa + " đã tồn tại trong " + TenFile + ".");
                    doc.DocumentElement.AppendChild(TaoPhanTu(doc, dt));
                }
            });
        }

        /// <summary>Cập nhật: thay phần tử cũ bằng phần tử mới tại đúng vị trí (ReplaceChild).</summary>
        public void CapNhat(T doiTuong)
        {
            ThucHien(doc =>
            {
                string khoa = LayKhoa(doiTuong);
                XmlNode cu = doc.SelectSingleNode(XPathTheoKhoa(khoa));
                if (cu == null) throw new XmlDataException("Không tìm thấy mã " + khoa + " trong " + TenFile + ".");
                cu.ParentNode.ReplaceChild(TaoPhanTu(doc, doiTuong), cu);
            });
        }

        /// <summary>Cập nhật nhiều bản ghi trong một lần ghi file.</summary>
        public void CapNhatNhieu(IEnumerable<T> danhSach)
        {
            ThucHien(doc =>
            {
                foreach (T dt in danhSach)
                {
                    string khoa = LayKhoa(dt);
                    XmlNode cu = doc.SelectSingleNode(XPathTheoKhoa(khoa));
                    if (cu == null) throw new XmlDataException("Không tìm thấy mã " + khoa + " trong " + TenFile + ".");
                    cu.ParentNode.ReplaceChild(TaoPhanTu(doc, dt), cu);
                }
            });
        }

        /// <summary>Xóa theo khóa. Trả về false nếu không tìm thấy (khi đó không ghi file).</summary>
        public bool Xoa(string khoa)
        {
            lock (Context.KhoaDongBo)
            {
                if (!TonTai(khoa)) return false;
                ThucHien(doc =>
                {
                    XmlNode n = doc.SelectSingleNode(XPathTheoKhoa(khoa));
                    if (n != null) n.ParentNode.RemoveChild(n);
                });
                return true;
            }
        }

        /// <summary>Xóa nhiều bản ghi theo danh sách khóa, một lần ghi file. Trả về số bản ghi đã xóa.</summary>
        public int XoaNhieu(IEnumerable<string> danhSachKhoa)
        {
            int dem = 0;
            lock (Context.KhoaDongBo)
            {
                var canXoa = new List<string>(danhSachKhoa);
                if (canXoa.Count == 0) return 0;
                ThucHien(doc =>
                {
                    foreach (string khoa in canXoa)
                    {
                        XmlNode n = doc.SelectSingleNode(XPathTheoKhoa(khoa));
                        if (n == null) continue;
                        n.ParentNode.RemoveChild(n);
                        dem++;
                    }
                });
            }
            return dem;
        }

        /// <summary>Xóa mọi bản ghi thỏa vị từ XPath, ví dụ "[@MaNV='NV005']". Trả về số bản ghi đã xóa.</summary>
        public int XoaTheoDieuKien(string viTuXPath)
        {
            int dem = 0;
            lock (Context.KhoaDongBo)
            {
                if (Dem(viTuXPath) == 0) return 0;
                ThucHien(doc =>
                {
                    XmlNodeList cacNut = doc.SelectNodes(XPathTatCa + viTuXPath);
                    var ds = new List<XmlNode>();
                    foreach (XmlNode n in cacNut) ds.Add(n);
                    foreach (XmlNode n in ds)
                    {
                        n.ParentNode.RemoveChild(n);
                        dem++;
                    }
                });
            }
            return dem;
        }

        /// <summary>Thay toàn bộ bản ghi trong file bằng danh sách mới (dùng khi tạo dữ liệu mẫu / phục hồi).</summary>
        public void ThayTheToanBo(IEnumerable<T> danhSach)
        {
            ThucHien(doc =>
            {
                XmlElement goc = doc.DocumentElement;
                var cu = new List<XmlNode>();
                foreach (XmlNode n in goc.ChildNodes) cu.Add(n);
                foreach (XmlNode n in cu) goc.RemoveChild(n);
                foreach (T dt in danhSach) goc.AppendChild(TaoPhanTu(doc, dt));
            });
        }

        // ============================== NỘI BỘ ==============================

        /// <summary>
        /// Khuôn mẫu ghi dữ liệu: khóa → sửa cây DOM → <see cref="XmlDataContext.Luu"/> (kiểm tra XSD rồi ghi).
        /// Lỗi ở bất kỳ bước nào sẽ hủy thay đổi trong bộ đệm.
        /// </summary>
        protected void ThucHien(Action<XmlDocument> thaoTac)
        {
            lock (Context.KhoaDongBo)
            {
                XmlDocument doc = Context.TaiTaiLieu(TenFile);
                try
                {
                    thaoTac(doc);
                    Context.Luu(TenFile, doc);
                }
                catch
                {
                    Context.HuyThayDoi(TenFile);
                    throw;
                }
            }
        }

        protected XmlElement TaoPhanTu(XmlDocument doc, T doiTuong)
        {
            XmlElement e = doc.CreateElement(TenPhanTu);
            e.SetAttribute(TenKhoa, LayKhoa(doiTuong));
            GhiPhanTu(e, doiTuong);
            return e;
        }
    }
}
