using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ProductCategoryController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            return View();
        }
        [Authorize]
        public JsonResult Save(ProductCategory model)
        {
            int ins = 0;
            var rs = db.productcategory.FirstOrDefault(a => a.name == model.name);
            if (rs == null)
            {
                db.productcategory.Add(model);
                db.SaveChanges();
                ins = 1;
            }
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult Edit(int id)
        {
            ProductCategory us = db.productcategory.FirstOrDefault(a => a.id == id);
            return View(us);
        }
        [Authorize]
        public ActionResult Update(ProductCategory model)
        {
            ProductCategory us = db.productcategory.FirstOrDefault(a => a.id == model.id);
            us.name = model.name;
            us.created_date = DateTime.Now;
            db.SaveChanges();
            return RedirectToAction("Index", "ProductCategory");
        }
        [Authorize]
        public JsonResult List()
        {
            var rs = db.productcategory.ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult Delete(int id)
        {
            int result = 0;
            try
            {
                ProductCategory ex = db.productcategory.Find(id);
                db.productcategory.Remove(ex);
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