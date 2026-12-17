using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class ThongKeController : Controller
    {
        private readonly ThongKeWebService _tkSvc;
        private readonly CauHinhWebService _chSvc;
        private readonly WebPermissionGuard _guard;

        public ThongKeController(ThongKeWebService tkSvc, CauHinhWebService chSvc, WebPermissionGuard guard)
        {
            _tkSvc = tkSvc;
            _chSvc = chSvc;
            _guard = guard;
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.ThongKe)]
        public IActionResult Index(string tab = "nhansu", int? thang = null, int? nam = null)
        {
            QuyTac.ThangTruoc(DateTime.Today.Month, DateTime.Today.Year, out int defT, out int defN);
            int t = thang ?? defT;
            int n = nam ?? defN;

            var vm = new ThongKeWebViewModel
            {
                Tab = string.IsNullOrWhiteSpace(tab) ? "nhansu" : tab.ToLowerInvariant(),
                Thang = t,
                Nam = n,
                NhanSu = _tkSvc.LayThongKeNhanSu(),
                ChamCong = _tkSvc.LayThongKeChamCong(t, n),
                Luong = _tkSvc.LayThongKeLuong(t, n),
                XuHuong6Thang = _tkSvc.XuHuongQuyLuong(6, t, n)
            };
            return View(vm);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.ThongKe)]
        public IActionResult XuatXml(int thang, int nam)
        {
            var ns = _tkSvc.LayThongKeNhanSu();
            var cc = _tkSvc.LayThongKeChamCong(thang, nam);
            var luong = _tkSvc.LayThongKeLuong(thang, nam);
            var inv = CultureInfo.InvariantCulture;

            var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"),
                new XElement("BaoCaoThongKeXml",
                    new XElement("ThongTinBaoCao",
                        new XElement("NhaHang", _chSvc.Lay().TenNhaHang),
                        new XElement("KyThongKe", $"{thang:00}/{nam}"),
                        new XElement("NguoiXuat", _guard.TenDangNhap),
                        new XElement("ThoiGianXuat", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss", inv))),
                    new XElement("NhanSu",
                        new XAttribute("TongSo", ns.TongSo),
                        new XAttribute("DangLam", ns.DangLam),
                        new XAttribute("TamNghi", ns.TamNghi),
                        new XAttribute("DaNghiViec", ns.DaNghiViec),
                        ns.TheoBoPhan.Select(b => new XElement("BoPhan",
                            new XAttribute("MaBP", b.Ma ?? ""),
                            new XAttribute("Ten", b.Nhan),
                            new XAttribute("DangLam", b.GiaTri),
                            new XAttribute("Tong", b.GiaTri2)))),
                    new XElement("ChamCong",
                        new XAttribute("TongCaPhan", cc.TongCaPhan),
                        new XAttribute("DaCham", cc.SoCaDaCham),
                        new XAttribute("DungGio", cc.DungGio),
                        new XAttribute("DiMuon", cc.DiMuon),
                        new XAttribute("VeSom", cc.VeSom),
                        new XAttribute("TongGioLam", cc.TongGioLam.ToString("0.##", inv)),
                        new XAttribute("TongGioTangCa", cc.TongGioTangCa.ToString("0.##", inv))),
                    new XElement("QuyLuong",
                        new XAttribute("CoDuLieu", luong.CoDuLieu),
                        new XAttribute("SoNhanVien", luong.SoNhanVien),
                        new XAttribute("TongThucLinh", luong.TongThucLinh.ToString("0", inv)))));

            string xml = XmlMirrorService.FormatDocument(doc);
            return File(Encoding.UTF8.GetBytes(xml), "application/xml; charset=utf-8", $"ThongKe_{thang:00}_{nam}.xml");
        }
    }
}
