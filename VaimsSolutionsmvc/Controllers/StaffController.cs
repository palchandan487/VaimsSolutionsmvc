using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class StaffController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        // GET: Staff
        public ActionResult Index()
        {
            Staff us = new Staff();
            us.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            return View(us);
        }
        [Authorize]
        [HttpGet]
        public ActionResult list()
        {
            ViewBag.name = db.staff.ToList();
         
            return View();
        }
        [Authorize]
        public JsonResult Save(Staff model)
        {
            int ins = 0;
            model.status = "Active";
            db.staff.Add(model);
            db.SaveChanges();
            ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult Edit(int id)
        {
            Staff us = db.staff.FirstOrDefault(a => a.id == id);
            us.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            return View(us);
        }
        public JsonResult Update(Staff model)
        {
            int ins = 0;
            Staff us = db.staff.FirstOrDefault(a => a.id == model.id);
            us.name = model.name;
            us.address = model.address;
            us.state = model.state;
            us.city = model.city;
            us.pincode = model.pincode;
            us.mobile = model.mobile;
            us.email = model.email;
            us.status = model.status;
            db.SaveChanges();
            ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
    }
}