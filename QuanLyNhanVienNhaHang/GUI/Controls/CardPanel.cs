using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>
    /// Thẻ nội dung nền trắng bo góc, viền 1px. Có thể có thanh tiêu đề (biểu tượng + tiêu đề + chú thích bên phải)
    /// ngăn cách bằng đường kẻ; vùng chứa control con tự chừa phần tiêu đề (dùng Dock bình thường).
    /// </summary>
    [ToolboxItem(true)]
    [DefaultProperty("TieuDe")]
    public class CardPanel : Panel
    {
        private string _tieuDe = "";
        private string _bieuTuongTieuDe = "";
        private string _moTaTieuDe = "";
        private int _boGoc = 12;
        private int _chieuCaoTieuDe = 52;
        private Color _mauVien = Theme.Border;
        private Color _mauBieuTuong = Theme.Primary;

        /// <summary>Khởi tạo thẻ nền trắng, đệm 16px.</summary>
        public CardPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
        }

        /// <summary>Đệm mặc định 16px mỗi cạnh.</summary>
        protected override Padding DefaultPadding
        {
            get { return new Padding(16); }
        }

        /// <summary>Kích thước mặc định 360 × 220.</summary>
        protected override Size DefaultSize
        {
            get { return new Size(360, 220); }
        }

        /// <summary>Tiêu đề thẻ; rỗng = không có thanh tiêu đề.</summary>
        [Category("Giao diện"), DefaultValue(""), Localizable(true), Description("Tiêu đề của thẻ (rỗng = không có thanh tiêu đề).")]
        public string TieuDe
        {
            get { return _tieuDe; }
            set
            {
                _tieuDe = value ?? "";
                PerformLayout();
                Invalidate();
            }
        }

        /// <summary>Biểu tượng Segoe MDL2 Assets đặt trước tiêu đề.</summary>
        [Category("Giao diện"), DefaultValue(""), Description("Ký tự biểu tượng đặt trước tiêu đề.")]
        public string BieuTuongTieuDe
        {
            get { return _bieuTuongTieuDe; }
            set
            {
                _bieuTuongTieuDe = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Chú thích nhỏ căn phải trên thanh tiêu đề (ví dụ "Tháng 11/2026").</summary>
        [Category("Giao diện"), DefaultValue(""), Localizable(true), Description("Chú thích nhỏ căn phải trên thanh tiêu đề.")]
        public string MoTaTieuDe
        {
            get { return _moTaTieuDe; }
            set
            {
                _moTaTieuDe = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Bán kính bo góc (px ở 96 DPI).</summary>
        [Category("Giao diện"), DefaultValue(12)]
        public int BoGoc
        {
            get { return _boGoc; }
            set
            {
                _boGoc = Math.Max(0, value);
                Invalidate();
            }
        }

        /// <summary>Chiều cao thanh tiêu đề (px ở 96 DPI).</summary>
        [Category("Giao diện"), DefaultValue(52)]
        public int ChieuCaoTieuDe
        {
            get { return _chieuCaoTieuDe; }
            set
            {
                _chieuCaoTieuDe = Math.Max(24, value);
                PerformLayout();
                Invalidate();
            }
        }

        /// <summary>Màu viền thẻ.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "226, 232, 240")]
        public Color MauVien
        {
            get { return _mauVien; }
            set
            {
                _mauVien = value;
                Invalidate();
            }
        }

        /// <summary>Màu biểu tượng tiêu đề.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "234, 88, 12")]
        public Color MauBieuTuong
        {
            get { return _mauBieuTuong; }
            set
            {
                _mauBieuTuong = value;
                Invalidate();
            }
        }

        private bool CoTieuDe
        {
            get { return _tieuDe.Length > 0; }
        }

        /// <summary>Vùng hiển thị control con: trừ đệm và thanh tiêu đề.</summary>
        public override Rectangle DisplayRectangle
        {
            get
            {
                Rectangle r = base.DisplayRectangle;
                if (CoTieuDe)
                {
                    int h = Theme.Scale(this, _chieuCaoTieuDe);
                    r.Y += h;
                    r.Height = Math.Max(0, r.Height - h);
                }
                return r;
            }
        }

        protected override void OnParentBackColorChanged(EventArgs e)
        {
            Invalidate();
            base.OnParentBackColorChanged(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.MauNenThuc(Parent));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle khung = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, Theme.Scale(this, _boGoc)))
            {
                using (SolidBrush b = new SolidBrush(BackColor)) g.FillPath(b, p);
                if (_mauVien.A > 0)
                {
                    using (Pen pen = new Pen(_mauVien)) g.DrawPath(pen, p);
                }
            }
            g.SmoothingMode = SmoothingMode.None;
            if (CoTieuDe) VeTieuDe(g);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Toàn bộ nội dung đã vẽ trong OnPaintBackground; vẫn phát sự kiện Paint cho người dùng.
            base.OnPaint(e);
        }

        private void VeTieuDe(Graphics g)
        {
            int h = Theme.Scale(this, _chieuCaoTieuDe);
            int x = Math.Max(Padding.Left, Theme.Scale(this, 16));
            int lePhai = Math.Max(Padding.Right, Theme.Scale(this, 16));

            if (_bieuTuongTieuDe.Length > 0)
            {
                int o = Theme.Scale(this, 28);
                Rectangle ko = new Rectangle(x, (h - o) / 2, o, o);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = Theme.TaoDuongBoGoc(ko, Theme.Scale(this, 7)))
                using (SolidBrush b = new SolidBrush(Theme.TronMau(BackColor.A == 255 ? BackColor : Theme.Surface, _mauBieuTuong, 0.12F)))
                {
                    g.FillPath(b, p);
                }
                g.SmoothingMode = SmoothingMode.None;
                Theme.VeBieuTuong(g, _bieuTuongTieuDe, 10.5F, ko, _mauBieuTuong);
                x += o + Theme.Scale(this, 10);
            }

            int rongMoTa = 0;
            if (_moTaTieuDe.Length > 0)
            {
                rongMoTa = TextRenderer.MeasureText(g, _moTaTieuDe, Theme.FontSmall).Width + Theme.Scale(this, 4);
                Rectangle km = new Rectangle(Width - lePhai - rongMoTa, 0, rongMoTa, h);
                TextRenderer.DrawText(g, _moTaTieuDe, Theme.FontSmall, km, Theme.TextMuted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }

            Rectangle kt = new Rectangle(x, 0, Math.Max(0, Width - x - lePhai - rongMoTa - Theme.Scale(this, 8)), h);
            TextRenderer.DrawText(g, _tieuDe, Theme.FontHeader, kt, Theme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            using (Pen pen = new Pen(Theme.Border)) g.DrawLine(pen, 1, h - 1, Width - 2, h - 1);
        }
    }
}
