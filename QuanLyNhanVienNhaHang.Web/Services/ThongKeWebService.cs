using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Data;

namespace QuanLyNhanVienNhaHang.Web.Services
{
    public class ThongKeWebService
    {
        private readonly WebStoragePaths _paths;
        private readonly CaLamWebService _caSvc;
        private readonly ChamCongWebService _ccSvc;
        private readonly LuongWebService _luongSvc;

        public ThongKeWebService(WebStoragePaths paths, CaLamWebService caSvc, ChamCongWebService ccSvc, LuongWebService luongSvc)
        {
            _paths = paths;
            _caSvc = caSvc;
            _ccSvc = ccSvc;
            _luongSvc = luongSvc;
        }

        public ThongKeNhanSu LayThongKeNhanSu()
        {
            XDocument nvDoc = Nap(TepXml.NhanVien);
            XDocument bpDoc = Nap(TepXml.BoPhan);
            DateTime homNay = DateTime.Today;

            var nhanVien = (from e in nvDoc.Root.Elements("NhanVien")
                            select new
                            {
                                Ma = (string)e.Attribute("MaNV"),
                                MaBP = (string)e.Attribute("MaBP"),
                                GioiTinh = (string)e.Element("GioiTinh"),
                                NgaySinh = (DateTime)e.Element("NgaySinh"),
                                LoaiHinh = (string)e.Element("LoaiHinh"),
                                NgayVaoLam = (DateTime)e.Element("NgayVaoLam"),
                                TrangThai = (string)e.Element("TrangThai")
                            }).ToList();
            var conLamViec = nhanVien.Where(n => n.TrangThai != "DaNghiViec").ToList();

            var tk = new ThongKeNhanSu
            {
                TongSo = nhanVien.Count,
                DangLam = nhanVien.Count(n => n.TrangThai == "DangLam"),
                TamNghi = nhanVien.Count(n => n.TrangThai == "TamNghi"),
                DaNghiViec = nhanVien.Count(n => n.TrangThai == "DaNghiViec"),
                ToanThoiGian = conLamViec.Count(n => n.LoaiHinh == "ToanThoiGian"),
                BanThoiGian = conLamViec.Count(n => n.LoaiHinh == "BanThoiGian"),
                Nam = conLamViec.Count(n => n.GioiTinh == "Nam"),
                Nu = conLamViec.Count(n => n.GioiTinh == "Nu"),
                TuoiTrungBinh = conLamViec.Count > 0
                    ? Math.Round((decimal)conLamViec.Average(n => Tuoi(n.NgaySinh, homNay)), 1)
                    : 0
            };

            tk.TheoBoPhan = (from bp in bpDoc.Root.Elements("BoPhan")
                             let ma = (string)bp.Attribute("MaBP")
                             join nv in nhanVien on ma equals nv.MaBP into nhom
                             orderby ma
                             select new MucThongKe(ma, (string)bp.Element("TenBoPhan"),
                                                   nhom.Count(x => x.TrangThai == "DangLam"), nhom.Count())).ToList();

            tk.TheoTrangThai = new List<MucThongKe>
            {
                new MucThongKe(TrangThaiNhanVien.DangLam.Ten(), tk.DangLam),
                new MucThongKe(TrangThaiNhanVien.TamNghi.Ten(), tk.TamNghi),
                new MucThongKe(TrangThaiNhanVien.DaNghiViec.Ten(), tk.DaNghiViec)
            };
            tk.TheoGioiTinh = new List<MucThongKe> { new MucThongKe("Nam", tk.Nam), new MucThongKe("Nữ", tk.Nu) };
            tk.TheoLoaiHinh = new List<MucThongKe>
            {
                new MucThongKe(LoaiHinhLamViec.ToanThoiGian.Ten(), tk.ToanThoiGian),
                new MucThongKe(LoaiHinhLamViec.BanThoiGian.Ten(), tk.BanThoiGian)
            };

            string[] nhomTuoi = { "Dưới 25", "25–34", "35–44", "Từ 45" };
            tk.TheoDoTuoi = nhomTuoi.Select(nhom => new MucThongKe(nhom, conLamViec.Count(n => NhomTuoi(Tuoi(n.NgaySinh, homNay)) == nhom))).ToList();

            string[] nhomThamNien = { "Dưới 1 năm", "1–3 năm", "3–5 năm", "Trên 5 năm" };
            tk.TheoThamNien = nhomThamNien.Select(nhom => new MucThongKe(nhom,
                conLamViec.Count(n => NhomThamNien((homNay - n.NgayVaoLam).TotalDays / 365.25) == nhom))).ToList();
            return tk;
        }

