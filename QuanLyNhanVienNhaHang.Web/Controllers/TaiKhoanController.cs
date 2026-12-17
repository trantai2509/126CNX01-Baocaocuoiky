using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly TaiKhoanWebService _taiKhoanSvc;
        private readonly WebPermissionGuard _guard;

        public TaiKhoanController(TaiKhoanWebService taiKhoanSvc, WebPermissionGuard guard)
        {
            _taiKhoanSvc = taiKhoanSvc;
            _guard = guard;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult DangNhap(string returnUrl = null)
        {
            if (_guard.DaDangNhap)
                return RedirectToAction("Index", "Home");
            return View(new DangNhapViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                TaiKhoan tk = _taiKhoanSvc.DangNhap(model.TenDangNhap, model.MatKhau);
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, tk.TenDangNhap),
                    new Claim("HoTen", tk.HoTen ?? tk.TenDangNhap),
                    new Claim(ClaimTypes.Role, tk.VaiTro.ToString())
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(identity),
                    new AuthenticationProperties { IsPersistent = false });

                if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);
                return RedirectToAction("Index", "Home");
            }
            catch (BusinessException ex)
            {
                model.ThongBaoLoi = ex.Message;
                return View(model);
            }
            catch (Exception ex)
            {
                HttpContext.RequestServices.GetRequiredService<ILogger<TaiKhoanController>>().LogError(ex, "Đăng nhập thất bại do lỗi hệ thống.");
                model.ThongBaoLoi = "Dịch vụ đăng nhập tạm thời gián đoạn. Vui lòng thử lại sau.";
                return View(model);
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(DangNhap));
        }

        [HttpGet]
        [Authorize]
        public IActionResult DoiMatKhau()
        {
            return View(new DoiMatKhauViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult DoiMatKhau(DoiMatKhauViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            if (model.MatKhauMoi != model.XacNhanMatKhauMoi)
            {
                ModelState.AddModelError(nameof(model.XacNhanMatKhauMoi), "Mật khẩu xác nhận không khớp.");
                return View(model);
            }

            try
            {
                _taiKhoanSvc.DoiMatKhau(_guard.TenDangNhap, model.MatKhauCu, model.MatKhauMoi);
                TempData["Success"] = "Đã đổi mật khẩu thành công.";
                return RedirectToAction("Index", "Home");
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult TuChoiTruyCap(string chucNang = null)
        {
            Response.StatusCode = 403;
            ViewBag.ChucNang = chucNang;
            ViewBag.TenChucNang = string.IsNullOrWhiteSpace(chucNang) ? "này" : ChucNangWeb.TieuDe(chucNang);
            return View();
        }
    }
}
