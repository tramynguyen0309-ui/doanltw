using doanltw.Models;
using doanltw.Models.HOA;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace doanltw.Controllers
{
    public class AdminUserController : Controller
    {
        HoaDb_newEntities db = new HoaDb_newEntities();
        // GET: AdminUser
        public ActionResult Index()
        {
            return View(db.tb_AdminUser.ToList());
        }
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Username,PasswordHash,AdminUses,Role")] tb_AdminUser adminUser)
        {
            if (ModelState.IsValid)
            {
                db.tb_AdminUser.Add(adminUser);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(adminUser);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {

                return HttpNotFound();

            }
            tb_AdminUser adminUser = db.tb_AdminUser.Find(id);
            if (adminUser == null)
            {
                return HttpNotFound();
            }
            return View(adminUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "AdminId,Username,AdminUses,Role")] tb_AdminUser adminUser)
        {
            if (ModelState.IsValid)
            {
                db.Entry(adminUser).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(adminUser);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();

            }
            tb_AdminUser adminUser = db.tb_AdminUser.Find(id);
            if (adminUser == null)
            {
                return HttpNotFound();
            }
            return View(adminUser);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            tb_AdminUser adminUser = db.tb_AdminUser.Find(id);
            db.tb_AdminUser.Remove(adminUser);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            tb_AdminUser adminUser = db.tb_AdminUser.Find(id);
            if (adminUser == null)
            {
                return HttpNotFound();
            }
            return View(adminUser);
        }
    }
}