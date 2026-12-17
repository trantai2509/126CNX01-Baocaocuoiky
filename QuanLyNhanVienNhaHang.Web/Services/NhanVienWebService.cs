using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class NhanVienWebService
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly Regex MauMa = new Regex(@"^NV[0-9]{3,6}$", RegexOptions.Compiled);
        private static readonly Regex KyTuPhanCach = new Regex(@"[\s.\-]", RegexOptions.Compiled);

        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly CauHinhWebService _cauHinhSvc;
        private readonly WebPermissionGuard _guard;

        public NhanVienWebService(SqlConnectionFactory factory, XmlMirrorService mirror, CauHinhWebService cauHinhSvc, WebPermissionGuard guard)
        {
            _factory = factory;
            _mirror = mirror;
            _cauHinhSvc = cauHinhSvc;
            _guard = guard;
        }

        public List<NhanVien> LayTatCa()
        {
            var ds = new List<NhanVien>();
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT n.MaNV, n.MaBP, n.HoTen, n.GioiTinh, n.NgaySinh, n.CCCD, n.SoDienThoai, n.Email, n.DiaChi,
       n.ChucVu, n.LoaiHinh, n.NgayVaoLam, n.LuongCoBan, n.LuongTheoGio, n.PhuCap, n.TrangThai, n.GhiChu,
       COALESCE(b.TenBoPhan, N'(Không rõ)') AS TenBoPhan
FROM dbo.NhanVien n
LEFT JOIN dbo.BoPhan b ON n.MaBP = b.MaBP
ORDER BY n.MaNV", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read()) ds.Add(Map(r));
            return ds;
        }

        public NhanVien LayTheoMa(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV)) return null;
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT n.MaNV, n.MaBP, n.HoTen, n.GioiTinh, n.NgaySinh, n.CCCD, n.SoDienThoai, n.Email, n.DiaChi,
       n.ChucVu, n.LoaiHinh, n.NgayVaoLam, n.LuongCoBan, n.LuongTheoGio, n.PhuCap, n.TrangThai, n.GhiChu,
       COALESCE(b.TenBoPhan, N'(Không rõ)') AS TenBoPhan
