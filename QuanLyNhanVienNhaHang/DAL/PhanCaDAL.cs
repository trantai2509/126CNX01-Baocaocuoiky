using System;
using System.Collections.Generic;
using System.Xml;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Truy cập PhanCa.xml:
    /// &lt;PhanCa MaPC="PC000001" MaNV="NV001" MaCa="CA01" Ngay="2026-10-01"&gt;&lt;GhiChu/&gt;?&lt;/PhanCa&gt;
    /// <para>Minh họa XPath 1.0: so sánh khoảng ngày bằng number(translate(@Ngay,'-','')) và lọc tháng bằng starts-with().</para>
    /// </summary>
    public class PhanCaDAL : XmlRepository<PhanCa>
    {
        protected override string TenFile
        {
            get { return TepXml.PhanCa; }
        }

        protected override string TenPhanTu
        {
            get { return "PhanCa"; }
        }

        protected override string TenKhoa
        {
            get { return "MaPC"; }
        }

        protected override string LayKhoa(PhanCa pc)
        {
            return pc.MaPC;
        }

        protected override PhanCa DocPhanTu(XmlElement e)
        {
            return new PhanCa
            {
                MaPC = e.GetAttribute("MaPC"),
                MaNV = e.GetAttribute("MaNV"),
                MaCa = e.GetAttribute("MaCa"),
                Ngay = XmlHelper.NgayThuocTinh(e, "Ngay"),
                GhiChu = XmlHelper.Chuoi(e, "GhiChu")
            };
        }

        protected override void GhiPhanTu(XmlElement e, PhanCa pc)
        {
            e.SetAttribute("MaNV", pc.MaNV);
            e.SetAttribute("MaCa", pc.MaCa);
            e.SetAttribute("Ngay", XmlHelper.VietNgay(pc.Ngay));
            XmlHelper.ThemConNeuCo(e, "GhiChu", pc.GhiChu);
        }

        /// <summary>XPath: [@Ngay='2026-10-01']</summary>
        public List<PhanCa> LayTheoNgay(DateTime ngay)
        {
            return TruyVan("[@Ngay='" + XmlHelper.VietNgay(ngay) + "']");
        }

        /// <summary>XPath: [number(translate(@Ngay,'-','')) &gt;= 20261001 and number(translate(@Ngay,'-','')) &lt;= 20261007]</summary>
        public List<PhanCa> LayTheoKhoang(DateTime tuNgay, DateTime denNgay)
        {
            return TruyVan("[" + DieuKienKhoang(tuNgay, denNgay) + "]");
        }

        /// <summary>XPath: [starts-with(@Ngay,'2026-10')]</summary>
        public List<PhanCa> LayTheoThang(int thang, int nam)
        {
            return TruyVan("[starts-with(@Ngay,'" + nam.ToString("0000") + "-" + thang.ToString("00") + "')]");
        }

        public List<PhanCa> LayTheoNhanVien(string maNV, DateTime tuNgay, DateTime denNgay)
        {
            return TruyVan("[@MaNV=" + XmlHelper.XPathLiteral(maNV) + " and " + DieuKienKhoang(tuNgay, denNgay) + "]");
        }

        public bool CoPhanCaCuaNhanVien(string maNV)
        {
            return Dem("[@MaNV=" + XmlHelper.XPathLiteral(maNV) + "]") > 0;
        }

        public bool CoPhanCaCuaCa(string maCa)
        {
            return Dem("[@MaCa=" + XmlHelper.XPathLiteral(maCa) + "]") > 0;
        }

        internal static string DieuKienKhoang(DateTime tuNgay, DateTime denNgay)
        {
            string so = XmlHelper.XPathSoNgay("Ngay");
            return so + " >= " + XmlHelper.SoNgay(tuNgay) + " and " + so + " <= " + XmlHelper.SoNgay(denNgay);
        }
    }
}
