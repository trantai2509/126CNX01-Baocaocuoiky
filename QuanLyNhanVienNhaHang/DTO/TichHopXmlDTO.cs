using System;
using System.Collections.Generic;
using System.Data;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DTO
{
    /// <summary>Kết quả nhập dữ liệu từ file XML vào CSDL &amp; kho XML (mục 4.1).</summary>
    public class KetQuaNhapXml
    {
        public KetQuaNhapXml()
        {
            ChiTietLoi = new List<string>();
            ChiTietKetQua = new List<string>();
        }

        public bool ThanhCong { get; set; }
        public string DuongDanFile { get; set; }
        public int SoDongTrongFile { get; set; }
        public int SoThemMoi { get; set; }
        public int SoCapNhat { get; set; }
        public int SoBoQua { get; set; }
        public bool DaDongBoSql { get; set; }
        public string ThongDiep { get; set; }
        public List<string> ChiTietLoi { get; private set; }
        public List<string> ChiTietKetQua { get; private set; }
    }

    /// <summary>Một bản ghi hiển thị khi thao tác trực tiếp trên phần tử XML (mục 4.3).</summary>
    public class PhanTuXmlItem
    {
        public string LoaiBanGhi { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string ThuocTinhPhu { get; set; }
        public string ChiTiet { get; set; }
        public string TrangThai { get; set; }
    }

    /// <summary>Kết quả thao tác CRUD trực tiếp lên file XML trên đĩa kèm bằng chứng SHA-256 (mục 4.3).</summary>
    public class KetQuaThaoTacXml
    {
        public string PhuongThuc { get; set; }
        public string TenFile { get; set; }
        public string DuongDanFile { get; set; }
        public string MaBanGhi { get; set; }
        public string HashTruoc { get; set; }
        public string HashSau { get; set; }
        public long KichThuocBytes { get; set; }
        public DateTime ThoiGianSuaFile { get; set; }
        public bool DaThayDoiTrenDia { get; set; }
        public string ThongDiep { get; set; }
        public string NoiDungXml { get; set; }
    }

    /// <summary>Dòng nhân sự đọc từ SQL Server hoặc kho XML để phục vụ Live Search &amp; đồng nhất xuất (mục 4.6 &amp; 4.8).</summary>
    public class DongNhanSuSql
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public DateTime NgaySinh { get; set; }
        public string CCCD { get; set; }
        public string SoDienThoai { get; set; }
        public string MaBP { get; set; }
        public string TenBoPhan { get; set; }
        public string ChucVu { get; set; }
        public string LoaiHinh { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public decimal LuongCoBan { get; set; }
        public decimal LuongTheoGio { get; set; }
        public decimal PhuCap { get; set; }
        public string TrangThai { get; set; }
        public string NguonDuLieu { get; set; }

        public string MucLuongHienThi
        {
            get
            {
                return string.Equals(LoaiHinh, "ToanThoiGian", StringComparison.OrdinalIgnoreCase)
                    ? DinhDang.Tien(LuongCoBan) + "/tháng"
                    : DinhDang.Tien(LuongTheoGio) + "/giờ";
            }
        }
    }

    /// <summary>Thông tin kết nối 2 CSDL SQL Server (LocalDB / SQLEXPRESS hoặc XML Fallback).</summary>
    public class ThongTinKetNoiSql
    {
        public bool SqlServerKhaDung { get; set; }
        public bool DangDungFallbackXml { get; set; }
        public string TenMayChu { get; set; }
        public string ThuMucDatabase { get; set; }
        public string DuongDanDbChinh { get; set; }
        public string DuongDanDbChiNhanh { get; set; }
        public string MoTaTrangThai { get; set; }
        public int SoBoPhanChinh { get; set; }
        public int SoNhanVienChinh { get; set; }
        public int SoCaLamChinh { get; set; }
        public int SoPhanCaChinh { get; set; }
        public int SoBoPhanChiNhanh { get; set; }
        public int SoNhanVienChiNhanh { get; set; }
        public int SoCaLamChiNhanh { get; set; }
    }

    /// <summary>Kết quả đồng bộ giữa 2 cơ sở dữ liệu thông qua file XML trung gian (mục 4.7).</summary>
    public class KetQuaDongBoCsdl
    {
        public KetQuaDongBoCsdl()
        {
            ChiTiet = new List<string>();
        }

        public bool ThanhCong { get; set; }
        public DateTime ThoiGian { get; set; }
        public string ChieuDongBo { get; set; }
        public string DuongDanXmlTrungGian { get; set; }
        public int SoBoPhanDongBo { get; set; }
        public int SoNhanVienThemMoi { get; set; }
        public int SoNhanVienCapNhat { get; set; }
        public int SoCaLamDongBo { get; set; }
        public string ThongDiep { get; set; }
        public List<string> ChiTiet { get; private set; }
        public ThongTinKetNoiSql TruocDongBo { get; set; }
        public ThongTinKetNoiSql SauDongBo { get; set; }
    }

    /// <summary>Một dòng nhật ký đồng bộ 2 CSDL.</summary>
    public class DongLichSuDongBo
    {
        public int Id { get; set; }
        public DateTime ThoiGian { get; set; }
        public string ChieuDongBo { get; set; }
        public string DuongDanXml { get; set; }
        public int SoBoPhan { get; set; }
        public int SoNhanVien { get; set; }
        public int SoCaLam { get; set; }
        public string GhiChu { get; set; }
    }

    /// <summary>Kết quả đọc XML bằng DataSet.ReadXml (mục 4.6).</summary>
    public class KetQuaDataSetXml
    {
        public DataSet DuLieuSet { get; set; }
        public List<string> DanhSachBang { get; set; }
        public string TomTat { get; set; }
    }
}
