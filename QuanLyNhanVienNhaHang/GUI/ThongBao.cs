using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DAL;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Thông báo cho người dùng: toast không chiếm tiêu điểm ở góc dưới phải (thành công / thông tin),
    /// hộp thoại có kiểu dáng riêng (cảnh báo / lỗi / xác nhận). Thay thế hoàn toàn MessageBox.
    /// </summary>
    public static class ThongBao
    {
        /// <summary>
        /// Chế độ tự động (kiểm thử, chụp màn hình): true = KHÔNG BAO GIỜ hiện giao diện
        /// (ghi ra Console.Error), <see cref="XacNhan(string, string)"/> trả về false.
        /// </summary>
        public static bool CheDoTuDong { get; set; }

        /// <summary>Toast màu xanh lá báo thao tác thành công (tự ẩn sau khoảng 2,5 giây).</summary>
        public static void ThanhCong(string noiDung)
        {
            HienToast(noiDung, LoaiHopThoai.ThanhCong);
        }

        /// <summary>Toast màu xanh dương báo thông tin (tự ẩn sau khoảng 2,5 giây).</summary>
        public static void ThongTin(string noiDung)
        {
            HienToast(noiDung, LoaiHopThoai.ThongTin);
        }

        /// <summary>Hộp thoại cảnh báo (một nút Đóng).</summary>
        public static void CanhBao(string noiDung)
        {
            HienHopThoai(noiDung, "Cảnh báo", LoaiHopThoai.CanhBao, false, null, false);
        }

        /// <summary>Hộp thoại lỗi với nội dung cho trước.</summary>
        public static void Loi(string noiDung)
        {
            HienHopThoai(noiDung, "Đã xảy ra lỗi", LoaiHopThoai.Loi, false, null, false);
        }

        /// <summary>
        /// Hộp thoại lỗi từ ngoại lệ: BusinessException / XmlDataException / XmlValidationException hiện đúng thông điệp;
        /// ngoại lệ khác hiện "Đã xảy ra lỗi không mong muốn:" kèm thông điệp.
        /// </summary>
        public static void Loi(Exception ex)
        {
            Exception goc = MoGoi(ex);
            if (goc != null) Debug.WriteLine(goc.ToString());
            if (CheDoTuDong && goc != null)
            {
                GhiConsole("LOI", TieuDeLoi(goc), MoTaLoi(goc) + Environment.NewLine + goc.GetType().FullName);
                return;
            }
            HienHopThoai(MoTaLoi(goc), TieuDeLoi(goc), LoaiHopThoai.Loi, false, null, false);
        }

        /// <summary>Hộp thoại xác nhận "Đồng ý" / "Hủy"; true khi người dùng chọn Đồng ý.</summary>
        public static bool XacNhan(string noiDung, string tieuDe = "Xác nhận")
        {
            return XacNhan(noiDung, tieuDe, "Đồng ý", false);
        }

        /// <summary>
        /// Hộp thoại xác nhận với chữ nút đồng ý tùy chọn; <paramref name="nguyHiem"/> = true tô nút đỏ
        /// và đặt tiêu điểm sẵn vào nút Hủy (dùng cho thao tác xóa).
        /// </summary>
        public static bool XacNhan(string noiDung, string tieuDe, string chuNutDongY, bool nguyHiem)
        {
            DialogResult kq = HienHopThoai(noiDung, string.IsNullOrEmpty(tieuDe) ? "Xác nhận" : tieuDe,
                LoaiHopThoai.XacNhan, true, chuNutDongY, nguyHiem);
            return kq == DialogResult.OK;
        }

        /// <summary>Chuỗi thông báo cho người dùng tương ứng với một ngoại lệ.</summary>
        public static string MoTaLoi(Exception ex)
        {
            Exception goc = MoGoi(ex);
            if (goc == null) return "Đã xảy ra lỗi không xác định.";
            if (goc is BusinessException || goc is XmlDataException) return goc.Message;
            return "Đã xảy ra lỗi không mong muốn:" + Environment.NewLine + goc.Message;
        }

        #region Nội bộ

        private static string TieuDeLoi(Exception ex)
        {
            if (ex is BusinessException) return "Không thể thực hiện";
            if (ex is XmlValidationException) return "Dữ liệu không hợp lệ theo XSD";
            if (ex is XmlDataException) return "Lỗi dữ liệu XML";
            return "Đã xảy ra lỗi";
        }

        private static Exception MoGoi(Exception ex)
        {
            Exception e = ex;
            int dem = 0;
            while (e != null && dem++ < 10)
            {
                if (e is TargetInvocationException && e.InnerException != null) { e = e.InnerException; continue; }
                if (e is TypeInitializationException && e.InnerException != null) { e = e.InnerException; continue; }
                AggregateException ag = e as AggregateException;
                if (ag != null && ag.InnerExceptions.Count == 1) { e = ag.InnerExceptions[0]; continue; }
                break;
            }
            return e;
        }

        private static void GhiConsole(string loai, string tieuDe, string noiDung)
        {
            try
            {
                Console.Error.WriteLine("[ThongBao:" + loai + "] " + (string.IsNullOrEmpty(tieuDe) ? "" : tieuDe + " - ") + noiDung);
            }
            catch (Exception)
            {
                // Không có console.
            }
        }

        private static DialogResult HienHopThoai(string noiDung, string tieuDe, LoaiHopThoai loai, bool coNutHuy,
            string chuNutDongY, bool nguyHiem)
        {
            if (CheDoTuDong)
            {
                GhiConsole(loai.ToString().ToUpperInvariant(), tieuDe, noiDung);
                return DialogResult.Cancel;
            }
            Form chu = LayFormDangHoatDong();
            if (chu != null && chu.InvokeRequired)
            {
                return (DialogResult)chu.Invoke(new Func<DialogResult>(() =>
                    HienHopThoaiTrenLuongGiaoDien(chu, noiDung, tieuDe, loai, coNutHuy, chuNutDongY, nguyHiem)));
            }
            return HienHopThoaiTrenLuongGiaoDien(chu, noiDung, tieuDe, loai, coNutHuy, chuNutDongY, nguyHiem);
        }

        private static DialogResult HienHopThoaiTrenLuongGiaoDien(Form chu, string noiDung, string tieuDe, LoaiHopThoai loai,
            bool coNutHuy, string chuNutDongY, bool nguyHiem)
        {
            using (FrmHopThoai f = new FrmHopThoai())
            {
                f.Loai = loai;
                f.TieuDe = tieuDe ?? "";
                f.CoNutHuy = coNutHuy;
                if (!string.IsNullOrEmpty(chuNutDongY)) f.ChuNutDongY = chuNutDongY;
                f.NutNguyHiem = nguyHiem;
                f.NoiDung = noiDung ?? "";
                if (chu != null && chu.Visible && !chu.IsDisposed)
                {
                    f.StartPosition = FormStartPosition.CenterParent;
                    return f.ShowDialog(chu);
                }
                f.StartPosition = FormStartPosition.CenterScreen;
                return f.ShowDialog();
            }
        }

        private static void HienToast(string noiDung, LoaiHopThoai loai)
        {
            if (CheDoTuDong)
            {
                GhiConsole(loai.ToString().ToUpperInvariant(), null, noiDung);
                return;
            }
            try
            {
                Form goc = LayFormGoc();
                if (goc != null && goc.InvokeRequired)
                {
                    goc.BeginInvoke(new Action(() => FrmToast.Hien(goc, noiDung, loai)));
                    return;
                }
                FrmToast.Hien(goc, noiDung, loai);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }

        /// <summary>Form đang hoạt động (bỏ qua toast); nếu không có thì lấy form hiển thị mở sau cùng.</summary>
        private static Form LayFormDangHoatDong()
        {
            Form f = Form.ActiveForm;
            if (f != null && !(f is FrmToast) && f.Visible) return f;
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Form x = Application.OpenForms[i];
                if (x != null && x.Visible && !(x is FrmToast) && !x.IsDisposed) return x;
            }
            return null;
        }

        /// <summary>
        /// Form gốc để gắn toast: ưu tiên form không phải hộp thoại modal (để toast còn hiển thị sau khi hộp thoại đóng).
        /// </summary>
        private static Form LayFormGoc()
        {
            Form dangHoatDong = LayFormDangHoatDong();
            if (dangHoatDong == null || !dangHoatDong.Modal) return dangHoatDong;
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                Form x = Application.OpenForms[i];
                if (x != null && x.Visible && !x.Modal && !(x is FrmToast) && !x.IsDisposed) return x;
            }
            return dangHoatDong;
        }

        #endregion
    }
}
