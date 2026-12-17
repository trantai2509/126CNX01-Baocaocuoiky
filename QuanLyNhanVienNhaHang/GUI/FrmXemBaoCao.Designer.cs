namespace QuanLyNhanVienNhaHang.GUI
{
    partial class FrmXemBaoCao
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
            this.pnlCongCu = new System.Windows.Forms.Panel();
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.logo = new QuanLyNhanVienNhaHang.GUI.Controls.LogoBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblDuongDan = new System.Windows.Forms.Label();
            this.flpNut = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDong = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnTrinhDuyet = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnLuuFile = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnXemTruoc = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnIn = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.pnlKhung = new System.Windows.Forms.Panel();
            this.webBaoCao = new System.Windows.Forms.WebBrowser();
            this.pnlCongCu.SuspendLayout();
            this.pnlTieuDe.SuspendLayout();
            this.flpNut.SuspendLayout();
            this.pnlKhung.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlCongCu
            //
            this.pnlCongCu.BackColor = System.Drawing.Color.White;
            this.pnlCongCu.Controls.Add(this.pnlTieuDe);
            this.pnlCongCu.Controls.Add(this.flpNut);
            this.pnlCongCu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCongCu.Location = new System.Drawing.Point(0, 0);
            this.pnlCongCu.Name = "pnlCongCu";
            this.pnlCongCu.Padding = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.pnlCongCu.Size = new System.Drawing.Size(1180, 68);
            this.pnlCongCu.TabIndex = 0;
            this.pnlCongCu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlCongCu_Paint);
            //
            // pnlTieuDe
            //
            this.pnlTieuDe.Controls.Add(this.logo);
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Controls.Add(this.lblDuongDan);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(420, 67);
            this.pnlTieuDe.TabIndex = 0;
            //
            // logo
            //
            this.logo.BieuTuong = "";
            this.logo.Location = new System.Drawing.Point(20, 14);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(40, 40);
            this.logo.TabIndex = 0;
            //
            // lblTieuDe
            //
            this.lblTieuDe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(72, 12);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(340, 24);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "Báo cáo";
            this.lblTieuDe.UseMnemonic = false;
            //
            // lblDuongDan
            //
            this.lblDuongDan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDuongDan.AutoEllipsis = true;
            this.lblDuongDan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDuongDan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblDuongDan.Location = new System.Drawing.Point(73, 37);
            this.lblDuongDan.Name = "lblDuongDan";
            this.lblDuongDan.Size = new System.Drawing.Size(339, 18);
            this.lblDuongDan.TabIndex = 2;
            this.lblDuongDan.UseMnemonic = false;
            //
            // flpNut
            //
            this.flpNut.Controls.Add(this.btnDong);
            this.flpNut.Controls.Add(this.btnTrinhDuyet);
            this.flpNut.Controls.Add(this.btnLuuFile);
            this.flpNut.Controls.Add(this.btnXemTruoc);
            this.flpNut.Controls.Add(this.btnIn);
            this.flpNut.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpNut.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNut.Location = new System.Drawing.Point(420, 0);
            this.flpNut.Name = "flpNut";
            this.flpNut.Padding = new System.Windows.Forms.Padding(0, 14, 16, 0);
            this.flpNut.Size = new System.Drawing.Size(760, 67);
            this.flpNut.TabIndex = 1;
            this.flpNut.WrapContents = false;
            //
            // btnDong
            //
            this.btnDong.BieuTuong = "";
            this.btnDong.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Trong;
            this.btnDong.Location = new System.Drawing.Point(648, 14);
            this.btnDong.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(96, 40);
            this.btnDong.TabIndex = 4;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            //
            // btnTrinhDuyet
            //
            this.btnTrinhDuyet.BieuTuong = "";
            this.btnTrinhDuyet.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnTrinhDuyet.Location = new System.Drawing.Point(444, 14);
            this.btnTrinhDuyet.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnTrinhDuyet.Name = "btnTrinhDuyet";
            this.btnTrinhDuyet.Size = new System.Drawing.Size(196, 40);
            this.btnTrinhDuyet.TabIndex = 3;
            this.btnTrinhDuyet.Text = "Mở bằng trình duyệt";
            this.btnTrinhDuyet.Click += new System.EventHandler(this.btnTrinhDuyet_Click);
            //
            // btnLuuFile
            //
            this.btnLuuFile.BieuTuong = "";
            this.btnLuuFile.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnLuuFile.Location = new System.Drawing.Point(276, 14);
            this.btnLuuFile.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLuuFile.Name = "btnLuuFile";
            this.btnLuuFile.Size = new System.Drawing.Size(160, 40);
            this.btnLuuFile.TabIndex = 2;
            this.btnLuuFile.Text = "Lưu thành file...";
            this.btnLuuFile.Click += new System.EventHandler(this.btnLuuFile_Click);
            //
            // btnXemTruoc
            //
            this.btnXemTruoc.BieuTuong = "";
            this.btnXemTruoc.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnXemTruoc.Location = new System.Drawing.Point(104, 14);
            this.btnXemTruoc.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnXemTruoc.Name = "btnXemTruoc";
            this.btnXemTruoc.Size = new System.Drawing.Size(164, 40);
            this.btnXemTruoc.TabIndex = 1;
            this.btnXemTruoc.Text = "Xem trước khi in";
            this.btnXemTruoc.Click += new System.EventHandler(this.btnXemTruoc_Click);
            //
            // btnIn
            //
            this.btnIn.BieuTuong = "";
            this.btnIn.Location = new System.Drawing.Point(12, 14);
            this.btnIn.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnIn.Name = "btnIn";
            this.btnIn.Size = new System.Drawing.Size(84, 40);
            this.btnIn.TabIndex = 0;
            this.btnIn.Text = "In";
            this.btnIn.Click += new System.EventHandler(this.btnIn_Click);
            //
            // pnlKhung
            //
            this.pnlKhung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlKhung.Controls.Add(this.webBaoCao);
            this.pnlKhung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKhung.Location = new System.Drawing.Point(0, 68);
            this.pnlKhung.Name = "pnlKhung";
            this.pnlKhung.Padding = new System.Windows.Forms.Padding(16);
            this.pnlKhung.Size = new System.Drawing.Size(1180, 692);
            this.pnlKhung.TabIndex = 1;
            //
            // webBaoCao
            //
            this.webBaoCao.AllowWebBrowserDrop = false;
            this.webBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBaoCao.Location = new System.Drawing.Point(16, 16);
            this.webBaoCao.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBaoCao.Name = "webBaoCao";
            this.webBaoCao.ScriptErrorsSuppressed = true;
            this.webBaoCao.Size = new System.Drawing.Size(1148, 660);
            this.webBaoCao.TabIndex = 0;
            this.webBaoCao.DocumentCompleted += new System.Windows.Forms.WebBrowserDocumentCompletedEventHandler(this.webBaoCao_DocumentCompleted);
            //
            // FrmXemBaoCao
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.CancelButton = this.btnDong;
            this.ClientSize = new System.Drawing.Size(1180, 760);
            this.Controls.Add(this.pnlKhung);
            this.Controls.Add(this.pnlCongCu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(960, 560);
            this.Name = "FrmXemBaoCao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Xem báo cáo";
            this.pnlCongCu.ResumeLayout(false);
            this.pnlTieuDe.ResumeLayout(false);
            this.flpNut.ResumeLayout(false);
            this.pnlKhung.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCongCu;
        private System.Windows.Forms.Panel pnlTieuDe;
        private QuanLyNhanVienNhaHang.GUI.Controls.LogoBox logo;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblDuongDan;
        private System.Windows.Forms.FlowLayoutPanel flpNut;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnDong;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnTrinhDuyet;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnLuuFile;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnXemTruoc;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnIn;
        private System.Windows.Forms.Panel pnlKhung;
        private System.Windows.Forms.WebBrowser webBaoCao;
    }
}
