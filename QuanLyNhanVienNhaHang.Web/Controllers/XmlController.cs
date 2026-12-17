using System;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class XmlController : Controller
    {
        private readonly CongCuXmlWebService _xmlSvc;
        private readonly XmlMirrorService _mirror;
        private readonly NhanVienWebService _nvSvc;
        private readonly BoPhanWebService _bpSvc;
        private readonly XsltReportWebService _xsltSvc;
        private readonly SqlConnectionFactory _factory;

        public XmlController(CongCuXmlWebService xmlSvc, XmlMirrorService mirror, NhanVienWebService nvSvc,
            BoPhanWebService bpSvc, XsltReportWebService xsltSvc, SqlConnectionFactory factory)
        {
            _xmlSvc = xmlSvc;
            _mirror = mirror;
            _nvSvc = nvSvc;
            _bpSvc = bpSvc;
            _xsltSvc = xsltSvc;
            _factory = factory;
        }

        // =================== 1. CRUD TRỰC TIẾP CA LÀM XML (LINQ TO XML) ===================

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult DanhMucXml(string chonMa = null)
        {
            var vm = _xmlSvc.LayViewDanhMucCaXml();
            if (!string.IsNullOrWhiteSpace(chonMa))
            {
                var found = vm.DanhSachXml.FirstOrDefault(x => string.Equals(x.MaCa, chonMa.Trim(), StringComparison.OrdinalIgnoreCase));
                if (found != null)
                {
                    vm.BieuMau = new XmlCaLamInputModel
                    {
                        MaCa = found.MaCa,
                        TenCa = found.TenCa,
                        GioBatDau = found.GioBatDau.ToString(@"hh\:mm"),
                        GioKetThuc = found.GioKetThuc.ToString(@"hh\:mm"),
                        HeSoLuong = found.HeSoLuong.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture),
                        SoNguoiToiDa = found.SoNguoiToiDa.ToString(),
                        MauHienThi = found.MauHienThi,
                        MoTa = found.MoTa
                    };
                }
            }
            return View(vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CongCuXml, true)]
        [ValidateAntiForgeryToken]
        public IActionResult LuuCaLamXml(XmlCaLamInputModel input, string thaoTac = "Them")
        {
            var vm = _xmlSvc.LayViewDanhMucCaXml();
            vm.BieuMau = input;
            try
            {
                var kq = _xmlSvc.LuuPhanTuCaLamVaoXml(input, thaoTac);
                vm = _xmlSvc.LayViewDanhMucCaXml();
                vm.BieuMau = new XmlCaLamInputModel();
                vm.KetQuaThaoTac = kq;
                TempData["Success"] = kq.ThongDiep;
            }
            catch (XmlValidationException ex)
            {
                TempData["Error"] = $"TỪ CHỐI LƯU DO SAI LƯỢC ĐỒ CaLam.xsd (Tệp XML trên đĩa được giữ nguyên không đổi):";
                vm.LoiChiTietXsd = ex.DanhSachLoi.ToList();
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return View("DanhMucXml", vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CongCuXml, true)]
        [ValidateAntiForgeryToken]
        public IActionResult DongBoCaLamVaoSql()
        {
            try
            {
                TempData["Success"] = _xmlSvc.DongBoCaLamTuXmlVaoSql();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Không thể đồng bộ vào SQL Server: " + ex.Message;
            }
            return RedirectToAction(nameof(DanhMucXml));
        }

        // =================== 2. NHẬP XML VÀO SQL & XUẤT LỌC LINQ ===================

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult NhapXuatSql(string tuKhoa = null, string maBP = null)
        {
            var vm = TaoViewNhapXuat(tuKhoa, maBP);
            return View(vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CongCuXml, true)]
        [ValidateAntiForgeryToken]
        public IActionResult NhapXmlVaoSql(IFormFile xmlFile, bool suDungMau = false, bool capNhatNeuTrung = true, string tuKhoa = null, string maBP = null)
        {
            var vm = TaoViewNhapXuat(tuKhoa, maBP);
            try
            {
                string content;
                string fileName;
                if (suDungMau)
                {
                    content = _xmlSvc.TaoNoiDungXmlMauNhap();
                    fileName = "MauNhapNhanVien_SenVang.xml";
                }
                else
                {
                    if (xmlFile == null || xmlFile.Length == 0)
                        throw new BusinessException("Vui lòng chọn file XML cần nhập hoặc chọn 'Dùng file XML mẫu nhập thử'.");
                    if (xmlFile.Length > 20L * 1024 * 1024)
                        throw new BusinessException("File XML vượt quá 20 MB.");
                    using var sr = new StreamReader(xmlFile.OpenReadStream(), Encoding.UTF8, true);
                    content = sr.ReadToEnd();
                    fileName = Path.GetFileName(xmlFile.FileName);
                }

                var kq = _xmlSvc.NhapNhanVienTuXmlVaoSql(content, fileName, capNhatNeuTrung);
                vm = TaoViewNhapXuat(tuKhoa, maBP);
                vm.CapNhatNeuTrung = capNhatNeuTrung;
                vm.KetQuaNhap = kq;
                if (kq.ThanhCong) TempData["Success"] = kq.ThongDiep;
                else TempData["Error"] = kq.ThongDiep;
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return View("NhapXuatSql", vm);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult TaiXmlMauNhap()
        {
            string xml = _xmlSvc.TaoNoiDungXmlMauNhap();
            return File(Encoding.UTF8.GetBytes(xml), "application/xml; charset=utf-8", "MauNhapNhanVien_SenVang.xml");
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult XuatXmlDaLoc(string tuKhoa = null, string maBP = null)
        {
            var ds = _nvSvc.TimKiem(tuKhoa, maBP);
            string moTa = string.IsNullOrWhiteSpace(maBP) && string.IsNullOrWhiteSpace(tuKhoa)
                ? "Tất cả nhân viên từ SQL Server"
                : $"Bộ phận: {maBP ?? "Tất cả"} | Từ khóa: {tuKhoa ?? ""}";
            string xml = _nvSvc.XuatXmlDanhSachDaLoc(ds, moTa);
            return File(Encoding.UTF8.GetBytes(xml), "application/xml; charset=utf-8", $"NhanVien_SQL_{DateTime.Now:yyyyMMdd_HHmmss}.xml");
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult LocSqlNhanh(string tuKhoa = null, string maBP = null)
        {
            var ds = _nvSvc.TimKiem(tuKhoa, maBP);
            string moTa = string.IsNullOrWhiteSpace(maBP) && string.IsNullOrWhiteSpace(tuKhoa)
                ? "Tất cả nhân viên từ SQL Server"
                : $"Bộ phận: {maBP ?? "Tất cả"} | Từ khóa: {tuKhoa ?? ""}";
            string xmlPreview = _nvSvc.XuatXmlDanhSachDaLoc(ds, moTa);
            return Json(new
            {
                soDong = ds.Count,
                xmlPreview
            });
        }

        // =================== 3. XPATH & KIỂM TRA XSD / DTD ===================

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult XPathVaKiemTra(string tenFile = "NhanVien.xml", string bieuThuc = null, string cheDo = "XSD", bool chayXPath = false, bool kiemTra = false)
        {
            string rawTenFile = string.IsNullOrWhiteSpace(tenFile) ? TepXml.NhanVien : tenFile.Trim();
            string validTenFile = TepXml.TatCa.FirstOrDefault(t => string.Equals(t, rawTenFile, StringComparison.OrdinalIgnoreCase));
            var vm = new XmlXPathViewModel
            {
                TenFile = validTenFile ?? TepXml.NhanVien,
                BieuThuc = string.IsNullOrWhiteSpace(bieuThuc) ? "/DanhSachNhanVien/NhanVien[TrangThai='DangLam']" : bieuThuc,
                CheDoKiemTra = cheDo ?? "XSD",
                KhoTepXml = _xmlSvc.LayKhoTepXml(),
                CauMau = _xmlSvc.LayCauXPathMau()
            };

            if (validTenFile == null)
            {
                vm.ThongBaoLoiXPath = "Tên tệp XML không hợp lệ hoặc nằm ngoài danh mục 8 tệp hệ thống.";
                if (kiemTra)
                {
                    vm.DaChayKiemTra = true;
                    vm.LoiKiemTra = new System.Collections.Generic.List<LoiXml>
                    {
                        new LoiXml { MucDo = "Lỗi", NoiDung = vm.ThongBaoLoiXPath }
                    };
                }
                return View(vm);
            }

            if (chayXPath)
            {
                try
                {
                    vm.KetQuaXPath = _xmlSvc.ThucThiXPath(vm.TenFile, vm.BieuThuc);
                }
                catch (BusinessException ex)
                {
                    vm.ThongBaoLoiXPath = ex.Message;
                }
            }
            if (kiemTra)
            {
                vm.DaChayKiemTra = true;
                vm.LoiKiemTra = string.Equals(vm.CheDoKiemTra, "DTD", StringComparison.OrdinalIgnoreCase)
                    ? _mirror.KiemTraDtd(vm.TenFile)
                    : _mirror.KiemTraXsd(vm.TenFile);
            }
            return View(vm);
        }

        // =================== 4. BÁO CÁO XSLT, XML PHÂN CẤP & FOR XML ===================

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult BaoCaoXslt(string loai = "DanhSachNhanVien", string maBP = null, int? thang = null, int? nam = null,
            string maNV = null, string bangForXml = "NhanVien")
        {
            QuyTac.ThangTruoc(DateTime.Today.Month, DateTime.Today.Year, out int defT, out int defN);
            int t = thang ?? defT;
            int n = nam ?? defN;
            var dsNv = _nvSvc.LayTatCa();

            var vm = new XmlXsltViewModel
            {
                LoaiBaoCao = loai,
                MaBP = maBP,
                Thang = t,
                Nam = n,
                MaNV = string.IsNullOrWhiteSpace(maNV) ? dsNv.FirstOrDefault()?.MaNV : maNV,
                TenBangForXml = bangForXml,
                DanhSachBoPhan = _bpSvc.LayTatCa(),
                DanhSachNhanVien = dsNv
            };

            try
            {
                vm.XmlPhanCapPreview = _xmlSvc.TaoXmlPhanCapTuSql(false);
                vm.ForXmlPreview = _xmlSvc.XuatForXmlTuSql(bangForXml, false);
                vm.BangDataSet = _xmlSvc.DocQuaDataSetReadXml(vm.XmlPhanCapPreview);

                vm.HtmlKetQua = loai switch
                {
                    "LichPhanCa" => _xsltSvc.XuatLichPhanCaTuanHtml(DateTime.Today, maBP),
                    "BangChamCong" => _xsltSvc.XuatBangChamCongThangHtml(t, n, maBP),
                    "BangLuong" => _xsltSvc.XuatBangLuongHtml(t, n),
                    "PhieuLuong" => _xsltSvc.XuatPhieuLuongHtml(t, n, vm.MaNV ?? "NV001"),
                    "BaoCaoNhanSuPhanCap" => _xsltSvc.BienDoiXmlPhanCapSangHtml(vm.XmlPhanCapPreview),
                    _ => _xsltSvc.XuatDanhSachNhanVienHtml(string.IsNullOrWhiteSpace(maBP) ? dsNv : _nvSvc.TimKiem(null, maBP), maBP)
                };
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return View(vm);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult XemHtmlDocLap(string loai = "DanhSachNhanVien", string maBP = null, int? thang = null, int? nam = null, string maNV = null)
        {
            QuyTac.ThangTruoc(DateTime.Today.Month, DateTime.Today.Year, out int defT, out int defN);
            int t = thang ?? defT;
            int n = nam ?? defN;
            string html = loai switch
            {
                "LichPhanCa" => _xsltSvc.XuatLichPhanCaTuanHtml(DateTime.Today, maBP),
                "BangChamCong" => _xsltSvc.XuatBangChamCongThangHtml(t, n, maBP),
                "BangLuong" => _xsltSvc.XuatBangLuongHtml(t, n),
                "PhieuLuong" => _xsltSvc.XuatPhieuLuongHtml(t, n, maNV ?? "NV001"),
                "BaoCaoNhanSuPhanCap" => _xsltSvc.BienDoiXmlPhanCapSangHtml(_xmlSvc.TaoXmlPhanCapTuSql(false)),
                _ => _xsltSvc.XuatDanhSachNhanVienHtml(string.IsNullOrWhiteSpace(maBP) ? _nvSvc.LayTatCa() : _nvSvc.TimKiem(null, maBP), maBP)
            };
            return Content(html, "text/html; charset=utf-8");
        }

        // =================== 5. ĐỒNG BỘ 2 CSDL SQL SERVER QUA XML TRUNG GIAN ===================

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult DongBo(bool tuChinhSangChiNhanh = true, string maNV = "NV201")
        {
            var vm = new XmlDongBoViewModel
            {
                TuChinhSangChiNhanh = tuChinhSangChiNhanh,
                MaNVDoiChieu = maNV,
                KetNoiSql = _factory.KiemTraTrangThaiKetNoi(),
                LichSu = _xmlSvc.LayLichSuDongBo(),
                BangDoiChieu = _xmlSvc.TaoBangDoiChieuBaNoi(tuChinhSangChiNhanh)
            };
            return View(vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CongCuXml, true)]
        [ValidateAntiForgeryToken]
        public IActionResult ThucHienDongBo(bool tuChinhSangChiNhanh, string maNV = null)
        {
            var kq = _xmlSvc.DongBoHaiCsdl(tuChinhSangChiNhanh);
            var vm = new XmlDongBoViewModel
            {
                TuChinhSangChiNhanh = tuChinhSangChiNhanh,
                MaNVDoiChieu = string.IsNullOrWhiteSpace(maNV) ? (tuChinhSangChiNhanh ? "NV040" : "NV201") : maNV,
                KetNoiSql = _factory.KiemTraTrangThaiKetNoi(),
                KetQuaDongBo = kq,
                LichSu = _xmlSvc.LayLichSuDongBo(),
                BangDoiChieu = _xmlSvc.TaoBangDoiChieuBaNoi(tuChinhSangChiNhanh, kq.DuongDanXmlTrungGian),
                NoiDungXmlTrungGian = System.IO.File.Exists(kq.DuongDanXmlTrungGian)
                    ? System.IO.File.ReadAllText(kq.DuongDanXmlTrungGian, Encoding.UTF8)
                    : ""
            };

            if (kq.ThanhCong) TempData["Success"] = kq.ChiTiet.FirstOrDefault() ?? "Đồng bộ 2 CSDL qua XML trung gian thành công.";
            else TempData["Error"] = kq.ChiTiet.FirstOrDefault() ?? "Đồng bộ thất bại.";
            return View("DongBo", vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CongCuXml, true)]
        [ValidateAntiForgeryToken]
        public IActionResult CheDoMatKetNoiSql(bool matKetNoi)
        {
            _factory.SimulateBranchOffline = matKetNoi;
            if (matKetNoi)
                TempData["Warning"] = "Đã bật mô phỏng Mất kết nối CSDL Chi nhánh để kiểm tra giao diện.";
            else
                TempData["Success"] = "Đã khôi phục kết nối bình thường tới CSDL Chi nhánh.";
            return RedirectToAction(nameof(DongBo));
        }

        // =================== 6. XEM 33 TỆP HỆ THỐNG & SỬA TRỰC TIẾP 8 TỆP XML ===================

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CongCuXml)]
        public IActionResult XemSuaXml(string nhom = "XML", string tenFile = "NhanVien.xml")
        {
            var vm = _xmlSvc.TaoViewXemSuaXml(nhom, tenFile);
            if (!string.IsNullOrEmpty(vm.ThongBaoLoi))
                TempData["Error"] = vm.ThongBaoLoi;
            return View(vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CongCuXml, true)]
        [ValidateAntiForgeryToken]
        public IActionResult LuuNoiDungXml(string tenFile, string noiDung, bool dongBoLaiSql = true)
        {
            try
            {
                var vm = _xmlSvc.LuuNoiDungXmlTrucTiep(tenFile, noiDung, dongBoLaiSql);
                if (vm.DaLuuThanhCong) TempData["Success"] = vm.ThongBaoThanhCong;
                else if (!string.IsNullOrEmpty(vm.ThongBaoLoi)) TempData["Error"] = vm.ThongBaoLoi;
                return View("XemSuaXml", vm);
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(XemSuaXml), new { nhom = "XML", tenFile = TepXml.NhanVien });
            }
        }

        private XmlNhapXuatViewModel TaoViewNhapXuat(string tuKhoa, string maBP)
        {
            var ds = _nvSvc.TimKiem(tuKhoa, maBP);
            return new XmlNhapXuatViewModel
            {
                TuKhoa = tuKhoa,
                MaBP = maBP,
                DanhSachBoPhan = _bpSvc.LayTatCa(),
                KetNoiSql = _factory.KiemTraTrangThaiKetNoi(),
                KetQuaSql = ds.Select(n => new DongNhanSuSql
                {
                    MaNV = n.MaNV,
                    HoTen = n.HoTen,
                    GioiTinh = n.TenGioiTinh,
                    NgaySinh = n.NgaySinh,
                    CCCD = n.CCCD,
                    SoDienThoai = n.SoDienThoai,
                    MaBP = n.MaBP,
                    TenBoPhan = n.TenBoPhan,
                    ChucVu = n.ChucVu,
                    LoaiHinh = n.LoaiHinh.ToString(),
                    NgayVaoLam = n.NgayVaoLam,
                    LuongCoBan = n.LuongCoBan,
                    LuongTheoGio = n.LuongTheoGio,
                    PhuCap = n.PhuCap,
                    TrangThai = n.TrangThai.ToString(),
                    NguonDuLieu = "SQL Server (ADO.NET)"
                }).ToList(),
                XmlXemTruoc = _nvSvc.XuatXmlDanhSachDaLoc(ds, $"Bộ phận: {maBP ?? "Tất cả"} | Từ khóa: {tuKhoa ?? ""}")
            };
        }
    }
}
