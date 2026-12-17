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
    /// Màn hình: Cài đặt hệ thống — quy định nhà hàng/chấm công/lương &amp; ngày lễ,
    /// quản lý tài khoản phân quyền, sao lưu/phục hồi ZIP và sinh lại dữ liệu mẫu XML + SQL.
    /// </summary>
    public partial class UcCaiDat : UcBase
    {
        private readonly CauHinhBUS _chBus = new CauHinhBUS();
        private readonly TaiKhoanBUS _tkBus = new TaiKhoanBUS();
        private readonly NhanVienBUS _nvBus = new NhanVienBUS();
        private readonly SaoLuuBUS _slBus = new SaoLuuBUS();
        private readonly TichHopXmlBUS _xmlBus = new TichHopXmlBUS();

        private ThanhTab tabChinh;
        private Panel pnlQuyDinh, pnlTaiKhoan, pnlSaoLuu;

        // Tab 0: Quy định & Ngày lễ
        private TextBox txtTenNH, txtDiaChi, txtSdt, txtEmail, txtTenNgayLe;
        private NumericUpDown nudPhutMuon, nudPhutVeSom, nudPhutTangCa;
        private NumericUpDown nudNgayCongChuan, nudHsThuong, nudHsNghi, nudHsLe;
        private NumericUpDown nudPhatMuon, nudPhatNghi, nudThuongCC, nudSoLanMuon;
        private NumericUpDown nudBhxh, nudBhyt, nudBhtn, nudNgayBh, nudLuongToiThieu;
        private DateTimePicker dtpNgayLe;
        private DataGridView dgvNgayLe;
        private RoundedButton btnThemLe, btnXoaLe, btnLuuCauHinh;

        // Tab 1: Tài khoản & Phân quyền
        private DataGridView dgvTaiKhoan;
        private TextBox txtTenDangNhap, txtHoTenTK, txtMatKhauMoi;
        private UcNhanVien_ComboBox cboVaiTro, cboNhanVienTK;
        private CheckBox chkHoatDong;
        private RoundedButton btnThemTK, btnCapNhatTK, btnDatLaiMK, btnXoaTK;

        // Tab 2: Sao lưu & Dữ liệu mẫu
        private DataGridView dgvSaoLuu;
        private RoundedButton btnSaoLuu, btnPhucHoiChon, btnPhucHoiTep, btnXoaSaoLuu, btnSinhDuLieuMau;
        private Label lblTrangThaiSaoLuu;

        private CauHinh _cauHinh = new CauHinh();
        private List<NgayNghiLe> _dsNgayLe = new List<NgayNghiLe>();
        private bool _duocSua;
        private bool _dangNap;

        public UcCaiDat()
        {
            InitializeComponent();
            if (LaCheDoThietKe) return;
            KhoiTaoGiaoDien();
        }

        public override string TieuDe
        {
            get { return "Cài đặt hệ thống"; }
        }

        public override string MoTa
        {
            get { return "Thông tin nhà hàng, quy định lương – công – ngày lễ, tài khoản phân quyền và sao lưu dữ liệu"; }
        }

        private void KhoiTaoGiaoDien()
        {
            SuspendLayout();
            BackColor = Theme.Background;

            var cardDau = new CardPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(14, 9, 14, 9) };
            tabChinh = new ThanhTab
            {
                Dock = DockStyle.Left,
                Width = 560,
                CacMuc = new[] { "Quy định & Ngày lễ", "Tài khoản & Phân quyền", "Sao lưu & Dữ liệu mẫu" }
            };
            tabChinh.ChiSoChonThayDoi += delegate
            {
                int idx = tabChinh.ChiSoChon;
                pnlQuyDinh.Visible = idx == 0;
                pnlTaiKhoan.Visible = idx == 1;
                pnlSaoLuu.Visible = idx == 2;
            };
            cardDau.Controls.Add(tabChinh);

            var pnlNoiDung = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 12, 0, 0) };
            pnlQuyDinh = XayTabQuyDinh();
            pnlTaiKhoan = XayTabTaiKhoan();
            pnlSaoLuu = XayTabSaoLuu();
            pnlTaiKhoan.Visible = false;
            pnlSaoLuu.Visible = false;

            pnlNoiDung.Controls.Add(pnlQuyDinh);
            pnlNoiDung.Controls.Add(pnlTaiKhoan);
            pnlNoiDung.Controls.Add(pnlSaoLuu);

            Controls.Add(pnlNoiDung);
            Controls.Add(cardDau);
            ResumeLayout(true);
        }

        private Panel XayTabQuyDinh()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Trái: Thông tin & Quy định
            var cardThongSo = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Thông tin nhà hàng & Quy định tính công / lương",
                BieuTuongTieuDe = Theme.Icon.CaiDat,
                Margin = new Padding(0, 0, 12, 0)
            };
            var pnlCuon = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };

            int y = 6;
            txtTenNH = ThemOText(pnlCuon, "Tên nhà hàng *", 6, y, 270);
            txtSdt = ThemOText(pnlCuon, "Số điện thoại *", 288, y, 176);
            y += 58;
            txtDiaChi = ThemOText(pnlCuon, "Địa chỉ nhà hàng *", 6, y, 270);
            txtEmail = ThemOText(pnlCuon, "Email liên hệ", 288, y, 176);
            y += 60;

            nudPhutMuon = ThemOSo(pnlCuon, "Cho phép muộn (phút)", 6, y, 0, 60, 1, 0, 146);
            nudPhutVeSom = ThemOSo(pnlCuon, "Cho phép về sớm (phút)", 162, y, 0, 60, 1, 0, 146);
            nudPhutTangCa = ThemOSo(pnlCuon, "Tối thiểu tính OT (phút)", 318, y, 0, 240, 5, 0, 146);
            y += 58;

            nudNgayCongChuan = ThemOSo(pnlCuon, "Ngày công chuẩn", 6, y, 20, 31, 1, 1, 146);
            nudHsThuong = ThemOSo(pnlCuon, "Hệ số OT thường", 162, y, 1, 5, 0.1m, 2, 146);
            nudHsNghi = ThemOSo(pnlCuon, "Hệ số OT Chủ nhật", 318, y, 1, 5, 0.1m, 2, 146);
            y += 58;

            nudHsLe = ThemOSo(pnlCuon, "Hệ số OT Ngày lễ", 6, y, 1, 5, 0.1m, 2, 146);
            nudPhatMuon = ThemOSo(pnlCuon, "Phạt đi muộn (đ/lần)", 162, y, 0, 10000000, 10000, 0, 146);
            nudPhatNghi = ThemOSo(pnlCuon, "Phạt nghỉ K.phép (đ)", 318, y, 0, 10000000, 50000, 0, 146);
            y += 58;

            nudThuongCC = ThemOSo(pnlCuon, "Thưởng chuyên cần (đ)", 6, y, 0, 50000000, 50000, 0, 146);
            nudSoLanMuon = ThemOSo(pnlCuon, "Số lần muộn tối đa", 162, y, 0, 31, 1, 0, 146);
            nudLuongToiThieu = ThemOSo(pnlCuon, "Lương tối thiểu vùng", 318, y, 1000000, 50000000, 100000, 0, 146);
            y += 58;

            nudBhxh = ThemOSo(pnlCuon, "BHXH (%)", 6, y, 0, 30, 0.5m, 1, 108);
            nudBhyt = ThemOSo(pnlCuon, "BHYT (%)", 122, y, 0, 20, 0.5m, 1, 108);
            nudBhtn = ThemOSo(pnlCuon, "BHTN (%)", 238, y, 0, 20, 0.5m, 1, 108);
            nudNgayBh = ThemOSo(pnlCuon, "Công BH tối thiểu", 354, y, 0, 31, 1, 0, 110);
            y += 64;

            btnLuuCauHinh = new RoundedButton
            {
                Text = "Lưu quy định & cấu hình",
                Kieu = KieuNut.ChinhPrimary,
                BieuTuong = Theme.Icon.Luu,
                Location = new Point(6, y),
                Size = new Size(210, 38)
            };
            btnLuuCauHinh.Click += btnLuuCauHinh_Click;
            pnlCuon.Controls.Add(btnLuuCauHinh);
            cardThongSo.Controls.Add(pnlCuon);

            // Phải: Ngày nghỉ lễ
            var cardLe = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Danh sách ngày nghỉ lễ (áp dụng hệ số OT lễ)",
                BieuTuongTieuDe = Theme.Icon.PhanCa,
                Margin = new Padding(0)
            };

            var pnlThemLe = new Panel { Dock = DockStyle.Top, Height = 82, BackColor = Color.White };
            dtpNgayLe = new DateTimePicker
            {
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Location = new Point(0, 6),
                Width = 128
            };
            txtTenNgayLe = new PlaceholderTextBox
            {
                GoiY = "Tên ngày lễ (VD: Giỗ Tổ, Quốc khánh...)",
                Location = new Point(136, 8),
                Size = new Size(260, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BorderStyle = BorderStyle.FixedSingle
            };
            btnThemLe = new RoundedButton { Text = "Thêm ngày lễ", Kieu = KieuNut.ChinhPrimary, BieuTuong = Theme.Icon.Them, Location = new Point(0, 40), Size = new Size(146, 34) };
            btnThemLe.Click += btnThemLe_Click;
            btnXoaLe = new RoundedButton { Text = "Xóa ngày chọn", Kieu = KieuNut.Vien, BieuTuong = Theme.Icon.Xoa, Location = new Point(154, 40), Size = new Size(146, 34) };
            btnXoaLe.Click += btnXoaLe_Click;
            pnlThemLe.Controls.AddRange(new Control[] { dtpNgayLe, txtTenNgayLe, btnThemLe, btnXoaLe });

            dgvNgayLe = new DataGridView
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
            var cNgay = new DataGridViewTextBoxColumn { Name = "colNgayLe", DataPropertyName = "Ngay", HeaderText = "Ngày lễ", Width = 110 };
            var cTenLe = new DataGridViewTextBoxColumn { Name = "colTenLe", DataPropertyName = "Ten", HeaderText = "Tên ngày lễ", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
            dgvNgayLe.Columns.AddRange(new DataGridViewColumn[] { cNgay, cTenLe });
            GridHelper.ApDung(dgvNgayLe);
            GridHelper.DinhDangNgay(cNgay);
            GridHelper.TrangThaiRong(dgvNgayLe, "Chưa khai báo ngày lễ");

            cardLe.Controls.Add(dgvNgayLe);
            cardLe.Controls.Add(pnlThemLe);

            tlp.Controls.Add(cardThongSo, 0, 0);
            tlp.Controls.Add(cardLe, 1, 0);
            pnl.Controls.Add(tlp);
            return pnl;
        }

        private Panel XayTabTaiKhoan()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };
            var tlp = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var cardDs = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Danh sách tài khoản đăng nhập", BieuTuongTieuDe = Theme.Icon.NhanVien, Margin = new Padding(0, 0, 12, 0) };
            dgvTaiKhoan = new DataGridView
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
            var cUser = new DataGridViewTextBoxColumn { Name = "cUser", DataPropertyName = "TenDangNhap", HeaderText = "Tên đăng nhập", Width = 120 };
            var cTen = new DataGridViewTextBoxColumn { Name = "cTen", DataPropertyName = "HoTen", HeaderText = "Họ tên", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
            var cRole = new DataGridViewTextBoxColumn { Name = "cRole", DataPropertyName = "TenVaiTro", HeaderText = "Vai trò", Width = 100 };
            var cNv = new DataGridViewTextBoxColumn { Name = "cNv", DataPropertyName = "MaNV", HeaderText = "Mã NV", Width = 78 };
            var cTT = new DataGridViewTextBoxColumn { Name = "cTT", DataPropertyName = "TenTrangThai", HeaderText = "Trạng thái", Width = 105 };
            dgvTaiKhoan.Columns.AddRange(new DataGridViewColumn[] { cUser, cTen, cRole, cNv, cTT });
            GridHelper.ApDung(dgvTaiKhoan);
            GridHelper.ChipCot(dgvTaiKhoan, cRole.Name, v => Theme.MauChip(v));
            GridHelper.ChipCot(dgvTaiKhoan, cTT.Name, v => Theme.MauChip(v));
            dgvTaiKhoan.SelectionChanged += dgvTaiKhoan_SelectionChanged;
            cardDs.Controls.Add(dgvTaiKhoan);

            var cardForm = new CardPanel { Dock = DockStyle.Fill, TieuDe = "Chi tiết & Phân quyền", BieuTuongTieuDe = Theme.Icon.Khoa };
            var p = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            txtTenDangNhap = ThemOText(p, "Tên đăng nhập (a-z, 0-9, _ .)", 4, 8, 174);
            txtHoTenTK = ThemOText(p, "Họ và tên hiển thị", 188, 8, 174);

            p.Controls.Add(new Label { Text = "Vai trò phân quyền", Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Location = new Point(4, 68), AutoSize = true });
            cboVaiTro = new UcNhanVien_ComboBox { Location = new Point(4, 88), Size = new Size(174, 32), ItemHeight = 26 };
            p.Controls.Add(cboVaiTro);

            p.Controls.Add(new Label { Text = "Gắn nhân viên (tùy chọn)", Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Location = new Point(188, 68), AutoSize = true });
            cboNhanVienTK = new UcNhanVien_ComboBox { Location = new Point(188, 88), Size = new Size(174, 32), ItemHeight = 26 };
            p.Controls.Add(cboNhanVienTK);

            txtMatKhauMoi = ThemOText(p, "Mật khẩu (tạo mới / đặt lại)", 4, 130, 174);
            txtMatKhauMoi.UseSystemPasswordChar = true;

            chkHoatDong = new CheckBox { Text = "Tài khoản đang hoạt động", Checked = true, AutoSize = true, Location = new Point(188, 156) };
            p.Controls.Add(chkHoatDong);

            btnThemTK = new RoundedButton { Text = "Tạo mới", Kieu = KieuNut.ChinhPrimary, BieuTuong = Theme.Icon.Them, Location = new Point(4, 200), Size = new Size(110, 36) };
            btnCapNhatTK = new RoundedButton { Text = "Cập nhật", Kieu = KieuNut.Vien, BieuTuong = Theme.Icon.Sua, Location = new Point(122, 200), Size = new Size(110, 36) };
            btnDatLaiMK = new RoundedButton { Text = "Đặt lại MK", Kieu = KieuNut.Vien, BieuTuong = Theme.Icon.Khoa, Location = new Point(240, 200), Size = new Size(116, 36) };
            btnXoaTK = new RoundedButton { Text = "Xóa TK", Kieu = KieuNut.Nguy, BieuTuong = Theme.Icon.Xoa, Location = new Point(4, 246), Size = new Size(110, 36) };

            btnThemTK.Click += btnThemTK_Click;
            btnCapNhatTK.Click += btnCapNhatTK_Click;
            btnDatLaiMK.Click += btnDatLaiMK_Click;
            btnXoaTK.Click += btnXoaTK_Click;

            var lblQuyen = new Label
            {
                Location = new Point(4, 298),
                Size = new Size(340, 160),
                MaximumSize = new Size(340, 0),
                AutoSize = true,
                UseMnemonic = false,
                ForeColor = Theme.TextSecondary,
                Font = Theme.FontSmall,
                Text = "Phân quyền theo vai trò:\r\n"
                     + "• Quản trị: Toàn quyền hệ thống, tài khoản, XML & CSDL, mở khóa bảng lương.\r\n"
                     + "• Quản lý: Nhân viên, bộ phận, ca làm, phân ca, chấm công, xem thống kê.\r\n"
                     + "• Kế toán: Tính/chốt/thanh toán bảng lương, xem lịch ca và chấm công."
            };

            p.Controls.AddRange(new Control[] { btnThemTK, btnCapNhatTK, btnDatLaiMK, btnXoaTK, lblQuyen });
            cardForm.Controls.Add(p);

            tlp.Controls.Add(cardDs, 0, 0);
            tlp.Controls.Add(cardForm, 1, 0);
            pnl.Controls.Add(tlp);
            return pnl;
        }

        private Panel XayTabSaoLuu()
        {
            var pnl = new Panel { Dock = DockStyle.Fill };

            var cardCongCu = new CardPanel { Dock = DockStyle.Top, Height = 82, Padding = new Padding(14, 12, 14, 12) };
            var flp = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = Color.White };

            btnSaoLuu = new RoundedButton { Text = "Sao lưu ngay (.zip)", Kieu = KieuNut.ChinhPrimary, BieuTuong = Theme.Icon.TaiXuong, Size = new Size(176, 38), Margin = new Padding(0, 6, 8, 0) };
            btnPhucHoiChon = new RoundedButton { Text = "Phục hồi bản chọn", Kieu = KieuNut.ThanhCong, BieuTuong = Theme.Icon.TaiLen, Size = new Size(168, 38), Margin = new Padding(0, 6, 8, 0) };
            btnPhucHoiTep = new RoundedButton { Text = "Phục hồi từ tệp...", Kieu = KieuNut.Vien, BieuTuong = Theme.Icon.LichSu, Size = new Size(154, 38), Margin = new Padding(0, 6, 8, 0) };
            btnXoaSaoLuu = new RoundedButton { Text = "Xóa bản sao lưu", Kieu = KieuNut.Nguy, BieuTuong = Theme.Icon.Xoa, Size = new Size(150, 38), Margin = new Padding(0, 6, 14, 0) };
            btnSinhDuLieuMau = new RoundedButton { Text = "Sinh lại dữ liệu mẫu & SQL", Kieu = KieuNut.Phu, BieuTuong = Theme.Icon.LamMoi, Size = new Size(218, 38), Margin = new Padding(0, 6, 0, 0) };

            btnSaoLuu.Click += btnSaoLuu_Click;
            btnPhucHoiChon.Click += btnPhucHoiChon_Click;
            btnPhucHoiTep.Click += btnPhucHoiTep_Click;
            btnXoaSaoLuu.Click += btnXoaSaoLuu_Click;
            btnSinhDuLieuMau.Click += btnSinhDuLieuMau_Click;

            flp.Controls.AddRange(new Control[] { btnSaoLuu, btnPhucHoiChon, btnPhucHoiTep, btnXoaSaoLuu, btnSinhDuLieuMau });
            cardCongCu.Controls.Add(flp);

            var cardDs = new CardPanel
            {
                Dock = DockStyle.Fill,
                TieuDe = "Danh sách các bản sao lưu dữ liệu XML (.zip — kiểm tra đủ 8 file, XSD & khóa ngoại trước phục hồi)",
                BieuTuongTieuDe = Theme.Icon.LichSu,
                Margin = new Padding(0, 12, 0, 0)
            };

            dgvSaoLuu = new DataGridView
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
            var cTen = new DataGridViewTextBoxColumn { Name = "cTenFile", DataPropertyName = "TenFile", HeaderText = "Tên tệp sao lưu", Width = 260 };
            var cTime = new DataGridViewTextBoxColumn { Name = "cThoiGian", DataPropertyName = "ThoiGian", HeaderText = "Thời gian tạo", Width = 160 };
            cTime.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            var cSoFile = new DataGridViewTextBoxColumn { Name = "cSoFile", DataPropertyName = "SoFile", HeaderText = "Số file XML", Width = 96 };
            var cSize = new DataGridViewTextBoxColumn { Name = "cKichThuoc", DataPropertyName = "KichThuoc", HeaderText = "Dung lượng (bytes)", Width = 140 };
            var cPath = new DataGridViewTextBoxColumn { Name = "cDuongDan", DataPropertyName = "DuongDan", HeaderText = "Đường dẫn đầy đủ", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };
            dgvSaoLuu.Columns.AddRange(new DataGridViewColumn[] { cTen, cTime, cSoFile, cSize, cPath });
            GridHelper.ApDung(dgvSaoLuu);
            GridHelper.DinhDangSo(cSoFile, "#,##0");
            GridHelper.DinhDangSo(cSize, "#,##0");
            GridHelper.TrangThaiRong(dgvSaoLuu, "Chưa có bản sao lưu nào — nhấn \"Sao lưu ngay (.zip)\" để tạo");

            lblTrangThaiSaoLuu = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                ForeColor = Theme.TextSecondary,
                Font = Theme.FontSmall,
                TextAlign = ContentAlignment.MiddleLeft
            };

            cardDs.Controls.Add(dgvSaoLuu);
            cardDs.Controls.Add(lblTrangThaiSaoLuu);

            pnl.Controls.Add(cardDs);
            pnl.Controls.Add(cardCongCu);
            return pnl;
        }

        private static TextBox ThemOText(Control parent, string nhan, int x, int y, int width)
        {
            parent.Controls.Add(new Label { Text = nhan, Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Location = new Point(x, y), AutoSize = true });
            var tb = new TextBox { Location = new Point(x, y + 20), Size = new Size(width, 26), BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(tb);
            return tb;
        }

        private static NumericUpDown ThemOSo(Control parent, string nhan, int x, int y, decimal min, decimal max, decimal step, int decimalPlaces, int width = 146)
        {
            parent.Controls.Add(new Label { Text = nhan, Font = Theme.FontSmallBold, ForeColor = Theme.TextSecondary, Location = new Point(x, y), AutoSize = true });
            var nud = new NumericUpDown
            {
                Location = new Point(x, y + 20),
                Size = new Size(width, 26),
                Minimum = min,
                Maximum = max,
                Increment = step,
                DecimalPlaces = decimalPlaces,
                ThousandsSeparator = decimalPlaces == 0 && max >= 1000,
                TextAlign = HorizontalAlignment.Right
            };
            parent.Controls.Add(nud);
            return nud;
        }

        public override void TaiDuLieu()
        {
            if (LaCheDoThietKe) return;
            _duocSua = DuocSua(ChucNang.CaiDat) && PhienDangNhap.LaQuanTri;

            _dangNap = true;
            try
            {
                _cauHinh = _chBus.Lay() ?? new CauHinh();
                txtTenNH.Text = _cauHinh.TenNhaHang ?? "";
                txtDiaChi.Text = _cauHinh.DiaChi ?? "";
                txtSdt.Text = _cauHinh.SoDienThoai ?? "";
                txtEmail.Text = _cauHinh.Email ?? "";

                nudPhutMuon.Value = UcNhanVien_TienIch.KepGiaTri(nudPhutMuon, _cauHinh.SoPhutChoPhepMuon);
                nudPhutVeSom.Value = UcNhanVien_TienIch.KepGiaTri(nudPhutVeSom, _cauHinh.SoPhutChoPhepVeSom);
                nudPhutTangCa.Value = UcNhanVien_TienIch.KepGiaTri(nudPhutTangCa, _cauHinh.SoPhutToiThieuTangCa);
                nudNgayCongChuan.Value = UcNhanVien_TienIch.KepGiaTri(nudNgayCongChuan, _cauHinh.NgayCongChuan);
                nudHsThuong.Value = UcNhanVien_TienIch.KepGiaTri(nudHsThuong, _cauHinh.HeSoTangCaNgayThuong);
                nudHsNghi.Value = UcNhanVien_TienIch.KepGiaTri(nudHsNghi, _cauHinh.HeSoTangCaNgayNghi);
                nudHsLe.Value = UcNhanVien_TienIch.KepGiaTri(nudHsLe, _cauHinh.HeSoTangCaNgayLe);
                nudPhatMuon.Value = UcNhanVien_TienIch.KepGiaTri(nudPhatMuon, _cauHinh.PhatDiMuonMoiLan);
                nudPhatNghi.Value = UcNhanVien_TienIch.KepGiaTri(nudPhatNghi, _cauHinh.PhatNghiKhongPhep);
                nudThuongCC.Value = UcNhanVien_TienIch.KepGiaTri(nudThuongCC, _cauHinh.ThuongChuyenCan);
                nudSoLanMuon.Value = UcNhanVien_TienIch.KepGiaTri(nudSoLanMuon, _cauHinh.SoLanMuonToiDaDuocThuong);
                nudBhxh.Value = UcNhanVien_TienIch.KepGiaTri(nudBhxh, _cauHinh.TyLeBHXH);
                nudBhyt.Value = UcNhanVien_TienIch.KepGiaTri(nudBhyt, _cauHinh.TyLeBHYT);
                nudBhtn.Value = UcNhanVien_TienIch.KepGiaTri(nudBhtn, _cauHinh.TyLeBHTN);
                nudNgayBh.Value = UcNhanVien_TienIch.KepGiaTri(nudNgayBh, _cauHinh.SoNgayCongToiThieuDongBH);
                nudLuongToiThieu.Value = UcNhanVien_TienIch.KepGiaTri(nudLuongToiThieu, _cauHinh.LuongToiThieuVung);

                _dsNgayLe = (_cauHinh.DanhSachNgayLe ?? new List<NgayNghiLe>())
                    .Select(n => new NgayNghiLe { Ngay = n.Ngay, Ten = n.Ten }).OrderBy(n => n.Ngay).ToList();
                NapLuoiNgayLe();

                UcNhanVien_TienIch.NapMucChon(cboVaiTro, HienThi.DanhSachVaiTro(), null);
                var dsNv = new List<MucChon> { new MucChon(null, "(Không gắn nhân viên)") };
                foreach (NhanVien nv in _nvBus.LayTatCa()) dsNv.Add(new MucChon(nv.MaNV, nv.MaNV + " – " + nv.HoTen));
                UcNhanVien_TienIch.NapMucChon(cboNhanVienTK, dsNv, null);

                NapTaiKhoan();
                NapSaoLuu();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
            finally
            {
                _dangNap = false;
            }
            CapNhatQuyen();
        }

        private void CapNhatQuyen()
        {
            btnLuuCauHinh.Enabled = _duocSua;
            btnThemLe.Enabled = _duocSua;
            btnXoaLe.Enabled = _duocSua;
            btnThemTK.Enabled = _duocSua;
            btnCapNhatTK.Enabled = _duocSua;
            btnDatLaiMK.Enabled = _duocSua;
            btnXoaTK.Enabled = _duocSua;
            btnSaoLuu.Enabled = _duocSua;
            btnPhucHoiChon.Enabled = _duocSua;
            btnPhucHoiTep.Enabled = _duocSua;
            btnXoaSaoLuu.Enabled = _duocSua;
            btnSinhDuLieuMau.Enabled = _duocSua;
        }

        private void NapLuoiNgayLe()
        {
            dgvNgayLe.DataSource = null;
            dgvNgayLe.DataSource = _dsNgayLe.ToList();
        }

        private void btnThemLe_Click(object sender, EventArgs e)
        {
            string ten = (txtTenNgayLe.Text ?? "").Trim();
            if (string.IsNullOrEmpty(ten))
            {
                ThongBao.CanhBao("Vui lòng nhập tên ngày nghỉ lễ.");
                return;
            }
            DateTime d = dtpNgayLe.Value.Date;
            if (_dsNgayLe.Any(x => x.Ngay.Date == d))
            {
                ThongBao.CanhBao("Ngày " + DinhDang.Ngay(d) + " đã có trong danh sách.");
                return;
            }
            _dsNgayLe.Add(new NgayNghiLe { Ngay = d, Ten = ten });
            _dsNgayLe = _dsNgayLe.OrderBy(x => x.Ngay).ToList();
            txtTenNgayLe.Text = "";
            NapLuoiNgayLe();
        }

        private void btnXoaLe_Click(object sender, EventArgs e)
        {
            NgayNghiLe sel = UcNhanVien_TienIch.DongDangChon(dgvNgayLe) as NgayNghiLe;
            if (sel == null) return;
            _dsNgayLe.RemoveAll(x => x.Ngay.Date == sel.Ngay.Date);
            NapLuoiNgayLe();
        }

        private void btnLuuCauHinh_Click(object sender, EventArgs e)
        {
            var moi = new CauHinh
            {
                TenNhaHang = txtTenNH.Text,
                DiaChi = txtDiaChi.Text,
                SoDienThoai = txtSdt.Text,
                Email = txtEmail.Text,
                SoPhutChoPhepMuon = (int)nudPhutMuon.Value,
                SoPhutChoPhepVeSom = (int)nudPhutVeSom.Value,
                SoPhutToiThieuTangCa = (int)nudPhutTangCa.Value,
                NgayCongChuan = nudNgayCongChuan.Value,
                HeSoTangCaNgayThuong = nudHsThuong.Value,
                HeSoTangCaNgayNghi = nudHsNghi.Value,
                HeSoTangCaNgayLe = nudHsLe.Value,
                PhatDiMuonMoiLan = nudPhatMuon.Value,
                PhatNghiKhongPhep = nudPhatNghi.Value,
                ThuongChuyenCan = nudThuongCC.Value,
                SoLanMuonToiDaDuocThuong = (int)nudSoLanMuon.Value,
                TyLeBHXH = nudBhxh.Value,
                TyLeBHYT = nudBhyt.Value,
                TyLeBHTN = nudBhtn.Value,
                SoNgayCongToiThieuDongBH = (int)nudNgayBh.Value,
                LuongToiThieuVung = nudLuongToiThieu.Value,
                DanhSachNgayLe = _dsNgayLe.ToList()
            };
            if (ThucHien(() => _chBus.Luu(moi), "Đã lưu cấu hình & quy định hệ thống."))
                TaiDuLieu();
        }

        private void NapTaiKhoan()
        {
            List<TaiKhoan> ds = _tkBus.LayTatCa();
            dgvTaiKhoan.DataSource = null;
            dgvTaiKhoan.DataSource = ds;
            if (ds.Count > 0 && dgvTaiKhoan.Rows.Count > 0) dgvTaiKhoan.Rows[0].Selected = true;
            HienThiTaiKhoanChon();
        }

        private void dgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNap) return;
            HienThiTaiKhoanChon();
        }

        private void HienThiTaiKhoanChon()
        {
            TaiKhoan tk = UcNhanVien_TienIch.DongDangChon(dgvTaiKhoan) as TaiKhoan;
            if (tk == null) return;
            txtTenDangNhap.Text = tk.TenDangNhap;
            txtHoTenTK.Text = tk.HoTen;
            UcNhanVien_TienIch.ChonGiaTri(cboVaiTro, tk.VaiTro);
            UcNhanVien_TienIch.ChonGiaTri(cboNhanVienTK, string.IsNullOrEmpty(tk.MaNV) ? null : tk.MaNV);
            chkHoatDong.Checked = tk.HoatDong;
            txtMatKhauMoi.Text = "";
        }

        private TaiKhoan DocTaiKhoanTuForm()
        {
            object v = UcNhanVien_TienIch.GiaTriChon(cboVaiTro);
            return new TaiKhoan
            {
                TenDangNhap = txtTenDangNhap.Text,
                HoTen = txtHoTenTK.Text,
                VaiTro = v is VaiTro ? (VaiTro)v : VaiTro.QuanLy,
                MaNV = UcNhanVien_TienIch.GiaTriChon(cboNhanVienTK) as string,
                HoatDong = chkHoatDong.Checked
            };
        }

        private void btnThemTK_Click(object sender, EventArgs e)
        {
            TaiKhoan tk = DocTaiKhoanTuForm();
            if (ThucHien(() => _tkBus.Them(tk, txtMatKhauMoi.Text), "Đã tạo tài khoản " + tk.TenDangNhap))
                NapTaiKhoan();
        }

        private void btnCapNhatTK_Click(object sender, EventArgs e)
        {
            TaiKhoan tk = DocTaiKhoanTuForm();
            if (ThucHien(() => _tkBus.CapNhat(tk), "Đã cập nhật tài khoản " + tk.TenDangNhap))
                NapTaiKhoan();
        }

        private void btnDatLaiMK_Click(object sender, EventArgs e)
        {
            string u = (txtTenDangNhap.Text ?? "").Trim();
            if (ThucHien(() => _tkBus.DatLaiMatKhau(u, txtMatKhauMoi.Text), "Đã đặt lại mật khẩu cho " + u))
                txtMatKhauMoi.Text = "";
        }

        private void btnXoaTK_Click(object sender, EventArgs e)
        {
            TaiKhoan tk = UcNhanVien_TienIch.DongDangChon(dgvTaiKhoan) as TaiKhoan;
            if (tk == null) return;
            if (!ThongBao.XacNhan("Xóa tài khoản " + tk.TenDangNhap + "?", "Xóa tài khoản", "Xóa", true)) return;
            string hienTai = PhienDangNhap.TaiKhoan != null ? PhienDangNhap.TaiKhoan.TenDangNhap : "";
            if (ThucHien(() => _tkBus.Xoa(tk.TenDangNhap, hienTai), "Đã xóa tài khoản " + tk.TenDangNhap))
                NapTaiKhoan();
        }

        private void NapSaoLuu()
        {
            List<ThongTinSaoLuu> ds = _slBus.LayDanhSach();
            dgvSaoLuu.DataSource = null;
            dgvSaoLuu.DataSource = ds;
            lblTrangThaiSaoLuu.Text = "Có " + ds.Count + " bản sao lưu trong thư mục SaoLuu.";
        }

        private void btnSaoLuu_Click(object sender, EventArgs e)
        {
            string path = "";
            if (ThucHien(() => { path = _slBus.SaoLuu(); }, null))
            {
                ThongBao.ThanhCong("Đã tạo bản sao lưu: " + Path.GetFileName(path));
                NapSaoLuu();
            }
        }

        private void btnPhucHoiChon_Click(object sender, EventArgs e)
        {
            ThongTinSaoLuu sel = UcNhanVien_TienIch.DongDangChon(dgvSaoLuu) as ThongTinSaoLuu;
            if (sel == null)
            {
                ThongBao.CanhBao("Hãy chọn một bản sao lưu trong bảng.");
                return;
            }
            ThucHienPhucHoi(sel.DuongDan);
        }

        private void btnPhucHoiTep_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn file sao lưu dữ liệu (.zip)";
                ofd.Filter = "File nén ZIP (*.zip)|*.zip";
                if (ofd.ShowDialog(FindForm()) != DialogResult.OK) return;
                ThucHienPhucHoi(ofd.FileName);
            }
        }

        private void ThucHienPhucHoi(string zipPath)
        {
            if (!ThongBao.XacNhan("Phục hồi dữ liệu từ " + Path.GetFileName(zipPath) + "? Hệ thống sẽ tự tạo bản sao lưu dự phòng trước khi ghi đè.",
                "Xác nhận phục hồi", "Phục hồi", true)) return;
            if (ThucHien(() => _slBus.PhucHoi(zipPath), "Đã phục hồi toàn bộ 8 file dữ liệu XML."))
                TaiDuLieu();
        }

        private void btnXoaSaoLuu_Click(object sender, EventArgs e)
        {
            ThongTinSaoLuu sel = UcNhanVien_TienIch.DongDangChon(dgvSaoLuu) as ThongTinSaoLuu;
            if (sel == null) return;
            if (!ThongBao.XacNhan("Xóa file sao lưu " + sel.TenFile + "?", "Xóa sao lưu", "Xóa", true)) return;
            if (ThucHien(() => _slBus.Xoa(sel.DuongDan), "Đã xóa bản sao lưu."))
                NapSaoLuu();
        }

        private void btnSinhDuLieuMau_Click(object sender, EventArgs e)
        {
            if (!ThongBao.XacNhan("Tạo lại bộ dữ liệu mẫu Nhà hàng Sen Vàng (8 bộ phận, 4 ca làm, 40 nhân viên, 3 tháng chấm công & lương) và cập nhật CSDL SQL Server?",
                "Sinh lại dữ liệu mẫu", "Tạo lại", true)) return;
            if (ThucHien(() =>
            {
                new DuLieuMauBUS().TaoDuLieuMau(DateTime.Today);
                _xmlBus.KhoiTaoDongBoSqlBanDau(true);
            }, "Đã tái tạo dữ liệu mẫu XML và đồng bộ SQL Server."))
                TaiDuLieu();
        }
    }
}
