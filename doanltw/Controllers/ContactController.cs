using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using doanltw.Models;
using doanltw.Models.HOA;

namespace doanltw.Controllers
{
    public class ContactController : Controller
    {
       HoaDb_newEntities db = new HoaDb_newEntities();
        // GET: Contact 
        public ActionResult Index()
        {
            
            var contacts = db.tb_Contact.OrderByDescending(m=> m.CreatedDate).ToList();
            return View(contacts); 
        }
      
        public ActionResult ChiTiet(int id)
        {
            var contact = db.tb_Contact.Find(id);
            if (contact != null)
            {
                contact.IsRead = true;
                db.SaveChanges();
                return View(contact);
            }
            return HttpNotFound();
        }
        [HttpGet]
        public ActionResult Xoa(int id)
        {
            var contact = db.tb_Contact.Find(id);
            if (contact == null)
            {
                return HttpNotFound();
            }
            return View(contact); 
        }

        [HttpPost, ActionName("Xoa")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var contactToDelete = db.tb_Contact.Find(id);
            if (contactToDelete != null)
            {
                db.tb_Contact.Remove(contactToDelete);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return HttpNotFound();
        }
    }
}