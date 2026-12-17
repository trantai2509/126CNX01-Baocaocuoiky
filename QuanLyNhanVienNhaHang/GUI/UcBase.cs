using System;
using System.ComponentModel;
using System.Windows.Forms;
using QuanLyNhanVienNhaHang.BUS;

namespace QuanLyNhanVienNhaHang.GUI
{
    /// <summary>
    /// Lớp cơ sở cho mọi màn hình chức năng được nạp vào vùng nội dung của FrmMain.
    /// Không khai báo abstract để trình thiết kế (Designer) của Visual Studio mở được các lớp con.
    /// </summary>
    public class UcBase : UserControl
    {
        /// <summary>Khởi tạo màn hình, bật vẽ đệm đôi để chuyển màn hình không bị nháy.</summary>
        public UcBase()
        {
            DoubleBuffered = true;
        }

        /// <summary>Tiêu đề hiển thị trên thanh đầu trang của FrmMain.</summary>
        [Browsable(false)]
        public virtual string TieuDe
        {
            get { return ""; }
        }

        /// <summary>Dòng mô tả ngắn dưới tiêu đề.</summary>
        [Browsable(false)]
        public virtual string MoTa
        {
            get { return ""; }
        }

        /// <summary>Nạp (lại) dữ liệu — FrmMain gọi mỗi khi màn hình được hiển thị.</summary>
        public virtual void TaiDuLieu()
        {
        }

        /// <summary>Đang chạy trong trình thiết kế của Visual Studio (không được đọc dữ liệu XML).</summary>
        protected bool LaCheDoThietKe
        {
            get { return LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode; }
        }

        /// <summary>Màn hình yêu cầu FrmMain chuyển sang chức năng khác (mã trong ChucNang).</summary>
        public event EventHandler<string> YeuCauChuyenManHinh;

        /// <summary>Yêu cầu FrmMain mở chức năng khác (mã trong BUS.ChucNang).</summary>
        protected void ChuyenManHinh(string chucNang)
        {
            EventHandler<string> h = YeuCauChuyenManHinh;
            if (h != null) h(this, chucNang);
        }

        /// <summary>
        /// Chạy một thao tác (thường là gọi BUS) trong try/catch: lỗi → <see cref="ThongBao.Loi(Exception)"/>;
        /// thành công → toast <paramref name="thongBaoThanhCong"/> (nếu khác rỗng). Trả về true khi thành công.
        /// </summary>
        protected bool ThucHien(Action hanhDong, string thongBaoThanhCong = null)
        {
            if (hanhDong == null) return false;
            Cursor cu = Cursor.Current;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                hanhDong();
                Cursor.Current = cu;
                if (!string.IsNullOrEmpty(thongBaoThanhCong)) ThongBao.ThanhCong(thongBaoThanhCong);
                return true;
            }
            catch (Exception ex)
            {
                Cursor.Current = cu;
                ThongBao.Loi(ex);
                return false;
            }
        }

        /// <summary>Người dùng hiện tại có quyền thêm/sửa/xóa trong chức năng này không.</summary>
        protected bool DuocSua(string chucNang)
        {
            return PhienDangNhap.CoQuyenSua(chucNang);
        }
    }
}
