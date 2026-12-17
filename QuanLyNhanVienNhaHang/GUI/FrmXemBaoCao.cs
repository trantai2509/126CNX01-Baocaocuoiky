using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Cửa sổ xem báo cáo HTML (kết quả biến đổi XSLT) bằng WebBrowser, kèm thanh công cụ:
    /// In, Xem trước khi in, Lưu thành file, Mở bằng trình duyệt, Đóng.
    /// </summary>
    public partial class FrmXemBaoCao : Form
    {
        private readonly string _tieuDe = "";
        private readonly string _duongDan = "";

        /// <summary>Khởi tạo cửa sổ trống (dùng cho trình thiết kế).</summary>
        public FrmXemBaoCao()
        {
            InitializeComponent();
        }

        /// <summary>Khởi tạo cửa sổ xem file HTML <paramref name="duongDanHtml"/> với tiêu đề <paramref name="tieuDe"/>.</summary>
        public FrmXemBaoCao(string tieuDe, string duongDanHtml)
            : this()
        {
            _tieuDe = tieuDe ?? "";
            _duongDan = duongDanHtml ?? "";
            Text = _tieuDe.Length > 0 ? "Xem báo cáo — " + _tieuDe : "Xem báo cáo";
            lblTieuDe.Text = _tieuDe.Length > 0 ? _tieuDe : "Báo cáo";
            lblDuongDan.Text = _duongDan;
        }

        /// <summary>Tiêu đề báo cáo.</summary>
        [Browsable(false)]
        public string TieuDeBaoCao
        {
            get { return _tieuDe; }
        }

        /// <summary>Đường dẫn file HTML đang xem.</summary>
        [Browsable(false)]
        public string DuongDanHtml
        {
            get { return _duongDan; }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            bool coFile = _duongDan.Length > 0 && File.Exists(_duongDan);
            btnIn.Enabled = false;
            btnXemTruoc.Enabled = false;
            btnLuuFile.Enabled = coFile;
            btnTrinhDuyet.Enabled = coFile;
            if (!coFile)
            {
                lblDuongDan.Text = "Không tìm thấy file báo cáo: " + _duongDan;
                lblDuongDan.ForeColor = Theme.Danger;
                return;
            }
            try
            {
                webBaoCao.Navigate(new Uri(Path.GetFullPath(_duongDan)));
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void webBaoCao_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            btnIn.Enabled = true;
            btnXemTruoc.Enabled = true;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            try
            {
                webBaoCao.ShowPrintDialog();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnXemTruoc_Click(object sender, EventArgs e)
        {
            try
            {
                webBaoCao.ShowPrintPreviewDialog();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnLuuFile_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog d = new SaveFileDialog())
                {
                    d.Title = "Lưu báo cáo thành file";
                    d.Filter = "Trang web HTML (*.html)|*.html|Tất cả các file (*.*)|*.*";
                    d.FileName = Path.GetFileName(_duongDan);
                    d.DefaultExt = "html";
                    d.AddExtension = true;
                    d.OverwritePrompt = true;
                    if (d.ShowDialog(this) != DialogResult.OK) return;
                    if (!string.Equals(Path.GetFullPath(d.FileName), Path.GetFullPath(_duongDan), StringComparison.OrdinalIgnoreCase))
                        File.Copy(_duongDan, d.FileName, true);
                    ThongBao.ThanhCong("Đã lưu báo cáo: " + Path.GetFileName(d.FileName));
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnTrinhDuyet_Click(object sender, EventArgs e)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo(Path.GetFullPath(_duongDan));
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.P) && btnIn.Enabled)
            {
                btnIn.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void pnlCongCu_Paint(object sender, PaintEventArgs e)
        {
            using (Pen p = new Pen(Theme.Border))
            {
                e.Graphics.DrawLine(p, 0, pnlCongCu.Height - 1, pnlCongCu.Width, pnlCongCu.Height - 1);
            }
        }
    }
}
