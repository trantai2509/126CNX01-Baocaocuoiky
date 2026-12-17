using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.XPath;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Công cụ XML: xem nội dung file, kiểm tra XSD/DTD, chạy XPath, sửa trực tiếp có kiểm tra.</summary>
    public class CongCuXmlBUS
    {
        private const int SoNutToiDa = 1000;
        private static readonly Regex KhaiBaoXml = new Regex(@"^\s*<\?xml[^>]*\?>");
        private static readonly Regex KhoangTrang = new Regex(@"\s+");

        private static XmlDataContext Context
        {
            get { return XmlDataContext.Current; }
        }

        /// <summary>Các file dữ liệu (kèm số bản ghi, kết quả kiểm tra XSD), lược đồ XSD, DTD và XSLT.</summary>
        public List<ThongTinFileXml> LayDanhSachFile()
        {
            var ds = new List<ThongTinFileXml>();
            foreach (string ten in TepXml.TatCa)
            {
                string duongDan = Context.DuongDan(ten);
                var tt = new ThongTinFileXml { Ten = ten, DuongDan = duongDan, Loai = "Dữ liệu XML", MoTa = TepXml.MoTa(ten), SoBanGhi = -1 };
                if (File.Exists(duongDan))
                {
                    var fi = new FileInfo(duongDan);
                    tt.KichThuoc = fi.Length;
                    tt.NgaySua = fi.LastWriteTime;
                    try
                    {
                        tt.SoBanGhi = Context.DemBanGhi(ten);
                        tt.HopLe = Context.KiemTraHopLe(ten).Count == 0;
                    }
                    catch (XmlDataException)
                    {
                        tt.HopLe = false;
                    }
                }
                else tt.HopLe = false;
                ds.Add(tt);
            }
            ThemThuMuc(ds, Context.ThuMucSchema, "*.xsd", "Lược đồ XSD");
            ThemThuMuc(ds, Path.Combine(Context.ThuMucSchema, "DTD"), "*.dtd", "DTD");
            ThemThuMuc(ds, Context.ThuMucBaoCao, "*.xsl*", "XSLT");
            return ds;
        }

        public string DocNoiDung(string duongDan)
        {
            if (string.IsNullOrWhiteSpace(duongDan) || !File.Exists(duongDan)) throw new BusinessException("Không tìm thấy file " + duongDan + ".");
            return File.ReadAllText(duongDan, Encoding.UTF8);
        }

        /// <summary>Kiểm tra file dữ liệu (tên file trong thư mục Data) theo XSD.</summary>
        public List<LoiXml> KiemTraXsd(string tenFileDuLieu)
        {
            return Context.KiemTraHopLe(ChuanTenFile(tenFileDuLieu));
        }

        /// <summary>Kiểm tra nội dung (chưa lưu) theo XSD của file dữ liệu.</summary>
        public List<LoiXml> KiemTraXsdNoiDung(string tenFileDuLieu, string noiDung)
        {
            return Context.KiemTraNoiDung(ChuanTenFile(tenFileDuLieu), noiDung);
        }

        /// <summary>
        /// Kiểm tra file dữ liệu theo DTD tương ứng trong Schemas\DTD: chèn khai báo &lt;!DOCTYPE&gt; ngay trên
        /// dòng khai báo XML (để số dòng báo lỗi giữ nguyên) rồi đọc bằng XmlReader với ValidationType.DTD.
        /// </summary>
        public List<LoiXml> KiemTraDtd(string tenFileDuLieu)
        {
            string ten = ChuanTenFile(tenFileDuLieu);
            string dtd = Path.Combine(Context.ThuMucSchema, "DTD", Path.ChangeExtension(ten, ".dtd"));
            if (!File.Exists(dtd)) throw new BusinessException("Không tìm thấy DTD " + dtd + ".");
            string xml = DocNoiDung(Context.DuongDan(ten));

            string doctype = "<!DOCTYPE " + TepXml.PhanTuGoc(ten) + " SYSTEM \"" + new Uri(dtd).AbsoluteUri + "\">";
            Match m = KhaiBaoXml.Match(xml);
            xml = m.Success ? m.Value + doctype + xml.Substring(m.Length) : doctype + xml;

            var loi = new List<LoiXml>();
            var caiDat = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Parse,
                ValidationType = ValidationType.DTD,
                MaxCharactersFromEntities = 10240,
                XmlResolver = new XmlSafeResolver()
            };
            caiDat.ValidationEventHandler += (s, e) => loi.Add(new LoiXml
            {
                Dong = e.Exception != null ? e.Exception.LineNumber : 0,
                Cot = e.Exception != null ? e.Exception.LinePosition : 0,
                MucDo = e.Severity == System.Xml.Schema.XmlSeverityType.Error ? "Lỗi" : "Cảnh báo",
                NoiDung = e.Message
            });
            try
            {
                using (XmlReader r = XmlReader.Create(new StringReader(xml), caiDat))
                {
                    while (r.Read())
                    {
                    }
                }
            }
            catch (XmlException ex)
            {
                loi.Add(new LoiXml { Dong = ex.LineNumber, Cot = ex.LinePosition, MucDo = "Lỗi cú pháp", NoiDung = ex.Message });
            }
            return loi;
        }

        /// <summary>Thực thi biểu thức XPath 1.0 trên file dữ liệu (nút hoặc giá trị đơn: count(), sum()...).</summary>
        public KetQuaXPath ThucThiXPath(string tenFileDuLieu, string bieuThuc)
        {
            if (string.IsNullOrWhiteSpace(bieuThuc)) throw new BusinessException("Vui lòng nhập biểu thức XPath.");
            string ten = ChuanTenFile(tenFileDuLieu);
            var dongHo = Stopwatch.StartNew();

            XPathNavigator nav;
            using (XmlReader r = XmlReader.Create(Context.DuongDan(ten), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit }))
            {
                nav = new XPathDocument(r).CreateNavigator();
            }

            XPathExpression bt;
            try
            {
                bt = nav.Compile(bieuThuc.Trim());
            }
            catch (XPathException ex)
            {
                throw new BusinessException("Biểu thức XPath không hợp lệ: " + ex.Message);
            }

            var kq = new KetQuaXPath();
            try
            {
                if (bt.ReturnType == XPathResultType.NodeSet)
                {
                    kq.KieuKetQua = "Tập nút";
                    XPathNodeIterator it = nav.Select(bt);
                    int stt = 0;
                    while (it.MoveNext() && stt < SoNutToiDa)
                    {
                        XPathNavigator n = it.Current;
                        kq.CacNut.Add(new DongKetQuaXPath
                        {
                            STT = ++stt,
                            LoaiNut = TenLoaiNut(n.NodeType),
                            Ten = n.NodeType == XPathNodeType.Root ? "/" : n.Name,
                            GiaTri = RutGon(KhoangTrang.Replace(n.Value, " ").Trim(), 200),
                            XmlNgoai = RutGon(n.OuterXml, 5000)
                        });
                    }
                }
                else
                {
                    object giaTri = nav.Evaluate(bt);
                    kq.LaGiaTriDon = true;
                    if (giaTri is double)
                    {
                        double d = (double)giaTri;
                        kq.KieuKetQua = "Số";
                        kq.GiaTriDon = double.IsNaN(d) ? "NaN (không phải số)" : d.ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN"));
                    }
                    else if (giaTri is bool)
                    {
                        kq.KieuKetQua = "Logic";
                        kq.GiaTriDon = (bool)giaTri ? "true (đúng)" : "false (sai)";
                    }
                    else
                    {
                        kq.KieuKetQua = "Chuỗi";
                        kq.GiaTriDon = Convert.ToString(giaTri, CultureInfo.InvariantCulture);
                    }
                }
            }
            catch (XPathException ex)
            {
                throw new BusinessException("Không thực thi được biểu thức XPath: " + ex.Message);
            }
            kq.ThoiGianMs = dongHo.Elapsed.TotalMilliseconds;
            return kq;
        }

        /// <summary>Các câu XPath mẫu minh họa (tính theo ngày hiện tại để luôn có kết quả).</summary>
        public List<CauXPathMau> LayCauXPathMau()
        {
            DateTime homNay = DateTime.Today;
            int thang, nam;
            QuyTac.ThangTruoc(homNay.Month, homNay.Year, out thang, out nam);
            string thangTruoc = nam.ToString("0000") + "-" + thang.ToString("00");
            DateTime dauTuan = QuyTac.DauTuan(homNay);
            string so1 = XmlHelper.SoNgay(dauTuan), so2 = XmlHelper.SoNgay(dauTuan.AddDays(6));
            string ky = "Tháng " + thang.ToString("00") + "/" + nam;

            return new List<CauXPathMau>
            {
                Mau("Nhân viên đang làm việc", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[TrangThai='DangLam']"),
                Mau("Họ tên các nhân viên nữ", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[GioiTinh='Nu']/HoTen"),
                Mau("Đếm nhân viên đang làm ở bộ phận Bếp (BP02)", TepXml.NhanVien, "count(/DanhSachNhanVien/NhanVien[@MaBP='BP02' and TrangThai='DangLam'])"),
                Mau("Nhân viên có lương cơ bản trên 10 triệu", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[LuongCoBan > 10000000]"),
                Mau("Tổng lương cơ bản của nhân viên đang làm", TepXml.NhanVien, "sum(/DanhSachNhanVien/NhanVien[TrangThai='DangLam']/LuongCoBan)"),
                Mau("Lương giờ của nhân viên bán thời gian", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[LoaiHinh='BanThoiGian']/LuongTheoGio"),
                Mau("Nhân viên vào làm từ năm 2024 (xử lý chuỗi ngày)", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[number(substring(NgayVaoLam,1,4)) >= 2024]/HoTen"),
                Mau("Bộ phận đã có trưởng bộ phận", TepXml.BoPhan, "/DanhSachBoPhan/BoPhan[TruongBoPhan]/TenBoPhan"),
                Mau("Ca làm qua đêm (giờ kết thúc ≤ giờ bắt đầu)", TepXml.CaLam, "/DanhSachCaLam/CaLam[number(translate(GioKetThuc,':','')) <= number(translate(GioBatDau,':',''))]"),
                Mau("Lịch phân ca tuần này (so sánh ngày dạng số)", TepXml.PhanCa, "/DanhSachPhanCa/PhanCa[number(translate(@Ngay,'-','')) >= " + so1 + " and number(translate(@Ngay,'-','')) <= " + so2 + "]"),
                Mau("Số lượt phân ca hôm nay", TepXml.PhanCa, "count(/DanhSachPhanCa/PhanCa[@Ngay='" + XmlHelper.VietNgay(homNay) + "'])"),
                Mau("Các lần đi muộn " + ky.ToLower(), TepXml.ChamCong, "/DanhSachChamCong/ChamCong[starts-with(@Ngay,'" + thangTruoc + "') and (TrangThai='DiMuon' or TrangThai='DiMuonVeSom')]"),
                Mau("Tổng giờ tăng ca " + ky.ToLower(), TepXml.ChamCong, "sum(/DanhSachChamCong/ChamCong[starts-with(@Ngay,'" + thangTruoc + "')]/SoGioTangCa)"),
                Mau("Mã nhân viên nghỉ không phép " + ky.ToLower(), TepXml.ChamCong, "/DanhSachChamCong/ChamCong[starts-with(@Ngay,'" + thangTruoc + "') and TrangThai='NghiKhongPhep']/@MaNV"),
                Mau("Người có thực lĩnh cao nhất " + ky.ToLower(), TepXml.Luong, "/DanhSachBangLuong/BangLuong[@Thang=" + thang + " and @Nam=" + nam + "]/ChiTietLuong[not(ThucLinh < ../ChiTietLuong/ThucLinh)]/HoTen"),
                Mau("Tổng thực lĩnh " + ky.ToLower(), TepXml.Luong, "sum(/DanhSachBangLuong/BangLuong[@Thang=" + thang + " and @Nam=" + nam + "]/ChiTietLuong/ThucLinh)"),
                Mau("Các bảng lương đã chốt hoặc đã thanh toán", TepXml.Luong, "/DanhSachBangLuong/BangLuong[@TrangThai!='TamTinh']/@Thang"),
                Mau("Tài khoản có vai trò Quản trị", TepXml.TaiKhoan, "/DanhSachTaiKhoan/TaiKhoan[VaiTro='QuanTri']/@TenDangNhap"),
                Mau("Ngày lễ trong năm " + homNay.Year, TepXml.CauHinh, "/CauHinh/DanhSachNgayLe/NgayLe[starts-with(@Ngay,'" + homNay.Year + "')]/@Ten"),
                Mau("Hệ số tăng ca ngày lễ đang áp dụng", TepXml.CauHinh, "/CauHinh/QuyDinhLuong/HeSoTangCaNgayLe")
            };
        }

        /// <summary>Lưu nội dung sửa tay sau khi kiểm tra cú pháp + XSD (không hợp lệ → XmlValidationException).</summary>
        public void LuuNoiDung(string tenFileDuLieu, string noiDung)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CongCuXml);
            Context.GhiNoiDung(ChuanTenFile(tenFileDuLieu), noiDung);
        }

        /// <summary>Định dạng lại (thụt lề) một chuỗi XML.</summary>
        public string DinhDangLai(string noiDung)
        {
            var doc = new XmlDocument();
            try
            {
                doc.LoadXml(noiDung ?? "");
            }
            catch (XmlException ex)
            {
                throw new BusinessException("Nội dung XML sai cú pháp tại dòng " + ex.LineNumber + ", cột " + ex.LinePosition + ": " + ex.Message);
            }
            var sb = new StringBuilder();
            var caiDat = new XmlWriterSettings
            {
                Indent = true,
                IndentChars = "  ",
                NewLineChars = "\r\n",
                Encoding = new UTF8Encoding(false),
                OmitXmlDeclaration = doc.FirstChild == null || doc.FirstChild.NodeType != XmlNodeType.XmlDeclaration
            };
            using (var sw = new ChuoiUtf8(sb))
            using (XmlWriter w = XmlWriter.Create(sw, caiDat))
            {
                doc.Save(w);
            }
            return sb.ToString();
        }

        // ======================================================================

        private static CauXPathMau Mau(string moTa, string tenFile, string bieuThuc)
        {
            return new CauXPathMau { MoTa = moTa, TenFile = tenFile, BieuThuc = bieuThuc };
        }

        private static string ChuanTenFile(string tenFile)
        {
            string ten = Path.GetFileName(tenFile ?? "");
            string dung = TepXml.TatCa.FirstOrDefault(t => string.Equals(t, ten, StringComparison.OrdinalIgnoreCase));
            if (dung == null) throw new BusinessException("\"" + tenFile + "\" không phải file dữ liệu của hệ thống.");
            return dung;
        }

        private static void ThemThuMuc(List<ThongTinFileXml> ds, string thuMuc, string mau, string loai)
        {
            if (!Directory.Exists(thuMuc)) return;
            foreach (string f in Directory.GetFiles(thuMuc, mau).OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
            {
                var fi = new FileInfo(f);
                ds.Add(new ThongTinFileXml
                {
                    Ten = fi.Name,
                    DuongDan = fi.FullName,
                    Loai = loai,
                    KichThuoc = fi.Length,
                    NgaySua = fi.LastWriteTime,
                    SoBanGhi = -1
                });
            }
        }

        private static string TenLoaiNut(XPathNodeType loai)
        {
            switch (loai)
            {
                case XPathNodeType.Root: return "Gốc tài liệu";
                case XPathNodeType.Element: return "Phần tử";
                case XPathNodeType.Attribute: return "Thuộc tính";
                case XPathNodeType.Text: return "Văn bản";
                case XPathNodeType.Comment: return "Chú thích";
                case XPathNodeType.ProcessingInstruction: return "Chỉ thị xử lý";
                case XPathNodeType.Namespace: return "Không gian tên";
                default: return "Khoảng trắng";
            }
        }

        private static string RutGon(string s, int toiDa)
        {
            if (s == null) return "";
            return s.Length <= toiDa ? s : s.Substring(0, toiDa) + "…";
        }

        /// <summary>StringWriter báo mã hóa UTF-8 để khai báo XML ghi encoding="utf-8".</summary>
        private sealed class ChuoiUtf8 : StringWriter
        {
            public ChuoiUtf8(StringBuilder sb) : base(sb, CultureInfo.InvariantCulture)
            {
            }

            public override Encoding Encoding
            {
                get { return new UTF8Encoding(false); }
            }
        }
    }
}
