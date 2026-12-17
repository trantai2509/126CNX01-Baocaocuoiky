using System;
using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "QLNV.SenVang.WebAuth";
        options.Cookie.HttpOnly = true;
        options.LoginPath = "/TaiKhoan/DangNhap";
        options.AccessDeniedPath = "/TaiKhoan/TuChoiTruyCap";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Hạ tầng & Dịch vụ Web
builder.Services.AddSingleton<WebStoragePaths>();
builder.Services.AddSingleton<SqlConnectionFactory>();
builder.Services.AddSingleton<XmlMirrorService>();
builder.Services.AddSingleton<WebDatabaseInitializer>();

builder.Services.AddScoped<WebPermissionGuard>();
builder.Services.AddScoped<CauHinhWebService>();
builder.Services.AddScoped<TaiKhoanWebService>();
builder.Services.AddScoped<BoPhanWebService>();
builder.Services.AddScoped<NhanVienWebService>();
builder.Services.AddScoped<CaLamWebService>();
builder.Services.AddScoped<PhanCaWebService>();
builder.Services.AddScoped<ChamCongWebService>();
builder.Services.AddScoped<LuongWebService>();
builder.Services.AddScoped<ThongKeWebService>();
builder.Services.AddScoped<XsltReportWebService>();
builder.Services.AddScoped<CongCuXmlWebService>();
builder.Services.AddScoped<QuanTriWebService>();

var app = builder.Build();

// Khởi tạo App_Data (bản sao XML/Schemas/Reports) & 2 CSDL LocalDB riêng cho Web.
using (var scope = app.Services.CreateScope())
{
    var dbInit = scope.ServiceProvider.GetRequiredService<WebDatabaseInitializer>();
    dbInit.EnsureInitialized(false);
}

var enUs = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(enUs),
    SupportedCultures = new[] { enUs },
    SupportedUICultures = new[] { enUs }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
