namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    partial class UcCaLam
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
            this.tlpNoiDung = new System.Windows.Forms.TableLayoutPanel();
            this.cardBieuDo = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.thanhThoiGian = new QuanLyNhanVienNhaHang.GUI.ManHinh.UcCaLam_ThanhThoiGian();
            this.cardDanhSach = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.dgvCa = new System.Windows.Forms.DataGridView();
            this.colMaCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThoiLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeSo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDinhBien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardChinhSua = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.lblMa = new System.Windows.Forms.Label();
            this.khungMa = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtMa = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.khungTen = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtTen = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.lblBatDau = new System.Windows.Forms.Label();
            this.dtpBatDau = new System.Windows.Forms.DateTimePicker();
            this.lblKetThuc = new System.Windows.Forms.Label();
            this.dtpKetThuc = new System.Windows.Forms.DateTimePicker();
            this.lblHeSo = new System.Windows.Forms.Label();
            this.khungHeSo = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.nudHeSo = new System.Windows.Forms.NumericUpDown();
            this.lblSoNguoi = new System.Windows.Forms.Label();
            this.khungSoNguoi = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.nudSoNguoi = new System.Windows.Forms.NumericUpDown();
            this.lblMau = new System.Windows.Forms.Label();
            this.pnlMau = new System.Windows.Forms.Panel();
            this.lblMaMau = new System.Windows.Forms.Label();
            this.btnChonMau = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.khungMoTa = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtMoTa = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.lblThongTinCa = new QuanLyNhanVienNhaHang.GUI.Controls.BadgeLabel();
            this.btnThemMoi = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnXoa = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnLuu = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.dlgMau = new System.Windows.Forms.ColorDialog();
            this.tlpNoiDung.SuspendLayout();
            this.cardBieuDo.SuspendLayout();
            this.cardDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCa)).BeginInit();
            this.cardChinhSua.SuspendLayout();
            this.khungMa.SuspendLayout();
            this.khungTen.SuspendLayout();
            this.khungHeSo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHeSo)).BeginInit();
            this.khungSoNguoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoNguoi)).BeginInit();
            this.khungMoTa.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpNoiDung
            //
            this.tlpNoiDung.ColumnCount = 2;
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 356F));
            this.tlpNoiDung.Controls.Add(this.cardBieuDo, 0, 0);
            this.tlpNoiDung.Controls.Add(this.cardDanhSach, 0, 1);
            this.tlpNoiDung.Controls.Add(this.cardChinhSua, 1, 0);
            this.tlpNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNoiDung.Location = new System.Drawing.Point(0, 0);
            this.tlpNoiDung.Name = "tlpNoiDung";
            this.tlpNoiDung.RowCount = 2;
            this.tlpNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 236F));
            this.tlpNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNoiDung.SetRowSpan(this.cardChinhSua, 2);
            this.tlpNoiDung.Size = new System.Drawing.Size(1100, 700);
            this.tlpNoiDung.TabIndex = 0;
            //
            // cardBieuDo
            //
            this.cardBieuDo.Controls.Add(this.thanhThoiGian);
            this.cardBieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardBieuDo.Location = new System.Drawing.Point(0, 0);
            this.cardBieuDo.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.cardBieuDo.MoTaTieuDe = "Mốc 0h – 24h · bấm vào một ca để chỉnh sửa";
            this.cardBieuDo.Name = "cardBieuDo";
            this.cardBieuDo.Size = new System.Drawing.Size(744, 220);
            this.cardBieuDo.TabIndex = 0;
            this.cardBieuDo.TieuDe = "Biểu đồ ca trong ngày";
            //
            // thanhThoiGian
            //
            this.thanhThoiGian.Dock = System.Windows.Forms.DockStyle.Fill;
            this.thanhThoiGian.Location = new System.Drawing.Point(16, 56);
            this.thanhThoiGian.Name = "thanhThoiGian";
            this.thanhThoiGian.Size = new System.Drawing.Size(712, 148);
            this.thanhThoiGian.TabIndex = 0;
            this.thanhThoiGian.CaDuocChon += new System.EventHandler(this.thanhThoiGian_CaDuocChon);
            //
            // cardDanhSach
            //
            this.cardDanhSach.Controls.Add(this.dgvCa);
            this.cardDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDanhSach.Location = new System.Drawing.Point(0, 236);
            this.cardDanhSach.Margin = new System.Windows.Forms.Padding(0);
            this.cardDanhSach.Name = "cardDanhSach";
            this.cardDanhSach.Size = new System.Drawing.Size(744, 464);
            this.cardDanhSach.TabIndex = 1;
            this.cardDanhSach.TieuDe = "Danh sách ca làm";
            //
            // dgvCa
            //
            this.dgvCa.AllowUserToAddRows = false;
            this.dgvCa.AllowUserToDeleteRows = false;
            this.dgvCa.AllowUserToResizeRows = false;
            this.dgvCa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCa.BackgroundColor = System.Drawing.Color.White;
            this.dgvCa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCa.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaCa,
            this.colTenCa,
            this.colBatDau,
            this.colKetThuc,
            this.colThoiLuong,
            this.colHeSo,
            this.colDinhBien,
            this.colMau,
            this.colMoTa});
            this.dgvCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCa.Location = new System.Drawing.Point(16, 56);
            this.dgvCa.MultiSelect = false;
            this.dgvCa.Name = "dgvCa";
            this.dgvCa.ReadOnly = true;
            this.dgvCa.RowHeadersVisible = false;
            this.dgvCa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCa.Size = new System.Drawing.Size(712, 392);
            this.dgvCa.TabIndex = 0;
            this.dgvCa.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCa_CellDoubleClick);
            this.dgvCa.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCa_CellFormatting);
            this.dgvCa.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvCa_CellPainting);
            this.dgvCa.SelectionChanged += new System.EventHandler(this.dgvCa_SelectionChanged);
            this.dgvCa.SizeChanged += new System.EventHandler(this.dgvCa_SizeChanged);
            this.dgvCa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvCa_KeyDown);
            //
            // colMaCa
            //
            this.colMaCa.DataPropertyName = "MaCa";
            this.colMaCa.FillWeight = 66F;
            this.colMaCa.HeaderText = "Mã";
            this.colMaCa.MinimumWidth = 70;
            this.colMaCa.Name = "colMaCa";
            this.colMaCa.ReadOnly = true;
            //
            // colTenCa
            //
            this.colTenCa.DataPropertyName = "TenCa";
            this.colTenCa.FillWeight = 120F;
            this.colTenCa.HeaderText = "Tên ca";
            this.colTenCa.MinimumWidth = 110;
            this.colTenCa.Name = "colTenCa";
            this.colTenCa.ReadOnly = true;
            //
            // colBatDau
            //
            this.colBatDau.DataPropertyName = "GioBatDau";
            this.colBatDau.FillWeight = 80F;
            this.colBatDau.HeaderText = "Bắt đầu";
            this.colBatDau.MinimumWidth = 80;
            this.colBatDau.Name = "colBatDau";
            this.colBatDau.ReadOnly = true;
            //
            // colKetThuc
            //
            this.colKetThuc.DataPropertyName = "GioKetThuc";
            this.colKetThuc.FillWeight = 80F;
            this.colKetThuc.HeaderText = "Kết thúc";
            this.colKetThuc.MinimumWidth = 80;
            this.colKetThuc.Name = "colKetThuc";
            this.colKetThuc.ReadOnly = true;
            //
            // colThoiLuong
            //
            this.colThoiLuong.DataPropertyName = "ThoiLuongGio";
            this.colThoiLuong.FillWeight = 96F;
            this.colThoiLuong.HeaderText = "Thời lượng";
            this.colThoiLuong.MinimumWidth = 96;
            this.colThoiLuong.Name = "colThoiLuong";
            this.colThoiLuong.ReadOnly = true;
            //
            // colHeSo
            //
            this.colHeSo.DataPropertyName = "HeSoLuong";
            this.colHeSo.FillWeight = 64F;
            this.colHeSo.HeaderText = "Hệ số";
            this.colHeSo.MinimumWidth = 64;
            this.colHeSo.Name = "colHeSo";
            this.colHeSo.ReadOnly = true;
            //
            // colDinhBien
            //
            this.colDinhBien.DataPropertyName = "SoNguoiToiDa";
            this.colDinhBien.FillWeight = 90F;
            this.colDinhBien.HeaderText = "Định biên";
            this.colDinhBien.MinimumWidth = 90;
            this.colDinhBien.Name = "colDinhBien";
            this.colDinhBien.ReadOnly = true;
            //
            // colMau
            //
            this.colMau.DataPropertyName = "MauHienThi";
            this.colMau.FillWeight = 100F;
            this.colMau.HeaderText = "Màu";
            this.colMau.MinimumWidth = 60;
            this.colMau.Name = "colMau";
            this.colMau.ReadOnly = true;
            //
            // colMoTa
            //
            this.colMoTa.DataPropertyName = "MoTa";
            this.colMoTa.FillWeight = 170F;
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.MinimumWidth = 120;
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.ReadOnly = true;
            //
            // cardChinhSua
            //
            this.cardChinhSua.ChieuCaoTieuDe = 48;
            this.cardChinhSua.Controls.Add(this.lblMa);
            this.cardChinhSua.Controls.Add(this.khungMa);
            this.cardChinhSua.Controls.Add(this.lblTen);
            this.cardChinhSua.Controls.Add(this.khungTen);
            this.cardChinhSua.Controls.Add(this.lblBatDau);
            this.cardChinhSua.Controls.Add(this.dtpBatDau);
            this.cardChinhSua.Controls.Add(this.lblKetThuc);
            this.cardChinhSua.Controls.Add(this.dtpKetThuc);
            this.cardChinhSua.Controls.Add(this.lblHeSo);
            this.cardChinhSua.Controls.Add(this.khungHeSo);
            this.cardChinhSua.Controls.Add(this.lblSoNguoi);
            this.cardChinhSua.Controls.Add(this.khungSoNguoi);
            this.cardChinhSua.Controls.Add(this.lblMau);
            this.cardChinhSua.Controls.Add(this.pnlMau);
            this.cardChinhSua.Controls.Add(this.lblMaMau);
            this.cardChinhSua.Controls.Add(this.btnChonMau);
            this.cardChinhSua.Controls.Add(this.lblMoTa);
            this.cardChinhSua.Controls.Add(this.khungMoTa);
            this.cardChinhSua.Controls.Add(this.lblThongTinCa);
            this.cardChinhSua.Controls.Add(this.btnThemMoi);
            this.cardChinhSua.Controls.Add(this.btnXoa);
            this.cardChinhSua.Controls.Add(this.btnLuu);
            this.cardChinhSua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardChinhSua.Location = new System.Drawing.Point(760, 0);
            this.cardChinhSua.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.cardChinhSua.Name = "cardChinhSua";
            this.cardChinhSua.Size = new System.Drawing.Size(340, 700);
            this.cardChinhSua.TabIndex = 2;
            this.cardChinhSua.TieuDe = "Thông tin ca làm";
            //
            // lblMa
            //
            this.lblMa.AutoSize = true;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMa.Location = new System.Drawing.Point(15, 58);
            this.lblMa.Name = "lblMa";
            this.lblMa.TabIndex = 20;
            this.lblMa.Text = "Mã ca";
            //
            // khungMa
            //
            this.khungMa.Controls.Add(this.txtMa);
            this.khungMa.Location = new System.Drawing.Point(16, 80);
            this.khungMa.Name = "khungMa";
            this.khungMa.Size = new System.Drawing.Size(88, 34);
            this.khungMa.TabIndex = 11;
            //
            // txtMa
            //
            this.txtMa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMa.BackColor = System.Drawing.Color.White;
            this.txtMa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtMa.Location = new System.Drawing.Point(10, 8);
            this.txtMa.Name = "txtMa";
            this.txtMa.ReadOnly = true;
            this.txtMa.Size = new System.Drawing.Size(68, 18);
            this.txtMa.TabIndex = 0;
            this.txtMa.TabStop = false;
            //
            // lblTen
            //
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTen.Location = new System.Drawing.Point(115, 58);
            this.lblTen.Name = "lblTen";
            this.lblTen.TabIndex = 21;
            this.lblTen.Text = "Tên ca *";
            //
            // khungTen
            //
            this.khungTen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.khungTen.Controls.Add(this.txtTen);
            this.khungTen.Location = new System.Drawing.Point(116, 80);
            this.khungTen.Name = "khungTen";
            this.khungTen.Size = new System.Drawing.Size(208, 34);
            this.khungTen.TabIndex = 0;
            //
            // txtTen
            //
            this.txtTen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTen.BackColor = System.Drawing.Color.White;
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTen.GoiY = "Ví dụ: Ca sáng";
            this.txtTen.Location = new System.Drawing.Point(12, 8);
            this.txtTen.MaxLength = 50;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(184, 18);
            this.txtTen.TabIndex = 0;
            this.txtTen.TextChanged += new System.EventHandler(this.txtTen_TextChanged);
            this.txtTen.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTen_KeyDown);
            //
            // lblBatDau
            //
            this.lblBatDau.AutoSize = true;
            this.lblBatDau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBatDau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblBatDau.Location = new System.Drawing.Point(15, 126);
            this.lblBatDau.Name = "lblBatDau";
            this.lblBatDau.TabIndex = 22;
            this.lblBatDau.Text = "Giờ bắt đầu";
            //
            // dtpBatDau
            //
            this.dtpBatDau.CustomFormat = "HH:mm";
            this.dtpBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBatDau.Location = new System.Drawing.Point(16, 152);
            this.dtpBatDau.Name = "dtpBatDau";
            this.dtpBatDau.ShowUpDown = true;
            this.dtpBatDau.Size = new System.Drawing.Size(148, 25);
            this.dtpBatDau.TabIndex = 1;
            this.dtpBatDau.ValueChanged += new System.EventHandler(this.Gio_ValueChanged);
            //
            // lblKetThuc
            //
            this.lblKetThuc.AutoSize = true;
            this.lblKetThuc.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKetThuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblKetThuc.Location = new System.Drawing.Point(175, 126);
            this.lblKetThuc.Name = "lblKetThuc";
            this.lblKetThuc.TabIndex = 23;
            this.lblKetThuc.Text = "Giờ kết thúc";
            //
            // dtpKetThuc
            //
            this.dtpKetThuc.CustomFormat = "HH:mm";
            this.dtpKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpKetThuc.Location = new System.Drawing.Point(176, 152);
            this.dtpKetThuc.Name = "dtpKetThuc";
            this.dtpKetThuc.ShowUpDown = true;
            this.dtpKetThuc.Size = new System.Drawing.Size(148, 25);
            this.dtpKetThuc.TabIndex = 2;
            this.dtpKetThuc.ValueChanged += new System.EventHandler(this.Gio_ValueChanged);
            //
            // lblHeSo
            //
            this.lblHeSo.AutoSize = true;
            this.lblHeSo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeSo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblHeSo.Location = new System.Drawing.Point(15, 194);
            this.lblHeSo.Name = "lblHeSo";
            this.lblHeSo.TabIndex = 24;
            this.lblHeSo.Text = "Hệ số lương";
            //
            // khungHeSo
            //
            this.khungHeSo.Controls.Add(this.nudHeSo);
            this.khungHeSo.Location = new System.Drawing.Point(16, 216);
            this.khungHeSo.Name = "khungHeSo";
            this.khungHeSo.Size = new System.Drawing.Size(148, 34);
            this.khungHeSo.TabIndex = 3;
            //
            // nudHeSo
            //
            this.nudHeSo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudHeSo.BackColor = System.Drawing.Color.White;
            this.nudHeSo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nudHeSo.DecimalPlaces = 2;
            this.nudHeSo.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.nudHeSo.Location = new System.Drawing.Point(10, 6);
            this.nudHeSo.Maximum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nudHeSo.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudHeSo.Name = "nudHeSo";
            this.nudHeSo.Size = new System.Drawing.Size(130, 21);
            this.nudHeSo.TabIndex = 0;
            this.nudHeSo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudHeSo.ValueChanged += new System.EventHandler(this.Gio_ValueChanged);
            //
            // lblSoNguoi
            //
            this.lblSoNguoi.AutoSize = true;
            this.lblSoNguoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoNguoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSoNguoi.Location = new System.Drawing.Point(175, 194);
            this.lblSoNguoi.Name = "lblSoNguoi";
            this.lblSoNguoi.TabIndex = 25;
            this.lblSoNguoi.Text = "Số người tối đa";
            //
            // khungSoNguoi
            //
            this.khungSoNguoi.Controls.Add(this.nudSoNguoi);
            this.khungSoNguoi.Location = new System.Drawing.Point(176, 216);
            this.khungSoNguoi.Name = "khungSoNguoi";
            this.khungSoNguoi.Size = new System.Drawing.Size(148, 34);
            this.khungSoNguoi.TabIndex = 4;
            //
            // nudSoNguoi
            //
            this.nudSoNguoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudSoNguoi.BackColor = System.Drawing.Color.White;
            this.nudSoNguoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nudSoNguoi.Location = new System.Drawing.Point(10, 6);
            this.nudSoNguoi.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudSoNguoi.Name = "nudSoNguoi";
            this.nudSoNguoi.Size = new System.Drawing.Size(130, 21);
            this.nudSoNguoi.TabIndex = 0;
            this.nudSoNguoi.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            //
            // lblMau
            //
            this.lblMau.AutoSize = true;
            this.lblMau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMau.Location = new System.Drawing.Point(15, 262);
            this.lblMau.Name = "lblMau";
            this.lblMau.TabIndex = 26;
            this.lblMau.Text = "Màu hiển thị";
            //
            // pnlMau
            //
            this.pnlMau.BackColor = System.Drawing.Color.White;
            this.pnlMau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlMau.Location = new System.Drawing.Point(16, 284);
            this.pnlMau.Name = "pnlMau";
            this.pnlMau.Size = new System.Drawing.Size(34, 34);
            this.pnlMau.TabIndex = 27;
            this.pnlMau.Click += new System.EventHandler(this.pnlMau_Click);
            this.pnlMau.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlMau_Paint);
            //
            // lblMaMau
            //
            this.lblMaMau.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaMau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblMaMau.Location = new System.Drawing.Point(58, 284);
            this.lblMaMau.Name = "lblMaMau";
            this.lblMaMau.Size = new System.Drawing.Size(100, 34);
            this.lblMaMau.TabIndex = 28;
            this.lblMaMau.Text = "#2563EB";
            this.lblMaMau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnChonMau
            //
            this.btnChonMau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChonMau.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnChonMau.Location = new System.Drawing.Point(204, 284);
            this.btnChonMau.Name = "btnChonMau";
            this.btnChonMau.Size = new System.Drawing.Size(120, 34);
            this.btnChonMau.TabIndex = 5;
            this.btnChonMau.Text = "Chọn màu…";
            this.btnChonMau.Click += new System.EventHandler(this.btnChonMau_Click);
            //
            // lblMoTa
            //
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMoTa.Location = new System.Drawing.Point(15, 330);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 29;
            this.lblMoTa.Text = "Mô tả";
            //
            // khungMoTa
            //
            this.khungMoTa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.khungMoTa.Controls.Add(this.txtMoTa);
            this.khungMoTa.Location = new System.Drawing.Point(16, 352);
            this.khungMoTa.Name = "khungMoTa";
            this.khungMoTa.Size = new System.Drawing.Size(308, 64);
            this.khungMoTa.TabIndex = 6;
            //
            // txtMoTa
            //
            this.txtMoTa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMoTa.BackColor = System.Drawing.Color.White;
            this.txtMoTa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMoTa.GoiY = "Công việc chính của ca, lưu ý giao ca…";
            this.txtMoTa.Location = new System.Drawing.Point(12, 8);
            this.txtMoTa.MaxLength = 300;
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(284, 48);
            this.txtMoTa.TabIndex = 0;
            //
            // lblThongTinCa
            //
            this.lblThongTinCa.Location = new System.Drawing.Point(16, 428);
            this.lblThongTinCa.Name = "lblThongTinCa";
            this.lblThongTinCa.Size = new System.Drawing.Size(240, 28);
            this.lblThongTinCa.TabIndex = 30;
            this.lblThongTinCa.Text = "Ca trong ngày · 8 giờ";
            //
            // btnThemMoi
            //
            this.btnThemMoi.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnThemMoi.Location = new System.Drawing.Point(16, 472);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(110, 38);
            this.btnThemMoi.TabIndex = 8;
            this.btnThemMoi.Text = "Thêm mới";
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            //
            // btnXoa
            //
            this.btnXoa.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Nguy;
            this.btnXoa.Location = new System.Drawing.Point(134, 472);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(76, 38);
            this.btnXoa.TabIndex = 9;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnLuu
            //
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.ChinhPrimary;
            this.btnLuu.Location = new System.Drawing.Point(226, 472);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(98, 38);
            this.btnLuu.TabIndex = 7;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // dlgMau
            //
            this.dlgMau.AnyColor = true;
            this.dlgMau.FullOpen = true;
            //
            // UcCaLam
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tlpNoiDung);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UcCaLam";
            this.Size = new System.Drawing.Size(1100, 700);
            this.SizeChanged += new System.EventHandler(this.UcCaLam_SizeChanged);
            this.tlpNoiDung.ResumeLayout(false);
            this.cardBieuDo.ResumeLayout(false);
            this.cardDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCa)).EndInit();
            this.cardChinhSua.ResumeLayout(false);
            this.cardChinhSua.PerformLayout();
            this.khungMa.ResumeLayout(false);
            this.khungMa.PerformLayout();
            this.khungTen.ResumeLayout(false);
            this.khungTen.PerformLayout();
            this.khungHeSo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudHeSo)).EndInit();
            this.khungSoNguoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudSoNguoi)).EndInit();
            this.khungMoTa.ResumeLayout(false);
            this.khungMoTa.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpNoiDung;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardBieuDo;
        private QuanLyNhanVienNhaHang.GUI.ManHinh.UcCaLam_ThanhThoiGian thanhThoiGian;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardDanhSach;
        private System.Windows.Forms.DataGridView dgvCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKetThuc;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThoiLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeSo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDinhBien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardChinhSua;
        private System.Windows.Forms.Label lblMa;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungMa;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtMa;
        private System.Windows.Forms.Label lblTen;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungTen;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtTen;
        private System.Windows.Forms.Label lblBatDau;
        private System.Windows.Forms.DateTimePicker dtpBatDau;
        private System.Windows.Forms.Label lblKetThuc;
        private System.Windows.Forms.DateTimePicker dtpKetThuc;
        private System.Windows.Forms.Label lblHeSo;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungHeSo;
        private System.Windows.Forms.NumericUpDown nudHeSo;
        private System.Windows.Forms.Label lblSoNguoi;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungSoNguoi;
        private System.Windows.Forms.NumericUpDown nudSoNguoi;
        private System.Windows.Forms.Label lblMau;
        private System.Windows.Forms.Panel pnlMau;
        private System.Windows.Forms.Label lblMaMau;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnChonMau;
        private System.Windows.Forms.Label lblMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.BadgeLabel lblThongTinCa;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnThemMoi;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnXoa;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnLuu;
        private System.Windows.Forms.ColorDialog dlgMau;
    }
}
