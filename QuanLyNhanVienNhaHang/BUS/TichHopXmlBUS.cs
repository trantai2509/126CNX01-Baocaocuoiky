using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>
    /// Tầng nghiệp vụ hợp nhất các kỹ thuật XML + ADO.NET (4.1 đến 4.8):
    /// nhập XML vào CSDL, truy vấn/xuất LINQ to XML, thao tác DOM/XDocument trực tiếp trên file đĩa,
    /// chuyển đổi quan hệ SQL &lt;-&gt; XML phân cấp + DataSet.ReadXml + FOR XML, và đồng bộ 2 CSDL qua XML trung gian.
    /// </summary>
    public class TichHopXmlBUS
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private readonly SqlDbManager _sql;
        private readonly NhanVienBUS _nvBus = new NhanVienBUS();
        private readonly BoPhanBUS _bpBus = new BoPhanBUS();

        public TichHopXmlBUS() : this(new SqlDbManager())
        {
        }

        public TichHopXmlBUS(SqlDbManager sql)
        {
            _sql = sql ?? new SqlDbManager();
        }

        // ============================== 4.1 NHẬP XML VÀO CSDL & KHO XML ==============================

        /// <summary>Tạo file XML mẫu gồm cả nhân viên hợp lệ, bản ghi trùng và bản ghi sai định dạng để kiểm thử mục 4.1.</summary>
        public string TaoFileXmlMauNhap(string duongDan)
        {
            var goc = new XElement("DanhSachNhanVien",
                new XElement("NhanVien",
                    new XAttribute("MaNV", ""),
                    new XAttribute("MaBP", "BP01"),
                    new XElement("HoTen", "Trần Gia Hân"),
                    new XElement("GioiTinh", "Nu"),
                    new XElement("NgaySinh", "2001-05-14"),
                    new XElement("CCCD", "079301099811"),
                    new XElement("SoDienThoai", "0918776611"),
                    new XElement("Email", "han.tran@senvang.vn"),
                    new XElement("DiaChi", "45 Phan Xích Long, Phú Nhuận, TP.HCM"),
                    new XElement("ChucVu", "Nhân viên phục vụ VIP"),
                    new XElement("LoaiHinh", "ToanThoiGian"),
                    new XElement("NgayVaoLam", "2026-11-20"),
                    new XElement("LuongCoBan", "8200000"),
                    new XElement("LuongTheoGio", "0"),
                    new XElement("PhuCap", "400000"),
                    new XElement("TrangThai", "DangLam"),
                    new XElement("GhiChu", "Nhập từ file XML mẫu")),
                new XElement("NhanVien",
                    new XAttribute("MaNV", ""),
                    new XAttribute("MaBP", "BP06"),
                    new XElement("HoTen", "Huỳnh Tấn Phát"),
                    new XElement("GioiTinh", "Nam"),
                    new XElement("NgaySinh", "1999-08-22"),
                    new XElement("CCCD", "079099099812"),
                    new XElement("SoDienThoai", "0918776612"),
                    new XElement("Email", "phat.huynh@senvang.vn"),
                    new XElement("DiaChi", "108 Hai Bà Trưng, Quận 1, TP.HCM"),
                    new XElement("ChucVu", "Nhân viên pha chế (Bartender)"),
                    new XElement("LoaiHinh", "BanThoiGian"),
                    new XElement("NgayVaoLam", "2026-11-22"),
                    new XElement("LuongCoBan", "0"),
                    new XElement("LuongTheoGio", "34000"),
                    new XElement("PhuCap", "0"),
                    new XElement("TrangThai", "DangLam"),
                    new XElement("GhiChu", "Nhập từ file XML mẫu")),
                new XElement("NhanVien",
                    new XAttribute("MaNV", "NV_SAI_BP"),
                    new XAttribute("MaBP", "BP99"),
                    new XElement("HoTen", "Hồ Sơ Lỗi Bộ Phận"),
                    new XElement("GioiTinh", "Nam"),
                    new XElement("NgaySinh", "2000-01-01"),
                    new XElement("CCCD", "12345"),
                    new XElement("SoDienThoai", "0901"),
                    new XElement("ChucVu", "Phục vụ"),
                    new XElement("LoaiHinh", "ToanThoiGian"),
                    new XElement("NgayVaoLam", "2026-11-20"),
                    new XElement("LuongCoBan", "6000000"),
                    new XElement("TrangThai", "DangLam")));

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), goc);
            string dir = Path.GetDirectoryName(Path.GetFullPath(duongDan));
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            using (var w = XmlWriter.Create(duongDan, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
            {
                doc.Save(w);
            }
            return Path.GetFullPath(duongDan);
        }

        /// <summary>Đọc file XML nhân sự, kiểm tra cấu trúc + nghiệp vụ + khóa ngoại và lưu vào XML + CSDL SQL.</summary>
        public KetQuaNhapXml NhapDuLieuNhanVienTuXml(string duongDanFile, bool capNhatNeuTrung = true)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CongCuXml);
            if (string.IsNullOrWhiteSpace(duongDanFile) || !File.Exists(duongDanFile))
                throw new BusinessException("Không tìm thấy file XML cần nhập: " + duongDanFile);

            var fi = new FileInfo(duongDanFile);
            if (fi.Length > 20L * 1024L * 1024L)
                throw new BusinessException("File XML vượt quá giới hạn an toàn 20 MB.");

            var kq = new KetQuaNhapXml { DuongDanFile = Path.GetFullPath(duongDanFile) };
            XDocument doc;
            try
            {
                var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
                using (XmlReader xr = XmlReader.Create(duongDanFile, settings))
                {
                    doc = XDocument.Load(xr);
                }
            }
            catch (Exception ex)
            {
                kq.ThongDiep = "File XML không đúng cú pháp: " + ex.Message;
                kq.ChiTietLoi.Add(kq.ThongDiep);
                return kq;
            }

            List<XElement> nodes = doc.Descendants("NhanVien").ToList();
            kq.SoDongTrongFile = nodes.Count;
            if (nodes.Count == 0)
            {
                kq.ThongDiep = "Không tìm thấy phần tử <NhanVien> nào trong file XML.";
                kq.ChiTietLoi.Add(kq.ThongDiep);
                return kq;
            }

            var nvDal = new NhanVienDAL();
            List<NhanVien> hienCo = nvDal.LayTatCa();
            var maHienCo = new HashSet<string>(hienCo.Select(x => x.MaNV), StringComparer.OrdinalIgnoreCase);
            var maBoPhanHopLe = new HashSet<string>(new BoPhanDAL().LayTatCa().Select(b => b.MaBP), StringComparer.OrdinalIgnoreCase);
            var daLuuThanhCong = new List<NhanVien>();

            int stt = 0;
            foreach (XElement e in nodes)
            {
                stt++;
                try
                {
                    NhanVien nv = ChuyenElementThanhNhanVien(e);
                    if (string.IsNullOrWhiteSpace(nv.MaNV))
                        nv.MaNV = _nvBus.TaoMaMoi();

                    if (!maBoPhanHopLe.Contains(nv.MaBP ?? ""))
                        throw new BusinessException("Không tìm thấy mã bộ phận '" + nv.MaBP + "' trong BoPhan.xml.");

                    bool daTonTai = maHienCo.Contains(nv.MaNV);
                    if (daTonTai && !capNhatNeuTrung)
                    {
                        kq.SoBoQua++;
                        kq.ChiTietLoi.Add("Dòng #" + stt + " (" + nv.MaNV + "): Trùng mã nhân viên, đã chọn bỏ qua.");
                        continue;
                    }

                    if (daTonTai)
                    {
                        _nvBus.CapNhat(nv);
                        kq.SoCapNhat++;
                        kq.ChiTietKetQua.Add("Cập nhật " + nv.MaNV + " – " + nv.HoTen);
                    }
                    else
                    {
                        _nvBus.Them(nv);
                        maHienCo.Add(nv.MaNV);
                        kq.SoThemMoi++;
                        kq.ChiTietKetQua.Add("Thêm mới " + nv.MaNV + " – " + nv.HoTen);
                    }
                    daLuuThanhCong.Add(nv);
                }
                catch (Exception ex)
                {
                    kq.SoBoQua++;
                    string ma = (string)e.Attribute("MaNV") ?? (string)e.Element("MaNV") ?? ("#" + stt);
                    kq.ChiTietLoi.Add("Bản ghi " + ma + ": " + ex.Message.Replace("\n", " | "));
                }
            }

            if (daLuuThanhCong.Count > 0)
            {
                _sql.NhapNhanVienVaoSql(daLuuThanhCong, false, true);
                kq.DaDongBoSql = true;
            }

            kq.ThanhCong = daLuuThanhCong.Count > 0;
            kq.ThongDiep = string.Format(Inv,
                "Xử lý {0} bản ghi XML: thêm mới {1}, cập nhật {2}, bỏ qua/lỗi {3}.",
                kq.SoDongTrongFile, kq.SoThemMoi, kq.SoCapNhat, kq.SoBoQua);
            return kq;
        }

        private static NhanVien ChuyenElementThanhNhanVien(XElement e)
        {
            string maNV = DocGiaTri(e, "MaNV");
            string maBP = DocGiaTri(e, "MaBP");
            string hoTen = DocGiaTri(e, "HoTen");
            if (string.IsNullOrWhiteSpace(hoTen)) throw new BusinessException("Thiếu họ tên nhân viên.");
            if (string.IsNullOrWhiteSpace(maBP)) throw new BusinessException("Thiếu mã bộ phận (MaBP).");

            GioiTinh gt;
            if (!Enum.TryParse(DocGiaTri(e, "GioiTinh"), true, out gt)) gt = GioiTinh.Nam;

            LoaiHinhLamViec lh;
            if (!Enum.TryParse(DocGiaTri(e, "LoaiHinh"), true, out lh)) lh = LoaiHinhLamViec.ToanThoiGian;

            TrangThaiNhanVien tt;
            if (!Enum.TryParse(DocGiaTri(e, "TrangThai"), true, out tt)) tt = TrangThaiNhanVien.DangLam;

            DateTime ngaySinh;
            string rawNs = DocGiaTri(e, "NgaySinh");
            if (!DateTime.TryParseExact(rawNs, "yyyy-MM-dd", Inv, DateTimeStyles.None, out ngaySinh)
                && !DateTime.TryParse(rawNs, Inv, DateTimeStyles.None, out ngaySinh))
                throw new BusinessException("Ngày sinh không đúng định dạng yyyy-MM-dd ('" + rawNs + "').");

            DateTime ngayVaoLam;
            string rawNvl = DocGiaTri(e, "NgayVaoLam");
            if (!DateTime.TryParseExact(rawNvl, "yyyy-MM-dd", Inv, DateTimeStyles.None, out ngayVaoLam)
                && !DateTime.TryParse(rawNvl, Inv, DateTimeStyles.None, out ngayVaoLam))
                throw new BusinessException("Ngày vào làm không đúng định dạng yyyy-MM-dd ('" + rawNvl + "').");

            decimal luongCoBan = ParseSo(DocGiaTri(e, "LuongCoBan"));
            decimal luongGio = ParseSo(DocGiaTri(e, "LuongTheoGio"));
            decimal phuCap = ParseSo(DocGiaTri(e, "PhuCap"));

            return new NhanVien
            {
                MaNV = maNV,
                MaBP = maBP,
                HoTen = hoTen,
                GioiTinh = gt,
                NgaySinh = ngaySinh.Date,
                CCCD = DocGiaTri(e, "CCCD"),
                SoDienThoai = DocGiaTri(e, "SoDienThoai"),
                Email = DocGiaTri(e, "Email"),
                DiaChi = DocGiaTri(e, "DiaChi"),
                ChucVu = DocGiaTri(e, "ChucVu"),
                LoaiHinh = lh,
                NgayVaoLam = ngayVaoLam.Date,
                LuongCoBan = luongCoBan,
                LuongTheoGio = luongGio,
                PhuCap = phuCap,
                TrangThai = tt,
                GhiChu = DocGiaTri(e, "GhiChu")
            };
        }

        private static string DocGiaTri(XElement e, string ten)
        {
            XAttribute a = e.Attribute(ten);
            if (a != null && !string.IsNullOrWhiteSpace(a.Value)) return a.Value.Trim();
            XElement c = e.Element(ten);
            return c != null ? (c.Value ?? "").Trim() : "";
        }

        private static decimal ParseSo(string s)
        {
            decimal v;
            return decimal.TryParse(string.IsNullOrWhiteSpace(s) ? "0" : s.Trim(), NumberStyles.Number, Inv, out v) ? v : 0m;
        }

        // ============================== 4.2 & 4.8 LINQ TO XML + LIVE SEARCH ==============================

        /// <summary>Tìm kiếm trực tiếp nhân sự từ SQL Server hoặc kho XML (Live Search - 4.8).</summary>
        public List<DongNhanSuSql> TimKiemNhanSuTrucTiep(string tuKhoa, string maBP = null, TrangThaiNhanVien? trangThai = null, LoaiHinhLamViec? loaiHinh = null, bool tuSqlChiNhanh = false)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.NhanVien);
            return _sql.TruyVanNhanVienSql(tuKhoa, maBP, trangThai, loaiHinh, tuSqlChiNhanh);
        }

        /// <summary>Truy vấn LINQ to XML từ dữ liệu lọc (SQL / XML) và xuất ra file .xml kèm siêu dữ liệu báo cáo (4.2 &amp; 4.8).</summary>
        public string XuatXmlLinqTuDanhSach(string duongDanDich, IList<DongNhanSuSql> danhSach, string dieuKienLoc, string nguonDuLieu)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.CongCuXml);
            if (string.IsNullOrWhiteSpace(duongDanDich))
                throw new BusinessException("Chưa chọn đường dẫn lưu file XML.");

            IList<DongNhanSuSql> ds = danhSach ?? new List<DongNhanSuSql>();
            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("BaoCaoTruyVanLinqXml",
                    new XElement("ThongTinBaoCao",
                        new XElement("NhaHang", "Nhà hàng Sen Vàng"),
                        new XElement("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", Inv)),
                        new XElement("NguonTruyVan", string.IsNullOrWhiteSpace(nguonDuLieu) ? "SQL Server / XML" : nguonDuLieu),
                        new XElement("DieuKienLoc", string.IsNullOrWhiteSpace(dieuKienLoc) ? "Tất cả" : dieuKienLoc),
                        new XElement("SoBanGhi", ds.Count),
                        new XElement("TongQuyLuongCoBan", ds.Sum(x => x.LuongCoBan).ToString("0", Inv)),
                        new XElement("TongPhuCap", ds.Sum(x => x.PhuCap).ToString("0", Inv))),
                    new XElement("KetQua",
                        ds.Select(x => new XElement("NhanVien",
                            new XAttribute("MaNV", x.MaNV ?? ""),
                            new XAttribute("MaBP", x.MaBP ?? ""),
                            new XAttribute("TrangThai", x.TrangThai ?? ""),
                            new XElement("HoTen", x.HoTen ?? ""),
                            new XElement("TenBoPhan", x.TenBoPhan ?? ""),
                            new XElement("ChucVu", x.ChucVu ?? ""),
                            new XElement("LoaiHinh", x.LoaiHinh ?? ""),
                            new XElement("SoDienThoai", x.SoDienThoai ?? ""),
                            new XElement("LuongCoBan", x.LuongCoBan.ToString("0", Inv)),
                            new XElement("LuongTheoGio", x.LuongTheoGio.ToString("0", Inv)),
                            new XElement("PhuCap", x.PhuCap.ToString("0", Inv)),
                            new XElement("NguonDuLieu", x.NguonDuLieu ?? ""))))));

            string dir = Path.GetDirectoryName(Path.GetFullPath(duongDanDich));
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            using (var w = XmlWriter.Create(duongDanDich, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
            {
                doc.Save(w);
            }
            return Path.GetFullPath(duongDanDich);
        }

        /// <summary>Xuất bảng lương (toàn bộ hoặc theo lọc giao diện) sang XML bằng LINQ to XML (4.2 &amp; 4.8).</summary>
        public string XuatXmlBangLuongLinq(string duongDanDich, BangLuong bl, IList<ChiTietLuong> dsDaLoc, string dieuKienLoc)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.Luong);
            if (string.IsNullOrWhiteSpace(duongDanDich))
                throw new BusinessException("Chưa chọn đường dẫn lưu file XML.");

            IList<ChiTietLuong> ds = dsDaLoc ?? (bl != null ? (IList<ChiTietLuong>)bl.ChiTiet : new List<ChiTietLuong>());
            string ky = bl != null ? bl.TenKy : DateTime.Today.ToString("MM/yyyy", Inv);
            string trangThai = bl != null ? bl.TenTrangThai : "Chưa tính";
            string nguoiXuat = PhienDangNhap.DaDangNhap && PhienDangNhap.TaiKhoan != null ? PhienDangNhap.TaiKhoan.TenDangNhap : "HeThong";

            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("BaoCaoBangLuongXml",
                    new XElement("ThongTinBaoCao",
                        new XElement("NhaHang", "Nhà hàng Sen Vàng"),
                        new XElement("KyLuong", ky),
                        new XElement("TrangThai", trangThai),
                        new XElement("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", Inv)),
                        new XElement("NguoiXuat", nguoiXuat),
                        new XElement("DieuKienLoc", string.IsNullOrWhiteSpace(dieuKienLoc) ? "Tất cả bộ phận" : dieuKienLoc.Trim()),
                        new XElement("SoNhanVien", ds.Count),
                        new XElement("TongThuNhap", ds.Sum(x => x.TongThuNhap).ToString("0", Inv)),
                        new XElement("TongKhauTru", ds.Sum(x => x.TongKhauTru).ToString("0", Inv)),
                        new XElement("TongThucLinh", ds.Sum(x => x.ThucLinh).ToString("0", Inv))),
                    new XElement("DanhSachChiTiet",
                        ds.Select(ct => new XElement("ChiTietLuong",
                            new XAttribute("MaNV", ct.MaNV ?? ""),
                            new XAttribute("TenBoPhan", ct.TenBoPhan ?? ""),
                            new XAttribute("LoaiHinh", ct.LoaiHinh.ToString()),
                            new XElement("HoTen", ct.HoTen ?? ""),
                            new XElement("NgayCong", ct.NgayCong.ToString("0.##", Inv)),
                            new XElement("SoGioLam", ct.SoGioLam.ToString("0.##", Inv)),
                            new XElement("SoGioTangCa", ct.SoGioTangCa.ToString("0.##", Inv)),
                            new XElement("LuongNgayCong", ct.LuongNgayCong.ToString("0", Inv)),
                            new XElement("TienTangCa", ct.TienTangCa.ToString("0", Inv)),
                            new XElement("PhuCap", ct.PhuCap.ToString("0", Inv)),
                            new XElement("PhuCapCaDem", ct.PhuCapCaDem.ToString("0", Inv)),
                            new XElement("ThuongChuyenCan", ct.ThuongChuyenCan.ToString("0", Inv)),
                            new XElement("ThuongKhac", ct.ThuongKhac.ToString("0", Inv)),
                            new XElement("PhatDiMuon", ct.PhatDiMuon.ToString("0", Inv)),
                            new XElement("PhatNghiKhongPhep", ct.PhatNghiKhongPhep.ToString("0", Inv)),
                            new XElement("BaoHiem", ct.BaoHiem.ToString("0", Inv)),
                            new XElement("KhauTruKhac", ct.KhauTruKhac.ToString("0", Inv)),
                            new XElement("TongThuNhap", ct.TongThuNhap.ToString("0", Inv)),
                            new XElement("TongKhauTru", ct.TongKhauTru.ToString("0", Inv)),
                            new XElement("ThucLinh", ct.ThucLinh.ToString("0", Inv)),
                            new XElement("GhiChu", ct.GhiChu ?? ""))))));

            string dir = Path.GetDirectoryName(Path.GetFullPath(duongDanDich));
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            using (var w = XmlWriter.Create(duongDanDich, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
            {
                doc.Save(w);
            }
            return Path.GetFullPath(duongDanDich);
        }

        /// <summary>Xuất báo cáo thống kê tổng hợp (Nhân sự + Chấm công + Quỹ lương) sang XML bằng LINQ to XML (4.2).</summary>
        public string XuatXmlThongKeLinq(string duongDanDich, int thang, int nam, ThongKeNhanSu ns, ThongKeChamCong cc, ThongKeLuong l)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.ThongKe);
            if (string.IsNullOrWhiteSpace(duongDanDich))
                throw new BusinessException("Chưa chọn đường dẫn lưu file XML.");

            ns = ns ?? new ThongKeNhanSu();
            cc = cc ?? new ThongKeChamCong { Thang = thang, Nam = nam };
            l = l ?? new ThongKeLuong { Thang = thang, Nam = nam };
            string nguoiXuat = PhienDangNhap.DaDangNhap && PhienDangNhap.TaiKhoan != null ? PhienDangNhap.TaiKhoan.TenDangNhap : "HeThong";

            var doc = new XDocument(
                new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("BaoCaoThongKeTongHopXml",
                    new XElement("ThongTinBaoCao",
                        new XElement("NhaHang", "Nhà hàng Sen Vàng"),
                        new XElement("KyThongKe", thang.ToString("00", Inv) + "/" + nam.ToString("0000", Inv)),
                        new XElement("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", Inv)),
                        new XElement("NguoiXuat", nguoiXuat),
                        new XElement("SoBanGhi", ns.TongSo + cc.SoCaDaCham + l.SoNhanVien)),
                    new XElement("ThongKeNhanSu",
                        new XAttribute("TongSo", ns.TongSo),
                        new XAttribute("DangLam", ns.DangLam),
                        new XAttribute("TamNghi", ns.TamNghi),
                        new XAttribute("DaNghiViec", ns.DaNghiViec),
                        new XAttribute("TuoiTrungBinh", ns.TuoiTrungBinh.ToString("0.0", Inv)),
                        ns.TheoBoPhan.Select(m => new XElement("BoPhan",
                            new XAttribute("MaBP", m.Ma ?? ""),
                            new XAttribute("Ten", m.Nhan ?? ""),
                            new XAttribute("DangLam", m.GiaTri.ToString("0", Inv)),
                            new XAttribute("TongSo", m.GiaTri2.ToString("0", Inv))))),
                    new XElement("ThongKeChamCong",
                        new XAttribute("TongCaPhan", cc.TongCaPhan),
                        new XAttribute("SoCaDaCham", cc.SoCaDaCham),
                        new XAttribute("DungGio", cc.DungGio),
                        new XAttribute("DiMuon", cc.DiMuon),
                        new XAttribute("VeSom", cc.VeSom),
                        new XAttribute("NghiCoPhep", cc.NghiCoPhep),
                        new XAttribute("NghiKhongPhep", cc.NghiKhongPhep),
                        new XAttribute("TongGioLam", cc.TongGioLam.ToString("0.##", Inv)),
                        new XAttribute("TongGioTangCa", cc.TongGioTangCa.ToString("0.##", Inv)),
                        cc.GioLamTheoBoPhan.Select(m => new XElement("GioTheoBoPhan",
                            new XAttribute("BoPhan", m.Nhan ?? ""),
                            new XAttribute("GioLam", m.GiaTri.ToString("0.##", Inv)),
                            new XAttribute("GioTangCa", m.GiaTri2.ToString("0.##", Inv))))),
                    new XElement("ThongKeLuong",
                        new XAttribute("CoDuLieu", l.CoDuLieu),
                        new XAttribute("SoNhanVien", l.SoNhanVien),
                        new XAttribute("TongThuNhap", l.TongThuNhap.ToString("0", Inv)),
                        new XAttribute("TongKhauTru", l.TongKhauTru.ToString("0", Inv)),
                        new XAttribute("TongThucLinh", l.TongThucLinh.ToString("0", Inv)),
                        l.TheoBoPhan.Select(m => new XElement("QuyLuongBoPhan",
                            new XAttribute("BoPhan", m.Nhan ?? ""),
                            new XAttribute("ThucLinh", m.GiaTri.ToString("0", Inv)),
                            new XAttribute("SoNhanVien", m.GiaTri2.ToString("0", Inv)))))));

            string dir = Path.GetDirectoryName(Path.GetFullPath(duongDanDich));
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            using (var w = XmlWriter.Create(duongDanDich, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
            {
                doc.Save(w);
            }
            return Path.GetFullPath(duongDanDich);
        }

        // ============================== 4.3 THAO TÁC TRỰC TIẾP TRÊN XML (DOM / LINQ TO XML) ==============================

        /// <summary>Đọc danh sách phần tử từ tệp BoPhan.xml hoặc CaLam.xml trực tiếp trên đĩa.</summary>
        public List<PhanTuXmlItem> DocDanhSachTrucTiep(string tenFileXml, string tuKhoa = null)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.CongCuXml);
            XmlDataContext ctx = XmlDataContext.Current;
            string duongDan = ctx.DuongDan(tenFileXml);
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            XDocument doc;
            using (var r = XmlReader.Create(duongDan, settings)) doc = XDocument.Load(r);

            var ds = new List<PhanTuXmlItem>();
            if (tenFileXml == TepXml.CaLam)
            {
                foreach (XElement e in doc.Root.Elements("CaLam"))
                {
                    ds.Add(new PhanTuXmlItem
                    {
                        LoaiBanGhi = "CaLam",
                        Ma = (string)e.Attribute("MaCa") ?? "",
                        Ten = (string)e.Element("TenCa") ?? "",
                        ThuocTinhPhu = ((string)e.Element("GioBatDau") ?? "") + " - " + ((string)e.Element("GioKetThuc") ?? ""),
                        ChiTiet = "Hệ số " + ((string)e.Element("HeSoLuong") ?? "1") + " · Tối đa " + ((string)e.Element("SoNguoiToiDa") ?? "10"),
                        TrangThai = (string)e.Element("MauHienThi") ?? ""
                    });
                }
            }
            else
            {
                foreach (XElement e in doc.Root.Elements("BoPhan"))
                {
                    ds.Add(new PhanTuXmlItem
                    {
                        LoaiBanGhi = "BoPhan",
                        Ma = (string)e.Attribute("MaBP") ?? "",
                        Ten = (string)e.Element("TenBoPhan") ?? "",
                        ThuocTinhPhu = (string)e.Element("TruongBoPhan") ?? "(Chưa gán)",
                        ChiTiet = (string)e.Element("MoTa") ?? "",
                        TrangThai = "XML Node"
                    });
                }
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                string kw = tuKhoa.Trim().ToLowerInvariant();
                ds = ds.Where(x => (x.Ma ?? "").ToLowerInvariant().Contains(kw)
                    || (x.Ten ?? "").ToLowerInvariant().Contains(kw)
                    || (x.ChiTiet ?? "").ToLowerInvariant().Contains(kw)).ToList();
            }
            return ds;
        }

        /// <summary>Thêm trực tiếp phần tử &lt;BoPhan&gt; hoặc &lt;CaLam&gt; vào XML (bằng XmlDocument DOM hoặc LINQ XDocument) kèm kiểm tra XSD và hash SHA-256.</summary>
        public KetQuaThaoTacXml ThemPhanTuTrucTiep(string tenFileXml, bool dungDomXmlDocument, string ma, string ten, string moTaHoacKhungGio, string truongHoacHeSo)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CongCuXml);
            if (string.IsNullOrWhiteSpace(ma)) throw new BusinessException("Mã phần tử XML không được để trống.");
            if (string.IsNullOrWhiteSpace(ten)) throw new BusinessException("Tên phần tử XML không được để trống.");

            XmlDataContext ctx = XmlDataContext.Current;
            string duongDan = ctx.DuongDan(tenFileXml);
            string hashTruoc = TinhSha256(duongDan);
            string truongChuan = ChuanHoaTruongBoPhan(truongHoacHeSo);

            lock (ctx.KhoaDongBo)
            {
                if (dungDomXmlDocument)
                {
                    XmlDocument doc = ctx.TaiTaiLieu(tenFileXml);
                    if (tenFileXml == TepXml.BoPhan)
                    {
                        if (doc.DocumentElement.SelectSingleNode("BoPhan[@MaBP=" + XmlHelper.XPathLiteral(ma.Trim()) + "]") != null)
                            throw new BusinessException("Mã bộ phận '" + ma + "' đã tồn tại trong XML.");
                        XmlElement el = doc.CreateElement("BoPhan");
                        el.SetAttribute("MaBP", ma.Trim());
                        XmlHelper.ThemCon(el, "TenBoPhan", ten.Trim());
                        XmlHelper.ThemConNeuCo(el, "MoTa", moTaHoacKhungGio);
                        XmlHelper.ThemConNeuCo(el, "TruongBoPhan", truongChuan);
                        doc.DocumentElement.AppendChild(el);
                    }
                    else
                    {
                        if (doc.DocumentElement.SelectSingleNode("CaLam[@MaCa=" + XmlHelper.XPathLiteral(ma.Trim()) + "]") != null)
                            throw new BusinessException("Mã ca '" + ma + "' đã tồn tại trong XML.");
                        string gioBd, gioKt;
                        TachKhungGio(moTaHoacKhungGio, out gioBd, out gioKt);
                        decimal heSo = ParseSo(truongHoacHeSo);
                        if (heSo <= 0m) heSo = 1m;
                        XmlElement el = doc.CreateElement("CaLam");
                        el.SetAttribute("MaCa", ma.Trim());
                        XmlHelper.ThemCon(el, "TenCa", ten.Trim());
                        XmlHelper.ThemCon(el, "GioBatDau", gioBd);
                        XmlHelper.ThemCon(el, "GioKetThuc", gioKt);
                        XmlHelper.ThemCon(el, "HeSoLuong", heSo.ToString(Inv));
                        XmlHelper.ThemCon(el, "SoNguoiToiDa", "8");
                        XmlHelper.ThemCon(el, "MauHienThi", "#0EA5E9");
                        doc.DocumentElement.AppendChild(el);
                    }
                    ctx.Luu(tenFileXml, doc);
                }
                else
                {
                    XDocument xdoc;
                    using (var r = XmlReader.Create(duongDan, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                        xdoc = XDocument.Load(r);

                    if (tenFileXml == TepXml.BoPhan)
                    {
                        if (xdoc.Root.Elements("BoPhan").Any(x => string.Equals((string)x.Attribute("MaBP"), ma.Trim(), StringComparison.OrdinalIgnoreCase)))
                            throw new BusinessException("Mã bộ phận '" + ma + "' đã tồn tại trong XML.");
                        var node = new XElement("BoPhan",
                            new XAttribute("MaBP", ma.Trim()),
                            new XElement("TenBoPhan", ten.Trim()));
                        if (!string.IsNullOrWhiteSpace(moTaHoacKhungGio)) node.Add(new XElement("MoTa", moTaHoacKhungGio.Trim()));
                        if (!string.IsNullOrWhiteSpace(truongChuan)) node.Add(new XElement("TruongBoPhan", truongChuan));
                        xdoc.Root.Add(node);
                    }
                    else
                    {
                        if (xdoc.Root.Elements("CaLam").Any(x => string.Equals((string)x.Attribute("MaCa"), ma.Trim(), StringComparison.OrdinalIgnoreCase)))
                            throw new BusinessException("Mã ca '" + ma + "' đã tồn tại trong XML.");
                        string gioBd, gioKt;
                        TachKhungGio(moTaHoacKhungGio, out gioBd, out gioKt);
                        decimal heSo = ParseSo(truongHoacHeSo);
                        if (heSo <= 0m) heSo = 1m;
                        xdoc.Root.Add(new XElement("CaLam",
                            new XAttribute("MaCa", ma.Trim()),
                            new XElement("TenCa", ten.Trim()),
                            new XElement("GioBatDau", gioBd),
                            new XElement("GioKetThuc", gioKt),
                            new XElement("HeSoLuong", heSo.ToString(Inv)),
                            new XElement("SoNguoiToiDa", 8),
                            new XElement("MauHienThi", "#0EA5E9")));
                    }
                    LuuXDocumentQuaContext(ctx, tenFileXml, xdoc);
                }
            }

            return TaoKetQuaThaoTac(dungDomXmlDocument, tenFileXml, duongDan, ma.Trim(), hashTruoc, "Đã thêm phần tử <" + ma.Trim() + "> trực tiếp vào file XML.");
        }

        /// <summary>Sửa trực tiếp nội dung phần tử XML (DOM hoặc LINQ XDocument) và ghi xuống đĩa.</summary>
        public KetQuaThaoTacXml SuaPhanTuTrucTiep(string tenFileXml, bool dungDomXmlDocument, string ma, string tenMoi, string moTaHoacKhungGio, string truongHoacHeSo)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CongCuXml);
            if (string.IsNullOrWhiteSpace(ma)) throw new BusinessException("Vui lòng chọn mã phần tử XML cần sửa.");
            if (string.IsNullOrWhiteSpace(tenMoi)) throw new BusinessException("Tên mới không được để trống.");

            XmlDataContext ctx = XmlDataContext.Current;
            string duongDan = ctx.DuongDan(tenFileXml);
            string hashTruoc = TinhSha256(duongDan);
            string truongChuan = ChuanHoaTruongBoPhan(truongHoacHeSo);

            lock (ctx.KhoaDongBo)
            {
                if (dungDomXmlDocument)
                {
                    XmlDocument doc = ctx.TaiTaiLieu(tenFileXml);
                    string tenThe = tenFileXml == TepXml.BoPhan ? "BoPhan" : "CaLam";
                    string khoa = tenFileXml == TepXml.BoPhan ? "MaBP" : "MaCa";
                    var el = doc.DocumentElement.SelectSingleNode(tenThe + "[@" + khoa + "=" + XmlHelper.XPathLiteral(ma.Trim()) + "]") as XmlElement;
                    if (el == null) throw new BusinessException("Không tìm thấy phần tử @" + khoa + "='" + ma + "' trong XML.");

                    if (tenFileXml == TepXml.BoPhan)
                    {
                        el.RemoveAll();
                        el.SetAttribute(khoa, ma.Trim());
                        XmlHelper.ThemCon(el, "TenBoPhan", tenMoi.Trim());
                        XmlHelper.ThemConNeuCo(el, "MoTa", moTaHoacKhungGio);
                        XmlHelper.ThemConNeuCo(el, "TruongBoPhan", truongChuan);
                    }
                    else
                    {
                        string gioBd, gioKt;
                        TachKhungGio(moTaHoacKhungGio, out gioBd, out gioKt);
                        decimal heSo = ParseSo(truongHoacHeSo);
                        if (heSo <= 0m) heSo = 1m;
                        int soMax = XmlHelper.SoNguyen(el, "SoNguoiToiDa", 10);
                        string mau = XmlHelper.Chuoi(el, "MauHienThi") ?? "#F59E0B";
                        string moTaCu = XmlHelper.Chuoi(el, "MoTa");

                        el.RemoveAll();
                        el.SetAttribute(khoa, ma.Trim());
                        XmlHelper.ThemCon(el, "TenCa", tenMoi.Trim());
                        XmlHelper.ThemCon(el, "GioBatDau", gioBd);
                        XmlHelper.ThemCon(el, "GioKetThuc", gioKt);
                        XmlHelper.ThemCon(el, "HeSoLuong", heSo.ToString(Inv));
                        XmlHelper.ThemCon(el, "SoNguoiToiDa", soMax.ToString(Inv));
                        XmlHelper.ThemCon(el, "MauHienThi", mau);
                        XmlHelper.ThemConNeuCo(el, "MoTa", moTaCu);
                    }
                    ctx.Luu(tenFileXml, doc);
                }
                else
                {
                    XDocument xdoc;
                    using (var r = XmlReader.Create(duongDan, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                        xdoc = XDocument.Load(r);

                    if (tenFileXml == TepXml.BoPhan)
                    {
                        XElement el = xdoc.Root.Elements("BoPhan").FirstOrDefault(x => string.Equals((string)x.Attribute("MaBP"), ma.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (el == null) throw new BusinessException("Không tìm thấy bộ phận '" + ma + "'.");
                        el.RemoveNodes();
                        el.Add(new XElement("TenBoPhan", tenMoi.Trim()));
                        if (!string.IsNullOrWhiteSpace(moTaHoacKhungGio)) el.Add(new XElement("MoTa", moTaHoacKhungGio.Trim()));
                        if (!string.IsNullOrWhiteSpace(truongChuan)) el.Add(new XElement("TruongBoPhan", truongChuan));
                    }
                    else
                    {
                        XElement el = xdoc.Root.Elements("CaLam").FirstOrDefault(x => string.Equals((string)x.Attribute("MaCa"), ma.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (el == null) throw new BusinessException("Không tìm thấy ca làm '" + ma + "'.");
                        string gioBd, gioKt;
                        TachKhungGio(moTaHoacKhungGio, out gioBd, out gioKt);
                        decimal heSo = ParseSo(truongHoacHeSo);
                        if (heSo <= 0m) heSo = 1m;
                        int soMax = (int?)el.Element("SoNguoiToiDa") ?? 10;
                        string mau = (string)el.Element("MauHienThi") ?? "#F59E0B";
                        string moTaCu = (string)el.Element("MoTa");

                        el.RemoveNodes();
                        el.Add(
                            new XElement("TenCa", tenMoi.Trim()),
                            new XElement("GioBatDau", gioBd),
                            new XElement("GioKetThuc", gioKt),
                            new XElement("HeSoLuong", heSo.ToString(Inv)),
                            new XElement("SoNguoiToiDa", soMax),
                            new XElement("MauHienThi", string.IsNullOrWhiteSpace(mau) ? "#F59E0B" : mau));
                        if (!string.IsNullOrWhiteSpace(moTaCu)) el.Add(new XElement("MoTa", moTaCu));
                    }
                    LuuXDocumentQuaContext(ctx, tenFileXml, xdoc);
                }
            }

            return TaoKetQuaThaoTac(dungDomXmlDocument, tenFileXml, duongDan, ma.Trim(), hashTruoc, "Đã sửa phần tử <" + ma.Trim() + "> trực tiếp trên đĩa.");
        }

        private static string ChuanHoaTruongBoPhan(string val)
        {
            if (string.IsNullOrWhiteSpace(val)) return null;
            string t = val.Trim();
            if (string.Equals(t, "(Chưa gán)", StringComparison.OrdinalIgnoreCase)) return null;
            return t;
        }

        /// <summary>Xóa phần tử XML trực tiếp (kiểm tra khóa ngoại an toàn trước khi xóa).</summary>
        public KetQuaThaoTacXml XoaPhanTuTrucTiep(string tenFileXml, bool dungDomXmlDocument, string ma)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CongCuXml);
            if (string.IsNullOrWhiteSpace(ma)) throw new BusinessException("Chưa chọn mã cần xóa.");

            if (tenFileXml == TepXml.BoPhan && new NhanVienDAL().Dem("[@MaBP=" + XmlHelper.XPathLiteral(ma.Trim()) + "]") > 0)
                throw new BusinessException("Không thể xóa bộ phận '" + ma + "' vì đang có nhân viên thuộc bộ phận này.");
            if (tenFileXml == TepXml.CaLam && new PhanCaDAL().CoPhanCaCuaCa(ma.Trim()))
                throw new BusinessException("Không thể xóa ca '" + ma + "' vì đang có lịch phân ca sử dụng ca này.");

            XmlDataContext ctx = XmlDataContext.Current;
            string duongDan = ctx.DuongDan(tenFileXml);
            string hashTruoc = TinhSha256(duongDan);

            lock (ctx.KhoaDongBo)
            {
                if (dungDomXmlDocument)
                {
                    XmlDocument doc = ctx.TaiTaiLieu(tenFileXml);
                    string tenThe = tenFileXml == TepXml.BoPhan ? "BoPhan" : "CaLam";
                    string khoa = tenFileXml == TepXml.BoPhan ? "MaBP" : "MaCa";
                    XmlNode node = doc.DocumentElement.SelectSingleNode(tenThe + "[@" + khoa + "=" + XmlHelper.XPathLiteral(ma.Trim()) + "]");
                    if (node == null) throw new BusinessException("Không tìm thấy phần tử '" + ma + "' để xóa.");
                    doc.DocumentElement.RemoveChild(node);
                    ctx.Luu(tenFileXml, doc);
                }
                else
                {
                    XDocument xdoc;
                    using (var r = XmlReader.Create(duongDan, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                        xdoc = XDocument.Load(r);
                    string tenThe = tenFileXml == TepXml.BoPhan ? "BoPhan" : "CaLam";
                    string khoa = tenFileXml == TepXml.BoPhan ? "MaBP" : "MaCa";
                    XElement el = xdoc.Root.Elements(tenThe).FirstOrDefault(x => string.Equals((string)x.Attribute(khoa), ma.Trim(), StringComparison.OrdinalIgnoreCase));
                    if (el == null) throw new BusinessException("Không tìm thấy phần tử '" + ma + "' để xóa.");
                    el.Remove();
                    LuuXDocumentQuaContext(ctx, tenFileXml, xdoc);
                }
            }

            return TaoKetQuaThaoTac(dungDomXmlDocument, tenFileXml, duongDan, ma.Trim(), hashTruoc, "Đã xóa phần tử <" + ma.Trim() + "> khỏi file XML trên đĩa.");
        }

        private static void LuuXDocumentQuaContext(XmlDataContext ctx, string tenFileXml, XDocument xdoc)
        {
            var xmlDoc = new XmlDocument();
            using (XmlReader xr = xdoc.CreateReader())
            {
                xmlDoc.Load(xr);
            }
            ctx.Luu(tenFileXml, xmlDoc);
        }

        private static KetQuaThaoTacXml TaoKetQuaThaoTac(bool dungDom, string tenFile, string duongDan, string ma, string hashTruoc, string thongDiep)
        {
            string hashSau = TinhSha256(duongDan);
            var fi = new FileInfo(duongDan);
            return new KetQuaThaoTacXml
            {
                PhuongThuc = dungDom ? "XmlDocument (DOM API)" : "XDocument (LINQ to XML)",
                TenFile = tenFile,
                DuongDanFile = duongDan,
                MaBanGhi = ma,
                HashTruoc = hashTruoc,
                HashSau = hashSau,
                KichThuocBytes = fi.Exists ? fi.Length : 0L,
                ThoiGianSuaFile = fi.Exists ? fi.LastWriteTime : DateTime.Now,
                DaThayDoiTrenDia = !string.Equals(hashTruoc, hashSau, StringComparison.Ordinal),
                ThongDiep = thongDiep,
                NoiDungXml = File.Exists(duongDan) ? File.ReadAllText(duongDan, Encoding.UTF8) : ""
            };
        }

        private static void TachKhungGio(string khungGio, out string gioBd, out string gioKt)
        {
            gioBd = "08:00";
            gioKt = "12:00";
            if (string.IsNullOrWhiteSpace(khungGio)) return;
            string[] parts = khungGio.Split('-', '–');
            if (parts.Length >= 2)
            {
                TimeSpan t1, t2;
                if (TimeSpan.TryParseExact(parts[0].Trim(), @"hh\:mm", Inv, out t1)) gioBd = parts[0].Trim();
                if (TimeSpan.TryParseExact(parts[1].Trim(), @"hh\:mm", Inv, out t2)) gioKt = parts[1].Trim();
            }
        }

        private static string TinhSha256(string path)
        {
            if (!File.Exists(path)) return "";
            using (var sha = SHA256.Create())
            using (var fs = File.OpenRead(path))
            {
                byte[] b = sha.ComputeHash(fs);
                return BitConverter.ToString(b).Replace("-", "");
            }
        }

        // ============================== 4.5 & 4.6 QUAN HỆ SQL <-> XML PHÂN CẤP & XSLT ==============================

        /// <summary>Chuyển dữ liệu quan hệ SQL Server (BoPhan + NhanVien + CaLam + PhanCa) thành XML phân cấp (4.6).</summary>
        public string TaoXmlPhanCapTuSqlVaXml(bool tuSqlChiNhanh, string duongDanLuu = null)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.CongCuXml);
            List<BoPhan> dsBP = _sql.DocBoPhan(tuSqlChiNhanh);
            List<DongNhanSuSql> dsNV = _sql.TruyVanNhanVienSql(null, null, null, null, tuSqlChiNhanh);
            List<CaLam> dsCa = _sql.DocCaLam(tuSqlChiNhanh);
            var lich7Ngay = !tuSqlChiNhanh && XmlDataContext.DaKhoiTao
                ? new PhanCaDAL().LayTheoKhoang(DateTime.Today, DateTime.Today.AddDays(6))
                : new List<PhanCa>();
            var mapCa = dsCa.ToDictionary(c => c.MaCa, c => c.TenCa + " (" + c.KhungGio + ")", StringComparer.OrdinalIgnoreCase);

            var goc = new XElement("NhaHangSenVang",
                new XAttribute("Nguon", tuSqlChiNhanh ? "SQL BranchSync (.mdf)" : "SQL Primary (.mdf)"),
                new XAttribute("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", Inv)),
                new XAttribute("TongBoPhan", dsBP.Count),
                new XAttribute("TongNhanVien", dsNV.Count),
                dsBP.Select(bp =>
                {
                    List<DongNhanSuSql> nvThuocBp = dsNV.Where(n => string.Equals(n.MaBP, bp.MaBP, StringComparison.OrdinalIgnoreCase)).ToList();
                    return new XElement("BoPhan",
                        new XAttribute("MaBP", bp.MaBP),
                        new XAttribute("TenBoPhan", bp.TenBoPhan ?? ""),
                        new XAttribute("SoNhanVien", nvThuocBp.Count),
                        new XAttribute("MaTruongBoPhan", bp.MaTruongBoPhan ?? ""),
                        new XElement("MoTa", bp.MoTa ?? ""),
                        new XElement("DanhSachNhanVien",
                            nvThuocBp.Select(nv =>
                            {
                                List<PhanCa> caGanDay = lich7Ngay.Where(p => string.Equals(p.MaNV, nv.MaNV, StringComparison.OrdinalIgnoreCase)).Take(4).ToList();
                                return new XElement("NhanVien",
                                    new XAttribute("MaNV", nv.MaNV),
                                    new XAttribute("TrangThai", nv.TrangThai ?? "DangLam"),
                                    new XElement("HoTen", nv.HoTen ?? ""),
                                    new XElement("ChucVu", nv.ChucVu ?? ""),
                                    new XElement("LoaiHinh", nv.LoaiHinh ?? ""),
                                    new XElement("LuongCoBan", nv.LuongCoBan.ToString("0", Inv)),
                                    new XElement("LuongTheoGio", nv.LuongTheoGio.ToString("0", Inv)),
                                    new XElement("PhuCap", nv.PhuCap.ToString("0", Inv)),
                                    new XElement("LichCaGanDay",
                                        caGanDay.Select(pc => new XElement("Ca",
                                            new XAttribute("Ngay", pc.Ngay.ToString("yyyy-MM-dd", Inv)),
                                            new XAttribute("MaCa", pc.MaCa),
                                            mapCa.ContainsKey(pc.MaCa) ? mapCa[pc.MaCa] : pc.MaCa))));
                            })));
                }));

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), goc);
            if (!string.IsNullOrWhiteSpace(duongDanLuu))
            {
                string dir = Path.GetDirectoryName(Path.GetFullPath(duongDanLuu));
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
                using (var w = XmlWriter.Create(duongDanLuu, new XmlWriterSettings { Encoding = new UTF8Encoding(false), Indent = true }))
                    doc.Save(w);
            }
            return doc.Declaration + Environment.NewLine + doc.ToString();
        }

        /// <summary>Sinh báo cáo HTML từ XML phân cấp &lt;NhaHangSenVang&gt; bằng BaoCaoNhanSuPhanCap.xslt (4.5 &amp; 4.6).</summary>
        public string BienDoiXmlPhanCapSangHtml(bool tuSqlChiNhanh, string duongDanHtmlDich = null)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.CongCuXml);
            string xmlNoiDung = TaoXmlPhanCapTuSqlVaXml(tuSqlChiNhanh);
            XmlDataContext ctx = XmlDataContext.Current;
            string duongDanXslt = Path.Combine(ctx.ThuMucBaoCao, "BaoCaoNhanSuPhanCap.xslt");
            if (!File.Exists(duongDanXslt))
                throw new BusinessException("Không tìm thấy mẫu XSLT: " + duongDanXslt);

            if (string.IsNullOrWhiteSpace(duongDanHtmlDich))
            {
                string dirOut = Path.Combine(ctx.ThuMucDuLieu, "..", "Reports_Output");
                duongDanHtmlDich = Path.GetFullPath(Path.Combine(dirOut, "BaoCaoNhanSuPhanCap.html"));
            }
            string dirDich = Path.GetDirectoryName(Path.GetFullPath(duongDanHtmlDich));
            if (!string.IsNullOrEmpty(dirDich) && !Directory.Exists(dirDich)) Directory.CreateDirectory(dirDich);

            var xslt = new XslCompiledTransform();
            var resolver = new XmlSafeResolver();
            var xsltSettings = new XsltSettings(true, false);
            var readerSettings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };

            using (XmlReader xr = XmlReader.Create(duongDanXslt, readerSettings))
                xslt.Load(xr, xsltSettings, resolver);

            var sb = new StringBuilder();
            using (var sr = new StringReader(xmlNoiDung))
            using (XmlReader xmlReader = XmlReader.Create(sr, readerSettings))
            using (XmlWriter xw = XmlWriter.Create(sb, xslt.OutputSettings))
            {
                xslt.Transform(xmlReader, null, xw);
            }
            File.WriteAllText(duongDanHtmlDich, sb.ToString(), new UTF8Encoding(false));
            return Path.GetFullPath(duongDanHtmlDich);
        }

        /// <summary>Xuất FOR XML trực tiếp từ SQL Server (4.6).</summary>
        public string XuatForXmlTuSqlServer(string tenBang, bool tuSqlChiNhanh = false)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.CongCuXml);
            return _sql.XuatForXmlSqlServer(tenBang, tuSqlChiNhanh);
        }

        /// <summary>Đọc file XML bất kỳ bằng ADO.NET DataSet.ReadXml (mô hình bảng quan hệ - 4.6).</summary>
        public KetQuaDataSetXml DocQuaDataSetReadXml(string duongDanXml)
        {
            PhienDangNhap.DamBaoQuyenXem(ChucNang.CongCuXml);
            if (string.IsNullOrWhiteSpace(duongDanXml) || !File.Exists(duongDanXml))
                throw new BusinessException("Không tìm thấy file XML: " + duongDanXml);

            var ds = new DataSet("NhaHangSenVang");
            var readerSettings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
            using (XmlReader xr = XmlReader.Create(duongDanXml, readerSettings))
            {
                ds.ReadXml(xr, XmlReadMode.Auto);
            }

            var tenBang = new List<string>();
            foreach (DataTable t in ds.Tables)
                tenBang.Add(t.TableName + " (" + t.Rows.Count + " dòng, " + t.Columns.Count + " cột)");

            return new KetQuaDataSetXml
            {
                DuLieuSet = ds,
                DanhSachBang = tenBang,
                TomTat = string.Format(Inv, "DataSet.ReadXml đọc thành công {0} bảng: {1}.",
                    ds.Tables.Count, string.Join(", ", tenBang))
            };
        }

        // ============================== 4.7 ĐỒNG BỘ 2 CSDL QUA XML TRUNG GIAN ==============================

        public ThongTinKetNoiSql LayThongTinKetNoiSql()
        {
            return _sql.LayThongTinKetNoi();
        }

        public List<DongLichSuDongBo> LayLichSuDongBoSql()
        {
            return _sql.LayLichSuDongBo();
        }

        public KetQuaDongBoCsdl DongBoHaiCsdl(bool tuChinhSangChiNhanh, string duongDanXmlTrungGian = null)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CongCuXml);
            string xmlPath = duongDanXmlTrungGian;
            if (string.IsNullOrWhiteSpace(xmlPath))
            {
                xmlPath = Path.Combine(_sql.ThuMucDatabase,
                    "Sync_" + (tuChinhSangChiNhanh ? "PrimaryToBranch" : "BranchToPrimary") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", Inv) + ".xml");
            }
            return _sql.DongBoHaiCsdlQuaXml(tuChinhSangChiNhanh, xmlPath);
        }

        public void KhoiTaoDongBoSqlBanDau(bool epNapTuXmlChinh = false)
        {
            _sql.DamBaoKhoiTao(epNapTuXmlChinh);
        }
    }
}
