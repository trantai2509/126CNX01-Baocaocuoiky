using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Bảng thông tin chỉ đọc của thẻ hồ sơ nhân viên: tiêu đề nhóm, dòng "nhãn – giá trị" (tự xuống dòng),
    /// dòng số tiền căn phải, ô số liệu nhỏ (3 ô một hàng) và ghi chú. Tự đặt chiều cao theo nội dung để
    /// dùng với Dock = Top trong một panel cuộn.
    /// </summary>
    public class UcNhanVien_BangThongTin : Control
    {
        private const int SoOMotHang = 3;
        private const int KhoangO = 8;
        private const int CaoO = 54;
        private const TextFormatFlags CoXuongDong = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;
        private const TextFormatFlags CoMotDong = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter;

        private enum LoaiDong
        {
            TieuDe,
            ThongTin,
            Tien,
            OSo,
            GhiChu
        }

        private sealed class Dong
        {
            public LoaiDong Loai;
            public string Nhan;
            public string GiaTri;
            public Color Mau;
            public Rectangle Khung;
        }

        private readonly List<Dong> _dong = new List<Dong>();
        private int _rongNhan = 104;
        private bool _dangTinh;

        /// <summary>Khởi tạo bảng thông tin trống.</summary>
        public UcNhanVien_BangThongTin()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.White;
        }

        /// <summary>Độ rộng cột nhãn (px).</summary>
        [Category("Layout"), DefaultValue(104)]
        public int RongCotNhan
        {
            get { return _rongNhan; }
            set
            {
                _rongNhan = Math.Max(40, value);
                CapNhat();
            }
        }

        /// <summary>Xóa toàn bộ nội dung (gọi CapNhat sau khi thêm nội dung mới).</summary>
        public void XoaHet()
        {
            _dong.Clear();
        }

        /// <summary>Thêm tiêu đề nhóm.</summary>
        public void ThemTieuDe(string tieuDe)
        {
            Them(LoaiDong.TieuDe, tieuDe, null, Color.Empty);
        }

        /// <summary>Thêm dòng nhãn – giá trị (giá trị trống hiển thị "—").</summary>
        public void ThemDong(string nhan, string giaTri)
        {
            Them(LoaiDong.ThongTin, nhan, giaTri, Color.Empty);
        }

        /// <summary>Thêm dòng có giá trị đậm căn phải (ví dụ: kỳ lương – thực lĩnh).</summary>
        public void ThemDongCanPhai(string nhan, string giaTri)
        {
            Them(LoaiDong.Tien, nhan, giaTri, Color.Empty);
        }

        /// <summary>Thêm ô số liệu nhỏ; các ô liên tiếp được xếp 3 ô một hàng.</summary>
        public void ThemOSo(string giaTri, string nhan, Color mau)
        {
            Them(LoaiDong.OSo, nhan, giaTri, mau);
        }

        /// <summary>Thêm dòng ghi chú chữ nhạt.</summary>
        public void ThemGhiChu(string noiDung)
        {
            Them(LoaiDong.GhiChu, null, noiDung, Color.Empty);
        }

        /// <summary>Tính lại bố cục, chiều cao và vẽ lại.</summary>
        public void CapNhat()
        {
            TinhBoCuc();
            Invalidate();
        }

        private void Them(LoaiDong loai, string nhan, string giaTri, Color mau)
        {
            _dong.Add(new Dong { Loai = loai, Nhan = nhan ?? "", GiaTri = giaTri, Mau = mau });
        }

        /// <summary>Tính lại bố cục khi đổi độ rộng.</summary>
        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            TinhBoCuc();
        }

        private void TinhBoCuc()
        {
            if (_dangTinh) return;
            _dangTinh = true;
            try
            {
                int w = Math.Max(80, ClientSize.Width);
                int y = 0;
                int chiSoO = 0;
                int rongO = (w - (SoOMotHang - 1) * KhoangO) / SoOMotHang;
                for (int i = 0; i < _dong.Count; i++)
                {
                    Dong d = _dong[i];
                    if (d.Loai != LoaiDong.OSo && chiSoO > 0)
                    {
                        y += CaoO + KhoangO;
                        chiSoO = 0;
                    }
                    switch (d.Loai)
                    {
                        case LoaiDong.TieuDe:
                            if (i > 0) y += 10;
                            d.Khung = new Rectangle(0, y, w, 30);
                            y += 30;
                            break;
                        case LoaiDong.ThongTin:
                        {
                            int rongGiaTri = Math.Max(40, w - _rongNhan);
                            Size s = TextRenderer.MeasureText(GiaTriHienThi(d), Theme.FontBody, new Size(rongGiaTri, int.MaxValue), CoXuongDong);
                            int cao = Math.Max(20, s.Height) + 8;
                            d.Khung = new Rectangle(0, y, w, cao);
                            y += cao;
                            break;
                        }
                        case LoaiDong.Tien:
                            d.Khung = new Rectangle(0, y, w, 32);
                            y += 32;
                            break;
                        case LoaiDong.OSo:
                            d.Khung = new Rectangle(chiSoO * (rongO + KhoangO), y, rongO, CaoO);
                            chiSoO++;
                            if (chiSoO == SoOMotHang)
                            {
                                y += CaoO + KhoangO;
                                chiSoO = 0;
                            }
                            break;
                        default:
                        {
                            Size s = TextRenderer.MeasureText(d.GiaTri ?? "", Theme.FontSmall, new Size(w, int.MaxValue), CoXuongDong);
                            int cao = Math.Max(18, s.Height) + 10;
                            d.Khung = new Rectangle(0, y, w, cao);
                            y += cao;
                            break;
                        }
                    }
                }
                if (chiSoO > 0) y += CaoO + KhoangO;
                int h = Math.Max(1, y + 6);
                if (Height != h) Height = h;
            }
            finally
            {
                _dangTinh = false;
            }
        }

        private static string GiaTriHienThi(Dong d)
        {
            return string.IsNullOrWhiteSpace(d.GiaTri) ? "—" : d.GiaTri.Trim();
        }

        /// <summary>Vẽ toàn bộ nội dung.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            foreach (Dong d in _dong)
            {
                Rectangle k = d.Khung;
                if (!k.IntersectsWith(e.ClipRectangle)) continue;
                switch (d.Loai)
                {
                    case LoaiDong.TieuDe:
                    {
                        Rectangle r = new Rectangle(k.X, k.Y + 6, k.Width, 20);
                        TextRenderer.DrawText(g, d.Nhan, Theme.FontSmallBold, r, Theme.TextSecondary, CoMotDong | TextFormatFlags.Left);
                        Size s = TextRenderer.MeasureText(g, d.Nhan, Theme.FontSmallBold, r.Size, CoMotDong);
                        int yLine = r.Y + r.Height / 2;
                        if (k.X + s.Width + 8 < k.Right)
                        {
                            using (Pen p = new Pen(Theme.Border))
                            {
                                g.DrawLine(p, k.X + s.Width + 6, yLine, k.Right - 1, yLine);
                            }
                        }
                        break;
                    }
                    case LoaiDong.ThongTin:
                    {
                        Rectangle rn = new Rectangle(k.X, k.Y + 4, _rongNhan - 8, 22);
                        TextRenderer.DrawText(g, d.Nhan, Theme.FontSmall, rn, Theme.TextMuted, CoMotDong | TextFormatFlags.Left);
                        Rectangle rv = new Rectangle(k.X + _rongNhan, k.Y + 4, Math.Max(40, k.Width - _rongNhan), k.Height - 4);
                        bool trong = string.IsNullOrWhiteSpace(d.GiaTri);
                        TextRenderer.DrawText(g, GiaTriHienThi(d), Theme.FontBody, rv, trong ? Theme.TextMuted : Theme.TextPrimary, CoXuongDong);
                        break;
                    }
                    case LoaiDong.Tien:
                    {
                        Rectangle r = new Rectangle(k.X, k.Y, k.Width, k.Height - 1);
                        TextRenderer.DrawText(g, d.Nhan, Theme.FontBody, r, Theme.TextSecondary, CoMotDong | TextFormatFlags.Left);
                        TextRenderer.DrawText(g, d.GiaTri ?? "", Theme.FontBodyBold, r, Theme.TextPrimary, CoMotDong | TextFormatFlags.Right);
                        using (Pen p = new Pen(Theme.Border))
                        {
                            p.DashStyle = DashStyle.Dot;
                            g.DrawLine(p, k.X, k.Bottom - 1, k.Right - 1, k.Bottom - 1);
                        }
                        break;
                    }
                    case LoaiDong.OSo:
                    {
                        Color mau = d.Mau.IsEmpty ? Theme.Primary : d.Mau;
                        using (GraphicsPath p = Theme.TaoDuongBoGoc(new Rectangle(k.X, k.Y, k.Width - 1, k.Height - 1), 8))
                        {
                            using (SolidBrush b = new SolidBrush(UcNhanVien_TienIch.Tron(mau, Color.White, 0.9f)))
                            {
                                g.FillPath(b, p);
                            }
                        }
                        Rectangle rv = new Rectangle(k.X + 10, k.Y + 6, k.Width - 14, 24);
                        TextRenderer.DrawText(g, d.GiaTri ?? "", Theme.FontHeader, rv, UcNhanVien_TienIch.Tron(mau, Color.Black, 0.2f), CoMotDong | TextFormatFlags.Left);
                        Rectangle rn = new Rectangle(k.X + 10, k.Y + 30, k.Width - 14, 18);
                        TextRenderer.DrawText(g, d.Nhan, Theme.FontSmall, rn, Theme.TextSecondary, CoMotDong | TextFormatFlags.Left);
                        break;
                    }
                    default:
                        TextRenderer.DrawText(g, d.GiaTri ?? "", Theme.FontSmall, new Rectangle(k.X, k.Y + 4, k.Width, k.Height - 4), Theme.TextMuted, CoXuongDong);
                        break;
                }
            }
        }
    }
}
