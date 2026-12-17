using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Tổng quan hôm nay (Dashboard) — KPI nhanh, điều hướng tác vụ,
    /// biểu đồ giờ công 7 ngày, cơ cấu bộ phận, lịch trực hôm nay, sinh nhật trong tháng và trạng thái XML/SQL.
    /// </summary>
    public partial class UcTongQuan : UcBase
    {
        private readonly ThongKeBUS _tkBus = new ThongKeBUS();
        private readonly TichHopXmlBUS _xmlBus = new TichHopXmlBUS();

        private StatCard scNhanSu;
        private StatCard scCaHomNay;
        private StatCard scQuyLuong;
        private StatCard scXmlSql;

        private RoundedButton btnChamCongNhanh;
        private RoundedButton btnPhanCaNhanh;
        private RoundedButton btnLuongNhanh;
        private RoundedButton btnCongCuXmlNhanh;
        private RoundedButton btnLamMoi;
        private BadgeLabel badgeHeThong;

        private Chart chart7Ngay;
        private Chart chartBoPhan;
        private DataGridView dgvHomNay;
        private DataGridView dgvSinhNhat;

        public UcTongQuan()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;
            KhoiTaoGiaoDien();
        }

        public override string TieuDe
        {
            get { return "Tổng quan hôm nay"; }
        }

        public override string MoTa
        {
            get { return "Tình hình nhân sự, ca trực hôm nay, giờ công 7 ngày và sức khỏe kho XML / SQL Server"; }
        }

        private void KhoiTaoGiaoDien()
        {
            SuspendLayout();
            BackColor = Theme.Background;

            // ---- 1. Hàng 4 StatCard ----
            var tlpKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 108,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 0, 0, 8)
            };
            for (int i = 0; i < 4; i++) tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            scNhanSu = new StatCard
            {
                Dock = DockStyle.Fill,
                TieuDe = "Nhân sự đang làm",
                GiaTri = "0",
                MoTa = "Tổng hồ sơ trong hệ thống",
                BieuTuong = Theme.Icon.NhanVien,
                MauNhan = Theme.Primary,
                Margin = new Padding(0, 0, 8, 0)
            };
            scCaHomNay = new StatCard
            {
                Dock = DockStyle.Fill,
                TieuDe = "Ca trực hôm nay",
                GiaTri = "0",
                MoTa = "Đã chấm công / Tổng ca",
                BieuTuong = Theme.Icon.ChamCong,
                MauNhan = Theme.Info,
                Margin = new Padding(4, 0, 8, 0)
            };
            scQuyLuong = new StatCard
            {
                Dock = DockStyle.Fill,
                TieuDe = "Quỹ lương tháng trước",
                GiaTri = "0 đ",
                MoTa = "Tổng thực lĩnh kỳ trước",
                BieuTuong = Theme.Icon.Luong,
                MauNhan = Theme.Success,
                Margin = new Padding(4, 0, 8, 0)
            };
            scXmlSql = new StatCard
            {
                Dock = DockStyle.Fill,
                TieuDe = "Kho XML & CSDL SQL",
                GiaTri = "8/8 XML",
                MoTa = "Kiểm tra XSD & LocalDB",
                BieuTuong = Theme.Icon.Xml,
                MauNhan = Color.FromArgb(124, 58, 237),
                Margin = new Padding(4, 0, 0, 0)
            };

            tlpKpi.Controls.Add(scNhanSu, 0, 0);
            tlpKpi.Controls.Add(scCaHomNay, 1, 0);
            tlpKpi.Controls.Add(scQuyLuong, 2, 0);
            tlpKpi.Controls.Add(scXmlSql, 3, 0);

            // ---- 2. Thanh điều hướng nhanh ----
            var cardNhanh = new CardPanel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(14, 11, 14, 11)
            };

            var flpNhanh = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                WrapContents = false,
                BackColor = Color.White
            };

            btnChamCongNhanh = TaoNut("Chấm công ngày", KieuNut.ChinhPrimary, Theme.Icon.ChamCong, 152, delegate { ChuyenManHinh(ChucNang.ChamCong); });
            btnPhanCaNhanh = TaoNut("Xếp lịch phân ca", KieuNut.Vien, Theme.Icon.PhanCa, 152, delegate { ChuyenManHinh(ChucNang.PhanCa); });
            btnLuongNhanh = TaoNut("Bảng & Phiếu lương", KieuNut.Vien, Theme.Icon.Luong, 168, delegate { ChuyenManHinh(ChucNang.Luong); });
            btnCongCuXmlNhanh = TaoNut("XML & Đồng bộ SQL", KieuNut.Vien, Theme.Icon.Xml, 174, delegate { ChuyenManHinh(ChucNang.CongCuXml); });
            btnLamMoi = TaoNut("Làm mới", KieuNut.Phu, Theme.Icon.LamMoi, 108, delegate { TaiDuLieu(); });

            flpNhanh.Controls.AddRange(new Control[] { btnChamCongNhanh, btnPhanCaNhanh, btnLuongNhanh, btnCongCuXmlNhanh, btnLamMoi });

            badgeHeThong = new BadgeLabel
            {
                Dock = DockStyle.Right,
                Text = "Hệ thống sẵn sàng",
                Margin = new Padding(0, 6, 0, 0)
            };

            cardNhanh.Controls.Add(badgeHeThong);
            cardNhanh.Controls.Add(flpNhanh);

            // ---- 3. Lưới 2x2 biểu đồ + bảng ----
            var tlpNoiDung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0, 10, 0, 0)
            };
            tlpNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            chart7Ngay = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            ChartHelper.ApDung(chart7Ngay);
            var card7Ngay = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Giờ công & tăng ca 7 ngày gần nhất",
                BieuTuongTieuDe = Theme.Icon.BieuDo,
                Margin = new Padding(0, 0, 10, 10)
            };
            card7Ngay.Controls.Add(chart7Ngay);

            chartBoPhan = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            ChartHelper.ApDung(chartBoPhan);
            var cardBoPhan = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Nhân sự đang làm theo bộ phận",
                BieuTuongTieuDe = Theme.Icon.BoPhan,
                Margin = new Padding(0, 0, 0, 10)
            };
            cardBoPhan.Controls.Add(chartBoPhan);

            var cardHomNay = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Lịch ca & điểm danh hôm nay",
                BieuTuongTieuDe = Theme.Icon.PhanCa,
                Margin = new Padding(0, 0, 10, 0)
            };
            dgvHomNay = new DataGridView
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
            var cMa = new DataGridViewTextBoxColumn { Name = "colMaNV", DataPropertyName = "MaNV", HeaderText = "Mã", Width = 58 };
            var cTen = new DataGridViewTextBoxColumn { Name = "colHoTen", DataPropertyName = "HoTen", HeaderText = "Họ tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 110 };
            var cBp = new DataGridViewTextBoxColumn { Name = "colBoPhan", DataPropertyName = "TenBoPhan", HeaderText = "Bộ phận", Width = 80 };
            var cCa = new DataGridViewTextBoxColumn { Name = "colCa", DataPropertyName = "TenCa", HeaderText = "Ca làm", Width = 78 };
            var cGioV = new DataGridViewTextBoxColumn { Name = "colVao", DataPropertyName = "GioVaoText", HeaderText = "Vào", Width = 52 };
            var cGioR = new DataGridViewTextBoxColumn { Name = "colRa", DataPropertyName = "GioRaText", HeaderText = "Ra", Width = 52 };
            var cTT = new DataGridViewTextBoxColumn { Name = "colTrangThai", DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Width = 96 };
            cTT.DefaultCellStyle.NullValue = Theme.TenTrangThai(null);
            dgvHomNay.Columns.AddRange(new DataGridViewColumn[] { cMa, cTen, cBp, cCa, cGioV, cGioR, cTT });
            GridHelper.ApDung(dgvHomNay);
            GridHelper.CanGiua(cGioV);
            GridHelper.CanGiua(cGioR);
            GridHelper.ChipCot(dgvHomNay, cCa.Name, v => HoTroPhanCa.ChipCa(v as string));
            GridHelper.ChipCot(dgvHomNay, cTT.Name, v => Theme.MauTrangThai(v as TrangThaiChamCong?));
            GridHelper.TrangThaiRong(dgvHomNay, "Hôm nay chưa có lịch phân ca");
            cardHomNay.Controls.Add(dgvHomNay);

            var cardSinhNhat = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Sinh nhật nhân viên trong tháng",
                BieuTuongTieuDe = Theme.Icon.NhanVien,
                Margin = new Padding(0)
            };
            dgvSinhNhat = new DataGridView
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
            var snMa = new DataGridViewTextBoxColumn { Name = "snMa", DataPropertyName = "MaNV", HeaderText = "Mã", Width = 60 };
            var snTen = new DataGridViewTextBoxColumn { Name = "snTen", DataPropertyName = "HoTen", HeaderText = "Họ tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 100 };
            var snBP = new DataGridViewTextBoxColumn { Name = "snBP", DataPropertyName = "TenBoPhan", HeaderText = "Bộ phận", Width = 86 };
            var snNgay = new DataGridViewTextBoxColumn { Name = "snNgay", DataPropertyName = "NgaySinh", HeaderText = "Sinh nhật", Width = 78 };
            snNgay.DefaultCellStyle.Format = "dd/MM";
            dgvSinhNhat.Columns.AddRange(new DataGridViewColumn[] { snMa, snTen, snBP, snNgay });
            GridHelper.ApDung(dgvSinhNhat);
            GridHelper.CanGiua(snNgay);
            GridHelper.TrangThaiRong(dgvSinhNhat, "Không có nhân viên sinh nhật trong tháng này");
            cardSinhNhat.Controls.Add(dgvSinhNhat);

            tlpNoiDung.Controls.Add(card7Ngay, 0, 0);
            tlpNoiDung.Controls.Add(cardBoPhan, 1, 0);
            tlpNoiDung.Controls.Add(cardHomNay, 0, 1);
            tlpNoiDung.Controls.Add(cardSinhNhat, 1, 1);

            Controls.Add(tlpNoiDung);
            Controls.Add(cardNhanh);
            Controls.Add(tlpKpi);
            ResumeLayout(true);
        }

        private static RoundedButton TaoNut(string text, KieuNut kieu, string icon, int width, EventHandler onClick)
        {
            var b = new RoundedButton
            {
                Text = text,
                UseMnemonic = false,
                Kieu = kieu,
                BieuTuong = icon,
                Size = new Size(width, 36),
                Margin = new Padding(0, 0, 8, 0)
            };
            b.Click += onClick;
            return b;
        }

        public override void TaiDuLieu()
        {
            if (LaCheDoThietKe) return;

            btnChamCongNhanh.Visible = PhienDangNhap.CoQuyen(ChucNang.ChamCong);
            btnPhanCaNhanh.Visible = PhienDangNhap.CoQuyen(ChucNang.PhanCa);
            btnLuongNhanh.Visible = PhienDangNhap.CoQuyen(ChucNang.Luong);
            btnCongCuXmlNhanh.Visible = PhienDangNhap.CoQuyen(ChucNang.CongCuXml);

            try
            {
                DateTime homNay = DateTime.Today;
                TongQuanHomNay tq = _tkBus.LayTongQuan(homNay);

                scNhanSu.GiaTri = tq.DangLam.ToString();
                scNhanSu.MoTa = "Tổng " + tq.TongNhanVien + " hồ sơ nhân viên";
                scCaHomNay.GiaTri = tq.SoCaHomNay.ToString();
                scCaHomNay.MoTa = string.Format("Đã chấm {0} · Đi muộn {1} · Nghỉ {2}", tq.SoDaChamCong, tq.SoDiMuon, tq.SoNghi);
                scQuyLuong.GiaTri = DinhDang.Tien(tq.QuyLuongThangTruoc);
                scQuyLuong.MoTa = string.Format("Kỳ {0:00}/{1}", tq.ThangTruoc, tq.NamTruoc);

                Dictionary<string, List<LoiXml>> loiXsd = XmlDataContext.Current.KiemTraToanBo();
                int soHopLe = 8 - (loiXsd != null ? loiXsd.Count(kv => kv.Value != null && kv.Value.Count > 0) : 0);

                try
                {
                    ThongTinKetNoiSql sqlInfo = _xmlBus.LayThongTinKetNoiSql();
                    scXmlSql.GiaTri = soHopLe + "/8 XML · " + (sqlInfo.SqlServerKhaDung ? "SQL OK" : "XML Store");
                    scXmlSql.MoTa = string.Format("Chính: {0} NV · Chi nhánh 2: {1} NV", sqlInfo.SoNhanVienChinh, sqlInfo.SoNhanVienChiNhanh);
                    badgeHeThong.Text = sqlInfo.SqlServerKhaDung ? "XML XSD + LocalDB sẵn sàng" : "XML XSD sẵn sàng";
                    badgeHeThong.ApDungMau(soHopLe == 8 ? Theme.ChipThanhCong : Theme.ChipCanhBao);
                }
                catch
                {
                    scXmlSql.GiaTri = soHopLe + "/8 tệp XML";
                    scXmlSql.MoTa = "Dữ liệu XML đã xác thực XSD";
                    badgeHeThong.Text = soHopLe + "/8 tệp XML hợp lệ";
                    badgeHeThong.ApDungMau(soHopLe == 8 ? Theme.ChipThanhCong : Theme.ChipCanhBao);
                }

                ChartHelper.VeCot(chart7Ngay, tq.GioCong7Ngay, "Giờ làm", false, "Giờ tăng ca");
                ChartHelper.VeTron(chartBoPhan, tq.NhanVienTheoBoPhan, true);

                dgvHomNay.DataSource = null;
                dgvHomNay.DataSource = tq.LichHomNay;

                dgvSinhNhat.DataSource = null;
                dgvSinhNhat.DataSource = tq.SinhNhatThangNay;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }
    }
}
