using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>Ô vuông bo góc tô chuyển sắc với một biểu tượng ở giữa — logo thương hiệu, biểu tượng tiêu đề hộp thoại.</summary>
    [ToolboxItem(true)]
    [DefaultProperty("BieuTuong")]
    public class LogoBox : Control
    {
        private string _bieuTuong = Theme.Icon.Logo;
        private int _boGoc = 10;
        private Color _mauNen1 = Color.FromArgb(249, 115, 22);
        private Color _mauNen2 = Theme.PrimaryHover;
        private Color _mauBieuTuong = Color.White;
        private float _tyLeBieuTuong = 0.46F;

        /// <summary>Khởi tạo logo 40 × 40 nền cam chuyển sắc, biểu tượng tách cà phê.</summary>
        public LogoBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
        }

        /// <summary>Kích thước mặc định 40 × 40.</summary>
        protected override Size DefaultSize
        {
            get { return new Size(40, 40); }
        }

        /// <summary>Biểu tượng Segoe MDL2 Assets ở giữa.</summary>
        [Category("Giao diện"), DefaultValue("")]
        public string BieuTuong
        {
            get { return _bieuTuong; }
            set { _bieuTuong = value ?? ""; Invalidate(); }
        }

        /// <summary>Bán kính bo góc (px ở 96 DPI).</summary>
        [Category("Giao diện"), DefaultValue(10)]
        public int BoGoc
        {
            get { return _boGoc; }
            set { _boGoc = Math.Max(0, value); Invalidate(); }
        }

        /// <summary>Màu chuyển sắc ở góc trên trái.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "249, 115, 22")]
        public Color MauNen1
        {
            get { return _mauNen1; }
            set { _mauNen1 = value; Invalidate(); }
        }

        /// <summary>Màu chuyển sắc ở góc dưới phải.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "194, 65, 12")]
        public Color MauNen2
        {
            get { return _mauNen2; }
            set { _mauNen2 = value; Invalidate(); }
        }

        /// <summary>Màu biểu tượng.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "White")]
        public Color MauBieuTuong
        {
            get { return _mauBieuTuong; }
            set { _mauBieuTuong = value; Invalidate(); }
        }

        /// <summary>Kích thước biểu tượng so với chiều cao ô (0.2 – 0.9).</summary>
        [Category("Giao diện"), DefaultValue(0.46F)]
        public float TyLeBieuTuong
        {
            get { return _tyLeBieuTuong; }
            set { _tyLeBieuTuong = Math.Max(0.2F, Math.Min(0.9F, value)); Invalidate(); }
        }

        protected override void OnParentBackColorChanged(EventArgs e)
        {
            Invalidate();
            base.OnParentBackColorChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.MauNenThuc(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle khung = new Rectangle(0, 0, Width - 1, Height - 1);
            if (khung.Width < 2 || khung.Height < 2) return;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, Theme.Scale(this, _boGoc)))
            using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), _mauNen1, _mauNen2, 45F))
            {
                g.FillPath(b, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            if (_bieuTuong.Length == 0) return;
            float px = Math.Min(Width, Height) * _tyLeBieuTuong;
            float pt = px * 72F / Math.Max(48F, g.DpiY);
            Theme.VeBieuTuong(g, _bieuTuong, pt, new Rectangle(0, 0, Width, Height), _mauBieuTuong);
        }
    }
}
