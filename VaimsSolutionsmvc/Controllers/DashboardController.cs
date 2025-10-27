using VaimsSolutionsmvc.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace VaimsSolutionsmvc.Controllers
{
    public class DashboardController : Controller
    {
        // GET: Dashboard
        DatabaseContext db = new DatabaseContext();
        public ActionResult Index()
        {
          
            string sql2 = "SELECT count(*) from ticketraise where convert(created_date,date)<='" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "' and status='Open' ";
            var vs2 = db.Database.SqlQuery<int>(sql2).Sum();
            ViewBag.todayticket = vs2;
            string sql1 = "SELECT count(*) from duedate,clientproduct where duedate.clientid=clientproduct.clientid and duedate.productid=clientproduct.productid and month(duedate.startdate)='" + DateTime.Now.Month + "' and year(duedate.startdate)='" + DateTime.Now.Year + "' and clientproduct.clientstatus='Active' ";
            var vs1 = db.Database.SqlQuery<int>(sql1).Sum();
            ViewBag.monthexpirycount = vs1;
            string sql = "SELECT count(*) from clientproduct where convert(expirydate,date)<='" + DateTime.Today.AddMonths(1).ToString("yyyy/MM/dd") + "'  ";
            var vs = db.Database.SqlQuery<int>(sql).Sum();
            ViewBag.expirycount= vs;
            string sql3 = "SELECT count(*) from issue where convert(created_date,date)<='" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "'  ";
            var vs3 = db.Database.SqlQuery<int>(sql3).Sum();
            ViewBag.todayissue = vs3;
            var vol = db.clientregistration.Count();
            ViewBag.totalclient = vol;
            var prod = db.product.Count();
            ViewBag.totalproduct = prod;
            
            try
            {
                string ip = "148.72.215.30";
                string database = "vaimssolutions";
                string username = "vaimssolutions";
                string password = "ib^7h2J52";
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    string sql4 = "select count(*) from contact where convert(created_date,date)='" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "'";
                    var vs4 = db.Database.SqlQuery<int>(sql4).Sum();
                    ViewBag.todayquery = vs4;
                }
            }
            catch { }

            return View();
        }
        [Authorize]
        public ActionResult Expiry()
        {
            return View();
        }
        [Authorize]
        public JsonResult getdata()
        {
            string sql = "SELECT clientregistration.name as clientname,product.name as productname,clientproduct.expirydate as expirydate FROM clientregistration,clientproduct,product where convert(clientproduct.expirydate,date)<='" + DateTime.Today.AddMonths(1).ToString("yyyy/MM/dd") + "' and clientproduct.clientid=clientregistration.id and clientproduct.productid=product.id;";
            var vs = db.Database.SqlQuery<ReportExpiry>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        public JsonResult getdata1()
        {
            string sql = "SELECT duedate.clientid,(select name from clientregistration where duedate.clientid=clientregistration.id) as clientname,duedate.productid,(select name from product where product.id=duedate.productid) as productname,duedate.frequency,duedate.startdate,duedate.amount FROM duedate,clientproduct where duedate.clientid=clientproduct.clientid and clientstatus='Active' and  month(duedate.startdate)='" + DateTime.Now.Month + "' and year(duedate.startdate)='" + DateTime.Now.Year + "' ";
            var vs = db.Database.SqlQuery<MonthExpiry>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult MonthExpiry()
        {
            return View();
        }
        [Authorize]
        public JsonResult getmonthexpiry()
        {
            string sql = "SELECT duedate.clientid,(select name from clientregistration where duedate.clientid=clientregistration.id) as clientname,duedate.productid,(select name from product where product.id=duedate.productid) as productname,duedate.frequency,duedate.startdate,duedate.amount FROM duedate,clientproduct where duedate.clientid=clientproduct.clientid and clientproduct.productid=duedate.productid and month(duedate.startdate)='" + DateTime.Now.Month+"' and year(duedate.startdate)='"+DateTime.Now.Year+ "' and clientproduct.clientstatus='Active' ";
            var vs = db.Database.SqlQuery<MonthExpiry>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult TodayQuery()
        {
            return View();
        }
        [Authorize]
        public JsonResult getdata2()
        {
            var vs = (dynamic)null;
            try
            {
                string ip = "148.72.215.30";
                string database = "vaimssolutions";
                string username = "vaimssolutions";
                string password = "ib^7h2J52";
                string constring = "Server=" + ip + ";Database=" + database + ";Uid=" + username + ";Pwd='" + password + "';Allow User Variables=true;";
                using (DatabaseContext db = new DatabaseContext(constring))
                {
                    string sql = "select * from contact where convert(created_date,date)='" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "'";
                    vs = db.Database.SqlQuery<Contact>(sql).ToList();
                }
            }
            catch { }
            
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult Ticket()
        {
            return View();
        }
        [Authorize]
        public JsonResult ticketraiseddata()
        {
            string sql = "select ticketraise.id,ticketraise.ticketno,clientregistration.name as clientid,product.name as productid,ticketraise.remarks,ticketraise.problem,ticketraise.status,ticketraise.created_date,ticketraise.photo,ticketraise.reason,staff.name as staff FROM product,clientregistration,ticketraise,staff where ticketraise.clientid=clientregistration.id and ticketraise.productid=product.id and ticketraise.staff=staff.id and convert(ticketraise.created_date,date)<='" + DateTime.Today.Date.ToString("yyyy/MM/dd") + "' and ticketraise.status='Open' ";
            var vs = db.Database.SqlQuery<ReportTicketRaise>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
    }
}
public class count
{
    public int countid { get; set; }
}
public class MonthExpiry
{
    public int clientid { get; set; }
    public string clientname { get; set; }
    public int productid { get; set; }
    public string productname { get; set; }
    public string frequency { get; set; }
    public DateTime startdate { get; set; }
    public int amount { get; set; }
}