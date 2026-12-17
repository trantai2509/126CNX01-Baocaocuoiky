using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class XsltReportWebService
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly WebStoragePaths _paths;
        private readonly CauHinhWebService _cauHinhSvc;
        private readonly NhanVienWebService _nvSvc;
        private readonly BoPhanWebService _bpSvc;
        private readonly PhanCaWebService _pcSvc;
        private readonly ChamCongWebService _ccSvc;
        private readonly LuongWebService _luongSvc;

        public XsltReportWebService(WebStoragePaths paths, CauHinhWebService cauHinhSvc, NhanVienWebService nvSvc,
            BoPhanWebService bpSvc, PhanCaWebService pcSvc, ChamCongWebService ccSvc, LuongWebService luongSvc)
        {
            _paths = paths;
            _cauHinhSvc = cauHinhSvc;
            _nvSvc = nvSvc;
            _bpSvc = bpSvc;
            _pcSvc = pcSvc;
            _ccSvc = ccSvc;
            _luongSvc = luongSvc;
        }

        public string XuatPhieuLuongHtml(int thang, int nam, string maNV)
        {
            var bl = _luongSvc.LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            if (!bl.ChiTiet.Any(c => string.Equals(c.MaNV, maNV, StringComparison.OrdinalIgnoreCase)))
                throw new BusinessException($"Bảng lương tháng {thang:00}/{nam} không có nhân viên {maNV}.");

            var args = TaoThamSoChung();
            args.AddParam("thang", "", thang.ToString(Inv));
            args.AddParam("nam", "", nam.ToString(Inv));
            args.AddParam("maNV", "", maNV.Trim().ToUpperInvariant());
            return TransformToText("PhieuLuong.xslt", TaoNguonBangLuong(bl), args);
        }

        public string XuatPhieuLuongTatCaHtml(int thang, int nam)
        {
            var bl = _luongSvc.LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            var args = TaoThamSoChung();
            args.AddParam("thang", "", thang.ToString(Inv));
            args.AddParam("nam", "", nam.ToString(Inv));
            args.AddParam("maNV", "", "");
            return TransformToText("PhieuLuong.xslt", TaoNguonBangLuong(bl), args);
        }

        public string XuatBangLuongHtml(int thang, int nam)
        {
            var bl = _luongSvc.LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            var args = TaoThamSoChung();
            args.AddParam("thang", "", thang.ToString(Inv));
            args.AddParam("nam", "", nam.ToString(Inv));
            return TransformToText("BangLuong.xslt", TaoNguonBangLuong(bl), args);
        }

        public byte[] XuatExcelBangLuong(int thang, int nam)
        {
            var bl = _luongSvc.LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            var args = TaoThamSoChung();
            args.AddParam("thang", "", thang.ToString(Inv));
            args.AddParam("nam", "", nam.ToString(Inv));
            return TransformToBytes("BangLuongExcel.xslt", TaoNguonBangLuong(bl), args);
        }

        public string XuatDanhSachNhanVienHtml(IList<NhanVien> dsDaLoc, string maBP = null)
        {
            var ds = dsDaLoc ?? _nvSvc.LayTatCa();
            var args = TaoThamSoChung();
            args.AddParam("maBP", "", maBP ?? "");
            return TransformToText("DanhSachNhanVien.xslt", TaoNguonNhanVien(ds), args);
        }

        public byte[] XuatExcelDanhSachNhanVien(IList<NhanVien> dsDaLoc)
        {
            var ds = dsDaLoc ?? _nvSvc.LayTatCa();
            return TransformToBytes("DanhSachNhanVienExcel.xslt", TaoNguonNhanVien(ds), TaoThamSoChung());
        }

        public string XuatLichPhanCaTuanHtml(DateTime ngayTrongTuan, string maBP = null)
        {
            DateTime dau = QuyTac.DauTuan(ngayTrongTuan);
            DateTime cuoi = dau.AddDays(6);
            string ma = (maBP ?? "").Trim().ToUpperInvariant();
            string tenBP = ma.Length == 0 ? null : _bpSvc.LayTheoMa(ma)?.TenBoPhan;

            var args = TaoThamSoChung();
            args.AddParam("tuSo", "", dau.ToString("yyyyMMdd", Inv));
            args.AddParam("denSo", "", cuoi.ToString("yyyyMMdd", Inv));
            args.AddParam("maBP", "", ma);
            args.AddParam("tieuDe", "", $"LỊCH PHÂN CA TUẦN {dau:dd/MM/yyyy} – {cuoi:dd/MM/yyyy}"
                + (string.IsNullOrEmpty(tenBP) ? "" : " · " + tenBP.ToUpperInvariant()));

            var phanCa = _pcSvc.LayTheoKhoang(dau, cuoi);
            if (ma.Length > 0)
            {
                var thuocBp = new HashSet<string>(_nvSvc.TimKiem(null, ma).Select(n => n.MaNV), StringComparer.OrdinalIgnoreCase);
                phanCa = phanCa.Where(p => thuocBp.Contains(p.MaNV)).ToList();
            }

            var root = new XElement("DanhSachPhanCa",
                phanCa.Select(p => new XElement("PhanCa",
                    new XAttribute("MaPC", p.MaPC),
                    new XAttribute("MaNV", p.MaNV),
                    new XAttribute("MaCa", p.MaCa),
                    new XAttribute("Ngay", XmlHelper.VietNgay(p.Ngay)))));
            return TransformToText("LichPhanCa.xslt", ToXPathDoc(new XDocument(root)), args);
        }

        public string XuatBangChamCongThangHtml(int thang, int nam, string maBP = null)
        {
            string ma = (maBP ?? "").Trim().ToUpperInvariant();
            var bang = _ccSvc.LayBangChamCongThang(thang, nam, ma.Length == 0 ? null : ma);
            int soNgay = bang.SoNgay;
            DateTime homNay = DateTime.Today;
            string tenBP = ma.Length == 0 ? "" : (_bpSvc.LayTheoMa(ma)?.TenBoPhan ?? ma);

            var goc = new XElement("BangChamCong",
                new XAttribute("Thang", thang),
                new XAttribute("Nam", nam),
                new XAttribute("SoNgay", soNgay),
                new XAttribute("MaBP", ma),
                new XAttribute("TenBoPhan", tenBP),
                new XAttribute("SoNhanVien", bang.Dong.Count),
                new XAttribute("HomNay", homNay.ToString("yyyy-MM-dd", Inv)));

            for (int so = 1; so <= soNgay; so++)
            {
                DateTime ngay = new DateTime(nam, thang, so);
                bool cuoiTuan = ngay.DayOfWeek == DayOfWeek.Saturday || ngay.DayOfWeek == DayOfWeek.Sunday;
                goc.Add(new XElement("Ngay",
                    new XAttribute("So", so),
                    new XAttribute("Thu", ngay.DayOfWeek == DayOfWeek.Sunday ? "CN" : "T" + ((int)ngay.DayOfWeek + 1).ToString(Inv)),
                    new XAttribute("CuoiTuan", cuoiTuan ? "true" : "false"),
                    new XAttribute("HomNay", ngay == homNay ? "true" : "false")));
            }

            foreach (var d in bang.Dong)
            {
                var nvEl = new XElement("NhanVien",
                    new XAttribute("Ma", d.MaNV ?? ""),
                    new XAttribute("HoTen", d.HoTen ?? ""),
                    new XAttribute("BoPhan", d.TenBoPhan ?? ""),
                    new XAttribute("NgayCong", d.NgayCong),
                    new XAttribute("DiMuon", d.SoLanDiMuon),
                    new XAttribute("Nghi", d.SoNgayNghi),
                    new XAttribute("TangCa", d.SoGioTangCa));
                for (int so = 1; so <= soNgay; so++)
                    nvEl.Add(new XElement("O", new XAttribute("So", so), d.KyHieu != null && so < d.KyHieu.Length ? (d.KyHieu[so] ?? "") : ""));
                goc.Add(nvEl);
            }

            var args = TaoThamSoChung();
            args.AddParam("thang", "", thang.ToString(Inv));
            args.AddParam("nam", "", nam.ToString(Inv));
            return TransformToText("BangChamCong.xslt", ToXPathDoc(new XDocument(goc)), args);
        }

        public string BienDoiXmlPhanCapSangHtml(string xmlPhanCap)
        {
            using var sr = new StringReader(xmlPhanCap);
            using var xr = XmlReader.Create(sr, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            return TransformToText("BaoCaoNhanSuPhanCap.xslt", new XPathDocument(xr, XmlSpace.Preserve), TaoThamSoChung());
        }

        private string TransformToText(string xsltFileName, IXPathNavigable source, XsltArgumentList args)
            => Encoding.UTF8.GetString(TransformToBytes(xsltFileName, source, args));

        private byte[] TransformToBytes(string xsltFileName, IXPathNavigable source, XsltArgumentList args)
        {
            string xsltPath = _paths.GetReportPath(xsltFileName);
            if (!File.Exists(xsltPath))
                throw new BusinessException("Không tìm thấy mẫu XSLT: " + xsltFileName);

            var resolver = new WebXmlSafeResolver(_paths);
            var xslt = new XslCompiledTransform();
            xslt.Load(xsltPath, new XsltSettings(true, false), resolver);

            using var ms = new MemoryStream();
            using (var xw = XmlWriter.Create(ms, xslt.OutputSettings))
            {
                xslt.Transform(source, args, xw, resolver);
            }
            return ms.ToArray();
        }

        private XsltArgumentList TaoThamSoChung()
        {
            var ch = _cauHinhSvc.Lay();
            string uriData = new Uri(Path.GetFullPath(_paths.XmlDir).TrimEnd('\\', '/') + Path.DirectorySeparatorChar).AbsoluteUri;
            var args = new XsltArgumentList();
            args.AddParam("tenNhaHang", "", ch?.TenNhaHang ?? "Nhà hàng Sen Vàng");
            args.AddParam("diaChi", "", ch?.DiaChi ?? "");
            args.AddParam("soDienThoai", "", ch?.SoDienThoai ?? "");
            args.AddParam("ngayIn", "", DateTime.Now.ToString("dd/MM/yyyy HH:mm", Inv));
            args.AddParam("homNay", "", DateTime.Today.ToString("yyyyMMdd", Inv));
            args.AddParam("thuMucDuLieu", "", uriData);
            return args;
        }

        private IXPathNavigable TaoNguonBangLuong(BangLuong bl)
        {
            decimal tong = bl.ChiTiet.Sum(c => c.ThucLinh);
            var blEl = new XElement("BangLuong",
                new XAttribute("Thang", bl.Thang),
                new XAttribute("Nam", bl.Nam),
                new XAttribute("TrangThai", bl.TrangThai.ToString()),
                new XAttribute("BangChuTong", LuongWebService.DocSoThanhChu(tong)),
                new XElement("NgayTinh", bl.NgayTinh.ToString("yyyy-MM-ddTHH:mm:ss", Inv)));
            if (bl.NgayChot.HasValue) blEl.Add(new XElement("NgayChot", bl.NgayChot.Value.ToString("yyyy-MM-ddTHH:mm:ss", Inv)));
            if (!string.IsNullOrWhiteSpace(bl.NguoiChot)) blEl.Add(new XElement("NguoiChot", bl.NguoiChot));

            foreach (var ct in bl.ChiTiet)
            {
                var ctEl = new XElement("ChiTietLuong",
                    new XAttribute("MaNV", ct.MaNV),
                    new XAttribute("BangChu", LuongWebService.DocSoThanhChu(ct.ThucLinh)),
                    new XElement("HoTen", ct.HoTen),
                    new XElement("TenBoPhan", ct.TenBoPhan),
                    new XElement("LoaiHinh", ct.LoaiHinh.ToString()),
                    new XElement("LuongCoBan", ct.LuongCoBan.ToString("0", Inv)),
                    new XElement("LuongTheoGio", ct.LuongTheoGio.ToString("0", Inv)),
                    new XElement("NgayCongChuan", ct.NgayCongChuan.ToString("0.##", Inv)),
                    new XElement("NgayCong", ct.NgayCong.ToString("0.##", Inv)),
                    new XElement("SoGioLam", ct.SoGioLam.ToString("0.##", Inv)),
                    new XElement("SoGioTangCa", ct.SoGioTangCa.ToString("0.##", Inv)),
                    new XElement("SoLanDiMuon", ct.SoLanDiMuon),
                    new XElement("SoPhutDiMuon", ct.SoPhutDiMuon),
                    new XElement("SoNgayNghiCoPhep", ct.SoNgayNghiCoPhep),
                    new XElement("SoNgayNghiKhongPhep", ct.SoNgayNghiKhongPhep),
                    new XElement("LuongNgayCong", ct.LuongNgayCong.ToString("0", Inv)),
                    new XElement("TienTangCa", ct.TienTangCa.ToString("0", Inv)),
                    new XElement("PhuCap", ct.PhuCap.ToString("0", Inv)),
                    new XElement("PhuCapCaDem", ct.PhuCapCaDem.ToString("0", Inv)),
                    new XElement("ThuongChuyenCan", ct.ThuongChuyenCan.ToString("0", Inv)),
                    new XElement("ThuongKhac", ct.ThuongKhac.ToString("0", Inv)),
                    new XElement("PhatDiMuon", ct.PhatDiMuon.ToString("0", Inv)),
                    new XElement("PhatNghiKhongPhep", ct.PhatNghiKhongPhep.ToString("0", Inv)),
                    new XElement("BaoHiem", ct.BaoHiem.ToString("0", Inv)),
                    new XElement("KhauTruKhac", ct.KhauTruKhac.ToString("0", Inv)),
                    new XElement("TongThuNhap", ct.TongThuNhap.ToString("0", Inv)),
                    new XElement("TongKhauTru", ct.TongKhauTru.ToString("0", Inv)),
                    new XElement("ThucLinh", ct.ThucLinh.ToString("0", Inv)));
                if (!string.IsNullOrWhiteSpace(ct.GhiChu)) ctEl.Add(new XElement("GhiChu", ct.GhiChu));
                blEl.Add(ctEl);
            }
            return ToXPathDoc(new XDocument(new XElement("DanhSachBangLuong", blEl)));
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
            return ToXPathDoc(new XDocument(root));
        }

        private static IXPathNavigable ToXPathDoc(XDocument doc)
        {
            using XmlReader xr = doc.CreateReader();
            return new XPathDocument(xr);
        }
    }
}
