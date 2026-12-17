using System;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>
    /// Phân ca: nhân viên MaNV làm ca MaCa vào ngày Ngay —
    /// tương ứng &lt;PhanCa MaPC=".." MaNV=".." MaCa=".." Ngay="yyyy-MM-dd"&gt; trong PhanCa.xml.
    /// </summary>
    public class PhanCa
    {
        /// <summary>Mã phân ca (khóa chính), ví dụ PC000001.</summary>
        public string MaPC { get; set; }

        public string MaNV { get; set; }
        public string MaCa { get; set; }

        /// <summary>Ngày làm việc (ngày bắt đầu ca, phần giờ luôn = 0).</summary>
        public DateTime Ngay { get; set; }

        /// <summary>Không bắt buộc.</summary>
        public string GhiChu { get; set; }

        public PhanCa SaoChep()
        {
            return (PhanCa)MemberwiseClone();
        }
    }
}
