using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// ComboBox phẳng theo Theme (dùng cho các màn hình Nhân viên, Bộ phận, Ca làm): viền bo góc đổi màu khi rê chuột
    /// hoặc đang chọn, mũi tên mảnh, các mục tự vẽ với chiều cao lớn để không cắt dấu tiếng Việt.
    /// Chiều cao điều khiển = ItemHeight + 6.
    /// </summary>
    public class UcNhanVien_ComboBox : ComboBox
    {
        private const int WM_PAINT = 0x000F;
        private const int WM_PRINT = 0x0317;
        private const int WM_PRINTCLIENT = 0x0318;
        private const int RongNut = 24;
        private const uint GW_CHILD = 5;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

        private bool _diChuot;
        private Color _mauNenNgoai = Color.White;

        /// <summary>Khởi tạo ComboBox chỉ chọn (DropDownList), tự vẽ, cao 34px.</summary>
        public UcNhanVien_ComboBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            ItemHeight = 28;
            BackColor = Color.White;
            ForeColor = Color.FromArgb(15, 23, 42);
        }

        /// <summary>Màu phía sau các góc bo (màu nền của thẻ chứa).</summary>
        [Category("Appearance"), DefaultValue(typeof(Color), "White")]
        public Color MauNenNgoai
        {
            get { return _mauNenNgoai; }
            set
            {
                _mauNenNgoai = value;
                Invalidate();
            }
        }

        /// <summary>Vẽ một mục theo Theme.</summary>
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            UcNhanVien_TienIch.VeMucComboBox(this, e);
        }

        /// <summary>Đổi màu viền khi rê chuột vào.</summary>
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _diChuot = true;
            Invalidate();
        }

        /// <summary>Trả màu viền khi chuột rời đi.</summary>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _diChuot = false;
            Invalidate();
        }

        /// <summary>Vẽ lại viền khi nhận tiêu điểm.</summary>
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        /// <summary>Vẽ lại viền khi mất tiêu điểm.</summary>
        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        /// <summary>Vẽ lại viền khi danh sách thả xuống đóng lại.</summary>
        protected override void OnDropDownClosed(EventArgs e)
        {
            base.OnDropDownClosed(e);
            Invalidate();
        }

        /// <summary>Căn giữa ô nhập theo chiều dọc (kiểu DropDown) sau khi tạo handle.</summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            CanGiuaONhap();
        }

        /// <summary>Căn giữa lại ô nhập khi đổi kích thước.</summary>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            CanGiuaONhap();
        }

        /// <summary>
        /// Với kiểu DropDown, ô nhập gốc cao bằng ItemHeight nên chữ bị dồn lên trên:
        /// đặt lại ô nhập cao vừa một dòng chữ và nằm giữa khung.
        /// </summary>
        private void CanGiuaONhap()
        {
            if (DropDownStyle != ComboBoxStyle.DropDown || !IsHandleCreated) return;
            IntPtr oNhap = GetWindow(Handle, GW_CHILD);
            if (oNhap == IntPtr.Zero) return;
            int cao = FontHeight + 2;
            SetWindowPos(oNhap, IntPtr.Zero, 8, Math.Max(2, (Height - cao) / 2), Math.Max(10, Width - RongNut - 14), cao,
                SWP_NOZORDER | SWP_NOACTIVATE);
        }

        /// <summary>Vẽ đè viền và mũi tên phẳng sau khi điều khiển gốc tự vẽ (cả khi in ra ảnh).</summary>
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WM_PAINT && IsHandleCreated)
            {
                using (Graphics g = Graphics.FromHwnd(Handle))
                {
                    VeKhung(g);
                }
            }
            else if ((m.Msg == WM_PRINTCLIENT || m.Msg == WM_PRINT) && m.WParam != IntPtr.Zero)
            {
                using (Graphics g = Graphics.FromHdc(m.WParam))
                {
                    VeKhung(g);
                }
            }
        }

        private void VeKhung(Graphics g)
        {
            int w = Width;
            int h = Height;
            if (w < 12 || h < 12) return;
            Color nen = Enabled ? BackColor : Theme.SurfaceAlt;

            // Che vùng nút thả xuống và viền phẳng mặc định của WinForms.
            using (SolidBrush b = new SolidBrush(nen))
            {
                g.FillRectangle(b, w - RongNut - 2, 1, RongNut + 1, h - 2);
            }
            using (Pen p = new Pen(nen, 2f))
            {
                g.DrawRectangle(p, 1, 1, w - 3, h - 3);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle vien = new Rectangle(0, 0, w - 1, h - 1);
            using (GraphicsPath duong = Theme.TaoDuongBoGoc(vien, 6))
            {
                using (Region ngoai = new Region(new Rectangle(0, 0, w, h)))
                {
                    ngoai.Exclude(duong);
                    using (SolidBrush b = new SolidBrush(_mauNenNgoai))
                    {
                        g.FillRegion(b, ngoai);
                    }
                }
                Color mauVien = !Enabled ? Theme.Border
                    : (Focused || DroppedDown ? Theme.Primary : (_diChuot ? Theme.BorderStrong : Theme.Border));
                using (Pen p = new Pen(mauVien))
                {
                    g.DrawPath(p, duong);
                }
            }

            float cx = w - RongNut / 2f - 3f;
            float cy = h / 2f;
            using (Pen p = new Pen(Enabled ? Theme.TextSecondary : Theme.TextMuted, 1.6f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                g.DrawLines(p, new[] { new PointF(cx - 4f, cy - 2f), new PointF(cx, cy + 2f), new PointF(cx + 4f, cy - 2f) });
            }
        }
    }
}
