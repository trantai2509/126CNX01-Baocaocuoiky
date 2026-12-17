using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>
    /// Thẻ chỉ số KPI: tiêu đề nhỏ, giá trị lớn (tự thu nhỏ chữ nếu quá dài), dòng mô tả,
    /// biểu tượng trong ô vuông bo góc tô màu nhấn nhạt.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultProperty("GiaTri")]
    public class StatCard : Control
    {
        private static readonly float[] CacCoChuGiaTri = { 22F, 20F, 18F, 16F, 14F, 12F };

        private string _tieuDe = "";
        private string _giaTri = "";
        private string _moTa = "";
        private string _bieuTuong = "";
        private Color _mauNhan = Theme.Primary;
        private Color _mauMoTa = Theme.TextMuted;
        private int _boGoc = 12;

        /// <summary>Khởi tạo thẻ KPI trống.</summary>
        public StatCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Theme.Surface;
            ForeColor = Theme.TextPrimary;
        }

        /// <summary>Kích thước mặc định 260 × 112.</summary>
        protected override Size DefaultSize
        {
            get { return new Size(260, 112); }
        }

        /// <summary>Tiêu đề (ví dụ "Tổng nhân viên").</summary>
        [Category("Giao diện"), DefaultValue(""), Localizable(true)]
        public string TieuDe
        {
            get { return _tieuDe; }
            set { _tieuDe = value ?? ""; Invalidate(); }
        }

        /// <summary>Giá trị hiển thị lớn (ví dụ "42" hoặc "125.400.000 đ").</summary>
        [Category("Giao diện"), DefaultValue(""), Localizable(true)]
        public string GiaTri
        {
            get { return _giaTri; }
            set { _giaTri = value ?? ""; Invalidate(); }
        }

        /// <summary>Dòng mô tả nhỏ phía dưới (ví dụ "38 đang làm việc").</summary>
        [Category("Giao diện"), DefaultValue(""), Localizable(true)]
        public string MoTa
        {
            get { return _moTa; }
            set { _moTa = value ?? ""; Invalidate(); }
        }

        /// <summary>Biểu tượng Segoe MDL2 Assets.</summary>
        [Category("Giao diện"), DefaultValue("")]
        public string BieuTuong
        {
            get { return _bieuTuong; }
            set { _bieuTuong = value ?? ""; Invalidate(); }
        }

        /// <summary>Màu nhấn của biểu tượng (nền ô biểu tượng là màu này pha nhạt).</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "234, 88, 12")]
        public Color MauNhan
        {
            get { return _mauNhan; }
            set { _mauNhan = value; Invalidate(); }
        }

        /// <summary>Màu chữ dòng mô tả (mặc định xám mờ; có thể đặt xanh/đỏ để thể hiện xu hướng).</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "148, 163, 184")]
        public Color MauMoTa
        {
            get { return _mauMoTa; }
            set { _mauMoTa = value; Invalidate(); }
        }

        /// <summary>Bán kính bo góc (px ở 96 DPI).</summary>
        [Category("Giao diện"), DefaultValue(12)]
        public int BoGoc
        {
            get { return _boGoc; }
            set { _boGoc = Math.Max(0, value); Invalidate(); }
        }

        protected override void OnParentBackColorChanged(EventArgs e)
        {
            Invalidate();
            base.OnParentBackColorChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.MauNenThuc(Parent));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color nen = BackColor.A == 255 ? BackColor : Theme.Surface;

            Rectangle khung = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, Theme.Scale(this, _boGoc)))
            {
                using (SolidBrush b = new SolidBrush(nen)) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.Border)) g.DrawPath(pen, p);
            }

            int le = Theme.Scale(this, 18);
            int o = Theme.Scale(this, 44);
            int rongChu = Width - 2 * le;
            if (_bieuTuong.Length > 0)
            {
                Rectangle ko = new Rectangle(Width - le - o, le, o, o);
                using (GraphicsPath p = Theme.TaoDuongBoGoc(ko, Theme.Scale(this, 10)))
                using (SolidBrush b = new SolidBrush(Theme.TronMau(nen, _mauNhan, 0.13F)))
                {
                    g.FillPath(b, p);
                }
                g.SmoothingMode = SmoothingMode.None;
                Theme.VeBieuTuong(g, _bieuTuong, 15F, ko, _mauNhan);
                rongChu = Width - 2 * le - o - Theme.Scale(this, 8);
            }
            g.SmoothingMode = SmoothingMode.None;

            TextFormatFlags dong = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
                                   | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

            int y = le - Theme.Scale(this, 2);
            int caoTieuDe = TextRenderer.MeasureText(g, "Ag", Theme.FontBody, Size.Empty, dong).Height;
            TextRenderer.DrawText(g, _tieuDe, Theme.FontBody, new Rectangle(le, y, Math.Max(0, rongChu), caoTieuDe),
                Theme.TextSecondary, dong | TextFormatFlags.Top);
            y += caoTieuDe + Theme.Scale(this, 2);

            Font fGiaTri = ChonFontGiaTri(g, Math.Max(0, rongChu));
            int caoGiaTri = TextRenderer.MeasureText(g, "0", fGiaTri, Size.Empty, dong).Height;
            TextRenderer.DrawText(g, _giaTri, fGiaTri, new Rectangle(le, y, Math.Max(0, rongChu), caoGiaTri),
                ForeColor, dong | TextFormatFlags.Top);

            if (_moTa.Length > 0)
            {
                int caoMoTa = TextRenderer.MeasureText(g, "Ag", Theme.FontSmall, Size.Empty, dong).Height;
                int yMoTa = Math.Max(y + caoGiaTri, Height - le - caoMoTa + Theme.Scale(this, 2));
                TextRenderer.DrawText(g, _moTa, Theme.FontSmall, new Rectangle(le, yMoTa, Math.Max(0, Width - 2 * le), caoMoTa),
                    _mauMoTa, dong | TextFormatFlags.Top);
            }
        }

        private Font ChonFontGiaTri(Graphics g, int rongChoPhep)
        {
            foreach (float co in CacCoChuGiaTri)
            {
                Font f = Theme.LayFont("Segoe UI Semibold", co);
                if (TextRenderer.MeasureText(g, _giaTri, f, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width <= rongChoPhep)
                    return f;
            }
            return Theme.LayFont("Segoe UI Semibold", CacCoChuGiaTri[CacCoChuGiaTri.Length - 1]);
        }
    }
}
