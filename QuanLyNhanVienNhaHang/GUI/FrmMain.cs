using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;
using QuanLyNhanVienNhaHang.GUI.ManHinh;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Cửa sổ chính (khung sườn): thanh menu tối bên trái theo quyền của người dùng, thanh tiêu đề
    /// (tiêu đề + mô tả màn hình, ngày giờ, đổi mật khẩu), vùng nội dung nạp các màn hình (tạo khi cần, giữ lại để dùng tiếp)
    /// và thanh trạng thái (thư mục dữ liệu, số file XML hợp lệ). F5 tải lại, Ctrl+1..9 chuyển nhanh.
    /// </summary>
    public partial class FrmMain : Form
    {
        private readonly Dictionary<string, UcBase> _manHinh = new Dictionary<string, UcBase>();
        private string _chucNangHienTai;
        private string _tenNhaHang = "Nhà hàng";

        public FrmMain()
        {
            InitializeComponent();
            ttGoiY.SetToolTip(btnDangXuat, "Đăng xuất");
            ttGoiY.SetToolTip(btnDoiMatKhau, "Đổi mật khẩu đăng nhập");
        }

        /// <summary>true khi người dùng chọn Đăng xuất (Program sẽ hiện lại màn hình đăng nhập).</summary>
        public bool DangXuat { get; private set; }

        /// <summary>Màn hình đang hiển thị trong vùng nội dung (null khi chưa mở màn hình nào).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UcBase ManHinhHienTai { get; private set; }

        /// <summary>Mã chức năng (BUS.ChucNang) của màn hình đang hiển thị.</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ChucNangHienTai
        {
            get { return _chucNangHienTai; }
        }

        /// <summary>Hiển thị màn hình của chức năng (mã trong BUS.ChucNang).</summary>
        public void ChuyenManHinh(string chucNang)
        {
            if (string.IsNullOrEmpty(chucNang)) return;
            if (!PhienDangNhap.CoQuyen(chucNang))
            {
                ThongBao.CanhBao("Bạn không có quyền truy cập chức năng \"" + ChucNang.TieuDe(chucNang) + "\".");
                return;
            }

            UcBase uc;
            if (!_manHinh.TryGetValue(chucNang, out uc))
            {
                try
                {
                    uc = TaoManHinh(chucNang);
                }
                catch (Exception ex)
                {
                    ThongBao.Loi(ex);
                    return;
                }
                if (uc == null) return;
                uc.Dock = DockStyle.Fill;
                uc.Visible = false;
                uc.YeuCauChuyenManHinh += ManHinh_YeuCauChuyenManHinh;
                _manHinh[chucNang] = uc;
                pnlNoiDung.Controls.Add(uc);
            }

            pnlNoiDung.SuspendLayout();
            foreach (Control c in pnlNoiDung.Controls)
            {
                if (!ReferenceEquals(c, uc)) c.Visible = false;
            }
            uc.Visible = true;
            uc.BringToFront();
            pnlNoiDung.ResumeLayout(true);

            ManHinhHienTai = uc;
            _chucNangHienTai = chucNang;
            foreach (SidebarButton nut in CacNutMenu()) nut.DangChon = nut.MaChucNang == chucNang;
            CapNhatTieuDe();
            NapDuLieu(uc);
        }

        /// <summary>Tải lại dữ liệu màn hình hiện tại và kiểm tra lại các file XML (phím F5).</summary>
        public void TaiLaiManHinh()
        {
            bool ok = ManHinhHienTai == null || NapDuLieu(ManHinhHienTai);
            CapNhatThanhTrangThai();
            if (ok) ThongBao.ThongTin("Đã làm mới dữ liệu.");
        }

        #region Khởi tạo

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
            NapThongTinNhaHang();
            NapNguoiDung();
            ApDungPhanQuyen();
            CapNhatDongHo();
            tmrDongHo.Start();

            if (ManHinhHienTai == null)
            {
                SidebarButton dau = CacNutDuocPhep().FirstOrDefault();
                if (dau != null) ChuyenManHinh(dau.MaChucNang);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (DesignMode) return;
            BeginInvoke(new Action(CapNhatThanhTrangThai));
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            tmrDongHo.Stop();
            base.OnFormClosed(e);
        }

        private static UcBase TaoManHinh(string chucNang)
        {
            switch (chucNang)
            {
                case ChucNang.TongQuan: return new UcTongQuan();
                case ChucNang.NhanVien: return new UcNhanVien();
                case ChucNang.BoPhan: return new UcBoPhan();
                case ChucNang.CaLam: return new UcCaLam();
                case ChucNang.PhanCa: return new UcPhanCa();
                case ChucNang.ChamCong: return new UcChamCong();
                case ChucNang.Luong: return new UcLuong();
                case ChucNang.ThongKe: return new UcThongKe();
                case ChucNang.CongCuXml: return new UcCongCuXml();
                case ChucNang.CaiDat: return new UcCaiDat();
                default: return null;
            }
        }

        private void NapThongTinNhaHang()
        {
            string ten = "Nhà hàng";
            try
            {
                CauHinh cfg = new CauHinhBUS().Lay();
                if (cfg != null && !string.IsNullOrWhiteSpace(cfg.TenNhaHang)) ten = cfg.TenNhaHang.Trim();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
            _tenNhaHang = ten;
            lblTenNhaHang.Text = RutGonTen(ten);
            ttGoiY.SetToolTip(lblTenNhaHang, ten);
            Text = "Quản lý nhân viên — " + ten;
        }

        private string RutGonTen(string ten)
        {
            string s = ten;
            foreach (string phanCach in new[] { " - ", " – ", " — ", " | ", ",", "(" })
            {
                int i = s.IndexOf(phanCach, StringComparison.Ordinal);
                if (i > 0) s = s.Substring(0, i);
            }
            s = s.Trim();
            int rong = TextRenderer.MeasureText(s, lblTenNhaHang.Font).Width;
            if (rong > lblTenNhaHang.Width && s.StartsWith("Nhà hàng ", StringComparison.OrdinalIgnoreCase) && s.Length > 9)
                s = s.Substring(9).Trim();
            return s.Length == 0 ? ten : s;
        }

        private void NapNguoiDung()
        {
            TaiKhoan tk = PhienDangNhap.TaiKhoan;
            if (tk == null)
            {
                avtNguoiDung.HoTen = "";
                lblHoTen.Text = "";
                lblVaiTro.Text = "";
                return;
            }
            string hoTen = string.IsNullOrWhiteSpace(tk.HoTen) ? tk.TenDangNhap : tk.HoTen.Trim();
            avtNguoiDung.HoTen = hoTen;
            lblHoTen.Text = hoTen;
            lblVaiTro.Text = tk.VaiTro.Ten() + " · " + tk.TenDangNhap;
            ttGoiY.SetToolTip(lblHoTen, hoTen + " (" + tk.TenDangNhap + ")");
        }

        private IEnumerable<SidebarButton> CacNutMenu()
        {
            return pnlMenu.Controls.OfType<SidebarButton>();
        }

        private List<SidebarButton> CacNutDuocPhep()
        {
            return CacNutMenu().Where(n => PhienDangNhap.CoQuyen(n.MaChucNang)).ToList();
        }

        private void ApDungPhanQuyen()
        {
            pnlMenu.SuspendLayout();
            bool coHeThong = false;
            int stt = 0;
            foreach (SidebarButton nut in CacNutMenu())
            {
                bool duoc = PhienDangNhap.CoQuyen(nut.MaChucNang);
                nut.Visible = duoc;
                if (!duoc) continue;
                stt++;
                ttGoiY.SetToolTip(nut, stt <= 9 ? nut.Text + "  (Ctrl+" + stt + ")" : nut.Text);
                if (nut.MaChucNang == ChucNang.CongCuXml || nut.MaChucNang == ChucNang.CaiDat) coHeThong = true;
            }
            lblNhomHeThong.Visible = coHeThong;
            pnlMenu.ResumeLayout(true);
        }

        #endregion

        #region Điều hướng

        private bool NapDuLieu(UcBase uc)
        {
            Cursor cu = Cursor.Current;
            bool ok = true;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                uc.TaiDuLieu();
            }
            catch (Exception ex)
            {
                ok = false;
                Cursor.Current = cu;
                ThongBao.Loi(ex);
            }
            finally
            {
                Cursor.Current = cu;
            }
            CapNhatTieuDe();
            return ok;
        }

        private void CapNhatTieuDe()
        {
            UcBase uc = ManHinhHienTai;
            if (uc == null) return;
            string tieuDe = uc.TieuDe;
            lblTieuDe.Text = string.IsNullOrEmpty(tieuDe) ? ChucNang.TieuDe(_chucNangHienTai) : tieuDe;
            lblMoTa.Text = uc.MoTa ?? "";
        }

        private void ManHinh_YeuCauChuyenManHinh(object sender, string chucNang)
        {
            if (IsHandleCreated) BeginInvoke(new Action(() => ChuyenManHinh(chucNang)));
            else ChuyenManHinh(chucNang);
        }

        private void menu_Click(object sender, EventArgs e)
        {
            SidebarButton nut = sender as SidebarButton;
            if (nut == null) return;
            if (nut.MaChucNang == _chucNangHienTai && ManHinhHienTai != null) return;
            ChuyenManHinh(nut.MaChucNang);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F5)
            {
                TaiLaiManHinh();
                return true;
            }
            if ((keyData & Keys.Modifiers) == Keys.Control)
            {
                Keys phim = keyData & Keys.KeyCode;
                int so = -1;
                if (phim >= Keys.D1 && phim <= Keys.D9) so = phim - Keys.D1;
                else if (phim >= Keys.NumPad1 && phim <= Keys.NumPad9) so = phim - Keys.NumPad1;
                if (so >= 0)
                {
                    List<SidebarButton> ds = CacNutDuocPhep();
                    if (so < ds.Count) ChuyenManHinh(ds[so].MaChucNang);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        #endregion

        #region Thanh tiêu đề, thanh trạng thái

        private void CapNhatDongHo()
        {
            string s = DateTime.Now.ToString("dddd, dd/MM/yyyy · HH:mm", DinhDang.VanHoa);
            if (s.Length > 0) s = char.ToUpper(s[0], DinhDang.VanHoa) + s.Substring(1);
            if (lblThoiGian.Text != s) lblThoiGian.Text = s;
        }

        private void tmrDongHo_Tick(object sender, EventArgs e)
        {
            CapNhatDongHo();
        }

        private void CapNhatThanhTrangThai()
        {
            try
            {
                XmlDataContext ctx = XmlDataContext.Current;
                if (ctx == null)
                {
                    lblThuMuc.Text = "Chưa khởi tạo thư mục dữ liệu";
                    lblXml.Text = "";
                    return;
                }
                lblThuMuc.Text = "Thư mục dữ liệu:  " + ctx.ThuMucDuLieu;
                ttGoiY.SetToolTip(lblThuMuc, ctx.ThuMucDuLieu);

                Dictionary<string, List<LoiXml>> ketQua = ctx.KiemTraToanBo();
                List<KeyValuePair<string, List<LoiXml>>> coLoi = ketQua == null
                    ? new List<KeyValuePair<string, List<LoiXml>>>()
                    : ketQua.Where(kv => kv.Value != null && kv.Value.Count > 0).ToList();
                int tong = Math.Max(8, ketQua == null ? 0 : ketQua.Count);
                int hopLe = Math.Max(0, tong - coLoi.Count);
                string trangThaiSql = KiemTraCoMdfSql(ctx.ThuMucGoc) ? "  ·  SQL CSDL sẵn sàng" : "";
                lblXml.Text = "●  " + hopLe + "/" + tong + " file XML hợp lệ" + trangThaiSql;
                lblXml.ForeColor = coLoi.Count == 0 ? Theme.Success : Theme.Warning;
                ttGoiY.SetToolTip(lblXml, coLoi.Count == 0
                    ? "Tất cả file dữ liệu đều hợp lệ theo lược đồ XSD."
                    : string.Join(Environment.NewLine, coLoi.Select(kv => kv.Key + ": " + kv.Value.Count + " lỗi")));
            }
            catch (Exception ex)
            {
                lblXml.Text = "●  Không kiểm tra được dữ liệu XML";
                lblXml.ForeColor = Theme.Danger;
                ttGoiY.SetToolTip(lblXml, ex.Message);
            }
        }

        private static bool KiemTraCoMdfSql(string thuMucGoc)
        {
            if (string.IsNullOrWhiteSpace(thuMucGoc)) return false;
            var cur = new System.IO.DirectoryInfo(System.IO.Path.GetFullPath(thuMucGoc));
            for (int i = 0; i < 4 && cur != null; i++, cur = cur.Parent)
            {
                if (System.IO.File.Exists(System.IO.Path.Combine(cur.FullName, "Database", "QLNV_SenVang_Primary.mdf")))
                    return true;
            }
            return false;
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (FrmDoiMatKhau f = new FrmDoiMatKhau())
            {
                f.ShowDialog(this);
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (!ThongBao.XacNhan("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Đăng xuất", "Đăng xuất", false)) return;
            DangXuat = true;
            PhienDangNhap.KetThuc();
            Close();
        }

        private void pnlTieuDe_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border))
            {
                e.Graphics.DrawLine(p, 0, pnlTieuDe.Height - 1, pnlTieuDe.Width, pnlTieuDe.Height - 1);
            }
        }

        private void pnlTrangThai_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border))
            {
                e.Graphics.DrawLine(p, 0, 0, pnlTrangThai.Width, 0);
            }
        }

        private void pnlNguoiDung_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (Pen p = new Pen(Theme.SidebarHover))
            {
                g.DrawLine(p, Theme.Scale(this, 16), 0, pnlNguoiDung.Width - Theme.Scale(this, 16), 0);
            }
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int le = Theme.Scale(this, 12);
            Rectangle the = new Rectangle(le, Theme.Scale(this, 10), pnlNguoiDung.Width - 2 * le - 1, Theme.Scale(this, 60));
            using (GraphicsPath p = Theme.TaoDuongBoGoc(the, Theme.Scale(this, 10)))
            using (SolidBrush b = new SolidBrush(Theme.SidebarHover))
            {
                g.FillPath(b, p);
            }
        }

        #endregion
    }
}
