using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Thông báo nhỏ (toast) ở góc dưới phải của cửa sổ: không chiếm tiêu điểm, hiện dần, tự mờ dần sau khoảng 2,5 giây
    /// (giữ nguyên khi rê chuột lên), bấm vào để đóng. Dùng qua <see cref="ThongBao.ThanhCong"/> / <see cref="ThongBao.ThongTin"/>.
    /// </summary>
    public partial class FrmToast : Form
    {
        private const int WS_EX_NOACTIVATE = 0x08000000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int CS_DROPSHADOW = 0x00020000;

        private static readonly List<FrmToast> _dangHien = new List<FrmToast>();

        private LoaiHopThoai _loai = LoaiHopThoai.ThanhCong;
        private int _giaiDoan;
        private DateTime _batDauGiu;
        private Form _chu;

        /// <summary>Thời gian giữ toast (mili giây) trước khi mờ dần.</summary>
        public const int ThoiGianHienMs = 2300;

        /// <summary>Khởi tạo toast (dùng cho trình thiết kế).</summary>
        public FrmToast()
        {
            InitializeComponent();
        }

        /// <summary>Không lấy tiêu điểm khi hiện.</summary>
        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        /// <summary>Cửa sổ công cụ không kích hoạt, có đổ bóng.</summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        /// <summary>Loại toast (màu và biểu tượng).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LoaiHopThoai Loai
        {
            get { return _loai; }
            set { _loai = value; Invalidate(); }
        }

        /// <summary>Nội dung thông báo.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NoiDung
        {
            get { return lblNoiDung.Text; }
            set
            {
                lblNoiDung.Text = value ?? "";
                CanChinh();
            }
        }

        /// <summary>Tạo và hiện toast gắn với form <paramref name="chu"/> (null = góc màn hình chính).</summary>
        public static FrmToast Hien(Form chu, string noiDung, LoaiHopThoai loai)
        {
            FrmToast t = new FrmToast();
            t._loai = loai;
            t._chu = chu;
            t.NoiDung = noiDung ?? "";

            Rectangle vung = TinhVung(chu);
            int le = Theme.Scale(t, 20);
            int y = vung.Bottom - le - t.Height;
            foreach (FrmToast k in _dangHien)
            {
                if (k._chu == chu && !k.IsDisposed) y = Math.Min(y, k.Top - Theme.Scale(t, 10) - t.Height);
            }
            t.Location = new Point(vung.Right - le - t.Width, Math.Max(vung.Top, y));
            t.Opacity = 0;
            _dangHien.Add(t);
            if (chu != null && !chu.IsDisposed && chu.IsHandleCreated) t.Show(chu);
            else t.Show();
            t.tmrHieuUng.Start();
            return t;
        }

        private static Rectangle TinhVung(Form chu)
        {
            if (chu != null && !chu.IsDisposed && chu.Visible && chu.WindowState != FormWindowState.Minimized)
                return chu.RectangleToScreen(chu.ClientRectangle);
            return Screen.PrimaryScreen.WorkingArea;
        }

        private void CanChinh()
        {
            int trai = Theme.Scale(this, 62);
            int phai = Theme.Scale(this, 18);
            int rong = Math.Max(50, ClientSize.Width - trai - phai);
            Size sz = TextRenderer.MeasureText(lblNoiDung.Text, lblNoiDung.Font, new Size(rong, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            int cao = Math.Max(Theme.Scale(this, 60), sz.Height + Theme.Scale(this, 30));
            cao = Math.Min(cao, Theme.Scale(this, 220));
            ClientSize = new Size(ClientSize.Width, cao);
            lblNoiDung.SetBounds(trai, 0, rong, cao);
        }

        private void tmrHieuUng_Tick(object sender, EventArgs e)
        {
            if (_giaiDoan == 0)
            {
                double o = Opacity + 0.14;
                if (o >= 0.97)
                {
                    o = 0.97;
                    _giaiDoan = 1;
                    _batDauGiu = DateTime.Now;
                }
                Opacity = o;
            }
            else if (_giaiDoan == 1)
            {
                if (Bounds.Contains(Cursor.Position)) _batDauGiu = DateTime.Now;
                else if ((DateTime.Now - _batDauGiu).TotalMilliseconds >= ThoiGianHienMs) _giaiDoan = 2;
            }
            else
            {
                double o = Opacity - 0.1;
                if (o <= 0.05)
                {
                    tmrHieuUng.Stop();
                    Close();
                    return;
                }
                Opacity = o;
            }
        }

        private void DongToast_Click(object sender, EventArgs e)
        {
            _giaiDoan = 2;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrHieuUng.Stop();
            _dangHien.Remove(this);
            base.OnFormClosed(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Color mau, nen;
            string bieuTuong;
            FrmHopThoai.LayKieu(_loai, out mau, out nen, out bieuTuong);
            Graphics g = e.Graphics;
            using (Pen p = new Pen(Theme.Border)) g.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            using (SolidBrush b = new SolidBrush(mau)) g.FillRectangle(b, 0, 0, Theme.Scale(this, 4), ClientSize.Height);
            int o = Theme.Scale(this, 32);
            Rectangle ko = new Rectangle(Theme.Scale(this, 18), (ClientSize.Height - o) / 2, o, o);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(nen)) g.FillEllipse(b, ko);
            g.SmoothingMode = SmoothingMode.None;
            Theme.VeBieuTuong(g, bieuTuong, 11F, ko, mau);
        }
    }
}
