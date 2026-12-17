using System.Collections.Generic;
using System.Xml;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Truy cập NhanVien.xml:
    /// <code>
    /// &lt;NhanVien MaNV="NV001" MaBP="BP01"&gt;
    ///   &lt;HoTen&gt;..&lt;/HoTen&gt; &lt;GioiTinh&gt;Nam|Nu&lt;/GioiTinh&gt; &lt;NgaySinh&gt;yyyy-MM-dd&lt;/NgaySinh&gt;
    ///   &lt;CCCD/&gt; &lt;SoDienThoai/&gt; &lt;Email/&gt;? &lt;DiaChi/&gt;? &lt;ChucVu/&gt; &lt;LoaiHinh/&gt; &lt;NgayVaoLam/&gt;
    ///   &lt;LuongCoBan/&gt; &lt;LuongTheoGio/&gt; &lt;PhuCap/&gt; &lt;TrangThai/&gt; &lt;GhiChu/&gt;?
    /// &lt;/NhanVien&gt;
    /// </code>
    /// </summary>
    public class NhanVienDAL : XmlRepository<NhanVien>
    {
        protected override string TenFile
        {
            get { return TepXml.NhanVien; }
        }

        protected override string TenPhanTu
        {
            get { return "NhanVien"; }
        }

        protected override string TenKhoa
        {
            get { return "MaNV"; }
        }

        protected override string LayKhoa(NhanVien nv)
        {
            return nv.MaNV;
        }

        protected override NhanVien DocPhanTu(XmlElement e)
        {
            return new NhanVien
            {
                MaNV = e.GetAttribute("MaNV"),
                MaBP = e.GetAttribute("MaBP"),
                HoTen = XmlHelper.ChuoiBatBuoc(e, "HoTen"),
                GioiTinh = XmlHelper.Enum<GioiTinh>(e, "GioiTinh"),
                NgaySinh = XmlHelper.Ngay(e, "NgaySinh"),
                CCCD = XmlHelper.Chuoi(e, "CCCD"),
                SoDienThoai = XmlHelper.Chuoi(e, "SoDienThoai"),
                Email = XmlHelper.Chuoi(e, "Email"),
                DiaChi = XmlHelper.Chuoi(e, "DiaChi"),
                ChucVu = XmlHelper.Chuoi(e, "ChucVu"),
                LoaiHinh = XmlHelper.Enum<LoaiHinhLamViec>(e, "LoaiHinh"),
                NgayVaoLam = XmlHelper.Ngay(e, "NgayVaoLam"),
                LuongCoBan = XmlHelper.SoThuc(e, "LuongCoBan"),
                LuongTheoGio = XmlHelper.SoThuc(e, "LuongTheoGio"),
                PhuCap = XmlHelper.SoThuc(e, "PhuCap"),
                TrangThai = XmlHelper.Enum<TrangThaiNhanVien>(e, "TrangThai"),
                GhiChu = XmlHelper.Chuoi(e, "GhiChu")
            };
        }

        protected override void GhiPhanTu(XmlElement e, NhanVien nv)
        {
            e.SetAttribute("MaBP", nv.MaBP);
            XmlHelper.ThemCon(e, "HoTen", nv.HoTen);
            XmlHelper.ThemCon(e, "GioiTinh", nv.GioiTinh.ToString());
            XmlHelper.ThemCon(e, "NgaySinh", XmlHelper.VietNgay(nv.NgaySinh));
            XmlHelper.ThemCon(e, "CCCD", nv.CCCD);
            XmlHelper.ThemCon(e, "SoDienThoai", nv.SoDienThoai);
            XmlHelper.ThemConNeuCo(e, "Email", nv.Email);
            XmlHelper.ThemConNeuCo(e, "DiaChi", nv.DiaChi);
            XmlHelper.ThemCon(e, "ChucVu", nv.ChucVu);
            XmlHelper.ThemCon(e, "LoaiHinh", nv.LoaiHinh.ToString());
            XmlHelper.ThemCon(e, "NgayVaoLam", XmlHelper.VietNgay(nv.NgayVaoLam));
            XmlHelper.ThemCon(e, "LuongCoBan", XmlHelper.VietSo(nv.LuongCoBan));
            XmlHelper.ThemCon(e, "LuongTheoGio", XmlHelper.VietSo(nv.LuongTheoGio));
            XmlHelper.ThemCon(e, "PhuCap", XmlHelper.VietSo(nv.PhuCap));
            XmlHelper.ThemCon(e, "TrangThai", nv.TrangThai.ToString());
            XmlHelper.ThemConNeuCo(e, "GhiChu", nv.GhiChu);
        }

        /// <summary>XPath: /DanhSachNhanVien/NhanVien[@MaBP='BP01']</summary>
        public List<NhanVien> LayTheoBoPhan(string maBP)
        {
            return TruyVan("[@MaBP=" + XmlHelper.XPathLiteral(maBP) + "]");
        }

        /// <summary>XPath: /DanhSachNhanVien/NhanVien[TrangThai='DangLam']</summary>
        public List<NhanVien> LayTheoTrangThai(TrangThaiNhanVien trangThai)
        {
            return TruyVan("[TrangThai='" + trangThai + "']");
        }

        /// <summary>XPath: count(/DanhSachNhanVien/NhanVien[@MaBP='BP01' and TrangThai='DangLam'])</summary>
        public int DemTheoBoPhan(string maBP, bool chiDangLam)
        {
            string viTu = "@MaBP=" + XmlHelper.XPathLiteral(maBP);
            if (chiDangLam) viTu += " and TrangThai='DangLam'";
            return Dem("[" + viTu + "]");
        }
    }
}
