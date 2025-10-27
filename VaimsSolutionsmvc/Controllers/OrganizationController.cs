using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class OrganizationController : Controller
    {
        private DatabaseContext db = new DatabaseContext();

        public ActionResult Index()
        {
            Organization org = new Organization();
            org.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            return View(org);
        }
        [Authorize]
        [HttpPost]
        public ActionResult Index(Organization model, List<OrganizationTerms> list)
        {
            int vs = 0;
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            if (model.cgst == null)
                model.cgst = 0;
            if (model.sgst == null)
                model.sgst = 0;
            if (model.igst == null)
                model.igst = 0;
            if (model.cess == null)
                model.cess = 0;

            model.userid = uid;
            db.organization.Add(model);
            db.SaveChanges();
            int id = model.id;
            if (list != null)
            {
                foreach (var item in list)
                {
                    OrganizationTerms qt = new OrganizationTerms();
                    qt.organizationid = id;
                    qt.terms = item.terms;
                    db.organizationterms.Add(qt);
                    db.SaveChanges();
                }
            }
            vs = 1;

            // Organization org = new Organization();
            // org.vs = 1;

            model.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            return View(model);
            // return Json(vs, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Edit(int id)
        {
            Organization org = db.organization.Single(a => a.id == id);
            org.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            return View(org);
        }
        [Authorize]
        [HttpPost]
        public JsonResult Update(Organization model, List<OrganizationTerms> list, int id)
        {
            int vs = 0;
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            Organization qt = db.organization.FirstOrDefault(a => a.id == id);
            qt.gstcompositionheading1 = model.gstcompositionheading1;
            qt.gstcompositionnote1 = model.gstcompositionnote1;
            qt.gstnotapplicableheading1 = model.gstnotapplicableheading1;
            qt.gstnotapplicablenote1 = model.gstnotapplicablenote1;
            qt.gstregularnote1 = model.gstregularnote1;
            qt.gstregularheading1 = model.gstregularheading1;
            qt.billsign = model.billsign;
            qt.billbankaccount = model.billbankaccount;
            qt.showqrcode = model.showqrcode;
            qt.showupiid = model.showupiid;
            db.SaveChanges();
            if (list != null)
            {
                foreach (var item in list)
                {
                    if (item.flag > 0)
                    {
                        db.organizationterms.RemoveRange(db.organizationterms.Where(a => a.id == item.id));
                        db.SaveChanges();
                    }
                    else
                    {
                        var ms = db.organizationterms.FirstOrDefault(a => a.organizationid == model.id && a.terms == item.terms);
                        if (ms == null)
                        {
                            OrganizationTerms ot = new OrganizationTerms();
                            ot.organizationid = model.id;
                            ot.terms = item.terms;
                            db.organizationterms.Add(ot);
                            db.SaveChanges();
                        }
                        else
                        {
                            OrganizationTerms ot = db.organizationterms.FirstOrDefault(a => a.id == item.id);
                            if (qt != null)
                            {
                                ot.terms = item.terms;
                                db.SaveChanges();
                            }
                        }
                    }
                }
            }

            vs = 1;

            return Json(vs, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        [HttpPost]
        public ActionResult Updateindex(Organization model, int id)
        {
            int vs = 0;
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            Organization qt = db.organization.FirstOrDefault(a => a.id == id);
            qt.organization = model.organization;
            qt.phone = model.phone;
            qt.mobile = model.mobile;
            qt.whatsapp = model.whatsapp;
            qt.pincode = model.pincode;
            qt.address = model.address;
            qt.cinno = model.cinno;
            qt.city = model.city;
            qt.state = model.state;
            qt.frnno = model.frnno;
            qt.email = model.email;
            vs = qt.id;
            db.SaveChanges();
            return RedirectToAction("Edit/" + vs, "Organization");
        }

        [Authorize]
        [HttpPost]
        public JsonResult Updatelogo(int id)
        {
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;

            var vs = 0;

            Organization ot = db.organization.FirstOrDefault(a => a.id == id);

            ot.userid = uid;
            vs = ot.id;
            db.SaveChanges();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult Updatelogoimg(HttpPostedFileBase logo, int id)
        {
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;

            var vs = 0;
            if (logo != null)
            {
                string newfilename2 = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(logo.FileName);
                string Extension2 = Path.GetExtension(logo.FileName);
                logo.SaveAs(Path.Combine(Server.MapPath("~/uploads"), newfilename2));
                Organization ots = db.organization.FirstOrDefault(a => a.id == id);
                ots.logo = newfilename2;
                db.SaveChanges();
                vs = ots.id;
            }
            return Json(vs, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult Updatebank(Organization model, int id)
        {
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            var pid = 0;


            Organization ot = db.organization.FirstOrDefault(a => a.id == id);
            ot.secondaryupiid = model.secondaryupiid;
            ot.secondaryifsc = model.secondaryifsc;
            ot.secondarybankname = model.secondarybankname;
            ot.secondaryaccountno = model.secondaryaccountno;
            ot.primaryupiid = model.primaryupiid;
            ot.primaryifsc = model.primaryifsc;
            ot.primarybankname = model.primarybankname;
            ot.primaryaccountno = model.primaryaccountno;
            pid = ot.id;
            db.SaveChanges();

            return Json(pid, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult Updatebankdocx(HttpPostedFileBase primaryqrcode, HttpPostedFileBase secondaryqrcode, int id)
        {
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            var pid = 0;
            try
            {
                if (primaryqrcode != null)
                {
                    string newfilename = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(primaryqrcode.FileName);
                    string Extension = Path.GetExtension(primaryqrcode.FileName);
                    primaryqrcode.SaveAs(Path.Combine(Server.MapPath("~/uploadocument"), newfilename));
                    Organization otp = db.organization.FirstOrDefault(a => a.id == id);
                    otp.primaryqrcode = newfilename;
                    pid = otp.id;
                    db.SaveChanges();
                }
                if (secondaryqrcode != null)
                {
                    string newfilename2 = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(secondaryqrcode.FileName);
                    string Extension2 = Path.GetExtension(secondaryqrcode.FileName);
                    secondaryqrcode.SaveAs(Path.Combine(Server.MapPath("~/uploadocument"), newfilename2));
                    Organization ots = db.organization.FirstOrDefault(a => a.id == id);
                    ots.secondaryqrcode = newfilename2;
                    db.SaveChanges();
                    pid = ots.id;
                }

            }
            catch
            {
                pid = 0;
            }

            return Json(pid, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult Updatesign(Organization model, int id)
        {
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            var vs = 0;
            Organization ot = db.organization.FirstOrDefault(a => a.id == id);
            ot.signatory1 = model.signatorysign1;
            ot.signatory2 = model.signatorysign2;
            ot.signatorydesignation1 = model.signatorydesignation1;
            ot.signatorydesignation2 = model.signatorydesignation2;
            ot.membershipno1 = model.membershipno1;
            ot.membershipno2 = model.membershipno2;
            vs = ot.id;
            db.SaveChanges();
            return Json(vs, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult Updatesigndocx(HttpPostedFileBase signatorysign1, HttpPostedFileBase signatorysign2, int id)
        {
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            var pid = 0;
            try
            {
                if (signatorysign1 != null)
                {
                    string newfilename = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(signatorysign1.FileName);
                    string Extension = Path.GetExtension(signatorysign1.FileName);
                    signatorysign1.SaveAs(Path.Combine(Server.MapPath("~/uploadocument"), newfilename));
                    Organization otp = db.organization.FirstOrDefault(a => a.id == id);
                    otp.signatorysign1 = newfilename;
                    pid = otp.id;
                    db.SaveChanges();
                }
                if (signatorysign2 != null)
                {
                    string newfilename2 = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(signatorysign2.FileName);
                    string Extension2 = Path.GetExtension(signatorysign2.FileName);
                    signatorysign2.SaveAs(Path.Combine(Server.MapPath("~/uploadocument"), newfilename2));
                    Organization ots = db.organization.FirstOrDefault(a => a.id == id);
                    ots.signatorysign2 = newfilename2;
                    pid = ots.id;
                    db.SaveChanges();

                }

            }
            catch
            {
                pid = 0;
            }

            return Json(pid, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult Updategst(Organization model, int id)
        {
            var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
            var vs = 0;

            Organization ot = db.organization.FirstOrDefault(a => a.id == model.id);
            ot.gstapplicable = model.gstapplicable;
            ot.gstno = model.gstno;
            ot.gstregistrationtype = model.gstregistrationtype;
            ot.gstregularheading1 = model.gstregularheading1;
            ot.gstregularnote1 = model.gstregularnote1;
            ot.gstnotapplicablenote1 = model.gstnotapplicablenote1;
            ot.gstcompositionnote1 = model.gstcompositionnote1;
            ot.gstnotapplicableheading1 = model.gstnotapplicableheading1;
            ot.gstcompositionheading1 = model.gstcompositionheading1;
            ot.cessapplicable = model.cessapplicable;
            ot.cess = model.cess;
            ot.igst = model.igst;
            ot.cgst = model.cgst;
            ot.sgst = model.sgst;
            ot.ledger = model.ledger;
            ot.saccode = model.saccode;
            db.SaveChanges();
            vs = 1;
            return Json(vs, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpGet]
        public JsonResult getdata(int id)
        {
            var ds = db.organizationterms.Where(a => a.organizationid == id).ToList();

            return Json(ds, JsonRequestBehavior.AllowGet);
        }

        public ActionResult List()
        {

            var mtl = db.organization.ToList();
            ViewBag.name = mtl;
            return View();
        }
        public ActionResult Delete(int id)
        {
            try
            {
                db.organizationterms.RemoveRange(db.organizationterms.Where(a => a.organizationid == id));
                db.SaveChanges();
                var rs = db.organization.Find(id);
                db.organization.Remove(rs);
                db.SaveChanges();
                return RedirectToAction("List", "Organization");
            }
            catch
            {
                return RedirectToAction("List", "Organization");
            }
        }
        public JsonResult doesOrganizationNameExist(string organization, int id)
        {
            //check if any of the UserName matches the UserName specified in the Parameter using the ANY extension method.  
            //   return Json(!db.ledger.Any(x => x.ledgername == LedgerName), JsonRequestBehavior.AllowGet);
            return Json(!db.organization.Any(x => x.organization == organization && x.id != id), JsonRequestBehavior.AllowGet);
        }
    }
}