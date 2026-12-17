using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>Loại hộp thoại / thông báo — quyết định màu và biểu tượng.</summary>
    public enum LoaiHopThoai
    {
        /// <summary>Thông tin chung (xanh dương).</summary>
        ThongTin,

        /// <summary>Thao tác thành công (xanh lá).</summary>
        ThanhCong,

        /// <summary>Cảnh báo (vàng cam).</summary>
        CanhBao,

        /// <summary>Lỗi (đỏ).</summary>
        Loi,

        /// <summary>Câu hỏi xác nhận (cam thương hiệu).</summary>
        XacNhan
    }

    /// <summary>
    /// Hộp thoại thông báo / xác nhận theo phong cách của ứng dụng (thay MessageBox): không viền, đổ bóng,
    /// biểu tượng tròn theo loại, tiêu đề, nội dung tự xuống dòng (cuộn khi quá dài), chân hộp thoại có nút.
    /// Ctrl+C sao chép nội dung. Thường dùng gián tiếp qua <see cref="ThongBao"/>.
    /// </summary>
    public partial class FrmHopThoai : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private LoaiHopThoai _loai = LoaiHopThoai.ThongTin;
        private bool _coNutHuy;
        private bool _nguyHiem;
        private bool _daDatChuNutDongY;

        /// <summary>Khởi tạo hộp thoại thông tin trống (dùng cho trình thiết kế).</summary>
        public FrmHopThoai()
        {
            InitializeComponent();
            CapNhatNut();
        }

        /// <summary>Khởi tạo hộp thoại với nội dung, tiêu đề, loại và có/không có nút Hủy.</summary>
        public FrmHopThoai(string noiDung, string tieuDe, LoaiHopThoai loai, bool coNutHuy)
            : this()
        {
            Loai = loai;
            TieuDe = tieuDe;
            CoNutHuy = coNutHuy;
            NoiDung = noiDung;
        }

        /// <summary>Hiện hộp thoại modal và trả về kết quả (OK khi chọn nút đồng ý).</summary>
        public static DialogResult Hien(IWin32Window chu, string noiDung, string tieuDe, LoaiHopThoai loai, bool coNutHuy)
        {
            using (FrmHopThoai f = new FrmHopThoai(noiDung, tieuDe, loai, coNutHuy))
            {
                if (chu == null)
                {
                    f.StartPosition = FormStartPosition.CenterScreen;
                    return f.ShowDialog();
                }
                return f.ShowDialog(chu);
            }
        }

        /// <summary>Đổ bóng cho cửa sổ không viền.</summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000;
                return cp;
            }
        }

        /// <summary>Loại hộp thoại (màu, biểu tượng, chữ nút mặc định).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LoaiHopThoai Loai
        {
            get { return _loai; }
            set
            {
                _loai = value;
                pnlBieuTuong.Invalidate();
                CapNhatNut();
            }
        }

        /// <summary>Tiêu đề in đậm.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TieuDe
        {
            get { return lblTieuDe.Text; }
            set
            {
                lblTieuDe.Text = value ?? "";
                Text = string.IsNullOrEmpty(value) ? "Thông báo" : value;
            }
        }

        /// <summary>Nội dung thông báo (tự xuống dòng; "\n" để ngắt dòng).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NoiDung
        {
            get { return lblNoiDung.Text; }
            set
            {
                lblNoiDung.Text = value ?? "";
                CanChinhKichThuoc();
            }
        }

        /// <summary>Chữ trên nút đồng ý (mặc định "Đồng ý" khi có nút Hủy, "Đóng" khi không).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ChuNutDongY
        {
            get { return btnDongY.Text; }
            set
            {
                btnDongY.Text = value ?? "";
                _daDatChuNutDongY = !string.IsNullOrEmpty(value);
                CanChinhNut();
            }
        }

        /// <summary>Chữ trên nút hủy (mặc định "Hủy").</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ChuNutHuy
        {
            get { return btnHuy.Text; }
            set
            {
                btnHuy.Text = value ?? "";
                CanChinhNut();
            }
        }

        /// <summary>Có hiện nút Hủy không.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CoNutHuy
        {
            get { return _coNutHuy; }
            set
            {
                _coNutHuy = value;
                CapNhatNut();
            }
        }

        /// <summary>Nút đồng ý màu đỏ và tiêu điểm mặc định ở nút Hủy (thao tác nguy hiểm).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool NutNguyHiem
        {
            get { return _nguyHiem; }
            set
            {
                _nguyHiem = value;
                btnDongY.Kieu = value ? KieuNut.Nguy : KieuNut.ChinhPrimary;
            }
        }

        /// <summary>Lấy màu chính, màu nền nhạt và biểu tượng tương ứng với loại hộp thoại.</summary>
        internal static void LayKieu(LoaiHopThoai loai, out Color mau, out Color nen, out string bieuTuong)
        {
            switch (loai)
            {
                case LoaiHopThoai.ThanhCong:
                    mau = Theme.Success; nen = Theme.SuccessSoft; bieuTuong = Theme.Icon.Dung;
                    break;
                case LoaiHopThoai.CanhBao:
                    mau = Theme.Warning; nen = Theme.WarningSoft; bieuTuong = Theme.Icon.CanhBao;
                    break;
                case LoaiHopThoai.Loi:
                    mau = Theme.Danger; nen = Theme.DangerSoft; bieuTuong = Theme.Icon.Huy;
                    break;
                case LoaiHopThoai.XacNhan:
                    mau = Theme.Primary; nen = Theme.PrimaryTint; bieuTuong = Theme.Icon.CauHoi;
                    break;
                default:
                    mau = Theme.Info; nen = Theme.InfoSoft; bieuTuong = Theme.Icon.ThongTin;
                    break;
            }
        }

        private void CapNhatNut()
        {
            btnHuy.Visible = _coNutHuy;
            if (!_daDatChuNutDongY) btnDongY.Text = _coNutHuy ? "Đồng ý" : "Đóng";
            CancelButton = _coNutHuy ? (IButtonControl)btnHuy : btnDongY;
            CanChinhNut();
        }

        private int DoRongNut(RoundedButton nut, int toiThieu)
        {
            int rong = TextRenderer.MeasureText(nut.Text ?? "", nut.Font).Width + Theme.Scale(this, 40);
            return Math.Max(Theme.Scale(this, toiThieu), rong);
        }

        private void CanChinhNut()
        {
            int le = Theme.Scale(this, 24);
            btnDongY.Width = DoRongNut(btnDongY, 108);
            btnHuy.Width = DoRongNut(btnHuy, 96);
            btnDongY.Left = pnlChan.ClientSize.Width - le - btnDongY.Width;
            btnHuy.Left = btnDongY.Left - Theme.Scale(this, 10) - btnHuy.Width;
        }

        private void CanChinhKichThuoc()
        {
            int rong = ClientSize.Width - lblTieuDe.Left - Theme.Scale(this, 28);
            if (rong < 100) rong = 100;
            lblTieuDe.Width = rong;
            pnlCuon.Width = rong;
            lblNoiDung.MaximumSize = new Size(rong, 0);
            Size can = lblNoiDung.GetPreferredSize(new Size(rong, 0));
            int caoToiDa = Math.Max(Theme.Scale(this, 120), Screen.FromPoint(Cursor.Position).WorkingArea.Height * 55 / 100);
            int cao = can.Height;
            if (cao > caoToiDa)
            {
                lblNoiDung.MaximumSize = new Size(rong - SystemInformation.VerticalScrollBarWidth - Theme.Scale(this, 4), 0);
                cao = caoToiDa;
            }
            pnlCuon.Height = Math.Max(Theme.Scale(this, 20), cao);
            int day = Math.Max(pnlCuon.Bottom, pnlBieuTuong.Bottom) + Theme.Scale(this, 26);
            ClientSize = new Size(ClientSize.Width, day + pnlChan.Height + Padding.Bottom);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CanChinhKichThuoc();
            CanChinhNut();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            try
            {
                switch (_loai)
                {
                    case LoaiHopThoai.Loi: SystemSounds.Hand.Play(); break;
                    case LoaiHopThoai.CanhBao: SystemSounds.Exclamation.Play(); break;
                    case LoaiHopThoai.XacNhan: SystemSounds.Question.Play(); break;
                    default: SystemSounds.Asterisk.Play(); break;
                }
            }
            catch (Exception)
            {
                // Không có âm thanh hệ thống.
            }
            if (_coNutHuy && _nguyHiem) btnHuy.Focus();
            else btnDongY.Focus();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C)
            {
                try
                {
                    Clipboard.SetText(TieuDe + Environment.NewLine + NoiDung);
                }
                catch (Exception)
                {
                    // Bảng nhớ tạm đang bận.
                }
                e.Handled = true;
            }
            base.OnKeyDown(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Theme.BorderStrong))
            {
                e.Graphics.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
        }

        private void pnlBieuTuong_Paint(object sender, PaintEventArgs e)
        {
            Color mau, nen;
            string bieuTuong;
            LayKieu(_loai, out mau, out nen, out bieuTuong);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle khung = new Rectangle(0, 0, pnlBieuTuong.Width - 1, pnlBieuTuong.Height - 1);
            using (SolidBrush b = new SolidBrush(nen)) g.FillEllipse(b, khung);
            g.SmoothingMode = SmoothingMode.None;
            Theme.VeBieuTuong(g, bieuTuong, 15F, new Rectangle(0, 0, pnlBieuTuong.Width, pnlBieuTuong.Height), mau);
        }

        private void pnlChan_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border))
            {
                e.Graphics.DrawLine(p, 0, 0, pnlChan.Width, 0);
            }
        }

        private void KeoCuaSo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
        }
    }
}
