using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ReportClientController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            ReportClient us = new ReportClient();
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult getdata()
        {
            //  string sql = "SELECT distinct(clientregistration.id),clientregistration.name,clientregistration.address,clientregistration.city,clientregistration.state,clientregistration.pincode,clientregistration.phoneno,clientregistration.whatsappno,clientregistration.gstno,clientregistration.panno,(select package.name from package where package.id=clientregistration.packagename) as package,clientregistration.startdate as packagestartdate,clientregistration.issuedate as packageissuedate,clientproduct.startdate as servicestartdate,clientproduct.issuedate as serviceissuedate,clientproduct.expirydate as serviceexpirydate FROM clientproduct,clientregistration group by clientregistration.id";
            var rs = (from s in db.clientregistration
                      join t in db.clientservice on s.id equals t.clientid
                      join m in db.product on new { t.productid } equals new { productid = m.id } into ps from m in ps.DefaultIfEmpty()
                      //join p in db.package on s.packagename equals p.id into pk from p in pk.DefaultIfEmpty()
                      select new { s.id,s.name, s.address, s.city, s.state,s.pincode, s.gstno, s.phoneno,s.whatsappno,s.email,s.panno,servicestartdate= t.startdate,serviceissuedate= t.issuedate,serviceexpirydate= t.expirydate, t.activeuser, t.clientstatus, productname = m.name }).ToList().OrderBy(a=>a.id);
           // var vs = db.Database.SqlQuery<ReportClient>(sql).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult searchdata(int? clientid, DateTime? fromdate, DateTime? todate)
        {
            var rs = (from s in db.clientregistration
                      join t in db.clientservice on s.id equals t.clientid
                      join m in db.product on new { t.productid } equals new { productid = m.id } into ps
                      from m in ps.DefaultIfEmpty()
                    //  join p in db.package on s.packagename equals p.id into pk from p in pk.DefaultIfEmpty()
                      select new { s.id, s.name, s.address, s.city, s.state, s.pincode, s.gstno, s.phoneno, s.whatsappno,s.email, s.panno, servicestartdate = t.startdate, serviceissuedate = t.issuedate, serviceexpirydate = t.expirydate, t.activeuser, t.clientstatus, productname = m.name}).OrderBy(a => a.id).ToList();

            if (clientid>0)
            {
                rs = rs.Where(a => a.id == clientid).ToList();
            }
            if (fromdate != null && todate != null)
            {
                DateTime dt = Convert.ToDateTime(fromdate);
                DateTime dt1 = Convert.ToDateTime(todate);
                rs = rs.Where(a => DbFunctions.TruncateTime(a.serviceissuedate) >= DbFunctions.TruncateTime(dt) && DbFunctions.TruncateTime(a.serviceissuedate) <= DbFunctions.TruncateTime(dt1)).ToList();
            }
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
    }
}