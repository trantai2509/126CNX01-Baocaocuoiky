using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Hộp thoại thêm mới / cập nhật hồ sơ nhân viên: thông tin cá nhân, công việc và lương.
    /// Lưu qua NhanVienBUS (Them/CapNhat); lỗi nghiệp vụ hiện trong vùng báo lỗi màu đỏ.
    /// Thành công → DialogResult.OK và NhanVienDaLuu chứa nhân viên vừa lưu.
    /// </summary>
    public partial class FrmNhanVienChiTiet : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private readonly string _maNV;
        private NhanVien _goc;

        /// <summary>Mở hộp thoại ở chế độ thêm nhân viên mới.</summary>
        public FrmNhanVienChiTiet()
        {
            InitializeComponent();
        }

        /// <summary>Mở hộp thoại ở chế độ cập nhật hồ sơ của nhân viên có mã maNV.</summary>
        public FrmNhanVienChiTiet(string maNV) : this()
        {
            _maNV = string.IsNullOrWhiteSpace(maNV) ? null : maNV.Trim();
        }

        /// <summary>True khi đang thêm mới (không truyền mã nhân viên).</summary>
        public bool LaThemMoi
        {
            get { return _maNV == null; }
        }

        /// <summary>Nhân viên vừa được lưu thành công (null nếu chưa lưu).</summary>
        public NhanVien NhanVienDaLuu { get; private set; }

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

        /// <summary>Nạp danh mục và dữ liệu nhân viên khi mở.</summary>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            ApDungKieu();
            NapDanhMuc();
            if (LaThemMoi)
            {
                KhoiTaoThemMoi();
            }
            else if (!NapNhanVien())
            {
                BeginInvoke(new MethodInvoker(Close));
                return;
            }
            CapNhatLoaiHinh();
        }

        /// <summary>Đưa con trỏ vào ô họ tên.</summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtHoTen.Focus();
            txtHoTen.SelectionStart = txtHoTen.TextLength;
        }

        /// <summary>Viền mảnh quanh cửa sổ.</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Theme.BorderStrong))
            {
                e.Graphics.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
        }

        private void ApDungKieu()
        {
            logo.BieuTuong = Theme.Icon.NhanVien;
            btnDong.BieuTuong = Theme.Icon.DongCuaSo;
            btnLuu.BieuTuong = Theme.Icon.Luu;
            cardCaNhan.BieuTuongTieuDe = Theme.Icon.NguoiDung;
            cardCongViec.BieuTuongTieuDe = Theme.Icon.Luong;
            pnlThan.BackColor = Theme.Background;
            pnlLoi.BackColor = Theme.Background;
            lblLoi.BackColor = Theme.DangerSoft;
            lblLoi.ForeColor = Theme.Danger;
            // Gợi ý chức vụ khi gõ (đặt lúc chạy vì ComboBox gốc là DropDownList).
            cboChucVu.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboChucVu.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        }

        private void NapDanhMuc()
        {
            try
            {
                UcNhanVien_TienIch.NapMucChon(cboGioiTinh, HienThi.DanhSachGioiTinh(), null);
                UcNhanVien_TienIch.NapMucChon(cboTrangThai, HienThi.DanhSachTrangThaiNhanVien(false), null);
                cboBoPhan.BeginUpdate();
                cboBoPhan.Items.Clear();
                foreach (BoPhan bp in new BoPhanBUS().LayTatCa())
                {
                    cboBoPhan.Items.Add(new UcNhanVien_MucChon(bp.MaBP, bp.TenBoPhan));
                }
                cboBoPhan.EndUpdate();
                if (cboBoPhan.Items.Count > 0) cboBoPhan.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void KhoiTaoThemMoi()
        {
            lblTieuDe.Text = "Thêm nhân viên mới";
            lblMoTa.Text = "Nhập hồ sơ cá nhân, công việc và mức lương của nhân viên mới";
            try
            {
                txtMaNV.Text = new NhanVienBUS().TaoMaMoi();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            UcNhanVien_TienIch.ChonGiaTri(cboGioiTinh, GioiTinh.Nam);
            UcNhanVien_TienIch.ChonGiaTri(cboTrangThai, TrangThaiNhanVien.DangLam);
            dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
            dtpNgayVaoLam.Value = DateTime.Today;
            rdoToanThoiGian.Checked = true;
        }

        private bool NapNhanVien()
        {
            NhanVien nv;
            try
            {
                nv = new NhanVienBUS().LayTheoMa(_maNV);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return false;
            }
            if (nv == null)
            {
                ThongBao.Loi("Không tìm thấy nhân viên có mã " + _maNV + ".");
                return false;
            }
            _goc = nv;
            lblTieuDe.Text = "Cập nhật hồ sơ " + nv.MaNV;
            lblMoTa.Text = UcNhanVien_TienIch.NoiChuoi(" · ", nv.HoTen, nv.ChucVu, nv.TenBoPhan);
            txtMaNV.Text = nv.MaNV;
            txtHoTen.Text = nv.HoTen;
            UcNhanVien_TienIch.ChonGiaTri(cboGioiTinh, nv.GioiTinh);
            dtpNgaySinh.Value = NgayHopLe(Convert.ToDateTime(nv.NgaySinh), DateTime.Today.AddYears(-20));
            txtCCCD.Text = nv.CCCD;
            txtDienThoai.Text = nv.SoDienThoai;
            txtEmail.Text = nv.Email;
            txtDiaChi.Text = nv.DiaChi;
            UcNhanVien_TienIch.ChonGiaTri(cboBoPhan, nv.MaBP);
            cboChucVu.Text = nv.ChucVu;
            if (nv.LoaiHinh == LoaiHinhLamViec.BanThoiGian) rdoBanThoiGian.Checked = true;
            else rdoToanThoiGian.Checked = true;
            nudLuongCoBan.Value = UcNhanVien_TienIch.KepGiaTri(nudLuongCoBan, Convert.ToDecimal(nv.LuongCoBan));
            nudLuongTheoGio.Value = UcNhanVien_TienIch.KepGiaTri(nudLuongTheoGio, Convert.ToDecimal(nv.LuongTheoGio));
            nudPhuCap.Value = UcNhanVien_TienIch.KepGiaTri(nudPhuCap, Convert.ToDecimal(nv.PhuCap));
            dtpNgayVaoLam.Value = NgayHopLe(Convert.ToDateTime(nv.NgayVaoLam), DateTime.Today);
            UcNhanVien_TienIch.ChonGiaTri(cboTrangThai, nv.TrangThai);
            txtGhiChu.Text = nv.GhiChu;
            return true;
        }

        private DateTime NgayHopLe(DateTime ngay, DateTime macDinh)
        {
            if (ngay < dtpNgaySinh.MinDate || ngay > dtpNgaySinh.MaxDate || ngay.Year < 1900) return macDinh;
            return ngay;
        }

        private NhanVien DocForm()
        {
            NhanVien nv = _goc != null ? _goc.SaoChep() : new NhanVien();
            nv.MaNV = txtMaNV.Text.Trim();
            nv.HoTen = txtHoTen.Text.Trim();
            object gioiTinh = UcNhanVien_TienIch.GiaTriChon(cboGioiTinh);
            if (gioiTinh is GioiTinh) nv.GioiTinh = (GioiTinh)gioiTinh;
            nv.NgaySinh = dtpNgaySinh.Value.Date;
            nv.CCCD = txtCCCD.Text.Trim();
            nv.SoDienThoai = txtDienThoai.Text.Trim();
            nv.Email = txtEmail.Text.Trim();
            nv.DiaChi = txtDiaChi.Text.Trim();
            nv.MaBP = UcNhanVien_TienIch.GiaTriChon(cboBoPhan) as string;
            nv.ChucVu = cboChucVu.Text.Trim();
            nv.LoaiHinh = rdoBanThoiGian.Checked ? LoaiHinhLamViec.BanThoiGian : LoaiHinhLamViec.ToanThoiGian;
            nv.LuongCoBan = nudLuongCoBan.Value;
            nv.LuongTheoGio = nudLuongTheoGio.Value;
            nv.PhuCap = nudPhuCap.Value;
            nv.NgayVaoLam = dtpNgayVaoLam.Value.Date;
            object trangThai = UcNhanVien_TienIch.GiaTriChon(cboTrangThai);
            if (trangThai is TrangThaiNhanVien) nv.TrangThai = (TrangThaiNhanVien)trangThai;
            nv.GhiChu = txtGhiChu.Text.Trim();
            return nv;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            NhanVien nv = DocForm();
            NhanVienBUS bus = new NhanVienBUS();
            Cursor cu = Cursor.Current;
            btnLuu.Enabled = false;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                IEnumerable<string> loi = bus.KiemTra(nv, LaThemMoi);
                List<string> dsLoi = loi == null ? new List<string>() : loi.Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                if (dsLoi.Count > 0)
                {
                    HienLoi(dsLoi);
                    return;
                }
                if (LaThemMoi) bus.Them(nv);
                else bus.CapNhat(nv);
                NhanVienDaLuu = nv;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (BusinessException ex)
            {
                HienLoi(ex.Message.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList());
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                Cursor.Current = cu;
                if (!IsDisposed) btnLuu.Enabled = true;
            }
        }

        /// <summary>Hiện danh sách lỗi trong vùng báo lỗi (nới cao cửa sổ) và đánh dấu các ô liên quan.</summary>
        private void HienLoi(List<string> dsLoi)
        {
            List<string> dong = dsLoi.Select(s => s.Trim()).Where(s => s.Length > 0).ToList();
            if (dong.Count == 0) dong.Add("Dữ liệu chưa hợp lệ.");
            lblLoi.Text = string.Join("\n", dong.Select(s => "•  " + s));
            int cao = pnlLoi.Padding.Vertical + lblLoi.Padding.Vertical + Math.Min(dong.Count, 6) * 20 + 4;
            if (!pnlLoi.Visible)
            {
                pnlLoi.Height = cao;
                pnlLoi.Visible = true;
                Height += cao;
            }
            else if (pnlLoi.Height != cao)
            {
                Height += cao - pnlLoi.Height;
                pnlLoi.Height = cao;
            }
            DanhDauOLoi(dong);
        }

        private void DanhDauOLoi(List<string> dong)
        {
            KhungNhap dauTien = null;
            bool focusChucVu = false;
            foreach (string s in dong)
            {
                string l = s.ToLowerInvariant();
                KhungNhap k = null;
                if (l.Contains("họ tên") || l.Contains("họ và tên")) k = khungHoTen;
                else if (l.Contains("cccd") || l.Contains("căn cước")) k = khungCCCD;
                else if (l.Contains("điện thoại") || l.Contains("sđt")) k = khungDienThoai;
                else if (l.Contains("email")) k = khungEmail;
                else if (l.Contains("địa chỉ")) k = khungDiaChi;
                else if (l.Contains("phụ cấp")) k = khungPhuCap;
                else if (l.Contains("lương")) k = khungLuong;
                else if (l.Contains("ghi chú")) k = khungGhiChu;
                else if (l.Contains("chức vụ")) focusChucVu = true;
                if (k == null) continue;
                k.CoLoi = true;
                if (dauTien == null) dauTien = k;
            }
            if (dauTien != null && dauTien.Controls.Count > 0)
            {
                Control o = dauTien.Controls[0];
                if (!o.Visible && dauTien.Controls.Count > 1) o = dauTien.Controls[1];
                o.Focus();
            }
            else if (focusChucVu)
            {
                cboChucVu.Focus();
            }
        }

        private void O_TextChanged(object sender, EventArgs e)
        {
            Control o = sender as Control;
            KhungNhap k = o == null ? null : o.Parent as KhungNhap;
            if (k != null && k.CoLoi) k.CoLoi = false;
        }

        private void rdoLoaiHinh_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatLoaiHinh();
        }

        private void CapNhatLoaiHinh()
        {
            bool banThoiGian = rdoBanThoiGian.Checked;
            nudLuongCoBan.Visible = !banThoiGian;
            nudLuongTheoGio.Visible = banThoiGian;
            lblLuong.Text = banThoiGian ? "Lương theo giờ (đ)" : "Lương cơ bản (đ)";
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
