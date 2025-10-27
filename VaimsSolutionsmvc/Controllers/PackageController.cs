using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class PackageController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            Package cc = new Package();
            cc.productlist= db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(cc);
        }
        [Authorize]
        public JsonResult Save(Package model)
        {
            int ins = 0;
            var rs = db.package.FirstOrDefault(a => a.name == model.name);
            if (rs == null)
            {
                db.package.Add(model);
                db.SaveChanges();
                ins = 1;
            }
            return Json(ins, JsonRequestBehavior.AllowGet); 
        }
        [Authorize]
        public ActionResult Edit(int id)
        {
            Package us = db.package.FirstOrDefault(a => a.id == id);
            us.productlist = db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public ActionResult Update(Package model)
        {
            Package us = db.package.FirstOrDefault(a => a.id == model.id);
            us.name = model.name;
            us.price = model.price;
            us.frequency = model.frequency;
            us.activeuser = model.activeuser;
            us.clientaccess = model.clientaccess;
            us.productid = model.productid;
            us.created_date = DateTime.Now;
            db.SaveChanges();
            return RedirectToAction("Index", "Package");
        }
        [Authorize]
        public JsonResult List()
        {
            string sql = "SELECT package.id,package.name,package.price,product.name as productname FROM package,product where package.productid=product.id";
            var rs = db.Database.SqlQuery<ReportPackage>(sql).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult Delete(int id)
        {
            int result = 0;
            try
            {
                Package ex = db.package.Find(id);
                db.package.Remove(ex);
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
public class ReportPackage
{
    public int id { get; set; }
    public string productname { get; set; }
    public string name { get; set; }
    public string price { get; set; }
    
}