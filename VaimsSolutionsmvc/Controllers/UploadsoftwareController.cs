using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class UploadsoftwareController : Controller
    {
        DatabaseContext db=new DatabaseContext();
        public ActionResult Index()
        {
            Uploadsoftware us = new Uploadsoftware();
            us.productlist = db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult Save(Uploadsoftware model)
        {
            int ins = 0;
            Class1 cc = new Class1();
            string srno = "";
            db.uploadsoftware.Add(model);
            db.SaveChanges();
            ins = model.id;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult fileSave(HttpPostedFileBase file, int pid)
        {
            // try
            //  {
            // string FileName = Path.GetFileName(file.FileName);
            int lid = 0;
            if (file != null)
            {
                string newfilename = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(file.FileName);
                string Extension = Path.GetExtension(file.FileName);
                file.SaveAs(Path.Combine(Server.MapPath("~/uploads/"), newfilename));

                Uploadsoftware pd = db.uploadsoftware.FirstOrDefault(a => a.id == pid);
                pd.file = newfilename;
                db.SaveChanges();
                lid = 1;
            }
            //  }
            //  catch { }
            return Json(lid, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult List()
        {
            string sql = "select uploadsoftware.id,uploadsoftware.productid,uploadsoftware.file,uploadsoftware.version,uploadsoftware.os,product.name from uploadsoftware,product where product.id=uploadsoftware.productid";
            var rs = db.Database.SqlQuery<uploadsoftwarelist>(sql).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult Delete(int id)
        {
            int result = 0;
            try
            {
                Uploadsoftware ex = db.uploadsoftware.Find(id);
                db.uploadsoftware.Remove(ex);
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
public class uploadsoftwarelist
{
    public int id { get; set; }
    public string file { get; set; }
    public int productid { get; set; }
    public string version { get; set; }
    public string os { get; set; }
    public string name { get; set; }
}