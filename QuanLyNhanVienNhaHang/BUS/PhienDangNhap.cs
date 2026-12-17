using System;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Mã các chức năng (màn hình) của hệ thống — dùng cho điều hướng và phân quyền.</summary>
    public static class ChucNang
    {
        public const string TongQuan = "TongQuan";
        public const string NhanVien = "NhanVien";
        public const string BoPhan = "BoPhan";
        public const string CaLam = "CaLam";
        public const string PhanCa = "PhanCa";
        public const string ChamCong = "ChamCong";
        public const string Luong = "Luong";
        public const string ThongKe = "ThongKe";
        public const string CongCuXml = "CongCuXml";
        public const string CaiDat = "CaiDat";

        /// <summary>Thứ tự trên thanh menu, bám theo luồng: Nhân viên → Phân ca → Chấm công → Lương → Thống kê → XML.</summary>
        public static readonly string[] TatCa =
        {
            TongQuan, NhanVien, BoPhan, CaLam, PhanCa, ChamCong, Luong, ThongKe, CongCuXml, CaiDat
        };

        public static string TieuDe(string chucNang)
        {
            switch (chucNang)
            {
                case TongQuan: return "Tổng quan";
                case NhanVien: return "Nhân viên";
                case BoPhan: return "Bộ phận";
                case CaLam: return "Ca làm việc";
                case PhanCa: return "Phân ca";
                case ChamCong: return "Chấm công";
                case Luong: return "Bảng lương";
                case ThongKe: return "Thống kê";
                case CongCuXml: return "Công cụ XML";
                case CaiDat: return "Cài đặt";
                default: return chucNang;
            }
        }
    }

    /// <summary>Phiên làm việc của người dùng đang đăng nhập + ma trận phân quyền theo vai trò.</summary>
    public static class PhienDangNhap
    {
        public static TaiKhoan TaiKhoan { get; private set; }
        public static DateTime ThoiDiemDangNhap { get; private set; }

        public static bool DaDangNhap
        {
            get { return TaiKhoan != null; }
        }

        public static string TenDangNhap
        {
            get { return TaiKhoan == null ? "" : TaiKhoan.TenDangNhap; }
        }

        public static bool LaQuanTri
        {
            get { return TaiKhoan != null && TaiKhoan.VaiTro == VaiTro.QuanTri; }
        }

        public static void BatDau(TaiKhoan taiKhoan)
        {
            if (taiKhoan == null) throw new ArgumentNullException("taiKhoan");
            TaiKhoan = taiKhoan;
            ThoiDiemDangNhap = DateTime.Now;
        }

        public static void KetThuc()
        {
            TaiKhoan = null;
        }

        /// <summary>Người dùng hiện tại có được mở chức năng này không.</summary>
        public static bool CoQuyen(string chucNang)
        {
            return DaDangNhap && CoQuyen(TaiKhoan.VaiTro, chucNang);
        }

        /// <summary>Người dùng hiện tại có được thêm/sửa/xóa dữ liệu trong chức năng này không.</summary>
        public static bool CoQuyenSua(string chucNang)
        {
            return DaDangNhap && CoQuyenSua(TaiKhoan.VaiTro, chucNang);
        }

        /// <summary>
        /// Ma trận phân quyền xem:
        /// Quản trị — tất cả; Quản lý — mọi chức năng trừ Bảng lương và Cài đặt;
        /// Kế toán — Tổng quan, Chấm công (chỉ xem), Bảng lương, Thống kê.
        /// </summary>
        public static bool CoQuyen(VaiTro vaiTro, string chucNang)
        {
            switch (vaiTro)
            {
                case VaiTro.QuanTri:
                    return true;
                case VaiTro.QuanLy:
                    return chucNang != ChucNang.Luong && chucNang != ChucNang.CaiDat;
                default:
                    return chucNang == ChucNang.TongQuan || chucNang == ChucNang.ChamCong
                           || chucNang == ChucNang.Luong || chucNang == ChucNang.ThongKe;
            }
        }

        /// <summary>Quyền sửa: như quyền xem, riêng Kế toán chỉ xem Chấm công.</summary>
        public static bool CoQuyenSua(VaiTro vaiTro, string chucNang)
        {
            if (!CoQuyen(vaiTro, chucNang)) return false;
            if (vaiTro == VaiTro.KeToan && chucNang == ChucNang.ChamCong) return false;
            return true;
        }

        /// <summary>
        /// Kiểm tra quyền xem ở tầng BUS khi đã có phiên đăng nhập; ném BusinessException nếu bị từ chối.
        /// </summary>
        public static void DamBaoQuyenXem(string chucNang)
        {
            if (DaDangNhap && !CoQuyen(chucNang))
                throw new BusinessException("Bạn không có quyền truy cập chức năng \"" + ChucNang.TieuDe(chucNang) + "\".");
        }

        /// <summary>
        /// Kiểm tra quyền ghi/thay đổi dữ liệu ở tầng BUS khi đã có phiên đăng nhập; ném BusinessException nếu bị từ chối.
        /// </summary>
        public static void DamBaoQuyenSua(string chucNang)
        {
            if (DaDangNhap && !CoQuyenSua(chucNang))
                throw new BusinessException("Vai trò " + TaiKhoan.VaiTro.Ten() + " không có quyền thay đổi dữ liệu trong \""
                                            + ChucNang.TieuDe(chucNang) + "\".");
        }

        /// <summary>
        /// Yêu cầu vai trò Quản trị khi đã có phiên đăng nhập; ném BusinessException nếu không phải Quản trị.
        /// </summary>
        public static void DamBaoQuanTri(string hanhDong = "thực hiện thao tác quản trị này")
        {
            if (DaDangNhap && !LaQuanTri)
                throw new BusinessException("Chỉ Quản trị viên mới được phép " + hanhDong + ".");
        }
    }
}
