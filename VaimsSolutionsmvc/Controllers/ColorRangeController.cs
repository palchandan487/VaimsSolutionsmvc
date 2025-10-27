using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ColorRangeController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            return View();
        }
        [Authorize]
        public JsonResult Save(ColorRange model)
        {
            int ins = 0;
            //var rs = db.emailsetting.FirstOrDefault(a => a.dayfrom>=model.dayfrom && a.dayto<=model.dayto);
            String sql = "select *from colorrange where (" + model.dayfrom + "  between dayfrom and dayto) or (" + model.dayto + " between dayfrom and dayto) ";
            Class1 cc = new Class1();
            string check = cc.datareader(sql);
            if (check=="")
            {
                db.colorrange.Add(model);
                db.SaveChanges();
                ins = 1;
            }
            return Json(ins, JsonRequestBehavior.AllowGet); 
        }
        [Authorize]
        public ActionResult Edit(int id)
        {
            ColorRange us = db.colorrange.FirstOrDefault(a => a.id == id);
            return View(us);
        }
        [Authorize]
        public ActionResult Update(ColorRange model)
        {
            ColorRange us = db.colorrange.FirstOrDefault(a => a.id == model.id);
            us.colorcode = model.colorcode;
            db.SaveChanges();
            return RedirectToAction("Index", "ColorRange");
        }
        [Authorize]
        public JsonResult List()
        {
            var rs = db.colorrange.ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult Delete(int id)
        {
            int result = 0;
            try
            {
                ColorRange ex = db.colorrange.Find(id);
                db.colorrange.Remove(ex);
                db.SaveChanges();
                result = 1;
            }
            catch
            {
                result = -1;
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}