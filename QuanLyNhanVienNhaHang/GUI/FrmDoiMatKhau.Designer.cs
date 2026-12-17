namespace QuanLyNhanVienNhaHang.GUI
{
    partial class FrmDoiMatKhau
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
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.btnDong = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.lblMatKhauCu = new System.Windows.Forms.Label();
            this.khungCu = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtMatKhauCu = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.lblMatKhauMoi = new System.Windows.Forms.Label();
            this.khungMoi = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtMatKhauMoi = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.lblNhapLai = new System.Windows.Forms.Label();
            this.khungNhapLai = new QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap();
            this.txtNhapLai = new QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.lblLoi = new System.Windows.Forms.Label();
            this.pnlChan = new System.Windows.Forms.Panel();
            this.btnHuy = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnLuu = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.khungCu.SuspendLayout();
            this.khungMoi.SuspendLayout();
            this.khungNhapLai.SuspendLayout();
            this.pnlChan.SuspendLayout();
            this.SuspendLayout();
            //
            // logo
            //
            this.logo.BieuTuong = "";
            this.logo.BoGoc = 12;
            this.logo.Location = new System.Drawing.Point(28, 28);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(44, 44);
            this.logo.TabIndex = 10;
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(84, 25);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(130, 25);
            this.lblTieuDe.TabIndex = 11;
            this.lblTieuDe.Text = "Đổi mật khẩu";
            this.lblTieuDe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // lblTaiKhoan
            //
            this.lblTaiKhoan.AutoEllipsis = true;
            this.lblTaiKhoan.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTaiKhoan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblTaiKhoan.Location = new System.Drawing.Point(86, 52);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.Size = new System.Drawing.Size(330, 20);
            this.lblTaiKhoan.TabIndex = 12;
            this.lblTaiKhoan.Text = "Tài khoản:";
            this.lblTaiKhoan.UseMnemonic = false;
            this.lblTaiKhoan.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // btnDong
            //
            this.btnDong.BieuTuong = "";
            this.btnDong.CoBieuTuong = 9F;
            this.btnDong.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Trong;
            this.btnDong.Location = new System.Drawing.Point(416, 12);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(32, 32);
            this.btnDong.TabIndex = 9;
            this.btnDong.TabStop = false;
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            //
            // lblMatKhauCu
            //
            this.lblMatKhauCu.AutoSize = true;
            this.lblMatKhauCu.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatKhauCu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMatKhauCu.Location = new System.Drawing.Point(27, 98);
            this.lblMatKhauCu.Name = "lblMatKhauCu";
            this.lblMatKhauCu.Size = new System.Drawing.Size(115, 17);
            this.lblMatKhauCu.TabIndex = 13;
            this.lblMatKhauCu.Text = "Mật khẩu hiện tại";
            //
            // khungCu
            //
            this.khungCu.BieuTuong = "";
            this.khungCu.Controls.Add(this.txtMatKhauCu);
            this.khungCu.Location = new System.Drawing.Point(28, 122);
            this.khungCu.Name = "khungCu";
            this.khungCu.Size = new System.Drawing.Size(404, 42);
            this.khungCu.TabIndex = 0;
            //
            // txtMatKhauCu
            //
            this.txtMatKhauCu.BackColor = System.Drawing.Color.White;
            this.txtMatKhauCu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhauCu.GoiY = "Nhập mật khẩu đang dùng";
            this.txtMatKhauCu.Location = new System.Drawing.Point(40, 12);
            this.txtMatKhauCu.MaxLength = 100;
            this.txtMatKhauCu.Name = "txtMatKhauCu";
            this.txtMatKhauCu.Size = new System.Drawing.Size(352, 18);
            this.txtMatKhauCu.TabIndex = 0;
            this.txtMatKhauCu.UseSystemPasswordChar = true;
            this.txtMatKhauCu.TextChanged += new System.EventHandler(this.XoaLoi);
            //
            // lblMatKhauMoi
            //
            this.lblMatKhauMoi.AutoSize = true;
            this.lblMatKhauMoi.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatKhauMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblMatKhauMoi.Location = new System.Drawing.Point(27, 178);
            this.lblMatKhauMoi.Name = "lblMatKhauMoi";
            this.lblMatKhauMoi.Size = new System.Drawing.Size(91, 17);
            this.lblMatKhauMoi.TabIndex = 14;
            this.lblMatKhauMoi.Text = "Mật khẩu mới";
            //
            // khungMoi
            //
            this.khungMoi.BieuTuong = "";
            this.khungMoi.Controls.Add(this.txtMatKhauMoi);
            this.khungMoi.Location = new System.Drawing.Point(28, 202);
            this.khungMoi.Name = "khungMoi";
            this.khungMoi.Size = new System.Drawing.Size(404, 42);
            this.khungMoi.TabIndex = 1;
            //
            // txtMatKhauMoi
            //
            this.txtMatKhauMoi.BackColor = System.Drawing.Color.White;
            this.txtMatKhauMoi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMatKhauMoi.GoiY = "Nhập mật khẩu mới";
            this.txtMatKhauMoi.Location = new System.Drawing.Point(40, 12);
            this.txtMatKhauMoi.MaxLength = 100;
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(352, 18);
            this.txtMatKhauMoi.TabIndex = 0;
            this.txtMatKhauMoi.UseSystemPasswordChar = true;
            this.txtMatKhauMoi.TextChanged += new System.EventHandler(this.XoaLoi);
            //
            // lblNhapLai
            //
            this.lblNhapLai.AutoSize = true;
            this.lblNhapLai.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNhapLai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblNhapLai.Location = new System.Drawing.Point(27, 258);
            this.lblNhapLai.Name = "lblNhapLai";
            this.lblNhapLai.Size = new System.Drawing.Size(148, 17);
            this.lblNhapLai.TabIndex = 15;
            this.lblNhapLai.Text = "Nhập lại mật khẩu mới";
            //
            // khungNhapLai
            //
            this.khungNhapLai.BieuTuong = "";
            this.khungNhapLai.Controls.Add(this.txtNhapLai);
            this.khungNhapLai.Location = new System.Drawing.Point(28, 282);
            this.khungNhapLai.Name = "khungNhapLai";
            this.khungNhapLai.Size = new System.Drawing.Size(404, 42);
            this.khungNhapLai.TabIndex = 2;
            //
            // txtNhapLai
            //
            this.txtNhapLai.BackColor = System.Drawing.Color.White;
            this.txtNhapLai.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNhapLai.GoiY = "Nhập lại mật khẩu mới";
            this.txtNhapLai.Location = new System.Drawing.Point(40, 12);
            this.txtNhapLai.MaxLength = 100;
            this.txtNhapLai.Name = "txtNhapLai";
            this.txtNhapLai.Size = new System.Drawing.Size(352, 18);
            this.txtNhapLai.TabIndex = 0;
            this.txtNhapLai.UseSystemPasswordChar = true;
            this.txtNhapLai.TextChanged += new System.EventHandler(this.XoaLoi);
            //
            // chkHienMatKhau
            //
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHienMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkHienMatKhau.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.chkHienMatKhau.Location = new System.Drawing.Point(29, 334);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Size = new System.Drawing.Size(115, 21);
            this.chkHienMatKhau.TabIndex = 3;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            //
            // lblLoi
            //
            this.lblLoi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblLoi.Location = new System.Drawing.Point(28, 360);
            this.lblLoi.Name = "lblLoi";
            this.lblLoi.Size = new System.Drawing.Size(404, 40);
            this.lblLoi.TabIndex = 16;
            this.lblLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLoi.UseMnemonic = false;
            //
            // pnlChan
            //
            this.pnlChan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlChan.Controls.Add(this.btnHuy);
            this.pnlChan.Controls.Add(this.btnLuu);
            this.pnlChan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChan.Location = new System.Drawing.Point(1, 414);
            this.pnlChan.Name = "pnlChan";
            this.pnlChan.Size = new System.Drawing.Size(458, 72);
            this.pnlChan.TabIndex = 4;
            this.pnlChan.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChan_Paint);
            this.pnlChan.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // btnHuy
            //
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnHuy.Location = new System.Drawing.Point(170, 16);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 40);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            //
            // btnLuu
            //
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLuu.BieuTuong = "";
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Location = new System.Drawing.Point(280, 16);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(154, 40);
            this.btnLuu.TabIndex = 0;
            this.btnLuu.Text = "Lưu thay đổi";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // FrmDoiMatKhau
            //
            this.AcceptButton = this.btnLuu;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(460, 487);
            this.Controls.Add(this.pnlChan);
            this.Controls.Add(this.lblLoi);
            this.Controls.Add(this.chkHienMatKhau);
            this.Controls.Add(this.khungNhapLai);
            this.Controls.Add(this.lblNhapLai);
            this.Controls.Add(this.khungMoi);
            this.Controls.Add(this.lblMatKhauMoi);
            this.Controls.Add(this.khungCu);
            this.Controls.Add(this.lblMatKhauCu);
            this.Controls.Add(this.btnDong);
            this.Controls.Add(this.lblTaiKhoan);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.logo);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmDoiMatKhau";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Đổi mật khẩu";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            this.khungCu.ResumeLayout(false);
            this.khungCu.PerformLayout();
            this.khungMoi.ResumeLayout(false);
            this.khungMoi.PerformLayout();
            this.khungNhapLai.ResumeLayout(false);
            this.khungNhapLai.PerformLayout();
            this.pnlChan.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private QuanLyNhanVienNhaHang.GUI.Controls.LogoBox logo;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTaiKhoan;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnDong;
        private System.Windows.Forms.Label lblMatKhauCu;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungCu;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtMatKhauCu;
        private System.Windows.Forms.Label lblMatKhauMoi;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungMoi;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtMatKhauMoi;
        private System.Windows.Forms.Label lblNhapLai;
        private QuanLyNhanVienNhaHang.GUI.Controls.KhungNhap khungNhapLai;
        private QuanLyNhanVienNhaHang.GUI.Controls.PlaceholderTextBox txtNhapLai;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private System.Windows.Forms.Label lblLoi;
        private System.Windows.Forms.Panel pnlChan;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnHuy;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnLuu;
    }
}
