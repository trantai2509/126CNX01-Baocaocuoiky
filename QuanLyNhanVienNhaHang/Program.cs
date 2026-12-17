using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.GUI;

namespace QuanLyNhanVienNhaHang
{
    internal static class Program
    {
        /// <summary>
        /// Điểm vào ứng dụng. Luồng: khởi tạo ngữ cảnh XML → đảm bảo dữ liệu ban đầu →
        /// kiểm tra toàn vẹn XSD → Đăng nhập → Cửa sổ chính (đăng xuất thì quay lại đăng nhập).
        /// </summary>
        [STAThread]
        private static void Main()
        {
            var vi = new CultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = vi;
            Thread.CurrentThread.CurrentUICulture = vi;
            CultureInfo.DefaultThreadCurrentCulture = vi;
            CultureInfo.DefaultThreadCurrentUICulture = vi;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => XuLyLoiChung(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => XuLyLoiChung(e.ExceptionObject as Exception);

            try
            {
                XmlDataContext.KhoiTao(AppDomain.CurrentDomain.BaseDirectory);
                DuLieuMauBUS.DamBaoDuLieuBanDau();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể khởi tạo dữ liệu XML:\n\n" + ex.Message, "Lỗi khởi động",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CanhBaoToanVenDuLieu();

            while (true)
            {
                using (var dangNhap = new FrmDangNhap())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK) return;
                }

                bool dangXuat;
                using (var chinh = new FrmMain())
                {
                    Application.Run(chinh);
                    dangXuat = chinh.DangXuat;
                }

                PhienDangNhap.KetThuc();
                if (!dangXuat) return;
            }
        }

        /// <summary>Kiểm tra mọi file dữ liệu theo XSD khi khởi động; có lỗi thì cảnh báo (vẫn cho chạy tiếp).</summary>
        private static void CanhBaoToanVenDuLieu()
        {
            Dictionary<string, List<LoiXml>> loi;
            try
            {
                loi = XmlDataContext.Current.KiemTraToanBo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (loi.Count == 0) return;

            var sb = new StringBuilder("Một số file dữ liệu không hợp lệ theo lược đồ XSD:\n");
            foreach (KeyValuePair<string, List<LoiXml>> muc in loi)
            {
                sb.AppendLine();
                sb.AppendLine("• " + muc.Key + " (" + muc.Value.Count + " lỗi)");
                foreach (LoiXml l in muc.Value.Take(3)) sb.AppendLine("    - " + l);
            }
            sb.AppendLine();
            sb.Append("Bạn có thể kiểm tra chi tiết và sửa trong màn hình \"Công cụ XML\" hoặc phục hồi từ bản sao lưu.");
            MessageBox.Show(sb.ToString(), "Cảnh báo toàn vẹn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void XuLyLoiChung(Exception ex)
        {
            if (ex == null) return;
            string thongDiep = ex is BusinessException || ex is XmlDataException
                ? ex.Message
                : "Đã xảy ra lỗi không mong muốn:\n\n" + ex.Message + "\n\n" + ex.GetType().FullName;
            MessageBox.Show(thongDiep, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
