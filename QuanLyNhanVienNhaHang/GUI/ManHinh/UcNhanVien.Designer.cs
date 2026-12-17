namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    partial class UcNhanVien
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cardCongCu = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.flpLoc = new System.Windows.Forms.FlowLayoutPanel();
            this.khungTimKiem = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtTimKiem = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.cboBoPhan = new QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_ComboBox();
            this.cboTrangThai = new QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_ComboBox();
            this.cboLoaiHinh = new QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_ComboBox();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnThem = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnSua = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnXoa = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnDanhSach = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnXuatExcel = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnXuatXml = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnLamMoi = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.tlpNoiDung = new System.Windows.Forms.TableLayoutPanel();
            this.cardDanhSach = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.colMaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDienThoai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBoPhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaiHinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMucLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayVaoLam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTongSo = new System.Windows.Forms.Label();
            this.cardChiTiet = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.pnlCuonChiTiet = new System.Windows.Forms.Panel();
            this.bangThongTin = new QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_BangThongTin();
            this.pnlHoSo = new System.Windows.Forms.Panel();
            this.avatar = new QuanLyNhanVienNhaHang.GUI.Controls.AvatarBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblChucVu = new System.Windows.Forms.Label();
            this.badgeTrangThai = new QuanLyNhanVienNhaHang.GUI.Controls.BadgeLabel();
            this.lblChonNhanVien = new System.Windows.Forms.Label();
            this.tmrTimKiem = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.cardCongCu.SuspendLayout();
            this.flpLoc.SuspendLayout();
            this.khungTimKiem.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.tlpNoiDung.SuspendLayout();
            this.cardDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.cardChiTiet.SuspendLayout();
            this.pnlCuonChiTiet.SuspendLayout();
            this.pnlHoSo.SuspendLayout();
            this.SuspendLayout();
            //
            // cardCongCu
            //
            this.cardCongCu.Controls.Add(this.flpLoc);
            this.cardCongCu.Controls.Add(this.flpNut);
            this.cardCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardCongCu.Location = new System.Drawing.Point(0, 0);
            this.cardCongCu.Name = "cardCongCu";
            this.cardCongCu.Padding = new System.Windows.Forms.Padding(16);
            this.cardCongCu.Size = new System.Drawing.Size(1100, 68);
            this.cardCongCu.TabIndex = 0;
            this.cardCongCu.SizeChanged += new System.EventHandler(this.cardCongCu_SizeChanged);
            //
            // flpLoc
            //
            this.flpLoc.BackColor = System.Drawing.Color.White;
            this.flpLoc.Controls.Add(this.khungTimKiem);
            this.flpLoc.Controls.Add(this.cboBoPhan);
            this.flpLoc.Controls.Add(this.cboTrangThai);
            this.flpLoc.Controls.Add(this.cboLoaiHinh);
            this.flpLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpLoc.Location = new System.Drawing.Point(16, 16);
            this.flpLoc.Margin = new System.Windows.Forms.Padding(0);
            this.flpLoc.Name = "flpLoc";
            this.flpLoc.Size = new System.Drawing.Size(358, 36);
            this.flpLoc.TabIndex = 0;
            this.flpLoc.WrapContents = false;
            //
            // khungTimKiem
            //
            this.khungTimKiem.Controls.Add(this.txtTimKiem);
            this.khungTimKiem.Location = new System.Drawing.Point(0, 0);
            this.khungTimKiem.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.khungTimKiem.Name = "khungTimKiem";
            this.khungTimKiem.Size = new System.Drawing.Size(300, 36);
            this.khungTimKiem.TabIndex = 0;
            //
            // txtTimKiem
            //
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTimKiem.GoiY = "Tìm theo mã, họ tên, SĐT, CCCD…";
            this.txtTimKiem.Location = new System.Drawing.Point(38, 9);
            this.txtTimKiem.MaxLength = 100;
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(250, 18);
            this.txtTimKiem.TabIndex = 0;
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);
            //
            // cboBoPhan
            //
            this.cboBoPhan.ItemHeight = 30;
            this.cboBoPhan.Location = new System.Drawing.Point(308, 0);
            this.cboBoPhan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cboBoPhan.Name = "cboBoPhan";
            this.cboBoPhan.Size = new System.Drawing.Size(190, 36);
            this.cboBoPhan.TabIndex = 1;
            this.toolTip.SetToolTip(this.cboBoPhan, "Lọc theo bộ phận");
            this.cboBoPhan.SelectedIndexChanged += new System.EventHandler(this.BoLoc_SelectedIndexChanged);
            //
            // cboTrangThai
            //
            this.cboTrangThai.ItemHeight = 30;
            this.cboTrangThai.Location = new System.Drawing.Point(506, 0);
            this.cboTrangThai.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(176, 36);
            this.cboTrangThai.TabIndex = 2;
            this.toolTip.SetToolTip(this.cboTrangThai, "Lọc theo trạng thái làm việc");
            this.cboTrangThai.SelectedIndexChanged += new System.EventHandler(this.BoLoc_SelectedIndexChanged);
            //
            // cboLoaiHinh
            //
            this.cboLoaiHinh.ItemHeight = 30;
            this.cboLoaiHinh.Location = new System.Drawing.Point(690, 0);
            this.cboLoaiHinh.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.cboLoaiHinh.Name = "cboLoaiHinh";
            this.cboLoaiHinh.Size = new System.Drawing.Size(170, 36);
            this.cboLoaiHinh.TabIndex = 3;
            this.toolTip.SetToolTip(this.cboLoaiHinh, "Lọc theo loại hình làm việc");
            this.cboLoaiHinh.SelectedIndexChanged += new System.EventHandler(this.BoLoc_SelectedIndexChanged);
            //
            // flpNut
            //
            this.flpNut.AutoSize = true;
            this.flpNut.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpNut.BackColor = System.Drawing.Color.White;
            this.flpNut.Controls.Add(this.btnThem);
            this.flpNut.Controls.Add(this.btnSua);
            this.flpNut.Controls.Add(this.btnXoa);
            this.flpNut.Controls.Add(this.btnDanhSach);
            this.flpNut.Controls.Add(this.btnXuatExcel);
            this.flpNut.Controls.Add(this.btnXuatXml);
            this.flpNut.Controls.Add(this.btnLamMoi);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpNut.Location = new System.Drawing.Point(374, 16);
            this.flpNut.Margin = new System.Windows.Forms.Padding(0);
            this.flpNut.Name = "flpNut";
            this.flpNut.Size = new System.Drawing.Size(710, 36);
            this.flpNut.TabIndex = 1;
            this.flpNut.WrapContents = false;
            //
            // btnThem
            //
            this.btnThem.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.ChinhPrimary;
            this.btnThem.Location = new System.Drawing.Point(0, 0);
            this.btnThem.Margin = new System.Windows.Forms.Padding(0);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(156, 36);
            this.btnThem.TabIndex = 0;
            this.btnThem.Text = "Thêm nhân viên";
            this.toolTip.SetToolTip(this.btnThem, "Thêm nhân viên mới (Ctrl+N)");
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnSua
            //
            this.btnSua.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnSua.Location = new System.Drawing.Point(164, 0);
            this.btnSua.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(84, 36);
            this.btnSua.TabIndex = 1;
            this.btnSua.Text = "Sửa";
            this.toolTip.SetToolTip(this.btnSua, "Sửa hồ sơ nhân viên đang chọn (Enter)");
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnXoa.Location = new System.Drawing.Point(256, 0);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(84, 36);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xóa";
            this.toolTip.SetToolTip(this.btnXoa, "Xóa nhân viên đang chọn (Delete)");
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnDanhSach
            //
            this.btnDanhSach.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnDanhSach.Location = new System.Drawing.Point(348, 0);
            this.btnDanhSach.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnDanhSach.Name = "btnDanhSach";
            this.btnDanhSach.Size = new System.Drawing.Size(116, 36);
            this.btnDanhSach.TabIndex = 3;
            this.btnDanhSach.Text = "Danh sách";
            this.toolTip.SetToolTip(this.btnDanhSach, "Xem và in danh sách nhân viên (theo bộ phận đang lọc)");
            this.btnDanhSach.Click += new System.EventHandler(this.btnDanhSach_Click);
            //
            // btnXuatExcel
            //
            this.btnXuatExcel.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnXuatExcel.Location = new System.Drawing.Point(472, 0);
            this.btnXuatExcel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(122, 36);
            this.btnXuatExcel.TabIndex = 4;
            this.btnXuatExcel.Text = "Xuất Excel";
            this.toolTip.SetToolTip(this.btnXuatExcel, "Xuất danh sách nhân viên ra file Excel");
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            //
            // btnXuatXml
            //
            this.btnXuatXml.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnXuatXml.Location = new System.Drawing.Point(598, 0);
            this.btnXuatXml.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXuatXml.Name = "btnXuatXml";
            this.btnXuatXml.Size = new System.Drawing.Size(112, 36);
            this.btnXuatXml.TabIndex = 5;
            this.btnXuatXml.Text = "Xuất XML";
            this.toolTip.SetToolTip(this.btnXuatXml, "Xuất danh sách nhân viên đang lọc ra file XML (LINQ to XML)");
            this.btnXuatXml.Click += new System.EventHandler(this.btnXuatXml_Click);
            //
            // btnLamMoi
            //
            this.btnLamMoi.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnLamMoi.Location = new System.Drawing.Point(718, 0);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(108, 36);
            this.btnLamMoi.TabIndex = 6;
            this.btnLamMoi.Text = "Làm mới";
            this.toolTip.SetToolTip(this.btnLamMoi, "Tải lại dữ liệu (F5)");
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            //
            // tlpNoiDung
            //
            this.tlpNoiDung.ColumnCount = 2;
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 356F));
            this.tlpNoiDung.Controls.Add(this.cardDanhSach, 0, 0);
            this.tlpNoiDung.Controls.Add(this.cardChiTiet, 1, 0);
            this.tlpNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNoiDung.Location = new System.Drawing.Point(0, 68);
            this.tlpNoiDung.Name = "tlpNoiDung";
            this.tlpNoiDung.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.tlpNoiDung.RowCount = 1;
            this.tlpNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNoiDung.Size = new System.Drawing.Size(1100, 632);
            this.tlpNoiDung.TabIndex = 1;
            //
            // cardDanhSach
            //
            this.cardDanhSach.Controls.Add(this.dgvNhanVien);
            this.cardDanhSach.Controls.Add(this.lblTongSo);
            this.cardDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDanhSach.Location = new System.Drawing.Point(0, 16);
            this.cardDanhSach.Margin = new System.Windows.Forms.Padding(0);
            this.cardDanhSach.Name = "cardDanhSach";
            this.cardDanhSach.Size = new System.Drawing.Size(744, 616);
            this.cardDanhSach.TabIndex = 0;
            this.cardDanhSach.TieuDe = "Danh sách nhân viên";
            //
            // dgvNhanVien
            //
            this.dgvNhanVien.AllowUserToAddRows = false;
            this.dgvNhanVien.AllowUserToDeleteRows = false;
            this.dgvNhanVien.AllowUserToResizeRows = false;
            this.dgvNhanVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhanVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvNhanVien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvNhanVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaNV,
            this.colHoTen,
            this.colGioiTinh,
            this.colNgaySinh,
            this.colDienThoai,
            this.colBoPhan,
            this.colChucVu,
            this.colLoaiHinh,
            this.colMucLuong,
            this.colNgayVaoLam,
            this.colTrangThai});
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNhanVien.Location = new System.Drawing.Point(16, 56);
            this.dgvNhanVien.MultiSelect = false;
            this.dgvNhanVien.Name = "dgvNhanVien";
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.RowHeadersVisible = false;
            this.dgvNhanVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNhanVien.Size = new System.Drawing.Size(712, 510);
            this.dgvNhanVien.TabIndex = 0;
            this.dgvNhanVien.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhanVien_CellDoubleClick);
            this.dgvNhanVien.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvNhanVien_CellPainting);
            this.dgvNhanVien.SelectionChanged += new System.EventHandler(this.dgvNhanVien_SelectionChanged);
            this.dgvNhanVien.SizeChanged += new System.EventHandler(this.dgvNhanVien_SizeChanged);
            this.dgvNhanVien.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvNhanVien_KeyDown);
            //
            // colMaNV
            //
            this.colMaNV.DataPropertyName = "MaNV";
            this.colMaNV.FillWeight = 88F;
            this.colMaNV.HeaderText = "Mã NV";
            this.colMaNV.MinimumWidth = 70;
            this.colMaNV.Name = "colMaNV";
            this.colMaNV.ReadOnly = true;
            //
            // colHoTen
            //
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 175F;
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.MinimumWidth = 140;
            this.colHoTen.Name = "colHoTen";
            this.colHoTen.ReadOnly = true;
            //
            // colGioiTinh
            //
            this.colGioiTinh.DataPropertyName = "TenGioiTinh";
            this.colGioiTinh.FillWeight = 70F;
            this.colGioiTinh.HeaderText = "Giới tính";
            this.colGioiTinh.MinimumWidth = 74;
            this.colGioiTinh.Name = "colGioiTinh";
            this.colGioiTinh.ReadOnly = true;
            //
            // colNgaySinh
            //
            this.colNgaySinh.DataPropertyName = "NgaySinh";
            this.colNgaySinh.FillWeight = 90F;
            this.colNgaySinh.HeaderText = "Ngày sinh";
            this.colNgaySinh.MinimumWidth = 92;
            this.colNgaySinh.Name = "colNgaySinh";
            this.colNgaySinh.ReadOnly = true;
            //
            // colDienThoai
            //
            this.colDienThoai.DataPropertyName = "SoDienThoai";
            this.colDienThoai.FillWeight = 96F;
            this.colDienThoai.HeaderText = "Điện thoại";
            this.colDienThoai.MinimumWidth = 98;
            this.colDienThoai.Name = "colDienThoai";
            this.colDienThoai.ReadOnly = true;
            //
            // colBoPhan
            //
            this.colBoPhan.DataPropertyName = "TenBoPhan";
            this.colBoPhan.FillWeight = 96F;
            this.colBoPhan.HeaderText = "Bộ phận";
            this.colBoPhan.MinimumWidth = 80;
            this.colBoPhan.Name = "colBoPhan";
            this.colBoPhan.ReadOnly = true;
            //
            // colChucVu
            //
            this.colChucVu.DataPropertyName = "ChucVu";
            this.colChucVu.FillWeight = 140F;
            this.colChucVu.HeaderText = "Chức vụ";
            this.colChucVu.MinimumWidth = 115;
            this.colChucVu.Name = "colChucVu";
            this.colChucVu.ReadOnly = true;
            //
            // colLoaiHinh
            //
            this.colLoaiHinh.DataPropertyName = "TenLoaiHinh";
            this.colLoaiHinh.FillWeight = 104F;
            this.colLoaiHinh.HeaderText = "Loại hình";
            this.colLoaiHinh.MinimumWidth = 110;
            this.colLoaiHinh.Name = "colLoaiHinh";
            this.colLoaiHinh.ReadOnly = true;
            //
            // colMucLuong
            //
            this.colMucLuong.DataPropertyName = "MucLuongHienThi";
            this.colMucLuong.FillWeight = 116F;
            this.colMucLuong.HeaderText = "Mức lương";
            this.colMucLuong.MinimumWidth = 120;
            this.colMucLuong.Name = "colMucLuong";
            this.colMucLuong.ReadOnly = true;
            //
            // colNgayVaoLam
            //
            this.colNgayVaoLam.DataPropertyName = "NgayVaoLam";
            this.colNgayVaoLam.FillWeight = 104F;
            this.colNgayVaoLam.HeaderText = "Ngày vào làm";
            this.colNgayVaoLam.MinimumWidth = 110;
            this.colNgayVaoLam.Name = "colNgayVaoLam";
            this.colNgayVaoLam.ReadOnly = true;
            //
            // colTrangThai
            //
            this.colTrangThai.DataPropertyName = "TenTrangThai";
            this.colTrangThai.FillWeight = 110F;
            this.colTrangThai.HeaderText = "Trạng thái";
            this.colTrangThai.MinimumWidth = 116;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            //
            // lblTongSo
            //
            this.lblTongSo.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTongSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTongSo.Location = new System.Drawing.Point(16, 566);
            this.lblTongSo.Name = "lblTongSo";
            this.lblTongSo.Size = new System.Drawing.Size(712, 34);
            this.lblTongSo.TabIndex = 1;
            this.lblTongSo.Text = "Hiển thị 0/0 nhân viên";
            this.lblTongSo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cardChiTiet
            //
            this.cardChiTiet.Controls.Add(this.pnlCuonChiTiet);
            this.cardChiTiet.Controls.Add(this.lblChonNhanVien);
            this.cardChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardChiTiet.Location = new System.Drawing.Point(760, 16);
            this.cardChiTiet.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.cardChiTiet.Name = "cardChiTiet";
            this.cardChiTiet.Size = new System.Drawing.Size(340, 616);
            this.cardChiTiet.TabIndex = 1;
            this.cardChiTiet.TieuDe = "Hồ sơ nhân viên";
            //
            // pnlCuonChiTiet
            //
            this.pnlCuonChiTiet.AutoScroll = true;
            this.pnlCuonChiTiet.BackColor = System.Drawing.Color.White;
            this.pnlCuonChiTiet.Controls.Add(this.bangThongTin);
            this.pnlCuonChiTiet.Controls.Add(this.pnlHoSo);
            this.pnlCuonChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCuonChiTiet.Location = new System.Drawing.Point(16, 56);
            this.pnlCuonChiTiet.Name = "pnlCuonChiTiet";
            this.pnlCuonChiTiet.Size = new System.Drawing.Size(308, 544);
            this.pnlCuonChiTiet.TabIndex = 0;
            //
            // bangThongTin
            //
            this.bangThongTin.Dock = System.Windows.Forms.DockStyle.Top;
            this.bangThongTin.Location = new System.Drawing.Point(0, 92);
            this.bangThongTin.Name = "bangThongTin";
            this.bangThongTin.Size = new System.Drawing.Size(308, 420);
            this.bangThongTin.TabIndex = 1;
            //
            // pnlHoSo
            //
            this.pnlHoSo.BackColor = System.Drawing.Color.White;
            this.pnlHoSo.Controls.Add(this.avatar);
            this.pnlHoSo.Controls.Add(this.lblHoTen);
            this.pnlHoSo.Controls.Add(this.lblChucVu);
            this.pnlHoSo.Controls.Add(this.badgeTrangThai);
            this.pnlHoSo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHoSo.Location = new System.Drawing.Point(0, 0);
            this.pnlHoSo.Name = "pnlHoSo";
            this.pnlHoSo.Size = new System.Drawing.Size(308, 92);
            this.pnlHoSo.TabIndex = 0;
            //
            // avatar
            //
            this.avatar.HoTen = "Nhân viên";
            this.avatar.Location = new System.Drawing.Point(0, 6);
            this.avatar.Name = "avatar";
            this.avatar.Size = new System.Drawing.Size(60, 60);
            this.avatar.TabIndex = 0;
            //
            // lblHoTen
            //
            this.lblHoTen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHoTen.AutoEllipsis = true;
            this.lblHoTen.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblHoTen.Location = new System.Drawing.Point(72, 2);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(236, 30);
            this.lblHoTen.TabIndex = 1;
            this.lblHoTen.Text = "Họ tên nhân viên";
            this.lblHoTen.UseMnemonic = false;
            //
            // lblChucVu
            //
            this.lblChucVu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblChucVu.AutoEllipsis = true;
            this.lblChucVu.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChucVu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblChucVu.Location = new System.Drawing.Point(73, 32);
            this.lblChucVu.Name = "lblChucVu";
            this.lblChucVu.Size = new System.Drawing.Size(235, 22);
            this.lblChucVu.TabIndex = 2;
            this.lblChucVu.Text = "Chức vụ · Bộ phận";
            this.lblChucVu.UseMnemonic = false;
            //
            // badgeTrangThai
            //
            this.badgeTrangThai.Location = new System.Drawing.Point(74, 58);
            this.badgeTrangThai.Name = "badgeTrangThai";
            this.badgeTrangThai.Size = new System.Drawing.Size(96, 24);
            this.badgeTrangThai.TabIndex = 3;
            this.badgeTrangThai.Text = "Đang làm";
            //
            // lblChonNhanVien
            //
            this.lblChonNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChonNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblChonNhanVien.Location = new System.Drawing.Point(16, 56);
            this.lblChonNhanVien.Name = "lblChonNhanVien";
            this.lblChonNhanVien.Size = new System.Drawing.Size(308, 544);
            this.lblChonNhanVien.TabIndex = 1;
            this.lblChonNhanVien.Text = "Chọn một nhân viên trong danh sách để xem hồ sơ";
            this.lblChonNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblChonNhanVien.Visible = false;
            //
            // tmrTimKiem
            //
            this.tmrTimKiem.Interval = 300;
            this.tmrTimKiem.Tick += new System.EventHandler(this.tmrTimKiem_Tick);
            //
            // UcNhanVien
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tlpNoiDung);
            this.Controls.Add(this.cardCongCu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UcNhanVien";
            this.Size = new System.Drawing.Size(1100, 700);
            this.SizeChanged += new System.EventHandler(this.UcNhanVien_SizeChanged);
            this.cardCongCu.ResumeLayout(false);
            this.cardCongCu.PerformLayout();
            this.flpLoc.ResumeLayout(false);
            this.khungTimKiem.ResumeLayout(false);
            this.khungTimKiem.PerformLayout();
            this.flpNut.ResumeLayout(false);
            this.tlpNoiDung.ResumeLayout(false);
            this.cardDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.cardChiTiet.ResumeLayout(false);
            this.pnlCuonChiTiet.ResumeLayout(false);
            this.pnlHoSo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardCongCu;
        private System.Windows.Forms.FlowLayoutPanel flpLoc;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungTimKiem;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtTimKiem;
        private QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_ComboBox cboBoPhan;
        private QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_ComboBox cboTrangThai;
        private QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_ComboBox cboLoaiHinh;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnThem;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnSua;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnXoa;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnDanhSach;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnXuatExcel;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnXuatXml;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnLamMoi;
        private System.Windows.Forms.TableLayoutPanel tlpNoiDung;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardDanhSach;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDienThoai;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBoPhan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiHinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMucLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayVaoLam;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
        private System.Windows.Forms.Label lblTongSo;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardChiTiet;
        private System.Windows.Forms.Panel pnlCuonChiTiet;
        private QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_BangThongTin bangThongTin;
        private System.Windows.Forms.Panel pnlHoSo;
        private QuanLyNhanVienNhaHang.GUI.Controls.AvatarBox avatar;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblChucVu;
        private QuanLyNhanVienNhaHang.GUI.Controls.BadgeLabel badgeTrangThai;
        private System.Windows.Forms.Label lblChonNhanVien;
        private System.Windows.Forms.Timer tmrTimKiem;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
