using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.Administration;
using System.Security.Policy;
using System.Configuration;
using MySql.Data.MySqlClient;
using VaimsSolutionsmvc.Models;

namespace VaimsSolutionsmvc.Controllers
{
    public class InvoiceController : Controller
    {
        private DatabaseContext db = new DatabaseContext();
        [HttpGet]
        public ActionResult Index()
        {
            List<SelectListItem> custom = new List<SelectListItem>();
            Invoice p = new Invoice();
            p.ledgerlist = db.ledger.Where(a => a.groupname == "Cash in hand"  || a.groupname == "Bank Accounts" || a.groupname == "Sundry Creditors" || a.groupname == "Sundry Debtors").Select(c => new SelectListItem { Value = c.ledgername.ToString(), Text = c.ledgername.ToString() }).Distinct().OrderBy(a => a.Value);
            p.saleledgerlist = db.ledger.Where(a => a.groupname == "Sales Account" || a.groupname == "Direct Incomes" || a.groupname == "Indirect Incomes").Select(c => new SelectListItem { Value = c.ledgername.ToString(), Text = c.ledgername.ToString() }).Distinct().OrderBy(a => a.Value);
            //p.clientlist = db.ledger.Where(a=>a.groupname== "Sundry Debtors").Select(c => new SelectListItem { Value = c.ledgername, Text = c.ledgername }).Distinct().OrderBy(a => a.Value);
            p.clientlist = db.clientregistration.Select(c => new SelectListItem { Value = c.name, Text =c.id.ToString()+"-"+c.name }).Distinct().OrderBy(a => a.Value);
            p.organizationlist = db.organization.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.organization }).Distinct().OrderBy(a => a.Value);
            p.vouchertypelist = db.vouchertype.Where(a => a.vouchertype == "Sales").Select(c => new SelectListItem { Value = c.vouchername.ToString(), Text = c.vouchername.ToString() }).Distinct().OrderBy(a => a.Value);
            p.servicecategorylist = db.subcategory.Select(c => new SelectListItem { Value = c.id.ToString(), Text = c.subcategoryname.ToString() }).Distinct().OrderBy(a => a.Value);
            p.servicelist = db.product.Select(c => new SelectListItem { Value = c.name.ToString(), Text = c.name.ToString() }).OrderBy(a => a.Value);
            p.servicelist = custom;
            p.ledgereffectlist = (from s in db.ledgergroup.Where(a => a.primarynature == "Expenses" && a.groupname != "Purchase Account" || (a.groupname == "Duties and Taxes" || a.groupname == "Sales Account"))
                                  join t in db.ledger on s.groupname equals t.groupname
                                  select new SelectListItem { Value = t.ledgername.ToString(), Text = t.ledgername.ToString() }).Distinct().OrderBy(a => a.Value);
            p.date = DateTime.UtcNow.AddHours(5.5).Date;
            Class1 cc = new Class1();
            p.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            p.accountgroup = db.ledgergroup.Where(a => a.primarynature == "Expenses" && a.groupname != "Purchase Account" || (a.groupname == "Duties and Taxes" || a.groupname == "Sales Account")).Select(c => new SelectListItem { Value = c.groupname.ToString(), Text = c.groupname }).Distinct();
            return View(p);
        }

        [Authorize]
        [HttpPost]
        public JsonResult Save(Invoice model,List<InvoiceDetails> list, List<Invoiceaccount> billaccount)
        {
            int lid = 0;
            int vs =0;
            string msginv = "";
            string printinvno = "";
            DatabaseContext db1 = new DatabaseContext();
                var uid = db.user.Single(s => s.username == System.Web.HttpContext.Current.User.Identity.Name).userid;
                int billno = 1;

          
            var vid = db.vouchertype.FirstOrDefault(a => a.vouchertype == model.vouchername).id;
            var lastdatelist = db.effect.Where(a => a.effectdate <= model.date && a.voucherid == vid).ToList();
            var lds = lastdatelist.Max(a => a.effectdate);
            var nextdate = db.effect.Where(a => a.effectdate > lds).ToList();
            

            string sql = "SELECT * FROM transaction where transaction.vouchertype='Sales' and transaction.date>='"+lds.ToString("yyyy/MM/dd") + "' ";
            
            if (nextdate.Count() > 0)
            {
                var nd = nextdate.Min(a => a.effectdate);
                sql += "and transaction.date < '" + nd.ToString("yyyy/MM/dd") + "'";
            }

            var minvno = db.Database.SqlQuery<Transaction>(sql).ToList();
           
            var effect = db.effect.FirstOrDefault(a => a.effectdate == lds && a.voucherid==vid);
            var pfx1 = effect.prefix.ToString();
            var sfx1 = effect.suffix.ToString();
            if (minvno.Count() > 0)
                    {
                        vs = minvno.Max(a => a.invno) + 1;
                        model.printinvno = pfx1 + vs + sfx1;
                        printinvno = pfx1 + vs + sfx1;
                    }
                    else
                    {
                     var newv = db.effect.FirstOrDefault();
                     var vsno = newv.startvoucher;

                        var mdh =  db.effect.FirstOrDefault(a => a.voucherid == vid && a.effectdate == lds);
                        if (effect != null)
                            vs = Convert.ToInt32(effect.startvoucher);
                        else
                            vs = 1;
                      model.printinvno = pfx1 + vs + sfx1;
                      printinvno = pfx1 + vs + sfx1;
                    }
                    billno = vs;
                    msginv = printinvno;

                    Invoice bs = new Invoice();
                    bs.billno = billno;
                    bs.name = model.name;
                    bs.date = model.date;
                    bs.vouchername =model.vouchername;
                    bs.saleledger = model.saleledger;
                    bs.netamt = model.netamt;
                    bs.printinvno = printinvno;
                    bs.placesupply = model.placesupply;
                    bs.userid = uid;
                    bs.reversecharge = model.reversecharge;
                    bs.remarks = model.remarks;
                    db1.invoice.Add(bs);
                    db1.SaveChanges();
                    lid = bs.id;

                    Decimal? gross = 0, cgst = 0, sgst = 0, igst = 0, gt = 0, gross1 = 0;
                    foreach (var item in list)
                    {
                        gross = Convert.ToDecimal(item.amount);
                        gross1 += Convert.ToDecimal(item.amount);
                        cgst += gross * Convert.ToDecimal(item.cgst) / 100;
                        sgst += gross * Convert.ToDecimal(item.sgst) / 100;
                        igst += gross * Convert.ToDecimal(item.igst) / 100;

                        InvoiceDetails details = new InvoiceDetails();
                        details.billno = lid;
                        details.servicecategory = item.servicecategory;
                        details.servicetype = item.printname;
                        details.billservice = item.servicetype;
                        details.servicefee = Convert.ToDecimal(item.servicefee);
                        details.discount = item.discount;
                        details.amount = item.amount;
                        details.igst = item.igst;
                        details.igstamt = item.igstamt;
                        details.cgst = item.cgst;
                        details.cgstamt = item.cgstamt;
                        details.sgst = item.sgst;
                        details.sgstamt = item.sgstamt;
                        details.serviceremarks = item.serviceremarks;
                        db1.invoicedetails.Add(details);
                        db1.SaveChanges();
                    }

                    Decimal? cgst1 = 0, sgst1 = 0, igst1 = 0,accgros=0;
                    if (billaccount != null)
                    {
                        foreach (var item in billaccount)
                        {
                            cgst1 += Convert.ToDecimal(item.amt) * Convert.ToDecimal(item.cgst) / 100;
                            sgst1 += Convert.ToDecimal(item.amt) * Convert.ToDecimal(item.sgst) / 100;
                            igst1 += Convert.ToDecimal(item.amt) * Convert.ToDecimal(item.igst) / 100;
                    if(item.actype == "Cr")
                    {
                        accgros += Convert.ToDecimal(item.amt);
                    }
                    else
                    {
                        accgros = accgros - Convert.ToDecimal(item.amt);
                    }

                    Invoiceaccount account = new Invoiceaccount();
                            account.billno = lid;
                            account.ledgername = item.ledgername;
                            account.igst = item.igst;
                            account.igstamt = item.igstamt;
                            account.cgst = item.cgst;
                            account.cgstamt = item.cgstamt;
                            account.sgst = item.sgst;
                            account.sgstamt = item.sgstamt;
                            account.actype = item.actype;
                            account.amt = item.amt;
                            db1.invoiceaccount.Add(account);
                            db1.SaveChanges();
                        }
                    }
                    gt = gross1 + cgst + sgst + igst + cgst1 + sgst1 + igst1 + accgros;

                    Transaction tr = new Transaction();
                    tr.vno = lid;
                    tr.actype = "Dr";
                    tr.particular = model.name;
                    tr.amt = gt;
                    tr.date = model.date;
                    tr.vouchertype =model.vouchername;
                    tr.invno = billno;
                    //tr.clientid =Convert.ToInt32(model.name);
                    db.transaction.Add(tr);
                    db.SaveChanges();

                    Transaction tr1 = new Transaction();
                    tr1.vno = lid;
                    tr1.actype = "Cr";
                    tr1.particular = "CGST Output";
                    tr1.amt = cgst + cgst1;
                    tr1.date = model.date;
                    tr1.vouchertype = model.vouchername;
                    tr1.invno = billno;
                    db.transaction.Add(tr1);
                    db.SaveChanges();

                    Transaction tr2 = new Transaction();
                    tr2.vno = lid;
                    tr2.actype = "Cr";
                    tr2.particular = "SGST Output";
                    tr2.amt = sgst + sgst1;
                    tr2.date = model.date;
                    tr2.vouchertype = model.vouchername;
                    tr2.invno = billno;
                    db.transaction.Add(tr2);
                    db.SaveChanges();

                    Transaction tr3 = new Transaction();
                    tr3.vno = lid;
                    tr3.actype = "Cr";
                    tr3.particular = "IGST Output";
                    tr3.amt = igst + igst1;
                    tr3.date = model.date;
                    tr3.vouchertype = model.vouchername;
                    tr3.invno = billno;
                    db.transaction.Add(tr3);
                    db.SaveChanges();

                    Transaction tr4 = new Transaction();
                    tr4.vno = lid;
                    tr4.actype = "Cr";
                    tr4.particular = model.saleledger;
                    tr4.amt = gross1;
                    tr4.date = model.date;
                    tr4.vouchertype = model.vouchername;
                    tr4.invno = billno;
                    db.transaction.Add(tr4);
                    db.SaveChanges();

                if (billaccount != null)
                {
                    foreach (var t2 in billaccount)
                    {
                        if (t2 != null)
                        {
                            string lednamedr = "", lednamecr = "";
                            if (t2.actype == "Dr")
                            {
                                lednamedr = model.name;
                                lednamecr = t2.ledgername;
                            }
                            else
                            {
                                lednamedr = t2.ledgername;
                                lednamecr = model.name;
                            }

                            Transaction tr11 = new Transaction();
                            tr11.vno = lid;
                            tr11.actype = "Dr";
                            tr11.particular = lednamecr;
                            tr11.amt = t2.amt;
                            tr11.date = model.date;
                            tr11.vouchertype = model.vouchername;
                            tr11.invno = billno;
                            db.transaction.Add(tr11);
                            db.SaveChanges();

                            Transaction tr10 = new Transaction();
                            tr10.vno = lid;
                            tr10.actype = "Cr";
                            tr10.particular = lednamedr;
                            tr10.amt = t2.amt;
                            tr10.date = model.date;
                            tr10.vouchertype = model.vouchername;
                            tr10.invno = billno;
                            db.transaction.Add(tr10);
                            db.SaveChanges();

                            Console.WriteLine("Success");
                        }
                    }
                    db.SaveChanges(); //save context at the end, when no error occurs
                }

        //    }

            return Json(msginv, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        public ActionResult Edit(int id)
        {
            Invoice p = db.invoice.Single(cou => cou.id == id);
            p.ledgerlist = db.ledger.Where(a => a.groupname == "Cash in hand" || a.groupname == "Bank Accounts" || a.groupname == "Sundry Creditors" || a.groupname == "Sundry Debtors").Select(c => new SelectListItem { Value = c.ledgername.ToString(), Text = c.ledgername.ToString() }).Distinct().OrderBy(a => a.Value);
            p.saleledgerlist = db.ledger.Where(a => a.groupname == "Sales Account" || a.groupname == "Direct Incomes" || a.groupname == "Indirect Incomes").Select(c => new SelectListItem { Value = c.ledgername.ToString(), Text = c.ledgername.ToString() }).Distinct().OrderBy(a => a.Value);
            // p.clientlist = db.ledger.Where(a => a.groupname == "Sundry Debtors").Select(c => new SelectListItem { Value = c.ledgername, Text = c.ledgername }).Distinct().OrderBy(a => a.Value);
            p.clientlist = db.client.Select(c => new SelectListItem { Value = c.ledgername, Text = c.id.ToString() + "-" + c.ledgername }).Distinct().OrderBy(a => a.Value);
            p.organizationlist = db.organization.Select(c => new SelectListItem { Value = c.organization, Text = c.organization }).Distinct().OrderBy(a => a.Value);
            p.vouchertypelist = db.vouchertype.Where(a => a.vouchertype == "Sales").Select(c => new SelectListItem { Value = c.vouchername.ToString(), Text = c.vouchername.ToString() }).Distinct().OrderBy(a => a.Value);
            p.servicecategorylist = db.productcategory.Select(c => new SelectListItem { Value = c.name.ToString(), Text = c.name.ToString() }).Distinct().OrderBy(a => a.Value);
            p.servicelist = db.product.Select(c => new SelectListItem { Value = c.name.ToString(), Text = c.name.ToString() }).OrderBy(a => a.Value);
            p.ledgereffectlist = (from s in db.ledgergroup.Where(a => a.primarynature == "Expenses" && a.groupname != "Purchase Account" || (a.groupname == "Duties and Taxes" || a.groupname == "Sales Account"))
                                  join t in db.ledger on s.groupname equals t.groupname
                                  select new SelectListItem { Value = t.ledgername.ToString(), Text = t.ledgername.ToString() }).Distinct().OrderBy(a => a.Value);
            Class1 cc = new Class1();
            p.statelist = db.state.Select(c => new SelectListItem { Value = c.state, Text = c.state }).Distinct();
            p.accountgroup = db.ledgergroup.Where(a => a.primarynature == "Expenses" && a.groupname != "Purchase Account" || (a.groupname == "Duties and Taxes" || a.groupname == "Sales Account")).Select(c => new SelectListItem { Value = c.groupname.ToString(), Text = c.groupname }).Distinct();
            return View(p);
        }
        [Authorize]
        [HttpPost]
        public JsonResult UpdatePerson(Invoice ls1, List<InvoiceDetails> ls, List<Invoiceaccount> ls2)
        {
            int lid = 0;
            string printinvno = "";
            //using (DatabaseContext db = new DatabaseContext())
            //{
            using (var dbContextTransaction = db.Database.BeginTransaction())
            {
                try
                {
                    int id = ls1.id;
                        int billno = ls1.billno;

                        Invoice lg = db.invoice.Single(cou => cou.id == id);
                        db.Entry(lg).State = System.Data.Entity.EntityState.Modified;
                        lg.date = ls1.date;
                        lg.name = ls1.name;
                        lg.remarks = ls1.remarks;
                        lg.saleledger = ls1.saleledger;
                        lg.netamt = ls1.netamt;
                        lg.reversecharge = ls1.reversecharge;
                        db.SaveChanges();

                        printinvno = lg.printinvno;

                        Class1 cc = new Class1();
                        MySqlConnection con = cc.mycon;
                        con.Open();
                        MySqlCommand cmd = new MySqlCommand("delete from transaction where vno='" + id + "' and vouchertype='" + ls1.vouchername + "' ", con);
                        cmd.ExecuteNonQuery();
                        con.Close();

                        db.invoicedetails.RemoveRange(db.invoicedetails.Where(a => a.billno == id));
                        db.SaveChanges();
                      

                        Decimal? gross = 0, cgst = 0, sgst = 0, igst = 0, gt = 0, gross1 = 0;

                        foreach (var t1 in ls)
                        {
                            if (t1 != null)
                            {
                                gross = Convert.ToDecimal(t1.servicefee);
                                gross1 += Convert.ToDecimal(t1.servicefee);
                                cgst += gross * Convert.ToDecimal(t1.cgst) / 100;
                                sgst += gross * Convert.ToDecimal(t1.sgst) / 100;
                                igst += gross * Convert.ToDecimal(t1.igst) / 100;
                                t1.servicetype = t1.printname;
                                t1.billservice = t1.servicetype;
                                t1.billno = id;
                                db.invoicedetails.Add(t1);
                                Console.WriteLine("Success");
                            }
                        }
                        db.SaveChanges(); //save context at the end, when no error occurs

                        Decimal? cgst1 = 0, sgst1 = 0, igst1 = 0;

            if (ls != null)
            {
                foreach (var t2 in ls)
                {
                    if (t2 != null)
                    {
                        cgst1 += Convert.ToDecimal(t2.amount) * Convert.ToDecimal(t2.cgst) / 100;
                        sgst1 += Convert.ToDecimal(t2.amount) * Convert.ToDecimal(t2.sgst) / 100;
                        igst1 += Convert.ToDecimal(t2.amount) * Convert.ToDecimal(t2.igst) / 100;

                        t2.billno = id;
                        db.invoicedetails.Add(t2);

                        Console.WriteLine("Success");
                    }
                }
                db.SaveChanges(); //save context at the end, when no error occurs
            }

            if (ls2 != null)
                        {
                            db.invoiceaccount.RemoveRange(db.invoiceaccount.Where(a => a.billno == id));
                            db.SaveChanges();
                            foreach (var item in ls2)
                            {
                                cgst1 += Convert.ToDecimal(item.amt) * Convert.ToDecimal(item.cgst) / 100;
                                sgst1 += Convert.ToDecimal(item.amt) * Convert.ToDecimal(item.sgst) / 100;
                                igst1 += Convert.ToDecimal(item.amt) * Convert.ToDecimal(item.igst) / 100;

                                Invoiceaccount account = new Invoiceaccount();
                                account.billno = id;
                                account.ledgername = item.ledgername;
                                account.igst = item.igst;
                                account.igstamt = item.igstamt;
                                account.cgst = item.cgst;
                                account.cgstamt = item.cgstamt;
                                account.sgst = item.sgst;
                                account.sgstamt = item.sgstamt;
                                account.actype = item.actype;
                                account.amt = item.amt;
                                db.invoiceaccount.Add(account);
                                db.SaveChanges();
                            }
                        }

                        gt = gross1 + cgst + sgst + igst + cgst1 + sgst1 + igst1;

                        db.transaction.RemoveRange(db.transaction.Where(a=>a.vno == id));

                        Transaction tr = new Transaction();
                        tr.vno = id;
                        tr.actype = "Dr";
                        tr.particular = ls1.name;
                        tr.amt = gt;
                        tr.date = ls1.date;
                        tr.vouchertype = ls1.vouchername;
                        tr.invno = billno;
                        //tr.clientid = Convert.ToInt32(ls1.name);
                        db.transaction.Add(tr);
                        db.SaveChanges();

                        Transaction tr1 = new Transaction();
                        tr1.vno = id;
                        tr1.actype = "Cr";
                        tr1.particular = "CGST Output";
                        tr1.amt = cgst + cgst1;
                        tr1.date = ls1.date;
                        tr1.vouchertype = ls1.vouchername;
                        tr1.invno = billno;
                        db.transaction.Add(tr1);
                        db.SaveChanges();

                        Transaction tr2 = new Transaction();
                        tr2.vno = id;
                        tr2.actype = "Cr";
                        tr2.particular = "SGST Output";
                        tr2.amt = sgst + sgst1;
                        tr2.date = ls1.date;
                        tr2.vouchertype = ls1.vouchername;
                        tr2.invno = billno;
                        db.transaction.Add(tr2);
                        db.SaveChanges();

                        Transaction tr3 = new Transaction();
                        tr3.vno = id;
                        tr3.actype = "Cr";
                        tr3.particular = "IGST Output";
                        tr3.amt = igst + igst1;
                        tr3.date = ls1.date;
                        tr3.vouchertype = ls1.vouchername;
                        tr3.invno = billno;
                        db.transaction.Add(tr3);
                        db.SaveChanges();

                        Transaction tr4 = new Transaction();
                        tr4.vno = id;
                        tr4.actype = "Cr";
                        tr4.particular = ls1.saleledger;
                        tr4.amt = gross1;
                        tr4.date = ls1.date;
                        tr4.vouchertype = ls1.vouchername;
                        tr4.invno = billno;
                        db.transaction.Add(tr4);
                        db.SaveChanges();

                        if (ls2 != null)
                        {
                            foreach (var t2 in ls2)
                            {
                                if (t2 != null)
                                {
                                    string lednamedr = "", lednamecr = "";
                                    if (t2.actype == "Dr")
                                    {
                                        lednamedr = ls1.name;
                                        lednamecr = t2.ledgername;
                                    }
                                    else
                                    {
                                        lednamedr = t2.ledgername;
                                        lednamecr = ls1.name;
                                    }

                                    Transaction tr11 = new Transaction();
                                    tr11.vno = id;
                                    tr11.actype = "Dr";
                                    tr11.particular = lednamecr;
                                    tr11.amt = t2.amt;
                                    tr11.date = ls1.date;
                                    tr11.vouchertype = ls1.vouchername;
                                    tr11.invno = billno;
                                    db.transaction.Add(tr11);
                                    db.SaveChanges();

                                    Transaction tr10 = new Transaction();
                                    tr10.vno = id;
                                    tr10.actype = "Cr";
                                    tr10.particular = lednamedr;
                                    tr10.amt = t2.amt;
                                    tr10.date = ls1.date;
                                    tr10.vouchertype = ls1.vouchername;
                                    tr10.invno = billno;
                                    db.transaction.Add(tr10);
                                    db.SaveChanges();
                                }
                            }
                        //    db.SaveChanges(); //save context at the end, when no error occurs
                        }
                        lid = ls1.id;
                        dbContextTransaction.Commit();
                    }
                    catch
                {
                    dbContextTransaction.Rollback();
                    lid = 0;
                }
            }
            //}
            return Json(lid, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult List()
        {
            //var ss = db.reportservice.SqlQuery("select id,name,date,serviceledger,narration,services.invno,vouchername,netamount as amt from services left join(select sum(si.qnt * si.rate)+sum(si.cgstamt+si.sgstamt+si.igstamt) as amt, si.invno from services sal, services_item si where sal.id = si.invno group by si.invno)si on services.id = si.invno left join(select sum(sa.amt)+sum(sa.cgstamt+sa.sgstamt+sa.igstamt) as amt, sa.invno from services sal, serviceaccount sa where sal.id = sa.invno group by sa.invno)sa on services.id = sa.invno where services.id>0");
            var ss = db.reportinvoice.SqlQuery("select invoice.id,invoice.printinvno,invoice.date,invoice.name,invoice.saleledger,invoice.netamt from invoice  where invoice.id>0 ");
            ViewBag.name = ss.ToList();
            return View();
        }
        [Authorize]
        public ActionResult List(int? invno, DateTime? datefrom, DateTime? dateto)
        {
            string condition = "";
            string sql = "select invoice.id,invoice.printinvno,invoice.date,invoice.name,invoice.saleledger,invoice.netamt from invoice  where invoice.id>0 ";
            if (invno > 0)
                condition = condition + " and invoice.printinvno=" + invno + " ";
            if (datefrom != null && dateto != null)
                condition = condition + " and invoice.date>='" + datefrom + "' and invoice.date<='" + dateto + "' ";
            var ss = db.reportinvoice.SqlQuery(sql);
            ViewBag.name = ss.ToList();
            return View();
        }
        //-----------------------------------------DROP-DOWN-LIST-CHANGE--------------------------------------------------//
        public JsonResult getclientdata(string servicetype)
        {
            //Boolean checkvalue = false;
            //var rs = (from s in db.client.Where(a=>a.status=="Active")
            //          //join t in db.clientservice on s.id equals t.clientid into ps from t in ps.DefaultIfEmpty()
            //          join t in db.clientservice.Where(a=>a.servicetypename==servicetype) on s.id equals t.clientid
            //          select new {s.id,name=s.fullname,s.clientgroup,s.client_type,s.email,s.phone }).ToList();

            List<client> ts = new List<client>();
            //foreach(var item in rs)
            //{
            //    ts.Add(new client
            //    {
            //        id=item.id,
            //        firstname=item.name,
            //        clientgroup=item.clientgroup,
            //        client_type=item.client_type,
            //        email=item.email,
            //        phone=item.phone,
            //        checkvalue=checkvalue
            //    });
            //}

            return Json(ts, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public JsonResult AddPerson2(List<Ledger> ls)
        {
            int lid = 0;
            try
            {
                if (ls[0].opbal == null)
                    ls[0].opbal = 0;
                ls[0].gstapplicable = "No";
                ls[0].igst = 0;
                ls[0].cgst = 0;
                ls[0].sgst = 0;

                using (DatabaseContext db = new DatabaseContext())
                {
                    foreach (var t in ls)
                    {
                        if (t != null)
                        {
                            t.ledgername = t.ledgername.ToUpper();
                            db.ledger.Add(t);
                            Console.WriteLine("Success");
                        }
                    }
                    db.SaveChanges(); //save context at the end, when no error occurs
                    lid = ls[0].id;
                }
            }
            catch { }
            return Json(lid, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult FillClient(string servicetype)
        //{
        //    var rs = (from s in db.client.Where(a => a.status == "Active")
        //              join t in db.clientservice.Where(a => a.servicetypename == servicetype) on s.id equals t.clientid
        //              select new { s.id, name = s.fullname}).ToList();

        //    return Json(rs, JsonRequestBehavior.AllowGet);
        //}
        public JsonResult FillServiceType(string servicecategory)
        {
            var rs = (from s in db.product.Where(a => a.subcategory == servicecategory)
                      select new { s.name }).ToList();

            return Json(rs, JsonRequestBehavior.AllowGet);
        }
        public JsonResult Getvoucher(string categoryid)
        {
            var rs = (from s in db.vouchertype.Where(a => a.vouchertype=="Sales")
                      select new { s.id,s.vouchername }).ToList();

            return Json(rs, JsonRequestBehavior.AllowGet);
        }

        //public JsonResult Getlastbillno()
        //{
        //    var rs 

        //    return Json(rs, JsonRequestBehavior.AllowGet);
        //}

        [Authorize]
        public JsonResult GetGST(string name, string lname, string servicename, string reversecharge)
        {
            var rs5 = db.ledger.FirstOrDefault(a => a.ledgername == name && (a.groupname == "Sundry Creditors" || a.groupname == "Sundry Debtors"));
            var rs = db.organization.FirstOrDefault();
            var rs1 = db.organization.FirstOrDefault();

            var rs2 = db.ledger.FirstOrDefault(a => a.ledgername == servicename);
            var rs3 = db.product.FirstOrDefault(a => a.name == servicename);
            var fs = 0;

            if (rs != null)
            {
                if (rs.state == lname)
                {
                    fs = 1;
                }
            }
            if (reversecharge == "Yes")
                fs = 2;

            string temp = "";

            if (rs5 == null && rs2 != null)
            {
                temp = db.organization.FirstOrDefault().state;
            }
            else if (rs5 != null)
            {
                temp = rs5.state;
            }

            var result = new { data1 = rs3, data2 = fs, data3 = temp };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult GetGST1(string name, string ledger)
        {
            var rs = db.ledger.FirstOrDefault(a => a.ledgername == name && (a.groupname == "Sundry Creditors" || a.groupname == "Sundry Debtors"));
            var rs1 = db.organization.FirstOrDefault();

            var rs2 = db.ledger.FirstOrDefault(a => a.ledgername == ledger);

            var fs = 0;

            if (rs != null)
            {
                if (rs.state == rs1.state)
                {
                    fs = 1;
                }
            }
            var result = new { data1 = rs2, data2 = fs };
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult GetGST5(string name, string servicename, string gstclassification)
        {
            var rs = db.ledger.FirstOrDefault(a => a.ledgername == name && (a.groupname == "Sundry Creditors" || a.groupname == "Sundry Debtors"));
            var rs1 = db.organization.FirstOrDefault();

           // var rs3 = db.salesgstclassification.FirstOrDefault(a => a.naturetrasaction == gstclassification);

            var rs2 = db.product.FirstOrDefault(a => a.name == servicename);

            var fs = 0;
           // if (rs3 == null)
           // {
                if (rs != null)
                {
                    if (rs.state == rs1.state)
                    {
                        fs = 1;
                    }
                }
           // }
            //else
            //{
            //    if (rs3.gsttype == "IGST")
            //        fs = 0;
            //    else if (rs3.gsttype == "SGST And CGST")
            //        fs = 1;
            //    else
            //        fs = 2;
            //}
            var result = new { data1 = rs2, data2 = fs };
            return Json(result, JsonRequestBehavior.AllowGet);

        }
       public JsonResult getstate(string cid)
        {
            var state = "";
            var rs = db.clientregistration.FirstOrDefault(a => a.name == cid);
            if(!string.IsNullOrEmpty(rs.state))
            state = rs.state;
            return Json(state, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public JsonResult editsalesitemdata(int billno)
        {
            var result = (from s in db.invoicedetails.Where(a => a.billno == billno)
                          select new { s.id,s.servicefee,s.servicecategory, printname = s.servicetype ,servicetype = s.billservice, s.discount,s.amount, s.cgst, s.sgst, s.igst, s.cgstamt, s.sgstamt, s.igstamt,s.serviceremarks }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        public JsonResult getname(string service)
        {
            var result = db.product.FirstOrDefault(a => a.name == service).name;
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        public JsonResult editsalesaccountdata(int billno)
        {
            var result = (from s in db.invoiceaccount.Where(a => a.billno == billno)
                          select new { s.ledgername, s.actype, s.amt, s.cgst, s.sgst, s.igst, s.cgstamt, s.sgstamt, s.igstamt }).ToList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [Authorize]
        public ActionResult Delete(int id)
        {
           //var vname = db.invoice.FirstOrDefault(a => a.id == id).vouchername;
           //db.transaction.RemoveRange(db.transaction.Where(a => a.vno == id && a.vouchertype==vname));
           //db.invoicedetails.RemoveRange(db.invoicedetails.Where(a => a.billno == id));
           //db.SaveChanges();
           // var sa = db.invoicedetails.Where(a => a.billno == id);
           // if (sa.Count() > 0)
           // {
           //     db.invoiceaccount.RemoveRange(db.invoiceaccount.Where(a => a.billno == id));
           //     db.SaveChanges();
           // }
           // var rs=db.invoice.Find(id);
           // db.invoice.Remove(rs);
           // db.SaveChanges();
            return RedirectToAction("List", "Invoice");
        }
    }
    }
public class reportservice
{

}