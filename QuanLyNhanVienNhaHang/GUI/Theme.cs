using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Hệ thống thiết kế (design system) dùng chung cho toàn bộ giao diện: bảng màu, phông chữ,
    /// mã ký tự biểu tượng (phông Segoe MDL2 Assets) và các hàm vẽ tiện ích
    /// (bo góc, trộn màu, màu nhãn trạng thái, avatar chữ cái đầu, co giãn theo DPI).
    /// </summary>
    public static class Theme
    {
        // Bộ nhớ đệm phông chữ (khai báo đầu tiên vì các trường tĩnh khởi tạo theo thứ tự).
        private static readonly Dictionary<string, Font> _boNhoFont = new Dictionary<string, Font>();

        #region Bảng màu

        /// <summary>Màu thương hiệu (cam) — #EA580C.</summary>
        public static readonly Color Primary = Color.FromArgb(234, 88, 12);

        /// <summary>Màu thương hiệu khi rê chuột — #C2410C.</summary>
        public static readonly Color PrimaryHover = Color.FromArgb(194, 65, 12);

        /// <summary>Màu thương hiệu khi nhấn — #9A3412.</summary>
        public static readonly Color PrimaryPressed = Color.FromArgb(154, 52, 18);

        /// <summary>Nền cam rất nhạt (dòng đang chọn, nền nhấn nhẹ) — #FFF7ED.</summary>
        public static readonly Color PrimarySoft = Color.FromArgb(255, 247, 237);

        /// <summary>Nền cam nhạt cho nhãn/chip — #FFEDD5.</summary>
        public static readonly Color PrimaryTint = Color.FromArgb(255, 237, 213);

        /// <summary>Cam sáng dùng trên nền tối (biểu tượng menu đang chọn) — #FB923C.</summary>
        public static readonly Color PrimaryLight = Color.FromArgb(251, 146, 60);

        /// <summary>Nền thanh menu bên trái — #0F172A.</summary>
        public static readonly Color Sidebar = Color.FromArgb(15, 23, 42);

        /// <summary>Nền mục menu khi rê chuột — #1E293B.</summary>
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);

        /// <summary>Nền mục menu đang chọn (cam pha trên nền tối).</summary>
        public static readonly Color SidebarActive = Color.FromArgb(46, 32, 36);

        /// <summary>Chữ trên thanh menu — #94A3B8.</summary>
        public static readonly Color SidebarText = Color.FromArgb(148, 163, 184);

        /// <summary>Chữ tiêu đề nhóm trên thanh menu — #64748B.</summary>
        public static readonly Color SidebarCaption = Color.FromArgb(100, 116, 139);

        /// <summary>Nền vùng nội dung — #F1F5F9.</summary>
        public static readonly Color Background = Color.FromArgb(241, 245, 249);

        /// <summary>Nền thẻ, bảng, hộp thoại — #FFFFFF.</summary>
        public static readonly Color Surface = Color.FromArgb(255, 255, 255);

        /// <summary>Nền phụ (tiêu đề bảng, chân hộp thoại) — #F8FAFC.</summary>
        public static readonly Color SurfaceAlt = Color.FromArgb(248, 250, 252);

        /// <summary>Viền mảnh — #E2E8F0.</summary>
        public static readonly Color Border = Color.FromArgb(226, 232, 240);

        /// <summary>Viền đậm hơn cho ô nhập, nút phụ — #CBD5E1.</summary>
        public static readonly Color BorderStrong = Color.FromArgb(203, 213, 225);

        /// <summary>Chữ chính — #0F172A.</summary>
        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);

        /// <summary>Chữ phụ — #475569.</summary>
        public static readonly Color TextSecondary = Color.FromArgb(71, 85, 105);

        /// <summary>Chữ mờ (gợi ý, chú thích) — #94A3B8.</summary>
        public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);

        /// <summary>Thành công — #16A34A.</summary>
        public static readonly Color Success = Color.FromArgb(22, 163, 74);

        /// <summary>Nền thành công — #DCFCE7.</summary>
        public static readonly Color SuccessSoft = Color.FromArgb(220, 252, 231);

        /// <summary>Cảnh báo — #D97706.</summary>
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);

        /// <summary>Nền cảnh báo — #FEF3C7.</summary>
        public static readonly Color WarningSoft = Color.FromArgb(254, 243, 199);

        /// <summary>Nguy hiểm / lỗi — #DC2626.</summary>
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);

        /// <summary>Nền nguy hiểm — #FEE2E2.</summary>
        public static readonly Color DangerSoft = Color.FromArgb(254, 226, 226);

        /// <summary>Thông tin — #2563EB.</summary>
        public static readonly Color Info = Color.FromArgb(37, 99, 235);

        /// <summary>Nền thông tin — #DBEAFE.</summary>
        public static readonly Color InfoSoft = Color.FromArgb(219, 234, 254);

        /// <summary>Tím — #7C3AED.</summary>
        public static readonly Color Violet = Color.FromArgb(124, 58, 237);

        /// <summary>Nền tím — #EDE9FE.</summary>
        public static readonly Color VioletSoft = Color.FromArgb(237, 233, 254);

        /// <summary>Bảng màu chuỗi dữ liệu biểu đồ (theo thứ tự ưu tiên).</summary>
        public static readonly Color[] BangMauBieuDo =
        {
            Color.FromArgb(234, 88, 12), Color.FromArgb(37, 99, 235), Color.FromArgb(22, 163, 74),
            Color.FromArgb(124, 58, 237), Color.FromArgb(219, 39, 119), Color.FromArgb(8, 145, 178),
            Color.FromArgb(202, 138, 4), Color.FromArgb(71, 85, 105)
        };

        #endregion

        #region Phông chữ

        /// <summary>Tên phông biểu tượng của Windows 10/11.</summary>
        public const string TenFontBieuTuong = "Segoe MDL2 Assets";

        /// <summary>Chữ thường: Segoe UI 10.</summary>
        public static readonly Font FontBody = new Font("Segoe UI", 10F);

        /// <summary>Chữ đậm vừa: Segoe UI Semibold 10 (nút, nhãn quan trọng).</summary>
        public static readonly Font FontBodyBold = new Font("Segoe UI Semibold", 10F);

        /// <summary>Chữ nhỏ: Segoe UI 9 (chú thích, thanh trạng thái).</summary>
        public static readonly Font FontSmall = new Font("Segoe UI", 9F);

        /// <summary>Chữ nhỏ đậm vừa: Segoe UI Semibold 9 (nhãn trạng thái dạng viên thuốc).</summary>
        public static readonly Font FontSmallBold = new Font("Segoe UI Semibold", 9F);

        /// <summary>Tiêu đề khối/thẻ: Segoe UI Semibold 12.</summary>
        public static readonly Font FontHeader = new Font("Segoe UI Semibold", 12F);

        /// <summary>Tiêu đề trang: Segoe UI Semibold 18.</summary>
        public static readonly Font FontTitle = new Font("Segoe UI Semibold", 18F);

        /// <summary>Số liệu KPI: Segoe UI Semibold 22.</summary>
        public static readonly Font FontKpi = new Font("Segoe UI Semibold", 22F);

        /// <summary>Phông biểu tượng Segoe MDL2 Assets với cỡ chữ (point) cho trước — có bộ nhớ đệm, không cần Dispose.</summary>
        public static Font FontIcon(float coChu)
        {
            return LayFont(TenFontBieuTuong, coChu, FontStyle.Regular, GraphicsUnit.Point);
        }

        /// <summary>Lấy phông chữ dùng chung (có bộ nhớ đệm, không được Dispose phông trả về).</summary>
        public static Font LayFont(string tenFont, float coChu, FontStyle kieu = FontStyle.Regular, GraphicsUnit donVi = GraphicsUnit.Point)
        {
            if (coChu < 1F) coChu = 1F;
            string khoa = tenFont + "|" + coChu.ToString("0.###", CultureInfo.InvariantCulture) + "|" + (int)kieu + "|" + (int)donVi;
            lock (_boNhoFont)
            {
                Font f;
                if (!_boNhoFont.TryGetValue(khoa, out f))
                {
                    f = new Font(tenFont, coChu, kieu, donVi);
                    _boNhoFont[khoa] = f;
                }
                return f;
            }
        }

        #endregion

        #region Biểu tượng

        /// <summary>
        /// Mã ký tự biểu tượng trong phông Segoe MDL2 Assets — dùng với <see cref="FontIcon"/>
        /// hoặc thuộc tính BieuTuong của các control tùy biến.
        /// </summary>
        public static class Icon
        {
            /// <summary>Trang chủ / Tổng quan.</summary>
            public const string Home = "";
            /// <summary>Nhân viên (nhóm người).</summary>
            public const string NhanVien = "";
            /// <summary>Bộ phận.</summary>
            public const string BoPhan = "";
            /// <summary>Ca làm (đồng hồ).</summary>
            public const string CaLam = "";
            /// <summary>Phân ca (lịch).</summary>
            public const string PhanCa = "";
            /// <summary>Chấm công.</summary>
            public const string ChamCong = "";
            /// <summary>Lương (thẻ thanh toán).</summary>
            public const string Luong = "";
            /// <summary>Thống kê.</summary>
            public const string ThongKe = "";
            /// <summary>Công cụ XML (mã nguồn).</summary>
            public const string Xml = "";
            /// <summary>Cài đặt.</summary>
            public const string CaiDat = "";
            /// <summary>Đăng xuất.</summary>
            public const string DangXuat = "";
            /// <summary>Thêm.</summary>
            public const string Them = "";
            /// <summary>Sửa.</summary>
            public const string Sua = "";
            /// <summary>Xóa.</summary>
            public const string Xoa = "";
            /// <summary>Lưu.</summary>
            public const string Luu = "";
            /// <summary>Làm mới.</summary>
            public const string LamMoi = "";
            /// <summary>Tìm kiếm.</summary>
            public const string TimKiem = "";
            /// <summary>In.</summary>
            public const string In = "";
            /// <summary>Xuất file.</summary>
            public const string Xuat = "";
            /// <summary>Báo cáo.</summary>
            public const string BaoCao = "";
            /// <summary>Lọc.</summary>
            public const string Loc = "";
            /// <summary>Khóa (ổ khóa).</summary>
            public const string Khoa = "";
            /// <summary>Xem (con mắt).</summary>
            public const string Xem = "";
            /// <summary>Sao chép.</summary>
            public const string SaoChep = "";
            /// <summary>Thông tin (chữ i).</summary>
            public const string ThongTin = "";
            /// <summary>Cảnh báo (tam giác).</summary>
            public const string CanhBao = "";
            /// <summary>Dấu tích (đúng / hoàn tất).</summary>
            public const string Dung = "";
            /// <summary>Dấu X (hủy / lỗi).</summary>
            public const string Huy = "";
            /// <summary>Lịch giờ.</summary>
            public const string LichGio = "";
            /// <summary>Người dùng.</summary>
            public const string NguoiDung = "";
            /// <summary>Chìa khóa (mật khẩu).</summary>
            public const string ChiaKhoa = "";
            /// <summary>Thư mục.</summary>
            public const string ThuMuc = "";
            /// <summary>Tải xuống.</summary>
            public const string TaiXuong = "";
            /// <summary>Tải lên.</summary>
            public const string TaiLen = "";
            /// <summary>Lịch sử.</summary>
            public const string LichSu = "";
            /// <summary>Logo nhà hàng (tách cà phê).</summary>
            public const string Logo = "";
            /// <summary>Danh sách.</summary>
            public const string DanhSach = "";
            /// <summary>Biểu đồ.</summary>
            public const string BieuDo = "";
            /// <summary>Quả địa cầu (mở bằng trình duyệt).</summary>
            public const string TrinhDuyet = "";
            /// <summary>Dấu X mảnh dùng cho nút đóng cửa sổ.</summary>
            public const string DongCuaSo = "";
            /// <summary>Mũi tên phải (chevron).</summary>
            public const string MuiTenPhai = "";
            /// <summary>Dấu hỏi (hộp thoại xác nhận).</summary>
            public const string CauHoi = "";
        }

        #endregion

        #region Nhãn trạng thái (chip)

        /// <summary>Cặp màu của một nhãn trạng thái dạng viên thuốc: nền và chữ.</summary>
        public struct ChipColors
        {
            /// <summary>Màu nền viên thuốc.</summary>
            public Color Nen;

            /// <summary>Màu chữ.</summary>
            public Color Chu;

            /// <summary>Tạo cặp màu nền/chữ.</summary>
            public ChipColors(Color nen, Color chu)
            {
                Nen = nen;
                Chu = chu;
            }
        }

        /// <summary>Chip xanh lá (tích cực: đang làm, đúng giờ, đã thanh toán).</summary>
        public static ChipColors ChipThanhCong { get { return new ChipColors(SuccessSoft, Color.FromArgb(21, 128, 61)); } }

        /// <summary>Chip vàng cam (chú ý: tạm nghỉ, đi muộn, tạm tính).</summary>
        public static ChipColors ChipCanhBao { get { return new ChipColors(WarningSoft, Color.FromArgb(180, 83, 9)); } }

        /// <summary>Chip đỏ (tiêu cực: nghỉ không phép, đã khóa).</summary>
        public static ChipColors ChipNguy { get { return new ChipColors(DangerSoft, Color.FromArgb(185, 28, 28)); } }

        /// <summary>Chip xanh dương (thông tin: nghỉ có phép, đã chốt).</summary>
        public static ChipColors ChipThongTin { get { return new ChipColors(InfoSoft, Color.FromArgb(29, 78, 216)); } }

        /// <summary>Chip tím.</summary>
        public static ChipColors ChipTim { get { return new ChipColors(VioletSoft, Color.FromArgb(109, 40, 217)); } }

        /// <summary>Chip cam thương hiệu.</summary>
        public static ChipColors ChipCam { get { return new ChipColors(PrimaryTint, PrimaryHover); } }

        /// <summary>Chip xám trung tính (chưa có dữ liệu, đã nghỉ việc).</summary>
        public static ChipColors ChipXam { get { return new ChipColors(Color.FromArgb(233, 238, 244), TextSecondary); } }

        /// <summary>Màu nhãn trạng thái nhân viên: Đang làm (xanh), Tạm nghỉ (vàng), Đã nghỉ việc (xám).</summary>
        public static ChipColors MauTrangThai(TrangThaiNhanVien trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiNhanVien.DangLam: return ChipThanhCong;
                case TrangThaiNhanVien.TamNghi: return ChipCanhBao;
                default: return ChipXam;
            }
        }

        /// <summary>
        /// Màu nhãn trạng thái chấm công: null = xám "Chưa chấm công"; Đúng giờ (xanh), Đi muộn (vàng),
        /// Về sớm (tím), Muộn &amp; về sớm (cam), Nghỉ có phép (xanh dương), Nghỉ không phép (đỏ).
        /// </summary>
        public static ChipColors MauTrangThai(TrangThaiChamCong? trangThai)
        {
            if (!trangThai.HasValue) return ChipXam;
            switch (trangThai.Value)
            {
                case TrangThaiChamCong.DungGio: return ChipThanhCong;
                case TrangThaiChamCong.DiMuon: return ChipCanhBao;
                case TrangThaiChamCong.VeSom: return ChipTim;
                case TrangThaiChamCong.DiMuonVeSom: return ChipCam;
                case TrangThaiChamCong.NghiCoPhep: return ChipThongTin;
                default: return ChipNguy;
            }
        }

        /// <summary>Màu nhãn trạng thái bảng lương: Tạm tính (vàng), Đã chốt (xanh dương), Đã thanh toán (xanh lá).</summary>
        public static ChipColors MauTrangThai(TrangThaiBangLuong trangThai)
        {
            switch (trangThai)
            {
                case TrangThaiBangLuong.TamTinh: return ChipCanhBao;
                case TrangThaiBangLuong.DaChot: return ChipThongTin;
                default: return ChipThanhCong;
            }
        }

        /// <summary>Màu nhãn vai trò: Quản trị (cam), Quản lý (xanh dương), Kế toán (tím).</summary>
        public static ChipColors MauTrangThai(VaiTro vaiTro)
        {
            switch (vaiTro)
            {
                case VaiTro.QuanTri: return ChipCam;
                case VaiTro.QuanLy: return ChipThongTin;
                default: return ChipTim;
            }
        }

        /// <summary>Chữ hiển thị trạng thái chấm công; null = "Chưa chấm công".</summary>
        public static string TenTrangThai(TrangThaiChamCong? trangThai)
        {
            return trangThai.HasValue ? trangThai.Value.Ten() : "Chưa chấm công";
        }

        /// <summary>
        /// Màu chip cho một giá trị bất kỳ: enum trạng thái/vai trò (đã đóng hộp), bool,
        /// hoặc chuỗi tên hiển thị tiếng Việt ("Đang làm", "Đi muộn", "Đã chốt", "Hoạt động"...).
        /// Dùng trực tiếp làm tham số của <see cref="GridHelper.ChipCot"/>.
        /// </summary>
        public static ChipColors MauChip(object giaTri)
        {
            if (giaTri == null || giaTri is DBNull) return ChipXam;
            if (giaTri is TrangThaiNhanVien) return MauTrangThai((TrangThaiNhanVien)giaTri);
            if (giaTri is TrangThaiChamCong) return MauTrangThai((TrangThaiChamCong?)(TrangThaiChamCong)giaTri);
            if (giaTri is TrangThaiBangLuong) return MauTrangThai((TrangThaiBangLuong)giaTri);
            if (giaTri is VaiTro) return MauTrangThai((VaiTro)giaTri);
            if (giaTri is bool) return (bool)giaTri ? ChipThanhCong : ChipXam;
            string s = giaTri as string;
            if (s != null)
            {
                ChipColors c;
                if (TimMauTheoTen(s.Trim(), out c)) return c;
            }
            return ChipXam;
        }

        private static bool TimMauTheoTen(string ten, out ChipColors mau)
        {
            foreach (TrangThaiNhanVien t in Enum.GetValues(typeof(TrangThaiNhanVien)))
            {
                if (string.Equals(t.Ten(), ten, StringComparison.OrdinalIgnoreCase)) { mau = MauTrangThai(t); return true; }
            }
            foreach (TrangThaiChamCong t in Enum.GetValues(typeof(TrangThaiChamCong)))
            {
                if (string.Equals(t.Ten(), ten, StringComparison.OrdinalIgnoreCase)) { mau = MauTrangThai(t); return true; }
            }
            foreach (TrangThaiBangLuong t in Enum.GetValues(typeof(TrangThaiBangLuong)))
            {
                if (string.Equals(t.Ten(), ten, StringComparison.OrdinalIgnoreCase)) { mau = MauTrangThai(t); return true; }
            }
            foreach (VaiTro v in Enum.GetValues(typeof(VaiTro)))
            {
                if (string.Equals(v.Ten(), ten, StringComparison.OrdinalIgnoreCase)) { mau = MauTrangThai(v); return true; }
            }
            if (string.Equals(ten, "Hoạt động", StringComparison.OrdinalIgnoreCase)) { mau = ChipThanhCong; return true; }
            if (string.Equals(ten, "Đã khóa", StringComparison.OrdinalIgnoreCase)) { mau = ChipNguy; return true; }
            mau = ChipXam;
            return string.Equals(ten, "Chưa chấm công", StringComparison.OrdinalIgnoreCase);
        }

        #endregion

        #region Tiện ích màu và hình

        /// <summary>Đọc màu từ chuỗi "#RRGGBB", "#AARRGGBB" hoặc "#RGB"; trả về <paramref name="macDinh"/> nếu sai định dạng.</summary>
        public static Color MauTuHex(string hex, Color macDinh)
        {
            if (string.IsNullOrWhiteSpace(hex)) return macDinh;
            string s = hex.Trim().TrimStart('#');
            if (s.Length == 3) s = new string(new[] { s[0], s[0], s[1], s[1], s[2], s[2] });
            uint v;
            if (!uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v)) return macDinh;
            if (s.Length == 6) return Color.FromArgb(255, (int)((v >> 16) & 0xFF), (int)((v >> 8) & 0xFF), (int)(v & 0xFF));
            if (s.Length == 8) return Color.FromArgb((int)((v >> 24) & 0xFF), (int)((v >> 16) & 0xFF), (int)((v >> 8) & 0xFF), (int)(v & 0xFF));
            return macDinh;
        }

        /// <summary>Trộn hai màu theo tỷ lệ (0 = màu a, 1 = màu b).</summary>
        public static Color TronMau(Color a, Color b, float tyLe)
        {
            if (tyLe < 0F) tyLe = 0F;
            if (tyLe > 1F) tyLe = 1F;
            return Color.FromArgb(
                (int)Math.Round(a.A + (b.A - a.A) * tyLe),
                (int)Math.Round(a.R + (b.R - a.R) * tyLe),
                (int)Math.Round(a.G + (b.G - a.G) * tyLe),
                (int)Math.Round(a.B + (b.B - a.B) * tyLe));
        }

        /// <summary>Màu nền thực (không trong suốt) phía sau control: dò lên các control cha.</summary>
        public static Color MauNenThuc(Control control)
        {
            Control c = control;
            while (c != null)
            {
                if (c.BackColor.A == 255) return c.BackColor;
                c = c.Parent;
            }
            return Background;
        }

        /// <summary>Tạo đường viền hình chữ nhật bo góc (dùng để tô/vẽ khử răng cưa). Người gọi phải Dispose.</summary>
        public static GraphicsPath TaoDuongBoGoc(Rectangle khung, int banKinh)
        {
            return TaoDuongBoGoc(new RectangleF(khung.X, khung.Y, khung.Width, khung.Height), (float)banKinh);
        }

        /// <summary>Tạo đường viền hình chữ nhật bo góc với tọa độ thực. Người gọi phải Dispose.</summary>
        public static GraphicsPath TaoDuongBoGoc(RectangleF khung, float banKinh)
        {
            GraphicsPath p = new GraphicsPath();
            if (khung.Width <= 0 || khung.Height <= 0)
            {
                p.AddRectangle(new RectangleF(khung.X, khung.Y, Math.Max(1F, khung.Width), Math.Max(1F, khung.Height)));
                return p;
            }
            float d = Math.Min(banKinh * 2F, Math.Min(khung.Width, khung.Height));
            if (d < 1F)
            {
                p.AddRectangle(khung);
                return p;
            }
            p.AddArc(khung.X, khung.Y, d, d, 180, 90);
            p.AddArc(khung.Right - d, khung.Y, d, d, 270, 90);
            p.AddArc(khung.Right - d, khung.Bottom - d, d, d, 0, 90);
            p.AddArc(khung.X, khung.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        /// <summary>Bật khử răng cưa cho hình và chữ.</summary>
        public static void ThietLapDoHoa(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        }

        /// <summary>Vẽ một biểu tượng Segoe MDL2 Assets căn giữa trong khung.</summary>
        public static void VeBieuTuong(Graphics g, string bieuTuong, float coChu, Rectangle khung, Color mau)
        {
            if (string.IsNullOrEmpty(bieuTuong)) return;
            TextRenderer.DrawText(g, bieuTuong, FontIcon(coChu), khung, mau,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        #endregion

        #region Avatar

        /// <summary>Chữ cái đầu của họ tên (chữ đầu của từ đầu và từ cuối): "Nguyễn Văn An" → "NA".</summary>
        public static string LayChuCaiDau(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "?";
            string[] tu = hoTen.Normalize(NormalizationForm.FormC).Trim()
                .Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            CultureInfo vi = DinhDang.VanHoa;
            if (tu.Length == 1) return tu[0].Substring(0, 1).ToUpper(vi);
            return (tu[0].Substring(0, 1) + tu[tu.Length - 1].Substring(0, 1)).ToUpper(vi);
        }

        /// <summary>Màu nền avatar cố định theo họ tên (lấy từ bảng màu biểu đồ).</summary>
        public static Color MauAvatar(string hoTen)
        {
            int tong = 0;
            if (!string.IsNullOrEmpty(hoTen))
            {
                foreach (char ch in hoTen) tong = (tong * 31 + ch) & 0x7FFFFFFF;
            }
            return BangMauBieuDo[tong % BangMauBieuDo.Length];
        }

        /// <summary>Vẽ chữ cái đầu căn giữa trong khung (dùng cho avatar tròn).</summary>
        public static void VeChuCaiDau(Graphics g, RectangleF khung, string hoTen, Color mauChu)
        {
            string s = LayChuCaiDau(hoTen);
            float px = Math.Max(6F, khung.Height * (s.Length > 1 ? 0.36F : 0.42F));
            Font f = LayFont("Segoe UI Semibold", px, FontStyle.Regular, GraphicsUnit.Pixel);
            TextRenderingHint cu = g.TextRenderingHint;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (StringFormat sf = new StringFormat(StringFormat.GenericTypographic))
            using (SolidBrush b = new SolidBrush(mauChu))
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                sf.FormatFlags |= StringFormatFlags.NoWrap;
                RectangleF r = new RectangleF(khung.X, khung.Y + khung.Height * 0.02F, khung.Width, khung.Height);
                g.DrawString(s, f, b, r, sf);
            }
            g.TextRenderingHint = cu;
        }

        /// <summary>Tạo ảnh avatar tròn với chữ cái đầu của họ tên. <paramref name="mauNen"/> = Color.Empty để tự chọn màu.</summary>
        public static Bitmap TaoAvatar(string hoTen, int size, Color mauNen)
        {
            if (size < 8) size = 8;
            if (mauNen.IsEmpty) mauNen = MauAvatar(hoTen);
            Bitmap bmp = new Bitmap(size, size, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                using (SolidBrush b = new SolidBrush(mauNen)) g.FillEllipse(b, 0, 0, size, size);
                VeChuCaiDau(g, new RectangleF(0, 0, size, size), hoTen, Color.White);
            }
            return bmp;
        }

        #endregion

        #region DPI

        /// <summary>Hệ số co giãn theo DPI của control (1.0 ở 96 DPI).</summary>
        public static float HeSoDpi(Control control)
        {
            int dpi = 96;
            if (control != null)
            {
                try { dpi = control.DeviceDpi; }
                catch { dpi = 96; }
            }
            return dpi <= 0 ? 1F : dpi / 96F;
        }

        /// <summary>Quy đổi số điểm ảnh thiết kế (ở 96 DPI) sang điểm ảnh thực theo DPI của control.</summary>
        public static int Scale(Control control, int px)
        {
            return (int)Math.Round(px * HeSoDpi(control));
        }

        /// <summary>Quy đổi số điểm ảnh thiết kế (số thực) theo DPI của control.</summary>
        public static float Scale(Control control, float px)
        {
            return px * HeSoDpi(control);
        }

        #endregion
    }
}
