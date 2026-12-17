using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuanLyNhanVienNhaHang.GUI.Controls
{
    /// <summary>
    /// Ô nhập có dòng gợi ý mờ (cue banner, thông điệp EM_SETCUEBANNER của Windows) hiển thị khi ô trống.
    /// Đặt trong <see cref="KhungNhap"/> để có viền bo góc và biểu tượng.
    /// </summary>
    [ToolboxItem(true)]
    public class PlaceholderTextBox : TextBox
    {
        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private string _goiY = "";
        private bool _hienKhiCoTieuDiem = true;

        /// <summary>Dòng gợi ý hiển thị khi ô trống (không áp dụng cho ô nhiều dòng).</summary>
        [Category("Giao diện"), DefaultValue(""), Localizable(true), Description("Dòng gợi ý mờ khi ô trống.")]
        public string GoiY
        {
            get { return _goiY; }
            set
            {
                _goiY = value ?? "";
                CapNhatGoiY();
            }
        }

        /// <summary>Vẫn hiển thị gợi ý khi ô đang có con trỏ nhập (mặc định true).</summary>
        [Category("Giao diện"), DefaultValue(true)]
        public bool HienGoiYKhiCoTieuDiem
        {
            get { return _hienKhiCoTieuDiem; }
            set
            {
                _hienKhiCoTieuDiem = value;
                CapNhatGoiY();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            CapNhatGoiY();
        }

        private void CapNhatGoiY()
        {
            if (!IsHandleCreated) return;
            try
            {
                SendMessage(Handle, EM_SETCUEBANNER, (IntPtr)(_hienKhiCoTieuDiem ? 1 : 0), _goiY ?? "");
            }
            catch (Exception)
            {
                // Không có visual styles: bỏ qua dòng gợi ý.
            }
        }
    }
}
