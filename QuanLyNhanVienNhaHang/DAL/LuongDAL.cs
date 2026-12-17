using System;
using System.Collections.Generic;
using System.Xml;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Truy cập Luong.xml — cấu trúc lồng hai cấp (không dùng XmlRepository vì khóa là cặp Tháng/Năm):
    /// <code>
    /// &lt;DanhSachBangLuong&gt;
    ///   &lt;BangLuong Thang="10" Nam="2026" TrangThai="TamTinh"&gt;
    ///     &lt;NgayTinh/&gt; &lt;NgayChot/&gt;? &lt;NguoiChot/&gt;?
    ///     &lt;ChiTietLuong MaNV="NV001"&gt; ... &lt;/ChiTietLuong&gt; ...
    ///   &lt;/BangLuong&gt;
    /// &lt;/DanhSachBangLuong&gt;
    /// </code>
    /// Các bảng lương luôn được giữ theo thứ tự thời gian (Nam, Thang).
    /// </summary>
    public class LuongDAL
    {
        private const string Goc = "/DanhSachBangLuong";

        private static XmlDataContext Context
        {
            get { return XmlDataContext.Current; }
        }

        /// <summary>XPath dùng so sánh số nên "1" hay "01" đều khớp: /DanhSachBangLuong/BangLuong[@Thang=10 and @Nam=2026]</summary>
        private static string XPathBang(int thang, int nam)
        {
            return Goc + "/BangLuong[@Thang=" + thang + " and @Nam=" + nam + "]";
        }

        // ============================== ĐỌC ==============================

        /// <summary>Tất cả bảng lương, sắp theo thời gian. kemChiTiet = false chỉ đọc phần đầu (nhanh hơn).</summary>
        public List<BangLuong> LayTatCa(bool kemChiTiet = true)
        {
            lock (Context.KhoaDongBo)
            {
                var ds = new List<BangLuong>();
                XmlNodeList cacNut = Context.TaiTaiLieu(TepXml.Luong).SelectNodes(Goc + "/BangLuong");
                foreach (XmlNode n in cacNut) ds.Add(DocBangLuong((XmlElement)n, kemChiTiet));
                ds.Sort((a, b) => (a.Nam * 100 + a.Thang).CompareTo(b.Nam * 100 + b.Thang));
                return ds;
            }
        }

        public BangLuong LayBangLuong(int thang, int nam)
        {
            lock (Context.KhoaDongBo)
            {
                var e = Context.TaiTaiLieu(TepXml.Luong).SelectSingleNode(XPathBang(thang, nam)) as XmlElement;
                return e == null ? null : DocBangLuong(e, true);
            }
        }

        public bool TonTai(int thang, int nam)
        {
            lock (Context.KhoaDongBo)
            {
                return Context.TaiTaiLieu(TepXml.Luong).SelectSingleNode(XPathBang(thang, nam)) != null;
            }
        }

        /// <summary>XPath: count(//ChiTietLuong[@MaNV='NV001']) &gt; 0</summary>
        public bool CoLuongCuaNhanVien(string maNV)
        {
            lock (Context.KhoaDongBo)
            {
                object kq = Context.TaiTaiLieu(TepXml.Luong).CreateNavigator()
                    .Evaluate("count(" + Goc + "/BangLuong/ChiTietLuong[@MaNV=" + XmlHelper.XPathLiteral(maNV) + "])");
                return Convert.ToInt32(kq) > 0;
            }
        }

        /// <summary>Lịch sử lương của một nhân viên qua các tháng (mỗi phần tử có Thang/Nam), sắp theo thời gian.</summary>
        public List<ChiTietLuong> LayLichSuNhanVien(string maNV)
        {
            lock (Context.KhoaDongBo)
            {
                var ds = new List<ChiTietLuong>();
                XmlNodeList cacNut = Context.TaiTaiLieu(TepXml.Luong)
                    .SelectNodes(Goc + "/BangLuong/ChiTietLuong[@MaNV=" + XmlHelper.XPathLiteral(maNV) + "]");
                foreach (XmlNode n in cacNut)
                {
                    var e = (XmlElement)n;
                    var cha = (XmlElement)e.ParentNode;
                    ChiTietLuong ct = DocChiTiet(e);
                    ct.Thang = XmlHelper.SoNguyen(cha.GetAttribute("Thang"));
                    ct.Nam = XmlHelper.SoNguyen(cha.GetAttribute("Nam"));
                    ds.Add(ct);
                }
                ds.Sort((a, b) => (a.Nam * 100 + a.Thang).CompareTo(b.Nam * 100 + b.Thang));
                return ds;
            }
        }

        // ============================== GHI ==============================

        /// <summary>Thêm mới hoặc thay thế toàn bộ bảng lương của tháng (giữ thứ tự thời gian trong file).</summary>
        public void Luu(BangLuong bangLuong)
        {
            ThucHien(doc =>
            {
                XmlElement moi = TaoBangLuong(doc, bangLuong);
                XmlNode cu = doc.SelectSingleNode(XPathBang(bangLuong.Thang, bangLuong.Nam));
                if (cu != null)
                {
                    cu.ParentNode.ReplaceChild(moi, cu);
                    return;
                }

                // Chèn trước bảng lương đầu tiên có kỳ muộn hơn.
                int khoaMoi = bangLuong.Nam * 100 + bangLuong.Thang;
                XmlNode viTri = null;
                foreach (XmlNode n in doc.DocumentElement.SelectNodes("BangLuong"))
                {
                    var e = (XmlElement)n;
                    int khoa = XmlHelper.SoNguyen(e.GetAttribute("Nam")) * 100 + XmlHelper.SoNguyen(e.GetAttribute("Thang"));
                    if (khoa > khoaMoi)
                    {
                        viTri = n;
                        break;
                    }
                }
                if (viTri == null) doc.DocumentElement.AppendChild(moi);
                else doc.DocumentElement.InsertBefore(moi, viTri);
            });
        }

        /// <summary>Thay toàn bộ nội dung Luong.xml (dùng khi tạo dữ liệu mẫu).</summary>
        public void ThayTheToanBo(IEnumerable<BangLuong> danhSach)
        {
            var ds = new List<BangLuong>(danhSach);
            ds.Sort((a, b) => (a.Nam * 100 + a.Thang).CompareTo(b.Nam * 100 + b.Thang));
            ThucHien(doc =>
            {
                XmlElement goc = doc.DocumentElement;
                var cu = new List<XmlNode>();
                foreach (XmlNode n in goc.ChildNodes) cu.Add(n);
                foreach (XmlNode n in cu) goc.RemoveChild(n);
                foreach (BangLuong bl in ds) goc.AppendChild(TaoBangLuong(doc, bl));
            });
        }

        public bool Xoa(int thang, int nam)
        {
            lock (Context.KhoaDongBo)
            {
                if (!TonTai(thang, nam)) return false;
                ThucHien(doc =>
                {
                    XmlNode n = doc.SelectSingleNode(XPathBang(thang, nam));
                    if (n != null) n.ParentNode.RemoveChild(n);
                });
                return true;
            }
        }

        private static void ThucHien(Action<XmlDocument> thaoTac)
        {
            lock (Context.KhoaDongBo)
            {
                XmlDocument doc = Context.TaiTaiLieu(TepXml.Luong);
                try
                {
                    thaoTac(doc);
                    Context.Luu(TepXml.Luong, doc);
                }
                catch
                {
                    Context.HuyThayDoi(TepXml.Luong);
                    throw;
                }
            }
        }

        // ============================== ÁNH XẠ ==============================

        private static BangLuong DocBangLuong(XmlElement e, bool kemChiTiet)
        {
            var bl = new BangLuong
            {
                Thang = XmlHelper.SoNguyen(e.GetAttribute("Thang")),
                Nam = XmlHelper.SoNguyen(e.GetAttribute("Nam")),
                TrangThai = XmlHelper.Enum<TrangThaiBangLuong>(e.GetAttribute("TrangThai")),
                NgayTinh = XmlHelper.NgayGio(e, "NgayTinh") ?? DateTime.MinValue,
                NgayChot = XmlHelper.NgayGio(e, "NgayChot"),
                NguoiChot = XmlHelper.Chuoi(e, "NguoiChot")
            };

            if (kemChiTiet)
            {
                foreach (XmlNode n in e.SelectNodes("ChiTietLuong"))
                {
                    ChiTietLuong ct = DocChiTiet((XmlElement)n);
                    ct.Thang = bl.Thang;
                    ct.Nam = bl.Nam;
                    bl.ChiTiet.Add(ct);
                }
            }
            else
            {
                // Không đọc chi tiết nhưng vẫn cần tổng để hiển thị danh sách kỳ lương: đọc gọn các trường tổng.
                foreach (XmlNode n in e.SelectNodes("ChiTietLuong"))
                {
                    var c = (XmlElement)n;
                    bl.ChiTiet.Add(new ChiTietLuong
                    {
                        Thang = bl.Thang,
                        Nam = bl.Nam,
                        MaNV = c.GetAttribute("MaNV"),
                        TongThuNhap = XmlHelper.SoThuc(c, "TongThuNhap"),
                        TongKhauTru = XmlHelper.SoThuc(c, "TongKhauTru"),
                        ThucLinh = XmlHelper.SoThuc(c, "ThucLinh")
                    });
                }
            }
            return bl;
        }

        private static ChiTietLuong DocChiTiet(XmlElement e)
        {
            return new ChiTietLuong
            {
                MaNV = e.GetAttribute("MaNV"),
                HoTen = XmlHelper.Chuoi(e, "HoTen"),
                TenBoPhan = XmlHelper.Chuoi(e, "TenBoPhan"),
                LoaiHinh = XmlHelper.Enum<LoaiHinhLamViec>(e, "LoaiHinh"),
                LuongCoBan = XmlHelper.SoThuc(e, "LuongCoBan"),
                LuongTheoGio = XmlHelper.SoThuc(e, "LuongTheoGio"),
                NgayCongChuan = XmlHelper.SoThuc(e, "NgayCongChuan"),
                NgayCong = XmlHelper.SoThuc(e, "NgayCong"),
                SoGioLam = XmlHelper.SoThuc(e, "SoGioLam"),
                SoGioTangCa = XmlHelper.SoThuc(e, "SoGioTangCa"),
                SoLanDiMuon = XmlHelper.SoNguyen(e, "SoLanDiMuon"),
                SoPhutDiMuon = XmlHelper.SoNguyen(e, "SoPhutDiMuon"),
                SoNgayNghiCoPhep = XmlHelper.SoNguyen(e, "SoNgayNghiCoPhep"),
                SoNgayNghiKhongPhep = XmlHelper.SoNguyen(e, "SoNgayNghiKhongPhep"),
                LuongNgayCong = XmlHelper.SoThuc(e, "LuongNgayCong"),
                TienTangCa = XmlHelper.SoThuc(e, "TienTangCa"),
                PhuCap = XmlHelper.SoThuc(e, "PhuCap"),
                PhuCapCaDem = XmlHelper.SoThuc(e, "PhuCapCaDem"),
                ThuongChuyenCan = XmlHelper.SoThuc(e, "ThuongChuyenCan"),
                ThuongKhac = XmlHelper.SoThuc(e, "ThuongKhac"),
                PhatDiMuon = XmlHelper.SoThuc(e, "PhatDiMuon"),
                PhatNghiKhongPhep = XmlHelper.SoThuc(e, "PhatNghiKhongPhep"),
                BaoHiem = XmlHelper.SoThuc(e, "BaoHiem"),
                KhauTruKhac = XmlHelper.SoThuc(e, "KhauTruKhac"),
                TongThuNhap = XmlHelper.SoThuc(e, "TongThuNhap"),
                TongKhauTru = XmlHelper.SoThuc(e, "TongKhauTru"),
                ThucLinh = XmlHelper.SoThuc(e, "ThucLinh"),
                GhiChu = XmlHelper.Chuoi(e, "GhiChu")
            };
        }

        private static XmlElement TaoBangLuong(XmlDocument doc, BangLuong bl)
        {
            XmlElement e = doc.CreateElement("BangLuong");
            e.SetAttribute("Thang", XmlHelper.VietSo(bl.Thang));
            e.SetAttribute("Nam", XmlHelper.VietSo(bl.Nam));
            e.SetAttribute("TrangThai", bl.TrangThai.ToString());
            XmlHelper.ThemCon(e, "NgayTinh", XmlHelper.VietNgayGio(bl.NgayTinh));
            if (bl.NgayChot.HasValue) XmlHelper.ThemCon(e, "NgayChot", XmlHelper.VietNgayGio(bl.NgayChot.Value));
            XmlHelper.ThemConNeuCo(e, "NguoiChot", bl.NguoiChot);
            foreach (ChiTietLuong ct in bl.ChiTiet) e.AppendChild(TaoChiTiet(doc, ct));
            return e;
        }

        private static XmlElement TaoChiTiet(XmlDocument doc, ChiTietLuong ct)
        {
            XmlElement e = doc.CreateElement("ChiTietLuong");
            e.SetAttribute("MaNV", ct.MaNV);
            XmlHelper.ThemCon(e, "HoTen", ct.HoTen);
            XmlHelper.ThemCon(e, "TenBoPhan", ct.TenBoPhan);
            XmlHelper.ThemCon(e, "LoaiHinh", ct.LoaiHinh.ToString());
            XmlHelper.ThemCon(e, "LuongCoBan", XmlHelper.VietSo(ct.LuongCoBan));
            XmlHelper.ThemCon(e, "LuongTheoGio", XmlHelper.VietSo(ct.LuongTheoGio));
            XmlHelper.ThemCon(e, "NgayCongChuan", XmlHelper.VietSo(ct.NgayCongChuan));
            XmlHelper.ThemCon(e, "NgayCong", XmlHelper.VietSo(ct.NgayCong));
            XmlHelper.ThemCon(e, "SoGioLam", XmlHelper.VietSo(ct.SoGioLam));
            XmlHelper.ThemCon(e, "SoGioTangCa", XmlHelper.VietSo(ct.SoGioTangCa));
            XmlHelper.ThemCon(e, "SoLanDiMuon", XmlHelper.VietSo(ct.SoLanDiMuon));
            XmlHelper.ThemCon(e, "SoPhutDiMuon", XmlHelper.VietSo(ct.SoPhutDiMuon));
            XmlHelper.ThemCon(e, "SoNgayNghiCoPhep", XmlHelper.VietSo(ct.SoNgayNghiCoPhep));
            XmlHelper.ThemCon(e, "SoNgayNghiKhongPhep", XmlHelper.VietSo(ct.SoNgayNghiKhongPhep));
            XmlHelper.ThemCon(e, "LuongNgayCong", XmlHelper.VietSo(ct.LuongNgayCong));
            XmlHelper.ThemCon(e, "TienTangCa", XmlHelper.VietSo(ct.TienTangCa));
            XmlHelper.ThemCon(e, "PhuCap", XmlHelper.VietSo(ct.PhuCap));
            XmlHelper.ThemCon(e, "PhuCapCaDem", XmlHelper.VietSo(ct.PhuCapCaDem));
            XmlHelper.ThemCon(e, "ThuongChuyenCan", XmlHelper.VietSo(ct.ThuongChuyenCan));
            XmlHelper.ThemCon(e, "ThuongKhac", XmlHelper.VietSo(ct.ThuongKhac));
            XmlHelper.ThemCon(e, "PhatDiMuon", XmlHelper.VietSo(ct.PhatDiMuon));
            XmlHelper.ThemCon(e, "PhatNghiKhongPhep", XmlHelper.VietSo(ct.PhatNghiKhongPhep));
            XmlHelper.ThemCon(e, "BaoHiem", XmlHelper.VietSo(ct.BaoHiem));
            XmlHelper.ThemCon(e, "KhauTruKhac", XmlHelper.VietSo(ct.KhauTruKhac));
            XmlHelper.ThemCon(e, "TongThuNhap", XmlHelper.VietSo(ct.TongThuNhap));
            XmlHelper.ThemCon(e, "TongKhauTru", XmlHelper.VietSo(ct.TongKhauTru));
            XmlHelper.ThemCon(e, "ThucLinh", XmlHelper.VietSo(ct.ThucLinh));
            XmlHelper.ThemConNeuCo(e, "GhiChu", ct.GhiChu);
            return e;
        }
    }
}
