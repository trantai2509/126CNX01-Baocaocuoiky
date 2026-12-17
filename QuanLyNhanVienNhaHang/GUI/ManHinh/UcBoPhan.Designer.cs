namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    partial class UcBoPhan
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
            this.flpThe = new System.Windows.Forms.FlowLayoutPanel();
            this.tlpNoiDung = new System.Windows.Forms.TableLayoutPanel();
            this.cardDanhSach = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.dgvBoPhan = new System.Windows.Forms.DataGridView();
            this.colMaBP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenBoPhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTruongBoPhan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMoTa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardThanhVien = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.dgvThanhVien = new System.Windows.Forms.DataGridView();
            this.colTvMaNV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTvHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTvChucVu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTvTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cardChinhSua = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.lblMa = new System.Windows.Forms.Label();
            this.khungMa = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtMa = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.khungTen = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtTen = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.lblTruong = new System.Windows.Forms.Label();
            this.cboTruong = new QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_ComboBox();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.khungMoTa = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtMoTa = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.btnThemMoi = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnXoa = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnLuu = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.tlpNoiDung.SuspendLayout();
            this.cardDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBoPhan)).BeginInit();
            this.cardThanhVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThanhVien)).BeginInit();
            this.cardChinhSua.SuspendLayout();
            this.khungMa.SuspendLayout();
            this.khungTen.SuspendLayout();
            this.khungMoTa.SuspendLayout();
            this.SuspendLayout();
            //
            // flpThe
            //
            this.flpThe.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpThe.Location = new System.Drawing.Point(0, 0);
            this.flpThe.Margin = new System.Windows.Forms.Padding(0);
            this.flpThe.Name = "flpThe";
            this.flpThe.Size = new System.Drawing.Size(1100, 92);
            this.flpThe.TabIndex = 0;
            this.flpThe.SizeChanged += new System.EventHandler(this.flpThe_SizeChanged);
            //
            // tlpNoiDung
            //
            this.tlpNoiDung.ColumnCount = 3;
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpNoiDung.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 336F));
            this.tlpNoiDung.Controls.Add(this.cardDanhSach, 0, 0);
            this.tlpNoiDung.Controls.Add(this.cardThanhVien, 1, 0);
            this.tlpNoiDung.Controls.Add(this.cardChinhSua, 2, 0);
            this.tlpNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpNoiDung.Location = new System.Drawing.Point(0, 92);
            this.tlpNoiDung.Name = "tlpNoiDung";
            this.tlpNoiDung.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this.tlpNoiDung.RowCount = 1;
            this.tlpNoiDung.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpNoiDung.Size = new System.Drawing.Size(1100, 608);
            this.tlpNoiDung.TabIndex = 1;
            //
            // cardDanhSach
            //
            this.cardDanhSach.Controls.Add(this.dgvBoPhan);
            this.cardDanhSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDanhSach.Location = new System.Drawing.Point(0, 16);
            this.cardDanhSach.Margin = new System.Windows.Forms.Padding(0);
            this.cardDanhSach.Name = "cardDanhSach";
            this.cardDanhSach.Size = new System.Drawing.Size(366, 592);
            this.cardDanhSach.TabIndex = 0;
            this.cardDanhSach.TieuDe = "Danh sách bộ phận";
            //
            // dgvBoPhan
            //
            this.dgvBoPhan.AllowUserToAddRows = false;
            this.dgvBoPhan.AllowUserToDeleteRows = false;
            this.dgvBoPhan.AllowUserToResizeRows = false;
            this.dgvBoPhan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBoPhan.BackgroundColor = System.Drawing.Color.White;
            this.dgvBoPhan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBoPhan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaBP,
            this.colTenBoPhan,
            this.colTruongBoPhan,
            this.colSoNhanVien,
            this.colMoTa});
            this.dgvBoPhan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBoPhan.Location = new System.Drawing.Point(16, 56);
            this.dgvBoPhan.MultiSelect = false;
            this.dgvBoPhan.Name = "dgvBoPhan";
            this.dgvBoPhan.ReadOnly = true;
            this.dgvBoPhan.RowHeadersVisible = false;
            this.dgvBoPhan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBoPhan.Size = new System.Drawing.Size(334, 520);
            this.dgvBoPhan.TabIndex = 0;
            this.dgvBoPhan.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBoPhan_CellDoubleClick);
            this.dgvBoPhan.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvBoPhan_CellFormatting);
            this.dgvBoPhan.SelectionChanged += new System.EventHandler(this.dgvBoPhan_SelectionChanged);
            this.dgvBoPhan.SizeChanged += new System.EventHandler(this.Luoi_SizeChanged);
            this.dgvBoPhan.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvBoPhan_KeyDown);
            //
            // colMaBP
            //
            this.colMaBP.DataPropertyName = "MaBP";
            this.colMaBP.FillWeight = 60F;
            this.colMaBP.HeaderText = "Mã";
            this.colMaBP.MinimumWidth = 60;
            this.colMaBP.Name = "colMaBP";
            this.colMaBP.ReadOnly = true;
            //
            // colTenBoPhan
            //
            this.colTenBoPhan.DataPropertyName = "TenBoPhan";
            this.colTenBoPhan.FillWeight = 130F;
            this.colTenBoPhan.HeaderText = "Tên bộ phận";
            this.colTenBoPhan.MinimumWidth = 120;
            this.colTenBoPhan.Name = "colTenBoPhan";
            this.colTenBoPhan.ReadOnly = true;
            //
            // colTruongBoPhan
            //
            this.colTruongBoPhan.DataPropertyName = "TenTruongBoPhan";
            this.colTruongBoPhan.FillWeight = 150F;
            this.colTruongBoPhan.HeaderText = "Trưởng bộ phận";
            this.colTruongBoPhan.MinimumWidth = 150;
            this.colTruongBoPhan.Name = "colTruongBoPhan";
            this.colTruongBoPhan.ReadOnly = true;
            //
            // colSoNhanVien
            //
            this.colSoNhanVien.DataPropertyName = "SoNhanVien";
            this.colSoNhanVien.FillWeight = 100F;
            this.colSoNhanVien.HeaderText = "Số NV đang làm";
            this.colSoNhanVien.MinimumWidth = 124;
            this.colSoNhanVien.Name = "colSoNhanVien";
            this.colSoNhanVien.ReadOnly = true;
            //
            // colMoTa
            //
            this.colMoTa.DataPropertyName = "MoTa";
            this.colMoTa.FillWeight = 180F;
            this.colMoTa.HeaderText = "Mô tả";
            this.colMoTa.MinimumWidth = 110;
            this.colMoTa.Name = "colMoTa";
            this.colMoTa.ReadOnly = true;
            //
            // cardThanhVien
            //
            this.cardThanhVien.Controls.Add(this.dgvThanhVien);
            this.cardThanhVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardThanhVien.Location = new System.Drawing.Point(382, 16);
            this.cardThanhVien.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.cardThanhVien.Name = "cardThanhVien";
            this.cardThanhVien.Size = new System.Drawing.Size(382, 592);
            this.cardThanhVien.TabIndex = 1;
            this.cardThanhVien.TieuDe = "Nhân viên thuộc bộ phận";
            //
            // dgvThanhVien
            //
            this.dgvThanhVien.AllowUserToAddRows = false;
            this.dgvThanhVien.AllowUserToDeleteRows = false;
            this.dgvThanhVien.AllowUserToResizeRows = false;
            this.dgvThanhVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThanhVien.BackgroundColor = System.Drawing.Color.White;
            this.dgvThanhVien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvThanhVien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTvMaNV,
            this.colTvHoTen,
            this.colTvChucVu,
            this.colTvTrangThai});
            this.dgvThanhVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThanhVien.Location = new System.Drawing.Point(16, 56);
            this.dgvThanhVien.MultiSelect = false;
            this.dgvThanhVien.Name = "dgvThanhVien";
            this.dgvThanhVien.ReadOnly = true;
            this.dgvThanhVien.RowHeadersVisible = false;
            this.dgvThanhVien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThanhVien.Size = new System.Drawing.Size(350, 520);
            this.dgvThanhVien.TabIndex = 0;
            this.dgvThanhVien.SizeChanged += new System.EventHandler(this.Luoi_SizeChanged);
            //
            // colTvMaNV
            //
            this.colTvMaNV.DataPropertyName = "MaNV";
            this.colTvMaNV.FillWeight = 76F;
            this.colTvMaNV.HeaderText = "Mã NV";
            this.colTvMaNV.MinimumWidth = 78;
            this.colTvMaNV.Name = "colTvMaNV";
            this.colTvMaNV.ReadOnly = true;
            //
            // colTvHoTen
            //
            this.colTvHoTen.DataPropertyName = "HoTen";
            this.colTvHoTen.FillWeight = 150F;
            this.colTvHoTen.HeaderText = "Họ tên";
            this.colTvHoTen.MinimumWidth = 124;
            this.colTvHoTen.Name = "colTvHoTen";
            this.colTvHoTen.ReadOnly = true;
            //
            // colTvChucVu
            //
            this.colTvChucVu.DataPropertyName = "ChucVu";
            this.colTvChucVu.FillWeight = 130F;
            this.colTvChucVu.HeaderText = "Chức vụ";
            this.colTvChucVu.MinimumWidth = 130;
            this.colTvChucVu.Name = "colTvChucVu";
            this.colTvChucVu.ReadOnly = true;
            //
            // colTvTrangThai
            //
            this.colTvTrangThai.DataPropertyName = "TenTrangThai";
            this.colTvTrangThai.FillWeight = 100F;
            this.colTvTrangThai.HeaderText = "Trạng thái";
            this.colTvTrangThai.MinimumWidth = 100;
            this.colTvTrangThai.Name = "colTvTrangThai";
            this.colTvTrangThai.ReadOnly = true;
            //
            // cardChinhSua
            //
            this.cardChinhSua.ChieuCaoTieuDe = 48;
            this.cardChinhSua.Controls.Add(this.lblMa);
            this.cardChinhSua.Controls.Add(this.khungMa);
            this.cardChinhSua.Controls.Add(this.lblTen);
            this.cardChinhSua.Controls.Add(this.khungTen);
            this.cardChinhSua.Controls.Add(this.lblTruong);
            this.cardChinhSua.Controls.Add(this.cboTruong);
            this.cardChinhSua.Controls.Add(this.lblMoTa);
            this.cardChinhSua.Controls.Add(this.khungMoTa);
            this.cardChinhSua.Controls.Add(this.btnThemMoi);
            this.cardChinhSua.Controls.Add(this.btnXoa);
            this.cardChinhSua.Controls.Add(this.btnLuu);
            this.cardChinhSua.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardChinhSua.Location = new System.Drawing.Point(780, 16);
            this.cardChinhSua.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.cardChinhSua.Name = "cardChinhSua";
            this.cardChinhSua.Size = new System.Drawing.Size(320, 592);
            this.cardChinhSua.TabIndex = 2;
            this.cardChinhSua.TieuDe = "Thông tin bộ phận";
            //
            // lblMa
            //
            this.lblMa.AutoSize = true;
            this.lblMa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMa.Location = new System.Drawing.Point(15, 58);
            this.lblMa.Name = "lblMa";
            this.lblMa.TabIndex = 10;
            this.lblMa.Text = "Mã bộ phận";
            //
            // khungMa
            //
            this.khungMa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.khungMa.Controls.Add(this.txtMa);
            this.khungMa.Location = new System.Drawing.Point(16, 80);
            this.khungMa.Name = "khungMa";
            this.khungMa.Size = new System.Drawing.Size(288, 34);
            this.khungMa.TabIndex = 5;
            //
            // txtMa
            //
            this.txtMa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMa.BackColor = System.Drawing.Color.White;
            this.txtMa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtMa.Location = new System.Drawing.Point(12, 8);
            this.txtMa.Name = "txtMa";
            this.txtMa.ReadOnly = true;
            this.txtMa.Size = new System.Drawing.Size(264, 18);
            this.txtMa.TabIndex = 0;
            this.txtMa.TabStop = false;
            //
            // lblTen
            //
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTen.Location = new System.Drawing.Point(15, 126);
            this.lblTen.Name = "lblTen";
            this.lblTen.TabIndex = 11;
            this.lblTen.Text = "Tên bộ phận *";
            //
            // khungTen
            //
            this.khungTen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.khungTen.Controls.Add(this.txtTen);
            this.khungTen.Location = new System.Drawing.Point(16, 148);
            this.khungTen.Name = "khungTen";
            this.khungTen.Size = new System.Drawing.Size(288, 34);
            this.khungTen.TabIndex = 0;
            //
            // txtTen
            //
            this.txtTen.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTen.BackColor = System.Drawing.Color.White;
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTen.GoiY = "Ví dụ: Phục vụ";
            this.txtTen.Location = new System.Drawing.Point(12, 8);
            this.txtTen.MaxLength = 100;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(264, 18);
            this.txtTen.TabIndex = 0;
            this.txtTen.TextChanged += new System.EventHandler(this.txtTen_TextChanged);
            this.txtTen.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTen_KeyDown);
            //
            // lblTruong
            //
            this.lblTruong.AutoSize = true;
            this.lblTruong.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTruong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTruong.Location = new System.Drawing.Point(15, 194);
            this.lblTruong.Name = "lblTruong";
            this.lblTruong.TabIndex = 12;
            this.lblTruong.Text = "Trưởng bộ phận";
            //
            // cboTruong
            //
            this.cboTruong.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboTruong.Location = new System.Drawing.Point(16, 216);
            this.cboTruong.Name = "cboTruong";
            this.cboTruong.Size = new System.Drawing.Size(288, 34);
            this.cboTruong.TabIndex = 1;
            //
            // lblMoTa
            //
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMoTa.Location = new System.Drawing.Point(15, 262);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.TabIndex = 13;
            this.lblMoTa.Text = "Mô tả";
            //
            // khungMoTa
            //
            this.khungMoTa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.khungMoTa.Controls.Add(this.txtMoTa);
            this.khungMoTa.Location = new System.Drawing.Point(16, 284);
            this.khungMoTa.Name = "khungMoTa";
            this.khungMoTa.Size = new System.Drawing.Size(288, 86);
            this.khungMoTa.TabIndex = 2;
            //
            // txtMoTa
            //
            this.txtMoTa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMoTa.BackColor = System.Drawing.Color.White;
            this.txtMoTa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMoTa.GoiY = "Nhiệm vụ, khu vực phụ trách…";
            this.txtMoTa.Location = new System.Drawing.Point(12, 8);
            this.txtMoTa.MaxLength = 500;
            this.txtMoTa.Multiline = true;
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new System.Drawing.Size(264, 70);
            this.txtMoTa.TabIndex = 0;
            //
            // btnThemMoi
            //
            this.btnThemMoi.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnThemMoi.Location = new System.Drawing.Point(16, 386);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(110, 38);
            this.btnThemMoi.TabIndex = 4;
            this.btnThemMoi.Text = "Thêm mới";
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            //
            // btnXoa
            //
            this.btnXoa.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Nguy;
            this.btnXoa.Location = new System.Drawing.Point(134, 386);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(74, 38);
            this.btnXoa.TabIndex = 5;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnLuu
            //
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.ChinhPrimary;
            this.btnLuu.Location = new System.Drawing.Point(216, 386);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(88, 38);
            this.btnLuu.TabIndex = 3;
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // UcBoPhan
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tlpNoiDung);
            this.Controls.Add(this.flpThe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UcBoPhan";
            this.Size = new System.Drawing.Size(1100, 700);
            this.SizeChanged += new System.EventHandler(this.UcBoPhan_SizeChanged);
            this.tlpNoiDung.ResumeLayout(false);
            this.cardDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBoPhan)).EndInit();
            this.cardThanhVien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThanhVien)).EndInit();
            this.cardChinhSua.ResumeLayout(false);
            this.cardChinhSua.PerformLayout();
            this.khungMa.ResumeLayout(false);
            this.khungMa.PerformLayout();
            this.khungTen.ResumeLayout(false);
            this.khungTen.PerformLayout();
            this.khungMoTa.ResumeLayout(false);
            this.khungMoTa.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpThe;
        private System.Windows.Forms.TableLayoutPanel tlpNoiDung;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardDanhSach;
        private System.Windows.Forms.DataGridView dgvBoPhan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaBP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenBoPhan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTruongBoPhan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardThanhVien;
        private System.Windows.Forms.DataGridView dgvThanhVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTvMaNV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTvHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTvChucVu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTvTrangThai;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardChinhSua;
        private System.Windows.Forms.Label lblMa;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungMa;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtMa;
        private System.Windows.Forms.Label lblTen;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungTen;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtTen;
        private System.Windows.Forms.Label lblTruong;
        private QuanLyNhanVienNhaHang.GUI.ManHinh.UcNhanVien_ComboBox cboTruong;
        private System.Windows.Forms.Label lblMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnThemMoi;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnXoa;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnLuu;
    }
}
