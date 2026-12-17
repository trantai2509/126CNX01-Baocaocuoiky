using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Filters
{
    /// <summary>
    /// Bộ lọc kiểm tra đăng nhập, trạng thái tài khoản trực tiếp trong SQL Server
    /// và quyền Xem / Sửa của chức năng ở phía máy chủ cho mọi action.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public sealed class YeuCauQuyenAttribute : Attribute, IAsyncActionFilter
    {
        public string ChucNang { get; }
        public bool YeuCauSua { get; }

        public YeuCauQuyenAttribute(string chucNang, bool yeuCauSua = false)
        {
            ChucNang = chucNang;
            YeuCauSua = yeuCauSua;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var guard = context.HttpContext.RequestServices.GetRequiredService<WebPermissionGuard>();
            if (!guard.DaDangNhap)
            {
                context.Result = new ChallengeResult(CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }

            // Kiểm tra tài khoản hiện tại còn tồn tại & hoạt động trong SQL Server để tránh cookie cũ vượt quyền.
            var tkSvc = context.HttpContext.RequestServices.GetRequiredService<TaiKhoanWebService>();
            TaiKhoan dbAccount = tkSvc.LayTheoTenKhongKhoiLoi(guard.TenDangNhap);
            if (dbAccount == null || !dbAccount.HoatDong)
            {
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                context.Result = new RedirectToActionResult("DangNhap", "TaiKhoan", null);
                return;
            }

            bool coQuyen = YeuCauSua
                ? WebPermissionGuard.CoQuyenSua(dbAccount.VaiTro, ChucNang)
                : WebPermissionGuard.CoQuyenXem(dbAccount.VaiTro, ChucNang);

            if (!coQuyen)
            {
                context.HttpContext.Response.StatusCode = 403;
                var viewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary(
                    new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(),
                    context.ModelState)
                {
                    ["ChucNang"] = ChucNang,
                    ["TenChucNang"] = string.IsNullOrWhiteSpace(ChucNang) ? "này" : ChucNangWeb.TieuDe(ChucNang)
                };
                context.Result = new ViewResult
                {
                    ViewName = "~/Views/TaiKhoan/TuChoiTruyCap.cshtml",
                    StatusCode = 403,
                    ViewData = viewData
                };
                return;
            }

            await next();
        }
    }
}
