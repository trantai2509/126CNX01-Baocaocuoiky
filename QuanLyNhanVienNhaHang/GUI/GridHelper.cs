using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Áp dụng phong cách hiện đại cho DataGridView: không viền, tiêu đề cột nền nhạt, dòng cao 36px,
    /// dòng chọn nền cam nhạt có vạch nhấn, cột trạng thái vẽ dạng viên thuốc, thông điệp khi bảng trống.
    /// </summary>
    public static class GridHelper
    {
        private sealed class TrangThaiLuoi
        {
            public readonly Dictionary<string, Func<object, Theme.ChipColors>> CotChip =
                new Dictionary<string, Func<object, Theme.ChipColors>>(StringComparer.Ordinal);

            public string ThongDiepRong;
        }

        private static readonly ConditionalWeakTable<DataGridView, TrangThaiLuoi> _trangThai =
            new ConditionalWeakTable<DataGridView, TrangThaiLuoi>();

        /// <summary>Chiều cao dòng dữ liệu (px ở 96 DPI).</summary>
        public const int ChieuCaoDong = 36;

        /// <summary>Chiều cao dòng tiêu đề cột (px ở 96 DPI).</summary>
        public const int ChieuCaoTieuDe = 40;

        /// <summary>
        /// Áp dụng phong cách chung: không viền, tiêu đề 40px Semibold nền SurfaceAlt, dòng 36px, xen kẽ màu,
        /// chọn cả dòng (nền PrimarySoft, chữ đậm), chỉ đọc, không thêm/xóa/kéo cao dòng, không tự sinh cột,
        /// không có cột tiêu đề dòng, bật vẽ đệm đôi.
        /// </summary>
        public static void ApDung(DataGridView luoi)
        {
            if (luoi == null) return;
            BatVeDemDoi(luoi);

            luoi.AutoGenerateColumns = false;
            luoi.BorderStyle = BorderStyle.None;
            luoi.BackgroundColor = Theme.Surface;
            luoi.GridColor = Color.FromArgb(237, 241, 245);
            luoi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            luoi.RowHeadersVisible = false;
            luoi.AllowUserToAddRows = false;
            luoi.AllowUserToDeleteRows = false;
            luoi.AllowUserToResizeRows = false;
            luoi.ReadOnly = true;
            luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            luoi.MultiSelect = false;
            luoi.StandardTab = true;
            luoi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            luoi.EditMode = DataGridViewEditMode.EditProgrammatically;

            luoi.EnableHeadersVisualStyles = false;
            luoi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            luoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            luoi.ColumnHeadersHeight = Theme.Scale(luoi, ChieuCaoTieuDe);

            DataGridViewCellStyle tieuDe = luoi.ColumnHeadersDefaultCellStyle;
            tieuDe.BackColor = Theme.SurfaceAlt;
            tieuDe.ForeColor = Theme.TextSecondary;
            tieuDe.SelectionBackColor = Theme.SurfaceAlt;
            tieuDe.SelectionForeColor = Theme.TextSecondary;
            tieuDe.Font = Theme.LayFont("Segoe UI Semibold", 9.5F);
            tieuDe.Padding = new Padding(8, 0, 8, 0);
            tieuDe.WrapMode = DataGridViewTriState.False;
            tieuDe.Alignment = DataGridViewContentAlignment.MiddleLeft;

            DataGridViewCellStyle o = luoi.DefaultCellStyle;
            o.BackColor = Theme.Surface;
            o.ForeColor = Theme.TextPrimary;
            o.SelectionBackColor = Theme.PrimarySoft;
            o.SelectionForeColor = Theme.TextPrimary;
            o.Font = Theme.FontBody;
            o.Padding = new Padding(8, 0, 8, 0);
            o.WrapMode = DataGridViewTriState.False;
            o.FormatProvider = DinhDang.VanHoa;

            luoi.RowsDefaultCellStyle.BackColor = Theme.Surface;
            luoi.AlternatingRowsDefaultCellStyle.BackColor = Theme.SurfaceAlt;
            luoi.AlternatingRowsDefaultCellStyle.SelectionBackColor = Theme.PrimarySoft;
            luoi.AlternatingRowsDefaultCellStyle.SelectionForeColor = Theme.TextPrimary;

            int caoDong = Theme.Scale(luoi, ChieuCaoDong);
            luoi.RowTemplate.Height = caoDong;
            luoi.RowTemplate.MinimumHeight = Math.Min(caoDong, Theme.Scale(luoi, 24));
            foreach (DataGridViewRow d in luoi.Rows) d.Height = caoDong;

            LayTrangThai(luoi);
            luoi.Invalidate();
        }

        /// <summary>Định dạng cột tiền: "#,##0" kiểu Việt Nam (7.500.000), căn phải cả ô và tiêu đề.</summary>
        public static void DinhDangTien(DataGridViewColumn cot)
        {
            if (cot == null) return;
            cot.DefaultCellStyle.Format = "#,##0";
            cot.DefaultCellStyle.FormatProvider = DinhDang.VanHoa;
            cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>Định dạng cột số (mặc định "#,##0.##"), căn phải.</summary>
        public static void DinhDangSo(DataGridViewColumn cot, string dinhDang = "#,##0.##")
        {
            if (cot == null) return;
            cot.DefaultCellStyle.Format = dinhDang;
            cot.DefaultCellStyle.FormatProvider = DinhDang.VanHoa;
            cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        /// <summary>Định dạng cột ngày "dd/MM/yyyy", căn giữa.</summary>
        public static void DinhDangNgay(DataGridViewColumn cot)
        {
            if (cot == null) return;
            cot.DefaultCellStyle.Format = "dd/MM/yyyy";
            cot.DefaultCellStyle.FormatProvider = DinhDang.VanHoa;
            CanGiua(cot);
        }

        /// <summary>Căn giữa cả ô dữ liệu và tiêu đề của cột.</summary>
        public static void CanGiua(DataGridViewColumn cot)
        {
            if (cot == null) return;
            cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        /// <summary>
        /// Vẽ các ô của cột <paramref name="tenCot"/> (Name hoặc DataPropertyName) thành viên thuốc màu.
        /// <paramref name="layMau"/> nhận giá trị gốc của ô (ví dụ enum TrangThaiNhanVien) và trả về cặp màu;
        /// null = dùng <see cref="Theme.MauChip"/>. Giá trị enum của DTO tự hiển thị bằng tên tiếng Việt.
        /// </summary>
        public static void ChipCot(DataGridView luoi, string tenCot, Func<object, Theme.ChipColors> layMau)
        {
            if (luoi == null || string.IsNullOrEmpty(tenCot)) return;
            TrangThaiLuoi tt = LayTrangThai(luoi);
            tt.CotChip[tenCot] = layMau ?? new Func<object, Theme.ChipColors>(Theme.MauChip);
            luoi.Invalidate();
        }

        /// <summary>Hiển thị thông điệp (và biểu tượng) giữa bảng khi bảng không có dòng nào; null/rỗng = tắt.</summary>
        public static void TrangThaiRong(DataGridView luoi, string thongDiep)
        {
            if (luoi == null) return;
            TrangThaiLuoi tt = LayTrangThai(luoi);
            tt.ThongDiepRong = thongDiep;
            luoi.Invalidate();
        }

        /// <summary>Bật DoubleBuffered (thuộc tính protected) bằng phản chiếu để cuộn bảng không nháy.</summary>
        public static void BatVeDemDoi(Control control)
        {
            if (control == null) return;
            try
            {
                PropertyInfo pi = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
                if (pi != null) pi.SetValue(control, true, null);
            }
            catch (Exception)
            {
                // Không bắt buộc.
            }
        }

        #region Vẽ

        private static TrangThaiLuoi LayTrangThai(DataGridView luoi)
        {
            TrangThaiLuoi tt;
            if (_trangThai.TryGetValue(luoi, out tt)) return tt;
            tt = new TrangThaiLuoi();
            _trangThai.Add(luoi, tt);
            luoi.CellPainting += Luoi_CellPainting;
            luoi.RowPostPaint += Luoi_RowPostPaint;
            luoi.Paint += Luoi_Paint;
            luoi.RowsAdded += Luoi_SoDongThayDoi;
            luoi.RowsRemoved += Luoi_SoDongThayDoi;
            luoi.DataBindingComplete += Luoi_DataBindingComplete;
            luoi.Resize += Luoi_Resize;
            return tt;
        }

        private static void Luoi_SoDongThayDoi(object sender, EventArgs e)
        {
            DataGridView luoi = (DataGridView)sender;
            TrangThaiLuoi tt;
            if (_trangThai.TryGetValue(luoi, out tt) && !string.IsNullOrEmpty(tt.ThongDiepRong) && luoi.Rows.Count <= 1)
                luoi.Invalidate();
        }

        private static void Luoi_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ((DataGridView)sender).Invalidate();
        }

        private static void Luoi_Resize(object sender, EventArgs e)
        {
            DataGridView luoi = (DataGridView)sender;
            if (luoi.Rows.Count == 0) luoi.Invalidate();
        }

        private static void Luoi_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            DataGridView luoi = (DataGridView)sender;
            TrangThaiLuoi tt;
            if (!_trangThai.TryGetValue(luoi, out tt)) return;

            if (e.RowIndex == -1 && e.ColumnIndex >= 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);
                using (Pen pen = new Pen(Theme.Border))
                {
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
                }
                e.Handled = true;
                return;
            }
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || tt.CotChip.Count == 0) return;

            DataGridViewColumn cot = luoi.Columns[e.ColumnIndex];
            Func<object, Theme.ChipColors> layMau;
            if (!tt.CotChip.TryGetValue(cot.Name, out layMau)
                && (string.IsNullOrEmpty(cot.DataPropertyName) || !tt.CotChip.TryGetValue(cot.DataPropertyName, out layMau)))
                return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground
                                  | DataGridViewPaintParts.Border | DataGridViewPaintParts.Focus);
            string chu = ChuHienThi(e.Value, e.FormattedValue);
            if (chu.Length > 0)
            {
                Theme.ChipColors mau;
                try { mau = layMau(e.Value); }
                catch (Exception) { mau = Theme.MauChip(e.Value); }
                VeChip(luoi, e.Graphics, e.CellBounds, chu, mau, e.CellStyle != null ? e.CellStyle.Alignment : cot.DefaultCellStyle.Alignment);
            }
            e.Handled = true;
        }

        private static string ChuHienThi(object giaTri, object daDinhDang)
        {
            string f = daDinhDang as string;
            if (giaTri != null && !(giaTri is DBNull) && giaTri.GetType().IsEnum)
            {
                if (!string.IsNullOrEmpty(f) && f != giaTri.ToString()) return f;
                string ten = TenEnum(giaTri);
                return ten ?? giaTri.ToString();
            }
            if (f != null) return f;
            if (daDinhDang != null && !(daDinhDang is DBNull)) return daDinhDang.ToString();
            return giaTri == null || giaTri is DBNull ? "" : giaTri.ToString();
        }

        private static string TenEnum(object giaTri)
        {
            if (giaTri is TrangThaiNhanVien) return ((TrangThaiNhanVien)giaTri).Ten();
            if (giaTri is TrangThaiChamCong) return ((TrangThaiChamCong)giaTri).Ten();
            if (giaTri is TrangThaiBangLuong) return ((TrangThaiBangLuong)giaTri).Ten();
            if (giaTri is VaiTro) return ((VaiTro)giaTri).Ten();
            if (giaTri is GioiTinh) return ((GioiTinh)giaTri).Ten();
            if (giaTri is LoaiHinhLamViec) return ((LoaiHinhLamViec)giaTri).Ten();
            return null;
        }

        private static void VeChip(Control luoi, Graphics g, Rectangle o, string chu, Theme.ChipColors mau, DataGridViewContentAlignment canLe)
        {
            Font f = Theme.FontSmallBold;
            Size coChu = TextRenderer.MeasureText(g, chu, f, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            int dem = Theme.Scale(luoi, 10);
            int cao = Math.Min(o.Height - Theme.Scale(luoi, 8), Theme.Scale(luoi, 24));
            int rong = Math.Min(o.Width - Theme.Scale(luoi, 12), coChu.Width + 2 * dem);
            if (rong <= 0 || cao <= 0) return;

            int x;
            if (canLe == DataGridViewContentAlignment.MiddleCenter || canLe == DataGridViewContentAlignment.TopCenter
                || canLe == DataGridViewContentAlignment.BottomCenter)
                x = o.X + (o.Width - rong) / 2;
            else if (canLe == DataGridViewContentAlignment.MiddleRight || canLe == DataGridViewContentAlignment.TopRight
                     || canLe == DataGridViewContentAlignment.BottomRight)
                x = o.Right - rong - Theme.Scale(luoi, 8);
            else
                x = o.X + Theme.Scale(luoi, 8);
            Rectangle vien = new Rectangle(x, o.Y + (o.Height - cao) / 2, rong, cao);

            GraphicsState trangThai = g.Save();
            g.SetClip(o);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath p = Theme.TaoDuongBoGoc(vien, cao / 2))
            using (SolidBrush b = new SolidBrush(mau.Nen))
            {
                g.FillPath(b, p);
            }
            g.SmoothingMode = SmoothingMode.None;
            TextRenderer.DrawText(g, chu, f, vien, mau.Chu,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            g.Restore(trangThai);
        }

        private static void Luoi_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            DataGridView luoi = (DataGridView)sender;
            if (e.RowIndex < 0 || e.RowIndex >= luoi.Rows.Count) return;
            if ((e.State & DataGridViewElementStates.Selected) == 0) return;
            int rong = Theme.Scale(luoi, 3);
            Rectangle r = e.RowBounds;
            using (SolidBrush b = new SolidBrush(Theme.Primary))
            {
                e.Graphics.FillRectangle(b, r.X, r.Y, rong, r.Height - 1);
            }
        }

        /// <summary>Tô nốt phần thanh tiêu đề bên phải cột cuối (nếu bảng rộng hơn tổng các cột).</summary>
        private static void VePhanTieuDeConLai(DataGridView luoi, Graphics g)
        {
            if (!luoi.ColumnHeadersVisible || luoi.RightToLeft == RightToLeft.Yes) return;
            int phai = luoi.RowHeadersVisible ? luoi.RowHeadersWidth : 0;
            DataGridViewColumn cuoi = luoi.Columns.GetLastColumn(DataGridViewElementStates.Visible, DataGridViewElementStates.None);
            if (cuoi != null)
            {
                Rectangle r = luoi.GetColumnDisplayRectangle(cuoi.Index, false);
                if (r.Width <= 0) return;
                phai = r.Right;
            }
            int rongKhach = luoi.ClientSize.Width;
            foreach (Control c in luoi.Controls)
            {
                VScrollBar cuon = c as VScrollBar;
                if (cuon != null && cuon.Visible) rongKhach -= cuon.Width;
            }
            if (phai >= rongKhach) return;
            int cao = luoi.ColumnHeadersHeight;
            Rectangle vung = new Rectangle(phai, 0, rongKhach - phai, cao);
            using (SolidBrush b = new SolidBrush(luoi.ColumnHeadersDefaultCellStyle.BackColor)) g.FillRectangle(b, vung);
            using (Pen p = new Pen(Theme.Border)) g.DrawLine(p, vung.Left, cao - 1, vung.Right, cao - 1);
        }

        private static void Luoi_Paint(object sender, PaintEventArgs e)
        {
            DataGridView luoi = (DataGridView)sender;
            TrangThaiLuoi tt;
            if (!_trangThai.TryGetValue(luoi, out tt)) return;
            VePhanTieuDeConLai(luoi, e.Graphics);
            if (string.IsNullOrEmpty(tt.ThongDiepRong) || luoi.Rows.Count > 0) return;

            int tren = luoi.ColumnHeadersVisible ? luoi.ColumnHeadersHeight : 0;
            Rectangle vung = new Rectangle(0, tren, luoi.ClientSize.Width, luoi.ClientSize.Height - tren);
            if (vung.Height < Theme.Scale(luoi, 40) || vung.Width < Theme.Scale(luoi, 80)) return;

            Graphics g = e.Graphics;
            int o = Theme.Scale(luoi, 52);
            int caoChu = TextRenderer.MeasureText(g, tt.ThongDiepRong, Theme.FontBody, new Size(vung.Width - 40, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            bool coIcon = vung.Height >= o + caoChu + Theme.Scale(luoi, 40);
            int tong = (coIcon ? o + Theme.Scale(luoi, 12) : 0) + caoChu;
            int y = vung.Y + Math.Max(Theme.Scale(luoi, 8), (vung.Height - tong) / 2);

            if (coIcon)
            {
                Rectangle ko = new Rectangle(vung.X + (vung.Width - o) / 2, y, o, o);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush b = new SolidBrush(Theme.Background)) g.FillEllipse(b, ko);
                g.SmoothingMode = SmoothingMode.None;
                Theme.VeBieuTuong(g, Theme.Icon.DanhSach, 16F, ko, Theme.TextMuted);
                y += o + Theme.Scale(luoi, 12);
            }
            Rectangle kc = new Rectangle(vung.X + 20, y, vung.Width - 40, caoChu + 4);
            TextRenderer.DrawText(g, tt.ThongDiepRong, Theme.FontBody, kc, Theme.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        }

        #endregion
    }
}
