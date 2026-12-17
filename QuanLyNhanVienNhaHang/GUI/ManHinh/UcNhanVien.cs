using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Quản lý nhân viên — tìm kiếm/lọc, danh sách dạng lưới, thẻ hồ sơ bên phải (thông tin cá nhân,
    /// công việc, chấm công tháng này, lương gần đây) và các thao tác thêm, sửa, xóa, in danh sách, xuất Excel.
    /// </summary>
    public partial class UcNhanVien : UcBase
    {
        /// <summary>Độ rộng thanh công cụ (px) dưới mức này thì các nút phụ chỉ hiện biểu tượng.</summary>
        private const int NguongRutGon = 1540;

        private readonly Dictionary<RoundedButton, string> _chuNut = new Dictionary<RoundedButton, string>();
        private readonly Dictionary<RoundedButton, int> _rongNut = new Dictionary<RoundedButton, int>();
        private Dictionary<string, DongTongHopChamCong> _chamCong = new Dictionary<string, DongTongHopChamCong>();
        private List<NhanVien> _dsHienThi = new List<NhanVien>();
        private int _tongSo;
        private bool _dangNap;
        private bool _duocSua;
        private int _cheDoNut = -1;

        /// <summary>Khởi tạo màn hình (dữ liệu được nạp trong TaiDuLieu).</summary>
        public UcNhanVien()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            GridHelper.ApDung(dgvNhanVien);
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            GridHelper.DinhDangNgay(colNgaySinh);
            GridHelper.DinhDangNgay(colNgayVaoLam);
            GridHelper.DinhDangTien(colMucLuong);
            GridHelper.CanGiua(colGioiTinh);
            GridHelper.ChipCot(dgvNhanVien, colTrangThai.Name, UcNhanVien_TienIch.MauChipTrangThai);
            GridHelper.TrangThaiRong(dgvNhanVien, "Không tìm thấy nhân viên phù hợp với bộ lọc");
            GridHelper.BatVeDemDoi(pnlCuonChiTiet);

            khungTimKiem.BieuTuong = Theme.Icon.TimKiem;
            btnThem.BieuTuong = Theme.Icon.Them;
            btnSua.BieuTuong = Theme.Icon.Sua;
            btnXoa.BieuTuong = Theme.Icon.Xoa;
            btnDanhSach.BieuTuong = Theme.Icon.In;
            btnXuatExcel.BieuTuong = Theme.Icon.Xuat;
            btnXuatXml.BieuTuong = Theme.Icon.Xml;
            btnLamMoi.BieuTuong = Theme.Icon.LamMoi;
            cardDanhSach.BieuTuongTieuDe = Theme.Icon.DanhSach;
            cardChiTiet.BieuTuongTieuDe = Theme.Icon.NguoiDung;

            foreach (RoundedButton b in new[] { btnThem, btnSua, btnXoa, btnDanhSach, btnXuatExcel, btnXuatXml, btnLamMoi })
            {
                _chuNut[b] = b.Text;
                _rongNut[b] = b.Width;
            }
            HienThiChiTiet(null);
        }

        /// <summary>Tiêu đề màn hình.</summary>
        public override string TieuDe
        {
            get { return "Quản lý nhân viên"; }
        }

        /// <summary>Mô tả ngắn của màn hình.</summary>
        public override string MoTa
        {
            get { return "Thêm, sửa, xóa, tìm kiếm và xem hồ sơ nhân viên"; }
        }

        /// <summary>Nạp lại bộ lọc, danh sách và số liệu chấm công tháng này; giữ nguyên nhân viên đang chọn.</summary>
        public override void TaiDuLieu()
        {
            NapLai(MaDangChon(), false);
        }

        /// <summary>Phím tắt: Ctrl+F tìm kiếm, Ctrl+N thêm nhân viên, F5 làm mới.</summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.F))
            {
                txtTimKiem.Focus();
                txtTimKiem.SelectAll();
                return true;
            }
            if (keyData == (Keys.Control | Keys.N) && _duocSua)
            {
                ThemNhanVien();
                return true;
            }
            if (keyData == Keys.F5)
            {
                TaiDuLieu();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        #region Nạp dữ liệu

        private void NapLai(string maChon, bool boLocNeuAn)
        {
            _duocSua = DuocSua(ChucNang.NhanVien);
            _dangNap = true;
            try
            {
                NapBoPhan();
                if (cboTrangThai.Items.Count == 0)
                    UcNhanVien_TienIch.NapMucChon(cboTrangThai, HienThi.DanhSachTrangThaiNhanVien(true), "Tất cả trạng thái");
                if (cboLoaiHinh.Items.Count == 0)
                    UcNhanVien_TienIch.NapMucChon(cboLoaiHinh, HienThi.DanhSachLoaiHinh(true), "Tất cả loại hình");
                _tongSo = new NhanVienBUS().LayTatCa().Count;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                _dangNap = false;
            }
            _chamCong = TaiChamCongThangNay();
            btnThem.Visible = _duocSua;
            btnSua.Visible = _duocSua;
            btnXoa.Visible = _duocSua;
            _cheDoNut = -1;
            CanChinhThanhCongCu();
            TimKiem(maChon);

            if (boLocNeuAn && !string.IsNullOrEmpty(maChon) && !ChonNhanVien(maChon))
            {
                // Bộ lọc đang ẩn nhân viên vừa lưu: bỏ lọc để người dùng thấy ngay.
                _dangNap = true;
                try
                {
                    txtTimKiem.Text = "";
                    if (cboBoPhan.Items.Count > 0) cboBoPhan.SelectedIndex = 0;
                    if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;
                    if (cboLoaiHinh.Items.Count > 0) cboLoaiHinh.SelectedIndex = 0;
                }
                finally
                {
                    _dangNap = false;
                }
                TimKiem(maChon);
            }
        }

        private void NapBoPhan()
        {
            object maCu = UcNhanVien_TienIch.GiaTriChon(cboBoPhan);
            cboBoPhan.BeginUpdate();
            try
            {
                cboBoPhan.Items.Clear();
                cboBoPhan.Items.Add(new UcNhanVien_MucChon(null, "Tất cả bộ phận"));
                foreach (BoPhan bp in new BoPhanBUS().LayTatCa())
                {
                    cboBoPhan.Items.Add(new UcNhanVien_MucChon(bp.MaBP, bp.TenBoPhan));
                }
            }
            finally
            {
                cboBoPhan.EndUpdate();
            }
            UcNhanVien_TienIch.ChonGiaTri(cboBoPhan, maCu);
        }

        private static Dictionary<string, DongTongHopChamCong> TaiChamCongThangNay()
        {
            Dictionary<string, DongTongHopChamCong> kq = new Dictionary<string, DongTongHopChamCong>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DateTime homNay = DateTime.Today;
                IEnumerable<DongTongHopChamCong> ds = new ChamCongBUS().TongHopThang(homNay.Month, homNay.Year, null);
                if (ds != null)
                {
                    foreach (DongTongHopChamCong d in ds)
                    {
                        if (d != null && !string.IsNullOrEmpty(d.MaNV)) kq[d.MaNV] = d;
                    }
                }
            }
            catch (Exception)
            {
                // Số liệu phụ của thẻ hồ sơ: lỗi ở đây không được chặn màn hình chính.
            }
            return kq;
        }

        private void TimKiem(string maGiuLai)
        {
            tmrTimKiem.Stop();
            List<NhanVien> ds;
            try
            {
                object tt = UcNhanVien_TienIch.GiaTriChon(cboTrangThai);
                object lh = UcNhanVien_TienIch.GiaTriChon(cboLoaiHinh);
                ds = new NhanVienBUS().TimKiem(txtTimKiem.Text.Trim(),
                    UcNhanVien_TienIch.GiaTriChon(cboBoPhan) as string,
                    tt is TrangThaiNhanVien ? (TrangThaiNhanVien)tt : (TrangThaiNhanVien?)null,
                    lh is LoaiHinhLamViec ? (LoaiHinhLamViec)lh : (LoaiHinhLamViec?)null);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                ds = null;
            }
            if (ds == null) ds = new List<NhanVien>();

            _dsHienThi = ds ?? new List<NhanVien>();
            _dangNap = true;
            try
            {
                dgvNhanVien.DataSource = _dsHienThi;
                CanChinhCot();
                if (!ChonNhanVien(maGiuLai))
                {
                    if (ds.Count > 0) ChonNhanVien(ds[0].MaNV);
                    else dgvNhanVien.ClearSelection();
                }
            }
            finally
            {
                _dangNap = false;
            }
            lblTongSo.Text = "Hiển thị " + ds.Count + "/" + Math.Max(_tongSo, ds.Count) + " nhân viên";
            HienThiChiTiet(NhanVienDangChon());
        }

        private NhanVien NhanVienDangChon()
        {
            return UcNhanVien_TienIch.DongDangChon(dgvNhanVien) as NhanVien;
        }

        private string MaDangChon()
        {
            NhanVien nv = NhanVienDangChon();
            return nv == null ? null : nv.MaNV;
        }

        private bool ChonNhanVien(string ma)
        {
            if (string.IsNullOrEmpty(ma)) return false;
            return UcNhanVien_TienIch.ChonDong(dgvNhanVien,
                o => o is NhanVien && string.Equals(((NhanVien)o).MaNV, ma, StringComparison.OrdinalIgnoreCase));
        }

        #endregion

        #region Thẻ hồ sơ

        private void HienThiChiTiet(NhanVien nv)
        {
            bool co = nv != null;
            btnSua.Enabled = co;
            btnXoa.Enabled = co;
            lblChonNhanVien.Visible = !co;
            pnlCuonChiTiet.Visible = co;
            if (!co) return;

            avatar.HoTen = nv.HoTen;
            avatar.MauNen = Theme.MauAvatar(nv.HoTen);
            lblHoTen.Text = nv.HoTen;
            lblChucVu.Text = UcNhanVien_TienIch.NoiChuoi(" · ", nv.ChucVu, nv.TenBoPhan);
            Theme.ChipColors mau = Theme.MauTrangThai(nv.TrangThai);
            badgeTrangThai.Text = nv.TenTrangThai;
            badgeTrangThai.MauNen = mau.Nen;
            badgeTrangThai.MauChu = mau.Chu;

            DateTime homNay = DateTime.Today;
            DateTime ngaySinh = Convert.ToDateTime(nv.NgaySinh);
            DateTime ngayVao = Convert.ToDateTime(nv.NgayVaoLam);
            decimal phuCap = Convert.ToDecimal(nv.PhuCap);
            int tuoi = Convert.ToInt32(nv.Tuoi);

            UcNhanVien_BangThongTin b = bangThongTin;
            b.XoaHet();
            b.ThemTieuDe("Thông tin cá nhân");
            b.ThemDong("Mã nhân viên", nv.MaNV);
            b.ThemDong("Giới tính", UcNhanVien_TienIch.NoiChuoi(" · ", nv.TenGioiTinh, tuoi > 0 ? tuoi + " tuổi" : null));
            b.ThemDong("Ngày sinh", ngaySinh.Year > 1900 ? DinhDang.Ngay(ngaySinh) : null);
            b.ThemDong("CCCD", nv.CCCD);
            b.ThemDong("Điện thoại", nv.SoDienThoai);
            b.ThemDong("Email", nv.Email);
            b.ThemDong("Địa chỉ", nv.DiaChi);
            b.ThemTieuDe("Công việc & lương");
            b.ThemDong("Ngày vào làm", ngayVao.Year > 1900
                ? DinhDang.Ngay(ngayVao) + " · " + UcNhanVien_TienIch.ThamNien(ngayVao, homNay)
                : null);
            b.ThemDong("Loại hình", nv.TenLoaiHinh);
            b.ThemDong("Mức lương", nv.MucLuongHienThi);
            b.ThemDong("Phụ cấp", phuCap > 0 ? DinhDang.Tien(phuCap) : "Không có");
            b.ThemDong("Ghi chú", nv.GhiChu);
            ThemChamCong(b, nv, homNay);
            ThemLuongGanDay(b, nv);
            b.CapNhat();
            pnlCuonChiTiet.AutoScrollPosition = Point.Empty;
        }

        private void ThemChamCong(UcNhanVien_BangThongTin b, NhanVien nv, DateTime homNay)
        {
            b.ThemTieuDe("Chấm công tháng " + homNay.Month + "/" + homNay.Year);
            DongTongHopChamCong d;
            if (!_chamCong.TryGetValue(nv.MaNV ?? "", out d) || d == null || Convert.ToInt32(d.SoCaPhan) == 0)
            {
                b.ThemGhiChu("Chưa có ca nào được phân trong tháng này.");
                return;
            }
            int phan = Convert.ToInt32(d.SoCaPhan);
            int diLam = Convert.ToInt32(d.SoCaDiLam);
            int dungGio = Convert.ToInt32(d.DungGio);
            int nghi = Convert.ToInt32(d.NghiCoPhep) + Convert.ToInt32(d.NghiKhongPhep);
            b.ThemOSo(diLam + "/" + phan, "Ca đi làm", Theme.Primary);
            b.ThemOSo(diLam > 0 ? Math.Round(dungGio * 100m / diLam).ToString("0") + "%" : "–", "Đúng giờ", Theme.Success);
            b.ThemOSo(Convert.ToInt32(d.DiMuon).ToString(), "Đi muộn", Theme.Warning);
            b.ThemOSo(nghi.ToString(), "Nghỉ", Theme.Danger);
            b.ThemOSo(DinhDang.So(Convert.ToDecimal(d.TongGioTangCa)), "Giờ tăng ca", Theme.Violet);
            b.ThemOSo(Convert.ToInt32(d.ChuaCham).ToString(), "Chưa chấm", Theme.Info);
        }

        private static void ThemLuongGanDay(UcNhanVien_BangThongTin b, NhanVien nv)
        {
            b.ThemTieuDe("Lương gần đây");
            List<ChiTietLuong> ds = new List<ChiTietLuong>();
            try
            {
                IEnumerable<ChiTietLuong> lichSu = new LuongBUS().LayLichSuLuong(nv.MaNV);
                if (lichSu != null) ds.AddRange(lichSu.Where(x => x != null));
            }
            catch (Exception)
            {
                // Số liệu phụ: bỏ qua lỗi đọc bảng lương.
            }
            if (ds.Count == 0)
            {
                b.ThemGhiChu("Chưa có bảng lương nào.");
                return;
            }
            foreach (ChiTietLuong l in ds.OrderByDescending(x => x.Nam).ThenByDescending(x => x.Thang).Take(3))
            {
                b.ThemDongCanPhai(l.TenKy, DinhDang.Tien(Convert.ToDecimal(l.ThucLinh)));
            }
        }

        #endregion

        #region Thao tác

        private void ThemNhanVien()
        {
            if (!_duocSua) return;
            using (FrmNhanVienChiTiet f = new FrmNhanVienChiTiet())
            {
                if (f.ShowDialog(FindForm()) != DialogResult.OK || f.NhanVienDaLuu == null) return;
                NhanVien nv = f.NhanVienDaLuu;
                NapLai(nv.MaNV, true);
                ThongBao.ThanhCong("Đã thêm nhân viên " + nv.HoTen + " (" + nv.MaNV + ").");
            }
        }

        private void SuaNhanVien()
        {
            NhanVien nv = NhanVienDangChon();
            if (nv == null || !_duocSua) return;
            using (FrmNhanVienChiTiet f = new FrmNhanVienChiTiet(nv.MaNV))
            {
                if (f.ShowDialog(FindForm()) != DialogResult.OK) return;
                NhanVien moi = f.NhanVienDaLuu ?? nv;
                NapLai(moi.MaNV, true);
                ThongBao.ThanhCong("Đã cập nhật hồ sơ " + moi.MaNV + " · " + moi.HoTen + ".");
            }
        }

        private void XoaNhanVien()
        {
            NhanVien nv = NhanVienDangChon();
            if (nv == null || !_duocSua) return;
            NhanVienBUS bus = new NhanVienBUS();
            string lyDo;
            try
            {
                lyDo = bus.KiemTraXoa(nv.MaNV);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }

            if (!string.IsNullOrEmpty(lyDo))
            {
                if (nv.TrangThai == TrangThaiNhanVien.DaNghiViec)
                {
                    ThongBao.CanhBao(lyDo);
                    return;
                }
                if (!ThongBao.XacNhan(lyDo + "\n\nChuyển sang trạng thái \"Đã nghỉ việc\"?",
                        "Không thể xóa " + nv.HoTen, "Chuyển sang nghỉ việc", true)) return;
                int soCa = 0;
                if (ThucHien(() => soCa = bus.ChoNghiViec(nv.MaNV)))
                {
                    NapLai(nv.MaNV, true);
                    ThongBao.ThanhCong("Đã chuyển " + nv.HoTen + " sang Đã nghỉ việc, hủy " + soCa + " ca đã phân.");
                }
                return;
            }

            if (!ThongBao.XacNhan("Xóa nhân viên " + nv.HoTen + " (" + nv.MaNV + ")?\nThao tác này không thể hoàn tác.",
                    "Xóa nhân viên", "Xóa", true)) return;
            int viTri = dgvNhanVien.SelectedRows.Count > 0 ? dgvNhanVien.SelectedRows[0].Index : 0;
            if (ThucHien(() => bus.Xoa(nv.MaNV), "Đã xóa nhân viên " + nv.HoTen + " (" + nv.MaNV + ")."))
            {
                NapLai(null, false);
                if (dgvNhanVien.Rows.Count > 0)
                {
                    NhanVien ke = dgvNhanVien.Rows[Math.Min(viTri, dgvNhanVien.Rows.Count - 1)].DataBoundItem as NhanVien;
                    if (ke != null) ChonNhanVien(ke.MaNV);
                }
            }
        }

        private void XemDanhSach()
        {
            try
            {
                string maBP = UcNhanVien_TienIch.GiaTriChon(cboBoPhan) as string;
                string duongDan = new BaoCaoBUS().XuatDanhSachNhanVien(_dsHienThi, maBP);
                string tieuDe = "Danh sách nhân viên" + (maBP == null ? "" : " – " + cboBoPhan.Text);
                using (FrmXemBaoCao f = new FrmXemBaoCao(tieuDe, duongDan))
                {
                    f.ShowDialog(FindForm());
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void XuatExcel()
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Title = "Xuất danh sách nhân viên ra Excel";
                dlg.Filter = "Excel 2003 XML (*.xml)|*.xml";
                dlg.FileName = "DanhSachNhanVien.xml";
                dlg.OverwritePrompt = true;
                if (dlg.ShowDialog(FindForm()) != DialogResult.OK) return;
                string duongDan = dlg.FileName;
                ThucHien(() => new BaoCaoBUS().XuatExcelDanhSachNhanVien(duongDan, _dsHienThi),
                    "Đã xuất danh sách nhân viên ra " + Path.GetFileName(duongDan) + ".");
            }
        }

        #endregion

        #region Bố cục co giãn

        private void CanChinhThanhCongCu()
        {
            if (_chuNut.Count == 0) return;
            int rong = cardCongCu.ClientSize.Width - cardCongCu.Padding.Horizontal;
            if (rong <= 0) return;
            int cheDo = rong < NguongRutGon ? 1 : 0;
            if (cheDo != _cheDoNut)
            {
                _cheDoNut = cheDo;
                flpNut.SuspendLayout();
                foreach (KeyValuePair<RoundedButton, string> p in _chuNut)
                {
                    bool laNutChinh = p.Key == btnThem;
                    p.Key.Text = cheDo == 0 ? p.Value : (laNutChinh ? "Thêm" : "");
                    p.Key.Width = cheDo == 0 ? _rongNut[p.Key] : (laNutChinh ? 96 : 38);
                }
                flpNut.ResumeLayout(true);
                cboBoPhan.Width = cheDo == 0 ? 190 : 136;
                cboTrangThai.Width = cheDo == 0 ? 176 : 146;
                cboLoaiHinh.Width = cheDo == 0 ? 170 : 140;
            }
            int daDung = flpNut.PreferredSize.Width + 12 + khungTimKiem.Margin.Horizontal
                + cboBoPhan.Width + cboBoPhan.Margin.Horizontal
                + cboTrangThai.Width + cboTrangThai.Margin.Horizontal
                + cboLoaiHinh.Width + cboLoaiHinh.Margin.Horizontal;
            khungTimKiem.Width = Math.Max(170, Math.Min(400, rong - daDung));
            txtTimKiem.GoiY = khungTimKiem.Width >= 290 ? "Tìm theo mã, họ tên, SĐT, CCCD…" : "Tìm mã, tên, SĐT, CCCD…";
        }

        /// <summary>Ẩn bớt cột ít quan trọng khi lưới hẹp để không có thanh cuộn ngang.</summary>
        private void CanChinhCot()
        {
            int w = dgvNhanVien.DisplayRectangle.Width;
            if (w <= 0) return;
            colMucLuong.Visible = w >= 740;
            colDienThoai.Visible = w >= 850;
            colLoaiHinh.Visible = w >= 1070;
            colNgayVaoLam.Visible = w >= 1070;
            colGioiTinh.Visible = w >= 1250;
            colNgaySinh.Visible = w >= 1250;
        }

        #endregion

        #region Sự kiện

        private void UcNhanVien_SizeChanged(object sender, EventArgs e)
        {
            if (tlpNoiDung.ColumnStyles.Count > 1)
                tlpNoiDung.ColumnStyles[1].Width = Width >= 1500 ? 396F : 356F;
        }

        private void cardCongCu_SizeChanged(object sender, EventArgs e)
        {
            CanChinhThanhCongCu();
        }

        private void dgvNhanVien_SizeChanged(object sender, EventArgs e)
        {
            CanChinhCot();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            tmrTimKiem.Stop();
            tmrTimKiem.Start();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                TimKiem(MaDangChon());
            }
            else if (e.KeyCode == Keys.Escape && txtTimKiem.TextLength > 0)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                txtTimKiem.Clear();
            }
            else if (e.KeyCode == Keys.Down && dgvNhanVien.Rows.Count > 0)
            {
                e.Handled = true;
                dgvNhanVien.Focus();
            }
        }

        private void tmrTimKiem_Tick(object sender, EventArgs e)
        {
            tmrTimKiem.Stop();
            TimKiem(MaDangChon());
        }

        private void BoLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            TimKiem(MaDangChon());
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienThiChiTiet(NhanVienDangChon());
        }

        private void dgvNhanVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) SuaNhanVien();
        }

        private void dgvNhanVien_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && _duocSua)
            {
                e.Handled = true;
                XoaNhanVien();
            }
            else if (e.KeyCode == Keys.Enter && _duocSua)
            {
                e.Handled = true;
                SuaNhanVien();
            }
        }

        private void dgvNhanVien_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colHoTen.Index) return;
            string hoTen = Convert.ToString(e.Value) ?? "";
            bool chon = (e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected;
            e.Paint(e.ClipBounds, DataGridViewPaintParts.All & ~(DataGridViewPaintParts.ContentForeground | DataGridViewPaintParts.Focus));
            Graphics g = e.Graphics;
            GraphicsState trangThai = g.Save();
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                const int d = 28;
                Rectangle tron = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - d) / 2, d, d);
                using (SolidBrush b = new SolidBrush(Theme.MauAvatar(hoTen)))
                {
                    g.FillEllipse(b, tron);
                }
                TextRenderer.DrawText(g, Theme.LayChuCaiDau(hoTen), Theme.FontSmallBold, tron, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
                Rectangle chu = new Rectangle(tron.Right + 8, e.CellBounds.Y, Math.Max(0, e.CellBounds.Right - tron.Right - 12), e.CellBounds.Height);
                TextRenderer.DrawText(g, hoTen, e.CellStyle.Font ?? dgvNhanVien.Font, chu,
                    chon ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            }
            finally
            {
                g.Restore(trangThai);
            }
            e.Handled = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            ThemNhanVien();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            SuaNhanVien();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            XoaNhanVien();
        }

        private void btnDanhSach_Click(object sender, EventArgs e)
        {
            XemDanhSach();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            XuatExcel();
        }

        private void btnXuatXml_Click(object sender, EventArgs e)
        {
            XuatXml();
        }

        private void XuatXml()
        {
            if (_dsHienThi == null || _dsHienThi.Count == 0)
            {
                ThongBao.CanhBao("Không có nhân viên nào trong danh sách đang lọc để xuất XML.");
                return;
            }
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất danh sách nhân viên ra file XML (LINQ to XML)";
                sfd.Filter = "Tài liệu XML (*.xml)|*.xml";
                sfd.FileName = "DanhSachNhanVien_" + DateTime.Today.ToString("yyyyMMdd") + ".xml";
                if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;
                string duongDan = sfd.FileName;
                string moTa = string.Format("Bộ phận: {0} | Trạng thái: {1} | Loại hình: {2} | Từ khóa: {3}",
                    cboBoPhan.Text, cboTrangThai.Text, cboLoaiHinh.Text,
                    string.IsNullOrWhiteSpace(txtTimKiem.Text) ? "(Không)" : txtTimKiem.Text.Trim());
                ThucHien(() => new BaoCaoBUS().XuatXmlDanhSachNhanVien(duongDan, _dsHienThi, moTa),
                    "Đã xuất file XML (" + _dsHienThi.Count + " nhân viên): " + Path.GetFileName(duongDan));
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
            ThongBao.ThongTin("Đã làm mới danh sách nhân viên.");
        }

        #endregion
    }
}
