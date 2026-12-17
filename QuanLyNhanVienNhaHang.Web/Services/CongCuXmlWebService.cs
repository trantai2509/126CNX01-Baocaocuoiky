using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using Microsoft.Data.SqlClient;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;
using QuanLyNhanVienNhaHang.Web.Models;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    /// <summary>
    /// Thực hiện trọn vẹn các kỹ thuật XML + ADO.NET trên Web (Yêu cầu 5):
    /// 1. CRUD trực tiếp danh mục CaLam.xml bằng LINQ to XML + XSD validation (không tự động đụng SQL trừ khi người dùng chọn đồng bộ).
    /// 2. Nhập nhân viên từ XML vào SQL Server (thêm, cập nhật, bỏ qua, lỗi) + Xuất lọc LINQ to XML từ SQL Server.
    /// 3. Truy vấn XPath 1.0 (20 câu mẫu + tự nhập), kiểm tra XSD & DTD.
    /// 4. SQL <-> XML phân cấp, FOR XML AUTO (ExecuteXmlReader + MoveToContent), DataSet.ReadXml.
    /// 5. Đồng bộ 2 CSDL SQL Server qua XML trung gian, kiểm tra phát hiện trùng lần 2, hậu kiểm CSDL đích và báo mất kết nối.
    /// </summary>
    public class CongCuXmlWebService
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly Regex KhoangTrang = new Regex(@"\s+", RegexOptions.Compiled);

        private readonly WebStoragePaths _paths;
        private readonly SqlConnectionFactory _factory;
        private readonly XmlMirrorService _mirror;
        private readonly NhanVienWebService _nvSvc;
        private readonly BoPhanWebService _bpSvc;
        private readonly CaLamWebService _caSvc;
        private readonly PhanCaWebService _pcSvc;
        private readonly WebPermissionGuard _guard;
        private readonly WebDatabaseInitializer _dbInit;

        public CongCuXmlWebService(WebStoragePaths paths, SqlConnectionFactory factory, XmlMirrorService mirror,
            NhanVienWebService nvSvc, BoPhanWebService bpSvc, CaLamWebService caSvc, PhanCaWebService pcSvc,
            WebPermissionGuard guard, WebDatabaseInitializer dbInit)
        {
            _paths = paths;
            _factory = factory;
            _mirror = mirror;
            _nvSvc = nvSvc;
            _bpSvc = bpSvc;
            _caSvc = caSvc;
            _pcSvc = pcSvc;
            _guard = guard;
            _dbInit = dbInit;
        }

        // =================== 1. CRUD TRỰC TIẾP TRÊN CA LÀM XML (LINQ TO XML) ===================

        public XmlDanhMucCaViewModel LayViewDanhMucCaXml()
        {
            string xmlPath = _paths.GetXmlPath(TepXml.CaLam);
            var loiXsd = _mirror.KiemTraXsd(TepXml.CaLam);
            var dsXml = DocDanhMucCaLamTuXml();
            var fi = new FileInfo(xmlPath);

            var sqlMap = new Dictionary<string, CaLam>(StringComparer.OrdinalIgnoreCase);
            try
            {
                sqlMap = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            }
            catch
            {
                // Nếu SQL đang mất kết nối vẫn cho phép xem và sửa tệp CaLam.xml bình thường.
            }

            var doiChieu = dsXml.Select(c =>
            {
                bool co = sqlMap.TryGetValue(c.MaCa, out var sqlCa);
                bool khop = co && sqlCa.TenCa == c.TenCa && sqlCa.GioBatDau == c.GioBatDau
                            && sqlCa.GioKetThuc == c.GioKetThuc && sqlCa.HeSoLuong == c.HeSoLuong
                            && sqlCa.SoNguoiToiDa == c.SoNguoiToiDa;
                return new TrangThaiCaLamDoiChieu
                {
                    CaXml = c,
                    CoTrongSql = co,
                    KhopNoiDung = khop,
                    TrangThaiText = !co ? "Chỉ có trong XML (chưa đẩy vào SQL)" : khop ? "Khớp SQL Server" : "Khác nội dung SQL Server"
                };
            }).ToList();

            return new XmlDanhMucCaViewModel
            {
                DuongDanFileXml = xmlPath,
                HashSha256 = _mirror.ComputeSha256(xmlPath),
                LanSuaCuoi = fi.Exists ? fi.LastWriteTime : DateTime.Now,
                KichThuocBytes = fi.Exists ? fi.Length : 0L,
                HopLeXsd = loiXsd.Count == 0,
                LoiXsd = loiXsd,
                DanhSachXml = dsXml,
                BangDoiChieuSql = doiChieu,
                NoiDungXmlThucTe = File.Exists(xmlPath) ? File.ReadAllText(xmlPath, Encoding.UTF8) : ""
            };
        }

        public List<CaLam> DocDanhMucCaLamTuXml()
        {
            string xmlPath = _paths.GetXmlPath(TepXml.CaLam);
            if (!File.Exists(xmlPath)) return new List<CaLam>();
            using var xr = XmlReader.Create(xmlPath, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            var doc = XDocument.Load(xr);
            var list = new List<CaLam>();
            foreach (var e in doc.Root?.Elements("CaLam") ?? Array.Empty<XElement>())
            {
                list.Add(new CaLam
                {
                    MaCa = (string)e.Attribute("MaCa") ?? "",
                    TenCa = (string)e.Element("TenCa") ?? "",
                    GioBatDau = TimeSpan.TryParse((string)e.Element("GioBatDau"), Inv, out var bd) ? bd : TimeSpan.Zero,
                    GioKetThuc = TimeSpan.TryParse((string)e.Element("GioKetThuc"), Inv, out var kt) ? kt : TimeSpan.Zero,
                    HeSoLuong = decimal.TryParse((string)e.Element("HeSoLuong"), NumberStyles.Any, Inv, out var hs) ? hs : 1m,
                    SoNguoiToiDa = int.TryParse((string)e.Element("SoNguoiToiDa"), NumberStyles.Integer, Inv, out var max) ? max : 10,
                    MauHienThi = (string)e.Element("MauHienThi") ?? "#F59E0B",
                    MoTa = (string)e.Element("MoTa")
                });
            }
            return list;
        }

        public KetQuaThaoTacXml LuuPhanTuCaLamVaoXml(XmlCaLamInputModel input, string thaoTac)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CongCuXml);
            string xmlPath = _paths.GetXmlPath(TepXml.CaLam);
            string hashTruoc = _mirror.ComputeSha256(xmlPath);

            string maCa = (input.MaCa ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(maCa))
                throw new BusinessException("Vui lòng nhập Mã ca (ví dụ CA05).");

            XDocument xdoc;
            using (var xr = XmlReader.Create(xmlPath, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                xdoc = XDocument.Load(xr);

            if (thaoTac == "Xoa")
            {
                var target = xdoc.Root.Elements("CaLam")
                    .FirstOrDefault(x => string.Equals((string)x.Attribute("MaCa"), maCa, StringComparison.OrdinalIgnoreCase));
                if (target == null)
                    throw new BusinessException($"Không tìm thấy thẻ <CaLam MaCa=\"{maCa}\"> trong CaLam.xml.");
                target.Remove();
                _mirror.LuuXDocumentCoKiemTraXsd(TepXml.CaLam, xdoc);
                return TaoKetQuaXml(xmlPath, maCa, hashTruoc, $"Đã xóa <CaLam MaCa=\"{maCa}\"> trực tiếp khỏi CaLam.xml (chưa sửa SQL Server).");
            }

            // Dùng nguyên giá trị thô người dùng nhập cho Tên, Giờ, Hệ số, Số người để kiểm tra XSD thật sự chặn nếu sai.
            var newEl = new XElement("CaLam",
                new XAttribute("MaCa", maCa),
                new XElement("TenCa", (input.TenCa ?? "").Trim()),
                new XElement("GioBatDau", (input.GioBatDau ?? "").Trim()),
                new XElement("GioKetThuc", (input.GioKetThuc ?? "").Trim()),
                new XElement("HeSoLuong", (input.HeSoLuong ?? "").Trim()),
                new XElement("SoNguoiToiDa", (input.SoNguoiToiDa ?? "").Trim()),
                new XElement("MauHienThi", (input.MauHienThi ?? "#0D9488").Trim().ToUpperInvariant()));
            if (!string.IsNullOrWhiteSpace(input.MoTa))
                newEl.Add(new XElement("MoTa", input.MoTa.Trim()));

            var cu = xdoc.Root.Elements("CaLam")
                .FirstOrDefault(x => string.Equals((string)x.Attribute("MaCa"), maCa, StringComparison.OrdinalIgnoreCase));

            if (thaoTac == "Them")
            {
                if (cu != null)
                    throw new BusinessException($"Mã ca \"{maCa}\" đã tồn tại trong CaLam.xml.");
                xdoc.Root.Add(newEl);
            }
            else
            {
                if (cu == null)
                    throw new BusinessException($"Không tìm thấy mã ca \"{maCa}\" trong CaLam.xml để sửa.");
                cu.ReplaceWith(newEl);
            }

            // Nếu vi phạm CaLam.xsd (vd: GioBatDau="99:99", HeSoLuong="10", MauHienThi="red", TenCa trùng)
            // sẽ ném XmlValidationException có số dòng/cột và KHÔNG GHI XUỐNG ĐĨA.
            _mirror.LuuXDocumentCoKiemTraXsd(TepXml.CaLam, xdoc);
            string hanhDong = thaoTac == "Them" ? "thêm" : "cập nhật";
            return TaoKetQuaXml(xmlPath, maCa, hashTruoc, $"Đã {hanhDong} <CaLam MaCa=\"{maCa}\"> vào CaLam.xml bằng LINQ to XML (SQL Server chưa thay đổi).");
        }

        public string DongBoCaLamTuXmlVaoSql()
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CongCuXml);
            var loi = _mirror.KiemTraXsd(TepXml.CaLam);
            if (loi.Count > 0)
                throw new XmlValidationException(TepXml.CaLam, loi.Select(x => x.ToString()).ToList());

            var dsXml = DocDanhMucCaLamTuXml();
            int added = 0, updated = 0;
            using (var conn = _factory.OpenPrimary())
            using (var tran = conn.BeginTransaction())
            {
                try
                {
                    foreach (var ca in dsXml)
                    {
                        using var chk = new SqlCommand("SELECT COUNT(1) FROM dbo.CaLam WHERE MaCa = @Ma", conn, tran);
                        chk.Parameters.AddWithValue("@Ma", ca.MaCa);
                        bool exists = Convert.ToInt32(chk.ExecuteScalar(), Inv) > 0;

                        if (exists)
                        {
                            using var upd = new SqlCommand(@"
UPDATE dbo.CaLam SET TenCa=@Ten, GioBatDau=@Bd, GioKetThuc=@Kt, HeSoLuong=@Hs, SoNguoiToiDa=@Max, MauHienThi=@Mau, MoTa=@MoTa
WHERE MaCa=@Ma", conn, tran);
                            upd.Parameters.AddWithValue("@Ma", ca.MaCa);
                            upd.Parameters.AddWithValue("@Ten", ca.TenCa);
                            upd.Parameters.AddWithValue("@Bd", ca.GioBatDau.ToString(@"hh\:mm", Inv));
                            upd.Parameters.AddWithValue("@Kt", ca.GioKetThuc.ToString(@"hh\:mm", Inv));
                            upd.Parameters.AddWithValue("@Hs", ca.HeSoLuong);
                            upd.Parameters.AddWithValue("@Max", ca.SoNguoiToiDa);
                            upd.Parameters.AddWithValue("@Mau", ca.MauHienThi);
                            upd.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal(ca.MoTa));
                            upd.ExecuteNonQuery();
                            updated++;
                        }
                        else
                        {
                            using var ins = new SqlCommand(@"
INSERT INTO dbo.CaLam (MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa)
VALUES (@Ma, @Ten, @Bd, @Kt, @Hs, @Max, @Mau, @MoTa)", conn, tran);
                            ins.Parameters.AddWithValue("@Ma", ca.MaCa);
                            ins.Parameters.AddWithValue("@Ten", ca.TenCa);
                            ins.Parameters.AddWithValue("@Bd", ca.GioBatDau.ToString(@"hh\:mm", Inv));
                            ins.Parameters.AddWithValue("@Kt", ca.GioKetThuc.ToString(@"hh\:mm", Inv));
                            ins.Parameters.AddWithValue("@Hs", ca.HeSoLuong);
                            ins.Parameters.AddWithValue("@Max", ca.SoNguoiToiDa);
                            ins.Parameters.AddWithValue("@Mau", ca.MauHienThi);
                            ins.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal(ca.MoTa));
                            ins.ExecuteNonQuery();
                            added++;
                        }
                    }
                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
            return $"Đã đồng bộ từ CaLam.xml vào bảng dbo.CaLam trong SQL Server: thêm mới {added}, cập nhật {updated} ca làm.";
        }

        // =================== 2. NHẬP XML VÀO SQL SERVER & XUẤT LỌC LINQ TO XML ===================

        public string TaoNoiDungXmlMauNhap()
        {
            var goc = new XElement("DanhSachNhanVien",
                new XElement("NhanVien",
                    new XAttribute("MaNV", ""),
                    new XAttribute("MaBP", "BP01"),
                    new XElement("HoTen", "Đoàn Minh Khoa"),
                    new XElement("GioiTinh", "Nam"),
                    new XElement("NgaySinh", "1999-03-18"),
                    new XElement("CCCD", "079099881122"),
                    new XElement("SoDienThoai", "0917223344"),
                    new XElement("Email", "khoa.doan@senvang.vn"),
                    new XElement("DiaChi", "66 Nguyễn Đình Chiểu, Quận 3, TP.HCM"),
                    new XElement("ChucVu", "Nhân viên phục vụ"),
                    new XElement("LoaiHinh", "ToanThoiGian"),
                    new XElement("NgayVaoLam", DateTime.Today.ToString("yyyy-MM-dd", Inv)),
                    new XElement("LuongCoBan", "7900000"),
                    new XElement("LuongTheoGio", "0"),
                    new XElement("PhuCap", "300000"),
                    new XElement("TrangThai", "DangLam"),
                    new XElement("GhiChu", "Nhập từ file XML mẫu")),
                new XElement("NhanVien",
                    new XAttribute("MaNV", "NV_SAI_BP"),
                    new XAttribute("MaBP", "BP99"),
                    new XElement("HoTen", "Bản Ghi Sai Bộ Phận"),
                    new XElement("GioiTinh", "Nu"),
                    new XElement("NgaySinh", "2001-01-01"),
                    new XElement("CCCD", "123"),
                    new XElement("SoDienThoai", "012"),
                    new XElement("ChucVu", "Phục vụ"),
                    new XElement("LoaiHinh", "ToanThoiGian"),
                    new XElement("NgayVaoLam", DateTime.Today.ToString("yyyy-MM-dd", Inv)),
                    new XElement("LuongCoBan", "6500000"),
                    new XElement("TrangThai", "DangLam")));

            return XmlMirrorService.FormatDocument(new XDocument(new XDeclaration("1.0", "utf-8", "yes"), goc));
        }

        public KetQuaNhapXml NhapNhanVienTuXmlVaoSql(string noiDungXml, string tenFile, bool capNhatNeuTrung)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CongCuXml);
            var kq = new KetQuaNhapXml { DuongDanFile = tenFile };
            XDocument doc;
            try
            {
                using var sr = new StringReader(noiDungXml ?? "");
                using var xr = XmlReader.Create(sr, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
                doc = XDocument.Load(xr);
            }
            catch (Exception ex)
            {
                kq.ThongDiep = "File XML không đúng cú pháp: " + ex.Message;
                kq.ChiTietLoi.Add(kq.ThongDiep);
                return kq;
            }

            var nodes = doc.Descendants("NhanVien").ToList();
            kq.SoDongTrongFile = nodes.Count;
            if (nodes.Count == 0)
            {
                kq.ThongDiep = "Không tìm thấy phần tử <NhanVien> nào trong file XML.";
                kq.ChiTietLoi.Add(kq.ThongDiep);
                return kq;
            }

            var boPhanSet = new HashSet<string>(_bpSvc.LayTatCa().Select(b => b.MaBP), StringComparer.OrdinalIgnoreCase);
            var nvHienCo = new HashSet<string>(_nvSvc.LayTatCa().Select(n => n.MaNV), StringComparer.OrdinalIgnoreCase);

            int stt = 0;
            foreach (var e in nodes)
            {
                stt++;
                try
                {
                    var nv = ElementThanhNhanVien(e);
                    if (string.IsNullOrWhiteSpace(nv.MaNV))
                        nv.MaNV = _nvSvc.TaoMaMoi();
                    if (!boPhanSet.Contains(nv.MaBP ?? ""))
                        throw new BusinessException($"Không tìm thấy mã bộ phận '{nv.MaBP}' trong dbo.BoPhan.");

                    bool daCo = nvHienCo.Contains(nv.MaNV);
                    if (daCo && !capNhatNeuTrung)
                    {
                        kq.SoBoQua++;
                        kq.ChiTietLoi.Add($"Dòng #{stt} ({nv.MaNV}): Trùng mã nhân viên, bỏ qua theo tùy chọn.");
                        continue;
                    }

                    if (daCo)
                    {
                        _nvSvc.CapNhat(nv, boQuaQuyen: true);
                        kq.SoCapNhat++;
                        kq.ChiTietKetQua.Add($"Cập nhật SQL: {nv.MaNV} – {nv.HoTen}");
                    }
                    else
                    {
                        _nvSvc.Them(nv, boQuaQuyen: true);
                        nvHienCo.Add(nv.MaNV);
                        kq.SoThemMoi++;
                        kq.ChiTietKetQua.Add($"Thêm mới SQL: {nv.MaNV} – {nv.HoTen}");
                    }
                    kq.DaDongBoSql = true;
                }
                catch (Exception ex)
                {
                    kq.SoBoQua++;
                    string ma = (string)e.Attribute("MaNV") ?? (string)e.Element("MaNV") ?? $"#{stt}";
                    kq.ChiTietLoi.Add($"Bản ghi {ma}: {ex.Message.Replace("\n", " | ")}");
                }
            }

            kq.ThanhCong = kq.SoThemMoi + kq.SoCapNhat > 0;
            kq.ThongDiep = $"Đã đọc {kq.SoDongTrongFile} bản ghi XML: thêm mới {kq.SoThemMoi}, cập nhật {kq.SoCapNhat}, bỏ qua/lỗi {kq.SoBoQua}.";
            return kq;
        }

        // =================== 3. KHO XML, XPATH 1.0, XSD & DTD ===================

        public List<ThongTinFileXml> LayKhoTepXml()
        {
            var ds = new List<ThongTinFileXml>();
            foreach (string ten in TepXml.TatCa)
            {
                string path = _paths.GetXmlPath(ten);
                var tt = new ThongTinFileXml { Ten = ten, DuongDan = path, Loai = "Dữ liệu XML", MoTa = TepXml.MoTa(ten), SoBanGhi = -1 };
                if (File.Exists(path))
                {
                    var fi = new FileInfo(path);
                    tt.KichThuoc = fi.Length;
                    tt.NgaySua = fi.LastWriteTime;
                    tt.SoBanGhi = _mirror.DemBanGhiTrongXml(ten);
                    tt.HopLe = _mirror.KiemTraXsd(ten).Count == 0;
                }
                ds.Add(tt);
            }
            return ds;
        }

        public List<CauXPathMau> LayCauXPathMau()
        {
            DateTime homNay = DateTime.Today;
            QuyTac.ThangTruoc(homNay.Month, homNay.Year, out int thang, out int nam);
            string thangTruoc = $"{nam:0000}-{thang:00}";
            DateTime dauTuan = QuyTac.DauTuan(homNay);
            string so1 = dauTuan.ToString("yyyyMMdd", Inv), so2 = dauTuan.AddDays(6).ToString("yyyyMMdd", Inv);

            return new List<CauXPathMau>
            {
                Mau("Nhân viên đang làm việc", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[TrangThai='DangLam']"),
                Mau("Họ tên các nhân viên nữ", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[GioiTinh='Nu']/HoTen"),
                Mau("Đếm nhân viên đang làm ở bộ phận Bếp (BP02)", TepXml.NhanVien, "count(/DanhSachNhanVien/NhanVien[@MaBP='BP02' and TrangThai='DangLam'])"),
                Mau("Nhân viên có lương cơ bản trên 10 triệu", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[LuongCoBan > 10000000]"),
                Mau("Tổng lương cơ bản nhân viên đang làm", TepXml.NhanVien, "sum(/DanhSachNhanVien/NhanVien[TrangThai='DangLam']/LuongCoBan)"),
                Mau("Lương giờ của nhân viên bán thời gian", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[LoaiHinh='BanThoiGian']/LuongTheoGio"),
                Mau("Nhân viên vào làm từ năm 2024", TepXml.NhanVien, "/DanhSachNhanVien/NhanVien[number(substring(NgayVaoLam,1,4)) >= 2024]/HoTen"),
                Mau("Bộ phận đã có trưởng bộ phận", TepXml.BoPhan, "/DanhSachBoPhan/BoPhan[TruongBoPhan]/TenBoPhan"),
                Mau("Ca làm qua đêm", TepXml.CaLam, "/DanhSachCaLam/CaLam[number(translate(GioKetThuc,':','')) <= number(translate(GioBatDau,':',''))]"),
                Mau("Lịch phân ca tuần này", TepXml.PhanCa, $"/DanhSachPhanCa/PhanCa[number(translate(@Ngay,'-','')) >= {so1} and number(translate(@Ngay,'-','')) <= {so2}]"),
                Mau("Số lượt phân ca hôm nay", TepXml.PhanCa, $"count(/DanhSachPhanCa/PhanCa[@Ngay='{homNay:yyyy-MM-dd}'])"),
                Mau($"Các lần đi muộn tháng {thang:00}/{nam}", TepXml.ChamCong, $"/DanhSachChamCong/ChamCong[starts-with(@Ngay,'{thangTruoc}') and (TrangThai='DiMuon' or TrangThai='DiMuonVeSom')]"),
                Mau($"Tổng giờ tăng ca tháng {thang:00}/{nam}", TepXml.ChamCong, $"sum(/DanhSachChamCong/ChamCong[starts-with(@Ngay,'{thangTruoc}')]/SoGioTangCa)"),
                Mau($"Nghỉ không phép tháng {thang:00}/{nam}", TepXml.ChamCong, $"/DanhSachChamCong/ChamCong[starts-with(@Ngay,'{thangTruoc}') and TrangThai='NghiKhongPhep']/@MaNV"),
                Mau($"Người thực lĩnh cao nhất tháng {thang:00}/{nam}", TepXml.Luong, $"/DanhSachBangLuong/BangLuong[@Thang={thang} and @Nam={nam}]/ChiTietLuong[not(ThucLinh < ../ChiTietLuong/ThucLinh)]/HoTen"),
                Mau($"Tổng thực lĩnh tháng {thang:00}/{nam}", TepXml.Luong, $"sum(/DanhSachBangLuong/BangLuong[@Thang={thang} and @Nam={nam}]/ChiTietLuong/ThucLinh)"),
                Mau("Các bảng lương đã chốt / thanh toán", TepXml.Luong, "/DanhSachBangLuong/BangLuong[@TrangThai!='TamTinh']/@Thang"),
                Mau("Tài khoản Quản trị", TepXml.TaiKhoan, "/DanhSachTaiKhoan/TaiKhoan[VaiTro='QuanTri']/@TenDangNhap"),
                Mau($"Ngày lễ năm {homNay.Year}", TepXml.CauHinh, $"/CauHinh/DanhSachNgayLe/NgayLe[starts-with(@Ngay,'{homNay.Year}')]/@Ten"),
                Mau("Hệ số tăng ca ngày lễ", TepXml.CauHinh, "/CauHinh/QuyDinhLuong/HeSoTangCaNgayLe")
            };
        }

        public KetQuaXPath ThucThiXPath(string tenFileDuLieu, string bieuThuc)
        {
            if (string.IsNullOrWhiteSpace(bieuThuc))
                throw new BusinessException("Vui lòng nhập biểu thức XPath.");
            string trimmedFile = (tenFileDuLieu ?? "").Trim();
            string validFile = TepXml.TatCa.FirstOrDefault(t => string.Equals(t, trimmedFile, StringComparison.OrdinalIgnoreCase));
            if (validFile == null)
                throw new BusinessException("Tên tệp XML không hợp lệ hoặc nằm ngoài danh mục 8 tệp hệ thống.");
            tenFileDuLieu = validFile;
            string filePath = _paths.GetXmlPath(tenFileDuLieu);
            if (!File.Exists(filePath))
                throw new BusinessException("Không tìm thấy tệp " + tenFileDuLieu);

            var sw = System.Diagnostics.Stopwatch.StartNew();
            XPathNavigator nav;
            using (var xr = XmlReader.Create(filePath, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
            {
                nav = new XPathDocument(xr).CreateNavigator();
            }

            XPathExpression expr;
            try
            {
                expr = nav.Compile(bieuThuc.Trim());
            }
            catch (XPathException ex)
            {
                throw new BusinessException("Biểu thức XPath không hợp lệ: " + ex.Message);
            }

            var kq = new KetQuaXPath();
            if (expr.ReturnType == XPathResultType.NodeSet)
            {
                kq.KieuKetQua = "Tập nút";
                var it = nav.Select(expr);
                int stt = 0;
                while (it.MoveNext() && stt < 500)
                {
                    var n = it.Current;
                    string val = KhoangTrang.Replace(n.Value, " ").Trim();
                    if (val.Length > 200) val = val.Substring(0, 199) + "…";
                    string outer = n.OuterXml;
                    if (outer.Length > 2000) outer = outer.Substring(0, 1999) + "…";
                    kq.CacNut.Add(new DongKetQuaXPath
                    {
                        STT = ++stt,
                        LoaiNut = n.NodeType.ToString(),
                        Ten = n.NodeType == XPathNodeType.Root ? "/" : n.Name,
                        GiaTri = val,
                        XmlNgoai = outer
                    });
                }
            }
            else
            {
                object val = nav.Evaluate(expr);
                kq.LaGiaTriDon = true;
                if (val is double d)
                {
                    kq.KieuKetQua = "Số";
                    kq.GiaTriDon = double.IsNaN(d) ? "NaN" : d.ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN"));
                }
                else if (val is bool b)
                {
                    kq.KieuKetQua = "Logic";
                    kq.GiaTriDon = b ? "true (đúng)" : "false (sai)";
                }
                else
                {
                    kq.KieuKetQua = "Chuỗi";
                    kq.GiaTriDon = Convert.ToString(val, Inv);
                }
            }
            kq.ThoiGianMs = sw.Elapsed.TotalMilliseconds;
            return kq;
        }

        // =================== 4. SQL <-> XML PHÂN CẤP, FOR XML, DATASET.READXML ===================

        public string TaoXmlPhanCapTuSql(bool tuBranch = false)
        {
            using var conn = tuBranch ? _factory.OpenBranch() : _factory.OpenPrimary();
            var dsBp = DocBoPhanSql(conn);
            var dsNv = DocNhanVienSql(conn);
            var dsCa = DocCaLamSql(conn);
            var mapCa = dsCa.ToDictionary(c => c.MaCa, c => $"{c.TenCa} ({c.KhungGio})", StringComparer.OrdinalIgnoreCase);
            var lich7Ngay = tuBranch ? new List<PhanCa>() : _pcSvc.LayTheoKhoang(DateTime.Today, DateTime.Today.AddDays(6));

            var goc = new XElement("NhaHangSenVang",
                new XAttribute("Nguon", tuBranch ? "SQL BranchSync (.mdf)" : "SQL Primary (.mdf)"),
                new XAttribute("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", Inv)),
                new XAttribute("TongBoPhan", dsBp.Count),
                new XAttribute("TongNhanVien", dsNv.Count),
                dsBp.Select(bp =>
                {
                    var nvBp = dsNv.Where(n => string.Equals(n.MaBP, bp.MaBP, StringComparison.OrdinalIgnoreCase)).ToList();
                    return new XElement("BoPhan",
                        new XAttribute("MaBP", bp.MaBP),
                        new XAttribute("TenBoPhan", bp.TenBoPhan),
                        new XAttribute("SoNhanVien", nvBp.Count),
                        new XAttribute("MaTruongBoPhan", bp.MaTruongBoPhan ?? ""),
                        new XElement("MoTa", bp.MoTa ?? ""),
                        new XElement("DanhSachNhanVien",
                            nvBp.Select(nv =>
                            {
                                var caGanDay = lich7Ngay.Where(p => string.Equals(p.MaNV, nv.MaNV, StringComparison.OrdinalIgnoreCase)).Take(4).ToList();
                                return new XElement("NhanVien",
                                    new XAttribute("MaNV", nv.MaNV),
                                    new XAttribute("TrangThai", nv.TrangThai.ToString()),
                                    new XElement("HoTen", nv.HoTen),
                                    new XElement("ChucVu", nv.ChucVu),
                                    new XElement("LoaiHinh", nv.LoaiHinh.ToString()),
                                    new XElement("LuongCoBan", nv.LuongCoBan.ToString("0", Inv)),
                                    new XElement("LuongTheoGio", nv.LuongTheoGio.ToString("0", Inv)),
                                    new XElement("PhuCap", nv.PhuCap.ToString("0", Inv)),
                                    new XElement("LichCaGanDay",
                                        caGanDay.Select(pc => new XElement("Ca",
                                            new XAttribute("Ngay", pc.Ngay.ToString("yyyy-MM-dd", Inv)),
                                            new XAttribute("MaCa", pc.MaCa),
                                            mapCa.TryGetValue(pc.MaCa, out var tenCa) ? tenCa : pc.MaCa))));
                            })));
                }));
            return XmlMirrorService.FormatDocument(new XDocument(new XDeclaration("1.0", "utf-8", "yes"), goc));
        }

        public string XuatForXmlTuSql(string tenBang, bool tuBranch = false)
        {
            string sql = tenBang switch
            {
                "BoPhan" => "SELECT TOP 30 MaBP, TenBoPhan, MoTa, MaTruongBoPhan FROM dbo.BoPhan ORDER BY MaBP FOR XML AUTO, ELEMENTS, ROOT('DanhSachBoPhanSql')",
                "CaLam" => "SELECT TOP 30 MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa FROM dbo.CaLam ORDER BY MaCa FOR XML AUTO, ELEMENTS, ROOT('DanhSachCaLamSql')",
                _ => "SELECT TOP 50 MaNV, MaBP, HoTen, ChucVu, LoaiHinh, LuongCoBan, LuongTheoGio, TrangThai FROM dbo.NhanVien ORDER BY MaNV FOR XML AUTO, ELEMENTS, ROOT('DanhSachNhanVienSql')"
            };
            using var conn = tuBranch ? _factory.OpenBranch() : _factory.OpenPrimary();
            using var cmd = new SqlCommand(sql, conn);
            using XmlReader xr = cmd.ExecuteXmlReader();
            xr.MoveToContent();
            var sb = new StringBuilder();
            while (!xr.EOF) sb.AppendLine(xr.ReadOuterXml());
            if (sb.Length == 0) return "<Empty />";
            var doc = XDocument.Parse(sb.ToString());
            return XmlMirrorService.FormatDocument(doc);
        }

        public List<string> DocQuaDataSetReadXml(string xmlNoiDung)
        {
            var ds = new DataSet("NhaHangSenVang");
            using (var sr = new StringReader(xmlNoiDung))
            using (var xr = XmlReader.Create(sr, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
            {
                ds.ReadXml(xr, XmlReadMode.Auto);
            }
            var res = new List<string>();
            foreach (DataTable t in ds.Tables)
                res.Add($"{t.TableName} ({t.Rows.Count} dòng × {t.Columns.Count} cột)");
            return res;
        }

        // =================== 5. ĐỒNG BỘ 2 CSDL SQL SERVER QUA XML TRUNG GIAN ===================

        public KetQuaDongBoCsdl DongBoHaiCsdl(bool tuChinhSangChiNhanh)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CongCuXml);
            var kq = new KetQuaDongBoCsdl
            {
                ThoiGian = DateTime.Now,
                ChieuDongBo = tuChinhSangChiNhanh ? "CSDL Chính (.mdf) ──▶ CSDL Chi nhánh (.mdf)" : "CSDL Chi nhánh (.mdf) ──▶ CSDL Chính (.mdf)"
            };

            string fileXmlTrungGian = Path.Combine(_paths.ExportsDir,
                $"SyncWeb_{(tuChinhSangChiNhanh ? "PrimaryToBranch" : "BranchToPrimary")}_{DateTime.Now:yyyyMMdd_HHmmss}.xml");
            kq.DuongDanXmlTrungGian = fileXmlTrungGian;

            List<BoPhan> srcBp;
            List<CaLam> srcCa;
            List<NhanVien> srcNv;

            try
            {
                using (var srcConn = tuChinhSangChiNhanh ? _factory.OpenPrimary() : _factory.OpenBranch())
                {
                    srcBp = DocBoPhanSql(srcConn);
                    srcCa = DocCaLamSql(srcConn);
                    srcNv = DocNhanVienSql(srcConn);
                }

                // Bước A: Ghi gói XML trung gian chuẩn
                var pkg = new XElement("GoiDongBoNhaHangSenVang",
                    new XAttribute("ThoiGian", kq.ThoiGian.ToString("yyyy-MM-ddTHH:mm:ss", Inv)),
                    new XAttribute("Chieu", tuChinhSangChiNhanh ? "PrimaryToBranch" : "BranchToPrimary"),
                    new XAttribute("TruongDongBoBoPhan", "MaBP,TenBoPhan,MoTa,MaTruongBoPhan"),
                    new XAttribute("TruongDongBoCaLam", "MaCa,TenCa,GioBatDau,GioKetThuc,HeSoLuong,SoNguoiToiDa,MauHienThi,MoTa"),
                    new XAttribute("TruongDongBoNhanVien", "MaNV,MaBP,HoTen,GioiTinh,NgaySinh,CCCD,SoDienThoai,Email,DiaChi,ChucVu,LoaiHinh,NgayVaoLam,LuongCoBan,LuongTheoGio,PhuCap,TrangThai,GhiChu"),
                    new XElement("BoPhans", srcBp.Select(b => new XElement("BoPhan",
                        new XAttribute("MaBP", b.MaBP),
                        new XElement("TenBoPhan", b.TenBoPhan),
                        new XElement("MoTa", b.MoTa ?? ""),
                        new XElement("MaTruongBoPhan", b.MaTruongBoPhan ?? "")))),
                    new XElement("CaLams", srcCa.Select(c => new XElement("CaLam",
                        new XAttribute("MaCa", c.MaCa),
                        new XElement("TenCa", c.TenCa),
                        new XElement("GioBatDau", c.GioBatDau.ToString(@"hh\:mm", Inv)),
                        new XElement("GioKetThuc", c.GioKetThuc.ToString(@"hh\:mm", Inv)),
                        new XElement("HeSoLuong", c.HeSoLuong.ToString("0.##", Inv)),
                        new XElement("SoNguoiToiDa", c.SoNguoiToiDa),
                        new XElement("MauHienThi", c.MauHienThi),
                        new XElement("MoTa", c.MoTa ?? "")))),
                    new XElement("NhanViens", srcNv.Select(n => new XElement("NhanVien",
                        new XAttribute("MaNV", n.MaNV),
                        new XAttribute("MaBP", n.MaBP),
                        new XElement("HoTen", n.HoTen),
                        new XElement("GioiTinh", n.GioiTinh.ToString()),
                        new XElement("NgaySinh", n.NgaySinh.ToString("yyyy-MM-dd", Inv)),
                        new XElement("CCCD", n.CCCD),
                        new XElement("SoDienThoai", n.SoDienThoai),
                        new XElement("Email", n.Email ?? ""),
                        new XElement("DiaChi", n.DiaChi ?? ""),
                        new XElement("ChucVu", n.ChucVu),
                        new XElement("LoaiHinh", n.LoaiHinh.ToString()),
                        new XElement("NgayVaoLam", n.NgayVaoLam.ToString("yyyy-MM-dd", Inv)),
                        new XElement("LuongCoBan", n.LuongCoBan.ToString("0", Inv)),
                        new XElement("LuongTheoGio", n.LuongTheoGio.ToString("0", Inv)),
                        new XElement("PhuCap", n.PhuCap.ToString("0", Inv)),
                        new XElement("TrangThai", n.TrangThai.ToString()),
                        new XElement("GhiChu", n.GhiChu ?? "")))));

                File.WriteAllText(fileXmlTrungGian, XmlMirrorService.FormatDocument(new XDocument(new XDeclaration("1.0", "utf-8", "yes"), pkg)), new UTF8Encoding(false));

                // Bước B: Đọc lại từ tệp XML trung gian & ghi vào CSDL đích kèm phát hiện bản ghi trùng (idempotent!)
                XDocument docSync;
                using (var xr = XmlReader.Create(fileXmlTrungGian, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                    docSync = XDocument.Load(xr);

                var syncMaNVs = docSync.Root.Element("NhanViens").Elements("NhanVien").Select(x => (string)x.Attribute("MaNV")).ToList();
                int boQuaTrung = 0;

                using (var dstConn = tuChinhSangChiNhanh ? _factory.OpenBranch() : _factory.OpenPrimary())
                {
                    var dstBpMap = DocBoPhanSql(dstConn).ToDictionary(b => b.MaBP, StringComparer.OrdinalIgnoreCase);
                    var dstCaMap = DocCaLamSql(dstConn).ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
                    var dstNvMap = DocNhanVienSql(dstConn).ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);

                    using var tran = dstConn.BeginTransaction();
                    try
                    {
                        foreach (var bEl in docSync.Root.Element("BoPhans").Elements("BoPhan"))
                        {
                            string ma = (string)bEl.Attribute("MaBP");
                            string ten = (string)bEl.Element("TenBoPhan");
                            string moTa = (string)bEl.Element("MoTa");
                            string trg = (string)bEl.Element("MaTruongBoPhan");
                            if (!dstBpMap.ContainsKey(ma))
                            {
                                using var ins = new SqlCommand("INSERT INTO dbo.BoPhan (MaBP, TenBoPhan, MoTa, MaTruongBoPhan) VALUES (@Ma, @Ten, @MoTa, @Trg)", dstConn, tran);
                                ins.Parameters.AddWithValue("@Ma", ma);
                                ins.Parameters.AddWithValue("@Ten", ten);
                                ins.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal(moTa));
                                ins.Parameters.AddWithValue("@Trg", WebHelpers.DbVal(trg));
                                ins.ExecuteNonQuery();
                            }
                            else
                            {
                                using var upd = new SqlCommand("UPDATE dbo.BoPhan SET TenBoPhan=@Ten, MoTa=@MoTa, MaTruongBoPhan=@Trg WHERE MaBP=@Ma", dstConn, tran);
                                upd.Parameters.AddWithValue("@Ma", ma);
                                upd.Parameters.AddWithValue("@Ten", ten);
                                upd.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal(moTa));
                                upd.Parameters.AddWithValue("@Trg", WebHelpers.DbVal(trg));
                                upd.ExecuteNonQuery();
                            }
                            kq.SoBoPhanDongBo++;
                        }

                        foreach (var cEl in docSync.Root.Element("CaLams").Elements("CaLam"))
                        {
                            string ma = (string)cEl.Attribute("MaCa");
                            if (!dstCaMap.ContainsKey(ma))
                            {
                                using var ins = new SqlCommand("INSERT INTO dbo.CaLam (MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa) VALUES (@Ma,@Ten,@Bd,@Kt,@Hs,@Max,@Mau,@MoTa)", dstConn, tran);
                                ins.Parameters.AddWithValue("@Ma", ma);
                                ins.Parameters.AddWithValue("@Ten", (string)cEl.Element("TenCa"));
                                ins.Parameters.AddWithValue("@Bd", (string)cEl.Element("GioBatDau"));
                                ins.Parameters.AddWithValue("@Kt", (string)cEl.Element("GioKetThuc"));
                                ins.Parameters.AddWithValue("@Hs", decimal.Parse((string)cEl.Element("HeSoLuong"), Inv));
                                ins.Parameters.AddWithValue("@Max", int.Parse((string)cEl.Element("SoNguoiToiDa"), Inv));
                                ins.Parameters.AddWithValue("@Mau", (string)cEl.Element("MauHienThi"));
                                ins.Parameters.AddWithValue("@MoTa", WebHelpers.DbVal((string)cEl.Element("MoTa")));
                                ins.ExecuteNonQuery();
                            }
                        }

                        foreach (var nEl in docSync.Root.Element("NhanViens").Elements("NhanVien"))
                        {
                            var nv = ElementThanhNhanVien(nEl);
                            if (dstNvMap.TryGetValue(nv.MaNV, out var cu))
                            {
                                if (GiongNhauNhanVien(cu, nv))
                                {
                                    boQuaTrung++;
                                    continue;
                                }
                                using var upd = new SqlCommand(@"
UPDATE dbo.NhanVien SET MaBP=@MaBP, HoTen=@HoTen, GioiTinh=@GT, NgaySinh=@NS, CCCD=@CCCD, SoDienThoai=@SDT,
    Email=@Email, DiaChi=@DC, ChucVu=@CV, LoaiHinh=@LH, NgayVaoLam=@NVL, LuongCoBan=@LCB, LuongTheoGio=@LG,
    PhuCap=@PC, TrangThai=@TT, GhiChu=@GC, NgayCapNhat=SYSDATETIME()
WHERE MaNV=@MaNV", dstConn, tran);
                                GanThamSoNhanVien(upd, nv);
                                upd.ExecuteNonQuery();
                                kq.SoNhanVienCapNhat++;
                                kq.ChiTiet.Add($"Cập nhật từ XML trung gian: {nv.MaNV} – {nv.HoTen}");
                            }
                            else
                            {
                                using var ins = new SqlCommand(@"
INSERT INTO dbo.NhanVien (MaNV, MaBP, HoTen, GioiTinh, NgaySinh, CCCD, SoDienThoai, Email, DiaChi, ChucVu, LoaiHinh, NgayVaoLam, LuongCoBan, LuongTheoGio, PhuCap, TrangThai, GhiChu, NgayCapNhat)
VALUES (@MaNV, @MaBP, @HoTen, @GT, @NS, @CCCD, @SDT, @Email, @DC, @CV, @LH, @NVL, @LCB, @LG, @PC, @TT, @GC, SYSDATETIME())", dstConn, tran);
                                GanThamSoNhanVien(ins, nv);
                                ins.ExecuteNonQuery();
                                kq.SoNhanVienThemMoi++;
                                kq.ChiTiet.Add($"Thêm mới từ XML trung gian: {nv.MaNV} – {nv.HoTen}");
                            }
                        }

                        tran.Commit();
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }

                // Bước C: HẬU KIỂM CSDL ĐÍCH (đọc lại thật bằng kết nối mới trước khi dám báo thành công!)
                int soXacMinh = 0;
                using (var verifyConn = tuChinhSangChiNhanh ? _factory.OpenBranch() : _factory.OpenPrimary())
                {
                    var dstIds = new HashSet<string>(DocNhanVienSql(verifyConn).Select(x => x.MaNV), StringComparer.OrdinalIgnoreCase);
                    soXacMinh = syncMaNVs.Count(id => dstIds.Contains(id));
                }

                if (soXacMinh < syncMaNVs.Count)
                {
                    kq.ThanhCong = false;
                    kq.ChiTiet.Insert(0, $"CẢNH BÁO HẬU KIỂM: Chỉ xác minh được {soXacMinh}/{syncMaNVs.Count} nhân viên tại CSDL đích!");
                    return kq;
                }

                // Bước D: Ghi lịch sử đồng bộ vào cả Branch/Primary (tại Branch luôn có LichSuDongBo; ưu tiên ghi Branch & Primary)
                string note = $"Thêm {kq.SoNhanVienThemMoi}, cập nhật {kq.SoNhanVienCapNhat}, trùng bỏ qua {boQuaTrung}; hậu kiểm đích {soXacMinh}/{syncMaNVs.Count} NV.";
                GhiLichSuDongBo(kq.ChieuDongBo, Path.GetFileName(fileXmlTrungGian), kq.SoBoPhanDongBo, syncMaNVs.Count, srcCa.Count, soXacMinh, note);

                if (!tuChinhSangChiNhanh)
                {
                    _mirror.DongBoBoPhanRaXml();
                    _mirror.DongBoNhanVienRaXml();
                }

                kq.ThanhCong = true;
                kq.ChiTiet.Insert(0, $"Xác minh CSDL đích thành công {soXacMinh}/{syncMaNVs.Count} mã nhân viên · Phát hiện trùng dữ liệu (bỏ qua không chèn lặp): {boQuaTrung} bản ghi.");
                return kq;
            }
            catch (Exception ex)
            {
                kq.ThanhCong = false;
                kq.ChiTiet.Add("Đồng bộ thất bại do lỗi kết nối/SQL: " + ex.Message);
                return kq;
            }
        }

        public List<DongLichSuDongBo> LayLichSuDongBo()
        {
            var ds = new List<DongLichSuDongBo>();
            try
            {
                using var conn = _factory.OpenPrimary();
                using var cmd = new SqlCommand("SELECT TOP 20 Id, ThoiGian, ChieuDongBo, DuongDanXml, SoBoPhan, SoNhanVien, SoCaLam, GhiChu FROM dbo.LichSuDongBo ORDER BY Id DESC", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    ds.Add(new DongLichSuDongBo
                    {
                        Id = r.GetInt32(0),
                        ThoiGian = r.GetDateTime(1),
                        ChieuDongBo = r.GetString(2),
                        DuongDanXml = r.GetString(3),
                        SoBoPhan = r.GetInt32(4),
                        SoNhanVien = r.GetInt32(5),
                        SoCaLam = r.GetInt32(6),
                        GhiChu = WebHelpers.Str(r, 7)
                    });
                }
            }
            catch
            {
                // Nếu Primary offline trả rỗng an toàn.
            }
            return ds;
        }

        public List<DongDoiChieuBaNoi> TaoBangDoiChieuBaNoi(bool tuChinhSangChiNhanh, string xmlTrungGianPath = null)
        {
            var list = new List<DongDoiChieuBaNoi>();
            try
            {
                using var srcConn = tuChinhSangChiNhanh ? _factory.OpenPrimary() : _factory.OpenBranch();
                using var dstConn = tuChinhSangChiNhanh ? _factory.OpenBranch() : _factory.OpenPrimary();

                var srcMap = DocNhanVienSql(srcConn).ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);
                var dstMap = DocNhanVienSql(dstConn).ToDictionary(n => n.MaNV, StringComparer.OrdinalIgnoreCase);
                var xmlMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                if (string.IsNullOrWhiteSpace(xmlTrungGianPath))
                {
                    var latest = Directory.GetFiles(_paths.ExportsDir, "SyncWeb_*.xml").OrderByDescending(f => f).FirstOrDefault();
                    xmlTrungGianPath = latest;
                }
                if (!string.IsNullOrWhiteSpace(xmlTrungGianPath) && File.Exists(xmlTrungGianPath))
                {
                    using var xr = XmlReader.Create(xmlTrungGianPath, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
                    var doc = XDocument.Load(xr);
                    foreach (var el in doc.Descendants("NhanVien"))
                    {
                        string id = (string)el.Attribute("MaNV");
                        if (!string.IsNullOrWhiteSpace(id)) xmlMap[id] = (string)el.Element("HoTen") ?? "";
                    }
                }

                var allIds = srcMap.Keys.Union(dstMap.Keys, StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (string id in allIds)
                {
                    srcMap.TryGetValue(id, out var s);
                    dstMap.TryGetValue(id, out var d);
                    bool coXml = xmlMap.TryGetValue(id, out var xTen);
                    bool khop = s != null && d != null && coXml && s.HoTen == d.HoTen && xTen == s.HoTen;
                    list.Add(new DongDoiChieuBaNoi
                    {
                        MaNV = id,
                        HoTenNguon = s?.HoTen ?? "—",
                        BoPhanNguon = s?.MaBP ?? "—",
                        CoTrongXmlTrungGian = coXml,
                        HoTenXml = coXml ? xTen : "—",
                        CoTrongDich = d != null,
                        HoTenDich = d?.HoTen ?? "—",
                        ChucVuDich = d?.ChucVu ?? "—",
                        KhopCaBaNoi = khop
                    });
                }
            }
            catch
            {
                // Khi mất kết nối SQL, trả về rỗng để giao diện hiển thị trạng thái kết nối.
            }
            return list
                .OrderByDescending(r => r.KhopCaBaNoi)
                .ThenByDescending(r => r.CoTrongXmlTrungGian)
                .ThenBy(r => r.MaNV, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private void GhiLichSuDongBo(string chieu, string fileXml, int bp, int nv, int ca, int xacMinh, string ghiChu)
        {
            using var conn = _factory.OpenPrimary();
            using var cmd = new SqlCommand(@"
INSERT INTO dbo.LichSuDongBo (ChieuDongBo, DuongDanXml, SoBoPhan, SoNhanVien, SoCaLam, SoNhanVienXacMinh, GhiChu)
VALUES (@Chieu, @Xml, @BP, @NV, @Ca, @XM, @GC)", conn);
            cmd.Parameters.AddWithValue("@Chieu", chieu);
            cmd.Parameters.AddWithValue("@Xml", fileXml);
            cmd.Parameters.AddWithValue("@BP", bp);
            cmd.Parameters.AddWithValue("@NV", nv);
            cmd.Parameters.AddWithValue("@Ca", ca);
            cmd.Parameters.AddWithValue("@XM", xacMinh);
            cmd.Parameters.AddWithValue("@GC", ghiChu);
            cmd.ExecuteNonQuery();
        }

        private static bool GiongNhauNhanVien(NhanVien a, NhanVien b)
            => string.Equals(a.MaBP, b.MaBP, StringComparison.OrdinalIgnoreCase)
               && a.HoTen == b.HoTen
               && a.GioiTinh == b.GioiTinh
               && a.NgaySinh.Date == b.NgaySinh.Date
               && a.CCCD == b.CCCD
               && a.SoDienThoai == b.SoDienThoai
               && (a.Email ?? "") == (b.Email ?? "")
               && (a.DiaChi ?? "") == (b.DiaChi ?? "")
               && a.ChucVu == b.ChucVu
               && a.LoaiHinh == b.LoaiHinh
               && a.NgayVaoLam.Date == b.NgayVaoLam.Date
               && a.LuongCoBan == b.LuongCoBan
               && a.LuongTheoGio == b.LuongTheoGio
               && a.PhuCap == b.PhuCap
               && a.TrangThai == b.TrangThai
               && (a.GhiChu ?? "") == (b.GhiChu ?? "");

        private static NhanVien ElementThanhNhanVien(XElement e)
        {
            string hoTen = (string)e.Element("HoTen");
            string maBP = (string)e.Attribute("MaBP") ?? (string)e.Element("MaBP");
            if (string.IsNullOrWhiteSpace(hoTen)) throw new BusinessException("Thiếu họ tên nhân viên.");
            if (string.IsNullOrWhiteSpace(maBP)) throw new BusinessException("Thiếu mã bộ phận (MaBP).");

            if (!Enum.TryParse<GioiTinh>((string)e.Element("GioiTinh"), true, out var gt)) gt = GioiTinh.Nam;
            if (!Enum.TryParse<LoaiHinhLamViec>((string)e.Attribute("LoaiHinh") ?? (string)e.Element("LoaiHinh"), true, out var lh)) lh = LoaiHinhLamViec.ToanThoiGian;
            if (!Enum.TryParse<TrangThaiNhanVien>((string)e.Attribute("TrangThai") ?? (string)e.Element("TrangThai"), true, out var tt)) tt = TrangThaiNhanVien.DangLam;

            string rawNs = (string)e.Element("NgaySinh");
            if (!DateTime.TryParseExact(rawNs, "yyyy-MM-dd", Inv, DateTimeStyles.None, out var ns))
                throw new BusinessException($"Ngày sinh không đúng định dạng yyyy-MM-dd ('{rawNs}').");
            string rawNvl = (string)e.Element("NgayVaoLam");
            if (!DateTime.TryParseExact(rawNvl, "yyyy-MM-dd", Inv, DateTimeStyles.None, out var nvl))
                throw new BusinessException($"Ngày vào làm không đúng định dạng yyyy-MM-dd ('{rawNvl}').");

            decimal.TryParse((string)e.Element("LuongCoBan") ?? "0", NumberStyles.Any, Inv, out var lcb);
            decimal.TryParse((string)e.Element("LuongTheoGio") ?? "0", NumberStyles.Any, Inv, out var lg);
            decimal.TryParse((string)e.Element("PhuCap") ?? "0", NumberStyles.Any, Inv, out var pc);

            return new NhanVien
            {
                MaNV = ((string)e.Attribute("MaNV") ?? (string)e.Element("MaNV") ?? "").Trim(),
                MaBP = maBP.Trim(),
                HoTen = hoTen.Trim(),
                GioiTinh = gt,
                NgaySinh = ns.Date,
                CCCD = (string)e.Element("CCCD") ?? "",
                SoDienThoai = (string)e.Element("SoDienThoai") ?? "",
                Email = (string)e.Element("Email"),
                DiaChi = (string)e.Element("DiaChi"),
                ChucVu = (string)e.Element("ChucVu") ?? "",
                LoaiHinh = lh,
                NgayVaoLam = nvl.Date,
                LuongCoBan = lcb,
                LuongTheoGio = lg,
                PhuCap = pc,
                TrangThai = tt,
                GhiChu = (string)e.Element("GhiChu")
            };
        }

        private static List<BoPhan> DocBoPhanSql(SqlConnection conn)
        {
            var ds = new List<BoPhan>();
            using var cmd = new SqlCommand("SELECT MaBP, TenBoPhan, MoTa, MaTruongBoPhan FROM dbo.BoPhan ORDER BY MaBP", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ds.Add(new BoPhan
                {
                    MaBP = r.GetString(0),
                    TenBoPhan = r.GetString(1),
                    MoTa = WebHelpers.Str(r, 2),
                    MaTruongBoPhan = WebHelpers.Str(r, 3)
                });
            }
            return ds;
        }

        private static List<CaLam> DocCaLamSql(SqlConnection conn)
        {
            var ds = new List<CaLam>();
            using var cmd = new SqlCommand("SELECT MaCa, TenCa, GioBatDau, GioKetThuc, HeSoLuong, SoNguoiToiDa, MauHienThi, MoTa FROM dbo.CaLam ORDER BY MaCa", conn);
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
            return ds;
        }

        private static List<NhanVien> DocNhanVienSql(SqlConnection conn)
        {
            var ds = new List<NhanVien>();
            using var cmd = new SqlCommand(@"
SELECT MaNV, MaBP, HoTen, GioiTinh, NgaySinh, CCCD, SoDienThoai, Email, DiaChi,
       ChucVu, LoaiHinh, NgayVaoLam, LuongCoBan, LuongTheoGio, PhuCap, TrangThai, GhiChu
FROM dbo.NhanVien ORDER BY MaNV", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                ds.Add(new NhanVien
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
                    GhiChu = WebHelpers.Str(r, 16)
                });
            }
            return ds;
        }

        private static void GanThamSoNhanVien(SqlCommand cmd, NhanVien nv)
        {
            cmd.Parameters.AddWithValue("@MaNV", nv.MaNV);
            cmd.Parameters.AddWithValue("@MaBP", nv.MaBP);
            cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
            cmd.Parameters.AddWithValue("@GT", nv.GioiTinh.ToString());
            cmd.Parameters.AddWithValue("@NS", nv.NgaySinh.Date);
            cmd.Parameters.AddWithValue("@CCCD", nv.CCCD);
            cmd.Parameters.AddWithValue("@SDT", nv.SoDienThoai);
            cmd.Parameters.AddWithValue("@Email", WebHelpers.DbVal(nv.Email));
            cmd.Parameters.AddWithValue("@DC", WebHelpers.DbVal(nv.DiaChi));
            cmd.Parameters.AddWithValue("@CV", nv.ChucVu);
            cmd.Parameters.AddWithValue("@LH", nv.LoaiHinh.ToString());
            cmd.Parameters.AddWithValue("@NVL", nv.NgayVaoLam.Date);
            cmd.Parameters.AddWithValue("@LCB", nv.LuongCoBan);
            cmd.Parameters.AddWithValue("@LG", nv.LuongTheoGio);
            cmd.Parameters.AddWithValue("@PC", nv.PhuCap);
            cmd.Parameters.AddWithValue("@TT", nv.TrangThai.ToString());
            cmd.Parameters.AddWithValue("@GC", WebHelpers.DbVal(nv.GhiChu));
        }

        private KetQuaThaoTacXml TaoKetQuaXml(string xmlPath, string ma, string hashTruoc, string msg)
        {
            string hashSau = _mirror.ComputeSha256(xmlPath);
            var fi = new FileInfo(xmlPath);
            return new KetQuaThaoTacXml
            {
                PhuongThuc = "XDocument (LINQ to XML) + CaLam.xsd",
                TenFile = TepXml.CaLam,
                DuongDanFile = xmlPath,
                MaBanGhi = ma,
                HashTruoc = hashTruoc,
                HashSau = hashSau,
                KichThuocBytes = fi.Exists ? fi.Length : 0L,
                ThoiGianSuaFile = fi.Exists ? fi.LastWriteTime : DateTime.Now,
                DaThayDoiTrenDia = !string.Equals(hashTruoc, hashSau, StringComparison.Ordinal),
                ThongDiep = msg,
                NoiDungXml = File.Exists(xmlPath) ? File.ReadAllText(xmlPath, Encoding.UTF8) : ""
            };
        }

        private static CauXPathMau Mau(string moTa, string tenFile, string bieuThuc)
            => new CauXPathMau { MoTa = moTa, TenFile = tenFile, BieuThuc = bieuThuc };

        // =================== 6. XEM 33 TỆP HỆ THỐNG & SỬA TRỰC TIẾP 8 TỆP XML CÓ XSD ===================

        public List<MucTepHeThongXml> LayDanhSach33TepHeThong()
        {
            var ds = new List<MucTepHeThongXml>();
            foreach (string ten in TepXml.TatCa)
            {
                string full = _paths.GetXmlPath(ten);
                long size = File.Exists(full) ? new FileInfo(full).Length : 0L;
                ds.Add(new MucTepHeThongXml
                {
                    Nhom = "XML",
                    TenFile = ten,
                    KichThuocBytes = size,
                    SoBanGhi = File.Exists(full) ? _mirror.DemBanGhiTrongXml(ten) : 0,
                    HopLeXsd = File.Exists(full) && _mirror.KiemTraXsd(ten).Count == 0,
                    ChoPhepSua = true
                });
            }

            if (Directory.Exists(_paths.SchemaDir))
            {
                foreach (string file in Directory.GetFiles(_paths.SchemaDir, "*.xsd").OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase))
                {
                    var fi = new FileInfo(file);
                    ds.Add(new MucTepHeThongXml { Nhom = "XSD", TenFile = fi.Name, KichThuocBytes = fi.Length, ChoPhepSua = false });
                }
            }

            if (Directory.Exists(_paths.DtdDir))
            {
                foreach (string file in Directory.GetFiles(_paths.DtdDir, "*.dtd").OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase))
                {
                    var fi = new FileInfo(file);
                    ds.Add(new MucTepHeThongXml { Nhom = "DTD", TenFile = fi.Name, KichThuocBytes = fi.Length, ChoPhepSua = false });
                }
            }

            if (Directory.Exists(_paths.ReportDir))
            {
                foreach (string file in Directory.GetFiles(_paths.ReportDir, "*.xslt").OrderBy(f => Path.GetFileName(f), StringComparer.OrdinalIgnoreCase))
                {
                    var fi = new FileInfo(file);
                    ds.Add(new MucTepHeThongXml { Nhom = "XSLT", TenFile = fi.Name, KichThuocBytes = fi.Length, ChoPhepSua = false });
                }
            }

            return ds;
        }

        public XmlXemSuaViewModel TaoViewXemSuaXml(string nhom = "XML", string tenFile = "NhanVien.xml")
        {
            var ds = LayDanhSach33TepHeThong();
            string nhomChuan = string.IsNullOrWhiteSpace(nhom) ? "XML" : nhom.Trim().ToUpperInvariant();
            string rawTen = string.IsNullOrWhiteSpace(tenFile) ? TepXml.NhanVien : tenFile.Trim();

            var found = ds.FirstOrDefault(x =>
                string.Equals(x.Nhom, nhomChuan, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(x.TenFile, rawTen, StringComparison.OrdinalIgnoreCase));

            var vm = new XmlXemSuaViewModel
            {
                DanhSachTep = ds
            };

            if (found == null)
            {
                found = ds.FirstOrDefault(x => x.Nhom == "XML" && x.TenFile == TepXml.NhanVien) ?? ds.First();
                vm.ThongBaoLoi = "Tên tệp không hợp lệ hoặc nằm ngoài danh mục hệ thống (XML/XSD/DTD/XSLT).";
            }

            string fullPath = LayDuongDanAnToanTheoNhom(found.Nhom, found.TenFile);
            string text = File.Exists(fullPath) ? File.ReadAllText(fullPath, Encoding.UTF8) : "";
            vm.NhomDangChon = found.Nhom;
            vm.TenFileDangChon = found.TenFile;
            vm.ChoPhepSua = found.ChoPhepSua;
            vm.NoiDung = text;
            vm.HashSha256 = _mirror.ComputeSha256(fullPath);
            vm.SoDong = string.IsNullOrEmpty(text) ? 0 : text.Replace("\r\n", "\n").Split('\n').Length;
            return vm;
        }

        public XmlXemSuaViewModel LuuNoiDungXmlTrucTiep(string tenFile, string noiDungXml, bool dongBoLaiSql)
        {
            _guard.DamBaoQuyenSua(ChucNangWeb.CongCuXml);
            string trimmed = (tenFile ?? "").Trim();
            string validFile = TepXml.TatCa.FirstOrDefault(t => string.Equals(t, trimmed, StringComparison.OrdinalIgnoreCase));
            if (validFile == null)
                throw new BusinessException("Chỉ được phép chỉnh sửa trực tiếp 8 tệp XML dữ liệu trong danh mục hệ thống.");

            if (string.IsNullOrWhiteSpace(noiDungXml))
                throw new BusinessException("Nội dung XML không được để trống.");
            if (Encoding.UTF8.GetByteCount(noiDungXml) > 15 * 1024 * 1024)
                throw new BusinessException("Nội dung XML vượt quá giới hạn 15 MB.");

            string fullPath = _paths.GetXmlPath(validFile);
            var ds = LayDanhSach33TepHeThong();
            var loiXsd = _mirror.KiemTraXsdNoiDung(validFile, noiDungXml);

            if (loiXsd.Count > 0)
            {
                return new XmlXemSuaViewModel
                {
                    NhomDangChon = "XML",
                    TenFileDangChon = validFile,
                    ChoPhepSua = true,
                    NoiDung = noiDungXml,
                    HashSha256 = _mirror.ComputeSha256(fullPath),
                    SoDong = noiDungXml.Replace("\r\n", "\n").Split('\n').Length,
                    DongBoLaiSql = dongBoLaiSql,
                    DanhSachTep = ds,
                    LoiXsd = loiXsd,
                    DaLuuThanhCong = false,
                    ThongBaoLoi = $"Từ chối lưu {validFile}: phát hiện {loiXsd.Count} lỗi theo lược đồ {TepXml.TenSchema(validFile)}. Tệp trên đĩa được giữ nguyên."
                };
            }

            XDocument doc;
            try
            {
                var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
                using var sr = new StringReader(noiDungXml);
                using var xr = XmlReader.Create(sr, settings);
                doc = XDocument.Load(xr);
            }
            catch (Exception ex)
            {
                return new XmlXemSuaViewModel
                {
                    NhomDangChon = "XML",
                    TenFileDangChon = validFile,
                    ChoPhepSua = true,
                    NoiDung = noiDungXml,
                    HashSha256 = _mirror.ComputeSha256(fullPath),
                    SoDong = noiDungXml.Replace("\r\n", "\n").Split('\n').Length,
                    DongBoLaiSql = dongBoLaiSql,
                    DanhSachTep = ds,
                    LoiXsd = new List<LoiXml> { new LoiXml { MucDo = "Lỗi cú pháp", NoiDung = ex.Message } },
                    DaLuuThanhCong = false,
                    ThongBaoLoi = "Cú pháp XML không hợp lệ: " + ex.Message
                };
            }

            byte[] backupBytes = File.Exists(fullPath) ? File.ReadAllBytes(fullPath) : null;
            _mirror.LuuXDocumentCoKiemTraXsd(validFile, doc);

            if (dongBoLaiSql)
            {
                try
                {
                    _dbInit.ReloadPrimaryFromCurrentXml();
                }
                catch (Exception ex)
                {
                    if (backupBytes != null)
                        File.WriteAllBytes(fullPath, backupBytes);
                    try { _dbInit.ReloadPrimaryFromCurrentXml(); } catch { }

                    return new XmlXemSuaViewModel
                    {
                        NhomDangChon = "XML",
                        TenFileDangChon = validFile,
                        ChoPhepSua = true,
                        NoiDung = noiDungXml,
                        HashSha256 = _mirror.ComputeSha256(fullPath),
                        SoDong = noiDungXml.Replace("\r\n", "\n").Split('\n').Length,
                        DongBoLaiSql = dongBoLaiSql,
                        DanhSachTep = LayDanhSach33TepHeThong(),
                        LoiXsd = new List<LoiXml> { new LoiXml { MucDo = "Lỗi quan hệ SQL", NoiDung = ex.Message } },
                        DaLuuThanhCong = false,
                        ThongBaoLoi = $"Dữ liệu hợp lệ XSD nhưng vi phạm ràng buộc SQL Server nên đã khôi phục lại bản trước đó: {ex.Message}"
                    };
                }
            }

            string formatted = File.Exists(fullPath) ? File.ReadAllText(fullPath, Encoding.UTF8) : noiDungXml;
            return new XmlXemSuaViewModel
            {
                NhomDangChon = "XML",
                TenFileDangChon = validFile,
                ChoPhepSua = true,
                NoiDung = formatted,
                HashSha256 = _mirror.ComputeSha256(fullPath),
                SoDong = formatted.Replace("\r\n", "\n").Split('\n').Length,
                DongBoLaiSql = dongBoLaiSql,
                DanhSachTep = LayDanhSach33TepHeThong(),
                DaLuuThanhCong = true,
                ThongBaoThanhCong = dongBoLaiSql
                    ? $"Đã kiểm tra XSD thành công, lưu {validFile} và đồng bộ lại SQL Server Primary."
                    : $"Đã kiểm tra XSD thành công và lưu trực tiếp {validFile} (giữ bản .bak)."
            };
        }

        private string LayDuongDanAnToanTheoNhom(string nhom, string tenFile)
        {
            return nhom switch
            {
                "XML" => _paths.GetXmlPath(tenFile),
                "XSD" => _paths.GetSchemaPath(tenFile),
                "DTD" => Path.Combine(_paths.DtdDir, tenFile),
                "XSLT" => _paths.GetReportPath(tenFile),
                _ => _paths.GetXmlPath(TepXml.NhanVien)
            };
        }
    }
}
