using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.BUS;
using QuanLyNhanVienNhaHang.DTO;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class NhanVienController : Controller
    {
        private readonly NhanVienWebService _nvSvc;
        private readonly BoPhanWebService _bpSvc;
        private readonly CauHinhWebService _chSvc;
        private readonly XsltReportWebService _xsltSvc;
        private readonly WebPermissionGuard _guard;

        public NhanVienController(NhanVienWebService nvSvc, BoPhanWebService bpSvc,
            CauHinhWebService chSvc, XsltReportWebService xsltSvc, WebPermissionGuard guard)
        {
            _nvSvc = nvSvc;
            _bpSvc = bpSvc;
            _chSvc = chSvc;
            _xsltSvc = xsltSvc;
            _guard = guard;
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.NhanVien)]
        public IActionResult Index(string tuKhoa = null, string maBP = null, TrangThaiNhanVien? trangThai = null, LoaiHinhLamViec? loaiHinh = null)
        {
            var ds = _nvSvc.TimKiem(tuKhoa, maBP, trangThai, loaiHinh);
            var vm = new NhanVienIndexViewModel
            {
                TuKhoa = tuKhoa,
                MaBP = maBP,
                TrangThai = trangThai,
                LoaiHinh = loaiHinh,
                DanhSachBoPhan = _bpSvc.LayTatCa(),
                DanhSachNhanVien = ds,
                TongSoTrongHeThong = _nvSvc.LayTatCa().Count
            };
            return View(vm);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.NhanVien)]
        public IActionResult TimKiemNhanh(string tuKhoa = null, string maBP = null, TrangThaiNhanVien? trangThai = null, LoaiHinhLamViec? loaiHinh = null)
        {
            var ds = _nvSvc.TimKiem(tuKhoa, maBP, trangThai, loaiHinh);
            int tongHeThong = _nvSvc.LayTatCa().Count;
            bool coQuyenSua = _guard.CoQuyenSua(ChucNangWeb.NhanVien);
            return Json(new
            {
                tongHienThi = ds.Count,
                tongHeThong,
                coQuyenSua,
                items = ds.Select(nv => new
                {
                    maNV = nv.MaNV,
                    hoTen = nv.HoTen,
                    gioiTinh = nv.GioiTinh.Ten(),
                    tuoi = nv.Tuoi,
                    tenBoPhan = nv.TenBoPhan,
                    chucVu = nv.ChucVu,
                    tenLoaiHinh = nv.TenLoaiHinh,
                    soDienThoai = nv.SoDienThoai,
                    mucLuongHienThi = nv.MucLuongHienThi,
                    tenTrangThai = nv.TenTrangThai,
                    badgeCls = nv.TrangThai == TrangThaiNhanVien.DangLam ? "badge-green"
                        : nv.TrangThai == TrangThaiNhanVien.TamNghi ? "badge-amber" : "badge-red"
                })
            });
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.NhanVien)]
        public IActionResult HoSo(string id)
        {
            var nv = _nvSvc.LayTheoMa(id);
            if (nv == null)
            {
                TempData["Error"] = $"Không tìm thấy nhân viên {id}.";
                return RedirectToAction(nameof(Index));
            }
            var vm = new NhanVienHoSoViewModel
            {
                NhanVien = nv,
                LichSuLuong = _nvSvc.LayLichSuLuong(nv.MaNV),
                LyDoKhongTheXoa = _nvSvc.KiemTraXoa(nv.MaNV)
            };
            return View(vm);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.NhanVien, true)]
        public IActionResult TaoMoi()
        {
            var cfg = _chSvc.Lay();
            var nv = new NhanVien
            {
                MaNV = _nvSvc.TaoMaMoi(),
                NgaySinh = new DateTime(2000, 1, 1),
                NgayVaoLam = DateTime.Today,
                LuongCoBan = cfg.LuongToiThieuVung,
                PhuCap = 300000m
            };
            return View("Form", new NhanVienFormViewModel
            {
                LaThemMoi = true,
                NhanVien = nv,
                DanhSachBoPhan = _bpSvc.LayTatCa(),
                LuongToiThieuVung = cfg.LuongToiThieuVung
            });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.NhanVien, true)]
        [ValidateAntiForgeryToken]
        public IActionResult TaoMoi(NhanVienFormViewModel model)
        {
            return LuuBieuMau(model, laThemMoi: true);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.NhanVien, true)]
        public IActionResult Sua(string id)
        {
            var nv = _nvSvc.LayTheoMa(id);
            if (nv == null)
            {
                TempData["Error"] = $"Không tìm thấy nhân viên {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View("Form", new NhanVienFormViewModel
            {
                LaThemMoi = false,
                NhanVien = nv,
                DanhSachBoPhan = _bpSvc.LayTatCa(),
                LuongToiThieuVung = _chSvc.Lay().LuongToiThieuVung
            });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.NhanVien, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Sua(NhanVienFormViewModel model)
        {
            return LuuBieuMau(model, laThemMoi: false);
        }

        private IActionResult LuuBieuMau(NhanVienFormViewModel model, bool laThemMoi)
        {
            model.LaThemMoi = laThemMoi;
            model.DanhSachBoPhan = _bpSvc.LayTatCa();
            model.LuongToiThieuVung = _chSvc.Lay().LuongToiThieuVung;

            try
            {
                if (laThemMoi)
                {
                    _nvSvc.Them(model.NhanVien);
                    TempData["Success"] = $"Đã thêm nhân viên {model.NhanVien.MaNV} – {model.NhanVien.HoTen}.";
                }
                else
                {
                    _nvSvc.CapNhat(model.NhanVien);
                    TempData["Success"] = $"Đã cập nhật hồ sơ {model.NhanVien.MaNV} – {model.NhanVien.HoTen}.";
                }
                return RedirectToAction(nameof(HoSo), new { id = model.NhanVien.MaNV });
            }
            catch (BusinessException ex)
            {
                foreach (string dong in ex.Message.Split('\n'))
                    ModelState.AddModelError(string.Empty, dong);
                return View("Form", model);
            }
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.NhanVien, true)]
        [ValidateAntiForgeryToken]
        public IActionResult ChoNghiViec(string id)
        {
            try
            {
                int soCaHuy = _nvSvc.ChoNghiViec(id);
                TempData["Success"] = $"Đã chuyển {id} sang trạng thái Đã nghỉ việc (hủy {soCaHuy} ca phân công tương lai).";
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction(nameof(HoSo), new { id });
        }

        [HttpPost]
        [YeuCauQuyen(ChucNangWeb.NhanVien, true)]
        [ValidateAntiForgeryToken]
        public IActionResult Xoa(string id)
        {
            try
            {
                _nvSvc.Xoa(id);
                TempData["Success"] = $"Đã xóa nhân viên {id}.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(HoSo), new { id });
            }
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.NhanVien)]
        public IActionResult XuatXml(string tuKhoa = null, string maBP = null, TrangThaiNhanVien? trangThai = null, LoaiHinhLamViec? loaiHinh = null)
        {
            var ds = _nvSvc.TimKiem(tuKhoa, maBP, trangThai, loaiHinh);
            string moTa = TaoMoTaLoc(tuKhoa, maBP, trangThai, loaiHinh);
            string xmlContent = _nvSvc.XuatXmlDanhSachDaLoc(ds, moTa);
            string fileName = $"NhanVien_Loc_{DateTime.Now:yyyyMMdd_HHmmss}.xml";
            return File(Encoding.UTF8.GetBytes(xmlContent), "application/xml; charset=utf-8", fileName);
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.NhanVien)]
        public IActionResult XuatHtml(string tuKhoa = null, string maBP = null, TrangThaiNhanVien? trangThai = null, LoaiHinhLamViec? loaiHinh = null)
        {
            var ds = _nvSvc.TimKiem(tuKhoa, maBP, trangThai, loaiHinh);
            string html = _xsltSvc.XuatDanhSachNhanVienHtml(ds, maBP);
            return Content(html, "text/html; charset=utf-8");
        }

        [HttpGet]
        [YeuCauQuyen(ChucNangWeb.NhanVien)]
        public IActionResult XuatExcel(string tuKhoa = null, string maBP = null, TrangThaiNhanVien? trangThai = null, LoaiHinhLamViec? loaiHinh = null)
        {
            var ds = _nvSvc.TimKiem(tuKhoa, maBP, trangThai, loaiHinh);
            byte[] data = _xsltSvc.XuatExcelDanhSachNhanVien(ds);
            return File(data, "application/vnd.ms-excel", $"DanhSachNhanVien_{DateTime.Now:yyyyMMdd_HHmm}.xml");
        }

        private static string TaoMoTaLoc(string tuKhoa, string maBP, TrangThaiNhanVien? trangThai, LoaiHinhLamViec? loaiHinh)
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(maBP)) parts.Add("Bộ phận: " + maBP);
            if (trangThai.HasValue) parts.Add("Trạng thái: " + trangThai.Value.Ten());
            if (loaiHinh.HasValue) parts.Add("Loại hình: " + loaiHinh.Value.Ten());
            if (!string.IsNullOrWhiteSpace(tuKhoa)) parts.Add("Từ khóa: \"" + tuKhoa.Trim() + "\"");
            return parts.Count > 0 ? string.Join(" | ", parts) : "Tất cả nhân viên";
        }
    }
}
