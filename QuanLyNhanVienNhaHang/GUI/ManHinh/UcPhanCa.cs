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
    /// Màn hình: Phân ca làm việc — lịch tuần dạng bảng (nhân viên × 7 ngày). Bấm vào ô ngày để phân/hủy ca;
    /// thẻ "Định biên" cho biết số người đã phân trên số tối đa của từng ca trong từng ngày.
    /// </summary>
    public partial class UcPhanCa : UcBase
    {
        private LichTuan _lich;
        private DateTime _dauTuan;
        private bool _duocSua;
        private bool _dangNap;
        private int _hangHover = -1;
        private int _cotHover = -1;

        /// <summary>Khởi tạo màn hình (không đọc dữ liệu — xem <see cref="TaiDuLieu"/>).</summary>
        public UcPhanCa()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;

            GridHelper.ApDung(dgvLich);
            dgvLich.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvLich.RowTemplate.Height = Theme.Scale(dgvLich, 46);
            GridHelper.CanGiua(colTongCa);
            colTongCa.DefaultCellStyle.Font = Theme.FontBodyBold;
            foreach (DataGridViewColumn c in CotNgayLich()) GridHelper.CanGiua(c);
            GridHelper.TrangThaiRong(dgvLich, "Không có nhân viên đang làm việc trong bộ phận này");

            GridHelper.ApDung(dgvDinhBien);
            dgvDinhBien.ColumnHeadersHeight = Theme.Scale(dgvDinhBien, 30);
            dgvDinhBien.RowTemplate.Height = Theme.Scale(dgvDinhBien, 28);
            dgvDinhBien.ShowCellToolTips = false;
            GridHelper.CanGiua(colTongDB);
            colTongDB.DefaultCellStyle.Font = Theme.FontBodyBold;
            foreach (DataGridViewColumn c in CotNgayDinhBien())
            {
                GridHelper.CanGiua(c);
                GridHelper.ChipCot(dgvDinhBien, c.Name, HoTroPhanCa.MauDinhBien);
            }
            mnuO.ShowItemToolTips = true;
        }

        public override string TieuDe
        {
            get { return "Phân ca làm việc"; }
        }

        public override string MoTa
        {
            get { return "Lịch làm việc theo tuần — phân nhân viên vào từng ca"; }
        }

        /// <summary>Nạp danh sách bộ phận và lịch của tuần đang xem (FrmMain gọi mỗi lần hiển thị màn hình).</summary>
        public override void TaiDuLieu()
        {
            if (LaCheDoThietKe) return;
            if (_dauTuan == DateTime.MinValue) _dauTuan = QuyTac.DauTuan(DateTime.Today);
            _duocSua = DuocSua(ChucNang.PhanCa);
            btnPhanCaHangLoat.Visible = _duocSua;
            btnSaoChep.Visible = _duocSua;
            btnXoaLich.Visible = _duocSua;

            _dangNap = true;
            try
            {
                HoTroPhanCa.NapBoPhan(cboBoPhan, new BoPhanBUS().LayTatCa());
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                _dangNap = false;
            }
            TaiLich();
        }

        #region Nạp và hiển thị

        /// <summary>Đọc lại lịch của tuần đang xem (theo bộ phận đang lọc) rồi vẽ lại bảng.</summary>
        private void TaiLich()
        {
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhan);
            DateTime dau = _dauTuan;
            LichTuan lich = null;
            if (!ThucHien(() => lich = new PhanCaBUS().LayLichTuan(dau, maBP))) return;
            _lich = lich;
            HienLich();
        }

        private DataGridViewColumn[] CotNgayLich()
        {
            return new DataGridViewColumn[] { colT2, colT3, colT4, colT5, colT6, colT7, colCN };
        }

        private DataGridViewColumn[] CotNgayDinhBien()
        {
            return new DataGridViewColumn[] { colDB0, colDB1, colDB2, colDB3, colDB4, colDB5, colDB6 };
        }

        /// <summary>Chỉ số ngày trong tuần (0 = thứ Hai) của cột lịch; -1 nếu không phải cột ngày.</summary>
        private int ChiSoNgay(int chiSoCot)
        {
            DataGridViewColumn[] ds = CotNgayLich();
            for (int i = 0; i < ds.Length; i++)
            {
                if (ds[i].Index == chiSoCot) return i;
            }
            return -1;
        }

        private void HienLich()
        {
            if (_lich == null) return;
            DateTime dau = _lich.TuNgay.Date;
            _dauTuan = dau;
            _dangNap = true;
            try
            {
                lblTuan.Text = "Tuần " + HoTroPhanCa.TuanIso(dau) + " · " + HoTroPhanCa.KhoangTuan(dau);
                if (dtpNgay.Value.Date < dau || dtpNgay.Value.Date > dau.AddDays(6)) dtpNgay.Value = dau;

                DataGridViewColumn[] cotLich = CotNgayLich();
                DataGridViewColumn[] cotDinhBien = CotNgayDinhBien();
                for (int i = 0; i < 7; i++)
                {
                    DateTime ngay = dau.AddDays(i);
                    string tieuDe = HienThi.TenThuNgan(ngay.DayOfWeek) + " " + ngay.ToString("dd/MM", CultureInfo.InvariantCulture);
                    DatTieuDeNgay(cotLich[i], tieuDe, ngay == DateTime.Today);
                    DatTieuDeNgay(cotDinhBien[i], tieuDe, ngay == DateTime.Today);
                }

                // Ghi nhớ ô đang chọn và vị trí cuộn để khôi phục sau khi nạp lại.
                string maNVCu = null;
                int cotCu = -1;
                DataGridViewCell oCu = dgvLich.CurrentCell;
                if (oCu != null && oCu.Selected && oCu.RowIndex >= 0)
                {
                    DongLichTuan cu = dgvLich.Rows[oCu.RowIndex].Tag as DongLichTuan;
                    if (cu != null) maNVCu = cu.NhanVien.MaNV;
                    cotCu = oCu.ColumnIndex;
                }
                int dongCuon = dgvLich.FirstDisplayedScrollingRowIndex;

                dgvLich.Rows.Clear();
                int hangChon = -1;
                int tongLuot = 0;
                int daCham = 0;
                foreach (DongLichTuan d in _lich.Dong)
                {
                    int i = dgvLich.Rows.Add();
                    DataGridViewRow r = dgvLich.Rows[i];
                    r.Tag = d;
                    r.Cells[colNhanVien.Index].Value = d.NhanVien.HoTen;
                    r.Cells[colTongCa.Index].Value = d.TongSoCa;
                    r.Cells[colNhanVien.Index].ToolTipText = d.NhanVien.MaNV + " – " + d.NhanVien.HoTen
                        + (string.IsNullOrEmpty(d.NhanVien.ChucVu) ? "" : " · " + d.NhanVien.ChucVu);
                    int nhieuNhat = 1;
                    for (int k = 0; k < d.O.Count && k < 7; k++)
                    {
                        OLichTuan o = d.O[k];
                        nhieuNhat = Math.Max(nhieuNhat, o.Ca.Count);
                        r.Cells[cotLich[k].Index].ToolTipText = GoiYO(o);
                        foreach (PhanCaTrongO pc in o.Ca)
                        {
                            if (pc.DaChamCong) daCham++;
                        }
                    }
                    tongLuot += d.TongSoCa;
                    r.Height = Theme.Scale(dgvLich, Math.Max(46, 10 + nhieuNhat * 20 + (nhieuNhat - 1) * 3));
                    if (maNVCu != null && d.NhanVien.MaNV == maNVCu) hangChon = i;
                }
                if (hangChon >= 0 && cotCu >= 0) dgvLich.CurrentCell = dgvLich.Rows[hangChon].Cells[cotCu];
                else dgvLich.ClearSelection();
                if (dongCuon > 0 && dongCuon < dgvLich.Rows.Count) dgvLich.FirstDisplayedScrollingRowIndex = dongCuon;

                HoTroPhanCa.Muc boPhan = cboBoPhan.SelectedItem as HoTroPhanCa.Muc;
                lblTieuDeLich.Text = "Lịch phân ca · " + (boPhan == null || boPhan.Ma == null ? "Tất cả bộ phận" : boPhan.Ten);
                lblMoTaLich.Text = _lich.Dong.Count + " nhân viên · " + tongLuot + " lượt phân ca · " + daCham + " đã chấm công";
                HienDinhBien(dau);
            }
            finally
            {
                _dangNap = false;
            }
            pnlChuThich.Invalidate();
        }

        private void HienDinhBien(DateTime dau)
        {
            dgvDinhBien.Rows.Clear();
            DataGridViewColumn[] cot = CotNgayDinhBien();
            int cotHomNay = (DateTime.Today - dau).Days;
            foreach (CaLam ca in _lich.DanhSachCa)
            {
                int i = dgvDinhBien.Rows.Add();
                DataGridViewRow r = dgvDinhBien.Rows[i];
                r.Tag = ca;
                r.Cells[colCaDB.Index].Value = ca.TenCa;
                int tong = 0;
                for (int k = 0; k < 7; k++)
                {
                    int n;
                    _lich.SoNguoiTheoNgayCa.TryGetValue(LichTuan.Khoa(dau.AddDays(k), ca.MaCa), out n);
                    tong += n;
                    DataGridViewCell o = r.Cells[cot[k].Index];
                    o.Value = ca.SoNguoiToiDa > 0 ? n + "/" + ca.SoNguoiToiDa : n.ToString(CultureInfo.InvariantCulture);
                    if (k == cotHomNay) o.Style.BackColor = Theme.PrimarySoft;
                }
                r.Cells[colTongDB.Index].Value = tong;
            }
            dgvDinhBien.ClearSelection();
            int soDong = Math.Max(1, Math.Min(5, _lich.DanhSachCa.Count));
            tlpGoc.RowStyles[2].Height = Theme.Scale(this, 40 + 30 + soDong * 28 + 10);
        }

        private static void DatTieuDeNgay(DataGridViewColumn cot, string tieuDe, bool homNay)
        {
            cot.HeaderText = tieuDe;
            DataGridViewCellStyle s = cot.HeaderCell.Style;
            s.BackColor = homNay ? Theme.PrimarySoft : Color.Empty;
            s.SelectionBackColor = homNay ? Theme.PrimarySoft : Color.Empty;
            s.ForeColor = homNay ? Theme.PrimaryHover : Color.Empty;
            s.SelectionForeColor = s.ForeColor;
            s.Font = homNay ? Theme.FontBodyBold : null;
        }

        private CaLam TimCa(string maCa)
        {
            if (_lich == null) return null;
            foreach (CaLam ca in _lich.DanhSachCa)
            {
                if (ca.MaCa == maCa) return ca;
            }
            return null;
        }

        private string GoiYO(OLichTuan o)
        {
            if (o.Ca.Count == 0) return _duocSua ? "Chưa phân ca — bấm để phân ca" : "Chưa phân ca";
            List<string> dong = new List<string>();
            foreach (PhanCaTrongO pc in o.Ca)
            {
                CaLam ca = TimCa(pc.MaCa);
                dong.Add(pc.TenCa + (ca != null ? " (" + ca.KhungGio + ")" : "") + ": "
                         + (pc.DaChamCong ? Theme.TenTrangThai(pc.TrangThai) : "chưa chấm công"));
            }
            return string.Join(Environment.NewLine, dong);
        }

        #endregion

        #region Vẽ bảng

        private void dgvLich_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || _lich == null || e.RowIndex >= dgvLich.Rows.Count) return;
            DongLichTuan dong = dgvLich.Rows[e.RowIndex].Tag as DongLichTuan;
            if (dong == null) return;
            int ngay = ChiSoNgay(e.ColumnIndex);
            bool laCotTen = e.ColumnIndex == colNhanVien.Index;
            if ((ngay < 0 || ngay >= dong.O.Count) && !laCotTen) return;

            Graphics g = e.Graphics;
            Rectangle o = e.CellBounds;
            bool chon = (e.State & DataGridViewElementStates.Selected) != 0;
            bool homNay = ngay >= 0 && _lich.TuNgay.Date.AddDays(ngay) == DateTime.Today;
            DataGridViewCell hienTai = dgvLich.CurrentCell;
            bool dongDangChon = laCotTen && hienTai != null && hienTai.Selected && hienTai.RowIndex == e.RowIndex;

            Color nen = e.RowIndex % 2 == 1 ? Theme.SurfaceAlt : Theme.Surface;
            if (homNay) nen = Theme.PrimarySoft;
            if (chon || dongDangChon) nen = homNay ? Theme.PrimaryTint : Theme.PrimarySoft;
            using (SolidBrush b = new SolidBrush(nen)) g.FillRectangle(b, o);
            using (Pen p = new Pen(dgvLich.GridColor))
            {
                g.DrawLine(p, o.Left, o.Bottom - 1, o.Right - 1, o.Bottom - 1);
                if (ngay >= 0) g.DrawLine(p, o.Left, o.Top, o.Left, o.Bottom - 1);
            }

            if (laCotTen) VeONhanVien(g, o, dong, dongDangChon);
            else VeONgay(g, o, dong.O[ngay], e.RowIndex == _hangHover && e.ColumnIndex == _cotHover);

            if (chon && ngay >= 0)
            {
                using (Pen p = new Pen(Theme.Primary, 1.5F))
                {
                    g.DrawRectangle(p, o.X + 1, o.Y + 1, o.Width - 3, o.Height - 3);
                }
            }
            e.Handled = true;
        }

        private void VeONhanVien(Graphics g, Rectangle o, DongLichTuan dong, bool dangChon)
        {
            string hoTen = dong.NhanVien.HoTen ?? "";
            int d = Theme.Scale(dgvLich, 32);
            int le = Theme.Scale(dgvLich, 12);
            Rectangle av = new Rectangle(o.X + le, o.Y + (o.Height - d) / 2, d, d);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush b = new SolidBrush(Theme.MauAvatar(hoTen))) g.FillEllipse(b, av);
            g.SmoothingMode = SmoothingMode.None;
            Theme.VeChuCaiDau(g, av, hoTen, Color.White);
            if (dangChon)
            {
                using (SolidBrush b = new SolidBrush(Theme.Primary)) g.FillRectangle(b, o.X, o.Y, Theme.Scale(dgvLich, 3), o.Height - 1);
            }

            int x = av.Right + Theme.Scale(dgvLich, 10);
            int rong = Math.Max(0, o.Right - x - Theme.Scale(dgvLich, 6));
            int giua = o.Y + o.Height / 2;
            TextFormatFlags kieu = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
                                   | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            TextRenderer.DrawText(g, hoTen, Theme.FontBodyBold,
                new Rectangle(x, giua - Theme.Scale(dgvLich, 20), rong, Theme.Scale(dgvLich, 20)), Theme.TextPrimary, kieu | TextFormatFlags.Bottom);
            string phu = (string.IsNullOrEmpty(dong.TenBoPhan) ? "" : dong.TenBoPhan + " · ") + dong.NhanVien.MaNV;
            TextRenderer.DrawText(g, phu, Theme.FontSmall,
                new Rectangle(x, giua + Theme.Scale(dgvLich, 1), rong, Theme.Scale(dgvLich, 18)), Theme.TextMuted, kieu | TextFormatFlags.Top);
        }

        private void VeONgay(Graphics g, Rectangle o, OLichTuan oNgay, bool hover)
        {
            int le = Theme.Scale(dgvLich, 6);
            List<PhanCaTrongO> ds = oNgay.Ca;
            if (ds.Count == 0)
            {
                if (hover && _duocSua)
                {
                    Rectangle k = new Rectangle(o.X + le, o.Y + le, o.Width - 2 * le - 1, o.Height - 2 * le - 1);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath p = Theme.TaoDuongBoGoc(k, Theme.Scale(dgvLich, 6)))
                    using (Pen pen = new Pen(Theme.BorderStrong, 1F))
                    {
                        pen.DashStyle = DashStyle.Dash;
                        g.DrawPath(pen, p);
                    }
                    g.SmoothingMode = SmoothingMode.None;
                    Theme.VeBieuTuong(g, Theme.Icon.Them, 9F, k, Theme.TextMuted);
                }
                return;
            }

            int n = ds.Count;
            int khoang = Theme.Scale(dgvLich, 3);
            int cao = n == 1
                ? Math.Min(Theme.Scale(dgvLich, 26), o.Height - 2 * le)
                : Math.Min(Theme.Scale(dgvLich, 20), (o.Height - 2 * le - (n - 1) * khoang) / n);
            int y = o.Y + (o.Height - (n * cao + (n - 1) * khoang)) / 2;
            foreach (PhanCaTrongO pc in ds)
            {
                VeChipCa(g, new Rectangle(o.X + le, y, o.Width - 2 * le - 1, cao), pc);
                y += cao + khoang;
            }
        }

        /// <summary>Chip một ca: nền màu ca, chữ trắng; ✓ khi đã chấm công; viền màu trạng thái khi đi muộn/về sớm/nghỉ.</summary>
        private void VeChipCa(Graphics g, Rectangle r, PhanCaTrongO pc)
        {
            Color mau = Theme.MauTuHex(pc.MauCa, Theme.Primary);
            TrangThaiChamCong? tt = pc.DaChamCong ? pc.TrangThai : null;
            bool nghi = tt.HasValue && (tt.Value == TrangThaiChamCong.NghiCoPhep || tt.Value == TrangThaiChamCong.NghiKhongPhep);
            bool batThuong = tt.HasValue && tt.Value != TrangThaiChamCong.DungGio;
            Color nen = nghi ? Theme.TronMau(mau, Color.White, 0.62F) : mau;
            Color chu = nghi ? Theme.TronMau(mau, Color.Black, 0.4F) : Color.White;
            int banKinh = Math.Min(Theme.Scale(dgvLich, 6), r.Height / 2);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(r, banKinh))
            using (SolidBrush b = new SolidBrush(nen))
            {
                g.FillPath(b, p);
            }
            if (batThuong)
            {
                Rectangle rv = new Rectangle(r.X + 1, r.Y + 1, r.Width - 2, r.Height - 2);
                using (GraphicsPath p = Theme.TaoDuongBoGoc(rv, Math.Max(2, banKinh - 1)))
                using (Pen pen = new Pen(Theme.MauTrangThai(tt).Chu, 2F))
                {
                    g.DrawPath(pen, p);
                }
            }
            g.SmoothingMode = SmoothingMode.None;

            int le = Theme.Scale(dgvLich, 8);
            int phai = r.Right - le;
            TextFormatFlags kieu = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
            if (pc.DaChamCong)
            {
                int w = Theme.Scale(dgvLich, 12);
                Rectangle rk = new Rectangle(phai - w, r.Y, w, r.Height);
                Theme.VeBieuTuong(g, Theme.Icon.Dung, 8F, rk, chu);
                phai = rk.Left - Theme.Scale(dgvLich, 3);
                if (batThuong)
                {
                    string kyHieu = HienThi.KyHieu(tt.Value);
                    Size s = TextRenderer.MeasureText(g, kyHieu, Theme.FontSmallBold, Size.Empty, kieu);
                    Rectangle rkh = new Rectangle(phai - s.Width, r.Y, s.Width + 1, r.Height);
                    TextRenderer.DrawText(g, kyHieu, Theme.FontSmallBold, rkh, chu, kieu);
                    phai = rkh.Left - Theme.Scale(dgvLich, 4);
                }
            }
            Rectangle rt = new Rectangle(r.X + le, r.Y, Math.Max(0, phai - r.X - le), r.Height);
            TextRenderer.DrawText(g, HoTroPhanCa.TenNganCa(pc.TenCa), Theme.FontSmallBold, rt, chu, kieu | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }

        private void dgvLich_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dgvLich.Columns.Count > 0) dgvLich.InvalidateColumn(colNhanVien.Index);
        }

        private void dgvDinhBien_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colCaDB.Index) return;
            CaLam ca = dgvDinhBien.Rows[e.RowIndex].Tag as CaLam;
            if (ca == null) return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
            Graphics g = e.Graphics;
            Rectangle o = e.CellBounds;
            int d = Theme.Scale(dgvDinhBien, 12);
            Rectangle cham = new Rectangle(o.X + Theme.Scale(dgvDinhBien, 12), o.Y + (o.Height - d) / 2, d, d);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(cham, Theme.Scale(dgvDinhBien, 3)))
            using (SolidBrush b = new SolidBrush(Theme.MauTuHex(ca.MauHienThi, Theme.Primary)))
            {
                g.FillPath(b, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            TextFormatFlags kieu = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter
                                   | TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
            int x = cham.Right + Theme.Scale(dgvDinhBien, 8);
            Size s = TextRenderer.MeasureText(g, ca.TenCa, Theme.FontBodyBold, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            int rongTen = Math.Min(s.Width + 1, Math.Max(0, o.Right - x - 4));
            TextRenderer.DrawText(g, ca.TenCa, Theme.FontBodyBold, new Rectangle(x, o.Y, rongTen, o.Height), Theme.TextPrimary, kieu);
            x += rongTen + Theme.Scale(dgvDinhBien, 8);
            if (x < o.Right - 8)
                TextRenderer.DrawText(g, ca.KhungGio, Theme.FontSmall, new Rectangle(x, o.Y, o.Right - x - 4, o.Height), Theme.TextMuted, kieu);
            e.Handled = true;
        }

        private void dgvDinhBien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDinhBien.SelectedCells.Count > 0) dgvDinhBien.ClearSelection();
        }

        private void pnlChuThich_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle vung = pnlChuThich.ClientRectangle;
            int x = Theme.Scale(pnlChuThich, 2);
            if (_lich != null)
            {
                foreach (CaLam ca in _lich.DanhSachCa)
                    x = HoTroPhanCa.VeChuThich(g, pnlChuThich, x, vung, Theme.MauTuHex(ca.MauHienThi, Theme.Primary), ca.TenCa + " " + ca.KhungGio, false);
            }
            int o = Theme.Scale(pnlChuThich, 14);
            Theme.VeBieuTuong(g, Theme.Icon.Dung, 9F, new Rectangle(x, vung.Y, o, vung.Height), Theme.Success);
            x += o + Theme.Scale(pnlChuThich, 4);
            const string daCham = "đã chấm công";
            Size s = TextRenderer.MeasureText(g, daCham, Theme.FontSmall, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, daCham, Theme.FontSmall, new Rectangle(x, vung.Y, s.Width + 2, vung.Height), Theme.TextSecondary,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            x += s.Width + Theme.Scale(pnlChuThich, 18);
            x = HoTroPhanCa.VeChuThich(g, pnlChuThich, x, vung, Theme.ChipCanhBao.Chu, "viền màu: đi muộn, về sớm, nghỉ", true);

            if (_duocSua)
            {
                const string goiY = "Bấm vào ô ngày để phân hoặc hủy ca";
                Size sg = TextRenderer.MeasureText(g, goiY, Theme.FontSmall, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
                if (x + sg.Width < vung.Right)
                    TextRenderer.DrawText(g, goiY, Theme.FontSmall, new Rectangle(vung.Right - sg.Width - 2, vung.Y, sg.Width + 2, vung.Height), Theme.TextMuted,
                        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        #endregion

        #region Thao tác trên ô lịch

        private void dgvLich_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            int hangCu = _hangHover;
            int cotCu = _cotHover;
            _hangHover = e.RowIndex;
            _cotHover = e.ColumnIndex;
            bool laONgay = e.RowIndex >= 0 && ChiSoNgay(e.ColumnIndex) >= 0;
            dgvLich.Cursor = laONgay && _duocSua ? Cursors.Hand : Cursors.Default;
            if (hangCu >= 0 && cotCu >= 0 && hangCu < dgvLich.Rows.Count) dgvLich.InvalidateCell(cotCu, hangCu);
            if (laONgay) dgvLich.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }

        private void dgvLich_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (_hangHover >= 0 && _cotHover >= 0 && _hangHover < dgvLich.Rows.Count) dgvLich.InvalidateCell(_cotHover, _hangHover);
            _hangHover = -1;
            _cotHover = -1;
            dgvLich.Cursor = Cursors.Default;
        }

        private void dgvLich_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;
            if (e.RowIndex < 0 || ChiSoNgay(e.ColumnIndex) < 0) return;
            MoMenuO(e.RowIndex, e.ColumnIndex);
        }

        private void dgvLich_KeyDown(object sender, KeyEventArgs e)
        {
            DataGridViewCell c = dgvLich.CurrentCell;
            if (c == null || c.RowIndex < 0) return;
            int ngay = ChiSoNgay(c.ColumnIndex);
            if (ngay < 0) return;
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space || e.KeyCode == Keys.Apps)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                MoMenuO(c.RowIndex, c.ColumnIndex);
            }
            else if (e.KeyCode == Keys.Delete && _duocSua)
            {
                e.Handled = true;
                DongLichTuan dong = dgvLich.Rows[c.RowIndex].Tag as DongLichTuan;
                if (dong != null && ngay < dong.O.Count) HuyCaChuaCham(dong, dong.O[ngay]);
            }
        }

        /// <summary>Mở menu các ca của một ô: tích = đã phân; ca đã chấm công/không hợp lệ bị khóa kèm lý do.</summary>
        private void MoMenuO(int hang, int cot)
        {
            if (!_duocSua || _lich == null || hang < 0 || hang >= dgvLich.Rows.Count) return;
            int ngay = ChiSoNgay(cot);
            DongLichTuan dong = dgvLich.Rows[hang].Tag as DongLichTuan;
            if (ngay < 0 || dong == null || ngay >= dong.O.Count) return;
            OLichTuan o = dong.O[ngay];
            DateTime ngayO = o.Ngay.Date;
            dgvLich.CurrentCell = dgvLich.Rows[hang].Cells[cot];

            for (int i = mnuO.Items.Count - 1; i >= 0; i--) mnuO.Items[i].Dispose();
            mnuO.Items.Clear();

            ToolStripMenuItem tieuDe = new ToolStripMenuItem(dong.NhanVien.HoTen + "  ·  " + HienThi.TenThu(ngayO.DayOfWeek) + ", " + DinhDang.Ngay(ngayO));
            tieuDe.Enabled = false;
            tieuDe.Font = Theme.FontBodyBold;
            mnuO.Items.Add(tieuDe);
            mnuO.Items.Add(new ToolStripSeparator());

            PhanCaBUS bus = new PhanCaBUS();
            foreach (CaLam ca in _lich.DanhSachCa)
            {
                PhanCaTrongO daCo = null;
                foreach (PhanCaTrongO pc in o.Ca)
                {
                    if (pc.MaCa == ca.MaCa)
                    {
                        daCo = pc;
                        break;
                    }
                }
                ToolStripMenuItem mi = new ToolStripMenuItem(ca.TenCa + "  ·  " + ca.KhungGio, HoTroPhanCa.OMau(ca.MauHienThi));
                mi.Checked = daCo != null;
                string lyDo = null;
                if (daCo != null && daCo.DaChamCong)
                {
                    mi.Enabled = false;
                    mi.Text += "  (đã chấm công)";
                }
                else if (daCo == null)
                {
                    try
                    {
                        List<string> loi = bus.KiemTraPhanCa(dong.NhanVien.MaNV, ca.MaCa, ngayO);
                        if (loi != null && loi.Count > 0) lyDo = string.Join(" ", loi);
                    }
                    catch (Exception ex)
                    {
                        lyDo = ex.Message;
                    }
                    if (lyDo != null)
                    {
                        mi.Enabled = false;
                        mi.ToolTipText = lyDo;
                    }
                }
                else
                {
                    mi.ToolTipText = "Bấm để hủy ca này";
                }
                CaLam caChon = ca;
                PhanCaTrongO pcChon = daCo;
                mi.Click += (s, ev) => DoiCa(dong, ngayO, caChon, pcChon);
                mnuO.Items.Add(mi);
                if (lyDo != null)
                {
                    ToolStripMenuItem dongLyDo = new ToolStripMenuItem(lyDo);
                    dongLyDo.Enabled = false;
                    dongLyDo.Font = Theme.FontSmall;
                    mnuO.Items.Add(dongLyDo);
                }
            }

            int soChuaCham = o.Ca.Count(x => !x.DaChamCong);
            mnuO.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem huy = new ToolStripMenuItem("Hủy các ca chưa chấm công trong ngày", HoTroPhanCa.OMau("#DC2626"));
            huy.Enabled = soChuaCham > 0;
            if (soChuaCham > 0) huy.ForeColor = Theme.Danger;
            huy.Click += (s, ev) => HuyCaChuaCham(dong, o);
            mnuO.Items.Add(huy);

            Rectangle r = dgvLich.GetCellDisplayRectangle(cot, hang, false);
            mnuO.Show(dgvLich, new Point(r.Left, r.Bottom));
        }

        /// <summary>Phân ca (nếu chưa có) hoặc hủy ca (nếu đã phân, chưa chấm công) rồi nạp lại tuần.</summary>
        private void DoiCa(DongLichTuan dong, DateTime ngay, CaLam ca, PhanCaTrongO pc)
        {
            string maNV = dong.NhanVien.MaNV;
            string phamVi = ca.TenCa + " ngày " + ngay.ToString("dd/MM", CultureInfo.InvariantCulture);
            if (pc != null)
                ThucHien(() => new PhanCaBUS().HuyPhanCa(pc.MaPC), "Đã hủy " + phamVi + " của " + dong.NhanVien.HoTen);
            else
                ThucHien(() => new PhanCaBUS().PhanCong(maNV, ca.MaCa, ngay, null), "Đã phân " + phamVi + " cho " + dong.NhanVien.HoTen);
            TaiLich();
        }

        private void HuyCaChuaCham(DongLichTuan dong, OLichTuan o)
        {
            List<PhanCaTrongO> ds = o.Ca.Where(x => !x.DaChamCong).ToList();
            if (ds.Count == 0) return;
            string noiDung = "Hủy " + ds.Count + " ca chưa chấm công của " + dong.NhanVien.HoTen + " ngày " + DinhDang.Ngay(o.Ngay) + "?";
            if (!ThongBao.XacNhan(noiDung, "Hủy phân ca", "Hủy ca", true)) return;
            ThucHien(() =>
            {
                PhanCaBUS bus = new PhanCaBUS();
                foreach (PhanCaTrongO pc in ds) bus.HuyPhanCa(pc.MaPC);
            }, "Đã hủy " + ds.Count + " ca của " + dong.NhanVien.HoTen);
            TaiLich();
        }

        #endregion

        #region Thanh công cụ

        private void DiDenTuan(DateTime ngay)
        {
            _dauTuan = QuyTac.DauTuan(ngay.Date);
            if (dtpNgay.Value.Date != ngay.Date)
            {
                _dangNap = true;
                try
                {
                    dtpNgay.Value = ngay.Date;
                }
                finally
                {
                    _dangNap = false;
                }
            }
            TaiLich();
        }

        private void btnTuanTruoc_Click(object sender, EventArgs e)
        {
            DiDenTuan(_dauTuan.AddDays(-7));
        }

        private void btnTuanSau_Click(object sender, EventArgs e)
        {
            DiDenTuan(_dauTuan.AddDays(7));
        }

        private void btnHomNay_Click(object sender, EventArgs e)
        {
            DiDenTuan(DateTime.Today);
        }

        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            if (_dangNap || LaCheDoThietKe) return;
            if (QuyTac.DauTuan(dtpNgay.Value.Date) != _dauTuan) DiDenTuan(dtpNgay.Value.Date);
        }

        private void cboBoPhan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangNap || LaCheDoThietKe) return;
            TaiLich();
        }

        private void cbo_DrawItem(object sender, DrawItemEventArgs e)
        {
            HoTroPhanCa.VeMucCombo(sender, e);
        }

        /// <summary>Phạm vi đang lọc để ghi vào câu xác nhận: "" hoặc " của bộ phận Bếp".</summary>
        private string PhamViBoPhan()
        {
            HoTroPhanCa.Muc m = cboBoPhan.SelectedItem as HoTroPhanCa.Muc;
            return m == null || m.Ma == null ? "" : " của bộ phận " + m.Ten;
        }

        private string TenTuan(DateTime dau)
        {
            return "tuần " + HoTroPhanCa.TuanIso(dau) + " (" + HoTroPhanCa.KhoangTuan(dau) + ")";
        }

        private static void BaoKetQua(KetQuaThaoTac kq)
        {
            if (kq == null) return;
            if (kq.SoThanhCong > 0) ThongBao.ThanhCong(kq.TomTat);
            else ThongBao.ThongTin(kq.TomTat);
        }

        private void btnPhanCaHangLoat_Click(object sender, EventArgs e)
        {
            if (!_duocSua) return;
            DateTime tuanSau = QuyTac.DauTuan(DateTime.Today).AddDays(7);
            DateTime goiY = _dauTuan > tuanSau ? _dauTuan : tuanSau;
            using (FrmPhanCaHangLoat f = new FrmPhanCaHangLoat(HoTroPhanCa.MaDangChon(cboBoPhan), goiY))
            {
                if (f.ShowDialog(FindForm()) == DialogResult.OK) TaiLich();
            }
        }

        private void btnSaoChep_Click(object sender, EventArgs e)
        {
            if (!_duocSua) return;
            DateTime dich = _dauTuan;
            DateTime nguon = dich.AddDays(-7);
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhan);
            string noiDung = "Sao chép lịch phân ca " + TenTuan(nguon) + PhamViBoPhan() + " sang " + TenTuan(dich) + "?"
                             + Environment.NewLine + "Các ca đã có hoặc không hợp lệ sẽ được bỏ qua.";
            if (!ThongBao.XacNhan(noiDung, "Sao chép tuần trước", "Sao chép", false)) return;
            KetQuaThaoTac kq = null;
            if (ThucHien(() => kq = new PhanCaBUS().SaoChepTuan(nguon, dich, maBP))) BaoKetQua(kq);
            TaiLich();
        }

        private void btnXoaLich_Click(object sender, EventArgs e)
        {
            if (!_duocSua) return;
            DateTime dau = _dauTuan;
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhan);
            string noiDung = "Xóa toàn bộ lịch phân ca " + TenTuan(dau) + PhamViBoPhan() + "?"
                             + Environment.NewLine + "Các ca đã chấm công sẽ được giữ lại.";
            if (!ThongBao.XacNhan(noiDung, "Xóa lịch tuần", "Xóa lịch", true)) return;
            KetQuaThaoTac kq = null;
            if (ThucHien(() => kq = new PhanCaBUS().XoaLichTuan(dau, maBP))) BaoKetQua(kq);
            TaiLich();
        }

        private void btnInLich_Click(object sender, EventArgs e)
        {
            DateTime dau = _dauTuan;
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhan);
            string duongDan = null;
            if (!ThucHien(() => duongDan = new BaoCaoBUS().XuatLichPhanCaTuan(dau, maBP))) return;
            using (FrmXemBaoCao f = new FrmXemBaoCao("Lịch phân ca " + TenTuan(dau) + PhamViBoPhan(), duongDan))
            {
                f.ShowDialog(FindForm());
            }
        }

        #endregion
    }
}
