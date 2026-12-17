using System.IO;
using System.Xml;
using QuanLyNhanVienNhaHang.DTO;

namespace QuanLyNhanVienNhaHang.DAL
{
    /// <summary>
    /// Truy cập CauHinh.xml (tài liệu đơn, không phải danh sách):
    /// <code>
    /// &lt;CauHinh&gt;
    ///   &lt;ThongTinNhaHang&gt;&lt;TenNhaHang/&gt;&lt;DiaChi/&gt;&lt;SoDienThoai/&gt;&lt;Email/&gt;?&lt;/ThongTinNhaHang&gt;
    ///   &lt;QuyDinhChamCong&gt;...&lt;/QuyDinhChamCong&gt;
    ///   &lt;QuyDinhLuong&gt;...&lt;/QuyDinhLuong&gt;
    ///   &lt;DanhSachNgayLe&gt;&lt;NgayLe Ngay="2026-09-02" Ten="Quốc khánh"/&gt;...&lt;/DanhSachNgayLe&gt;
    /// &lt;/CauHinh&gt;
    /// </code>
    /// Phần nào thiếu trong file sẽ lấy giá trị mặc định của lớp <see cref="CauHinh"/>.
    /// </summary>
    public class CauHinhDAL
    {
        private static XmlDataContext Context
        {
            get { return XmlDataContext.Current; }
        }

        public CauHinh Lay()
        {
            var ch = new CauHinh();
            lock (Context.KhoaDongBo)
            {
                XmlElement goc = Context.TaiTaiLieu(TepXml.CauHinh).DocumentElement;
                if (goc == null) return ch;

                XmlElement tt = goc["ThongTinNhaHang"];
                if (tt != null)
                {
                    ch.TenNhaHang = XmlHelper.Chuoi(tt, "TenNhaHang") ?? ch.TenNhaHang;
                    ch.DiaChi = XmlHelper.Chuoi(tt, "DiaChi") ?? ch.DiaChi;
                    ch.SoDienThoai = XmlHelper.Chuoi(tt, "SoDienThoai") ?? ch.SoDienThoai;
                    ch.Email = XmlHelper.Chuoi(tt, "Email");
                }

                XmlElement cc = goc["QuyDinhChamCong"];
                if (cc != null)
                {
                    ch.SoPhutChoPhepMuon = XmlHelper.SoNguyen(cc, "SoPhutChoPhepMuon", ch.SoPhutChoPhepMuon);
                    ch.SoPhutChoPhepVeSom = XmlHelper.SoNguyen(cc, "SoPhutChoPhepVeSom", ch.SoPhutChoPhepVeSom);
                    ch.SoPhutToiThieuTangCa = XmlHelper.SoNguyen(cc, "SoPhutToiThieuTangCa", ch.SoPhutToiThieuTangCa);
                }

                XmlElement l = goc["QuyDinhLuong"];
                if (l != null)
                {
                    ch.NgayCongChuan = XmlHelper.SoThuc(l, "NgayCongChuan", ch.NgayCongChuan);
                    ch.HeSoTangCaNgayThuong = XmlHelper.SoThuc(l, "HeSoTangCaNgayThuong", ch.HeSoTangCaNgayThuong);
                    ch.HeSoTangCaNgayNghi = XmlHelper.SoThuc(l, "HeSoTangCaNgayNghi", ch.HeSoTangCaNgayNghi);
                    ch.HeSoTangCaNgayLe = XmlHelper.SoThuc(l, "HeSoTangCaNgayLe", ch.HeSoTangCaNgayLe);
                    ch.PhatDiMuonMoiLan = XmlHelper.SoThuc(l, "PhatDiMuonMoiLan", ch.PhatDiMuonMoiLan);
                    ch.PhatNghiKhongPhep = XmlHelper.SoThuc(l, "PhatNghiKhongPhep", ch.PhatNghiKhongPhep);
                    ch.ThuongChuyenCan = XmlHelper.SoThuc(l, "ThuongChuyenCan", ch.ThuongChuyenCan);
                    ch.SoLanMuonToiDaDuocThuong = XmlHelper.SoNguyen(l, "SoLanMuonToiDaDuocThuong", ch.SoLanMuonToiDaDuocThuong);
                    ch.TyLeBHXH = XmlHelper.SoThuc(l, "TyLeBHXH", ch.TyLeBHXH);
                    ch.TyLeBHYT = XmlHelper.SoThuc(l, "TyLeBHYT", ch.TyLeBHYT);
                    ch.TyLeBHTN = XmlHelper.SoThuc(l, "TyLeBHTN", ch.TyLeBHTN);
                    ch.SoNgayCongToiThieuDongBH = XmlHelper.SoNguyen(l, "SoNgayCongToiThieuDongBH", ch.SoNgayCongToiThieuDongBH);
                    ch.LuongToiThieuVung = XmlHelper.SoThuc(l, "LuongToiThieuVung", ch.LuongToiThieuVung);
                }

                XmlElement le = goc["DanhSachNgayLe"];
                if (le != null)
                {
                    foreach (XmlNode n in le.SelectNodes("NgayLe"))
                    {
                        var e = (XmlElement)n;
                        ch.DanhSachNgayLe.Add(new NgayNghiLe
                        {
                            Ngay = XmlHelper.NgayThuocTinh(e, "Ngay"),
                            Ten = e.GetAttribute("Ten")
                        });
                    }
                    ch.DanhSachNgayLe.Sort((a, b) => a.Ngay.CompareTo(b.Ngay));
                }
            }
            return ch;
        }

