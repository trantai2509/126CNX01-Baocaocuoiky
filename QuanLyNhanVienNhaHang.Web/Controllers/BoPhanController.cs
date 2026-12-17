using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class BoPhanController : Controller
    {
        private readonly BoPhanWebService _bpSvc;
        private readonly NhanVienWebService _nvSvc;

        public BoPhanController(BoPhanWebService bpSvc, NhanVienWebService nvSvc)
        {
            _bpSvc = bpSvc;
            _nvSvc = nvSvc;
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.BoPhan)]
        public IActionResult Index()
        {
            var ds = _bpSvc.LayTatCa();
            var lyDo = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var bp in ds)
                lyDo[bp.MaBP] = _bpSvc.KiemTraXoa(bp.MaBP);
            return View(new BoPhanIndexViewModel { DanhSachBoPhan = ds, LyDoKhongXoa = lyDo });
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.BoPhan, true)]
        public IActionResult TaoMoi()
        {
            return View("Form", new BoPhanFormViewModel
            {
                LaThemMoi = true,
                BoPhan = new BoPhan { MaBP = _bpSvc.TaoMaMoi() }
            });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.BoPhan, true)]
        [ValidateAntiForgeryToken]
        public IActionResult TaoMoi(BoPhanFormViewModel model)
        {
            model.LaThemMoi = true;
            try
            {
                _bpSvc.Them(model.BoPhan);
                TempData["Success"] = $"Đã thêm bộ phận {model.BoPhan.MaBP} – {model.BoPhan.TenBoPhan}.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                foreach (string d in ex.Message.Split('\n')) ModelState.AddModelError("", d);
                return View("Form", model);
            }
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.BoPhan, true)]
        public IActionResult Sua(string id)
        {
            var bp = _bpSvc.LayTheoMa(id);
            if (bp == null)
            {
                TempData["Error"] = $"Không tìm thấy bộ phận {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View("Form", new BoPhanFormViewModel
            {
                LaThemMoi = false,
                BoPhan = bp,
                NhanVienThuocBoPhan = _nvSvc.TimKiem(null, bp.MaBP, TrangThaiNhanVien.DangLam)
            });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.BoPhan, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Sua(BoPhanFormViewModel model)
        {
            model.LaThemMoi = false;
            model.NhanVienThuocBoPhan = _nvSvc.TimKiem(null, model.BoPhan?.MaBP, TrangThaiNhanVien.DangLam);
            try
            {
                _bpSvc.CapNhat(model.BoPhan);
                TempData["Success"] = $"Đã cập nhật bộ phận {model.BoPhan.MaBP} – {model.BoPhan.TenBoPhan}.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                foreach (string d in ex.Message.Split('\n')) ModelState.AddModelError("", d);
                return View("Form", model);
            }
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.BoPhan, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Xoa(string id)
        {
            try
            {
                _bpSvc.Xoa(id);
                TempData["Success"] = $"Đã xóa bộ phận {id}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
