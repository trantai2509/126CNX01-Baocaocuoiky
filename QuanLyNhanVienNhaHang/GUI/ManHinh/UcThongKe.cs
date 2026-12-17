using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Thống kê &amp; Phân tích — tổng hợp nhân sự, chấm công theo tháng,
    /// xu hướng quỹ lương từ dữ liệu XML bằng LINQ to XML và xuất báo cáo XSLT / XML.
    /// </summary>
    public partial class UcThongKe : UcBase
    {
        private readonly ThongKeBUS _bus = new ThongKeBUS();
        private readonly BaoCaoBUS _bcBus = new BaoCaoBUS();
        private readonly TichHopXmlBUS _xmlBus = new TichHopXmlBUS();

        private ThanhTab tabChinh;
        private ComboBox cboThang;
        private NumericUpDown nudNam;
        private RoundedButton btnInChamCong;
        private RoundedButton btnXuatXml;
        private RoundedButton btnLamMoi;

        private Panel pnlNhanSu;
        private Panel pnlChamCong;
        private Panel pnlLuong;

        // Thẻ Nhân sự
        private StatCard scNsTong, scNsDangLam, scNsLoaiHinh, scNsTuoiTB;
        private Chart chartNsBoPhan, chartNsTrangThai, chartNsDoTuoi, chartNsThamNien;

        // Thẻ Chấm công
        private StatCard scCcTongCa, scCcDungGio, scCcGioLam, scCcChuyenCan;
        private Chart chartCcNgay, chartCcBoPhan;
        private DataGridView dgvTopDiMuon;

        // Thẻ Quỹ lương
        private StatCard scLgThucLinh, scLgTrungBinh, scLgTangCa, scLgBaoHiem;
        private Chart chartLgXuHuong, chartLgBoPhan, chartLgCoCau;

        private bool _daKhoiTao;
        private bool _dangNap;
        private ThongKeNhanSu _tkNs;
        private ThongKeChamCong _tkCc;
        private ThongKeLuong _tkLg;

        public UcThongKe()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;
            KhoiTaoGiaoDien();
        }

        public override string TieuDe
        {
            get { return "Thống kê & Phân tích"; }
        }

        public override string MoTa
        {
            get { return "Biểu đồ nhân sự, chấm công, top đi muộn và xu hướng quỹ lương tổng hợp bằng LINQ to XML"; }
        }

        private void KhoiTaoGiaoDien()
        {
            SuspendLayout();
            BackColor = Theme.Background;

            // ---- Thanh điều hướng tab + chọn kỳ ----
            var cardDau = new CardPanel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(14, 10, 14, 10)
            };

            tabChinh = new ThanhTab
            {
                Dock = DockStyle.Left,
                Width = 370,
                CacMuc = new[] { "Nhân sự", "Chấm công", "Quỹ lương" }
            };
            tabChinh.ChiSoChonThayDoi += tabChinh_ChiSoChonThayDoi;

            var flpPhai = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.White
            };

            var lblKy = new Label
            {
                Text = "Kỳ:",
                AutoSize = true,
                Font = Theme.FontSmallBold,
                ForeColor = Theme.TextSecondary,
                Margin = new Padding(0, 10, 6, 0)
            };
            cboThang = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 104,
                Margin = new Padding(0, 4, 6, 0)
            };
            for (int i = 1; i <= 12; i++) cboThang.Items.Add("Tháng " + i.ToString("00"));
            cboThang.SelectedIndexChanged += Ky_ThayDoi;

            nudNam = new NumericUpDown
            {
                Minimum = 2020,
                Maximum = 2035,
                Value = DateTime.Today.Year,
                Width = 74,
                Margin = new Padding(0, 5, 10, 0)
            };
            nudNam.ValueChanged += Ky_ThayDoi;

            btnInChamCong = new RoundedButton { Text = "In bảng công", Kieu = KieuNut.Vien, BieuTuong = Theme.Icon.In, Size = new Size(134, 34), Margin = new Padding(0, 2, 8, 0) };
            btnInChamCong.Click += btnInChamCong_Click;

            btnXuatXml = new RoundedButton { Text = "Xuất XML", Kieu = KieuNut.Vien, BieuTuong = Theme.Icon.Xml, Size = new Size(108, 34), Margin = new Padding(0, 2, 8, 0) };
            btnXuatXml.Click += btnXuatXml_Click;

            btnLamMoi = new RoundedButton { Text = "Làm mới", Kieu = KieuNut.Phu, BieuTuong = Theme.Icon.LamMoi, Size = new Size(104, 34), Margin = new Padding(0, 2, 0, 0) };
            btnLamMoi.Click += delegate { TaiDuLieu(); };

            flpPhai.Controls.AddRange(new Control[] { lblKy, cboThang, nudNam, btnInChamCong, btnXuatXml, btnLamMoi });
            cardDau.Controls.Add(flpPhai);
            cardDau.Controls.Add(tabChinh);

            var pnlNoiDung = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            pnlNhanSu = XayTabNhanSu();
            pnlChamCong = XayTabChamCong();
            pnlLuong = XayTabLuong();
            pnlChamCong.Visible = false;
            pnlLuong.Visible = false;

            pnlNoiDung.Controls.Add(pnlNhanSu);
            pnlNoiDung.Controls.Add(pnlChamCong);
            pnlNoiDung.Controls.Add(pnlLuong);

            Controls.Add(pnlNoiDung);
            Controls.Add(cardDau);

            ResumeLayout(true);
        }

        private Panel XayTabNhanSu()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };
            var tlpKpi = TaoHangKpi(
                out scNsTong, "Tổng hồ sơ nhân sự", Theme.Icon.NhanVien, Theme.Primary,
                out scNsDangLam, "Đang làm việc", Theme.Icon.Dung, Theme.Success,
                out scNsLoaiHinh, "Toàn / Bán thời gian", Theme.Icon.BoPhan, Theme.Info,
                out scNsTuoiTB, "Độ tuổi trung bình", Theme.Icon.ThongTin, Theme.Warning);

            var tlpBieuDo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 6, 0, 0)
            };
            tlpBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpBieuDo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpBieuDo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            chartNsBoPhan = TaoChart();
            chartNsTrangThai = TaoChart();
            chartNsDoTuoi = TaoChart();
            chartNsThamNien = TaoChart();

            tlpBieuDo.Controls.Add(BocChart("Nhân sự theo bộ phận (Đang làm / Tổng)", Theme.Icon.BoPhan, chartNsBoPhan, new Padding(0, 0, 10, 10)), 0, 0);
            tlpBieuDo.Controls.Add(BocChart("Cơ cấu theo trạng thái làm việc", Theme.Icon.NhanVien, chartNsTrangThai, new Padding(0, 0, 0, 10)), 1, 0);
            tlpBieuDo.Controls.Add(BocChart("Phân bổ theo nhóm độ tuổi", Theme.Icon.BieuDo, chartNsDoTuoi, new Padding(0, 0, 10, 0)), 0, 1);
            tlpBieuDo.Controls.Add(BocChart("Thâm niên làm việc", Theme.Icon.CaLam, chartNsThamNien, new Padding(0)), 1, 1);

            pnl.Controls.Add(tlpBieuDo);
            pnl.Controls.Add(tlpKpi);
            return pnl;
        }

        private Panel XayTabChamCong()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };
            var tlpKpi = TaoHangKpi(
                out scCcTongCa, "Tổng ca phân trong tháng", Theme.Icon.PhanCa, Theme.Primary,
                out scCcDungGio, "Tỷ lệ đúng giờ", Theme.Icon.Dung, Theme.Success,
                out scCcGioLam, "Tổng giờ công & tăng ca", Theme.Icon.CaLam, Theme.Info,
                out scCcChuyenCan, "Tỷ lệ chuyên cần", Theme.Icon.BieuDo, Theme.Warning);

            var tlpNoiDung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 6, 0, 0)
            };
            tlpNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            chartCcNgay = TaoChart();
            tlpNoiDung.Controls.Add(BocChart("Biểu đồ giờ làm & tăng ca theo từng ngày trong tháng", Theme.Icon.ChamCong, chartCcNgay, new Padding(0, 0, 0, 10)), 0, 0);

            var tlpDuoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlpDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpDuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            chartCcBoPhan = TaoChart();
            tlpDuoi.Controls.Add(BocChart("Tổng giờ làm & tăng ca theo bộ phận", Theme.Icon.BoPhan, chartCcBoPhan, new Padding(0, 0, 10, 0)), 0, 0);

            var cardMuon = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Top nhân viên đi muộn nhiều nhất tháng", BieuTuongTieuDe = Theme.Icon.CanhBao };
            dgvTopDiMuon = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            var cMa = new DataGridViewTextBoxColumn { Name = "colMa", DataPropertyName = "Ma", HeaderText = "Mã NV", Width = 72 };
            var cTen = new DataGridViewTextBoxColumn { Name = "colTen", DataPropertyName = "Nhan", HeaderText = "Họ tên nhân viên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 130 };
            var cLan = new DataGridViewTextBoxColumn { Name = "colLan", DataPropertyName = "GiaTri", HeaderText = "Số lần", Width = 72 };
            var cPhut = new DataGridViewTextBoxColumn { Name = "colPhut", DataPropertyName = "GiaTri2", HeaderText = "Tổng phút", Width = 86 };
            dgvTopDiMuon.Columns.AddRange(new DataGridViewColumn[] { cMa, cTen, cLan, cPhut });
            GridHelper.ApDung(dgvTopDiMuon);
            GridHelper.DinhDangSo(cLan, "#,##0");
            GridHelper.DinhDangSo(cPhut, "#,##0");
            GridHelper.TrangThaiRong(dgvTopDiMuon, "Không có trường hợp đi muộn trong tháng này");
            cardMuon.Controls.Add(dgvTopDiMuon);
            tlpDuoi.Controls.Add(cardMuon, 1, 0);

            tlpNoiDung.Controls.Add(tlpDuoi, 0, 1);
            pnl.Controls.Add(tlpNoiDung);
            pnl.Controls.Add(tlpKpi);
            return pnl;
        }

        private Panel XayTabLuong()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };
            var tlpKpi = TaoHangKpi(
                out scLgThucLinh, "Tổng thực lĩnh kỳ này", Theme.Icon.Luong, Theme.Success,
                out scLgTrungBinh, "Thu nhập bình quân", Theme.Icon.BieuDo, Theme.Primary,
                out scLgTangCa, "Tổng tiền tăng ca", Theme.Icon.CaLam, Theme.Info,
                out scLgBaoHiem, "Tổng trích bảo hiểm", Theme.Icon.ThongTin, Theme.Warning);

            var tlpNoiDung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(0, 6, 0, 0)
            };
            tlpNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
            tlpNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));

            chartLgXuHuong = TaoChart();
            tlpNoiDung.Controls.Add(BocChart("Xu hướng quỹ lương 6 tháng gần nhất", Theme.Icon.ThongKe, chartLgXuHuong, new Padding(0, 0, 0, 10)), 0, 0);

            var tlpDuoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlpDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            tlpDuoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tlpDuoi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            chartLgBoPhan = TaoChart();
            chartLgCoCau = TaoChart();
            tlpDuoi.Controls.Add(BocChart("Quỹ lương thực lĩnh theo bộ phận", Theme.Icon.BoPhan, chartLgBoPhan, new Padding(0, 0, 10, 0)), 0, 0);
            tlpDuoi.Controls.Add(BocChart("Cơ cấu các khoản thu nhập", Theme.Icon.Luong, chartLgCoCau, new Padding(0)), 1, 0);

            tlpNoiDung.Controls.Add(tlpDuoi, 0, 1);
            pnl.Controls.Add(tlpNoiDung);
            pnl.Controls.Add(tlpKpi);
            return pnl;
        }

        private static TableLayoutPanel TaoHangKpi(
            out StatCard sc1, string t1, string i1, Color c1,
            out StatCard sc2, string t2, string i2, Color c2,
            out StatCard sc3, string t3, string i3, Color c3,
            out StatCard sc4, string t4, string i4, Color c4)
        {
            var tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 0, 0, 6)
            };
            for (int i = 0; i < 4; i++) tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            sc1 = new StatCard { Dock = DockStyle.Fill, TieuDe = t1, BieuTuong = i1, MauNhan = c1, GiaTri = "0", Margin = new Padding(0, 0, 8, 0) };
            sc2 = new StatCard { Dock = DockStyle.Fill, TieuDe = t2, BieuTuong = i2, MauNhan = c2, GiaTri = "0", Margin = new Padding(4, 0, 8, 0) };
            sc3 = new StatCard { Dock = DockStyle.Fill, TieuDe = t3, BieuTuong = i3, MauNhan = c3, GiaTri = "0", Margin = new Padding(4, 0, 8, 0) };
            sc4 = new StatCard { Dock = DockStyle.Fill, TieuDe = t4, BieuTuong = i4, MauNhan = c4, GiaTri = "0", Margin = new Padding(4, 0, 0, 0) };

            tlp.Controls.Add(sc1, 0, 0);
            tlp.Controls.Add(sc2, 1, 0);
            tlp.Controls.Add(sc3, 2, 0);
            tlp.Controls.Add(sc4, 3, 0);
            return tlp;
        }

        private static Chart TaoChart()
        {
            var c = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            ChartHelper.ApDung(c);
            return c;
        }

        private static CardPanel BocChart(string tieuDe, string icon, Chart chart, Padding margin)
        {
            var card = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = tieuDe,
                BieuTuongTieuDe = icon,
                Margin = margin
            };
            card.Controls.Add(chart);
            return card;
        }

        public override void TaiDuLieu()
        {
            if (LaCheDoThietKe) return;
            _dangNap = true;
            try
            {
                if (!_daKhoiTao)
                {
                    int th, nm;
                    BangLuong ganNhat = new LuongBUS().LayDanhSachKyLuong().FirstOrDefault();
                    if (ganNhat != null) { th = ganNhat.Thang; nm = ganNhat.Nam; }
                    else QuyTac.ThangTruoc(DateTime.Today.Month, DateTime.Today.Year, out th, out nm);
                    cboThang.SelectedIndex = Math.Max(0, Math.Min(11, th - 1));
                    nudNam.Value = Math.Max(nudNam.Minimum, Math.Min(nudNam.Maximum, nm));
                    _daKhoiTao = true;
                }
            }
            finally
            {
                _dangNap = false;
            }
            NapTatCaSoLieu();
        }

        private int ThangChon { get { return Math.Max(1, cboThang.SelectedIndex + 1); } }
        private int NamChon { get { return (int)nudNam.Value; } }

        private void NapTatCaSoLieu()
        {
            try
            {
                int th = ThangChon, nm = NamChon;
                _tkNs = _bus.LayThongKeNhanSu();
                _tkCc = _bus.LayThongKeChamCong(th, nm);
                _tkLg = _bus.LayThongKeLuong(th, nm);

                CapNhatTabNhanSu();
                CapNhatTabChamCong();
                CapNhatTabLuong(th, nm);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void CapNhatTabNhanSu()
        {
            if (_tkNs == null) return;
            scNsTong.GiaTri = _tkNs.TongSo.ToString();
            scNsTong.MoTa = _tkNs.TheoBoPhan.Count + " bộ phận đang hoạt động";
            scNsDangLam.GiaTri = _tkNs.DangLam.ToString();
            scNsDangLam.MoTa = "Tạm nghỉ: " + _tkNs.TamNghi + " · Đã nghỉ: " + _tkNs.DaNghiViec;
            scNsLoaiHinh.GiaTri = _tkNs.ToanThoiGian + " / " + _tkNs.BanThoiGian;
            scNsLoaiHinh.MoTa = "Nam: " + _tkNs.Nam + " · Nữ: " + _tkNs.Nu;
            scNsTuoiTB.GiaTri = DinhDang.So(_tkNs.TuoiTrungBinh) + " tuổi";
            scNsTuoiTB.MoTa = "Tính trên nhân sự chưa nghỉ việc";

            ChartHelper.VeCot(chartNsBoPhan, _tkNs.TheoBoPhan, "Đang làm", false, "Tổng hồ sơ");
            ChartHelper.VeTron(chartNsTrangThai, _tkNs.TheoTrangThai, true);
            ChartHelper.VeCot(chartNsDoTuoi, _tkNs.TheoDoTuoi, "Số nhân viên", false);
            ChartHelper.VeCot(chartNsThamNien, _tkNs.TheoThamNien, "Số nhân viên", true);
        }

        private void CapNhatTabChamCong()
        {
            if (_tkCc == null) return;
            scCcTongCa.GiaTri = _tkCc.TongCaPhan.ToString();
            scCcTongCa.MoTa = "Đã chấm: " + _tkCc.SoCaDaCham + " · Chưa chấm: " + _tkCc.SoCaChuaCham;
            scCcDungGio.GiaTri = DinhDang.So(_tkCc.TyLeDungGio) + "%";
            scCcDungGio.MoTa = "Đúng giờ: " + _tkCc.DungGio + " · Muộn: " + _tkCc.DiMuon + " · Sớm: " + _tkCc.VeSom;
            scCcGioLam.GiaTri = DinhDang.So(_tkCc.TongGioLam) + " h";
            scCcGioLam.MoTa = "Tăng ca: " + DinhDang.So(_tkCc.TongGioTangCa) + " giờ";
            scCcChuyenCan.GiaTri = DinhDang.So(_tkCc.TyLeChuyenCan) + "%";
            scCcChuyenCan.MoTa = "Nghỉ phép: " + _tkCc.NghiCoPhep + " · K.phép: " + _tkCc.NghiKhongPhep;

            ChartHelper.VeCot(chartCcNgay, _tkCc.GioLamTheoNgay, "Giờ làm", false, "Tăng ca");
            ChartHelper.VeCot(chartCcBoPhan, _tkCc.GioLamTheoBoPhan, "Giờ làm", true, "Tăng ca");
            dgvTopDiMuon.DataSource = null;
            dgvTopDiMuon.DataSource = _tkCc.TopDiMuon;
        }

        private void CapNhatTabLuong(int th, int nm)
        {
            if (_tkLg == null || !_tkLg.CoDuLieu)
            {
                scLgThucLinh.GiaTri = "0 đ";
                scLgThucLinh.MoTa = string.Format("Kỳ {0:00}/{1} chưa tính lương", th, nm);
                scLgTrungBinh.GiaTri = "0 đ";
                scLgTangCa.GiaTri = "0 đ";
                scLgBaoHiem.GiaTri = "0 đ";
                ChartHelper.HienTrong(chartLgBoPhan, "Chưa có bảng lương kỳ " + th.ToString("00") + "/" + nm);
                ChartHelper.HienTrong(chartLgCoCau, "Chưa có bảng lương kỳ " + th.ToString("00") + "/" + nm);
            }
            else
            {
                scLgThucLinh.GiaTri = DinhDang.Tien(_tkLg.TongThucLinh);
                scLgThucLinh.MoTa = _tkLg.SoNhanVien + " nhân viên · " + (_tkLg.TrangThai.HasValue ? _tkLg.TrangThai.Value.Ten() : "");
                scLgTrungBinh.GiaTri = DinhDang.Tien(_tkLg.TrungBinh);
                scLgTrungBinh.MoTa = "Cao nhất: " + DinhDang.Tien(_tkLg.CaoNhat);
                scLgTangCa.GiaTri = DinhDang.Tien(_tkLg.TongTienTangCa);
                scLgTangCa.MoTa = "Thưởng chuyên cần & khác: " + DinhDang.Tien(_tkLg.TongThuong);
                scLgBaoHiem.GiaTri = DinhDang.Tien(_tkLg.TongBaoHiem);
                scLgBaoHiem.MoTa = "Tổng khấu trừ: " + DinhDang.Tien(_tkLg.TongKhauTru);

                ChartHelper.VeCot(chartLgBoPhan, _tkLg.TheoBoPhan, "Thực lĩnh", true);
                ChartHelper.VeTron(chartLgCoCau, _tkLg.CoCauThuNhap, true);
            }

            List<MucThongKe> xuHuong = _bus.XuHuongQuyLuong(6, th, nm);
            ChartHelper.VeDuong(chartLgXuHuong, xuHuong, "Tổng thực lĩnh");
        }

        private void tabChinh_ChiSoChonThayDoi(object sender, EventArgs e)
        {
            int idx = tabChinh.ChiSoChon;
            pnlNhanSu.Visible = idx == 0;
            pnlChamCong.Visible = idx == 1;
            pnlLuong.Visible = idx == 2;
        }

        private void Ky_ThayDoi(object sender, EventArgs e)
        {
            if (_dangNap) return;
            NapTatCaSoLieu();
        }

        private void btnInChamCong_Click(object sender, EventArgs e)
        {
            try
            {
                string html = _bcBus.XuatBangChamCongThang(ThangChon, NamChon, null);
                using (var f = new FrmXemBaoCao(string.Format("Bảng chấm công tháng {0:00}/{1}", ThangChon, NamChon), html))
                {
                    f.ShowDialog(FindForm());
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXuatXml_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất báo cáo thống kê tổng hợp sang XML (LINQ to XML)";
                sfd.Filter = "Tài liệu XML (*.xml)|*.xml";
                sfd.FileName = string.Format("ThongKeTongHop_{0:00}_{1}.xml", ThangChon, NamChon);
                if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;
                string path = sfd.FileName;
                ThucHien(() => _xmlBus.XuatXmlThongKeLinq(path, ThangChon, NamChon, _tkNs, _tkCc, _tkLg),
                    "Đã xuất XML thống kê tổng hợp: " + Path.GetFileName(path));
            }
        }
    }
}
