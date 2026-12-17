using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Vẽ biểu đồ (System.Windows.Forms.DataVisualization.Charting) theo phong cách của ứng dụng:
    /// nền trắng, lưới mảnh, bảng màu thương hiệu, nhãn kiểu Việt Nam, trục tiền rút gọn ("12 tr"), chú giải khi rê chuột.
    /// </summary>
    public static class ChartHelper
    {
        private const string DinhDangTien = "TIEN";
        private const string DinhDangSo = "SO";
        private const string TenChuThichTrong = "__TrongRong";
        private const string TenSeriesNen = "__Nen";

        private static readonly ConditionalWeakTable<Chart, object> _daApDung = new ConditionalWeakTable<Chart, object>();

        /// <summary>Màu đường lưới.</summary>
        private static readonly Color MauLuoi = Color.FromArgb(237, 241, 245);

        /// <summary>
        /// Áp dụng phong cách chung cho biểu đồ (tạo ChartArea/Legend nếu chưa có). Gọi nhiều lần không sao.
        /// </summary>
        public static void ApDung(Chart bieuDo)
        {
            if (bieuDo == null) return;
            bieuDo.BackColor = Theme.Surface;
            bieuDo.BorderlineWidth = 0;
            bieuDo.BorderlineDashStyle = ChartDashStyle.NotSet;
            bieuDo.BorderSkin.SkinStyle = BorderSkinStyle.None;
            bieuDo.AntiAliasing = AntiAliasingStyles.All;
            bieuDo.TextAntiAliasingQuality = TextAntiAliasingQuality.High;
            bieuDo.Palette = ChartColorPalette.None;
            bieuDo.PaletteCustomColors = (Color[])Theme.BangMauBieuDo.Clone();

            if (bieuDo.ChartAreas.Count == 0) bieuDo.ChartAreas.Add(new ChartArea("VungChinh"));
            foreach (ChartArea vung in bieuDo.ChartAreas) DinhDangVung(vung);

            if (bieuDo.Legends.Count == 0) bieuDo.Legends.Add(new Legend("ChuGiai"));
            foreach (Legend l in bieuDo.Legends)
            {
                l.BackColor = Color.Transparent;
                l.Font = Theme.FontSmall;
                l.ForeColor = Theme.TextSecondary;
                l.IsTextAutoFit = false;
                l.Docking = Docking.Top;
                l.Alignment = StringAlignment.Far;
                l.LegendStyle = LegendStyle.Row;
            }

            object tam;
            if (!_daApDung.TryGetValue(bieuDo, out tam))
            {
                _daApDung.Add(bieuDo, new object());
                bieuDo.FormatNumber += BieuDo_FormatNumber;
            }
        }

        /// <summary>
        /// Vẽ biểu đồ tròn (hoặc vành khuyên khi <paramref name="doughnut"/> = true): mỗi mục một lát (bỏ qua giá trị ≤ 0),
        /// nhãn phần trăm trong lát đủ lớn, chú giải bên phải "Nhãn (giá trị)".
        /// </summary>
        public static void VeTron(Chart bieuDo, IList<MucThongKe> duLieu, bool doughnut)
        {
            if (bieuDo == null) return;
            ChuanBi(bieuDo);
            List<MucThongKe> ds = duLieu == null ? new List<MucThongKe>() : duLieu.Where(m => m != null && m.GiaTri > 0).ToList();
            decimal tong = ds.Sum(m => m.GiaTri);
            if (ds.Count == 0 || tong <= 0)
            {
                HienTrong(bieuDo);
                return;
            }

            ChartArea vung = bieuDo.ChartAreas[0];
            Legend chuGiai = bieuDo.Legends[0];
            chuGiai.Enabled = true;
            chuGiai.Docking = Docking.Right;
            chuGiai.Alignment = StringAlignment.Center;
            chuGiai.LegendStyle = LegendStyle.Column;

            bool tien = ds.Max(m => m.GiaTri) >= 100000;
            Series s = new Series("TyLe");
            s.ChartArea = vung.Name;
            s.Legend = chuGiai.Name;
            s.ChartType = doughnut ? SeriesChartType.Doughnut : SeriesChartType.Pie;
            s["PieLabelStyle"] = "Inside";
            s["DoughnutRadius"] = "55";
            s["PieStartAngle"] = "270";
            s.BorderColor = Color.White;
            s.BorderWidth = 2;
            s.Font = Theme.FontSmallBold;
            s.LabelForeColor = Color.White;

            for (int i = 0; i < ds.Count; i++)
            {
                MucThongKe m = ds[i];
                int idx = s.Points.AddXY(m.Nhan ?? "", (double)m.GiaTri);
                DataPoint p = s.Points[idx];
                p.Color = Theme.BangMauBieuDo[i % Theme.BangMauBieuDo.Length];
                double phanTram = (double)(m.GiaTri / tong) * 100.0;
                p.Label = phanTram >= 7 ? phanTram.ToString("0", DinhDang.VanHoa) + "%" : " ";
                string giaTri = tien ? RutGonTien((double)m.GiaTri) : DinhDang.So(m.GiaTri);
                p.LegendText = (m.Nhan ?? "") + " (" + giaTri + ")";
                p.ToolTip = (m.Nhan ?? "") + ": " + (tien ? DinhDang.Tien(m.GiaTri) : DinhDang.So(m.GiaTri))
                            + " (" + phanTram.ToString("0.#", DinhDang.VanHoa) + "%)";
            }
            bieuDo.Series.Add(s);
        }

        /// <summary>
        /// Vẽ biểu đồ cột (dọc) hoặc thanh ngang (<paramref name="ngang"/> = true) từ GiaTri;
        /// khi <paramref name="tenSeries2"/> khác null vẽ thêm chuỗi thứ hai từ GiaTri2.
        /// Trục giá trị tự rút gọn kiểu tiền ("12 tr") khi giá trị lớn.
        /// </summary>
        public static void VeCot(Chart bieuDo, IList<MucThongKe> duLieu, string tenSeries, bool ngang, string tenSeries2 = null)
        {
            if (bieuDo == null) return;
            ChuanBi(bieuDo);
            if (duLieu == null || duLieu.Count == 0)
            {
                HienTrong(bieuDo);
                return;
            }
            List<MucThongKe> ds = duLieu.Where(m => m != null).ToList();
            if (ngang) ds.Reverse();

            ChartArea vung = bieuDo.ChartAreas[0];
            bool coHai = tenSeries2 != null;
            decimal lonNhat = ds.Count == 0 ? 0 : ds.Max(m => Math.Max(m.GiaTri, coHai ? m.GiaTri2 : 0));
            bool tien = lonNhat >= 100000;
            DatTrucGiaTri(vung, tien);
            vung.AxisX.Interval = ds.Count <= 16 ? 1 : 0;
            vung.AxisX.LabelStyle.Angle = 0;

            string ten1 = string.IsNullOrEmpty(tenSeries) ? "Giá trị" : tenSeries;
            string ten2 = coHai ? (tenSeries2 == ten1 ? tenSeries2 + " (2)" : tenSeries2) : null;
            if (ten2 != null && ten2.Length == 0) ten2 = "Giá trị 2";
            bool hienNhan = ds.Count <= 12;

            Series s1 = TaoSeriesCot(bieuDo, ten1, ngang, Theme.BangMauBieuDo[0], coHai);
            Series s2 = coHai ? TaoSeriesCot(bieuDo, ten2, ngang, Theme.BangMauBieuDo[1], true) : null;
            foreach (MucThongKe m in ds)
            {
                ThemDiem(s1, m.Nhan, m.GiaTri, ten1, tien, hienNhan);
                if (s2 != null) ThemDiem(s2, m.Nhan, m.GiaTri2, ten2, tien, hienNhan);
            }
            bieuDo.Series.Add(s1);
            if (s2 != null) bieuDo.Series.Add(s2);
            bieuDo.Legends[0].Enabled = coHai;
            bieuDo.Legends[0].Docking = Docking.Top;
            bieuDo.Legends[0].Alignment = StringAlignment.Far;
            bieuDo.Legends[0].LegendStyle = LegendStyle.Row;
        }

        /// <summary>
        /// Vẽ biểu đồ đường cong (kèm vùng tô nhạt) từ GiaTri; khi <paramref name="tenSeries2"/> khác null vẽ thêm đường thứ hai từ GiaTri2.
        /// </summary>
        public static void VeDuong(Chart bieuDo, IList<MucThongKe> duLieu, string tenSeries, string tenSeries2 = null)
        {
            if (bieuDo == null) return;
            ChuanBi(bieuDo);
            if (duLieu == null || duLieu.Count == 0)
            {
                HienTrong(bieuDo);
                return;
            }
            List<MucThongKe> ds = duLieu.Where(m => m != null).ToList();
            ChartArea vung = bieuDo.ChartAreas[0];
            bool coHai = tenSeries2 != null;
            decimal lonNhat = ds.Count == 0 ? 0 : ds.Max(m => Math.Max(m.GiaTri, coHai ? m.GiaTri2 : 0));
            bool tien = lonNhat >= 100000;
            DatTrucGiaTri(vung, tien);
            vung.AxisX.Interval = ds.Count <= 16 ? 1 : 0;
            vung.AxisX.LabelStyle.Angle = 0;
            vung.AxisX.IsMarginVisible = true;

            string ten1 = string.IsNullOrEmpty(tenSeries) ? "Giá trị" : tenSeries;
            string ten2 = coHai ? (tenSeries2 == ten1 ? tenSeries2 + " (2)" : tenSeries2) : null;
            if (ten2 != null && ten2.Length == 0) ten2 = "Giá trị 2";
            int coDiem = ds.Count > 20 ? 5 : 7;

            Series nen = new Series(TenSeriesNen);
            nen.ChartArea = vung.Name;
            nen.ChartType = SeriesChartType.SplineArea;
            nen.Color = Color.FromArgb(34, Theme.BangMauBieuDo[0]);
            nen.BorderWidth = 0;
            nen.IsVisibleInLegend = false;
            nen.IsXValueIndexed = true;

            Series s1 = TaoSeriesDuong(bieuDo, ten1, Theme.BangMauBieuDo[0], coDiem);
            Series s2 = coHai ? TaoSeriesDuong(bieuDo, ten2, Theme.BangMauBieuDo[1], coDiem) : null;
            foreach (MucThongKe m in ds)
            {
                nen.Points.AddXY(m.Nhan ?? "", (double)m.GiaTri);
                ThemDiem(s1, m.Nhan, m.GiaTri, ten1, tien, false);
                if (s2 != null) ThemDiem(s2, m.Nhan, m.GiaTri2, ten2, tien, false);
            }
            bieuDo.Series.Add(nen);
            bieuDo.Series.Add(s1);
            if (s2 != null) bieuDo.Series.Add(s2);
            bieuDo.Legends[0].Enabled = coHai;
            bieuDo.Legends[0].Docking = Docking.Top;
            bieuDo.Legends[0].Alignment = StringAlignment.Far;
            bieuDo.Legends[0].LegendStyle = LegendStyle.Row;
        }

        /// <summary>Rút gọn số tiền cho trục/nhãn: 12500000 → "12,5 tr", 1200000000 → "1,2 tỷ", 85000 → "85 k".</summary>
        public static string RutGonTien(double giaTri)
        {
            CultureInfo vi = DinhDang.VanHoa;
            double a = Math.Abs(giaTri);
            if (a >= 1e9) return (giaTri / 1e9).ToString("0.#", vi) + " tỷ";
            if (a >= 1e6) return (giaTri / 1e6).ToString("0.#", vi) + " tr";
            if (a >= 1e3) return (giaTri / 1e3).ToString("0.#", vi) + " k";
            return giaTri.ToString("0", vi);
        }

        /// <summary>Hiển thị thông điệp giữa biểu đồ (ẩn trục và chú giải) — dùng khi không có dữ liệu.</summary>
        public static void HienTrong(Chart bieuDo, string thongDiep = "Chưa có dữ liệu")
        {
            if (bieuDo == null) return;
            ChuanBi(bieuDo);
            foreach (ChartArea vung in bieuDo.ChartAreas) vung.Visible = false;
            foreach (Legend l in bieuDo.Legends) l.Enabled = false;
            TextAnnotation t = new TextAnnotation();
            t.Name = TenChuThichTrong;
            t.Text = thongDiep ?? "";
            t.X = 0;
            t.Y = 40;
            t.Width = 100;
            t.Height = 20;
            t.Font = Theme.FontBody;
            t.ForeColor = Theme.TextMuted;
            t.Alignment = ContentAlignment.MiddleCenter;
            t.IsSizeAlwaysRelative = true;
            bieuDo.Annotations.Add(t);
        }

        #region Nội bộ

        private static void ChuanBi(Chart bieuDo)
        {
            object tam;
            if (!_daApDung.TryGetValue(bieuDo, out tam)) ApDung(bieuDo);
            if (bieuDo.ChartAreas.Count == 0) bieuDo.ChartAreas.Add(new ChartArea("VungChinh"));
            if (bieuDo.Legends.Count == 0) bieuDo.Legends.Add(new Legend("ChuGiai"));
            bieuDo.Series.Clear();
            for (int i = bieuDo.Annotations.Count - 1; i >= 0; i--)
            {
                if (bieuDo.Annotations[i].Name == TenChuThichTrong) bieuDo.Annotations.RemoveAt(i);
            }
            foreach (ChartArea vung in bieuDo.ChartAreas)
            {
                vung.Visible = true;
                DinhDangVung(vung);
            }
            foreach (Legend l in bieuDo.Legends) l.Enabled = true;
        }

        private static void DinhDangVung(ChartArea vung)
        {
            vung.BackColor = Color.Transparent;
            vung.BorderWidth = 0;
            vung.BorderDashStyle = ChartDashStyle.NotSet;
            vung.Area3DStyle.Enable3D = false;
            vung.ShadowOffset = 0;
            foreach (Axis truc in new[] { vung.AxisX, vung.AxisY })
            {
                truc.LineColor = Theme.Border;
                truc.LabelStyle.Font = Theme.FontSmall;
                truc.LabelStyle.ForeColor = Theme.TextSecondary;
                truc.MajorGrid.LineColor = MauLuoi;
                truc.MajorGrid.LineDashStyle = ChartDashStyle.Solid;
                truc.MajorTickMark.Enabled = false;
                truc.MinorGrid.Enabled = false;
                truc.MinorTickMark.Enabled = false;
                truc.TitleFont = Theme.FontSmall;
                truc.TitleForeColor = Theme.TextMuted;
                truc.IsLabelAutoFit = true;
                truc.LabelAutoFitStyle = LabelAutoFitStyles.DecreaseFont | LabelAutoFitStyles.WordWrap | LabelAutoFitStyles.StaggeredLabels;
                truc.LabelAutoFitMinFontSize = 7;
            }
            vung.AxisX.MajorGrid.Enabled = false;
            vung.AxisY.LineColor = Color.Transparent;
            vung.AxisX.IsMarginVisible = true;
            vung.AxisY.IsStartedFromZero = true;
        }

        private static void DatTrucGiaTri(ChartArea vung, bool tien)
        {
            vung.AxisY.LabelStyle.Format = tien ? DinhDangTien : DinhDangSo;
        }

        private static Series TaoSeriesCot(Chart bieuDo, string ten, bool ngang, Color mau, bool coHai)
        {
            Series s = new Series(ten);
            s.ChartArea = bieuDo.ChartAreas[0].Name;
            s.Legend = bieuDo.Legends[0].Name;
            s.ChartType = ngang ? SeriesChartType.Bar : SeriesChartType.Column;
            s.Color = mau;
            s.BorderWidth = 0;
            s.IsXValueIndexed = true;
            s["PointWidth"] = coHai ? "0.75" : "0.55";
            s["MaxPixelPointWidth"] = coHai ? "28" : "44";
            s.Font = Theme.FontSmall;
            s.LabelForeColor = Theme.TextSecondary;
            return s;
        }

        private static Series TaoSeriesDuong(Chart bieuDo, string ten, Color mau, int coDiem)
        {
            Series s = new Series(ten);
            s.ChartArea = bieuDo.ChartAreas[0].Name;
            s.Legend = bieuDo.Legends[0].Name;
            s.ChartType = SeriesChartType.Spline;
            s.Color = mau;
            s.BorderWidth = 3;
            s.MarkerStyle = MarkerStyle.Circle;
            s.MarkerSize = coDiem;
            s.MarkerColor = Color.White;
            s.MarkerBorderColor = mau;
            s.MarkerBorderWidth = 2;
            s.IsXValueIndexed = true;
            return s;
        }

        private static void ThemDiem(Series s, string nhan, decimal giaTri, string tenSeries, bool tien, bool hienNhan)
        {
            int idx = s.Points.AddXY(nhan ?? "", (double)giaTri);
            DataPoint p = s.Points[idx];
            string chuoi = tien ? DinhDang.Tien(giaTri) : DinhDang.So(giaTri);
            p.ToolTip = (nhan ?? "") + "\n" + tenSeries + ": " + chuoi;
            if (hienNhan && giaTri != 0) p.Label = tien ? RutGonTien((double)giaTri) : DinhDang.So(giaTri);
        }

        private static void BieuDo_FormatNumber(object sender, FormatNumberEventArgs e)
        {
            if (e.Format == DinhDangTien) e.LocalizedValue = RutGonTien(e.Value);
            else if (e.Format == DinhDangSo) e.LocalizedValue = e.Value.ToString("#,##0.##", DinhDang.VanHoa);
        }

        #endregion
    }
}
