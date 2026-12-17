using System.Xml;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Truy cập TaiKhoan.xml:
    /// &lt;TaiKhoan TenDangNhap="admin"&gt;&lt;HoTen/&gt;&lt;VaiTro/&gt;&lt;MatKhauHash/&gt;&lt;Muoi/&gt;&lt;HoatDong/&gt;
    /// &lt;MaNV/&gt;?&lt;LanDangNhapCuoi/&gt;?&lt;/TaiKhoan&gt;
    /// </summary>
    public class TaiKhoanDAL : XmlRepository<TaiKhoan>
    {
        protected override string TenFile
        {
            get { return TepXml.TaiKhoan; }
        }

        protected override string TenPhanTu
        {
            get { return "TaiKhoan"; }
        }

        protected override string TenKhoa
        {
            get { return "TenDangNhap"; }
        }

        protected override string LayKhoa(TaiKhoan tk)
        {
            return tk.TenDangNhap;
        }

        protected override TaiKhoan DocPhanTu(XmlElement e)
        {
            return new TaiKhoan
            {
                TenDangNhap = e.GetAttribute("TenDangNhap"),
                HoTen = XmlHelper.ChuoiBatBuoc(e, "HoTen"),
                VaiTro = XmlHelper.Enum<VaiTro>(e, "VaiTro"),
                MatKhauHash = XmlHelper.ChuoiBatBuoc(e, "MatKhauHash"),
                Muoi = XmlHelper.ChuoiBatBuoc(e, "Muoi"),
                HoatDong = XmlHelper.Logic(e, "HoatDong", true),
                MaNV = XmlHelper.Chuoi(e, "MaNV"),
                LanDangNhapCuoi = XmlHelper.NgayGio(e, "LanDangNhapCuoi")
            };
        }

        protected override void GhiPhanTu(XmlElement e, TaiKhoan tk)
        {
            XmlHelper.ThemCon(e, "HoTen", tk.HoTen);
            XmlHelper.ThemCon(e, "VaiTro", tk.VaiTro.ToString());
            XmlHelper.ThemCon(e, "MatKhauHash", tk.MatKhauHash);
            XmlHelper.ThemCon(e, "Muoi", tk.Muoi);
            XmlHelper.ThemCon(e, "HoatDong", XmlHelper.VietLogic(tk.HoatDong));
            XmlHelper.ThemConNeuCo(e, "MaNV", tk.MaNV);
            if (tk.LanDangNhapCuoi.HasValue)
                XmlHelper.ThemCon(e, "LanDangNhapCuoi", XmlHelper.VietNgayGio(tk.LanDangNhapCuoi.Value));
        }
    }
}
