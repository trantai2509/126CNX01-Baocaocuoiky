using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class CaLamWebService
    {
        private static readonly Regex MauMa = new Regex(@"^CA[0-9]{2,4}$", RegexOptions.Compiled);
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly WebPermissionGuard _guard;

        public CaLamWebService(SqlConnectionFactory factory, XmlMirrorService mirror, WebPermissionGuard guard)
        {
            _factory = factory;
            _mirror = mirror;
            _guard = guard;
        }

        public List<CaLam> LayTatCa()
        {
            var ds = new List<CaLam>();
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa FROM dbo.CaLam", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ds.Add(new CaLam
                {
                    MaCa = r.GetString(0),
                    TenCa = r.GetString(1),
                    GioBatDau = TimeSpan.ParseExact(r.GetString(2), @"hh\:mm", Inv),
                    GioKetThuc = TimeSpan.ParseExact(r.GetString(3), @"hh\:mm", Inv),
                    HeSoLuong = r.GetDecimal(4),
                    SoNguoiToiDa = r.GetInt32(5),
                    MauHienThi = r.GetString(6),
                    MoTa = WebHelpers.Str(r, 7)
                });
            }
            return ds.OrderBy(c => c.GioBatDau).ThenBy(c => c.MaCa, StringComparer.Ordinal).ToList();
        }

        public CaLam LayTheoMa(string maCa)
        {
            if (string.IsNullOrWhiteSpace(maCa)) return null;
            return LayTatCa().FirstOrDefault(c => string.Equals(c.MaCa, maCa.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public string TaoMaMoi()
        {
            using var conn = _factory.OpenPrimary();
            return WebHelpers.TaoMaTiepTheoSql(conn, null, "CaLam", "MaCa", "CA", 2);
        }

        public List<string> KiemTra(CaLam ca, bool laThemMoi)
        {
            var loi = new List<string>();
            if (ca == null)
            {
                loi.Add("Thiếu thông tin ca làm.");
                return loi;
            }
            var tatCa = LayTatCa();
            bool tonTai = tatCa.Any(c => string.Equals(c.MaCa, ca.MaCa, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(ca.MaCa) || !MauMa.IsMatch(ca.MaCa))
                loi.Add("Mã ca phải có dạng CA + 2 đến 4 chữ số (ví dụ CA01).");
            else if (laThemMoi && tonTai)
                loi.Add("Mã ca " + ca.MaCa + " đã tồn tại.");
            else if (!laThemMoi && !tonTai)
                loi.Add("Không tìm thấy ca " + ca.MaCa + ".");

            if (string.IsNullOrWhiteSpace(ca.TenCa))
                loi.Add("Vui lòng nhập tên ca.");
            else if (ca.TenCa.Length > 50)
                loi.Add("Tên ca tối đa 50 ký tự.");
            else
            {
                string ten = QuyTac.BoDau(ca.TenCa);
                var trung = tatCa.FirstOrDefault(c => !string.Equals(c.MaCa, ca.MaCa, StringComparison.OrdinalIgnoreCase) && QuyTac.BoDau(c.TenCa) == ten);
                if (trung != null)
                    loi.Add($"Tên ca \"{ca.TenCa}\" trùng với ca {trung.MaCa}.");
            }

            if (!LaGioHopLe(ca.GioBatDau) || !LaGioHopLe(ca.GioKetThuc))
                loi.Add("Giờ bắt đầu và giờ kết thúc phải nằm trong khoảng 00:00 – 23:59 (theo phút).");
            else if (ca.GioBatDau == ca.GioKetThuc)
                loi.Add("Giờ bắt đầu và giờ kết thúc không được trùng nhau.");
            else if (ca.ThoiLuongGio < 2 || ca.ThoiLuongGio > 12)
                loi.Add("Thời lượng ca phải từ 2 đến 12 giờ (hiện tại " + DinhDang.SoGio(ca.ThoiLuongGio) + ").");

            if (ca.HeSoLuong < 1 || ca.HeSoLuong > 3 || WebHelpers.QuaSoLe(ca.HeSoLuong, 2))
                loi.Add("Hệ số lương của ca phải từ 1,0 đến 3,0 (tối đa 2 chữ số thập phân).");
            if (ca.SoNguoiToiDa < 1 || ca.SoNguoiToiDa > 100)
                loi.Add("Số người tối đa của ca phải từ 1 đến 100.");
            if (!QuyTac.LaMauHopLe(ca.MauHienThi))
                loi.Add("Màu hiển thị phải có dạng #RRGGBB.");
            if (ca.MoTa != null && ca.MoTa.Length > 500)
                loi.Add("Mô tả tối đa 500 ký tự.");
            return loi;
        }

        public void Them(CaLam ca, bool boQuaQuyen = false)
        {
            if (!boQuaQuyen) _guard.DamBaoQuyenSua(ChucNangWeb.CaLam);
            ChuanHoa(ca);
            WebHelpers.NemNeuCoLoi(KiemTra(ca, true));

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand(@"
INSERT INTO dbo.CaLam (MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa)
VALUES (@Ma, @Ten, @Bd, @Kt, @Hs, @Max, @Mau, @MoTa)", conn))
            {
                cmd.Parameters.AddWithValue("@Ma", ca.MaCa);
                cmd.Parameters.AddWithValue("@Ten", ca.TenCa);
                cmd.Parameters.AddWithValue("@Bd", ca.GioBatDau.ToString(@"hh\:mm", Inv));
                cmd.Parameters.AddWithValue("@Kt", ca.GioKetThuc.ToString(@"hh\:mm", Inv));
                cmd.Parameters.AddWithValue("@Hs", ca.HeSoLuong);
                cmd.Parameters.AddWithValue("@Max", ca.SoNguoiToiDa);
                cmd.Parameters.AddWithValue("@Mau", ca.MauHienThi);
                cmd.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal(ca.MoTa));
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoCaLamRaXml();
        }

        public void CapNhat(CaLam ca, bool boQuaQuyen = false)
        {
            if (!boQuaQuyen) _guard.DamBaoQuyenSua(ChucNangWeb.CaLam);
            ChuanHoa(ca);
            WebHelpers.NemNeuCoLoi(KiemTra(ca, false));

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand(@"
UPDATE dbo.CaLam SET TenCa = @Ten, GioBatDau = @Bd, GioKetThuc = @Kt,
    HeSoLuong = @Hs, SoNguoiToiDa = @Max, MauHienThi = @Mau, MoTa = @MoTa
WHERE MaCa = @Ma", conn))
            {
                cmd.Parameters.AddWithValue("@Ma", ca.MaCa);
                cmd.Parameters.AddWithValue("@Ten", ca.TenCa);
                cmd.Parameters.AddWithValue("@Bd", ca.GioBatDau.ToString(@"hh\:mm", Inv));
                cmd.Parameters.AddWithValue("@Kt", ca.GioKetThuc.ToString(@"hh\:mm", Inv));
                cmd.Parameters.AddWithValue("@Hs", ca.HeSoLuong);
                cmd.Parameters.AddWithValue("@Max", ca.SoNguoiToiDa);
                cmd.Parameters.AddWithValue("@Mau", ca.MauHienThi);
                cmd.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal(ca.MoTa));
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoCaLamRaXml();
        }

        public string KiemTraXoa(string maCa)
        {
            var ca = LayTheoMa(maCa);
            if (ca == null) return "Không tìm thấy ca " + maCa + ".";

            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT (SELECT COUNT(1) FROM dbo.PhanCa WHERE MaCa = @Ma) + (SELECT COUNT(1) FROM dbo.ChamCong WHERE MaCa = @Ma)", conn);
            cmd.Parameters.AddWithValue("@Ma", ca.MaCa);
            if (Convert.ToInt32(cmd.ExecuteScalar(), Inv) > 0)
                return $"Ca {ca.TenCa} đã được phân cho nhân viên nên không thể xóa (có thể đổi tên hoặc giờ thay vì xóa).";
            return null;
        }

        public void Xoa(string maCa)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CaLam);
            string lyDo = KiemTraXoa(maCa);
            if (lyDo != null) throw new BusinessException(lyDo);

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("DELETE FROM dbo.CaLam WHERE MaCa = @Ma", conn))
            {
                cmd.Parameters.AddWithValue("@Ma", maCa.Trim().ToUpperInvariant());
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoCaLamRaXml();
        }

        private static bool LaGioHopLe(TimeSpan t)
            => t >= TimeSpan.Zero && t < TimeSpan.FromDays(1) && t.Seconds == 0 && t.Milliseconds == 0;

        public static void ChuanHoa(CaLam ca)
        {
            ca.MaCa = (ca.MaCa ?? "").Trim().ToUpperInvariant();
            ca.TenCa = QuyTac.ChuanHoaChuoi(ca.TenCa);
            ca.MoTa = QuyTac.ChuanHoaChuoi(ca.MoTa);
            ca.MauHienThi = string.IsNullOrWhiteSpace(ca.MauHienThi) ? "#F59E0B" : ca.MauHienThi.Trim().ToUpperInvariant();
            ca.GioBatDau = new TimeSpan(ca.GioBatDau.Hours, ca.GioBatDau.Minutes, 0);
            ca.GioKetThuc = new TimeSpan(ca.GioKetThuc.Hours, ca.GioKetThuc.Minutes, 0);
        }
    }
}
