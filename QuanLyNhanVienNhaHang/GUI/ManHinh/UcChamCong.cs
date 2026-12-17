using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Chấm công — ba thẻ "Theo ngày" (chấm vào/ra, ghi nhận nghỉ, điều chỉnh tăng ca),
    /// "Tổng hợp tháng" và "Bảng chấm công tháng" (ma trận ký hiệu theo ngày, in được).
    /// Chỉ xem khi người dùng không có quyền sửa hoặc tháng đã chốt lương.
    /// </summary>
    public partial class UcChamCong : UcBase
    {
        private bool _duocSua;
        private bool _chiXem;
        private bool _dangNap;
        private bool _daKhoiTao;
        private bool _canTaiThang = true;
        private bool _canTaiBang = true;
        private string _thongDiepChiXem = "";
        private Dictionary<string, CaLam> _caTheoMa = new Dictionary<string, CaLam>();
        private CauHinh _cauHinh;
        private List<DongChamCong> _dsNgay = new List<DongChamCong>();
        private DongChamCong _dongChon;

        /// <summary>Khởi tạo màn hình (không đọc dữ liệu — xem <see cref="TaiDuLieu"/>).</summary>
        public UcChamCong()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            // Thẻ "Theo ngày"
            GridHelper.ApDung(dgvNgay);
            dgvNgay.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            GridHelper.ChipCot(dgvNgay, colCa.Name, v => HoTroPhanCa.ChipCa(v as string));
            GridHelper.ChipCot(dgvNgay, colTrangThai.Name, v => Theme.MauTrangThai(v as TrangThaiChamCong?));
            colTrangThai.DefaultCellStyle.NullValue = Theme.TenTrangThai(null);
            GridHelper.CanGiua(colCa);
            GridHelper.CanGiua(colGioVao);
            GridHelper.CanGiua(colGioRa);
            GridHelper.DinhDangSo(colMuon, "#,##0");
            GridHelper.DinhDangSo(colGioLam, "#,##0.##");
            GridHelper.DinhDangSo(colTangCa, "#,##0.##");
            GridHelper.TrangThaiRong(dgvNgay, "Không có ca làm việc nào trong ngày và bộ lọc đã chọn");

            KhoiTaoLuoiThang();
        }

        public override string TieuDe
        {
            get { return "Chấm công"; }
        }

        public override string MoTa
        {
            get { return "Ghi nhận giờ vào, giờ ra, đi muộn, về sớm, nghỉ"; }
        }

        /// <summary>Nạp danh mục (ca, bộ phận, cấu hình) và dữ liệu của thẻ đang mở (FrmMain gọi mỗi lần hiển thị).</summary>
        public override void TaiDuLieu()
        {
            if (LaCheDoThietKe) return;
            _duocSua = DuocSua(ChucNang.ChamCong);
            btnDienDungGio.Visible = _duocSua;

            _dangNap = true;
            try
            {
                DateTime homNay = DateTime.Today;
                if (dtpNgay.Value.Date > homNay) dtpNgay.Value = homNay;
                dtpNgay.MaxDate = homNay;
                if (!_daKhoiTao)
                {
                    dtpNgay.Value = homNay;
                    dtpThang.Value = new DateTime(homNay.Year, homNay.Month, 1);
                    dtpThangBang.Value = dtpThang.Value;
                    _daKhoiTao = true;
                }
                CaLamBUS caBus = new CaLamBUS();
                List<CaLam> dsCa = caBus.LayTatCa();
                _caTheoMa = caBus.LayTuDien() ?? new Dictionary<string, CaLam>();
                _cauHinh = new CauHinhBUS().Lay();
                HoTroPhanCa.NapCa(cboCa, dsCa);
                List<BoPhan> dsBP = new BoPhanBUS().LayTatCa();
                HoTroPhanCa.NapBoPhan(cboBoPhanNgay, dsBP);
                HoTroPhanCa.NapBoPhan(cboBoPhanThang, dsBP);
                HoTroPhanCa.NapBoPhan(cboBoPhanBang, dsBP);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                _dangNap = false;
            }
            _canTaiThang = true;
            _canTaiBang = true;
            HienThe(tabChinh.ChiSoChon);
        }

        #region Thẻ

        private void tabChinh_ChiSoChonThayDoi(object sender, EventArgs e)
        {
            HienThe(tabChinh.ChiSoChon);
        }

        /// <summary>Hiện thẻ thứ <paramref name="chiSo"/> và nạp dữ liệu của thẻ đó.</summary>
        private void HienThe(int chiSo)
        {
            pnlNgay.Visible = chiSo == 0;
            pnlThang.Visible = chiSo == 1;
            pnlBang.Visible = chiSo == 2;
            if (LaCheDoThietKe || !_daKhoiTao) return;
            if (chiSo == 0) TaiNgay();
            else if (chiSo == 1 && _canTaiThang) TaiTongHop();
            else if (chiSo == 2 && _canTaiBang) TaiBang();
        }

        /// <summary>Dữ liệu chấm công vừa thay đổi → thẻ tháng cần nạp lại khi mở.</summary>
        private void DanhDauThayDoi()
        {
            _canTaiThang = true;
            _canTaiBang = true;
        }

        private void cbo_DrawItem(object sender, DrawItemEventArgs e)
        {
            HoTroPhanCa.VeMucCombo(sender, e);
        }

        private static void BaoKetQua(KetQuaThaoTac kq)
        {
            if (kq == null) return;
            if (kq.SoThanhCong > 0) ThongBao.ThanhCong(kq.TomTat);
            else ThongBao.ThongTin(kq.TomTat);
        }

        /// <summary>Ẩn bớt cột ít quan trọng khi bảng hẹp để không phải cuộn ngang (danh sách theo thứ tự ưu tiên giảm dần).</summary>
        private static void AnCotTheoBeRong(DataGridView luoi, params DataGridViewColumn[] uuTien)
        {
            int rong = BeRongKhaDung(luoi);
            int daDung = 0;
            foreach (DataGridViewColumn cot in luoi.Columns)
            {
                if (Array.IndexOf(uuTien, cot) >= 0 || !cot.Visible) continue;
                daDung += cot.AutoSizeMode == DataGridViewAutoSizeColumnMode.Fill ? cot.MinimumWidth : cot.Width;
            }
            foreach (DataGridViewColumn cot in uuTien)
            {
                int w = cot.AutoSizeMode == DataGridViewAutoSizeColumnMode.Fill ? cot.MinimumWidth : cot.Width;
                bool hien = daDung + w <= rong;
                if (cot.Visible != hien) cot.Visible = hien;
                if (hien) daDung += w;
            }
        }

        /// <summary>
        /// Bề rộng dành cho các cột: trừ thanh cuộn dọc nếu tổng chiều cao các dòng vượt khung
        /// (tự tính vì thanh cuộn của DataGridView chỉ hiện sau lần bố trí kế tiếp).
        /// </summary>
        private static int BeRongKhaDung(DataGridView luoi)
        {
            int rong = luoi.ClientSize.Width - 2;
            int cao = (luoi.ColumnHeadersVisible ? luoi.ColumnHeadersHeight : 0) + luoi.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            if (cao > luoi.ClientSize.Height) rong -= SystemInformation.VerticalScrollBarWidth;
            return rong;
        }

        #endregion

        #region Thẻ "Theo ngày"

        private void TaiNgay()
        {
            DateTime ngay = dtpNgay.Value.Date;
            string maCa = HoTroPhanCa.MaDangChon(cboCa);
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhanNgay);
            List<DongChamCong> ds = null;
            bool daKhoa = false;
            if (!ThucHien(() =>
            {
                ds = new ChamCongBUS().LayBangChamCongNgay(ngay, maCa, maBP);
                daKhoa = new LuongBUS().DaKhoa(ngay.Month, ngay.Year);
            })) return;

            _chiXem = !_duocSua || daKhoa;
            _thongDiepChiXem = daKhoa
                ? "Tháng " + ngay.ToString("MM/yyyy", CultureInfo.InvariantCulture) + " đã chốt lương — chỉ xem"
                : "Bạn chỉ có quyền xem dữ liệu chấm công";
            btnDienDungGio.Enabled = !_chiXem;

            string maPCCu = _dongChon != null ? _dongChon.MaPC : null;
            int dongCuon = dgvNgay.FirstDisplayedScrollingRowIndex;
            _dsNgay = ds ?? new List<DongChamCong>();
            _dangNap = true;
            try
            {
                dgvNgay.DataSource = null;
                dgvNgay.DataSource = _dsNgay;
                int chon = maPCCu == null ? -1 : _dsNgay.FindIndex(x => x.MaPC == maPCCu);
                if (chon < 0 && _dsNgay.Count > 0) chon = 0;
                if (chon >= 0)
                {
                    dgvNgay.CurrentCell = dgvNgay.Rows[chon].Cells[colHoTen.Index];
                    dgvNgay.Rows[chon].Selected = true;
                }
                if (dongCuon > 0 && dongCuon < dgvNgay.Rows.Count) dgvNgay.FirstDisplayedScrollingRowIndex = dongCuon;
            }
            finally
            {
                _dangNap = false;
            }
            CapNhatKpi(ngay);
            HienChiTiet(DongDangChon());
            CanCotNgay();
        }

        private DongChamCong DongDangChon()
        {
            DataGridViewRow r = dgvNgay.CurrentRow;
            return r == null ? null : r.DataBoundItem as DongChamCong;
        }

        private void CapNhatKpi(DateTime ngay)
        {
            int tong = _dsNgay.Count;
            int daCham = _dsNgay.Count(x => x.DaChamCong);
            int muon = _dsNgay.Count(x => x.TrangThai == TrangThaiChamCong.DiMuon || x.TrangThai == TrangThaiChamCong.DiMuonVeSom);
            int nghiP = _dsNgay.Count(x => x.TrangThai == TrangThaiChamCong.NghiCoPhep);
            int nghiK = _dsNgay.Count(x => x.TrangThai == TrangThaiChamCong.NghiKhongPhep);
            int phutMuon = _dsNgay.Sum(x => x.SoPhutMuon);

            stTongCa.GiaTri = tong.ToString(CultureInfo.InvariantCulture);
            stTongCa.MoTa = HienThi.TenThu(ngay.DayOfWeek) + ", " + DinhDang.Ngay(ngay);
            stDaCham.GiaTri = daCham.ToString(CultureInfo.InvariantCulture);
            stDaCham.MoTa = tong == 0 ? "Không có ca" : Math.Round(daCham * 100.0 / tong) + "% số ca";
            stChuaCham.GiaTri = (tong - daCham).ToString(CultureInfo.InvariantCulture);
            stChuaCham.MoTa = tong - daCham == 0 ? "Đã chấm đủ" : (ngay < DateTime.Today ? "Cần bổ sung" : "Đang trong ngày");
            stDiMuon.GiaTri = muon.ToString(CultureInfo.InvariantCulture);
            stDiMuon.MoTa = phutMuon > 0 ? "Tổng " + phutMuon + " phút" : "Không ai đi muộn";
            stNghi.GiaTri = (nghiP + nghiK).ToString(CultureInfo.InvariantCulture);
            stNghi.MoTa = "Có phép " + nghiP + " · không phép " + nghiK;
        }

        private void CanCotNgay()
        {
            AnCotTheoBeRong(dgvNgay, colGioLam, colMaNV, colTangCa, colGioCa, colBoPhan, colGhiChu);
        }

        private void dgvNgay_Resize(object sender, EventArgs e)
        {
            if (!LaCheDoThietKe) CanCotNgay();
        }

        private void dgvNgay_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvNgay.Rows.Count) return;
            DongChamCong d = dgvNgay.Rows[e.RowIndex].DataBoundItem as DongChamCong;
            if (d == null) return;
            if (e.ColumnIndex == colCa.Index)
            {
                e.Value = HoTroPhanCa.TenNganCa(d.TenCa);
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colMuon.Index)
            {
                if (d.SoPhutMuon <= 0)
                {
                    e.Value = "";
                    e.FormattingApplied = true;
                }
                else e.CellStyle.ForeColor = d.TrangThai == TrangThaiChamCong.DiMuon || d.TrangThai == TrangThaiChamCong.DiMuonVeSom
                    ? Theme.ChipCanhBao.Chu : Theme.TextMuted;
            }
            else if (e.ColumnIndex == colGioLam.Index && (!d.DaChamCong || d.SoGioLam <= 0))
            {
                e.Value = "";
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colTangCa.Index && d.SoGioTangCa <= 0)
            {
                e.Value = "";
                e.FormattingApplied = true;
            }
        }

        private void dgvNgay_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienChiTiet(DongDangChon());
        }

        private void dgvNgay_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) TapTrungChiTiet();
        }

        private void dgvNgay_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                TapTrungChiTiet();
            }
            else if (e.KeyCode == Keys.Delete && btnXoaCC.Visible && btnXoaCC.Enabled)
            {
                e.Handled = true;
                btnXoaCC_Click(btnXoaCC, EventArgs.Empty);
            }
        }

        /// <summary>Chuyển tiêu điểm sang thẻ chấm công bên phải (nút chấm nhanh hoặc ô giờ vào).</summary>
        private void TapTrungChiTiet()
        {
            if (_dongChon == null || _chiXem) return;
            if (btnChamVao.Enabled) btnChamVao.Focus();
            else if (btnChamRa.Enabled) btnChamRa.Focus();
            else if (chkGioVao.Enabled) chkGioVao.Focus();
        }

        private void LocNgay_ThayDoi(object sender, EventArgs e)
        {
            if (_dangNap || LaCheDoThietKe || !_daKhoiTao) return;
            TaiNgay();
        }

        private void btnHomNay_Click(object sender, EventArgs e)
        {
            if (dtpNgay.Value.Date == DateTime.Today) TaiNgay();
            else dtpNgay.Value = DateTime.Today;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void btnDienDungGio_Click(object sender, EventArgs e)
        {
            if (_chiXem) return;
            DateTime ngay = dtpNgay.Value.Date;
            string maCa = HoTroPhanCa.MaDangChon(cboCa);
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhanNgay);
            int soChua = _dsNgay.Count(x => !x.DaChamCong);
            if (soChua == 0)
            {
                ThongBao.ThongTin("Tất cả các ca trong danh sách đã được chấm công.");
                return;
            }
            string noiDung = "Điền giờ vào/ra đúng theo giờ ca cho " + soChua + " ca chưa chấm công ngày " + DinhDang.Ngay(ngay) + "?"
                             + Environment.NewLine + "Các ca đã chấm công giữ nguyên.";
            if (!ThongBao.XacNhan(noiDung, "Điền đúng giờ")) return;
            KetQuaThaoTac kq = null;
            if (ThucHien(() => kq = new ChamCongBUS().DienDungGio(ngay, maCa, maBP)))
            {
                BaoKetQua(kq);
                DanhDauThayDoi();
            }
            TaiNgay();
        }

        #endregion

        #region Thẻ chấm công bên phải

        private void HienChiTiet(DongChamCong d)
        {
            _dongChon = d;
            pnlChiTiet.Visible = d != null;
            lblTrongChiTiet.Visible = d == null;
            if (d == null) return;

            CaLam ca;
            _caTheoMa.TryGetValue(d.MaCa ?? "", out ca);
            TimeSpan batDau = ca != null ? ca.GioBatDau : new TimeSpan(8, 0, 0);
            TimeSpan ketThuc = ca != null ? ca.GioKetThuc : new TimeSpan(17, 0, 0);
            _dangNap = true;
            try
            {
                avatar.HoTen = d.HoTen;
                avatar.MauNen = Theme.MauAvatar(d.HoTen);
                lblHoTen.Text = d.HoTen;
                lblCaInfo.Text = d.TenCa + " · " + d.KhungGio + "  ·  " + d.MaNV
                                 + (string.IsNullOrEmpty(d.TenBoPhan) ? "" : " · " + d.TenBoPhan);
                chkGioVao.Checked = d.GioVao.HasValue;
                dtpGioVao.Value = DateTime.Today.Add(ChuanHoaGio(d.GioVao.HasValue ? d.GioVao.Value : batDau));
                chkGioRa.Checked = d.GioRa.HasValue;
                dtpGioRa.Value = DateTime.Today.Add(ChuanHoaGio(d.GioRa.HasValue ? d.GioRa.Value : ketThuc));
                if (d.TrangThai == TrangThaiChamCong.NghiCoPhep) rdoNghiP.Checked = true;
                else if (d.TrangThai == TrangThaiChamCong.NghiKhongPhep) rdoNghiK.Checked = true;
                else rdoDiLam.Checked = true;
                bool giuTangCaTay = false;
                if (d.DaChamCong && d.TrangThai.HasValue && d.TrangThai.Value.LaCoMat() && d.GioVao.HasValue && d.GioRa.HasValue && ca != null)
                {
                    try
                    {
                        decimal tuTinh = QuyTac.TinhCong(ca, d.Ngay, d.GioVao, d.GioRa, null, _cauHinh).SoGioTangCa;
                        giuTangCaTay = d.SoGioTangCa != tuTinh;
                    }
                    catch (Exception) { }
                }
                chkTangCa.Checked = giuTangCaTay;
                nudTangCa.Value = Math.Max(nudTangCa.Minimum, Math.Min(nudTangCa.Maximum, d.SoGioTangCa));
                txtGhiChu.Text = d.GhiChu ?? "";
            }
            finally
            {
                _dangNap = false;
            }
            CapNhatTrangThaiNhap();
            CapNhatXemTruoc();
        }

        private static TimeSpan ChuanHoaGio(TimeSpan t)
        {
            return new TimeSpan(((t.Hours % 24) + 24) % 24, t.Minutes, 0);
        }

        private static TimeSpan GioCuaO(DateTimePicker o)
        {
            return new TimeSpan(o.Value.Hour, o.Value.Minute, 0);
        }

        private TrangThaiChamCong? TrangThaiNghiDangChon()
        {
            if (rdoNghiP.Checked) return TrangThaiChamCong.NghiCoPhep;
            if (rdoNghiK.Checked) return TrangThaiChamCong.NghiKhongPhep;
            return null;
        }

        /// <summary>Bật/tắt các ô nhập theo quyền, khóa lương, ngày đang xem và lựa chọn đi làm/nghỉ.</summary>
        private void CapNhatTrangThaiNhap()
        {
            DongChamCong d = _dongChon;
            bool sua = d != null && !_chiXem;
            bool diLam = rdoDiLam.Checked;
            bool homNay = d != null && d.Ngay.Date == DateTime.Today;
            CaLam caChon = null;
            if (d != null && d.MaCa != null) _caTheoMa.TryGetValue(d.MaCa, out caChon);
            bool caQuaDemHomQua = d != null && caChon != null && caChon.QuaDem
                                  && d.Ngay.Date == DateTime.Today.AddDays(-1)
                                  && d.GioVao.HasValue && !d.GioRa.HasValue;
            bool nghi = d != null && (d.TrangThai == TrangThaiChamCong.NghiCoPhep || d.TrangThai == TrangThaiChamCong.NghiKhongPhep);

            pnlBanner.Visible = _chiXem;
            pnlBanner.Invalidate();
            btnChamVao.Visible = !_chiXem;
            btnChamRa.Visible = !_chiXem;
            btnLuuCC.Visible = !_chiXem;
            btnXoaCC.Visible = !_chiXem;
            btnChamVao.Enabled = sua && homNay && !nghi && !d.GioVao.HasValue;
            btnChamRa.Enabled = sua && (homNay || caQuaDemHomQua) && !nghi && d.GioVao.HasValue && !d.GioRa.HasValue;

            chkGioVao.Enabled = sua && diLam;
            dtpGioVao.Enabled = sua && diLam && chkGioVao.Checked;
            chkGioRa.Enabled = sua && diLam;
            dtpGioRa.Enabled = sua && diLam && chkGioRa.Checked;
            rdoDiLam.Enabled = sua;
            rdoNghiP.Enabled = sua;
            rdoNghiK.Enabled = sua;
            chkTangCa.Enabled = sua && diLam;
            nudTangCa.Enabled = sua && diLam && chkTangCa.Checked;
            txtGhiChu.ReadOnly = !sua;
            btnLuuCC.Enabled = sua;
            btnXoaCC.Enabled = sua && d.DaChamCong;
        }

        /// <summary>Dòng xem trước kết quả (QuyTac.TinhCong) theo giờ đang nhập, ví dụ "→ Đi muộn 12 phút · làm 7,8 giờ".</summary>
        private void CapNhatXemTruoc()
        {
            DongChamCong d = _dongChon;
            CaLam ca;
            if (d == null || _cauHinh == null || !_caTheoMa.TryGetValue(d.MaCa ?? "", out ca))
            {
                lblXemTruoc.Text = "";
                return;
            }
            TrangThaiChamCong? nghi = TrangThaiNghiDangChon();
            TimeSpan? vao = nghi == null && chkGioVao.Checked ? (TimeSpan?)GioCuaO(dtpGioVao) : null;
            TimeSpan? ra = nghi == null && chkGioRa.Checked ? (TimeSpan?)GioCuaO(dtpGioRa) : null;
            if (nghi == null && !vao.HasValue && !ra.HasValue)
            {
                lblXemTruoc.ForeColor = Theme.TextMuted;
                lblXemTruoc.Text = "→ Chưa có giờ vào/ra — chọn giờ hoặc trạng thái nghỉ";
                return;
            }
            try
            {
                KetQuaTinhCong kq = QuyTac.TinhCong(ca, d.Ngay.Date, vao, ra, nghi, _cauHinh);
                lblXemTruoc.ForeColor = Theme.MauTrangThai((TrangThaiChamCong?)kq.TrangThai).Chu;
                lblXemTruoc.Text = "→ " + MoTaKetQua(kq);
            }
            catch (Exception ex)
            {
                lblXemTruoc.ForeColor = Theme.Danger;
                lblXemTruoc.Text = ex.Message;
            }
        }

        private string MoTaKetQua(KetQuaTinhCong kq)
        {
            List<string> phan = new List<string>();
            switch (kq.TrangThai)
            {
                case TrangThaiChamCong.DiMuon:
                    phan.Add("Đi muộn " + kq.SoPhutMuon + " phút");
                    break;
                case TrangThaiChamCong.VeSom:
                    phan.Add("Về sớm " + kq.SoPhutVeSom + " phút");
                    break;
                case TrangThaiChamCong.DiMuonVeSom:
                    phan.Add("Muộn " + kq.SoPhutMuon + " phút, về sớm " + kq.SoPhutVeSom + " phút");
                    break;
                default:
                    phan.Add(kq.TrangThai.Ten());
                    break;
            }
            if (kq.TrangThai != TrangThaiChamCong.NghiCoPhep && kq.TrangThai != TrangThaiChamCong.NghiKhongPhep)
            {
                if (kq.SoGioLam > 0) phan.Add("làm " + DinhDang.SoGio(kq.SoGioLam));
                decimal tangCa = chkTangCa.Checked ? nudTangCa.Value : kq.SoGioTangCa;
                if (tangCa > 0) phan.Add("tăng ca " + DinhDang.SoGio(tangCa) + (chkTangCa.Checked ? " (điều chỉnh)" : ""));
            }
            return string.Join(" · ", phan);
        }

        private void ThayDoiNhap(object sender, EventArgs e)
        {
            if (_dangNap) return;
            CapNhatTrangThaiNhap();
            CapNhatXemTruoc();
        }

        private void pnlBanner_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle khung = new Rectangle(0, 0, pnlBanner.Width - 1, pnlBanner.Height - 1);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(khung, Theme.Scale(pnlBanner, 8)))
            {
                using (SolidBrush b = new SolidBrush(Theme.WarningSoft)) g.FillPath(b, p);
                using (Pen pen = new Pen(Theme.TronMau(Theme.WarningSoft, Theme.Warning, 0.35F))) g.DrawPath(pen, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            int o = Theme.Scale(pnlBanner, 36);
            Theme.VeBieuTuong(g, Theme.Icon.Khoa, 11F, new Rectangle(0, 0, o, pnlBanner.Height), Theme.ChipCanhBao.Chu);
            TextRenderer.DrawText(g, _thongDiepChiXem, Theme.FontBodyBold,
                new Rectangle(o, 0, pnlBanner.Width - o - 6, pnlBanner.Height), Theme.ChipCanhBao.Chu,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        private void btnChamVao_Click(object sender, EventArgs e)
        {
            DongChamCong d = _dongChon;
            if (d == null || _chiXem) return;
            TimeSpan bayGio = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, 0);
            if (ThucHien(() => new ChamCongBUS().ChamVao(d.MaPC, bayGio), "Đã chấm vào lúc " + DinhDang.Gio(bayGio) + " · " + d.HoTen))
            {
                DanhDauThayDoi();
                TaiNgay();
            }
        }

        private void btnChamRa_Click(object sender, EventArgs e)
        {
            DongChamCong d = _dongChon;
            if (d == null || _chiXem) return;
            TimeSpan bayGio = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, 0);
            if (ThucHien(() => new ChamCongBUS().ChamRa(d.MaPC, bayGio), "Đã chấm ra lúc " + DinhDang.Gio(bayGio) + " · " + d.HoTen))
            {
                DanhDauThayDoi();
                TaiNgay();
            }
        }

        private void btnLuuCC_Click(object sender, EventArgs e)
        {
            DongChamCong d = _dongChon;
            if (d == null || _chiXem) return;
            TrangThaiChamCong? nghi = TrangThaiNghiDangChon();
            TimeSpan? vao = nghi == null && chkGioVao.Checked ? (TimeSpan?)GioCuaO(dtpGioVao) : null;
            TimeSpan? ra = nghi == null && chkGioRa.Checked ? (TimeSpan?)GioCuaO(dtpGioRa) : null;
            decimal? tangCa = nghi == null && chkTangCa.Checked ? (decimal?)nudTangCa.Value : null;
            string ghiChu = txtGhiChu.Text.Trim();
            if (ThucHien(() => new ChamCongBUS().GhiNhan(d.MaPC, vao, ra, nghi, ghiChu, tangCa), "Đã lưu chấm công · " + d.HoTen))
            {
                DanhDauThayDoi();
                TaiNgay();
            }
        }

        private void btnXoaCC_Click(object sender, EventArgs e)
        {
            DongChamCong d = _dongChon;
            if (d == null || _chiXem || !d.DaChamCong) return;
            string noiDung = "Xóa dữ liệu chấm công " + d.TenCa + " ngày " + DinhDang.Ngay(d.Ngay) + " của " + d.HoTen + "?"
                             + Environment.NewLine + "Ca làm vẫn được giữ trong lịch phân ca.";
            if (!ThongBao.XacNhan(noiDung, "Xóa chấm công", "Xóa", true)) return;
            if (ThucHien(() => new ChamCongBUS().XoaChamCong(d.MaPC), "Đã xóa chấm công · " + d.HoTen))
            {
                DanhDauThayDoi();
                TaiNgay();
            }
        }

        #endregion
    }
}
