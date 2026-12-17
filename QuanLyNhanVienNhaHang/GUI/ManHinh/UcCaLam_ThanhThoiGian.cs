using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Biểu đồ thời gian 24 giờ của các ca làm: trục giờ 0h–24h, mỗi ca một hàng với thanh bo góc theo màu của ca
    /// (ca qua đêm vẽ thành hai đoạn: giờ bắt đầu → 24h và 0h → giờ kết thúc), nhãn bên trái gồm tên ca, khung giờ,
    /// thời lượng và hệ số lương; vạch đỏ đánh dấu giờ hiện tại. Bấm vào một hàng để chọn ca.
    /// </summary>
    public class UcCaLam_ThanhThoiGian : Control
    {
        private const int CaoTruc = 30;
        private const TextFormatFlags CoMotDong = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

        private List<CaLam> _ds = new List<CaLam>();
        private string _maCaChon;
        private int _hangDiChuot = -1;
        private int _caoHang = 44;

        /// <summary>Xảy ra khi người dùng bấm chọn một ca trên biểu đồ (đọc MaCaChon).</summary>
        public event EventHandler CaDuocChon;

        /// <summary>Khởi tạo biểu đồ trống.</summary>
        public UcCaLam_ThanhThoiGian()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        /// <summary>Chiều cao mỗi hàng ca (px).</summary>
        [Category("Layout"), DefaultValue(44)]
        public int ChieuCaoHang
        {
            get { return _caoHang; }
            set
            {
                _caoHang = Math.Max(30, value);
                Invalidate();
            }
        }

        /// <summary>Mã ca đang được chọn (tô nền nhấn).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MaCaChon
        {
            get { return _maCaChon; }
            set
            {
                if (string.Equals(_maCaChon, value, StringComparison.OrdinalIgnoreCase)) return;
                _maCaChon = value;
                Invalidate();
            }
        }

        /// <summary>Chiều cao cần để hiện đủ trục giờ và mọi hàng ca.</summary>
        [Browsable(false)]
        public int ChieuCaoMongMuon
        {
            get { return CaoTruc + Math.Max(1, _ds.Count) * _caoHang + 8; }
        }

        /// <summary>Đặt danh sách ca cần vẽ.</summary>
        public void DatDuLieu(IEnumerable<CaLam> ds)
        {
            _ds = ds == null ? new List<CaLam>() : new List<CaLam>(ds);
            _hangDiChuot = -1;
            Invalidate();
        }

        private int RongNhan
        {
            get { return Width >= 900 ? 250 : 212; }
        }

        private RectangleF VungThanh()
        {
            float x0 = RongNhan + 10;
            return new RectangleF(x0, 0, Math.Max(48f, Width - x0 - 18), Height);
        }

        private static float X(RectangleF vung, double gio)
        {
            return vung.X + (float)(vung.Width * gio / 24.0);
        }

        private int HangTai(Point p)
        {
            if (p.Y < CaoTruc) return -1;
            int i = (p.Y - CaoTruc) / _caoHang;
            return i >= 0 && i < _ds.Count ? i : -1;
        }

        /// <summary>Vẽ trục giờ, nền ban đêm, các hàng ca và vạch giờ hiện tại.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF vung = VungThanh();
            int soHang = Math.Max(1, _ds.Count);
            int dinh = CaoTruc;
            int day = CaoTruc + soHang * _caoHang;
            float rongGio = vung.Width / 24f;
            int buoc = rongGio >= 30 ? 1 : (rongGio >= 15 ? 2 : 3);

            // Hàng được chọn / đang rê chuột.
            for (int i = 0; i < _ds.Count; i++)
            {
                bool chon = string.Equals(_ds[i].MaCa, _maCaChon, StringComparison.OrdinalIgnoreCase);
                if (!chon && i != _hangDiChuot) continue;
                Rectangle k = new Rectangle(0, dinh + i * _caoHang + 2, Width - 1, _caoHang - 4);
                using (GraphicsPath p = Theme.TaoDuongBoGoc(k, 8))
                {
                    using (SolidBrush b = new SolidBrush(chon ? Theme.PrimaryTint : Theme.SurfaceAlt))
                    {
                        g.FillPath(b, p);
                    }
                    if (chon)
                    {
                        using (Pen pen = new Pen(Theme.PrimarySoft))
                        {
                            g.DrawPath(pen, p);
                        }
                    }
                }
            }

            // Nền ban đêm 22h–6h.
            using (SolidBrush dem = new SolidBrush(Color.FromArgb(40, Theme.VioletSoft)))
            {
                g.FillRectangle(dem, X(vung, 0), dinh, X(vung, 6) - X(vung, 0), day - dinh);
                g.FillRectangle(dem, X(vung, 22), dinh, X(vung, 24) - X(vung, 22), day - dinh);
            }

            // Lưới giờ và nhãn trục.
            using (Pen manh = new Pen(Theme.SurfaceAlt))
            using (Pen dam = new Pen(Theme.Border))
            {
                for (int h = 0; h <= 24; h++)
                {
                    float x = X(vung, h);
                    g.DrawLine(h % 6 == 0 ? dam : manh, x, dinh - 4, x, day);
                    if (h % buoc != 0) continue;
                    Rectangle r = new Rectangle((int)x - 22, 4, 44, CaoTruc - 10);
                    TextRenderer.DrawText(g, h + "h", Theme.FontSmall, r, h % 6 == 0 ? Theme.TextSecondary : Theme.TextMuted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                }
            }

            for (int i = 0; i < _ds.Count; i++)
            {
                VeCa(g, _ds[i], new Rectangle(0, dinh + i * _caoHang, Width, _caoHang), vung);
            }
            if (_ds.Count == 0)
            {
                TextRenderer.DrawText(g, "Chưa có ca làm việc nào", Theme.FontBody, new Rectangle(0, dinh, Width, _caoHang), Theme.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            // Vạch giờ hiện tại.
            float xn = X(vung, DateTime.Now.TimeOfDay.TotalHours);
            using (Pen p = new Pen(Color.FromArgb(200, Theme.Danger), 1.5f))
            {
                g.DrawLine(p, xn, dinh - 2, xn, day);
            }
            using (SolidBrush b = new SolidBrush(Theme.Danger))
            {
                g.FillEllipse(b, xn - 4, dinh - 7, 8, 8);
            }
        }

        private void VeCa(Graphics g, CaLam ca, Rectangle hang, RectangleF vung)
        {
            Color mau = Theme.MauTuHex(ca.MauHienThi, Theme.Primary);
            int rongNhan = RongNhan;
            int yGiua = hang.Y + hang.Height / 2;
            double bd = ca.GioBatDau.TotalHours;
            double kt = ca.GioKetThuc.TotalHours;
            bool quaDem = kt <= bd;

            // Nhãn trái: chấm màu + tên ca + khung giờ; dòng dưới: thời lượng, hệ số.
            using (SolidBrush b = new SolidBrush(mau))
            {
                g.FillEllipse(b, 12, yGiua - 15, 10, 10);
            }
            string ten = string.IsNullOrWhiteSpace(ca.TenCa) ? ca.MaCa : ca.TenCa;
            Rectangle d1 = new Rectangle(30, yGiua - 21, rongNhan - 30, 20);
            Size sTen = TextRenderer.MeasureText(g, ten, Theme.FontBodyBold, d1.Size, CoMotDong);
            TextRenderer.DrawText(g, ten, Theme.FontBodyBold, d1, Theme.TextPrimary, CoMotDong | TextFormatFlags.Left | TextFormatFlags.Bottom);
            Rectangle dGio = new Rectangle(d1.X + sTen.Width, d1.Y, Math.Max(0, d1.Width - sTen.Width), d1.Height);
            TextRenderer.DrawText(g, ca.KhungGio, Theme.FontSmall, dGio, Theme.TextSecondary, CoMotDong | TextFormatFlags.Left | TextFormatFlags.Bottom);
            string phu = DinhDang.So(ca.ThoiLuongGio) + " giờ · hệ số " + DinhDang.So(ca.HeSoLuong) + (quaDem ? " · qua đêm" : "");
            TextRenderer.DrawText(g, phu, Theme.FontSmall, new Rectangle(30, yGiua + 1, rongNhan - 30, 18), Theme.TextMuted,
                CoMotDong | TextFormatFlags.Left | TextFormatFlags.Top);

            // Thanh thời gian.
            if (Math.Abs(kt - bd) < 0.001) return;
            float cao = Math.Min(26f, hang.Height - 14f);
            float y = hang.Y + (hang.Height - cao) / 2f;
            if (quaDem)
            {
                VeDoan(g, vung, bd, 24, y, cao, mau, DinhDang.Gio(ca.GioBatDau) + " →", null, false, true);
                VeDoan(g, vung, 0, kt, y, cao, mau, "qua đêm · đến " + DinhDang.Gio(ca.GioKetThuc), "qua đêm", true, false);
            }
            else
            {
                VeDoan(g, vung, bd, kt, y, cao, mau, ca.KhungGio, DinhDang.Gio(ca.GioBatDau), false, false);
            }
        }

        private static void VeDoan(Graphics g, RectangleF vung, double tu, double den, float y, float cao, Color mau,
            string chu, string chuNgan, bool vuongTrai, bool vuongPhai)
        {
            float x0 = X(vung, tu);
            float x1 = X(vung, den);
            if (x1 - x0 < 2f) return;
            Rectangle r = Rectangle.Round(new RectangleF(x0, y, x1 - x0, cao));
            int bo = Math.Max(1, Math.Min(8, Math.Min(r.Height / 2, r.Width / 2)));
            using (SolidBrush b = new SolidBrush(mau))
            {
                using (GraphicsPath p = Theme.TaoDuongBoGoc(r, bo))
                {
                    g.FillPath(b, p);
                }
                // Đầu bị cắt ở mốc 0h/24h vẽ vuông để thấy ca nối tiếp qua đêm.
                if (vuongPhai) g.FillRectangle(b, r.Right - bo, r.Y, bo, r.Height);
                if (vuongTrai) g.FillRectangle(b, r.X, r.Y, bo, r.Height);
            }
            TextFormatFlags co = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix |
                                 TextFormatFlags.SingleLine | TextFormatFlags.NoPadding;
            Color mauChu = UcNhanVien_TienIch.ChuTrenNen(mau);
            foreach (string s in new[] { chu, chuNgan })
            {
                if (string.IsNullOrEmpty(s)) continue;
                Size kt = TextRenderer.MeasureText(g, s, Theme.FontSmallBold, Size.Empty, co);
                if (kt.Width + 14 > r.Width) continue;
                TextRenderer.DrawText(g, s, Theme.FontSmallBold, r, mauChu, co);
                return;
            }
        }

        /// <summary>Đổi con trỏ và tô nền hàng đang rê chuột.</summary>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int i = HangTai(e.Location);
            if (i == _hangDiChuot) return;
            _hangDiChuot = i;
            Cursor = i >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        /// <summary>Bỏ tô nền khi chuột rời biểu đồ.</summary>
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hangDiChuot < 0) return;
            _hangDiChuot = -1;
            Invalidate();
        }

        /// <summary>Chọn ca tại vị trí bấm và phát sự kiện CaDuocChon.</summary>
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int i = HangTai(e.Location);
            if (i < 0) return;
            _maCaChon = _ds[i].MaCa;
            Invalidate();
            EventHandler h = CaDuocChon;
            if (h != null) h(this, EventArgs.Empty);
        }
    }
}
