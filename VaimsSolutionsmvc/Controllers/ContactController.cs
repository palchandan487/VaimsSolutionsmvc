using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ContactController : Controller
    {
        // GET: Contact
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
            var rs = (dynamic)null;
            try
            {
                string ip = "148.72.215.30";
                string database = "vaimssolutions";
                string username = "vaimssolutions";
                string password = "ib^7h2J52";
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    rs = db.contact.ToList().OrderByDescending(a => a.id);
                }
            }
            catch { }
                return View(rs);
        }
        public ActionResult Delete(int id)
        {
            try
            {
                string ip = "148.72.215.30";
                string database = "vaimssolutions";
                string username = "vaimssolutions";
                string password = "ib^7h2J52";
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    Contact cu = db.contact.Find(id);
                    db.contact.Remove(cu);
                    db.SaveChanges();
                }
            }
            catch { }
            return RedirectToAction("Index", "Contact");
        }
    }
}