namespace QuanLyNhanVienNhaHang.GUI
{
    partial class FrmToast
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
            this.components = new System.ComponentModel.Container();
            this.lblNoiDung = new System.Windows.Forms.Label();
            this.tmrHieuUng = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // lblNoiDung
            //
            this.lblNoiDung.AutoEllipsis = true;
            this.lblNoiDung.BackColor = System.Drawing.Color.White;
            this.lblNoiDung.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblNoiDung.Location = new System.Drawing.Point(62, 0);
            this.lblNoiDung.Name = "lblNoiDung";
            this.lblNoiDung.Size = new System.Drawing.Size(280, 64);
            this.lblNoiDung.TabIndex = 0;
            this.lblNoiDung.Text = "Đã lưu thành công.";
            this.lblNoiDung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNoiDung.UseMnemonic = false;
            this.lblNoiDung.Click += new System.EventHandler(this.DongToast_Click);
            //
            // tmrHieuUng
            //
            this.tmrHieuUng.Interval = 15;
            this.tmrHieuUng.Tick += new System.EventHandler(this.tmrHieuUng_Tick);
            //
            // FrmToast
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(360, 64);
            this.ControlBox = false;
            this.Controls.Add(this.lblNoiDung);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmToast";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Thông báo";
            this.Click += new System.EventHandler(this.DongToast_Click);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblNoiDung;
        private System.Windows.Forms.Timer tmrHieuUng;
    }
}
