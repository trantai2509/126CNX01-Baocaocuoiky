using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class LuongController : Controller
    {
        private readonly LuongWebService _luongSvc;
        private readonly BoPhanWebService _bpSvc;
        private readonly CauHinhWebService _chSvc;
        private readonly XsltReportWebService _xsltSvc;
        private readonly WebPermissionGuard _guard;

        public LuongController(LuongWebService luongSvc, BoPhanWebService bpSvc,
            CauHinhWebService chSvc, XsltReportWebService xsltSvc, WebPermissionGuard guard)
        {
            _luongSvc = luongSvc;
            _bpSvc = bpSvc;
            _chSvc = chSvc;
            _xsltSvc = xsltSvc;
            _guard = guard;
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.Luong)]
        public IActionResult Index(int? thang = null, int? nam = null, string maBP = null, string tuKhoa = null, string maNV = null)
        {
            QuyTac.ThangTruoc(DateTime.Today.Month, DateTime.Today.Year, out int defT, out int defN);
            int t = thang ?? defT;
            int n = nam ?? defN;

            var dsBp = _bpSvc.LayTatCa();
            var bl = _luongSvc.LayBangLuong(t, n);
            var cauHinh = _chSvc.Lay();

            var dsHienThi = new List<ChiTietLuong>();
            if (bl != null)
            {
                IEnumerable<ChiTietLuong> q = bl.ChiTiet;
                if (!string.IsNullOrWhiteSpace(maBP))
                {
                    string tenBp = dsBp.FirstOrDefault(b => string.Equals(b.MaBP, maBP.Trim(), StringComparison.OrdinalIgnoreCase))?.TenBoPhan;
                    if (!string.IsNullOrEmpty(tenBp))
                        q = q.Where(c => string.Equals(c.TenBoPhan, tenBp, StringComparison.CurrentCultureIgnoreCase));
                }
                string k = QuyTac.BoDau(tuKhoa);
                if (k.Length > 0)
                    q = q.Where(c => QuyTac.BoDau(c.MaNV + " " + c.HoTen + " " + c.TenBoPhan).Contains(k));
                dsHienThi = q.ToList();
            }

            ChiTietLuong chon = null;
            if (!string.IsNullOrWhiteSpace(maNV))
                chon = dsHienThi.FirstOrDefault(c => string.Equals(c.MaNV, maNV.Trim(), StringComparison.OrdinalIgnoreCase))
                       ?? bl?.ChiTiet.FirstOrDefault(c => string.Equals(c.MaNV, maNV.Trim(), StringComparison.OrdinalIgnoreCase));
            chon ??= dsHienThi.FirstOrDefault();

            var vm = new LuongIndexViewModel
            {
                Thang = t,
                Nam = n,
                MaBP = maBP,
                TuKhoa = tuKhoa,
                MaNVChon = chon?.MaNV,
                CoQuyenSua = _guard.CoQuyenSua(ChucNangWeb.Luong),
                LaQuanTri = _guard.LaQuanTri,
                BangLuong = bl,
                CanhBao = _luongSvc.KiemTraTruocKhiTinh(t, n),
                CauHinh = cauHinh,
                DanhSachHienThi = dsHienThi,
                ChiTietDangXem = chon,
                GiaiThichCongThuc = chon == null ? "" : LuongWebService.GiaiThichCongThuc(chon, cauHinh),
                DanhSachBoPhan = dsBp,
                CacKyLuong = _luongSvc.LayDanhSachKyLuong()
            };
            return View(vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.Luong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult TinhLuong(int thang, int nam, string maBP = null)
        {
            try
            {
                var bl = _luongSvc.TinhLuong(thang, nam);
                TempData["Success"] = $"Đã tính bảng lương tháng {thang:00}/{nam}: {bl.SoNhanVien} nhân viên · Tổng thực lĩnh {DinhDang.Tien(bl.TongThucLinh)}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { thang, nam, maBP });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.Luong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult CapNhatDieuChinh(int thang, int nam, string maNV, decimal thuongKhac, decimal khauTruKhac, string ghiChu, string maBP = null)
        {
            try
            {
                _luongSvc.CapNhatDieuChinh(thang, nam, maNV, thuongKhac, khauTruKhac, ghiChu);
                TempData["Success"] = $"Đã lưu điều chỉnh thưởng/khấu trừ cho {maNV} (Tháng {thang:00}/{nam}).";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { thang, nam, maBP, maNV });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.Luong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Chot(int thang, int nam)
        {
            try
            {
                _luongSvc.ChotBangLuong(thang, nam);
                TempData["Success"] = $"Đã chốt bảng lương tháng {thang:00}/{nam}. Dữ liệu phân ca và chấm công tháng này đã được khóa.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { thang, nam });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.Luong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult ThanhToan(int thang, int nam)
        {
            try
            {
                _luongSvc.DanhDauDaThanhToan(thang, nam);
                TempData["Success"] = $"Đã đánh dấu Đã thanh toán bảng lương tháng {thang:00}/{nam}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { thang, nam });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.Luong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult MoKhoa(int thang, int nam)
        {
            if (!_guard.LaQuanTri)
            {
                Response.StatusCode = 403;
                ViewBag.ChucNang = ChucNangWeb.CaiDat;
                ViewBag.TenChucNang = "Mở khóa kỳ lương (chỉ Quản trị viên)";
                return View("~/Views/TaiKhoan/TuChoiTruyCap.cshtml");
            }
            try
            {
                _luongSvc.MoKhoaBangLuong(thang, nam);
                TempData["Success"] = $"Đã mở khóa bảng lương tháng {thang:00}/{nam} về trạng thái Tạm tính.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { thang, nam });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.Luong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Xoa(int thang, int nam)
        {
            try
            {
                _luongSvc.XoaBangLuong(thang, nam);
                TempData["Success"] = $"Đã xóa bảng lương tạm tính tháng {thang:00}/{nam}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { thang, nam });
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.Luong)]
        public IActionResult PhieuLuong(int thang, int nam, string maNV)
            => Content(_xsltSvc.XuatPhieuLuongHtml(thang, nam, maNV), "text/html; charset=utf-8");

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.Luong)]
        public IActionResult PhieuLuongTatCa(int thang, int nam)
            => Content(_xsltSvc.XuatPhieuLuongTatCaHtml(thang, nam), "text/html; charset=utf-8");

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.Luong)]
        public IActionResult BangLuongHtml(int thang, int nam)
            => Content(_xsltSvc.XuatBangLuongHtml(thang, nam), "text/html; charset=utf-8");

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.Luong)]
        public IActionResult XuatExcel(int thang, int nam)
            => File(_xsltSvc.XuatExcelBangLuong(thang, nam), "application/vnd.ms-excel", $"BangLuong_{thang:00}_{nam}.xml");

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.Luong)]
        public IActionResult XuatXml(int thang, int nam, string maBP = null)
        {
            var bl = _luongSvc.LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            var ds = bl.ChiTiet;
            if (!string.IsNullOrWhiteSpace(maBP))
            {
                string tenBp = _bpSvc.LayTheoMa(maBP)?.TenBoPhan;
                if (!string.IsNullOrEmpty(tenBp))
                    ds = ds.Where(c => string.Equals(c.TenBoPhan, tenBp, StringComparison.CurrentCultureIgnoreCase)).ToList();
            }

            var inv = CultureInfo.InvariantCulture;
            var goc = new XElement("BaoCaoBangLuongXml",
                new XElement("ThongTinBaoCao",
                    new XElement("NhaHang", _chSvc.Lay().TenNhaHang),
                    new XElement("KyLuong", $"{thang:00}/{nam}"),
                    new XElement("TrangThai", bl.TrangThai.ToString()),
                    new XElement("NguoiXuat", _guard.TenDangNhap),
                    new XElement("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", inv)),
                    new XElement("SoBanGhi", ds.Count),
                    new XElement("TongThucLinh", ds.Sum(x => x.ThucLinh).ToString("0", inv))),
                new XElement("DanhSachChiTietLuong",
                    ds.Select(ct => new XElement("ChiTiet",
                        new XAttribute("MaNV", ct.MaNV),
                        new XElement("HoTen", ct.HoTen),
                        new XElement("BoPhan", ct.TenBoPhan),
                        new XElement("NgayCong", ct.NgayCong.ToString("0.##", inv)),
                        new XElement("GioTangCa", ct.SoGioTangCa.ToString("0.##", inv)),
                        new XElement("TongThuNhap", ct.TongThuNhap.ToString("0", inv)),
                        new XElement("TongKhauTru", ct.TongKhauTru.ToString("0", inv)),
                        new XElement("ThucLinh", ct.ThucLinh.ToString("0", inv))))));

            string xml = XmlMirrorService.FormatDocument(new XDocument(new XDeclaration("1.0", "utf-8", "yes"), goc));
            return File(Encoding.UTF8.GetBytes(xml), "application/xml; charset=utf-8", $"BangLuong_{thang:00}_{nam}.xml");
        }
    }
}
