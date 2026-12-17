using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class LuongWebService
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly string[] ChuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly CauHinhWebService _chSvc;
        private readonly CaLamWebService _caSvc;
        private readonly NhanVienWebService _nvSvc;
        private readonly PhanCaWebService _pcSvc;
        private readonly ChamCongWebService _ccSvc;
        private readonly WebPermissionGuard _guard;

        public LuongWebService(SqlConnectionFactory factory, XmlMirrorService mirror, CauHinhWebService chSvc,
            CaLamWebService caSvc, NhanVienWebService nvSvc, PhanCaWebService pcSvc, ChamCongWebService ccSvc, WebPermissionGuard guard)
        {
            _factory = factory;
            _mirror = mirror;
            _chSvc = chSvc;
            _caSvc = caSvc;
            _nvSvc = nvSvc;
            _pcSvc = pcSvc;
            _ccSvc = ccSvc;
            _guard = guard;
        }

        public List<BangLuong> LayDanhSachKyLuong()
        {
            var ds = new List<BangLuong>();
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT b.Thang, b.Nam, b.TrangThai, b.NgayTinh, b.NgayChot, b.NguoiChot
FROM dbo.BangLuong b ORDER BY b.Nam DESC, b.Thang DESC", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ds.Add(new BangLuong
                {
                    Thang = r.GetInt32(0),
                    Nam = r.GetInt32(1),
                    TrangThai = Enum.TryParse<TrangThaiBangLuong>(r.GetString(2), true, out var tt) ? tt : TrangThaiBangLuong.TamTinh,
                    NgayTinh = r.GetDateTime(3),
                    NgayChot = WebHelpers.DateNullable(r, 4),
                    NguoiChot = WebHelpers.Str(r, 5)
                });
            }
            return ds;
        }

        public BangLuong LayBangLuong(int thang, int nam)
        {
            using var conn = _factory.OpenPrimary();
            BangLuong bl = null;
            using (var cmd = new SqlCommand("SELECT Thang, Nam, TrangThai, NgayTinh, NgayChot, NguoiChot FROM dbo.BangLuong WHERE Thang = @T AND Nam = @N", conn))
            {
                cmd.Parameters.AddWithValue("@T", thang);
                cmd.Parameters.AddWithValue("@N", nam);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    bl = new BangLuong
                    {
                        Thang = r.GetInt32(0),
                        Nam = r.GetInt32(1),
                        TrangThai = Enum.TryParse<TrangThaiBangLuong>(r.GetString(2), true, out var tt) ? tt : TrangThaiBangLuong.TamTinh,
                        NgayTinh = r.GetDateTime(3),
                        NgayChot = WebHelpers.DateNullable(r, 4),
                        NguoiChot = WebHelpers.Str(r, 5)
                    };
                }
            }
            if (bl == null) return null;

            using (var cmdCt = new SqlCommand(@"
SELECT MaNV, HoTen, TenBoPhan, LoaiHinh, LuongCoBan, LuongTheoGio, NgayCongChuan,
       NgayCong, SoGioLam, SoGioTangCa, SoLanDiMuon, SoPhutDiMuon, SoNgayNghiCoPhep, SoNgayNghiKhongPhep,
       LuongNgayCong, TienTangCa, PhuCap, PhuCapCaDem, ThuongChuyenCan, ThuongKhac,
       PhatDiMuon, PhatNghiKhongPhep, BaoHiem, KhauTruKhac, TongThuNhap, TongKhauTru, ThucLinh, GhiChu
FROM dbo.ChiTietLuong WHERE Thang = @T AND Nam = @N ORDER BY TenBoPhan, MaNV", conn))
            {
                cmdCt.Parameters.AddWithValue("@T", thang);
                cmdCt.Parameters.AddWithValue("@N", nam);
                using var rCt = cmdCt.ExecuteReader();
                while (rCt.Read())
                {
                    bl.ChiTiet.Add(new ChiTietLuong
                    {
                        Thang = thang,
                        Nam = nam,
                        MaNV = rCt.GetString(0),
                        HoTen = rCt.GetString(1),
                        TenBoPhan = rCt.GetString(2),
                        LoaiHinh = Enum.TryParse<LoaiHinhLamViec>(rCt.GetString(3), true, out var lh) ? lh : LoaiHinhLamViec.ToanThoiGian,
                        LuongCoBan = rCt.GetDecimal(4),
                        LuongTheoGio = rCt.GetDecimal(5),
                        NgayCongChuan = rCt.GetDecimal(6),
                        NgayCong = rCt.GetDecimal(7),
                        SoGioLam = rCt.GetDecimal(8),
                        SoGioTangCa = rCt.GetDecimal(9),
                        SoLanDiMuon = rCt.GetInt32(10),
                        SoPhutDiMuon = rCt.GetInt32(11),
                        SoNgayNghiCoPhep = rCt.GetInt32(12),
                        SoNgayNghiKhongPhep = rCt.GetInt32(13),
                        LuongNgayCong = rCt.GetDecimal(14),
                        TienTangCa = rCt.GetDecimal(15),
                        PhuCap = rCt.GetDecimal(16),
                        PhuCapCaDem = rCt.GetDecimal(17),
                        ThuongChuyenCan = rCt.GetDecimal(18),
                        ThuongKhac = rCt.GetDecimal(19),
                        PhatDiMuon = rCt.GetDecimal(20),
                        PhatNghiKhongPhep = rCt.GetDecimal(21),
                        BaoHiem = rCt.GetDecimal(22),
                        KhauTruKhac = rCt.GetDecimal(23),
                        TongThuNhap = rCt.GetDecimal(24),
                        TongKhauTru = rCt.GetDecimal(25),
                        ThucLinh = rCt.GetDecimal(26),
                        GhiChu = WebHelpers.Str(rCt, 27)
                    });
                }
            }
            return bl;
        }

        public CanhBaoTinhLuong KiemTraTruocKhiTinh(int thang, int nam)
        {
            KiemTraKy(thang, nam);
            var cb = new CanhBaoTinhLuong { Thang = thang, Nam = nam };
            var cu = LayBangLuong(thang, nam);
            cb.DaTonTai = cu != null;
            cb.TrangThaiHienTai = cu?.TrangThai;

            if (QuyTac.DauThang(thang, nam) > DateTime.Today)
                cb.ChiTiet.Add($"Tháng {thang:00}/{nam} chưa bắt đầu — bảng lương sẽ chưa có số liệu.");

            var phanCa = _pcSvc.LayTheoKhoang(QuyTac.DauThang(thang, nam), QuyTac.CuoiThang(thang, nam));
            var chamCong = _ccSvc.DocChamCongTheoThang(thang, nam);
            var daCham = new HashSet<string>(chamCong.Select(c => c.MaPC), StringComparer.OrdinalIgnoreCase);
            var caMap = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var nvMap = _nvSvc.LayTatCa().ToDictionary(n => n.MaNV, n => n.HoTen, StringComparer.OrdinalIgnoreCase);
            DateTime bayGio = DateTime.Now;

            foreach (var pc in phanCa.OrderBy(p => p.Ngay))
            {
                if (daCham.Contains(pc.MaPC)) continue;
                if (!caMap.TryGetValue(pc.MaCa, out var ca)) continue;
                QuyTac.LayKhungCa(ca, pc.Ngay, out _, out var ketThuc);
                if (ketThuc > bayGio) continue;
                cb.SoCaChuaChamCong++;
                if (cb.SoCaChuaChamCong <= 8)
                {
                    string ten = nvMap.TryGetValue(pc.MaNV, out var t) ? t : pc.MaNV;
                    cb.ChiTiet.Add(WebHelpers.MoTaPhanCa(pc.Ngay, ten, ca.TenCa, "chưa chấm công"));
                }
            }
            if (cb.SoCaChuaChamCong > 8)
                cb.ChiTiet.Add($"... và {cb.SoCaChuaChamCong - 8} ca khác chưa chấm công");

            cb.SoCaChuaChamGioRa = chamCong.Count(c => c.TrangThai.LaCoMat() && c.GioVao.HasValue && !c.GioRa.HasValue);
            if (cb.SoCaChuaChamGioRa > 0)
                cb.ChiTiet.Add($"{cb.SoCaChuaChamGioRa} ca mới chấm giờ vào, chưa chấm giờ ra.");

            cb.SoNhanVienDuKien = new HashSet<string>(phanCa.Select(p => p.MaNV).Concat(chamCong.Select(c => c.MaNV)),
                StringComparer.OrdinalIgnoreCase).Count;
            return cb;
        }

        public BangLuong TinhLuong(int thang, int nam)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.Luong);
            KiemTraKy(thang, nam);
            string ky = $"{thang:00}/{nam}";
            var cu = LayBangLuong(thang, nam);
            if (cu != null && cu.DaKhoa)
                throw new BusinessException($"Bảng lương tháng {ky} đã chốt — không thể tính lại.");

            var cauHinh = _chSvc.Lay();
            var caMap = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var chamCong = _ccSvc.DocChamCongTheoThang(thang, nam);
            var phanCa = _pcSvc.LayTheoKhoang(QuyTac.DauThang(thang, nam), QuyTac.CuoiThang(thang, nam));
            var coDuLieu = new HashSet<string>(chamCong.Select(c => c.MaNV).Concat(phanCa.Select(p => p.MaNV)), StringComparer.OrdinalIgnoreCase);

            var nhanVien = _nvSvc.LayTatCa().Where(n => coDuLieu.Contains(n.MaNV)).ToList();
            if (nhanVien.Count == 0)
                throw new BusinessException($"Tháng {ky} chưa có dữ liệu phân ca/chấm công để tính lương.");

            var nhapTay = cu != null
                ? cu.ChiTiet.ToDictionary(c => c.MaNV, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, ChiTietLuong>(StringComparer.OrdinalIgnoreCase);
            var theoNv = chamCong.GroupBy(c => c.MaNV, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => (IList<ChamCong>)g.ToList(), StringComparer.OrdinalIgnoreCase);

            DateTime now = DateTime.Now;
            var bl = new BangLuong
            {
                Thang = thang,
                Nam = nam,
                TrangThai = TrangThaiBangLuong.TamTinh,
                NgayTinh = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second)
            };

            foreach (var nv in nhanVien)
            {
                nhapTay.TryGetValue(nv.MaNV, out var cuNv);
                if (!theoNv.TryGetValue(nv.MaNV, out var dsCc)) dsCc = new List<ChamCong>();
                var ct = TinhChiTiet(nv, nv.TenBoPhan, dsCc, caMap, cauHinh,
                    cuNv?.ThuongKhac ?? 0m, cuNv?.KhauTruKhac ?? 0m, cuNv?.GhiChu);
                ct.Thang = thang;
                ct.Nam = nam;
                bl.ChiTiet.Add(ct);
            }
            bl.ChiTiet = bl.ChiTiet.OrderBy(c => c.TenBoPhan, StringComparer.CurrentCulture).ThenBy(c => c.MaNV, StringComparer.Ordinal).ToList();

            LuuBangLuongSql(bl);
            _mirror.DongBoLuongRaXml();
            return bl;
        }

        public void CapNhatDieuChinh(int thang, int nam, string maNV, decimal thuongKhac, decimal khauTruKhac, string ghiChu)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.Luong);
            var bl = LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            if (bl.DaKhoa) throw new BusinessException($"Bảng lương {bl.TenKy.ToLower()} đã chốt — không thể điều chỉnh.");
            var ct = bl.ChiTiet.FirstOrDefault(c => string.Equals(c.MaNV, maNV, StringComparison.OrdinalIgnoreCase))
                ?? throw new BusinessException($"Nhân viên {maNV} không có trong bảng lương {bl.TenKy.ToLower()}.");

            var loi = new List<string>();
            if (thuongKhac < 0 || thuongKhac > 1000000000m) loi.Add("Thưởng khác phải từ 0 đến 1.000.000.000 đ.");
            if (khauTruKhac < 0 || khauTruKhac > 1000000000m) loi.Add("Khấu trừ khác phải từ 0 đến 1.000.000.000 đ.");
            ghiChu = QuyTac.ChuanHoaChuoi(ghiChu);
            if (ghiChu != null && ghiChu.Length > 500) loi.Add("Ghi chú tối đa 500 ký tự.");
            WebHelpers.NemNeuCoLoi(loi);

            ct.ThuongKhac = QuyTac.LamTronTien(thuongKhac);
            ct.KhauTruKhac = QuyTac.LamTronTien(khauTruKhac);
            ct.GhiChu = ghiChu;
            TinhTong(ct);

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand(@"
UPDATE dbo.ChiTietLuong SET ThuongKhac = @T, KhauTruKhac = @KT, GhiChu = @GC,
    TongThuNhap = @TTN, TongKhauTru = @TKT, ThucLinh = @TL
WHERE Thang = @Th AND Nam = @Nam AND MaNV = @MaNV", conn))
            {
                cmd.Parameters.AddWithValue("@T", ct.ThuongKhac);
                cmd.Parameters.AddWithValue("@KT", ct.KhauTruKhac);
                cmd.Parameters.AddWithValue("@GC", WebHelpers.DbVal(ct.GhiChu));
                cmd.Parameters.AddWithValue("@TTN", ct.TongThuNhap);
                cmd.Parameters.AddWithValue("@TKT", ct.TongKhauTru);
                cmd.Parameters.AddWithValue("@TL", ct.ThucLinh);
                cmd.Parameters.AddWithValue("@Th", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);
                cmd.Parameters.AddWithValue("@MaNV", ct.MaNV);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoLuongRaXml();
        }

        public void ChotBangLuong(int thang, int nam)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.Luong);
            var bl = LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            if (bl.TrangThai != TrangThaiBangLuong.TamTinh)
                throw new BusinessException("Chỉ chốt được bảng lương đang ở trạng thái Tạm tính.");
            if (bl.ChiTiet.Count == 0)
                throw new BusinessException("Bảng lương chưa có nhân viên nào.");

            string ten = (_guard.TenDangNhap ?? "").Trim().ToLowerInvariant();
            string nguoiChot = Regex.IsMatch(ten, @"^[a-z0-9_.]{3,30}$") ? ten : null;
            DateTime now = DateTime.Now;

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("UPDATE dbo.BangLuong SET TrangThai = N'DaChot', NgayChot = @Ngay, NguoiChot = @Nguoi WHERE Thang = @T AND Nam = @N", conn))
            {
                cmd.Parameters.AddWithValue("@Ngay", new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second));
                cmd.Parameters.AddWithValue("@Nguoi", WebHelpers.DbVal(nguoiChot));
                cmd.Parameters.AddWithValue("@T", thang);
                cmd.Parameters.AddWithValue("@N", nam);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoLuongRaXml();
        }

        public void MoKhoaBangLuong(int thang, int nam)
        {
            _guard.DamBaoQuanTri("mở khóa bảng lương");
            var bl = LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            if (bl.TrangThai == TrangThaiBangLuong.DaThanhToan)
                throw new BusinessException("Bảng lương đã thanh toán, không thể mở khóa.");
            if (bl.TrangThai != TrangThaiBangLuong.DaChot)
                throw new BusinessException("Bảng lương chưa chốt nên không cần mở khóa.");

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("UPDATE dbo.BangLuong SET TrangThai = N'TamTinh', NgayChot = NULL, NguoiChot = NULL WHERE Thang = @T AND Nam = @N", conn))
            {
                cmd.Parameters.AddWithValue("@T", thang);
                cmd.Parameters.AddWithValue("@N", nam);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoLuongRaXml();
        }

        public void DanhDauDaThanhToan(int thang, int nam)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.Luong);
            var bl = LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            if (bl.TrangThai != TrangThaiBangLuong.DaChot)
                throw new BusinessException("Chỉ bảng lương đã chốt mới được đánh dấu đã thanh toán.");

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("UPDATE dbo.BangLuong SET TrangThai = N'DaThanhToan' WHERE Thang = @T AND Nam = @N", conn))
            {
                cmd.Parameters.AddWithValue("@T", thang);
                cmd.Parameters.AddWithValue("@N", nam);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoLuongRaXml();
        }

        public void XoaBangLuong(int thang, int nam)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.Luong);
            var bl = LayBangLuong(thang, nam) ?? throw new BusinessException($"Tháng {thang:00}/{nam} chưa có bảng lương.");
            if (bl.TrangThai != TrangThaiBangLuong.TamTinh)
                throw new BusinessException("Chỉ xóa được bảng lương đang ở trạng thái Tạm tính.");

            using var conn = _factory.OpenPrimary();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var delCt = new SqlCommand("DELETE FROM dbo.ChiTietLuong WHERE Thang = @T AND Nam = @N", conn, tran))
                {
                    delCt.Parameters.AddWithValue("@T", thang);
                    delCt.Parameters.AddWithValue("@N", nam);
                    delCt.ExecuteNonQuery();
                }
                using (var delBl = new SqlCommand("DELETE FROM dbo.BangLuong WHERE Thang = @T AND Nam = @N", conn, tran))
                {
                    delBl.Parameters.AddWithValue("@T", thang);
                    delBl.Parameters.AddWithValue("@N", nam);
                    delBl.ExecuteNonQuery();
                }
                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
            _mirror.DongBoLuongRaXml();
        }

        public static ChiTietLuong TinhChiTiet(NhanVien nv, string tenBoPhan, IList<ChamCong> dsChamCong,
            IDictionary<string, CaLam> caTheoMa, CauHinh cauHinh, decimal thuongKhac, decimal khauTruKhac, string ghiChu)
        {
            bool toanThoiGian = nv.LoaiHinh == LoaiHinhLamViec.ToanThoiGian;
            decimal ngayCongChuan = cauHinh.NgayCongChuan > 0 ? cauHinh.NgayCongChuan : 26m;
            decimal luongNgay = toanThoiGian ? nv.LuongCoBan / ngayCongChuan : nv.LuongTheoGio * 8m;
            decimal luongGio = toanThoiGian ? luongNgay / 8m : nv.LuongTheoGio;

            var ct = new ChiTietLuong
            {
                MaNV = nv.MaNV,
                HoTen = nv.HoTen,
                TenBoPhan = string.IsNullOrWhiteSpace(tenBoPhan) ? "(Không rõ)" : tenBoPhan,
                LoaiHinh = nv.LoaiHinh,
                LuongCoBan = nv.LuongCoBan,
                LuongTheoGio = nv.LuongTheoGio,
                NgayCongChuan = ngayCongChuan
            };

            decimal ngayCong = 0, soGioLam = 0, soGioTangCa = 0, phuCapCaDem = 0, tienTangCa = 0;
            foreach (var r in dsChamCong ?? new List<ChamCong>())
            {
                if (r.TrangThai == TrangThaiChamCong.NghiCoPhep) { ct.SoNgayNghiCoPhep++; continue; }
                if (r.TrangThai == TrangThaiChamCong.NghiKhongPhep) { ct.SoNgayNghiKhongPhep++; continue; }

                CaLam ca = null;
                if (caTheoMa != null && r.MaCa != null) caTheoMa.TryGetValue(r.MaCa, out ca);
                decimal thoiLuong = ca != null && ca.ThoiLuongGio > 0 ? ca.ThoiLuongGio : 8m;
                decimal heSoCa = ca?.HeSoLuong ?? 1m;

                decimal cong = Math.Min(1m, r.SoGioLam / thoiLuong);
                ngayCong += cong;
                soGioLam += r.SoGioLam;

                decimal luongCa = toanThoiGian ? cong * luongNgay : r.SoGioLam * luongGio;
                if (heSoCa > 1) phuCapCaDem += luongCa * (heSoCa - 1);

                if (r.TrangThai.LaDiMuon()) { ct.SoLanDiMuon++; ct.SoPhutDiMuon += r.SoPhutMuon; }
                if (r.SoGioTangCa > 0)
                {
                    soGioTangCa += r.SoGioTangCa;
                    tienTangCa += r.SoGioTangCa * luongGio * QuyTac.HeSoTangCa(r.Ngay, cauHinh);
                }
            }

            ct.NgayCong = Math.Round(ngayCong, 2, MidpointRounding.AwayFromZero);
            ct.SoGioLam = Math.Round(soGioLam, 2, MidpointRounding.AwayFromZero);
            ct.SoGioTangCa = Math.Round(soGioTangCa, 2, MidpointRounding.AwayFromZero);

            ct.LuongNgayCong = QuyTac.LamTronTien(toanThoiGian ? luongNgay * ct.NgayCong : luongGio * ct.SoGioLam);
            ct.TienTangCa = QuyTac.LamTronTien(tienTangCa);
            ct.PhuCapCaDem = QuyTac.LamTronTien(phuCapCaDem);
            ct.PhuCap = QuyTac.LamTronTien(nv.PhuCap * Math.Min(1m, ct.NgayCong / ngayCongChuan));
            ct.ThuongChuyenCan = DatChuyenCan(ct, cauHinh) ? QuyTac.LamTronTien(cauHinh.ThuongChuyenCan) : 0;
            ct.ThuongKhac = QuyTac.LamTronTien(Math.Max(0, thuongKhac));

            ct.PhatDiMuon = QuyTac.LamTronTien(ct.SoLanDiMuon * cauHinh.PhatDiMuonMoiLan);
            ct.PhatNghiKhongPhep = QuyTac.LamTronTien(ct.SoNgayNghiKhongPhep * cauHinh.PhatNghiKhongPhep);
            ct.BaoHiem = toanThoiGian && ct.NgayCong >= cauHinh.SoNgayCongToiThieuDongBH
                ? QuyTac.LamTronTien(nv.LuongCoBan * cauHinh.TongTyLeBaoHiem / 100m)
                : 0;
            ct.KhauTruKhac = QuyTac.LamTronTien(Math.Max(0, khauTruKhac));
            ct.GhiChu = QuyTac.ChuanHoaChuoi(ghiChu);
            TinhTong(ct);
            return ct;
        }

        public static string GiaiThichCongThuc(ChiTietLuong ct, CauHinh cauHinh)
        {
            if (ct == null) return "";
            cauHinh ??= new CauHinh();
            var sb = new StringBuilder();
            bool toanThoiGian = ct.LoaiHinh == LoaiHinhLamViec.ToanThoiGian;
            decimal chuan = ct.NgayCongChuan > 0 ? ct.NgayCongChuan : 26m;
            decimal luongGio = toanThoiGian ? ct.LuongCoBan / chuan / 8m : ct.LuongTheoGio;

            sb.AppendLine("THU NHẬP");
            if (toanThoiGian)
            {
                sb.AppendLine($"• Lương ngày công = {DinhDang.Tien(ct.LuongCoBan)} ÷ {DinhDang.So(chuan)} × {DinhDang.So(ct.NgayCong)} công = {DinhDang.Tien(ct.LuongNgayCong)}");
                sb.AppendLine("   (mỗi ca tính tối đa 1 công = giờ làm ÷ thời lượng ca)");
            }
            else
            {
                sb.AppendLine($"• Lương theo giờ = {DinhDang.So(ct.SoGioLam)} giờ × {DinhDang.Tien(ct.LuongTheoGio)} = {DinhDang.Tien(ct.LuongNgayCong)}");
            }

            if (ct.SoGioTangCa > 0)
                sb.AppendLine($"• Tăng ca = {DinhDang.So(ct.SoGioTangCa)} giờ × {DinhDang.Tien(QuyTac.LamTronTien(luongGio))}/giờ × hệ số = {DinhDang.Tien(ct.TienTangCa)}");
            else
                sb.AppendLine("• Tăng ca: không có giờ tăng ca.");

            if (ct.PhuCapCaDem > 0)
                sb.AppendLine($"• Phụ cấp ca đêm = {DinhDang.Tien(ct.PhuCapCaDem)}");
            sb.AppendLine($"• Phụ cấp = phụ cấp tháng × min(1; {DinhDang.So(ct.NgayCong)} ÷ {DinhDang.So(chuan)}) = {DinhDang.Tien(ct.PhuCap)}");
            sb.AppendLine(!toanThoiGian
                ? "• Thưởng chuyên cần: chỉ áp dụng cho nhân viên toàn thời gian."
                : ct.ThuongChuyenCan > 0
                    ? $"• Thưởng chuyên cần = {DinhDang.Tien(ct.ThuongChuyenCan)}"
                    : "• Thưởng chuyên cần = 0 đ (không đạt điều kiện).");
            if (ct.ThuongKhac > 0) sb.AppendLine($"• Thưởng khác (nhập tay) = {DinhDang.Tien(ct.ThuongKhac)}");
            sb.AppendLine($"→ Tổng thu nhập = {DinhDang.Tien(ct.TongThuNhap)}");
            sb.AppendLine();
            sb.AppendLine("KHẤU TRỪ");
            sb.AppendLine($"• Phạt đi muộn = {ct.SoLanDiMuon} lần × {DinhDang.Tien(cauHinh.PhatDiMuonMoiLan)} = {DinhDang.Tien(ct.PhatDiMuon)}");
            sb.AppendLine($"• Phạt nghỉ không phép = {ct.SoNgayNghiKhongPhep} ca × {DinhDang.Tien(cauHinh.PhatNghiKhongPhep)} = {DinhDang.Tien(ct.PhatNghiKhongPhep)}");
            sb.AppendLine($"• Bảo hiểm ({DinhDang.So(cauHinh.TongTyLeBaoHiem)}%) = {DinhDang.Tien(ct.BaoHiem)}");
            if (ct.KhauTruKhac > 0) sb.AppendLine($"• Khấu trừ khác (nhập tay) = {DinhDang.Tien(ct.KhauTruKhac)}");
            sb.AppendLine($"→ Tổng khấu trừ = {DinhDang.Tien(ct.TongKhauTru)}");
            sb.AppendLine();
            sb.Append($"THỰC LĨNH = max(0; {DinhDang.Tien(ct.TongThuNhap)} − {DinhDang.Tien(ct.TongKhauTru)}) = {DinhDang.Tien(ct.ThucLinh)}");
            return sb.ToString();
        }

        public static string DocSoThanhChu(decimal soTien)
        {
            decimal so = decimal.Truncate(QuyTac.LamTronTien(soTien));
            if (so == 0m) return "Không đồng";
            string chu = DocSoNguyen(Math.Abs(so));
            if (so < 0m) chu = "âm " + chu;
            return char.ToUpper(chu[0], Inv) + chu.Substring(1) + " đồng";
        }

        private static string DocSoNguyen(decimal so)
        {
            if (so >= 1000000000m)
            {
                decimal ty = decimal.Floor(so / 1000000000m);
                long duoi = (long)(so - ty * 1000000000m);
                return DocSoNguyen(ty) + " tỷ" + (duoi > 0 ? " " + DocDuoiMotTy(duoi, true) : "");
            }
            return DocDuoiMotTy((long)so, false);
        }

        private static string DocDuoiMotTy(long so, bool docDayDu)
        {
            int tr = (int)(so / 1000000);
            int ng = (int)(so / 1000 % 1000);
            int dv = (int)(so % 1000);
            var list = new List<string>();
            bool co = docDayDu;
            if (tr > 0) { list.Add(DocBaChuSo(tr, co) + " triệu"); co = true; }
            if (ng > 0) { list.Add(DocBaChuSo(ng, co) + " nghìn"); co = true; }
            if (dv > 0) list.Add(DocBaChuSo(dv, co));
            return string.Join(" ", list);
        }

        private static string DocBaChuSo(int so, bool docDayDu)
        {
            int t = so / 100, c = so / 10 % 10, d = so % 10;
            bool coTram = t > 0 || docDayDu;
            var sb = new StringBuilder();
            if (coTram) sb.Append(ChuSo[t]).Append(" trăm");
            if (c == 0 && d > 0)
            {
                if (coTram) sb.Append(" linh");
                sb.Append(' ').Append(ChuSo[d]);
            }
            else if (c == 1)
            {
                sb.Append(" mười");
                if (d == 5) sb.Append(" lăm");
                else if (d > 0) sb.Append(' ').Append(ChuSo[d]);
            }
            else if (c > 1)
            {
                sb.Append(' ').Append(ChuSo[c]).Append(" mươi");
                if (d == 1) sb.Append(" mốt");
                else if (d == 5) sb.Append(" lăm");
                else if (d > 0) sb.Append(' ').Append(ChuSo[d]);
            }
            return sb.ToString().Trim();
        }

        private void LuuBangLuongSql(BangLuong bl)
        {
            using var conn = _factory.OpenPrimary();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var del = new SqlCommand("DELETE FROM dbo.BangLuong WHERE Thang = @T AND Nam = @N", conn, tran))
                {
                    del.Parameters.AddWithValue("@T", bl.Thang);
                    del.Parameters.AddWithValue("@N", bl.Nam);
                    del.ExecuteNonQuery();
                }

                using (var insBl = new SqlCommand(@"
INSERT INTO dbo.BangLuong (Thang, Nam, TrangThai, NgayTinh, NgayChot, NguoiChot)
VALUES (@T, @N, @TT, @NgayTinh, @NgayChot, @NguoiChot)", conn, tran))
                {
                    insBl.Parameters.AddWithValue("@T", bl.Thang);
                    insBl.Parameters.AddWithValue("@N", bl.Nam);
                    insBl.Parameters.AddWithValue("@TT", bl.TrangThai.ToString());
                    insBl.Parameters.AddWithValue("@NgayTinh", bl.NgayTinh);
                    insBl.Parameters.AddWithValue("@NgayChot", WebHelpers.DbVal(bl.NgayChot));
                    insBl.Parameters.AddWithValue("@NguoiChot", WebHelpers.DbVal(bl.NguoiChot));
                    insBl.ExecuteNonQuery();
                }

                foreach (var ct in bl.ChiTiet)
                {
                    using var insCt = new SqlCommand(@"
INSERT INTO dbo.ChiTietLuong (
    Thang, Nam, MaNV, HoTen, TenBoPhan, LoaiHinh, LuongCoBan, LuongTheoGio, NgayCongChuan,
    NgayCong, SoGioLam, SoGioTangCa, SoLanDiMuon, SoPhutDiMuon, SoNgayNghiCoPhep, SoNgayNghiKhongPhep,
    LuongNgayCong, TienTangCa, PhuCap, PhuCapCaDem, ThuongChuyenCan, ThuongKhac,
    PhatDiMuon, PhatNghiKhongPhep, BaoHiem, KhauTruKhac, TongThuNhap, TongKhauTru, ThucLinh, GhiChu
) VALUES (
    @T, @N, @MaNV, @HoTen, @TenBP, @LH, @LCB, @LG, @NCC,
    @NC, @SGL, @OT, @SLM, @SPM, @NP, @NKP,
    @LNC, @TOT, @PC, @PCCD, @TCC, @TK,
    @PM, @PNKP, @BH, @KTK, @TTN, @TKT, @TL, @GC
)", conn, tran);
                    insCt.Parameters.AddWithValue("@T", bl.Thang);
                    insCt.Parameters.AddWithValue("@N", bl.Nam);
                    insCt.Parameters.AddWithValue("@MaNV", ct.MaNV);
                    insCt.Parameters.AddWithValue("@HoTen", ct.HoTen);
                    insCt.Parameters.AddWithValue("@TenBP", ct.TenBoPhan);
                    insCt.Parameters.AddWithValue("@LH", ct.LoaiHinh.ToString());
                    insCt.Parameters.AddWithValue("@LCB", ct.LuongCoBan);
                    insCt.Parameters.AddWithValue("@LG", ct.LuongTheoGio);
                    insCt.Parameters.AddWithValue("@NCC", ct.NgayCongChuan);
                    insCt.Parameters.AddWithValue("@NC", ct.NgayCong);
                    insCt.Parameters.AddWithValue("@SGL", ct.SoGioLam);
                    insCt.Parameters.AddWithValue("@OT", ct.SoGioTangCa);
                    insCt.Parameters.AddWithValue("@SLM", ct.SoLanDiMuon);
                    insCt.Parameters.AddWithValue("@SPM", ct.SoPhutDiMuon);
                    insCt.Parameters.AddWithValue("@NP", ct.SoNgayNghiCoPhep);
                    insCt.Parameters.AddWithValue("@NKP", ct.SoNgayNghiKhongPhep);
                    insCt.Parameters.AddWithValue("@LNC", ct.LuongNgayCong);
                    insCt.Parameters.AddWithValue("@TOT", ct.TienTangCa);
                    insCt.Parameters.AddWithValue("@PC", ct.PhuCap);
                    insCt.Parameters.AddWithValue("@PCCD", ct.PhuCapCaDem);
                    insCt.Parameters.AddWithValue("@TCC", ct.ThuongChuyenCan);
                    insCt.Parameters.AddWithValue("@TK", ct.ThuongKhac);
                    insCt.Parameters.AddWithValue("@PM", ct.PhatDiMuon);
                    insCt.Parameters.AddWithValue("@PNKP", ct.PhatNghiKhongPhep);
                    insCt.Parameters.AddWithValue("@BH", ct.BaoHiem);
                    insCt.Parameters.AddWithValue("@KTK", ct.KhauTruKhac);
                    insCt.Parameters.AddWithValue("@TTN", ct.TongThuNhap);
                    insCt.Parameters.AddWithValue("@TKT", ct.TongKhauTru);
                    insCt.Parameters.AddWithValue("@TL", ct.ThucLinh);
                    insCt.Parameters.AddWithValue("@GC", WebHelpers.DbVal(ct.GhiChu));
                    insCt.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        private static void TinhTong(ChiTietLuong ct)
        {
            ct.TongThuNhap = ct.LuongNgayCong + ct.TienTangCa + ct.PhuCap + ct.PhuCapCaDem + ct.ThuongChuyenCan + ct.ThuongKhac;
            ct.TongKhauTru = ct.PhatDiMuon + ct.PhatNghiKhongPhep + ct.BaoHiem + ct.KhauTruKhac;
            ct.ThucLinh = Math.Max(0, ct.TongThuNhap - ct.TongKhauTru);
        }

        private static bool DatChuyenCan(ChiTietLuong ct, CauHinh cauHinh)
            => ct.LoaiHinh == LoaiHinhLamViec.ToanThoiGian
               && ct.SoNgayNghiKhongPhep == 0
               && ct.SoLanDiMuon <= cauHinh.SoLanMuonToiDaDuocThuong
               && ct.NgayCong >= 0.8m * ct.NgayCongChuan;

        private static void KiemTraKy(int thang, int nam)
        {
            if (thang < 1 || thang > 12 || nam < 2000 || nam > 2100)
                throw new BusinessException("Kỳ lương không hợp lệ.");
        }
    }
}