FROM dbo.NhanVien n
LEFT JOIN dbo.BoPhan b ON n.MaBP = b.MaBP
WHERE n.MaNV = @Ma", conn);
            cmd.Parameters.AddWithValue("@Ma", maNV.Trim().ToUpperInvariant());
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<NhanVien> LayDangLam()
            => LayTatCa().Where(n => n.TrangThai == TrangThaiNhanVien.DangLam).ToList();

        public List<NhanVien> TimKiem(string tuKhoa, string maBP = null, TrangThaiNhanVien? trangThai = null, LoaiHinhLamViec? loaiHinh = null)
        {
            IEnumerable<NhanVien> kq = LayTatCa();
            if (!string.IsNullOrWhiteSpace(maBP))
                kq = kq.Where(n => string.Equals(n.MaBP, maBP.Trim(), StringComparison.OrdinalIgnoreCase));
            if (trangThai.HasValue)
                kq = kq.Where(n => n.TrangThai == trangThai.Value);
            if (loaiHinh.HasValue)
                kq = kq.Where(n => n.LoaiHinh == loaiHinh.Value);

            string k = QuyTac.BoDau(tuKhoa);
            if (k.Length > 0)
            {
                kq = kq.Where(n => new[] { n.MaNV, n.HoTen, n.SoDienThoai, n.CCCD, n.Email, n.ChucVu, n.TenBoPhan }
                    .Any(f => QuyTac.BoDau(f).Contains(k)));
            }
            return kq.ToList();
        }

        public string TaoMaMoi()
        {
            using var conn = _factory.OpenPrimary();
            return WebHelpers.TaoMaTiepTheoSql(conn, null, "NhanVien", "MaNV", "NV", 3);
        }

        public List<string> KiemTra(NhanVien nv, bool laThemMoi)
        {
            var loi = new List<string>();
            if (nv == null)
            {
                loi.Add("Thiếu thông tin nhân viên.");
                return loi;
            }
            nv = nv.SaoChep();
            ChuanHoa(nv);

            var tatCa = LayTatCa();
            bool tonTai = tatCa.Any(x => string.Equals(x.MaNV, nv.MaNV, StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrWhiteSpace(nv.MaNV) || !MauMa.IsMatch(nv.MaNV))
                loi.Add("Mã nhân viên phải có dạng NV + 3 đến 6 chữ số (ví dụ NV001).");
            else if (laThemMoi && tonTai)
                loi.Add("Mã nhân viên " + nv.MaNV + " đã tồn tại.");
            else if (!laThemMoi && !tonTai)
                loi.Add("Không tìm thấy nhân viên " + nv.MaNV + ".");

            if (!QuyTac.LaHoTenHopLe(nv.HoTen))
                loi.Add("Họ tên chỉ gồm chữ cái và khoảng trắng, dài 2–50 ký tự.");

            DateTime homNay = DateTime.Today;
            if (nv.NgaySinh.Date > homNay) loi.Add("Ngày sinh không được ở tương lai.");
            else
            {
                if (nv.TinhTuoi(nv.NgayVaoLam.Date) < 15)
                    loi.Add("Nhân viên phải từ đủ 15 tuổi tại ngày vào làm (Bộ luật Lao động 2019).");
                if (nv.TinhTuoi(homNay) > 70)
                    loi.Add("Tuổi của nhân viên không được vượt quá 70.");
            }

            var nguoiKhac = tatCa.Where(x => !string.Equals(x.MaNV, nv.MaNV, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!QuyTac.LaCCCDHopLe(nv.CCCD)) loi.Add("Số CCCD phải gồm đúng 12 chữ số.");
            else
            {
                var trung = nguoiKhac.FirstOrDefault(x => x.CCCD == nv.CCCD);
                if (trung != null) loi.Add($"Số CCCD đã thuộc về nhân viên {trung.MaNV} – {trung.HoTen}.");
            }

            if (!QuyTac.LaSoDienThoaiHopLe(nv.SoDienThoai))
                loi.Add("Số điện thoại phải gồm 10 chữ số, bắt đầu bằng 03, 05, 07, 08 hoặc 09.");
            else
            {
                var trung = nguoiKhac.FirstOrDefault(x => x.SoDienThoai == nv.SoDienThoai);
                if (trung != null) loi.Add($"Số điện thoại đã thuộc về nhân viên {trung.MaNV} – {trung.HoTen}.");
            }

            if (!string.IsNullOrEmpty(nv.Email))
            {
                if (!QuyTac.LaEmailHopLe(nv.Email)) loi.Add("Email không hợp lệ.");
                else
                {
                    var trung = nguoiKhac.FirstOrDefault(x => string.Equals(x.Email, nv.Email, StringComparison.OrdinalIgnoreCase));
                    if (trung != null) loi.Add($"Email đã thuộc về nhân viên {trung.MaNV} – {trung.HoTen}.");
                }
            }
            if (nv.DiaChi != null && nv.DiaChi.Length > 500) loi.Add("Địa chỉ tối đa 500 ký tự.");

            if (string.IsNullOrWhiteSpace(nv.MaBP)) loi.Add("Vui lòng chọn bộ phận.");
            else
            {
                using var conn = _factory.OpenPrimary();
                using var cmdBp = new SqlCommand("SELECT COUNT(1) FROM dbo.BoPhan WHERE MaBP = @MaBP", conn);
                cmdBp.Parameters.AddWithValue("@MaBP", nv.MaBP);
                if (Convert.ToInt32(cmdBp.ExecuteScalar()) == 0)
                    loi.Add("Bộ phận " + nv.MaBP + " không tồn tại.");
            }

            if (string.IsNullOrWhiteSpace(nv.ChucVu)) loi.Add("Vui lòng nhập chức vụ.");
            else if (nv.ChucVu.Length > 50) loi.Add("Chức vụ tối đa 50 ký tự.");

            if (nv.NgayVaoLam.Date > homNay.AddDays(60))
                loi.Add("Ngày vào làm không được quá 60 ngày kể từ hôm nay.");
            if (nv.GhiChu != null && nv.GhiChu.Length > 500)
                loi.Add("Ghi chú tối đa 500 ký tự.");

            if (nv.LoaiHinh == LoaiHinhLamViec.ToanThoiGian)
            {
                decimal toiThieu = _cauHinhSvc.Lay().LuongToiThieuVung;
                if (nv.LuongCoBan < toiThieu)
                    loi.Add("Lương cơ bản không được thấp hơn lương tối thiểu vùng " + DinhDang.Tien(toiThieu) + ".");
                else if (nv.LuongCoBan > 500000000m)
                    loi.Add("Lương cơ bản không được vượt quá 500.000.000 đ.");
            }
            else if (nv.LuongTheoGio < 20000m || nv.LuongTheoGio > 1000000m)
            {
                loi.Add("Lương theo giờ của nhân viên bán thời gian phải từ 20.000 đ đến 1.000.000 đ.");
            }

            if (nv.PhuCap < 0 || nv.PhuCap > 50000000m)
                loi.Add("Phụ cấp phải từ 0 đến 50.000.000 đ.");

            return loi;
        }

        public void Them(NhanVien nv, bool boQuaQuyen = false)
        {
            if (!boQuaQuyen) _guard.DamBaoQuyenSua(ChucNangWeb.NhanVien);
            ChuanHoa(nv);
            WebHelpers.NemNeuCoLoi(KiemTra(nv, true));

            using (var conn = _factory.OpenPrimary())
            using (var cmd = new SqlCommand(@"
INSERT INTO dbo.NhanVien (
    MaNV, MaBP, HoTen, GioiTinh, NgaySinh, CCCD, SoDienThoai, Email, DiaChi, ChucVu, LoaiHinh,
    NgayVaoLam, LuongCoBan, LuongTheoGio, PhuCap, TrangThai, GhiChu, NgayCapNhat
) VALUES (
    @MaNV, @MaBP, @HoTen, @GioiTinh, @NgaySinh, @CCCD, @SDT, @Email, @DiaChi, @ChucVu, @LoaiHinh,
    @NgayVaoLam, @LuongCB, @LuongGio, @PhuCap, @TrangThai, @GhiChu, SYSDATETIME()
)", conn))
            {
                GanThamSo(cmd, nv);
                cmd.ExecuteNonQuery();
            }
            _mirror.DongBoNhanVienRaXml();
        }

        public void CapNhat(NhanVien nv, bool boQuaQuyen = false)
        {
            if (!boQuaQuyen) _guard.DamBaoQuyenSua(ChucNangWeb.NhanVien);
            ChuanHoa(nv);
            WebHelpers.NemNeuCoLoi(KiemTra(nv, false));
            var cu = LayTheoMa(nv.MaNV);

            bool doiBoPhanHoacNghi = false;
            bool huyCaTuongLai = cu != null && cu.TrangThai == TrangThaiNhanVien.DangLam && nv.TrangThai != TrangThaiNhanVien.DangLam;
            int soCaHuy = 0;

            using (var conn = _factory.OpenPrimary())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd = new SqlCommand(@"
UPDATE dbo.NhanVien SET
    MaBP = @MaBP, HoTen = @HoTen, GioiTinh = @GioiTinh, NgaySinh = @NgaySinh, CCCD = @CCCD,
    SoDienThoai = @SDT, Email = @Email, DiaChi = @DiaChi, ChucVu = @ChucVu, LoaiHinh = @LoaiHinh,
    NgayVaoLam = @NgayVaoLam, LuongCoBan = @LuongCB, LuongTheoGio = @LuongGio, PhuCap = @PhuCap,
    TrangThai = @TrangThai, GhiChu = @GhiChu, NgayCapNhat = SYSDATETIME()
WHERE MaNV = @MaNV", conn, tran))
                    {
                        GanThamSo(cmd, nv);
                        cmd.ExecuteNonQuery();
                    }

                    if (huyCaTuongLai)
                        soCaHuy = HuyCaTuongLaiSql(conn, tran, nv.MaNV);

                    doiBoPhanHoacNghi = GoTruongBoPhanNeuCanSql(conn, tran, nv);
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }

            _mirror.DongBoNhanVienRaXml();
            if (soCaHuy > 0) _mirror.DongBoPhanCaRaXml();
            if (doiBoPhanHoacNghi) _mirror.DongBoBoPhanRaXml();
        }

        public string KiemTraXoa(string maNV)
        {
            var nv = LayTheoMa(maNV);
            if (nv == null) return "Không tìm thấy nhân viên " + maNV + ".";

            var lyDo = new List<string>();
            using var conn = _factory.OpenPrimary();

            if (ScalarCount(conn, "SELECT COUNT(1) FROM dbo.ChamCong WHERE MaNV = @Id", nv.MaNV) > 0)
                lyDo.Add("đã có dữ liệu chấm công");
            if (ScalarCount(conn, "SELECT COUNT(1) FROM dbo.ChiTietLuong WHERE MaNV = @Id", nv.MaNV) > 0)
                lyDo.Add("đã có trong bảng lương");

            using (var cmdBp = new SqlCommand("SELECT TenBoPhan FROM dbo.BoPhan WHERE MaTruongBoPhan = @Id", conn))
            {
                cmdBp.Parameters.AddWithValue("@Id", nv.MaNV);
                using var rBp = cmdBp.ExecuteReader();
                while (rBp.Read()) lyDo.Add("đang là trưởng bộ phận " + rBp.GetString(0));
            }
            using (var cmdTk = new SqlCommand("SELECT TenDangNhap FROM dbo.TaiKhoan WHERE MaNV = @Id", conn))
            {
                cmdTk.Parameters.AddWithValue("@Id", nv.MaNV);
                using var rTk = cmdTk.ExecuteReader();
                while (rTk.Read()) lyDo.Add("đang gắn với tài khoản " + rTk.GetString(0));
            }

            if (lyDo.Count == 0) return null;
            return $"Không thể xóa {nv.MaNV} – {nv.HoTen} vì {string.Join(", ", lyDo)}. Bạn có thể chuyển nhân viên sang trạng thái \"Đã nghỉ việc\".";
        }

        public void Xoa(string maNV)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.NhanVien);
            string lyDo = KiemTraXoa(maNV);
            if (lyDo != null) throw new BusinessException(lyDo);

            string ma = maNV.Trim().ToUpperInvariant();
            bool coPhanCa;
            using (var conn = _factory.OpenPrimary())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    using (var delPc = new SqlCommand("DELETE FROM dbo.PhanCa WHERE MaNV = @Id", conn, tran))
                    {
                        delPc.Parameters.AddWithValue("@Id", ma);
                        coPhanCa = delPc.ExecuteNonQuery() > 0;
                    }
                    using (var delNv = new SqlCommand("DELETE FROM dbo.NhanVien WHERE MaNV = @Id", conn, tran))
                    {
                        delNv.Parameters.AddWithValue("@Id", ma);
                        delNv.ExecuteNonQuery();
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
            _mirror.DongBoNhanVienRaXml();
            if (coPhanCa) _mirror.DongBoPhanCaRaXml();
        }

        public int ChoNghiViec(string maNV)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.NhanVien);
            var nv = LayTheoMa(maNV);
            if (nv == null) throw new BusinessException("Không tìm thấy nhân viên " + maNV + ".");
            if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec) return 0;

            nv.TrangThai = TrangThaiNhanVien.DaNghiViec;
            int soCaHuy;
            bool goTruong;
            using (var conn = _factory.OpenPrimary())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd = new SqlCommand("UPDATE dbo.NhanVien SET TrangThai = N'DaNghiViec', NgayCapNhat = SYSDATETIME() WHERE MaNV = @Id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Id", nv.MaNV);
                        cmd.ExecuteNonQuery();
                    }
                    goTruong = GoTruongBoPhanNeuCanSql(conn, tran, nv);
                    soCaHuy = HuyCaTuongLaiSql(conn, tran, nv.MaNV);
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }

            _mirror.DongBoNhanVienRaXml();
            if (goTruong) _mirror.DongBoBoPhanRaXml();
            if (soCaHuy > 0) _mirror.DongBoPhanCaRaXml();
            return soCaHuy;
        }

        public List<ChiTietLuong> LayLichSuLuong(string maNV)
        {
            var ds = new List<ChiTietLuong>();
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
SELECT Thang, Nam, MaNV, HoTen, TenBoPhan, LoaiHinh, LuongCoBan, LuongTheoGio, NgayCongChuan,
       NgayCong, SoGioLam, SoGioTangCa, SoLanDiMuon, SoPhutDiMuon, SoNgayNghiCoPhep, SoNgayNghiKhongPhep,
       LuongNgayCong, TienTangCa, PhuCap, PhuCapCaDem, ThuongChuyenCan, ThuongKhac,
       PhatDiMuon, PhatNghiKhongPhep, BaoHiem, KhauTruKhac, TongThuNhap, TongKhauTru, ThucLinh, GhiChu
FROM dbo.ChiTietLuong WHERE MaNV = @MaNV ORDER BY Nam, Thang", conn);
            cmd.Parameters.AddWithValue("@MaNV", maNV.Trim().ToUpperInvariant());
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ds.Add(new ChiTietLuong
                {
                    Thang = r.GetInt32(0),
                    Nam = r.GetInt32(1),
                    MaNV = r.GetString(2),
                    HoTen = r.GetString(3),
                    TenBoPhan = r.GetString(4),
                    LoaiHinh = Enum.TryParse<LoaiHinhLamViec>(r.GetString(5), true, out var lh) ? lh : LoaiHinhLamViec.ToanThoiGian,
                    LuongCoBan = r.GetDecimal(6),
                    LuongTheoGio = r.GetDecimal(7),
                    NgayCongChuan = r.GetDecimal(8),
                    NgayCong = r.GetDecimal(9),
                    SoGioLam = r.GetDecimal(10),
                    SoGioTangCa = r.GetDecimal(11),
                    SoLanDiMuon = r.GetInt32(12),
                    SoPhutDiMuon = r.GetInt32(13),
                    SoNgayNghiCoPhep = r.GetInt32(14),
                    SoNgayNghiKhongPhep = r.GetInt32(15),
                    LuongNgayCong = r.GetDecimal(16),
                    TienTangCa = r.GetDecimal(17),
                    PhuCap = r.GetDecimal(18),
                    PhuCapCaDem = r.GetDecimal(19),
                    ThuongChuyenCan = r.GetDecimal(20),
                    ThuongKhac = r.GetDecimal(21),
                    PhatDiMuon = r.GetDecimal(22),
                    PhatNghiKhongPhep = r.GetDecimal(23),
                    BaoHiem = r.GetDecimal(24),
                    KhauTruKhac = r.GetDecimal(25),
                    TongThuNhap = r.GetDecimal(26),
                    TongKhauTru = r.GetDecimal(27),
                    ThucLinh = r.GetDecimal(28),
                    GhiChu = WebHelpers.Str(r, 29)
                });
            }
            return ds;
        }

        /// <summary>Xuất danh sách nhân viên đang lọc trên UI web sang XML bằng LINQ to XML (4.2 & 4.8).</summary>
        public string XuatXmlDanhSachDaLoc(IList<NhanVien> dsDaLoc, string moTaBoLoc)
        {
            _guard.DamBaoQuyenXem(ChucNangWeb.NhanVien);
            var ds = dsDaLoc ?? new List<NhanVien>();
            var cauHinh = _cauHinhSvc.Lay();
            string nguoiXuat = string.IsNullOrWhiteSpace(_guard.TenDangNhap) ? "HeThongWeb" : _guard.TenDangNhap;

            var goc = new XElement("BaoCaoNhanSuXml",
                new XElement("ThongTinXuat",
                    new XElement("NhaHang", cauHinh?.TenNhaHang ?? "Nhà hàng Sen Vàng"),
                    new XElement("NguonDuLieu", "SQL Server (ADO.NET)"),
                    new XElement("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", Inv)),
                    new XElement("NguoiXuat", nguoiXuat),
                    new XElement("DieuKienLoc", string.IsNullOrWhiteSpace(moTaBoLoc) ? "Tất cả nhân viên" : moTaBoLoc.Trim()),
                    new XElement("SoBanGhi", ds.Count),
                    new XElement("ThongKeNhanh",
                        new XAttribute("DangLam", ds.Count(n => n.TrangThai == TrangThaiNhanVien.DangLam)),
                        new XAttribute("TamNghi", ds.Count(n => n.TrangThai == TrangThaiNhanVien.TamNghi)),
                        new XAttribute("DaNghiViec", ds.Count(n => n.TrangThai == TrangThaiNhanVien.DaNghiViec)),
                        new XAttribute("TongLuongCoBan", ds.Sum(n => n.LuongCoBan).ToString("0", Inv)))),
                new XElement("DanhSachNhanVien",
                    ds.Select(nv => new XElement("NhanVien",
                        new XAttribute("MaNV", nv.MaNV ?? ""),
                        new XAttribute("MaBP", nv.MaBP ?? ""),
                        new XAttribute("LoaiHinh", nv.LoaiHinh.ToString()),
                        new XAttribute("TrangThai", nv.TrangThai.ToString()),
                        new XElement("HoTen", nv.HoTen ?? ""),
                        new XElement("GioiTinh", nv.GioiTinh.ToString()),
                        new XElement("NgaySinh", nv.NgaySinh.ToString("yyyy-MM-dd", Inv)),
                        new XElement("CCCD", nv.CCCD ?? ""),
                        new XElement("SoDienThoai", nv.SoDienThoai ?? ""),
                        new XElement("Email", nv.Email ?? ""),
                        new XElement("DiaChi", nv.DiaChi ?? ""),
                        new XElement("BoPhan", nv.TenBoPhan ?? nv.MaBP ?? ""),
                        new XElement("ChucVu", nv.ChucVu ?? ""),
                        new XElement("NgayVaoLam", nv.NgayVaoLam.ToString("yyyy-MM-dd", Inv)),
                        new XElement("LuongCoBan", nv.LuongCoBan.ToString("0", Inv)),
                        new XElement("LuongTheoGio", nv.LuongTheoGio.ToString("0", Inv)),
                        new XElement("PhuCap", nv.PhuCap.ToString("0", Inv))))));

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), goc);
            return XmlMirrorService.FormatDocument(doc);
        }

        private static int HuyCaTuongLaiSql(SqlConnection conn, SqlTransaction tran, string maNV)
        {
            DateTime mai = DateTime.Today.AddDays(1);
            using var cmd = new SqlCommand(@"
DELETE p
FROM dbo.PhanCa p
WHERE p.MaNV = @MaNV
  AND p.Ngay >= @Mai
  AND NOT EXISTS (SELECT 1 FROM dbo.ChamCong c WHERE c.MaPC = p.MaPC)
  AND NOT EXISTS (
      SELECT 1 FROM dbo.BangLuong b
      WHERE b.Thang = MONTH(p.Ngay) AND b.Nam = YEAR(p.Ngay) AND b.TrangThai <> N'TamTinh'
  )", conn, tran);
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            cmd.Parameters.AddWithValue("@Mai", mai);
            return cmd.ExecuteNonQuery();
        }

        private static bool GoTruongBoPhanNeuCanSql(SqlConnection conn, SqlTransaction tran, NhanVien nv)
        {
            using var cmd = new SqlCommand(@"
UPDATE dbo.BoPhan SET MaTruongBoPhan = NULL
WHERE MaTruongBoPhan = @MaNV AND (MaBP <> @MaBP OR @TrangThai <> N'DangLam')", conn, tran);
            cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
            cmd.Parameters.AddWithValue("@MaBP", nv.MaBP);
            cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai.ToString());
            return cmd.ExecuteNonQuery() > 0;
        }

        private static int ScalarCount(SqlConnection conn, string sql, string id)
        {
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            return Convert.ToInt32(cmd.ExecuteScalar(), Inv);
        }

        private static void GanThamSo(SqlCommand cmd, NhanVien nv)
        {
            cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
            cmd.Parameters.AddWithValue("@MaBP", nv.MaBP);
            cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
            cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh.ToString());
            cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh.Date);
            cmd.Parameters.AddWithValue("@CCCD", nv.CCCD);
            cmd.Parameters.AddWithValue("@SDT", nv.SoDienThoai);
            cmd.Parameters.AddWithValue("@Email", WebHelpers.DbVal(nv.Email));
            cmd.Parameters.AddWithValue("@DiaChi", WebHelpers.DbVal(nv.DiaChi));
            cmd.Parameters.AddWithValue("@ChucVu", nv.ChucVu);
            cmd.Parameters.AddWithValue("@LoaiHinh", nv.LoaiHinh.ToString());
            cmd.Parameters.AddWithValue("@NgayVaoLam", nv.NgayVaoLam.Date);
            cmd.Parameters.AddWithValue("@LuongCB", nv.LuongCoBan);
            cmd.Parameters.AddWithValue("@LuongGio", nv.LuongTheoGio);
            cmd.Parameters.AddWithValue("@PhuCap", nv.PhuCap);
            cmd.Parameters.AddWithValue("@TrangThai", nv.TrangThai.ToString());
            cmd.Parameters.AddWithValue("@GhiChu", WebHelpers.DbVal(nv.GhiChu));
        }

        private static NhanVien Map(SqlDataReader r) => new NhanVien
        {
            MaNV = r.GetString(0),
            MaBP = r.GetString(1),
            HoTen = r.GetString(2),
            GioiTinh = Enum.TryParse<GioiTinh>(r.GetString(3), true, out var gt) ? gt : GioiTinh.Nam,
            NgaySinh = r.GetDateTime(4).Date,
            CCCD = r.GetString(5),
            SoDienThoai = r.GetString(6),
            Email = WebHelpers.Str(r, 7),
            DiaChi = WebHelpers.Str(r, 8),
            ChucVu = r.GetString(9),
            LoaiHinh = Enum.TryParse<LoaiHinhLamViec>(r.GetString(10), true, out var lh) ? lh : LoaiHinhLamViec.ToanThoiGian,
            NgayVaoLam = r.GetDateTime(11).Date,
            LuongCoBan = r.GetDecimal(12),
            LuongTheoGio = r.GetDecimal(13),
            PhuCap = r.GetDecimal(14),
            TrangThai = Enum.TryParse<TrangThaiNhanVien>(r.GetString(15), true, out var tt) ? tt : TrangThaiNhanVien.DangLam,
            GhiChu = WebHelpers.Str(r, 16),
            TenBoPhan = r.GetString(17)
        };

        public static void ChuanHoa(NhanVien nv)
        {
            if (nv == null) throw new ArgumentNullException(nameof(nv));
            nv.MaNV = (nv.MaNV ?? "").Trim().ToUpperInvariant();
            nv.MaBP = string.IsNullOrWhiteSpace(nv.MaBP) ? null : nv.MaBP.Trim().ToUpperInvariant();
            nv.HoTen = QuyTac.ChuanHoaHoTen(nv.HoTen);
            nv.CCCD = KyTuPhanCach.Replace(nv.CCCD ?? "", "");
            nv.SoDienThoai = KyTuPhanCach.Replace(nv.SoDienThoai ?? "", "");
            nv.Email = QuyTac.ChuanHoaChuoi(nv.Email);
            if (nv.Email != null) nv.Email = nv.Email.ToLowerInvariant();
            nv.DiaChi = QuyTac.ChuanHoaChuoi(nv.DiaChi);
            nv.ChucVu = QuyTac.ChuanHoaChuoi(nv.ChucVu);
            nv.GhiChu = QuyTac.ChuanHoaChuoi(nv.GhiChu);
            nv.NgaySinh = nv.NgaySinh.Date;
            nv.NgayVaoLam = nv.NgayVaoLam.Date;
            if (nv.LoaiHinh == LoaiHinhLamViec.ToanThoiGian) nv.LuongTheoGio = 0;
            else nv.LuongCoBan = 0;
            nv.LuongCoBan = QuyTac.LamTronTien(nv.LuongCoBan);
            nv.LuongTheoGio = QuyTac.LamTronTien(nv.LuongTheoGio);
            nv.PhuCap = QuyTac.LamTronTien(nv.PhuCap);
        }
    }
}
