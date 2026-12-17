using System;
using System.Collections.Generic;
using System.Xml;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Truy cập ChamCong.xml:
    /// <code>
    /// &lt;ChamCong MaCC="CC000001" MaPC="PC000001" MaNV="NV001" MaCa="CA01" Ngay="2026-10-01"&gt;
    ///   &lt;GioVao&gt;05:56&lt;/GioVao&gt;? &lt;GioRa&gt;14:03&lt;/GioRa&gt;? &lt;TrangThai&gt;DungGio&lt;/TrangThai&gt;
    ///   &lt;SoPhutMuon&gt;0&lt;/SoPhutMuon&gt; &lt;SoPhutVeSom&gt;0&lt;/SoPhutVeSom&gt;
    ///   &lt;SoGioLam&gt;8&lt;/SoGioLam&gt; &lt;SoGioTangCa&gt;0&lt;/SoGioTangCa&gt; &lt;GhiChu/&gt;?
    /// &lt;/ChamCong&gt;
    /// </code>
    /// </summary>
    public class ChamCongDAL : XmlRepository<ChamCong>
    {
        protected override string TenFile
        {
            get { return TepXml.ChamCong; }
        }

        protected override string TenPhanTu
        {
            get { return "ChamCong"; }
        }

        protected override string TenKhoa
        {
            get { return "MaCC"; }
        }

        protected override string LayKhoa(ChamCong cc)
        {
            return cc.MaCC;
        }

        protected override ChamCong DocPhanTu(XmlElement e)
        {
            return new ChamCong
            {
                MaCC = e.GetAttribute("MaCC"),
                MaPC = e.GetAttribute("MaPC"),
                MaNV = e.GetAttribute("MaNV"),
                MaCa = e.GetAttribute("MaCa"),
                Ngay = XmlHelper.NgayThuocTinh(e, "Ngay"),
                GioVao = XmlHelper.GioTuyChon(e, "GioVao"),
                GioRa = XmlHelper.GioTuyChon(e, "GioRa"),
                TrangThai = XmlHelper.Enum<TrangThaiChamCong>(e, "TrangThai"),
                SoPhutMuon = XmlHelper.SoNguyen(e, "SoPhutMuon"),
                SoPhutVeSom = XmlHelper.SoNguyen(e, "SoPhutVeSom"),
                SoGioLam = XmlHelper.SoThuc(e, "SoGioLam"),
                SoGioTangCa = XmlHelper.SoThuc(e, "SoGioTangCa"),
                GhiChu = XmlHelper.Chuoi(e, "GhiChu")
            };
        }

        protected override void GhiPhanTu(XmlElement e, ChamCong cc)
        {
            e.SetAttribute("MaPC", cc.MaPC);
            e.SetAttribute("MaNV", cc.MaNV);
            e.SetAttribute("MaCa", cc.MaCa);
            e.SetAttribute("Ngay", XmlHelper.VietNgay(cc.Ngay));
            if (cc.GioVao.HasValue) XmlHelper.ThemCon(e, "GioVao", XmlHelper.VietGio(cc.GioVao.Value));
            if (cc.GioRa.HasValue) XmlHelper.ThemCon(e, "GioRa", XmlHelper.VietGio(cc.GioRa.Value));
            XmlHelper.ThemCon(e, "TrangThai", cc.TrangThai.ToString());
            XmlHelper.ThemCon(e, "SoPhutMuon", XmlHelper.VietSo(cc.SoPhutMuon));
            XmlHelper.ThemCon(e, "SoPhutVeSom", XmlHelper.VietSo(cc.SoPhutVeSom));
            XmlHelper.ThemCon(e, "SoGioLam", XmlHelper.VietSo(cc.SoGioLam));
            XmlHelper.ThemCon(e, "SoGioTangCa", XmlHelper.VietSo(cc.SoGioTangCa));
            XmlHelper.ThemConNeuCo(e, "GhiChu", cc.GhiChu);
        }

        public List<ChamCong> LayTheoNgay(DateTime ngay)
        {
            return TruyVan("[@Ngay='" + XmlHelper.VietNgay(ngay) + "']");
        }

        public List<ChamCong> LayTheoKhoang(DateTime tuNgay, DateTime denNgay)
        {
            return TruyVan("[" + PhanCaDAL.DieuKienKhoang(tuNgay, denNgay) + "]");
        }

        /// <summary>XPath: [starts-with(@Ngay,'2026-10')]</summary>
        public List<ChamCong> LayTheoThang(int thang, int nam)
        {
            return TruyVan("[starts-with(@Ngay,'" + nam.ToString("0000") + "-" + thang.ToString("00") + "')]");
        }

        public List<ChamCong> LayTheoNhanVienThang(string maNV, int thang, int nam)
        {
            return TruyVan("[@MaNV=" + XmlHelper.XPathLiteral(maNV)
                           + " and starts-with(@Ngay,'" + nam.ToString("0000") + "-" + thang.ToString("00") + "')]");
        }

        /// <summary>Bản ghi chấm công của một phân ca (null nếu chưa chấm).</summary>
        public ChamCong LayTheoPhanCa(string maPC)
        {
            List<ChamCong> ds = TruyVan("[@MaPC=" + XmlHelper.XPathLiteral(maPC) + "]");
            return ds.Count > 0 ? ds[0] : null;
        }

        public bool CoChamCongCuaNhanVien(string maNV)
        {
            return Dem("[@MaNV=" + XmlHelper.XPathLiteral(maNV) + "]") > 0;
        }

        public bool CoChamCongCuaCa(string maCa)
        {
            return Dem("[@MaCa=" + XmlHelper.XPathLiteral(maCa) + "]") > 0;
        }

        /// <summary>Tập mã phân ca đã có chấm công trong khoảng ngày (chọn trực tiếp nút thuộc tính @MaPC).</summary>
        public HashSet<string> LayTapMaPCDaCham(DateTime tuNgay, DateTime denNgay)
        {
            var tap = new HashSet<string>();
            lock (Context.KhoaDongBo)
            {
                XmlNodeList ds = Context.TaiTaiLieu(TenFile)
                    .SelectNodes(XPathTatCa + "[" + PhanCaDAL.DieuKienKhoang(tuNgay, denNgay) + "]/@MaPC");
                if (ds != null)
                    foreach (XmlNode n in ds) tap.Add(n.Value);
            }
            return tap;
        }
    }
}
