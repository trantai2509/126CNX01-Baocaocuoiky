using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class CaLamController : Controller
    {
        private readonly CaLamWebService _caSvc;

        public CaLamController(CaLamWebService caSvc)
        {
            _caSvc = caSvc;
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CaLam)]
        public IActionResult Index()
        {
            var ds = _caSvc.LayTatCa();
            var lyDo = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var c in ds) lyDo[c.MaCa] = _caSvc.KiemTraXoa(c.MaCa);
            return View(new CaLamIndexViewModel { DanhSachCaLam = ds, LyDoKhongXoa = lyDo });
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CaLam, true)]
        public IActionResult TaoMoi()
        {
            return View("Form", new CaLamFormViewModel
            {
                LaThemMoi = true,
                CaLam = new CaLam { MaCa = _caSvc.TaoMaMoi(), HeSoLuong = 1m, SoNguoiToiDa = 10, MauHienThi = "#0891B2" },
                GioBatDauText = "08:00",
                GioKetThucText = "16:00"
            });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaLam, true)]
        [ValidateAntiForgeryToken]
        public IActionResult TaoMoi(CaLamFormViewModel model) => Luu(model, true);

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.CaLam, true)]
        public IActionResult Sua(string id)
        {
            var ca = _caSvc.LayTheoMa(id);
            if (ca == null)
            {
                TempData["Error"] = $"Không tìm thấy ca làm {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View("Form", new CaLamFormViewModel
            {
                LaThemMoi = false,
                CaLam = ca,
                GioBatDauText = ca.GioBatDau.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
                GioKetThucText = ca.GioKetThuc.ToString(@"hh\:mm", CultureInfo.InvariantCulture)
            });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaLam, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Sua(CaLamFormViewModel model) => Luu(model, false);

        private IActionResult Luu(CaLamFormViewModel model, bool laThemMoi)
        {
            model.LaThemMoi = laThemMoi;
            try
            {
                if (!TimeSpan.TryParseExact(model.GioBatDauText?.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out var bd)
                    || !TimeSpan.TryParseExact(model.GioKetThucText?.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out var kt))
                    throw new BusinessException("Giờ bắt đầu và giờ kết thúc phải đúng định dạng HH:mm (ví dụ 22:00).");

                model.CaLam.GioBatDau = bd;
                model.CaLam.GioKetThuc = kt;
                if (laThemMoi) _caSvc.Them(model.CaLam);
                else _caSvc.CapNhat(model.CaLam);

                TempData["Success"] = $"Đã lưu ca làm {model.CaLam.MaCa} – {model.CaLam.TenCa}.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                foreach (string d in ex.Message.Split('\n')) ModelState.AddModelError("", d);
                return View("Form", model);
            }
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaLam, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Xoa(string id)
        {
            try
            {
                _caSvc.Xoa(id);
                TempData["Success"] = $"Đã xóa ca {id}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
