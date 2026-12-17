namespace QuanLyNhanVienNhaHang.GUI
{
    partial class FrmDangNhap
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
            this.pnlThuongHieu = new System.Windows.Forms.Panel();
            this.pnlDangNhap = new System.Windows.Forms.Panel();
            this.btnDong = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblChaoMung = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.khungTen = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtTen = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.khungMatKhau = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtMatKhau = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.btnDangNhap = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblGoiY = new System.Windows.Forms.Label();
            this.pnlDangNhap.SuspendLayout();
            this.khungTen.SuspendLayout();
            this.khungMatKhau.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlThuongHieu
            //
            this.pnlThuongHieu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(88)))), ((int)(((byte)(12)))));
            this.pnlThuongHieu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlThuongHieu.Location = new System.Drawing.Point(0, 0);
            this.pnlThuongHieu.Name = "pnlThuongHieu";
            this.pnlThuongHieu.Size = new System.Drawing.Size(400, 540);
            this.pnlThuongHieu.TabIndex = 0;
            this.pnlThuongHieu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlThuongHieu_Paint);
            this.pnlThuongHieu.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // pnlDangNhap
            //
            this.pnlDangNhap.BackColor = System.Drawing.Color.White;
            this.pnlDangNhap.Controls.Add(this.btnDong);
            this.pnlDangNhap.Controls.Add(this.lblTieuDe);
            this.pnlDangNhap.Controls.Add(this.lblChaoMung);
            this.pnlDangNhap.Controls.Add(this.lblTen);
            this.pnlDangNhap.Controls.Add(this.khungTen);
            this.pnlDangNhap.Controls.Add(this.lblMatKhau);
            this.pnlDangNhap.Controls.Add(this.khungMatKhau);
            this.pnlDangNhap.Controls.Add(this.chkHienMatKhau);
            this.pnlDangNhap.Controls.Add(this.lblLoi);
            this.pnlDangNhap.Controls.Add(this.btnDangNhap);
            this.pnlDangNhap.Controls.Add(this.lblGoiY);
            this.pnlDangNhap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDangNhap.Location = new System.Drawing.Point(400, 0);
            this.pnlDangNhap.Name = "pnlDangNhap";
            this.pnlDangNhap.Size = new System.Drawing.Size(480, 540);
            this.pnlDangNhap.TabIndex = 1;
            this.pnlDangNhap.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDangNhap_Paint);
            this.pnlDangNhap.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // btnDong
            //
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.BieuTuong = "";
            this.btnDong.CoBieuTuong = 9.5F;
            this.btnDong.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnDong.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Trong;
            this.btnDong.Location = new System.Drawing.Point(432, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(36, 36);
            this.btnDong.TabIndex = 9;
            this.btnDong.TabStop = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(52, 62);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(140, 37);
            this.lblTieuDe.TabIndex = 10;
            this.lblTieuDe.Text = "Đăng nhập";
            this.lblTieuDe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // lblChaoMung
            //
            this.lblChaoMung.AutoSize = true;
            this.lblChaoMung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblChaoMung.Location = new System.Drawing.Point(55, 104);
            this.lblChaoMung.Name = "lblChaoMung";
            this.lblChaoMung.Size = new System.Drawing.Size(330, 19);
            this.lblChaoMung.TabIndex = 11;
            this.lblChaoMung.Text = "Chào mừng bạn quay lại! Vui lòng đăng nhập để tiếp tục.";
            this.lblChaoMung.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // lblTen
            //
            this.lblTen.AutoSize = true;
            this.lblTen.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblTen.Location = new System.Drawing.Point(55, 152);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(95, 17);
            this.lblTen.TabIndex = 12;
            this.lblTen.Text = "Tên đăng nhập";
            //
            // khungTen
            //
            this.khungTen.BieuTuong = "";
            this.khungTen.Controls.Add(this.txtTen);
            this.khungTen.Location = new System.Drawing.Point(56, 176);
            this.khungTen.Name = "khungTen";
            this.khungTen.Size = new System.Drawing.Size(368, 44);
            this.khungTen.TabIndex = 0;
            //
            // txtTen
            //
            this.txtTen.BackColor = System.Drawing.Color.White;
            this.txtTen.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTen.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtTen.GoiY = "Nhập tên đăng nhập";
            this.txtTen.Location = new System.Drawing.Point(40, 12);
            this.txtTen.MaxLength = 30;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(316, 19);
            this.txtTen.TabIndex = 0;
            this.txtTen.TextChanged += new System.EventHandler(this.XoaLoi);
            //
            // lblMatKhau
            //
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMatKhau.Location = new System.Drawing.Point(55, 236);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(61, 17);
            this.lblMatKhau.TabIndex = 13;
            this.lblMatKhau.Text = "Mật khẩu";
            //
            // khungMatKhau
            //
            this.khungMatKhau.BieuTuong = "";
            this.khungMatKhau.Controls.Add(this.txtMatKhau);
            this.khungMatKhau.Location = new System.Drawing.Point(56, 260);
            this.khungMatKhau.Name = "khungMatKhau";
            this.khungMatKhau.Size = new System.Drawing.Size(368, 44);
            this.khungMatKhau.TabIndex = 1;
            //
            // txtMatKhau
            //
            this.txtMatKhau.BackColor = System.Drawing.Color.White;
            this.txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtMatKhau.GoiY = "Nhập mật khẩu";
            this.txtMatKhau.Location = new System.Drawing.Point(40, 12);
            this.txtMatKhau.MaxLength = 100;
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(316, 19);
            this.txtMatKhau.TabIndex = 0;
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.txtMatKhau.TextChanged += new System.EventHandler(this.XoaLoi);
            //
            // chkHienMatKhau
            //
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHienMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.chkHienMatKhau.Location = new System.Drawing.Point(57, 314);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Size = new System.Drawing.Size(115, 21);
            this.chkHienMatKhau.TabIndex = 2;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            //
            // lblLoi
            //
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblLoi.Location = new System.Drawing.Point(56, 340);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(368, 40);
            this.lblLoi.TabIndex = 14;
            this.lblLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLoi.UseMnemonic = false;
            //
            // btnDangNhap
            //
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangNhap.Location = new System.Drawing.Point(56, 386);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(368, 46);
            this.btnDangNhap.TabIndex = 3;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            //
            // lblGoiY
            //
            this.lblGoiY.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGoiY.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblGoiY.Location = new System.Drawing.Point(56, 446);
            this.lblGoiY.Name = "lblGoiY";
            this.lblGoiY.Size = new System.Drawing.Size(368, 22);
            this.lblGoiY.TabIndex = 15;
            this.lblGoiY.Text = "Tài khoản mẫu: admin / admin123";
            this.lblGoiY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // FrmDangNhap
            //
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(880, 540);
            this.Controls.Add(this.pnlDangNhap);
            this.Controls.Add(this.pnlThuongHieu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập — Quản lý nhân viên nhà hàng";
            this.pnlDangNhap.ResumeLayout(false);
            this.pnlDangNhap.PerformLayout();
            this.khungTen.ResumeLayout(false);
            this.khungTen.PerformLayout();
            this.khungMatKhau.ResumeLayout(false);
            this.khungMatKhau.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlThuongHieu;
        private System.Windows.Forms.Panel pnlDangNhap;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnDong;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblChaoMung;
        private System.Windows.Forms.Label lblTen;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungTen;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtTen;
        private System.Windows.Forms.Label lblMatKhau;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungMatKhau;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private System.Windows.Forms.Label lblLoi;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnDangNhap;
        private System.Windows.Forms.Label lblGoiY;
    }
}
