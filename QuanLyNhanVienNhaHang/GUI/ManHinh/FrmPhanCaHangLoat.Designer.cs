namespace QuanLyNhanVienNhaHang.GUI.ManHinh
{
    partial class FrmPhanCaHangLoat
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.logo = new QuanLyNhanVienNhaHang.GUI.Controls.LogoBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.btnDong = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboBoPhan = new System.Windows.Forms.ComboBox();
            this.btnChonTat = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnBoChon = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.khungNhanVien = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.clbNhanVien = new System.Windows.Forms.CheckedListBox();
            this.lblDemNV = new System.Windows.Forms.Label();
            this.lblCa = new System.Windows.Forms.Label();
            this.khungCa = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.clbCa = new System.Windows.Forms.CheckedListBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblThu = new System.Windows.Forms.Label();
            this.flpThu = new System.Windows.Forms.FlowLayoutPanel();
            this.chkT2 = new System.Windows.Forms.CheckBox();
            this.chkT3 = new System.Windows.Forms.CheckBox();
            this.chkT4 = new System.Windows.Forms.CheckBox();
            this.chkT5 = new System.Windows.Forms.CheckBox();
            this.chkT6 = new System.Windows.Forms.CheckBox();
            this.chkT7 = new System.Windows.Forms.CheckBox();
            this.chkCN = new System.Windows.Forms.CheckBox();
            this.btnT2T6 = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnCaTuan = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblDuKien = new System.Windows.Forms.Label();
            this.pnlKetQua = new System.Windows.Forms.Panel();
            this.txtChiTiet = new System.Windows.Forms.TextBox();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.pnlChan = new System.Windows.Forms.Panel();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnHuy = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnThucHien = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.khungNhanVien.SuspendLayout();
            this.khungCa.SuspendLayout();
            this.flpThu.SuspendLayout();
            this.pnlKetQua.SuspendLayout();
            this.pnlChan.SuspendLayout();
            this.SuspendLayout();
            //
            // logo
            //
            this.logo.BieuTuong = "";
            this.logo.BoGoc = 12;
            this.logo.Location = new System.Drawing.Point(28, 24);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(44, 44);
            this.logo.TabIndex = 20;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(84, 21);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(168, 25);
            this.lblTieuDe.TabIndex = 21;
            this.lblTieuDe.Text = "Phân ca hàng loạt";
            this.lblTieuDe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // lblMoTa
            //
            this.lblMoTa.AutoEllipsis = true;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblMoTa.Location = new System.Drawing.Point(86, 49);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(740, 20);
            this.lblMoTa.TabIndex = 22;
            this.lblMoTa.Text = "Chọn nhân viên, ca làm và khoảng ngày — các lượt trùng lịch hoặc vượt định biên sẽ tự động được bỏ qua.";
            this.lblMoTa.UseMnemonic = false;
            this.lblMoTa.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // btnDong
            //
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.BieuTuong = "";
            this.btnDong.CoBieuTuong = 9F;
            this.btnDong.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Trong;
            this.btnDong.Location = new System.Drawing.Point(856, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(32, 32);
            this.btnDong.TabIndex = 19;
            this.btnDong.TabStop = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            //
            // lblNhanVien
            //
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNhanVien.Location = new System.Drawing.Point(27, 92);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(158, 17);
            this.lblNhanVien.TabIndex = 23;
            this.lblNhanVien.Text = "Nhân viên đang làm việc";
            //
            // cboBoPhan
            //
            this.cboBoPhan.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboBoPhan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBoPhan.FormattingEnabled = true;
            this.cboBoPhan.ItemHeight = 24;
            this.cboBoPhan.Location = new System.Drawing.Point(28, 117);
            this.cboBoPhan.MaxDropDownItems = 12;
            this.cboBoPhan.Name = "cboBoPhan";
            this.cboBoPhan.Size = new System.Drawing.Size(204, 30);
            this.cboBoPhan.TabIndex = 0;
            this.cboBoPhan.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.cbo_DrawItem);
            this.cboBoPhan.SelectedIndexChanged += new System.EventHandler(this.cboBoPhan_SelectedIndexChanged);
            //
            // btnChonTat
            //
            this.btnChonTat.BieuTuong = "";
            this.btnChonTat.CoBieuTuong = 9F;
            this.btnChonTat.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChonTat.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnChonTat.Location = new System.Drawing.Point(240, 116);
            this.btnChonTat.Name = "btnChonTat";
            this.btnChonTat.Size = new System.Drawing.Size(124, 32);
            this.btnChonTat.TabIndex = 1;
            this.btnChonTat.Text = "Chọn tất cả";
            this.btnChonTat.Click += new System.EventHandler(this.btnChonTat_Click);
            //
            // btnBoChon
            //
            this.btnBoChon.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoChon.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnBoChon.Location = new System.Drawing.Point(372, 116);
            this.btnBoChon.Name = "btnBoChon";
            this.btnBoChon.Size = new System.Drawing.Size(96, 32);
            this.btnBoChon.TabIndex = 2;
            this.btnBoChon.Text = "Bỏ chọn";
            this.btnBoChon.Click += new System.EventHandler(this.btnBoChon_Click);
            //
            // khungNhanVien
            //
            this.khungNhanVien.BieuTuong = "";
            this.khungNhanVien.Controls.Add(this.clbNhanVien);
            this.khungNhanVien.Location = new System.Drawing.Point(28, 158);
            this.khungNhanVien.Name = "khungNhanVien";
            this.khungNhanVien.Padding = new System.Windows.Forms.Padding(10, 8, 4, 8);
            this.khungNhanVien.Size = new System.Drawing.Size(440, 334);
            this.khungNhanVien.TabIndex = 3;
            //
            // clbNhanVien
            //
            this.clbNhanVien.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbNhanVien.CheckOnClick = true;
            this.clbNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.clbNhanVien.FormattingEnabled = true;
            this.clbNhanVien.IntegralHeight = false;
            this.clbNhanVien.Location = new System.Drawing.Point(10, 8);
            this.clbNhanVien.Name = "clbNhanVien";
            this.clbNhanVien.Size = new System.Drawing.Size(426, 318);
            this.clbNhanVien.TabIndex = 0;
            this.clbNhanVien.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbNhanVien_ItemCheck);
            //
            // lblDemNV
            //
            this.lblDemNV.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDemNV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblDemNV.Location = new System.Drawing.Point(27, 498);
            this.lblDemNV.Name = "lblDemNV";
            this.lblDemNV.Size = new System.Drawing.Size(441, 20);
            this.lblDemNV.TabIndex = 24;
            this.lblDemNV.Text = "Đã chọn 0 nhân viên";
            this.lblDemNV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCa
            //
            this.lblCa.AutoSize = true;
            this.lblCa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblCa.Location = new System.Drawing.Point(495, 92);
            this.lblCa.Name = "lblCa";
            this.lblCa.Size = new System.Drawing.Size(78, 17);
            this.lblCa.TabIndex = 25;
            this.lblCa.Text = "Ca làm việc";
            //
            // khungCa
            //
            this.khungCa.BieuTuong = "";
            this.khungCa.Controls.Add(this.clbCa);
            this.khungCa.Location = new System.Drawing.Point(496, 117);
            this.khungCa.Name = "khungCa";
            this.khungCa.Padding = new System.Windows.Forms.Padding(10, 6, 4, 6);
            this.khungCa.Size = new System.Drawing.Size(376, 82);
            this.khungCa.TabIndex = 4;
            //
            // clbCa
            //
            this.clbCa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clbCa.CheckOnClick = true;
            this.clbCa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clbCa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.clbCa.FormattingEnabled = true;
            this.clbCa.IntegralHeight = false;
            this.clbCa.Location = new System.Drawing.Point(10, 6);
            this.clbCa.Name = "clbCa";
            this.clbCa.Size = new System.Drawing.Size(362, 70);
            this.clbCa.TabIndex = 0;
            this.clbCa.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbCa_ItemCheck);
            //
            // lblTuNgay
            //
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTuNgay.Location = new System.Drawing.Point(495, 212);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(56, 17);
            this.lblTuNgay.TabIndex = 26;
            this.lblTuNgay.Text = "Từ ngày";
            //
            // lblDenNgay
            //
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDenNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblDenNgay.Location = new System.Drawing.Point(691, 212);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(63, 17);
            this.lblDenNgay.TabIndex = 27;
            this.lblDenNgay.Text = "Đến ngày";
            //
            // dtpTuNgay
            //
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(496, 236);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(180, 25);
            this.dtpTuNgay.TabIndex = 5;
            this.dtpTuNgay.ValueChanged += new System.EventHandler(this.dtpTuNgay_ValueChanged);
            //
            // dtpDenNgay
            //
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(692, 236);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(180, 25);
            this.dtpDenNgay.TabIndex = 6;
            this.dtpDenNgay.ValueChanged += new System.EventHandler(this.ThayDoiLuaChon);
            //
            // lblThu
            //
            this.lblThu.AutoSize = true;
            this.lblThu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblThu.Location = new System.Drawing.Point(495, 276);
            this.lblThu.Name = "lblThu";
            this.lblThu.Size = new System.Drawing.Size(131, 17);
            this.lblThu.TabIndex = 28;
            this.lblThu.Text = "Áp dụng cho các thứ";
            //
            // flpThu
            //
            this.flpThu.Controls.Add(this.chkT2);
            this.flpThu.Controls.Add(this.chkT3);
            this.flpThu.Controls.Add(this.chkT4);
            this.flpThu.Controls.Add(this.chkT5);
            this.flpThu.Controls.Add(this.chkT6);
            this.flpThu.Controls.Add(this.chkT7);
            this.flpThu.Controls.Add(this.chkCN);
            this.flpThu.Location = new System.Drawing.Point(496, 298);
            this.flpThu.Margin = new System.Windows.Forms.Padding(0);
            this.flpThu.Name = "flpThu";
            this.flpThu.Size = new System.Drawing.Size(376, 30);
            this.flpThu.TabIndex = 7;
            this.flpThu.WrapContents = false;
            //
            // chkT2
            //
            this.chkT2.AutoSize = true;
            this.chkT2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkT2.Location = new System.Drawing.Point(0, 4);
            this.chkT2.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chkT2.Name = "chkT2";
            this.chkT2.Size = new System.Drawing.Size(42, 23);
            this.chkT2.TabIndex = 0;
            this.chkT2.Text = "T2";
            this.chkT2.UseVisualStyleBackColor = true;
            this.chkT2.CheckedChanged += new System.EventHandler(this.ThayDoiLuaChon);
            //
            // chkT3
            //
            this.chkT3.AutoSize = true;
            this.chkT3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkT3.Location = new System.Drawing.Point(50, 4);
            this.chkT3.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chkT3.Name = "chkT3";
            this.chkT3.Size = new System.Drawing.Size(42, 23);
            this.chkT3.TabIndex = 1;
            this.chkT3.Text = "T3";
            this.chkT3.UseVisualStyleBackColor = true;
            this.chkT3.CheckedChanged += new System.EventHandler(this.ThayDoiLuaChon);
            //
            // chkT4
            //
            this.chkT4.AutoSize = true;
            this.chkT4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkT4.Location = new System.Drawing.Point(100, 4);
            this.chkT4.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chkT4.Name = "chkT4";
            this.chkT4.Size = new System.Drawing.Size(42, 23);
            this.chkT4.TabIndex = 2;
            this.chkT4.Text = "T4";
            this.chkT4.UseVisualStyleBackColor = true;
            this.chkT4.CheckedChanged += new System.EventHandler(this.ThayDoiLuaChon);
            //
            // chkT5
            //
            this.chkT5.AutoSize = true;
            this.chkT5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkT5.Location = new System.Drawing.Point(150, 4);
            this.chkT5.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chkT5.Name = "chkT5";
            this.chkT5.Size = new System.Drawing.Size(42, 23);
            this.chkT5.TabIndex = 3;
            this.chkT5.Text = "T5";
            this.chkT5.UseVisualStyleBackColor = true;
            this.chkT5.CheckedChanged += new System.EventHandler(this.ThayDoiLuaChon);
            //
            // chkT6
            //
            this.chkT6.AutoSize = true;
            this.chkT6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkT6.Location = new System.Drawing.Point(200, 4);
            this.chkT6.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chkT6.Name = "chkT6";
            this.chkT6.Size = new System.Drawing.Size(42, 23);
            this.chkT6.TabIndex = 4;
            this.chkT6.Text = "T6";
            this.chkT6.UseVisualStyleBackColor = true;
            this.chkT6.CheckedChanged += new System.EventHandler(this.ThayDoiLuaChon);
            //
            // chkT7
            //
            this.chkT7.AutoSize = true;
            this.chkT7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkT7.Location = new System.Drawing.Point(250, 4);
            this.chkT7.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this.chkT7.Name = "chkT7";
            this.chkT7.Size = new System.Drawing.Size(42, 23);
            this.chkT7.TabIndex = 5;
            this.chkT7.Text = "T7";
            this.chkT7.UseVisualStyleBackColor = true;
            this.chkT7.CheckedChanged += new System.EventHandler(this.ThayDoiLuaChon);
            //
            // chkCN
            //
            this.chkCN.AutoSize = true;
            this.chkCN.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkCN.Location = new System.Drawing.Point(300, 4);
            this.chkCN.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.chkCN.Name = "chkCN";
            this.chkCN.Size = new System.Drawing.Size(46, 23);
            this.chkCN.TabIndex = 6;
            this.chkCN.Text = "CN";
            this.chkCN.UseVisualStyleBackColor = true;
            this.chkCN.CheckedChanged += new System.EventHandler(this.ThayDoiLuaChon);
            //
            // btnT2T6
            //
            this.btnT2T6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnT2T6.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnT2T6.Location = new System.Drawing.Point(496, 334);
            this.btnT2T6.Name = "btnT2T6";
            this.btnT2T6.Size = new System.Drawing.Size(90, 30);
            this.btnT2T6.TabIndex = 8;
            this.btnT2T6.Text = "T2–T6";
            this.btnT2T6.Click += new System.EventHandler(this.btnT2T6_Click);
            //
            // btnCaTuan
            //
            this.btnCaTuan.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCaTuan.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnCaTuan.Location = new System.Drawing.Point(594, 334);
            this.btnCaTuan.Name = "btnCaTuan";
            this.btnCaTuan.Size = new System.Drawing.Size(96, 30);
            this.btnCaTuan.TabIndex = 9;
            this.btnCaTuan.Text = "Cả tuần";
            this.btnCaTuan.Click += new System.EventHandler(this.btnCaTuan_Click);
            //
            // lblDuKien
            //
            this.lblDuKien.AutoEllipsis = true;
            this.lblDuKien.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDuKien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this.lblDuKien.Location = new System.Drawing.Point(495, 374);
            this.lblDuKien.Name = "lblDuKien";
            this.lblDuKien.Size = new System.Drawing.Size(377, 22);
            this.lblDuKien.TabIndex = 29;
            this.lblDuKien.Text = "Dự kiến tối đa 0 lượt phân ca";
            this.lblDuKien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblDuKien.UseMnemonic = false;
            //
            // pnlKetQua
            //
            this.pnlKetQua.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlKetQua.Controls.Add(this.txtChiTiet);
            this.pnlKetQua.Controls.Add(this.lblKetQua);
            this.pnlKetQua.Location = new System.Drawing.Point(496, 402);
            this.pnlKetQua.Name = "pnlKetQua";
            this.pnlKetQua.Padding = new System.Windows.Forms.Padding(12, 6, 6, 6);
            this.pnlKetQua.Size = new System.Drawing.Size(376, 116);
            this.pnlKetQua.TabIndex = 30;
            this.pnlKetQua.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlKetQua_Paint);
            //
            // txtChiTiet
            //
            this.txtChiTiet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtChiTiet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChiTiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.txtChiTiet.Location = new System.Drawing.Point(12, 32);
            this.txtChiTiet.Multiline = true;
            this.txtChiTiet.Name = "txtChiTiet";
            this.txtChiTiet.ReadOnly = true;
            this.txtChiTiet.Size = new System.Drawing.Size(358, 78);
            this.txtChiTiet.TabIndex = 1;
            this.txtChiTiet.TabStop = false;
            this.txtChiTiet.Text = "Kết quả sẽ hiển thị ở đây sau khi bấm “Thực hiện”.";
            //
            // lblKetQua
            //
            this.lblKetQua.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKetQua.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKetQua.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblKetQua.Location = new System.Drawing.Point(12, 6);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Size = new System.Drawing.Size(358, 26);
            this.lblKetQua.TabIndex = 0;
            this.lblKetQua.Text = "Kết quả";
            this.lblKetQua.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKetQua.UseMnemonic = false;
            //
            // pnlChan
            //
            this.pnlChan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlChan.Controls.Add(this.lblLoi);
            this.pnlChan.Controls.Add(this.btnHuy);
            this.pnlChan.Controls.Add(this.btnThucHien);
            this.pnlChan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChan.Location = new System.Drawing.Point(1, 547);
            this.pnlChan.Name = "pnlChan";
            this.pnlChan.Size = new System.Drawing.Size(898, 72);
            this.pnlChan.TabIndex = 10;
            this.pnlChan.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChan_Paint);
            this.pnlChan.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // lblLoi
            //
            this.lblLoi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblLoi.Location = new System.Drawing.Point(27, 16);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(560, 40);
            this.lblLoi.TabIndex = 2;
            this.lblLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLoi.UseMnemonic = false;
            //
            // btnHuy
            //
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnHuy.Location = new System.Drawing.Point(604, 16);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 40);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Đóng";
            this.btnHuy.Click += new System.EventHandler(this.btnDong_Click);
            //
            // btnThucHien
            //
            this.btnThucHien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThucHien.BieuTuong = "";
            this.btnThucHien.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThucHien.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.ChinhPrimary;
            this.btnThucHien.Location = new System.Drawing.Point(712, 16);
            this.btnThucHien.Name = "btnThucHien";
            this.btnThucHien.Size = new System.Drawing.Size(158, 40);
            this.btnThucHien.TabIndex = 0;
            this.btnThucHien.Text = "Thực hiện";
            this.btnThucHien.Click += new System.EventHandler(this.btnThucHien_Click);
            //
            // FrmPhanCaHangLoat
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.pnlChan);
            this.Controls.Add(this.pnlKetQua);
            this.Controls.Add(this.lblDuKien);
            this.Controls.Add(this.btnCaTuan);
            this.Controls.Add(this.btnT2T6);
            this.Controls.Add(this.flpThu);
            this.Controls.Add(this.lblThu);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.lblDenNgay);
            this.Controls.Add(this.lblTuNgay);
            this.Controls.Add(this.khungCa);
            this.Controls.Add(this.lblCa);
            this.Controls.Add(this.lblDemNV);
            this.Controls.Add(this.khungNhanVien);
            this.Controls.Add(this.btnBoChon);
            this.Controls.Add(this.btnChonTat);
            this.Controls.Add(this.cboBoPhan);
            this.Controls.Add(this.lblNhanVien);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.logo);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmPhanCaHangLoat";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Phân ca hàng loạt";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            this.khungNhanVien.ResumeLayout(false);
            this.khungCa.ResumeLayout(false);
            this.flpThu.ResumeLayout(false);
            this.flpThu.PerformLayout();
            this.pnlKetQua.ResumeLayout(false);
            this.pnlKetQua.PerformLayout();
            this.pnlChan.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private QuanLyNhanVienNhaHang.GUI.Controls.LogoBox logo;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnDong;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboBoPhan;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnChonTat;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnBoChon;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungNhanVien;
        private System.Windows.Forms.CheckedListBox clbNhanVien;
        private System.Windows.Forms.Label lblDemNV;
        private System.Windows.Forms.Label lblCa;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungCa;
        private System.Windows.Forms.CheckedListBox clbCa;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblThu;
        private System.Windows.Forms.FlowLayoutPanel flpThu;
        private System.Windows.Forms.CheckBox chkT2;
        private System.Windows.Forms.CheckBox chkT3;
        private System.Windows.Forms.CheckBox chkT4;
        private System.Windows.Forms.CheckBox chkT5;
        private System.Windows.Forms.CheckBox chkT6;
        private System.Windows.Forms.CheckBox chkT7;
        private System.Windows.Forms.CheckBox chkCN;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnT2T6;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnCaTuan;
        private System.Windows.Forms.Label lblDuKien;
        private System.Windows.Forms.Panel pnlKetQua;
        private System.Windows.Forms.TextBox txtChiTiet;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.Panel pnlChan;
        private System.Windows.Forms.Label lblLoi;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnHuy;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnThucHien;
    }
}
