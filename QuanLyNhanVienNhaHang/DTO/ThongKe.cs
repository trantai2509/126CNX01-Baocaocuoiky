using System;
using System.Collections.Generic;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>Một mục số liệu thống kê (một cột/lát biểu đồ).</summary>
    public class MucThongKe
    {
        public MucThongKe()
        {
        }

        public MucThongKe(string nhan, decimal giaTri)
        {
            Nhan = nhan;
            GiaTri = giaTri;
        }

        public MucThongKe(string ma, string nhan, decimal giaTri, decimal giaTri2)
        {
            Ma = ma;
            Nhan = nhan;
            GiaTri = giaTri;
            GiaTri2 = giaTri2;
        }

        /// <summary>Mã liên quan (MaBP, MaNV...) nếu có.</summary>
        public string Ma { get; set; }

        /// <summary>Nhãn hiển thị.</summary>
        public string Nhan { get; set; }

        /// <summary>Giá trị chính.</summary>
        public decimal GiaTri { get; set; }

        /// <summary>Giá trị phụ (ý nghĩa ghi rõ tại nơi tạo).</summary>
        public decimal GiaTri2 { get; set; }
    }

    /// <summary>Thống kê nhân sự (không phụ thuộc tháng).</summary>
    public class ThongKeNhanSu
    {
        public ThongKeNhanSu()
        {
            TheoBoPhan = new List<MucThongKe>();
            TheoTrangThai = new List<MucThongKe>();
            TheoGioiTinh = new List<MucThongKe>();
            TheoLoaiHinh = new List<MucThongKe>();
            TheoDoTuoi = new List<MucThongKe>();
            TheoThamNien = new List<MucThongKe>();
        }

        public int TongSo { get; set; }
        public int DangLam { get; set; }
        public int TamNghi { get; set; }
        public int DaNghiViec { get; set; }

        /// <summary>Các chỉ số dưới đây tính trên nhân viên chưa nghỉ việc (Đang làm + Tạm nghỉ).</summary>
        public int ToanThoiGian { get; set; }
        public int BanThoiGian { get; set; }
        public int Nam { get; set; }
        public int Nu { get; set; }
        public decimal TuoiTrungBinh { get; set; }

        /// <summary>Nhan = tên bộ phận, GiaTri = số NV đang làm, GiaTri2 = tổng số NV (mọi trạng thái).</summary>
        public List<MucThongKe> TheoBoPhan { get; set; }

        public List<MucThongKe> TheoTrangThai { get; set; }
        public List<MucThongKe> TheoGioiTinh { get; set; }
        public List<MucThongKe> TheoLoaiHinh { get; set; }

        /// <summary>Nhóm tuổi: "Dưới 25", "25–34", "35–44", "Từ 45".</summary>
        public List<MucThongKe> TheoDoTuoi { get; set; }

        /// <summary>Nhóm thâm niên: "Dưới 1 năm", "1–3 năm", "3–5 năm", "Trên 5 năm".</summary>
        public List<MucThongKe> TheoThamNien { get; set; }
    }

    /// <summary>Thống kê chấm công / giờ công của một tháng.</summary>
    public class ThongKeChamCong
    {
        public ThongKeChamCong()
        {
            TheoTrangThai = new List<MucThongKe>();
            GioLamTheoBoPhan = new List<MucThongKe>();
            TopDiMuon = new List<MucThongKe>();
            GioLamTheoNgay = new List<MucThongKe>();
        }

        public int Thang { get; set; }
        public int Nam { get; set; }

        public int TongCaPhan { get; set; }
        public int SoCaDaCham { get; set; }
        public int SoCaChuaCham { get; set; }
        public int DungGio { get; set; }
        public int DiMuon { get; set; }
        public int VeSom { get; set; }
        public int NghiCoPhep { get; set; }
        public int NghiKhongPhep { get; set; }
        public decimal TongGioLam { get; set; }
        public decimal TongGioTangCa { get; set; }

        /// <summary>% số ca đúng giờ trên số ca đi làm.</summary>
        public decimal TyLeDungGio { get; set; }

        /// <summary>% số ca đi làm trên số ca đã chấm công.</summary>
        public decimal TyLeChuyenCan { get; set; }

        /// <summary>Nhan = tên trạng thái chấm công, GiaTri = số ca.</summary>
        public List<MucThongKe> TheoTrangThai { get; set; }

        /// <summary>Nhan = tên bộ phận, GiaTri = giờ làm, GiaTri2 = giờ tăng ca.</summary>
        public List<MucThongKe> GioLamTheoBoPhan { get; set; }

        /// <summary>Tối đa 10 người: Nhan = họ tên, GiaTri = số lần đi muộn, GiaTri2 = tổng phút muộn.</summary>
        public List<MucThongKe> TopDiMuon { get; set; }

        /// <summary>Nhan = "dd/MM", GiaTri = giờ làm, GiaTri2 = giờ tăng ca — mọi ngày trong tháng.</summary>
        public List<MucThongKe> GioLamTheoNgay { get; set; }
    }

    /// <summary>Thống kê lương của một tháng (dựa trên bảng lương đã tính).</summary>
    public class ThongKeLuong
    {
        public ThongKeLuong()
        {
            TheoBoPhan = new List<MucThongKe>();
            CoCauThuNhap = new List<MucThongKe>();
        }

        public int Thang { get; set; }
        public int Nam { get; set; }

        /// <summary>false khi tháng chưa có bảng lương.</summary>
        public bool CoDuLieu { get; set; }

        public TrangThaiBangLuong? TrangThai { get; set; }
        public int SoNhanVien { get; set; }
        public decimal TongThuNhap { get; set; }
        public decimal TongKhauTru { get; set; }
        public decimal TongThucLinh { get; set; }
        public decimal TrungBinh { get; set; }
        public decimal CaoNhat { get; set; }
        public decimal ThapNhat { get; set; }
        public decimal TongTienTangCa { get; set; }
        public decimal TongThuong { get; set; }
        public decimal TongBaoHiem { get; set; }

        /// <summary>Nhan = tên bộ phận, GiaTri = tổng thực lĩnh, GiaTri2 = số nhân viên.</summary>
        public List<MucThongKe> TheoBoPhan { get; set; }

        /// <summary>Các khoản thu nhập: Lương ngày công, Tăng ca, Phụ cấp, Phụ cấp ca đêm, Thưởng.</summary>
        public List<MucThongKe> CoCauThuNhap { get; set; }
    }

    /// <summary>Số liệu cho màn hình Tổng quan (dashboard) trong một ngày.</summary>
    public class TongQuanHomNay
    {
        public TongQuanHomNay()
        {
            LichHomNay = new List<DongChamCong>();
            NhanVienTheoBoPhan = new List<MucThongKe>();
            GioCong7Ngay = new List<MucThongKe>();
            SinhNhatThangNay = new List<NhanVien>();
        }

        public DateTime Ngay { get; set; }
        public int TongNhanVien { get; set; }
        public int DangLam { get; set; }

        /// <summary>Số lượt phân ca trong ngày.</summary>
        public int SoCaHomNay { get; set; }

        public int SoDaChamCong { get; set; }
        public int SoDiMuon { get; set; }

        /// <summary>Số ca nghỉ (có phép + không phép) trong ngày.</summary>
        public int SoNghi { get; set; }

        public int ThangTruoc { get; set; }
        public int NamTruoc { get; set; }

        /// <summary>Tổng thực lĩnh của bảng lương tháng trước (0 nếu chưa tính).</summary>
        public decimal QuyLuongThangTruoc { get; set; }

        /// <summary>Các ca hôm nay kèm trạng thái chấm công.</summary>
        public List<DongChamCong> LichHomNay { get; set; }

        /// <summary>Nhan = tên bộ phận, GiaTri = số NV đang làm.</summary>
        public List<MucThongKe> NhanVienTheoBoPhan { get; set; }

        /// <summary>7 ngày gần nhất tính đến hôm nay: Nhan = "dd/MM", GiaTri = giờ làm, GiaTri2 = giờ tăng ca.</summary>
        public List<MucThongKe> GioCong7Ngay { get; set; }

        /// <summary>Nhân viên đang làm có sinh nhật trong tháng.</summary>
        public List<NhanVien> SinhNhatThangNay { get; set; }
    }
}
