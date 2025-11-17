using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using doanltw.Models;
using doanltw.Models.HOA;

namespace doanltw.Controllers
{
    public class CategoryController : Controller
    {
        // khoi tao database
        HoaDb_newEntities db = new HoaDb_newEntities();
        // GET: Category
        public ActionResult DanhSachDanhMuc()
        {

            var categories = db.tb_Category.ToList();
            return View(categories);

        }
        [HttpGet]
        public ActionResult ThemMoiDanhMuc()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemMoiDanhMuc(tb_Category cate)
        {
            if (cate.CreatedDate == DateTime.MinValue)
            {
                cate.CreatedDate = DateTime.Now;
            }

            if (cate.ModifiedDate == DateTime.MinValue)
            {
                cate.ModifiedDate = cate.CreatedDate;
            }
            db.tb_Category.Add(cate);
            db.SaveChanges();
            return RedirectToAction("DanhSachDanhMuc");
        }

        [HttpGet]
        public ActionResult Sua(int id)
        {
            var cate = db.tb_Category.Find(id);
            return View(cate);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(int id, tb_Category cate)
        {
            var cate2 = db.tb_Category.Find(id);
            cate2.Title = cate.Title;
            db.SaveChanges();
            return RedirectToAction("DanhSachDanhMuc");
        }

        [HttpGet]
        public ActionResult Xoa(int id)
        {
            var cate = db.tb_Category.Find(id);
            return View(cate);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Xoa(string id, tb_Category cate)
        {
            var cateToDelete = db.tb_Category.Find(id);

            if (cateToDelete != null)
            {
                db.tb_Category.Remove(cateToDelete);
                db.SaveChanges();
            }
            return RedirectToAction("DanhSachDanhMuc");
        }
        public ActionResult ChiTiet(int id)
        {
            var cate = db.tb_Category.Find(id);
            return View(cate);
        }
    }
}