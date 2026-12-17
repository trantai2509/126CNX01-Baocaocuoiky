using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>
    /// Thống kê: số lượng nhân viên, tình trạng làm việc, giờ công, tổng lương.
    /// Đọc trực tiếp các file XML bằng LINQ to XML (XDocument) để tổng hợp — minh họa truy vấn LINQ trên XML.
    /// </summary>
    public class ThongKeBUS
    {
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

            // Nhóm kết nối (group join) giữa hai tài liệu XML: BoPhan.xml ⟕ NhanVien.xml theo MaBP.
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
            string tienTo = nam.ToString("0000") + "-" + thang.ToString("00");
            int soNgay = DateTime.DaysInMonth(nam, thang);
            DateTime bayGio = DateTime.Now;

            Dictionary<string, CaLam> caLam = new CaLamDAL().LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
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
                return new MucThongKe(null, ngay.ToString("00") + "/" + thang.ToString("00"),
                                      trongNgay.Sum(c => c.SoGioLam), trongNgay.Sum(c => c.SoGioTangCa));
            }).ToList();
            return tk;
        }

        public ThongKeLuong LayThongKeLuong(int thang, int nam)
        {
            var tk = new ThongKeLuong { Thang = thang, Nam = nam };
            XElement bang = Nap(TepXml.Luong).Root.Elements("BangLuong")
                .FirstOrDefault(b => (int)b.Attribute("Thang") == thang && (int)b.Attribute("Nam") == nam);
            if (bang == null) return tk;

            var chiTiet = (from e in bang.Elements("ChiTietLuong")
                           select new
                           {
                               TenBoPhan = (string)e.Element("TenBoPhan"),
                               LuongNgayCong = (decimal)e.Element("LuongNgayCong"),
                               TienTangCa = (decimal)e.Element("TienTangCa"),
                               PhuCap = (decimal)e.Element("PhuCap"),
                               PhuCapCaDem = (decimal)e.Element("PhuCapCaDem"),
                               Thuong = (decimal)e.Element("ThuongChuyenCan") + (decimal)e.Element("ThuongKhac"),
                               BaoHiem = (decimal)e.Element("BaoHiem"),
                               TongThuNhap = (decimal)e.Element("TongThuNhap"),
                               TongKhauTru = (decimal)e.Element("TongKhauTru"),
                               ThucLinh = (decimal)e.Element("ThucLinh")
                           }).ToList();

            tk.CoDuLieu = true;
            tk.TrangThai = XmlHelper.Enum<TrangThaiBangLuong>((string)bang.Attribute("TrangThai"));
            tk.SoNhanVien = chiTiet.Count;
            if (chiTiet.Count == 0) return tk;

            tk.TongThuNhap = chiTiet.Sum(c => c.TongThuNhap);
            tk.TongKhauTru = chiTiet.Sum(c => c.TongKhauTru);
            tk.TongThucLinh = chiTiet.Sum(c => c.ThucLinh);
            tk.TrungBinh = QuyTac.LamTronTien(chiTiet.Average(c => c.ThucLinh));
            tk.CaoNhat = chiTiet.Max(c => c.ThucLinh);
            tk.ThapNhat = chiTiet.Min(c => c.ThucLinh);
            tk.TongTienTangCa = chiTiet.Sum(c => c.TienTangCa);
            tk.TongThuong = chiTiet.Sum(c => c.Thuong);
            tk.TongBaoHiem = chiTiet.Sum(c => c.BaoHiem);

            tk.TheoBoPhan = (from c in chiTiet
                             group c by c.TenBoPhan into g
                             orderby g.Sum(x => x.ThucLinh) descending
                             select new MucThongKe(null, g.Key, g.Sum(x => x.ThucLinh), g.Count())).ToList();
            tk.CoCauThuNhap = new List<MucThongKe>
            {
                new MucThongKe("Lương ngày công", chiTiet.Sum(c => c.LuongNgayCong)),
                new MucThongKe("Tăng ca", tk.TongTienTangCa),
                new MucThongKe("Phụ cấp", chiTiet.Sum(c => c.PhuCap)),
                new MucThongKe("Phụ cấp ca đêm", chiTiet.Sum(c => c.PhuCapCaDem)),
                new MucThongKe("Thưởng", tk.TongThuong)
            };
            return tk;
        }

        /// <summary>Quỹ lương (tổng thực lĩnh) của soThang tháng tính lùi từ (denThang, denNam): Nhan = "MM/yyyy", GiaTri = tổng thực lĩnh, GiaTri2 = số NV.</summary>
        public List<MucThongKe> XuHuongQuyLuong(int soThang, int denThang, int denNam)
        {
            var theoKy = Nap(TepXml.Luong).Root.Elements("BangLuong")
                .ToDictionary(b => (int)b.Attribute("Nam") * 100 + (int)b.Attribute("Thang"),
                              b => new { Tong = b.Elements("ChiTietLuong").Sum(c => (decimal)c.Element("ThucLinh")), SoNV = b.Elements("ChiTietLuong").Count() });

            var ds = new List<MucThongKe>();
            int thang = denThang, nam = denNam;
            for (int i = 0; i < Math.Max(1, soThang); i++)
            {
                int khoa = nam * 100 + thang;
                ds.Add(new MucThongKe(null, thang.ToString("00") + "/" + nam,
                                      theoKy.ContainsKey(khoa) ? theoKy[khoa].Tong : 0,
                                      theoKy.ContainsKey(khoa) ? theoKy[khoa].SoNV : 0));
                QuyTac.ThangTruoc(thang, nam, out thang, out nam);
            }
            ds.Reverse();
            return ds;
        }

        /// <summary>Số liệu màn hình Tổng quan cho một ngày.</summary>
        public TongQuanHomNay LayTongQuan(DateTime ngay)
        {
            ngay = ngay.Date;
            var tq = new TongQuanHomNay { Ngay = ngay };
            ThongKeNhanSu nhanSu = LayThongKeNhanSu();
            tq.TongNhanVien = nhanSu.TongSo;
            tq.DangLam = nhanSu.DangLam;
            tq.NhanVienTheoBoPhan = nhanSu.TheoBoPhan.Select(b => new MucThongKe(b.Ma, b.Nhan, b.GiaTri, 0)).ToList();

            tq.LichHomNay = new ChamCongBUS().LayBangChamCongNgay(ngay);
            tq.SoCaHomNay = tq.LichHomNay.Count;
            tq.SoDaChamCong = tq.LichHomNay.Count(d => d.DaChamCong);
            tq.SoDiMuon = tq.LichHomNay.Count(d => d.TrangThai.HasValue && d.TrangThai.Value.LaDiMuon());
            tq.SoNghi = tq.LichHomNay.Count(d => d.TrangThai.HasValue && !d.TrangThai.Value.LaCoMat());

            int thangTruoc, namTruoc;
            QuyTac.ThangTruoc(ngay.Month, ngay.Year, out thangTruoc, out namTruoc);
            tq.ThangTruoc = thangTruoc;
            tq.NamTruoc = namTruoc;
            tq.QuyLuongThangTruoc = XuHuongQuyLuong(1, thangTruoc, namTruoc)[0].GiaTri;

            // Giờ công 7 ngày gần nhất: so sánh ngày theo số yyyyMMdd giống biểu thức XPath number(translate(@Ngay,'-','')).
            int tu = int.Parse(ngay.AddDays(-6).ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
            int den = int.Parse(ngay.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
            var bayNgay = (from e in Nap(TepXml.ChamCong).Root.Elements("ChamCong")
                           let so = int.Parse(((string)e.Attribute("Ngay")).Replace("-", ""), CultureInfo.InvariantCulture)
                           where so >= tu && so <= den
                           group e by so into g
                           select new { So = g.Key, Gio = g.Sum(x => (decimal)x.Element("SoGioLam")), TangCa = g.Sum(x => (decimal)x.Element("SoGioTangCa")) })
                          .ToDictionary(x => x.So);
            tq.GioCong7Ngay = Enumerable.Range(0, 7).Select(i =>
            {
                DateTime d = ngay.AddDays(i - 6);
                int so = int.Parse(d.ToString("yyyyMMdd", CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
                return new MucThongKe(null, d.ToString("dd/MM", CultureInfo.InvariantCulture),
                                      bayNgay.ContainsKey(so) ? bayNgay[so].Gio : 0,
                                      bayNgay.ContainsKey(so) ? bayNgay[so].TangCa : 0);
            }).ToList();

            tq.SinhNhatThangNay = new NhanVienBUS().LayDangLam()
                .Where(n => n.NgaySinh.Month == ngay.Month)
                .OrderBy(n => n.NgaySinh.Day).ThenBy(n => n.MaNV, StringComparer.Ordinal).ToList();
            return tq;
        }

        // ======================================================================

        private static XDocument Nap(string tenFile)
        {
            XmlDataContext ctx = XmlDataContext.Current;
            lock (ctx.KhoaDongBo)
            {
                using (var luong = new System.IO.FileStream(ctx.DuongDan(tenFile), System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite))
                    return XDocument.Load(luong);
            }
        }

        private static int Tuoi(DateTime ngaySinh, DateTime ngay)
        {
            int tuoi = ngay.Year - ngaySinh.Year;
            if (ngaySinh.Date > ngay.AddYears(-tuoi)) tuoi--;
            return tuoi;
        }

        private static string NhomTuoi(int tuoi)
        {
            if (tuoi < 25) return "Dưới 25";
            if (tuoi < 35) return "25–34";
            if (tuoi < 45) return "35–44";
            return "Từ 45";
        }

        private static string NhomThamNien(double nam)
        {
            if (nam < 1) return "Dưới 1 năm";
            if (nam < 3) return "1–3 năm";
            if (nam < 5) return "3–5 năm";
            return "Trên 5 năm";
        }

        private static bool DaKetThuc(Dictionary<string, CaLam> caLam, string maCa, DateTime ngay, DateTime bayGio)
        {
            CaLam ca;
            if (!caLam.TryGetValue(maCa ?? "", out ca)) return ngay < bayGio.Date;
            DateTime batDau, ketThuc;
            QuyTac.LayKhungCa(ca, ngay, out batDau, out ketThuc);
            return ketThuc <= bayGio;
        }
    }
}
