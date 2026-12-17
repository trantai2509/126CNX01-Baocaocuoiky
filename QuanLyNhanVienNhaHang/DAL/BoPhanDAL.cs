using System.Xml;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Truy cập BoPhan.xml:
    /// &lt;BoPhan MaBP="BP01"&gt;&lt;TenBoPhan/&gt;&lt;MoTa/&gt;?&lt;TruongBoPhan/&gt;?&lt;/BoPhan&gt;
    /// </summary>
    public class BoPhanDAL : XmlRepository<BoPhan>
    {
        protected override string TenFile
        {
            get { return TepXml.BoPhan; }
        }

        protected override string TenPhanTu
        {
            get { return "BoPhan"; }
        }

        protected override string TenKhoa
        {
            get { return "MaBP"; }
        }

        protected override string LayKhoa(BoPhan bp)
        {
            return bp.MaBP;
        }

        protected override BoPhan DocPhanTu(XmlElement e)
        {
            return new BoPhan
            {
                MaBP = e.GetAttribute("MaBP"),
                TenBoPhan = XmlHelper.ChuoiBatBuoc(e, "TenBoPhan"),
                MoTa = XmlHelper.Chuoi(e, "MoTa"),
                MaTruongBoPhan = XmlHelper.Chuoi(e, "TruongBoPhan")
            };
        }

        protected override void GhiPhanTu(XmlElement e, BoPhan bp)
        {
            XmlHelper.ThemCon(e, "TenBoPhan", bp.TenBoPhan);
            XmlHelper.ThemConNeuCo(e, "MoTa", bp.MoTa);
            XmlHelper.ThemConNeuCo(e, "TruongBoPhan", bp.MaTruongBoPhan);
        }
    }
}
