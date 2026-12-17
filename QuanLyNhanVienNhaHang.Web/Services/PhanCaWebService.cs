using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class PhanCaWebService
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly SemaphoreSlim ShiftConcurrencyLock = new SemaphoreSlim(1, 1);

        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly NhanVienWebService _nvSvc;
        private readonly CaLamWebService _caSvc;
        private readonly WebPermissionGuard _guard;

        public PhanCaWebService(SqlConnectionFactory factory, XmlMirrorService mirror,
            NhanVienWebService nvSvc, CaLamWebService caSvc, WebPermissionGuard guard)
        {
            _factory = factory;
            _mirror = mirror;
            _nvSvc = nvSvc;
            _caSvc = caSvc;
            _guard = guard;
        }

        public bool ThangDaKhoaLuong(DateTime ngay)
        {
            using var conn = _factory.OpenPrimary();
            return ThangDaKhoaLuongSql(conn, null, ngay.Month, ngay.Year);
        }

        public LichTuan LayLichTuan(DateTime ngayTrongTuan, string maBP = null)
        {
            DateTime tu = QuyTac.DauTuan(ngayTrongTuan);
            DateTime den = tu.AddDays(6);
            var dsCa = _caSvc.LayTatCa();
            var caTheoMa = dsCa.ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);

            var phanCa = LayTheoKhoang(tu, den);
            var chamCongTheoPc = new Dictionary<string, TrangThaiChamCong>(StringComparer.OrdinalIgnoreCase);
            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand("SELECT MaPC, TrangThai FROM dbo.ChamCong WHERE Ngay >= @Tu AND Ngay <= @Den", conn))
            {
                cmd.Parameters.AddWithValue("@Tu", tu);
                cmd.Parameters.AddWithValue("@Den", den);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    if (Enum.TryParse<TrangThaiChamCong>(r.GetString(1), true, out var tt))
                        chamCongTheoPc[r.GetString(0)] = tt;
                }
            }

            var lich = new LichTuan { TuNgay = tu, DenNgay = den, DanhSachCa = dsCa };
            foreach (var pc in phanCa)
            {
                string k = LichTuan.Khoa(pc.Ngay, pc.MaCa);
                lich.SoNguoiTheoNgayCa[k] = lich.SoNguoiTheoNgayCa.TryGetValue(k, out int n) ? n + 1 : 1;
            }

            var coCa = new HashSet<string>(phanCa.Select(p => p.MaNV), StringComparer.OrdinalIgnoreCase);
            var theoNhanVien = phanCa.GroupBy(p => p.MaNV, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            IEnumerable<NhanVien> dsNv = _nvSvc.LayTatCa()
                .Where(n => n.TrangThai == TrangThaiNhanVien.DangLam || coCa.Contains(n.MaNV));
            if (!string.IsNullOrWhiteSpace(maBP))
                dsNv = dsNv.Where(n => string.Equals(n.MaBP, maBP.Trim(), StringComparison.OrdinalIgnoreCase));

            foreach (var nv in dsNv.OrderBy(n => n.MaBP, StringComparer.Ordinal).ThenBy(n => n.MaNV, StringComparer.Ordinal))
            {
                var dong = new DongLichTuan { NhanVien = nv, TenBoPhan = nv.TenBoPhan };
                theoNhanVien.TryGetValue(nv.MaNV, out var cuaNV);

                for (int i = 0; i < 7; i++)
                {
                    DateTime ngay = tu.AddDays(i);
                    var o = new OLichTuan { Ngay = ngay };
                    if (cuaNV != null)
                    {
                        var trongNgay = cuaNV.Where(p => p.Ngay == ngay)
                            .OrderBy(p => caTheoMa.TryGetValue(p.MaCa, out var c) ? c.GioBatDau : TimeSpan.Zero);
                        foreach (var pc in trongNgay)
                        {
                            caTheoMa.TryGetValue(pc.MaCa, out var ca);
                            bool daCham = chamCongTheoPc.TryGetValue(pc.MaPC, out var tt);
                            o.Ca.Add(new PhanCaTrongO
                            {
                                MaPC = pc.MaPC,
                                MaCa = pc.MaCa,
                                TenCa = ca?.TenCa ?? pc.MaCa,
                                MauCa = ca?.MauHienThi ?? "#94A3B8",
                                DaChamCong = daCham,
                                TrangThai = daCham ? tt : null
                            });
                        }
                    }
                    dong.O.Add(o);
                }
                lich.Dong.Add(dong);
            }
            return lich;
        }

        public List<PhanCa> LayTheoKhoang(DateTime tuNgay, DateTime denNgay)
        {
            var ds = new List<PhanCa>();
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT MaPC, MaNV, MaCa, Ngay, GhiChu FROM dbo.PhanCa WHERE Ngay >= @Tu AND Ngay <= @Den ORDER BY Ngay, MaPC", conn);
            cmd.Parameters.AddWithValue("@Tu", tuNgay.Date);
            cmd.Parameters.AddWithValue("@Den", denNgay.Date);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ds.Add(new PhanCa
                {
                    MaPC = r.GetString(0),
                    MaNV = r.GetString(1),
                    MaCa = r.GetString(2),
                    Ngay = r.GetDateTime(3).Date,
                    GhiChu = WebHelpers.Str(r, 4)
                });
            }
            return ds;
        }

        public PhanCa LayTheoMa(string maPC)
        {
            if (string.IsNullOrWhiteSpace(maPC)) return null;
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand("SELECT MaPC, MaNV, MaCa, Ngay, GhiChu FROM dbo.PhanCa WHERE MaPC = @Ma", conn);
            cmd.Parameters.AddWithValue("@Ma", maPC.Trim().ToUpperInvariant());
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new PhanCa
            {
                MaPC = r.GetString(0),
                MaNV = r.GetString(1),
                MaCa = r.GetString(2),
                Ngay = r.GetDateTime(3).Date,
                GhiChu = WebHelpers.Str(r, 4)
            };
        }

        /// <summary>
        /// Phân một nhân viên vào một ca trong ngày. Bảo vệ đồng thời bằng Semaphore + SQL Serializable Transaction
        /// để 2 quản lý bấm phân cùng lúc không bao giờ vượt định biên hoặc tạo bản ghi trùng.
        /// </summary>
        public PhanCa PhanCong(string maNV, string maCa, DateTime ngay, string ghiChu = null)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.PhanCa);
            ngay = ngay.Date;
            maNV = (maNV ?? "").Trim().ToUpperInvariant();
            maCa = (maCa ?? "").Trim().ToUpperInvariant();
            ghiChu = QuyTac.ChuanHoaChuoi(ghiChu);
            if (ghiChu != null && ghiChu.Length > 500)
                throw new BusinessException("Ghi chú tối đa 500 ký tự.");

            PhanCa created;
            ShiftConcurrencyLock.Wait();
            try
            {
                using var conn = _factory.OpenPrimary();
                using var tran = conn.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    var tatCaNv = _nvSvc.LayTatCa().ToDictionary(x => x.MaNV, StringComparer.OrdinalIgnoreCase);
                    var tatCaCa = _caSvc.LayTatCa().ToDictionary(x => x.MaCa, StringComparer.OrdinalIgnoreCase);
                    var hienCo = DocPhanCaTrongKhoangLock(conn, tran, ngay.AddDays(-1), ngay.AddDays(1));

                    var loi = KiemTraQuyTac7Buoc(conn, tran, tatCaNv, tatCaCa, hienCo, maNV, maCa, ngay);
                    WebHelpers.NemNeuCoLoi(loi);

                    string maPC = WebHelpers.TaoMaTiepTheoSql(conn, tran, "PhanCa", "MaPC", "PC", 6);
                    using (var ins = new SqlCommand(@"
INSERT INTO dbo.PhanCa (MaPC, MaNV, MaCa, Ngay, GhiChu) VALUES (@MaPC, @MaNV, @MaCa, @Ngay, @GhiChu)", conn, tran))
                    {
                        ins.Parameters.AddWithValue("@MaPC", maPC);
                        ins.Parameters.AddWithValue("@MaNV", maNV);
                        ins.Parameters.AddWithValue("@MaCa", maCa);
                        ins.Parameters.AddWithValue("@Ngay", ngay);
                        ins.Parameters.AddWithValue("@GhiChu", WebHelpers.DbVal(ghiChu));
                        ins.ExecuteNonQuery();
                    }

                    tran.Commit();
                    created = new PhanCa { MaPC = maPC, MaNV = maNV, MaCa = maCa, Ngay = ngay, GhiChu = ghiChu };
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
            finally
            {
                ShiftConcurrencyLock.Release();
            }

            _mirror.DongBoPhanCaRaXml();
            return created;
        }

        public KetQuaThaoTac PhanCaHangLoat(IList<string> dsMaNV, IList<string> dsMaCa, DateTime tuNgay, DateTime denNgay, IList<DayOfWeek> cacThu)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.PhanCa);
            tuNgay = tuNgay.Date;
            denNgay = denNgay.Date;
            var loiDauVao = new List<string>();
            if (dsMaNV == null || dsMaNV.Count == 0) loiDauVao.Add("Vui lòng chọn ít nhất một nhân viên.");
            if (dsMaCa == null || dsMaCa.Count == 0) loiDauVao.Add("Vui lòng chọn ít nhất một ca.");
            if (cacThu == null || cacThu.Count == 0) loiDauVao.Add("Vui lòng chọn ít nhất một thứ trong tuần.");
            if (tuNgay > denNgay) loiDauVao.Add("Từ ngày phải trước hoặc bằng đến ngày.");
            else if ((denNgay - tuNgay).TotalDays > 61) loiDauVao.Add("Mỗi lần chỉ phân hàng loạt tối đa 62 ngày.");
            WebHelpers.NemNeuCoLoi(loiDauVao);

            var thuSet = new HashSet<DayOfWeek>(cacThu);
            var cacNgay = new List<DateTime>();
            for (DateTime d = tuNgay; d <= denNgay; d = d.AddDays(1))
                if (thuSet.Contains(d.DayOfWeek)) cacNgay.Add(d);

            var yeuCau = (from ngay in cacNgay
                          from maNV in dsMaNV.Select(x => (x ?? "").Trim().ToUpperInvariant()).Distinct()
                          from maCa in dsMaCa.Select(x => (x ?? "").Trim().ToUpperInvariant()).Distinct()
                          select new PhanCa { MaNV = maNV, MaCa = maCa, Ngay = ngay }).ToList();

            var kq = ThemTheoLo(tuNgay.AddDays(-1), denNgay.AddDays(1), yeuCau);
            return kq;
        }

        public void HuyPhanCa(string maPC)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.PhanCa);
            var pc = LayTheoMa(maPC);
            if (pc == null) throw new BusinessException("Không tìm thấy phân ca " + maPC + ".");

            using (var conn = _factory.OpenPrimary())
            {
                using (var chk = new SqlCommand("SELECT COUNT(1) FROM dbo.ChamCong WHERE MaPC = @Id", conn))
                {
                    chk.Parameters.AddWithValue("@Id", pc.MaPC);
                    if (Convert.ToInt32(chk.ExecuteScalar(), Inv) > 0)
                        throw new BusinessException("Ca này đã được chấm công — hãy xóa chấm công trước khi hủy phân ca.");
                }
                if (ThangDaKhoaLuongSql(conn, null, pc.Ngay.Month, pc.Ngay.Year))
                    throw new BusinessException($"Tháng {pc.Ngay:MM/yyyy} đã chốt bảng lương — không thể thay đổi lịch phân ca.");

                using var del = new SqlCommand("DELETE FROM dbo.PhanCa WHERE MaPC = @Id", conn);
                del.Parameters.AddWithValue("@Id", pc.MaPC);
                del.ExecuteNonQuery();
            }
            _mirror.DongBoPhanCaRaXml();
        }

        public KetQuaThaoTac SaoChepTuan(DateTime ngayTuanNguon, DateTime ngayTuanDich, string maBP = null)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.PhanCa);
            DateTime nguon = QuyTac.DauTuan(ngayTuanNguon);
            DateTime dich = QuyTac.DauTuan(ngayTuanDich);
            if (nguon == dich) throw new BusinessException("Tuần nguồn và tuần đích phải khác nhau.");

            var dsNguon = LayTheoKhoang(nguon, nguon.AddDays(6));
            if (!string.IsNullOrWhiteSpace(maBP))
            {
                var thuocBp = new HashSet<string>(_nvSvc.TimKiem(null, maBP).Select(n => n.MaNV), StringComparer.OrdinalIgnoreCase);
                dsNguon = dsNguon.Where(p => thuocBp.Contains(p.MaNV)).ToList();
            }
            if (dsNguon.Count == 0)
                throw new BusinessException($"Tuần {nguon:dd/MM} – {nguon.AddDays(6):dd/MM/yyyy} chưa có lịch phân ca để sao chép.");

            int lech = (int)(dich - nguon).TotalDays;
            var yeuCau = dsNguon.Select(p => new PhanCa
            {
                MaNV = p.MaNV,
                MaCa = p.MaCa,
                Ngay = p.Ngay.AddDays(lech),
                GhiChu = p.GhiChu
            }).ToList();

            return ThemTheoLo(dich.AddDays(-1), dich.AddDays(7), yeuCau);
        }

        public KetQuaThaoTac XoaLichTuan(DateTime ngayTrongTuan, string maBP = null)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.PhanCa);
            DateTime tu = QuyTac.DauTuan(ngayTrongTuan);
            DateTime den = tu.AddDays(6);
            var ds = LayTheoKhoang(tu, den);
            var nvMap = _nvSvc.LayTatCa().ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);
            var caMap = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(maBP))
                ds = ds.Where(p => nvMap.TryGetValue(p.MaNV, out var nv) && string.Equals(nv.MaBP, maBP.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();

            var kq = new KetQuaThaoTac();
            using (var conn = _factory.OpenPrimary())
            {
                var daCham = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (var cmd = new SqlCommand("SELECT MaPC FROM dbo.ChamCong WHERE Ngay >= @Tu AND Ngay <= @Den", conn))
                {
                    cmd.Parameters.AddWithValue("@Tu", tu);
                    cmd.Parameters.AddWithValue("@Den", den);
                    using var r = cmd.ExecuteReader();
                    while (r.Read()) daCham.Add(r.GetString(0));
                }

                var canXoa = new List<string>();
                foreach (var pc in ds)
                {
                    string lyDo = daCham.Contains(pc.MaPC)
                        ? "đã chấm công"
                        : ThangDaKhoaLuongSql(conn, null, pc.Ngay.Month, pc.Ngay.Year) ? "tháng đã chốt lương" : null;
                    if (lyDo == null)
                    {
                        canXoa.Add(pc.MaPC);
                    }
                    else
                    {
                        kq.SoBoQua++;
                        string tenNv = nvMap.TryGetValue(pc.MaNV, out var nv) ? nv.HoTen : pc.MaNV;
                        string tenCa = caMap.TryGetValue(pc.MaCa, out var ca) ? ca.TenCa : pc.MaCa;
                        if (kq.ChiTiet.Count < 40) kq.ChiTiet.Add(WebHelpers.MoTaPhanCa(pc.Ngay, tenNv, tenCa, lyDo));
                    }
                }

                if (canXoa.Count > 0)
                {
                    using var tran = conn.BeginTransaction();
                    foreach (string id in canXoa)
                    {
                        using var del = new SqlCommand("DELETE FROM dbo.PhanCa WHERE MaPC = @Id", conn, tran);
                        del.Parameters.AddWithValue("@Id", id);
                        kq.SoThanhCong += del.ExecuteNonQuery();
                    }
                    tran.Commit();
                }
            }
            if (kq.SoThanhCong > 0) _mirror.DongBoPhanCaRaXml();
            return kq;
        }

        private KetQuaThaoTac ThemTheoLo(DateTime tuKhoang, DateTime denKhoang, IList<PhanCa> yeuCau)
        {
            var kq = new KetQuaThaoTac();
            ShiftConcurrencyLock.Wait();
            try
            {
                using var conn = _factory.OpenPrimary();
                using var tran = conn.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    var tatCaNv = _nvSvc.LayTatCa().ToDictionary(x => x.MaNV, StringComparer.OrdinalIgnoreCase);
                    var tatCaCa = _caSvc.LayTatCa().ToDictionary(x => x.MaCa, StringComparer.OrdinalIgnoreCase);
                    var hienCo = DocPhanCaTrongKhoangLock(conn, tran, tuKhoang, denKhoang);
                    int maxSo = LayMaxSoPcSql(conn, tran);

                    foreach (var pc in yeuCau)
                    {
                        var loi = KiemTraQuyTac7Buoc(conn, tran, tatCaNv, tatCaCa, hienCo, pc.MaNV, pc.MaCa, pc.Ngay);
                        if (loi.Count > 0)
                        {
                            kq.SoBoQua++;
                            if (kq.ChiTiet.Count < 40) kq.ChiTiet.Add($"{pc.Ngay:dd/MM}: {loi[0]}");
                            continue;
                        }
                        pc.MaPC = QuyTac.DinhDangMa("PC", ++maxSo, 6);
                        hienCo.Add(pc);
                        using var ins = new SqlCommand("INSERT INTO dbo.PhanCa (MaPC, MaNV, MaCa, Ngay, GhiChu) VALUES (@MaPC, @MaNV, @MaCa, @Ngay, @GhiChu)", conn, tran);
                        ins.Parameters.AddWithValue("@MaPC", pc.MaPC);
                        ins.Parameters.AddWithValue("@MaNV", pc.MaNV);
                        ins.Parameters.AddWithValue("@MaCa", pc.MaCa);
                        ins.Parameters.AddWithValue("@Ngay", pc.Ngay.Date);
                        ins.Parameters.AddWithValue("@GhiChu", WebHelpers.DbVal(pc.GhiChu));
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
            finally
            {
                ShiftConcurrencyLock.Release();
            }

            if (kq.SoThanhCong > 0) _mirror.DongBoPhanCaRaXml();
            return kq;
        }

        private static List<PhanCa> DocPhanCaTrongKhoangLock(SqlConnection conn, SqlTransaction tran, DateTime tu, DateTime den)
        {
            var ds = new List<PhanCa>();
            using var cmd = new SqlCommand(@"
SELECT MaPC, MaNV, MaCa, Ngay, GhiChu
FROM dbo.PhanCa WITH (UPDLOCK, HOLDLOCK)
WHERE Ngay >= @Tu AND Ngay <= @Den", conn, tran);
            cmd.Parameters.AddWithValue("@Tu", tu.Date);
            cmd.Parameters.AddWithValue("@Den", den.Date);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ds.Add(new PhanCa
                {
                    MaPC = r.GetString(0),
                    MaNV = r.GetString(1),
                    MaCa = r.GetString(2),
                    Ngay = r.GetDateTime(3).Date,
                    GhiChu = WebHelpers.Str(r, 4)
                });
            }
            return ds;
        }

        private static int LayMaxSoPcSql(SqlConnection conn, SqlTransaction tran)
        {
            var keys = new List<string>();
            using var cmd = new SqlCommand("SELECT MaPC FROM dbo.PhanCa WITH (UPDLOCK, HOLDLOCK)", conn, tran);
            using var r = cmd.ExecuteReader();
            while (r.Read()) keys.Add(r.GetString(0));
            return QuyTac.LaySoLonNhat(keys, "PC");
        }

        private static bool ThangDaKhoaLuongSql(SqlConnection conn, SqlTransaction tran, int thang, int nam)
        {
            using var cmd = new SqlCommand("SELECT TrangThai FROM dbo.BangLuong WHERE Thang = @T AND Nam = @N", conn, tran);
            cmd.Parameters.AddWithValue("@T", thang);
            cmd.Parameters.AddWithValue("@N", nam);
            object res = cmd.ExecuteScalar();
            if (res == null || res == DBNull.Value) return false;
            return !string.Equals(res.ToString(), nameof(TrangThaiBangLuong.TamTinh), StringComparison.OrdinalIgnoreCase);
        }

        private static List<string> KiemTraQuyTac7Buoc(
            SqlConnection conn, SqlTransaction tran,
            Dictionary<string, NhanVien> dsNv,
            Dictionary<string, CaLam> dsCa,
            List<PhanCa> hienCo,
            string maNV, string maCa, DateTime ngay)
        {
            var loi = new List<string>();
            ngay = ngay.Date;

            if (string.IsNullOrEmpty(maNV) || !dsNv.TryGetValue(maNV, out var nv))
            {
                loi.Add("Không tìm thấy nhân viên " + maNV + ".");
                return loi;
            }
            if (nv.TrangThai != TrangThaiNhanVien.DangLam)
            {
                loi.Add($"{nv.HoTen} đang ở trạng thái {nv.TenTrangThai} nên không thể phân ca.");
                return loi;
            }
            if (string.IsNullOrEmpty(maCa) || !dsCa.TryGetValue(maCa, out var ca))
            {
                loi.Add("Không tìm thấy ca " + maCa + ".");
                return loi;
            }
            if (ngay < nv.NgayVaoLam.Date)
            {
                loi.Add($"Ngày {ngay:dd/MM/yyyy} trước ngày vào làm của {nv.HoTen} ({nv.NgayVaoLam:dd/MM/yyyy}).");
                return loi;
            }
            if (ThangDaKhoaLuongSql(conn, tran, ngay.Month, ngay.Year))
            {
                loi.Add($"Tháng {ngay:MM/yyyy} đã chốt bảng lương — không thể thay đổi lịch phân ca.");
                return loi;
            }

            var cuaNv = hienCo.Where(p => string.Equals(p.MaNV, maNV, StringComparison.OrdinalIgnoreCase)).ToList();
            if (cuaNv.Any(p => p.Ngay == ngay && string.Equals(p.MaCa, maCa, StringComparison.OrdinalIgnoreCase)))
            {
                loi.Add($"{nv.HoTen} đã được phân {ca.TenCa} ngày {ngay:dd/MM}.");
                return loi;
            }

            foreach (var p in cuaNv.Where(x => Math.Abs((x.Ngay - ngay).TotalDays) <= 1))
            {
                if (dsCa.TryGetValue(p.MaCa, out var caKhac) && QuyTac.TrungGio(ca, ngay, caKhac, p.Ngay))
                {
                    loi.Add($"Trùng giờ với {caKhac.TenCa} ngày {p.Ngay:dd/MM} của {nv.HoTen}.");
                    return loi;
                }
            }

            int soNguoi = hienCo.Count(p => p.Ngay == ngay && string.Equals(p.MaCa, maCa, StringComparison.OrdinalIgnoreCase));
            if (soNguoi >= ca.SoNguoiToiDa)
                loi.Add($"{ca.TenCa} ngày {ngay:dd/MM} đã đủ {soNguoi}/{ca.SoNguoiToiDa} người.");

            return loi;
        }
    }
}
