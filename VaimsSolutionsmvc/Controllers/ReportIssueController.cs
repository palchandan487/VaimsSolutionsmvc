using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ReportIssueController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
            return View();
        }
        [Authorize]
        public JsonResult getdata()
        {
            string sql = "SELECT issue.id,issue.clientid,name,address,state,phoneno,whatsappno,issue,file,issue.created_date from clientregistration,issue where clientregistration.clientid=issue.vaofficeid  order by issue.id desc";
            var vs = db.Database.SqlQuery<ReportIssue>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult searchdata(DateTime? fromdate, DateTime? todate)
        {
            string sql = "SELECT issue.id,issue.clientid,name,address,state,phoneno,whatsappno,issue,file,issue.created_date from clientregistration,issue where clientregistration.clientid=issue.vaofficeid ";
            string condition = "";

            if (fromdate != null && todate != null)
            {
                condition += " and convert(issue.date,date)>='" + Convert.ToDateTime(fromdate).ToString("yyyy/MM/dd") + "' and convert(issue.date,date)<='" + Convert.ToDateTime(todate).ToString("yyyy/MM/dd") + "'";
            }
            var rs = db.Database.SqlQuery<ReportIssue>(sql + condition + " order by issue.id desc").ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
    }
}