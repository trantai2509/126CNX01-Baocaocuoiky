namespace QuanLyNhanVienNhaHang.GUI
{
    partial class FrmHopThoai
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
            this.pnlBieuTuong = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlCuon = new System.Windows.Forms.Panel();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.pnlChan = new System.Windows.Forms.Panel();
            this.btnHuy = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.btnDongY = new QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton();
            this.pnlCuon.SuspendLayout();
            this.pnlChan.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlBieuTuong
            //
            this.pnlBieuTuong.BackColor = System.Drawing.Color.White;
            this.pnlBieuTuong.Location = new System.Drawing.Point(28, 28);
            this.pnlBieuTuong.Name = "pnlBieuTuong";
            this.pnlBieuTuong.Size = new System.Drawing.Size(44, 44);
            this.pnlBieuTuong.TabIndex = 0;
            this.pnlBieuTuong.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBieuTuong_Paint);
            this.pnlBieuTuong.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // lblTieuDe
            //
            this.lblTieuDe.AutoEllipsis = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTieuDe.Location = new System.Drawing.Point(88, 26);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(344, 28);
            this.lblTieuDe.TabIndex = 1;
            this.lblTieuDe.Text = "Thông báo";
            this.lblTieuDe.UseMnemonic = false;
            this.lblTieuDe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // pnlCuon
            //
            this.pnlCuon.AutoScroll = true;
            this.pnlCuon.BackColor = System.Drawing.Color.White;
            this.pnlCuon.Controls.Add(this.lblNoiDung);
            this.pnlCuon.Location = new System.Drawing.Point(88, 58);
            this.pnlCuon.Name = "pnlCuon";
            this.pnlCuon.Size = new System.Drawing.Size(344, 40);
            this.pnlCuon.TabIndex = 2;
            this.pnlCuon.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // lblNoiDung
            //
            this.lblNoiDung.AutoSize = true;
            this.lblNoiDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblNoiDung.Location = new System.Drawing.Point(0, 0);
            this.lblNoiDung.MaximumSize = new System.Drawing.Size(344, 0);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(66, 19);
            this.lblNoiDung.TabIndex = 0;
            this.lblNoiDung.Text = "Nội dung";
            this.lblNoiDung.UseMnemonic = false;
            this.lblNoiDung.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // pnlChan
            //
            this.pnlChan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlChan.Controls.Add(this.btnHuy);
            this.pnlChan.Controls.Add(this.btnDongY);
            this.pnlChan.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChan.Location = new System.Drawing.Point(1, 127);
            this.pnlChan.Name = "pnlChan";
            this.pnlChan.Size = new System.Drawing.Size(458, 68);
            this.pnlChan.TabIndex = 3;
            this.pnlChan.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChan_Paint);
            this.pnlChan.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            //
            // btnHuy
            //
            this.btnHuy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnHuy.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHuy.Kieu = QuanLyNhanVienNhaHang.GUI.Controls.KieuNut.Phu;
            this.btnHuy.Location = new System.Drawing.Point(204, 14);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(100, 40);
            this.btnHuy.TabIndex = 1;
            this.btnHuy.Text = "Hủy";
            //
            // btnDongY
            //
            this.btnDongY.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDongY.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnDongY.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDongY.Location = new System.Drawing.Point(314, 14);
            this.btnDongY.Name = "btnDongY";
            this.btnDongY.Size = new System.Drawing.Size(120, 40);
            this.btnDongY.TabIndex = 0;
            this.btnDongY.Text = "Đồng ý";
            //
            // FrmHopThoai
            //
            this.AcceptButton = this.btnDongY;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnHuy;
            this.ClientSize = new System.Drawing.Size(460, 196);
            this.Controls.Add(this.pnlChan);
            this.Controls.Add(this.pnlCuon);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.pnlBieuTuong);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmHopThoai";
            this.Padding = new System.Windows.Forms.Padding(1);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thông báo";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.KeoCuaSo_MouseDown);
            this.pnlCuon.ResumeLayout(false);
            this.pnlCuon.PerformLayout();
            this.pnlChan.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBieuTuong;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlCuon;
        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.Panel pnlChan;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnHuy;
        private QuanLyNhanVienNhaHang.GUI.Controls.RoundedButton btnDongY;
    }
}
