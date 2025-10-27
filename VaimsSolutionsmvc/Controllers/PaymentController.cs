using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class PaymentController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        // GET: Payment
        public ActionResult Index()
        {
            Payment py = new Payment();
            py.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();

            return View(py);
        }
        [Authorize]
        public JsonResult Save(Payment model)
        {
            int ins = 0;
            Class1 cc = new Class1();
            string sql = "SELECT max(invno) FROM payment";
            string srno = cc.datareader(sql);

            int invno = 0;
            if (srno == "")
            {
                invno=1;
            }
            else
            {
                invno = Convert.ToInt32(srno) + 1;
            }

            model.invno= invno;
            db.payment.Add(model);
            db.SaveChanges();
            ins = 1;
            
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        public JsonResult get(int clientid)
        {
            string sql = "SELECT sum(invoicamount) FROM invoice where clientid='" + clientid + "' group by clientid";
            var us = db.Database.SqlQuery<int>(sql).Sum();
            string sql1 = "SELECT ifnull(sum(paidamt),0)-ifnull(sum(discount),0) as amt FROM payment where clientid='" + clientid+"' group by clientid";
            var vs = db.Database.SqlQuery<int>(sql1).Sum();
            int total = 0, paid = 0;
            if (us>0)
                total = Convert.ToInt32(us);
            if (vs>0)
                paid = Convert.ToInt32(vs);

            int amt1 =total-paid;
            return Json(amt1, JsonRequestBehavior.AllowGet);
        }
    }
}