        public ThongKeChamCong LayThongKeChamCong(int thang, int nam)
        {
            string tienTo = $"{nam:0000}-{thang:00}";
            int soNgay = DateTime.DaysInMonth(nam, thang);
            DateTime bayGio = DateTime.Now;

            var caLam = _caSvc.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
            var nhanVien = Nap(TepXml.NhanVien).Root.Elements("NhanVien")
                .ToDictionary(e => (string)e.Attribute("MaNV"), e => new { MaBP = (string)e.Attribute("MaBP"), HoTen = (string)e.Element("HoTen") });

            var phanCa = (from e in Nap(TepXml.PhanCa).Root.Elements("PhanCa")
                          where ((string)e.Attribute("Ngay")).StartsWith(tienTo, StringComparison.Ordinal)
                          select new { MaPC = (string)e.Attribute("MaPC"), MaCa = (string)e.Attribute("MaCa"), Ngay = (DateTime)e.Attribute("Ngay") }).ToList();

            var chamCong = (from e in Nap(TepXml.ChamCong).Root.Elements("ChamCong")
                            where ((string)e.Attribute("Ngay")).StartsWith(tienTo, StringComparison.Ordinal)
                            select new
                            {
                                MaPC = (string)e.Attribute("MaPC"),
                                MaNV = (string)e.Attribute("MaNV"),
                                Ngay = (DateTime)e.Attribute("Ngay"),
                                TrangThai = XmlHelper.Enum<TrangThaiChamCong>((string)e.Element("TrangThai")),
                                SoPhutMuon = (int)e.Element("SoPhutMuon"),
                                SoGioLam = (decimal)e.Element("SoGioLam"),
                                SoGioTangCa = (decimal)e.Element("SoGioTangCa")
                            }).ToList();

            var daCham = new HashSet<string>(chamCong.Select(c => c.MaPC));
            var tk = new ThongKeChamCong
            {
                Thang = thang,
                Nam = nam,
                TongCaPhan = phanCa.Count,
                SoCaDaCham = chamCong.Count,
                SoCaChuaCham = phanCa.Count(p => !daCham.Contains(p.MaPC) && DaKetThuc(caLam, p.MaCa, p.Ngay, bayGio)),
                DungGio = chamCong.Count(c => c.TrangThai == TrangThaiChamCong.DungGio),
                DiMuon = chamCong.Count(c => c.TrangThai.LaDiMuon()),
                VeSom = chamCong.Count(c => c.TrangThai.LaVeSom()),
                NghiCoPhep = chamCong.Count(c => c.TrangThai == TrangThaiChamCong.NghiCoPhep),
                NghiKhongPhep = chamCong.Count(c => c.TrangThai == TrangThaiChamCong.NghiKhongPhep),
                TongGioLam = chamCong.Sum(c => c.SoGioLam),
                TongGioTangCa = chamCong.Sum(c => c.SoGioTangCa)
            };

            int coMat = chamCong.Count(c => c.TrangThai.LaCoMat());
            tk.TyLeDungGio = coMat > 0 ? Math.Round(tk.DungGio * 100m / coMat, 1) : 0;
            tk.TyLeChuyenCan = tk.SoCaDaCham > 0 ? Math.Round(coMat * 100m / tk.SoCaDaCham, 1) : 0;

            tk.TheoTrangThai = Enum.GetValues(typeof(TrangThaiChamCong)).Cast<TrangThaiChamCong>()
                .Select(t => new MucThongKe(t.ToString(), t.Ten(), chamCong.Count(c => c.TrangThai == t), 0)).ToList();

            var gioTheoBoPhan = (from c in chamCong
                                 let maBP = nhanVien.ContainsKey(c.MaNV) ? nhanVien[c.MaNV].MaBP : null
                                 group c by maBP into g
                                 select new { MaBP = g.Key, Gio = g.Sum(x => x.SoGioLam), TangCa = g.Sum(x => x.SoGioTangCa) })
                                .Where(x => x.MaBP != null).ToDictionary(x => x.MaBP);
            tk.GioLamTheoBoPhan = (from bp in Nap(TepXml.BoPhan).Root.Elements("BoPhan")
                                   let ma = (string)bp.Attribute("MaBP")
                                   orderby ma
                                   select new MucThongKe(ma, (string)bp.Element("TenBoPhan"),
                                                         gioTheoBoPhan.ContainsKey(ma) ? gioTheoBoPhan[ma].Gio : 0,
                                                         gioTheoBoPhan.ContainsKey(ma) ? gioTheoBoPhan[ma].TangCa : 0)).ToList();

            tk.TopDiMuon = (from c in chamCong
                            where c.TrangThai.LaDiMuon()
                            group c by c.MaNV into g
                            orderby g.Count() descending, g.Sum(x => x.SoPhutMuon) descending
                            select new MucThongKe(g.Key, nhanVien.ContainsKey(g.Key) ? nhanVien[g.Key].HoTen : g.Key,
                                                  g.Count(), g.Sum(x => x.SoPhutMuon))).Take(10).ToList();

            tk.GioLamTheoNgay = Enumerable.Range(1, soNgay).Select(ngay =>
            {
                var trongNgay = chamCong.Where(c => c.Ngay.Day == ngay).ToList();
                return new MucThongKe(null, $"{ngay:00}/{thang:00}",
                                      trongNgay.Sum(c => c.SoGioLam), trongNgay.Sum(c => c.SoGioTangCa));
            }).ToList();
            return tk;
        }

