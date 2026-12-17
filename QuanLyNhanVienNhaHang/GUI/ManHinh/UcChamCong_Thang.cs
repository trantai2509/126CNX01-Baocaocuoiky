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
    // Phần của UcChamCong: thẻ "Tổng hợp tháng" và "Bảng chấm công tháng".
    public partial class UcChamCong
    {
        private static readonly Color MauCuoiTuan = Color.FromArgb(241, 244, 248);
        private static readonly Color MauCuoiTuanTieuDe = Color.FromArgb(230, 235, 242);
        private readonly List<DataGridViewColumn> _cotNgayBang = new List<DataGridViewColumn>();
        private BangChamCongThang _bang;

        /// <summary>Định dạng lưới của hai thẻ theo tháng (gọi một lần trong constructor, ngoài chế độ thiết kế).</summary>
        private void KhoiTaoLuoiThang()
        {
            GridHelper.ApDung(dgvThang);
            dgvThang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvThang.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dgvThang.ColumnHeadersHeight = Theme.Scale(dgvThang, 44);
            foreach (DataGridViewColumn c in new DataGridViewColumn[] { colCaPhan, colDiLam, colDungGio, colMuonTH, colVeSom, colNghiP, colNghiK, colChuaCham })
                GridHelper.CanGiua(c);
            GridHelper.DinhDangSo(colGioLamTH, "#,##0.##");
            GridHelper.DinhDangSo(colTangCaTH, "#,##0.##");
            GridHelper.DinhDangSo(colNgayCong, "#,##0.##");
            colNgayCong.DefaultCellStyle.Font = Theme.FontBodyBold;
            GridHelper.TrangThaiRong(dgvThang, "Chưa có dữ liệu chấm công trong tháng và bộ phận đã chọn");

            GridHelper.ApDung(dgvBang);
            dgvBang.RowTemplate.Height = Theme.Scale(dgvBang, 40);
            dgvBang.ColumnHeadersHeight = Theme.Scale(dgvBang, 44);
            dgvBang.ColumnHeadersDefaultCellStyle.Padding = new Padding(2, 0, 2, 0);
            dgvBang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            foreach (DataGridViewColumn c in new DataGridViewColumn[] { colNgayCongB, colMuonB, colNghiB, colTCB })
            {
                GridHelper.CanGiua(c);
                c.DefaultCellStyle.FormatProvider = DinhDang.VanHoa;
                c.DefaultCellStyle.Padding = new Padding(0);
            }
            colNgayCongB.DefaultCellStyle.Format = "#,##0.##";
            colNgayCongB.DefaultCellStyle.Font = Theme.FontBodyBold;
            colTCB.DefaultCellStyle.Format = "#,##0.#";
            GridHelper.TrangThaiRong(dgvBang, "Chưa có nhân viên nào trong bảng chấm công tháng này");
            // Đăng ký SAU GridHelper.ApDung để phần vẽ tiêu đề ngày (số ngày + thứ) đè lên tiêu đề mặc định.
            dgvBang.CellPainting += dgvBang_CellPainting;
        }

        #region Thẻ "Tổng hợp tháng"

        private void TaiTongHop()
        {
            int thang = dtpThang.Value.Month;
            int nam = dtpThang.Value.Year;
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhanThang);
            List<DongTongHopChamCong> ds = null;
            if (!ThucHien(() => ds = new ChamCongBUS().TongHopThang(thang, nam, maBP))) return;
            _canTaiThang = false;
            ds = ds ?? new List<DongTongHopChamCong>();

            DataGridViewRow cu = dgvThang.CurrentRow;
            DongTongHopChamCong dongCu = cu == null ? null : cu.DataBoundItem as DongTongHopChamCong;
            string maCu = dongCu == null ? null : dongCu.MaNV;
            int cuon = dgvThang.FirstDisplayedScrollingRowIndex;
            dgvThang.DataSource = null;
            dgvThang.DataSource = ds;
            int chon = maCu == null ? -1 : ds.FindIndex(x => x.MaNV == maCu);
            if (chon >= 0)
            {
                dgvThang.CurrentCell = dgvThang.Rows[chon].Cells[colHoTenTH.Index];
                dgvThang.Rows[chon].Selected = true;
            }
            else dgvThang.ClearSelection();
            if (cuon > 0 && cuon < dgvThang.Rows.Count) dgvThang.FirstDisplayedScrollingRowIndex = cuon;

            int caDiLam = ds.Sum(x => x.SoCaDiLam);
            int dungGio = ds.Sum(x => x.DungGio);
            string tyLe = caDiLam == 0 ? "—" : Math.Round(dungGio * 100m / caDiLam, 1).ToString("0.#", DinhDang.VanHoa) + "%";
            cardThang.TieuDe = "Tổng hợp chấm công · " + DinhDang.ThangNam(thang, nam);
            cardThang.MoTaTieuDe = ds.Count + " nhân viên · " + DinhDang.So(ds.Sum(x => x.TongGioLam)) + " giờ làm · "
                                   + DinhDang.So(ds.Sum(x => x.TongGioTangCa)) + " giờ tăng ca · " + tyLe + " đúng giờ";
            CanCotThang();
        }

        private void CanCotThang()
        {
            AnCotTheoBeRong(dgvThang, colMaTH, colBoPhanTH);
        }

        private void dgvThang_Resize(object sender, EventArgs e)
        {
            if (!LaCheDoThietKe) CanCotThang();
        }

        private void dgvThang_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !(e.Value is int)) return;
            int v = (int)e.Value;
            if (v == 0)
            {
                e.CellStyle.ForeColor = Theme.TextMuted;
                return;
            }
            if (e.ColumnIndex == colMuonTH.Index || e.ColumnIndex == colChuaCham.Index) e.CellStyle.ForeColor = Theme.ChipCanhBao.Chu;
            else if (e.ColumnIndex == colVeSom.Index) e.CellStyle.ForeColor = Theme.ChipTim.Chu;
            else if (e.ColumnIndex == colNghiK.Index) e.CellStyle.ForeColor = Theme.ChipNguy.Chu;
            else if (e.ColumnIndex == colNghiP.Index) e.CellStyle.ForeColor = Theme.ChipThongTin.Chu;
        }

        /// <summary>Cột "% đúng giờ": thanh tiến độ (xanh ≥ 90%, vàng ≥ 75%, đỏ dưới 75%) và số phần trăm.</summary>
        private void dgvThang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colTyLe.Index || e.RowIndex >= dgvThang.Rows.Count) return;
            DongTongHopChamCong d = dgvThang.Rows[e.RowIndex].DataBoundItem as DongTongHopChamCong;
            if (d == null) return;
            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
            Graphics g = e.Graphics;
            Rectangle o = e.CellBounds;
            TextFormatFlags kieu = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
            if (d.SoCaDiLam <= 0)
            {
                TextRenderer.DrawText(g, "—", Theme.FontBody, o, Theme.TextMuted, kieu | TextFormatFlags.HorizontalCenter);
                e.Handled = true;
                return;
            }
            decimal tyLe = Math.Max(0m, Math.Min(100m, d.TyLeDungGio));
            int le = Theme.Scale(dgvThang, 10);
            int rongChu = Theme.Scale(dgvThang, 46);
            int cao = Theme.Scale(dgvThang, 8);
            Rectangle thanh = new Rectangle(o.X + le, o.Y + (o.Height - cao) / 2, Math.Max(Theme.Scale(dgvThang, 16), o.Width - 2 * le - rongChu), cao);
            Color mau = tyLe >= 90m ? Theme.Success : (tyLe >= 75m ? Theme.Warning : Theme.Danger);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(thanh, cao / 2))
            using (SolidBrush b = new SolidBrush(Theme.Border))
            {
                g.FillPath(b, p);
            }
            int rongDay = (int)Math.Round(thanh.Width * (double)tyLe / 100.0);
            if (rongDay > 0)
            {
                Rectangle day = new Rectangle(thanh.X, thanh.Y, Math.Max(cao, rongDay), cao);
                using (GraphicsPath p = Theme.TaoDuongBoGoc(day, cao / 2))
                using (SolidBrush b = new SolidBrush(mau))
                {
                    g.FillPath(b, p);
                }
            }
            g.SmoothingMode = SmoothingMode.None;
            TextRenderer.DrawText(g, tyLe.ToString("0.#", DinhDang.VanHoa) + "%", Theme.FontSmallBold,
                new Rectangle(thanh.Right + Theme.Scale(dgvThang, 6), o.Y, rongChu, o.Height), Theme.TextPrimary, kieu | TextFormatFlags.Left);
            e.Handled = true;
        }

        private void LocThang_ThayDoi(object sender, EventArgs e)
        {
            if (_dangNap || LaCheDoThietKe || !_daKhoiTao) return;
            if (sender == dtpThang) DongBoThang(dtpThang, dtpThangBang);
            TaiTongHop();
        }

        private void btnLamMoiThang_Click(object sender, EventArgs e)
        {
            TaiTongHop();
        }

        /// <summary>Giữ hai thẻ theo tháng cùng một tháng; thẻ còn lại sẽ nạp lại khi mở.</summary>
        private void DongBoThang(DateTimePicker nguon, DateTimePicker dich)
        {
            DateTime dau = new DateTime(nguon.Value.Year, nguon.Value.Month, 1);
            if (dich.Value.Year == dau.Year && dich.Value.Month == dau.Month) return;
            _dangNap = true;
            try
            {
                dich.Value = dau;
            }
            finally
            {
                _dangNap = false;
            }
            if (dich == dtpThang) _canTaiThang = true;
            else _canTaiBang = true;
        }

        #endregion

        #region Thẻ "Bảng chấm công tháng"

        private void TaiBang()
        {
            int thang = dtpThangBang.Value.Month;
            int nam = dtpThangBang.Value.Year;
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhanBang);
            BangChamCongThang bang = null;
            if (!ThucHien(() => bang = new ChamCongBUS().LayBangChamCongThang(thang, nam, maBP)) || bang == null) return;
            _canTaiBang = false;

            DataGridViewRow cu = dgvBang.CurrentRow;
            DongBangChamCong dongCu = cu == null ? null : cu.Tag as DongBangChamCong;
            string maCu = dongCu == null ? null : dongCu.MaNV;
            int cuon = dgvBang.FirstDisplayedScrollingRowIndex;

            _bang = bang;
            dgvBang.Rows.Clear();
            TaoCotNgay(bang);
            int chon = -1;
            foreach (DongBangChamCong d in bang.Dong)
            {
                int i = dgvBang.Rows.Add();
                DataGridViewRow r = dgvBang.Rows[i];
                r.Tag = d;
                r.Cells[colNVBang.Index].Value = d.HoTen;
                for (int n = 1; n <= _cotNgayBang.Count; n++)
                {
                    string kyHieu = d.KyHieu != null && n < d.KyHieu.Length ? (d.KyHieu[n] ?? "") : "";
                    DataGridViewCell o = r.Cells[_cotNgayBang[n - 1].Index];
                    o.Value = kyHieu;
                    if (kyHieu.Length > 0) o.ToolTipText = _cotNgayBang[n - 1].ToolTipText + ": " + NghiaKyHieu(kyHieu);
                }
                r.Cells[colNgayCongB.Index].Value = d.NgayCong;
                r.Cells[colMuonB.Index].Value = d.SoLanDiMuon;
                r.Cells[colNghiB.Index].Value = d.SoNgayNghi;
                r.Cells[colTCB.Index].Value = d.SoGioTangCa;
                if (maCu != null && d.MaNV == maCu) chon = i;
            }
            if (chon >= 0)
            {
                dgvBang.CurrentCell = dgvBang.Rows[chon].Cells[colNVBang.Index];
                dgvBang.Rows[chon].Selected = true;
            }
            else dgvBang.ClearSelection();
            if (cuon > 0 && cuon < dgvBang.Rows.Count) dgvBang.FirstDisplayedScrollingRowIndex = cuon;

            cardBang.TieuDe = "Bảng chấm công · " + DinhDang.ThangNam(thang, nam);
            cardBang.MoTaTieuDe = bang.Dong.Count + " nhân viên · " + bang.SoNgay + " ngày · tổng "
                                  + DinhDang.So(bang.Dong.Sum(x => x.NgayCong)) + " ngày công";
            CanCotBang();
        }

        /// <summary>Tạo lại các cột ngày (1..số ngày của tháng) nằm giữa cột "Nhân viên" và các cột tổng.</summary>
        private void TaoCotNgay(BangChamCongThang bang)
        {
            foreach (DataGridViewColumn c in _cotNgayBang)
            {
                dgvBang.Columns.Remove(c);
                c.Dispose();
            }
            _cotNgayBang.Clear();
            for (int n = 1; n <= bang.SoNgay; n++)
            {
                DateTime ngay = new DateTime(bang.Nam, bang.Thang, n);
                DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
                c.Name = "colNgay" + n;
                c.HeaderText = n.ToString(CultureInfo.InvariantCulture);
                c.Tag = ngay;
                c.ReadOnly = true;
                c.SortMode = DataGridViewColumnSortMode.NotSortable;
                c.Resizable = DataGridViewTriState.False;
                c.MinimumWidth = Theme.Scale(dgvBang, 20);
                c.Width = Theme.Scale(dgvBang, 26);
                c.ToolTipText = HienThi.TenThu(ngay.DayOfWeek) + ", " + DinhDang.Ngay(ngay);
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                c.DefaultCellStyle.Padding = new Padding(0);
                dgvBang.Columns.Insert(n, c);
                _cotNgayBang.Add(c);
            }
        }

        /// <summary>Chia đều bề rộng còn lại cho các cột ngày (tối thiểu 22px) để vừa khung, không cuộn ngang.</summary>
        private void CanCotBang()
        {
            if (_cotNgayBang.Count == 0) return;
            int rong = BeRongKhaDung(dgvBang);
            int coDinh = colNVBang.Width + colNgayCongB.Width + colMuonB.Width + colNghiB.Width + colTCB.Width;
            int w = Math.Max(Theme.Scale(dgvBang, 21), (rong - coDinh) / _cotNgayBang.Count);
            foreach (DataGridViewColumn c in _cotNgayBang)
            {
                if (c.Width != w) c.Width = w;
            }
        }

        private void dgvBang_Resize(object sender, EventArgs e)
        {
            if (!LaCheDoThietKe) CanCotBang();
        }

        private void dgvBang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex < 0 || _bang == null) return;
            DataGridViewColumn cot = dgvBang.Columns[e.ColumnIndex];
            Graphics g = e.Graphics;
            Rectangle o = e.CellBounds;
            if (cot.Tag is DateTime)
            {
                DateTime ngay = (DateTime)cot.Tag;
                bool cuoiTuan = ngay.DayOfWeek == DayOfWeek.Saturday || ngay.DayOfWeek == DayOfWeek.Sunday;
                bool homNay = ngay == DateTime.Today;
                if (e.RowIndex == -1)
                {
                    VeTieuDeNgay(g, o, ngay, cuoiTuan, homNay);
                    e.Handled = true;
                    return;
                }
                if (e.RowIndex < 0) return;
                bool chon = (e.State & DataGridViewElementStates.Selected) != 0;
                Color nen = e.RowIndex % 2 == 1 ? Theme.SurfaceAlt : Theme.Surface;
                if (cuoiTuan) nen = MauCuoiTuan;
                if (homNay) nen = Theme.PrimarySoft;
                if (chon) nen = homNay ? Theme.PrimaryTint : Theme.PrimarySoft;
                using (SolidBrush b = new SolidBrush(nen)) g.FillRectangle(b, o);
                using (Pen p = new Pen(dgvBang.GridColor)) g.DrawLine(p, o.Left, o.Bottom - 1, o.Right, o.Bottom - 1);
                string kyHieu = Convert.ToString(e.Value) ?? "";
                if (kyHieu.Length > 0) VeKyHieu(g, dgvBang, new Rectangle(o.X + 2, o.Y + Theme.Scale(dgvBang, 7), o.Width - 5, o.Height - Theme.Scale(dgvBang, 14) - 1), kyHieu);
                e.Handled = true;
                return;
            }
            if (e.RowIndex >= 0 && e.ColumnIndex == colNVBang.Index)
            {
                DongBangChamCong d = dgvBang.Rows[e.RowIndex].Tag as DongBangChamCong;
                if (d == null) return;
                e.Paint(o, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
                int x = o.X + Theme.Scale(dgvBang, 10);
                int rong = Math.Max(0, o.Right - x - 4);
                int giua = o.Y + o.Height / 2;
                TextFormatFlags kieu = TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
                TextRenderer.DrawText(g, d.HoTen, Theme.FontBodyBold, new Rectangle(x, giua - Theme.Scale(dgvBang, 19), rong, Theme.Scale(dgvBang, 19)),
                    Theme.TextPrimary, kieu | TextFormatFlags.Bottom);
                TextRenderer.DrawText(g, d.MaNV + (string.IsNullOrEmpty(d.TenBoPhan) ? "" : " · " + d.TenBoPhan), Theme.FontSmall,
                    new Rectangle(x, giua + 1, rong, Theme.Scale(dgvBang, 17)), Theme.TextMuted, kieu | TextFormatFlags.Top);
                e.Handled = true;
            }
        }

        private void VeTieuDeNgay(Graphics g, Rectangle o, DateTime ngay, bool cuoiTuan, bool homNay)
        {
            Color nen = homNay ? Theme.PrimarySoft : (cuoiTuan ? MauCuoiTuanTieuDe : dgvBang.ColumnHeadersDefaultCellStyle.BackColor);
            using (SolidBrush b = new SolidBrush(nen)) g.FillRectangle(b, o);
            using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, o.Left, o.Bottom - 1, o.Right, o.Bottom - 1);
            Color chu = homNay ? Theme.PrimaryHover : (cuoiTuan ? Theme.TextPrimary : Theme.TextSecondary);
            int giua = o.Y + o.Height / 2;
            TextFormatFlags kieu = TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(g, ngay.Day.ToString(CultureInfo.InvariantCulture), Theme.FontSmallBold,
                new Rectangle(o.X, giua - Theme.Scale(dgvBang, 17), o.Width, Theme.Scale(dgvBang, 17)), chu, kieu | TextFormatFlags.Bottom);
            TextRenderer.DrawText(g, HienThi.TenThuNgan(ngay.DayOfWeek), Theme.LayFont("Segoe UI", 7.5F),
                new Rectangle(o.X, giua + 1, o.Width, Theme.Scale(dgvBang, 15)), homNay ? Theme.PrimaryHover : Theme.TextMuted, kieu | TextFormatFlags.Top);
        }

        /// <summary>Ô ký hiệu bo góc tô màu theo ký hiệu "nặng" nhất (nhiều ca trong ngày nối bằng "/").</summary>
        private static void VeKyHieu(Graphics g, Control c, Rectangle r, string kyHieu)
        {
            if (r.Width <= 2 || r.Height <= 2) return;
            Color nen;
            Color chu;
            MauKyHieu(kyHieu, out nen, out chu);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(r, Theme.Scale(c, 4)))
            using (SolidBrush b = new SolidBrush(nen))
            {
                g.FillPath(b, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            Font f = kyHieu.Length > 2 ? Theme.LayFont("Segoe UI Semibold", 6.75F)
                : (kyHieu.Length == 2 ? Theme.LayFont("Segoe UI Semibold", 8F) : Theme.FontSmallBold);
            TextRenderer.DrawText(g, kyHieu, f, r, chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
        }

        private static int MucDoKyHieu(string kyHieu)
        {
            switch (kyHieu)
            {
                case "K": return 7;
                case "MS": return 6;
                case "S": return 5;
                case "M": return 4;
                case "?": return 3;
                case "P": return 2;
                case "X": return 1;
                default: return 0;
            }
        }

        private static void MauKyHieu(string kyHieu, out Color nen, out Color chu)
        {
            string chon = "";
            int mucDo = -1;
            foreach (string phan in (kyHieu ?? "").Split('/'))
            {
                string k = phan.Trim();
                int m = MucDoKyHieu(k);
                if (m > mucDo)
                {
                    mucDo = m;
                    chon = k;
                }
            }
            switch (chon)
            {
                case "X":
                    nen = Theme.SuccessSoft;
                    chu = Theme.ChipThanhCong.Chu;
                    break;
                case "M":
                    nen = Theme.WarningSoft;
                    chu = Theme.ChipCanhBao.Chu;
                    break;
                case "S":
                case "MS":
                    nen = Theme.PrimaryTint;
                    chu = Theme.PrimaryHover;
                    break;
                case "P":
                    nen = Theme.InfoSoft;
                    chu = Theme.ChipThongTin.Chu;
                    break;
                case "K":
                    nen = Theme.DangerSoft;
                    chu = Theme.ChipNguy.Chu;
                    break;
                case "?":
                    nen = Theme.ChipXam.Nen;
                    chu = Theme.TextSecondary;
                    break;
                default:
                    nen = Color.FromArgb(246, 248, 251);
                    chu = Theme.BorderStrong;
                    break;
            }
        }

        private static string NghiaKyHieu(string kyHieu)
        {
            List<string> nghia = new List<string>();
            foreach (string phan in kyHieu.Split('/'))
            {
                switch (phan.Trim())
                {
                    case "X": nghia.Add("Đúng giờ"); break;
                    case "M": nghia.Add("Đi muộn"); break;
                    case "S": nghia.Add("Về sớm"); break;
                    case "MS": nghia.Add("Muộn & về sớm"); break;
                    case "P": nghia.Add("Nghỉ có phép"); break;
                    case "K": nghia.Add("Nghỉ không phép"); break;
                    case "?": nghia.Add("Chưa chấm công"); break;
                    case "-": nghia.Add("Chưa đến ngày"); break;
                    default: nghia.Add(phan.Trim()); break;
                }
            }
            return string.Join(" / ", nghia);
        }

        private void pnlChuGiai_Paint(object sender, PaintEventArgs e)
        {
            string[] kyHieu = { "X", "M", "S", "MS", "P", "K", "?", "-" };
            Graphics g = e.Graphics;
            Rectangle vung = pnlChuGiai.ClientRectangle;
            int x = Theme.Scale(pnlChuGiai, 4);
            int cao = Theme.Scale(pnlChuGiai, 20);
            TextFormatFlags kieu = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
            foreach (string k in kyHieu)
            {
                int rong = Theme.Scale(pnlChuGiai, k.Length > 1 ? 28 : 22);
                VeKyHieu(g, pnlChuGiai, new Rectangle(x, vung.Y + (vung.Height - cao) / 2, rong, cao), k);
                x += rong + Theme.Scale(pnlChuGiai, 6);
                string nghia = NghiaKyHieu(k);
                Size s = TextRenderer.MeasureText(g, nghia, Theme.FontSmall, Size.Empty, kieu);
                TextRenderer.DrawText(g, nghia, Theme.FontSmall, new Rectangle(x, vung.Y, s.Width + 2, vung.Height), Theme.TextSecondary, kieu);
                x += s.Width + Theme.Scale(pnlChuGiai, 16);
            }
            const string cuoiTuan = "Cột nền xám: thứ Bảy, Chủ nhật";
            Size sc = TextRenderer.MeasureText(g, cuoiTuan, Theme.FontSmall, Size.Empty, kieu);
            if (x + sc.Width < vung.Right)
                TextRenderer.DrawText(g, cuoiTuan, Theme.FontSmall, new Rectangle(vung.Right - sc.Width - 4, vung.Y, sc.Width + 2, vung.Height), Theme.TextMuted, kieu);
        }

        private void LocBang_ThayDoi(object sender, EventArgs e)
        {
            if (_dangNap || LaCheDoThietKe || !_daKhoiTao) return;
            if (sender == dtpThangBang) DongBoThang(dtpThangBang, dtpThang);
            TaiBang();
        }

        private void btnInBang_Click(object sender, EventArgs e)
        {
            int thang = dtpThangBang.Value.Month;
            int nam = dtpThangBang.Value.Year;
            string maBP = HoTroPhanCa.MaDangChon(cboBoPhanBang);
            string duongDan = null;
            if (!ThucHien(() => duongDan = new BaoCaoBUS().XuatBangChamCongThang(thang, nam, maBP))) return;
            using (FrmXemBaoCao f = new FrmXemBaoCao("Bảng chấm công · " + DinhDang.ThangNam(thang, nam), duongDan))
            {
                f.ShowDialog(FindForm());
            }
        }

        #endregion
    }
}
