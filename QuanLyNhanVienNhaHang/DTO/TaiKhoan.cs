using System;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>
    /// Tài khoản đăng nhập — tương ứng &lt;TaiKhoan TenDangNhap=".."&gt; trong TaiKhoan.xml.
    /// Mật khẩu không lưu dạng rõ mà lưu chuỗi băm PBKDF2-SHA256 kèm muối ngẫu nhiên.
    /// </summary>
    public class TaiKhoan
    {
        public TaiKhoan()
        {
            VaiTro = VaiTro.QuanLy;
            HoatDong = true;
        }

        /// <summary>Tên đăng nhập (khóa chính): chữ thường, số, dấu chấm, gạch dưới; 3–30 ký tự.</summary>
        public string TenDangNhap { get; set; }

        public string HoTen { get; set; }
        public VaiTro VaiTro { get; set; }

        /// <summary>Chuỗi băm mật khẩu (Base64).</summary>
        public string MatKhauHash { get; set; }

        /// <summary>Muối ngẫu nhiên (Base64).</summary>
        public string Muoi { get; set; }

        /// <summary>false = tài khoản bị khóa, không được đăng nhập.</summary>
        public bool HoatDong { get; set; }

        /// <summary>Liên kết tới nhân viên (không bắt buộc).</summary>
        public string MaNV { get; set; }

        public DateTime? LanDangNhapCuoi { get; set; }

        public string TenVaiTro { get { return VaiTro.Ten(); } }
        public string TenTrangThai { get { return HoatDong ? "Hoạt động" : "Đã khóa"; } }

        public TaiKhoan SaoChep()
        {
            return (TaiKhoan)MemberwiseClone();
        }
    }
}
