using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ReportExpiryController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            ReportExpiry us = new ReportExpiry();
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult getdata()
        {
            string sql = "SELECT distinct(clientproduct.id),clientproduct.created_date,(select name from clientregistration where clientregistration.id=clientproduct.clientid) as clientname,(select name from product where product.id=clientproduct.productid) as productname,clientproduct.startdate,clientproduct.issuedate,clientproduct.expirydate,clientproduct.activeuser,clientproduct.amt,clientproduct.frequency,datediff(clientproduct.expirydate,sysdate()) as daydiff,(select colorcode from colorrange where datediff(clientproduct.expirydate,sysdate()) between dayfrom and dayto limit 1) as colorcode FROM clientproduct,product,clientregistration where clientproduct.id>0 order by datediff(clientproduct.expirydate,sysdate())";
            //var rs = (from s in db.clientregistration
            //          join t in db.clientservice on s.id equals t.clientid into st from t in st.DefaultIfEmpty()
            //          join m in db.product on new { t.productid } equals new {productid=m.id} into ps from m in ps.DefaultIfEmpty()
            //          select new {s.name,productname=m.name,t.startdate,t.issuedate,t.expirydate,t.activeuser }).ToList();
            var vs = db.Database.SqlQuery<ReportExpiry>(sql);
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult searchdata(int? clientid, DateTime? fromdate, DateTime? todate)
        {
            string sql = "SELECT distinct(clientproduct.id),clientproduct.created_date,(select name from clientregistration where clientregistration.id=clientproduct.clientid) as clientname,(select name from product where product.id=clientproduct.productid) as productname,clientproduct.startdate,clientproduct.issuedate,clientproduct.expirydate,clientproduct.activeuser,clientproduct.amt,clientproduct.frequency,datediff(clientproduct.expirydate,sysdate()) as daydiff,(select colorcode from colorrange where datediff(clientproduct.expirydate,sysdate()) between dayfrom and dayto limit 1) as colorcode FROM clientproduct,product,clientregistration where clientproduct.id>0";
            string condition = "";
            
            if (clientid > 0)
            {
                condition += " and clientproduct.clientid='" + clientid + "'";
            }
            if (fromdate != null && todate != null)
            {
                condition += " and convert(clientproduct.expirydate,date)>='" + Convert.ToDateTime(fromdate).ToString("yyyy/MM/dd") + "' and convert(clientproduct.expirydate,date)<='" + Convert.ToDateTime(todate).ToString("yyyy/MM/dd") + "'";
            }
            var rs = db.Database.SqlQuery<ReportExpiry>(sql + condition + " order by datediff(clientproduct.expirydate,sysdate())").ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
    }
}