        /// <summary>Ghi toàn bộ cấu hình (dựng lại tài liệu mới, kiểm tra XSD trước khi ghi).</summary>
        public void Luu(CauHinh ch)
        {
            lock (Context.KhoaDongBo)
            {
                XmlDocument doc = Context.TaoTaiLieuRong(TepXml.CauHinh);
                XmlElement goc = doc.DocumentElement;

                XmlElement tt = doc.CreateElement("ThongTinNhaHang");
                XmlHelper.ThemCon(tt, "TenNhaHang", ch.TenNhaHang);
                XmlHelper.ThemCon(tt, "DiaChi", ch.DiaChi);
                XmlHelper.ThemCon(tt, "SoDienThoai", ch.SoDienThoai);
                XmlHelper.ThemConNeuCo(tt, "Email", ch.Email);
                goc.AppendChild(tt);

                XmlElement cc = doc.CreateElement("QuyDinhChamCong");
                XmlHelper.ThemCon(cc, "SoPhutChoPhepMuon", XmlHelper.VietSo(ch.SoPhutChoPhepMuon));
                XmlHelper.ThemCon(cc, "SoPhutChoPhepVeSom", XmlHelper.VietSo(ch.SoPhutChoPhepVeSom));
                XmlHelper.ThemCon(cc, "SoPhutToiThieuTangCa", XmlHelper.VietSo(ch.SoPhutToiThieuTangCa));
                goc.AppendChild(cc);

                XmlElement l = doc.CreateElement("QuyDinhLuong");
                XmlHelper.ThemCon(l, "NgayCongChuan", XmlHelper.VietSo(ch.NgayCongChuan));
                XmlHelper.ThemCon(l, "HeSoTangCaNgayThuong", XmlHelper.VietSo(ch.HeSoTangCaNgayThuong));
                XmlHelper.ThemCon(l, "HeSoTangCaNgayNghi", XmlHelper.VietSo(ch.HeSoTangCaNgayNghi));
                XmlHelper.ThemCon(l, "HeSoTangCaNgayLe", XmlHelper.VietSo(ch.HeSoTangCaNgayLe));
                XmlHelper.ThemCon(l, "PhatDiMuonMoiLan", XmlHelper.VietSo(ch.PhatDiMuonMoiLan));
                XmlHelper.ThemCon(l, "PhatNghiKhongPhep", XmlHelper.VietSo(ch.PhatNghiKhongPhep));
                XmlHelper.ThemCon(l, "ThuongChuyenCan", XmlHelper.VietSo(ch.ThuongChuyenCan));
                XmlHelper.ThemCon(l, "SoLanMuonToiDaDuocThuong", XmlHelper.VietSo(ch.SoLanMuonToiDaDuocThuong));
                XmlHelper.ThemCon(l, "TyLeBHXH", XmlHelper.VietSo(ch.TyLeBHXH));
                XmlHelper.ThemCon(l, "TyLeBHYT", XmlHelper.VietSo(ch.TyLeBHYT));
                XmlHelper.ThemCon(l, "TyLeBHTN", XmlHelper.VietSo(ch.TyLeBHTN));
                XmlHelper.ThemCon(l, "SoNgayCongToiThieuDongBH", XmlHelper.VietSo(ch.SoNgayCongToiThieuDongBH));
                XmlHelper.ThemCon(l, "LuongToiThieuVung", XmlHelper.VietSo(ch.LuongToiThieuVung));
                goc.AppendChild(l);

                XmlElement le = doc.CreateElement("DanhSachNgayLe");
                var ds = new System.Collections.Generic.List<NgayNghiLe>(ch.DanhSachNgayLe ?? new System.Collections.Generic.List<NgayNghiLe>());
                ds.Sort((a, b) => a.Ngay.CompareTo(b.Ngay));
                foreach (NgayNghiLe n in ds)
                {
                    XmlElement e = doc.CreateElement("NgayLe");
                    e.SetAttribute("Ngay", XmlHelper.VietNgay(n.Ngay));
                    e.SetAttribute("Ten", n.Ten ?? "");
                    le.AppendChild(e);
                }
                goc.AppendChild(le);

                Context.Luu(TepXml.CauHinh, doc);
            }
        }

        /// <summary>Tạo CauHinh.xml với giá trị mặc định nếu file chưa có hoặc đang rỗng.</summary>
        public void DamBaoTonTai()
        {
            lock (Context.KhoaDongBo)
            {
                bool canTao = !File.Exists(Context.DuongDan(TepXml.CauHinh));
                if (!canTao)
                {
                    XmlElement goc = Context.TaiTaiLieu(TepXml.CauHinh).DocumentElement;
                    canTao = goc == null || goc["QuyDinhLuong"] == null;
                }
                if (canTao) Luu(Lay());
            }
        }
    }
}
