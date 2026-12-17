using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using QuanLyNhanVienNhaHang.DAL;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.BUS
{
    /// <summary>Nghiệp vụ danh mục ca làm việc (ca sáng, chiều, tối...).</summary>
    public class CaLamBUS
    {
        private static readonly Regex MauMa = new Regex(@"^CA[0-9]{2,4}$");
        private const string MauMacDinh = "#F59E0B";

        private readonly CaLamDAL _dal = new CaLamDAL();

        /// <summary>Tất cả ca, sắp theo giờ bắt đầu.</summary>
        public List<CaLam> LayTatCa()
        {
            return _dal.LayTatCa().OrderBy(c => c.GioBatDau).ThenBy(c => c.MaCa, StringComparer.Ordinal).ToList();
        }

        public CaLam LayTheoMa(string maCa)
        {
            return _dal.LayTheoMa(maCa);
        }

        /// <summary>Từ điển MaCa → CaLam.</summary>
        public Dictionary<string, CaLam> LayTuDien()
        {
            return _dal.LayTatCa().ToDictionary(c => c.MaCa, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Mã kế tiếp dạng CA + 2 chữ số.</summary>
        public string TaoMaMoi()
        {
            return QuyTac.TaoMaTiepTheo(_dal.LayTatCaKhoa(), "CA", 2);
        }

        /// <summary>Danh sách lỗi nhập liệu (rỗng = hợp lệ).</summary>
        public List<string> KiemTra(CaLam ca, bool laThemMoi)
        {
            var loi = new List<string>();
            if (ca == null)
            {
                loi.Add("Thiếu thông tin ca làm.");
                return loi;
            }

            if (string.IsNullOrWhiteSpace(ca.MaCa) || !MauMa.IsMatch(ca.MaCa))
                loi.Add("Mã ca phải có dạng CA + 2 đến 4 chữ số (ví dụ CA01).");
            else if (laThemMoi && _dal.TonTai(ca.MaCa))
                loi.Add("Mã ca " + ca.MaCa + " đã tồn tại.");
            else if (!laThemMoi && !_dal.TonTai(ca.MaCa))
                loi.Add("Không tìm thấy ca " + ca.MaCa + ".");

            if (string.IsNullOrWhiteSpace(ca.TenCa)) loi.Add("Vui lòng nhập tên ca.");
            else if (ca.TenCa.Length > 50) loi.Add("Tên ca tối đa 50 ký tự.");
            else
            {
                string ten = QuyTac.BoDau(ca.TenCa);
                CaLam trung = _dal.LayTatCa().FirstOrDefault(c => c.MaCa != ca.MaCa && QuyTac.BoDau(c.TenCa) == ten);
                if (trung != null) loi.Add("Tên ca \"" + ca.TenCa + "\" trùng với ca " + trung.MaCa + ".");
            }

            if (!LaGioHopLe(ca.GioBatDau) || !LaGioHopLe(ca.GioKetThuc))
                loi.Add("Giờ bắt đầu và giờ kết thúc phải nằm trong khoảng 00:00 – 23:59 (theo phút).");
            else if (ca.GioBatDau == ca.GioKetThuc)
                loi.Add("Giờ bắt đầu và giờ kết thúc không được trùng nhau.");
            else if (ca.ThoiLuongGio < 2 || ca.ThoiLuongGio > 12)
                loi.Add("Thời lượng ca phải từ 2 đến 12 giờ (hiện tại " + DinhDang.SoGio(ca.ThoiLuongGio) + ").");

            if (ca.HeSoLuong < 1 || ca.HeSoLuong > 3 || TienIchBUS.QuaSoLe(ca.HeSoLuong, 2))
                loi.Add("Hệ số lương của ca phải từ 1,0 đến 3,0 (tối đa 2 chữ số thập phân).");
            if (ca.SoNguoiToiDa < 1 || ca.SoNguoiToiDa > 100)
                loi.Add("Số người tối đa của ca phải từ 1 đến 100.");
            if (!QuyTac.LaMauHopLe(ca.MauHienThi))
                loi.Add("Màu hiển thị phải có dạng #RRGGBB.");
            if (ca.MoTa != null && ca.MoTa.Length > 500) loi.Add("Mô tả tối đa 500 ký tự.");
            return loi;
        }

        /// <summary>Chuẩn hóa (trên chính đối tượng), kiểm tra rồi thêm vào CaLam.xml.</summary>
        public void Them(CaLam ca)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CaLam);
            ChuanHoa(ca);
            TienIchBUS.NemNeuCoLoi(KiemTra(ca, true));
            _dal.Them(ca);
        }

        /// <summary>
        /// Chuẩn hóa, kiểm tra rồi cập nhật. Đổi giờ của ca không làm thay đổi các bản ghi chấm công đã lưu
        /// (số liệu chấm công là ảnh chụp tại thời điểm ghi nhận).
        /// </summary>
        public void CapNhat(CaLam ca)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CaLam);
            ChuanHoa(ca);
            TienIchBUS.NemNeuCoLoi(KiemTra(ca, false));
            _dal.CapNhat(ca);
        }

        /// <summary>null nếu được phép xóa; ngược lại là lý do (ca đã được phân / đã chấm công).</summary>
        public string KiemTraXoa(string maCa)
        {
            CaLam ca = _dal.LayTheoMa(maCa);
            if (ca == null) return "Không tìm thấy ca " + maCa + ".";
            if (new PhanCaDAL().CoPhanCaCuaCa(maCa) || new ChamCongDAL().CoChamCongCuaCa(maCa))
                return "Ca " + ca.TenCa + " đã được phân cho nhân viên nên không thể xóa (có thể đổi tên hoặc giờ thay vì xóa).";
            return null;
        }

        public void Xoa(string maCa)
        {
            PhienDangNhap.DamBaoQuyenSua(ChucNang.CaLam);
            string lyDo = KiemTraXoa(maCa);
            if (lyDo != null) throw new BusinessException(lyDo);
            _dal.Xoa(maCa);
        }

        private static bool LaGioHopLe(TimeSpan t)
        {
            return t >= TimeSpan.Zero && t < TimeSpan.FromDays(1) && t.Seconds == 0 && t.Milliseconds == 0;
        }

        private static void ChuanHoa(CaLam ca)
        {
            if (ca == null) throw new ArgumentNullException("ca");
            ca.MaCa = (ca.MaCa ?? "").Trim().ToUpperInvariant();
            ca.TenCa = QuyTac.ChuanHoaChuoi(ca.TenCa);
            ca.MoTa = QuyTac.ChuanHoaChuoi(ca.MoTa);
            ca.MauHienThi = string.IsNullOrWhiteSpace(ca.MauHienThi) ? MauMacDinh : ca.MauHienThi.Trim().ToUpperInvariant();
            ca.GioBatDau = new TimeSpan(ca.GioBatDau.Hours, ca.GioBatDau.Minutes, 0);
            ca.GioKetThuc = new TimeSpan(ca.GioKetThuc.Hours, ca.GioKetThuc.Minutes, 0);
        }
    }
}
