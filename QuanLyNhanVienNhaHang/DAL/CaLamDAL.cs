using System.Xml;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Truy cập CaLam.xml:
    /// &lt;CaLam MaCa="CA01"&gt;&lt;TenCa/&gt;&lt;GioBatDau&gt;06:00&lt;/GioBatDau&gt;&lt;GioKetThuc&gt;14:00&lt;/GioKetThuc&gt;
    /// &lt;HeSoLuong&gt;1&lt;/HeSoLuong&gt;&lt;SoNguoiToiDa/&gt;&lt;MauHienThi&gt;#F59E0B&lt;/MauHienThi&gt;&lt;MoTa/&gt;?&lt;/CaLam&gt;
    /// </summary>
    public class CaLamDAL : XmlRepository<CaLam>
    {
        protected override string TenFile
        {
            get { return TepXml.CaLam; }
        }

        protected override string TenPhanTu
        {
            get { return "CaLam"; }
        }

        protected override string TenKhoa
        {
            get { return "MaCa"; }
        }

        protected override string LayKhoa(CaLam ca)
        {
            return ca.MaCa;
        }

        protected override CaLam DocPhanTu(XmlElement e)
        {
            return new CaLam
            {
                MaCa = e.GetAttribute("MaCa"),
                TenCa = XmlHelper.ChuoiBatBuoc(e, "TenCa"),
                GioBatDau = XmlHelper.Gio(e, "GioBatDau"),
                GioKetThuc = XmlHelper.Gio(e, "GioKetThuc"),
                HeSoLuong = XmlHelper.SoThuc(e, "HeSoLuong", 1m),
                SoNguoiToiDa = XmlHelper.SoNguyen(e, "SoNguoiToiDa", 10),
                MauHienThi = XmlHelper.Chuoi(e, "MauHienThi") ?? "#F59E0B",
                MoTa = XmlHelper.Chuoi(e, "MoTa")
            };
        }

        protected override void GhiPhanTu(XmlElement e, CaLam ca)
        {
            XmlHelper.ThemCon(e, "TenCa", ca.TenCa);
            XmlHelper.ThemCon(e, "GioBatDau", XmlHelper.VietGio(ca.GioBatDau));
            XmlHelper.ThemCon(e, "GioKetThuc", XmlHelper.VietGio(ca.GioKetThuc));
            XmlHelper.ThemCon(e, "HeSoLuong", XmlHelper.VietSo(ca.HeSoLuong));
            XmlHelper.ThemCon(e, "SoNguoiToiDa", XmlHelper.VietSo(ca.SoNguoiToiDa));
            XmlHelper.ThemCon(e, "MauHienThi", ca.MauHienThi);
            XmlHelper.ThemConNeuCo(e, "MoTa", ca.MoTa);
        }
    }
}
