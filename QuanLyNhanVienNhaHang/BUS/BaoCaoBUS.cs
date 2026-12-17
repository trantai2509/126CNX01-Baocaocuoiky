using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>
    /// Xuất báo cáo bằng XSLT (XslCompiledTransform): biến đổi trực tiếp các file XML dữ liệu
    /// thành HTML (xem/in) hoặc SpreadsheetML (mở bằng Excel). Các file .xslt nằm trong thư mục Reports.
    /// </summary>
    /// <remarks>
    /// Nguồn dữ liệu của từng mẫu:
    /// • PhieuLuong.xslt, BangLuong.xslt, BangLuongExcel.xslt ← bản sao phần tử BangLuong của tháng trong Luong.xml,
    ///   "làm giàu" thêm thuộc tính BangChu (thực lĩnh bằng chữ) trên mỗi ChiTietLuong và BangChuTong trên BangLuong.
    /// • DanhSachNhanVien.xslt, DanhSachNhanVienExcel.xslt ← NhanVien.xml (tên bộ phận: document() đọc BoPhan.xml).
    /// • BangChamCong.xslt ← XML trung gian dựng từ ChamCongBUS.LayBangChamCongThang (xem TaoNguonBangChamCong).
    /// • LichPhanCa.xslt ← PhanCa.xml (tên nhân viên, ca làm: document() đọc NhanVien.xml, CaLam.xml).
    /// Tham số chung truyền cho mọi mẫu: tenNhaHang, diaChi, soDienThoai (CauHinh.xml), ngayIn ("dd/MM/yyyy HH:mm"),
    /// homNay (yyyyMMdd), thuMucDuLieu (URI file:/// của thư mục Data, có "/" cuối).
    /// </remarks>
    public class BaoCaoBUS
    {
        private const string TenThuMucXuat = "QLNV_BaoCao";
        private const decimal MotTy = 1000000000m;

        private static readonly CultureInfo VanHoaChung = CultureInfo.InvariantCulture;
        private static readonly string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

        /// <summary>XSLT đã biên dịch, theo đường dẫn tuyệt đối (dùng chung mọi đối tượng, khóa khi truy cập).</summary>
        private static readonly Dictionary<string, MauDaBienDich> BoNhoMau =
            new Dictionary<string, MauDaBienDich>(StringComparer.OrdinalIgnoreCase);
        private static readonly object KhoaBoNhoMau = new object();

        private sealed class MauDaBienDich
        {
            public XslCompiledTransform BienDoi;
            public DateTime ThoiDiemSua;
        }

        /// <summary>Thư mục chứa file báo cáo đã xuất (%TEMP%\QLNV_BaoCao).</summary>
        public string ThuMucXuat
        {
            get
            {
                string thuMuc = Path.Combine(Path.GetTempPath(), TenThuMucXuat);
                try
                {
                    Directory.CreateDirectory(thuMuc);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    throw new BusinessException("Không tạo được thư mục xuất báo cáo " + thuMuc + ".\n" + ex.Message);
                }
                return thuMuc;
            }
        }

        /// <summary>Phiếu lương một nhân viên → đường dẫn file HTML.</summary>
        public string XuatPhieuLuong(int thang, int nam, string maNV)
        {
            KiemTraKy(thang, nam);
            if (string.IsNullOrWhiteSpace(maNV))
                throw new BusinessException("Hãy chọn nhân viên cần in phiếu lương.");

            BangLuong bangLuong = LayBangLuongBatBuoc(thang, nam);
            string ma = maNV.Trim();
            ChiTietLuong dong = (bangLuong.ChiTiet ?? new List<ChiTietLuong>())
                .FirstOrDefault(c => string.Equals(c.MaNV, ma, StringComparison.OrdinalIgnoreCase));
            if (dong == null)
                throw new BusinessException("Bảng lương tháng " + TenKy(thang, nam) + " không có nhân viên " + ma + ".");

            XsltArgumentList thamSo = TaoThamSoChung();
            ThemThamSoKy(thamSo, thang, nam);
            thamSo.AddParam("maNV", "", dong.MaNV);
            return XuatHtml("PhieuLuong.xslt", TaoNguonBangLuong(thang, nam), thamSo, "PhieuLuong");
        }

        /// <summary>Phiếu lương tất cả nhân viên trong tháng (mỗi phiếu một trang in) → HTML.</summary>
        public string XuatPhieuLuongTatCa(int thang, int nam)
        {
            KiemTraKy(thang, nam);
            BangLuong bangLuong = LayBangLuongBatBuoc(thang, nam);
            if (bangLuong.ChiTiet == null || bangLuong.ChiTiet.Count == 0)
                throw new BusinessException("Bảng lương tháng " + TenKy(thang, nam) + " chưa có nhân viên nào.");

            XsltArgumentList thamSo = TaoThamSoChung();
            ThemThamSoKy(thamSo, thang, nam);
            thamSo.AddParam("maNV", "", "");
            return XuatHtml("PhieuLuong.xslt", TaoNguonBangLuong(thang, nam), thamSo, "PhieuLuongTatCa");
        }

        /// <summary>Bảng lương tháng, nhóm theo bộ phận, có tổng cộng → HTML.</summary>
        public string XuatBangLuong(int thang, int nam)
        {
            KiemTraKy(thang, nam);
            LayBangLuongBatBuoc(thang, nam);

            XsltArgumentList thamSo = TaoThamSoChung();
            ThemThamSoKy(thamSo, thang, nam);
            return XuatHtml("BangLuong.xslt", TaoNguonBangLuong(thang, nam), thamSo, "BangLuong");
        }

        /// <summary>Danh sách nhân viên (lọc bộ phận nếu khác null), nhóm theo bộ phận → HTML.</summary>
        public string XuatDanhSachNhanVien(string maBP = null)
        {
            string ma = ChuanHoaMaBoPhan(maBP);
            XsltArgumentList thamSo = TaoThamSoChung();
            thamSo.AddParam("maBP", "", ma);
            return XuatHtml("DanhSachNhanVien.xslt", DocNguonTuTep(DuongDanDuLieu(TepXml.NhanVien)), thamSo, "DanhSachNhanVien");
        }

        /// <summary>Danh sách nhân viên theo tập đã lọc/tìm kiếm trên giao diện → HTML qua DanhSachNhanVien.xslt.</summary>
        public string XuatDanhSachNhanVien(IList<NhanVien> dsDaLoc, string maBP = null)
        {
            if (dsDaLoc == null) return XuatDanhSachNhanVien(maBP);
            string ma = ChuanHoaMaBoPhan(maBP);
            XsltArgumentList thamSo = TaoThamSoChung();
            thamSo.AddParam("maBP", "", ma);
            return XuatHtml("DanhSachNhanVien.xslt", TaoNguonNhanVien(dsDaLoc), thamSo, "DanhSachNhanVien");
        }

        /// <summary>Bảng chấm công tháng dạng ma trận nhân viên × ngày → HTML.</summary>
        public string XuatBangChamCongThang(int thang, int nam, string maBP = null)
        {
            KiemTraKy(thang, nam);
            string ma = ChuanHoaMaBoPhan(maBP);
            BangChamCongThang bang = new ChamCongBUS().LayBangChamCongThang(thang, nam, ma.Length == 0 ? null : ma);

            XsltArgumentList thamSo = TaoThamSoChung();
            ThemThamSoKy(thamSo, thang, nam);
            return XuatHtml("BangChamCong.xslt", TaoNguonBangChamCong(bang, thang, nam, ma), thamSo, "BangChamCong");
        }

        /// <summary>Lịch phân ca của tuần chứa ngày (tùy chọn lọc theo bộ phận) → HTML.</summary>
        public string XuatLichPhanCaTuan(DateTime ngayTrongTuan, string maBP = null)
        {
            DateTime dauTuan = QuyTac.DauTuan(ngayTrongTuan.Date).Date;
            DateTime cuoiTuan = dauTuan.AddDays(6);
            string ma = ChuanHoaMaBoPhan(maBP);
            string tenBP = ma.Length == 0 ? null : TimTenBoPhan(ma);

            XsltArgumentList thamSo = TaoThamSoChung();
            thamSo.AddParam("tuSo", "", dauTuan.ToString("yyyyMMdd", VanHoaChung));
            thamSo.AddParam("denSo", "", cuoiTuan.ToString("yyyyMMdd", VanHoaChung));
            thamSo.AddParam("maBP", "", ma);
            thamSo.AddParam("tieuDe", "", "LỊCH PHÂN CA TUẦN " + dauTuan.ToString("dd/MM/yyyy", VanHoaChung)
                + " – " + cuoiTuan.ToString("dd/MM/yyyy", VanHoaChung)
                + (string.IsNullOrEmpty(tenBP) ? "" : " · " + tenBP.ToUpperInvariant()));

            IXPathNavigable nguon = ma.Length == 0
                ? DocNguonTuTep(DuongDanDuLieu(TepXml.PhanCa))
                : TaoNguonPhanCaTheoBoPhan(ma);
            return XuatHtml("LichPhanCa.xslt", nguon, thamSo, "LichPhanCa");
        }

        /// <summary>Bảng lương tháng → file Excel 2003 XML (SpreadsheetML) tại duongDanFile.</summary>
        public void XuatExcelBangLuong(int thang, int nam, string duongDanFile)
        {
            string dich = ChuanBiFileDich(duongDanFile);
            KiemTraKy(thang, nam);
            LayBangLuongBatBuoc(thang, nam);

            XsltArgumentList thamSo = TaoThamSoChung();
            ThemThamSoKy(thamSo, thang, nam);
            byte[] noiDung = ChayBienDoi(LayMau(DuongDanMau("BangLuongExcel.xslt")), TaoNguonBangLuong(thang, nam), thamSo);
            GhiFile(dich, noiDung);
        }

        /// <summary>Danh sách nhân viên (tất cả hoặc tập đang lọc) → file Excel 2003 XML (SpreadsheetML) tại duongDanFile.</summary>
        public void XuatExcelDanhSachNhanVien(string duongDanFile, IList<NhanVien> dsDaLoc = null)
        {
            string dich = ChuanBiFileDich(duongDanFile);
            IXPathNavigable nguon = dsDaLoc == null
                ? DocNguonTuTep(DuongDanDuLieu(TepXml.NhanVien))
                : TaoNguonNhanVien(dsDaLoc);
            byte[] noiDung = ChayBienDoi(LayMau(DuongDanMau("DanhSachNhanVienExcel.xslt")),
                nguon, TaoThamSoChung());
            GhiFile(dich, noiDung);
        }

        /// <summary>Áp dụng một file XSLT bất kỳ lên một file XML bất kỳ (màn hình Công cụ XML) → đường dẫn kết quả.</summary>
        /// <remarks>
        /// Chỉ truyền các tham số chung (thuMucDuLieu, tenNhaHang, diaChi, soDienThoai, ngayIn, homNay); tham số khác của
        /// mẫu giữ giá trị mặc định. Kết quả .html, hoặc .xml khi xsl:output method="xml" (.txt khi method="text").
        /// </remarks>
        public string BienDoiXslt(string duongDanXml, string duongDanXslt)
        {
            if (string.IsNullOrWhiteSpace(duongDanXml))
                throw new BusinessException("Hãy chọn file XML cần biến đổi.");
            if (string.IsNullOrWhiteSpace(duongDanXslt))
                throw new BusinessException("Hãy chọn file XSLT.");

            string xml = DuongDanDayDu(duongDanXml);
            string xslt = DuongDanDayDu(duongDanXslt);
            if (!File.Exists(xml))
                throw new BusinessException("Không tìm thấy file XML: " + xml);
            if (!File.Exists(xslt))
                throw new BusinessException("Không tìm thấy file XSLT: " + xslt);

            XslCompiledTransform bienDoi = LayMau(xslt);
            byte[] noiDung = ChayBienDoi(bienDoi, DocNguonTuTep(xml), TaoThamSoChung());
            string duongDan = TaoTenFileXuat("BienDoi", XacDinhDuoiFile(bienDoi.OutputSettings, noiDung));
            GhiFile(duongDan, noiDung);
            return duongDan;
        }

        /// <summary>Đọc số tiền thành chữ: 7500000 → "Bảy triệu năm trăm nghìn đồng".</summary>
        /// <remarks>
        /// Làm tròn đến đồng (QuyTac.LamTronTien) rồi đọc theo nhóm ba chữ số: "mười"/"mươi", "mốt" (21), "lăm" (15, 25),
        /// "linh" (105), nhóm giữa đọc đủ "không trăm" (1.005.000 → một triệu không trăm linh năm nghìn), đơn vị
        /// nghìn/triệu/tỷ (lớn hơn: "nghìn tỷ", "tỷ tỷ"); số âm thêm "Âm", 0 → "Không đồng".
        /// </remarks>
        public static string DocSoThanhChu(decimal soTien)
        {
            decimal so = decimal.Truncate(QuyTac.LamTronTien(soTien));
            if (so == 0m)
                return "Không đồng";

            string chu = DocSoNguyen(Math.Abs(so));
            if (so < 0m)
                chu = "âm " + chu;
            return char.ToUpper(chu[0], VanHoaChung) + chu.Substring(1) + " đồng";
        }

        // ============================== ĐỌC SỐ ==============================

        /// <summary>Đọc số nguyên dương bất kỳ: phần từ tỷ trở lên đọc đệ quy rồi thêm "tỷ".</summary>
        private static string DocSoNguyen(decimal so)
        {
            if (so >= MotTy)
            {
                decimal phanTy = decimal.Floor(so / MotTy);
                long phanDuoi = (long)(so - phanTy * MotTy);
                string ketQua = DocSoNguyen(phanTy) + " tỷ";
                if (phanDuoi > 0)
                    ketQua += " " + DocDuoiMotTy(phanDuoi, true);
                return ketQua;
            }
            return DocDuoiMotTy((long)so, false);
        }

        /// <summary>Đọc số 1..999.999.999; docDayDu = có phần đứng trước nên nhóm đầu cũng đọc đủ "không trăm".</summary>
        private static string DocDuoiMotTy(long so, bool docDayDu)
        {
            int trieu = (int)(so / 1000000);
            int nghin = (int)(so / 1000 % 1000);
            int donVi = (int)(so % 1000);
            var cacPhan = new List<string>();
            bool daCoPhanTruoc = docDayDu;

            if (trieu > 0)
            {
                cacPhan.Add(DocBaChuSo(trieu, daCoPhanTruoc) + " triệu");
                daCoPhanTruoc = true;
            }
            if (nghin > 0)
            {
                cacPhan.Add(DocBaChuSo(nghin, daCoPhanTruoc) + " nghìn");
                daCoPhanTruoc = true;
            }
            if (donVi > 0)
                cacPhan.Add(DocBaChuSo(donVi, daCoPhanTruoc));
            return string.Join(" ", cacPhan);
        }

        /// <summary>Đọc một nhóm 1..999. docDayDu: đọc cả "không trăm" và "linh" (nhóm không đứng đầu).</summary>
        private static string DocBaChuSo(int so, bool docDayDu)
        {
            int tram = so / 100;
            int chuc = so / 10 % 10;
            int donVi = so % 10;
            bool coTram = tram > 0 || docDayDu;
            var sb = new StringBuilder();

            if (coTram)
                sb.Append(ChuSo[tram]).Append(" trăm");

            if (chuc == 0)
            {
                if (donVi > 0)
                {
                    if (coTram)
                        sb.Append(" linh");
                    sb.Append(' ').Append(ChuSo[donVi]);
                }
            }
            else if (chuc == 1)
            {
                sb.Append(" mười");
                if (donVi == 5)
                    sb.Append(" lăm");
                else if (donVi > 0)
                    sb.Append(' ').Append(ChuSo[donVi]);
            }
            else
            {
                sb.Append(' ').Append(ChuSo[chuc]).Append(" mươi");
                if (donVi == 1)
                    sb.Append(" mốt");
                else if (donVi == 5)
                    sb.Append(" lăm");
                else if (donVi > 0)
                    sb.Append(' ').Append(ChuSo[donVi]);
            }
            return sb.ToString().Trim();
        }

        /// <summary>
        /// Xuất danh sách nhân viên (đã lọc theo UI hoặc điều kiện bất kỳ) sang XML bằng LINQ to XML (4.2 &amp; 4.8).
        /// Bao gồm thông tin báo cáo: thời gian xuất, người xuất, điều kiện lọc, số lượng bản ghi và thống kê nhanh.
        /// </summary>
        public string XuatXmlDanhSachNhanVien(string duongDanDich, IList<NhanVien> danhSach, string moTaBoLoc = null)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.NhanVien);
            if (string.IsNullOrWhiteSpace(duongDanDich))
                throw new BusinessException("Chưa chọn đường dẫn lưu file XML.");

            IList<NhanVien> ds = danhSach ?? new List<NhanVien>();
            CauHinh cauHinh = new CauHinhDAL().Lay();
            Dictionary<string, string> tenBoPhan = new BoPhanDAL().LayTatCa()
                .ToDictionary(b => b.MaBP, b => b.TenBoPhan ?? b.MaBP, StringComparer.OrdinalIgnoreCase);

            var goc = new XElement("BaoCaoNhanSuXml",
                new XElement("ThongTinXuat",
                    new XElement("NhaHang", cauHinh != null && !string.IsNullOrWhiteSpace(cauHinh.TenNhaHang) ? cauHinh.TenNhaHang : "Nhà hàng Sen Vàng"),
                    new XElement("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", VanHoaChung)),
                    new XElement("NguoiXuat", PhienDangNhap.DaDangNhap && PhienDangNhap.TaiKhoan != null ? PhienDangNhap.TaiKhoan.TenDangNhap : "HeThong"),
                    new XElement("DieuKienLoc", string.IsNullOrWhiteSpace(moTaBoLoc) ? "Tất cả nhân viên" : moTaBoLoc.Trim()),
                    new XElement("SoBanGhi", ds.Count),
                    new XElement("ThongKeNhanh",
                        new XAttribute("DangLam", ds.Count(n => n.TrangThai == TrangThaiNhanVien.DangLam)),
                        new XAttribute("TamNghi", ds.Count(n => n.TrangThai == TrangThaiNhanVien.TamNghi)),
                        new XAttribute("DaNghiViec", ds.Count(n => n.TrangThai == TrangThaiNhanVien.DaNghiViec)),
                        new XAttribute("TongLuongCoBan", ds.Sum(n => n.LuongCoBan).ToString("0", VanHoaChung)))),
                new XElement("DanhSachNhanVien",
                    ds.Select(nv =>
                    {
                        string tenBP = nv.TenBoPhan;
                        if (string.IsNullOrWhiteSpace(tenBP) && !string.IsNullOrWhiteSpace(nv.MaBP))
                            tenBoPhan.TryGetValue(nv.MaBP, out tenBP);
                        return new XElement("NhanVien",
                            new XAttribute("MaNV", nv.MaNV ?? ""),
                            new XAttribute("MaBP", nv.MaBP ?? ""),
                            new XAttribute("LoaiHinh", nv.LoaiHinh.ToString()),
                            new XAttribute("TrangThai", nv.TrangThai.ToString()),
                            new XElement("HoTen", nv.HoTen ?? ""),
                            new XElement("GioiTinh", nv.GioiTinh.ToString()),
                            new XElement("NgaySinh", nv.NgaySinh.ToString("yyyy-MM-dd", VanHoaChung)),
                            new XElement("CCCD", nv.CCCD ?? ""),
                            new XElement("SoDienThoai", nv.SoDienThoai ?? ""),
                            new XElement("Email", nv.Email ?? ""),
                            new XElement("DiaChi", nv.DiaChi ?? ""),
                            new XElement("BoPhan", tenBP ?? ""),
                            new XElement("ChucVu", nv.ChucVu ?? ""),
                            new XElement("NgayVaoLam", nv.NgayVaoLam.ToString("yyyy-MM-dd", VanHoaChung)),
                            new XElement("LuongCoBan", nv.LuongCoBan.ToString("0", VanHoaChung)),
                            new XElement("LuongTheoGio", nv.LuongTheoGio.ToString("0", VanHoaChung)),
                            new XElement("PhuCap", nv.PhuCap.ToString("0", VanHoaChung)));
                    })));

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), goc);
            string thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDanDich));
            if (!string.IsNullOrEmpty(thuMuc) && !Directory.Exists(thuMuc)) Directory.CreateDirectory(thuMuc);
            var settings = new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true };
            using (var w = XmlWriter.Create(duongDanDich, settings))
            {
                doc.Save(w);
            }
            return Path.GetFullPath(duongDanDich);
        }

        // ============================== DỮ LIỆU NGUỒN ==============================

        /// <summary>
        /// Bản sao làm giàu của bảng lương một tháng:
        /// &lt;DanhSachBangLuong&gt;&lt;BangLuong Thang Nam TrangThai BangChuTong&gt;…&lt;ChiTietLuong MaNV BangChu&gt;…
        /// (các phần tử con giữ nguyên như Luong.xml).
        /// </summary>
        private static IXPathNavigable TaoNguonBangLuong(int thang, int nam)
        {
            XDocument goc = DocXDocument(DuongDanDuLieu(TepXml.Luong));
            XElement bang = goc.Root == null ? null : goc.Root.Elements("BangLuong").FirstOrDefault(e =>
                (int?)e.Attribute("Thang") == thang && (int?)e.Attribute("Nam") == nam);
            if (bang == null)
                throw new BusinessException(ThongBaoChuaCoBangLuong(thang, nam));

            var banSao = new XElement(bang);
            decimal tongThucLinh = 0m;
            foreach (XElement dong in banSao.Elements("ChiTietLuong"))
            {
                decimal thucLinh = (decimal?)dong.Element("ThucLinh") ?? 0m;
                tongThucLinh += thucLinh;
                dong.SetAttributeValue("BangChu", DocSoThanhChu(thucLinh));
            }
            banSao.SetAttributeValue("BangChuTong", DocSoThanhChu(tongThucLinh));
            return TaoNguon(new XDocument(new XElement("DanhSachBangLuong", banSao)));
        }

        /// <summary>
        /// XML trung gian cho BangChamCong.xslt:
        /// &lt;BangChamCong Thang Nam SoNgay MaBP TenBoPhan SoNhanVien HomNay&gt;
        ///   &lt;Ngay So Thu="CN|T2..T7" CuoiTuan="true|false" HomNay="true|false"/&gt; × SoNgay
        ///   &lt;NhanVien Ma HoTen BoPhan NgayCong DiMuon Nghi TangCa&gt;&lt;O So="1"&gt;X&lt;/O&gt;…&lt;/NhanVien&gt;
        /// &lt;/BangChamCong&gt; (số theo InvariantCulture).
        /// </summary>
        private static IXPathNavigable TaoNguonBangChamCong(BangChamCongThang bang, int thang, int nam, string maBP)
        {
            int soNgay = bang != null && bang.SoNgay > 0 ? bang.SoNgay : DateTime.DaysInMonth(nam, thang);
            List<DongBangChamCong> dsDong = (bang != null ? bang.Dong : null) ?? new List<DongBangChamCong>();
            DateTime homNay = DateTime.Today;

            var goc = new XElement("BangChamCong",
                new XAttribute("Thang", thang),
                new XAttribute("Nam", nam),
                new XAttribute("SoNgay", soNgay),
                new XAttribute("MaBP", maBP),
                new XAttribute("TenBoPhan", maBP.Length == 0 ? "" : (TimTenBoPhan(maBP) ?? maBP)),
                new XAttribute("SoNhanVien", dsDong.Count),
                new XAttribute("HomNay", homNay.ToString("yyyy-MM-dd", VanHoaChung)));

            for (int so = 1; so <= soNgay; so++)
            {
                DateTime ngay = new DateTime(nam, thang, so);
                bool cuoiTuan = ngay.DayOfWeek == DayOfWeek.Saturday || ngay.DayOfWeek == DayOfWeek.Sunday;
                goc.Add(new XElement("Ngay",
                    new XAttribute("So", so),
                    new XAttribute("Thu", ngay.DayOfWeek == DayOfWeek.Sunday ? "CN" : "T" + ((int)ngay.DayOfWeek + 1).ToString(VanHoaChung)),
                    new XAttribute("CuoiTuan", cuoiTuan ? "true" : "false"),
                    new XAttribute("HomNay", ngay == homNay ? "true" : "false")));
            }

            foreach (DongBangChamCong dong in dsDong)
            {
                var nhanVien = new XElement("NhanVien",
                    new XAttribute("Ma", dong.MaNV ?? ""),
                    new XAttribute("HoTen", dong.HoTen ?? ""),
                    new XAttribute("BoPhan", dong.TenBoPhan ?? ""),
                    new XAttribute("NgayCong", dong.NgayCong),
                    new XAttribute("DiMuon", dong.SoLanDiMuon),
                    new XAttribute("Nghi", dong.SoNgayNghi),
                    new XAttribute("TangCa", dong.SoGioTangCa));
                for (int so = 1; so <= soNgay; so++)
                {
                    string kyHieu = dong.KyHieu != null && so < dong.KyHieu.Length ? (dong.KyHieu[so] ?? "") : "";
                    nhanVien.Add(new XElement("O", new XAttribute("So", so), kyHieu));
                }
                goc.Add(nhanVien);
            }
            return TaoNguon(new XDocument(goc));
        }

        private static IXPathNavigable TaoNguon(XDocument tai)
        {
            using (XmlReader doc = tai.CreateReader())
                return new XPathDocument(doc);
        }

        private static IXPathNavigable TaoNguonNhanVien(IList<NhanVien> ds)
        {
            var root = new XElement("DanhSachNhanVien",
                ds.Where(nv => nv != null).Select(nv =>
                {
                    var el = new XElement("NhanVien",
                        new XAttribute("MaNV", nv.MaNV ?? ""),
                        new XAttribute("MaBP", nv.MaBP ?? ""),
                        new XElement("HoTen", nv.HoTen ?? ""),
                        new XElement("GioiTinh", nv.GioiTinh.ToString()),
                        new XElement("NgaySinh", XmlHelper.VietNgay(nv.NgaySinh)),
                        new XElement("CCCD", nv.CCCD ?? ""),
                        new XElement("SoDienThoai", nv.SoDienThoai ?? ""));
                    if (!string.IsNullOrWhiteSpace(nv.Email)) el.Add(new XElement("Email", nv.Email));
                    if (!string.IsNullOrWhiteSpace(nv.DiaChi)) el.Add(new XElement("DiaChi", nv.DiaChi));
                    el.Add(new XElement("ChucVu", nv.ChucVu ?? ""),
                        new XElement("LoaiHinh", nv.LoaiHinh.ToString()),
                        new XElement("NgayVaoLam", XmlHelper.VietNgay(nv.NgayVaoLam)),
                        new XElement("LuongCoBan", XmlHelper.VietSo(nv.LuongCoBan)),
                        new XElement("LuongTheoGio", XmlHelper.VietSo(nv.LuongTheoGio)),
                        new XElement("PhuCap", XmlHelper.VietSo(nv.PhuCap)),
                        new XElement("TrangThai", nv.TrangThai.ToString()));
                    if (!string.IsNullOrWhiteSpace(nv.GhiChu)) el.Add(new XElement("GhiChu", nv.GhiChu));
                    return el;
                }));
            return TaoNguon(new XDocument(root));
        }

        private static IXPathNavigable TaoNguonPhanCaTheoBoPhan(string maBP)
        {
            XDocument nvDoc = DocXDocument(DuongDanDuLieu(TepXml.NhanVien));
            var maNVs = new HashSet<string>(
                nvDoc.Root == null
                    ? Enumerable.Empty<string>()
                    : nvDoc.Root.Elements("NhanVien")
                        .Where(n => string.Equals((string)n.Attribute("MaBP"), maBP, StringComparison.OrdinalIgnoreCase))
                        .Select(n => (string)n.Attribute("MaNV")),
                StringComparer.OrdinalIgnoreCase);

            XDocument pcDoc = DocXDocument(DuongDanDuLieu(TepXml.PhanCa));
            var root = new XElement("DanhSachPhanCa",
                pcDoc.Root == null
                    ? Enumerable.Empty<XElement>()
                    : pcDoc.Root.Elements("PhanCa")
                        .Where(p => maNVs.Contains((string)p.Attribute("MaNV")))
                        .Select(p => new XElement(p)));
            return TaoNguon(new XDocument(root));
        }

        /// <summary>Đọc một file XML an toàn (chặn DTD/XXE và giới hạn kích thước 20MB).</summary>
        private static IXPathNavigable DocNguonTuTep(string duongDan)
        {
            var fi = new FileInfo(duongDan);
            if (fi.Exists && fi.Length > 20 * 1024 * 1024)
                throw new BusinessException("File XML vượt quá kích thước tối đa 20 MB.");

            var caiDat = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            };
            try
            {
                using (var luong = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                using (XmlReader doc = XmlReader.Create(luong, caiDat, new Uri(duongDan).AbsoluteUri))
                {
                    return new XPathDocument(doc, XmlSpace.Preserve);
                }
            }
            catch (XmlException ex)
            {
                throw new BusinessException(MoTaLoi("File " + Path.GetFileName(duongDan) + " không phải XML hợp lệ",
                    ex.Message, ex.LineNumber, ex.LinePosition));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new BusinessException("Không đọc được file " + duongDan + ".\n" + ex.Message);
            }
        }

        private static XDocument DocXDocument(string duongDan)
        {
            try
            {
                using (var luong = new FileStream(duongDan, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
                    return XDocument.Load(luong);
            }
            catch (XmlException ex)
            {
                throw new BusinessException(MoTaLoi("File " + Path.GetFileName(duongDan) + " không phải XML hợp lệ",
                    ex.Message, ex.LineNumber, ex.LinePosition));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new BusinessException("Không đọc được file " + duongDan + ".\n" + ex.Message);
            }
        }

        /// <summary>Tên bộ phận theo mã trong BoPhan.xml (null khi không có).</summary>
        private static string TimTenBoPhan(string maBP)
        {
            XElement boPhan = TimBoPhan(maBP);
            return boPhan == null ? null : ((string)boPhan.Element("TenBoPhan") ?? "");
        }

        private static XElement TimBoPhan(string maBP)
        {
            XDocument doc = DocXDocument(DuongDanDuLieu(TepXml.BoPhan));
            return doc.Root == null ? null : doc.Root.Elements("BoPhan").FirstOrDefault(e =>
                string.Equals((string)e.Attribute("MaBP"), maBP, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>"" khi không lọc; ngược lại trả về mã bộ phận đúng như trong BoPhan.xml (báo lỗi nếu không có).</summary>
        private static string ChuanHoaMaBoPhan(string maBP)
        {
            if (string.IsNullOrWhiteSpace(maBP))
                return "";
            string ma = maBP.Trim();
            XElement boPhan = TimBoPhan(ma);
            if (boPhan == null)
                throw new BusinessException("Không tìm thấy bộ phận có mã " + ma + ".");
            return (string)boPhan.Attribute("MaBP");
        }

        // ============================== BIẾN ĐỔI ==============================

        private string XuatHtml(string tenMau, IXPathNavigable nguon, XsltArgumentList thamSo, string loai)
        {
            byte[] noiDung = ChayBienDoi(LayMau(DuongDanMau(tenMau)), nguon, thamSo);
            string duongDan = TaoTenFileXuat(loai, ".html");
            GhiFile(duongDan, noiDung);
            return duongDan;
        }

        /// <summary>XSLT đã biên dịch (bộ nhớ đệm theo đường dẫn; biên dịch lại khi file .xslt được sửa).</summary>
        private static XslCompiledTransform LayMau(string duongDanXslt)
        {
            string khoa = Path.GetFullPath(duongDanXslt);
            DateTime thoiDiemSua = File.GetLastWriteTimeUtc(khoa);
            lock (KhoaBoNhoMau)
            {
                MauDaBienDich muc;
                if (BoNhoMau.TryGetValue(khoa, out muc) && muc.ThoiDiemSua == thoiDiemSua)
                    return muc.BienDoi;

                var bienDoi = new XslCompiledTransform();
                try
                {
                    bienDoi.Load(khoa, new XsltSettings(true, false), new XmlSafeResolver());
                }
                catch (XsltException ex)
                {
                    throw new BusinessException(MoTaLoi("File XSLT " + Path.GetFileName(khoa) + " có lỗi",
                        ChiTietLoi(ex), ex.LineNumber, ex.LinePosition));
                }
                catch (XmlException ex)
                {
                    throw new BusinessException(MoTaLoi("File XSLT " + Path.GetFileName(khoa) + " không phải XML hợp lệ",
                        ex.Message, ex.LineNumber, ex.LinePosition));
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    throw new BusinessException("Không đọc được file XSLT " + khoa + ".\n" + ex.Message);
                }

                BoNhoMau[khoa] = new MauDaBienDich { BienDoi = bienDoi, ThoiDiemSua = thoiDiemSua };
                return bienDoi;
            }
        }

        /// <summary>Chạy biến đổi vào bộ nhớ (theo xsl:output của mẫu) → nội dung file kết quả.</summary>
        private static byte[] ChayBienDoi(XslCompiledTransform bienDoi, IXPathNavigable nguon, XsltArgumentList thamSo)
        {
            try
            {
                using (var boNho = new MemoryStream())
                {
                    using (XmlWriter ghi = XmlWriter.Create(boNho, bienDoi.OutputSettings))
                    {
                        bienDoi.Transform(nguon, thamSo, ghi, new XmlSafeResolver());
                    }
                    return boNho.ToArray();
                }
            }
            catch (XsltException ex)
            {
                throw new BusinessException(MoTaLoi("Lỗi khi áp dụng XSLT", ChiTietLoi(ex), ex.LineNumber, ex.LinePosition));
            }
            catch (XmlException ex)
            {
                throw new BusinessException(MoTaLoi("Lỗi dữ liệu XML khi biến đổi", ex.Message, ex.LineNumber, ex.LinePosition));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new BusinessException("Không đọc được file dữ liệu khi biến đổi.\n" + ex.Message);
            }
        }

        private static XsltArgumentList TaoThamSoChung()
        {
            CauHinh cauHinh = new CauHinhDAL().Lay();
            var thamSo = new XsltArgumentList();
            thamSo.AddParam("tenNhaHang", "", (cauHinh != null ? cauHinh.TenNhaHang : null) ?? "");
            thamSo.AddParam("diaChi", "", (cauHinh != null ? cauHinh.DiaChi : null) ?? "");
            thamSo.AddParam("soDienThoai", "", (cauHinh != null ? cauHinh.SoDienThoai : null) ?? "");
            thamSo.AddParam("ngayIn", "", DateTime.Now.ToString("dd/MM/yyyy HH:mm", VanHoaChung));
            thamSo.AddParam("homNay", "", DateTime.Today.ToString("yyyyMMdd", VanHoaChung));
            thamSo.AddParam("thuMucDuLieu", "", UriThuMucDuLieu());
            return thamSo;
        }

        private static void ThemThamSoKy(XsltArgumentList thamSo, int thang, int nam)
        {
            thamSo.AddParam("thang", "", thang.ToString(VanHoaChung));
            thamSo.AddParam("nam", "", nam.ToString(VanHoaChung));
        }

        /// <summary>URI file:/// của thư mục Data, có "/" cuối (để concat với tên file trong document()).</summary>
        private static string UriThuMucDuLieu()
        {
            string thuMuc = Path.GetFullPath(XmlDataContext.Current.ThuMucDuLieu)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return new Uri(thuMuc + "\\").AbsoluteUri;
        }

        // ============================== FILE ==============================

        private static string DuongDanMau(string tenMau)
        {
            string thuMuc = XmlDataContext.Current.ThuMucBaoCao;
            string duongDan = Path.Combine(thuMuc, tenMau);
            if (!File.Exists(duongDan))
                throw new BusinessException("Không tìm thấy mẫu báo cáo " + tenMau + " trong thư mục " + thuMuc + ".");
            return duongDan;
        }

        private static string DuongDanDuLieu(string tenFile)
        {
            string duongDan = XmlDataContext.Current.DuongDan(tenFile);
            if (!File.Exists(duongDan))
                throw new BusinessException("Không tìm thấy file dữ liệu " + duongDan + ".");
            return duongDan;
        }

        private static string DuongDanDayDu(string duongDan)
        {
            try
            {
                return Path.GetFullPath(duongDan.Trim());
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
            {
                throw new BusinessException("Đường dẫn không hợp lệ: " + duongDan);
            }
        }

        /// <summary>Kiểm tra đường dẫn file đích (Excel) và tạo thư mục chứa nếu chưa có.</summary>
        private static string ChuanBiFileDich(string duongDanFile)
        {
            if (string.IsNullOrWhiteSpace(duongDanFile))
                throw new BusinessException("Hãy chọn nơi lưu file Excel.");
            string dich = DuongDanDayDu(duongDanFile);
            string thuMuc = Path.GetDirectoryName(dich);
            try
            {
                if (!string.IsNullOrEmpty(thuMuc))
                    Directory.CreateDirectory(thuMuc);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                throw new BusinessException("Không tạo được thư mục " + thuMuc + ".\n" + ex.Message);
            }
            return dich;
        }

        private string TaoTenFileXuat(string loai, string duoi)
        {
            string thuMuc = ThuMucXuat;
            string ten = loai + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff", VanHoaChung);
            string duongDan = Path.Combine(thuMuc, ten + duoi);
            for (int i = 2; File.Exists(duongDan); i++)
                duongDan = Path.Combine(thuMuc, ten + "_" + i.ToString(VanHoaChung) + duoi);
            return duongDan;
        }

        private static void GhiFile(string duongDan, byte[] noiDung)
        {
            try
            {
                File.WriteAllBytes(duongDan, noiDung);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                                       || ex is System.Security.SecurityException)
            {
                throw new BusinessException("Không ghi được file " + duongDan
                    + ". Có thể file đang được mở bằng chương trình khác hoặc không có quyền ghi.\n" + ex.Message);
            }
        }

        /// <summary>Đuôi file kết quả theo xsl:output; không khai báo method thì phần tử gốc &lt;html&gt; → .html.</summary>
        private static string XacDinhDuoiFile(XmlWriterSettings caiDat, byte[] noiDung)
        {
            switch (caiDat.OutputMethod)
            {
                case XmlOutputMethod.Html: return ".html";
                case XmlOutputMethod.Xml: return ".xml";
                case XmlOutputMethod.Text: return ".txt";
            }
            string dau = Encoding.UTF8.GetString(noiDung, 0, Math.Min(noiDung.Length, 4096));
            bool laHtml = Regex.IsMatch(dau,
                @"^﻿?\s*(<\?xml[^>]*>\s*)?(<!--.*?-->\s*)*(<!DOCTYPE[^>]*>\s*)?(<!--.*?-->\s*)*<html[\s>]",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return laHtml ? ".html" : ".xml";
        }

        // ============================== KIỂM TRA ==============================

        private static void KiemTraKy(int thang, int nam)
        {
            if (thang < 1 || thang > 12)
                throw new BusinessException("Tháng phải từ 1 đến 12.");
            if (nam < 1900 || nam > 9999)
                throw new BusinessException("Năm không hợp lệ.");
        }

        private static BangLuong LayBangLuongBatBuoc(int thang, int nam)
        {
            BangLuong bangLuong = new LuongDAL().LayBangLuong(thang, nam);
            if (bangLuong == null)
                throw new BusinessException(ThongBaoChuaCoBangLuong(thang, nam));
            return bangLuong;
        }

        private static string ThongBaoChuaCoBangLuong(int thang, int nam)
        {
            return "Tháng " + TenKy(thang, nam) + " chưa có bảng lương. Hãy tính lương trước.";
        }

        private static string TenKy(int thang, int nam)
        {
            return thang.ToString("00", VanHoaChung) + "/" + nam.ToString(VanHoaChung);
        }

        /// <summary>Thông báo lỗi kèm các lỗi bên trong (XslLoadException chỉ ghi "XSLT compile error.").</summary>
        private static string ChiTietLoi(Exception ex)
        {
            var cacDong = new List<string>();
            for (Exception e = ex; e != null; e = e.InnerException)
            {
                string thongBao = (e.Message ?? "").Trim();
                if (thongBao.Length > 0 && !cacDong.Contains(thongBao))
                    cacDong.Add(thongBao);
            }
            return string.Join("\n", cacDong);
        }

        private static string MoTaLoi(string tieuDe, string chiTiet, int dong, int cot)
        {
            var sb = new StringBuilder(tieuDe);
            if (dong > 0)
                sb.Append(" (dòng ").Append(dong.ToString(VanHoaChung)).Append(", cột ").Append(cot.ToString(VanHoaChung)).Append(')');
            sb.Append(":\n").Append(chiTiet);
            return sb.ToString();
        }
    }
}
