using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyNhanVienNhaHang.Web.Filters;
using QuanLyNhanVienNhaHang.Web.Models;
using QuanLyNhanVienNhaHang.Web.Services;

namespace QuanLyNhanVienNhaHang.Web.Controllers
{
    public class HomeController : Controller
    {

        private readonly CauHinhWebService _cauHinhSvc;
        private readonly ThongKeWebService _tkSvc;


        public HomeController(CauHinhWebService cauHinhSvc,
            ThongKeWebService tkSvc)
        {
            _cauHinhSvc = cauHinhSvc;
            _tkSvc = tkSvc;
        }

        [YeuCauQuyen(ChucNangWeb.TongQuan)]
        public IActionResult Index()
        {
            var vm = new TongQuanWebViewModel
            {
                DuLieu = _tkSvc.LayTongQuanHomNay(),
                CauHinh = _cauHinhSvc.Lay()
            };
            return View(vm);
        }

        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
