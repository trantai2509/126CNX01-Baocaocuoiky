using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Lỗi nghiệp vụ — thông điệp tiếng Việt hiển thị trực tiếp cho người dùng.</summary>
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message)
        {
        }
    }

    /// <summary>
    /// Các quy tắc nghiệp vụ viết dưới dạng hàm thuần (không đọc/ghi file),
    /// dùng chung cho mọi lớp BUS và dễ kiểm thử độc lập.
    /// </summary>
    public static class QuyTac
    {
        private static readonly CultureInfo VanHoaVN = CultureInfo.GetCultureInfo("vi-VN");

        private static readonly Regex MauSoDienThoai = new Regex(@"^0[35789][0-9]{8}$");
        private static readonly Regex MauCCCD = new Regex(@"^[0-9]{12}$");
        private static readonly Regex MauEmail = new Regex(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$");
        private static readonly Regex MauHoTen = new Regex(@"^\p{L}+( \p{L}+)*$");
        private static readonly Regex MauMau = new Regex(@"^#[0-9A-Fa-f]{6}$");
        private static readonly Regex KhoangTrang = new Regex(@"\s+");

        // ======================================================================
        //  CA LÀM & CHẤM CÔNG
        // ======================================================================

        /// <summary>Khung thời gian thực của ca trong ngày làm việc (ca qua đêm kết thúc vào ngày hôm sau).</summary>
        public static void LayKhungCa(CaLam ca, DateTime ngay, out DateTime batDau, out DateTime ketThuc)
        {
            batDau = ngay.Date + ca.GioBatDau;
            ketThuc = ngay.Date + ca.GioKetThuc;
            if (ketThuc <= batDau) ketThuc = ketThuc.AddDays(1);
        }

        /// <summary>
        /// Quy đổi giờ vào (HH:mm) thành thời điểm cụ thể gần khung ca nhất:
        /// chỉ cho phép dịch sang ngày hôm sau nếu là ca qua đêm, và chỉ dịch về ngày hôm trước
        /// nếu ca bắt đầu rất sớm (trước 04:00) và giờ vào nằm sát trước nửa đêm.
        /// Tránh bẻ ngược giờ vào tối (23:30) của ca ngày thành đúng giờ hôm trước.
        /// </summary>
        public static DateTime QuyDoiGioVao(DateTime ngay, TimeSpan gio, DateTime batDau, DateTime ketThuc)
        {
            DateTime tot = ngay.Date + gio;
            double kcTot = KhoangCach(tot, batDau, ketThuc);

            if (ketThuc.Date > ngay.Date)
            {
                DateTime homSau = ngay.Date.AddDays(1) + gio;
                double kcSau = KhoangCach(homSau, batDau, ketThuc);
                if (kcSau < kcTot)
                {
                    tot = homSau;
                    kcTot = kcSau;
                }
            }

            if (batDau.TimeOfDay.TotalHours < 4.0)
            {
                DateTime homTruoc = ngay.Date.AddDays(-1) + gio;
                if ((batDau - homTruoc).TotalHours <= 4.0 && KhoangCach(homTruoc, batDau, ketThuc) < kcTot)
                    tot = homTruoc;
            }
            return tot;
        }

        private static double KhoangCach(DateTime t, DateTime batDau, DateTime ketThuc)
        {
            if (t >= batDau && t <= ketThuc) return 0;
            return t < batDau ? (batDau - t).TotalMinutes : (t - ketThuc).TotalMinutes;
        }

        /// <summary>
        /// Tính công cho một ca:
        /// <list type="bullet">
        /// <item>Nghỉ có phép / không phép: chỉ ghi trạng thái, các số liệu = 0.</item>
        /// <item>Số phút muộn = giờ vào − giờ bắt đầu ca (≥ 0). Muộn quá SoPhutChoPhepMuon → Đi muộn.</item>
        /// <item>Số phút về sớm = giờ kết thúc ca − giờ ra (≥ 0). Quá SoPhutChoPhepVeSom → Về sớm.</item>
        /// <item>Số giờ làm = phần giao giữa [giờ vào, giờ ra] và khung ca.</item>
        /// <item>Tăng ca: làm quá giờ kết thúc ca từ SoPhutToiThieuTangCa phút trở lên,
        ///       tính tròn xuống theo bội số 0,5 giờ.</item>
        /// <item>Chưa có giờ ra: trạng thái theo giờ vào, số giờ làm = 0 (ca đang diễn ra).</item>
        /// </list>
        /// </summary>
        public static KetQuaTinhCong TinhCong(CaLam ca, DateTime ngay, TimeSpan? gioVao, TimeSpan? gioRa,
                                              TrangThaiChamCong? trangThaiNghi, CauHinh cauHinh)
        {
            if (ca == null) throw new ArgumentNullException("ca");
            if (cauHinh == null) throw new ArgumentNullException("cauHinh");

            if (trangThaiNghi.HasValue && !trangThaiNghi.Value.LaCoMat())
                return new KetQuaTinhCong { TrangThai = trangThaiNghi.Value };

            if (!gioVao.HasValue)
                throw new BusinessException("Vui lòng nhập giờ vào, hoặc chọn \"Nghỉ có phép\" / \"Nghỉ không phép\".");

            DateTime batDau, ketThuc;
            LayKhungCa(ca, ngay, out batDau, out ketThuc);
            DateTime vao = QuyDoiGioVao(ngay, gioVao.Value, batDau, ketThuc);
            if (vao >= ketThuc)
                throw new BusinessException("Giờ vào " + DinhDang.Gio(gioVao.Value) + " nằm sau khi " + ca.TenCa.ToLower()
                                            + " (" + ca.KhungGio + ") đã kết thúc.");

            var kq = new KetQuaTinhCong
            {
                SoPhutMuon = Math.Max(0, (int)Math.Floor((vao - batDau).TotalMinutes))
            };
            bool diMuon = kq.SoPhutMuon > cauHinh.SoPhutChoPhepMuon;
            bool veSom = false;

            if (gioRa.HasValue)
            {
                // Giờ ra là thời điểm đầu tiên có giờ HH:mm này sau giờ vào.
                DateTime ra = vao.Date + gioRa.Value;
                while (ra <= vao) ra = ra.AddDays(1);
                if ((ra - vao).TotalHours > 16)
                    throw new BusinessException("Khoảng thời gian từ giờ vào đến giờ ra vượt quá 16 giờ — vui lòng kiểm tra lại.");

                kq.SoPhutVeSom = Math.Max(0, (int)Math.Floor((ketThuc - ra).TotalMinutes));
                veSom = kq.SoPhutVeSom > cauHinh.SoPhutChoPhepVeSom;

                DateTime dauLam = vao > batDau ? vao : batDau;
                DateTime cuoiLam = ra < ketThuc ? ra : ketThuc;
                double gioLam = Math.Max(0, (cuoiLam - dauLam).TotalHours);
                kq.SoGioLam = Math.Round((decimal)gioLam, 2, MidpointRounding.AwayFromZero);

                double thoiLuongCaPhut = (ketThuc - batDau).TotalMinutes;
                double phutVuot = kq.SoGioLam < ca.ThoiLuongGio * 0.5m
                    ? Math.Max(0.0, (ra - dauLam).TotalMinutes - thoiLuongCaPhut)
                    : (ra - ketThuc).TotalMinutes;
                if (phutVuot > 0 && phutVuot >= cauHinh.SoPhutToiThieuTangCa)
                    kq.SoGioTangCa = (decimal)(Math.Floor(phutVuot / 30.0) * 0.5);
            }

            if (diMuon && veSom) kq.TrangThai = TrangThaiChamCong.DiMuonVeSom;
            else if (diMuon) kq.TrangThai = TrangThaiChamCong.DiMuon;
            else if (veSom) kq.TrangThai = TrangThaiChamCong.VeSom;
            else kq.TrangThai = TrangThaiChamCong.DungGio;
            return kq;
        }

        /// <summary>Hai ca (kể cả ca qua đêm, khác ngày) có chồng lấn thời gian hay không.</summary>
        public static bool TrungGio(CaLam caA, DateTime ngayA, CaLam caB, DateTime ngayB)
        {
            DateTime a1, a2, b1, b2;
            LayKhungCa(caA, ngayA, out a1, out a2);
            LayKhungCa(caB, ngayB, out b1, out b2);
            return a1 < b2 && b1 < a2;
        }

        /// <summary>Hệ số tăng ca theo ngày: ngày lễ → HeSoTangCaNgayLe; Chủ nhật → HeSoTangCaNgayNghi; còn lại → ngày thường.</summary>
        public static decimal HeSoTangCa(DateTime ngay, CauHinh cauHinh)
        {
            if (cauHinh.LaNgayLe(ngay)) return cauHinh.HeSoTangCaNgayLe;
            if (ngay.DayOfWeek == DayOfWeek.Sunday) return cauHinh.HeSoTangCaNgayNghi;
            return cauHinh.HeSoTangCaNgayThuong;
        }

        // ======================================================================
        //  MÃ ĐỊNH DANH
        // ======================================================================

        /// <summary>Số thứ tự lớn nhất trong các mã có tiền tố cho trước (NV031 → 31). Không có → 0.</summary>
        public static int LaySoLonNhat(IEnumerable<string> dsMa, string tienTo)
        {
            int max = 0;
            foreach (string ma in dsMa)
            {
                if (ma == null || !ma.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase)) continue;
                int so;
                if (int.TryParse(ma.Substring(tienTo.Length), NumberStyles.None, CultureInfo.InvariantCulture, out so) && so > max)
                    max = so;
            }
            return max;
        }

        /// <summary>("NV", 7, 3) → "NV007".</summary>
        public static string DinhDangMa(string tienTo, int so, int soChuSo)
        {
            return tienTo + so.ToString(new string('0', soChuSo), CultureInfo.InvariantCulture);
        }

        /// <summary>Mã kế tiếp: ["NV001","NV031"], "NV", 3 → "NV032".</summary>
        public static string TaoMaTiepTheo(IEnumerable<string> dsMa, string tienTo, int soChuSo)
        {
            return DinhDangMa(tienTo, LaySoLonNhat(dsMa, tienTo) + 1, soChuSo);
        }

        // ======================================================================
        //  CHUỖI & KIỂM TRA DỮ LIỆU
        // ======================================================================

        /// <summary>Bỏ dấu tiếng Việt + chữ thường + gộp khoảng trắng: "Nguyễn  Văn Ân" → "nguyen van an".</summary>
        public static string BoDau(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            string d = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            }
            string kq = sb.ToString().Normalize(NormalizationForm.FormC).Replace('đ', 'd').Replace('Đ', 'D');
            return KhoangTrang.Replace(kq, " ").Trim().ToLowerInvariant();
        }

        /// <summary>Chuẩn hóa họ tên: dạng Unicode dựng sẵn (NFC), gộp khoảng trắng, viết hoa chữ cái đầu mỗi từ.</summary>
        public static string ChuanHoaHoTen(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            string t = KhoangTrang.Replace(s.Normalize(NormalizationForm.FormC), " ").Trim();
            return VanHoaVN.TextInfo.ToTitleCase(t.ToLower(VanHoaVN));
        }

        /// <summary>Cắt khoảng trắng thừa; chuỗi rỗng → null.</summary>
        public static string ChuanHoaChuoi(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            return KhoangTrang.Replace(s.Normalize(NormalizationForm.FormC), " ").Trim();
        }

        public static bool LaSoDienThoaiHopLe(string s)
        {
            return s != null && MauSoDienThoai.IsMatch(s);
        }

        public static bool LaCCCDHopLe(string s)
        {
            return s != null && MauCCCD.IsMatch(s);
        }

        public static bool LaEmailHopLe(string s)
        {
            return s != null && s.Length <= 100 && MauEmail.IsMatch(s);
        }

        /// <summary>Họ tên 2–50 ký tự, chỉ gồm chữ cái (có dấu) và khoảng trắng đơn.</summary>
        public static bool LaHoTenHopLe(string s)
        {
            return s != null && s.Length >= 2 && s.Length <= 50 && MauHoTen.IsMatch(s);
        }

        public static bool LaMauHopLe(string s)
        {
            return s != null && MauMau.IsMatch(s);
        }

        // ======================================================================
        //  TIỀN & NGÀY THÁNG
        // ======================================================================

        /// <summary>Làm tròn tới đồng (0,5 làm tròn lên).</summary>
        public static decimal LamTronTien(decimal soTien)
        {
            return Math.Round(soTien, 0, MidpointRounding.AwayFromZero);
        }

        /// <summary>Thứ Hai của tuần chứa ngày.</summary>
        public static DateTime DauTuan(DateTime ngay)
        {
            int lech = ((int)ngay.DayOfWeek + 6) % 7;
            return ngay.Date.AddDays(-lech);
        }

        public static DateTime DauThang(int thang, int nam)
        {
            return new DateTime(nam, thang, 1);
        }

        public static DateTime CuoiThang(int thang, int nam)
        {
            return new DateTime(nam, thang, DateTime.DaysInMonth(nam, thang));
        }

        /// <summary>Tháng liền trước: (1, 2026) → (12, 2025).</summary>
        public static void ThangTruoc(int thang, int nam, out int thangTruoc, out int namTruoc)
        {
            thangTruoc = thang == 1 ? 12 : thang - 1;
            namTruoc = thang == 1 ? nam - 1 : nam;
        }
    }
}
