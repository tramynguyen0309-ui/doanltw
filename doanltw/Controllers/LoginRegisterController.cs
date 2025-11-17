using doanltw.Models;
using doanltw.Models.HOA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace doanltw.Controllers
{
    public class LoginRegisterController : Controller
    {
        HoaDb_newEntities db = new HoaDb_newEntities();
        // GET: LoginRegister
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(tb_AdminUser model)
        {
            var userRecord = db.tb_AdminUser
                .Where(s => s.Username == model.Username && s.PasswordHash == model.PasswordHash)
                .FirstOrDefault();

            if (userRecord == null)
            {
               
                ViewBag.Error = "Tên đăng nhập hoặc Mật khẩu không đúng.";
                return View("Index", model); 
            }
            FormsAuthentication.SetAuthCookie(userRecord.Username, false);
            Session["AdminID"] = userRecord.AdminId;
            Session["Username"] = userRecord.Username;
            Session["RoleUser"] = userRecord.Role;

            if (userRecord.Role != null && userRecord.Role.ToLower() == "admin")
            {
                return RedirectToAction("Index", "Product"); 
            }
            else
            {
                return RedirectToAction("Menu", "Product"); 
            }
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(tb_AdminUser model)
        {
         
            if (ModelState.IsValid)
            {
                var checkUser = db.tb_AdminUser.Any(s => s.Username == model.Username);
                if (checkUser)
                {
                    ViewBag.ErrorRegister = "Tên đăng nhập đã tồn tại.";
                    return View(model);
                }
                model.Role = model.Role ?? "user"; 
                model.AdminUses = model.AdminUses ?? 0; 

                db.tb_AdminUser.Add(model);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            return View(model);
        }
        public ActionResult Logout()
        {   
            Session.Clear();
            return RedirectToAction("Index", "LoginRegister");
        }
    }
}