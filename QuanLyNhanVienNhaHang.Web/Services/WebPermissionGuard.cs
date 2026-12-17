using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    /// <summary>
    /// Ma trận phân quyền theo phiên HTTP độc lập cho ứng dụng Web, đối chiếu 1-1 với PhienDangNhap.cs của WinForms:
    /// - QuanTri: toàn quyền + duy nhất được Mở khóa bảng lương & Quản trị hệ thống.
    /// - QuanLy: Nhân sự, Ca làm, Phân ca, Chấm công, Thống kê (công cụ dữ liệu dành riêng cho Quản trị).
    /// - KeToan: Tổng quan, Chấm công (CHỈ XEM, cấm sửa/xóa), Bảng lương (trừ mở khóa), Thống kê (CẤM Nhân sự/Ca/XML/Quản trị).
    /// </summary>
    public class WebPermissionGuard
    {
        private readonly IHttpContextAccessor _http;

        public WebPermissionGuard(IHttpContextAccessor http)
        {
            _http = http;
        }

        public ClaimsPrincipal User => _http.HttpContext?.User;

        public bool DaDangNhap => User?.Identity?.IsAuthenticated == true;

        public string TenDangNhap => User?.FindFirstValue(ClaimTypes.Name) ?? "";

        public string HoTen => User?.FindFirstValue("HoTen") ?? TenDangNhap;

        public VaiTro? VaiTroHienTai
        {
            get
            {
                string raw = User?.FindFirstValue(ClaimTypes.Role);
                if (Enum.TryParse<VaiTro>(raw, true, out var vt))
                    return vt;
                return null;
            }
        }

        public bool LaQuanTri => DaDangNhap && VaiTroHienTai == VaiTro.QuanTri;

        public bool CoQuyenXem(string chucNang)
        {
            var vt = VaiTroHienTai;
            return DaDangNhap && vt.HasValue && CoQuyenXem(vt.Value, chucNang);
        }

        public bool CoQuyenSua(string chucNang)
        {
            var vt = VaiTroHienTai;
            return DaDangNhap && vt.HasValue && CoQuyenSua(vt.Value, chucNang);
        }

        public static bool CoQuyenXem(VaiTro vaiTro, string chucNang)
        {
            return vaiTro switch
            {
                VaiTro.QuanTri => true,
                VaiTro.QuanLy => chucNang != ChucNangWeb.CongCuXml && chucNang != ChucNangWeb.Luong && chucNang != ChucNangWeb.CaiDat,
                _ => chucNang == ChucNangWeb.TongQuan
                     || chucNang == ChucNangWeb.ChamCong
                     || chucNang == ChucNangWeb.Luong
                     || chucNang == ChucNangWeb.ThongKe
            };
        }

        public static bool CoQuyenSua(VaiTro vaiTro, string chucNang)
        {
            if (!CoQuyenXem(vaiTro, chucNang)) return false;
            if (vaiTro == VaiTro.KeToan && chucNang == ChucNangWeb.ChamCong) return false;
            return true;
        }

        public void DamBaoQuyenXem(string chucNang)
        {
            if (!CoQuyenXem(chucNang))
                throw new BusinessException($"Bạn không có quyền truy cập chức năng \"{ChucNangWeb.TieuDe(chucNang)}\".");
        }

        public void DamBaoQuyenSua(string chucNang)
        {
            if (!CoQuyenSua(chucNang))
                throw new BusinessException($"Vai trò {VaiTroHienTai?.Ten() ?? "Khách"} không có quyền thay đổi dữ liệu trong \"{ChucNangWeb.TieuDe(chucNang)}\".");
        }

        public void DamBaoQuanTri(string hanhDong = "thực hiện thao tác quản trị này")
        {
            if (!LaQuanTri)
                throw new BusinessException("Chỉ Quản trị viên mới được phép " + hanhDong + ".");
        }
    }
}
