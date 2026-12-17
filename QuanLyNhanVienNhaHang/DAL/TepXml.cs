using System.IO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Danh mục các file dữ liệu XML của hệ thống, phần tử gốc và lược đồ XSD tương ứng.
    /// Mỗi file Data\X.xml được kiểm tra bằng lược đồ Schemas\X.xsd.
    /// </summary>
    public static class TepXml
    {
        public const string NhanVien = "NhanVien.xml";
        public const string BoPhan = "BoPhan.xml";
        public const string CaLam = "CaLam.xml";
        public const string PhanCa = "PhanCa.xml";
        public const string ChamCong = "ChamCong.xml";
        public const string Luong = "Luong.xml";
        public const string TaiKhoan = "TaiKhoan.xml";
        public const string CauHinh = "CauHinh.xml";

        /// <summary>Tất cả file dữ liệu, theo thứ tự của luồng nghiệp vụ.</summary>
        public static readonly string[] TatCa =
        {
            NhanVien, BoPhan, CaLam, PhanCa, ChamCong, Luong, TaiKhoan, CauHinh
        };

        /// <summary>Tên phần tử gốc của file.</summary>
        public static string PhanTuGoc(string tenFile)
        {
            switch (tenFile)
            {
                case NhanVien: return "DanhSachNhanVien";
                case BoPhan: return "DanhSachBoPhan";
                case CaLam: return "DanhSachCaLam";
                case PhanCa: return "DanhSachPhanCa";
                case ChamCong: return "DanhSachChamCong";
                case Luong: return "DanhSachBangLuong";
                case TaiKhoan: return "DanhSachTaiKhoan";
                case CauHinh: return "CauHinh";
                default: throw new XmlDataException("Không có file dữ liệu tên " + tenFile);
            }
        }

        /// <summary>Tên phần tử bản ghi chính trong file (dùng để đếm số bản ghi).</summary>
        public static string PhanTuBanGhi(string tenFile)
        {
            switch (tenFile)
            {
                case NhanVien: return "NhanVien";
                case BoPhan: return "BoPhan";
                case CaLam: return "CaLam";
                case PhanCa: return "PhanCa";
                case ChamCong: return "ChamCong";
                case Luong: return "BangLuong";
                case TaiKhoan: return "TaiKhoan";
                default: return null;
            }
        }

        /// <summary>Tên file lược đồ: NhanVien.xml → NhanVien.xsd.</summary>
        public static string TenSchema(string tenFile)
        {
            return Path.ChangeExtension(tenFile, ".xsd");
        }

        public static string MoTa(string tenFile)
        {
            switch (tenFile)
            {
                case NhanVien: return "Hồ sơ nhân viên";
                case BoPhan: return "Bộ phận (phục vụ, bếp, thu ngân...)";
                case CaLam: return "Danh mục ca làm việc";
                case PhanCa: return "Lịch phân ca nhân viên";
                case ChamCong: return "Dữ liệu chấm công (giờ vào/ra)";
                case Luong: return "Bảng lương theo tháng";
                case TaiKhoan: return "Tài khoản đăng nhập";
                case CauHinh: return "Cấu hình và quy định";
                default: return "";
            }
        }

        /// <summary>File dạng danh sách (rỗng vẫn hợp lệ). CauHinh.xml không phải dạng danh sách.</summary>
        public static bool LaDanhSach(string tenFile)
        {
            return tenFile != CauHinh;
        }
    }
}
