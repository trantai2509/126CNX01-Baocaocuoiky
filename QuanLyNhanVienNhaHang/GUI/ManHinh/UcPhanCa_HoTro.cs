using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Nút viền đỏ cho thao tác nguy hiểm mức nhẹ (ví dụ "Xóa lịch tuần", "Xóa chấm công"):
    /// nền trong suốt, viền và chữ màu đỏ; di chuột → nền đỏ nhạt.
    /// </summary>
    public class NutVienNguyPhanCa : RoundedButton
    {
        private bool _hover;
        private bool _nhan;

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _nhan = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left) _nhan = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _nhan = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(Theme.MauNenThuc(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color nen = !Enabled ? Theme.SurfaceAlt
                : (_nhan ? Theme.TronMau(Theme.DangerSoft, Theme.Danger, 0.15F) : (_hover ? Theme.DangerSoft : Color.Empty));
            Color vien = Enabled ? Theme.Danger : Theme.Border;
            Color chu = Enabled ? (_nhan ? Color.FromArgb(153, 27, 27) : Theme.Danger) : Theme.TextMuted;

            Rectangle khung = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, Theme.Scale(this, BoGoc)))
            {
                if (!nen.IsEmpty)
                {
                    using (SolidBrush b = new SolidBrush(nen)) g.FillPath(b, p);
                }
                using (Pen pen = new Pen(vien, 1F)) g.DrawPath(pen, p);
            }
            if (Focused && ShowFocusCues && Enabled)
            {
                using (GraphicsPath pf = Theme.TaoDuongBoGoc(Rectangle.Inflate(khung, -3, -3), Math.Max(2, Theme.Scale(this, BoGoc) - 3)))
                using (Pen pen = new Pen(Color.FromArgb(150, Theme.Danger), 1.5F))
                {
                    g.DrawPath(pen, pf);
                }
            }
            g.SmoothingMode = SmoothingMode.None;

            string chuoi = Text ?? "";
            string bieuTuong = BieuTuong ?? "";
            Font fIcon = Theme.FontIcon(CoBieuTuong);
            TextFormatFlags kieu = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter
                                   | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            Size coChu = chuoi.Length > 0 ? TextRenderer.MeasureText(g, chuoi, Font, new Size(int.MaxValue, int.MaxValue), kieu) : Size.Empty;
            Size coIcon = bieuTuong.Length > 0
                ? TextRenderer.MeasureText(g, bieuTuong, fIcon, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine)
                : Size.Empty;
            int khoang = bieuTuong.Length > 0 && chuoi.Length > 0 ? Theme.Scale(this, 8) : 0;
            int rongToiDa = Width - 2 * Theme.Scale(this, 12) - coIcon.Width - khoang;
            if (coChu.Width > rongToiDa) coChu.Width = Math.Max(0, rongToiDa);
            int x = (Width - (coIcon.Width + khoang + coChu.Width)) / 2;
            if (bieuTuong.Length > 0)
            {
                TextRenderer.DrawText(g, bieuTuong, fIcon, new Rectangle(x, 0, coIcon.Width, Height), chu,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
                x += coIcon.Width + khoang;
            }
            if (chuoi.Length > 0) TextRenderer.DrawText(g, chuoi, Font, new Rectangle(x, 0, coChu.Width + 1, Height), chu, kieu);
        }
    }

    /// <summary>Các hàm dùng chung cho màn hình Phân ca, Chấm công và hộp thoại phân ca hàng loạt.</summary>
    internal static class HoTroPhanCa
    {
        /// <summary>Một mục của ô chọn lọc: mã (null = tất cả), tên hiển thị và màu chấm tròn (Color.Empty = không vẽ).</summary>
        internal sealed class Muc
        {
            public Muc(string ma, string ten, Color mau)
            {
                Ma = ma;
                Ten = ten ?? "";
                Mau = mau;
            }

            /// <summary>Mã đối tượng (null = "Tất cả").</summary>
            public string Ma { get; private set; }

            /// <summary>Tên hiển thị.</summary>
            public string Ten { get; private set; }

            /// <summary>Màu chấm tròn đứng trước tên.</summary>
            public Color Mau { get; private set; }

            public override string ToString()
            {
                return Ten;
            }
        }

        private static readonly Dictionary<string, Bitmap> _oMau = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Nạp danh sách bộ phận (mục đầu "Tất cả bộ phận"), giữ lựa chọn cũ nếu còn.</summary>
        internal static void NapBoPhan(ComboBox cbo, IEnumerable<BoPhan> ds)
        {
            string cu = MaDangChon(cbo);
            cbo.BeginUpdate();
            try
            {
                cbo.Items.Clear();
                cbo.Items.Add(new Muc(null, "Tất cả bộ phận", Color.Empty));
                if (ds != null)
                {
                    foreach (BoPhan bp in ds) cbo.Items.Add(new Muc(bp.MaBP, bp.TenBoPhan, Color.Empty));
                }
                ChonTheoMa(cbo, cu);
            }
            finally
            {
                cbo.EndUpdate();
            }
        }

        /// <summary>Nạp danh sách ca làm (mục đầu "Tất cả ca"), mỗi ca kèm chấm màu; giữ lựa chọn cũ nếu còn.</summary>
        internal static void NapCa(ComboBox cbo, IEnumerable<CaLam> ds)
        {
            string cu = MaDangChon(cbo);
            cbo.BeginUpdate();
            try
            {
                cbo.Items.Clear();
                cbo.Items.Add(new Muc(null, "Tất cả ca", Color.Empty));
                if (ds != null)
                {
                    foreach (CaLam ca in ds) cbo.Items.Add(new Muc(ca.MaCa, ca.TenCa, Theme.MauTuHex(ca.MauHienThi, Theme.Primary)));
                }
                ChonTheoMa(cbo, cu);
            }
            finally
            {
                cbo.EndUpdate();
            }
        }

        /// <summary>Chọn mục có mã cho trước (không có → mục đầu tiên).</summary>
        internal static void ChonTheoMa(ComboBox cbo, string ma)
        {
            int chon = 0;
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                Muc m = cbo.Items[i] as Muc;
                if (m != null && string.Equals(m.Ma, ma, StringComparison.OrdinalIgnoreCase))
                {
                    chon = i;
                    break;
                }
            }
            if (cbo.Items.Count > 0 && cbo.SelectedIndex != chon) cbo.SelectedIndex = chon;
        }

        /// <summary>Mã của mục đang chọn (null = "Tất cả" hoặc chưa chọn).</summary>
        internal static string MaDangChon(ComboBox cbo)
        {
            Muc m = cbo == null ? null : cbo.SelectedItem as Muc;
            return m == null ? null : m.Ma;
        }

        /// <summary>Vẽ một mục của ComboBox (DrawMode = OwnerDrawFixed): chữ căn giữa dọc, chấm màu nếu có.</summary>
        internal static void VeMucCombo(object sender, DrawItemEventArgs e)
        {
            ComboBox cbo = sender as ComboBox;
            if (cbo == null) return;
            bool laODangChon = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool chon = (e.State & DrawItemState.Selected) == DrawItemState.Selected && !laODangChon;
            Color nen = chon ? Theme.PrimarySoft : (cbo.Enabled ? Theme.Surface : Theme.SurfaceAlt);
            using (SolidBrush b = new SolidBrush(nen)) e.Graphics.FillRectangle(b, e.Bounds);
            if (e.Index < 0 || e.Index >= cbo.Items.Count) return;

            object mucGoc = cbo.Items[e.Index];
            string chu = cbo.GetItemText(mucGoc);
            int x = e.Bounds.X + Theme.Scale(cbo, 6);
            Muc muc = mucGoc as Muc;
            if (muc != null && !muc.Mau.IsEmpty)
            {
                int d = Theme.Scale(cbo, 10);
                Rectangle cham = new Rectangle(x, e.Bounds.Y + (e.Bounds.Height - d) / 2, d, d);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush b = new SolidBrush(muc.Mau)) e.Graphics.FillEllipse(b, cham);
                e.Graphics.SmoothingMode = SmoothingMode.None;
                x = cham.Right + Theme.Scale(cbo, 8);
            }
            Rectangle vung = new Rectangle(x, e.Bounds.Y, Math.Max(0, e.Bounds.Right - x - 2), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, chu, cbo.Font, vung, cbo.Enabled ? Theme.TextPrimary : Theme.TextMuted,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        /// <summary>Tên ngắn của ca để vẽ trong ô lịch: "Ca sáng" → "Sáng".</summary>
        internal static string TenNganCa(string tenCa)
        {
            if (string.IsNullOrWhiteSpace(tenCa)) return "";
            string s = tenCa.Trim();
            if (s.Length > 3 && s.StartsWith("Ca ", StringComparison.OrdinalIgnoreCase)) s = s.Substring(3).Trim();
            if (s.Length == 0) return tenCa.Trim();
            return char.ToUpper(s[0], DinhDang.VanHoa) + s.Substring(1);
        }

        /// <summary>Ô vuông màu 12×12 (bộ nhớ đệm dùng chung, không Dispose) để làm ảnh cho mục menu.</summary>
        internal static Bitmap OMau(string hex)
        {
            string khoa = hex ?? "";
            Bitmap bmp;
            if (_oMau.TryGetValue(khoa, out bmp)) return bmp;
            bmp = new Bitmap(12, 12);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = Theme.TaoDuongBoGoc(new Rectangle(0, 0, 11, 11), 3))
                using (SolidBrush b = new SolidBrush(Theme.MauTuHex(hex, Theme.Primary)))
                {
                    g.FillPath(b, p);
                }
            }
            _oMau[khoa] = bmp;
            return bmp;
        }

        /// <summary>Số tuần theo ISO 8601 (tuần bắt đầu từ thứ Hai).</summary>
        internal static int TuanIso(DateTime ngay)
        {
            DateTime thuNam = QuyTac.DauTuan(ngay).AddDays(3);
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(thuNam, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }

        /// <summary>Khoảng ngày của tuần: "02/11 – 08/11/2026" (khác năm thì ghi đủ năm cả hai đầu).</summary>
        internal static string KhoangTuan(DateTime dauTuan)
        {
            DateTime cuoi = dauTuan.AddDays(6);
            CultureInfo ic = CultureInfo.InvariantCulture;
            return dauTuan.Year == cuoi.Year
                ? dauTuan.ToString("dd/MM", ic) + " – " + cuoi.ToString("dd/MM/yyyy", ic)
                : dauTuan.ToString("dd/MM/yyyy", ic) + " – " + cuoi.ToString("dd/MM/yyyy", ic);
        }

        /// <summary>Cặp màu chip nhạt theo màu của ca (nền pha trắng, chữ đậm hơn màu ca).</summary>
        internal static Theme.ChipColors ChipCa(string hex)
        {
            Color mau = Theme.MauTuHex(hex, Theme.Primary);
            return new Theme.ChipColors(Theme.TronMau(Theme.Surface, mau, 0.16F), Theme.TronMau(mau, Color.Black, 0.25F));
        }

        /// <summary>Cặp màu theo mức lấp đầy định biên "n/max": xanh &lt; 80%, vàng ≥ 80%, đỏ khi đủ hoặc vượt.</summary>
        internal static Theme.ChipColors MauDinhBien(object giaTri)
        {
            string s = giaTri as string;
            if (string.IsNullOrEmpty(s)) return Theme.ChipXam;
            int vach = s.IndexOf('/');
            int n, toiDa;
            if (vach <= 0 || !int.TryParse(s.Substring(0, vach), out n) || !int.TryParse(s.Substring(vach + 1), out toiDa) || toiDa <= 0)
                return Theme.ChipXam;
            if (n >= toiDa) return Theme.ChipNguy;
            if (n * 5 >= toiDa * 4) return Theme.ChipCanhBao;
            return Theme.ChipThanhCong;
        }

        /// <summary>Vẽ chú thích dạng "ô màu + chữ" nối tiếp từ trái sang phải; trả về hoành độ kết thúc.</summary>
        internal static int VeChuThich(Graphics g, Control c, int x, Rectangle vung, Color mau, string chu, bool vien)
        {
            int o = Theme.Scale(c, 12);
            Rectangle r = new Rectangle(x, vung.Y + (vung.Height - o) / 2, o, o);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(r, Theme.Scale(c, 3)))
            {
                if (vien)
                {
                    using (SolidBrush b = new SolidBrush(Theme.Surface)) g.FillPath(b, p);
                    using (Pen pen = new Pen(mau, 2F)) g.DrawPath(pen, p);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(mau)) g.FillPath(b, p);
                }
            }
            g.SmoothingMode = SmoothingMode.None;
            x = r.Right + Theme.Scale(c, 6);
            Size kt = TextRenderer.MeasureText(g, chu, Theme.FontSmall, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, chu, Theme.FontSmall, new Rectangle(x, vung.Y, kt.Width + 2, vung.Height), Theme.TextSecondary,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            return x + kt.Width + Theme.Scale(c, 18);
        }
    }
}
