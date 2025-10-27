using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ReportInvoiceController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        // GET: ReportInvoice
        public ActionResult Index()
        {
            ReportInvoice ri = new ReportInvoice();
            //ri.invnolist = db.invoice.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.invno.ToString() }).Distinct();
            return View(ri);
        }
        [Authorize]
        public JsonResult getdata()
        {
            string sql = "SELECT distinct(invoice.id),invoice.clientid,invoice_details.productid,(select name from clientregistration where clientregistration.id=invoice.clientid) as clientname,(select name from product where product.id=invoice_details.productid) as productname,invoice.invoicamount,invoice.invno,invoice.date,invoice_details.frequency FROM invoice,invoice_details,product,clientregistration where invoice.id>0 order by invoice.id desc";
            //var rs = (from s in db.clientregistration
            //          join t in db.clientservice on s.id equals t.clientid into st from t in st.DefaultIfEmpty()
            //          join m in db.product on new { t.productid } equals new {productid=m.id} into ps from m in ps.DefaultIfEmpty()
            //          select new {s.name,productname=m.name,t.startdate,t.issuedate,t.expirydate,t.activeuser }).ToList();
            var vs = db.Database.SqlQuery<ReportInvoice>(sql).ToList();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult searchdata(int? invno, DateTime? fromdate, DateTime? todate)
        {
            string sql = "SELECT distinct(invoice.id),invoice.clientid,invoice_details.productid,(select name from clientregistration where clientregistration.id=invoice.clientid) as clientname,(select name from product where product.id=invoice_details.productid) as productname,invoice.invoicamount,invoice.invno,invoice.date,invoice_details.frequency FROM invoice,invoice_details,product,clientregistration where invoice.id>0";
            string condition = "";

            if (invno > 0)
            {
                condition += " and invoice.id='" + invno + "'";
            }
            if (fromdate != null && todate != null)
            {
                condition += " and convert(invoice.date,date)>='" + Convert.ToDateTime(fromdate).ToString("yyyy/MM/dd") + "' and convert(invoice.date,date)<='" + Convert.ToDateTime(todate).ToString("yyyy/MM/dd") + "'";
            }
            var rs = db.Database.SqlQuery<ReportInvoice>(sql + condition +  " order by invoice.id desc").ToList();
            return Json(rs, JsonRequestBehavior.AllowGet);
        }
    }
}