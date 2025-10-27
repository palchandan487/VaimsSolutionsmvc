using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class ClientRegistrationController : Controller
    {
        DatabaseContext db = new DatabaseContext();
        [Authorize]
        public ActionResult Index()
        {
            ClientRegistration us = new ClientRegistration();
            us.productlist = db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            us.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            us.packageplanlist = db.package.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult Save(ClientRegistration model,List<ClientService> list)
        {
            int ins = 0;
                Class1 cc = new Class1();
                string sql = "SELECT FLOOR(RAND() * 999999) AS cno FROM clientregistration WHERE 'cno' NOT IN(SELECT clientid FROM clientregistration) LIMIT 1";
                string srno = cc.datareader(sql);

                if(srno=="")
                {
                    sql = "SELECT FLOOR(RAND() * 999999) AS cno";
                    srno = cc.datareader(sql);
                }

                model.clientid = srno;
                model.status = "Active";
                db.clientregistration.Add(model);
                db.SaveChanges();
                int lid = model.id;
                ins = 1;

                Ledger lg = new Ledger();
                lg.ledgername = model.name;
                lg.groupname = "Sundry Debtors";
                lg.optype = "Dr";
                lg.opbal = 0;
                lg.clientid = lid;
                db.ledger.Add(lg);
                db.SaveChanges();
               
            
                if (list != null)
                {
                    foreach (var a in list)
                    {
                        ClientService ls = new ClientService();
                        ls.productid = a.productid;
                        ls.clientid = lid;
                        ls.startdate = a.startdate;
                        ls.issuedate = a.issuedate;
                        ls.expirydate = a.expirydate;
                        ls.activeuser = a.activeuser;
                        ls.clientaccess = a.clientaccess;
                        ls.frequency = a.frequency;
                        ls.packageid = a.packageid;
                        ls.amt = a.amt;
                        ls.clientstatus = "Active";
                        db.clientservice.Add(ls);
                        db.SaveChanges();

                    

                    if (a.frequency == "Yearly")
                    {
                        duedate dd = new duedate();
                        dd.clientid = lid;
                        dd.frequency = a.frequency;
                        dd.productid = a.productid;
                        dd.startdate = a.issuedate;
                        dd.amount = a.amt;
                        db.duedate.Add(dd);
                        db.SaveChanges();
                    }
                    else if (a.frequency == "Monthly")
                    {
                        var b = 12;
                        for (var i = 1; i <=b; i++)
                        {
                            duedate dd = new duedate();
                            dd.clientid = lid;
                            dd.frequency = a.frequency;
                            dd.productid = a.productid;
                            dd.amount = a.amt;
                            dd.startdate = a.issuedate;
                            a.issuedate = a.issuedate.Value.AddMonths(1);
                            db.duedate.Add(dd);
                            db.SaveChanges();
                        }
                    }
                  else if (a.frequency == "Quarterly")
                    {
                        var b = 4;
                        for (var i = 1; i <= b; i++)
                        {
                            duedate dd = new duedate();
                            dd.clientid = lid;
                            dd.frequency = a.frequency;
                            dd.amount = a.amt;
                            dd.productid = a.productid;
                            dd.startdate = a.issuedate;
                            a.issuedate = a.issuedate.Value.AddMonths(1);
                            db.duedate.Add(dd);
                            db.SaveChanges();
                        }
                    }
                    else if (a.frequency == "One Time")
                    {
                        duedate dd = new duedate();
                        dd.clientid = lid;
                        dd.frequency = a.frequency;
                        dd.amount = a.amt;
                        dd.productid = a.productid;
                        dd.startdate = a.issuedate;
                        db.duedate.Add(dd);
                        db.SaveChanges();
                    }
                }
                }
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        [HttpGet]
        public ActionResult list()
        {
            ViewBag.name= db.clientregistration.ToList();
            ClientRegistration us = new ClientRegistration();
            
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text =c.clientid.ToString()+"-"+ c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        [HttpPost]
        public ActionResult list(int? clientid)
        {
            var rs = db.clientregistration.ToList();
            if (clientid > 0)
            {
                rs = rs.Where(a => a.id == clientid).ToList();
            }
            ViewBag.name = rs;
            ClientRegistration us = new ClientRegistration();
            us.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.clientid.ToString() + "-" + c.name }).Distinct();
            return View(us);
        }
        [Authorize]
        public ActionResult Delete(int id)
        {
            //ClientRegistration cu = db.clientregistration.Find(id);
            //db.clientregistration.Remove(cu);
            //db.SaveChanges();
            return RedirectToAction("List", "ClientRegistration");
        }
        [Authorize]
        public ActionResult Edit(int id)
        {
            ClientRegistration us = db.clientregistration.FirstOrDefault(a => a.id == id);
            us.packageplanlist = db.package.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            us.productlist = db.product.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.name }).Distinct();
            us.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            return View(us);
        }
        [Authorize]
        public JsonResult Update(ClientRegistration model)
        {
            int ins = 0;
            ClientRegistration us = db.clientregistration.FirstOrDefault(a => a.id == model.id);
            us.name = model.name;
            us.address = model.address;
            us.state = model.state;
            us.city = model.city;
            us.pincode = model.pincode;
            us.phoneno = model.phoneno;
            us.whatsappno = model.whatsappno;
            us.gstno = model.gstno;
            us.panno = model.panno;
            us.email = model.email;
            us.domainname = model.domainname;
            us.contactperson = model.contactperson;
            us.personno = model.personno;
            us.website = model.website;
            us.status = model.status;
            db.SaveChanges();

            var ms = db.ledger.FirstOrDefault(a => a.clientid == us.id);
            if (ms == null)
            {
                Ledger lg = new Ledger();
                lg.ledgername = model.name;
                lg.groupname = "Sundry Debtors";
                lg.optype = "Dr";
                lg.opbal = 0;
                lg.clientid = us.id;
                db.ledger.Add(lg);
                db.SaveChanges();
            }
            else
            {
                ms.ledgername = model.name;
                db.SaveChanges();
            }
            ins = 1;
            return Json(ins, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Fillpackage(string categoryid)
        {       
            var pro = db.package.Where(c => c.productid.ToString()== categoryid).ToList();
            return Json(pro, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Fillpackagedata(int pck)
        {
            var pro = db.package.Where(c => c.id == pck).ToList();
            return Json(pro, JsonRequestBehavior.AllowGet);
        }
    }
}