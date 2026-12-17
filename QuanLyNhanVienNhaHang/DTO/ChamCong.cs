using System;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>
    /// Bản ghi chấm công cho một ca đã phân — tương ứng &lt;ChamCong MaCC=".." MaPC=".." ...&gt;
    /// trong ChamCong.xml. Mỗi phân ca có tối đa một bản ghi chấm công.
    /// </summary>
    public class ChamCong
    {
        /// <summary>Mã chấm công (khóa chính), ví dụ CC000001.</summary>
        public string MaCC { get; set; }

        /// <summary>Mã phân ca được chấm công (duy nhất trong file).</summary>
        public string MaPC { get; set; }

        // Các trường sao chép từ phân ca để truy vấn nhanh bằng XPath.
        public string MaNV { get; set; }
        public string MaCa { get; set; }
        public DateTime Ngay { get; set; }

        /// <summary>Giờ vào (null khi nghỉ).</summary>
        public TimeSpan? GioVao { get; set; }

        /// <summary>Giờ ra (null khi nghỉ hoặc chưa chấm giờ ra).</summary>
        public TimeSpan? GioRa { get; set; }

        public TrangThaiChamCong TrangThai { get; set; }

        /// <summary>Số phút đến muộn so với giờ bắt đầu ca (số thực tế, kể cả trong thời gian cho phép).</summary>
        public int SoPhutMuon { get; set; }

        /// <summary>Số phút về sớm so với giờ kết thúc ca.</summary>
        public int SoPhutVeSom { get; set; }

        /// <summary>Số giờ làm trong khung ca (0 nếu chưa chấm giờ ra hoặc nghỉ).</summary>
        public decimal SoGioLam { get; set; }

        /// <summary>Số giờ tăng ca sau khi hết ca (làm tròn xuống bội số 0,5 giờ).</summary>
        public decimal SoGioTangCa { get; set; }

        /// <summary>Không bắt buộc.</summary>
        public string GhiChu { get; set; }

        public ChamCong SaoChep()
        {
            return (ChamCong)MemberwiseClone();
        }
    }
}
