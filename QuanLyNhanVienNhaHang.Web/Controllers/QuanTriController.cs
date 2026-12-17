using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    [YeuCauQuyen(ChucNangWeb.CaiDat)]
    public class QuanTriController : Controller
    {
        private readonly CauHinhWebService _chSvc;
        private readonly TaiKhoanWebService _tkSvc;
        private readonly NhanVienWebService _nvSvc;
        private readonly QuanTriWebService _qtSvc;
        private readonly WebStoragePaths _paths;
        private readonly WebPermissionGuard _guard;

        public QuanTriController(CauHinhWebService chSvc, TaiKhoanWebService tkSvc, NhanVienWebService nvSvc,
            QuanTriWebService qtSvc, WebStoragePaths paths, WebPermissionGuard guard)
        {
            _chSvc = chSvc;
            _tkSvc = tkSvc;
            _nvSvc = nvSvc;
            _qtSvc = qtSvc;
            _paths = paths;
            _guard = guard;
        }

        [HttpGet]
        public IActionResult Index(string tab = "cauhinh")
        {
            var vm = new QuanTriViewModel
            {
                Tab = string.IsNullOrWhiteSpace(tab) ? "cauhinh" : tab.ToLowerInvariant(),
                CauHinh = _chSvc.Lay(),
                DanhSachTaiKhoan = _tkSvc.LayTatCa(),
                DanhSachNhanVien = _nvSvc.LayTatCa(),
                DanhSachSaoLuu = _qtSvc.LayDanhSachSaoLuu(),
                TenDangNhapHienTai = _guard.TenDangNhap
            };
            return View(vm);
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult LuuCauHinh(CauHinh input)
        {
            try
            {
                var hienTai = _chSvc.Lay();
                input.DanhSachNgayLe = hienTai.DanhSachNgayLe;
                _chSvc.Luu(input);
                TempData["Success"] = "Đã lưu cấu hình quy định chấm công & lương vào SQL Server và đồng bộ CauHinh.xml.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "cauhinh" });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult ThemNgayLe(DateTime ngayLeMoiNgay, string ngayLeMoiTen)
        {
            try
            {
                _chSvc.ThemNgayLe(ngayLeMoiNgay, ngayLeMoiTen);
                TempData["Success"] = $"Đã thêm ngày lễ {ngayLeMoiNgay:dd/MM/yyyy} – {ngayLeMoiTen}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "cauhinh" });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult XoaNgayLe(DateTime ngay)
        {
            try
            {
                _chSvc.XoaNgayLe(ngay);
                TempData["Success"] = $"Đã xóa ngày lễ {ngay:dd/MM/yyyy}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "cauhinh" });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult ThemTaiKhoan(string tenDangNhap, string hoTen, VaiTro vaiTro, string maNV, string matKhau)
        {
            try
            {
                _tkSvc.Them(new TaiKhoan
                {
                    TenDangNhap = tenDangNhap,
                    HoTen = hoTen,
                    VaiTro = vaiTro,
                    MaNV = maNV,
                    HoatDong = true
                }, matKhau);
                TempData["Success"] = $"Đã tạo tài khoản {tenDangNhap} (vai trò {vaiTro.Ten()}).";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "taikhoan" });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult CapNhatTaiKhoan(string tenDangNhap, string hoTen, VaiTro vaiTro, string maNV, bool hoatDong)
        {
            try
            {
                _tkSvc.CapNhat(new TaiKhoan
                {
                    TenDangNhap = tenDangNhap,
                    HoTen = hoTen,
                    VaiTro = vaiTro,
                    MaNV = maNV,
                    HoatDong = hoatDong
                });
                TempData["Success"] = $"Đã cập nhật tài khoản {tenDangNhap}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "taikhoan" });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult DatLaiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            try
            {
                _tkSvc.DatLaiMatKhau(tenDangNhap, matKhauMoi);
                TempData["Success"] = $"Đã đặt lại mật khẩu cho tài khoản {tenDangNhap}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "taikhoan" });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult XoaTaiKhoan(string tenDangNhap)
        {
            try
            {
                _tkSvc.Xoa(tenDangNhap, _guard.TenDangNhap);
                TempData["Success"] = $"Đã xóa tài khoản {tenDangNhap}.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "taikhoan" });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult TaoSaoLuu()
        {
            string zipPath = _qtSvc.TaoBanSaoLuu();
            TempData["Success"] = $"Đã tạo gói sao lưu XML (.zip): {Path.GetFileName(zipPath)}.";
            return RedirectToAction(nameof(Index), new { tab = "saoluu" });
        }

        [HttpGet]
        public IActionResult TaiSaoLuu(string file)
        {
            string full = Path.GetFullPath(Path.Combine(_paths.SaoLuuDir, Path.GetFileName(file ?? "")));
            if (!System.IO.File.Exists(full)) return NotFound();
            return PhysicalFile(full, "application/zip", Path.GetFileName(full));
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult PhucHoiZip(IFormFile zipFile, string fileTrongKho = null)
        {
            try
            {
                if (zipFile != null && zipFile.Length > 0)
                {
                    using var st = zipFile.OpenReadStream();
                    _qtSvc.PhucHoiTuZip(st);
                }
                else if (!string.IsNullOrWhiteSpace(fileTrongKho))
                {
                    string path = Path.Combine(_paths.SaoLuuDir, Path.GetFileName(fileTrongKho));
                    if (!System.IO.File.Exists(path)) throw new BusinessException("Không tìm thấy file sao lưu đã chọn.");
                    using var st = System.IO.File.OpenRead(path);
                    _qtSvc.PhucHoiTuZip(st);
                }
                else
                {
                    throw new BusinessException("Vui lòng chọn tệp .zip cần phục hồi.");
                }
                TempData["Success"] = "Đã kiểm tra 8/8 file XSD + khóa ngoại và phục hồi dữ liệu thành công vào XML & SQL Server.";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "saoluu" });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.CaiDat, true)]
        [ValidateAntiForgeryToken]
        public IActionResult KhoiPhucDemo()
        {
            try
            {
                _qtSvc.KhoiPhucDuLieuDemo();
                TempData["Success"] = "Đã khôi phục toàn bộ dữ liệu demo bản Web từ nguồn mẫu gốc và nạp lại 2 CSDL SQL Server.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(Index), new { tab = "saoluu" });
        }
    }
}
