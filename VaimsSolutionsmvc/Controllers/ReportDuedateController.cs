using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ReportDuedateController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        // GET: ReportDuedate
        public ActionResult Index()
        {
            duedate dd = new duedate();
            dd.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            dd.productlist = db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(dd);
        }
        [Authorize]
        public JsonResult getdata()
        {
             string sql = "select duedate.date,duedate.id,clientregistration.name as clientname,duedate.frequency,product.name as productname,duedate.startdate,duedate.amount,clientproduct.clientstatus from duedate,clientregistration,product,clientproduct where  duedate.clientid=clientregistration.id and product.id=duedate.productid and duedate.clientid=clientproduct.clientid and duedate.productid=clientproduct.productid ";

            var vs = db.Database.SqlQuery<Reportduedate>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult searchdata(int? clientid,int? productid,DateTime? month)
        {
            string sql = "select duedate.date,duedate.id,clientregistration.name as clientname,duedate.frequency,product.name as productname,duedate.startdate,duedate.amount,clientproduct.clientstatus from duedate,clientregistration,product,clientproduct where duedate.clientid=clientregistration.id and product.id=duedate.productid and duedate.clientid=clientproduct.clientid and duedate.productid=clientproduct.productid ";
            string condition = "";
            if (clientid != null)
            {
                condition += " and duedate.clientid='" + clientid + "'";
            }
            if (productid != null)
            {
                condition += " and duedate.productid='" + productid + "'";
            }
            if (month != null)
            {
                condition += " and month(duedate.startdate)='" + Convert.ToDateTime(month).Month + "' and year(duedate.startdate)<='" + Convert.ToDateTime(month).Year + "'";
            }
            var rs = db.Database.SqlQuery<Reportduedate>(sql + condition).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult getpaiddata(int id)
        {
            duedate us = db.duedate.FirstOrDefault(a => a.id == id);
            return Json(us, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult Savepayment(duedate model)
        {

            var ins = 0;
            if (model != null)
            {
                var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;

                duedate dd = db.duedate.FirstOrDefault(a => a.id == model.id);
                dd.userid = uid;
                dd.remarks = model.remarks;
                dd.date = model.date;
                db.SaveChanges();
                ins = 1;
            }

            return Json(ins, JsonRequestBehavior.AllowGet);
        }
    }
}
public class Reportduedate
{
    public int id { get; set; }
    public string clientname { get; set; }
    public string frequency { get; set; }
    public string productname { get; set; }
    public int? amount { get; set; }
    public DateTime? startdate { get; set; }
    public DateTime? renewdate { get; set; }
    public DateTime? date { get; set; }
    public string clientstatus { get; set; }
}