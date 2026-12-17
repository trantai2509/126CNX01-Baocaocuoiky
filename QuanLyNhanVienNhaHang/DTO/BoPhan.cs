namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>Bộ phận — tương ứng một phần tử &lt;BoPhan MaBP=".."&gt; trong BoPhan.xml.</summary>
    public class BoPhan
    {
        /// <summary>Mã bộ phận (khóa chính, thuộc tính XML), ví dụ BP01.</summary>
        public string MaBP { get; set; }

        public string TenBoPhan { get; set; }

        /// <summary>Không bắt buộc.</summary>
        public string MoTa { get; set; }

        /// <summary>Mã nhân viên làm trưởng bộ phận (không bắt buộc).</summary>
        public string MaTruongBoPhan { get; set; }

        // ===================== Thuộc tính hiển thị (KHÔNG lưu vào XML) =====================

        /// <summary>Họ tên trưởng bộ phận — do tầng BUS điền.</summary>
        public string TenTruongBoPhan { get; set; }

        /// <summary>Số nhân viên đang làm trong bộ phận — do tầng BUS điền.</summary>
        public int SoNhanVien { get; set; }

        public BoPhan SaoChep()
        {
            return (BoPhan)MemberwiseClone();
        }

        public override string ToString()
        {
            return TenBoPhan;
        }
    }
}
