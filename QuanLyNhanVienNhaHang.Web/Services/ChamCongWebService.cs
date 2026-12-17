using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class ChamCongWebService
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly NhanVienWebService _nvSvc;
        private readonly CaLamWebService _caSvc;
        private readonly PhanCaWebService _pcSvc;
        private readonly CauHinhWebService _chSvc;
        private readonly WebPermissionGuard _guard;

        public ChamCongWebService(SqlConnectionFactory factory, XmlMirrorService mirror, NhanVienWebService nvSvc,
            CaLamWebService caSvc, PhanCaWebService pcSvc, CauHinhWebService chSvc, WebPermissionGuard guard)
        {
            _factory = factory;
            _mirror = mirror;
            _nvSvc = nvSvc;
            _caSvc = caSvc;
            _pcSvc = pcSvc;
            _chSvc = chSvc;
            _guard = guard;
        }

        public List<DongChamCong> LayBangChamCongNgay(DateTime ngay, string maCa = null, string maBP = null)
        {
            ngay = ngay.Date;
            var phanCa = _pcSvc.LayTheoKhoang(ngay, ngay);
            if (!string.IsNullOrWhiteSpace(maCa))
                phanCa = phanCa.Where(p => string.Equals(p.MaCa, maCa.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

            var nvMap = _nvSvc.LayTatCa().ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);
            var caMap = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var ccMap = DocChamCongTheoKhoang(ngay, ngay).ToDictionary(c => c.MaPC, StringComparer.OrdinalIgnoreCase);

            var ds = new List<DongChamCong>();
            foreach (var pc in phanCa)
            {
                nvMap.TryGetValue(pc.MaNV, out var nv);
                if (!string.IsNullOrWhiteSpace(maBP) && (nv == null || !string.Equals(nv.MaBP, maBP.Trim(), StringComparison.OrdinalIgnoreCase)))
                    continue;
                caMap.TryGetValue(pc.MaCa, out var ca);
                ccMap.TryGetValue(pc.MaPC, out var cc);

                var dong = new DongChamCong
                {
                    MaPC = pc.MaPC,
                    Ngay = pc.Ngay,
                    MaNV = pc.MaNV,
                    HoTen = nv?.HoTen ?? pc.MaNV,
                    TenBoPhan = nv?.TenBoPhan ?? "(Không rõ)",
                    MaCa = pc.MaCa,
                    TenCa = ca?.TenCa ?? pc.MaCa,
                    KhungGio = ca?.KhungGio ?? "",
                    MauCa = ca?.MauHienThi ?? "#94A3B8"
                };
                if (cc != null)
                {
                    dong.MaCC = cc.MaCC;
                    dong.GioVao = cc.GioVao;
                    dong.GioRa = cc.GioRa;
                    dong.TrangThai = cc.TrangThai;
                    dong.SoPhutMuon = cc.SoPhutMuon;
                    dong.SoPhutVeSom = cc.SoPhutVeSom;
                    dong.SoGioLam = cc.SoGioLam;
                    dong.SoGioTangCa = cc.SoGioTangCa;
                    dong.GhiChu = cc.GhiChu;
                }
                ds.Add(dong);
            }

            return ds.OrderBy(d => caMap.TryGetValue(d.MaCa, out var c) ? c.GioBatDau : TimeSpan.Zero)
                     .ThenBy(d => d.TenBoPhan, StringComparer.CurrentCulture)
                     .ThenBy(d => d.HoTen, StringComparer.CurrentCulture)
                     .ToList();
        }

        public ChamCong LayTheoPhanCa(string maPC)
        {
            if (string.IsNullOrWhiteSpace(maPC)) return null;
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT MaCC, MaPC, MaNV, MaCa, Ngay, GioVao, GioRa, TrangThai, SoPhutMuon, SoPhutVeSom, SoGioLam, SoGioTangCa, GhiChu
FROM dbo.ChamCong WHERE MaPC = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", maPC.Trim().ToUpperInvariant());
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public ChamCong GhiNhan(string maPC, TimeSpan? gioVao, TimeSpan? gioRa, TrangThaiChamCong? trangThaiNghi,
            string ghiChu, decimal? soGioTangCaDieuChinh = null)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.ChamCong);
            var pc = _pcSvc.LayTheoMa(maPC);
            if (pc == null) throw new BusinessException("Không tìm thấy phân ca " + maPC + ".");
            if (pc.Ngay.Date > DateTime.Today)
                throw new BusinessException("Không thể chấm công cho ca của ngày trong tương lai.");
            if (_pcSvc.ThangDaKhoaLuong(pc.Ngay))
                throw new BusinessException($"Tháng {pc.Ngay:MM/yyyy} đã chốt bảng lương — không thể thay đổi dữ liệu chấm công.");

            var ca = _caSvc.LayTheoMa(pc.MaCa);
            if (ca == null) throw new BusinessException($"Ca {pc.MaCa} của phân ca này không còn tồn tại.");

            if (trangThaiNghi.HasValue && trangThaiNghi.Value.LaCoMat()) trangThaiNghi = null;
            bool laNghi = trangThaiNghi.HasValue;
            if (laNghi)
            {
                gioVao = null;
                gioRa = null;
            }
            gioVao = CatGiay(gioVao);
            gioRa = CatGiay(gioRa);

            var cauHinh = _chSvc.Lay();
            var kq = QuyTac.TinhCong(ca, pc.Ngay, gioVao, gioRa, trangThaiNghi, cauHinh);

            if (soGioTangCaDieuChinh.HasValue)
            {
                decimal tc = soGioTangCaDieuChinh.Value;
                if (laNghi || !gioRa.HasValue)
                    throw new BusinessException("Chỉ điều chỉnh giờ tăng ca khi nhân viên đã chấm đủ giờ vào và giờ ra.");
                if (tc < 0 || tc > 12 || tc * 2 != Math.Truncate(tc * 2))
                    throw new BusinessException("Số giờ tăng ca phải từ 0 đến 12 và là bội số của 0,5 giờ.");
                kq.SoGioTangCa = tc;
            }

            ghiChu = QuyTac.ChuanHoaChuoi(ghiChu);
            if (ghiChu != null && ghiChu.Length > 500) throw new BusinessException("Ghi chú tối đa 500 ký tự.");

            ChamCong cu = LayTheoPhanCa(pc.MaPC);
            ChamCong moi;
            using (var conn = _factory.OpenPrimary())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    string maCC = cu != null ? cu.MaCC : WebHelpers.TaoMaTiepTheoSql(conn, tran, "ChamCong", "MaCC", "CC", 6);
                    moi = new ChamCong
                    {
                        MaCC = maCC,
                        MaPC = pc.MaPC,
                        MaNV = pc.MaNV,
                        MaCa = pc.MaCa,
                        Ngay = pc.Ngay.Date,
                        GioVao = gioVao,
                        GioRa = gioRa,
                        TrangThai = kq.TrangThai,
                        SoPhutMuon = kq.SoPhutMuon,
                        SoPhutVeSom = kq.SoPhutVeSom,
                        SoGioLam = kq.SoGioLam,
                        SoGioTangCa = kq.SoGioTangCa,
                        GhiChu = ghiChu
                    };

                    if (cu != null)
                    {
                        using var cmd = new SqlCommand(@"
UPDATE dbo.ChamCong SET GioVao = @Vao, GioRa = @Ra, TrangThai = @TT,
    SoPhutMuon = @Muon, SoPhutVeSom = @Som, SoGioLam = @Lam, SoGioTangCa = @OT, GhiChu = @GhiChu
WHERE MaCC = @MaCC", conn, tran);
                        GanThamSo(cmd, moi);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        using var cmd = new SqlCommand(@"
INSERT INTO dbo.ChamCong (MaCC, MaPC, MaNV, MaCa, Ngay, GioVao, GioRa, TrangThai, SoPhutMuon, SoPhutVeSom, SoGioLam, SoGioTangCa, GhiChu)
VALUES (@MaCC, @MaPC, @MaNV, @MaCa, @Ngay, @Vao, @Ra, @TT, @Muon, @Som, @Lam, @OT, @GhiChu)", conn, tran);
                        GanThamSo(cmd, moi);
                        cmd.ExecuteNonQuery();
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }

            _mirror.DongBoChamCongRaXml();
            return moi;
        }

        public ChamCong ChamVao(string maPC, TimeSpan gio)
        {
            var cu = LayTheoPhanCa(maPC);
            bool coMat = cu != null && cu.TrangThai.LaCoMat();
            return GhiNhan(maPC, gio, coMat ? cu.GioRa : null, null, cu?.GhiChu);
        }

        public ChamCong ChamRa(string maPC, TimeSpan gio)
        {
            var cu = LayTheoPhanCa(maPC);
            if (cu == null || !cu.GioVao.HasValue)
                throw new BusinessException("Nhân viên chưa chấm giờ vào cho ca này.");
            return GhiNhan(maPC, cu.GioVao, gio, null, cu.GhiChu);
        }

        public void XoaChamCong(string maPC)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.ChamCong);
            var cc = LayTheoPhanCa(maPC);
            if (cc == null) throw new BusinessException("Ca này chưa có dữ liệu chấm công.");
            if (_pcSvc.ThangDaKhoaLuong(cc.Ngay))
                throw new BusinessException($"Tháng {cc.Ngay:MM/yyyy} đã chốt bảng lương — không thể xóa dữ liệu chấm công.");

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("DELETE FROM dbo.ChamCong WHERE MaCC = @Id", conn))
            {
                cmd.Parameters.AddWithValue("@Id", cc.MaCC);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoChamCongRaXml();
        }

        public KetQuaThaoTac DienDungGio(DateTime ngay, string maCa = null, string maBP = null)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.ChamCong);
            ngay = ngay.Date;
            if (ngay > DateTime.Today) throw new BusinessException("Không thể chấm công cho ngày trong tương lai.");
            if (_pcSvc.ThangDaKhoaLuong(ngay))
                throw new BusinessException($"Tháng {ngay:MM/yyyy} đã chốt bảng lương — không thể thay đổi dữ liệu chấm công.");

            var cauHinh = _chSvc.Lay();
            var caMap = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var kq = new KetQuaThaoTac();
            var danhSach = LayBangChamCongNgay(ngay, maCa, maBP).Where(x => !x.DaChamCong).ToList();
            DateTime bayGio = DateTime.Now;

            using (var conn = _factory.OpenPrimary())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    var keys = new List<string>();
                    using (var cmdK = new SqlCommand("SELECT MaCC FROM dbo.ChamCong", conn, tran))
                    using (var rK = cmdK.ExecuteReader())
                        while (rK.Read()) keys.Add(rK.GetString(0));
                    int so = QuyTac.LaySoLonNhat(keys, "CC");

                    foreach (var d in danhSach)
                    {
                        if (!caMap.TryGetValue(d.MaCa, out var ca))
                        {
                            kq.SoBoQua++;
                            kq.ChiTiet.Add(WebHelpers.MoTaPhanCa(d.Ngay, d.HoTen, d.TenCa, "ca không còn tồn tại"));
                            continue;
                        }
                        QuyTac.LayKhungCa(ca, ngay, out var _, out var ketThuc);
                        if (ketThuc > bayGio)
                        {
                            kq.SoBoQua++;
                            kq.ChiTiet.Add(WebHelpers.MoTaPhanCa(d.Ngay, d.HoTen, d.TenCa, "ca chưa kết thúc"));
                            continue;
                        }
                        var ct = QuyTac.TinhCong(ca, ngay, ca.GioBatDau, ca.GioKetThuc, null, cauHinh);
                        var cc = new ChamCong
                        {
                            MaCC = QuyTac.DinhDangMa("CC", ++so, 6),
                            MaPC = d.MaPC,
                            MaNV = d.MaNV,
                            MaCa = d.MaCa,
                            Ngay = ngay,
                            GioVao = ca.GioBatDau,
                            GioRa = ca.GioKetThuc,
                            TrangThai = ct.TrangThai,
                            SoPhutMuon = ct.SoPhutMuon,
                            SoPhutVeSom = ct.SoPhutVeSom,
                            SoGioLam = ct.SoGioLam,
                            SoGioTangCa = ct.SoGioTangCa
                        };
                        using var ins = new SqlCommand(@"
INSERT INTO dbo.ChamCong (MaCC, MaPC, MaNV, MaCa, Ngay, GioVao, GioRa, TrangThai, SoPhutMuon, SoPhutVeSom, SoGioLam, SoGioTangCa, GhiChu)
VALUES (@MaCC, @MaPC, @MaNV, @MaCa, @Ngay, @Vao, @Ra, @TT, @Muon, @Som, @Lam, @OT, @GhiChu)", conn, tran);
                        GanThamSo(ins, cc);
                        ins.ExecuteNonQuery();
                        kq.SoThanhCong++;
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
            if (kq.SoThanhCong > 0) _mirror.DongBoChamCongRaXml();
            return kq;
        }

        public List<ChamCong> DocChamCongTheoThang(int thang, int nam)
            => DocChamCongTheoKhoang(QuyTac.DauThang(thang, nam), QuyTac.CuoiThang(thang, nam));

        public List<DongTongHopChamCong> LayTongHopThang(int thang, int nam, string maBP = null)
        {
            DateTime tu = QuyTac.DauThang(thang, nam);
            DateTime den = QuyTac.CuoiThang(thang, nam);
            DateTime bayGio = DateTime.Now;

            var caMap = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var phanCa = _pcSvc.LayTheoKhoang(tu, den);
            var chamCong = DocChamCongTheoKhoang(tu, den);
            var daChamPc = new HashSet<string>(chamCong.Select(c => c.MaPC), StringComparer.OrdinalIgnoreCase);

            var pcTheoNv = phanCa.GroupBy(p => p.MaNV, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);
            var ccTheoNv = chamCong.GroupBy(c => c.MaNV, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            IEnumerable<NhanVien> dsNv = _nvSvc.LayTatCa()
                .Where(n => n.TrangThai == TrangThaiNhanVien.DangLam || pcTheoNv.ContainsKey(n.MaNV) || ccTheoNv.ContainsKey(n.MaNV));
            if (!string.IsNullOrWhiteSpace(maBP))
                dsNv = dsNv.Where(n => string.Equals(n.MaBP, maBP.Trim(), StringComparison.OrdinalIgnoreCase));

            var ds = new List<DongTongHopChamCong>();
            foreach (var nv in dsNv.OrderBy(n => n.TenBoPhan, StringComparer.CurrentCulture).ThenBy(n => n.MaNV, StringComparer.Ordinal))
            {
                var pcs = pcTheoNv.TryGetValue(nv.MaNV, out var pList) ? pList : new List<PhanCa>();
                var ccs = ccTheoNv.TryGetValue(nv.MaNV, out var cList) ? cList : new List<ChamCong>();

                int chuaCham = 0;
                foreach (var p in pcs)
                {
                    if (daChamPc.Contains(p.MaPC)) continue;
                    bool daQua = false;
                    if (caMap.TryGetValue(p.MaCa, out var ca))
                    {
                        QuyTac.LayKhungCa(ca, p.Ngay, out _, out var kt);
                        daQua = kt <= bayGio;
                    }
                    else
                    {
                        daQua = p.Ngay.Date < DateTime.Today;
                    }
                    if (daQua) chuaCham++;
                }

                decimal ngayCong = 0m;
                foreach (var cc in ccs.Where(c => c.TrangThai.LaCoMat()))
                {
                    decimal tl = caMap.TryGetValue(cc.MaCa, out var ca) && ca.ThoiLuongGio > 0 ? ca.ThoiLuongGio : 8m;
                    ngayCong += Math.Min(1m, cc.SoGioLam / tl);
                }

                var dong = new DongTongHopChamCong
                {
                    MaNV = nv.MaNV,
                    HoTen = nv.HoTen,
                    TenBoPhan = nv.TenBoPhan,
                    SoCaPhan = pcs.Count,
                    SoCaDiLam = ccs.Count(c => c.TrangThai.LaCoMat()),
                    DungGio = ccs.Count(c => c.TrangThai == TrangThaiChamCong.DungGio),
                    DiMuon = ccs.Count(c => c.TrangThai.LaDiMuon()),
                    VeSom = ccs.Count(c => c.TrangThai.LaVeSom()),
                    NghiCoPhep = ccs.Count(c => c.TrangThai == TrangThaiChamCong.NghiCoPhep),
                    NghiKhongPhep = ccs.Count(c => c.TrangThai == TrangThaiChamCong.NghiKhongPhep),
                    ChuaCham = chuaCham,
                    TongPhutMuon = ccs.Where(c => c.TrangThai.LaDiMuon()).Sum(c => c.SoPhutMuon),
                    TongGioLam = ccs.Sum(c => c.SoGioLam),
                    TongGioTangCa = ccs.Sum(c => c.SoGioTangCa),
                    NgayCong = Math.Round(ngayCong, 2, MidpointRounding.AwayFromZero)
                };
                dong.TyLeDungGio = dong.SoCaDiLam > 0
                    ? Math.Round(dong.DungGio * 100m / dong.SoCaDiLam, 1, MidpointRounding.AwayFromZero)
                    : 0m;
                ds.Add(dong);
            }
            return ds;
        }

        public BangChamCongThang LayBangChamCongThang(int thang, int nam, string maBP = null)
        {
            DateTime tu = QuyTac.DauThang(thang, nam);
            DateTime den = QuyTac.CuoiThang(thang, nam);
            int soNgay = DateTime.DaysInMonth(nam, thang);
            DateTime bayGio = DateTime.Now;

            var caMap = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var phanCa = _pcSvc.LayTheoKhoang(tu, den);
            var ccTheoPc = DocChamCongTheoKhoang(tu, den).ToDictionary(c => c.MaPC, StringComparer.OrdinalIgnoreCase);

            var pcTheoNv = phanCa.GroupBy(p => p.MaNV, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            IEnumerable<NhanVien> dsNv = _nvSvc.LayTatCa()
                .Where(n => n.TrangThai == TrangThaiNhanVien.DangLam || pcTheoNv.ContainsKey(n.MaNV));
            if (!string.IsNullOrWhiteSpace(maBP))
                dsNv = dsNv.Where(n => string.Equals(n.MaBP, maBP.Trim(), StringComparison.OrdinalIgnoreCase));

            var bang = new BangChamCongThang { Thang = thang, Nam = nam, SoNgay = soNgay };
            foreach (var nv in dsNv.OrderBy(n => n.TenBoPhan, StringComparer.CurrentCulture).ThenBy(n => n.MaNV, StringComparer.Ordinal))
            {
                var dong = new DongBangChamCong
                {
                    MaNV = nv.MaNV,
                    HoTen = nv.HoTen,
                    TenBoPhan = nv.TenBoPhan,
                    KyHieu = new string[soNgay + 1]
                };
                pcTheoNv.TryGetValue(nv.MaNV, out var pcNv);

                decimal ngayCong = 0;
                int lanMuon = 0, ngayNghi = 0;
                decimal tangCa = 0;

                if (pcNv != null)
                {
                    for (int d = 1; d <= soNgay; d++)
                    {
                        var trongNgay = pcNv.Where(p => p.Ngay.Day == d).ToList();
                        if (trongNgay.Count == 0) { dong.KyHieu[d] = ""; continue; }

                        var kh = new List<string>();
                        foreach (var pc in trongNgay)
                        {
                            caMap.TryGetValue(pc.MaCa, out var ca);
                            if (ccTheoPc.TryGetValue(pc.MaPC, out var cc))
                            {
                                kh.Add(cc.TrangThai.KyHieu());
                                if (cc.TrangThai.LaCoMat())
                                {
                                    decimal tl = ca != null && ca.ThoiLuongGio > 0 ? ca.ThoiLuongGio : 8m;
                                    ngayCong += Math.Min(1m, cc.SoGioLam / tl);
                                    if (cc.TrangThai.LaDiMuon()) lanMuon++;
                                    tangCa += cc.SoGioTangCa;
                                }
                                else ngayNghi++;
                            }
                            else
                            {
                                bool daQua = false;
                                if (ca != null)
                                {
                                    QuyTac.LayKhungCa(ca, pc.Ngay, out _, out var kt);
                                    daQua = kt <= bayGio;
                                }
                                else daQua = pc.Ngay.Date < DateTime.Today;
                                kh.Add(daQua ? "?" : "-");
                            }
                        }
                        dong.KyHieu[d] = string.Join("/", kh);
                    }
                }
                else
                {
                    for (int d = 1; d <= soNgay; d++) dong.KyHieu[d] = "";
                }

                dong.NgayCong = Math.Round(ngayCong, 2, MidpointRounding.AwayFromZero);
                dong.SoLanDiMuon = lanMuon;
                dong.SoNgayNghi = ngayNghi;
                dong.SoGioTangCa = Math.Round(tangCa, 2, MidpointRounding.AwayFromZero);
                bang.Dong.Add(dong);
            }
            return bang;
        }

        private List<ChamCong> DocChamCongTheoKhoang(DateTime tu, DateTime den)
        {
            var ds = new List<ChamCong>();
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT MaCC, MaPC, MaNV, MaCa, Ngay, GioVao, GioRa, TrangThai, SoPhutMuon, SoPhutVeSom, SoGioLam, SoGioTangCa, GhiChu
FROM dbo.ChamCong WHERE Ngay >= @Tu AND Ngay <= @Den ORDER BY Ngay, MaCC", conn);
            cmd.Parameters.AddWithValue("@Tu", tu.Date);
            cmd.Parameters.AddWithValue("@Den", den.Date);
            using var r = cmd.ExecuteReader();
            while (r.Read()) ds.Add(Map(r));
            return ds;
        }

        private static ChamCong Map(SqlDataReader r) => new ChamCong
        {
            MaCC = r.GetString(0),
            MaPC = r.GetString(1),
            MaNV = r.GetString(2),
            MaCa = r.GetString(3),
            Ngay = r.GetDateTime(4).Date,
            GioVao = WebHelpers.ParseGioTuyChon(WebHelpers.Str(r, 5)),
            GioRa = WebHelpers.ParseGioTuyChon(WebHelpers.Str(r, 6)),
            TrangThai = Enum.TryParse<TrangThaiChamCong>(r.GetString(7), true, out var tt) ? tt : TrangThaiChamCong.DungGio,
            SoPhutMuon = r.GetInt32(8),
            SoPhutVeSom = r.GetInt32(9),
            SoGioLam = r.GetDecimal(10),
            SoGioTangCa = r.GetDecimal(11),
            GhiChu = WebHelpers.Str(r, 12)
        };

        private static void GanThamSo(SqlCommand cmd, ChamCong cc)
        {
            cmd.Parameters.AddWithValue("@MaCC", cc.MaCC);
            cmd.Parameters.AddWithValue("@MaPC", cc.MaPC);
            cmd.Parameters.AddWithValue("@MaNV", cc.MaNV);
            cmd.Parameters.AddWithValue("@MaCa", cc.MaCa);
            cmd.Parameters.AddWithValue("@Ngay", cc.Ngay.Date);
            cmd.Parameters.AddWithValue("@Vao", cc.GioVao.HasValue ? cc.GioVao.Value.ToString(@"hh\:mm", Inv) : DBNull.Value);
            cmd.Parameters.AddWithValue("@Ra", cc.GioRa.HasValue ? cc.GioRa.Value.ToString(@"hh\:mm", Inv) : DBNull.Value);
            cmd.Parameters.AddWithValue("@TT", cc.TrangThai.ToString());
            cmd.Parameters.AddWithValue("@Muon", cc.SoPhutMuon);
            cmd.Parameters.AddWithValue("@Som", cc.SoPhutVeSom);
            cmd.Parameters.AddWithValue("@Lam", cc.SoGioLam);
            cmd.Parameters.AddWithValue("@OT", cc.SoGioTangCa);
            cmd.Parameters.AddWithValue("@GhiChu", WebHelpers.DbVal(cc.GhiChu));
        }

        private static TimeSpan? CatGiay(TimeSpan? t)
            => t.HasValue ? new TimeSpan(t.Value.Hours, t.Value.Minutes, 0) : null;
    }
}
