using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class PhanCaController : Controller
    {
        private readonly PhanCaWebService _pcSvc;
        private readonly BoPhanWebService _bpSvc;
        private readonly NhanVienWebService _nvSvc;
        private readonly XsltReportWebService _xsltSvc;

        public PhanCaController(PhanCaWebService pcSvc, BoPhanWebService bpSvc,
            NhanVienWebService nvSvc, XsltReportWebService xsltSvc)
        {
            _pcSvc = pcSvc;
            _bpSvc = bpSvc;
            _nvSvc = nvSvc;
            _xsltSvc = xsltSvc;
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.PhanCa)]
        public IActionResult Index(DateTime? ngay = null, string maBP = null)
        {
            DateTime chon = (ngay ?? DateTime.Today).Date;
            DateTime dauTuan = QuyTac.DauTuan(chon);
            var vm = new PhanCaTuanViewModel
            {
                NgayChon = chon,
                MaBP = maBP,
                ThangDaKhoaLuong = _pcSvc.ThangDaKhoaLuong(dauTuan) && _pcSvc.ThangDaKhoaLuong(dauTuan.AddDays(6)),
                Lich = _pcSvc.LayLichTuan(chon, maBP),
                DanhSachBoPhan = _bpSvc.LayTatCa(),
                NhanVienDangLam = _nvSvc.TimKiem(null, maBP, DTO.TrangThaiNhanVien.DangLam)
            };
            return View(vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.PhanCa, true)]
        [ValidateAntiForgeryToken]
        public IActionResult PhanCong(string maNV, string maCa, DateTime ngay, string ghiChu, string returnMaBP = null)
        {
            try
            {
                var pc = _pcSvc.PhanCong(maNV, maCa, ngay, ghiChu);
                TempData["Success"] = $"Đã phân ca {pc.MaPC} ({pc.MaNV} · {pc.MaCa} · {pc.Ngay:dd/MM/yyyy}).";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngay.ToString("yyyy-MM-dd"), maBP = returnMaBP });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.PhanCa, true)]
        [ValidateAntiForgeryToken]
        public IActionResult PhanHangLoat(PhanCaHangLoatInput input)
        {
            try
            {
                var thu = (input.CacThu ?? new List<int>()).Select(x => (DayOfWeek)x).ToList();
                var kq = _pcSvc.PhanCaHangLoat(input.DanhSachMaNV, input.DanhSachMaCa, input.TuNgay, input.DenNgay, thu);
                TempData["Success"] = $"Phân ca hàng loạt hoàn tất — {kq.TomTat}.";
                if (kq.ChiTiet.Count > 0)
                    TempData["Warning"] = "Các lượt bỏ qua: " + string.Join(" | ", kq.ChiTiet.Take(6));
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = input.TuNgay.ToString("yyyy-MM-dd"), maBP = input.MaBP });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.PhanCa, true)]
        [ValidateAntiForgeryToken]
        public IActionResult SaoChepTuan(DateTime ngayTuanDich, string maBP = null)
        {
            try
            {
                DateTime tuanTruoc = QuyTac.DauTuan(ngayTuanDich).AddDays(-7);
                var kq = _pcSvc.SaoChepTuan(tuanTruoc, ngayTuanDich, maBP);
                TempData["Success"] = $"Sao chép tuần trước — {kq.TomTat}.";
                if (kq.ChiTiet.Count > 0)
                    TempData["Warning"] = string.Join(" | ", kq.ChiTiet.Take(6));
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngayTuanDich.ToString("yyyy-MM-dd"), maBP });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.PhanCa, true)]
        [ValidateAntiForgeryToken]
        public IActionResult HuyPhanCa(string maPC, DateTime ngayChon, string maBP = null)
        {
            try
            {
                _pcSvc.HuyPhanCa(maPC);
                TempData["Success"] = $"Đã hủy phân ca {maPC}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngayChon.ToString("yyyy-MM-dd"), maBP });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.PhanCa, true)]
        [ValidateAntiForgeryToken]
        public IActionResult XoaLichTuan(DateTime ngayChon, string maBP = null)
        {
            try
            {
                var kq = _pcSvc.XoaLichTuan(ngayChon, maBP);
                TempData["Success"] = $"Xóa lịch tuần — {kq.TomTat}.";
                if (kq.ChiTiet.Count > 0)
                    TempData["Warning"] = "Các ca giữ lại: " + string.Join(" | ", kq.ChiTiet.Take(5));
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { ngay = ngayChon.ToString("yyyy-MM-dd"), maBP });
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.PhanCa)]
        public IActionResult XuatLichTuan(DateTime? ngay = null, string maBP = null)
        {
            string html = _xsltSvc.XuatLichPhanCaTuanHtml(ngay ?? DateTime.Today, maBP);
            return Content(html, "text/html; charset=utf-8");
        }
    }
}
