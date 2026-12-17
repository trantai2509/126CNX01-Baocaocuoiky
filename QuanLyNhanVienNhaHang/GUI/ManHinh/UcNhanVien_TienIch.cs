using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>Một mục chọn của ComboBox: giá trị thật và tên hiển thị.</summary>
    internal sealed class UcNhanVien_MucChon
    {
        /// <summary>Tạo mục chọn với giá trị và tên hiển thị.</summary>
        public UcNhanVien_MucChon(object giaTri, string ten)
        {
            GiaTri = giaTri;
            Ten = ten ?? "";
        }

        /// <summary>Giá trị thật (null = "Tất cả" hoặc "Chưa có").</summary>
        public object GiaTri { get; private set; }

        /// <summary>Tên hiển thị.</summary>
        public string Ten { get; private set; }

        /// <summary>Tên hiển thị (ComboBox dùng để vẽ mục).</summary>
        public override string ToString()
        {
            return Ten;
        }
    }

    /// <summary>Các hàm tiện ích dùng chung cho màn hình Nhân viên, Bộ phận và Ca làm.</summary>
    internal static class UcNhanVien_TienIch
    {
        /// <summary>Vẽ một mục của ComboBox tự vẽ: nền trắng, mục đang trỏ tô màu nhấn, chữ căn giữa theo chiều dọc.</summary>
        public static void VeMucComboBox(ComboBox cbo, DrawItemEventArgs e)
        {
            if (cbo == null) return;
            bool laOChinh = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
            bool dangTro = !laOChinh && (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color nen = dangTro ? Theme.PrimarySoft : (cbo.Enabled ? cbo.BackColor : Theme.SurfaceAlt);
            using (SolidBrush b = new SolidBrush(nen))
            {
                e.Graphics.FillRectangle(b, e.Bounds);
            }
            if (e.Index < 0 || e.Index >= cbo.Items.Count) return;
            string chu = cbo.GetItemText(cbo.Items[e.Index]);
            Color mauChu = !cbo.Enabled ? Theme.TextMuted : (dangTro ? Theme.Primary : Theme.TextPrimary);
            Rectangle r = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 10), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, chu, cbo.Font, r, mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }

        /// <summary>Nạp danh sách MucChon vào ComboBox (giữ lựa chọn cũ); mục "Tất cả" được đổi tên nếu có tenTatCa.</summary>
        public static void NapMucChon(ComboBox cbo, IEnumerable<MucChon> ds, string tenTatCa)
        {
            object cu = GiaTriChon(cbo);
            cbo.BeginUpdate();
            try
            {
                cbo.Items.Clear();
                if (ds != null)
                {
                    foreach (MucChon m in ds)
                    {
                        string ten = m.GiaTri == null && !string.IsNullOrEmpty(tenTatCa) ? tenTatCa : m.Ten;
                        cbo.Items.Add(new UcNhanVien_MucChon(m.GiaTri, ten));
                    }
                }
            }
            finally
            {
                cbo.EndUpdate();
            }
            ChonGiaTri(cbo, cu);
        }

        /// <summary>Giá trị của mục đang chọn (null nếu chưa chọn hoặc mục "Tất cả").</summary>
        public static object GiaTriChon(ComboBox cbo)
        {
            UcNhanVien_MucChon m = cbo.SelectedItem as UcNhanVien_MucChon;
            return m == null ? null : m.GiaTri;
        }

        /// <summary>Chọn mục có giá trị bằng giaTri; không có thì chọn mục đầu tiên.</summary>
        public static void ChonGiaTri(ComboBox cbo, object giaTri)
        {
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                UcNhanVien_MucChon m = cbo.Items[i] as UcNhanVien_MucChon;
                if (m != null && Equals(m.GiaTri, giaTri))
                {
                    cbo.SelectedIndex = i;
                    return;
                }
            }
            cbo.SelectedIndex = cbo.Items.Count > 0 ? 0 : -1;
        }

        /// <summary>Chọn (và cuộn tới) dòng đầu tiên có đối tượng thỏa điều kiện; trả về false nếu không có.</summary>
        public static bool ChonDong(DataGridView dgv, Func<object, bool> khop)
        {
            if (khop == null) return false;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                if (r.DataBoundItem == null || !khop(r.DataBoundItem)) continue;
                DataGridViewCell o = null;
                foreach (DataGridViewCell c in r.Cells)
                {
                    if (c.Visible)
                    {
                        o = c;
                        break;
                    }
                }
                if (o != null) dgv.CurrentCell = o;
                dgv.ClearSelection();
                r.Selected = true;
                return true;
            }
            return false;
        }

        /// <summary>Đối tượng gắn với dòng đang chọn (null nếu không có dòng nào được chọn).</summary>
        public static object DongDangChon(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count == 0) return null;
            return dgv.SelectedRows[0].DataBoundItem;
        }

        /// <summary>Màu chip theo trạng thái nhân viên (nhận enum hoặc tên tiếng Việt của trạng thái).</summary>
        public static Theme.ChipColors MauChipTrangThai(object giaTri)
        {
            if (giaTri is TrangThaiNhanVien) return Theme.MauTrangThai((TrangThaiNhanVien)giaTri);
            string s = Convert.ToString(giaTri);
            foreach (TrangThaiNhanVien t in Enum.GetValues(typeof(TrangThaiNhanVien)))
            {
                if (string.Equals(t.Ten(), s, StringComparison.OrdinalIgnoreCase)) return Theme.MauTrangThai(t);
            }
            return Theme.ChipXam;
        }

        /// <summary>Thâm niên dạng "x năm y tháng" tính từ ngày vào làm đến ngày cho trước.</summary>
        public static string ThamNien(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date) return "chưa đến ngày vào làm";
            int thang = (denNgay.Year - tuNgay.Year) * 12 + denNgay.Month - tuNgay.Month;
            if (denNgay.Day < tuNgay.Day) thang--;
            if (thang <= 0) return "dưới 1 tháng";
            int nam = thang / 12;
            thang %= 12;
            if (nam == 0) return thang + " tháng";
            return thang == 0 ? nam + " năm" : nam + " năm " + thang + " tháng";
        }

        /// <summary>Nối các phần khác rỗng bằng dấu phân cách.</summary>
        public static string NoiChuoi(string phanCach, params string[] cacPhan)
        {
            List<string> ds = new List<string>();
            foreach (string s in cacPhan)
            {
                if (!string.IsNullOrWhiteSpace(s)) ds.Add(s.Trim());
            }
            return string.Join(phanCach, ds);
        }

        /// <summary>Trộn màu a với màu b theo tỉ lệ t (0 = a, 1 = b).</summary>
        public static Color Tron(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        /// <summary>Mã màu dạng "#RRGGBB".</summary>
        public static string MaHex(Color c)
        {
            return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
        }

        /// <summary>Màu chữ (trắng hoặc tối) dễ đọc trên nền cho trước.</summary>
        public static Color ChuTrenNen(Color nen)
        {
            double doSang = 0.299 * nen.R + 0.587 * nen.G + 0.114 * nen.B;
            return doSang > 186 ? Theme.TextPrimary : Color.White;
        }

        /// <summary>Kẹp giá trị vào khoảng [Minimum, Maximum] của NumericUpDown.</summary>
        public static decimal KepGiaTri(NumericUpDown nud, decimal giaTri)
        {
            return Math.Max(nud.Minimum, Math.Min(nud.Maximum, giaTri));
        }
    }
}
