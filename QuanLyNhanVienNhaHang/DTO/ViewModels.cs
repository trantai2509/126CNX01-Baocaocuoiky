using System;
using System.Collections.Generic;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>
    /// Một dòng trên màn hình chấm công theo ngày: một ca đã phân (PhanCa) ghép với
    /// thông tin nhân viên, ca làm và bản ghi chấm công (nếu đã chấm).
    /// </summary>
    public class DongChamCong
    {
        public string MaPC { get; set; }

        /// <summary>null khi chưa chấm công.</summary>
        public string MaCC { get; set; }

        public DateTime Ngay { get; set; }
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string TenBoPhan { get; set; }
        public string MaCa { get; set; }
        public string TenCa { get; set; }

        /// <summary>"06:00 – 14:00".</summary>
        public string KhungGio { get; set; }

        /// <summary>Màu của ca, dạng #RRGGBB.</summary>
        public string MauCa { get; set; }

        public TimeSpan? GioVao { get; set; }
        public TimeSpan? GioRa { get; set; }

        /// <summary>null = chưa chấm công.</summary>
        public TrangThaiChamCong? TrangThai { get; set; }

        public int SoPhutMuon { get; set; }
        public int SoPhutVeSom { get; set; }
        public decimal SoGioLam { get; set; }
        public decimal SoGioTangCa { get; set; }
        public string GhiChu { get; set; }

        public bool DaChamCong { get { return TrangThai.HasValue; } }
        public string TenTrangThai { get { return TrangThai.HasValue ? TrangThai.Value.Ten() : "Chưa chấm công"; } }
        public string GioVaoText { get { return DinhDang.Gio(GioVao); } }
        public string GioRaText { get { return DinhDang.Gio(GioRa); } }
    }

    /// <summary>Lịch phân ca của một tuần (thứ Hai → Chủ nhật) để vẽ lưới lịch.</summary>
    public class LichTuan
    {
        public LichTuan()
        {
            DanhSachCa = new List<CaLam>();
            Dong = new List<DongLichTuan>();
            SoNguoiTheoNgayCa = new Dictionary<string, int>();
        }

        /// <summary>Thứ Hai đầu tuần.</summary>
        public DateTime TuNgay { get; set; }

        /// <summary>Chủ nhật cuối tuần.</summary>
        public DateTime DenNgay { get; set; }

        public List<CaLam> DanhSachCa { get; set; }

        /// <summary>Mỗi dòng là một nhân viên.</summary>
        public List<DongLichTuan> Dong { get; set; }

        /// <summary>Số người đã phân theo khóa "yyyy-MM-dd|MaCa" (dùng LichTuan.Khoa để tạo khóa).</summary>
        public Dictionary<string, int> SoNguoiTheoNgayCa { get; set; }

        public static string Khoa(DateTime ngay, string maCa)
        {
            return ngay.ToString("yyyy-MM-dd") + "|" + maCa;
        }
    }

    /// <summary>Một nhân viên trong lịch tuần, với 7 ô (chỉ số 0 = thứ Hai ... 6 = Chủ nhật).</summary>
    public class DongLichTuan
    {
        public DongLichTuan()
        {
            O = new List<OLichTuan>();
        }

        public NhanVien NhanVien { get; set; }
        public string TenBoPhan { get; set; }
        public List<OLichTuan> O { get; set; }

        /// <summary>Tổng số ca trong tuần.</summary>
        public int TongSoCa
        {
            get
            {
                int n = 0;
                foreach (var o in O) n += o.Ca.Count;
                return n;
            }
        }
    }

    /// <summary>Một ô (nhân viên × ngày) trong lịch tuần.</summary>
    public class OLichTuan
    {
        public OLichTuan()
        {
            Ca = new List<PhanCaTrongO>();
        }

        public DateTime Ngay { get; set; }
        public List<PhanCaTrongO> Ca { get; set; }
    }

    /// <summary>Một ca đã phân nằm trong một ô lịch.</summary>
    public class PhanCaTrongO
    {
        public string MaPC { get; set; }
        public string MaCa { get; set; }
        public string TenCa { get; set; }
        public string MauCa { get; set; }

        /// <summary>Đã có bản ghi chấm công (khi đó không được hủy phân ca).</summary>
        public bool DaChamCong { get; set; }

        public TrangThaiChamCong? TrangThai { get; set; }
    }

    /// <summary>Tổng hợp chấm công một tháng của một nhân viên.</summary>
    public class DongTongHopChamCong
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string TenBoPhan { get; set; }

        /// <summary>Số ca được phân trong tháng.</summary>
        public int SoCaPhan { get; set; }

        /// <summary>Số ca có đi làm (đúng giờ, muộn, về sớm).</summary>
        public int SoCaDiLam { get; set; }

        public int DungGio { get; set; }
        public int DiMuon { get; set; }
        public int VeSom { get; set; }
        public int NghiCoPhep { get; set; }
        public int NghiKhongPhep { get; set; }

        /// <summary>Số ca đã qua nhưng chưa chấm công.</summary>
        public int ChuaCham { get; set; }

        public int TongPhutMuon { get; set; }
        public decimal TongGioLam { get; set; }
        public decimal TongGioTangCa { get; set; }

        /// <summary>Ngày công quy đổi = tổng (giờ làm / thời lượng ca), mỗi ca tối đa 1 công.</summary>
        public decimal NgayCong { get; set; }

        /// <summary>% ca đi làm đúng giờ trên số ca đi làm.</summary>
        public decimal TyLeDungGio { get; set; }
    }

    /// <summary>Bảng chấm công tháng dạng ma trận: nhân viên × ngày.</summary>
    public class BangChamCongThang
    {
        public BangChamCongThang()
        {
            Dong = new List<DongBangChamCong>();
        }

        public int Thang { get; set; }
        public int Nam { get; set; }
        public int SoNgay { get; set; }
        public List<DongBangChamCong> Dong { get; set; }
    }

    /// <summary>Một dòng của bảng chấm công tháng.</summary>
    public class DongBangChamCong
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string TenBoPhan { get; set; }

        /// <summary>
        /// Ký hiệu từng ngày, chỉ số 1..SoNgay (phần tử 0 bỏ trống).
        /// "" = không có ca; X/M/S/MS/P/K theo HienThi.KyHieu; "?" = ca đã qua nhưng chưa chấm;
        /// "-" = ca chưa tới; nhiều ca trong ngày nối bằng "/".
        /// </summary>
        public string[] KyHieu { get; set; }

        public decimal NgayCong { get; set; }
        public int SoLanDiMuon { get; set; }
        public int SoNgayNghi { get; set; }
        public decimal SoGioTangCa { get; set; }
    }
}
