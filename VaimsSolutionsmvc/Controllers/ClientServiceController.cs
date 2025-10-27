using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ClientServiceController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            ClientService us = new ClientService();
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.clientid.ToString() + "-" + c.name }).Distinct();
            us.productlist = db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            us.packagelist = db.package.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult Save(List<ClientService> model)
        {

            var ins = 0;
            foreach (var t in model)
            {
                if (t != null)
                {
                    ClientService pa = new ClientService();
                    //var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
                    var rs = db.clientservice.FirstOrDefault(a => a.clientid == t.clientid && a.productid == t.productid);
                    if (rs == null)
                    {
                        pa.clientid = t.clientid;
                        pa.productid = t.productid;
                        pa.startdate = t.startdate;
                        pa.issuedate = t.issuedate;
                        pa.expirydate = t.expirydate;
                        pa.activeuser = t.activeuser;
                        pa.clientaccess = t.clientaccess;
                        pa.frequency = t.frequency;
                        pa.amt = t.amt;
                        pa.packageid = t.packageid;
                        pa.clientstatus ="Active";
                        db.clientservice.Add(pa);
                        db.SaveChanges();

                        if (t.frequency == "Yearly")
                        {
                            duedate dd = new duedate();
                            dd.clientid = t.clientid;
                            dd.frequency = t.frequency;
                            dd.productid = t.productid;
                            dd.startdate = t.issuedate;
                            dd.amount = t.amt;
                            db.duedate.Add(dd);
                            db.SaveChanges();
                        }
                       else if (t.frequency == "Monthly")
                        {
                            int b = 12;
                            for (int i = 1; i <= b; i++)
                            {
                                duedate dd = new duedate();
                                dd.clientid = t.clientid;
                                dd.frequency = t.frequency;
                                dd.productid = t.productid;
                                dd.startdate = t.issuedate;
                                dd.amount = t.amt;
                                t.issuedate = t.issuedate.Value.AddMonths(1);
                                db.duedate.Add(dd);
                                db.SaveChanges();
                            }
                        }
                      else if (t.frequency == "Quarterly")
                        {
                            int b = 4;
                            for (int i = 1; i <= b; i++)
                            {
                                duedate dd = new duedate();
                                dd.clientid = t.clientid;
                                dd.frequency = t.frequency;
                                dd.productid = t.productid;
                                dd.startdate = t.issuedate;
                                dd.amount = t.amt;
                                t.issuedate = t.issuedate.Value.AddMonths(3);
                                db.duedate.Add(dd);
                                db.SaveChanges();
                            }
                        }
                        else if (t.frequency == "One Time")
                        {
                            duedate dd = new duedate();
                            dd.clientid = t.clientid;
                            dd.frequency = t.frequency;
                            dd.productid = t.productid;
                            dd.startdate = t.issuedate;
                            dd.amount = t.amt;
                            db.duedate.Add(dd);
                            db.SaveChanges();
                        }
                    }
                    ins = 1;
                }
            }
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult get(int id)
        {
            string sql = "select clientproduct.id,clientproduct.startdate,clientproduct.issuedate,clientproduct.expirydate,package.name as packagename,clientproduct.activeuser,clientproduct.clientaccess,clientregistration.name as clientname,product.name as productname,clientproduct.frequency,clientproduct.amt from clientregistration,clientproduct,product,package where clientproduct.clientid=clientregistration.id and product.id=clientproduct.productid and clientproduct.packageid=package.id and clientproduct.clientid=" + id;
            var rs = db.Database.SqlQuery<ReportService >(sql).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult List()
        {
            ClientService us = new ClientService();
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.clientid.ToString() + "-" + c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult getclient()
        {
            string sql = "SELECT distinct(clientproduct.id),clientproduct.clientid,product.name,(select name from clientregistration where clientregistration.id=clientproduct.clientid) as clientname,(select name from product where product.id=clientproduct.productid) as productname,clientproduct.startdate,clientproduct.issuedate,clientproduct.expirydate,clientproduct.activeuser,clientproduct.clientaccess,clientproduct.clientstatus,clientproduct.frequency,clientproduct.amt,package.name as packagename FROM clientproduct,product,clientregistration,package where clientproduct.productid=product.id and clientproduct.packageid=package.id";
            var rs = db.Database.SqlQuery<ReportService>(sql).ToList();
            return Json(rs,JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult Edit(int id)
        {
            ClientService us = db.clientservice.FirstOrDefault(a => a.id == id);
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.clientid.ToString() + "-" + c.name }).Distinct();
            us.productlist = db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            us.packagelist = db.package.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult Update(ClientService model)
        {
            int ins = 0;
            ClientService us = db.clientservice.FirstOrDefault(a => a.id == model.id);
            us.clientid = model.clientid;
            us.productid = model.productid;
            us.startdate = model.startdate;
            us.issuedate = model.issuedate;
            us.expirydate = model.expirydate;
            us.created_date = DateTime.Now;
            us.activeuser = model.activeuser;
            us.frequency = model.frequency;
            us.packageid = model.packageid;
            us.amt = model.amt;
            us.clientstatus = model.clientstatus;
            db.SaveChanges();

            db.duedate.RemoveRange(db.duedate.Where(a => a.productid == model.productid && a.clientid == model.clientid ));
            db.SaveChanges();
            if (model.frequency == "Yearly")
            {
               
                duedate dd = new duedate();
                dd.clientid = model.clientid;
                dd.frequency = model.frequency;
                dd.productid = model.productid;
                dd.startdate = model.issuedate;
                dd.amount = model.amt;
                db.duedate.Add(dd);
                db.SaveChanges();
            }
            else if (model.frequency == "Monthly")
            {
                int b = 12;
                for (int i = 1; i <= b; i++)
                {
                    duedate dd = new duedate();
                    dd.clientid = model.clientid;
                    dd.frequency = model.frequency;
                    dd.productid = model.productid;
                    dd.startdate = model.issuedate;
                    dd.amount = model.amt;
                    model.issuedate = model.issuedate.Value.AddMonths(1);
                    db.duedate.Add(dd);
                    db.SaveChanges();
                }
            }
            else if (model.frequency == "Quarterly")
            {
                int b = 4;
                for (int i = 1; i <= b; i++)
                {
                    duedate dd = new duedate();
                    dd.clientid = model.clientid;
                    dd.frequency = model.frequency;
                    dd.productid = model.productid;
                    dd.startdate = model.issuedate;
                    dd.amount = model.amt;
                    model.issuedate = model.issuedate.Value.AddMonths(3);
                    db.duedate.Add(dd);
                    db.SaveChanges();
                }
            }
            else if (model.frequency == "One Time")
            {
                
                duedate dd = new duedate();
                dd.clientid = model.clientid;
                dd.frequency = model.frequency;
                dd.productid = model.productid;
                dd.startdate = model.issuedate;
                dd.amount = model.amt;
                db.duedate.Add(dd);
                db.SaveChanges();
            }
            ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult searchdata(int? clientid)
        {
            string sql = "SELECT distinct(clientproduct.id),clientproduct.clientid,product.name,(select name from clientregistration where clientregistration.id=clientproduct.clientid) as clientname,(select name from product where product.id=clientproduct.productid) as productname,clientproduct.startdate,clientproduct.issuedate,clientproduct.expirydate,clientproduct.activeuser,clientproduct.clientaccess,clientproduct.clientstatus,clientproduct.frequency,clientproduct.amt,package.name as packagename FROM clientproduct,product,clientregistration,package where clientproduct.productid=product.id and product.id=package.productid";
            string condition = "";

            if (clientid > 0)
            {
                condition += " and clientproduct.clientid='" + clientid + "'";
            }
            
            var rs = db.Database.SqlQuery<ReportService>(sql + condition).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
    }
}

