using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class BoPhanWebService
    {
        private static readonly Regex MauMa = new Regex(@"^BP[0-9]{2,4}$", RegexOptions.Compiled);

        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly WebPermissionGuard _guard;

        public BoPhanWebService(SqlConnectionFactory factory, XmlMirrorService mirror, WebPermissionGuard guard)
        {
            _factory = factory;
            _mirror = mirror;
            _guard = guard;
        }

        public List<BoPhan> LayTatCa()
        {
            var ds = new List<BoPhan>();
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT b.MaBP, b.TenBoPhan, b.MoTa, b.MaTruongBoPhan,
       nv.HoTen AS TenTruongBoPhan,
       (SELECT COUNT(1) FROM dbo.NhanVien x WHERE x.MaBP = b.MaBP AND x.TrangThai = N'DangLam') AS SoDangLam
FROM dbo.BoPhan b
LEFT JOIN dbo.NhanVien nv ON b.MaTruongBoPhan = nv.MaNV
ORDER BY b.MaBP", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ds.Add(new BoPhan
                {
                    MaBP = r.GetString(0),
                    TenBoPhan = r.GetString(1),
                    MoTa = WebHelpers.Str(r, 2),
                    MaTruongBoPhan = WebHelpers.Str(r, 3),
                    TenTruongBoPhan = WebHelpers.Str(r, 4),
                    SoNhanVien = r.GetInt32(5)
                });
            }
            return ds;
        }

        public BoPhan LayTheoMa(string maBP)
        {
            if (string.IsNullOrWhiteSpace(maBP)) return null;
            return LayTatCa().FirstOrDefault(b => string.Equals(b.MaBP, maBP.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public string TaoMaMoi()
        {
            using var conn = _factory.OpenPrimary();
            return WebHelpers.TaoMaTiepTheoSql(conn, null, "BoPhan", "MaBP", "BP", 2);
        }

        public List<string> KiemTra(BoPhan bp, bool laThemMoi)
        {
            var loi = new List<string>();
            if (bp == null)
            {
                loi.Add("Thiếu thông tin bộ phận.");
                return loi;
            }
            var tatCa = LayTatCa();
            bool tonTai = tatCa.Any(b => string.Equals(b.MaBP, bp.MaBP, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(bp.MaBP) || !MauMa.IsMatch(bp.MaBP))
                loi.Add("Mã bộ phận phải có dạng BP + 2 đến 4 chữ số (ví dụ BP01).");
            else if (laThemMoi && tonTai)
                loi.Add("Mã bộ phận " + bp.MaBP + " đã tồn tại.");
            else if (!laThemMoi && !tonTai)
                loi.Add("Không tìm thấy bộ phận " + bp.MaBP + ".");

            if (string.IsNullOrWhiteSpace(bp.TenBoPhan))
                loi.Add("Vui lòng nhập tên bộ phận.");
            else if (bp.TenBoPhan.Length > 50)
                loi.Add("Tên bộ phận tối đa 50 ký tự.");
            else
            {
                string ten = QuyTac.BoDau(bp.TenBoPhan);
                var trung = tatCa.FirstOrDefault(b => !string.Equals(b.MaBP, bp.MaBP, StringComparison.OrdinalIgnoreCase) && QuyTac.BoDau(b.TenBoPhan) == ten);
                if (trung != null)
                    loi.Add($"Tên bộ phận \"{bp.TenBoPhan}\" trùng với bộ phận {trung.MaBP}.");
            }

            if (bp.MoTa != null && bp.MoTa.Length > 500)
                loi.Add("Mô tả tối đa 500 ký tự.");

            if (!string.IsNullOrEmpty(bp.MaTruongBoPhan))
            {
                using var conn = _factory.OpenPrimary();
                using var cmd = new SqlCommand("SELECT MaBP, TrangThai FROM dbo.NhanVien WHERE MaNV = @Id", conn);
                cmd.Parameters.AddWithValue("@Id", bp.MaTruongBoPhan);
                using var r = cmd.ExecuteReader();
                if (!r.Read() || r.GetString(1) != "DangLam" || !string.Equals(r.GetString(0), bp.MaBP, StringComparison.OrdinalIgnoreCase))
                    loi.Add("Trưởng bộ phận phải là nhân viên đang làm thuộc chính bộ phận này.");
            }
            return loi;
        }

        public void Them(BoPhan bp)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.BoPhan);
            ChuanHoa(bp);
            WebHelpers.NemNeuCoLoi(KiemTra(bp, true));

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("INSERT INTO dbo.BoPhan (MaBP, TenBoPhan, MoTa, MaTruongBoPhan) VALUES (@Ma, @Ten, @MoTa, @Tr)", conn))
            {
                cmd.Parameters.AddWithValue("@Ma", bp.MaBP);
                cmd.Parameters.AddWithValue("@Ten", bp.TenBoPhan);
                cmd.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal(bp.MoTa));
                cmd.Parameters.AddWithValue("@Tr", WebHelpers.DbVal(bp.MaTruongBoPhan));
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoBoPhanRaXml();
        }

        public void CapNhat(BoPhan bp)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.BoPhan);
            ChuanHoa(bp);
            WebHelpers.NemNeuCoLoi(KiemTra(bp, false));

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("UPDATE dbo.BoPhan SET TenBoPhan = @Ten, MoTa = @MoTa, MaTruongBoPhan = @Tr WHERE MaBP = @Ma", conn))
            {
                cmd.Parameters.AddWithValue("@Ma", bp.MaBP);
                cmd.Parameters.AddWithValue("@Ten", bp.TenBoPhan);
                cmd.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal(bp.MoTa));
                cmd.Parameters.AddWithValue("@Tr", WebHelpers.DbVal(bp.MaTruongBoPhan));
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoBoPhanRaXml();
        }

        public string KiemTraXoa(string maBP)
        {
            var bp = LayTheoMa(maBP);
            if (bp == null) return "Không tìm thấy bộ phận " + maBP + ".";

            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.NhanVien WHERE MaBP = @Ma", conn);
            cmd.Parameters.AddWithValue("@Ma", bp.MaBP);
            int soNV = Convert.ToInt32(cmd.ExecuteScalar());
            if (soNV > 0)
                return $"Bộ phận {bp.TenBoPhan} còn {soNV} nhân viên (kể cả đã nghỉ việc). Hãy chuyển họ sang bộ phận khác trước khi xóa.";
            return null;
        }

        public void Xoa(string maBP)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.BoPhan);
            string lyDo = KiemTraXoa(maBP);
            if (lyDo != null) throw new BusinessException(lyDo);

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("DELETE FROM dbo.BoPhan WHERE MaBP = @Ma", conn))
            {
                cmd.Parameters.AddWithValue("@Ma", maBP.Trim().ToUpperInvariant());
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoBoPhanRaXml();
        }

        private static void ChuanHoa(BoPhan bp)
        {
            bp.MaBP = (bp.MaBP ?? "").Trim().ToUpperInvariant();
            bp.TenBoPhan = QuyTac.ChuanHoaChuoi(bp.TenBoPhan);
            bp.MoTa = QuyTac.ChuanHoaChuoi(bp.MoTa);
            bp.MaTruongBoPhan = string.IsNullOrWhiteSpace(bp.MaTruongBoPhan) ? null : bp.MaTruongBoPhan.Trim().ToUpperInvariant();
        }
    }
}
