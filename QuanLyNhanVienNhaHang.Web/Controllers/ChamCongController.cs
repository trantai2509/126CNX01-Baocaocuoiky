using System;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class ChamCongController : Controller
    {
        private readonly ChamCongWebService _ccSvc;
        private readonly PhanCaWebService _pcSvc;
        private readonly CaLamWebService _caSvc;
        private readonly BoPhanWebService _bpSvc;
        private readonly CauHinhWebService _chSvc;
        private readonly XsltReportWebService _xsltSvc;
        private readonly WebPermissionGuard _guard;

        public ChamCongController(ChamCongWebService ccSvc, PhanCaWebService pcSvc, CaLamWebService caSvc,
            BoPhanWebService bpSvc, CauHinhWebService chSvc, XsltReportWebService xsltSvc, WebPermissionGuard guard)
        {
            _ccSvc = ccSvc;
            _pcSvc = pcSvc;
            _caSvc = caSvc;
            _bpSvc = bpSvc;
            _chSvc = chSvc;
            _xsltSvc = xsltSvc;
            _guard = guard;
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.ChamCong)]
        public IActionResult Index(DateTime? ngay = null, string maCa = null, string maBP = null)
        {
            DateTime d = (ngay ?? DateTime.Today).Date;
            var vm = new ChamCongNgayViewModel
            {
                Ngay = d,
                MaCa = maCa,
                MaBP = maBP,
                ThangDaKhoa = _pcSvc.ThangDaKhoaLuong(d),
                CoQuyenSua = _guard.CoQuyenSua(ChucNangWeb.ChamCong),
                CauHinh = _chSvc.Lay(),
                DanhSachBoPhan = _bpSvc.LayTatCa(),
                DanhSachCaLam = _caSvc.LayTatCa(),
                DanhSachChamCong = _ccSvc.LayBangChamCongNgay(d, maCa, maBP)
            };
            return View(vm);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.ChamCong)]
        public IActionResult TongHopThang(int? thang = null, int? nam = null, string maBP = null)
        {
            DateTime def = DateTime.Today.AddMonths(-1);
            int t = thang ?? def.Month;
            int n = nam ?? def.Year;
            var vm = new ChamCongThangViewModel
            {
                Thang = t,
                Nam = n,
                MaBP = maBP,
                CheDoTongHop = true,
                BangTongHop = _ccSvc.LayTongHopThang(t, n, maBP),
                DanhSachBoPhan = _bpSvc.LayTatCa()
            };
            return View(vm);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.ChamCong)]
        public IActionResult BangThang(int? thang = null, int? nam = null, string maBP = null)
        {
            DateTime def = DateTime.Today.AddMonths(-1);
            int t = thang ?? def.Month;
            int n = nam ?? def.Year;
            var vm = new ChamCongThangViewModel
            {
                Thang = t,
                Nam = n,
                MaBP = maBP,
                BangThang = _ccSvc.LayBangChamCongThang(t, n, maBP),
                DanhSachBoPhan = _bpSvc.LayTatCa()
            };
            return View(vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.ChamCong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult GhiNhan(string maPC, string gioVao, string gioRa, string cheDoNghi, string soGioTangCa,
            string ghiChu, DateTime ngayQuayLai, string maCaLoc = null, string maBPLoc = null)
        {
            try
            {
                TimeSpan? vào = ParseGio(gioVao);
                TimeSpan? ra = ParseGio(gioRa);
                TrangThaiChamCong? nghi = null;
                if (Enum.TryParse<TrangThaiChamCong>(cheDoNghi, true, out var parsed) && !parsed.LaCoMat())
                    nghi = parsed;

                decimal? ot = null;
                if (!string.IsNullOrWhiteSpace(soGioTangCa)
                    && decimal.TryParse(soGioTangCa.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedOt))
                {
                    ot = parsedOt;
                }

                var cc = _ccSvc.GhiNhan(maPC, vào, ra, nghi, ghiChu, ot);
                TempData["Success"] = $"Đã ghi nhận chấm công {cc.MaCC} ({cc.TrangThai.Ten()} · {cc.SoGioLam}h làm · {cc.SoGioTangCa}h tăng ca).";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngayQuayLai.ToString("yyyy-MM-dd"), maCa = maCaLoc, maBP = maBPLoc });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.ChamCong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult ChamVaoNhanh(string maPC, DateTime ngayQuayLai, string maCaLoc = null, string maBPLoc = null)
        {
            try
            {
                var cc = _ccSvc.ChamVao(maPC, DateTime.Now.TimeOfDay);
                TempData["Success"] = $"Đã chấm vào lúc {DinhDang.Gio(cc.GioVao)} cho {maPC} ({cc.TrangThai.Ten()}).";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngayQuayLai.ToString("yyyy-MM-dd"), maCa = maCaLoc, maBP = maBPLoc });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.ChamCong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult ChamRaNhanh(string maPC, DateTime ngayQuayLai, string maCaLoc = null, string maBPLoc = null)
        {
            try
            {
                var cc = _ccSvc.ChamRa(maPC, DateTime.Now.TimeOfDay);
                TempData["Success"] = $"Đã chấm ra lúc {DinhDang.Gio(cc.GioRa)} cho {maPC} ({cc.TrangThai.Ten()} · {cc.SoGioLam}h làm).";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngayQuayLai.ToString("yyyy-MM-dd"), maCa = maCaLoc, maBP = maBPLoc });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.ChamCong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult DienDungGio(DateTime ngayQuayLai, string maCaLoc = null, string maBPLoc = null)
        {
            try
            {
                var kq = _ccSvc.DienDungGio(ngayQuayLai, maCaLoc, maBPLoc);
                TempData["Success"] = $"Điền đúng giờ ngày {ngayQuayLai:dd/MM/yyyy} — {kq.TomTat}.";
                if (kq.ChiTiet.Count > 0)
                    TempData["Warning"] = string.Join(" | ", kq.ChiTiet.Take(5));
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngayQuayLai.ToString("yyyy-MM-dd"), maCa = maCaLoc, maBP = maBPLoc });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.ChamCong, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Xoa(string maPC, DateTime ngayQuayLai, string maCaLoc = null, string maBPLoc = null)
        {
            try
            {
                _ccSvc.XoaChamCong(maPC);
                TempData["Success"] = $"Đã xóa bản ghi chấm công cho phân ca {maPC}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngayQuayLai.ToString("yyyy-MM-dd"), maCa = maCaLoc, maBP = maBPLoc });
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.ChamCong)]
        public IActionResult XuatBangCong(int thang, int nam, string maBP = null)
        {
            string html = _xsltSvc.XuatBangChamCongThangHtml(thang, nam, maBP);
            return Content(html, "text/html; charset=utf-8");
        }

        private static TimeSpan? ParseGio(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (TimeSpan.TryParseExact(s.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out var t)) return t;
            if (TimeSpan.TryParse(s.Trim(), CultureInfo.InvariantCulture, out var t2)) return new TimeSpan(t2.Hours, t2.Minutes, 0);
            throw new BusinessException($"Giờ '{s}' không đúng định dạng HH:mm.");
        }
    }
}
