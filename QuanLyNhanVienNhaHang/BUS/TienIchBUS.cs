using System;
using System.Collections.Generic;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>
    /// Kiểm tra kỳ lương đã khóa: tháng có bảng lương ở trạng thái Đã chốt hoặc Đã thanh toán thì
    /// không được thay đổi phân ca, chấm công của tháng đó. Có bộ nhớ đệm theo tháng cho các thao tác hàng loạt.
    /// </summary>
    internal sealed class KhoaThang
    {
        private readonly LuongDAL _dal = new LuongDAL();
        private readonly Dictionary<int, bool> _daBiet = new Dictionary<int, bool>();

        public bool DaKhoa(DateTime ngay)
        {
            return DaKhoa(ngay.Month, ngay.Year);
        }

        public bool DaKhoa(int thang, int nam)
        {
            int khoa = nam * 100 + thang;
            bool kq;
            if (!_daBiet.TryGetValue(khoa, out kq))
            {
                BangLuong bl = _dal.LayBangLuong(thang, nam);
                kq = bl != null && bl.DaKhoa;
                _daBiet[khoa] = kq;
            }
            return kq;
        }

        /// <summary>Ném BusinessException nếu tháng của ngày đã khóa.</summary>
        public void BaoLoiNeuKhoa(DateTime ngay, string hanhDong)
        {
            if (DaKhoa(ngay))
                throw new BusinessException("Tháng " + ngay.ToString("MM/yyyy") + " đã chốt bảng lương — không thể " + hanhDong + ".");
        }
    }

    /// <summary>Tiện ích dùng chung của tầng nghiệp vụ.</summary>
    internal static class TienIchBUS
    {
        /// <summary>Có lỗi → ném BusinessException gộp các dòng lỗi.</summary>
        public static void NemNeuCoLoi(List<string> loi)
        {
            if (loi != null && loi.Count > 0) throw new BusinessException(string.Join("\n", loi));
        }

        /// <summary>Số đã làm tròn tới n chữ số thập phân có khác số ban đầu không (kiểm tra số chữ số lẻ).</summary>
        public static bool QuaSoLe(decimal so, int soLe)
        {
            return Math.Round(so, soLe) != so;
        }

        /// <summary>Thời điểm hiện tại làm tròn tới giây (giá trị lưu XML).</summary>
        public static DateTime BayGio()
        {
            DateTime n = DateTime.Now;
            return new DateTime(n.Year, n.Month, n.Day, n.Hour, n.Minute, n.Second);
        }

        /// <summary>"dd/MM – Họ tên – Tên ca: lý do"</summary>
        public static string MoTaPhanCa(DateTime ngay, string hoTen, string tenCa, string lyDo)
        {
            return ngay.ToString("dd/MM") + " – " + hoTen + " – " + tenCa + ": " + lyDo;
        }

        /// <summary>Thêm chi tiết vào kết quả, giữ tối đa 50 dòng để thông báo gọn.</summary>
        public static void GhiBoQua(KetQuaThaoTac kq, string chiTiet)
        {
            kq.SoBoQua++;
            if (kq.ChiTiet.Count < 50) kq.ChiTiet.Add(chiTiet);
        }

        /// <summary>Thêm dòng "... và N trường hợp khác" khi danh sách lý do bị cắt bớt.</summary>
        public static void HoanTatChiTiet(KetQuaThaoTac kq)
        {
            int conLai = kq.SoBoQua - kq.ChiTiet.Count;
            if (conLai > 0) kq.ChiTiet.Add("... và " + conLai + " trường hợp khác");
        }
    }
}
