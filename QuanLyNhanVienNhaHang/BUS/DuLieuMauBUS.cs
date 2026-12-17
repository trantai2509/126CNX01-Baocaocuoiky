using System;
using System.Collections.Generic;
using System.Linq;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Khởi tạo dữ liệu ban đầu và sinh bộ dữ liệu mẫu (tất định) để demo.</summary>
    public class DuLieuMauBUS
    {
        /// <summary>
        /// Gọi khi khởi động: tạo CauHinh.xml mặc định, tài khoản mặc định;
        /// nếu chưa có bộ phận và nhân viên nào thì sinh dữ liệu mẫu theo ngày hôm nay.
        /// </summary>
        public static void DamBaoDuLieuBanDau()
        {
            new CauHinhDAL().DamBaoTonTai();
            new TaiKhoanBUS().DamBaoTaiKhoanMacDinh();
            if (new BoPhanDAL().Dem() == 0 && new NhanVienDAL().Dem() == 0)
                new DuLieuMauBUS().TaoDuLieuMau(DateTime.Today);
        }

        // ============================== danh mục dùng để sinh dữ liệu ==============================

        private static readonly string[] Ho = { "Nguyễn", "Nguyễn", "Nguyễn", "Trần", "Trần", "Lê", "Lê", "Phạm", "Hoàng", "Huỳnh", "Phan", "Vũ", "Võ", "Đặng", "Bùi", "Đỗ", "Hồ", "Ngô", "Dương", "Lý" };
        private static readonly string[] DemNam = { "Văn", "Hữu", "Đức", "Minh", "Quốc", "Thành", "Công", "Gia", "Hoàng", "Tuấn" };
        private static readonly string[] DemNu = { "Thị", "Ngọc", "Thu", "Thanh", "Mỹ", "Kim", "Bảo", "Phương", "Hồng", "Khánh" };
        private static readonly string[] TenNam = { "An", "Bình", "Cường", "Dũng", "Hải", "Hùng", "Khang", "Long", "Nam", "Phúc", "Quân", "Sơn", "Tài", "Thắng", "Trung", "Tuấn", "Vinh", "Huy", "Khoa", "Đạt", "Hiếu", "Lộc", "Nhân", "Tâm" };
        private static readonly string[] TenNu = { "Anh", "Chi", "Dung", "Giang", "Hà", "Hạnh", "Hương", "Lan", "Linh", "Mai", "Ngân", "Nhung", "Oanh", "Quỳnh", "Thảo", "Trang", "Uyên", "Vy", "Yến", "Hân", "Trâm", "Xuân", "Diệp", "My" };
        private static readonly string[] MaTinh = { "079", "079", "079", "001", "048", "075", "074", "080", "052", "049", "087", "091", "094", "038", "040" };
        private static readonly string[] DauSo = { "090", "091", "093", "094", "096", "097", "098", "032", "033", "034", "035", "036", "037", "038", "039", "070", "076", "077", "078", "079", "081", "082", "083", "084", "085", "086", "088", "089" };
        private static readonly string[] Duong = { "Lê Văn Sỹ", "Nguyễn Trãi", "Cách Mạng Tháng Tám", "Hai Bà Trưng", "Võ Văn Tần", "Phan Đình Phùng", "Nguyễn Văn Trỗi", "Hoàng Văn Thụ", "Trường Chinh", "Lý Thường Kiệt", "Điện Biên Phủ", "Nguyễn Đình Chiểu", "Phan Xích Long", "Huỳnh Văn Bánh", "Nguyễn Kiệm" };
        private static readonly string[] Phuong = { "Bến Thành", "Sài Gòn", "Tân Định", "Phú Nhuận", "Gia Định", "Bình Thạnh", "Gò Vấp", "Tân Bình", "Chợ Lớn", "Thủ Đức", "An Khánh", "Bình Tây" };

        private sealed class MauNhanVien
        {
            public string MaBP, ChucVu;
            public LoaiHinhLamViec LoaiHinh;
            public decimal LuongMin, LuongMax, PhuCap;
            public int TuoiMin, TuoiMax;
            public GioiTinh? GioiTinh;
            public bool LaTruong;

            public MauNhanVien(string maBP, string chucVu, LoaiHinhLamViec loaiHinh, decimal luongMin, decimal luongMax, decimal phuCap,
                               int tuoiMin, int tuoiMax, GioiTinh? gioiTinh = null, bool laTruong = false)
            {
                MaBP = maBP; ChucVu = chucVu; LoaiHinh = loaiHinh; LuongMin = luongMin; LuongMax = luongMax; PhuCap = phuCap;
                TuoiMin = tuoiMin; TuoiMax = tuoiMax; GioiTinh = gioiTinh; LaTruong = laTruong;
            }
        }

        private const LoaiHinhLamViec TTG = LoaiHinhLamViec.ToanThoiGian;
        private const LoaiHinhLamViec BTG = LoaiHinhLamViec.BanThoiGian;

        /// <summary>32 vị trí theo thứ tự mã NV001..NV032.</summary>
        private static readonly MauNhanVien[] ViTri =
        {
            new MauNhanVien("BP07", "Quản lý nhà hàng", TTG, 18000000, 18000000, 2000000, 36, 46, null, true),
            new MauNhanVien("BP07", "Trợ lý quản lý", TTG, 12000000, 12000000, 1000000, 27, 34),
            new MauNhanVien("BP02", "Bếp trưởng", TTG, 15000000, 15000000, 1500000, 37, 50, DTO.GioiTinh.Nam, true),
            new MauNhanVien("BP02", "Bếp phó", TTG, 11000000, 11000000, 1000000, 30, 42),
            new MauNhanVien("BP02", "Đầu bếp", TTG, 8500000, 9500000, 500000, 25, 40),
            new MauNhanVien("BP02", "Đầu bếp", TTG, 8500000, 9500000, 500000, 25, 40),
            new MauNhanVien("BP02", "Đầu bếp", TTG, 8500000, 9500000, 500000, 25, 40),
            new MauNhanVien("BP02", "Phụ bếp", TTG, 6500000, 7000000, 300000, 19, 30),
            new MauNhanVien("BP02", "Phụ bếp", TTG, 6500000, 7000000, 300000, 19, 28),
            new MauNhanVien("BP01", "Trưởng bộ phận phục vụ", TTG, 9000000, 9000000, 800000, 28, 38, null, true),
            new MauNhanVien("BP01", "Nhân viên phục vụ", TTG, 6200000, 7000000, 300000, 19, 30),
            new MauNhanVien("BP01", "Nhân viên phục vụ", TTG, 6200000, 7000000, 300000, 19, 30),
            new MauNhanVien("BP01", "Nhân viên phục vụ", TTG, 6200000, 7000000, 300000, 19, 30),
            new MauNhanVien("BP01", "Nhân viên phục vụ", TTG, 6200000, 7000000, 300000, 19, 30),
            new MauNhanVien("BP01", "Nhân viên phục vụ", TTG, 6200000, 7000000, 300000, 19, 30),
            new MauNhanVien("BP01", "Phục vụ bán thời gian", BTG, 25000, 30000, 0, 19, 23),
            new MauNhanVien("BP01", "Phục vụ bán thời gian", BTG, 25000, 30000, 0, 19, 23),
            new MauNhanVien("BP01", "Phục vụ bán thời gian", BTG, 25000, 30000, 0, 19, 23),
            new MauNhanVien("BP01", "Phục vụ bán thời gian", BTG, 25000, 30000, 0, 19, 23),
            new MauNhanVien("BP03", "Trưởng thu ngân", TTG, 9500000, 9500000, 700000, 28, 40, DTO.GioiTinh.Nu, true),
            new MauNhanVien("BP03", "Thu ngân", TTG, 7000000, 7500000, 300000, 21, 32),
            new MauNhanVien("BP03", "Thu ngân", TTG, 7000000, 7500000, 300000, 21, 32),
            new MauNhanVien("BP06", "Trưởng quầy pha chế", TTG, 10000000, 10000000, 700000, 27, 38, null, true),
            new MauNhanVien("BP06", "Nhân viên pha chế", TTG, 7500000, 7500000, 300000, 21, 30),
            new MauNhanVien("BP06", "Pha chế bán thời gian", BTG, 28000, 28000, 0, 19, 24),
            new MauNhanVien("BP04", "Trưởng bảo vệ", TTG, 7500000, 7500000, 500000, 35, 50, DTO.GioiTinh.Nam, true),
            new MauNhanVien("BP04", "Nhân viên bảo vệ", TTG, 6500000, 7000000, 300000, 25, 48, DTO.GioiTinh.Nam),
            new MauNhanVien("BP04", "Nhân viên bảo vệ", TTG, 6500000, 7000000, 300000, 25, 48, DTO.GioiTinh.Nam),
            new MauNhanVien("BP04", "Nhân viên bảo vệ", TTG, 6500000, 7000000, 300000, 25, 48, DTO.GioiTinh.Nam),
            new MauNhanVien("BP05", "Nhân viên tạp vụ", TTG, 5500000, 6000000, 200000, 30, 52, DTO.GioiTinh.Nu),
            new MauNhanVien("BP05", "Nhân viên tạp vụ", TTG, 5500000, 6000000, 200000, 30, 52, DTO.GioiTinh.Nu),
            new MauNhanVien("BP05", "Nhân viên tạp vụ", TTG, 5500000, 6000000, 200000, 30, 52),
            new MauNhanVien("BP08", "Trưởng nhóm tiệc & sự kiện", TTG, 10500000, 11000000, 800000, 27, 40, null, true),
            new MauNhanVien("BP08", "Nhân viên điều phối tiệc", TTG, 7500000, 8000000, 400000, 22, 34),
            new MauNhanVien("BP08", "Phục vụ tiệc bán thời gian", BTG, 30000, 32000, 0, 19, 25),
            new MauNhanVien("BP01", "Nhân viên đón tiếp (Hostess)", TTG, 7000000, 7500000, 350000, 20, 28, DTO.GioiTinh.Nu),
            new MauNhanVien("BP01", "Phục vụ bàn cao điểm", BTG, 28000, 30000, 0, 19, 24),
            new MauNhanVien("BP02", "Đầu bếp bếp bánh & tráng miệng", TTG, 8500000, 9000000, 450000, 23, 35),
            new MauNhanVien("BP02", "Phụ bếp sơ chế", TTG, 6800000, 7200000, 300000, 20, 32),
            new MauNhanVien("BP06", "Nhân viên pha chế (Bartender)", TTG, 8000000, 8500000, 400000, 22, 32)
        };

        // Vai trò đặc biệt (chỉ số trong ViTri, đếm từ 0)
        private const int ChiSoMoiVao = 8;          // phụ bếp vào làm đầu tháng trước
        private const int ChiSoNghiViec = 14;       // phục vụ nghỉ việc giữa tháng M−2
        private const int ChiSoTamNghi1 = 18;       // phục vụ bán thời gian tạm nghỉ
        private const int ChiSoTamNghi2 = 31;       // tạp vụ tạm nghỉ

        private Random _r;

        /// <summary>
        /// Xóa và sinh lại toàn bộ dữ liệu mẫu tương đối theo ngayHienTai:
        /// bộ phận, ca, ~32 nhân viên, lịch phân ca ~3 tháng trước đến 2 tuần sau, chấm công đến hôm qua
        /// (+ ca sáng hôm nay đã vào), bảng lương 3 tháng trước (đã thanh toán / đã chốt / tạm tính).
        /// Giữ nguyên tài khoản đăng nhập.
        /// </summary>
        public void TaoDuLieuMau(DateTime ngayHienTai)
        {
            _r = new Random(20261102);
            DateTime d0 = ngayHienTai.Date;
            DateTime dauThangNay = new DateTime(d0.Year, d0.Month, 1);
            DateTime batDau = dauThangNay.AddMonths(-3);
            DateTime ketThuc = d0.AddDays(13);

            // ---- Cấu hình + tài khoản mặc định + ngày lễ
            var chDal = new CauHinhDAL();
            chDal.DamBaoTonTai();
            new TaiKhoanBUS().DamBaoTaiKhoanMacDinh();
            CauHinh cauHinh = chDal.Lay();
            cauHinh.DanhSachNgayLe = TaoNgayLe(batDau.Year, ketThuc.Year);
            chDal.Luu(cauHinh);

            // ---- Bộ phận, ca làm
            List<BoPhan> boPhan = TaoBoPhan();
            var bpDal = new BoPhanDAL();
            bpDal.ThayTheToanBo(boPhan);
            List<CaLam> caLam = TaoCaLam();
            new CaLamDAL().ThayTheToanBo(caLam);
            var caTheoMa = caLam.ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);

            // ---- Nhân viên
            DateTime ngayNghiViec = dauThangNay.AddMonths(-2).AddDays(14);
            DateTime ngayTamNghi = d0.AddDays(-35);
            List<NhanVien> nhanVien = TaoNhanVien(d0, batDau, dauThangNay, ngayNghiViec, ngayTamNghi);
            new NhanVienDAL().ThayTheToanBo(nhanVien);
            foreach (BoPhan bp in boPhan)
            {
                int chiSo = Array.FindIndex(ViTri, v => v.MaBP == bp.MaBP && v.LaTruong);
                if (chiSo >= 0) bp.MaTruongBoPhan = nhanVien[chiSo].MaNV;
            }
            bpDal.ThayTheToanBo(boPhan);

            // ---- Phân ca
            List<PhanCa> phanCa = TaoPhanCa(nhanVien, caTheoMa, batDau, ketThuc, ngayNghiViec, ngayTamNghi);
            new PhanCaDAL().ThayTheToanBo(phanCa);

            // ---- Chấm công
            List<ChamCong> chamCong = TaoChamCong(phanCa, caTheoMa, cauHinh, d0);
            new ChamCongDAL().ThayTheToanBo(chamCong);

            // ---- Bảng lương 3 tháng trước
            var tenBoPhan = boPhan.ToDictionary(b => b.MaBP, b => b.TenBoPhan);
            var bangLuong = new List<BangLuong>();
            for (int i = 3; i >= 1; i--)
            {
                DateTime thang = dauThangNay.AddMonths(-i);
                bangLuong.Add(TaoBangLuong(thang, i, nhanVien, tenBoPhan, phanCa, chamCong, caTheoMa, cauHinh, d0));
            }
            new LuongDAL().ThayTheToanBo(bangLuong);

            // ---- Gắn tài khoản "quanly" với nhân viên quản lý nhà hàng
            var tkDal = new TaiKhoanDAL();
            TaiKhoan quanLy = tkDal.LayTheoMa("quanly");
            if (quanLy != null)
            {
                quanLy.MaNV = nhanVien[0].MaNV;
                quanLy.HoTen = nhanVien[0].HoTen;
                tkDal.CapNhat(quanLy);
            }
        }

        // ======================================================================

        private static List<NgayNghiLe> TaoNgayLe(int tuNam, int denNam)
        {
            var ds = new List<NgayNghiLe>();
            for (int nam = tuNam; nam <= denNam + 1; nam++)
            {
                Them(ds, new DateTime(nam, 1, 1), "Tết Dương lịch");
                if (nam == 2026)
                {
                    for (int d = 16; d <= 20; d++) Them(ds, new DateTime(2026, 2, d), "Tết Nguyên đán");
                    Them(ds, new DateTime(2026, 4, 26), "Giỗ Tổ Hùng Vương");
                    Them(ds, new DateTime(2026, 9, 1), "Quốc khánh");
                }
                Them(ds, new DateTime(nam, 4, 30), "Ngày Giải phóng miền Nam");
                Them(ds, new DateTime(nam, 5, 1), "Ngày Quốc tế Lao động");
                Them(ds, new DateTime(nam, 9, 2), "Quốc khánh");
            }
            ds.Sort((a, b) => a.Ngay.CompareTo(b.Ngay));
            return ds;
        }

        private static void Them(List<NgayNghiLe> ds, DateTime ngay, string ten)
        {
            if (!ds.Any(n => n.Ngay == ngay)) ds.Add(new NgayNghiLe { Ngay = ngay, Ten = ten });
        }

        private static List<BoPhan> TaoBoPhan()
        {
            return new List<BoPhan>
            {
                new BoPhan { MaBP = "BP01", TenBoPhan = "Phục vụ", MoTa = "Đón khách, order món, phục vụ bàn" },
                new BoPhan { MaBP = "BP02", TenBoPhan = "Bếp", MoTa = "Sơ chế, chế biến món ăn, bảo đảm vệ sinh an toàn thực phẩm" },
                new BoPhan { MaBP = "BP03", TenBoPhan = "Thu ngân", MoTa = "Thanh toán, xuất hóa đơn, quản lý quỹ tiền mặt" },
                new BoPhan { MaBP = "BP04", TenBoPhan = "Bảo vệ", MoTa = "Giữ xe, an ninh, trực đêm" },
                new BoPhan { MaBP = "BP05", TenBoPhan = "Tạp vụ", MoTa = "Vệ sinh khu vực ăn uống, rửa chén bát" },
                new BoPhan { MaBP = "BP06", TenBoPhan = "Pha chế", MoTa = "Pha chế đồ uống, quầy bar" },
                new BoPhan { MaBP = "BP07", TenBoPhan = "Quản lý", MoTa = "Điều hành ca, quản lý nhân sự" },
                new BoPhan { MaBP = "BP08", TenBoPhan = "Tiệc & Sự kiện", MoTa = "Tổ chức tiệc cưới, hội nghị, phục vụ bàn VIP" }
            };
        }

        private static List<CaLam> TaoCaLam()
        {
            return new List<CaLam>
            {
                new CaLam { MaCa = "CA01", TenCa = "Ca sáng", GioBatDau = new TimeSpan(6, 0, 0), GioKetThuc = new TimeSpan(14, 0, 0), HeSoLuong = 1m, SoNguoiToiDa = 16, MauHienThi = "#F59E0B", MoTa = "Chuẩn bị nguyên liệu, phục vụ bữa sáng và bữa trưa" },
                new CaLam { MaCa = "CA02", TenCa = "Ca chiều", GioBatDau = new TimeSpan(14, 0, 0), GioKetThuc = new TimeSpan(22, 0, 0), HeSoLuong = 1m, SoNguoiToiDa = 16, MauHienThi = "#2563EB", MoTa = "Phục vụ bữa tối, dọn dẹp cuối ngày" },
                new CaLam { MaCa = "CA03", TenCa = "Ca tối", GioBatDau = new TimeSpan(22, 0, 0), GioKetThuc = new TimeSpan(6, 0, 0), HeSoLuong = 1.3m, SoNguoiToiDa = 3, MauHienThi = "#7C3AED", MoTa = "Trực đêm, bảo vệ tài sản (phụ cấp ca đêm 30%)" },
                new CaLam { MaCa = "CA04", TenCa = "Ca gãy cao điểm", GioBatDau = new TimeSpan(17, 0, 0), GioKetThuc = new TimeSpan(22, 0, 0), HeSoLuong = 1.15m, SoNguoiToiDa = 10, MauHienThi = "#10B981", MoTa = "Hỗ trợ khung giờ ăn tối và tiệc cao điểm" }
            };
        }

        private List<NhanVien> TaoNhanVien(DateTime d0, DateTime batDau, DateTime dauThangNay, DateTime ngayNghiViec, DateTime ngayTamNghi)
        {
            var ds = new List<NhanVien>();
            var daDungTen = new HashSet<string>();
            var daDungCccd = new HashSet<string>();
            var daDungSdt = new HashSet<string>();
            var daDungEmail = new HashSet<string>();
            DateTime dauThangTruoc = dauThangNay.AddMonths(-1);
            DateTime ngayMoiVao = dauThangTruoc;
            while (ngayMoiVao.DayOfWeek != DayOfWeek.Monday) ngayMoiVao = ngayMoiVao.AddDays(1);

            for (int i = 0; i < ViTri.Length; i++)
            {
                MauNhanVien v = ViTri[i];
                GioiTinh gt = v.GioiTinh ?? (_r.Next(100) < 55 ? GioiTinh.Nam : GioiTinh.Nu);
                if (v.MaBP == "BP01" && !v.GioiTinh.HasValue && i % 3 == 0) gt = GioiTinh.Nu;

                string hoTen, ten;
                do
                {
                    string ho = Ho[_r.Next(Ho.Length)];
                    string dem = gt == GioiTinh.Nam ? DemNam[_r.Next(DemNam.Length)] : DemNu[_r.Next(DemNu.Length)];
                    ten = gt == GioiTinh.Nam ? TenNam[_r.Next(TenNam.Length)] : TenNu[_r.Next(TenNu.Length)];
                    hoTen = ho + " " + dem + " " + ten;
                } while (!daDungTen.Add(hoTen) || hoTen.Split(' ')[1] == ten);

                int tuoi = _r.Next(v.TuoiMin, v.TuoiMax + 1);
                DateTime ngaySinh = d0.AddYears(-tuoi).AddDays(-_r.Next(1, 360));
                if (i == 3 || i == 16) ngaySinh = new DateTime(ngaySinh.Year, d0.Month, Math.Min(d0.Day + 5 + i, DateTime.DaysInMonth(ngaySinh.Year, d0.Month)));

                DateTime ngayVaoLam;
                if (i == ChiSoMoiVao) ngayVaoLam = ngayMoiVao;
                else
                {
                    DateTime som = v.LaTruong || v.MaBP == "BP07" ? new DateTime(2019, 3, 1) : new DateTime(2020, 6, 1);
                    DateTime muon = batDau.AddDays(-40);
                    ngayVaoLam = som.AddDays(_r.Next(Math.Max(1, (int)(muon - som).TotalDays)));
                    if (ngayVaoLam < ngaySinh.AddYears(18)) ngayVaoLam = ngaySinh.AddYears(18);
                }

                string cccd;
                do
                {
                    int theKy = ngaySinh.Year >= 2000 ? 2 : 0;
                    cccd = MaTinh[_r.Next(MaTinh.Length)] + (theKy + (gt == GioiTinh.Nu ? 1 : 0)) + (ngaySinh.Year % 100).ToString("00")
                           + _r.Next(0, 1000000).ToString("000000");
                } while (!daDungCccd.Add(cccd));

                string sdt;
                do
                {
                    sdt = DauSo[_r.Next(DauSo.Length)] + _r.Next(0, 10000000).ToString("0000000");
                } while (!daDungSdt.Add(sdt));

                decimal luong = v.LuongMin == v.LuongMax ? v.LuongMin : v.LuongMin + _r.Next(0, (int)((v.LuongMax - v.LuongMin) / (v.LoaiHinh == TTG ? 100000 : 1000)) + 1) * (v.LoaiHinh == TTG ? 100000 : 1000);
                string[] phan = hoTen.Split(' ');
                string email = null;
                if (v.LoaiHinh == TTG || _r.Next(2) == 0)
                {
                    string goc = QuyTac.BoDau(phan[phan.Length - 1]) + "." + QuyTac.BoDau(phan[0]) + (ngaySinh.Year % 100).ToString("00");
                    email = goc + "@senvang.vn";
                    for (int k = 2; !daDungEmail.Add(email); k++) email = goc + k + "@senvang.vn";
                }

                var nv = new NhanVien
                {
                    MaNV = QuyTac.DinhDangMa("NV", i + 1, 3),
                    MaBP = v.MaBP,
                    HoTen = hoTen,
                    GioiTinh = gt,
                    NgaySinh = ngaySinh.Date,
                    CCCD = cccd,
                    SoDienThoai = sdt,
                    Email = email,
                    DiaChi = _r.Next(1, 300) + " " + Duong[_r.Next(Duong.Length)] + ", Phường " + Phuong[_r.Next(Phuong.Length)] + ", TP. Hồ Chí Minh",
                    ChucVu = v.ChucVu,
                    LoaiHinh = v.LoaiHinh,
                    NgayVaoLam = ngayVaoLam.Date,
                    LuongCoBan = v.LoaiHinh == TTG ? luong : 0,
                    LuongTheoGio = v.LoaiHinh == BTG ? luong : 0,
                    PhuCap = v.PhuCap,
                    TrangThai = TrangThaiNhanVien.DangLam
                };
                if (i == ChiSoNghiViec)
                {
                    nv.TrangThai = TrangThaiNhanVien.DaNghiViec;
                    nv.GhiChu = "Nghỉ việc từ " + ngayNghiViec.AddDays(1).ToString("dd/MM/yyyy") + " (chuyển công tác)";
                }
                else if (i == ChiSoTamNghi1 || i == ChiSoTamNghi2)
                {
                    nv.TrangThai = TrangThaiNhanVien.TamNghi;
                    nv.GhiChu = "Tạm nghỉ từ " + ngayTamNghi.AddDays(1).ToString("dd/MM/yyyy") + (i == ChiSoTamNghi1 ? " (ôn thi học kỳ)" : " (việc gia đình)");
                }
                else if (i == ChiSoMoiVao)
                {
                    nv.GhiChu = "Nhân viên mới, thử việc 2 tháng";
                }
                ds.Add(nv);
            }
            return ds;
        }

        /// <summary>Sinh lịch phân ca theo tuần, tuân thủ định biên và không trùng giờ.</summary>
        private List<PhanCa> TaoPhanCa(List<NhanVien> nhanVien, Dictionary<string, CaLam> ca, DateTime batDau, DateTime ketThuc,
                                       DateTime ngayNghiViec, DateTime ngayTamNghi)
        {
            var ds = new List<PhanCa>();
            var soNguoi = new Dictionary<string, int>();
            var lichBanThoiGian = new Dictionary<string, HashSet<int>>();
            int so = 0;
            DateTime tuanDau = QuyTac.DauTuan(batDau);
            var baoVe = nhanVien.Where(n => n.MaBP == "BP04").ToList();

            for (DateTime ngay = batDau; ngay <= ketThuc; ngay = ngay.AddDays(1))
            {
                int tuan = (int)((QuyTac.DauTuan(ngay) - tuanDau).TotalDays / 7);
                int thu = ((int)ngay.DayOfWeek + 6) % 7; // 0 = thứ Hai

                for (int i = 0; i < nhanVien.Count; i++)
                {
                    NhanVien nv = nhanVien[i];
                    if (ngay < nv.NgayVaoLam) continue;
                    if (i == ChiSoNghiViec && ngay > ngayNghiViec) continue;
                    if ((i == ChiSoTamNghi1 || i == ChiSoTamNghi2) && ngay > ngayTamNghi) continue;

                    string maCa = null;
                    if (nv.MaBP == "BP04")
                    {
                        int k = baoVe.IndexOf(nv);
                        if (k == 0 || k == 1)
                        {
                            int nghi = k == 0 ? 0 : 3; // trực đêm: một người nghỉ thứ Hai, người kia nghỉ thứ Năm
                            if (thu != nghi) maCa = "CA03";
                        }
                        else if (thu != (k + tuan) % 7)
                        {
                            maCa = ((k + tuan) % 2 == 0) ? "CA01" : "CA02";
                        }
                    }
                    else if (nv.LoaiHinh == BTG)
                    {
                        string khoa = nv.MaNV + "|" + tuan;
                        HashSet<int> cacThu;
                        if (!lichBanThoiGian.TryGetValue(khoa, out cacThu))
                        {
                            cacThu = new HashSet<int>();
                            while (cacThu.Count < 4) cacThu.Add(_r.Next(7));
                            lichBanThoiGian[khoa] = cacThu;
                        }
                        if (cacThu.Contains(thu)) maCa = _r.Next(100) < 75 ? "CA02" : "CA01";
                    }
                    else if (nv.MaBP == "BP08")
                    {
                        if (thu != (i + tuan) % 7) maCa = (thu >= 4 || _r.Next(100) < 50) ? "CA04" : "CA02";
                    }
                    else if (nv.MaBP == "BP07")
                    {
                        if (thu != (i * 3 + tuan) % 7) maCa = i == 0 ? "CA01" : "CA02";
                    }
                    else if (thu != (i + tuan) % 7)
                    {
                        if (nv.LoaiHinh == TTG && (nv.MaBP == "BP01" || nv.MaBP == "BP06") && thu >= 4 && _r.Next(100) < 35)
                            maCa = "CA04";
                        else
                            maCa = ((i + tuan) % 2 == 0) ? "CA01" : "CA02";
                    }
                    if (maCa == null) continue;

                    if (DaDay(soNguoi, ngay, maCa, ca))
                    {
                        if (maCa == "CA03") continue;
                        maCa = maCa == "CA01" ? "CA02" : "CA01";
                        if (DaDay(soNguoi, ngay, maCa, ca)) continue;
                    }
                    string k2 = LichTuan.Khoa(ngay, maCa);
                    int n;
                    soNguoi[k2] = (soNguoi.TryGetValue(k2, out n) ? n : 0) + 1;
                    ds.Add(new PhanCa { MaNV = nv.MaNV, MaCa = maCa, Ngay = ngay });
                }
            }

            // Cấp mã theo thứ tự ngày → giờ bắt đầu ca → mã nhân viên.
            ds = ds.OrderBy(p => p.Ngay).ThenBy(p => ca[p.MaCa].GioBatDau).ThenBy(p => p.MaNV, StringComparer.Ordinal).ToList();
            foreach (PhanCa pc in ds) pc.MaPC = QuyTac.DinhDangMa("PC", ++so, 6);
            return ds;
        }

        private static bool DaDay(Dictionary<string, int> soNguoi, DateTime ngay, string maCa, Dictionary<string, CaLam> ca)
        {
            int n;
            return soNguoi.TryGetValue(LichTuan.Khoa(ngay, maCa), out n) && n >= ca[maCa].SoNguoiToiDa;
        }

        /// <summary>Sinh chấm công cho mọi ca trước hôm nay và lượt vào ca sáng của hôm nay.</summary>
        private List<ChamCong> TaoChamCong(List<PhanCa> phanCa, Dictionary<string, CaLam> ca, CauHinh cauHinh, DateTime d0)
        {
            var ds = new List<ChamCong>();
            int so = 0;
            foreach (PhanCa pc in phanCa)
            {
                CaLam c = ca[pc.MaCa];
                TimeSpan? vao = null, ra = null;
                TrangThaiChamCong? nghi = null;

                if (pc.Ngay == d0)
                {
                    if (pc.MaCa != "CA01" || _r.Next(100) >= 90) continue;
                    vao = Gio(c.GioBatDau, _r.Next(-12, 10));
                }
                else if (pc.Ngay < d0)
                {
                    double x = _r.NextDouble();
                    bool veSom = false;
                    if (x < 0.84) { vao = Gio(c.GioBatDau, -_r.Next(0, 16)); ra = Gio(c.GioKetThuc, _r.Next(0, 9)); }
                    else if (x < 0.92) { vao = Gio(c.GioBatDau, _r.Next(6, 36)); ra = Gio(c.GioKetThuc, _r.Next(0, 9)); }
                    else if (x < 0.94) { vao = Gio(c.GioBatDau, -_r.Next(0, 11)); ra = Gio(c.GioKetThuc, -_r.Next(10, 61)); veSom = true; }
                    else if (x < 0.945) { vao = Gio(c.GioBatDau, _r.Next(6, 31)); ra = Gio(c.GioKetThuc, -_r.Next(10, 46)); veSom = true; }
                    else if (x < 0.97) nghi = TrangThaiChamCong.NghiCoPhep;
                    else if (x < 0.98) nghi = TrangThaiChamCong.NghiKhongPhep;
                    else { vao = Gio(c.GioBatDau, -_r.Next(0, 11)); ra = Gio(c.GioKetThuc, _r.Next(0, 6)); }

                    if (!nghi.HasValue && !veSom && _r.NextDouble() < 0.12)
                        ra = Gio(c.GioKetThuc, _r.Next(30, 181));
                }
                else continue;

                KetQuaTinhCong kq = QuyTac.TinhCong(c, pc.Ngay, vao, ra, nghi, cauHinh);
                ds.Add(new ChamCong
                {
                    MaCC = QuyTac.DinhDangMa("CC", ++so, 6),
                    MaPC = pc.MaPC,
                    MaNV = pc.MaNV,
                    MaCa = pc.MaCa,
                    Ngay = pc.Ngay,
                    GioVao = vao,
                    GioRa = ra,
                    TrangThai = kq.TrangThai,
                    SoPhutMuon = kq.SoPhutMuon,
                    SoPhutVeSom = kq.SoPhutVeSom,
                    SoGioLam = kq.SoGioLam,
                    SoGioTangCa = kq.SoGioTangCa,
                    GhiChu = nghi == TrangThaiChamCong.NghiCoPhep ? "Có đơn xin nghỉ" : null
                });
            }
            return ds;
        }

        /// <summary>Giờ = mốc + lệch phút, quy về khoảng 00:00–23:59.</summary>
        private static TimeSpan Gio(TimeSpan moc, int lechPhut)
        {
            int phut = ((int)moc.TotalMinutes + lechPhut) % 1440;
            if (phut < 0) phut += 1440;
            return TimeSpan.FromMinutes(phut);
        }

        private BangLuong TaoBangLuong(DateTime thang, int soThangTruoc, List<NhanVien> nhanVien, Dictionary<string, string> tenBoPhan,
                                       List<PhanCa> phanCa, List<ChamCong> chamCong, Dictionary<string, CaLam> ca, CauHinh cauHinh, DateTime d0)
        {
            var pcThang = phanCa.Where(p => p.Ngay.Year == thang.Year && p.Ngay.Month == thang.Month).ToList();
            var ccThang = chamCong.Where(c => c.Ngay.Year == thang.Year && c.Ngay.Month == thang.Month).ToList();
            var coDuLieu = new HashSet<string>(pcThang.Select(p => p.MaNV).Concat(ccThang.Select(c => c.MaNV)));
            var tamUng = new HashSet<string> { "NV006", "NV021" };

            var bl = new BangLuong { Thang = thang.Month, Nam = thang.Year };
            foreach (NhanVien nv in nhanVien.Where(n => coDuLieu.Contains(n.MaNV)))
            {
                List<ChamCong> cua = ccThang.Where(c => c.MaNV == nv.MaNV).ToList();
                bool lamNgayLe = cua.Any(c => c.TrangThai.LaCoMat() && cauHinh.LaNgayLe(c.Ngay));
                decimal thuong = lamNgayLe ? 200000m : 0m;
                decimal khauTru = soThangTruoc == 1 && tamUng.Contains(nv.MaNV) ? 1000000m : 0m;
                var ghiChu = new List<string>();
                if (lamNgayLe) ghiChu.Add("Thưởng làm ngày lễ");
                if (khauTru > 0) ghiChu.Add("Tạm ứng lương");

                ChiTietLuong ct = LuongBUS.TinhChiTiet(nv, tenBoPhan[nv.MaBP], cua, ca, cauHinh, thuong, khauTru,
                                                       ghiChu.Count > 0 ? string.Join("; ", ghiChu) : null);
                ct.Thang = thang.Month;
                ct.Nam = thang.Year;
                bl.ChiTiet.Add(ct);
            }
            bl.ChiTiet = bl.ChiTiet.OrderBy(c => c.TenBoPhan, StringComparer.CurrentCulture).ThenBy(c => c.MaNV, StringComparer.Ordinal).ToList();

            DateTime thangSau = thang.AddMonths(1);
            if (soThangTruoc == 1)
            {
                bl.TrangThai = TrangThaiBangLuong.TamTinh;
                bl.NgayTinh = d0.AddHours(8).AddMinutes(30);
            }
            else
            {
                bl.TrangThai = soThangTruoc == 3 ? TrangThaiBangLuong.DaThanhToan : TrangThaiBangLuong.DaChot;
                bl.NgayTinh = thangSau.AddHours(9);
                bl.NgayChot = thangSau.AddDays(4).AddHours(17);
                bl.NguoiChot = "ketoan";
            }
            return bl;
        }
    }
}
