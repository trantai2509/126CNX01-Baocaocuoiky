using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>
    /// Khung ô nhập bo góc: chứa một TextBox không viền (thường là <see cref="PlaceholderTextBox"/>),
    /// tự căn giữa theo chiều dọc, có biểu tượng bên trái và viền đổi sang màu cam khi đang nhập.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultProperty("BieuTuong")]
    public class KhungNhap : Panel
    {
        private string _bieuTuong = "";
        private int _boGoc = 8;
        private Color _mauVien = Theme.BorderStrong;
        private bool _coTieuDiem;
        private bool _dangHover;
        private bool _coLoi;

        /// <summary>Khởi tạo khung nền trắng, đệm trái/phải 12px.</summary>
        public KhungNhap()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Surface;
            Cursor = Cursors.IBeam;
        }

        /// <summary>Kích thước mặc định 280 × 40.</summary>
        protected override Size DefaultSize
        {
            get { return new Size(280, 40); }
        }

        /// <summary>Đệm mặc định trái/phải 12px.</summary>
        protected override Padding DefaultPadding
        {
            get { return new Padding(12, 0, 12, 0); }
        }

        /// <summary>Biểu tượng Segoe MDL2 Assets bên trái (rỗng = không có).</summary>
        [Category("Giao diện"), DefaultValue("")]
        public string BieuTuong
        {
            get { return _bieuTuong; }
            set
            {
                _bieuTuong = value ?? "";
                PerformLayout();
                Invalidate();
            }
        }

        /// <summary>Bán kính bo góc (px ở 96 DPI).</summary>
        [Category("Giao diện"), DefaultValue(8)]
        public int BoGoc
        {
            get { return _boGoc; }
            set { _boGoc = Math.Max(0, value); Invalidate(); }
        }

        /// <summary>Màu viền ở trạng thái thường.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "203, 213, 225")]
        public Color MauVien
        {
            get { return _mauVien; }
            set { _mauVien = value; Invalidate(); }
        }

        /// <summary>Đánh dấu ô đang có lỗi (viền đỏ).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CoLoi
        {
            get { return _coLoi; }
            set { _coLoi = value; Invalidate(); }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            e.Control.GotFocus += Con_GotFocus;
            e.Control.LostFocus += Con_LostFocus;
            e.Control.MouseEnter += Con_MouseEnter;
            e.Control.MouseLeave += Con_MouseLeave;
            TextBox tb = e.Control as TextBox;
            if (tb != null)
            {
                tb.BorderStyle = BorderStyle.None;
                tb.BackColor = BackColor;
            }
            PerformLayout();
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            e.Control.GotFocus -= Con_GotFocus;
            e.Control.LostFocus -= Con_LostFocus;
            e.Control.MouseEnter -= Con_MouseEnter;
            e.Control.MouseLeave -= Con_MouseLeave;
            base.OnControlRemoved(e);
        }

        private void Con_GotFocus(object sender, EventArgs e)
        {
            _coTieuDiem = true;
            _coLoi = false;
            Invalidate();
        }

        private void Con_LostFocus(object sender, EventArgs e)
        {
            _coTieuDiem = false;
            Invalidate();
        }

        private void Con_MouseEnter(object sender, EventArgs e)
        {
            _dangHover = true;
            Invalidate();
        }

        private void Con_MouseLeave(object sender, EventArgs e)
        {
            _dangHover = ClientRectangle.Contains(PointToClient(Cursor.Position));
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _dangHover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _dangHover = ClientRectangle.Contains(PointToClient(Cursor.Position));
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            foreach (Control c in Controls)
            {
                if (c.Visible && c.CanFocus)
                {
                    c.Focus();
                    TextBox tb = c as TextBox;
                    if (tb != null) tb.SelectionStart = tb.TextLength;
                    break;
                }
            }
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            foreach (Control c in Controls)
            {
                if (c is TextBox) c.BackColor = BackColor;
            }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            int trai = Padding.Left + (_bieuTuong.Length > 0 ? Theme.Scale(this, 28) : 0);
            int rong = Math.Max(0, Width - trai - Padding.Right);
            foreach (Control c in Controls)
            {
                if (!c.Visible || c.Dock != DockStyle.None) continue;
                int y = Math.Max(0, (Height - c.Height) / 2);
                if (c.Left != trai || c.Top != y || c.Width != rong) c.SetBounds(trai, y, rong, c.Height);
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
            int banKinh = Theme.Scale(this, _boGoc);
            Color vien = _coLoi ? Theme.Danger
                : (_coTieuDiem ? Theme.Primary : (_dangHover ? Theme.TextMuted : _mauVien));
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, banKinh))
            {
                using (SolidBrush b = new SolidBrush(Enabled ? BackColor : Theme.SurfaceAlt)) g.FillPath(b, p);
                using (Pen pen = new Pen(vien, 1F)) g.DrawPath(pen, p);
            }
            if (_coTieuDiem || _coLoi)
            {
                using (GraphicsPath p2 = Theme.TaoDuongBoGoc(Rectangle.Inflate(khung, -1, -1), Math.Max(2, banKinh - 1)))
                using (Pen pen = new Pen(Color.FromArgb(70, vien), 1F))
                {
                    g.DrawPath(pen, p2);
                }
            }
            g.SmoothingMode = SmoothingMode.None;
            if (_bieuTuong.Length > 0)
            {
                Rectangle ki = new Rectangle(Padding.Left - Theme.Scale(this, 2), 0, Theme.Scale(this, 22), Height);
                Theme.VeBieuTuong(g, _bieuTuong, 11F, ki, _coTieuDiem ? Theme.Primary : Theme.TextMuted);
            }
        }
    }
}
