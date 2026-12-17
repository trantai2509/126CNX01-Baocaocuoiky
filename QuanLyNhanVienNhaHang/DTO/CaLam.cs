using System;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>
    /// Ca làm việc (sáng, chiều, tối...) — tương ứng &lt;CaLam MaCa=".."&gt; trong CaLam.xml.
    /// Ca có giờ kết thúc nhỏ hơn hoặc bằng giờ bắt đầu được hiểu là ca qua đêm (kết thúc ngày hôm sau).
    /// </summary>
    public class CaLam
    {
        public CaLam()
        {
            HeSoLuong = 1m;
            SoNguoiToiDa = 10;
            MauHienThi = "#F59E0B";
        }

        /// <summary>Mã ca (khóa chính, thuộc tính XML), ví dụ CA01.</summary>
        public string MaCa { get; set; }

        public string TenCa { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }

        /// <summary>Hệ số lương của ca (1.0 = bình thường; 1.3 = ca đêm được cộng 30%).</summary>
        public decimal HeSoLuong { get; set; }

        /// <summary>Số nhân viên tối đa được phân vào ca trong một ngày.</summary>
        public int SoNguoiToiDa { get; set; }

        /// <summary>Màu hiển thị dạng #RRGGBB.</summary>
        public string MauHienThi { get; set; }

        /// <summary>Không bắt buộc.</summary>
        public string MoTa { get; set; }

        // ===================== Thuộc tính tính toán =====================

        /// <summary>Ca kéo dài qua nửa đêm.</summary>
        public bool QuaDem { get { return GioKetThuc <= GioBatDau; } }

        /// <summary>Thời lượng ca tính bằng giờ (ví dụ 8).</summary>
        public decimal ThoiLuongGio
        {
            get
            {
                TimeSpan d = GioKetThuc - GioBatDau;
                if (d <= TimeSpan.Zero) d += TimeSpan.FromDays(1);
                return (decimal)d.TotalHours;
            }
        }

        /// <summary>"06:00 – 14:00" hoặc "22:00 – 06:00 (+1)".</summary>
        public string KhungGio
        {
            get { return DinhDang.Gio(GioBatDau) + " – " + DinhDang.Gio(GioKetThuc) + (QuaDem ? " (+1)" : ""); }
        }

        public CaLam SaoChep()
        {
            return (CaLam)MemberwiseClone();
        }

        public override string ToString()
        {
            return TenCa + " (" + KhungGio + ")";
        }
    }
}
