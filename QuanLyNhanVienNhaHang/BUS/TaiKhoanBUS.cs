using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Nghiệp vụ tài khoản: đăng nhập, đổi mật khẩu, quản lý tài khoản (băm PBKDF2-SHA256 + muối).</summary>
    public class TaiKhoanBUS
    {
        private static readonly Regex MauTenDangNhap = new Regex(@"^[a-z0-9_.]{3,30}$");
        private const int SoVongBam = 10000;
        private const int DoDaiBam = 32;

        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();

        /// <summary>Kiểm tra đăng nhập; thành công → cập nhật LanDangNhapCuoi và trả về tài khoản. Sai → BusinessException.</summary>
        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            string ten = ChuanTen(tenDangNhap);
            TaiKhoan tk = ten.Length == 0 ? null : _dal.LayTheoMa(ten);
            if (tk == null || !KiemTraMatKhau(matKhau ?? "", tk.Muoi, tk.MatKhauHash))
                throw new BusinessException("Tên đăng nhập hoặc mật khẩu không đúng.");
            if (!tk.HoatDong)
                throw new BusinessException("Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên.");

            tk.LanDangNhapCuoi = TienIchBUS.BayGio();
            _dal.CapNhat(tk);
            return tk;
        }

        /// <summary>Tất cả tài khoản, sắp theo vai trò rồi tên đăng nhập.</summary>
        public List<TaiKhoan> LayTatCa()
        {
            return _dal.LayTatCa().OrderBy(t => t.VaiTro).ThenBy(t => t.TenDangNhap, StringComparer.Ordinal).ToList();
        }

        public TaiKhoan LayTheoTen(string tenDangNhap)
        {
            return _dal.LayTheoMa(ChuanTen(tenDangNhap));
        }

        /// <summary>Danh sách lỗi (rỗng = hợp lệ). matKhau chỉ kiểm tra khi thêm mới.</summary>
        public List<string> KiemTra(TaiKhoan tk, bool laThemMoi, string matKhau)
        {
            var loi = new List<string>();
            if (tk == null)
            {
                loi.Add("Thiếu thông tin tài khoản.");
                return loi;
            }

            if (string.IsNullOrEmpty(tk.TenDangNhap) || !MauTenDangNhap.IsMatch(tk.TenDangNhap))
                loi.Add("Tên đăng nhập gồm 3–30 ký tự: chữ thường không dấu, chữ số, dấu chấm hoặc gạch dưới.");
            else if (laThemMoi && _dal.TonTai(tk.TenDangNhap))
                loi.Add("Tên đăng nhập " + tk.TenDangNhap + " đã tồn tại.");
            else if (!laThemMoi && !_dal.TonTai(tk.TenDangNhap))
                loi.Add("Không tìm thấy tài khoản " + tk.TenDangNhap + ".");

            if (!QuyTac.LaHoTenHopLe(tk.HoTen)) loi.Add("Họ tên chỉ gồm chữ cái và khoảng trắng, dài 2–50 ký tự.");
            if (!string.IsNullOrEmpty(tk.MaNV) && !new NhanVienDAL().TonTai(tk.MaNV))
                loi.Add("Nhân viên liên kết " + tk.MaNV + " không tồn tại.");
            if (laThemMoi) KiemTraMatKhauMoi(loi, matKhau);
            return loi;
        }

        public void Them(TaiKhoan tk, string matKhau)
        {
            PhienDangNhap.DamBaoQuanTri("tạo tài khoản mới");
            ChuanHoa(tk);
            TienIchBUS.NemNeuCoLoi(KiemTra(tk, true, matKhau));
            tk.Muoi = TaoMuoi();
            tk.MatKhauHash = BamMatKhau(matKhau, tk.Muoi);
            tk.LanDangNhapCuoi = null;
            _dal.Them(tk);
        }

        /// <summary>Cập nhật họ tên, vai trò, trạng thái, mã NV (không đổi mật khẩu).</summary>
        public void CapNhat(TaiKhoan tk)
        {
            PhienDangNhap.DamBaoQuanTri("cập nhật tài khoản");
            ChuanHoa(tk);
            TienIchBUS.NemNeuCoLoi(KiemTra(tk, false, null));
            TaiKhoan cu = _dal.LayTheoMa(tk.TenDangNhap);
            bool conQuanTri = tk.VaiTro == VaiTro.QuanTri && tk.HoatDong;
            if (!conQuanTri && LaQuanTriHoatDong(cu) && SoQuanTriHoatDong() <= 1)
                throw new BusinessException("Phải còn ít nhất một tài khoản Quản trị đang hoạt động.");

            tk.MatKhauHash = cu.MatKhauHash;
            tk.Muoi = cu.Muoi;
            tk.LanDangNhapCuoi = cu.LanDangNhapCuoi;
            _dal.CapNhat(tk);
        }

        /// <summary>Xóa tài khoản (không được tự xóa mình, không được xóa quản trị viên cuối cùng).</summary>
        public void Xoa(string tenDangNhap, string nguoiThucHien)
        {
            PhienDangNhap.DamBaoQuanTri("xóa tài khoản");
            string ten = ChuanTen(tenDangNhap);
            TaiKhoan tk = _dal.LayTheoMa(ten);
            if (tk == null) throw new BusinessException("Không tìm thấy tài khoản " + tenDangNhap + ".");
            if (ten == ChuanTen(nguoiThucHien)) throw new BusinessException("Không thể xóa tài khoản đang đăng nhập.");
            if (LaQuanTriHoatDong(tk) && SoQuanTriHoatDong() <= 1)
                throw new BusinessException("Phải còn ít nhất một tài khoản Quản trị đang hoạt động.");
            _dal.Xoa(ten);
        }

        public void DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            string ten = ChuanTen(tenDangNhap);
            if (PhienDangNhap.DaDangNhap && !PhienDangNhap.LaQuanTri
                && !string.Equals(ChuanTen(PhienDangNhap.TenDangNhap), ten, StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Bạn chỉ được đổi mật khẩu của chính tài khoản đang đăng nhập.");
            TaiKhoan tk = _dal.LayTheoMa(ten);
            if (tk == null) throw new BusinessException("Không tìm thấy tài khoản " + tenDangNhap + ".");
            if (!KiemTraMatKhau(matKhauCu ?? "", tk.Muoi, tk.MatKhauHash))
                throw new BusinessException("Mật khẩu hiện tại không đúng.");

            var loi = new List<string>();
            KiemTraMatKhauMoi(loi, matKhauMoi);
            if (loi.Count == 0 && matKhauMoi == matKhauCu) loi.Add("Mật khẩu mới phải khác mật khẩu hiện tại.");
            TienIchBUS.NemNeuCoLoi(loi);

            tk.Muoi = TaoMuoi();
            tk.MatKhauHash = BamMatKhau(matKhauMoi, tk.Muoi);
            _dal.CapNhat(tk);
        }

        /// <summary>Quản trị viên đặt lại mật khẩu cho tài khoản khác.</summary>
        public void DatLaiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            PhienDangNhap.DamBaoQuanTri("đặt lại mật khẩu cho tài khoản khác");
            TaiKhoan tk = _dal.LayTheoMa(ChuanTen(tenDangNhap));
            if (tk == null) throw new BusinessException("Không tìm thấy tài khoản " + tenDangNhap + ".");
            var loi = new List<string>();
            KiemTraMatKhauMoi(loi, matKhauMoi);
            TienIchBUS.NemNeuCoLoi(loi);

            tk.Muoi = TaoMuoi();
            tk.MatKhauHash = BamMatKhau(matKhauMoi, tk.Muoi);
            _dal.CapNhat(tk);
        }

        /// <summary>Nếu chưa có tài khoản nào: tạo admin/admin123, quanly/quanly123, ketoan/ketoan123.</summary>
        public void DamBaoTaiKhoanMacDinh()
        {
            if (_dal.Dem() > 0) return;
            var ds = new List<TaiKhoan>
            {
                TaoMoi("admin", "Quản Trị Viên", VaiTro.QuanTri, "admin123"),
                TaoMoi("quanly", "Quản Lý Ca", VaiTro.QuanLy, "quanly123"),
                TaoMoi("ketoan", "Kế Toán Viên", VaiTro.KeToan, "ketoan123")
            };
            _dal.ThemNhieu(ds);
        }

        /// <summary>Muối ngẫu nhiên 16 byte (RNGCryptoServiceProvider), dạng Base64.</summary>
        public static string TaoMuoi()
        {
            var muoi = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(muoi);
            }
            return Convert.ToBase64String(muoi);
        }

        /// <summary>Băm PBKDF2-SHA256, 10.000 vòng, 32 byte, dạng Base64.</summary>
        public static string BamMatKhau(string matKhau, string muoi)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(matKhau ?? "", Convert.FromBase64String(muoi), SoVongBam, HashAlgorithmName.SHA256))
            {
                return Convert.ToBase64String(pbkdf2.GetBytes(DoDaiBam));
            }
        }

        /// <summary>So khớp mật khẩu (so sánh thời gian hằng để tránh tấn công đo thời gian).</summary>
        public static bool KiemTraMatKhau(string matKhau, string muoi, string matKhauHash)
        {
            try
            {
                byte[] ky = Convert.FromBase64String(matKhauHash ?? "");
                byte[] tinh = Convert.FromBase64String(BamMatKhau(matKhau, muoi));
                if (ky.Length != tinh.Length) return false;
                int khac = 0;
                for (int i = 0; i < ky.Length; i++) khac |= ky[i] ^ tinh[i];
                return khac == 0;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        // ======================================================================

        private static TaiKhoan TaoMoi(string ten, string hoTen, VaiTro vaiTro, string matKhau)
        {
            string muoi = TaoMuoi();
            return new TaiKhoan
            {
                TenDangNhap = ten,
                HoTen = hoTen,
                VaiTro = vaiTro,
                HoatDong = true,
                Muoi = muoi,
                MatKhauHash = BamMatKhau(matKhau, muoi)
            };
        }

        private static void KiemTraMatKhauMoi(List<string> loi, string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6 || matKhau.Length > 50)
                loi.Add("Mật khẩu phải dài từ 6 đến 50 ký tự.");
        }

        private int SoQuanTriHoatDong()
        {
            return _dal.LayTatCa().Count(LaQuanTriHoatDong);
        }

        private static bool LaQuanTriHoatDong(TaiKhoan tk)
        {
            return tk != null && tk.VaiTro == VaiTro.QuanTri && tk.HoatDong;
        }

        private static string ChuanTen(string ten)
        {
            return (ten ?? "").Trim().ToLowerInvariant();
        }

        private static void ChuanHoa(TaiKhoan tk)
        {
            if (tk == null) throw new ArgumentNullException("tk");
            tk.TenDangNhap = ChuanTen(tk.TenDangNhap);
            tk.HoTen = QuyTac.ChuanHoaHoTen(tk.HoTen);
            tk.MaNV = string.IsNullOrWhiteSpace(tk.MaNV) ? null : tk.MaNV.Trim().ToUpperInvariant();
        }
    }
}
