using System.Collections.Generic;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>Kết quả tính công cho một ca (đầu ra của QuyTac.TinhCong).</summary>
    public class KetQuaTinhCong
    {
        public TrangThaiChamCong TrangThai { get; set; }
        public int SoPhutMuon { get; set; }
        public int SoPhutVeSom { get; set; }
        public decimal SoGioLam { get; set; }
        public decimal SoGioTangCa { get; set; }
    }

    /// <summary>Kết quả của một thao tác hàng loạt (phân ca hàng loạt, sao chép lịch, điền chấm công...).</summary>
    public class KetQuaThaoTac
    {
        public KetQuaThaoTac()
        {
            ChiTiet = new List<string>();
        }

        public int SoThanhCong { get; set; }
        public int SoBoQua { get; set; }

        /// <summary>Lý do của từng mục bị bỏ qua (để hiển thị cho người dùng).</summary>
        public List<string> ChiTiet { get; private set; }

        public string TomTat
        {
            get
            {
                string s = "Thành công: " + SoThanhCong;
                if (SoBoQua > 0) s += " — Bỏ qua: " + SoBoQua;
                return s;
            }
        }
    }

    /// <summary>Các cảnh báo cần người dùng xác nhận trước khi tính lương một tháng.</summary>
    public class CanhBaoTinhLuong
    {
        public CanhBaoTinhLuong()
        {
            ChiTiet = new List<string>();
        }

        public int Thang { get; set; }
        public int Nam { get; set; }

        /// <summary>Tháng này đã có bảng lương (tính lại sẽ giữ thưởng/khấu trừ nhập tay).</summary>
        public bool DaTonTai { get; set; }

        public TrangThaiBangLuong? TrangThaiHienTai { get; set; }

        /// <summary>Số ca đã phân (ngày đã qua) nhưng chưa có bản ghi chấm công.</summary>
        public int SoCaChuaChamCong { get; set; }

        /// <summary>Số ca đã chấm giờ vào nhưng chưa chấm giờ ra.</summary>
        public int SoCaChuaChamGioRa { get; set; }

        /// <summary>Số nhân viên sẽ có trong bảng lương.</summary>
        public int SoNhanVienDuKien { get; set; }

        public List<string> ChiTiet { get; private set; }

        public bool CoCanhBao { get { return SoCaChuaChamCong > 0 || SoCaChuaChamGioRa > 0; } }
    }
}