        public ThongKeLuong LayThongKeLuong(int thang, int nam)
        {
            var tk = new ThongKeLuong { Thang = thang, Nam = nam };
            var bl = _luongSvc.LayBangLuong(thang, nam);
            if (bl == null) return tk;

            tk.CoDuLieu = true;
            tk.TrangThai = bl.TrangThai;
            tk.SoNhanVien = bl.ChiTiet.Count;
            if (bl.ChiTiet.Count == 0) return tk;

            tk.TongThuNhap = bl.ChiTiet.Sum(c => c.TongThuNhap);
            tk.TongKhauTru = bl.ChiTiet.Sum(c => c.TongKhauTru);
            tk.TongThucLinh = bl.ChiTiet.Sum(c => c.ThucLinh);
            tk.TrungBinh = QuyTac.LamTronTien(bl.ChiTiet.Average(c => c.ThucLinh));
            tk.CaoNhat = bl.ChiTiet.Max(c => c.ThucLinh);
            tk.ThapNhat = bl.ChiTiet.Min(c => c.ThucLinh);
            tk.TongTienTangCa = bl.ChiTiet.Sum(c => c.TienTangCa);
            tk.TongThuong = bl.ChiTiet.Sum(c => c.Thuong);
            tk.TongBaoHiem = bl.ChiTiet.Sum(c => c.BaoHiem);

            tk.TheoBoPhan = bl.ChiTiet.GroupBy(c => c.TenBoPhan)
                .OrderByDescending(g => g.Sum(x => x.ThucLinh))
                .Select(g => new MucThongKe(null, g.Key, g.Sum(x => x.ThucLinh), g.Count())).ToList();

            tk.CoCauThuNhap = new List<MucThongKe>
            {
                new MucThongKe("Lương ngày công", bl.ChiTiet.Sum(c => c.LuongNgayCong)),
                new MucThongKe("Tăng ca", tk.TongTienTangCa),
                new MucThongKe("Phụ cấp", bl.ChiTiet.Sum(c => c.PhuCap)),
                new MucThongKe("Phụ cấp ca đêm", bl.ChiTiet.Sum(c => c.PhuCapCaDem)),
                new MucThongKe("Thưởng", tk.TongThuong)
            };
            return tk;
        }

        public List<MucThongKe> XuHuongQuyLuong(int soThang, int denThang, int denNam)
        {
            var kyMap = _luongSvc.LayDanhSachKyLuong()
                .ToDictionary(b => b.Nam * 100 + b.Thang, b => _luongSvc.LayBangLuong(b.Thang, b.Nam));

            var ds = new List<MucThongKe>();
            int thang = denThang, nam = denNam;
            for (int i = 0; i < Math.Max(1, soThang); i++)
            {
                int k = nam * 100 + thang;
                kyMap.TryGetValue(k, out var bl);
                ds.Add(new MucThongKe($"{thang:00}/{nam}", bl?.TongThucLinh ?? 0m) { GiaTri2 = bl?.SoNhanVien ?? 0 });
                QuyTac.ThangTruoc(thang, nam, out thang, out nam);
            }
            ds.Reverse();
            return ds;
        }

