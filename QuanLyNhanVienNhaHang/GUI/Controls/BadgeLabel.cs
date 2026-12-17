using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>Nhãn dạng viên thuốc (pill) có màu nền và màu chữ riêng — dùng cho trạng thái, vai trò, số đếm.</summary>
    [ToolboxItem(true)]
    public class BadgeLabel : Label
    {
        private Color _mauNen = Theme.PrimaryTint;
        private Color _mauChu = Theme.PrimaryHover;

        /// <summary>Khởi tạo nhãn tự co theo chữ, chữ Segoe UI Semibold 9.</summary>
        public BadgeLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            AutoSize = true;
            Font = Theme.FontSmallBold;
            TextAlign = ContentAlignment.MiddleCenter;
        }

        /// <summary>Đệm mặc định (10, 3, 10, 3) để chữ không sát mép viên thuốc.</summary>
        protected override Padding DefaultPadding
        {
            get { return new Padding(10, 3, 10, 3); }
        }

        /// <summary>Màu nền viên thuốc.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "255, 237, 213")]
        public Color MauNen
        {
            get { return _mauNen; }
            set { _mauNen = value; Invalidate(); }
        }

        /// <summary>Màu chữ.</summary>
        [Category("Giao diện"), DefaultValue(typeof(Color), "194, 65, 12")]
        public Color MauChu
        {
            get { return _mauChu; }
            set { _mauChu = value; Invalidate(); }
        }

        /// <summary>Đặt cả màu nền và màu chữ từ một cặp màu chip (ví dụ Theme.MauTrangThai(...)).</summary>
        public void ApDungMau(Theme.ChipColors mau)
        {
            _mauNen = mau.Nen;
            _mauChu = mau.Chu;
            Invalidate();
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
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, Height / 2))
            using (SolidBrush b = new SolidBrush(_mauNen))
            {
                g.FillPath(b, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            TextFormatFlags kieu = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                                   | TextFormatFlags.EndEllipsis;
            if (!UseMnemonic) kieu |= TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? _mauChu : Theme.TextMuted, kieu);
        }
    }
}
