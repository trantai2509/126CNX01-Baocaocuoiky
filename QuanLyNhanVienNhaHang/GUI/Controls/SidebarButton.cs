using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>
    /// Mục menu trên thanh bên tối màu: biểu tượng + chữ, nền bo góc khi rê chuột,
    /// thanh nhấn màu cam 4px và chữ trắng khi đang chọn. Hỗ trợ chế độ chỉ biểu tượng.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultEvent("Click")]
    [DefaultProperty("MaChucNang")]
    public class SidebarButton : Control
    {
        private string _bieuTuong = "";
        private string _maChucNang = "";
        private bool _dangChon;
        private bool _chiBieuTuong;
        private bool _dangHover;
        private bool _dangNhan;
        private int _boGoc = 8;
        private Color _mauNenHover = Theme.SidebarHover;
        private Color _mauNenChon = Theme.SidebarActive;
        private Color _mauNhan = Theme.Primary;

        /// <summary>Khởi tạo mục menu.</summary>
        public SidebarButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.StandardClick
                     | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Theme.Sidebar;
            ForeColor = Theme.SidebarText;
            Font = Theme.FontBody;
            Cursor = Cursors.Hand;
            TabStop = true;
        }

        /// <summary>Kích thước mặc định 216 × 42.</summary>
        protected override Size DefaultSize
        {
            get { return new Size(216, 42); }
        }

        /// <summary>Biểu tượng Segoe MDL2 Assets.</summary>
        [Category("Giao diện"), DefaultValue("")]
        public string BieuTuong
        {
            get { return _bieuTuong; }
            set { _bieuTuong = value ?? ""; Invalidate(); }
        }

        /// <summary>Mã chức năng (hằng số trong BUS.ChucNang) mà mục menu này mở.</summary>
        [Category("Dữ liệu"), DefaultValue("")]
        public string MaChucNang
        {
            get { return _maChucNang; }
            set { _maChucNang = value ?? ""; }
        }

        /// <summary>Mục đang được chọn (màn hình hiện tại).</summary>
        [Category("Giao diện"), DefaultValue(false)]
        public bool DangChon
        {
            get { return _dangChon; }
            set
            {
                if (_dangChon == value) return;
                _dangChon = value;
                Invalidate();
            }
        }

        /// <summary>Chỉ vẽ biểu tượng căn giữa (chữ dùng làm tên trợ năng/chú giải).</summary>
        [Category("Giao diện"), DefaultValue(false)]
        public bool ChiBieuTuong
        {
            get { return _chiBieuTuong; }
            set { _chiBieuTuong = value; Invalidate(); }
        }

        /// <summary>Bán kính bo góc nền (px ở 96 DPI).</summary>
        [Category("Giao diện"), DefaultValue(8)]
        public int BoGoc
        {
            get { return _boGoc; }
            set { _boGoc = Math.Max(0, value); Invalidate(); }
        }

        /// <summary>Màu nền khi rê chuột.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "30, 41, 59")]
        public Color MauNenHover
        {
            get { return _mauNenHover; }
            set { _mauNenHover = value; Invalidate(); }
        }

        /// <summary>Màu nền khi đang chọn.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "46, 32, 36")]
        public Color MauNenChon
        {
            get { return _mauNenChon; }
            set { _mauNenChon = value; Invalidate(); }
        }

        /// <summary>Màu thanh nhấn bên trái khi đang chọn.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "234, 88, 12")]
        public Color MauNhan
        {
            get { return _mauNhan; }
            set { _mauNhan = value; Invalidate(); }
        }

        /// <summary>Phát sự kiện Click như khi người dùng bấm.</summary>
        public void PerformClick()
        {
            if (Enabled) OnClick(EventArgs.Empty);
        }

        #region Chuột / bàn phím

        protected override void OnTextChanged(EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _dangHover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _dangHover = false;
            _dangNhan = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _dangNhan = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _dangNhan = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                PerformClick();
            }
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

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate();
            base.OnEnabledChanged(e);
        }

        #endregion

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Theme.MauNenThuc(this));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle khung = new Rectangle(0, 0, Width - 1, Height - 1);
            int banKinh = Theme.Scale(this, _boGoc);
            Color nen = Color.Empty;
            if (_dangChon) nen = _mauNenChon;
            else if (_dangNhan) nen = Theme.TronMau(_mauNenHover, Color.White, 0.06F);
            else if (_dangHover) nen = _mauNenHover;
            if (!nen.IsEmpty)
            {
                using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, banKinh))
                using (SolidBrush b = new SolidBrush(nen))
                {
                    g.FillPath(b, p);
                }
            }

            if (_dangChon && !_chiBieuTuong)
            {
                int rongThanh = Theme.Scale(this, 4);
                int caoThanh = Math.Max(Theme.Scale(this, 12), Height / 2);
                Rectangle kt = new Rectangle(0, (Height - caoThanh) / 2, rongThanh, caoThanh);
                using (GraphicsPath p = Theme.TaoDuongBoGoc(kt, rongThanh / 2))
                using (SolidBrush b = new SolidBrush(_mauNhan))
                {
                    g.FillPath(b, p);
                }
            }

            if (Focused && ShowFocusCues)
            {
                using (GraphicsPath p = Theme.TaoDuongBoGoc(Rectangle.Inflate(khung, -1, -1), Math.Max(2, banKinh - 1)))
                using (Pen pen = new Pen(Color.FromArgb(90, Theme.PrimaryLight), 1F))
                {
                    g.DrawPath(pen, p);
                }
            }
            g.SmoothingMode = SmoothingMode.None;

            Color mauChu = !Enabled ? Theme.SidebarCaption
                : (_dangChon ? Color.White : (_dangHover ? Color.FromArgb(226, 232, 240) : ForeColor));
            Color mauIcon = !Enabled ? Theme.SidebarCaption
                : (_dangChon ? Theme.PrimaryLight : (_dangHover ? Color.FromArgb(226, 232, 240) : ForeColor));

            if (_chiBieuTuong || string.IsNullOrEmpty(Text))
            {
                Theme.VeBieuTuong(g, _bieuTuong, 12F, new Rectangle(0, 0, Width, Height), mauIcon);
                return;
            }

            int xIcon = Theme.Scale(this, 14);
            int rongIcon = Theme.Scale(this, 22);
            if (_bieuTuong.Length > 0)
            {
                Theme.VeBieuTuong(g, _bieuTuong, 12F, new Rectangle(xIcon, 0, rongIcon, Height), mauIcon);
            }
            int xChu = xIcon + rongIcon + Theme.Scale(this, 12);
            Font f = _dangChon ? Theme.LayFont("Segoe UI Semibold", Font.SizeInPoints) : Font;
            TextRenderer.DrawText(g, Text, f, new Rectangle(xChu, 0, Math.Max(0, Width - xChu - Theme.Scale(this, 8)), Height), mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
