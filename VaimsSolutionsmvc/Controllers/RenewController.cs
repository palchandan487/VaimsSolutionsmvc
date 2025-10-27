using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class RenewController : Controller
    {

        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
            ClientService us = new ClientService();
            us.productlist = db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult clientdata(int? id)
        {
            string sql = "select clientproduct.id,clientproduct.startdate,clientproduct.issuedate,clientproduct.expirydate,clientproduct.activeuser,clientregistration.name as clientname,product.name as productname,clientproduct.frequency,clientproduct.amt,clientproduct.clientid,clientproduct.productid from clientregistration,clientproduct,product where clientproduct.clientid=clientregistration.id and product.id=clientproduct.productid and clientproduct.productid=" + id + " ";
            var rs = db.Database.SqlQuery<ReportService>(sql).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult get(int? clientid, int? productid)
        {
            ClientService ms = db.clientservice.FirstOrDefault(a => a.clientid == clientid && a.productid == productid);
            var us = (from s in db.clientservice.Where(a => a.clientid == clientid&&a.productid==productid) select new { s.startdate, s.issuedate,s.expirydate,s.activeuser,s.amt,s.frequency }).Distinct().ToList();
            
            return Json(ms, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Save(ClientService model)
        {
            int ins = 0;
            ClientService us = db.clientservice.FirstOrDefault(a => a.productid == model.productid&&a.clientid==model.clientid);
            us.clientid = model.clientid;
            us.productid = model.productid;
            us.issuedate = model.issuedate;
            us.expirydate = model.expirydate;
            us.activeuser = model.activeuser;
            us.amt = model.amt;
            us.frequency = model.frequency;
            db.SaveChanges();

            if (model.frequency == "Yearly")
            {
                var rs = db.duedate.FirstOrDefault(a => a.clientid == model.clientid && a.productid == model.productid && a.startdate.Value.Month == model.issuedate.Value.Month && a.startdate.Value.Year == model.issuedate.Value.Year);
                if (rs == null)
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
            }
            else if (model.frequency == "Monthly")
            {
                
                    int b = 12;
                    for (int i = 1; i < b; i++)
                    {
                    var rs = db.duedate.FirstOrDefault(a => a.clientid == model.clientid && a.productid == model.productid && a.startdate.Value.Month == model.issuedate.Value.Month && a.startdate.Value.Year == model.issuedate.Value.Year);
                    if (rs == null)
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
            }
            else if (model.frequency == "Quarterly")
            {
                
                    int b = 4;
                    for (int i = 1; i <= b; i++)
                    {
                    var rs = db.duedate.FirstOrDefault(a => a.clientid == model.clientid && a.productid == model.productid && a.startdate.Value.Month == model.issuedate.Value.Month && a.startdate.Value.Year == model.issuedate.Value.Year);
                    if (rs == null)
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
            }
            else
            {
                var rs = db.duedate.FirstOrDefault(a => a.clientid == model.clientid && a.productid == model.productid && a.startdate.Value.Month == model.issuedate.Value.Month && a.startdate.Value.Year == model.issuedate.Value.Year);
                if (rs == null)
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
            }
                ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
    }
}
public class clientid
{
    public int id { get; set; }
    public string name { get; set; }
}