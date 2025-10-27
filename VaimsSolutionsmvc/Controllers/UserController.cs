using VaimsSolutionsmvc.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace VaimsSolutionsmvc.Controllers
{
    public class UserController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Login(string username,string password)
        {
            var ms = db.user.FirstOrDefault(a => a.username == username && a.password == password);
            if (ms != null)
            {
                FormsAuthentication.SetAuthCookie(ms.username, false);
                return RedirectToAction("Index", "Dashboard");
            }
            return RedirectToAction("Index", "User");
        }
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            this.Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            this.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            this.Response.Cache.SetNoStore();
            return RedirectToAction("Index", "User");
        }
    }
}