using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>Màn hình đăng nhập. DialogResult.OK khi đăng nhập thành công (đã gọi PhienDangNhap.BatDau).</summary>
    public partial class FrmDangNhap : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;
        private const int CS_DROPSHADOW = 0x00020000;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private static readonly string[] CacTinhNang =
        {
            "Hồ sơ nhân viên & bộ phận",
            "Phân ca & chấm công",
            "Tính lương tự động",
            "Lưu trữ XML · XSD · XSLT"
        };

        private string _tenNhaHang = "Nhà hàng";

        public FrmDangNhap()
        {
            InitializeComponent();
        }

        /// <summary>Tên nhà hàng hiển thị trên dải thương hiệu (đọc từ cấu hình khi mở form).</summary>
        public string TenNhaHang
        {
            get { return _tenNhaHang; }
        }

        /// <summary>Đổ bóng cho cửa sổ không viền.</summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            try
            {
                Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch (Exception)
            {
                // Giữ biểu tượng mặc định.
            }
            try
            {
                CauHinh cfg = new CauHinhBUS().Lay();
                if (cfg != null && !string.IsNullOrWhiteSpace(cfg.TenNhaHang)) _tenNhaHang = cfg.TenNhaHang.Trim();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
            Text = "Đăng nhập — " + _tenNhaHang;
            pnlThuongHieu.Invalidate();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtTen.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string ten = txtTen.Text.Trim();
            string matKhau = txtMatKhau.Text;
            if (ten.Length == 0)
            {
                HienLoi("Vui lòng nhập tên đăng nhập.", khungTen, txtTen);
                return;
            }
            if (matKhau.Length == 0)
            {
                HienLoi("Vui lòng nhập mật khẩu.", khungMatKhau, txtMatKhau);
                return;
            }

            Cursor cu = Cursor.Current;
            btnDangNhap.Enabled = false;
            btnDangNhap.Text = "Đang đăng nhập...";
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                TaiKhoan tk = new TaiKhoanBUS().DangNhap(ten, matKhau);
                if (tk == null)
                {
                    HienLoi("Tên đăng nhập hoặc mật khẩu không đúng.", khungMatKhau, txtMatKhau);
                    return;
                }
                PhienDangNhap.BatDau(tk);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessException ex)
            {
                HienLoi(ex.Message, khungMatKhau, txtMatKhau);
            }
            catch (NotImplementedException)
            {
                HienLoi("Chức năng đăng nhập chưa sẵn sàng (BUS chưa hoàn thiện).", null, txtTen);
            }
            catch (Exception ex)
            {
                Cursor.Current = cu;
                ThongBao.Loi(ex);
            }
            finally
            {
                Cursor.Current = cu;
                if (!IsDisposed)
                {
                    btnDangNhap.Enabled = true;
                    btnDangNhap.Text = "Đăng nhập";
                }
            }
        }

        private void HienLoi(string thongDiep, QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khung, TextBox o)
        {
            lblLoi.Text = thongDiep;
            if (o != null)
            {
                o.Focus();
                o.SelectAll();
            }
            if (khung != null)
            {
                khung.CoLoi = true;
                khung.Invalidate();
            }
            System.Media.SystemSounds.Beep.Play();
        }

        private void XoaLoi(object sender, EventArgs e)
        {
            if (lblLoi.Text.Length > 0) lblLoi.Text = "";
            khungTen.CoLoi = false;
            khungMatKhau.CoLoi = false;
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void KeoCuaSo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
        }

        private void pnlDangNhap_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.BorderStrong))
            {
                int w = pnlDangNhap.Width - 1;
                int h = pnlDangNhap.Height - 1;
                e.Graphics.DrawLine(p, 0, 0, w, 0);
                e.Graphics.DrawLine(p, w, 0, w, h);
                e.Graphics.DrawLine(p, 0, h, w, h);
            }
        }

        private void pnlThuongHieu_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = pnlThuongHieu.ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0) return;

            using (LinearGradientBrush b = new LinearGradientBrush(r, Theme.Primary, Theme.PrimaryPressed, 60F))
            {
                g.FillRectangle(b, r);
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(Color.FromArgb(22, Color.White)))
            {
                g.FillEllipse(b, r.Width - S(190), r.Height - S(250), S(360), S(360));
                g.FillEllipse(b, -S(100), -S(120), S(250), S(250));
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(14, Color.White)))
            {
                g.FillEllipse(b, r.Width - S(120), S(120), S(150), S(150));
            }

            int x = S(48);
            int rong = r.Width - 2 * x;

            Rectangle logo = new Rectangle(x, S(56), S(56), S(56));
            using (GraphicsPath p = Theme.TaoDuongBoGoc(logo, S(14)))
            using (SolidBrush b = new SolidBrush(Color.White))
            {
                g.FillPath(b, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            Theme.VeBieuTuong(g, Theme.Icon.Logo, 20F, logo, Theme.Primary);

            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            using (StringFormat sf = new StringFormat())
            using (SolidBrush trang = new SolidBrush(Color.White))
            using (SolidBrush trangMo = new SolidBrush(Color.FromArgb(225, Color.White)))
            using (SolidBrush trangMo2 = new SolidBrush(Color.FromArgb(165, Color.White)))
            {
                sf.Trimming = StringTrimming.EllipsisWord;
                Font fTen = Theme.LayFont("Segoe UI Semibold", 21F);
                SizeF coTen = g.MeasureString(_tenNhaHang, fTen, rong, sf);
                float caoTen = Math.Min(coTen.Height, fTen.GetHeight(g) * 2F + 2F);
                float y = S(134);
                g.DrawString(_tenNhaHang, fTen, trang, new RectangleF(x, y, rong, caoTen), sf);
                y += caoTen + S(4);
                g.DrawString("Hệ thống quản lý nhân viên nhà hàng", Theme.LayFont("Segoe UI", 10.5F), trangMo,
                    new RectangleF(x + 1, y, rong, S(44)), sf);

                Font fTinhNang = Theme.LayFont("Segoe UI", 10.5F);
                int dong = S(38);
                int yTinhNang = r.Height - S(64) - dong * CacTinhNang.Length;
                using (SolidBrush nenTick = new SolidBrush(Color.FromArgb(48, Color.White)))
                {
                    for (int i = 0; i < CacTinhNang.Length; i++)
                    {
                        int yi = yTinhNang + i * dong;
                        Rectangle vong = new Rectangle(x, yi + (dong - S(26)) / 2, S(26), S(26));
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.FillEllipse(nenTick, vong);
                        g.SmoothingMode = SmoothingMode.None;
                        Theme.VeBieuTuong(g, Theme.Icon.Dung, 9F, vong, Color.White);
                        using (StringFormat sfDong = new StringFormat())
                        {
                            sfDong.LineAlignment = StringAlignment.Center;
                            sfDong.Trimming = StringTrimming.EllipsisCharacter;
                            sfDong.FormatFlags = StringFormatFlags.NoWrap;
                            g.DrawString(CacTinhNang[i], fTinhNang, trang, new RectangleF(x + S(38), yi, rong - S(38), dong), sfDong);
                        }
                    }
                }
                g.DrawString("© 2026  ·  Phiên bản 1.0", Theme.FontSmall, trangMo2, new PointF(x, r.Height - S(40)));
            }
        }

        private int S(int px)
        {
            return Theme.Scale(this, px);
        }
    }
}
