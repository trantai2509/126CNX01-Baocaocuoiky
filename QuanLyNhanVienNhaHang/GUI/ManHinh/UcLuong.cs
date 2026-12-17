using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI.Controls;

namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    /// <summary>
    /// Màn hình: Tính lương &amp; Phiếu lương — tính lương tháng, thưởng chuyên cần, khấu trừ bảo hiểm,
    /// điều chỉnh thưởng/khấu trừ tay, chốt sổ/thanh toán/mở khóa và xuất HTML/Excel/XML (LINQ to XML).
    /// </summary>
    public partial class UcLuong : UcBase
    {
        private readonly LuongBUS _bus = new LuongBUS();
        private readonly BoPhanBUS _bpBus = new BoPhanBUS();
        private readonly CauHinhBUS _chBus = new CauHinhBUS();
        private readonly BaoCaoBUS _bcBus = new BaoCaoBUS();
        private readonly TichHopXmlBUS _xmlBus = new TichHopXmlBUS();

        private ComboBox cboThang;
        private NumericUpDown nudNam;
        private UcNhanVien_ComboBox cboBoPhan;
        private KhungNhap khungTimKiem;
        private PlaceholderTextBox txtTimKiem;
        private BadgeLabel badgeTrangThai;
        private RoundedButton btnTinhLuong;
        private RoundedButton btnChotLuong;
        private RoundedButton btnThanhToan;
        private RoundedButton btnMoKhoa;
        private RoundedButton btnInBangLuong;
        private RoundedButton btnPhieuLuong;
        private RoundedButton btnTatCaPhieu;
        private RoundedButton btnXuatExcel;
        private RoundedButton btnXuatXml;

        private StatCard scNhanVien;
        private StatCard scTongThuNhap;
        private StatCard scTongKhauTru;
        private StatCard scTongThucLinh;

        private DataGridView dgvLuong;
        private Label lblTongDong;
        private Label lblNhanVienChon;
        private Label lblBoPhanChon;
        private NumericUpDown nudThuongKhac;
        private NumericUpDown nudKhauTruKhac;
        private KhungNhap khungGhiChu;
        private PlaceholderTextBox txtGhiChu;
        private RoundedButton btnLuuDieuChinh;
        private TextBox txtCongThuc;
        private Timer tmrTim;

        private bool _daKhoiTaoKy;
        private bool _dangNap;
        private bool _duocSua;
        private BangLuong _bangHienTai;
        private CauHinh _cauHinh = new CauHinh();
        private List<ChiTietLuong> _dsHienThi = new List<ChiTietLuong>();

        public UcLuong()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;
            KhoiTaoGiaoDien();
        }

        public override string TieuDe
        {
            get { return "Tính lương & Phiếu lương"; }
        }

        public override string MoTa
        {
            get { return "Tính bảng lương theo công chuẩn, chuyên cần, bảo hiểm, chốt sổ và xuất phiếu lương XSLT / XML"; }
        }

        private void KhoiTaoGiaoDien()
        {
            SuspendLayout();
            BackColor = Theme.Background;

            // ---- 1. Thanh công cụ trên cùng ----
            var cardCongCu = new CardPanel
            {
                Dock = DockStyle.Top,
                Height = 104,
                Padding = new Padding(14, 10, 14, 10)
            };

            var tlpCongCu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            tlpCongCu.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpCongCu.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            var flpLoc = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            var lblKy = new Label
            {
                Text = "Kỳ lương:",
                AutoSize = true,
                ForeColor = Theme.TextSecondary,
                Font = Theme.FontSmallBold,
                Margin = new Padding(0, 10, 6, 0)
            };

            cboThang = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 108,
                Height = 32,
                Margin = new Padding(0, 4, 6, 0)
            };
            for (int m = 1; m <= 12; m++) cboThang.Items.Add("Tháng " + m.ToString("00"));
            cboThang.SelectedIndexChanged += KyLuong_ThayDoi;

            nudNam = new NumericUpDown
            {
                Minimum = 2020,
                Maximum = 2035,
                Value = DateTime.Today.Year,
                Width = 76,
                Height = 32,
                Margin = new Padding(0, 5, 10, 0)
            };
            nudNam.ValueChanged += KyLuong_ThayDoi;

            cboBoPhan = new UcNhanVien_ComboBox
            {
                Size = new Size(185, 34),
                ItemHeight = 28,
                Margin = new Padding(0, 2, 10, 0)
            };
            cboBoPhan.SelectedIndexChanged += BoLoc_ThayDoi;

            khungTimKiem = new KhungNhap
            {
                Size = new Size(260, 34),
                BieuTuong = Theme.Icon.TimKiem,
                Margin = new Padding(0, 2, 10, 0)
            };
            txtTimKiem = new PlaceholderTextBox
            {
                GoiY = "Tìm mã NV, họ tên...",
                Dock = DockStyle.Fill
            };
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            khungTimKiem.Controls.Add(txtTimKiem);

            badgeTrangThai = new BadgeLabel
            {
                Text = "Chưa tính",
                Margin = new Padding(4, 7, 0, 0)
            };

            flpLoc.Controls.AddRange(new Control[] { lblKy, cboThang, nudNam, cboBoPhan, khungTimKiem, badgeTrangThai });

            var flpNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                WrapContents = false,
                BackColor = Color.White,
                Margin = new Padding(0)
            };

            btnTinhLuong = TaoNut("Tính lương", KieuNut.ChinhPrimary, Theme.Icon.Luong, 108, btnTinhLuong_Click);
            btnChotLuong = TaoNut("Chốt lương", KieuNut.ThanhCong, Theme.Icon.Khoa, 108, btnChotLuong_Click);
            btnThanhToan = TaoNut("Đã trả", KieuNut.Phu, Theme.Icon.Dung, 94, btnThanhToan_Click);
            btnMoKhoa = TaoNut("Mở khóa", KieuNut.Nguy, Theme.Icon.Sua, 94, btnMoKhoa_Click);
            btnInBangLuong = TaoNut("Bảng lương", KieuNut.Vien, Theme.Icon.In, 110, btnInBangLuong_Click);
            btnPhieuLuong = TaoNut("Phiếu lương", KieuNut.Vien, Theme.Icon.BaoCao, 112, btnPhieuLuong_Click);
            btnTatCaPhieu = TaoNut("In tất cả", KieuNut.Vien, Theme.Icon.DanhSach, 98, btnTatCaPhieu_Click);
            btnXuatExcel = TaoNut("Xuất Excel", KieuNut.Vien, Theme.Icon.Xuat, 106, btnXuatExcel_Click);
            btnXuatXml = TaoNut("Xuất XML", KieuNut.Vien, Theme.Icon.Xml, 102, btnXuatXml_Click);

            foreach (RoundedButton b in new[] { btnTinhLuong, btnChotLuong, btnThanhToan, btnMoKhoa, btnInBangLuong, btnPhieuLuong, btnTatCaPhieu, btnXuatExcel, btnXuatXml })
                b.Margin = new Padding(0, 2, 5, 0);

            flpNut.Controls.AddRange(new Control[]
            {
                btnTinhLuong, btnChotLuong, btnThanhToan, btnMoKhoa,
                btnInBangLuong, btnPhieuLuong, btnTatCaPhieu, btnXuatExcel, btnXuatXml
            });

            tlpCongCu.Controls.Add(flpLoc, 0, 0);
            tlpCongCu.Controls.Add(flpNut, 0, 1);
            cardCongCu.Controls.Add(tlpCongCu);

            // ---- 2. Hàng 4 StatCard ----
            var tlpKpi = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 114,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 12, 0, 8)
            };
            for (int i = 0; i < 4; i++) tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            scNhanVien = TaoThe("Nhân viên kỳ lương", "0", "Số nhân viên đang lọc", Theme.Icon.NhanVien, Theme.Primary);
            scTongThuNhap = TaoThe("Tổng thu nhập", "0 đ", "Lương công + tăng ca + phụ cấp", Theme.Icon.ThongKe, Theme.Info);
            scTongKhauTru = TaoThe("Tổng khấu trừ", "0 đ", "Bảo hiểm + phạt muộn + khác", Theme.Icon.CanhBao, Theme.Warning);
            scTongThucLinh = TaoThe("Tổng thực lĩnh", "0 đ", "Chi trả ròng toàn kỳ", Theme.Icon.Luong, Theme.Success);

            scNhanVien.Margin = new Padding(0, 0, 8, 0);
            scTongThuNhap.Margin = new Padding(4, 0, 8, 0);
            scTongKhauTru.Margin = new Padding(4, 0, 8, 0);
            scTongThucLinh.Margin = new Padding(4, 0, 0, 0);

            tlpKpi.Controls.Add(scNhanVien, 0, 0);
            tlpKpi.Controls.Add(scTongThuNhap, 1, 0);
            tlpKpi.Controls.Add(scTongKhauTru, 2, 0);
            tlpKpi.Controls.Add(scTongThucLinh, 3, 0);

            // ---- 3. Nội dung chính: Lưới bên trái + Chi tiết công thức bên phải ----
            var tlpChinh = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 4, 0, 0)
            };
            tlpChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            tlpChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            tlpChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var cardLuoi = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Bảng lương chi tiết theo nhân viên",
                BieuTuongTieuDe = Theme.Icon.DanhSach,
                Margin = new Padding(0, 0, 12, 0)
            };

            dgvLuong = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White
            };
            ThemCotLuoi();
            GridHelper.ApDung(dgvLuong);
            GridHelper.TrangThaiRong(dgvLuong, "Chưa có dữ liệu bảng lương cho kỳ này — nhấn \"Tính lương\" để tạo mới");
            dgvLuong.SelectionChanged += dgvLuong_SelectionChanged;

            lblTongDong = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                ForeColor = Theme.TextSecondary,
                Font = Theme.FontSmall,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = "0 bản ghi"
            };

            cardLuoi.Controls.Add(dgvLuong);
            cardLuoi.Controls.Add(lblTongDong);

            var cardChiTiet = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Điều chỉnh & Công thức chi tiết",
                BieuTuongTieuDe = Theme.Icon.ThongTin,
                Margin = new Padding(0)
            };

            var pnlChiTiet = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(2) };

            lblNhanVienChon = new Label
            {
                Text = "Chọn một nhân viên ở bảng bên trái",
                Font = new Font("Segoe UI Semibold", 11F),
                ForeColor = Theme.TextPrimary,
                Location = new Point(2, 4),
                Size = new Size(340, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true
            };
            lblBoPhanChon = new Label
            {
                Text = "",
                Font = Theme.FontSmall,
                ForeColor = Theme.TextSecondary,
                Location = new Point(2, 28),
                Size = new Size(340, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var lblThuong = new Label { Text = "Thưởng khác (đ)", Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Location = new Point(2, 54), AutoSize = true };
            nudThuongKhac = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 1000000000,
                Increment = 100000,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right,
                Location = new Point(2, 74),
                Size = new Size(146, 28)
            };

            var lblKhauTru = new Label { Text = "Khấu trừ khác (đ)", Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Location = new Point(158, 54), AutoSize = true };
            nudKhauTruKhac = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 1000000000,
                Increment = 50000,
                ThousandsSeparator = true,
                TextAlign = HorizontalAlignment.Right,
                Location = new Point(158, 74),
                Size = new Size(146, 28)
            };

            var lblGhiChu = new Label { Text = "Ghi chú điều chỉnh", Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Location = new Point(2, 108), AutoSize = true };
            khungGhiChu = new KhungNhap { Location = new Point(2, 128), Size = new Size(302, 34), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            txtGhiChu = new PlaceholderTextBox { GoiY = "Thưởng doanh số, tạm ứng...", Dock = DockStyle.Fill, MaxLength = 500 };
            khungGhiChu.Controls.Add(txtGhiChu);

            btnLuuDieuChinh = TaoNut("Lưu điều chỉnh", KieuNut.ChinhPrimary, Theme.Icon.Luu, 150, btnLuuDieuChinh_Click);
            btnLuuDieuChinh.Location = new Point(2, 170);

            var lblDienGiai = new Label { Text = "Diễn giải cách tính từng khoản:", Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Location = new Point(2, 214), AutoSize = true };
            txtCongThuc = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Theme.SurfaceAlt,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Theme.FontSmall,
                ForeColor = Theme.TextPrimary,
                Location = new Point(2, 236),
                Size = new Size(302, 240),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            pnlChiTiet.Controls.AddRange(new Control[]
            {
                lblNhanVienChon, lblBoPhanChon,
                lblThuong, nudThuongKhac, lblKhauTru, nudKhauTruKhac,
                lblGhiChu, khungGhiChu, btnLuuDieuChinh, lblDienGiai, txtCongThuc
            });
            cardChiTiet.Controls.Add(pnlChiTiet);

            tlpChinh.Controls.Add(cardLuoi, 0, 0);
            tlpChinh.Controls.Add(cardChiTiet, 1, 0);

            Controls.Add(tlpChinh);
            Controls.Add(tlpKpi);
            Controls.Add(cardCongCu);

            tmrTim = new Timer { Interval = 200 };
            tmrTim.Tick += tmrTim_Tick;

            ResumeLayout(true);
        }

        private void ThemCotLuoi()
        {
            var c1 = new DataGridViewTextBoxColumn { Name = "colMaNV", DataPropertyName = "MaNV", HeaderText = "Mã NV", Width = 74 };
            var c2 = new DataGridViewTextBoxColumn { Name = "colHoTen", DataPropertyName = "HoTen", HeaderText = "Họ tên", Width = 155 };
            var c3 = new DataGridViewTextBoxColumn { Name = "colBoPhan", DataPropertyName = "TenBoPhan", HeaderText = "Bộ phận", Width = 104 };
            var c4 = new DataGridViewTextBoxColumn { Name = "colNgayCong", DataPropertyName = "NgayCong", HeaderText = "Công", Width = 64 };
            var c5 = new DataGridViewTextBoxColumn { Name = "colTangCa", DataPropertyName = "SoGioTangCa", HeaderText = "OT (h)", Width = 62 };
            var c6 = new DataGridViewTextBoxColumn { Name = "colLuongCong", DataPropertyName = "LuongNgayCong", HeaderText = "Lương công", Width = 102 };
            var c7 = new DataGridViewTextBoxColumn { Name = "colTienTC", DataPropertyName = "TienTangCa", HeaderText = "Tiền TC", Width = 92 };
            var c8 = new DataGridViewTextBoxColumn { Name = "colPhuCap", DataPropertyName = "PhuCap", HeaderText = "Phụ cấp", Width = 88 };
            var c9 = new DataGridViewTextBoxColumn { Name = "colThuong", DataPropertyName = "Thuong", HeaderText = "Thưởng", Width = 90 };
            var c10 = new DataGridViewTextBoxColumn { Name = "colKhauTru", DataPropertyName = "TongKhauTru", HeaderText = "Khấu trừ", Width = 94 };
            var c11 = new DataGridViewTextBoxColumn { Name = "colThucLinh", DataPropertyName = "ThucLinh", HeaderText = "Thực lĩnh", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 108 };

            dgvLuong.Columns.AddRange(new DataGridViewColumn[] { c1, c2, c3, c4, c5, c6, c7, c8, c9, c10, c11 });
            GridHelper.DinhDangSo(c4, "#,##0.##");
            GridHelper.DinhDangSo(c5, "#,##0.##");
            GridHelper.DinhDangTien(c6);
            GridHelper.DinhDangTien(c7);
            GridHelper.DinhDangTien(c8);
            GridHelper.DinhDangTien(c9);
            GridHelper.DinhDangTien(c10);
            GridHelper.DinhDangTien(c11);
        }

        private static RoundedButton TaoNut(string text, KieuNut kieu, string icon, int width, EventHandler onClick)
        {
            var b = new RoundedButton
            {
                Text = text,
                Kieu = kieu,
                BieuTuong = icon,
                Size = new Size(width, 34),
                Margin = new Padding(0, 2, 8, 0)
            };
            b.Click += onClick;
            return b;
        }

        private static StatCard TaoThe(string tieuDe, string giaTri, string moTa, string icon, Color mau)
        {
            return new StatCard
            {
                Dock = DockStyle.Fill,
                TieuDe = tieuDe,
                GiaTri = giaTri,
                MoTa = moTa,
                BieuTuong = icon,
                MauNhan = mau
            };
        }

        public override void TaiDuLieu()
        {
            if (LaCheDoThietKe) return;
            _duocSua = DuocSua(ChucNang.Luong);
            _dangNap = true;
            try
            {
                _cauHinh = _chBus.Lay() ?? new CauHinh();
                var dsBP = new List<MucChon> { new MucChon(null, "Tất cả bộ phận") };
                foreach (BoPhan bp in _bpBus.LayTatCa())
                    dsBP.Add(new MucChon(bp.TenBoPhan, bp.TenBoPhan));
                UcNhanVien_TienIch.NapMucChon(cboBoPhan, dsBP, null);

                if (!_daKhoiTaoKy)
                {
                    BangLuong kyGanNhat = _bus.LayDanhSachKyLuong().FirstOrDefault();
                    int th, nm;
                    if (kyGanNhat != null)
                    {
                        th = kyGanNhat.Thang;
                        nm = kyGanNhat.Nam;
                    }
                    else
                    {
                        QuyTac.ThangTruoc(DateTime.Today.Month, DateTime.Today.Year, out th, out nm);
                    }
                    cboThang.SelectedIndex = Math.Max(0, Math.Min(11, th - 1));
                    nudNam.Value = Math.Max(nudNam.Minimum, Math.Min(nudNam.Maximum, nm));
                    _daKhoiTaoKy = true;
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                _dangNap = false;
            }
            NapBangLuong();
        }

        private int ThangChon { get { return Math.Max(1, cboThang.SelectedIndex + 1); } }
        private int NamChon { get { return (int)nudNam.Value; } }

        private void NapBangLuong(string giuMaNV = null)
        {
            try
            {
                _bangHienTai = _bus.LayBangLuong(ThangChon, NamChon);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                _bangHienTai = null;
            }
            ApDungBoLoc(giuMaNV);
            CapNhatTrangThaiVaNut();
        }

        private void ApDungBoLoc(string giuMaNV = null)
        {
            List<ChiTietLuong> nguon = _bangHienTai != null && _bangHienTai.ChiTiet != null
                ? _bangHienTai.ChiTiet
                : new List<ChiTietLuong>();

            string tenBP = UcNhanVien_TienIch.GiaTriChon(cboBoPhan) as string;
            string kw = QuyTac.BoDau((txtTimKiem.Text ?? "").Trim());

            _dsHienThi = nguon.Where(c =>
            {
                if (!string.IsNullOrEmpty(tenBP) && !string.Equals(c.TenBoPhan, tenBP, StringComparison.OrdinalIgnoreCase))
                    return false;
                if (kw.Length > 0)
                {
                    string ghep = QuyTac.BoDau((c.MaNV ?? "") + " " + (c.HoTen ?? "") + " " + (c.TenBoPhan ?? ""));
                    if (!ghep.Contains(kw)) return false;
                }
                return true;
            }).ToList();

            _dangNap = true;
            try
            {
                dgvLuong.DataSource = null;
                dgvLuong.DataSource = _dsHienThi;
                if (!string.IsNullOrEmpty(giuMaNV))
                    UcNhanVien_TienIch.ChonDong(dgvLuong, o => o is ChiTietLuong && string.Equals(((ChiTietLuong)o).MaNV, giuMaNV, StringComparison.OrdinalIgnoreCase));
                else if (_dsHienThi.Count > 0 && dgvLuong.Rows.Count > 0)
                    dgvLuong.Rows[0].Selected = true;
            }
            finally
            {
                _dangNap = false;
            }

            scNhanVien.GiaTri = _dsHienThi.Count.ToString();
            scTongThuNhap.GiaTri = DinhDang.Tien(_dsHienThi.Sum(c => c.TongThuNhap));
            scTongKhauTru.GiaTri = DinhDang.Tien(_dsHienThi.Sum(c => c.TongKhauTru));
            scTongThucLinh.GiaTri = DinhDang.Tien(_dsHienThi.Sum(c => c.ThucLinh));
            lblTongDong.Text = string.Format("Hiển thị {0}/{1} nhân viên · Kỳ {2:00}/{3}",
                _dsHienThi.Count, nguon.Count, ThangChon, NamChon);

            HienThiChiTietChon();
        }

        private void CapNhatTrangThaiVaNut()
        {
            bool coBang = _bangHienTai != null && _bangHienTai.ChiTiet != null && _bangHienTai.ChiTiet.Count > 0;
            TrangThaiBangLuong? tt = _bangHienTai != null ? _bangHienTai.TrangThai : (TrangThaiBangLuong?)null;

            if (tt.HasValue)
            {
                badgeTrangThai.Text = tt.Value.Ten();
                badgeTrangThai.ApDungMau(Theme.MauTrangThai(tt.Value));
            }
            else
            {
                badgeTrangThai.Text = "Chưa tính lương";
                badgeTrangThai.ApDungMau(Theme.ChipXam);
            }

            btnTinhLuong.Visible = _duocSua;
            btnTinhLuong.Enabled = _duocSua && (!tt.HasValue || tt.Value == TrangThaiBangLuong.TamTinh);
            btnChotLuong.Visible = _duocSua;
            btnChotLuong.Enabled = _duocSua && coBang && tt == TrangThaiBangLuong.TamTinh;
            btnThanhToan.Visible = _duocSua;
            btnThanhToan.Enabled = _duocSua && coBang && tt == TrangThaiBangLuong.DaChot;
            btnMoKhoa.Visible = PhienDangNhap.LaQuanTri && tt == TrangThaiBangLuong.DaChot;
            btnMoKhoa.Enabled = btnMoKhoa.Visible;

            btnInBangLuong.Enabled = coBang;
            btnPhieuLuong.Enabled = coBang && ChiTietDangChon() != null;
            btnTatCaPhieu.Enabled = coBang;
            btnXuatExcel.Enabled = coBang;
            btnXuatXml.Enabled = coBang;

            bool choDieuChinh = _duocSua && tt == TrangThaiBangLuong.TamTinh && ChiTietDangChon() != null;
            nudThuongKhac.Enabled = choDieuChinh;
            nudKhauTruKhac.Enabled = choDieuChinh;
            txtGhiChu.ReadOnly = !choDieuChinh;
            btnLuuDieuChinh.Enabled = choDieuChinh;
        }

        private ChiTietLuong ChiTietDangChon()
        {
            return UcNhanVien_TienIch.DongDangChon(dgvLuong) as ChiTietLuong;
        }

        private void HienThiChiTietChon()
        {
            ChiTietLuong ct = ChiTietDangChon();
            if (ct == null)
            {
                lblNhanVienChon.Text = "Chưa chọn nhân viên";
                lblBoPhanChon.Text = "";
                nudThuongKhac.Value = 0;
                nudKhauTruKhac.Value = 0;
                txtGhiChu.Text = "";
                txtCongThuc.Text = "Hãy tính lương hoặc chọn một nhân viên để xem chi tiết từng khoản thu nhập & khấu trừ.";
                btnPhieuLuong.Enabled = false;
                btnLuuDieuChinh.Enabled = false;
                return;
            }
            lblNhanVienChon.Text = ct.MaNV + " – " + ct.HoTen;
            lblBoPhanChon.Text = ct.TenBoPhan + " · " + ct.TenLoaiHinh;
            nudThuongKhac.Value = UcNhanVien_TienIch.KepGiaTri(nudThuongKhac, ct.ThuongKhac);
            nudKhauTruKhac.Value = UcNhanVien_TienIch.KepGiaTri(nudKhauTruKhac, ct.KhauTruKhac);
            txtGhiChu.Text = ct.GhiChu ?? "";
            txtCongThuc.Text = LuongBUS.GiaiThichCongThuc(ct, _cauHinh);
            btnPhieuLuong.Enabled = true;
            btnLuuDieuChinh.Enabled = _duocSua && _bangHienTai != null && _bangHienTai.TrangThai == TrangThaiBangLuong.TamTinh;
        }

        private void KyLuong_ThayDoi(object sender, EventArgs e)
        {
            if (_dangNap) return;
            NapBangLuong();
        }

        private void BoLoc_ThayDoi(object sender, EventArgs e)
        {
            if (_dangNap) return;
            ApDungBoLoc();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            tmrTim.Stop();
            tmrTim.Start();
        }

        private void tmrTim_Tick(object sender, EventArgs e)
        {
            tmrTim.Stop();
            ApDungBoLoc();
        }

        private void dgvLuong_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienThiChiTietChon();
        }

        private void btnTinhLuong_Click(object sender, EventArgs e)
        {
            int th = ThangChon, nm = NamChon;
            try
            {
                CanhBaoTinhLuong cb = _bus.KiemTraTruocKhiTinh(th, nm);
                if (cb.CoCanhBao || cb.DaTonTai)
                {
                    string msg = (cb.DaTonTai ? "Kỳ " + th.ToString("00") + "/" + nm + " đã có bảng lương Tạm tính (sẽ giữ lại thưởng/khấu trừ nhập tay).\n" : "")
                        + (cb.ChiTiet.Count > 0 ? string.Join("\n", cb.ChiTiet.Take(6)) + "\n" : "")
                        + "Bạn có muốn tiếp tục tính lương?";
                    if (!ThongBao.XacNhan(msg, "Xác nhận tính lương", "Tính lương", false)) return;
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
                return;
            }

            if (ThucHien(() => _bus.TinhLuong(th, nm), string.Format("Đã tính xong bảng lương tháng {0:00}/{1}.", th, nm)))
                NapBangLuong();
        }

        private void btnLuuDieuChinh_Click(object sender, EventArgs e)
        {
            ChiTietLuong ct = ChiTietDangChon();
            if (ct == null) return;
            string ma = ct.MaNV;
            if (ThucHien(() => _bus.CapNhatDieuChinh(ThangChon, NamChon, ma, nudThuongKhac.Value, nudKhauTruKhac.Value, txtGhiChu.Text),
                "Đã lưu điều chỉnh cho " + ct.HoTen))
                NapBangLuong(ma);
        }

        private void btnChotLuong_Click(object sender, EventArgs e)
        {
            if (!ThongBao.XacNhan(string.Format("Chốt bảng lương tháng {0:00}/{1}? Sau khi chốt, chấm công và phân ca tháng này sẽ bị khóa.", ThangChon, NamChon),
                "Chốt bảng lương", "Chốt lương", false)) return;
            string user = PhienDangNhap.TaiKhoan != null ? PhienDangNhap.TaiKhoan.TenDangNhap : "admin";
            if (ThucHien(() => _bus.ChotBangLuong(ThangChon, NamChon, user), "Đã chốt bảng lương."))
                NapBangLuong();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (!ThongBao.XacNhan(string.Format("Đánh dấu bảng lương tháng {0:00}/{1} đã hoàn tất thanh toán?", ThangChon, NamChon),
                "Xác nhận thanh toán", "Đã thanh toán", false)) return;
            if (ThucHien(() => _bus.DanhDauDaThanhToan(ThangChon, NamChon), "Đã chuyển trạng thái Đã thanh toán."))
                NapBangLuong();
        }

        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            if (!ThongBao.XacNhan(string.Format("Mở khóa bảng lương tháng {0:00}/{1} về trạng thái Tạm tính?", ThangChon, NamChon),
                "Mở khóa bảng lương", "Mở khóa", true)) return;
            if (ThucHien(() => _bus.MoKhoaBangLuong(ThangChon, NamChon), "Đã mở khóa bảng lương về Tạm tính."))
                NapBangLuong();
        }

        private void btnInBangLuong_Click(object sender, EventArgs e)
        {
            MoBaoCao("Bảng lương tháng " + ThangChon.ToString("00") + "/" + NamChon,
                () => _bcBus.XuatBangLuong(ThangChon, NamChon));
        }

        private void btnPhieuLuong_Click(object sender, EventArgs e)
        {
            ChiTietLuong ct = ChiTietDangChon();
            if (ct == null) return;
            MoBaoCao("Phiếu lương — " + ct.HoTen,
                () => _bcBus.XuatPhieuLuong(ThangChon, NamChon, ct.MaNV));
        }

        private void btnTatCaPhieu_Click(object sender, EventArgs e)
        {
            MoBaoCao("Phiếu lương tất cả nhân viên — " + ThangChon.ToString("00") + "/" + NamChon,
                () => _bcBus.XuatPhieuLuongTatCa(ThangChon, NamChon));
        }

        private void MoBaoCao(string tieuDe, Func<string> taoFile)
        {
            try
            {
                string path = taoFile();
                using (var f = new FrmXemBaoCao(tieuDe, path))
                {
                    f.ShowDialog(FindForm());
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất bảng lương ra file Excel (SpreadsheetML)";
                sfd.Filter = "Excel XML (*.xml)|*.xml";
                sfd.FileName = string.Format("BangLuong_{0:00}_{1}.xml", ThangChon, NamChon);
                if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;
                string path = sfd.FileName;
                ThucHien(() => _bcBus.XuatExcelBangLuong(ThangChon, NamChon, path),
                    "Đã xuất Excel bảng lương: " + Path.GetFileName(path));
            }
        }

        private void btnXuatXml_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất bảng lương đang lọc ra file XML (LINQ to XML)";
                sfd.Filter = "Tài liệu XML (*.xml)|*.xml";
                sfd.FileName = string.Format("BaoCaoLuong_Linq_{0:00}_{1}.xml", ThangChon, NamChon);
                if (sfd.ShowDialog(FindForm()) != DialogResult.OK) return;
                string path = sfd.FileName;
                string dk = "Bộ phận: " + cboBoPhan.Text + " | Từ khóa: " + (string.IsNullOrWhiteSpace(txtTimKiem.Text) ? "(Không)" : txtTimKiem.Text.Trim());
                ThucHien(() => _xmlBus.XuatXmlBangLuongLinq(path, _bangHienTai, _dsHienThi, dk),
                    "Đã xuất XML bảng lương (" + _dsHienThi.Count + " nhân viên): " + Path.GetFileName(path));
            }
        }
    }
}
