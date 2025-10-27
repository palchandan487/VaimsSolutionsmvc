using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ProductController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            Product us = new Product();
            us.categorylist = db.productcategory.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            us.subcategorylist = db.subcategory.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.subcategoryname }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult Save(Product model)
        {
            int ins = 0;
            var rs = db.product.FirstOrDefault(a => a.name == model.name);
            if (rs == null)
            {
                db.product.Add(model);
                db.SaveChanges();
                ins = 1;
            }
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult list()
        {
            var sql = "SELECT product.id,product.name,productcategory.name as category,product.description,product.monthlyamt,product.yearlyamt,product.created_date,subcategory.subcategoryname as subcategory FROM product,productcategory,subcategory where product.subcategory=subcategory.id and product.category=productcategory.id;";
            var us = db.Database.SqlQuery<Product>(sql).ToList();
            return View(us);
        }
        [Authorize]
        public ActionResult Delete(int id)
        {
            Product cu = db.product.Find(id);
            db.product.Remove(cu);
            db.SaveChanges();
            return RedirectToAction("List", "Product");
        }
        [Authorize]
        public ActionResult Edit(int id)
        {
            Product us = new Product();
            us = db.product.FirstOrDefault(a => a.id == id);
            us.subcategorylist = db.subcategory.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.subcategoryname }).Distinct();
            us.categorylist = db.productcategory.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult Update(Product model)
        {
            int ins = 0;
            Product us = db.product.FirstOrDefault(a => a.id == model.id);
            us.name = model.name;
            us.category = model.category;
            us.subcategory = model.subcategory;
            us.description = model.description;
            us.monthlyamt = model.monthlyamt;
            us.yearlyamt = model.yearlyamt;
            us.created_date = DateTime.Now;
            db.SaveChanges();
            ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        public JsonResult subcategoryget(string category)
        {

            string sql2 = "SELECT id,subcategoryname FROM subcategory where categoryid='" + category + "' ";

            var rs1 = db.Database.SqlQuery<filter>(sql2).ToList();

            return Json(rs1, JsonRequestBehavior.AllowGet);

        }
    }
}
public class filter
{
    public int id { get; set; }
    public string subcategoryname { get; set; }
}