using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Hộp thoại đổi mật khẩu của người dùng đang đăng nhập: mật khẩu hiện tại, mật khẩu mới, nhập lại.
    /// Gọi TaiKhoanBUS.DoiMatKhau; thành công → toast và đóng (DialogResult.OK).
    /// </summary>
    public partial class FrmDoiMatKhau : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public FrmDoiMatKhau()
        {
            InitializeComponent();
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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            string ten = PhienDangNhap.TenDangNhap;
            string hoTen = PhienDangNhap.TaiKhoan != null ? PhienDangNhap.TaiKhoan.HoTen : "";
            lblTaiKhoan.Text = string.IsNullOrEmpty(ten)
                ? "Chưa đăng nhập"
                : "Tài khoản: " + ten + (string.IsNullOrWhiteSpace(hoTen) ? "" : "  ·  " + hoTen.Trim());
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtMatKhauCu.Focus();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Theme.BorderStrong))
            {
                e.Graphics.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string cu = txtMatKhauCu.Text;
            string moi = txtMatKhauMoi.Text;
            string nhapLai = txtNhapLai.Text;
            if (cu.Length == 0) { HienLoi("Vui lòng nhập mật khẩu hiện tại.", khungCu, txtMatKhauCu); return; }
            if (moi.Length == 0) { HienLoi("Vui lòng nhập mật khẩu mới.", khungMoi, txtMatKhauMoi); return; }
            if (nhapLai != moi) { HienLoi("Mật khẩu nhập lại không khớp với mật khẩu mới.", khungNhapLai, txtNhapLai); return; }
            if (moi == cu) { HienLoi("Mật khẩu mới phải khác mật khẩu hiện tại.", khungMoi, txtMatKhauMoi); return; }
            if (!PhienDangNhap.DaDangNhap) { HienLoi("Phiên đăng nhập đã kết thúc, vui lòng đăng nhập lại.", null, null); return; }

            Cursor cuCursor = Cursor.Current;
            btnLuu.Enabled = false;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                new TaiKhoanBUS().DoiMatKhau(PhienDangNhap.TenDangNhap, cu, moi);
                Cursor.Current = cuCursor;
                ThongBao.ThanhCong("Đã đổi mật khẩu thành công.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessException ex)
            {
                Cursor.Current = cuCursor;
                HienLoi(ex.Message, null, null);
            }
            catch (Exception ex)
            {
                Cursor.Current = cuCursor;
                ThongBao.Loi(ex);
            }
            finally
            {
                if (!IsDisposed) btnLuu.Enabled = true;
            }
        }

        private void HienLoi(string thongDiep, KhungNhap khung, TextBox o)
        {
            lblLoi.Text = thongDiep;
            if (khung != null) khung.CoLoi = true;
            if (o != null)
            {
                o.Focus();
                o.SelectAll();
            }
        }

        private void XoaLoi(object sender, EventArgs e)
        {
            if (lblLoi.Text.Length > 0) lblLoi.Text = "";
            khungCu.CoLoi = false;
            khungMoi.CoLoi = false;
            khungNhapLai.CoLoi = false;
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            bool an = !chkHienMatKhau.Checked;
            txtMatKhauCu.UseSystemPasswordChar = an;
            txtMatKhauMoi.UseSystemPasswordChar = an;
            txtNhapLai.UseSystemPasswordChar = an;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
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
