using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace doanltw.Controllers
{
    public class DefaultController : Controller
    {
        // GET: Default
        public ActionResult TrangChu()
        {
            return View();
        }
        public ActionResult SanPham()
        {
            return View();
        }
        public ActionResult DonHang()
        {
            return View();
        }
        public ActionResult KhuyenMai()
        {
            return View();
        }
        public ActionResult AboutUs()
        {
            return View();
        }

        public ActionResult Xacnhan()
        {
            return View();
        }
        public ActionResult Dangnhap()
        {
            return View();
        }

    }
}