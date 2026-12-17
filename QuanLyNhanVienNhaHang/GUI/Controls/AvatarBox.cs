using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>Avatar tròn hiển thị chữ cái đầu của họ tên; màu nền tự chọn theo tên nếu không đặt.</summary>
    [ToolboxItem(true)]
    [DefaultProperty("HoTen")]
    public class AvatarBox : Control
    {
        private string _hoTen = "";
        private Color _mauNen = Color.Empty;

        /// <summary>Khởi tạo avatar 40 × 40.</summary>
        public AvatarBox()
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

        /// <summary>Họ tên dùng để lấy chữ cái đầu ("Nguyễn Văn An" → "NA").</summary>
        [Category("Giao diện"), DefaultValue(""), Localizable(true)]
        public string HoTen
        {
            get { return _hoTen; }
            set { _hoTen = value ?? ""; Invalidate(); }
        }

        /// <summary>Màu nền vòng tròn; Color.Empty = tự chọn theo họ tên.</summary>
        [Category("Giao diện")]
        public Color MauNen
        {
            get { return _mauNen; }
            set { _mauNen = value; Invalidate(); }
        }

        private bool ShouldSerializeMauNen()
        {
            return !_mauNen.IsEmpty;
        }

        private void ResetMauNen()
        {
            MauNen = Color.Empty;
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
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            int d = Math.Min(Width, Height);
            RectangleF khung = new RectangleF((Width - d) / 2F, (Height - d) / 2F, d, d);
            Color nen = _mauNen.IsEmpty ? Theme.MauAvatar(_hoTen) : _mauNen;
            using (SolidBrush b = new SolidBrush(nen)) g.FillEllipse(b, khung);
            Theme.VeChuCaiDau(g, khung, _hoTen, Color.White);
        }
    }
}
