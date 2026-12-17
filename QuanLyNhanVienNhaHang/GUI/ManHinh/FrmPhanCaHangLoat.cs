using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Hộp thoại phân ca hàng loạt: chọn nhiều nhân viên × nhiều ca × khoảng ngày (lọc theo thứ trong tuần),
    /// gọi PhanCaBUS.PhanCaHangLoat và hiển thị kết quả ngay trong hộp thoại.
    /// Đóng → DialogResult.OK nếu đã thêm được ít nhất một lượt phân ca.
    /// </summary>
    public partial class FrmPhanCaHangLoat : Form
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private readonly HashSet<string> _daChon = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private List<NhanVien> _dsNhanVien = new List<NhanVien>();
        private Dictionary<string, string> _tenBoPhan = new Dictionary<string, string>();
        private string _maBPMacDinh;
        private DateTime? _tuNgayMacDinh;
        private bool _daThem;
        private bool _dangNap;

        /// <summary>Khởi tạo hộp thoại (mặc định: tất cả bộ phận, tuần kế tiếp).</summary>
        public FrmPhanCaHangLoat()
        {
            InitializeComponent();
        }

        /// <summary>Khởi tạo hộp thoại với bộ phận lọc sẵn và tuần gợi ý (ngày bất kỳ trong tuần).</summary>
        /// <param name="maBP">Mã bộ phận lọc sẵn (null = tất cả).</param>
        /// <param name="ngayTrongTuan">Một ngày trong tuần cần phân ca; khoảng mặc định là thứ Hai → Chủ nhật của tuần đó.</param>
        public FrmPhanCaHangLoat(string maBP, DateTime ngayTrongTuan) : this()
        {
            _maBPMacDinh = maBP;
            _tuNgayMacDinh = ngayTrongTuan.Date;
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
            NapDuLieu();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Theme.BorderStrong))
            {
                e.Graphics.DrawRectangle(p, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_daThem) DialogResult = DialogResult.OK;
            base.OnFormClosing(e);
        }

        private void NapDuLieu()
        {
            _dangNap = true;
            try
            {
                BoPhanBUS boPhanBus = new BoPhanBUS();
                HoTroPhanCa.NapBoPhan(cboBoPhan, boPhanBus.LayTatCa());
                HoTroPhanCa.ChonTheoMa(cboBoPhan, _maBPMacDinh);
                _tenBoPhan = boPhanBus.LayTenTheoMa() ?? new Dictionary<string, string>();
                _dsNhanVien = new NhanVienBUS().LayDangLam() ?? new List<NhanVien>();

                clbCa.Items.Clear();
                foreach (CaLam ca in new CaLamBUS().LayTatCa())
                {
                    string ten = ca.TenCa + "  ·  " + ca.KhungGio + (ca.SoNguoiToiDa > 0 ? "  ·  tối đa " + ca.SoNguoiToiDa + " người" : "");
                    clbCa.Items.Add(new HoTroPhanCa.Muc(ca.MaCa, ten, Theme.MauTuHex(ca.MauHienThi, Theme.Primary)));
                }

                DateTime tu = QuyTac.DauTuan(_tuNgayMacDinh.HasValue ? _tuNgayMacDinh.Value : DateTime.Today.AddDays(7));
                dtpTuNgay.Value = tu;
                dtpDenNgay.Value = tu.AddDays(6);
                foreach (CheckBox c in CacOThu()) c.Checked = true;
                HienDanhSachNhanVien();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                _dangNap = false;
            }
            CapNhatDuKien();
        }

        /// <summary>Hiển thị nhân viên theo bộ phận đang lọc; trạng thái tích được giữ cho mọi bộ phận.</summary>
        private void HienDanhSachNhanVien()
        {
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhan);
            bool cu = _dangNap;
            _dangNap = true;
            clbNhanVien.BeginUpdate();
            try
            {
                clbNhanVien.Items.Clear();
                foreach (NhanVien nv in _dsNhanVien)
                {
                    if (maBP != null && !string.Equals(nv.MaBP, maBP, StringComparison.OrdinalIgnoreCase)) continue;
                    string tenBP;
                    _tenBoPhan.TryGetValue(nv.MaBP ?? "", out tenBP);
                    string ten = nv.MaNV + " – " + nv.HoTen + (string.IsNullOrEmpty(tenBP) ? "" : " · " + tenBP);
                    clbNhanVien.Items.Add(new HoTroPhanCa.Muc(nv.MaNV, ten, Color.Empty), _daChon.Contains(nv.MaNV));
                }
            }
            finally
            {
                clbNhanVien.EndUpdate();
                _dangNap = cu;
            }
        }

        private CheckBox[] CacOThu()
        {
            return new CheckBox[] { chkT2, chkT3, chkT4, chkT5, chkT6, chkT7, chkCN };
        }

        private List<DayOfWeek> CacThuDaChon()
        {
            DayOfWeek[] thu = { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
                                DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday };
            CheckBox[] o = CacOThu();
            List<DayOfWeek> kq = new List<DayOfWeek>();
            for (int i = 0; i < o.Length; i++)
            {
                if (o[i].Checked) kq.Add(thu[i]);
            }
            return kq;
        }

        private List<string> CacCaDaChon()
        {
            return clbCa.CheckedItems.OfType<HoTroPhanCa.Muc>().Select(m => m.Ma).ToList();
        }

        /// <summary>Cập nhật dòng "Dự kiến tối đa N lượt phân ca" và số nhân viên đã chọn.</summary>
        private void CapNhatDuKien()
        {
            if (IsDisposed) return;
            int soNV = _dsNhanVien.Count(nv => _daChon.Contains(nv.MaNV));
            int soCa = clbCa.CheckedItems.Count;
            List<DayOfWeek> thu = CacThuDaChon();
            DateTime tu = dtpTuNgay.Value.Date;
            DateTime den = dtpDenNgay.Value.Date;
            int soNgay = 0;
            for (DateTime d = tu; d <= den && (d - tu).Days < 1000; d = d.AddDays(1))
            {
                if (thu.Contains(d.DayOfWeek)) soNgay++;
            }
            long tong = (long)soNV * soCa * soNgay;
            lblDuKien.Text = "Dự kiến tối đa " + tong.ToString("#,##0", DinhDang.VanHoa) + " lượt phân ca"
                             + "  (" + soNV + " NV × " + soCa + " ca × " + soNgay + " ngày)";
            lblDemNV.Text = "Đã chọn " + soNV + " / " + _dsNhanVien.Count + " nhân viên (đang xem bộ lọc danh sách)";
            btnThucHien.Enabled = tong > 0;
        }

        private void HienLoi(string thongDiep)
        {
            lblLoi.Text = thongDiep ?? "";
        }

        private void cbo_DrawItem(object sender, DrawItemEventArgs e)
        {
            HoTroPhanCa.VeMucCombo(sender, e);
        }

        private void cboBoPhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienDanhSachNhanVien();
        }

        private void clbNhanVien_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_dangNap) return;
            HoTroPhanCa.Muc m = clbNhanVien.Items[e.Index] as HoTroPhanCa.Muc;
            if (m == null) return;
            if (e.NewValue == CheckState.Checked) _daChon.Add(m.Ma);
            else _daChon.Remove(m.Ma);
            HienLoi("");
            CapNhatDuKien();
        }

        private void clbCa_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (_dangNap || !IsHandleCreated) return;
            HienLoi("");
            // CheckedItems chỉ đổi sau sự kiện này → tính lại sau khi WinForms xử lý xong.
            BeginInvoke(new Action(CapNhatDuKien));
        }

        private void btnChonTat_Click(object sender, EventArgs e)
        {
            DatTichTatCa(true);
        }

        private void btnBoChon_Click(object sender, EventArgs e)
        {
            DatTichTatCa(false);
        }

        /// <summary>Tích/bỏ tích mọi nhân viên đang hiển thị (theo bộ phận đang lọc).</summary>
        private void DatTichTatCa(bool tich)
        {
            _dangNap = true;
            try
            {
                for (int i = 0; i < clbNhanVien.Items.Count; i++)
                {
                    HoTroPhanCa.Muc m = clbNhanVien.Items[i] as HoTroPhanCa.Muc;
                    if (m == null) continue;
                    clbNhanVien.SetItemChecked(i, tich);
                    if (tich) _daChon.Add(m.Ma);
                    else _daChon.Remove(m.Ma);
                }
            }
            finally
            {
                _dangNap = false;
            }
            CapNhatDuKien();
        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            if (dtpDenNgay.Value.Date < dtpTuNgay.Value.Date) dtpDenNgay.Value = dtpTuNgay.Value.Date.AddDays(6);
            CapNhatDuKien();
        }

        private void ThayDoiLuaChon(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienLoi("");
            CapNhatDuKien();
        }

        private void btnT2T6_Click(object sender, EventArgs e)
        {
            CheckBox[] o = CacOThu();
            _dangNap = true;
            for (int i = 0; i < o.Length; i++) o[i].Checked = i < 5;
            _dangNap = false;
            CapNhatDuKien();
        }

        private void btnCaTuan_Click(object sender, EventArgs e)
        {
            _dangNap = true;
            foreach (CheckBox c in CacOThu()) c.Checked = true;
            _dangNap = false;
            CapNhatDuKien();
        }

        private void btnThucHien_Click(object sender, EventArgs e)
        {
            HienLoi("");
            List<string> dsNV = _dsNhanVien.Where(nv => _daChon.Contains(nv.MaNV)).Select(nv => nv.MaNV).ToList();
            List<string> dsCa = CacCaDaChon();
            List<DayOfWeek> thu = CacThuDaChon();
            DateTime tu = dtpTuNgay.Value.Date;
            DateTime den = dtpDenNgay.Value.Date;
            if (dsNV.Count == 0) { HienLoi("Vui lòng chọn ít nhất một nhân viên."); return; }
            if (dsCa.Count == 0) { HienLoi("Vui lòng chọn ít nhất một ca làm việc."); return; }
            if (thu.Count == 0) { HienLoi("Vui lòng chọn ít nhất một thứ trong tuần."); return; }
            if (den < tu) { HienLoi("“Đến ngày” phải bằng hoặc sau “Từ ngày”."); return; }

            Cursor cuCursor = Cursor.Current;
            btnThucHien.Enabled = false;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                KetQuaThaoTac kq = new PhanCaBUS().PhanCaHangLoat(dsNV, dsCa, tu, den, thu);
                Cursor.Current = cuCursor;
                HienKetQua(kq);
                if (kq != null && kq.SoThanhCong > 0)
                {
                    _daThem = true;
                    ThongBao.ThanhCong(kq.TomTat);
                }
            }
            catch (BusinessException ex)
            {
                Cursor.Current = cuCursor;
                HienLoi(ex.Message);
            }
            catch (Exception ex)
            {
                Cursor.Current = cuCursor;
                ThongBao.Loi(ex);
            }
            finally
            {
                if (!IsDisposed) CapNhatDuKien();
            }
        }

        private void HienKetQua(KetQuaThaoTac kq)
        {
            if (kq == null) return;
            lblKetQua.Text = "Thành công: " + kq.SoThanhCong + " — Bỏ qua: " + kq.SoBoQua;
            lblKetQua.ForeColor = kq.SoThanhCong > 0 ? Theme.ChipThanhCong.Chu : Theme.ChipCanhBao.Chu;
            if (kq.ChiTiet != null && kq.ChiTiet.Count > 0) txtChiTiet.Lines = kq.ChiTiet.ToArray();
            else txtChiTiet.Text = kq.SoBoQua == 0 ? "Đã thêm đủ mọi lượt phân ca, không có lượt nào bị bỏ qua." : kq.TomTat;
            txtChiTiet.ScrollBars = txtChiTiet.Lines.Length > 4 ? ScrollBars.Vertical : ScrollBars.None;
            txtChiTiet.SelectionStart = 0;
            txtChiTiet.ScrollToCaret();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            DialogResult = _daThem ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }

        private void pnlChan_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border))
            {
                e.Graphics.DrawLine(p, 0, 0, pnlChan.Width, 0);
            }
        }

        private void pnlKetQua_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border))
            {
                e.Graphics.DrawRectangle(p, 0, 0, pnlKetQua.Width - 1, pnlKetQua.Height - 1);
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
