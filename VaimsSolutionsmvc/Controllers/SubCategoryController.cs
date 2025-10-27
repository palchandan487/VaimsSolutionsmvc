using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class SubCategoryController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
            SubCategory us = new SubCategory();
            us.categorylist = db.productcategory.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        public JsonResult Save(SubCategory model)
        {
            int ins = 0;
            var dup = db.subcategory.FirstOrDefault(a => a.subcategoryname == model.subcategoryname);
            if (dup == null)
            {
                db.subcategory.Add(model);
                db.SaveChanges();
                ins = 1;
            }
            else
            {
                ins = -1;
            }
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult Edit(int id)
        {
            
            SubCategory us = new SubCategory();
           us = db.subcategory.FirstOrDefault(a => a.id == id);
            us.categorylist = db.productcategory.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public ActionResult Update(SubCategory model)
        {
            SubCategory us = db.subcategory.FirstOrDefault(a => a.id == model.id);
            us.categoryid = model.categoryid;
            us.subcategoryname = model.subcategoryname;
            db.SaveChanges();
            return RedirectToAction("Index", "Subcategory");
        }
        [Authorize]
        public JsonResult List()
        {
            var sql = "SELECT subcategory.id,productcategory.name as categoryid,subcategory.subcategoryname FROM subcategory,productcategory where subcategory.categoryid=productcategory.id;";
            var rs = db.Database.SqlQuery<SubCategory>(sql).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult Delete(int id)
        {
            int result = 0;
            try
            {
                SubCategory ex = db.subcategory.Find(id);
                db.subcategory.Remove(ex);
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