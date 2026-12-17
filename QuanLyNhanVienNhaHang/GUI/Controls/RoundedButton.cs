using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>Kiểu màu của <see cref="RoundedButton"/>.</summary>
    public enum KieuNut
    {
        /// <summary>Nút chính: nền cam thương hiệu, chữ trắng.</summary>
        ChinhPrimary,

        /// <summary>Nút phụ: nền trắng, viền xám, chữ đậm.</summary>
        Phu,

        /// <summary>Nút nguy hiểm (xóa, hủy dữ liệu): nền đỏ, chữ trắng.</summary>
        Nguy,

        /// <summary>Nút xác nhận tích cực: nền xanh lá, chữ trắng.</summary>
        ThanhCong,

        /// <summary>Nút viền cam, nền trong suốt.</summary>
        Vien,

        /// <summary>Nút trong suốt (ghost): chỉ hiện nền khi rê chuột.</summary>
        Trong
    }

    /// <summary>
    /// Nút bo góc tự vẽ (khử răng cưa) với 6 kiểu màu, biểu tượng Segoe MDL2 Assets đặt trước chữ,
    /// trạng thái thường / rê chuột / nhấn / vô hiệu / có tiêu điểm. Góc bo được hòa với màu nền của control cha.
    /// </summary>
    [ToolboxItem(true)]
    [DefaultProperty("Kieu")]
    public class RoundedButton : Button
    {
        private KieuNut _kieu = KieuNut.ChinhPrimary;
        private string _bieuTuong = "";
        private int _boGoc = 8;
        private float _coBieuTuong = 11F;
        private bool _dangHover;
        private bool _dangNhan;

        /// <summary>Khởi tạo nút với kiểu mặc định là nút chính.</summary>
        public RoundedButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            Font = Theme.FontBodyBold;
        }

        /// <summary>Kích thước mặc định 120 × 38.</summary>
        protected override Size DefaultSize
        {
            get { return new Size(120, 38); }
        }

        /// <summary>Kiểu màu của nút.</summary>
        [Category("Giao diện"), DefaultValue(KieuNut.ChinhPrimary), Description("Kiểu màu của nút.")]
        public KieuNut Kieu
        {
            get { return _kieu; }
            set
            {
                if (_kieu == value) return;
                _kieu = value;
                Invalidate();
            }
        }

        /// <summary>Ký tự biểu tượng Segoe MDL2 Assets (ví dụ Theme.Icon.Them), rỗng = không có biểu tượng.</summary>
        [Category("Giao diện"), DefaultValue(""), Description("Ký tự biểu tượng Segoe MDL2 Assets đặt trước chữ.")]
        public string BieuTuong
        {
            get { return _bieuTuong; }
            set
            {
                _bieuTuong = value ?? "";
                Invalidate();
            }
        }

        /// <summary>Bán kính bo góc (điểm ảnh ở 96 DPI).</summary>
        [Category("Giao diện"), DefaultValue(8), Description("Bán kính bo góc (px ở 96 DPI).")]
        public int BoGoc
        {
            get { return _boGoc; }
            set
            {
                _boGoc = Math.Max(0, value);
                Invalidate();
            }
        }

        /// <summary>Cỡ chữ (point) của biểu tượng.</summary>
        [Category("Giao diện"), DefaultValue(11F), Description("Cỡ (point) của biểu tượng.")]
        public float CoBieuTuong
        {
            get { return _coBieuTuong; }
            set
            {
                _coBieuTuong = value < 6F ? 6F : value;
                Invalidate();
            }
        }

        private bool LaNutDac
        {
            get { return _kieu == KieuNut.ChinhPrimary || _kieu == KieuNut.Nguy || _kieu == KieuNut.ThanhCong; }
        }

        #region Trạng thái chuột / bàn phím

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

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            if (mevent.Button == MouseButtons.Left)
            {
                _dangNhan = true;
                Invalidate();
            }
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            _dangNhan = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnKeyDown(KeyEventArgs kevent)
        {
            if (kevent.KeyCode == Keys.Space)
            {
                _dangNhan = true;
                Invalidate();
            }
            base.OnKeyDown(kevent);
        }

        protected override void OnKeyUp(KeyEventArgs kevent)
        {
            if (kevent.KeyCode == Keys.Space)
            {
                _dangNhan = false;
                Invalidate();
            }
            base.OnKeyUp(kevent);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            _dangHover = false;
            _dangNhan = false;
            Invalidate();
            base.OnEnabledChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            Invalidate();
            base.OnGotFocus(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            _dangNhan = false;
            Invalidate();
            base.OnLostFocus(e);
        }

        protected override void OnParentBackColorChanged(EventArgs e)
        {
            Invalidate();
            base.OnParentBackColorChanged(e);
        }

        #endregion

        #region Vẽ

        private void LayMau(Color nenCha, out Color nen, out Color chu, out Color vien)
        {
            vien = Color.Empty;
            if (!Enabled)
            {
                switch (_kieu)
                {
                    case KieuNut.Trong:
                        nen = Color.Empty;
                        chu = Theme.TextMuted;
                        break;
                    case KieuNut.Phu:
                    case KieuNut.Vien:
                        nen = Theme.SurfaceAlt;
                        chu = Theme.TextMuted;
                        vien = Theme.Border;
                        break;
                    default:
                        nen = Theme.Border;
                        chu = Theme.TextMuted;
                        break;
                }
                return;
            }

            switch (_kieu)
            {
                case KieuNut.Phu:
                    nen = _dangNhan ? Theme.Border : (_dangHover ? Theme.Background : Theme.Surface);
                    chu = Theme.TextPrimary;
                    vien = _dangHover || _dangNhan ? Theme.TextMuted : Theme.BorderStrong;
                    break;
                case KieuNut.Nguy:
                    nen = _dangNhan ? Color.FromArgb(153, 27, 27) : (_dangHover ? Color.FromArgb(185, 28, 28) : Theme.Danger);
                    chu = Color.White;
                    break;
                case KieuNut.ThanhCong:
                    nen = _dangNhan ? Color.FromArgb(22, 101, 52) : (_dangHover ? Color.FromArgb(21, 128, 61) : Theme.Success);
                    chu = Color.White;
                    break;
                case KieuNut.Vien:
                    nen = _dangNhan ? Theme.PrimaryTint : (_dangHover ? Theme.PrimarySoft : Color.Empty);
                    chu = _dangNhan ? Theme.PrimaryPressed : Theme.PrimaryHover;
                    vien = _dangHover || _dangNhan ? Theme.PrimaryHover : Theme.Primary;
                    break;
                case KieuNut.Trong:
                    nen = _dangNhan ? Theme.TronMau(nenCha, Theme.TextPrimary, 0.12F)
                        : (_dangHover ? Theme.TronMau(nenCha, Theme.TextPrimary, 0.06F) : Color.Empty);
                    chu = _dangHover || _dangNhan ? Theme.TextPrimary : Theme.TextSecondary;
                    break;
                default:
                    nen = _dangNhan ? Theme.PrimaryPressed : (_dangHover ? Theme.PrimaryHover : Theme.Primary);
                    chu = Color.White;
                    break;
            }
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            // BackColor của nút là "ambient" (lấy theo control cha) trừ khi được đặt riêng.
            Color nenCha = Theme.MauNenThuc(this);
            g.Clear(nenCha);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color nen, chu, vien;
            LayMau(nenCha, out nen, out chu, out vien);

            Rectangle khung = new Rectangle(0, 0, Width - 1, Height - 1);
            int banKinh = Theme.Scale(this, _boGoc);
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, banKinh))
            {
                if (!nen.IsEmpty && nen.A > 0)
                {
                    using (SolidBrush b = new SolidBrush(nen)) g.FillPath(b, p);
                }
                if (!vien.IsEmpty)
                {
                    using (Pen pen = new Pen(vien, 1F)) g.DrawPath(pen, p);
                }
            }

            if (Focused && ShowFocusCues && Enabled)
            {
                Rectangle kf = Rectangle.Inflate(khung, -3, -3);
                Color mauVong = LaNutDac ? Color.FromArgb(210, Color.White) : Color.FromArgb(150, Theme.Primary);
                using (GraphicsPath pf = Theme.TaoDuongBoGoc(kf, Math.Max(2, banKinh - 3)))
                using (Pen pen = new Pen(mauVong, 1.5F))
                {
                    g.DrawPath(pen, pf);
                }
            }

            g.SmoothingMode = SmoothingMode.None;
            VeNoiDung(g, chu);
        }

        private void VeNoiDung(Graphics g, Color chu)
        {
            string chuoi = Text ?? "";
            bool coBieuTuong = _bieuTuong.Length > 0;
            TextFormatFlags kieuChu = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter
                                      | TextFormatFlags.Left | TextFormatFlags.EndEllipsis;
            if (!UseMnemonic) kieuChu |= TextFormatFlags.NoPrefix;
            else if (!ShowKeyboardCues) kieuChu |= TextFormatFlags.HidePrefix;

            Font fontBieuTuong = Theme.FontIcon(_coBieuTuong);
            Size coChu = chuoi.Length > 0 ? TextRenderer.MeasureText(g, chuoi, Font, new Size(int.MaxValue, int.MaxValue), kieuChu) : Size.Empty;
            Size coIcon = coBieuTuong
                ? TextRenderer.MeasureText(g, _bieuTuong, fontBieuTuong, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine)
                : Size.Empty;
            int khoangCach = coBieuTuong && chuoi.Length > 0 ? Theme.Scale(this, 8) : 0;
            int lePhai = Theme.Scale(this, 12);
            int rongToiDa = Width - 2 * lePhai - coIcon.Width - khoangCach;
            if (coChu.Width > rongToiDa) coChu.Width = Math.Max(0, rongToiDa);

            int tong = coIcon.Width + khoangCach + coChu.Width;
            int x = (Width - tong) / 2;
            if (coBieuTuong)
            {
                Rectangle ki = new Rectangle(x, 0, coIcon.Width, Height);
                TextRenderer.DrawText(g, _bieuTuong, fontBieuTuong, ki, chu,
                    TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
                x += coIcon.Width + khoangCach;
            }
            if (chuoi.Length > 0)
            {
                Rectangle kt = new Rectangle(x, 0, coChu.Width + 1, Height);
                TextRenderer.DrawText(g, chuoi, Font, kt, chu, kieuChu);
            }
        }

        #endregion
    }
}
