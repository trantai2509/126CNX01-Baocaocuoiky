using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.Web.Models
{
    public static class ChucNangWeb
    {
        public const string TongQuan = "TongQuan";
        public const string NhanVien = "NhanVien";
        public const string BoPhan = "BoPhan";
        public const string CaLam = "CaLam";
        public const string PhanCa = "PhanCa";
        public const string ChamCong = "ChamCong";
        public const string Luong = "Luong";
        public const string ThongKe = "ThongKe";
        public const string CongCuXml = "CongCuXml";
        public const string CaiDat = "CaiDat";

        public static string TieuDe(string chucNang) => chucNang switch
        {
            TongQuan => "Tổng quan",
            NhanVien => "Nhân viên",
            BoPhan => "Bộ phận",
            CaLam => "Ca làm việc",
            PhanCa => "Phân ca tuần",
            ChamCong => "Chấm công",
            Luong => "Bảng lương",
            ThongKe => "Thống kê",
            CongCuXml => "Công cụ dữ liệu quản trị",
            CaiDat => "Quản trị hệ thống",
            _ => chucNang
        };
    }

    public class DangNhapViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập.")]
        public string TenDangNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
        [DataType(DataType.Password)]
        public string MatKhau { get; set; }

        public string ReturnUrl { get; set; }
        public string ThongBaoLoi { get; set; }
    }

    public class DoiMatKhauViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu hiện tại.")]
        public string MatKhauCu { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới.")]
        public string MatKhauMoi { get; set; }

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu mới.")]
        public string XacNhanMatKhauMoi { get; set; }
    }

    public class TongQuanWebViewModel
    {
        public TongQuanHomNay DuLieu { get; set; } = new TongQuanHomNay();
        public CauHinh CauHinh { get; set; } = new CauHinh();
    }

    public class NhanVienIndexViewModel
    {
        public string TuKhoa { get; set; }
        public string MaBP { get; set; }
        public TrangThaiNhanVien? TrangThai { get; set; }
        public LoaiHinhLamViec? LoaiHinh { get; set; }
        public string NguonDuLieu { get; set; } = "SQL Server (ADO.NET)";
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
        public List<NhanVien> DanhSachNhanVien { get; set; } = new List<NhanVien>();
        public int TongSoTrongHeThong { get; set; }
    }

    public class NhanVienFormViewModel
    {
        public bool LaThemMoi { get; set; }
        public NhanVien NhanVien { get; set; } = new NhanVien();
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
        public decimal LuongToiThieuVung { get; set; }
    }

    public class NhanVienHoSoViewModel
    {
        public NhanVien NhanVien { get; set; }
        public List<ChiTietLuong> LichSuLuong { get; set; } = new List<ChiTietLuong>();
        public string LyDoKhongTheXoa { get; set; }
    }

    public class BoPhanIndexViewModel
    {
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
        public Dictionary<string, string> LyDoKhongXoa { get; set; } = new Dictionary<string, string>();
    }

    public class BoPhanFormViewModel
    {
        public bool LaThemMoi { get; set; }
        public BoPhan BoPhan { get; set; } = new BoPhan();
        public List<NhanVien> NhanVienThuocBoPhan { get; set; } = new List<NhanVien>();
    }

    public class CaLamIndexViewModel
    {
        public List<CaLam> DanhSachCaLam { get; set; } = new List<CaLam>();
        public Dictionary<string, string> LyDoKhongXoa { get; set; } = new Dictionary<string, string>();
    }

    public class CaLamFormViewModel
    {
        public bool LaThemMoi { get; set; }
        public CaLam CaLam { get; set; } = new CaLam();
        public string GioBatDauText { get; set; } = "08:00";
        public string GioKetThucText { get; set; } = "16:00";
    }

    public class PhanCaTuanViewModel
    {
        public DateTime NgayChon { get; set; }
        public string MaBP { get; set; }
        public bool ThangDaKhoaLuong { get; set; }
        public LichTuan Lich { get; set; } = new LichTuan();
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
        public List<NhanVien> NhanVienDangLam { get; set; } = new List<NhanVien>();
        public KetQuaThaoTac KetQuaGanNhat { get; set; }
    }

    public class PhanCaHangLoatInput
    {
        public string MaBP { get; set; }
        public DateTime TuNgay { get; set; } = DateTime.Today;
        public DateTime DenNgay { get; set; } = DateTime.Today.AddDays(6);
        public List<string> DanhSachMaNV { get; set; } = new List<string>();
        public List<string> DanhSachMaCa { get; set; } = new List<string>();
        public List<int> CacThu { get; set; } = new List<int> { 1, 2, 3, 4, 5, 6, 0 };
    }

    public class ChamCongNgayViewModel
    {
        public DateTime Ngay { get; set; }
        public string MaCa { get; set; }
        public string MaBP { get; set; }
        public bool ThangDaKhoa { get; set; }
        public bool CoQuyenSua { get; set; }
        public CauHinh CauHinh { get; set; } = new CauHinh();
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
        public List<CaLam> DanhSachCaLam { get; set; } = new List<CaLam>();
        public List<DongChamCong> DanhSachChamCong { get; set; } = new List<DongChamCong>();
    }

    public class ChamCongThangViewModel
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public string MaBP { get; set; }
        public bool CheDoTongHop { get; set; }
        public BangChamCongThang BangThang { get; set; } = new BangChamCongThang();
        public List<DongTongHopChamCong> BangTongHop { get; set; } = new List<DongTongHopChamCong>();
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
    }

    public class LuongIndexViewModel
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public string MaBP { get; set; }
        public string TuKhoa { get; set; }
        public string MaNVChon { get; set; }
        public bool CoQuyenSua { get; set; }
        public bool LaQuanTri { get; set; }
        public BangLuong BangLuong { get; set; }
        public CanhBaoTinhLuong CanhBao { get; set; } = new CanhBaoTinhLuong();
        public CauHinh CauHinh { get; set; } = new CauHinh();
        public List<ChiTietLuong> DanhSachHienThi { get; set; } = new List<ChiTietLuong>();
        public ChiTietLuong ChiTietDangXem { get; set; }
        public string GiaiThichCongThuc { get; set; }
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
        public List<BangLuong> CacKyLuong { get; set; } = new List<BangLuong>();
    }

    public class ThongKeWebViewModel
    {
        public string Tab { get; set; } = "nhansu";
        public int Thang { get; set; }
        public int Nam { get; set; }
        public ThongKeNhanSu NhanSu { get; set; } = new ThongKeNhanSu();
        public ThongKeChamCong ChamCong { get; set; } = new ThongKeChamCong();
        public ThongKeLuong Luong { get; set; } = new ThongKeLuong();
        public List<MucThongKe> XuHuong6Thang { get; set; } = new List<MucThongKe>();
    }

    public class TrangThaiCaLamDoiChieu
    {
        public CaLam CaXml { get; set; }
        public bool CoTrongSql { get; set; }
        public bool KhopNoiDung { get; set; }
        public string TrangThaiText { get; set; }
    }

    public class XmlDanhMucCaViewModel
    {
        public string DuongDanFileXml { get; set; }
        public string HashSha256 { get; set; }
        public DateTime LanSuaCuoi { get; set; }
        public long KichThuocBytes { get; set; }
        public bool HopLeXsd { get; set; }
        public List<LoiXml> LoiXsd { get; set; } = new List<LoiXml>();
        public List<CaLam> DanhSachXml { get; set; } = new List<CaLam>();
        public List<TrangThaiCaLamDoiChieu> BangDoiChieuSql { get; set; } = new List<TrangThaiCaLamDoiChieu>();
        public string NoiDungXmlThucTe { get; set; }
        public XmlCaLamInputModel BieuMau { get; set; } = new XmlCaLamInputModel();
        public KetQuaThaoTacXml KetQuaThaoTac { get; set; }
        public List<string> LoiChiTietXsd { get; set; } = new List<string>();
    }

    public class XmlCaLamInputModel
    {
        public string MaCa { get; set; }
        public string TenCa { get; set; }
        public string GioBatDau { get; set; } = "10:00";
        public string GioKetThuc { get; set; } = "14:00";
        public string HeSoLuong { get; set; } = "1.0";
        public string SoNguoiToiDa { get; set; } = "8";
        public string MauHienThi { get; set; } = "#0D9488";
        public string MoTa { get; set; }
    }

    public class XmlNhapXuatViewModel
    {
        public string TuKhoa { get; set; }
        public string MaBP { get; set; }
        public bool CapNhatNeuTrung { get; set; } = true;
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
        public List<DongNhanSuSql> KetQuaSql { get; set; } = new List<DongNhanSuSql>();
        public ThongTinKetNoiSql KetNoiSql { get; set; } = new ThongTinKetNoiSql();
        public KetQuaNhapXml KetQuaNhap { get; set; }
        public string XmlXemTruoc { get; set; }
    }

    public class XmlXPathViewModel
    {
        public string TenFile { get; set; } = "NhanVien.xml";
        public string BieuThuc { get; set; } = "/DanhSachNhanVien/NhanVien[TrangThai='DangLam']";
        public string CheDoKiemTra { get; set; } = "XSD";
        public List<ThongTinFileXml> KhoTepXml { get; set; } = new List<ThongTinFileXml>();
        public List<CauXPathMau> CauMau { get; set; } = new List<CauXPathMau>();
        public KetQuaXPath KetQuaXPath { get; set; }
        public List<LoiXml> LoiKiemTra { get; set; } = new List<LoiXml>();
        public bool DaChayKiemTra { get; set; }
        public string ThongBaoLoiXPath { get; set; }
    }

    public class XmlXsltViewModel
    {
        public string LoaiBaoCao { get; set; } = "DanhSachNhanVien";
        public string MaBP { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public string MaNV { get; set; }
        public string TenBangForXml { get; set; } = "NhanVien";
        public string HtmlKetQua { get; set; }
        public string XmlPhanCapPreview { get; set; }
        public string ForXmlPreview { get; set; }
        public List<string> BangDataSet { get; set; } = new List<string>();
        public List<BoPhan> DanhSachBoPhan { get; set; } = new List<BoPhan>();
        public List<NhanVien> DanhSachNhanVien { get; set; } = new List<NhanVien>();
    }

    public class DongDoiChieuBaNoi
    {
        public string MaNV { get; set; }
        public string HoTenNguon { get; set; }
        public string BoPhanNguon { get; set; }
        public bool CoTrongXmlTrungGian { get; set; }
        public string HoTenXml { get; set; }
        public bool CoTrongDich { get; set; }
        public string HoTenDich { get; set; }
        public string ChucVuDich { get; set; }
        public bool KhopCaBaNoi { get; set; }
    }

    public class XmlDongBoViewModel
    {
        public bool TuChinhSangChiNhanh { get; set; } = true;
        public string MaNVDoiChieu { get; set; } = "NV041";
        public ThongTinKetNoiSql KetNoiSql { get; set; } = new ThongTinKetNoiSql();
        public KetQuaDongBoCsdl KetQuaDongBo { get; set; }
        public List<DongLichSuDongBo> LichSu { get; set; } = new List<DongLichSuDongBo>();
        public List<DongDoiChieuBaNoi> BangDoiChieu { get; set; } = new List<DongDoiChieuBaNoi>();
        public string NoiDungXmlTrungGian { get; set; }
    }

    public class QuanTriViewModel
    {
        public string Tab { get; set; } = "cauhinh";
        public CauHinh CauHinh { get; set; } = new CauHinh();
        public List<TaiKhoan> DanhSachTaiKhoan { get; set; } = new List<TaiKhoan>();
        public List<NhanVien> DanhSachNhanVien { get; set; } = new List<NhanVien>();
        public List<ThongTinSaoLuu> DanhSachSaoLuu { get; set; } = new List<ThongTinSaoLuu>();
        public string TenDangNhapHienTai { get; set; }
        public DateTime NgayLeMoiNgay { get; set; } = DateTime.Today;
        public string NgayLeMoiTen { get; set; }
    }

    public class MucTepHeThongXml
    {
        public string Nhom { get; set; } // XML | XSD | DTD | XSLT
        public string TenFile { get; set; }
        public long KichThuocBytes { get; set; }
        public int SoBanGhi { get; set; } = -1;
        public bool? HopLeXsd { get; set; }
        public bool ChoPhepSua { get; set; }
    }

    public class XmlXemSuaViewModel
    {
        public string NhomDangChon { get; set; } = "XML";
        public string TenFileDangChon { get; set; } = "NhanVien.xml";
        public bool ChoPhepSua { get; set; } = true;
        public string NoiDung { get; set; } = "";
        public string HashSha256 { get; set; } = "";
        public int SoDong { get; set; }
        public bool DongBoLaiSql { get; set; } = true;
        public List<MucTepHeThongXml> DanhSachTep { get; set; } = new List<MucTepHeThongXml>();
        public List<LoiXml> LoiXsd { get; set; } = new List<LoiXml>();
        public bool DaLuuThanhCong { get; set; }
        public string ThongBaoLoi { get; set; }
        public string ThongBaoThanhCong { get; set; }
    }
}
