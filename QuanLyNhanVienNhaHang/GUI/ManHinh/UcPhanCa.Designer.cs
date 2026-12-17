namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    partial class UcPhanCa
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
            this.tlpGoc = new System.Windows.Forms.TableLayoutPanel();
            this.tlpThanhCongCu = new System.Windows.Forms.TableLayoutPanel();
            this.flpLoc = new System.Windows.Forms.FlowLayoutPanel();
            this.btnTuanTruoc = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblTuan = new System.Windows.Forms.Label();
            this.btnTuanSau = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnHomNay = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.dtpNgay = new System.Windows.Forms.DateTimePicker();
            this.cboBoPhan = new System.Windows.Forms.ComboBox();
            this.flpThaoTac = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPhanCaHangLoat = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.cardLich = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.tlpLich = new System.Windows.Forms.TableLayoutPanel();
            this.tlpDauLich = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTieuDeLich = new System.Windows.Forms.Panel();
            this.lblMoTaLich = new System.Windows.Forms.Label();
            this.lblTieuDeLich = new System.Windows.Forms.Label();
            this.flpNutLich = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSaoChep = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnXoaLich = new QuanLyNhanVienNhaHang.GUI.ManHinh.NutVienNguyPhanCa();
            this.btnInLich = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.dgvLich = new System.Windows.Forms.DataGridView();
            this.colNhanVien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colT7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlChuThich = new System.Windows.Forms.Panel();
            this.cardDinhBien = new QuanLyNhanVienNhaHang.GUI.Controls.CardPanel();
            this.dgvDinhBien = new System.Windows.Forms.DataGridView();
            this.colCaDB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDB0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDB1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDB2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDB3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDB4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDB5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDB6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongDB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mnuO = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tlpGoc.SuspendLayout();
            this.tlpThanhCongCu.SuspendLayout();
            this.flpLoc.SuspendLayout();
            this.flpThaoTac.SuspendLayout();
            this.cardLich.SuspendLayout();
            this.tlpLich.SuspendLayout();
            this.tlpDauLich.SuspendLayout();
            this.pnlTieuDeLich.SuspendLayout();
            this.flpNutLich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLich)).BeginInit();
            this.cardDinhBien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDinhBien)).BeginInit();
            this.SuspendLayout();
            //
            // tlpGoc
            //
            this.tlpGoc.ColumnCount = 1;
            this.tlpGoc.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGoc.Controls.Add(this.tlpThanhCongCu, 0, 0);
            this.tlpGoc.Controls.Add(this.cardLich, 0, 1);
            this.tlpGoc.Controls.Add(this.cardDinhBien, 0, 2);
            this.tlpGoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpGoc.Location = new System.Drawing.Point(0, 0);
            this.tlpGoc.Margin = new System.Windows.Forms.Padding(0);
            this.tlpGoc.Name = "tlpGoc";
            this.tlpGoc.RowCount = 3;
            this.tlpGoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpGoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGoc.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 164F));
            this.tlpGoc.Size = new System.Drawing.Size(1100, 700);
            this.tlpGoc.TabIndex = 0;
            //
            // tlpThanhCongCu
            //
            this.tlpThanhCongCu.ColumnCount = 2;
            this.tlpThanhCongCu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThanhCongCu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpThanhCongCu.Controls.Add(this.flpLoc, 0, 0);
            this.tlpThanhCongCu.Controls.Add(this.flpThaoTac, 1, 0);
            this.tlpThanhCongCu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpThanhCongCu.Location = new System.Drawing.Point(0, 0);
            this.tlpThanhCongCu.Margin = new System.Windows.Forms.Padding(0);
            this.tlpThanhCongCu.Name = "tlpThanhCongCu";
            this.tlpThanhCongCu.RowCount = 1;
            this.tlpThanhCongCu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpThanhCongCu.Size = new System.Drawing.Size(1100, 52);
            this.tlpThanhCongCu.TabIndex = 0;
            //
            // flpLoc
            //
            this.flpLoc.Controls.Add(this.btnTuanTruoc);
            this.flpLoc.Controls.Add(this.lblTuan);
            this.flpLoc.Controls.Add(this.btnTuanSau);
            this.flpLoc.Controls.Add(this.btnHomNay);
            this.flpLoc.Controls.Add(this.dtpNgay);
            this.flpLoc.Controls.Add(this.cboBoPhan);
            this.flpLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpLoc.Location = new System.Drawing.Point(0, 0);
            this.flpLoc.Margin = new System.Windows.Forms.Padding(0);
            this.flpLoc.Name = "flpLoc";
            this.flpLoc.Size = new System.Drawing.Size(910, 52);
            this.flpLoc.TabIndex = 0;
            this.flpLoc.WrapContents = false;
            //
            // btnTuanTruoc
            //
            this.btnTuanTruoc.BieuTuong = "";
            this.btnTuanTruoc.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnTuanTruoc.Location = new System.Drawing.Point(0, 4);
            this.btnTuanTruoc.Margin = new System.Windows.Forms.Padding(0, 2, 2, 0);
            this.btnTuanTruoc.Name = "btnTuanTruoc";
            this.btnTuanTruoc.Size = new System.Drawing.Size(36, 36);
            this.btnTuanTruoc.TabIndex = 0;
            this.btnTuanTruoc.Click += new System.EventHandler(this.btnTuanTruoc_Click);
            //
            // lblTuan
            //
            this.lblTuan.AutoEllipsis = true;
            this.lblTuan.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTuan.Location = new System.Drawing.Point(38, 4);
            this.lblTuan.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.lblTuan.Name = "lblTuan";
            this.lblTuan.Size = new System.Drawing.Size(270, 36);
            this.lblTuan.TabIndex = 1;
            this.lblTuan.Text = "Tuần 45 · 02/11 – 08/11/2026";
            this.lblTuan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTuan.UseMnemonic = false;
            //
            // btnTuanSau
            //
            this.btnTuanSau.BieuTuong = "";
            this.btnTuanSau.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnTuanSau.Location = new System.Drawing.Point(310, 4);
            this.btnTuanSau.Margin = new System.Windows.Forms.Padding(2, 2, 12, 0);
            this.btnTuanSau.Name = "btnTuanSau";
            this.btnTuanSau.Size = new System.Drawing.Size(36, 36);
            this.btnTuanSau.TabIndex = 2;
            this.btnTuanSau.Click += new System.EventHandler(this.btnTuanSau_Click);
            //
            // btnHomNay
            //
            this.btnHomNay.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHomNay.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnHomNay.Location = new System.Drawing.Point(358, 4);
            this.btnHomNay.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this.btnHomNay.Name = "btnHomNay";
            this.btnHomNay.Size = new System.Drawing.Size(92, 36);
            this.btnHomNay.TabIndex = 3;
            this.btnHomNay.Text = "Hôm nay";
            this.btnHomNay.Click += new System.EventHandler(this.btnHomNay_Click);
            //
            // dtpNgay
            //
            this.dtpNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgay.Location = new System.Drawing.Point(458, 9);
            this.dtpNgay.Margin = new System.Windows.Forms.Padding(0, 7, 8, 0);
            this.dtpNgay.Name = "dtpNgay";
            this.dtpNgay.Size = new System.Drawing.Size(130, 25);
            this.dtpNgay.TabIndex = 4;
            this.dtpNgay.ValueChanged += new System.EventHandler(this.dtpNgay_ValueChanged);
            //
            // cboBoPhan
            //
            this.cboBoPhan.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboBoPhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBoPhan.DropDownWidth = 240;
            this.cboBoPhan.FormattingEnabled = true;
            this.cboBoPhan.ItemHeight = 24;
            this.cboBoPhan.Location = new System.Drawing.Point(596, 7);
            this.cboBoPhan.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.cboBoPhan.MaxDropDownItems = 12;
            this.cboBoPhan.Name = "cboBoPhan";
            this.cboBoPhan.Size = new System.Drawing.Size(210, 30);
            this.cboBoPhan.TabIndex = 5;
            this.cboBoPhan.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cbo_DrawItem);
            this.cboBoPhan.SelectedIndexChanged += new System.EventHandler(this.cboBoPhan_SelectedIndexChanged);
            //
            // flpThaoTac
            //
            this.flpThaoTac.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpThaoTac.AutoSize = true;
            this.flpThaoTac.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpThaoTac.Controls.Add(this.btnPhanCaHangLoat);
            this.flpThaoTac.Location = new System.Drawing.Point(910, 0);
            this.flpThaoTac.Margin = new System.Windows.Forms.Padding(0);
            this.flpThaoTac.Name = "flpThaoTac";
            this.flpThaoTac.Size = new System.Drawing.Size(190, 40);
            this.flpThaoTac.TabIndex = 1;
            this.flpThaoTac.WrapContents = false;
            //
            // btnPhanCaHangLoat
            //
            this.btnPhanCaHangLoat.BieuTuong = "";
            this.btnPhanCaHangLoat.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPhanCaHangLoat.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.ChinhPrimary;
            this.btnPhanCaHangLoat.Location = new System.Drawing.Point(8, 4);
            this.btnPhanCaHangLoat.Margin = new System.Windows.Forms.Padding(8, 2, 0, 0);
            this.btnPhanCaHangLoat.Name = "btnPhanCaHangLoat";
            this.btnPhanCaHangLoat.Size = new System.Drawing.Size(182, 36);
            this.btnPhanCaHangLoat.TabIndex = 0;
            this.btnPhanCaHangLoat.Text = "Phân ca hàng loạt";
            this.btnPhanCaHangLoat.Click += new System.EventHandler(this.btnPhanCaHangLoat_Click);
            //
            // cardLich
            //
            this.cardLich.Controls.Add(this.tlpLich);
            this.cardLich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLich.Location = new System.Drawing.Point(0, 52);
            this.cardLich.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.cardLich.Name = "cardLich";
            this.cardLich.Padding = new System.Windows.Forms.Padding(16, 10, 16, 2);
            this.cardLich.Size = new System.Drawing.Size(1100, 450);
            this.cardLich.TabIndex = 1;
            //
            // tlpLich
            //
            this.tlpLich.ColumnCount = 1;
            this.tlpLich.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLich.Controls.Add(this.tlpDauLich, 0, 0);
            this.tlpLich.Controls.Add(this.dgvLich, 0, 1);
            this.tlpLich.Controls.Add(this.pnlChuThich, 0, 2);
            this.tlpLich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpLich.Location = new System.Drawing.Point(16, 12);
            this.tlpLich.Margin = new System.Windows.Forms.Padding(0);
            this.tlpLich.Name = "tlpLich";
            this.tlpLich.RowCount = 3;
            this.tlpLich.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpLich.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpLich.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpLich.Size = new System.Drawing.Size(1068, 432);
            this.tlpLich.TabIndex = 0;
            //
            // tlpDauLich
            //
            this.tlpDauLich.ColumnCount = 2;
            this.tlpDauLich.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDauLich.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpDauLich.Controls.Add(this.pnlTieuDeLich, 0, 0);
            this.tlpDauLich.Controls.Add(this.flpNutLich, 1, 0);
            this.tlpDauLich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDauLich.Location = new System.Drawing.Point(0, 0);
            this.tlpDauLich.Margin = new System.Windows.Forms.Padding(0);
            this.tlpDauLich.Name = "tlpDauLich";
            this.tlpDauLich.RowCount = 1;
            this.tlpDauLich.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDauLich.Size = new System.Drawing.Size(1068, 50);
            this.tlpDauLich.TabIndex = 0;
            //
            // pnlTieuDeLich
            //
            this.pnlTieuDeLich.Controls.Add(this.lblMoTaLich);
            this.pnlTieuDeLich.Controls.Add(this.lblTieuDeLich);
            this.pnlTieuDeLich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTieuDeLich.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDeLich.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTieuDeLich.Name = "pnlTieuDeLich";
            this.pnlTieuDeLich.Size = new System.Drawing.Size(600, 50);
            this.pnlTieuDeLich.TabIndex = 0;
            //
            // lblMoTaLich
            //
            this.lblMoTaLich.AutoSize = true;
            this.lblMoTaLich.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaLich.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblMoTaLich.Location = new System.Drawing.Point(1, 24);
            this.lblMoTaLich.Name = "lblMoTaLich";
            this.lblMoTaLich.Size = new System.Drawing.Size(200, 15);
            this.lblMoTaLich.TabIndex = 1;
            this.lblMoTaLich.Text = "Bấm vào một ô để phân hoặc hủy ca";
            this.lblMoTaLich.UseMnemonic = false;
            //
            // lblTieuDeLich
            //
            this.lblTieuDeLich.AutoSize = true;
            this.lblTieuDeLich.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeLich.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDeLich.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDeLich.Name = "lblTieuDeLich";
            this.lblTieuDeLich.Size = new System.Drawing.Size(190, 21);
            this.lblTieuDeLich.TabIndex = 0;
            this.lblTieuDeLich.Text = "Lịch làm việc theo tuần";
            //
            // flpNutLich
            //
            this.flpNutLich.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpNutLich.AutoSize = true;
            this.flpNutLich.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpNutLich.Controls.Add(this.btnSaoChep);
            this.flpNutLich.Controls.Add(this.btnXoaLich);
            this.flpNutLich.Controls.Add(this.btnInLich);
            this.flpNutLich.Location = new System.Drawing.Point(600, 0);
            this.flpNutLich.Margin = new System.Windows.Forms.Padding(0);
            this.flpNutLich.Name = "flpNutLich";
            this.flpNutLich.Size = new System.Drawing.Size(468, 36);
            this.flpNutLich.TabIndex = 1;
            this.flpNutLich.WrapContents = false;
            //
            // btnSaoChep
            //
            this.btnSaoChep.BieuTuong = "";
            this.btnSaoChep.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaoChep.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Vien;
            this.btnSaoChep.Location = new System.Drawing.Point(0, 0);
            this.btnSaoChep.Margin = new System.Windows.Forms.Padding(0);
            this.btnSaoChep.Name = "btnSaoChep";
            this.btnSaoChep.Size = new System.Drawing.Size(188, 36);
            this.btnSaoChep.TabIndex = 0;
            this.btnSaoChep.Text = "Sao chép tuần trước";
            this.btnSaoChep.Click += new System.EventHandler(this.btnSaoChep_Click);
            //
            // btnXoaLich
            //
            this.btnXoaLich.BieuTuong = "";
            this.btnXoaLich.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoaLich.Location = new System.Drawing.Point(196, 0);
            this.btnXoaLich.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXoaLich.Name = "btnXoaLich";
            this.btnXoaLich.Size = new System.Drawing.Size(142, 36);
            this.btnXoaLich.TabIndex = 1;
            this.btnXoaLich.Text = "Xóa lịch tuần";
            this.btnXoaLich.Click += new System.EventHandler(this.btnXoaLich_Click);
            //
            // btnInLich
            //
            this.btnInLich.BieuTuong = "";
            this.btnInLich.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInLich.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnInLich.Location = new System.Drawing.Point(346, 0);
            this.btnInLich.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnInLich.Name = "btnInLich";
            this.btnInLich.Size = new System.Drawing.Size(122, 36);
            this.btnInLich.TabIndex = 2;
            this.btnInLich.Text = "In lịch tuần";
            this.btnInLich.Click += new System.EventHandler(this.btnInLich_Click);
            //
            // dgvLich
            //
            this.dgvLich.AllowUserToAddRows = false;
            this.dgvLich.AllowUserToDeleteRows = false;
            this.dgvLich.AllowUserToResizeColumns = false;
            this.dgvLich.AllowUserToResizeRows = false;
            this.dgvLich.BackgroundColor = System.Drawing.Color.White;
            this.dgvLich.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLich.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvLich.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNhanVien,
            this.colT2,
            this.colT3,
            this.colT4,
            this.colT5,
            this.colT6,
            this.colT7,
            this.colCN,
            this.colTongCa});
            this.dgvLich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLich.Location = new System.Drawing.Point(0, 50);
            this.dgvLich.Margin = new System.Windows.Forms.Padding(0);
            this.dgvLich.MultiSelect = false;
            this.dgvLich.Name = "dgvLich";
            this.dgvLich.ReadOnly = true;
            this.dgvLich.RowHeadersVisible = false;
            this.dgvLich.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvLich.Size = new System.Drawing.Size(1068, 350);
            this.dgvLich.TabIndex = 1;
            this.dgvLich.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvLich_CellMouseClick);
            this.dgvLich.CellMouseEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLich_CellMouseEnter);
            this.dgvLich.CellMouseLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLich_CellMouseLeave);
            this.dgvLich.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvLich_CellPainting);
            this.dgvLich.CurrentCellChanged += new System.EventHandler(this.dgvLich_CurrentCellChanged);
            this.dgvLich.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvLich_KeyDown);
            //
            // colNhanVien
            //
            this.colNhanVien.Frozen = true;
            this.colNhanVien.HeaderText = "Nhân viên";
            this.colNhanVien.MinimumWidth = 180;
            this.colNhanVien.Name = "colNhanVien";
            this.colNhanVien.ReadOnly = true;
            this.colNhanVien.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colNhanVien.Width = 230;
            //
            // colT2
            //
            this.colT2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colT2.HeaderText = "T2";
            this.colT2.MinimumWidth = 96;
            this.colT2.Name = "colT2";
            this.colT2.ReadOnly = true;
            this.colT2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colT3
            //
            this.colT3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colT3.HeaderText = "T3";
            this.colT3.MinimumWidth = 96;
            this.colT3.Name = "colT3";
            this.colT3.ReadOnly = true;
            this.colT3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colT4
            //
            this.colT4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colT4.HeaderText = "T4";
            this.colT4.MinimumWidth = 96;
            this.colT4.Name = "colT4";
            this.colT4.ReadOnly = true;
            this.colT4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colT5
            //
            this.colT5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colT5.HeaderText = "T5";
            this.colT5.MinimumWidth = 96;
            this.colT5.Name = "colT5";
            this.colT5.ReadOnly = true;
            this.colT5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colT6
            //
            this.colT6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colT6.HeaderText = "T6";
            this.colT6.MinimumWidth = 96;
            this.colT6.Name = "colT6";
            this.colT6.ReadOnly = true;
            this.colT6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colT7
            //
            this.colT7.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colT7.HeaderText = "T7";
            this.colT7.MinimumWidth = 96;
            this.colT7.Name = "colT7";
            this.colT7.ReadOnly = true;
            this.colT7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colCN
            //
            this.colCN.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCN.HeaderText = "CN";
            this.colCN.MinimumWidth = 96;
            this.colCN.Name = "colCN";
            this.colCN.ReadOnly = true;
            this.colCN.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colTongCa
            //
            this.colTongCa.HeaderText = "Tổng ca";
            this.colTongCa.MinimumWidth = 84;
            this.colTongCa.Name = "colTongCa";
            this.colTongCa.ReadOnly = true;
            this.colTongCa.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTongCa.Width = 88;
            //
            // pnlChuThich
            //
            this.pnlChuThich.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChuThich.Location = new System.Drawing.Point(0, 400);
            this.pnlChuThich.Margin = new System.Windows.Forms.Padding(0);
            this.pnlChuThich.Name = "pnlChuThich";
            this.pnlChuThich.Size = new System.Drawing.Size(1068, 32);
            this.pnlChuThich.TabIndex = 2;
            this.pnlChuThich.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChuThich_Paint);
            //
            // cardDinhBien
            //
            this.cardDinhBien.BieuTuongTieuDe = "";
            this.cardDinhBien.ChieuCaoTieuDe = 40;
            this.cardDinhBien.Controls.Add(this.dgvDinhBien);
            this.cardDinhBien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDinhBien.Location = new System.Drawing.Point(0, 514);
            this.cardDinhBien.Margin = new System.Windows.Forms.Padding(0);
            this.cardDinhBien.MoTaTieuDe = "Đã phân / tối đa · xanh: còn chỗ · vàng: từ 80% · đỏ: đủ người";
            this.cardDinhBien.Name = "cardDinhBien";
            this.cardDinhBien.Padding = new System.Windows.Forms.Padding(16, 0, 16, 8);
            this.cardDinhBien.Size = new System.Drawing.Size(1100, 164);
            this.cardDinhBien.TabIndex = 2;
            this.cardDinhBien.TieuDe = "Định biên theo ca";
            //
            // dgvDinhBien
            //
            this.dgvDinhBien.AllowUserToAddRows = false;
            this.dgvDinhBien.AllowUserToDeleteRows = false;
            this.dgvDinhBien.AllowUserToResizeColumns = false;
            this.dgvDinhBien.AllowUserToResizeRows = false;
            this.dgvDinhBien.BackgroundColor = System.Drawing.Color.White;
            this.dgvDinhBien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDinhBien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDinhBien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCaDB,
            this.colDB0,
            this.colDB1,
            this.colDB2,
            this.colDB3,
            this.colDB4,
            this.colDB5,
            this.colDB6,
            this.colTongDB});
            this.dgvDinhBien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDinhBien.Location = new System.Drawing.Point(16, 44);
            this.dgvDinhBien.Margin = new System.Windows.Forms.Padding(0);
            this.dgvDinhBien.MultiSelect = false;
            this.dgvDinhBien.Name = "dgvDinhBien";
            this.dgvDinhBien.ReadOnly = true;
            this.dgvDinhBien.RowHeadersVisible = false;
            this.dgvDinhBien.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvDinhBien.Size = new System.Drawing.Size(1068, 132);
            this.dgvDinhBien.TabIndex = 0;
            this.dgvDinhBien.TabStop = false;
            this.dgvDinhBien.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvDinhBien_CellPainting);
            this.dgvDinhBien.SelectionChanged += new System.EventHandler(this.dgvDinhBien_SelectionChanged);
            //
            // colCaDB
            //
            this.colCaDB.HeaderText = "Ca làm việc";
            this.colCaDB.MinimumWidth = 180;
            this.colCaDB.Name = "colCaDB";
            this.colCaDB.ReadOnly = true;
            this.colCaDB.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCaDB.Width = 230;
            //
            // colDB0
            //
            this.colDB0.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDB0.HeaderText = "T2";
            this.colDB0.MinimumWidth = 96;
            this.colDB0.Name = "colDB0";
            this.colDB0.ReadOnly = true;
            this.colDB0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colDB1
            //
            this.colDB1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDB1.HeaderText = "T3";
            this.colDB1.MinimumWidth = 96;
            this.colDB1.Name = "colDB1";
            this.colDB1.ReadOnly = true;
            this.colDB1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colDB2
            //
            this.colDB2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDB2.HeaderText = "T4";
            this.colDB2.MinimumWidth = 96;
            this.colDB2.Name = "colDB2";
            this.colDB2.ReadOnly = true;
            this.colDB2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colDB3
            //
            this.colDB3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDB3.HeaderText = "T5";
            this.colDB3.MinimumWidth = 96;
            this.colDB3.Name = "colDB3";
            this.colDB3.ReadOnly = true;
            this.colDB3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colDB4
            //
            this.colDB4.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDB4.HeaderText = "T6";
            this.colDB4.MinimumWidth = 96;
            this.colDB4.Name = "colDB4";
            this.colDB4.ReadOnly = true;
            this.colDB4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colDB5
            //
            this.colDB5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDB5.HeaderText = "T7";
            this.colDB5.MinimumWidth = 96;
            this.colDB5.Name = "colDB5";
            this.colDB5.ReadOnly = true;
            this.colDB5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colDB6
            //
            this.colDB6.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colDB6.HeaderText = "CN";
            this.colDB6.MinimumWidth = 96;
            this.colDB6.Name = "colDB6";
            this.colDB6.ReadOnly = true;
            this.colDB6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colTongDB
            //
            this.colTongDB.HeaderText = "Tổng";
            this.colTongDB.MinimumWidth = 70;
            this.colTongDB.Name = "colTongDB";
            this.colTongDB.ReadOnly = true;
            this.colTongDB.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colTongDB.Width = 80;
            //
            // mnuO
            //
            this.mnuO.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuO.Name = "mnuO";
            this.mnuO.ShowCheckMargin = true;
            this.mnuO.Size = new System.Drawing.Size(61, 4);
            //
            // UcPhanCa
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tlpGoc);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "UcPhanCa";
            this.Size = new System.Drawing.Size(1100, 700);
            this.tlpGoc.ResumeLayout(false);
            this.tlpThanhCongCu.ResumeLayout(false);
            this.tlpThanhCongCu.PerformLayout();
            this.flpLoc.ResumeLayout(false);
            this.flpThaoTac.ResumeLayout(false);
            this.cardLich.ResumeLayout(false);
            this.tlpLich.ResumeLayout(false);
            this.tlpDauLich.ResumeLayout(false);
            this.tlpDauLich.PerformLayout();
            this.pnlTieuDeLich.ResumeLayout(false);
            this.pnlTieuDeLich.PerformLayout();
            this.flpNutLich.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLich)).EndInit();
            this.cardDinhBien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDinhBien)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpGoc;
        private System.Windows.Forms.TableLayoutPanel tlpThanhCongCu;
        private System.Windows.Forms.FlowLayoutPanel flpLoc;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnTuanTruoc;
        private System.Windows.Forms.Label lblTuan;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnTuanSau;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnHomNay;
        private System.Windows.Forms.DateTimePicker dtpNgay;
        private System.Windows.Forms.ComboBox cboBoPhan;
        private System.Windows.Forms.FlowLayoutPanel flpThaoTac;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnPhanCaHangLoat;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardLich;
        private System.Windows.Forms.TableLayoutPanel tlpLich;
        private System.Windows.Forms.TableLayoutPanel tlpDauLich;
        private System.Windows.Forms.Panel pnlTieuDeLich;
        private System.Windows.Forms.Label lblMoTaLich;
        private System.Windows.Forms.Label lblTieuDeLich;
        private System.Windows.Forms.FlowLayoutPanel flpNutLich;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnSaoChep;
        private QuanLyNhanVienNhaHang.GUI.ManHinh.NutVienNguyPhanCa btnXoaLich;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnInLich;
        private System.Windows.Forms.DataGridView dgvLich;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhanVien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT6;
        private System.Windows.Forms.DataGridViewTextBoxColumn colT7;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongCa;
        private System.Windows.Forms.Panel pnlChuThich;
        private QuanLyNhanVienNhaHang.GUI.Controls.CardPanel cardDinhBien;
        private System.Windows.Forms.DataGridView dgvDinhBien;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaDB;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDB0;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDB1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDB2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDB3;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDB4;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDB5;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDB6;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongDB;
        private System.Windows.Forms.ContextMenuStrip mnuO;
    }
}
