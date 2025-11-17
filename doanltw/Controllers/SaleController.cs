using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using doanltw.Models;
using doanltw.Models.HOA;

namespace doanltw.Controllers
{
    public class SaleController : Controller
    {
        HoaDb_newEntities db = new HoaDb_newEntities();
        // GET: Sale
        public ActionResult Index()
        {
            var sales = db.tb_Sale.ToList();
            return View(sales);
        }
        // GET: Sale/Create
        [HttpGet]
        public ActionResult Create()
        {
           
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(tb_Sale sale)
        {
            if (ModelState.IsValid)
            {
                sale.CreatedDate = DateTime.Now;
                sale.ModifiedDate = DateTime.Now;
                db.tb_Sale.Add(sale);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sale);
        }

        [HttpGet]
        public ActionResult Sua(int id)
        {
            var sale = db.tb_Sale.Find(id);
            if (sale == null)
            {
                return HttpNotFound();
            }
            return View(sale);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sua(int id, tb_Sale sale) 
        {
            var saleToUpdate = db.tb_Sale.Find(id);
                if (saleToUpdate != null)
                {
                    saleToUpdate.Title = sale.Title;
                    saleToUpdate.Description = sale.Description;
                    saleToUpdate.Detail = sale.Detail;
                    saleToUpdate.Quantity = sale.Quantity;
                    saleToUpdate.ModifiedDate = DateTime.Now; 

                    db.SaveChanges();
                    return RedirectToAction("Index"); 
                }
            return View(sale);

        }

        [HttpGet]
        public ActionResult Xoa(int id) 
        {
            var sale = db.tb_Sale.Find(id);
            if (sale == null)
            {
                return HttpNotFound();
            }
            return View(sale); 
        }

        [HttpPost, ActionName("Xoa")] 
        [ValidateAntiForgeryToken]
        public ActionResult XoaConfirmed(int id)
        {
            var saleToDelete = db.tb_Sale.Find(id);

            if (saleToDelete != null)
            {
                db.tb_Sale.Remove(saleToDelete);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return HttpNotFound();
        }

        public ActionResult ChiTiet(int id)
        {

            var sale = db.tb_Sale.Find(id);
            if (sale == null)
            {
                return HttpNotFound();
            }
            return View(sale);
        }
    }
}