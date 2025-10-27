using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class TicketRaiseController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            TicketRaise us = new TicketRaise();
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.email, Text = c.email }).Distinct();
            us.moblielist = db.clientregistration.Select(c => new SelectListItem { Value = c.phoneno, Text = c.phoneno }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult getcgdata(int id)
        {
            string sql2 = "SELECT product.id,product.name FROM clientproduct,product where clientproduct.productid=product.id and clientid=" + id;
            var rs1 = db.Database.SqlQuery<dropdownproduct>(sql2).ToList();
            return Json(rs1, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult Save(TicketRaise model)
        {
            int ins = 0;
            Class1 cc=new Class1();
            string srno = "";
            

            var rs = db.ticketraise.FirstOrDefault(a=>a.id==model.id);
            if(rs==null)
            {
                string sql = "SELECT upper(LEFT(UUID(), 6)) AS manual_no";
                srno = cc.datareader(sql);
            }
            else
            {
                string sql = "SELECT upper(LEFT(UUID(), 6)) AS manual_no FROM ticketraise WHERE 'manual_no' NOT IN(SELECT ticketno FROM ticketraise)";
                srno = cc.datareader(sql);
            }

            model.ticketno = srno;
            model.status = "Open";
            db.ticketraise.Add(model);
            db.SaveChanges();
            ins = model.id;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult ImageSave(HttpPostedFileBase file, int pid)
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

                TicketRaise pd = db.ticketraise.FirstOrDefault(a => a.id == pid);
                pd.photo = newfilename;
                db.SaveChanges();
                lid = 1;
            }
            //  }
            //  catch { }
            return Json(lid, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        public ActionResult List()
        {
            return View(db.ticketraise.ToList());
        }
        [Authorize]
        public JsonResult statusupdate1(TicketRaise model)
        {
            int ins = 0;
            TicketRaise ls = db.ticketraise.FirstOrDefault(a => a.id == model.id);
            ls.status = model.status;
            ls.reason = model.reason;
            db.SaveChanges();
            ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);

        }
        public JsonResult getdata1()
        {
            string sql = "SELECT ticketraise.id,product.name as productid,clientregistration.name as clientid,ticketraise.ticketno,ticketraise.created_date,ticketraise.photo,ticketraise.problem,ticketraise.remarks,ticketraise.status,ticketraise.reason FROM product,clientregistration,ticketraise where ticketraise.clientid=clientregistration.id and ticketraise.productid=product.id and ticketraise.staff is null";
            var vs = db.Database.SqlQuery<ReportTicketRaise>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult getdata()
        {
            string sql = "SELECT ticketraise.id,product.name as productid,clientregistration.name as clientid,ticketraise.ticketno,ticketraise.created_date,ticketraise.photo,ticketraise.problem,ticketraise.remarks,ticketraise.status,ticketraise.reason,staff.name as staff FROM product,clientregistration,ticketraise,staff where ticketraise.clientid=clientregistration.id and ticketraise.productid=product.id and ticketraise.staff=staff.id";
            var vs = db.Database.SqlQuery<ReportTicketRaise>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        public JsonResult statusupdate(Assignticket model)
        {
            int ins = 0;
            Assignticket us = new Assignticket();
            us.ticketid = model.ticketid;
            us.staff = model.staff;
            us.assigndate = DateTime.Now;
            db.assignticket.Add(us);
            db.SaveChanges();
            TicketRaise vs = db.ticketraise.FirstOrDefault(a => a.id == model.ticketid);
            vs.staff = model.staff;
            db.SaveChanges();
            ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);

        }
        public JsonResult updateticket(TicketRaise model)
        {
            int ins = 0;
            TicketRaise us = db.ticketraise.FirstOrDefault(a => a.id == model.id);
            us.status = model.status;
            us.reason = model.reason;
            db.SaveChanges();
            if (model.status == "Close") {
                Assignticket vs = db.assignticket.FirstOrDefault(a => a.ticketid == model.id);
                vs.closingdate = DateTime.Now;
                db.SaveChanges();
            }
            
            ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        public JsonResult searchdata(string email,string phoneno,string regid)
        {
            string sql = "SELECT clientregistration.name as clientname,clientregistration.phoneno,clientregistration.email,(Select name from product where product.id=clientproduct.productid) as product,clientproduct.clientid,clientproduct.productid FROM product,clientproduct,clientregistration where clientproduct.clientid=clientregistration.id and product.id=clientproduct.productid ";
            string condition = "";

            if (email != "")
            {
                condition += " and clientregistration.email='" + email + "'";
            }
            if (phoneno != "")
            {
                condition += " and clientregistration.phoneno='" + phoneno + "'";
            }
            if (regid != "")
            {
                condition += " and clientregistration.clientid='" + regid + "'";
            }
            var rs = db.Database.SqlQuery<clientdetails>(sql + condition).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        public JsonResult searchdata1(string status, DateTime? fromdate,DateTime? todate)
        {
            string sql = "SELECT ticketraise.id,product.name as productid,clientregistration.name as clientid,ticketraise.ticketno,ticketraise.created_date,ticketraise.photo,ticketraise.problem,ticketraise.remarks,ticketraise.status,ticketraise.reason,staff.name as staff FROM product,clientregistration,ticketraise,staff where ticketraise.clientid=clientregistration.id and ticketraise.productid=product.id and ticketraise.staff=staff.id";
            string condition = "";

            if (status != "")
            {
                condition += " and ticketraise.status='" + status + "'";
            }
            if (fromdate != null && todate != null)
            {
                condition += " and convert(ticketraise.created_date,date)>='" + Convert.ToDateTime(fromdate).ToString("yyyy/MM/dd") + "' and convert(ticketraise.created_date,date)<='" + Convert.ToDateTime(todate).ToString("yyyy/MM/dd") + "'";
            }
            var rs = db.Database.SqlQuery<ReportTicketRaise>(sql + condition).ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Assign()
        {
            Assignticket us = new Assignticket();
            us.stafflist = db.staff.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
    }
}
public class dropdownproduct
{
    public int id { get; set; }

    public string name { get; set; }
}
public class clientdetails{

    public int clientid { get; set; }
    public int productid { get; set; }
    public string clientname { get; set; }
    public string email { get; set; }
    public string phoneno { get; set; }
    public string product { get; set; }
}
