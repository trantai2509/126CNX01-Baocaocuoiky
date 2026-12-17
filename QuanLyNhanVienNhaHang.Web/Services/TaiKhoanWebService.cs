using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class TaiKhoanWebService
    {
        private static readonly Regex MauTenDangNhap = new Regex(@"^[a-z0-9_.]{3,30}$", RegexOptions.Compiled);
        private const int SoVongBam = 10000;
        private const int DoDaiBam = 32;

        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly WebPermissionGuard _guard;

        public TaiKhoanWebService(SqlConnectionFactory factory, XmlMirrorService mirror, WebPermissionGuard guard)
        {
            _factory = factory;
            _mirror = mirror;
            _guard = guard;
        }

        public TaiKhoan DangNhap(string tenDangNhap, string matKhau)
        {
            string ten = ChuanTen(tenDangNhap);
            TaiKhoan tk = ten.Length == 0 ? null : LayTheoTenKhongKhoiLoi(ten);
            if (tk == null || !KiemTraMatKhau(matKhau ?? "", tk.Muoi, tk.MatKhauHash))
                throw new BusinessException("Tên đăng nhập hoặc mật khẩu không đúng.");
            if (!tk.HoatDong)
                throw new BusinessException("Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên.");

            DateTime now = DateTime.Now;
            tk.LanDangNhapCuoi = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("UPDATE dbo.TaiKhoan SET LanDangNhapCuoi = @T WHERE TenDangNhap = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@T", tk.LanDangNhapCuoi.Value);
                cmd.Parameters.AddWithValue("@Id", tk.TenDangNhap);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoTaiKhoanRaXml();
            return tk;
        }

        public TaiKhoan LayTheoTenKhongKhoiLoi(string tenDangNhap)
        {
            string ten = ChuanTen(tenDangNhap);
            if (ten.Length == 0) return null;
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT TenDangNhap, HoTen, VaiTro, MatKhauHash, Muoi, HoatDong, MaNV, LanDangNhapCuoi
FROM dbo.TaiKhoan WHERE TenDangNhap = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", ten);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return Map(r);
        }

        public List<TaiKhoan> LayTatCa()
        {
            var ds = new List<TaiKhoan>();
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT TenDangNhap, HoTen, VaiTro, MatKhauHash, Muoi, HoatDong, MaNV, LanDangNhapCuoi FROM dbo.TaiKhoan", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) ds.Add(Map(r));
            return ds.OrderBy(t => t.VaiTro).ThenBy(t => t.TenDangNhap, StringComparer.Ordinal).ToList();
        }

        public void Them(TaiKhoan tk, string matKhau)
        {
            _guard.DamBaoQuanTri("tạo tài khoản mới");
            if (tk == null) throw new ArgumentNullException(nameof(tk));
            ChuanHoa(tk);
            var loi = KiemTra(tk, true, matKhau);
            WebHelpers.NemNeuCoLoi(loi);

            tk.Muoi = TaoMuoi();
            tk.MatKhauHash = BamMatKhau(matKhau, tk.Muoi);
            tk.LanDangNhapCuoi = null;

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand(@"
INSERT INTO dbo.TaiKhoan (TenDangNhap, HoTen, VaiTro, MatKhauHash, Muoi, HoatDong, MaNV, LanDangNhapCuoi)
VALUES (@Ten, @HoTen, @VaiTro, @Hash, @Muoi, @HoatDong, @MaNV, NULL)", conn))
            {
                cmd.Parameters.AddWithValue("@Ten", tk.TenDangNhap);
                cmd.Parameters.AddWithValue("@HoTen", tk.HoTen);
                cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro.ToString());
                cmd.Parameters.AddWithValue("@Hash", tk.MatKhauHash);
                cmd.Parameters.AddWithValue("@Muoi", tk.Muoi);
                cmd.Parameters.AddWithValue("@HoatDong", tk.HoatDong);
                cmd.Parameters.AddWithValue("@MaNV", WebHelpers.DbVal(tk.MaNV));
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoTaiKhoanRaXml();
        }

        public void CapNhat(TaiKhoan tk)
        {
            _guard.DamBaoQuanTri("cập nhật tài khoản");
            if (tk == null) throw new ArgumentNullException(nameof(tk));
            ChuanHoa(tk);
            WebHelpers.NemNeuCoLoi(KiemTra(tk, false, null));

            var ds = LayTatCa();
            var cu = ds.First(t => t.TenDangNhap == tk.TenDangNhap);
            bool conQuanTri = tk.VaiTro == VaiTro.QuanTri && tk.HoatDong;
            if (!conQuanTri && LaQuanTriHoatDong(cu) && ds.Count(LaQuanTriHoatDong) <= 1)
                throw new BusinessException("Phải còn ít nhất một tài khoản Quản trị đang hoạt động.");

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand(@"
UPDATE dbo.TaiKhoan SET HoTen = @HoTen, VaiTro = @VaiTro, HoatDong = @HoatDong, MaNV = @MaNV
WHERE TenDangNhap = @Ten", conn))
            {
                cmd.Parameters.AddWithValue("@Ten", tk.TenDangNhap);
                cmd.Parameters.AddWithValue("@HoTen", tk.HoTen);
                cmd.Parameters.AddWithValue("@VaiTro", tk.VaiTro.ToString());
                cmd.Parameters.AddWithValue("@HoatDong", tk.HoatDong);
                cmd.Parameters.AddWithValue("@MaNV", WebHelpers.DbVal(tk.MaNV));
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoTaiKhoanRaXml();
        }

        public void Xoa(string tenDangNhap, string nguoiThucHien)
        {
            _guard.DamBaoQuanTri("xóa tài khoản");
            string ten = ChuanTen(tenDangNhap);
            var ds = LayTatCa();
            var tk = ds.FirstOrDefault(t => t.TenDangNhap == ten);
            if (tk == null) throw new BusinessException("Không tìm thấy tài khoản " + tenDangNhap + ".");
            if (ten == ChuanTen(nguoiThucHien)) throw new BusinessException("Không thể xóa tài khoản đang đăng nhập.");
            if (LaQuanTriHoatDong(tk) && ds.Count(LaQuanTriHoatDong) <= 1)
                throw new BusinessException("Phải còn ít nhất một tài khoản Quản trị đang hoạt động.");

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("DELETE FROM dbo.TaiKhoan WHERE TenDangNhap = @Ten", conn))
            {
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoTaiKhoanRaXml();
        }

        public void DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            string ten = ChuanTen(tenDangNhap);
            if (_guard.DaDangNhap && !_guard.LaQuanTri && !string.Equals(ChuanTen(_guard.TenDangNhap), ten, StringComparison.OrdinalIgnoreCase))
                throw new BusinessException("Bạn chỉ được đổi mật khẩu của chính tài khoản đang đăng nhập.");

            TaiKhoan tk = LayTheoTenKhongKhoiLoi(ten);
            if (tk == null) throw new BusinessException("Không tìm thấy tài khoản " + tenDangNhap + ".");
            if (!KiemTraMatKhau(matKhauCu ?? "", tk.Muoi, tk.MatKhauHash))
                throw new BusinessException("Mật khẩu hiện tại không đúng.");

            var loi = new List<string>();
            KiemTraMatKhauMoi(loi, matKhauMoi);
            if (loi.Count == 0 && matKhauMoi == matKhauCu)
                loi.Add("Mật khẩu mới phải khác mật khẩu hiện tại.");
            WebHelpers.NemNeuCoLoi(loi);

            string muoi = TaoMuoi();
            string hash = BamMatKhau(matKhauMoi, muoi);
            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("UPDATE dbo.TaiKhoan SET Muoi = @Muoi, MatKhauHash = @Hash WHERE TenDangNhap = @Ten", conn))
            {
                cmd.Parameters.AddWithValue("@Muoi", muoi);
                cmd.Parameters.AddWithValue("@Hash", hash);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoTaiKhoanRaXml();
        }

        public void DatLaiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            _guard.DamBaoQuanTri("đặt lại mật khẩu cho tài khoản khác");
            string ten = ChuanTen(tenDangNhap);
            TaiKhoan tk = LayTheoTenKhongKhoiLoi(ten);
            if (tk == null) throw new BusinessException("Không tìm thấy tài khoản " + tenDangNhap + ".");

            var loi = new List<string>();
            KiemTraMatKhauMoi(loi, matKhauMoi);
            WebHelpers.NemNeuCoLoi(loi);

            string muoi = TaoMuoi();
            string hash = BamMatKhau(matKhauMoi, muoi);
            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("UPDATE dbo.TaiKhoan SET Muoi = @Muoi, MatKhauHash = @Hash WHERE TenDangNhap = @Ten", conn))
            {
                cmd.Parameters.AddWithValue("@Muoi", muoi);
                cmd.Parameters.AddWithValue("@Hash", hash);
                cmd.Parameters.AddWithValue("@Ten", ten);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoTaiKhoanRaXml();
        }

        private List<string> KiemTra(TaiKhoan tk, bool laThemMoi, string matKhau)
        {
            var loi = new List<string>();
            if (string.IsNullOrEmpty(tk.TenDangNhap) || !MauTenDangNhap.IsMatch(tk.TenDangNhap))
                loi.Add("Tên đăng nhập gồm 3–30 ký tự: chữ thường không dấu, chữ số, dấu chấm hoặc gạch dưới.");
            else
            {
                bool tonTai = LayTheoTenKhongKhoiLoi(tk.TenDangNhap) != null;
                if (laThemMoi && tonTai) loi.Add("Tên đăng nhập " + tk.TenDangNhap + " đã tồn tại.");
                else if (!laThemMoi && !tonTai) loi.Add("Không tìm thấy tài khoản " + tk.TenDangNhap + ".");
            }

            if (!QuyTac.LaHoTenHopLe(tk.HoTen))
                loi.Add("Họ tên chỉ gồm chữ cái và khoảng trắng, dài 2–50 ký tự.");

            if (!string.IsNullOrEmpty(tk.MaNV))
            {
                using var conn = _factory.OpenPrimary();
                using var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.NhanVien WHERE MaNV = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", tk.MaNV);
                if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    loi.Add("Nhân viên liên kết " + tk.MaNV + " không tồn tại.");
            }
            if (laThemMoi) KiemTraMatKhauMoi(loi, matKhau);
            return loi;
        }

        private static TaiKhoan Map(SqlDataReader r) => new TaiKhoan
        {
            TenDangNhap = r.GetString(0),
            HoTen = r.GetString(1),
            VaiTro = Enum.TryParse<VaiTro>(r.GetString(2), true, out var vt) ? vt : VaiTro.QuanLy,
            MatKhauHash = r.GetString(3),
            Muoi = r.GetString(4),
            HoatDong = r.GetBoolean(5),
            MaNV = WebHelpers.Str(r, 6),
            LanDangNhapCuoi = WebHelpers.DateNullable(r, 7)
        };

        public static string TaoMuoi()
        {
            byte[] muoi = RandomNumberGenerator.GetBytes(16);
            return Convert.ToBase64String(muoi);
        }

        public static string BamMatKhau(string matKhau, string muoi)
        {
            byte[] saltBytes = Convert.FromBase64String(muoi);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(matKhau ?? ""),
                saltBytes,
                SoVongBam,
                HashAlgorithmName.SHA256,
                DoDaiBam);
            return Convert.ToBase64String(key);
        }

        public static bool KiemTraMatKhau(string matKhau, string muoi, string matKhauHash)
        {
            try
            {
                byte[] ky = Convert.FromBase64String(matKhauHash ?? "");
                byte[] tinh = Convert.FromBase64String(BamMatKhau(matKhau, muoi));
                return CryptographicOperations.FixedTimeEquals(ky, tinh);
            }
            catch
            {
                return false;
            }
        }

        private static void KiemTraMatKhauMoi(List<string> loi, string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6 || matKhau.Length > 50)
                loi.Add("Mật khẩu phải dài từ 6 đến 50 ký tự.");
        }

        private static bool LaQuanTriHoatDong(TaiKhoan tk) => tk != null && tk.VaiTro == VaiTro.QuanTri && tk.HoatDong;
        private static string ChuanTen(string ten) => (ten ?? "").Trim().ToLowerInvariant();
        private static void ChuanHoa(TaiKhoan tk)
        {
            tk.TenDangNhap = ChuanTen(tk.TenDangNhap);
            tk.HoTen = QuyTac.ChuanHoaHoTen(tk.HoTen);
            tk.MaNV = string.IsNullOrWhiteSpace(tk.MaNV) ? null : tk.MaNV.Trim().ToUpperInvariant();
        }
    }
}