        public TongQuanHomNay LayTongQuanHomNay()
        {
            DateTime homNay = DateTime.Today;
            QuyTac.ThangTruoc(homNay.Month, homNay.Year, out int thangTruoc, out int namTruoc);
            var ns = LayThongKeNhanSu();
            var lich = _ccSvc.LayBangChamCongNgay(homNay);
            var luong = _luongSvc.LayBangLuong(thangTruoc, namTruoc);

            var gioCong7Ngay = new List<MucThongKe>();
            var chamCong7Ngay = Nap(TepXml.ChamCong).Root.Elements("ChamCong")
                .Where(e => ((DateTime)e.Attribute("Ngay")).Date >= homNay.AddDays(-6) && ((DateTime)e.Attribute("Ngay")).Date <= homNay)
                .Select(e => new { Ngay = ((DateTime)e.Attribute("Ngay")).Date, Gio = (decimal)e.Element("SoGioLam"), TangCa = (decimal)e.Element("SoGioTangCa") })
                .ToList();

            for (int lech = -6; lech <= 0; lech++)
            {
                DateTime ngay = homNay.AddDays(lech);
                var dsNgay = chamCong7Ngay.Where(x => x.Ngay == ngay).ToList();
                gioCong7Ngay.Add(new MucThongKe(null, ngay.ToString("dd/MM"), dsNgay.Sum(x => x.Gio), dsNgay.Sum(x => x.TangCa)));
            }

            var sinhNhat = Nap(TepXml.NhanVien).Root.Elements("NhanVien")
                .Where(e => (string)e.Element("TrangThai") == "DangLam" && ((DateTime)e.Element("NgaySinh")).Month == homNay.Month)
                .Select(e => new NhanVien
                {
                    MaNV = (string)e.Attribute("MaNV"),
                    HoTen = (string)e.Element("HoTen"),
                    NgaySinh = (DateTime)e.Element("NgaySinh"),
                    ChucVu = (string)e.Element("ChucVu")
                })
                .OrderBy(n => n.NgaySinh.Day)
                .ToList();

            return new TongQuanHomNay
            {
                Ngay = homNay,
                TongNhanVien = ns.TongSo,
                DangLam = ns.DangLam,
                SoCaHomNay = lich.Count,
                SoDaChamCong = lich.Count(d => d.DaChamCong),
                SoDiMuon = lich.Count(d => d.TrangThai.HasValue && d.TrangThai.Value.LaDiMuon()),
                SoNghi = lich.Count(d => d.TrangThai.HasValue && !d.TrangThai.Value.LaCoMat()),
                ThangTruoc = thangTruoc,
                NamTruoc = namTruoc,
                QuyLuongThangTruoc = luong?.TongThucLinh ?? 0m,
                LichHomNay = lich,
                NhanVienTheoBoPhan = ns.TheoBoPhan,
                GioCong7Ngay = gioCong7Ngay,
                SinhNhatThangNay = sinhNhat
            };
        }

        private XDocument Nap(string tenFile)
        {
            string path = _paths.GetXmlPath(tenFile);
            using var xr = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            return XDocument.Load(xr);
        }

        private static bool DaKetThuc(Dictionary<string, CaLam> caLam, string maCa, DateTime ngay, DateTime bayGio)
        {
            if (!caLam.TryGetValue(maCa, out var ca)) return ngay.Date < bayGio.Date;
            QuyTac.LayKhungCa(ca, ngay, out _, out var ketThuc);
            return ketThuc <= bayGio;
        }

        private static int Tuoi(DateTime ngaySinh, DateTime homNay)
        {
            int t = homNay.Year - ngaySinh.Year;
            if (ngaySinh.Date > homNay.AddYears(-t)) t--;
            return t;
        }

        private static string NhomTuoi(int tuoi)
            => tuoi < 25 ? "Dưới 25" : tuoi < 35 ? "25–34" : tuoi < 45 ? "35–44" : "Từ 45";

        private static string NhomThamNien(double nam)
            => nam < 1 ? "Dưới 1 năm" : nam < 3 ? "1–3 năm" : nam < 5 ? "3–5 năm" : "Trên 5 năm";
    }
}
