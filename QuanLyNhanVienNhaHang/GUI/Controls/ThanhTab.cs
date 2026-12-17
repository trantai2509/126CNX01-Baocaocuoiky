using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>
    /// Thanh chọn dạng phân đoạn (segmented tabs): các mục nằm trong một khung bo góc,
    /// mục đang chọn là viên trắng nổi. Đổi mục bằng chuột hoặc phím mũi tên trái/phải.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("ChiSoChonThayDoi")]
    [DefaultProperty("CacMuc")]
    public class ThanhTab : Control
    {
        private string[] _cacMuc = new string[0];
        private int _chiSoChon;
        private int _chiSoHover = -1;
        private bool _chiaDeu;
        private int _boGoc = 8;

        /// <summary>Phát sinh khi mục được chọn thay đổi.</summary>
        [Category("Hành vi")]
        public event EventHandler ChiSoChonThayDoi;

        /// <summary>Khởi tạo thanh tab trống.</summary>
        public ThanhTab()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.SupportsTransparentBackColor, true);
            Font = Theme.FontBody;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        /// <summary>Kích thước mặc định 360 × 40.</summary>
        protected override Size DefaultSize
        {
            get { return new Size(360, 40); }
        }

        /// <summary>Danh sách tên các mục.</summary>
        [Category("Dữ liệu"), Localizable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Description("Tên các mục (mỗi dòng một mục).")]
        public string[] CacMuc
        {
            get { return _cacMuc; }
            set
            {
                _cacMuc = value ?? new string[0];
                if (_chiSoChon >= _cacMuc.Length) _chiSoChon = _cacMuc.Length - 1;
                if (_chiSoChon < 0 && _cacMuc.Length > 0) _chiSoChon = 0;
                _chiSoHover = -1;
                Invalidate();
            }
        }

        private bool ShouldSerializeCacMuc()
        {
            return _cacMuc.Length > 0;
        }

        private void ResetCacMuc()
        {
            CacMuc = new string[0];
        }

        /// <summary>Chỉ số mục đang chọn (-1 khi không có mục nào).</summary>
        [Category("Dữ liệu"), DefaultValue(0)]
        public int ChiSoChon
        {
            get { return _chiSoChon; }
            set
            {
                int v = value;
                if (_cacMuc.Length == 0) v = Math.Max(-1, Math.Min(v, 0));
                else v = Math.Max(0, Math.Min(v, _cacMuc.Length - 1));
                if (v == _chiSoChon) return;
                _chiSoChon = v;
                Invalidate();
                OnChiSoChonThayDoi(EventArgs.Empty);
            }
        }

        /// <summary>Tên mục đang chọn (rỗng khi không có).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MucDangChon
        {
            get { return _chiSoChon >= 0 && _chiSoChon < _cacMuc.Length ? _cacMuc[_chiSoChon] : ""; }
        }

        /// <summary>true: các mục chia đều toàn bộ chiều rộng; false: mỗi mục rộng theo chữ.</summary>
        [Category("Giao diện"), DefaultValue(false)]
        public bool ChiaDeu
        {
            get { return _chiaDeu; }
            set { _chiaDeu = value; Invalidate(); }
        }

        /// <summary>Bán kính bo góc khung (px ở 96 DPI).</summary>
        [Category("Giao diện"), DefaultValue(8)]
        public int BoGoc
        {
            get { return _boGoc; }
            set { _boGoc = Math.Max(0, value); Invalidate(); }
        }

        /// <summary>Phát sự kiện <see cref="ChiSoChonThayDoi"/>.</summary>
        protected virtual void OnChiSoChonThayDoi(EventArgs e)
        {
            EventHandler h = ChiSoChonThayDoi;
            if (h != null) h(this, e);
        }

        private List<Rectangle> TinhCacO(Graphics g)
        {
            List<Rectangle> ds = new List<Rectangle>();
            int dem = Theme.Scale(this, 4);
            int n = _cacMuc.Length;
            if (n == 0) return ds;
            int x = dem;
            int cao = Math.Max(0, Height - 2 * dem - 1);
            if (_chiaDeu)
            {
                int rongTong = Width - 2 * dem - 1;
                for (int i = 0; i < n; i++)
                {
                    int x0 = dem + rongTong * i / n;
                    int x1 = dem + rongTong * (i + 1) / n;
                    ds.Add(new Rectangle(x0, dem, x1 - x0, cao));
                }
                return ds;
            }
            Font fDam = Theme.LayFont("Segoe UI Semibold", Font.SizeInPoints);
            int dem2 = Theme.Scale(this, 16);
            for (int i = 0; i < n; i++)
            {
                int w = TextRenderer.MeasureText(g, _cacMuc[i] ?? "", fDam, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width + 2 * dem2;
                ds.Add(new Rectangle(x, dem, w, cao));
                x += w;
            }
            return ds;
        }

        private int ChiSoTai(Point p)
        {
            using (Graphics g = CreateGraphics())
            {
                List<Rectangle> ds = TinhCacO(g);
                for (int i = 0; i < ds.Count; i++)
                {
                    if (ds[i].Contains(p)) return i;
                }
            }
            return -1;
        }

        #region Chuột / bàn phím

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int i = ChiSoTai(e.Location);
            if (i != _chiSoHover)
            {
                _chiSoHover = i;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _chiSoHover = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                int i = ChiSoTai(e.Location);
                if (i >= 0)
                {
                    if (CanFocus) Focus();
                    ChiSoChon = i;
                }
            }
            base.OnMouseDown(e);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Left || keyData == Keys.Right) return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && _chiSoChon > 0) { ChiSoChon = _chiSoChon - 1; e.Handled = true; }
            else if (e.KeyCode == Keys.Right && _chiSoChon < _cacMuc.Length - 1) { ChiSoChon = _chiSoChon + 1; e.Handled = true; }
            base.OnKeyDown(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            Invalidate();
            base.OnFontChanged(e);
        }

        protected override void OnParentBackColorChanged(EventArgs e)
        {
            Invalidate();
            base.OnParentBackColorChanged(e);
        }

        #endregion

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.MauNenThuc(this));
            List<Rectangle> ds = TinhCacO(g);
            int dem = Theme.Scale(this, 4);
            int rongKhung = _chiaDeu || ds.Count == 0 ? Width - 1 : Math.Min(Width - 1, ds[ds.Count - 1].Right + dem);
            Rectangle khung = new Rectangle(0, 0, rongKhung, Height - 1);
            int banKinh = Theme.Scale(this, _boGoc);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, banKinh))
            {
                using (SolidBrush b = new SolidBrush(Theme.Background)) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.Border)) g.DrawPath(pen, p);
            }

            if (_chiSoChon >= 0 && _chiSoChon < ds.Count)
            {
                Rectangle o = ds[_chiSoChon];
                Rectangle bong = new Rectangle(o.X, o.Y + 1, o.Width, o.Height);
                using (GraphicsPath pb = Theme.TaoDuongBoGoc(bong, Math.Max(2, banKinh - 2)))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(18, Theme.TextPrimary)))
                {
                    g.FillPath(b, pb);
                }
                using (GraphicsPath p = Theme.TaoDuongBoGoc(o, Math.Max(2, banKinh - 2)))
                {
                    using (SolidBrush b = new SolidBrush(Theme.Surface)) g.FillPath(b, p);
                    using (Pen pen = new Pen(Theme.Border)) g.DrawPath(pen, p);
                }
            }
            g.SmoothingMode = SmoothingMode.None;

            Font fDam = Theme.LayFont("Segoe UI Semibold", Font.SizeInPoints);
            for (int i = 0; i < ds.Count; i++)
            {
                bool chon = i == _chiSoChon;
                Color mau = !Enabled ? Theme.TextMuted
                    : (chon ? Theme.TextPrimary : (i == _chiSoHover ? Theme.TextPrimary : Theme.TextSecondary));
                TextRenderer.DrawText(g, _cacMuc[i] ?? "", chon ? fDam : Font, ds[i], mau,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }

            if (Focused && ShowFocusCues && _chiSoChon >= 0 && _chiSoChon < ds.Count)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = Theme.TaoDuongBoGoc(Rectangle.Inflate(ds[_chiSoChon], -2, -2), Math.Max(2, banKinh - 4)))
                using (Pen pen = new Pen(Color.FromArgb(150, Theme.Primary), 1.5F))
                {
                    g.DrawPath(pen, p);
                }
            }
        }
    }
}
